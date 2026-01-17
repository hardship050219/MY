namespace CurveCollect.APP.Views.SystemConfig;

public class SystemConfigModel
{
    public string PlcIp { get; set; } = "192.168.0.100";
    public int PlcPort { get; set; } = 502;

    public bool IsScanEnabled { get; set; }

    public string ScannerType { get; set; } = "USB扫码枪";

    // 串口扫码枪配置
    public string SerialPortName { get; set; } = "COM1";
    public int BaudRate { get; set; } = 9600;

    // 网口扫码枪配置
    public string TcpScannerIp { get; set; } = "192.168.1.50";
    public int TcpScannerPort { get; set; } = 6000;
    public string TriggerCommand { get; set; } = "SCAN";
    public int RetryCount { get; set; } = 3;

    public DeviceMode WorkMode { get; set; } = DeviceMode.四头;
    
    public bool IsPrintEnabled { get; set; }
    
    public CodeMode CodeMode { get; set; }
    
    /// <summary>
    /// SPC控制限配置
    /// </summary>
    public SPCConfig SPCConfig { get; set; } = new();
}

public enum DeviceMode
{
    单头=1,
    双头=2,
    三头=3,
    四头=4,
    六头=6,
}
