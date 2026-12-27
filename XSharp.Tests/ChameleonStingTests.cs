using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ChameleonStingTests
{
    [Theory]
    [InlineData(0x0000, 0x0000, true)]
    [InlineData(0x0000, 0x1228, true)]
    [InlineData(0x1268, 0x1228, false)]
    [InlineData(0x1268, 0x12A8, true)]
    public void AReusedLowerRaySlotWaitsForTheNextWeaponPass(int parent, int slot, bool samePass)
    {
        var shot = new X1ChameleonStingWeapon { ParentSlotAddress = (ushort)parent, NativeSlot = new((ushort)slot, 0, 0) };
        Assert.Equal(samePass, shot.InitializeInCurrentUpdate);
    }

    // $8D:8645 images 0..12. Each image begins with the OBJ count, followed
    // by crop, X, Y, size, horizontal and vertical flip in submission order.
    [Theory]
    [InlineData(false, "24EA4EF1A9833C89FE184217EFF1DD148E7C51DC3781C005DABB8075985163EC")]
    [InlineData(true, "8C11811CC4B8FD287738499C547F49B46A349EB280515523348AB8A85D9E5883")]
    public void AllThirteenImagesMatchOriginalObjectPlacementAndPriority(bool right, string expected)
    {
        int[] counts = [3, 3, 5, 6, 4, 4, 4, 7, 10, 4, 2, 2, 2];
        var bytes = new List<byte>();
        for (int image = 0; image < counts.Length; image++)
        {
            var parts = X1ChameleonStingPresentation.Frame(image, right);
            Assert.Equal(counts[image], parts.Length);
            bytes.Add((byte)parts.Length);
            foreach (var p in parts)
            {
                bytes.Add((byte)p.Crop);
                bytes.Add(unchecked((byte)p.X));
                bytes.Add(unchecked((byte)p.Y));
                bytes.Add((byte)p.Size);
                bytes.Add(Convert.ToByte(p.Mirror));
                bytes.Add(Convert.ToByte(p.Flip));
            }
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, -1)]
    public void SpreadMirrorsTheOffsetsAndOnlyTheHorizontalVelocity(bool right, int sign)
    {
        Vector[] offsets = [new(40 * sign, -1), new(34 * sign, -15), new(34 * sign, 12)];
        for (int i = 0; i < 3; i++)
        {
            var ray = new X1ChameleonStingControl();
            ray.Begin(false, i + 1);
            Assert.Equal(offsets[i], X1ChameleonStingControl.Offset(i + 1, right));
            Assert.Equal(new Vector(6 * sign, i == 0 ? 0 : i == 1 ? -3 : 3),
                X1ChameleonStingControl.Travel(i + 1, right));
            Assert.False(ray.CanHit);
            Assert.False(ray.DrawRequested);
            Assert.Equal(10 + i, ray.Image);
            Assert.False(ray.Step());
            Assert.True(ray.CanHit);
            Assert.True(ray.DrawRequested);
            Assert.Equal(10 + i, ray.Image);
        }
    }

    [Fact]
    public void EmitterStopsDamageBeforeSpawningItsRaysOnce()
    {
        var emitter = new X1ChameleonStingControl();
        emitter.Begin(false, 0);
        Assert.False(emitter.CanHit);
        Assert.False(emitter.DrawRequested);
        int[] images = [0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 5, 5, 7, 7, 8, 8, 9, 9, 9];
        for (int tick = 1; tick <= 22; tick++)
        {
            Assert.Equal(tick == 20, emitter.Step());
            Assert.Equal(images[tick - 1], emitter.Image);
            Assert.Equal(tick < 16, emitter.CanHit);
            Assert.True(emitter.DrawRequested);
            Assert.Equal(tick == 22, emitter.Finished);
        }
        Assert.False(emitter.Step());
        Assert.False(emitter.DrawRequested);
    }

    [Fact]
    public void CloakCyclesColorsAndChangesBlinkCadenceAtBothThresholds()
    {
        var cloak = new X1ChameleonStingControl();
        cloak.Begin(true, 0);
        int[] hidden = [0, 0, 0];
        for (int i = 0; i < 480; i++)
        {
            Assert.False(cloak.Finished);
            Assert.False(cloak.CanHit);
            Assert.False(cloak.DrawRequested);
            Assert.Equal(480 - i, cloak.Remaining);
            Assert.Equal(i < 6 ? -1 : i / 6 % 8, cloak.Palette);
            Assert.Equal(i < 120 ? i % 3 == 2 : i < 360 ? i % 2 == 1 : i % 5 == 4, cloak.Hidden);
            if (cloak.Hidden) hidden[i < 120 ? 0 : i < 360 ? 1 : 2]++;
            Assert.False(cloak.Step());
        }
        Assert.True(cloak.Finished);
        Assert.Equal(0, cloak.Palette);
        Assert.False(cloak.Hidden);
        Assert.Equal(new[] { 40, 120, 24 }, hidden);
    }
}
