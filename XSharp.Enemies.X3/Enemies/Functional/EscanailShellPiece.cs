using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>$05:B98A requests two small effects through $02:D9C0.
/// The $3F:8655 selectors 10 and 11 loop on existing frames 16 and 17.</summary>
public sealed class EscanailShellPiece : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    internal static void Emit(Escanail body) => EmitPieces<EscanailShellPiece>(body, [16, 17]);
}
