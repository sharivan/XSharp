using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;

internal static class CrusherMovieSmoke
{
    internal static int Run(BaseEngine engine, string path, bool allowCrossBuild)
    {
        var movie = Bk2MovieFile.Read(path);
        var host = (IDemoStateHost)engine;
        if (!movie.HasInitialState || movie.EngineBuild != host.BuildId && !allowCrossBuild)
            throw new InvalidDataException("Expected an XSharp snapshot from this build or --diagnostic-cross-build.");
        host.RestoreDemoState(movie.InitialState);
        engine.Demo.StartInputPlayback(movie);
        var previous = new Dictionary<int, string>();
        bool observed = false;
        for (int i = 0; i < movie.FrameCount; i++)
        {
            BaseEngine.RunSingleFrame();
            var actors = engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name is "Crusher" or "CrusherHead").ToArray();
            foreach (int index in previous.Keys.Except(actors.Select(a => a.Index)).ToArray())
            {
                Console.WriteLine($"{i} #{index} retired ({previous[index]})");
                previous.Remove(index);
            }
            foreach (var actor in actors)
            {
                observed = true;
                string status = $"{actor.GetType().Name} hp={actor.Health} removed={actor.MarkedToRemove}";
                if (previous.GetValueOrDefault(actor.Index) != status || i % 30 == 0 || actor.Health > 4)
                    Console.WriteLine($"{i} #{actor.Index} {status} at {actor.Origin} player={engine.Player.Origin}");
                previous[actor.Index] = status;
            }
        }
        Console.WriteLine($"Consumed {engine.Demo.Position}/{movie.FrameCount} inputs");
        return observed && engine.Demo.Position == movie.FrameCount ? 0 : 1;
    }
}
