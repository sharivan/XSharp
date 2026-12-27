using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.LevelEditing;

/// <summary>Device-free geometric camera/trigger preview. It does not simulate player physics or camera easing.</summary>
public sealed class CameraPreview
{
    public CameraRegion Bounds { get; private set; }
    public CameraRegion View { get; private set; }
    public double TargetX { get; private set; }
    public double TargetY { get; private set; }
    public int Checkpoint { get; private set; }
    public Guid? LastTrigger { get; private set; }
    public int Width { get; private set; } = 256;
    public int Height { get; private set; } = 224;
    public LevelResourceState Resources { get; private set; }
    public Guid? LastDynamicTrigger { get; private set; }
    private bool hasTarget;
    private bool scrolling, repeat, sampleBefore;
    private Vector speed, wrap, scale, scrollOrigin, sampledCamera, previousCamera;
    public void Resize(int width, int height)
    {
        if (width is < 64 or > 4096 || height is < 64 or > 4096)
            throw new ArgumentOutOfRangeException(nameof(width), "Camera dimensions must be between 64 and 4096 pixels.");
        Width = width; Height = height;
    }
    public void Reset(LevelProject project, int checkpoint = 0)
    {
        Checkpoint = System.Math.Clamp(checkpoint, 0, System.Math.Max(0, project.Checkpoints.Count - 1));
        var cp = CurrentCheckpoint(project);
        Bounds = cp?["boundingBox"] is { } box ? LevelSettingsEditor.Bounds(box) : new(0, 0, project.Width * 16, project.Height * 16);
        var camera = cp?["camera"] ?? project.Metadata["camera"];
        View = new(LevelSettingsEditor.Number(camera?["x"]), LevelSettingsEditor.Number(camera?["y"]), Width, Height);
        TargetX = View.X + Width / 2.0; TargetY = View.Y + Height / 2.0;
        hasTarget = false; LastTrigger = null; LastDynamicTrigger = null;
        var resource = cp ?? project.Metadata;
        Resources = new((int)LevelSettingsEditor.Number(resource["objectTile"]), (int)LevelSettingsEditor.Number(resource["backgroundTile"]), (int)LevelSettingsEditor.Number(resource["palette"]));
        ResetScroll(project);
    }

    public void ResetScroll(LevelProject project, Action<ProjectDiagnostic>? report = null)
    {
        scrolling = false;
        foreach (var entity in project.Entities)
        {
            if (entity.ClassName != "env_background_scroll") continue;
            var p = entity.Properties;
            Vector Read(string name, double x = 0, double y = 0) => new(
                LevelSettingsEditor.Number(p[name]?["x"], x), LevelSettingsEditor.Number(p[name]?["y"], y));
            try
            {
                if (p["Enabled"]?.GetValue<bool>() == false) continue;
                speed = Read("Speed", 1);
                scale = Read("CameraScale", 0, 0.5);
                wrap = Read("WrapSize", 8192);
                scrollOrigin = Read("InitialScroll");
                if (p["CheckpointHorizontalOrigin"]?.GetValue<bool>() == true)
                    scrollOrigin += new Vector(LevelSettingsEditor.Number(CurrentCheckpoint(project)?["background"]?["x"]), 0);
                repeat = p["RepeatHorizontally"]?.GetValue<bool>() ?? true;
                sampleBefore = p["SampleBeforeCameraUpdate"]?.GetValue<bool>() ?? false;
                previousCamera = new(View.X, View.Y);
                sampledCamera = BackgroundScroll.Parallax(previousCamera, scale);
                scrolling = true;
                break;
            }
            catch (Exception error) when (ProjectDiagnostics.Recoverable(error))
            {
                report?.Invoke(new(DiagnosticSeverity.Error, entity.ClassName, error.Message));
            }
        }
    }

    public bool AdvanceScroll(int ticks)
    {
        if (!scrolling || ticks <= 0) return false;
        var previous = scrollOrigin + sampledCamera;
        var current = new Vector(View.X, View.Y);
        sampledCamera = BackgroundScroll.Parallax(sampleBefore && ticks == 1 ? previousCamera : current, scale);
        previousCamera = current;
        for (int i = 0; i < ticks; i++)
            scrollOrigin = BackgroundScroll.Step(scrollOrigin, speed, wrap);
        return previous != scrollOrigin + sampledCamera;
    }

    private JsonNode? CurrentCheckpoint(LevelProject project) => project.Checkpoints.Count > Checkpoint ? project.Checkpoints[Checkpoint] : null;
    public static CameraRegion? TriggerBounds(ProjectEntity entity)
    {
        if (entity.ClassName != "trigger" && !entity.ClassName.StartsWith("trigger_", StringComparison.Ordinal)) return null;
        var box = entity.Properties["boundingBox"] ?? entity.Properties["boudingBox"] ??
            entity.Properties.FirstOrDefault(p => p.Key.Equals("Hitbox", StringComparison.OrdinalIgnoreCase)).Value;
        if (box is not JsonObject)
        {
            if (entity.ClassName == "trigger_checkpoint") return new(entity.X, entity.Y - 112, 128, 224);
            var local = entity.ClassName switch
            {
                "trigger_splitter" or "trigger_checkpoint_splitter" or "trigger_change_dynamic_property" => SplitterTrigger.DefaultBounds,
                "trigger" or "trigger_once" or "trigger_multiple" or "trigger_hurt" or "trigger_push" or
                    "trigger_teleport" or "trigger_teleport_relative" or "trigger_checkpoint_once" => EntryTrigger.DefaultBounds,
                _ => Box.EMPTY_BOX
            };
            return local.Width > 0 && local.Height > 0
                ? new(entity.X + local.Left.DoubleValue, entity.Y + local.Top.DoubleValue, local.Width.DoubleValue, local.Height.DoubleValue)
                : null;
        }
        var result = LevelSettingsEditor.Bounds(box);
        return result.Width > 0 && result.Height > 0 ? result : null;
    }
    public static CameraRegion ApplyLock(CameraRegion bounds, ProjectEntity entity)
    {
        if (TriggerBounds(entity) is not { } trigger) return bounds;
        double left = bounds.X, top = bounds.Y, right = left + bounds.Width, bottom = top + bounds.Height;
        double ox = trigger.X + trigger.Width / 2, oy = trigger.Y + trigger.Height / 2;
        if (entity.Properties["extensions"] is JsonArray extensions)
            foreach (var point in extensions)
            {
                double x = LevelSettingsEditor.Number(point?["x"]), y = LevelSettingsEditor.Number(point?["y"]);
                // Same axis/sign convention as BaseEngine.UpdateCameraConstraintsBox.
                if (y == 0) { if (x < 0) left = ox + x; else right = ox + x; }
                else if (x == 0) { if (y < 0) top = oy + y; else bottom = oy + y; }
            }
        foreach (var property in entity.Properties)
        {
            if (property.Value is null) continue;
            string key = property.Key.ToLowerInvariant();
            if (key is not ("minimumx" or "maximumx" or "minimumy" or "maximumy")) continue;
            double value = LevelSettingsEditor.Number(property.Value);
            switch (key)
            {
                case "minimumx": left = value; break;
                case "maximumx": right = value; break;
                case "minimumy": top = value; break;
                case "maximumy": bottom = value; break;
            }
        }
        return new(left, top, right - left, bottom - top);
    }
    public CameraRegion SelectedLock(LevelProject project, ProjectEntity entity)
    {
        var cp = CurrentCheckpoint(project);
        var initial = cp?["boundingBox"] is { } box ? LevelSettingsEditor.Bounds(box) : new CameraRegion(0, 0, project.Width * 16, project.Height * 16);
        return ApplyLock(initial, entity);
    }
    private static bool InitiallyEnabled(ProjectEntity entity)
    {
        foreach (var property in entity.Properties)
        {
            string? value = property.Value?.ToString();
            if (property.Key.Equals("Enabled", StringComparison.OrdinalIgnoreCase) &&
                (value == "0" || string.Equals(value, "false", StringComparison.OrdinalIgnoreCase))) return false;
            if (property.Key.Equals("StartDisabled", StringComparison.OrdinalIgnoreCase) &&
                (value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase))) return false;
        }
        return true;
    }

    public void MoveTarget(LevelProject project, double x, double y) => MoveTarget(project, x, y, null);

    internal void MoveTarget(LevelProject project, double x, double y, Action<LevelResourceState, DynamicProperty>? select)
    {
        // Segment intersections avoid missing thin triggers during fast pointer movement.
        var hits = new List<(double Time, ProjectEntity Entity, bool? Forward)>();
        if (hasTarget)
            foreach (var entity in project.Entities.Where(e => e.ClassName == "trigger_change_dynamic_property" && InitiallyEnabled(e)))
            {
                bool horizontal = entity.Properties["orientation"]?.ToString().Equals("horizontal", StringComparison.OrdinalIgnoreCase) == true;
                double previous = horizontal ? TargetY : TargetX, next = horizontal ? y : x, axis = horizontal ? entity.Y : entity.X;
                bool forward = previous < axis && next >= axis, backward = previous >= axis && next < axis;
                if (!forward && !backward) continue;
                double time = (axis - previous) / (next - previous);
                double cross = horizontal ? TargetX + (x - TargetX) * time : TargetY + (y - TargetY) * time;
                if (TriggerBounds(entity) is not { } box) continue;
                if (cross >= (horizontal ? box.X : box.Y) && cross < (horizontal ? box.X + box.Width : box.Y + box.Height)) hits.Add((time, entity, forward));
            }
        foreach (var entity in project.Entities.Where(e => e.ClassName == "trigger_camera_lock"))
            if (InitiallyEnabled(entity) && TriggerBounds(entity) is { } region)
            {
                // Box.Contains includes the top and left edges only. Process locks still
                // touching the final point after crossings, in stable placement order.
                bool Inside(double px, double py) => px >= region.X && px < region.X + region.Width && py >= region.Y && py < region.Y + region.Height;
                bool wasInside = hasTarget && Inside(TargetX, TargetY);
                if (Inside(x, y))
                {
                    if (!wasInside || entity.Properties["ReapplyWhileTouching"]?.ToString().Equals("false", StringComparison.OrdinalIgnoreCase) != true)
                        hits.Add((1, entity, null));
                    continue;
                }
                if (!hasTarget || wasInside) continue;
                double enter = 0, exit = 1;
                bool Axis(double start, double delta, double min, double max)
                {
                    if (delta == 0) return start >= min && start < max;
                    double a = (min - start) / delta, b = (max - start) / delta;
                    enter = System.Math.Max(enter, System.Math.Min(a, b)); exit = System.Math.Min(exit, System.Math.Max(a, b));
                    return enter <= exit;
                }
                if (Axis(TargetX, x - TargetX, region.X, region.X + region.Width) &&
                    Axis(TargetY, y - TargetY, region.Y, region.Y + region.Height) &&
                    (enter < exit || Inside(TargetX + enter * (x - TargetX), TargetY + enter * (y - TargetY))))
                    hits.Add((enter, entity, null));
            }
        foreach (var hit in hits.OrderBy(h => h.Time))
        {
            if (hit.Forward is bool forward)
            {
                string key = forward ? "forward" : "backward";
                int value = (int)LevelSettingsEditor.Number(hit.Entity.Properties[key]);
                switch (hit.Entity.Properties["prop"]?.ToString().Trim().ToLowerInvariant())
                {
                    case "objecttile" or "object_tile":
                        Resources = Resources with { ObjectTile = value };
                        select?.Invoke(Resources, DynamicProperty.OBJECT_TILE);
                        break;
                    case "backgroundtile" or "background_tile":
                        Resources = Resources with { BackgroundTile = value };
                        select?.Invoke(Resources, DynamicProperty.BACKGROUND_TILE);
                        break;
                    case "palette":
                        Resources = Resources with { Palette = value };
                        select?.Invoke(Resources, DynamicProperty.PALETTE);
                        break;
                }
                LastDynamicTrigger = hit.Entity.Id;
            }
            else { Bounds = ApplyLock(Bounds, hit.Entity); LastTrigger = hit.Entity.Id; }
        }
        TargetX = x; TargetY = y; hasTarget = true;
        // Ordered clamps also handle imported limits narrower than the viewport, as Camera.ClampToBounds does.
        double Clamp(double value, double min, double max) => value < min ? min : value > max ? max : value;
        double cx = Clamp(x, Bounds.X + Width / 2.0, System.Math.Min(Bounds.X + Bounds.Width, project.Width * 16) - Width / 2.0);
        double cy = Clamp(y, Bounds.Y + Height / 2.0, System.Math.Min(Bounds.Y + Bounds.Height, project.Height * 16) - Height / 2.0);
        View = new(System.Math.Floor(cx - Width / 2.0), System.Math.Floor(cy - Height / 2.0), Width, Height);
    }
    public CameraRegion BackgroundSource(LevelProject project)
    {
        if (scrolling)
        {
            var position = scrollOrigin + sampledCamera;
            return new(position.X, position.Y, Width, Height);
        }
        var cp = CurrentCheckpoint(project);
        int scroll = (int)LevelSettingsEditor.Number(cp?["scroll"]);
        var camera = cp?["camera"] ?? project.Metadata["camera"];
        var background = cp?["background"];
        return (scroll & 2) != 0 ? View : new((View.X - LevelSettingsEditor.Number(camera?["x"])) / 2 + LevelSettingsEditor.Number(background?["x"]),
            (View.Y - LevelSettingsEditor.Number(camera?["y"])) / 2 + LevelSettingsEditor.Number(background?["y"]), Width, Height);
    }
    public bool RepeatsBackground(LevelProject project) => scrolling ? repeat : ((int)LevelSettingsEditor.Number(CurrentCheckpoint(project)?["scroll"]) & 16) != 0;
    public static IEnumerable<ProjectEntity> ResolveTarget(LevelProject project, ProjectEntity source, string target)
    {
        if (target.Equals("!self", StringComparison.OrdinalIgnoreCase) || target.Equals("!caller", StringComparison.OrdinalIgnoreCase)) return [source];
        if (string.IsNullOrWhiteSpace(target) || EntitySelector.IsProcedural(target)) return [];
        if (Guid.TryParse(target.TrimStart('@'), out var id)) return project.Entities.Where(e => e.Id == id);
        var match = EntitySelector.CreateMatcher(target);
        // Outputs dispatch by targetname; class fallback is not enabled by runtime I/O.
        return project.Entities.Where(e => !string.IsNullOrEmpty(e.TargetName) && match(e.TargetName));
    }
}
