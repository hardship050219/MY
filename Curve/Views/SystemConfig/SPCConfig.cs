namespace CurveCollect.APP.Views.SystemConfig;

/// <summary>
/// SPC控制限配置
/// </summary>
public class SPCConfig
{
	/// <summary>
	/// XBar图控制限系数 (样本大小n=5的标准值)
	/// </summary>
	public double A2 { get; set; } = 0.58;

	/// <summary>
	/// R图下控制限系数 (样本大小n=5的标准值)
	/// </summary>
	public double D3 { get; set; } = 0.0;

	/// <summary>
	/// R图上控制限系数 (样本大小n=5的标准值)
	/// </summary>
	public double D4 { get; set; } = 2.11;

	/// <summary>
	/// 电阻控制限配置
	/// </summary>
	public MeasurementLimitsConfig ResistanceLimits { get; set; } = new();

	/// <summary>
	/// 高度控制限配置
	/// </summary>
	public MeasurementLimitsConfig HeightLimits { get; set; } = new();

	/// <summary>
	/// 差值控制限配置
	/// </summary>
	public MeasurementLimitsConfig DifferenceLimits { get; set; } = new();
}

/// <summary>
/// 单个测量类型的控制限配置
/// </summary>
public class MeasurementLimitsConfig
{
	// XBar图配置
	/// <summary>
	/// XBar图控制限模式
	/// </summary>
	public ControlLimitMode XBarMode { get; set; } = ControlLimitMode.AutoCalculate;

	/// <summary>
	/// XBar图中心线 (手动设置时使用)
	/// </summary>
	public double? XBarCL { get; set; }

	/// <summary>
	/// XBar图上控制限 (手动设置时使用)
	/// </summary>
	public double? XBarUCL { get; set; }

	/// <summary>
	/// XBar图下控制限 (手动设置时使用)
	/// </summary>
	public double? XBarLCL { get; set; }

	// R图配置
	/// <summary>
	/// R图控制限模式
	/// </summary>
	public ControlLimitMode RMode { get; set; } = ControlLimitMode.AutoCalculate;

	/// <summary>
	/// R图中心线 (手动设置时使用)
	/// </summary>
	public double? RCL { get; set; }

	/// <summary>
	/// R图上控制限 (手动设置时使用)
	/// </summary>
	public double? RUCL { get; set; }

	/// <summary>
	/// R图下控制限 (手动设置时使用)
	/// </summary>
	public double? RLCL { get; set; }
}

/// <summary>
/// 控制限模式
/// </summary>
public enum ControlLimitMode
{
	/// <summary>
	/// 自动计算 - 根据数据和SPC常数自动计算控制限
	/// </summary>
	AutoCalculate,

	/// <summary>
	/// 手动设置 - 使用用户指定的控制限值
	/// </summary>
	ManualSet
}
