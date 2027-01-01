using System;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Keep the foreground composition active independently of streamed crossing lines.</summary>
[Entity("env_foreground_blend")]
public sealed class ForegroundBlend : LogicalEntity
{
    [Property] public bool Active { get; set; }

    /// <summary>Use high-priority background tiles over the lower foreground and actors.</summary>
    [Property] public bool BlendUpperBackground { get; set; }

    /// <summary>Optional player interval, inclusive on the left and exclusive on the right.
    /// With no interval, crossing inputs alone control the blend as in X1.</summary>
    [Property]
    public int MinimumPlayerX
    {
        get => GetConfigurationValue(nameof(MinimumPlayerX), 0);
        set => SetConfigurationValue(nameof(MinimumPlayerX), value);
    }

    [Property]
    public int MaximumPlayerX
    {
        get => GetConfigurationValue(nameof(MaximumPlayerX), 0);
        set => SetConfigurationValue(nameof(MaximumPlayerX), value);
    }

    internal bool UsesPlayerBand => MaximumPlayerX > MinimumPlayerX;

    // The panel releases the camera events in its sprite's post-think.
    public override bool UpdateAfterCamera => UsesPlayerBand;

    [XSharp.Serialization.NamedSnapshotOnly]
    private bool? displayedActive;

    // A band visit updates the registers for the next image. Retiring the
    // event frees its slot immediately, before those registers reach the PPU.
    internal bool DisplayedActive => Alive && Enabled && (UsesPlayerBand
        ? (displayedActive ?? Active) && (!MarkedToRemove || KilledOnOffscreen)
        : Active && !MarkedToRemove);

    protected override void OnSpawn()
    {
        displayedActive = null;
        base.OnSpawn();
    }

    protected override bool OnPreThink()
    {
        if (!base.OnPreThink()) return false;
        if (UsesPlayerBand) displayedActive = Enabled && Active;
        return true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!UsesPlayerBand || !Enabled || Engine.IsInterfaceEntity(this) ||
            Engine.Player is not { DoorHoldsCameraTriggers: false } player ||
            !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(player))) return;

        // X3 $39:B9DF/$B9FD use the same unsigned $09DD test on entry and later ticks.
        // No further camera or Y check. $BA03 restores normal layers and rearms the event.
        int x = unchecked((ushort)player.Origin.X.Floor());
        Active = x >= MinimumPlayerX && x < MaximumPlayerX;
        if (!Active) RetireForProximity();
    }

    [Input] public void StartBlend() => Active = true;
    [Input] public void StopBlend() => Active = false;

    // The subscreen contributes only where an object is present. Average in
    // five-bit space before expanding to eight bits, without saturating first.
    internal static void Composite(Span<int> foreground, ReadOnlySpan<int> objects, bool halfAdd = true)
    {
        for (int i = 0; i < foreground.Length; i++)
        {
            uint obj = (uint)objects[i];
            if ((obj >> 24) == 0) continue;
            uint tile = (uint)foreground[i];
            if ((tile >> 24) == 0)
            {
                foreground[i] = objects[i];
                continue;
            }
            uint sum = ((obj >> 3) & 0x1F1F1Fu) + ((tile >> 3) & 0x1F1F1Fu);
            // The shell alternates $42 (average) and $02 (saturated add).
            // The sixth bit of each sum marks a channel that exceeded 31.
            uint overflow = (sum & 0x202020u) >> 5;
            uint result = halfAdd ? (sum >> 1) & 0x1F1F1Fu : (sum & 0x1F1F1Fu) | overflow * 31;
            foreground[i] = unchecked((int)(0xFF000000u | (result << 3) | ((result >> 2) & 0x070707u)));
        }
    }
}
