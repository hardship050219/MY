# 包络框逻辑 - 快速参考指南

## 三点规则

### 规则1: 切换压头 ✅
```
L1 → L2 (同一产品)
  ↓
保存L1数据 → 清空ViewModel → 加载L2数据 → 重新绘制
  ↓
✅ 显示L2的包络线
```

### 规则2: 切换产品 ✅
```
产品A → 产品B
  ↓
保存产品A所有压头 → 清空ViewModel → 加载产品B → 重新绘制
  ↓
✅ 显示产品B的包络线
```

### 规则3: 切换产品但压头未变 ✅
```
产品A(L1) → 产品B(L1)
  ↓
保存产品A所有压头 → 清空ViewModel → 加载产品B → 强制加载L1 → 重新绘制
  ↓
✅ 显示产品B的L1包络线（不是产品A的L1）
```

---

## 关键方法

### OnSelectedFormulaNameChanged(formulaName)
**触发**: 用户切换产品  
**作用**: 保存旧产品数据，加载新产品数据

**流程**:
1. 保存旧产品的所有压头数据
2. 加载新产品的配方
3. 清空全局ViewModel
4. 更新CurrentCurveRecipe
5. 清空导入的曲线
6. 刷新图表
7. **✅ 强制加载新产品的压头数据** (新增)

### OnSelectedPressHeadChanged(value)
**触发**: 用户切换压头  
**作用**: 加载新压头的数据

**流程**:
1. 清空全局ViewModel
2. 加载新压头的数据
3. 加载图形配置

### OnSelectedPressHeadChanging(oldValue, newValue)
**触发**: 用户即将切换压头  
**作用**: 保存旧压头的数据

**流程**:
1. 保存旧压头的数据

---

## 数据流向

### 切换压头时
```
旧压头数据 (ViewModel)
    ↓
SavePressHeadRecipe(oldValue)
    ↓
保存到 CurrentCurveRecipe
    ↓
清空ViewModel
    ↓
ApplyPressHeadRecipe(newValue)
    ↓
加载到 ViewModel
    ↓
RefreshAllEnvelopePlots()
    ↓
界面显示新压头
```

### 切换产品时
```
旧产品所有压头数据 (ViewModel)
    ↓
foreach (pressHeadId in PressHeadList)
    └─ SavePressHeadRecipeToRecipe(oldRecipe, pressHeadId)
    ↓
保存到 oldRecipe
    ↓
加载新产品配方
    ↓
清空ViewModel
    ↓
更新 CurrentCurveRecipe = 新产品
    ↓
✅ ApplyPressHeadRecipe(SelectedPressHead)
    ↓
加载到 ViewModel
    ↓
RefreshAllEnvelopePlots()
    ↓
界面显示新产品的压头
```

---

## 常见问题

### Q1: 为什么要保存所有压头？
**A**: 防止其他压头的数据被覆盖。当用户切换产品时，需要保存旧产品的所有压头数据，而不仅仅是当前压头。

### Q2: 为什么要强制加载新产品的压头数据？
**A**: 当新产品的默认压头与旧产品相同时（如都是L1），`OnSelectedPressHeadChanged` 不会被触发，导致新产品的数据不会被加载。强制加载确保新产品的数据被正确加载。

### Q3: 为什么要调用 RefreshAllEnvelopePlots()？
**A**: 确保界面显示的是新产品的包络线，而不是旧产品的包络线。

### Q4: 性能会受到影响吗？
**A**: 轻微增加。在切换产品时，多调用一次 `ApplyPressHeadRecipe()` 和 `RefreshAllEnvelopePlots()`，但性能开销很小。

---

## 测试清单

- [ ] 测试1: 切换压头（同一产品内）
- [ ] 测试2: 切换产品（压头名称相同）
- [ ] 测试3: 切换产品（压头被重置）
- [ ] 测试4: 多次切换产品

---

## 日志输出示例

### 切换压头时的日志
```
[INFO] >>> OnSelectedPressHeadChanging: L1 -> L2
[INFO] 当前配方: ProductA, 旧压头: L1
[INFO] === SavePressHeadRecipe START ===
[INFO] 保存压头: L1
[INFO] === SavePressHeadRecipe END ===
[INFO] <<< OnSelectedPressHeadChanging 完成
[INFO] >>> OnSelectedPressHeadChanged: L2
[INFO] 清空全局ViewModel中的旧数据...
[INFO] 加载压头 'L2' 的数据...
[INFO] === ApplyPressHeadRecipe START ===
[INFO] 产品: ProductA, 压头: L2
[INFO] 加载完成: 共加载 0 个包络线
[INFO] === ApplyPressHeadRecipe END ===
[INFO] <<< OnSelectedPressHeadChanged: L2 完成
```

### 切换产品时的日志
```
[INFO] === OnSelectedFormulaNameChanged START ===
[INFO] 切换产品: ProductB
[INFO] [CRITICAL] 保存旧配方所有压头数据: ProductA
[INFO] 保存压头: L1
[INFO] === SavePressHeadRecipeToRecipe START ===
[INFO] 保存到配方: ProductA, 压头: L1
[INFO] 保存完成: 共保存 1 个有数据的包络线
[INFO] === SavePressHeadRecipeToRecipe END ===
[INFO] 保存压头: L2
[INFO] 保存压头: R1
[INFO] 保存压头: R2
[INFO] 保存旧配方到磁盘: ProductA
[INFO] 旧配方保存完成
[INFO] 新配方已加载: ProductB
[INFO] 清空所有包络线数据...
[INFO] [SWITCH] 产品: ProductB, 压头: L1
[INFO] 清空导入的曲线...
[INFO] 刷新图表...
[INFO] 强制加载新产品的压头数据: L1
[INFO] === ApplyPressHeadRecipe START ===
[INFO] 产品: ProductB, 压头: L1
[INFO] 加载完成: 共加载 0 个包络线
[INFO] === ApplyPressHeadRecipe END ===
[INFO] === OnSelectedFormulaNameChanged END ===
```

---

## 修复代码位置

**文件**: `Curve/Views/Curves/CurveJudgeViewModel.cs`

**第一次修复** (保存所有压头):
```csharp
// 行号: 约60-80
// 在 OnSelectedFormulaNameChanged 的第1步
foreach (var pressHeadId in PressHeadList)
{
    _logger.Info($"保存压头: {pressHeadId}");
    SavePressHeadRecipeToRecipe(oldRecipe, pressHeadId);
}
```

**第二次修复** (强制加载新产品数据):
```csharp
// 行号: 约180-190
// 在 OnSelectedFormulaNameChanged 的最后
_logger.Info($"强制加载新产品的压头数据: {SelectedPressHead}");
ApplyPressHeadRecipe(SelectedPressHead);
RefreshAllEnvelopePlots();
```

---

## 相关文档

- `ENVELOPE_LOGIC_ANALYSIS_AND_BUGS.md` - 完整的逻辑分析
- `ENVELOPE_LOGIC_FLOW_DIAGRAM.md` - 详细的流程图
- `TASK8_COMPLETE_SUMMARY.md` - 完整的修复总结

---

**最后更新**: 2025年1月13日
