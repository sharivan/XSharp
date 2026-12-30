namespace XSharp.Engine.Parity;

/// <summary>
/// X3 USA collision lookup through the final RTS at $04:BEBF. The
/// direct entry ($BE53) reads the actor from D. The indexed entry
/// ($BE62) takes X and expects the scratch page already selected.
/// </summary>
internal readonly record struct X3TerrainLookupClock(bool Direct, bool WideIndex, sbyte OffsetX, sbyte OffsetY)
{
    public int CpuMasterCycles
    {
        get
        {
            // PHD, PHX, PHP and both width changes. A wide index adds
            // a byte on both PHX and PLX. The direct entry also transfers
            // D to X, clears D and branches to the common body.
            int clocks = 118 + (WideIndex ? 16 : 0) + (Direct ? 88 : 0);
            // The two signed offsets are extended independently. On
            // each negative axis the untaken BPL saves six clocks and
            // the decrement of the high byte costs 38.
            clocks += 732 + (OffsetX < 0 ? 32 : 0) + (OffsetY < 0 ? 32 : 0);
            // $BF2F room and tile lookup, collision column read,
            // restoration of the saved registers and the outer RTS.
            return clocks + 910 + 286 + 134;
        }
    }
}
