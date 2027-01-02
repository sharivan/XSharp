using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 event 0A attacks by diving with its blades extended. Object 08 is a rotor.</summary>
public sealed partial class Scrambler : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Scrambler),
        new(EnemyMotion.Dive, EnemyAttack.None, Health: 1, Damage: 1), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, BypassPopulationLimit = source != 0 }
    };

    private ScramblerMotion? motion;
    private bool insideDrawWindow;
    public bool BypassPopulationLimit { get; set; }
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool CanBeCrystallized => !OnConveyor; // $02:B1C4 selects row 1.
    public override int ControllerAge => motion?.Age ?? 0;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<ScramblerRotor>();
        Engine.PrecacheEntityAssets<ScramblerFragment>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        if (SpriteSheet?.ContainsFrameSequence("Assembly") == true) SetAnimationNames("Original", "Assembly");
        else SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = Direction.LEFT;
        if (!CountScrambler())
        {
            Kill();
            return;
        }
        if (OnConveyor)
        {
            InitializeHealth(0);
            HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
            ContactDamage = 0;
            ShowAssembly();
            return;
        }
        motion = new(Origin);
        Sync();
    }

    internal static bool AcceptPopulation(int active) => active < 3;

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (OnConveyor) ShowAssembly();
        else if (motion != null) Sync();
    }

    internal bool ProbedTerrain => !OnConveyor && motion is { ProbedTerrain: true };
    public override bool OwnsPlayerCollisionPass => !OnConveyor;

    protected override void UpdateController()
    {
        if (OnConveyor)
        {
            AdvanceAssembly();
            return;
        }
        motion ??= new(Origin);
        bool allocated = motion.State == 0 && SpawnPart<ScramblerRotor>(0);
        motion.Advance(Engine.Player?.PixelOrigin ?? Origin, insideDrawWindow, allocated, Engine.RNG.NextValue,
            p => Engine.World.ForegroundLayout.GetMapFrom(p + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE);
        Sync();
        // The regular actor pass tests the updated rotor against X's current position.
        if (Engine.Player is { Alive: true, MarkedToRemove: false, CheckTouchingEntities: true, NoClip: false } player)
            OnContactDamage(player);
        if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
            Kill();
    }

    private void Sync()
    {
        Origin = motion!.Origin;
        Velocity = motion.Velocity;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
        insideDrawWindow = X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Visible = insideDrawWindow;
    }

    private bool SpawnPart<T>(int piece) where T : ScramblerPart, new()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var part = Engine.Entities.Create<T>().Target;
        if (!pool.TryReserveUntilDeath(part, out var slot))
            throw new InvalidOperationException("Scrambler small object allocation changed during spawn.");
        part.Initialize(this, slot, piece);
        part.Spawn();
        return true;
    }

    protected override void OnExplode()
    {
        for (int piece = OnConveyor ? 0 : 5; piece > 0; piece--)
            if (!SpawnPart<ScramblerFragment>(piece))
                break;
        base.OnExplode();
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (OnConveyor && !insideDrawWindow) return false;
        if (attacker is Weapon && motion != null && !motion.Overlaps(attacker.Hitbox))
            return false;
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnContactDamage(Player player)
    {
        if (OnConveyor)
        {
            if (insideDrawWindow && shape == 2) base.OnContactDamage(player);
            return;
        }
        if (!insideDrawWindow || motion == null || !motion.Overlaps(player.Hitbox))
            return;
        var before = player.Health;
        base.OnContactDamage(player);
        if (player.Health < before)
            motion.RegisterContact();
    }

    protected override Box GetHitbox() => OnConveyor ? AssemblyBox : motion?.Bounds ?? new Box(-8, -20, 16, 32);
    protected override Box GetCollisionBox() => new(-8, -28, 16, 24);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics()
    {
    }
}
