"""Extract trilogy capsule admission/reward code and reviewed per-stage rewards.

This is revision-pinned data/source extraction. It does not synthesize capsule
dialogue, animation or controller behavior. Raw native masks stay in the receipt;
the semantic part names are explicitly reviewed translations.
"""
import argparse
import hashlib
import json
from pathlib import Path

PROFILES = {
    "X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1", 0x86D362, 0x86D33E, 0x86D3D5, 9,
           [2, 4, 5, 8], {3: "Hadouken"}, [
               (0x87CA86, 0x87CAC8, "Normal admission checks the stage-selected ownership mask at1F99. Stage3 has a separate Hadouken admission path; it must not be classified as an arms capsule merely because the shared directory returns index1."),
               (0x87CAE4, 0x87CAF9, "Initialization overwrites event XY with integer stage position words fromDB06:D33E."),
               (0x87D0AD, 0x87D0B8, "At the native animation's reward flag, OR the selected mask into1F99. Host equipment changes must be committed at this callback, not immediately on trigger entry."),
           ]),
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", 0x86D721, 0x86D6F1, 0x86D7DF, 12,
           [1, 6, 7, 8], {11: "Shoryuken"}, [
               (0x29930B, 0x29933C, "Normal admission checks the stage-selected mask at1FD0. Stage0B has separate Shoryuken admission and must not become an arms capsule."),
               (0x29935A, 0x29936F, "Initialization overwrites event XY with integer stage position words fromDB06:D6F1."),
               (0x01CDE0, 0x01CE54, "Reward flag ORs the selected mask into1FD0. Helmet writesFF to1FCD (Item Tracer); body writesFF to1FCB (Giga Crush). Each is the HIGH byte of its native resource, followed by HUD clamping. Neither selects the granted weapon."),
           ]),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", 0x86CCFA, 0x86CCBE, 0x86BBFD, 15,
           [1, 2, 3, 4, 5, 6, 7, 8], {10: "Hyper Chip"}, [
               (0x13C00B, 0x13C071, "Normal reward ownership uses1FD1; pink-chip ownership uses1FD7. Missing base part leaves refusal1; another chip leaves refusal2. Both remain visible. A previously acquired reward removes the capsule. Stage0A has additional Hyper Chip prerequisites and is not an ordinary part/chip capsule."),
               (0x13C093, 0x13C0A8, "Initialization overwrites event XY with integer stage position words fromDB06:CCBE."),
               (0x13C145, 0x13C261, "World-controller lead: state02 checks0A8E and helper04CB31 withDB06:CCB6 before audio commandF1,1F4F increment and camera-bound save/apply. State04 waits for camera stability, queues audio5C at13C1F4 through018000 (not a dialogue-message call), selects animation1 and advances to state06 on animation flag80. State06 selects animation2; refusal routes to state08/substate10, otherwise helper04CB31 withCCBA gates state08/substate00 and player0A08=08. These are source branches for the pending host controller, not a running world-capsule implementation."),
               (0x13C313, 0x13C330, "After20 warmup updates, substate04 initializes255 updates, particle growth stage1 with counters8/8, palette period8 with counters8/3 and phase0."),
               (0x13C330, 0x13C3A2, "Charging advances particle growth and palette acceleration. At remaining14hex create overlay4E phase0; on expiry enter substate06, which recedes particles/palettes until the child is absent or no longer in native state02. Its128 timer assignment is not decremented by this wait branch."),
               (0x13C46F, 0x13C588, "Ported pulse helpers: reload particle period9-minus-growth before changing growth; initial eight bursts then grow every three bursts to7, recede every burst to1. Four allocation attempts per burst; stop on first allocation failure, consuming RNG only after successful allocation. X offset is -16+(RNG&31), Y offset-24. Palette reload also precedes period change; period changes every three palette updates, clamped1..8; four phases select162hex orD6hex plus2*phase."),
               (0x05C837, 0x05C8B8, "Actor5C initialization uses sprite89, independent from capsule88/reward overlay4E, and owns its hologram/dialogue controller states. Do not replace it with the reward overlay or treat audio queue018000 as text output."),
               (0x13C591, 0x13C5BD, "The source helper allocates actor5C, not reward actor4E. Successful allocation copies flags11, the refusal byte into0B, integer parent X and Y+10. Allocation failure skips creation. Its exact presentation/controller still requires separate extraction."),
               (0x05C7C0, 0x05C837, "Reward dispatcher enables the matching player overlay and ORs part bits into1FD1 or chip bits into1FD7. Arms chip and Hyper Chip also writeFF to1FCC, the HIGH byte of Hyper Charge's1FCB resource. Native ownership/fill bits are represented by the host's owned resource plus clamped energy, not copied into its energy value."),
           ]),
}
PARTS = {1: "helmet", 2: "arms", 4: "body", 8: "legs"}


def extract(rom_dir):
    games = {}
    for game, (name, expected, directory, positions, masks, count, stages, deferred, code) in PROFILES.items():
        rom = (rom_dir / name).read_bytes()
        if hashlib.sha1(rom).hexdigest().upper() != expected:
            raise ValueError(f"Unsupported {game} ROM revision")
        def read(address, length):
            offset = ((address >> 16) & 127) * 32768 + (address & 32767)
            data = rom[offset:offset + length]
            if len(data) != length:
                raise ValueError("Truncated capsule data")
            return data
        def word(address):
            return int.from_bytes(read(address, 2), "little")
        directory_bytes = read(directory, count)
        capsules = []
        for stage in stages:
            upgrade = directory_bytes[stage]
            if upgrade >= (8 if game == "X3" else 4):
                raise ValueError("Reviewed capsule directory no longer matches")
            flag = read(masks + upgrade, 1)[0]
            enhanced = flag > 15
            part = flag >> 4 if enhanced else flag
            if part not in PARTS:
                raise ValueError("Invalid reviewed single-part flag")
            capsules.append(dict(stage=stage, part=PARTS[part], enhanced=enhanced,
                nativeUpgradeIndex=upgrade, nativeMask=f"{flag:02X}",
                origin=[word(positions + stage * 4), word(positions + stage * 4 + 2)]))
        ranges = []
        for start, end, interpretation in code + [
            (directory, directory + count, "Per-stage capsule reward indices; extent ends at the next table, not at the game's full level count."),
            (positions, positions + count * 4, "Integer X/Y word pairs selected by stage. Event-record coordinates are replaced during native capsule initialization."),
            (masks, masks + (9 if game == "X3" else 4), "Native masks: helmet01, arms02, body04, boots08. Engine ArmorParts has different arms/body bit values; translate semantically. X3 chips use the corresponding high-nibble mask."),
        ]:
            data = read(start, end - start)
            ranges.append(dict(address=f"{start:06X}", length=len(data), bytes=data.hex().upper(),
                sha256=hashlib.sha256(data).hexdigest().upper(), interpretation=interpretation))
        games[game] = dict(romSha1=expected, capsules=capsules,
            deferredSpecialCapsules=[dict(stage=stage, reward=reward) for stage, reward in deferred.items()], ranges=ranges)
    return dict(schema=1, method="Reviewed static ROM code/tables. This receipt is not a claim that native world capsules or dialogue are already implemented.", games=games)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--rom-dir", type=Path, required=True)
    p.add_argument("--output", type=Path, default=Path("docs/parity/armor-capsule-source.json"))
    p.add_argument("--check", action="store_true")
    args = p.parse_args()
    data = extract(args.rom_dir)
    if args.check:
        if json.loads(args.output.read_text()) != data:
            raise ValueError("Stale capsule source receipt")
    else:
        args.output.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    print("Verified" if args.check else "Extracted", "16 trilogy part/chip capsule bindings and source receipts")


if __name__ == "__main__":
    main()
