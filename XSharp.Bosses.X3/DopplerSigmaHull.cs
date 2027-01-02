using System.Collections.Generic;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public sealed partial class DopplerSigma : IBackgroundScrollSource
{
    private int revealX;

    public bool ControlsBackground => Kaiser && Alive && !MarkedToRemove;
    public bool BackgroundVisible => false;

    // $05:8B78 sets CGRAM 0 to $7210. Window 1 masks BG1 and BG2,
    // leaving the backdrop (and any visible OBJ) inside the beam.
    public XSharp.Graphics.Color? BackdropColor => WindowActor?.Control.Published == true
        ? new XSharp.Graphics.Color(128, 128, 224, 255) : null;
    public bool RepeatHorizontally => false;

    // $00:E28E adds half the foreground X and all of Y. $05:9A73/78
    // change the low bytes of the offsets on one 256x256 BG2 page.
    public Vector BackgroundCameraPosition
    {
        get
        {
            if (!Kaiser) return new(128, 0);
            var camera = Engine.Camera.LeftTop;
            int x = Opening.Combat ? Battle.BackgroundX : revealX;
            return new(((camera.X.Floor() >> 1) + x) & 255, (camera.Y.Floor() + Battle.BackgroundY) & 255);
        }
    }

    // The owner is temporarily in the suppressed list $0C while the
    // links spawn. Keep the $05:9A28 submission order (owner, 4, 0, 2)
    // and place high BG2 between the last two without adding an OBJ.
    internal int InsertBehindKaiser(IReadOnlyList<Sprite> sprites, bool behindPage)
    {
        for (int i = 0; i < sprites.Count; i++)
            if (sprites[i] == this ||
                sprites[i] is DopplerSigmaPart { Kind: not 2 } part && part.Body == this ||
                behindPage && sprites[i] is DopplerSigmaHull hull && hull.Body == this)
                return i;
        return -1;
    }

    // $05:999D restores the target row only. BG2 and the linked OBJ are
    // still black through message $33 and its post-dialogue countdown.
    // The page keeps scrolling while hidden, ready for the common fade.
    internal bool HullVisible => ControlsBackground && !KaiserLinksHeld &&
        (Opening.Action >= 10 || Opening.Combat) && (!Closing || PartsVisible);
}

/// <summary>$05:9A6E changes BG2's tilemap. The 32-column page wraps
/// horizontally independently of the body and the three OBJ links.</summary>
public sealed class DopplerSigmaHull : Sprite, IMovieActorState
{
    private EntityReference<DopplerSigma> owner;
    private int repeat;
    public override byte? OriginalObjectPalette => 4;
    protected override bool UsesX3BackgroundPage => true;
    internal DopplerSigma Body => owner?.Target;
    // Both repeats must use this visit's scroll even if unrelated
    // entities have freed a lower host slot.
    public override int ControllerPriority => 1;
    protected override int GetSpawnPriority(IReadOnlyList<Sprite> sprites) =>
        Body?.InsertBehindKaiser(sprites, behindPage: false) ?? base.GetSpawnPriority(sprites);
    protected override byte? OriginalObjectQueue => null;
    object IMovieActorState.DescribeMovieActor() => new
    {
        plane = "BG2", page = 0x5800, repeat, offset = owner?.Target?.BackgroundCameraPosition
    };

    [Precache]
    internal static void Precache() { }

    internal static void Attach(DopplerSigma body)
    {
        for (int i = 0; i <= 1; i++)
        {
            if (!Engine.Entities.TryCreate<DopplerSigmaHull>(out var reference)) return;
            var hull = reference.Target;
            hull.repeat = i;
            hull.Layer = body.Layer;
            hull.owner = Engine.Entities.GetReferenceTo(body);
            hull.Origin = body.Origin;
            hull.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DopplerSigma.BackgroundSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Visible = Animating = false;
        CanGoOutOfMapBounds = true;
        UpdatePosition();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    protected override void OnThink()
    {
        base.OnThink();
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Kaiser: true } body)
        {
            Kill();
            return;
        }
        // Scanline y reads BG2 y + 1, independently of the OBJ row.
        // The current shake is applied at draw time. Retaining the previous
        // sample here would shift the page on each intervening still frame.
        PlaceWithoutCollision(Engine.Camera.LeftTop.RoundToFloor() - body.BackgroundCameraPosition + (256 * repeat, -1));
        Visible = body.HullVisible;
    }
}
