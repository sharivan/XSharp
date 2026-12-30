using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X2 USA08:B43A..B521. Player action42, including the brief
/// backwards displacement before horizontal speed is cleared.</summary>
[Serializable]
public sealed class X2ShoryukenActionControl
{
    public enum Phase { Begin, Prepare, Diagonal, Rise, Fall, Land, Complete }
    [Serializable]
    public readonly record struct State(Phase Phase, bool Right, short Vx, short Vy, byte Entry, byte Remaining);
    public readonly record struct Update(byte Image, Vector Velocity, Vector Motion, bool EmitWeapon = false, bool Complete = false);
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Complete;
    private X2ShoryukenData.Entry[] Script => Snapshot.Phase switch
    {
        Phase.Begin or Phase.Prepare => X2ShoryukenData.Prepare,
        Phase.Diagonal or Phase.Rise => X2ShoryukenData.Rise,
        Phase.Fall => X2ShoryukenData.Fall,
        _ => X2ShoryukenData.Land
    };
    public byte Image => Script[Snapshot.Entry].Image;
    private byte Flags => Script[Snapshot.Entry].Flags;
    public X2ShoryukenActionControl(bool right, Vector retainedVelocity = default)
    {
        Snapshot = new(Phase.Begin, right, unchecked((short)(retainedVelocity.X.RawValue >> 8)),
            unchecked((short)(-retainedVelocity.Y.RawValue >> 8)), 0, 0);
    }

    public Update Advance(bool landed, short terminalUpwardVelocity = -1536) =>
        Advance(landed, terminalUpwardVelocity, X2ShoryukenData.VerticalDeceleration);

    internal Update Advance(bool landed, short terminalUpwardVelocity, int gravity)
    {
        bool emit = false; Vector motion = default;
        switch (Snapshot.Phase)
        {
            case Phase.Begin: Select(Phase.Prepare); break;
            case Phase.Prepare:
                if ((Flags & 128) == 0) TickAnimation();
                else
                {
                    Snapshot = Snapshot with { Vx = (short)(Snapshot.Right ? X2ShoryukenData.InitialVx : -X2ShoryukenData.InitialVx), Vy = (short)X2ShoryukenData.InitialVy };
                    Select(Phase.Diagonal); emit = true;
                }
                break;
            case Phase.Diagonal:
                Accelerate(true, gravity); motion = Velocity;
                if (Snapshot.Right ? Snapshot.Vx < 0 : Snapshot.Vx >= 0)
                    Snapshot = Snapshot with { Phase = Phase.Rise, Vx = 0 };
                break;
            case Phase.Rise:
                Accelerate(false, gravity); motion = Velocity;
                if (Snapshot.Vy < 0) Select(Phase.Fall);
                break;
            case Phase.Fall:
                if (landed) Select(Phase.Land);
                else
                {
                    Accelerate(false, gravity); motion = Velocity;
                    // Native clamp follows integration and writes only +1D.
                    // Retaining +1C produces a bounded fractional speed cycle.
                    int terminalHigh = terminalUpwardVelocity >> 8;
                    if (terminalHigh >= (Snapshot.Vy >> 8))
                        Snapshot = Snapshot with { Vy = unchecked((short)((terminalHigh << 8) | (Snapshot.Vy & 255))) };
                }
                break;
            case Phase.Land:
                if ((Flags & 128) == 0) TickAnimation();
                else { Snapshot = Snapshot with { Phase = Phase.Complete }; return new(Image, Velocity, default, Complete: true); }
                break;
            case Phase.Complete: return default;
            default: throw new InvalidOperationException("Invalid Shoryuken phase.");
        }
        return new(Image, Velocity, motion, emit);
    }
    private Vector Velocity => new(FixedSingle.FromSubpixels(Snapshot.Vx), FixedSingle.FromSubpixels(-Snapshot.Vy));
    private void Accelerate(bool horizontal, int gravity)
    {
        Snapshot = Snapshot with
        {
            Vy = unchecked((short)(Snapshot.Vy - gravity)),
            Vx = horizontal ? unchecked((short)(Snapshot.Vx + (Snapshot.Right ? -X2ShoryukenData.HorizontalDeceleration : X2ShoryukenData.HorizontalDeceleration))) : Snapshot.Vx
        };
    }
    private void Select(Phase phase) { Snapshot = Snapshot with { Phase = phase, Entry = 0 }; Snapshot = Snapshot with { Remaining = Script[0].Duration }; }
    private void TickAnimation()
    {
        byte remaining = (byte)(Snapshot.Remaining - 1); byte entry = Snapshot.Entry;
        if (remaining == 0) { entry++; remaining = Script[entry].Duration; }
        Snapshot = Snapshot with { Entry = entry, Remaining = remaining };
    }
    public void Restore(State state)
    {
        if (!Enum.IsDefined(state.Phase)) throw new ArgumentException("Invalid Shoryuken phase.");
        var old = Snapshot; Snapshot = state;
        if (state.Entry >= Script.Length || (state.Phase == Phase.Begin ? state.Remaining != 0 : state.Remaining == 0 || state.Remaining > Script[state.Entry].Duration))
        { Snapshot = old; throw new ArgumentException("Invalid Shoryuken animation clock."); }
    }
}
