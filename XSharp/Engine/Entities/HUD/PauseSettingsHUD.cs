using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.HUD;

/// <summary>Settings navigation lives in the interface entity domain. All visible
/// controls are ordinary hud_panel/hud_text entities in the same layout.</summary>
[Entity("hud_pause_settings")]
public sealed class PauseSettingsHUD : MenuHUD
{
    public int Slide { get; internal set; }
    public bool Open { get; internal set; }
    public int Section { get; internal set; }
    public int Selection { get; internal set; }
    public int CaptureAction { get; internal set; } = -1;
    public bool CaptureGamepad { get; internal set; }
    public int CaptureDelay { get; internal set; }
    public string Notice { get; internal set; } = "";
    protected override void OnThink()
    {
        base.OnThink();
        if (CaptureDelay > 0) CaptureDelay--;
    }
    public override void Render(IRenderTarget target) { }
}
