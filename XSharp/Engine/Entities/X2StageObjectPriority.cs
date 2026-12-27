using XSharp.Engine.Content;
using XSharp.Engine.IO;

namespace XSharp.Engine.Entities;

// $08:9577 and $01:E369 index the same attribute byte at $06:AF78.
// Stage $05 requests OBJ priority 3, above high BG1. The other ordinary
// stages request priority 2, between high and low BG1.
internal static class X2StageObjectPriority
{
    internal static bool DrawOverForeground(BaseEngine engine) =>
        engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 5 &&
        engine.CurrentLevelPackage is { Game: OriginalGame.X2, Stage: 5 } level &&
        StagePaletteWrites.Read(level.Entries["level.json"], level.Entries.ContainsKey("events/native.json")).Enabled;
}
