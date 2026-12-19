using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;

namespace XSharp.Bosses.X3;

/// <summary>Buffalo's reusable movement helper and independent trail particles.</summary>
public sealed class BlizzardMovementEffect : Sprite
{
    public BlizzardMovementControl Control { get; private set; } = new();
    private EntityReference<BlizzardBuffalo> owner;
    private int slot;

    [Precache]
    internal static void Precache() { } // The boss prepares the shared atlas.

    // Count pending spawns too. Rebuild from serialized actors after a level
    // switch or snapshot restore, without a static allocator or stale leases.
    internal static ulong OccupiedSlots()
    {
        ulong used = 0;
        foreach (var entity in Engine.Entities)
        {
            if ((!entity.Alive && !entity.Spawning) || entity.MarkedToRemove)
                continue;
            if (entity is BlizzardMovementEffect movement)
                used |= 1UL << movement.slot;
            else if (entity is BlizzardFragment fragment)
                used |= 1UL << fragment.SlotIndex;
        }
        return used;
    }

    internal static void Dispatch(BlizzardBuffalo body, BlizzardBuffaloControl.Result result)
    {
        if (!result.RequestHelper && !result.RequestTrail)
            return;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        int slot = BlizzardMovementControl.FirstFreeSlot(OccupiedSlots());
        if (slot < 0) return;
        BlizzardMovementEffect effect = Engine.Entities.Create<BlizzardMovementEffect>();
        if (effect == null) return;
        effect.slot = slot;
        // The entry dispatch and the fifth movement call are mutually exclusive.
        if (result.RequestHelper)
        {
            effect.owner = Engine.Entities.GetReferenceTo(body);
            effect.Origin = body.Control.Origin;
            effect.Control.InitializeHelper();
        }
        else
        {
            effect.owner = null;
            effect.Control.InitializeTrail(result.TrailOrigin);
            effect.Origin = effect.Control.Origin;
        }
        effect.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = BlizzardBuffaloAtlas.Sheet;
        MirrorAnimationFromDirection = true;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Helper", "Trail");
        InitialAnimationName = "Helper";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        SetCurrentAnimationByName(Control.IsHelper ? "Helper" : "Trail", Control.Frame);
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        var camera = Engine.Camera.LeftTop;
        var body = owner?.Target;
        if (Control.IsHelper && BlizzardProjectile.Fighting(body))
            Control.Advance(camera, body.Control.State, body.Control.Origin, body.Control.Facing);
        else
            Control.Advance(camera); // A missing owner ends only the helper.

        if (!Control.Active)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Direction = Control.Facing;
        CurrentAnimation.CurrentFrame = Control.Frame;
        Visible = Control.Visible;
    }
}
