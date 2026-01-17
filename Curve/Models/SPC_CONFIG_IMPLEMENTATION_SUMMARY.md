# SPC控制限配置功能实现总结

## 功能概述
已成功实现SPC控制限配置功能,允许用户在系统配置界面中自定义SPC控制限参数,并在保存后实时刷新图表。

## 实现的功能

### 1. 配置数据模型
- **SPCConfig**: SPC配置主类,包含SPC常数和三种测量类型的控制限配置
- **MeasurementLimitsConfig**: 单个测量类型的控制限配置(XBar图和R图)
- **ControlLimitMode**: 控制限模式枚举(自动计算/手动设置)

### 2. 配置管理
- 配置持久化到`SystemConfig.json`文件
- 支持向后兼容,缺失字段使用默认值
- 配置加载和保存通过`SystemConfigManager`

### 3. 控制限计算
- **TestDataCollectionService**支持配置驱动的控制限计算
- 自动计算模式:使用SPC常数(A2, D3, D4)和数据自动计算
- 手动设置模式:使用用户指定的控制限值
- 支持三种测量类型(电阻、高度、差值)独立配置

### 4. 配置变更通知
- 使用`SPCConfigChangedMessage`消息机制
- `SystemConfigViewModel`保存配置后发送消息
- `NewMainPageViewModel`监听消息并触发图表刷新
- `TestDataCollectionService`重新计算控制限

### 5. UI界面
- 在系统配置页面添加"SPC控制限配置"选项卡
- **SPC常数配置区域**: 配置A2、D3、D4三个常数
- **三种测量类型配置区域**: 
  - 电阻控制限配置
  - 高度控制限配置
  - 差值控制限配置
- 每个测量类型包含:
  - XBar图控制限(模式、CL、UCL、LCL)
  - R图控制限(模式、CL、UCL、LCL)
- **操作按钮**:
  - 保存配置按钮
  - 重置为默认值按钮

## 使用方法

### 配置SPC常数
1. 打开系统配置界面
2. 切换到"SPC控制限配置"选项卡
3. 在"SPC常数配置"区域修改A2、D3、D4的值
4. 点击"保存配置"

### 配置控制限
1. 选择测量类型(电阻/高度/差值)
2. 选择XBar图或R图
3. 选择模式:
   - **自动计算**: 系统根据数据和SPC常数自动计算控制限
   - **手动设置**: 手动输入CL、UCL、LCL的值
4. 点击"保存配置"

### 重置配置
1. 点击"重置为默认值"按钮
2. 所有配置恢复为SPC标准值
3. 所有模式设置为"自动计算"

## 技术细节

### 配置文件格式
```json
{
  "SPCConfig": {
    "A2": 0.577,
    "D3": 0.0,
    "D4": 2.114,
    "ResistanceLimits": {
      "XBarMode": "AutoCalculate",
      "XBarCL": null,
      "XBarUCL": null,
      "XBarLCL": null,
      "RMode": "AutoCalculate",
      "RCL": null,
      "RUCL": null,
      "RLCL": null
    },
    "HeightLimits": { ... },
    "DifferenceLimits": { ... }
  }
}
```

### 控制限计算公式

**自动计算模式:**
- XBar图:
  - CL = X̄̄ (所有样本组平均值的平均值)
  - UCL = X̄̄ + A2 × R̄
  - LCL = X̄̄ - A2 × R̄
- R图:
  - CL = R̄ (所有样本组极差的平均值)
  - UCL = D4 × R̄
  - LCL = D3 × R̄

**手动设置模式:**
- 直接使用用户输入的CL、UCL、LCL值

### 图表刷新流程
1. 用户修改配置并保存
2. `SystemConfigViewModel.SaveConfig()`发送`SPCConfigChangedMessage`
3. `NewMainPageViewModel`接收消息
4. 调用`TestDataCollectionService.UpdateSPCConfig()`
5. `TestDataCollectionService`重新计算所有控制限
6. 触发`PropertyChanged`事件
7. `NewMainPageViewModel`自动重新绘制图表

## 文件清单

### 新增文件
- `Curve/Views/SystemConfig/SPCConfig.cs` - SPC配置数据模型
- `Curve/Models/SPCConfigChangedMessage.cs` - 配置变更消息

### 修改文件
- `Curve/Views/SystemConfig/SystemConfigModel.cs` - 添加SPCConfig属性
- `Curve/Views/SystemConfig/SystemConfigViewModel.cs` - 添加SPC配置属性和方法
- `Curve/Views/SystemConfig/SystemConfigPage.axaml` - 添加SPC配置UI
- `Curve/Serives/TestDataCollectionService.cs` - 支持配置驱动的控制限计算
- `Curve/Views/Curves/NewMainPageViewModel.cs` - 监听配置变更消息

## 测试建议

1. **配置保存和加载测试**
   - 修改各种配置值
   - 保存配置
   - 重启应用
   - 验证配置正确加载

2. **自动计算模式测试**
   - 设置为自动计算模式
   - 添加测试数据
   - 验证控制限自动计算正确
   - 验证图表显示正确的控制限线

3. **手动设置模式测试**
   - 设置为手动设置模式
   - 输入自定义控制限值
   - 保存配置
   - 验证图表使用手动设置的控制限

4. **模式切换测试**
   - 从自动切换到手动,验证输入框启用
   - 从手动切换到自动,验证输入框禁用且控制限重新计算

5. **配置重置测试**
   - 修改配置为非默认值
   - 点击重置按钮
   - 验证所有配置恢复为默认值
   - 验证图表刷新

6. **图表实时刷新测试**
   - 修改SPC配置
   - 保存配置
   - 验证所有图表立即刷新
   - 验证新的控制限线显示正确

7. **三种测量类型独立配置测试**
   - 为电阻、高度、差值设置不同的配置
   - 验证每种类型使用各自的配置
   - 验证图表显示正确

## 注意事项

1. **配置验证**: 虽然UI使用NumericUpDown控件限制输入范围,但建议在保存前添加额外的验证逻辑
2. **线程安全**: 图表刷新已使用`Dispatcher.UIThread.Post()`确保在UI线程执行
3. **向后兼容**: 旧版本配置文件能够正常加载,缺失的SPCConfig字段使用默认值
4. **性能**: 配置变更时只重新计算控制限,不重新生成SPC数据,性能良好

## 后续优化建议

1. 添加配置验证逻辑(UCL >= CL >= LCL)
2. 添加配置导入导出功能
3. 添加配置历史记录功能
4. 添加配置预览功能(保存前预览效果)
5. 添加更详细的帮助文档和工具提示
