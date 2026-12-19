using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $01:F2BB. One reusable ground puff per deployed Blady.</summary>
internal sealed class BladyDust : Sprite
{
    private EntityReference<Blady> owner;
    private SnesObjectSlot slot;
    private NativeSpriteAnimation script = new();
    private bool playing;
    private long initializedFrame;

    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(Blady body)
    {
        // $07:8770 attempts allocation once. A full helper pool has no
        // effect on the parent's new hitbox, movement or animation.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        BladyDust dust = Engine.Entities.Create<BladyDust>();
        if (pool != null && !pool.TryReserveUntilDeath(dust, out dust.slot))
            throw new InvalidOperationException("Blady helper pool changed during allocation.");
        dust.owner = Engine.Entities.GetReferenceTo(body);
        dust.Layer = body.Layer;
        dust.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Blady.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Animating = Visible = false;
        initializedFrame = Engine.FrameCounter;
        playing = false;
        if (owner.Target is { Alive: true, MarkedToRemove: false } body)
        {
            Direction = body.Direction;
            TryStart(body);
        }
    }

    private void TryStart(Blady body)
    {
        // $01:F2C6 samples +2F and the integer position only on restart.
        if (!body.DustGrounded) return;
        Origin = slot.ApplyFractions(body.Origin + (0, 18));
        var data = Blady.Data.Art.OriginalAnimation;
        script.Set(data.Table, 5, data.Read);
        playing = true;
        SyncFrame(false); // Initialization selects script 05 without requesting a draw.
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (owner.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        if (!playing)
        {
            TryStart(body);
            return;
        }
        // $01:F2F4 calls the wider retirement check ($02:D58A) before
        // the script flag test, even if the next update would restart it.
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        int width = camera.Width.Floor();
        int height = camera.Height.Floor();
        if (x < -64 || x >= width + 64 || y < -64 || y >= height + 64)
        {
            Visible = false;
            Kill();
            return;
        }

        // $01:F306 returns to the ground check on the update after the
        // marker is reached. The current puff never follows the body.
        if ((script.Flags & 0x80) != 0)
        {
            playing = Visible = false;
            return;
        }
        var data = Blady.Data.Art.OriginalAnimation;
        script.Advance(data.Table & 0xFF0000, data.Read);
        // $02:D636 suppresses drawing without pausing the animation.
        SyncFrame(x >= -32 && x < width + 32 && y >= -32 && y < height + 32);
    }

    private void SyncFrame(bool visible)
    {
        SetCurrentAnimationByName("Original", script.Frame);
        Animating = false;
        Visible = visible;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
