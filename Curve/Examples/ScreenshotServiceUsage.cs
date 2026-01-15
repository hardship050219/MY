using Avalonia.Controls;
using CurveCollect.APP.Models.Config;
using CurveCollect.APP.Serives;
using CurveCollect.APP.Views.Curves.Model;

namespace CurveCollect.APP.Examples
{
    /// <summary>
    /// 截图服务使用示例
    /// </summary>
    public class ScreenshotServiceUsage
    {
        /// <summary>
        /// 配置截图服务示例
        /// 在应用程序启动时调用此方法来配置截图服务
        /// </summary>
        public static void ConfigureScreenshotService()
        {
            // 创建截图配置
            var screenshotConfig = new ScreenshotConfig
            {
                RootDirectory = @"D:\CurveScreenshots",  // 设置截图根目录
                DaysToKeep = 60,                         // 保留60天的截图
                EnableAutoCleanup = true                 // 启用自动清理
            };

            // 注册到IOC容器（如果使用IOC容器的话）
            // container.RegisterInstance<ScreenshotConfig>(screenshotConfig);
        }

        /// <summary>
        /// 手动截图示例
        /// </summary>
        public static async Task ManualScreenshotExample(ScreenshotService screenshotService)
        {
            // 创建一个测试记录
            var testRecord = new CurveRecord
            {
                ProductName = "测试产品",
                Result = true,  // OK结果
                Time = DateTime.Now
            };

            // 截图并保存
            var screenshotPath = await screenshotService.CaptureAndSaveScreenshotAsync(testRecord);
            
            if (!string.IsNullOrEmpty(screenshotPath))
            {
                Console.WriteLine($"截图保存成功: {screenshotPath}");
                // 文件路径示例: D:\CurveScreenshots\2024\10\25\OK\测试产品_OK_143052_123.png
            }
        }

        /// <summary>
        /// 主窗口截图示例（推荐使用，即使窗口最小化也能截图）
        /// </summary>
        public static async Task MainWindowScreenshotExample(ScreenshotService screenshotService)
        {
            var testRecord = new CurveRecord
            {
                ProductName = "测试产品",
                Result = true,
                Time = DateTime.Now
            };

            // 截取主窗口（即使窗口最小化或被遮挡也能正常截图）
            var screenshotPath = await screenshotService.CaptureMainWindowAndSaveAsync(testRecord);
            
            if (!string.IsNullOrEmpty(screenshotPath))
            {
                Console.WriteLine($"主窗口截图保存成功: {screenshotPath}");
            }
        }

        /// <summary>
        /// 指定控件截图示例
        /// </summary>
        public static async Task ControlScreenshotExample(ScreenshotService screenshotService, Control targetControl)
        {
            var testRecord = new CurveRecord
            {
                ProductName = "控件测试",
                Result = false, // NG结果
                Time = DateTime.Now
            };

            // 截取指定控件（比如图表、表格等）
            var screenshotPath = await screenshotService.CaptureControlAndSaveAsync(targetControl, testRecord);
            
            if (!string.IsNullOrEmpty(screenshotPath))
            {
                Console.WriteLine($"控件截图保存成功: {screenshotPath}");
                // 文件路径示例: D:\CurveScreenshots\2024\10\25\NG\控件测试_NG_143052_123.png
            }
        }

        /// <summary>
        /// 清理过期截图示例
        /// </summary>
        public static async Task CleanupExample(ScreenshotService screenshotService)
        {
            // 使用配置中的保留天数进行清理
            var deletedCount = await screenshotService.CleanupOldScreenshotsAsync();
            Console.WriteLine($"清理了 {deletedCount} 个过期截图文件");

            // 或者指定特定的保留天数
            var deletedCount2 = await screenshotService.CleanupOldScreenshotsAsync(30);
            Console.WriteLine($"清理了 {deletedCount2} 个超过30天的截图文件");
        }
    }
}
