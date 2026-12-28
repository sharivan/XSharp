using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 $02:B816. The background supplies the visible surfaces.
/// The parent and the five independently moving contacts each own an actor slot.</summary>
internal sealed class GreenhousePlatform : Sprite, IPlayerSolidContactSource
{
    private SnesObjectSlot slot;
    private int previousPlayerX;
    private Direction contact, wallJumpSide;
    private bool waitForDispatch;
    internal int PlatformNumber { get; private set; }
    internal int ReturnTicks { get; private set; }
    internal ushort SlotAddress => slot.Address;

    [Precache]
    internal static void Precache() => Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-14");

    // The parent submits its position to the newly updated camera ($00:D228).
    // The receiver and the type-2 transition run next, in that order.
    public override bool UpdateAfterCamera => PlatformNumber == 0;
    public override int ControllerPriority => PlatformNumber == 0 ? -1 :
        slot.Address == 0 ? 0 : (slot.Address - 0x0D18) / 64;

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        X2EnemyFactories.EnsureDispatcher(engine);
        var parent = engine.Entities.Create<GreenhousePlatform>(new { Origin = origin }).Target;
        parent.Place(respawnable: false);
        return parent;
    }

    public override void Spawn()
    {
        // Reserve at camera admission, before any child may take the first free slot.
        if (!X2EnemyFactories.EnsureDispatcher(Engine).AllocateLinkedEnemy(this, out slot)) return;
        base.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Visible = Animating = false;
        CheckTouchingEntities = CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
        Invincible = true;
        contact = wallJumpSide = Direction.NONE;
        ReturnTicks = 0;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // $06:C600..C609: heights 384, 640, 896, 1152, 1408. The parent
        // replaces the camera marker with its own position at (2432,896).
        Origin = slot.ApplyFractions((2432, PlatformNumber == 0 ? 896 : 128 + 256 * PlatformNumber));
        if (PlatformNumber != 0) return;
        previousPlayerX = Engine.Player?.Origin.X.Floor() ?? 0;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        // $02:B907 keeps a partial set and never retries a failed reservation.
        for (int number = 5; number >= 1 && dispatcher.HasFreeEnemySlot; number--)
        {
            if (!Engine.Entities.TryCreate<GreenhousePlatform>(out var reference)) break;
            var platform = reference.Target;
            platform.PlatformNumber = number;
            platform.Spawn();
            // $00:D1C1 has already passed holes below the parent's slot.
            platform.waitForDispatch = platform.SlotAddress < SlotAddress;
        }
    }

    protected override bool OnPreThink()
    {
        if (PlatformNumber == 0 && Engine.Player is { } player)
            previousPlayerX = player.Origin.X.Floor();
        return base.OnPreThink();
    }

    protected override void OnThink()
    {
        base.OnThink();
        contact = wallJumpSide = Direction.NONE;
        if (waitForDispatch)
        {
            waitForDispatch = false;
            return;
        }
        if (Engine.EntityOutputs.Selector.FindProcedural("!player") is not Player { Alive: true } player) return;
        int x = player.Origin.X.Floor();
        if (x < 2176 || x >= 2672 && player.Origin.Y.Floor() < 848)
        {
            if (PlatformNumber == 0) RetireForProximity();
            else Kill();
            return;
        }

        Origin -= new Vector(0, 1);
        if (PlatformNumber == 0)
        {
            if (Engine.EntityOutputs.Selector.FindFirst("greenhouse_background") is not BackgroundFollow { Enabled: true } follow)
                return;
            // $02:B924 compares the previous integer X at $09FA, including equality on the west side.
            if (previousPlayerX <= 2672 && x > 2672) follow.Hide();
            else if (previousPlayerX > 2672 && x <= 2672) follow.Show();
            // $02:B85A checks the BG2 mask after $02:B924 and before the
            // later camera transition. Only the parent owns the motor cue.
            if ((ILogicClockSource.GetTick(this) & 31) == 0 && follow.BackgroundVisible)
                Engine.PlayNativeSound(OriginalGame.X2, 0x71, "Greenhouse elevator", nameof(GreenhousePlatform), "Song-14");
            follow.ApplyPlatformAnchor(new Vector(128, 1392) - Origin.RoundToFloor(), 1280 / Consts.SCENE_SIZE);
            return;
        }

        if (ReturnTicks > 0)
        {
            // $02:B8BA still integrates upward for all thirty non-solid updates.
            if (--ReturnTicks == 0) Origin += new Vector(0, 1280);
            return;
        }
        ResolveContact(player);
        if (Origin.Y.Floor() < 208) ReturnTicks = 30;
    }

    private void ResolveContact(Player player)
    {
        if (player.MarkedToRemove || player.Dying || player.NoClip || player.PlayerSpawning || player.IsCaptured ||
            player.MountedVehicle != null || !player.CheckCollisionWithSolidSprites) return;
        // $06:C5FC and $08:D865 use inclusive integer radii. $08:CC7F
        // pushes first, then $08:CD2E adds one upward step to a rider.
        int dx = player.Origin.X.Floor() - Origin.X.Floor();
        int dy = player.Origin.Y.Floor() + (player.Dashing ? 5 : -1) - Origin.Y.Floor();
        int gapX = 64 + 6 - System.Math.Abs(dx);
        int radiusY = 16 + (player.Dashing ? 8 : 14);
        int gapY = radiusY - System.Math.Abs(dy);
        if (gapX < 0 || gapY < 0) return;
        // $08:D8F5..D90E negates the overlap when actor X >= player X.
        var side = dx <= 0 ? Direction.RIGHT : Direction.LEFT;
        if (gapY >= 7)
        {
            int push = System.Math.Min(gapX, 6);
            contact = wallJumpSide = side;
            player.Origin += new Vector(dx <= 0 ? -push : push, 0);
            return;
        }
        contact = dy < 0 ? Direction.DOWN : Direction.UP;
        int pushY = dy < 0 ? -System.Math.Min(gapY, 2) : System.Math.Min(gapY + 1, 3);
        // $08:D651 probes again after the push, before the rider's upward
        // step. A shallow underside push can already have separated them.
        if (System.Math.Abs(dy + pushY) <= radiusY) wallJumpSide = side;
        if (contact == Direction.DOWN) pushY--;
        player.Origin += new Vector(0, pushY);
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, wallJumpSide);
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnDeath()
    {
        Engine.Entities.OfType<X2ActorDispatcher>().Single().ReleaseEnemySlot(this);
        slot = default;
        base.OnDeath();
    }
}
