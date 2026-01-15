using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace CurveCollect.APP.Views.Controls
{
    public partial class SimplePlotPopup : Window
    {
        public SimplePlotPopup()
        {
            InitializeComponent();
            
            // 绑定关闭按钮事件
            CloseButton.Click += (sender, e) => Close();
        }

        public SimplePlotPopup(object plotContent) : this()
        {
            PlotContentPresenter.Content = plotContent;
        }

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
    }
} 