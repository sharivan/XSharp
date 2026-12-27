using System;
using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>A relative foreground edit owns a type-2 slot for two controller visits.</summary>
[Entity]
public sealed class X1ForegroundEdit : LogicalEntity, IMovieActorState
{
    [XSharp.Serialization.Serializable]
    private readonly record struct MapWrite(Vector Position, string Tilemap, string Replacements);

    private readonly List<MapWrite> writes = [];
    private long firstOutput, endOutput;
    private byte phase;
    internal byte Patch { get; private set; }
    // $83:FE44 uses the saved coordinates for the relative mode.
    internal byte Mode => 0;

    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    object IMovieActorState.DescribeMovieActor() => new { phase, mode = Mode, patch = Patch };

    // $83:FE75 reserves the first vacant event while the deck or wreck
    // still owns its original slot. Failure drops this edit without retry.
    public static void Request(byte patch, Vector origin, Action publish)
    {
        ArgumentNullException.ThrowIfNull(publish);
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X1)
        {
            publish();
            return;
        }
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var events = CameraEventSpawner.X1EventSlots(Engine);
        if (!events.Pool.HasFree || !Engine.Entities.TryCreate<X1ForegroundEdit>(out var reference))
            return;

        var edit = reference.Target;
        if (!events.TryReserveUntilDeath(edit, out var slot))
            throw new InvalidOperationException("X1 event slot changed during foreground reservation.");
        edit.CameraEventSlotAddress = slot.Address;
        edit.Origin = origin.RoundToFloor();
        edit.Patch = patch;
        edit.Spawn();

        // An output may be delivered after its emitter was removed. The
        // existing queue sequence keeps each request bound to its own calls.
        var outputs = Engine.LevelOutputs;
        edit.firstOutput = outputs.NextOutputSequence;
        publish();
        edit.endOutput = outputs.NextOutputSequence;
    }

    // The first write follows the authored level I/O path. Keep its resolved
    // offset and data, without firing the source's other outputs a second time.
    internal static void RememberWrite(Vector position, string tilemap, string replacements)
    {
        if (Engine.CurrentGame != OriginalGame.X1 || !Engine.UseOriginalObjectSlots ||
            Engine.EntityOutputs.ImmediateOutputSequence is not long call ||
            !ReferenceEquals(Engine.EntityOutputs, Engine.LevelOutputs))
            return;

        for (var actor = Engine.Entities.FirstEntity; actor != null; actor = actor.next)
            if (actor is X1ForegroundEdit { Alive: true, MarkedToRemove: false } edit &&
                edit.phase == 1 && call >= edit.firstOutput && call < edit.endOutput)
            {
                edit.writes.Add(new(position, tilemap, replacements));
                return;
            }
    }

    // $80:F667 -> $83:FE44. The first visit advances +1. On the next
    // visit $84:8011 runs again before $82:8398 releases the slot.
    internal void Dispatch()
    {
        if (phase == 0)
        {
            phase = 1;
            return;
        }
        foreach (var write in writes)
            MapPatch.Write(write.Position, write.Tilemap, MapPatch.Parse(write.Replacements));
        Kill();
    }
}
