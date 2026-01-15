# 包络线数据丢失问题 - 根本原因和修复方案

## 问题描述
当用户执行以下操作时，产品A的包络线数据会丢失：
1. 在产品A中添加包络线数据并保存
2. 切换到产品B（B没有数据）
3. 再切换回产品A
4. **结果**：A的数据消失了

## 根本原因分析

### 问题流程图
```
产品A (有数据)
    ↓
[保存A的数据] ✓
    ↓
切换到产品B (无数据)
    ↓
[加载B的配方] ✓
[清空全局ViewModel] ✓
[ApplyPressHeadRecipe(B)] - B没有数据，所以全局ViewModel保持空状态 ✓
    ↓
切换回产品A
    ↓
[保存B的数据] - 此时全局ViewModel是空的！❌
[加载A的配方] ✓
[清空全局ViewModel] ✓
[ApplyPressHeadRecipe(A)] - 应该加载A的数据 ✓
    ↓
但是！在OnSelectedPressHeadChanged中，之前的代码会：
[ClearAllEnvelopeData()] - 清空刚加载的A的数据！❌❌❌
[ApplyPressHeadRecipe(A)] - 再次加载（但已经被清空了）
```

### 关键缺陷

**缺陷1：OnSelectedPressHeadChanged中的重复清空**
```csharp
// 旧代码（有问题）
partial void OnSelectedPressHeadChanged(string value)
{
    ClearAllEnvelopeData();  // ❌ 这里清空了刚加载的数据！
    ApplyPressHeadRecipe(value);  // 再加载一次
}
```

这导致：
- 当切换压头时，先清空所有数据
- 然后再加载新压头的数据
- 但如果新压头没有数据，就会显示空白

**缺陷2：OnSelectedFormulaNameChanged中的保存时机**
```csharp
// 当从B切换回A时
if (!string.IsNullOrEmpty(SelectedPressHead) && CurrentCurveRecipe != null)
{
    SavePressHeadRecipeToRecipe(oldRecipe, SelectedPressHead);  // 保存B的数据
    // 但此时全局ViewModel是空的（因为B没有数据）
    // 所以保存的是空数据！
}
```

## 修复方案

### 修复1：移除OnSelectedPressHeadChanged中的ClearAllEnvelopeData()

**原理**：
- `ApplyPressHeadRecipe` 内部已经会清空旧数据
- 不需要在外部重复清空
- 这样可以避免数据被清空两次

**修改前**：
```csharp
partial void OnSelectedPressHeadChanged(string value)
{
    ClearAllEnvelopeData();  // ❌ 移除这行
    ApplyPressHeadRecipe(value);
    LoadCurrentPressHeadDisplaySettings(value);
}
```

**修改后**：
```csharp
partial void OnSelectedPressHeadChanged(string value)
{
    ApplyPressHeadRecipe(value);  // ✅ 直接加载，内部会清空旧数据
    LoadCurrentPressHeadDisplaySettings(value);
}
```

### 修复2：改进ApplyPressHeadRecipe的清空逻辑

**原理**：
- 在加载新数据前，先清空所有旧数据
- 然后从磁盘加载新数据
- 这样可以确保数据的一致性

**修改**：
```csharp
public void ApplyPressHeadRecipe(string headID)
{
    // 第1步：先清空所有包络线数据
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        vm.Points.Clear();
        vm.IsUse = false;
        vm.SelectedLineType = "实线";
    }
    
    // 第2步：从磁盘加载新压头的数据
    for (int i = 0; i < Math.Min(pressHead.EnvelopeGroups.Count, 12); i++)
    {
        var group = pressHead.EnvelopeGroups[i];
        var vm = GetEnvelopeVMByIndex(i);
        
        foreach (var pt in group.Points)
            vm.Points.Add(new BindablePoint(pt));
        
        vm.SelectedLineType = group.LineStyle;
        vm.IsUse = group.IsEnabled;
        vm.UpdateIndexes();
    }
    
    // 第3步：刷新绘图
    RefreshAllEnvelopePlots();
}
```

## 数据流验证

### 场景：A→B→A

**步骤1：在A中添加数据并保存**
```
全局ViewModel: [A的数据]
磁盘: A配方 = [A的数据]
```

**步骤2：切换到B**
```
OnSelectedFormulaNameChanged("B"):
  1. SavePressHeadRecipeToRecipe(A配方, "L1")
     - 读取全局ViewModel中的A的数据
     - 保存到A配方对象
     - 磁盘: A配方 = [A的数据] ✓
  
  2. 加载B配方
     - 磁盘: B配方 = [] (无数据)
  
  3. ClearAllEnvelopeData()
     - 全局ViewModel: []
  
  4. CurrentCurveRecipe = B配方
     - 触发 ApplyRecipeToViewModel
     - 设置 SelectedPressHead = "L1"
     - 触发 OnSelectedPressHeadChanged("L1")
  
  5. OnSelectedPressHeadChanged("L1"):
     - ApplyPressHeadRecipe("L1")
       - 清空全局ViewModel
       - 从B配方加载数据（无数据）
       - 全局ViewModel: [] ✓
```

**步骤3：切换回A**
```
OnSelectedFormulaNameChanged("A"):
  1. SavePressHeadRecipeToRecipe(B配方, "L1")
     - 读取全局ViewModel中的数据（此时为空）
     - 保存到B配方对象
     - 磁盘: B配方 = [] ✓ (保存空数据，但这是正确的)
  
  2. 加载A配方
     - 磁盘: A配方 = [A的数据] ✓
  
  3. ClearAllEnvelopeData()
     - 全局ViewModel: []
  
  4. CurrentCurveRecipe = A配方
     - 触发 ApplyRecipeToViewModel
     - 设置 SelectedPressHead = "L1"
     - 触发 OnSelectedPressHeadChanged("L1")
  
  5. OnSelectedPressHeadChanged("L1"):
     - ApplyPressHeadRecipe("L1")
       - 清空全局ViewModel
       - 从A配方加载数据 ✓
       - 全局ViewModel: [A的数据] ✓
```

## 关键改进点

| 问题 | 原因 | 修复 |
|------|------|------|
| 数据丢失 | OnSelectedPressHeadChanged中重复清空 | 移除重复的ClearAllEnvelopeData() |
| 数据不一致 | 清空和加载的时机不对 | 在ApplyPressHeadRecipe内部统一处理 |
| 加载失败 | 没有正确初始化IsUse和SelectedLineType | 在清空时设置默认值 |

## 测试步骤

1. **创建产品A，添加包络线数据**
   - 选择产品A
   - 在包络线1中添加几个点
   - 点击"保存配方"

2. **切换到产品B（无数据）**
   - 选择产品B
   - 验证界面显示空白

3. **切换回产品A**
   - 选择产品A
   - **验证**：包络线1的数据应该显示出来 ✓

4. **在产品B中添加数据**
   - 选择产品B
   - 在包络线1中添加数据
   - 点击"保存配方"

5. **再次切换A和B**
   - 切换到A，验证A的数据存在
   - 切换到B，验证B的数据存在
   - 反复切换，验证数据不丢失

## 日志验证

启用DEBUG日志，查看以下关键日志：

```
=== OnSelectedFormulaNameChanged START ===
切换产品: B
[CRITICAL] 保存旧配方数据: A/L1
保存旧配方到磁盘: A
新配方已加载: B
清空所有包络线数据...
[SWITCH] 产品: B, 压头: L1
=== OnSelectedFormulaNameChanged END ===

>>> OnSelectedPressHeadChanged: L1
加载压头 'L1' 的数据...
=== ApplyPressHeadRecipe START ===
产品: B, 压头: L1
压头数据: EnvelopeGroups.Count = 0
清空全局ViewModel中的旧数据...
加载完成: 共加载 0 个有数据的包络线
=== ApplyPressHeadRecipe END ===
<<< OnSelectedPressHeadChanged: L1 完成
```

## 总结

这个修复通过以下方式解决了数据丢失问题：

1. **移除重复清空**：不在OnSelectedPressHeadChanged中清空数据
2. **统一处理**：在ApplyPressHeadRecipe中统一处理清空和加载
3. **正确初始化**：清空时设置默认值，确保状态一致
4. **保存时机**：在切换产品前保存旧数据，确保不会被覆盖

这样可以确保：
- 数据在切换产品时被正确保存
- 数据在切换回来时被正确加载
- 不会出现数据丢失的情况
