using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Type 3, $21. Each active panel latches the mine's shared pulse independently.</summary>
public sealed class MineImpactWall : IntroTerrainHazard
{
    private enum Phase { Start, Wait, Break }
    private Phase phase;
    private bool pulse;
    private int remaining;

    public override byte? OriginalObjectPalette => 5;
    protected override byte? OriginalObjectQueue => phase == Phase.Break ? (byte)8 : (byte)12;

    [Precache]
    internal static void Precache() => LoadBank(nameof(MineImpactWall), 24);

    // $7F:CD90 is cleared by any new panel. Only active, waiting panels read it.
    internal static void SetImpact(bool value)
    {
        foreach (var wall in Engine.Entities.OfType<MineImpactWall>())
            if (wall.Alive && wall.phase == Phase.Wait)
                wall.pulse = value;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Phase.Start;
        remaining = 0;
        pulse = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        switch (phase)
        {
            case Phase.Start:
                phase = Phase.Wait;
                SetImpact(false);
                return;

            case Phase.Wait:
                if (pulse)
                {
                    // $04:DFDE still uses the hidden queue before selecting queue 8.
                    remaining = 32;
                    phase = Phase.Break;
                }
                return;
        }

        // $04:E002 branches on the sign, so the zero visit still draws the wall.
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (--remaining >= 0) return;
        PlayNativeSound(0x2C, "Mine impact wall");
        IntroTerrainFragment.Emit(this);
        Patch((-40, -24), [
            0x35E, 0x35F, 0x50,    0, 0x4F,  0x2C,
            0x360,     0,    0,    0,    0, 0x364,
            0x361,     0,    0,    0,    0, 0x365,
             0x2B,  0x3A,    0, 0x93, 0x362, 0x363]);
        Unplace();
        Kill();
    }
}
