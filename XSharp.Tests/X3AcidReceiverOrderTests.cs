using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private List<X3AcidBurstWeapon> StartAcidContact(AcidPart part, bool floor = false)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = PrepareCrablasterHost();
        var level = new Mock<IRomLevelRuntime>();
        level.SetupGet(x => x.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", level.Object);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);

        using var resource = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.AcidBurstResource);
        Assert.NotNull(resource);
        BaseEngine.ReadWeaponPoses(resource, 57);
        var program = new byte[238];
        resource.ReadExactly(program);
        Set("acidBurstProgram", program);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string key) => (T)typeof(BaseEngine).GetField(key, flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var frames = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 57; i++)
            frames.AddFrame(new Box(0, 0, 1, 1), Box.EMPTY_BOX, 1, i == 0);
        sheet.AddFrameSquence("HawkVapor").AddFrame(new Box(0, 0, 1, 1), Box.EMPTY_BOX, 1, true);
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        var names = Field<Dictionary<string, int>>("spriteSheetsByName");
        names[BaseEngine.X3WeaponEffects] = names[BaseEngine.AcidBurstSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X3AcidBurstWeapon), typeof(SnesObjectPoolController), typeof(X3HawkVapor) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
        player.Origin = (128, 112);
        Assert.True(engine.SpawnAcid(player, player.Origin, Direction.LEFT, part, AcidSurface.Floor));
        var parts = new List<X3AcidBurstWeapon>();
        void Admit()
        {
            while (engine.Entities.OfType<X3AcidBurstWeapon>().Where(w => !parts.Contains(w))
                   .OrderBy(w => w.Index).FirstOrDefault() is { } shot)
            {
                shot.CreateResources();
                shot.NotifySpawn();
                shot.PostSpawn();
                Assert.True(engine.X3WeaponPool().Pool.TryGetOwnedSlot(shot.Index, out var slot));
                Assert.Equal(0x10D8 + 64 * parts.Count, slot.Address);
                parts.Add(shot);
            }
        }
        Admit();
        player.Origin = (20, 20);
        if (floor)
        {
            typeof(X3AcidBurstWeapon).GetMethod("Splash", flags)!.Invoke(parts[0], [AcidSurface.Floor]);
            for (int i = 1; i <= 30; i++)
            {
                AdvanceDepartureParts(parts.ToArray());
                Admit();
                Assert.Equal(i < 21 ? 1 : 5, parts.Count);
                Assert.All(parts, shot => Assert.Equal(0, shot.Damage.Floor()));
            }
        }
        else
        {
            int age = part switch { AcidPart.Splash => 9, AcidPart.Droplet => 10, _ => 1 };
            for (int i = 0; i < age; i++)
            {
                if (part == AcidPart.Droplet) Assert.Equal(0, parts[0].Damage.Floor());
                AdvanceDepartureParts(parts.ToArray());
            }
        }
        return parts;
    }

    [Theory]
    [InlineData(AcidPart.Normal, 1, 3)]
    [InlineData(AcidPart.Normal, 12, 12)]
    [InlineData(AcidPart.High, 1, 3)]
    [InlineData(AcidPart.High, 12, 3)]
    [InlineData(AcidPart.Splash, 1, 3)]
    [InlineData(AcidPart.Splash, 12, 12)]
    [InlineData(AcidPart.Droplet, 1, 7)]
    [InlineData(AcidPart.Droplet, 12, 12)]
    public void AcidReusesOnlyTheRecordWhichKilledItsFirstTarget(AcidPart part, int hp, int expected)
    {
        var parts = StartAcidContact(part);
        var first = parts[0];
        var body = SpawnCrablaster(first.Origin);
        var other = SpawnCrablaster(first.Origin);
        body.Health = hp;
        AdvanceSparkActor(body);
        Assert.Equal(hp == 1 ? 0 : part == AcidPart.Droplet ? 7 : 3, body.Health.Floor());
        Assert.Equal(hp == 1, first.CanHit(other));
        AdvanceSparkActor(other);
        Assert.Equal(expected, other.Health.Floor());
        if (part != AcidPart.High) return;
        Assert.Equal(hp == 1, parts[1].CanHit(other));
        AdvanceDepartureParts(parts.ToArray());
        AdvanceSparkActor(other);
        Assert.Equal(hp == 1 ? 0 : 3, other.Health.Floor());
    }

    [Theory]
    [InlineData(AcidPart.Normal, 29)]
    [InlineData(AcidPart.Splash, 1)]
    [InlineData(AcidPart.Droplet, 4)]
    public void AcidEngagementRetainsEachPartsOwnClock(AcidPart part, int deadline)
    {
        var shot = Assert.Single(StartAcidContact(part));
        var body = SpawnCrablaster(shot.Origin);
        AdvanceSparkActor(body);
        Assert.False(shot.CanHit(body));
        for (int i = 0; i < deadline; i++)
        {
            Assert.False(shot.MarkedToRemove);
            AdvanceDepartureParts(shot);
        }
        Assert.True(shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(12, 12, 7, 7, 2, 7, 2, 7)]
    [InlineData(1, 12, 0, 7, 0, 2, 0, 0)]
    [InlineData(12, 1, 7, 0, 2, 0, 0, 0)]
    public void AcidFloorChildrenStayArmedAcrossTwoWoundedReceiverOrders(
        int first, int second, int a0, int b0, int a1, int b1, int a2, int b2)
    {
        var parts = StartAcidContact(AcidPart.Normal, floor: true);
        var a = SpawnCrablaster(parts[0].Origin);
        var b = SpawnCrablaster(parts[0].Origin);
        a.Health = first;
        b.Health = second;
        foreach (var (left, right) in new[] { (a0, b0), (a1, b1), (a2, b2) })
        {
            AdvanceDepartureParts(parts.ToArray());
            if (a.Health > 0) AdvanceSparkActor(a);
            if (b.Health > 0) AdvanceSparkActor(b);
            Assert.Equal(left, a.Health.Floor());
            Assert.Equal(right, b.Health.Floor());
        }
    }
}
