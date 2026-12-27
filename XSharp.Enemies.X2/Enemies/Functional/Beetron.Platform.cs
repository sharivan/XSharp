using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class Beetron : IPlayerSolidContactSource
{
    [NamedSnapshotOnly] private Direction deckContact;
    [NamedSnapshotOnly] private bool carryingUp;
    [NamedSnapshotOnly] private FixedSingle liftSpeed;

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        new(deckContact) { CarriesUp = carryingUp };

    private void ClearDeckContact()
    {
        deckContact = Direction.NONE;
        carryingUp = false;
    }

    // $07:D5FA temporarily replaces the combat descriptor with $06:C932.
    // $08:CC7F resolves the inclusive integer overlap before the body moves.
    private Direction ProbeDeck(Player player, out Vector push)
    {
        if (WaitingForContact || flightPhase is FlightPhase.FallStart or FlightPhase.Falling or FlightPhase.Retire)
        {
            push = Vector.NULL_VECTOR;
            return Direction.NONE;
        }
        return X2MovingSolid.Probe(player, Origin + (20, -11), 15, 7, out push, out _);
    }

    private void ResolveDeckContact()
    {
        var player = Engine.Player;
        deckContact = ProbeDeck(player, out Vector push);
        if (deckContact != Direction.NONE) player.Origin += push;
    }

    protected override void OnContactDamage(Player player)
    {
        if (ProbeDeck(player, out _) != Direction.DOWN) base.OnContactDamage(player);
    }

    // $07:D611 and $08:CD2E carry the rider by whole pixels after collision
    // has shortened the body's displacement. Preserve both player fractions.
    private void CarryRider(Vector delta)
    {
        if (deckContact != Direction.DOWN || Engine.Player is not { Alive: true } player) return;
        carryingUp = delta.Y < 0;
        player.Origin += delta;
    }

    // $07:D288..D30E. The first crossing has no integration. The adjustment
    // phase retains the incoming speed and changes the acceleration's sign.
    private void AdvanceLift()
    {
        bool above = Origin.Y.Floor() < spawnPoint.Y.Floor() - 320;
        SelectJet(flightPhase == FlightPhase.Lift || !above);
        if (flightPhase == FlightPhase.Lift && above)
        {
            flightPhase = FlightPhase.Adjust;
            liftSpeed = Velocity.Y;
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        FixedSingle speed = flightPhase == FlightPhase.Adjust ? liftSpeed : Velocity.Y;
        Velocity = (0, speed + (above ? AlignmentAcceleration : -AlignmentAcceleration));
        liftSpeed = Velocity.Y;
    }
}
