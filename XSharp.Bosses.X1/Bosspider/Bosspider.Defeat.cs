using System;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses.Bosspider;

public partial class Bosspider : ICameraShakeSource, ISceneOverlayEntity
{
    private X1HorizontalShakeControl shake = new();
    private byte[] light = new byte[224];
    private int brightness;

    // The four child slots run before the owner. The first ordinary sweep
    // after the freeze lets them finish one last update and then retire.
    internal bool DestructionStarted { get; private set; }
    protected override bool ControlsDefeatEffects => true;
    public Vector CameraShakeOffset => new(0, shake.Offset);
    public bool CameraShakeActive => shake.Active;

    private void ResetDestruction()
    {
        DestructionStarted = false;
        shake = new();
        brightness = 0;
        Array.Clear(light);
    }

    protected override void OnDying()
    {
        State = BosspiderState.DYING;
        Velocity = Vector.NULL_VECTOR;
        HitResponse = HitResponse.IGNORE;
        // $82:DF90 leaves the last body image and connected maps in place.
        Engine.FreezeSprites(40, ReleaseHold);
    }

    private void ReleaseHold()
    {
        DestructionStarted = true;
        if (LockPlayerOnDefeat && Engine.Player is { } player)
        {
            player.Invincible = true;
            player.InputLocked = true;
            player.Blinking = false;
            player.StopMoving();
        }
        BeginDefeatMusicFade(2);
    }

    private void OnDefeat(EntityState state, long frame)
    {
        // $82:DFA7 initializes the timer on the release visit. Only
        // subsequent visits reach $DFC4 and decrement it.
        if (!DestructionStarted || frame == 0) return;
        int clock = Engine.Player.X1LogicCounter;
        shake.Advance();
        if (frame <= 255)
        {
            if ((clock & 31) == 0) shake.Begin(32, 3, 1);
            if ((clock & 3) != 0) return;
            // $84:A4C6 consumes all three draws before slot allocation.
            PlayNativeSound((byte)(0x93 + (Engine.RNG.NextValue() & 3)), "Bosspider burst");
            var offset = ((Engine.RNG.NextValue() & 127) - 64, (Engine.RNG.NextValue() & 127) - 64);
            Engine.SpawnX1ImpactExplosion(Origin.RoundToFloor() + offset);
            return;
        }

        // $82:DFFC switches from small bursts to per-scanline fixed color.
        long age = frame - 256;
        if (age < 192)
        {
            if (age == 0) brightness = 1;
            else if ((clock & 1) == 0 && brightness < 31) brightness++;
            if (age == 17) PlayNativeSound(0x21, "Bosspider final explosion");
            ExpandLight(age <= 16);
        }
        else if (age == 192)
        {
            Visible = false;
            brightness = 31;
            Array.Fill(light, (byte)brightness);
        }
        else if (brightness == 0)
        {
            StopDefeatMusic();
            NotifyDefeated();
            KillOnNextFrame();
        }
        else if ((clock & 1) == 0)
            Array.Fill(light, (byte)--brightness);
    }

    private void ExpandLight(bool narrow)
    {
        // $82:E212/E239 perform overlapping block moves, in this order.
        // In the wider pass the second move reads the first one's writes.
        if (narrow)
        {
            Array.Copy(light, 112, light, 113, 111);
            Array.Copy(light, 1, light, 0, 112);
            light[112] = (byte)brightness;
        }
        else
        {
            Array.Copy(light, 8, light, 0, 109);
            Array.Copy(light, 105, light, 115, 109);
            Array.Fill(light, (byte)brightness, 108, 8);
        }
    }

    public void RenderSceneOverlay(IRenderTarget target)
    {
        if (brightness == 0) return;
        for (int start = 0, end; start < light.Length; start = end)
        {
            end = start + 1;
            while (end < light.Length && light[end] == light[start]) end++;
            if (light[start] == 0) continue;
            int amount = light[start] * 255 / 31;
            Engine.FillAdditiveWindow(Engine.Camera.LeftTop + new Box(0, start, 256, end - start),
                new Color(amount, amount, amount, 255), FadingControl);
        }
    }
}
