using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe BodyBarrierPlayer(bool enhanced)
    {
        var manager = new DemoGameManager("body-test", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3, enhanced));
        var sheets = (List<SpriteSheet>) typeof(BaseEngine).GetField("spriteSheets", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var names = (Dictionary<string, int>) typeof(BaseEngine).GetField("spriteSheetsByName", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Barrier", 0);
        for (int i = 0; i < 13; i++)
            sequence.AddFrame(new Box(-31, -31, 64, 64), Box.EMPTY_BOX);
        names["X3 Body Barrier"] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X3BodyBarrierEffect).AssemblyQualifiedName!] = new PrecacheAction(typeof(X3BodyBarrierEffect)) { Called = true };
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        return player;
    }

    private static object? PlayerBodyCall(Player player, string name, params object[] args)
    {
        return typeof(Player).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(player, args);
    }

    [Theory]
    [InlineData(false, 3)]
    [InlineData(true, 2)]
    public void RealPlayerBodyDamageRecoveryAndEquipmentChangesUseTheNativeBarrier(bool enhanced, int reduced)
    {
        var player = BodyBarrierPlayer(enhanced);
        int count = engine.Entities.Count;
        Assert.Equal((FixedSingle) 4, PlayerBodyCall(player, "ApplyArmorDamage", (FixedSingle) 8));
        Assert.True(player.BodyBarrier.Pending);
        Assert.False(player.BodyBarrier.Active);
        PlayerBodyCall(player, "RecoverBodyBarrier");
        Assert.True(player.BodyBarrier.Active);
        Assert.Equal(count + 1, engine.Entities.Count);
        var effect = Assert.Single(engine.Entities.OfType<X3BodyBarrierEffect>());
        Assert.True(effect.Spawning || effect.Alive);
        Assert.Equal((FixedSingle) reduced, PlayerBodyCall(player, "ApplyArmorDamage", (FixedSingle) 8));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X1));
        Assert.Equal(default, player.BodyBarrierState);
        Assert.True(effect.MarkedToRemove || !effect.Alive);
        Assert.Equal((FixedSingle) 4, PlayerBodyCall(player, "ApplyArmorDamage", (FixedSingle) 8));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FrozenBodyBarrierTracksEverySubpixelOfDoorTravel(bool enhanced)
    {
        var player = BodyBarrierPlayer(enhanced);
        player.Origin = (120.75, 64.25);
        PlayerBodyCall(player, "ApplyArmorDamage", (FixedSingle)8);
        PlayerBodyCall(player, "RecoverBodyBarrier");
        var effect = Assert.Single(engine.Entities.OfType<X3BodyBarrierEffect>());
        // The door may take control before the pending spawn is dispatched.
        Assert.Same(player, effect.Parent);
        Assert.Equal(player.Origin, effect.Origin);
        player.Origin += (1.5, -0.5);
        Assert.Equal(player.Origin, effect.Origin);
        effect.NotifySpawn();
        effect.PostSpawn();
        var state = player.BodyBarrierState;
        // A door moves X while the barrier receives neither Think nor PostThink.
        for (int tick = 0; tick < 128; tick++)
        {
            if (tick == 64) player.Direction = player.Direction.Oposite();
            player.Origin += (1.5, tick < 64 ? 0.25 : -0.25);
            Assert.Equal(player.PixelOrigin, effect.PixelOrigin);
            Assert.Equal(player.Origin, effect.Origin);
            Assert.Equal(state, player.BodyBarrierState);
        }
        Assert.Same(player, effect.Parent);
        Assert.Contains(effect, player.Childs);
    }

    [Fact]
    public void BarrierFollowsCompletedPlayerMotionWithoutSharingPlayerBlinkOrAdvancingItsClockTwice()
    {
        var player = BodyBarrierPlayer(false);
        PlayerBodyCall(player, "ApplyArmorDamage", (FixedSingle) 8);
        PlayerBodyCall(player, "RecoverBodyBarrier");
        var effect = Assert.Single(engine.Entities.OfType<X3BodyBarrierEffect>());
        effect.NotifySpawn();
        effect.PostSpawn();
        Assert.True(player.BodyBarrierState.Initialized);
        Assert.True(effect.Visible);
        var state = player.BodyBarrierState;
        player.Origin = (140.5, 88.25);
        player.InvisibleOnNextFrame = true;
        typeof(X3BodyBarrierEffect).GetMethod("OnPostThink", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(effect, null);
        Assert.Equal(new Vector(140, 88), effect.PixelOrigin);
        Assert.Equal(player.Origin, effect.Origin);
        Assert.True(effect.Visible);
        Assert.False(effect.Animating);
        Assert.True(effect.InitializeInCurrentUpdate);
        Assert.Equal(state, player.BodyBarrierState);
    }

    [Fact]
    public void OptionalArmorSnapshotRestoresBarrierClockAndValidatesBeforeChangingLiveDashOrBarrier()
    {
        var player = BodyBarrierPlayer(true);
        player.BodyBarrier.ApplyDamage(8, true);
        player.BodyBarrier.TryAllocate();
        for (int i = 0; i < 40; i++)
            player.BodyBarrier.Advance();
        var expected = player.BodyBarrierState;
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime", flags)!;
        string json = (string) capture.Invoke(engine, null)!;
        player.BodyBarrier.Advance();
        restore.Invoke(engine, [json]);
        Assert.Equal(expected, player.BodyBarrierState);
        string corrupt = json.Replace("\"Lifetime\":" + expected.Lifetime, "\"Lifetime\":999");
        var error = Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [corrupt]));
        Assert.IsType<InvalidDataException>(error.InnerException);
        Assert.Equal(expected, player.BodyBarrierState);
        restore.Invoke(engine, [null]);
        Assert.Equal(default, player.BodyBarrierState);
        Assert.Null(capture.Invoke(engine, null));
    }
}
