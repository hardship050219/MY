# Bug Analysis: PressHeads Data Not Isolated Between Products

## Symptom
When switching from Product "1" L2 to Product "BEV" L2, the same data appears (4 envelope points) instead of showing BEV's L2 data.

## Log Evidence
```
12:17:53 - Product "1" L2: 包络线1: 加载 4 个点位
12:18:00 - Switch to Product "BEV"
  ├─ 设置 CurveFormula.ProductName: BEV -> BEV ✓
  └─ 产品: BEV, 压头: L2
12:18:02 - Load BEV L2:
  └─ 包络线1: 加载 4 个点位 ← SAME DATA!
```

## Root Cause Hypothesis
The issue is likely that `CurrentCurveRecipe.PressHeads` still contains Product "1"'s PressHeads data even after switching to Product "BEV".

When `ApplyPressHeadRecipe("L2")` executes:
```csharp
var pressHead = CurrentCurveRecipe.PressHeads.FirstOrDefault(h => h.HeadID == "L2");
// This finds Product "1"'s L2 because PressHeads wasn't updated!
```

## Possible Causes

### Cause 1: Shared PressHeads Reference
If multiple formulas share the same PressHeads list object (not a copy), then updating one affects all.

### Cause 2: PressHeads Not Reloaded
When loading an existing CurveRecipe from disk, the PressHeads might contain old data that wasn't cleared.

### Cause 3: Formula.CurveFormula Pointing to Wrong Object
The `Selectedformula.CurveFormula` might be pointing to the previous formula's CurveRecipe instead of the new one.

## Investigation Steps

1. **Check PressHeads Count and Content**
   - Log PressHeads.Count after loading each formula
   - Log each PressHead's HeadID and EnvelopeGroups.Count
   - Verify they match the expected product

2. **Check Object References**
   - Verify that each formula has its own CurveRecipe instance
   - Check if CurveRecipe objects are being reused across formulas

3. **Check Data Persistence**
   - Verify that when saving Product "1" L2, it saves to the correct file
   - Verify that when loading Product "BEV" L2, it loads from the correct file

## Expected Fix
Ensure that:
1. Each formula has its own CurveRecipe instance
2. PressHeads are properly isolated per product
3. When switching products, the new CurveRecipe's PressHeads are loaded correctly
4. Data is saved and loaded from the correct product-specific files
