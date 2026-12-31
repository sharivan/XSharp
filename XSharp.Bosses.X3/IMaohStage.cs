namespace XSharp.Bosses.X3;

/// <summary>Stage 00 event $10 controls the loading and exit of the $50 room.
/// The rising body waits for both $7F:CDA0 and the player's X threshold.</summary>
public interface IMaohStage
{
    bool RoomReady { get; }
    bool UsesBossPlane { get; }
    void BeginApproach();
    void EndApproach();
    void BeginDeparture();
}


public interface IMaohBattle
{
    void CompleteDeparture();
}
