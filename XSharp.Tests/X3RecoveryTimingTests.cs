using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    public sealed class RecoveryDrop : XSharp.Engine.Entities.Items.SmallHealthRecover
    {
        public Action? Collect { get; set; }
        protected override void OnCreate() { }
        protected override void OnFrame() => Collect?.Invoke();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FrostMovieHealthPickupWindowsMatchEveryHpAndPlayerTick(bool explicitPhase)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerWeaponsAfterPlayer = explicitPhase;
        PrepareScreenClock();
        RecoveryDrop drop = engine.Entities.Create<RecoveryDrop>();
        drop.Alive = true;
        alive.Add(drop);
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(player);
        shot.Alive = true;
        alive.Add(shot);
        int completions = 0;
        shot.Complete = () => completions++;
        var windows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3/health-recovery.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).GroupBy(row => row[0]).ToArray();
        Assert.Equal(new[] { 349, 763, 3962, 4035, 4363 }, windows.Select(w => w.Key));
        foreach (var window in windows)
        {
            var entry = window.First();
            engine.HealthCapacity = entry[3];
            player.Health = entry[2];
            shot.LateWeaponPass = entry[6] != 0;
            drop.Collect = () => { player.Heal(entry[4]); drop.Collect = null; };
            bool previousGate = false;
            foreach (var row in window)
            {
                engine.BeginEntityUpdateFrame();
                if (row[1] != window.Key)
                    AdvanceScreenClock();
                int before = shot.Updates;
                if (!engine.Freezing)
                {
                    engine.AdvanceEntityControllers(false);
                    if (engine.CanUpdateGameplayEntity(shot))
                        engine.CompleteEntityPostThink(shot);
                }
                bool held = row[6] != 0 ? row[5] != 0 : previousGate;
                Assert.Equal(before + (held ? 0 : 1), shot.Updates);
                Assert.Equal(shot.Updates, completions);
                Assert.Equal(row[2], (int)player.Health);
                Assert.Equal(row[5] != 0, engine.Freezing);
                Assert.Equal(previousGate && !engine.Freezing, engine.IsPlayerUpdateHeld(player));
                previousGate = row[5] != 0;
            }
        }
    }
}
