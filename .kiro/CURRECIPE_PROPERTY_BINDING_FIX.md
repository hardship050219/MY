# CurRecipe 属性绑定修复

## 问题
在 `FourHeadDeviceService` 中，`CurRecipe` 属性只在构造函数中赋值一次。当外部修改 `ModelSelectorViewModel.SelectedcurveRecipe` 时，`FourHeadDeviceService.CurRecipe` 不会自动更新。

### 问题现象
```
1. 初始化时
   └─ CurRecipe = modelSelectorViewModel.SelectedcurveRecipe ✅

2. 外部切换配方
   └─ modelSelectorViewModel.SelectedcurveRecipe = 新配方
   └─ 但 FourHeadDeviceService.CurRecipe 仍然是旧配方 ❌

3. 结果：使用的配方数据不一致
```

## 根本原因

原始代码只是简单赋值：
```csharp
public CurveRecipe CurRecipe { get; set; }

// 构造函数中
CurRecipe = modelSelectorViewModel.SelectedcurveRecipe;
```

这样做的问题：
- 只是复制了一次引用
- 之后没有任何监听机制
- 当源属性改变时，目标属性不会更新

## 解决方案

### 方案1：使用 @ObservableProperty（推荐）

```csharp
[ObservableProperty]
private CurveRecipe curRecipe;
```

这会自动生成：
- 属性 `CurRecipe`
- PropertyChanged 事件
- 完整的MVVM支持

### 方案2：在构造函数中添加属性监听

```csharp
modelSelectorViewModel.PropertyChanged += (sender, args) =>
{
    if (args.PropertyName == nameof(ModelSelectorViewModel.SelectedcurveRecipe))
    {
        CurRecipe = modelSelectorViewModel.SelectedcurveRecipe;
    }
};
```

## 修复内容

### 修改前
```csharp
public CurveRecipe CurRecipe { get; set; }

public FourHeadDeviceService(...)
{
    CurRecipe = modelSelectorViewModel.SelectedcurveRecipe;  // ❌ 只赋值一次
}
```

### 修改后
```csharp
[ObservableProperty]
private CurveRecipe curRecipe;  // ✅ 使用 @ObservableProperty

public FourHeadDeviceService(...)
{
    CurRecipe = modelSelectorViewModel.SelectedcurveRecipe;
    
    // ✅ 监听源属性的变化
    modelSelectorViewModel.PropertyChanged += (sender, args) =>
    {
        if (args.PropertyName == nameof(ModelSelectorViewModel.SelectedcurveRecipe))
        {
            CurRecipe = modelSelectorViewModel.SelectedcurveRecipe;
            _logger.Info($"[FourHeadDeviceService] 配方已更新: {CurRecipe?.ProductName}");
        }
    };
}
```

## 工作流程

### 修复前（有Bug）
```
ModelSelectorViewModel.SelectedcurveRecipe 改变
  ↓
FourHeadDeviceService.CurRecipe 不变 ❌
  ↓
使用旧配方数据进行判定 ❌
```

### 修复后（正确）
```
ModelSelectorViewModel.SelectedcurveRecipe 改变
  ↓
PropertyChanged 事件触发
  ↓
监听器捕获事件
  ↓
FourHeadDeviceService.CurRecipe 自动更新 ✅
  ↓
使用新配方数据进行判定 ✅
```

## 关键改进

### 1. 使用 @ObservableProperty
```csharp
[ObservableProperty]
private CurveRecipe curRecipe;
```

优点：
- 自动生成公共属性
- 自动触发 PropertyChanged 事件
- 完整的MVVM支持
- 代码简洁

### 2. 添加属性监听
```csharp
modelSelectorViewModel.PropertyChanged += (sender, args) =>
{
    if (args.PropertyName == nameof(ModelSelectorViewModel.SelectedcurveRecipe))
    {
        CurRecipe = modelSelectorViewModel.SelectedcurveRecipe;
    }
};
```

优点：
- 自动同步源属性的变化
- 添加日志记录便于调试
- 确保数据一致性

## 文件修改

- `Curve/Serives/MianService/FourHeadDeviceService.cs`
  - 第44行：将 `CurRecipe` 改为 `@ObservableProperty`
  - 构造函数：添加属性变化监听

## 验证方法

### 测试步骤
1. 启动应用
2. 在曲线判定界面切换配方
3. 观察 FourHeadDeviceService 中的日志
4. 验证日志中是否显示 "配方已更新"

### 预期日志
```
[FourHeadDeviceService] 配方已更新: BEV
[FourHeadDeviceService] 配方已更新: WATER
[FourHeadDeviceService] 配方已更新: BEV
```

## 相关概念

### PropertyChanged 事件
```csharp
public event PropertyChangedEventHandler PropertyChanged;
```

- 当属性值改变时触发
- 用于MVVM数据绑定
- 允许其他对象监听属性变化

### @ObservableProperty
```csharp
[ObservableProperty]
private string name;
```

自动生成：
```csharp
public string Name
{
    get => name;
    set => SetProperty(ref name, value);
}
```

## 状态
✅ **FIXED** - CurRecipe 属性绑定已修复

## 注意事项

1. **内存泄漏风险**：如果 `FourHeadDeviceService` 被销毁，需要取消订阅
   ```csharp
   modelSelectorViewModel.PropertyChanged -= ...;
   ```

2. **日志记录**：添加了日志便于调试配方切换

3. **性能**：属性监听是轻量级操作，不会有性能问题
