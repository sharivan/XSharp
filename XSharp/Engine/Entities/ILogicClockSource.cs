namespace XSharp.Engine.Entities;

/// <summary>An optional source-game logic clock, including an imported replay's initial phase.</summary>
public interface ILogicClockSource
{
    byte LogicCounter { get; }
}

/// <summary>Optional X2 modules can restore the phase of $09CC before their first gameplay update.</summary>
public interface IX2LogicClockReceiver
{
    void AlignLogicClock(byte counter);
}
