using Avalonia.Controls;

namespace CurveCollect.APP.Views.Curves;

public partial class NewRecordQueryPage : UserControl
{
    private NewRecordQueryViewModel? _viewModel;

    public NewRecordQueryPage()
    {
        InitializeComponent();
        
        // 延迟设置DataContext以确保UI已初始化
        this.Loaded += (s, e) =>
        {
            // 如果DataContext为null，从IOC容器获取
            if (DataContext == null)
            {
                DataContext = (NewRecordQueryViewModel)App.Core.IOC.Get(typeof(NewRecordQueryViewModel));
            }
            
            _viewModel = DataContext as NewRecordQueryViewModel;
        };
    }
}