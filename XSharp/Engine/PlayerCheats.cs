namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private bool playerGodMode;

    /// <summary>Session-wide player damage protection, independent of temporary
    /// invincibility owned by doors, hurt recovery, capsules and cutscenes.
    /// The sv_god binding serializes/restores this value with console state.</summary>
    public bool PlayerGodMode
    {
        get => playerGodMode;
        set
        {
            playerGodMode = value;
            if (value) Player?.ReleaseCaptureForCheat();
        }
    }
}
