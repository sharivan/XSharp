using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareCurrentImport(bool bounded)
    {
        PrepareTerrainGroup(bounded, 0);
        PrepareFacingSprite<CurrentParticle>("Current spray", "Original", 6);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CurrentParticles).AssemblyQualifiedName!] =
            new(typeof(CurrentParticles)) { Called = true };
        CurrentParticles emitter = engine.Entities.Create<CurrentParticles>();
        emitter.Spawn();
        FinishSpawn(emitter);
    }

    private static void WriteCurrentRecord(byte[] ram, int index, int moves)
    {
        var row = ram.AsSpan(0x1818 + index * 32, 32);
        row[0] = 1;
        row[2] = 8;
        row[3] = (byte)(255 - System.Math.Max(0, moves));
        row[4] = 192;
        row[5] = 160;
        row[7] = 32;
        row[8] = 140;
        row[10] = 0x10;
        row[17] = 0x30;
        BinaryPrimitives.WriteInt16LittleEndian(row[26..], -128);
        if (moves < 0) row[11] = 0x10;
        else
        {
            row[1] = 1;
            row[14] = (byte)(moves > 0 ? 0x81 : 0);
            int pose = moves < 20 ? moves / 5 : 4 + moves / 5 % 4;
            BinaryPrimitives.WriteUInt16LittleEndian(row[20..], (ushort)(0xAB50 + 3 * pose));
            row[22] = 0x1A;
        }
    }

    [Fact]
    public void X3MovieCurrentRepeatingImportReplacesSprayWithoutEvictingOtherOwners()
    {
        PrepareCurrentImport(true);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(pool.TryAllocate(999, out _));
        var ram = new byte[8192];
        WriteCurrentRecord(ram, 0, 19);
        WriteCurrentRecord(ram, 1, 39);
        ram[0x1818 + 14] = 0;
        for (int i = 0; i < 2; i++)
        {
            engine.RestoreX3SmallEffects(ram);
            var particles = engine.Entities.OfType<CurrentParticle>().OrderBy(p => p.FrameCounter).ToArray();
            Assert.Equal(2, particles.Length);
            Assert.False(particles[0].Visible);
            Assert.Equal(0x1858, particles[0].CameraEventSlotAddress);
            Assert.Equal(0x1838, particles[1].CameraEventSlotAddress);
        }
        engine.RestoreX3SmallEffects(new byte[8192]);
        Assert.Empty(engine.Entities.OfType<CurrentParticle>());
        Assert.False(pool.IsVacant(0));
        Assert.True(pool.IsVacant(1));
        Assert.True(pool.IsVacant(2));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3MovieCurrentRestoresDispatchBoundariesAndFractionalMotion(bool bounded)
    {
        PrepareCurrentImport(bounded);
        var ram = new byte[8192];
        int[] moves = [-1, 0, 4, 5, 19, 20, 39, 40, 254, 255];
        int[] poses = [0, 0, 10, 11, 11, 7, 8, 7, 9, 8];
        for (int i = 0; i < moves.Length; i++) WriteCurrentRecord(ram, i, moves[i]);
        WriteCurrentRecord(ram, 10, 10);
        ram[0x1818 + 10 * 32 + 22] = 0x11;
        WriteCurrentRecord(ram, 11, -1);
        ram[0x1818 + 11 * 32 + 11] = 0x0F;
        engine.RNG.UpdateSeed(0x1234);
        engine.RestoreX3SmallEffects(ram);
        Assert.Equal(0x1234, engine.RNG.Value);
        var particles = engine.Entities.OfType<CurrentParticle>().OrderBy(p => p.FrameCounter).ToArray();
        Assert.Equal(moves.Length, particles.Length);
        Vector origin = (FixedSingle.FromSubpixels(41152), FixedSingle.FromSubpixels(35872));
        for (int i = 0; i < moves.Length; i++)
        {
            var p = particles[i];
            Assert.Equal(moves[i] + 1, (int)p.FrameCounter);
            Assert.Equal(origin, p.Origin);
            Assert.Equal(new Vector(-FixedSingle.HALF, 0), p.Velocity);
            Assert.Equal(moves[i] > 0, p.Visible);
            if (p.Visible) Assert.Equal(poses[i] - 7, p.CurrentAnimation.CurrentFrame);
            p.PreThink();
            p.DoFrame();
            Assert.Equal(moves[i] == 255, p.MarkedToRemove);
            Assert.Equal(moves[i] is -1 or 255 ? origin : origin - new Vector(FixedSingle.HALF, 0), p.Origin);
            if (p.MarkedToRemove) FinishRemoval(p);
        }
        if (!bounded) Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
        else
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            Assert.False(pool.IsVacant(0));
            Assert.True(pool.IsVacant(9));
            Assert.True(pool.IsVacant(10));
        }
    }
}
