using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X2 weapon04 / small actor09, 01:8C34..8D1B. The trail's two RNG
/// requests happen only after successful allocation and during initialization.</summary>
[Serializable]
public sealed class X2ShoryukenFlameControl
{
    private bool trail, right;
    private byte remaining, entry, lifetime;
    private short vx, vy;
    private Vector origin;
    public bool Alive { get; private set; }
    public bool Draw { get; private set; }
    public bool CanDamage { get; private set; }
    public bool RequestTrail { get; private set; }
    public byte Image => trail ? entry : X2ShoryukenData.Flame[entry].Image;
    public Vector Origin => origin;
    public Box Hitbox => new((right ? 6 : -6, -8), (-12, -23), (12, 23));
    public void InitializeWeapon(Vector player, bool facingRight, int frame)
    {
        trail = false; right = facingRight; origin = player.RoundToFloor(); entry = 0;
        remaining = X2ShoryukenData.Flame[0].Duration; Alive = true;
        Step(player, frame, true);
    }
    public void InitializeTrail(Vector position, bool facingRight, Func<int> nextRandom)
    {
        trail = true; right = facingRight; origin = position; Alive = true; Draw = CanDamage = RequestTrail = false;
        vx = (short)((256 + (nextRandom() & 255)) * (right ? -1 : 1)); vy = 0; lifetime = 32;
        entry = (byte)((nextRandom() & 1) == 0 ? X2ShoryukenData.Trail1[0].Image : X2ShoryukenData.Trail2[0].Image);
    }
    public void Step(Vector player, int frame, bool ownerActive)
    {
        RequestTrail = false;
        if (!Alive) return;
        if (!ownerActive) { Alive = Draw = CanDamage = false; return; }
        if (trail)
        {
            if (--lifetime == 0) { Alive = Draw = false; return; }
            vy = unchecked((short)(vy - 8));
            origin += new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        }
        else
        {
            origin = player.RoundToFloor(); CanDamage = (frame & 1) == 0; RequestTrail = !CanDamage;
            if (--remaining == 0)
            {
                entry = (byte)((X2ShoryukenData.Flame[entry].Flags & 128) != 0 ? X2ShoryukenData.FlameLoop : entry + 1);
                remaining = X2ShoryukenData.Flame[entry].Duration;
            }
        }
        Draw = true;
    }
}
