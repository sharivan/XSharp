using System;
using System.Linq;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>A precached CGRAM sequence with explicit spatial activation; no ROM access during play.</summary>
[Entity("env_palette_animation")]
public sealed class PaletteAnimation : LogicalEntity
{
    private PaletteAnimationData data;
    private PaletteSequenceControl clock = new();
    [XSharp.Serialization.NotSerializable] private Palette lastForeground, lastBackground;
    [Property] public string Program { get; set; }
    [Property] public Box ActivationBounds { get; set; } = new(0, 0, 32767, 32767);
    [Property] public bool GateByCamera { get; set; }
    [Property] public bool InitializeImmediately { get; set; }
    [Property] public bool RetireBeforeLeftBoundary { get; set; }
    [Property] public bool AffectForeground { get; set; } = true;
    [Property] public bool AffectBackground { get; set; } = true;
    [Property] public bool StartEnabled { get; set; } = true;
    public int AnimationFrame => clock.Frame;
    public int Remaining => clock.Remaining;
    protected override bool AutomaticallyRetireOffscreen => false;
    [Precache] internal static void Precache() { }
    internal void Prepare(PaletteAnimationData definition) { definition.Validate(); data = definition; }
    [Input] public void Reset() { clock.Reset(); lastForeground = lastBackground = null; }
    protected override void OnSpawn()
    {
        base.OnSpawn(); Enabled = StartEnabled; KillOnOffscreen = false; CheckTouchingEntities = false; Reset();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Engine.Entities.OfType<PaletteAnimation>().Any(e => e != this && e.Alive && !e.MarkedToRemove && e.Program == Program)) Kill();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || data == null) return;
        var player = Engine.Player;
        var point = GateByCamera ? Engine.Camera.LeftTop : player?.Origin ?? Vector.NULL_VECTOR;
        if (clock.Started && RetireBeforeLeftBoundary && point.X < ActivationBounds.Left) { RetireForProximity(); return; }
        bool inside = point.X >= ActivationBounds.Left && point.X < ActivationBounds.Right &&
            (GateByCamera || point.Y >= ActivationBounds.Top && point.Y < ActivationBounds.Bottom);
        bool changed = clock.Advance(data, !clock.Started && InitializeImmediately || inside && player is { Alive: true } && player.Health > 0);
        if (!clock.Started) return;
        var foreground = Engine.ForegroundPalette; var background = Engine.BackgroundPalette;
        if (AffectForeground && (changed || foreground != lastForeground)) Apply(foreground);
        if (AffectBackground && (changed || background != lastBackground) && (!AffectForeground || background != foreground)) Apply(background);
        lastForeground = foreground; lastBackground = background;
    }
    private void Apply(Palette palette)
    {
        if (palette == null) return;
        var raw = data.Frames[clock.Frame].Colors;
        // Preserve every transparent tile-bank entry. CGRAM itself has no alpha.
        var colors = new Color[raw.Length];
        for (int i = 0; i < raw.Length; i++)
            colors[i] = new((byte)((raw[i] & 31) << 3), (byte)((raw[i] >> 5 & 31) << 3),
                (byte)((raw[i] >> 10 & 31) << 3), (byte)(((data.FirstColor + i) & 15) == 0 ? 0 : 255));
        palette.SetColors(data.FirstColor, colors);
    }
}
