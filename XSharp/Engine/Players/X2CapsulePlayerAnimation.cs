using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Native08:B613 and03:EB28 animation boundaries. Flags are tested
/// before advancing the animation, including the one-update crystal/sound marker.</summary>
[Serializable]
public sealed class X2CapsulePlayerAnimation(bool crystal = false)
{
    private readonly bool crystal = crystal;
    private int entry = -1;
    private byte remaining;
    private bool finished;
    public readonly record struct State(bool Crystal, int Entry, byte Remaining, bool Finished);
    public readonly record struct Update(bool Draw, byte Image = 0, bool CrystalAndSound = false, bool Finished = false);
    private X2CapsulePlayerData.Entry[] Entries => crystal ? X2CapsulePlayerData.Crystal : X2CapsulePlayerData.Celebration;
    public State Snapshot => new(crystal, entry, remaining, finished);
    public bool Presenting => entry >= 0 && !finished;
    public Update Advance()
    {
        if (finished) return default;
        if (entry < 0)
        {
            entry = 0; remaining = Entries[0].Duration;
            return new(!crystal, Entries[0].Image);
        }
        if ((Entries[entry].Flags & 128) != 0)
        { finished = true; return new(false, Finished: true); }
        bool marker = !crystal && (Entries[entry].Flags & 1) != 0;
        if (--remaining == 0) remaining = Entries[++entry].Duration;
        return new(true, Entries[entry].Image, marker);
    }
    public void Restore(State state)
    {
        bool valid = state.Entry == -1 ? state.Remaining == 0 && !state.Finished :
            state.Entry >= 0 && state.Entry < Entries.Length && state.Remaining >= 1 &&
            state.Remaining <= Entries[state.Entry].Duration && (!state.Finished || (Entries[state.Entry].Flags & 128) != 0);
        if (state.Crystal != crystal || !valid) throw new ArgumentException("Invalid capsule player animation snapshot.");
        entry = state.Entry; remaining = state.Remaining; finished = state.Finished;
    }
}
