using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

/// <summary>One entry in native directory order. Linked includes the retained $87 marker.</summary>
internal readonly record struct X3EventMarker(ushort X, ushort Y, byte Family, byte Selector, byte Parameter,
    bool Linked = false);

internal readonly record struct X3EventAllocation(int Slot, int Link, ushort X, ushort Y, byte Selector, byte Parameter);
internal sealed record X3EventWork(int CpuMasterCycles, int Columns, int Reads, int Checks, int Searches,
    IReadOnlyList<X3EventAllocation> Allocations);
internal sealed record X3EventTaskResume(X3EventWork Events, X3MeterWork Meters, X3SpriteTaskResume Sprites);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// X3 USA, $00:9C54 after camera scrolling. Supply the complete stage
    /// directory with the live links. A new placement can reuse a recorded
    /// pointer, but does not add another entry to this pass's sprite lists.
    /// Follow ordinary gameplay through the pause check and the next pad.
    /// </summary>
    public static X3EventTaskResume ResumeFromCameraEvents(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<X3EventMarker> directory, ReadOnlySpan<byte> tilePayloads, X3PadSample admitted,
        X3PadSample discarded = default, X3Cx4BusyReads waits = default, bool? portReady = null,
        X3Cx4Program? program = null)
    {
        byte[] state = memory.ToArray();
        var path = new X3TaskReturnClock(clock, state, discarded.First, discarded.Second, Entry.CameraEvents, 0x13B);
        var transfers = path.PlanNormal(tilePayloads, admitted, portReady);
        var work = path.SubmitFromCameraEvents(state, directory, waits, program);
        return new(work.Events, work.Meters, work.Sprites.WithTask(path.Resume(transfers, admitted)));
    }

    /// <summary>
    /// End at $00:8131 when there is no next controller sample. The caller
    /// must supply a task that can finish before the next interrupt.
    /// </summary>
    public static X3TaskReturn AcknowledgeFromCameraEvents(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<X3EventMarker> directory, X3Cx4Program program)
    {
        byte[] state = memory.ToArray();
        var path = new X3TaskReturnClock(clock, state, 0, 0, Entry.CameraEvents, 0x13B);
        path.SubmitFromCameraEvents(state, directory, default, program);
        var result = path.Yield();
        if (result.Interrupt.HasValue || !result.PostCleared)
            throw new NotSupportedException("The task needs a subsequent controller sample.");
        return result;
    }

    private (X3EventWork Events, X3MeterWork Meters, X3SpriteSubmission Sprites) SubmitFromCameraEvents(
        byte[] state, ReadOnlySpan<X3EventMarker> directory, X3Cx4BusyReads waits, X3Cx4Program? program,
        int? minimumDeviceCycles = null)
    {
        int records = ValidateLists(waits, program);
        ValidateMeters();
        if (state[0x1F4F] == 0 && (state[0xA56] & 1) == 0 &&
            (((state[0x1F5D] & 32) != 0 && state[0x9DA] != 0x76) || (state[0xA13] & 16) != 0))
            throw new NotSupportedException("The task leaves gameplay for a menu.");
        var scan = PlanEvents(directory, state);
        if (window != null && scan.Columns.Count != 0)
            throw new NotSupportedException("Dialogue during a placement scan needs its own bus steps.");
        CameraEvents(scan);
        PauseCheck();
        var events = new X3EventWork(cpu, scan.Columns.Count, scan.Reads, scan.Checks, scan.Searches,
            scan.Allocations.AsReadOnly());
        var meters = Meters();
        return (events, meters, SubmitToPoll(records, waits, program, meters.ReservedSprites & 255, minimumDeviceCycles));
    }

    private readonly record struct EventPool(int Start, int Stride, int Count, int Routine);
    private static EventPool Pool(int family) => family switch
    {
        0 => new(0x1518, 48, 16, 0x02D83F),
        1 => new(0x1818, 32, 40, 0x02D859),
        2 => new(0x1D18, 16, 16, 0x02D88D),
        3 => new(0x0D18, 64, 15, 0x02D8A7),
        _ => throw new NotSupportedException("Unknown X3 placement family.")
    };

    private readonly record struct EventHit(int Family, int Occupied);
    private sealed class EventColumn
    {
        public bool Outside;
        public int Misses;
        public bool TrailingMiss;
        public readonly List<EventHit> Hits = [];
    }

    // Preflight the whole scan before advancing the caller's clock. Resolve
    // the slot and link together so that a second visit sees the first result.
    private sealed class EventPlan
    {
        public readonly List<EventColumn> Columns = [];
        public readonly List<X3EventAllocation> Allocations = [];
        public int Reads, Checks, Searches, Occupied;

        public void Visit(int edge, int top, int height, ReadOnlySpan<X3EventMarker> directory,
            ReadOnlySpan<int> offsets, Span<bool> linked, byte[] state)
        {
            edge = unchecked((ushort)edge);
            var column = new EventColumn { Outside = edge >= 8192 };
            Columns.Add(column);
            if (column.Outside) return;
            int index = edge >> 5;
            for (int i = offsets[index]; i < offsets[index + 1]; i++)
            {
                X3EventMarker marker = directory[i];
                Reads++;
                if (unchecked((ushort)(marker.Y - top)) >= height)
                {
                    if (column.Hits.Count != 0)
                    {
                        column.TrailingMiss = true;
                        break;
                    }
                    column.Misses++;
                    continue;
                }
                Checks++;
                if (linked[i])
                {
                    column.Hits.Add(new(marker.Family, -1));
                    continue;
                }
                Searches++;
                var pool = Pool(marker.Family);
                int n = 0, slot = pool.Start;
                // $02:D832 tests both bytes, including a stale second byte.
                while (n < pool.Count && BinaryPrimitives.ReadUInt16LittleEndian(state.AsSpan(slot)) != 0)
                {
                    n++;
                    slot += pool.Stride;
                }
                column.Hits.Add(new(marker.Family, n));
                Occupied += n;
                if (n == pool.Count) continue;
                linked[i] = true;
                ushort link = (ushort)(0xFA02 + 5 * i);
                state[slot] = 1;
                BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(slot + 5), marker.X);
                BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(slot + 8), marker.Y);
                state[slot + 10] = marker.Selector;
                state[slot + 11] = marker.Parameter;
                BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(slot + 12), link);
                Allocations.Add(new(slot, link, marker.X, marker.Y, marker.Selector, marker.Parameter));
            }
        }
    }

    private EventPlan PlanEvents(ReadOnlySpan<X3EventMarker> directory, byte[] state)
    {
        if (directory.Length > (0x10000 - 0xFA02) / 5)
            throw new ArgumentException("Event links exceed bank $7E.", nameof(directory));
        Span<int> offsets = stackalloc int[257];
        Span<bool> linked = stackalloc bool[directory.Length];
        int column = -1;
        for (int i = 0; i < directory.Length; i++)
        {
            var marker = directory[i];
            int next = marker.X >> 5;
            if (next < column || next >= 256 || marker.Family > 3)
                throw new ArgumentException("Expected X3 placements in column order.", nameof(directory));
            while (column < next) offsets[++column] = i;
            linked[i] = marker.Linked;
        }
        while (column < 256) offsets[++column] = directory.Length;

        var plan = new EventPlan();
        int x = Word(0x1E5D), y = Word(0x1E60), oldX = Word(0x1E7A), oldY = Word(0x1E7C);
        if (x >> 5 != oldX >> 5)
        {
            int edge = unchecked((short)(oldX - x)) < 0 ? x + 256 : x;
            plan.Visit(edge, y - 32, 288, directory, offsets, linked, state);
        }
        if (y != oldY)
        {
            int top = unchecked((short)(y - oldY)) < 0 ? y - 32 : y + 240;
            for (int i = -1; i < 9; i++)
                plan.Visit(x + 32 * i, top, 32, directory, offsets, linked, state);
        }
        // Preserve the single-edge limit even with 64 sprites and all
        // three CX4 waits at their bounds. Allow for eleven column heads
        // and the pause gate separately. This is a guard, never the timing.
        if (plan.Reads * 400 + plan.Searches * 2100 + plan.Occupied * 174 > 64000)
            throw new NotSupportedException("Placement scan may cross a second display edge.");
        return plan;
    }

    private void EventBranch(bool taken, int target, int next) =>
        Step(taken ? target : next, taken ? 22 : 16, taken ? 6 : 8);

    private void EventIdle(int next) => Step(next, 14, 6, implied: true);

    private void CameraEvents(EventPlan plan)
    {
        Step(0xDE3A, 46, stackDelta: -2);
        Step(0xDE3B, 22, stackDelta: -1);
        Step(0xDE3C, 30, stackDelta: -2);
        Step(0xDE3D, 22, stackDelta: -1);
        Step(0xDE3F, 22, 6);
        Step(0xDE42, 24);
        EventIdle(0xDE43);
        Step(0xDE46, 40);
        Step(0xDE49, 40);
        int x = Word(0x1E5D), y = Word(0x1E60), oldX = Word(0x1E7A), oldY = Word(0x1E7C);
        bool right = unchecked((short)(oldX - x)) < 0;
        int pc = right ? 0xDE61 : 0xDE4B;
        EventBranch(right, 0xDE61, 0xDE4B);
        Step(pc + 3, 24);
        Step(pc + 5, 32);
        Step(pc + 8, 40);
        Step(pc + 11, 24);
        Step(pc + 13, 32);
        bool same = x >> 5 == oldX >> 5;
        EventBranch(same, 0xDE8A, pc + 15);
        int column = 0;
        if (!same)
        {
            Step(pc + 18, 40);
            if (right)
            {
                EventIdle(0xDE74);
                Step(0xDE77, 24);
                Step(0xDE79, 32);
            }
            else
            {
                Step(0xDE5F, 32);
                Step(0xDE79, 22, 6);
            }
            Step(0xDE7C, 40);
            EventIdle(0xDE7D);
            Step(0xDE80, 24);
            Step(0xDE82, 32);
            Step(0xDE85, 24);
            Step(0xDE87, 32);
            VisitColumn(plan.Columns[column++], 0xDE8A);
        }
        Step(0xDE8D, 40);
        Step(0xDE90, 40);
        EventBranch(y == oldY, 0xDECF, 0xDE92);
        if (y != oldY)
        {
            bool down = unchecked((short)(y - oldY)) >= 0;
            pc = down ? 0xDEA4 : 0xDE94;
            EventBranch(down, 0xDEA4, 0xDE94);
            Step(pc + 3, 40);
            EventIdle(pc + 4);
            Step(pc + 7, 24);
            Step(pc + 9, 32);
            Step(pc + 12, 24);
            Step(pc + 14, 32);
            if (!down) Step(0xDEB2, 22, 6);
            Step(0xDEB5, 40);
            EventIdle(0xDEB6);
            Step(0xDEB9, 24);
            Step(0xDEBB, 32);
            Step(0xDEBE, 24);
            Step(0xDEC0, 32);
            while (column < plan.Columns.Count)
            {
                VisitColumn(plan.Columns[column++], 0xDEC3);
                Step(0xDEC5, 32);
                EventIdle(0xDEC6);
                Step(0xDEC9, 24);
                Step(0xDECB, 32);
                Step(0xDECD, 54);
                EventBranch(column < plan.Columns.Count, 0xDEC0, 0xDECF);
            }
        }
        Step(0xDED0, 28, stackDelta: 1);
        Step(0xDED1, 36, stackDelta: 2);
        Step(0xDED2, 28, stackDelta: 1);
        Step(0x9C57, 42, 6, stackDelta: 2);
    }

    private void VisitColumn(EventColumn column, int resume)
    {
        Step(0xDED3, 46, stackDelta: -2);
        Step(0xDED4, 22, stackDelta: -1);
        Step(0xDED6, 22, 6);
        Step(0xDED8, 16);
        Step(0xDED9, 22, stackDelta: -1);
        Step(0xDEDA, 28, stackDelta: 1);
        Step(0xDEDC, 22, 6);
        Step(0xDEDE, 32);
        Step(0xDEE1, 24);
        Step(0xDEE4, 24);
        EventBranch(!column.Outside, 0xDEE9, 0xDEE6);
        if (column.Outside)
            Step(0xDF9D, 24);
        else
            EventRecords(column);
        Step(0xDF9E, 28, stackDelta: 1);
        Step(resume, 42, 6, stackDelta: 2);
    }

    private void EventRecords(EventColumn column)
    {
        for (int pc = 0xDEEA; pc <= 0xDEEE; pc++) EventIdle(pc);
        Step(0xDEF1, 24);
        Step(0xDEF3, 32);
        Step(0xDEF5, 48);
        Step(0xDEF7, 32);
        Step(0xDEF9, 54);
        Step(0xDEFB, 54);
        Step(0xDEFD, 48);
        Step(0xDEFF, 32);
        Step(0xDF02, 24);
        Step(0xDF04, 32);
        // Seek until the first match. The next loop terminates on a miss.
        for (int n = 0; ; n++)
        {
            bool found = n == column.Misses;
            Step(0xDF06, 32);
            if (found && column.Hits.Count == 0)
            {
                Step(0xDF08, 16);
                Step(0xDF9D, 24);
                return;
            }
            Step(0xDF0B, 22, 6);
            Step(0xDF0D, 54);
            EventIdle(0xDF0E);
            Step(0xDF10, 32);
            Step(0xDF12, 32);
            EventBranch(found, 0xDF1E, 0xDF14);
            if (found) break;
            Step(0xDF16, 32);
            EventIdle(0xDF17);
            Step(0xDF1A, 24);
            Step(0xDF1C, 32);
            Step(0xDF04, 22, 6);
        }
        for (int n = 0; n < column.Hits.Count; n++)
        {
            EventHit hit = column.Hits[n];
            Step(0xDF20, 48);
            Step(0xDF23, 24);
            EventBranch(hit.Occupied < 0, 0xDF82, 0xDF25);
            if (hit.Occupied >= 0) EventSearch(hit);
            Step(0xDF84, 32);
            EventIdle(0xDF85);
            Step(0xDF88, 24);
            Step(0xDF8A, 32);
            Step(0xDF8C, 32);
            bool last = n + 1 == column.Hits.Count;
            EventBranch(last && !column.TrailingMiss, 0xDF9D, 0xDF8E);
            if (last && !column.TrailingMiss) return;
            Step(0xDF91, 24);
            Step(0xDF93, 54);
            EventIdle(0xDF94);
            Step(0xDF96, 32);
            Step(0xDF98, 32);
            EventBranch(last, 0xDF9D, 0xDF9A);
            if (!last) Step(0xDF1E, 24);
        }
    }

    private void EventSearch(EventHit hit)
    {
        EventIdle(0xDF26);
        EventIdle(0xDF27);
        Step(0xDF29, 54);
        Step(0xDF2B, 32);
        Step(0xDF2C, 22, stackDelta: -1);
        Step(0xDF2E, 22, 6);
        Step(0xDF30, 16);
        Step(0xDF31, 22, stackDelta: -1);
        Step(0xDF32, 28, stackDelta: 1);
        Step(0xDF34, 22, 6);
        Step(0xDF36, 48);
        Step(0xDF39, 24);
        EventIdle(0xDF3A);
        EventIdle(0xDF3B);
        Step(0x02D832, 62, stackDelta: -3);
        Step(0x02D834, 22, 6);
        var pool = Pool(hit.Family);
        int pc = pool.Routine;
        Step(pc, 46);
        Step(pc + 2, 22, 6);
        Step(pc + 5, 24);
        for (int n = 0; n < hit.Occupied; n++)
        {
            Step(pc + 8, 46);
            Step(pc + 10, 16);
            EventIdle(pc + 11);
            EventIdle(pc + 12);
            Step(pc + 15, 24);
            EventIdle(pc + 16);
            Step(pc + 19, 24);
            EventBranch(n + 1 < pool.Count, pc + 5, pc + 21);
        }
        if (hit.Occupied == pool.Count)
        {
            Step(pc + 23, 22, 6);
            Step(pc + 25, 16);
            Step(0xDF3F, 44, stackDelta: 3);
            Step(0xDF7F, 22, 6);
        }
        else
        {
            Step(pc + 8, 46);
            Step(0x02D8C1, 22, 6);
            Step(0x02D8C3, 22, 6);
            Step(0xDF3F, 44, stackDelta: 3);
            Step(0xDF41, 16);
            InstallEvent();
        }
        Step(0xDF81, 22, 6);
        Step(0xDF82, 28, stackDelta: 1);
    }

    private void InstallEvent()
    {
        Step(0xDF43, 22, 6);
        Step(0xDF44, 22, stackDelta: -1);
        Step(0xDF46, 16);
        Step(0xDF47, 22, stackDelta: -1);
        Step(0xDF48, 28, stackDelta: 1);
        Step(0xDF4A, 16);
        Step(0xDF4C, 40);
        Step(0xDF4D, 28, stackDelta: 1);
        Step(0xDF50, 24);
        for (int pc = 0xDF50; pc < 0xDF6E; pc += 6)
        {
            Step(pc + 2, 46);
            EventIdle(pc + 3);
            Step(pc + 6, 38);
        }
        Step(0xDF70, 46);
        Step(0xDF72, 16);
        Step(0xDF75, 38);
        Step(0xDF78, 52);
        Step(0xDF7A, 22, 6);
        Step(0xDF7C, 32);
        Step(0xDF7F, 46);
    }

    private void PauseCheck()
    {
        Step(0xA2FA, 46, stackDelta: -2);
        Step(0xA2FD, 32);
        EventBranch(memory[0x1F4F] != 0, 0xA36F, 0xA2FF);
        if (memory[0x1F4F] == 0)
        {
            Step(0xA302, 32);
            EventIdle(0xA303);
            bool locked = (memory[0xA56] & 1) != 0;
            EventBranch(locked, 0xA36F, 0xA305);
            if (!locked)
            {
                Step(0xA308, 32);
                Step(0xA30A, 16);
                Step(0xA30C, 16); // Live health validated before entering the scan.
                Step(0xA30F, 32);
                Step(0xA311, 16);
                bool pending = (memory[0x1F5D] & 32) != 0;
                EventBranch(!pending, 0xA323, 0xA313);
                if (pending)
                {
                    Step(0xA316, 32);
                    Step(0xA318, 16);
                    Step(0xA323, 22, 6);
                }
                Step(0xA326, 32);
                Step(0xA328, 16);
                Step(0xA36F, 22, 6);
            }
        }
        Step(0x9C5A, 42, 6, stackDelta: 2);
        Step(0xDD59, 46, stackDelta: -2);
    }
}
