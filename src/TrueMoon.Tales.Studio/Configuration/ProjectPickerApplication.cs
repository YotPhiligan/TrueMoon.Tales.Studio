using TrueMoon.Alloy.Hosting;
using TrueMoon.Alloy.Runtime;
using TrueMoon.Argentis;
using TrueMoon.Argentis.Views;
using TrueMoon.Argentis.Windows;
using TrueMoon.Dependencies;
using TrueMoon.Tales.Studio.Backend;
using TrueMoon.Tales.Studio.Presentation;
using TrueMoon.Tales.Studio.Presentation.Project;
using TrueMoon.Tales.Studio.Presentation.Projects;

namespace TrueMoon.Tales.Studio.Configuration;

internal static class ProjectPickerApplication
{
    internal static async Task RunAsync(string config, bool openEmptyWorkspace, CancellationToken token)
    {
        IStudioWorkspaceWindow? workspace = null;
        await using var preferences = StudioUiPreferences.OpenDefault();
        await using var app = BuildWorkspace(new ProjectCatalog(config), openEmptyWorkspace, preferences, window => workspace = window);
        try
        {
            await app.StartAsync(token).ConfigureAwait(false);
            await app.Services.Resolve<HostedUiWindow>()!.Completion.WaitAsync(token).ConfigureAwait(false);
        }
        finally
        {
            try { await app.StopAsync().ConfigureAwait(false); }
            finally { if (workspace is not null) await workspace.DrainAsync().ConfigureAwait(false); }
        }
    }

    internal static async Task<(ProjectEntry? Project, string? Notice)> PrepareEmptyWorkspaceAsync(ProjectCatalog catalog,
        CancellationToken token)
    {
        try
        {
            var listing = await catalog.ReadAsync(token).ConfigureAwait(false);
            if (listing is not { Items.Length: 0, Notices.Length: 0 }) return (null, null);
            var project = await catalog.CreateAsync(new("Без названия", 1280, 736, 24), token).ConfigureAwait(false);
            return (project, null);
        }
        catch (Exception error) when (ProjectCatalog.IsDataError(error))
        { return (null, $"Не удалось начать новый проект — {error.Message}"); }
    }

    internal static IApp BuildWorkspace(ProjectCatalog catalog, bool openEmptyWorkspace = false,
        StudioUiPreferences? preferences = null, Action<IStudioWorkspaceWindow>? created = null) =>
        App.Build(context => context.Services(services => services
            .Singleton<IFactory<IProjectPickerView, ProjectPickerArguments>, ProjectPickerViewFactory>()
            .Singleton<IFactory<IStudioWorkspaceWindow, StudioWorkspaceArguments>, StudioWorkspaceWindowFactory>())
        .UsePresentation(resolver =>
        {
            var factory = resolver.Resolve<IFactory<IStudioWorkspaceWindow, StudioWorkspaceArguments>>();
            var window = factory.Create(new(catalog, openEmptyWorkspace, preferences));
            created?.Invoke(window);
            return (View)window;
        }, options => options.UseSkiaOpenGL().ConfigurePresenters(StudioPresentation.ConfigurePresenters)
            .UseSilkWindow(ConfigureWorkspaceWindow)));

    internal static void ConfigureWorkspaceWindow(SilkUiWindowOptions window)
    {
        window.Title = "TrueMoon · Tales Studio";
        window.Width = 1280;
        window.Height = 820;
        window.Appearance = new WindowAppearance { Decorated = false };
        window.UseSystemAccentBorder = true;
        window.Chrome = new WindowChromeOptions { NativeDrag = true, NativeSnapLayouts = true, MinimumSize = new(880, 640) };
        window.ConfigureDefaultTitleBar = (title, content, _) => ((IStudioWorkspaceWindow)content).AttachTitleBar(title);
    }

    internal static async Task<string?> OpenSelectedAsync(ProjectCatalog catalog, ProjectEntry selected,
        CancellationToken token, Action<IApp>? externalHost = null, string? executablePath = null,
        IStudioWorkspaceWindow? workspace = null)
    {
        var current = selected;
        var migrated = false;
        TaskCompletionSource<ProjectEntry>? handoff = null;
        try
        {
            while (true)
            {
                var (options, entry) = await catalog.PrepareAsync(current, token).ConfigureAwait(false);
                handoff = entry.Availability == ProjectAvailability.MigrationRequired
                    ? new(TaskCreationOptions.RunContinuationsAsynchronously) : null;
                ProjectFormatUpgrade? upgrade = null;
                if (handoff is { } destination)
                {
                    upgrade = new(entry.Directory!,
                        (snapshot, cancellation) => UpgradeAsync(catalog, entry, snapshot, cancellation, executablePath),
                        updated => destination.TrySetResult(updated));
                }
                else if (entry.OpensReadOnly && entry.Schema == 1)
                    upgrade = new(entry.Directory!, null, _ => { });

                var notice = await OpenProjectAsync(options with { ExecutablePath = executablePath }, () => catalog.Remember(entry),
                    token, externalHost, workspace, upgrade, handoff?.Task).ConfigureAwait(false);
                if (handoff?.Task.IsCompletedSuccessfully != true)
                    return migrated && notice is not null ? EditorRetry(notice) : notice;

                current = handoff.Task.Result;
                migrated = true;
                if (current is not { Schema: 2, CanOpen: true, OpensReadOnly: false })
                    return EditorRetry(current.Details);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
        catch (Exception error)
        {
            return migrated || handoff?.Task.IsCompletedSuccessfully == true ? EditorRetry(error.Message) :
                $"Не удалось открыть «{selected.Name}» — {error.Message}";
        }

        static string EditorRetry(string message) => $"Формат обновлён. Откройте редактор из списка проектов. {message}";
    }

    private static Task<ProjectEntry> UpgradeAsync(ProjectCatalog catalog, ProjectEntry entry, OpenedBackendProject observed,
        CancellationToken token, string? executablePath)
    {
        if (observed.SchemaVersion != 1 || observed.Project.Id != entry.Id)
            throw new InvalidDataException("Открытый проект изменился. Выберите проект заново.");
        return catalog.MaintainAsync(entry with { Revision = observed.Project.Revision, Fingerprint = observed.Fingerprint },
            token, executablePath);
    }

    private static async Task<string?> OpenProjectAsync(BackendOptions options, Action remember,
        CancellationToken token, Action<IApp>? externalHost, IStudioWorkspaceWindow? workspace,
        ProjectFormatUpgrade? upgrade, Task<ProjectEntry>? upgraded)
    {
        var opened = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var app = App.Build(context =>
        {
            context.UseProjectBackend(options, child: false);
            if (options.WriteEnabled)
                context.UseBackendScene(error => opened.TrySetResult(error), workspace?.Preferences);
            else context.UseProjectWindow(error => opened.TrySetResult(error), nativeWindow: false, upgrade: upgrade,
                returnToProjects: workspace is null ? null : workspace.RequestProjects);
        });
        try
        {
            await app.StartAsync(token).ConfigureAwait(false);
            externalHost?.Invoke(app);
            if (workspace is not null) await workspace.AttachProjectAsync(app).ConfigureAwait(false);
            var stopped = app.Services.Resolve<IAppLifetimeHandler>()!.WaitAsync(token);
            var closing = upgraded is null ? Task.WhenAny([stopped]) : Task.WhenAny(stopped, upgraded);
            using var readiness = CancellationTokenSource.CreateLinkedTokenSource(token);
            readiness.CancelAfter(TimeSpan.FromSeconds(45));
            await Task.WhenAny(opened.Task, closing).WaitAsync(readiness.Token).ConfigureAwait(false);
            if (!opened.Task.IsCompleted)
            {
                var ended = await closing.ConfigureAwait(false);
                await ended.ConfigureAwait(false);
                return null;
            }

            var failure = await opened.Task.ConfigureAwait(false);
            if (failure is not null) return failure;
            string? notice = null;
            try { remember(); }
            catch (Exception error) when (ProjectCatalog.IsDataError(error))
            { notice = $"Проект открыт. Список недавних не сохранён — {error.Message}"; }
            var finished = await closing.WaitAsync(token).ConfigureAwait(false);
            await finished.ConfigureAwait(false);
            return notice;
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        { return "Истекло время открытия проекта. Попробуйте открыть его снова."; }
        finally
        {
            try { if (workspace is not null) await workspace.DetachProjectAsync(app).ConfigureAwait(false); }
            finally { await app.StopAsync().ConfigureAwait(false); }
        }
    }
}
