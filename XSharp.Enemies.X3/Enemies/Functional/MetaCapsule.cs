using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $07:C064..C2FB. Opening is latched. Only the single-use mount closes again.</summary>
public sealed class MetaCapsule : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MetaCapsule),
        new(EnemyMotion.Stationary, EnemyAttack.Aimed, EnemyDefense.ShieldWhenIdle,
            Health: 5, Damage: 2, Speed: 0, Range: 112, ShotSpeed: 2), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new
        {
            Origin = origin, CeilingMounted = (variant & 1) != 0, SingleUse = (variant & 2) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public bool CeilingMounted { get; set; }
    public bool SingleUse { get; set; }
    public int Cooldown { get; private set; }

    private enum Phase { Dormant, Opening, Ready, Extending, Firing, Holding, Retracting, Rest, Closing }
    private Phase phase;
    private int age, elapsed, hold;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<MetaCapsuleShot>();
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
        UpsideDown = CeilingMounted;
        Velocity = Vector.NULL_VECTOR;
        age = hold = Cooldown = 0;
        Enter(SingleUse ? Phase.Opening : Phase.Dormant);
        ShowPose();
    }

    private void Enter(Phase next)
    {
        phase = next;
        elapsed = 0;
        HitResponse = next switch
        {
            Phase.Dormant => HitResponse.IGNORE,
            Phase.Extending or Phase.Firing or Phase.Holding or Phase.Retracting => HitResponse.ACCEPT,
            _ => HitResponse.REFLECT
        };
    }

    protected override void UpdateController()
    {
        age++;
        // The original reads the animation end bit before advancing the script.
        switch (phase)
        {
            case Phase.Dormant:
                if (Engine.Player is not { } player ||
                    System.Math.Abs(Origin.X.Floor() - player.Origin.X.Floor()) >= Data.Profile.Range)
                    return;
                Enter(Phase.Opening);
                break;
            case Phase.Opening when elapsed == 20:
                // $07:C1CA consumes a roll here even though firing overwrites the timer.
                Engine.RNG.NextValue();
                Enter(Phase.Ready);
                break;
            case Phase.Ready:
                Enter(Phase.Extending);
                break;
            case Phase.Extending when elapsed == 14:
                Fire(Origin);
                hold = 48;
                Enter(Phase.Firing);
                break;
            case Phase.Firing when elapsed == 4:
                Enter(Phase.Holding);
                goto case Phase.Holding;
            case Phase.Holding:
                if (--hold == 0)
                    Enter(Phase.Retracting);
                break;
            case Phase.Retracting when elapsed == 14:
                Cooldown = (Engine.RNG.NextValue() & 1) == 0 ? 240 : 176;
                Enter(Phase.Rest);
                break;
            case Phase.Rest:
                if (SingleUse)
                    Enter(Phase.Closing);
                else if (--Cooldown == 0)
                    Enter(Phase.Ready);
                break;
            case Phase.Closing when elapsed == 20:
                Kill();
                return;
        }

        elapsed++;
        ShowPose();
    }

    private void ShowPose()
    {
        // Selectors 1, 3, 6, 4, 5 and 13 at $3F:9650 all use two-tick frames.
        int step = elapsed / 2;
        int frame = phase switch
        {
            Phase.Dormant => 24,
            Phase.Opening => 10 - step,
            Phase.Extending => step == 0 ? 0 : 10 + step,
            Phase.Firing => 17 + step,
            Phase.Holding => 17,
            Phase.Retracting => step == 7 ? 0 : 17 - step,
            Phase.Closing => step,
            _ => 0
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;

        MetaCapsuleShot shot = Engine.Entities.Create<MetaCapsuleShot>();
        shot.Owner = Engine.Entities.GetReferenceTo(this);
        shot.Origin = Origin + (0, CeilingMounted ? 8 : -8);
        shot.Spawn();
        PlayNativeSound(0x2F, "Meta Capsule shot");
    }

    protected override void OnContactDamage(Player player)
    {
        if (phase != Phase.Dormant)
            base.OnContactDamage(player);
    }

    protected override Box GetHitbox() => new(-12, CeilingMounted ? -11 : -7, 24, 18);
    protected override Box GetCollisionBox() => GetHitbox();
}
