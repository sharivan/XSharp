using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;

internal static class UnreviewedIdleSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.Camera.FocusOn=null!;engine.Camera.NoConstraints=true;engine.Camera.StopMoving();engine.Camera.LeftTop=(560,704);
        engine.Player.NoClip=true;engine.Player.Origin=(646,860);
        for(int i=0;i<12;i++)BaseEngine.RunSingleFrame();
        var disk=engine.Entities.OfType<DiskBoy08>().First(a=>a.Alive);
        var hanged=engine.Entities.OfType<HangedReploid>().First(a=>a.Alive);
        disk.KillOnOffscreen=false;hanged.KillOnOffscreen=false;
        var origin=disk.Origin;int nativeAge=hanged.ControllerAge;
        var sounds=new List<NativeSoundRequest>();engine.NativeSoundRequested+=r=>{if(r.Source==typeof(DiskBoy08).FullName)sounds.Add(r);};
        for(int i=0;i<240;i++)
        {
            BaseEngine.RunSingleFrame();
            Require(disk.Alive && disk.UsesGenericController && disk.Origin==origin && disk.Velocity==XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR && disk.CurrentAnimationName=="Idle",
                "An unreviewed imported actor left its idle state.");
            Require(!engine.Entities.OfType<EnemyShot>().Any(s=>s.Alive&&s.Source?.Target==disk),"Disk Boy fired its generic disc.");
        }
        Require(sounds.Count==0,"An unreviewed idle actor requested an action sound.");
        Require(!hanged.UsesGenericController && hanged.ControllerAge>nativeAge,"The idle policy disabled the reviewed Hanged Reploid controller.");
        Console.WriteLine("Imported Disk Boy remained idle for 240 updates with no generic shots or action cues; reviewed Hanged Reploid remained active.");
        return 0;
    }
    private static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
}
