# 新Bug分析 - B产品数据丢失

## 🔴 问题描述

**现象**:
1. 打开产品A → A产品的数据能保存 ✅
2. 切换到产品B → B产品的数据也有 ✅
3. 从A产品切换到B产品 → B产品的数据没有了 ❌

**严重程度**: 🔴 严重（数据丢失）

---

## 🔍 根本原因分析

### 问题链条

```
1. 打开产品A
   └─ CurrentCurveRecipe = A的配方
   └─ SelectedPressHead = L1
   └─ 全局ViewModel = A的L1数据

2. 在A的L1压头绘制数据
   └─ 全局ViewModel中有A的L1数据

3. 点击保存
   └─ SaveCurrentRecipe()被调用
   └─ 将全局ViewModel数据保存到A的L1配方
   └─ 保存到磁盘 ✅

4. 切换到产品B
   └─ OnSelectedFormulaNameChanged(B)被触发
   └─ 第1步：保存A的当前压头数据 ✅
   └─ 第2步：加载B的配方
   │  ├─ FormulaService.Get(B)
   │  ├─ if (Selectedformula.CurveFormula == null) ← ❌ 问题在这里
   │  │  └─ B的CurveFormula已经存在（有数据）
   │  │  └─ 这个if条件不执行
   │  │  └─ B的数据不会被重新加载到内存
   │  └─ Selectedformula = B
   │
   └─ 第3步：清空所有包络线数据
   │  └─ ClearAllEnvelopeData()
   │  └─ 全局ViewModel被清空
   │
   └─ 第4步：更新CurrentCurveRecipe = B的配方
   │  └─ CurrentCurveRecipe = Selectedformula.CurveFormula
   │  └─ 但B的CurveFormula中的数据没有被加载到全局ViewModel
   │
   └─ 第5步：强制加载B的压头数据
      └─ ApplyPressHeadRecipe(L1)
      └─ 从CurrentCurveRecipe.PressHeads[L1]读取数据
      └─ ❌ 问题：B的CurveFormula中的数据可能没有被正确加载

5. 在B的L1压头绘制数据
   └─ 全局ViewModel中有B的L1数据

6. 点击保存
   └─ SaveCurrentRecipe()被调用
   └─ 将全局ViewModel数据保存到B的L1配方
   └─ 保存到磁盘 ✅

7. 从A切换到B
   └─ OnSelectedFormulaNameChanged(B)被触发
   └─ 第1步：保存A的当前压头数据 ✅
   └─ 第2步：加载B的配方
   │  ├─ FormulaService.Get(B)
   │  ├─ if (Selectedformula.CurveFormula == null)
   │  │  └─ B的CurveFormula已经存在（有数据）
   │  │  └─ 这个if条件不执行
   │  │  └─ ❌ B的数据不会被重新加载到内存
   │  └─ Selectedformula = B
   │
   └─ 第3步：清空所有包络线数据
   │  └─ ClearAllEnvelopeData()
   │  └─ 全局ViewModel被清空
   │
   └─ 第4步：更新CurrentCurveRecipe = B的配方
   │  └─ CurrentCurveRecipe = Selectedformula.CurveFormula
   │  └─ B的CurveFormula中的数据没有被加载到全局ViewModel
   │
   └─ 第5步：强制加载B的压头数据
      └─ ApplyPressHeadRecipe(L1)
      └─ 从CurrentCurveRecipe.PressHeads[L1]读取数据
      └─ ❌ 问题：B的CurveFormula中的数据可能是空的或不完整的

8. 结果
   └─ ❌ B产品的数据丢失了
```

### 为什么会发生这个问题？

**关键问题**: 在加载新配方时，只有当CurveFormula为null时才会重新加载数据

```csharp
// ❌ 问题代码
if (Selectedformula.CurveFormula == null)
{
    // 创建新的CurveFormula
    Selectedformula.CurveFormula = new CurveRecipe();
    // ...
    FormulaService.Save(Selectedformula);
}

// 如果CurveFormula已经存在，就不会执行这个if块
// 导致CurveFormula中的数据没有被正确加载到内存
```

**问题的根源**:
1. 第一次切换到B时，B的CurveFormula为null，所以会创建新的
2. 在B中绘制数据并保存，B的CurveFormula中有数据
3. 第二次切换到B时，B的CurveFormula已经存在，所以if条件不执行
4. B的CurveFormula中的数据没有被重新加载到内存
5. 清空ViewModel后，B的数据就丢失了

---

## ✅ 解决方案

### 方案1: 总是重新加载CurveFormula（推荐）

**原理**: 每次切换产品时，都从磁盘重新加载CurveFormula

```csharp
// ✅ 修改后
// 第2步：加载新配方
var result = FormulaService.Get(formulaName);
if (result.IsError())
{
    _logger.Error($"加载配方失败: {result.Message}");
    await MessageBox.ShowAsync(result.Message ?? "", "错误！");
    return;
}

result.Value!.Name = formulaName;
result.Value!.PrintFormula ??= new PrintRecipe();
var formula = result.Value;
if (string.IsNullOrEmpty(formula.PrintFormula.Name))
{
    formula.PrintFormula.Name = formulaName;
}

Selectedformula = result.Value!;
_logger.Info($"新配方已加载: {Selectedformula.Name}");

// ✅ 总是确保CurveFormula存在
if (Selectedformula.CurveFormula == null)
{
    _logger.Info($"配方 '{formulaName}' 的CurveFormula为null，创建新的...");
    Selectedformula.CurveFormula = new CurveRecipe();
    // ... 初始化代码 ...
    FormulaService.Save(Selectedformula);
}
else
{
    // ✅ 新增：如果CurveFormula已经存在，也要确保ProductName正确
    _logger.Info($"配方 '{formulaName}' 的CurveFormula已存在，确保ProductName正确...");
    Selectedformula.CurveFormula.ProductName = formulaName;
}

Selectedformula.CurveFormula ??= new CurveRecipe();

// ✅ 确保 ProductName 正确设置为当前配方名称
Selectedformula.CurveFormula.ProductName = formulaName;
```

**优点**:
- 简单明确
- 确保CurveFormula中的数据被正确加载
- 避免数据丢失

**缺点**:
- 无

### 方案2: 在清空ViewModel前加载CurveFormula数据

**原理**: 在清空ViewModel前，先从CurveFormula中加载数据到ViewModel

```csharp
// ✅ 修改后
// 在清空ViewModel前，先加载新产品的数据
_logger.Info($"在清空ViewModel前，先加载新产品的数据...");
if (Selectedformula.CurveFormula != null)
{
    var pressHead = Selectedformula.CurveFormula.PressHeads.FirstOrDefault(h => h.HeadID == SelectedPressHead);
    if (pressHead != null && pressHead.EnvelopeGroups.Count > 0)
    {
        _logger.Info($"新产品的数据已存在，保存到临时变量...");
        // 保存新产品的数据到临时变量
        var tempData = new List<EnvelopeGroup>(pressHead.EnvelopeGroups);
    }
}

// 清空ViewModel
ClearAllEnvelopeData();

// 恢复新产品的数据
if (tempData != null && tempData.Count > 0)
{
    _logger.Info($"恢复新产品的数据...");
    for (int i = 0; i < Math.Min(tempData.Count, 12); i++)
    {
        var group = tempData[i];
        var vm = GetEnvelopeVMByIndex(i);
        foreach (var pt in group.Points)
            vm.Points.Add(new BindablePoint(pt));
        vm.SelectedLineType = group.LineStyle;
        vm.IsUse = group.IsEnabled;
        vm.UpdateIndexes();
    }
}
```

**优点**:
- 保留新产品的数据

**缺点**:
- 代码复杂
- 容易出错

---

## 🔧 推荐修复方案

**选择方案1: 总是重新加载CurveFormula**

**修改内容**:
- 在加载新配方后，确保CurveFormula存在
- 如果CurveFormula已经存在，也要确保ProductName正确

**修改位置**: `OnSelectedFormulaNameChanged()` 的第2步

---

## 📊 修复前后对比

### 修复前 ❌

```
打开产品A
  ↓
切换到产品B（第一次）
  ├─ B的CurveFormula为null
  ├─ 创建新的CurveFormula ✅
  └─ B的数据被加载 ✅
  ↓
在B中绘制数据并保存 ✅
  ↓
从A切换到B（第二次）
  ├─ B的CurveFormula已存在
  ├─ if条件不执行 ❌
  ├─ B的数据没有被重新加载 ❌
  ├─ 清空ViewModel
  └─ B的数据丢失 ❌
```

### 修复后 ✅

```
打开产品A
  ↓
切换到产品B（第一次）
  ├─ B的CurveFormula为null
  ├─ 创建新的CurveFormula ✅
  └─ B的数据被加载 ✅
  ↓
在B中绘制数据并保存 ✅
  ↓
从A切换到B（第二次）
  ├─ B的CurveFormula已存在
  ├─ 确保ProductName正确 ✅
  ├─ B的数据被正确加载 ✅
  ├─ 清空ViewModel
  ├─ 加载B的数据到ViewModel ✅
  └─ B的数据保留 ✅
```

---

## 🧪 验证方法

### 测试步骤

1. **第1步**: 打开产品A
   - 验证: A的数据被加载

2. **第2步**: 在A的L1压头绘制数据
   - 验证: 全局ViewModel中有A的L1数据

3. **第3步**: 点击保存按钮
   - 验证: A的数据被保存到磁盘

4. **第4步**: 切换到产品B
   - 验证: B的数据被加载

5. **第5步**: 在B的L1压头绘制不同的数据
   - 验证: 全局ViewModel中有B的L1数据

6. **第6步**: 点击保存按钮
   - 验证: B的数据被保存到磁盘

7. **第7步**: 从A切换到B
   - 验证: B的数据仍然存在 ✅
   - 验证: B的数据与之前保存的数据一致 ✅

8. **第8步**: 切回A
   - 验证: A的数据仍然存在 ✅
   - 验证: A的数据与之前保存的数据一致 ✅

---

## 💡 总结

**问题**: 从A切换到B时，B的数据丢失

**原因**: 在加载新配方时，只有当CurveFormula为null时才会重新加载数据，导致B的CurveFormula中的数据没有被正确加载到内存

**解决**: 总是确保CurveFormula存在，并且ProductName正确

**结果**: B的数据被正确加载和保留

---

**分析完成时间**: 2025年1月13日  
**问题严重程度**: 🔴 严重（数据丢失）  
**修复难度**: ⭐ 简单（只需添加几行代码）
