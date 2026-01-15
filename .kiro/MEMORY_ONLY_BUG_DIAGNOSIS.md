# 内存数据混乱问题 - 诊断指南

**问题**: 数据只存在于内存中，文件中没有，但UI显示了  
**根本原因**: 全局ViewModel缓存问题  
**状态**: 🔍 需要通过日志诊断

---

## 🐛 Bug复现步骤

```
1. 所有压头都没有数据
2. 在配方1的R1压头添加包络线数据
3. 保存
4. 切换到配方2
5. 打开配方2的R1压头
6. 发现显示了配方1的数据 ❌
7. 重启后数据消失 ✅ 确认只在内存中
```

---

## 🔴 问题分析

### 可能的原因

**原因1**: SavePressHeadRecipe保存到了错误的配方
```
配方1的R1 → 编辑数据 → 保存
                        ↓
                  保存到配方2的R1？❌
```

**原因2**: ApplyPressHeadRecipe加载时没有正确清空
```
配方1的R1数据 → 全局ViewModel
                    ↓
            切换到配方2
                    ↓
            加载配方2的R1（为空）
                    ↓
            但全局ViewModel仍有配方1的数据 ❌
```

**原因3**: CurrentCurveRecipe指向了错误的配方
```
CurrentCurveRecipe = 配方1
    ↓
切换到配方2
    ↓
CurrentCurveRecipe = 配方2
    ↓
但保存时使用的仍是配方1？❌
```

---

## 📊 新增的诊断日志

### SavePressHeadRecipe日志

```
=== SavePressHeadRecipe START ===
产品: 配方1, 压头: R1
Selectedformula.Name: 配方1
压头 'R1' 已存在，清空旧数据...
保存12个包络线数据...
  包络线1: 保存 3 个点位, 启用=True
  包络线2: 保存 0 个点位, 启用=False
  ...
保存完成: 共保存 1 个有数据的包络线
=== SavePressHeadRecipe END ===
```

**关键信息**:
- `产品: 配方1` - 确认保存到了哪个配方
- `Selectedformula.Name: 配方1` - 确认Selectedformula是否正确
- `共保存 1 个有数据的包络线` - 确认保存了多少数据

### ApplyPressHeadRecipe日志

```
=== ApplyPressHeadRecipe START ===
产品: 配方2, 压头: R1
压头数据: EnvelopeGroups.Count = 0
清空所有12个包络线ViewModel的数据...
  包络线1: 清空 3 个点位  ← 清空了配方1的数据
  包络线2: 清空 0 个点位
  ...
加载压头 'R1' 的包络线数据...
加载完成: 共加载 0 个包络线
=== ApplyPressHeadRecipe END ===
```

**关键信息**:
- `产品: 配方2` - 确认加载的是哪个配方
- `EnvelopeGroups.Count = 0` - 确认配方2的R1没有数据
- `包络线1: 清空 3 个点位` - 确认清空了旧数据
- `共加载 0 个包络线` - 确认没有加载新数据

---

## 🔍 排查步骤

### 步骤1：查看保存日志

**问题**: 保存时是否保存到了错误的配方？

```
查看日志中的 "产品: ?" 
- 如果显示 "产品: 配方1"，说明保存到了配方1 ✅
- 如果显示 "产品: 配方2"，说明保存到了配方2 ❌
```

### 步骤2：查看加载日志

**问题**: 加载时是否正确清空了旧数据？

```
查看日志中的 "包络线1: 清空 ? 个点位"
- 如果显示 "清空 3 个点位"，说明有旧数据被清空 ✅
- 如果显示 "清空 0 个点位"，说明没有旧数据 ✅
```

### 步骤3：检查CurrentCurveRecipe

**问题**: CurrentCurveRecipe是否指向了正确的配方？

```
查看日志中的 "产品: ?" 和 "Selectedformula.Name: ?"
- 如果两者相同，说明指向正确 ✅
- 如果两者不同，说明指向错误 ❌
```

### 步骤4：检查配置文件

**问题**: 配置文件中是否真的有数据？

```
打开配方1的JSON文件
查看R1压头的EnvelopeGroups
- 如果有3个点位的数据，说明保存成功 ✅
- 如果没有数据，说明保存失败 ❌
```

---

## 📝 完整的诊断流程

### 场景：配方1的R1有数据，配方2的R1没有数据

**预期日志**:

```
T1: 编辑配方1的R1
    (用户编辑包络线)

T2: 保存
    === SavePressHeadRecipe START ===
    产品: 配方1, 压头: R1
    Selectedformula.Name: 配方1
    保存完成: 共保存 1 个有数据的包络线
    === SavePressHeadRecipe END ===

T3: 切换到配方2
    === OnSelectedFormulaNameChanged START ===
    切换产品: 配方2
    保存旧配方的压头数据: R1
    === SavePressHeadRecipe START ===
    产品: 配方1, 压头: R1
    === SavePressHeadRecipe END ===
    清空所有包络线数据...
    === OnSelectedFormulaNameChanged END ===

T4: 选择配方2的R1
    >>> OnSelectedPressHeadChanged: R1
    === ApplyPressHeadRecipe START ===
    产品: 配方2, 压头: R1
    压头数据: EnvelopeGroups.Count = 0
    包络线1: 清空 1 个点位  ← 清空了配方1的数据
    加载完成: 共加载 0 个包络线
    === ApplyPressHeadRecipe END ===
    <<< OnSelectedPressHeadChanged: R1 完成
```

**如果看到问题**:

```
如果T4中看到:
  加载完成: 共加载 1 个包络线  ← 不应该加载任何数据！
  
说明问题在于:
  - 配置文件中配方2的R1有数据（不应该有）
  - 或者加载逻辑有问题
```

---

## 🎯 可能的问题位置

### 问题1: SavePressHeadRecipe保存到了错误的配方

**症状**:
```
日志显示: 产品: 配方1, 压头: R1
但配置文件中配方2的R1也有数据
```

**原因**:
- CurrentCurveRecipe指向了错误的配方
- Selectedformula指向了错误的配方

**检查**:
```
查看日志中的 "产品: ?" 和 "Selectedformula.Name: ?"
是否与实际操作的配方一致
```

### 问题2: ApplyPressHeadRecipe没有正确清空

**症状**:
```
日志显示: 加载完成: 共加载 0 个包络线
但UI显示了数据
```

**原因**:
- 全局ViewModel中仍有旧数据
- RefreshAllEnvelopePlots没有正确刷新

**检查**:
```
查看日志中的 "包络线1: 清空 ? 个点位"
是否清空了所有旧数据
```

### 问题3: 配置文件被错误地覆盖

**症状**:
```
日志显示保存成功
但配置文件中有不应该有的数据
```

**原因**:
- FormulaService.Save保存到了错误的文件
- RecipeManager.SaveRecipe保存到了错误的文件

**检查**:
```
打开配置文件，查看是否有不应该有的数据
```

---

## 💡 调试建议

### 建议1: 添加更多日志

在关键位置添加日志，追踪数据流向：

```csharp
_logger.Info($"CurrentCurveRecipe.ProductName: {CurrentCurveRecipe?.ProductName}");
_logger.Info($"Selectedformula.Name: {Selectedformula?.Name}");
_logger.Info($"SelectedPressHead: {SelectedPressHead}");
```

### 建议2: 检查对象引用

确认CurrentCurveRecipe和Selectedformula是否指向了正确的对象：

```csharp
_logger.Info($"CurrentCurveRecipe HashCode: {CurrentCurveRecipe?.GetHashCode()}");
_logger.Info($"Selectedformula HashCode: {Selectedformula?.GetHashCode()}");
```

### 建议3: 验证保存操作

确认FormulaService.Save和RecipeManager.SaveRecipe是否保存到了正确的文件：

```csharp
_logger.Info($"保存到文件: {CurrentCurveRecipe?.AccessConfigContext()?.SavePath}");
```

---

## ✨ 总结

### 诊断方法

✅ **查看SavePressHeadRecipe日志** - 确认保存到了哪个配方  
✅ **查看ApplyPressHeadRecipe日志** - 确认加载和清空是否正确  
✅ **检查配置文件** - 确认文件中是否有数据  
✅ **检查对象引用** - 确认CurrentCurveRecipe是否正确  

### 下一步

1. 运行应用并复现Bug
2. 查看日志输出
3. 根据日志定位问题
4. 提供日志内容进行进一步诊断

---

**诊断指南完成**: ✅  
**需要**: 日志输出  
**状态**: 🔍 等待诊断

