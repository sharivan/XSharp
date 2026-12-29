using XSharp.Enemies.Common.Native;

namespace XSharp.Enemies.X3;

/// <summary>Zero's group $4A has its own air and dash tails. An input
/// change can select another row with the current phase in its low bits.
/// These cells advance in simulation, independently of render calls.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3ZeroPoseControl
{
    internal const int Scripts = 0x3FCC74;
    private NativeSpriteAnimation animation = new();
    private byte? selector;
    internal int Pose { get; private set; }
    internal byte Remaining => selector.HasValue ? animation.Remaining : (byte)0;

    internal void Advance(byte image, byte? action, Func<int, bool, int> read)
    {
        if (action is not byte next)
        {
            selector = null;
            Pose = image;
            return;
        }
        if (selector != next)
        {
            // $04:B967 takes an index relative to the group. The firing
            // forms are $50 selectors earlier than the normal ones.
            int resume = selector is byte old && System.Math.Abs(old - next) == 0x50 ? animation.Flags & 15 : 0;
            animation.Set(Scripts, next + resume, read);
            selector = next;
        }
        animation.Advance(0x3F0000, read);
        Pose = animation.Frame;
    }
}
