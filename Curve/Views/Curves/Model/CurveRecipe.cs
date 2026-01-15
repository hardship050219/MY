namespace CurveCollect.APP.Views.Curves.Model;

public class CurveRecipe
{
    public string ProductName { get; set; }
    
    //plc料号
    public short ProductCode { get; set; }
    public List<PressHead> PressHeads { get; set; } = new();
    
    /*public string DisplayMode { get; set; } // 图像样式控制，如 “标准”、“加粗”、“隐藏点”
    public double XAxisMin { get; set; }
    public double XAxisMax { get; set; }
    public double YAxisMin { get; set; }
    public double YAxisMax { get; set; }*/
    
}