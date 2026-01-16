# 独立数据表实现总结

## 实现完成

已成功实现两个独立的数据表，用于分别存储电阻+高度测试数据和差值测试数据，每个表有独立的产品序号计数器。

## 修改的文件

### 1. 新增文件
- `Curve/Models/ResistanceHeightRecord.cs` - 电阻+高度数据表模型
- `Curve/Models/DifferenceRecord.cs` - 差值数据表模型
- `Curve/Models/SEPARATE_TABLES_GUIDE.md` - 实现说明文档

### 2. 修改的文件
- `Curve/Serives/TestDataCollectionService.cs` - 数据采集服务
  - 添加两个独立计数器：`_resistanceHeightCounter` 和 `_differenceCounter`
  - 修改 `AddTestData()` 方法，根据数据类型分别保存
  - 添加 `SaveToResistanceHeightDatabase()` 和 `SaveToDifferenceDatabase()` 方法
  - 修改 `LoadProductCounter()` 和 `LoadHistoryData()` 方法

- `Curve/Models/TestData.cs` - 测试数据模型
  - 修改 `OverallResult` 计算逻辑，根据设备类型分别计算

- `Curve/AppCore.cs` - 应用核心
  - 添加新表的数据库初始化

- `Curve/Views/Curves/NewMainPageViewModel.cs` - 视图模型
  - 添加调试日志以便追踪数据流

## 数据流程

### 设备1（电阻+高度）
```
PLC → BasePlcService 
  → TestDataCollectionService.AddTestData()
    → 判断 isResistanceHeight = true
    → _resistanceHeightCounter++ (独立计数)
    → SaveToResistanceHeightDatabase()
    → 保存到 ResistanceHeightRecords 表
```

### 设备2（差值）
```
PLC → BasePlcService 
  → TestDataCollectionService.AddTestData()
    → 判断 isDifference = true
    → _differenceCounter++ (独立计数)
    → SaveToDifferenceDatabase()
    → 保存到 DifferenceRecords 表
```

## 关键特性

1. **独立计数器**
   - 电阻+高度设备：`_resistanceHeightCounter`
   - 差值设备：`_differenceCounter`
   - 两个计数器完全独立，互不影响

2. **独立数据表**
   - `ResistanceHeightRecords` - 存储电阻和高度数据
   - `DifferenceRecords` - 存储差值数据
   - 每个表有自己的主键ID和产品序号

3. **自动判断逻辑**
   ```csharp
   bool isResistanceHeight = data.ResistanceResult > 0 || data.HeightResult > 0;
   bool isDifference = data.DifferenceResult > 0;
   ```

4. **UI表格分离**
   - 表格1：显示 `ResistanceHeightRecords` 数据
   - 表格2：显示 `DifferenceRecords` 数据

## 测试步骤

1. **关闭当前运行的程序**
2. **重新编译项目**
   ```bash
   dotnet build Curve/CurveCollect.APP.csproj
   ```
3. **启动程序**
4. **测试设备1（电阻+高度）**
   - 触发PLC电阻+高度测试
   - 观察产品序号从1开始
   - 检查表格1是否显示数据
5. **测试设备2（差值）**
   - 触发PLC差值测试
   - 观察产品序号也从1开始（独立计数）
   - 检查表格2是否显示数据
6. **交替测试**
   - 继续交替触发两个设备
   - 确认两个序号独立累加

## 数据库表结构

### ResistanceHeightRecords
| 字段 | 类型 | 说明 |
|------|------|------|
| Id | int | 主键（自增） |
| ProductNumber | int | 产品序号（独立计数） |
| ProductModel | string | 产品型号/SN |
| ResistanceValue | double | 电阻值(MΩ) |
| ResistanceResult | short | 电阻测试结果 |
| HeightValue | double | 高度值(mm) |
| HeightResult | short | 高度测试结果 |
| OverallResult | short | 总体结果 |
| TestTime | DateTime | 测试时间 |
| CreateTime | DateTime | 创建时间 |

### DifferenceRecords
| 字段 | 类型 | 说明 |
|------|------|------|
| Id | int | 主键（自增） |
| ProductNumber | int | 产品序号（独立计数） |
| ProductModel | string | 产品型号/SN |
| DifferenceValue | double | 差值(mm) |
| DifferenceResult | short | 差值测试结果 |
| TestTime | DateTime | 测试时间 |
| CreateTime | DateTime | 创建时间 |

## 注意事项

1. **编译前关闭程序** - 确保没有进程锁定DLL文件
2. **数据库自动创建** - 首次运行时会自动创建新表
3. **历史数据兼容** - 保留了旧的 `TestDataRecord` 表
4. **调试日志** - 添加了详细的日志输出，便于追踪问题

## 下一步

如果测试中发现问题，请查看日志输出，特别关注：
- `TestDataCollectionService` 的日志
- `NewMainPageViewModel` 的日志
- 数据库中两个新表的数据

所有修改已完成，可以重新编译并测试！
