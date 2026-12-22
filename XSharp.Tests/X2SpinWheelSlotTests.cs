using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareSpinWheelSlots(bool bounded = true)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var player = PrepareNativeChargeHost();
        player.Origin = (100, 100);
        player.Direction = Direction.RIGHT;
        engine.PlayerProfile = PlayerProfile.X2;
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        engine.UseOriginalObjectSlots = bounded;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("wheel", new LevelDefinition("test", () => new MemoryStream())));
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 27; i++) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.SpinWheelSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(SpriteEffect), typeof(X2SpinWheelDust), typeof(X2SpinWheelWeapon) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.RegisterSpecialWeapon(new(BaseEngine.SpinWheelWeaponId, "Spin Wheel", 7168, 256)
        {
            SourceGame = OriginalGame.X2, ChargeGame = OriginalGame.X2, ChargedShotCost = 768
        }, new(p => Fire(p, false)) { ChargedFire = p => Fire(p, true) });
        Assert.True(engine.TryUnlockWeapon(BaseEngine.SpinWheelWeaponId));
        Assert.True(engine.TrySelectWeapon(BaseEngine.SpinWheelWeaponId));
        return player;

        bool Fire(Player p, bool charged) =>
            (bool)typeof(BaseEngine).GetMethod("FireSpinWheel", flags)!.Invoke(engine, [p, charged])!;
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    [InlineData(true, 4)]
    [InlineData(true, 9)]
    public void SpinWheelUsesFirstFreeX2WeaponRecords(bool charged, int free)
    {
        var player = PrepareSpinWheelSlots();
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X2).Pool;
        for (int i = 0; i < 9; i++) Assert.True(slots.TryAllocate(1000 + i, out _));
        for (int i = 0; i < free; i++)
            slots.Release(1000 + i, i == 0 ? new Vector(0.25, 0.75) : new Vector(0.5, 0.0625));
        var energy = engine.GetWeaponEnergy(BaseEngine.SpinWheelWeaponId);
        Assert.Equal(free > 0, engine.TryFireSelectedWeapon(player, charged));
        if (free == 0)
        {
            Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.SpinWheelWeaponId));
            Assert.Empty(engine.Entities.OfType<X2SpinWheelWeapon>());
            return;
        }
        var root = Assert.Single(engine.Entities.OfType<X2SpinWheelWeapon>());
        Assert.Equal(free - 1, slots.FreeCount);
        root.NotifySpawn();
        root.PostSpawn();
        Assert.Equal(new SnesObjectSlot(0x10D8, 64, 192).ApplyFractions(player.SpecialWeaponGunOrigin), root.Origin);
        if (charged)
        {
            for (int i = 0; i < 20 && root.ChargedState.Phase != 4; i++) AdvanceSpecialSlot(root);
            Assert.Equal(4, root.ChargedState.Phase);
            var parts = engine.Entities.OfType<X2SpinWheelWeapon>().Where(w => w.FragmentNumber > 0)
                .OrderByDescending(w => w.FragmentNumber).ToArray();
            Assert.Equal(free - 1, parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                Assert.Equal(8 - i, part.FragmentNumber);
                Assert.True(slots.TryGetOwnedSlot(part.Index, out var slot));
                Assert.Equal(0x1118 + 64 * i, slot.Address);
                part.NotifySpawn();
                part.PostSpawn();
                Assert.Equal(new SnesObjectSlot(0, 128, 16).ApplyFractions(part.Origin), part.Origin);
                part.Kill();
            }
        }
        root.Kill();
        Assert.Equal(free, slots.FreeCount);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void SpinWheelLandingUsesSeparateSmallEffectRecords(bool bounded, bool full)
    {
        var player = PrepareSpinWheelSlots(bounded);
        for (int x = 0; x < 256; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 144), CollisionData.SOLID2);
        var effects = bounded ? SnesObjectPoolController.GetOrCreate(engine, 0xB48, 32, 12).Pool : null;
        if (effects != null)
        {
            for (int i = 0; i < 12; i++) Assert.True(effects.TryAllocate(1000 + i, out _));
            if (!full) effects.Release(1003, new Vector(0.5, 0.25));
        }
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var root = Assert.Single(engine.Entities.OfType<X2SpinWheelWeapon>());
        root.NotifySpawn();
        root.PostSpawn();
        for (int i = 0; i < 100 && root.OrdinaryState.Phase != 4; i++) AdvanceSpecialSlot(root);
        Assert.Equal(4, root.OrdinaryState.Phase);
        if (full)
        {
            effects!.Release(1003, Vector.NULL_VECTOR);
            AdvanceSpecialSlot(root);
            Assert.Empty(engine.Entities.OfType<X2SpinWheelDust>());
        }
        else
        {
            var dust = Assert.Single(engine.Entities.OfType<X2SpinWheelDust>());
            dust.NotifySpawn();
            dust.PostSpawn();
            if (bounded)
            {
                Assert.Equal(0, effects!.FreeCount);
                Assert.Equal(new SnesObjectSlot(0, 128, 64).ApplyFractions(dust.Origin), dust.Origin);
            }
            else Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
        }
        root.Kill();
        if (bounded) Assert.Equal(1, effects!.FreeCount);
    }
}
