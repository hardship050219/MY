using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace CurveCollect.APP.Models;

/// <summary>
/// 测试数据模型 - 存储单个产品的测试结果
/// </summary>
public partial class TestData : ObservableObject
{
	
	/// <summary>
	/// 产品序号（计数）
	/// </summary>
	[ObservableProperty]
	private int productNumber;

	/// <summary>
	/// 产品型号
	/// </summary>
	[ObservableProperty]
	private string productModel = string.Empty;

	/// <summary>
	/// 电阻值（MΩ）
	/// </summary>
	[ObservableProperty]
	private double resistanceValue;

	/// <summary>
	/// 高度值（mm）
	/// </summary>
	[ObservableProperty]
	private double heightValue;

	/// <summary>
	/// 差值（mm）
	/// </summary>
	[ObservableProperty]
	private double differenceValue;

	/// <summary>
	/// 电阻测试结果 (0=未测试, 1=OK, 2=NG)
	/// </summary>
	[ObservableProperty]
	private short resistanceResult;

	/// <summary>
	/// 高度测试结果 (0=未测试, 1=OK, 2=NG)
	/// </summary>
	[ObservableProperty]
	private short heightResult;

	/// <summary>
	/// 差值测试结果 (0=未测试, 1=OK, 2=NG)
	/// </summary>
	[ObservableProperty]
	private short differenceResult;

	/// <summary>
	/// 测试时间
	/// </summary>
	[ObservableProperty]
	private DateTime testTime = DateTime.Now;

	/// <summary>
	/// 总体测试结果 (0=未测试, 1=OK, 2=NG)
	/// </summary>
	public short OverallResult
	{
		get
		{
			// 判断是哪个设备的数据
			bool isResistanceHeight = ResistanceResult > 0 || HeightResult > 0;
			bool isDifference = DifferenceResult > 0;

			if (isResistanceHeight)
			{
				// 电阻+高度设备：任何一项NG则整体NG
				if (ResistanceResult == 2 || HeightResult == 2)
					return 2;
				
				// 都是OK则整体OK
				if (ResistanceResult == 1 && HeightResult == 1)
					return 1;
			}
			else if (isDifference)
			{
				// 差值设备：直接返回差值结果
				return DifferenceResult;
			}
			
			// 否则未测试
			return 0;
		}
	}

	/// <summary>
	/// 获取测试结果文本
	/// </summary>
	public string ResultText => OverallResult switch
	{
		1 => "OK",
		2 => "NG",
		_ => "未测试"
	};

	/// <summary>
	/// 获取测试结果颜色
	/// </summary>
	public string ResultColor => OverallResult switch
	{
		1 => "#00AA00",  // 绿色
		2 => "#FF0000",  // 红色
		_ => "#CCCCCC"   // 灰色
	};
}

/// <summary>
/// SPC统计数据 - 用于XBar和R图
/// </summary>
public partial class SPCData : ObservableObject
{
	/// <summary>
	/// 样本组号
	/// </summary>
	[ObservableProperty]
	private int sampleGroupNumber;

	/// <summary>
	/// 样本平均值（XBar）
	/// </summary>
	[ObservableProperty]
	private double xBar;

	/// <summary>
	/// 样本极差（R）
	/// </summary>
	[ObservableProperty]
	private double range;

	/// <summary>
	/// 样本数据
	/// </summary>
	[ObservableProperty]
	private List<double> samples = new();

	/// <summary>
	/// 是否超出控制限
	/// </summary>
	[ObservableProperty]
	private bool isOutOfControl;

	// XBar图控制限
	/// <summary>
	/// XBar图中心线(CL)
	/// </summary>
	[ObservableProperty]
	private double xBarCL;

	/// <summary>
	/// XBar图上控制限(UCL)
	/// </summary>
	[ObservableProperty]
	private double xBarUCL;

	/// <summary>
	/// XBar图下控制限(LCL)
	/// </summary>
	[ObservableProperty]
	private double xBarLCL;

	// R图控制限
	/// <summary>
	/// R图中心线(CL)
	/// </summary>
	[ObservableProperty]
	private double rCL;

	/// <summary>
	/// R图上控制限(UCL)
	/// </summary>
	[ObservableProperty]
	private double rUCL;

	/// <summary>
	/// R图下控制限(LCL)
	/// </summary>
	[ObservableProperty]
	private double rLCL;
}
