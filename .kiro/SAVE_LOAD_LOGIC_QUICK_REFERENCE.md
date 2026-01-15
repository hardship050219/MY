# 保存/加载逻辑 - 快速参考

## 核心原理

### 三个关键机制

1. **数据改变追踪** - `_hasEnvelopeDataChanged` 标志
2. **禁用缓存加载** - `FormulaService.Get(key, useCache: false)`
3. **切换前清空** - `ApplyPressHeadRecipe()` 开始时清空全局ViewModel

## 工作流程

### 切换产品时
```
OnSelectedFormulaNameChanged("B")
  ↓
SaveCurrentPressHeadIfChanged()  // 如果A有改变，保存A
  ↓
FormulaService.Get("B", useCache: false)  // 从磁盘加载B
  ↓
CurrentCurveRecipe = B  // 触发ApplyRecipeToViewModel
  ↓
OnSelectedPressHeadChanged("L1")  // 自动触发
  ↓
ApplyPressHeadRecipe("L1")  // 清空 → 加载 → 刷新
```

### 切换压头时
```
OnSelectedPressHeadChanged("L2")
  ↓
SaveCurrentPressHeadIfChanged()  // 如果L1有改变，保存L1
  ↓
ApplyPressHeadRecipe("L2")  // 清空 → 加载 → 刷新
```

## 关键代码片段

### 1. 数据改变时标记
```csharp
curveEnvelopeViewModel01.CurveEnvelopeChangedCallback = (index) =>
{
    _hasEnvelopeDataChanged = true;  // ✅ 标记为已改变
    RefreshEnvelopeGroupDrawing(index);
};
```

### 2. 只有改变才保存
```csharp
private void SaveCurrentPressHeadIfChanged()
{
    if (!_hasEnvelopeDataChanged)
    {
        _logger.Info("数据未改变，跳过保存");
        return;  // ✅ 不保存
    }
    
    // 保存逻辑...
    _hasEnvelopeDataChanged = false;  // 重置标志
}
```

### 3. 从磁盘加载最新数据
```csharp
// ✅ 不使用缓存，每次都从磁盘加载
var result = FormulaService.Get(formulaName, useCache: false);
```

### 4. 切换前清空旧数据
```csharp
public void ApplyPressHeadRecipe(string headID)
{
    // ✅ 第1步：清空全局ViewModel
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        vm.Points.Clear();
        vm.IsUse = false;
        vm.SelectedLineType = "实线";
    }
    
    // 第2步：加载新数据
    // ...
    
    // 第3步：重置改变标志
    _hasEnvelopeDataChanged = false;
}
```

## 测试场景

### ✅ 场景1：编辑A → 切换B → 切换回A
```
1. 编辑A的包络线
   _hasEnvelopeDataChanged = true

2. 切换到B
   SaveCurrentPressHeadIfChanged() → 保存A ✓
   加载B

3. 切换回A
   加载A的最新数据 ✓
```

### ✅ 场景2：编辑A → 不保存 → 切换B → 切换回A
```
1. 编辑A的包络线
   _hasEnvelopeDataChanged = true

2. 切换到B
   SaveCurrentPressHeadIfChanged() → 保存A ✓
   加载B

3. 切换回A
   加载A的最新数据 ✓
```

### ✅ 场景3：编辑A → 切换压头L2 → 切换回L1
```
1. 编辑A的L1压头
   _hasEnvelopeDataChanged = true

2. 切换到L2
   SaveCurrentPressHeadIfChanged() → 保存L1 ✓
   加载L2

3. 切换回L1
   加载L1的最新数据 ✓
```

## 日志检查

### 保存时的日志
```
=== 保存数据: ProductA/L1 ===
保存完成
```

### 跳过保存时的日志
```
数据未改变，跳过保存
```

### 加载时的日志
```
=== 加载压头数据: L1 ===
清空全局ViewModel中的旧数据...
从CurrentCurveRecipe加载数据...
加载完成: 1 个包络线
```

## 已修改的文件

✅ `Curve/Serives/FormulaService.cs`
- Get方法添加 `useCache` 参数
- 添加 `ClearCache()` 和 `ClearAllCaches()` 方法
- Save方法后清除缓存

✅ `Curve/Views/Curves/CurveJudgeViewModel.cs`
- 添加 `_hasEnvelopeDataChanged` 和 `_previousPressHead` 字段
- 重构 `OnSelectedFormulaNameChanged()`
- 重构 `OnSelectedPressHeadChanged()`
- 改进 `InitEnvelopeModel()` 添加数据改变标记
- 重构 `ApplyPressHeadRecipe()`
- 添加 `SaveCurrentPressHeadIfChanged()` 方法

## 常见问题

### Q: 为什么要禁用缓存？
A: 缓存会导致加载的是旧数据。禁用缓存确保每次都从磁盘加载最新数据。

### Q: 为什么要在切换前清空？
A: 防止旧数据和新数据混淆。清空后再加载新数据，确保数据一致。

### Q: 为什么要追踪数据改变？
A: 避免重复保存相同的数据。只有改变的数据才需要保存。

### Q: 什么时候会自动保存？
A: 切换产品或切换压头时，如果当前数据有改变，会自动保存。

### Q: 用户点击"保存"按钮时会发生什么？
A: `SaveCurrentRecipe()` 会直接保存，不检查改变标志。
