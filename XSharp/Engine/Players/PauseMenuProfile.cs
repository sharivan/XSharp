using System;
using System.Collections.Immutable;
using XSharp.Engine.Content;
using XSharp.Engine.Menus;
using XSharp.Graphics;

namespace XSharp.Engine.Players;

/// <summary>Pause presentation policy, independent of the stage's source game.
/// Custom presentation remains available for authored games.</summary>
public record PauseMenuProfile
{
    public static PauseMenuProfile Custom { get; } = new();
    public static PauseMenuProfile X1 { get; } = new MegaManXPauseMenuProfile();
    public static PauseMenuProfile X2 { get; } = new MegaManX2PauseMenuProfile();
    public static PauseMenuProfile X3 { get; } = new MegaManX3PauseMenuProfile();
    public string Name { get; init; } = "custom";
    public virtual OriginalGame? SourceGame => null;
    /// <summary>Zero is not a playable controller yet. Page extensions never enable character switching.</summary>
    public bool ZeroSelectionEnabled => false;
    /// <summary>Reflow native panels in the actual window viewport, independently of the game camera.
    /// Original keeps the source composition centered for native comparisons.</summary>
    public NativePauseLayoutMode NativeLayout { get; init; } = NativePauseLayoutMode.Responsive;
    /// <summary>Optional host pages, identified by stable asset/script names rather than CLR types.</summary>
    public ImmutableArray<PauseMenuExtensionPage> ExtensionPages { get; init; } = [];
    /// <summary>Custom menus change pages immediately; native X3 supplies its original displacement.</summary>
    public virtual PauseMenuPageSlide ExtensionSlide => new(0, 0);
    public string Title { get; init; } = "Equipment";
    public string BusterLabel { get; init; } = "Buster";
    public string ResumeLabel { get; init; } = "Start: Resume";
    /// <summary>Offer the engine's HUD settings layout on the right shoulder.
    /// Explicit host extension pages retain their own routing.</summary>
    public bool SettingsEnabled { get; init; } = true;
    public Color Panel { get; init; } = new(19, 26, 38, 255);
    public Color Selection { get; init; } = new(49, 78, 111, 255);
    public Color Text { get; init; } = Color.White;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(BusterLabel) ||
            string.IsNullOrWhiteSpace(ResumeLabel))
            throw new ArgumentException("Invalid pause menu profile.");
        ExtensionSlide.Validate();
        if (!Enum.IsDefined(NativeLayout))
            throw new ArgumentException("Invalid native menu layout.");
        if (ExtensionPages.IsDefault || ExtensionPages.Length > 32)
            throw new ArgumentException("Missing extension page collection.");
        var names = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal) { "equipment", "zero" };
        foreach (var page in ExtensionPages)
        {
            if (page == null || string.IsNullOrWhiteSpace(page.Id) || page.Id != page.Id.Trim() ||
                string.IsNullOrWhiteSpace(page.Title) || !names.Add(page.Id))
                throw new ArgumentException("Invalid, reserved or duplicate pause extension page.");
        }
    }
    public static PauseMenuProfile FromName(string name)
    {
        return name?.Trim().ToLowerInvariant() switch
        {
            null or "" or "custom" => Custom,
            "x1" => X1,
            "x2" => X2,
            "x3" => X3,
            _ => throw new ArgumentException($"Unknown pause menu profile '{name}'.", nameof(name))
        };
    }
}

public sealed record MegaManXPauseMenuProfile : PauseMenuProfile
{
    public MegaManXPauseMenuProfile()
    {
        Name = "x1";
    }
    public override OriginalGame? SourceGame => OriginalGame.X1;
}
public sealed record MegaManX2PauseMenuProfile : PauseMenuProfile
{
    public MegaManX2PauseMenuProfile()
    {
        Name = "x2";
    }
    public override OriginalGame? SourceGame => OriginalGame.X2;
}
public sealed record MegaManX3PauseMenuProfile : PauseMenuProfile
{
    public MegaManX3PauseMenuProfile()
    {
        Name = "x3";
    }
    public override OriginalGame? SourceGame => OriginalGame.X3;
    // USA ROM $00:C996..C9EC: move BG1 by three pixels, clamp at -$73, return to zero.
    public override PauseMenuPageSlide ExtensionSlide => new(115, 3);
}
