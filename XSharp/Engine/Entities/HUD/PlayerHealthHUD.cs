using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.HUD;

public class PlayerHealthHUD : HealthHUD
{
    public PlayerHealthHUD()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        Left = HP_LEFT;
        Image = HUDImage.X;
    }

    private void ReadPlayerHealth()
    {
        Capacity = Engine.HealthCapacity;
        Value = Engine.Player != null ? Engine.Player.Health : 0;
    }

    internal void RefreshPlayerHealth()
    {
        ReadPlayerHealth();
        RefreshMeterWithoutTick();
    }

    protected override void OnPostThink()
    {
        ReadPlayerHealth();
        base.OnPostThink();
    }
}