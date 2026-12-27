using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal sealed partial class MagnaQuartz
{
    private Box previous, room;

    private static NativeCameraBoundsController? Controller =>
        Engine.Entities.OfType<NativeCameraBoundsController>().FirstOrDefault(c =>
            c is not X3CameraBoundsController && c.Alive && !c.MarkedToRemove);

    private static void Request(Box limits)
    {
        if (Controller?.TrySetSceneBounds(limits, out _) == true) return;
        Engine.SetCameraConstraints(limits.Center, Array.Empty<Vector>(),
            new CameraConstraintRequest(limits.Left, limits.Right, limits.Top, limits.Bottom, CameraConstraintEdges.All));
    }

    private void LockRoom()
    {
        previous = Controller?.RequestedSceneBounds ?? Engine.CameraConstraintsBox;
        if (previous.Width < Engine.Camera.Width || previous.Height < Engine.Camera.Height) return;
        room = new(0xB00, previous.Top, Engine.Camera.Width, previous.Height);
        Request(room);
    }

    private void ReleaseRoom()
    {
        if (room == Box.EMPTY_BOX) return;
        var pending = Controller?.RequestedSceneBounds ?? Engine.CameraConstraintsBox;
        // $2A:CFAF restores only the upper limit on victory. Leave
        // newer horizontal requests and independently changed Y limits alone.
        if (pending.Left == room.Left && pending.Right == room.Right)
        {
            var left = finished ? room.Left : previous.Left;
            Request(new(left, pending.Top, previous.Right - left, pending.Height));
        }
        room = Box.EMPTY_BOX;
    }

    private void Fragments(params byte[] types)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        foreach (byte type in types)
        {
            if (!pool.HasFree || !Engine.Entities.TryCreate<X2EnemyDebris>(out var result)) continue;
            var debris = result.Target;
            if (!pool.TryAllocate(debris.Index, out var slot))
                throw new InvalidOperationException("The checked Quartz fragment slot became unavailable.");
            if (slot.Address != 0) pool.WriteRetainedWord(debris.Index, 0x0C, 0);
            debris.AssignNativeSlot(slot);
            debris.ConfigureQuartz(type);
            debris.Origin = PixelOrigin;
            debris.Spawn();
        }
    }

    protected override bool OnBreak()
    {
        if (Phase is QuartzPhase.Defeat or QuartzPhase.Clear) return finished;
        if (Phase is not (QuartzPhase.Active or QuartzPhase.Reaction)) return false;
        if (Health > 0) InitializeHealth(0);
        CheckCrystal();
        Phase = QuartzPhase.Defeat;
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        ContactDamage = 0;
        CheckTouchingEntities = false;
        timer = 0;
        return false;
    }

    private void Defeat()
    {
        if (Phase == QuartzPhase.Clear)
        {
            Fragments(0x89, 0x8A, 0x8B, 0x8B, 0x8B);
            finished = true;
            ReleaseRoom();
            CrystalTerrain.Quartz(Engine, PixelOrigin, true);
            Signal(2);
            PararoidS38Arena.DropDefeatItem(Engine, PixelOrigin);
            Break();
            return;
        }

        if (timer == 0)
        {
            Signal(1);
            timer = 120;
            pose.Set(0);
            if (Engine.GetPaletteByName(SheetName) != null) PaletteName = SheetName;
        }
        if (--timer == 0) Phase = QuartzPhase.Clear;
        if ((timer & 3) == 0) Fragments(0x8C, 0x8D);
        byte clock = Dispatcher.CurrentLogicCounter;
        if ((clock & 15) == 0)
            PlayNativeSound((Engine.RNG.NextValue() & 1) == 0 ? (byte)0x23 : (byte)0x26, "Magna Quartz destruction");
        if ((clock & 7) == 0)
            Dispatcher.SpawnSilentExplosion(PixelOrigin + (Engine.RNG.NextValue() & 18, Engine.RNG.NextValue() & 32));
        ShowPose(0);
        Visible &= (clock & 1) != 0;
    }

    private void Signal(byte value)
    {
        foreach (var reference in children)
            if (reference.Target is { MarkedToRemove: false } satellite) satellite.Signal = value;
    }

    protected override void OnExplode() { }

    protected override void OnDeath()
    {
        ReleaseRoom();
        if (!finished)
            foreach (var reference in children)
                if (reference.Target is { MarkedToRemove: false } satellite) satellite.Kill();
        children.Clear();
        base.OnDeath();
    }
}
