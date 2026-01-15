# 包络框数据丢失 - 修复方案

## ✅ 问题确认

**现象**: 保存产品A的L1压头数据后，切换到B再切回A，数据消失

**根本原因**: 切换产品时只保存了当前压头的数据，其他压头的数据被覆盖

**解决方案**: 切换产品时保存**所有压头**的数据

---

## 🔧 修复代码

### 修改位置

**文件**: `Curve/Views/Curves/CurveJudgeViewModel.cs`

**方法**: `OnSelectedFormulaNameChanged()`

**行号**: 第1步保存旧配方的部分

### 修改前

```csharp
// ✅ 第1步：保存旧配方的数据（在更新CurrentCurveRecipe之前）
if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
{
    _logger.Info($"[CRITICAL] 保存旧配方数据: {CurrentCurveRecipe.ProductName}/{SelectedPressHead}");
    
    // 保存旧配方和旧Formula的引用
    var oldRecipe = CurrentCurveRecipe;
    var oldFormula = Selectedformula;
    
    // 将全局ViewModel中的数据保存到旧配方对象
    SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);  // ❌ 只保存当前压头
    
    // 保存旧配方到磁盘
    _logger.Info($"保存旧配方到磁盘: {oldFormula?.Name}");
    FormulaService.Save(oldFormula);
    RecipeManager.SaveRecipe(oldRecipe);
    _logger.Info($"旧配方保存完成");
}
```

### 修改后

```csharp
// ✅ 第1步：保存旧配方的数据（在更新CurrentCurveRecipe之前）
if (CurrentCurveRecipe != null)
{
    _logger.Info($"[CRITICAL] 保存旧配方所有压头数据: {CurrentCurveRecipe.ProductName}");
    
    // 保存旧配方和旧Formula的引用
    var oldRecipe = CurrentCurveRecipe;
    var oldFormula = Selectedformula;
    
    // ✅ 保存所有压头的数据，不仅仅是当前压头
    foreach (var pressHeadId in PressHeadList)
    {
        _logger.Info($"保存压头: {pressHeadId}");
        SavePressHeadRecipeToRecipe(oldRecipe, pressHeadId);
    }
    
    // 保存旧配方到磁盘
    _logger.Info($"保存旧配方到磁盘: {oldFormula?.Name}");
    FormulaService.Save(oldFormula);
    RecipeManager.SaveRecipe(oldRecipe);
    _logger.Info($"旧配方保存完成");
}
```

---

## 📝 修改详解

### 关键改变

**修改前**:
```csharp
if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
{
    SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);  // ❌ 只保存当前压头
}
```

**修改后**:
```csharp
if (CurrentCurveRecipe != null)  // ✅ 移除了SelectedPressHead的检查
{
    foreach (var pressHeadId in PressHeadList)  // ✅ 遍历所有压头
    {
        SavePressHeadRecipeToRecipe(oldRecipe, pressHeadId);  // ✅ 保存每个压头
    }
}
```

### 为什么这样修改？

1. **保存所有压头**: 不仅保存当前压头，而是保存所有压头的数据
2. **防止数据丢失**: 即使用户没有切换到某个压头，该压头的数据也会被保存
3. **完整性**: 确保产品的所有压头数据都被正确保存

---

## 🎯 修复步骤

### 步骤1: 打开文件

打开 `Curve/Views/Curves/CurveJudgeViewModel.cs`

### 步骤2: 找到OnSelectedFormulaNameChanged()方法

搜索 `OnSelectedFormulaNameChanged` 方法

### 步骤3: 找到第1步保存旧配方的部分

找到这段代码：
```csharp
// ✅ 第1步：保存旧配方的数据（在更新CurrentCurveRecipe之前）
if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
{
    _logger.Info($"[CRITICAL] 保存旧配方数据: {CurrentCurveRecipe.ProductName}/{SelectedPressHead}");
    
    var oldRecipe = CurrentCurveRecipe;
    var oldFormula = Selectedformula;
    
    SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);
    
    _logger.Info($"保存旧配方到磁盘: {oldFormula?.Name}");
    FormulaService.Save(oldFormula);
    RecipeManager.SaveRecipe(oldRecipe);
    _logger.Info($"旧配方保存完成");
}
```

### 步骤4: 替换为新代码

替换为：
```csharp
// ✅ 第1步：保存旧配方的数据（在更新CurrentCurveRecipe之前）
if (CurrentCurveRecipe != null)
{
    _logger.Info($"[CRITICAL] 保存旧配方所有压头数据: {CurrentCurveRecipe.ProductName}");
    
    var oldRecipe = CurrentCurveRecipe;
    var oldFormula = Selectedformula;
    
    // ✅ 保存所有压头的数据
    foreach (var pressHeadId in PressHeadList)
    {
        _logger.Info($"保存压头: {pressHeadId}");
        SavePressHeadRecipeToRecipe(oldRecipe, pressHeadId);
    }
    
    _logger.Info($"保存旧配方到磁盘: {oldFormula?.Name}");
    FormulaService.Save(oldFormula);
    RecipeManager.SaveRecipe(oldRecipe);
    _logger.Info($"旧配方保存完成");
}
```

### 步骤5: 编译检查

```bash
dotnet build
```

**预期**: ✅ 编译通过，无错误

---

## 🧪 验证方法

### 快速测试

1. **第1步**: 在产品A的L1压头绘制包络框数据
2. **第2步**: 点击保存按钮
3. **第3步**: 切换到产品B
4. **第4步**: 切回产品A
5. **验证**: 产品A的L1压头数据仍然存在 ✅

### 详细测试

1. 在产品A的L1压头绘制数据
2. 在产品A的L2压头绘制数据
3. 点击保存
4. 切换到产品B
5. 切回产品A
6. 验证L1和L2的数据都存在 ✅

### 日志验证

查看日志输出，应该看到：
```
[INFO] [CRITICAL] 保存旧配方所有压头数据: A
[INFO] 保存压头: L1
[INFO] 保存压头: L2
[INFO] 保存压头: R1
[INFO] 保存压头: R2
```

---

## 📊 修改影响

### 性能影响

- **轻微增加**: 需要遍历所有压头并保存
- **可接受**: 通常只有4个压头（L1, L2, R1, R2），性能影响不大

### 功能影响

- **正面**: 修复了数据丢失的bug
- **无负面影响**: 只是保存更多的数据

### 兼容性

- ✅ 向后兼容
- ✅ 不改变现有API
- ✅ 不改变数据格式

---

## ✅ 修复清单

- [ ] 打开 `CurveJudgeViewModel.cs`
- [ ] 找到 `OnSelectedFormulaNameChanged()` 方法
- [ ] 找到第1步保存旧配方的部分
- [ ] 替换为新代码（保存所有压头）
- [ ] 编译检查
- [ ] 快速测试（按照上面的测试步骤）
- [ ] 详细测试（多个压头）
- [ ] 验证日志输出

---

## 💡 总结

**修改内容**: 在切换产品时，保存所有压头的数据而不仅仅是当前压头

**修改位置**: `OnSelectedFormulaNameChanged()` 方法的第1步

**修改方式**: 将单个 `SavePressHeadRecipeToRecipe()` 调用改为循环调用

**结果**: 所有压头的数据都会被正确保存，切换产品后数据不会丢失

---

**修复难度**: ⭐ 简单  
**修复时间**: 5分钟  
**测试时间**: 5分钟  
**总耗时**: 10分钟

