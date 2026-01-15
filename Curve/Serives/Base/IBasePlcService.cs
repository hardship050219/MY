namespace CurveCollect.APP.Serives.Base;

/// <summary>
/// 非泛型PLC服务接口
/// </summary>
public interface IBasePlcService
{
	/// <summary>
	/// 压头数量
	/// </summary>
	int HeadCount { get; }
	
	/// <summary>
	/// 服务名称
	/// </summary>
	string ServiceName { get; }
	
	/// <summary>
	/// PLC数据结构
	/// </summary>
	object PlcStruct { get; }
	
	/// <summary>
	/// 等待下一个周期
	/// </summary>
	/// <returns></returns>
	Task WaitNextCycleAsync();
	
	 Task<bool> WriteScanResultAsync(string addr,short result);//写plc扫码结果 1 OK 2NG
}

/// <summary>
/// 泛型PLC服务接口
/// </summary>
/// <typeparam name="TPlcStruct">PLC数据结构类型</typeparam>
public interface IBasePlcService<TPlcStruct> : IBasePlcService where TPlcStruct : class
{
	/// <summary>
	/// 类型安全的PLC数据结构
	/// </summary>
	new TPlcStruct PlcStruct { get; set; }
} 