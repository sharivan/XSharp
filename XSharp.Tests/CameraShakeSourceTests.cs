using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class CameraShakeProbe : Entity, ICameraShakeSource
    {
        public Vector Offset { get; set; }
        public int Reads { get; private set; }
        public Vector CameraShakeOffset { get { Reads++; return Offset; } }
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Fact]
    public void EntityShakeIsSampledOnceForWorldTransformsWithoutMovingCameraOrHud()
    {
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        actions[typeof(CameraShakeProbe).AssemblyQualifiedName!]=new(typeof(CameraShakeProbe)){Called=true};
        var source=engine.Entities.Create<CameraShakeProbe>(new{Offset=new Vector(5,2)}).Target;
        source.Spawn();source.NotifySpawn();source.PostSpawn();
        Set("aliveEntities",new EntitySet<Entity>{source});engine.DrawScale=1;
        var camera=engine.Camera.Origin;
        var baseline=engine.WorldVectorToScreen(camera,false);
        typeof(BaseEngine).GetMethod("RefreshEntityCameraShake",flags)!.Invoke(engine,null);
        Set("renderingShakenWorld",true);
        for(int i=0;i<100;i++)
        {
            var shaken=engine.WorldVectorToScreen(camera,false);
            Assert.Equal(baseline.X-5,shaken.X);Assert.Equal(baseline.Y-2,shaken.Y);
        }
        Assert.Equal(1,source.Reads);Assert.Equal(camera,engine.Camera.Origin);
        Set("renderingShakenWorld",false);
        Assert.Equal(baseline,engine.WorldVectorToScreen(camera,false));
        source.Kill();typeof(BaseEngine).GetMethod("RefreshEntityCameraShake",flags)!.Invoke(engine,null);
        Assert.Equal(Vector.NULL_VECTOR,engine.WorldShakeOffset);
    }
}
