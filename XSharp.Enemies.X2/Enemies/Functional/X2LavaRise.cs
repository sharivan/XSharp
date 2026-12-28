using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Flame Stag's rising BG2 lava. The camera event starts $07:E0A1.</summary>
internal sealed class X2LavaRise : Sprite, ICameraEnemyMarker, IBackgroundScrollSource,
    ICameraShakeSource, IPlayerSolidContactSource
{
    private enum Phase { Setup, Countdown, Wait, Rise, Hold, Exit, Hide }
    private Phase phase;
    private ushort nativeSlot;
    private int remaining, speed;
    private Direction contact;
    private SteppedShakeControl shake = new();
    private EntityReference<X2LavaTiles>? receiver;

    bool ICameraEnemyMarker.RequiresEnemySlot => true;
    bool ICameraEnemyMarker.HasPendingEnemySlot => nativeSlot != 0;
    public override int ControllerPriority => nativeSlot == 0 ? 0 : 100 + (nativeSlot - 0x0D18) / 64;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);
    public bool ControlsBackground => Alive && !MarkedToRemove && phase != Phase.Setup;
    public bool BackgroundVisible => phase is not (Phase.Countdown or Phase.Hide);
    // The moving BG2 page uses priority tiles. The shaft is opaque on
    // low BG1, while X and high BG1 rock faces still cover the lava.
    public bool UpperBackgroundOverTerrain => BackgroundVisible;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => Engine.Camera.LeftTop.RoundToFloor() + (1920, 1280) - Origin.RoundToFloor();
    internal bool Exiting => phase is Phase.Exit or Phase.Hide;
    internal int BackgroundY(int y) => y + 1280 - Origin.Y.Floor();

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/StagVent.bin";
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-16");
        if (Engine.AssetExistsForPrecache(path)) Engine.PrecacheObjectBank(path, [X2LavaVent.Sheet], 92, 19, 0);
        Engine.PrecacheEntityAssets<X2LavaTiles>();
        Engine.PrecacheEntityAssets<X2LavaVent>();
        Engine.PrecacheEntityAssets<X2LavaSpray>();
        Engine.PrecacheEntityAssets<X2LavaProjectile>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 4 || subtype != 0) return null!;
        var lava = engine.Entities.Create<X2LavaRise>(new { Origin = origin }).Target;
        lava.Place(false);
        return lava;
    }

    internal void Reserve(SnesObjectSlot slot)
    {
        nativeSlot = slot.Address;
        Origin = slot.ApplyFractions(Origin);
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && nativeSlot != 0) && base.RestorePropertyOnSpawn(name);

    protected override void OnDeath()
    {
        base.OnDeath();
        nativeSlot = 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        phase = Phase.Setup;
        remaining = speed = 0;
        Velocity = Vector.NULL_VECTOR;
        contact = Direction.NONE;
        receiver = null;
        shake.Begin(0, 1, 1);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites || Engine.Player is not { Alive: true } player) return;
        shake.Advance();
        contact = Direction.NONE;
        int x = player.Origin.X.Floor();
        if (phase is Phase.Setup or Phase.Countdown or Phase.Wait && x < 656)
        {
            Hide(false);
            return;
        }
        switch (phase)
        {
            case Phase.Setup:
                Origin += new Vector(896, 2704) - Origin.RoundToFloor();
                remaining = 33;
                phase = Phase.Countdown;
                receiver = SpawnLinked<X2LavaTiles>();
                return;
            case Phase.Countdown:
                if (--remaining == 0) phase = Phase.Wait;
                return;
            case Phase.Wait:
                if (x >= 800) phase = Phase.Rise;
                return;
            case Phase.Exit:
                Hide(true);
                return;
            case Phase.Hide:
                if (--remaining == 0)
                {
                    phase = Phase.Setup;
                    RetireForProximity();
                }
                return;
        }

        if (x >= 1168)
        {
            phase = Phase.Exit;
            return;
        }
        long tick = ILogicClockSource.GetTick(this);
        bool rising = phase == Phase.Rise;
        if ((tick & (rising ? 63 : 31)) == 0)
        {
            Engine.PlayNativeSound(OriginalGame.X2, 0x71, "Lava tremor", nameof(X2LavaRise), "Song-16");
            if (rising) shake.Begin(32, 1, 2);
            else shake.Begin(32, 3, 1);
        }
        if (rising) AdvanceSurface(player, tick);
        CheckContact(player);
    }

    private void AdvanceSurface(Player player, long tick)
    {
        // $00:D957 adds one before displacement. $07:E187 caps the
        // stored speed afterwards. A long gap overrides that cap for the
        // next integration, including a wrapped negative separation.
        Origin -= (0, FixedSingle.FromSubpixels(++speed));
        speed = System.Math.Min(speed, 320);
        int y = Origin.Y.Floor();
        if (y <= 1632)
        {
            Origin += (0, 1632 - y);
            phase = Phase.Hold;
            SpawnLinked<X2LavaVent>();
        }
        else
        {
            if ((tick & 7) == 0) X2LavaSpray.TryEmit(this);
            if (unchecked((ushort)(y - player.Origin.Y.Floor())) >= 192) speed = 384;
        }
        Velocity = (0, FixedSingle.FromSubpixels(-speed));
    }

    private void CheckContact(Player player)
    {
        int y = player.Origin.Y.Floor(), surface = Origin.Y.Floor();
        if (player.Health <= 0 || player.Dying || y < surface || player.NoClip) return;
        contact = Direction.DOWN;
        player.Origin -= (0, 1);
        // $07:E23A classifies depth after the correction. $7F is
        // lethal even during the ordinary recoil protection interval.
        if (unchecked((short)(y - 1 - surface - 256)) >= 0)
        {
            if (!player.GodMode && !player.Camouflaged) player.Die();
        }
        else if (!player.IsDamageImmune && !player.TakingDamage) Hurt(player, 8);
    }

    private void Hide(bool pinCamera)
    {
        if (pinCamera)
        {
            var control = Engine.Entities.OfType<NativeCameraBoundsController>().FirstOrDefault(c =>
                c is not X3CameraBoundsController && c.Alive && !c.MarkedToRemove);
            var limits = control?.RequestedSceneBounds ?? Engine.CameraConstraintsBox;
            int left = Engine.Camera.Left.Floor();
            if (limits.Right >= left + Engine.Camera.Width && limits.Height >= Engine.Camera.Height)
            {
                var box = new Box(left, limits.Top, limits.Right - left, limits.Height);
                if (control?.TrySetSceneBounds(box, out _) != true)
                    Engine.SetCameraConstraints(box.Center, Array.Empty<Vector>(),
                        new CameraConstraintRequest(box.Left, box.Right, box.Top, box.Bottom, CameraConstraintEdges.All));
            }
        }
        phase = Phase.Hide;
        remaining = 21;
    }

    private EntityReference<T>? SpawnLinked<T>() where T : X2LavaChild, new()
    {
        var dispatcher = Engine.UseOriginalObjectSlots ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
        if (dispatcher != null && !dispatcher.CanAdmitLavaChild()) return null;
        if (!Engine.Entities.TryCreate<T>(out var reference)) return null;
        var child = reference.Target;
        child.Lava = Engine.Entities.GetReferenceTo(this);
        if (dispatcher != null)
        {
            IX2CameraActorSlotSource slots = dispatcher;
            if (!slots.TryReserveCameraActorUntilDeath(child, out var slot))
                throw new InvalidOperationException("Lava actor reservation changed during creation.");
            child.Reserve(slot);
        }
        child.Spawn();
        return reference;
    }

    internal void PostCommand(int selector)
    {
        if (receiver?.Target is { Alive: true, MarkedToRemove: false } tiles) tiles.Request(selector);
    }
}
