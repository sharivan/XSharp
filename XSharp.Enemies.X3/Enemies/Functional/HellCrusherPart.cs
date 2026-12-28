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
public sealed class HellCrusherPart : Enemy, IX3WeaponTarget, IPlayerSolidContactSource
{
    private Direction contact;
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? new(contact) : default;

    internal EntityReference<HellCrusher> Owner { get; set; }
    public bool IsArm { get; set; }
    protected override byte? OriginalObjectQueue => IsArm ? (byte)2 : null;
    public override byte? OriginalObjectPriority => IsArm ? (byte)3 : null;
    public override byte? OriginalObjectPalette => IsArm ? (byte)4 : null;

    protected override int GetSpawnPriority(System.Collections.Generic.IReadOnlyList<Sprite> sprites)
    {
        // $3C:A171 suppresses the tread actor's OBJ. $3C:A763 updates
        // the map. Keep the engine's tread graphic underneath the chassis.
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
        SetAnimationNames("Tracks", "Arm", "Rear");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        ContactDamage = IsArm ? 0 : 2;
        HitResponse = HitResponse.IGNORE;
        contact = Direction.NONE;
        SetCurrentAnimationByName(IsArm ? "Arm" : "Tracks", 0);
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
        PaletteName = body.PaletteName;
        if (IsArm)
        {
            Origin = body.ArmPosition;
            int pose = body.ArmPose;
            CurrentAnimation.CurrentFrame = pose <= 13 ? 0 : pose == 14 ? 1 : 2;
            CurrentAnimation.Offset = (0, pose == 12 ? -2 : 0);
            var drill = Animations["Rear"];
            drill.Visible = pose != 16;
            drill.CurrentFrame = pose < 13 ? 0 : 1;
            drill.Offset = pose switch
            {
                12 => (0, -2), 14 => (-11, -4), 15 => (-16, -8), _ => (0, 0)
            };
            return;
        }

        // $3C:A4D9 resolves $06:C496 at the previous track position.
        // $04:C07F carries the rider before either damaging end is tested.
        var start = Origin.RoundToFloor();
        var rider = X3EnemyContact.ResolvePlatform(this, new(0, 0, 20, 16), out contact);
        Origin = body.BasePosition;
        if (rider != null) rider.Origin += Origin.RoundToFloor() - start;
        CurrentAnimation.CurrentFrame = body.TreadPose;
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
        if (AcceptShots && X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect) &&
            reflect && attacker is Weapon shot)
        {
            shot.ReflectionSoundGame = SoundGame;
            shot.Reflect();
        }
        damage = 0;
        return false;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        base.RenderAnimation(target, animation);
        if (IsArm && Animations["Rear"].Visible) Animations["Rear"].Render(target);
    }
}
