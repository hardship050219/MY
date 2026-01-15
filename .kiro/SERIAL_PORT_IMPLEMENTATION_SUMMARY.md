# 串口通讯与电阻采集服务实现总结

## 项目概述

已成功为曲线采集项目实现了完整的串口通讯和电阻采集功能。该实现遵循项目的架构模式，使用依赖注入和分层设计。

## 实现架构

### 层次结构

```
表现层 (UI)
    ↓
业务层 (BasePlcService)
    ↓
电阻采集层 (ResistanceCollectionService)
    ↓
串口通讯层 (SerialPortService)
    ↓
硬件 (Serial Port Device)
```

### 设计模式

- **依赖注入**: 所有服务通过 IoC 容器注入
- **接口隔离**: 使用接口定义服务契约
- **单一职责**: 每个服务只负责一个功能
- **结果模式**: 使用 `Result<T>` 处理操作结果

## 核心组件

### 1. SerialPortService (串口通讯)

**文件**: `Curve/Serives/SerialPort/SerialPortService.cs`

**功能**:
- 打开/关闭串口
- 发送/接收数据
- 缓冲区管理
- 错误处理和日志记录

**配置参数**:
- 串口号: COM4
- 波特率: 9600
- 数据位: 8
- 停止位: 1
- 奇偶校验: None
- 握手协议: None
- RTS/DTR: 启用

### 2. ResistanceCollectionService (电阻采集)

**文件**: `Curve/Serives/SerialPort/ResistanceCollectionService.cs`

**功能**:
- 初始化/关闭服务
- 读取电阻值（MΩ 或 Ω）
- 数据解析和单位转换
- 状态跟踪

**工作流程**:
1. 清空缓冲区
2. 发送命令: `:MEAS:RES?\r\n`
3. 等待响应: 500ms
4. 接收数据: 超时 2000ms
5. 解析科学计数法
6. 单位转换: Ω → MΩ
7. 返回结果

### 3. BasePlcService (业务层集成)

**文件**: `Curve/Serives/Base/BasePlcService.cs`

**集成点**:
- 注入 `IResistanceCollectionService`
- 在电测触发时调用电阻采集
- 将采集结果写入 PLC

**代码位置**: 第 78 行附近

```csharp
if (readResult.Content.Equals(1))
{
    Logger.Debug("收到电测测试触发信号");
    
    var resReadResult = _resistanceCollectionService.ReadResistance();
    double resValue = 0;
    
    if (resReadResult.IsOk())
    {
        resValue = resReadResult.Value;
        Logger.Info($"电阻采集成功: {resValue:F6} MΩ");
    }
    else
    {
        Logger.Error($"电阻采集失败: {resReadResult.Message}");
    }
    
    await Plc.WriteAsync(PlcAddress.EleResValue, resValue);
    await Plc.WriteAsync(PlcAddress.EleTriggerSignal, 0);
    await Plc.WriteAsync(PlcAddress.EleTriggerReset, 1);
}
```

## 文件清单

### 新增文件

| 文件 | 描述 |
|------|------|
| `Curve/Serives/SerialPort/ISerialPortService.cs` | 串口服务接口 |
| `Curve/Serives/SerialPort/SerialPortService.cs` | 串口服务实现 |
| `Curve/Serives/SerialPort/IResistanceCollectionService.cs` | 电阻采集接口 |
| `Curve/Serives/SerialPort/ResistanceCollectionService.cs` | 电阻采集实现 |
| `Curve/Serives/SerialPort/README.md` | 完整文档 |
| `Curve/Serives/SerialPort/QUICK_START.md` | 快速开始指南 |

### 修改文件

| 文件 | 修改内容 |
|------|---------|
| `Curve/Program.cs` | 添加服务注册 |
| `Curve/Serives/Base/BasePlcService.cs` | 注入和使用电阻采集服务 |

## 依赖注入配置

在 `Program.cs` 中配置:

```csharp
// 注册串口通讯服务
app.IOC.AddSingleton<ISerialPortService>(initializer: (ioc, service) =>
{
    return new SerialPortService(
        portName: "COM4",
        baudRate: 9600,
        dataBits: 8,
        stopBits: System.IO.Ports.StopBits.One,
        parity: System.IO.Ports.Parity.None,
        handshake: System.IO.Ports.Handshake.None,
        rtsEnable: true,
        dtrEnable: true,
        readTimeout: 2000,
        writeTimeout: 2000,
        logger: ioc.Get<AppLogger>()
    );
});

// 注册电阻采集服务
app.IOC.AddSingleton<IResistanceCollectionService>(initializer: (ioc, service) =>
{
    return new ResistanceCollectionService(
        serialPortService: ioc.Get<ISerialPortService>(),
        logger: ioc.Get<AppLogger>()
    );
});
```

## 使用示例

### 基础使用

```csharp
// 获取服务
var resistanceService = app.IOC.Get<IResistanceCollectionService>();

// 初始化
var initResult = resistanceService.Initialize();
if (!initResult.IsOk())
{
    Console.WriteLine($"初始化失败: {initResult.Message}");
    return;
}

// 读取电阻值
var readResult = resistanceService.ReadResistance();
if (readResult.IsOk())
{
    double value = readResult.Value; // MΩ
    Console.WriteLine($"电阻值: {value:F6} MΩ");
}
else
{
    Console.WriteLine($"读取失败: {readResult.Message}");
}

// 关闭
resistanceService.Shutdown();
```

### 在其他服务中注入

```csharp
public class MyService
{
    private readonly IResistanceCollectionService _resistanceService;
    
    public MyService(IResistanceCollectionService resistanceService)
    {
        _resistanceService = resistanceService;
    }
    
    public async Task DoSomething()
    {
        var result = _resistanceService.ReadResistance();
        if (result.IsOk())
        {
            // 处理结果
        }
    }
}
```

## 错误处理

所有操作返回 `Result<T>` 类型:

```csharp
var result = _resistanceService.ReadResistance();

// 检查成功
if (result.IsOk())
{
    double value = result.Value;
}

// 获取错误信息
if (!result.IsOk())
{
    string error = result.Message;
}
```

## 日志记录

所有操作都有详细的日志:

- **Info**: 重要操作（初始化、读取成功）
- **Debug**: 详细信息（命令、数据）
- **Warn**: 警告（超时）
- **Error**: 错误（失败）

## 配置修改

### 修改串口号

编辑 `Program.cs`:
```csharp
portName: "COM4",  // 改为需要的串口号
```

### 修改波特率

```csharp
baudRate: 9600,  // 改为需要的波特率
```

### 修改测量命令

编辑 `ResistanceCollectionService.cs`:
```csharp
private readonly string _measureCommand = ":MEAS:RES?\r\n";  // 修改命令
```

## 扩展建议

### 1. 支持多个串口设备

```csharp
// 创建工厂类
public class SerialPortServiceFactory
{
    public ISerialPortService CreateResistanceService() => 
        new SerialPortService("COM4", 9600, ...);
    
    public ISerialPortService CreateHeightService() => 
        new SerialPortService("COM5", 9600, ...);
}
```

### 2. 添加重试机制

```csharp
public Result<double> ReadResistanceWithRetry(int maxRetries = 3)
{
    for (int i = 0; i < maxRetries; i++)
    {
        var result = ReadResistance();
        if (result.IsOk()) return result;
        Thread.Sleep(100 * (i + 1));
    }
    return Result.Err<double>("重试失败");
}
```

### 3. 添加数据验证

```csharp
private bool IsValidResistance(double value)
{
    return value >= 0 && value <= 1000; // MΩ
}
```

### 4. 异步操作

```csharp
public async Task<Result<double>> ReadResistanceAsync()
{
    return await Task.Run(() => ReadResistance());
}
```

## 测试清单

- [ ] 验证串口连接
- [ ] 测试电阻采集
- [ ] 验证数据解析
- [ ] 测试错误处理
- [ ] 验证日志输出
- [ ] 测试 PLC 集成
- [ ] 验证单位转换

## 项目结构

```
Curve/
├── Serives/
│   ├── Base/
│   │   └── BasePlcService.cs (已修改)
│   └── SerialPort/ (新增)
│       ├── ISerialPortService.cs
│       ├── SerialPortService.cs
│       ├── IResistanceCollectionService.cs
│       ├── ResistanceCollectionService.cs
│       ├── README.md
│       └── QUICK_START.md
└── Program.cs (已修改)
```

## 编译状态

✅ 所有文件编译无错误
✅ 所有接口正确实现
✅ 依赖注入配置完成
✅ 业务层集成完成

## 下一步

1. **硬件验证**
   - 连接电阻测量仪到 COM4
   - 验证波特率和参数

2. **功能测试**
   - 启动应用
   - 查看日志输出
   - 验证电阻采集

3. **性能优化**
   - 添加缓存机制
   - 实现异步操作
   - 优化响应时间

4. **功能扩展**
   - 支持多个设备
   - 添加数据验证
   - 实现重试机制

## 文档

- **README.md**: 完整的技术文档
- **QUICK_START.md**: 快速开始指南
- **本文件**: 实现总结

## 联系方式

如有问题，请参考文档或查看日志输出。
