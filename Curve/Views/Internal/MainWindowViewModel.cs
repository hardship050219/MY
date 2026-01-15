// ReSharper disable CheckNamespace


using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using ZC.IOC;

namespace CurveCollect.APP.Views;

public partial class MainWindowViewModel : ViewModelBase
{
	[ObservableProperty] private Control? _view;

	[Inject]
	public void Initialize(CurveMainPage view)
	{
		View = view;
	}
}