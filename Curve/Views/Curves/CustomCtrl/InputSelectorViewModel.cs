using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CurveCollect.APP.Views.Curves.CustomCtrl;

public partial class InputSelectorViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _inputText;
 
    [ObservableProperty]
    private bool _isChecked;

    [ObservableProperty]
    private string barcode;

    [ObservableProperty]
    private bool isError = true;
    
    [ObservableProperty]
    private string err;
    
    public event Action<string> OnInputBarcodeFinish; 
    
    [ObservableProperty]
    private IBrush barcodeColor = Brushes.Red;
    
    public bool IsScanFinish { get; set; }
    
    
    [RelayCommand]
    private void ConfirmInput()
    {
        Barcode = InputText;
        InputText = "";
        //扫码校验
        var barcode = Barcode;
        Err = "NG";
        IsError = true;
        OnInputBarcodeFinish?.Invoke(barcode);
        //回写PLC结果
        // 可以触发事件、调用服务、更新状态等
    }

    public InputSelectorViewModel()
    {
        // 初始化颜色
        UpdateBarcodeColor();
    }
    
    /// <summary>
    /// 当 IsError 属性改变后调用
    /// </summary>
    partial void OnIsErrorChanged(bool value)
    {
        UpdateBarcodeColor();
    }
    
    /// <summary>
    /// 更新条码颜色
    /// </summary>
    private void UpdateBarcodeColor()
    {
        BarcodeColor = IsError ? Brushes.Red : Brushes.Green;
    }

    /// <summary>
    /// 线程安全的清空条码内容
    /// ✅ 使用Dispatcher确保在UI线程上执行
    /// </summary>
    public void ClearBarcode()
    {
        try
        {
            // ✅ 在UI线程上执行，确保线程安全
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                IsScanFinish = false;
                Barcode = string.Empty;
                InputText = string.Empty;
                IsError = true;
                Err = string.Empty;
            });
        }
        catch (Exception ex)
        {
            // 异常处理，防止线程安全问题导致应用崩溃
            System.Diagnostics.Debug.WriteLine($"清空条码异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 线程安全的清空条码内容（同步版本）
    /// ✅ 直接在当前线程执行，如果已在UI线程则立即执行
    /// </summary>
    public void ClearBarcodeSync()
    {
        try
        {
            // ✅ 检查是否在UI线程，如果是则直接执行，否则使用Dispatcher
            if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
            {
                // 已在UI线程，直接执行
                Barcode = string.Empty;
                InputText = string.Empty;
                IsError = true;
                Err = string.Empty;
            }
            else
            {
                // 不在UI线程，使用Dispatcher
                Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                {
                    Barcode = string.Empty;
                    InputText = string.Empty;
                    IsError = true;
                    Err = string.Empty;
                }).Wait();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"清空条码异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 线程安全的设置条码内容
    /// ✅ 使用Dispatcher确保在UI线程上执行
    /// </summary>
    public void SetBarcode(string barcodeValue)
    {
        try
        {
            if (string.IsNullOrEmpty(barcodeValue))
            {
                ClearBarcode();
                return;
            }

            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                Barcode = barcodeValue;
                InputText = string.Empty;
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"设置条码异常: {ex.Message}");
        }
    }
}
