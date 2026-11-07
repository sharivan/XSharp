"""Check or synchronize revision-pinned research metadata with HunterBaseStudio.

Only the two named research JSON files are copied; engine/editor implementations
and the target's Git state are never changed. Both repositories need local commits.
"""
import argparse
import hashlib
import json
from pathlib import Path
import shutil


def sync(studio, apply=False):
    source = Path(__file__).resolve().parents[2] / "MegaEDXCore/Research"
    studio = Path(studio).resolve()
    if not (studio / "HunterBaseStudio.sln").is_file() or not (studio / ".git").exists():
        raise ValueError("Expected a HunterBaseStudio Git checkout.")
    destination = studio / "src/HunterBaseStudio.Games.Mmx2/Research"
    if not destination.resolve().is_relative_to(studio):
        raise ValueError("Research destination escapes the target checkout.")
    copies = []
    for name in ("mmx2-usa-runtime.json", "mmx2-progress.json"):
        original = source / name
        data = original.read_bytes()
        if json.loads(data)["rom_sha256"] != "F3246755F608A1E1DC9C848B61DA3B824C7853B29B3BE40DF6FC7F2793A887ED":
            raise ValueError("Unexpected research ROM revision.")
        target = destination / name
        if target.is_symlink():
            raise ValueError("Research target must not be a symbolic link.")
        copies.append((original, target, data))
    # Validate both source files and target paths before the first mutation.
    for original, target, data in copies:
        if apply:
            destination.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(original, target)
        if not target.is_file() or target.read_bytes() != data:
            raise ValueError("Research metadata differs: " + target.name)
        print("MATCH " + target.name + " SHA256=" + hashlib.sha256(data).hexdigest().upper())


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--studio", type=Path, required=True)
    parser.add_argument("--apply", action="store_true")
    args = parser.parse_args()
    sync(args.studio, args.apply)
