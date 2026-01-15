# 压头图形配置功能说明

## 功能概述

实现了每个压头独立配置图形显示参数的功能，包括图像调整模式、X/Y轴区间设置等。每个压头可以有不同的图形显示配置，支持独立保存和加载。

## 主要修改

### 1. 数据模型修改

#### PressHead.cs
```csharp
public class PressHead
{
    public string HeadID { get; set; }
    public List<EnvelopeGroup> EnvelopeGroups { get; set; } = new();
    
    // 新增：图形显示参数 - 每个压头独立配置
    public string DisplayMode { get; set; } = "自动"; // 图像样式控制，如 "自动"、"手动"
    public double XAxisMin { get; set; } = 0;
    public double XAxisMax { get; set; } = 300;
    public double YAxisMin { get; set; } = 0;
    public double YAxisMax { get; set; } = 100;
}
```

### 2. ViewModel 修改

#### CurveJudgeViewModel.cs

**新增属性：**
```csharp
// 当前选中压头的图形配置参数
[ObservableProperty] private string currentPressHeadDisplayMode = "自动";
[ObservableProperty] private double currentPressHeadStartX = 0;
[ObservableProperty] private double currentPressHeadStartY = 0;
[ObservableProperty] private double currentPressHeadEndX = 300;
[ObservableProperty] private double currentPressHeadEndY = 100;
```

**新增方法：**
- `LoadCurrentPressHeadDisplaySettings(string headID)` - 加载当前压头的图形配置
- `SaveCurrentPressHeadDisplaySettings(string headID)` - 保存当前压头的图形配置

**修改的方法：**
- `OnSelectedPressHeadChanged` - 切换压头时自动加载对应配置
- `SaveCurrentRecipe` - 保存时包含压头图形配置
- `RefreshPlot` - 使用当前压头的图形配置进行刷新

**属性变更通知：**
```csharp
// 自动保存到当前压头
partial void OnCurrentPressHeadDisplayModeChanged(string value)
partial void OnCurrentPressHeadStartXChanged(double value)
partial void OnCurrentPressHeadStartYChanged(double value)
partial void OnCurrentPressHeadEndXChanged(double value)
partial void OnCurrentPressHeadEndYChanged(double value)
```

### 3. 界面修改

#### CurveJudgePage.axaml

将图形参数绑定从全局属性改为当前压头属性：
```xml
<!-- 修改前 -->
<ComboBox SelectedItem="{Binding SelectedDrawModel}" />
<TextBox Text="{Binding StartX}" />
<TextBox Text="{Binding EndX}" />
<TextBox Text="{Binding StartY}" />
<TextBox Text="{Binding EndY}" />

<!-- 修改后 -->
<ComboBox SelectedItem="{Binding CurrentPressHeadDisplayMode}" />
<TextBox Text="{Binding CurrentPressHeadStartX}" />
<TextBox Text="{Binding CurrentPressHeadEndX}" />
<TextBox Text="{Binding CurrentPressHeadStartY}" />
<TextBox Text="{Binding CurrentPressHeadEndY}" />
```

## 功能特性

### 1. 独立配置
- 每个压头可以设置不同的图形显示模式（自动/手动）
- 每个压头可以设置不同的X/Y轴显示区间
- 配置独立保存，互不影响

### 2. 自动保存
- 修改图形参数时自动保存到当前压头
- 切换压头时自动加载对应配置
- 保存配方时包含所有压头的图形配置

### 3. 实时生效
- 修改参数后点击"刷新"按钮立即生效
- 支持手动模式和自动模式切换
- 图形显示根据当前压头配置进行渲染

## 使用流程

### 1. 配置压头图形参数
1. 选择产品配方
2. 选择要配置的压头
3. 设置图像调整模式（自动/手动）
4. 设置X/Y轴显示区间
5. 点击"刷新"按钮查看效果

### 2. 保存配置
- 参数修改后自动保存到当前压头
- 点击"保存设定"按钮保存整个配方

### 3. 切换压头
- 选择不同压头时自动加载对应配置
- 界面参数自动更新为当前压头的设置

## 数据结构

### 保存格式
```json
{
  "ProductName": "产品名称",
  "ProductID": "产品ID",
  "PressHeads": [
    {
      "HeadID": "L1",
      "DisplayMode": "手动",
      "XAxisMin": 0,
      "XAxisMax": 300,
      "YAxisMin": 0,
      "YAxisMax": 100,
      "EnvelopeGroups": [...]
    },
    {
      "HeadID": "L2",
      "DisplayMode": "自动",
      "XAxisMin": 0,
      "XAxisMax": 250,
      "YAxisMin": 0,
      "YAxisMax": 80,
      "EnvelopeGroups": [...]
    }
  ]
}
```

## 注意事项

1. **兼容性**：旧版本配方会自动为每个压头设置默认图形配置
2. **默认值**：新压头使用默认配置（自动模式，X:0-300，Y:0-100）
3. **保存时机**：参数修改后立即保存，无需手动触发
4. **加载时机**：切换压头时自动加载对应配置

## 扩展功能

### 未来可扩展的功能
1. **图形模板**：预设常用的图形配置模板
2. **批量设置**：批量设置多个压头的图形参数
3. **导入导出**：图形配置的导入导出功能
4. **历史记录**：图形配置的修改历史记录 