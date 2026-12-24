using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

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

    // Only consult registered aliases. Unavailable fields must remain skippable
    // without loading a type (or an assembly) named in snapshot metadata.
    protected virtual Type ResolveSnapshotAlias(string assembly, string fullName) => null;

    private string NormalizeSnapshotType(string identity)
    {
        // TypeIdentity separates generic arguments with ';' and brackets.
        // Match each complete "type, assembly" token, including array elements.
        StringBuilder normalized = null;
        int start = 0, copied = 0;
        while (start < identity.Length)
        {
            int length = identity.AsSpan(start).IndexOfAny('[', ']', ';');
            if (length < 0) length = identity.Length - start;
            int end = start + length;
            int comma = identity.IndexOf(", ", start, length, StringComparison.Ordinal);
            if (comma > start && ResolveSnapshotAlias(identity[(comma + 2)..end], identity[start..comma]) is Type alias)
            {
                normalized ??= new StringBuilder(identity.Length);
                normalized.Append(identity, copied, start - copied).Append(TypeIdentity(alias));
                copied = end;
            }
            start = end + 1;
        }
        return normalized?.Append(identity, copied, identity.Length - copied).ToString() ?? identity;
    }

    private SnapshotMember FindSnapshotMember(Dictionary<string, SnapshotMember> members, string id)
    {
        if (members.TryGetValue(id, out var member))
            return member;

        // A custom SnapshotMember ID is opaque. Only migrate the default
        // declaring-type/field convention and never an arbitrary suffix.
        int slash = id.LastIndexOf('/');
        if (slash <= 0)
            return null;
        string currentId = NormalizeSnapshotType(id[..slash]) + id[slash..];
        return members.TryGetValue(currentId, out member) &&
            currentId == TypeIdentity(member.Field.DeclaringType) + "/" + member.Field.Name ? member : null;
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
            var member = FindSnapshotMember(members, id);
            if (!seen.Add(member?.Id ?? id)) throw new InvalidDataException("Repeated snapshot member ID: " + id);
            byte[] bytes = reader.ReadBytes(length);
            if (bytes.Length != length) throw new EndOfStreamException();
            string expectedType = member == null ? null : TypeIdentity(member.Type);
            if (member == null || isEvent != (member.Event != null) ||
                (savedType != expectedType && NormalizeSnapshotType(savedType) != expectedType))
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
