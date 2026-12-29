using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace XSharp.Engine.Entities;

/// <summary>Reads entity references from managed metadata at load time. No constructors, AI,
/// factories or random draws run here. Runtime-selected types still need an explicit declaration.</summary>
internal static class EntityAssetDependencies
{
    private static readonly ConcurrentDictionary<Type, Type[]> cache = new();
    private static readonly Dictionary<short, OpCode> opcodes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.FieldType == typeof(OpCode)).Select(field => (OpCode) field.GetValue(null))
        .ToDictionary(opcode => opcode.Value);

    internal static Type[] For(Type entityType)
    {
        return cache.GetOrAdd(entityType, Discover);
    }

    private static Type[] Discover(Type entityType)
    {
        if (entityType.IsDefined(typeof(ExplicitAssetDependenciesAttribute), inherit: false)) return [];
        var dependencies = new HashSet<Type>();
        void Add(Type type)
        {
            if (type == null || type.ContainsGenericParameters || type.HasElementType)
                return;
            if (typeof(Entity).IsAssignableFrom(type) && !type.IsAbstract && type != entityType)
                dependencies.Add(type);
            if (type.IsGenericType && typeof(EntityReference).IsAssignableFrom(type))
                foreach (var argument in type.GetGenericArguments())
                    Add(argument);
        }
        void Member(MemberInfo member, short opcode, List<Type> typeLiterals)
        {
            switch (member)
            {
                case Type type:
                    // A typeof literal is only a dependency when consumed by a known
                    // non-generic factory/precache call in this method. Casts and arrays
                    // merely describe receivers/storage and do not create an actor.
                    if (opcode == OpCodes.Ldtoken.Value) typeLiterals.Add(type);
                    break;
                case FieldInfo:
                    // A stored owner, target or projectile reference does not allocate it.
                    break;
                case MethodInfo method:
                    // Factory helpers can return a concrete actor or EntityReference<T>, regardless
                    // of their name (e.g. DropSmallAmmoRecover). A property getter or conversion
                    // returning an existing actor alone does not declare a child dependency.
                    // TryCreate<T> returns bool and writes the new actor through an out
                    // reference. Its type argument declares the same asset as Create<T>.
                    // Factory lookups and collection queries only find existing actors.
                    bool factory = method.DeclaringType == typeof(EntityFactory);
                    bool createsEntity = factory && method.Name is nameof(EntityFactory.Create) or nameof(EntityFactory.TryCreate);
                    string ownerNamespace = method.DeclaringType?.Namespace;
                    bool collectionQuery = ownerNamespace == "System.Linq" ||
                        ownerNamespace?.StartsWith("System.Collections.", StringComparison.Ordinal) == true;
                    if ((!factory || createsEntity) && !collectionQuery && !method.IsSpecialName)
                        Add(method.ReturnType);
                    if (createsEntity || method.Name is "CallPrecacheAction" or "PrecacheEntityAssets")
                    {
                        foreach (var argument in method.GetGenericArguments()) Add(argument);
                        if (!method.IsGenericMethod && typeLiterals.Count != 0) Add(typeLiterals[^1]);
                        typeLiterals.Clear();
                    }
                    break;
                case ConstructorInfo constructor:
                    Add(constructor.DeclaringType);
                    break;
            }
        }
        void Scan(Type type)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            foreach (var method in type.GetMethods(flags).Cast<MethodBase>().Concat(type.GetConstructors(flags)))
            {
                var body = method.GetMethodBody();
                if (body == null)
                    continue;
                var typeLiterals = new List<Type>();
                byte[] il = body.GetILAsByteArray();
                for (int offset = 0; offset < il.Length;)
                {
                    short code = il[offset++];
                    if (code == 0xFE)
                        code = (short) (0xFE00 | il[offset++]);
                    var operand = opcodes[code].OperandType;
                    switch (operand)
                    {
                        case OperandType.InlineField:
                        case OperandType.InlineMethod:
                        case OperandType.InlineTok:
                        case OperandType.InlineType:
                            Member(method.Module.ResolveMember(BitConverter.ToInt32(il, offset),
                                type.IsGenericType ? type.GetGenericArguments() : null,
                                method.IsGenericMethod ? method.GetGenericArguments() : null), code, typeLiterals);
                            offset += 4;
                            break;
                        case OperandType.InlineSwitch:
                            offset += 4 + 4 * BitConverter.ToInt32(il, offset);
                            break;
                        case OperandType.InlineI8:
                        case OperandType.InlineR:
                            offset += 8;
                            break;
                        case OperandType.InlineBrTarget:
                        case OperandType.InlineI:
                        case OperandType.InlineSig:
                        case OperandType.InlineString:
                        case OperandType.ShortInlineR:
                            offset += 4;
                            break;
                        case OperandType.InlineVar:
                            offset += 2;
                            break;
                        case OperandType.ShortInlineBrTarget:
                        case OperandType.ShortInlineI:
                        case OperandType.ShortInlineVar:
                            offset++;
                            break;
                        case OperandType.InlineNone:
                            break;
                        default:
                            throw new InvalidOperationException($"Unsupported IL operand in {method}: {operand}.");
                    }
                }
            }
            // Lambdas and async/iterator bodies can contain the actual child factory calls.
            foreach (var nested in type.GetNestedTypes(flags))
                if (nested.IsDefined(typeof(CompilerGeneratedAttribute), false) && !nested.ContainsGenericParameters)
                    Scan(nested);
        }
        for (var type = entityType; type != null && typeof(Entity).IsAssignableFrom(type); type = type.BaseType)
            Scan(type);
        return dependencies.OrderBy(type => type.FullName, StringComparer.Ordinal).ToArray();
    }
}
