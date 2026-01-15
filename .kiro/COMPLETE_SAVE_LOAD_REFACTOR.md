# 完整的保存/加载逻辑重构方案

## 需求分析

### 需求1：只有数据改变才保存
- 需要追踪数据是否被修改
- 只在用户主动点击"保存"或切换时，如果有改变才保存
- 避免重复保存相同的数据

### 需求2：每次切换都从文件加载最新数据
- 禁用缓存或在加载前清除缓存
- 确保加载的是磁盘上的最新数据
- 适用于切换产品和切换压头

### 需求3：切换前清空上一次的包络线
- 在加载新数据前，先清空全局ViewModel
- 防止旧数据和新数据混淆

## 设计方案

### 1. 数据变更追踪

添加一个标志来追踪数据是否被修改：

```csharp
private bool _hasEnvelopeDataChanged = false;

// 当包络线数据改变时设置为true
private void OnEnvelopeDataChanged()
{
    _hasEnvelopeDataChanged = true;
}

// 保存后重置
private void ResetChangeFlag()
{
    _hasEnvelopeDataChanged = false;
}
```

### 2. 保存逻辑

```csharp
// 只有数据改变才保存
private void SaveIfChanged()
{
    if (!_hasEnvelopeDataChanged)
    {
        _logger.Info("数据未改变，跳过保存");
        return;
    }
    
    // 保存逻辑...
    _hasEnvelopeDataChanged = false;
}
```

### 3. 加载逻辑

```csharp
// 从文件加载最新数据（不用缓存）
private void LoadFromDisk(string productName, string pressHeadId)
{
    // 1. 清除缓存
    FormulaService.ClearCache(productName);
    
    // 2. 从磁盘加载
    var result = FormulaService.Get(productName);
    
    // 3. 清空全局ViewModel
    ClearAllEnvelopeData();
    
    // 4. 加载到全局ViewModel
    ApplyPressHeadRecipe(pressHeadId);
}
```

## 完整流程

### 场景：编辑A → 切换到B → 切换回A

```
1. 编辑产品A的包络线
   全局ViewModel: [修改后的数据]
   _hasEnvelopeDataChanged = true
   磁盘: A.json = [旧数据]

2. 切换到产品B
   a. SaveIfChanged() 检查 _hasEnvelopeDataChanged
      - 如果为true，保存到磁盘
      - 磁盘: A.json = [修改后的数据]
      - _hasEnvelopeDataChanged = false
   
   b. LoadFromDisk("B", "L1")
      - 清除缓存
      - 从磁盘加载B
      - 清空全局ViewModel
      - 加载B的数据到全局ViewModel
      - 全局ViewModel: [B的数据]

3. 切换回产品A
   a. SaveIfChanged() 检查 _hasEnvelopeDataChanged
      - 如果为false（B没有改变），跳过保存
      - 磁盘: B.json = [B的数据]
   
   b. LoadFromDisk("A", "L1")
      - 清除缓存
      - 从磁盘加载A
      - 清空全局ViewModel
      - 加载A的数据到全局ViewModel
      - 全局ViewModel: [修改后的数据] ✓
```

## 实现细节

### 1. 禁用缓存

在 `FormulaService.Get()` 中添加选项：

```csharp
public Result<TFormula> Get(string key, bool useCache = true)
{
    // ... 获取文件信息 ...
    
    // 如果不使用缓存，直接加载
    if (!useCache)
    {
        return _configManager.LoadConfig<TFormula>(fullPath);
    }
    
    // 否则使用缓存逻辑
    if (Caches.TryGetValue(fullPath, out var cache) 
        && cache.WriteTime == fileInfo.LastWriteTime 
        && cache.Size == fileInfo.Length 
        &&  cache.Formula is TFormula result)
        return result;
    
    // ... 加载并缓存 ...
}
```

### 2. 清空缓存方法

```csharp
public void ClearCache(string key)
{
    var fileName = key.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
        ? key
        : $"{key}.json";
    
    var fullPath = $"{BasePath}/{fileName}";
    if (Caches.ContainsKey(fullPath))
    {
        Caches.Remove(fullPath);
    }
}

public void ClearAllCaches()
{
    Caches.Clear();
}
```

### 3. 切换产品时的完整流程

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    try
    {
        if (string.IsNullOrEmpty(formulaName))
            return;

        _logger.Info($"=== 切换产品: {formulaName} ===");
        
        // 第1步：保存旧产品的数据（如果有改变）
        if (CurrentCurveRecipe != null && !string.IsNullOrEmpty(SelectedPressHead))
        {
            _logger.Info($"保存旧产品: {CurrentCurveRecipe.ProductName}");
            SaveCurrentPressHeadIfChanged();
        }
        
        // 第2步：加载新产品
        _logger.Info($"加载新产品: {formulaName}");
        var result = FormulaService.Get(formulaName, useCache: false);  // 不用缓存
        
        if (result.IsError())
        {
            await MessageBox.ShowAsync(result.Message ?? "", "错误！");
            return;
        }

        Selectedformula = result.Value!;
        Selectedformula.CurveFormula ??= new CurveRecipe();
        Selectedformula.CurveFormula.ProductName = formulaName;

        // 第3步：设置CurrentCurveRecipe（会触发ApplyRecipeToViewModel）
        CurrentCurveRecipe = Selectedformula.CurveFormula;
        
        // 第4步：清空导入的曲线
        ClearCurveLinesOnly();
        HistoricalCurves.Clear();
        CurrentCurve = null;
        
        _logger.Info($"产品切换完成");
    }
    catch (Exception e)
    {
        _logger.Error(e);
        MainWindow.ShowNotification($"错误:{e.Message}");
    }
}
```

### 4. 切换压头时的完整流程

```csharp
partial void OnSelectedPressHeadChanged(string value)
{
    _logger.Info($"=== 切换压头: {value} ===");
    
    // 第1步：保存旧压头的数据（如果有改变）
    if (!string.IsNullOrEmpty(_previousPressHead) && _previousPressHead != value)
    {
        _logger.Info($"保存旧压头: {_previousPressHead}");
        SaveCurrentPressHeadIfChanged();
    }
    
    // 第2步：加载新压头的数据
    _logger.Info($"加载新压头: {value}");
    ApplyPressHeadRecipe(value);
    LoadCurrentPressHeadDisplaySettings(value);
    
    // 第3步：记录当前压头
    _previousPressHead = value;
    
    _logger.Info($"压头切换完成");
}

private string _previousPressHead = "";
```

### 5. 保存逻辑

```csharp
private void SaveCurrentPressHeadIfChanged()
{
    if (!_hasEnvelopeDataChanged)
    {
        _logger.Info("数据未改变，跳过保存");
        return;
    }

    if (CurrentCurveRecipe == null || string.IsNullOrEmpty(SelectedPressHead))
        return;

    _logger.Info($"保存数据: {CurrentCurveRecipe.ProductName}/{SelectedPressHead}");
    
    // 将全局ViewModel的数据保存到CurrentCurveRecipe
    SavePressHeadRecipeToRecipe(CurrentCurveRecipe, SelectedPressHead);
    
    // 保存到磁盘
    FormulaService.Save(Selectedformula);
    RecipeManager.SaveRecipe(CurrentCurveRecipe);
    
    // 重置改变标志
    _hasEnvelopeDataChanged = false;
    
    _logger.Info($"保存完成");
}
```

### 6. 加载逻辑

```csharp
public void ApplyPressHeadRecipe(string headID)
{
    if (CurrentCurveRecipe == null)
        return;

    _logger.Info($"=== 加载压头数据: {headID} ===");
    
    var pressHead = CurrentCurveRecipe.PressHeads.FirstOrDefault(h => h.HeadID == headID);
    if (pressHead == null)
    {
        _logger.Warn($"压头 '{headID}' 不存在");
        return;
    }

    // 第1步：清空全局ViewModel
    _logger.Debug("清空全局ViewModel");
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        vm.Points.Clear();
        vm.IsUse = false;
        vm.SelectedLineType = "实线";
    }

    // 第2步：从CurrentCurveRecipe加载数据
    _logger.Debug("从CurrentCurveRecipe加载数据");
    int loadedCount = 0;
    for (int i = 0; i < Math.Min(pressHead.EnvelopeGroups.Count, 12); i++)
    {
        var group = pressHead.EnvelopeGroups[i];
        var vm = GetEnvelopeVMByIndex(i);
        
        foreach (var pt in group.Points)
            vm.Points.Add(new BindablePoint(pt));
        
        vm.SelectedLineType = group.LineStyle;
        vm.IsUse = group.IsEnabled;
        vm.UpdateIndexes();
        
        if (group.Points.Count > 0)
            loadedCount++;
    }

    _logger.Info($"加载完成: {loadedCount} 个包络线");

    // 第3步：刷新绘图
    RefreshAllEnvelopePlots();
    
    // 第4步：重置改变标志
    _hasEnvelopeDataChanged = false;
}
```

### 7. 数据改变时的回调

在 `CurveEnvelopeViewModel` 中，当数据改变时调用：

```csharp
// 在CurveEnvelopeViewModel中
public void OnPointsChanged()
{
    // 通知主ViewModel数据已改变
    _parentViewModel?.OnEnvelopeDataChanged();
}
```

或者在 `CurveJudgeViewModel` 中监听：

```csharp
private void InitEnvelopeModel()
{
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        vm.CurveEnvelopeChangedCallback = (index) =>
        {
            _hasEnvelopeDataChanged = true;  // 标记为已改变
            RefreshEnvelopeGroupDrawing(index);
        };
    }
}
```

## 总结

这个设计确保：

1. ✅ **只保存改变的数据**：通过 `_hasEnvelopeDataChanged` 标志追踪
2. ✅ **每次加载都是最新数据**：禁用缓存或在加载前清除缓存
3. ✅ **切换前清空旧数据**：在 `ApplyPressHeadRecipe` 中清空全局ViewModel
4. ✅ **数据一致性**：保存前检查改变标志，加载时从磁盘读取

## 关键改进点

| 问题 | 解决方案 |
|------|--------|
| 重复保存 | 添加 `_hasEnvelopeDataChanged` 标志 |
| 缓存导致数据不一致 | 在加载前清除缓存或禁用缓存 |
| 旧数据混淆 | 加载前清空全局ViewModel |
| 切换时数据丢失 | 切换前保存改变的数据 |
