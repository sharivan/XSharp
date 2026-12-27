using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum IcePhase { Supported, Falling, Destroy, Release }

/// <summary>$03:CB1F. A placed marker and its logical block have
/// independent coordinates. The foreground provides all stationary solidity.</summary>
internal sealed class IceBlock : X2ReinforcedBlock
{
    internal const string SheetName = "X2.IceBlock";
    protected override string Sheet => SheetName;
    private static readonly int[] Centers =
        [1584, 1616, 1648, 1680, 1712, 1744, 1776, 1808, 1552, 2256, 2512, 2512, 2512, 2512, 2480, 2480, 2448, 2448];
    internal ushort Selector { get; private set; }
    internal IcePhase Phase { get; private set; }
    private byte DamageStage
    {
        get => Dispatcher.Ice.Damage[Selector];
        set => Dispatcher.Ice.Damage[Selector] = value;
    }

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/IceBlock.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectBank(path, [SheetName], 37, 5, 0, 0, 64, 1);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (subtype >= Centers.Length || engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 6 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var block = engine.Entities.Create<IceBlock>(new { Origin = origin }).Target;
        block.Selector = subtype;
        block.Place();
        return block;
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        name != nameof(Origin) && base.RestorePropertyOnSpawn(name);

    protected override Box GetHitbox() => new(-15, -32, 30, 64);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (DamageStage >= 2 || Dispatcher.Ice.HasImported(Selector) || Engine.Entities.OfType<IceBlock>().Any(other =>
            other.Index != Index && other.Alive && !other.MarkedToRemove && other.Selector == Selector))
        {
            RetireForProximity();
            return;
        }
        Origin += (Centers[Selector] - Origin.X.Floor(), Dispatcher.Ice.Heights[Selector] - Origin.Y.Floor());
        Health = 8;
        Phase = IcePhase.Supported;
        CrystalTerrain.Ice(Engine, PixelOrigin, DamageStage);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Phase == IcePhase.Destroy)
        {
            CrystalTerrain.Ice(Engine, PixelOrigin, 2);
            Dispatcher.SpawnExplosion(PixelOrigin);
            RetireForProximity();
            return;
        }
        if (Phase == IcePhase.Release)
        {
            RetireForProximity();
            return;
        }
        var player = Engine.Player;
        if (player == null || System.Math.Abs(player.Origin.X.Floor() - PlacementX) >= 256 ||
            System.Math.Abs(player.Origin.Y.Floor() - PlacementY) >= 256)
        {
            HitResponse = HitResponse.IGNORE;
            Visible = false;
            Phase = IcePhase.Release;
            return;
        }

        bool wasFalling = Phase == IcePhase.Falling;
        HitResponse = HitResponse.IGNORE;
        Velocity += (0, FixedSingle.FromSubpixels(64));
        Origin += Velocity;
        // $03:CC1D clamps after integration. The stored limit does not
        // truncate this visit's motion.
        if (wasFalling && Velocity.Y > 4) Velocity = (0, 4);
        if (ProbeFloor(wasFalling ? 0 : 4))
        {
            if (wasFalling)
            {
                Dispatcher.Ice.Heights[Selector] = (ushort)Origin.Y.Floor();
                CrystalTerrain.Ice(Engine, PixelOrigin, DamageStage);
                PlayNativeSound(0x22, "Ice block landing");
                Phase = IcePhase.Supported;
            }
            else
            {
                Velocity = Vector.NULL_VECTOR;
                HitResponse = HitResponse.ACCEPT;
                CheckFirstWeapon();
                Visible = false;
                return;
            }
        }
        else if (!wasFalling)
        {
            CrystalTerrain.Ice(Engine, PixelOrigin, 2);
            Phase = IcePhase.Falling;
        }
        else if (OverlappingArmor() != null)
            Deplete();
        else
        {
            HitResponse = HitResponse.ACCEPT;
            CheckFirstWeapon();
        }

        if (Phase == IcePhase.Destroy) return;
        ShowPose(DamageStage);
        Visible = X2ActorCulling.IsInsideLargeDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    // All eighteen installed supports use flat cells. $08:CDE2 probes
    // center, left and right. $08:D261 preserves the fractional byte.
    private bool ProbeFloor(int lookahead)
    {
        if (Engine.World?.ForegroundLayout is not { } layout) return false;
        int y = Origin.Y.Floor() + 32 + lookahead;
        foreach (int side in (ReadOnlySpan<int>)[0, -15, 15])
        {
            Vector point = (Origin.X.Floor() + side, y);
            point += Consts.WORLD_OFFSET;
            if (!layout.BoundingBox.Contains(point) || layout.GetMapFrom(point)?.CollisionData.IsSolidBlock() != true)
                continue;
            Origin += (0, lookahead - (y & 15) - 1);
            return true;
        }
        return false;
    }

    protected override bool OnBreak()
    {
        if (AcceptShots) Deplete();
        return false;
    }

    private void Deplete()
    {
        PlayNativeSound(0x2C, "Ice block fracture");
        Fragments();
        InitializeHealth(8);
        DamageStage++;
        if (Phase == IcePhase.Supported) CrystalTerrain.Ice(Engine, PixelOrigin, DamageStage);
        if (DamageStage == 2)
        {
            DamageStage = 0xFF;
            Phase = IcePhase.Destroy;
            HitResponse = HitResponse.IGNORE;
            Visible = false;
        }
    }

    private void Fragments()
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        for (int i = 5; i >= 0 && pool.HasFree && Engine.Entities.TryCreate<X2EnemyDebris>(out var result); i--)
        {
            var chip = result.Target;
            if (!pool.TryAllocate(chip.Index, out var slot))
                throw new InvalidOperationException("The checked ice fragment slot became unavailable.");
            chip.AssignNativeSlot(slot);
            if (slot.Address != 0) pool.WriteRetainedWord(chip.Index, 0x0C, 0);
            chip.FragmentSubtype = (byte)(0xEF + i % 3);
            chip.Origin = PixelOrigin + (0, i >= 3 ? 16 : -16);
            chip.Spawn();
        }
    }
}
