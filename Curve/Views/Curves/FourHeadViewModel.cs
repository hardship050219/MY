using AppZC.MgnDu.Core.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CurveCollect.APP.Views.Curves.helper;
using CurveCollect.APP.Views.Curves.Model;

namespace CurveCollect.APP.Views.Curves;

public partial class FourHeadViewModel : ViewModelBase,IHeadViewModel
{
	public FourHeadViewModel()
    {
		InitPlot();
	}

    [ObservableProperty]
    private int headCount = 4;

	private void InitPlot()
    {
        for (int i = 0; i < HeadCount; i++)
        {
            SingleHeadViewModel plotModel = new SingleHeadViewModel();
            plotModel.HeadID = i + 1;
            plotModel = PlotHelper.InitPlot(plotModel);
            SinglePlotModels.Add(plotModel);
        }
        PlotModelL1 = SinglePlotModels[0];
        PlotModelL2 = SinglePlotModels[1];
        PlotModelR1 = SinglePlotModels[2];
        PlotModelR2 = SinglePlotModels[3];
    }

    [ObservableProperty]
    private List<SingleHeadViewModel> singlePlotModels = [];

    [ObservableProperty]
    private SingleHeadViewModel _plotModelL1;

    [ObservableProperty]
    private SingleHeadViewModel _plotModelL2;
    
    [ObservableProperty]
    private SingleHeadViewModel _plotModelR1;
    
    [ObservableProperty]
    private SingleHeadViewModel _plotModelR2;
}