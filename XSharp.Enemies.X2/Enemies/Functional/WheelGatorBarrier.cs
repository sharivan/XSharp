using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum BarrierPhase { Intact, Columns, Explosions }

/// <summary>$03:CF68. A solid actor spans the opening between two rows
/// of foreground cells. Destruction releases the actor before the camera.</summary>
internal sealed class WheelGatorBarrier : X2ReinforcedBlock, IPlayerSolidContactSource
{
    internal const string SheetName = "X2.WheelGatorBarrier";
    protected override string Sheet => SheetName;
    internal BarrierPhase Phase { get; private set; }
    internal int Remaining { get; private set; }
    private int column;
    private Direction contact;

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/WheelGatorBarrier.bin";
        // A legacy host or an older X2 package can still load the stage
        // and its solid receiver. Carry the matching bank with that receiver.
        Engine.PrecacheObjectBank(path, [SheetName], 24, 1, 0, 0, 64, 1, 64,
            fallback: typeof(WheelGatorBarrier).Assembly);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 8 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var barrier = engine.Entities.Create<WheelGatorBarrier>(new { Origin = origin }).Target;
        barrier.Place();
        return barrier;
    }

    protected override Box GetHitbox() => new(-33, -32, 66, 64);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, Direction.NONE);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 32;
        Phase = BarrierPhase.Intact;
        contact = Direction.NONE;
        Remaining = column = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        switch (Phase)
        {
            case BarrierPhase.Intact:
                Intact();
                break;
            case BarrierPhase.Columns:
                Visible = false;
                if (--Remaining == 0) ClearColumn();
                break;
            case BarrierPhase.Explosions:
                Band(0, 127, 1);
                Band(128, 63, 3);
                if (--Remaining == 0) Kill();
                break;
        }
    }

    private void Intact()
    {
        var camera = Engine.Camera;
        if (X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(), camera.Left.Floor(), camera.Top.Floor()))
        {
            RetireForProximity();
            return;
        }
        var player = Engine.Player;
        contact = X2MovingSolid.Probe(player, PixelOrigin, 33, 32, out var correction, out _);
        if (contact != Direction.NONE) player.Origin += correction;

        // $03:CFCE checks the vehicle only if the player is not standing
        // on the barrier. The rollback preserves Y and the current fraction.
        if (contact != Direction.DOWN && OverlappingArmor() is { } armor)
            armor.Origin += (armor.LastOrigin.X.Floor() - armor.Origin.X.Floor(), 0);

        HitResponse = HitResponse.ACCEPT;
        if (Engine.GetPaletteByName(Sheet) != null) PaletteName = Sheet;
        CheckFirstWeapon();
        ShowPose(0);
        Visible = X2ActorCulling.IsInsideLargeDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            camera.Left.Floor(), camera.Top.Floor());
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (Health > 0 && damage > 0 && Engine.GetPaletteByName("flashingPalette") != null)
            PaletteName = "flashingPalette";
    }

    protected override bool OnBreak()
    {
        if (Phase != BarrierPhase.Intact || !AcceptShots) return false;
        if (Health > 0) InitializeHealth(0);
        HitResponse = HitResponse.IGNORE;
        contact = Direction.NONE;
        Patch(0);
        column = 3;
        Remaining = 1;
        Phase = BarrierPhase.Columns;
        return false;
    }

    private void ClearColumn()
    {
        Remaining = 4;
        for (int row = 3; row >= 0; row--)
            Dispatcher.SpawnSilentExplosion(PixelOrigin + (16 * column - 24, 16 * row - 16));
        PlayNativeSound(0x23, "Wheel Gator barrier column");
        Patch(2 * column + 1);
        Patch(2 * column + 2);
        if (--column >= 0) return;
        ReleaseCamera();
        Origin += (288 - Origin.X.Floor(), 1568 - Origin.Y.Floor());
        Remaining = 240;
        Phase = BarrierPhase.Explosions;
    }

    private static void ReleaseCamera()
    {
        var controller = Engine.Entities.OfType<NativeCameraBoundsController>().FirstOrDefault(c =>
            c is not X3CameraBoundsController && c.Alive && !c.MarkedToRemove);
        var top = (controller?.RequestedSceneBounds ?? Engine.CameraConstraintsBox).Top;
        var limits = new Box(256, top, 256 + Engine.Camera.Width, 1792 + Engine.Camera.Height - top);
        if (controller?.TrySetSceneBounds(limits, out _) == true) return;
        Engine.SetCameraConstraints(limits.Center, Array.Empty<Vector>(),
            new CameraConstraintRequest(limits.Left, limits.Right, limits.Top, limits.Bottom,
                CameraConstraintEdges.Left | CameraConstraintEdges.Right | CameraConstraintEdges.Bottom));
    }

    private void Band(int x, int mask, int gate)
    {
        // $08:E10B checks the command mask before the position mask.
        // Coordinates consume both draws even without an effect slot.
        byte clock = Dispatcher.CurrentLogicCounter;
        if ((clock & 15) == 0)
            PlayNativeSound((Engine.RNG.NextValue() & 1) == 0 ? (byte)0x23 : (byte)0x26, "Wheel Gator barrier destruction");
        if ((clock & gate) == 0)
            Dispatcher.SpawnSilentExplosion(PixelOrigin + (x + (Engine.RNG.NextValue() & mask), Engine.RNG.NextValue() & 255));
    }

    // $04:E892..E8EE. Selector zero changes the foot at the right edge.
    // The pairs replace the lower and upper caps. The center was always air.
    private static readonly int[] Maps = [16, 14, 18, 15, 17, 15, 17, 14, 19];

    private void Patch(int selector)
    {
        if (Engine.CurrentGame != OriginalGame.X2 || Engine.CurrentStage != 8 ||
            Engine.World?.ForegroundLayout is not { } layout) return;
        var offset = selector == 0 ? new Vector(40, 40) :
            new Vector(16 * ((selector - 1) >> 1) - 24, (selector & 1) == 1 ? 40 : -40);
        var point = PixelOrigin + offset + Consts.WORLD_OFFSET;
        if (!layout.BoundingBox.Contains(point) || layout.GetMapFrom(point)?.CollisionData != CollisionData.SOLID) return;
        try
        {
            var map = Engine.ResolveLevelMap("ForegroundTilemap", Maps[selector]);
            if (map?.CollisionData == CollisionData.SOLID) layout.SetMapLocal(point, map);
        }
        catch (ArgumentOutOfRangeException)
        {
            // An authored atlas can omit the stage-specific cap.
        }
    }
}
