using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>The stage's fixed $0CC8 record has no enemy or effect pool cost.
/// Only its text window uses an effect slot.</summary>
public sealed class MaohPartner : Sprite
{
    private sealed record Art(byte[] Scripts, byte[] Text);
    private static readonly ConditionalWeakTable<BaseEngine, Art> Prepared = new();
    private EntityReference<X3CapsuleDialogueHUD> message;
    private static Art Assets => Prepared.TryGetValue(Engine, out var current) ? current : null;
    public MaohDepartureControl Control { get; private set; } = new();
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;
    protected override byte? OriginalObjectQueue => 0;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        Prepared.Remove(Engine);
        const string dialogue = "Objects/X3/MaohExit.bin";
        const string body = "Objects/X3/ZeroBody.bin";
        if (!Engine.AssetExistsForPrecache(body) || !Engine.AssetExistsForPrecache(dialogue)) return;
        var scripts = Engine.PrecacheObjectBank(body, [Player.X3ZeroBodySheet], 0, 112 + 14,
            0x3FD0E8 - MaohDepartureControl.Scripts, 64, 96, 1, 128, null, mirrorHorizontally: true);
        using var stream = Engine.OpenAssetForPrecache(dialogue);
        var text = new byte[190];
        stream.ReadExactly(text);
        Prepared.Add(Engine, new(scripts, text));
        Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    private static int Read(int address, bool one)
    {
        var data = Assets.Scripts.AsSpan(address - MaohDepartureControl.Scripts);
        return one ? data[0] : BinaryPrimitives.ReadUInt16LittleEndian(data);
    }

    internal static EntityReference<MaohPartner> Create()
    {
        if (Assets == null || !Engine.Entities.TryCreate<MaohPartner>(out var actor)) return null;
        actor.Target.Spawn();
        return actor;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        SpriteSheetName = PaletteName = Player.X3ZeroBodySheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Animating = Visible = false;
        CanGoOutOfMapBounds = true;
    }

    internal bool Advance(Player player)
    {
        var hud = message?.Target;
        var signals = hud?.DialogueSignals ?? default;
        bool active = hud is { MarkedToRemove: false } && (hud.Spawning || signals.Printing);
        Control.Advance(Engine.World.ForegroundLayout, Engine.WorldCameraLeftTop, player.PixelOrigin.X.Floor(),
            active, signals is { Visible: true, Mouth: 0 }, Read);
        if (Control.Cue != 0)
            Engine.PlayNativeSound(OriginalGame.X3, Control.Cue, "Opening stage departure", nameof(MaohPartner));
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        PlaceWithoutCollision(Control.Origin);
        Visible = Control.Submitted;
        if (Visible) SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
        if (Control.RequestMessage)
        {
            player.Direction = Control.Right ? Direction.LEFT : Direction.RIGHT;
            Speak();
        }
        return Control.Phase == MaohDepartureControl.Step.Done;
    }

    private void Speak()
    {
        var effects = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (effects is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out message)) return;
        var hud = message.Target;
        if (effects != null && !effects.TryReserveUntilDeath(hud, out _))
            throw new InvalidOperationException("Maoh's dialogue slot changed during allocation.");
        hud.InitialMessageId = 0x3C;
        hud.SetSceneMessage(Assets.Text, upperWindow: true);
        hud.Spawn();
    }

    protected override void OnDeath()
    {
        message?.Target?.Kill();
        message = null;
        base.OnDeath();
    }
}
