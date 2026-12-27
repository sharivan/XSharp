using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Placed subtype one of $18. The probe walks the weapon's
/// neighborhood in alternating row order. Each map write is immediately
/// visible to the next overlap in this same scan.</summary>
public sealed class X1CaveScanner : Enemy, IX1BusterTarget, IMovieActorState
{
    private bool initialized;
    public int Edits { get; private set; }
    public Vector? LastContact { get; private set; }
    public Box BusterHitbox { get; private set; }
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    object IMovieActorState.DescribeMovieActor() => new { initialized, Edits, LastContact };

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<X1CaveFragment>();

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;
    protected override bool OnBreak() => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
        KillOnOffscreen = Visible = initialized = false;
        Health = 1;
        HitResponse = HitResponse.ACCEPT;
        ContactDamage = Edits = 0;
        LastContact = null;
        BusterHitbox = Box.EMPTY_BOX;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (!initialized)
        {
            initialized = true;
            if (Engine.Entities.OfType<X1CaveScanner>().Any(other =>
                other != this && other.Alive && !other.MarkedToRemove)) RetireForProximity();
            return;
        }
        foreach (var weapon in Engine.Entities.OfType<Weapon>().ToArray())
            if (weapon.Alive && !weapon.MarkedToRemove && weapon.Visible && weapon.Shooter == Engine.Player && weapon.Damage > 0)
                Scan(weapon);
        if (!X1CaveGenerator.WithinCave(Engine.Camera.Left.Floor())) RetireForProximity();
    }

    private void Scan(Weapon weapon)
    {
        var raw = weapon.PixelOrigin;
        if (raw.X < 1456 || raw.X >= 3152 || raw.Y < 592 || raw.Y >= 752) return;
        var shot = weapon.Hitbox.RoundOriginToFloor();
        int left = (shot.Center.X.Floor() & ~15) - 8;
        int top = (shot.Center.Y.Floor() & ~15) - 8;
        int before = Edits;
        for (int row = 0; row < 3; row++)
            for (int step = 0; step < 3; step++)
            {
                int column = row == 1 ? 2 - step : step;
                var probe = new Box(left + 16 * column - 8, top + 16 * row - 8, 16, 16);
                if (!X2BusterControl.Intersects(probe, shot)) continue;
                var point = X2BusterControl.ContactPoint(probe, shot, raw);
                if (X1CaveRock.Material(point) != 0x34) continue;
                X1CaveRock.Replace(point, 0x226);
                BusterHitbox = probe;
                LastContact = point;
                Edits++;
                X1CaveFragment.Burst(point);
            }
        if (before == Edits) return;

        // The last accepted probe supplies the impact coordinates. Calling
        // the shot once after all nine probes preserves that point without
        // making the first hit suppress another map edit.
        weapon.Hit(this);
        InitializeHealth(1);
    }
}
