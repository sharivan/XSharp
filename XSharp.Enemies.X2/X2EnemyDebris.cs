using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public readonly record struct X2DebrisOriginalState(byte Counter, byte AnimationRemaining,
    byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>A native fragment initialized by the late small-object dispatcher.</summary>
public sealed class X2EnemyDebris : Sprite, IX2ObjectLayout
{
    // Native OBJ group $22. Keep the original order including transparent margins.
    private static readonly X2ObjectPiece[] Pieces09 =
    [
        new(-5, -4, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces0A =
    [
        new(2, -1, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces0B =
    [
        new(7, -6, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces0C =
    [
        new(-31, -14, 16)
    ];

    System.ReadOnlySpan<X2ObjectPiece> IX2ObjectLayout.ObjectPieces =>
        FragmentSubtype is < 0xA0 or > 0xA4 ? default : CurrentAnimation.CurrentFrame switch
    {
        9 => Pieces09,
        10 => Pieces0A,
        11 => Pieces0B,
        12 => Pieces0C,
        _ => default
    };

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    private X2DebrisMotion motion = new();
    private SnesObjectSlot nativeSlot;
    public ushort NativeSlotAddress => nativeSlot.Address;

    // The loose pieces of the hanging Reploid move into the list before X.
    private bool ReploidPiece => NativeSlotAddress != 0 && FragmentSubtype is >= 0x94 and <= 0x99;
    // Crystal shards and Road Rider fragments enter queue zero.
    // Earlier small slots win opaque overlaps, including a reused $1878.
    private bool FrontPiece => NativeSlotAddress != 0 && FragmentSubtype is >= 0x85 and <= 0x88 or >= 0xA0 and <= 0xA4;
    protected override byte? OriginalObjectQueue => FrontPiece ? (byte)0 :
        ReploidPiece ? (byte)2 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => ReploidPiece || FrontPiece
        ? NativeSlotAddress : base.ObjectSubmissionIndex;
    public X2DebrisOriginalState OriginalState => new(motion.Counter, motion.Animation.Remaining,
        motion.Animation.Flags, motion.Animation.Frame, motion.Animation.ScriptAddress);
    internal void AssignNativeSlot(SnesObjectSlot slot)
    {
        nativeSlot = slot;
    }

    [XSharp.Serialization.NamedSnapshotOnly] private bool fromQuartz;
    internal void ConfigureQuartz(byte subtype)
    {
        // $37/$8B..8D overlap other actors' selectors in the first directory.
        fromQuartz = true;
        fragmentSubtype = subtype;
        SpriteSheetName = PaletteName = subtype < 0x8C ? MagnaQuartz.SheetName : MagnaQuartz.Chips;
    }

    private byte fragmentSubtype;
    [XSharp.Serialization.NamedSnapshotOnly] private byte solarBank;
    public override byte? OriginalObjectPalette => fragmentSubtype switch
    {
        >= 0x60 and <= 0x63 or >= 0xF7 and <= 0xF9 => 6,
        >= 0x85 and <= 0x88 => 4,
        >= 0xA0 and <= 0xA4 => 7,
        >= 0xAE and <= 0xB3 => solarBank,
        _ => base.OriginalObjectPalette
    };
    public byte FragmentSubtype
    {
        get => fragmentSubtype;
        set
        {
            fragmentSubtype = value;
            (SpriteSheetName, PaletteName) = value switch
            {
                6 or 7 => (Slidame.Data.Key, Slidame.Data.Key),
                >= 39 and <= 42 => (GarakutaRobot.Data.Key, GarakutaRobot.Data.Key),
                >= 0x38 and <= 0x40 => (RideroidG.Data.Key, RideroidG.Data.Key),
                >= 0x60 and <= 0x63 => (X2LavaVent.Sheet, null),
                >= 0x64 and <= 0x66 => (SeaCanthller.Data.Key, SeaCanthller.Data.Key),
                >= 0x85 and <= 0x88 => (CrystalBlock.SheetName, CrystalBlock.SheetName),
                >= 0x94 and <= 0x99 => (HangedReploid.Data.Key, HangedReploid.Data.Key),
                >= 0xA0 and <= 0xA4 => (RoadRider.Data.Key, RoadRider.Data.Key),
                >= 0xC4 and <= 0xCC => (Beetron.Data.Key, Beetron.Data.Key),
                >= 0xF7 and <= 0xF9 => (RoadRiderPilot.Sheet, null),
                >= 0xAE and <= 0xB3 => (SoleSolar.Data.Key, SoleSolar.Data.Key),
                0xB6 or 0xB7 => (X2WeatherOrb.SheetName, X2WeatherOrb.SheetName),
                >= 0xEF and <= 0xF1 => (IceBlock.SheetName, IceBlock.SheetName),
                >= 22 => ("Aclanda", "aclandaPalette"),
                _ => ("Scriver", "scriverPalette")
            };
        }
    }
    public override int ControllerPriority => 200 + (nativeSlot.Address == 0 ? 0 : (nativeSlot.Address - 0x1818) / 32);
    internal void InitializeNative(byte subtype)
    {
        motion.Initialize(nativeSlot.ApplyFractions(Origin), subtype, Engine.RNG.NextValue);
    }

    internal void ReplacePositionWords(Vector position)
    {
        motion.ReplacePositionWords(position);
        Origin = motion.Origin;
    }

    internal void ConfigureIntro(Vector origin, byte subtype)
    {
        fragmentSubtype = subtype;
        SpriteSheetName = PaletteName = subtype < 0x20 ? X2IntroBike.PartnerSheet : X2IntroBike.BikeSheet;
        motion.InitializeIntro(nativeSlot.ApplyFractions(origin.RoundToFloor()), subtype, Engine.RNG.NextValue);
    }

    internal void InitializeRabbit(short horizontal, short upward)
    {
        motion.InitializeRabbit(nativeSlot.ApplyFractions(Origin), FragmentSubtype, horizontal, upward);
    }

    internal void InitializeSeaCanthller(Vector origin, Vector velocity)
    {
        motion.InitializeSeaCanthller(nativeSlot.ApplyFractions(origin), FragmentSubtype, velocity);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        // The producing actor has already precached its content sheet.
        SpriteSheetName = "Scriver";
        PaletteName = "scriverPalette";
    }

    protected override void OnCreateResources()
    {
        // The factory assigns the subtype and hence the source sheet
        // after OnCreate. A missing optional sheet must not drop a slot.
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence("Original") != null)
            SetAnimationNames("Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
        DefaultDirection = Direction.LEFT;
        if (FragmentSubtype is 6 or 7 or >= 0xA0 and <= 0xA4 or >= 0xC4 and <= 0xCC or >= 0xF7 and <= 0xF9)
            InitializeNative(FragmentSubtype);
        if (FragmentSubtype is >= 0x60 and <= 0x63)
            motion.InitializeLava(nativeSlot.ApplyFractions(Origin), FragmentSubtype, Engine.RNG.NextValue);
        if (FragmentSubtype is >= 0xAE and <= 0xB3)
        {
            solarBank = SoleSolar.AttachmentPalette;
            InitializeNative(FragmentSubtype);
        }
        if (FragmentSubtype is 0xB6 or 0xB7)
            motion.InitializeWeather(nativeSlot.ApplyFractions(Origin), FragmentSubtype, Engine.RNG.NextValue);
        if (FragmentSubtype is >= 0xEF and <= 0xF1)
            motion.InitializeIce(nativeSlot.ApplyFractions(Origin), FragmentSubtype, Engine.RNG.NextValue);
        // $05:917F seeds +$11 with $30. $01:F068 keeps the native
        // unflipped $8B assembly regardless of horizontal launch speed.
        if (FragmentSubtype is >= 0x85 and <= 0x88)
            Direction = Direction.LEFT;
        if (fromQuartz || FragmentSubtype is >= 0x85 and <= 0x88)
            motion.InitializeCrystal(nativeSlot.ApplyFractions(Origin), FragmentSubtype, Engine.RNG.NextValue);
        SyncMotion();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SyncMotion();
        Visible = false;
    }
    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (FragmentSubtype is >= 0x85 and <= 0x88 or >= 0xA0 and <= 0xA4 or >= 0xF7 and <= 0xF9 &&
            nativeSlot.Address != 0)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
            if (motion.ReflectFromFloor(pool.ReadRetainedWord(Index, 0x0C)))
                pool.WriteRetainedWord(Index, 0x0C, 0);
        }
        int gravity = FragmentSubtype is >= 0x64 and <= 0x66 ? 8 : 48;
        // Both $D813 and $D859 read the published scroll including
        // the Rabbit landing pulse, not the unshaken camera origin.
        var camera = Engine.Camera.EventScroll;
        if (!motion.Step(camera.X.Floor(), camera.Y.Floor(), gravity))
        {
            Kill();
            return;
        }
        SyncMotion();
        Visible = CurrentAnimation != null &&
            motion.RequestsDraw(nativeSlot.Address, camera.X.Floor(), camera.Y.Floor());
    }

    private void SyncMotion()
    {
        Origin = motion.Origin;
        Velocity = new Vector(FixedSingle.FromSubpixels(motion.VelocityX), FixedSingle.FromSubpixels(-motion.VelocityY));
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics()
    {
    } // Motion belongs to the native controller, once per update.
}
