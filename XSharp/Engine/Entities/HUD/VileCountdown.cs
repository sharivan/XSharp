using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.HUD;

/// <summary>X3 fortress event $40. The two enemy records write one BG digit each.</summary>
public sealed class VileCountdown : HUD
{
    public const int Duration = 3000;
    private EntityReference<VileCountdown> tens;
    private int alarmIndex;
    public bool IsTens { get; private set; }
    public int Remaining { get; private set; }
    public int PaletteSteps { get; private set; }
    public int Digit { get; private set; }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheVileCountdown();
        Engine.PrecacheEntityAssets<X3SmallExplosionEffect>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = nameof(VileCountdown);
        MirrorAnimationFromDirection = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithSolidSprites = Animating = false;
        Invincible = true;
        // $05:C32D writes BG3 row four. With zero VOFS the first
        // displayed scanline samples row one of the background.
        Offset = (Engine.Camera.Width / 2 - (IsTens ? 8 : 0), 4 * 8 - 1);
        RefreshScreenOrigin();
        Display(IsTens ? 5 : 0);
        if (IsTens) return;

        Remaining = Duration;
        alarmIndex = PaletteSteps = 0;
        tens = null;
        // $05:C21F can fail to allocate the tens record. The deadline still runs.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = Engine.UseOriginalObjectSlots ? CameraEventSpawner.X3EnemySlots : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<VileCountdown>(out var child)) return;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(child.Target, out var slot))
            {
                child.Target.Kill();
                return;
            }
            child.Target.CameraEventSlotAddress = slot.Address;
        }
        tens = child;
        child.Target.IsTens = true;
        child.Target.Spawn();
    }

    private void Display(int digit)
    {
        Digit = digit;
        SetCurrentAnimationByName("Original", digit);
        Animating = false;
    }

    // $00:DCCC visits the slots in ascending order. A free slot before the
    // owner initializes one scan later and sees the deadline before the
    // decrement. Without slot emulation the owner runs first.
    internal static (int Deadline, int? Digit) SampleTens(int before, int after, ushort owner, ushort child)
    {
        int sample = child != 0 && child < owner ? before : after;
        // $05:C208 skips one transfer as the digit reaches zero.
        return (sample, sample == 540 ? null : (sample + 59) / 600);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (IsTens) return;

        var data = Engine.VileTimerData;
        if (data.Alarm(alarmIndex, Remaining))
        {
            alarmIndex++;
            Engine.PlayNativeSound(OriginalGame.X3, 0x55, "Fortress countdown", nameof(VileCountdown));
        }
        int before = Remaining;
        var child = tens?.Target;
        bool second = child is { Alive: true, MarkedToRemove: false };
        if (Remaining > 0)
        {
            Remaining--;
            if (Remaining % 60 == 0)
            {
                int seconds = Remaining / 60;
                Display(seconds % 10);
            }
            // $05:C1DD checks $1F5D bit 1 after the last decrement.
            if (Remaining == 0 && !Engine.Entities.OfType<VileTransporter>().Any(pad => pad.Alive && pad.Escaping))
                Engine.Player?.ApplyFortressTimeout();
        }

        if (second)
        {
            var sample = SampleTens(before, Remaining, CameraEventSlotAddress, child.CameraEventSlotAddress);
            if (sample.Digit is int digit && digit != child.Digit) child.Display(digit);
            if (data.ChangeColor(PaletteSteps, sample.Deadline)) PaletteSteps++;
        }
        if (Engine.Player is { } player && (player.X3LogicCounter & 15) == 0)
        {
            Burst();
            if (second) Burst();
        }
    }

    private void Burst()
    {
        var effect = Engine.CreateX3SmallEffect<X3SmallExplosionEffect>(Vector.NULL_VECTOR);
        if (effect == null) return;
        effect.Origin += (Engine.Camera.Left.Floor() + (Engine.RNG.NextValue() >> 8),
            Engine.Camera.Top.Floor() + (Engine.RNG.NextValue() >> 8));
        effect.Spawn();
    }
}
