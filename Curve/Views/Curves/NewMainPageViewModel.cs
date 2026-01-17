using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CurveCollect.APP.Models;
using CurveCollect.APP.Serives;
using INET.Tools;
using ScottPlot;
using ScottPlot.Avalonia;
using ZC.IOC;

namespace CurveCollect.APP.Views.Curves;

/// <summary>
/// 新主页视图模型
/// 负责管理图表数据和统计信息的显示
/// </summary>
public partial class NewMainPageViewModel : ViewModelBase
{
	private readonly TestDataCollectionService _testDataService;
	
	// 图表对象 - 使用 ObservableProperty 以支持数据绑定
	[ObservableProperty]
	private AvaPlot resistanceMeasurementPlot = new();

	[ObservableProperty]
	private AvaPlot resistanceXBarPlot = new();

	[ObservableProperty]
	private AvaPlot resistanceRPlot = new();

	[ObservableProperty]
	private AvaPlot heightMeasurementPlot = new();

	[ObservableProperty]
	private AvaPlot heightXBarPlot = new();

	[ObservableProperty]
	private AvaPlot heightRPlot = new();

	[ObservableProperty]
	private AvaPlot differenceMeasurementPlot = new();

	[ObservableProperty]
	private AvaPlot differenceXBarPlot = new();

	[ObservableProperty]
	private AvaPlot differenceRPlot = new();

	/// <summary>
	/// 电阻测试数据（用于绘制测量值图）
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> resistanceTestData = new();

	/// <summary>
	/// 电阻XBar数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> resistanceXBarData = new();

	/// <summary>
	/// 电阻R数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> resistanceRData = new();

	/// <summary>
	/// 高度测试数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> heightTestData = new();

	/// <summary>
	/// 高度XBar数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> heightXBarData = new();

	/// <summary>
	/// 高度R数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> heightRData = new();

	/// <summary>
	/// 差值测试数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> differenceTestData = new();

	/// <summary>
	/// 差值XBar数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> differenceXBarData = new();

	/// <summary>
	/// 差值R数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> differenceRData = new();

	/// <summary>
	/// 电阻和高度的产品表格数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> resistanceHeightTableData = new();

	/// <summary>
	/// 差值的产品表格数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> differenceTableData = new();

	/// <summary>
	/// 统计信息
	/// </summary>
	[ObservableProperty]
	private TestStatistics statistics = new();

	/// <summary>
	/// 电阻统计指标
	/// </summary>
	[ObservableProperty]
	private ResistanceMetrics resistanceMetrics = new();

	/// <summary>
	/// 高度统计指标
	/// </summary>
	[ObservableProperty]
	private HeightMetrics heightMetrics = new();

	/// <summary>
	/// 差值统计指标
	/// </summary>
	[ObservableProperty]
	private DifferenceMetrics differenceMetrics = new();

	/// <summary>
	/// 行可见性状态
	/// </summary>
	[ObservableProperty]
	private bool isResistanceRowVisible = true;

	[ObservableProperty]
	private bool isHeightRowVisible = true;

	[ObservableProperty]
	private bool isDifferenceRowVisible = true;

	/// <summary>
	/// 最大化图表状态
	/// </summary>
	[ObservableProperty]
	private bool isMaximized = false;

	[ObservableProperty]
	private AvaPlot maximizedPlot;

	[ObservableProperty]
	private string maximizedPlotTitle = "";

	/// <summary>
	/// 电阻控制限属性
	/// </summary>
	[ObservableProperty]
	private double resistanceXBarCL = 0;

	[ObservableProperty]
	private double resistanceXBarUCL = 0;

	[ObservableProperty]
	private double resistanceXBarLCL = 0;

	[ObservableProperty]
	private double resistanceRCL = 0;

	[ObservableProperty]
	private double resistanceRUCL = 0;

	[ObservableProperty]
	private double resistanceRLCL = 0;

	/// <summary>
	/// 高度控制限属性
	/// </summary>
	[ObservableProperty]
	private double heightXBarCL = 0;

	[ObservableProperty]
	private double heightXBarUCL = 0;

	[ObservableProperty]
	private double heightXBarLCL = 0;

	[ObservableProperty]
	private double heightRCL = 0;

	[ObservableProperty]
	private double heightRUCL = 0;

	[ObservableProperty]
	private double heightRLCL = 0;

	/// <summary>
	/// 差值控制限属性
	/// </summary>
	[ObservableProperty]
	private double differenceXBarCL = 0;

	[ObservableProperty]
	private double differenceXBarUCL = 0;

	[ObservableProperty]
	private double differenceXBarLCL = 0;

	[ObservableProperty]
	private double differenceRCL = 0;

	[ObservableProperty]
	private double differenceRUCL = 0;

	[ObservableProperty]
	private double differenceRLCL = 0;

	/// <summary>
	/// 初始化所有图表
	/// </summary>
	private void InitializePlots()
	{
		// 电阻图表 - 使用自动尺寸以充分利用空间
		ResistanceMeasurementPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };
		ResistanceXBarPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };
		ResistanceRPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };

		// 高度图表
		HeightMeasurementPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };
		HeightXBarPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };
		HeightRPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };

		// 差值图表
		DifferenceMeasurementPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };
		DifferenceXBarPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };
		DifferenceRPlot = new AvaPlot { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch };

		// 设置图表标题和标签
		SetupPlotTitles();
	}

	/// <summary>
	/// 设置图表标题
	/// </summary>
	private void SetupPlotTitles()
	{
		// 电阻测量值图
		ResistanceMeasurementPlot.Plot.Title("电阻测量值图", size: 12);
		ConfigurePlotFont(ResistanceMeasurementPlot);

		// 电阻XBar图
		ResistanceXBarPlot.Plot.Title("电阻XBar图", size: 12);
		ConfigurePlotFont(ResistanceXBarPlot);

		// 电阻R图
		ResistanceRPlot.Plot.Title("电阻R图", size: 12);
		ConfigurePlotFont(ResistanceRPlot);

		// 高度测量值图
		HeightMeasurementPlot.Plot.Title("高度测量值图", size: 12);
		ConfigurePlotFont(HeightMeasurementPlot);

		// 高度XBar图
		HeightXBarPlot.Plot.Title("高度XBar图", size: 12);
		ConfigurePlotFont(HeightXBarPlot);

		// 高度R图
		HeightRPlot.Plot.Title("高度R图", size: 12);
		ConfigurePlotFont(HeightRPlot);

		// 差值测量值图
		DifferenceMeasurementPlot.Plot.Title("差值测量值图", size: 12);
		ConfigurePlotFont(DifferenceMeasurementPlot);

		// 差值XBar图
		DifferenceXBarPlot.Plot.Title("差值XBar图", size: 12);
		ConfigurePlotFont(DifferenceXBarPlot);

		// 差值R图
		DifferenceRPlot.Plot.Title("差值R图", size: 12);
		ConfigurePlotFont(DifferenceRPlot);
	}

	/// <summary>
	/// 配置图表字体以支持中文
	/// </summary>
	private void ConfigurePlotFont(AvaPlot plot)
	{
		plot.Plot.Font.Automatic();
	}

	/// <summary>
	/// 获取电阻测量值图
	/// </summary>
	public AvaPlot GetResistanceMeasurementPlot() => ResistanceMeasurementPlot;

	/// <summary>
	/// 获取电阻XBar图
	/// </summary>
	public AvaPlot GetResistanceXBarPlot() => ResistanceXBarPlot;

	/// <summary>
	/// 获取电阻R图
	/// </summary>
	public AvaPlot GetResistanceRPlot() => ResistanceRPlot;

	/// <summary>
	/// 获取高度测量值图
	/// </summary>
	public AvaPlot GetHeightMeasurementPlot() => HeightMeasurementPlot;

	/// <summary>
	/// 获取高度XBar图
	/// </summary>
	public AvaPlot GetHeightXBarPlot() => HeightXBarPlot;

	/// <summary>
	/// 获取高度R图
	/// </summary>
	public AvaPlot GetHeightRPlot() => HeightRPlot;

	/// <summary>
	/// 获取差值测量值图
	/// </summary>
	public AvaPlot GetDifferenceMeasurementPlot() => DifferenceMeasurementPlot;

	/// <summary>
	/// 获取差值XBar图
	/// </summary>
	public AvaPlot GetDifferenceXBarPlot() => DifferenceXBarPlot;

	/// <summary>
	/// 获取差值R图
	/// </summary>
	public AvaPlot GetDifferenceRPlot() => DifferenceRPlot;

	
	private readonly AppLogger _logger;
	public NewMainPageViewModel(
		[Inject(Name = "")] AppLogger _logger,
		TestDataCollectionService testDataCollectionService)
	{
		_testDataService = testDataCollectionService;

		_logger = _logger;
		_logger?.Info("NewMainPageViewModel 构造函数被调用");
		_logger?.Info($"TestDataCollectionService 实例: {_testDataService != null}");
		
		InitializePlots();
		BindDataService();
		
		// 注册SPC配置变更消息
		WeakReferenceMessenger.Default.Register<SPCConfigChangedMessage>(this, OnSPCConfigChanged);
		
		_logger?.Info("NewMainPageViewModel 初始化完成");
	}

	/// <summary>
	/// 处理SPC配置变更消息
	/// </summary>
	private void OnSPCConfigChanged(object recipient, SPCConfigChangedMessage message)
	{
		_logger?.Info("收到SPC配置变更通知,刷新图表");
		
		// 通知TestDataCollectionService更新配置
		_testDataService.UpdateSPCConfig(message.Config);
		
		// 图表会通过PropertyChanged事件自动刷新
	}

	/// <summary>
	/// 绑定数据服务
	/// </summary>
	private void BindDataService()
	{
		_logger?.Info("开始绑定数据服务");
		
		// 绑定测试数据
		_testDataService.PropertyChanged += (s, e) =>
		{
			_logger?.Debug($"TestDataCollectionService PropertyChanged: {e.PropertyName}");
			
			if (e.PropertyName == nameof(TestDataCollectionService.ResistanceTestData))
			{
				_logger?.Info($"电阻测试数据更新，数量: {_testDataService.ResistanceTestData.Count}");
				ResistanceTestData = _testDataService.ResistanceTestData;
				UpdateResistanceMetrics();
				UpdateResistancePlots();
				// 更新表格1数据(电阻和高度)
				UpdateResistanceHeightTableData();
			}
			else if (e.PropertyName == nameof(TestDataCollectionService.HeightTestData))
			{
				_logger?.Info($"高度测试数据更新，数量: {_testDataService.HeightTestData.Count}");
				HeightTestData = _testDataService.HeightTestData;
				UpdateHeightMetrics();
				UpdateHeightPlots();
				// 更新表格1数据(电阻和高度)
				UpdateResistanceHeightTableData();
			}
			else if (e.PropertyName == nameof(TestDataCollectionService.DifferenceTestData))
			{
				_logger?.Info($"差值测试数据更新，数量: {_testDataService.DifferenceTestData.Count}");
				DifferenceTestData = _testDataService.DifferenceTestData;
				UpdateDifferenceMetrics();
				UpdateDifferencePlots();
				// 更新表格2数据(差值)，按测试时间倒序排列（最新的在最上面）
				DifferenceTableData = new ObservableCollection<TestData>(_testDataService.DifferenceTestData.OrderByDescending(x => x.TestTime));
			}
			else if (e.PropertyName == nameof(TestDataCollectionService.ResistanceSPCData))
			{
				_logger?.Debug($"电阻SPC数据更新，数量: {_testDataService.ResistanceSPCData.Count}");
				ResistanceXBarData = _testDataService.ResistanceSPCData;
				ResistanceRData = _testDataService.ResistanceSPCData;
				UpdateResistancePlots();
			}
			else if (e.PropertyName == nameof(TestDataCollectionService.HeightSPCData))
			{
				_logger?.Debug($"高度SPC数据更新，数量: {_testDataService.HeightSPCData.Count}");
				HeightXBarData = _testDataService.HeightSPCData;
				HeightRData = _testDataService.HeightSPCData;
				UpdateHeightPlots();
			}
			else if (e.PropertyName == nameof(TestDataCollectionService.DifferenceSPCData))
			{
				_logger?.Debug($"差值SPC数据更新，数量: {_testDataService.DifferenceSPCData.Count}");
				DifferenceXBarData = _testDataService.DifferenceSPCData;
				DifferenceRData = _testDataService.DifferenceSPCData;
				UpdateDifferencePlots();
			}
			else if (e.PropertyName == nameof(TestDataCollectionService.Statistics))
			{
				_logger?.Debug("统计信息更新");
				Statistics = _testDataService.Statistics;
			}
			else if (e.PropertyName == nameof(TestDataCollectionService.AllTestData))
			{
				_logger?.Info($"所有测试数据更新，数量: {_testDataService.AllTestData.Count}");
				// 更新所有表格数据
				UpdateResistanceHeightTableData();
				DifferenceTableData = new ObservableCollection<TestData>(_testDataService.DifferenceTestData.OrderByDescending(x => x.TestTime));
			}
		};

		// 初始化数据
		ResistanceTestData = _testDataService.ResistanceTestData;
		HeightTestData = _testDataService.HeightTestData;
		DifferenceTestData = _testDataService.DifferenceTestData;
		ResistanceXBarData = _testDataService.ResistanceSPCData;
		ResistanceRData = _testDataService.ResistanceSPCData;
		HeightXBarData = _testDataService.HeightSPCData;
		HeightRData = _testDataService.HeightSPCData;
		DifferenceXBarData = _testDataService.DifferenceSPCData;
		DifferenceRData = _testDataService.DifferenceSPCData;
		Statistics = _testDataService.Statistics;
		
		// 初始化表格数据
		UpdateResistanceHeightTableData();
		DifferenceTableData = new ObservableCollection<TestData>(_testDataService.DifferenceTestData.OrderByDescending(x => x.TestTime));
		
		_logger?.Info("数据服务绑定完成");
	}

	/// <summary>
	/// 更新电阻和高度表格数据
	/// </summary>
	private void UpdateResistanceHeightTableData()
	{
		// 表格1显示所有有电阻或高度数据的记录，按测试时间倒序排列（最新的在最上面）
		ResistanceHeightTableData = new ObservableCollection<TestData>(
			_testDataService.AllTestData
				.Where(x => x.ResistanceResult > 0 || x.HeightResult > 0)
				.OrderByDescending(x => x.TestTime)
		);
	}

	/// <summary>
	/// 更新电阻指标
	/// </summary>
	private void UpdateResistanceMetrics()
	{
		ResistanceMetrics = new ResistanceMetrics
		{
			Average = Statistics.ResistanceAverage,
			Min = Statistics.ResistanceMin,
			Max = Statistics.ResistanceMax,
			StdDev = Statistics.ResistanceStdDev,
			OKCount = Statistics.ResistanceOKCount,
			NGCount = Statistics.ResistanceNGCount,
			OKRate = Statistics.ResistanceOKCount + Statistics.ResistanceNGCount > 0 
				? (Statistics.ResistanceOKCount * 100.0 / (Statistics.ResistanceOKCount + Statistics.ResistanceNGCount)) 
				: 0
		};
	}

	/// <summary>
	/// 更新高度指标
	/// </summary>
	private void UpdateHeightMetrics()
	{
		HeightMetrics = new HeightMetrics
		{
			Average = Statistics.HeightAverage,
			Min = Statistics.HeightMin,
			Max = Statistics.HeightMax,
			StdDev = Statistics.HeightStdDev,
			OKCount = Statistics.HeightOKCount,
			NGCount = Statistics.HeightNGCount,
			OKRate = Statistics.HeightOKCount + Statistics.HeightNGCount > 0 
				? (Statistics.HeightOKCount * 100.0 / (Statistics.HeightOKCount + Statistics.HeightNGCount)) 
				: 0
		};
	}

	/// <summary>
	/// 更新差值指标
	/// </summary>
	private void UpdateDifferenceMetrics()
	{
		DifferenceMetrics = new DifferenceMetrics
		{
			Average = Statistics.DifferenceAverage,
			Min = Statistics.DifferenceMin,
			Max = Statistics.DifferenceMax,
			StdDev = Statistics.DifferenceStdDev,
			OKCount = Statistics.DifferenceOKCount,
			NGCount = Statistics.DifferenceNGCount,
			OKRate = Statistics.DifferenceOKCount + Statistics.DifferenceNGCount > 0 
				? (Statistics.DifferenceOKCount * 100.0 / (Statistics.DifferenceOKCount + Statistics.DifferenceNGCount)) 
				: 0
		};
	}

	/// <summary>
	/// 更新电阻图表
	/// </summary>
	private void UpdateResistancePlots()
	{
		_logger?.Debug($"开始更新电阻图表，数据量: {ResistanceTestData.Count}");
		
		Dispatcher.UIThread.Post(() =>
		{
			// 清空图表
			ResistanceMeasurementPlot.Plot.Clear();
			ResistanceXBarPlot.Plot.Clear();
			ResistanceRPlot.Plot.Clear();

			if (ResistanceTestData.Count == 0)
			{
				_logger?.Debug("电阻测试数据为空，跳过绘制");
				ResistanceMeasurementPlot.Refresh();
				ResistanceXBarPlot.Refresh();
				ResistanceRPlot.Refresh();
				return;
			}

			// 绘制测量值图
			var resistanceValues = ResistanceTestData.Select((x, i) => new { Index = i + 1, Value = x.ResistanceValue }).ToList();
			var xs = resistanceValues.Select(x => (double)x.Index).ToArray();
			var ys = resistanceValues.Select(x => x.Value).ToArray();
			ResistanceMeasurementPlot.Plot.Add.Scatter(xs, ys);
			
			_logger?.Debug($"电阻测量值图绘制完成，点数: {xs.Length}");

			// 绘制XBar图
			if (ResistanceXBarData.Count > 0)
			{
				var xbarXs = ResistanceXBarData.Select(x => (double)x.SampleGroupNumber).ToArray();
				var xbarYs = ResistanceXBarData.Select(x => x.XBar).ToArray();
				ResistanceXBarPlot.Plot.Add.Scatter(xbarXs, xbarYs);

				// 添加控制限线并更新属性
				var firstData = ResistanceXBarData.First();
				ResistanceXBarCL = firstData.XBarCL;
				ResistanceXBarUCL = firstData.XBarUCL;
				ResistanceXBarLCL = firstData.XBarLCL;
				
				// CL - 绿色中心线
				ResistanceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarCL, color: ScottPlot.Color.FromHex("#00AA00"), width: 2, pattern: LinePattern.Solid);
				// UCL - 红色上控制限
				ResistanceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarUCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
				// LCL - 红色下控制限
				ResistanceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarLCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);

				_logger?.Debug($"电阻XBar图绘制完成，组数: {xbarXs.Length}, CL={firstData.XBarCL:F4}, UCL={firstData.XBarUCL:F4}, LCL={firstData.XBarLCL:F4}");
			}

			// 绘制R图
			if (ResistanceRData.Count > 0)
			{
				var rXs = ResistanceRData.Select(x => (double)x.SampleGroupNumber).ToArray();
				var rYs = ResistanceRData.Select(x => x.Range).ToArray();
				ResistanceRPlot.Plot.Add.Scatter(rXs, rYs);

				// 添加控制限线并更新属性
				var firstData = ResistanceRData.First();
				ResistanceRCL = firstData.RCL;
				ResistanceRUCL = firstData.RUCL;
				ResistanceRLCL = firstData.RLCL;
				
				// CL - 绿色中心线
				ResistanceRPlot.Plot.Add.HorizontalLine(firstData.RCL, color: ScottPlot.Color.FromHex("#00AA00"), width: 2, pattern: LinePattern.Solid);
				// UCL - 红色上控制限
				ResistanceRPlot.Plot.Add.HorizontalLine(firstData.RUCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
				// LCL - 红色下控制限(通常为0)
				ResistanceRPlot.Plot.Add.HorizontalLine(firstData.RLCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);

				_logger?.Debug($"电阻R图绘制完成，组数: {rXs.Length}, CL={firstData.RCL:F4}, UCL={firstData.RUCL:F4}, LCL={firstData.RLCL:F4}");
			}

			// 自动缩放坐标轴
			ResistanceMeasurementPlot.Plot.Axes.AutoScale();
			ResistanceXBarPlot.Plot.Axes.AutoScale();
			ResistanceRPlot.Plot.Axes.AutoScale();

			ResistanceMeasurementPlot.Refresh();
			ResistanceXBarPlot.Refresh();
			ResistanceRPlot.Refresh();
			_logger?.Info("电阻图表更新完成");
		});
	}

	/// <summary>
	/// 更新高度图表
	/// </summary>
	private void UpdateHeightPlots()
	{
		Dispatcher.UIThread.Post(() =>
		{
			// 清空图表
			HeightMeasurementPlot.Plot.Clear();
			HeightXBarPlot.Plot.Clear();
			HeightRPlot.Plot.Clear();

			if (HeightTestData.Count == 0)
			{
				HeightMeasurementPlot.Refresh();
				HeightXBarPlot.Refresh();
				HeightRPlot.Refresh();
				return;
			}

			// 绘制测量值图
			var heightValues = HeightTestData.Select((x, i) => new { Index = i + 1, Value = x.HeightValue }).ToList();
			var xs = heightValues.Select(x => (double)x.Index).ToArray();
			var ys = heightValues.Select(x => x.Value).ToArray();
			HeightMeasurementPlot.Plot.Add.Scatter(xs, ys);

			// 绘制XBar图
			if (HeightXBarData.Count > 0)
			{
				var xbarXs = HeightXBarData.Select(x => (double)x.SampleGroupNumber).ToArray();
				var xbarYs = HeightXBarData.Select(x => x.XBar).ToArray();
				HeightXBarPlot.Plot.Add.Scatter(xbarXs, xbarYs);

				// 添加控制限线并更新属性
				var firstData = HeightXBarData.First();
				HeightXBarCL = firstData.XBarCL;
				HeightXBarUCL = firstData.XBarUCL;
				HeightXBarLCL = firstData.XBarLCL;
				
				// CL - 绿色中心线
				HeightXBarPlot.Plot.Add.HorizontalLine(firstData.XBarCL, color: ScottPlot.Color.FromHex("#00AA00"), width: 2, pattern: LinePattern.Solid);
				// UCL - 红色上控制限
				HeightXBarPlot.Plot.Add.HorizontalLine(firstData.XBarUCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
				// LCL - 红色下控制限
				HeightXBarPlot.Plot.Add.HorizontalLine(firstData.XBarLCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
			}

			// 绘制R图
			if (HeightRData.Count > 0)
			{
				var rXs = HeightRData.Select(x => (double)x.SampleGroupNumber).ToArray();
				var rYs = HeightRData.Select(x => x.Range).ToArray();
				HeightRPlot.Plot.Add.Scatter(rXs, rYs);

				// 添加控制限线并更新属性
				var firstData = HeightRData.First();
				HeightRCL = firstData.RCL;
				HeightRUCL = firstData.RUCL;
				HeightRLCL = firstData.RLCL;
				
				// CL - 绿色中心线
				HeightRPlot.Plot.Add.HorizontalLine(firstData.RCL, color: ScottPlot.Color.FromHex("#00AA00"), width: 2, pattern: LinePattern.Solid);
				// UCL - 红色上控制限
				HeightRPlot.Plot.Add.HorizontalLine(firstData.RUCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
				// LCL - 红色下控制限
				HeightRPlot.Plot.Add.HorizontalLine(firstData.RLCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
			}

			// 自动缩放坐标轴
			HeightMeasurementPlot.Plot.Axes.AutoScale();
			HeightXBarPlot.Plot.Axes.AutoScale();
			HeightRPlot.Plot.Axes.AutoScale();

			HeightMeasurementPlot.Refresh();
			HeightXBarPlot.Refresh();
			HeightRPlot.Refresh();
		});
	}

	/// <summary>
	/// 更新差值图表
	/// </summary>
	private void UpdateDifferencePlots()
	{
		Dispatcher.UIThread.Post(() =>
		{
			// 清空图表
			DifferenceMeasurementPlot.Plot.Clear();
			DifferenceXBarPlot.Plot.Clear();
			DifferenceRPlot.Plot.Clear();

			if (DifferenceTestData.Count == 0)
			{
				DifferenceMeasurementPlot.Refresh();
				DifferenceXBarPlot.Refresh();
				DifferenceRPlot.Refresh();
				return;
			}

			// 绘制测量值图
			var diffValues = DifferenceTestData.Select((x, i) => new { Index = i + 1, Value = x.DifferenceValue }).ToList();
			var xs = diffValues.Select(x => (double)x.Index).ToArray();
			var ys = diffValues.Select(x => x.Value).ToArray();
			DifferenceMeasurementPlot.Plot.Add.Scatter(xs, ys);

			// 绘制XBar图
			if (DifferenceXBarData.Count > 0)
			{
				var xbarXs = DifferenceXBarData.Select(x => (double)x.SampleGroupNumber).ToArray();
				var xbarYs = DifferenceXBarData.Select(x => x.XBar).ToArray();
				DifferenceXBarPlot.Plot.Add.Scatter(xbarXs, xbarYs);

				// 添加控制限线并更新属性
				var firstData = DifferenceXBarData.First();
				DifferenceXBarCL = firstData.XBarCL;
				DifferenceXBarUCL = firstData.XBarUCL;
				DifferenceXBarLCL = firstData.XBarLCL;
				
				// CL - 绿色中心线
				DifferenceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarCL, color: ScottPlot.Color.FromHex("#00AA00"), width: 2, pattern: LinePattern.Solid);
				// UCL - 红色上控制限
				DifferenceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarUCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
				// LCL - 红色下控制限
				DifferenceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarLCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
			}

			// 绘制R图
			if (DifferenceRData.Count > 0)
			{
				var rXs = DifferenceRData.Select(x => (double)x.SampleGroupNumber).ToArray();
				var rYs = DifferenceRData.Select(x => x.Range).ToArray();
				DifferenceRPlot.Plot.Add.Scatter(rXs, rYs);

				// 添加控制限线并更新属性
				var firstData = DifferenceRData.First();
				DifferenceRCL = firstData.RCL;
				DifferenceRUCL = firstData.RUCL;
				DifferenceRLCL = firstData.RLCL;
				
				// CL - 绿色中心线
				DifferenceRPlot.Plot.Add.HorizontalLine(firstData.RCL, color: ScottPlot.Color.FromHex("#00AA00"), width: 2, pattern: LinePattern.Solid);
				// UCL - 红色上控制限
				DifferenceRPlot.Plot.Add.HorizontalLine(firstData.RUCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
				// LCL - 红色下控制限
				DifferenceRPlot.Plot.Add.HorizontalLine(firstData.RLCL, color: ScottPlot.Color.FromHex("#FF0000"), width: 2, pattern: LinePattern.Dashed);
			}

			// 自动缩放坐标轴
			DifferenceMeasurementPlot.Plot.Axes.AutoScale();
			DifferenceXBarPlot.Plot.Axes.AutoScale();
			DifferenceRPlot.Plot.Axes.AutoScale();

			DifferenceMeasurementPlot.Refresh();
			DifferenceXBarPlot.Refresh();
			DifferenceRPlot.Refresh();
		});
	}

	/// <summary>
	/// 添加测试数据
	/// </summary>
	public void AddTestData(TestData data)
	{
		_testDataService.AddTestData(data);
	}

	/// <summary>
	/// 清空所有数据
	/// </summary>
	public void ClearAllData()
	{
		_testDataService.ClearAllData();
		ResistanceTestData.Clear();
		HeightTestData.Clear();
		DifferenceTestData.Clear();
		ResistanceXBarData.Clear();
		ResistanceRData.Clear();
		HeightXBarData.Clear();
		HeightRData.Clear();
		DifferenceXBarData.Clear();
		DifferenceRData.Clear();
		ResistanceHeightTableData.Clear();
		DifferenceTableData.Clear();
	}

	/// <summary>
	/// 切换电阻行可见性
	/// </summary>
	public void ToggleResistanceRowVisibility()
	{
		IsResistanceRowVisible = !IsResistanceRowVisible;
	}

	/// <summary>
	/// 切换高度行可见性
	/// </summary>
	public void ToggleHeightRowVisibility()
	{
		IsHeightRowVisible = !IsHeightRowVisible;
	}

	/// <summary>
	/// 切换差值行可见性
	/// </summary>
	public void ToggleDifferenceRowVisibility()
	{
		IsDifferenceRowVisible = !IsDifferenceRowVisible;
	}

	/// <summary>
	/// 退出最大化
	/// </summary>
	public void ExitMaximize()
	{
		IsMaximized = false;
		MaximizedPlotTitle = "";
	}
}

/// <summary>
/// 电阻统计指标
/// </summary>
public partial class ResistanceMetrics : ObservableObject
{
	[ObservableProperty]
	private double average;

	[ObservableProperty]
	private double min;

	[ObservableProperty]
	private double max;

	[ObservableProperty]
	private double stdDev;

	[ObservableProperty]
	private int oKCount;

	[ObservableProperty]
	private int nGCount;

	[ObservableProperty]
	private double oKRate;
}

/// <summary>
/// 高度统计指标
/// </summary>
public partial class HeightMetrics : ObservableObject
{
	[ObservableProperty]
	private double average;

	[ObservableProperty]
	private double min;

	[ObservableProperty]
	private double max;

	[ObservableProperty]
	private double stdDev;

	[ObservableProperty]
	private int oKCount;

	[ObservableProperty]
	private int nGCount;

	[ObservableProperty]
	private double oKRate;
}

/// <summary>
/// 差值统计指标
/// </summary>
public partial class DifferenceMetrics : ObservableObject
{
	[ObservableProperty]
	private double average;

	[ObservableProperty]
	private double min;

	[ObservableProperty]
	private double max;

	[ObservableProperty]
	private double stdDev;

	[ObservableProperty]
	private int oKCount;

	[ObservableProperty]
	private int nGCount;

	[ObservableProperty]
	private double oKRate;
}
