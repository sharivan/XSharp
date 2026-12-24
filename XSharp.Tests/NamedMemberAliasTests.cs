using Moq;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class NamedMemberAliasTests : IDisposable
{
    private readonly BaseEngine previous = BaseEngine.Engine;

    public NamedMemberAliasTests()
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.Content.RegisterModule(new X1EnemiesModule());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.Engine))!.SetValue(null, engine);
    }

    public void Dispose() =>
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.Engine))!.SetValue(null, previous);

    // Keep the real framing and payloads, changing only the assembly names on the wire.
    private sealed class LegacyWriter(Stream stream, string stateAssembly) : EngineBinarySerializer(stream)
    {
        public override void WriteString(string value, bool nullable = true)
        {
            var motion = typeof(SineFallerMotion);
            string currentAssembly = motion.Assembly.GetName().Name!;
            if (value == motion.AssemblyQualifiedName)
                value = $"{motion.FullName}, {typeof(BaseEngine).Assembly.FullName}";
            else if (value?.StartsWith($"{motion.FullName}, {currentAssembly}/", StringComparison.Ordinal) == true)
                value = value.Replace($", {currentAssembly}/", ", XSharp/", StringComparison.Ordinal);
            else if (value == $"{typeof(SineFallerState).FullName}, {currentAssembly}")
                value = $"{typeof(SineFallerState).FullName}, {stateAssembly}";
            base.WriteString(value, nullable);
        }
    }

    [XSharp.Serialization.Serializable]
    public sealed class History
    {
        public List<SineFallerState[]> States = [];
        public int Count;
    }

    private sealed class HistoryWriter(Stream stream, bool duplicate) : EngineBinarySerializer(stream)
    {
        public override void WriteString(string value, bool nullable = true)
        {
            var state = typeof(SineFallerState);
            string name = $"{state.FullName}, {state.Assembly.GetName().Name}";
            if (value?.Contains(name + "[]]", StringComparison.Ordinal) == true)
                value = value.Replace(name, $"{state.FullName}, XSharp", StringComparison.Ordinal);
            if (duplicate && value?.EndsWith("/Count", StringComparison.Ordinal) == true)
                value = $"{typeof(History).FullName}, XSharp/States";
            base.WriteString(value, nullable);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GenericFieldWithMovedArrayElementsRequiresUniqueCanonicalMemberIds(bool duplicate)
    {
        BaseEngine.Engine.Content.RegisterLegacyType("XSharp", typeof(History));
        using var bytes = new MemoryStream();
        using var writer = new HistoryWriter(bytes, duplicate);
        writer.WriteSnapshotHeader();
        writer.WriteObject(new History { States = [[SineFallerState.CHASING]], Count = 1 });
        bytes.Position = 0;
        var warnings = new List<string>();
        using var reader = new EngineBinarySerializer(bytes) { CompatibilityWarning = warnings.Add };
        Assert.True(reader.ReadSnapshotHeader());
        if (duplicate)
        {
            Assert.Contains("Repeated snapshot member ID", Assert.Throws<InvalidDataException>(() => reader.ReadObject()).Message);
            return;
        }
        var restored = Assert.IsType<History>(reader.ReadObject());
        Assert.Empty(warnings);
        Assert.Equal(1, restored.Count);
        Assert.Equal(SineFallerState.CHASING, Assert.Single(Assert.Single(restored.States)));
    }

    [Theory]
    [InlineData("XSharp", true)]
    [InlineData("Missing.Plugin", false)]
    public void MovedMotionRestoresNamedFieldsAndOnlyRegisteredEnumAliases(string stateAssembly, bool registered)
    {
        Vector origin = (0, 33), player = (20, 33);
        var motion = new SineFallerMotion();
        motion.Reset(origin);
        motion.Step(origin, player, 0);
        origin += motion.Displacement;
        motion.Step(origin, player, 0);
        Assert.Equal(SineFallerState.CHASING, motion.State);

        using var bytes = new MemoryStream();
        using var writer = new LegacyWriter(bytes, stateAssembly);
        writer.WriteSnapshotHeader();
        writer.WriteObject(motion);
        writer.WriteInt(0x12345678);
        bytes.Position = 0;
        var warnings = new List<string>();
        using var reader = new EngineBinarySerializer(bytes) { CompatibilityWarning = warnings.Add };
        Assert.True(reader.ReadSnapshotHeader());
        var restored = Assert.IsType<SineFallerMotion>(reader.ReadObject());
        Assert.Equal(0x12345678, reader.ReadInt());
        Assert.Equal(motion.Velocity, restored.Velocity);
        if (!registered)
        {
            Assert.Equal(SineFallerState.FALLING, restored.State);
            Assert.Contains(nameof(SineFallerMotion.State), Assert.Single(warnings));
            return;
        }

        Assert.Empty(warnings);
        Assert.Equal(motion.State, restored.State);
        motion.Step(origin, player, 0);
        restored.Step(origin, player, 0);
        Assert.Equal(motion.MoveThisFrame, restored.MoveThisFrame);
        Assert.Equal(motion.Displacement, restored.Displacement);
        Assert.Equal(motion.Velocity, restored.Velocity);
    }
}
