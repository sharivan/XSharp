using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void PlayerHadoukenConsumesNativeCommandEmitsOnceAndContinuesAcrossRuntimeSnapshots()
    {
        var manager=new DemoGameManager("technique",new LevelDefinition("test",()=>new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,manager);
        var player=PrepareNativeChargeHost();
        engine.PlayerBuster=BusterProfile.X1;
        engine.PlayerHasHadouken=true;player.Health=32;
        const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
        var sheets=(List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",flags)!.GetValue(engine)!;
        var names=(Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",flags)!.GetValue(engine)!;
        names[BaseEngine.HadoukenPlayerSheet]=sheets.Count;sheets.Add(new Sheet());
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        actions[typeof(X1HadoukenWeapon).AssemblyQualifiedName!]=new(typeof(X1HadoukenWeapon)){Called=true};
        var update=typeof(Player).GetMethod("UpdateFightingTechnique",flags)!;
        var capture=typeof(BaseEngine).GetMethod("CapturePlayerTechniqueRuntime",flags)!;
        var restore=typeof(BaseEngine).GetMethod("RestorePlayerTechniqueRuntime",flags)!;
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        Assert.False(Tick(Keys.DOWN));Assert.False(Tick(Keys.DOWN|Keys.RIGHT));Assert.False(Tick(Keys.RIGHT));
        Assert.True(Tick(Keys.SHOT));
        for(int tick=2;tick<=43;tick++)
        {
            string json=(string)capture.Invoke(engine,null)!;
            var before=player.TechniqueSnapshot;
            restore.Invoke(engine,[null]);restore.Invoke(engine,[json]);
            Assert.Equal(before,player.TechniqueSnapshot);
            Assert.True(Tick(Keys.NONE));
            if(tick<18) Assert.Empty(engine.Entities.OfType<X1HadoukenWeapon>());
        }
        Assert.Null(player.TechniqueSnapshot.Action);
        var weapon=Assert.Single(engine.Entities.OfType<X1HadoukenWeapon>());
        Assert.Same(player,weapon.PlayerOwner);Assert.Equal(1,player.shots);
        Assert.Equal(32,weapon.BaseDamage);Assert.Equal(4,weapon.NativeWeaponIndex);
        var cue=Assert.Single(cues);Assert.Equal(0xAF,cue.Command);Assert.Equal(OriginalGame.X1,cue.Game);
        var session=JsonSerializer.Deserialize<SessionContext>(JsonSerializer.Serialize(manager.Context))!;
        session.Validate();Assert.True(session.Hadouken);
        bool Tick(Keys keys) {player.PushKeys(keys);return (bool)update.Invoke(player,null)!;}
    }
}
