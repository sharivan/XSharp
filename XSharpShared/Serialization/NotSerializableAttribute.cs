using System;

namespace XSharp.Serialization;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Event)]
public class NotSerializableAttribute : Attribute
{
}