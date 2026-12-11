using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Sound;

internal static class AxeMaxAudioSmoke
{
    internal static void Check(BaseEngine engine)
    {
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        int cached = sounds.Count;
        AxeMax actor = engine.Entities.Create<AxeMax>(new
        {
            Origin = engine.Player.Origin + (-64, -32)
        });
        actor.Spawn();
        for (int tick = 0; tick < 4; tick++)
            BaseEngine.RunSingleFrame();
        var cues = requests.Where(r => r.Action == "Axe Max log formation").ToArray();
        if (cues.Length != 3 || cues.Any(r => r.Game != OriginalGame.X1 || r.Command != 0x7D) ||
            !new[] { 4, 6, 7 }.Any(i => engine.GetSoundChannelByIndex(i).Stream.Source?.Names.Contains("Native/X1/Common/7D") == true))
            throw new InvalidOperationException("Axe Max did not initialize its base and two logs with prepared native X1 formation cues.");
        for(int tick=0;tick<70;tick++)BaseEngine.RunSingleFrame();
        if(!actor.Lumberjack.OriginalControl.Throwing || actor.TrunkBase.ThrownTrunkCount!=1)
            throw new InvalidOperationException("Axe Max did not reach its first released-log state before the save.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        var first=Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        var second=Observe();
        if(!first.SequenceEqual(second))throw new InvalidOperationException("Axe Max body/log/regeneration clocks diverged after resume.");
        if (requests.Count(r => r.Action == "Axe Max log formation") != 3 || sounds.Count != cached)
            throw new InvalidOperationException("Restoring initialized Axe Max logs replayed formation cues or loaded gameplay assets.");
        actor = engine.Entities.OfType<AxeMax>().Single(a => a.Alive);
        actor.Kill();
        BaseEngine.RunSingleFrame();
        engine.NativeSoundRequested -= requests.Add;

        string[] Observe()
        {
            var rows=new List<string>();
            for(int i=0;i<120;i++)
            {
                BaseEngine.RunSingleFrame();
                for(int channel=0;channel<8;channel++)
                    if(engine.GetSoundChannelByIndex(channel) is not NAudioSoundChannel { Muted:true,OutputVolume:0 })
                        throw new InvalidOperationException("Axe Max test became audible.");
                foreach(var body in engine.Entities.OfType<AxeMaxLumberjack>().Where(e=>e.Alive&&!e.MarkedToRemove))
                    if(body.CurrentAnimation.CurrentFrame!=body.OriginalControl.Animation.Frame)
                        throw new InvalidOperationException("Axe Max displayed an image outside its native animation clock.");
                rows.Add(engine.RNG.Value+":"+string.Join(';',engine.Entities.OfType<XSharp.Engine.Entities.Sprite>()
                    .Where(e=>e.Alive&&!e.MarkedToRemove&&e.GetType().Name.StartsWith("AxeMax",StringComparison.Ordinal)).OrderBy(e=>e.Index)
                    .Select(e=>JsonSerializer.Serialize(new {type=e.GetType().Name,e.Index,x=e.Origin.X.RawValue,y=e.Origin.Y.RawValue,
                        vx=e.Velocity.X.RawValue,vy=e.Velocity.Y.RawValue,health=e.Health.RawValue,e.CurrentStateID,
                        image=e.CurrentAnimation?.CurrentFrame,body=e is AxeMaxLumberjack b?b.OriginalControl:null,
                        regeneration=e is AxeMaxTrunkBase pile?(byte?)pile.NativeRegeneration.Timer:null}))));
            }
            return rows.ToArray();
        }
    }
}
