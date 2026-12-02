using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Enemies;

/// <summary>
/// Aclanda's original animation cursor. The AI observes the last-entry flag
/// before decrementing the timer; that flag is not a renderer completion event.
/// </summary>
[Serializable]
internal sealed class AclandaAnimation : X2AnimationCursor
{
    protected override X2AnimationScript Script(byte id)
    {
        return AclandaAnimationData.Get(id);
    }
}
