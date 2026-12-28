using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>The thread controller owns the geometry. Each live component owns
/// one sprite and one entry in the corresponding shared X2 object pool.</summary>
public sealed class MorphMothLink : Sprite
{
    private EntityReference<MorphMoth> owner;
    private int index;
    public override int ControllerPriority => index == MorphMothThread.HeadIndex ? 1 : 2;

    // The thread updates after the body, but its overlapping links belong
    // behind the Cx4 cocoon, including when the chain is rebuilt.
    protected override int GetSpawnPriority(IReadOnlyList<Sprite> sprites)
    {
        if (owner?.Target is { } body)
            for (int i = 0; i < sprites.Count; i++)
                if (sprites[i] == body) return i;
        return base.GetSpawnPriority(sprites);
    }

    [Precache]
    internal static void Precache() { } // The encounter owns the shared atlas.

    private static bool Active(MorphMoth body, int part) =>
        !body.Control.Adult && (part == MorphMothThread.HeadIndex
            ? body.Thread.HeadActive
            : body.Thread.TryGetPart(part, out _));

    internal static void Sync(MorphMoth owner)
    {
        // Entity references and part indices survive a save. Reuse pending
        // births as well as live slots, including after a pull rebuild.
        uint present = 0;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not MorphMothLink link || link.MarkedToRemove ||
                !(link.Alive || link.Spawning) || link.owner?.Target != owner)
                continue;
            present |= 1u << link.index;
        }

        for (int i = 0; i < MorphMothThread.Capacity; i++)
        {
            if ((present & (1u << i)) != 0 || !Active(owner, i)) continue;
            var pool = i == MorphMothThread.HeadIndex
                ? SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16)
                : MorphMothShot.Small;
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MorphMothLink>(out var reference))
                continue;
            var link = reference.Target;
            link.owner = Engine.Entities.GetReferenceTo(owner);
            link.index = i;
            link.Origin = owner.Origin;
            if (!pool.TryReserveUntilDeath(link, out _))
                throw new InvalidOperationException("Morph Moth thread slot disappeared during allocation.");
            link.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = MorphMothAtlas.Sheet;
        PaletteName = MorphMothAtlas.Palette(0x4F);
        SetAnimationNames(MorphMothAtlas.Sequence(0x4F));
        InitialAnimationName = MorphMothAtlas.Sequence(0x4F);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        Present();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    protected override void OnThink() => Present();

    private void Present()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Exploding: false } body ||
            !Active(body, index))
        {
            Visible = false;
            Kill();
            return;
        }

        Visible = body.Thread.TryGetPart(index, out var part);
        if (!Visible) return; // $13 init tick holds its slot before its first rise.
        PlaceWithoutCollision(MorphMoth.FromQ8(part.XRaw, part.YRaw));
        Direction = part.FacingRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = part.Flipped;
        CurrentAnimation.CurrentFrame = MorphMothAnimation.Pose(part.Group, part.Script, part.AnimationAge);
    }
}
