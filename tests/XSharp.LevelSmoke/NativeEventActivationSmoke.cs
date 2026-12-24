using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class NativeEventActivationSmoke
{
    internal static int Run(BaseEngine engine)
    {
        void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
        int Cached(string field) => ((System.Collections.ICollection) typeof(BaseEngine)
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        void VerifyMuted()
        {
            for (int i = 0; i < 8; i++)
                Require(engine.GetSoundChannelByIndex(i) is NAudioSoundChannel { Muted: true, OutputVolume: 0 },
                    $"Activation test channel {i} was not muted.");
        }
        VerifyMuted();
        var origin = typeof(Entity).GetProperty("ProximitySpawnOrigin", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Vector Home(Entity entity) => ((Vector) origin.GetValue(entity)!).RoundToFloor();
        var actor = engine.Entities.OfType<Sprite>().FirstOrDefault(e => e is Aclanda { IsHead: false } or GunVolt)
            ?? throw new InvalidOperationException("Choose a stage containing Aclanda or Gun Volt.");
        var home = Home(actor);
        int x = home.X.Floor(), y = home.Y.Floor(), column = x & ~31;
        int top = System.Math.Max(0, y - 112);
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        engine.Camera.FocusOn = null!;
        engine.Player.NoClip = true;
        engine.Player.Origin = (x - 64, y);
        void MoveCamera(int left) => engine.Camera.SetOrigin(left + 128, top + 128, false);
        void Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                BaseEngine.RunSingleFrame();
                VerifyMuted();
            }
        }
        // Enter from beyond the right-hand retirement boundary, then scan the placement's left column.
        MoveCamera(column + 512);
        Frames(3);
        MoveCamera(column);
        Frames(3);
        Require(actor.Alive && !actor.MarkedToRemove, "The entering column did not activate the actor.");
        Require(!actor.Respawnable, "Native combat destruction must retain this event's consumed state.");
        MoveCamera(column + 512);
        Frames(3);
        Require(actor.Dead && actor.KilledOnOffscreen, "Distance retirement did not rearm the placement.");
        MoveCamera(column);
        Frames(3);
        Require(actor.Alive && !actor.MarkedToRemove, "The retired actor did not reactivate.");
        Require(actor.Origin.X.Floor() == x && actor.Origin.Y.Floor() == y, "Reactivation used the wrong placement.");
        string kind = actor.GetType().Name;
        actor.Kill();
        Frames(1);
        Require(!engine.Entities.Contains(actor), "Destroyed actor remained eligible for streaming.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        state.Position = 0;
        engine.Deserialize(new BinaryReader(state));
        VerifyMuted();
        MoveCamera(column + 512);
        Frames(3);
        MoveCamera(column);
        Frames(3);
        Require(!engine.Entities.OfType<Sprite>().Any(e => e.GetType() == actor.GetType() && Home(e) == home && (e.Alive || e.Spawning)),
            "A destroyed actor reappeared after restoring the complete engine snapshot.");
        Require(Cached("spriteSheets") == sheets && Cached("precachedSounds") == sounds, "Streaming loaded late assets.");
        Require(engine.ROMPath == null, "Streaming acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativeEventActivation = true,
            actor = kind,
            originalSlots = engine.UseOriginalObjectSlots,
            distanceReentry = true,
            combatRemoval = true,
            restoredRemoval = true,
            noLateAssets = true,
            noRom = true,
            muted = true
        }));
        return 0;
    }
}
