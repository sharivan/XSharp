using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;

internal static class NativeExplosionAudioSmoke
{
    internal static void Check(BaseEngine engine)
    {
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        foreach (var type in new[] { typeof(XSharp.Enemies.X1.SlideCannon), typeof(CannonDriver), typeof(XSharp.Enemies.X3.EarthCommander) })
        {
            var actor = (Enemy) engine.Entities.Create(type, new
            {
                Origin = engine.Player.Origin + (64, -40)
            }).Target;
            actor.Spawn();
            BaseEngine.RunSingleFrame();
            actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
            actor.NothingDropOdd = 1;
            int before = requests.Count(r => r.Command == 0x23);
            actor.Break();
            if (requests.Count(r => r.Command == 0x23) != before + 1 || requests.Last(r => r.Command == 0x23).Game != actor.SoundGame)
                throw new InvalidOperationException("The shared explosion cue was deferred or lost its source game.");
            var effect = engine.Entities.OfType<Sprite>().Single(e => e.GetType().FullName == "XSharp.Engine.Entities.Effects.ExplosionEffect" && e.Spawning && e.Origin == actor.Origin);
            if ((ExplosionEffectSound) effect.GetType().GetProperty("EffectSound")!.GetValue(effect)! != ExplosionEffectSound.NONE ||
                effect.GetType().GetProperty("NativeSoundGame")!.GetValue(effect) != null)
                throw new InvalidOperationException("The visual explosion retained a duplicate native/legacy cue.");
            BaseEngine.RunSingleFrame();
            if (requests.Count(r => r.Command == 0x23) != before + 1)
                throw new InvalidOperationException("Spawning the visual repeated the already queued explosion cue.");
        }

        int count = requests.Count(r => r.Command == 0x23);
        var soldier = new XSharp.Enemies.X1.ArmorSoldier { Origin = engine.Player.Origin + (-48, -32) };
        typeof(XSharp.Enemies.X1.ArmorSoldier).GetMethod("OnExplode", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(soldier, null);
        if (requests.Count(r => r.Command == 0x23) != count + 1)
            throw new InvalidOperationException("The Armor Soldier final explosion did not queue before its visual.");
        var dispatcher = engine.Entities.OfType<X2ActorDispatcher>().Single();
        typeof(X2ActorDispatcher).GetMethod("SpawnExplosion", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(dispatcher, new object[] { engine.Player.Origin + (48, -32) });
        if (requests.Count(r => r.Command == 0x23) != count + 2)
            throw new InvalidOperationException("The original-slot X2 explosion did not queue immediately.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        BaseEngine.RunSingleFrame();
        if (requests.Count(r => r.Command == 0x23) != count + 2)
            throw new InvalidOperationException("Initializing the original-slot explosion duplicated its cue.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        BaseEngine.RunSingleFrame();
        if (requests.Count(r => r.Command == 0x23) != count + 2)
            throw new InvalidOperationException("Restoring a pending original-slot explosion repeated its cue.");

        int beforeBomb = requests.Count(r => r.Command == 0x23);
        var bomb = new XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoiseBomb { Origin = engine.Player.Origin + (16, -32) };
        typeof(XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoiseBomb)
            .GetMethod("OnStartExploding", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(bomb, [null, null]);
        if (requests.Count(r => r.Command == 0x23) != beforeBomb)
            throw new InvalidOperationException("The Mega Tortoise visual requested its sound before native initialization.");
        using var bombState = new MemoryStream();
        using (var writer = new BinaryWriter(bombState, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        BaseEngine.RunSingleFrame();
        var bombCue = requests.Where(r => r.Command == 0x23).Skip(beforeBomb).ToArray();
        if (bombCue.Length != 1 || bombCue[0].Game != XSharp.Engine.Content.OriginalGame.X1 ||
            !new[] { 4, 6, 7 }.Any(i => engine.GetSoundChannelByIndex(i).Stream.Source?.Names.Contains("Native/X1/Common/23") == true))
            throw new InvalidOperationException("An X1 Mega Tortoise bomb used the host stage's explosion bank.");
        bombState.Position = 0;
        using (var reader = new BinaryReader(bombState, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        BaseEngine.RunSingleFrame();
        if (requests.Count(r => r.Command == 0x23) != beforeBomb + 2 || requests.Last(r => r.Command == 0x23).Game != XSharp.Engine.Content.OriginalGame.X1)
            throw new InvalidOperationException("Restoring the pending Mega Tortoise visual lost its next native initialization cue.");
        int beforeOffscreen = requests.Count(r => r.Command == 0x23);
        bomb = new XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoiseBomb { Origin = engine.Camera.LeftTop + (4096, 0) };
        typeof(XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoiseBomb)
            .GetMethod("OnStartExploding", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(bomb, [null, null]);
        BaseEngine.RunSingleFrame();
        if (requests.Count(r => r.Command == 0x23) != beforeOffscreen)
            throw new InvalidOperationException("An offscreen X1 actor-4A explosion bypassed its native audibility bounds.");
        engine.NativeSoundRequested -= requests.Add;
    }
}
