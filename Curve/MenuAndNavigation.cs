using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CurveCollect.APP.Views;
using CurveCollect.APP.Views.Curves;
using CurveCollect.APP.Views.SystemConfig;
using ZC.IOC;
using CurveMainPageViewModel = CurveCollect.APP.Views.MainCurveView.CurveMainPageViewModel;


// ReSharper disable UseCollectionExpression

namespace CurveCollect.APP;

public static class MenuKeys
{
	public const string Home = "Home";
	public const string AboutUs = "AboutUs";
	public const string Browser = "Browser";
	public const string Service = "Service";
	public const string ImageTool = "ImageTool";
	public const string Undefined = "Undefined";
	public const string DeviceManage = "DeviceManage";
	public const string CurveMain = "CurveMain";
	public const string CurveJudgePage = "CurveJudgePage";
	public const string NewRecordQuery = "NewRecordQuery";  // 新的查询页面
	
	public const string SystemConfigPage = "SystemConfigPage";
	
	public const string PrintConfigView = "PrintConfigView";
}

public class MenuAndNavigationViewModel : ViewModelBase
{
	private static readonly ObservableCollection<MenuItemViewModel> DefaultMenuItems =
	[
		new() { Header = "主页", Icon = "IconDashboard", Key = MenuKeys.Home, },
		new() { Header = "关于", Icon = "IconAboutUs", Key = MenuKeys.AboutUs },
		new() { Header = "功能列表", IsSeparator = true },
		new() { Header = "设备管理", Icon = "IconDeviceManage", Key = MenuKeys.DeviceManage, },
		new() { Header = "服务", Key = MenuKeys.Service, },
		new() { Header = "浏览器", Key = MenuKeys.Browser },
		new() { Header = "节点树", Key = MenuKeys.Undefined },
		new()
		{
			Header = "设备", Children = new ObservableCollection<MenuItemViewModel>
			{
				new() { Header = "设备管理", Key = MenuKeys.Undefined, Status = "Updated" },
				new() { Header = "设备浏览", Key = MenuKeys.Undefined, Status = "Updated" },
				new() { Header = "设备数据", Key = MenuKeys.Undefined, Status = "Updated" },
				new() { Header = "设备报警", Key = MenuKeys.Undefined, Status = "Updated" },
			}
		},
		new()
		{
			Header = "任务", Children = new ObservableCollection<MenuItemViewModel>
			{
				new() { Header = "任务管理", Key = MenuKeys.Undefined, Status = "Updated" },
				new() { Header = "任务模板", Key = MenuKeys.Undefined, Status = "Updated" },
			}
		},
		new()
		{
			Header = "数据", Children = new ObservableCollection<MenuItemViewModel>
			{
				new() { Header = "数据分析", Key = MenuKeys.Undefined },
				new() { Header = "数据查询", Key = MenuKeys.NewRecordQuery, Status = "New" },
			}
		},
		new()
		{
			Header = "工具箱",
			Children = new ObservableCollection<MenuItemViewModel>
			{
				new() { Header = "图像工具", Key = MenuKeys.ImageTool },
				new() { Header = "Modbus", Key = MenuKeys.Undefined, Status = "WIP" },
			}
		},
		new()
		{
			Header = "压机曲线",
			Children = new ObservableCollection<MenuItemViewModel>
			{
				new() { Header = "曲线主界面", Key = MenuKeys.CurveMain },
				new() { Header = "打印配置", Key = MenuKeys.PrintConfigView, Status = "Dev" },
				new() { Header = "系统配置", Key = MenuKeys.SystemConfigPage },
			}
		},
	];

	public ObservableCollection<MenuItemViewModel> MenuItems { get; set; } = DefaultMenuItems;

	public void OnNavigation(MainViewViewModel vm, object context)
	{
		if (context is string routeKey)
		{
			var ioc = App.Core.IOC;
			object? content = routeKey switch
			{
				MenuKeys.Service => ioc.Get<ServiceMangerViewModel>(),
				MenuKeys.CurveMain => ioc.Get<CurveMainPageViewModel>(),
				MenuKeys.SystemConfigPage =>ioc.Get<SystemConfigViewModel>(),
				MenuKeys.NewRecordQuery => ioc.Get<NewRecordQueryViewModel>(),  // 新的查询页面
				_ => null
			};
			ContentChanged?.Invoke(content!);
		}
	} 
	public event Action<object>? ContentChanged;
}

public class MenuItemViewModel : ViewModelBase
{
	public MenuItemViewModel()
	{
		ActivateCommand = new RelayCommand(OnActivate);
	}
	public string? Header { get; set; }
	public string? Icon { get; set; } = "IconUndefined";
	public string? Key { get; set; }
	public string? Status { get; set; }
	public bool IsSeparator { get; set; }
	public ObservableCollection<MenuItemViewModel> Children { get; set; } = [];
	public ICommand ActivateCommand { get; set; }

	private void OnActivate()
	{
		if (IsSeparator || Key is null) return;
		WeakReferenceMessenger.Default.Send<object>(Key);
	}
}