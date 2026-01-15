using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Notifications;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CurveCollect.APP.ViewModels;
using CurveCollect.APP.ViewModels.Documents;
using Dock.Model.Controls;
using Dock.Model.Core;
using Ursa.Themes.Semi;
using ZC.IOC;

// ReSharper disable CheckNamespace

namespace CurveCollect.APP.Views;

public partial class MainViewViewModel : ViewModelBase
{
    private readonly IFactory? _factory;
    [ObservableProperty] private IRootDock? _layout;

    [ObservableProperty] private string? _footerText = "Settings";

    [ObservableProperty] private bool _isCollapsed;

    [ObservableProperty] private ObservableCollection<Control> _pages = [];


    public MainViewViewModel()
    {
        _factory = new NotepadFactory();
        Layout = _factory?.CreateLayout();
        if (Layout is not null)
        {
            _factory?.InitLayout(Layout);
        }
    }

    #region MenusAndNavigation

    [ObservableProperty] private object? _content;
    public required MenuAndNavigationViewModel MenusAndNavigation
    {
        get; init;
    }

    #endregion


    public bool IsDesignTimeInitialized
    {
        get; set;
    }

    public int UiVersion
    {
        get; set;
    }

    public IDisposable? ReflushUiTask
    {
        get; set;
    }

    public DateTime UiReflushTime
    {
        get; set;
    }

    [Inject]
    public void Initialize()
    {
        MenusAndNavigation.ContentChanged += (content) => Content = content;
        WeakReferenceMessenger.Default.Register<MainViewViewModel, object>(this, MenusAndNavigation.OnNavigation);
    }


    [RelayCommand]
    private void RemoveTab()
    {
    }


    partial void OnIsCollapsedChanged(bool value)
    {
        FooterText = value ? null : "Settings";
    }


    [RelayCommand]
    private void OnUiReflush()
    {
        if (Design.IsDesignMode && IsDesignTimeInitialized == false)
        {
            OnDesignTime();
            IsDesignTimeInitialized = true;
        }

        UiReflushTime = DateTime.Now;
        ReflushUiTask ??= DispatcherTimer.Run(ReflushInfos, TimeSpan.FromMilliseconds(500));
    }

    private void OnDesignTime()
    {
    }

    private bool ReflushInfos()
    {
        if (Design.IsDesignMode)
        {
            goto ReturnCheck;
        }

        unchecked
        {
            UiVersion++;
        }


ReturnCheck:
        ;
        var isContinue = (DateTime.Now - UiReflushTime) < TimeSpan.FromMilliseconds(2000);
        if (isContinue == false)
            ReflushUiTask = null;
        return isContinue;
    }


    #region Theme

    [ObservableProperty] private ThemeItem? _selectedTheme;

    public ObservableCollection<ThemeItem> Themes
    {
        get;
    } =
    [
        new("Default", ThemeVariant.Default),
        new("Light", ThemeVariant.Light),
        new("Dark", ThemeVariant.Dark),
        new("Aquatic", SemiTheme.Aquatic),
        new("Desert", SemiTheme.Desert),
        new("Dusk", SemiTheme.Dusk),
        new("NightSky", SemiTheme.NightSky)
    ];


    partial void OnSelectedThemeChanged(ThemeItem? oldValue, ThemeItem? newValue)
    {
        if (newValue is null)
            return;
        var app = Avalonia.Application.Current;
        if (app is null) return;
        app.RequestedThemeVariant = newValue.Theme;
        MainWindow.NotificationManager?.Show(
            new Notification("Theme changed", $"Theme changed to {newValue.Name}"),
            type: NotificationType.Success,
            classes: ["Light"]);
    }

    #endregion

    #region dock


    private Encoding GetEncoding(string path)
    {
        using var reader = new StreamReader(path, Encoding.Default, true);
        if (reader.Peek() >= 0)
        {
            reader.Read();
        }

        return reader.CurrentEncoding;
    }

    private FileViewModel OpenFileViewModel(string path)
    {
        var encoding = GetEncoding(path);
        string text = File.ReadAllText(path, encoding);
        string title = Path.GetFileName(path);
        return new FileViewModel()
        {
            Path = path,
            Title = title,
            Text = text,
            Encoding = encoding.WebName
        };
    }

    private void SaveFileViewModel(FileViewModel fileViewModel)
    {
        File.WriteAllText(fileViewModel.Path, fileViewModel.Text, Encoding.GetEncoding(fileViewModel.Encoding));
    }

    private void UpdateFileViewModel(FileViewModel fileViewModel, string path)
    {
        fileViewModel.Path = path;
        fileViewModel.Title = Path.GetFileName(path);
    }

    private void AddFileViewModel(FileViewModel fileViewModel)
    {
        var files = _factory?.GetDockable<IDocumentDock>("Files");
        if (Layout is { } && files is { })
        {
            _factory?.AddDockable(files, fileViewModel);
            _factory?.SetActiveDockable(fileViewModel);
            _factory?.SetFocusedDockable(Layout, fileViewModel);
        }
    }

    private FileViewModel? GetFileViewModel()
    {
        var files = _factory?.GetDockable<IDocumentDock>("Files");
        return files?.ActiveDockable as FileViewModel;
    }

    private FileViewModel GetUntitledFileViewModel()
    {
        return new FileViewModel
        {
            Path = string.Empty,
            Title = "Untitled",
            Text = "",
            Encoding = Encoding.Default.WebName
        };
    }

    public void CloseLayout()
    {
        if (Layout is IDock dock)
        {
            if (dock.Close.CanExecute(null))
            {
                dock.Close.Execute(null);
            }
        }
    }

    public void FileNew()
    {
        var untitledFileViewModel = GetUntitledFileViewModel();
        AddFileViewModel(untitledFileViewModel);
    }

    public async void FileOpen()
    {
        var dlg = new OpenFileDialog
        {
            Filters = new List<FileDialogFilter>
            {
                new() { Name = "Text document", Extensions = { "txt" } },
                new() { Name = "All", Extensions = { "*" } }
            },
            AllowMultiple = true
        };
        var window = GetWindow();
        if (window is null)
        {
            return;
        }

        var result = await dlg.ShowAsync(window);
        if (result is { Length: > 0 })
        {
            foreach (var path in result)
            {
                if (!string.IsNullOrEmpty(path))
                {
                    var untitledFileViewModel = OpenFileViewModel(path);
                    AddFileViewModel(untitledFileViewModel);
                }
            }
        }
    }

    public async void FileSave()
    {
        if (GetFileViewModel() is { } fileViewModel)
        {
            if (string.IsNullOrEmpty(fileViewModel.Path))
            {
                await FileSaveAsImpl(fileViewModel);
            }
            else
            {
                SaveFileViewModel(fileViewModel);
            }
        }
    }

    public async void FileSaveAs()
    {
        if (GetFileViewModel() is { } fileViewModel)
        {
            await FileSaveAsImpl(fileViewModel);
        }
    }

    private async Task FileSaveAsImpl(FileViewModel fileViewModel)
    {
        var dlg = new SaveFileDialog
        {
            Filters = new List<FileDialogFilter>
            {
                new() { Name = "Text document", Extensions = { "txt" } },
                new() { Name = "All", Extensions = { "*" } }
            },
            InitialFileName = fileViewModel.Title,
            DefaultExtension = "txt"
        };
        var window = GetWindow();
        if (window is null)
        {
            return;
        }

        var result = await dlg.ShowAsync(window);
        if (result is { })
        {
            if (!string.IsNullOrEmpty(result))
            {
                UpdateFileViewModel(fileViewModel, result);
                SaveFileViewModel(fileViewModel);
            }
        }
    }

    public void FileExit()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {
            desktopLifetime.Shutdown();
        }
    }

    public void DragOver(object? sender, DragEventArgs e)
    {
        if (!e.Data.Contains(DataFormats.Files))
        {
            e.DragEffects = DragDropEffects.None;
            e.Handled = true;
        }
    }

    public void Drop(object? sender, DragEventArgs e)
    {
        if (e.Data.Contains(DataFormats.Files))
        {
            var result = e.Data.GetFileNames();
            if (result is { })
            {
                foreach (var path in result)
                {
                    if (!string.IsNullOrEmpty(path))
                    {
                        var untitledFileViewModel = OpenFileViewModel(path);
                        AddFileViewModel(untitledFileViewModel);
                    }
                }
            }

            e.Handled = true;
        }
    }

    private Window? GetWindow()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {
            return desktopLifetime.MainWindow;
        }

        return null;
    }

    #endregion
}

public class ThemeItem(string name, ThemeVariant theme)
{
    public string Name { get; set; } = name;
    public ThemeVariant Theme { get; set; } = theme;
}