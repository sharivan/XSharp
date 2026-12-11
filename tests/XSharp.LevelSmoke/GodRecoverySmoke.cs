using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class GodRecoverySmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        input(Keys.NONE);
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        foreach (var enemy in engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Enemy>().ToArray())
        {
            enemy.Respawnable = enemy.SpawnOnNear = false;
            enemy.Kill();
        }
        var player = engine.Player;
        player.GodMode = true;
        player.NoClip = false;
        for (int i = 0; i < 10; i++) BaseEngine.RunSingleFrame();
        Require(player.Landed && player.WorldCollider.Landed, "Initial Penguin point is not world support.");
        var safe = player.Origin;
        var health = player.Health;
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);

        // Mutate the recovery anchor before loading. Merely restoring position
        // would otherwise hide an omitted recovery field in the snapshot.
        player.Origin += (4, -16);
        player.State = PlayerState.FALL;
        player.Velocity = Vector.NULL_VECTOR;
        for (int i = 0; i < 40 && !player.Landed; i++) BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        Require(player.Landed && player.Origin.X != safe.X, "Second support did not change the recovery anchor.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        player = engine.Player;
        Require(player.GodMode, "God setting was not restored.");
        player.Origin = (player.Origin.X + 64, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.State = PlayerState.FALL;
        player.Velocity = (3, 5);
        BaseEngine.RunSingleFrame();
        Require(player.Alive && !player.Dying && !player.DeadByAbiss && player.Health == health,
            "Abyss recovery lost health or invoked death.");
        Require(player.Origin == safe && player.Landed && player.Velocity == Vector.NULL_VECTOR,
            "Snapshot did not restore the last safe tile anchor and grounded recovery.");
        input(Keys.JUMP);
        for (int i = 0; i < 4; i++) BaseEngine.RunSingleFrame();
        Require(player.Velocity.Y < 0 && player.Origin.Y < safe.Y, "Recovery disabled ordinary jump physics.");
        Console.WriteLine(JsonSerializer.Serialize(new { godRecovery = true, snapshotAnchor = true, healthPreserved = true,
            mapSupport = true, normalJump = true, muted = true }));
        return 0;
    }

    private static void Require(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }
}
