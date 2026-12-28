using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static JsonElement ReadX1CapsuleActor(Entity actor) =>
        JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X1, actor), JsonSerializerOptions.Web);

    [Fact]
    public void X1CapsuleUninitializedActorsHaveNoBorrowedMovieState()
    {
        Entity[] uninitialized =
        [
            new ArmorCapsule(), new X1ArmorCapsuleHologramEffect(), new X1CapsulePortraitHUD(),
            new X1CapsuleDialogueHUD(), new X1ArmorCapsuleOverlayEffect(),
            new X1ArmorCapsuleParticleEffect(), new X1CapsuleCrystalEffect()
        ];
        foreach (var actor in uninitialized)
            Assert.Null(MovieSceneActors.Describe(OriginalGame.X1, actor));
    }

    [Fact]
    public void X1CapsuleMovieReadsDoNotAdvanceTheBeamOrCrystal()
    {
        PrepareEventSpawning();
        PrepareFacingSprite<X1ArmorCapsuleParticleEffect>(X1CapsulePresentation.BodyKey, "Original", 14);
        PrepareFacingSprite<X1CapsuleCrystalEffect>(X1CapsulePresentation.CrystalKey, "Original", 4);
        var particle = engine.Entities.Create<X1ArmorCapsuleParticleEffect>(new
        {
            Origin = new Vector(70.75, 618.5), Direction = Direction.LEFT, GrowthStage = (byte)7
        }).Target;
        var crystal = engine.Entities.Create<X1CapsuleCrystalEffect>().Target;
        particle.Spawn();
        FinishSpawn(particle);
        crystal.Spawn();
        FinishSpawn(crystal);
        var seed = engine.RNG.Value;
        var beamState = particle.ControlState!.Value;
        var crystalState = crystal.ControlState!.Value;
        for (int i = 0; i < 2; i++)
        {
            var beam = ReadX1CapsuleActor(particle);
            Assert.Equal(7, beam.GetProperty("growthStage").GetInt32());
            Assert.Equal(beamState.TargetY, beam.GetProperty("targetY").GetInt32());
            Assert.Equal(beamState.Velocity, beam.GetProperty("velocity").GetInt32());
            var spark = ReadX1CapsuleActor(crystal);
            Assert.True(spark.GetProperty("crystal").GetBoolean());
            Assert.Equal(crystalState.Entry, spark.GetProperty("entry").GetInt32());
            Assert.Equal(crystalState.Remaining, spark.GetProperty("remaining").GetInt32());
        }
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Equal(beamState, particle.ControlState);
        Assert.Equal(crystalState, crystal.ControlState);
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X2, particle));
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X3, crystal));
    }
}
