using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;

// Capture the scroll and the handoff as observed by a running packaged level.
// Never keep entity references across Deserialize, which replaces the level actors.
internal sealed class DoorReplay
{
    private readonly int index;
    private readonly MemoryStream state = new();
    private readonly List<object> frames = new();

    public DoorReplay(BaseEngine engine, BossDoor door)
    {
        index = door.Index;
        using var writer = new BinaryWriter(state, Encoding.UTF8, true);
        engine.Serialize(writer);
        Record(engine);
    }

    private object Sample(BaseEngine engine)
    {
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Index == index);
        var control = engine.Entities.OfType<NativeCameraBoundsController>().SingleOrDefault(c => c.Alive);
        var camera = engine.Camera;
        var x = engine.Player;
        var shield = engine.Entities.OfType<XSharp.Engine.Entities.Effects.X3BodyBarrierEffect>().SingleOrDefault(e => e.Alive);
        return new
        {
            door.State, door.Enabled, camera.LeftTop, camera.NoConstraints, Following = camera.FocusOn == x,
            engine.CameraConstraintsBox, Effective = control?.EffectiveBounds, Requested = control?.RequestedBounds,
            Barrier = shield?.Origin, Attached = shield?.Parent == x,
            BarrierFrame = shield?.CurrentAnimation?.CurrentFrame, BarrierVisible = shield?.Visible,
            x.Origin, x.Velocity, PlayerState = x.State, x.CrossingBossDoor, x.InputLocked,
            Animation = x.CurrentAnimation?.Name, Frame = x.CurrentAnimation?.CurrentFrame, engine.FreezingSprites,
            engine.BossBattle, engine.BossIntroducing, BossAlive = engine.Boss?.Alive, BossOrigin = engine.Boss?.Origin
        };
    }

    public void Record(BaseEngine engine) => frames.Add(Sample(engine));

    public void Verify(BaseEngine engine)
    {
        state.Position = 0;
        using var reader = new BinaryReader(state);
        engine.Deserialize(reader);
        for (int i = 0; i < frames.Count; i++)
        {
            if (i != 0) BaseEngine.RunSingleFrame();
            var actual = Sample(engine);
            if (!frames[i].Equals(actual))
                throw new InvalidOperationException($"Door {index} diverged at restored update {i}. Expected {frames[i]}, got {actual}.");
        }
    }
}
