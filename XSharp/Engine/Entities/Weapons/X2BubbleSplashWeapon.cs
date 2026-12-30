using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2BubbleSplashWeapon : X2SpecialWeapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() => Engine.PrecacheBubbleArt();

    private enum Phase { Launch, Expand, Rise, Float, Wait, Orbit, Pop, Burst, Dispose }
    private Phase phase;
    private NativeSpriteAnimation animation = new();
    private int timer, flight, pathIndex;
    private long initialized;
    private Vector lastPlayer;
    private X2BubbleProgram Program => Engine.BubbleProgram;
    public bool Charged { get; set; }
    public int Slot { get; set; }
    public int Delay { get; set; }
    public Direction InitialDirection { get; set; }
    public bool Emitter => Charged && Slot == 0;
    public bool Orbiting => phase == Phase.Orbit;
    public OriginalGame WeaponGame => OriginalGame.X2;
    public byte NativeWeaponIndex => Charged ? (byte)0x11 : (byte)8;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.BubbleSplashWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => 2;
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-7, -7), (7, 7));
    protected override void DoPhysics() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.BubbleSheet;
        SetAnimationNames("Original");
    }

    private void Select(int script) => animation.Set(X2BubbleProgram.Table, script, Program.Read);
    private void Advance() => animation.Advance(0x2F0000, Program.Read);

    // A normal bubble is independent after launch. The shield is attached
    // to X and must stop before its next water probe or energy debit.
    private bool OwnerUnavailable => PlayerOwner == null || !PlayerOwner.Alive ||
        PlayerOwner.MarkedToRemove || PlayerOwner.Dying || (Charged && PlayerOwner.TeleportSequenceActive);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (OwnerUnavailable)
        {
            Kill();
            return;
        }
        initialized = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = Charged ? Direction.LEFT : InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        ReflectionSoundGame = OriginalGame.X2;
        lastPlayer = PlayerOwner.Origin.RoundToFloor();
        if (Emitter)
        {
            CheckTouchingEntities = false;
            Damage = 0;
            Emit();
        }
        else if (Charged)
        {
            phase = Phase.Wait;
            Select(Program.Orbit(Slot, false));
            NextMotion();
        }
        else
        {
            Origin = LaunchOrigin(Direction);
            int dx = PlayerOwner.Origin.X.Floor() - PlayerOwner.LastOrigin.X.Floor();
            Velocity = new(X2BubbleProgram.LaunchSpeed(dx, Engine.RNG.NextValue(), Direction == Direction.RIGHT), 0);
            timer = 6 + (Engine.RNG.NextValue() & 15);
            flight = Program.Flight(Engine.RNG.NextValue());
            Select(1);
        }
        Sync();
    }

    // $01:901E calls $01:892B after X has moved. Reapplying the spawn
    // argument here would discard both that position and the slot fractions.
    protected override bool RestorePropertyOnSpawn(string name) =>
        (name != nameof(Origin) || Charged) && base.RestorePropertyOnSpawn(name);

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!MarkedToRemove) Sync();
    }

    private void Sync()
    {
        Visible = !Emitter && phase != Phase.Wait &&
            (uint)(Origin.X.Floor() - Engine.Camera.Left.Floor() + 32) < 320 &&
            (uint)(Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16) < 256;
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    private bool InWater => Engine.World.ForegroundLayout.GetMapFrom(Origin.RoundToFloor() + Consts.WORLD_OFFSET)
        ?.CollisionData == CollisionData.WATER;

    private void Emit()
    {
        // $01:9FF3 probes the previous emitter origin before following X.
        if (InWater && (PlayerOwner.NormalJumping || PlayerOwner.GoingUp) && !PlayerOwner.WallJumping)
            PlayerOwner.Origin -= (0, 3);
        Origin = PlayerOwner.Origin.RoundToFloor();
        if ((Engine.FrameCounter & 15) == 0) Sound(0x40);
        if (Engine.ReplenishBubble(PlayerOwner)) phase = Phase.Dispose;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (OwnerUnavailable || phase == Phase.Dispose)
        {
            Kill();
            return;
        }
        if (initialized == Engine.FrameCounter) return;
        if (Emitter) Emit();
        else if (phase == Phase.Pop) Burst();
        else if (phase == Phase.Burst)
        {
            if ((animation.Flags & 128) != 0) phase = Phase.Dispose;
            Advance();
        }
        else if (!Charged) Fly();
        else if (!TryAdvanceOrbit()) return;
        Sync();
    }

    private void Fly()
    {
        // $01:90A3 reloads the initial animation once before horizontal travel.
        if (phase == Phase.Launch)
        {
            Select(1);
            phase = Phase.Expand;
            return;
        }
        bool horizontal = phase == Phase.Expand;
        bool floating = phase == Phase.Float;
        if (horizontal && (animation.Flags & 128) != 0)
        {
            Select(flight);
            phase = Phase.Rise;
        }
        else if (!horizontal && phase == Phase.Rise && (animation.Flags & 128) != 0)
            phase = Phase.Float;

        if (!horizontal)
            Velocity -= (0, FixedSingle.FromSubpixels(InWater ? 64 : 12));
        if (!floating) Advance();
        Origin += Velocity;
        // $01:90D6 still integrates the final rise. $01:90FC starts the
        // burst in the following pass.
        if (floating && --timer == 0) phase = Phase.Pop;
    }

    private void NextMotion()
    {
        var step = Program.Motion(pathIndex++);
        if (step.Duration == 0) { phase = Phase.Dispose; return; }
        timer = step.Duration;
        Velocity = step.Speed;
        // The two OAM queues give the orbit a front and back half. Move
        // across the player only when changing sides, preserving other order.
        if (phase == Phase.Orbit && Layer == PlayerOwner.Layer &&
            (Priority < PlayerOwner.Priority) != (step.Priority == 4))
            Priority = PlayerOwner.Priority;
    }

    private bool TryAdvanceOrbit()
    {
        var current = PlayerOwner.Origin.RoundToFloor();
        Origin += current - lastPlayer;
        lastPlayer = current;
        if (phase == Phase.Wait)
        {
            // $01:A095 decrements an unsigned byte, including an initial zero.
            Delay = (Delay - 1) & 255;
            if (Delay == 0) phase = Phase.Orbit;
            // $01:A09D returns even after selecting the orbit state.
            return false;
        }
        if (--timer == 0) NextMotion();
        Origin += Velocity;
        Advance();
        return true;
    }

    private void Sound(byte cue) => Engine.PlayNativeSound(OriginalGame.X2, cue, "Bubble Splash", GetType().FullName);

    private void Burst()
    {
        if (!Charged) Sound(0x41);
        Select(Charged ? Program.Orbit(Slot, true) : Program.Burst(flight));
        phase = Phase.Burst;
        // $01:910F skips the large $31 vapor request after the last float tick.
        if (!Charged && timer != 0)
            Engine.EmitX2WaterVapor(Origin, Direction, Layer);
    }

    public override bool CanHit(Enemy enemy) => Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override bool CheckTouching(Entity entity) => entity is Enemy enemy ?
        !enemy.OwnsWeaponCollisionPass && CanHit(enemy) : base.CheckTouching(entity);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy e && CanHit(e)) Hit(e); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy e && CanHit(e)) Hit(e); }

    // $01:90E5 and $01:A0BB start the burst on the next weapon visit.
    // A lethal hit preserves the scan through the burst and can restart
    // it. A survivor or reflection inhibits every subsequent scan.
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        if (Emitter) return;
        phase = Phase.Pop;
        if (enemy.Invincible || damage <= 0 || damage < enemy.Health)
            Damage = 0;
    }

    public override void Reflect()
    {
        if (!Emitter) phase = Phase.Pop;
        Damage = 0;
        PlayReflectionSound();
    }
}
