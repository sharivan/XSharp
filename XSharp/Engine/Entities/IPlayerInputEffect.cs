using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

/// <summary>Optional entity-owned input overlay. Physical/demo input remains unchanged;
/// held buttons and fresh presses are independent, as on the original controller.</summary>
public interface IPlayerInputEffect
{
    void ReadPhysicalInput(Player player, Keys physical);
    PlayerInputOverlay GetInputOverlay(Player player);
}

public readonly record struct PlayerInputOverlay(Keys Held, Keys Pressed);

/// <summary>Optional game module supplies original sprite pose IDs without coupling content
/// assemblies to a particular player animation implementation.</summary>
public interface IOriginalPlayerPoseSource
{
    bool TryGetPlayerPose(OriginalGame game, Player player, out byte pose);
}
