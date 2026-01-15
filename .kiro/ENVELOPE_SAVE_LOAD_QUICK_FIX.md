# 包络线保存/加载逻辑 - 快速修复指南

## 问题症状
- ✗ 产品A保存数据后，切换到B再切回A，A的数据丢失
- ✗ 包络线数据在切换产品时消失

## 根本原因
`OnSelectedPressHeadChanged` 中有重复的 `ClearAllEnvelopeData()` 调用，导致刚加载的数据被清空。

## 修复内容

### 修复1：OnSelectedPressHeadChanged
**移除重复的清空操作**

```csharp
// ❌ 旧代码
partial void OnSelectedPressHeadChanged(string value)
{
    ClearAllEnvelopeData();  // 这行要删除！
    ApplyPressHeadRecipe(value);
    LoadCurrentPressHeadDisplaySettings(value);
}

// ✅ 新代码
partial void OnSelectedPressHeadChanged(string value)
{
    ApplyPressHeadRecipe(value);  // 内部会处理清空
    LoadCurrentPressHeadDisplaySettings(value);
}
```

### 修复2：ApplyPressHeadRecipe
**改进清空和加载的逻辑**

```csharp
public void ApplyPressHeadRecipe(string headID)
{
    // 第1步：清空旧数据（包括IsUse和SelectedLineType）
    for (int i = 0; i < 12; i++)
    {
        var vm = GetEnvelopeVMByIndex(i);
        vm.Points.Clear();
        vm.IsUse = false;           // ✅ 新增
        vm.SelectedLineType = "实线"; // ✅ 新增
    }
    
    // 第2步：加载新数据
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

### 场景：A(有数据) → B(无数据) → A

| 步骤 | 操作 | 全局ViewModel | 磁盘A | 磁盘B |
|------|------|--------------|-------|-------|
| 1 | 在A中添加数据 | [A数据] | - | - |
| 2 | 保存A | [A数据] | [A数据] | - |
| 3 | 切换到B | 清空 | [A数据] | - |
| 4 | 加载B配方 | [] | [A数据] | [] |
| 5 | 切换回A | 清空 | [A数据] | [] |
| 6 | 加载A配方 | [A数据] ✓ | [A数据] | [] |

## 关键点

1. **OnSelectedFormulaNameChanged** 负责：
   - 保存旧产品的数据到磁盘
   - 加载新产品的配方
   - 清空全局ViewModel（准备加载新数据）

2. **OnSelectedPressHeadChanged** 负责：
   - 调用 ApplyPressHeadRecipe 加载新压头的数据

3. **ApplyPressHeadRecipe** 负责：
   - 清空全局ViewModel
   - 从磁盘加载新压头的数据
   - 刷新绘图

## 测试验证

```
1. 产品A → 添加包络线 → 保存
2. 切换到产品B
3. 切换回产品A
4. ✓ 验证：包络线数据应该显示出来
```

## 日志检查

查看以下日志确认修复成功：

```
>>> OnSelectedPressHeadChanged: L1
加载压头 'L1' 的数据...
=== ApplyPressHeadRecipe START ===
产品: A, 压头: L1
压头数据: EnvelopeGroups.Count = 1
清空全局ViewModel中的旧数据...
加载完成: 共加载 1 个有数据的包络线
=== ApplyPressHeadRecipe END ===
<<< OnSelectedPressHeadChanged: L1 完成
```

## 已应用的修改

✅ 已在 `CurveJudgeViewModel.cs` 中应用以下修改：

1. 移除 `OnSelectedPressHeadChanged` 中的 `ClearAllEnvelopeData()` 调用
2. 改进 `ApplyPressHeadRecipe` 中的清空逻辑，添加 `IsUse` 和 `SelectedLineType` 的初始化
3. 添加详细的日志记录用于调试

## 相关文件

- `Curve/Views/Curves/CurveJudgeViewModel.cs` - 主要修改文件
- `.kiro/ENVELOPE_DATA_LOSS_ROOT_CAUSE_AND_FIX.md` - 详细分析文档
