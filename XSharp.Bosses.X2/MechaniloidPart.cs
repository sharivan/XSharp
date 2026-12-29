using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.MechaniloidControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>One linked slot. Indices 0..19 are the five groups, 20 is
/// the eye overlay and 21..26 retain the six independent actor records.</summary>
public sealed class MechaniloidPart : Enemy
{
    private EntityReference<Mechaniloid>? owner;
    private int push, delta, horizontal, upward, gravity, terminal;
    private bool bounced, inWindow;
    public int Ordinal { get; private set; }
    private byte? queue;
    private byte attributes;
    protected override byte? OriginalObjectQueue => queue;
    // The open pool deliberately issues address zero. Its order still
    // follows the actor scan followed by the small-object scan.
    protected override int? ObjectSubmissionIndex =>
        NativeSlot != 0 ? NativeSlot : Mechaniloid.SubmissionOrder.IndexOf(Ordinal) + 1;
    public override byte? OriginalObjectPriority => Ordinal <= 20 ? (byte)((attributes >> 4) & 3) : null;
    public override byte? OriginalObjectPalette => (byte)((attributes >> 1) & 7);
    public ushort NativeSlot { get; private set; }
    public Mechaniloid? Owner => owner?.Target;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    private bool Foot => Ordinal is 0 or 4;
    private bool Hand => Ordinal is 8 or 13;

    [Precache]
    internal static void Precache() { }

    private bool reserved;

    internal void Attach(Mechaniloid boss, int index)
    {
        owner = Engine.Entities.GetReferenceTo(boss);
        Ordinal = index;
        queue = index == 20 ? (byte)4 : null;
        attributes = 0x28;
        if (index == 20) SpriteSheetName = PaletteName = MechaniloidArt.Head;
        Origin = boss.Origin;
    }

    internal bool Reserve()
    {
        if (reserved) return true;
        SnesObjectSlot slot;
        reserved = Ordinal > 20 || Foot || Hand
            ? X2FortressSlots.ReserveActor(Engine, this, out slot)
            : SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).TryReserveUntilDeath(this, out slot);
        if (reserved) NativeSlot = slot.Address;
        return reserved;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = MechaniloidArt.Metal;
        SetAnimationNames(MechaniloidArt.Sequence);
        InitialAnimationName = MechaniloidArt.Sequence;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        InitializeHealth(2);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Foot ? new(-37, 0, 56, 36) :
        Hand ? new(-12, -12, 24, 24) : Box.EMPTY_BOX;

    internal void Publish(Mechaniloid boss, Player player)
    {
        var control = boss.Control;
        if (Ordinal > 20)
        {
            PlaceWithoutCollision((control.X, control.Y));
            return;
        }
        if (Ordinal == 20)
        {
            if (control.EyePose == 0) { Kill(); return; }
            PlaceWithoutCollision(boss.Origin);
            Display(control.EyePose, MechaniloidArt.Head);
            return;
        }
        if (control.State >= Phase.Scatter)
        {
            Scatter(boss);
            return;
        }

        var piece = control.Pieces[Ordinal];
        attributes = (byte)piece.Attribute;
        // The layout and the motion program select +$12 independently of
        // the OBJ plane in +$11. Publish one change at a time to the list.
        if (queue != piece.Priority)
        {
            queue = (byte)piece.Priority;
            RefreshObjectOrder();
        }
        PlaceWithoutCollision((FixedSingle.FromSubpixels(piece.X256), FixedSingle.FromSubpixels(piece.Y256)));
        Direction = (piece.Attribute & 64) == 0 ? Direction.LEFT : Direction.RIGHT;
        string palette = MechaniloidArt.PartPalette(piece.Attribute);
        Display(piece.Pose, control.White ? "flashingPalette" : palette);
        bool active = control.State == Phase.Battle && piece.Contact;
        HitResponse = active ? HitResponse.REFLECT : HitResponse.IGNORE;
        ContactDamage = active ? 2 : 0;
        if (!active) return;
        CheckOriginalWeapons();
        if (IntersectsHitboxes(player))
        {
            Hurt(player, ContactDamage);
            if (piece.Striking && push == 0)
            {
                push = 60;
                delta = piece.Horizontal < 0 ? -8 : 8;
                return;
            }
        }
        if (push > 0)
        {
            if (player.Dying || player.Landed || !player.TakingDamage) push = 0;
            else { push--; player.Origin += new Vector(delta, 0); }
        }
    }

    private void Display(int pose, string palette)
    {
        SetCurrentAnimationByName(MechaniloidArt.Sequence, pose);
        PaletteName = palette;
        Animating = false;
        Visible = true;
    }

    private void Scatter(Mechaniloid boss)
    {
        var control = boss.Control;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        if (control.Detached)
        {
            // $01:B9AC, $01:BAFE, $01:E5AD. Only admitted links consume RNG.
            int x = (byte)Engine.RNG.NextValue() + Engine.Camera.Left.Floor();
            // The setup stores only the integer coordinates at +5 and +8.
            int y = Engine.Camera.Top.Floor() - (Foot || Hand ? 48 : 32);
            PlaceWithoutCollision(new Vector(x, y) + (Origin - Origin.RoundToFloor()));
            bounced = inWindow = false;
            int selector;
            if (Foot || Hand)
            {
                // $01:BA02 and $01:BB54 preserve +$12 but force OBJ3.
                attributes |= Hand ? (byte)0xB0 : (byte)0x30;
                Layer = 1;
                UpsideDown = Hand;
                RefreshObjectOrder();
                selector = Foot ? 1 : 2;
                horizontal = Foot ? 128 : 64;
                upward = ((Engine.RNG.NextValue() & (Foot ? 15 : 7)) + (Foot ? 4 : 2)) << 8;
                gravity = Foot ? 128 : 80;
                terminal = Foot ? 8 : 6;
            }
            else
            {
                ReadOnlySpan<int> selectors = [3, 7, 4, 3, 4, 7, 4, 6, 4, 7, 7, 3, 5, 4, 4, 4];
                int index = Ordinal switch
                {
                    >= 18 => Ordinal - 18, >= 14 => Ordinal - 12, >= 9 => Ordinal - 3,
                    >= 5 => Ordinal + 5, _ => Ordinal + 12
                };
                selector = selectors[index];
                int flags = Engine.RNG.NextValue();
                attributes = (byte)((selector == 4 ? 0x2B : 0x29) | (flags & 0xC0));
                Direction = (flags & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
                UpsideDown = (flags & 128) != 0;
                upward = ((Engine.RNG.NextValue() & 15) + 8) << 8;
                gravity = 64;
                terminal = 8;
            }
            Display(14 + selector, MechaniloidArt.PartPalette(attributes));
            Visible = false;
            return;
        }
        // The last flight checks the old visibility marker before moving.
        // Output runs on odd visits only, retaining the previous marker on even visits.
        if (bounced && !inWindow)
        {
            Kill();
            return;
        }
        if (bounced || control.Brightness == 0)
        {
            upward -= gravity;
            PlaceWithoutCollision(Origin + new Vector(FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward)));
            if (!bounced)
            {
                if (upward < -terminal * 256) upward = -terminal * 256 + (upward & 255);
                // The CMP at $01:E649 is unsigned. A fast link can cross Y=0.
                if (unchecked((ushort)Origin.Y.Floor()) > 1456)
                {
                    bounced = true;
                    PlaceWithoutCollision((Origin.X, 1456 + (Origin.Y - Origin.Y.Floor())));
                    upward = (Hand ? 6 : Foot ? 8 : 5) << 8;
                    if (!Foot && !Hand)
                    {
                        horizontal = ((Engine.RNG.NextValue() & 3) - 2) << 8;
                        boss.ShakeOnImpact();
                    }
                    boss.PlayCue(0x34);
                }
            }
        }
        Visible = (ILogicClockSource.GetTick(boss) & 1) != 0;
        if (!Visible) return;
        // Feet use $00:D834, hands and joints use $00:D859.
        int dx = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int dy = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        inWindow = Foot ? dx is >= -96 and < 352 && dy is >= -80 and < 304
            : dx is >= -32 and < 288 && dy is >= -16 and < 240;
        Visible = inWindow;
    }
}
