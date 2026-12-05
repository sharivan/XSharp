using System.Linq;
using XSharp.Engine.Entities.HUD;
namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private void SpawnWeaponEnergyHUD()
    {
        if(HP==null)return;
        // A derived entity is saved by the existing entity serializer. Avoid a
        // new mandatory BaseEngine snapshot field, so old states remain readable.
        var meter=Entities.OfType<WeaponEnergyHUD>().FirstOrDefault();
        meter??=Entities.Create<WeaponEnergyHUD>(new{Name="Weapon Energy",Respawnable=true});
        if(!meter.Alive&&!meter.Spawning)meter.Spawn();
    }
}
