using Avalonia.Controls;
using CurveCollect.APP.Views.Curves;

namespace CurveCollect.APP.Views.Curves;

public partial class NewMainPage : UserControl
{
	private NewMainPageViewModel _viewModel;
	private ScrollViewer _normalView;

	public NewMainPage()
	{
		InitializeComponent();
		
		// 获取ScrollViewer引用
		_normalView = this.FindControl<ScrollViewer>("NormalView");
		
		// 延迟设置DataContext以确保UI已初始化
		this.Loaded += (s, e) =>
		{
			_viewModel = (NewMainPageViewModel)DataContext;
			
			// 订阅IsMaximized属性变化
			if (_viewModel != null)
			{
				_viewModel.PropertyChanged += (sender, args) =>
				{
					if (args.PropertyName == nameof(NewMainPageViewModel.IsMaximized))
					{
						UpdateViewVisibility();
					}
				};
				
				// 初始化可见性
				UpdateViewVisibility();
			}
		};
	}

	private void UpdateViewVisibility()
	{
		if (_normalView != null && _viewModel != null)
		{
			_normalView.IsVisible = !_viewModel.IsMaximized;
		}
	}

	// 隐藏/显示行的按钮处理
	private void HideResistanceRow_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.ToggleResistanceRowVisibility();
	}

	private void HideHeightRow_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.ToggleHeightRowVisibility();
	}

	private void HideDifferenceRow_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.ToggleDifferenceRowVisibility();
	}
	private void ToggleResistanceVisibility_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.ToggleResistanceRowVisibility();
	}

	private void ToggleHeightVisibility_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.ToggleHeightRowVisibility();
	}

	private void ToggleDifferenceVisibility_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.ToggleDifferenceRowVisibility();
	}

	// 最大化图表的按钮处理
	private void MaximizeResistanceMeasurement_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("ResistanceMeasurement", "电阻测量值图 - 全屏");
	}

	private void MaximizeResistanceXBar_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("ResistanceXBar", "电阻XBar图 - 全屏");
	}

	private void MaximizeResistanceR_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("ResistanceR", "电阻R图 - 全屏");
	}

	private void MaximizeHeightMeasurement_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("HeightMeasurement", "高度测量值图 - 全屏");
	}

	private void MaximizeHeightXBar_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("HeightXBar", "高度XBar图 - 全屏");
	}

	private void MaximizeHeightR_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("HeightR", "高度R图 - 全屏");
	}

	private void MaximizeDifferenceMeasurement_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("DifferenceMeasurement", "差值测量值图 - 全屏");
	}

	private void MaximizeDifferenceXBar_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("DifferenceXBar", "差值XBar图 - 全屏");
	}

	private void MaximizeDifferenceR_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.MaximizePlot("DifferenceR", "差值R图 - 全屏");
	}

	private void ExitMaximizeButton_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		_viewModel?.ExitMaximize();
	}
}
