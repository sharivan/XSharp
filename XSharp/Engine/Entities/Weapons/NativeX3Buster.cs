using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Engine adapter for the unarmored X3 buster. Native simulation owns flight,
/// preparation and collision. Charged flight uses native ROM/OAM-derived art.</summary>
public sealed class NativeX3Buster : X3BusterWeapon
{
    [field: XSharp.Serialization.NotSerializable]
    internal byte TrailSequence
    {
        get; set;
    }
    [Precache]
    internal new static void Precache()
    {
        Engine.PrecacheEntityAssets<X3WeaponImpact>();
        var sheet = Engine.CreateSpriteSheet("X3 Native Charged Buster", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X3ChargedBuster.png");
        for (int image = 0; image < 5; image++)
            sheet.AddFrame(new Box(image * 64 + 31, 31, image * 64, 0, 64, 64), Box.EMPTY_BOX);
        sheet.ReleaseCurrentTexture();
    }
    internal static int? NativePresentationImage(X3BusterState state)
    {
        if (state.Id != 3)
            return null;
        if (state.Routine == 10 || state.AnimationScript == 0)
            return -1;
        return state.Routine is 2 or 6 && state.AnimationFrame < 5 ? state.AnimationFrame : null;
    }
    public const string ZeroSheet = "X3 Zero Buster";

    internal bool UsesZeroBuster => control.Zero && WeaponId is 1 or 3;

    internal static bool TryRenderZeroCell(IRenderTarget target, Animation animation, int image)
    {
        var frames = Engine.GetSpriteSheetByName(ZeroSheet)?.GetFrameSequence("Original");
        if (frames == null) return false;
        animation.Render(target, frames[image], presentationPalette: Engine.GetPaletteByName(ZeroSheet));
        return true;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (UsesZeroBuster && control.DrawRequested &&
            TryRenderZeroCell(target, animation, (WeaponId == 1 ? 0 : 12) + OriginalState.AnimationFrame))
            return;
        if (NativePresentationImage(OriginalState) is { } image)
        {
            if (image >= 0)
                animation.Render(target, Engine.GetSpriteSheetByName("X3 Native Charged Buster").GetFrame(image));
            return;
        }
        base.RenderAnimation(target, animation);
    }
    private X3BusterControl control = new();

    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public byte WeaponId
    {
        get; set;
    }
    // Spawn-only cue selection; keep existing serialized basic-shot field layout.
    [field: XSharp.Serialization.NotSerializable]
    public bool IsStoredArmShot
    {
        get; set;
    }
    public override BusterProfile Profile => OverrideProfile ?? base.Profile;
    public BusterProfile OverrideProfile { get; set; }
    // Keep the existing named snapshot field. $04:9CAD selects list 4
    // for either pilot's active second shot. Ordinary and interrupted
    // requests clear the selector at $04:A54C, including dash shots.
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public bool ZeroFollowup { get; set; }
    private bool UsesX3Lists => Engine?.CurrentGame == OriginalGame.X3 || UsesZeroBuster;
    protected override byte? OriginalObjectQueue => UsesX3Lists
        ? ZeroFollowup ? (byte)4 : (byte)0
        : base.OriginalObjectQueue;
    public override byte? OriginalObjectPriority => UsesZeroBuster ? (byte)2 : base.OriginalObjectPriority;
    public override byte? OriginalObjectPalette => UsesZeroBuster ? (byte)3 : base.OriginalObjectPalette;
    protected override int? ObjectSubmissionIndex => UsesX3Lists && ShotSlots is { } slots &&
        slots.Pool.TryGetOwnedSlot(Index, out var slot) ? X3SubmissionOrder(slot.Address) : base.ObjectSubmissionIndex;

    public override bool IsDashBuster => WeaponId == 6;
    protected override PlayerWeaponKind Kind => WeaponId switch
    {
        0 or 6 => PlayerWeaponKind.Lemon,
        1 => PlayerWeaponKind.SemiCharged,
        3 => PlayerWeaponKind.Charged,
        _ => throw new InvalidOperationException("Unsupported basic X3 buster weapon index.")
    };
    public X3BusterState OriginalState => control.OriginalState;
    protected override FixedSingle GetBaseDamage()
    {
        return Profile.GetDamage(Kind, IsDashBuster);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
    }
    protected override void OnSpawn()
    {
        TrailSequence = 0;
        bool suppliedOrigin = OverrideProfile != null;
        base.OnSpawn();
        OverrideProfile ??= Engine.PlayerBuster;
        ReflectionSoundGame = OriginalGame.X3;
        Direction = InitialDirection ?? (IsStoredArmShot ? PlayerOwner.NativeArmShotDirection :
            PlayerOwner.X3ContactShot?.Facing ?? (PlayerOwner.WallSliding ? Shooter.Direction.Oposite() : Shooter.Direction));
        DefaultDirection = Direction.RIGHT;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        if (!suppliedOrigin)
        {
            if (PlayerOwner.TryGetMotionGunOrigin(Direction, out Vector gun) ||
                X3BusterControl.TryGunOrigin(PlayerOwner.RequestedPhysicsOrigin, PlayerImage, Direction == Direction.RIGHT, out gun, PlayerOwner.PlayingX3Zero))
                Origin = WithSlotFractions(gun);
        }
        control.Initialize(WeaponId, Direction == Direction.RIGHT, Origin,
            WeaponId == 3 ? ShotSlots?.RetainedVelocity(this) : null, PlayerOwner.PlayingX3Zero);
        // $01:8B89/$89AC clear +$30. The full shot instead stores two at $8FBC.
        SlotContactInhibitor = WeaponId == 3 ? (byte)2 : (byte)0;
        Sync();
        if (IsStoredArmShot)
            Engine.PlayNativeSound(OriginalGame.X3, 5, "Upgraded second arm shot", GetType().FullName, channelIndex: 1);
        else
            PlayShotSound();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (FrameCounter != 0)
        {
            Vector? sharedGun = PlayerOwner.TryGetMotionGunOrigin(Direction, out Vector gun) ? gun : null;
            var previous = control.OriginalState;
            var impact = control.PendingLemonImpact;
            control.Step(PlayerOwner.RequestedPhysicsOrigin, PlayerImage, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), sharedGun);
            RetainContactAfterVisit(previous);
            if (impact is Vector contact)
                Engine.EmitX3WeaponImpact(contact, Layer);
            // $01:9000 uses $09CB, independently of the host and the
            // $09CC gameplay clock. The reservation itself never emits.
            if (WeaponId == 3 && control.Alive && control.OriginalState.Routine == 2 && Engine.FrameCounter > SpawnFrame &&
                X3BusterTrailControl.ShouldEmit(PlayerOwner.X3TaskCounter))
            {
                Engine.EmitX3BusterTrail(this, TrailSequence++, false, control.Origin);
            }
        }
        Sync();
        if (!control.Alive)
            Kill();
    }

    // These are source gun-bearing images for each host state. The current host's
    // legacy animation clock is not an X3 OAM clock; walking/jump subframe pose
    // projection remains separate from the verified projectile controller.
    private byte PlayerImage => PlayerOwner.X3ContactShot?.Image ?? (byte) (PlayerOwner.NativeChargeGame == OriginalGame.X3 && PlayerOwner.NativeArmGunImage is { } image ? image : PlayerOwner.State switch
    {
        PlayerState.WALK or PlayerState.PRE_WALK => 13,
        PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.WALL_JUMP => 32,
        PlayerState.FALL => 34,
        PlayerState.PRE_DASH or PlayerState.DASH or PlayerState.POST_DASH => 57,
        PlayerState.WALL_SLIDE => 74,
        PlayerState.LADDER => 84,
        _ => 49
    });

    private void RetainContactAfterVisit(X3BusterState previous)
    {
        // The receiver increments on a nonlethal hit or reflection. The first
        // impact dispatch increments again, even when it releases immediately
        // ($01:8966/$8B5A). Lethal lemons enter this same path with byte zero.
        if (previous is { Routine: 4 or 8, State: 0 } or { Routine: 6, Id: 0 or 6 })
            SlotContactInhibitor = unchecked((byte)(SlotContactInhibitor + 1));
        else if (previous.Routine is 2 or 6 && previous.Id is 1 or 3)
        {
            // $89F0/$9016 write four on a flight exit. An impact's wait
            // state also ends at 8/4 but must keep its own inhibitor.
            if (control.OriginalState is { Routine: 8, State: 4 })
                SlotContactInhibitor = 4;
            else if (previous.Id == 3 && (previous.Routine == 6 || previous.Substate == 0))
                SlotContactInhibitor = 0; // $8FED/$9025/$9046
        }
    }

    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Damage = control.CanDamage ? Profile.GetDamage(Kind, IsDashBuster) : 0;
        var state = control.OriginalState;
        Visible = control.DrawRequested;
        // Only the two lemons initialize +20 to B7FB. The charged shots
        // leave their predecessor's pointer intact until $01:8A49 / 90FD.
        if (WeaponId is 0 or 6 || state.HitboxAddress != 0xB7FB)
            PublishHitbox(state.HitboxAddress);
        string sequence = Kind switch
        {
            PlayerWeaponKind.Lemon => "LemonShot",
            PlayerWeaponKind.SemiCharged => state.Routine == 4 ? "SemiChargedShotExplode" : state.Routine == 8 && state.State != 4 ? "SemiChargedShotHit" : state.State == 0 ? "SemiChargedShotFiring" : "SemiChargedShot",
            _ => state.Routine == 4 ? "ChargedShotExplode" : state.Routine == 8 && state.State != 4 ? "ChargedShotHit" : state.State == 0 ? "ChargedShotFiring" : "ChargedShot"
        };
        if (CurrentAnimation?.Name != Profile.Sequence(sequence))
            SetCurrentAnimationByName(Profile.Sequence(sequence), 0);
        // Native charged images read the simulation script. The remaining basic
        // and contact art retain their previous presentation fallback.
        Animating = NativePresentationImage(state) == null;
    }
    public override bool CanHit(Enemy enemy)
    {
        if (Damage <= 0) return false;
        var box = Hitbox;
        // $04:CC69 rejects a missing record. A zero-width arc with a
        // nonzero height still has inclusive endpoints.
        return (box.Width > 0 || box.Height > 0) && X3BusterControl.Intersects(box, enemy.Hitbox);
    }

    public override void Reflect()
    {
        if (control.Reflect())
        {
            SlotContactInhibitor = 1; // $04:CFFE, accepted only from a clear slot
            Damage = 0;
            PlayReflectionSound();
        }
    }
    protected override Box GetHitbox()
    {
        // $01:89AC clears contact inhibition, leaving +20 from the previous
        // occupant until $01:8A49. Entity.Hitbox mirrors this right-facing box.
        if (WeaponId == 1 && OriginalState.HitboxAddress == 0xB7FB &&
            ShotSlots is { Pool.UsesNativeSlots: true } slots && slots.Pool.TryGetOwnedSlot(Index, out _))
            return X3WeaponHitboxes.FromSlot(slots.Pool.ReadRetainedWord(Index, 0x20), Direction.RIGHT);

        return Direction == Direction.LEFT ? control.Hitbox.Mirror(Vector.NULL_VECTOR) : control.Hitbox;
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage)
            return;
        base.OnHit(enemy, damage);
        // Native integer overlap contact, with projectile fractions retained by the model.
        int? flippedReceiverY = enemy.UpsideDown && WeaponId is 0 or 6 ? enemy.Origin.Y.Floor() : null;
        Vector contact = X3BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin, flippedReceiverY);
        control.Hit(enemy.Health <= damage, contact);
        if (!control.CanDamage)
        {
            SlotContactInhibitor = 1; // $04:CF57. A lethal hit leaves zero.
            Damage = 0;
        }
    }
    internal void ConsumeForArmFusion()
    {
        control.DisplaceOutsideCamera(Engine.Camera.Left.Floor());
        Sync();
    }
    protected override void OnDeath()
    {
        // $02:D933 clears the lifecycle bytes, leaving both speed words.
        // A canceled reservation never ran the weapon initializer.
        if (Alive && ShotSlots is { Pool.UsesNativeSlots: true } slots && slots.Pool.TryGetOwnedSlot(Index, out _))
        {
            slots.Pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            slots.Pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
        PlayerOwner.NotifyShotEnded(false);
        if (WeaponId is 1 or 3)
            Engine.RefreshChargedBusterOwnership(PlayerOwner, this);
        base.OnDeath();
    }
}
