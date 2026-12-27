using System.Reflection;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses;

// 29f8925c:tools/parity/test_x1_boss_victory.py. Visit zero is the lethal
// receiver. The first 60 returns precede the first scatter visit. The
// phase-$14 cutoff is a body submission rule, separate from the pose clock.
internal static class X1DefeatBodySmoke
{
    internal static void Verify(BaseEngine engine, Boss boss, Action tick)
    {
        var script = boss.GetType().GetField("animation", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.GetValue(boss) as NativeSpriteAnimation;
        var origin = boss.Origin;
        for (int visit = 0; visit <= 503; visit++)
        {
            if (visit != 0) tick();
            int effects = System.Math.Max(0, visit - 60);
            bool draw = visit < 374 && (visit != 0 || boss is not Mammoth);
            if (!boss.Alive || boss.Origin != origin || boss.Visible != draw ||
                engine.FreezingSprites != (visit <= 60) || boss.ExplodingFrameCounter != effects)
                throw new InvalidOperationException($"{boss.GetType().Name} defeat +{visit}: " +
                    $"alive={boss.Alive}, origin={boss.Origin}, visible={boss.Visible}, " +
                    $"hold={engine.FreezingSprites}, effects={boss.ExplodingFrameCounter}.");

            if (boss is Kuwanger kuwanger)
            {
                int first = kuwanger.Control.Animation switch { 15 => 27, 27 => 39, _ => -1 };
                if (first < 0 || kuwanger.Control.AnimationAge != effects ||
                    draw && boss.CurrentAnimation.CurrentFrame != first + (effects >= 3 ? 1 : 0))
                    throw new InvalidOperationException($"Kuwanger defeat +{visit}: " +
                        $"selector={kuwanger.Control.Animation}, age={kuwanger.Control.AnimationAge}.");
                continue;
            }

            if (script == null) throw new InvalidOperationException($"Missing {boss.GetType().Name} pose.");
            if (draw && boss.CurrentAnimation.CurrentFrame != script.Frame)
                throw new InvalidOperationException($"{boss.GetType().Name} stale body at +{visit}.");
            switch (boss)
            {
                case Mandrill:
                    int step = System.Math.Min(8, visit / 2);
                    Check(0xDFDF + 3 * step, step < 2 ? 3 + step : 5 + (step & 1),
                        step < 8 ? 2 - visit % 2 : 127 - (visit - 16) % 127, step == 8 ? 128 : 0);
                    break;
                case Chameleon chameleon:
                    int age = System.Math.Min(373, visit);
                    if (chameleon.Control.ScriptTicks != age)
                        throw new InvalidOperationException($"Chameleon clock at +{visit}: {chameleon.Control.ScriptTicks}.");
                    if (age < 4) Check(0xB62D, 0, 4 - age, 0);
                    else if (age < 8) Check(0xB630, 4, 8 - age, 0);
                    else Check(0xB633, 5, 127 - (age - 8) % 127, 128);
                    break;
                case Mammoth mammoth:
                    Check(0xA76A, 47, 5, 0);
                    if (mammoth.Direction != (mammoth.Control.Right ? Direction.RIGHT : Direction.LEFT))
                        throw new InvalidOperationException($"Mammoth facing at +{visit}.");
                    break;
                case Armadillo armadillo:
                    if (armadillo.Control.ArmorLost) Check(0xCD37, 10, 4 - effects % 4, 128);
                    else Check(0xCE0E, 31, 16 - effects % 16, 128);
                    break;
                case Octopus octopus when octopus.Control.Disarmed:
                    Check(effects < 16 ? 0xD65E : 0xD661, 64, 16 - effects % 16, effects < 16 ? 0 : 128);
                    break;
                case Octopus:
                    if (effects < 6) Check(0xD589, 0, 6 - effects, 0);
                    else if (effects < 8) Check(0xD58C, 30, 8 - effects, 0);
                    else if (effects < 14) Check(0xD58F, 31, 14 - effects, 0);
                    else Check(effects < 16 ? 0xD592 : 0xD595, 30, 2 - effects % 2, effects < 16 ? 0 : 128);
                    break;
                case Eagle:
                    Check(0xDBB4, 24, 16, 128);
                    break;
                default:
                    throw new InvalidOperationException($"Unexpected boss {boss.GetType().Name}.");
            }

            void Check(int cursor, int pose, int remaining, int flags)
            {
                if (script.ScriptAddress != cursor || script.Frame != pose ||
                    script.Remaining != remaining || script.Flags != flags)
                    throw new InvalidOperationException($"{boss.GetType().Name} defeat +{visit}: " +
                        $"got {script.ScriptAddress:X4}/{script.Frame}/{script.Remaining}/{script.Flags:X2}, " +
                        $"expected {cursor:X4}/{pose}/{remaining}/{flags:X2}.");
            }
        }
    }
}
