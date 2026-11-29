using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using TrueMoon.Argentis.Bindings;

namespace TrueMoon.Tales.Studio.Presentation.Projects;

internal interface IProjectPickerViewModel : IViewModel
{
    string ConfigPath { get; }
    ProjectEntry? Selected { get; set; }
    string Name { get; set; }
    string Folder { get; set; }
    string ProjectsFolder { get; set; }
    string Width { get; set; }
    string Height { get; set; }
    string Fps { get; set; }
    void Open(ProjectEntry entry);
    Task<ProjectListing> ReadAsync(CancellationToken token);
    bool TryCreateDraft([NotNullWhen(true)] out NewProject? draft);
    Task<ProjectEntry> CreateAsync(NewProject draft, CancellationToken token);
    Task<ProjectEntry> InspectAsync(string path, CancellationToken token);
    Task SaveProjectsRootAsync(string path, string? expectedRoot, CancellationToken token);
    Task<ProjectEntry> MaintainAsync(ProjectEntry entry, CancellationToken token);
}

internal sealed class ProjectPickerViewModel(ProjectPickerArguments arguments) : ViewModel, IProjectPickerViewModel
{
    private string _name = "", _folder = "", _projectsFolder = "", _width = "1280", _height = "736", _fps = "24";

    public string ConfigPath => arguments.Catalog.ConfigPath;
    public ProjectEntry? Selected { get; set; } = arguments.Previous;
    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string Folder { get => _folder; set => SetProperty(ref _folder, value); }
    public string ProjectsFolder { get => _projectsFolder; set => SetProperty(ref _projectsFolder, value); }
    public string Width { get => _width; set => SetProperty(ref _width, value); }
    public string Height { get => _height; set => SetProperty(ref _height, value); }
    public string Fps { get => _fps; set => SetProperty(ref _fps, value); }

    public void Open(ProjectEntry entry) => arguments.OpenProject(entry);
    public Task<ProjectListing> ReadAsync(CancellationToken token) => arguments.Catalog.ReadAsync(token);
    public Task<ProjectEntry> CreateAsync(NewProject draft, CancellationToken token) => arguments.Catalog.CreateAsync(draft, token);
    public Task<ProjectEntry> InspectAsync(string path, CancellationToken token) => arguments.Catalog.InspectFolderAsync(path, token);
    public Task SaveProjectsRootAsync(string path, string? expectedRoot, CancellationToken token) =>
        arguments.Catalog.SaveProjectsRootAsync(path, expectedRoot, token);
    public Task<ProjectEntry> MaintainAsync(ProjectEntry entry, CancellationToken token) =>
        arguments.Maintain is { } maintain ? maintain(entry, token) : arguments.Catalog.MaintainAsync(entry, token);

    public bool TryCreateDraft([NotNullWhen(true)] out NewProject? draft)
    {
        if (Parse(Width, out var width) && Parse(Height, out var height) && Parse(Fps, out var fps))
        {
            draft = new(Name, width, height, fps);
            return true;
        }
        draft = null;
        return false;
    }

    private static bool Parse(string text, out int value) =>
        int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out value);
}
