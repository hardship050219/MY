# SaveConfigAs 名称同步修复

## 问题
在 `SaveConfigAs` 中另存为新配方时，新配方类里的Name属性没有被更新，导致新配方的内部名称与原配方相同，造成名称冲突。

## 根本原因
`SaveConfigAs` 方法没有调用 `SyncFormulaNames` 来同步配方内部的Name属性。

### 问题场景
```
1. 用户打开配方 "BEV"
   └─ Formula.Name = "BEV"
   └─ Formula.PrintFormula.Name = "BEV"
   └─ Formula.RePrintFormula.Name = "BEV"

2. 用户点击"另存为"，输入新名称 "BEV_Copy"
   └─ 保存到文件: BEV_Copy.json
   └─ 但 Formula.Name 仍然是 "BEV" ❌
   └─ Formula.PrintFormula.Name 仍然是 "BEV" ❌
   └─ Formula.RePrintFormula.Name 仍然是 "BEV" ❌

3. 结果：新配方的内部名称与原配方相同，造成冲突
```

## 解决方案

在 `SaveConfigAs` 中，保存前调用 `SyncFormulaNames` 同步所有Name属性：

```csharp
[RelayCommand]
public async Task SaveConfigAs()
{
    // ... 获取新名称 ...
    var newName = vm.Name;
    
    // ✅ 同步配方内部的Name属性
    SyncFormulaNames(Formula, newName);
    
    // 保存配方
    var result = _formulaService.SaveAs(Formula, fullPath);
}
```

## 修复内容

### 修改前
```csharp
var fullPath = $"{_formulaService.BasePath}/{vm.Name}.json";
Formula.ID = PlcNo;
var result = _formulaService.SaveAs(Formula,fullPath);  // ❌ 没有同步Name
```

### 修改后
```csharp
var fullPath = $"{_formulaService.BasePath}/{vm.Name}.json";
Formula.ID = PlcNo;

// ✅ 同步配方内部的Name属性（防止名称冲突）
SyncFormulaNames(Formula, vm.Name);

var result = _formulaService.SaveAs(Formula,fullPath);  // ✅ 现在Name已同步
```

## SyncFormulaNames 方法

```csharp
private void SyncFormulaNames(Formula formula, string newName)
{
    formula.SyncNames(newName);
}
```

这个方法会同步以下属性：
- `Formula.Name` = newName
- `Formula.PrintFormula.Name` = newName
- `Formula.RePrintFormula.Name` = newName

## 修复后的流程

```
1. 用户打开配方 "BEV"
   └─ Formula.Name = "BEV"

2. 用户点击"另存为"，输入新名称 "BEV_Copy"
   └─ SyncFormulaNames(Formula, "BEV_Copy")
   └─ Formula.Name = "BEV_Copy" ✅
   └─ Formula.PrintFormula.Name = "BEV_Copy" ✅
   └─ Formula.RePrintFormula.Name = "BEV_Copy" ✅
   
3. 保存到文件: BEV_Copy.json
   └─ 内部名称与文件名一致 ✅

4. 新配方与原配方完全独立，没有名称冲突 ✅
```

## 文件修改

- `Curve/Views/Printer/PrintConfigViewModel.cs`
  - `SaveConfigAs` 方法：添加 `SyncFormulaNames` 调用

## 状态
✅ **FIXED** - SaveConfigAs 名称同步已修复

## 验证方法

### 测试步骤
1. 打开配方 "BEV"
2. 点击"另存为"
3. 输入新名称 "BEV_Copy"
4. 点击"保存"
5. 打开 `Assets/Formulas/BEV_Copy.json` 文件
6. 验证文件内的 `name` 字段是否为 "BEV_Copy"（而不是 "BEV"）

### 预期结果
```json
{
  "name": "BEV_Copy",
  "printFormula": {
    "name": "BEV_Copy",
    ...
  },
  "rePrintFormula": {
    "name": "BEV_Copy",
    ...
  }
}
```

## 相关方法

### SaveConfig 中的同步
`SaveConfig` 方法中已经有类似的逻辑：
```csharp
if (string.IsNullOrEmpty(Formula.PrintFormula.Name))
{
    Formula.PrintFormula.Name = SelectedFormulaName;
}
```

### RenameFormula 中的同步
`RenameFormula` 方法中也使用了 `SyncFormulaNames`：
```csharp
SyncFormulaNames(Formula, newName);
var saveResult = _formulaService.Save(Formula, newName);
```

现在 `SaveConfigAs` 也遵循相同的模式，确保一致性。
