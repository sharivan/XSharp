namespace XSharp.Engine.Entities;

public partial class Player
{
    // +$75 counts launches during this dash. Dust already released
    // from the small actor pool still consumes the six-launch budget.
    internal byte X3DashDustBudget => x3DashDustCount;

    // +$5C survives while left and right are both released in the air.
    internal int X3AirSpeed => baseHSpeed.RawValue >> 8;
}
