using System.Reflection;
using System.Runtime.InteropServices;
using AppZC.MgnDu.Core.Services;
using Avalonia;
using Avalonia.Controls;
using CurveCollect.APP;
using CurveCollect.APP.Config;
using CurveCollect.APP.Extensions;
using CurveCollect.APP.Models;
using CurveCollect.APP.Models.Config;
using CurveCollect.APP.Serives;
using CurveCollect.APP.Serives.Base;
using CurveCollect.APP.Serives.MianService;
using CurveCollect.APP.Serives.MianService.Base;
using CurveCollect.APP.Serives.SerialPort;
using CurveCollect.APP.Tools;
using CurveCollect.APP.Views;
using CurveCollect.APP.Views.Curves;
using CurveCollect.APP.Views.Curves.CustomCtrl;
using CurveCollect.APP.Views.MainCurveView;
using CurveCollect.APP.Views.PLCIO;
using CurveCollect.APP.Views.SystemConfig;
using INET.Tools;
using ZC;
using ZC.IOC;
using ZC.Utils.System;
using App = CurveCollect.APP.App;
using AppCore = CurveCollect.APP.AppCore;
using CurveMainPageViewModel = CurveCollect.APP.Views.MainCurveView.CurveMainPageViewModel;
using Global = CurveCollect.APP.Global;
using PlcSignalViewModel = CurveCollect.APP.Views.PLCIO.PlcSignalViewModel;

/*ReflectionUtils.CreateStaticVoidMethodDelegate<string[]>(Assembly.Load("INET.CLI").EntryPoint!)
	(args.Concat(["Desktop"]).ToArray());*/
//AllocConsole();
/*ConsoleUtils.DisableQuickEditMode();*/

// 程序入口处
string mutexName = Assembly.GetEntryAssembly()?.GetName().Name ?? "CurveCollect";
 _mutex = new Mutex(true, mutexName, out bool isNewInstance);

if (!isNewInstance)
{
	// 已有实例存在，尝试激活它
	ActivateExistingWindow();
	Environment.Exit(0);
	return;
}

var appConfig = new AppConfig()
{
	PlcAddress = "192.168.1.10",
	PlcPort = 6000,
	// PlcAddress = "127.0.0.1",
	PlcCycleTime = 200
};
var app = App.Core = new AppCore();
app.IOC.AddSingleton(app).AddSingleton(appConfig).AddAliasMap<AppConfig, IAppConfigBase>()
	.AddAliasMap<AppConfig, OPStationAppConfigBase>();

app.UseLogger("Assets/Configs/NLog.config");

var logger = app.GetLogger("App");
logger.Info("Starting app");
app.IOC.AddSingleton<MenuAndNavigationViewModel>();

SystemConfigModel systemConfigModel = SystemConfigManager.Load();
Global.CurSystemConfig = systemConfigModel;
appConfig.PlcAddress=Global.CurSystemConfig.PlcIp;
appConfig.PlcPort=Global.CurSystemConfig.PlcPort;
#region Internal
AddView<SplashWindow, SplashWindowViewModel>();
AddView<MainWindow, MainWindowViewModel>();
#endregion

#region Curve曲线显示
AddView<NewMainPage, NewMainPageViewModel>();
AddView<CurveMainPage, CurveMainPageViewModel>();
AddView<NewRecordQueryPage, NewRecordQueryViewModel>();  // 新的查询页面
AddView<SystemConfigPage, SystemConfigViewModel>();
#endregion

AddView<LogCtrl, LogViewModel>();

AddView<IoDataPage,PlcSignalViewModel>();

// 创建截图配置
var screenshotConfig = new ScreenshotConfig
{
	RootDirectory = @"D:\CurveScreenshots",  // 设置截图根目录
	DaysToKeep = 60,                         // 保留60天的截图
	EnableAutoCleanup = true                 // 启用自动清理
};
app.IOC.AddSingleton(screenshotConfig);
app.IOC.AddSingleton<ScreenshotService>();

app.IOC.AddSingleton<AppService>();
// 根据设备模式动态注册PLC服务

app.IOC.AddSingleton<FormulaService<Formula>>();

app.IOC.AddSingleton<ProductService>();

// 注册测试数据采集服务
app.IOC.AddSingleton<TestDataCollectionService>();

// 注册串口通讯服务
// 电阻采集串口配置
app.IOC.AddSingleton<SerialPortService>(creator: (ioc) =>
{
	var log =  app.IOC.GetUseArgument<AppLogger>(new Argument<AppLogger>("Name", $"SerialPortService"));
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
		logger: log
	);
});

// 注册电阻采集服务
app.IOC.AddSingleton<ResistanceCollectionService>(creator: (ioc) =>
{
	var log =  app.IOC.GetUseArgument<AppLogger>(new Argument<AppLogger>("Name", $"ResistanceCollectionService"));
	return new ResistanceCollectionService(
		serialPortService: ioc.Get<SerialPortService>(),
		logger: log
	);
});

// 根据设备模式动态注册PLC 服务
app.IOC.AddSingleton<BasePlcService>();


(await app.Initialize()).Unwrap("App初始化失败！");
_ = app.Start().ContinueWith((t) =>
{
	if (t.IsFaulted || t.Result.IsError())
	{
		logger.Error(t.Exception ?? t.Result.Exception, "程序启动失败！发送异常 错误={}", t.Exception?.Message ?? t.Result.Message);
		Environment.Exit(1);
	}
	logger.Info("应用启动成功！");
});
AppDomain.CurrentDomain.UnhandledException += (s, e) =>
{
	logger?.Error(e.ExceptionObject ?? e.ExceptionObject);
};

AppDomain.CurrentDomain.ProcessExit += (sender, args) =>
{
		
};
App.Create(args);
return;

void AddView<TView, TViewModel>() where TView : Control where TViewModel : ViewModelBase =>
	app.IOC.AddSingleton<TView>(initializer: (oc, view) =>
		{
			view.DataContext = oc.Get<TViewModel>();
			if (view.DataContext is IInjectView injectView)
				injectView.SetView(view);
		})
		.AddSingleton<TViewModel>(initializer: (oc, vm) => vm.SetBindViewKey(
			oc.GetKeyAndRegistrationInfo(typeof(TView), null, out _)));

public partial class Program
{
	private static string mainWindowTitle = "数据采集系统";
	
	private static Mutex? _mutex;
	private int a = 1;
	public static AppBuilder BuildAvaloniaApp()
		=> AppBuilder.Configure<App>()
			.UsePlatformDetect()
			.WithInterFont()
			.LogToTrace();
	[DllImport("kernel32.dll")]
	public static extern bool AllocConsole();

	[DllImport("kernel32.dll")]
	public static extern bool FreeConsole();
	
	// Win32 API：查找窗口并激活
	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
	
	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	private const int SW_RESTORE = 9;
	
	private static void ActivateExistingWindow()
	{
		// 根据窗口标题查找已有实例的窗口（标题需与你实际主窗口标题一致）
		string windowTitle = mainWindowTitle;
		IntPtr hWnd = FindWindow(null, windowTitle);

		if (hWnd != IntPtr.Zero)
		{
			// 如果窗口最小化，则还原
			if (IsIconic(hWnd))
			{
				ShowWindow(hWnd, SW_RESTORE);
			}
			SetForegroundWindow(hWnd);
		}
	}
}