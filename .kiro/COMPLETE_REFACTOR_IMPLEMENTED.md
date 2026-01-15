# 完整的保存/加载逻辑重构 - 实现完成

## 实现总结

已完成对包络线保存/加载逻辑的完整重构，确保：

1. ✅ **只有数据改变才保存** - 通过 `_hasEnvelopeDataChanged` 标志追踪
2. ✅ **每次切换都从文件加载最新数据** - 禁用缓存或在加载前清除缓存
3. ✅ **切换前清空上一次的包络线** - 在 `ApplyPressHeadRecipe` 中清空全局ViewModel

## 修改的文件

### 1. Curve/Serives/FormulaService.cs

#### 修改1：Get方法添加useCache参数
```csharp
public Result<TFormula> Get(string key, bool useCache = true)
{
    // ... 获取文件信息 ...
    
    // ✅ 如果不使用缓存，直接加载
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

#### 修改2：添加清除缓存方法
```csharp
/// <summary>
/// 清除指定配方的缓存
/// </summary>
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

/// <summary>
/// 清除所有缓存
/// </summary>
public void ClearAllCaches()
{
    Caches.Clear();
}
```

#### 修改3：Save方法后清除缓存
```csharp
public Result Save(TFormula formula, string filePath = "")
{
    // ... 保存逻辑 ...
    var result = _configManager.SaveConfig(formula);
    
    // ✅ 保存后清除缓存，确保下次加载时从磁盘重新读取
    if (result.IsOk() && context.SavePath != null)
    {
        var fullPath = context.SavePath;
        if (Caches.ContainsKey(fullPath))
        {
            Caches.Remove(fullPath);
        }
    }
    
    return result;
}
```

### 2. Curve/Views/Curves/CurveJudgeViewModel.cs

#### 修改1：添加数据改变追踪字段
```csharp
// ✅ 数据改变追踪
private bool _hasEnvelopeDataChanged = false;
private string _previousPressHead = "";
```

#### 修改2：重构OnSelectedFormulaNameChanged
```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // 第1步：保存旧产品的数据（如果有改变）
    if (CurrentCurveRecipe != null && !string.IsNullOrEmpty(SelectedPressHead))
    {
        SaveCurrentPressHeadIfChanged();
    }
    
    // 第2步：加载新产品（不使用缓存）
    var result = FormulaService.Get(formulaName, useCache: false);
    
    // 第3步：设置CurrentCurveRecipe（会触发ApplyRecipeToViewModel）
    CurrentCurveRecipe = Selectedformula.CurveFormula;
    
    // 第4步：清空导入的曲线
    ClearCurveLinesOnly();
    HistoricalCurves.Clear();
    CurrentCurve = null;
}
```

#### 修改3：重构OnSelectedPressHeadChanged
```csharp
partial void OnSelectedPressHeadChanged(string value)
{
    // 第1步：保存旧压头的数据（如果有改变）
    if (!string.IsNullOrEmpty(_previousPressHead) && _previousPressHead != value)
    {
        SaveCurrentPressHeadIfChanged();
    }
    
    // 第2步：加载新压头的数据
    ApplyPressHeadRecipe(value);
    LoadCurrentPressHeadDisplaySettings(value);
    
    // 第3步：记录当前压头
    _previousPressHead = value;
}
```

#### 修改4：改进InitEnvelopeModel
```csharp
// 在CurveEnvelopeChangedCallback中添加数据改变标志
curveEnvelopeViewModel01.CurveEnvelopeChangedCallback = (index) =>
{
    _hasEnvelopeDataChanged = true;  // ✅ 标记数据已改变
    RefreshEnvelopeGroupDrawing(index);
};
// ... 其他11个包络线类似 ...
```

#### 修改5：重构ApplyPressHeadRecipe
```csharp
public void ApplyPressHeadRecipe(string headID)
{
    // 第1步：清空全局ViewModel（切换前清空上一次的包络线）
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        vm.Points.Clear();
        vm.IsUse = false;
        vm.SelectedLineType = "实线";
    }

    // 第2步：从CurrentCurveRecipe加载数据
    for (int i = 0; i < Math.Min(pressHead.EnvelopeGroups.Count, 12); i++)
    {
        // ... 加载数据 ...
    }

    // 第3步：刷新绘图
    RefreshAllEnvelopePlots();
    
    // 第4步：重置改变标志（加载后数据未改变）
    _hasEnvelopeDataChanged = false;
}
```

#### 修改6：添加SaveCurrentPressHeadIfChanged方法
```csharp
/// <summary>
/// 只有数据改变时才保存当前压头的数据
/// </summary>
private void SaveCurrentPressHeadIfChanged()
{
    if (!_hasEnvelopeDataChanged)
    {
        _logger.Info("数据未改变，跳过保存");
        return;
    }

    if (CurrentCurveRecipe == null || string.IsNullOrEmpty(SelectedPressHead))
        return;

    _logger.Info($"=== 保存数据: {CurrentCurveRecipe.ProductName}/{SelectedPressHead} ===");
    
    // 将全局ViewModel的数据保存到CurrentCurveRecipe
    SavePressHeadRecipeToRecipe(CurrentCurveRecipe, SelectedPressHead);
    
    // 保存到磁盘
    FormulaService.Save(Selectedformula);
    RecipeManager.SaveRecipe(CurrentCurveRecipe);
    
    // 重置改变标志
    _hasEnvelopeDataChanged = false;
}
```

## 工作流程

### 场景1：编辑A → 切换到B → 切换回A

```
1. 编辑产品A的包络线
   全局ViewModel: [修改后的数据]
   _hasEnvelopeDataChanged = true
   磁盘: A.json = [旧数据]

2. 切换到产品B
   a. SaveCurrentPressHeadIfChanged()
      - 检查 _hasEnvelopeDataChanged = true
      - 保存到磁盘
      - 磁盘: A.json = [修改后的数据] ✓
      - _hasEnvelopeDataChanged = false
   
   b. FormulaService.Get("B", useCache: false)
      - 不使用缓存，从磁盘加载
      - 磁盘: B.json = [B的数据]
   
   c. ApplyPressHeadRecipe("L1")
      - 清空全局ViewModel
      - 加载B的数据
      - 全局ViewModel: [B的数据]
      - _hasEnvelopeDataChanged = false

3. 切换回产品A
   a. SaveCurrentPressHeadIfChanged()
      - 检查 _hasEnvelopeDataChanged = false
      - 跳过保存（B没有改变）
   
   b. FormulaService.Get("A", useCache: false)
      - 不使用缓存，从磁盘加载
      - 磁盘: A.json = [修改后的数据] ✓
   
   c. ApplyPressHeadRecipe("L1")
      - 清空全局ViewModel
      - 加载A的数据
      - 全局ViewModel: [修改后的数据] ✓
      - _hasEnvelopeDataChanged = false
```

### 场景2：编辑A → 不保存 → 切换到B → 切换回A

```
1. 编辑产品A的包络线
   全局ViewModel: [修改后的数据]
   _hasEnvelopeDataChanged = true
   磁盘: A.json = [旧数据]

2. 切换到产品B
   a. SaveCurrentPressHeadIfChanged()
      - 检查 _hasEnvelopeDataChanged = true
      - 保存到磁盘
      - 磁盘: A.json = [修改后的数据] ✓
   
   b. 加载B
      - 全局ViewModel: [B的数据]

3. 切换回产品A
   a. SaveCurrentPressHeadIfChanged()
      - 检查 _hasEnvelopeDataChanged = false
      - 跳过保存
   
   b. 加载A
      - 全局ViewModel: [修改后的数据] ✓
```

## 关键改进

| 需求 | 实现方式 | 效果 |
|------|--------|------|
| 只保存改变的数据 | `_hasEnvelopeDataChanged` 标志 + `SaveCurrentPressHeadIfChanged()` | 避免重复保存 |
| 每次加载最新数据 | `FormulaService.Get(key, useCache: false)` | 确保从磁盘加载 |
| 切换前清空旧数据 | `ApplyPressHeadRecipe()` 开始时清空 | 防止数据混淆 |
| 数据一致性 | 保存前检查改变标志，加载时重置标志 | 内存和磁盘同步 |

## 测试步骤

### 测试1：编辑后切换
```
1. 产品A → 添加包络线 → 切换到B
   ✓ 验证：A的数据被保存到磁盘
   ✓ 验证：B的数据被加载

2. 切换回A
   ✓ 验证：A的数据被正确加载
```

### 测试2：不编辑直接切换
```
1. 产品A（无改变） → 切换到B
   ✓ 验证：没有保存操作（日志显示"数据未改变，跳过保存"）

2. 切换回A
   ✓ 验证：A的数据被正确加载
```

### 测试3：编辑多个压头
```
1. 产品A，压头L1 → 添加数据 → 切换到压头L2
   ✓ 验证：L1的数据被保存
   ✓ 验证：L2的数据被加载

2. 切换回L1
   ✓ 验证：L1的数据被正确加载
```

## 日志验证

启用DEBUG日志，查看以下关键日志：

```
=== 切换产品: B ===
保存旧产品: A
=== 保存数据: A/L1 ===
保存完成
加载新产品: B
产品切换完成

=== 切换压头: L2 ===
保存旧压头: L1
=== 保存数据: A/L1 ===
保存完成
加载新压头: L2
压头切换完成

=== 加载压头数据: L1 ===
清空全局ViewModel中的旧数据...
从CurrentCurveRecipe加载数据...
加载完成: 1 个包络线
```

## 总结

这个完整的重构确保了：

1. **数据完整性**：只有改变的数据才会被保存，避免覆盖
2. **数据一致性**：每次加载都从磁盘读取最新数据，不依赖缓存
3. **用户体验**：切换时自动清空旧数据，防止混淆
4. **性能优化**：避免不必要的保存操作

现在可以放心地在产品和压头之间切换，数据不会丢失或混淆。
