using XSharp.Engine.IO;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private EntityOutputSystem levelOutputSystem;
    public EntityOutputSystem EntityOutputs => levelOutputSystem ??= new(this);
}
