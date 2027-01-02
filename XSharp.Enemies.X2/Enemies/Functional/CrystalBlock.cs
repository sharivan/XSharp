using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum CrystalAction { Wait, Shake, Left, Right, Fall, Land, Install, Finish, Retire }

/// <summary>$05:91BF. A map-backed solid becomes an OBJ on release. Its
/// four routes use strict player and endpoint comparisons in whole pixels.</summary>
internal sealed class CrystalBlock : X2RoomEnemy, IPlayerSolidContactSource
{
    internal const string SheetName = "X2.CrystalBlock";
    private static readonly int[] Gates = [1712, 3222, 4624, 4880];
    private static readonly int[] IntermediateX = [4640, 4528, 4480];
    private static readonly Vector[] Bursts = [(4560, 976), (4472, 944), (4416, 1056)];
    protected override string Sheet => SheetName;
    private Direction contact, wall;
    private int timer, scalar, section;
    private bool integrated;
    internal ushort Pattern { get; private set; }
    internal CrystalAction Action { get; private set; }

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/CrystalBlock.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectBank(path, [SheetName], 47, 5, 0, 0, 96, 1);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        Engine.PrecacheEntityAssets<CrystalImpact>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (subtype >= Gates.Length) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var block = engine.Entities.Create<CrystalBlock>(new { Origin = origin }).Target;
        block.Pattern = subtype;
        block.Place();
        return block;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Pattern == 1 ? Direction.RIGHT : Direction.LEFT;
        if (Engine.GetPaletteByName(SheetName) != null) PaletteName = SheetName;
        Action = CrystalAction.Wait;
        timer = scalar = section = 0;
        contact = wall = Direction.NONE;
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, wall);
    protected override Box GetHitbox() => new(-32, -49, 64, 80);

    protected override void OnThink()
    {
        base.OnThink();
        if (Action == CrystalAction.Retire)
        {
            Kill();
            return;
        }
        var camera = Engine.Camera;
        var player = Engine.Player;
        var previous = PixelOrigin;
        contact = X2MovingSolid.Probe(player, previous - (0, 9), 32, 40, out var correction, out wall);
        if (contact != Direction.NONE) player.Origin += correction;
        integrated = false;
        switch (Action)
        {
            case CrystalAction.Wait:
                if (X2ActorCulling.IsOutsideCamera(previous.X.Floor(), previous.Y.Floor(), camera.Left.Floor(), camera.Top.Floor()))
                {
                    RetireForProximity();
                    return;
                }
                if (player is { Alive: true } && player.Origin.X.Floor() > Gates[Pattern])
                {
                    CrystalTerrain.RemoveBlock(Engine, previous, Pattern == 1);
                    Action = CrystalAction.Shake;
                    timer = 48;
                }
                break;
            case CrystalAction.Shake:
                if (--timer == 0)
                {
                    Action = Pattern == 1 ? CrystalAction.Fall : CrystalAction.Left;
                    Burst(previous + (Pattern == 1 ? 31 : -31, 36));
                }
                else if ((timer & 1) != 0)
                    Origin += ((previous.X.Floor() ^ 2) - previous.X.Floor(), 0);
                break;
            case CrystalAction.Left:
            case CrystalAction.Right:
                Slide();
                break;
            case CrystalAction.Fall:
                Drop();
                break;
            case CrystalAction.Land:
                Action = Pattern switch { 0 => CrystalAction.Finish, 1 => CrystalAction.Right, _ => CrystalAction.Install };
                scalar = 0;
                break;
            case CrystalAction.Install:
                CrystalTerrain.InstallBlock(Engine, previous, Pattern == 1);
                goto case CrystalAction.Finish;
            case CrystalAction.Finish:
                if (Visible) PlayNativeSound(0x22, "Crystal block stop");
                Action = CrystalAction.Retire;
                break;
        }

        if (integrated && contact != Direction.NONE && player.CheckCollisionWithWorld &&
            (contact == Direction.LEFT && player.WorldCollider.BlockedRight ||
             contact == Direction.RIGHT && player.WorldCollider.BlockedLeft))
            Hurt(player, 127);
        if (contact == Direction.DOWN)
        {
            player.Origin += PixelOrigin - previous;
            player.ResolveX2CarriedFloor();
        }
        ShowPose(0);
        Visible = X2ActorCulling.IsInsideLargeDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            camera.Left.Floor(), camera.Top.Floor());
    }

    private void Slide()
    {
        bool left = Action == CrystalAction.Left;
        int x = Origin.X.Floor();
        int end = Pattern switch { 0 => 1600, 1 => 3872, 2 => 4352, _ => 4896 };
        // $05:9268 checks <= on the left. $05:92A7 keeps moving on
        // equality on the right. Both test before the projection.
        if (left ? x <= end : x > end)
        {
            Origin += (end - x, 0);
            if (Pattern == 0)
            {
                CrystalTerrain.BreakSection(Engine, 0);
                Burst((1576, 1304));
            }
            CrystalImpact.Request(false);
            Action = Pattern is 0 or 2 ? CrystalAction.Fall : CrystalAction.Install;
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        Velocity = X2Cx4Geometry.Velocity(left ? 0x127 : 0x1D9, scalar);
        Origin += Velocity;
        integrated = true;
        scalar += 16;
        if (scalar >= 0x600) scalar = 0x500;
        if (Pattern != 2 || section >= IntermediateX.Length || Origin.X.Floor() > IntermediateX[section]) return;
        CrystalTerrain.BreakSection(Engine, section + 1);
        scalar = 0;
        Burst(Bursts[section++]);
    }

    private void Drop()
    {
        int end = Pattern switch { 0 => 1648, 1 => 880, _ => 1104 };
        if (Origin.Y.Floor() > end)
        {
            Origin += (0, end - Origin.Y.Floor());
            Velocity = Vector.NULL_VECTOR;
            CrystalImpact.Request(true);
            Action = CrystalAction.Land;
            return;
        }
        Velocity += (0, FixedSingle.FromSubpixels(64));
        Origin += Velocity;
        integrated = true;
    }

    private void Burst(Vector origin)
    {
        Scatter(origin, 9, 0);
        PlayNativeSound(0x2C, "Crystal block fracture");
        CrystalImpact.Request(false);
    }

    internal static void Scatter(Vector origin, int count, int stride)
    {
        // $05:9404 and $05:917F loop through zero. Each admitted
        // particle consumes a selector draw before any launch-speed draws.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        for (int i = count - 1; i >= 0 && pool.HasFree && Engine.Entities.TryCreate<X2EnemyDebris>(out var created); i--)
        {
            var piece = created.Target;
            if (!pool.TryAllocate(piece.Index, out var slot))
                throw new InvalidOperationException("The checked crystal debris slot became unavailable.");
            piece.AssignNativeSlot(slot);
            piece.FragmentSubtype = (byte)(0x85 + (Engine.RNG.NextValue() & 3));
            piece.Origin = origin + (i * stride, 0);
            piece.Spawn();
        }
    }
}
