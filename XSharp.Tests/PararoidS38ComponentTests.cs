using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class PararoidS38ComponentTests
{
    [SourceRomFact]
    public void OriginalCenterUploadsMatchCapturedVram()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var tiles = XSharp.Tools.Enemies.X2DynamicSpriteTiles.ForFrame(rom, 0x1F, 0x05A523, 4);
        var pixels = tiles.Skip(72).Take(36).SelectMany(tile => tile).ToArray();
        Assert.Equal("FFA092C98E3AF4BFA0A3D277AF56D39D0C2D68D1A2842210565A38E01ED784F4",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels)));
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the pinned X2 USA ROM.";
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(10)]
    [InlineData(0x84)]
    public void AttachedActionsMatchNativeComponents(byte subtype)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "pararoid-s38-components.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        var chassis = rows.Where(row => row[3] == 20 && row[4] == 2).ToDictionary(row => row[0]);
        PararoidS38ComponentMotion? motion = null;
        int previousPose = 2, previousTick = -1, previousFrame = -1, samples = 0, lifetimes = 0;
        foreach (var row in rows.Where(row => row[3] == (subtype == 0x84 ? 20 : 21) &&
            row[4] == (subtype == 0x84 ? 4 : subtype) && row[5] == 2 && (subtype != 10 || row[6] != 12)))
        {
            var parent = chassis[row[0]];
            int pose = parent[19];
            if (motion == null || row[0] != previousFrame + 1)
            {
                // Destruction removes the old actor. Reassembly allocates a fresh component.
                motion = new(subtype, (FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(row[9])));
                previousPose = 2;
                previousTick = -1;
                lifetimes++;
            }
            // The upper guard uses the previous history entry, the feet and
            // torso follow the chassis directly. The upper guard's pending
            // pose is the substep of its combat state.
            int cursor = ((row[21] - (subtype is 6 or 8 ? 8 : 4)) & 15) / 4;
            if (previousTick != row[1])
                motion.Advance(subtype is 10 or 0x84 ? (parent[8] >> 8, parent[9] >> 8) :
                    (row[22 + cursor * 2], row[23 + cursor * 2]), (byte) pose, pose != previousPose);
            int[] expected = [row[8], row[9], subtype == 0 ? row[7] : row[6], row[14], row[15], row[16] & 127, row[17]];
            int[] actual = [motion.Origin.X.RawValue >> 8, motion.Origin.Y.RawValue >> 8,
                motion.State, motion.Animation.ScriptAddress, motion.Animation.Remaining, motion.Animation.Frame, motion.Animation.Flags];
            Assert.True(expected.SequenceEqual(actual),
                $"Frame {row[0]} subtype {subtype}: expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
            previousPose = pose;
            previousTick = row[1];
            previousFrame = row[0];
            samples++;
        }
        Assert.Equal(subtype switch { 0x84 => 776, 0 or 10 => 608, 6 or 8 => 453, _ => 578 }, samples);
        Assert.Equal(2, lifetimes);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(6, 14, 18, 22, 6)]
    [InlineData(8, 42, 50, -5, 14)]
    public void PararoidLimbsIgnoreWeaponsButDealNativeContactDamage(byte subtype, int width, int height, int x, int y)
    {
        foreach (var type in new[] { typeof(PararoidS38Limb), typeof(PunchProbePlayer) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        var definition = PararoidS38Part.Data;
        var sheet = new MemorySheet();
        EnemyDefinition.AddSequences(sheet, definition);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[definition.Key] = sheets.Count;
        Get<Dictionary<string, int>>("precachedPalettesByName")[definition.Key] = 0;
        sheets.Add(sheet);
        var limb = engine.Entities.Create<PararoidS38Limb>().Target;
        limb.Motion = new(subtype, (100, 100));
        limb.Spawn();
        limb.NotifySpawn();
        limb.PostSpawn();
        limb.Direction = Direction.LEFT;
        Assert.Equal(width, limb.Hitbox.Width.Floor());
        Assert.Equal(height, limb.Hitbox.Height.Floor());
        Assert.Equal(new Vector(100 + x, 100 + y), limb.Hitbox.Center);
        limb.Direction = Direction.RIGHT;
        Assert.Equal(new Vector(100 - x, 100 + y), limb.Hitbox.Center);
        var player = engine.Entities.Create<PunchProbePlayer>().Target;
        player.Alive = true;
        player.Health = 32;
        player.Hurt(limb, 20);
        Assert.Equal(255, limb.Health.Floor());
        Assert.True(limb.IgnoreShots);
        var touch = typeof(Enemy).GetMethod("OnTouching", BindingFlags.Instance | BindingFlags.NonPublic)!;
        touch.Invoke(limb, new object[] { player });
        Assert.Equal(2, player.LastDamage);
        Assert.Equal(30, player.Health.Floor());
        player.Invincible = false;
        limb.SetContactEnabled(false);
        touch.Invoke(limb, new object[] { player });
        Assert.Equal(30, player.Health.Floor());
        Assert.Equal(0, limb.Hitbox.Width.Floor());
    }
}
