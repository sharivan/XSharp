"""Mirror review notes, textual evidence and shared catalogs into HunterBaseStudio."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[2]
MIRROR = Path("docs/research/xsharp")
INDEX = MIRROR / "manifest.json"
SUBJECTS = {"bosses", "enemies", "entities", "levels", "objects", "parity", "physics"}
TOPICS = ("aclanda-", "audio-", "buster-", "enemy-", "entity-spawn-", "level-audio",
          "local-terrain-", "megaman-", "native-", "penguin-", "physics-", "ride-",
          "player-", "snes-", "weapon-", "x1-", "x2-", "x3-")
CROSS_CUTTING = {
    "entity-io-fault-isolation.md", "entity-io-procedural-names.md", "developer-console.md",
    "entity-io-runtime.md", "entity-picker.md", "source-entity-io-runtime-reference.json",
    "source-picker-reference.json", "entity-io-runtime-validation.json", "entity-picker-validation.json",
    "branch-listener-validation.json", "dialogue-input-validation.json", "line-output-validation.json",
    "math-remap-validation.json", "source-branch-listener-reference.json", "source-line-reference.json",
    "source-math-remap-reference.json",
    "editor-native-keyvalues.md", "level-assets.md", "stage-layouts.md", "tile-definitions.md",
    "scriver-port.md", "session-player-inventory.md", "profile-asset-assemblies.md",
    "scripting.md", "packaged-level-scripting-validation.json",
    "development/goal-status-2026-12-11.md", "development/goal-status-2026-12-19.md",
    "development/goal-status-2026-12-24.md", "development/goal-status-2026-12-27.md",
    "development/aseprite-import.md", "development/cloud-resume.md",
    "development/armor-parity-coverage.md",
    "development/encounter-validation-2026-12-19.json",
    "demos.md", "physics.md", "reverse-engineering-coverage.md", "render-sprite-palettes.md",
    "development/active-armor-followups.md", "development/active-runtime-regressions.md",
    "development/configurable-capsules-and-dialogues.md", "development/native-audit-resume-checkpoint.md",
    "development/native-precision-policy.md", "development/optional-native-glitches.md",
    "development/pause-settings-sounds.md", "development/player-armors.md",
    "development/player-weapons.md", "development/player-weapon-follow-ups.md",
    "development/regression-testing.md", "development/runtime-fixture-contracts.md",
    "development/sigma-fortress-collision-investigation.md", "development/weapon-gameplay-regressions.md",
}


def research_files():
    # Only take tracked paths, including staged additions. Read their current contents.
    listing = subprocess.check_output(["git", "ls-files", "-z", "--", "docs", "MegaEDXCore/Research"], cwd=ROOT)
    for name in listing.decode().split("\0"):
        if not name:
            continue
        path = Path(name)
        if path.parts[0] == "MegaEDXCore":
            if path.suffix == ".json" and path.name.startswith(("mmx1-", "mmx2-", "mmx3-")):
                yield path, Path(f"src/HunterBaseStudio.Games.Mmx{path.name[3]}/Research") / path.name
        elif path.suffix in (".md", ".json", ".csv", ".txt") and (
            path.parts[1] in SUBJECTS or path.relative_to("docs").as_posix() in CROSS_CUTTING
            or len(path.parts) == 2 and path.name.startswith(TOPICS)
        ):
            yield path, MIRROR / path.relative_to("docs")


def payload(path):
    data = path.read_bytes()
    if path.suffix == ".json":
        json.loads(data)
    if path.name.startswith("mmx") and path.parent.name == "Research":
        return data
    text = data.decode("utf-8-sig")
    return ("\n".join(line.rstrip(" \t\r") for line in text.split("\n")).rstrip("\n") + "\n").encode()


def sync(studio, apply=False, files=None):
    studio = studio.resolve()
    if not (studio / "HunterBaseStudio.sln").is_file() or not (studio / ".git").exists():
        raise ValueError("Expected a HunterBaseStudio checkout.")
    index = studio / INDEX
    before = json.loads(index.read_bytes())["files"] if index.exists() else {}
    hashes, changed = {}, {}
    for source, target in research_files() if files is None else files:
        original, dest = ROOT / source, studio / target
        if not original.resolve().is_relative_to(ROOT) or not dest.resolve().is_relative_to(studio) or dest.is_symlink():
            raise ValueError(f"Unsafe mirror path: {target}")
        data = payload(original)
        key = target.as_posix()
        hashes[key] = sha256(data).hexdigest()
        existing = dest.read_bytes() if dest.exists() else None
        if existing == data:
            continue
        if existing is not None and sha256(existing).hexdigest() != before.get(key):
            raise ValueError(f"Unmanaged or modified Studio file: {key}")
        changed[dest] = data
    if stale := before.keys() - hashes.keys():
        raise ValueError(f"Review retired files manually: {sorted(stale)}")
    manifest = (json.dumps(dict(schema=1, files=hashes), sort_keys=True, indent=2) + "\n").encode()
    if not index.resolve().is_relative_to(studio) or index.is_symlink():
        raise ValueError("Unsafe manifest location")
    if not index.exists() or index.read_bytes() != manifest:
        changed[index] = manifest
    if changed and not apply:
        raise ValueError(f"{len(changed)} differences. First: {next(iter(changed))}")
    for dest, data in changed.items():
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(data)
    print(f"{len(hashes)} research files, {len(changed)} updates including manifest.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--studio", type=Path, required=True)
    parser.add_argument("--apply", action="store_true")
    args = parser.parse_args()
    sync(args.studio, args.apply)
