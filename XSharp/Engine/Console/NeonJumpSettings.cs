using XSharp.CommandConsole;
using XSharp.Engine.Content;
namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private void RegisterNeonJumpSettings(DeveloperConsole console)
    {
        foreach(var (name,help) in new[]
        {
            ("sv_x2_neon_jump","Allow X2 arm-firing Neon Jumps, including press/release and dash entry/recovery."),
            ("sv_x3_neon_jump_horizontal","Allow horizontal X3 arm-firing Neon Jumps."),
            ("sv_x3_neon_jump_up","Allow upward X3 arm-firing Neon Jumps."),
            ("sv_x3_saber_neon_horizontal","Allow horizontal X3 Saber Neon Jumps."),
            ("sv_x3_saber_neon_up","Allow upward X3 Saber Neon Jumps.")
        })
            console.Register(new ConVar(name,"1",help,ConVarType.Boolean)
            {
                WriteAccess=ConVarAccess.Administrator,
                Persistence=ConVarPersistence.AcrossMaps,
                EnvironmentVariable="XSHARP_CVAR_"+name.ToUpperInvariant(),
                AffectsSimulation=true
            });
    }
    internal bool IsNeonJumpEnabled(OriginalGame game,bool upward,bool saber=false)
    {
        string name=game==OriginalGame.X2?"sv_x2_neon_jump":game==OriginalGame.X3?
            saber?upward?"sv_x3_saber_neon_up":"sv_x3_saber_neon_horizontal":
                upward?"sv_x3_neon_jump_up":"sv_x3_neon_jump_horizontal":null;
        return name==null||developerConsole==null||!developerConsole.Variables.TryGetValue(name,out var option)||option.Bool;
    }
}
