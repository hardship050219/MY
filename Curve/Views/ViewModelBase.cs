using CommunityToolkit.Mvvm.ComponentModel;

namespace CurveCollect.APP.Views;

public class ViewModelBase : ObservableObject
{
	private string? _bindViewKey;
	public string? GetBindViewKey() => _bindViewKey;
	public void SetBindViewKey(string? value) => _bindViewKey = value;
}