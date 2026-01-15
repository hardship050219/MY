using Avalonia;
using Avalonia.Controls;

namespace CurveCollect.APP.Views.Curves;

public partial class SingleHeadMainPage : UserControl
{
	public static readonly StyledProperty<string> DataPanelClassProperty = AvaloniaProperty.Register<SingleHeadMainPage, string>(
		nameof(DataPanelClass), defaultValue: "data-panel");

	public string DataPanelClass
	{
		get => GetValue(DataPanelClassProperty);
		set 
		{
			SetValue(DataPanelClassProperty, value);
			UpdateDataPanelClasses();
		}
	}

	public SingleHeadMainPage()
	{
		InitializeComponent();
		DataPanelClassProperty.Changed.AddClassHandler<SingleHeadMainPage>((s, e) => s.UpdateDataPanelClasses());
	}

	private void UpdateDataPanelClasses()
	{
		if (DataPanel != null)
		{
			DataPanel.Classes.Clear();
			DataPanel.Classes.Add(DataPanelClass);
		}
	}
}