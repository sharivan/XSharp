using System.Buffers.Binary;
using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // X3 USA test_x3_officer_defeat. Supply the same floor and weapon columns,
    // independently of room admission, the text renderer and projectile travel.
    private static byte[] OfficerScript(bool bit)
    {
        string name = bit ? "Bit" : "Byte";
        using var stream = typeof(CommonEnemyIntegrationTests).Assembly.GetManifestResourceStream($"Objects/X3/{name}.bin")!;
        var script = new byte[bit ? BitControl.ScriptLength : ByteControl.ScriptLength];
        stream.Seek(-script.Length - (bit ? 342 : 372), SeekOrigin.End);
        stream.ReadExactly(script);
        return script;
    }

    private static Func<int, bool, int> OfficerReader(bool bit, byte[] script) => (address, single) =>
    {
        var bytes = script.AsSpan(address - (bit ? BitControl.Script : ByteControl.Script));
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    };

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BitDefeatLandsBeforeTurningAndOpeningTheWindow(bool named)
    {
        var bit = new BitControl();
        var read = OfficerReader(true, OfficerScript(true));
        void Tick() => bit.Advance((64, 159), 32, () => 0, read);
        bit.Enter(175, true);
        for (int i = 0; i < 400 && !bit.Fighting; i++) Tick();
        Assert.Equal(BitPhase.Throw, bit.Phase);
        for (int i = 1; i < 56; i++) Tick();
        Assert.Equal(BitPhase.Jump, bit.Phase);
        Assert.Equal((FixedSingle)104, bit.Y);
        Tick(); // Attack movement precedes the lethal scan at t=0.
        bit.Finish(true);
        Assert.Equal((FixedSingle)0, bit.SpeedY);
        Assert.Equal(1, bit.Pose);
        for (int t = 1; t <= 20; t++) Tick();
        Assert.Equal(FixedSingle.FromSubpixels(151 * 256 + 192), bit.Y);
        Assert.Equal((FixedSingle)5, bit.SpeedY);
        bit = BossSnapshot.Restore(bit, named);
        Tick();
        Assert.Equal(BitPhase.Defeated, bit.Phase);
        Assert.Equal((FixedSingle)151, bit.Y);
        Assert.Equal(1, bit.Pose);
        bit.Advance((208, 159), 0, () => 0, read);
        Assert.True(bit.Right);
        Assert.Equal((29, 0), (bit.Timer, bit.Pose));
        for (int t = 23; t <= 50; t++) Tick();
        Assert.Equal(BitPhase.Defeated, bit.Phase);
        Assert.Equal(1, bit.Timer);
        Tick();
        Assert.Equal(BitPhase.Farewell, bit.Phase);
    }

    private void WithOfficer(bool bit, Action<PoliceOfficer, X3ContactTarget, Func<int, bool, int>> check)
    {
        Floor();
        engine.Camera.LeftTop = (0, 256);
        var player = CreateX3ContactTarget();
        player.AcceptContact = true;
        var script = OfficerScript(bit);
        var read = OfficerReader(bit, script);
        var type = bit ? typeof(BitOfficer) : typeof(ByteOfficer);
        var bank = type.GetField("bank", BindingFlags.Static | BindingFlags.NonPublic)!;
        var previous = bank.GetValue(null);
        try
        {
            bank.SetValue(null, script);
            PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
            string sheet = bit ? "X3.Bit" : "X3.Byte";
            Get<Dictionary<string, int>>("precachedPalettesByName")[sheet] = 0;
            Get<Dictionary<string, int>>("precachedPalettesByName")["flashingPalette"] = 0;
            PrepareEnemyExplosion();
            Get<Dictionary<string, int>>("precachedSoundsByName")["Big Hit"] = 0;
            Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
            if (bit) PrepareFacingSprite<BitOfficer>(sheet, "Original", 23);
            else PrepareFacingSprite<ByteOfficer>(sheet, "Original", 43);
            PoliceOfficer actor = bit ? engine.Entities.Create<BitOfficer>().Target : engine.Entities.Create<ByteOfficer>().Target;
            actor.Origin = (160, 416);
            actor.Spawn();
            actor.NotifySpawn();
            actor.PostSpawn();
            typeof(PoliceOfficer).GetField("started", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(actor, true);
            player.Origin = actor.Room + (bit ? 208 : 192, bit ? 151 : 135);
            if (actor is BitOfficer first)
            {
                first.Control.Enter(175, true);
                for (int i = 0; i < 400 && !first.Control.Fighting; i++)
                    first.Control.Advance((64, 159), 32, () => 0, read);
                Assert.Equal(BitPhase.Throw, first.Control.Phase);
            }
            else
            {
                var second = (ByteOfficer)actor;
                second.Control.Enter(175, true);
                for (int i = 0; i < 400 && !second.Control.Fighting; i++)
                    second.Control.Advance((64, 159), 32, false, false, read);
                Assert.Equal(BytePhase.Throw, second.Control.Phase);
            }
            check(actor, player, read);
        }
        finally
        {
            bank.SetValue(null, previous);
        }
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    public void OfficerWeaponResultPreemptsSameVisitContact(bool bit, int hp)
    {
        WithOfficer(bit, (actor, player, read) =>
        {
            actor.Health = hp == 0 ? 2 : hp;
            actor.HealthHUD.Visible = true;
            var latch = typeof(ByteOfficer).GetField("contact", BindingFlags.Instance | BindingFlags.NonPublic)!;
            if (!bit) latch.SetValue(actor, hp != 0);
            if (hp != 0) ArmNotorProbe(player.Origin);
            StepGansekiCarrier(actor);
            Assert.Equal(hp == 0 ? 31 : 32, player.Health.Floor());
            Assert.Equal(hp == 0 ? 2 : hp - 1, actor.Health.Floor());
            if (!bit) Assert.True((bool)latch.GetValue(actor)!);
            if (hp != 1) return;
            Assert.True(player.InputLocked);
            Assert.True(actor.HealthHUD.Visible);
            StepGansekiCarrier(actor);
            Assert.False(actor.HealthHUD.Visible);
            Assert.Equal(Direction.RIGHT, actor.Direction);
            Assert.Equal(Direction.LEFT, player.Direction);
        });
    }

    [Fact]
    public void ByteReplacesAnActiveThrowPoseOnTheLethalVisit()
    {
        WithOfficer(false, (actor, player, read) =>
        {
            var control = ((ByteOfficer)actor).Control;
            for (int i = 1; i < 5; i++) control.Advance((64, 159), 32, false, false, read);
            Assert.Equal(7, control.Pose);
            actor.Health = 1;
            ArmNotorProbe(player.Origin, 0x0B);
            StepGansekiCarrier(actor);
            Assert.True(control.Destroyed);
            Assert.Equal(BytePhase.Defeated, control.Phase);
            Assert.Equal(0, control.Pose);
            Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        });
    }

    [Theory]
    [InlineData(false, 0x12, true)]
    [InlineData(true, 0x12, false)]
    [InlineData(true, 0x0D, true)]
    public void BitExcludesOnlyTheChargedTriadFieldWhileAirborne(bool airborne, byte column, bool lethal)
    {
        WithOfficer(true, (actor, player, read) =>
        {
            var bit = ((BitOfficer)actor).Control;
            actor.Health = 1;
            if (airborne)
                for (int i = 1; i < 56; i++) bit.Advance((64, 159), 32, () => 0, read);
            player.Origin = actor.Room + (64, 159);
            ArmNotorProbe(actor.Room + (bit.X, bit.Y), column);
            StepGansekiCarrier(actor);
            Assert.Equal(!lethal, bit.Fighting);
            Assert.Equal(lethal ? 0 : 1, actor.Health.Floor());
            if (lethal) Assert.True(bit.Destroyed);
            else Assert.True(actor.IgnoresTriadThunderField);
        });
    }

    [Theory]
    [InlineData(true, 316, 379, 990)]
    [InlineData(false, 364, 427, 1038)]
    public void OfficerCommitsOneVisitAfterObservingTheWindowClose(bool bit, int close, int palette, int release)
    {
        WithOfficer(bit, (actor, player, read) =>
        {
            var first = (actor as BitOfficer)?.Control;
            var second = (actor as ByteOfficer)?.Control;
            void Tick(bool speaking)
            {
                if (bit) first!.Advance((64, 159), 0, () => 0, read, speaking);
                else second!.Advance((64, 159), 0, false, speaking, read);
            }
            bool Exploding() => bit ? first!.Phase == BitPhase.Explosion : second!.Phase == BytePhase.Explosion;
            if (bit) first!.Finish(true);
            else second!.Finish(true);
            // Supply the actor's first clear window poll from the CPU trace.
            for (int t = 1; t < close; t++) Tick(true);
            Assert.True(bit ? first!.Phase == BitPhase.Farewell : second!.Phase == BytePhase.Farewell);
            Tick(false);
            Assert.False(Exploding());
            Tick(false);
            Assert.True(Exploding());
            var schedule = ((Boss)actor).X3Defeat;
            Assert.Equal(palette, close + 1 + schedule.PaletteVisit);
            Assert.Equal(release, close + 1 + schedule.ExitVisit);
        });
    }

    [Theory]
    [InlineData(true, 0, -70)]
    [InlineData(true, 1, -69)]
    [InlineData(true, 2, -69)]
    [InlineData(true, 3, -68)]
    [InlineData(true, 4, -68)]
    [InlineData(true, 5, -67)]
    [InlineData(true, 6, -67)]
    [InlineData(true, 7, -66)]
    [InlineData(false, 0, -54)]
    [InlineData(false, 1, -53)]
    [InlineData(false, 2, -53)]
    [InlineData(false, 3, -52)]
    [InlineData(false, 4, -52)]
    [InlineData(false, 5, -51)]
    [InlineData(false, 6, -51)]
    [InlineData(false, 7, -50)]
    public void OfficerRetreatUsesTheGlobalClockAndKeepsTheLastStepForRelease(bool bit, int phase, int lastY)
    {
        WithOfficer(bit, (actor, player, read) =>
        {
            var first = actor as BitOfficer;
            var second = actor as ByteOfficer;
            void Tick()
            {
                if (bit) first!.Control.Advance((64, 159), 0, () => 0, read);
                else second!.Control.Advance((64, 159), 0, false, false, read);
            }
            if (bit) first!.Control.Finish(false);
            else second!.Control.Finish(false);
            for (int i = 0; i < (bit ? 32 : 33); i++) Tick();
            Assert.True(bit ? first!.Control.Phase == BitPhase.Retreat : second!.Control.Phase == BytePhase.Retreat);

            int anchor = bit ? 151 : 135;
            int reached = (bit ? 46 : 44) - phase;
            int amplitude = 1;
            for (int i = 1; i <= reached; i++)
            {
                player.AlignX3LogicClock((byte)(phase + i));
                StepGansekiCarrier(actor);
                bool lower = ((phase + i) & 1) != 0;
                if (lower) amplitude += 1 << ((phase + i) / 8);
                Assert.Equal(anchor + (lower ? amplitude : -amplitude), (actor.Origin.Y - actor.Room.Y).Floor());
                Assert.False(actor.Exploding);
            }

            int Y() => bit ? first!.Control.Y.Floor() : second!.Control.Y;
            int Delay() => bit ? first!.Control.Timer : second!.Control.Timer;
            Assert.Equal(lastY, Y());
            Assert.Equal(32, Delay());
            if (bit)
                typeof(BitOfficer).GetProperty(nameof(BitOfficer.Control))!.SetValue(actor, BossSnapshot.Restore(first!.Control));
            else
                typeof(ByteOfficer).GetProperty(nameof(ByteOfficer.Control))!.SetValue(actor, BossSnapshot.Restore(second!.Control));
            for (int i = 31; i > 0; i--)
            {
                Tick();
                Assert.Equal((lastY, i), (Y(), Delay()));
                Assert.False(bit ? first!.Control.Phase == BitPhase.Exit : second!.Control.Phase == BytePhase.Exit);
            }
            Tick();
            Assert.True(bit ? first!.Control.Phase == BitPhase.Exit : second!.Control.Phase == BytePhase.Exit);
        });
    }
}
