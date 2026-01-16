using SqlSugar;

namespace CurveCollect.APP.Models;

/// <summary>
/// 差值测试数据记录表（设备2）
/// </summary>
[SugarTable("DifferenceRecords")]
public class DifferenceRecord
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
	/// 差值(mm)
	/// </summary>
	public double DifferenceValue { get; set; }

	/// <summary>
	/// 差值测试结果 (0=未测试, 1=OK, 2=NG)
	/// </summary>
	public short DifferenceResult { get; set; }

	/// <summary>
	/// 测试时间
	/// </summary>
	public DateTime TestTime { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateTime { get; set; } = DateTime.Now;
}
