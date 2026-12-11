// Generated from the pinned X1 USA ROM by extract_x1_missile_source.py.
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Gameplay.X1;
public readonly record struct X1MissileVariant(Vector Target, Vector StripStart, Box Bounds, int Strips, bool Blank);
public static class X1MissileData
{
    public static readonly X1MissileVariant[] Variants =
    [
        new(new(848, 1632), new(800, 1600), new(-52, -32, 104, 64), 6, false),
        new(new(848, 1376), new(800, 1344), new(-52, -32, 104, 64), 6, false),
        new(new(848, 1120), new(800, 1088), new(-52, -32, 104, 64), 7, false),
        new(new(904, 1120), new(896, 1088), new(-12, -32, 24, 64), 1, false),
        new(new(3312, 928), new(3200, 896), new(-116, -32, 232, 64), 22, false),
        new(new(3792, 552), new(3744, 528), new(-52, -24, 104, 48), 4, true),
    ];
    public static readonly int[] EvenColumn = [56, 58, 58, 61];
    public static readonly int[] OddColumn = [57, 59, 59, 61];
    public static readonly int[] BlankColumn = [0, 0, 0];
    public static readonly byte[] Damage = System.Convert.FromHexString("01020404200402030204010102020204030004010406060804050A7F1001");
}
