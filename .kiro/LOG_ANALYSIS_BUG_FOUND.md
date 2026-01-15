# 日志分析 - 发现新的Bug

## 用户操作
1. 在配方BEV的L2压头编辑数据（1个包络线）
2. 切换到配方"1"
3. 系统自动选中L1压头
4. 用户手动切换到L2压头
5. **问题**：L2压头显示了BEV的数据！

## 日志分析

### 第1步：切换配方（BEV → 1）
```
13:13:12.599 [CRITICAL] 保存旧配方数据: BEV/L2
13:13:12.599 === SavePressHeadRecipeToRecipe START ===
13:13:12.599 保存到配方: BEV, 压头: L2
13:13:12.599 压头 'L2' 已存在，清空旧数据...
13:13:12.599 保存完成: 共保存 1 个有数据的包络线  ← BEV/L2有1个包络线
13:13:12.599 === SavePressHeadRecipeToRecipe END ===
13:13:12.599 保存旧配方到磁盘: BEV
13:13:12.599 旧配方保存完成
```

✅ BEV/L2的数据被正确保存了

### 第2步：加载新配方并重置压头
```
13:13:12.599 新配方已加载: 1
13:13:12.599 >>> OnSelectedPressHeadChanging: L2 -> L1
13:13:12.608 当前配方: 1, 旧压头: L2
13:13:12.608 === SavePressHeadRecipe START ===
13:13:12.608 产品: 1, 压头: L2
13:13:12.608 当前全局ViewModel中的数据:
13:13:12.608   包络线1: 3 个点位  ← ❌ 这里有问题！
13:13:12.608 保存完成: 共保存 1 个有数据的包络线
13:13:12.608 === SavePressHeadRecipe END ===
```

**问题发现**：
- 当重置压头从L2→L1时，触发 `OnSelectedPressHeadChanging(L2, L1)`
- 此时调用 `SavePressHeadRecipe(L2)`
- 全局ViewModel中仍有 **3个点位的数据**（这是BEV/L2的数据！）
- 这个数据被保存到了配方"1"的L2！

### 第3步：加载新配方的L1
```
13:13:12.608 >>> OnSelectedPressHeadChanged: L1
13:13:12.608 清空全局ViewModel中的旧数据...
13:13:12.608 开始清空所有包络线数据...
13:13:12.608   包络线1: 清空 3 个点位  ← 清空了BEV的数据
13:13:12.628 === ApplyPressHeadRecipe START ===
13:13:12.628 产品: 1, 压头: L1
13:13:12.628 加载完成: 共加载 12 个包络线
```

✅ 清空和加载都正确

### 第4步：用户手动切换到L2
```
13:13:21.339 >>> OnSelectedPressHeadChanging: L1 -> L2
13:13:21.339 当前配方: 1, 旧压头: L1
13:13:21.339 === SavePressHeadRecipe START ===
13:13:21.339 产品: 1, 压头: L1
13:13:21.339 保存完成: 共保存 0 个有数据的包络线  ← L1没有数据
13:13:21.342 === SavePressHeadRecipe END ===
13:13:21.342 >>> OnSelectedPressHeadChanged: L2
13:13:21.342 === ApplyPressHeadRecipe START ===
13:13:21.342 产品: 1, 压头: L2
13:13:21.342 加载完成: 共加载 12 个包络线
```

**问题**：
- 加载配方"1"的L2数据
- 但配方"1"的L2已经被BEV的数据覆盖了！
- 所以显示的是BEV的数据

## 根本原因

### 问题链条
```
1. 用户在BEV/L2编辑数据
   └─ 全局ViewModel: BEV/L2 (3个点位)

2. 切换到配方"1"
   └─ SavePressHeadRecipeToRecipe(BEV, L2)
   └─ 保存: BEV/L2 的数据到BEV ✅
   └─ 全局ViewModel: 仍有BEV/L2的数据（3个点位）

3. 加载配方"1"
   └─ CurrentCurveRecipe = 1
   └─ SelectedPressHead = L1 (重置)
   └─ 触发 OnSelectedPressHeadChanging(L2, L1)
   └─ 调用 SavePressHeadRecipe(L2)
   └─ 此时全局ViewModel: 仍有BEV/L2的数据！
   └─ 保存到: 配方"1"/L2 ❌ (错误！)
   └─ 结果: 配方"1"/L2 被 BEV/L2 的数据覆盖

4. 加载配方"1"/L1
   └─ ClearAllEnvelopeData() 清空全局ViewModel
   └─ ApplyPressHeadRecipe(L1) 加载配方"1"/L1

5. 用户切换到配方"1"/L2
   └─ 从磁盘加载: 配方"1"/L2
   └─ 但这个数据已经被BEV/L2覆盖了！
   └─ 显示: BEV的数据 ❌
```

## 问题所在

在 `OnSelectedFormulaNameChanged` 中：

```csharp
// ✅ 第1步：保存旧配方的数据
SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);

// ✅ 第2步：加载新配方
CurrentCurveRecipe = Selectedformula.CurveFormula;

// ✅ 第3步：重置压头选择
SelectedPressHead = PressHeadList[0];  // ← 这里触发 OnSelectedPressHeadChanging
```

**问题**：
- 当重置 `SelectedPressHead` 时，触发 `OnSelectedPressHeadChanging`
- 此时 `CurrentCurveRecipe` 已经指向新配方
- 但全局ViewModel中仍有**旧配方的数据**
- 所以 `SavePressHeadRecipe` 保存的是：**新配方 + 旧配方的数据** ❌

## 解决方案

### 方案1：在重置压头前清空全局ViewModel（推荐）

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ✅ 第1步：保存旧配方的数据
    if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
    {
        var oldRecipe = CurrentCurveRecipe;
        var oldFormula = Selectedformula;
        SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);
        FormulaService.Save(oldFormula);
        RecipeManager.SaveRecipe(oldRecipe);
    }
    
    // ✅ 第2步：加载新配方
    var result = FormulaService.Get(formulaName);
    // ... 加载新配方 ...
    
    // ✅ 第3步：更新 CurrentCurveRecipe
    CurrentCurveRecipe = Selectedformula.CurveFormula;
    
    // ✅ 第4步：清空全局ViewModel（在重置压头前）
    ClearAllEnvelopeData();  // ← 关键！
    
    // ✅ 第5步：重置压头选择（现在全局ViewModel已清空）
    if (PressHeadList.Count > 0)
    {
        SelectedPressHead = PressHeadList[0];  // ← 现在不会保存旧数据
    }
}
```

### 方案2：在重置压头前禁用自动保存

```csharp
private bool _isChangingFormula = false;

async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    _isChangingFormula = true;  // ← 标记正在切换配方
    
    try
    {
        // ... 保存旧配方 ...
        // ... 加载新配方 ...
        // ... 更新 CurrentCurveRecipe ...
        
        // 清空全局ViewModel
        ClearAllEnvelopeData();
        
        // 重置压头（此时不会触发保存）
        if (PressHeadList.Count > 0)
        {
            SelectedPressHead = PressHeadList[0];
        }
    }
    finally
    {
        _isChangingFormula = false;
    }
}

partial void OnSelectedPressHeadChanging(string? oldValue, string newValue)
{
    if (_isChangingFormula)
        return;  // ← 切换配方时不保存
    
    SavePressHeadRecipe(oldValue);
}
```

### 方案3：在重置压头前保存新配方到磁盘

```csharp
async partial void OnSelectedFormulaNameChanged(string? formulaName)
{
    // ... 保存旧配方 ...
    // ... 加载新配方 ...
    
    // 更新 CurrentCurveRecipe
    CurrentCurveRecipe = Selectedformula.CurveFormula;
    
    // 立即保存新配方到磁盘（防止被覆盖）
    FormulaService.Save(Selectedformula);
    RecipeManager.SaveRecipe(CurrentCurveRecipe);
    
    // 清空全局ViewModel
    ClearAllEnvelopeData();
    
    // 重置压头
    if (PressHeadList.Count > 0)
    {
        SelectedPressHead = PressHeadList[0];
    }
}
```

## 推荐方案

**方案1** 最简洁，只需要在重置压头前调用 `ClearAllEnvelopeData()`。

这样就能确保：
- ✅ 旧配方的数据被正确保存
- ✅ 全局ViewModel被清空
- ✅ 重置压头时不会保存旧数据到新配方
- ✅ 新配方的数据不会被覆盖

## 修复位置

在 `OnSelectedFormulaNameChanged` 中，在重置压头前添加 `ClearAllEnvelopeData()`：

```csharp
// ✅ 第3步：更新 CurrentCurveRecipe 为新配方
CurrentCurveRecipe = Selectedformula.CurveFormula;
SelectedcurveRecipe = Selectedformula.CurveFormula;

// ✅ 清空全局ViewModel（在重置压头前）
ClearAllEnvelopeData();

// ✅ 重置压头选择为第一个
if (PressHeadList.Count > 0)
{
    SelectedPressHead = PressHeadList[0];
}
```

## 验证

修复后的日志应该是：

```
13:13:12.599 [CRITICAL] 保存旧配方数据: BEV/L2
13:13:12.599 === SavePressHeadRecipeToRecipe START ===
13:13:12.599 保存完成: 共保存 1 个有数据的包络线
13:13:12.599 === SavePressHeadRecipeToRecipe END ===

13:13:12.599 新配方已加载: 1
13:13:12.599 清空所有包络线数据...  ← 关键！
13:13:12.599 开始清空所有包络线数据...
13:13:12.599   包络线1: 清空 3 个点位

13:13:12.599 >>> OnSelectedPressHeadChanging: L2 -> L1
13:13:12.608 === SavePressHeadRecipe START ===
13:13:12.608 当前全局ViewModel中的数据:
13:13:12.608 (没有数据 - 已被清空)  ← 正确！
13:13:12.608 保存完成: 共保存 0 个有数据的包络线
```

这样就不会出现数据被覆盖的问题了。
