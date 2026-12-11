namespace XSharp.Engine.Entities;

/// <summary>An optional source-game logic clock, including an imported replay's initial phase.</summary>
public interface ILogicClockSource
{
    byte LogicCounter { get; }
}
