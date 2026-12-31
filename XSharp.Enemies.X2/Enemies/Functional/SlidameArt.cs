using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

internal static class SlidameArt
{
    internal const string Palette = "X2.Slidame";
    private const string Intro = "X2.SlidameIntro";
    private const string Fortress = "X2.SlidameFortress";

    // $06:E286 and $06:E31F select a group and a single-pose script.
    private static readonly byte[] Poses = [0, 1, 2, 0, 1, 2, 3, 0, 1, 4, 5, 6, 7, 8, 0, 0, 9, 10, 11, 12, 13, 14, 15];
    internal static string Sheet(int type) => type < 3 ? Intro : Fortress;
    internal static int Pose(int type) => Poses[type];

    internal static void Precache()
    {
        var engine = BaseEngine.Engine;
        const string palette = "Objects/X2/SlidamePalette.bin";
        const string intro = "Objects/X2/SlidameIntro.bin";
        const string fortress = "Objects/X2/SlidameFortress.bin";
        // The actor can be loaded without XSharp.Assets.X2. Its leading
        // edges and palette must still be available to the moving fields.
        var fallback = typeof(Slidame).Assembly;
        engine.PrecacheObjectPalette(Palette, palette, fallback);
        engine.PrecacheObjectBank(intro, [Intro], 30, 3, 0, 0, 144, 1, 96, fallback);
        engine.PrecacheObjectBank(fortress, [Fortress], 22, 16, 0, 0, 128, 1, 96, fallback);
    }

    // The existing sheet's diagnostic shades are palette indices. Replace
    // only the lookup row, after the ordinary precache has indexed the PNG.
    internal static void UsePalette(Sprite sprite)
    {
        if (BaseEngine.Engine.GetPaletteByName(Palette) != null)
            sprite.PaletteName = Palette;
    }
}

/// <summary>Small objects $03 and $05 share the head's origin and own
/// separate animation clocks and slots in the same pool as trail $07.</summary>
internal sealed class SlidameAttachment : OriginalAnimatedEnemy
{
    public override EnemyDefinition Definition => Slidame.Data;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public EntityReference<Slidame> Body { get; set; }
    public bool Rotor { get; set; }
    private bool deployed;

    [Precache]
    internal static void Precache()
    {
    }

    internal static bool SpawnPair(Slidame body)
    {
        // $01:AE7B..AEE7 fails the entire admission if either slot is missing.
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 0x20, 40);
        if (slots.Pool.FreeCount < 2 || Engine.Entities.Count > Consts.MAX_ENTITIES - 2)
            return false;
        for (int i = 0; i < 2; i++)
        {
            var attachment = Engine.Entities.Create<SlidameAttachment>().Target;
            if (!slots.TryReserveUntilDeath(attachment, out var slot))
                throw new InvalidOperationException("The checked Slidame attachment slot became unavailable.");
            attachment.Body = Engine.Entities.GetReferenceTo(body);
            attachment.Rotor = i == 0;
            attachment.Origin = slot.ApplyFractions(body.PixelOrigin);
            attachment.Spawn();
        }
        return true;
    }

    protected override void InitializeOriginalControl()
    {
        SlidameArt.UsePalette(this);
        ContactDamage = 0;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = KillOnOffscreen = false;
        Direction = Body.Target.Direction;
        Visible = Rotor || Body.Target.DrawArmMount;
        deployed = false;
        SetOriginalAnimation(Rotor ? 0 : 3);
        AdvanceOriginalAnimation();
    }

    protected override void ThinkOriginalControl()
    {
        if (Body?.Target is not { Alive: true, MarkedToRemove: false, Visible: true } body)
        {
            Kill();
            return;
        }
        Origin += body.PixelOrigin - PixelOrigin;
        Direction = body.Direction;
        // $01:E83D submits the mount only in the moving phases. Its
        // first phase-six visit constructs the arms instead of ticking.
        Visible = Rotor || body.DrawArmMount;
        if (!Rotor && !deployed && body.EncounterActive)
            deployed = true;
        else
            AdvanceOriginalAnimation();
    }
}
