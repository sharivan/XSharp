using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class SaberControlTests
{
    [Theory] [InlineData(false)] [InlineData(true)]
    public void SourceChargeQueuesSaberBehindTheRequiredBusterStocksAndPreservesItsBlink(bool arms)
    {
        var charge=new X3BusterChargeControl();
        SnesBusterChargeControl.Result Tick(bool held,bool pressed=false,bool frozen=false,byte frame=0)
            =>charge.Step(held,pressed,frozen,true,arms,false,frame,true);
        for(int i=0;i<(arms?201:81);i++)Tick(true,i==0);
        Assert.Equal(arms?128:0,charge.Snapshot.SaberStored);
        var release=Tick(false);
        Assert.Equal(12,charge.Snapshot.Phase);
        Assert.Equal(arms?128:1,charge.Snapshot.SaberStored);
        // The upgraded path starts its blink before release. Its one-update
        // timer expires on release, whereas the ordinary path starts it here.
        Assert.Equal(arms?10:8,charge.Snapshot.PaletteIndex);
        Assert.Equal(0,NativeChargeParticles.Stage(OriginalGame.X3,3,charge.Snapshot));
        if(arms)
        {
            Assert.Equal(1,release.ArmRequest);Assert.False(release.SaberRequest);
            Assert.Equal(2,charge.ConsumeStored(false));
            var second=Tick(true,true);Assert.Equal(2,second.ArmRequest);Assert.False(second.SaberRequest);
            var before=charge.Snapshot;
            Assert.Equal(2,charge.ConsumeStored(true));
            Assert.Equal(before.PaletteLevel,charge.Snapshot.PaletteLevel);
            Assert.Equal(before.PaletteTimer,charge.Snapshot.PaletteTimer);
        }
        else Assert.Equal(PlayerWeaponKind.Charged,release.Shot);
        var blocked=Tick(true,true,true,16);Assert.False(blocked.SaberRequest);Assert.Null(blocked.Shot);
        Assert.NotEqual(0,charge.Snapshot.SaberStored);
        var saved=JsonSerializer.Deserialize<SnesBusterChargeControl.State>(JsonSerializer.Serialize(charge.Snapshot));
        charge.Restore(saved);
        var saber=Tick(true,true);
        Assert.True(saber.SaberRequest);Assert.Null(saber.Shot);Assert.Equal(0,charge.Snapshot.SaberStored);
        Assert.Equal(0,charge.Snapshot.Phase);Assert.Equal(0,charge.Snapshot.PaletteLevel);
        Assert.Throws<ArgumentException>(()=>new X2BusterChargeControl().Restore(saved));
    }

    [Theory] [InlineData(false)] [InlineData(true)]
    public void SourceGroundAndAirSaberEmitOnUpdateEightAndCompleteOnOldTerminalMarker(bool air)
    {
        var action=new X3SaberActionControl();action.Begin(air);int emits=0;
        for(int tick=1;tick<=54;tick++)
        {
            var step=action.Step(false,!air,true);
            Assert.Equal(tick==8,step.Emit);Assert.Equal(tick==54,step.Complete);
            if(step.Emit)emits++;
            var copy=new X3SaberActionControl();
            copy.Restore(JsonSerializer.Deserialize<X3SaberActionControl.State>(JsonSerializer.Serialize(action.Snapshot)));
            Assert.Equal(action.Image,copy.Image);Assert.Equal(action.Snapshot,copy.Snapshot);action=copy;
        }
        Assert.Equal(1,emits);Assert.False(action.Active);
    }

    [Fact]
    public void JumpingAtTheEmissionMarkerResumesTheAirScriptWithoutLosingTheSlash()
    {
        var action=new X3SaberActionControl();action.Begin(false);
        for(int i=1;i<=7;i++)action.Step(false,true,true);
        Assert.Equal(8,action.Image);
        var jump=action.Step(true,true,true);Assert.True(jump.JumpImpulse);Assert.False(jump.Emit);
        Assert.True(action.Step(false,false,true).DeferredMotion);
        Assert.Equal(16,action.Image);
        Assert.True(action.Step(false,false,true).Emit);
    }

    [Theory] [InlineData(false)] [InlineData(true)]
    public void MeleeArcUsesNativeDamageWindowsAndTheArmBeamMarkerIsDelayedUntilOldFlagChange(bool right)
    {
        var sword=new X3SaberMeleeControl();sword.Initialize(new(128,128),right,false);
        Assert.Equal(new Vector(right?-13:13,-13),sword.Hitbox.Origin);
        for(int tick=2;tick<=12;tick++)
        {
            sword.Step(new(128,128),false,true,true);
            Assert.Equal(tick==9,sword.EmitBeam);
            Assert.Equal(tick<8,sword.CanDamage);
            Assert.Equal(tick<12,sword.Alive);
            using var bytes=new MemoryStream();using var binary=new BinarySerializer(bytes);
            binary.WriteObject(sword);bytes.Position=0;
            var copy=Assert.IsType<X3SaberMeleeControl>(binary.ReadObject());binary.Resolve();
            Assert.Equal(sword.Image,copy.Image);Assert.Equal(sword.Hitbox,copy.Hitbox);sword=copy;
        }
    }

    [Fact]
    public void BeamUsesOriginalSpeedSpawnOffsetAndReceiverIdentity()
    {
        var beam=new X3SaberBeamControl();beam.Initialize(new(128,128),true);
        Assert.Equal(new Vector(160,128),beam.Origin);Assert.Equal(new Vector(-3,0),beam.Hitbox.Origin);
        beam.Step(true);Assert.Equal(new Vector(168,128),beam.Origin);
        beam.Hit(true);Assert.True(beam.Alive);beam.Hit(false);Assert.True(beam.Attached);
        Assert.Equal(10,X3SaberData.MeleeDamage);Assert.Equal(48,X3SaberData.BeamDamage);
    }

    [Fact]
    public void SaberWaveWaitsFourteenUpdatesWithoutDrawingOrCheckingTheTarget()
    {
        var beam = new X3SaberBeamControl();
        beam.Initialize((80, 40), true);
        Assert.True(beam.Visible);
        beam.Hit(false);
        for (int i = 0; i < 14; i++)
        {
            beam.Step(false, (150, 70), false);
            Assert.True(beam.Alive);
            Assert.False(beam.Visible);
            Assert.False(beam.DamagePulse);
            Assert.Equal(new Vector(112, 40), beam.Origin);
        }
        beam.Step(false, (150, 70), true);
        Assert.True(beam.Visible);
        Assert.Equal(new Vector(150, 70), beam.Origin);
        beam.Step(true, (180, 70), false);
        Assert.False(beam.Visible);
        Assert.False(beam.Alive);
    }

    [Theory]
    [InlineData(true, 0, 0)]
    [InlineData(false, 128, 16)]
    public void SurvivingBeamAttachesAfterFourteenUpdatesAndPulsesOnlyTheFirstThreeTerminalCycles(bool right, byte fx, byte fy)
    {
        var beam = new X3SaberBeamControl();
        beam.Initialize(new(128.75, 128.5), right, new(0x1118, fx, fy));
        var fractions = new Vector(fx / 256.0, fy / 256.0);
        Assert.Equal(new Vector(right ? 160 : 96, 128) + fractions, beam.Origin);
        beam.Hit(false);
        var impact=beam.Origin;var pulses=new List<int>();
        for(int tick=1;tick<=73;tick++)
        {
            beam.Step(false,new(200.25+tick,100.75));
            Assert.False(beam.CanDamage);
            if(tick<=14)Assert.Equal(impact,beam.Origin);
            else Assert.Equal(new Vector(200+tick,100) + fractions,beam.Origin);
            if(beam.DamagePulse)pulses.Add(tick);
            Assert.Equal(tick>=43,beam.UpsideDown);
            Assert.Equal(tick is >= 28 and < 43 or >= 58 ? !right : right, beam.FacingRight);
            Assert.Equal(tick >= 15, beam.Visible);
            if (tick is 28 or 43 or 58 or 73) Assert.Equal(29, beam.Image);
            using var bytes=new MemoryStream();using var binary=new BinarySerializer(bytes);
            binary.WriteObject(beam);bytes.Position=0;
            var restored=Assert.IsType<X3SaberBeamControl>(binary.ReadObject());binary.Resolve();
            Assert.Equal(beam.Image,restored.Image);Assert.Equal(beam.Origin,restored.Origin);
            Assert.Equal(beam.FacingRight,restored.FacingRight);Assert.Equal(beam.DamagePulse,restored.DamagePulse);
            Assert.Equal(beam.UpsideDown,restored.UpsideDown);
            beam=restored;
        }
        Assert.Equal(new[]{28,43,58},pulses);Assert.False(beam.Alive);
        Assert.Equal(4,X3SaberData.AttachedDamage);
        beam.Step(true);
        Assert.False(beam.Visible);
    }
}
