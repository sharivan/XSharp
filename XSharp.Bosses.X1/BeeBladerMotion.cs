namespace XSharp.Bosses.X1;

internal enum BeeBladerPhase
{
    Gone, Waiting = 2, Descent = 4, Hover = 6, Burst = 8, Missiles = 10, Deploy = 12, Wreck = 14
}

internal enum BeeBladerAction { None, Round, Missile, Deploy, Fall, BreakDeck, Bounce, Finish }

// $82:B88F. Positions are 24.8, stored vertical speed is positive upward.
// Run once per simulation update. The host supplies the terrain and combat inputs.
[XSharp.Serialization.Serializable]
internal sealed class BeeBladerMotion
{
    internal BeeBladerPhase Phase = BeeBladerPhase.Waiting;
    internal int X, Y = 240 << 8, Upward = -1536;
    internal int Health = 32, Recoil, Step, Timer, Image, LockLeft;
    internal bool Active => Phase != BeeBladerPhase.Gone;
    internal bool Choosing => Phase == BeeBladerPhase.Hover && Timer == 1;
    private int center;

    internal BeeBladerMotion(int x)
    {
        X = x;
        LockLeft = (x >> 8) - 240;
    }

    // Rev 1 $82:BACA/BB2B/BB51 call $82:BD42 before moving the wreck.
    // $84:A4D0 consumes all three draws even if $84:A467 cannot allocate.
    internal (byte Sound, int X, int Y)? WreckExplosion(int phase, bool eightTickBoundary, Func<ushort> random)
    {
        if (Phase != BeeBladerPhase.Wreck || Step == 0 || (Step == 2 ? phase != 0 : !eightTickBoundary))
            return null;
        byte sound = (byte)(0x93 + (random() & 3));
        int x = (X >> 8) - 32 + (random() & 63);
        int y = (Y >> 8) - 16 + (random() & 31);
        return (sound, x, y);
    }

    internal BeeBladerAction Advance(int playerX, int clock, int damage, int roll, int deployed,
        int deck, int lowerFloor, bool keepDeck = false, Func<int>? resolveDamage = null)
    {
        switch (Phase)
        {
            case BeeBladerPhase.Gone:
                return default;
            case BeeBladerPhase.Waiting:
                if (playerX > (X >> 8) - 128)
                    Phase = BeeBladerPhase.Descent;
                return default;
            case BeeBladerPhase.Descent:
                Upward += 24;
                Y -= Upward;
                if (Land(deck, 37, 0))
                {
                    center = (Y >> 8) - 12;
                    Y -= 256;
                    Upward = 64;
                    Phase = BeeBladerPhase.Hover;
                    Timer = 1;
                }
                Image ^= 14;
                return default;
            case BeeBladerPhase.Wreck:
                ApplyRecoil(clock);
                return Fall(deck, lowerFloor, keepDeck);
        }

        var action = Attack(roll, deployed);
        Y -= Upward;
        if (System.Math.Abs((Y >> 8) - center) >= 12)
        {
            Upward = -Upward;
            Y -= Upward;
        }
        Image ^= 14;

        // Rev 1 $82:BC51 calls $82:BD58 before the $84:9B43 weapon scan.
        ApplyRecoil(clock);
        int lost = System.Math.Clamp(resolveDamage?.Invoke() ?? damage, 0, Health);
        Recoil += 3 * lost;
        Health -= lost;
        if (Health == 0)
        {
            Phase = BeeBladerPhase.Wreck;
            Step = 0;
        }
        return action;
    }

    private void ApplyRecoil(int clock)
    {
        if ((clock & 1) != 0 && Recoil > 0)
        {
            Recoil--;
            X -= 256;
        }
    }

    private BeeBladerAction Attack(int roll, int deployed)
    {
        if (Phase == BeeBladerPhase.Hover)
        {
            if (--Timer == 0)
            {
                // $86:CBF8
                Phase = (roll & 31) switch
                {
                    < 14 => BeeBladerPhase.Burst,
                    < 21 => BeeBladerPhase.Missiles,
                    _ => BeeBladerPhase.Deploy
                };
                Step = 0;
            }
            return default;
        }

        bool first = Step == 0;
        if (first)
        {
            Step = 1;
            Timer = Phase switch
            {
                BeeBladerPhase.Burst => 241,
                BeeBladerPhase.Missiles => 60,
                _ => 120
            };
        }
        Timer--;
        var action = Phase switch
        {
            BeeBladerPhase.Burst when (Timer & 3) == 0 => BeeBladerAction.Round,
            BeeBladerPhase.Missiles when first || Timer == 0 => BeeBladerAction.Missile,
            BeeBladerPhase.Deploy when (first || Timer == 0) && deployed < 3 => BeeBladerAction.Deploy,
            _ => BeeBladerAction.None
        };
        if (Timer == 0)
        {
            Timer = Phase == BeeBladerPhase.Burst ? 16 : 60;
            if (Phase == BeeBladerPhase.Deploy)
                Step = 0;
            Phase = BeeBladerPhase.Hover;
        }
        return action;
    }

    // $84:9241, $86:CC18/$CC22. A flat floor snaps only the integer part.
    private bool Land(int floor, int bottom, int probe)
    {
        if (Upward > 0 || (Y >> 8) + bottom + probe < floor)
            return false;
        Y = ((floor - bottom - 1) << 8) | (Y & 255);
        return true;
    }

    private BeeBladerAction Fall(int deck, int lowerFloor, bool keepDeck)
    {
        if (Step == 0)
        {
            Step = 2;
            Upward = 0;
            return BeeBladerAction.Fall;
        }

        // $82:BBBC clamps the stored velocity only after displacement.
        Upward -= Step == 2 ? 32 : 48;
        Y -= Upward;
        Upward = System.Math.Max(Upward, -1280);
        if (!Land(Step == 2 ? deck : lowerFloor, 15, 4))
            return default;
        if (Step == 2 && !keepDeck)
        {
            Step = 4;
            Upward = 256;
            Image = 17;
            return BeeBladerAction.BreakDeck;
        }
        if (Step == 4)
        {
            Step = 6;
            Upward = 544;
            Image = 1;
            return BeeBladerAction.Bounce;
        }

        Phase = BeeBladerPhase.Gone;
        Step = 0;
        return BeeBladerAction.Finish;
    }
}
