# Root Cause: Data Saved to Wrong Product Location

## The Real Problem
When switching products, data is being saved to BOTH the old and new product locations, causing data corruption.

## How It Happens

### Scenario: Switch from Product "1" L2 to Product "BEV"

**Timeline:**
```
12:17:53 - Product "1" L2 loaded with 4 envelope points
12:18:00 - User switches to Product "BEV"
  ├─ OnSelectedFormulaNameChanged("BEV") triggered
  ├─ Load new formula "BEV"
  ├─ Update CurrentCurveRecipe.ProductName: "1" → "BEV"
  ├─ OnSelectedPressHeadChanging: L2 → L1
  │  └─ SavePressHeadRecipe("L2")
  │     ├─ CurrentCurveRecipe.ProductName = "BEV" ✓
  │     ├─ But CurrentCurveRecipe.PressHeads still contains Product "1"'s data!
  │     └─ Save to: Product_BEV/L2.json (with Product "1"'s data) ✗
  ├─ OnSelectedPressHeadChanged: L1
  │  └─ ClearAllEnvelopeData()
  │  └─ ApplyPressHeadRecipe("L1")
  └─ Reset SelectedPressHead to L1
```

## The Core Issue

**SavePressHeadRecipe saves based on TWO things:**
1. `CurrentCurveRecipe.ProductName` - determines which product folder
2. `CurrentCurveRecipe.PressHeads` - contains the actual data

**The Bug:**
- ProductName is updated to "BEV" ✓
- But PressHeads still contains Product "1"'s data ✗
- So we save Product "1"'s L2 data to Product_BEV/L2.json

## Why This Causes the Symptom

When loading Product "BEV" L2 later:
```
ApplyPressHeadRecipe("L2")
  ├─ Load from CurrentCurveRecipe.PressHeads
  ├─ Find L2 presshead
  └─ Load 4 envelope points (which are actually Product "1"'s data!)
```

The data appears to be the same across all products because:
1. Product "1"'s L2 data was saved to Product_BEV/L2.json
2. When loading Product "BEV" L2, we get Product "1"'s data
3. Same happens for other products

## The Fix

**Option 1: Clear PressHeads When Switching**
```csharp
CurrentCurveRecipe = Selectedformula.CurveFormula;
CurrentCurveRecipe.PressHeads.Clear(); // ← Clear old data
// Then rebuild PressHeads for new product
```

**Option 2: Ensure Each Formula Has Isolated CurveRecipe**
```csharp
// Verify that each formula's CurveRecipe is independent
// Not shared or reused from previous formula
```

**Option 3: Load PressHeads from Disk**
```csharp
// When switching products, reload PressHeads from the new product's files
// Don't reuse the old PressHeads
```

## Verification Logs

The new logs will show:
```
[BEFORE] CurveFormula.ProductName: 1
[AFTER] CurveFormula.ProductName: BEV
[UPDATE] CurrentCurveRecipe.ProductName: BEV
[SAVE] Selectedformula.Name: BEV
[SAVE] CurrentCurveRecipe.ProductName: BEV
[SAVE] 保存到: BEV/L2
```

If ProductName and actual saved data don't match, we've found the bug!
