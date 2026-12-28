using System.Text.Json.Nodes;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Effects;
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
    private (LadderGapPhysicsTests.Probe Player, Boss Boss, BossDoor[] Panels, CameraEventSpawner Scan)
        LoadX2BossDoors(int stage, int left, int top, Type target, params int[] ids)
    {
        PrepareX2EncounterPlayer();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        foreach (string cue in new[] { "Door Opening", "Door Closing", "Boss Defeated", "X Hurt", "X Die" })
        {
            var sounds = Get<List<PrecachedSound>>("precachedSounds");
            Get<Dictionary<string, int>>("precachedSoundsByName")[cue] = sounds.Count;
            sounds.Add(new(cue, "fixture"));
        }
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

        if (target == typeof(WheelGator))
        {
            // The encounter probe normally loops its poses after four
            // ticks. Use the actual death hold for the submerged shot.
            var dying = engine.GetSpriteSheetByName("X").GetFrameSequence("Dying");
            dying.LoopFromFrame = -1;
            dying.AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 30 - dying.Count);
            PrepareFacingSprite<WheelGator>(WheelGatorAtlas.Sheet, "Body", 128);
            PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
            PrepareFacingSprite<BossDefeatExplosion>("Explosion", "Explosion", 22);
            foreach (var type in new[] { typeof(WheelGatorArena), typeof(WheelGatorShot), typeof(ReinforcedProbe) })
                actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        }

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
            if (name == "boss_door" || name == "original_object" && ids.Contains(e.GetProperty("Properties").GetProperty("id").GetInt32()))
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
        return (player, boss, panels, scan);
    }
}
