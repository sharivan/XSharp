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
    private bool x3;

    // The object submission lists are front-to-back. The renderer paints
    // back-to-front. Do not interpret an entity index as an OAM slot.
    private readonly record struct Submission(int Address, int Plane, int? Group, int? Order);
    private readonly List<Submission> matched = new();
    private readonly Dictionary<(int Group, int Address), int?> positions = new();

    public Counts Player { get; } = new();
    public Counts MatchedObjects { get; } = new();
    public Counts SameLayerOrder { get; } = new();
    public int? FirstOrderPeerAddress { get; private set; }
    public string Scope => "Live OBJ planes and relative submission order for matched visible actors. " +
        "One means the recorded actor is in front of its peer. Tile masks and individual OAM pieces require a PPU capture.";

    private void ReadLists(OriginalGame game, ReadOnlySpan<byte> memory)
    {
        matched.Clear();
        positions.Clear();
        if (memory.IsEmpty) return;
        // X1 $80:D5F5/$D63B, X2 $00:D36D/$D3B3, X3 $03:8EB3/$8EF9.
        // The counters can be cleared at the frame boundary while the old
        // pointers remain intact. Only an active, unique prefix proves a tie.
        int counters = game == OriginalGame.X1 ? 0xE7 : 0xE8;
        int start = game == OriginalGame.X1 ? 0x920 : 0x700;
        for (int list = 0; list < 6; list++)
        {
            int count = memory[counters + list];
            if (count > 32) continue;
            int group = list < Sprite.PlayerDrawGroup ? list : list + 1;
            for (int i = 0; i < count; i++)
            {
                int offset = start + 64 * list + 2 * i;
                int address = memory[offset] | memory[offset + 1] << 8;
                if (!positions.TryAdd((group, address), i))
                    positions[(group, address)] = null;
            }
        }
    }

    private int? InFront(Submission current, Submission peer)
    {
        if (current.Group is not int a || peer.Group is not int b) return null;
        if (a != b) return a < b ? 1 : 0;
        if (positions.GetValueOrDefault((a, current.Address)) is not int x ||
            positions.GetValueOrDefault((b, peer.Address)) is not int y) return null;
        return x < y ? 1 : 0;
    }

    private void CompareOrder(int address, int plane, int? group, Sprite actor)
    {
        int? order = Priority(actor) == plane ? queues[actor].Order : null;
        var current = new Submission(address, plane, group, order);
        foreach (var peer in matched)
        {
            if (peer.Address == address || peer.Plane != plane) continue;
            int? original = InFront(current, peer);
            int? managed = order.HasValue && peer.Order.HasValue && order != peer.Order
                ? order > peer.Order ? 1 : 0 : null;
            if (original.HasValue && managed.HasValue && original != managed)
                FirstOrderPeerAddress ??= peer.Address;
            SameLayerOrder.Observe(currentFrame, address, original, managed);
        }
        matched.Add(current);
    }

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
        x3 = game == OriginalGame.X3;
        engine.ObserveMovieDrawQueues(queues);
        ReadLists(game, memory);
        bool active = !memory.IsEmpty && memory[address + 1] == 2 && engine.Demo.PlayerDispatched;
        Player.Observe(frame, address, active ? (memory[address + 17] >> 4) & 3 : null, Priority(engine.Player));
        if (active && memory[address + 14] != 0)
            CompareOrder(address, (memory[address + 17] >> 4) & 3, Sprite.PlayerDrawGroup, engine.Player);
    }

    /// <summary>Only after unique slot ownership and dispatch have been checked.</summary>
    public void ObserveMatched(int address, ReadOnlySpan<byte> slot, Sprite actor)
    {
        if (currentFrame < 0 || address <= 0 || slot.Length <= 17 || address > 8192 - slot.Length)
            throw new ArgumentException("Expected a matched object in the current frame.");
        bool submitted = slot[0] != 0 && slot[1] != 0 && (slot[14] & 0x80) != 0 &&
            !(x3 && slot.Length > 18 && slot[18] == 12);
        MatchedObjects.Observe(currentFrame, address, submitted ? (slot[17] >> 4) & 3 : null, Priority(actor));
        if (submitted)
            CompareOrder(address, (slot[17] >> 4) & 3, slot.Length > 18 ? Sprite.ObjectDrawGroup(slot[18]) : null, actor);
    }

    private int? Priority(Sprite sprite) =>
        sprite is { Alive: true, Visible: true, Spawning: false, MarkedToRemove: false } &&
        queues.TryGetValue(sprite, out var draw) && draw.Group == "actors" ? draw.Layer + 2 : null;
}
