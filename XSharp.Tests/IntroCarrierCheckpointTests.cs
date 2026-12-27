using System.Runtime.CompilerServices;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class IntroCheckpointProbe : MMXCore
    {
        public void Load(ushort stage, int family)
        {
            // Synthetic LoROM, with enough directory space for LoadCheckpoints.
            byte[] payload = new byte[0x40000];
            "MEGAMAN X "u8.CopyTo(payload.AsSpan(0x7FC0));
            payload[0x7FDC] = payload[0x7FDD] = 0xFF;
            Assert.True(LoadNewRom(new MemoryStream(payload)));
            Assert.Equal(1, CheckROM());
            SetLevel(stage, 0);
            eventTable[0].Add(new() { type = 2, eventId = 0x0B, eventSubId = 1 });
            eventTable[1].Add(new() { type = (byte)family, eventId = 0x0E });
            LoadCheckpoints();
        }
    }

    [Theory]
    [InlineData(0, 2, 3)]
    [InlineData(0, 3, 2)]
    [InlineData(1, 2, 2)]
    public void IntroCarrierCheckpointIsSelectedByItsControllerDuringExport(int stage, int family, int expected)
    {
        using var probe = new IntroCheckpointProbe();
        probe.Load((ushort)stage, family);
        Assert.Equal(expected, probe.CheckpointCount);
    }

    private static LevelPackage IntroCheckpointPackage([CallerFilePath] string source = "")
    {
        using var file = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
            "../XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel"));
        return LevelPackage.Read(file);
    }

    private void InstallIntroCheckpoints(JsonLevelLoader loader)
    {
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var type = typeof(Checkpoint);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        loader.ApplyCheckpoints(engine);
        foreach (var point in engine.Checkpoints)
        {
            engine.spawnedEntities.Remove(point.Target);
            FinishSpawn(point.Target);
        }
    }

    [Fact]
    public void IntroCarrierCheckpointSelectsItsOwnSpawnAndGraphicsWithoutChangingTheArchive()
    {
        var package = IntroCheckpointPackage();
        string original = package.Entries["checkpoints/checkpoints.json"].GetRawText();
        var loader = new JsonLevelLoader(package);
        Assert.Equal(3, loader.CheckpointCount);
        loader.ValidateCheckpoint(2);
        Assert.Throws<ArgumentOutOfRangeException>(() => loader.ValidateCheckpoint(3));
        Assert.Equal(new LevelResourceState(0, 0, 0), loader.ResourcesFor(0));
        Assert.Equal(new LevelResourceState(5, 0, 1), loader.ResourcesFor(1));
        Assert.Equal(new LevelResourceState(7, 1, 3), loader.ResourcesFor(2));
        var selected = new JsonLevelLoader(package.ForResources(loader.ResourcesFor(2)), package);
        Assert.Equal(3, selected.CheckpointCount);
        PrepareEventSpawning();
        InstallIntroCheckpoints(selected);
        Assert.Equal(new Vector(128, 256), engine.Checkpoints[0].Target.CharacterPos);
        Assert.Equal(new Vector(3649, 256), engine.Checkpoints[1].Target.CharacterPos);
        var point = engine.Checkpoints[2].Target;
        Assert.Equal(2, point.Point);
        Assert.Equal(new Vector(6767, 256), point.CharacterPos);
        Assert.Equal(new Vector(6639, 256), point.CameraPos);
        Assert.Equal(new Vector(3319, 0), point.BackgroundPos);
        Assert.Equal(new Vector(0, -128), point.ForceBackground);
        Assert.Equal(engine.Checkpoints[1].Target.Hitbox, point.Hitbox);
        Assert.Equal(0u, point.Scroll);
        Assert.Equal(10, point.TeleportCollisionDelay);
        Assert.Equal(original, package.Entries["checkpoints/checkpoints.json"].GetRawText());
    }

    [Fact]
    public void IntroCarrierCheckpointAdvancesBeforeEnemyAllocationWithoutReloading()
    {
        var carrier = PrepareCarrierImport(false);
        InstallIntroCheckpoints(new JsonLevelLoader(IntroCheckpointPackage()));
        engine.RecordRespawnCheckpoint(engine.Checkpoints[1]);
        var bounds = new Box(0, 256, 7168, 224);
        engine.CameraConstraintsBox = bounds;
        engine.Camera.SetOrigin((7008, 384), false);
        var resources = engine.CurrentResourceState;
        var slots = RoadAttackerCarrier.EnemySlots(engine).Pool;
        SpawnImportedActor(carrier);
        void Tick(double x)
        {
            engine.Player.Origin = new Vector(x, 436);
            carrier.PreThink();
            carrier.DoFrame();
            carrier.PostThink();
        }
        Tick(7007.75);
        Assert.Same(engine.Checkpoints[1].Target, engine.CurrentCheckpoint);
        Tick(7008);
        Assert.Same(engine.Checkpoints[2].Target, engine.CurrentCheckpoint);
        Assert.Equal(bounds, engine.CameraConstraintsBox);
        Assert.Equal(resources, engine.CurrentResourceState);
        // Live allocation is owned by the pool. CameraEventSlotAddress
        // is only populated when restoring this actor from a saved slot.
        Assert.False(slots.TryGetOwnedSlot(carrier.Index, out _));
        Assert.Equal(-1, carrier.Startup);
        Tick(7009);
        Assert.True(slots.TryGetOwnedSlot(carrier.Index, out var slot));
        Assert.Equal(0x0E68, slot.Address);
        Assert.Equal(0, carrier.Startup);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void IntroCarrierCheckpointWarmupReusesOnlyTheWaitingPlacement(bool held)
    {
        var carrier = PrepareCarrierImport(held);
        InstallIntroCheckpoints(new JsonLevelLoader(IntroCheckpointPackage()));
        engine.RecordRespawnCheckpoint(engine.Checkpoints[2]);
        SpawnImportedActor(carrier);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        var ram = CarrierRam(held);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, _ => throw new InvalidOperationException()));
        Assert.Same(carrier, Assert.Single(engine.Entities.OfType<RoadAttackerCarrier>()));
        Assert.Equal(0x0E68, carrier.CameraEventSlotAddress);
        Assert.Equal(held, engine.Player.EncounterHeld);
        Assert.False(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
    }
}
