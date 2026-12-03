using System;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Zero restores the session's normal heart-tank capacity. Increasing
    /// capacity fills an already-full live player; injured players retain HP.</summary>
    public int PlayerMaxHealthOverride
    {
        get => GameManager?.Context.PlayerMaxHealthOverride ?? 0;
        set
        {
            if (value is < 0 or > 255) throw new ArgumentOutOfRangeException(nameof(value));
            var context = GameManager?.Context ?? throw new InvalidOperationException("No game session is loaded.");
            bool full = Player?.Alive == true && Player.Health >= HealthCapacity;
            context.PlayerMaxHealthOverride = value;
            HealthCapacity = value > 0 ? value : Consts.X_INITIAL_HEALT_CAPACITY + context.HeartTanks.Count * 2;
            if (Player?.Alive == true)
                Player.Health = full ? HealthCapacity : XSharp.Math.Fixed.FixedSingle.Min(Player.Health, HealthCapacity);
        }
    }
}
