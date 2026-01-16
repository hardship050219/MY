using SqlSugar;

namespace CurveCollect.APP.Models;

/// <summary>
/// 电阻和高度测试数据记录表（设备1）
/// </summary>
[SugarTable("ResistanceHeightRecords")]
public class ResistanceHeightRecord
{
	/// <summary>
	/// 主键ID
	/// </summary>
	[SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
	public int Id { get; set; }

	/// <summary>
	/// 产品序号（独立累加）
	/// </summary>
	public int ProductNumber { get; set; }

	/// <summary>
	/// 产品型号/SN
	/// </summary>
	[SugarColumn(Length = 50)]
	public string ProductModel { get; set; } = string.Empty;

	/// <summary>
	/// 电阻值(MΩ)
	/// </summary>
	public double ResistanceValue { get; set; }

	/// <summary>
	/// 电阻测试结果 (0=未测试, 1=OK, 2=NG)
	/// </summary>
	public short ResistanceResult { get; set; }

	/// <summary>
	/// 高度值(mm)
	/// </summary>
	public double HeightValue { get; set; }

	/// <summary>
	/// 高度测试结果 (0=未测试, 1=OK, 2=NG)
	/// </summary>
	public short HeightResult { get; set; }

	/// <summary>
	/// 总体测试结果 (0=未测试, 1=OK, 2=NG)
	/// </summary>
	public short OverallResult { get; set; }

	/// <summary>
	/// 测试时间
	/// </summary>
	public DateTime TestTime { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateTime { get; set; } = DateTime.Now;
}
