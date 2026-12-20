using System.Collections.Generic;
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

    [XSharp.Serialization.NotSerializable] private bool parentChangedDuringSpawn;

    // Entity-valued inputs resolve selectors at delivery, including !activator
    // and !caller, and accept handles from scripts without a targetname.
    [Input]
    public bool SetParent(Entity target)
    {
        var layout = Engine.EntityLayout(this);
        var outputs = layout?.Outputs ?? Engine.LevelOutputs;
        if (!outputs.Selector.CanTarget(target) || Engine.EntityLayout(target) != layout ||
            target == this || target.IsParent(this))
        {
            string reason = target == null ? "missing parent" : "invalid or cyclic parent";
            outputs.WarnOnce($"parent|{Index}|{outputs.CurrentContext.OutputId}|{target?.Index}",
                $"SetParent on '{TargetName}' skipped: {reason}.");
            return false;
        }
        outputs.CancelPropertyLink(this, nameof(Parent));
        Parent = target;
        parentChangedDuringSpawn = Spawning;
        return true;
    }

    [Input]
    public void ClearParent()
    {
        (Engine.EntityLayout(this)?.Outputs ?? Engine.LevelOutputs).CancelPropertyLink(this, nameof(Parent));
        Parent = null;
        parentChangedDuringSpawn = Spawning;
    }

    internal void DetachHierarchy()
    {
        if (childs.Count != 0)
        {
            foreach (Entity child in childs)
            {
                child.Parent = null;
                child.parentChangedDuringSpawn = child.Spawning;
            }
            childs.Clear();
        }
        Parent = null;
        parentChangedDuringSpawn = Spawning;
    }

    [Input]
    public void KillHierarchy()
    {
        // Snapshot membership before synchronous death callbacks can reparent
        // siblings. Reverse the traversal for children first, in slot order.
        if (childs.Count == 0)
        {
            Kill();
            return;
        }
        var layout = Engine.EntityLayout(this);
        var pending = new Stack<Entity>();
        var members = new List<Entity>();
        pending.Push(this);
        while (pending.TryPop(out var member))
        {
            members.Add(member);
            if (member.childs.Count == 0) continue;
            foreach (var child in member.childs)
                if (child.Parent == member && Engine.EntityLayout(child) == layout)
                    pending.Push(child);
        }
        for (int i = members.Count - 1; i >= 0; i--)
            if (Engine.EntityLayout(members[i]) == layout)
                members[i].Kill();
    }

    /// <summary>Add a Source-style connection, or set a declared entity data property.</summary>
    [Input] public void AddOutput(string definition) => Engine.EntityOutputs.AddOutput(this, definition);
}
