using System.Globalization;
using INET.Tools;
using ZC;

namespace CurveCollect.APP.Serives.SerialPort;

/// <summary>
/// 电阻采集服务实现
/// 用于通过串口与电阻测量仪通讯，采集电阻值
/// 支持连接状态管理、自动重连和循环读取
/// </summary>
public class ResistanceCollectionService : IResistanceCollectionService
{
	private readonly SerialPortService _serialPortService;
	private readonly AppLogger? _logger;
	private bool _isInitialized;
	private double _lastResistanceValue;
	private DateTime _lastReadTime;
	private ConnectionStatus _connectionStatus;
	private string? _lastConnectionError;
	private DateTime _lastConnectionAttempt;
	private int _connectionFailureCount;

	// 配置参数
	private readonly string _measureCommand = ":MEAS:RES?\r\n";
	private readonly int _commandDelay = 500; // 发送命令后等待时间（毫秒）
	private readonly int _receiveTimeout = 2000; // 接收超时时间（毫秒）
	private readonly int _reconnectDelayMs = 1000; // 重连延迟（毫秒）
	private readonly int _maxConnectionFailures = 3; // 最大连接失败次数

	public bool IsInitialized => _isInitialized;
	public bool IsConnected => _connectionStatus == ConnectionStatus.Connected;
	public double LastResistanceValue => _lastResistanceValue;
	public DateTime LastReadTime => _lastReadTime;
	public ConnectionStatus ConnectionStatus => _connectionStatus;
	public string? LastConnectionError => _lastConnectionError;

	/// <summary>
	/// 创建电阻采集服务
	/// </summary>
	/// <param name="serialPortService">串口服务</param>
	/// <param name="logger">日志记录器</param>
	public ResistanceCollectionService(SerialPortService serialPortService, AppLogger? logger = null)
	{
		_serialPortService = serialPortService ?? throw new ArgumentNullException(nameof(serialPortService));
		_logger = logger;
		_isInitialized = false;
		_lastResistanceValue = 0;
		_lastReadTime = DateTime.MinValue;
		_connectionStatus = ConnectionStatus.Disconnected;
		_lastConnectionError = null;
		_lastConnectionAttempt = DateTime.MinValue;
		_connectionFailureCount = 0;
	}

	/// <summary>
	/// 初始化服务（打开串口）
	/// </summary>
	public Result Initialize()
	{
		try
		{
			if (_isInitialized)
			{
				_logger?.Warn("电阻采集服务已初始化");
				return Result.OK;
			}

			_connectionStatus = ConnectionStatus.Connecting;
			var openResult = _serialPortService.Open();
			if (!openResult.IsOk())
			{
				_connectionStatus = ConnectionStatus.Failed;
				_lastConnectionError = openResult.Message;
				_connectionFailureCount++;
				_logger?.Error($"初始化电阻采集服务失败: {openResult.Message}");
				return openResult;
			}

			_isInitialized = true;
			_connectionStatus = ConnectionStatus.Connected;
			_connectionFailureCount = 0;
			_lastConnectionAttempt = DateTime.Now;
			_lastConnectionError = null;
			_logger?.Info("电阻采集服务已初始化");
			return Result.OK;
		}
		catch (Exception ex)
		{
			_connectionStatus = ConnectionStatus.Failed;
			_lastConnectionError = ex.Message;
			_connectionFailureCount++;
			_logger?.Error($"初始化电阻采集服务异常: {ex.Message}");
			return Result.Err($"初始化失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 关闭服务（关闭串口）
	/// </summary>
	public Result Shutdown()
	{
		try
		{
			if (!_isInitialized)
			{
				return Result.OK;
			}

			_connectionStatus = ConnectionStatus.Disconnected;
			var closeResult = _serialPortService.Close();
			_isInitialized = false;
			_logger?.Info("电阻采集服务已关闭");
			return closeResult;
		}
		catch (Exception ex)
		{
			_connectionStatus = ConnectionStatus.Failed;
			_lastConnectionError = ex.Message;
			_logger?.Error($"关闭电阻采集服务异常: {ex.Message}");
			return Result.Err($"关闭失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 检查连接状态，如果断开则尝试重连
	/// </summary>
	private Result EnsureConnected()
	{
		if (IsConnected)
		{
			return Result.OK;
		}

		// 检查是否需要重连
		if (_connectionStatus == ConnectionStatus.Failed || _connectionStatus == ConnectionStatus.Disconnected)
		{
			// 检查重连延迟
			if (DateTime.Now - _lastConnectionAttempt < TimeSpan.FromMilliseconds(_reconnectDelayMs))
			{
				return Result.Err($"连接失败，等待重连延迟: {_lastConnectionError}");
			}

			// 检查连接失败次数
			if (_connectionFailureCount >= _maxConnectionFailures)
			{
				_connectionStatus = ConnectionStatus.Failed;
				return Result.Err($"连接失败次数过多 ({_connectionFailureCount}), 请检查硬件连接");
			}

			// 尝试重连
			_connectionStatus = ConnectionStatus.Reconnecting;
			_logger?.Warn($"尝试重连串口 (失败次数: {_connectionFailureCount})");

			var reconnectResult = _serialPortService.Open();
			if (!reconnectResult.IsOk())
			{
				_connectionStatus = ConnectionStatus.Failed;
				_lastConnectionError = reconnectResult.Message;
				_connectionFailureCount++;
				_logger?.Error($"重连失败: {reconnectResult.Message}");
				return reconnectResult;
			}

			_connectionStatus = ConnectionStatus.Connected;
			_connectionFailureCount = 0;
			_lastConnectionAttempt = DateTime.Now;
			_lastConnectionError = null;
			_logger?.Info("重连成功");
			return Result.OK;
		}

		return Result.Err("连接状态异常");
	}

	/// <summary>
	/// 读取电阻值（单位：MΩ）
	/// </summary>
	public Result<double> ReadResistance()
	{
		try
		{
			if (!_isInitialized)
			{
				return Result.Err<double>("电阻采集服务未初始化");
			}

			// 确保连接正常
			var connectResult = EnsureConnected();
			if (!connectResult.IsOk())
			{
				return Result.Err<double>($"连接异常: {connectResult.Message}");
			}

			// 清空缓冲区
			_serialPortService.ClearReceiveBuffer();
			_serialPortService.ClearSendBuffer();

			// 发送测量命令
			var sendResult = _serialPortService.Send(_measureCommand);
			if (!sendResult.IsOk())
			{
				_connectionStatus = ConnectionStatus.Failed;
				_lastConnectionError = sendResult.Message;
				_connectionFailureCount++;
				_logger?.Error($"发送测量命令失败: {sendResult.Message}");
				return Result.Err<double>($"发送命令失败: {sendResult.Message}");
			}

			// 等待仪器响应
			Thread.Sleep(_commandDelay);

			// 接收数据
			var receiveResult = _serialPortService.Receive(_receiveTimeout);
			if (!receiveResult.IsOk())
			{
				_connectionStatus = ConnectionStatus.Failed;
				_lastConnectionError = receiveResult.Message;
				_connectionFailureCount++;
				_logger?.Error($"接收数据失败: {receiveResult.Message}");
				return Result.Err<double>($"接收数据失败: {receiveResult.Message}");
			}

			// 解析数据
			string rawData = receiveResult.Value.Trim();
			_logger?.Debug($"原始数据: {rawData}");

			// 尝试解析科学计数法或普通浮点数
			if (!double.TryParse(rawData, NumberStyles.Float, CultureInfo.InvariantCulture, out double ohmValue))
			{
				_logger?.Error($"解析电阻值失败: {rawData}");
				return Result.Err<double>($"解析数据失败: 无效的数值格式");
			}

			_logger?.Info($"转化值为{ohmValue}");
			// 将Ω转换为MΩ
			double megaOhmValue = ohmValue * 1_000;

			// 更新状态
			_lastResistanceValue = megaOhmValue;
			_lastReadTime = DateTime.Now;
			_connectionStatus = ConnectionStatus.Connected;
			_connectionFailureCount = 0;
			_lastConnectionError = null;

			_logger?.Info($"读取电阻值成功: {ohmValue:E} Ω = {megaOhmValue:F6} MΩ");
			return Result.Ok(megaOhmValue);
		}
		catch (Exception ex)
		{
			_connectionStatus = ConnectionStatus.Failed;
			_lastConnectionError = ex.Message;
			_connectionFailureCount++;
			_logger?.Error($"读取电阻值异常: {ex.Message}");
			return Result.Err<double>($"读取失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 读取电阻值（单位：Ω）
	/// </summary>
	public Result<double> ReadResistanceOhm()
	{
		try
		{
			if (!_isInitialized)
			{
				return Result.Err<double>("电阻采集服务未初始化");
			}

			// 确保连接正常
			var connectResult = EnsureConnected();
			if (!connectResult.IsOk())
			{
				return Result.Err<double>($"连接异常: {connectResult.Message}");
			}

			// 清空缓冲区
			_serialPortService.ClearReceiveBuffer();
			_serialPortService.ClearSendBuffer();

			// 发送测量命令
			var sendResult = _serialPortService.Send(_measureCommand);
			if (!sendResult.IsOk())
			{
				_connectionStatus = ConnectionStatus.Failed;
				_lastConnectionError = sendResult.Message;
				_connectionFailureCount++;
				_logger?.Error($"发送测量命令失败: {sendResult.Message}");
				return Result.Err<double>($"发送命令失败: {sendResult.Message}");
			}

			// 等待仪器响应
			Thread.Sleep(_commandDelay);

			// 接收数据
			var receiveResult = _serialPortService.Receive(_receiveTimeout);
			if (!receiveResult.IsOk())
			{
				_connectionStatus = ConnectionStatus.Failed;
				_lastConnectionError = receiveResult.Message;
				_connectionFailureCount++;
				_logger?.Error($"接收数据失败: {receiveResult.Message}");
				return Result.Err<double>($"接收数据失败: {receiveResult.Message}");
			}

			// 解析数据
			string rawData = receiveResult.Value.Trim();
			_logger?.Debug($"原始数据: {rawData}");

			// 尝试解析科学计数法或普通浮点数
			if (!double.TryParse(rawData, NumberStyles.Float, CultureInfo.InvariantCulture, out double ohmValue))
			{
				_logger?.Error($"解析电阻值失败: {rawData}");
				return Result.Err<double>($"解析数据失败: 无效的数值格式");
			}

			// 更新状态
			_lastResistanceValue = ohmValue / 1_000_000; // 保存为MΩ
			_lastReadTime = DateTime.Now;
			_connectionStatus = ConnectionStatus.Connected;
			_connectionFailureCount = 0;
			_lastConnectionError = null;

			_logger?.Info($"读取电阻值成功: {ohmValue:E} Ω");
			return Result.Ok(ohmValue);
		}
		catch (Exception ex)
		{
			_connectionStatus = ConnectionStatus.Failed;
			_lastConnectionError = ex.Message;
			_connectionFailureCount++;
			_logger?.Error($"读取电阻值异常: {ex.Message}");
			return Result.Err<double>($"读取失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 读取电阻值（单位：MΩ，带循环重试）
	/// 在指定的最大超时时间内循环读取，直到成功或超时
	/// </summary>
	/// <param name="maxTimeoutMs">最大超时时间（毫秒）</param>
	public Result<double> ReadResistanceWithRetry(int maxTimeoutMs = 5000)
	{
		var startTime = DateTime.Now;
		var maxTimeout = TimeSpan.FromMilliseconds(maxTimeoutMs);
		int attemptCount = 0;

		while (DateTime.Now - startTime < maxTimeout)
		{
			attemptCount++;
			_logger?.Debug($"循环读取电阻值 (尝试 #{attemptCount})");

			var result = ReadResistance();
			if (result.IsOk())
			{
				_logger?.Info($"循环读取成功 (尝试 #{attemptCount}): {result.Value:F6} MΩ");
				return result;
			}

			// 计算剩余时间
			var elapsed = DateTime.Now - startTime;
			var remaining = maxTimeout - elapsed;

			if (remaining.TotalMilliseconds <= 0)
			{
				break;
			}

			// 等待后重试
			int waitTime = Math.Min(500, (int)remaining.TotalMilliseconds);
			_logger?.Debug($"等待 {waitTime}ms 后重试...");
			Thread.Sleep(waitTime);
		}

		var totalTime = DateTime.Now - startTime;
		_logger?.Error($"循环读取失败: 在 {totalTime.TotalMilliseconds:F0}ms 内尝试 {attemptCount} 次均失败");
		return Result.Err<double>($"循环读取失败: 在 {maxTimeoutMs}ms 内无法读取有效数据 (尝试 {attemptCount} 次)");
	}

	/// <summary>
	/// 读取电阻值（单位：Ω，带循环重试）
	/// 在指定的最大超时时间内循环读取，直到成功或超时
	/// </summary>
	/// <param name="maxTimeoutMs">最大超时时间（毫秒）</param>
	public Result<double> ReadResistanceOhmWithRetry(int maxTimeoutMs = 5000)
	{
		var startTime = DateTime.Now;
		var maxTimeout = TimeSpan.FromMilliseconds(maxTimeoutMs);
		int attemptCount = 0;

		while (DateTime.Now - startTime < maxTimeout)
		{
			attemptCount++;
			_logger?.Debug($"循环读取电阻值 (尝试 #{attemptCount})");

			var result = ReadResistanceOhm();
			if (result.IsOk())
			{
				_logger?.Info($"循环读取成功 (尝试 #{attemptCount}): {result.Value:E} Ω");
				return result;
			}

			// 计算剩余时间
			var elapsed = DateTime.Now - startTime;
			var remaining = maxTimeout - elapsed;

			if (remaining.TotalMilliseconds <= 0)
			{
				break;
			}

			// 等待后重试
			int waitTime = Math.Min(500, (int)remaining.TotalMilliseconds);
			_logger?.Debug($"等待 {waitTime}ms 后重试...");
			Thread.Sleep(waitTime);
		}

		var totalTime = DateTime.Now - startTime;
		_logger?.Error($"循环读取失败: 在 {totalTime.TotalMilliseconds:F0}ms 内尝试 {attemptCount} 次均失败");
		return Result.Err<double>($"循环读取失败: 在 {maxTimeoutMs}ms 内无法读取有效数据 (尝试 {attemptCount} 次)");
	}
}
