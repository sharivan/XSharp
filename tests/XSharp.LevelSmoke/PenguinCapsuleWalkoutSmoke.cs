using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class PenguinCapsuleWalkoutSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, bool holdRight = false)
    {
        void Tick(Keys held = Keys.NONE) { input(held); BaseEngine.RunSingleFrame(); }
        engine.EquipArmor(ArmorLoadout.Empty); engine.PlayerGodMode = true;
        var capsule = engine.Entities.OfType<ArmorCapsule>().Single(e =>
            e.Game == XSharp.Engine.Content.OriginalGame.X1 && e.Part == ArmorParts.Legs);
        var player = engine.Player;
        player.NoClip = true; player.Origin = capsule.Origin + new Vector(-64, 14);
        engine.Camera.NoConstraints = true;
        engine.Camera.MoveToLeftTop(capsule.Origin - new Vector(128, 112), new Vector(32767, 32767));
        for (int i = 0; i < 180; i++) Tick();
        player.NoClip = false; player.StopMoving();
        bool entered = false, complete = false;
        var frames = new HashSet<int>(); var trace = new List<object>();
        for (int i = 0; i < 3000; i++)
        {
            Tick(holdRight || !entered ? Keys.RIGHT : Keys.NONE);
            if (capsule.X1Dialogue is { } dialogue) dialogue.InputOverride = Keys.START;
            if (!entered && capsule.X1ControlState?.Phase == X1ArmorCapsuleWorldControl.Phase.Open &&
                capsule.PlayerScene?.Phase == X1CapsulePlayerScene.ScenePhase.Released)
            {
                player.Origin = capsule.Origin + new Vector(.375, 14);
                if (holdRight) player.Velocity = (engine.PlayerPhysics.WalkingSpeed, 0);
                else player.StopMoving();
                entered = true;
            }
            if (capsule.X1ControlState?.Acquisition is { Phase: X1ArmorCapsuleAcquisitionControl.Phase.Walkout,
                WalkoutEntry: 1 } && player.Landed && player.Velocity.X != 0)
                throw new InvalidOperationException("Capsule idle prelude retained walking speed.");
            if (capsule.X1ControlState?.Acquisition is { Phase: X1ArmorCapsuleAcquisitionControl.Phase.Walkout,
                WalkoutEntry: 2, WalkoutRemaining: < 35 } walk)
            {
                trace.Add(new { walk.WalkoutRemaining, state=player.State.ToString(), x=player.Origin.X.ToString(),
                    y=player.Origin.Y.ToString(), vx=player.Velocity.X.ToString(), floor=player.Landed,
                    animation=player.CurrentAnimation?.Name, frame=player.CurrentAnimation?.CurrentFrame,
                    running=player.CurrentAnimation?.Animating });
                if (player.Landed && player.Velocity.X > 0)
                {
                    if (!player.Walking || player.CurrentAnimation?.Animating != true)
                        throw new InvalidOperationException("Penguin boots exit slides: " + JsonSerializer.Serialize(trace));
                    frames.Add(player.CurrentAnimation.CurrentFrame);
                }
            }
            if (capsule.X1ControlState?.Phase == X1ArmorCapsuleWorldControl.Phase.WaitForDespawn)
            { complete = true; break; }
        }
        if (!complete || frames.Count < 2)
            throw new InvalidOperationException("Native Penguin capsule did not animate walking: " + JsonSerializer.Serialize(new { complete, entered, phase=capsule.X1ControlState?.Phase.ToString(), trace }));
        Console.WriteLine(JsonSerializer.Serialize(new { penguinCapsuleWalkout=true, strictX1=true,
            animatedFrames=frames.Count, holdRight, nativeMap=true, complete, trace, muted=true, noRom=engine.ROMPath==null }));
        return 0;
    }
}
