using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

// $3C:A674 allocates two ordinary enemy records. The arm is decorative.
// The tracks keep their own floor position when the body rises.
public sealed class HellCrusherPart : Enemy, IX3WeaponTarget, IPlayerSolidContactSource, IBackgroundScrollSource
{
    private Direction contact;
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? new(contact) : default;

    internal EntityReference<HellCrusher> Owner { get; set; }
    public bool IsArm { get; set; }
    protected override byte? OriginalObjectQueue => IsArm ? (byte)2 : null;
    public override byte? OriginalObjectPriority => IsArm ? (byte)3 : null;
    public override byte? OriginalObjectPalette => IsArm ? (byte)4 : null;

    // $3C:A171 hides this actor's OBJ. $3C:A763 scrolls the upper BG2
    // page with the base, independently of the cab and its damage flash.
    private bool trackPage;
    public bool ControlsBackground => trackPage && Alive && !MarkedToRemove;
    // Mode 1 puts high BG2 above OBJ2 (cab) and below OBJ3 (arm).
    public bool UpperBackgroundOverActors => true;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => Engine.Camera.LeftTop.RoundToFloor() + (0xB80, 0x1B0) - PixelOrigin;

    private bool UpdateTrackPage(int pose)
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 7)
            return false;
        var layout = Engine.World.BackgroundLayout;
        // Scene 8 has a fixed cap and two fixed end pieces. Their map
        // indices also give the atlas offset in a combined level package.
        Vector cap = Consts.WORLD_OFFSET + (0xB60, 0x190);
        Vector strip = cap + (0, 32);
        int offset = (layout.GetMapFrom(cap)?.ID ?? -1) - 0x46;
        if (offset < 0 || layout.GetMapFrom(cap + (16, 0))?.ID != offset + 0x47 ||
            layout.GetMapFrom(strip - (16, 0))?.ID != offset + 0x51 ||
            layout.GetMapFrom(strip + (64, 0))?.ID != offset + 0x50)
            return false;

        int first = offset + (pose switch { 1 => 0x48, 2 => 0x4C, _ => 0x3C });
        for (int col = 0; col < 4; col++)
        {
            var at = strip + (16 * col, 0);
            var map = layout.GetMapByID(first + col);
            if (layout.GetMapFrom(at) != map)
                layout.SetMapLocal(at, map);
        }
        return true;
    }

    protected override int GetSpawnPriority(System.Collections.Generic.IReadOnlyList<Sprite> sprites)
    {
        // A custom room without the BG2 page uses a sprite under the cab.
        if (!IsArm && Owner?.Target is { } body)
            for (int i = 0; i < sprites.Count; i++)
                if (sprites[i] == body) return i;
        return base.GetSpawnPriority(sprites);
    }

    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    bool IX3WeaponTarget.ActiveForTargeting => false;
    bool IX3WeaponTarget.Submitted => !IsArm && Visible;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = nameof(HellCrusher);
        SetAnimationNames("Tracks", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        ContactDamage = IsArm ? 0 : 2;
        HitResponse = HitResponse.IGNORE;
        contact = Direction.NONE;
        trackPage = false;
        SetCurrentAnimationByName(IsArm ? "Original" : "Tracks", IsArm ? 11 : 0);
    }

    // $06:C496 is the platform. The separate left and right points at
    // $06:C48C and $06:C4A0 deal contact damage and block projectiles.
    protected override Box GetCollisionBox() => IsArm ? Box.EMPTY_BOX : new(-20, -16, 40, 32);
    [XSharp.Serialization.NotSerializable] private int receiverPass;
    private static Box TrackEnd(int index) => index switch
    {
        0 => new Box(-52, -28, 40, 32),
        1 => new Box(30, -6, 12, 8),
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
    protected override Box GetHitbox() => IsArm ? Box.EMPTY_BOX :
        receiverPass == 0 ? new(-52, -28, 94, 32) : TrackEnd(receiverPass - 1);
    public override int HitboxPartCount => IsArm ? 0 : receiverPass == 0 ? 2 : 1;
    public override Box GetHitboxPart(int index) =>
        receiverPass == 0 ? TrackEnd(index) + Origin : base.GetHitboxPart(index);
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner?.Target is not { Alive: true, ClearingParts: false } body ||
            body.Action == HellCrusher.Phase.Defeat && !body.Visible)
        {
            Kill();
            return;
        }
        Visible = body.Visible;
        if (IsArm)
        {
            PaletteName = body.PaletteName;
            Origin = body.ArmPosition;
            CurrentAnimation.CurrentFrame = body.ArmPose;
            return;
        }

        // $3C:A4D9 resolves $06:C496 at the previous track position.
        // $04:C07F carries the rider before either damaging end is tested.
        var start = Origin.RoundToFloor();
        var rider = X3EnemyContact.ResolvePlatform(this, new(0, 0, 20, 16), out contact);
        Origin = body.BasePosition;
        if (rider != null) rider.Origin += Origin.RoundToFloor() - start;
        CurrentAnimation.CurrentFrame = body.TreadPose;
        trackPage = UpdateTrackPage(body.TreadPose);
        CurrentAnimation.Visible = !trackPage;
        if (!Visible || !body.AcceptShots) return;
        HitResponse = HitResponse.ACCEPT;
        // $3C:A4FC and $3C:A50D each test player then weapons with
        // a separate descriptor. The platform between them is not a target.
        try
        {
            for (receiverPass = 1; receiverPass <= 2; receiverPass++)
            {
                X3EnemyContact.CheckPlayer(this, Hitbox);
                CheckFirstX3Weapon();
            }
        }
        finally
        {
            receiverPass = 0;
        }
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (AcceptShots && X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect) && attacker is Weapon shot)
        {
            if (reflect)
            {
                shot.ReflectionSoundGame = SoundGame;
                shot.Reflect();
            }
            else NotifyBlockedWeapon(shot);
        }
        damage = 0;
        return false;
    }
}
