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

    public override void Render(Graphics.IRenderTarget target)
    {
        if (Engine.Player?.HidesArrivalHealth != true)
            base.Render(target);
    }

    private void ReadPlayerHealth()
    {
        Image = Engine.Player?.PlayingX3Zero == true ? HUDImage.ZERO : HUDImage.X;
        Capacity = Engine.HealthCapacity;
        // X2 restores life before the player is admitted to the stage.
        Value = Engine.ReadyHUD is { Alive: true, ShowsX2StartingLife: true }
            ? Capacity : Engine.Player?.Health ?? 0;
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