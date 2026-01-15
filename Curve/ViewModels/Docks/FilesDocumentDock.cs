using System.Text;
using CommunityToolkit.Mvvm.Input;
using CurveCollect.APP.ViewModels.Documents;
using Dock.Model.Mvvm.Controls;

namespace CurveCollect.APP.ViewModels.Docks;

public class FilesDocumentDock : DocumentDock
{
	public FilesDocumentDock()
	{
		CreateDocument = new RelayCommand(CreateNewDocument);
	}

	private void CreateNewDocument()
	{
		if (!CanCreateDocument)
		{
			return;
		}

		var document = new FileViewModel()
		{
			Path = string.Empty,
			Title = "Untitled",
			Text = "",
			Encoding = Encoding.Default.WebName
		};
		// var document = new HomePageViewModel();
		Factory?.AddDockable(this, document);
		Factory?.SetActiveDockable(document);
		Factory?.SetFocusedDockable(this, document);
	}
}