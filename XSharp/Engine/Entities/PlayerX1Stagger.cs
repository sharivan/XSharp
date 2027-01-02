using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // $81:813C saves terrain and actor contact before the player moves.
    // $88:A146 and $87:971B read this copy. $88:C1AC reads live terrain.
    [NamedSnapshotOnly] private Direction x1ImpactContacts;
    [NamedSnapshotOnly] private bool x1ImpactContactsReady;
    [NamedSnapshotOnly] private byte x1StaggerStep, x1StaggerCount, x1StaggerWindup;
    [NamedSnapshotOnly] private int x1StaggerDown;
    [NamedSnapshotOnly] private bool x1StaggerVisit;

    internal int X1StaggerRemaining => x1StaggerCount;
    internal int X1StaggerStep => x1StaggerStep;
    private bool Staggered => x1StaggerCount != 0 && EncounterHeld;

    // $81:923F requests $4A on entry, $4B on launch and $4C on landing.
    // +$17 holds images $33/$34 then $4B/$4C, never the hurt flashes.
    internal int? StaggerPoseIndex => !Staggered || x1StaggerStep == 0 || TakingDamage || Dying ? null :
        x1StaggerStep switch
        {
            2 or 8 => x1StaggerWindup < 2 ? 0 : 1,
            4 when Engine.PlayerProfile.SourceGame == OriginalGame.X1 => 2,
            6 when Engine.PlayerProfile.SourceGame == OriginalGame.X1 => 2 + (x1StaggerWindup >> 1 & 1),
            _ => 1
        };

    // +$8A remains set through the post-hit blink. A stagger neither
    // overrides that protection nor grants protection of its own.
    public bool X1StaggerBlocked => !Alive || Dying || NoClip || GodMode || TakingDamage ||
        startedRecoilProtection || x1RecoilBlink || protectedDuringActorPass || InputLocked ||
        IsCaptured || MountedVehicle != null || CrossingBossDoor || spawning || teleporting || X1VictoryActive;

    private void RecordX1ImpactContacts()
    {
        x1StaggerVisit = false;
        if (Engine.Paused || Engine.CurrentGame != OriginalGame.X1 || !Alive || NoClip) return;
        if (!EncounterHeld) x1StaggerCount = 0;
        x1ImpactContacts = PreviousHorizontalContact;
        if (WallSliding) x1ImpactContacts |= WallSideOrFacing;
        if (BlockedLeft) x1ImpactContacts |= Direction.LEFT;
        if (BlockedRight) x1ImpactContacts |= Direction.RIGHT;
        if (HasFloorContact && (!Staggered || x1StaggerStep == 0 || x1StaggerDown >= 0)) x1ImpactContacts |= Direction.DOWN;
        x1ImpactContactsReady = true;
    }

    public bool X1ImpactFloor => x1ImpactContactsReady ? (x1ImpactContacts & Direction.DOWN) != 0 : Landed;
    public bool X1ImpactSide => (x1ImpactContacts & Direction.BOTH_HORIZONTAL) != 0;
    public bool X1CurrentWallOnly => (BlockedLeft || BlockedRight || WallSliding) && !HasFloorContact;

    // $84:A008 posts action $36. Do not move X in the sender's visit.
    public void RequestX1Stagger(Entity owner, int duration)
    {
        if (duration is <= 0 or > 255 || X1StaggerBlocked) return;
        BeginEncounterHold(owner);
        if (!IsEncounterHeldBy(owner)) return;
        x1StaggerCount = (byte)duration;
        x1StaggerStep = x1StaggerWindup = 0;
        x1StaggerVisit = false;
    }

    private void AdvanceX1Stagger()
    {
        if (Engine.Paused || !x1StaggerVisit || encounterHoldOwner?.Target is not { } owner) return;
        x1StaggerVisit = false;
        if (Dying || NoClip || GodMode || TakingDamage)
        {
            EndEncounterHold(owner);
            return;
        }

        Vector before = Origin;
        bool move = false;
        switch (x1StaggerStep)
        {
            case 0:
                // $86:BA53. The impulse points away from the facing direction.
                int horizontal = Direction == Direction.RIGHT ? -138 : 138;
                jumping = WallJumping = false;
                SetState(PlayerState.FALL, 0);
                x1StaggerDown = -512;
                Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(x1StaggerDown));
                x1StaggerStep = (byte)(X1ImpactFloor ? 8 : 2);
                Engine.PlayNativeSound(OriginalGame.X1, 0x09, "Stagger", GetType().FullName);
                break;
            case 8:
                // The sign marker from the fourth advance of $4A is
                // consumed on the following visit. Launch without moving.
                if (++x1StaggerWindup == 5)
                {
                    x1StaggerStep = 4;
                    x1StaggerDown = -0x360;
                    Velocity = (Velocity.X, FixedSingle.FromSubpixels(x1StaggerDown));
                }
                break;
            case 2:
            case 4:
                if (x1StaggerStep == 2 && x1StaggerWindup < 2) x1StaggerWindup++;
                if (X1ImpactFloor)
                {
                    if (x1StaggerStep == 2)
                    {
                        x1StaggerStep = 4;
                        x1StaggerDown = -(unchecked((ushort)x1StaggerDown) >> 1);
                    }
                    else
                    {
                        x1StaggerStep = 6;
                        // The contact visit already advances $4C once.
                        x1StaggerWindup = 1;
                    }
                    Engine.PlayNativeSound(OriginalGame.X1, 0x07, "Stagger landing", GetType().FullName);
                }
                // Both contact visits integrate. The terrain pass can
                // correct Y without clearing the stored impact speed.
                x1StaggerDown += 64;
                Velocity = (Velocity.X, FixedSingle.FromSubpixels(x1StaggerDown));
                move = true;
                break;
            case 6:
                x1StaggerWindup = (byte)((x1StaggerWindup + 1) & 3);
                if (--x1StaggerCount == 0)
                {
                    EndEncounterHold(owner);
                    SetStandState();
                }
                break;
        }
        if (move)
        {
            ResetExternalVelocity();
            base.DoPhysics();
            // $84:96CC snaps the descending recoil to the floor before the
            // next $36 visit consumes the contact (Mammoth, visit 316).
            if (x1StaggerDown >= 0) ResolveExtendedFloorSnap(5, recoil: true);
        }
        ApplyFloorMotion(before);
    }
}
