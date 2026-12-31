using System.Collections.Generic;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>The three $44 records created in order 4, 0, 2. The center
/// part returns its previous pose flags to the parent on an unchanged
/// selector. Allocation failure leaves no replacement feedback source.</summary>
public sealed class DopplerSigmaPart : Enemy, IMovieActorState
{
    private EntityReference<DopplerSigma> owner;
    private NativeSpriteAnimation pose = new();
    private int previous;
    public DopplerSigma Body => owner?.Target;
    public byte Kind { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    // $07:8F1D initializes $39. $07:8EBC clears bit four for $44/02.
    public override byte? OriginalObjectPriority => Kind == 2 ? (byte)2 : (byte)3;
    protected override int GetSpawnPriority(IReadOnlyList<Sprite> sprites) =>
        Body?.InsertBehindKaiser(sprites, behindPage: Kind == 2) ?? base.GetSpawnPriority(sprites);
    public override byte? OriginalObjectPalette => 4;
    protected override byte? OriginalObjectQueue => 6;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x44, subtype = Kind, mode = Body is { Exploding: true } ? 4 : 2, selector = previous,
        parent = Body?.RecordAddress, pose.ScriptAddress, pose.Frame, pose.Flags, pose.Remaining
    };

    [Precache]
    internal static void Precache() { }

    internal static bool Attach(DopplerSigma body, byte kind)
    {
        if (!CameraEventSpawner.TryCreateX3Enemy(body.Origin, out DopplerSigmaPart actor)) return false;
        actor.owner = Engine.Entities.GetReferenceTo(body);
        actor.Kind = kind;
        actor.Layer = body.Layer;
        actor.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = DopplerSigma.KaiserSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Visible = Animating = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.ACCEPT;
        InitializeHealth(127);
        ContactDamage = 8;
        previous = -1;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetCollisionBox() => GetHitbox();
    protected override Box GetHitbox() => Kind switch
    {
        0 => new((24, -4), (-16, -22), (16, 22)),
        2 => new((-36, -4), (-16, -22), (16, 22)),
        _ when previous is 2 or 3 or 4 => new((0, 40), (-30, -24), (30, 24)),
        _ => new((6, 40), (-42, -24), (42, 24))
    };

    protected override void OnThink()
    {
        base.OnThink();
        if (Body is not { Alive: true, MarkedToRemove: false, Kaiser: true } body)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(body.Origin);
        if (body.Exploding || body.Opening.Combat && !body.Fighting)
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            Visible = body.PartsVisible;
            return;
        }

        var battle = body.Battle;
        int next = Kind switch { 0 => battle.LeftPart, 2 => battle.RightPart, _ => battle.CenterPart };
        if (previous != next)
        {
            previous = next;
            pose.Set(DopplerSigmaOpening.KaiserScripts, next, DopplerSigma.Read);
        }
        else if (Kind == 4) battle.Feedback = pose.Flags;
        Visible = !body.KaiserLinksHeld;
        // $07:8F28 queues the pointer. The packer reads its frame
        // after the $07:8E9A step, but feedback used the old flags.
        pose.Advance(0x3F0000, DopplerSigma.Read);
        SetCurrentAnimationByName("Original", pose.Frame);
        Animating = false;
        if (!body.Fighting || Engine.Player is not { Alive: true, Dying: false } player) return;
        CheckFirstX3Weapon();
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 8);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (attacker is Weapon weapon && Body?.Fighting == true)
        {
            if (NeonTiger.Column(attacker) is 8 or 12 or 21 or 30) NotifyBlockedWeapon(weapon);
            else
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
        }
        damage = 0;
        return false;
    }
}
