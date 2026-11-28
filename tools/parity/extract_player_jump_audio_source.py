"""Pin X1 movement sound identity through player state dispatch, not call proximity.

Refresh only these two entries in the shared source receipt. Unrelated reviewed
entries retain their existing evidence; this is not a full catalog audit.
"""
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import tempfile

ROOT = Path(__file__).resolve().parents[2]
ROM = ROOT / "XSharp/Assets/ROMs/ShittyDash.mmx"
data = ROM.read_bytes()
sha = hashlib.sha1(data).hexdigest().upper()
if sha != "449A00631208FBCC8D58209E66D0D488674B7FB1":
    raise ValueError("Expected the supported headerless X1 USA ROM")


def read(address, size):
    offset = ((address >> 16) & 127) * 32768 + (address & 32767)
    return data[offset:offset + size]


states = [(0x06, 0x8481, 0x848C, 0x8495, 6, "ground jump"),
          (0x10, 0x870E, 0x871B, 0x8725, 6, "wall jump"),
          (0x14, 0x8904, 0x890D, 0x8918, 8, "ground dash")]
receipt = []
for state, target, entry, call, command, meaning in states:
    if int.from_bytes(read(0x8182A1 + state, 2), "little") != target:
        raise ValueError("Unexpected player state dispatch")
    if read(0x810000 + call - 2, 6) != bytes([0xA9, command, 0x22, 0xCD, 0x88, 0x80]):
        raise ValueError("Unexpected movement sound call")
    span = read(0x810000 + entry, call + 4 - entry)
    receipt.append(dict(state=f"{state:02X}", controller=f"81{target:04X}",
                        initialization=f"81{entry:04X}", queueCall=f"81{call:04X}", command=command,
                        meaning=meaning, bytes=span.hex().upper(), sha256=hashlib.sha256(span).hexdigest().upper()))

output = ROOT / "docs/objects/player-jump-audio-source.json"
output.write_text(json.dumps(dict(schema=1, game="X1", romSha1=sha,
    regenerate="python tools/parity/extract_player_jump_audio_source.py",
    dispatch="81829C: LDX $02; JMP ($82A1,X)",
    conclusion="Ground/wall jump use06; dash uses08. Armor boots do not select the jump sound.",
    states=receipt), indent=2) + "\n", encoding="utf-8")

catalog = json.loads((ROOT / "AudioExtractor/Data/native-sound-names.json").read_text(encoding="utf-8-sig"))
selected = [d for d in catalog if d["Game"] == "X1" and d["Context"] == "Common" and d["Command"] in (6, 8)]
if len(selected) != 2:
    raise ValueError("Missing reviewed movement sound definitions")
with tempfile.TemporaryDirectory(prefix="xsharp-jump-evidence-") as temporary:
    folder = Path(temporary); catalog_path = folder / "catalog.json"; result = folder / "source.json"
    catalog_path.write_text(json.dumps(selected), encoding="utf-8")
    subprocess.run([sys.executable, str(ROOT / "tools/Export-NativeSoundEvidence.py"),
                    "--catalog", str(catalog_path), "--output", str(result)], check=True)
    current = ROOT / "docs/native-content-sound-source.json"
    shared = json.loads(current.read_text(encoding="utf-8-sig"))
    refreshed = json.loads(result.read_text())["mappings"]
    keys = {(d["game"], d["context"], d["command"]) for d in refreshed}
    shared["mappings"] = [d for d in shared["mappings"] if (d["game"], d["context"], d["command"]) not in keys] + refreshed
    current.write_text(json.dumps(shared, indent=2) + "\n", encoding="utf-8")
print("Verified X1 state06/10 jump06 and state14 dash08; refreshed movement evidence.")
