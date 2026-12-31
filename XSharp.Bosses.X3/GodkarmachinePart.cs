using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

internal enum FusionPart { Bit, Byte, Cannon, Hook, Fist }

public sealed class GodkarmachinePart : Enemy
{
    private EntityReference<Godkarmachine> owner;
    private NativeSpriteAnimation animation = new();
    private FusionPart part;
    private int selector = -1, timer;
    // $07:8CCD and $8D46 initialize the mouth latch independently.
    [XSharp.Serialization.NamedSnapshotOnly] private byte lastMouth;
    private Vector carrier;
    private long initialized;
    // The two $43 slots are ahead of $5D. The palm signals the punch
    // on its wall visit and sees the fist's release on the next pass.
    public override int ControllerPriority => part switch
    {
        FusionPart.Hook => -2,
        FusionPart.Fist => -1,
        _ => base.ControllerPriority
    };
    internal bool Throwing { get; private set; }
    // The lower officer slot wins ties in queue 4. Bit changes to
    // queue 2 on the first step toward Bite ($07:8D28).
    protected override byte? OriginalObjectQueue => part switch
    {
        FusionPart.Bit when owner?.Target?.Control.Convergence > 0 => 2,
        FusionPart.Bit or FusionPart.Byte => 4,
        _ => base.OriginalObjectQueue
    };
    protected override int? ObjectSubmissionIndex => part <= FusionPart.Byte ? (int)part : null;
    public bool Ready { get; private set; }
    public bool Returning { get; private set; }
    public override bool OwnsWeaponCollisionPass => true;

    [Precache]
    internal static void Precache() { }

    internal static EntityReference<GodkarmachinePart>? Attach(Godkarmachine body, FusionPart part)
    {
        if (!Engine.Entities.TryCreate<GodkarmachinePart>(out var reference)) return null;
        var child = reference.Target;
        child.owner = Engine.Entities.GetReferenceTo(body);
        child.part = part;
        child.SpriteSheetName = part switch
        {
            FusionPart.Bit => Godkarmachine.Bit,
            FusionPart.Byte => Godkarmachine.Byte,
            FusionPart.Cannon => Godkarmachine.ShotSheet,
            _ => Godkarmachine.Sheet
        };
        child.PaletteName = child.SpriteSheetName == Godkarmachine.Sheet ? Godkarmachine.Sheet : null;
        child.Origin = body.Origin + (part switch
        {
            FusionPart.Hook => new Vector(-16, 3),
            FusionPart.Fist => new Vector(-28, 5),
            _ => Vector.NULL_VECTOR
        });
        child.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Visible = Animating = false;
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(127);
        lastMouth = 24;
        if (part is FusionPart.Hook or FusionPart.Fist)
        {
            initialized = Engine.FrameCounter;
            timer = part == FusionPart.Hook ? 40 : 64;
            var retained = part == FusionPart.Hook ? owner?.Target?.PalmSlotY : owner?.Target?.FistSlotY;
            Velocity = new(FixedSingle.FromSubpixels(-64), retained ?? FixedSingle.ZERO);
            Select(part == FusionPart.Hook ? 15 : 21);
        }
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => part is FusionPart.Hook or FusionPart.Fist
        ? new(-6, -4, 12, 8) : new(-10, -8, 20, 16);
    protected override Box GetCollisionBox() => GetHitbox();

    private void Select(int next)
    {
        if (selector == next) return;
        selector = next;
        animation.Set(part <= FusionPart.Byte ? Godkarmachine.Intro : GodkarmachineControl.Scripts, next, Godkarmachine.Read);
    }

    // Only the speaker changes mouth poses. $07:8CDE and $8D52
    // examine $1F50/$1F51, not simply whether a window is open.
    internal void PresentOfficer(Godkarmachine body, bool speaking, byte mouth)
    {
        if (MarkedToRemove) return;
        var c = body.Control;
        if (c.Phase >= FusionPhase.Reveal) { Kill(); return; }
        bool isBit = part == FusionPart.Bit;
        if (isBit && c.Phase == FusionPhase.Merge && c.Timer == 1) RefreshObjectOrder();
        int x = isBit ? 160 + c.Convergence : 208 - c.Convergence;
        PlaceWithoutCollision(body.Room + (x, c.ArrivalY));
        string row = isBit ? Godkarmachine.Bit : Godkarmachine.Byte;
        if (c.Phase == FusionPhase.Merge && c.Timer > 0)
        {
            // $02:E016 increments each 5-bit channel independently, saturating at 31.
            PaletteName = row + ".Merge";
            System.Span<Color> colors = stackalloc Color[16];
            Engine.GetPaletteByName(row).CopyColors(colors);
            for (int i = 1; i < colors.Length; i++)
            {
                var color = colors[i];
                colors[i] = new Color(Raise(color.R), Raise(color.G), Raise(color.B), color.A);
            }
            Palette.SetColors(0, colors);
            byte Raise(byte value) => (byte)System.Math.Min(248, value + c.Timer * 8);
        }
        else if (c.Phase != FusionPhase.Flash)
            PaletteName = row;

        int idle = isBit ? 3 : 5;
        if (selector == -1) Select(idle);
        // $07:8D05/$8D7E tick the eligible speaker even on a new
        // script's setup visit. The other officer holds the last pose.
        if (speaking)
        {
            if (mouth != lastMouth)
            {
                Select(lastMouth == 0 ? idle : idle + 1);
                lastMouth = mouth;
            }
            animation.Advance(0x3F0000, Godkarmachine.Read);
        }
        Visible = X3WeaponArea.Contains(Origin, Engine.Camera);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, Exploding: false, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        var c = body.Control;
        switch (part)
        {
            case FusionPart.Bit:
            case FusionPart.Byte:
                return; // Presented together by the owner.
            case FusionPart.Cannon:
                PlaceWithoutCollision(body.Origin);
                if (c.Phase == FusionPhase.Close)
                {
                    if (selector == 8 && (animation.Flags & 128) != 0) { Kill(); return; }
                    Select(8);
                }
                else Select(c.Phase == FusionPhase.Fire ? 9 : 7);
                break;
            default:
                // The initial $32:F329/$32:F369 visit only sets up the slot.
                if (initialized != Engine.FrameCounter) MoveHand(body);
                if (MarkedToRemove) return;
                break;
        }
        // $32:F417 advances the hand script before the new pose is submitted.
        int previous = animation.Frame;
        animation.Advance(0x3F0000, Godkarmachine.Read);
        Visible = true;
        SetCurrentAnimationByName("Original", part == FusionPart.Cannon ? previous : animation.Frame);
        Animating = false;
    }

    // $32:F451 probes the previous hand position. Capture owns the other
    // two hits ($04:CD6A) even while X is in the hurt action.
    private bool Catch(Godkarmachine body, Player player)
    {
        if (player.Invincible || !X3BusterControl.Intersects(Hitbox, player.Hitbox) || !player.TryCapture(body))
            return false;

        Strike(body, player, held: true);
        Select(17);
        Velocity = new(0, FixedSingle.FromSubpixels(32));
        timer = 40;
        return true;
    }

    private static void Strike(Godkarmachine body, Player player, bool held = false)
    {
        if (!player.DamageCapturedWithEnergy(body, 6, out var cue)) return;
        if (player.Health <= 0)
        {
            player.ReleaseCapture(body, Vector.NULL_VECTOR);
            return;
        }
        player.RequestX3CapturePose(body, hurt: !held);
        body.Cue(cue ?? 0x0D);
    }

    // $32:F6E9 copies the integer coordinates before moving. The player's
    // fractional motion survives and the top of the room limits X's head.
    private static void Carry(Godkarmachine body, Player player, Vector center)
    {
        var fraction = player.Origin - player.Origin.RoundToFloor();
        var position = new Vector(FixedSingle.Max(center.X.Floor(), body.Room.X + 22),
            FixedSingle.Max(center.Y.Floor(), body.Room.Y + 34));
        player.SetCapturedPose(body, position + fraction, hidden: false, allowWeapons: false);
    }

    private void Lift(Godkarmachine body, Player player)
    {
        Carry(body, player, Origin);
        switch (selector)
        {
            case 17:
                // $32:F4BC. Drift downward, then pull toward the ceiling.
                PlaceWithoutCollision(Origin + Velocity);
                if (Origin.Y >= body.Room.Y + 188)
                    AlignY(body.Room.Y + 187);
                else if (--timer != 0)
                    return;
                timer = 0;
                Select(18);
                Velocity = (0, -4);
                break;
            case 18:
                if (timer == 0)
                {
                    PlaceWithoutCollision(Origin + Velocity);
                    if (Origin.Y >= body.Room.Y + 20) return;
                    AlignY(body.Room.Y + 20);
                    Engine.BeginX3ImpactShake(false, 60);
                    Strike(body, player);
                    timer = 96;
                }
                else if (--timer == 0)
                {
                    Select(19);
                    timer = 60;
                    Velocity = new(0, FixedSingle.FromSubpixels(32));
                }
                break;
            case 19:
                PlaceWithoutCollision(Origin + Velocity);
                if (--timer == 0) { Select(20); Velocity = (0, 4); }
                break;
            case 20:
                PlaceWithoutCollision(Origin + Velocity);
                if (Origin.Y >= body.Room.Y + 120) { Ready = true; Select(19); }
                break;
        }
    }

    private void AlignY(FixedSingle y) => PlaceWithoutCollision(Origin + (0, y - Origin.Y.Floor()));

    // $32:F59B and $32:F644 integrate only X. $08:B170 writes the low
    // Y byte directly, preserving the fraction and the stored Y speed.
    private void Retract(Godkarmachine body)
    {
        Velocity = (2, Velocity.Y);
        var next = Origin + (2, 0);
        int y = next.Y.Floor() & 0xFF;
        int dy = y - (body.Origin.Y.Floor() & 0xFF);
        if (System.Math.Abs(dy) >= 4)
        {
            int step = (dy & 0x80) != 0 ? 1 : -1;
            next += (0, ((y + step) & 0xFF) - y);
        }
        PlaceWithoutCollision(next);
        if (System.Math.Abs((next.X.Floor() & 0xFF) - (body.Origin.X.Floor() & 0xFF)) >= 8) return;
        if (part == FusionPart.Hook) body.PalmSlotY = Velocity.Y;
        else body.FistSlotY = Velocity.Y;
        Kill();
    }

    private void Aim(Player player)
    {
        int angle = X3BossProjectiles.Aim(Origin, player.X3PursuitTarget);
        Velocity = X3BossProjectiles.DirectionVector(angle < 16 ? 24 : System.Math.Clamp(angle, 18, 30));
    }

    private void Seek(Godkarmachine body, Player player)
    {
        if (Catch(body, player)) return;
        PlaceWithoutCollision(Origin + Velocity);
        var point = Origin - body.Room;
        if (point.Y < 20 || point.Y >= 188)
        {
            AlignY(body.Room.Y + (point.Y < 20 ? 20 : 187));
            Velocity = (-4, 0);
        }
        else if (point.X < 22)
        {
            AlignX(body.Room.X + 22);
            Ready = true;
            Velocity = (2, Velocity.Y);
        }
        else Aim(player);
    }

    private void AlignX(FixedSingle x) => PlaceWithoutCollision(Origin + (x - Origin.X.Floor(), 0));

    private void Punch(Godkarmachine body, Player player)
    {
        // $32:F6F8 compares the low X bytes before motion, strictly past
        // the grip. The second fist stays visible at the interception.
        if (body.Holding && unchecked((sbyte)(Origin.X.Floor() - player.Origin.X.Floor())) < 0)
        {
            Strike(body, player, held: true);
            if (!body.Holding) return;
            carrier = Origin.RoundToFloor();
            Throwing = true;
            Velocity = (2, 0);
            return;
        }

        PlaceWithoutCollision(Origin + Velocity);
        if (Origin.X < body.Room.X + 22)
        {
            AlignX(body.Room.X + 22);
            player.ReleaseCaptureIntoFall(body);
            Velocity = (2, 0);
            Returning = true;
        }
        else if (!body.Holding && X3BusterControl.Intersects(Hitbox, player.Hitbox))
            Hurt(player, 6);
    }

    // $32:F70C assigns a separate, invisible $43:06 worker to the throw.
    // Its radius is four, not the fist's six. Both sprites wait for its
    // wall timer. Moving either one with X makes it miss the diagonal.
    private void AdvanceThrow(Godkarmachine body, Player player)
    {
        if (body.Holding)
        {
            Carry(body, player, carrier);
            if (timer == 0)
            {
                carrier -= (4, 0);
                if (carrier.X < body.Room.X + 20)
                {
                    carrier = new(body.Room.X + 20, carrier.Y);
                    Engine.BeginX3ImpactShake(true, 48);
                    timer = 48;
                }
                return;
            }
            if (--timer > 0) return;
            player.ReleaseCaptureIntoFall(body);
        }
        Throwing = false;
        Returning = true;
    }

    // $32:F41C and $32:F5BA. The hook has the earlier slot, so the
    // second hand's release enables motion for both on the next visit.
    private void MoveHand(Godkarmachine body)
    {
        var player = Engine.Player;
        if (Throwing)
        {
            AdvanceThrow(body, player);
            return;
        }
        if (Ready)
        {
            if (body.Throwing)
            {
                if (selector != 15)
                {
                    Select(15);
                    Velocity = (2, 0);
                    player.RequestX3CapturedFall(body);
                }
                return;
            }
            if (body.Control.Phase != FusionPhase.Returning || !body.Returning)
            {
                if (body.Holding) Carry(body, player, Origin);
                return;
            }
            Ready = false;
            Returning = true;
        }
        if (Returning)
        {
            Retract(body);
            return;
        }

        switch (selector)
        {
            case 15:
            case 21:
                // $32:F432 and $32:F5C6 call the horizontal integrator.
                PlaceWithoutCollision(Origin + (Velocity.X, 0));
                if (--timer != 0) return;
                Select(selector + 1);
                if (selector == 22) Velocity = (-4, 0);
                else Aim(player);
                break;
            case 16:
                Seek(body, player);
                break;
            case 22:
                Punch(body, player);
                break;
            default:
                Lift(body, player);
                break;
        }
    }
}
