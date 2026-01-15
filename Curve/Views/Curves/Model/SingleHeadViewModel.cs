using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using ScottPlot;
using ScottPlot.Avalonia;
using ScottPlot.Plottables;
using Colors = Avalonia.Media.Colors;

namespace CurveCollect.APP.Views.Curves.Model
{
    public partial class SingleHeadViewModel:ViewModelBase
    {
        [ObservableProperty]
        private List<Coordinates> curvePoints = new List<Coordinates>();

        [ObservableProperty]
        private int headID;

        [ObservableProperty]
        private Annotation _annotation;

        [ObservableProperty]
        private AvaPlot avaPlot = new AvaPlot();

        [ObservableProperty]
        private float maxPress;

        [ObservableProperty]
        private float maxDis;

        [ObservableProperty]
        private string result;

        [ObservableProperty]
        private bool judgeResult;

        [ObservableProperty]
        private string title="压力位移曲线";

        [ObservableProperty] private SolidColorBrush resultColor =  new(Colors.Green);

        partial void OnResultChanged(string value)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (value.Contains("OK", StringComparison.OrdinalIgnoreCase))
                    ResultColor = new SolidColorBrush(Colors.Green);
                else if (value.Contains("NG", StringComparison.OrdinalIgnoreCase))
                    ResultColor = new SolidColorBrush(Colors.Red);
                else
                    ResultColor = new SolidColorBrush(Colors.Gray); // 默认颜色
            });
        }

    }
}
