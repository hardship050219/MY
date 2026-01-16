using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CurveCollect.APP.Models;
using INET.Tools;
using SqlSugar;
using ZC;
using ZC.IOC;

namespace CurveCollect.APP.Serives;

/// <summary>
/// 测试数据采集服务
/// 负责收集、存储和统计测试数据
/// </summary>
public partial class TestDataCollectionService : ObservableObject
{
	private readonly AppLogger? _logger;
	private readonly ISqlSugarClient _dbClient;
	private int _resistanceHeightCounter = 0; // 电阻+高度设备的产品计数器
	private int _differenceCounter = 0; // 差值设备的产品计数器
	private const int SPC_SAMPLE_SIZE = 5; // SPC样本大小

	/// <summary>
	/// 所有测试数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> allTestData = new();

	/// <summary>
	/// 电阻测试数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> resistanceTestData = new();

	/// <summary>
	/// 高度测试数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> heightTestData = new();

	/// <summary>
	/// 差值测试数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<TestData> differenceTestData = new();

	/// <summary>
	/// 电阻SPC数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> resistanceSPCData = new();

	/// <summary>
	/// 高度SPC数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> heightSPCData = new();

	/// <summary>
	/// 差值SPC数据
	/// </summary>
	[ObservableProperty]
	private ObservableCollection<SPCData> differenceSPCData = new();

	/// <summary>
	/// 统计信息
	/// </summary>
	[ObservableProperty]
	private TestStatistics statistics = new();

	public TestDataCollectionService(
		[Inject(Name = "TestDataCollectionService")]AppLogger? logger = null,
		ISqlSugarClient? dbClient = null)
	{
		_logger = logger;
		_dbClient = dbClient ?? throw new ArgumentNullException(nameof(dbClient));
		
		// 从数据库加载最新的产品序号
		LoadProductCounter();
	}

	/// <summary>
	/// 从数据库加载产品计数器
	/// </summary>
	private void LoadProductCounter()
	{
		try
		{
			// 加载电阻+高度设备的计数器
			var maxResistanceHeightNumber = _dbClient.Queryable<ResistanceHeightRecord>()
				.Max(x => x.ProductNumber);
			_resistanceHeightCounter = maxResistanceHeightNumber;
			_logger?.Info($"从数据库加载电阻+高度产品计数器: {_resistanceHeightCounter}");

			// 加载差值设备的计数器
			var maxDifferenceNumber = _dbClient.Queryable<DifferenceRecord>()
				.Max(x => x.ProductNumber);
			_differenceCounter = maxDifferenceNumber;
			_logger?.Info($"从数据库加载差值产品计数器: {_differenceCounter}");
		}
		catch (Exception ex)
		{
			_logger?.Error($"加载产品计数器失败: {ex.Message}");
			_resistanceHeightCounter = 0;
			_differenceCounter = 0;
		}
	}

	/// <summary>
	/// 添加新的测试数据
	/// </summary>
	public void AddTestData(TestData data)
	{
		try
		{
			// 判断是哪个设备的数据
			bool isResistanceHeight = data.ResistanceResult > 0 || data.HeightResult > 0;
			bool isDifference = data.DifferenceResult > 0;

			if (isResistanceHeight)
			{
				// 电阻+高度设备数据
				_resistanceHeightCounter++;
				data.ProductNumber = _resistanceHeightCounter;
				data.TestTime = DateTime.Now;

				AllTestData.Add(data);
				
				if (data.ResistanceResult > 0)
					ResistanceTestData.Add(data);
				
				if (data.HeightResult > 0)
					HeightTestData.Add(data);

				// 保存到电阻+高度数据表
				SaveToResistanceHeightDatabase(data);

				_logger?.Info($"添加电阻+高度测试数据: 产品#{_resistanceHeightCounter}, 电阻={data.ResistanceValue:F2}MΩ, 高度={data.HeightValue:F2}mm");
			}
			else if (isDifference)
			{
				// 差值设备数据
				_differenceCounter++;
				data.ProductNumber = _differenceCounter;
				data.TestTime = DateTime.Now;

				AllTestData.Add(data);
				DifferenceTestData.Add(data);

				// 保存到差值数据表
				SaveToDifferenceDatabase(data);

				_logger?.Info($"添加差值测试数据: 产品#{_differenceCounter}, 差值={data.DifferenceValue:F2}mm");
			}

			// 更新统计信息
			UpdateStatistics();

			// 更新SPC数据
			UpdateSPCData();
			
			// 手动触发PropertyChanged事件以通知UI更新
			OnPropertyChanged(nameof(AllTestData));
			OnPropertyChanged(nameof(ResistanceTestData));
			OnPropertyChanged(nameof(HeightTestData));
			OnPropertyChanged(nameof(DifferenceTestData));
			OnPropertyChanged(nameof(ResistanceSPCData));
			OnPropertyChanged(nameof(HeightSPCData));
			OnPropertyChanged(nameof(DifferenceSPCData));
		}
		catch (Exception ex)
		{
			_logger?.Error($"添加测试数据失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 保存电阻+高度数据到数据库
	/// </summary>
	private void SaveToResistanceHeightDatabase(TestData data)
	{
		try
		{
			var record = new ResistanceHeightRecord
			{
				ProductNumber = data.ProductNumber,
				ProductModel = data.ProductModel,
				ResistanceValue = data.ResistanceValue,
				ResistanceResult = data.ResistanceResult,
				HeightValue = data.HeightValue,
				HeightResult = data.HeightResult,
				OverallResult = data.OverallResult,
				TestTime = data.TestTime,
				CreateTime = DateTime.Now
			};

			_dbClient.Insertable(record).ExecuteCommand();
			_logger?.Debug($"电阻+高度测试数据已保存到数据库: ID={record.Id}");
		}
		catch (Exception ex)
		{
			_logger?.Error($"保存电阻+高度数据到数据库失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 保存差值数据到数据库
	/// </summary>
	private void SaveToDifferenceDatabase(TestData data)
	{
		try
		{
			var record = new DifferenceRecord
			{
				ProductNumber = data.ProductNumber,
				ProductModel = data.ProductModel,
				DifferenceValue = data.DifferenceValue,
				DifferenceResult = data.DifferenceResult,
				TestTime = data.TestTime,
				CreateTime = DateTime.Now
			};

			_dbClient.Insertable(record).ExecuteCommand();
			_logger?.Debug($"差值测试数据已保存到数据库: ID={record.Id}");
		}
		catch (Exception ex)
		{
			_logger?.Error($"保存差值数据到数据库失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 从数据库加载历史数据
	/// </summary>
	public void LoadHistoryData(int count = 100)
	{
		try
		{
			AllTestData.Clear();
			ResistanceTestData.Clear();
			HeightTestData.Clear();
			DifferenceTestData.Clear();

			// 加载电阻+高度数据
			var resistanceHeightRecords = _dbClient.Queryable<ResistanceHeightRecord>()
				.OrderByDescending(x => x.TestTime)
				.Take(count)
				.ToList();

			foreach (var record in resistanceHeightRecords.OrderBy(x => x.TestTime))
			{
				var data = new TestData
				{
					ProductNumber = record.ProductNumber,
					ProductModel = record.ProductModel,
					ResistanceValue = record.ResistanceValue,
					ResistanceResult = record.ResistanceResult,
					HeightValue = record.HeightValue,
					HeightResult = record.HeightResult,
					DifferenceValue = 0,
					DifferenceResult = 0,
					TestTime = record.TestTime
				};

				AllTestData.Add(data);
				
				if (data.ResistanceResult > 0)
					ResistanceTestData.Add(data);
				
				if (data.HeightResult > 0)
					HeightTestData.Add(data);
			}

			// 加载差值数据
			var differenceRecords = _dbClient.Queryable<DifferenceRecord>()
				.OrderByDescending(x => x.TestTime)
				.Take(count)
				.ToList();

			foreach (var record in differenceRecords.OrderBy(x => x.TestTime))
			{
				var data = new TestData
				{
					ProductNumber = record.ProductNumber,
					ProductModel = record.ProductModel,
					ResistanceValue = 0,
					ResistanceResult = 0,
					HeightValue = 0,
					HeightResult = 0,
					DifferenceValue = record.DifferenceValue,
					DifferenceResult = record.DifferenceResult,
					TestTime = record.TestTime
				};

				AllTestData.Add(data);
				DifferenceTestData.Add(data);
			}

			UpdateStatistics();
			UpdateSPCData();

			_logger?.Info($"从数据库加载了 {resistanceHeightRecords.Count} 条电阻+高度数据和 {differenceRecords.Count} 条差值数据");
		}
		catch (Exception ex)
		{
			_logger?.Error($"加载历史数据失败: {ex.Message}");
		}
	}

	/// <summary>
	/// 更新统计信息
	/// </summary>
	private void UpdateStatistics()
	{
		if (AllTestData.Count == 0)
			return;

		var stats = new TestStatistics();

		// 电阻统计
		if (ResistanceTestData.Count > 0)
		{
			var resistanceValues = ResistanceTestData.Select(x => x.ResistanceValue).ToList();
			stats.ResistanceAverage = resistanceValues.Average();
			stats.ResistanceMin = resistanceValues.Min();
			stats.ResistanceMax = resistanceValues.Max();
			stats.ResistanceStdDev = CalculateStdDev(resistanceValues);
			stats.ResistanceOKCount = ResistanceTestData.Count(x => x.ResistanceResult == 1);
			stats.ResistanceNGCount = ResistanceTestData.Count(x => x.ResistanceResult == 2);
		}

		// 高度统计
		if (HeightTestData.Count > 0)
		{
			var heightValues = HeightTestData.Select(x => x.HeightValue).ToList();
			stats.HeightAverage = heightValues.Average();
			stats.HeightMin = heightValues.Min();
			stats.HeightMax = heightValues.Max();
			stats.HeightStdDev = CalculateStdDev(heightValues);
			stats.HeightOKCount = HeightTestData.Count(x => x.HeightResult == 1);
			stats.HeightNGCount = HeightTestData.Count(x => x.HeightResult == 2);
		}

		// 差值统计
		if (DifferenceTestData.Count > 0)
		{
			var diffValues = DifferenceTestData.Select(x => x.DifferenceValue).ToList();
			stats.DifferenceAverage = diffValues.Average();
			stats.DifferenceMin = diffValues.Min();
			stats.DifferenceMax = diffValues.Max();
			stats.DifferenceStdDev = CalculateStdDev(diffValues);
			stats.DifferenceOKCount = DifferenceTestData.Count(x => x.DifferenceResult == 1);
			stats.DifferenceNGCount = DifferenceTestData.Count(x => x.DifferenceResult == 2);
		}

		// 总体统计
		stats.TotalCount = AllTestData.Count;
		stats.OKCount = AllTestData.Count(x => x.OverallResult == 1);
		stats.NGCount = AllTestData.Count(x => x.OverallResult == 2);
		stats.OKRate = stats.TotalCount > 0 ? (stats.OKCount * 100.0 / stats.TotalCount) : 0;

		Statistics = stats;
	}

	/// <summary>
	/// 更新SPC数据
	/// </summary>
	private void UpdateSPCData()
	{
		// 电阻SPC数据
		ResistanceSPCData.Clear();
		GenerateSPCData(ResistanceTestData.Select(x => x.ResistanceValue).ToList(), ResistanceSPCData);

		// 高度SPC数据
		HeightSPCData.Clear();
		GenerateSPCData(HeightTestData.Select(x => x.HeightValue).ToList(), HeightSPCData);

		// 差值SPC数据
		DifferenceSPCData.Clear();
		GenerateSPCData(DifferenceTestData.Select(x => x.DifferenceValue).ToList(), DifferenceSPCData);
	}

	/// <summary>
	/// 生成SPC数据
	/// </summary>
	private void GenerateSPCData(List<double> values, ObservableCollection<SPCData> spcDataCollection)
	{
		if (values.Count == 0)
			return;

		// 按样本大小分组
		for (int i = 0; i < values.Count; i += SPC_SAMPLE_SIZE)
		{
			var sampleGroup = values.Skip(i).Take(SPC_SAMPLE_SIZE).ToList();
			
			if (sampleGroup.Count == 0)
				continue;

			var spcData = new SPCData
			{
				SampleGroupNumber = (i / SPC_SAMPLE_SIZE) + 1,
				Samples = sampleGroup,
				XBar = sampleGroup.Average(),
				Range = sampleGroup.Max() - sampleGroup.Min()
			};

			spcDataCollection.Add(spcData);
		}

		// 计算控制限
		CalculateControlLimits(spcDataCollection);
	}

	/// <summary>
	/// 计算SPC控制限
	/// </summary>
	private void CalculateControlLimits(ObservableCollection<SPCData> spcDataCollection)
	{
		if (spcDataCollection.Count == 0)
			return;

		// SPC常数(样本大小n=5)
		const double A2 = 0.577;  // XBar图控制限系数
		const double D3 = 0.0;    // R图下控制限系数
		const double D4 = 2.114;  // R图上控制限系数

		// 计算XBar的平均值(中心线CL)
		double xBarCL = spcDataCollection.Average(x => x.XBar);

		// 计算R的平均值(中心线CL)
		double rCL = spcDataCollection.Average(x => x.Range);

		// 计算XBar图的控制限
		double xBarUCL = xBarCL + A2 * rCL;
		double xBarLCL = xBarCL - A2 * rCL;

		// 计算R图的控制限
		double rUCL = D4 * rCL;
		double rLCL = D3 * rCL;

		// 为每个SPC数据点设置控制限
		foreach (var spcData in spcDataCollection)
		{
			// XBar图控制限
			spcData.XBarCL = xBarCL;
			spcData.XBarUCL = xBarUCL;
			spcData.XBarLCL = xBarLCL;

			// R图控制限
			spcData.RCL = rCL;
			spcData.RUCL = rUCL;
			spcData.RLCL = rLCL;

			// 判断是否超出控制限
			spcData.IsOutOfControl = spcData.XBar > xBarUCL || spcData.XBar < xBarLCL;
		}

		_logger?.Debug($"控制限计算完成: XBar CL={xBarCL:F4}, UCL={xBarUCL:F4}, LCL={xBarLCL:F4}; R CL={rCL:F4}, UCL={rUCL:F4}, LCL={rLCL:F4}");
	}

	/// <summary>
	/// 计算标准差
	/// </summary>
	private double CalculateStdDev(List<double> values)
	{
		if (values.Count < 2)
			return 0;

		double average = values.Average();
		double sumOfSquares = values.Sum(x => Math.Pow(x - average, 2));
		return Math.Sqrt(sumOfSquares / (values.Count - 1));
	}

	/// <summary>
	/// 清空所有数据
	/// </summary>
	public void ClearAllData()
	{
		AllTestData.Clear();
		ResistanceTestData.Clear();
		HeightTestData.Clear();
		DifferenceTestData.Clear();
		ResistanceSPCData.Clear();
		HeightSPCData.Clear();
		DifferenceSPCData.Clear();
		_resistanceHeightCounter = 0;
		_differenceCounter = 0;
		Statistics = new TestStatistics();
		_logger?.Info("已清空所有测试数据");
	}

	/// <summary>
	/// 导出数据到CSV
	/// </summary>
	public Result ExportToCSV(string filePath)
	{
		try
		{
			using (var writer = new StreamWriter(filePath))
			{
				// 写入标题
				writer.WriteLine("产品序号,产品型号,电阻(MΩ),高度(mm),差值(mm),电阻结果,高度结果,差值结果,总体结果,测试时间");

				// 写入数据
				foreach (var data in AllTestData)
				{
					writer.WriteLine($"{data.ProductNumber},{data.ProductModel},{data.ResistanceValue:F4}," +
						$"{data.HeightValue:F4},{data.DifferenceValue:F4}," +
						$"{GetResultText(data.ResistanceResult)},{GetResultText(data.HeightResult)}," +
						$"{GetResultText(data.DifferenceResult)},{data.ResultText},{data.TestTime:yyyy-MM-dd HH:mm:ss}");
				}
			}

			_logger?.Info($"数据已导出到: {filePath}");
			return Result.OK;
		}
		catch (Exception ex)
		{
			_logger?.Error($"导出数据失败: {ex.Message}");
			return Result.Err($"导出失败: {ex.Message}");
		}
	}

	private string GetResultText(short result) => result switch
	{
		1 => "OK",
		2 => "NG",
		_ => "未测试"
	};
}

/// <summary>
/// 测试统计信息
/// </summary>
public partial class TestStatistics : ObservableObject
{
	[ObservableProperty]
	private int totalCount;

	[ObservableProperty]
	private int oKCount;

	[ObservableProperty]
	private int nGCount;

	[ObservableProperty]
	private double oKRate;

	// 电阻统计
	[ObservableProperty]
	private double resistanceAverage;

	[ObservableProperty]
	private double resistanceMin;

	[ObservableProperty]
	private double resistanceMax;

	[ObservableProperty]
	private double resistanceStdDev;

	[ObservableProperty]
	private int resistanceOKCount;

	[ObservableProperty]
	private int resistanceNGCount;

	// 高度统计
	[ObservableProperty]
	private double heightAverage;

	[ObservableProperty]
	private double heightMin;

	[ObservableProperty]
	private double heightMax;

	[ObservableProperty]
	private double heightStdDev;

	[ObservableProperty]
	private int heightOKCount;

	[ObservableProperty]
	private int heightNGCount;

	// 差值统计
	[ObservableProperty]
	private double differenceAverage;

	[ObservableProperty]
	private double differenceMin;

	[ObservableProperty]
	private double differenceMax;

	[ObservableProperty]
	private double differenceStdDev;

	[ObservableProperty]
	private int differenceOKCount;

	[ObservableProperty]
	private int differenceNGCount;
}
