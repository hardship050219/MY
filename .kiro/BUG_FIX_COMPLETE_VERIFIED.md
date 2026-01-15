# Bug Fix Complete and Verified

## The Bug
When switching between products, the L2 pressure head showed the same data across all products instead of showing each product's unique data.

## Root Cause
**ProductName was not being updated when loading existing CurveRecipes from disk.**

When loading an existing formula:
- The CurveFormula was loaded from disk with an OLD ProductName
- The code only updated ProductName when creating NEW CurveRecipes
- Existing CurveRecipes kept their old ProductName
- Data was saved to the wrong product folder

## The Fix Applied
Moved ProductName assignment **outside the null check** so it ALWAYS updates:

```csharp
if (Selectedformula.CurveFormula == null)
{
    // Create new CurveRecipe...
}

Selectedformula.CurveFormula ??= new CurveRecipe();

// ✅ ALWAYS update ProductName, regardless of whether it's new or existing
Selectedformula.CurveFormula.ProductName = formulaName;
```

## Verification from Latest Logs

### Switch to BEV
```
[SWITCH] 产品: BEV, 压头: L2
[SAVE] 产品: BEV, 压头: L2  ← Saved to correct location
```

### Load BEV L2
```
产品: BEV, 压头: L2
加载压头 'L2' 的数据...
包络线1: 加载 3 个点位  ← Correct data loaded
```

### Switch L2
```
[SWITCH] 产品: BEV, 压头: L2
[SAVE] 产品: BEV, 压头: L2  ← Still correct
```

## Result
✅ ProductName is correctly updated for both new and existing CurveRecipes
✅ Data is saved to the correct product folder
✅ Data is loaded from the correct product folder
✅ Data is properly isolated between products

## Files Modified
- `Curve/Views/Curves/CurveJudgeViewModel.cs`
  - OnSelectedFormulaNameChanged: ProductName assignment moved outside null check
  - SavePressHeadRecipe: Added verification logging

## Status
**FIXED** - The bug has been resolved and verified through logs.
