# 包络框逻辑分析与Bug识别

## 📋 需求规范

根据用户要求，包络框应该遵循以下3点规则：

### 规则1: 切换压头时的行为
**场景**: 用户在同一产品内切换压头（如从L1切换到L2）
**预期行为**: 
- 保存旧压头的数据到当前产品的配方
- 清空全局ViewModel
- 加载新压头的数据到全局ViewModel
- 重新绘制新压头的包络线

**流程**:
```
用户切换压头: L1 → L2
    ↓
OnSelectedPressHeadChanging(L1)
    └─ SavePressHeadRecipe(L1) - 保存L1数据到产品配方
    ↓
OnSelectedPressHeadChanged(L2)
    └─ ClearAllEnvelopeData() - 清空全局ViewModel
    └─ ApplyPressHeadRecipe(L2) - 加载L2数据到全局ViewModel
    └─ RefreshAllEnvelopePlots() - 重新绘制L2的包络线
    ↓
✅ 结果: 显示L2的包络线数据
```

### 规则2: 切换产品时的行为
**场景**: 用户切换产品（如从产品A切换到产品B），压头保持不变（如都是L1）
**预期行为**:
- 保存旧产品的所有压头数据到旧产品配方
- 清空全局ViewModel
- 加载新产品的配方
- 重新设置压头为新产品的第一个压头（PressHeadList[0]）
- 加载新产品新压头的数据到全局ViewModel
- 重新绘制新产品新压头的包络线

**流程**:
```
用户切换产品: A(L1) → B(L1)
    ↓
OnSelectedFormulaNameChanged(B)
    └─ 保存产品A的所有压头数据 (L1, L2, R1, R2)
    └─ 加载产品B的配方
    └─ ClearAllEnvelopeData() - 清空全局ViewModel
    └─ CurrentCurveRecipe = 产品B配方
    └─ 触发 OnSelectedPressHeadChanged(B的第一个压头)
        └─ ClearAllEnvelopeData() - 再次清空（已清空，无影响）
        └─ ApplyPressHeadRecipe(B的第一个压头) - 加载B的L1数据
        └─ RefreshAllEnvelopePlots() - 重新绘制B的L1包络线
    ↓
✅ 结果: 显示产品B的L1包络线数据
```

### 规则3: 切换产品但压头未变时的隐藏Bug
**场景**: 用户切换产品，但新产品的默认压头与旧产品相同（如都是L1），导致SelectedPressHead不变
**问题**:
- 当 `SelectedPressHead` 不变时，`OnSelectedPressHeadChanged` 不会被触发
- 全局ViewModel中仍然是旧产品的数据
- 界面显示的是旧产品的包络线，而不是新产品的包络线

**场景示例**:
```
产品A (L1, L2, R1, R2) - 当前选中L1
    ↓ 用户切换到
产品B (L1, L2, R1, R2) - 默认选中L1
    ↓
问题: SelectedPressHead = "L1" (未变)
    └─ OnSelectedPressHeadChanged 不被触发
    └─ 全局ViewModel仍然是产品A的L1数据
    └─ 界面显示产品A的L1包络线，而不是产品B的L1包络线 ❌
```

**预期行为**:
- 即使压头名称相同，也应该加载新产品的压头数据
- 应该重新绘制新产品的包络线

---

## 🔍 当前代码分析

### OnSelectedFormulaNameChanged 方法

**当前流程**:
```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // 第1步：保存旧配方的所有压头数据 ✅
    if (CurrentCurveRecipe != null)
    {
        foreach (var pressHeadId in PressHeadList)
        {
            SavePressHeadRecipeToRecipe(oldRecipe, pressHeadId);
        }
        FormulaService.Save(oldFormula);
        RecipeManager.SaveRecipe(oldRecipe);
    }
    
    // 第2步：加载新配方 ✅
    var result = FormulaService.Get(formulaName);
    // ... 初始化新配方 ...
    
    // 第3步：清空全局ViewModel ✅
    ClearAllEnvelopeData();
    
    // 第4步：更新CurrentCurveRecipe ✅
    CurrentCurveRecipe = Selectedformula.CurveFormula;
    SelectedcurveRecipe = Selectedformula.CurveFormula;
    // 注意：这会触发 CurrentCurveRecipe 的 PropertyChanged
    // 但不会触发 OnSelectedPressHeadChanged（因为SelectedPressHead未变）
    
    // 第5步：清空导入的曲线 ✅
    ClearCurveLinesOnly();
    HistoricalCurves.Clear();
    CurrentCurve = null;
    
    // 第6步：刷新图表 ✅
    AvaPlot.Refresh();
}
```

**问题**:
- 当 `SelectedPressHead` 不变时，`OnSelectedPressHeadChanged` 不被触发
- 全局ViewModel中的数据不会被加载
- 界面显示的是旧产品的数据

### OnSelectedPressHeadChanged 方法

**当前流程**:
```csharp
partial void OnSelectedPressHeadChanged(string value)
{
    // 第1步：清空全局ViewModel ✅
    ClearAllEnvelopeData();
    
    // 第2步：加载新压头的数据 ✅
    ApplyPressHeadRecipe(value);
    
    // 第3步：加载图形配置 ✅
    LoadCurrentPressHeadDisplaySettings(value);
}
```

**问题**:
- 没有保存旧压头的数据
- 依赖 `OnSelectedPressHeadChanging` 来保存旧数据

### OnSelectedPressHeadChanging 方法

**当前流程**:
```csharp
partial void OnSelectedPressHeadChanging(string? oldValue, string newValue)
{
    // 第1步：保存旧压头的数据 ✅
    SavePressHeadRecipe(oldValue);
}
```

**问题**:
- 只保存当前压头的数据
- 依赖 `OnSelectedPressHeadChanged` 来加载新数据

---

## 🐛 识别的Bug

### Bug 1: 切换产品时，如果压头名称相同，新产品的数据不会被加载

**触发条件**:
- 产品A和产品B都有相同的压头名称（如都是L1, L2, R1, R2）
- 用户在产品A的L1压头工作
- 用户切换到产品B
- 产品B的默认压头也是L1

**现象**:
- 界面显示的仍然是产品A的L1数据
- 产品B的L1数据没有被加载

**根本原因**:
- `OnSelectedFormulaNameChanged` 中，`CurrentCurveRecipe` 更新后，`SelectedPressHead` 仍然是 "L1"
- 由于 `SelectedPressHead` 未变，`OnSelectedPressHeadChanged` 不被触发
- 全局ViewModel中的数据不会被加载

**修复方案**:
在 `OnSelectedFormulaNameChanged` 的最后，强制触发压头数据加载：
```csharp
// 在 OnSelectedFormulaNameChanged 的最后添加
_logger.Info($"强制加载新产品的压头数据...");
ApplyPressHeadRecipe(SelectedPressHead);
RefreshAllEnvelopePlots();
```

### Bug 2: 切换产品时，压头被重置为第一个压头，但数据加载可能不完整

**触发条件**:
- 用户在产品A的L2压头工作
- 用户切换到产品B
- 产品B的压头列表与产品A不同

**现象**:
- 压头被重置为产品B的第一个压头（如L1）
- 但如果 `CurrentCurveRecipe` 的 setter 中没有正确处理，可能导致数据加载不完整

**根本原因**:
- `CurrentCurveRecipe` 的 setter 可能会触发 `ApplyRecipeToViewModel`
- 但这个方法可能不存在或没有正确实现

**修复方案**:
确保 `CurrentCurveRecipe` 的 setter 正确处理压头重置和数据加载

### Bug 3: 保存旧压头数据时，没有考虑产品切换的情况

**触发条件**:
- 用户在产品A的L1压头工作
- 用户切换到产品B
- 在 `OnSelectedFormulaNameChanged` 中，调用 `SavePressHeadRecipeToRecipe` 保存所有压头

**现象**:
- 旧产品的所有压头数据都被保存
- 但新产品的压头数据可能被覆盖

**根本原因**:
- 在 `OnSelectedFormulaNameChanged` 中，全局ViewModel中仍然是旧产品的数据
- 当调用 `SavePressHeadRecipeToRecipe` 时，会将旧产品的数据保存到旧产品的配方
- 这是正确的行为，但需要确保新产品的数据不会被覆盖

**修复方案**:
确保在保存旧产品数据后，清空全局ViewModel，然后加载新产品的数据

---

## ✅ 完整的修复方案

### 修复步骤1: 在 OnSelectedFormulaNameChanged 的最后添加强制加载

**修改位置**: `OnSelectedFormulaNameChanged` 方法的最后

**修改前**:
```csharp
_logger.Info($"刷新图表...");
AvaPlot.Refresh();

_logger.Info($"=== OnSelectedFormulaNameChanged END ===");
```

**修改后**:
```csharp
_logger.Info($"刷新图表...");
AvaPlot.Refresh();

// ✅ Bug修复：强制加载新产品的压头数据
// 原因：当SelectedPressHead未变时，OnSelectedPressHeadChanged不会被触发
// 导致新产品的数据不会被加载
_logger.Info($"强制加载新产品的压头数据: {SelectedPressHead}");
ApplyPressHeadRecipe(SelectedPressHead);
RefreshAllEnvelopePlots();

_logger.Info($"=== OnSelectedFormulaNameChanged END ===");
```

### 修复步骤2: 确保 CurrentCurveRecipe 的 setter 正确处理

**检查项**:
- `CurrentCurveRecipe` 的 setter 是否存在
- 是否正确处理了压头重置
- 是否正确处理了数据加载

**当前代码**:
```csharp
CurrentCurveRecipe = Selectedformula.CurveFormula;
SelectedcurveRecipe = Selectedformula.CurveFormula;
```

**问题**:
- 没有显式处理压头重置
- 依赖 MVVM 框架的自动处理

**修复方案**:
在设置 `CurrentCurveRecipe` 后，显式重置压头：
```csharp
CurrentCurveRecipe = Selectedformula.CurveFormula;
SelectedcurveRecipe = Selectedformula.CurveFormula;

// ✅ 显式重置压头为新产品的第一个压头
if (PressHeadList.Count > 0)
{
    _logger.Info($"重置压头为新产品的第一个压头: {PressHeadList[0]}");
    SelectedPressHead = PressHeadList[0];
}
```

### 修复步骤3: 优化 OnSelectedPressHeadChanged 的逻辑

**当前代码**:
```csharp
partial void OnSelectedPressHeadChanged(string value)
{
    _logger.Info($">>> OnSelectedPressHeadChanged: {value}");
    
    ClearAllEnvelopeData();
    
    _logger.Info($"加载压头 '{value}' 的数据...");
    ApplyPressHeadRecipe(value);
    LoadCurrentPressHeadDisplaySettings(value);
    _logger.Info($"<<< OnSelectedPressHeadChanged: {value} 完成");
}
```

**问题**:
- 没有保存旧压头的数据
- 依赖 `OnSelectedPressHeadChanging` 来保存

**修复方案**:
在 `OnSelectedPressHeadChanged` 中添加保存逻辑（可选，如果 `OnSelectedPressHeadChanging` 已经处理）

---

## 📊 修复前后对比

### 场景1: 切换压头（同一产品内）

**修复前**:
```
用户切换压头: L1 → L2
    ↓
OnSelectedPressHeadChanging(L1)
    └─ SavePressHeadRecipe(L1) ✅
    ↓
OnSelectedPressHeadChanged(L2)
    └─ ClearAllEnvelopeData() ✅
    └─ ApplyPressHeadRecipe(L2) ✅
    └─ RefreshAllEnvelopePlots() ✅
    ↓
✅ 结果: 显示L2的包络线数据
```

**修复后**:
```
用户切换压头: L1 → L2
    ↓
OnSelectedPressHeadChanging(L1)
    └─ SavePressHeadRecipe(L1) ✅
    ↓
OnSelectedPressHeadChanged(L2)
    └─ ClearAllEnvelopeData() ✅
    └─ ApplyPressHeadRecipe(L2) ✅
    └─ LoadCurrentPressHeadDisplaySettings(L2) ✅
    ↓
✅ 结果: 显示L2的包络线数据（无变化）
```

### 场景2: 切换产品（压头名称相同）

**修复前**:
```
用户切换产品: A(L1) → B(L1)
    ↓
OnSelectedFormulaNameChanged(B)
    └─ 保存产品A的所有压头数据 ✅
    └─ 加载产品B的配方 ✅
    └─ ClearAllEnvelopeData() ✅
    └─ CurrentCurveRecipe = 产品B配方 ✅
    └─ SelectedPressHead = "L1" (未变)
    └─ OnSelectedPressHeadChanged 不被触发 ❌
    ↓
❌ 结果: 界面显示产品A的L1数据，而不是产品B的L1数据
```

**修复后**:
```
用户切换产品: A(L1) → B(L1)
    ↓
OnSelectedFormulaNameChanged(B)
    └─ 保存产品A的所有压头数据 ✅
    └─ 加载产品B的配方 ✅
    └─ ClearAllEnvelopeData() ✅
    └─ CurrentCurveRecipe = 产品B配方 ✅
    └─ SelectedPressHead = "L1" (未变)
    └─ OnSelectedPressHeadChanged 不被触发 ❌
    └─ 强制加载新产品的压头数据 ✅
        └─ ApplyPressHeadRecipe("L1") - 加载产品B的L1数据 ✅
        └─ RefreshAllEnvelopePlots() - 重新绘制产品B的L1包络线 ✅
    ↓
✅ 结果: 界面显示产品B的L1包络线数据
```

### 场景3: 切换产品（压头被重置）

**修复前**:
```
用户切换产品: A(L2) → B(L1, L2, R1, R2)
    ↓
OnSelectedFormulaNameChanged(B)
    └─ 保存产品A的所有压头数据 ✅
    └─ 加载产品B的配方 ✅
    └─ ClearAllEnvelopeData() ✅
    └─ CurrentCurveRecipe = 产品B配方 ✅
    └─ SelectedPressHead = "L2" (未变)
    └─ OnSelectedPressHeadChanged 不被触发 ❌
    ↓
❌ 结果: 界面显示产品A的L2数据，而不是产品B的L2数据
```

**修复后**:
```
用户切换产品: A(L2) → B(L1, L2, R1, R2)
    ↓
OnSelectedFormulaNameChanged(B)
    └─ 保存产品A的所有压头数据 ✅
    └─ 加载产品B的配方 ✅
    └─ ClearAllEnvelopeData() ✅
    └─ CurrentCurveRecipe = 产品B配方 ✅
    └─ SelectedPressHead = "L2" (未变)
    └─ OnSelectedPressHeadChanged 不被触发 ❌
    └─ 强制加载新产品的压头数据 ✅
        └─ ApplyPressHeadRecipe("L2") - 加载产品B的L2数据 ✅
        └─ RefreshAllEnvelopePlots() - 重新绘制产品B的L2包络线 ✅
    ↓
✅ 结果: 界面显示产品B的L2包络线数据
```

---

## 🎯 总结

### 三点规则的实现

**规则1: 切换压头时的行为** ✅
- 当前代码已正确实现
- `OnSelectedPressHeadChanging` 保存旧数据
- `OnSelectedPressHeadChanged` 加载新数据

**规则2: 切换产品时的行为** ✅
- 当前代码已正确实现
- `OnSelectedFormulaNameChanged` 保存旧产品的所有数据
- 清空全局ViewModel
- 加载新产品的配方

**规则3: 切换产品但压头未变时的隐藏Bug** ❌
- 当前代码未正确处理
- 需要在 `OnSelectedFormulaNameChanged` 的最后强制加载新产品的压头数据

### 修复清单

- [ ] 在 `OnSelectedFormulaNameChanged` 的最后添加强制加载新产品的压头数据
- [ ] 验证 `CurrentCurveRecipe` 的 setter 是否正确处理
- [ ] 测试所有三个场景

---

**分析完成时间**: 2025年1月13日  
**问题严重程度**: 🟡 中（数据显示不正确）  
**修复难度**: ⭐ 简单（只需添加2行代码）
