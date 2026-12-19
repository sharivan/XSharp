using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 $87:D43D..D591, including the post-state facing/contact-cone gate.</summary>
[XSharp.Serialization.Serializable]
internal sealed class DeathRogumerCannonMotion
{
    internal Direction Facing
    {
        get; private set;
    }
    internal byte Mode { get; private set; } = 2;
    internal byte Wait { get; private set; } = 1;
    internal bool Preparing
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal DeathRogumerCannonMotion(bool playerOnRight)
    {
        Facing = playerOnRight ? Direction.RIGHT : Direction.LEFT;
        Set(1);
    }
    internal void Advance(bool playerOnRight, bool playerHasContact, byte angle, Func<Direction, bool> fire)
    {
        if (Mode == 2)
        {
            if (--Wait == 0)
            {
                if (!Preparing)
                {
                    Set(0);
                    Preparing = true;
                }
                if ((Animation.Flags & 128) != 0)
                {
                    fire(Facing);
                    Wait = 90;
                    Set(1);
                    Preparing = false;
                }
                else
                {
                    Wait++;
                    Animate();
                }
            }
        }
        else if (Mode == 4)
        {
            if ((Animation.Flags & 128) != 0)
            {
                Facing = Facing.Oposite();
                Set(1);
                Mode = 2;
                Wait = 90;
            }
            else
                Animate();
        }
        else
            throw new InvalidOperationException("Invalid Death Rogumer Cannon native state.");

        if ((Animation.Flags & 6) == 6 || Mode == 4)
            return;
        if (playerOnRight != (Facing == Direction.RIGHT))
        {
            Turn();
            return;
        }
        if (!playerHasContact)
            return;
        if (angle is >= 4 and < 28)
            Set(1);
        else
            Turn();
    }
    private void Turn()
    {
        Mode = 4;
        Set(1);
    }
    private void Set(int index)
    {
        var d = DeathRogumerCannon.Data.Art.OriginalAnimation;
        Animation.Set(d.Table, index, d.Read);
    }
    private void Animate()
    {
        var d = DeathRogumerCannon.Data.Art.OriginalAnimation;
        Animation.Advance(d.Table & 0xFF0000, d.Read);
    }
}

/// <summary>Hostile pool13, group28/script2: no terrain sweep or weapon receiver;
/// contact/timeout explode, leaving the native draw window removes silently.</summary>
[XSharp.Serialization.Serializable]
internal sealed class DeathRogumerCannonShotMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal Direction Facing
    {
        get;
    }
    internal byte Remaining { get; private set; } = 96;
    internal bool Finished
    {
        get; private set;
    }
    internal bool RequestsExplosion
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    private bool initialized;
    internal DeathRogumerCannonShotMotion(Vector origin, Direction facing)
    {
        Origin = origin;
        Facing = facing;
        var d = DeathRogumerCannon.Data.Art.OriginalAnimation;
        Animation.Set(d.Table, 2, d.Read);
    }
    internal void Advance(Func<bool> hitPlayer, Func<bool> draw)
    {
        if (Finished)
            return;
        if (!initialized)
        {
            initialized = true;
            // $83:A65C initializes without testing visibility. Only the active path culls.
            draw();
            return;
        }
        if (--Remaining == 0 || hitPlayer())
        {
            RequestsExplosion = Finished = true;
            return;
        }
        Origin += (Facing == Direction.RIGHT ? 2 : -2, 0);
        var d = DeathRogumerCannon.Data.Art.OriginalAnimation;
        Animation.Advance(d.Table & 0xFF0000, d.Read);
        if (!draw())
            Finished = true;
    }
}
