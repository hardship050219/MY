using Avalonia.Controls;
using CurveCollect.APP.Views.Dialogs;

namespace CurveCollect.APP.Views;

public static class WindowExtions
{
    public static async Task<bool> ShowConfirmAsync(this Window mainwindow, string title, string message)
    {
        var vm =new ConfirmDialogViewModel(title, message);
        var dialog = new ConfirmDialog()
        {
            DataContext = vm
        };
        var tcs = new TaskCompletionSource<bool>();
        vm.CloseAction =result=>{tcs.TrySetResult(result);dialog.Close();};
        await dialog.ShowDialog(mainwindow);
        return await tcs.Task;
    }
}