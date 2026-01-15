namespace CurveCollect.APP.Views.Curves.Model;

public class PressHead
{
    public PressHead()
    {
        
    }

    public PressHead(string head)
    {
        HeadID = head;
    }
    public string HeadID { get; set; } // 例如 "P1", "P2"...
    public List<EnvelopeGroup> EnvelopeGroups { get; set; } = new();
    
    // 图形显示参数 - 每个压头独立配置
    public string DisplayMode { get; set; } = "自动"; // 图像样式控制，如 "自动"、"手动"
    public double XAxisMin { get; set; } = 0;
    public double XAxisMax { get; set; } = 300;
    public double YAxisMin { get; set; } = 0;
    public double YAxisMax { get; set; } = 100;
}