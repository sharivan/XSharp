"""Measure both session paths from the captured inventory nibble to the pause menu."""
import argparse
from hashlib import sha256
import json

import annotated_routines as asm
from capture_pause_menu import armor_probe
from native_managed_fixture import run_fixture


DEST = asm.ROOT/"docs/parity/native-pause-armor"
WRAM = {"X1": 0x1F99, "X2": 0x1FD0, "X3": 0x1FD1}
FILES = ("XSharp/Engine/Demos/BizHawkStart.cs", "XSharp/Engine/Games/GameManager.cs",
         "XSharp/Engine/NativePauseMenu.cs", "XSharp/Engine/PlayerArmor.cs",
         "XSharp.Tests/SessionInventoryTests.cs", "XSharp.Tests/PlayerCaptureTests.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "tools/parity/capture_pause_menu.py",
         "tools/parity/native_managed_fixture.py", "tools/parity/native_pause_armor.py",
         "tools/PauseMenuExtractor/Program.cs", "XSharpShared/Graphics/Snes/SnesMenuPackage.cs",
         *(f"XSharpShared/Engine/Menus/{g}PauseMenuRaster.cs" for g in WRAM))
FIXTURE = r"""
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void ResearchPauseArmorConversion(OriginalGame game)
    {
        var manager = InventoryManager(false);
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        engine.HealthCapacity = player.Health = 16;
        engine.PauseMenu = PauseMenuProfile.FromName(game.ToString());
        Set("nativePauseController", game switch {
            OriginalGame.X1 => (INativePauseMenuController)new X1PauseMenuController(),
            OriginalGame.X2 => new X2PauseMenuController(),
            _ => new X3PauseMenuController()
        });
        var method = typeof(BaseEngine).GetMethod("GetNativePauseView", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var rows = new List<int[]>();
        for (byte mask = 0; mask < 16; ++mask)
        {
            var equipment = BizHawkStart.DecodeArmor(game, mask, 0);
            manager.Context.ArmorEquipment = equipment;
            var mixed = (NativePauseMenuView)method.Invoke(engine, null)!;
            manager.Context.Armor = equipment.Parts;
            var legacy = (NativePauseMenuView)method.Invoke(engine, null)!;
            rows.Add([mask, equipment.Helmet == null ? 0 : 1, equipment.Arms == null ? 0 : 1,
                      equipment.Body == null ? 0 : 1, equipment.Legs == null ? 0 : 1,
                      (int)equipment.Parts, mixed.ArmorMask, legacy.ArmorMask]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        System.IO.File.WriteAllText(System.IO.Path.Combine(root, $"armor-{game}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def managed():
    def collect(root):
        return {g: json.loads((root/f"armor-{g}.json").read_text(encoding="utf-8")) for g in WRAM}
    selection = ("FullyQualifiedName~ResearchPauseArmorConversion|"
                 "FullyQualifiedName~SessionInventoryFillsDisplaysAndUsesReservesWithoutCampaignProgress")
    return run_fixture({"ArmorResearch.cs": FIXTURE}, selection, collect)


def validate_capture_recipe(game):
    # Build text only. No emulator or capture is launched.
    script = armor_probe(game)
    checks = ("for mask=0,15 do", f'memory.write_u8({WRAM[game]},mask,"WRAM")', 'dump("armor-"..mask)')
    if any(script.count(k) != 1 for k in checks) or list(map(script.index, checks)) != sorted(map(script.index, checks)):
        raise ValueError("Review the capture mask before comparing a view index")


def compare(game, rows):
    validate_capture_recipe(game)
    if len(rows) != 16:
        raise ValueError("Expected all 16 low nibbles")
    result = dict(address=f"{WRAM[game]:04X}", rows=rows, importedDifferences=[],
                  equipmentDifferences=[], legacyDifferences=[])
    for mask, row in enumerate(rows):
        if (len(row) != 8 or row[0] != mask or any(type(v) is not int or v not in range(16) for v in row)
                or any(flag > 1 for flag in row[1:5])):
            raise ValueError(f"Invalid armor measurement for {game} mask {mask}")
        if sum(flag << j for j, flag in enumerate(row[1:5])) != mask:
            result["importedDifferences"].append(mask)
        if row[6] != mask:
            result["equipmentDifferences"].append(mask)
        if row[7] != mask:
            result["legacyDifferences"].append(mask)
    return result


def report(results, hashes=None):
    if set(results) != set(WRAM):
        raise ValueError("All three profiles required")
    if hashes is None:
        hashes = {f: sha256((asm.ROOT/f).read_bytes()).hexdigest() for f in FILES}
    return dict(revisions=asm.REVISIONS, inputs=hashes, games={g: compare(g, results[g]) for g in WRAM})


def documents(d):
    lines = [
        "# Armor masks from inventory to pause-menu lookup", "",
        "The [measurements](masks.json) cover 16 low nibbles in each profile through two session paths. "
        "The input columns use the existing capture recipe. The output columns are observations from "
        "the original managed methods. This measures the menu index before rendering.", "",
        "| Profile | WRAM | Named part mismatches | Equipment index changes | Legacy index changes |",
        "| --- | --- | ---: | ---: | ---: |"]
    for g, data in d["games"].items():
        lines.append(f"| {g} | `${data['address']}` | {len(data['importedDifferences'])} | "
                     f"{len(data['equipmentDifferences'])} | {len(data['legacyDifferences'])} |")
    lines += [
        "", "## Reading the table", "",
        "`BizHawkStart.DecodeArmor` receives the low nibble with the chip argument zero. The four "
        "named part flags appear in the order helmet, arms, body, legs. The comparison reconstructs "
        "the nibble using weights 1, 2, 4 and 8. The numeric `ArmorParts` enum is printed separately. "
        "The test assigns `ArmorEquipment` to the decoded loadout, then assigns `Armor` to its parts, "
        "which clears the loadout. Each case invokes `BaseEngine.GetNativePauseView` on the same "
        "device-free level-test fixture. The table shows hexadecimal indexes.", "",
        "The [X2 control study](../native-code/x2/x2-shared-00c4ec.md) isolated the conversion. "
        "The [award routine](../native-code/x2/x2-shared-00a896.md) exercises the native piece order. "
        "See also the [X1 inventory flag check](../native-code/x1/x1-shared-80a1ca.md) and the "
        "[X3 inventory fields](../native-code/x3/x3-shared-0384b1.md).", "",
        "`capture_pause_menu.armor_probe` uses the same number for the WRAM assignment and capture name. "
        "`tools/PauseMenuExtractor/Program.cs` keeps the mask in the package key. "
        "`SnesMenuPackage.ArmorObjects` reads that key directly. X1 and X3 pass the view index "
        "to this function. X2 precomputes projections and selects `ArmorMask × 8 + visibleParts`. "
        "An index mismatch alone cannot prove that any two displayed images differ.", ""]
    for g, data in d["games"].items():
        lines += [f"## {g}", "",
                  "| Native | Helmet | Arms | Body | Legs | Enum | Equipment | Legacy |",
                  "| --- | ---: | ---: | ---: | ---: | --- | --- | --- |"]
        for row in data["rows"]:
            lines.append("| "+" | ".join(f"{v:X}" for v in row)+" |")
        lines.append("")
    lines += [
        "## Verification", "",
        "Run `python -B tools/parity/native_pause_armor.py` to validate the observations "
        "and mask naming contract. Add `--compare-managed` to measure the current code with "
        ".NET 9 and the existing test packages. The temporary project excludes graphics, ROMs and "
        "other assets. No new capture or gameplay scene is required. Use `--compare-managed --write` "
        "after reviewing a change. A correction should preserve part decoding and compare the menu "
        "index for every subset. Tests that supply `ArmorMask` to the raster directly skip the "
        "inventory-to-view conversion.", ""]
    return {"README.md": "\n".join(lines), "masks.json": json.dumps(d, indent=2)+"\n"}


def recorded():
    d = json.loads((DEST/"masks.json").read_text(encoding="utf-8"))
    return report({g: row["rows"] for g, row in d["games"].items()}, d["inputs"])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    d = report(managed()) if args.compare_managed else recorded()
    for g, row in d["games"].items():
        print(g, row["importedDifferences"], row["equipmentDifferences"], row["legacyDifferences"])
    asm.verify(documents(d), DEST, args.write)


if __name__ == "__main__":
    main()
