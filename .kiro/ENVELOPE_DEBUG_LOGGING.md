# 曲线判定界面 - 包络线数据调试日志

**添加日期**: 2025年1月12日  
**目的**: 追踪包络线数据流动，排查数据混乱问题  
**状态**: ✅ 已添加

---

## 📋 日志概述

为了排查包络线数据混乱问题，在以下方法中添加了详细的日志：

1. **OnSelectedFormulaNameChanged** - 产品切换时的日志
2. **OnSelectedPressHeadChanged** - 压头切换时的日志
3. **ApplyPressHeadRecipe** - 包络线数据加载时的日志

---

## 🔍 日志详情

### 1. OnSelectedFormulaNameChanged 日志

**触发时机**: 用户切换产品

**日志输出**:
```
=== OnSelectedFormulaNameChanged START ===
切换产品: 配方1
配方 '配方1' 的CurveFormula为null，创建新的...
清空所有包络线数据...
清空导入的曲线...
重置压头选择为: L1
刷新图表...
=== OnSelectedFormulaNameChanged END ===
```

**关键信息**:
- 产品名称
- CurveFormula是否为null
- 清空操作的执行
- 压头重置的结果

### 2. OnSelectedPressHeadChanged 日志

**触发时机**: 用户切换压头

**日志输出**:
```
>>> OnSelectedPressHeadChanged: R1
=== ApplyPressHeadRecipe START ===
产品: 配方1, 压头: R1
压头数据: EnvelopeGroups.Count = 5
清空所有包络线绘图对象...
清空所有12个包络线ViewModel的数据...
  包络线1: 清空 5 个点位
  包络线2: 清空 3 个点位
  包络线3: 清空 0 个点位
  ...
  包络线12: 清空 0 个点位
加载压头 'R1' 的包络线数据...
  包络线1: 加载 5 个点位, 线型=实线, 启用=True
  包络线2: 加载 3 个点位, 线型=虚线, 启用=True
  包络线3: 加载 0 个点位, 线型=实线, 启用=False
  ...
  包络线12: 加载 0 个点位, 线型=实线, 启用=False
刷新所有包络线的绘图...
=== ApplyPressHeadRecipe END ===
<<< OnSelectedPressHeadChanged: R1 完成
```

**关键信息**:
- 产品名称和压头ID
- EnvelopeGroups的数量
- 清空前每个包络线的点位数
- 加载的包络线数据详情
- 每个包络线的线型和启用状态

### 3. ApplyPressHeadRecipe 日志

**触发时机**: 加载压头的包络线数据

**日志级别**:
- `Info` - 开始/结束、产品/压头信息
- `Debug` - 清空/加载操作的详细信息

**日志内容**:
```
=== ApplyPressHeadRecipe START ===
产品: 配方2, 压头: R1
压头数据: EnvelopeGroups.Count = 0
清空所有包络线绘图对象...
清空所有12个包络线ViewModel的数据...
  包络线1: 清空 5 个点位
  包络线2: 清空 3 个点位
  ...
加载压头 'R1' 的包络线数据...
(没有包络线数据加载)
刷新所有包络线的绘图...
=== ApplyPressHeadRecipe END ===
```

---

## 🔧 如何使用日志排查问题

### 场景1：配方1的R1有数据，配方2的R1没有数据

**预期日志流程**:

```
1. 选择配方1的R1压头
   >>> OnSelectedPressHeadChanged: R1
   产品: 配方1, 压头: R1
   压头数据: EnvelopeGroups.Count = 5
   包络线1: 加载 5 个点位, 启用=True
   包络线2: 加载 3 个点位, 启用=True
   包络线3-12: 加载 0 个点位, 启用=False
   <<< OnSelectedPressHeadChanged: R1 完成

2. 切换到配方2
   === OnSelectedFormulaNameChanged START ===
   切换产品: 配方2
   清空所有包络线数据...
   重置压头选择为: L1
   === OnSelectedFormulaNameChanged END ===

3. 选择配方2的R1压头
   >>> OnSelectedPressHeadChanged: R1
   产品: 配方2, 压头: R1
   压头数据: EnvelopeGroups.Count = 0
   包络线1: 清空 5 个点位  ✅ 清空了配方1的数据
   包络线2: 清空 3 个点位  ✅ 清空了配方1的数据
   包络线3-12: 清空 0 个点位
   (没有包络线数据加载)
   <<< OnSelectedPressHeadChanged: R1 完成
```

**如果看到问题**:
- 如果第3步中没有看到"清空"日志，说明清空逻辑没有执行
- 如果看到"加载"日志但数据不对，说明数据源有问题

### 场景2：排查数据混乱

**检查清单**:

1. **检查清空操作**
   ```
   包络线1: 清空 X 个点位
   ```
   - 如果X > 0，说明有旧数据被清空 ✅
   - 如果X = 0，说明没有旧数据 ✅

2. **检查加载操作**
   ```
   包络线1: 加载 Y 个点位, 线型=?, 启用=?
   ```
   - 检查Y是否与配置文件中的数据一致
   - 检查线型和启用状态是否正确

3. **检查EnvelopeGroups.Count**
   ```
   压头数据: EnvelopeGroups.Count = Z
   ```
   - 如果Z = 0，说明没有包络线数据
   - 如果Z > 0，说明有包络线数据

---

## 📊 日志示例

### 正常流程的日志

```
=== OnSelectedFormulaNameChanged START ===
切换产品: 配方1
清空所有包络线数据...
清空导入的曲线...
重置压头选择为: L1
刷新图表...
=== OnSelectedFormulaNameChanged END ===

>>> OnSelectedPressHeadChanged: L1
=== ApplyPressHeadRecipe START ===
产品: 配方1, 压头: L1
压头数据: EnvelopeGroups.Count = 2
清空所有包络线绘图对象...
清空所有12个包络线ViewModel的数据...
  包络线1: 清空 0 个点位
  包络线2: 清空 0 个点位
  ...
加载压头 'L1' 的包络线数据...
  包络线1: 加载 4 个点位, 线型=实线, 启用=True
  包络线2: 加载 6 个点位, 线型=虚线, 启用=True
  包络线3: 加载 0 个点位, 线型=实线, 启用=False
  ...
刷新所有包络线的绘图...
=== ApplyPressHeadRecipe END ===
<<< OnSelectedPressHeadChanged: L1 完成
```

### 异常流程的日志

```
=== OnSelectedFormulaNameChanged START ===
切换产品: 配方2
清空所有包络线数据...
清空导入的曲线...
重置压头选择为: R1
刷新图表...
=== OnSelectedFormulaNameChanged END ===

>>> OnSelectedPressHeadChanged: R1
=== ApplyPressHeadRecipe START ===
产品: 配方2, 压头: R1
压头数据: EnvelopeGroups.Count = 0  ⚠️ 没有包络线数据
清空所有包络线绘图对象...
清空所有12个包络线ViewModel的数据...
  包络线1: 清空 5 个点位  ⚠️ 有旧数据被清空
  包络线2: 清空 3 个点位  ⚠️ 有旧数据被清空
  ...
加载压头 'R1' 的包络线数据...
(没有包络线数据加载)
刷新所有包络线的绘图...
=== ApplyPressHeadRecipe END ===
<<< OnSelectedPressHeadChanged: R1 完成
```

---

## 🎯 日志级别说明

### Info 级别
- 用于记录重要的操作流程
- 例如：产品切换、压头切换、清空操作

### Debug 级别
- 用于记录详细的操作细节
- 例如：每个包络线的清空/加载情况

### Warn 级别
- 用于记录警告信息
- 例如：CurrentCurveRecipe为null、PressHead不存在

### Error 级别
- 用于记录错误信息
- 例如：加载配方失败

---

## 📝 日志配置

### 启用Debug日志

如果需要看到Debug级别的日志，需要在日志配置中设置：

```csharp
// 在应用启动时设置日志级别
_logger.SetLevel(LogLevel.Debug);
```

### 查看日志

日志通常输出到：
- **Visual Studio Output窗口** - 调试时
- **日志文件** - 生产环境
- **应用日志窗口** - 应用内日志查看器

---

## 🔍 排查步骤

### 步骤1：重现问题

1. 选择配方1的R1压头
2. 切换到配方2
3. 选择配方2的R1压头
4. 观察是否显示了配方1的数据

### 步骤2：查看日志

1. 打开日志窗口或输出窗口
2. 查找相关的日志输出
3. 检查清空和加载操作

### 步骤3：分析日志

1. **检查清空操作**
   - 是否清空了所有12个包络线？
   - 清空前的点位数是否正确？

2. **检查加载操作**
   - 是否加载了正确的数据？
   - EnvelopeGroups.Count是否正确？

3. **检查数据源**
   - 配置文件中的数据是否正确？
   - 是否有其他地方修改了包络线数据？

### 步骤4：定位问题

根据日志输出，定位问题所在：
- 如果清空操作没有执行，检查 `ClearAllEnvelopeData()` 方法
- 如果加载操作有问题，检查 `ApplyPressHeadRecipe()` 方法
- 如果数据源有问题，检查配置文件和数据加载逻辑

---

## 💡 常见问题

### Q1: 为什么看不到Debug日志？

**A**: 需要在日志配置中启用Debug级别。检查应用的日志配置。

### Q2: 日志输出太多，如何过滤？

**A**: 在日志窗口中使用过滤功能，搜索关键词：
- `ApplyPressHeadRecipe` - 包络线加载
- `OnSelectedFormulaNameChanged` - 产品切换
- `OnSelectedPressHeadChanged` - 压头切换

### Q3: 如何禁用日志？

**A**: 在日志配置中设置日志级别为 `Error` 或更高。

---

## ✨ 总结

### 添加的日志

✅ **OnSelectedFormulaNameChanged** - 产品切换时的日志  
✅ **OnSelectedPressHeadChanged** - 压头切换时的日志  
✅ **ApplyPressHeadRecipe** - 包络线数据加载时的日志  

### 日志内容

✅ 产品和压头信息  
✅ 清空操作的详细信息  
✅ 加载操作的详细信息  
✅ 数据状态的变化  

### 使用方法

✅ 查看日志输出  
✅ 检查清空和加载操作  
✅ 定位问题所在  

---

**日志添加完成**: ✅  
**可用于排查**: ✅ 数据混乱问题  
**项目状态**: ✅ 可用

