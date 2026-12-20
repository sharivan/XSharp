using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

internal static class ChameleonContact
{
    // $86:C71F and $86:C751. Local body boxes are authored facing left.
    internal static ReadOnlySpan<byte> Shapes =>
        [0,0,0,0,1,1,2,2,2,2,2,4,5,6,7,0, 0,0,0,0,0,0,1,1,2,2,2,3,3,3,0,0,
         0,3,3,3,3,3,3,3,3,3,3,3,3,3,0,0,0,0];
    internal static ReadOnlySpan<sbyte> Boxes =>
        [0,1,11,14, 7,-5,11,17, 1,-3,9,25, -3,-3,9,25,
         -4,-6,9,21, -15,-8,9,21, 11,-6,9,21, 21,-8,9,21];

    // $86:C77B ground, then the eight aerial markers. These are not aiming probes.
    internal static ReadOnlySpan<sbyte> Tongues =>
        [-46,-2,33,4, -21,15,8,20, -38,49,8,20, -31,10,15,14, -60,37,15,10,
         -39,2,19,10, -74,26,19,10, -41,-12,23,4, -80,-12,23,4];

    internal static ReadOnlySpan<byte> Damage =>
        [1,1,2,2,32,2,2,1,1,1,1,1,1,3,1,1,2,0,2,2,2,2,4,2,1,1,1,127,1,1];

    private static Box Rectangle(ReadOnlySpan<sbyte> data, int index, bool right)
    {
        int i = index * 4, x = right ? -data[i] : data[i], y = data[i + 1], w = data[i + 2], h = data[i + 3];
        return new(Vector.NULL_VECTOR, (x - w, y - h), (x + w, y + h));
    }

    internal static Box Body(byte pose) => Rectangle(Boxes, Shapes[pose], false);
    internal static Box Tongue(bool airborne, int marker, bool right) =>
        Rectangle(Tongues, airborne ? marker : 0, right);
}
