using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.Common;

/// <summary>Extracted presentation and provenance for optional non-hostile content.
/// This contract has no dependency on any enemy or boss assembly.</summary>
public sealed class OriginalObjectArt
{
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
    public int[][] Palette { get; set; } = [];
    public OriginalObjectFrame[] Frames { get; set; } = [];
    public int[] Hitbox { get; set; } = [];
}
public sealed record OriginalObjectFrame(int Left, int Top, int Width, int Height, int OriginX, int OriginY);

public sealed class OriginalObjectDefinition
{
    public Type ActorType
    {
        get;
    }
    public string Key => ActorType.FullName;
    public OriginalObjectArt Art
    {
        get;
    }
    public Box Hitbox => new(Art.Hitbox[0], Art.Hitbox[1], Art.Hitbox[2] - Art.Hitbox[0], Art.Hitbox[3] - Art.Hitbox[1]);
    public OriginalObjectDefinition(Type actorType)
    {
        ActorType = actorType;
        using var stream = actorType.Assembly.GetManifestResourceStream($"{actorType.Assembly.GetName().Name}.Assets.Objects.{actorType.Name}.json")
            ?? throw new InvalidDataException($"Missing object art: {actorType.FullName}");
        Art = JsonSerializer.Deserialize<OriginalObjectArt>(stream) ?? throw new InvalidDataException("Missing object metadata.");
        if (Art.Palette.Length != 16 || Art.Palette.Any(c => c.Length != 4) || Art.Frames.Length == 0 ||
            Art.Hitbox.Length != 4 || Art.Hitbox[0] >= Art.Hitbox[2] || Art.Hitbox[1] >= Art.Hitbox[3])
            throw new InvalidDataException($"Invalid original object geometry: {Key}");
    }
    public static void Precache(OriginalObjectDefinition definition)
    {
        var engine = BaseEngine.Engine;
        var colors = definition.Art.Palette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
        colors[0] = Color.Transparent;
        var palette = engine.PrecachePalette(definition.Key, colors);
        var sheet = engine.CreateSpriteSheet(definition.Key, true, true);
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(definition.ActorType.Assembly,
            $"Objects.{definition.ActorType.Name}.png");
        var sequence = sheet.AddFrameSquence("Original");
        sequence.Hitbox = definition.Hitbox;
        foreach (var frame in definition.Art.Frames)
            sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height, 1, sequence.Count == 0);
        sheet.ReleaseCurrentTexture();
    }
}

/// <summary>Neutral sprite/physics bridge for original stage objects. Movement and interaction
/// remain in game-specific controllers; loading an enemy module is never required.</summary>
public abstract class OriginalObjectSprite : Sprite
{
    public abstract OriginalObjectDefinition Definition
    {
        get;
    }
    public ushort Subtype
    {
        get; set;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        KillOnOffscreen = true;
        SpriteSheetName = PaletteName = Definition.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Animating = false;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return Definition.Hitbox;
    }

    protected override Box GetCollisionBox()
    {
        return Definition.Hitbox;
    }
}
