using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class CutterTarget : Enemy
    {
        protected override void OnCreate() { }
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    private X1BoomerangCutterWeapon PrepareCutter(bool charged)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var player = CapturePlayer();
        player.Origin = (128, 112);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("cutter", new("test", () => Stream.Null)));
        const string id = BaseEngine.BoomerangCutterWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Boomerang Cutter", 7168, 256), _ => true);
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySetWeaponEnergy(id, 6912));
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 25; i++) sequence.AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.BoomerangCutterSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(X1BoomerangCutterWeapon), typeof(X1BoomerangCutterTrail), typeof(CutterTarget) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var blade = engine.Entities.Create<X1BoomerangCutterWeapon>(new
        {
            PlayerOwner = player, Origin = player.Origin, InitialDirection = Direction.RIGHT, Charged = charged
        }).Target;
        blade.Spawn();
        blade.NotifySpawn();
        blade.PostSpawn();
        for (int i = 0; i < 8; i++) AdvanceSpecialSlot(blade);
        return blade;
    }

    [Theory]
    [InlineData(false, 6, 5, false, true)]
    [InlineData(false, 6, 6, false, true)]
    [InlineData(false, 6, 7, false, false)]
    [InlineData(false, 6, 6, true, false)]
    [InlineData(false, 0, 1, false, false)]
    [InlineData(true, 10, 9, false, true)]
    [InlineData(true, 10, 10, false, true)]
    [InlineData(true, 10, 11, false, false)]
    [InlineData(true, 10, 1, true, false)]
    public void CutterImpactKeepsMovingOnlyAfterALethalHit(bool charged, int damage, int hp,
        bool invincible, bool continues)
    {
        var blade = PrepareCutter(charged);
        var target = engine.Entities.Create<CutterTarget>().Target;
        target.Alive = true;
        target.Health = hp;
        target.Invincible = invincible;
        var start = blade.Origin;
        var velocity = blade.Velocity;
        // Enemy notifies before committing the HP subtraction.
        blade.NotifyHit(target, damage);
        Assert.Equal(continues, blade.Damage > 0);
        Assert.False(blade.MarkedToRemove);
        AdvanceSpecialSlot(blade);
        Assert.Equal(!continues, blade.MarkedToRemove);
        Assert.Equal(continues ? start + velocity : start, blade.Origin);
        Assert.Equal(6912, engine.GetWeaponEnergy(BaseEngine.BoomerangCutterWeaponId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CutterImpactReflectionCannotPierceOrRefund(bool charged)
    {
        var blade = PrepareCutter(charged);
        var channel = new Mock<SoundChannel>(new object[] { 0f });
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Enemy Helmet Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Helmet Hit"] = 0 });
        var origin = blade.Origin;
        blade.Reflect();
        Assert.True(blade.Damage == 0);
        AdvanceSpecialSlot(blade);
        Assert.True(blade.MarkedToRemove);
        Assert.Equal(origin, blade.Origin);
        Assert.Equal(6912, engine.GetWeaponEnergy(BaseEngine.BoomerangCutterWeaponId));
    }

    [Theory]
    [InlineData(true, 6912)]
    [InlineData(false, 7168)]
    public void CutterImpactSuppressesRefundAfterPiercingButDoesNotAdvanceTheTurn(bool lethal, int energy)
    {
        var blade = PrepareCutter(false);
        if (lethal)
        {
            var target = engine.Entities.Create<CutterTarget>().Target;
            target.Health = 6;
            blade.NotifyHit(target, 6);
        }
        for (int i = 0; i < 9; i++) AdvanceSpecialSlot(blade);
        Assert.False(blade.MarkedToRemove);
        Assert.Equal(204, blade.Origin.X.Floor());
        blade.PlayerOwner.Origin = blade.Origin + (4, 0);
        AdvanceSpecialSlot(blade);
        Assert.True(blade.MarkedToRemove);
        Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.BoomerangCutterWeaponId));
    }
}
