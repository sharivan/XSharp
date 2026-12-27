using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
public readonly record struct X2PlayerAnimationState(byte Remaining, byte Flags, byte FrameFlags, ushort ScriptAddress);

/// <summary>Player sprite-00 animation, shared script aliases and pending graphics flag; no visual/audio device.</summary>
[Serializable]
public sealed class X2PlayerAnimationClock
{
    private NativeAnimation animation = new(0, 73);
    private byte frameFlags = 128;
    private byte previousCountdown;
    public X2PlayerAnimationState State => new(animation.Remaining, animation.Flags, frameFlags, animation.Address);
    public void Set(byte id)
    {
        _ = X2PlayerAnimationData.Get(id);
        previousCountdown = animation.Remaining;
        animation.Set(0, id);
        frameFlags = (byte) (animation.Frame | 128);
    }
    public void Advance()
    {
        if (animation.Advance())
            frameFlags = (byte) (animation.Frame | 128);
    }
    /// <summary>Caller-side phase preservation when swapping a moving player's shooting animation.</summary>
    public void RestorePreviousCountdown()
    {
        animation.SetCountdown(previousCountdown);
    }

    /// <summary>One-time native snapshot import; subsequent updates use controller/graphics commands.</summary>
    public void ImportInitialState(ushort scriptAddress, byte remaining, byte nativeFrameFlags)
    {
        var restored = new NativeAnimation();
        restored.Restore(0, X2PlayerAnimationData.Find(scriptAddress), scriptAddress, remaining);
        if ((nativeFrameFlags & 127) != (restored.Frame & 127))
            throw new ArgumentException("Frame does not match the native script entry.", nameof(nativeFrameFlags));
        animation = restored;
        frameFlags = nativeFrameFlags;
        previousCountdown = remaining;
    }
    public void ApplyGraphicsUpdate(byte flags)
    {
        if (flags != frameFlags && flags != (frameFlags & 127))
            throw new ArgumentException("A graphics update can only consume the pending flag.", nameof(flags));
        frameFlags = flags;
    }
}
