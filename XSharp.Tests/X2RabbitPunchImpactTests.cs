using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private IX2CameraActorSlotSource PrepareRabbitImpactSlots()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        engine.UseOriginalObjectSlots = true;

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T) typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X2ActorDispatcher), typeof(Enemy), typeof(RideroidG) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new Sheet();
        EnemyDefinition.AddSequences(sheet, RideroidG.Data);
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")[RideroidG.Data.Key] = sheets.Count;
        Field<Dictionary<string, int>>("precachedPalettesByName")[RideroidG.Data.Key] = 0;
        sheets.Add(sheet);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        return dispatcher;
    }

    // Both receivers overlap the first live fist. The low enemy slot is
    // always the mounted pilot, even when its engine entity was created last.
    [Theory]
    [InlineData(true, false, 48, true, 32, 64, 8)]
    [InlineData(true, true, 48, true, 32, 64, 8)]
    [InlineData(false, true, 48, true, 32, 64, 8)]
    [InlineData(false, false, 16, true, 0, 48, 8)]
    [InlineData(false, true, 15, true, 0, 48, 8)]
    [InlineData(false, false, 16, false, 0, 64, 6)]
    public void X2RabbitPunchOrdersReceiversAndStopsOnlyOnASurvivingNumericResponse(
        bool protectedPilot, bool reverseCreation, int hp, bool overlapSecond,
        int firstHealth, int secondHealth, int retainedPhase)
    {
        var (player, armor) = BoardRabbit();
        var enemies = PrepareRabbitImpactSlots();
        var weapons = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        var second = reverseCreation ? engine.Entities.Create<RabbitTarget>().Target : null;
        var first = engine.Entities.Create<RideroidG>(new
        {
            Origin = armor.Origin + (25, 20),
            StartsMounted = true
        }).Target;
        first.Spawn();
        first.CreateResources();
        first.NotifySpawn();
        first.PostSpawn();
        first.Health = hp;
        first.ContactDamage = 0;
        second ??= engine.Entities.Create<RabbitTarget>().Target;
        second.Alive = true;
        second.Health = 64;
        second.ContactDamage = 0;
        second.Origin = armor.Origin + (overlapSecond ? 25 : 120, 4);
        Assert.True(enemies.TryReserveCameraActorUntilDeath(first, out var low));
        Assert.True(enemies.TryReserveCameraActorUntilDeath(second, out var high));
        Assert.True(low.Address < high.Address);
        Assert.Equal(reverseCreation, first.Index > second.Index);
        if (protectedPilot)
        {
            // A preceding ordinary punch leaves 32 HP and selects row 5.
            armor.Hurt(first, 16);
            Assert.Equal(32, first.Health.Floor());
        }

        int active = 0;
        for (int visit = 0; visit < 24; visit++)
        {
            var input = visit == 0 ? Keys.SHOT : Keys.NONE;
            armor.ReadRiderInput(player, input, input);
            AdvanceRabbit(armor);
            if (!armor.PunchActive)
                continue;
            active++;
            if (active == 1)
            {
                Assert.Equal(firstHealth, first.Health.Floor());
                Assert.Equal(secondHealth, second.Health.Floor());
                Assert.Equal(retainedPhase == 8 ? 1 : 0, weapons.ReadRetainedByte(armor.Index, 0x30));
                first.Origin += (120, 0);
                if (!protectedPilot)
                    second.Origin += (120, 0);
            }
            else if (active == 2 && protectedPilot)
            {
                // The previous visit's inhibit clears before the new scan.
                Assert.Equal(48, second.Health.Floor());
                Assert.Equal(1, weapons.ReadRetainedByte(armor.Index, 0x30));
                second.Origin += (120, 0);
            }
            else
                Assert.Equal(0, weapons.ReadRetainedByte(armor.Index, 0x30));
        }
        Assert.True(active > 2);
        Assert.Equal(9, weapons.FreeCount);
        Assert.True(weapons.TryAllocate(2000, out _));
        Assert.Equal(retainedPhase, weapons.ReadRetainedByte(2000, 0x30));
        Assert.Equal(0x19, weapons.ReadRetainedByte(2000, 0x0A));
        weapons.Release(2000, armor.Origin);
    }
}
