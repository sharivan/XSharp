using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;

public sealed class BreakablePolicyTests
{
    [Fact]
    public void ExplosionOffsetsPreserveSignedPairsAndRejectMalformedBursts()
    {
        Assert.Empty(Breakable.ParseExplosionOffsets(""));
        Assert.Equal(new Vector[] { (-16, -16), (16, -4), (-20, 8), (24, 16) },
            Breakable.ParseExplosionOffsets("-16,-16; 16,-4; -20,8; 24,16"));
        foreach (string invalid in new[] { "12", "0,1;2,bad", "1,2,3", "0,32768" })
            Assert.Throws<System.InvalidOperationException>(() => Breakable.ParseExplosionOffsets(invalid));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ImpactPartsOverrideVariantsWithoutChangingTheWeaponIdentity(bool secondary)
    {
        const string rules = "triad_thunder:charged=48;triad_thunder:charged:ground=30;frost_shield:normal=0";
        var target = new Breakable { AcceptedWeapons = "triad_thunder:charged,frost_shield:normal",
            WeaponDamage = rules, SecondaryDamage = rules };
        var ground = new X3TriadThunderWeapon { Actor = 0x0F };
        var field = new X3TriadThunderWeapon { Actor = 0x12 };
        Assert.Equal(field.AttackIdentity, ground.AttackIdentity);
        Assert.True(target.TryResolveImpact(ground.AttackIdentity, 2, secondary, out var damage, ground.ImpactPart));
        Assert.Equal((FixedSingle)30, damage);
        Assert.True(target.TryResolveImpact(field.AttackIdentity, 2, secondary, out damage, field.ImpactPart));
        Assert.Equal((FixedSingle)48, damage);
        Assert.True(target.TryResolveImpact(new("frost_shield"), 1, secondary, out damage));
        Assert.Equal((FixedSingle)0, damage);
        Assert.False(target.TryResolveImpact(new("frost_shield", "charged"), 1, secondary, out _));
        Assert.Equal("arc", new X3TriadThunderWeapon { Actor = 0x1B }.ImpactPart);
        Assert.Equal("second", new X3CrossShotWeapon { Variant = 1 }.ImpactPart);
    }

    [Fact]
    public void PersistentContactAlsoResolvesTheComponentAndResistance()
    {
        var target = new Breakable { AcceptedWeapons = "triad_thunder:charged", WeaponDamage = "triad_thunder:charged:ground=30" };
        var attack = new X3TriadThunderWeapon { Actor = 0x0F };
        Assert.Equal((FixedSingle)30, target.ResolvePersistentWeaponDamage(attack, 7));
        target.AcceptedWeapons = "buster";
        Assert.Equal((FixedSingle)0, target.ResolvePersistentWeaponDamage(attack, 7));
    }

    [Fact]
    public void TwoAreasShareOneReceiverButResolveDifferentAttackRules()
    {
        var target = new Breakable
        {
            Origin = (100, 100),
            Bounds = new Box(Vector.NULL_VECTOR, (-40, -48), (-8, 48)),
            SecondaryBounds = new Box(Vector.NULL_VECTOR, (-88, -48), (-40, 48)),
            AcceptedWeapons = "tornado_fang",
            WeaponDamage = "tornado_fang:charged=4",
            SecondaryDamage = "buster:charged=8;tornado_fang=1"
        };
        Assert.Equal(2, target.HitboxPartCount);
        Assert.Equal((FixedSingle)60, target.GetHitboxPart(0).Left);
        Assert.Equal((FixedSingle)12, target.GetHitboxPart(1).Left);
        Assert.False(target.TryResolveImpact(new("buster", "charged"), 1, false, out _));
        Assert.True(target.TryResolveImpact(new("buster", "charged"), 1, true, out var damage));
        Assert.Equal((FixedSingle)8, damage);
        Assert.True(target.TryResolveImpact(new("tornado_fang", "charged"), 1, false, out damage));
        Assert.Equal((FixedSingle)4, damage);
        Assert.True(target.TryResolveImpact(new("tornado_fang", "charged"), 9, true, out damage));
        Assert.Equal((FixedSingle)1, damage);
        target.SecondaryDamage = "";
        Assert.Equal(1, target.HitboxPartCount);
        Assert.False(target.TryResolveImpact(new("tornado_fang"), 1, true, out _));
    }

    [Fact]
    public void SpinWheelKeepsInclusiveContactWhenRestingOnTheTopEdgeOfABlock()
    {
        var wheel = new X2SpinWheelWeapon { Origin = (100, 100), Damage = 2 };
        var block = new Breakable { Origin = (100, 118) };
        var touch = typeof(X2SpinWheelWeapon).GetMethod("CheckTouching", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.True((bool)touch.Invoke(wheel, [block]));
        block.Origin = (100, 119);
        Assert.False((bool)touch.Invoke(wheel, [block]));
    }
    [Theory]
    [InlineData(30, 14)]
    [InlineData(33, 32)]
    public void LargeBlocksTranslateSourceVariantsIntoNamedMapReplacements(int variant, int map)
    {
        var props = NativeBreakableCatalog.GetX2Properties(0x66, variant);
        Assert.Equal($"0,0,{map};0,16,{map};16,0,{map};16,16,{map}", props["MapReplacements"].GetString());
        Assert.Equal(-17, props["Bounds"].GetProperty("mins").GetProperty("x").GetInt32());
        Assert.DoesNotContain("subid", props.Keys);
        Assert.Throws<InvalidOperationException>(() => NativeBreakableCatalog.GetX2Properties(0x66, 0));
    }
    [X2SourceFact]
    public void BreakableCatalogMatchesNativeResistanceAndLargeMapRecipes()
    {
        string path = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2");
        byte[] rom = File.ReadAllBytes(path); if (rom.Length % 0x8000 == 512) rom = rom[512..];
        int Offset(int address) => ((address >> 16) & 0x7F) * 0x8000 + (address & 0x7FFF);
        var row = rom.AsSpan(Offset(0x06F727), 38).ToArray();
        Assert.Equal(new[] { 4, 10, 15, 19 }, row.Select((damage, index) => (damage, index)).Where(x => x.damage != 128).Select(x => x.index));
        Assert.Equal(new byte[] { 16, 1, 1, 5 }, new[] { 4, 10, 15, 19 }.Select(i => row[i]));
        foreach (var (variant, selector) in new[] { (30, 11), (33, 9) })
        {
            var writes = XSharp.MegaEDX.Mmx2MapRecipes.ReadForeground(rom, 7, selector);
            Assert.Equal(NativeBreakableCatalog.GetX2Properties(0x66, variant)["MapReplacements"].GetString(),
                string.Join(';', writes.Select(w => $"{w.X},{w.Y},{w.Map}")));
        }
    }
    private sealed class X2SourceFactAttribute : FactAttribute
    {
        public X2SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM.";
        }
    }
    [Theory]
    [InlineData("spin_wheel", "normal", true, 1)]
    [InlineData("spin_wheel", "charged", true, 5)]
    [InlineData("shoryuken", "normal", true, 16)]
    [InlineData("giga_crush", "normal", true, 1)]
    [InlineData("buster", "normal", false, 0)]
    [InlineData("buster", "charged", false, 0)]
    [InlineData("strike_chain", "charged", false, 0)]
    public void ReviewedX2PresetUsesNamedWeaponsAndTheirOwnDamage(string weapon, string variant, bool accepts, int expected)
    {
        Assert.True(NativeBreakableCatalog.TryGetX2(0x64, out var properties));
        var values = EntitySchema.ReadProperties(EntitySchema.Describe("func_breakable", typeof(Breakable)), properties);
        var target = new Breakable();
        foreach (var pair in values) typeof(Breakable).GetProperty(pair.Key)!.SetValue(target, pair.Value);
        Assert.Equal(accepts, target.TryResolveWeaponDamage(new(weapon, variant), 100, out var damage)); Assert.Equal((FixedSingle)expected, damage);
        Assert.Equal(RejectedWeaponBehavior.Reflect, target.RejectedWeapons); Assert.Equal((FixedSingle)2, target.StartingHealth);
        Assert.False(properties.TryGetProperty("subid", out _));
    }
    [Fact]
    public void CustomPolicySupportsVariantsWildcardIncomingDamageAndRuntimeReconfiguration()
    {
        var target = new Breakable { AcceptedWeapons = "buster:semi_charged, spin_wheel", WeaponDamage = "spin_wheel=3;spin_wheel:charged=9" };
        Assert.False(target.TryResolveWeaponDamage(new("buster"), 1, out _));
        Assert.True(target.TryResolveWeaponDamage(new("buster", "semi_charged"), 2.5, out var value)); Assert.Equal((FixedSingle)2.5, value);
        Assert.True(target.TryResolveWeaponDamage(new("spin_wheel", "charged"), 1, out value)); Assert.Equal((FixedSingle)9, value);
        target.AcceptedWeapons = "*"; target.WeaponDamage = "*=4";
        Assert.True(target.TryResolveWeaponDamage(new("custom_script_weapon"), 1, out value)); Assert.Equal((FixedSingle)4, value);
        target.AcceptedWeapons = ""; Assert.False(target.TryResolveWeaponDamage(new("custom_script_weapon"), 1, out _));
    }
    [Theory]
    [InlineData("spin_wheel=-1")]
    [InlineData("spin_wheel=NaN")]
    [InlineData("spin_wheel=Infinity")]
    [InlineData("spin_wheel=50000")]
    [InlineData("not a rule")]
    public void InvalidAuthoredDamageRulesAreRejected(string rule)
        => Assert.Throws<InvalidOperationException>(() => new Breakable { WeaponDamage = rule }.TryResolveWeaponDamage(new("test"), 1, out _));
    [Fact]
    public void GenericBreakableIsAnEditorClassWithBreakInputAndOutput()
    {
        var schema = EntitySchema.Classes().Single(c => c.Type == typeof(Breakable));
        Assert.Equal("func_breakable", schema.ClassName); Assert.Contains(schema.Inputs, i => i.Name == "Break");
        Assert.Contains(schema.Outputs, o => o.Name == "OnBreak"); Assert.Contains(schema.Properties, p => p.Name == "AcceptedWeapons");
        Assert.Contains(schema.Properties, p => p.Name == "RejectedWeapons");
    }
}

public sealed partial class LadderGapPhysicsTests
{
    public sealed class MapReceiver : Breakable
    {
        public void DestroyPlacement() => OnExplode();
        public bool Receive(Sprite source, ref FixedSingle damage) => base.OnTakeDamage(source, ref damage);
    }
    [Fact]
    public void SecondaryOnlyContactsUseTheWeakFaceAndOverlapsPreferThePrimaryFace()
    {
        var receiver = new MapReceiver
        {
            Origin = (100, 100),
            Bounds = new Box(Vector.NULL_VECTOR, (-40, -48), (-8, 48)),
            SecondaryBounds = new Box(Vector.NULL_VECTOR, (-88, -48), (-40, 48)),
            AcceptedWeapons = "tornado_fang",
            SecondaryDamage = "buster:normal=3",
            RejectedWeapons = RejectedWeaponBehavior.Reflect
        };
        var shot = new PolicyShot { Origin = (40, 100), Shape = new Box(Vector.NULL_VECTOR, (-3, -3), (3, 3)) };
        FixedSingle damage = 1;
        Assert.True(receiver.Receive(shot, ref damage));
        Assert.Equal((FixedSingle)3, damage);
        Assert.Equal(0, shot.Reflections);
        shot.Origin = (60, 100);
        Assert.False(receiver.Receive(shot, ref damage));
        Assert.Equal(1, shot.Reflections);
        receiver.AcceptedWeapons = "buster";
        receiver.WeaponDamage = "buster=0";
        damage = 1;
        Assert.False(receiver.Receive(shot, ref damage));
        Assert.Equal((FixedSingle)0, damage);
        Assert.Equal(1, shot.Reflections);
    }

    private sealed class PolicyShot : Weapon
    {
        public int Reflections;
        public override WeaponAttackIdentity AttackIdentity => new("buster");
        public override void Reflect() => Reflections++;
        protected override void OnHit(Enemy enemy, FixedSingle damage) { }
        public Box Shape { get; set; } = Box.EMPTY_BOX;
        protected override Box GetHitbox() => Shape;
    }
    [Fact]
    public void RejectedWeaponsCanEitherReflectOrBeIgnoredWithoutApplyingDamage()
    {
        var target = new MapReceiver { AcceptedWeapons = "spin_wheel", RejectedWeapons = RejectedWeaponBehavior.Reflect };
        var shot = new PolicyShot(); FixedSingle damage = 5;
        Assert.False(target.Receive(shot, ref damage)); Assert.Equal(1, shot.Reflections); Assert.Equal(0, damage);
        target.RejectedWeapons = RejectedWeaponBehavior.Ignore; damage = 5;
        Assert.False(target.Receive(shot, ref damage)); Assert.Equal(1, shot.Reflections); Assert.Equal(0, damage);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BreakingOneMapReceiverReplacesOnlyItsPlacedCellAndFiresItsOutputOncePerBreak(bool covered)
    {
        var layout = engine.World.ForegroundLayout;
        var original = layout.AddMap((32, 32), CollisionData.SOLID2);
        var successor = layout.AddMap(CollisionData.NONE); layout.SetMap((64, 32), original);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(Enemy), typeof(Breakable), typeof(MapReceiver) }) actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        MapReceiver receiver = engine.Entities.Create<MapReceiver>(new { Origin = new Vector(40, 40), ReplacementMapOffset = (int?)1 });
        var cover = layout.AddMap(CollisionData.SOLID);
        layout.AddMap(CollisionData.DOOR); // A different successor if the visible cover is used.
        if (covered)
            layout.PlaceGeometry(receiver, [((32, 32), cover)]);
        int fired = 0; receiver.Broken += _ => fired++; receiver.DestroyPlacement();
        if (covered)
        {
            Assert.Same(cover, layout.GetMapFrom((40, 40)));
            layout.RemoveGeometry(receiver);
        }
        Assert.Same(successor, layout.GetMapFrom((40, 40))); Assert.Same(original, layout.GetMapFrom((72, 40)));
        Assert.False(receiver.Respawnable); Assert.Equal(1, fired);
    }
    [Fact]
    public void AuthoredMultiMapReplacementsUseTheEntityAnchorAndPreserveOtherInstances()
    {
        var layout = engine.World.ForegroundLayout;
        var original = layout.AddMap((32, 32), CollisionData.SOLID2);
        var successor = layout.AddMap(CollisionData.NONE);
        foreach (var point in new Vector[] { (48, 32), (32, 48), (48, 48), (64, 32) }) layout.SetMap(point, original);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(Enemy), typeof(Breakable), typeof(MapReceiver) }) actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        MapReceiver receiver = engine.Entities.Create<MapReceiver>(new
        {
            Origin = new Vector(47, 47),
            ReplacementTilemap = "",
            MapReplacements = $"0,0,{successor.ID};16,0,{successor.ID};0,16,{successor.ID};16,16,{successor.ID}"
        });
        receiver.DestroyPlacement();
        foreach (var point in new Vector[] { (40, 40), (56, 40), (40, 56), (56, 56) }) Assert.Same(successor, layout.GetMapFrom(point));
        Assert.Same(original, layout.GetMapFrom((72, 40)));
    }
}
