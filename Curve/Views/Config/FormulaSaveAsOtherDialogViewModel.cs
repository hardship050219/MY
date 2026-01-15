using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Irihi.Avalonia.Shared.Contracts;

namespace CurveCollect.APP.Views.Config;

public partial class FormulaSaveAsOtherDialogViewModel : ViewModelBase, IDialogContext
{
    [ObservableProperty] private string _name;

    public void Close()
    {
        Name = Name.Replace(" ", "");
        RequestClose?.Invoke(this, null);
    }

    public event EventHandler<object?>? RequestClose;

    [RelayCommand]
    public void Ok()
    {
        Close();
    }

    [RelayCommand]
    public void Cancel()
    {
        Name = "";
        Close();
    }
}