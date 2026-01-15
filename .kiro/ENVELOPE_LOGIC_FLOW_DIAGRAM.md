# 包络框逻辑流程图

## 完整的逻辑流程

### 初始状态
```
产品A (L1, L2, R1, R2)
  ├─ L1: 有包络线数据
  ├─ L2: 无数据
  ├─ R1: 无数据
  └─ R2: 无数据

当前选中: L1
全局ViewModel: 产品A的L1数据
```

---

## 场景1: 切换压头（同一产品内）

### 用户操作: 从L1切换到L2

```
┌─────────────────────────────────────────────────────────────┐
│ 用户点击L2压头                                              │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ SelectedPressHead: L1 → L2                                  │
│ 触发: OnSelectedPressHeadChanging(L1, L2)                   │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ SavePressHeadRecipe(L1)                                     │
│ ├─ 从全局ViewModel读取L1数据                                │
│ ├─ 保存到产品A的L1配方                                      │
│ └─ 磁盘保存                                                 │
│                                                             │
│ 结果: 产品A的L1数据已保存                                   │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 触发: OnSelectedPressHeadChanged(L2)                        │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ ClearAllEnvelopeData()                                      │
│ ├─ 清空全局ViewModel中的所有12个包络线                      │
│ └─ 清空所有绘图对象                                         │
│                                                             │
│ 结果: 全局ViewModel为空                                     │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ ApplyPressHeadRecipe(L2)                                    │
│ ├─ 从产品A的L2配方读取数据                                  │
│ ├─ 加载到全局ViewModel                                      │
│ └─ 结果: 全局ViewModel = 产品A的L2数据                      │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ LoadCurrentPressHeadDisplaySettings(L2)                     │
│ └─ 加载L2的图形配置（坐标轴范围等）                         │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 最终状态:                                                   │
│ ├─ SelectedPressHead = L2                                   │
│ ├─ 全局ViewModel = 产品A的L2数据                            │
│ ├─ 界面显示: 产品A的L2包络线                                │
│ └─ ✅ 正确                                                  │
└─────────────────────────────────────────────────────────────┘
```

---

## 场景2: 切换产品（压头名称相同）

### 用户操作: 从产品A(L1)切换到产品B(L1)

#### 修复前 ❌

```
┌─────────────────────────────────────────────────────────────┐
│ 用户点击产品B                                               │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ SelectedFormulaName: A → B                                  │
│ 触发: OnSelectedFormulaNameChanged(B)                       │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第1步: 保存旧产品A的所有压头数据                            │
│ ├─ SavePressHeadRecipeToRecipe(产品A配方, L1)              │
│ ├─ SavePressHeadRecipeToRecipe(产品A配方, L2)              │
│ ├─ SavePressHeadRecipeToRecipe(产品A配方, R1)              │
│ ├─ SavePressHeadRecipeToRecipe(产品A配方, R2)              │
│ ├─ FormulaService.Save(产品A)                              │
│ └─ RecipeManager.SaveRecipe(产品A配方)                     │
│                                                             │
│ 结果: 产品A的所有压头数据已保存到磁盘                       │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第2步: 加载新产品B的配方                                    │
│ ├─ FormulaService.Get(B)                                    │
│ ├─ 初始化产品B的CurveFormula                                │
│ └─ 结果: Selectedformula = 产品B                            │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第3步: 清空全局ViewModel                                    │
│ ├─ ClearAllEnvelopeData()                                   │
│ └─ 结果: 全局ViewModel为空                                  │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第4步: 更新CurrentCurveRecipe                               │
│ ├─ CurrentCurveRecipe = 产品B配方                           │
│ ├─ SelectedcurveRecipe = 产品B配方                          │
│ └─ SelectedPressHead = L1 (未变)                            │
│                                                             │
│ 注意: OnSelectedPressHeadChanged 不被触发                   │
│      因为 SelectedPressHead 仍然是 L1                       │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第5步: 清空导入的曲线                                       │
│ ├─ ClearCurveLinesOnly()                                    │
│ ├─ HistoricalCurves.Clear()                                 │
│ └─ CurrentCurve = null                                      │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第6步: 刷新图表                                             │
│ └─ AvaPlot.Refresh()                                        │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ ❌ 最终状态 (错误):                                         │
│ ├─ SelectedPressHead = L1                                   │
│ ├─ CurrentCurveRecipe = 产品B配方                           │
│ ├─ 全局ViewModel = 空 (没有被加载)                          │
│ ├─ 界面显示: 空 (或显示产品A的L1数据)                       │
│ └─ ❌ 错误: 应该显示产品B的L1数据                           │
└─────────────────────────────────────────────────────────────┘
```

#### 修复后 ✅

```
┌─────────────────────────────────────────────────────────────┐
│ 用户点击产品B                                               │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ SelectedFormulaName: A → B                                  │
│ 触发: OnSelectedFormulaNameChanged(B)                       │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第1步: 保存旧产品A的所有压头数据                            │
│ ├─ SavePressHeadRecipeToRecipe(产品A配方, L1)              │
│ ├─ SavePressHeadRecipeToRecipe(产品A配方, L2)              │
│ ├─ SavePressHeadRecipeToRecipe(产品A配方, R1)              │
│ ├─ SavePressHeadRecipeToRecipe(产品A配方, R2)              │
│ ├─ FormulaService.Save(产品A)                              │
│ └─ RecipeManager.SaveRecipe(产品A配方)                     │
│                                                             │
│ 结果: 产品A的所有压头数据已保存到磁盘                       │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第2步: 加载新产品B的配方                                    │
│ ├─ FormulaService.Get(B)                                    │
│ ├─ 初始化产品B的CurveFormula                                │
│ └─ 结果: Selectedformula = 产品B                            │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第3步: 清空全局ViewModel                                    │
│ ├─ ClearAllEnvelopeData()                                   │
│ └─ 结果: 全局ViewModel为空                                  │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第4步: 更新CurrentCurveRecipe                               │
│ ├─ CurrentCurveRecipe = 产品B配方                           │
│ ├─ SelectedcurveRecipe = 产品B配方                          │
│ └─ SelectedPressHead = L1 (未变)                            │
│                                                             │
│ 注意: OnSelectedPressHeadChanged 不被触发                   │
│      因为 SelectedPressHead 仍然是 L1                       │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第5步: 清空导入的曲线                                       │
│ ├─ ClearCurveLinesOnly()                                    │
│ ├─ HistoricalCurves.Clear()                                 │
│ └─ CurrentCurve = null                                      │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 第6步: 刷新图表                                             │
│ └─ AvaPlot.Refresh()                                        │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ ✅ Bug修复: 强制加载新产品的压头数据                        │
│ ├─ ApplyPressHeadRecipe(L1)                                 │
│ │  ├─ 从产品B的L1配方读取数据                               │
│ │  ├─ 加载到全局ViewModel                                   │
│ │  └─ 结果: 全局ViewModel = 产品B的L1数据                   │
│ └─ RefreshAllEnvelopePlots()                                │
│    ├─ 重新绘制所有12个包络线                                │
│    └─ 结果: 界面显示产品B的L1包络线                         │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ ✅ 最终状态 (正确):                                         │
│ ├─ SelectedPressHead = L1                                   │
│ ├─ CurrentCurveRecipe = 产品B配方                           │
│ ├─ 全局ViewModel = 产品B的L1数据                            │
│ ├─ 界面显示: 产品B的L1包络线                                │
│ └─ ✅ 正确                                                  │
└─────────────────────────────────────────────────────────────┘
```

---

## 场景3: 切换产品（压头被重置）

### 用户操作: 从产品A(L2)切换到产品B(L1, L2, R1, R2)

```
┌─────────────────────────────────────────────────────────────┐
│ 初始状态:                                                   │
│ ├─ 产品A: 只有L2压头                                        │
│ ├─ 当前选中: L2                                             │
│ └─ 全局ViewModel: 产品A的L2数据                             │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ 用户点击产品B                                               │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ OnSelectedFormulaNameChanged(B)                             │
│ ├─ 保存产品A的所有压头数据                                  │
│ ├─ 加载产品B的配方                                          │
│ ├─ ClearAllEnvelopeData()                                   │
│ ├─ CurrentCurveRecipe = 产品B配方                           │
│ ├─ SelectedPressHead = L2 (未变)                            │
│ ├─ AvaPlot.Refresh()                                        │
│ ├─ ApplyPressHeadRecipe(L2) ✅ (新增)                       │
│ └─ RefreshAllEnvelopePlots() ✅ (新增)                      │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ ✅ 最终状态 (正确):                                         │
│ ├─ SelectedPressHead = L2                                   │
│ ├─ CurrentCurveRecipe = 产品B配方                           │
│ ├─ 全局ViewModel = 产品B的L2数据                            │
│ ├─ 界面显示: 产品B的L2包络线                                │
│ └─ ✅ 正确                                                  │
└─────────────────────────────────────────────────────────────┘
```

---

## 关键方法调用关系

```
OnSelectedFormulaNameChanged(formulaName)
├─ 保存旧产品的所有压头数据
│  └─ foreach (pressHeadId in PressHeadList)
│     └─ SavePressHeadRecipeToRecipe(oldRecipe, pressHeadId)
├─ 加载新产品
│  └─ FormulaService.Get(formulaName)
├─ 清空全局ViewModel
│  └─ ClearAllEnvelopeData()
├─ 更新CurrentCurveRecipe
│  └─ CurrentCurveRecipe = Selectedformula.CurveFormula
├─ 清空导入的曲线
│  └─ ClearCurveLinesOnly()
├─ 刷新图表
│  └─ AvaPlot.Refresh()
└─ ✅ Bug修复: 强制加载新产品的压头数据
   ├─ ApplyPressHeadRecipe(SelectedPressHead)
   │  ├─ 从CurrentCurveRecipe读取压头数据
   │  └─ 加载到全局ViewModel
   └─ RefreshAllEnvelopePlots()
      └─ 重新绘制所有12个包络线

OnSelectedPressHeadChanged(value)
├─ ClearAllEnvelopeData()
├─ ApplyPressHeadRecipe(value)
└─ LoadCurrentPressHeadDisplaySettings(value)

OnSelectedPressHeadChanging(oldValue, newValue)
└─ SavePressHeadRecipe(oldValue)
```

---

## 数据流向

### 切换压头时的数据流向

```
旧压头数据 (全局ViewModel)
    ↓
SavePressHeadRecipe(oldValue)
    ↓
保存到 CurrentCurveRecipe.PressHeads[oldValue]
    ↓
磁盘保存 (可选)
    ↓
清空全局ViewModel
    ↓
ApplyPressHeadRecipe(newValue)
    ↓
从 CurrentCurveRecipe.PressHeads[newValue] 读取
    ↓
加载到全局ViewModel
    ↓
RefreshAllEnvelopePlots()
    ↓
界面显示新压头的包络线
```

### 切换产品时的数据流向

```
旧产品的所有压头数据 (全局ViewModel)
    ↓
foreach (pressHeadId in PressHeadList)
    └─ SavePressHeadRecipeToRecipe(oldRecipe, pressHeadId)
        ↓
        保存到 oldRecipe.PressHeads[pressHeadId]
        ↓
        磁盘保存
    ↓
加载新产品的配方
    ↓
清空全局ViewModel
    ↓
更新 CurrentCurveRecipe = 新产品配方
    ↓
✅ 强制加载新产品的压头数据
    ├─ ApplyPressHeadRecipe(SelectedPressHead)
    │  ↓
    │  从 CurrentCurveRecipe.PressHeads[SelectedPressHead] 读取
    │  ↓
    │  加载到全局ViewModel
    │
    └─ RefreshAllEnvelopePlots()
        ↓
        界面显示新产品的压头包络线
```

---

## 总结

### 三点规则的实现

**规则1: 切换压头时的行为** ✅
- 保存旧压头数据 → 清空ViewModel → 加载新压头数据 → 重新绘制

**规则2: 切换产品时的行为** ✅
- 保存旧产品所有压头数据 → 清空ViewModel → 加载新产品 → 重新绘制

**规则3: 切换产品但压头未变时的隐藏Bug** ✅
- 强制加载新产品的压头数据 → 重新绘制

### 修复的关键点

1. **强制加载**: 即使 `SelectedPressHead` 未变，也要加载新产品的数据
2. **重新绘制**: 调用 `RefreshAllEnvelopePlots()` 确保界面更新
3. **日志记录**: 详细的日志便于问题排查

---

**完成时间**: 2025年1月13日
