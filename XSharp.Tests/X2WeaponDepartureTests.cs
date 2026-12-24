using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX2Departure(string id)
    {
        foreach (string name in new[] { "Victory", "PreTeleporting" })
            engine.GetSpriteSheetByName("X").AddFrameSquence(name)
                .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4);
        bool crystal = id == BaseEngine.CrystalHunterWeaponId;
        var player = PrepareX2WeaponSlots(id: crystal ? BaseEngine.SpinWheelWeaponId : id);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        if (!crystal) return player;

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 16; i++) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.CrystalHunterSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(X2CrystalHunterTimeEffect), typeof(X2CrystalHunterWeapon) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fire = typeof(BaseEngine).GetMethod("FireCrystalHunter", flags)!.CreateDelegate<Func<Player, bool, bool>>(engine);
        engine.RegisterSpecialWeapon(new(id, "Crystal Hunter", 7168, 256)
            { SourceGame = OriginalGame.X2, ChargeGame = OriginalGame.X2, ChargedShotCost = 768 },
            new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
        return player;
    }

    private T FireX2DepartureAttack<T>(Probe player, bool charged) where T : Entity
    {
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var attack = Assert.Single(engine.Entities.OfType<T>());
        attack.NotifySpawn();
        attack.PostSpawn();
        return attack;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2WeaponDepartureReleasesCrystalHunterGameplay(bool slowing, bool victory)
    {
        var player = PrepareX2Departure(BaseEngine.CrystalHunterWeaponId);
        var effect = FireX2DepartureAttack<X2CrystalHunterTimeEffect>(player, true);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var allows = typeof(BaseEngine).GetMethod("CrystalHunterAllowsUpdate", flags)!.CreateDelegate<Func<Entity, bool>>(engine);
        var admit = typeof(BaseEngine).GetMethod("AdmitCrystalHunterGameplay", flags)!.CreateDelegate<Func<bool>>(engine);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void Advance()
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            effect.PreThink();
            effect.DoFrame();
            effect.PostThink();
        }

        Assert.True(effect.Distortion.Active);
        Assert.False(allows(player));
        Assert.False(allows(engine.Camera));
        if (slowing)
        {
            // Spawn already consumed the first transition update.
            for (int i = 1; i < 180; i++) Advance();
            Assert.False(effect.Distortion.Active);
            Assert.True(effect.OriginalState.SlowUpdatesRemaining > 0);
            Assert.False(admit());
            Assert.True(admit());
        }

        // The distortion can prevent the player's own tick. Its clock still runs.
        player.StartTeleporting(victory);
        Assert.Equal(victory ? PlayerState.VICTORY : PlayerState.PRE_TELEPORTING, player.State);
        Advance();
        Assert.True(effect.MarkedToRemove);
        Assert.False(effect.Distortion.Active);
        Assert.Equal(0, effect.OriginalState.TransitionRemaining);
        Assert.Equal(0, effect.OriginalState.SlowUpdatesRemaining);
        Assert.True(allows(player));
        Assert.True(allows(engine.Camera));
        Assert.True(admit());
        Assert.True(admit());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WeaponDepartureStopsSpeedBurnerAura(bool victory)
    {
        var player = PrepareX2Departure(BaseEngine.SpeedBurnerWeaponId);
        var aura = FireX2DepartureAttack<X2SpeedBurnerWeapon>(player, true);
        var pool = engine.X2WeaponPool().Pool;
        Assert.True(aura.ControlsPlayer(player));
        Assert.True(aura.Burning);
        Assert.True(pool.TryGetOwnedSlot(aura.Index, out _));

        player.StartTeleporting(victory);
        player.Tick(Keys.NONE);
        Assert.Equal(victory ? PlayerState.VICTORY : PlayerState.PRE_TELEPORTING, player.State);
        Assert.False(aura.ControlsPlayer(player));
        AdvanceSpecialSlot(aura);
        if (!aura.MarkedToRemove) AdvanceSpecialSlot(aura);
        Assert.False(aura.Burning);
        Assert.True(aura.MarkedToRemove);
        Assert.False(engine.HasChargedSpeedBurner(player));
        Assert.False(pool.TryGetOwnedSlot(aura.Index, out _));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2WeaponDepartureStopsStrikeChainPullAndFiringPose(bool charged, bool victory)
    {
        var player = PrepareX2Departure(BaseEngine.StrikeChainWeaponId);
        var hook = FireX2DepartureAttack<X2StrikeChainWeapon>(player, charged);
        var pool = engine.X2WeaponPool().Pool;
        // Drive the launch and extension into a wall, then use the real host for both pulls.
        var wall = new Mock<IX2StrikeChainWorld>();
        wall.SetupGet(w => w.Player).Returns(new X2StrikeChainPlayer((100, 100), 100, (18, -14), true, true));
        wall.Setup(w => w.Probe(It.IsAny<Vector>(), It.IsAny<Vector>())).Returns((Vector origin, Vector _) =>
            new X2StrikeChainContact(origin, origin.X >= 148 ? (byte)1 : (byte)0, 0, origin.X.Floor(), origin.Y.Floor()));
        for (int i = 0; i < 24 && hook.Control.Snapshot.Phase != 6; i++) hook.Control.Step(wall.Object);
        Assert.Equal((byte)6, hook.Control.Snapshot.Phase);
        AdvanceSpecialSlot(hook);
        Assert.Equal(charged ? 106 : 104, player.Origin.X.Floor());
        Assert.True(engine.HasPlayerFiringPoseSource(player));
        Assert.True(pool.TryGetOwnedSlot(hook.Index, out _));

        player.StartTeleporting(victory);
        player.Tick(Keys.NONE);
        Assert.Equal(victory ? PlayerState.VICTORY : PlayerState.PRE_TELEPORTING, player.State);
        var departing = player.Origin;
        AdvanceSpecialSlot(hook);
        Assert.Equal(departing, player.Origin);
        Assert.False(engine.HasPlayerFiringPoseSource(player));
        Assert.False(hook.Control.CanDamage);
        // An inhibited chain can take one more weapon pass to release its slot.
        if (!hook.MarkedToRemove) AdvanceSpecialSlot(hook);
        Assert.True(hook.MarkedToRemove);
        Assert.False(hook.Control.Alive);
        Assert.False(pool.TryGetOwnedSlot(hook.Index, out _));
    }

    [Theory]
    [InlineData(BaseEngine.CrystalHunterWeaponId, false)]
    [InlineData(BaseEngine.CrystalHunterWeaponId, true)]
    [InlineData(BaseEngine.SpeedBurnerWeaponId, false)]
    [InlineData(BaseEngine.SpeedBurnerWeaponId, true)]
    public void X2WeaponDepartureKeepsReleasedShotsInFlight(string id, bool victory)
    {
        var player = PrepareX2Departure(id);
        var shot = FireX2DepartureAttack<X2SpecialWeapon>(player, false);
        var released = shot.Origin;
        player.StartTeleporting(victory);
        player.Tick(Keys.NONE);
        Assert.Equal(victory ? PlayerState.VICTORY : PlayerState.PRE_TELEPORTING, player.State);
        AdvanceSpecialSlot(shot);
        Assert.False(shot.MarkedToRemove);
        Assert.True(shot.Visible && shot.Damage > 0);
        Assert.True(shot.Origin.X > released.X);
        Assert.True(engine.X2WeaponPool().Pool.TryGetOwnedSlot(shot.Index, out _));
    }
}
