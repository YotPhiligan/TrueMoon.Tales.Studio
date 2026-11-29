using TrueMoon.Argentis.Bindings;
using TrueMoon.Tales.Studio.Backend;

namespace TrueMoon.Tales.Studio.Presentation.Project;

internal interface IProjectViewModel : IViewModel
{
    OpenedBackendProject? Opened { get; }
    string Status { get; }
    bool Loading { get; }
    bool Failed { get; }
    void Reload();
    bool Poll();
}

internal sealed class ProjectViewModel(IBackendProjectReader connection, string? initialFingerprint = null, Action<string?>? initialOpen = null)
    : ViewModel, IProjectViewModel, IDisposable
{
    private readonly CancellationTokenSource _closing = new();
    private Task<OpenedBackendProject>? _pending;
    private string _status = "Открытие проекта…";
    public OpenedBackendProject? Opened { get; private set; }
    public string Status { get => _status; private set => SetProperty(ref _status, value); }
    public bool Loading => _pending is not null;
    public bool Failed { get; private set; }

    public void Reload()
    {
        if (Loading || _closing.IsCancellationRequested) return;
        Failed = false;
        Status = "Открытие проекта…";
        _pending = connection.OpenAsync(_closing.Token);
    }

    public bool Poll()
    {
        if (_pending is not { IsCompleted: true } pending) return false;
        _pending = null;
        try
        {
            var snapshot = pending.GetAwaiter().GetResult();
            if (Opened is null && initialFingerprint is not null &&
                !string.Equals(snapshot.Fingerprint, initialFingerprint, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Проект изменился после выбора. Обновите список проектов.");
            Opened = snapshot;
            Status = "Проект открыт · только чтение";
        }
        catch (Exception error)
        {
            Failed = true;
            Status = error is OperationCanceledException ? "Истекло время ожидания backend. Повторите чтение проекта."
                : $"Не удалось прочитать проект: {error.Message}";
        }
        var notify = initialOpen;
        initialOpen = null;
        notify?.Invoke(Failed ? Status : null);
        return true;
    }

    public void Dispose()
    {
        _closing.Cancel();
        if (_pending is { } pending) _ = pending.ContinueWith(task => _ = task.Exception,
            CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        _closing.Dispose();
    }
}
