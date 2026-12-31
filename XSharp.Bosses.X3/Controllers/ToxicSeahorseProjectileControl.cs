using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X3.ToxicSeahorseControl;

namespace XSharp.Bosses.X3;

/// <summary>X3 $23, $39:A559. Construction corresponds to the first slot dispatch.
/// The host preserves any fractional position bytes when allocating a slot.</summary>
[XSharp.Serialization.Serializable]
public sealed class ToxicSeahorseProjectileControl
{
    public const int Group = 0x93;
    public enum Phase { Charging, Waiting, Launched, Droplet, PairStart, Falling, PrepareBounce, Bouncing, ResetBounce, Retiring, Retired }

    public readonly record struct Input(Vector Camera, int PlayerX, byte OwnerMode = 2,
        Body.Move OwnerAction = Body.Move.Single, byte OwnerSubstep = 0, int FreeProjectiles = 0,
        Box? Victim = null);
    public readonly record struct Contact(Vector Position, int Flags = 0);
    public readonly record struct Child(Vector Origin, bool FacingRight, int Index);
    public enum EffectKind { Spray, Splash, Fragments, FrozenFragments, Cleanup }
    public readonly record struct Effect(EffectKind Kind, Vector Origin, bool FacingRight, bool Floor = false);
    public readonly record struct Result(Child? First = null, int Count = 0, byte HitCue = 0)
    {
        public Child DropletAt(int index) => First is { } child && (uint)index < Count
            ? child with { Index = child.Index + index }
            : throw new ArgumentOutOfRangeException(nameof(index));
    }

    public Phase State { get; private set; }
    public Vector Origin { get; internal set; }
    public Vector Velocity { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Paired { get; private set; }
    public bool IsDroplet { get; private set; }
    public int Radius => IsDroplet ? 4 : 9;
    public int SideInset => IsDroplet || Paired ? 1 : 2;
    public int Receiver => IsDroplet ? 3 : 2;
    public int ContactDamage => IsDroplet ? 2 : 4;
    public int Health { get; private set; }
    public bool Visible { get; private set; }
    public int Index { get; private set; }
    public int CyclesLeft { get; private set; }
    public int Script { get; private set; }
    public int Age { get; private set; }
    public int Image => Script switch { 0 => 0, 1 => Age / 3, 2 => 4, _ => 5 + Age / 5 };
    private bool cleanup;

    public ToxicSeahorseProjectileControl(Body.Shot shot)
    {
        Origin = shot.Origin;
        FacingRight = shot.FacingRight;
        Paired = shot.Paired;
        Index = Paired && shot.Second ? 1 : 0;
        Health = 16;
        CyclesLeft = Paired ? 6 : 0;
        State = Paired ? Phase.PairStart : Phase.Charging;
        Script = Paired ? 3 : 1;
    }

    public ToxicSeahorseProjectileControl(Child child)
    {
        Origin = child.Origin;
        FacingRight = child.FacingRight;
        Index = child.Index;
        IsDroplet = true;
        Health = 2;
        State = Phase.Droplet;
        // $39:A5B8, signed integer speeds at $06:EF6E.
        ReadOnlySpan<int> speeds = [-2, -3, -2, -3, 2, 3];
        Velocity = (FacingRight ? -speeds[Index] : speeds[Index], 0);
    }

    // Same receiver $02 at $06:E55D as the ordinary Blizzard Buffalo projectile.
    public static int DamageFor(int column) => BlizzardIceControl.DamageFor(column);

    /// <summary>Terrain returns the corrected center and side 1/2, floor 4, ceiling 8 bits.
    /// Weapon returns the first accepted X3 column, touch reports a successful player/vehicle hit.
    /// Each spray request is one small-effect allocation, drawing RNG only on success.</summary>
    public Result Advance(Input input, Func<Vector, Vector, int, Contact> terrain,
        Func<ToxicSeahorseProjectileControl, int?>? weapon = null,
        Func<ToxicSeahorseProjectileControl, bool>? touch = null, Action<Effect>? effect = null,
        Func<int>? acceptedDamage = null)
    {
        if (State == Phase.Retired) return default;
        if (State == Phase.Retiring)
        {
            if (cleanup) effect?.Invoke(new(EffectKind.Cleanup, Origin.RoundToFloor(), FacingRight));
            State = Phase.Retired;
            Visible = false;
            return default;
        }
        // $39:A61C does not clear +03. $39:A95F uses that byte to request an explosion.
        if (input.OwnerMode == 4)
        {
            Retire(State is Phase.Waiting or Phase.Launched or Phase.Bouncing or Phase.ResetBounce);
            return default;
        }

        if (IsDroplet)
        {
            // $39:A6FD refreshes visibility before contact, even on the floor update.
            if ((Move(terrain, gravity: true) & 4) != 0) Retire();
            else Slow();
            Refresh(input.Camera);
            if (Visible) touch?.Invoke(this);
            Animate();
            return default;
        }

        Result result = default;
        if (Paired) Pair(input.PlayerX, input.Camera, terrain, effect);
        else result = Single(input, terrain, effect);

        // $39:A638/A73D resolve a shot before player contact. Even an orb that has
        // just split or exhausted its rebounds can still reach the collision pass.
        if (Visible && weapon?.Invoke(this) is int column)
        {
            int damage = acceptedDamage?.Invoke() ?? DamageFor(column);
            if (damage > 0)
            {
                Health = System.Math.Max(0, Health - damage);
                if (Health > 0) result = result with { HitCue = 0x20 };
                bool freeze = Health > 0 && column is 0x0D or 0x16 or 0x21;
                if (Health == 0 || freeze || column is 4 or 5)
                {
                    for (int n = 0; n < 4; n++)
                        effect?.Invoke(new(freeze ? EffectKind.FrozenFragments : EffectKind.Fragments,
                            Origin.RoundToFloor(), FacingRight));
                    Retire();
                    return result;
                }
            }
        }
        if (Visible && touch?.Invoke(this) == true && Paired)
        {
            // $04:CD3B..CD5D leaves the signed inclusive penetration in
            // $0002. Read the target box captured before the damage reaction.
            int dy = 0;
            if (input.Victim is { } victim)
            {
                var bounds = victim.RoundOriginToFloor();
                int delta = Origin.Y.Floor() - bounds.Center.Y.Floor();
                int overlap = Radius + bounds.Height.Floor() / 2 + 1 - System.Math.Abs(delta);
                dy = delta < 0 ? overlap : -overlap;
            }
            Spray(effect, dy);
            Retire();
        }
        Refresh(input.Camera);
        Animate();
        return result;
    }

    private Result Single(Input input, Func<Vector, Vector, int, Contact> terrain, Action<Effect>? effect)
    {
        // $39:A661 reads the animation marker before $04:B94A advances it.
        if (State == Phase.Charging && Age >= 12)
        {
            State = Phase.Waiting;
            Select(2);
        }
        else if (State == Phase.Waiting &&
            (input.OwnerSubstep == 6 || input.OwnerAction == Body.Move.Stagger))
        {
            State = Phase.Launched;
            Velocity = (FacingRight ? 2 : -2, 0);
            Select(3);
        }
        else if (State == Phase.Launched)
        {
            int flags = Move(terrain, gravity: false);
            if (flags == 0) return default;
            // $39:A6A8. Ceiling wins over a simultaneous wall. The other branch
            // keeps the parent alive and redirects it with table entry $1C or $64.
            bool ceiling = (flags & 8) != 0;
            if (ceiling)
            {
                effect?.Invoke(new(EffectKind.Splash, Origin.RoundToFloor() + (0, -4), FacingRight));
                Retire();
            }
            else
            {
                FacingRight = !FacingRight;
                Velocity = (FixedSingle.FromSubpixels(Velocity.X < 0 ? 496 : -496), FixedSingle.FromSubpixels(-124));
            }
            int count = System.Math.Clamp(input.FreeProjectiles, 0, ceiling ? 4 : 2);
            return count == 0 ? default : new(new Child(Origin.RoundToFloor(), FacingRight, ceiling ? 2 : 0), count);
        }
        return default;
    }

    private void Pair(int playerX, Vector camera, Func<Vector, Vector, int, Contact> terrain, Action<Effect>? effect)
    {
        switch (State)
        {
            case Phase.PairStart:
                Velocity = (FacingRight ? 4 : -4, 0);
                Select(2);
                State = Phase.Falling;
                break;
            case Phase.Falling:
                int flags = Move(terrain, gravity: true);
                if ((flags & 4) != 0)
                {
                    Land(effect);
                    if (Index == 0)
                        Velocity = (FixedSingle.FromSubpixels(FacingRight ? 336 : -336), -4.5);
                    State = Phase.PrepareBounce;
                }
                else if ((flags & 3) != 0)
                {
                    // $39:A7EB forces bit 6 on, unlike the later ricochet.
                    FacingRight = true;
                    Velocity = (-Velocity.X, Velocity.Y);
                    Spray(effect, Radius);
                }
                else Slow();
                // $39:A7B4 executes both helpers before returning to the common pass.
                Refresh(camera);
                Animate();
                break;
            case Phase.PrepareBounce:
                if (Index != 0)
                    Velocity = (playerX < Origin.X.Floor() ? -1.5 : 1.5, -4.5);
                else
                    Velocity = (Velocity.X, -4.5);
                State = Phase.Bouncing;
                break;
            case Phase.Bouncing:
                int contact = Move(terrain, gravity: true);
                if ((contact & 4) != 0)
                {
                    Land(effect);
                    State = Phase.ResetBounce;
                }
                else if ((contact & 3) != 0)
                {
                    // On ascent $04:BE87 leaves the absolute upper probe
                    // in $0002. $39:AA68 adds it again, usually off screen.
                    // Both records spray before the second one flips.
                    Spray(effect, Velocity.Y < 0 ? Origin.Y.Floor() - Radius : Radius);
                    if (Index == 0) Retire();
                    else
                    {
                        Velocity = (-Velocity.X, Velocity.Y);
                        FacingRight = !FacingRight;
                    }
                }
                break;
            case Phase.ResetBounce:
                FacingRight = playerX >= Origin.X.Floor();
                if (Index != 0 && --CyclesLeft == 0) Retire();
                else State = Phase.PrepareBounce;
                break;
        }
    }

    private int Move(Func<Vector, Vector, int, Contact> terrain, bool gravity)
    {
        if (gravity) Velocity += (0, FixedSingle.FromSubpixels(64));
        var hit = terrain(Origin + Velocity, Velocity, Radius);
        Origin = hit.Position;
        return hit.Flags;
    }

    private void Slow()
    {
        if (Velocity.X != 0)
            Velocity += (FixedSingle.FromSubpixels(Velocity.X < 0 ? 16 : -16), 0);
    }

    private void Spray(Action<Effect>? effect, int offsetY)
    {
        if (effect == null) return;
        var point = Origin.RoundToFloor() + (0, offsetY);
        effect(new(EffectKind.Spray, point, FacingRight));
        effect(new(EffectKind.Spray, point + (4, 0), FacingRight));
        effect(new(EffectKind.Spray, point + (-4, 0), FacingRight));
    }

    private void Land(Action<Effect>? effect)
    {
        // $04:C525 leaves the lower probe offset in $0002 for $39:AA68.
        // $39:A9AD subtracts four only for the separate inverted sheet-$93 splash.
        Spray(effect, Radius);
        effect?.Invoke(new(EffectKind.Splash, Origin.RoundToFloor() + (0, Radius - 4), FacingRight, Floor: true));
    }

    private void Retire(bool explode = false)
    {
        State = Phase.Retiring;
        cleanup = explode;
    }

    private void Refresh(Vector camera)
    {
        Visible = X3ProjectileWindow.Contains(Origin, camera);
    }

    private void Select(int script)
    {
        Script = script;
        Age = 0;
    }

    private void Animate()
    {
        if (++Age == (Script switch { 0 or 2 => 225, 1 => 15, _ => 10 })) Age = 0;
    }
}
