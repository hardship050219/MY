using CommunityToolkit.Mvvm.ComponentModel;
using ScottPlot;

namespace CurveCollect.APP.Views.Curves.Model;

public partial class BindablePoint:ObservableObject
{
    [ObservableProperty] private double x;
    [ObservableProperty] private double y;

    [ObservableProperty]
    private int index;
    
    public BindablePoint(double x, double y)
    {
        this.x = x;
        this.y = y;
    }

    public BindablePoint(BindablePoint point)
    {
        this.x = point.X;
        this.y = point.Y;
    }

    public BindablePoint(Coordinates coords)
    {
        this.x = coords.X;
        this.y = coords.Y;
    }
    public BindablePoint()
    {
        
    }
}