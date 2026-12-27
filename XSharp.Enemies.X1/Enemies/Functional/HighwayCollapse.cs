using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Highway segment. The foreground is solid until the warning expires.</summary>
[Entity("func_collapsing_road")]
[NativeSoundGame(OriginalGame.X1)]
public sealed class HighwayCollapse : Sprite, IX1StageObject, IPlayerUpdateObserver, IPlayerSolidContactSource, IX1HighwayController, IMovieActorState
{
    // $82:E73E installs the highway's $37 assembly with the object
    // attributes and tile base from $7F:8335 and $7F:8235 respectively.
    internal const byte ObjectAttributes = 0x2E;
    internal const byte ObjectTileBase = 0x40;

    object IMovieActorState.DescribeMovieActor() => new
    {
        mode = Motion?.Mode,
        delay = Motion?.Delay,
        attributes = ObjectAttributes,
        palette = ObjectTileBase
    };

    public override byte? OriginalObjectPalette => (ObjectAttributes >> 1) & 7;

    void IX1HighwayController.Measure(ref XSharp.Engine.Timing.X1HighwayMainWork work, int x)
    {
        if (work.CollapsingRoad && Motion != null)
            work.RoadSection(x, Motion.Falling);
    }

    public delegate void CollapseEvent(HighwayCollapse source, [XSharp.Engine.IO.OutputValue] string variant);
    [Output("OnCollapse")] public event CollapseEvent? Collapse;
    [Property] public HighwayCollapseSection Section { get; set; }
    internal HighwayCollapseMotion? Motion { get; private set; }
    private bool priorSupport;
    private int[] surface = new int[8];
    private Vector cornerOffset;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        Engine.PrecacheEntityAssets<HighwayCollapseEffect>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Animating = Visible = KillOnOffscreen = false;
        Motion = new(Origin, Section);

        // Capture references to the two columns before a neighbor can open
        // them. Do not snap the slab back to the map grid during the fall.
        var anchor = Origin.RoundToFloor();
        cornerOffset = SurfaceCorner(anchor) - anchor;
        for (int i = 0; i < surface.Length; i++)
            surface[i] = Engine.World.ForegroundLayout.GetMapFrom(
                anchor + cornerOffset + CellOffset(i) + (8, 8))?.ID ?? -1;
    }

    internal static Vector SurfaceCorner(Vector anchor) =>
        Functions.GetMapLeftTop(Functions.GetMapCellFromPos(anchor.RoundToFloor() - (16, 32)));

    internal static Vector CellOffset(int index) => ((index & 1) * 16, (index >> 1) * 16);

    // Chips originate at Y -16..+12. The outer rows include transparent space.
    internal static int ChipCell(int piece, bool right) => 2 + (piece >> 2) * 2 + (right ? 1 : 0);

    public override void Render(IRenderTarget target)
    {
        if (!Alive || MarkedToRemove || !Visible || InvisibleOnNextFrame ||
            Motion is not { Falling: true } || Engine.ForegroundTilemap == null)
            return;

        var corner = Origin.RoundToFloor() + cornerOffset;
        var transform = XSharp.Math.Geometry.Matrix.Scaling((float)Engine.DrawScale);
        for (int i = 0; i < surface.Length; i++)
        {
            int id = surface[i];
            if (id >= 0)
                Engine.TryRenderRegion(Engine.ForegroundTilemap, Engine.World.ForegroundLayout.Palette, FadingControl,
                    new Box(id % 32 * 16, id / 32 * 16, 16, 16), corner + CellOffset(i), transform);
        }
    }

    protected override Box GetHitbox() => new(-12, -28, 24, 56);
    protected override void DoPhysics() { }

    void IPlayerUpdateObserver.BeforePlayerUpdate(Player player) => priorSupport = player.Landed;
    void IPlayerUpdateObserver.AfterPlayerMotion(Player player) { }

    PlayerSolidContact IPlayerSolidContactSource.GetPlayerSolidContact(Player player)
    {
        if (Motion is not { Falling: true } m || player.NoClip)
            return default;
        var blocked = (m.PlayerContact & 15) switch
        {
            1 => Direction.LEFT, 2 => Direction.RIGHT, 4 => Direction.DOWN, 8 => Direction.UP, _ => Direction.NONE
        };
        var wall = (m.PlayerContact & 0xC0) switch
        {
            0xC0 => Direction.LEFT, 0x80 => Direction.RIGHT, _ => Direction.NONE
        };
        return new(blocked, wall);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Motion is not { } m)
            return;
        // $82:E73E sets up a placement without dispatching the next state.
        if (FrameCounter > 0)
        {
            var player = Engine.Player is { Alive: true, NoClip: false } x ? x : null;
            bool supported = Engine.UpdatePlayerPhysicsBeforeActors ? priorSupport : player?.Landed == true;
            byte previous = m.Delay;
            m.Advance(player?.Hitbox.RoundOriginToFloor(), supported, MaterialAt, Fracture, PublishPatch);
            if (previous == 0 && m.Delay != 0)
                Engine.PlayNativeSound(OriginalGame.X1, 0x22, "Highway cracking", GetType().FullName);
            if (player != null && m.PlayerDisplacement != Vector.NULL_VECTOR)
                player.Origin += m.PlayerDisplacement;
            Origin = m.Origin;
            Velocity = (0, FixedSingle.FromSubpixels(-m.Upward));
            // $82:E79A uses $82:80B4 for submission. Movement and rider
            // contact continue until the wider $82:806E test below fails.
            Visible = m.Falling && RoadAttacker.InDisplayWindow(Engine, Origin);
        }

        // $82:806E uses the preceding camera before this update's scroll.
        if (Engine.Camera is { } camera)
        {
            var view = Engine.WorldCameraLeftTop;
            int dx = Origin.X.Floor() - view.X.Floor(), dy = Origin.Y.Floor() - view.Y.Floor();
            if (dx < -64 || dx >= camera.Width.Floor() + 64 || dy < -64 || dy >= camera.Height.Floor() + 64)
            {
                if (m.Falling)
                    Kill();
                else
                    RetireForProximity();
            }
        }
    }

    private static byte MaterialAt(Vector position) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(position + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    private void Fracture(bool right, bool initial)
    {
        var anchor = Origin.RoundToFloor();
        if (initial)
            HighwayCollapseEffect.Emit(anchor, false, 2, right);
        // $82:EA5C chooses the entire burst before allocating any fragments.
        byte random = (byte)Engine.RNG.NextValue();
        for (int i = 0; i < 8; i++)
            if (!HighwayCollapseEffect.Emit(anchor + (right ? 16 : -16, -16 + 4 * i), true,
                HighwayCollapseEffectMotion.DebrisVariant(random, i), false, surface[ChipCell(i, right)]))
                break;
    }

    // $86:DA39 and $84:8011. The offset is relative to the anchor the
    // controller passes to the patch, before splitting rows across pages.
    internal static (string Variant, int Offset, int Width) Patch(int id) => id switch
    {
        3 or 4 or 5 => ("Single", 0, 4),
        6 => ("Open", 0, 8),
        7 => ("Right", 0, 6),
        8 => ("RightPair", 0, 4),
        9 => ("Left", 32, 6),
        10 => ("Both", 32, 4),
        11 => ("LeftPair", 64, 4),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };

    private void PublishPatch(int id, Vector position)
    {
        var patch = Patch(id);
        // Charge the issuing controller, even though the I/O queue applies
        // its map edit on the next pass.
        Engine.RecordX1HighwayPatch(position.X.Floor() + patch.Offset, patch.Width);
        Collapse?.Invoke(this, patch.Variant);
    }
}
