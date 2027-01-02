using System.Buffers.Binary;
using System.Globalization;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.IO;
using XSharp.Gameplay.X2;
using Xunit;
using Presentation = XSharp.Tests.X2AirborneSearchTests.Presentation;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static T X2SmallImage<T>(ushort address) where T : NativeWallSlideDust, new()
    {
        var sprite = new T();
        sprite.AssignSlot(new(address, 0, 0));
        return sprite;
    }

    internal static void CheckX2EffectOrder(IReadOnlyList<Sprite> submitted)
    {
        // The engine paints each layer back to front. Exercise both a fresh
        // allocation and reuse of earlier slots while the others are alive.
        foreach (var order in new[] { submitted, submitted.Reverse().ToArray() })
        {
            var layer = new List<Sprite>();
            foreach (var sprite in order)
            {
                int index = sprite.GetSpawnPriority(layer);
                layer.Insert(index >= 0 ? index : layer.Count, sprite);
            }
            Assert.Equal(submitted.Reverse(), layer);
        }
    }

    [Fact]
    public void X2EffectSubmissionSeparatesTheDashQueuesAndReusesReleasedSlots()
    {
        var player = PrepareX2ChargeParticle();
        var particle = new ChargingEffect { Charger = player };
        particle.BindX2Particle(new(0x0B48, 0, 0));
        var first = X2SmallImage<NativeDashDust>(0x1838);
        var spark = X2SmallImage<NativeDashSpark>(0x1858);
        var second = X2SmallImage<NativeDashDust>(0x1878);
        var kick = X2SmallImage<NativeWallKickDust>(0x1818);
        var impact = X2SmallImage<NativeImpactSpark>(0x1898);

        // $00:D42A at the three consecutive changes in the native lists.
        CheckX2EffectOrder([first, particle]);
        CheckX2EffectOrder([first, particle, spark]);
        CheckX2EffectOrder([first, second, particle, spark]);
        CheckX2EffectOrder([impact, first, second, particle, kick, spark]);
        // $10/$0D sets +$12 to 2. A lower-address wall cloud still
        // loses an overlap with the dash smoke in list 0.
        var wall = X2SmallImage<NativeWallSlideDust>(0x1838);
        Assert.Equal((byte)2, wall.ReleasedQueue);
        CheckX2EffectOrder([second, kick, wall, spark]);
        Assert.Null(new NativeWallSlideDust().ReleasedQueue);
        Assert.Null(new NativeDashDust().ReleasedQueue);
        Assert.Null(new NativeDashSpark().ReleasedQueue);
        Assert.Null(new ChargingEffect().ReleasedQueue);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void X2EffectSubmissionOrdersTheStrikeChainHookAgainstSmokeAndSpark(bool charged, bool bounded)
    {
        var player = PrepareX2WeaponSlots(bounded, BaseEngine.StrikeChainWeaponId);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var hook = Assert.Single(engine.Entities.OfType<X2StrikeChainWeapon>());
        if (!bounded)
        {
            Assert.Null(hook.ReleasedQueue);
            return;
        }

        var smoke = X2SmallImage<NativeDashDust>(0x1838);
        var spark = X2SmallImage<NativeDashSpark>(0x1858);
        CheckX2EffectOrder(charged ? [smoke, hook, spark, player] : [hook, smoke, spark, player]);
        if (!charged)
        {
            var shield = new DiskBoyShield();
            shield.Initialize(engine.Entities.Create<DiskBoyControl>().Target, new(0x0D58, 0, 0));
            hook.NotifySpawn();
            hook.PostSpawn();
            // $CEBA and $CF00 both submit on launch. Only $CF00 remains
            // after that, behind the shield but still ahead of small smoke.
            CheckX2EffectOrder([hook, shield, smoke]);
            AdvanceSpecialSlot(hook);
            CheckX2EffectOrder([shield, hook, smoke]);
        }
    }

    private sealed class EffectCaptureAttribute : FactAttribute
    {
        public EffectCaptureAttribute(string variable)
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable)))
                Skip = $"Set {variable} to the paired display capture.";
        }
    }

    [EffectCapture("XSHARP_TEST_X2_NEONS_VIDEO")]
    public void X2EffectSubmissionDuringNeons() => CheckX2EffectCalls(Presentation.Neons, 960, 887);

    [EffectCapture("XSHARP_TEST_X2_BURNER_VIDEO")]
    public void X2EffectSubmissionDuringBurner() => CheckX2EffectCalls(Presentation.Burner, 668, 599);

    [EffectCapture("XSHARP_TEST_X2_SLOPE_VIDEO")]
    public void X2EffectSubmissionDuringSlopeJumps() => CheckX2EffectCalls(Presentation.Slope, 677, 615);

    private void CheckX2EffectCalls(Presentation.Reference reference, int expectedCalls, int expectedPairs)
    {
        var player = PrepareX2ChargeParticle();
        string root = Environment.GetEnvironmentVariable(reference.DirectoryVariable)!;
        foreach (string mode in new[] { "normal", "paused-a" })
        {
            string directory = Path.Combine(root, mode);
            byte[] memory = File.ReadAllBytes(Path.Combine(directory, "low.bin"));
            Assert.Equal(reference.Displays * 8192, memory.Length);
            int calls = 0, pairs = 0;
            var visits = File.ReadLines(Path.Combine(directory, "calls.csv"))
                .Select(line => line.Split(','))
                .Where(row => int.Parse(row[1], CultureInfo.InvariantCulture) == 0xD42A)
                .GroupBy(row => int.Parse(row[0], CultureInfo.InvariantCulture),
                    row => ushort.Parse(row[3], CultureInfo.InvariantCulture));

            foreach (var visit in visits)
            {
                var submitted = new List<Sprite>();
                foreach (ushort address in visit)
                {
                    var slot = memory.AsSpan(8192 * visit.Key + address, 32);
                    Sprite? sprite;
                    if (address is >= 0x0B48 and < 0x0CC8 && slot[10] == 1 && slot[22] is >= 0x6F and <= 0x71)
                    {
                        var particle = new ChargingEffect { Charger = player };
                        particle.BindX2Particle(new(address, slot[4], slot[7]));
                        sprite = particle;
                    }
                    else if (address is >= 0x1818 and < 0x1D18)
                    {
                        sprite = slot[10] switch
                        {
                            0x31 => X2SmallImage<NativeDashDust>(address),
                            0x0B => X2SmallImage<NativeDashSpark>(address),
                            0x10 when slot[22] == 0x17 && BinaryPrimitives.ReadUInt16LittleEndian(slot[20..]) is 0xC728 or 0xC72B
                                => X2SmallImage<NativeWallKickDust>(address),
                            0x09 when slot[11] == 1 => X2SmallImage<NativeImpactSpark>(address),
                            _ => null
                        };
                    }
                    else continue;
                    if (sprite == null) continue;
                    Assert.Equal(slot[18], sprite.ReleasedQueue);
                    submitted.Add(sprite);
                }
                if (submitted.Count > 1)
                    CheckX2EffectOrder(submitted);
                calls += submitted.Count;
                pairs += submitted.Count * (submitted.Count - 1) / 2;
            }
            Assert.Equal((expectedCalls, expectedPairs), (calls, pairs));
        }
    }
}
