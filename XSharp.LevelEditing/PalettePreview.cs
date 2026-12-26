using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;

namespace XSharp.LevelEditing;

/// <summary>Camera preview with a living virtual target and the default (empty) weapon inventory.</summary>
public sealed class PalettePreview
{
    private sealed class Track
    {
        public required string Program;
        public required PaletteAnimationData Data;
        public ushort X, Y;
        public bool Column, NativeX3, WaitOnAdmission, Live, Retired;
        public required CameraRegion Bounds;
        public CameraRegion Presence;
        public bool Camera, Horizontal, Immediate, DoubleTick, RetireLeft, Foreground, Background;
        public int Start, Delay, HorizontalStep;
        public readonly PaletteSequenceControl Clock = new();

        public bool Inside(CameraPreview preview)
        {
            double x = Camera ? preview.View.X : preview.TargetX;
            return x >= Bounds.X && x < Bounds.X + Bounds.Width &&
                (Camera || Horizontal || preview.TargetY >= Bounds.Y && preview.TargetY < Bounds.Y + Bounds.Height);
        }
    }

    private readonly LevelProject project;
    private readonly StagePaletteWrites writes;
    private bool retained;
    private readonly List<Track> tracks = [];
    private readonly HashSet<string> active = new(StringComparer.Ordinal);
    private CameraEventScanner scanner = new();
    private CameraRegion? previous;
    private CameraPreview? camera;
    private readonly uint?[] foreground = new uint?[256], background = new uint?[256];
    public IReadOnlyList<uint?> Foreground => foreground;
    public IReadOnlyList<uint?> Background => background;
    public bool HasTracks => tracks.Count != 0;
    public bool HasOverrides => HasTracks || retained;

    public PalettePreview(MapDocument document, Action<ProjectDiagnostic>? report = null)
    {
        project = document.Project;
        Enum.TryParse<OriginalGame>(project.Metadata["game"]?.ToString(), true, out var game);
        HashSet<NativePalettePlacement>? delayedPalettes = null;
        const string eventsPath = "events/native.json";
        writes = StagePaletteWrites.Read(JsonSerializer.SerializeToElement(project.Metadata), document.Assets.ContainsKey(eventsPath));
        if (game == OriginalGame.X3 && document.Assets.TryGetValue(eventsPath, out var events))
        {
            try
            {
                if (document.Project.Metadata["nativeControllers"]?.GetValue<bool>() != false)
                {
                    using var json = JsonDocument.Parse(events);
                    delayedPalettes = NativePalettePlacement.Read(json.RootElement);
                }
            }
            catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error))
            {
                report(new(DiagnosticSeverity.Error, eventsPath, error.Message));
            }
        }
        foreach (var entity in document.Project.Entities)
        {
            if (entity.ClassName != "env_palette_animation") continue;
            var p = entity.Properties;
            bool Flag(string key, bool fallback = false) => p[key]?.GetValue<bool>() ?? fallback;
            string path = p["Program"]?.ToString() ?? "";
            try
            {
                if (!Flag("StartEnabled", true) || !string.IsNullOrWhiteSpace(p["RequiredWeapon"]?.ToString())) continue;
                if (!document.Assets.TryGetValue(path, out var bytes)) throw new InvalidDataException("Missing palette program.");
                var data = ProjectStorage.ReadJsonAsset(bytes).Deserialize<PaletteAnimationData>(JsonSerializerOptions.Web)
                    ?? throw new InvalidDataException("Empty palette program.");
                data.Validate();
                bool placed = Flag("SpawnOnNear");
                bool column = Flag("SpawnOnCameraColumn", placed);
                var track = new Track
                {
                    Program = path, Column = placed && column,
                    X = (ushort)entity.X, Y = (ushort)entity.Y,
                    Data = data, Camera = Flag("GateByCamera"), Horizontal = Flag("HorizontalOnly"),
                    Immediate = Flag("InitializeImmediately"), DoubleTick = Flag("AdvanceOnInitialization"),
                    RetireLeft = Flag("RetireBeforeLeftBoundary"),
                    Foreground = Flag("AffectForeground", true), Background = Flag("AffectBackground", true),
                    Start = (int)LevelSettingsEditor.Number(p["StartFrame"]),
                    Delay = (int)LevelSettingsEditor.Number(p["InitialDelay"]),
                    HorizontalStep = (int)LevelSettingsEditor.Number(p["HorizontalStep"]),
                    Bounds = p["ActivationBounds"] == null ? new(0, 0, 32767, 32767) : LevelSettingsEditor.Bounds(p["ActivationBounds"]),
                    Presence = LevelSettingsEditor.Bounds(p["PresenceBounds"])
                };
                data.ValidateStart(track.Start, track.Delay, track.HorizontalStep);
                track.NativeX3 = delayedPalettes?.Contains(new(entity.X, entity.Y, path)) == true;
                bool deferred = game == OriginalGame.X2 || track.NativeX3;
                track.WaitOnAdmission = deferred && column && !track.Immediate && track.Delay == 0 && track.HorizontalStep == 0;
                if (track.HorizontalStep > 0) track.Clock.ResetHorizontal(track.Start);
                else track.Clock.Reset(track.Start, track.Delay);
                tracks.Add(track);
            }
            catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error))
            {
                report(new(DiagnosticSeverity.Error, path, error.Message));
            }
        }
    }

    private void Retire(Track track, bool allowReentry)
    {
        track.Live = false;
        track.Retired = !allowReentry;
        track.Clock.Reset(track.Start, track.Delay);
        active.Remove(track.Program);
    }

    private static bool InBand(CameraEventBand[] bands, Track t)
    {
        foreach (var band in bands)
            if (band.Contains(t.X, t.Y)) return true;
        return false;
    }

    /// <summary>Bind the incoming snapshot before the first hit. A null mask requests a whole
    /// snapshot. Native hits can replace the same rows twice in one pointer movement.</summary>
    public void MoveTarget(CameraPreview preview, double x, double y, Action<LevelResourceState, byte?> select)
    {
        if (!writes.Enabled)
        {
            preview.MoveTarget(project, x, y);
            select(preview.Resources, null);
            return;
        }

        select(preview.Resources, null);
        preview.MoveTarget(project, x, y, (state, property) =>
        {
            if (!writes.TryGetRows(state.Palette, false, out byte rows))
                select(state, null);
            else
                select(state, property == DynamicProperty.PALETTE ? rows : (byte)0);
        });
    }

    // Keep a live overlay separate from the editable snapshot. An animation that loses
    // a row to the selector must wait for its next write, even if its clock is running.
    public void RetainRows(IReadOnlyDictionary<string, TilemapPreview> previous, byte written)
    {
        void Carry(string layout, uint?[] live)
        {
            var layer = project.Layers.FirstOrDefault(l => l.Name == layout);
            if (layer == null || !previous.TryGetValue(layer.Tilemap, out var map)) return;
            var colors = map.Palette["colors"]!.AsArray();
            for (int i = 0; i < live.Length; i++)
            {
                if ((written & (1 << (i / 16))) != 0) live[i] = null;
                else if ((i & 15) != 0 && i < colors.Count && colors[i] is { } color)
                    live[i] ??= TilemapPreview.ToArgb(color);
            }
        }
        Carry("ForegroundLayout", foreground);
        Carry("BackgroundLayout", background);
        retained = true;
    }

    // The caller discards its cached bitmaps when replacing the underlying level resources.
    public void RebindPalettes()
    {
        retained = false;
        Array.Clear(foreground);
        Array.Clear(background);
        // The pointer can cross a resource line before the next animation tick.
        // A paused X3 $33 track must leave those new colors untouched ($02:FEE4).
        foreach (var track in tracks)
            if (track.Live && track.Clock.Started && (!track.NativeX3 || camera != null && track.Inside(camera)))
                Apply(track);
    }

    private int Apply(Track t)
    {
        int dirty = 0;
        int slot = t.Data.FirstColor;
        foreach (int raw in t.Data.Frames[t.Clock.Frame].Colors)
        {
            uint rgb = 0xFF000000u | (uint)((raw & 31) << 19 | (raw & 992) << 6 | (raw >> 10 & 31) << 3);
            if ((slot & 15) != 0)
            {
                if (t.Foreground && foreground[slot] != rgb) { foreground[slot] = rgb; dirty |= 1 << (slot / 16); }
                if (t.Background && background[slot] != rgb) { background[slot] = rgb; dirty |= 1 << (slot / 16); }
            }
            slot++;
        }
        return dirty;
    }

    // A bit per affected 16-color bank, so static tiles retain their cached images.
    public int Advance(CameraPreview preview)
    {
        if (tracks.Count == 0) return 0;
        camera = preview;
        var view = preview.View;
        // A pointer jump can skip whole event bands. Repopulate the destination
        // view, retaining the clocks of programs already admitted.
        if (previous is { } last && (System.Math.Abs(view.X - last.X) > 32 || System.Math.Abs(view.Y - last.Y) > 32))
            scanner = new();
        CameraEventBand[] bands = previous == view ? [] : scanner.Step(
            unchecked((ushort)(int)System.Math.Floor(view.X)), unchecked((ushort)(int)System.Math.Floor(view.Y)));
        previous = view;
        int dirty = 0;
        foreach (var t in tracks)
        {
            if (!t.Live)
            {
                if (t.Retired || (t.Column && !InBand(bands, t)) || !active.Add(t.Program)) continue;
                t.Live = true;
                // X2 $01:F1C6 and X3 $02:FE77 return before checking the activation bounds.
                if (t.WaitOnAdmission) continue;
            }
            double x = t.Camera ? preview.View.X : preview.TargetX;
            double y = t.Camera ? preview.View.Y : preview.TargetY;
            var clock = t.Clock;
            if (t.HorizontalStep > 0)
            {
                if (clock.AdvanceHorizontal(t.Data, t.Start, t.HorizontalStep,
                        (int)System.Math.Floor(x) - t.X, out bool finished))
                    dirty |= Apply(t);
                if (finished) Retire(t, false);
                continue;
            }
            var bounds = t.Bounds;
            var area = t.Presence;
            bool retireLeft = t.RetireLeft && x < (area.Width > 0 ? area.X : bounds.X);
            bool outside = area.Width > 0 && (x < area.X || x >= area.X + area.Width || y < area.Y || y >= area.Y + area.Height);
            if (clock.Started && retireLeft)
            {
                Retire(t, true);
                continue;
            }
            bool inside = t.Inside(preview);
            bool initial = !clock.Started;
            bool changed = clock.Advance(t.Data, inside || initial && t.Immediate);
            if (initial && clock.Started && t.DoubleTick && inside)
                changed |= clock.Advance(t.Data, true);
            // PaletteAnimation checks presence only once the first frame is ready.
            if (!clock.Started) continue;
            if (outside)
            {
                Retire(t, retireLeft);
                continue;
            }
            if (changed) dirty |= Apply(t);
        }
        return dirty;
    }
}
