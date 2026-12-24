"""Additional source evidence tracked by XSharp. No sibling checkout is consulted."""

from hashlib import sha1, sha256
import json
import re
import subprocess


# Address + decimal length / identifying prefix of the digest in that document.
# The prefix locates the assertion. Only a complete SHA-256 can verify a range.
NOTES = {
    "docs/bosses/review/X1-LaunchOctopus.md": ("X1", "81C429+1741/8612e77bb7 86C61B+226/1bfcd772c6"),
    "docs/enemies/native/review/X1-SlideCannonBase.md": ("X1", "87B216+449/54df3eda91"),
    "docs/levels/x1-chameleon-arena.md": ("X1", "87FB40+423/0ffb73b80f"),
    "docs/parity/x1-intro/checkpoint-restart.md": ("X1", "80E6A4+35/cd5becc3e9"),
    "docs/enemies/native/review/X2-SeaCanthller.md": ("X2",
        "039132+46/02a0651fe5 03946B+45/6b239dcd4f 07D833+23/fa239f0941 07DAA2+40/2f5996e25d"),
    "docs/enemies/native/review/X2-SoleSolar.md": ("X2",
        "07AE25+1454/067f8e9f1f 04CE11+104/d8616ceec3 02D81B+261/e2c36f9f61"),
    "docs/bosses/review/flame-stag/Projectiles.md": ("X2",
        "04C923+414/5841de4227 07E838+1328/976ffbbeee 01EF9D+78/7ce8462b3e"),
    "docs/bosses/review/X2-FlameStag.md": ("X2", "04BE8F+2708/e8a7bc0dfa"),
    "docs/bosses/review/X2-CrystalSnail.md": ("X2", "07B3D3+3274/a80a2b7984"),
    "docs/bosses/review/X3-BlizzardBuffalo.md": ("X3", "03C861+2012/7d014ed937 089CE6+683/c2b2cf7d7d"),
    "docs/bosses/review/X3-ToxicSeahorse.md": ("X3", "13E493+1492/4184c12713"),
    "docs/enemies/native/review/X3-MudPourer.md": ("X3", "07F989+594/168aca4e8d"),
    "docs/enemies/native/review/X3-Trapper.md": ("X3", "05BE32+33/27b9d29bb3 05BF3B+105/15fac4d1b9"),
}
CREEPER = "XSharp.Tests/Fixtures/Enemies/x1-creeper-source.json"
RIDE_ARMOR = "XSharp.Objects.X1/Assets/Objects/RideArmor.control.json"


def markdown_ranges(text, spec, path):
    hashes = re.findall(r'\b[a-f0-9]{64}\b', text.lower())
    for row in spec.split():
        span, prefix = row.split('/')
        start, length = span.split('+')
        matching = [h for h in hashes if h.startswith(prefix)]
        if len(matching) != 1:
            raise ValueError(f"{path}: missing or ambiguous digest for {span}")
        yield int(start, 16), int(length), matching[0]


def local_catalog_ranges(doc, path, image):
    code = [s for s in doc.get("symbols", []) if s.get("kind") == "Code" and s.get("sha256")]
    if not code:
        return
    if (doc.get("rom_sha1", "").lower() != sha1(image).hexdigest() or
            doc.get("rom_sha256", "").lower() != sha256(image).hexdigest()):
        raise ValueError(f"{path}: wrong catalog revision")
    for symbol in code:
        yield symbol["address"], symbol["bytes"], symbol["sha256"]


def extra_ranges(path, read, roms):
    if path in NOTES:
        game, spec = NOTES[path]
        for address, length, digest in markdown_ranges(read(path), spec, path):
            yield game, address, length, digest
    elif path in (CREEPER, RIDE_ARMOR):
        data = json.loads(read(path))
        if data["RomSha1"].lower() != sha1(roms["X1"]).hexdigest():
            raise ValueError(f"{path}: wrong object revision")
        if path == CREEPER:
            yield "X1", data["Start"], data["Length"], data["Sha256"]
        else:
            # Vehicle, pilot and projectile programs, contact and punch tables.
            # Leave out the tile data, DMA records and graphics transfer code.
            wanted = {"838000", "83C5AB", "81B379", "849D7E", "86CF31", "86BB42", "86EF37"}
            for row in data["SourceSpans"]:
                if row["Address"] in wanted:
                    wanted.remove(row["Address"])
                    yield "X1", row["Address"], row["Length"], row["Sha256"]
            if wanted:
                raise ValueError(f"{path}: missing reviewed vehicle ranges")


def local_ranges(root, roms):
    paths = subprocess.check_output(["git", "ls-files", "-z", "--", *NOTES, CREEPER, RIDE_ARMOR,
                                     "MegaEDXCore/Research/mmx*.json"], cwd=root).decode().split("\0")
    missing = {*NOTES, CREEPER, RIDE_ARMOR}.difference(paths)
    if missing:
        raise ValueError(f"Untracked sources: {sorted(missing)}")

    def read(path):
        return (root / path).read_text(encoding="utf-8-sig")

    for path in paths:
        if name := re.fullmatch(r'MegaEDXCore/Research/mmx([123])-.*\.json', path):
            game = "X" + name[1]
            for start, length, digest in local_catalog_ranges(json.loads(read(path)), path, roms[game]):
                yield "catalog_code", game, start, length, digest, path
        else:
            for game, start, length, digest in extra_ranges(path, read, roms):
                yield "extra_receipt", game, start, length, digest, path
