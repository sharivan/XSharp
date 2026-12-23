using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using Keys = XSharp.Engine.Keys;

internal static class VileRoundTripSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, int source, bool destroy)
    {
        var player = engine.Player;
        var lift = engine.Entities.OfType<VileLift>().Single(l => l.ShaftCenter == 1152);
        var boss = engine.Entities.OfType<VileMkII>().Single();
        int frame = 0, saberSwings = 0, wallJumps = 0;
        int X() => player.Origin.X.Floor();
        int Y() => player.Origin.Y.Floor();
        string Info() => $"t={frame} X={player.Origin} {player.State} v={player.Velocity} camera={engine.Camera.LeftTop} lift={lift.State} {lift.Origin} HP={player.Health} boss={boss.Origin} {boss.Control.Phase} {boss.Health}";
        void Tick(Keys keys)
        {
            input(keys);
            bool swinging = player.SaberSlashing, kicking = player.WallJumping;
            BaseEngine.RunSingleFrame();
            if (!kicking && player.WallJumping) wallJumps++;
            if (!swinging && player.SaberSlashing) saberSwings++;
            frame++;
            if (player.Dying || !player.Alive || player.GodMode || player.NoClip || frame > 12000) throw new InvalidOperationException(Info());
        }
        void Until(Func<bool> ready, Keys keys, int limit, string step, bool fire = false)
        {
            for (int i = 0; !ready() && i < limit; i++)
                Tick(keys | (fire && i % 6 == 0 ? Keys.SHOT : 0));
            if (!ready()) throw new InvalidOperationException(step + " " + Info());
        }
        void Hold(Keys keys, int duration)
        {
            for (int i = 0; i < duration; i++) Tick(keys);
        }

        try
        {
            if (player.GodMode || player.NoClip || !engine.PlayerHasZSaber ||
                engine.GameManager.Context.VileOrigin?.Stage != source)
                throw new InvalidOperationException("Expected a fortress visit with the saber and normal collision.");

            // Stairs and the two staggered drops to the lower factory floor.
            const Keys rightJump = Keys.RIGHT | Keys.JUMP;
            Until(() => X() >= 482, Keys.RIGHT, 160, "steps", true);
            Until(() => X() >= 553, rightJump, 60, "first jump", true);
            Until(() => X() >= 634, Keys.RIGHT, 120, "second step", true);
            Until(() => X() >= 722, rightJump, 85, "second jump", true);
            Until(() => X() >= 810, Keys.RIGHT, 120, "third step", true);
            Until(() => X() >= 940, rightJump, 110, "drop", true);
            Until(() => Y() >= 1570, Keys.NONE, 100, "ledge");
            Until(() => X() <= 847 && Y() >= 1640, Keys.LEFT, 150, "lower shaft", true);
            Until(() => Y() >= 1690, Keys.NONE, 55, "bottom");
            Until(() => X() >= 1075, Keys.RIGHT, 245, "platform", true);
            Until(() => X() >= 1140, rightJump, 60, "boarding", true);
            bool unpowered = source != 2;
            if (unpowered)
            {
                if (lift.State != VileLift.Phase.Unpowered || lift.Origin.Y != 1696)
                    throw new InvalidOperationException("first lift " + Info());
                Until(() => X() >= 1208, Keys.RIGHT, 80, "wall");
                // Five shelves alternate between the two walls. Cross the shaft
                // with a dash kick before reaching the underside of each one.
                Keys wall = Keys.RIGHT;
                foreach (int ledge in new[] { 1568, 1408, 1248, 1088, 1000 })
                {
                    for (int t = 0; t < 12 && Y() > ledge; t++)
                    {
                        Hold(wall | Keys.JUMP, 20);
                        Hold(wall, 2);
                    }
                    if (Y() > ledge) throw new InvalidOperationException("ledge " + Info());
                    Hold(wall | Keys.JUMP | Keys.DASH, 7);
                    wall = wall == Keys.LEFT ? Keys.RIGHT : Keys.LEFT;
                    Hold(wall | Keys.JUMP | Keys.DASH, 34);
                    Hold(wall, 3);
                }
                Hold(Keys.LEFT | Keys.JUMP, 20);
                Hold(Keys.LEFT, 2);
                Hold(Keys.LEFT | Keys.JUMP | Keys.DASH, 7);
                Hold(rightJump | Keys.DASH, 31);
                if (Y() >= 880 || wallJumps < 5 || lift.Origin.Y != 1696 || lift.State != VileLift.Phase.Unpowered)
                    throw new InvalidOperationException("unpowered ascent " + Info());
            }
            else
                Until(() => lift.State == VileLift.Phase.Stopped, Keys.NONE, 735, "first ascent");
            Until(() => X() >= 1341, Keys.RIGHT, 230, "spikes", true);
            Until(() => X() >= 1480, rightJump | Keys.DASH, 78, "clear spikes", true);
            Until(() => X() >= 1654, Keys.RIGHT, 220, "ladder", true);
            Hold(Keys.JUMP | Keys.UP, 15);
            Until(() => Y() <= 655, Keys.UP, 225, "climb");

            Until(() => player.InputLocked, Keys.RIGHT, 145, "corridor door");
            Until(() => !player.InputLocked, Keys.NONE, 320, "corridor");
            Until(() => player.InputLocked, Keys.RIGHT, 185, "boss door");
            Until(() => boss.Control.Phase == VilePhase.Dialogue, Keys.NONE, 360, "challenge");
            Until(() => boss.Control.Phase == VilePhase.Fill, Keys.NONE, 160, "dialogue", true);
            Until(() => boss.Control.Phase == VilePhase.Approach, Keys.NONE, 140, "armor");
            if (boss.Health != 32 || player.InputLocked) throw new InvalidOperationException(Info());

            // Without arm parts a full charge banks the next melee swing.
            // Wait out hit recovery and catch the rider as he lands.
            void Attack(bool pilot)
            {
                for (int i = 0; i < 5 && boss.Control.Fighting; i++)
                {
                    Until(() => player.NativeWeaponChargeCounter >= 90 || !boss.Control.Fighting, Keys.SHOT, 235, "charge");
                    if (!boss.Control.Fighting) break;
                    Hold(Keys.NONE, 68);
                    if (pilot)
                        Until(() => !boss.Control.Fighting || (boss.Control.Phase == VilePhase.Landing &&
                            System.Math.Abs(boss.Origin.X.Floor() - X()) < 55), Keys.NONE, 760, "landing");
                    if (!boss.Control.Fighting) break;
                    Until(() => !player.TakingDamage, Keys.NONE, 55, "recover");
                    Hold(Keys.SHOT, 2);
                    Hold(Keys.NONE, 55);
                    if (pilot && destroy && boss.Health < 20) break;
                }
            }
            Attack(false);
            if (saberSwings == 0) throw new InvalidOperationException("No saber animation against the armor " + Info());
            Until(() => boss.Control.Phase == VilePhase.Jump, Keys.NONE, 360, "pilot");
            if (boss.Health != 32 || player.InputLocked) throw new InvalidOperationException(Info());
            int armorSwings = saberSwings;
            Attack(true);
            if (saberSwings == armorSwings) throw new InvalidOperationException("No saber animation against the pilot " + Info());
            if (destroy)
            {
                for (int i = 0; i < 1650 && boss.Control.Fighting; i++)
                {
                    bool selected = engine.SelectedSpecialWeapon?.Id == BaseEngine.SpinningBladeWeaponId;
                    int distance = boss.Origin.X.Floor() - X();
                    Keys move = distance > 24 ? Keys.RIGHT : distance < -24 ? Keys.LEFT : Keys.NONE;
                    if (boss.Origin.Y < 628 && System.Math.Abs(distance) < 72) move |= Keys.JUMP;
                    bool aim = System.Math.Abs(distance) <= 62 && System.Math.Abs(boss.Origin.Y.Floor() - Y()) <= 27;
                    if (i % 8 == 0)
                    {
                        if (!selected) move |= Keys.RWS;
                        else if (aim && !boss.Invincible) move |= Keys.SHOT;
                    }
                    Tick(move);
                }
                if (!boss.Control.Destroyed) throw new InvalidOperationException("Blade finish " + Info());
                for (int t = 0; t < 100 && !boss.Exploding; t++)
                    Tick(t % 2 == 0 ? Keys.JUMP : Keys.NONE);
                Until(() => boss.Exploding, Keys.NONE, 420, "farewell");
            }
            Until(() => !boss.Alive, Keys.NONE, destroy ? 650 : 350, "retreat");
            if (engine.GameManager.Context.VileDestroyed != destroy || player.InputLocked || engine.BossBattle)
                throw new InvalidOperationException("Lost battle outcome " + Info());

            if (destroy) Hold(Keys.LWS | Keys.RWS, 2);
            Until(() => X() >= 2280, Keys.RIGHT, 195, "exit wall");
            for (int i = 0; i < 200 && !player.InputLocked; i++)
                Tick(Keys.RIGHT | (i % 22 < 20 ? Keys.JUMP : 0));
            Until(() => !player.InputLocked, Keys.NONE, 330, "escape door");
            if (X() < 2304 || engine.Camera.Left < 2304) throw new InvalidOperationException("exit " + Info());
            Console.WriteLine("Escape corridor " + Info());
            int energy = engine.GetWeaponEnergy(BaseEngine.SpinningBladeWeaponId);
            int escape = VileEscapeSmoke.Traverse(engine, input, unpowered, source, source == 5 ? 0 : 1);
            if (destroy && engine.GetWeaponEnergy(BaseEngine.SpinningBladeWeaponId) != energy)
                throw new InvalidOperationException("Blade energy changed on return.");
            return frame + escape;
        }
        finally { input(Keys.NONE); }
    }
}
