using System.Security.Cryptography;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FlamePillarReviewTests
{
    [X1RomFact]
    public void ReturnIntegratorAndWholePixelResetMatchReviewedSource()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        string Digest(int address, int length) => Convert.ToHexString(SHA256.HashData(
            rom.AsSpan(((address >> 16) & 127) * 0x8000 + (address & 0x7FFF), length)));
        Assert.Equal("E6858B13A7D4C5B5FA10FB4CC82DD4B240A9D76A2C3A7FC7B5DEDC69645A0146", Digest(0x82825D, 32));
        Assert.Equal("F9249DA502C6E440B841871B27D4D4ED3F26CF928CA2B4AA157F5B7A5A777FB5", Digest(0x87BECE, 37));
    }

    [Fact]
    public void ReturnKeepsTheSubpixelAndStoredSpeedUntilTheNextEmergence()
    {
        var control = new FlamePillarControl();
        control.Initialize((100, 933), 126);
        FlamePillarStep Tick() => control.Step(_ => 0);

        for (int i = 0; i < 48 + 64 + 64; i++)
            Tick();
        Assert.Equal(FlamePillarPhase.Returning, control.Phase);
        Assert.Equal((FixedSingle) 1059.5, control.Origin.Y);
        var reset = Tick();
        Assert.True(reset.AdvanceAnimation);
        Assert.False(reset.ResetAnimation);
        Assert.Equal(FlamePillarPhase.Waiting, control.Phase);
        Assert.Equal((FixedSingle) 1059.5, control.Origin.Y);
        Assert.Equal(-0x200, control.UpwardSpeed);
        Assert.Equal(90, control.Wait);

        for (int i = 0; i < 89; i++)
        {
            Assert.Equal(default(FlamePillarStep), Tick());
            Assert.Equal((FixedSingle) 1059.5, control.Origin.Y);
            Assert.Equal(-0x200, control.UpwardSpeed);
        }
        var cue = Tick();
        Assert.True(cue.ResetAnimation);
        Assert.False(cue.AdvanceAnimation);
        Assert.Equal((byte) 0x3F, cue.SoundCommand);
        Assert.Equal(0x100, control.UpwardSpeed);
        Assert.Equal((FixedSingle) 1059.5, control.Origin.Y);

        Tick();
        Assert.Equal((FixedSingle) 1058, control.Origin.Y);
        Assert.Equal(0x180, control.UpwardSpeed);
        for (int i = 1; i < 64; i++)
            Tick();
        Assert.Equal((FixedSingle) 932, control.Origin.Y);
        Assert.Equal(FlamePillarPhase.Rising, control.Phase);
        Assert.Equal(0x200, control.UpwardSpeed);
        Tick();
        Assert.Equal((FixedSingle) 930, control.Origin.Y);
        Assert.Equal(FlamePillarPhase.Returning, control.Phase);
        Assert.Equal(-0x200, control.UpwardSpeed);

        for (int i = 0; i < 64; i++)
            Tick();
        Assert.Equal((FixedSingle) 1058, control.Origin.Y);
        Assert.Equal(FlamePillarPhase.Returning, control.Phase);
        Tick();
        Assert.Equal((FixedSingle) 1059, control.Origin.Y);
        Assert.Equal(FlamePillarPhase.Waiting, control.Phase);
        Assert.Equal(90, control.Wait);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void FlamePillarRetainsReturnVelocityWithoutMovingDuringTheRepeatWait()
    {
        Prepare(typeof(XSharp.Enemies.X1.FlamePillar));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        var actor = Spawn(typeof(XSharp.Enemies.X1.FlamePillar));
        void Tick()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }

        for (int i = 0; i < 48 + 64 + 65; i++)
            Tick();
        Assert.Equal((FixedSingle) 226.5, actor.Origin.Y);
        Assert.Equal(new Vector(0, 2), actor.Velocity);
        Tick();
        Assert.Equal((FixedSingle) 226.5, actor.Origin.Y);
        Assert.Equal(new Vector(0, 2), actor.Velocity);
    }
}
