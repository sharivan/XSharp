using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// X1 $81:D551. Slot 11 drives the wheels, slot 12 displays the upper body.
[XSharp.Serialization.Serializable]
internal sealed partial class RoadAttackerMotion
{
    internal Vector Origin;
    internal int Phase = 2, Step, HP = 5, Cooldown = 100;
    internal short Horizontal, Upward;
    internal bool Right;
    internal NativeSpriteAnimation Wheels = new(), Body = new();
    private bool nextRight, entered, accelerating;
    private int timer, inhibit, hurt, previousPhase;
    internal int ShakeRemaining => hurt;
    internal int? ShakeReturnPhase => previousPhase == 0 ? null : previousPhase;
    private int compression, target, springClock, impulse;
    private bool passenger;
    internal bool CarryingPlayer => passenger;
    internal int BodyOffset, Destruction;
    // $81:DD90 / $81:DDA8 replace the shell box on the first update of
    // each chassis state. Keep the previous box on the transition frame.
    private int deckPhase;
    internal bool HasShellDamageBox => deckPhase is 4 or 6;
    internal Vector ShellOrigin => Origin.RoundToFloor() + (0, BodyOffset);

    // $86:C92B..C936. The original resolves contact one pixel inside the
    // upper edge. XSharp uses touching edges for a supported sprite.
    internal Box Deck => deckPhase switch
    {
        4 => new(-28, BodyOffset - 5, 56, 15),
        6 => new(-28, BodyOffset - 3, 56, 13),
        _ => new(-29, BodyOffset - 8, 58, 17)
    };

    internal static bool OnDeck(Box feet, Box support) =>
        feet.Right > support.Left && feet.Left < support.Right && feet.Bottom == support.Top;

    private byte airborne = 255, below, side;
    private static readonly int[] Shake = [1, -2, 2, -2];
    private static readonly int[] Delay = [70,90,90,100,90,90,100,70,90,100,70,90,100,90,90,70];
    private static Common.OriginalAnimationMetadata Art => RoadAttacker.Data.Art.OriginalAnimation;

    // $81:DA96 and $81:DAC8 sample integer coordinates of the carrier
    // but preserve the car slot's fractional bytes on both axes.
    internal bool InDelivery => Phase is 12 or 14;
    internal int DeliveryTick { get; private set; }

    private static ReadOnlySpan<sbyte> LaunchX =>
        [-1, -1, -1, -2, -2, -3, -3, -4, -4, -5, -5, -6, -7, -8, -9, -9, -10,
         -11, -12, -13, -14, -15, -16, -18, -19, -20, -21, -23, -24, -26, -27, -28, -30, -32];

    internal void AdvanceDelivery(Vector carrier)
    {
        if (!InDelivery)
            throw new InvalidOperationException("Car is not attached to a carrier.");
        var fraction = Origin - Origin.RoundToFloor();
        var anchor = carrier.RoundToFloor() + fraction;
        if (Phase == 12)
        {
            int y = DeliveryTick switch
            {
                < 47 => DeliveryTick - 23,
                < 63 => 24 + 4 * ((DeliveryTick - 47) / 4),
                _ => 40
            };
            Origin = anchor + (0, y - 20);
            if (++DeliveryTick == 68)
            {
                Phase = 14;
                DeliveryTick = 0;
                Set(Wheels, 7);
            }
            return;
        }

        Origin = anchor + (LaunchX[DeliveryTick], 20);
        Tick(Wheels);
        Tick(Body);
        if (++DeliveryTick == LaunchX.Length)
        {
            Phase = 2;
            Horizontal = -570;
            Change(0);
        }
    }

    internal RoadAttackerMotion(Vector origin, bool delivered = false)
    {
        Origin = origin;
        if (delivered)
            Phase = 12;
        Set(Wheels, 6);
        Set(Body, 3);
    }

    private static void Set(NativeSpriteAnimation animation, int selector) =>
        animation.Set(Art.Table, selector, Art.Read);
    private static void Tick(NativeSpriteAnimation animation) =>
        animation.Advance(Art.Table & 0xff0000, Art.Read);

    internal void Hit(int remaining)
    {
        HP = remaining;
        if (HP <= 0)
        {
            // $81:D57C restores the interrupted phase before the shell
            // checks contact. Its normal zero-HP transition runs next.
            if (hurt != 0)
            {
                Phase = previousPhase;
                hurt = 0;
            }
            return;
        }
        if (Phase >= 8 && Phase != 10)
            return;
        if (Phase != 10)
            previousPhase = Phase;
        Phase = 10;
        hurt = 4;
    }

    private void Change(int step)
    {
        Step = step;
        entered = false;
    }

    private byte Move(Func<Vector, byte> tile, bool fall = false)
    {
        if (fall)
            Upward -= 48;
        Vector moved = Origin + new Vector(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
        var result = X1EnemyTerrain.Resolve(moved, (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
            Upward, (byte)(fall ? 48 : 0), airborne, Right, new(0, -4, 30, 16, 15),
            p => tile((p.X, p.Y)), below, side);
        Origin = result.Origin;
        airborne = result.Airborne;
        below = result.Below;
        side = result.Side;
        if (Upward < -2048)
            Upward = -2048;
        return result.Contact;
    }

    private void Obstacle(Func<Vector, byte> tile)
    {
        int distance = Right ? 32 : -32;
        byte far = tile(Origin + (distance * 2, 0)), near = tile(Origin + (distance, 0));
        if (far >= 52 ? near is 0 or >= 13 : near >= 52)
        {
            Change(6);
            inhibit = 60;
        }
    }

    private void Drive(Func<Vector, byte> tile)
    {
        int sign = Right ? 1 : -1;
        if (accelerating)
            Horizontal += (short)(sign * 16);
        byte flags = Move(tile);
        if (Horizontal * sign > 512)
        {
            Horizontal = (short)(sign * 512);
            accelerating = false;
        }
        if ((flags & 4) == 0)
        {
            airborne = 255;
            Change(0);
        }
    }

    internal void Advance(int playerX, bool riding, Func<Vector, byte> tile, Func<int> fire)
    {
        // Without a shell contact pass, $2C keeps its previous value.
        if (Phase == 10)
            riding = passenger;
        if (riding && !passenger)
            impulse = 2;
        passenger = riding;
        StepSuspension();
        if (Phase == 10)
        {
            Origin += (Shake[--hurt], 0);
            if (hurt == 0)
                Phase = previousPhase;
            return;
        }
        if (Phase == 8)
        {
            if (++Destruction == 1)
            {
                Set(Wheels, 17);
                Set(Body, 17);
                Step = 1;
                Cooldown = 3;
            }
            if (Destruction % 5 == 0)
                Cooldown--;
            return;
        }
        if (Phase == 2)
            Pursue(playerX, tile, fire);
        else
            Coast(riding, tile);
        if (HP == 0)
        {
            Phase += 2;
            Change(0);
        }
    }

    // $81:DDE0. Compression takes one tick per pixel, rebound takes three.
    private void StepSuspension()
    {
        if (impulse != 0)
        {
            target = impulse;
            impulse = 0;
            springClock = 1;
        }
        if (target != compression && --springClock == 0)
        {
            compression += System.Math.Sign(target - compression);
            if (compression == target)
                target = 0;
            springClock = target == 0 ? 3 : 1;
        }
        BodyOffset = compression + (passenger ? 1 : 0);
    }

    private void Land()
    {
        impulse = 4;
        StepSuspension();
    }

    private void Pursue(int playerX, Func<Vector, byte> tile, Func<int> fire)
    {
        bool first = !entered;
        entered = true;
        switch (Step)
        {
            case 0:
                if (first)
                    Set(Body, 3);
                if ((Move(tile, true) & 4) != 0)
                {
                    Change(2);
                    Upward = airborne = 0;
                    Land();
                }
                Tick(Wheels);
                break;
            case 2:
                if (first)
                {
                    Right = nextRight;
                    accelerating = true;
                    Set(Wheels, 7);
                    Set(Body, 3);
                }
                Drive(tile);
                if ((inhibit == 0 || --inhibit == 0) && (playerX >= Origin.X.Floor()) != Right && Step != 0)
                    Change(4);
                if (Step != 0)
                    Obstacle(tile);
                Tick(Wheels);
                if (--Cooldown == 0)
                {
                    int random = fire();
                    Cooldown = random < 0 ? 1 : Delay[random & 15] + 1;
                    if (random >= 0)
                        Set(Body, 5);
                }
                break;
            case 4:
                if (first)
                {
                    timer = 32;
                    Set(Body, 4);
                }
                if (--timer == 0)
                    Change((playerX >= Origin.X.Floor()) != Right ? 6 : 2);
                Obstacle(tile);
                Drive(tile);
                Tick(Wheels);
                break;
            case 6:
                if (first)
                {
                    timer = 20;
                    Set(Wheels, 17);
                    Set(Body, 16);
                }
                Horizontal += (short)(Right ? -16 : 16);
                Move(tile);
                if (--timer == 0)
                {
                    Change(2);
                    nextRight = !Right;
                }
                break;
        }
        Tick(Body);
    }

    private void Coast(bool riding, Func<Vector, byte> tile)
    {
        int sign = Right ? 1 : -1;
        if (Step == 0)
        {
            deckPhase = Phase;
            HP = Phase == 4 ? 4 : 3;
            timer = 255;
            Set(Body, Phase == 4 ? 1 : 2);
            Set(Wheels, Phase == 4 ? 7 : 6);
            if (Phase == 4)
                Change(System.Math.Abs((int)Horizontal) switch { < 384 => 2, > 384 => 4, _ => 6 });
            else
            {
                Horizontal = 0;
                Change((Move(tile) & 4) != 0 ? 2 : 4);
            }
        }
        else if (Phase == 4)
        {
            if (Step == 8)
            {
                if ((Move(tile, true) & 4) != 0)
                {
                    Horizontal = (short)(sign * 256);
                    Upward = airborne = 0;
                    Land();
                    Change(6);
                }
            }
            else
            {
                Horizontal += (short)(sign * (Step == 2 ? 16 : Step == 4 ? -16 : 0));
                byte flags = Move(tile);
                if (Step == 2 && Horizontal * sign >= 384 || Step == 4 && Horizontal * sign < 384)
                {
                    Horizontal = (short)(sign * 384);
                    Change(6);
                }
                if ((flags & 4) == 0)
                {
                    airborne = 255;
                    Change(8);
                }
                if ((flags & 3) != 0)
                    HP = 0;
            }
            Tick(Wheels);
        }
        else if ((Move(tile, Step == 4) & 4) == 0)
            Change(4);
        else
        {
            Upward = 0;
            Change(2);
        }
        Tick(Body);
        if (riding)
            timer = 255;
        else if (--timer == 0)
            HP = 0;
    }
}
