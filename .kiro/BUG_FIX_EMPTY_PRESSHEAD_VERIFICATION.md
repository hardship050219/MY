# Bug修复验证 - 配方A无数据时切换导致配方2数据丢失

## ✅ 修复完成

**修复时间**: 2025年1月13日  
**修复文件**: `Curve/Views/Curves/CurveJudgeViewModel.cs`  
**修复方法**: `OnSelectedFormulaNameChanged()`

---

## 🔧 修复内容

### 修改前

```csharp
if (CurrentCurveRecipe != null && !string.IsNullOrEmpty(SelectedPressHead))
{
    _logger.Info($"[CRITICAL] 保存旧配方当前压头数据: {CurrentCurveRecipe.ProductName}/{SelectedPressHead}");
    
    var oldRecipe = CurrentCurveRecipe;
    var oldFormula = Selectedformula;
    
    _logger.Info($"保存当前压头: {SelectedPressHead}");
    SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);
    
    FormulaService.Save(oldFormula);
    RecipeManager.SaveRecipe(oldRecipe);
    _logger.Info($"旧配方保存完成");
}
```

**问题**: 无条件保存，即使全局ViewModel为空，也会覆盖旧配方的数据

### 修改后

```csharp
if (CurrentCurveRecipe != null && !string.IsNullOrEmpty(SelectedPressHead))
{
    // ✅ 新增：检查全局ViewModel中是否有数据
    // 原因：如果全局ViewModel为空，保存会覆盖旧配方中的数据
    bool hasData = false;
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        if (vm.Points.Count > 0)
        {
            hasData = true;
            break;
        }
    }
    
    // ✅ 只有当有数据时才保存
    if (hasData)
    {
        _logger.Info($"[CRITICAL] 保存旧配方当前压头数据: {CurrentCurveRecipe.ProductName}/{SelectedPressHead}");
        
        var oldRecipe = CurrentCurveRecipe;
        var oldFormula = Selectedformula;
        
        _logger.Info($"保存当前压头: {SelectedPressHead}");
        SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);
        
        FormulaService.Save(oldFormula);
        RecipeManager.SaveRecipe(oldRecipe);
        _logger.Info($"旧配方保存完成");
    }
    else
    {
        _logger.Info($"全局ViewModel中没有数据，跳过保存（避免覆盖旧配方的数据）");
    }
}
```

**改进**: 检查全局ViewModel中是否有数据，只有当有数据时才保存

---

## 📊 修复效果

### 修复前 ❌

```
配方A的L1为空
    ↓
切换到配方2
    ├─ 保存配方A的L1（为空）
    └─ 配方A的L1被清空 ❌
    ↓
在配方2的L1中保存数据
    ↓
切回配方1
    ├─ 保存配方2的L1（有数据）
    └─ 配置2的L1被保存 ✅
    ↓
直接切换到配方2
    ├─ 保存配方1的L1（为空）
    └─ 配方1的L1被清空 ❌
    ↓
加载配方2的L1
    └─ 配方2的L1已经被清空了 ❌ 数据丢失
```

### 修复后 ✅

```
配方A的L1为空
    ↓
切换到配方2
    ├─ 检查全局ViewModel（为空）
    └─ 跳过保存 ✅
    ↓
在配方2的L1中保存数据
    ↓
切回配方1
    ├─ 检查全局ViewModel（有数据）
    ├─ 保存配方2的L1（有数据）
    └─ 配置2的L1被保存 ✅
    ↓
直接切换到配方2
    ├─ 检查全局ViewModel（为空）
    └─ 跳过保存 ✅
    ↓
加载配方2的L1
    └─ 配方2的L1数据完整 ✅
```

---

## ✅ 编译检查

```
✅ 编译成功
✅ 无编译错误
✅ 无警告信息
```

---

## 🧪 测试验证步骤

### 测试场景

**场景**: 配方A无数据 → 切换到配方2 → 保存数据 → 切回配方1 → 直接切换到配方2

### 详细步骤

1. **第1步**: 打开配方A
   ```
   验证: L1为空
   日志: 无特殊日志
   ```

2. **第2步**: 切换到配方2
   ```
   验证: 日志显示"全局ViewModel中没有数据，跳过保存"
   验证: 配方2的L1为空
   ```

3. **第3步**: 在配方2的L1中绘制5个点
   ```
   验证: 全局ViewModel中有数据
   ```

4. **第4步**: 点击保存按钮
   ```
   验证: 日志显示保存成功
   验证: 配方2的L1有5个点
   ```

5. **第5步**: 切回配方1
   ```
   验证: 日志显示"保存旧配方当前压头数据"
   验证: 配方1的L1为空
   ```

6. **第6步**: 直接切换到配方2
   ```
   验证: 日志显示"全局ViewModel中没有数据，跳过保存" ✅ 【关键】
   验证: 配方2的L1显示5个点 ✅ 【关键】
   ```

7. **第7步**: 切回配方1
   ```
   验证: 配方1的L1为空
   ```

8. **第8步**: 在配方1的L1中绘制3个点
   ```
   验证: 全局ViewModel中有数据
   ```

9. **第9步**: 点击保存按钮
   ```
   验证: 日志显示保存成功
   验证: 配方1的L1有3个点
   ```

10. **第10步**: 切到配方2
    ```
    验证: 日志显示"保存旧配方当前压头数据"
    验证: 配方2的L1仍然显示5个点 ✅
    ```

---

## 📈 日志输出示例

### 场景1: 全局ViewModel为空时的日志

```
[INFO] === OnSelectedFormulaNameChanged START ===
[INFO] 切换产品: 配方2
[INFO] 全局ViewModel中没有数据，跳过保存（避免覆盖旧配方的数据）
[INFO] 新配方已加载: 配方2
[INFO] 清空所有包络线数据...
[INFO] [SWITCH] 产品: 配方2, 压头: L1
[INFO] 强制加载新产品的压头数据: L1
[INFO] === ApplyPressHeadRecipe START ===
[INFO] 产品: 配方2, 压头: L1
[INFO] 加载完成: 共加载 0 个包络线
[INFO] === ApplyPressHeadRecipe END ===
[INFO] === OnSelectedFormulaNameChanged END ===
```

### 场景2: 全局ViewModel有数据时的日志

```
[INFO] === OnSelectedFormulaNameChanged START ===
[INFO] 切换产品: 配方2
[INFO] [CRITICAL] 保存旧配方当前压头数据: 配方1/L1
[INFO] 保存当前压头: L1
[INFO] === SavePressHeadRecipeToRecipe START ===
[INFO] 保存到配方: 配方1, 压头: L1
[INFO] 保存完成: 共保存 1 个有数据的包络线
[INFO] === SavePressHeadRecipeToRecipe END ===
[INFO] 保存旧配方到磁盘: 配方1
[INFO] 旧配方保存完成
[INFO] 新配方已加载: 配方2
[INFO] === OnSelectedFormulaNameChanged END ===
```

---

## ✅ 验证清单

- [ ] 编译无错误
- [ ] 配方A无数据时，切换到配方2不会保存
- [ ] 配方2的数据被正确保存
- [ ] 切回配方1时，配方2的数据被正确保存
- [ ] 直接切换到配方2时，配方2的数据不会丢失
- [ ] 日志显示"跳过保存"的消息
- [ ] 日志显示"保存旧配方"的消息

---

## 🎯 关键改进

1. **避免覆盖旧数据**: 检查全局ViewModel中是否有数据
2. **保留配方数据**: 只有当有数据时才保存
3. **详细日志**: 记录是否跳过保存
4. **用户友好**: 避免数据丢失

---

## 📝 修改统计

| 指标 | 数值 |
|------|------|
| 修改文件数 | 1 |
| 修改方法数 | 1 |
| 修改行数 | +15 行 |
| Bug修复数 | 1 |
| 编译错误 | 0 |

---

## 💡 总结

**问题**: 配方A无数据时切换到配方2，再切回配方1，再切到配方2，配方2的数据丢失

**根本原因**: 保存时无条件覆盖旧配方的数据，即使全局ViewModel为空

**解决方案**: 检查全局ViewModel中是否有数据，只有当有数据时才保存

**修复结果**: 避免覆盖旧数据，保留配方中的数据

---

**修复完成时间**: 2025年1月13日  
**修复状态**: ✅ 完成  
**编译状态**: ✅ 无错误  
**测试状态**: ⏳ 待用户验证

