# SPC控制限实现说明

## 实现概述
已成功在XBar图和R图中添加SPC控制限(CL, UCL, LCL)的显示功能。

## 修改的文件

### 1. `Curve/Models/TestData.cs`
在`SPCData`类中添加了6个控制限字段:
- `XBarCL` - XBar图中心线
- `XBarUCL` - XBar图上控制限
- `XBarLCL` - XBar图下控制限
- `RCL` - R图中心线
- `RUCL` - R图上控制限
- `RLCL` - R图下控制限

### 2. `Curve/Serives/TestDataCollectionService.cs`
添加了`CalculateControlLimits()`方法:
- 使用SPC标准常数(n=5): A2=0.577, D3=0.0, D4=2.114
- 计算XBar图控制限: UCL = X̄̄ + A2×R̄, LCL = X̄̄ - A2×R̄
- 计算R图控制限: UCL = D4×R̄, LCL = D3×R̄
- 自动判断数据点是否超出控制限

### 3. `Curve/Views/Curves/NewMainPageViewModel.cs`
修改了三个图表更新方法,在XBar图和R图中绘制控制限线:
- **CL(中心线)**: 绿色实线 (#00AA00)
- **UCL(上控制限)**: 红色虚线 (#FF0000)
- **LCL(下控制限)**: 红色虚线 (#FF0000)

## 控制限说明

### XBar图控制限
- **CL**: 所有样本组平均值的平均值,代表过程的中心位置
- **UCL/LCL**: 过程正常波动的上下边界,超出则表示过程可能失控

### R图控制限
- **CL**: 所有样本组极差的平均值,代表过程的变异性
- **UCL/LCL**: 极差的正常波动范围,超出则表示过程变异性异常

## 使用效果
- 图表会自动显示三条控制限线
- 可以直观判断过程是否处于统计控制状态
- 符合SPC标准规范
- 支持电阻、高度、差值三种测量类型

## 测试建议
运行程序后,当有足够的测试数据(至少5个样本形成1组)时:
1. 查看XBar图和R图是否显示三条控制限线
2. 验证控制限计算是否正确
3. 观察数据点是否在控制限内
