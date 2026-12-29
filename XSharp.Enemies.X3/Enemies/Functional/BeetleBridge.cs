using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $07:E322. The bridge owner waits for a request from each section.</summary>
public sealed class BeetleBridge : Enemy, IX3WeaponTarget
{
    private enum Phase { Start, Wait, Next, Release }
    private Phase phase;
    private int offset;
    private byte remaining;
    public byte SectionCount { get; set; }

    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    bool IX3WeaponTarget.ActiveForTargeting => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    [Precache]
    internal static void Precache() => Engine.CallPrecacheAction<BeetleBridgeSection>();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Visible = Animating = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = offset = 0;
        remaining = SectionCount;
        phase = Phase.Start;
    }

    internal void RequestSection()
    {
        if (phase == Phase.Wait) phase = Phase.Next;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (phase == Phase.Wait) return;
        if (phase == Phase.Release)
        {
            Unplace();
            Kill();
            return;
        }
        if (phase == Phase.Next && remaining == 0)
        {
            phase = Phase.Release;
            return;
        }

        // A failed $02:D8DE consumes the request but leaves offset and count
        // unchanged. No timer retries it when another projectile dies.
        phase = Phase.Wait;
        if (!X3ProjectileSlots.TryCreate(PixelOrigin + (offset, -1), out BeetleBridgeSection part)) return;
        part.Owner = Engine.Entities.GetReferenceTo(this);
        part.First = remaining == SectionCount;
        part.Last = remaining == 1;
        part.Spawn();
        offset += 32;
        remaining = unchecked((byte)(remaining - 1));
    }
}

/// <summary>$05:CC42. A supporting block uses an enemy projectile record until the release pass.</summary>
public sealed class BeetleBridgeSection : Enemy, INativeProjectileContact, IX3WeaponTarget, IPlayerSolidContactSource
{
    private enum Phase { Start, WaitForPlayer, Delay, Fall, Release }
    private Phase phase;
    private int countdown, startY;
    private bool patched;
    private Direction contact;
    internal EntityReference<BeetleBridge> Owner { get; set; }
    internal bool First { get; set; }
    internal bool Last { get; set; }

    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x10;
    public bool ExcludeFromShieldScan => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override byte? OriginalObjectPalette => 6;
    public override byte? OriginalObjectPriority => 2;
    protected override byte? OriginalObjectQueue => 4;
    protected override bool AutomaticallyRetireOffscreen => false;
    bool IX3WeaponTarget.ActiveForTargeting => false;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -100 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-16, -32, 32, 64);
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? new(contact) : default;

    [Precache]
    internal static void Precache() =>
        Engine.PrecacheObjectBank("Objects/X3/BeetleBridge.bin", [nameof(BeetleBridge)], 32, 1, 0, 0, 64, 1, 64,
            typeof(BeetleBridgeSection).Assembly);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SpriteSheetName = PaletteName = nameof(BeetleBridge);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        Layer = 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Visible = Animating = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Velocity = Vector.NULL_VECTOR;
        SetCurrentAnimationByName("Original", 0);
        contact = Direction.NONE;
        patched = false;
        phase = Phase.Start;
    }

    protected override void OnThink()
    {
        base.OnThink();
        switch (phase)
        {
            case Phase.Start:
                startY = Origin.Y.Floor();
                countdown = 48;
                phase = First ? Phase.WaitForPlayer : Phase.Delay;
                return;
            case Phase.WaitForPlayer:
                if (Engine.Player is { } player && unchecked((short)(Origin.X.Floor() - player.Origin.X.Floor())) < 0)
                    BeginFall();
                break;
            case Phase.Delay:
                if (--countdown == 0) BeginFall();
                break;
            case Phase.Fall:
                Visible = X3ProjectileSlots.InDrawWindow(Origin);
                if (!patched)
                {
                    Patch();
                    patched = true;
                }
                if (unchecked((short)(Origin.Y.Floor() - startY - 80)) >= 0)
                    phase = Phase.Release;
                break;
            case Phase.Release:
                contact = Direction.NONE;
                Kill();
                return;
        }

        // $05:CCB1 tests the solid even before its first visible submission.
        // Both endpoints of a supported pair receive the integer displacement.
        var armor = FindArmor();
        bool ride = TestPlayer();
        if (armor != null) ride |= TestArmor(armor);
        if (phase is not (Phase.Fall or Phase.Release)) return;
        var previous = PixelOrigin;
        Velocity += (0, 0.25);
        Origin += Velocity;
        if (!ride) return;
        Vector offset = PixelOrigin - previous;
        if (Engine.Player is { Alive: true, MarkedToRemove: false } pilot) pilot.Origin += offset;
        if (armor != null) armor.Origin += offset;
    }

    private void BeginFall()
    {
        if (Owner?.Target is { Alive: true, MarkedToRemove: false } owner)
            owner.RequestSection();
        phase = Phase.Fall;
    }

    private bool TestPlayer()
    {
        contact = Direction.NONE;
        if (Engine.Player is not { Alive: true, Dying: false, MarkedToRemove: false, NoClip: false,
            IsCaptured: false, MountedVehicle: null, CheckCollisionWithSolidSprites: true, PlayerSpawning: false } player ||
            player.Health <= 0) return false;

        var step = ResolveContact(player, player.Hitbox);
        contact = X3EnemyContact.BlockingSide(step.PlayerFlags);
        if (step.DeltaX != 0 || step.DeltaY != 0)
            player.Origin += (step.DeltaX, step.DeltaY);
        return step.Rider;
    }

    private static ChimeraRideArmor FindArmor()
    {
        foreach (var actor in Engine.Entities)
            if (actor is ChimeraRideArmor { Alive: true, MarkedToRemove: false, NoClip: false,
                CheckCollisionWithSolidSprites: true, Phase: not (ChimeraState.Suspended or ChimeraState.Exploding) } armor &&
                armor.Health > 0) return armor;
        return null;
    }

    private bool TestArmor(ChimeraRideArmor armor)
    {
        // $04:BF72 temporarily advances the contact descriptor by five bytes.
        var step = ResolveContact(armor, armor.CollisionBox);
        if (step.PlayerFlags != 0)
            armor.ApplySolidContact(this, X3EnemyContact.BlockingSide(step.PlayerFlags), step.DeltaX, step.DeltaY);
        return step.Rider;
    }

    private X3CapsuleCollisionControl.Resolution ResolveContact(Sprite target, Box box) =>
        X3CapsuleCollisionControl.Resolve(X3EnemyContact.Intersect(this, new(0, 0, 16, 32), target, box),
            suppressCrush: true);

    private void Patch()
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 3) return;
        var layout = Engine.World.ForegroundLayout;
        var start = PixelOrigin + (-8, -24) + Consts.WORLD_OFFSET;
        for (int x = 0; x < 2; x++)
        {
            // The first and last runs share both map pointers.
            int map = First || Last ? x == 0 ? 0x1D6 : 0x1D1 : 0x1D2;
            var replacement = Engine.ResolveLevelMap("ForegroundTilemap", map);
            for (int y = 0; y < 4; y++)
            {
                var point = start + (16 * x, 16 * y);
                if (layout.GetSceneFrom(point) != null) layout.SetMapLocal(point, replacement);
            }
        }
    }
}
