# 曲线图表最大化功能

## 功能概述

这个功能允许用户将AvaPlot图表控件最大化显示在独立的弹出窗口中，方便观察和分析曲线数据。

## 实现组件

### 1. MaximizablePlotControl
- **位置**: `Curve/Views/Controls/MaximizablePlotControl.axaml`
- **功能**: 可重用的图表控件，包含最大化按钮
- **使用方式**: 将任何图表内容绑定到`PlotContent`属性

### 2. SimplePlotPopup
- **位置**: `Curve/Views/Controls/SimplePlotPopup.axaml`
- **功能**: 简单的弹出窗口，用于显示图表
- **特性**: 
  - 居中显示
  - 可调整大小
  - 自定义标题栏
  - 关闭按钮

## 使用方法

### 在XAML中使用

```xml
<controls:MaximizablePlotControl PlotContent="{Binding MainControl}" />
```

### 在代码中使用

```csharp
var maximizablePlot = new MaximizablePlotControl
{
    PlotContent = yourAvaPlotControl
};
```

## 功能特性

1. **一键最大化**: 点击最大化按钮即可将图表显示在独立窗口中
2. **独立窗口**: 弹出窗口可以独立调整大小和位置
3. **保持原图**: 弹出窗口中的图表与原始图表保持同步
4. **易于关闭**: 点击关闭按钮即可关闭弹出窗口
5. **居中显示**: 弹出窗口自动居中显示在屏幕上

## 集成到现有界面

在`CurveJudgePage.axaml`中，我们已经将原来的图表区域替换为`MaximizablePlotControl`：

```xml
<Border Grid.Row="2" Grid.Column="1" Background="White" CornerRadius="8"
        BorderBrush="#E9ECEF" BorderThickness="1" Padding="10">
    <controls:MaximizablePlotControl PlotContent="{Binding MainControl}" />
</Border>
```

## 注意事项

1. 确保在XAML文件中添加了正确的命名空间引用：
   ```xml
   xmlns:controls="clr-namespace:CurveCollect.APP.Views.Controls"
   ```

2. 弹出窗口会显示为当前窗口的子窗口，关闭主窗口时会自动关闭所有弹出窗口

3. 图表内容会在弹出窗口中保持原有的交互功能（如缩放、平移等）

## 扩展功能

如果需要更复杂的功能（如还原按钮、多窗口管理等），可以参考`PlotPopupWindow`和`PlotPopupViewModel`的实现。 