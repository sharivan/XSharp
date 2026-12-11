"""Inventory implemented content and queue-call candidates in revision-pinned research spans.

This is an audit worklist, not a proof of silence or complete control-flow recovery.
Byte-pattern candidates must be reviewed in disassembly and in their runtime context.
No ROM, generated sound or full disassembly is copied to the output.
"""
import argparse
import hashlib
import json
from pathlib import Path

REPO = Path(__file__).resolve().parents[1]
PROFILES = {
    "X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1", (0x0088A2, 0x0088CD)),
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", (0x00851E, 0x008549)),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", (0x018000, 0x01802B)),
}


def queue_candidates(data, address, length, targets):
    if address & 0xFFFF < 0x8000 or length <= 0 or (address & 0xFFFF) + length > 0x10000:
        raise ValueError("Expected a bounded LoROM source span")
    offset = ((address >> 16) & 127) * 32768 + (address & 32767)
    span = data[offset:offset + length]
    if len(span) != length:
        raise ValueError("Source span exceeds ROM")
    calls = []
    for index in range(len(span) - 3):
        if span[index] not in (0x22, 0x5C):
            continue
        target = int.from_bytes(span[index + 1:index + 4], "little")
        if target & 0x7FFFFF in targets:
            calls.append({"address": f"{address + index:06X}", "target": f"{target:06X}"})
    return span, calls


def update_actor(existing, generated, identity):
    """Refresh one reviewed actor without discarding other actors' manual evidence."""
    game, separator, name = identity.partition(":")
    if not separator or game not in PROFILES or not name:
        raise ValueError("Expected an actor identity such as X1:Amenhopper")
    key = (game, name)
    replacement = next((row for row in generated["actors"] if (row["game"], row["actor"]) == key), None)
    if replacement is None:
        raise ValueError("Actor not present in the generated inventory: " + identity)
    rows = {(row["game"], row["actor"]): row for row in existing["actors"]}
    rows[key] = replacement
    ordered = [rows[item] for item in sorted(rows)]
    return {**existing, "actors": ordered, "summary": {**existing.get("summary", {}),
        "entries": len(ordered), "entriesWithSourceSpans": sum(bool(row["sourceSpans"]) for row in ordered),
        "queueCandidateReferences": sum(len(row["queueCandidates"]) for row in ordered)}}


def build(rom_root):
    roms = {}
    sha_games = {}
    for game, (filename, sha1, _) in PROFILES.items():
        data = (rom_root / filename).read_bytes()
        if len(data) % 32768 == 512:
            data = data[512:]
        if hashlib.sha1(data).hexdigest().upper() != sha1:
            raise ValueError("Unsupported ROM revision for " + game)
        roms[game] = data
        sha_games[sha1] = game
    catalog = json.loads((REPO / "AudioExtractor/Data/native-sound-names.json").read_text(encoding="utf-8-sig"))
    names = {}
    for item in catalog:
        for call in item["Evidence"].split(";"):
            names.setdefault((item["Game"], call), []).append({"command": item["Command"], "context": item["Context"], "name": item["Name"]})
    actors = {}

    def actor(game, name):
        return actors.setdefault((game, name), {"game": game, "actor": name, "sourceSpans": [], "queueCandidates": [],
                                               "reviewStatus": "needs semantic/control-flow and runtime review"})

    # Art metadata is the current optional content inventory, not a count of native AI certifications.
    for game in PROFILES:
        for path in sorted((REPO / f"XSharp.Enemies.{game}/Assets/Enemies").glob("*.json")):
            art = json.loads(path.read_text(encoding="utf-8-sig"))
            if "EventId" in art and "Frames" in art:
                row = actor(game, path.stem)
                row["eventId"] = art["EventId"]
                row["art"] = path.relative_to(REPO).as_posix()

    def add_span(game, name, source, span):
        address = int(span["Address"], 16)
        data, calls = queue_candidates(roms[game], address, span["Length"], PROFILES[game][2])
        digest = hashlib.sha256(data).hexdigest().upper()
        if span.get("Sha256") and digest != span["Sha256"].upper():
            raise ValueError(f"Source span changed: {game}/{name}/{address:06X}")
        row = actor(game, name)
        row["sourceSpans"].append({"address": f"{address:06X}", "length": len(data), "sha256": digest, "source": source})
        for call in calls:
            call["catalogMappings"] = names.get((game, call["address"]), [])
            if call["address"] not in {previous["address"] for previous in row["queueCandidates"]}:
                row["queueCandidates"].append(call)

    for source in ("docs/enemies/native/direct-control-source.json", "docs/enemies/native/x1-direct-ai-source.json"):
        doc = json.loads((REPO / source).read_text(encoding="utf-8-sig"))
        for item in doc["Actors"]:
            game = item.get("Game", "X1")
            for span in item.get("Spans", [item]):
                add_span(game, item["Name"], source, span)
    source = "docs/enemies/native/projectile-source.json"
    for item in json.loads((REPO / source).read_text(encoding="utf-8-sig"))["Entries"]:
        game = sha_games[item["RomSha1"]]
        for span in item["SourceSpans"]:
            add_span(game, item["Actor"], source, span)
    source = "docs/objects/implementation-progress.json"
    for item in json.loads((REPO / source).read_text(encoding="utf-8-sig"))["Entries"]:
        if "ControlEntry" in item:
            if "SourceLength" in item and "SourceSha256" in item:
                add_span(item["Game"], item["Names"][0], source,
                         {"Address": item["ControlEntry"], "Length": item["SourceLength"], "Sha256": item["SourceSha256"]})
            else:
                actor(item["Game"], item["Names"][0])["sourceDiagnostic"] = "Control entry is recorded, but the source record has no bounded span/hash."
    for source in (
        "docs/enemies/native/beetron-terrain-impact-source.json",
        "docs/enemies/native/crag-man-terrain-landing-source.json",
        "docs/enemies/native/trapper-alarm-source.json",
        "docs/enemies/native/slidame-encounter-source.json",
        "docs/enemies/native/amenhopper-source.json",
        "docs/enemies/native/ball-de-voux-source.json",
        "docs/enemies/native/compressor-source.json",
        "docs/enemies/native/crusher-source.json",
        "docs/enemies/native/death-rogumer-cannon-source.json",
        "docs/enemies/native/flamer-source.json",
        "docs/enemies/native/ground-sine-faller-source.json",
        "docs/enemies/native/gulpfer-source.json",
        "docs/enemies/native/gulpfer-controller-source.json",
        "docs/enemies/native/ladder-yadder-controller-source.json",
        "docs/enemies/native/sky-claw-controller-source.json",
        "docs/enemies/native/hotarion-controller-source.json",
        "docs/enemies/native/lift-cannon-controller-source.json",
        "docs/enemies/native/missile-controller-source.json",
        "docs/enemies/native/sea-attacker-source.json",
    ):
        review = json.loads((REPO / source).read_text(encoding="utf-8-sig"))
        game, name = review["game"], review["actor"]
        if review["romSha1"] != PROFILES[game][1]:
            raise ValueError("Semantic review uses a different ROM revision: " + source)
        row = actor(game, name)
        row["reviewStatus"] = review.get("auditStatus", "partial semantic review")
        row["semanticReview"] = source
        for span in review.get("spans", review.get("source", [])):
            add_span(game, name, source, {"Address": span["address"], "Length": span["length"], "Sha256": span["sha256"]})
    rows = [actors[key] for key in sorted(actors)]
    return {"schema": 1, "method": __doc__.strip(), "scope": "Optional common-enemy art inventory plus existing reviewed control/projectile/object source records; core legacy/boss and indirect helper coverage is not exhaustive.",
            "actors": rows, "summary": {"entries": len(rows), "entriesWithSourceSpans": sum(bool(row["sourceSpans"]) for row in rows),
                                           "queueCandidateReferences": sum(len(row["queueCandidates"]) for row in rows)}}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom-root", type=Path, default=REPO / "XSharp/Assets/ROMs")
    parser.add_argument("--output", type=Path, default=REPO / "docs/native-sound-audit.json")
    parser.add_argument("--actor", help="Refresh only GAME:Actor, preserving unrelated manual reviews")
    parser.add_argument("--existing", type=Path, default=REPO / "docs/native-sound-audit.json",
                        help="Existing worklist used with --actor")
    args = parser.parse_args()
    result = build(args.rom_root)
    if args.actor:
        result = update_actor(json.loads(args.existing.read_text(encoding="utf-8-sig")), result, args.actor)
    args.output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(result["summary"]))
