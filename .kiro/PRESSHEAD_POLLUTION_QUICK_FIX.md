# 压头数据污染 - 快速修复

## 问题
L1压头设置数据 → 保存 → 切换到L2 → L2显示了L1的数据

## 原因
保存时使用了已改变的 `SelectedPressHead` 而不是旧压头ID

```
OnSelectedPressHeadChanged("L2")
  ↓
SelectedPressHead = "L2"  // 已改变！
  ↓
SaveCurrentPressHeadIfChanged()
  ↓
使用 SelectedPressHead = "L2"  // ❌ 错误！
  ↓
L1的数据被保存到L2
```

## 解决方案

### 修复1：SaveCurrentPressHeadIfChanged添加参数
```csharp
private void SaveCurrentPressHeadIfChanged(string pressHeadId = "")
{
    // ...
    string headIdToSave = string.IsNullOrEmpty(pressHeadId) ? SelectedPressHead : pressHeadId;
    // ...
    SavePressHeadRecipeToRecipe(CurrentCurveRecipe, headIdToSave);
}
```

### 修复2：OnSelectedPressHeadChanged使用_previousPressHead
```csharp
partial void OnSelectedPressHeadChanged(string value)
{
    if (!string.IsNullOrEmpty(_previousPressHead) && _previousPressHead != value)
    {
        // ✅ 使用 _previousPressHead 而不是 SelectedPressHead
        SaveCurrentPressHeadIfChanged(_previousPressHead);
    }
    
    ApplyPressHeadRecipe(value);
    LoadCurrentPressHeadDisplaySettings(value);
    
    _previousPressHead = value;
}
```

## 工作原理

```
切换压头
  ↓
使用 _previousPressHead 保存旧压头 ✅
  ↓
加载新压头
  ↓
更新 _previousPressHead
```

## 测试

```
1. L1压头 → 添加数据 → 保存
2. 切换到L2
3. ✓ 验证：L2显示空白（不是L1的数据）
```

## 已修改

✅ `Curve/Views/Curves/CurveJudgeViewModel.cs`
- SaveCurrentPressHeadIfChanged() 添加 pressHeadId 参数
- OnSelectedPressHeadChanged() 使用 _previousPressHead
