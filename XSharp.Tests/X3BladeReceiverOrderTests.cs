using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private X3SpinningBladeWeapon[] StartCatfishBlade(bool charged)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = PrepareCrablasterHost();
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", runtime.Object);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string key) => (T)typeof(BaseEngine).GetField(key, flags)!.GetValue(engine)!;
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        var sheet = new Sheet();
        var frames = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 74; i++)
            frames.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
        Field<Dictionary<string, int>>("spriteSheetsByName")[BaseEngine.SpinningBladeSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X3SpinningBladeWeapon), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var fire = typeof(BaseEngine).GetMethod("FireSpinningBlade", flags)!
            .CreateDelegate<Func<Player, bool, bool>>(engine);
        const string id = BaseEngine.SpinningBladeWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Spinning Blade", 7168, 256)
            { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 768 },
            new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
        engine.TryUnlockWeapon(id);
        engine.TrySelectWeapon(id);
        player.Origin = (128, 112);
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var parts = engine.Entities.OfType<X3SpinningBladeWeapon>().OrderBy(p => p.Index).ToArray();
        Assert.Equal(charged ? 3 : 2, parts.Length);
        for (int i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            part.CreateResources();
            part.NotifySpawn();
            part.PostSpawn();
            Assert.True(engine.X3WeaponPool().Pool.TryGetOwnedSlot(part.Index, out var slot));
            Assert.Equal(0x10D8 + 64 * i, slot.Address);
        }
        for (int i = 0; i < (charged ? 21 : 5); i++) AdvanceDepartureParts(parts);
        if (!charged) player.Origin = (20, 20);
        return parts;
    }

    [Fact]
    public void OrdinaryBladeExitQueuesOneClosingSoundPerSlotAfterTheLastMovement()
    {
        var parts = StartCatfishBlade(false);
        var sounds = new List<byte>();
        engine.NativeSoundRequested += cue => sounds.Add(cue.Command);
        engine.Camera.LeftTop = (512, 0);
        var before = parts[0].Origin;
        AdvanceDepartureParts(parts);
        Assert.NotEqual(before, parts[0].Origin);
        Assert.All(parts, part => Assert.False(part.Visible));
        var hidden = parts[0].Origin;
        AdvanceDepartureParts(parts);
        Assert.NotEqual(hidden, parts[0].Origin);
        Assert.All(parts, part => Assert.False(part.MarkedToRemove));
        Assert.Empty(sounds);
        AdvanceDepartureParts(parts);
        Assert.All(parts, part => Assert.True(part.MarkedToRemove));
        Assert.Equal(new byte[] { 0x39, 0x39 }, sounds);
    }

    [Theory]
    [InlineData(12, 12, 3, 3, 3, 3)]
    [InlineData(1, 12, 0, 3, 0, 0)]
    [InlineData(12, 1, 3, 0, 0, 0)]
    [InlineData(1, 1, 0, 0, 0, 0)]
    public void OrdinaryBladesCarryTheLastResponseThroughPendingRemoval(
        int hp1, int hp2, int a0, int b0, int a1, int b1)
    {
        var parts = StartCatfishBlade(false);
        var a = SpawnCrablaster(parts[0].Origin);
        var b = SpawnCrablaster(parts[0].Origin);
        a.Health = hp1;
        b.Health = hp2;
        Assert.All(parts, part => Assert.True(part.CanHit(a)));
        AdvanceSparkActor(a);
        Assert.Equal(a0 == 0, parts[0].CanHit(b));
        AdvanceSparkActor(b);
        Assert.Equal((a0, b0), (a.Health.Floor(), b.Health.Floor()));
        Assert.All(parts, part => Assert.False(part.MarkedToRemove));
        AdvanceDepartureParts(parts);
        Assert.All(parts, part => Assert.False(part.MarkedToRemove));
        if (a.Health > 0) AdvanceSparkActor(a);
        if (b.Health > 0) AdvanceSparkActor(b);
        Assert.Equal((a1, b1), (a.Health.Floor(), b.Health.Floor()));
        AdvanceDepartureParts(parts);
        Assert.True(parts[0].MarkedToRemove);
        if (hp1 == 12 && hp2 == 12) Assert.True(parts[1].MarkedToRemove);
    }

    [Theory]
    [InlineData(12, 12, 0, 0, true)]
    [InlineData(31, 12, 1, 12, false)]
    [InlineData(12, 31, 0, 1, false)]
    public void ChargedBladeOwnsBothLinksUntilTheLateResponse(
        int hp1, int hp2, int a0, int b0, bool attached)
    {
        var parts = StartCatfishBlade(true);
        var a = SpawnCrablaster(parts[0].Origin);
        var b = SpawnCrablaster(parts[0].Origin);
        a.Health = hp1;
        b.Health = hp2;
        Assert.Equal(BladePart.Disc, parts[0].Part);
        Assert.Equal(BladePart.Hub, parts[1].Part);
        Assert.Equal(BladePart.Cable, parts[2].Part);
        Assert.True(parts[0].CanHit(a));
        Assert.All(parts.Skip(1), link => Assert.False(link.CanHit(a)));
        AdvanceSparkActor(a);
        Assert.Equal(a0 == 0, parts[0].CanHit(b));
        AdvanceSparkActor(b);
        Assert.Equal((a0, b0), (a.Health.Floor(), b.Health.Floor()));
        AdvanceDepartureParts(parts);
        Assert.Equal(attached, parts[0].HoldsFiringPose(engine.Player));
        Assert.All(parts, part => Assert.False(part.MarkedToRemove));
        if (a.Health > 0) AdvanceSparkActor(a);
        if (b.Health > 0) AdvanceSparkActor(b);
        Assert.Equal((a0, b0), (a.Health.Floor(), b.Health.Floor()));
        AdvanceDepartureParts(parts);
        Assert.False(parts[0].MarkedToRemove);
        Assert.All(parts.Skip(1), link => Assert.Equal(!attached, link.MarkedToRemove));
    }
}
