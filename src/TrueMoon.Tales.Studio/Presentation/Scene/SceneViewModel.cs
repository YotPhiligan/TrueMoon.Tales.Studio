using System.ComponentModel;
using System.Net;
using System.Text.Json;
using TrueMoon.Argentis.Bindings;
using TrueMoon.Tales.Studio.Backend;
using TrueMoon.Tales.Studio.Editing;
using TrueMoon.Tales.Studio.Infrastructure;
using TrueMoon.Tales.Studio.Media;
using TrueMoon.Tales.Studio.Models;

namespace TrueMoon.Tales.Studio.Presentation.Scene;

internal interface ISceneViewModel : IViewModel
{
    string WindowTitle { get; }
    string HeaderTitle { get; }
    string? ThemeChoice { get; }
}

// App-owned state. Async results are applied only when the window polls on its UI owner thread.
internal sealed partial class SceneViewModel(ISceneService api, IFrameDecoder decoder, IPreviewMedia? playback = null) : ViewModel, ISceneViewModel, IDisposable
{
    internal const string DefaultWindowTitle = "TrueMoon · Tales Studio";
    private string? _captionProject;
    private bool _captionModified;
    private string? _themeChoice;
    private readonly IPreviewMedia? _playback = playback;
    private readonly CancellationTokenSource _closing = new();
    private Task<Action>? _pending;
    private bool _stale;
    private int _takeIndex, _frameIndex;
    private double _start, _end;
    private MediaInfo? _media;
    private MediaInfo? _assignedMedia;
    private Task<byte[]>? _seekTask;
    private CancellationTokenSource? _seekScope;
    private SeekRequest? _seekRequested, _seekRunning;
    private TimelineTrim? _trim;
    private TrimLayoutDraft? _trimLayout;
    private TrimEdge _trimEdge;
    private int _timelineStart;
    private double _trimPreviewSource;
    private TimelineMove? _move;
    private MoveDraft? _moveDraft;
    private bool _moving;
    private bool _viewingSource;
    private double _montageCursor;
    private sealed record SeekRequest(int Take, int Frame, MediaInfo Media);

    public SceneSnapshot? Scene { get; private set; }
    public EmptyProject? EmptyProject { get; private set; }
    internal StoryboardPosition? StoryboardPlan { get; private set; }
    public bool ProjectReady => Scene is not null || EmptyProject is not null;
    public string WindowTitle { get; private set; } = DefaultWindowTitle;
    public string HeaderTitle => _captionProject is null ? "Tales Studio · Tales Studio" : WindowTitle;
    public string? ThemeChoice { get => _themeChoice; internal set => SetProperty(ref _themeChoice, value); }
    internal long SavedRevision => Scene?.Revision ?? EmptyProject?.Revision ?? 0;
    internal string? SavedFingerprint => Scene?.Fingerprint ?? EmptyProject?.Fingerprint;
    public byte[]? Pixels { get; private set; }
    public string Status { get; private set; } = "Открытие проекта…";
    public bool HasError { get; private set; }
    public bool NeedsFrame => _pending is not null || _seekTask is not null || _audioPreparation is not null || _playing;
    public bool Saving { get; private set; }
    public bool Idle => _pending is null && _seekTask is null && !_playing;
    public bool CanReload => _pending is null && _seekTask is null && !Modified && !Trimming && !Moving;
    public bool Stale => _stale;
    public bool Loaded => Scene is not null && _media is not null;
    public bool Assigned => Loaded && Scene!.Takes[_takeIndex].Id == Scene.Clip.TakeId;
    public bool ViewingSource => _viewingSource;
    public bool CanChangePreview => CanSeek && Idle && !Moving && !Trimming;
    public bool Modified => Scene is { } scene && (_start != scene.Clip.SourceInFrame || _end != scene.Clip.SourceEnd || _timelineStart != scene.Clip.StartFrame || _moveDraft is { Changed: true });
    public bool Trimming => _trim is not null;
    public bool Moving => _moving;
    public Clip[] PreviewClips => _moveDraft?.Clips ?? _trimLayout?.Clips ?? Scene?.SegmentClips ?? [];
    public bool CanSeek => api.SupportsPreview && Loaded && _pending is null;
    public bool CanBeginTrim => api.SupportsTrim && Editable && !Modified && !Trimming && !Moving &&
        (!api.UsesTrimLayout || Pixels is not null && ProjectTrim(_start, _end, _timelineStart).Valid);
    public bool CanBeginMove => Editable && !Modified && !Trimming && !Moving && Idle && Scene is { } scene && new TimelineMove(scene).CanMove;
    public int TimelineStart => _timelineStart;
    public int TimelineDuration => Scene is { } scene ? TimelineTrim.Duration(_start, _end, scene.Clip.Speed ?? 1) : 0;
    internal bool HasTimelineCursor => Assigned || _playCursor;
    public double TimelineCursor => StoryboardPlan is { } plan ? plan.CursorFrame : ViewingSource ? _montageCursor : _playCursor ? _timelineStart + _playFrame :
        Scene is { } scene ? _timelineStart + (DesiredSourceFrame - _start) / (scene.Clip.Speed ?? 1) : 0;
    private double DesiredSourceFrame => _seekRequested is { } seek ? seek.Frame * Scene!.Fps / seek.Media.Fps : CurrentSourceFrame;
    public int TakeIndex => _takeIndex;
    public int FrameIndex => _frameIndex;
    public double Start => _start;
    public double End => _end;
    public double CurrentSourceFrame => Loaded ? Boundary(_frameIndex) : 0;
    public bool CanPrevious => CanSeek && _seekTask is null && !Moving && _frameIndex > 0;
    public bool CanNext => CanSeek && _seekTask is null && !Moving && _frameIndex + 1 < _media!.FrameCount;
    public bool CanSave => Editable && Modified && !Trimming && !Moving && (_moveDraft is not null || api.SupportsTrim) &&
        (_moveDraft is null || _moveDraft.Valid) && (_trimLayout is null || _trimLayout.Valid);
    private bool Editable => Loaded && _pending is null && Assigned && !_stale && !_playing;
    public bool CanSetStart => api.SupportsTrim && Editable && Idle && !Trimming && !Moving && _moveDraft is null &&
        (!api.UsesTrimLayout || Pixels is not null) && Boundary(_frameIndex) >= Scene!.Clip.SourceInFrame && Boundary(_frameIndex) < _end;
    public bool CanSetEnd => api.SupportsTrim && Editable && Idle && !Trimming && !Moving && _moveDraft is null &&
        (!api.UsesTrimLayout || Pixels is not null) && Boundary(_frameIndex + 1) > _start && Boundary(_frameIndex + 1) <= Scene!.Clip.SourceEnd;
    public string FrameLabel => !api.SupportsPreview ? "Только перенос клипа · медиапредпросмотр не подключён" : Loaded ? $"Кадр {_frameIndex:0000} / {_media!.FrameCount - 1:0000}   ·   {_media.Fps:0.###} кадр/с" : "Кадр —";
    public string TakeLabel => Loaded ? Scene!.Takes[_takeIndex].Name ?? $"Дубль {_takeIndex + 1}" : "Предпросмотр";
    public string EditLabel => _stale ? "Обновите ревизию" : Moving ? "Перенос · отпустите для сохранения" : Trimming ? "Обрезка · отпустите для сохранения" : _moveDraft is not null ? "Черновик переноса" : Modified ? "Черновик обрезки" : "Изменений нет";

    public bool Poll(TimeSpan elapsed = default)
    {
        var changed = PollPlayback(elapsed) | PollSeek();
        if (_pending is not { IsCompleted: true } complete) return changed;
        _pending = null;
        Saving = false;
        try { complete.GetAwaiter().GetResult()(); }
        catch (Exception error) when (error is HttpRequestException { StatusCode: HttpStatusCode.Conflict } or
            Backend.BackendCommandException { Code: "revision_conflict" })
        {
            Fail("Конфликт ревизий. Откройте актуальную сцену перед сохранением.");
            _stale = true;
        }
        catch (OperationCanceledException) { Fail("Истекло время ожидания. Откройте сцену заново, чтобы сверить состояние."); }
        catch (Backend.BackendCommandException error) when (error.Code is "writer_busy" or "recovery_required" or "access_denied")
        {
            Fail(error.Code switch
            {
                "writer_busy" => "Проект открыт на запись в другой сессии. Закройте её и попробуйте снова.",
                "recovery_required" => "Требуется явное восстановление через --recover-project.",
                _ => "Операция запрещена настройками доступа к проекту."
            });
        }
        catch (Backend.BackendCommandException error) when (error.Code is "montage_split_range" or "montage_transition_conflict" or
            "montage_history_unavailable" or "montage_protected_clip" or "montage_clip_sound")
        {
            _stale = false;
            Fail(error.Code switch
            {
                "montage_split_range" => "Курсор должен быть внутри монтажного клипа.",
                "montage_transition_conflict" => "Переход не помещается у стыка.",
                "montage_protected_clip" => "Клип связан с опорой или защищённой паузой.",
                "montage_clip_sound" => "Звук клипа превышает лимит событий или содержит неверные границы.",
                _ => "История монтажа недоступна для этой ревизии."
            });
        }
        catch (Exception error) when (error is HttpRequestException or IOException or InvalidDataException or JsonException
            or Win32Exception or InvalidOperationException) { Fail(error.Message); }
        return true;
    }

    private bool PollSeek()
    {
        if (_seekTask is not { IsCompleted: true } complete) return false;
        var request = _seekRunning!;
        _seekTask = null; _seekRunning = null;
        _seekScope?.Dispose(); _seekScope = null;
        try
        {
            var pixels = complete.GetAwaiter().GetResult();
            if (request == _seekRequested)
            {
                Present(pixels, request.Take, request.Frame, request.Media);
                _viewingSource = false;
                _seekRequested = null;
                if (!HasError && !Saving && !Trimming && !Moving && !Modified) Status = "Кадр монтажного клипа";
            }
        }
        catch (Exception error) when (error is OperationCanceledException or IOException or InvalidDataException or Win32Exception or InvalidOperationException)
        {
            if (request == _seekRequested) _seekRequested = null;
            MarkPlaybackConflict(error);
            if (!HasError && !Saving) Fail(error.Message);
        }
        StartSeek();
        return true;
    }

    private void RequestClipPreview(double source, bool lastIncluded = false)
    {
        if (!CanSeek || _assignedMedia is not { } media) return;
        var index = Array.FindIndex(Scene!.Takes, take => take.Id == Scene.Clip.TakeId);
        var native = source * media.Fps / Scene.Fps;
        var frame = Math.Clamp(lastIncluded ? (int)Math.Ceiling(native) - 1 : (int)Math.Floor(native), 0, media.FrameCount - 1);
        _seekRequested = new(index, frame, media);
        StartSeek();
    }

    private void StartSeek()
    {
        if (_seekTask is not null || _seekRequested is not { } request) return;
        if (request.Take == _takeIndex && request.Frame == _frameIndex && Pixels is not null)
        { _seekRequested = null; return; }
        _seekRunning = request;
        _seekScope = CancellationTokenSource.CreateLinkedTokenSource(_closing.Token);
        _seekTask = decoder.ReadAsync(api.Media(Scene!.Takes[request.Take].VideoAssetId), request.Frame, request.Media.Fps, _seekScope.Token);
    }

    public void Open()
    {
        PausePlayback(); _playCursor = false;
        if (!CanReload) { Status = "Сначала сохраните или отмените черновик"; return; }
        OpenClip(Scene?.Clip.Id);
    }

    public void SelectClip(string id) => SelectClip(id, null);

    internal void SelectClip(string id, Backend.BackendReadinessIssue? issue)
    {
        PausePlayback(); _playCursor = false;
        if (!CanReload) { Status = "Сначала сохраните или отмените черновик"; return; }
        OpenClip(id, issue);
    }

    private void OpenClip(string? clipId, Backend.BackendReadinessIssue? issue = null)
    {
        ClearPreparedPlayback();
        Begin("Читаю сцену с сервера…", async token =>
        {
            var opened = await api.OpenEditorAsync(clipId, token);
            if (issue is not null && opened.Scene is { } candidate && !issue.Matches(candidate.Revision, candidate.Fingerprint))
                return () => { _stale = true; Fail("Монтаж изменился. Проверьте готовность снова."); };
            return await PrepareOpeningAsync(opened, token, "Проект открыт");
        });
    }

    internal void ShowStoryboard(StoryboardPosition position, OpenedBackendProject snapshot)
    {
        if (!CanReload) return;
        ClearPreparedPlayback();
        if (position.ClipId is not { } clip)
        {
            SetEmpty(BackendSceneService.Empty(snapshot), $"План · кадр {position.CursorFrame}");
            StoryboardPlan = position;
            return;
        }
        Begin("Открываю кадр раскадровки…", async token =>
        {
            var opened = await api.OpenEditorAsync(clip, token);
            if (opened.Scene is not { } scene || scene.Revision != snapshot.Project.Revision ||
                !string.Equals(scene.Fingerprint, snapshot.Fingerprint, StringComparison.OrdinalIgnoreCase) || scene.Clip.StartFrame != position.Frame ||
                position.PreviewOffset < 0 || position.PreviewOffset >= scene.Clip.DurationFrames)
                throw new BackendCommandException("revision_conflict");
            var apply = await PrepareOpeningAsync(opened, token, $"Раскадровка · кадр {position.CursorFrame}", position.PreviewOffset);
            return () => { apply(); _playFrame = position.PreviewOffset; _playCursor = true; };
        });
    }

    private async Task<Action> PrepareOpeningAsync(EditorOpening opened, CancellationToken token, string status, int clipOffset = 0)
    {
            if (opened.Empty is { } empty) return () => SetEmpty(empty, status);
            var scene = opened.Scene ?? throw new InvalidDataException("Отсутствует снимок редактора.");
            var index = Array.FindIndex(scene.Takes, take => take.Id == scene.Clip.TakeId);
            if (index < 0) return () =>
            {
                Pixels = null;
                _media = _assignedMedia = null;
                _takeIndex = _frameIndex = 0;
                SetScene(scene);
                Status = "Клип без видеодубля";
                MediaStatus = Status;
            };
            var take = scene.Takes[index];
            var media = await api.MediaInfoAsync(take, token);
            var phase = scene.Clip.SourceInFrame + clipOffset * (scene.Clip.Speed ?? 1);
            var frame = Math.Clamp((int)Math.Floor(phase * media.Fps / scene.Fps), 0, media.FrameCount - 1);
            byte[]? pixels = null;
            string? previewError = null;
            try { if (api.SupportsPreview) pixels = await decoder.ReadAsync(api.Media(take.VideoAssetId), frame, media.Fps, token); }
            catch (Backend.BackendCommandException error) when (api.PreviewOptional && error.Code is "media_not_found" or "access_denied" or "invalid_media" or "decoder_unavailable" or "invalid_frame")
            {
                previewError = error.Code switch
                {
                    "media_not_found" => "Видеофайл не найден",
                    "access_denied" => "Нет доступа к видео по настройкам проекта",
                    "decoder_unavailable" => "Для просмотра кадров настройте FFmpeg и ffprobe",
                    "invalid_frame" => "Кадр находится за пределами видео",
                    _ => "Формат или параметры видео не поддерживаются"
                };
            }
            return () =>
            {
                Present(pixels, index, frame, media);
                _assignedMedia = media;
                SetScene(scene);
                Status = status;
                if (!api.SupportsPreview) MediaStatus = "Перенос через backend · медиапредпросмотр не подключён";
                else if (previewError is not null) MediaStatus = previewError;
                else if (!api.SupportsTrim && _playback is null) MediaStatus = "Предпросмотр кадра · воспроизведение и обрезка пока недоступны";
            };
    }

    public void SelectTake(int index)
    {
        PausePlayback();
        if (!CanChangePreview || index < 0 || index >= Scene!.Takes.Length) return;
        if (!ViewingSource) _montageCursor = TimelineCursor;
        _playCursor = false;
        Preview(index, 0, source: true);
    }

    public void PreviewSource() => SelectTake(_takeIndex);
    public void ResumeMontagePreview()
    {
        if (StoryboardPlan is not null) Open();
        else SeekTimeline(_montageCursor);
    }

    public void Step(int delta)
    {
        PausePlayback(); _playCursor = false;
        if (delta == -1 && CanPrevious || delta == 1 && CanNext) Preview(_takeIndex, _frameIndex + delta);
    }

    public void ReturnToClip() => PreviewClipSource(_start);
    public void GoToEnd() => PreviewClipSource(_end, lastIncluded: true);

    public void SeekTimeline(double frame)
    {
        PausePlayback(); _playCursor = false;
        if (!CanSeek || Moving || !double.IsFinite(frame)) return;
        var local = Math.Clamp(Math.Floor(frame) - _timelineStart, 0, TimelineDuration - 1);
        // Keep the project cursor: round-tripping through a source frame loses time at differing FPS/speed.
        _playFrame = checked((int)local); _playCursor = true;
        RequestClipPreview(_start + local * (Scene!.Clip.Speed ?? 1));
    }

    public bool BeginTrim(TrimEdge edge)
    {
        PausePlayback(); _playCursor = false;
        if (!CanBeginTrim || _assignedMedia is not { } media) return false;
        var seconds = media.FrameCount / media.Fps;
        if (double.IsFinite(media.Seconds) && media.Seconds > 0) seconds = Math.Min(seconds, media.Seconds);
        var capacity = seconds * Scene!.Fps;
        var trim = new TimelineTrim(Scene, api.UsesTrimLayout ? capacity : Math.Floor(capacity + 1e-7), api.UsesTrimLayout);
        if (edge == TrimEdge.Start && !trim.CanStart) return false;
        _trim = trim; _trimEdge = edge; _trimPreviewSource = CurrentSourceFrame;
        if (api.UsesTrimLayout) _trimLayout = ProjectTrim(_start, _end, _timelineStart);
        HasError = false; Status = "Перетаскивание края · Escape отменяет";
        return true;
    }

    public void MoveTrim(int delta)
    {
        if (_trim is null) return;
        var draft = _trim.Move(_trimEdge, delta);
        (_timelineStart, _start, _end) = (draft.TimelineStart, draft.SourceStart, draft.SourceEnd);
        UpdateTrimLayout();
        RequestClipPreview(_trimEdge == TrimEdge.Start ? _start : _end, lastIncluded: _trimEdge == TrimEdge.End);
        UpdateCaption();
    }

    public void CompleteTrim()
    {
        if (_trim is null) return;
        _trim = null;
        if (_trimLayout is { Valid: false }) Fail("Обрезка не помещается: отмените черновик или исправьте границы");
        else if (Modified) Save();
        else { _trimLayout = null; Status = "Границы клипа не изменились"; }
    }

    public void CancelTrim()
    {
        if (_trim is null) return;
        _trim = null; _trimLayout = null;
        (_timelineStart, _start, _end) = (Scene!.Clip.StartFrame, Scene.Clip.SourceInFrame, Scene.Clip.SourceEnd);
        RequestClipPreview(_trimPreviewSource);
        HasError = false;
        Status = "Перетаскивание края отменено";
        UpdateCaption();
    }

    private TrimLayoutDraft ProjectTrim(double start, double end, int timelineStart)
    {
        var media = _assignedMedia ?? throw new InvalidOperationException("Missing trim media.");
        var capacity = Math.Min(media.Seconds, media.FrameCount / media.Fps) * Scene!.Fps;
        return TimelineTrimLayout.Project(Scene, capacity, start, end, timelineStart);
    }

    private void UpdateTrimLayout()
    {
        if (!api.UsesTrimLayout) return;
        _trimLayout = ProjectTrim(_start, _end, _timelineStart);
        HasError = !_trimLayout.Valid;
        Status = _trimLayout.Valid ? "Обрезка в черновике" : "Обрезка не помещается: окно, пауза или закреплённый клип";
    }

    public bool BeginMove()
    {
        PausePlayback(); _playCursor = false;
        if (!CanBeginMove) return false;
        _move = new(Scene!); _moving = true;
        _moveDraft = _move.Move(0);
        HasError = false; Status = "Перенос клипа · Escape отменяет";
        UpdateCaption();
        return true;
    }

    public void MoveClip(int delta)
    {
        if (!Moving || _move is null) return;
        _moveDraft = _move.Move(delta);
        _timelineStart = _moveDraft.TimelineStart;
        HasError = !_moveDraft.Valid;
        Status = _moveDraft.Valid ? $"Перенос · начало {_timelineStart} к · отпустите для сохранения" : "Перенос не помещается: пересечение, закрепление или граница сегмента";
        UpdateCaption();
    }

    public void CompleteMove()
    {
        if (!Moving) return;
        _moving = false; _move = null;
        if (_moveDraft is { Valid: false })
        {
            _moveDraft = null; _timelineStart = Scene!.Clip.StartFrame;
            Fail("Перенос отменён: недопустимая раскладка");
        }
        else if (_moveDraft is { Changed: true }) Save();
        else { _moveDraft = null; Status = "Положение клипа не изменилось"; }
        UpdateCaption();
    }

    public void CancelMove()
    {
        if (!Moving) return;
        _moving = false; _move = null; _moveDraft = null;
        _timelineStart = Scene!.Clip.StartFrame;
        HasError = false; Status = "Перенос клипа отменён";
        UpdateCaption();
    }

    private void PreviewClipSource(double source, bool lastIncluded = false)
    {
        PausePlayback(); _playCursor = false;
        if (!api.SupportsPreview || !Loaded || !Idle) return;
        var scene = Scene!;
        var index = Array.FindIndex(scene.Takes, take => take.Id == scene.Clip.TakeId);
        var take = scene.Takes[index];
        Begin("Читаю кадр клипа…", async token =>
        {
            var media = await api.MediaInfoAsync(take, token);
            var native = source * media.Fps / scene.Fps;
            var frame = Math.Clamp(lastIncluded ? (int)Math.Ceiling(native) - 1 : (int)Math.Floor(native), 0, media.FrameCount - 1);
            var pixels = await decoder.ReadAsync(api.Media(take.VideoAssetId), frame, media.Fps, token);
            return () => { Present(pixels, index, frame, media); _viewingSource = false; Status = "Кадр монтажного клипа"; };
        });
    }

    public void Explain(string text) => Status = text;

    private void Preview(int index, int frame, bool source = false)
    {
        var take = Scene!.Takes[index];
        var known = index == _takeIndex ? _media : null;
        Begin("Читаю кадр…", async token =>
        {
            var media = known ?? await api.MediaInfoAsync(take, token);
            var pixels = await decoder.ReadAsync(api.Media(take.VideoAssetId), frame, media.Fps, token);
            return () => { Present(pixels, index, frame, media); if (source) _viewingSource = true; Status = "Кадр загружен"; };
        });
    }

    public void SetBoundary(bool start)
    {
        if (start ? !CanSetStart : !CanSetEnd) return;
        if (start) _start = Boundary(_frameIndex); else _end = Boundary(_frameIndex + 1);
        HasError = false;
        Status = "Обрезка в черновике";
        UpdateTrimLayout();
        UpdateCaption();
    }

    public void Cancel()
    {
        if (!Idle || Scene is null) return;
        if (Moving) { CancelMove(); return; }
        _moveDraft = null; _trimLayout = null;
        (_timelineStart, _start, _end) = (Scene.Clip.StartFrame, Scene.Clip.SourceInFrame, Scene.Clip.SourceEnd);
        Status = "Черновик отменён";
        UpdateCaption();
    }

    private double Boundary(int frame) => frame * Scene!.Fps / _media!.Fps;

    public void Save()
    {
        if (!CanSave) return;
        var scene = Scene!;
        if (_moveDraft is { } move)
        {
            _stale = true; Saving = true;
            Begin("Сохраняю перенос…", async token =>
            {
                var saved = await api.MoveAsync(scene, move.RequestedStart, token);
                if (saved.SegmentClips is not { } clips || clips.Length != move.Clips.Length ||
                    move.Clips.Any(expected => !clips.Any(actual => actual.Id == expected.Id && actual.StartFrame == expected.StartFrame &&
                        actual.DurationFrames == expected.DurationFrames && actual.SourceInFrame == expected.SourceInFrame &&
                        actual.SourceEnd == expected.SourceEnd && (actual.Speed ?? 1) == (expected.Speed ?? 1) && actual.TakeId == expected.TakeId &&
                        actual.BlockId == expected.BlockId && actual.MuteNativeAudio == expected.MuteNativeAudio)))
                    throw new InvalidDataException("Ответ сервера отличается от черновика. Откройте сцену заново для сверки.");
                return () => { SetScene(saved); Status = $"Перенос сохранён · ревизия {saved.Revision}"; };
            });
            return;
        }
        var (start, end, timelineStart) = (_start, _end, _timelineStart);
        var expected = _trimLayout;
        if (expected is not null) RetireSeek();
        // An uncertain write requires a fresh snapshot before another edit.
        _stale = true;
        Saving = true;
        Begin("Сохраняю обрезку…", async token =>
        {
            var saved = await api.TrimAsync(scene, start, end, token, timelineStart != scene.Clip.StartFrame ? timelineStart : null);
            if (expected is not null && (saved.Revision != scene.Revision + 1 || saved.Segment != scene.Segment || saved.Clip.Id != scene.Clip.Id ||
                saved.ScenarioActive != scene.ScenarioActive || !saved.ScenarioConsistent ||
                expected.ScenarioItems is not null && (saved.ScenarioItems is null || !expected.ScenarioItems.SequenceEqual(saved.ScenarioItems)) ||
                saved.SegmentClips is not { } clips || clips.Length != expected.Clips.Length ||
                expected.Clips.Any(wanted => !clips.Any(actual => actual.Id == wanted.Id && actual.SegmentId == wanted.SegmentId &&
                    actual.StartFrame == wanted.StartFrame && actual.DurationFrames == wanted.DurationFrames &&
                    actual.SourceInFrame == wanted.SourceInFrame && actual.SourceEnd == wanted.SourceEnd &&
                    (actual.Speed ?? 1) == (wanted.Speed ?? 1) && actual.TakeId == wanted.TakeId && actual.BlockId == wanted.BlockId &&
                    actual.AnchorFrame == wanted.AnchorFrame && actual.MuteNativeAudio == wanted.MuteNativeAudio && actual.GapProtected == wanted.GapProtected))))
                throw new InvalidDataException("Ответ сервера отличается от черновика обрезки. Откройте сцену заново для сверки.");
            return () => { SetScene(saved); Status = $"Сохранено · ревизия {saved.Revision}"; };
        });
    }

    private void Begin(string status, Func<CancellationToken, Task<Action>> operation)
    {
        if (_pending is not null) return;
        Status = status;
        HasError = false;
        _pending = operation(_closing.Token);
    }

    private void SetScene(SceneSnapshot scene)
    {
        StoryboardPlan = null;
        EmptyProject = null;
        Scene = scene;
        _viewingSource = false;
        _moveDraft = null; _move = null; _moving = false; _trimLayout = null;
        _stale = false;
        (_timelineStart, _start, _end) = (scene.Clip.StartFrame, scene.Clip.SourceInFrame, scene.Clip.SourceEnd);
        UpdateCaption();
        if (Loaded) PreparePlayback(scene);
    }

    private void SetEmpty(EmptyProject empty, string status)
    {
        StoryboardPlan = null;
        EmptyProject = empty;
        Scene = null;
        Pixels = null;
        _media = _assignedMedia = null;
        _stale = false;
        ClearPreparedPlayback();
        Status = status;
        MediaStatus = "Нет клипа с назначенным видеодублем";
        UpdateCaption();
    }

    private void UpdateCaption()
    {
        var project = Scene?.ProjectName ?? EmptyProject?.Name;
        var modified = Modified;
        if (_captionProject == project && _captionModified == modified) return;
        _captionProject = project;
        _captionModified = modified;
        WindowTitle = project is null ? DefaultWindowTitle : $"{project}{(modified ? " •" : "")} · Tales Studio";
        OnPropertyChanged(nameof(WindowTitle));
        OnPropertyChanged(nameof(HeaderTitle));
    }

    private void Present(byte[]? pixels, int index, int frame, MediaInfo media)
    {
        Pixels = pixels;
        (_takeIndex, _frameIndex, _media) = (index, frame, media);
    }

    private void Fail(string message) { Status = message; HasError = true; }

    private void RetireSeek()
    {
        _seekScope?.Cancel(); _seekScope?.Dispose(); _seekScope = null;
        if (_seekTask is { } pending) Observe(pending);
        _seekTask = null; _seekRunning = null; _seekRequested = null;
    }

    public void Dispose()
    {
        CancelMove();
        DisposePlayback();
        RetireSeek();
        _closing.Cancel();
        if (_pending is { } pending)
            _ = pending.ContinueWith(task => _ = task.Exception, TaskContinuationOptions.OnlyOnFaulted);
        if (_seekTask is { } seek)
            _ = seek.ContinueWith(task => _ = task.Exception, TaskContinuationOptions.OnlyOnFaulted);
        _closing.Dispose();
        Pixels = null;
    }
}
