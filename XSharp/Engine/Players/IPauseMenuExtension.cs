using System;

namespace XSharp.Engine.Players;

/// <summary>A host-owned optional page. Registration and Precache run during level loading.
/// Render paints a 115-by-192 ARGB canvas and must not perform asset IO or advance gameplay.
/// The engine owns navigation, clipping, input isolation and the X3 slide clock.</summary>
public interface IPauseMenuExtension
{
    void Precache(BaseEngine engine)
    {
    }
    void Update(BaseEngine engine, Keys held, Keys pressed);
    void Render(Span<uint> pixels, int width, int height);
    string CaptureState()
    {
        return "";
    }

    void RestoreState(string state)
    {
        if (state != "")
            throw new ArgumentException("This pause page has no persisted state.");
    }
}
