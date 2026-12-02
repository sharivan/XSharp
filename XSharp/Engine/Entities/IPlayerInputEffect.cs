using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

/// <summary>Optional entity-owned input overlay. Held buttons and fresh presses
/// are independent. Physical/demo input remains available through PhysicalKeys.</summary>
public interface IPlayerInputEffect
{
    void ReadPhysicalInput(Player player, Keys physical);
    PlayerInputOverlay GetInputOverlay(Player player);
}

/// <param name="ReplaceInput">A scripted scene owns the resulting commands,
/// including fresh presses. Other additive effects cannot leak commands into it.
/// If multiple live scenes request replacement, the last entity in update order
/// wins. Every effect still observes the original physical/demo input.</param>
public readonly record struct PlayerInputOverlay(Keys Held, Keys Pressed, bool ReplaceInput = false);

/// <summary>Optional game module supplies original sprite pose IDs without coupling content
/// assemblies to a particular player animation implementation.</summary>
public interface IOriginalPlayerPoseSource
{
    bool TryGetPlayerPose(OriginalGame game, Player player, out byte pose);
}
