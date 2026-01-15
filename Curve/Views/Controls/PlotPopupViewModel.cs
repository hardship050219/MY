using System;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CurveCollect.APP.Views.Controls
{
    public partial class PlotPopupViewModel : ObservableObject
    {
        [ObservableProperty]
        private object _plotContent;

        [ObservableProperty]
        private Window _parentWindow;

        [ObservableProperty]
        private object _originalContent;

        public PlotPopupViewModel()
        {
            RestoreCommand = new RelayCommand(ExecuteRestore);
            CloseCommand = new RelayCommand(ExecuteClose);
        }

        public IRelayCommand RestoreCommand { get; }
        public IRelayCommand CloseCommand { get; }

        private void ExecuteRestore()
        {
            try
            {
                // 还原到原始窗口
                if (ParentWindow != null && OriginalContent != null)
                {
                    // 这里需要根据具体的实现方式来还原内容
                    // 可以通过事件或回调来通知父窗口还原内容
                    RestoreRequested?.Invoke(this, OriginalContent);
                }
                
                // 关闭弹出窗口
                CloseCurrentWindow();
            }
            catch (Exception ex)
            {
                // 可以添加日志记录
                System.Diagnostics.Debug.WriteLine($"还原窗口时发生错误: {ex.Message}");
            }
        }

        private void ExecuteClose()
        {
            try
            {
                CloseCurrentWindow();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"关闭窗口时发生错误: {ex.Message}");
            }
        }

        private void CloseCurrentWindow()
        {
            // 通过事件通知父窗口关闭当前窗口
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        // 事件，用于通知父窗口需要还原内容
        public event EventHandler<object> RestoreRequested;
        
        // 事件，用于通知父窗口关闭窗口
        public event EventHandler CloseRequested;
    }
} 