namespace XSharp.Engine.Entities;

public partial class Player
{
    public readonly record struct X1LandingPose(byte Image, byte Ticks, string Sequence, int Index, ushort Cursor);

    // X1 $81:8609 (Rev 1) consumes one controller count on entry. $81:9540
    // advances the selected three-tick cell. The atlas has two ticks per
    // image, so its frame counter cannot decide when to show the second one.
    public X1LandingPose? X1LandingPresentation
    {
        get
        {
            if (Physics is not StrictMegaManXPhysicsProfile || !Physics.UseOriginalLandingTiming ||
                !Landing || IsCaptured || EncounterHeld || CrossingBossDoor || X1VictoryActive)
                return null;
            int age = Physics.LandingDuration - landingFramesRemaining;
            if (age < 0)
                return null;
            // $AF:A3DC and $AF:A444 use the same durations. The last cell
            // loops on the second image when a longer landing is configured.
            int cell = System.Math.Min(age / 3, 2);
            bool second = cell != 0;
            return new X1LandingPose((byte)((Shooting ? 0x25 : 0x1C) + (second ? 1 : 0)),
                (byte)(3 - age % 3), Shooting ? "ShootLanding" : "Landing", second ? 2 : 0,
                (ushort)((Shooting ? 0xA444 : 0xA3DC) + 3 * cell));
        }
    }
}
