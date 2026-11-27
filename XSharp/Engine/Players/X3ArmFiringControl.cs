using XSharp.Engine.Content;

namespace XSharp.Engine.Players;

public sealed class X3ArmFiringControl : SnesArmFiringControl
{
    public X3ArmFiringControl() : base(OriginalGame.X3) { }
}

public sealed class X2ArmFiringControl : SnesArmFiringControl
{
    public X2ArmFiringControl() : base(OriginalGame.X2) { }
}
