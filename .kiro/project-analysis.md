# 压机曲线数据采集与分析系统 - 项目分析

**项目名称**: CurveCollect.APP (压机曲线数据采集与分析系统)  
**技术栈**: C# .NET 8.0 + Avalonia 11.3.2  
**平台**: Windows x64  
**分析日期**: 2025年1月12日

---

## 一、项目概述

这是一个工业自动化数据采集和分析平台，专门用于压机生产过程中的：
- 实时曲线数据采集
- 质量分析和判断
- 历史数据查询和统计
- 报表生成和数据导出

---

## 二、技术架构

### 核心技术栈
| 组件 | 版本 | 用途 |
|------|------|------|
| Avalonia | 11.3.2 | 跨平台UI框架 |
| .NET | 8.0 | 运行时 |
| CommunityToolkit.Mvvm | 8.4.0 | MVVM框架 |
| SqlSugarCore | 5.1.4 | ORM数据库访问 |
| ScottPlot.Avalonia | 5.0.55 | 曲线图表显示 |
| ClosedXML | 0.105.0 | Excel导出 |
| HslCommunication | - | PLC工业通信 |
| NLog | 5.5.0 | 日志记录 |

### 架构模式
- **MVVM模式**: 视图-视图模型-模型分离
- **依赖注入**: 使用IOC容器管理依赖
- **工厂模式**: 动态注册设备和PLC服务
- **服务定位器**: 集中式服务管理

---

## 三、项目结构详解

```
Curve/
├── Program.cs                          # 应用入口，IOC配置，单例管理
├── AppCore.cs                          # 应用核心，数据库初始化
├── App.axaml(.cs)                      # Avalonia应用定义
│
├── Views/                              # 视图层（UI界面）
│   ├── Internal/                       # 内部框架视图
│   │   ├── MainWindow.axaml            # 主窗口
│   │   ├── MainView.axaml              # 主视图容器
│   │   ├── SplashWindow.axaml          # 启动画面
│   │   ├── MenuView.axaml              # 菜单栏
│   │   └── TitleBar*.axaml             # 标题栏
│   │
│   ├── Curves/                         # 曲线显示模块（核心功能）
│   │   ├── *MainPage.axaml             # 各类型压机主页面
│   │   │   ├── OneHeadMainPage         # 单头压机
│   │   │   ├── TwoHeadMainPage         # 双头压机
│   │   │   ├── ThreeHeadMainPage       # 三头压机
│   │   │   ├── FourHeadMainPage        # 四头压机
│   │   │   └── SixHeadMainPage         # 六头压机
│   │   ├── CurveRecordQueryPage.axaml  # 历史曲线查询
│   │   ├── CurveEnvelopePage.axaml     # 包络线分析
│   │   ├── CurveJudgePage.axaml        # 质量判断
│   │   │
│   │   ├── CustomCtrl/                 # 自定义控件
│   │   │   ├── YieldCtrl.axaml         # 产量显示控件
│   │   │   ├── DeviceStateCtrl.axaml   # 设备状态控件
│   │   │   ├── LogCtrl.axaml           # 日志显示控件
│   │   │   ├── ModelSelector.axaml     # 模型选择器
│   │   │   └── InputSelectorControl    # 输入选择器
│   │   │
│   │   ├── Model/                      # 数据模型
│   │   │   └── CurveRecord.cs          # 曲线记录模型
│   │   │
│   │   ├── IService/                   # 服务接口定义
│   │   ├── helper/                     # 辅助工具类
│   │   ├── Data/                       # 数据文件
│   │   └── *ViewModel.cs               # 各页面的ViewModel
│   │
│   ├── Controls/                       # 通用控件
│   │   ├── MaximizablePlotControl      # 可最大化的图表控件
│   │   ├── PaginationControl           # 分页控件
│   │   ├── PlotPopupWindow             # 图表弹窗
│   │   └── SimplePlotPopup             # 简单图表弹窗
│   │
│   ├── Config/                         # 配置相关视图
│   │   ├── MarkPrintFormulaView        # 标记打印配置
│   │   ├── SerialNumberEditDialog      # 序列号编辑
│   │   └── FormulaSaveAsOtherDialog    # 配方保存对话框
│   │
│   ├── PLCIO/                          # PLC IO数据显示
│   │   └── IODataPage.axaml            # IO数据页面
│   │
│   ├── Printer/                        # 打印配置
│   │   └── PrintConfigView.axaml       # 打印配置视图
│   │
│   ├── SystemConfig/                   # 系统配置
│   │   └── SystemConfigPage.axaml      # 系统配置页面
│   │
│   ├── Dialogs/                        # 对话框
│   │   ├── ConfirmDialog.axaml         # 确认对话框
│   │   └── MessageBoxService.cs        # 消息框服务
│   │
│   └── ViewModelBase.cs                # ViewModel基类
│
├── ViewModels/                         # 视图模型层
│   ├── MainWindowViewModel.cs          # 主窗口ViewModel
│   ├── Docks/                          # 停靠窗口ViewModel
│   ├── Documents/                      # 文档ViewModel
│   └── Tools/                          # 工具ViewModel
│
├── Models/                             # 数据模型
│   ├── Formula.cs                      # 配方模型
│   ├── PrintRecipe.cs                  # 打印配方
│   ├── PrintParameter.cs               # 打印参数
│   ├── KeyValueStorageItem.cs          # 键值存储项
│   │
│   ├── Config/                         # 配置模型
│   │   ├── AppConfig.cs                # 应用配置
│   │   ├── ScreenshotConfig.cs         # 截图配置
│   │   ├── KeyenceMarkPrinterConfig    # 基恩士打印机配置
│   │   └── SerialPortCodeScannerConfig # 串口扫码枪配置
│   │
│   ├── Enums/                          # 枚举定义
│   │   └── HeadType.cs                 # 压头类型枚举
│   │
│   └── Plc/                            # PLC相关模型
│       ├── PlcAddress.cs               # PLC地址定义
│       ├── PLCAddrManager.cs           # PLC地址管理器
│       ├── CommonEnums.cs              # 通用枚举
│       ├── 4Head/                      # 四头压机PLC地址
│       ├── 6Head/                      # 六头压机PLC地址
│       └── ForUI/                      # UI用PLC数据
│
├── Services/                           # 业务服务层
│   ├── AppService.cs                   # 应用主服务
│   ├── FormulaService.cs               # 配方服务
│   ├── ProductService.cs               # 产品服务
│   ├── PrintService.cs                 # 打印服务
│   ├── ScreenshotService.cs            # 截图服务
│   ├── MarkPrintCodeGenerator.cs       # 标记打印代码生成
│   │
│   ├── Base/                           # 基础服务
│   │   ├── BaseDeviceService.cs        # 设备服务基类
│   │   ├── BasePlcService.cs           # PLC服务基类
│   │   ├── IDeviceService.cs           # 设备服务接口
│   │   ├── IBasePlcService.cs          # PLC服务接口
│   │   └── IProcessSignal.cs           # 流程信号接口
│   │
│   ├── MianService/                    # 主要设备服务
│   │   ├── OneHeadDeviceService        # 单头设备服务
│   │   ├── TwoHeadDeviceService        # 双头设备服务
│   │   ├── ThreeHeadDeviceService      # 三头设备服务
│   │   ├── FourHeadDeviceService       # 四头设备服务
│   │   ├── SixHeadPlcIOService         # 六头IO服务
│   │   ├── FourHeadPlcIOService        # 四头IO服务
│   │   ├── PlcIOServiceFactory.cs      # PLC IO服务工厂
│   │   └── Base/                       # 基础服务
│   │
│   ├── DeviceServiceFactory.cs         # 设备服务工厂
│   ├── PlcServiceFactory.cs            # PLC服务工厂
│   ├── FourHeadPlcService.cs           # 四头PLC服务
│   ├── SixHeadPlcService.cs            # 六头PLC服务
│   ├── PlcServiceUdpBase.cs            # UDP通信基类
│   ├── OPStationServiceBase.cs         # OP站服务基类
│   ├── KeyValueStorage.cs              # 键值存储服务
│   └── BartenderPrint/                 # Bartender打印
│       └── PrinterApp.cs               # 打印应用
│
├── Config/                             # 配置文件
│   ├── AppConfig.cs                    # 应用配置
│   ├── KeyenceMarkPrinterConfig.cs     # 基恩士打印机配置
│   ├── SerialPortCodeScannerConfig.cs  # 串口扫码枪配置
│   └── OPStationAppConfigBase.cs       # OP站配置基类
│
├── Extensions/                         # 扩展方法
│   ├── IOCExtensions.cs                # IOC扩展
│   ├── LoggerExtensions.cs             # 日志扩展
│   ├── ResultExtensions.cs             # 结果扩展
│   ├── SqliteDatabaseExtensions.cs     # 数据库扩展
│   ├── ExpressionExtensions.cs         # 表达式扩展
│   └── WindowExtions.cs                # 窗口扩展
│
├── Tools/                              # 工具类
│   ├── ViewLocator.cs                  # 视图定位器
│   ├── InjectView.cs                   # 视图注入
│   ├── ObservableDictionary.cs         # 可观察字典
│   ├── UiEvents.cs                     # UI事件
│   ├── IDropTarget.cs                  # 拖放目标接口
│   │
│   ├── TextTemplate/                   # 文本模板
│   │   ├── TextTemplate.cs             # 模板引擎
│   │   ├── TextToken.cs                # 模板令牌
│   │   ├── ITextToken.cs               # 令牌接口
│   │   └── TextTemplateTest.cs         # 模板测试
│   │
│   └── Converters/                     # 值转换器
│       ├── IconNameConverter           # 图标名称转换
│       ├── IconNameToPathConverter     # 图标路径转换
│       └── TimelineIconConverter       # 时间线图标转换
│
├── Algorithm/                          # 算法模块
│   └── CurveHelper.cs                  # 曲线处理算法
│
├── Converter/                          # 数据转换器
│   ├── SelectedBackgroundConverter     # 选中背景转换
│   └── YieldToPercentageConverter      # 产量百分比转换
│
├── Attribute/                          # 自定义属性
│   └── DataDisplayAttribute.cs         # 数据显示属性
│
├── Utils/                              # 工具类
│   └── ReflectionUtils.cs              # 反射工具
│
├── Assets/                             # 资源文件
│   ├── Icons/                          # 图标
│   ├── Styles/                         # 样式文件
│   ├── Configs/                        # 配置文件
│   │   └── NLog.config                 # 日志配置
│   ├── Formulas/                       # 配方文件（JSON）
│   └── Libs/                           # 第三方库
│
├── Assembly/                           # 外部程序集
│   ├── Semi.Avalonia.*                 # Semi主题库
│   ├── Ursa.*                          # Ursa控件库
│   ├── HslCommunication.dll            # PLC通信库
│   ├── INET.dll                        # INET库
│   ├── ZC.*.dll                        # ZC框架库
│   └── 其他第三方库
│
├── 00DB/                               # 数据库文件
│   └── Curve.db                        # SQLite数据库
│
├── SystemConfig.json                   # 系统配置文件
├── CurveCollect.APP.csproj             # 项目文件
└── README.md                           # 项目文档
```

---

## 四、核心功能模块分析

### 1. 数据采集模块
**位置**: `Services/MianService/`, `Services/Base/`

**职责**:
- 通过PLC通信实时采集压机运行数据
- 支持多种压机配置（1头、2头、3头、4头、6头）
- 异常处理和自动重连

**关键类**:
- `IDeviceService`: 设备服务接口
- `BaseDeviceService`: 设备服务基类
- `*DeviceService`: 具体设备实现（OneHead、TwoHead等）
- `DeviceServiceFactory`: 工厂类，根据配置动态创建服务

### 2. PLC通信模块
**位置**: `Services/`, `Models/Plc/`

**职责**:
- 与PLC建立UDP通信
- 读写PLC寄存器和线圈
- 管理PLC地址映射

**关键类**:
- `IBasePlcService`: PLC服务接口
- `BasePlcService`: PLC服务基类
- `PlcServiceUdpBase`: UDP通信基类
- `*PlcService`: 具体PLC实现
- `PLCAddrManager`: PLC地址管理
- `PlcServiceFactory`: PLC服务工厂

### 3. 曲线显示与分析模块
**位置**: `Views/Curves/`, `Algorithm/`

**职责**:
- 实时显示压机曲线
- 历史曲线查询和回放
- 曲线对比分析
- 包络线计算
- 质量判断

**关键类**:
- `CurveMainPageViewModel`: 主曲线页面ViewModel
- `CurveRecordViewModel`: 历史记录查询ViewModel
- `CurveEnvelopeViewModel`: 包络线分析ViewModel
- `CurveJudgeViewModel`: 质量判断ViewModel
- `CurveHelper`: 曲线处理算法
- `CurveRecord`: 曲线数据模型

### 4. 配置管理模块
**位置**: `Config/`, `Views/SystemConfig/`, `Models/Config/`

**职责**:
- 管理应用配置（PLC地址、端口等）
- 管理产品配方
- 管理打印模板
- 系统参数配置

**关键类**:
- `AppConfig`: 应用配置
- `SystemConfigManager`: 系统配置管理器
- `FormulaService`: 配方服务
- `SystemConfigViewModel`: 配置页面ViewModel

### 5. 打印模块
**位置**: `Services/PrintService.cs`, `BartenderPrint/`

**职责**:
- 生成打印代码
- 调用Bartender打印
- 管理打印模板

**关键类**:
- `PrintService`: 打印服务
- `MarkPrintCodeGenerator`: 标记打印代码生成
- `PrinterApp`: Bartender打印应用

### 6. 数据存储模块
**位置**: `AppCore.cs`, `Services/KeyValueStorage.cs`

**职责**:
- SQLite数据库管理
- 曲线数据持久化
- 键值存储

**关键类**:
- `ISqlSugarClient`: 数据库客户端
- `CurveRecord`: 曲线记录表
- `KeyValueStorage`: 键值存储服务

---

## 五、关键设计模式

### 1. 工厂模式
```csharp
// 根据工作模式动态创建设备服务
app.IOC.RegisterDeviceService(systemConfigModel.WorkMode);
app.IOC.RegisterPlcService(systemConfigModel.WorkMode);
```

### 2. 依赖注入
```csharp
// 通过IOC容器管理所有依赖
app.IOC.AddSingleton<AppService>();
app.IOC.AddSingleton<FormulaService<Formula>>();
```

### 3. MVVM模式
- View: XAML界面定义
- ViewModel: 业务逻辑和状态管理
- Model: 数据模型

### 4. 服务定位器
```csharp
// 集中式服务管理
var service = app.IOC.Get<AppService>();
```

---

## 六、数据流向

```
PLC设备
  ↓
PlcService (UDP通信)
  ↓
DeviceService (数据采集)
  ↓
ViewModel (业务逻辑)
  ↓
View (UI显示)
  ↓
数据库 (持久化)
```

---

## 七、配置文件

### SystemConfig.json
系统配置文件，包含：
- PLC IP地址和端口
- 工作模式（设备类型）
- 其他系统参数

### NLog.config
日志配置文件，定义日志级别和输出位置

### Assets/Formulas/
产品配方文件（JSON格式）

---

## 八、数据库结构

### 主要表
- `CurveRecord`: 曲线记录表
  - 存储采集的曲线数据
  - 包含时间戳、产品信息、曲线数据等

- `KeyValueStorageItem`: 键值存储表
  - 存储系统配置和参数

---

## 九、应用启动流程

1. **单例检查**: 检查是否已有实例运行
2. **IOC配置**: 注册所有服务和视图
3. **数据库初始化**: 创建必要的表
4. **服务启动**: 启动后台服务
5. **UI显示**: 显示主窗口

---

## 十、当前项目状态

### 已实现功能
✅ 多种压机配置支持（1-6头）  
✅ 实时曲线采集和显示  
✅ 历史数据查询  
✅ 包络线分析  
✅ 质量判断  
✅ Excel数据导出  
✅ 系统配置管理  
✅ 打印功能  
✅ 日志记录  

### 可能的优化方向
- 代码结构优化
- 性能优化
- 功能扩展
- 测试覆盖
- 文档完善

---

## 十一、关键文件速查表

| 功能 | 主要文件 |
|------|---------|
| 应用入口 | Program.cs |
| 应用核心 | AppCore.cs |
| 主窗口 | Views/Internal/MainWindow.axaml |
| 曲线显示 | Views/Curves/*MainPage.axaml |
| 数据采集 | Services/MianService/*DeviceService.cs |
| PLC通信 | Services/*PlcService.cs |
| 配置管理 | Config/AppConfig.cs, SystemConfigManager.cs |
| 数据库 | AppCore.cs (OnDatabaseClientCreated) |
| 打印功能 | Services/PrintService.cs |

---

**记录完成** ✓

现在我已经完整了解了项目结构。请告诉我你想要优化或改进的具体问题点，我会帮你分析和制定解决方案。