using Moq;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ArmorCapsuleOverlayTests
{
    private static readonly ArmorParts[] Parts = [ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs];
    public static IEnumerable<object[]> Cases => from part in Parts
                                                 from enhanced in new[] { false, true }
                                                 from outbound in new[] { false, true }
                                                 select new object[] { part, enhanced, outbound };

    [Theory, MemberData(nameof(Cases))]
    public void SourceTimelinesPreserveEveryImageDurationRewardAndRemovalBoundary(ArmorParts part, bool enhanced, bool outbound)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x3-capsule-overlay-source.json")));
        int partIndex = Array.IndexOf(Parts, part);
        var sheet = receipt.RootElement.GetProperty("sheets")[partIndex];
        var entries = sheet.GetProperty("animations")[outbound ? 1 : 0].GetProperty("entries").EnumerateArray().ToArray();
        var control = new X3ArmorCapsuleOverlayControl(part, enhanced, outbound);
        Assert.Equal(sheet.GetProperty("sheet").GetByte(), control.AnimationSheet);
        Assert.Equal(sheet.GetProperty("sheet").GetByte(), control.SpriteAssembly);
        Assert.Equal(30, sheet.GetProperty("frames").GetArrayLength());
        Assert.All(entries, entry => Assert.InRange(entry.GetProperty("image").GetInt32(),
            0, sheet.GetProperty("frames").GetArrayLength() - 1));
        Assert.Equal(sheet.GetProperty("graphics").GetProperty("request").GetInt32(), control.GraphicsRequest);
        Assert.Equal((0x60 + partIndex) * 2, control.GraphicsRequest);
        int start = outbound ? 2 : 7, entryIndex = 0, age = 0;
        var rewards = new List<int>();
        var sounds = new List<int>();
        var terminal = new List<int>();
        for (int tick = 1; tick <= (outbound ? 15 : 75); tick++)
        {
            var step = control.Advance();
            Assert.Equal(!outbound && tick == 1, step.RequestGraphics);
            Assert.Equal(tick == start - 1, step.InitializePresentation);
            if (step.SoundCommand != null)
            {
                Assert.Equal((byte) 0x2B, step.SoundCommand);
                sounds.Add(tick);
            }
            if (tick < start)
            {
                Assert.False(step.Draw);
                Assert.False(step.RequestReward);
                continue;
            }
            if (tick == (outbound ? 15 : 75))
            {
                Assert.True(step.Remove);
                Assert.False(step.Draw);
                Assert.Equal((ushort) 0xA0, step.PaletteResource);
                Assert.False(control.Active);
                continue;
            }
            // Oracle uses the extracted receipt, not the generated runtime array.
            while (age >= entries[entryIndex].GetProperty("duration").GetInt32())
            {
                age -= entries[entryIndex].GetProperty("duration").GetInt32();
                entryIndex++;
            }
            var entry = entries[entryIndex];
            byte flags = entry.GetProperty("flags").GetByte();
            Assert.True(step.Draw);
            Assert.Equal(entry.GetProperty("image").GetByte(), step.Image);
            Assert.Equal(flags, step.AnimationFlags);
            Assert.Equal((flags & 0x40) != 0, step.RequestReward);
            Assert.Equal((flags & 0x80) == 0, control.IsAcquisitionAnimation);
            if (step.RequestReward)
            {
                rewards.Add(tick);
                Assert.Equal((ushort) 0xA0, step.PaletteResource);
            }
            if ((flags & 0x80) != 0)
                terminal.Add(tick);
            age++;
        }
        Assert.Equal(outbound ? Array.Empty<int>() : new[] { 7 }, sounds);
        Assert.Equal(outbound ? Array.Empty<int>() : new[] { 70, 71 }, rewards);
        Assert.Equal(new[] { outbound ? 14 : 74 }, terminal);
        Assert.Equal(default, control.Advance());
    }

    [Theory, MemberData(nameof(Cases))]
    public void JsonSnapshotsResumeEveryPartialLoadingAndAnimationInterval(ArmorParts part, bool enhanced, bool outbound)
    {
        var control = new X3ArmorCapsuleOverlayControl(part, enhanced, outbound);
        for (int tick = 0; tick < 80; tick++)
        {
            var restored = new X3ArmorCapsuleOverlayControl(ArmorParts.Helmet);
            restored.Restore(JsonSerializer.Deserialize<X3ArmorCapsuleOverlayControl.State>(JsonSerializer.Serialize(control.Snapshot)));
            Assert.Equal(control.Advance(), restored.Advance());
            Assert.Equal(control.Snapshot, restored.Snapshot);
        }
    }

    [Theory, MemberData(nameof(Cases))]
    public void EngineBinarySnapshotsPreserveEveryLoadingRewardAndRemovalBoundary(ArmorParts part, bool enhanced, bool outbound)
    {
        var control = new X3ArmorCapsuleOverlayControl(part, enhanced, outbound);
        for (int tick = 0; tick < 80; tick++)
        {
            using var bytes = new MemoryStream();
            using var serializer = new XSharp.Serialization.BinarySerializer(bytes);
            serializer.WriteObject(control);
            bytes.Position = 0;
            var restored = Assert.IsType<X3ArmorCapsuleOverlayControl>(serializer.ReadObject());
            serializer.Resolve();
            Assert.Equal(control.Snapshot, restored.Snapshot);
            Assert.Equal(control.Advance(), restored.Advance());
            Assert.Equal(control.Snapshot, restored.Snapshot);
        }
    }

    [Theory]
    [InlineData(ArmorParts.Helmet, false)]
    [InlineData(ArmorParts.Arms, false)]
    [InlineData(ArmorParts.Body, false)]
    [InlineData(ArmorParts.Legs, false)]
    [InlineData(ArmorParts.Helmet, true)]
    [InlineData(ArmorParts.Arms, true)]
    [InlineData(ArmorParts.Body, true)]
    [InlineData(ArmorParts.Legs, true)]
    public void HeldRewardFlagAcquiresOnceAtTheNativeMarkerAndPreservesMixedParts(ArmorParts part, bool enhanced)
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("overlay", new LevelDefinition("stage", () => new MemoryStream())));
        var equipment = new ArmorLoadout
        {
            Helmet = new(OriginalGame.X1),
            Arms = new(OriginalGame.X2),
            Body = new(OriginalGame.X1),
            Legs = new(OriginalGame.X2)
        }.With(part, enhanced ? new(OriginalGame.X3) : null);
        engine.EquipArmor(equipment);
        var control = new X3ArmorCapsuleOverlayControl(part, enhanced);
        int acquired = 0;
        for (int tick = 1; tick <= 75; tick++)
        {
            var update = control.Advance();
            if (update.RequestReward && engine.TryAcquireX3ArmorCapsule(part, enhanced))
                acquired++;
            Assert.Equal(tick < 70 ? equipment : equipment.With(part, new(OriginalGame.X3, enhanced)), engine.PlayerArmorEquipment);
        }
        Assert.Equal(1, acquired);
        Assert.True(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, part, enhanced));
    }

    [Fact]
    public void InvalidSnapshotsAreRejectedBeforeMutatingTheController()
    {
        var control = new X3ArmorCapsuleOverlayControl(ArmorParts.Arms);
        var initial = control.Snapshot;
        foreach (var invalid in new[] { initial with { Part = ArmorParts.None }, initial with { Part = ArmorParts.Arms | ArmorParts.Body },
            initial with { Phase = (X3ArmorCapsuleOverlayControl.Phase)42 }, initial with { Outbound = true },
            initial with { WaitRemaining = 4 }, initial with { Entry = 0 },
            initial with { Phase = X3ArmorCapsuleOverlayControl.Phase.Animate, Entry = 999, AnimationRemaining = 1 },
            initial with { Phase = X3ArmorCapsuleOverlayControl.Phase.WaitForGraphics, WaitRemaining = 5 },
            initial with { Phase = X3ArmorCapsuleOverlayControl.Phase.Finish, Entry = 0, AnimationRemaining = 1 } })
        {
            Assert.ThrowsAny<ArgumentException>(() => control.Restore(invalid));
            Assert.Equal(initial, control.Snapshot);
        }
    }
}
