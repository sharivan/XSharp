using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Owns the start and end of the Morph Moth room encounter.</summary>
internal sealed class PararoidS38Arena : Entity
{
    private Box previousBounds;
    private Box arenaBounds;
    private EntityReference<Player>? lockedPlayer;
    private readonly NativeSpriteAnimation attachment = new();
    private long defeatStartedFrame;
    private int defeatRemaining;

    internal EntityReference<PararoidS38> Body { get; private set; } = null!;
    internal long CombatReadyFrame { get; private set; } = -1;
    internal bool CombatReady => CombatReadyFrame >= 0;
    internal bool Defeating => defeatRemaining != 0;

    internal void Initialize(PararoidS38 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
    }

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    private static NativeCameraBoundsController? CameraControl =>
        Engine.Entities.OfType<NativeCameraBoundsController>().FirstOrDefault(c =>
            c is not X3CameraBoundsController && c.Alive && !c.MarkedToRemove);

    internal void RequestLock(Player player, Vector placement)
    {
        previousBounds = CameraControl?.RequestedSceneBounds ?? Engine.CameraConstraintsBox;
        var camera = Engine.Camera;
        var topLeft = placement - (160, 96);
        arenaBounds = new(topLeft.X, topLeft.Y, camera.Width, camera.Height);
        RequestBounds(arenaBounds);

        if (!player.InputLocked)
        {
            player.InputLocked = true;
            lockedPlayer = Engine.Entities.GetReferenceTo(player);
        }
    }

    internal void ReleasePlayer()
    {
        if (lockedPlayer?.Target is { } player)
            player.InputLocked = false;
        lockedPlayer = null;
    }

    internal void RestartAttachment()
    {
        CombatReadyFrame = -1;
        var scripts = PararoidS38.Data.Art.OriginalAnimation;
        attachment.Set(scripts.Table, 0x1A, scripts.Read);
    }

    internal void AdvanceAttachment(PararoidS38 body, Vector placement)
    {
        var scripts = PararoidS38.Data.Art.OriginalAnimation;
        if (attachment.Remaining == 0)
        {
            // Copy the chassis integer coordinates and retain the parent fractions.
            body.Origin = placement.RoundToFloor() + body.ChassisOffset + (body.Origin - body.PixelOrigin);
            attachment.Set(scripts.Table, 0x1A, scripts.Read);
        }
        else if ((attachment.Flags & 0x80) != 0)
        {
            attachment.Set(scripts.Table, 0x1B, scripts.Read);
            CombatReadyFrame = Engine.FrameCounter;
        }
        attachment.Advance(scripts.Table & 0xFF0000, scripts.Read);
        body.SetCurrentAnimationByName("Original", attachment.Frame);
    }

    internal void BeginDefeat()
    {
        defeatStartedFrame = Engine.FrameCounter;
        defeatRemaining = 180;
    }

    internal void AdvanceDefeat(PararoidS38 body)
    {
        // Damage is checked after the native actor tick. A hit dispatched
        // before this controller in XSharp must still begin on the next tick.
        if (Engine.FrameCounter == defeatStartedFrame)
            return;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        // $01:C347 submits the last pose on even logic ticks while
        // the countdown is active. The final visit retires it first.
        body.Visible = defeatRemaining > 1 && (dispatcher.CurrentLogicCounter & 1) == 0;
        var (sound, flash) = DefeatEffect(body.Origin, dispatcher.CurrentLogicCounter, Engine.RNG.NextValue);
        if (sound == 0x23 &&
            !Engine.PlayCommonSound(CommonAudioAction.EnemyExplosion, body.SoundGame, "Enemy explosion", typeof(PararoidS38).FullName))
            Engine.PlaySound(2, "Enemy Die (1)");
        if (sound == 0x26)
            Engine.PlayNativeSound(body.SoundGame, sound, "Heavy Blast B", typeof(PararoidS38).FullName);
        if (flash is { } point)
            dispatcher.SpawnSilentExplosion(point);

        if (--defeatRemaining != 0)
            return;
        RestoreBounds(cleared: true);
        DropDefeatItem(Engine, body.Origin);
        body.Kill();
    }

    internal static void DropDefeatItem(BaseEngine engine, Vector origin)
    {
        // $01:C9D0 calls $08:DFF5 with row one ($06:B09E) before searching $1518.
        int value = engine.RNG.NextValue() & 0xFF;
        if (engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var slots = engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16) : null;
        if (slots is { Pool.HasFree: false } || engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var position = origin.RoundToFloor();
        Item item = value switch
        {
            < 60 => engine.DropSmallHealthRecover(position, Consts.ITEM_DURATION_FRAMES),
            < 145 => engine.DropBigHealthRecover(position, Consts.ITEM_DURATION_FRAMES),
            < 195 => engine.DropSmallAmmoRecover(position, Consts.ITEM_DURATION_FRAMES),
            < 240 => engine.DropBigAmmoRecover(position, Consts.ITEM_DURATION_FRAMES),
            _ => engine.DropLifeUp(position, Consts.ITEM_DURATION_FRAMES)
        };
        if (slots == null)
            return;
        if (slots.TryReserveUntilDeath(item, out var slot))
            item.Origin = slot.ApplyFractions(position);
        else
            item.Kill();
    }

    internal static (byte Sound, Vector? Flash) DefeatEffect(Vector origin, byte tick, Func<ushort> draw)
    {
        if ((tick & 15) != 0)
            return default;
        // $01:C994 passes offset (-4,0) and mask 0x10 for both axes to $08:E10B.
        byte sound = (draw() & 1) == 0 ? (byte) 0x23 : (byte) 0x26;
        return (sound, origin.RoundToFloor() + ((draw() & 16) - 4, draw() & 16));
    }

    internal void RestoreBounds(bool cleared)
    {
        ReleasePlayer();
        if (arenaBounds == Box.EMPTY_BOX)
            return;
        if (CameraControl?.RequestedSceneBounds is { } requested
            ? requested != arenaBounds
            : Engine.CameraConstraintsOrigin != arenaBounds.Center ||
                !Engine.CameraConstraints.SequenceEqual(Extensions(arenaBounds)))
            return;
        // $01:C9B7 restores max X and both Y limits, retaining the new min X.
        Box result = cleared
            ? new(arenaBounds.Left, previousBounds.Top, previousBounds.Right - arenaBounds.Left, previousBounds.Height)
            : previousBounds;
        RequestBounds(result);
        arenaBounds = Box.EMPTY_BOX;
    }

    private static Vector[] Extensions(Box bounds)
    {
        FixedSingle halfWidth = bounds.Width * FixedSingle.HALF;
        FixedSingle halfHeight = bounds.Height * FixedSingle.HALF;
        return [(-halfWidth, 0), (halfWidth, 0), (0, -halfHeight), (0, halfHeight)];
    }

    private static void RequestBounds(Box bounds)
    {
        // $01:C395 writes the four destinations before the camera pass.
        // A streamed level trigger would wait one more visit to start panning.
        if (CameraControl?.TrySetSceneBounds(bounds, out _) != true)
            Engine.SetCameraConstraints(bounds.Center, Extensions(bounds));
    }
}
