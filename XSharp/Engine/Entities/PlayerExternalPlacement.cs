using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private EntityReference<Sprite> externalPlacementOwner;
    private Vector externalPlacement;
    /// <summary>A controller running after native player physics can write the
    /// player's integer coordinates without resetting the player's action/input.
    /// Hosts with deferred physics apply the same placement after that phase.</summary>
    internal void PlaceFromExternalController(Sprite owner, Vector integerPosition)
    {
        if (Engine.UpdatePlayerPhysicsBeforeActors) ApplyExternalPlacement(integerPosition);
        else { externalPlacementOwner = Engine.Entities.GetReferenceTo(owner); externalPlacement = integerPosition; }
    }
    private void ApplyExternalPlacement(Vector position)
    {
        Origin = new(FixedSingle.FromSubpixels((position.X.Floor() << 8) | ((Origin.X.RawValue >> 8) & 255)),
            FixedSingle.FromSubpixels((position.Y.Floor() << 8) | ((Origin.Y.RawValue >> 8) & 255)));
    }
    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (!Engine.Paused && Alive && externalPlacementOwner?.Target is { Alive: true, MarkedToRemove: false } && !Dying && !NoClip)
        {
            ApplyExternalPlacement(externalPlacement);
            RememberGodRecoveryGround();
        }
        externalPlacementOwner = null;
    }
}
