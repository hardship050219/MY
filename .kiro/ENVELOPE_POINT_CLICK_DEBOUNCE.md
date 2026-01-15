# 包络线点击添加 - 防误触和去重

## 需求

在鼠标点击添加包络线点时，实现：
1. **延时500ms防止误触** - 添加点后禁用点击功能500ms
2. **检查重复点** - 如果新点与上一个点相同，则不添加

## 实现方案

### 修改PointerReleased事件处理

```csharp
avaPlot.PointerReleased += (sender, e) =>
{
    if (IsUseEnvelope == false)
    {
        return;
    }

    sw.Stop();
    if (sw.Elapsed.TotalMilliseconds < 150)
    {
        if (e.InitialPressMouseButton == MouseButton.Left)
        {
            var point = e.GetCurrentPoint(avaPlot);
            var pixel = new ScottPlot.Pixel((int)point.Position.X, (int)point.Position.Y);
            var coord = plt.GetCoordinates(pixel);
            var vm = GetEnvelopeVMByIndex(SelectedEnvelopeGroupIndex);
            
            // ✅ 第1步：检查是否与上一个点重复
            if (vm.Points.Count > 0)
            {
                var lastPoint = vm.Points[vm.Points.Count - 1];
                // 如果与上一个点相同（允许小数点精度差异），则不添加
                if (Math.Abs(lastPoint.X - coord.X) < 0.01 && Math.Abs(lastPoint.Y - coord.Y) < 0.01)
                {
                    _logger.Debug($"点重复，跳过添加: ({coord.X}, {coord.Y})");
                    return;
                }
            }
            
            // ✅ 第2步：添加点
            vm.Points.Add(new BindablePoint() { X = coord.X, Y = coord.Y });
            _logger.Debug($"添加包络线点: ({coord.X}, {coord.Y})");
            RefreshEnvelopeGroupDrawing();
            
            // ✅ 第3步：延时500ms防止误触
            // 在延时期间禁用点击添加功能
            IsUseEnvelope = false;
            Task.Delay(500).ContinueWith(_ =>
            {
                IsUseEnvelope = true;
                _logger.Debug("500ms延时完成，恢复点击功能");
            });
        }
    }
};
```

## 工作流程

### 场景1：正常添加点
```
1. 用户点击图表
   ↓
2. 检查是否与上一个点重复
   - 如果重复，跳过添加
   - 如果不重复，继续
   ↓
3. 添加点到包络线
   ↓
4. 禁用点击功能（IsUseEnvelope = false）
   ↓
5. 延时500ms
   ↓
6. 恢复点击功能（IsUseEnvelope = true）
```

### 场景2：误触防护
```
用户快速点击两次
  ↓
第1次点击：添加点 → 禁用500ms
  ↓
第2次点击（在500ms内）：IsUseEnvelope = false，事件返回，不添加
  ↓
500ms后：恢复功能
```

### 场景3：重复点检查
```
用户在同一位置点击两次
  ↓
第1次点击：添加点 → 禁用500ms
  ↓
500ms后：恢复功能
  ↓
第2次点击：检查与上一个点的距离
  - 距离 < 0.01：重复，跳过添加
  - 距离 >= 0.01：不重复，添加
```

## 关键参数

| 参数 | 值 | 说明 |
|------|-----|------|
| 延时时间 | 500ms | 防止误触的延时 |
| 重复判断阈值 | 0.01 | 允许的坐标差异（用于浮点数比较） |
| 点击判断时间 | 150ms | 按下到释放的时间（短按判定为点击） |

## 日志输出

### 添加点时
```
添加包络线点: (100.5, 50.3)
500ms延时完成，恢复点击功能
```

### 重复点时
```
点重复，跳过添加: (100.5, 50.3)
```

### 误触防护时
```
IsUseEnvelope = false  // 禁用
IsUseEnvelope = true   // 恢复
```

## 用户体验

1. **防误触**：快速点击不会添加多个点
2. **去重**：同一位置点击不会添加重复点
3. **反馈**：点击后有500ms的"冷却时间"，用户能感受到系统在响应

## 已修改的文件

✅ `Curve/Views/Curves/CurveJudgeViewModel.cs`
- 修改 `CreatePlot()` 中的 `PointerReleased` 事件处理
- 添加重复点检查逻辑
- 添加500ms延时防误触

## 测试步骤

### 测试1：防误触
```
1. 启用包络线编辑（IsUseEnvelope = true）
2. 快速点击图表两次
3. ✓ 验证：只添加了1个点（第2次点击被阻止）
```

### 测试2：去重
```
1. 在同一位置点击
2. 等待500ms
3. 在同一位置再点击
4. ✓ 验证：只有1个点（第2次被识别为重复）
```

### 测试3：正常添加
```
1. 点击不同位置
2. 等待500ms
3. 点击另一个位置
4. ✓ 验证：添加了2个点
```

## 总结

这个实现确保了：

1. **防误触**：500ms延时防止快速误触
2. **去重**：检查坐标差异，避免重复点
3. **用户体验**：清晰的反馈和冷却时间
4. **精度处理**：使用0.01的阈值处理浮点数精度问题

现在用户可以放心地点击添加包络线点，不用担心误触或重复。
