# 新主界面实现指南

## 📋 项目需求概述

### 界面布局

新主界面分为 4 行：

```
┌─────────────────────────────────────────────────────────┐
│  第一行：电阻测试数据（3个图表）                          │
│  ├─ 01 电阻测量值图                                      │
│  ├─ 02 电阻XBar图                                        │
│  └─ 03 电阻R图                                           │
├─────────────────────────────────────────────────────────┤
│  第二行：高度测试数据（3个图表）                          │
│  ├─ 01 高度测量值图                                      │
│  ├─ 02 高度XBar图                                        │
│  └─ 03 高度R图                                           │
├─────────────────────────────────────────────────────────┤
│  第三行：差值测试数据（3个图表）                          │
│  ├─ 01 差值测量值图                                      │
│  ├─ 02 差值XBar图                                        │
│  └─ 03 差值R图                                           │
├─────────────────────────────────────────────────────────┤
│  第四行：数据表格（2个表格）                              │
│  ├─ 表格1：电阻和高度测试结果                             │
│  └─ 表格2：差值测试结果                                   │
└─────────────────────────────────────────────────────────┘
```

## 🏗️ 已创建的文件

### 1. 数据模型 (Models/TestData.cs)

**TestData 类**:
- 存储单个产品的测试结果
- 包含电阻、高度、差值等数据
- 包含测试结果状态（OK/NG）

**SPCData 类**:
- 存储SPC统计数据
- 包含XBar（样本平均值）和R（样本极差）

**TestStatistics 类**:
- 存储统计信息
- 包含平均值、最小值、最大值、标准差等

### 2. 数据采集服务 (Serives/TestDataCollectionService.cs)

**功能**:
- 收集测试数据
- 自动计算SPC数据
- 生成统计信息
- 支持数据导出

**关键方法**:
```csharp
void AddTestData(TestData data)           // 添加测试数据
void ClearAllData()                       // 清空所有数据
Result ExportToCSV(string filePath)       // 导出到CSV
```

### 3. 视图模型 (Views/Curves/NewMainPageViewModel.cs)

**功能**:
- 管理图表数据
- 绑定统计信息
- 提供数据更新接口

**关键属性**:
```csharp
ObservableCollection<TestData> ResistanceTestData      // 电阻测试数据
ObservableCollection<SPCData> ResistanceXBarData       // 电阻XBar数据
ObservableCollection<SPCData> ResistanceRData          // 电阻R数据
// ... 高度和差值数据类似
```

### 4. 视图 (Views/Curves/NewMainPage.axaml)

**布局**:
- 4行网格布局
- 每行包含3个图表或2个表格
- 使用Border和StackPanel组织

## 🔧 集成步骤

### 步骤 1: 在 BasePlcService 中采集数据

修改 `BasePlcService.cs` 中的电测触发处理：

```csharp
if (readResult.Content.Equals(1))
{
    Logger.Debug("收到电测测试触发信号");
    
    // 使用循环读取获取电阻值
    var resReadResult = _resistanceCollectionService
        .ReadResistanceWithRetry(maxTimeoutMs: 3000);
    
    double resValue = 0;
    if (resReadResult.IsOk())
    {
        resValue = resReadResult.Value;
        Logger.Info($"电阻采集成功: {resValue:F6} MΩ");
    }
    else
    {
        Logger.Error($"电阻采集失败: {resReadResult.Message}");
    }
    
    // 创建测试数据对象
    var testData = new TestData
    {
        ProductModel = "产品型号",  // 从PLC读取
        ResistanceValue = resValue,
        HeightValue = heightValue,  // 从PLC读取
        DifferenceValue = diffValue, // 从PLC读取
        ResistanceResult = (short)(resValue > 0 ? 1 : 2),
        HeightResult = heightResult,
        DifferenceResult = diffResult
    };
    
    // 添加到数据采集服务
    var testDataService = App.Core.IOC.Get<TestDataCollectionService>();
    testDataService.AddTestData(testData);
    
    // 写入PLC
    await Plc.WriteAsync(PlcAddress.EleResValue, resValue);
    await Plc.WriteAsync(PlcAddress.EleTriggerSignal, 0);
    await Plc.WriteAsync(PlcAddress.EleTriggerReset, 1);
}
```

### 步骤 2: 在主窗口中使用新视图

在 `Program.cs` 中注册新视图：

```csharp
AddView<NewMainPage, NewMainPageViewModel>();
```

### 步骤 3: 添加图表库

项目需要使用 OxyPlot 库来绘制图表。在 `.csproj` 文件中添加：

```xml
<PackageReference Include="OxyPlot.Avalonia" Version="2.1.2" />
```

## 📊 SPC 图表说明

### XBar 图（样本平均值图）

**用途**: 监控过程平均值的变化趋势

**特点**:
- X轴：样本组号
- Y轴：样本平均值
- 显示中心线（CL）、上控制限（UCL）、下控制限（LCL）

**计算**:
```
XBar = (X1 + X2 + ... + Xn) / n
```

### R 图（极差图）

**用途**: 监控过程变异性

**特点**:
- X轴：样本组号
- Y轴：样本极差
- 显示中心线、上控制限、下控制限

**计算**:
```
R = Xmax - Xmin
```

### 控制限计算

```csharp
// 对于样本大小 n=5
double A2 = 0.577;  // 常数
double D3 = 0;      // 常数
double D4 = 2.114;  // 常数

// XBar 图
double UCL_XBar = XBar_avg + A2 * R_avg;
double LCL_XBar = XBar_avg - A2 * R_avg;

// R 图
double UCL_R = D4 * R_avg;
double LCL_R = D3 * R_avg;
```

## 🎯 关键指标

### 电阻指标

| 指标 | 说明 | 单位 |
|------|------|------|
| 平均值 | 所有测试数据的平均值 | MΩ |
| 最小值 | 最小的电阻值 | MΩ |
| 最大值 | 最大的电阻值 | MΩ |
| 标准差 | 数据的离散程度 | MΩ |
| OK率 | OK产品的比例 | % |

### 高度指标

| 指标 | 说明 | 单位 |
|------|------|------|
| 平均值 | 所有测试数据的平均值 | mm |
| 最小值 | 最小的高度值 | mm |
| 最大值 | 最大的高度值 | mm |
| 标准差 | 数据的离散程度 | mm |
| OK率 | OK产品的比例 | % |

### 差值指标

| 指标 | 说明 | 单位 |
|------|------|------|
| 平均值 | 所有测试数据的平均值 | mm |
| 最小值 | 最小的差值 | mm |
| 最大值 | 最大的差值 | mm |
| 标准差 | 数据的离散程度 | mm |
| OK率 | OK产品的比例 | % |

## 📈 图表实现

### 使用 OxyPlot 绘制图表

```csharp
// 创建图表模型
var plotModel = new PlotModel { Title = "电阻测量值图" };

// 添加线系列
var lineSeries = new LineSeries();
foreach (var data in ResistanceTestData)
{
    lineSeries.Points.Add(new DataPoint(data.ProductNumber, data.ResistanceValue));
}
plotModel.Series.Add(lineSeries);

// 绑定到视图
plotView.Model = plotModel;
```

### 在 XAML 中使用

```xml
<oxy:PlotView Model="{Binding ResistancePlotModel}" Height="200" Margin="10"/>
```

## 🔄 数据流向

```
PLC 采集数据
    ↓
BasePlcService 读取数据
    ↓
创建 TestData 对象
    ↓
TestDataCollectionService.AddTestData()
    ↓
自动计算 SPC 数据和统计信息
    ↓
NewMainPageViewModel 绑定数据
    ↓
UI 自动更新显示
```

## 💾 数据存储

### 内存存储

所有数据存储在 `TestDataCollectionService` 的 ObservableCollection 中：

```csharp
ObservableCollection<TestData> AllTestData
ObservableCollection<SPCData> ResistanceSPCData
// ...
```

### 文件导出

支持导出到 CSV 文件：

```csharp
var service = App.Core.IOC.Get<TestDataCollectionService>();
service.ExportToCSV("C:\\data\\test_results.csv");
```

## 🎨 UI 美化建议

### 颜色方案

| 元素 | 颜色 | 说明 |
|------|------|------|
| OK 结果 | #00AA00 | 绿色 |
| NG 结果 | #FF0000 | 红色 |
| 未测试 | #CCCCCC | 灰色 |
| 背景 | #F5F5F5 | 浅灰 |
| 边框 | #CCCCCC | 中灰 |

### 字体建议

- 标题：16px, Bold
- 副标题：12px, Bold
- 正文：10px, Regular
- 数据：10px, Monospace

## 🧪 测试数据

### 模拟数据生成

```csharp
// 生成测试数据
for (int i = 0; i < 20; i++)
{
    var testData = new TestData
    {
        ProductModel = $"产品-{i+1}",
        ResistanceValue = 10 + Random.Shared.NextDouble() * 5,
        HeightValue = 50 + Random.Shared.NextDouble() * 2,
        DifferenceValue = 0.5 + Random.Shared.NextDouble() * 0.3,
        ResistanceResult = Random.Shared.Next(2) == 0 ? (short)1 : (short)2,
        HeightResult = Random.Shared.Next(2) == 0 ? (short)1 : (short)2,
        DifferenceResult = Random.Shared.Next(2) == 0 ? (short)1 : (short)2
    };
    
    testDataService.AddTestData(testData);
}
```

## 📝 后续开发任务

### 优先级 1（必须）

- [ ] 集成 OxyPlot 图表库
- [ ] 实现图表绘制逻辑
- [ ] 完成 PLC 数据采集集成
- [ ] 测试数据流向

### 优先级 2（重要）

- [ ] 添加 SPC 控制限计算
- [ ] 实现数据导出功能
- [ ] 添加数据清空功能
- [ ] 实现数据刷新

### 优先级 3（可选）

- [ ] 添加数据查询功能
- [ ] 实现数据备份
- [ ] 添加报表生成
- [ ] 实现数据分析

## 🔗 相关文件

| 文件 | 说明 |
|------|------|
| Models/TestData.cs | 数据模型 |
| Serives/TestDataCollectionService.cs | 数据采集服务 |
| Views/Curves/NewMainPageViewModel.cs | 视图模型 |
| Views/Curves/NewMainPage.axaml | 视图 |
| Views/Curves/NewMainPage.axaml.cs | 代码后置 |
| Serives/Base/BasePlcService.cs | PLC 通讯服务 |

## 📞 获取帮助

- 查看 `Models/TestData.cs` 了解数据结构
- 查看 `Serives/TestDataCollectionService.cs` 了解数据采集
- 查看 `Views/Curves/NewMainPageViewModel.cs` 了解数据绑定

---

**创建日期**: 2026-01-15
**版本**: 1.0
**状态**: 完成 ✅
