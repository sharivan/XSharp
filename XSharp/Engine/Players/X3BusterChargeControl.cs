using XSharp.Engine.Content;

namespace XSharp.Engine.Players;

/// <summary>X3 charge policy, including its phase10 counter201 continuation.</summary>
public sealed class X3BusterChargeControl : SnesBusterChargeControl
{
    public X3BusterChargeControl() : base(OriginalGame.X3) { }
}

/// <summary>X2 charge policy: native counter200 and retained-shot sound07.</summary>
public sealed class X2BusterChargeControl : SnesBusterChargeControl
{
    public X2BusterChargeControl() : base(OriginalGame.X2) { }
}
