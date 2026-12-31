using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 opening shots use the ordinary basic pellet and the
/// partner's separate air slash. Both share the player's shot records.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3IntroShotControl
{
    // $3F:D4F1, group $50, selector 7. The last two cells suppress
    // contact. The old terminal flag retires before another owner copy.
    private static readonly int[] Delays = [3, 3, 3, 3, 7, 3, 3];
    private readonly X3BusterControl? pellet;
    private readonly SnesObjectSlot slot;
    private readonly Vector retained;
    private bool hit;
    private int cell, remaining;

    internal Vector? PendingImpact => pellet?.PendingLemonImpact;
    internal bool Saber => pellet == null;
    internal bool Alive { get; private set; } = true;
    internal int Routine => pellet?.OriginalState.Routine ?? (remaining == 0 ? 10 : hit ? 8 : 2);
    internal int Pose => pellet?.OriginalState.AnimationFrame ?? (7 + cell);
    internal int Palette => Saber ? 7 : 2;
    internal Vector Origin { get; private set; }
    internal Vector Speed => pellet?.Velocity ?? retained;
    internal bool Visible => Alive && Routine != 10;
    internal ushort? HitboxAddress => Saber
        ? cell >= 5 ? null : (ushort)(0xB84B + 4 * cell)
        : (ushort)0xB7FB;

    internal X3IntroShotControl(Vector origin, bool saber, SnesObjectSlot slot, Vector retained)
    {
        this.slot = slot;
        this.retained = retained;
        Origin = slot.ApplyFractions(origin);
        if (saber)
            remaining = Delays[0] - 1;
        else
        {
            pellet = new();
            pellet.Initialize(0, true, Origin);
        }
    }

    internal void Advance(X3IntroPartner partner, int cameraX, int cameraY)
    {
        if (!Alive) return;
        if (pellet != null)
        {
            pellet.Step(default, 0, cameraX, cameraY);
            Alive = pellet.Alive;
            Origin = pellet.Origin;
            return;
        }

        hit = false;
        if (remaining == 0)
        {
            Alive = false;
            return;
        }
        if (!partner.Active || cell == Delays.Length - 1 && remaining == 1)
        {
            remaining = 0;
            return;
        }
        if (--remaining == 0)
            remaining = Delays[++cell];
        Origin = slot.ApplyFractions(partner.Origin);
    }

    private Box Contact()
    {
        if (pellet != null) return pellet.Hitbox + Origin;
        // $06:B84B..B85E. The opening partner faces left.
        (int x, int y, int w, int h) = cell switch
        {
            0 => (22, -11, 12, 10),
            1 => (21, -5, 12, 10),
            2 => (-27, -20, 12, 16),
            3 => (-35, 2, 18, 15),
            _ => (-35, 11, 18, 7)
        };
        return new Box(Origin + (x, y), (-w, -h), (w, h));
    }

    // $07:C3A4..C3BA. The first overlapping record claims the receiver
    // on each visit. Its palette resets before the next movement.
    internal bool TryHit(Vector carrier)
    {
        if (!Visible || hit || !HitboxAddress.HasValue) return false;
        var receiver = new Box(carrier, (-16, -36), (16, 36));
        var shot = Contact();
        if (!X3BusterControl.Intersects(receiver, shot)) return false;
        hit = true;
        pellet?.Hit(false, X3BusterControl.ContactPoint(receiver, shot, Origin));
        return true;
    }
}
