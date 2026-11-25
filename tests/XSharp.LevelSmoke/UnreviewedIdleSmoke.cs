using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;

internal static class UnreviewedIdleSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var placed=engine.Entities.OfType<CannonDriver>().First();
        engine.Camera.FocusOn=null!;engine.Camera.NoConstraints=true;engine.Camera.StopMoving();engine.Camera.LeftTop=placed.Origin-(128,100);
        engine.Player.NoClip=true;engine.Player.Origin=placed.Origin+(64,0);
        for(int i=0;i<12;i++)BaseEngine.RunSingleFrame();
        var disk=engine.Entities.OfType<CannonDriver>().First(a=>a.Alive);
        disk.KillOnOffscreen=false;
        var origin=disk.Origin;
        var sounds=new List<NativeSoundRequest>();engine.NativeSoundRequested+=r=>{if(r.Source==typeof(CannonDriver).FullName)sounds.Add(r);};
        for(int i=0;i<240;i++)
        {
            BaseEngine.RunSingleFrame();
            Require(disk.Alive && disk.UsesGenericController && disk.Origin==origin && disk.Velocity==XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR && disk.CurrentAnimationName=="Idle",
                "An unreviewed imported actor left its idle state.");
            Require(!engine.Entities.OfType<EnemyShot>().Any(s=>s.Alive&&s.Source?.Target==disk),"Cannon Driver fired a generic projectile.");
        }
        Require(sounds.Count==0,"An unreviewed idle actor requested an action sound.");
        Console.WriteLine("Imported Cannon Driver remained idle for 240 updates with no generic shots or action cues.");
        return 0;
    }
    private static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
}
