using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GravityWellAirCastCanBeInterruptedAndOtherwiseLiftsReceivers(bool interrupt)
    {
        var player = PrepareFrostShield();
        player.Fall();
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 31; i++) sequence.AddFrame(new Box(0, 0, 64, 64), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.GravityWellSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(X3GravityWellWeapon), typeof(GravityTargetProbe) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        const string id = BaseEngine.GravityWellWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Gravity Well", 7168, 256)
            { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 256,
              EnergyUnitsPerPoint = 256, NativeEnergyCosts = true },
            new(p => engine.FireGravityWell(p, false)) { ChargedFire = p => engine.FireGravityWell(p, true) });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(engine.Entities.OfType<X3GravityWellWeapon>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void Tick()
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        for (int i = 0; i < 24; i++) Tick();
        Assert.False(shot.Visible);
        Assert.True(shot.HoldsFiringPose(player));
        if (interrupt)
        {
            player.NoClip = true;
            Tick();
            Tick();
            Assert.True(shot.MarkedToRemove);
            return;
        }
        Tick();
        Assert.True(shot.Visible);
        Assert.Equal(player.Origin.Y.Floor() - 36, shot.Origin.Y.Floor());
        for (int i = 0; i < 60 && !shot.FieldActive; i++) Tick();
        Assert.True(shot.FieldActive);
        var target = engine.Entities.Create<GravityTargetProbe>().Target;
        target.Prepare();
        for (int i = 0; i < 32; i++)
        {
            Tick();
            target.PreThink();
            target.DoFrame();
            target.PostThink();
        }
        Assert.Equal(0, target.Updates);
        Assert.Equal(new Vector(0, -0.25), target.Velocity);
        Assert.Equal(268, shot.Timer);
    }
}
