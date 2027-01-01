using XSharp.Engine.Players;
using XSharp.Engine.Graphics;
using MeterPiece = XSharp.Engine.BaseEngine.X2MeterPiece;

namespace XSharp.Engine.Entities.HUD;

/// <summary>Gameplay weapon meter. Inventory/energy remain owned by GameManager;
/// this entity only projects the currently selected usable weapon.</summary>
public sealed class WeaponEnergyHUD : HealthHUD
{
    protected override void OnCreate()
    {
        base.OnCreate();
        Left=Consts.HP_LEFT+16;
        Image=HUDImage.W;
        Capacity=28;
    }
    internal static int FilledSegments(SpecialWeaponDefinition weapon,int energy)
        =>weapon==null?0:(int)(28L*System.Math.Clamp(energy,0,weapon.EnergyCapacity)/weapon.EnergyCapacity);
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        var weapon = Engine.SelectedSpecialWeapon;
        if (animation == ImageAnimation && Engine.WeaponHudIcon(weapon) is { } icon)
        {
            animation.Render(target, icon);
            return;
        }
        MeterPiece? part = animation == TopAnimation ? MeterPiece.Top :
            animation == MiddleAnimation ? MeterPiece.Filled :
            animation == MiddleEmptyAnimation ? MeterPiece.Empty :
            animation == BottomAnimation ? MeterPiece.Bottom : null;
        if (part is { } piece && Engine.RenderX2WeaponMeter(animation, target, weapon, piece))
            return;
        base.RenderAnimation(target, animation);
    }

    private void ReadWeaponEnergy()
    {
        var weapon = Engine.SelectedSpecialWeapon;
        Visible = weapon != null && Engine.HP?.Visible == true;
        Value = FilledSegments(weapon, weapon == null ? 0 : Engine.GetWeaponEnergy(weapon.Id));
    }

    internal void RefreshWeaponEnergy()
    {
        ReadWeaponEnergy();
        RefreshMeterWithoutTick();
    }

    protected override void OnPostThink()
    {
        ReadWeaponEnergy();
        base.OnPostThink();
    }
}
