using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Stage 01, $05:C378. A whole column has one weapon receiver.
/// After its release the same placement supplies individual falling crates.</summary>
public sealed class HornetCrate : Enemy, IPlayerSolidContactSource
{
    // $7F:CD90 belongs to the level, independent of the lifetime of any enemy slot.
    internal sealed class ReleasedColumns : Entity
    {
        internal byte Mask;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    private static ReleasedColumns Columns()
    {
        foreach (var state in Engine.Entities.OfType<ReleasedColumns>())
            if (!state.MarkedToRemove) return state;
        var columns = Engine.Entities.Create<ReleasedColumns>().Target;
        columns.CheckTouchingEntities = false;
        columns.Spawn();
        return columns;
    }

    private enum Step { Start, Stack, Break, Reload, Wait, Fall, Retire }
    private Step step;
    private int remaining;
    private bool released;
    private EntityReference<HornetCrate>? support;
    private PlayerSolidContact contact;
    public byte Subtype { get; set; }
    private bool Column => support is null && !released;
    private int Top => Engine.WorldCameraLeftTop.Y.Floor();

    public override OriginalGame SoundGame => OriginalGame.X3;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;
    protected override byte? OriginalObjectQueue => 6;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? contact : default;

    [Precache]
    internal static void Precache() =>
        Engine.PrecacheObjectGroup(typeof(HornetCrate).Assembly, CarryArm.Deck, "Objects/X3/CarryArmDeck.bin", maxWidth: 144);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SpriteSheetName = CarryArm.Deck;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        Layer = 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        released = false;
        contact = default;
        Animating = Visible = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        step = Step.Start;
        SetCurrentAnimationByName("Original", 2);
        if (support is not null)
        {
            step = Step.Stack;
            Health = ContactDamage = 8;
        }
    }

    private void StartColumn()
    {
        var columns = Columns();
        if ((Subtype & 0x80) != 0)
        {
            columns.Mask = 0;
            Kill();
            return;
        }

        if ((columns.Mask & Subtype) != 0)
        {
            released = true;
            ResetFall(first: true);
            return;
        }

        step = Step.Stack;
        Arm();
        // $05:C564 only subtracts 48 when $02:D8A7 actually finds a slot.
        int count = (Subtype & 1) != 0 ? 5 : 4;
        var next = Origin;
        var root = Engine.Entities.GetReferenceTo(this);
        for (int n = count; n > 0; n--)
        {
            if (!CameraEventSpawner.TryCreateX3Enemy<HornetCrate>(next - (0, 48), out var child)) continue;
            next -= (0, 48);
            child.support = root;
            child.Subtype = (byte)n;
            child.Spawn();
        }
    }

    private void Arm()
    {
        Health = ContactDamage = 8;
        HitResponse = HitResponse.ACCEPT;
        CheckTouchingEntities = true;
    }

    // $06:CC82 and $06:CC78. The terrain probe on a free crate uses
    // the *second* rectangle. Player and weapon scans use the first.
    protected override Box GetHitbox() => Column ? new(-24, -224, 48, 448) : new(-18, -20, 36, 40);
    protected override Box GetCollisionBox() => Column ? GetHitbox() : new(-22, -24, 44, 48);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver0F.Length)
            return X3EnemyDamageData.Receiver0F[column];
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnBreak()
    {
        if (support is null && step is Step.Stack or Step.Wait or Step.Fall)
            StartBursts();
        return false;
    }

    private void StartBursts()
    {
        step = Step.Break;
        remaining = 6;
        HitResponse = HitResponse.IGNORE;
        CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        contact = default;
        switch (step)
        {
            case Step.Start:
                StartColumn();
                return;
            case Step.Reload:
                ResetFall(first: true);
                Visible = false;
                return;
            case Step.Retire:
                if (support is null) RetireForProximity();
                else Kill();
                return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        ResolvePlayer();
        switch (step)
        {
            case Step.Stack:
                if (support is not null && support.Target is not { Alive: true, released: false, MarkedToRemove: false })
                    StartBursts();
                break;
            case Step.Break:
                if (remaining > 0)
                {
                    remaining--;
                    EmitX3DestructionBurst(-23, -23, 31, 31, 0);
                }
                else if (support is not null)
                    step = Step.Retire;
                else if (Column)
                {
                    released = true;
                    Columns().Mask |= Subtype;
                    step = Step.Reload;
                }
                else
                    ResetFall(first: false);
                break;
            case Step.Wait:
                if (--remaining == 0) step = Step.Fall;
                break;
            case Step.Fall:
                Drop();
                break;
        }

        if (Visible && CheckTouchingEntities)
        {
            CheckFirstX3Weapon();
            if (released && step != Step.Break)
                X3EnemyContact.CheckPlayer(this, Hitbox);
        }

        // The stack and its linked children stay allocated until the release.
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (released && !Visible && KillOnOffscreen)
            step = Step.Retire;
    }

    private void ResolvePlayer()
    {
        if (!Visible) return;
        X3CapsuleCollisionControl.Rectangle solid = Column ? new(0, 0, 24, 224) : new(0, 0, 18, 20);
        contact = X3EnemyContact.ResolvePlatformAndWall(this, solid);
    }

    private void ResetFall(bool first)
    {
        step = Step.Wait;
        remaining = first ? 30 : 60;
        Origin += (0, Top - (first ? 24 : 28) - Origin.Y.Floor());
        Velocity = Vector.NULL_VECTOR;
        Arm();
    }

    private void Drop()
    {
        // $05:C47C checks the *previous* integer word. Reuse preserves Y's low byte.
        if (Origin.Y.Floor() > Top + 240)
        {
            ResetFall(first: false);
            return;
        }
        Velocity += (0, FixedSingle.FromSubpixels(64));
        if ((Origin.Y + Velocity.Y).Floor() <= Top)
        {
            Origin += Velocity;
            return;
        }
        var terrain = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout, Origin,
            Velocity, GetCollisionBox(), 0, floorLookahead: 0);
        Origin = terrain.Position;
        if (terrain.Flags == 0) return;
        StartBursts();
        PlayNativeSound(0x31, "Crate impact", deduplicate: false);
        Engine.BeginX3ImpactShake(horizontal: false);
    }
}
