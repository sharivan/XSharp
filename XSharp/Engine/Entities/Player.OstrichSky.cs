namespace XSharp.Engine.Entities;

public partial class Player
{
    // $BF keeps its last scroll after the rocket retires. A new player
    // starts without the BG3 enable latched by the boarding routine.
    [XSharp.Serialization.NamedSnapshotOnly] internal ushort? X2OstrichSkyScroll;
}
