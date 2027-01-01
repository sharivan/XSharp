using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.Common;

public enum EnemyMotion
{
    Stationary, Patrol, Charge, Hop, Fly, Wave, Dive, Swim, Crawl, Extend, Drop, Orbit, Leech, Lift, Slide
}
public enum EnemyAttack
{
    None, Aimed, Horizontal, Spread, Lob, Drop, Beam, Returning, Spawn
}
public enum EnemyDefense
{
    Normal, Armored, ClosedUntilNear, ShieldWhenIdle, FrontalShield
}

/// <summary>Gameplay parameters deliberately separate from extracted presentation data.
/// Timings marked approximate in the roster are functional defaults, not a native replay contract.</summary>
public sealed record EnemyProfile(
    EnemyMotion Motion, EnemyAttack Attack = EnemyAttack.None,
    EnemyDefense Defense = EnemyDefense.Normal, int Health = 3, int Damage = 2,
    double Speed = 1, double Gravity = 0.25, int Range = 160,
    int Period = 90, int Active = 32, double JumpSpeed = 4,
    double ShotSpeed = 3, int Burst = 1, bool Grab = false, Type ChildType = null, Type DeathChildType = null, bool Solid = false);

/// <summary>One original assembly frame. Body and projectile frame lists are curated separately:
/// an assembly table is not an animation and can contain debris and detached body parts.</summary>
public sealed record EnemyFrame(int Left, int Top, int Width, int Height, int OriginX, int OriginY);

public sealed class EnemyArt
{
    public string Game
    {
        get; set;
    }
    public int EventId
    {
        get; set;
    }
    public string RomSha1
    {
        get; set;
    }
    public string SourcePacket
    {
        get; set;
    }
    public string Fidelity
    {
        get; set;
    }
    public string[] Diagnostics { get; set; } = [];
    public int[][] Palette { get; set; } = [];
    public EnemyFrame[] Frames { get; set; } = [];
    public Dictionary<int, int[]> X1Pieces { get; set; }
    public int[] Idle { get; set; } = [0];
    public int[] Move { get; set; } = [0];
    public int[] Attack { get; set; } = [0];
    public int[] Shot { get; set; } = [];
    public int[] Hitbox { get; set; } = [-10, -12, 10, 12];
    public OriginalAnimationMetadata OriginalAnimation
    {
        get; set;
    }
}

public sealed class OriginalAnimationMetadata
{
    public string RomSha1
    {
        get; set;
    }
    public int Table
    {
        get; set;
    }
    public OriginalAnimationSegment[] Segments { get; set; } = [];
    private Dictionary<int, byte> bytes;
    public int Read(int address, bool byteWidth)
    {
        bytes ??= Segments.SelectMany(s => s.Bytes.Select((b, i) => new KeyValuePair<int, byte>(s.Address + i, b)))
            .ToDictionary(p => p.Key, p => p.Value);
        int ReadByte(int at) => bytes.TryGetValue(at, out byte value) ? value :
            throw new InvalidDataException($"Unmapped original animation byte ${at:X6}.");
        return ReadByte(address) | (byteWidth ? 0 : ReadByte(address + 1) << 8);
    }
}
public sealed class OriginalAnimationSegment
{
    public int Address
    {
        get; set;
    }
    public byte[] Bytes { get; set; } = [];
}

public sealed class EnemyDefinition
{
    public Type ActorType
    {
        get;
    }
    public EnemyProfile Profile
    {
        get;
    }
    public EnemyArt Art
    {
        get;
    }
    public bool HasNativeAnimation
    {
        get;
    }
    /// <summary>False for logical map receivers whose visible body is authored terrain.</summary>
    public bool HasSpriteBody { get; init; } = true;
    /// <summary>Optional import-boundary translation from native placement data
    /// to named entity properties. The source byte need not become runtime state.</summary>
    public Func<ushort, Vector, object> PlacementParameters { get; init; }
    /// <summary>Optional preparation of the in-memory sheet before its frames are indexed.</summary>
    public Action<ITexture>? PrepareTexture { get; init; }
    /// <summary>Runtime colors for replaced pixels. Art.Palette describes the source PNG.</summary>
    public Func<Color[]>? PreparePalette { get; init; }
    public string Key => ActorType.FullName;
    public Box Hitbox => new(0, 0, Art.Hitbox[0], Art.Hitbox[1],
        Art.Hitbox[2] - Art.Hitbox[0], Art.Hitbox[3] - Art.Hitbox[1]);

    public EnemyDefinition(Type actorType, EnemyProfile profile, bool nativeAnimation = false)
    {
        if (profile.Health < 1 || profile.Damage < 0 || profile.Period < 1 || profile.Active < 1 ||
            profile.Range < 1 || profile.Burst < 1 || profile.Speed < 0 || profile.ShotSpeed <= 0 || profile.Gravity <= 0)
            throw new ArgumentOutOfRangeException(nameof(profile));
        ActorType = actorType;
        Profile = profile;
        HasNativeAnimation = nativeAnimation;
        using var stream = actorType.Assembly.GetManifestResourceStream($"{actorType.Assembly.GetName().Name}.Assets.Enemies.{actorType.Name}.json")
            ?? throw new InvalidDataException($"Missing enemy art: {actorType.FullName}");
        Art = JsonSerializer.Deserialize<EnemyArt>(stream) ?? throw new InvalidDataException("Missing art document.");
        // Animation/control metadata has its own sidecar so a graphics-only re-export does not erase it.
        using var animation = actorType.Assembly.GetManifestResourceStream($"{actorType.Assembly.GetName().Name}.Assets.Enemies.{actorType.Name}.animations.json");
        if (animation is not null)
            Art.OriginalAnimation = JsonSerializer.Deserialize<OriginalAnimationMetadata>(animation)
                ?? throw new InvalidDataException("Missing original animation metadata.");
        if (Art.OriginalAnimation?.RomSha1 is { } sourceSha && !string.Equals(sourceSha, Art.RomSha1, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Animation and graphics ROM revisions differ.");
        if (Art.Palette.Length != 16 || Art.Frames.Length == 0 || Art.Hitbox.Length != 4 ||
            Art.Hitbox[0] >= Art.Hitbox[2] || Art.Hitbox[1] >= Art.Hitbox[3])
            throw new InvalidDataException($"Invalid art geometry: {Key}");
        foreach (int[] sequence in new[] { Art.Idle, Art.Move, Art.Attack, Art.Shot })
            if (sequence.Any(index => index < 0 || index >= Art.Frames.Length))
                throw new InvalidDataException($"Invalid assembly frame: {Key}");
    }

    public static void Precache(EnemyDefinition definition)
    {
        var engine = BaseEngine.Engine;
        // Original-game identity belongs to the definition, not the host assembly's name.
        // This also prepares deferred actors imported into a stage from another game.
        engine.PrecacheNativeSoundContext(Enum.Parse<XSharp.Engine.Content.OriginalGame>(definition.Art.Game, true));
        var colors = definition.PreparePalette?.Invoke() ?? definition.Art.Palette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
        colors[0] = Color.Transparent;
        var palette = engine.PrecachePalette(definition.Key, colors);
        var sheet = engine.CreateSpriteSheet(definition.Key, true, true);
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(definition.ActorType.Assembly,
            $"Enemies.{definition.ActorType.Name}.png");
        try
        {
            definition.PrepareTexture?.Invoke(sheet.CurrentTexture);
            AddSequences(sheet, definition);
        }
        finally { sheet.ReleaseCurrentTexture(); }
        // Prepare the owner's art first: child precache methods can reuse its sheet.
        // These factories select their types from data rather than a generic Create<T> call.
        if (definition.Profile.ChildType != null)
            engine.PrecacheEntityAssets(definition.Profile.ChildType);
        if (definition.Profile.DeathChildType != null)
            engine.PrecacheEntityAssets(definition.Profile.DeathChildType);
    }

    public static void AddSequences(SpriteSheet sheet, EnemyDefinition definition)
    {
        Add("Idle", definition.Art.Idle);
        Add("Move", definition.Art.Move);
        Add("Attack", definition.Art.Attack);
        // An absent projectile must never silently become the owner's idle pose.
        if (definition.Art.Shot.Length > 0)
            Add("Shot", definition.Art.Shot);
        // Native scripts already supply frame durations and address assembly frames directly.
        // Repeating entries here changes their indices and selects unrelated body/effect art.
        if (definition.HasNativeAnimation)
        {
            Add("Original", Enumerable.Range(0, definition.Art.Frames.Length).ToArray(), 1);
            if (definition.Art.X1Pieces != null)
            {
                var sequence = sheet.GetFrameSequence("Original");
                foreach (var (index, geometry) in definition.Art.X1Pieces)
                    X1SpritePieces.Prepare(sheet, sequence[index], geometry);
            }
        }
        void Add(string name, int[] indexes, int duration = 6)
        {
            var sequence = sheet.AddFrameSquence(name);
            sequence.Hitbox = definition.Hitbox;
            foreach (int index in indexes)
            {
                var frame = definition.Art.Frames[index];
                // The origin is the native assembly pivot, independent of the contact box.
                sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height, duration,
                    index == indexes[0] && sequence.Count == 0);
            }
        }
    }
}
