using TrueMoon.Alloy.Runtime;
using TrueMoon.Argentis;
using TrueMoon.Tales.Studio.Presentation.Shell;
using TrueMoon.Argentis.Editors;
using TrueMoon.Argentis.Input;
using TrueMoon.Argentis.Layout;
using TrueMoon.Argentis.Painting;
using TrueMoon.Argentis.Styling;
using TrueMoon.Argentis.Views;

namespace TrueMoon.Tales.Studio.Presentation.Projects;

internal sealed record ProjectPickerArguments(ProjectCatalog Catalog, Action<ProjectEntry> OpenProject,
    ProjectEntry? Previous = null, string? Notice = null,
    Func<ProjectEntry, CancellationToken, Task<ProjectEntry>>? Maintain = null);

internal interface IProjectPickerView : IView<IProjectPickerViewModel>
{
    bool CanLeave { get; }
}

internal sealed class ProjectPickerViewFactory : IFactory<IProjectPickerView, ProjectPickerArguments>
{
    private readonly ProjectPickerView.PickerStyle _style = new();

    public IProjectPickerView Create(ProjectPickerArguments arguments) =>
        ViewCreation.Prepare(new ProjectPickerView(new ProjectPickerViewModel(arguments), arguments.Notice), _style);
}

internal sealed class ProjectPickerView : View<IProjectPickerViewModel>, IProjectPickerView, IUiFrameParticipant, IUiInputObserver
{
    private enum FormMode { Create, OpenFolder, ProjectsFolder, Maintenance }

    private static readonly ViewStyleRole<Border> RowRole = new("studio.projects.row");
    private static readonly ViewStyleRole<Text> LocationRole = new("studio.projects.location");
    private static readonly ViewStyleRole<Text> MetadataRole = new("studio.projects.metadata");
    private readonly IProjectPickerViewModel _model;
    private readonly CancellationTokenSource _closing = new();
    private readonly Text _status = new(), _details = new(), _notices = new();
    private readonly VStack _list = new VStack().Configure(stack => stack.Spacing = 8);
    private readonly ScrollViewer _scroll;
    private readonly VStack _form;
    private readonly Text _formTitle = new(), _formPath = new(), _confirmation = new();
    private readonly VStack _newFields;
    private readonly VStack _folderFields;
    private readonly VStack _projectsFolderFields;
    private readonly StudioHeading _browseActions;
    private readonly HStack _formActions;
    private readonly List<(ProjectEntry Entry, Button Button)> _rows = [];
    private Task<ProjectListing>? _loading;
    private Task<ProjectEntry?>? _changing;
    private string? _projectsRoot;
    private bool _canChangeProjectsRoot;
    private bool _projectsRootSaved;
    private string? _openingError;
    private bool _restoreFocus;
    private FormMode _mode;
    private bool _focusForm;

    internal Button RefreshButton { get; } = new Button("Обновить список");
    internal Button OpenButton { get; } = new Button("Открыть");
    internal Button NewButton { get; } = new Button("Создать проект");
    internal Button OpenExistingButton { get; } = new Button("Открыть существующий проект");
    internal Button ProjectsFolderButton { get; } = new Button("Папка проектов");
    internal Button MaintenanceButton { get; } = new Button("");
    internal Button ConfirmButton { get; } = new Button("");
    internal Button CancelButton { get; } = new Button("Отмена");
    internal TextBox NameInput { get; } = new() { AccessibleName = "Название проекта" };
    internal TextBox FolderInput { get; } = new() { AccessibleName = "Путь к папке проекта или файлу .studio" };
    internal TextBox ProjectsFolderInput { get; } = new() { AccessibleName = "Путь к папке проектов" };
    internal TextBox WidthInput { get; } = new() { Value = "1280", AccessibleName = "Ширина" };
    internal TextBox HeightInput { get; } = new() { Value = "736", AccessibleName = "Высота" };
    internal TextBox FpsInput { get; } = new() { Value = "24", AccessibleName = "FPS" };
    internal IReadOnlyList<(ProjectEntry Entry, Button Button)> Rows => _rows;
    internal ProjectEntry? Selected => _model.Selected;
    internal string Status => _status.Value;
    public bool CanLeave => _changing is null;

    internal ProjectPickerView(IProjectPickerViewModel model, string? openingError)
    {
        _model = model;
        _openingError = openingError;
        NameInput.BindTwoWay(TextBox.ValueProperty, model, static data => data.Name);
        FolderInput.BindTwoWay(TextBox.ValueProperty, model, static data => data.Folder);
        ProjectsFolderInput.BindTwoWay(TextBox.ValueProperty, model, static data => data.ProjectsFolder);
        WidthInput.BindTwoWay(TextBox.ValueProperty, model, static data => data.Width);
        HeightInput.BindTwoWay(TextBox.ValueProperty, model, static data => data.Height);
        FpsInput.BindTwoWay(TextBox.ValueProperty, model, static data => data.Fps);

        RefreshButton.Click += StartRead;
        OpenButton.Tone = ControlTone.Accent;
        OpenButton.Click += Open;
        NewButton.Click += () => ShowForm(FormMode.Create);
        OpenExistingButton.Click += () => ShowForm(FormMode.OpenFolder);
        ProjectsFolderButton.Click += () => ShowForm(FormMode.ProjectsFolder);
        MaintenanceButton.Click += () => ShowForm(FormMode.Maintenance);
        ConfirmButton.Tone = ControlTone.Accent;
        ConfirmButton.Click += Confirm;
        CancelButton.Click += HideForm;
        var title = new Text("Проекты");
        title.FontSize = 26;
        var configuration = PathLabel(model.ConfigPath);
        configuration.AccessibleName = "Конфигурация: " + model.ConfigPath;
        var actions = new HStack().Configure(stack => stack.Spacing = 10).WithChildren(NewButton, OpenExistingButton, ProjectsFolderButton);
        var header = Stack(12, new StudioHeading(title, RefreshButton), actions, configuration, _notices);
        _browseActions = new(_details, new HStack().WithChildren(OpenButton, MaintenanceButton));
        _formActions = new HStack().Configure(stack => stack.Spacing = 10).WithChildren(ConfirmButton, CancelButton);
        _formActions.IsVisible = false;
        var footer = Stack(10, _status, _browseActions, _formActions);
        _newFields = Stack(10, new Text("Название"), NameInput,
            new StudioHeading(new Text("Ширина, пикселей"), WidthInput),
            new StudioHeading(new Text("Высота, пикселей"), HeightInput),
            new StudioHeading(new Text("Кадров в секунду"), FpsInput));
        _folderFields = Stack(10, new Text("Полный путь к папке проекта или файлу .studio"), FolderInput);
        _projectsFolderFields = Stack(10, new Text("Полный путь к существующей папке"), ProjectsFolderInput,
            new Text("Studio сможет создавать проекты и сохранять изменения в этой папке."));
        _formTitle.FontSize = 20;
        _form = Stack(14, _formTitle, _formPath.WithRole(LocationRole), _newFields, _folderFields, _projectsFolderFields, _confirmation);
        _form.IsVisible = false;
        _scroll = new ScrollViewer().Content(Stack(0, _list, _form));
        var layout = OwnDraft(new Border().Configure(border => border.Padding = new Thickness(24))
            .Content(new ProjectPickerLayout(header, _scroll, footer)));
        Content(model, ui => ui.Adopt(layout).Element);
        StartRead();
    }

    public bool NeedsFrame => _loading is not null || _changing is not null || _restoreFocus || _focusForm;

    private void StartRead()
    {
        if (_loading is not null || _changing is not null || _form.IsVisible) return;
        _restoreFocus = false;
        var token = _closing.Token;
        _loading = Task.Run(() => _model.ReadAsync(token), token);
        _status.Value = "Читаю список проектов…";
        _status.IsVisible = true;
        _status.HasError = false;
        RefreshButton.IsEnabled = false;
        _scroll.IsEnabled = false;
        OpenButton.IsEnabled = false;
        NewButton.IsEnabled = false;
        OpenExistingButton.IsEnabled = false;
        ProjectsFolderButton.IsEnabled = false;
        MaintenanceButton.IsEnabled = false;
    }

    public void AdvanceFrame(TimeSpan elapsed, IInputContext context)
    {
        if (_focusForm)
        {
            _focusForm = false;
            context.Focus(_mode switch
            {
                FormMode.Create => NameInput,
                FormMode.OpenFolder => FolderInput,
                FormMode.ProjectsFolder => ProjectsFolderInput,
                _ => CancelButton
            });
        }
        if (_changing is { IsCompleted: true } change)
        {
            _changing = null;
            _form.IsEnabled = _formActions.IsEnabled = true;
            ProjectEntry? entry;
            try { entry = change.GetAwaiter().GetResult(); }
            catch (Exception error)
            {
                var message = error is Backend.BackendCommandException command ? command.Code switch
                {
                    "writer_busy" => "Проект открыт на запись в другой сессии.",
                    "recovery_conflict" => "Журнал или данные проекта изменились. Перечитайте список.",
                    "invalid_project" => "Хранилище отклонило данные проекта или журнал. Проверьте их перед повтором.",
                    _ => error.Message
                } : error.Message;
                ShowStatus(message, error: true);
                return;
            }
            var open = _mode != FormMode.Maintenance;
            HideForm();
            if (_mode == FormMode.ProjectsFolder)
            {
                _openingError = null;
                _projectsRootSaved = true;
                StartRead();
            }
            else if (open) _model.Open(entry!);
            else
            {
                _model.Selected = entry;
                _openingError = null;
                StartRead();
            }
            return;
        }
        if (_restoreFocus)
        {
            _restoreFocus = false;
            var button = _rows.Find(row => ReferenceEquals(row.Entry, Selected)).Button;
            if (button is not null) Focus(button, context);
        }
        if (_loading is not { IsCompleted: true } task) return;
        _loading = null;
        ProjectListing listing;
        try
        {
            listing = task.GetAwaiter().GetResult();
            _canChangeProjectsRoot = true;
            _projectsRoot = listing.ProjectsRoot;
        }
        catch (Exception error) when (ProjectCatalog.IsDataError(error))
        {
            _canChangeProjectsRoot = false;
            listing = new([], [$"Не удалось прочитать рабочее пространство — {error.Message}"]);
        }

        foreach (var child in _list.Items.ToArray())
        {
            _list.Items.Remove(child);
            child.Dispose();
        }
        _rows.Clear();
        _notices.Value = string.Join(" · ", listing.Notices);
        _notices.IsVisible = listing.Notices.Length > 0;
        _notices.HasError = _notices.IsVisible;
        AddGroup("Недавние", listing.Items.Where(entry => entry.Recent));
        AddGroup("Доступные", listing.Items.Where(entry => !entry.Recent));
        var previous = Selected;
        _model.Selected = previous?.Directory is null ? null : listing.Items.FirstOrDefault(entry =>
            ProjectCatalog.PathComparer.Equals(entry.Directory, previous.Directory) && entry.Id == previous.Id &&
            entry.Availability != ProjectAvailability.IdentityMismatch);
        _restoreFocus = Selected is not null;
        _scroll.IsEnabled = true;
        RefreshButton.IsEnabled = true;

        ShowStatus(_openingError ?? (_projectsRootSaved ? "Папка проектов сохранена." : _rows.Count == 0 ? "Проекты не найдены." : ""),
            _openingError is not null);
        _projectsRootSaved = false;
        UpdateSelection();
    }

    private void AddGroup(string name, IEnumerable<ProjectEntry> items)
    {
        var rows = items.ToArray();
        if (rows.Length == 0) return;
        var title = new Text(name);
        title.FontSize = 17;
        _list.Items.Add(title);
        foreach (var entry in rows)
        {
            var button = new Button(entry.Name);
            button.AccessibleName = $"{entry.Name}, {entry.Location}, {entry.Details}";
            button.Click += () => Select(entry);
            var scheme = entry.Schema is { } schema ? $"Схема {schema} · ревизия {entry.Revision} · " : "";
            _list.Items.Add(new Border().WithRole(RowRole)
                .Content(Stack(5, button, PathLabel(entry.Location),
                    new Text(scheme + entry.Details).WithRole(MetadataRole))));
            _rows.Add((entry, button));
        }
    }

    private void Select(ProjectEntry entry)
    {
        _model.Selected = entry;
        _openingError = null;
        _status.IsVisible = false;
        UpdateSelection();
    }

    private void UpdateSelection()
    {
        var selected = Selected;
        foreach (var (entry, button) in _rows) button.Tone = ReferenceEquals(entry, selected) ? ControlTone.Accent : ControlTone.Neutral;
        _details.Value = selected switch
        {
            { OpensReadOnly: true } or { CanOpen: false } => selected.Details,
            null when _rows.Count > 0 => "Выберите проект",
            _ => ""
        };
        OpenButton.IsEnabled = selected?.CanOpen == true && _loading is null;
        var canMaintain = selected?.CanMaintain == true;
        var hasLegacyFormat = selected is { CanOpen: true, Schema: 1 };
        var browsing = !_form.IsVisible;
        _browseActions.IsVisible = browsing;
        _formActions.IsVisible = !browsing;
        OpenButton.IsVisible = browsing && (!canMaintain || selected?.CanOpen == true);
        MaintenanceButton.IsVisible = browsing && (canMaintain || hasLegacyFormat);
        MaintenanceButton.IsEnabled = canMaintain && _loading is null;
        MaintenanceButton.Value = hasLegacyFormat ? "Обновить формат…" : "Восстановление…";
        NewButton.IsEnabled = browsing && _loading is null;
        OpenExistingButton.IsEnabled = (browsing || _mode == FormMode.Create) && _loading is null && _changing is null;
        ProjectsFolderButton.IsEnabled = browsing && _loading is null && _canChangeProjectsRoot;
        RefreshButton.IsEnabled = browsing && _loading is null;
    }

    private void Open()
    {
        if (Selected is { CanOpen: true } selected && _loading is null) _model.Open(selected);
    }

    private void ShowForm(FormMode mode)
    {
        _mode = mode;
        _formTitle.Value = mode switch
        {
            FormMode.Create => "Новый проект",
            FormMode.OpenFolder => OpenExistingButton.Value,
            FormMode.ProjectsFolder => ProjectsFolderButton.Value,
            _ => Selected!.Name
        };
        _formPath.IsVisible = mode == FormMode.Maintenance;
        _formPath.Value = ShortPath(Selected?.Location ?? "");
        _formPath.AccessibleName = Selected?.Location ?? "";
        _newFields.IsVisible = mode == FormMode.Create;
        _folderFields.IsVisible = mode == FormMode.OpenFolder;
        _projectsFolderFields.IsVisible = mode == FormMode.ProjectsFolder;
        if (mode == FormMode.ProjectsFolder) _model.ProjectsFolder = _projectsRoot ?? "";
        _confirmation.IsVisible = mode == FormMode.Maintenance;
        var migration = Selected?.Availability == ProjectAvailability.MigrationRequired;
        _confirmation.Value = migration ? "Миграция сохранит исходный JSON в истории проекта." :
            "Восстановление завершит запись по найденному журналу.";
        ConfirmButton.Value = mode switch
        {
            FormMode.Create => "Создать и открыть",
            FormMode.OpenFolder => "Открыть",
            FormMode.ProjectsFolder => "Сохранить",
            _ => migration ? "Мигрировать" : "Восстановить"
        };
        _list.IsVisible = false;
        _form.IsVisible = true;
        _scroll.Offset = 0;
        _focusForm = true;
        ShowStatus("", error: false);
        UpdateSelection();
    }

    private void HideForm()
    {
        if (_changing is not null) return;
        _form.IsVisible = false;
        _list.IsVisible = true;
        _restoreFocus = Selected is not null;
        ShowStatus("", error: false);
        UpdateSelection();
    }

    private void Confirm()
    {
        if (_changing is not null || !_form.IsVisible) return;
        var token = _closing.Token;
        if (_mode == FormMode.Create)
        {
            if (!_model.TryCreateDraft(out var draft))
            {
                ShowStatus("Укажите размер и FPS целыми числами.", error: true);
                return;
            }
            _changing = Task.Run<ProjectEntry?>(async () => await _model.CreateAsync(draft, token).ConfigureAwait(false), token);
        }
        else if (_mode == FormMode.OpenFolder)
        {
            var path = _model.Folder;
            _changing = Task.Run<ProjectEntry?>(async () => await _model.InspectAsync(path, token).ConfigureAwait(false), token);
        }
        else if (_mode == FormMode.ProjectsFolder)
        {
            var path = _model.ProjectsFolder;
            var expectedRoot = _projectsRoot;
            _changing = Task.Run<ProjectEntry?>(async () =>
            {
                await _model.SaveProjectsRootAsync(path, expectedRoot, token).ConfigureAwait(false);
                return null;
            }, token);
        }
        else if (Selected is { } entry)
            _changing = Task.Run<ProjectEntry?>(async () => await _model.MaintainAsync(entry, token).ConfigureAwait(false), token);
        if (_changing is null) return;
        _form.IsEnabled = false;
        _formActions.IsEnabled = false;
        UpdateSelection();
        ShowStatus(_mode switch
        {
            FormMode.Create => "Создаю проект…",
            FormMode.OpenFolder => "Проверяю расположение проекта…",
            FormMode.ProjectsFolder => "Сохраняю папку проектов…",
            _ => "Выполняю операцию…"
        }, error: false);
    }

    private void ShowStatus(string status, bool error)
    {
        _status.Value = status;
        _status.HasError = error;
        _status.IsVisible = status.Length > 0;
    }

    public int InputPriority => 0;

    public bool PreviewInput(UiInput input, IInputContext context)
    {
        if (_form.IsVisible)
        {
            if (input.Kind == InputKind.KeyDown && input.Key == UiKey.Escape) { HideForm(); return true; }
            if (input.Kind == InputKind.KeyDown && input.Key == UiKey.Enter &&
                (_mode == FormMode.OpenFolder && FolderInput.IsFocused || _mode == FormMode.ProjectsFolder && ProjectsFolderInput.IsFocused))
            { Confirm(); return true; }
            return false;
        }
        if (_loading is not null || input.Kind != InputKind.KeyDown || _rows.Count == 0) return false;
        var focused = _rows.FindIndex(row => row.Button.IsFocused);
        if (focused < 0) return false;
        if (input.Key == UiKey.Enter)
        {
            Select(_rows[focused].Entry);
            Open();
            return true;
        }
        var next = input.Key switch
        {
            UiKey.Up => Math.Max(0, focused - 1),
            UiKey.Down => Math.Min(_rows.Count - 1, focused + 1),
            UiKey.Home => 0,
            UiKey.End => _rows.Count - 1,
            _ => -1
        };
        if (next < 0) return false;
        Select(_rows[next].Entry);
        Focus(_rows[next].Button, context);
        return true;
    }

    private void Focus(Button button, IInputContext context)
    {
        context.Focus(button);
        _scroll.BringIntoView(button.Bounds);
    }

    public override void Dispose()
    {
        if (IsDisposed) return;
        _closing.Cancel();
        if (_changing is { } change)
            try { change.GetAwaiter().GetResult(); }
            catch (Exception) when (change.IsCompleted) { }
        _closing.Dispose();
        if (_loading is { } pending)
            _ = pending.ContinueWith(task => _ = task.Exception, CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        base.Dispose();
    }

    private static VStack Stack(float spacing, params Element[] children) =>
        new VStack().Configure(stack => stack.Spacing = spacing).WithChildren(children);

    private static Text PathLabel(string path)
    {
        var label = new Text(ShortPath(path)).WithRole(LocationRole);
        label.AccessibleName = path;
        return label;
    }

    private static string ShortPath(string path)
    {
        const int limit = 82;
        if (path.Length <= limit) return path;
        var tail = path.Length - limit + 6;
        if (char.IsLowSurrogate(path[tail])) tail++;
        var head = char.IsHighSurrogate(path[2]) ? 2 : 3;
        return path[..head] + " … " + path[tail..];
    }

    internal sealed class PickerStyle : IViewStyle<ProjectPickerView>
    {
        public void Configure(IViewStyleBuilder<ProjectPickerView> styles)
        {
            styles.Root().Background(theme => theme.Surface).FontSize(14);
            styles.Role(RowRole).Background(theme => theme.Input).Padding(new Thickness(12, 8, 12, 8));
            styles.Role(LocationRole).Foreground(theme => theme.Disabled).FontSize(13);
            styles.Role(MetadataRole).FontSize(13);
        }
    }

    private sealed class ProjectPickerLayout : ElementList
    {
        private readonly Element _header, _list, _footer;
        private const float Gap = 14;

        internal ProjectPickerLayout(Element header, Element list, Element footer)
        {
            _header = header; _list = list; _footer = footer;
            Add(header); Add(list); Add(footer);
        }

        protected override Size MeasureCore(Size available, ITextLayoutService text)
        {
            _header.Measure(available, text);
            _footer.Measure(available, text);
            _list.Measure(new(available.Width, ListHeight(available.Height)), text);
            return new(available.Width, _header.DesiredSize.Height + _list.DesiredSize.Height + _footer.DesiredSize.Height + 2 * Gap);
        }

        protected override void ArrangeCore(Rect area)
        {
            _header.Arrange(new(area.X, area.Y, area.Width, _header.DesiredSize.Height));
            _list.Arrange(new(area.X, area.Y + _header.DesiredSize.Height + Gap, area.Width, ListHeight(area.Height)));
            _footer.Arrange(new(area.X, area.Y + area.Height - _footer.DesiredSize.Height, area.Width, _footer.DesiredSize.Height));
        }

        private float ListHeight(float total) => Math.Max(0, total - _header.DesiredSize.Height - _footer.DesiredSize.Height - 2 * Gap);
    }
}
