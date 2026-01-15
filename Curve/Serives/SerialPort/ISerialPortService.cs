using ZC;

namespace CurveCollect.APP.Serives.SerialPort;

/// <summary>
/// 串口通讯服务接口
/// </summary>
public interface ISerialPortService : IDisposable
{
	/// <summary>
	/// 串口是否已打开
	/// </summary>
	bool IsOpen { get; }

	/// <summary>
	/// 打开串口
	/// </summary>
	/// <returns>操作结果</returns>
	Result Open();

	/// <summary>
	/// 关闭串口
	/// </summary>
	/// <returns>操作结果</returns>
	Result Close();

	/// <summary>
	/// 发送数据
	/// </summary>
	/// <param name="data">要发送的数据</param>
	/// <returns>操作结果</returns>
	Result Send(string data);

	/// <summary>
	/// 发送数据（字节数组）
	/// </summary>
	/// <param name="data">要发送的字节数组</param>
	/// <returns>操作结果</returns>
	Result Send(byte[] data);

	/// <summary>
	/// 接收数据
	/// </summary>
	/// <param name="timeout">超时时间（毫秒）</param>
	/// <returns>接收到的数据</returns>
	Result<string> Receive(int timeout = 2000);

	/// <summary>
	/// 接收数据（字节数组）
	/// </summary>
	/// <param name="timeout">超时时间（毫秒）</param>
	/// <returns>接收到的字节数组</returns>
	Result<byte[]> ReceiveBytes(int timeout = 2000);

	/// <summary>
	/// 清空接收缓冲区
	/// </summary>
	void ClearReceiveBuffer();

	/// <summary>
	/// 清空发送缓冲区
	/// </summary>
	void ClearSendBuffer();

	/// <summary>
	/// 获取待读取的字节数
	/// </summary>
	int BytesToRead { get; }
}
