using System;
using XSharp.Graphics;

namespace XSharp.Engine.Players;

/// <summary>Appearance and labels for the engine's equipment menu.</summary>
public sealed record PauseMenuProfile
{
    public string Title { get; init; } = "Equipment";
    public string BusterLabel { get; init; } = "Buster";
    public string ResumeLabel { get; init; } = "Start: Resume";
    public Color Panel { get; init; } = new(19, 26, 38, 255);
    public Color Selection { get; init; } = new(49, 78, 111, 255);
    public Color Text { get; init; } = Color.White;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(BusterLabel) ||
            string.IsNullOrWhiteSpace(ResumeLabel))
            throw new ArgumentException("Invalid pause menu profile.");
    }
}
