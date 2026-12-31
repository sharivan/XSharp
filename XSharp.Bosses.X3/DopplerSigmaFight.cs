using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;

namespace XSharp.Bosses.X3;

public sealed partial class DopplerSigma
{
    public DopplerSigmaBattle Battle { get; private set; } = new();
    public bool Fighting => Opening.Combat && !Exploding && finish == End.None && Health > 0;

    private void Fight(Player player)
    {
        if (flash > 0) flash--;
        bool Fire(int kind, int index) => DopplerSigmaShot.TryFire(this, kind, index);
        if (Kaiser)
        {
            Battle.AdvanceKaiser(player.Origin.Y.Floor(), player.X3LogicCounter,
                () => (int)Engine.RNG.NextValue(), Read, Fire);
            if (Battle.Landing) Engine.BeginX3ImpactShake(false, 20);
        }
        else
        {
            Battle.AdvanceCap(player.Origin, (int)Health, Engine.World.ForegroundLayout, Read, Fire);
            Direction = Battle.Right ? Direction.RIGHT : Direction.LEFT;
        }
        // The final stage loads bank $61. Its two beam commands have
        // null entries in Common, even after the battle theme changes.
        if (Battle.Sound != 0)
            PlayNativeSound((byte)Battle.Sound, "Sigma attack",
                Battle.Sound is 0x72 or 0x73 ? LaserOverlay : "Common");
        PlaceWithoutCollision(Battle.Origin);
        if (!Kaiser) Present(true, Battle.Image);
        var previous = Health;
        CheckFirstX3Weapon();
        if (!Fighting) return;
        if (Health == previous)
        {
            var victim = player.MountedVehicle ?? player;
            if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 8);
        }
        if (Kaiser) Present(true, Battle.Image);
    }

    internal byte Damage(byte column)
    {
        if (column >= Columns) return 0;
        if (flash > 0) return column == 4 ? (byte)128 : (byte)0;
        return Kaiser ? kaiser[KaiserLength + column] : cap[CapLength + column];
    }

    protected override byte? BusterResponse(byte column) =>
        Ready && column < Columns ? Damage(column) : base.BusterResponse(column);

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Fighting) return false;
        int response = NeonTiger.Column(attacker) is byte column ? Damage(column) : flash > 0 ? 0 : 1;
        if (response is not (0 or 128)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (response == 128)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Ready && NeonTiger.Column(attacker) is byte column
            ? Damage(column) : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (Health <= 0 || damage <= 0) return;
        // $02:DF64 restores the damage row before the scan. A blanket
        // invincible flag would skip the row-1 consume/reflect response.
        flash = 60;
        MakeBlinking(flash);
    }
}
