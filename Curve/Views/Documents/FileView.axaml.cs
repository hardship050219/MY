using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CurveCollect.APP.Views.Documents;

public partial class FileView : UserControl
{
    public FileView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
