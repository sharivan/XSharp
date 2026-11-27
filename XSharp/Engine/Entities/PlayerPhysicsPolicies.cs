namespace XSharp.Engine.Entities;

public partial class Player
{
    // The airborne arm pose hands its signed VY directly to native fall state
    // $08. Do not apply the legacy apex normalization to that continuation.
    protected override bool NormalizeDownwardRemainder => !PreservingNativeArmFall;
}
