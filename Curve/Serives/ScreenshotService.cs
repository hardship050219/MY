using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Rendering;
using Avalonia.VisualTree;
using CurveCollect.APP.Models.Config;
using CurveCollect.APP.Views.Curves.Model;
using INET.Tools;
using ZC.IOC;
using AvaloniaRenderTargetBitmap = Avalonia.Media.Imaging.RenderTargetBitmap;

namespace CurveCollect.APP.Serives
{
    /// <summary>
    /// 截图保存服务
    /// 提供程序截图功能，按照年月日和OK/NG结果的层级格式保存图片
    /// </summary>
    [RegisterToIOC(LifetimeType.Singleton)]
    public class ScreenshotService
    {
        private readonly AppLogger _logger;
        private readonly ScreenshotConfig _config;

        public ScreenshotService([Inject(Name = "@ScreenshotService")] AppLogger logger, ScreenshotConfig config)
        {
            _logger = logger;
            _config = config;
        }

        /// <summary>
        /// 获取当前配置的根目录
        /// </summary>
        public string RootDirectory => _config.RootDirectory;

        /// <summary>
        /// 截取主窗口并保存（推荐使用，即使窗口最小化也能截图）
        /// </summary>
        /// <param name="record">曲线记录，包含产品名称和结果信息</param>
        /// <returns>保存的文件路径，失败时返回null</returns>
        public async Task<string?> CaptureMainWindowAndSaveAsync(CurveRecord record)
        {
            try
            {
                // 获取主窗口
                var mainWindow = GetMainWindow();
                if (mainWindow != null)
                {
                    return await CaptureControlAndSaveAsync(mainWindow, record);
                }
                else
                {
                    _logger.Error("未找到主窗口，回退到屏幕截图");
                    return await CaptureAndSaveScreenshotAsync(record);
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"主窗口截图异常: {ex.Message}", ex);
                return await CaptureAndSaveScreenshotAsync(record);
            }
        }

        /// <summary>
        /// 获取主窗口
        /// </summary>
        /// <returns>主窗口对象</returns>
        private Window? GetMainWindow()
        {
            try
            {
                // 获取当前应用程序的主窗口
                if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                {
                    return desktop.MainWindow;
                }
                // 如果没有找到主窗口，尝试获取App.MainWindow
                var windows = App.MainWindow;
                return windows;
            }
            catch (Exception ex)
            {
                _logger.Error($"获取主窗口异常: {ex.Message}", ex);
                return null;
            }
        }

        /// <summary>
        /// 截取指定的Avalonia控件并保存
        /// </summary>
        /// <param name="control">要截图的Avalonia控件</param>
        /// <param name="record">曲线记录，包含产品名称和结果信息</param>
        /// <returns>保存的文件路径，失败时返回null</returns>
        public async Task<string?> CaptureControlAndSaveAsync(Control control, CurveRecord record)
        {
            try
            {
                // 获取当前时间
                var now = DateTime.Now;
                
                // 构建文件夹路径：根目录/年/月/日/OK或NG
                var resultFolder = record.Result ? "OK" : "NG";
                var folderPath = Path.Combine(
                    _config.RootDirectory,
                    now.Year.ToString(),
                    now.Month.ToString("D2"),
                    now.Day.ToString("D2"),
                    resultFolder
                );

                // 确保目录存在
                Directory.CreateDirectory(folderPath);

                // 构建文件名：产品名称_结果_时间戳.png
                var timestamp = now.ToString("HHmmss_fff");
                var fileName = $"{record.ProductName}_{resultFolder}_{timestamp}.png";
                var filePath = Path.Combine(folderPath, fileName);

                // 截取控件
                var avaloniaScreenshot = await CaptureControlAsync(control);
                if (avaloniaScreenshot != null)
                {
                    // 保存图片
                    avaloniaScreenshot.Save(filePath);
                    avaloniaScreenshot.Dispose();

                    _logger.Info($"控件截图保存成功: {filePath}");
                    return filePath;
                }
                else
                {
                    _logger.Error("控件截图失败");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"控件截图保存异常: {ex.Message}", ex);
                return null;
            }
        }

        /// <summary>
        /// 截取当前程序窗口并保存
        /// </summary>
        /// <param name="record">曲线记录，包含产品名称和结果信息</param>
        /// <returns>保存的文件路径，失败时返回null</returns>
        public async Task<string?> CaptureAndSaveScreenshotAsync(CurveRecord record)
        {
            try
            {
                // 获取当前时间
                var now = DateTime.Now;
                
                // 构建文件夹路径：根目录/年/月/日/OK或NG
                var resultFolder = record.Result ? "OK" : "NG";
                var folderPath = Path.Combine(
                    _config.RootDirectory,
                    now.Year.ToString(),
                    now.Month.ToString("D2"),
                    now.Day.ToString("D2"),
                    resultFolder
                );

                // 确保目录存在
                Directory.CreateDirectory(folderPath);

                // 构建文件名：产品名称_结果_时间戳.png
                var timestamp = now.ToString("HHmmss_fff");
                var fileName = $"{record.ProductName}_{resultFolder}_{timestamp}.png";
                var filePath = Path.Combine(folderPath, fileName);

                // 截取屏幕
                var screenshot = await CaptureScreenAsync();
                if (screenshot != null)
                {
                    // 保存图片
                    screenshot.Save(filePath, ImageFormat.Png);
                    screenshot.Dispose();

                    _logger.Info($"截图保存成功: {filePath}");
                    return filePath;
                }
                else
                {
                    _logger.Error("截图失败");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"截图保存异常: {ex.Message}", ex);
                return null;
            }
        }

        /// <summary>
        /// 截取指定的Avalonia控件
        /// </summary>
        /// <param name="control">要截图的控件</param>
        /// <returns>截图的AvaloniaRenderTargetBitmap对象</returns>
        private async Task<AvaloniaRenderTargetBitmap?> CaptureControlAsync(Control control)
        {
            try
            {
                if (control == null)
                {
                    _logger.Error("控件为空，无法截图");
                    return null;
                }

                // 在UI线程上执行截图操作
                return await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                {
                    try
                    {
                        // 确保控件已经渲染
                        if (!control.IsArrangeValid)
                        {
                            control.InvalidateArrange();
                            control.UpdateLayout();
                        }

                        // 获取控件的实际尺寸
                        var bounds = control.Bounds;
                        if (bounds.Width <= 0 || bounds.Height <= 0)
                        {
                            _logger.Warn($"控件尺寸无效: {bounds.Width}x{bounds.Height}");
                            return null;
                        }

                        // 创建渲染目标位图
                        var pixelSize = new PixelSize((int)bounds.Width, (int)bounds.Height);
                        var dpi = new Vector(96, 96); // 标准DPI
                        
                        var renderTarget = new AvaloniaRenderTargetBitmap(pixelSize, dpi);
                        
                        // 渲染控件到位图
                        renderTarget.Render(control);
                        
                        _logger.Info($"控件截图成功，尺寸: {bounds.Width}x{bounds.Height}");
                        return renderTarget;
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"控件截图异常,{ex}", ex);
                        return null;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.Error($"控件截图调度异常: {ex.Message}", ex);
                return null;
            }
        }

        /// <summary>
        /// 截取当前活动窗口
        /// </summary>
        /// <returns>截图的Bitmap对象</returns>
        private async Task<Bitmap?> CaptureScreenAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    // 获取当前活动窗口
                    var activeWindow = GetActiveWindow();
                    if (activeWindow == IntPtr.Zero)
                    {
                        _logger.Info("未找到活动窗口，截取整个屏幕");
                        return CaptureFullScreen();
                    }

                    // 获取窗口矩形
                    if (GetWindowRect(activeWindow, out RECT windowRect))
                    {
                        int width = windowRect.Right - windowRect.Left;
                        int height = windowRect.Bottom - windowRect.Top;

                        if (width <= 0 || height <= 0)
                        {
                            _logger.Warn("窗口尺寸无效，截取整个屏幕");
                            return CaptureFullScreen();
                        }

                        // 创建位图并截图
                        var bitmap = new Bitmap(width, height);
                        using (var graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.CopyFromScreen(windowRect.Left, windowRect.Top, 0, 0, new System.Drawing.Size(width, height));
                        }

                        return bitmap;
                    }
                    else
                    {
                        _logger.Warn("无法获取窗口矩形，截取整个屏幕");
                        return CaptureFullScreen();
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error($"截图异常: {ex.Message}", ex);
                    return null;
                }
            });
        }

        /// <summary>
        /// 截取整个屏幕
        /// </summary>
        /// <returns>截图的Bitmap对象</returns>
        private Bitmap CaptureFullScreen()
        {
            // 使用Windows API获取屏幕尺寸
            int screenWidth = GetSystemMetrics(SM_CXSCREEN);
            int screenHeight = GetSystemMetrics(SM_CYSCREEN);
            
            var bitmap = new Bitmap(screenWidth, screenHeight);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.CopyFromScreen(0, 0, 0, 0, new System.Drawing.Size(screenWidth, screenHeight));
            }
            return bitmap;
        }

        /// <summary>
        /// 清理过期的截图文件
        /// </summary>
        /// <param name="daysToKeep">保留天数，如果不指定则使用配置中的值</param>
        /// <returns>清理的文件数量</returns>
        public async Task<int> CleanupOldScreenshotsAsync(int? daysToKeep = null)
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (!Directory.Exists(_config.RootDirectory))
                        return 0;

                    var actualDaysToKeep = daysToKeep ?? _config.DaysToKeep;
                    var cutoffDate = DateTime.Now.AddDays(-actualDaysToKeep);
                    var deletedCount = 0;

                    // 遍历年份文件夹
                    foreach (var yearDir in Directory.GetDirectories(_config.RootDirectory))
                    {
                        // 遍历月份文件夹
                        foreach (var monthDir in Directory.GetDirectories(yearDir))
                        {
                            // 遍历日期文件夹
                            foreach (var dayDir in Directory.GetDirectories(monthDir))
                            {
                                var dirInfo = new DirectoryInfo(dayDir);
                                if (dirInfo.CreationTime < cutoffDate)
                                {
                                    // 删除整个日期文件夹
                                    var fileCount = Directory.GetFiles(dayDir, "*.png", SearchOption.AllDirectories).Length;
                                    Directory.Delete(dayDir, true);
                                    deletedCount += fileCount;
                                    _logger.Info($"删除过期截图文件夹: {dayDir}, 文件数量: {fileCount}");
                                }
                            }

                            // 如果月份文件夹为空，删除它
                            if (Directory.GetDirectories(monthDir).Length == 0 && Directory.GetFiles(monthDir).Length == 0)
                            {
                                Directory.Delete(monthDir);
                            }
                        }

                        // 如果年份文件夹为空，删除它
                        if (Directory.GetDirectories(yearDir).Length == 0 && Directory.GetFiles(yearDir).Length == 0)
                        {
                            Directory.Delete(yearDir);
                        }
                    }

                    _logger.Info($"清理完成，共删除 {deletedCount} 个过期截图文件");
                    return deletedCount;
                }
                catch (Exception ex)
                {
                    _logger.Error($"清理过期截图异常: {ex.Message}", ex);
                    return 0;
                }
            });
        }

        #region Windows API

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        // 系统指标常量
        private const int SM_CXSCREEN = 0; // 屏幕宽度
        private const int SM_CYSCREEN = 1; // 屏幕高度

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        #endregion
    }
}
