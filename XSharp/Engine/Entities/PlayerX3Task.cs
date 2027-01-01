namespace XSharp.Engine.Entities;

public partial class Player
{
    // +$75 counts launches during this dash. Dust already released
    // from the small actor pool still consumes the six-launch budget.
    internal byte X3DashDustBudget => x3DashDustCount;
}
