using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurveCollect.APP.Models.Plc;
using CurveCollect.APP.Serives;
using CurveCollect.APP.Serives.Base;
using CurveCollect.APP.Views.Curves;
using CurveCollect.APP.Views.Curves.CustomCtrl;
using CurveCollect.APP.Views.SystemConfig;
using INET.Tools;
using Ursa.Controls;
using ZC.IOC;

namespace CurveCollect.APP.Views.MainCurveView;

public partial class CurveMainPageViewModel : ViewModelBase
{
	#region 注入服务
	[ObservableProperty]
	private NewMainPageViewModel mainPageView;
	#endregion
	private readonly AppLogger _logger;
	
	
	public CurveMainPageViewModel(
		[Inject(Name = "CurveMainPageViewModel")]AppLogger logger,
		NewRecordQueryViewModel newRecordQueryViewModel,
		NewMainPageViewModel mainPageViewModel,
		LogViewModel logViewModel,
		SystemConfigViewModel systemConfigViewModel
		)
	{
		_logger = logger;
		LogViewModel = logViewModel;
	    MainPageView = mainPageViewModel;
	    CurCurveRecordViewModel = newRecordQueryViewModel;
        SystemConfigViewModel = systemConfigViewModel;
        ShowMian();
    }

	private IBasePlcService plcService;
	
	//需要有一个无参构造函数 界面设计器才能显示
	public CurveMainPageViewModel()
	{
		ShowMian();
	}

	[RelayCommand]
	public void ShowMian()
	{
		CurMainViewModel = MainPageView;
	}
	
    [RelayCommand]
    private void ShowCurveRecord()
    {
	    _logger.Debug("打开曲线查询界面");
	    HideRightPanel();
        CurMainViewModel = CurCurveRecordViewModel;
    }
    
    
    [RelayCommand]
    private void ShowSystemConfig()
    {
	    _logger.Debug("打开系统配置界面");
	    HideRightPanel();
	    CurMainViewModel = SystemConfigViewModel;
    }

    private void ShowRightPanel()
    {
	    RightVisible=true;
	    RightPanelWidth = new GridLength(200);
    }

    private void HideRightPanel()
    {
	    RightVisible=false;
	    RightPanelWidth = new GridLength(0);
    }


	[RelayCommand]
    private void ShowLogs()
	{
		_logger.Debug("打开Log监控界面");
		HideRightPanel();
		CurMainViewModel = LogViewModel;
	}

	[ObservableProperty] private string title = "数据采集监控软件";
	
	[ObservableProperty]
    private NewRecordQueryViewModel curCurveRecordViewModel;
	
	[NotifyPropertyChangedFor(nameof(CurMainContent))]
    [ObservableProperty]
	private object curMainViewModel;
	
    public object CurMainContent
    {
	    get
	    {
		    var vm = CurMainViewModel;
		    return vm switch
		    {
			    NewRecordQueryViewModel => CurCurveRecordViewModel,
			    NewMainPageViewModel=> MainPageView,
			    SystemConfig.SystemConfigViewModel => SystemConfigViewModel,
			    Views.Curves.CustomCtrl.LogViewModel =>LogViewModel,
		    };
	    }
    }
    
    [ObservableProperty]
    private LogViewModel _logViewModel;
    
    [ObservableProperty]
    private SystemConfigViewModel _systemConfigViewModel;
    
    [ObservableProperty]
    private GridLength rightPanelWidth = new GridLength(200); // 初始显示状态

    [ObservableProperty]
    private bool rightVisible = true;

    [ObservableProperty]
    private MenuPage selectedMenu=MenuPage.Main;
    
    public enum  MenuPage
    {
	    Main,Judge,Record,PrintConfig,SystemConfig
    }
}