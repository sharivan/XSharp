using XSharp.Engine.IO;

namespace XSharp.Engine.Entities;

public abstract partial class Entity
{
    // Connections and generated subscriptions are restored by the owning I/O
    // system, keeping new event fields out of the existing binary entity layout.
    [Output, XSharp.Serialization.NotSerializable] public event EntityActivatorEvent OnUser1;
    [Output, XSharp.Serialization.NotSerializable] public event EntityActivatorEvent OnUser2;
    [Output, XSharp.Serialization.NotSerializable] public event EntityActivatorEvent OnUser3;
    [Output, XSharp.Serialization.NotSerializable] public event EntityActivatorEvent OnUser4;

    [Input] public void FireUser1() => OnUser1?.Invoke(this, Engine.EntityOutputs.CurrentContext.Activator);
    [Input] public void FireUser2() => OnUser2?.Invoke(this, Engine.EntityOutputs.CurrentContext.Activator);
    [Input] public void FireUser3() => OnUser3?.Invoke(this, Engine.EntityOutputs.CurrentContext.Activator);
    [Input] public void FireUser4() => OnUser4?.Invoke(this, Engine.EntityOutputs.CurrentContext.Activator);

    /// <summary>Add a Source-style connection, or set a declared entity data property.</summary>
    [Input] public void AddOutput(string definition) => Engine.EntityOutputs.AddOutput(this, definition);
}
