using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using XSharp.Enemies.Common;
using XSharp.Engine.Entities.Logical;
using XSharp.LevelEditing;
using XSharp.Objects.Common;
using XSharp.Objects.X2;
using Box = XSharp.Math.Fixed.Geometry.Box;
using EngineColor = XSharp.Graphics.Color;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Editor;

/// <summary>Reads presentation data only. Never creates actors or runs a gameplay precache/controller.</summary>
internal sealed class EntitySprites : IDisposable
{
    internal sealed record Image(Bitmap Bitmap, double PivotX, double PivotY);
    internal bool IsSplitter(ProjectEntity entity, LevelProject project) =>
        EditorCatalog.Resolve(entity, project, catalog)?.Schema?.Type is { } type && typeof(XSharp.Engine.Entities.Triggers.SplitterTrigger).IsAssignableFrom(type);
    internal IEnumerable<ProjectEntity> ReferenceTargets(ProjectEntity entity, LevelProject project, ProjectOutputIndex? index = null)
    {
        var schema = EditorCatalog.Resolve(entity, project, catalog)?.Schema;
        if (schema == null) yield break;
        bool teleport = schema.Type == typeof(XSharp.Engine.Entities.Triggers.TriggerTeleport);
        foreach (var property in schema.Properties)
        {
            bool marker = teleport && property.Name is "Target" or "Landmark";
            bool filter = (typeof(XSharp.Engine.Entities.Triggers.EntryTrigger).IsAssignableFrom(schema.Type) && property.Name == "FilterName") ||
                (schema.Type == typeof(XSharp.Engine.Entities.Logical.FilterMulti) && property.Name is "Filter01" or "Filter02" or "Filter03" or "Filter04" or "Filter05");
            if (!marker && !filter && !typeof(XSharp.Engine.Entities.Entity).IsAssignableFrom(property.PropertyType))
                continue;
            index ??= new ProjectOutputIndex(project);
            string? alias = property.Name == nameof(XSharp.Engine.Entities.Entity.Parent) ? "parentname" : null;
            if (index.Property(entity, property.Name, alias) is not System.Text.Json.Nodes.JsonValue value ||
                !value.TryGetValue<string>(out var selector)) continue;
            // Startup property links have no event caller. Teleport's caller is
            // the actor touching the volume, which is also unknown to the editor.
            if (string.Equals(selector, "!caller", StringComparison.OrdinalIgnoreCase)) continue;
            // EntityOutputSystem binds a branch listener's group, but resolves
            // ordinary entity-valued properties to the first named match.
            bool group = typeof(LogicalBranchListener).IsAssignableFrom(schema.Type) && property.PropertyType == typeof(LogicalBranch);
            foreach (var target in index.Resolve(entity, selector, classFallback: group).Matches)
            {
                yield return target;
                if (!group) break;
            }
        }
    }
    private readonly IReadOnlyList<CatalogItem> catalog;
    private readonly Dictionary<string, Image?> cache = [];
    private readonly Dictionary<string, LegacyFrame> legacy;
    internal readonly List<string> Diagnostics = [];
    private sealed class LegacyFrame
    {
        public string Type { get; set; } = ""; public string Assembly { get; set; } = ""; public string Resource { get; set; } = "";
        public int X
        {
            get; set;
        }
        public int Y
        {
            get; set;
        }
        public int Width
        {
            get; set;
        }
        public int Height
        {
            get; set;
        }
        public double PivotX
        {
            get; set;
        }
        public double PivotY
        {
            get; set;
        }
        public string Origin { get; set; } = ""; public string Palette { get; set; } = "";
    }
    internal EntitySprites(IReadOnlyList<CatalogItem> catalog)
    {
        this.catalog = catalog;
        string file = Path.Combine(AppContext.BaseDirectory, "Assets/Entities/LegacySprites.json");
        legacy = JsonSerializer.Deserialize<LegacyFrame[]>(File.ReadAllBytes(file), LevelProject.JsonOptions)!.ToDictionary(f => f.Type);
    }
    internal Image? Get(ProjectEntity entity, LevelProject project)
    {
        var item = EditorCatalog.Resolve(entity, project, catalog);
        if (item?.Schema?.Type is not Type type)
            return null;
        if (item.ClassName == "boss_door")
            type = typeof(XSharp.Engine.Entities.Entity).Assembly.GetTypes().First(t => t.Name == "BossDoorSprite");
        if (type == typeof(XSharp.Engine.Entities.Entity))
            return null;
        var definition = project.EntityClasses.FirstOrDefault(c => c.Name == entity.ClassName) ?? item.Definition;
        var values = EntityClassKeyValues.RuntimeProperties(entity, definition);
        int subtype = (int) LevelSettingsEditor.Number(values["subid"]);
        bool mounted = item.ClassName == "enemy_rideroid_g" && (values["subid"] != null
            ? subtype == 0x80 : bool.TryParse(values["StartsMounted"]?.ToString(), out bool startsMounted) && startsMounted);
        bool lift = type == typeof(Engine.Entities.Objects.VerticalLift);
        bool narrow = lift && bool.TryParse(entity.Properties["Narrow"]?.ToString(), out bool isNarrow) && isNarrow;
        string key = type.FullName + ":" + subtype + ":" + project.Metadata["stageId"] + (narrow ? ":narrow" : "") + (mounted ? ":mounted" : "");
        if (cache.TryGetValue(key, out var cached))
            return cached;
        try
        {
            int half = narrow ? 18 : 32;
            var frame = lift
                ? Crop(type.Assembly, "Sprites.Objects.Boomer Kuwanger Elevator.png", 80 - half, 0, 2 * half, 16, half, 8)
                : Read(type, item, subtype, mounted);
            if (frame == null)
            {
                cache[key] = null;
                return null;
            }
            if (type.Name == "RideArmor" && LevelSettingsEditor.Number(project.Metadata["stageId"]) == 8)
            {
                var data = ((OriginalObjectDefinition) type.GetProperty("Data")!.GetValue(null)!).Art;
                uint Pixel(int[] c) => unchecked((uint) Color.FromArgb(c[3], c[0], c[1], c[2]).ToArgb());
                var remap = data.Palette.Select((c, i) => (Color: Pixel(c), Index: i)).Where(p => p.Index != 0).ToDictionary(p => p.Color, p => Pixel(XSharp.Objects.X1.NativeRideArmorData.GreenPalette[p.Index]));
                for (int i = 0; i < frame.Pixels.Length; i++)
                    if (remap.TryGetValue(frame.Pixels[i], out uint color))
                        frame.Pixels[i] = color;
            }
            return cache[key] = FromFrame(frame);
        }
        catch (Exception error) { Diagnostics.Add(item.ClassName + ": " + error.Message); cache[key] = null; return null; }
    }
    internal static Image FromFrame(EntitySpriteFrame frame)
    {
        var bitmap = new Bitmap(frame.Width, frame.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        try
        {
            var bits = bitmap.LockBits(new(0, 0, frame.Width, frame.Height), System.Drawing.Imaging.ImageLockMode.WriteOnly, bitmap.PixelFormat);
            try
            {
                // Copy packed ARGB unchanged, without a second sheet-sized transfer buffer.
                var colors = new int[System.Math.Min(frame.Pixels.Length, 16384)];
                for (int offset = 0; offset < frame.Pixels.Length; offset += colors.Length)
                {
                    int count = System.Math.Min(colors.Length, frame.Pixels.Length - offset);
                    Buffer.BlockCopy(frame.Pixels, offset * sizeof(int), colors, 0, count * sizeof(int));
                    System.Runtime.InteropServices.Marshal.Copy(colors, 0, bits.Scan0 + offset * sizeof(int), count);
                }
            }
            finally { bitmap.UnlockBits(bits); }
            return new(bitmap, frame.PivotX, frame.PivotY);
        }
        catch { bitmap.Dispose(); throw; }
    }

    private EntitySpriteFrame? Read(Type type, CatalogItem item, int subtype, bool mounted)
    {
        if (type == typeof(RabbitRideArmor))
        {
            var idle = RabbitRideArmorVisuals.Idle;
            return Crop(type.Assembly, RabbitRideArmorVisuals.ResourceName, idle.X, idle.Y, idle.Width, idle.Height,
                idle.PivotX, idle.PivotY, transparentRgb: RabbitRideArmorVisuals.BackgroundRgb);
        }
        if ((item.Art ?? type.GetProperty("Data", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as EnemyDefinition) is EnemyDefinition data)
        {
            if (!data.HasSpriteBody) return null;
            if (type.Name == "ArmorSoldier" && (subtype & 128) == 0)
                data = (EnemyDefinition) type.Assembly.GetTypes().First(t => t.Name == "ArmorSoldierPilot").GetProperty("Data", BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;
            // Rideroid G selects script 29 on foot and script 0 inside the armor.
            int idle = item.ClassName == "enemy_rideroid_g" ? mounted ? 0 : 56 : data.Art.Idle[0];
            var frame = data.Art.Frames[idle];
            return Crop(data.ActorType.Assembly, "Enemies." + data.ActorType.Name + ".png", frame.Left, frame.Top, frame.Width, frame.Height, frame.OriginX, frame.OriginY);
        }
        if (type.GetProperty("Data", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) is OriginalObjectDefinition obj)
        {
            int index = 0;
            if (type.Name == "RideArmor")
            {
                var clock = new OriginalObjectAnimation();
                clock.Set(9, OriginalObjectAnimationData.Load(type));
                index = clock.Frame;
            }
            if (type.Name == "LiftPlatform")
            {
                using var stream = type.Assembly.GetManifestResourceStream("XSharp.Objects.X2.Assets.Objects.LiftPlatform.control.json")!;
                using var route = JsonDocument.Parse(stream);
                int step = route.RootElement.GetProperty("Routes")[subtype][0].GetInt32();
                index = route.RootElement.GetProperty("Steps")[step - 1].GetProperty("IdleFrame").GetInt32();
            }
            var frame = obj.Art.Frames[index];
            return Crop(type.Assembly, "Objects." + type.Name + ".png", frame.Left, frame.Top, frame.Width, frame.Height, frame.OriginX, frame.OriginY);
        }
        if (type.Name == "Scriver")
            return Crop(type.Assembly, "Sprites.Enemies.X2.scriver-native.png", 0, 0, 36, 24, 23, 12);
        if (type.Name == "Aclanda")
            return ReadAclanda(type);
        if (!legacy.TryGetValue(type.FullName!, out var source))
            return null;
        if (type.Name == "AxeMax")
            return EntitySpriteFrame.Compose(new[]
        {
            (Legacy(legacy[type.FullName + ":TrunkBase"], type), 0.0, 0.0),
            (Legacy(legacy[type.FullName + ":TrunkIdle"], type), 0.0, -16.0),
            (Legacy(legacy[type.FullName + ":TrunkIdle"], type), 0.0, -32.0),
            (Legacy(source, type), 32.0, -14.0)
        });
        return Legacy(source, type);
    }
    private static EntitySpriteFrame Legacy(LegacyFrame source, Type type)
    {
        var offset = Origin(source.Origin, type);
        return Crop(Assembly.Load(source.Assembly), source.Resource, source.X, source.Y, source.Width, source.Height, source.PivotX + (double) offset.X, source.PivotY + (double) offset.Y, Palette(source.Palette, type));
    }
    private static object? Static(string name, Type context)
    {
        int split = name.LastIndexOf('.');
        Type type = context;
        string field = name;
        if (split >= 0)
        {
            string owner = name[..split];
            field = name[(split + 1)..];
            type = context.Assembly.GetTypes().First(t => t.FullName == owner || t.Name == owner);
        }
        return type.GetField(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.FlattenHierarchy)?.GetValue(null);
    }
    private static Vector Origin(string expression, Type context)
    {
        Vector value = Vector.NULL_VECTOR;
        foreach (Match match in Regex.Matches(expression, @"([+-]?)\s*([\w.]+)\.(Origin|Mins|Maxs)"))
        {
            var box = (Box) (Static(match.Groups[2].Value, context) ?? throw new InvalidDataException("Missing frame origin field " + expression));
            var vector = match.Groups[3].Value switch
            {
                "Origin" => box.Origin,
                "Mins" => box.Mins,
                _ => box.Maxs
            };
            value += match.Groups[1].Value == "-" ? -vector : vector;
        }
        return value;
    }
    private static EngineColor[]? Palette(string expression, Type context)
    {
        return expression.Length == 0 ? null : Static(expression, context) as EngineColor[];
    }

    private static EntitySpriteFrame Crop(Assembly assembly, string resource, int x, int y, int width, int height, double pivotX, double pivotY, EngineColor[]? palette = null, int? transparentRgb = null)
    {
        using var stream = assembly.GetManifestResourceStream(assembly.GetName().Name + ".Assets." + resource)
            ?? assembly.GetManifestResourceStream(resource) ?? throw new InvalidDataException("Missing preview sprite " + resource);
        using var bitmap = new Bitmap(stream);
        if (x < 0 || y < 0 || x + width > bitmap.Width || y + height > bitmap.Height)
            throw new InvalidDataException("Preview crop exceeds the source image.");
        var allowed = palette?.Skip(1).Select(c => unchecked((uint) Color.FromArgb(c.A, c.R, c.G, c.B).ToArgb())).ToHashSet();
        var pixels = new uint[width * height];
        for (int iy = 0; iy < height; iy++)
            for (int ix = 0; ix < width; ix++)
            {
                uint color = unchecked((uint) bitmap.GetPixel(x + ix, y + iy).ToArgb());
                pixels[iy * width + ix] = color >> 24 == 0 || (color & 0xFFFFFF) == transparentRgb ||
                    allowed != null && !allowed.Contains(color) ? 0 : color;
            }
        return new(width, height, pivotX, pivotY, pixels);
    }
    private static EntitySpriteFrame ReadAclanda(Type type)
    {
        var frames = (Array) type.Assembly.GetType(type.Namespace + ".AclandaSpriteFrames")!.GetField("Frames", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        EntitySpriteFrame Part(int index)
        {
            var frame = ((int Left, int Top, int Width, int Height, int OriginX, int OriginY)) frames.GetValue(index)!;
            return Crop(type.Assembly, "Sprites.Enemies.X2.aclanda-native.png", frame.Left, frame.Top, frame.Width, frame.Height, frame.OriginX, frame.OriginY);
        }
        return EntitySpriteFrame.Compose(new[] { (Part(0), 0.0, 0.0), (Part(23), 0.0, 0.0) });
    }
    public void Dispose()
    {
        foreach (var image in cache.Values)
            image?.Bitmap.Dispose();
        cache.Clear();
    }
}
