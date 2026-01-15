# 新主界面 - 快速参考

## 🎯 核心类

### TestData - 测试数据

```csharp
var testData = new TestData
{
    ProductNumber = 1,                  // 产品序号（自动分配）
    ProductModel = "产品-001",          // 产品型号
    ResistanceValue = 12.5,             // 电阻值(MΩ)
    HeightValue = 50.2,                 // 高度值(mm)
    DifferenceValue = 0.8,              // 差值(mm)
    ResistanceResult = 1,               // 电阻结果(1=OK, 2=NG)
    HeightResult = 1,                   // 高度结果(1=OK, 2=NG)
    DifferenceResult = 1,               // 差值结果(1=OK, 2=NG)
    TestTime = DateTime.Now             // 测试时间（自动设置）
};
```

### SPCData - SPC统计数据

```csharp
var spcData = new SPCData
{
    SampleGroupNumber = 1,              // 样本组号
    XBar = 12.3,                        // 样本平均值
    Range = 0.5,                        // 样本极差
    Samples = new List<double> { ... }, // 样本数据
    IsOutOfControl = false              // 是否超出控制限
};
```

## 📊 数据采集服务

### 添加测试数据

```csharp
var service = App.Core.IOC.Get<TestDataCollectionService>();
service.AddTestData(testData);
```

### 清空所有数据

```csharp
service.ClearAllData();
```

### 导出到CSV

```csharp
var result = service.ExportToCSV("C:\\data\\results.csv");
if (result.IsOk())
{
    Console.WriteLine("导出成功");
}
```

## 🎨 视图模型

### 获取视图模型

```csharp
var viewModel = new NewMainPageViewModel();
```

### 添加测试数据

```csharp
viewModel.AddTestData(testData);
```

### 清空数据

```csharp
viewModel.ClearAllData();
```

## 📈 数据绑定

### 在XAML中绑定

```xml
<!-- 电阻测试数据 -->
<DataGrid ItemsSource="{Binding ResistanceTestData}" />

<!-- 电阻XBar数据 -->
<oxy:PlotView Model="{Binding ResistanceXBarPlotModel}" />

<!-- 统计信息 -->
<TextBlock Text="{Binding Statistics.ResistanceAverage, StringFormat=F4}" />
```

## 🔄 集成到PLC服务

### 在BasePlcService中

```csharp
// 获取服务
var testDataService = App.Core.IOC.Get<TestDataCollectionService>();

// 创建测试数据
var testData = new TestData
{
    ProductModel = "产品型号",
    ResistanceValue = resValue,
    HeightValue = heightValue,
    DifferenceValue = diffValue,
    ResistanceResult = (short)(resValue > 0 ? 1 : 2),
    HeightResult = heightResult,
    DifferenceResult = diffResult
};

// 添加数据
testDataService.AddTestData(testData);
```

## 📋 表格列

### 表格1：电阻和高度

| 列 | 绑定 | 格式 |
|-----|------|------|
| 产品序号 | ProductNumber | - |
| 产品型号 | ProductModel | - |
| 电阻(MΩ) | ResistanceValue | F4 |
| 高度(mm) | HeightValue | F4 |
| 测试结果 | ResultText | - |
| 测试时间 | TestTime | yyyy-MM-dd HH:mm:ss |

### 表格2：差值

| 列 | 绑定 | 格式 |
|-----|------|------|
| 产品序号 | ProductNumber | - |
| 产品型号 | ProductModel | - |
| 差值(mm) | DifferenceValue | F4 |
| 测试结果 | ResultText | - |
| 测试时间 | TestTime | yyyy-MM-dd HH:mm:ss |

## 📊 统计指标

### 访问统计信息

```csharp
var stats = viewModel.Statistics;

// 电阻统计
double resAvg = stats.ResistanceAverage;
double resMin = stats.ResistanceMin;
double resMax = stats.ResistanceMax;
double resStdDev = stats.ResistanceStdDev;
int resOK = stats.ResistanceOKCount;
int resNG = stats.ResistanceNGCount;

// 高度统计
double heightAvg = stats.HeightAverage;
// ... 类似

// 差值统计
double diffAvg = stats.DifferenceAverage;
// ... 类似

// 总体统计
int total = stats.TotalCount;
int ok = stats.OKCount;
int ng = stats.NGCount;
double okRate = stats.OKRate;
```

## 🎯 常见操作

### 操作1：添加单个产品数据

```csharp
var testData = new TestData
{
    ProductModel = "产品-001",
    ResistanceValue = 12.5,
    HeightValue = 50.2,
    DifferenceValue = 0.8,
    ResistanceResult = 1,
    HeightResult = 1,
    DifferenceResult = 1
};

var service = App.Core.IOC.Get<TestDataCollectionService>();
service.AddTestData(testData);
```

### 操作2：批量添加数据

```csharp
var service = App.Core.IOC.Get<TestDataCollectionService>();

for (int i = 0; i < 20; i++)
{
    var testData = new TestData
    {
        ProductModel = $"产品-{i+1:D3}",
        ResistanceValue = 10 + Random.Shared.NextDouble() * 5,
        HeightValue = 50 + Random.Shared.NextDouble() * 2,
        DifferenceValue = 0.5 + Random.Shared.NextDouble() * 0.3,
        ResistanceResult = (short)(Random.Shared.Next(10) > 1 ? 1 : 2),
        HeightResult = (short)(Random.Shared.Next(10) > 1 ? 1 : 2),
        DifferenceResult = (short)(Random.Shared.Next(10) > 1 ? 1 : 2)
    };
    
    service.AddTestData(testData);
}
```

### 操作3：导出数据

```csharp
var service = App.Core.IOC.Get<TestDataCollectionService>();
var result = service.ExportToCSV("C:\\data\\test_results.csv");

if (result.IsOk())
{
    Console.WriteLine("数据已导出");
}
else
{
    Console.WriteLine($"导出失败: {result.Message}");
}
```

### 操作4：获取统计信息

```csharp
var viewModel = new NewMainPageViewModel();

// 电阻指标
var resMetrics = viewModel.ResistanceMetrics;
Console.WriteLine($"电阻平均值: {resMetrics.Average:F4} MΩ");
Console.WriteLine($"电阻OK率: {resMetrics.OKRate:F2}%");

// 高度指标
var heightMetrics = viewModel.HeightMetrics;
Console.WriteLine($"高度平均值: {heightMetrics.Average:F4} mm");

// 差值指标
var diffMetrics = viewModel.DifferenceMetrics;
Console.WriteLine($"差值平均值: {diffMetrics.Average:F4} mm");
```

## 🔍 数据验证

### 检查测试结果

```csharp
var testData = new TestData { /* ... */ };

// 获取总体结果
short overallResult = testData.OverallResult;  // 1=OK, 2=NG, 0=未测试

// 获取结果文本
string resultText = testData.ResultText;  // "OK", "NG", "未测试"

// 获取结果颜色
string resultColor = testData.ResultColor;  // "#00AA00", "#FF0000", "#CCCCCC"
```

## 📈 SPC数据

### 访问SPC数据

```csharp
var viewModel = new NewMainPageViewModel();

// 电阻SPC数据
foreach (var spcData in viewModel.ResistanceXBarData)
{
    Console.WriteLine($"样本组 {spcData.SampleGroupNumber}:");
    Console.WriteLine($"  XBar: {spcData.XBar:F4}");
    Console.WriteLine($"  Range: {spcData.Range:F4}");
    Console.WriteLine($"  超出控制限: {spcData.IsOutOfControl}");
}
```

## 🎨 UI更新

### 自动更新

所有数据绑定都是自动的，当数据改变时UI会自动更新：

```csharp
// 添加数据后，UI自动更新
service.AddTestData(testData);

// 图表自动刷新
// 表格自动刷新
// 统计信息自动更新
```

## 📝 注意事项

1. **产品序号自动分配** - 不需要手动设置
2. **测试时间自动设置** - 添加数据时自动设置为当前时间
3. **SPC数据自动计算** - 添加数据后自动计算
4. **统计信息自动更新** - 添加数据后自动更新

## 🔗 相关文件

- `Models/TestData.cs` - 数据模型
- `Serives/TestDataCollectionService.cs` - 数据采集服务
- `Views/Curves/NewMainPageViewModel.cs` - 视图模型
- `Views/Curves/NewMainPage.axaml` - 主界面

---

**快速参考** | 版本 1.0 | 2026-01-15
