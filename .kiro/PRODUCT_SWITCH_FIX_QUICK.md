# 只切换产品不切换压头 - 快速修复

## 问题
产品A，L1 → 切换到产品B，L1 → 包络线不更新

## 原因
如果新产品的第一个压头和旧产品的当前压头名称相同，`OnSelectedPressHeadChanged` 不会被触发。

## 解决方案
在 `OnSelectedFormulaNameChanged` 中显式调用 `ApplyPressHeadRecipe`

## 修改代码

```csharp
// 在 OnSelectedFormulaNameChanged 中，设置 CurrentCurveRecipe 之后添加：

CurrentCurveRecipe = Selectedformula.CurveFormula;
SelectedcurveRecipe = Selectedformula.CurveFormula;

// ✅ 新增：显式加载新产品的压头数据
_logger.Info($"加载新产品的压头数据: {SelectedPressHead}");
ApplyPressHeadRecipe(SelectedPressHead);
LoadCurrentPressHeadDisplaySettings(SelectedPressHead);

ClearCurveLinesOnly();
HistoricalCurves.Clear();
CurrentCurve = null;
```

## 工作原理

```
切换产品
  ↓
CurrentCurveRecipe = 新产品
  ↓
ApplyRecipeToViewModel 设置 SelectedPressHead
  ↓
显式调用 ApplyPressHeadRecipe ✅
  ↓
清空 → 加载 → 刷新
  ↓
包络线正确更新 ✓
```

## 测试

```
1. 产品A，L1（有数据）
2. 切换到产品B，L1（有不同数据）
3. ✓ 验证：B的L1数据被显示
```

## 已修改

✅ `Curve/Views/Curves/CurveJudgeViewModel.cs`
- 在 `OnSelectedFormulaNameChanged` 中添加显式的 `ApplyPressHeadRecipe` 调用
