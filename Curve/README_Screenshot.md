# 截图保存功能使用说明

## 功能概述

截图保存功能提供了一个通用的服务，用于在流程结束时自动截取程序界面并按照规范的文件夹结构保存。

## 文件夹结构

截图文件按照以下层级结构保存：

```
根目录/
├── 2024/
│   ├── 10/
│   │   ├── 25/
│   │   │   ├── OK/
│   │   │   │   ├── 产品A_OK_143052_123.png
│   │   │   │   └── 产品B_OK_144523_456.png
│   │   │   └── NG/
│   │   │       ├── 产品C_NG_145012_789.png
│   │   │       └── 产品D_NG_150234_012.png
│   │   └── 26/
│   │       └── ...
│   └── 11/
│       └── ...
└── 2025/
    └── ...
```

## 文件命名规则

截图文件按照以下格式命名：
`{产品名称}_{结果}_{时间戳}.png`

- **产品名称**: 来自 `Record.ProductName`
- **结果**: OK 或 NG，基于 `Record.Result`
- **时间戳**: HHmmss_fff 格式（时分秒_毫秒）

示例：`电机测试_OK_143052_123.png`

## 配置说明

### ScreenshotConfig 配置项

```csharp
public class ScreenshotConfig
{
    /// <summary>
    /// 截图保存根目录，默认: D:\Screenshots
    /// </summary>
    public string RootDirectory { get; set; }
    
    /// <summary>
    /// 截图文件保留天数，默认: 30天
    /// </summary>
    public int DaysToKeep { get; set; }
    
    /// <summary>
    /// 是否启用自动清理过期截图，默认: true
    /// </summary>
    public bool EnableAutoCleanup { get; set; }
}
```

### 在应用程序中配置

```csharp
// 在应用程序启动时配置
var screenshotConfig = new ScreenshotConfig
{
    RootDirectory = @"D:\CurveScreenshots",
    DaysToKeep = 60,
    EnableAutoCleanup = true
};

// 注册到IOC容器
container.RegisterInstance<ScreenshotConfig>(screenshotConfig);
```

## 使用方法

### 自动截图（已集成）

截图功能已经集成到 `FourHeadDeviceService` 中，在流程结束时会自动执行主窗口截图：

```csharp
// 在流程结束时自动调用（推荐使用，即使窗口最小化也能截图）
var screenshotPath = await _screenshotService.CaptureMainWindowAndSaveAsync(Record);
```

### 三种截图模式

#### 1. 主窗口截图（推荐）
```csharp
// 截取整个主窗口，即使窗口最小化或被遮挡也能正常截图
var screenshotPath = await screenshotService.CaptureMainWindowAndSaveAsync(record);
```

**优势：**
- ✅ 窗口最小化时仍能截图
- ✅ 被其他程序遮挡时不受影响
- ✅ 截图内容准确，只包含应用程序界面
- ✅ 性能较好

#### 2. 指定控件截图
```csharp
// 截取特定的Avalonia控件（如图表、表格等）
var screenshotPath = await screenshotService.CaptureControlAndSaveAsync(targetControl, record);
```

**优势：**
- ✅ 精确截取指定区域
- ✅ 不受窗口状态影响
- ✅ 可以截取任何Avalonia控件
- ✅ 文件大小更小

#### 3. 屏幕截图（兜底方案）
```csharp
// 传统屏幕截图方式
var screenshotPath = await screenshotService.CaptureAndSaveScreenshotAsync(record);
```

**限制：**
- ❌ 窗口最小化时无法截图
- ❌ 被遮挡时会截到遮挡内容
- ✅ 兼容性最好

### 实际使用示例

#### 截取曲线图表控件
```csharp
// 假设您有一个曲线图表控件
var curveChart = this.FindControl<UserControl>("CurveChart");

// 创建记录对象
var record = new CurveRecord
{
    ProductName = "电机测试",
    Result = true,
    Time = DateTime.Now
};

// 只截取图表部分
var screenshotPath = await screenshotService.CaptureControlAndSaveAsync(curveChart, record);
```

#### 截取数据表格控件
```csharp
// 截取数据表格
var dataGrid = this.FindControl<DataGrid>("ResultDataGrid");
var screenshotPath = await screenshotService.CaptureControlAndSaveAsync(dataGrid, record);
```

#### 截取整个主界面
```csharp
// 截取整个主窗口（推荐用于流程结束时的完整记录）
var screenshotPath = await screenshotService.CaptureMainWindowAndSaveAsync(record);
```

### 清理过期截图

```csharp
// 使用配置中的保留天数
var deletedCount = await screenshotService.CleanupOldScreenshotsAsync();

// 或指定特定天数
var deletedCount = await screenshotService.CleanupOldScreenshotsAsync(30);
```

## 注意事项

1. **权限要求**: 确保应用程序有权限访问指定的截图保存目录
2. **磁盘空间**: 定期清理过期截图以节省磁盘空间
3. **性能影响**: 截图操作可能需要几百毫秒，已使用异步方式减少对主流程的影响
4. **错误处理**: 截图失败不会影响主流程，只会记录日志

## 依赖项

- `System.Drawing` - 用于截图和图像处理
- `System.Windows.Forms` - 用于获取屏幕信息
- Windows API - 用于获取活动窗口信息

## 故障排除

### 常见问题

1. **截图保存失败**
   - 检查目录权限
   - 确保磁盘空间充足
   - 查看日志获取详细错误信息

2. **截图内容不正确**
   - 确保程序窗口在截图时处于活动状态
   - 检查是否有其他窗口遮挡

3. **文件夹结构不正确**
   - 检查系统时间设置
   - 确认 Record 对象的数据正确性
