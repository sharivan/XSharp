using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

internal enum HangedReploidHitZone : byte
{
    None, Support, Head, Body
}

[Flags]
internal enum HangedReploidEvents : byte
{
    None = 0, Explosion = 1, Fragments = 2, Shot = 4, Destroy = 8
}

/// <summary>Hanging, dismemberment, surviving head and three-hop cycle, $01:BE4F..C26F.</summary>
[Serializable]
internal sealed class HangedReploidMotion
{
    private int anchorX;
    private short horizontal, upward;
    private bool alerted;
    private HangedReploidHitZone pendingHit;
    internal HangedReploidEvents Events
    {
        get; private set;
    }
    internal Vector ExplosionOrigin
    {
        get; private set;
    }
    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal byte State
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal byte Hop
    {
        get; private set;
    }
    internal byte Wait { get; private set;
    }
    internal byte Health { get; private set; } = 1;
    internal int Age
    {
        get; private set;
    }
    internal Direction Facing { get; private set; } = Direction.LEFT;
    internal NativeSpriteAnimation Animation { get; } = new();
    // $01:C19E and $01:C26B keep the retiring head's nonzero step.
    // A severed support also leaves zero HP, but the live body starts at step zero.
    internal bool HeadCleanupPending => State == 4 && Step != 0 && Health == 0;
    internal bool Released => State == 4 && !HeadCleanupPending;
    internal bool HeadOnly => State == 8 || HeadCleanupPending;
    internal bool BodyOnly => State == 6 || BodyCleanupPending;

    // $01:BF1F schedules action four without clearing the link. $01:BF7E
    // and $01:C0A3 unlink on the next body visit. A surviving head keeps
    // its support until $01:C11A/$01:C126 or one of the head cleanup paths.
    internal bool HoldsSupport => State switch
    {
        2 or 6 => Step == 0,
        4 => Step == 0 && !HeadCleanupPending,
        8 => Step < 10,
        _ => false
    };

    // $01:C0DD switches to the death dispatcher with state 2 and leaves
    // step 2 intact. The live hanging controller uses state 2, step 0.
    private bool BodyCleanupPending => State == 2 && Step == 2;
    internal bool CleanupPending => BodyCleanupPending || HeadCleanupPending;

    internal static bool PollsHeadFirst(byte state, byte step) => state == 8 && step is 6 or 8;

    internal void QueueHit(HangedReploidHitZone zone)
    {
        if (zone == HangedReploidHitZone.None)
            return;
        // $01:C18A/$01:C1D8 precede the shared support test even if another
        // weapon reached the support earlier in the engine's entity order.
        if (pendingHit == HangedReploidHitZone.None ||
            (PollsHeadFirst(State, Step) ? zone == HangedReploidHitZone.Head : zone < pendingHit))
            pendingHit = zone;
    }

    internal HangedReploidMotion(Vector origin)
    {
        Origin = origin;
        anchorX = origin.X.Floor();
        Set(1);
    }

    internal void Release()
    {
        if (Released)
            return;
        State = 4;
        Step = 0;
        Set(2);
    }

    internal byte Advance(int playerX, Func<Vector, CollisionData> collisionAt, int gravity = 64,
        Action<Vector>? checkHangingShots = null, bool supportAvailable = true)
    {
        Age++;
        if (CleanupPending)
        {
            // $01:C291 scatters the torso. $01:C294 retires the head directly.
            // Both bypass the live controller and its animation tick.
            pendingHit = HangedReploidHitZone.None;
            Events = HangedReploidEvents.Destroy;
            if (BodyCleanupPending)
                Events |= HangedReploidEvents.Fragments;
            return 0;
        }
        Events = HangedReploidEvents.None;
        byte cue = 0;
        if (State == 0 && supportAvailable)
        {
            // $01:BE53 leaves a failed request in action zero but still
            // advances the pose. Only success restarts selector one.
            Set(1);
            State = 2;
        }
        else if (State == 2)
        {
            int index = (Animation.Flags & 127) / 2;
            int offset = index switch
            {
                0 => 1,
                1 => 0,
                2 => -1,
                _ => throw new InvalidOperationException("Invalid sway index.")
            };
            Origin = (anchorX + offset + (Origin.X - Origin.X.Floor()), Origin.Y);
            int distance = System.Math.Abs(playerX - Origin.X.Floor());
            if (distance < 16)
                Release();
            else if (distance < 64 && !alerted)
            {
                alerted = true;
                Set(2);
            }
            if (State == 2)
            {
                // $01:BE9A updates sway before $01:BEE4 tests the support.
                checkHangingShots?.Invoke(Origin);
                // $01:BE45 dispatches 6 to C08D and 8 to C0EE, in that order.
                if (pendingHit == HangedReploidHitZone.Support)
                {
                    // The hit leaves +27 at $80 until $01:BF83 restores eight HP.
                    Health = 0;
                    Release();
                }
                else if (pendingHit == HangedReploidHitZone.Head)
                {
                    State = 6;
                    Step = 0;
                    Health = 0;
                }
                else if (pendingHit == HangedReploidHitZone.Body)
                {
                    State = 8;
                    Step = 0;
                    Health = 0;
                }
            }
        }
        else if (State == 4)
        {
            switch (Step)
            {
                case 0:
                    horizontal = upward = 0;
                    Health = 8;
                    Step = 2;
                    break;
                case 2:
                    if ((Resolve(collisionAt) & Direction.DOWN) != 0)
                    {
                        horizontal = upward = 0;
                        Set(3);
                        Step = 4;
                    }
                    else
                        Move(gravity);
                    break;
                case 4:
                    if ((Animation.Flags & 128) != 0)
                        Step = 6;
                    break;
                case 6:
                    Facing = playerX >= Origin.X.Floor() ? Direction.RIGHT : Direction.LEFT;
                    horizontal = (short) (384 * Facing.GetHorizontalSignal());
                    upward = 512;
                    Hop = 0;
                    Set(4);
                    Step = 8;
                    break;
                case 8:
                    if ((Animation.Flags & 128) != 0)
                    {
                        cue = 8;
                        Step = 10;
                    }
                    break;
                case 10:
                    Move(gravity);
                    var contact = ResolveJump(collisionAt);
                    if ((contact & Direction.DOWN) != 0)
                    {
                        cue = 9;
                        Set(5);
                        Wait = Hop == 10 ? (byte) 120 : (byte) 0;
                        Step = 12;
                    }
                    else if (contact != Direction.NONE)
                        horizontal = 0;
                    break;
                case 12:
                    if ((Animation.Flags & 128) == 0)
                        break;
                    if (Wait != 0)
                    {
                        Wait--;
                        break;
                    }
                    if (Hop == 10)
                    {
                        Step = 6;
                        break;
                    }
                    Hop += 5;
                    horizontal = (short) ((Hop == 10 ? 768 : 384) * Facing.GetHorizontalSignal());
                    upward = (short) (Hop == 10 ? 896 : 512);
                    Set(4);
                    Step = 8;
                    break;
            }
        }
        else if (State == 8)
            AdvanceHead(playerX, collisionAt, gravity);
        else if (State == 6)
        {
            if (Step == 0)
            {
                Explode(Origin);
                Set(19);
                horizontal = upward = 0;
                Health = 1;
                Step = 2;
            }
            else
            {
                // $01:C0C8 checks the torso receiver before moving and probing the floor.
                bool hit = pendingHit == HangedReploidHitZone.Body;
                if (!hit)
                    Move(gravity);
                if (hit || (Resolve(collisionAt) & Direction.DOWN) != 0)
                {
                    Explode(Origin);
                    State = 2;
                }
            }
        }
        pendingHit = HangedReploidHitZone.None;
        var scripts = HangedReploid.Data.Art.OriginalAnimation;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
        return cue;
    }

    private void AdvanceHead(int playerX, Func<Vector, CollisionData> collisionAt, int gravity)
    {
        switch (Step)
        {
            case 0:
                Explode(Origin + (0, 12));
                horizontal = 0;
                Health = 1;
                Step = 2;
                break;
            case 2:
                Events |= HangedReploidEvents.Fragments;
                Set(7);
                Wait = 40;
                Step = 4;
                break;
            case 4:
                if ((Animation.Flags & 128) != 0)
                {
                    Set(6);
                    Step = 6;
                }
                break;
            case 6:
                if (pendingHit == HangedReploidHitZone.Head)
                {
                    DestroyHead();
                    break;
                }
                Facing = playerX > Origin.X.Floor() ? Direction.RIGHT : Direction.LEFT;
                if (System.Math.Abs(playerX - Origin.X.Floor()) < 48)
                {
                    Set(8);
                    Step = 8;
                }
                break;
            case 8:
                if (pendingHit == HangedReploidHitZone.Head)
                {
                    DestroyHead();
                    break;
                }
                if ((Animation.Flags & 128) != 0)
                {
                    Set(6);
                    Step = 6;
                }
                else if ((Animation.Flags & 64) != 0)
                    Events |= HangedReploidEvents.Shot;
                break;
            case 10:
                if ((Resolve(collisionAt, head: true) & Direction.DOWN) != 0)
                    Step = 12;
                else
                    Move(gravity);
                break;
            case 12:
                DestroyHead();
                break;
        }
        // The original polls these after the state handler, including setup updates.
        if (Step < 10 && pendingHit == HangedReploidHitZone.Support)
        {
            horizontal = upward = 0;
            Health = 0;
            Step = 10;
        }
        else if (pendingHit == HangedReploidHitZone.Head)
        {
            Health = 0;
            Step = 12;
        }
    }

    private void Explode(Vector origin)
    {
        Events |= HangedReploidEvents.Explosion;
        ExplosionOrigin = origin;
    }

    private void DestroyHead()
    {
        Explode(Origin);
        State = 4;
        Health = 0;
        // $01:C0F3 still runs. A hit consumed by the early poll cannot
        // trigger $01:C126 a second time and overwrite the retiring step.
        pendingHit = HangedReploidHitZone.None;
    }

    private void Move(int gravity)
    {
        upward = unchecked((short) (upward - gravity));
        Origin += Velocity;
    }

    // $01:C00C uses $06:C2FE (half extents 5,16 and inset 4).
    // $08:CE4C resolves the leading edge before $CD8D checks the
    // opposite axis. Keep the fractions when the integer part snaps.
    private Direction ResolveJump(Func<Vector, CollisionData> collisionAt)
    {
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var fraction = Origin - Origin.RoundToFloor();
        Direction contact = Direction.NONE;
        int edge = x + (horizontal > 0 ? 5 : -5);
        if (horizontal != 0 && (Solid(edge, y) || Solid(edge, y - 12) || Solid(edge, y + 12)))
        {
            x = (edge & ~15) + (horizontal > 0 ? -6 : 21);
            contact = horizontal > 0 ? Direction.RIGHT : Direction.LEFT;
        }
        int row = y + (upward > 0 ? -16 : 20);
        if (Solid(x, row) || Solid(x - 5, row) || Solid(x + 5, row))
        {
            y = (row & ~15) + (upward > 0 ? 32 : -17);
            contact |= upward > 0 ? Direction.UP : Direction.DOWN;
        }
        Origin = new Vector(x, y) + fraction;
        return contact;

        bool Solid(int px, int py) => collisionAt((px, py)).IsSolidBlock();
    }

    private Direction Resolve(Func<Vector, CollisionData> collisionAt, bool head = false)
    {
        // $06:C2FE: center (0,0), half-width 5, half-height 16.
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var fraction = Origin - Origin.RoundToFloor();
        Direction contact = Direction.NONE;
        // $08:CDE4/D14E adds the default four-pixel floor probe tolerance.
        int foot = y + (head ? -4 : 20);
        if (upward <= 0 && (Solid(x - 5, foot) || Solid(x, foot) || Solid(x + 5, foot)))
        {
            y = (foot & ~15) + (head ? 7 : -17);
            contact |= Direction.DOWN;
        }
        int sign = horizontal > 0 ? 1 : -1;
        int edge = x + sign * 5;
        if (horizontal != 0 && (Solid(edge, y - 14) || Solid(edge, y) || Solid(edge, y + 14)))
        {
            x = (edge & ~15) + (sign < 0 ? 16 : -1) - sign * 5;
            contact |= sign < 0 ? Direction.LEFT : Direction.RIGHT;
        }
        Origin = new Vector(x, y) + fraction;
        return contact;
        bool Solid(int px, int py) => collisionAt((px, py)).IsSolidBlock();
    }

    private void Set(int selector)
    {
        var scripts = HangedReploid.Data.Art.OriginalAnimation;
        Animation.Set(scripts.Table, selector, scripts.Read);
    }
}
