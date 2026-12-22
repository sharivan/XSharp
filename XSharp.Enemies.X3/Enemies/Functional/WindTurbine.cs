using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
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
        if (player is not { Alive: true })
            return;
        // $07:E1BB and $07:E2D4 compare the integer coordinate words.
        // Discard each subpixel byte before taking the distance.
        Vector housing = buffaloEvent && !WindActive ? BuffaloHousing : Origin;
        int distanceX = System.Math.Abs(player.Origin.X.Floor() - housing.X.Floor());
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
            return; // Initialization does not execute the running updraft controller.
        }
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
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver02.Length)
            return X3EnemyDamageData.Receiver02[column];
        return base.GetWeaponDamage(attacker, damage);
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
