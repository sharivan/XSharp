using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

/// <summary>Charged weapon17 ($02:B04C). Player5C/5E owns motion; this actor
/// follows integer XY, alternates enemy contact and advances its own flame clock.</summary>
[Serializable]
public sealed class X2SpeedBurnerAuraControl
{
    private NativeAnimation animation = new();
    private bool inhibit;
    [XSharp.Serialization.NamedSnapshotOnly] private byte upperInhibit;
    public bool Alive {get;private set;}
    public bool Visible {get;private set;}
    public bool CanDamage => Alive && !inhibit && upperInhibit == 0;
    public byte Image=>animation.Frame;
    public byte Remaining => animation.Remaining;
    public bool LoopMarker => animation.Marker;
    public byte PalettePhase=>(byte)(animation.Flags&15);
    public bool BubbleRequested {get;private set;}
    public readonly record struct State(byte Routine, byte ContactGate, ushort AnimationScript,
        byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame);

    // $02:B0C0..B0C2 writes $0A to both bytes. The occupied exit
    // does not advance the script or follow the player a final time.
    public State Snapshot => new(Alive ? (byte)2 : (byte)10,
        Alive ? (byte)(upperInhibit | (inhibit ? 1 : 0)) : (byte)10,
        animation.Address, animation.Remaining, animation.Flags, animation.Frame);
    public void Begin(bool submerged)
    {
        Alive = true;
        Visible = !submerged;
        inhibit = submerged;
        upperInhibit = 0;
        animation.Set(0x26, 0);
        BubbleRequested = false;
    }

    public void Step(bool playerBurning, bool submerged, long frame) =>
        Step(playerBurning, submerged, frame, 1);

    public void Step(bool playerBurning, bool submerged, long frame, byte waterGate)
    {
        BubbleRequested = false;
        if (!Alive) return;
        if (!playerBurning) { Alive = Visible = false; return; }

        inhibit = !inhibit;
        animation.Advance();
        Visible = !submerged;
        if (submerged)
        {
            // $02:B0F9 stores A, including the low byte of the dynamic
            // waterline. $02:B0CD toggles only bit zero on the next visit.
            inhibit = (waterGate & 1) != 0;
            upperInhibit = (byte)(waterGate & 0xFE);
            BubbleRequested = (frame & 1) == 0;
        }
    }
}
