using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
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
    private bool throwing;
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
        if (part is FusionPart.Hook or FusionPart.Fist)
        {
            timer = part == FusionPart.Hook ? 40 : 64;
            Velocity = new(FixedSingle.FromSubpixels(-64), 0);
            Select(part == FusionPart.Hook ? 15 : 21);
        }
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => new(-10, -8, 20, 16);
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

        Select((isBit ? 3 : 5) + (speaking && mouth == 0 ? 1 : 0));
        Visible = true;
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
        animation.Advance(0x3F0000, Godkarmachine.Read);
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
                MoveHand(body);
                if (MarkedToRemove) return;
                break;
        }
        Visible = !throwing;
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
        animation.Advance(0x3F0000, Godkarmachine.Read);
    }

    // $32:F41C and $32:F5BA. The second hand signals the first to retract.
    private void MoveHand(Godkarmachine body)
    {
        var player = Engine.Player;
        if (Ready && body.Control.Phase == FusionPhase.Returning && body.Returning)
        {
            Ready = false;
            Returning = true;
        }
        if (throwing)
        {
            // $32:F663 keeps the player attached through the wall impact.
            if (!body.Holding) { throwing = false; return; }
            if (timer == 0)
            {
                PlaceWithoutCollision(Origin - (4, 0));
                if (Origin.X <= body.Room.X + 24)
                {
                    timer = 48;
                    Engine.BeginX3ImpactShake(false, 48);
                }
            }
            else if (--timer == 0)
            {
                player.ReleaseCaptureIntoFall(body);
                throwing = false;
                return;
            }
            player.SetCapturedPose(body, Origin, false, false);
            return;
        }
        if (Returning)
        {
            Velocity = (2, 0);
            // $32:F59B and $32:F644 advance X first. $08:B170 then
            // corrects the low Y byte directly, leaving the stored speed alone.
            var next = Origin + Velocity;
            int y = next.Y.Floor() & 0xFF;
            int dy = y - (body.Origin.Y.Floor() & 0xFF);
            if (System.Math.Abs(dy) >= 4)
            {
                int step = (dy & 0x80) != 0 ? 1 : -1;
                next += (0, ((y + step) & 0xFF) - y);
            }
            PlaceWithoutCollision(next);
            if (System.Math.Abs((next.X.Floor() & 0xFF) - (body.Origin.X.Floor() & 0xFF)) < 8)
                Kill();
            return;
        }
        if (Ready) return;
        PlaceWithoutCollision(Origin + Velocity);
        var point = Origin - body.Room;
        switch (selector)
        {
            case 15:
            case 21:
                if (--timer != 0) return;
                Select(selector + 1);
                if (selector == 22) { Velocity = (-4, 0); return; }
                Aim();
                break;
            case 16:
                if (X3BusterControl.Intersects(Hitbox, player.Hitbox) && player.TryCapture(body))
                {
                    Select(17);
                    Velocity = new(0, FixedSingle.FromSubpixels(-32));
                    timer = 40;
                }
                else if (point.X <= 24)
                {
                    Ready = true;
                    Velocity = (2, Velocity.Y);
                }
                else if (point.Y <= 16 || point.Y >= 176) Velocity = (-4, 0);
                else Aim();
                break;
            case 17:
                if (--timer == 0 || point.Y <= 16) { timer = 0; Select(18); Velocity = (0, 4); }
                break;
            case 18:
                if (timer == 0 && point.Y >= 176)
                {
                    Engine.BeginX3ImpactShake(false, 60);
                    Velocity = Vector.NULL_VECTOR;
                    timer = 96;
                    Hurt(player, 6);
                }
                else if (timer > 0 && --timer == 0)
                {
                    Select(19);
                    timer = 60;
                    Velocity = new(0, FixedSingle.FromSubpixels(-32));
                }
                break;
            case 19:
                if (--timer == 0) { Select(20); Velocity = (0, -4); }
                break;
            case 20:
                if (point.Y < 120) { Ready = true; Select(19); }
                break;
            case 22:
                if (body.Holding && Origin.X <= player.Origin.X)
                {
                    throwing = true;
                    timer = 0;
                    Hurt(player, 6);
                    Returning = true;
                }
                else if (point.X <= 24)
                {
                    player.ReleaseCaptureIntoFall(body);
                    Velocity = (2, 0);
                    Returning = true;
                }
                else if (!body.Holding && X3BusterControl.Intersects(Hitbox, player.Hitbox)) Hurt(player, 6);
                break;
        }
        if (part == FusionPart.Hook && body.Holding)
            player.SetCapturedPose(body, Origin, false, false);

        void Aim()
        {
            int angle = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                (ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor());
            Velocity = X3BossProjectiles.DirectionVector(angle < 16 ? 24 : System.Math.Clamp(angle, 18, 30));
        }
    }
}
