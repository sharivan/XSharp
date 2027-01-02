using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal enum MoleBorerPhase : byte
{
    Waiting = 0,
    Walking = 2,
    Falling = 4,
    Breaking = 6,
    BreakingInAir = 8
}

/// <summary>X1 $83:BF44. Separate body and drill receivers, digging and falling breakup.</summary>
public sealed class MoleBorer : OriginalAnimatedEnemy, IEntitySnapshotListener
{
    public static EnemyDefinition Data { get; } = new(typeof(MoleBorer),
        new(EnemyMotion.Patrol, Health: 60, Damage: 2, Speed: 1.25),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;

    private const short WalkSpeed = 0x140;
    private const byte Acceleration = 0x40;
    public bool UseOriginalTerrainPatches { get; set; } = true;
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    // $83:C032/$83:C072 submit the body without retiring it for distance.
    // Once triggered, digging and the terminal breakup continue off camera.
    protected override bool AutomaticallyRetireOffscreen => Phase == MoleBorerPhase.Waiting;
    public override bool UsesInclusiveWeaponContact => true;
    private bool firstCut;
    private short upward;
    private byte below, side, airborne, recovery;
    internal MoleBorerPhase Phase { get; private set; }
    internal byte BreakupTicks { get; private set; }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<MoleBorerDebris>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
    }

    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = Direction.RIGHT;
        Phase = MoleBorerPhase.Waiting;
        upward = 0;
        BreakupTicks = below = side = airborne = recovery = 0;
        Visible = true;
        Invincible = false;
        Velocity = (FixedSingle.FromSubpixels(WalkSpeed), 0);
        SetOriginalAnimation(0);
        firstCut = true; // $84:8F07 sets the first frame-entry bit on initialization.
    }

    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        // Named saves from the former idle body lack the native clock.
        if (OriginalAnimation != null)
            return;
        OriginalAnimation = new();
        UseOriginalTerrainPatches = true;
        if (Alive)
            InitializeOriginalControl();
    }

    protected override void ThinkOriginalControl()
    {
        if (recovery != 0)
            recovery--;
        switch (Phase)
        {
            case MoleBorerPhase.Waiting:
                // $BFDC initializes a positive speed but $C00E only samples vertical separation.
                if (Engine.Player is { } player &&
                    System.Math.Abs(player.Origin.Y.Floor() - Origin.Y.Floor()) < 32)
                    Phase = MoleBorerPhase.Walking;
                break;

            case MoleBorerPhase.Walking:
                bool newFrame = OriginalAnimation.Remaining == 1;
                AdvanceOriginalAnimation();
                if (firstCut || newFrame)
                {
                    firstCut = false;
                    CutTerrain();
                }
                if (newFrame && OriginalAnimation.Frame == 3)
                    PlayNativeSound(0x42, "Mole Borer footstep");
                // $82823E integrates X alone, even if a previous fall left a stored Y speed.
                if (MoveBody(WalkSpeed) == 0)
                {
                    Phase = MoleBorerPhase.Falling;
                    airborne = 4;
                    upward = 0;
                    Velocity = Vector.NULL_VECTOR;
                }
                break;

            case MoleBorerPhase.Falling:
                if (MoveBody(0) != 0)
                {
                    Phase = MoleBorerPhase.Walking;
                    airborne = 0;
                    Velocity = (FixedSingle.FromSubpixels(WalkSpeed), FixedSingle.FromSubpixels(-upward));
                }
                break;

            case MoleBorerPhase.BreakingInAir:
                if ((MoveBody(0) & 4) != 0)
                    Phase = MoleBorerPhase.Breaking;
                goto case MoleBorerPhase.Breaking;

            case MoleBorerPhase.Breaking:
                if (--BreakupTicks == 0)
                    Break();
                else
                {
                    Visible = (BreakupTicks & 1) != 0;
                    if ((Engine.FrameCounter & 3) == 0)
                        Burst();
                }
                return;
        }
        if (below == 0x3F)
            Health = 0;
        else
            CheckContact();
    }

    private byte MoveBody(short horizontal)
    {
        var previous = Origin;
        bool falling = Phase is MoleBorerPhase.Falling or MoleBorerPhase.BreakingInAir;
        if (falling)
            upward = unchecked((short) (upward - Acceleration));
        Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
        var target = previous + (Velocity.X, falling ? Velocity.Y : 0);
        var terrain = X1EnemyTerrain.Resolve(target, unchecked((ushort) previous.X.Floor()),
            unchecked((ushort) previous.Y.Floor()), upward, Acceleration, airborne, true,
            new(0, 5, 27, 14, 3), point => CollisionAt(new Vector(point.X, point.Y)), below, side);
        below = terrain.Below;
        side = terrain.Side;
        airborne = terrain.Airborne;
        Origin = terrain.Origin;
        return terrain.Contact;
    }

    // $86:CE79 describes the body. $86:CE83 indexes the additional rotating drill
    // by the low seven animation flags, independently of the held image duration.
    private static Box BodyBox => new(-27, -9, 54, 28);
    private int DrillPose => OriginalAnimation.Flags & 0x7F;
    private Box DrillBox => DrillPose switch
    {
        0 => new(-67, 3, 46, 18),
        1 => new(-73, -10, 46, 18),
        2 => new(-58, -45, 32, 18),
        3 => new(-56, -60, 32, 18),
        _ => throw new InvalidOperationException("Invalid Mole Borer drill pose.")
    };

    public override int HitboxPartCount => Alive && Health > 0 ? 2 : 1;
    protected override Box GetHitbox() => HitboxPartCount == 2 ? BodyBox | DrillBox : BodyBox;
    protected override Box GetCollisionBox() => BodyBox;

    public override Box GetHitboxPart(int index)
    {
        if (HitboxPartCount == 1)
            return base.GetHitboxPart(index);
        Box box = index switch
        {
            0 => BodyBox,
            1 => DrillBox,
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };
        box += Origin;
        if (Direction != DefaultDirection)
            box = box.Mirror(Origin);
        if (UpsideDown)
            box = box.Flip(Origin);
        if (Rotation != NinetyRotation.ANGLE_0)
            box = box.Rotate(Origin, Rotation);
        return box;
    }

    private enum ReceiverPart : byte { None, Body, Drill }

    [XSharp.Serialization.NotSerializable] private ReceiverPart scanning;

    // $83:BF51 selects the body. $83:BF9A leaves the drill row in place
    // until the next actor visit, including the intervening weapon sweep.
    public override byte? X1WeaponResponseRow => scanning == ReceiverPart.Body ? (byte)9 : (byte)0;

    protected override bool ResolveOriginalWeapons(Weapon[] shots, bool stopAfterContact)
    {
        if (Health <= 0 || BreakupTicks != 0)
            return false;
        // $83:BF5B and $83:BFA0 each stop at the first weapon. The drill
        // still runs after a surviving body hit, with the same slot order.
        try
        {
            scanning = ReceiverPart.Body;
            bool hit = HitFirstX1WeaponPart(shots, 0);
            if ((hit && stopAfterContact) || Health <= 0 || MarkedToRemove || IsParasitized || IsCrystallized)
                return hit;

            scanning = ReceiverPart.Drill;
            return HitFirstX1WeaponPart(shots, 1) || hit;
        }
        finally
        {
            scanning = ReceiverPart.None;
        }
    }

    private bool DrillOnly(Entity other)
    {
        if (scanning == ReceiverPart.Drill)
            return true;
        if (other == null || HitboxPartCount != 2)
            return false;
        return other is Weapon or INativeWeaponAttack
            ? !IntersectsInclusiveHitboxPart(other, 0) && IntersectsInclusiveHitboxPart(other, 1)
            : !other.IntersectsHitbox(GetHitboxPart(0)) && other.IntersectsHitbox(GetHitboxPart(1));
    }

    // The ordinary overlap pass precedes movement. $83:BF57 and $83:BF9C use
    // the new pose and coordinates, with the body processed before the drill.
    protected override void OnContactDamage(Player player) { }

    private void CheckContact()
    {
        if (Health <= 0)
            return;
        if (CheckTouchingEntities && Engine.Player is { Alive: true, Dying: false, NoClip: false,
            CheckTouchingEntities: true, MarkedToRemove: false } target)
        {
            if (target.IntersectsHitbox(GetHitboxPart(0)))
                Hurt(target, ContactDamage);
            else if (target.IntersectsHitbox(GetHitboxPart(1)))
                Hurt(target, 127);
        }
        if (OwnsWeaponCollisionPass)
            CheckOriginalWeapons();
    }

    private void CutTerrain()
    {
        // Metatile IDs refer to the original X1 atlas. Leave custom maps and other
        // games untouched even when the actor itself is placed in those levels.
        if (!UseOriginalTerrainPatches || Engine.CurrentGame != OriginalGame.X1 ||
            Engine.CurrentLevelPackage is not { } package ||
            !package.Entries["level.json"].TryGetProperty("sourceSha1", out var source) ||
            !string.Equals(source.GetString(), Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase))
            return;
        var layout = Engine.World.ForegroundLayout;
        MoleBorerTerrain.Cut(Origin, DrillPose, CollisionAt, MoleBorerDebris.Emit, (point, map) =>
        {
            var position = point + Consts.WORLD_OFFSET;
            if (position.X >= 0 && position.Y >= 0 && position.X < layout.Width && position.Y < layout.Height &&
                layout.GetSceneFrom(position) != null)
                layout.SetMapLocal(position, Engine.ResolveLevelMap("ForegroundTilemap", map));
        });
    }

    // $83:BF4F selects receiver row 9 at $86:F06D for the vulnerable body.
    private static ReadOnlySpan<byte> Resistance =>
        [1, 2, 3, 3, 32, 2, 2, 1, 1, 1, 3, 1, 1, 1, 1, 1, 2, 0, 2, 4, 2, 2, 2, 2, 1, 1, 1, 127, 1, 1];

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
        {
            if (!DrillOnly(attacker))
                return Resistance[attack.NativeWeaponIndex];
            // $86:EFB9. All other columns reflect before the weapon damage lookup.
            return attack.NativeWeaponIndex switch { 27 => 127, 28 => 16, _ => 0 };
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (BreakupTicks != 0)
            return false;
        if ((attacker is Weapon or INativeWeaponAttack) && !IntersectsInclusiveHitboxes(attacker))
            return false;
        if (!DrillOnly(attacker))
        {
            // $83:BF5B runs the weapon response before $83:BF6B restores HP.
            // A tentative lethal hit can still reach the next receiver.
            if (recovery != 0 && attacker is not (Weapon and INativeWeaponAttack
                { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1 }))
                return false;
            return base.OnTakeDamage(attacker, ref damage) && recovery == 0;
        }

        var previous = HitResponse;
        HitResponse = attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: 27 or 28 }
            ? HitResponse.ACCEPT : HitResponse.REFLECT;
        try { return base.OnTakeDamage(attacker, ref damage); }
        finally { HitResponse = previous; }
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0 || DrillOnly(attacker))
            return;
        if (Phase == MoleBorerPhase.Waiting)
            Phase = MoleBorerPhase.Walking;
        recovery = 6;
    }

    protected override bool OnBreak()
    {
        // Explicit host removal of a healthy actor still uses the ordinary lifecycle.
        if (Health > 0)
            return base.OnBreak();
        if (Phase is MoleBorerPhase.Breaking or MoleBorerPhase.BreakingInAir)
            return BreakupTicks == 0;
        Phase = Phase == MoleBorerPhase.Falling ? MoleBorerPhase.BreakingInAir : MoleBorerPhase.Breaking;
        BreakupTicks = 180;
        ContactDamage = 0;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        PlayBreakup();
        return false;
    }

    private void Burst()
    {
        // $84:A4C6 rolls the cue and both offsets before trying to allocate the visual.
        byte command = (byte) (0x93 + (Engine.RNG.NextValue() & 3));
        int x = Origin.X.Floor() - 32 + (Engine.RNG.NextValue() & 63);
        int y = Origin.Y.Floor() - 32 + (Engine.RNG.NextValue() & 63);
        PlayNativeSound(command, "Mole Borer destruction burst");
        if (Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(new Vector(x, y), ExplosionEffectSound.NONE);
    }

    protected override void OnExplode()
    {
        if (Phase is not (MoleBorerPhase.Breaking or MoleBorerPhase.BreakingInAir))
            PlayBreakup();
    }

    private void PlayBreakup()
    {
        bool played = PlayNativeSound(0x21, "Mole Borer mechanical breakup");
        if (Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(Origin, played ? ExplosionEffectSound.NONE : ExplosionEffectSound.ENEMY_DIE_3);
    }

    // $83:C0D0 retires the slot directly after the last countdown tick.
    protected override void DropItems()
    {
    }
}
