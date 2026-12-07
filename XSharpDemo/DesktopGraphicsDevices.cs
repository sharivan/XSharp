#nullable enable
using System.Runtime.InteropServices;
using SharpDX.DXGI;
using XSharp.Engine;

namespace XSharp;

/// <summary>Read-only hardware discovery. Does not modify OS/vendor GPU preferences.</summary>
internal static class DesktopGraphicsDevices
{
    internal static IReadOnlyList<GraphicsDeviceInfo> Discover()
    {
        var result = new List<GraphicsDeviceInfo>();
        using var factory = new Factory1();
        var ranks = PerformanceRanks(factory);
        using var d3d9 = new SharpDX.Direct3D9.Direct3D();
        int index = 0;
        foreach (var adapter in factory.Adapters1)
        {
            using (adapter)
            {
                var d = adapter.Description1;
                bool software = (d.Flags & AdapterFlags.Software) != 0;
                // PCI identity survives enumeration-order and boot-LUID changes.
                string id = $"pci:{d.VendorId:X4}:{d.DeviceId:X4}:{d.SubsystemId:X8}:{d.Revision:X2}";
                int rank = ranks.TryGetValue(d.Luid, out int preferred) ? preferred :
                    software ? 10000 : (long)d.DedicatedVideoMemory > 256 * 1024 * 1024 ? 100 : 1000;
                if (SupportsD3D11(adapter.NativePointer))
                    result.Add(new(id, d.Description.TrimEnd('\0', ' '), "dx11", index, rank, (long)d.DedicatedVideoMemory, software, d.Luid));
                for (int dx9 = 0; !software && dx9 < d3d9.AdapterCount; dx9++)
                {
                    var legacy = d3d9.GetAdapterIdentifier(dx9);
                    if (legacy.VendorId == d.VendorId && legacy.DeviceId == d.DeviceId &&
                        d3d9.GetDeviceCaps(dx9, SharpDX.Direct3D9.DeviceType.Hardware).PixelShaderVersion.Major >= 3)
                        result.Add(new(id, legacy.Description, "dx9", dx9, rank, (long)d.DedicatedVideoMemory, false, d.Luid));
                }
            }
            index++;
        }
        // Standard WGL cannot select an arbitrary Optimus adapter. Expose the
        // system-selected GL route honestly; query the active renderer after creation.
        result.Add(new("system", "System-selected OpenGL device", "gl", 0, 20000, 0));
        return result;
    }

    private static bool SupportsD3D11(nint adapter)
    {
        nint device = 0, context = 0;
        try { return D3D11CreateDevice(adapter, 0, 0, 0x20, 0, 0, 7, out device, out _, out context) >= 0; }
        finally { if (context != 0) Marshal.Release(context); if (device != 0) Marshal.Release(device); }
    }

    private static Dictionary<long, int> PerformanceRanks(Factory1 factory)
    {
        var ranks = new Dictionary<long, int>();
        var factory6 = new Guid("c1b6694f-ff09-44a9-b03c-77900a0a1d17");
        if (Marshal.QueryInterface(factory.NativePointer, in factory6, out nint pointer) < 0) return ranks;
        try
        {
            var enumerate = Marshal.GetDelegateForFunctionPointer<EnumByPreference>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(pointer), 29 * nint.Size));
            var adapter1 = new Guid("29038f61-3839-4626-91fd-086879011a05");
            for (uint i = 0; i < 64; i++)
            {
                if (enumerate(pointer, i, 2, ref adapter1, out nint adapter) < 0) break;
                using var wrapper = new Adapter1(adapter);
                ranks[wrapper.Description1.Luid] = (int)i;
            }
        }
        finally { Marshal.Release(pointer); }
        return ranks;
    }

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int EnumByPreference(nint self, uint index, int preference, ref Guid iid, out nint adapter);
    [DllImport("d3d11.dll")]
    private static extern int D3D11CreateDevice(nint adapter, int type, nint software, uint flags,
        nint featureLevels, uint featureCount, uint sdk, out nint device, out int feature, out nint context);
}
