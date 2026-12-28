using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $3D:F884..FCE9. Room events enter from below the camera.</summary>
public sealed class Hotareeca : ContentEnemy, IPlayerControlSource, IStageMusicEffect, IX3RoomDefeatSource, IX3RoomDoorLock
{
    // $3D:F90F
    public override bool IgnoresTriadThunderField => true;

    public static EnemyDefinition Data { get; } = new(typeof(Hotareeca),
        new(EnemyMotion.Swim, EnemyAttack.Aimed, Health: 32, Damage: 2), nativeAnimation: true);

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => entry != Entry.Rising && defeatTick == 0;
    private enum Entry { WaitingForRoom, SetUp, Rising, Ready }
    private Entry entry;
    // $3D:F8D6 waits on $0040. The stage 04/$0C loader yields eight
    // times for resource $15 and three for its $400/$400/$140 scatter.
    private const int RoomLoadVisits = 8 + 3;
    [XSharp.Serialization.NamedSnapshotOnly] private int loadVisits;
    [XSharp.Serialization.NamedSnapshotOnly] private bool ownsRoom;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<Player> entryPlayer;
    [XSharp.Serialization.NamedSnapshotOnly] private X3PlayerWaitControl entryWait;
    bool IX3RoomDoorLock.BlocksRoomDoor => ownsRoom;
    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 4;
    protected override byte? OriginalObjectQueue => 6;
    private int defeatTick, nextBurst;
    [XSharp.Serialization.NamedSnapshotOnly] private X3RoomDefeat roomDefeat = new();
    int? IX3RoomDefeatSource.DefeatPaletteTick => X3RoomDefeat.PaletteTick(defeatTick);
    float IStageMusicEffect.StageMusicGain => roomDefeat.MusicGain;
    void IStageMusicEffect.AdvanceAudioFrame() => roomDefeat.AdvanceAudioFrame();
    public bool ControlsPlayer(Player player) => roomDefeat.ControlsPlayer(player) ||
        entryWait?.Active == true && entryPlayer?.Target == player &&
        player is { Alive: true, Dying: false, IsCaptured: false, CrossingBossDoor: false };

    public PlayerControlFrame AdvancePlayerControl(Player player) => roomDefeat.ControlsPlayer(player)
        ? roomDefeat.AdvancePlayerControl(player) : entryWait.AdvancePlayer(player);

    private void EndEntry(bool cancel)
    {
        entryPlayer?.Target?.ReleaseSceneInput(this);
        if (cancel) entryWait?.Cancel();
        else entryWait?.RequestRelease();
    }

    protected override void OnDeath()
    {
        ownsRoom = false;
        EndEntry(cancel: true);
        roomDefeat.Release(this);
        base.OnDeath();
    }

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => elapsed;

    private enum SwimPhase { Rising, FallStart, Falling, RiseStart, Hover, ChangeDepth, Resume }

    private SwimPhase phase;
    private int elapsed, ready, depthOrigin, movementTimer, horizontal, vertical;
    private int attackTimer, fired, animationTick, hurtTimer, hurtFrame;
    private bool turning, lowerBand, firing, homing, swimmingRight;
    private List<EntityReference<HotareecaProjectile>> projectiles = [];

    // $3F:AF8B selectors 01/02, four updates per pose. Pose zero carries the turn marker.
    private static ReadOnlySpan<int> RightFrames => [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 21, 23];
    private static ReadOnlySpan<int> LeftFrames => [0, 23, 21, 9, 8, 7, 6, 5, 4, 3, 2, 1];

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        // $3D:FC9C keeps the assembly but adds two to $39 for both modes.
        // OBJ 5 follows the body row ($0C:E5C8) at $0C:E5E8.
        ReadOnlySpan<ushort> words = [
            0x4A0D, 0x7BBD, 0x6B39, 0x5AB5, 0x4A31, 0x39AD, 0x2929, 0x1CC5,
            0x22FE, 0x1A39, 0x1174, 0x0CAF, 0x7F45, 0x69E2, 0x4103, 0x18A6 ];
        var shots = new Color[16];
        for (int i = 1; i < words.Length; i++)
        {
            int word = words[i];
            shots[i] = new Color((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3, 255);
        }
        Engine.PrecachePalette(HotareecaProjectile.ShotPalette, shots);
        Engine.CallPrecacheAction<HotareecaProjectile>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        Layer = 1;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        AttachLegacyAnimation();
        InitializeBody();
    }

    private bool AttachLegacyAnimation() =>
        X3LegacyAnimation.Attach(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    private void InitializeBody()
    {
        (projectiles ??= []).Clear();
        elapsed = fired = animationTick = hurtTimer = 0;
        firing = turning = lowerBand = swimmingRight = false;
        homing = true;
        ready = attackTimer = 30;
        movementTimer = 127;
        defeatTick = 0;
        // The exported stage 04 event at $0580 stops at $0570. Other maps
        // do not necessarily have its object-set trigger or a locked room.
        bool room = Engine.CurrentLevelPackage is { Game: OriginalGame.X3, Stage: 4, NativeControllersEnabled: true } level &&
            level.Entries["level.json"].TryGetProperty("sourceSha1", out var source) &&
            string.Equals(source.GetString(), Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase);
        entry = room ? Entry.WaitingForRoom : Entry.Ready;
        loadVisits = 0;
        ownsRoom = false;
        entryPlayer = null;
        entryWait = null;
        Visible = !room;
        CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        depthOrigin = Origin.Y.Floor() - (room ? 16 : 0);
        phase = SwimPhase.Rising;
        horizontal = -192;
        vertical = 192;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        ShowBody();
    }

    // $06:C8D6 and $06:C8E0 both have a narrow contact box followed by a terrain box.
    protected override Box GetHitbox() => new(-18, -48, 36, 72);
    protected override Box GetCollisionBox() => new(-40, -48, 80, 80);

    private void EnterRoom()
    {
        switch (entry)
        {
            case Entry.WaitingForRoom:
                // $3D:F8A2 sets the room bit independently of wait admission.
                if (Engine.ObjectTile != 8 || Engine.Player is { CrossingBossDoor: true }) return;
                ownsRoom = true;
                if (Engine.Player is { } player && player.TryLockSceneInput(this))
                {
                    entryPlayer = Engine.Entities.GetReferenceTo(player);
                    entryWait = new();
                }
                var set = Engine.CurrentResourceState with { ObjectTile = 12 };
                if (Engine.CurrentLevelPackage?.AvailableResourceStates.Contains(set) == true)
                    Engine.ObjectTile = 12;
                // The pinned package precaches the actor sheet separately. Its
                // map catalogue may omit this actor-only selector.
                loadVisits = RoomLoadVisits;
                entry = Entry.SetUp;
                break;
            case Entry.SetUp:
                if (loadVisits > 0)
                {
                    loadVisits--;
                    return;
                }
                Origin = Engine.Camera.LeftTop.RoundToFloor() + (128, 256);
                Velocity = (0, -2);
                entry = Entry.Rising;
                break;
            case Entry.Rising:
                Visible = X3ProjectileSlots.InDrawWindow(Origin);
                Origin += Velocity;
                // Custom maps may not be aligned to an even camera scanline.
                if (Origin.Y > depthOrigin) return;
                Origin = new Vector(Origin.X, depthOrigin);
                // $3D:F939 prepares the velocity and requests release. The
                // countdown still delays the first integration by 31 visits.
                StoreVelocity();
                EndEntry(cancel: false);
                entry = Entry.Ready;
                break;
        }
    }

    private void ShowBody()
    {
        int frame = hurtTimer > 0 ? hurtFrame : (swimmingRight ? RightFrames : LeftFrames)[animationTick / 4];
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void UpdateController()
    {
        if (elapsed == 0 && AttachLegacyAnimation())
            InitializeBody();

        elapsed++;
        if (defeatTick != 0)
        {
            AdvanceDefeat();
            return;
        }
        if (entry != Entry.Ready)
        {
            EnterRoom();
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (ready >= 0)
        {
            if (--ready < 0)
            {
                StoreVelocity();
                HitResponse = HitResponse.ACCEPT;
                CheckTouchingEntities = true;
            }
            return;
        }

        if (turning)
        {
            Bob();
            if (animationTick < 4 && hurtTimer == 0)
            {
                turning = false;
                swimmingRight = horizontal >= 0;
                animationTick = 0;
            }
        }
        else
            Swim();

        movementTimer--;
        StoreVelocity();
        UpdateVolley();
        bool alreadyHurt = hurtTimer > 0;
        if (Visible && OwnsWeaponCollisionPass) CheckFirstX3Weapon();
        if (defeatTick != 0 || MarkedToRemove) return;
        if (alreadyHurt)
        {
            if (--hurtTimer == 0)
            {
                swimmingRight = horizontal >= 0;
                animationTick = 0;
            }
        }
        else if (hurtTimer == 0)
            animationTick = (animationTick + 1) % 48;
        ShowBody();
        if (Visible) X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    private void StoreVelocity()
    {
        Velocity = new Vector(FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-vertical));
    }

    // The source moves before adjusting the stored velocity. Hold and turn updates skip this sweep.
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    private void Swim()
    {
        var terrain = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, Origin, Origin + Velocity,
            GetCollisionBox(), 0, risingOnEqualY: Velocity.Y < 0, floorLookahead: 0);
        if ((terrain.Flags & 3) != 0)
        {
            // The vertical pass still runs after a side correction.
            Origin = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, new Vector(terrain.Position.X, Origin.Y),
                terrain.Position, GetCollisionBox(), 0, risingOnEqualY: Velocity.Y < 0, floorLookahead: 0).Position;
            horizontal = -horizontal;
            turning = true;
            return;
        }

        Origin = terrain.Position;
        if (movementTimer < 0)
        {
            horizontal = vertical = 0;
            movementTimer = 60;
            phase = SwimPhase.Hover;
        }

        // $06:C8FA..C907. Thresholds are relative to the room's original $70 entry line.
        int depth = Origin.Y.Floor() - depthOrigin;
        int center = lowerBand ? 16 : 0;
        switch (phase)
        {
            case SwimPhase.Rising:
                if (depth <= center - 8)
                {
                    vertical = -vertical;
                    phase = SwimPhase.FallStart;
                }
                else if (vertical >= 64)
                    vertical -= 16;
                break;
            case SwimPhase.FallStart:
                if (depth > center)
                    phase = SwimPhase.Falling;
                else if (vertical >= -192)
                    vertical -= 16;
                break;
            case SwimPhase.Falling:
                if (depth > center + 8)
                {
                    vertical = -vertical;
                    phase = SwimPhase.RiseStart;
                }
                else if (vertical < -64)
                    vertical += 16;
                break;
            case SwimPhase.RiseStart:
                if (depth <= center)
                    phase = SwimPhase.Rising;
                else if (vertical < 192)
                    vertical += 16;
                break;
            case SwimPhase.Hover:
                Bob();
                if (movementTimer == 0)
                {
                    movementTimer = 127;
                    vertical = lowerBand ? 192 : -192;
                    phase = SwimPhase.ChangeDepth;
                }
                break;
            case SwimPhase.ChangeDepth:
                if (lowerBand ? depth < 0 : depth >= 16)
                {
                    vertical = 0;
                    movementTimer = 1;
                    phase = SwimPhase.Resume;
                }
                break;
            case SwimPhase.Resume:
                if (movementTimer == 0)
                {
                    lowerBand = !lowerBand;
                    movementTimer = 127;
                    phase = SwimPhase.Rising;
                    horizontal = Aim(Origin, Engine.Player?.Origin ?? Origin) < 16 ? 192 : -192;
                    vertical = 192;
                    turning = true;
                }
                break;
        }
    }

    private void Bob()
    {
        // $06:C908. Every fourth entry shifts Y by one pixel, sign alternating each half cycle.
        if ((movementTimer & 3) == 3)
            Origin += (0, (movementTimer & 16) == 0 ? 1 : -1);
    }

    private void UpdateVolley()
    {
        // $3D:FB62..FBA0. An existing volley blocks the next windup, never the current burst.
        if (!firing)
        {
            projectiles.RemoveAll(r => r.Target is null or { MarkedToRemove: true });
            if (projectiles.Count != 0 || --attackTimer != 0)
                return;
            attackTimer = 30;
            firing = true;
            fired = 0;
            return;
        }
        if (fired == (homing ? 3 : 6))
        {
            firing = false;
            homing = !homing;
            attackTimer = 30;
            return;
        }
        if (--attackTimer != 0)
            return;
        Fire(Engine.Player?.Origin ?? Origin);
        attackTimer = 30;
    }

    protected override void Fire(Vector target)
    {
        // $3D:FC75 increments the burst index only for an allocated slot.
        if (!X3ProjectileSlots.TryCreate(Origin + (0, -56), out HotareecaProjectile shot)) return;
        shot.Owner = Engine.Entities.GetReferenceTo(this);
        shot.Homing = homing;
        ReadOnlySpan<int> spread = [512, 384, 256, -256, -384, -512];
        shot.LaunchVelocity = new Vector(FixedSingle.FromSubpixels(homing ? 0 : spread[fired]), -2);
        shot.Spawn();
        projectiles.Add(Engine.Entities.GetReferenceTo(shot));
        fired++;
    }

    private static int Reaction(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
        { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: var column }
        && column < X3EnemyDamageData.Receiver1A.Length ? X3EnemyDamageData.Receiver1A[column] : -1;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        Reaction(attacker, damage) switch
        {
            -1 => base.GetWeaponDamage(attacker, damage),
            0x80 => 0,
            var value => value
        };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots) return false;
        int reaction = Reaction(attacker, damage);
        if (reaction is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (reaction == 0x80 && attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    private void SignalDefeat()
    {
        // $3D:F9E4 writes room state 04. Keep this signal beyond owner removal
        // without treating an ordinary despawn as a defeated encounter.
        foreach (var reference in projectiles)
            if (reference.Target is { MarkedToRemove: false } shot && shot.Owner?.Target == this)
                shot.OwnerDefeated = true;
    }

    protected override void OnBroke()
    {
        SignalDefeat();
        base.OnBroke();
    }

    protected override bool OnBreak() => defeatTick <= 0 && base.OnBreak();

    protected override void OnExplode()
    {
        if (defeatTick == 0) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (defeatTick == 0) base.DropItems();
        else X3WeaponDrops.Roll(Engine, Origin, 1);
    }

    // $3D:FBAC overrides the common delay with 30. $3F:E1C9 then
    // synchronizes with the normal room palette task ($00:96F6).
    private void AdvanceDefeat()
    {
        // $02:E0F6 increments the selector on completion. Only the next
        // dispatch enters $3D:FBC1 to roll the drop and retire the body.
        if (defeatTick < 0)
        {
            // $3D:FBC1 indexes the stage track table at $06:890B.
            ownsRoom = false;
            roomDefeat.Release(this, 0x16);
            Break();
            return;
        }

        // $3D:F911 installs $39 in both attribute bytes. The directional
        // hurt scripts change the image but leave the $40 flip bit clear.
        roomDefeat.Update(this, defeatTick);
        EmitX3RoomDefeatSmoke(X3RoomDefeat.Schedule, defeatTick, driftRight: true);
        var state = X3RoomDefeat.Advance(ref defeatTick, ref nextBurst, out int radius);
        if (radius > 0) EmitX3RoomDestructionBurst(1 - radius, 2 * radius - 1);
        if (state == X3RoomDefeat.Step.Hide)
        {
            Visible = false;
            PlayNativeSound(0x29, "Room defeat");
        }
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (Health <= 0 && damage > 0)
        {
            SignalDefeat();
            CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
            Velocity = Vector.NULL_VECTOR;
            hurtFrame = Aim(Origin, Engine.Player?.Origin ?? Origin) < 16 ? 10 : 11;
            hurtTimer = defeatTick = nextBurst = 1;
            ShowBody();
            return;
        }
        if (damage > 0 && hurtTimer == 0)
        {
            hurtFrame = Aim(Origin, Engine.Player?.Origin ?? Origin) < 16 ? 10 : 11;
            hurtTimer = 10;
            ShowBody();
        }
    }

    // X3 $04:D308 and $06:B42C share the integer ratio reduction with NativeAim32.
    internal static int Aim(Vector source, Vector target) =>
        NativeAim32.Select(unchecked((ushort) source.X.Floor()), unchecked((ushort) source.Y.Floor()),
            unchecked((ushort) target.X.Floor()), unchecked((ushort) target.Y.Floor()), static i => Octants[i]);

    private static ReadOnlySpan<byte> Octants =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];
}
