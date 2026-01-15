using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace CurveCollect.APP.Views.Controls
{
    public partial class PlotPopupWindow : Window
    {
        public PlotPopupWindow()
        {
            InitializeComponent();
        }

        public PlotPopupWindow(object plotContent) : this()
        {
            if (DataContext is PlotPopupViewModel viewModel)
            {
                viewModel.PlotContent = plotContent;
            }
        }

        public bool IsClosed { get; private set; }

        protected override void OnLoaded(RoutedEventArgs e)
        {
            base.OnLoaded(e);
            
            // 设置窗口位置为屏幕中心
            var screen = Screens.Primary;
            if (screen != null)
            {
                var centerX = (screen.Bounds.Width - Width) / 2;
                var centerY = (screen.Bounds.Height - Height) / 2;
                Position = new PixelPoint((int)centerX, (int)centerY);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            IsClosed = true;
            base.OnClosed(e);
        }
    }
} 