using System;
using System.Linq;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Shares a bounded native object pool between optional content modules without dependencies between them.</summary>
public sealed class SnesObjectPoolController : Entity
{
    private SnesObjectSlotPool pool;
    public int StartAddress { get; set; }
    public int SlotSize { get; set; }
    public int Capacity { get; set; }
    public SnesObjectSlotPool Pool => pool ??= new(StartAddress, SlotSize, Capacity);
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnSpawn() { base.OnSpawn(); KillOnOffscreen = false; CheckTouchingEntities = false; }

    public static SnesObjectPoolController GetOrCreate(BaseEngine engine, int startAddress, int slotSize, int capacity)
    {
        ArgumentNullException.ThrowIfNull(engine);
        // Validate before allocating an entity or mutating a content module.
        var validated = new SnesObjectSlotPool(startAddress, slotSize, capacity);
        foreach (var candidate in engine.Entities.OfType<SnesObjectPoolController>())
        {
            if (candidate.StartAddress == startAddress && candidate.SlotSize == slotSize && candidate.Capacity == capacity) return candidate;
            if (startAddress < candidate.StartAddress + candidate.SlotSize * candidate.Capacity && candidate.StartAddress < startAddress + slotSize * capacity)
                throw new InvalidOperationException("Native object pool ranges must not overlap.");
        }
        SnesObjectPoolController controller = engine.Entities.Create<SnesObjectPoolController>(new { StartAddress = startAddress, SlotSize = slotSize, Capacity = capacity });
        controller.pool = validated; controller.Spawn(); return controller;
    }
}
