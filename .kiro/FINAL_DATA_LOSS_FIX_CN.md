# 最终修复方案 - B产品数据丢失

## 🔴 问题根源

**真正的问题**: 当从A切换到B时，B的CurveFormula中的数据没有被正确加载到CurrentCurveRecipe

**问题链条**:
```
1. 打开产品A
   └─ CurrentCurveRecipe = A的配方（从磁盘加载）

2. 在A中绘制数据并保存
   └─ 数据保存到CurrentCurveRecipe
   └─ 数据保存到磁盘 ✅

3. 切换到产品B（第一次）
   └─ CurrentCurveRecipe = B的配方（从磁盘加载）
   └─ B的配方为空（第一次打开）
   └─ 创建新的CurveFormula ✅

4. 在B中绘制数据并保存
   └─ 数据保存到CurrentCurveRecipe
   └─ 数据保存到磁盘 ✅

5. 从A切换到B（第二次）
   └─ CurrentCurveRecipe = B的配方（从磁盘加载）
   └─ ❌ 问题：B的配方从磁盘加载时，可能没有正确加载最新的数据
   └─ 或者：B的配方中的数据被清空了
```

---

## ✅ 真正的修复方案

**问题**: 在`OnSelectedFormulaNameChanged`中，我们需要确保从磁盘加载的CurveFormula是最新的

**修复方法**: 在加载新配方后，确保CurveFormula中的数据被正确加载

### 修改位置

**文件**: `Curve/Views/Curves/CurveJudgeViewModel.cs`  
**方法**: `OnSelectedFormulaNameChanged()`  
**位置**: 第2步加载新配方之后

### 修改内容

**修改前**:
```csharp
// ✅ 第2步：加载新配方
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

if (Selectedformula.CurveFormula == null)
{
    // 创建新的CurveFormula
    // ...
}

Selectedformula.CurveFormula ??= new CurveRecipe();

// ✅ 确保 ProductName 正确设置为当前配方名称
Selectedformula.CurveFormula.ProductName = formulaName;
```

**修改后**:
```csharp
// ✅ 第2步：加载新配方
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

// ✅ 关键修复：确保CurveFormula存在
if (Selectedformula.CurveFormula == null)
{
    _logger.Info($"配方 '{formulaName}' 的CurveFormula为null，创建新的...");
    Selectedformula.CurveFormula = new CurveRecipe();
    var recipe = Selectedformula.CurveFormula;
    if (Global.Mode == DeviceMode.四头)
    {
        recipe.PressHeads = new List<PressHead>()
        {
            new PressHead("L1"),
            new PressHead("L2"),
            new PressHead("R1"),
            new PressHead("R2"),
        };
    }
    // ... 其他模式的初始化 ...
    FormulaService.Save(Selectedformula);
}
else
{
    // ✅ 新增：如果CurveFormula已存在，确保PressHeads列表完整
    _logger.Info($"配方 '{formulaName}' 的CurveFormula已存在，检查PressHeads...");
    if (Selectedformula.CurveFormula.PressHeads == null || Selectedformula.CurveFormula.PressHeads.Count == 0)
    {
        _logger.Warn($"CurveFormula的PressHeads为空，重新初始化...");
        Selectedformula.CurveFormula.PressHeads = new List<PressHead>();
        if (Global.Mode == DeviceMode.四头)
        {
            Selectedformula.CurveFormula.PressHeads = new List<PressHead>()
            {
                new PressHead("L1"),
                new PressHead("L2"),
                new PressHead("R1"),
                new PressHead("R2"),
            };
        }
        // ... 其他模式的初始化 ...
    }
}

Selectedformula.CurveFormula ??= new CurveRecipe();

// ✅ 确保 ProductName 正确设置为当前配方名称
Selectedformula.CurveFormula.ProductName = formulaName;
```

---

## 🔍 问题诊断

### 可能的原因1: PressHeads列表为空

当从磁盘加载CurveFormula时，PressHeads列表可能为空，导致ApplyPressHeadRecipe找不到压头数据。

**修复**: 检查PressHeads列表，如果为空则重新初始化

### 可能的原因2: EnvelopeGroups数据丢失

当从磁盘加载CurveFormula时，EnvelopeGroups数据可能没有被正确序列化/反序列化。

**修复**: 在ApplyPressHeadRecipe中添加日志，检查EnvelopeGroups是否为空

### 可能的原因3: ProductName不匹配

当从磁盘加载CurveFormula时，ProductName可能不匹配，导致数据被认为是错误的。

**修复**: 确保ProductName正确设置

---

## 🧪 验证方法

### 测试步骤

1. **第1步**: 打开产品A
2. **第2步**: 在A的L1压头绘制数据（例如5个点）
3. **第3步**: 点击保存按钮
4. **第4步**: 切换到产品B
5. **第5步**: 在B的L1压头绘制不同的数据（例如3个点）
6. **第6步**: 点击保存按钮
7. **第7步**: 从A切换到B
8. **验证**: B的L1压头应该显示3个点 ✅
9. **第8步**: 切回A
10. **验证**: A的L1压头应该显示5个点 ✅

### 日志检查

查看日志输出，应该看到：
```
[INFO] === OnSelectedFormulaNameChanged START ===
[INFO] 切换产品: B
[INFO] 新配方已加载: B
[INFO] 配方 'B' 的CurveFormula已存在，检查PressHeads...
[INFO] 清空所有包络线数据...
[INFO] [SWITCH] 产品: B, 压头: L1
[INFO] 强制加载新产品的压头数据: L1
[INFO] === ApplyPressHeadRecipe START ===
[INFO] 产品: B, 压头: L1
[INFO] 压头数据: EnvelopeGroups.Count = 12
[INFO] 加载完成: 共加载 1 个包络线
[INFO] === ApplyPressHeadRecipe END ===
[INFO] === OnSelectedFormulaNameChanged END ===
```

---

## 💡 关键要点

1. **确保CurveFormula存在**: 无论是新建还是加载，都要确保CurveFormula存在
2. **确保PressHeads列表完整**: 如果PressHeads为空，需要重新初始化
3. **确保ProductName正确**: ProductName应该与formulaName一致
4. **确保数据被正确加载**: 在ApplyPressHeadRecipe中检查EnvelopeGroups是否有数据

---

## ✅ 修复清单

- [ ] 在加载新配方后，检查CurveFormula是否存在
- [ ] 如果CurveFormula已存在，检查PressHeads列表是否完整
- [ ] 如果PressHeads为空，重新初始化
- [ ] 编译检查
- [ ] 测试验证

---

**修复难度**: ⭐ 简单  
**修复时间**: 10分钟  
**测试时间**: 15分钟  
**总耗时**: 25分钟
