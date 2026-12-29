using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class Beetron
{
    private enum Receiver : byte { None, Horn, Rear, Body }
    [NamedSnapshotOnly] private Receiver receiver;
    [NamedSnapshotOnly] private bool submitted;
    [NamedSnapshotOnly] private bool spun;

    public override bool OwnsWeaponCollisionPass => Engine.CurrentGame == OriginalGame.X2;
    public override bool OwnsPlayerCollisionPass => Engine.CurrentGame == OriginalGame.X2;

    public override bool UsesInclusiveWeaponContact => Engine.CurrentGame == OriginalGame.X2;

    // $06:C928..C950. The visible frame and terrain sweep have their
    // own bounds. Weapon receivers include both endpoints.
    private (int X, int Y, int Rx, int Ry) Shape(Receiver part) => part switch
    {
        Receiver.Horn => (54, 0, 5, 11),
        Receiver.Rear => (-12, -20, 13, 9),
        _ when pose.Id == 7 || flightPhase == FlightPhase.Falling => (0, -2, 30, 15),
        _ => (13, 0, 39, 11)
    };

    private Box ActiveBounds()
    {
        var (x, y, rx, ry) = Shape(receiver);
        return new Box(-x - rx, y - ry, 2 * rx, 2 * ry);
    }

    // $07:D6B6. A spin installs response three even if no shot reaches
    // the horn. Later visits leave the response byte alone. Only a damaging
    // rear hit keeps that descriptor through the following player check.
    private void ResolveCombat()
    {
        if (flightPhase is FlightPhase.FallStart or FlightPhase.Falling ||
            flightPhase == FlightPhase.Retire && pose.Id != 7) return;
        bool active = submitted;
        Vector scroll = Engine.Camera.EventScroll;
        submitted = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            scroll.X.Floor(), scroll.Y.Floor());
        if (controllerAge == 0) return;
        if (DrillSpinning) spun = true;
        if (!active) return;
        var surviving = Receiver.Body;
        var weapons = Engine.Entities.OfType<Weapon>().Where(w => w.Alive && !w.MarkedToRemove &&
            w.Shooter == Engine.Player).ToArray();
        if (weapons.Length != 0)
        {
            var prior = Health;
            HashSet<Weapon>? reflected = null;
            void Check(Receiver part)
            {
                receiver = part;
                foreach (Weapon weapon in weapons)
                {
                    if (!weapon.Alive || weapon.MarkedToRemove || reflected?.Contains(weapon) == true ||
                        !weapon.CanHit(this)) continue;
                    weapon.Hit(this);
                    if (part == Receiver.Horn) (reflected ??= new()).Add(weapon);
                    if (Health != prior || MarkedToRemove) return;
                }
            }
            try
            {
                if (DrillSpinning) Check(Receiver.Horn);
                Check(Receiver.Rear);
                if (Health != prior) surviving = Receiver.Rear;
                else Check(Receiver.Body);
            }
            finally { receiver = Receiver.None; }
        }

        if (Health <= 0 || MarkedToRemove || ContactDamage <= 0 ||
            Engine.Player is not { Alive: true, Dying: false, NoClip: false } player) return;
        var (x, y, rx, ry) = Shape(surviving);
        int dx = player.Origin.X.Floor() - Origin.X.Floor() - x;
        int dy = player.Origin.Y.Floor() - Origin.Y.Floor() - y + (player.Dashing ? 5 : -1);
        if (System.Math.Abs(dx) <= rx + 6 && System.Math.Abs(dy) <= ry + (player.Dashing ? 8 : 14))
            Hurt(player, ContactDamage);
    }

    // $06:F4A2. The pre-spin row differs from row three for several
    // special weapons even though both rows agree on the buster.
    private static ReadOnlySpan<byte> InitialResistance =>
    [
        3, 5, 10, 8, 48, 4, 5, 128, 10, 3, 5, 25, 5, 1, 25, 48, 3, 25, 6,
        10, 5, 2, 1, 1, 3, 16, 32, 3, 1, 10, 3, 6, 6, 2, 6, 5, 7, 127
    ];

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (WaitingForContact || flightPhase is FlightPhase.FallStart or FlightPhase.Falling) return false;
        bool reflect = receiver == Receiver.Horn;
        if (!reflect && damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true } attack &&
            attack.NativeWeaponIndex < InitialResistance.Length)
        {
            int response = (spun ? X2CommonDamage.ClassThree : InitialResistance)[attack.NativeWeaponIndex];
            if (response == 0x80) reflect = true;
            else damage = response;
        }
        if (!reflect) return base.OnTakeDamage(attacker, ref damage);
        var previous = HitResponse;
        HitResponse = HitResponse.REFLECT;
        try { return base.OnTakeDamage(attacker, ref damage); }
        finally { HitResponse = previous; }
    }
}
