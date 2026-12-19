using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal readonly record struct CrusherTerrainQuery(bool Head, Vector Previous, Vector Moved, short Upward, byte Airborne);

/// <summary>X1 body82:9682 and hostile-pool09 at82:859B. Shared state replaces
/// native slot pointers; body and head retain separate updates, HP and animations.
/// Terrain edits, allocation and source sound/effect calls are explicit services.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CrusherMotion
{
    internal Vector BodyOrigin
    {
        get; private set;
    }
    internal Vector HeadOrigin
    {
        get; private set;
    }
    internal ushort AnchorX
    {
        get;
    }
    internal Direction Facing { get; private set; } = Direction.LEFT;
    internal byte BodyPhase
    {
        get; private set;
    }
    internal byte BodyStep
    {
        get; private set;
    }
    internal byte HeadPhase
    {
        get; private set;
    }
    internal byte HeadStep
    {
        get; private set;
    }
    internal short BodyHorizontal
    {
        get; private set;
    }
    internal short BodyUpward
    {
        get; private set;
    }
    internal short HeadHorizontal
    {
        get; private set;
    }
    internal short HeadUpward
    {
        get; private set;
    }
    internal byte BodyHealth { get; private set; } = 4;
    internal byte HeadHealth { get; private set; } = 4;
    internal bool BodyAlive { get; private set; } = true;
    internal bool HeadAlive { get; private set; } = true;
    internal bool ChainsPresent
    {
        get; private set;
    }
    internal Vector[] ChainOrigins { get; } = new Vector[7];
    internal bool[] ChainExploding { get; } = new bool[7];
    internal NativeSpriteAnimation BodyAnimation { get; } = new();
    internal NativeSpriteAnimation HeadAnimation { get; } = new();
    private byte bodyClock, headClock, headFlight, headLandings, headCleanup;
    private byte bodyAirborne;
    private sbyte headFlightClock;
    private short bodySignal, shake;
    private ushort launchY;
    private bool initialRight, bodyEntered, headEntered, headInitialized, headWasKilled, bodyWasKilled, detached;

    internal CrusherMotion(Vector origin, bool initialRight = false, Vector? headSlot = null)
    {
        BodyOrigin = origin;
        HeadOrigin = headSlot ?? origin;
        FollowBody();
        AnchorX = unchecked((ushort) origin.X.Floor());
        this.initialRight = initialRight;
        Set(BodyAnimation, 1);
        Set(HeadAnimation, 11);
    }
    // $82:85B4 leaves both speed words untouched. The drill and detached
    // fall reset them independently when they take over movement.
    internal void RestoreHeadVelocity(short horizontal, short upward)
    {
        HeadHorizontal = horizontal;
        HeadUpward = upward;
    }

    internal void BodyHit(byte health)
    {
        BodyHealth = health;
        if (health != 0 || bodyWasKilled)
            return;
        bodyWasKilled = true;
        BodyPhase = 6;
        detached = true;
        if (HeadHealth != 0)
        {
            HeadPhase = 8;
            HeadStep = 0;
            headEntered = false;
        }
    }
    internal void HeadHit(byte health)
    {
        HeadHealth = health;
        if (health != 0 || headWasKilled)
            return;
        if (HeadPhase == 8)
        {
            HeadHealth = 48;
            return;
        } // Native active detached head writes B0 (HP48 + hit marker).
        headWasKilled = true;
        if (HeadPhase == 4 && ChainsPresent)
        {
            HeadStep = 14;
            headCleanup = 0;
            BodyPhase = 4;
            BodyStep = 8;
            bodySignal = 8;
        }
        else
        {
            HeadPhase = 6;
            HeadStep = 0;
            headEntered = false;
            BodyPhase = 6;
        }
    }
    internal bool HeadInitialized => headInitialized;
    internal bool Patrolling => BodyPhase == 0 && bodyEntered && HeadPhase == 0 && headEntered;
    internal bool Retiring { get; private set; }

    // $82:9710 checks $82:806E before dispatching the body. Both pools
    // retain their last pose until their next dispatch releases the slots.
    internal void CheckViewport(int left, int top, int width, int height)
    {
        int x = BodyOrigin.X.Floor() - left, y = BodyOrigin.Y.Floor() - top;
        if (x < -64 || x >= width + 64 || y < -64 || y >= height + 64)
            Retiring = true;
    }

    internal void Despawn()
    {
        BodyAlive = HeadAlive = ChainsPresent = false;
    }

    internal void AdvanceBody(Func<CrusherTerrainQuery, X1TerrainResult> terrain, Func<Vector, byte> tile,
        Action<Vector, int> effect, Func<Vector, bool> burst, bool shakeTick = true)
    {
        if (!BodyAlive || Retiring)
            return;
        switch (BodyPhase)
        {
            case 0:
                if (!bodyEntered)
                {
                    bodyEntered = true;
                    HeadPhase = 0;
                    HeadStep = 0;
                    headEntered = false;
                    BodyHorizontal = initialRight ? (short) 192 : (short) -192;
                    bodyClock = 32;
                    Set(BodyAnimation, 1);
                    return;
                }
                short distance = unchecked((short) (BodyOrigin.X.Floor() - AnchorX));
                if (System.Math.Abs((int) distance) >= 64)
                {
                    BodyHorizontal = distance < 0 ? (short) 192 : (short) -192;
                    Facing = distance < 0 ? Direction.RIGHT : Direction.LEFT;
                }
                var before = BodyOrigin;
                BodyOrigin = Add(BodyOrigin, BodyHorizontal, 0);
                var contact = terrain(new(false, before, BodyOrigin, BodyUpward, bodyAirborne));
                BodyOrigin = contact.Origin;
                bodyAirborne = contact.Airborne;
                if ((contact.Contact & 3) != 0)
                {
                    BodyHorizontal = unchecked((short) -BodyHorizontal);
                    Flip();
                }
                if (bodyClock != 0)
                    bodyClock--;
                else if ((BodyOrigin.X.Floor() & 15) == 0)
                {
                    if (FindDiggable(tile))
                    {
                        BodyPhase = 2;
                        BodyStep = 0;
                        bodyEntered = false;
                        return;
                    }
                    bodyClock = 30;
                }
                Animate(BodyAnimation);
                FollowBody();
                return;
            case 2:
                if (!bodyEntered)
                {
                    bodyEntered = true;
                    HeadPhase = 2;
                    HeadStep = 0;
                    headEntered = false;
                    Set(BodyAnimation, 2);
                    return;
                }
                if ((BodyAnimation.Flags & 128) != 0)
                {
                    BodyPhase = 4;
                    BodyStep = 0;
                    HeadPhase = 4;
                    HeadStep = 0;
                    headEntered = false;
                    shake = 2;
                }
                Animate(BodyAnimation);
                FollowBody();
                return;
            case 4:
                switch (BodyStep)
                {
                    case 0:
                        BodyStep = 2;
                        launchY = unchecked((ushort) BodyOrigin.Y.Floor());
                        bodyClock = 8;
                        Set(BodyAnimation, 12);
                        return;
                    case 2:
                        if (--bodyClock == 0)
                        {
                            BodyStep = 4;
                            bodySignal = 0;
                            shake = 0;
                            burst(BodyOrigin.RoundToFloor());
                            return;
                        }
                        // Source 0B9C parity is supplied by the host's simulation clock.
                        if (shakeTick)
                        {
                            BodyOrigin = BodyOrigin + (shake, 0);
                            shake = unchecked((short) -shake);
                        }
                        Animate(BodyAnimation);
                        FollowBody();
                        return;
                    case 4:
                        if (bodySignal < 0)
                        {
                            BodyStep = 10;
                            BodyHorizontal = 0;
                            BodyUpward = -512;
                            return;
                        }
                        if (bodySignal > 0)
                        {
                            BodyStep = 6;
                            BodyUpward = 256;
                        }
                        Animate(BodyAnimation);
                        return;
                    case 6:
                        BodyOrigin = Add(BodyOrigin, 0, BodyUpward);
                        if (launchY >= unchecked((ushort) BodyOrigin.Y.Floor()))
                            BodyStep = 8;
                        Animate(BodyAnimation);
                        return;
                    case 8:
                        if (bodySignal == 0)
                        {
                            BodyPhase = 0;
                            BodyStep = 0;
                            bodyEntered = false;
                        }
                        Animate(BodyAnimation);
                        return;
                    case 10:
                        BodyUpward = unchecked((short) (BodyUpward + 64));
                        BodyOrigin = Add(BodyOrigin, BodyHorizontal, BodyUpward);
                        if (unchecked((sbyte) (BodyUpward >> 8)) >= 2)
                        {
                            BodyStep = 4;
                            bodySignal = 0;
                        }
                        Animate(BodyAnimation);
                        return;
                }
                break;
            case 6:
                // Main body death is delayed until its own dispatch, then explosion23, drop3, removal.
                effect(BodyOrigin, 3);
                BodyAlive = false;
                return;
        }
        throw new InvalidOperationException("Invalid Crusher body dispatch.");
    }

    internal void AdvanceHead(Func<CrusherTerrainQuery, X1TerrainResult> terrain, Func<Vector, byte> tile,
        Func<ushort> random, Func<bool> allocateChains, Action<Vector> breakTerrain, Action<Vector, int> effect, bool visible = true,
        Action drillImpact = null)
    {
        if (Retiring)
        {
            Despawn();
            return;
        }
        if (!HeadAlive)
            return;
        if (!headInitialized)
        {
            // $82:85C4 copies the staged palette byte to both $18 and
            // $2F. Before the first drill it also disables grounded padding.
            headFlightClock = 0x60;
            headInitialized = true;
            return;
        }
        switch (HeadPhase)
        {
            case 0:
                if (!headEntered)
                {
                    headEntered = true;
                    Set(HeadAnimation, 11);
                }
                return;
            case 2:
                if (!headEntered)
                {
                    headEntered = true;
                    Set(HeadAnimation, 11);
                }
                Animate(HeadAnimation);
                return;
            case 6:
                // $82:867B calls the explosion directly and schedules removal.
                effect(HeadOrigin, 0);
                HeadAlive = ChainsPresent = false;
                return;
            case 8:
                // $82:8686 has a separate three-entry table. There is no
                // preparation delay, link allocation, rebound or carrier pull.
                switch (HeadStep)
                {
                    case 0:
                        HeadHorizontal = HeadUpward = 0;
                        Set(HeadAnimation, 4);
                        HeadStep = ChainsPresent ? (byte)2 : (byte)4;
                        headClock = 2;
                        headCleanup = 0;
                        return;
                    case 2:
                        if (--headClock == 0)
                        {
                            headClock = 2;
                            ChainExploding[headCleanup++] = true;
                            if (headCleanup == 7)
                                HeadStep = 4;
                        }
                        return;
                    case 4:
                        // $82:86D5 tests the previous visibility flag before gravity.
                        if (visible)
                        {
                            MoveHead(terrain, false);
                            if ((lastHeadContact & 4) == 0)
                                return;
                            effect(HeadOrigin, 0);
                            HeadHealth = 0;
                            BreakGround();
                        }
                        HeadAlive = ChainsPresent = false;
                        return;
                    default:
                        throw new InvalidOperationException("Invalid detached Crusher dispatch.");
                }
            case 4:
                Drill();
                return;
            default:
                throw new InvalidOperationException("Invalid Crusher head dispatch.");
        }
        void Drill()
        {
            switch (HeadStep)
            {
                case 0:
                    HeadHorizontal = HeadUpward = 0;
                    Set(HeadAnimation, 4);
                    HeadStep = 2;
                    headClock = 30;
                    return;
                case 2:
                    if (--headClock != 0)
                    {
                        Animate(HeadAnimation);
                        return;
                    }
                    HeadStep = 4;
                    headEntered = true;
                    headFlightClock = 24;
                    headLandings = 0;
                    headFlight = 0;
                    Set(HeadAnimation, 4);
                    ChainsPresent = allocateChains();
                    Array.Clear(ChainExploding);
                    if (!ChainsPresent)
                    {
                        HeadPhase = HeadStep = BodyPhase = BodyStep = 0;
                        headEntered = bodyEntered = false;
                        return;
                    }
                    // $82:875F allocates the links and ends this tick.
                    PositionChains();
                    return;
                case 4:
                    MoveHead(terrain, true);
                    if ((lastHeadContact & 4) != 0)
                    {
                        HeadStep = 6;
                        drillImpact?.Invoke();
                        headClock = 16;
                        BreakGround();
                    }
                    PositionChains();
                    return;
                case 6:
                    if (--headClock == 0)
                    {
                        EndLanding();
                        PositionChains();
                        return;
                    }
                    MoveHead(terrain, true);
                    if ((lastHeadContact & 4) != 0)
                    {
                        headLandings++;
                        if (headLandings >= 3 || (random() & 15) < Read(0x86C10A + headLandings))
                        {
                            EndLanding();
                            PositionChains();
                            return;
                        }
                        HeadStep = 4;
                        headEntered = true;
                        headClock = 0;
                        return;
                    }
                    PositionChains();
                    return;
                case 8:
                    if (--headClock == 0)
                    {
                        HeadStep = 10;
                        HeadUpward = 512;
                        bodySignal = 1;
                    }
                    return;
                case 10:
                    HeadOrigin = Add(HeadOrigin, 0, HeadUpward);
                    if (unchecked((ushort) HeadOrigin.Y.Floor()) < unchecked((ushort) BodyOrigin.Y.Floor()))
                    {
                        bodySignal--;
                        HeadStep = 12;
                        ChainsPresent = false;
                        return;
                    }
                    PositionChains();
                    return;
                case 12:
                    HeadOrigin = (HeadOrigin.X, (FixedSingle) (BodyOrigin.Y.Floor() - 1) + (HeadOrigin.Y - HeadOrigin.Y.Floor()));
                    return;
                case 14:
                    if (headCleanup == 0)
                    {
                        effect(HeadOrigin, 0);
                        headCleanup = 1;
                        headClock = 2;
                        return;
                    }
                    if (headCleanup <= 7)
                    {
                        if (--headClock != 0)
                            return;
                        headClock = 2;
                        ChainExploding[7 - headCleanup] = true;
                        headCleanup++;
                        if (headCleanup == 8)
                        {
                            if (!detached)
                                BodyPhase = 6;
                            headClock = 30;
                        }
                        return;
                    }
                    if (--headClock == 0)
                    {
                        HeadAlive = false;
                        ChainsPresent = false;
                    }
                    return;
                default:
                    throw new InvalidOperationException("Invalid Crusher head phase.");
            }
        }
        void EndLanding()
        {
            HeadStep = 8;
            headClock = 30;
            if (headFlight != 0)
                bodySignal--;
        }
        void BreakGround()
        {
            // 82:89B2 invokes terrain writes/effects only for masked solid types.
            bool sound = false;
            // $1F holds tile replacement flags only. $82:8AA9 clears it before motion.
            foreach (int dx in new[] { 8, -8 })
            {
                Vector point = HeadOrigin.RoundToFloor() + (dx, 24);
                byte code = tile(point);
                if (code < 52)
                    continue;
                if (!sound)
                {
                    breakTerrain(HeadOrigin);
                    sound = true;
                }
            }
        }
    }
    private byte lastHeadContact;
    private void MoveHead(Func<CrusherTerrainQuery, X1TerrainResult> terrain, bool active)
    {
        var previous = HeadOrigin;
        HeadUpward = unchecked((short) (HeadUpward - 64));
        HeadOrigin = Add(HeadOrigin, HeadHorizontal, HeadUpward);
        if (active)
        {
            // $82:8780 skips the decrement on a negative timer. $82:87B7
            // continues decrementing after transferring motion to the carrier.
            bool pulling = headFlightClock < 0;
            if (pulling)
                BodyOrigin = Add(BodyOrigin, 0, HeadUpward);
            if ((!pulling || HeadStep == 6) && --headFlightClock == 0)
            {
                headFlightClock = -1;
                headFlight++;
                HeadUpward = 0;
            }
        }
        var result = terrain(new(true, previous, HeadOrigin, HeadUpward, unchecked((byte) headFlightClock)));
        HeadOrigin = result.Origin;
        // $2F doubles as the terrain airborne byte. Landing clears it.
        headFlightClock = unchecked((sbyte)result.Airborne);
        lastHeadContact = result.Contact;
    }
    private bool FindDiggable(Func<Vector, byte> tile)
    {
        // $82:993C returns immediately if the left scan fails. $82:994F
        // restores the carrier's Y before the right scan starts.
        var origin = BodyOrigin.RoundToFloor();
        return Scan(-8) && Scan(8);

        bool Scan(int dx)
        {
            for (int i = 0; i < 16; i++)
            {
                byte value = tile(origin + (dx, 16 * i));
                if (value is 53 or 59)
                    return true;
                if (value == 52 || value is > 0 and < 13)
                    return false;
            }
            return false;
        }
    }
    private void FollowBody()
    {
        if (HeadAlive)
            HeadOrigin = BodyOrigin.RoundToFloor() + (HeadOrigin - HeadOrigin.RoundToFloor());
    }
    private void PositionChains()
    {
        if (!ChainsPresent)
            return;
        int head = HeadOrigin.Y.Floor(), body = BodyOrigin.Y.Floor();
        int[] y = new int[7];
        y[3] = (head + body) >> 1;
        y[5] = (head + y[3]) >> 1;
        y[6] = (head + y[5]) >> 1;
        y[4] = (y[3] + y[5]) >> 1;
        y[1] = (y[3] + body) >> 1;
        y[0] = (y[1] + body) >> 1;
        y[2] = (y[1] + y[3]) >> 1;
        for (int i = 0; i < 7; i++)
            ChainOrigins[i] = (HeadOrigin.X.Floor(), y[i]);
    }
    private void Flip()
    {
        Facing = Facing.Oposite();
    }

    private static int Read(int address)
    {
        return Crusher.Data.Art.OriginalAnimation.Read(address, true);
    }

    private static void Set(NativeSpriteAnimation animation, int selector)
    {
        var d = Crusher.Data.Art.OriginalAnimation;
        animation.Set(d.Table, selector, d.Read);
    }
    private static void Animate(NativeSpriteAnimation animation)
    {
        var d = Crusher.Data.Art.OriginalAnimation;
        animation.Advance(d.Table & 0xFF0000, d.Read);
    }
    private static Vector Add(Vector origin, short dx, short upward)
    {
        return (FixedSingle.FromRawValue(unchecked(((origin.X.RawValue >> 8) + dx) << 8)), FixedSingle.FromRawValue(unchecked(((origin.Y.RawValue >> 8) - upward) << 8)));
    }
}
