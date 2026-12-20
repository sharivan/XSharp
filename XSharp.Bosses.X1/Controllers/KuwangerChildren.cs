namespace XSharp.Bosses.X1;

/// <summary>Per-slot animation clocks for the horn and trailing image.</summary>
[XSharp.Serialization.Serializable]
internal sealed class KuwangerChildren
{
    internal int Age { get; private set; }
    internal bool Visible { get; private set; }
    internal bool Sound { get; private set; }
    internal int OffsetX { get; private set; }

    // $83:AB58. The first call sets the selector, aims and tests contact.
    // Later calls read the previous end bit before advancing selector $16.
    internal bool AdvanceHorn(BoomerKuwangerControl body, int playerX, int playerY)
    {
        Sound = body.Health > 0 && body.HornAway && !body.HornCaught && Age == 15;
        if (Visible) Age = (Age + 1) & 15;
        body.AdvanceHorn(playerX, playerY);
        Visible = body.HornAway && !body.HornCaught;
        return Visible;
    }

    // $87:F3C0. One image alternates between two offsets. For the first
    // three ticks it occupies a slot without testing the owner's dash latch.
    internal bool AdvanceTrail(bool facingRight, bool active)
    {
        if (++Age < 4) return true;
        OffsetX = (facingRight ? -16 : 16) * (1 + (Age & 1));
        Visible = active;
        return active;
    }
}
