using System.Linq;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Levels;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Serialization;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:F1AD. Stage entrance and stationary guard with two separately recalled maces.</summary>
public sealed class HammaHamma : ContentEnemy, IPlayerControlSource, ICameraShakeSource, IX3DrillReceiver
{
    public static EnemyDefinition Data { get; } = new(typeof(HammaHamma),
        new(EnemyMotion.Stationary, EnemyAttack.Returning, EnemyDefense.FrontalShield,
            Health: 31, Damage: 3, Speed: 0, Range: 176, Period: 112, Active: 48, ShotSpeed: 4),
        nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new
        {
            Origin = origin, ScriptedEntrance = (variant & 1) != 0, BreaksFloorOnDefeat = variant == 2
        }
    };
    public override EnemyDefinition Definition => Data;
    public bool ScriptedEntrance { get; set; }
    [field: NamedSnapshotOnly] public bool BreaksFloorOnDefeat { get; set; }
    private static readonly EnemyProfile FloorGuard = Data.Profile with { Defense = EnemyDefense.Normal };
    [field: NamedSnapshotOnly] public int DrillTicks { get; private set; }
    [XSharp.Serialization.NotSerializable] private bool upperRegion;
    [XSharp.Serialization.NotSerializable] private bool nativeResponse;
    protected override EnemyProfile SelectProfile() => BreaksFloorOnDefeat || nativeResponse ? FloorGuard : Data.Profile;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    public override bool IgnoresTriadThunderField => inheritedFlag;
    protected override byte? OriginalObjectQueue => 8;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    protected override bool AutomaticallyRetireOffscreen =>
        !ScriptedEntrance && !BreaksFloorOnDefeat && (!Engine.UseOriginalObjectSlots || Engine.Player == null);

    private enum Phase
    {
        AwaitDrop, Dropping, BreakFloor, Guard, Wake, Raise, Ready, Windup,
        LaunchFirst, LaunchSecond, RecallFirst, RecallSecond, Recover, Shattering
    }
    private Phase phase;
    private int age, poseTicks, wait;
    private EntityReference<HammaHammaMace> first, second;

    [NamedSnapshotOnly] private SteppedShakeControl shake = new();
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);
    [NamedSnapshotOnly] private Phase heldPose;
    [NamedSnapshotOnly] private int loopPeriod;
    [NamedSnapshotOnly] private bool inheritedFlag;
    [NamedSnapshotOnly] private X3PlayerApproachControl approach;
    [NamedSnapshotOnly] private EntityReference<X3CameraBoundsController> sceneCamera;
    [NamedSnapshotOnly] private Box previousBounds;

    [Precache]
    internal static void Precache()
    {
        // Resolve the independent stage bank before registering the owner palette.
        // A failed load can then retry in this same engine.
        Engine.CallPrecacheAction<X3CrawfishFloorFragment>();
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<HammaHammaFragment>();
        Engine.CallPrecacheAction<HammaHammaMace>();
        Engine.CallPrecacheAction<HammaHammaLink>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        first = second = null;
        DrillTicks = 0;
        nativeResponse = upperRegion = false;
        age = 0;
        shake = new();
        // $07:F207 uses the no-draw priority and disables weapon contact until release.
        KillOnOffscreen = !ScriptedEntrance && !BreaksFloorOnDefeat;
        inheritedFlag = ScriptedEntrance && InheritedX3TerrainFlag();
        Enter(ScriptedEntrance ? Phase.AwaitDrop : Phase.Guard, ScriptedEntrance ? 144 : 0);
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
        DrawPose();
        if (ScriptedEntrance)
        {
            Visible = false;
            Invincible = true;
            CheckTouchingEntities = false;
        }
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!ScriptedEntrance || Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 6) return;

        // $07:F21E..F22A. A mounted pilot is driven by the chassis instead.
        approach = new();
        approach.Begin(Engine, this, 0x520);
        var camera = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault(c => !c.MarkedToRemove);
        if (camera != null && camera.TrySetSceneBounds(EntranceBounds(false), out previousBounds))
            sceneCamera = Engine.Entities.GetReferenceTo(camera);
    }

    // $07:F692 pins the destination. $F6A9 opens the vertical range to $0660.
    private static Box EntranceBounds(bool falling) =>
        new(0x500, 0x300, Engine.Camera.Width, Engine.Camera.Height + (falling ? 0x360 : 0));

    public bool ControlsPlayer(Player player) => approach?.Controls(player) == true;
    public PlayerControlFrame AdvancePlayerControl(Player player) => approach.Advance(player);

    protected override void OnDeath()
    {
        approach?.End(this, cancelled: true);
        sceneCamera?.Target?.TrySetSceneBounds(previousBounds, out _);
        sceneCamera = null;
        approach = null;
        base.OnDeath();
    }

    // $06:C3B9 and $06:C3C3. Direction mirrors the second box about
    // the origin. Its center is eight pixels toward the facing side.
    protected override Box GetHitbox() => upperRegion
        ? new Box(-22, -31, 28, 14)
        : new Box(-17, -16, 34, 32);

    private bool Armored => upperRegion || phase is Phase.Dropping or Phase.BreakFloor;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (Armored && X3EnemyDamage.TryReceiver0D(attacker, damage, out _)) return 0;
        if (BreaksFloorOnDefeat && X3EnemyDamage.TryReceiver0F(attacker, damage, out byte sturdy)) return sturdy;
        if (X3EnemyDamage.TryReceiver02(attacker, damage, out byte value)) return value;
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (DrillTicks > 0 || phase is Phase.AwaitDrop or Phase.Shattering) return false;
        if (Armored && X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect))
        {
            if (attacker is Weapon shot)
            {
                if (reflect)
                {
                    shot.ReflectionSoundGame = OriginalGame.X3;
                    shot.Reflect();
                }
                else NotifyBlockedWeapon(shot);
            }
            damage = 0;
            return false;
        }
        if (!X3EnemyDamage.TryReceiver02(attacker, damage, out _))
            return base.OnTakeDamage(attacker, ref damage);

        // The ordinary receiver is exposed on both sides. Keep the
        // authored frontal shield for attacks without a native X3 column.
        var previous = HitResponse;
        nativeResponse = true;
        RefreshProfile();
        HitResponse = HitResponse.ACCEPT;
        try { return base.OnTakeDamage(attacker, ref damage); }
        finally
        {
            nativeResponse = false;
            HitResponse = previous;
            RefreshProfile();
        }
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage > 0 && Health > 0 && X3EnemyDamage.IsDrill(attacker)) DrillTicks = 16;
    }

    protected override void OnContactDamage(Player player)
    {
        if (DrillTicks == 0) base.OnContactDamage(player);
    }

    private void ScanWeapons()
    {
        if (!OwnsWeaponCollisionPass || !Visible) return;
        CheckFirstX3Weapon();
        // $07:F27E reads the action after the controller. A lethal
        // primary contact or a fresh drill hold ends this visit.
        if (MarkedToRemove || Health <= 0 || DrillTicks > 0 ||
            phase is >= Phase.Windup and <= Phase.Recover or Phase.Shattering)
            return;
        upperRegion = true;
        try { CheckFirstX3Weapon(); }
        finally { upperRegion = false; }
    }

    protected override void DoPhysics()
    {
        // Only the fall action integrates velocity. The landing and floor
        // break actions leave the stored fall speed untouched.
    }

    private void Enter(Phase next, int delay = 0)
    {
        phase = next;
        wait = delay;
        poseTicks = 0;
    }

    private static bool Gone(EntityReference<HammaHammaMace> mace) =>
        mace?.Target is not { MarkedToRemove: false, Retiring: false } shot || (!shot.Alive && !shot.Spawning);

    protected override void UpdateController()
    {
        age++;
        shake.Advance();
        // $07:F23E runs the common hold in place of the action.
        // The visit which releases the body still returns here.
        if (DrillTicks > 0)
        {
            DrillTicks--;
            if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 64, out bool submitted))
                RetireForProximity();
            else Visible = submitted;
            return;
        }
        // $07:F581 retains this placement below the camera during the descent.
        if (ScriptedEntrance && Engine.WorldCameraLeftTop.Y.Floor() >= Origin.Y.Floor())
        {
            Kill();
            return;
        }
        var player = Engine.Player;
        int distance = player == null ? int.MaxValue : System.Math.Abs(player.Origin.X.Floor() - Origin.X.Floor());
        // $07:F553 tests both integer separations before executing the guard AI.
        if (!ScriptedEntrance && Engine.UseOriginalObjectSlots && KillOnOffscreen && player != null &&
            (distance >= 256 || System.Math.Abs(player.Origin.Y.Floor() - Origin.Y.Floor()) >= 256))
        {
            RetireForProximity();
            return;
        }
        switch (phase)
        {
            case Phase.Shattering:
                Shatter();
                return;
            case Phase.AwaitDrop:
                // $07:F434 pauses the counter while 0520 - playerX >= 2.
                if (player == null || player.Origin.X.Floor() < 0x51F || --wait != 0)
                    return;
                sceneCamera?.Target?.TrySetSceneBounds(EntranceBounds(true), out _);
                Origin += (0x5A0 - Origin.X.Floor(), 0x320 - Origin.Y.Floor());
                Velocity = (0, FixedSingle.FromSubpixels(0x580));
                Visible = true;
                Enter(Phase.Dropping);
                break;
            case Phase.Dropping:
                Drop();
                break;
            case Phase.BreakFloor:
                BreakPlatform();
                Enter(Phase.Dropping);
                break;
            case Phase.Guard:
                if (distance < 112)
                    Enter(Phase.Wake);
                break;
            case Phase.Wake when poseTicks >= 20:
                PlayNativeSound(0x31, "Hamma Hamma wake");
                Enter(Phase.Raise);
                break;
            case Phase.Raise when poseTicks >= 32:
                Enter(Phase.Ready, 48);
                break;
            case Phase.Ready:
                if (--wait == 0)
                {
                    if (distance < 176)
                        Enter(Phase.Windup);
                    else
                        wait = 1;
                }
                break;
            case Phase.Windup when poseTicks >= 7:
                if (Launch(false))
                    Enter(Phase.LaunchFirst, 48);
                else
                {
                    // $07:F3C7 does not reselect the windup on failure.
                    // $04:B94A wraps its last single-tick pose to tick zero.
                    poseTicks = 0;
                    ScanWeapons();
                    DrawPose();
                    return;
                }
                break;
            case Phase.LaunchFirst when poseTicks >= 4:
                if (Gone(first))
                    Enter(Phase.Recover);
                else if (--wait == 0)
                {
                    if (first.Target.Extended && Launch(true))
                        Enter(Phase.LaunchSecond, 48);
                    else
                        wait = 1;
                }
                break;
            case Phase.LaunchSecond when poseTicks >= 4:
                if (--wait == 0)
                {
                    if (Gone(second) || second.Target.Extended)
                    {
                        if (!Gone(first))
                            first.Target.Recall();
                        Enter(Phase.RecallFirst);
                    }
                    else
                    {
                        // $07:F5CF leaves the expired byte at zero when the
                        // second arm is delayed. DEC reaches zero again in 256 ticks.
                        wait = 256;
                    }
                }
                break;
            case Phase.RecallFirst:
                if (Gone(first))
                {
                    if (!Gone(second))
                        second.Target.Recall();
                    Enter(Phase.RecallSecond);
                }
                break;
            case Phase.RecallSecond when poseTicks >= 4:
                if (Gone(second))
                    Enter(Phase.Recover);
                break;
            case Phase.Recover when poseTicks >= 4:
                Enter(Phase.Ready, 112);
                break;
        }
        ScanWeapons();
        if (MarkedToRemove || phase == Phase.Shattering) return;
        poseTicks++;
        DrawPose();
    }

    // Keep the contact arithmetic in native pixels. Layout indexes its cells
    // relative to WORLD_OFFSET, so translate only at the map boundary.
    private static Vector MapPoint(int x, int y) => new Vector(x, y) + Consts.WORLD_OFFSET;

    private void Drop()
    {
        // $07:F47B calls the common move before terrain. $06:C3B9 and
        // $04:C17B use the bottom at +16, a four-pixel lookahead, then the
        // two corners at +/-17 if the center probe missed.
        Origin += Velocity;
        var layout = Engine.World.ForegroundLayout;
        // Unlike the even dispatch ($F1EB), $F207 retains +$2F from the
        // last enemy. $04:C188 omits the lookahead until $04:C622 clears it.
        int ahead = inheritedFlag ? 0 : 4;
        int x = Origin.X.Floor(), y = Origin.Y.Floor() + 16 + ahead;
        bool FloorAt(int column) => layout.GetMapFrom(MapPoint(column, y))?.CollisionData.IsSolidBlock() == true;
        if (!FloorAt(x) && !FloorAt(x - 17) && !FloorAt(x + 17))
            return;

        // $04:C5EB subtracts local tile Y plus one from Y+4. The subpixel
        // fraction survives this word write. The impact test is at Y+26.
        Origin += (0, ahead - 1 - (y & 15));
        inheritedFlag = false;
        shake.Begin(16, 3, 1); // $04:D599
        shake.Advance();
        if (layout.GetMapFrom(MapPoint(x, Origin.Y.Floor() + 26))?.CollisionData == CollisionData.BREAKABLE)
        {
            Enter(Phase.BreakFloor);
            return;
        }

        // $04:D169 returns input on the solid landing, leaving the new
        // camera range for the next level trigger.
        approach?.End(this);
        sceneCamera = null;
        Invincible = false;
        CheckTouchingEntities = true;
        Enter(Phase.Guard);
    }

    private void BreakPlatform()
    {
        // $06:C3DD and $06:C40F have the same offsets encoded as signed
        // byte pairs and as words. Pool pressure can admit just one group.
        System.ReadOnlySpan<(int X, int Y)> points =
        [
            (-112, 24), (-112, 40), (-104, 32), (-96, 24), (-96, 40), (-80, 32),
            (-64, 24), (-64, 40), (-48, 32), (-32, 24), (-32, 40), (-16, 32),
            (0, 24), (0, 40), (16, 24), (16, 40)
        ];
        System.ReadOnlySpan<byte> selectors = [4, 6, 5, 7, 5, 4, 6, 7, 5, 6, 4, 7, 5, 6, 7, 4];
        var center = Origin.RoundToFloor();
        foreach (var point in points)
            Engine.EmitX3SmallExplosion(center + point, nameof(HammaHamma));
        BreakFloor();
        for (int i = 0; i < points.Length; i++)
        {
            var fragment = Engine.CreateX3SmallEffect<X3CrawfishFloorFragment>(center + points[i]);
            if (fragment == null) continue;
            fragment.Selector = selectors[i];
            fragment.Spawn();
        }
    }

    private void BreakFloor()
    {
        // $07:F4B6 schedules the actual break one update after contact.
        // Stage 6 patch zero ($05:EB90) is anchored at X-120, Y+24.
        var layout = Engine.World.ForegroundLayout;
        int left = (Origin.X.Floor() - 120) & ~15;
        int top = (Origin.Y.Floor() + 24) & ~15;
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 6 || layout.GetMapByID(0xC7) == null)
        {
            layout.TryBreakMap(MapPoint(Origin.X.Floor(), top));
            return;
        }

        // Use the prepared atlas and change only the placed cells. Shared
        // templates are also used by the lower platforms that must stay intact.
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 11; col++)
            {
                int map = col switch { 0 => 0xB5 + row * 16, 10 => 0xB6 + row * 16, _ => 0 };
                Vector point = MapPoint(left + col * 16, top + row * 16);
                if (layout.GetSceneFrom(point) != null)
                    layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", map));
            }
        }
    }

    protected override bool OnBreak()
    {
        if (!BreaksFloorOnDefeat) return base.OnBreak();
        if (phase == Phase.Shattering) return wait == -2 && base.OnBreak();

        // $07:F2C1 requests action $0C. Lethal contact leaves the body in
        // place until the wait expires, including the visit decrementing to 0.
        Invincible = true;
        CheckTouchingEntities = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        // The $0C action replaces the AI, while $07:F2A8 still clocks the
        // existing $3F:9EF0 selector. A finished throw can already have
        // changed to its single-image hold on the next ordinary visit.
        heldPose = phase;
        loopPeriod = phase switch
        {
            Phase.Wake => 22,
            Phase.Raise => 48,
            Phase.Windup => 8,
            Phase.LaunchFirst or Phase.LaunchSecond or Phase.RecallSecond when poseTicks <= 4 => 6,
            Phase.Recover => 6,
            _ => 0
        };
        phase = Phase.Shattering;
        wait = 64;
        return false;
    }

    private void Shatter()
    {
        if (wait > 0)
        {
            if ((wait & 15) == 0) Engine.EmitX3FloorBurst(Origin);
            if (loopPeriod != 0)
            {
                poseTicks = (poseTicks + 1) % loopPeriod;
                DrawPose();
            }
            wait--;
            return;
        }

        // The patch requests mode 4/0. Fragments and the center explosion
        // belong to that mode's next visit, not to the last $0C dispatch.
        if (wait == -1)
        {
            wait = -2;
            Unplace();
            Break();
            return;
        }

        // $07:F60F, stage 6 patch six ($05:EC9A). Only the four placed
        // cells change. The neighbouring tiles share the same map atlas.
        var layout = Engine.World.ForegroundLayout;
        int left = (Origin.X.Floor() - 24) & ~15;
        int top = (Origin.Y.Floor() + 24) & ~15;
        if (Engine.CurrentGame == OriginalGame.X3 && Engine.CurrentStage == 6 && layout.GetMapByID(0x267) != null)
        {
            for (int col = 0; col < 4; col++)
            {
                var point = MapPoint(left + col * 16, top);
                if (layout.GetSceneFrom(point) != null)
                    layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", 0x266 + (col & 1)));
            }
        }
        wait = -1;
    }

    private bool Launch(bool rearArm)
    {
        int sign = Direction.GetHorizontalSignal();
        // $06:C3CD..C3DC has separate pivots for the two throws and both facings.
        var pivot = Origin + (rearArm ? 19 * sign : -sign, -26);
        if (!X3ProjectileSlots.TryCreate(pivot, out HammaHammaMace shot)) return false;
        shot.Owner = Engine.Entities.GetReferenceTo(this);
        shot.Facing = Direction;
        shot.RearArm = rearArm;
        if (rearArm)
            second = Engine.Entities.GetReferenceTo(shot);
        else
            first = Engine.Entities.GetReferenceTo(shot);
        shot.Spawn();
        PlayNativeSound(0x30, "Hamma Hamma mace");
        return true;
    }

    protected override void OnBroke()
    {
        // $08:C7CF distinguishes the owner's lethal mode 4/0 from despawn.
        // The owner reference may already be gone by the next projectile pass.
        if (first?.Target is { } front && front.Owner?.Target == this) front.OwnerDefeated = true;
        if (second?.Target is { } rear && rear.Owner?.Target == this) rear.OwnerDefeated = true;
        HammaHammaFragment.Emit(this);
        base.OnBroke();
    }

    protected override void OnExplode() => Engine.EmitX3SmallExplosion(Origin, nameof(HammaHamma));

    // $3F:9EF0. The controller samples the end flag before advancing the
    // script. The last pose is already actionable on its first displayed tick.
    private void DrawPose()
    {
        int frame = (phase == Phase.Shattering ? heldPose : phase) switch
        {
            Phase.Wake => poseTicks switch
            {
                < 2 => 0, < 4 => 1, < 8 => 2, < 10 => 3, < 14 => 0,
                < 16 => 1, < 18 => 2, < 20 => 3, _ => 0
            },
            Phase.Raise => poseTicks switch
            {
                < 2 => 0, < 4 => 4, < 6 => 6, < 8 => 7,
                < 22 => (poseTicks / 2 & 1) == 0 ? 6 : 5,
                < 30 => 5, < 32 => 8, _ => 9
            },
            Phase.Ready => 9,
            Phase.Windup => poseTicks switch { < 2 => 30, < 5 => 31, < 7 => 32, _ => 9 },
            Phase.LaunchFirst => 10 + System.Math.Min(2, poseTicks / 2),
            Phase.LaunchSecond or Phase.RecallFirst => 13 + System.Math.Min(2, poseTicks / 2),
            Phase.RecallSecond => 16 + System.Math.Min(2, poseTicks / 2),
            Phase.Recover => 19 + System.Math.Min(2, poseTicks / 2),
            _ => 0
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }
}

public sealed class HammaHammaFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    protected override byte? OriginalObjectQueue => 8;
    internal static void Emit(HammaHamma body) =>
        EmitPieces<HammaHammaFragment>(body, [26, 27, 28, 29], randomOrientation: true);
}
