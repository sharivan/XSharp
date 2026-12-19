using XSharp.Serialization;
using Xunit;
using Serializable = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Tests;

public sealed class SnapshotSchemaTests
{
    [Serializable]
    public sealed class LegacyShot
    {
        [SnapshotMember("vx")] public int Velocity = 123;
    }

    [Serializable]
    public sealed class CurrentShot
    {
        [NamedSnapshotOnly] public byte? Pose;
        [NamedSnapshotOnly] public long? SpawnFrame;
        [SnapshotMember("vx")] public int Velocity;
    }

    private sealed class ShotReader(Stream stream) : BinarySerializer(stream)
    {
        public override Type ResolveTypeName(string name) =>
            name == typeof(LegacyShot).AssemblyQualifiedName ? typeof(CurrentShot) : base.ResolveTypeName(name);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ShotAdditionsPreserveLegacyLayoutAndRoundTripWithMetadata(bool named, bool currentWriter)
    {
        using var bytes = new MemoryStream();
        using (var writer = new BinarySerializer(new BinaryWriter(bytes, System.Text.Encoding.UTF8, true)))
        {
            if (named) writer.WriteSnapshotHeader();
            if (currentWriter)
                writer.WriteObject(new CurrentShot { Pose = 0, SpawnFrame = 456, Velocity = 123 });
            else
                writer.WriteObject(new LegacyShot());
            writer.WriteInt(0x12345678);
        }
        bytes.Position = 0;
        using var reader = new ShotReader(bytes);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        var shot = Assert.IsType<CurrentShot>(reader.ReadObject());
        Assert.Equal(named && currentWriter ? (byte?)0 : null, shot.Pose);
        Assert.Equal(named && currentWriter ? (long?)456 : null, shot.SpawnFrame);
        Assert.Equal(123, shot.Velocity);
        Assert.Equal(0x12345678, reader.ReadInt());
    }

    [Serializable]
    public sealed class RemovedPayload { public int Value = 51; }
    [Serializable]
    public sealed class OldState
    {
        [SnapshotMember("removed")] public RemovedPayload Removed = new();
        [SnapshotMember("position")] public int Position = 125;
        [SnapshotMember("energy")] public ushort[] Energy = [4, 9, 28];
        [SnapshotMember("changed")] public int Changed = 15;
    }
    [Serializable]
    public sealed class NewState
    {
        [SnapshotMember("energy")] public ushort[]? Ammo;
        [SnapshotMember("position")] public int RenamedPosition;
        [SnapshotMember("changed")] public string? ChangedType;
        [SnapshotMember("added")] public long Added;
    }
    [Serializable]
    public sealed class EventState
    {
        [SnapshotMember("event")] public event Action? Changed;
        public static int Calls;
        public void Bind() => Changed += Count;
        public void Raise() => Changed?.Invoke();
        private static void Count() => Calls++;
    }

    [Fact]
    public void RetainedEventHandlersRoundTripWithMemberMetadata()
    {
        var source = new EventState();
        source.Bind();
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes) { MemberMetadata = true };
        serializer.WriteObject(source);
        bytes.Position = 0;
        EventState.Calls = 0;
        Assert.IsType<EventState>(serializer.ReadObject()).Raise();
        Assert.Equal(1, EventState.Calls);
    }

    private sealed class NewReader(Stream source) : BinarySerializer(source)
    {
        public override Type ResolveTypeName(string name)
        {
            if (name == typeof(OldState).AssemblyQualifiedName) return typeof(NewState);
            if (name == typeof(RemovedPayload).AssemblyQualifiedName)
                throw new TypeLoadException("Removed payload type is unavailable.");
            return base.ResolveTypeName(name);
        }
    }

    [Fact]
    public void RemovedTypesAreSkippedAndRemainingMembersSurviveRenameAndReorder()
    {
        using var bytes = new MemoryStream();
        using (var writer = new BinarySerializer(new BinaryWriter(bytes, System.Text.Encoding.UTF8, true)) { MemberMetadata = true })
        {
            writer.WriteObject(new OldState());
            writer.WriteInt(0x12345678);
        }
        bytes.Position = 0;
        var warnings = new List<string>();
        using var reader = new NewReader(bytes) { MemberMetadata = true, CompatibilityWarning = warnings.Add };
        var result = Assert.IsType<NewState>(reader.ReadObject());
        Assert.Equal(125, result.RenamedPosition);
        Assert.Equal(new ushort[] { 4, 9, 28 }, result.Ammo);
        Assert.Equal(0, result.Added);
        Assert.Null(result.ChangedType);
        Assert.Equal(2, warnings.Count);
        Assert.Equal(0x12345678, reader.ReadInt());
        Assert.Equal(bytes.Length, bytes.Position);
    }

    [Fact]
    public void TruncatedMemberPayloadFailsWithoutGuessingValues()
    {
        using var full = new MemoryStream();
        using (var writer = new BinarySerializer(new BinaryWriter(full, System.Text.Encoding.UTF8, true)) { MemberMetadata = true })
            writer.WriteObject(new OldState());
        using var broken = new MemoryStream(full.ToArray()[..^1]);
        using var reader = new NewReader(broken) { MemberMetadata = true };
        Assert.Throws<InvalidDataException>(() => reader.ReadObject());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SnapshotHeaderSelectsNamedModeOrRetainsLegacy(bool current)
    {
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        if (current) serializer.WriteSnapshotHeader();
        serializer.WriteObject(new OldState());
        bytes.Position = 0;
        Assert.Equal(current, serializer.ReadSnapshotHeader());
        Assert.Equal(current, serializer.MemberMetadata);
        Assert.Equal(125, Assert.IsType<OldState>(serializer.ReadObject()).Position);
    }

    [Fact]
    public void FailedRestoreRollsBackThePreviousState()
    {
        byte state = 7;
        var error = Assert.Throws<InvalidDataException>(() =>
            SnapshotIO.Restore(new byte[] { 99 }, () => [state], snapshot =>
            {
                state = snapshot.Span[0];
                if (state == 99) throw new InvalidDataException("Corrupt payload after a partial update.");
            }));
        Assert.Equal((byte)7, state);
        Assert.Contains("partial", error.Message);
    }

    [Fact]
    public void FailedSaveLeavesThePreviousFileAndCleansTemporaryData()
    {
        string root = Path.Combine(Path.GetTempPath(), "snapshot-atomic-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string file = Path.Combine(root, "state");
        try
        {
            File.WriteAllBytes(file, [1, 2, 3]);
            Assert.Throws<InvalidDataException>(() => SnapshotIO.Save(file, stream =>
            {
                stream.WriteByte(9);
                throw new InvalidDataException("Serialization failed.");
            }));
            Assert.Equal(new byte[] { 1, 2, 3 }, File.ReadAllBytes(file));
            Assert.Single(Directory.GetFiles(root));
            SnapshotIO.Save(file, stream => stream.Write(new byte[] { 4, 5 }));
            Assert.Equal(new byte[] { 4, 5 }, File.ReadAllBytes(file));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void ExistingPositionalModeRetainsItsRoundTrip()
    {
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(new OldState());
        bytes.Position = 0;
        var result = Assert.IsType<OldState>(serializer.ReadObject());
        Assert.Equal(125, result.Position);
        Assert.Equal(51, result.Removed.Value);
        Assert.Equal(new ushort[] { 4, 9, 28 }, result.Energy);
    }
}
