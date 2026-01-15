# 打印配方同步Bug修复方案

## 问题确认

**现象**:
- `CurveMainPageViewModel.PrintLabel()` 使用的配方不是最新的
- `PrintConfigViewModel.PrintTest()` 使用的配方是最新的

**根本原因**:
- `PrintLabel()` 调用 `_printService.Print()` 不传参数
- 使用 `PrintService.PrintFormula` 属性，该属性只在 `ModelChanged` 事件时更新
- `PrintTest()` 直接传递 `Formula.PrintFormula`，总是最新的

---

## 修复方案

### 步骤1: 在CurveMainPageViewModel中添加依赖注入

**修改文件**: `Curve/Views/MainCurveView/CurveMainPageViewModel.cs`

**修改内容**: 在构造函数中添加 `FormulaService<Formula>` 依赖

```csharp
public CurveMainPageViewModel(
    [Inject(Name = "CurveMainPageViewModel")]AppLogger logger,
    CurveRecordViewModel curveRecordViewModel,
    SixHeadViewModel sixHeadViewModel,
    FourHeadViewModel fourHeadViewModel,
    ThreeHeadViewModel threeHeadViewModel,
    TwoHeadViewModel twoHeadViewModel,
    OneHeadViewModel oneHeadViewModel,
    LogViewModel logViewModel,
    ModelSelectorViewModel modelSelectorViewModel,
    YieldViewModel yieldViewModel,
    DeviceStateViewModel deviceStateViewModel,
    CurveJudgeViewModel curveJudgeViewModel,
    InputSelectorViewModel inputSelectorViewModel,
    Printer.PrintConfigViewModel printConfigViewModel,
    SystemConfigViewModel systemConfigViewModel,
    PLCIO.PlcSignalViewModel plcSignalViewModel,
    PrintService printService,
    FourHeadPlcService fourHeadPlcService,
    FormulaService<Formula> formulaService  // ✅ 添加这一行
)
{
    _fourHeadPlcService = fourHeadPlcService;
    _printService = printService;
    _formulaService = formulaService;  // ✅ 添加这一行
    _logger = logger;
    // ... 其他初始化代码 ...
}
```

### 步骤2: 添加私有字段

在CurveMainPageViewModel类中添加：

```csharp
private readonly FormulaService<Formula> _formulaService;  // ✅ 添加这一行
```

### 步骤3: 修改PrintLabel()方法

**修改前**:
```csharp
[RelayCommand]
private void PrintLabel()
{
    if (isPrinting)
    {
        return;
    }
    isPrinting = true;
    _printService.IsNeedPrint = true;
    _logger.Debug("开始手动打印标签");
    bool res = _printService.Print();  // ❌ 使用旧配方
    _logger.Debug($"手动打印结果:[{res}]");
    if (res)
    {
        MainWindow.ShowNotification("打码成功", NotificationType.Success);
    }
    else
    {
        MainWindow.ShowNotification("打码失败", NotificationType.Error);
    }
    isPrinting = false;
}
```

**修改后**:
```csharp
[RelayCommand]
private void PrintLabel()
{
    if (isPrinting)
    {
        return;
    }
    isPrinting = true;
    _printService.IsNeedPrint = true;
    _logger.Debug("开始手动打印标签");
    
    // ✅ 获取最新配方
    var currentProductName = _modelSelectorViewModel.SelectedcurveRecipe?.ProductName;
    if (string.IsNullOrEmpty(currentProductName))
    {
        _logger.Error("当前配方为空");
        MainWindow.ShowNotification("当前配方为空", NotificationType.Error);
        isPrinting = false;
        return;
    }
    
    // ✅ 从FormulaService获取最新配方
    var formulaResult = _formulaService.Get(currentProductName);
    if (formulaResult.IsError())
    {
        _logger.Error("获取配方失败: {}", formulaResult.Message);
        MainWindow.ShowNotification("获取配方失败", NotificationType.Error);
        isPrinting = false;
        return;
    }
    
    // ✅ 使用最新的PrintFormula
    bool res = _printService.Print(formulaResult.Value!.PrintFormula);
    _logger.Debug($"手动打印结果:[{res}]");
    
    if (res)
    {
        MainWindow.ShowNotification("打码成功", NotificationType.Success);
    }
    else
    {
        MainWindow.ShowNotification("打码失败", NotificationType.Error);
    }
    isPrinting = false;
}
```

---

## 修改详解

### 为什么要这样修改？

1. **获取最新配方**: 从 `ModelSelectorViewModel.SelectedcurveRecipe` 获取当前选中的配方名称
2. **从FormulaService加载**: 使用 `_formulaService.Get()` 获取最新的配方对象
3. **传递给PrintService**: 将最新的 `PrintFormula` 传递给 `_printService.Print()`

### 关键点

1. **ProductName**: 从 `SelectedcurveRecipe.ProductName` 获取，这是配方的唯一标识
2. **FormulaService**: 从磁盘或缓存中获取最新的配方数据
3. **PrintFormula**: 配方中的打印配置，包含打印模板路径和参数

### 错误处理

- 检查 `currentProductName` 是否为空
- 检查 `formulaResult` 是否有错误
- 向用户显示错误提示

---

## 代码对比

### PrintConfigViewModel（✅ 正确）

```csharp
[RelayCommand]
public void PrintTest()
{
    _printService.IsNeedPrint = true;
    
    if (IsTestPrint == false)
    {
        // ✅ 直接使用当前的Formula.PrintFormula
        bool result = _printService.Print(Formula.PrintFormula);
    }
}
```

**为什么正确**:
- `Formula` 是通过 `SwitchFormula()` 加载的最新配方
- 每次调用都是实时获取当前的 `Formula` 对象

### CurveMainPageViewModel（修改前 ❌）

```csharp
[RelayCommand]
private void PrintLabel()
{
    _printService.IsNeedPrint = true;
    
    // ❌ 使用PrintService中的PrintFormula，可能是旧值
    bool res = _printService.Print();
}
```

**为什么错误**:
- `PrintService.PrintFormula` 只在 `ModelChanged` 事件时更新
- 如果在PrintConfigViewModel中修改配方但没有切换产品，事件不会触发
- 导致使用旧的配方

### CurveMainPageViewModel（修改后 ✅）

```csharp
[RelayCommand]
private void PrintLabel()
{
    _printService.IsNeedPrint = true;
    
    // ✅ 从FormulaService获取最新配方
    var currentProductName = _modelSelectorViewModel.SelectedcurveRecipe?.ProductName;
    var formulaResult = _formulaService.Get(currentProductName);
    
    // ✅ 使用最新的PrintFormula
    bool res = _printService.Print(formulaResult.Value!.PrintFormula);
}
```

**为什么正确**:
- 每次调用都从FormulaService获取最新配方
- 总是使用最新的PrintFormula
- 与PrintConfigViewModel的行为一致

---

## 验证步骤

### 测试场景1: 修改配方参数后打印

```
1. 打开应用，选择配方A
2. 在PrintConfigView中修改配方A的打印参数
3. 保存配方A
4. 在CurveMainPageView中点击"打印标签"
5. 验证打印使用的是修改后的参数 ✅
```

### 测试场景2: 对比两个打印方式

```
1. 打开应用，选择配方A
2. 修改配方A的打印参数
3. 保存配方A
4. 在PrintConfigView中点击"测试打印" → 使用最新参数 ✅
5. 在CurveMainPageView中点击"打印标签" → 应该也使用最新参数 ✅
```

### 测试场景3: 切换配方后打印

```
1. 打开应用，选择配方A
2. 修改配方A的打印参数
3. 保存配方A
4. 切换到配方B
5. 切换回配方A
6. 在CurveMainPageView中点击"打印标签"
7. 验证打印使用的是配方A的最新参数 ✅
```

---

## 相关代码位置

### 需要修改的文件

**文件**: `Curve/Views/MainCurveView/CurveMainPageViewModel.cs`

**修改位置**:
1. 构造函数参数列表 - 添加 `FormulaService<Formula> formulaService`
2. 构造函数体 - 添加 `_formulaService = formulaService;`
3. 类字段 - 添加 `private readonly FormulaService<Formula> _formulaService;`
4. `PrintLabel()` 方法 - 完全重写

### 相关的类和方法

- `ModelSelectorViewModel.SelectedcurveRecipe` - 当前选中的配方
- `FormulaService<Formula>.Get()` - 获取配方
- `PrintService.Print(PrintRecipe)` - 使用指定配方打印
- `Formula.PrintFormula` - 配方中的打印配置

---

## 注意事项

### 1. 依赖注入

确保 `FormulaService<Formula>` 已在IOC容器中注册。通常在 `Program.cs` 或 `AppCore.cs` 中：

```csharp
services.AddSingleton(typeof(FormulaService<>), typeof(FormulaService<>));
```

### 2. 空值检查

修改后的代码包含了完整的空值检查：
- 检查 `currentProductName` 是否为空
- 检查 `formulaResult` 是否有错误
- 向用户显示错误提示

### 3. 日志记录

建议添加更多日志来追踪配方的获取过程：

```csharp
_logger.Info($"获取配方: {currentProductName}");
_logger.Info($"配方PrintFormula: {formulaResult.Value!.PrintFormula.Name}");
```

### 4. 性能考虑

- `FormulaService.Get()` 可能涉及磁盘I/O
- 如果频繁调用，考虑缓存最新配方
- 但对于打印操作，这个性能开销是可以接受的

---

## 总结

| 方面 | 修改前 | 修改后 |
|------|--------|--------|
| 获取方式 | 使用PrintService.PrintFormula | 从FormulaService获取 |
| 数据新鲜度 | ❌ 可能是旧值 | ✅ 总是最新 |
| 与PrintConfigViewModel一致 | ❌ 不一致 | ✅ 一致 |
| 错误处理 | ❌ 无 | ✅ 完善 |
| 用户提示 | ❌ 无 | ✅ 有 |

**修复后，两个地方的打印都会使用最新的配方。**

---

**修复方案创建时间**: 2025年1月12日  
**状态**: 🟡 待实施
