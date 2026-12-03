using System;
using XSharp.Engine.Content;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 USA81:A058..A109 and X2 USA08:C52E..C5E6. Original direction
/// commands for Hadouken/Shoryuken. This parses admitted player updates, not
/// elapsed video time; the host starts the source-specific attack on acceptance.</summary>
[Serializable]
public sealed class FightingTechniqueCommandControl
{
    public const byte Window = 20;
    public enum Phase { Neutral, FirstDirection, SecondDirection, AttackEdge }
    [Serializable]
    public readonly record struct State(Phase Phase, byte Remaining);
    /// <param name="ActorInhibited">The common native +8D admission inhibit.
    /// Its caller-specific causes are not inferred by this parser.</param>
    /// <param name="ChargedProjectileActive">Native +7D is nonzero.</param>
    /// <param name="SpecialWeaponSelected">Native +33 is nonzero.</param>
    /// <param name="NativeHealth">Unmodified native +27, compared to20h.</param>
    /// <param name="NativePlayerState">Source action +02; adapter translates
    /// engine actions at this boundary, not a ROM field on a gameplay entity.</param>
    public readonly record struct Admission(bool Owned, byte NativeHealth, byte NativePlayerState,
        bool ActorInhibited = false, bool ChargedProjectileActive = false, bool SpecialWeaponSelected = false);
    public OriginalGame Game { get; }
    public State Snapshot { get; private set; }

    public FightingTechniqueCommandControl(OriginalGame game)
    {
        if (game is not (OriginalGame.X1 or OriginalGame.X2)) throw new ArgumentOutOfRangeException(nameof(game));
        Game = game;
    }

    public bool Advance(Keys held, Keys previousHeld, Keys pressed, bool facingRight, Admission admission)
    {
        Keys directions = held & (Keys.UP | Keys.DOWN | Keys.LEFT | Keys.RIGHT);
        Keys forward = facingRight ? Keys.RIGHT : Keys.LEFT;
        if (Snapshot.Phase == Phase.Neutral)
        {
            if (directions == (Game == OriginalGame.X1 ? Keys.DOWN : forward))
                Snapshot = new(Phase.FirstDirection, Window);
            return false;
        }

        Phase phase = Snapshot.Phase;
        byte remaining = (byte)(Snapshot.Remaining - 1);
        Snapshot = new(remaining == 0 ? Phase.Neutral : phase, remaining);
        // Both native routines continue the phase's comparison after DEC/reset.
        // A matching input on the expiry update can still advance the command.
        if (phase == Phase.FirstDirection)
        {
            if (directions == (Game == OriginalGame.X1 ? Keys.DOWN | forward : Keys.DOWN))
                Snapshot = new(Phase.SecondDirection, Window);
        }
        else if (phase == Phase.SecondDirection)
        {
            if (directions == (Game == OriginalGame.X1 ? forward : Keys.DOWN | forward))
                Snapshot = new(Phase.AttackEdge, Window);
        }
        else if (((previousHeld & ~held) | pressed).HasFlag(Keys.SHOT) && CanStart(admission))
        {
            // Native STZ+7F does not erase the remaining +80 timer.
            Snapshot = Snapshot with { Phase = Phase.Neutral };
            return true;
        }
        return false;
    }

    public bool CanStart(Admission input) => input.Owned && input.NativeHealth == 0x20 &&
        !input.ActorInhibited && !input.ChargedProjectileActive && !input.SpecialWeaponSelected &&
        (input.NativePlayerState is 0 or 2 or 4 or 10 || Game == OriginalGame.X2 && input.NativePlayerState == 20);

    public void Restore(State value)
    {
        if (!Enum.IsDefined(value.Phase) || value.Remaining > Window || value.Phase != Phase.Neutral && value.Remaining == 0)
            throw new ArgumentException("Invalid fighting-technique command state.", nameof(value));
        Snapshot = value;
    }
}
