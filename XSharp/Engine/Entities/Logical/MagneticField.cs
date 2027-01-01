using System.Linq;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Optional X2 content owns the shared enemy pool.</summary>
public interface IX2MagneticTransferSource
{
    Entity StartMagneticTransfer(Vector position);
}

/// <summary>Area gravity, palette cycling and scrap emission driven by a camera placement.</summary>
[Entity("env_magnetic_field")]
public sealed class MagneticField : LogicalEntity
{
    [Property] public Box FieldBounds { get; set; }
    [Property] public bool Alternating { get; set; }
    [Property] public bool StartDownward { get; set; }
    [Property] public int InitialDelay { get; set; } = 10;
    [Property] public int DelayBeforeUp { get; set; } = 600;
    [Property] public int DelayBeforeDown { get; set; } = 600;
    [Property] public int UpwardDuration { get; set; } = 300;
    [Property] public int DownwardDuration { get; set; } = 300;
    [Property] public string UpwardPalette { get; set; }
    [Property] public string DownwardPalette { get; set; }

    private MagneticFieldControl control = new();
    private EntityReference<PaletteAnimation> palette;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<Entity> graphics;
    private bool initialized, ownsField;
    private MagneticPolarity applied;
    public MagneticPolarity Polarity => ownsField && Enabled && Alive && !MarkedToRemove ? control.Polarity : MagneticPolarity.Off;
    public int EmissionDelay => control.EmissionDelay;
    public int ColorFrame => palette?.Target?.AnimationFrame ?? 0;
    public int ColorTime => palette?.Target?.Remaining ?? 0;
    public override bool UpdateAfterCamera => true;
    public bool HasX2Slot => CameraEventSlotAddress is >= 0x1818 and < 0x1D18 &&
        Engine.CurrentGame == Content.OriginalGame.X2;
    public override int ControllerPriority => HasX2Slot ? 200 + (CameraEventSlotAddress - 0x1818) / 32 : 200;

    // The camera wrote the integer position over the recycled record.
    // Restoring the placement again would erase both retained fractions.
    protected override bool RestorePropertyOnSpawn(string name) =>
        (name != nameof(Origin) || !HasX2Slot) && base.RestorePropertyOnSpawn(name);

    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<PaletteAnimation>();
        Engine.PrecacheEntityAssets<MagneticScrap>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        initialized = ownsField = false;
        applied = MagneticPolarity.Off;
        palette = null;
        graphics = null;
        control.Reset(StartDownward, InitialDelay);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || Engine.Player is not { Alive: true } player ||
            Engine.EntityLayout(player) != Engine.EntityLayout(this))
        {
            Release();
            return;
        }
        if (!initialized)
        {
            // $08:DEB4 excludes this record. A duplicate entrance cannot
            // restart an active cycle or clear another emitter's palette.
            if (Engine.Entities.OfType<MagneticField>().Any(other => other != this && other.ownsField &&
                other.Alive && !other.MarkedToRemove && Engine.EntityLayout(other) == Engine.EntityLayout(this)))
            {
                Kill();
                return;
            }
            initialized = ownsField = true;
            return;
        }
        int x = player.Origin.X.Floor();
        if (!MagneticFieldControl.InRange(FieldBounds, x, player.Origin.Y.Floor()))
        {
            Release();
            Kill();
            return;
        }

        bool entering = !Alternating && applied == MagneticPolarity.Off || Alternating && control.Remaining == 1;
        bool emit = control.Step(Alternating, UpwardDuration, DelayBeforeDown, DownwardDuration, DelayBeforeUp);
        int gravity = control.Gravity(FieldBounds, x);
        int value = gravity == 64 ? 0 : gravity;
        if (player.FieldGravity != value) player.FieldGravity = value;
        if (entering) ApplyPalette(control.NextPolarity);
        if (emit) Emit(x);
    }

    private void Emit(int playerX)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES ||
            Engine.Entities.OfType<MagneticScrap>().Count(e => e.IsSmallEffect && !e.MarkedToRemove) >= 32) return;
        var kind = control.Choose(Engine.RNG.NextValue);
        bool heavy = kind == MagneticDebris.Heavy;
        // Heavy pieces compete with shots already owned by the optional X2 module.
        var projectiles = heavy && Engine.UseOriginalObjectSlots
            ? Engine.Entities.OfType<IX2ProjectileSlotSource>().FirstOrDefault() : null;
        var slots = !Engine.UseOriginalObjectSlots || projectiles != null ? null : heavy
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8)
            : SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (projectiles is { HasFreeProjectileSlot: false } || slots is { Pool.HasFree: false } ||
            Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        if (MagneticFieldControl.ChooseX(FieldBounds, playerX, Engine.RNG.NextValue) is not int x) return;
        if (!Engine.Entities.TryCreate<MagneticScrap>(out var reference)) return;
        var scrap = reference.Target;
        bool up = Polarity == MagneticPolarity.Up;
        Vector origin = new(x, up ? FieldBounds.Bottom : FieldBounds.Top);
        if (slots != null || projectiles != null)
        {
            if (!(projectiles != null ? projectiles.ReserveProjectile(scrap, out var slot) : slots.TryReserveUntilDeath(scrap, out slot)))
                throw new System.InvalidOperationException("Magnetic scrap allocation changed.");
            scrap.CameraEventSlotAddress = slot.Address;
            origin = slot.ApplyFractions(origin);
        }
        scrap.Begin(this, kind, origin, up);
        scrap.Spawn();
    }

    private void ApplyPalette(MagneticPolarity direction)
    {
        if (direction == applied) return;
        if (palette?.Target is { } old)
        {
            // $29:D2DA restores the three neutral colors (frame zero).
            old.RestoreFirstFrame();
            old.Kill();
            palette = null;
        }
        // $29:D2F1 clears the short slot, then the large one.
        graphics?.Target?.Kill();
        graphics = null;
        applied = direction;
        if (direction == MagneticPolarity.Off) return;
        string path = direction == MagneticPolarity.Up ? UpwardPalette : DownwardPalette;
        if (string.IsNullOrWhiteSpace(path) || Engine.LevelPalettePrograms == null ||
            !Engine.LevelPalettePrograms.TryGetValue(path, out var data)) return;
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<PaletteAnimation>(out var reference)) return;
        var actor = reference.Target;
        actor.Program = path;
        actor.Prepare(data);
        actor.Origin = Origin;
        if (slots != null && slots.TryReserveUntilDeath(actor, out var slot))
        {
            actor.CameraEventSlotAddress = slot.Address;
            actor.Origin = slot.ApplyFractions(Origin);
            if (HasX2Slot) actor.ScheduleX2SmallPalette(CameraEventSlotAddress);
        }
        palette = reference;
        actor.Spawn();
        // $29:D22F runs only after the palette reservation succeeds.
        // Failure of the enemy allocator leaves the palette in place.
        if (HasX2Slot && actor.CameraEventSlotAddress != 0 &&
            Engine.Entities.OfType<IX2MagneticTransferSource>().FirstOrDefault()?.StartMagneticTransfer(Origin) is { } task)
            graphics = Engine.Entities.GetReferenceTo<Entity>(task);
    }

    private void Release()
    {
        if (!ownsField) return;
        ownsField = initialized = false;
        if (Engine.Player is { } player) player.FieldGravity = 0;
        ApplyPalette(MagneticPolarity.Off);
        control.Reset(StartDownward, InitialDelay);
    }

    protected override void OnDeath()
    {
        Release();
        base.OnDeath();
    }
}
