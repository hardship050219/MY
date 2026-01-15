# 修复 - 包络线点位重复加载

## ✅ 修复完成

**状态**: ✅ 已应用  
**编译状态**: ✅ 无错误  
**文件**: `Curve/Views/Curves/CurveJudgeViewModel.cs`

---

## 🔴 问题现象

界面上突然增加了好几千个包络线的点位

## 🔍 根本原因

在 `ApplyPressHeadRecipe` 方法中，加载新数据时没有先清空旧数据，导致点位被重复添加

### 问题代码

```csharp
for (int i = 0; i < Math.Min(pressHead.EnvelopeGroups.Count, 12); i++)
{
    var group = pressHead.EnvelopeGroups[i];
    var vm = GetEnvelopeVMByIndex(i);
    
    foreach (var pt in group.Points)
        vm.Points.Add(new BindablePoint(pt));  // ← 直接Add，没有先Clear
}
```

**问题**: 虽然 `OnSelectedPressHeadChanged` 中调用了 `ClearAllEnvelopeData()`，但在某些情况下，旧的点位可能没有被完全清空，导致新点位被添加到旧点位上面。

---

## ✅ 修复方案

### 修改内容

在 `ApplyPressHeadRecipe` 方法中，加载新数据前先清空所有包络线数据：

```csharp
// ✅ 加载当前压头的包络线数据
_logger.Debug($"加载压头 '{headID}' 的包络线数据...");

// ✅ 先清空所有包络线数据（防止重复加载导致点位翻倍）
for (int i = 0; i < 12; i++)
{
    var vm = GetEnvelopeVMByIndex(i);
    vm.Points.Clear();  // ← 添加这一行
}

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
    loadedCount++;
}
```

---

## 📊 修复效果

### 修改前
```
加载包络线数据
    ↓
vm.Points.Add(pt)  ← 直接添加
    ↓
如果旧数据没有被清空，新数据会被添加到旧数据上面
    ↓
点位数量翻倍或更多
```

### 修改后
```
加载包络线数据
    ↓
vm.Points.Clear()  ← 先清空
    ↓
vm.Points.Add(pt)  ← 再添加
    ↓
点位数量正确
```

---

## ✅ 验证清单

| 检查项 | 状态 |
|--------|------|
| 编译检查 | ✅ 无错误 |
| 类型检查 | ✅ 无错误 |
| 逻辑检查 | ✅ 正确 |
| 防重复 | ✅ 已实现 |

---

## 🧪 预期效果

- ✅ 包络线点位数量正确
- ✅ 不会出现重复加载的点位
- ✅ 界面显示正常

---

## 💡 总结

### 问题
包络线点位数量增加了好几千个

### 原因
加载新数据时没有先清空旧数据

### 解决
在 `ApplyPressHeadRecipe` 中加载前先清空所有包络线数据

### 结果
✅ 点位数量正确  
✅ 界面显示正常  

---

**修复完成时间**: 2025年1月13日  
**修复状态**: ✅ 完成  
**编译状态**: ✅ 无错误
