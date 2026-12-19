using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace XSharp.Serialization;

/// <summary>Field added after the legacy positional layout was frozen.</summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class NamedSnapshotOnlyAttribute : Attribute { }

/// <summary>Stable field/event identity for snapshots that must survive a rename.</summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Event)]
public sealed class SnapshotMemberAttribute : Attribute
{
    public string Id { get; }
    public SnapshotMemberAttribute(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Snapshot member ID cannot be empty.", nameof(id));
        Id = id;
    }
}

public partial class BinarySerializer
{
    /// <summary>Use framed, named reflective members. The enclosing format must select this mode.</summary>
    public bool MemberMetadata { get; set; }
    public Action<string> CompatibilityWarning { get; set; }

    private const ulong SnapshotMagic = 0x31524D454D535358;

    public void WriteSnapshotHeader()
    {
        WriteULong(SnapshotMagic);
        WriteInt(1);
        MemberMetadata = true;
    }

    public bool ReadSnapshotHeader()
    {
        MemberMetadata = false;
        long position = reader.BaseStream.Position;
        if (reader.BaseStream.Length - position < sizeof(ulong))
            return false;
        if (ReadULong() != SnapshotMagic)
        {
            reader.BaseStream.Position = position;
            return false;
        }
        int version = ReadInt();
        if (version != 1)
            throw new InvalidDataException("Unsupported snapshot member format version: " + version);
        MemberMetadata = true;
        return true;
    }

    private sealed record SnapshotMember(string Id, Type Type, FieldInfo Field, EventInfo Event);
    private static string TypeIdentity(Type type)
    {
        if (type.IsArray)
            return TypeIdentity(type.GetElementType()) + (type.IsSZArray ? "[]" : "[" + new string(',', type.GetArrayRank() - 1) + "*]");
        if (type.IsGenericType)
            return type.GetGenericTypeDefinition().FullName + "[" +
                string.Join(";", type.GetGenericArguments().Select(TypeIdentity)) + "], " + type.Assembly.GetName().Name;
        return type.FullName + ", " + type.Assembly.GetName().Name;
    }

    private static Dictionary<string, SnapshotMember> SnapshotMembers(Type objectType)
    {
        var members = new Dictionary<string, SnapshotMember>(StringComparer.Ordinal);
        for (Type type = objectType; type != null; type = type.BaseType)
        {
            var eventFields = new HashSet<string>();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (var item in type.GetEvents(flags))
            {
                var field = type.GetField(item.Name, flags);
                if (field != null) eventFields.Add(field.Name);
                if (item.IsDefined(typeof(NotSerializableAttribute)) || field == null) continue;
                Add(item, field.FieldType, field, item);
            }
            foreach (var field in type.GetFields(flags))
            {
                if (field.IsDefined(typeof(NotSerializableAttribute)) || eventFields.Contains(field.Name)) continue;
                Add(field, field.FieldType, field, null);
            }
        }
        return members;

        void Add(MemberInfo info, Type type, FieldInfo field, EventInfo item)
        {
            string id = info.GetCustomAttribute<SnapshotMemberAttribute>()?.Id ??
                TypeIdentity(info.DeclaringType) + "/" + info.Name;
            if (!members.TryAdd(id, new(id, type, field, item)))
                throw new InvalidDataException("Duplicate snapshot member ID: " + id);
        }
    }

    private void WriteNamedMembers(object instance, Type type)
    {
        var members = SnapshotMembers(type);
        WriteInt(members.Count);
        foreach (var member in members.Values)
        {
            WriteString(member.Id, false);
            WriteString(TypeIdentity(member.Type), false);
            WriteBool(member.Event != null);
            // Reuse this serializer so engine-specific object hooks remain active.
            using var payload = new MemoryStream();
            using var fieldWriter = new BinaryWriter(payload);
            var outer = writer;
            try
            {
                writer = fieldWriter;
                if (member.Event != null) SerializeEvent((MulticastDelegate)member.Field.GetValue(instance));
                else WriteValue(member.Type, member.Field.GetValue(instance));
                fieldWriter.Flush();
            }
            finally { writer = outer; }
            WriteInt(checked((int)payload.Length));
            writer.Write(payload.GetBuffer(), 0, (int)payload.Length);
        }
    }

    private void ReadNamedMembers(object instance, Type type)
    {
        var members = SnapshotMembers(type);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        int count = ReadInt();
        if (count < 0) throw new InvalidDataException("Negative snapshot member count.");
        for (int i = 0; i < count; i++)
        {
            string id = ReadString(false), savedType = ReadString(false);
            bool isEvent = ReadBool();
            int length = ReadInt();
            if (length < 0 || length > reader.BaseStream.Length - reader.BaseStream.Position)
                throw new InvalidDataException("Invalid snapshot payload length for " + id);
            if (!seen.Add(id)) throw new InvalidDataException("Repeated snapshot member ID: " + id);
            byte[] bytes = reader.ReadBytes(length);
            if (bytes.Length != length) throw new EndOfStreamException();
            if (!members.TryGetValue(id, out var member) ||
                savedType != TypeIdentity(member.Type) || isEvent != (member.Event != null))
            {
                CompatibilityWarning?.Invoke("Skipped unavailable or incompatible snapshot member " + id);
                continue;
            }
            using var payload = new MemoryStream(bytes, false);
            using var fieldReader = new BinaryReader(payload);
            var outer = reader;
            try
            {
                reader = fieldReader;
                if (isEvent) DeserializeEvent(instance, member.Event);
                else
                {
                    var value = ReadValue(member.Type);
                    OnFieldDeserialized(member.Field, instance, member.Field.Name, value);
                }
                if (payload.Position != payload.Length)
                    throw new InvalidDataException("Unexpected snapshot payload size for " + id);
            }
            finally { reader = outer; }
        }
    }
}
