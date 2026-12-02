using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.MegaEDX;

namespace XSharp.RomCompatibility;

/// <summary>Explicitly opt a research/test host into the old direct-ROM path.
/// Neither production demo references this assembly.</summary>
public static class Registration
{
    public static void Enable()
    {
        BaseEngine.RomRuntimeFactory ??= () => new MMXCoreLoader();
    }

    // This assembly is an explicit research opt-in; production hosts never reference it.
#pragma warning disable CA2255
    [ModuleInitializer]
    internal static void RegisterResearchCompatibility()
    {
        Enable();
    }
#pragma warning restore CA2255
}
