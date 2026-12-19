using System;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Enemies;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// The carrier advances the arrival once per update. Rendering must also
// handle a pose selected before the factory activates the sprite.
internal sealed partial class RoadAttackerPassenger : Enemy
{
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)4;

    internal const string Sheet = "X1IntroPassenger";
    private const int InitialArmorHealth = 127; // $83:CF8B
    private int frame;

    internal static readonly Color[] Colors =
    [
        Color.Transparent,
        Color.FromBgra(0xFF784830), Color.FromBgra(0xFF282828), Color.FromBgra(0xFFC06830),
        Color.FromBgra(0xFFF0F0F0), Color.FromBgra(0xFF1048A0), Color.FromBgra(0xFF583880),
        Color.FromBgra(0xFFA0A0A0), Color.FromBgra(0xFF80E8E0), Color.FromBgra(0xFF002040),
        Color.FromBgra(0xFF004078), Color.FromBgra(0xFFD89050), Color.FromBgra(0xFFC050E8),
        Color.FromBgra(0xFFF0D078), Color.FromBgra(0xFF003060), Color.FromBgra(0xFF686868)
    ];

    [Precache]
    internal static void Precache()
    {
        var shared = ArmorSoldier.Data.Art.OriginalAnimation;
        _ = shared.Read(shared.Table, false);
        _ = XSharp.Objects.X1.NativeRideArmorData.PunchDamage;
        Engine.PrecacheEntityAssets<IntroStunShot>();
        Engine.PrecacheEntityAssets<XSharp.Objects.X1.RideArmorDust>();
        var palette = Engine.PrecachePalette(Sheet, Colors);
        var sheet = Engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(
            typeof(RoadAttackerPassenger).Assembly, "Sprites.Enemies.Bosses.X1.Vile.png");
        AddFrames(sheet);
        sheet.ReleaseCurrentTexture();
    }

    internal static void AddFrames(SpriteSheet sheet)
    {
        // Original (left) half of the sheet. Keep the soles 34 px below the
        // actor origin throughout compression and recovery.
        var poses = sheet.AddFrameSquence("Original");
        poses.AddFrame(27, 22, 8, 172, 55, 56, 1, false);    // 0
        poses.AddFrame(27, 24, 8, 376, 55, 67, 1, false);    // 12
        poses.AddFrame(27, 21, 128, 241, 55, 55, 1, false);  // 13
        poses.AddFrame(27, 20, 188, 242, 55, 54, 1, false);  // 14
        poses.AddFrame(27, 19, 248, 243, 55, 53, 1, false);  // 15
        poses.AddFrame(27, 24, 8, 238, 55, 58, 1, false);    // 16

        // $AF:C637 walk, C6A4 dash, C657 punch and C6BD dash punch.
        for (int i = 0; i < 8; i++)
        {
            int inset = (i & 3) switch { 0 => 0, 2 => 3, _ => 1 };
            poses.AddFrame(27, 26 - inset, 8 + i * 60, 306 + inset, 55, 60 - inset, 1, false);
        }
        poses.AddFrame(25, 21, 10, 453, 55, 55, 1, false);
        poses.AddFrame(23, 20, 70, 454, 55, 54, 1, false);
        poses.AddFrame(22, 18, 130, 456, 55, 52, 1, false);
        poses.AddFrame(20, 21, 15, 519, 47, 55, 1, false);
        poses.AddFrame(27, 22, 67, 518, 75, 56, 1, false);
        poses.AddFrame(27, 22, 147, 518, 81, 56, 1, false);
        poses.AddFrame(18, 17, 17, 585, 44, 51, 1, false);
        poses.AddFrame(25, 18, 66, 584, 75, 52, 1, false);
        poses.AddFrame(25, 18, 146, 584, 82, 52, 1, false);

        poses.AddFrame(27, 18, 71, 650, 78, 52, 1, false);  // 33
        poses.AddFrame(27, 22, 154, 646, 78, 56, 1, false); // 32

        poses.AddFrame(27, 22, 15, 859, 52, 56, 1, false);
        poses.AddFrame(23, 21, 72, 860, 47, 55, 1, false);
        poses.AddFrame(23, 22, 124, 859, 47, 56, 1, false);
        poses.AddFrame(23, 24, 178, 848, 47, 67, 1, false);
        poses.AddFrame(27, 24, 230, 848, 51, 67, 1, false);

        sheet.AddFrameSquence("DetachedArm").AddFrame(19, 11, 293, 877, 39, 22, 1, false);
        var stun = sheet.AddFrameSquence("Stun");
        stun.AddFrame(8, 8, 413, 987, 16, 15, 2, true);
        stun.AddFrame(6, 6, 432, 988, 13, 13, 2, false);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        InitializeHealth(InitialArmorHealth);
        DefaultDirection = Direction.RIGHT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(InitialArmorHealth);
        Direction = Direction.LEFT;
        ContactDamage = 0;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Animating = false;
        CurrentAnimation.CurrentFrame = frame;
    }

    internal void Sync(RoadAttackerArrival arrival)
    {
        Origin = arrival.Position;
        frame = arrival.Image == 0 ? 0 : arrival.Image - 11;
        if (Alive)
            CurrentAnimation.CurrentFrame = frame;
    }
}

// Intro encounter, actor $32. Stop at the first combat decision. The
// carrier has its own clock and can finish ascending before touchdown.
[XSharp.Serialization.Serializable]
internal sealed class RoadAttackerArrival(Vector origin)
{
    internal Vector Position = origin;
    internal int Phase, Step, Image, ImageTime;
    internal short Upward;
    internal bool Landed, Aborted;
    internal bool Ready => Phase == 4;
    private int timer, pose, remaining;
    private byte airborne = 255;

    // $86:CF40 and $86:CFF3. The last two clamp poses are shorter.
    private static ReadOnlySpan<sbyte> ReleaseOffsets => [4, 4, 5, 3, -1, 1, -1];
    private static ReadOnlySpan<byte> LandingImages => [16, 0, 13, 14, 15, 14, 13];

    internal void Advance(Func<X1TerrainSample, byte> sample)
    {
        if (Ready || Aborted)
            return;
        switch (Phase)
        {
            case 0: // $83:D064
                if (Step == 0)
                {
                    Step = 1;
                    ImageTime = 8;
                    Upward = -128;
                    timer = 84;
                }
                Position += (0, FixedSingle.HALF);
                if (--timer == 0)
                {
                    Phase = 2;
                    Step = 0;
                }
                break;
            case 2: // $83:D090 reads the clamp's previous image timer.
                if (Step == 0)
                {
                    Step = 1;
                    timer = 4;
                }
                if (--timer != 0)
                    break;
                Position += (0, ReleaseOffsets[pose++]);
                timer = pose < 5 ? 4 : 2;
                if (pose == ReleaseOffsets.Length)
                {
                    Phase = 0x24;
                    Step = 0;
                }
                break;
            case 0x24:
                AdvanceLanding(sample);
                break;
        }
    }

    private void AdvanceLanding(Func<X1TerrainSample, byte> sample)
    {
        switch (Step)
        {
            case 0: // $83:D64A falls through to the jump on entry.
                Step = 2;
                Upward = 0x500;
                Image = 12;
                goto case 2;
            case 2:
                if (Landed)
                {
                    Step = 4;
                    Image = LandingImages[0];
                    ImageTime = 2;
                    pose = 0;
                    break;
                }
                Upward -= 64;
                var moved = Position - new Vector(0, FixedSingle.FromSubpixels(Upward));
                var result = X1EnemyTerrain.Resolve(moved, (ushort)Position.X.Floor(), (ushort)Position.Y.Floor(),
                    Upward, 64, airborne, false, new(0, 1, 15, 32, 10), sample);
                Position = result.Origin;
                airborne = result.Airborne;
                Landed = (result.Contact & 4) != 0;
                // $83:D68E clamps after integration, not before.
                if (Upward < -1408)
                    Upward = -1408;
                // A modified Intro without the road must not retain the input lock.
                Aborted = !Landed && Position.Y >= 768;
                break;
            case 4:
                // $83:D6A0 consumes the animation end flag on the next tick.
                if (pose == LandingImages.Length)
                {
                    Step = 6;
                    remaining = 176;
                    ImageTime--;
                    break;
                }
                if (--ImageTime == 0)
                {
                    if (++pose < LandingImages.Length)
                        Image = LandingImages[pose];
                    ImageTime = 2;
                }
                break;
            case 6:
                if (--remaining == 0)
                {
                    Step = 8;
                    remaining = 60;
                }
                break;
            case 8: // $83:D6C6 restores control once the transition finishes.
                if (--remaining == 0)
                {
                    Phase = 4;
                    Step = 0;
                }
                break;
        }
    }
}
