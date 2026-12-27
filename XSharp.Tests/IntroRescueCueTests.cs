using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.NPCs.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void IntroRescueSpeechWaitsForTheSecondDispatchAndEndsOnSilence()
    {
        PrepareIntroArmorTarget();
        var zero = engine.Entities.Create<Zero>().Target;
        SpawnImportedActor(zero);
        zero.ShowImage(4);
        var armor = new IntroArmorCombat(new RoadAttackerArrival((7400, 310)));
        var motion = new IntroRescueMotion(armor, (7300, 431), 7200, Vector.NULL_VECTOR) { AllyPhase = 6, AllyStep = 6 };
        zero.Converse(motion, 0, 0);
        Assert.Equal(6, motion.AllyStep);
        Assert.Null(zero.SpeechRemaining);

        // $88:A678 cannot also run $88:A68E on the same visit, even
        // when the first cue already points to the ally.
        zero.Converse(motion, 4, 0);
        Assert.Equal(8, motion.AllyStep);
        Assert.Equal(6, zero.SpeechRemaining);
        zero.Converse(motion, 4, 0);
        Assert.Equal(10, motion.AllyStep);
        for (int tick = 0; tick < 5; tick++)
            zero.Converse(motion, 4, 0);
        Assert.Equal(4, zero.IntroImage);
        Assert.Equal(1, zero.SpeechRemaining);
        zero.Converse(motion, 4, 0);
        Assert.Equal(6, zero.IntroImage);
        zero.Converse(motion, 4, 1);
        Assert.Equal(4, zero.IntroImage);
        Assert.Equal(6, zero.SpeechRemaining);

        zero.Converse(motion, 0, 0);
        Assert.Equal(12, motion.AllyStep);
        Assert.Null(zero.SpeechRemaining);
        for (int tick = 0; tick < 9; tick++)
            zero.Converse(motion, 4, 0);
        Assert.Equal(12, motion.AllyStep);
        Assert.Equal(4, zero.IntroImage);
    }
}
