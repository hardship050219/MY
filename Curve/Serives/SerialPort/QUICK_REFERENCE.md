# 快速参考卡

## 🚀 快速开始

### 初始化

```csharp
var service = app.IOC.Get<IResistanceCollectionService>();
var result = service.Initialize();
if (!result.IsOk()) return;
```

### 单次读取

```csharp
var result = service.ReadResistance();  // 返回 MΩ
if (result.IsOk())
{
    double value = result.Value;
}
```

### 循环读取（推荐）

```csharp
// 在 5 秒内循环读取，直到成功
var result = service.ReadResistanceWithRetry(maxTimeoutMs: 5000);
if (result.IsOk())
{
    double value = result.Value;  // MΩ
}
```

### 关闭

```csharp
service.Shutdown();
```

## 📊 连接状态

```csharp
// 检查连接
if (service.IsConnected)
{
    Console.WriteLine("✓ 连接正常");
}
else
{
    Console.WriteLine($"✗ 连接异常: {service.LastConnectionError}");
    Console.WriteLine($"  状态: {service.ConnectionStatus}");
}
```

## 🔄 连接状态枚举

| 状态 | 值 | 说明 |
|------|-----|------|
| Disconnected | 0 | 未连接 |
| Connected | 1 | 已连接 |
| Connecting | 2 | 连接中 |
| Failed | 3 | 连接失败 |
| Reconnecting | 4 | 重连中 |

## 📈 循环读取参数

| 参数 | 默认值 | 范围 | 说明 |
|------|--------|------|------|
| maxTimeoutMs | 5000 | 1000-30000 | 最大超时时间（毫秒） |

### 推荐值

- **快速**: 2000ms
- **正常**: 5000ms
- **容错**: 10000ms

## 🎯 常见场景

### 场景 1: UI 交互（快速响应）

```csharp
var result = service.ReadResistanceWithRetry(maxTimeoutMs: 2000);
if (result.IsOk())
{
    // 显示结果
}
else
{
    // 显示错误
}
```

### 场景 2: 后台采集（容错）

```csharp
var result = service.ReadResistanceWithRetry(maxTimeoutMs: 5000);
if (result.IsOk())
{
    // 保存结果
}
else
{
    // 记录错误
}
```

### 场景 3: 生产测试（严格）

```csharp
var result = service.ReadResistanceWithRetry(maxTimeoutMs: 10000);
if (result.IsOk())
{
    // 验证结果
}
else
{
    // 测试失败
}
```

### 场景 4: PLC 集成

```csharp
if (readResult.Content.Equals(1))
{
    var resReadResult = _resistanceCollectionService
        .ReadResistanceWithRetry(maxTimeoutMs: 3000);
    
    double resValue = resReadResult.IsOk() ? resReadResult.Value : 0;
    
    await Plc.WriteAsync(PlcAddress.EleResValue, resValue);
    await Plc.WriteAsync(PlcAddress.EleTriggerSignal, 0);
    await Plc.WriteAsync(PlcAddress.EleTriggerReset, 1);
}
```

## 🔍 错误处理

### 基础错误处理

```csharp
var result = service.ReadResistanceWithRetry();

if (!result.IsOk())
{
    Console.WriteLine($"错误: {result.Message}");
}
```

### 详细错误处理

```csharp
var result = service.ReadResistanceWithRetry();

if (result.IsOk())
{
    Console.WriteLine($"成功: {result.Value:F6} MΩ");
}
else if (service.ConnectionStatus == ConnectionStatus.Failed)
{
    Console.WriteLine($"连接失败: {service.LastConnectionError}");
    // 重新初始化
    service.Shutdown();
    service.Initialize();
}
else
{
    Console.WriteLine($"读取失败: {result.Message}");
}
```

## 📋 属性速查

```csharp
// 初始化状态
bool initialized = service.IsInitialized;

// 连接状态
bool connected = service.IsConnected;
ConnectionStatus status = service.ConnectionStatus;
string? error = service.LastConnectionError;

// 读取结果
double lastValue = service.LastResistanceValue;
DateTime lastTime = service.LastReadTime;
```

## 🔧 配置修改

### 修改串口号

编辑 `Program.cs`:
```csharp
portName: "COM4",  // 改为需要的串口号
```

### 修改波特率

```csharp
baudRate: 9600,  // 改为需要的波特率
```

### 修改重连延迟

编辑 `ResistanceCollectionService.cs`:
```csharp
private readonly int _reconnectDelayMs = 1000;  // 改为需要的延迟
```

### 修改最大失败次数

```csharp
private readonly int _maxConnectionFailures = 3;  // 改为需要的次数
```

## 📊 日志级别

| 级别 | 说明 | 示例 |
|------|------|------|
| Info | 重要操作 | 初始化成功、读取成功 |
| Debug | 详细信息 | 发送命令、接收数据 |
| Warn | 警告 | 已初始化、重连中 |
| Error | 错误 | 连接失败、读取失败 |

## 🎯 方法速查

### 初始化和关闭

```csharp
Result Initialize()           // 初始化服务
Result Shutdown()             // 关闭服务
```

### 单次读取

```csharp
Result<double> ReadResistance()      // 读取 MΩ
Result<double> ReadResistanceOhm()   // 读取 Ω
```

### 循环读取

```csharp
Result<double> ReadResistanceWithRetry(int maxTimeoutMs = 5000)
Result<double> ReadResistanceOhmWithRetry(int maxTimeoutMs = 5000)
```

## 💡 提示

### 提示 1: 使用循环读取提高成功率

```csharp
// ❌ 不推荐：单次读取可能失败
var result = service.ReadResistance();

// ✅ 推荐：循环读取更可靠
var result = service.ReadResistanceWithRetry();
```

### 提示 2: 检查连接状态

```csharp
// ❌ 不推荐：直接读取
var result = service.ReadResistance();

// ✅ 推荐：先检查连接
if (service.IsConnected)
{
    var result = service.ReadResistance();
}
```

### 提示 3: 合理设置超时时间

```csharp
// ❌ 不推荐：超时时间过短
var result = service.ReadResistanceWithRetry(maxTimeoutMs: 500);

// ✅ 推荐：根据场景设置
var result = service.ReadResistanceWithRetry(maxTimeoutMs: 5000);
```

### 提示 4: 处理连接失败

```csharp
// ❌ 不推荐：忽略连接错误
var result = service.ReadResistance();

// ✅ 推荐：检查并处理
if (!service.IsConnected)
{
    service.Shutdown();
    service.Initialize();
}
```

## 🚨 常见错误

### 错误 1: 未初始化就读取

```csharp
// ❌ 错误
var result = service.ReadResistance();

// ✅ 正确
service.Initialize();
var result = service.ReadResistance();
```

### 错误 2: 忽略初始化结果

```csharp
// ❌ 错误
service.Initialize();
var result = service.ReadResistance();

// ✅ 正确
var initResult = service.Initialize();
if (!initResult.IsOk()) return;
var result = service.ReadResistance();
```

### 错误 3: 超时时间设置不当

```csharp
// ❌ 错误：太短
var result = service.ReadResistanceWithRetry(maxTimeoutMs: 100);

// ✅ 正确
var result = service.ReadResistanceWithRetry(maxTimeoutMs: 5000);
```

### 错误 4: 未处理连接失败

```csharp
// ❌ 错误
var result = service.ReadResistance();
double value = result.Value;  // 可能崩溃

// ✅ 正确
var result = service.ReadResistance();
if (result.IsOk())
{
    double value = result.Value;
}
```

## 📞 获取帮助

- **完整文档**: 查看 `README.md`
- **快速开始**: 查看 `QUICK_START.md`
- **增强指南**: 查看 `ENHANCEMENT_GUIDE.md`
- **架构图**: 查看 `ARCHITECTURE_DIAGRAM.md`

## 🎉 总结

| 功能 | 方法 | 说明 |
|------|------|------|
| 初始化 | Initialize() | 打开串口 |
| 关闭 | Shutdown() | 关闭串口 |
| 单次读取 | ReadResistance() | 读取一次 |
| 循环读取 | ReadResistanceWithRetry() | 循环读取（推荐） |
| 检查连接 | IsConnected | 检查连接状态 |
| 获取错误 | LastConnectionError | 获取错误信息 |

---

**快速参考卡** | 版本 2.0 | 2026-01-15
