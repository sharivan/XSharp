using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:E1A9..E321. A proximity-activated updraft device.
/// The Buffalo event is upstream of the fan. Custom placements use their own origin.</summary>
public sealed class WindTurbine : OriginalAnimatedEnemy
{
    private static readonly Vector BuffaloHousing = new(4408, 912);
    private bool buffaloEvent, pendingDeath;
    private int gustCountdown;

    // $07:E219 checks weapons and applies lift, without calling $04:CB31.
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    internal bool ShuttingDown => pendingDeath || !WindActive;

    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(WindTurbine),
        new(EnemyMotion.Stationary, Health: 32, Damage: 1, Speed: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;

    public bool WindActive
    {
        get; private set;
    }
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<WindTurbineGust>();
        Engine.CallPrecacheAction<WindTurbineFragment>();
    }

    protected override void InitializeOriginalControl()
    {
        // $07:E1BB tests the housing, while camera admission still uses the event
        // at $1000,$0360. Nothing in the wait or running state releases its slot.
        pendingDeath = false;
        buffaloEvent = Origin.RoundToFloor() == new Vector(4096, 864) &&
            Engine.CurrentGame == OriginalGame.X3 && Engine.CurrentStage == 2 &&
            Engine.CurrentLevelPackage is { NativeControllersEnabled: true } package &&
            package.Entries.TryGetValue("level.json", out var metadata) &&
            metadata.TryGetProperty("sourceSha1", out var source) &&
            string.Equals(source.GetString(), Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase);
        if (buffaloEvent)
            KillOnOffscreen = false;
        WindActive = false;
        Visible = false;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        // A fatal result at $07:E23C selects state 04 for the next update.
        if (pendingDeath)
        {
            pendingDeath = false;
            Break();
            return;
        }
        var player = Engine.Player;
        if (!WindActive && player is not { Alive: true })
            return;
        // $07:E1BB and $07:E2D4 compare the integer coordinate words.
        // Discard each subpixel byte before taking the distance.
        Vector housing = buffaloEvent && !WindActive ? BuffaloHousing : Origin;
        int distanceX = player == null ? int.MaxValue : System.Math.Abs(player.Origin.X.Floor() - housing.X.Floor());
        if (!WindActive)
        {
            if (distanceX >= 160)
                return;
            // $07:E1E3 writes only the two integer words in a reused slot.
            if (buffaloEvent)
                PlaceWithoutCollision(housing + (Origin - Origin.RoundToFloor()));
            WindActive = true;
            Visible = true;
            Invincible = false;
            CheckTouchingEntities = true;
            gustCountdown = 5;
            WindTurbineGust.Emit(this);
            return; // Initialization does not execute the running updraft controller.
        }
        // $07:E219 consumes the request even if all forty effect slots are busy.
        if (--gustCountdown <= 0)
        {
            WindTurbineGust.Emit(this);
            gustCountdown = 6;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible && OwnsWeaponCollisionPass)
            CheckOriginalWeapons();
        if (pendingDeath || player is not { Alive: true }) return;

        // $07:E2D4..E308 directly subtracts six integer Y pixels. It leaves
        // native vertical speed unchanged; replacing this with a jump is incorrect.
        bool lifting = player.Origin.Y.Floor() <= Origin.Y.Floor() && distanceX < 32;
        player.SetUpdraft(this, lifting);
        if (lifting)
            player.Origin += new Vector(0, -6);
    }

    // $06:C1B4 and the event $24 initializer at $06:E33D.
    protected override Box GetHitbox() => new(-24, -16, 48, 32);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage > 0 && Health <= 0)
        {
            pendingDeath = true;
            ContactDamage = 0;
        }
    }

    protected override bool OnBreak() => !pendingDeath && base.OnBreak();

    protected override void OnExplode()
    {
        if (!WindActive)
        {
            base.OnExplode();
            return;
        }

        WindTurbineFragment.Emit(this);
        // $07:E309 walks the signed X/Y pairs at $06:C1BE until a zero word.
        var center = Origin.RoundToFloor();
        EmitDeathExplosion(center + (-16, -16));
        EmitDeathExplosion(center + (16, -4));
        EmitDeathExplosion(center + (-20, 8));
        EmitDeathExplosion(center + (24, 16));
    }

    // $07:E243..E27D retires the machine without a drop roll.
    protected override void DropItems() { }

    protected override void OnBroke()
    {
        if (buffaloEvent && WindActive)
        {
            // $07:E2B4 calls $02:C411 with patch 8 at (X-16,Y-24).
            // $05:EA64 writes two empty rows and the damaged base. Keep
            // edits local because other placements can share these blocks.
            var layout = Engine.World.ForegroundLayout;
            var topLeft = BuffaloHousing + (-16, -24) + Consts.WORLD_OFFSET;
            var empty = Engine.ResolveLevelMap("ForegroundTilemap", 0);
            for (int column = 0; column < 3; column++)
            {
                var point = topLeft + (column * 16, 0);
                layout.SetMapLocal(point, empty);
                layout.SetMapLocal(point + (0, 16), empty);
                layout.SetMapLocal(point + (0, 32), Engine.ResolveLevelMap("ForegroundTilemap", 89 + column));
            }
            // $02:D928 frees the actor without clearing the original event.
            Unplace();
        }
        base.OnBroke();
    }

    protected override void OnDeath()
    {
        WindActive = false;
        Engine.Player?.SetUpdraft(this, false);
        base.OnDeath();
    }
}

/// <summary>Small effect $1F, X3 $02:F7C7. Each gust runs selector 1 independently.</summary>
public sealed class WindTurbineGust : SpriteEffect
{
    private EntityReference<WindTurbine> owner;
    private NativeSpriteAnimation animation = new();
    private bool retiring;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(WindTurbine body)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { Pool.HasFree: false } ||
            !Engine.Entities.TryCreate<WindTurbineGust>(out var reference)) return;
        var gust = reference.Target;
        var origin = body.Origin.RoundToFloor() - (0, 8);
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(gust, out var slot))
                throw new InvalidOperationException("Wind turbine effect allocation changed.");
            origin = slot.ApplyFractions(origin);
        }
        gust.owner = Engine.Entities.GetReferenceTo(body);
        gust.Origin = origin;
        gust.Layer = body.Layer;
        gust.Direction = body.Direction;
        gust.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = WindTurbine.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        var data = WindTurbine.Data.Art.OriginalAnimation;
        animation.Set(data.Table, 1, data.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Velocity = (0, -16);
        retiring = Visible = Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            Kill();
            return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        var data = WindTurbine.Data.Art.OriginalAnimation;
        animation.Advance(data.Table & 0xFF0000, data.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
        Origin += Velocity;
        // $02:F7FB compares Y after motion to $01F8 (housing Y minus 408).
        // Keep the same travel distance for user-placed turbines.
        retiring = owner?.Target is not { Alive: true, MarkedToRemove: false, ShuttingDown: false } body ||
            Origin.Y.Floor() < body.Origin.Y.Floor() - 408;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}

public sealed class WindTurbineFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $06:A72F selects scripts 2..5 of assembly $43, with randomized orientation.
    internal static void Emit(WindTurbine turbine) =>
        EmitPieces<WindTurbineFragment>(turbine, [5, 6, 7, 8], randomOrientation: true);
}
