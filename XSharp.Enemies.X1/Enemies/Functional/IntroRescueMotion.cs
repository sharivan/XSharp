using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// After the first dialogue closes, $83:D78A creates the supporting actor
// outside the pinned view. Each call consumes one gameplay update.
[XSharp.Serialization.Serializable]
internal sealed class IntroRescueMotion
{
    internal Vector Ally, Shot;
    internal Vector AllyVelocity;
    internal int AllyPhase, AllyStep, DustCount;
    internal bool Recall, Pan, Board, Fired;
    private bool secondCharge;
    internal bool ShotActive => shotAge >= 0;
    internal bool ShotVisible => shotAge > 0 && !outside;
    private bool outside;
    private Vector contact;

    // $81:A5CA..A709. Allocation precedes the weapon pass by one update.
    // The collision pass selects 08/00 after advancing the flight script.
    internal (int Phase, int Step, int Image, int Ticks) ShotState
    {
        get
        {
            if (shotAge <= 0)
                return default;
            if (!secondCharge && impact >= 2)
            {
                // $AF:AB60. Step 02 keeps the initial pose while the controller
                // acknowledges the hit. The terminal bit precedes retirement.
                return impact switch
                {
                    2 => (8, 2, 0, 2),
                    3 or 4 => (8, 4, 0, 5 - impact),
                    <= 8 => (8, 4, 1, 9 - impact),
                    12 => (8, 6, 0, 1),
                    _ => (8, 4, 0, 2 - (impact - 9) % 2)
                };
            }
            if (shotAge <= 10)
                return (2, shotAge == 10 ? 2 : 0, System.Math.Min(3, (shotAge - 1) / 2), 2 - (shotAge - 1) % 2);

            // $AF:AB52. The launch dispatch advances the script once.
            var (image, ticks) = ((shotAge - 10) % 6) switch
            {
                0 => (4, 2), 1 => (4, 1), 3 => (6, 2), 4 => (6, 1), _ => (5, 1)
            };
            return outside ? (8, 6, image, ticks) : !secondCharge && impact == 1
                ? (8, 0, image, ticks) : (2, 2, image, ticks);
        }
    }
    // $88:A744 spawns shot $1C. Receiver 3 reads $86:EFD7 + $1C.
    internal const int RescueDamage = 16;
    internal const int ShotHorizontal = 5;
    internal bool HitThisUpdate => impact == 1;
    internal bool StunActive => impact <= 1;
    internal bool Standing => AllyPhase == 6;
    // +$34 also holds residue outside these three waits.
    internal int? AllyWait => (AllyPhase, AllyStep) is (10 or 2, 4) or (6, 2 or 4) ? wait : null;
    internal bool MusicRequested { get; private set; }

    // $88:A639..A677 runs independently of the carrier, including
    // the part after boarding when the armor has already disappeared.
    internal void AdvanceFarewell()
    {
        MusicRequested = false;
        if (!Standing)
            return;
        if (AllyStep == 0)
        {
            AllyStep = 2;
            wait = 128;
        }
        else if (AllyStep == 2 && --wait == 0)
        {
            AllyStep = 4;
            wait = 60;
        }
        else if (AllyStep == 4 && --wait == 0)
        {
            AllyStep = 6;
            MusicRequested = true;
        }
    }
    // $AF:C849..C8AE. Charge dispatch ticks the first entry immediately.
    internal int AllyImage
    {
        get
        {
            if (AllyPhase == 6)
                return AllyStep switch { 0 => 7, 2 or 4 => 18, _ => 4 };
            if (AllyPhase == 2)
                return AllyStep == 0 ? 7 : 4;
            if (AllyPhase != 0 || charge >= 204)
                return 7;
            if (charge < 52) return 4;
            if (charge < 120) return 7;
            if (charge >= 200) return 11;
            int step = charge switch
            {
                < 124 => 0,
                < 149 => 1 + (charge - 124) / 5,
                < 161 => (charge - 149) / 4,
                < 170 => (charge - 161) / 3,
                _ => (charge - 170) / 2
            };
            return (step % 3) switch { 0 => 9, 1 => 8, _ => 10 };
        }
    }

    internal IntroCaptureMotion Player;
    private int charge, shotAge = -1, impact, wait, lift;

    internal IntroRescueMotion(IntroArmorCombat armor, Vector player, int left, Vector fraction)
    {
        armor.Step = 10;
        Player = new(player, true);
        Ally = new Vector(left - 48, 431) + fraction;
    }

    internal void Advance(IntroArmorCombat armor, Func<X1TerrainSample, byte> terrain, int? cameraRight = null,
        IntroBoardingClampControl clamp = null)
    {
        MusicRequested = Pan = Fired = false;
        if (ShotActive)
        {
            if (outside || !secondCharge && impact >= 12)
                shotAge = -1;
            else if (!secondCharge && impact > 0)
            {
                // $81:A6BC copies the contact point (+33/+35) to the position words.
                if (impact == 1)
                    Shot = contact;
            }
            else if (++shotAge > 10)
            {
                Shot += (ShotHorizontal, 0);
                // $82:80B4 hides the shot one update before $81:A705 frees it.
                // The standalone controller assumes the completed 3/8 pan.
                int edge = cameraRight ?? Ally.X.Floor() + 256 * 5 / 8;
                outside = secondCharge && Shot.X.Floor() >= edge + 32;
            }
        }

        if (impact > 0)
        {
            impact++;
            if (!Player.Ready)
                Player.Advance(terrain);
            Escape(armor, terrain, clamp);
        }

        // $88:A566..A618. The charge animation emits once, then holds
        // for another 22 ticks before changing the ally's controller.
        switch (AllyPhase)
        {
            case 0:
                if (++charge == 1)
                {
                    AllyStep = 1;
                    if (impact == 0)
                        Ally -= (0, 8);
                }
                if (charge == 201)
                {
                    Fired = true;
                    shotAge = 0;
                    outside = false;
                    Shot = Ally.RoundToFloor() + (22, -3);
                }
                if (charge == 223)
                {
                    AllyPhase = secondCharge ? 6 : 10;
                    AllyStep = 0;
                }
                break;
            case 10:
                if (AllyStep == 0)
                    AllyStep = 2;
                else if (AllyStep == 2 && impact >= 3)
                {
                    AllyStep = 4;
                    wait = 60;
                    MusicRequested = true; // $88:A72B, after the armor has emitted smoke.
                }
                else if (AllyStep == 4 && --wait < 0)
                {
                    AllyPhase = 2;
                    AllyStep = 0;
                }
                break;
            case 2:
                if (AllyStep != 4)
                {
                    // $88:A5B7 stores VX once. A5D7 applies it only during the
                    // approach, leaving the word intact through both idle poses.
                    if (AllyStep == 0)
                    {
                        AllyStep = 2;
                        AllyVelocity = (4, 0);
                    }
                    Ally += AllyVelocity;
                    if (Ally.X.Floor() > Player.Position.X.Floor() + 32)
                    {
                        AllyStep = 4;
                        wait = 60;
                        Pan = true;
                    }
                }
                else if (--wait == 0)
                {
                    secondCharge = true;
                    AllyPhase = AllyStep = charge = 0;
                    shotAge = -1;
                }
                break;
            case 6:
                AdvanceFarewell();
                break;
        }

        // The first blast hits the occupied armor. The other makes it
        // jump on the following update before the projectile reaches it.
        if (impact == 0 && shotAge > 10)
        {
            // $86:CF3B (armor looking left) and $86:C046 (shot looking right).
            // Use the same inclusive overlap and midpoint as X1FullCharge.
            var target = armor.Position + new Box((1, -2), (-8, -36), (8, 36));
            var projectile = Shot + new Box((6, 0), (-19, -9), (19, 9));
            if (!X2BusterControl.Intersects(target, projectile))
                return;
            contact = X2BusterControl.ContactPoint(target, projectile, Shot);
            impact = 1;
            armor.Phase = 0x1C;
            armor.Step = 0;
            armor.Hit(RescueDamage, true);
            Recall = true;
        }
    }

    // $83:D5A9 writes one to the open clamp's counter. $83:D5D4 then
    // samples its previous image timer for each displacement at $86:CFFD.
    internal void AdvanceBoarding(IntroArmorCombat armor, IntroBoardingClampControl clamp)
    {
        if (armor.Step == 0)
        {
            if (clamp == null || clamp.RequestClosure())
                armor.Step = 2;
            if (--armor.ImageTime == 0)
                armor.Pose(armor.Image == 31 ? 52 : 31, 2);
            return;
        }
        if (armor.Step == 2)
        {
            armor.Step = 4;
            armor.Pose(27, 8);
            lift = 0;
        }

        // Keep the independent motion path for standalone callers and
        // maps where no effect could be allocated. Never borrow a slot.
        if (clamp == null)
        {
            if (++lift % 4 != 0)
                return;
        }
        else
        {
            if (clamp.Remaining != 1)
                return;
            lift += 4;
        }
        armor.Position -= (0, lift switch { 4 => 5, 8 or 12 => 4, _ => 0 });
        if (lift == 16)
        {
            armor.Phase = 0x22;
            armor.Step = lift = 0;
        }
    }

    private void Escape(IntroArmorCombat armor, Func<X1TerrainSample, byte> terrain, IntroBoardingClampControl clamp)
    {
        // $83:D512..D63A. Recoil runs after the phase and does not
        // overwrite the velocity left by the walk.
        switch (armor.Phase)
        {
            case 0x1C:
                if (armor.Step == 0)
                {
                    armor.Step = 2;
                    armor.Pose(40, 6);
                }
                else if (armor.Step == 2 && impact == 15)
                {
                    armor.Step = 4;
                    armor.Pose(27, 7);
                }
                else if (armor.Step == 2 && --armor.ImageTime == 0)
                    armor.Pose(34, 6);
                if (secondCharge && shotAge == 1)
                {
                    armor.Phase = 0x1E;
                    armor.Step = 0;
                }
                armor.ApplyRecoil(terrain);
                break;
            case 0x1E:
                armor.Step = 1;
                armor.Horizontal = 0;
                armor.Upward = 1280;
                armor.Position -= (0, 5);
                if (armor.Position.Y.Floor() <= 310)
                {
                    armor.Position += (0, 310 - armor.Position.Y.Floor());
                    armor.Phase = 0x20;
                    armor.Step = 0;
                }
                else if (++lift == 1)
                    armor.Pose(31, 1);
                else if (--armor.ImageTime == 0)
                    armor.Pose(armor.Image == 31 ? 52 : 31, 2);
                break;
            case 0x20:
                AdvanceBoarding(armor, clamp);
                break;
            case 0x22:
                armor.Step = 1;
                armor.Upward = 256;
                armor.Position -= (0, 1);
                Board = ++lift >= 42;
                break;
        }
    }
}
