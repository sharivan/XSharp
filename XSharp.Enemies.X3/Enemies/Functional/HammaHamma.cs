using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:F1AD. Stage entrance and stationary guard with two separately recalled maces.</summary>
public sealed class HammaHamma : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(HammaHamma),
        new(EnemyMotion.Stationary, EnemyAttack.Returning, EnemyDefense.FrontalShield,
            Health: 31, Damage: 3, Speed: 0, Range: 176, Period: 112, Active: 48, ShotSpeed: 4),
        nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new { Origin = origin, ScriptedEntrance = (variant & 1) != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public bool ScriptedEntrance { get; set; }
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    protected override bool AutomaticallyRetireOffscreen => !Engine.UseOriginalObjectSlots || Engine.Player == null;

    private enum Phase
    {
        AwaitDrop, Dropping, BreakFloor, Guard, Wake, Raise, Ready, Windup,
        LaunchFirst, LaunchSecond, RecallFirst, RecallSecond, Recover
    }
    private Phase phase;
    private int age, poseTicks, wait;
    private EntityReference<HammaHammaMace> first, second;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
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
        age = 0;
        // $07:F207 uses the no-draw priority and disables weapon contact until release.
        KillOnOffscreen = !ScriptedEntrance;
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
            case Phase.AwaitDrop:
                // $07:F434 pauses the counter while 0520 - playerX >= 2.
                if (player == null || player.Origin.X.Floor() < 0x51F || --wait != 0)
                    return;
                Origin += (0x5A0 - Origin.X.Floor(), 0x320 - Origin.Y.Floor());
                Velocity = (0, FixedSingle.FromSubpixels(0x580));
                Visible = true;
                Enter(Phase.Dropping);
                break;
            case Phase.Dropping:
                Drop();
                break;
            case Phase.BreakFloor:
                BreakFloor();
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
        int x = Origin.X.Floor(), y = Origin.Y.Floor() + 20;
        bool FloorAt(int column) => layout.GetMapFrom(MapPoint(column, y))?.CollisionData.IsSolidBlock() == true;
        if (!FloorAt(x) && !FloorAt(x - 17) && !FloorAt(x + 17))
            return;

        // $04:C5EB subtracts local tile Y plus one from Y+4. The subpixel
        // fraction survives this word write. The impact test is at Y+26.
        Origin += (0, 3 - (y & 15));
        if (layout.GetMapFrom(MapPoint(x, Origin.Y.Floor() + 26))?.CollisionData == CollisionData.BREAKABLE)
        {
            Enter(Phase.BreakFloor);
            return;
        }

        Invincible = false;
        CheckTouchingEntities = true;
        Enter(Phase.Guard);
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
        base.OnBroke();
    }

    // $3F:9EF0. The controller samples the end flag before advancing the
    // script. The last pose is already actionable on its first displayed tick.
    private void DrawPose()
    {
        int frame = phase switch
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
