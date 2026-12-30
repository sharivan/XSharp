using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Group $49. A tile transfer changes the first link independently of the resident body.</summary>
public abstract class WormSeekerPart : Enemy, IX3WeaponTarget
{
    protected abstract ReadOnlySpan<byte> Responses { get; }
    protected bool Flashing { get; set; }
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => Flashing ? (byte)0 : (byte)4;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool UsesSingleHitFlash => false;
    bool IX3WeaponTarget.ActiveForTargeting => CheckTouchingEntities;
    bool IX3WeaponTarget.Submitted => Visible;

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override void OnExplode() { }
    protected override void DropItems() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = nameof(WormSeeker);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Flashing = false;
        Velocity = Vector.NULL_VECTOR;
        ContactDamage = 4;
        Health = 64;
        HitResponse = HitResponse.IGNORE;
    }

    internal int Pose { get; private set; }

    protected void Show(int pose)
    {
        Pose = pose;
        int frame = Flashing ? pose switch { 0 => 18, 1 => 19, 17 => 20, _ => pose } : pose;
        SetCurrentAnimationByName("Original", frame);
    }

    // $39:97FF. $80:DD1E clears the submission bit but leaves the low
    // contact bit alone when $02:D636 is skipped outside the aperture.
    protected void SubmitBody(bool damaging)
    {
        int y = PixelOrigin.Y.Floor() & 255;
        if ((y < 32 || y >= 192) && !Engine.X3HorizontalImpactActive)
            Engine.BeginX3ImpactShake(horizontal: true, duration: 16);
        Visible = y is >= 24 and < 200;
        if (Visible || !damaging)
            SetContacts(damaging);
        if (!CheckTouchingEntities) return;
        var health = Health;
        CheckFirstX3Weapon();
        if (health == Health && !MarkedToRemove)
            X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    protected void SetContacts(bool active)
    {
        CheckTouchingEntities = active;
        HitResponse = active ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    private int Reaction(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
            WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } && column < Responses.Length
            ? Responses[column] : -1;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        Reaction(attacker, damage) switch
        {
            -1 => base.GetWeaponDamage(attacker, damage),
            0x80 => 0,
            var amount => amount
        };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!CheckTouchingEntities) return false;
        int reaction = Reaction(attacker, damage);
        if (reaction == 0x80 && attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        if (reaction is not (0 or 0x80) && this is not WormSeekerLink)
            return base.OnTakeDamage(attacker, ref damage);
        damage = 0;
        return false;
    }
}
