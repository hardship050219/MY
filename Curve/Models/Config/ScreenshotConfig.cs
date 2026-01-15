using System.ComponentModel;

namespace CurveCollect.APP.Models.Config
{
    /// <summary>
    /// 截图配置
    /// </summary>
    public class ScreenshotConfig : INotifyPropertyChanged
    {
        private string _rootDirectory = @"D:\Screenshots";
        private int _daysToKeep = 30;
        private bool _enableAutoCleanup = true;

        /// <summary>
        /// 截图保存根目录
        /// </summary>
        public string RootDirectory
        {
            get => _rootDirectory;
            set
            {
                if (_rootDirectory != value)
                {
                    _rootDirectory = value;
                    OnPropertyChanged(nameof(RootDirectory));
                }
            }
        }

        /// <summary>
        /// 截图文件保留天数
        /// </summary>
        public int DaysToKeep
        {
            get => _daysToKeep;
            set
            {
                if (_daysToKeep != value)
                {
                    _daysToKeep = value;
                    OnPropertyChanged(nameof(DaysToKeep));
                }
            }
        }

        /// <summary>
        /// 是否启用自动清理过期截图
        /// </summary>
        public bool EnableAutoCleanup
        {
            get => _enableAutoCleanup;
            set
            {
                if (_enableAutoCleanup != value)
                {
                    _enableAutoCleanup = value;
                    OnPropertyChanged(nameof(EnableAutoCleanup));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
