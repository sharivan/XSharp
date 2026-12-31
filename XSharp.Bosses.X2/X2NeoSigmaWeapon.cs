using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>$2A:EC4C, hostile record $30. The slash, beam and fan have
/// different hit regions and release conditions. Only the fan shares $1F60.</summary>
public sealed class X2NeoSigmaWeapon : Sprite, INativeProjectileContact, IMovieActorState
{
    private EntityReference<X2NeoSigma>? owner;
    private X2HunterAnimation.Cursor cursor;
    private int step, timer, reach;
    private bool done, right, impact;
    private int heldX, heldY;
    public int Mode { get; private set; }
    public int Ordinal { get; private set; }
    public ushort NativeSlot { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x30;
    public byte? ShieldResponse => 0;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);
    protected override byte? OriginalObjectQueue => Mode == 4 && step == 1 ? (byte)6 : (byte)0;

    [Precache]
    internal static void Precache() => X2HunterArt.PrecacheFinal(Engine);

    internal static void Launch(X2NeoSigma body, int mode, int ordinal)
    {
        if (!X2FortressSlots.HasProjectileSlot(Engine) || !Engine.Entities.TryCreate<X2NeoSigmaWeapon>(out var created))
            return;
        var shot = created.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, shot, out var slot))
            throw new InvalidOperationException("The checked X2 Sigma weapon slot became unavailable.");
        shot.NativeSlot = slot.Address;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.Origin = slot.ApplyFractions(new Vector(body.Control.X, body.Control.Y));
        shot.Mode = mode;
        shot.Ordinal = ordinal;
        shot.right = body.Control.Right;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = X2HunterArt.Sigma;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        step = timer = 0;
        done = false;
        reach = 6;
    }

    // $06:E231 is relative to the left-facing pose. Entity.Hitbox
    // mirrors that offset when the claw points right.
    protected override Box GetHitbox() => Mode == 0 ? new(-50, -16, 48, 48)
        : new(-6, -reach, 12, reach * 2);

    protected override void DoPhysics() { }

    private void Aim(int index) => Velocity = new Vector(
        FixedSingle.FromSubpixels(2 * CrystalSnailControl.Component(index)),
        FixedSingle.FromSubpixels(-2 * CrystalSnailControl.Component(index + 8)));

    private void Start(X2HunterAnimation bank)
    {
        step = 1;
        cursor = bank.Select(Mode == 0 ? 6 : 12);
        if (Mode == 2)
        {
            PlaceWithoutCollision(Origin + new Vector(right ? 52 : -52, -8));
            Velocity = new Vector(FixedSingle.FromSubpixels(right ? 1152 : -1152), 0);
        }
        else if (Mode == 4)
        {
            RefreshObjectOrder();
            Aim(4 * Ordinal - 8);
            timer = 10;
        }
    }

    private void AdvanceFan(X2NeoSigmaControl body, Player player)
    {
        switch (step)
        {
            case 1:
                PlaceWithoutCollision(Origin + Velocity);
                if (--timer != 0) break;
                step = 2;
                RefreshObjectOrder();
                timer = 8;
                break;
            case 2:
                if (--timer == 0) { step = 3; timer = 16; }
                break;
            case 3:
                if (body.Signals != Ordinal || --timer != 0) break;
                body.Signal();
                Aim(CrystalSnailControl.Aim(player.PixelOrigin.X.Floor() - PixelOrigin.X.Floor(),
                    PixelOrigin.Y.Floor() - player.PixelOrigin.Y.Floor()));
                X2FinalAudio.Play(Engine, 0x71, "Sigma", GetType().FullName);
                step = 4;
                break;
            case 4:
                if (!InRoom()) done = true;
                else PlaceWithoutCollision(Origin + Velocity);
                break;
        }
    }

    private bool InRoom()
    {
        var relative = PixelOrigin - Engine.Camera.LeftTop.RoundToFloor();
        return relative.X >= -64 && relative.X < 320 && relative.Y >= -64 && relative.Y < 288;
    }

    private void Slash(Player player, X2HunterAnimation bank)
    {
        if (!cursor.Marker) cursor = bank.Advance(cursor);
        Visible = !cursor.Marker;
        if (step == 1)
        {
            if (cursor.Marker) { done = true; return; }
            if (player.IsDamageImmune || !X2BusterControl.Intersects(Hitbox, player.Hitbox)) return;
            if (!player.TryCapture(this)) return;
            player.RequestX2CapturePose(this);
            heldX = player.PixelOrigin.X.Floor();
            heldY = player.PixelOrigin.Y.Floor() - 16;
            // The capture request clears the previous floor contact in
            // $00:CF10. Only a later displacement can produce $0A36.
            impact = false;
            step = 2;
            return;
        }

        if (player.CaptureOwner != this || player.Health <= 0) { done = true; return; }
        if (impact)
        {
            // $2A:EEA7 consumes the preceding contact once. Both impacts
            // post $8E, but only the first leaves the claw in control.
            impact = false;
            if (!player.DamageCapturedWithEnergy(this, 2, out var cue) || player.Health <= 0)
            {
                done = true;
                return;
            }
            if (step == 2)
            {
                player.RequestX2CapturePose(this, hurt: true);
                Engine.PlayNativeSound(ProjectileGame, cue ?? 0x0D, "Sigma", GetType().FullName, "Common");
                step = 3;
            }
            else
            {
                player.ReleaseX2CaptureIntoRecoil(this);
                done = true;
            }
            return;
        }

        // $2A:EE84 advances private integer coordinates. $00:CF10 then
        // corrects X with the player descriptor at $06:A158. Keep the
        // unclipped coordinates for the return leg and the player's fractions.
        var previous = player.PixelOrigin;
        heldX += right == (step == 2) ? 8 : -8;
        heldY -= 4;
        var hit = X2FlatTerrain.Resolve(heldX << 8, heldY << 8,
            previous.X.Floor() << 8, previous.Y.Floor() << 8, 4 << 8, 0, -1, 6, 17, 8, X2FinalZero.Sample);
        var corrected = new Vector(hit.X256 >> 8, hit.Y256 >> 8);
        player.SetCapturedPose(this, corrected + (player.Origin - previous), false, false);
        impact = hit.Wall || hit.Ceiling;
    }

    protected override void OnThink()
    {
        if (done || owner?.Target is not { Alive: true, MarkedToRemove: false } body ||
            body.Control.State != Phase.Fight || Engine.Player is not { Alive: true } player)
        {
            Kill();
            return;
        }

        var bank = X2HunterArt.Get(Engine, X2HunterArt.Sigma);
        Visible = true;
        if (step == 0)
        {
            Start(bank);
            if (Mode != 0) Visible = false;
        }
        else if (Mode == 0) Slash(player, bank);
        else
        {
            if (Mode == 4)
            {
                AdvanceFan(body.Control, player);
                cursor = bank.Advance(cursor);
            }
            else
            {
                if (!InRoom()) { Visible = false; done = true; return; }
                PlaceWithoutCollision(Origin + Velocity);
                cursor = bank.Advance(cursor);
                if (step < 3 && cursor.Marker)
                {
                    step++;
                    cursor = bank.Select(step == 2 ? 13 : 14);
                }
                if (step == 2) reach = 6 + (cursor.Flags & 127) / 5 * 16;
            }
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, Mode == 4 ? 4 : 6);
        }
        SetCurrentAnimationByName(X2HunterArt.Original, cursor.Pose);
        Animating = false;
        if (Mode != 0) PaletteName = X2HunterArt.Sigma + ".Alternate";
    }

    protected override void OnDeath()
    {
        if (Engine.Player is { } player && player.CaptureOwner == this) player.ReleaseCaptureIntoFall(this);
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x30, Mode, Ordinal, NativeSlot, step, timer, cursor, done, heldX, heldY, impact
    };
}
