using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Small effect $2B, X3 $02:FD2B. Poses come from the emitter's own sheet.</summary>
public abstract class X3ShatterPiece : SpriteEffect
{
    // Named saves identify fields by their original declaring type.
    private const string LegacyKey = "XSharp.Enemies.X3.EscanailShellPiece, XSharp.Enemies.X3/";
    [XSharp.Serialization.SnapshotMember(LegacyKey + nameof(motion))]
    private X2CrystalHunterFragmentControl motion = new();
    [XSharp.Serialization.SnapshotMember(LegacyKey + nameof(slot))]
    private SnesObjectSlot slot;
    [XSharp.Serialization.SnapshotMember(LegacyKey + nameof(frame))]
    private int frame;
    [XSharp.Serialization.SnapshotMember(LegacyKey + nameof(alternate))]
    private bool alternate;
    [XSharp.Serialization.SnapshotMember(LegacyKey + nameof(facing))]
    private Direction facing;
    private bool flipped;
    [XSharp.Serialization.SnapshotMember(LegacyKey + nameof(initializedFrame))]
    private long initializedFrame;

    protected ushort ShatterSlot => slot.Address;

    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    protected static void EmitPieces<T>(Sprite body, ReadOnlySpan<int> frames, bool randomOrientation = false,
        bool upsideDown = false, bool mirror = false, string paletteName = null) where T : X3ShatterPiece, new()
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool : null;
        for (int i = 0; i < frames.Length; i++)
        {
            // $02:D96D consumes one draw even when $02:D859 will refuse the effect.
            int flip = randomOrientation ? Engine.RNG.NextValue() & 0xC0 : 0;
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) continue;
            var piece = Engine.Entities.Create<T>().Target;
            if (pool != null && !pool.TryAllocate(piece.Index, out piece.slot))
                throw new InvalidOperationException("Shatter slot allocation changed.");
            piece.SpriteSheetName = body.SpriteSheetName;
            if (paletteName != null) piece.PaletteName = paletteName;
            piece.frame = frames[i];
            piece.alternate = pool == null ? (i & 1) != 0 : ((piece.slot.Address - 0x1818) & 32) != 0;
            piece.Origin = piece.slot.ApplyFractions(body.Origin);
            piece.Layer = body.Layer;
            piece.facing = mirror ^ ((flip & 64) != 0) ? body.Direction.Oposite() : body.Direction;
            piece.flipped = upsideDown ^ ((flip & 128) != 0);
            piece.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction.LEFT;
        Direction = facing;
        UpsideDown = flipped;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        // $02:FD2B uses the same gravity and shatter speeds at $06:DAE6 / DAF6.
        motion.Begin(Origin, false, Engine.RNG.NextValue(), Engine.RNG.NextValue());
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        motion.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), alternate);
        if (!motion.Alive)
        {
            Kill();
            return;
        }
        Sync();
    }

    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        Visible = motion.Visible && x >= -32 && x < camera.Width.Floor() + 32 &&
            y >= -32 && y < camera.Height.Floor() + 32;
        PaletteName = SpriteSheetName;
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnDeath()
    {
        if (slot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        slot = default;
        base.OnDeath();
    }
}
