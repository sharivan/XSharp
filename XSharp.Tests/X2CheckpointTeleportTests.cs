using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2CrystalSnailBeamExitsTheCeilingOnTheFirstEnabledProbe()
    {
        // Stage 06 checkpoint 3. World Y=512..655 is solid. The first
        // enabled foot sample moves from 648 (solid) to 656 (empty).
        for (int y = 0; y < 144; y += 16)
            engine.World.ForegroundLayout.AddMap((128, y), CollisionData.SOLID);
        for (int y = 144; y < 192; y += 16)
            engine.World.ForegroundLayout.AddMap((128, y), CollisionData.NONE);
        engine.World.ForegroundLayout.AddMap((128, 192), CollisionData.SOLID);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(128, 0) });
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (128, 0);
        player.BeginTeleport(16);
        for (int tick = 1; tick <= 23; tick++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal(tick >= 16, player.CheckCollisionWithWorld);
            Assert.True((FixedSingle)System.Math.Min(8 * tick, 175) == player.Origin.Y, $"tick={tick} state={player.State} pos={player.Origin} v={player.Velocity} box={player.CollisionBox} landed={player.Landed}");
            Assert.Equal((FixedSingle)8, player.Velocity.Y);
            Assert.Equal(tick > 22 ? PlayerState.SPAWN_END : PlayerState.SPAWN, player.State);
        }
        Assert.True(player.Landed);
    }

    [Fact]
    public void X2FlameStagCheckpointEnablesContactOnTheLastCountdownTick()
    {
        // Translate checkpoint 2 to camera-local coordinates. At world X 3200
        // the ceiling occupies [256,384), the floor begins at 432.
        for (int y = 0; y < 128; y += 16)
            engine.World.ForegroundLayout.AddMap((128, y), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((128, 176), CollisionData.SOLID);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(128, 0) });
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (128, 0);
        player.BeginTeleport(18);

        for (int tick = 1; tick <= 21; tick++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal(tick >= 18, player.CheckCollisionWithWorld);
            Assert.Equal((FixedSingle)System.Math.Min(8 * tick, 159), player.Origin.Y);
            Assert.Equal((FixedSingle)8, player.Velocity.Y);
            Assert.Equal(tick > 20 ? PlayerState.SPAWN_END : PlayerState.SPAWN, player.State);
        }
        Assert.True(player.Landed);
    }
}

public sealed class X2CheckpointTeleportTests
{
    private const string UsaSha1 = "637079014421563283CDED6AEAA0604597B2E33C";

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }

    [SourceFact]
    public void OriginalX2ReadyAndGameplayUseDifferentActorPasses()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal(UsaSha1, rom.Sha1);

        // READY dispatches the small pool, advances the camera and leaves
        // the phase only after the last small object (the banner) is gone.
        Call(0x0098B9, 0xD008);
        Assert.Equal(0x1818, rom.Number(0x00D00B, 2));
        Assert.Equal(0x1D18, rom.Number(0x00D026, 2));
        Call(0x0098BC, 0xDDDC);
        Call(0x0098BF, 0xDEDC);
        Call(0x0098C4, 0xD25A);
        Assert.Equal(0x1CF8, rom.Number(0x0098C8, 2));
        Assert.Equal(0xD0, rom.Number(0x0098CA)); // Branch over the phase change.
        Assert.Equal(4, rom.Number(0x0098CD));
        Assert.Equal(0xD2, rom.Number(0x0098CF));

        // The ordinary pass starts X before projectiles and enemies.
        Call(0x0098FF, 0xCE73);
        Assert.Equal(0x089428, rom.Number(0x00CEA5, 3));
        Call(0x00CED4, 0xD15A);
        Assert.Equal(0x1318, rom.Number(0x00D15D, 2));
        Call(0x00CEEE, 0xD1C1);
        Assert.Equal(0x0D18, rom.Number(0x00D1C4, 2));

        void Call(int address, int routine)
        {
            Assert.Equal(0x20, rom.Number(address));
            Assert.Equal(routine, rom.Number(address + 1, 2));
        }
    }

    [SourceFact]
    public void OriginalCheckpointDirectoryAndTeleportInstructionsMatchTheImportedRecords()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal(UsaSha1, rom.Sha1);
        Check(0x089591, "225BE600");         // Load checkpoint.
        Check(0x08959F, "A953A18520");       // Select the beam descriptor.
        Check(0x06A158, "00FF061108");       // Y - 1, radius 17.
        Check(0x0895C4, "A908852F");         // Suppress the floor lookahead.
        Check(0x00E663, "BDE2A48564");       // $A4C5 + 29,X -> +$64.
        Check(0x00CEA4, "22289408");         // Run player before map contact.
        Check(0x00CF1A, "2214C308");
        Check(0x089436, "A52B052C855E");     // Latch prior contact.
        Check(0x08A5F3, "A900F8851C");       // Up-positive signed 8.8 speed.
        Check(0x08A60A, "A564F002C664A55E8904");
        Check(0x08A621, "4C1FC6");           // Move if the prior floor bit was clear.
        Check(0x08C61F, "22AFD900");
        Check(0x08C31D, "A564D004225ECD08"); // Skip world contact while +$64 != 0.

        const int directory = 0x06A4C5;
        CheckPackages((stage, point, record) =>
        {
            int group = directory + rom.Number(directory + 2 * stage, 2);
            int address = directory + rom.Number(group + 2 * point, 2);
            if (stage == 4 && point == 2)
                Assert.Equal(0x06A807, address);
            for (int i = 0; i < record.Length; i++)
                Assert.Equal(rom.Number(address + i), (int)record[i]);
        });

        void Check(int address, string hex)
        {
            foreach (byte value in Convert.FromHexString(hex))
                Assert.Equal((int)value, rom.Number(address++));
        }
    }

    [Fact]
    public void AllShippedX2CheckpointsPreserveTheTeleportCounter() => CheckPackages(null);

    private static void CheckPackages(Action<int, int, byte[]>? compare, [CallerFilePath] string source = "")
    {
        int count = 0;
        for (int stage = 0; stage < 13; stage++)
        {
            using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
                "..", "XSharp.LevelSandbox", "Assets", "Levels", "X2", $"{stage:D2}.xlevel"));
            var entries = LevelPackage.Read(stream).Entries;
            var level = entries["level.json"];
            Assert.Equal(UsaSha1, level.GetProperty("sourceSha1").GetString());
            foreach (var checkpoint in entries["checkpoints/checkpoints.json"].EnumerateArray())
            {
                int point = checkpoint.GetProperty("id").GetInt32();
                byte[] record = Convert.FromHexString(checkpoint.GetProperty("nativeRecord").GetString()!);
                Assert.Equal(31, record.Length);
                Assert.Equal(record[29], checkpoint.GetProperty("teleportCollisionDelay").GetByte());
                Assert.Equal(record[29], JsonLevelLoader.ReadTeleportCollisionDelay(OriginalGame.X2, level, checkpoint));
                if (stage == 4 && point == 2)
                    Assert.Equal(18, record[29]);
                compare?.Invoke(stage, point, record);
                count++;
            }
        }
        Assert.Equal(42, count);
    }
}
