using System;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

internal sealed record X3StagingVisit(X3EventWork Events, X3MeterWork Meters, IReadOnlyList<X3SpriteCall> Records,
    X3Cx4Command Command, long YieldAt, long ClearedAt, long? GrantedAt, X3StagingTransfer? Transfer,
    X3TaskInterrupt Interrupt, X3NormalNmi Handler, byte TaskCounter, long NextPlayerAt);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// One object-group request, from its first camera scan until slot one
    /// releases it. The scene provides the active player, event links and
    /// competing uploads. The sequence owns the loader, final worker and
    /// their continuations. No saved descriptor or stack drives these visits.
    /// </summary>
    internal sealed class StagingSequence
    {
        private readonly X3Cx4Program program;
        private readonly byte stage;
        private readonly int start, end;
        private ObjectProgress progress;
        private X3StagingWorker? worker;
        private long limit;

        public int Cursor => progress.Cursor;
        public int Request => progress.Request;
        public int Produced => progress.Produced;
        public int Remaining => worker?.RemainingBytes ?? 0;
        public bool Released { get; private set; }
        public long? NextPlayerAt { get; private set; }

        public StagingSequence(X3Cx4Program program, byte stage, byte group)
        {
            this.program = program;
            this.stage = stage;
            (start, end) = StagingGroup(program.Image.Span, stage, group);
            if (start == end) throw new NotSupportedException("Expected a nonempty object group.");
            progress = new(start, -1, 0, 0, 0, 0, 0, false, 0);
        }

        public X3StagingVisit Advance(long cameraAt, ReadOnlySpan<byte> scene, ReadOnlySpan<X3EventMarker> directory,
            X3PadSample admitted, bool? portReady = null)
        {
            if (Released) throw new InvalidOperationException("The loader has already released its descriptor.");
            if (NextPlayerAt is long next && (cameraAt < next || cameraAt >= limit))
                throw new ArgumentException("Expected a scan in the next player visit.", nameof(cameraAt));
            if (scene.Length != 8192 || scene[0x1FAE] != stage)
                throw new ArgumentException("Expected a camera scan in the same stage.", nameof(scene));

            var phase = SnesNtscCpuClock.FromNonInterlacedPowerOn(cameraAt);
            var path = StagingCamera(phase, scene, directory, program, out var state, out var work);
            long yieldAt = path.clock.MasterCycles;
            long? granted = null;
            long cleared;
            X3TaskInterrupt vector;
            X3NormalNmi handler;
            byte counter;
            var saved = progress;
            var job = worker;
            X3StagingTransfer? transfer = null;
            if (saved.Cursor == end || job is { Retired: true })
            {
                transfer = TransferObject(program.Image.Span, state, start, end, saved, saved.Cursor == end);
                var task = path.TransferPost(transfer, admitted, portReady, out cleared);
                (vector, handler, counter) = (task.NormalInterrupt, task.NormalHandler, task.TaskCounter);
                saved = new(transfer.Record, saved.Request, transfer.Source, transfer.Consumed, transfer.Destination,
                    transfer.Attributes, transfer.Script, transfer.Boundary == X3StagingBoundary.ScriptMarker, saved.Produced);
                if (transfer.Boundary is X3StagingBoundary.NextResource or X3StagingBoundary.Released)
                    job = null;
            }
            else
            {
                int request = program.Image.Span[ObjectDirectory + saved.Cursor];
                var grant = path.Grant(saved.Cursor, request, !NextPlayerAt.HasValue, job != null);
                cleared = grant.PostClearedAt;
                granted = path.clock.MasterCycles;
                job = job?.CopyForAdvance() ?? X3StagingWorker.FromDirectory(program.Image.Span, request);
                var slice = job.Advance(path.clock);
                if (slice.Interrupt is { } accepted)
                {
                    if (slice.ResumeToDispatch is not int dispatch)
                        throw new NotSupportedException("The worker cannot suspend before retirement.");
                    var post = path.WorkerPost(dispatch, admitted, portReady, 0x13D);
                    (vector, handler, counter) = (accepted, post.NormalHandler, post.TaskCounter);
                }
                else
                {
                    var post = path.WorkerExit(admitted, portReady, 0x13D);
                    (vector, handler, counter) = (post.NormalInterrupt, post.NormalHandler, post.TaskCounter);
                }
                saved = saved with { Request = request, Produced = saved.Produced + (job.Retired ? job.ProducedBytes : 0) };
            }

            // Only the completed worker advances the shared output cursor.
            // The next event scan must still precede the next VBlank.
            var at = SnesNtscCpuClock.FromNonInterlacedPowerOn(vector.AcceptedAt);
            limit = at.MasterCycles - at.HorizontalMasterCycles + 262 * 1364 - (at.OddField ? 4 : 0);
            progress = saved;
            worker = job;
            Released = transfer?.Boundary == X3StagingBoundary.Released;
            NextPlayerAt = path.clock.MasterCycles;
            return new(work.Events, work.Meters, work.Records, work.Command, yieldAt, cleared, granted,
                transfer, vector, handler, counter, NextPlayerAt.Value);
        }
    }
}
