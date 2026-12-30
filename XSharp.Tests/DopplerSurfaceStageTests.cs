using System.Runtime.InteropServices;
using System.Security.Cryptography;

using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerSurfaceStageTests
{
    private sealed class WithMap : FactAttribute
    {
        public WithMap()
        {
            var names = typeof(DopplerSurfaceStageTests).Assembly.GetManifestResourceNames();
            if (!names.Contains("Objects/X3/DopplerRise.bin") || !names.Contains("Objects/X3/DopplerVirus.bin"))
                Skip = "Requires the final room and BG2 transfer.";
        }
    }

    [WithMap]
    public void TheAscentReplacesTheKaiserMapInTheUpperBackgroundPass()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(13, 0, levelTest: true);
        var game = stage.Game;
        Assert.True(game.X3RiseAvailable);
        var event20 = game.Entities.Create<DopplerSigmaAscent>().Target;
        event20.NotifySpawn();
        event20.PostSpawn();
        Assert.True(event20.UpperBackgroundOverActors);
        var control = event20.Control;
        void Step(int cameraX = 1792) => control.Advance(cameraX, 1920, 2560, 2560);
        Step();
        var mock = Mock.Get(game);
        Box[] Draw(int layer)
        {
            mock.Invocations.Clear();
            game.World.RenderBackground(layer, event20);
            return mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite))
                .Select(c => Assert.IsType<Box>(c.Arguments[3])).ToArray();
        }

        Assert.Empty(Draw(0));
        Assert.Empty(Draw(1));
        for (int i = 0; i < 199; i++) Step();
        Assert.Empty(Draw(1));
        Step();
        Vector start = game.WorldCameraLeftTop.RoundToFloor();
        Assert.Equal(new Box(start + (0, 223), 256, 88), Assert.Single(Draw(1)));
        for (int i = 200; i <= 248; i++) Step();
        Assert.Empty(Draw(0));
        Assert.Equal(new Box(start + (0, 176), 256, 88), Assert.Single(Draw(1)));
        var call = mock.Invocations.Single(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
        var image = Assert.IsAssignableFrom<ITexture>(call.Arguments[0]);
        Assert.Same(game.BackgroundPalette, call.Arguments[1]);
        Assert.True(Enumerable.Range(113, 7).Select(game.BackgroundPalette.GetColor).Distinct().Count() > 1);
        Assert.Equal(Format.L8, image.Format);
        Assert.Equal((256, 88), (image.Width, image.Height));
        byte[] bytes = new byte[256 * 88];
        var pixels = image.LockRectangle();
        try
        {
            for (int i = 0; i < 88; i++)
                Marshal.Copy(IntPtr.Add(pixels.DataPointer, i * pixels.Pitch), bytes, i * 256, 256);
        }
        finally { image.UnlockRectangle(); }
        Assert.Equal("9FE62BBC65FBC7874F8320F330DB3C25B46748C8A196A1C57562E950A3AB183D",
            Convert.ToHexString(SHA256.HashData(bytes)));
        game.World.BackgroundLayout.UpLayerVisible = false;
        Assert.Empty(Draw(1));
        game.World.BackgroundLayout.UpLayerVisible = true;
        Step(1810);
        var wraps = Draw(1);
        Assert.Equal(2, wraps.Length);
        Assert.Equal(new Box(start + (-18, 176), 256, 88), wraps[0]);
        Assert.Equal(new Box(start + (238, 176), 256, 88), wraps[1]);
    }

    [WithMap]
    public void OnlyTheFirstEventAsksForTwoIndependentEnemyRecords()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(13, 0, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 400 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        Assert.True(game.X3RiseAvailable);
        var entry = game.Entities.Create<DopplerSigmaAscent>().Target;
        entry.Spawn();
        for (int i = 0; i < 6; i++) stage.Tick();
        Assert.True(entry.Alive && entry.Control.Action == 2);
        var actors = game.Entities.OfType<DopplerSigmaSurface>().Where(a => a.Alive).ToArray();
        Assert.Equal(2, actors.Length);
        var band = Assert.Single(actors, a => !a.SolidBand);
        var floor = Assert.Single(actors, a => a.SolidBand);
        Assert.NotEqual(0, (int)band.CameraEventSlotAddress);
        Assert.NotEqual(band.CameraEventSlotAddress, floor.CameraEventSlotAddress);
        Assert.Equal(2, floor.Control.Action);
        Assert.False(floor.Control.Submitted);
        Assert.InRange(band.Control.Timer, 242, 248);
        var duplicate = game.Entities.Create<DopplerSigmaAscent>().Target;
        duplicate.Spawn();
        for (int i = 0; i < 5; i++) stage.Tick();
        Assert.False(duplicate.Alive);
        Assert.Equal(2, game.Entities.OfType<DopplerSigmaSurface>().Count(a => a.Alive));
    }

    [WithMap]
    public void ContactWithTheVirusWaitsForTheSeparateBandBeforeTakingDamage()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(13, 0, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 400 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        Assert.True(game.X3RiseAvailable && game.X3VirusAvailable);
        var player = game.Player;
        player.Invincible = false;
        player.GodMode = false;
        var camera = game.Camera;
        Vector start = (1792, 1920);
        game.CameraConstraintsBox = new Box(start, 256, 224);
        camera.SetOrigin(camera.Origin + start - camera.LeftTop, false);
        Assert.Equal(start, game.WorldCameraLeftTop.RoundToFloor());
        player.Origin = (1920, 1992);
        player.Velocity = (1, 0);
        Assert.False(player.IsDamageImmune);
        Assert.True(player.CheckTouchingEntities);

        static void Visit(Entity actor)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        DopplerSigmaVirus Contact()
        {
            var virus = game.Entities.Create<DopplerSigmaVirus>().Target;
            virus.NotifySpawn();
            virus.PostSpawn();
            var flight = virus.Control;
            for (int i = 0; i < 500 && (flight.Step != 2 || flight.Phase != 2); i++)
                flight.Advance(flight.Ready, start, player.Origin, i);
            Assert.Equal((2, 2, 2), (flight.Action, flight.Step, flight.Phase));
            Visit(virus);
            Assert.Equal(4, flight.Phase);
            return virus;
        }

        // A full pool can leave the face without a damage actor.
        int health = player.Health.Floor();
        var absent = Contact();
        Assert.False(player.EncounterHeld);
        absent.Kill();
        var band = game.Entities.Create<DopplerSigmaSurface>().Target;
        band.Origin = (0.5, 0.25);
        band.NotifySpawn();
        band.PostSpawn();
        for (int i = 0; i <= 248; i++) Visit(band);
        Assert.True(band.Control.Submitted);
        Assert.Equal(new Vector(1920.5, 2116.25), band.Origin);
        var face = Contact();
        Assert.True(player.IsEncounterHeldBy(band));
        Assert.False(player.IsEncounterHeldBy(face));
        Visit(player);
        Assert.True(player.EncounterHeld);
        Assert.Equal(health, player.Health.Floor());

        game.CameraConstraintsBox = new Box(1792, player.PixelOrigin.Y - 196, 256, 224);
        Visit(band);
        Assert.Equal(health - 1, player.Health.Floor());
        Assert.False(player.EncounterHeld);
        Assert.False(player.TakingDamage);
        Visit(player);
        Assert.True(player.TakingDamage);
        Visit(band);
        Assert.Equal(health - 1, player.Health.Floor());
    }
}
