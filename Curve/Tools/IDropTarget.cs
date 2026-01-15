using Avalonia.Input;

namespace CurveCollect.APP.Tools;

public interface IDropTarget
{
	void DragOver(object? sender, DragEventArgs e);
	void Drop(object? sender, DragEventArgs e);
}