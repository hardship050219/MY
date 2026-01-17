using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CurveCollect.APP.Models;

namespace CurveCollect.APP.Views.SystemConfig;

public partial class SystemConfigViewModel : ViewModelBase
{
    // 通讯配置
    [ObservableProperty] private string plcIp = "192.168.0.100";
    [ObservableProperty] private int plcPort = 502;

    // 扫码配置
    [ObservableProperty] private bool isScanEnabled;
    [ObservableProperty] private List<string> scannerTypeList = new() { "USB扫码枪", "串口扫码枪", "网口扫码枪" };
    [ObservableProperty] private string selectedScannerType;

    // 串口扫码配置
    [ObservableProperty] private string serialPortName = "COM3";
    [ObservableProperty] private int baudRate = 9600;

    // 网口扫码配置
    [ObservableProperty] private string tcpScannerIp = "192.168.1.50";
    [ObservableProperty] private int tcpScannerPort = 6000;
    [ObservableProperty] private string triggerCommand = "SCAN";
    [ObservableProperty] private int retryCount = 3;
    
    [ObservableProperty] private DeviceMode workMode =SystemConfig.DeviceMode.四头;

    [ObservableProperty] private List<DeviceMode> deviceModes;
    
    [ObservableProperty] private bool isPrintEnabled = true;

    [ObservableProperty]
    private string lastUpdateTime;
    
    [ObservableProperty]
    private CodeMode _currentMode;
    
    // SPC配置
    // SPC常数配置
    [ObservableProperty] private double spcA2 = 0.577;
    [ObservableProperty] private double spcD3 = 0.0;
    [ObservableProperty] private double spcD4 = 2.114;
    
    // 电阻控制限配置
    [ObservableProperty] private ControlLimitMode resistanceXBarMode = ControlLimitMode.AutoCalculate;
    [ObservableProperty] private double? resistanceXBarCL;
    [ObservableProperty] private double? resistanceXBarUCL;
    [ObservableProperty] private double? resistanceXBarLCL;
    [ObservableProperty] private ControlLimitMode resistanceRMode = ControlLimitMode.AutoCalculate;
    [ObservableProperty] private double? resistanceRCL;
    [ObservableProperty] private double? resistanceRUCL;
    [ObservableProperty] private double? resistanceRLCL;
    
    // 高度控制限配置
    [ObservableProperty] private ControlLimitMode heightXBarMode = ControlLimitMode.AutoCalculate;
    [ObservableProperty] private double? heightXBarCL;
    [ObservableProperty] private double? heightXBarUCL;
    [ObservableProperty] private double? heightXBarLCL;
    [ObservableProperty] private ControlLimitMode heightRMode = ControlLimitMode.AutoCalculate;
    [ObservableProperty] private double? heightRCL;
    [ObservableProperty] private double? heightRUCL;
    [ObservableProperty] private double? heightRLCL;
    
    // 差值控制限配置
    [ObservableProperty] private ControlLimitMode differenceXBarMode = ControlLimitMode.AutoCalculate;
    [ObservableProperty] private double? differenceXBarCL;
    [ObservableProperty] private double? differenceXBarUCL;
    [ObservableProperty] private double? differenceXBarLCL;
    [ObservableProperty] private ControlLimitMode differenceRMode = ControlLimitMode.AutoCalculate;
    [ObservableProperty] private double? differenceRCL;
    [ObservableProperty] private double? differenceRUCL;
    [ObservableProperty] private double? differenceRLCL;
    
    // 计算属性:是否启用手动输入
    public bool IsResistanceXBarManual => ResistanceXBarMode == ControlLimitMode.ManualSet;
    public bool IsResistanceRManual => ResistanceRMode == ControlLimitMode.ManualSet;
    public bool IsHeightXBarManual => HeightXBarMode == ControlLimitMode.ManualSet;
    public bool IsHeightRManual => HeightRMode == ControlLimitMode.ManualSet;
    public bool IsDifferenceXBarManual => DifferenceXBarMode == ControlLimitMode.ManualSet;
    public bool IsDifferenceRManual => DifferenceRMode == ControlLimitMode.ManualSet;
    
    // 模式变更时通知UI更新
    partial void OnResistanceXBarModeChanged(ControlLimitMode value)
    {
        OnPropertyChanged(nameof(IsResistanceXBarManual));
    }
    
    partial void OnResistanceRModeChanged(ControlLimitMode value)
    {
        OnPropertyChanged(nameof(IsResistanceRManual));
    }
    
    partial void OnHeightXBarModeChanged(ControlLimitMode value)
    {
        OnPropertyChanged(nameof(IsHeightXBarManual));
    }
    
    partial void OnHeightRModeChanged(ControlLimitMode value)
    {
        OnPropertyChanged(nameof(IsHeightRManual));
    }
    
    partial void OnDifferenceXBarModeChanged(ControlLimitMode value)
    {
        OnPropertyChanged(nameof(IsDifferenceXBarManual));
    }
    
    partial void OnDifferenceRModeChanged(ControlLimitMode value)
    {
        OnPropertyChanged(nameof(IsDifferenceRManual));
    }
    
    public bool IsCodingSelected
    {
        get => CurrentMode == CodeMode.Printing;
        set
        {
            if (value) CurrentMode = CodeMode.Printing;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsScanningSelected));
        }
    }

    public bool IsScanningSelected
    {
        get => CurrentMode == CodeMode.Scanning;
        set
        {
            if (value) CurrentMode = CodeMode.Scanning;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsCodingSelected));
        }
    }
    

    partial void OnSelectedScannerTypeChanged(string value)
    {
        OnPropertyChanged(nameof(IsSerialScanner));
        OnPropertyChanged(nameof(IsTcpScanner));
    }

    public bool IsSerialScanner => SelectedScannerType == "串口扫码枪";
    public bool IsTcpScanner => SelectedScannerType == "网口扫码枪";


    public SystemConfigViewModel()
    {
        LoadConfig(); // ✅ 加载配置文件
        deviceModes = Enum.GetValues(typeof(DeviceMode)).Cast<DeviceMode>().ToList();
        // 获取当前程序所在目录
        string currentDir = AppDomain.CurrentDomain.BaseDirectory;

        // 获取所有 DLL 文件
        var dllFiles = Directory.GetFiles(currentDir, "*.dll", SearchOption.TopDirectoryOnly);

        // 获取每个 DLL 的最后修改时间
        var latestDll = dllFiles
            .Select(path => new FileInfo(path))
            .OrderByDescending(file => file.LastWriteTime)
            .FirstOrDefault();

        if (latestDll != null)
        {
            LastUpdateTime=latestDll.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
            Console.WriteLine($"最新修改的 DLL 是：{latestDll.Name}");
            Console.WriteLine($"修改时间：{latestDll.LastWriteTime}");
        }
    }
    
    public void LoadConfig()
    {
        var config = SystemConfigManager.Load();
        PlcIp = config.PlcIp;
        PlcPort = config.PlcPort;
        IsScanEnabled = config.IsScanEnabled;
        SelectedScannerType = config.ScannerType;
        SerialPortName = config.SerialPortName;
        BaudRate = config.BaudRate;
        TcpScannerIp = config.TcpScannerIp;
        TcpScannerPort = config.TcpScannerPort;
        TriggerCommand = config.TriggerCommand;
        RetryCount = config.RetryCount;
        WorkMode =config.WorkMode;
        IsPrintEnabled =config.IsPrintEnabled;
        CurrentMode = config.CodeMode;
        
        // 加载SPC配置
        var spcConfig = config.SPCConfig;
        SpcA2 = spcConfig.A2;
        SpcD3 = spcConfig.D3;
        SpcD4 = spcConfig.D4;
        
        // 加载电阻控制限配置
        ResistanceXBarMode = spcConfig.ResistanceLimits.XBarMode;
        ResistanceXBarCL = spcConfig.ResistanceLimits.XBarCL;
        ResistanceXBarUCL = spcConfig.ResistanceLimits.XBarUCL;
        ResistanceXBarLCL = spcConfig.ResistanceLimits.XBarLCL;
        ResistanceRMode = spcConfig.ResistanceLimits.RMode;
        ResistanceRCL = spcConfig.ResistanceLimits.RCL;
        ResistanceRUCL = spcConfig.ResistanceLimits.RUCL;
        ResistanceRLCL = spcConfig.ResistanceLimits.RLCL;
        
        // 加载高度控制限配置
        HeightXBarMode = spcConfig.HeightLimits.XBarMode;
        HeightXBarCL = spcConfig.HeightLimits.XBarCL;
        HeightXBarUCL = spcConfig.HeightLimits.XBarUCL;
        HeightXBarLCL = spcConfig.HeightLimits.XBarLCL;
        HeightRMode = spcConfig.HeightLimits.RMode;
        HeightRCL = spcConfig.HeightLimits.RCL;
        HeightRUCL = spcConfig.HeightLimits.RUCL;
        HeightRLCL = spcConfig.HeightLimits.RLCL;
        
        // 加载差值控制限配置
        DifferenceXBarMode = spcConfig.DifferenceLimits.XBarMode;
        DifferenceXBarCL = spcConfig.DifferenceLimits.XBarCL;
        DifferenceXBarUCL = spcConfig.DifferenceLimits.XBarUCL;
        DifferenceXBarLCL = spcConfig.DifferenceLimits.XBarLCL;
        DifferenceRMode = spcConfig.DifferenceLimits.RMode;
        DifferenceRCL = spcConfig.DifferenceLimits.RCL;
        DifferenceRUCL = spcConfig.DifferenceLimits.RUCL;
        DifferenceRLCL = spcConfig.DifferenceLimits.RLCL;
    }

    [RelayCommand]
    private void SaveConfig()
    {
        var config = new SystemConfigModel
        {
            PlcIp = PlcIp,
            PlcPort = PlcPort,
            IsScanEnabled = IsScanEnabled,
            ScannerType = SelectedScannerType,
            SerialPortName = SerialPortName,
            BaudRate = BaudRate,
            TcpScannerIp = TcpScannerIp,
            TcpScannerPort = TcpScannerPort,
            TriggerCommand = TriggerCommand,
            RetryCount = RetryCount,
            WorkMode = WorkMode,
            IsPrintEnabled = IsPrintEnabled,
            CodeMode = CurrentMode,
            SPCConfig = new SPCConfig
            {
                A2 = SpcA2,
                D3 = SpcD3,
                D4 = SpcD4,
                ResistanceLimits = new MeasurementLimitsConfig
                {
                    XBarMode = ResistanceXBarMode,
                    XBarCL = ResistanceXBarCL,
                    XBarUCL = ResistanceXBarUCL,
                    XBarLCL = ResistanceXBarLCL,
                    RMode = ResistanceRMode,
                    RCL = ResistanceRCL,
                    RUCL = ResistanceRUCL,
                    RLCL = ResistanceRLCL
                },
                HeightLimits = new MeasurementLimitsConfig
                {
                    XBarMode = HeightXBarMode,
                    XBarCL = HeightXBarCL,
                    XBarUCL = HeightXBarUCL,
                    XBarLCL = HeightXBarLCL,
                    RMode = HeightRMode,
                    RCL = HeightRCL,
                    RUCL = HeightRUCL,
                    RLCL = HeightRLCL
                },
                DifferenceLimits = new MeasurementLimitsConfig
                {
                    XBarMode = DifferenceXBarMode,
                    XBarCL = DifferenceXBarCL,
                    XBarUCL = DifferenceXBarUCL,
                    XBarLCL = DifferenceXBarLCL,
                    RMode = DifferenceRMode,
                    RCL = DifferenceRCL,
                    RUCL = DifferenceRUCL,
                    RLCL = DifferenceRLCL
                }
            }
        };
        Global.CurSystemConfig = config;
        SystemConfigManager.Save(config);
        
        // 发送SPC配置变更消息
        WeakReferenceMessenger.Default.Send(new SPCConfigChangedMessage(config.SPCConfig));
        
        MainWindow.ShowToast("系统配置保存成功!!!");
    }
    
    [RelayCommand]
    private void ResetSPCConfig()
    {
        // 重置SPC常数为默认值
        SpcA2 = 0.577;
        SpcD3 = 0.0;
        SpcD4 = 2.114;
        
        // 重置电阻配置
        ResistanceXBarMode = ControlLimitMode.AutoCalculate;
        ResistanceXBarCL = null;
        ResistanceXBarUCL = null;
        ResistanceXBarLCL = null;
        ResistanceRMode = ControlLimitMode.AutoCalculate;
        ResistanceRCL = null;
        ResistanceRUCL = null;
        ResistanceRLCL = null;
        
        // 重置高度配置
        HeightXBarMode = ControlLimitMode.AutoCalculate;
        HeightXBarCL = null;
        HeightXBarUCL = null;
        HeightXBarLCL = null;
        HeightRMode = ControlLimitMode.AutoCalculate;
        HeightRCL = null;
        HeightRUCL = null;
        HeightRLCL = null;
        
        // 重置差值配置
        DifferenceXBarMode = ControlLimitMode.AutoCalculate;
        DifferenceXBarCL = null;
        DifferenceXBarUCL = null;
        DifferenceXBarLCL = null;
        DifferenceRMode = ControlLimitMode.AutoCalculate;
        DifferenceRCL = null;
        DifferenceRUCL = null;
        DifferenceRLCL = null;
        
        MainWindow.ShowToast("SPC配置已重置为默认值");
    }
}
