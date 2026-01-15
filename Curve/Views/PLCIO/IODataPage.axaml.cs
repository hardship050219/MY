using Avalonia;
using Avalonia.Controls;

namespace CurveCollect.APP.Views.PLCIO;

public partial class IoDataPage : UserControl
{
    public IoDataPage()
    {
        InitializeComponent();
        this.AttachedToVisualTree += (_, _) =>
        {
            if (DataContext is PLCIO.PlcSignalViewModel vm)
            {
                this.GetObservable(IsVisibleProperty).Subscribe(visible =>
                {
                    vm.MarkViewReady(visible);
                });
            }
        };
        this.DetachedFromVisualTree += (_, _) =>
        {
            if (DataContext is PLCIO.PlcSignalViewModel vm)
            {
                vm.MarkViewReady(false);
            }
        };
    }
}