# SPC控制限配置功能实现任务列表

## 任务概述
本任务列表将SPC控制限配置功能分解为可执行的开发任务,按照从数据模型到UI界面的顺序组织。

---

## 1. 创建SPC配置数据模型

- [ ] 1.1 创建SPCConfig配置类
  - 在`Curve/Views/SystemConfig/`目录下创建`SPCConfig.cs`文件
  - 定义SPC常数属性(A2, D3, D4)
  - 定义三种测量类型的控制限配置属性
  - 设置默认值为SPC标准值
  - _需求: 1.1, 1.3, 1.5_

- [ ] 1.2 创建MeasurementLimitsConfig类
  - 在同一文件中定义`MeasurementLimitsConfig`类
  - 定义XBar图控制限属性(Mode, CL, UCL, LCL)
  - 定义R图控制限属性(Mode, CL, UCL, LCL)
  - 使用可空类型(double?)支持未设置状态
  - _需求: 1.4_

- [ ] 1.3 创建ControlLimitMode枚举
  - 在同一文件中定义`ControlLimitMode`枚举
  - 定义AutoCalculate和ManualSet两个值
  - _需求: 5.1_

- [ ] 1.4 扩展SystemConfigModel
  - 在`SystemConfigModel.cs`中添加`SPCConfig`属性
  - 设置默认值为新的SPCConfig实例
  - _需求: 1.1_

---

## 2. 更新配置管理服务

- [ ] 2.1 测试配置序列化和反序列化
  - 验证SPCConfig能够正确序列化为JSON
  - 验证JSON能够正确反序列化为SPCConfig
  - 测试可空类型的序列化
  - _需求: 1.1, 1.2_

- [ ] 2.2 测试配置文件向后兼容性
  - 测试加载不包含SPCConfig的旧配置文件
  - 验证缺失字段使用默认值
  - _需求: 1.3_

---

## 3. 更新TestDataCollectionService

- [ ] 3.1 添加SPC配置字段和初始化
  - 在`TestDataCollectionService`中添加`_spcConfig`私有字段
  - 在构造函数中从`Global.CurSystemConfig`加载SPC配置
  - _需求: 3.1_

- [ ] 3.2 实现UpdateSPCConfig方法
  - 创建公共方法`UpdateSPCConfig(SPCConfig config)`
  - 更新`_spcConfig`字段
  - 调用`RecalculateAllControlLimits()`
  - _需求: 3.5_

- [ ] 3.3 实现RecalculateAllControlLimits方法
  - 创建私有方法重新计算所有控制限
  - 分别处理电阻、高度、差值三种类型
  - 触发PropertyChanged事件通知UI更新
  - _需求: 3.5, 4.2_

- [ ] 3.4 重构CalculateControlLimits方法支持配置
  - 修改方法签名,添加`MeasurementLimitsConfig`参数
  - 实现XBar图控制限的模式判断逻辑
  - 实现R图控制限的模式判断逻辑
  - 使用配置的SPC常数进行计算
  - _需求: 3.1, 3.2, 3.3, 3.4_

- [ ] 3.5 更新GenerateSPCData方法调用
  - 修改`GenerateSPCData`方法,传递对应的`MeasurementLimitsConfig`
  - 为电阻、高度、差值分别传递正确的配置
  - _需求: 3.4_

---

## 4. 创建配置变更消息机制

- [ ] 4.1 创建SPCConfigChangedMessage类
  - 在`Curve/Models/`目录下创建`SPCConfigChangedMessage.cs`
  - 定义Config属性
  - 实现构造函数
  - _需求: 4.1_

- [ ] 4.2 在NewMainPageViewModel中注册消息监听
  - 在构造函数中注册`SPCConfigChangedMessage`消息
  - 实现`OnSPCConfigChanged`处理方法
  - 调用`_testDataService.UpdateSPCConfig()`
  - 添加日志记录
  - _需求: 4.2, 4.3_

---

## 5. 扩展SystemConfigViewModel

- [ ] 5.1 添加SPC常数配置属性
  - 添加`SpcA2`、`SpcD3`、`SpcD4`三个ObservableProperty
  - 设置默认值为标准SPC常数
  - _需求: 2.4_

- [ ] 5.2 添加电阻控制限配置属性
  - 添加`ResistanceXBarMode`、`ResistanceRMode`属性
  - 添加XBar图控制限属性(CL, UCL, LCL)
  - 添加R图控制限属性(CL, UCL, LCL)
  - 添加计算属性`IsResistanceXBarManual`、`IsResistanceRManual`
  - _需求: 2.3, 5.2, 5.3_

- [ ] 5.3 添加高度控制限配置属性
  - 添加`HeightXBarMode`、`HeightRMode`属性
  - 添加XBar图和R图控制限属性
  - 添加计算属性用于UI绑定
  - _需求: 2.3_

- [ ] 5.4 添加差值控制限配置属性
  - 添加`DifferenceXBarMode`、`DifferenceRMode`属性
  - 添加XBar图和R图控制限属性
  - 添加计算属性用于UI绑定
  - _需求: 2.3_

- [ ] 5.5 更新LoadConfig方法
  - 从配置文件加载SPC常数
  - 加载三种测量类型的控制限配置
  - _需求: 2.1_

- [ ] 5.6 更新SaveConfig方法
  - 创建SPCConfig对象
  - 填充SPC常数和控制限配置
  - 保存到配置文件
  - 发送`SPCConfigChangedMessage`消息
  - _需求: 2.6, 4.1_

- [ ] 5.7 实现ResetSPCConfig命令
  - 创建`ResetSPCConfigCommand`
  - 重置所有SPC配置为默认值
  - 自动保存配置
  - _需求: 7.1, 7.2, 7.3, 7.4_

---

## 6. 实现配置验证逻辑

- [ ] 6.1 添加SPC常数验证
  - 验证A2、D3、D4必须为正数
  - 在属性Changed事件中进行验证
  - 设置验证错误标志
  - _需求: 6.1_

- [ ] 6.2 添加控制限顺序验证
  - 验证UCL >= CL >= LCL
  - 为每个测量类型的XBar和R图分别验证
  - 在属性Changed事件中进行验证
  - _需求: 6.2_

- [ ] 6.3 添加验证错误属性
  - 添加`HasValidationErrors`属性
  - 添加各个字段的错误消息属性
  - 实现`CanSaveConfig`计算属性
  - _需求: 6.3, 6.4_

---

## 7. 创建SPC配置UI界面

- [ ] 7.1 在SystemConfigPage.axaml添加SPC配置选项卡
  - 在TabControl中添加新的TabItem
  - 设置Header为"SPC控制限配置"
  - 创建ScrollViewer容器
  - _需求: 2.1, 2.2_

- [ ] 7.2 创建SPC常数配置区域
  - 添加"SPC常数配置"标题
  - 创建A2、D3、D4三个输入框
  - 绑定到ViewModel属性
  - 添加验证错误提示
  - _需求: 2.4, 6.3_

- [ ] 7.3 创建电阻控制限配置区域
  - 添加"电阻控制限配置"标题
  - 创建XBar图配置区域(模式选择、CL/UCL/LCL输入框)
  - 创建R图配置区域(模式选择、CL/UCL/LCL输入框)
  - 使用IsEnabled绑定实现手动/自动模式切换
  - 添加验证错误提示
  - _需求: 2.3, 5.2, 5.3, 6.3_

- [ ] 7.4 创建高度控制限配置区域
  - 添加"高度控制限配置"标题
  - 创建XBar图和R图配置区域
  - 实现与电阻配置相同的UI结构
  - _需求: 2.3_

- [ ] 7.5 创建差值控制限配置区域
  - 添加"差值控制限配置"标题
  - 创建XBar图和R图配置区域
  - 实现与电阻配置相同的UI结构
  - _需求: 2.3_

- [ ] 7.6 添加操作按钮区域
  - 添加"保存配置"按钮,绑定到SaveConfigCommand
  - 添加"重置为默认值"按钮,绑定到ResetSPCConfigCommand
  - 使用CanExecute绑定实现验证错误时禁用保存按钮
  - _需求: 2.6, 6.4, 7.1_

---

## 8. 测试和验证

- [ ] 8.1 测试配置保存和加载
  - 手动设置各种配置值
  - 保存配置
  - 重启应用
  - 验证配置正确加载
  - _需求: 1.1, 1.2_

- [ ] 8.2 测试自动计算模式
  - 设置为自动计算模式
  - 添加测试数据
  - 验证控制限自动计算正确
  - 验证图表显示正确的控制限线
  - _需求: 3.1, 3.2, 5.2_

- [ ] 8.3 测试手动设置模式
  - 设置为手动设置模式
  - 输入自定义控制限值
  - 保存配置
  - 验证图表使用手动设置的控制限
  - _需求: 3.3, 5.3_

- [ ]* 8.4 测试模式切换
  - 从自动切换到手动
  - 验证输入框启用
  - 从手动切换到自动
  - 验证输入框禁用且控制限重新计算
  - _需求: 5.2, 5.3_

- [ ]* 8.5 测试配置验证
  - 输入负数SPC常数,验证错误提示
  - 输入UCL < CL,验证错误提示
  - 验证保存按钮被禁用
  - _需求: 6.1, 6.2, 6.3, 6.4_

- [ ]* 8.6 测试配置重置
  - 修改配置为非默认值
  - 点击重置按钮
  - 验证所有配置恢复为默认值
  - 验证图表刷新
  - _需求: 7.1, 7.2, 7.3, 7.4_

- [ ] 8.7 测试图表实时刷新
  - 修改SPC配置
  - 保存配置
  - 验证所有图表立即刷新
  - 验证新的控制限线显示正确
  - _需求: 4.1, 4.2, 4.3, 4.4, 4.5_

- [ ]* 8.8 测试三种测量类型独立配置
  - 为电阻、高度、差值设置不同的配置
  - 验证每种类型使用各自的配置
  - 验证图表显示正确
  - _需求: 1.4, 3.4_

---

## 9. 最终检查点

- [ ] 9.1 确保所有测试通过,询问用户是否有问题
  - 确保所有测试通过,询问用户是否有问题

---

## 注意事项

1. **任务执行顺序**: 必须按照任务编号顺序执行,因为后续任务依赖前面任务的成果
2. **测试驱动**: 每完成一个功能模块,立即进行相关测试
3. **代码质量**: 确保代码符合现有项目的编码规范
4. **日志记录**: 在关键操作处添加日志,便于调试
5. **错误处理**: 所有可能出错的地方都要添加try-catch和错误提示
6. **UI线程安全**: 图表刷新必须在UI线程中执行
7. **向后兼容**: 确保旧版本配置文件能够正常加载
