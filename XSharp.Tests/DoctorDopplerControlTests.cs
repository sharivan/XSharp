using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class DoctorDopplerControlTests
{
    private sealed class PrivateDopplerTheory : TheoryAttribute
    {
        public PrivateDopplerTheory()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the private X3 USA image.";
        }
    }

    // $00:D9B1..D9D8, starting with the filled HP bar in the stage 12 room.
    // Hold the player still. The second run supplies one shot request and
    // a five-point loss while guarding. The captured comparisons include
    // each animation visit, including the visits with the same image.
    [PrivateDopplerTheory]
    [InlineData(false, 975, "B3646DB8D30D12C44E03937253AC590A0266BAFB44C03208DB6F5ECC32636944")]
    [InlineData(true, 180, "240E8142184DCB6470871BBA958DED421963095700550EFF8E9E54322EED9682")]
    public void CombatAgreesWithTheOriginalActionAndPoseOnEveryVisit(bool heal, int count, string digest)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool one)
        {
            int offset = (address >> 16 & 127) * 32768 + (address & 32767);
            return one ? image[offset] : image[offset] | image[offset + 1] << 8;
        }
        var actor = new DoctorDopplerControl((2768, 1192));
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        int hp = 32;
        for (int tick = 3; tick < 3 + count; tick++)
        {
            if (heal && tick == 47) hp = 27;
            var request = actor.Advance((2624, 1207), hp, heal && tick == 8, tick, Resolve, Read);
            hp = actor.Health;
            writer.Write((byte)actor.Action);
            writer.Write((byte)actor.Step);
            writer.Write((byte)actor.Timer);
            writer.Write((byte)actor.Counter);
            writer.Write((byte)actor.Queued);
            writer.Write(actor.Latched);
            writer.Write((byte)actor.Health);
            writer.Write(actor.Right);
            writer.Write((byte)actor.Pose);
            writer.Write(actor.Remaining);
            writer.Write(actor.Flags);
            writer.Write(actor.InFlight);
            writer.Write(actor.Origin.X.RawValue >> 8);
            writer.Write(actor.Origin.Y.RawValue >> 8);
            writer.Write(actor.SpeedX);
            writer.Write(actor.SpeedY);
        }
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }

    private static DopplerContact Resolve(Vector requested, Vector delta)
    {
        var p = requested.RoundToFloor();
        var frac = requested - p;
        if (delta.Y < 0 && p.Y < 1064) return new(new Vector(p.X, 1064) + frac, 8);
        if (delta.X < 0 && p.X < 2594) return new(new Vector(2594, p.Y) + frac, 2);
        if (delta.Y > 0 && p.Y >= 1192) return new(new Vector(p.X, 1191) + frac, 4);
        return new(requested, 0);
    }

    [PrivateDopplerTheory]
    [InlineData("shot", 975, "80CAF17F57373D9B61EA7D5CF520629D6AC6F000BA6B3F853806A7807FCA83B3")]
    [InlineData("absorb", 132, "2B845EB571C2D94F766617EE9A7B59C740A7DEE46266C8D433728EF24BCE8F73")]
    [InlineData("lift", 143, "F55716310E1B1D9055C9EB33EE3A81BCB6D3507BC23532838207F4B6339412D6")]
    [InlineData("lens", 159, "0E2DFC0C6295E3189453061F53E140CCF75A2209017378FA941BAF925024EEAD")]
    public void SlotsKeepFractionsAndSubmitInOrder(string sample, int count, string digest)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool one)
        {
            int offset = (address >> 16 & 127) * 32768 + (address & 32767);
            return one ? image[offset] : image[offset] | image[offset + 1] << 8;
        }
        var actor = new DoctorDopplerControl((2768, 1192));
        var shots = new DoctorDopplerShotControl?[2];
        var fractions = new Vector[shots.Length];
        DoctorDopplerEffectControl? effect = null;
        Vector player = (2624, 1207), camera = (2560, 1024);
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        bool heal = sample is "absorb" or "lens";
        int hp = 32;
        for (int tick = 3; tick < (heal ? 183 : 978); tick++)
        {
            for (int i = 0; i < shots.Length; i++)
            {
                if (shots[i] is not { } shot) continue;
                if (shot.State == 4)
                {
                    fractions[i] = shot.Origin - shot.Origin.RoundToFloor();
                    shots[i] = null;
                }
                else shot.Advance(player, actor.Origin, actor.Step, false, camera, tick, Read);
            }
            if (heal && tick == 47) hp = 27;
            var request = actor.Advance(player, hp, heal && tick == 8, tick, Resolve, Read);
            hp = actor.Health;
            if (request is DopplerRequest.Aim or DopplerRequest.Link)
            {
                int slot = Array.IndexOf(shots, null);
                Assert.InRange(slot, 0, 1);
                shots[slot] = new(actor.Origin.RoundToFloor() + fractions[slot], actor.Right,
                    request == DopplerRequest.Link);
            }
            if (sample == "shot")
            {
                foreach (var shot in shots)
                {
                    if (shot == null) { writer.Write(new byte[15]); continue; }
                    writer.Write((byte)shot.State);
                    writer.Write((byte)shot.Step);
                    writer.Write((byte)(shot.Linked ? 2 : 0));
                    writer.Write((byte)(shot.OnScreen ? shot.Submitted ? 129 : 1 : 0));
                    Pose(shot.Pose, shot.Remaining, shot.Flags, shot.Origin);
                }
                continue;
            }
            if (effect?.State == 4) break;
            if (effect != null)
                effect.Advance(actor.Origin, actor.Step, false, camera, tick, Read);
            else if (request is DopplerRequest.Absorb or DopplerRequest.Lift)
            {
                // Reuse the same issued effect to exercise all three
                // variants. The lens receives the same high address byte.
                var variant = sample switch
                {
                    "lift" => DopplerEffect.Thruster,
                    "absorb" => DopplerEffect.Absorption,
                    _ => DopplerEffect.Lens
                };
                effect = new(variant, actor.Origin.RoundToFloor(), actor.Right, 0x0D18, Read);
            }
            if (effect == null) continue;
            writer.Write((byte)effect.State);
            writer.Write((byte)effect.Step);
            writer.Write((byte)effect.Timer);
            writer.Write(effect.Submitted);
            Pose(effect.Pose, effect.Remaining, effect.Flags, effect.Origin);
        }
        Assert.Equal(count * (sample == "shot" ? 30 : 15), stream.Length);
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream.ToArray())));

        void Pose(int pose, int remaining, int flags, Vector origin)
        {
            writer.Write((byte)pose);
            writer.Write((byte)remaining);
            writer.Write((byte)flags);
            writer.Write(origin.X.RawValue >> 8);
            writer.Write(origin.Y.RawValue >> 8);
        }
    }

    [PrivateDopplerTheory]
    [InlineData(false, 1350)]
    [InlineData(true, 1575)]
    public void TheTwoWindowsOwnIndependentWaits(bool defeat, int last)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool one)
        {
            int offset = (address >> 16 & 127) * 32768 + (address & 32767);
            return one ? image[offset] : image[offset] | image[offset + 1] << 8;
        }

        // $00:D9CB, effects, then one grant to the room's text task.
        // The initial background is white and the first OBJ palette has
        // a maximum component of 30. Both defeat ranges start at black.
        var controller = new DoctorDopplerSceneControl();
        if (defeat) controller.Defeat((2768, 1192), false, 120, Read);
        X3CapsuleDialogueWindowControl? window = null;
        X3CapsuleDialogueTextControl? text = null;
        bool printing = false;
        var smoke = new List<int>();
        var events = new List<(int, DopplerSceneRequest)>();
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        for (int tick = 1; tick <= last; tick++)
        {
            var speech = new DopplerSpeech(printing, text?.Active == true, text?.Snapshot.Visible == 1,
                text?.Snapshot.Mouth ?? 0);
            bool ready = !defeat ? tick > 256 :
                controller.Phase == DopplerScene.FadeBack ? tick > 568 : tick > 312;
            var action = controller.Advance(speech, ready, defeat && tick is >= 313 and < 318, Resolve, Read);
            if (controller.Smoke) smoke.Add(tick);
            if (action != DopplerSceneRequest.None) events.Add((tick, action));
            if (action is DopplerSceneRequest.Speak or DopplerSceneRequest.Answer)
            {
                window = new();
                printing = true;
            }
            if (window?.Active == true)
            {
                var step = window.Advance(new(TextRunning: text?.Active == true));
                if (step.BeginText)
                {
                    int message = Read(0x39C1BC + (defeat ? 0x1E : 0x1D) * 2, false);
                    text = new(image.AsSpan(0x39 * 0x8000 + (message & 32767), defeat ? 601 : 636));
                }
                if (step.FinishPrinting) printing = false;
            }
            text?.Advance(new(AdvanceRequested: true, Frame: unchecked((byte)tick)));
            writer.Write((byte)controller.Pose);
            writer.Write((byte)controller.Remaining);
            writer.Write((byte)controller.Flags);
            writer.Write(controller.Submitted);
            writer.Write((byte)controller.Health);
        }

        if (!defeat)
        {
            Assert.Equal(new[] {
                (1, DopplerSceneRequest.StartFade), (288, DopplerSceneRequest.Speak),
                (1276, DopplerSceneRequest.Lens), (1350, DopplerSceneRequest.StartCombat)
            }, events);
            Assert.Equal(32, controller.Health);
            Assert.Equal("D591671919A8F6CB91D1E277EB466201BF78C07EA369463B5DE0D87B475ED73D",
                Convert.ToHexString(SHA256.HashData(stream.ToArray())));
        }
        else
        {
            Assert.Equal(new[] {
                (1, DopplerSceneRequest.BeginDefeat), (313, DopplerSceneRequest.LoadEscape),
                (318, DopplerSceneRequest.ChangeSheet), (599, DopplerSceneRequest.Answer),
                (1575, DopplerSceneRequest.Finish)
            }, events);
            Assert.Equal(Enumerable.Range(0, 78).Select(i => 5 + 4 * i), smoke);
            Assert.Equal(DopplerScene.Complete, controller.Phase);
        }
    }

    [PrivateDopplerTheory]
    [InlineData(true, 19, 0)]
    [InlineData(false, 1, 120)]
    [InlineData(false, 1, 3)]
    public void LandingAndThePreviousActionTimerControlTheFirstTrail(bool airborne, int landed, int timer)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool one)
        {
            int offset = (address >> 16 & 127) * 32768 + (address & 32767);
            return one ? image[offset] : image[offset] | image[offset + 1] << 8;
        }
        var controller = new DoctorDopplerSceneControl();
        controller.Defeat((2768, airborne ? 1147 : 1192), airborne, timer, Read);
        for (int tick = 1; tick <= landed + 4; tick++)
        {
            var request = controller.Advance(default, false, false, Resolve, Read);
            Assert.Equal(tick == landed, request == DopplerSceneRequest.BeginDefeat);
            Assert.Equal(tick == landed + 4 - (timer & 3), controller.Smoke);
            if (airborne && tick == landed) Assert.Equal(1191, controller.Origin.Y.Floor());
        }
    }
}
