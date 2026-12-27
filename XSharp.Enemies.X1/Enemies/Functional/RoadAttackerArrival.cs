using System;
using System.Collections.Generic;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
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
    internal int PoseImage { get; private set; }
    internal int PoseTicks { get; private set; }
    private bool nativeArrival, initializeWithCarrier, submissionSuspended;
    private int arrivalAction, arrivalStep;
    public override bool InitializeInCurrentUpdate => initializeWithCarrier;
    internal int PilotCell => CurrentAnimation == null ? -1 : GetAnimation(1).CurrentFrame;
    internal bool MuzzleActive => CurrentAnimation != null && GetAnimation(2).Visible;
    internal int PoseRecoil => PoseImage switch { 43 => 1, 44 => 2, _ => 0 };

    // US 1.1 $85:C0A2. The damage palette reuses these indices.
    internal static readonly Color[] Colors =
    [
        Color.Transparent,
        Color.FromBgra(0xFF583880), Color.FromBgra(0xFFC050E8), Color.FromBgra(0xFF80E8E0),
        Color.FromBgra(0xFFF0D078), Color.FromBgra(0xFFD89050), Color.FromBgra(0xFFC06830),
        Color.FromBgra(0xFF784830), Color.FromBgra(0xFF002040), Color.FromBgra(0xFF003060),
        Color.FromBgra(0xFF004078), Color.FromBgra(0xFF1048A0), Color.FromBgra(0xFFF0F0F0),
        Color.FromBgra(0xFFA0A0A0), Color.FromBgra(0xFF686868), Color.FromBgra(0xFF282828)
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

        // $52 image 41 keeps the armor's origin. The mirrored crop
        // occupies x = -51..-13, not a box centered on the debris slot.
        sheet.AddFrameSquence("DetachedArm").AddFrame(-12, 11, 293, 877, 39, 22, 1, false);
        var stun = sheet.AddFrameSquence("Stun");
        stun.AddFrame(7, 7, 432, 988, 13, 13, 1, false);
        stun.AddFrame(5, 5, 449, 990, 9, 9, 1, false);
        // $52 tiles AC, C0 and C1. The sheet stores all three mirrored.
        var shock = sheet.AddFrameSquence("Shock");
        shock.AddFrame(4, 4, 414, 1008, 8, 8, 1, false);
        shock.AddFrame(4, 4, 434, 1008, 8, 8, 1, false);
        shock.AddFrame(4, 4, 424, 1008, 8, 8, 1, false);
        var pilot = sheet.AddFrameSquence("Pilot");
        pilot.AddFrame(0, 0, 12, 85, 32, 21);
        pilot.AddFrame(0, 0, 48, 85, 32, 21);
        pilot.AddFrame(0, 0, 84, 85, 30, 21);
        pilot.AddFrame(0, 0, 122, 85, 29, 21);
        PrepareRetreat(sheet, poses[27], pilot[0]);
        sheet.AddFrameSquence("Muzzle").AddFrame(-16, 37, 413, 987, 16, 15);
        // These six shoulder pixels overlap the front edge of the cockpit.
        var trim = sheet.AddFrameSquence("PilotTrim");
        trim.AddFrame(-21, -19, 33, 104, 3, 2);
        trim.AddFrame(-21, -19, 143, 104, 3, 2);
    }

    // Assembly $52, image 27 ($8F:D0ED). The sheet faces right. The
    // assembly coordinates here face left, relative to the actor. Keep
    // the OBJ anchor when the flattened atlas requires a narrower cut.
    private static void PrepareRetreat(SpriteSheet sheet, SpriteSheet.Frame body, SpriteSheet.Frame pilot)
    {
        var layers = new List<X1SpritePieces.Region>();
        var frame = pilot;
        int pivotX = 14, pivotY = -40;
        void Cut(int x, int y, int size, int left, int top, int right, int bottom,
            int? atlasX = null, int? atlasY = null)
        {
            int dx = pivotX - right, dy = top - pivotY;
            int u = atlasX ?? frame.SourceBox.Origin.X.Floor() + dx;
            int v = atlasY ?? frame.SourceBox.Origin.Y.Floor() + dy;
            var crop = new Box(u - dx, v - dy, u, v, right - left, bottom - top);
            layers.Add(new(pivotX - x - size, y - pivotY, size, crop));
        }
        void Full(int x, int y, int size) => Cut(x, y, size, x, y, x + size, y + size);

        // $9B and $9A start three transparent rows above the pilot cell.
        Cut(-1, -43, 8, -1, -40, 7, -35);
        Cut(-9, -43, 8, -9, -40, -1, -35);
        Full(-18, -34, 8);
        Full(-10, -35, 8);
        Full(-10, -27, 8);
        Full(-2, -35, 16);
        X1SpritePieces.PrepareLayers(sheet, pilot, layers.ToArray());

        layers.Clear();
        frame = body;
        pivotX = -2;
        pivotY = -1;
        // Cockpit, shoulder and chassis. Split $4C around $B6.
        Full(-22, -23, 8);
        Full(-22, -15, 8);
        Full(-14, -23, 8);
        Cut(-28, -13, 8, -26, -13, -20, -5);
        Full(-4, -22, 8);
        Full(-12, -22, 8);
        Full(-20, -22, 8);
        Full(-4, -14, 8);
        Full(-4, -6, 8);
        Full(5, -23, 16);
        Cut(3, -22, 16, 3, -22, 5, -7);
        Cut(3, -22, 16, 3, -7, 19, -6);
        Full(-20, -14, 16);
        Full(-14, 2, 8);
        Full(-14, -4, 8);

        // $0E and $0C overlap the hip and the far leg. Leave the
        // top row of $40 intact, including its rightmost outline.
        Cut(2, 1, 16, 2, 1, 4, 2);
        Cut(2, 1, 16, 2, 2, 18, 17);
        Cut(-6, 2, 16, -6, 2, 2, 18);
        Cut(-12, 1, 16, -12, 1, 2, 2);
        Cut(-12, 1, 16, -12, 2, -6, 17);
        Full(-6, 17, 8);
        Full(2, 9, 16);
        Cut(-12, 9, 16, -12, 9, -6, 15);
        Cut(-12, 9, 16, -12, 15, 2, 25);
        Cut(-11, 4, 8, -11, 4, -6, 12);
        Full(-22, -4, 8);
        Full(-26, 4, 16);

        // Soles. The first three rows at the $05 seam belong to the far foot.
        Cut(-7, 25, 8, -7, 25, -5, 33);
        Cut(-7, 25, 8, -5, 28, 1, 33);
        Cut(-7, 25, 8, -4, 25, 1, 28);
        Full(1, 25, 8);
        Full(9, 25, 8);
        Cut(-5, 25, 8, -5, 25, -4, 28);
        Cut(-13, 25, 8, -13, 25, -7, 33);
        Full(-21, 25, 8);
        Full(-20, 17, 8);
        Full(12, -6, 8);
        Full(4, -6, 8);

        // At the last column an omitted OBJ can expose a lower one.
        // These strips are already visible in other cells of the same sheet.
        Cut(-6, 2, 16, 2, 2, 3, 15, 93, 884);
        Cut(-12, 1, 16, 2, 1, 3, 2, 93, 883);
        Cut(-12, 9, 16, 2, 15, 3, 25, 95, 897);
        Cut(-12, 1, 16, -6, 2, -5, 15, 102, 884);
        Cut(-13, 25, 8, -7, 25, -6, 33, 104, 907);
        Cut(-5, 25, 8, 1, 28, 2, 33, 29, 361);
        Cut(3, -22, 16, 5, -19, 6, -7, 270, 944);
        X1SpritePieces.PrepareLayers(sheet, body, layers.ToArray());
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        InitializeHealth(InitialArmorHealth);
        DefaultDirection = Direction.RIGHT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original", "Pilot", "Muzzle", "PilotTrim");
        InitialAnimationName = "Original";
    }

    // $88:9773 allocates in the same enemy sweep as the carrier. A lower
    // address has already run. Only a later record reaches $83:CF78 now.
    internal void ReserveArrival(RoadAttackerArrival arrival, ContentObjectSlotPool pool, bool later)
    {
        // $83:CF78 initializes HP and recoil but leaves the previous +$3C.
        flashCooldown = pool.ReadRetainedByte(Index, 0x3C);
        nativeArrival = true;
        initializeWithCarrier = later;
        Visible = false;
        arrival.Image = pool.ReadRetainedByte(Index, 0x17) & 127;
        arrival.ImageTime = pool.ReadRetainedByte(Index, 0x13);
        if (!later)
        {
            arrival.AwaitingInitialization = true;
            Velocity = new Vector(FixedSingle.FromSubpixels((short)pool.ReadRetainedWord(Index, 0x1A)),
                FixedSingle.FromSubpixels(-(short)pool.ReadRetainedWord(Index, 0x1C)));
        }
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
        // $82:827D clears both speeds. The image and its timer survive
        // this call and there is no $82:80B4 submission until $83:D064.
        if (nativeArrival)
            Visible = false;
        ApplyPose(PoseImage, PoseTicks);
    }

    internal void Sync(RoadAttackerArrival arrival)
    {
        Origin = arrival.Position;
        arrivalAction = arrival.Phase;
        arrivalStep = arrival.Step;
        if (nativeArrival && (arrivalAction != 0 || arrivalStep != 0))
        {
            // A reservation and the hidden initialization visit both return
            // before $83:D01A. The countdown starts with the first motion.
            AdvanceFlashCooldown();
            Velocity = (0, FixedSingle.FromSubpixels(-arrival.Upward));
            Visible = RoadAttacker.InDisplayWindow(Engine, Origin);
        }
        ApplyPose(arrival.Image, arrival.ImageTime);
    }

    // $8D:9533. The supplied sheet separates the pilot and the armor.
    // Offsets are expressed in screen pixels while the actor faces left.
    internal static (int Cell, int X, int Y) Pilot(int image) => image switch
    {
        >= 1 and <= 8 => (0, 14, (image & 3) switch { 1 => -44, 3 => -41, _ => -43 }),
        12 or 16 or 31 or 52 => (0, 14, -42),
        13 or 14 or 15 => (0, 14, -39 + image - 13),
        20 => (0, 12, -39), 21 => (0, 11, -38), 22 => (0, 9, -36),
        9 or 34 => (1, 12, -40), 17 => (1, 12, -42), 23 => (1, 7, -36),
        33 or 24 => (2, 7, -36), 25 => (2, 6, -36),
        32 or 10 or 40 => (2, 11, -40), 11 => (2, 10, -40),
        18 => (2, 11, -42), 19 => (2, 10, -42),
        43 => (3, 16, -40), 44 => (3, 17, -40),
        _ => (0, 14, -40)
    };

    private void ApplyPose(int image, int ticks)
    {
        PoseImage = image;
        PoseTicks = ticks;
        if (CurrentAnimation == null)
            return;
        int mirror = Direction == Direction.LEFT ? 1 : -1;
        CurrentAnimation.CurrentFrame = image switch
        {
            >= 1 and <= 8 => image + 5,
            12 => 1,
            >= 13 and <= 16 => image - 11,
            >= 20 and <= 22 => image - 6,
            >= 9 and <= 11 => image + 8,
            >= 17 and <= 19 => image,
            >= 23 and <= 25 => image - 3,
            33 => 23, 32 => 24, 40 => 25, 34 => 26, 27 => 27, 31 => 28, 52 => 29,
            _ => 0
        };
        int pivot = image switch
        {
            9 => 4, 33 => -4, 32 or 40 => 0, 34 => 1, 27 or 31 or 52 => -2,
            _ => 2 + PoseRecoil
        };
        CurrentAnimation.Offset = (mirror * pivot, -1);
        var (cell, x, y) = Pilot(image);
        var pilot = GetAnimation(1);
        pilot.Visible = true;
        pilot.CurrentFrame = cell;
        pilot.Offset = (mirror * x, y);
        GetAnimation(2).Visible = image == 42;
        var trim = GetAnimation(3);
        trim.Visible = cell is 0 or 3;
        trim.CurrentFrame = cell == 3 ? 1 : 0;
        trim.Offset = pilot.Offset;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        GetAnimation(1).Render(target);
        base.RenderAnimation(target, animation);
        if (GetAnimation(3).Visible)
            GetAnimation(3).Render(target);
        if (MuzzleActive)
            GetAnimation(2).Render(target);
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
    internal bool Landed, Aborted, AwaitingInitialization;
    internal bool Ready => Phase == 4;
    private int timer, pose, remaining;
    private byte airborne = 255;

    // $86:CF40 and $86:CFF3. The last two clamp poses are shorter.
    private static ReadOnlySpan<sbyte> ReleaseOffsets => [4, 4, 5, 3, -1, 1, -1];
    private static ReadOnlySpan<byte> LandingImages => [16, 0, 13, 14, 15, 14, 13];

    internal void Advance(Func<X1TerrainSample, byte> sample, int? clampRemaining = null)
    {
        if (Ready || Aborted)
            return;
        if (AwaitingInitialization)
        {
            AwaitingInitialization = false;
            return;
        }
        switch (Phase)
        {
            case 0: // $83:D064
                if (Step == 0)
                {
                    Step = 1;
                    Image = 0;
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
                if (clampRemaining is int ticks ? ticks != 1 : --timer != 0)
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
