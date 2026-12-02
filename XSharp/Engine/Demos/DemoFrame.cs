using System;
using System.IO;

namespace XSharp.Engine.Demos;

/// <summary>End-of-tick observables. Positions and velocities use signed 16.16 fixed point with Y positive down.</summary>
public readonly record struct DemoFrame(long EngineFrame, int MovieFrame, Keys Input,
    int? XRaw, int? YRaw, int? VXRaw, int? VYRaw, int? PlayerState, ushort Rng)
{
    public const string CsvHeader = "engine_frame,movie_frame,input,x_raw,y_raw,vx_raw,vy_raw,player_state,rng";

    /// <summary>Write CsvHeader once before subscribing this method through a frame callback.</summary>
    public void WriteCsv(TextWriter writer)
    {
        writer.WriteLine(FormattableString.Invariant(
        $"{EngineFrame},{MovieFrame},{(int) Input},{XRaw},{YRaw},{VXRaw},{VYRaw},{PlayerState},{Rng}"));
    }
}
