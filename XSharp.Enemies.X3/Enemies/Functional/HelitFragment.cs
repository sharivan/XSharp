using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

public sealed class HelitFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $07:AB02 requests selectors 3..5 in order, without a random orientation.
    internal static void Emit(Helit body) => EmitPieces<HelitFragment>(body, [10, 11, 12]);
}
