using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Type 3/$50. X2 $2A:CB67 checks the player before steering and weapons afterwards.</summary>
internal sealed class X2BattonBone : X2RoomEnemy, INativeRecoilContact
{
    private enum Phase { Setup, Wait, Open, Pursue, Ascend, Ceiling, Rest, Depart, Retire }
    private Phase phase;
    private int bearingDelay, remaining;
    private bool flying;

    protected override string Sheet => "BattonBoneG";
    OriginalGame INativeRecoilContact.RecoilGame => OriginalGame.X2;
    bool INativeRecoilContact.DefersPlayerRecoil => true;
    bool INativeRecoilContact.UsesPreTerrainContact(Player player) => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool UsesInclusiveWeaponContact => true;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<BattonBoneG>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<BigAmmoRecover>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (subtype != 0 || engine.CurrentLevelPackage?.NativeControllersEnabled == false) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var bat = engine.Entities.Create<X2BattonBone>(new { Origin = origin }).Target;
        bat.Place();
        return bat;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        SetAnimationNames("Idle", "Attacking");
        InitialAnimationName = "Idle";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        PaletteName = "battonBoneGPalette";
        Health = 3;
        ContactDamage = 1;
        HitResponse = HitResponse.ACCEPT;
        phase = Phase.Setup;
        flying = false;
        remaining = bearingDelay = 0;
    }

    protected override Box GetHitbox() => flying
        ? new((0, -3), (-8, -7), (8, 7))
        : new((1, -2), (-6, -9), (6, 9));

    protected override void OnThink()
    {
        base.OnThink();
        if (phase == Phase.Retire)
        {
            RetireForProximity();
            return;
        }
        if (FrameCounter == 0) return;
        var camera = Engine.Camera;
        if (X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(), camera.Left.Floor(), camera.Top.Floor()))
        {
            Visible = false;
            phase = Phase.Retire;
            return;
        }

        var player = Engine.Player;
        if (player == null) return;
        var target = Engine.UpdatePlayerPhysicsBeforeActors && player.MountedVehicle == null
            ? player.RequestedPhysicsOrigin : player.Origin;
        var hp = player.Health;
        if (player.Alive && !player.Dying && !player.NoClip && player.CheckTouchingEntities &&
            Hitbox.RoundOriginToFloor().IsOverlaping((player.Hitbox + (target - player.Origin)).RoundOriginToFloor(),
                BoxSide.BORDERS, BoxSide.BORDERS))
            Hurt(player, ContactDamage);
        Advance(target, player.Alive && player.Health > 0, player.Health < hp);
        SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        Visible = !MarkedToRemove && X2ActorCulling.IsInsideDrawWindow(
            Origin.X.Floor(), Origin.Y.Floor(), camera.Left.Floor(), camera.Top.Floor());
    }

    private void Advance(Vector target, bool alive, bool damaged)
    {
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        switch (phase)
        {
            case Phase.Setup:
                flying = false;
                SetCurrentAnimationByName("Idle");
                phase = Phase.Wait;
                break;
            case Phase.Wait:
                if (alive && System.Math.Abs(target.X.Floor() - x) < 96)
                {
                    SetCurrentAnimationByName("Attacking");
                    Animating = true;
                    phase = Phase.Open;
                }
                break;
            case Phase.Open:
                flying = true;
                bearingDelay = 0;
                remaining = 600;
                phase = Phase.Pursue;
                break;
            case Phase.Pursue:
                if (System.Math.Abs(x - PlacementX) >= 256 || System.Math.Abs(y - PlacementY) >= 160)
                    phase = Phase.Depart;
                else if (--remaining == 0 || damaged)
                    phase = Phase.Ascend;
                else
                {
                    if (--bearingDelay < 0)
                    {
                        bearingDelay = 4;
                        var aim = X2AimedVelocity.Velocity(X2AimedVelocity.Angle(Origin, target));
                        // Arithmetic shift uses the native upward component.
                        Velocity = (FixedSingle.FromSubpixels(aim.X.RawValue >> 9),
                            FixedSingle.FromSubpixels(-(-aim.Y.RawValue >> 9)));
                    }
                    Origin += Velocity;
                    break;
                }
                Velocity = (0, -2);
                break;
            case Phase.Ascend:
                Origin += Velocity;
                if (SolidAt(x, y - 42) && SolidAt(x, y - 26))
                    phase = Phase.Ceiling;
                break;
            case Phase.Ceiling:
                Origin += Velocity;
                int head = y - 12;
                if (SolidAt(x, head) || SolidAt(x - 8, head) || SolidAt(x + 8, head))
                {
                    Origin += (0, 16 - (head & 15));
                    Velocity = Vector.NULL_VECTOR;
                    SetCurrentAnimationByName("Idle");
                    remaining = 60;
                    phase = Phase.Rest;
                }
                break;
            case Phase.Rest:
                if (--remaining == 0) phase = Phase.Setup;
                break;
            case Phase.Depart:
                Origin += Velocity;
                break;
        }
    }

    private static bool SolidAt(int x, int y) =>
        ((int)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) & 63) >= 0x33;

    protected override void DropItems()
    {
        // $08:DFF5 row five.
        byte roll = (byte)Engine.RNG.NextValue();
        if (roll >= 178) Item.DropX2Ammo(Engine, Origin.RoundToFloor(), large: roll >= 226);
    }
}
