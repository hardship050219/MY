# 最终修复 - 数据丢失Bug

## 问题
切换配方后，新配方的压头数据被旧配方的数据覆盖了。

## 根本原因

### 问题链条
```
1. 用户在BEV/L2编辑数据
   └─ 全局ViewModel: BEV/L2 (3个点位)

2. 切换到配方"1"
   └─ SavePressHeadRecipeToRecipe(BEV, L2)
   └─ 保存: BEV/L2 的数据到BEV ✅
   └─ 全局ViewModel: 仍有BEV/L2的数据

3. 设置 CurrentCurveRecipe = 配方"1"
   └─ 触发 ApplyRecipeToViewModel()
   └─ ApplyRecipeToViewModel 设置 SelectedPressHead = L1
   └─ 触发 OnSelectedPressHeadChanging(L2, L1)
   └─ 调用 SavePressHeadRecipe(L2)
   └─ 全局ViewModel: 仍有BEV/L2的数据！
   └─ 保存到: 配方"1"/L2 ❌ (错误！)
   └─ 结果: 配方"1"/L2 被 BEV/L2 的数据覆盖

4. 用户手动切换到配方"1"/L2
   └─ 从磁盘加载: 配置"1"/L2
   └─ 但这个数据已经被BEV/L2覆盖了！
   └─ 显示: BEV的数据 ❌
```

### 关键发现

`CurrentCurveRecipe` 属性有一个 setter：

```csharp
public CurveRecipe CurrentCurveRecipe
{
    get => _currentCurveRecipe;
    set
    {
        _currentCurveRecipe = value;
        ApplyRecipeToViewModel(_currentCurveRecipe);  // ← 自动调用
    }
}

private void ApplyRecipeToViewModel(CurveRecipe recipe)
{
    // ...
    SelectedPressHead = PressHeadList[0];  // ← 这会触发 OnSelectedPressHeadChanging
}
```

当设置 `CurrentCurveRecipe` 时，它会自动调用 `ApplyRecipeToViewModel`，这会改变 `SelectedPressHead`，从而触发 `OnSelectedPressHeadChanging`。

**此时全局ViewModel中仍有旧配方的数据**，所以旧数据被保存到了新配方！

## 修复方案

**关键**：在设置 `CurrentCurveRecipe` 之前，先清空全局ViewModel。

### 修复前
```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ... 保存旧配方 ...
    
    // ❌ 问题：直接设置 CurrentCurveRecipe
    CurrentCurveRecipe = Selectedformula.CurveFormula;
    // ← 这会触发 ApplyRecipeToViewModel
    // ← 这会设置 SelectedPressHead = L1
    // ← 这会触发 OnSelectedPressHeadChanging
    // ← 此时全局ViewModel中仍有旧数据！
    
    // 然后才清空全局ViewModel
    ClearAllEnvelopeData();
}
```

### 修复后
```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ... 保存旧配方 ...
    
    // ✅ 先清空全局ViewModel
    ClearAllEnvelopeData();
    
    // ✅ 然后设置 CurrentCurveRecipe
    CurrentCurveRecipe = Selectedformula.CurveFormula;
    // ← 这会触发 ApplyRecipeToViewModel
    // ← 这会设置 SelectedPressHead = L1
    // ← 这会触发 OnSelectedPressHeadChanging
    // ← 但此时全局ViewModel已经被清空了！
    // ← 所以不会保存旧数据
}
```

## 修复的关键点

### 1. 保存旧配方的数据
```csharp
if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
{
    var oldRecipe = CurrentCurveRecipe;
    var oldFormula = Selectedformula;
    SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);
    FormulaService.Save(oldFormula);
    RecipeManager.SaveRecipe(oldRecipe);
}
```

### 2. 清空全局ViewModel（在更新CurrentCurveRecipe前）
```csharp
_logger.Info($"清空所有包络线数据...");
ClearAllEnvelopeData();  // ← 关键！在这里清空
```

### 3. 更新CurrentCurveRecipe（现在安全了）
```csharp
CurrentCurveRecipe = Selectedformula.CurveFormula;
// ← 这会触发 ApplyRecipeToViewModel
// ← 这会改变 SelectedPressHead
// ← 但全局ViewModel已经被清空了
```

## 修复后的日志

```
13:13:12.599 [CRITICAL] 保存旧配方数据: BEV/L2
13:13:12.599 === SavePressHeadRecipeToRecipe START ===
13:13:12.599 保存完成: 共保存 1 个有数据的包络线
13:13:12.599 === SavePressHeadRecipeToRecipe END ===
13:13:12.599 保存旧配方到磁盘: BEV
13:13:12.599 旧配方保存完成

13:13:12.599 新配方已加载: 1
13:13:12.599 清空所有包络线数据...  ← 关键！
13:13:12.599 开始清空所有包络线数据...
13:13:12.599   包络线1: 清空 3 个点位

13:13:12.599 >>> OnSelectedPressHeadChanging: L2 -> L1
13:13:12.608 === SavePressHeadRecipe START ===
13:13:12.608 产品: 1, 压头: L2
13:13:12.608 当前全局ViewModel中的数据:
13:13:12.608 (没有数据 - 已被清空)  ← 正确！
13:13:12.608 保存完成: 共保存 0 个有数据的包络线
13:13:12.608 === SavePressHeadRecipe END ===

13:13:12.608 >>> OnSelectedPressHeadChanged: L1
13:13:12.628 === ApplyPressHeadRecipe START ===
13:13:12.628 产品: 1, 压头: L1
13:13:12.628 加载完成: 共加载 12 个包络线
13:13:12.628 === ApplyPressHeadRecipe END ===
```

## 文件修改

- `Curve/Views/Curves/CurveJudgeViewModel.cs`
  - `OnSelectedFormulaNameChanged`: 移动 `ClearAllEnvelopeData()` 到 `CurrentCurveRecipe` 赋值前

## 状态
✅ **FIXED** - 数据丢失Bug已彻底修复

## 验证方法

### 测试场景
1. 在配方A的L2压头编辑数据（添加包络线）
2. 切换到配方B
3. 系统自动选中L1压头
4. 手动切换到L2压头
5. **验证**：L2压头应该显示配方B的数据（空的），而不是配方A的数据

### 日志检查
查找以下日志序列：
```
[CRITICAL] 保存旧配方数据: A/L2
清空所有包络线数据...
开始清空所有包络线数据...
  包络线1: 清空 X 个点位
>>> OnSelectedPressHeadChanging: L2 -> L1
当前全局ViewModel中的数据:
(没有数据 - 已被清空)
```

如果看到这个序列，说明修复成功了。
