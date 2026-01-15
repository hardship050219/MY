# Fix: ProductName Mismatch in CurrentCurveRecipe - FINAL

## Problem Identified
The logs showed inconsistency when switching products:
```
260112 12:11:26.488  INFO: 更新 CurrentCurveRecipe: BEV -> 1
260112 12:11:26.488  INFO: 产品: 1, 压头: L2
```

When switching from product "1" to product "BEV", the CurrentCurveRecipe.ProductName was still showing "1" instead of "BEV".

## Root Cause - TWO ISSUES
1. **New CurveRecipe**: When creating a new CurveRecipe, ProductName was only set inside the `if (Selectedformula.CurveFormula == null)` block
2. **Existing CurveRecipe**: When loading an EXISTING CurveRecipe from file, it had an OLD ProductName value that was never updated

The code only updated ProductName for new recipes, not for existing ones loaded from disk.

## Solution Applied
Moved ProductName assignment OUTSIDE the null check so it ALWAYS updates, regardless of whether the CurveRecipe is new or existing:

```csharp
if (Selectedformula.CurveFormula == null)
{
    // Create new CurveRecipe with PressHeads...
    Selectedformula.CurveFormula = new CurveRecipe();
    // ... setup code ...
    FormulaService.Save(Selectedformula);
}

Selectedformula.CurveFormula ??= new CurveRecipe();

// ✅ 确保 ProductName 正确设置为当前配方名称（无论是新建还是加载的都要更新）
_logger.Info($"设置 CurveFormula.ProductName: {Selectedformula.CurveFormula.ProductName} -> {formulaName}");
Selectedformula.CurveFormula.ProductName = formulaName;
```

## Key Change
- ProductName is now set AFTER the null check, ensuring it's updated for both new AND existing CurveRecipes
- Added logging to show the old value being replaced

## Impact
- When switching products, `CurrentCurveRecipe.ProductName` will ALWAYS match the selected formula name
- Works correctly for both new formulas and existing formulas loaded from disk
- SavePressHeadRecipe will save to the correct product's recipe file
- Data isolation between products is now guaranteed

## Files Modified
- `Curve/Views/Curves/CurveJudgeViewModel.cs` - OnSelectedFormulaNameChanged method

## Expected Behavior After Fix
When switching from Product A to Product B:
```
设置 CurveFormula.ProductName: A -> B
产品: B, 压头: L1
Selectedformula.Name: B
```
(All product names now match)
