using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareGravityHost()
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
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X3/GravityWellPlatform.bin");
        Assert.NotNull(stream);
        var (deck, script) = BaseEngine.ReadGravityPlatform(stream);
        Set("gravityPlatformScript", script);
        var platform = new Sheet();
        var poses = platform.AddFrameSquence(deck.Name);
        foreach (var f in deck.Frames)
            poses.AddFrame(f.X, f.Y, 0, 0, f.Width, f.Height);
        names[nameof(X3GravityWellPlatform)] = sheets.Count;
        sheets.Add(platform);
        foreach (var type in new[] { typeof(X3GravityWellPlatform), typeof(X3GravityWellWeapon), typeof(GravityTargetProbe), typeof(X3GravityParticle), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
        return player;
    }

    [Theory]
    [InlineData(0, 0x100, 8)]
    [InlineData(1, 0x200, 7)]
    [InlineData(0, 0x300, 6)]
    [InlineData(1, 0x400, 5)]
    public void GravityWellParticleUsesTwoDrawsAndChecksRetirementBeforeMoving(int half, int seed, int selector)
    {
        PrepareGravityHost();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var memory = new byte[8192];
        const int last = 0x1818 + 39 * 32;
        for (int i = 0x1818; i < last; i += 32) memory[i] = 1;
        memory[last + 4] = 128;
        memory[last + 7] = 64;
        pool.ImportInitialState(memory);
        engine.RNG.UpdateSeed((ushort)seed);
        var expected = new RNG((ushort)seed);
        expected.NextValue();
        int dx = expected.NextValue() & 127;
        engine.EmitGravityParticle(half, 0);
        engine.EmitGravityParticle(half ^ 1, 0);
        Assert.Equal(expected.Value, engine.RNG.Value);
        var particle = Assert.Single(engine.Entities.OfType<X3GravityParticle>());
        particle.CreateResources();
        particle.NotifySpawn();
        particle.PostSpawn();
        Assert.Equal(last, particle.NativeSlot.Address);
        Assert.Equal(selector, particle.Selector);
        Assert.False(particle.Visible);
        double x = half * 128 + dx + 0.5;
        Assert.Equal(new Vector(x, 224.25), particle.Origin);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int i = 1; i <= 20; i++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            particle.PreThink();
            particle.DoFrame();
            particle.PostThink();
            if (i == 20) break;
            Assert.False(particle.MarkedToRemove);
            Assert.Equal(new Vector(x, 224.25 - 16 * i), particle.Origin);
            Assert.Equal(new Vector(0, -16), particle.Velocity);
            Assert.Equal(i <= 16, particle.Visible);
            Assert.Equal(selector == 8 ? 28 + (i / 2) % 3 : selector + 20, particle.CurrentAnimation.CurrentFrame);
        }
        Assert.True(particle.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GravityWellAirCastCanBeInterruptedAndOtherwiseLiftsReceivers(bool interrupt)
    {
        var player = PrepareGravityHost();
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
