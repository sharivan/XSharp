using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class WeaponSwitchSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input)
    {
        void Need(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        void Tick(Keys keys=Keys.NONE){input(keys);BaseEngine.RunSingleFrame();}
        for(int i=0;i<160;i++)Tick();
        var player=engine.Player??throw new InvalidOperationException("Missing player.");engine.PlayerGodMode=true;
        Need(player.Alive,"Player did not finish loading.");
        foreach(string id in new[]{"spin_wheel","crystal_hunter","strike_chain","tornado_fang","speed_burner"})
            Need(engine.TryUnlockWeapon(id)||engine.UnlockedSpecialWeapons.Any(w=>w.Id==id),"Missing weapon: "+id);
        IEnumerable<Weapon> Active()=>engine.Entities.OfType<Weapon>().Where(w=>w.Shooter==engine.Player&&!w.MarkedToRemove&&(w.Alive||w.Spawning));
        bool Fire()=>(bool)typeof(BaseEngine).GetMethod("TryFireSelectedWeapon",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic,null,[typeof(XSharp.Engine.Entities.Player)],null)!.Invoke(engine,[engine.Player])!;
        int sheets=Count("spriteSheets"),sounds=Count("precachedSounds");
        int Count(string field)=>((System.Collections.ICollection)typeof(BaseEngine).GetField(field,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(engine)!).Count;
        WeaponChargeSwitchSmoke.Run(engine,input);
        // Movie restoration reconstructs entities; do not emit through the old
        // player instance when continuing the surrounding weapon-policy checks.
        player=engine.Player;
        engine.AllowSimultaneousWeaponFamilies=false;engine.TrySelectWeapon(null!);
        player.ShootLemon();Need(Active().Any(w=>w.BlocksWeaponSwitch),"Buster did not enter the shoulder gate.");
        Tick(Keys.RWS);Need(engine.SelectedSpecialWeapon==null,"Shoulder switched past a live buster shot.");
        Need(engine.TrySelectWeapon("spin_wheel")&&!Active().Any(w=>w.BlocksWeaponSwitch),"Menu selection did not remove the buster shot.");Tick();
        Need(Fire(),"Spin Wheel rejected its first request.");
        engine.AllowSimultaneousWeaponFamilies=true;engine.MaximumActiveWeaponFamilies=2;
        engine.TrySelectWeapon("crystal_hunter");Need(Fire(),"Second family was not admitted.");
        Need(Active().Select(w=>w.InventoryFamily??w.AttackIdentity.Weapon).Distinct().Count()==2,"Old shot was removed by the multi-family selection.");
        engine.TrySelectWeapon("tornado_fang");int energy=engine.GetWeaponEnergy("tornado_fang");
        Need(!Fire()&&engine.GetWeaponEnergy("tornado_fang")==energy,"A rejected third family consumed energy or spawned.");
        int previousShots=Active().Count();player.ShootLemon();Need(Active().Count()==previousShots,"Buster was not counted as a new family.");
        foreach(var shot in Active().OfType<X2CrystalHunterWeapon>().ToArray())shot.Kill();
        Need(Fire(),"Retiring one family did not free its admission slot.");Tick();
        using var state=new MemoryStream();using(var writer=new BinaryWriter(state,Encoding.UTF8,true))engine.Serialize(writer);
        engine.AllowSimultaneousWeaponFamilies=false;engine.MaximumActiveWeaponFamilies=1;state.Position=0;
        using(var reader=new BinaryReader(state,Encoding.UTF8,true))engine.Deserialize(reader);
        Need(engine.AllowSimultaneousWeaponFamilies&&engine.MaximumActiveWeaponFamilies==2,"State restore lost the live weapon policy convars.");
        Need(Active().Count()==2&&Active().All(w=>w.InventoryFamily is "spin_wheel" or "tornado_fang"),"State restore lost shot inventory ownership.");
        engine.AllowSimultaneousWeaponFamilies=false;engine.TrySelectWeapon("strike_chain");Tick();
        Need(Fire(),"Strike Chain did not start.");
        engine.AllowSimultaneousWeaponFamilies=true;engine.TrySelectWeapon("crystal_hunter");Tick();
        Need(Active().OfType<X2StrikeChainWeapon>().Any(),"Strike Chain cancelled solely because multi-family selection changed.");
        engine.AllowSimultaneousWeaponFamilies=false;engine.TrySelectWeapon("speed_burner");Tick();
        bool dash=(bool)typeof(BaseEngine).GetMethod("TryFireSelectedWeapon",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic,null,[typeof(XSharp.Engine.Entities.Player),typeof(bool)],null)!.Invoke(engine,[engine.Player,true])!;
        Need(dash,"Charged Speed Burner did not start.");engine.AllowSimultaneousWeaponFamilies=true;engine.TrySelectWeapon("crystal_hunter");Tick();
        Need(Active().OfType<X2SpeedBurnerWeapon>().Any(w=>w.Charged),"Charged Speed Burner cancelled solely because multi-family selection changed.");
        Need(Count("spriteSheets")==sheets&&Count("precachedSounds")==sounds,"Switching loaded new gameplay assets.");
        Console.WriteLine(JsonSerializer.Serialize(new{weaponSwitch=true,shoulderGate=true,menuCleanup=true,multipleFamilies=true,maximumFamilies=2,busterCounted=true,saveState=true,noLateAssets=true,muted=true}));return 0;
    }
}
