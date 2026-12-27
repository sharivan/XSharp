using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Objects;

/// <summary>A precached sprite with no gameplay controller. It can represent a
/// static pose or an animation in gameplay, menus, demonstrations and cutscenes.</summary>
[Entity("prop_sprite")]
public class PropSprite : Sprite, IEnableDisable
{
    // Use the existing placement data so legacy props retain their serialized layout.
    [Property]
    public string AnimationAsset
    {
        get => GetConfigurationValue(nameof(AnimationAsset), string.Empty);
        set
        {
            if (ResourcesCreated && !string.Equals(value, AnimationAsset, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("A loaded prop cannot change its animation asset.");
            SetConfigurationValue(nameof(AnimationAsset), value);
        }
    }

    [Property]
    public string AnimationTag
    {
        get => GetConfigurationValue(nameof(AnimationTag), string.Empty);
        set
        {
            if (ResourcesCreated && value != AnimationTag)
                throw new InvalidOperationException("Use PlayAnimation to change the current tag.");
            SetConfigurationValue(nameof(AnimationTag), value);
        }
    }

    /// <summary>Emits the tag name at a finite end or each loop boundary.</summary>
    [Output("OnAnimationEnd"), XSharp.Serialization.NotSerializable]
    public event Action<PropSprite, string> AnimationCompleted;

    /// <summary>Read the same optional key-values in the editor and the package loader.
    /// A missing asset preserves legacy sheet selection. A missing tag selects the first sequence.</summary>
    public static (string Asset, string Tag) ReadAnimationBinding(JsonElement properties)
    {
        if (properties.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Expected a prop_sprite property object.");

        // EntitySchema accepts numeric projections for some strings. Asset references
        // and tag names must be unambiguous and retain the exact authored spelling.
        string asset = null, tag = null;
        bool seenAsset = false, seenTag = false;
        foreach (var entry in properties.EnumerateObject())
        {
            bool isAsset = entry.Name.Equals(nameof(AnimationAsset), StringComparison.OrdinalIgnoreCase);
            if (!isAsset && !entry.Name.Equals(nameof(AnimationTag), StringComparison.OrdinalIgnoreCase))
                continue;
            if (entry.Value.ValueKind is not (JsonValueKind.String or JsonValueKind.Null) || (isAsset ? seenAsset : seenTag))
                throw new InvalidDataException($"Expected one string value for prop_sprite '{entry.Name}'.");

            string value = entry.Value.GetString();
            if (string.IsNullOrWhiteSpace(value)) value = null;
            if (isAsset)
            {
                seenAsset = true;
                asset = value;
            }
            else
            {
                seenTag = true;
                tag = value;
            }
        }
        if (asset == null && tag != null)
            throw new InvalidDataException("prop_sprite AnimationTag requires an AnimationAsset.");
        if (asset != null && !SpriteAnimationManifest.IsEntryName(asset))
            throw new InvalidDataException($"Invalid animation asset '{asset}'. Expected animations/name.xanim.");
        return (asset, tag);
    }

    // The sheet registry is ordinal while level archive paths are case-insensitive.
    internal static string LevelSheetName(string asset) => "prop_sprite:" + asset.ToUpperInvariant();

    private bool HasLevelAnimation => !string.IsNullOrWhiteSpace(AnimationAsset);

    // Imported atlases already contain final RGBA colors, including per-frame palette changes.
    // Passing an indexed palette to DX9 would reinterpret each red channel as a palette index.
    public override Palette Palette
    {
        get => HasLevelAnimation ? null : base.Palette;
        set => base.Palette = value;
    }

    protected override bool ContactsEnabledByDefault => !HasLevelAnimation && base.ContactsEnabledByDefault;

    protected override void OnCreateResources()
    {
        string initial = InitialAnimationName;
        if (HasLevelAnimation)
        {
            SpriteSheet = Engine.GetSpriteSheetByName(LevelSheetName(AnimationAsset))
                ?? throw new InvalidOperationException($"Animation asset '{AnimationAsset}' was not precached.");
            initial = AnimationTag;
        }

        base.OnCreateResources();
        if (!string.IsNullOrEmpty(initial)) InitialAnimationName = initial;
        else if (Animations.Count > 0) InitialAnimationName = Animations[0].Name;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (!HasLevelAnimation) return;

        // Keep decorative art at its authored pivot even without a floor.
        Static = true;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);
        AnimationCompleted?.Invoke(this, animation.FrameSequenceName);
    }

    [Input]
    public void PlayAnimation(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) tag = InitialAnimationName;
        if (string.IsNullOrEmpty(tag) || GetAnimationIndexByName(tag) < 0)
            throw new ArgumentException($"Unknown prop animation '{tag}'.", nameof(tag));

        SetCurrentAnimationByName(tag, 0);
        Enable();
    }

    [Input] public void RestartAnimation() => PlayAnimation(CurrentAnimationName);
    [Input] public void PauseAnimation() => Animating = false;
    [Input] public void ResumeAnimation() => Animating = true;

    bool IEnableDisable.Enabled
    {
        get => Visible;
        set => Visible = Animating = value;
    }

    [Input] public void Enable() => Visible = Animating = true;
    [Input] public void Disable() => Visible = Animating = false;
    [Input] public void Toggle() => Visible = Animating = !Visible;
}
