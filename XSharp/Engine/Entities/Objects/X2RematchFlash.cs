using System;
using System.IO;
using System.Runtime.CompilerServices;
using XSharp.Engine.Demos;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>$03:EC5E. Small effect $10, action $1A, following the
/// integer player coordinates after the current pad displacement.</summary>
internal sealed class X2RematchFlash : Sprite, IMovieActorState
{
    internal const string Sheet = "X2.RematchFlash";
    private static readonly ConditionalWeakTable<BaseEngine, byte[]> programs = new();
    private SnesObjectSlot slot;
    private int entry;
    private byte remaining;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    protected override int? ObjectSubmissionIndex => slot.Address == 0 ? null : slot.Address;
    protected override byte? OriginalObjectQueue => 0;

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "scene", dispatch = 0x10, phase = 0x1A, entry, remaining,
        ownedSlots = slot.Address == 0 ? null : new[] { slot.Address }
    };

    [Precache]
    internal static void Precache()
    {
        var script = Engine.PrecacheObjectBank("Objects/X2/RematchFlash.bin", [Sheet], 20, 6,
            42, 0, 64, 1, 64, typeof(X2RematchFlash).Assembly);
        if (script.Length != 0) Bind(Engine, script);
    }

    internal static void Bind(BaseEngine engine, byte[] script)
    {
        if (script.Length != 42) throw new InvalidDataException("Invalid X2 pad effect length.");
        for (int i = 0; i < script.Length; i += 3)
            if (script[i] == 0 || script[i + 2] >= 6 || (script[i + 1] >= 128) != (i == script.Length - 3))
                throw new InvalidDataException("Invalid X2 pad effect entry.");
        programs.Remove(engine);
        programs.Add(engine, script);
    }

    internal static void Emit(BaseEngine engine)
    {
        if (!programs.TryGetValue(engine, out _) ||
            !SnesObjectPoolController.TryGetEffectPool(engine, 0x1818, 32, 40, out var effects) ||
            !engine.Entities.TryCreate<X2RematchFlash>(out var created)) return;
        var flash = created.Target;
        if (effects != null)
        {
            var holder = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
            if (!holder.TryReserveUntilDeath(flash, out flash.slot))
                throw new InvalidOperationException("The checked X2 pad effect slot became unavailable.");
            flash.CameraEventSlotAddress = flash.slot.Address;
            // No position writes occur on allocation or initialization.
            flash.Origin = flash.slot.ApplyFractions(new Vector(effects.ReadRetainedWord(flash.Index, 5),
                effects.ReadRetainedWord(flash.Index, 8)));
        }
        flash.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Direction = Direction.LEFT;
        entry = 0;
        remaining = programs.GetValue(Engine, _ => throw new InvalidOperationException("Missing X2 pad effect."))[0];
        Visible = Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FreezingSprites) return;
        if (!programs.TryGetValue(Engine, out var script) ||
            (script[entry + 1] & 128) != 0 || Engine.Player is not { Alive: true } player)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(slot.ApplyFractions(player.Origin));
        if (--remaining == 0)
        {
            entry += 3;
            remaining = script[entry];
        }
        SetCurrentAnimationByName("Original", script[entry + 2]);
        Animating = false;
        Visible = unchecked((ushort)(Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
            unchecked((ushort)(Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < 256;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
