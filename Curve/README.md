# 压机曲线数据采集与分析系统

## 项目概述

压机曲线数据采集与分析系统是一个基于 Avalonia UI 框架开发的工业自动化数据采集、分析和可视化平台。该系统专门用于压机生产过程中的曲线数据采集、实时监控、质量分析和报表生成。

## 技术架构

### 核心技术栈
- **UI框架**: Avalonia 11.3.2 (跨平台 .NET UI框架)
- **开发语言**: C# (.NET 8.0)
- **MVVM模式**: CommunityToolkit.Mvvm 8.4.0
- **数据库**: SQLite (通过 SqlSugarCore 5.1.4)
- **图表库**: ScottPlot.Avalonia 5.0.55
- **Excel导出**: ClosedXML 0.105.0
- **PLC通信**: HslCommunication (工业通信库)

### 项目结构
```
Curve/
├── Views/                    # 视图层
│   ├── Curves/              # 曲线相关页面
│   │   ├── Model/           # 数据模型
│   │   ├── CustomCtrl/      # 自定义控件
│   │   ├── IService/        # 服务接口
│   │   └── Data/            # 数据文件
│   ├── Controls/            # 通用控件
│   └── MainView.axaml       # 主界面
├── ViewModels/              # 视图模型层
├── Models/                  # 数据模型
├── Services/                # 业务服务层
├── Config/                  # 配置文件
├── Algorithm/               # 算法模块
├── PLCCommunication/        # PLC通信模块
├── BartenderPrint/          # 标签打印模块
└── Assets/                  # 资源文件
```

## 主要功能模块

### 1. 数据采集模块
- **实时数据采集**: 通过PLC通信实时采集压机运行数据
- **多设备支持**: 支持单头、双头、三头、四头压机配置
- **数据存储**: 自动存储到SQLite数据库
- **异常处理**: 完善的通信异常处理和重连机制

### 2. 曲线显示与分析
- **实时曲线**: 使用ScottPlot显示实时压机曲线
- **历史曲线**: 支持历史数据查询和曲线回放
- **曲线对比**: 支持多条曲线叠加对比分析
- **包络线分析**: 自动计算和显示曲线包络线
- **质量判断**: 基于曲线特征进行产品质量判断

### 3. 数据查询与统计
- **条件查询**: 支持按时间、产品类型、SN码等条件查询
- **分页显示**: 现代化的分页控件，支持大数据量显示
- **数据导出**: 支持Excel格式数据导出
- **统计分析**: 产量统计、良品率分析等

### 4. 系统配置
- **PLC配置**: 支持多种PLC型号配置
- **产品参数**: 可配置不同产品的工艺参数
- **打印模板**: 支持Bartender标签打印
- **用户权限**: 多级用户权限管理

## 核心特性

### 现代化UI设计
- 采用Avalonia Fluent主题
- 响应式布局设计
- 自定义控件库
- 统一的视觉风格

### 高性能数据处理
- 异步数据采集
- 内存优化的大数据量处理
- 分页加载机制
- 实时数据缓存

### 工业级可靠性
- 完善的异常处理机制
- 自动重连功能
- 数据备份机制
- 日志记录系统

### 扩展性设计
- 模块化架构
- 插件化设计
- 配置驱动
- 多设备支持

## 开发环境要求

### 系统要求
- Windows 10/11 (x64)
- .NET 8.0 Runtime
- 至少4GB内存
- 1GB可用磁盘空间

### 开发工具
- Visual Studio 2022 或 VS Code
- .NET 8.0 SDK
- Avalonia UI 扩展

## 快速开始

### 1. 环境准备
```bash
# 安装.NET 8.0 SDK
# 克隆项目代码
git clone [项目地址]
cd Curve
```

### 2. 编译运行
```bash
# 还原NuGet包
dotnet restore

# 编译项目
dotnet build

# 运行应用
dotnet run
```

### 3. 配置PLC连接
1. 打开系统配置界面
2. 配置PLC IP地址和端口
3. 设置通信参数
4. 测试连接

### 4. 配置产品参数
1. 进入产品配置界面
2. 设置产品类型和参数
3. 配置曲线判断标准
4. 保存配置

## 部署说明

### 发布应用
```bash
# 发布单文件应用
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# 发布目录: bin/Release/net8.0/win-x64/publish/
```

### 安装部署
1. 复制发布文件到目标机器
2. 确保目标机器已安装.NET 8.0 Runtime
3. 配置PLC网络连接
4. 运行应用程序

## 开发指南

### 添加新功能
1. 在Views目录下创建新的页面
2. 在ViewModels目录下创建对应的ViewModel
3. 在Services目录下添加业务逻辑
4. 更新路由配置

### 自定义控件开发
1. 继承UserControl基类
2. 实现必要的接口
3. 添加样式和模板
4. 注册到控件库

### 数据库操作
```csharp
// 使用SqlSugar进行数据库操作
var db = new SqlSugarClient(connectionString);
var records = await db.Queryable<CurveRecord>()
    .Where(r => r.Time >= startTime && r.Time <= endTime)
    .ToListAsync();
```

## 常见问题

### Q: 如何修改PLC通信参数？
A: 在Config/AppConfig.cs中修改PLC配置参数，或通过系统配置界面进行修改。

### Q: 如何添加新的产品类型？
A: 在Models/Formula.cs中添加新的产品配置，并在界面中配置相应的参数。

### Q: 如何自定义曲线显示样式？
A: 修改Views/Curves/CustomCtrl/中的自定义控件，或调整ScottPlot的样式配置。

### Q: 如何导出自定义格式的数据？
A: 在Services目录下实现IExcelExportService接口，或修改现有的导出逻辑。

## 版本历史

### v1.0.0 (当前版本)
- 基础数据采集功能
- 实时曲线显示
- 历史数据查询
- Excel数据导出
- 基础配置管理

### 计划功能
- 云端数据同步
- 移动端应用
- 高级数据分析
- 机器学习集成
- 多语言支持

## 贡献指南

1. Fork 项目
2. 创建功能分支
3. 提交更改
4. 推送到分支
5. 创建 Pull Request

## 许可证

本项目采用 MIT 许可证 - 查看 [LICENSE](LICENSE) 文件了解详情。

## 联系方式

- 项目维护者: [维护者姓名]
- 邮箱: [邮箱地址]
- 技术支持: [技术支持联系方式]

---

*最后更新时间: 2025年08月* 