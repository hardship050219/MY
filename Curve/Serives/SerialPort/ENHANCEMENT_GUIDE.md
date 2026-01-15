# 电阻采集服务增强指南

## 📋 更新内容

已为 `ResistanceCollectionService` 添加了两个重要功能：

### 1. 连接状态管理与自动重连机制

#### 新增属性

```csharp
/// <summary>
/// 连接是否正常
/// </summary>
public bool IsConnected { get; }

/// <summary>
/// 获取连接状态
/// </summary>
public ConnectionStatus ConnectionStatus { get; }

/// <summary>
/// 获取最后一次连接错误信息
/// </summary>
public string? LastConnectionError { get; }
```

#### 连接状态枚举

```csharp
public enum ConnectionStatus
{
    Disconnected = 0,    // 未连接
    Connected = 1,       // 已连接
    Connecting = 2,      // 连接中
    Failed = 3,          // 连接失败
    Reconnecting = 4     // 重连中
}
```

#### 自动重连机制

- **自动检测**: 每次读取前自动检查连接状态
- **自动重连**: 连接断开时自动尝试重连
- **重连延迟**: 1000ms 延迟防止频繁重连
- **失败计数**: 记录连接失败次数，超过3次后停止重连
- **错误追踪**: 记录最后一次连接错误信息

#### 工作流程

```
读取请求
    ↓
检查连接状态
    ↓
    ├─ 已连接 → 继续读取
    │
    └─ 未连接 → 检查重连条件
            ↓
            ├─ 满足条件 → 尝试重连
            │           ↓
            │           ├─ 成功 → 继续读取
            │           └─ 失败 → 返回错误
            │
            └─ 不满足条件 → 返回错误
```

### 2. 循环读取与重试机制

#### 新增方法

```csharp
/// <summary>
/// 读取电阻值（单位：MΩ，带循环重试）
/// 在指定的最大超时时间内循环读取，直到成功或超时
/// </summary>
/// <param name="maxTimeoutMs">最大超时时间（毫秒）</param>
public Result<double> ReadResistanceWithRetry(int maxTimeoutMs = 5000)

/// <summary>
/// 读取电阻值（单位：Ω，带循环重试）
/// 在指定的最大超时时间内循环读取，直到成功或超时
/// </summary>
/// <param name="maxTimeoutMs">最大超时时间（毫秒）</param>
public Result<double> ReadResistanceOhmWithRetry(int maxTimeoutMs = 5000)
```

#### 循环读取特性

- **时间限制**: 在指定的最大超时时间内循环读取
- **智能重试**: 每次失败后等待 500ms 再重试
- **动态等待**: 根据剩余时间动态调整等待时间
- **详细日志**: 记录每次尝试的详细信息
- **成功即返回**: 任何一次成功都立即返回结果

#### 工作流程

```
开始循环读取 (maxTimeoutMs = 5000)
    ↓
记录开始时间
    ↓
循环:
    ├─ 尝试读取 (第1次)
    │   ├─ 成功 → 返回结果
    │   └─ 失败 → 继续
    │
    ├─ 等待 500ms
    │
    ├─ 尝试读取 (第2次)
    │   ├─ 成功 → 返回结果
    │   └─ 失败 → 继续
    │
    ├─ 等待 500ms
    │
    ├─ 尝试读取 (第3次)
    │   ├─ 成功 → 返回结果
    │   └─ 失败 → 继续
    │
    └─ ... 直到超时
        ↓
        返回失败 (包含尝试次数)
```

## 🔧 使用示例

### 基础使用（单次读取）

```csharp
var resistanceService = app.IOC.Get<IResistanceCollectionService>();

// 初始化
var initResult = resistanceService.Initialize();
if (!initResult.IsOk()) return;

// 单次读取
var result = resistanceService.ReadResistance();
if (result.IsOk())
{
    double value = result.Value; // MΩ
    Console.WriteLine($"电阻值: {value:F6} MΩ");
}
else
{
    Console.WriteLine($"读取失败: {result.Message}");
}
```

### 循环读取（带重试）

```csharp
// 循环读取，最多等待 5 秒
var result = resistanceService.ReadResistanceWithRetry(maxTimeoutMs: 5000);
if (result.IsOk())
{
    double value = result.Value; // MΩ
    Console.WriteLine($"循环读取成功: {value:F6} MΩ");
}
else
{
    Console.WriteLine($"循环读取失败: {result.Message}");
}
```

### 检查连接状态

```csharp
// 检查连接状态
if (resistanceService.IsConnected)
{
    Console.WriteLine("连接正常");
}
else
{
    Console.WriteLine($"连接异常: {resistanceService.LastConnectionError}");
    Console.WriteLine($"连接状态: {resistanceService.ConnectionStatus}");
}
```

### 在 PLC 服务中使用

```csharp
if (readResult.Content.Equals(1))
{
    Logger.Debug("收到电测测试触发信号");
    
    // 使用循环读取，最多等待 3 秒
    var resReadResult = _resistanceCollectionService.ReadResistanceWithRetry(maxTimeoutMs: 3000);
    double resValue = 0;
    
    if (resReadResult.IsOk())
    {
        resValue = resReadResult.Value;
        Logger.Info($"电阻采集成功: {resValue:F6} MΩ");
    }
    else
    {
        Logger.Error($"电阻采集失败: {resReadResult.Message}");
        // 检查连接状态
        Logger.Error($"连接状态: {_resistanceCollectionService.ConnectionStatus}");
        Logger.Error($"连接错误: {_resistanceCollectionService.LastConnectionError}");
    }
    
    await Plc.WriteAsync(PlcAddress.EleResValue, resValue);
    await Plc.WriteAsync(PlcAddress.EleTriggerSignal, 0);
    await Plc.WriteAsync(PlcAddress.EleTriggerReset, 1);
}
```

## 📊 配置参数

### 连接管理参数

| 参数 | 值 | 说明 |
|------|-----|------|
| _reconnectDelayMs | 1000 | 重连延迟（毫秒） |
| _maxConnectionFailures | 3 | 最大连接失败次数 |

### 循环读取参数

| 参数 | 默认值 | 说明 |
|------|--------|------|
| maxTimeoutMs | 5000 | 最大超时时间（毫秒） |
| 重试间隔 | 500 | 每次重试之间的等待时间（毫秒） |

## 🔍 日志输出示例

### 连接成功

```
[INFO] 电阻采集服务已初始化
[DEBUG] 循环读取电阻值 (尝试 #1)
[DEBUG] 原始数据: 1.234E+06
[INFO] 读取电阻值成功: 1.234E+06 Ω = 1.234000 MΩ
[INFO] 循环读取成功 (尝试 #1): 1.234000 MΩ
```

### 连接失败与重连

```
[ERROR] 发送测量命令失败: 串口未打开
[WARN] 尝试重连串口 (失败次数: 1)
[INFO] 重连成功
[DEBUG] 循环读取电阻值 (尝试 #2)
[INFO] 读取电阻值成功: 1.234E+06 Ω = 1.234000 MΩ
```

### 循环读取失败

```
[DEBUG] 循环读取电阻值 (尝试 #1)
[ERROR] 接收数据失败: 接收超时
[DEBUG] 等待 500ms 后重试...
[DEBUG] 循环读取电阻值 (尝试 #2)
[ERROR] 接收数据失败: 接收超时
[DEBUG] 等待 500ms 后重试...
[DEBUG] 循环读取电阻值 (尝试 #3)
[ERROR] 接收数据失败: 接收超时
[ERROR] 循环读取失败: 在 1500.0ms 内尝试 3 次均失败
```

## 🎯 最佳实践

### 1. 选择合适的超时时间

```csharp
// 快速响应场景（如 UI 交互）
var result = resistanceService.ReadResistanceWithRetry(maxTimeoutMs: 2000);

// 容错场景（如后台采集）
var result = resistanceService.ReadResistanceWithRetry(maxTimeoutMs: 5000);

// 严格场景（如生产测试）
var result = resistanceService.ReadResistanceWithRetry(maxTimeoutMs: 10000);
```

### 2. 检查连接状态

```csharp
// 在循环读取前检查连接
if (!resistanceService.IsConnected)
{
    Logger.Warn($"连接异常: {resistanceService.LastConnectionError}");
    // 可以选择等待或返回错误
}

var result = resistanceService.ReadResistanceWithRetry();
```

### 3. 处理不同的错误情况

```csharp
var result = resistanceService.ReadResistanceWithRetry(maxTimeoutMs: 5000);

if (result.IsOk())
{
    // 成功
    double value = result.Value;
}
else if (resistanceService.ConnectionStatus == ConnectionStatus.Failed)
{
    // 连接失败
    Logger.Error($"连接失败: {resistanceService.LastConnectionError}");
    // 可能需要重新初始化
}
else
{
    // 其他错误
    Logger.Error($"读取失败: {result.Message}");
}
```

### 4. 监控连接状态

```csharp
// 定期检查连接状态
if (resistanceService.IsConnected)
{
    Console.WriteLine("✓ 连接正常");
}
else
{
    Console.WriteLine($"✗ 连接异常 ({resistanceService.ConnectionStatus})");
    Console.WriteLine($"  错误: {resistanceService.LastConnectionError}");
}
```

## 📈 性能考虑

### 循环读取的性能影响

- **最坏情况**: 5000ms 超时 × 500ms 间隔 = 最多 10 次尝试
- **平均情况**: 1-2 次尝试成功
- **CPU 占用**: 低（主要是 Thread.Sleep）
- **内存占用**: 无额外占用

### 优化建议

1. **根据场景调整超时时间**
   - 快速场景: 2000ms
   - 正常场景: 5000ms
   - 容错场景: 10000ms

2. **避免频繁的循环读取**
   - 使用缓存结果
   - 合并多个读取请求

3. **监控连接状态**
   - 定期检查连接
   - 及时发现问题

## 🔧 故障排查

### 问题：连接失败

**症状**: `ConnectionStatus = Failed`

**原因**:
- 串口号不正确
- 设备未连接
- 驱动程序问题

**解决**:
```csharp
Logger.Error($"连接错误: {resistanceService.LastConnectionError}");
// 检查串口号和硬件连接
```

### 问题：循环读取超时

**症状**: 多次尝试都失败

**原因**:
- 仪器响应缓慢
- 波特率不匹配
- 通讯线路问题

**解决**:
```csharp
// 增加超时时间
var result = resistanceService.ReadResistanceWithRetry(maxTimeoutMs: 10000);

// 或检查连接状态
if (!resistanceService.IsConnected)
{
    // 重新初始化
    resistanceService.Shutdown();
    resistanceService.Initialize();
}
```

### 问题：连接失败次数过多

**症状**: `ConnectionStatus = Failed`, 失败次数 >= 3

**原因**:
- 硬件连接不稳定
- 驱动程序问题
- 电源问题

**解决**:
```csharp
// 检查错误信息
Logger.Error($"连接失败: {resistanceService.LastConnectionError}");

// 重新初始化
resistanceService.Shutdown();
Thread.Sleep(2000); // 等待
resistanceService.Initialize();
```

## 📝 API 参考

### 属性

| 属性 | 类型 | 说明 |
|------|------|------|
| IsInitialized | bool | 服务是否已初始化 |
| IsConnected | bool | 连接是否正常 |
| LastResistanceValue | double | 最后一次读取的电阻值（MΩ） |
| LastReadTime | DateTime | 最后一次读取的时间 |
| ConnectionStatus | ConnectionStatus | 连接状态 |
| LastConnectionError | string? | 最后一次连接错误信息 |

### 方法

| 方法 | 返回值 | 说明 |
|------|--------|------|
| Initialize() | Result | 初始化服务 |
| Shutdown() | Result | 关闭服务 |
| ReadResistance() | Result<double> | 单次读取（MΩ） |
| ReadResistanceOhm() | Result<double> | 单次读取（Ω） |
| ReadResistanceWithRetry(int) | Result<double> | 循环读取（MΩ） |
| ReadResistanceOhmWithRetry(int) | Result<double> | 循环读取（Ω） |

## 🎉 总结

新增功能提供了：

✅ **自动连接管理** - 自动检测和重连
✅ **循环读取机制** - 提高读取成功率
✅ **详细状态追踪** - 便于故障排查
✅ **灵活的超时控制** - 适应不同场景
✅ **完整的日志记录** - 便于调试

这些增强使电阻采集服务更加可靠和易用。

---

**更新日期**: 2026-01-15
**版本**: 2.0
**状态**: 完成 ✅
