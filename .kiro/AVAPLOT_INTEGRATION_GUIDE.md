# AvaPlot 图表集成指南

## 📋 概述

已成功将 **ScottPlot/AvaPlot** 图表库集成到新主界面中。AvaPlot 是一个高性能的图表库，适合实时数据显示。

## 🎯 集成内容

### 1. 视图模型更新 (NewMainPageViewModel.cs)

**新增功能**:
- 9个 AvaPlot 图表对象（电阻、高度、差值各3个）
- 图表初始化方法
- 图表更新方法
- 图表获取方法

**关键方法**:
```csharp
// 初始化所有图表
private void InitializePlots()

// 设置图表标题和标签
private void SetupPlotTitles()

// 获取图表对象
public AvaPlot GetResistanceMeasurementPlot()
public AvaPlot GetResistanceXBarPlot()
public AvaPlot GetResistanceRPlot()
// ... 高度和差值图表类似

// 更新图表数据
private void UpdateResistancePlots()
private void UpdateHeightPlots()
private void UpdateDifferencePlots()
```

### 2. 图表类型

#### 测量值图
- **类型**: 散点图 + 折线图
- **X轴**: 产品计数
- **Y轴**: 测量值（电阻/高度/差值）
- **用途**: 显示所有产品的测量值趋势

#### XBar图（样本平均值图）
- **类型**: 散点图 + 折线图 + 中心线
- **X轴**: 样本组号
- **Y轴**: 样本平均值
- **中心线**: 红色水平线表示总平均值
- **用途**: 监控过程平均值的变化趋势

#### R图（极差图）
- **类型**: 散点图 + 折线图 + 中心线
- **X轴**: 样本组号
- **Y轴**: 样本极差
- **中心线**: 红色水平线表示平均极差
- **用途**: 监控过程变异性

## 🔧 使用方法

### 1. 获取图表对象

```csharp
var viewModel = new NewMainPageViewModel();

// 获取电阻图表
var resistanceMeasurementPlot = viewModel.GetResistanceMeasurementPlot();
var resistanceXBarPlot = viewModel.GetResistanceXBarPlot();
var resistanceRPlot = viewModel.GetResistanceRPlot();

// 获取高度图表
var heightMeasurementPlot = viewModel.GetHeightMeasurementPlot();
// ... 类似

// 获取差值图表
var differenceMeasurementPlot = viewModel.GetDifferenceMeasurementPlot();
// ... 类似
```

### 2. 在XAML中使用

```xml
<!-- 使用 ContentControl 显示图表 -->
<ContentControl Content="{Binding ., Converter={StaticResource ResistanceMeasurementPlotConverter}}" 
                Height="150" Margin="0,10"/>
```

### 3. 添加数据后自动更新

```csharp
// 添加测试数据
var testData = new TestData { /* ... */ };
var service = App.Core.IOC.Get<TestDataCollectionService>();
service.AddTestData(testData);

// 图表会自动更新
// UpdateResistancePlots() 会被调用
// UpdateHeightPlots() 会被调用
// UpdateDifferencePlots() 会被调用
```

## 📊 图表绘制逻辑

### 测量值图绘制

```csharp
// 清空图表
_resistanceMeasurementPlot.Plot.Clear();

// 获取数据
var xs = ResistanceTestData.Select((x, i) => (double)(i + 1)).ToArray();
var ys = ResistanceTestData.Select(x => x.ResistanceValue).ToArray();

// 添加散点
_resistanceMeasurementPlot.Plot.Add.Scatter(xs, ys);

// 添加折线
_resistanceMeasurementPlot.Plot.Add.Line(xs, ys);

// 刷新显示
_resistanceMeasurementPlot.Refresh();
```

### XBar图绘制

```csharp
// 清空图表
_resistanceXBarPlot.Plot.Clear();

// 获取SPC数据
var xbarXs = ResistanceXBarData.Select(x => (double)x.SampleGroupNumber).ToArray();
var xbarYs = ResistanceXBarData.Select(x => x.XBar).ToArray();

// 添加散点和折线
_resistanceXBarPlot.Plot.Add.Scatter(xbarXs, xbarYs);
_resistanceXBarPlot.Plot.Add.Line(xbarXs, xbarYs);

// 添加中心线（平均值）
double avg = xbarYs.Average();
_resistanceXBarPlot.Plot.Add.HorizontalLine(avg, color: ScottPlot.Color.FromHex("#FF0000"));

// 刷新显示
_resistanceXBarPlot.Refresh();
```

### R图绘制

```csharp
// 清空图表
_resistanceRPlot.Plot.Clear();

// 获取SPC数据
var rXs = ResistanceRData.Select(x => (double)x.SampleGroupNumber).ToArray();
var rYs = ResistanceRData.Select(x => x.Range).ToArray();

// 添加散点和折线
_resistanceRPlot.Plot.Add.Scatter(rXs, rYs);
_resistanceRPlot.Plot.Add.Line(rXs, rYs);

// 添加中心线（平均极差）
double avg = rYs.Average();
_resistanceRPlot.Plot.Add.HorizontalLine(avg, color: ScottPlot.Color.FromHex("#FF0000"));

// 刷新显示
_resistanceRPlot.Refresh();
```

## 🎨 图表样式

### 颜色配置

| 元素 | 颜色 | 说明 |
|------|------|------|
| 散点 | 蓝色 | 数据点 |
| 折线 | 蓝色 | 连接线 |
| 中心线 | 红色 (#FF0000) | 平均值或平均极差 |

### 尺寸配置

| 元素 | 值 | 说明 |
|------|-----|------|
| 图表宽度 | 400px | 每个图表的宽度 |
| 图表高度 | 200px | 每个图表的高度 |
| 显示高度 | 150px | XAML中显示的高度 |

## 🔄 数据更新流程

```
添加测试数据
    ↓
TestDataCollectionService.AddTestData()
    ↓
自动计算SPC数据
    ↓
NewMainPageViewModel 检测到数据变化
    ↓
调用 UpdateResistancePlots()
调用 UpdateHeightPlots()
调用 UpdateDifferencePlots()
    ↓
清空图表
    ↓
重新绘制数据
    ↓
调用 Refresh() 刷新显示
    ↓
UI 自动更新
```

## 📈 SPC 控制限计算

### 样本大小为 5 的常数

```csharp
// 对于样本大小 n=5
double A2 = 0.577;  // XBar 图常数
double D3 = 0;      // R 图下限常数
double D4 = 2.114;  // R 图上限常数

// XBar 图控制限
double UCL_XBar = XBar_avg + A2 * R_avg;
double LCL_XBar = XBar_avg - A2 * R_avg;

// R 图控制限
double UCL_R = D4 * R_avg;
double LCL_R = D3 * R_avg;
```

### 添加控制限到图表

```csharp
// 添加上控制限
_resistanceXBarPlot.Plot.Add.HorizontalLine(UCL_XBar, 
    color: ScottPlot.Color.FromHex("#FF6600"), 
    lineStyle: LineStyle.Dashed);

// 添加下控制限
_resistanceXBarPlot.Plot.Add.HorizontalLine(LCL_XBar, 
    color: ScottPlot.Color.FromHex("#FF6600"), 
    lineStyle: LineStyle.Dashed);

// 添加中心线
_resistanceXBarPlot.Plot.Add.HorizontalLine(XBar_avg, 
    color: ScottPlot.Color.FromHex("#FF0000"));
```

## 🧪 测试数据

### 生成测试数据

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

## 🔧 后续优化

### 1. 添加控制限

```csharp
// 在 UpdateResistancePlots() 中添加
double UCL = avg + 2 * stdDev;
double LCL = avg - 2 * stdDev;
_resistanceXBarPlot.Plot.Add.HorizontalLine(UCL, lineStyle: LineStyle.Dashed);
_resistanceXBarPlot.Plot.Add.HorizontalLine(LCL, lineStyle: LineStyle.Dashed);
```

### 2. 添加图例

```csharp
// 为数据系列添加标签
var scatter = _resistanceMeasurementPlot.Plot.Add.Scatter(xs, ys);
scatter.LegendText = "测量值";

// 显示图例
_resistanceMeasurementPlot.Plot.Legend.IsVisible = true;
```

### 3. 自定义颜色

```csharp
// 根据测试结果着色
var okColor = ScottPlot.Color.FromHex("#00AA00");  // 绿色
var ngColor = ScottPlot.Color.FromHex("#FF0000");  // 红色

// 为不同的点着不同的颜色
for (int i = 0; i < ResistanceTestData.Count; i++)
{
    var color = ResistanceTestData[i].ResistanceResult == 1 ? okColor : ngColor;
    // 绘制点
}
```

### 4. 交互功能

```csharp
// 启用缩放
_resistanceMeasurementPlot.Plot.Axes.AutoScale();

// 启用平移
_resistanceMeasurementPlot.Interaction.Draggable = true;

// 启用滚轮缩放
_resistanceMeasurementPlot.Interaction.ScrollWheelZoom = true;
```

## 📝 常见问题

### Q: 图表不显示数据？
A: 确保调用了 `Refresh()` 方法来刷新显示。

### Q: 如何清空图表？
A: 调用 `Plot.Clear()` 方法清空所有数据。

### Q: 如何改变线条颜色？
A: 使用 `ScottPlot.Color.FromHex()` 指定颜色。

### Q: 如何添加图例？
A: 为数据系列设置 `LegendText` 属性，然后启用 `Legend.IsVisible`。

## 🔗 相关文件

| 文件 | 说明 |
|------|------|
| Views/Curves/NewMainPageViewModel.cs | 视图模型（包含图表逻辑） |
| Views/Curves/NewMainPage.axaml | 主界面视图 |
| Views/Curves/NewMainPage.axaml.cs | 代码后置 |
| Models/TestData.cs | 数据模型 |
| Serives/TestDataCollectionService.cs | 数据采集服务 |

## 📚 ScottPlot 文档

- 官方文档: https://scottplot.net/
- Avalonia 集成: https://scottplot.net/cookbook/avalonia/
- 图表类型: https://scottplot.net/cookbook/

---

**创建日期**: 2026-01-15
**版本**: 1.0
**状态**: 完成 ✅
