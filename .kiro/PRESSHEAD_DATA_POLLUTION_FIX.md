# 压头数据污染问题修复

## 问题描述

在同一个产品中，只切换压头不切换产品时，会出现数据污染问题：

```
1. 在L1压头设置了包络线
2. 保存
3. 切换到L2压头（L2原来没有数据）
4. 结果：L2显示了跟L1一样的数据 ❌
```

## 根本原因

在 `OnSelectedPressHeadChanged` 中，保存旧压头数据时使用了错误的压头ID：

```csharp
// ❌ 错误的流程
OnSelectedPressHeadChanged("L2")
  ↓
SelectedPressHead = "L2"  // 已经改变！
  ↓
SaveCurrentPressHeadIfChanged()
  ↓
SavePressHeadRecipeToRecipe(CurrentCurveRecipe, SelectedPressHead)  // 使用"L2"！
  ↓
但全局ViewModel仍然是L1的数据
  ↓
L1的数据被保存到L2 ❌
```

## 解决方案

### 修复1：SaveCurrentPressHeadIfChanged添加参数

```csharp
private void SaveCurrentPressHeadIfChanged(string pressHeadId = "")
{
    if (!_hasEnvelopeDataChanged)
    {
        _logger.Info("数据未改变，跳过保存");
        return;
    }

    // ✅ 如果没有指定压头ID，使用当前选中的压头
    // 如果指定了压头ID，使用指定的压头（用于保存旧压头）
    string headIdToSave = string.IsNullOrEmpty(pressHeadId) ? SelectedPressHead : pressHeadId;
    
    if (string.IsNullOrEmpty(headIdToSave))
    {
        _logger.Warn("压头ID为空");
        return;
    }

    _logger.Info($"=== 保存数据: {CurrentCurveRecipe.ProductName}/{headIdToSave} ===");
    
    // 将全局ViewModel的数据保存到指定的压头
    SavePressHeadRecipeToRecipe(CurrentCurveRecipe, headIdToSave);
    
    // 保存到磁盘
    FormulaService.Save(Selectedformula);
    RecipeManager.SaveRecipe(CurrentCurveRecipe);
    
    // 重置改变标志
    _hasEnvelopeDataChanged = false;
}
```

### 修复2：OnSelectedPressHeadChanged使用_previousPressHead

```csharp
partial void OnSelectedPressHeadChanged(string value)
{
    _logger.Info($"=== 切换压头: {value} ===");
    
    // ✅ 使用 _previousPressHead 而不是 SelectedPressHead
    // 因为 SelectedPressHead 已经改变为新的压头了
    if (!string.IsNullOrEmpty(_previousPressHead) && _previousPressHead != value)
    {
        _logger.Info($"保存旧压头: {_previousPressHead}");
        SaveCurrentPressHeadIfChanged(_previousPressHead);  // ✅ 传入旧压头ID
    }
    
    // 加载新压头的数据
    _logger.Info($"加载新压头: {value}");
    ApplyPressHeadRecipe(value);
    LoadCurrentPressHeadDisplaySettings(value);
    
    // 记录当前压头
    _previousPressHead = value;
    
    _logger.Info($"压头切换完成");
}
```

## 工作流程（修复后）

```
1. 在L1压头编辑数据
   SelectedPressHead = "L1"
   _previousPressHead = "L1"
   _hasEnvelopeDataChanged = true
   全局ViewModel = [L1的数据]

2. 点击"保存"
   SaveCurrentRecipe() 调用 SaveCurrentPressHeadIfChanged()
   SaveCurrentPressHeadIfChanged("") 使用 SelectedPressHead = "L1"
   将全局ViewModel保存到L1 ✓

3. 切换到L2压头
   OnSelectedPressHeadChanged("L2") 被触发
   SelectedPressHead = "L2"  // 改变
   
   SaveCurrentPressHeadIfChanged(_previousPressHead)  // 使用"L1"！
   SavePressHeadRecipeToRecipe(CurrentCurveRecipe, "L1")  // 保存到L1 ✓
   将全局ViewModel保存到L1 ✓
   
   ApplyPressHeadRecipe("L2")
   清空全局ViewModel
   从L2压头加载数据（无数据）
   全局ViewModel = []
   
   _previousPressHead = "L2"
```

## 关键改进

| 问题 | 原因 | 修复 |
|------|------|------|
| 数据污染 | 使用了已改变的SelectedPressHead | 使用_previousPressHead |
| 保存到错误的压头 | 没有区分旧压头和新压头 | 添加pressHeadId参数 |
| 数据混淆 | 保存时没有正确识别压头 | 显式传入旧压头ID |

## 测试场景

### ✅ 场景1：编辑L1 → 保存 → 切换到L2
```
1. L1压头 → 添加包络线 → 保存
   磁盘: L1 = [数据]

2. 切换到L2
   SaveCurrentPressHeadIfChanged("L1")  // 保存L1
   磁盘: L1 = [数据] ✓
   
   ApplyPressHeadRecipe("L2")  // 加载L2
   全局ViewModel = []  // L2无数据

3. 验证：L2显示空白 ✓
```

### ✅ 场景2：编辑L1 → 切换到L2 → 编辑L2 → 切换回L1
```
1. L1压头 → 添加数据1
   全局ViewModel = [数据1]

2. 切换到L2
   SaveCurrentPressHeadIfChanged("L1")  // 保存L1的数据1
   磁盘: L1 = [数据1] ✓
   
   ApplyPressHeadRecipe("L2")  // 加载L2
   全局ViewModel = []

3. L2压头 → 添加数据2
   全局ViewModel = [数据2]

4. 切换回L1
   SaveCurrentPressHeadIfChanged("L2")  // 保存L2的数据2
   磁盘: L2 = [数据2] ✓
   
   ApplyPressHeadRecipe("L1")  // 加载L1
   全局ViewModel = [数据1] ✓

5. 验证：L1显示数据1，L2显示数据2 ✓
```

## 日志验证

启用DEBUG日志，查看以下关键日志：

```
=== 切换压头: L2 ===
保存旧压头: L1
=== 保存数据: ProductA/L1 ===
保存完成
加载新压头: L2
=== 加载压头数据: L2 ===
清空全局ViewModel中的旧数据...
从CurrentCurveRecipe加载数据...
加载完成: 0 个包络线
压头切换完成
```

## 已修改的文件

✅ `Curve/Views/Curves/CurveJudgeViewModel.cs`
- 修改 `SaveCurrentPressHeadIfChanged()` 添加 `pressHeadId` 参数
- 修改 `OnSelectedPressHeadChanged()` 使用 `_previousPressHead` 调用保存方法

## 总结

这个修复确保了：

1. **正确的压头识别**：使用 `_previousPressHead` 而不是已改变的 `SelectedPressHead`
2. **数据隔离**：每个压头的数据被保存到正确的位置
3. **无数据污染**：L2不会显示L1的数据
4. **完整的数据保留**：切换压头时，旧压头的数据被正确保存

现在可以放心地在压头之间切换，每个压头的数据都是独立的，不会相互污染。
