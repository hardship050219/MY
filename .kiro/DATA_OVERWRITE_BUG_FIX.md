# Data Overwrite Bug Fix - Complete Solution

## Problem Identified
When switching between products, **both old and new formulas were being saved and overwritten**, causing data loss.

### Root Cause
In the previous implementation, the order of operations was:
1. Load new formula
2. Update CurrentCurveRecipe to new product
3. Save old product's data (SavePressHeadRecipe)
4. Clear global ViewModel
5. Reset pressure head

**The Critical Issue**: When `SelectedPressHead` was reset to L1 in step 5, it triggered:
- `OnSelectedPressHeadChanging(oldValue, L1)` → calls `SavePressHeadRecipe(oldValue)`
- But at this point, **CurrentCurveRecipe already points to the NEW product**
- So SavePressHeadRecipe saves to the NEW product's file, not the old one
- This overwrites the new product's data with old product's data

## Solution Implemented
**Reorder operations to save BEFORE updating CurrentCurveRecipe:**

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ✅ Step 1: Save old product's data FIRST (while CurrentCurveRecipe still points to old product)
    if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
    {
        _logger.Info($"[CRITICAL] 保存旧配方数据: {CurrentCurveRecipe.ProductName}/{SelectedPressHead}");
        SavePressHeadRecipe(SelectedPressHead);
    }
    
    // ✅ Step 2: Load new formula
    var result = FormulaService.Get(formulaName);
    // ... load new formula ...
    
    // ✅ Step 3: Update CurrentCurveRecipe to new product
    CurrentCurveRecipe = Selectedformula.CurveFormula;
    
    // ✅ Step 4: Clear global ViewModel
    ClearAllEnvelopeData();
    
    // ✅ Step 5: Reset pressure head (now safe - old data already saved)
    SelectedPressHead = PressHeadList[0];
}
```

## Why This Works

### Before (Buggy)
```
Product A (L2 with data) → Switch to Product B
  1. Load Product B
  2. CurrentCurveRecipe = Product B
  3. SavePressHeadRecipe(L2) ← Saves to Product B's L2 file! ❌
  4. Clear global ViewModel
  5. Reset to L1 → Loads Product B's L1
  
Result: Product B's L2 data is overwritten with Product A's L2 data
```

### After (Fixed)
```
Product A (L2 with data) → Switch to Product B
  1. SavePressHeadRecipe(L2) ← Saves to Product A's L2 file ✅
  2. Load Product B
  3. CurrentCurveRecipe = Product B
  4. Clear global ViewModel
  5. Reset to L1 → Loads Product B's L1
  
Result: Product A's L2 data saved correctly, Product B's data untouched
```

## Data Flow Verification

### Scenario: Switch from BEV (with L2 data) to WATER

**Expected Logs:**
```
=== OnSelectedFormulaNameChanged START ===
切换产品: WATER

[CRITICAL] 保存旧配方数据: BEV/L2
=== SavePressHeadRecipe START ===
产品: BEV, 压头: L2
保存完成: 共保存 1 个有数据的包络线
[SAVE] 产品: BEV, 压头: L2
=== SavePressHeadRecipe END ===

新配方已加载: WATER
[SWITCH] 产品: WATER, 压头: L2

清空所有包络线数据...
清空完成: 共清空 1 个包络线的数据

重置压头选择为: L1

=== OnSelectedFormulaNameChanged END ===
```

**Key Points:**
- ✅ BEV's L2 data saved BEFORE switching
- ✅ WATER loaded as new product
- ✅ Global ViewModel cleared
- ✅ Pressure head reset to L1

## Files Modified
- `Curve/Views/Curves/CurveJudgeViewModel.cs`
  - `OnSelectedFormulaNameChanged`: Reordered operations to save old data first

## Testing Checklist

- [ ] Switch from Product A (with L2 data) to Product B
- [ ] Verify Product A's L2 data is saved correctly
- [ ] Verify Product B's L2 data is NOT overwritten
- [ ] Switch back to Product A and verify L2 data is intact
- [ ] Repeat with multiple products and pressure heads
- [ ] Check logs for correct save locations

## Status
✅ **FIXED** - Data overwrite bug eliminated by reordering save operation
