"""Revision-pinned type2 event roots and placements, without guessing semantics.

Source headers are raw code, not disassembly or translated behavior. A shared
handler can branch by event ID, subtype, stage or world state. Type2 includes
constructors and other actions as well as spatial triggers.
"""
import argparse
import hashlib
import json
from pathlib import Path
import zipfile

PROFILES = {
    "449A00631208FBCC8D58209E66D0D488674B7FB1": ("X1", 0x80F5B0),
    "637079014421563283CDED6AEAA0604597B2E33C": ("X2", 0x80F838),
    "B226F7EC59283B05C1E276E2F433893F45027CAC": ("X3", 0x80F6CF),
}
COUNT = 35


def extract(data, packages=()):
    if len(data) % 32768 == 512:
        data = data[512:]
    identity = hashlib.sha1(data).hexdigest().upper()
    if identity not in PROFILES:
        raise ValueError("Unsupported ROM revision; event pointers are not guessed.")
    game, directory = PROFILES[identity]

    def read(address, count):
        if address >> 16 in (0x7E, 0x7F) or address & 32768 == 0:
            raise ValueError("Not a LoROM code address.")
        at = (address >> 16 & 127) * 32768 + (address & 32767)
        if at + count > len(data):
            raise ValueError("Source span exceeds the ROM.")
        return data[at:at + count]

    table = read(directory, COUNT * 2)
    # Each supported table ends exactly at the first trampoline. Individual
    # entries may alias another veneer or point directly at an RTS.
    if int.from_bytes(table[:2], "little") != (directory & 65535) + COUNT * 2:
        raise ValueError("Unreviewed event-directory extent.")
    handlers = []
    for event_id in range(COUNT):
        thunk = 0x800000 | int.from_bytes(table[event_id * 2:event_id * 2 + 2], "little")
        raw = read(thunk, 5)
        entry = None
        if raw[0] == 0x22 and raw[4] == 0x60:
            entry = int.from_bytes(raw[1:4], "little")
            kind = "JSL then RTS"
        elif raw[0] == 0x60:
            kind = "Immediate RTS"
        else:
            raise ValueError(f"Unreviewed event veneer at{thunk:06X}.")
        handlers.append(dict(eventId=f"{event_id:02X}", trampoline=f"{thunk:06X}",
                             veneer=raw.hex().upper(), kind=kind,
                             entry=f"{entry:06X}" if entry is not None else None,
                             entryHeader=read(entry, 16).hex().upper() if entry is not None else None,
                             semanticReview="pending"))
    levels = {}

    def record_stream(stage, raw):
        if stage in levels:
            raise ValueError(f"Duplicate event stream {game}/{stage:02}.")
        records = [item for item in json.loads(raw) if item["type"] == 2]
        if any(item["id"] >= COUNT for item in records):
            raise ValueError("Package references an event outside the reviewed directory.")
        levels[stage] = dict(stage=stage, nativeEventsSha256=hashlib.sha256(raw).hexdigest().upper(),
                             placements=[dict(eventId=f"{e['id']:02X}", sourceParameter=f"{e['subtype']:02X}",
                                              x=e["x"], y=e["y"]) for e in records])

    for package in sorted(map(Path, packages)):
        with zipfile.ZipFile(package) as archive:
            metadata = json.loads(archive.read("level.json"))
            if metadata["game"] != game or metadata["sourceSha1"] != identity:
                raise ValueError("Package/source revision mismatch.")
            record_stream(metadata["stageId"], archive.read("events/native.json"))
            if "events/vile-alive.json" in archive.namelist():
                route = json.loads(archive.read("events/vile-alive.json"))
                if game != "X3" or metadata["stageId"] != 11 or route["stageId"] != 14:
                    raise ValueError("Unexpected Doppler II event stream.")
                # The old standalone native.json used the compact event array.
                # Keep that digest independent of the shared route wrapper.
                record_stream(route["stageId"], json.dumps(route["events"], separators=(",", ":")).encode())
    return dict(game=game, romSha1=identity, directory=f"{directory:06X}",
                directoryBytes=table.hex().upper(), directorySha256=hashlib.sha256(table).hexdigest().upper(),
                handlers=handlers, levels=[levels[stage] for stage in sorted(levels)])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, action="append", required=True)
    parser.add_argument("--levels", type=Path, help="Optional root containing X1/X2/X3 .xlevel directories")
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    if args.output.resolve() in [rom.resolve() for rom in args.rom]:
        parser.error("Output cannot overwrite a source ROM.")
    games = []
    for rom in args.rom:
        result = extract(rom.read_bytes())
        if args.levels:
            result = extract(rom.read_bytes(), (args.levels / result["game"]).glob("*.xlevel"))
        if any(game["game"] == result["game"] for game in games):
            parser.error("Provide one supported ROM per game.")
        games.append(result)
    report = dict(schema=1, scope="Raw type2 event root inventory and optional source placements; no semantic/extra-action completion claim",
                  games=sorted(games, key=lambda game: game["game"]),
                  remaining=["Review complete target control flow and stage/subtype/world branches.",
                             "Identify which roots are actual spatial triggers and which construct other controllers.",
                             "Only verified extra actions can become generated Trigger outputs and scripts."])
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
