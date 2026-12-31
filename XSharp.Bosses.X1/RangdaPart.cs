using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class RangdaPart : Enemy
{
    internal static readonly string[] Poses =
        ["Closed", "BlueOpen", "Blue", "RedOpen", "Red", "GreenOpen", "Green", "Rest", "Flex", "Turn", "Attack"];

    private EntityReference<RangdaRoom> owner;
    private Vector socket;
    private RangdaAttack attack;
    private int timer, shots, color, distance, cooldown;
    private enum Step { Idle, Opening, Aim, Out, Wait, Back, Closing, Lower, Bounce, Raise }
    private Step step;
    private bool bounced;
    [XSharp.Serialization.NamedSnapshotOnly] private bool attackingList;
    internal bool IsNose { get; private set; }
    internal bool Busy => step != Step.Idle;
    internal int Cooldown => cooldown;
    // The fixed player slot precedes both lists. An active part is
    // submitted ahead of the closed sockets, still at OBJ priority 2.
    protected override byte? OriginalObjectQueue => attackingList ? (byte)4 : (byte)6;
    protected override int? ObjectSubmissionIndex => CameraEventSlotAddress == 0 ? owner?.Target?.SubmissionIndex(this) : null;
    public override byte? OriginalObjectPriority => 2;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;

    internal void Attach(RangdaRoom parent, bool isNose)
    {
        owner = Engine.Entities.GetReferenceTo(parent);
        IsNose = isNose;
        socket = Origin;
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = "Rangda";
        SetAnimationNames(Poses);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(IsNose ? 12 : 10);
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        step = Step.Idle;
        attackingList = false;
        cooldown = 0;
        Expose(false);
        Show(IsNose ? 7 : 0);
    }

    private void Show(int pose)
    {
        if (CurrentAnimationName != Poses[pose]) SetCurrentAnimationByName(Poses[pose], 0);
    }

    private void Expose(bool open)
    {
        ContactDamage = open ? 6 : 0;
        HitResponse = open ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-12, -12), (12, 12));
    protected override Box GetCollisionBox() => GetHitbox();
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!AcceptShots || Health <= 0) return false;
        if (cooldown > 0 && attacker is not INativeWeaponAttack
            { WeaponGame: OriginalGame.X1, UsesOriginalWeaponDamage: true, NativeWeaponIndex: 27 })
        {
            if (attacker is XSharp.Engine.Entities.Weapons.Weapon shot) NotifyBlockedWeapon(shot);
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < 30 } native ? X1BossCombat.Row7[native.NativeWeaponIndex] : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        Engine.PlayNativeSound(SoundGame, 0x13, "Rangda component hit", GetType().FullName, "Common");
        cooldown = 60;
    }

    internal void Begin(RangdaAttack next, int repeats)
    {
        attack = next;
        shots = repeats;
        // $88:AF87 keeps OBJ row 4 (green). $AECA selects row 5
        // (blue) and both $AFFC and $B0C6 select row 6 (red).
        color = next switch
        {
            RangdaAttack.Single => 5,
            RangdaAttack.Chase => 1,
            RangdaAttack.Split or RangdaAttack.Volley => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(next))
        };
        step = Step.Opening;
        timer = 28;
        Show(color);
    }

    internal void BeginBounce()
    {
        step = Step.Opening;
        timer = 68;
        bounced = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Exploding: false })
        {
            Kill();
            return;
        }
        if (cooldown > 0) cooldown--;
        if (owner.Target.Phase == RangdaRoom.Stage.Reveal)
        {
            float tint = owner.Target.RevealShade;
            FadingControl.FadingColor = XSharp.Graphics.Color.Black;
            FadingControl.FadingLevel = new XSharp.Math.Geometry.Vector4(tint, tint, tint, 0);
            return;
        }
        if (FadingControl.FadingLevel.X > 0) FadingControl.Reset();
        // Sample the incoming command. $88:AE93 and $88:B2A2 restore
        // list 6 on the idle visit after the final closing image.
        if (attackingList != Busy)
        {
            attackingList = Busy;
            RefreshObjectOrder();
        }
        if (IsNose) AdvanceNose();
        else AdvanceEye();
        if (AcceptShots) CheckOriginalWeapons(true);
    }

    private void Fire(int offset) => RangdaShot.Fire(Origin, RangdaPattern.Aim(Origin, Engine.Player.Origin, offset));

    private void AdvanceEye()
    {
        switch (step)
        {
            case Step.Opening:
                if (--timer == 20) Show(color + 1);
                if (timer > 0) break;
                Expose(true);
                if (attack == RangdaAttack.Chase)
                {
                    Vector target = Engine.Player.Origin;
                    Velocity = RangdaPattern.Aim(Origin, target, 0);
                    distance = System.Math.Max(1, X1BossCombat.Distance(
                        Origin.X.Floor() - target.X.Floor(), Origin.Y.Floor() - target.Y.Floor()) / 2);
                    timer = distance;
                    step = Step.Out;
                }
                else
                {
                    step = Step.Aim;
                    timer = 15;
                }
                break;
            case Step.Aim:
                if (--timer != 0) break;
                if (attack == RangdaAttack.Single)
                {
                    Fire(0);
                    step = Step.Wait;
                    timer = 60;
                }
                else if (attack == RangdaAttack.Split)
                {
                    int bits = Engine.RNG.NextValue();
                    Fire(RangdaPattern.Offset(bits, 2));
                    Fire(RangdaPattern.Offset(bits, 1));
                    Velocity = RangdaPattern.Aim(Origin, Engine.Player.Origin, RangdaPattern.Offset(bits, 0));
                    step = Step.Out;
                    timer = distance = 60;
                }
                else if (--shots == 0) CloseEye();
                else
                {
                    Fire(0);
                    Fire(2);
                    Fire(-2);
                    step = Step.Wait;
                    timer = 90;
                }
                break;
            case Step.Out:
                if (attack == RangdaAttack.Chase || timer > 1) Origin += Velocity;
                if (--timer != 0) break;
                if (attack == RangdaAttack.Split) Velocity = -Velocity;
                timer = 60;
                step = Step.Wait;
                break;
            case Step.Wait:
                if (--timer != 0) break;
                if (attack == RangdaAttack.Single) CloseEye();
                else if (attack == RangdaAttack.Volley) { step = Step.Aim; timer = 1; }
                else
                {
                    if (attack == RangdaAttack.Chase) Velocity = -Velocity;
                    step = Step.Back;
                    timer = distance;
                }
                break;
            case Step.Back:
                if (--timer == 0) CloseEye();
                else Origin += Velocity;
                break;
            case Step.Closing:
                if (--timer == 20) Show(color);
                if (timer == 0) { Show(0); step = Step.Idle; }
                break;
        }
    }

    private void CloseEye()
    {
        Expose(false);
        Origin = socket;
        Velocity = Vector.NULL_VECTOR;
        step = Step.Closing;
        timer = 28;
    }

    private void AdvanceNose()
    {
        switch (step)
        {
            case Step.Opening:
                Show(NosePose(68 - timer));
                if (--timer != 0) break;
                Velocity = (0, 1);
                step = Step.Lower;
                break;
            case Step.Lower:
                Origin += Velocity;
                if (Origin.Y <= socket.Y + 8) break;
                Origin = socket + (0, 8);
                Velocity = ((Engine.RNG.NextValue() & 1) == 0 ? 1.5 : -1.5, -1.5);
                Expose(true);
                step = Step.Bounce;
                break;
            case Step.Bounce:
                var center = socket + (0, 8);
                var delta = Origin - center;
                if (bounced && RangdaPattern.NearSocket(delta))
                {
                    Origin = center;
                    Velocity = (0, -0.5);
                    Expose(false);
                    step = Step.Raise;
                    break;
                }
                // $88:B28C calls $84:91BE after motion. $86:D560 is a
                // different box from the radius-12 damage descriptor.
                var contact = X1EnemyTerrain.Resolve(Origin + Velocity, (ushort)Origin.X.Floor(),
                    (ushort)Origin.Y.Floor(), (short)(-Velocity.Y.RawValue >> 8), 0, 255, false,
                    new(0, 0, 16, 16, 4), Sample);
                Origin = contact.Origin;
                if ((contact.Contact & 15) != 0) bounced = true;
                if ((contact.Contact & 3) != 0) Velocity = (-Velocity.X, Velocity.Y);
                if ((contact.Contact & 12) != 0) Velocity = (Velocity.X, -Velocity.Y);
                break;
            case Step.Raise:
                Origin += Velocity;
                if (Origin.Y > socket.Y) break;
                Origin = socket;
                Velocity = Vector.NULL_VECTOR;
                timer = 68;
                step = Step.Closing;
                break;
            case Step.Closing:
                Show(17 - NosePose(68 - timer));
                if (--timer == 0) { step = Step.Idle; Show(7); }
                break;
        }
    }

    private static byte Sample(X1TerrainSample p) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE);

    private static int NosePose(int t) => t switch
    {
        < 24 => 7, < 32 => 8, < 40 => 9, < 42 => 10, < 44 => 9, _ => 10
    };
}
