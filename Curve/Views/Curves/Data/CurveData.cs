using System.Collections.ObjectModel;
using CurveCollect.APP.Views.Curves.Model;

namespace CurveCollect.APP.Views.Curves.Data;

public class CurveData
{
    public string CurveName { get; set; } = "";
    public ObservableCollection<BindablePoint> Points { get; set; } = new();

    public CurveData(string name, IEnumerable<BindablePoint> points)
    {
        CurveName = name;
        Points = new ObservableCollection<BindablePoint>(points);
    }
}