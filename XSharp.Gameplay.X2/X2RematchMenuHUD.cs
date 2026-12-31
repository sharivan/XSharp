using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Gameplay.X2;

/// <summary>One menu clock for the post-hub password and the next map.
/// The labels and panels use the engine font, independently of the level palette.</summary>
public sealed class X2StageReturnHUD : X2RematchMenuHUD
{
    public X2RematchReturn Screen { get; private set; } = new();
    public override bool OpenAuthoredMap => Screen.Finished && Screen.Selector == null;
    public override (byte Stage, byte Checkpoint)? Destination =>
        Screen.Selector?.Handoff is { } handoff ? (handoff.Stage, handoff.Checkpoint) : null;
    public override void ReturnToMap() => Screen.OpenMap(((CampaignGameManager) Engine.GameManager).Context);

    protected override void OnLayoutInput(Keys keys, Keys pressed)
    {
        Screen.Advance((CampaignGameManager) Engine.GameManager, keys, pressed, Engine.RNG.NextValue);
        if (Screen.Command is { } command)
            Engine.PlayNativeMusic(OriginalGame.X2, command);
    }

    public override void Render(IRenderTarget target)
    {
        var layout = MenuLayout;
        var (w, h) = layout.Canvas;
        int b = Screen.Brightness;
        Engine.FillRectangle(layout.ToScreen(0, 0, w, h), new Color(b, 2 * b, 5 * b));
        if (b == 0) return;
        int x = ((int) w - 256) / 2, y = ((int) h - 224) / 2;
        var text = new Color(15 * b, 17 * b, 17 * b);
        var accent = new Color(17 * b, 14 * b, 5 * b);
        var panel = new Color(3 * b, 5 * b, 9 * b);
        if (Screen.Selector is { } map)
        {
            string[] labels = ["02", "01", "?", "04", "05", "07", "03", "X", "08", "06"];
            for (int i = 0; i < labels.Length; i++)
            {
                int cx = x + 32 + i % 5 * 48, cy = y + (i < 5 ? 40 : 184);
                if (i == map.Cursor / 9)
                    Engine.FillRectangle(layout.ToScreen(cx - 22, cy - 19, 44, 38), accent);
                Engine.FillRectangle(layout.ToScreen(cx - 20, cy - 17, 40, 34), panel);
                Text(labels[i], cx - 8, cy - 8, 36, text);
            }
            Text(map.Cursor == 0x3F ? "FINAL STAGE" : map.Toggle != 0 ? "STATUS" : "STAGE SELECT",
                x + 76, y + 99, 160, text);
            return;
        }
        for (int i = 0; i < Screen.Password.Length; i++)
        {
            int cx = x + 56 + i % 4 * 48, cy = y + 35 + i / 4 * 40;
            Engine.FillRectangle(layout.ToScreen(cx - 23, cy - 19, 46, 38), panel);
            Text(Screen.Password[i].ToString(), cx - 4, cy - 8, 20, text);
        }
        Text("PASSWORD", x + 92, y + 189, 130, accent);
    }
}
