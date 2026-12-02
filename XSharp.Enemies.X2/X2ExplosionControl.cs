using XSharp.Engine.Entities.Enemies;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Small dispatcher 02, X2 USA $01:E68F..E6BD; completion is tested after animation advances.</summary>
[Serializable]
internal sealed class X2ExplosionControl
{
    internal X2AnimationCursor Animation { get; private set; } = new ExplosionAnimation();
    public X2ExplosionControl() => Reset();
    internal void Reset()
    {
        Animation.Set(5);
    }

    internal bool Step(bool previouslyVisible)
    {
        if (!previouslyVisible)
            return false;
        Animation.Advance();
        return !Animation.EndMarker;
    }

    [Serializable]
    private sealed class ExplosionAnimation : X2AnimationCursor
    {
        private static readonly X2AnimationScript Explosion = new(0xA982,
            [new(1, 0, 5), new(2, 0, 6), new(3, 0, 5), new(3, 0, 7), new(3, 0, 8), new(3, 0, 9), new(3, 0, 10), new(2, 0, 11), new(2, 0, 13), new(2, 128, 13)], 9);
        protected override X2AnimationScript Script(byte id)
        {
            return id == 5 ? Explosion : throw new ArgumentOutOfRangeException(nameof(id));
        }
    }
}
