using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Weather command eight writes type-three $02 parameter two
/// before the next enemy dispatch. It requests scenery pages, never OAM.</summary>
public sealed class X2StormTransfer : Entity, IX2StormTransfer
{
    internal ushort NativeSlot { get; private set; }
    internal int Page { get; private set; }
    internal int Remaining { get; private set; }
    private bool pending, releasing;
    byte IX2StormTransfer.SubmittedPage => Remaining != 0 && !pending ? (byte)(Page + 1) : (byte)0;
    public override int ControllerPriority => NativeSlot == 0 ? 0 : 100 + (NativeSlot - 0x0D18) / 64;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    [XSharp.Serialization.NotSerializable]
    public event Action<int>? TransferRequested;

    internal void Bind(SnesObjectSlot slot)
    {
        NativeSlot = slot.Address;
        Origin = slot.ApplyFractions(Origin);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        pending = releasing = false;
        Remaining = Page = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (releasing)
        {
            Kill();
            return;
        }
        if (Remaining == 0)
        {
            // $01:ACC4 compares both selector and subtype.
            if (Engine.Entities.OfType<X2StormTransfer>().Any(other =>
                other != this && (other.Alive || other.Spawning) && !other.MarkedToRemove))
            {
                Kill();
                return;
            }
            Remaining = 4;
            pending = true;
            return;
        }
        if ((ushort)Engine.Camera.EventScroll.X.Floor() >= 8192)
        {
            releasing = true;
            return;
        }
        // Group $B1, selector zero. $08:C673 advances before $08:C9B8.
        if (--Remaining == 0)
        {
            Remaining = 4;
            Page = (Page + 1) & 3;
            pending = true;
        }
        if (!pending) return;
        pending = false;
        TransferRequested?.Invoke(Page);
    }
}
