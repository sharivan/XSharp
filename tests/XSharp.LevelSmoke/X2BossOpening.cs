using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Sound;

internal static class X2BossOpening
{
    // The local fight owns any landing or split wait. A direct opening
    // has 62 visits from the hit to R. R itself cannot emit the burst.
    internal static void CheckBurst(BaseEngine engine, Boss boss, Action tick, int visitsToRegistration)
    {
        int commands = 0;
        void Observe(NativeSoundRequest request)
        {
            if (request.Game == OriginalGame.X2 && request.Source == boss.GetType().FullName &&
                request.Command is 0x23 or 0x26)
                commands++;
        }

        engine.NativeSoundRequested += Observe;
        try
        {
            for (int remaining = visitsToRegistration; remaining >= 0; remaining--)
            {
                if (boss.Exploding != (remaining == 0) || boss.ExplodingFrameCounter != 0 || commands != 0)
                    throw new InvalidOperationException($"{boss.GetType().Name} opening diverged at R-{remaining}.");
                tick();
            }
            if (!boss.Exploding || boss.ExplodingFrameCounter != 1 || commands != 1)
                throw new InvalidOperationException($"{boss.GetType().Name} missed the first burst at R+1.");
        }
        finally
        {
            engine.NativeSoundRequested -= Observe;
        }
    }
}
