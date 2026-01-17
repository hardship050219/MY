using Avalonia.Controls;
using CurveCollect.APP.Views.Curves;
using ZC.IOC;

namespace CurveCollect.APP.Views.Curves;

public partial class NewMainPage : UserControl
{
	private NewMainPageViewModel _viewModel;
	private ScrollViewer _normalView;
	private Grid _maximizedPlotContainer;
	private ScottPlot.Avalonia.AvaPlot _currentMaximizedPlot;
	private string _currentMaximizedPlotName;

	// 容器映射
	private Dictionary<string, ContentControl> _plotContainers = new();

	public NewMainPage()
	{
		InitializeComponent();
		
		// 获取控件引用
		_normalView = this.FindControl<ScrollViewer>("NormalView");
		_maximizedPlotContainer = this.FindControl<Grid>("MaximizedPlotContainer");
		
		// 延迟设置DataContext以确保UI已初始化
		this.Loaded += (s, e) =>
		{
			// 如果DataContext为null，从IOC容器获取
			if (DataContext == null)
			{
				DataContext = App.Core.IOC.Get<NewMainPageViewModel>();
			}
			
			_viewModel = (NewMainPageViewModel)DataContext;
			
			// 初始化容器映射
			InitializeContainers();
			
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

	private void InitializeContainers()
	{
		// 获取所有容器引用
		_plotContainers["ResistanceMeasurement"] = this.FindControl<ContentControl>("ResistanceMeasurementContainer");
		_plotContainers["ResistanceXBar"] = this.FindControl<ContentControl>("ResistanceXBarContainer");
		_plotContainers["ResistanceR"] = this.FindControl<ContentControl>("ResistanceRContainer");
		_plotContainers["HeightMeasurement"] = this.FindControl<ContentControl>("HeightMeasurementContainer");
		_plotContainers["HeightXBar"] = this.FindControl<ContentControl>("HeightXBarContainer");
		_plotContainers["HeightR"] = this.FindControl<ContentControl>("HeightRContainer");
		_plotContainers["DifferenceMeasurement"] = this.FindControl<ContentControl>("DifferenceMeasurementContainer");
		_plotContainers["DifferenceXBar"] = this.FindControl<ContentControl>("DifferenceXBarContainer");
		_plotContainers["DifferenceR"] = this.FindControl<ContentControl>("DifferenceRContainer");

		// 将AvaPlot绑定到各自的容器中
		if (_viewModel != null)
		{
			if (_plotContainers["ResistanceMeasurement"] != null)
				_plotContainers["ResistanceMeasurement"].Content = _viewModel.ResistanceMeasurementPlot;
			if (_plotContainers["ResistanceXBar"] != null)
				_plotContainers["ResistanceXBar"].Content = _viewModel.ResistanceXBarPlot;
			if (_plotContainers["ResistanceR"] != null)
				_plotContainers["ResistanceR"].Content = _viewModel.ResistanceRPlot;
			if (_plotContainers["HeightMeasurement"] != null)
				_plotContainers["HeightMeasurement"].Content = _viewModel.HeightMeasurementPlot;
			if (_plotContainers["HeightXBar"] != null)
				_plotContainers["HeightXBar"].Content = _viewModel.HeightXBarPlot;
			if (_plotContainers["HeightR"] != null)
				_plotContainers["HeightR"].Content = _viewModel.HeightRPlot;
			if (_plotContainers["DifferenceMeasurement"] != null)
				_plotContainers["DifferenceMeasurement"].Content = _viewModel.DifferenceMeasurementPlot;
			if (_plotContainers["DifferenceXBar"] != null)
				_plotContainers["DifferenceXBar"].Content = _viewModel.DifferenceXBarPlot;
			if (_plotContainers["DifferenceR"] != null)
				_plotContainers["DifferenceR"].Content = _viewModel.DifferenceRPlot;
		}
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
		MaximizePlotInternal("ResistanceMeasurement", "电阻测量值图 - 全屏");
	}

	private void MaximizeResistanceXBar_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		MaximizePlotInternal("ResistanceXBar", "电阻XBar图 - 全屏");
	}

	private void MaximizeResistanceR_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		MaximizePlotInternal("ResistanceR", "电阻R图 - 全屏");
	}

	private void MaximizeHeightMeasurement_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		MaximizePlotInternal("HeightMeasurement", "高度测量值图 - 全屏");
	}

	private void MaximizeHeightXBar_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		MaximizePlotInternal("HeightXBar", "高度XBar图 - 全屏");
	}

	private void MaximizeHeightR_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		MaximizePlotInternal("HeightR", "高度R图 - 全屏");
	}

	private void MaximizeDifferenceMeasurement_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		MaximizePlotInternal("DifferenceMeasurement", "差值测量值图 - 全屏");
	}

	private void MaximizeDifferenceXBar_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		MaximizePlotInternal("DifferenceXBar", "差值XBar图 - 全屏");
	}

	private void MaximizeDifferenceR_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		MaximizePlotInternal("DifferenceR", "差值R图 - 全屏");
	}

	private void MaximizePlotInternal(string plotName, string title)
	{
		if (!_plotContainers.ContainsKey(plotName) || _maximizedPlotContainer == null)
			return;

		var container = _plotContainers[plotName];
		var plot = container.Content as ScottPlot.Avalonia.AvaPlot;
		if (plot == null)
			return;

		// 清空最大化容器
		_maximizedPlotContainer.Children.Clear();
		
		// 设置图表大小以填充容器
		plot.Width = double.NaN;  // 自动宽度
		plot.Height = double.NaN; // 自动高度
		plot.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
		plot.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
		
		// 从原容器中移除
		container.Content = null;
		
		// 添加到最大化容器
		_maximizedPlotContainer.Children.Add(plot);
		
		// 更新ViewModel状态
		_viewModel.MaximizedPlotTitle = title;
		_viewModel.IsMaximized = true;
		_currentMaximizedPlot = plot;
		_currentMaximizedPlotName = plotName;
	}

	private void ExitMaximizeButton_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		if (_currentMaximizedPlot != null && _maximizedPlotContainer != null && !string.IsNullOrEmpty(_currentMaximizedPlotName))
		{
			// 从最大化容器中移除
			_maximizedPlotContainer.Children.Remove(_currentMaximizedPlot);
			
			// 恢复图表大小 - 使用自动大小以充分利用空间
			_currentMaximizedPlot.Width = double.NaN;
			_currentMaximizedPlot.Height = double.NaN;
			_currentMaximizedPlot.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
			_currentMaximizedPlot.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
			
			// 添加回原容器
			if (_plotContainers.ContainsKey(_currentMaximizedPlotName))
			{
				_plotContainers[_currentMaximizedPlotName].Content = _currentMaximizedPlot;
			}
			
			_currentMaximizedPlot = null;
			_currentMaximizedPlotName = null;
		}

		_viewModel?.ExitMaximize();
	}
}
