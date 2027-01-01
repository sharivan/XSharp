using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

internal sealed record X3CameraVisit(long PlayerAt, long CameraAt, long ClearedAt, X3Cx4Command Command,
    IReadOnlyList<X3SpriteCall> Records, X3BlockedNmi? Discarded, X3TaskInterrupt? Interrupt,
    X3StagingTransfer? Transfer, X3EventWork Events, X3MeterWork Meters, int ActorHdma = 0, int TotalHdma = 0, int Requests = 0,
    int MessageCycles = 0);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// Consecutive ordinary X3 visits beginning in a verified scheduler
    /// load. The actor producer supplies its CPU work, event links, display
    /// records and competing uploads. No subsequent timestamp, controller
    /// history, worker descriptor or hold decision is an input.
    /// </summary>
    internal sealed class CameraSequence
    {
        private readonly X3Cx4Program program;
        private readonly byte stage;
        private StagingSequence? staging;
        private X3DialogueWindow? dialogue;
        private X3MessageClock.Progress? message;

        public X3TaskLoad Current { get; private set; }
        public long? NextPlayerAt { get; private set; }
        public bool MessageRunning => message.HasValue;

        public CameraSequence(X3Cx4Program program, long edge, int remaining, ReadOnlySpan<byte> initial,
            X3PadSample first, bool? portReady = null)
        {
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(edge);
            Current = ResumeFromPendingLoad(clock, initial, remaining, first, portReady);
            NextPlayerAt = clock.MasterCycles;
            this.program = program;
            stage = initial[0x1FAE];
        }

        /// <summary>
        /// The first available pad belongs to the next physical display.
        /// Only a blocked post consumes a second one. With no further pad
        /// the final ordinary visit can end at the acknowledgement.
        /// </summary>
        public X3CameraVisit Advance(int actorCycles, ReadOnlySpan<byte> scene, ReadOnlySpan<X3EventMarker> directory,
            byte? request, X3PadSample? next, X3PadSample? following = null, bool? portReady = null,
            ReadOnlySpan<byte> actorBus = default)
        {
            if (NextPlayerAt is not long playerAt)
                throw new InvalidOperationException("The last player visit has already returned.");
            if (actorCycles is <= 0 or >= 262 * 1364 || (actorCycles & 1) != 0)
                throw new ArgumentOutOfRangeException(nameof(actorCycles));
            if (scene.Length != 8192 || scene[0x1FAE] != stage)
                throw new ArgumentException("Expected a producer from this stage.", nameof(scene));
            if (scene[0x40] != 0 || scene[0x90] != 0 || scene[0xF5] != 0 || staging != null && request.HasValue)
                throw new NotSupportedException("An overlapping loader cannot provide a scene.");
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(playerAt);
            var prepared = X3DialogueWindow.Prepare(scene);
            if ((staging != null || request.HasValue) && (dialogue != null || prepared != null))
                throw new NotSupportedException("A staging loader cannot share the dialogue pass.");
            var scan = dialogue == null ? null : new X3DialogueWindow.Scan(dialogue, clock);
            if (scan != null)
                scan.Actors(actorCycles, actorBus);
            else if (!actorBus.IsEmpty)
                throw new ArgumentException("No active dialogue window.", nameof(actorBus));
            else if (clock.AdvanceCpuWork(actorCycles).VBlankEdges != 0)
                throw new NotSupportedException("An interrupt during actor work needs a separate continuation.");
            int actorHdma = scan?.Total ?? 0;
            long cameraAt = clock.MasterCycles;
            byte[] state = scene.ToArray();
            state[0x9CB] = Current.TaskCounter;
            state[0x9CF] = Current.NormalHandler.VideoCounter;
            WritePad(state.AsSpan(0xA8), Current.NormalHandler.First);
            WritePad(state.AsSpan(0xAE), Current.NormalHandler.Second);

            var group = request is byte id ? new StagingSequence(program, stage, id) : staging;
            if (group != null)
            {
                if (next is not X3PadSample sample)
                    throw new NotSupportedException("A pending object load needs the following post.");
                var visit = group.Advance(cameraAt, state, directory, sample, portReady);
                Current = new(visit.Handler, 0x13D, visit.TaskCounter);
                NextPlayerAt = visit.NextPlayerAt;
                staging = group.Released ? null : group;
                return new(playerAt, cameraAt, visit.ClearedAt, visit.Command, visit.Records,
                    null, visit.Interrupt, visit.Transfer, visit.Events, visit.Meters);
            }

            var pending = next.GetValueOrDefault();
            var path = new X3TaskReturnClock(clock, state, pending.First, pending.Second, Entry.CameraEvents, 0x13B, scan);
            var work = path.SubmitFromCameraEvents(state, directory, default, program);
            if (work.Sprites.Command is not { } command || path.stack != 0x13D)
                throw new NotSupportedException("Expected the ordinary player return.");
            var pendingMessage = message;
            if (state[0x60] == 1)
            {
                if (message.HasValue)
                    throw new NotSupportedException("Two concurrent capsule message installations.");
                pendingMessage = X3MessageClock.Install(state, program.Image.Span);
            }
            else if (state[0x60] != 0)
                throw new NotSupportedException("An external task cannot resume the message.");
            if (pendingMessage is { } active)
            {
                if (scan == null || prepared == null)
                    throw new NotSupportedException("A capsule message requires an active dialogue window.");
                state[0x60] = active.Phase == X3MessageClock.Phase.Start ? (byte)1 : (byte)2;
                state[0x61] = (byte)active.Wait;
            }

            int messageCycles = 0;
            var acknowledgement = path.Yield();
            if (pendingMessage is { } text)
            {
                state.AsSpan(0x60, 16).Clear();
                if (text.Wait > 1)
                {
                    text.Wait--;
                    pendingMessage = text;
                }
                else
                {
                    int expected = text.Phase == X3MessageClock.Phase.Start ? 0x813C : 0x814B;
                    if (acknowledgement.NextPc != expected || acknowledgement.DescriptorOffset != 0x30 ||
                        acknowledgement.Interrupt.HasValue)
                        throw new NotSupportedException("The message is not the next runnable task.");
                    var reader = new X3MessageClock(scan!, state, program.Image, Current.NormalHandler.First.Current, text);
                    var result = reader.Advance();
                    pendingMessage = result.Phase == X3MessageClock.Phase.Finished ? null : result;
                    messageCycles = reader.Cpu;
                    path.cpu += messageCycles;
                    acknowledgement = path.Scan(0x40);
                }
            }
            if (!acknowledgement.PostCleared)
                throw new NotSupportedException("Another task ran before the post was cleared.");
            long cleared = clock.MasterCycles;
            if (!next.HasValue)
            {
                if (following.HasValue || acknowledgement.Interrupt.HasValue || clock.Scanline >= 225)
                    throw new NotSupportedException("The final task needs another physical display.");
                NextPlayerAt = null;
                return new(playerAt, cameraAt, cleared, command, work.Sprites.Records, null, null, null,
                    work.Events, work.Meters, actorHdma, scan?.Total ?? 0, scan?.Requests ?? 0, messageCycles);
            }

            var admitted = acknowledgement.Interrupt?.BlockedHandler == null ? pending :
                following ?? throw new NotSupportedException("A blocked post needs another controller sample.");
            var strips = X3CameraStripClock.FromOrdinaryScan(state);
            var transfers = path.PlanNormal(strips.Payloads, admitted, portReady, prepared);
            var task = path.AfterAcknowledgement(acknowledgement, transfers, admitted, path.stack + 5);
            message = pendingMessage;
            dialogue = prepared;
            Current = new(task.NormalHandler, task.StackPointer, task.TaskCounter);
            NextPlayerAt = clock.MasterCycles;
            return new(playerAt, cameraAt, cleared, command, work.Sprites.Records, task.DiscardedPost,
                task.NormalInterrupt, null, work.Events, work.Meters,
                actorHdma, scan?.Total ?? 0, scan?.Requests ?? 0, messageCycles);
        }

        private static void WritePad(Span<byte> state, X3Pad value)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(state, value.Current);
            BinaryPrimitives.WriteUInt16LittleEndian(state[2..], value.Previous);
            BinaryPrimitives.WriteUInt16LittleEndian(state[4..], value.Pressed);
        }
    }
}
