using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3IntroShotTests
{
    // CGRAM rows 9, 13, 14 and 15 during the opening flight on BSNES.
    [Theory]
    [InlineData("FlightX", "6173D5014B07BA08102D6B5A77DEEBB18A6939EC002E38F6336F1C03A2E82D15")]
    [InlineData("FlightTrail", "C74A31B8197155D75FBC15E855DDC2A7A78FEB03A873D085FDE504C3A82C97CE")]
    [InlineData("FlightZero", "E143EA5CDED333194DF5D7C20E5C55AAC18ED19CBC3888F106DAE2711D34682C")]
    [InlineData("FlightSaber", "671499E065773BEF97CC677A8CFF6D6974CFEC78B8A0C6CD66B00FC61B26647D")]
    public void TheOpeningUsesTheDisplayedSpriteColors(string name, string row)
    {
        using var bank = typeof(X3IntroScene).Assembly.GetManifestResourceStream($"Objects/X3/{name}.bin");
        Assert.NotNull(bank);
        Span<byte> colors = stackalloc byte[32];
        bank.ReadExactly(colors);
        Assert.Equal(row, Convert.ToHexString(SHA256.HashData(colors)));
    }

    [Fact]
    public void TheSaberClaimsTheCarrierBeforeTheConcurrentPelletIsTested()
    {
        var scene = new X3IntroControl((256, 256), (2560, 1024), 384);
        for (int i = 0; i < 164; i++) scene.AdvanceReady();
        var random = new RNG(0x43B7);
        Vector x = (scene.SpawnX, 256);
        var weapons = new X3IntroShotControl?[2];
        var hitVisits = new List<int>();
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        for (int tick = 0; tick < 1016; tick++)
        {
            x += scene.Advance(x, false, false, random, (_, y) => y >= 1216 ? 1216 : null).Motion;
            if (tick < 878) continue;
            int newIndex = -1;
            if (scene.LaunchShot || scene.Partner.Slash)
            {
                newIndex = Array.FindIndex(weapons, w => w is not { Alive: true });
                Assert.True(newIndex >= 0);
                bool saber = scene.Partner.Slash;
                weapons[newIndex] = new(saber ? scene.Partner.Origin : scene.ShotOrigin, saber,
                    new((ushort)(0x10D8 + 64 * newIndex), 0, 0), weapons[newIndex]?.Speed ?? default);
            }
            for (int i = 0; i < weapons.Length; i++)
                if (i != newIndex) weapons[i]?.Advance(scene.Partner, scene.CameraX, scene.CameraY);
            bool hit = scene.CarrierReceiving && weapons.Any(w => w?.TryHit(scene.Carrier) == true);
            writer.Write(hit ? 0 : 4);
            if (hit) hitVisits.Add(tick);
            foreach (var item in weapons)
            {
                if (item is not { Alive: true })
                {
                    writer.Write(new byte[40]);
                    continue;
                }
                writer.Write(1);
                writer.Write(item.Routine);
                writer.Write(item.Origin.X.RawValue >> 8);
                writer.Write(item.Origin.Y.RawValue >> 8);
                writer.Write(item.Speed.X.RawValue >> 8);
                writer.Write(-item.Speed.Y.RawValue >> 8);
                writer.Write(item.Saber ? 0x50 : 8);
                writer.Write(item.Pose);
                writer.Write(item.Palette);
                writer.Write(item.Visible ? 0x81 : 1);
            }
        }
        Assert.Equal(Enumerable.Range(0, 13).Select(i => 879 + 8 * i).Concat(Enumerable.Range(983, 8)), hitVisits);
        Assert.Equal("6005756ec0194e6bb31ad2a4d1f1dc567ecf5cfddc247c23d366ebdd7fca8cc1",
            Convert.ToHexStringLower(SHA256.HashData(bytes.ToArray())));
    }

    [Theory]
    [InlineData(20, true)]
    [InlineData(21, false)]
    [InlineData(-20, true)]
    [InlineData(-21, false)]
    public void PelletsUseInclusiveSidesAndRetireAfterTheReceivingVisit(int dx, bool overlaps)
    {
        var shot = new X3IntroShotControl((200 + dx, 96), false, new SnesObjectSlot(0x10D8, 0x90, 0x30), default);
        Assert.Equal(overlaps, shot.TryHit((200, 96)));
        Assert.False(shot.TryHit((200, 96)));
        Assert.True(shot.Alive);
        Assert.Equal(overlaps ? 8 : 2, shot.Routine);
        shot.Advance(new X3IntroPartner(), 80, 0);
        Assert.NotEqual(overlaps, shot.Alive);
    }
}
