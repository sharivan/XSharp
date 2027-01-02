using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Enemies.Common.Native;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Enemies.X1;
using Attack = XSharp.Bosses.X1.ArmoredArmadilloWeapon;
using Contacts = XSharp.Bosses.X1.ArmoredArmadilloContacts;
using Body = XSharp.Bosses.X1.ArmoredArmadilloControl;
using Phase = XSharp.Bosses.X1.ArmoredArmadilloState;

namespace XSharp.Bosses.X1;

[X1SmallEffects(0x22)]
public sealed class Armadillo : Boss, IArmadilloFrame, ICameraShakeSource
{
    public bool Fortress { get; set; }
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool IsX1Maverick => true;

    public override bool IsDoorRematchAt(Vector cameraLeftTop) => Fortress && Control.State == Phase.Admission &&
        cameraLeftTop == Origin.RoundToFloor() - new Vector(208, 8);

    internal Body Control { get; private set; } = new();
    internal byte Pose => animation.Frame;
    private NativeSpriteAnimation animation = new();
    private X1HorizontalShakeControl horizontal = new(), vertical = new();
    public Vector CameraShakeOffset => new(horizontal.Offset, vertical.Offset);
    private Contacts latch;
    private readonly EntityReference<Weapon>[] claimed = new EntityReference<Weapon>[8];
    private Attack pending;
    private int pendingDamage;
    private bool fromRight;
    private byte chargePalette;

    [Precache]
    internal static void Precache()
    {
        ArmadilloAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<ArmadilloShot>();
        Engine.PrecacheEntityAssets<X1BossSmoke>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheNativeMusic(OriginalGame.X1, 0x2E, 0x1E);
        if (Engine.CurrentStage == 11)
        {
            Engine.PrecacheEntityAssets<X1FortressMusicReturn>();
            Engine.PrecacheNativeMusic(OriginalGame.X1, 0x1C);
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = ArmadilloAtlas.Sheet;
        SetAnimationNames("Body", "Ball");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = ArmadilloAtlas.Sheet;
        base.OnSpawn();
        Control = new();
        animation = new();
        horizontal = new();
        vertical = new();
        Array.Clear(claimed);
        pending = Attack.None;
        latch = Contacts.None;
        chargePalette = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Control.RoundBounds
        ? new(Vector.NULL_VECTOR, (-15, -13), (15, 13))
        : new(Vector.NULL_VECTOR, (-16, -20), (16, 18));
    protected override Box GetCollisionBox() => GetHitbox();

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Armored Armadillo",
        GetType().FullName, "Common", channelIndex: command == 0x0C ? 0 : null);

    protected override void OnX1DefeatBody(bool holding, bool submit)
    {
        // $83:B908 resumes the script when $84:A745 clears $1F15.
        if (holding || Control.State != Phase.Defeated) return;
        animation.Advance(0xAF0000, ArmadilloAtlas.Read);
        if (!submit) return;
        SetCurrentAnimationByName("Body", Pose);
        Animating = false;
    }

    protected override void OnThink()
    {
        horizontal.Advance();
        vertical.Advance();
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (!Exploding)
            {
                if (Fortress && Consts.ENABLE_OST) X1FortressMusicReturn.Start(0x1C);
                KillOnNextFrame();
            }
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true } || player.Dying || Fortress && Engine.Boss != this) return;
        var before = Control.State;
        bool cleared = before == Phase.Admission && !Fortress && Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(3) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 3));
        var input = new ArmoredArmadilloInput(Origin.X.Floor(), Origin.Y.Floor(), player.Origin.X.Floor(),
            OddGameplayTick: (Engine.FrameCounter & 1) != 0, ClearedStage: cleared, Refight: Fortress,
            FreeShotSlots: before is Phase.Volley or Phase.Counter ? ArmadilloShot.Available : 0) { Frame = this };
        Weapon candidate = null;
        if (!Control.ArmorLost && before is Phase.Wait or Phase.Volley)
        {
            candidate = Threat();
            if (candidate != null)
                input = input with { Threat = Distance(candidate) };
        }
        int hp = Control.Health, selector = Control.Selector;
        bool ball = Control.Ball;
        var result = Control.Step(input);
        if (Control.State == Phase.Retired)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (before == Phase.Admission)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            vertical.Begin(60, 3, 1);
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x2E);
        }
        if (Control.State == Phase.Delay) return;
        if (result.ClaimedThreat && Array.FindIndex(claimed, c => c?.Target is not { Alive: true }) is int slot && slot >= 0)
            claimed[slot] = Engine.Entities.GetReferenceTo(candidate);
        if (before == Phase.Delay)
        {
            foreach (var delta in new Vector[] { (-8, 0), (8, 0), (8, 8), (-8, 8) })
                ArmadilloFragment.BreakRock(Origin + delta);
        }
        if (before == Phase.Rebound && Control.State == Phase.Settle) vertical.Begin(8, 3, 1);
        if (before == Phase.CounterStart) PlayCue(0x4E);
        if (result.ShedArmor) ArmadilloFragment.Shed(this);
        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.Health > hp)
        {
            HealthHUD.Visible = true;
            PlayCue(0x0C);
        }
        if (before == Phase.Ready && Control.State == Phase.Jump)
        {
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1E);
            OnStartBattle();
        }

        Direction = Control.Facing > 0 ? Direction.RIGHT : Direction.LEFT;
        Velocity = Offset(Control.VelocityX, -Control.VelocityY);
        // $83:B818 and the following WaitStart both request idle, even
        // if the previous visit already chose the same selector.
        bool restart = selector != Control.Selector || ball != Control.Ball || before is Phase.Delay or Phase.WaitStart;
        if (restart)
            animation.Set(Control.Ball ? ArmadilloAtlas.BallScripts : ArmadilloAtlas.Scripts, Control.Selector, ArmadilloAtlas.Read);
        else if (before is not (Phase.Ready or Phase.CounterRecovery or Phase.Wait or Phase.WaitGuard or Phase.VolleyGuard)
            && !(before == Phase.Fill && Control.PoseAge == 60 && (animation.Flags & 128) != 0))
            animation.Advance(0xAF0000, ArmadilloAtlas.Read);
        if (Control.State == Phase.Counter) chargePalette = (byte)(animation.Flags & 3);
        if (before == Phase.ShockHold && animation.Remaining == 3 && (animation.Flags & 128) == 0)
            PlayCue(0x47);
        Visible = true;
        SetCurrentAnimationByName(Control.Ball ? "Ball" : "Body", Pose);
        Animating = false;
        PaletteName = Control.Ball ? Fortress ? ArmadilloAtlas.Rematch : ArmadilloAtlas.Ball :
            Control.State == Phase.Counter ? ArmadilloAtlas.Flash(chargePalette) :
            (Control.Invulnerability & 4) != 0 && Control.State is not (Phase.ShockFall or Phase.ShockHold or Phase.ShockSlide)
                ? "flashingPalette" : ArmadilloAtlas.Sheet;
        if (Control.Health < hp) PlayCue(0x13);
        if (Control.State == Phase.Defeated)
        {
            ArmadilloShot.Clear();
            Die();
            return;
        }
        if (before >= Phase.Jump)
        {
            ContactDamage = 6;
            var target = player.MountedVehicle ?? player;
            if (!player.NoClip && IntersectsHitboxes(target)) Hurt(target, ContactDamage);
        }
    }

    internal static Vector Offset(int x, int y) =>
        new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));

    byte IArmadilloFrame.Draw() => (byte)Engine.RNG.NextValue();

    Contacts IArmadilloFrame.Move(in ArmoredArmadilloResult step)
    {
        var old = Origin;
        var next = old + Offset(step.MoveX, -step.MoveY);
        if (!step.ProbeTerrain)
        {
            PlaceWithoutCollision(next);
            return latch;
        }
        var shape = Control.RoundBounds ? new X1TerrainCollider(0, 0, 15, 13, 5) : new X1TerrainCollider(0, -1, 16, 19, 5);
        var terrain = X1EnemyTerrain.Resolve(next, (ushort)old.X.Floor(), (ushort)old.Y.Floor(),
            (short)step.MoveY, 0, Control.State is Phase.Roll or Phase.Land ? (byte)0 : (byte)255,
            Control.Facing > 0, shape, p => (byte)(Engine.World.ForegroundLayout.GetMapFrom(
                new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE));
        PlaceWithoutCollision(terrain.Origin);
        latch = (Contacts)((terrain.Contact & 12) >> 1);
        if ((terrain.Contact & 3) != 0) latch |= Contacts.Wall;
        return latch;
    }

    void IArmadilloFrame.ImpactCue() => PlayCue(0x48);

    void IArmadilloFrame.Impact(int dx, int dy) => ArmadilloFragment.BreakRock(Origin + (dx, dy));

    void IArmadilloFrame.Shake(bool vertical, byte ticks) =>
        (vertical ? this.vertical : horizontal).Begin(ticks, 3, 1);

    private ArmoredArmadilloThreat Distance(Weapon weapon) =>
        new(weapon.Hitbox.Center.X.Floor() - Origin.X.Floor(), weapon.Origin.Y.Floor() - Origin.Y.Floor());

    private Weapon Threat()
    {
        foreach (var entity in Engine.Entities)
            if (entity is Weapon { Alive: true, MarkedToRemove: false } shot && shot.Shooter == Engine.Player &&
                shot.Damage > 0 && !claimed.Any(c => c?.Target == shot) && Distance(shot).InRange)
                return shot;
        return null;
    }

    ArmoredArmadilloInput IArmadilloFrame.CheckWeapons(in ArmoredArmadilloInput input, in ArmoredArmadilloResult step)
    {
        Direction = Control.Facing > 0 ? Direction.RIGHT : Direction.LEFT;
        if (step.Fired)
        {
            ArmadilloShot.Fire(this, step);
            PlayCue(step.Radial ? (byte)2 : (byte)0x33);
        }
        HitResponse = HitResponse.ACCEPT;
        if (pending == Attack.None && !Engine.Player.Dying) CheckOriginalWeapons(stopAfterContact: true);
        var result = input with { Weapon = pending, OtherDamage = pendingDamage, HitFromRight = fromRight };
        pending = Attack.None;
        return result;
    }

    internal static ReadOnlySpan<byte> ExposedDamage =>
        [1,1,1,1,32,2,2,1,1,1,0,0,3,1,1,1,2,2,2,2,2,6,2,2,1,1,1,127,1,1];

    private static int Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < 30 } native ? native.NativeWeaponIndex : -1;

    internal static Attack Classify(int column) => column switch
    {
        >= 1 and <= 3 => Attack.Buster,
        12 => Attack.ElectricSpark,
        21 => Attack.ChargedElectricSpark,
        27 or 28 => Attack.Piercing,
        _ => Attack.Other
    };

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Exploding || IgnoreShots || Control.State < Phase.Jump || pending != Attack.None) return false;
        // A charged buster from another profile has no X1 damage
        // column. Only translate the guard response, not exposed damage.
        var kind = Control.Deflects && attacker is BusterWeapon
            { BusterKind: PlayerWeaponKind.SemiCharged or PlayerWeaponKind.Charged }
            ? Attack.Buster : Classify(Column(attacker));
        if (Control.Deflects && kind != Attack.Piercing)
        {
            pending = kind;
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                if (weapon is BusterWeapon { WeaponGame: OriginalGame.X1 } buster)
                    buster.ReflectFrom(this);
                else
                    weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        if (Control.Invulnerability > 0)
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Column(attacker) is >= 0 and var column
            ? Control.Deflects && column == 28 ? 16 : ExposedDamage[column]
            : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        pending = Classify(Column(attacker));
        pendingDamage = Control.Health - Health.Floor();
        fromRight = attacker.Velocity.X < 0 || attacker.Velocity.X == 0 && attacker.Origin.X >= Origin.X;
    }

    protected override bool OnBreak() => false;

    protected override void OnDeath()
    {
        ArmadilloShot.Clear();
        base.OnDeath();
    }
}
