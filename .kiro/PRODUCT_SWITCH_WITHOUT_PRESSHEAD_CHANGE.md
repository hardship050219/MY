# 只切换产品不切换压头时的包络线重新加载

## 问题描述

当用户只切换产品而不切换压头时，如果新产品的第一个压头和旧产品的当前压头名称相同（例如都是"L1"），就不会触发 `OnSelectedPressHeadChanged`，导致包络线不会被重新加载。

### 场景示例

```
产品A，压头L1 → 切换到产品B，压头L1
  ↓
CurrentCurveRecipe 改变（A → B）
  ↓
ApplyRecipeToViewModel 设置 SelectedPressHead = "L1"
  ↓
但 SelectedPressHead 已经是 "L1"，所以 OnSelectedPressHeadChanged 不会被触发
  ↓
包络线不会被重新加载 ❌
```

## 解决方案

在 `OnSelectedFormulaNameChanged` 中，设置 `CurrentCurveRecipe` 之后，显式调用 `ApplyPressHeadRecipe` 来加载新产品的压头数据。

### 修改代码

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ... 保存旧产品数据 ...
    // ... 加载新产品 ...
    
    // 设置CurrentCurveRecipe
    CurrentCurveRecipe = Selectedformula.CurveFormula;
    SelectedcurveRecipe = Selectedformula.CurveFormula;
    
    // ✅ 新增：确保加载新产品的当前压头数据
    // 即使压头名称相同，也需要重新加载（因为是不同产品的数据）
    _logger.Info($"加载新产品的压头数据: {SelectedPressHead}");
    ApplyPressHeadRecipe(SelectedPressHead);
    LoadCurrentPressHeadDisplaySettings(SelectedPressHead);
    
    // 清空导入的曲线
    ClearCurveLinesOnly();
    HistoricalCurves.Clear();
    CurrentCurve = null;
}
```

## 工作流程

### 修复前
```
产品A，L1 → 切换到产品B，L1
  ↓
CurrentCurveRecipe = B
  ↓
ApplyRecipeToViewModel 设置 SelectedPressHead = "L1"
  ↓
OnSelectedPressHeadChanged 不触发（因为已经是"L1"）
  ↓
包络线不更新 ❌
```

### 修复后
```
产品A，L1 → 切换到产品B，L1
  ↓
CurrentCurveRecipe = B
  ↓
ApplyRecipeToViewModel 设置 SelectedPressHead = "L1"
  ↓
显式调用 ApplyPressHeadRecipe("L1")
  ↓
清空全局ViewModel
  ↓
从B的L1压头加载数据
  ↓
刷新绘图
  ↓
包络线正确更新 ✓
```

## 关键点

1. **显式调用**：不依赖 `OnSelectedPressHeadChanged` 的自动触发
2. **无条件加载**：即使压头名称相同，也要重新加载（因为是不同产品的数据）
3. **完整流程**：调用 `ApplyPressHeadRecipe` 和 `LoadCurrentPressHeadDisplaySettings`

## 测试场景

### ✅ 场景1：压头名称相同
```
产品A，压头L1（有数据）
  ↓
切换到产品B，压头L1（有不同的数据）
  ↓
验证：B的L1数据被正确加载和显示 ✓
```

### ✅ 场景2：压头名称不同
```
产品A，压头L1
  ↓
切换到产品B，压头1（单头模式）
  ↓
验证：B的压头1数据被正确加载和显示 ✓
```

### ✅ 场景3：新产品无数据
```
产品A，压头L1（有数据）
  ↓
切换到产品B，压头L1（无数据）
  ↓
验证：包络线被清空，显示空白 ✓
```

## 日志验证

启用DEBUG日志，查看以下关键日志：

```
=== 切换产品: B ===
保存旧产品: A
加载新产品: B
加载新产品的压头数据: L1
=== 加载压头数据: L1 ===
清空全局ViewModel中的旧数据...
从CurrentCurveRecipe加载数据...
加载完成: 1 个包络线
产品切换完成
```

## 已修改的文件

✅ `Curve/Views/Curves/CurveJudgeViewModel.cs`
- 在 `OnSelectedFormulaNameChanged` 中添加显式的 `ApplyPressHeadRecipe` 调用
- 确保即使压头名称相同，也会重新加载新产品的数据

## 总结

这个修复确保了：

1. **完整的数据加载**：无论压头名称是否相同，都会加载新产品的数据
2. **正确的绘图更新**：包络线会根据新产品的数据重新绘制
3. **一致的用户体验**：切换产品时总是显示最新的数据

现在可以放心地在产品之间切换，即使压头名称相同，包络线也会正确更新。
