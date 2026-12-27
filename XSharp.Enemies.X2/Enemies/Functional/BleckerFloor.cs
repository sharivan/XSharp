using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Stage 05 event $54. A spotlight releases the four placed floor sections.</summary>
internal sealed class BleckerFloor : CentipedeAlarmActor, IPlayerSolidContactSource
{
    private const string SheetName = "X2 Blecker Floor";
    private enum Phase { Initialize, Wait, Start, Delay, Fall, Release }

    private Phase phase;
    private int delay;
    private int animationTick;
    private Direction contact, wall;

    public ushort Selector { get; set; }
    public override byte? OriginalObjectPalette => 5;
    protected override string Sheet => SheetName;
    protected override Box GetHitbox() => new(-11, -11, 22, 22);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, wall);

    internal static Sprite Create(BaseEngine engine, ushort source, Vector origin)
    {
        if (source > 3) return null!;
        var floor = engine.Entities.Create<BleckerFloor>(new { Origin = origin, Selector = source }).Target;
        floor.Place(false);
        return floor;
    }

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/CentipedeFloor.bin";
        if (Engine.AssetExistsForPrecache(path)) Engine.PrecacheObjectBank(path, [SheetName], 18, 3, 0);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        Layer = 1; // $05:949C forces both OBJ priority bits.
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Phase.Initialize;
        delay = animationTick = 0;
        contact = wall = Direction.NONE;
        Velocity = Vector.NULL_VECTOR;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (phase == Phase.Initialize)
        {
            phase = Phase.Wait;
            return;
        }
        if (phase == Phase.Release)
        {
            Kill();
            return;
        }

        // $05:94BA checks the player before reading the alarm or the Y limit.
        var player = Engine.Player;
        contact = X2MovingSolid.Probe(player, Origin, 11, 11, out var push, out wall);
        if (contact != Direction.NONE) player.Origin += push;
        if (phase == Phase.Wait)
        {
            if (BleckerSpotlight.AlarmRaised(Engine)) phase = Phase.Start;
            return;
        }
        if (unchecked((ushort)Origin.Y.Floor()) > 528)
        {
            Visible = false;
            phase = Phase.Release;
            return;
        }

        if (phase == Phase.Start)
        {
            delay = 30;
            Velocity = (0, 4);
            phase = Phase.Delay;
        }
        else
        {
            animationTick = (animationTick + 1) % 14;
            if (phase == Phase.Delay)
            {
                if (--delay == 0)
                {
                    OpenFloor();
                    phase = Phase.Fall;
                }
            }
            else
            {
                var previous = PixelOrigin;
                Velocity += (0, 0.25);
                Origin += Velocity;
                if (contact == Direction.DOWN) player.Origin += PixelOrigin - previous;
            }
        }

        // $2F:BC90. The delay and the fall share animation one.
        Present(animationTick switch { < 5 => 0, < 7 => 1, < 12 => 2, _ => 1 });
    }

    private void OpenFloor()
    {
        // $05:955F sends selector + 3 to the absolute map program. The four
        // entries at $04:E3AD..E3D8 are independent of the object's Origin.
        if (Engine.CurrentLevelPackage is not { Game: OriginalGame.X2, Stage: 5 }) return;
        var position = new Vector(1056 + 16 * Selector, 432) + Consts.WORLD_OFFSET;
        var layout = Engine.World.ForegroundLayout;
        if (layout.GetSceneFrom(position) == null) return;
        int id = Selector switch { 0 => 100, 3 => 106, _ => 37 };
        try
        {
            var map = Engine.ResolveLevelMap("ForegroundTilemap", id);
            if (map?.CollisionData == CollisionData.UNKNOW0F) layout.SetMapLocal(position, map);
        }
        catch (ArgumentOutOfRangeException)
        {
            // An authored stage can omit the original map set.
        }
    }
}
