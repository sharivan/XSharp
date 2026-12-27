using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace XSharp.Editor;

internal enum EditorGlyph
{
    Entity, Enemy, Boss, Pickup, Object, Platform, Door,
    Logic, Auto, Timer, Relay, Switch, Branch, Gate, Compare, Random, Link, Filter, Counter, Script, Console,
    Trigger, Splitter, Hurt, Push, Teleport, Checkpoint, Camera, Spawn, Landmark, Destination,
    Environment, Palette, Light, Pulse, Audio, Music,
    Pointer, Search, Reveal, Folder, ExpandAll, CollapseAll, Clear
}

/// <summary>
/// Editor-only markers. They carry no actor frames, gameplay pivots or collision data.
/// Bitmaps belong to the UI cache and can be reused by the canvas, outline and toolbox.
/// </summary>
internal static class EntityIcons
{
    private static readonly Dictionary<(EditorGlyph Glyph, int Size), Bitmap> cache = [];

    static EntityIcons()
    {
        Application.ApplicationExit += (_, _) =>
        {
            foreach (var image in cache.Values) image.Dispose();
            cache.Clear();
        };
    }

    internal static Bitmap Get(string className, int size = 16) => Get(ForClass(className), size);

    internal static Bitmap Get(EditorGlyph glyph, int size = 16)
    {
        if (!cache.TryGetValue((glyph, size), out var icon))
        {
            icon = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            try
            {
                using var graphics = System.Drawing.Graphics.FromImage(icon);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                graphics.ScaleTransform(size / 24f, size / 24f);
                Draw(graphics, glyph);
                cache.Add((glyph, size), icon);
            }
            catch
            {
                icon.Dispose();
                throw;
            }
        }
        return icon;
    }

    private static EditorGlyph ForClass(string name) => name switch
    {
        "logic_auto" => EditorGlyph.Auto,
        "logic_timer" => EditorGlyph.Timer,
        "logic_relay" => EditorGlyph.Relay,
        "logic_switch" => EditorGlyph.Switch,
        "logic_branch" or "logic_branch_listener" or "logic_case" => EditorGlyph.Branch,
        "logic_gate" or "logic_clear_gate" => EditorGlyph.Gate,
        "logic_compare" or "logic_multicompare" => EditorGlyph.Compare,
        "logic_random" => EditorGlyph.Random,
        "logic_line_to" or "logic_lineto" => EditorGlyph.Link,
        "logic_script" => EditorGlyph.Script,
        "logic_x3_intro_signal" or "env_x3_intro_pulse" or "env_electric_discharge" or "env_shake" => EditorGlyph.Pulse,
        "logic_camera_intro" or "logic_camera_group" or "trigger_camera_lock" => EditorGlyph.Camera,
        "trigger_checkpoint" or "trigger_checkpoint_once" or "trigger_checkpoint_splitter" => EditorGlyph.Checkpoint,
        "trigger_change_dynamic_property" or "trigger_splitter" or "trigger_player_crossing" => EditorGlyph.Splitter,
        "trigger_hurt" => EditorGlyph.Hurt,
        "trigger_push" => EditorGlyph.Push,
        "trigger_teleport" or "trigger_teleport_relative" or "trigger_scene_transfer" => EditorGlyph.Teleport,
        "info_teleport_destination" or "info_item_tracer_target" => EditorGlyph.Destination,
        "info_landmark" => EditorGlyph.Landmark,
        "point_console" => EditorGlyph.Console,
        "env_palette_animation" => EditorGlyph.Palette,
        "env_highway_light" or "env_power_plant_light" => EditorGlyph.Light,
        "ambient_generic" => EditorGlyph.Audio,
        "boss_door" => EditorGlyph.Door,
        "func_bk_elevator" or "func_vertical_lift" or "func_lift_platform" or "prop_hover_platform" => EditorGlyph.Platform,
        "heart_tank" or "life_up" or "sub_tank" => EditorGlyph.Pickup,
        "original_object" => EditorGlyph.Object,
        "trigger" => EditorGlyph.Trigger,
        null or "" => EditorGlyph.Entity,
        _ when name.StartsWith("trigger_", StringComparison.Ordinal) => EditorGlyph.Trigger,
        _ when name.StartsWith("filter_", StringComparison.Ordinal) => EditorGlyph.Filter,
        _ when name.StartsWith("math_", StringComparison.Ordinal) => EditorGlyph.Counter,
        _ when name.StartsWith("env_", StringComparison.Ordinal) => EditorGlyph.Environment,
        _ when name.EndsWith("_spawner", StringComparison.Ordinal) => EditorGlyph.Spawn,
        _ when name.StartsWith("logic_", StringComparison.Ordinal) => EditorGlyph.Logic,
        _ when name.StartsWith("enemy_", StringComparison.Ordinal) => EditorGlyph.Enemy,
        _ when name.StartsWith("boss_", StringComparison.Ordinal) || name.StartsWith("miniboss_", StringComparison.Ordinal) => EditorGlyph.Boss,
        _ when name.EndsWith("_recover", StringComparison.Ordinal) => EditorGlyph.Pickup,
        _ when name.StartsWith("func_", StringComparison.Ordinal) || name.StartsWith("prop_", StringComparison.Ordinal)
            || name.StartsWith("vehicle_", StringComparison.Ordinal) => EditorGlyph.Object,
        _ => EditorGlyph.Entity
    };

    private static Color Accent(EditorGlyph glyph) => glyph switch
    {
        EditorGlyph.Enemy or EditorGlyph.Boss or EditorGlyph.Hurt => Color.FromArgb(255, 139, 141),
        EditorGlyph.Trigger or EditorGlyph.Splitter or EditorGlyph.Push or EditorGlyph.Teleport => Color.FromArgb(255, 204, 111),
        EditorGlyph.Spawn or EditorGlyph.Pickup or EditorGlyph.Checkpoint or EditorGlyph.Camera
            or EditorGlyph.Landmark or EditorGlyph.Destination => Color.FromArgb(110, 234, 190),
        EditorGlyph.Audio or EditorGlyph.Music => Color.FromArgb(255, 160, 213),
        EditorGlyph.Environment or EditorGlyph.Light or EditorGlyph.Pulse or EditorGlyph.Palette
            or EditorGlyph.Platform or EditorGlyph.Door or EditorGlyph.Object => Color.FromArgb(115, 213, 255),
        EditorGlyph.Entity or EditorGlyph.Pointer or EditorGlyph.Search or EditorGlyph.Reveal or EditorGlyph.Folder
            or EditorGlyph.ExpandAll or EditorGlyph.CollapseAll or EditorGlyph.Clear
            => Color.FromArgb(226, 237, 255),
        _ => Color.FromArgb(201, 178, 255)
    };

    private static void Draw(System.Drawing.Graphics g, EditorGlyph glyph)
    {
        var color = Accent(glyph);
        using var tile = new GraphicsPath();
        tile.AddArc(1, 1, 10, 10, 180, 90);
        tile.AddArc(13, 1, 10, 10, 270, 90);
        tile.AddArc(13, 13, 10, 10, 0, 90);
        tile.AddArc(1, 13, 10, 10, 90, 90);
        tile.CloseFigure();
        using var ground = new SolidBrush(Color.FromArgb(23, 34, 49));
        using var rim = new Pen(Color.FromArgb(164, color), 1.2f);
        g.FillPath(ground, tile);
        g.DrawPath(rim, tile);

        // A 24-unit grid keeps a stroke wider than one physical pixel at the 16 px list size.
        using var ink = new SolidBrush(color);
        using var pen = new Pen(color, 2.25f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        void Stroke(params PointF[] points) => g.DrawLines(pen, points);
        void Solid(params PointF[] points) => g.FillPolygon(ink, points);
        void Dot(float x, float y, float radius = 2) => g.FillEllipse(ink, x - radius, y - radius, 2 * radius, 2 * radius);

        switch (glyph)
        {
            case EditorGlyph.Entity:
                Stroke(new(12, 5), new(19, 12), new(12, 19), new(5, 12), new(12, 5));
                Dot(12, 12);
                break;
            case EditorGlyph.Enemy:
                Stroke(new(12, 5), new(19, 18), new(5, 18), new(12, 5));
                Stroke(new(12, 10), new(12, 12));
                Dot(12, 15, 1.1f);
                break;
            case EditorGlyph.Boss:
                Solid(new(4, 7), new(9, 11), new(12, 5), new(15, 11), new(20, 7), new(18, 15), new(6, 15));
                Stroke(new(7, 18), new(17, 18));
                break;
            case EditorGlyph.Pickup:
                g.FillRectangle(ink, 10, 5, 4, 14);
                g.FillRectangle(ink, 5, 10, 14, 4);
                break;
            case EditorGlyph.Object:
                Stroke(new(6, 8.5f), new(12, 5), new(18, 8.5f), new(18, 15.5f), new(12, 19), new(6, 15.5f), new(6, 8.5f));
                Stroke(new(6, 9), new(12, 12), new(18, 9));
                Stroke(new(12, 12), new(12, 18));
                break;
            case EditorGlyph.Platform:
                Stroke(new(8, 10), new(12, 6), new(16, 10));
                Stroke(new(12, 7), new(12, 14));
                g.FillRectangle(ink, 5, 16, 14, 3);
                break;
            case EditorGlyph.Door:
                Stroke(new(6, 18), new(6, 6), new(17, 6), new(17, 18));
                Solid(new(6, 6), new(13, 8), new(13, 20), new(6, 18));
                g.FillEllipse(ground, 9, 12, 2.5f, 2.5f);
                break;
            case EditorGlyph.Logic:
                Stroke(new(6, 12), new(11, 12), new(11, 7), new(17, 7));
                Stroke(new(11, 12), new(11, 17), new(17, 17));
                Dot(6, 12, 2.5f); Dot(17, 7, 2.5f); Dot(17, 17, 2.5f);
                break;
            case EditorGlyph.Auto:
                Solid(new(8, 5), new(19, 12), new(8, 19));
                break;
            case EditorGlyph.Timer:
                g.DrawEllipse(pen, 5.5f, 5.5f, 13, 13);
                Stroke(new(12, 8), new(12, 12), new(15, 14));
                break;
            case EditorGlyph.Relay:
                Dot(6, 15, 2.5f); Dot(18, 15, 2.5f);
                Stroke(new(6, 15), new(16, 7));
                break;
            case EditorGlyph.Switch:
                g.DrawArc(pen, 5, 8, 8, 8, 90, 180);
                g.DrawArc(pen, 11, 8, 8, 8, -90, 180);
                Stroke(new(9, 8), new(15, 8)); Stroke(new(9, 16), new(15, 16));
                Dot(15, 12, 2);
                break;
            case EditorGlyph.Branch:
                Stroke(new(12, 18), new(12, 12), new(6, 7));
                Stroke(new(12, 12), new(18, 7));
                Dot(6, 7, 2.5f); Dot(18, 7, 2.5f);
                break;
            case EditorGlyph.Gate:
                Stroke(new(11, 6), new(8, 6), new(8, 18), new(11, 18));
                g.DrawArc(pen, 5, 6, 12, 12, -90, 180);
                Stroke(new(5, 9), new(8, 9)); Stroke(new(5, 15), new(8, 15)); Stroke(new(17, 12), new(20, 12));
                break;
            case EditorGlyph.Compare:
                Stroke(new(10, 7), new(5, 12), new(10, 17));
                Stroke(new(14, 10), new(19, 10)); Stroke(new(14, 14), new(19, 14));
                break;
            case EditorGlyph.Random:
                g.DrawRectangle(pen, 6, 6, 12, 12);
                Dot(9, 9, 1.5f); Dot(12, 12, 1.5f); Dot(15, 15, 1.5f);
                break;
            case EditorGlyph.Link:
                Dot(6.5f, 17.5f, 2.5f); Dot(17.5f, 6.5f, 2.5f);
                Stroke(new(7, 17), new(17, 7));
                break;
            case EditorGlyph.Filter:
                Solid(new(4, 6), new(20, 6), new(14, 13), new(14, 17), new(10, 19), new(10, 13));
                break;
            case EditorGlyph.Counter:
                Stroke(new(7, 10), new(17, 10)); Stroke(new(12, 5), new(12, 15));
                Stroke(new(7, 18), new(17, 18));
                break;
            case EditorGlyph.Script:
                Stroke(new(8, 8), new(4, 12), new(8, 16));
                Stroke(new(16, 8), new(20, 12), new(16, 16));
                Stroke(new(14, 5), new(10, 19));
                break;
            case EditorGlyph.Console:
                Stroke(new(6, 7), new(11, 12), new(6, 17));
                Stroke(new(12, 17), new(18, 17));
                break;
            case EditorGlyph.Trigger:
                Solid(new(13, 4), new(5, 14), new(11, 14), new(10, 20), new(19, 10), new(13, 10));
                break;
            case EditorGlyph.Splitter:
                Stroke(new(12, 5), new(12, 19)); Stroke(new(5, 12), new(19, 12));
                Stroke(new(8, 9), new(5, 12), new(8, 15)); Stroke(new(16, 9), new(19, 12), new(16, 15));
                break;
            case EditorGlyph.Hurt:
                Solid(new(4, 17), new(7, 8), new(9, 14), new(12, 5), new(15, 14), new(17, 8), new(20, 17));
                break;
            case EditorGlyph.Push:
                Stroke(new(6, 7), new(11, 12), new(6, 17));
                Stroke(new(13, 7), new(18, 12), new(13, 17));
                break;
            case EditorGlyph.Teleport:
                g.DrawEllipse(pen, 12, 5, 7, 14);
                Stroke(new(4, 12), new(15, 12)); Stroke(new(11, 8), new(15, 12), new(11, 16));
                break;
            case EditorGlyph.Checkpoint:
                Stroke(new(6, 5), new(6, 19));
                Solid(new(6, 6), new(19, 6), new(16, 10), new(19, 14), new(6, 14));
                break;
            case EditorGlyph.Camera:
                g.FillRectangle(ink, 5, 7, 10, 10);
                Solid(new(16, 10), new(20, 7), new(20, 17), new(16, 14));
                g.FillEllipse(ground, 8, 10, 4, 4);
                break;
            case EditorGlyph.Spawn:
                g.DrawArc(pen, 5, 11, 14, 7, -10, 200);
                Stroke(new(12, 14), new(12, 5)); Stroke(new(8, 9), new(12, 5), new(16, 9));
                break;
            case EditorGlyph.Landmark:
                Stroke(new(11, 5), new(11, 19)); Stroke(new(7, 19), new(15, 19));
                Solid(new(5, 7), new(16, 7), new(20, 10), new(16, 13), new(5, 13));
                break;
            case EditorGlyph.Destination:
                Dot(12, 10, 6);
                Solid(new(6.5f, 12), new(12, 20), new(17.5f, 12));
                g.FillEllipse(ground, 9.5f, 7.5f, 5, 5);
                break;
            case EditorGlyph.Environment:
                Solid(new(4, 9), new(12, 5), new(20, 9), new(12, 13));
                Stroke(new(5, 14), new(12, 18), new(19, 14));
                break;
            case EditorGlyph.Palette:
                g.FillEllipse(Brushes.LightCoral, 5, 5, 6, 6);
                g.FillEllipse(Brushes.Gold, 13, 5, 6, 6);
                g.FillEllipse(Brushes.Aquamarine, 5, 13, 6, 6);
                Dot(16, 16, 3);
                break;
            case EditorGlyph.Light:
                Dot(12, 12, 3.5f);
                for (int i = 0; i < 8; i++)
                {
                    float x = MathF.Cos(i * MathF.PI / 4), y = MathF.Sin(i * MathF.PI / 4);
                    Stroke(new(12 + 6 * x, 12 + 6 * y), new(12 + 7.5f * x, 12 + 7.5f * y));
                }
                break;
            case EditorGlyph.Pulse:
                Stroke(new(4, 12), new(8, 12), new(10, 6), new(14, 18), new(16, 12), new(20, 12));
                break;
            case EditorGlyph.Audio:
                Solid(new(5, 9), new(8, 9), new(13, 5), new(13, 19), new(8, 15), new(5, 15));
                g.DrawArc(pen, 10, 6, 9, 12, -55, 110);
                break;
            case EditorGlyph.Music:
                Stroke(new(9, 16), new(9, 8), new(18, 6), new(18, 14));
                Dot(7, 16, 2.8f); Dot(16, 14, 2.8f);
                break;
            case EditorGlyph.Pointer:
                Solid(new(6, 4), new(19, 12), new(13, 13), new(16, 18), new(13, 20), new(10, 15), new(6, 19));
                break;
            case EditorGlyph.Search:
                g.DrawEllipse(pen, 5, 5, 10, 10);
                Stroke(new(14, 14), new(19, 19));
                break;
            case EditorGlyph.Reveal:
                g.DrawEllipse(pen, 6, 6, 12, 12); Dot(12, 12);
                Stroke(new(12, 4), new(12, 7)); Stroke(new(12, 17), new(12, 20));
                Stroke(new(4, 12), new(7, 12)); Stroke(new(17, 12), new(20, 12));
                break;
            case EditorGlyph.Folder:
                Solid(new(5, 6), new(10, 6), new(12, 8), new(19, 8), new(19, 18), new(5, 18));
                g.FillRectangle(ground, 6, 10, 12, 1.5f);
                break;
            case EditorGlyph.ExpandAll:
                Stroke(new(7, 10), new(12, 5), new(17, 10));
                Stroke(new(7, 14), new(12, 19), new(17, 14));
                break;
            case EditorGlyph.CollapseAll:
                Stroke(new(7, 5), new(12, 10), new(17, 5));
                Stroke(new(7, 19), new(12, 14), new(17, 19));
                break;
            case EditorGlyph.Clear:
                Stroke(new(7, 7), new(17, 17)); Stroke(new(7, 17), new(17, 7));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(glyph));
        }
    }
}
