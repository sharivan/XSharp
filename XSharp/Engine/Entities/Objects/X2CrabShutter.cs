using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>X2 $2A:EECD. The entrance and exit sensors operate the same three solid maps.</summary>
internal sealed class X2CrabShutter : Entity
{
    private enum Phase : byte { Entrance, Opening, Exit, Closing, Release }
    private Phase phase;
    private int remaining, delay;

    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    [Precache] internal static void Precache() { }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    internal bool TryReserve(Vector position)
    {
        if (!Engine.UseOriginalObjectSlots) return true;
        if (!X2VerticalDoor.StageObjects(Engine).TryReserveUntilDeath(this, out var slot)) return false;
        CameraEventSlotAddress = slot.Address;
        Origin = slot.ApplyFractions(position);
        return true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites || Engine.Paused) return;
        if (phase == Phase.Release)
        {
            Kill(); // $00:DB5C frees the slot, leaving the event consumed.
            return;
        }

        if (phase is Phase.Entrance or Phase.Exit)
        {
            if (Engine.Player is not { Alive: true, MarkedToRemove: false, NoClip: false } player) return;
            // $06:E68B/E68F. A shared edge counts at $08:D865.
            int x = Origin.X.Floor() + (phase == Phase.Entrance ? -16 : 80);
            int y = Origin.Y.Floor();
            var box = player.Hitbox.RoundOriginToFloor();
            if (box.Left > x + 8 || box.Right < x - 8 || box.Top > y + 20 || box.Bottom < y - 20) return;
            phase = phase == Phase.Entrance ? Phase.Opening : Phase.Closing;
            remaining = 3;
            delay = 2; // The next dispatch seeds one. The following one decrements it.
            return;
        }

        if (--delay != 0) return;
        bool opening = phase == Phase.Opening;
        var position = Origin.RoundToFloor() + (0, (opening ? remaining - 2 : 2 - remaining) * 16);
        Engine.PlayNativeSound(OriginalGame.X2, 0x0C, "Passage shutter", nameof(X2CrabShutter));
        var layout = Engine.World.ForegroundLayout;
        if (layout.GetSceneFrom(position) != null)
            layout.SetMapLocal(position, Engine.ResolveLevelMap("ForegroundTilemap", opening ? 10 : 3));
        delay = 8;
        if (--remaining == 0)
            phase = opening ? Phase.Exit : Phase.Release;
    }
}
