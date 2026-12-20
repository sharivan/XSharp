using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

// $81:B519 and $81:BB4D. The fortress borrows the room for one encounter.
// Keep the placed actor in its enemy slot while the door and intro run.
public sealed class PenguinRematch : ChillPenguin
{
    private int delay;
    public override OriginalGame SoundGame => OriginalGame.X1;

    public override bool IsDoorRematchAt(Vector cameraLeftTop) =>
        delay == 60 && cameraLeftTop == Origin.RoundToFloor() - new Vector(208, 8);

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<X1FortressMusicReturn>();
        Engine.PrecacheNativeMusic(OriginalGame.X1, 0x2E, 0x1E, 0x1B);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        delay = 60;
        CheckTouchingEntities = Visible = Animating = false;
        HitResponse = HitResponse.IGNORE;
    }

    protected override void OnThink()
    {
        if (delay > 0)
        {
            if (Engine.Boss != this) return;
            if (delay == 60 && Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x2E);
            if (--delay == 0) Visible = Animating = true;
            return;
        }

        // The reveal only changes the selector. Descent begins on the next update.
        if (delay == 0) delay = -1;
        bool dying = Exploding;
        base.OnThink();
        if (dying && !Exploding)
        {
            if (Consts.ENABLE_OST) X1FortressMusicReturn.Start(0x1B);
            KillOnNextFrame();
        }
    }

    protected override void DoPhysics()
    {
        if (delay < 0) base.DoPhysics();
    }

    protected override void OnHealthFilled()
    {
        base.OnHealthFilled();
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1E);
    }

    protected override void OnStartBattle()
    {
        CheckTouchingEntities = true;
        HitResponse = HitResponse.ACCEPT;
        base.OnStartBattle();
    }

    protected override void OnPlayBossBattleOST() { }
}
