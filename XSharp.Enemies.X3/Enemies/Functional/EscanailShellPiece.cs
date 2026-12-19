using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$05:B98A requests two small effects through $02:D9C0.
/// The $3F:8655 selectors 10 and 11 loop on existing frames 16 and 17.</summary>
public sealed class EscanailShellPiece : SpriteEffect
{
    private X2CrystalHunterFragmentControl motion = new();
    private SnesObjectSlot slot;
    private int frame;
    private bool alternate;
    private Direction facing;
    private long initializedFrame;

    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(Escanail body)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool : null;
        for (int i = 0; i < 2; i++)
        {
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) continue;
            EscanailShellPiece piece = Engine.Entities.Create<EscanailShellPiece>();
            if (pool != null && !pool.TryAllocate(piece.Index, out piece.slot))
                throw new InvalidOperationException("Escanail shell slot allocation changed.");
            piece.frame = 16 + i;
            piece.alternate = pool == null ? i != 0 : ((piece.slot.Address - 0x1818) & 32) != 0;
            piece.Origin = piece.slot.ApplyFractions(body.Origin);
            piece.Layer = body.Layer;
            piece.facing = body.Direction;
            piece.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Escanail.Data.Key;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction.LEFT;
        Direction = facing;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        // $02:FD23 uses the same gravity and shatter speeds at $06:DAE6 / DAF6.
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
        PaletteName = Escanail.Data.Key;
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
