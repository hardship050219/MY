using System.Diagnostics.Contracts;

namespace CurveCollect.APP.Models.Plc;

public static class PlcAddress
{
    public const string EleResSn = "D9000";
    
    public const string HeightSn = "D9020";
    
    public const string DiffSn = "D9040";

    public const string EleTriggerSignal = "D9200";
    
    public const string EleTriggerReset = "D9202";
    
    public const string EleResultSignal = "D9204";
    
    
    public const string EleResultReset = "D9206";
    
    public const string DiffCollectSignal = "D9300";
    
    public const string DiffCollectReset = "D9302";

    public const string EleResValue = "D9210";
    
    public const string EleResult = "D9220";
    
    public const string HeightValue = "D9260";
    
    public const string HeightResult = "D9270";
    
    public const string DiffValue = "D9310";
    
    public const string DiffResult = "D9320";
}
