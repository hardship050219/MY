using CurveCollect.APP.Views.SystemConfig;

namespace CurveCollect.APP.Models;

/// <summary>
/// SPC配置变更消息
/// 用于通知系统SPC配置已更改,需要重新计算控制限和刷新图表
/// </summary>
public class SPCConfigChangedMessage
{
	/// <summary>
	/// 新的SPC配置
	/// </summary>
	public SPCConfig Config { get; }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="config">新的SPC配置</param>
	public SPCConfigChangedMessage(SPCConfig config)
	{
		Config = config;
	}
}
