namespace XSharp.Engine.Entities;

/// <summary>Lets a captor reserve Start for a scripted part of a capture.</summary>
public interface ICapturePausePolicy
{
    bool BlocksPause { get; }
}
