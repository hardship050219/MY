# 内存数据混乱问题 - 诊断执行指南

**状态**: 🔍 准备诊断  
**日期**: 2025年1月12日  
**问题**: 配方数据混乱 - 配方1的数据显示在配方2中

---

## 📋 当前状态

### ✅ 已完成
- 添加了详细的诊断日志到 `SavePressHeadRecipe()` 和 `ApplyPressHeadRecipe()`
- 代码已编译成功，无错误
- 日志系统已集成

### 🔍 需要执行
- 运行应用并复现Bug
- 收集日志输出
- 分析日志确定根本原因

---

## 🎯 诊断步骤

### 步骤1：启动应用并打开日志窗口

```
1. 启动应用
2. 打开日志窗口（查看Debug输出或日志文件）
3. 确保能看到 "=== SavePressHeadRecipe START ===" 这样的日志
```

### 步骤2：复现Bug

按照以下步骤操作：

```
1. 确保所有配方的所有压头都没有包络线数据
   └─ 如果有数据，先清空

2. 选择配方1
   └─ 日志应显示: "切换产品: 配方1"

3. 选择R1压头
   └─ 日志应显示: ">>> OnSelectedPressHeadChanged: R1"

4. 添加包络线数据
   └─ 在图表上点击添加3-5个点位

5. 保存
   └─ 日志应显示: "=== SavePressHeadRecipe START ==="
   └─ 记录日志内容

6. 切换到配方2
   └─ 日志应显示: "切换产品: 配方2"
   └─ 日志应显示: "保存旧配方的压头数据: R1"

7. 选择R1压头
   └─ 日志应显示: ">>> OnSelectedPressHeadChanged: R1"
   └─ 日志应显示: "=== ApplyPressHeadRecipe START ==="

8. 观察UI
   └─ 如果显示了配方1的数据 ❌ Bug复现
   └─ 如果没有显示数据 ✅ Bug已修复
```

### 步骤3：收集关键日志

**保存日志** (步骤5):
```
=== SavePressHeadRecipe START ===
产品: ?
压头: ?
共保存 ? 个有数据的包络线
=== SavePressHeadRecipe END ===
```

**加载日志** (步骤7):
```
=== ApplyPressHeadRecipe START ===
产品: ?
压头: ?
压头数据: EnvelopeGroups.Count = ?
包络线1: 清空 ? 个点位
加载完成: 共加载 ? 个包络线
=== ApplyPressHeadRecipe END ===
```

### 步骤4：分析日志

#### 场景A：Bug复现（配方2显示了配方1的数据）

**预期日志**:
```
T1: 保存配方1的R1
    === SavePressHeadRecipe START ===
    产品: 配方1, 压头: R1
    共保存 1 个有数据的包络线
    === SavePressHeadRecipe END ===

T2: 切换到配方2
    === OnSelectedFormulaNameChanged START ===
    切换产品: 配方2
    === OnSelectedFormulaNameChanged END ===

T3: 选择配方2的R1
    >>> OnSelectedPressHeadChanged: R1
    === ApplyPressHeadRecipe START ===
    产品: 配方2, 压头: R1
    压头数据: EnvelopeGroups.Count = 0  ← 配方2的R1没有数据
    包络线1: 清空 1 个点位  ← 清空了配方1的数据
    加载完成: 共加载 0 个包络线  ← 没有加载任何数据
    === ApplyPressHeadRecipe END ===
    
    但UI显示了数据 ❌ Bug！
```

**问题分析**:
- 日志显示加载了0个包络线
- 但UI显示了数据
- 说明问题在于：
  1. ViewModel没有被正确清空
  2. 或者RefreshAllEnvelopePlots没有正确刷新

#### 场景B：Bug已修复（配方2没有显示配方1的数据）

**预期日志**:
```
T3: 选择配方2的R1
    >>> OnSelectedPressHeadChanged: R1
    === ApplyPressHeadRecipe START ===
    产品: 配方2, 压头: R1
    压头数据: EnvelopeGroups.Count = 0
    包络线1: 清空 1 个点位
    加载完成: 共加载 0 个包络线
    === ApplyPressHeadRecipe END ===
    
    UI没有显示任何数据 ✅ 正确！
```

---

## 🔴 可能的问题

### 问题1：日志显示加载了数据，但不应该有

```
日志显示:
  加载完成: 共加载 1 个包络线

但配置文件中配方2的R1应该没有数据
```

**原因**:
- 配置文件被错误地覆盖
- SavePressHeadRecipe保存到了错误的配方

**检查**:
- 打开配方2的JSON文件
- 查看R1压头的EnvelopeGroups
- 是否有不应该有的数据

### 问题2：日志显示没有加载数据，但UI显示了

```
日志显示:
  加载完成: 共加载 0 个包络线

但UI显示了数据
```

**原因**:
- ViewModel没有被正确清空
- RefreshAllEnvelopePlots没有正确刷新
- 或者有其他地方在修改ViewModel

**检查**:
- 查看日志中的 "包络线1: 清空 ? 个点位"
- 是否清空了所有旧数据

### 问题3：日志显示保存到了错误的配方

```
日志显示:
  产品: 配方2, 压头: R1
  
但实际操作的是配方1
```

**原因**:
- CurrentCurveRecipe指向了错误的配方
- Selectedformula指向了错误的配方

**检查**:
- 查看日志中的 "产品: ?" 和 "Selectedformula.Name: ?"
- 是否与实际操作的配方一致

---

## 📊 日志位置

### 查看日志的方法

#### 方法1：Visual Studio Debug输出
```
1. 打开 Visual Studio
2. 菜单 → Debug → Windows → Output
3. 查看输出窗口
4. 搜索 "SavePressHeadRecipe" 或 "ApplyPressHeadRecipe"
```

#### 方法2：日志文件
```
1. 查找应用的日志文件位置
2. 通常在: %APPDATA% 或 应用目录
3. 搜索最新的日志文件
4. 查看日志内容
```

#### 方法3：应用内日志窗口
```
1. 如果应用有日志窗口
2. 打开日志窗口
3. 查看实时日志输出
```

---

## 💾 配置文件检查

### 检查配置文件

```
1. 打开配方1的JSON文件
   └─ 路径: Assets/Formulas/配方1.json
   └─ 查看R1压头的EnvelopeGroups

2. 打开配方2的JSON文件
   └─ 路径: Assets/Formulas/配方2.json
   └─ 查看R1压头的EnvelopeGroups

3. 对比两个文件
   └─ 配方1的R1应该有数据
   └─ 配方2的R1应该没有数据
   └─ 如果配方2也有数据，说明保存逻辑有问题
```

### JSON文件结构

```json
{
  "CurveFormula": {
    "PressHeads": [
      {
        "HeadID": "R1",
        "EnvelopeGroups": [
          {
            "GroupID": "1",
            "IsEnabled": true,
            "LineStyle": "虚线",
            "Points": [
              { "X": 10, "Y": 20 },
              { "X": 20, "Y": 30 }
            ]
          }
        ]
      }
    ]
  }
}
```

---

## 📝 诊断报告模板

运行诊断后，请提供以下信息：

```
## 诊断报告

### 1. Bug复现情况
- [ ] Bug已复现
- [ ] Bug未复现
- [ ] 其他情况

### 2. 关键日志

#### 保存日志 (步骤5)
```
[粘贴日志内容]
```

#### 加载日志 (步骤7)
```
[粘贴日志内容]
```

### 3. UI观察
- 配方2的R1是否显示了配方1的数据？
- 显示了多少个包络线？

### 4. 配置文件检查
- 配方1的R1有多少个包络线？
- 配方2的R1有多少个包络线？
- 两者的数据是否相同？

### 5. 问题分析
- 根据日志，问题可能在哪里？
- 是保存问题还是加载问题？
```

---

## ✨ 总结

### 诊断流程

1. ✅ 启动应用
2. ✅ 复现Bug
3. ✅ 收集日志
4. ✅ 检查配置文件
5. ✅ 分析日志
6. ✅ 定位问题

### 预期结果

- 如果Bug已修复 ✅ - 配方2不会显示配方1的数据
- 如果Bug仍存在 ❌ - 配方2会显示配方1的数据，需要进一步诊断

### 下一步

1. 运行应用并复现Bug
2. 收集日志和配置文件信息
3. 根据诊断报告进行分析
4. 实施修复方案

---

**诊断指南完成**: ✅  
**准备就绪**: ✅  
**状态**: 🔍 等待诊断执行

