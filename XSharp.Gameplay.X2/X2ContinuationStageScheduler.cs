using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public enum X2ContinuationStageStep : byte
{
    Gate, Worker, Publish, ListWait, SetupCommand
}

/// <summary>
/// Nominal X2 USA task timing for the open $96D1 branch and the eight
/// $BC9C lists. Enter after admitting slot zero at the gate. Stop when
/// the selector needs its setup command. Palette, device and command
/// timing after the lists remains external. No host pacing is changed.
/// </summary>
public sealed class X2ContinuationStageScheduler
{
    private readonly X2StageSelectControl selector;
    private readonly Func<byte, X2OpeningListRequest> readList;
    private readonly SnesNtscCpuClock clock;
    private readonly ushort validationWord;
    private readonly int? busyPolls;
    private int remaining = X2ContinuationStageWork.OpenGate;
    private X2OpeningListWorker? worker;

    public X2OpeningPad Pad { get; private set; }
    public X2ContinuationStageStep Step { get; private set; }
    public byte? ActiveResource => worker is { Retired: false } ? worker.Resource : null;
    public int Admissions { get; private set; } = 1;
    public int Nmis { get; private set; }

    /// <summary>
    /// The gate pass is already admitted. Its normal NMI, fixed fills and
    /// controller poll belong to the caller. Only later NMIs are counted.
    /// </summary>
    public X2ContinuationStageScheduler(X2StageSelectControl selector, Func<byte, X2OpeningListRequest> readList,
        SnesNtscCpuClock clock, X2OpeningPad pad, ushort validationWord, int busyPolls)
        : this(selector, readList, clock, pad, validationWord, (int?) busyPolls)
    {
    }

    /// <summary>Use the live absolute clock for controller readiness at a blocked NMI.</summary>
    public X2ContinuationStageScheduler(X2StageSelectControl selector, Func<byte, X2OpeningListRequest> readList,
        SnesNtscCpuClock clock, X2OpeningPad pad, ushort validationWord)
        : this(selector, readList, clock, pad, validationWord, null)
    {
    }

    private X2ContinuationStageScheduler(X2StageSelectControl selector, Func<byte, X2OpeningListRequest> readList,
        SnesNtscCpuClock clock, X2OpeningPad pad, ushort validationWord, int? busyPolls)
    {
        ArgumentNullException.ThrowIfNull(selector);
        ArgumentNullException.ThrowIfNull(readList);
        ArgumentNullException.ThrowIfNull(clock);
        if (busyPolls < 0)
            throw new ArgumentOutOfRangeException(nameof(busyPolls));
        if (selector.PendingWork != new X2StageWork(X2StageService.DisplayList, 0x2E) || selector.Mode != 0)
            throw new ArgumentException("Expected the open X2 stage selector at its first list.", nameof(selector));

        this.selector = selector;
        this.readList = readList;
        this.clock = clock;
        this.validationWord = validationWord;
        this.busyPolls = busyPolls;
        Pad = pad;
        RunGate();
    }

    /// <summary>Service one field and run until the next edge or the external setup command.</summary>
    public void AdvanceField(Keys sample, bool bypass = false) => AdvanceField(sample, bypass, default);

    internal void AdvanceField(Keys sample, bool bypass, X2NmiAudioState audio)
    {
        if (Step == X2ContinuationStageStep.SetupCommand)
            throw new InvalidOperationException("The setup command belongs to the selector host.");

        if (Step == X2ContinuationStageStep.Gate)
        {
            if (busyPolls is int polls)
                X2OpeningWorkClock.BusyNmi(clock, polls);
            else
                X2OpeningWorkClock.BusyNmi(clock);
        }
        else if (Step == X2ContinuationStageStep.ListWait)
            X2OpeningWorkClock.NormalNmi(clock, [worker!.UploadBytes], [], audio: audio);
        else
            X2OpeningWorkClock.NormalNmi(clock, [], [], audio: audio);
        Pad = Pad.Poll(sample, bypass);
        Nmis++;

        switch (Step)
        {
            case X2ContinuationStageStep.Gate:
                RunGate();
                return;
            case X2ContinuationStageStep.Worker:
                RunWorker(first: false);
                return;
            case X2ContinuationStageStep.Publish:
                // $AFDA..B03A then the list's own JSR $815F. List $80's
                // terminator at $06:FA00 crosses the page from $06:F9FB.
                Admit();
                int crossing = CurrentList().Argument == 0x80 ? 6 : 0;
                X2OpeningListWorker.ChargeDispatch(clock, X2OpeningListWorker.Publish + crossing + 46 + 314);
                Step = X2ContinuationStageStep.ListWait;
                X2OpeningWorkClock.WaitForVBlank(clock);
                return;
            case X2ContinuationStageStep.ListWait:
                Admit();
                selector.CompleteWork(CurrentList());
                worker = null;
                if (selector.PendingWork is { Service: X2StageService.SetupCommand })
                    Step = X2ContinuationStageStep.SetupCommand;
                else
                    StartList();
                return;
        }
    }

    private void Admit()
    {
        X2OpeningListWorker.ChargeDispatch(clock, X2OpeningListWorker.AdmitResume);
        Admissions++;
    }

    private void RunGate()
    {
        if (X2OpeningWorkClock.RunUntilVBlank(clock, ref remaining))
            StartList();
    }

    private X2StageWork CurrentList() =>
        selector.PendingWork is { Service: X2StageService.DisplayList } work
            ? work
            : throw new InvalidOperationException("Missing selector list request.");

    private void StartList()
    {
        worker = new X2OpeningListWorker(readList(CurrentList().Argument), validationWord);
        Step = X2ContinuationStageStep.Worker;
        RunWorker(first: true);
    }

    private void RunWorker(bool first)
    {
        var current = worker!;
        int before = current.Admissions;
        bool retired = current.Advance(clock);
        if (!first && current.Admissions != before)
            Admissions++;
        if (!retired)
            return;
        Step = X2ContinuationStageStep.Publish;
        X2OpeningWorkClock.WaitForVBlank(clock);
    }
}
