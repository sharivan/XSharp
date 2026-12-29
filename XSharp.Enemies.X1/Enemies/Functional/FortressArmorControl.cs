using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal readonly record struct FortressArmorEntry(bool LockCamera = false, bool HoldPlayer = false,
    bool Partner = false, bool Challenger = false, bool Talk = false, bool ReleasePlayer = false);

/// <summary>The $67 actor in the first fortress. The setup and transition
/// are independent of the Intro. The walk, attack and retreat paths use
/// the same movement program with a different decision table and HP gate.</summary>
[XSharp.Serialization.Serializable]
internal sealed partial class FortressArmorControl
{
    public const int RoomLeft = 2688;
    public bool Retired { get; private set; }
    public bool Waiting { get; private set; }
    public bool Entered { get; private set; }
    public IntroArmorCombat Combat { get; private set; }
    public int Action => Waiting ? 0x1A : Encode(Combat.Phase);
    public int Step => Waiting ? Entered ? 2 : 0 : Combat.Step;

    private static int Encode(int action) => action == 0x26 ? 0x18 : action - 4;

    // $83:E7EC. Only an exact value of two requests both the companion
    // and the challenger. Neither placement order nor player X selects it.
    public FortressArmorEntry Initialize(Vector origin, byte progress)
    {
        Combat = new IntroArmorCombat(new RoadAttackerArrival(origin));
        Retired = progress is 2 or 3;
        Waiting = !Retired;
        if (Waiting) Combat.Pose(0, 8);
        Entered = false;
        Queue = Hold = 4;
        Delay = 0;
        return progress switch
        {
            3 => default,
            2 => new(LockCamera: true, Partner: true, Challenger: true),
            _ => new(LockCamera: true, HoldPlayer: true, Partner: true)
        };
    }

    // $83:E8E6 compares the live bound, which can still be converging.
    // The first window check always belongs to a later controller visit.
    public FortressArmorEntry Approach(int scroll, int effectiveLeft, byte progress, bool windowBusy)
    {
        if (!Waiting) return default;
        if (!Entered)
        {
            if (scroll != effectiveLeft) return default;
            Entered = true;
            // $83:E929 selects the opening pose again on the dialogue path.
            if (progress != 1) Combat.Pose(0, 8);
            return new(Talk: progress != 1);
        }
        if (windowBusy) return default;
        Waiting = false;
        Hold = 0;
        return new(ReleasePlayer: true);
    }

    // Preserve the HP high bit outside the decision. The shared controller
    // asks whether the masked value is below four. The fortress tests seven.
    private static int HealthGate(int hp) => (hp & 127) < 7 ? 3 : 4;
    internal static int Decide(int distance, int health, Func<int> random) =>
        Encode(IntroArmorCombat.Decide(distance, HealthGate(health), random));

    public Request Fight(int playerX, int health, bool ready, Func<int> random,
        Func<X1TerrainSample, byte> readTerrain, Action<Vector, bool> shoot, Func<Vector, bool> emitDust,
        bool partnerDone = false)
    {
        if (Waiting || Retired) return default;
        if (Combat.Phase == 0x1A)
            return AdvanceCarry(playerX, readTerrain, partnerDone);
        Combat.Advance(playerX, HealthGate(health), ready, random, readTerrain, shoot, emitDust);
        return default;
    }
}
