# 数据丢失根本原因分析

## 问题现象
切换配方后，新配方的压头数据被旧配方的数据覆盖了。

## 根本原因

### 问题链条
```
1. 用户在配方A的L1压头编辑数据
   └─ 全局ViewModel中: A/L1的数据

2. 用户切换到配方B
   └─ OnSelectedFormulaNameChanged(B) 触发
   └─ SavePressHeadRecipe(L1) 被调用
   └─ 此时 CurrentCurveRecipe 指向 A
   └─ 全局ViewModel 中仍有 A/L1 的数据
   └─ 保存: A/L1 的数据 ✅ (正确)

3. 加载配方B
   └─ CurrentCurveRecipe = B
   └─ ClearAllEnvelopeData() 清空全局ViewModel
   └─ SelectedPressHead = L1
   └─ ApplyPressHeadRecipe(L1) 加载 B/L1 的数据
   └─ 全局ViewModel 中: B/L1 的数据 ✅ (正确)

4. 用户切换到配方B的L2压头
   └─ OnSelectedPressHeadChanging(L1, L2) 触发
   └─ SavePressHeadRecipe(L1) 被调用
   └─ 此时 CurrentCurveRecipe 指向 B
   └─ 全局ViewModel 中: B/L1 的数据
   └─ 保存: B/L1 的数据 ✅ (正确)

5. OnSelectedPressHeadChanged(L2) 触发
   └─ ClearAllEnvelopeData() 清空全局ViewModel
   └─ ApplyPressHeadRecipe(L2) 加载 B/L2 的数据
   └─ 全局ViewModel 中: B/L2 的数据 ✅ (正确)

6. 用户再次切换到配方A
   └─ OnSelectedFormulaNameChanged(A) 触发
   └─ SavePressHeadRecipe(L2) 被调用 ❌ 问题在这里！
   └─ 此时 CurrentCurveRecipe 指向 B
   └─ 全局ViewModel 中: B/L2 的数据
   └─ 但代码保存的是: A/L2 ❌ (错误的配方！)
   └─ 结果: A/L2 被 B/L2 的数据覆盖了！
```

## 问题根源

在 `OnSelectedFormulaNameChanged` 中：

```csharp
// ✅ 第1步：保存旧配方的数据（在更新CurrentCurveRecipe之前）
if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
{
    _logger.Info($"[CRITICAL] 保存旧配方数据: {CurrentCurveRecipe.ProductName}/{SelectedPressHead}");
    SavePressHeadRecipe(SelectedPressHead);  // ← 这里调用 SavePressHeadRecipe
}
```

**问题**：
- `SelectedPressHead` 是当前选中的压头（比如 L2）
- `CurrentCurveRecipe` 指向当前配方（比如 B）
- 所以 `SavePressHeadRecipe(L2)` 保存的是 **B/L2 的数据**
- 但我们想保存的是 **A/L2 的数据**（旧配方的数据）

## 为什么会这样？

因为 `SavePressHeadRecipe` 使用的是**全局ViewModel中的数据**：

```csharp
private void SavePressHeadRecipe(string headId)
{
    // ...
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);  // ← 从全局ViewModel读取
        var group = new EnvelopeGroup
        {
            Points = new ObservableCollection<BindablePoint>(
                vm.Points.Select(p => new BindablePoint(p))  // ← 读取点位
            )
        };
        pressHead.EnvelopeGroups.Add(group);
    }
    
    FormulaService.Save(Selectedformula);
    RecipeManager.SaveRecipe(CurrentCurveRecipe);  // ← 保存到 CurrentCurveRecipe
}
```

**关键问题**：
- 全局ViewModel 中的数据是**当前显示的数据**
- 当切换配方时，全局ViewModel 被清空，然后加载新配方的数据
- 所以全局ViewModel 中的数据总是**新配方的数据**
- 但 `SavePressHeadRecipe` 被调用时，`CurrentCurveRecipe` 还指向**旧配方**
- 所以保存的是：**旧配方 + 新配方的数据** ❌

## 具体场景

### 场景：从配方A切换到配方B，然后再切换回配方A

```
初始状态:
  CurrentCurveRecipe: A
  SelectedPressHead: L1
  全局ViewModel: A/L1 的数据

用户切换到配方B:
  1. SavePressHeadRecipe(L1)
     └─ CurrentCurveRecipe: A
     └─ 全局ViewModel: A/L1 的数据
     └─ 保存: A/L1 ✅
  
  2. CurrentCurveRecipe = B
  3. ClearAllEnvelopeData()
  4. ApplyPressHeadRecipe(L1)
     └─ 全局ViewModel: B/L1 的数据

用户在配方B中切换到L2:
  1. SavePressHeadRecipe(L1)
     └─ CurrentCurveRecipe: B
     └─ 全局ViewModel: B/L1 的数据
     └─ 保存: B/L1 ✅
  
  2. ClearAllEnvelopeData()
  3. ApplyPressHeadRecipe(L2)
     └─ 全局ViewModel: B/L2 的数据

用户切换回配方A:
  1. SavePressHeadRecipe(L2)  ← 这里是问题！
     └─ CurrentCurveRecipe: B  ← 还指向B
     └─ 全局ViewModel: B/L2 的数据  ← 是B的数据
     └─ 保存到: B/L2  ← 保存到B
     └─ 但实际上应该保存到: A/L2  ❌
  
  2. CurrentCurveRecipe = A
  3. ClearAllEnvelopeData()
  4. ApplyPressHeadRecipe(L2)
     └─ 从磁盘加载: A/L2
     └─ 但 A/L2 已经被 B/L2 的数据覆盖了！ ❌
```

## 解决方案

### 方案1：在保存前先加载旧配方的数据（推荐）

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ✅ 第1步：保存旧配方的数据
    if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
    {
        // 先从磁盘加载旧配方的旧压头的数据
        var oldRecipe = CurrentCurveRecipe;
        var oldPressHead = oldRecipe.PressHeads.FirstOrDefault(h => h.HeadID == SelectedPressHead);
        
        if (oldPressHead != null)
        {
            // 将磁盘数据加载到全局ViewModel
            for (int i = 0; i < Math.Min(oldPressHead.EnvelopeGroups.Count, 12); i++)
            {
                var group = oldPressHead.EnvelopeGroups[i];
                var vm = GetEnvelopeVMByIndex(i);
                vm.Points.Clear();
                foreach (var pt in group.Points)
                    vm.Points.Add(new BindablePoint(pt));
                vm.IsUse = group.IsEnabled;
                vm.SelectedLineType = group.LineStyle;
            }
        }
        
        // 现在保存（全局ViewModel中是旧配方的数据）
        SavePressHeadRecipe(SelectedPressHead);
    }
    
    // ✅ 第2步：加载新配方
    // ... 加载新配方 ...
}
```

### 方案2：直接从磁盘读取旧数据并保存

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ✅ 第1步：直接保存旧配方的数据（不依赖全局ViewModel）
    if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
    {
        SavePressHeadRecipeDirectly(CurrentCurveRecipe, SelectedPressHead);
    }
    
    // ✅ 第2步：加载新配方
    // ... 加载新配方 ...
}

private void SavePressHeadRecipeDirectly(CurveRecipe recipe, string headId)
{
    // 直接从 recipe 对象中读取数据，不使用全局ViewModel
    var pressHead = recipe.PressHeads.FirstOrDefault(h => h.HeadID == headId);
    if (pressHead == null)
        return;
    
    // 直接保存到磁盘
    FormulaService.Save(Selectedformula);
    RecipeManager.SaveRecipe(recipe);
}
```

### 方案3：在切换前保存全局ViewModel到旧配方

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ✅ 第1步：保存旧配方的数据
    if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
    {
        var oldRecipe = CurrentCurveRecipe;
        var oldFormula = Selectedformula;
        
        // 将全局ViewModel中的数据保存到旧配方
        SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);
        
        // 保存到磁盘
        FormulaService.Save(oldFormula);
        RecipeManager.SaveRecipe(oldRecipe);
    }
    
    // ✅ 第2步：加载新配方
    // ... 加载新配方 ...
}

private void SavePressHeadRecipeToRecipe(CurveRecipe recipe, string headId)
{
    var pressHead = recipe.PressHeads.FirstOrDefault(h => h.HeadID == headId);
    if (pressHead == null)
        return;
    
    pressHead.EnvelopeGroups.Clear();
    
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        var group = new EnvelopeGroup
        {
            GroupID = (i + 1).ToString(),
            IsEnabled = vm.IsUse,
            LineStyle = vm.SelectedLineType,
            Points = new ObservableCollection<BindablePoint>(
                vm.Points.Select(p => new BindablePoint(p))
            )
        };
        pressHead.EnvelopeGroups.Add(group);
    }
}
```

## 推荐方案

**方案3** 最简洁，只需要：
1. 在切换配方前，保存全局ViewModel到**旧配方对象**
2. 保存旧配方到磁盘
3. 然后加载新配方

这样就不会出现数据被覆盖的问题。

## 关键修复点

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ✅ 保存旧配方的数据到旧配方对象
    if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
    {
        var oldRecipe = CurrentCurveRecipe;  // ← 保存旧配方的引用
        var oldFormula = Selectedformula;    // ← 保存旧Formula的引用
        
        // 将全局ViewModel保存到旧配方
        SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);
        
        // 保存到磁盘
        FormulaService.Save(oldFormula);
        RecipeManager.SaveRecipe(oldRecipe);
    }
    
    // ✅ 现在加载新配方
    var result = FormulaService.Get(formulaName);
    // ...
}
```

这样就能确保：
- ✅ 旧配方的数据保存到旧配方对象
- ✅ 旧配方的对象保存到磁盘
- ✅ 新配方的数据不会被覆盖
