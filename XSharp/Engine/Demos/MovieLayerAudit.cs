using System;
using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Engine.Demos;

/// <summary>Read-only comparison for the desktop clip adapters. OBJ priority
/// describes a plane. The position within the draw list is not an OAM index.</summary>
public sealed class MovieLayerAudit
{
    public sealed record Difference(int Frame, int Address, int Native, int Managed);
    public sealed class Counts
    {
        public int Equal { get; private set; }
        public int Different { get; private set; }
        public int Unavailable { get; private set; }
        public Difference FirstDifference { get; private set; }
        public int? FirstUnavailable { get; private set; }

        internal void Observe(int frame, int address, int? native, int? managed)
        {
            if (native == null || managed == null)
            {
                Unavailable++;
                FirstUnavailable ??= frame;
            }
            else if (native == managed)
                Equal++;
            else
            {
                Different++;
                FirstDifference ??= new(frame, address, native.Value, managed.Value);
            }
        }
    }

    private readonly Dictionary<Sprite, BaseEngine.MovieDraw> queues = new(ReferenceEqualityComparer.Instance);
    private int currentFrame = -1;

    public Counts Player { get; } = new();
    public Counts MatchedObjects { get; } = new();
    public string Scope => "Live OBJ priority of X and explicitly matched sprites. Tile priority masks and per-piece OAM order require separate PPU observations.";

    public void ObserveFrame(int frame, OriginalGame game, ReadOnlySpan<byte> memory, BaseEngine engine)
    {
        if (frame < 0 || currentFrame >= 0 && frame != currentFrame + 1)
            throw new ArgumentOutOfRangeException(nameof(frame));
        if (!memory.IsEmpty && memory.Length != 8192)
            throw new ArgumentException("Expected the complete low WRAM record.", nameof(memory));
        int address = game switch
        {
            OriginalGame.X1 => 0xBA8,
            OriginalGame.X2 or OriginalGame.X3 => 0x9D8,
            _ => throw new ArgumentOutOfRangeException(nameof(game))
        };
        currentFrame = frame;
        engine.ObserveMovieDrawQueues(queues);
        bool active = !memory.IsEmpty && memory[address + 1] == 2 && engine.Demo.PlayerDispatched;
        Player.Observe(frame, address, active ? (memory[address + 17] >> 4) & 3 : null, Priority(engine.Player));
    }

    /// <summary>Only after unique slot ownership and dispatch have been checked.</summary>
    public void ObserveMatched(int address, ReadOnlySpan<byte> slot, Sprite actor)
    {
        if (currentFrame < 0 || address <= 0 || slot.Length <= 17 || address > 8192 - slot.Length)
            throw new ArgumentException("Expected a matched object in the current frame.");
        bool submitted = slot[0] != 0 && slot[1] != 0 && (slot[14] & 0x80) != 0;
        MatchedObjects.Observe(currentFrame, address, submitted ? (slot[17] >> 4) & 3 : null, Priority(actor));
    }

    private int? Priority(Sprite sprite) =>
        sprite is { Alive: true, Visible: true, Spawning: false, MarkedToRemove: false } &&
        queues.TryGetValue(sprite, out var draw) && draw.Group == "actors" ? draw.Layer + 2 : null;
}
