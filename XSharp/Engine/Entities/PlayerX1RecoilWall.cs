namespace XSharp.Engine.Entities;

public partial class Player
{
    // X1 USA $81:865A returns after initialization. Subsequent recoil
    // visits test held sides against the saved contact mask at $81:86D3.
    // This precedes the marker test and needs no new blocked event.
    // X2 $08:9A4D and X3 $04:86B6 perform the same saved-mask test.
    private Direction RecoilWallSide
    {
        get
        {
            if (!TakingDamage || TakingDamageFrameCounter < 2 || !UsesNativeRecoil || NoClip || Engine.Paused)
                return Direction.NONE;
            Direction contact = PreviousHorizontalContact;
            if (PressingLeft && (contact & Direction.LEFT) != 0 ||
                PressingRight && (contact & Direction.RIGHT) != 0)
                return PressingLeft ? Direction.LEFT : Direction.RIGHT; // $81:9576 gives Left priority.
            return Direction.NONE;
        }
    }

    // Keep recoil physics through $81:86EF. The new wall controller
    // initializes next visit, using the contact from this final sweep.
    private void FinishRecoilAtWall(Direction side)
    {
        RecoverBodyBarrier();
        MakeInvincible(60, true);
        startedRecoilProtection = true;
        wallSlideFrameCounter = 0;
        Direction = side;
        SetState(PlayerState.WALL_SLIDE, side, 0);
        TakingDamageFrameCounter = 0;
    }
}
