using System.Text.Json.Nodes;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(9, 0x5A, 2560, 0, typeof(Violen))]
    [InlineData(10, 0x61, 2560, 256, typeof(SergesTank))]
    [InlineData(11, 0x59, 3072, 3072, typeof(AgileFlyer))]
    public void FortressDoorTransfersControlOnceToThePackagedActor(int stage, int id, int left, int top, Type target)
    {
        PrepareX2EncounterPlayer();
        PrepareEventSpawning();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Door Opening", "fixture"), new("Door Closing", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Door Opening"] = 0, ["Door Closing"] = 1 });
        Set("cameraConstraints", new List<Vector>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { target, typeof(BossDoor) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<BossDoorSprite>("BoosDoor", "Closed", 1);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (string name in new[] { "Opening", "PlayerCrossing", "Closing" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 32, 48), new Box(-8, -23, 32, 48));
        if (target == typeof(Violen)) PrepareFacingSprite<Violen>("X2.Violen", "Original", 27);
        if (target == typeof(SergesTank)) PrepareFacingSprite<SergesTank>(SergesTankArt.Pilot, SergesTankArt.Sequence, 46);

        var bounds = new Box(left - 512, top, 768, 224);
        var package = X2EncounterTerrain(stage.ToString("00"), bounds);
        engine.UseOriginalObjectSlots = true;
        engine.CameraConstraintsBox = bounds;
        engine.Camera.LeftTop = (left - 512, top);
        var player = NewX2EncounterPlayer();
        player.NoClip = false;
        player.CheckTouchingEntities = true;
        engine.Content.RegisterModule(new X2BossesModule());

        // Retain both authored door records and their native counterparts.
        // Use the production placement path, including its stage filter.
        var source = LevelPackageTests.Fixture();
        source["level.json"]["game"] = "X2";
        source["level.json"]["stageId"] = stage;
        source["level.json"]["nativeControllers"] = true;
        var doors = new JsonArray();
        foreach (var e in package.Entries["events/native.json"].EnumerateArray())
            if (e.GetProperty("type").GetInt32() == 0 && e.GetProperty("id").GetInt32() == 7)
                doors.Add(JsonNode.Parse(e.GetRawText()));
        source["events/native.json"] = doors;
        foreach (var e in package.Entries["entities/entities.json"].EnumerateArray())
        {
            string name = e.GetProperty("ClassName").GetString()!;
            if (name == "boss_door" || name == "original_object" && e.GetProperty("Properties").GetProperty("id").GetInt32() == id)
                source["entities/entities.json"].AsArray().Add(JsonNode.Parse(e.GetRawText()));
        }
        using var archive = LevelPackageTests.Archive(source);
        foreach (var place in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            place(engine);
        engine.CompleteGameplaySpawns();
        var boss = Assert.IsAssignableFrom<Boss>(engine.Boss);
        Assert.IsType(target, boss);
        Assert.False(boss.Alive || engine.BossBattle);
        var panels = engine.Entities.OfType<BossDoor>().OrderBy(d => d.Origin.X.Floor()).ToArray();
        Assert.Equal(2, panels.Length);
        var scan = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        for (int i = 0; i < panels.Length; i++)
        {
            var door = panels[i];
            Assert.Equal(i == 1, door.StartBossBattle);
            engine.Camera.NoConstraints = true;
            engine.Camera.LeftTop = (left - 512 + 256 * i, top);
            scan.OnCameraUpdated();
            engine.CompleteGameplaySpawns();
            var stageDoor = Assert.Single(engine.Entities.OfType<X2VerticalDoor>().Where(d => d.Origin == door.Origin));
            stageDoor.PreThink();
            stageDoor.DoFrame();
            stageDoor.PostThink();
            Assert.True(stageDoor.AdmitsContact,
                $"panel {i}, {stageDoor.Phase}, alive={stageDoor.Alive}, slot={stageDoor.CameraEventSlotAddress}, freeze={engine.FreezingSprites}");
            player.Origin = door.Origin - (4, 0);
            door.PreThink();
            door.DoFrame();
            door.PostThink();
            Assert.True(player.CrossingBossDoor && player.InputLocked, $"panel {i}, {door.State}, player {player.Origin}");
            Assert.Equal(BossDoorState.OPENING, door.State);
            // Supply the animation completion signals. Let the actual
            // crossing move X and expose each entering camera column.
            door.State = BossDoorState.OPEN;
            for (int step = 0; step < 160 && door.State == BossDoorState.OPEN; step++)
            {
                player.Tick(Keys.NONE);
                door.OnPlayerCrossing(step);
                scan.OnCameraUpdated();
            }
            Assert.Equal(BossDoorState.CLOSING, door.State);
            Assert.Equal(left + 256 * (i - 1), engine.Camera.Left.Floor());
            Assert.True(player.Origin.X > door.Origin.X);
            door.State = BossDoorState.READY;
            Assert.False(player.CrossingBossDoor);
            Assert.Equal(i == 1, engine.BossBattle);
            Assert.Equal(i == 1, engine.BossIntroducing);
            Assert.Equal(i == 1, player.InputLocked);
            Assert.Same(boss, engine.Boss);
        }
        Assert.Equal(0, engine.DelayedActionFrames);
        engine.DelayedAction();
        engine.CompleteGameplaySpawns();
        Assert.True(boss.Alive);
        Assert.Same(boss, Assert.Single(engine.Entities.OfType<Boss>().Where(b => b.Alive)));
        // A cancelled entry has no defeat callback to release its lock.
        boss.Kill();
        Assert.False(engine.BossBattle || engine.BossIntroducing);
        Assert.False(player.InputLocked || player.Invincible);
        Assert.Null(engine.Boss);
    }
}
