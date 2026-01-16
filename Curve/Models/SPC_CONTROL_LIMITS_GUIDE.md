# SPC控制限实现指南

## 概述

在X-Bar图和R图上添加CL、UCL、LCL三条控制线，用于判断过程是否处于统计控制状态。

## 数学公式

### X-Bar图的控制限

**CL（中心线）**
```
CL = (XBar₁ + XBar₂ + ... + XBarₙ) / n
```

**UCL（上控制限）**
```
UCL = CL + A₂ × R̄
其中：
  A₂ = 0.577（当样本量n=5时）
  R̄ = (R₁ + R₂ + ... + Rₙ) / n（平均极差）
```

**LCL（下控制限）**
```
LCL = CL - A₂ × R̄
```

### R图的控制限

**CL（中心线）**
```
CL = R̄ = (R₁ + R₂ + ... + Rₙ) / n
```

**UCL（上控制限）**
```
UCL = D₄ × R̄
其中：D₄ = 2.114（当样本量n=5时）
```

**LCL（下控制限）**
```
LCL = D₃ × R̄
其中：D₃ = 0（当样本量n=5时）
```

## 常数表（样本量n=5）

| 常数 | 值 |
|------|-----|
| A₂ | 0.577 |
| D₃ | 0 |
| D₄ | 2.114 |

## 实现步骤

### 1. 在SPCData模型中添加控制限字段

```csharp
public partial class SPCData : ObservableObject
{
    // 现有字段...
    
    /// <summary>
    /// X-Bar图的中心线
    /// </summary>
    [ObservableProperty]
    private double xBarCL;
    
    /// <summary>
    /// X-Bar图的上控制限
    /// </summary>
    [ObservableProperty]
    private double xBarUCL;
    
    /// <summary>
    /// X-Bar图的下控制限
    /// </summary>
    [ObservableProperty]
    private double xBarLCL;
    
    /// <summary>
    /// R图的中心线
    /// </summary>
    [ObservableProperty]
    private double rCL;
    
    /// <summary>
    /// R图的上控制限
    /// </summary>
    [ObservableProperty]
    private double rUCL;
    
    /// <summary>
    /// R图的下控制限
    /// </summary>
    [ObservableProperty]
    private double rLCL;
}
```

### 2. 在TestDataCollectionService中计算控制限

```csharp
private void GenerateSPCData(List<double> values, ObservableCollection<SPCData> spcDataCollection)
{
    if (values.Count == 0)
        return;

    // 第一步：按样本大小分组，计算XBar和Range
    var spcDataList = new List<SPCData>();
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

        spcDataList.Add(spcData);
    }

    // 第二步：计算平均XBar和平均Range
    if (spcDataList.Count > 0)
    {
        double avgXBar = spcDataList.Average(x => x.XBar);
        double avgRange = spcDataList.Average(x => x.Range);

        // 常数（样本量n=5）
        const double A2 = 0.577;
        const double D3 = 0;
        const double D4 = 2.114;

        // 第三步：计算控制限
        double xBarUCL = avgXBar + A2 * avgRange;
        double xBarLCL = avgXBar - A2 * avgRange;
        double rUCL = D4 * avgRange;
        double rLCL = D3 * avgRange;

        // 第四步：将控制限赋值给每个SPCData
        foreach (var spcData in spcDataList)
        {
            spcData.XBarCL = avgXBar;
            spcData.XBarUCL = xBarUCL;
            spcData.XBarLCL = xBarLCL;
            spcData.RCL = avgRange;
            spcData.RUCL = rUCL;
            spcData.RLCL = rLCL;

            spcDataCollection.Add(spcData);
        }
    }
}
```

### 3. 在NewMainPageViewModel中绘制控制限

```csharp
private void UpdateResistancePlots()
{
    Dispatcher.UIThread.Post(() =>
    {
        ResistanceMeasurementPlot.Plot.Clear();
        ResistanceXBarPlot.Plot.Clear();
        ResistanceRPlot.Plot.Clear();

        if (ResistanceTestData.Count == 0)
        {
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

        // 绘制XBar图及控制限
        if (ResistanceXBarData.Count > 0)
        {
            var xbarXs = ResistanceXBarData.Select(x => (double)x.SampleGroupNumber).ToArray();
            var xbarYs = ResistanceXBarData.Select(x => x.XBar).ToArray();
            ResistanceXBarPlot.Plot.Add.Scatter(xbarXs, xbarYs);

            // 获取第一个数据点的控制限（所有点的控制限相同）
            var firstData = ResistanceXBarData.First();
            double xMin = xbarXs.Min();
            double xMax = xbarXs.Max();

            // 绘制中心线（CL）- 绿色
            ResistanceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarCL, 
                color: ScottPlot.Color.FromHex("#00AA00"), 
                lineWidth: 2, 
                label: $"CL={firstData.XBarCL:F2}");

            // 绘制上控制限（UCL）- 红色
            ResistanceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarUCL, 
                color: ScottPlot.Color.FromHex("#FF0000"), 
                lineWidth: 2, 
                label: $"UCL={firstData.XBarUCL:F2}");

            // 绘制下控制限（LCL）- 红色
            ResistanceXBarPlot.Plot.Add.HorizontalLine(firstData.XBarLCL, 
                color: ScottPlot.Color.FromHex("#FF0000"), 
                lineWidth: 2, 
                label: $"LCL={firstData.XBarLCL:F2}");

            _logger?.Debug($"XBar图控制限 - CL={firstData.XBarCL:F2}, UCL={firstData.XBarUCL:F2}, LCL={firstData.XBarLCL:F2}");
        }

        // 绘制R图及控制限
        if (ResistanceRData.Count > 0)
        {
            var rXs = ResistanceRData.Select(x => (double)x.SampleGroupNumber).ToArray();
            var rYs = ResistanceRData.Select(x => x.Range).ToArray();
            ResistanceRPlot.Plot.Add.Scatter(rXs, rYs);

            var firstData = ResistanceRData.First();

            // 绘制中心线（CL）- 绿色
            ResistanceRPlot.Plot.Add.HorizontalLine(firstData.RCL, 
                color: ScottPlot.Color.FromHex("#00AA00"), 
                lineWidth: 2, 
                label: $"CL={firstData.RCL:F2}");

            // 绘制上控制限（UCL）- 红色
            ResistanceRPlot.Plot.Add.HorizontalLine(firstData.RUCL, 
                color: ScottPlot.Color.FromHex("#FF0000"), 
                lineWidth: 2, 
                label: $"UCL={firstData.RUCL:F2}");

            // 绘制下控制限（LCL）- 红色（如果不为0）
            if (firstData.RLCL > 0)
            {
                ResistanceRPlot.Plot.Add.HorizontalLine(firstData.RLCL, 
                    color: ScottPlot.Color.FromHex("#FF0000"), 
                    lineWidth: 2, 
                    label: $"LCL={firstData.RLCL:F2}");
            }

            _logger?.Debug($"R图控制限 - CL={firstData.RCL:F2}, UCL={firstData.RUCL:F2}, LCL={firstData.RLCL:F2}");
        }

        ResistanceMeasurementPlot.Refresh();
        ResistanceXBarPlot.Refresh();
        ResistanceRPlot.Refresh();
        _logger?.Info("电阻图表更新完成（含控制限）");
    });
}
```

## 图表效果

### X-Bar图示例
```
        UCL ─────────────────────────────  (红色，上控制限)
                    ●
                   ● ●
        CL ───────●─●─●─────────────────  (绿色，中心线)
                 ●   ●
                ●     ●
        LCL ──●───────●────────────────  (红色，下控制限)
```

## 过程判断规则

1. **所有点在LCL和UCL之间** → ✅ 过程正常
2. **任何点超过UCL** → ❌ 过程失控（偏高）
3. **任何点低于LCL** → ❌ 过程失控（偏低）
4. **连续多个点趋向UCL或LCL** → ⚠️ 过程趋势异常

## 优势

- 📊 **直观判断** - 一眼看出过程是否失控
- 🎯 **及时预警** - 发现异常趋势
- 📈 **专业呈现** - 符合SPC标准
- 🔍 **便于分析** - 快速定位问题
