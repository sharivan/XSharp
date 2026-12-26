using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;

namespace XSharp.Engine.Entities.Enemies;

public abstract partial class Enemy
{
    protected void EmitX3RoomDefeatSmoke(X3DefeatSchedule schedule, int visit, bool driftRight)
    {
        // $3F:E249..E252 samples the current phase before the independent
        // burst divider. $3F:E2FC uses $09CC, including its imported phase.
        if (visit <= schedule.PaletteVisit || schedule.Phase(visit) >= 3 ||
            Engine.CurrentLevelPackage is { Game: OriginalGame.X3, Stage: 0 })
            return;
        byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
        if ((clock & 3) == 0)
            EmitMovingDefeatSmoke(driftRight);
    }

    private protected void EmitMovingDefeatSmoke(bool driftRight)
    {
        // X2 $2A:C0E3 and X3 $3F:E303 reserve $09/$80 before drawing either offset.
        // The allocator retains the previous owner's subpixel position.
        var smoke = Engine.CreateSmallPoolEffect<BossDefeatSmoke>(Origin.RoundToFloor());
        if (smoke == null)
            return;
        int x = SignedHalf(Engine.RNG.NextValue() & 31);
        int y = SignedHalf(Engine.RNG.NextValue() & 15);
        smoke.Origin += (x, y);
        smoke.DriftRight = driftRight;
        smoke.Game = SoundGame;
        smoke.Spawn();

        static int SignedHalf(int value) => (value & 1) == 0 ? value >> 1 : -(value >> 1);
    }
}
