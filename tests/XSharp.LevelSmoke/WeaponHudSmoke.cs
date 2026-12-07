using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using Keys=XSharp.Engine.Keys;

internal static class WeaponHudSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input,string? capturePath,Action<Action?> beforePresent)
    {
        void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        void Tick(){input(Keys.NONE);BaseEngine.RunSingleFrame();beforePresent(null);}
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var resolve=typeof(BaseEngine).GetMethod("WeaponHudIcon",flags)!;
        object? Icon(SpecialWeaponDefinition? weapon)=>resolve.Invoke(engine,[weapon]);
        int Cached(string name)=>((System.Collections.ICollection)typeof(BaseEngine).GetField(name,flags)!.GetValue(engine)!).Count;
        int sheets=Cached("spriteSheets"),sounds=Cached("precachedSounds");
        string[] ids=["shotgun_ice","spin_wheel","strike_chain","speed_burner","crystal_hunter","tornado_fang"];
        var frames=new HashSet<object>();
        foreach(string id in ids)
        {
            Require(engine.TryUnlockWeapon(id)&&engine.TrySelectWeapon(id),"Missing weapon HUD fixture: "+id);
            engine.TrySetWeaponEnergy(id,engine.SelectedSpecialWeapon.EnergyCapacity/2);
            Tick();
            var icon=Icon(engine.SelectedSpecialWeapon);
            Require(icon!=null&&frames.Add(icon),"Native weapon did not resolve to its own prepared icon: "+id);
            var frame=(XSharp.Engine.Graphics.SpriteSheet.Frame)icon!;
            Require(frame.BoundingBox.Width==12&&frame.BoundingBox.Height==11&&frame.BoundingBox.Left==0&&frame.BoundingBox.Top==0,
                "Gameplay symbol must fit the unshifted12x11 lower cap: "+id);
            Require(engine.Entities.OfType<WeaponEnergyHUD>().Any(h=>h.Alive&&h.Visible),"Weapon meter was not visible: "+id);
            if(capturePath!=null)
            {
                string path=Path.Combine(Path.GetDirectoryName(capturePath)!,Path.GetFileNameWithoutExtension(capturePath)+"-"+id+".png");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                beforePresent(()=>{using var surface=((DX9Engine)engine).Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface,path,SharpDX.Direct3D9.ImageFileFormat.Png);});Tick();
            }
        }
        var selected=engine.SelectedSpecialWeapon;var expected=Icon(selected);
        using var state=new MemoryStream();
        using(var writer=new BinaryWriter(state,Encoding.UTF8,true))engine.Serialize(writer);
        engine.TrySelectWeapon("spin_wheel");state.Position=0;
        using(var reader=new BinaryReader(state,Encoding.UTF8,true))engine.Deserialize(reader);
        Tick();Require(engine.SelectedSpecialWeapon.Id==selected.Id&&ReferenceEquals(expected,Icon(engine.SelectedSpecialWeapon)),"State restore lost the prepared HUD symbol.");
        Require(Cached("spriteSheets")==sheets&&Cached("precachedSounds")==sounds,"Changing weapons loaded assets during gameplay.");
        Console.WriteLine(JsonSerializer.Serialize(new{weaponHudIcons=true,games=new[]{"X1","X2","X3"},weapons=ids,
            nativeFrames=frames.Count,stateRestore=true,noLateAssets=true,muted=true}));
        return 0;
    }
}
