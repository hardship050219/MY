using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;
using ScottPlot;
using ScottPlot.Avalonia;
using ScottPlot.Plottables;

namespace CurveCollect.APP.Views.Controls
{
    public partial class MaximizablePlotControl : UserControl
    {
        public static readonly DirectProperty<MaximizablePlotControl, object> PlotContentProperty =
            AvaloniaProperty.RegisterDirect<MaximizablePlotControl, object>(
                nameof(PlotContent),
                o => o.PlotContent,
                (o, v) => o.PlotContent = v);

        private object _plotContent;
        public object PlotContent
        {
            get => _plotContent;
            set => SetAndRaise(PlotContentProperty, ref _plotContent, value);
        }

        public MaximizablePlotControl()
        {
            InitializeComponent();
            
            // 绑定PlotContent到ContentPresenter
            PlotContentPresenter.Bind(ContentPresenter.ContentProperty, this.GetObservable(PlotContentProperty));
            
            // 绑定最大化按钮事件
            MaximizeButton.Click += OnMaximizeButtonClick;
        }

        private void OnMaximizeButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (PlotContent == null) return;

                // 获取原始AvaPlot的数据
                var originalPlot = PlotContent as AvaPlot;
                if (originalPlot == null) return;

                // 创建一个新的AvaPlot控件并复制所有数据
                var popupPlot = CloneAvaPlotData(originalPlot);
                
                // 创建简单的弹出窗口
                var popupWindow = new SimplePlotPopup(popupPlot);
                
                // 显示弹出窗口
                popupWindow.Show(TopLevel.GetTopLevel(this) as Window);
            }
            catch (Exception ex)
            {
                // 可以添加错误处理
                Console.WriteLine($"最大化图表时发生错误: {ex.Message}");
            }
        }

        private AvaPlot CloneAvaPlotData(AvaPlot originalPlot)
        {
            // 创建一个新的AvaPlot控件
            var newPlot = new AvaPlot();
            
            // 复制原始图表的设置
            var originalPlotData = originalPlot.Plot;
            var newPlotData = newPlot.Plot;
            
            // 获取原始标题和标签文本
            string titleText = originalPlotData.Axes.Title.Label.Text;
            string xLabelText = originalPlotData.Axes.Bottom.Label.Text;
            string yLabelText = originalPlotData.Axes.Left.Label.Text;

            // 设置新图表的标题和标签
            newPlotData.Title(titleText);
            newPlotData.XLabel(xLabelText);
            newPlotData.YLabel(yLabelText);
            
            // 复制字体和样式设置
            newPlotData.Axes.Title.Label.FontName = originalPlotData.Axes.Title.Label.FontName;
            newPlotData.Axes.Title.Label.FontSize = originalPlotData.Axes.Title.Label.FontSize;
            newPlotData.Axes.Title.Label.Bold = originalPlotData.Axes.Title.Label.Bold;
            
            newPlotData.Axes.Bottom.Label.FontName = originalPlotData.Axes.Bottom.Label.FontName;
            newPlotData.Axes.Bottom.Label.FontSize = originalPlotData.Axes.Bottom.Label.FontSize;
            newPlotData.Axes.Bottom.Label.Italic = originalPlotData.Axes.Bottom.Label.Italic;
            
            newPlotData.Axes.Left.Label.FontName = originalPlotData.Axes.Left.Label.FontName;
            newPlotData.Axes.Left.Label.FontSize = originalPlotData.Axes.Left.Label.FontSize;
            newPlotData.Axes.Left.Label.Bold = originalPlotData.Axes.Left.Label.Bold;
            
            // 复制所有绘图对象
            foreach (var plottable in originalPlotData.PlottableList)
            {
                try
                {
                    // 根据不同的绘图类型进行复制
                    if (plottable is Scatter scatter)
                    {
                        var newScatter = newPlotData.Add.Scatter(scatter.Data);
                        newScatter.LegendText = scatter.LegendText;
                        newScatter.LineStyle.Pattern = scatter.LineStyle.Pattern;
                        newScatter.LineStyle.Width = scatter.LineStyle.Width;
                        newScatter.LineStyle.Color = scatter.LineStyle.Color;
                    }
                    else if (plottable is ScottPlot.Plottables.LinePlot line)
                    {
                        var newLine = newPlotData.Add.Line(line.Line);
                        newLine.LegendText = line.LegendText;
                        newLine.LineStyle.Pattern = line.LineStyle.Pattern;
                        newLine.LineStyle.Width = line.LineStyle.Width;
                        newLine.LineStyle.Color = line.LineStyle.Color;
                    }
                    // 可以添加更多绘图类型的处理
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"复制绘图对象时发生错误: {ex.Message}");
                }
            }
            
            // 复制坐标轴设置
            try
            {
                newPlotData.Axes.SetLimits(
                    originalPlotData.Axes.Bottom.Min, 
                    originalPlotData.Axes.Bottom.Max,
                    originalPlotData.Axes.Left.Min, 
                    originalPlotData.Axes.Left.Max);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"复制坐标轴设置时发生错误: {ex.Message}");
            }

            newPlot.Plot.Font.Automatic();
            newPlot.Plot.Axes.AutoScale();
            // 刷新图表
            newPlot.Refresh();
            
            return newPlot;
        }
    }
} 