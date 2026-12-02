using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class BallDeVouxSourceTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned local X1 source.";
        }
    }
    [SourceRomFact]
    public void ControlTablesAndEveryRetainedAnimationByteMatchThePinnedRom()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/ball-de-voux-source.json")));
        Assert.Equal(source.RootElement.GetProperty("romSha1").GetString(), rom.Sha1);
        foreach (var span in source.RootElement.GetProperty("spans").EnumerateArray())
        {
            byte[] bytes = rom.Read(Convert.ToInt32(span.GetProperty("address").GetString(), 16), span.GetProperty("length").GetInt32());
            Assert.Equal(span.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)));
        }
        foreach (var s in BallDeVoux.Data.Art.OriginalAnimation.Segments)
            Assert.Equal(rom.Read(s.Address, s.Bytes.Length), s.Bytes);
        Assert.Equal(new byte[] { 0xA9, 0x1C, 0 }, rom.Read(0x82D29F, 3));
        Assert.True(BallDeVoux.Data.HasNativeAnimation);
        Assert.False(new BallDeVoux().UsesGenericController);
    }
    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(0, 1, 2)]
    [InlineData(0, 2, 4)]
    [InlineData(0, 3, 4)]
    [InlineData(128, 0, 2)]
    [InlineData(128, 1, 4)]
    [InlineData(128, 2, 6)]
    [InlineData(128, 3, 5)]
    public void NativeWeaponDamageSelectsTheRowOfTheCurrentBodyForm(byte subtype, byte index, int expected)
    {
        var body = new BallDeVoux();
        typeof(BallDeVoux).GetProperty("Motion", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(body, new BallDeVouxMotion((100, 100), subtype, 200));
        var damage = (FixedSingle) typeof(BallDeVoux).GetMethod("GetWeaponDamage", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(body, new object[] { new NativeAttack(index), (FixedSingle) 99 })!;
        Assert.Equal(expected, damage.Floor());
    }
    private sealed class NativeAttack(byte weaponColumn) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1; public byte NativeWeaponIndex => weaponColumn;
    }
}
