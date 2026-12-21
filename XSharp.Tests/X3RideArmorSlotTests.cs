using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(7, 2)]
    [InlineData(8, 1)]
    [InlineData(9, 0)]
    public void RideArmorVolleySharesThePlayerWeaponPool(int occupied, int expected)
    {
        PrepareFrostShield();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(ChimeraRideArmor), typeof(X3RideArmorShot) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        foreach (var name in new[] { "Frog", "Hawk", "Chimera", "Kangaroo" })
        {
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < 16; i++)
                sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, i == 0);
        }
        names[nameof(X3RideArmorShot)] = names[nameof(ChimeraRideArmor)] = sheets.Count;
        sheets.Add(sheet);

        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X3).Pool;
        var memory = new byte[8192];
        for (int i = 0; i < 9; i++)
        {
            int start = 0x10D8 + 64 * i;
            if (i < occupied) memory[start] = 1;
            memory[start + 4] = 64;
            memory[start + 7] = 128;
            memory[start + 0x3A] = 12;
        }
        pool.ImportInitialState(memory);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Origin = (100.75, 100.5);
        armor.Direction = Direction.RIGHT;
        typeof(ChimeraRideArmor).GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor, RideArmorModels.Frog);
        Assert.True((bool)typeof(ChimeraRideArmor).GetMethod("FirePair", flags)!.Invoke(armor, null)!);
        var shots = engine.Entities.OfType<X3RideArmorShot>().ToArray();
        Assert.Equal(expected, shots.Length);
        Assert.Equal(0, pool.FreeCount);
        for (int i = 0; i < expected; i++)
        {
            var shot = shots[i];
            Assert.True(pool.TryGetOwnedSlot(shot.Index, out _));
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            Assert.Equal(new Vector(i == 0 ? 102.25 : 128.25, 98.5), shot.Origin);
            Assert.Equal(12, pool.ReadRetainedByte(shot.Index, 0x3A));
            shot.Kill();
        }
        Assert.Equal(expected, pool.FreeCount);
    }
}
