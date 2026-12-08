"""Build editor previews from retained native OAM metadata, without engine startup."""
import base64
import hashlib
import json
from pathlib import Path
import re
import struct


def native_preview(root, source, manifest, image, selector, sequence):
    source, manifest, image = (Path(root) / p for p in (source, manifest, image))
    text = source.read_text(encoding="utf-8-sig")
    art = json.loads(manifest.read_text(encoding="utf-8-sig"))
    png = image.read_bytes()
    if png[:8] != b"\x89PNG\r\n\x1a\n" or hashlib.sha256(png).hexdigest().upper() != art["pngSha256"]:
        raise ValueError("Native preview atlas does not match its retained metadata")
    width, height = struct.unpack(">II", png[16:24])
    animation = art["animations"]
    if not 0 <= selector < len(animation["Entries"]):
        raise ValueError("Native preview selector is outside the retained scripts")
    address = animation["Entries"][selector] + 2
    encoded = [(segment["Address"], base64.b64decode(segment["Bytes"], validate=True))
               for segment in animation["Segments"]]
    pixels = [data[address-start] & 127 for start, data in encoded if start <= address < start+len(data)]
    if len(pixels) != 1:
        raise ValueError("Native preview image is not covered by exactly one retained script")
    frame = next((f for f in art["frames"] if f["Index"] == pixels[0]), None)
    if frame is None or frame["MissingTiles"]:
        raise ValueError("Native preview frame is incomplete")
    if (frame["Left"] < 0 or frame["Top"] < 0 or frame["Width"] <= 0 or frame["Height"] <= 0
            or frame["Left"]+frame["Width"] > width or frame["Top"]+frame["Height"] > height):
        raise ValueError("Native preview crop exceeds the verified atlas")
    namespace = re.search(r"namespace\s+([\w.]+)", text)[1]
    actor = re.search(r"(?:public|internal)\s+(?:sealed\s+|abstract\s+)?class\s+(\w+)", text)[1]
    resource = re.search(r'CreateImageTextureFromEmbeddedResource\("([^"\n]+)"\)', text)[1]
    palette = re.search(r"PrecachePalette\([^,]+,\s*([\w.]+)\)", text)
    return dict(type=namespace+"."+actor, assembly=source.relative_to(root).parts[0], resource=resource,
                x=frame["Left"], y=frame["Top"], width=frame["Width"], height=frame["Height"],
                pivotX=frame["Origin"][0], pivotY=frame["Origin"][1], origin="",
                palette=palette[1] if palette else "", source=source.relative_to(root).as_posix(), sequence=sequence)


def merge_previews(existing, discovered):
    """Refresh recognized declarations without dropping unsupported legacy entries."""
    updates = {row["type"]: row for row in discovered}
    if len(updates) != len(discovered):
        raise ValueError("Duplicate discovered preview types")
    result = [updates.pop(row["type"], row) for row in existing]
    result.extend(updates.values())
    return result
