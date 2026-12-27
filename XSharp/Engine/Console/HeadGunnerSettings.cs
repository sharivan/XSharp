using XSharp.CommandConsole;
using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string HeadGunnerSetting = "sv_x3_head_gunner";

    private static bool? ParseHeadGunnerSetting(string value) => value.Trim().ToLowerInvariant() switch
    {
        "auto" => null,
        "customer" => true,
        "masspro" => false,
        _ => throw new ConsoleCommandException("Expected auto, customer or masspro.")
    };

    private static void RegisterHeadGunnerSetting(DeveloperConsole console) =>
        console.Register(new ConVar(HeadGunnerSetting, "auto",
            "New X3 Head Gunners in Maverick stages 1-8. Use auto (Blast Hornet progress), customer (red) or masspro (green). Fixed placements stay reinforced.")
        {
            WriteAccess = ConVarAccess.Administrator,
            EnvironmentVariable = "XSHARP_X3_HEAD_GUNNER",
            FallbackEnvironmentVariable = "XSHARP_CVAR_SV_X3_HEAD_GUNNER",
            ValidateValue = value => ParseHeadGunnerSetting(value),
            AffectsSimulation = true
        });

    /// <summary>Resolve the X3 event $18 placement with bit 7 clear at spawn.</summary>
    public bool ShouldReinforceX3HeadGunner()
    {
        // Imported actors in other games keep the original X3 inventory lookup.
        if (CurrentGame != OriginalGame.X3)
            return !HasNativeStageExitWeapon(OriginalGame.X3, 1);
        if (CurrentStage is >= 1 and <= 8 && developerConsole != null &&
            ParseHeadGunnerSetting(developerConsole.Variables[HeadGunnerSetting].String) is bool forced)
            return forced;

        // $07:C479 checks $1FBE bit 6. Reuse Beetle's stage override, imported
        // starting flags and campaign progress without granting or removing a weapon.
        return !HasStageWeapon("parasitic_bomb");
    }
}
