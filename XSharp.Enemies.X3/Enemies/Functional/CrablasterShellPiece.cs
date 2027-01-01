using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

// X3 $07:B889 requests shell selectors 4..7 and $07:B7CB uses body selectors 8..11.
public sealed class CrablasterShellPiece : SpriteEffect, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(0x2B);

    private X2CrystalHunterFragmentControl motion = new();
    private SnesObjectSlot slot;
    private int image;
    // $07:B889 emits images 13..16 on queue 2. The destroyed body
    // uses images 17..20 on queue 6 behind the player.
    protected override byte? OriginalObjectQueue => image >= 17 ? (byte)6 : (byte)2;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(slot.Address);
    private bool alternate, flipped;
    private Direction facing;
    private long initializedFrame;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(Crablaster body, bool destroyed = false)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool : null;
        for (int i = 0; i < 4; i++)
        {
            // $02:D96D draws the orientation before trying to allocate.
            int flip = destroyed ? Engine.RNG.NextValue() & 0xC0 : 0;
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) continue;
            CrablasterShellPiece piece = Engine.Entities.Create<CrablasterShellPiece>();
            if (pool != null && !pool.TryAllocate(piece.Index, out piece.slot))
                throw new InvalidOperationException("Shell piece allocation changed.");
            piece.image = (destroyed ? 17 : 13) + i;
            piece.alternate = pool == null ? (i & 1) != 0 : ((piece.slot.Address - 0x1818) & 32) != 0;
            piece.Origin = piece.slot.ApplyFractions(body.Origin);
            piece.Layer = body.Layer;
            piece.facing = (flip & 64) != 0 ? body.Direction.Oposite() : body.Direction;
            // $02:D9FE copies the parent's flags for a broken shell.
            // Only the lethal path additionally XORs a random orientation.
            piece.flipped = body.UpsideDown ^ ((flip & 128) != 0);
            piece.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Crablaster.Data.Key;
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
        // $02:FD23 shares the Frost Shield shatter tables and slot phases.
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
        // $02:D636 culls drawing 32 pixels outside the current camera.
        // The wider $02:D58A retirement check precedes integration in Step.
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        Visible = motion.Visible && x >= -32 && x < camera.Width.Floor() + 32 &&
            y >= -32 && y < camera.Height.Floor() + 32;
        PaletteName = Crablaster.Data.Key;
        SetCurrentAnimationByName("Original", image);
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
