namespace XSharp.Engine.Entities;

public partial class Player
{
    public bool GodMode { get => Engine.PlayerGodMode; set => Engine.PlayerGodMode = value; }
    /// <summary>Effective damage immunity. Invincible alone is the temporary
    /// gameplay state and must remain safe for scene controllers to save/restore.</summary>
    public bool IsDamageImmune => GodMode || Invincible || NoClip;
    protected override bool IgnoreDamage => GodMode || NoClip;

    internal void ReleaseCaptureForCheat()
    {
        if (captureOwner is not null) ReleaseCaptureCore(true);
    }
}
