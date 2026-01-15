using ZC;

namespace CurveCollect.APP.Serives.SerialPort;

/// <summary>
/// 电阻采集服务接口
/// </summary>
public interface IResistanceCollectionService
{
	/// <summary>
	/// 初始化服务
	/// </summary>
	/// <returns>操作结果</returns>
	Result Initialize();

	/// <summary>
	/// 关闭服务
	/// </summary>
	/// <returns>操作结果</returns>
	Result Shutdown();

	/// <summary>
	/// 读取电阻值（单位：MΩ）
	/// </summary>
	/// <returns>电阻值结果</returns>
	Result<double> ReadResistance();

	/// <summary>
	/// 读取电阻值（单位：Ω）
	/// </summary>
	/// <returns>电阻值结果</returns>
	Result<double> ReadResistanceOhm();

	/// <summary>
	/// 读取电阻值（单位：MΩ，带循环重试）
	/// </summary>
	/// <param name="maxTimeoutMs">最大超时时间（毫秒）</param>
	/// <returns>电阻值结果</returns>
	Result<double> ReadResistanceWithRetry(int maxTimeoutMs = 5000);

	/// <summary>
	/// 读取电阻值（单位：Ω，带循环重试）
	/// </summary>
	/// <param name="maxTimeoutMs">最大超时时间（毫秒）</param>
	/// <returns>电阻值结果</returns>
	Result<double> ReadResistanceOhmWithRetry(int maxTimeoutMs = 5000);

	/// <summary>
	/// 服务是否已初始化
	/// </summary>
	bool IsInitialized { get; }

	/// <summary>
	/// 连接是否正常
	/// </summary>
	bool IsConnected { get; }

	/// <summary>
	/// 获取最后一次读取的电阻值（MΩ）
	/// </summary>
	double LastResistanceValue { get; }

	/// <summary>
	/// 获取最后一次读取的时间
	/// </summary>
	DateTime LastReadTime { get; }

	/// <summary>
	/// 获取连接状态
	/// </summary>
	ConnectionStatus ConnectionStatus { get; }

	/// <summary>
	/// 获取最后一次连接错误信息
	/// </summary>
	string? LastConnectionError { get; }
}

/// <summary>
/// 连接状态枚举
/// </summary>
public enum ConnectionStatus
{
	/// <summary>
	/// 未连接
	/// </summary>
	Disconnected = 0,

	/// <summary>
	/// 已连接
	/// </summary>
	Connected = 1,

	/// <summary>
	/// 连接中
	/// </summary>
	Connecting = 2,

	/// <summary>
	/// 连接失败
	/// </summary>
	Failed = 3,

	/// <summary>
	/// 重连中
	/// </summary>
	Reconnecting = 4
}
