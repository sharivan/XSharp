"""Regenerate X2 Lift Platform route/thruster metadata from the supported ROM."""
import hashlib
import json
from pathlib import Path
import struct
import subprocess

ROOT = Path(__file__).resolve().parents[2]
ROM = ROOT / "XSharp/Assets/ROMs/BestGame.mmx"
rom = ROM.read_bytes()
sha = hashlib.sha1(rom).hexdigest().upper()
if sha != "637079014421563283CDED6AEAA0604597B2E33C":
    raise ValueError("Expected supported headerless X2 USA ROM")


def read(address, length):
    offset = ((address >> 16) & 127) * 32768 + (address & 32767)
    return rom[offset:offset + length]


def number(address, length=2):
    return int.from_bytes(read(address, length), "little")


table = number(0x2FA000 + 0x7E * 3, 3)
if table != 0x2FCFD4:
    raise ValueError("Unexpected platform animation table")


def frame(selector):
    pointer = (table & 0xFF0000) | ((table + number(table + selector * 2)) & 65535)
    return read(pointer, 3)[2] & 127


steps = []
for kind in range(4):
    vx, vy = struct.unpack("<hh", read(0x06DBBD + kind * 4, 4))
    idle_flags, idle, rider_flags, rider = read(0x06DBED + kind * 4, 4)
    if idle_flags != rider_flags:
        raise ValueError("Rider must not reverse the body")
    helpers = read(0x06DBCD + kind * 8, 6)
    steps.append(dict(Flags=idle_flags, VelocityY=vy, IdleFrame=frame(idle),
                      RiderFrame=frame(rider), VelocityX=vx,
                      Thrusters=[dict(Selector=helpers[i], Visible=bool(helpers[i + 1])) for i in range(0, 6, 2)]))

routes = []
for variant in range(5):
    at = 0x060000 | number(0x06DBA2 + variant * 2)
    route = []
    while read(at, 1)[0] != 0:
        value = read(at, 1)[0]
        if value not in range(1, 5) or len(route) == 32:
            raise ValueError("Invalid route")
        route.append(value); at += 1
    routes.append(route)
assets = ROOT / "XSharp.Objects.X2/Assets/Objects"
(assets / "LiftPlatform.control.json").write_text(json.dumps(dict(RomSha1=sha, Steps=steps, Routes=routes), indent=2) + "\n", encoding="utf-8")
subprocess.run(["dotnet", "run", "--project", str(ROOT / "EnemyExtractor"), "--no-build", "--",
                "--rom", str(ROM), "--animation-assembly", "7E", "--animation-count", "10",
                "--output", str(assets / "LiftPlatform.animations.json")], check=True, cwd=ROOT)

spans = [(0x80DA97, 26, "40-entry stage-effect pool, 32 bytes per entry"),
         (0x80D008, 37, "Stage-effect dispatch through80:F653"),
         (0x80F673, 2, "Effect10 dispatch entry to80:F72B"),
         (0x80F72B, 5, "Trampoline to03:EAC3"),
         (0x03EAC3, 64, "Effect initialization from DB06 E7EF, four-byte subtype rows"),
         (0x06E88B, 12, "Subtypes27/28/29: graphics9D, sheet7E, selectors0/3/4, attribute02"),
         (0x03EB98, 27, "State0C consumes pending selector, otherwise advances animation; byte03 gates draw"),
         (0x29B824, 90, "All-or-nothing helper allocation; third helper sets mirror40"),
         (0x29B8AA, 65, "Pre-movement00:D813 retirement check selects cleanup state04 on carry"),
         (0x00D813, 33, "Unsigned camera-relative origin bounds: add64, compare X384 and Y352"),
         (0x00DB4B, 28, "Retirement clears event occupancy and actor slots, permitting placement re-entry"),
         (0x29B9BA, 47, "Parent removal clears helper entries; position synchronization copies integer X/Y"),
         (0x29BA18, 44, "Three selector/visibility requests from06:DBCD"),
         (0x06DBCD, 32, "Up/right/down/left helper selector and visibility pairs")]
receipt = dict(schema=1, game="X2", romSha1=sha,
    regenerate="python tools/parity/extract_lift_platform_source.py",
    animationTable=f"{table:06X}",
    retirement=dict(check="00D813", dispatch="29B8AA", cleanup="29B9BA",
                    phase="before movement", left=-64, rightExclusive=320,
                    top=-64, bottomExclusive=288, rearmEvent=True),
    scope="Source-backed presentation and route requests; not certification of original pool pressure or whole-scene scheduler parity.",
    spans=[dict(address=f"{a:06X}", length=n, sha256=hashlib.sha256(read(a, n)).hexdigest().upper(), purpose=p) for a, n, p in spans])
(ROOT / "docs/objects/x2-lift-platform-source.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8")
print("Regenerated five platform routes, four helper request rows and ten animation selectors.")
