using XSharp.Engine.Graphics;
using XSharp.Engine.Menus;
using XSharp.Engine.Stages;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.HUD;

/// <summary>A screen-space entity owned by an independently clocked interface scene.
/// Gameplay HUDs retain their existing gameplay clock; only MenuHUD opts in.</summary>
public abstract class MenuHUD : HUD
{
    [Property] public string LayoutName { get; set; } = "menu";
    [Property] public string LayerName { get; set; } = "hud";
    [Property] public int Order { get; set; }
    [Property] public bool Enabled { get; set; } = true;
    public MenuLayout MenuLayout => Engine.Stage.GetMenuLayout(LayoutName);
    protected override Vector ScreenOrigin => Vector.NULL_VECTOR;
    protected override long LifecycleFrame => MenuLayout.Frame;
    [Input] public void Enable() => Enabled = true;
    [Input] public void Disable() => Enabled = false;
    [Input] public void Show() => Visible = true;
    [Input] public void Hide() => Visible = false;
    internal virtual void ReadMenuInput(Keys keys, Keys pressed) { }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        SpawnOnNear = false;
    }
    protected override void OnPostThink()
    {
        base.OnPostThink();
        // Sprite's ordinary post phase stops during gameplay pause. Interface
        // animations have their own clock and must advance exactly once here.
        if (Engine.Paused && Alive && !MarkedToRemove) OnPostRender();
    }
    protected override void DoPhysics() { }
    public override bool IsOffscreen(VectorKind kind) => false;
    public override bool IsOffscreen(BoxKind kind) => false;
    public override bool IsInLiveArea(VectorKind kind) => true;
    public override bool IsInLiveArea(BoxKind kind) => true;
}

/// <summary>One native semantic component. It submits tile/OAM operations into the
/// scene's batch; no flattened-frame crops or gameplay actors are used.</summary>
[Entity("hud_native_menu_part")]
public sealed class NativeMenuPartHUD : MenuHUD
{
    [Property] public NativeMenuPart Part { get; set; }
    [Property] public int Slot { get; set; }
    public override void Render(IRenderTarget target)
    {
        if (Alive && Visible && Enabled && !MarkedToRemove)
            Engine.DrawNativeMenuPart(new(Part, Slot));
    }
}

[Entity("hud_panel")]
public sealed class MenuPanelHUD : MenuHUD
{
    [Property] public float X { get; set; }
    [Property] public float Y { get; set; }
    [Property] public float Width { get; set; } = 256;
    [Property] public float Height { get; set; } = 224;
    [Property] public int Color { get; set; } = 0x000000FF;
    public override void Render(IRenderTarget target)
    {
        if (Alive && Visible && Enabled && !MarkedToRemove)
            Engine.FillRectangle(MenuLayout.ToScreen(X, Y, Width, Height), XSharp.Graphics.Color.FromAbgr(Color));
    }
}

[Entity("hud_text")]
public class MenuTextHUD : MenuHUD
{
    [Property] public string Text { get; set; } = "";
    [Property] public float X { get; set; }
    [Property] public float Y { get; set; }
    [Property] public float Width { get; set; } = 240;
    [Property] public float Height { get; set; } = 24;
    [Property] public int Color { get; set; } = -1;
    [Input] public void SetText(string text) => Text = text;
    public override void Render(IRenderTarget target)
    {
        if (Alive && Visible && Enabled && !MarkedToRemove)
            Engine.DrawMenuText(Text, MenuLayout.ToScreen(X, Y, Width, Height), XSharp.Graphics.Color.FromAbgr(Color));
    }
}

[Entity("hud_button")]
public sealed class MenuButtonHUD : MenuTextHUD
{
    [Property] public Keys TriggerKey { get; set; } = Keys.SHOT;
    [Property] public bool Focused { get; set; } = true;
    [Output("OnPressed")] public event EntityEvent Pressed;
    [Input] public void Press() { if (Enabled) Pressed?.Invoke(this); }
    internal override void ReadMenuInput(Keys keys, Keys pressed)
    {
        if (Focused && Enabled && Visible && (pressed & TriggerKey) != 0) Press();
    }
}

[Entity("hud_sprite")]
public sealed class MenuSpriteHUD : MenuHUD
{
    // SpriteSheetName, InitialAnimationName and Offset are ordinary entity
    // properties. A level's precache callback prepares the authored sheet.
    protected override void OnCreateResources()
    {
        string initial = InitialAnimationName;
        base.OnCreateResources();
        // Sprite's automatic sequence discovery clears InitialAnimationName.
        // Keep the authored idle sequence when creating/recreating this HUD.
        if (!string.IsNullOrEmpty(initial)) InitialAnimationName = initial;
        else if (Animations.Count > 0) InitialAnimationName = Animations[0].Name;
    }
}

[Entity("hud_image")]
public sealed class MenuImageHUD : MenuHUD
{
    [Property] public string Asset { get; set; } = "";
    [Property] public float X { get; set; }
    [Property] public float Y { get; set; }
    [Property] public float Width { get; set; } = 256;
    [Property] public float Height { get; set; } = 224;
    public override void Render(IRenderTarget target)
    {
        if (Alive && Visible && Enabled && !MarkedToRemove)
            Engine.DrawMenuImage(Asset, X, Y, Width, Height);
    }
}
