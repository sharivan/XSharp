namespace XSharp.Engine.Entities.Objects;

/// <summary>A precached sprite with no gameplay controller. It can represent a
/// static pose or an animation in gameplay, menus, demonstrations and cutscenes.</summary>
[Entity("prop_sprite")]
public class PropSprite : Sprite
{
    protected override void OnCreateResources()
    {
        string initial = InitialAnimationName;
        base.OnCreateResources();
        if (!string.IsNullOrEmpty(initial)) InitialAnimationName = initial;
        else if (Animations.Count > 0) InitialAnimationName = Animations[0].Name;
    }
}
