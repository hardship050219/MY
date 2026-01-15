# 配方保存时机和流程详解

## 概述
在曲线判定界面，配方保存有**两种触发方式**和**两个保存方法**。

---

## 保存方法

### 1. SaveCurrentRecipe() - 手动保存整个配方
**触发方式**: 用户点击"保存配方"按钮  
**保存范围**: 当前配方的当前压头的所有数据  
**保存内容**:
- 当前压头的12个包络线数据
- 当前压头的图形显示配置（坐标轴范围等）
- Formula对象（包含PrintRecipe）
- CurveRecipe对象

```csharp
[RelayCommand]
private void SaveCurrentRecipe()
{
    // 1. 获取当前压头
    var pressHead = CurrentCurveRecipe.PressHeads.FirstOrDefault(h => h.HeadID == SelectedPressHead);
    
    // 2. 清空旧数据
    pressHead.EnvelopeGroups.Clear();
    
    // 3. 保存12个包络线数据
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        var group = new EnvelopeGroup { ... };
        pressHead.EnvelopeGroups.Add(group);
    }
    
    // 4. 保存图形配置
    SaveCurrentPressHeadDisplaySettings(SelectedPressHead);
    
    // 5. 保存到磁盘
    FormulaService.Save(Selectedformula);
    RecipeManager.SaveRecipe(CurrentCurveRecipe);
    
    // 6. 显示成功提示
    MainWindow.ShowNotification($"保存配方成功：{CurrentCurveRecipe.ProductName}");
}
```

### 2. SavePressHeadRecipe(headId) - 自动保存单个压头
**触发方式**: 
- 切换压头时（OnSelectedPressHeadChanging）
- 切换配方时（OnSelectedFormulaNameChanged）

**保存范围**: 指定压头的所有数据  
**保存内容**:
- 指定压头的12个包络线数据
- 指定压头的图形显示配置
- Formula对象
- CurveRecipe对象

```csharp
[RelayCommand]
private void SavePressHeadRecipe(string headId)
{
    // 1. 获取指定压头
    var pressHead = CurrentCurveRecipe.PressHeads.FirstOrDefault(h => h.HeadID == headId);
    
    // 2. 清空旧数据
    pressHead.EnvelopeGroups.Clear();
    
    // 3. 保存12个包络线数据
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        var group = new EnvelopeGroup { ... };
        pressHead.EnvelopeGroups.Add(group);
    }
    
    // 4. 保存图形配置
    SaveCurrentPressHeadDisplaySettings(headId);
    
    // 5. 保存到磁盘
    FormulaService.Save(Selectedformula);
    RecipeManager.SaveRecipe(CurrentCurveRecipe);
}
```

---

## 保存时机

### 场景1: 用户编辑数据后点击"保存配方"按钮
```
用户操作: 编辑包络线 → 点击"保存配方"按钮
↓
触发: SaveCurrentRecipe()
↓
保存内容: 当前配方 + 当前压头 + 所有包络线数据
↓
结果: 数据保存到磁盘，显示"保存配方成功"提示
```

### 场景2: 用户切换压头
```
用户操作: 选择不同的压头（如从L1切换到L2）
↓
触发: OnSelectedPressHeadChanging(L1, L2)
  ↓
  调用: SavePressHeadRecipe(L1)
  ↓
  保存: 当前配方 + L1压头 + 所有包络线数据
↓
触发: OnSelectedPressHeadChanged(L2)
  ↓
  清空: 全局ViewModel中的所有包络线数据
  ↓
  加载: 当前配方 + L2压头 + 所有包络线数据
↓
结果: L1数据已保存，L2数据已加载到UI
```

### 场景3: 用户切换配方
```
用户操作: 选择不同的配方（如从BEV切换到WATER）
↓
触发: OnSelectedFormulaNameChanged(WATER)
  ↓
  第1步: SavePressHeadRecipe(SelectedPressHead)
    └─ 保存: 旧配方(BEV) + 当前压头(L1) + 所有包络线数据
    └─ 此时 CurrentCurveRecipe 仍指向 BEV
  ↓
  第2步: 加载新配方
    └─ 从磁盘加载 WATER 配方
  ↓
  第3步: 更新 CurrentCurveRecipe
    └─ CurrentCurveRecipe = WATER
  ↓
  第4步: 清空全局ViewModel
    └─ 清空所有12个包络线的数据
  ↓
  第5步: 重置压头选择
    └─ SelectedPressHead = L1
    └─ 触发 OnSelectedPressHeadChanged(L1)
    └─ 加载 WATER + L1 的数据
↓
结果: BEV的数据已保存，WATER的L1数据已加载
```

---

## 关键时序图

### 切换压头的完整流程
```
时间线:
  T1: 用户选择L2压头
      ↓
  T2: OnSelectedPressHeadChanging(L1, L2) 触发
      ├─ 当前配方: BEV
      ├─ CurrentCurveRecipe: BEV
      ├─ 全局ViewModel: L1的数据
      ↓
  T3: SavePressHeadRecipe(L1) 执行
      ├─ 保存到: BEV/L1
      ├─ 保存内容: 全局ViewModel中的L1数据
      ↓
  T4: OnSelectedPressHeadChanged(L2) 触发
      ├─ 当前配方: BEV
      ├─ CurrentCurveRecipe: BEV
      ├─ 全局ViewModel: 被清空
      ↓
  T5: ClearAllEnvelopeData() 执行
      ├─ 清空所有12个包络线
      ↓
  T6: ApplyPressHeadRecipe(L2) 执行
      ├─ 从磁盘加载: BEV/L2
      ├─ 加载到: 全局ViewModel
      ↓
  T7: UI更新
      └─ 显示L2的数据
```

### 切换配方的完整流程
```
时间线:
  T1: 用户选择WATER配方
      ↓
  T2: OnSelectedFormulaNameChanged(WATER) 触发
      ├─ 当前配方: BEV
      ├─ CurrentCurveRecipe: BEV
      ├─ SelectedPressHead: L1
      ├─ 全局ViewModel: BEV/L1的数据
      ↓
  T3: SavePressHeadRecipe(L1) 执行
      ├─ 保存到: BEV/L1 ✅ (正确的位置)
      ├─ 保存内容: 全局ViewModel中的BEV/L1数据
      ├─ 此时 CurrentCurveRecipe 仍指向 BEV
      ↓
  T4: 加载新配方
      ├─ 从磁盘加载: WATER
      ├─ Selectedformula = WATER
      ↓
  T5: 更新 CurrentCurveRecipe
      ├─ CurrentCurveRecipe = WATER
      ├─ SelectedcurveRecipe = WATER
      ↓
  T6: ClearAllEnvelopeData() 执行
      ├─ 清空所有12个包络线
      ├─ 清空所有绘图对象
      ↓
  T7: 重置压头选择
      ├─ SelectedPressHead = L1
      ├─ 触发 OnSelectedPressHeadChanged(L1)
      ↓
  T8: ApplyPressHeadRecipe(L1) 执行
      ├─ 从磁盘加载: WATER/L1
      ├─ 加载到: 全局ViewModel
      ↓
  T9: UI更新
      └─ 显示WATER/L1的数据
```

---

## 保存位置和文件结构

### 文件保存位置
```
Assets/Formulas/
├── BEV/
│   ├── BEV.json (Formula对象)
│   └── BEV_CurveRecipe.json (CurveRecipe对象)
│       └── 包含所有压头的数据:
│           ├── L1: 12个包络线 + 图形配置
│           ├── L2: 12个包络线 + 图形配置
│           ├── R1: 12个包络线 + 图形配置
│           └── R2: 12个包络线 + 图形配置
│
└── WATER/
    ├── WATER.json (Formula对象)
    └── WATER_CurveRecipe.json (CurveRecipe对象)
        └── 包含所有压头的数据:
            ├── L1: 12个包络线 + 图形配置
            ├── L2: 12个包络线 + 图形配置
            ├── R1: 12个包络线 + 图形配置
            └── R2: 12个包络线 + 图形配置
```

### 保存调用链
```
SavePressHeadRecipe(headId)
  ↓
  1. 获取当前配方的指定压头
  2. 清空该压头的旧包络线数据
  3. 从全局ViewModel读取12个包络线
  4. 构建EnvelopeGroup对象
  5. 保存到PressHead.EnvelopeGroups
  ↓
  FormulaService.Save(Selectedformula)
    └─ 保存 Formula 对象到 BEV.json
  ↓
  RecipeManager.SaveRecipe(CurrentCurveRecipe)
    └─ 保存 CurveRecipe 对象到 BEV_CurveRecipe.json
```

---

## 重要细节

### 1. 保存时使用的是全局ViewModel中的数据
```csharp
for (int i = 0; i < 12; i++)
{
    var vm = GetEnvelopeVMByIndex(i);  // ← 从全局ViewModel读取
    var group = new EnvelopeGroup
    {
        Points = new ObservableCollection<BindablePoint>(
            vm.Points.Select(p => new BindablePoint(p))  // ← 读取点位数据
        )
    };
    pressHead.EnvelopeGroups.Add(group);
}
```

### 2. 切换压头时的关键顺序
```
OnSelectedPressHeadChanging(oldValue, newValue)
  ↓
  SavePressHeadRecipe(oldValue)  // ← 保存旧压头
  ↓
OnSelectedPressHeadChanged(newValue)
  ↓
  ClearAllEnvelopeData()  // ← 清空全局ViewModel
  ↓
  ApplyPressHeadRecipe(newValue)  // ← 加载新压头
```

### 3. 切换配方时的关键顺序（已修复）
```
OnSelectedFormulaNameChanged(newFormula)
  ↓
  SavePressHeadRecipe(SelectedPressHead)  // ← 保存旧配方的数据
                                          // ← 此时 CurrentCurveRecipe 仍指向旧配方
  ↓
  加载新配方
  ↓
  CurrentCurveRecipe = 新配方  // ← 现在更新指针
  ↓
  ClearAllEnvelopeData()  // ← 清空全局ViewModel
  ↓
  SelectedPressHead = L1  // ← 重置压头
  ↓
  OnSelectedPressHeadChanged(L1)
    ↓
    ApplyPressHeadRecipe(L1)  // ← 加载新配方的L1数据
```

---

## 总结

| 操作 | 触发方式 | 保存方法 | 保存范围 | 何时执行 |
|------|--------|--------|--------|--------|
| 用户点击"保存配方" | 手动 | SaveCurrentRecipe() | 当前配方+当前压头 | 立即 |
| 用户切换压头 | 自动 | SavePressHeadRecipe(oldHead) | 当前配方+旧压头 | 切换前 |
| 用户切换配方 | 自动 | SavePressHeadRecipe(SelectedPressHead) | 旧配方+当前压头 | 切换前 |

**关键原则**:
- ✅ 保存总是发生在**数据改变之前**
- ✅ 保存使用的是**全局ViewModel中的数据**
- ✅ 保存到的是**当前指向的配方**
- ✅ 切换配方时，**先保存再更新指针**
