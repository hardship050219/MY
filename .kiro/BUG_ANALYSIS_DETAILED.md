# Detailed Bug Analysis: Why Previous Fix Failed

## The Problem
When switching between products, the L2 pressure head showed the SAME data across all products instead of showing each product's unique L2 data.

Example:
- Product "1" L2: has 12 envelope lines with data
- Switch to Product "BEV" L2: shows the SAME 12 envelope lines (should be empty or different)
- Switch to Product "REEV" L2: shows the SAME 12 envelope lines again

## Why This Happened

### The Root Cause Chain

**Step 1: ProductName Not Updated for Existing CurveRecipes**

When loading an existing formula from disk:
```
Formula "BEV" is loaded
  ├─ CurveFormula exists (loaded from disk)
  │  └─ ProductName = "1" (OLD VALUE from previous save)
  └─ We never update ProductName to "BEV"
```

**Step 2: SavePressHeadRecipe Uses Wrong Product Name**

When saving L2 data:
```csharp
SavePressHeadRecipe("L2")
{
    // CurrentCurveRecipe.ProductName is still "1" (not "BEV")
    // So we save to: Product "1" / L2
    // Instead of: Product "BEV" / L2
}
```

**Step 3: Data Gets Saved to Wrong Product**

```
File System:
├─ Product_1/
│  └─ L2.json  ← Contains BEV's L2 data (WRONG!)
└─ Product_BEV/
   └─ L2.json  ← Empty or old data
```

**Step 4: When Loading L2 Again**

```
Switch to Product "BEV" L2
  ├─ Load from: Product_BEV/L2.json (empty)
  ├─ But CurrentCurveRecipe.ProductName = "1"
  └─ So we're actually loading from Product_1/L2.json (has data!)
```

This creates the illusion that all products have the same L2 data.

## Why the First Fix Didn't Work

The first fix only set ProductName inside the null check:
```csharp
if (Selectedformula.CurveFormula == null)
{
    Selectedformula.CurveFormula = new CurveRecipe();
    recipe.ProductName = formulaName;  // ← Only set here
    // ...
}
```

**Problem**: When loading an EXISTING CurveRecipe (not null), this code never runs, so ProductName is never updated!

## The Correct Fix

Move ProductName assignment OUTSIDE the null check:
```csharp
if (Selectedformula.CurveFormula == null)
{
    // Create new recipe...
}

Selectedformula.CurveFormula ??= new CurveRecipe();

// ✅ ALWAYS update ProductName, regardless of whether it's new or existing
Selectedformula.CurveFormula.ProductName = formulaName;
```

Now:
- New CurveRecipes get ProductName set correctly
- Existing CurveRecipes get ProductName UPDATED to the current formula name
- SavePressHeadRecipe always saves to the correct product

## Verification

After the fix, the flow should be:

```
Switch to Product "BEV"
  ├─ Load formula "BEV"
  ├─ Load CurveFormula (exists, ProductName="1")
  ├─ UPDATE ProductName: "1" → "BEV"  ← KEY FIX
  ├─ Set CurrentCurveRecipe = CurveFormula (ProductName="BEV")
  └─ Save L2 data to: Product_BEV/L2.json ✓

Switch to Product "REEV"
  ├─ Load formula "REEV"
  ├─ Load CurveFormula (exists, ProductName="BEV")
  ├─ UPDATE ProductName: "BEV" → "REEV"  ← KEY FIX
  ├─ Set CurrentCurveRecipe = CurveFormula (ProductName="REEV")
  └─ Save L2 data to: Product_REEV/L2.json ✓
```

Each product's L2 data is now saved and loaded from the correct location.
