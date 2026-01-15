using System.IO.Ports;
using INET.Tools;
using ZC;

namespace CurveCollect.APP.Serives.SerialPort;

/// <summary>
/// 串口通讯服务实现
/// </summary>
public class SerialPortService : ISerialPortService
{
	private System.IO.Ports.SerialPort? _serialPort;
	private readonly string _portName;
	private readonly int _baudRate;
	private readonly int _dataBits;
	private readonly StopBits _stopBits;
	private readonly Parity _parity;
	private readonly Handshake _handshake;
	private readonly bool _rtsEnable;
	private readonly bool _dtrEnable;
	private readonly int _readTimeout;
	private readonly int _writeTimeout;
	private readonly AppLogger? _logger;

	public bool IsOpen => _serialPort?.IsOpen ?? false;

	public int BytesToRead => _serialPort?.BytesToRead ?? 0;

	/// <summary>
	/// 创建串口服务
	/// </summary>
	/// <param name="portName">串口名称（如 COM4）</param>
	/// <param name="baudRate">波特率（默认 9600）</param>
	/// <param name="dataBits">数据位（默认 8）</param>
	/// <param name="stopBits">停止位（默认 1）</param>
	/// <param name="parity">奇偶校验（默认 None）</param>
	/// <param name="handshake">握手协议（默认 None）</param>
	/// <param name="rtsEnable">启用 RTS（默认 true）</param>
	/// <param name="dtrEnable">启用 DTR（默认 true）</param>
	/// <param name="readTimeout">读取超时（毫秒，默认 2000）</param>
	/// <param name="writeTimeout">写入超时（毫秒，默认 2000）</param>
	/// <param name="logger">日志记录器</param>
	public SerialPortService(
		string portName,
		int baudRate = 9600,
		int dataBits = 8,
		StopBits stopBits = StopBits.One,
		Parity parity = Parity.None,
		Handshake handshake = Handshake.None,
		bool rtsEnable = true,
		bool dtrEnable = true,
		int readTimeout = 2000,
		int writeTimeout = 2000,
		AppLogger? logger = null)
	{
		_portName = portName;
		_baudRate = baudRate;
		_dataBits = dataBits;
		_stopBits = stopBits;
		_parity = parity;
		_handshake = handshake;
		_rtsEnable = rtsEnable;
		_dtrEnable = dtrEnable;
		_readTimeout = readTimeout;
		_writeTimeout = writeTimeout;
		_logger = logger;
	}

	/// <summary>
	/// 打开串口
	/// </summary>
	public Result Open()
	{
		try
		{
			if (IsOpen)
			{
				return Result.OK;
			}

			_serialPort = new System.IO.Ports.SerialPort(_portName)
			{
				BaudRate = _baudRate,
				DataBits = _dataBits,
				StopBits = _stopBits,
				Parity = _parity,
				Handshake = _handshake,
				RtsEnable = _rtsEnable,
				DtrEnable = _dtrEnable,
				ReadTimeout = _readTimeout,
				WriteTimeout = _writeTimeout
			};

			_serialPort.Open();
			_logger?.Info($"串口 {_portName} 已打开 (波特率: {_baudRate})");
			return Result.OK;
		}
		catch (Exception ex)
		{
			_logger?.Error($"打开串口 {_portName} 失败: {ex.Message}");
			return Result.Err($"打开串口失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 关闭串口
	/// </summary>
	public Result Close()
	{
		try
		{
			if (_serialPort?.IsOpen == true)
			{
				_serialPort.Close();
				_logger?.Info($"串口 {_portName} 已关闭");
			}
			return Result.OK;
		}
		catch (Exception ex)
		{
			_logger?.Error($"关闭串口 {_portName} 失败: {ex.Message}");
			return Result.Err($"关闭串口失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 发送字符串数据
	/// </summary>
	public Result Send(string data)
	{
		try
		{
			if (!IsOpen)
			{
				return Result.Err("串口未打开");
			}

			_serialPort!.Write(data);
			_logger?.Debug($"发送数据: {data}");
			return Result.OK;
		}
		catch (Exception ex)
		{
			_logger?.Error($"发送数据失败: {ex.Message}");
			return Result.Err($"发送数据失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 发送字节数组数据
	/// </summary>
	public Result Send(byte[] data)
	{
		try
		{
			if (!IsOpen)
			{
				return Result.Err("串口未打开");
			}

			_serialPort!.Write(data, 0, data.Length);
			_logger?.Debug($"发送字节数据: {data.Length} 字节");
			return Result.OK;
		}
		catch (Exception ex)
		{
			_logger?.Error($"发送字节数据失败: {ex.Message}");
			return Result.Err($"发送字节数据失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 接收字符串数据
	/// </summary>
	public Result<string> Receive(int timeout = 2000)
	{
		try
		{
			if (!IsOpen)
			{
				return Result.Err<string>("串口未打开");
			}

			_serialPort!.ReadTimeout = timeout;
			string data = _serialPort.ReadExisting();

			if (string.IsNullOrEmpty(data))
			{
				return Result.Err<string>("未接收到数据");
			}

			_logger?.Debug($"接收数据: {data}");
			return Result.Ok(data);
		}
		catch (TimeoutException)
		{
			_logger?.Warn($"接收数据超时 ({timeout}ms)");
			return Result.Err<string>($"接收数据超时 ({timeout}ms)");
		}
		catch (Exception ex)
		{
			_logger?.Error($"接收数据失败: {ex.Message}");
			return Result.Err<string>($"接收数据失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 接收字节数组数据
	/// </summary>
	public Result<byte[]> ReceiveBytes(int timeout = 2000)
	{
		try
		{
			if (!IsOpen)
			{
				return Result.Err<byte[]>("串口未打开");
			}

			_serialPort!.ReadTimeout = timeout;
			int bytesToRead = _serialPort.BytesToRead;

			if (bytesToRead == 0)
			{
				return Result.Err<byte[]>("缓冲区中没有数据");
			}

			byte[] buffer = new byte[bytesToRead];
			_serialPort.Read(buffer, 0, bytesToRead);

			_logger?.Debug($"接收字节数据: {bytesToRead} 字节");
			return Result.Ok(buffer);
		}
		catch (TimeoutException)
		{
			_logger?.Warn($"接收数据超时 ({timeout}ms)");
			return Result.Err<byte[]>($"接收数据超时 ({timeout}ms)");
		}
		catch (Exception ex)
		{
			_logger?.Error($"接收字节数据失败: {ex.Message}");
			return Result.Err<byte[]>($"接收字节数据失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 清空接收缓冲区
	/// </summary>
	public void ClearReceiveBuffer()
	{
		try
		{
			_serialPort?.DiscardInBuffer();
			_logger?.Debug("已清空接收缓冲区");
		}
		catch (Exception ex)
		{
			_logger?.Error($"清空接收缓冲区失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 清空发送缓冲区
	/// </summary>
	public void ClearSendBuffer()
	{
		try
		{
			_serialPort?.DiscardOutBuffer();
			_logger?.Debug("已清空发送缓冲区");
		}
		catch (Exception ex)
		{
			_logger?.Error($"清空发送缓冲区失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 释放资源
	/// </summary>
	public void Dispose()
	{
		Close();
		_serialPort?.Dispose();
	}
}
