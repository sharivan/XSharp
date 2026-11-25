using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Uninfected hanging/release/three-hop cycle, $01:BE4F..C08C.</summary>
[Serializable]
internal sealed class HangedReploidMotion
{
    private int anchorX;
    private short horizontal, upward;
    private byte hop, wait;
    private bool alerted;
    internal Vector Origin { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal byte State { get; private set; }
    internal byte Step { get; private set; }
    internal byte Hop => hop;
    internal byte Wait => wait;
    internal byte Health { get; private set; } = 1;
    internal int Age { get; private set; }
    internal Direction Facing { get; private set; } = Direction.LEFT;
    internal NativeSpriteAnimation Animation { get; } = new();
    internal bool Released => State == 4;

    internal HangedReploidMotion(Vector origin)
    {
        Origin = origin;
        anchorX = origin.X.Floor();
        Set(1);
    }

    internal void Release()
    {
        if (Released) return;
        State = 4; Step = 0; Set(2);
    }

    internal byte Advance(int playerX, Func<Vector, CollisionData> collisionAt, int gravity = 64)
    {
        Age++;
        byte cue = 0;
        if (State == 0) State = 2;
        else if (State == 2)
        {
            int index = (Animation.Flags & 127) / 2;
            int offset = index switch { 0 => 1, 1 => 0, 2 => -1, _ => throw new InvalidOperationException("Invalid sway index.") };
            Origin = (anchorX + offset + (Origin.X - Origin.X.Floor()), Origin.Y);
            int distance = System.Math.Abs(playerX - Origin.X.Floor());
            if (distance < 16) Release();
            else if (distance < 64 && !alerted) { alerted = true; Set(2); }
        }
        else if (State == 4)
        {
            switch (Step)
            {
                case 0:
                    horizontal = upward = 0; Health = 8; Step = 2;
                    break;
                case 2:
                    if ((Resolve(collisionAt) & Direction.DOWN) != 0)
                    { horizontal = upward = 0; Set(3); Step = 4; }
                    else Move(gravity);
                    break;
                case 4:
                    if ((Animation.Flags & 128) != 0) Step = 6;
                    break;
                case 6:
                    Facing = playerX >= Origin.X.Floor() ? Direction.RIGHT : Direction.LEFT;
                    horizontal = (short)(384 * Facing.GetHorizontalSignal()); upward = 512;
                    hop = 0; Set(4); Step = 8;
                    break;
                case 8:
                    if ((Animation.Flags & 128) != 0) { cue = 8; Step = 10; }
                    break;
                case 10:
                    Move(gravity);
                    var contact = Resolve(collisionAt);
                    if ((contact & Direction.DOWN) != 0)
                    { cue = 9; Set(5); wait = hop == 10 ? (byte)120 : (byte)0; Step = 12; }
                    else if (contact != Direction.NONE) horizontal = 0;
                    break;
                case 12:
                    if ((Animation.Flags & 128) == 0) break;
                    if (wait != 0) { wait--; break; }
                    if (hop == 10) { Step = 6; break; }
                    hop += 5;
                    horizontal = (short)((hop == 10 ? 768 : 384) * Facing.GetHorizontalSignal());
                    upward = (short)(hop == 10 ? 896 : 512);
                    Set(4); Step = 8;
                    break;
            }
        }
        var scripts = HangedReploid.Data.Art.OriginalAnimation;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
        return cue;
    }

    private void Move(int gravity)
    {
        upward = unchecked((short)(upward - gravity));
        Origin += Velocity;
    }

    private Direction Resolve(Func<Vector, CollisionData> collisionAt)
    {
        // $06:C2FE: center (0,0), half-width 5, half-height 16.
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var fraction = Origin - Origin.RoundToFloor();
        Direction contact = Direction.NONE;
        // $08:CDE4/D14E adds the default four-pixel floor probe tolerance.
        int foot = y + 20;
        if (upward <= 0 && (Solid(x - 5, foot) || Solid(x, foot) || Solid(x + 5, foot)))
        { y = (foot & ~15) - 17; contact |= Direction.DOWN; }
        int sign = horizontal > 0 ? 1 : -1;
        int edge = x + sign * 5;
        if (horizontal != 0 && (Solid(edge, y - 14) || Solid(edge, y) || Solid(edge, y + 14)))
        { x = (edge & ~15) + (sign < 0 ? 16 : -1) - sign * 5; contact |= sign < 0 ? Direction.LEFT : Direction.RIGHT; }
        Origin = new Vector(x, y) + fraction;
        return contact;
        bool Solid(int px, int py) => collisionAt((px, py)).IsSolidBlock();
    }

    private void Set(int selector)
    {
        var scripts = HangedReploid.Data.Art.OriginalAnimation;
        Animation.Set(scripts.Table, selector, scripts.Read);
    }
}
