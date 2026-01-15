using System.Collections.ObjectModel;

namespace CurveCollect.APP.Views.Curves.Model;

public class EnvelopeGroup
{
    public string GroupID { get; set; } // 包络线组编号 "1", "2", etc.
    public bool IsEnabled { get; set; } // 是否启用绘图
    public string LineStyle { get; set; } // "实线" or "虚线"
    public ObservableCollection<BindablePoint> Points { get; set; } = new(); // 包络线点位数据
}