using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void RegisterTriadForSlotTests()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 48; i++) sequence.AddFrame(new Box(0, 0, 64, 64), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.TriadThunderSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        var type = typeof(X3TriadThunderWeapon);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fire = typeof(BaseEngine).GetMethod("FireTriad", flags)!;
        const string id = BaseEngine.TriadThunderWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Triad Thunder", 7168, 256)
            { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 768,
              EnergyUnitsPerPoint = 256, NativeEnergyCosts = true },
            new(p => (bool)fire.Invoke(engine, [p, false])!) { ChargedFire = p => (bool)fire.Invoke(engine, [p, true])! });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
    }

    private Probe PrepareSpecialSlots(int free)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareGravityHost();
        player.Origin = (128.75, 112.25);
        engine.UseOriginalObjectSlots = true;
        var pool = engine.X3WeaponPool().Pool;
        for (int i = 0; i < 9; i++)
        {
            Assert.True(pool.TryAllocate(1000 + i, out _));
            pool.WriteRetainedWord(1000 + i, 0x20, 0xBA08);
            pool.WriteRetainedByte(1000 + i, 0x3A, 11);
        }
        for (int i = 0; i < free; i++) pool.Release(1000 + i, (0.5, 0.625));
        return player;
    }

    private void AdvanceSpecialSlot(Weapon shot)
    {
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, engine.FrameCounter + 1);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    [InlineData(false, 3)]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    [InlineData(true, 3)]
    public void TriadAdmitsLeaderThenAllocatesEachSatelliteIndependently(bool charged, int free)
    {
        var player = PrepareSpecialSlots(free);
        RegisterTriadForSlotTests();
        var pool = engine.X3WeaponPool().Pool;
        Assert.Equal(free > 0, engine.TryFireSelectedWeapon(player, charged));
        Assert.Equal(free == 0 ? 7168 : charged ? 6400 : 6912, engine.GetWeaponEnergy(BaseEngine.TriadThunderWeaponId));
        var parts = engine.Entities.OfType<X3TriadThunderWeapon>().OrderBy(w => w.PartIndex).ToArray();
        Assert.Equal(free, parts.Length);
        Assert.Equal(0, pool.FreeCount);
        foreach (var part in parts)
        {
            part.CreateResources();
            part.NotifySpawn();
            part.PostSpawn();
            Assert.Equal(charged ? part.PartIndex == 0 ? 0xBA72 : 0xBA76 : 0xB93C, pool.ReadRetainedWord(part.Index, 0x20));
            Assert.Equal(charged ? 11 : 128, pool.ReadRetainedByte(part.Index, 0x3A));
            Assert.Equal(charged ? Vector.NULL_VECTOR : new Vector(0.5, 0.625), part.Origin - part.PixelOrigin);
        }
        if (charged || free == 0) return;
        // A missing satellite breaks the link on the first phase-2 tick.
        // Normal discharge on tick 76 jumps over the clear at $01:9B7E.
        for (int i = 1; i <= (free < 3 ? 9 : 76); i++)
            foreach (var part in parts)
            {
                AdvanceSpecialSlot(part);
                Assert.Equal(free < 3 && i == 9 ? 0 : 128, pool.ReadRetainedByte(part.Index, 0x3A));
            }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GravitySlotChangesAtExpansionAndReturnOnlyForOrdinaryShots(bool charged)
    {
        var player = PrepareSpecialSlots(1);
        Assert.True(engine.FireGravityWell(player, charged));
        var field = Assert.Single(engine.Entities.OfType<X3GravityWellWeapon>());
        field.CreateResources();
        field.NotifySpawn();
        field.PostSpawn();
        var pool = engine.X3WeaponPool().Pool;
        Assert.Equal(charged ? 0xBA08 : 0xB9E0, pool.ReadRetainedWord(field.Index, 0x20));
        Assert.Equal(11, pool.ReadRetainedByte(field.Index, 0x3A));
        if (charged) return;
        for (int i = 0; i < 300 && field.Phase != 8; i++)
        {
            AdvanceSpecialSlot(field);
            Assert.Equal(field.Phase is 4 or 6 ? 0xB9E5 : 0xB9E0, pool.ReadRetainedWord(field.Index, 0x20));
            Assert.Equal(field.Phase < 4 ? 11 : field.Timer, pool.ReadRetainedByte(field.Index, 0x3A));
        }
        Assert.Equal(8, field.Phase);
    }
}
