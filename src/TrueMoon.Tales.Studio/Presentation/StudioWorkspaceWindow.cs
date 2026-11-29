using TrueMoon.Argentis;
using TrueMoon.Argentis.Input;
using TrueMoon.Argentis.Layout;
using TrueMoon.Argentis.Views;
using TrueMoon.Argentis.Windows;
using TrueMoon.Dependencies;
using TrueMoon.Tales.Studio.Backend;
using TrueMoon.Tales.Studio.Configuration;
using TrueMoon.Tales.Studio.Presentation.Project;
using TrueMoon.Tales.Studio.Presentation.Projects;
using TrueMoon.Tales.Studio.Presentation.Scene;

namespace TrueMoon.Tales.Studio.Presentation;

internal sealed record StudioWorkspaceArguments(ProjectCatalog Catalog, bool OpenEmptyWorkspace,
    StudioUiPreferences? Preferences, string? ExecutablePath = null);

internal interface IStudioWorkspaceWindow : IView
{
    StudioUiPreferences? Preferences { get; }
    void AttachTitleBar(WindowTitleBar title);
    Task AttachProjectAsync(IApp project);
    Task DetachProjectAsync(IApp project);
    void RequestProjects();
    Task DrainAsync();
}

internal sealed class StudioWorkspaceWindowFactory(IFactory<IProjectPickerView, ProjectPickerArguments> picker)
    : IFactory<IStudioWorkspaceWindow, StudioWorkspaceArguments>
{
    public IStudioWorkspaceWindow Create(StudioWorkspaceArguments arguments) => new StudioWorkspaceWindow(arguments, picker);
}

internal sealed class StudioWorkspaceWindow : Window<ISceneViewModel>, IStudioWorkspaceWindow, IUiFrameParticipant
{
    private readonly IFactory<IProjectPickerView, ProjectPickerArguments> _picker;
    private readonly ProjectCatalog _catalog;
    private readonly string? _executablePath;
    private readonly CancellationTokenSource _closing = new();
    private readonly CancellationToken _token;
    private Task<(ProjectEntry? Project, string? Notice)>? _emptyWorkspace;
    private Task<string?>? _route;
    private ProjectEntry? _previous;
    private WindowTitleBar? _titleBar;
    private bool _returning;
    private volatile bool _disposing;

    public StudioUiPreferences? Preferences { get; }
    internal IApp? ProjectApp { get; private set; }

    internal StudioWorkspaceWindow(StudioWorkspaceArguments arguments, IFactory<IProjectPickerView, ProjectPickerArguments> picker)
    {
        _picker = picker;
        _catalog = arguments.Catalog;
        _executablePath = arguments.ExecutablePath;
        _token = _closing.Token;
        Preferences = arguments.Preferences;
        Title = SceneViewModel.DefaultWindowTitle;
        this.Bind(Window.TitleProperty, this, static (ISceneViewModel model) => model.WindowTitle);
        StudioPresentation.ObserveSceneTheme(this);
        ClientSize = new(1280, 820);
        Closing += ConfirmCloseAsync;
        Preferences?.Attach(this, StudioUiWindow.Workspace);
        if (arguments.OpenEmptyWorkspace)
        {
            ShowMessage("Читаю список проектов…");
            _emptyWorkspace = Task.Run(() => ProjectPickerApplication.PrepareEmptyWorkspaceAsync(_catalog, _token), _token);
        }
        else ShowPicker(Preferences?.Notice);
    }

    public void AttachTitleBar(WindowTitleBar title)
    {
        _titleBar = title;
        UpdateTitleBar();
        if (Preferences is not null) StudioUiPreferences.ApplyTheme(this, Preferences.Current.Theme);
    }

    public bool NeedsFrame => _emptyWorkspace is not null || _route is not null && (ProjectApp is null || _route.IsCompleted);

    public void AdvanceFrame(TimeSpan elapsed, IInputContext context)
    {
        if (_emptyWorkspace is { IsCompleted: true } initial)
        {
            _emptyWorkspace = null;
            var prepared = initial.GetAwaiter().GetResult();
            if (prepared.Project is { } project) BeginOpen(project);
            else ShowPicker(prepared.Notice ?? Preferences?.Notice);
        }
        if (_route is not { IsCompleted: true } route) return;
        _route = null;
        var notice = route.GetAwaiter().GetResult();
        ShowPicker(notice);
    }

    private void BeginOpen(ProjectEntry entry)
    {
        if (_route is not null) return;
        _previous = entry;
        ShowMessage("Открываю проект…");
        _route = Task.Run(() => ProjectPickerApplication.OpenSelectedAsync(_catalog, entry, _token,
            executablePath: _executablePath, workspace: this), _token);
    }

    public Task AttachProjectAsync(IApp project) => OnOwnerAsync(() =>
    {
        if (ProjectApp is not null) throw new InvalidOperationException("The previous project view is still attached.");
        var services = project.Services;
        Element view = services.Resolve<BackendOptions>()!.WriteEnabled
            ? (View)services.Resolve<IFactory<ISceneView>>()!.Create()!
            : (View)services.Resolve<IFactory<IProjectPreviewView>>()!.Create()!;
        ProjectApp = project;
        _returning = false;
        Show(view, SceneViewModel.DefaultWindowTitle);
    });

    public async Task DetachProjectAsync(IApp project)
    {
        try
        {
            await OnOwnerAsync(() =>
            {
                if (!ReferenceEquals(ProjectApp, project)) return;
                ProjectApp = null;
                ShowMessage("Закрываю сессию проекта…");
            }).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (_token.IsCancellationRequested) { }
    }

    private Task OnOwnerAsync(Action work)
    {
        if (_token.IsCancellationRequested) return Task.FromCanceled(_token);
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Dispatch(() =>
        {
            if (_disposing) return;
            try { work(); done.TrySetResult(); }
            catch (Exception error) { done.TrySetException(error); }
        });
        return done.Task.WaitAsync(_token);
    }

    public void RequestProjects()
    {
        if (ProjectApp is not { } project || _returning) return;
        if (Child is ISceneView editor && !editor.ConfirmClose(WindowCloseReason.Application, RequestProjects)) return;
        if (Child is IProjectPreviewView { CanLeave: false }) return;
        _returning = true;
        project.Services.Resolve<IAppLifetime>()!.Cancel();
    }

    private Task<bool> ConfirmCloseAsync(WindowCloseReason reason) => Child switch
    {
        ISceneView editor => Task.FromResult(editor.ConfirmClose(reason, RequestWindowClose)),
        IProjectPreviewView preview => preview.WaitForUpgradeOnShutdownAsync(reason),
        IProjectPickerView picker => Task.FromResult(picker.CanLeave),
        _ => Task.FromResult(true)
    };

    private void RequestWindowClose() => _ = RequestCloseAsync();

    private void ShowPicker(string? notice) =>
        Show((View)_picker.Create(new(_catalog, BeginOpen, _previous, notice)), "Проекты · TrueMoon Tales Studio");

    private void ShowMessage(string message) =>
        Show(new Border().Configure(border => border.Padding = new Thickness(24)).Content(new Text(message)), SceneViewModel.DefaultWindowTitle);

    private void Show(Element screen, string title)
    {
        var previous = Child;
        try
        {
            ClearHeader();
            SetContent(screen);
            DataContext = (screen as ISceneView)?.DataContext;
            Title = DataContext?.WindowTitle ?? title;
            UpdateTitleBar();
        }
        finally
        {
            if (!ReferenceEquals(previous, Child)) previous?.Dispose();
            if (screen.Parent is null && !screen.IsDisposed) screen.Dispose();
        }
    }

    private void UpdateTitleBar()
    {
        if (_titleBar is not { } title) return;
        if (title.Parent is WindowFrame frame) frame.TitleBarOverContent = Child is ISceneView;
        if (Child is not ISceneView editor) return;
        var header = (View)editor.CreateTitleBar(RequestProjects);
        try { title.SetHeader(header); }
        finally { if (header.Parent is null && !header.IsDisposed) header.Dispose(); }
    }

    private void ClearHeader()
    {
        if (_titleBar is not { IsDisposed: false, HeaderContent: { } previous }) return;
        try { _titleBar.SetHeader(null); }
        finally { if (previous.Parent is null && !previous.IsDisposed) previous.Dispose(); }
    }

    public override void Dispose()
    {
        if (IsDisposed) return;
        _disposing = true;
        DataContext = null;
        // The enclosing Alloy frame owns its header and disposes it with the window.
        try { base.Dispose(); }
        finally { _closing.Cancel(); }
    }

    // Alloy has disposed the screen on its owner thread before the application drains its project App.
    public async Task DrainAsync()
    {
        try
        {
            if (_emptyWorkspace is not null) await _emptyWorkspace.ConfigureAwait(false);
            if (_route is not null) await _route.ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (_token.IsCancellationRequested) { }
        finally { _closing.Dispose(); }
    }
}
