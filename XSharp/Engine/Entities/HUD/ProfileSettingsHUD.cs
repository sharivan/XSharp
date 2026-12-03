using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.HUD;

[Entity("hud_settings_panel")]
public sealed class ProfileSettingsPanelHUD : MenuPanelHUD
{
    [Property] public bool Selection { get; set; }
    public override void Render(IRenderTarget target)
    {
        if (!Alive || !Visible || !Enabled || MarkedToRemove) return;
        if (!Engine.DrawNativeSettingsPanel(this)) base.Render(target);
    }
}

[Entity("hud_settings_text")]
public sealed class ProfileSettingsTextHUD : MenuTextHUD
{
    [Property] public bool Selected { get; set; }
    public override void Render(IRenderTarget target)
    {
        if (!Alive || !Visible || !Enabled || MarkedToRemove) return;
        if (!Engine.DrawNativeSettingsText(this)) base.Render(target);
    }
}
