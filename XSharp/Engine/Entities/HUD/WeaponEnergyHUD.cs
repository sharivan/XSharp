using XSharp.Engine.Players;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;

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
    protected override void RenderAnimation(IRenderTarget target,Animation animation)
    {
        if(animation==ImageAnimation && Engine.WeaponHudIcon(Engine.SelectedSpecialWeapon) is {} icon)
            animation.Render(target,icon);
        else base.RenderAnimation(target,animation);
    }
    protected override void OnPostThink()
    {
        var weapon=Engine.SelectedSpecialWeapon;
        Visible=weapon!=null&&Engine.HP?.Visible==true;
        Value=FilledSegments(weapon,weapon==null?0:Engine.GetWeaponEnergy(weapon.Id));
        base.OnPostThink();
    }
}
