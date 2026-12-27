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
                IsCaptured || EncounterHeld || CrossingBossDoor || X1VictoryActive)
                return null;
            if (state is PlayerState.SPAWN or PlayerState.SPAWN_END)
            {
                // Rev 1 $81:8A25 selects the touchdown row. The shared
                // atlas has already advanced by the time the sprite draws.
                // $AF:A34A spans two visits, then each cell advances by
                // three bytes through the terminal marker at $AF:A35C.
                if (!spawning || teleporting || !Engine.PlayerProfile.UsesLegacyVisualProjection ||
                    TeleportCell is not { } pose)
                    return null;
                int cursor = state == PlayerState.SPAWN ? 0xA345 : 0xA34A + 3 * System.Math.Max(0, pose.Index - 2);
                return new X1LandingPose(pose.Image, pose.Ticks, pose.Sequence, pose.Index, (ushort)cursor);
            }
            if (!Landing)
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
