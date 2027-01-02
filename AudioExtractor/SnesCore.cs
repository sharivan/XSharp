using System.Runtime.InteropServices;
namespace XSharp.Tools.Audio;

/// <summary>Small headless libretro frontend. Native library ownership and callbacks stay in one thread.</summary>
public sealed class SnesCore : IDisposable
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void VoidCall();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void CallbackSetter(IntPtr callback);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)][return: MarshalAs(UnmanagedType.I1)] delegate bool EnvironmentCall(uint command, IntPtr data);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void VideoCall(IntPtr data, uint width, uint height, nuint pitch);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void SampleCall(short left, short right);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate nuint BatchCall(IntPtr data, nuint frames);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate short InputCall(uint port, uint device, uint index, uint id);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)][return: MarshalAs(UnmanagedType.I1)] delegate bool LoadCall(ref GameInfo info);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void InfoCall(out AvInfo info);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr MemoryCall(uint id);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate nuint SizeCall();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)][return: MarshalAs(UnmanagedType.I1)] delegate bool StateCall(IntPtr data, nuint size);
    [StructLayout(LayoutKind.Sequential)]
    struct GameInfo
    {
        public IntPtr Path, Data; public nuint Size; public IntPtr Meta;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Geometry
    {
        public uint Width, Height, MaxWidth, MaxHeight; public float Aspect;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct AvInfo
    {
        public Geometry Geometry; public double Fps, SampleRate;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct SystemInfo
    {
        public IntPtr Name, Version, Extensions; [MarshalAs(UnmanagedType.I1)] public bool FullPath; [MarshalAs(UnmanagedType.I1)] public bool BlockExtract;
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void SystemInfoCall(out SystemInfo info);
    public string Name { get; private set; } = "";
    public string Version { get; private set; } = "";
    readonly IntPtr library, rom, directory;
    readonly List<Delegate> callbacks = [];
    readonly VoidCall run, unload, deinit;
    readonly MemoryCall memory;
    readonly StateCall save, restore;
    readonly SizeCall stateSize;
    public int SampleRate
    {
        get;
    }
    public double Fps
    {
        get;
    }
    public Action<short[]>? Audio
    {
        get; set;
    }
    bool loaded, initialized, disposed;
    readonly int romSize;
    T Get<T>(string name) where T : Delegate
    {
        return Marshal.GetDelegateForFunctionPointer<T>(NativeLibrary.GetExport(library, name));
    }

    void Set(string name, Delegate callback)
    {
        callbacks.Add(callback);
        Get<CallbackSetter>(name)(Marshal.GetFunctionPointerForDelegate(callback));
    }
    // A driver-only probe restores snapshots with the same core that saved
    // them. Export and snapshot-block readers still require Snes9x.
    public static SnesCore ForEffectProbe(string corePath, AudioRom source, byte[] banks) =>
        new(corePath, source.HarnessImage(null, banks), effectProbe: true);

    public SnesCore(string corePath, byte[] image) : this(corePath, image, effectProbe: false) { }

    private SnesCore(string corePath, byte[] image, bool effectProbe)
    {
        romSize = image.Length;
        library = NativeLibrary.Load(Path.GetFullPath(corePath));
        rom = Marshal.AllocHGlobal(image.Length);
        Marshal.Copy(image, 0, rom, image.Length);
        directory = Marshal.StringToCoTaskMemUTF8(Path.GetDirectoryName(Path.GetFullPath(corePath))!);
        run = Get<VoidCall>("retro_run");
        unload = Get<VoidCall>("retro_unload_game");
        deinit = Get<VoidCall>("retro_deinit");
        memory = Get<MemoryCall>("retro_get_memory_data");
        save = Get<StateCall>("retro_serialize");
        restore = Get<StateCall>("retro_unserialize");
        stateSize = Get<SizeCall>("retro_serialize_size");
        try
        {
            Get<SystemInfoCall>("retro_get_system_info")(out var info);
            Name = Marshal.PtrToStringUTF8(info.Name) ?? "";
            Version = Marshal.PtrToStringUTF8(info.Version) ?? "";
            bool mercury = effectProbe && Name.Equals("bsnes-mercury", StringComparison.OrdinalIgnoreCase);
            if (info.FullPath || !mercury && !Name.Contains("Snes9x", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(effectProbe
                    ? "Use an in-memory Snes9x or bsnes-mercury libretro core for the effect probe."
                    : "Use an in-memory Snes9x libretro core.");
            Set("retro_set_environment", new EnvironmentCall((command, data) =>
            {
                switch (command)
                {
                    case 3:
                        Marshal.WriteByte(data, 1);
                        return true; // Video duplication supported.
                    case 9:
                    case 31:
                        Marshal.WriteIntPtr(data, directory);
                        return true;
                    case 10:
                    case 16:
                    case 18:
                        return true;
                    case 17:
                        Marshal.WriteByte(data, 0);
                        return true;
                    case 47:
                        Marshal.WriteInt32(data, 3);
                        return true;
                    default:
                        return false; // Unsupported optional APIs, including hardware rendering.
                }
            }));
            Set("retro_set_video_refresh", new VideoCall((_, _, _, _) => { }));
            Set("retro_set_audio_sample", new SampleCall((l, r) => Audio?.Invoke([l, r])));
            Set("retro_set_audio_sample_batch", new BatchCall((p, n) => { if (Audio != null) { var a = new short[checked((int) n * 2)]; Marshal.Copy(p, a, 0, a.Length); Audio(a); } return n; }));
            Set("retro_set_input_poll", new VoidCall(() => { }));
            Set("retro_set_input_state", new InputCall((_, _, _, _) => 0));
            Get<VoidCall>("retro_init")();
            initialized = true;
            var game = new GameInfo { Data = rom, Size = (nuint) image.Length };
            if (!Get<LoadCall>("retro_load_game")(ref game))
                throw new InvalidDataException("Core rejected ROM.");
            loaded = true;
            Get<InfoCall>("retro_get_system_av_info")(out var av);
            SampleRate = checked((int) Math.Round(av.SampleRate));
            Fps = av.Fps;
            if (SampleRate < 8000 || SampleRate > 192000 || !double.IsFinite(Fps) || Fps < 40 || Fps > 100)
                throw new InvalidDataException("Invalid native AV timing.");
        }
        catch { Dispose(); throw; }
    }
    public void Run()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        run();
    }
    public void Reload(byte[] image)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (image.Length != romSize)
            throw new ArgumentException("Reload requires the original ROM image size.");
        unload();
        loaded = false;
        Marshal.Copy(image, 0, rom, image.Length);
        var game = new GameInfo { Data = rom, Size = (nuint) image.Length };
        if (!Get<LoadCall>("retro_load_game")(ref game))
            throw new InvalidDataException("Core reload failed.");
        loaded = true;
    }
    public byte ReadRam(int address)
    {
        if ((uint) address >= 131072)
            throw new ArgumentOutOfRangeException(nameof(address));
        return Marshal.ReadByte(Ram(), address);
    }
    public void WriteRam(int address, byte value)
    {
        if ((uint) address >= 131072)
            throw new ArgumentOutOfRangeException(nameof(address));
        Marshal.WriteByte(Ram(), address, value);
    }
    IntPtr Ram()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var p = memory(2);
        if (p == IntPtr.Zero)
            throw new InvalidDataException("Core does not expose system RAM.");
        return p;
    }
    public byte[] Save()
    {
        int n = checked((int) stateSize());
        IntPtr p = Marshal.AllocHGlobal(n);
        try
        {
            if (!save(p, (nuint) n))
                throw new IOException("Core save failed.");
            var b = new byte[n];
            Marshal.Copy(p, b, 0, n);
            return b;
        }
        finally { Marshal.FreeHGlobal(p); }
    }
    public void Restore(byte[] b)
    {
        IntPtr p = Marshal.AllocHGlobal(b.Length);
        try
        {
            Marshal.Copy(b, 0, p, b.Length);
            if (!restore(p, (nuint) b.Length))
                throw new IOException("Core restore failed.");
        }
        finally { Marshal.FreeHGlobal(p); }
    }
    public void Dispose()
    {
        if (disposed)
            return;
        disposed = true;
        if (loaded)
            unload();
        if (initialized)
            deinit();
        Marshal.FreeHGlobal(rom);
        Marshal.FreeCoTaskMem(directory);
        NativeLibrary.Free(library);
        GC.KeepAlive(callbacks);
    }
}
