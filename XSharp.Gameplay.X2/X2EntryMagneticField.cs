using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Levels;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Packaged $1B owner, its palette and graphics tasks,
/// and any fragments still active after the owner retires.</summary>
internal sealed class X2EntryMagneticField(X2MagneticFieldTask owner, Box bounds)
{
    internal X2MagneticFieldTask Owner => owner;
    private readonly List<X2Cx4SpriteRecord> submissions = new();
    internal X2SteadyMagneticField? Active { get; private init; }

    // $04:D889 reads resource $3A. The initial list is usable only
    // when its last job completed before the partial import.
    internal static X2ActorGraphics? InitialScrap(ReadOnlySpan<byte> ram)
    {
        if (ram[0x1FAD] != 1 || ram[0x40] != 0 || ram[0x1F18] != 0) return null;
        var loads = X2EntryObjectLoads.Read(1, 0);
        if (loads[^1].Load.Resource != ram[0x98]) return null;
        foreach (var job in loads)
        {
            var load = job.Load;
            if (load.Resource == 0x3A)
                return new(0x3B, (byte)(load.DestinationWord >> 4),
                    (byte)(0x20 | (load.DestinationWord >> 12) | (load.PalettePage >> 3)));
        }
        return null;
    }

    internal static X2EntryMagneticField? Read(BaseEngine engine, byte stage, X2MagneticFieldTask owner)
    {
        if (stage != 1 || owner.Subtype != 0) return null;
        MagneticField? field = null;
        foreach (var actor in engine.Entities.OfType<MagneticField>())
        {
            // The placement replaces the integer origin of a recycled slot.
            if (actor.Origin.X.Floor() != owner.X || actor.Origin.Y.Floor() != owner.Y) continue;
            if (field != null) return null;
            field = actor;
        }
        if (field is not { Alternating: false, StartDownward: false, InitialDelay: 10 }) return null;
        var box = field.FieldBounds;
        if (box.Left < 0 || box.Top < 0 || box.Right <= box.Left || box.Bottom <= box.Top ||
            box.Left != box.Left.Floor() || box.Top != box.Top.Floor() ||
            box.Right != box.Right.Floor() || box.Bottom != box.Bottom.Floor()) return null;
        if (field.UpwardPalette != "animations/palette-1C.json" ||
            !engine.CurrentLevelPackage.Entries.TryGetValue(field.UpwardPalette, out var program) ||
            program.Deserialize<PaletteAnimationData>() is not { } data)
            return null;
        return new(owner, box) { Active = new(owner, box, data) };
    }

    internal int Visit(X2NormalGameplayClock clock, X2EntryActors actors, ref ulong occupied,
        Span<byte> fractions, byte health, X2ActorGraphics? resident, Span<int> handlers,
        Span<X2Cx4SpriteRecord> behind, out int submitted)
    {
        var active = Active ?? throw new NotSupportedException("Missing the X2 field program.");
        var loader = clock.Loader;
        X2ActorGraphics Page() => loader.Attributes(0x3A) != 0
            ? new(0x3B, loader.TilePage(0x3A), loader.Attributes(0x3A))
            : resident ?? throw new NotSupportedException("Missing the X2 scrap page.");
        ushort x = (ushort)(clock.Player.Motion.XRaw >> 8), y = (ushort)(clock.Player.Motion.YRaw >> 8);
        submissions.Clear();
        int count = active.VisitChildren(true, ref occupied, fractions, clock.CameraX, clock.CameraY,
            x, y, health, loader.Queue, [], Page, clock.NextRandom, handlers, submissions);
        if (!owner.Retired)
        {
            handlers[count++] = active.VisitOwner(ref occupied, actors.Occupied, x, y, [], loader.Queue,
                clock.NextRandom, out byte? gravity);
            actors.SyncFieldGraphics(active);
            if (gravity.HasValue) clock.SetFieldGravity(gravity.Value);
        }
        count += active.VisitChildren(false, ref occupied, fractions, clock.CameraX, clock.CameraY,
            x, y, health, loader.Queue, [], Page, clock.NextRandom, handlers[count..], submissions);
        submitted = submissions.Count;
        for (int i = 0; i < submitted; ++i) behind[i] = submissions[i];
        return count;
    }

    internal int Visit(ref ulong occupied, ushort x, ushort y, X2GraphicsTransferQueue queue)
    {
        int clocks = owner.VisitEntry(occupied, x, y, bounds, queue);
        if (owner.Retired) occupied &= ~(1UL << owner.Slot);
        return clocks;
    }
}
