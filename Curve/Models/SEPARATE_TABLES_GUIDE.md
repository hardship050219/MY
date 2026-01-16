# 独立数据表实现说明

## 概述
实现了两个独立的数据表，用于存储不同设备的测试数据，每个表有独立的产品序号计数器。

## 数据表结构

### 1. ResistanceHeightRecords（电阻+高度测试表）
- **用途**: 存储设备1的电阻和高度测试数据
- **产品序号**: 独立累加（_resistanceHeightCounter）
- **字段**:
  - Id: 主键
  - ProductNumber: 产品序号（独立计数）
  - ProductModel: 产品型号/SN
  - ResistanceValue: 电阻值(MΩ)
  - ResistanceResult: 电阻测试结果
  - HeightValue: 高度值(mm)
  - HeightResult: 高度测试结果
  - OverallResult: 总体结果
  - TestTime: 测试时间
  - CreateTime: 创建时间

### 2. DifferenceRecords（差值测试表）
- **用途**: 存储设备2的差值测试数据
- **产品序号**: 独立累加（_differenceCounter）
- **字段**:
  - Id: 主键
  - ProductNumber: 产品序号（独立计数）
  - ProductModel: 产品型号/SN
  - DifferenceValue: 差值(mm)
  - DifferenceResult: 差值测试结果
  - TestTime: 测试时间
  - CreateTime: 创建时间

## 数据流程

### 设备1（电阻+高度）数据流程
```
PLC → BasePlcService.AddTestData() 
  → TestDataCollectionService.AddTestData()
    → 判断 isResistanceHeight = true
    → _resistanceHeightCounter++
    → SaveToResistanceHeightDatabase()
    → 保存到 ResistanceHeightRecords 表
```

### 设备2（差值）数据流程
```
PLC → BasePlcService.AddTestData() 
  → TestDataCollectionService.AddTestData()
    → 判断 isDifference = true
    → _differenceCounter++
    → SaveToDifferenceDatabase()
    → 保存到 DifferenceRecords 表
```

## 关键修改点

### 1. TestDataCollectionService.cs
- 添加两个独立的计数器：
  - `_resistanceHeightCounter`: 电阻+高度设备计数器
  - `_differenceCounter`: 差值设备计数器
- 修改 `AddTestData()` 方法，根据数据类型选择不同的保存逻辑
- 添加两个独立的保存方法：
  - `SaveToResistanceHeightDatabase()`
  - `SaveToDifferenceDatabase()`
- 修改 `LoadProductCounter()` 从两个表分别加载计数器
- 修改 `LoadHistoryData()` 从两个表分别加载历史数据

### 2. TestData.cs
- 修改 `OverallResult` 计算逻辑，根据数据类型分别计算

### 3. AppCore.cs
- 添加新表的初始化：
  - `InitTables<ResistanceHeightRecord>()`
  - `InitTables<DifferenceRecord>()`

## 数据判断逻辑

```csharp
// 判断是哪个设备的数据
bool isResistanceHeight = data.ResistanceResult > 0 || data.HeightResult > 0;
bool isDifference = data.DifferenceResult > 0;
```

## UI表格显示

- **表格1**: 显示 ResistanceHeightRecords 的数据（电阻+高度）
- **表格2**: 显示 DifferenceRecords 的数据（差值）
- 两个表格的产品序号完全独立，互不影响

## 兼容性

- 保留了原有的 `TestDataRecord` 表，以兼容历史数据
- 新数据将保存到新的独立表中
- 旧数据可以通过数据迁移工具迁移到新表（如需要）

## 测试建议

1. 清空数据库，重新启动程序
2. 触发设备1的电阻+高度测试，观察产品序号从1开始
3. 触发设备2的差值测试，观察产品序号也从1开始
4. 继续交替触发两个设备，确认序号独立累加
5. 检查数据库中两个表的数据是否正确分开存储
