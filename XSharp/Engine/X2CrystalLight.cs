using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

/// <summary>Stage six, type 1 $27. The color clock starts just after
/// the hidden READY banner is allocated and keeps advancing while the player's clock is stopped.</summary>
internal sealed class X2CrystalLight : Entity, IX2CameraEffectPlacement
{
    internal int Phase { get; private set; }
    internal byte Red => Level(Phase, 48);
    internal byte Blue => Level(Phase - 217, 80);
    internal bool Active => Phase >= 0;

    // $02:E483 and $02:E4CA add $10 to a Q8 word. After the 60-visit
    // hold the fall includes a visit below zero, then rest.
    private static byte Level(int t, int rise) =>
        (byte)(System.Math.Clamp(System.Math.Min(t, 2 * rise + 60 - t), 0, rise) >> 4);

    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 200 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1818) / 32);
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override bool RestorePropertyOnSpawn(string name) =>
        (name != nameof(Origin) || CameraEventSlotAddress == 0) && base.RestorePropertyOnSpawn(name);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Phase = -1;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FreezingSprites || Engine.SpawningBlackScreen) return;
        // $00:9868 only allocates READY. $00:98B7 first visits the
        // resident $27 on the next update, before $33 writes any colors.
        if (!Active && Engine.ReadyHUD is { Alive: true, X2Opening: not null } ready &&
            ready.SimulationFrame == ready.SpawnFrame)
            return;
        if (!Active && Engine.AliveEntities.OfType<X2CrystalLight>().Any(other =>
            other != this && other.Alive && !other.MarkedToRemove && ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(other))))
        {
            Kill();
            return;
        }
        Phase = (Phase + 1) % 498;
    }
}

public abstract partial class BaseEngine
{
    private bool ConfigureCrystalLight()
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 6) return false;
        foreach (var entity in aliveEntities)
        {
            if (entity is not X2CrystalLight { Active: true } light || !entity.Alive ||
                entity.MarkedToRemove || IsInterfaceEntity(entity)) continue;
            if ((light.Red | light.Blue) == 0) return false;
            snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 1, light.Red, 0, light.Blue,
                snesWindowOne, snesWindowTwo);
            return true;
        }
        return false;
    }
}
