# 点击防误触和去重 - 快速参考

## 需求
1. 添加点后延时500ms防止误触
2. 检查重复点，相同位置不添加

## 实现

### 重复点检查
```csharp
if (vm.Points.Count > 0)
{
    var lastPoint = vm.Points[vm.Points.Count - 1];
    // 距离 < 0.01 则认为重复
    if (Math.Abs(lastPoint.X - coord.X) < 0.01 && 
        Math.Abs(lastPoint.Y - coord.Y) < 0.01)
    {
        return;  // 不添加
    }
}
```

### 500ms延时防误触
```csharp
vm.Points.Add(new BindablePoint() { X = coord.X, Y = coord.Y });

// 禁用点击功能
IsUseEnvelope = false;

// 延时500ms后恢复
Task.Delay(500).ContinueWith(_ =>
{
    IsUseEnvelope = true;
});
```

## 工作原理

```
点击
  ↓
检查重复 ✓
  ↓
添加点
  ↓
禁用500ms
  ↓
恢复
```

## 测试

```
1. 快速点击两次 → 只添加1个点 ✓
2. 同一位置点击 → 只添加1个点 ✓
3. 不同位置点击 → 添加2个点 ✓
```

## 已修改

✅ `Curve/Views/Curves/CurveJudgeViewModel.cs`
- PointerReleased 事件处理
- 添加重复检查
- 添加500ms延时
