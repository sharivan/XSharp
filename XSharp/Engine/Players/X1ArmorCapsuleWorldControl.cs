using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using XSharp.Engine.Games;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 USA87:CA7B..CE52 ordinary part capsule. Terrain contacts, camera
/// convergence and child presentation belong to the host. The original material
/// probe below the rising body must not be replaced by an elapsed-time guess.</summary>
[Serializable]
public sealed class X1ArmorCapsuleWorldControl
{
    public enum Phase { Initialize, Rising, Idle, WaitForCamera, OpeningStart, Opening, Open, Acquiring, WaitForDespawn, Removed }
    [Flags]
    public enum Request { None = 0, InitializeBody = 1, CreateEmergence = 2, BeginRising = 4, EnterScene = 8,
        StartOpening = 16, CreateHologram = 32, CapturePlayer = 64, CompleteAcquisition = 128 }
    public enum RisingDebrisKind { LargeA, LargeB, LargeC, LargeD, Spark }
    public readonly record struct RisingDebris(RisingDebrisKind Kind, int X, int Y);
    public readonly record struct Input(bool InteractionSuppressed = false, bool OuterContact = false,
        bool InnerContact = false, bool CameraSettled = false, bool Despawn = false,
        byte MaterialAtRiseProbe = 0x34, byte GlobalFrame = 0);
    [Serializable]
    public readonly record struct State(int Stage, bool AlreadyAcquired, Phase Phase, ushort Y,
        bool RisingStarted, int Animation, int Entry, byte AnimationRemaining,
        X1ArmorCapsuleAcquisitionControl.State? Acquisition);
    public readonly record struct Update(bool Draw = false, byte Image = 0, byte AnimationFlags = 0,
        Request Requests = Request.None, int MotionY = 0, byte? SoundCommand = null,
        byte? AudioControlCommand = null,
        IReadOnlyList<RisingDebris> Debris = null, X1ArmorCapsuleAcquisitionControl.Update? Acquisition = null,
        bool Remove = false);

    private State state;
    private X1ArmorCapsuleAcquisitionControl acquisition;
    public State Snapshot => state with { Acquisition = acquisition?.Snapshot };
    public ArmorParts Part => Binding.Part;
    public int OriginX => Binding.X;
    public int OriginY => state.Y;
    public int CameraTargetX => Binding.CameraX;
    public int CameraTargetY => Binding.CameraY;
    public bool ChangesCameraBounds => Binding.CameraX != 0;
    public bool Active => state.Phase != Phase.Removed;
    private X1CapsuleWorldData.Stage Binding => X1CapsuleWorldData.Stages[state.Stage];
    private X1CapsuleWorldData.Entry Frame => X1CapsuleWorldData.Animations[state.Animation][state.Entry];

    // $87:CA7B, body $4D. Only the regular idle loop and the body left
    // after the scripted walkout can resume without the other scene owners.
    // Each loop repeats an image on distinct rows. Require the actual cursor.
    internal static bool TryReadStationary(ReadOnlySpan<byte> record, out bool released, out int entry)
    {
        entry = 0;
        released = false;
        if (record.Length != 64 || record[0] != 1 || record[1] != 2 ||
            record[10] != 0x4D || (record[14] & 0x80) == 0 || record[22] != 0x26)
            return false;
        bool complete = record[2] == 8 && record[3] == 0x10;
        if (!complete && (record[2] != 2 || record[3] != 1))
            return false;
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(record[20..]) - (complete ? 0xB70A : 0xB6E5);
        var rows = X1CapsuleWorldData.Animations[complete ? 2 : 0];
        if (offset < 0 || offset >= rows.Length * 3 || offset % 3 != 0)
            return false;
        var row = rows[offset / 3];
        if (record[15] != row.Flags || record[19] == 0 || record[19] > row.Duration || record[23] != row.Image)
            return false;
        released = complete;
        entry = offset / 3;
        return true;
    }

    public X1ArmorCapsuleWorldControl(int stage, bool alreadyAcquired = false)
    {
        ValidateStage(stage);
        state = new(stage, alreadyAcquired, Phase.Initialize, (ushort)X1CapsuleWorldData.Stages[stage].Y,
            false, -1, -1, 0, null);
    }

    /// <summary>One scheduled actor update. Rise allocation callbacks are used
    /// only on eligible global frames; allocation failure consumes no RNG and
    /// terminates the large-debris burst without suppressing the separate spark.</summary>
    public Update Advance(Input input = default, Func<bool> tryAllocateParticle = null,
        Func<ushort> randomWord = null, Func<RisingDebrisKind, bool> tryAllocateRisingDebris = null)
    {
        if (state.Phase == Phase.Removed) return default;
        if (state.Phase != Phase.Initialize && input.Despawn)
        {
            state = state with { Phase = Phase.Removed };
            return new(Remove: true);
        }
        Update step = default;
        switch (state.Phase)
        {
            case Phase.Initialize:
                if (state.AlreadyAcquired)
                {
                    state = state with { Phase = Phase.Removed };
                    return new(Remove: true);
                }
                state = state with { Phase = Binding.Rises ? Phase.Rising : Phase.Idle };
                return new(Requests: Request.InitializeBody | (Binding.Rises ? Request.CreateEmergence : Request.None));
            case Phase.Rising:
                if (!state.RisingStarted)
                {
                    state = state with { RisingStarted = true };
                    SetAnimation(0);
                    step = new(Requests: Request.BeginRising, SoundCommand: state.Stage == 2 ? (byte)0x20 : null);
                }
                IReadOnlyList<RisingDebris> debris = Array.Empty<RisingDebris>();
                if (state.Stage != 5 && (input.GlobalFrame & 3) == 0)
                {
                    ArgumentNullException.ThrowIfNull(tryAllocateRisingDebris);
                    ArgumentNullException.ThrowIfNull(randomWord);
                    var children = new List<RisingDebris>(5);
                    if ((input.GlobalFrame & 15) == 0)
                        for (int kind = 3; kind >= 0; kind--)
                            if (!Allocate((RisingDebrisKind)kind)) break;
                    Allocate(RisingDebrisKind.Spark);
                    debris = children;
                    bool Allocate(RisingDebrisKind kind)
                    {
                        if (!tryAllocateRisingDebris(kind)) return false;
                        children.Add(new(kind, OriginX - 16 + (randomWord() & 31), Binding.Y - 48));
                        return true;
                    }
                }
                // The native probe tests material before movement. Even the
                // update selecting idle still applies the final two pixels up.
                state = state with { Y = unchecked((ushort)(state.Y - 2)),
                    Phase = input.MaterialAtRiseProbe < 0x34 ? Phase.Idle : Phase.Rising };
                step = step with { MotionY = -2, Debris = debris };
                AdvanceAnimation();
                break;
            case Phase.Idle:
                // On the first idle update after rising the source reselects
                // animation0; ordinary idle updates continue its timer.
                if (state.Animation == -1 || state.RisingStarted)
                {
                    SetAnimation(0);
                    state = state with { RisingStarted = false };
                }
                if (!input.InteractionSuppressed && input.OuterContact)
                {
                    state = state with { Phase = Phase.WaitForCamera };
                    step = new(Requests: Request.EnterScene, AudioControlCommand: 0xF1);
                }
                AdvanceAnimation();
                break;
            case Phase.WaitForCamera:
                if (!ChangesCameraBounds || input.CameraSettled)
                    state = state with { Phase = Phase.OpeningStart };
                break;
            case Phase.OpeningStart:
                SetAnimation(1);
                state = state with { Phase = Phase.Opening };
                step = new(Requests: Request.StartOpening, SoundCommand: 0x2A);
                AdvanceAnimation();
                break;
            case Phase.Opening:
                if ((Frame.Flags & 0x80) != 0)
                {
                    state = state with { Phase = Phase.Open };
                    step = new(Requests: Request.CreateHologram);
                }
                else AdvanceAnimation();
                break;
            case Phase.Open:
                if (state.Animation != 2) SetAnimation(2);
                if (!input.InteractionSuppressed && input.InnerContact)
                {
                    state = state with { Phase = Phase.Acquiring };
                    acquisition = new(state.Stage);
                    step = new(Requests: Request.CapturePlayer);
                }
                AdvanceAnimation();
                break;
            case Phase.Acquiring:
                var result = acquisition.Advance(tryAllocateParticle, randomWord);
                step = new(Acquisition: result);
                if (result.Boundary == X1ArmorCapsuleAcquisitionControl.Boundary.Complete)
                {
                    state = state with { Phase = Phase.WaitForDespawn };
                    step = step with { Requests = Request.CompleteAcquisition };
                }
                break;
            case Phase.WaitForDespawn:
                AdvanceAnimation();
                break;
            default: throw new InvalidOperationException("Invalid X1 capsule phase.");
        }
        return step with { Draw = true, Image = Frame.Image, AnimationFlags = Frame.Flags };
    }

    private void SetAnimation(int animation) => state = state with { Animation = animation, Entry = 0,
        AnimationRemaining = X1CapsuleWorldData.Animations[animation][0].Duration };
    private void AdvanceAnimation()
    {
        int entry = state.Entry;
        byte remaining = (byte)(state.AnimationRemaining - 1);
        if (remaining == 0)
        {
            entry = (Frame.Flags & 0x80) != 0 ? X1CapsuleWorldData.Loops[state.Animation] : entry + 1;
            remaining = X1CapsuleWorldData.Animations[state.Animation][entry].Duration;
        }
        state = state with { Entry = entry, AnimationRemaining = remaining };
    }
    public void Restore(State value)
    {
        ValidateStage(value.Stage);
        bool unselected = value.Animation == -1 && value.Entry == -1 && value.AnimationRemaining == 0;
        bool selected = value.Animation is >= 0 and < 3 && value.Entry >= 0 &&
            value.Entry < X1CapsuleWorldData.Animations[value.Animation].Length && value.AnimationRemaining >= 1 &&
            value.AnimationRemaining <= X1CapsuleWorldData.Animations[value.Animation][value.Entry].Duration;
        bool phaseMatches = value.Phase switch
        {
            Phase.Initialize => unselected && value.Acquisition == null && !value.RisingStarted && value.Y == X1CapsuleWorldData.Stages[value.Stage].Y,
            Phase.Rising => X1CapsuleWorldData.Stages[value.Stage].Rises && value.Acquisition == null &&
                (value.RisingStarted ? value.Animation == 0 : unselected),
            Phase.Idle => (unselected || value.Animation == 0) && value.Acquisition == null,
            Phase.WaitForCamera or Phase.OpeningStart => value.Animation == 0 && value.Acquisition == null,
            Phase.Opening => value.Animation == 1 && value.Acquisition == null,
            Phase.Open => (value.Animation == 1 && value.Entry == 6 || value.Animation == 2) && value.Acquisition == null,
            Phase.Acquiring => value.Animation == 2 && value.Acquisition is { Phase: not X1ArmorCapsuleAcquisitionControl.Phase.Complete },
            // A restored, already owned capsule has no live acquisition to resume.
            Phase.WaitForDespawn => value.Animation == 2 && (value.AlreadyAcquired
                ? !X1CapsuleWorldData.Stages[value.Stage].Rises && value.Acquisition == null
                : value.Acquisition is { Phase: X1ArmorCapsuleAcquisitionControl.Phase.Complete }),
            Phase.Removed => true,
            _ => false
        };
        X1ArmorCapsuleAcquisitionControl nested = null;
        if (value.Acquisition is { } saved)
        {
            if (saved.Stage != value.Stage) throw new ArgumentException("Capsule reward changed in saved state.", nameof(value));
            nested = new(value.Stage); nested.Restore(saved);
        }
        if (!Enum.IsDefined(value.Phase) || !(unselected || selected) || !phaseMatches ||
            value.AlreadyAcquired && value.Phase is not (Phase.Initialize or Phase.WaitForDespawn or Phase.Removed) ||
            !X1CapsuleWorldData.Stages[value.Stage].Rises && (value.Y != X1CapsuleWorldData.Stages[value.Stage].Y || value.RisingStarted) ||
            ((value.Y - X1CapsuleWorldData.Stages[value.Stage].Y) & 1) != 0 ||
            value.RisingStarted && value.Phase is not (Phase.Rising or Phase.Idle or Phase.Removed))
            throw new ArgumentException("Invalid X1 capsule world snapshot.", nameof(value));
        state = value with { Acquisition = null }; acquisition = nested;
    }
    private static void ValidateStage(int stage)
    {
        if (stage is not (2 or 4 or 5 or 8)) throw new ArgumentOutOfRangeException(nameof(stage));
    }
}
