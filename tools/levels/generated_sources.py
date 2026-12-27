"""Publish regenerable editable sources without overwriting manually edited files."""
import hashlib
import json
import os
from pathlib import Path, PurePosixPath

MANIFEST = ".generated.json"


def file_hash(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def files(root):
    result = {}
    if not root.exists():
        return result
    if root.is_symlink() or os.path.isjunction(root):
        raise ValueError(f"Generated source directory is a link: {root}")
    for directory, children, names in os.walk(root, followlinks=False):
        base = Path(directory)
        for name in children + names:
            path = base / name
            if path.is_symlink() or os.path.isjunction(path):
                raise ValueError(f"Generated source contains a link: {path}")
        for name in names:
            path = base / name
            relative = path.relative_to(root).as_posix()
            if relative != MANIFEST:
                result[relative] = file_hash(path)
    return result


def previous(root):
    actual = files(root)
    manifest = root / MANIFEST
    if not manifest.is_file():
        if actual:
            raise ValueError(f"Editable destination is not a generated snapshot: {root}")
        return None
    data = json.loads(manifest.read_text(encoding="utf-8"))
    if data.get("schema") != 1 or not isinstance(data.get("files"), dict):
        raise ValueError(f"Invalid editable snapshot manifest: {root}")
    for relative in data["files"]:
        path = PurePosixPath(relative)
        if path.is_absolute() or ".." in path.parts or "\\" in relative or ":" in relative or relative == MANIFEST:
            raise ValueError(f"Unsafe generated source path: {relative}")
    if actual != data["files"]:
        raise ValueError(f"Editable snapshot has manual changes; copy/preserve them before regeneration: {root}")
    return data


def prepare(source, target, output_root, package, converter=None):
    source, target, output_root = Path(source), Path(target), Path(output_root)
    if not target.resolve().is_relative_to(output_root.resolve()):
        raise ValueError("Editable destination escapes its output root")
    old = previous(target)
    digest = file_hash(package)
    staged = files(source)
    # A rebuild can change assembly hashes without changing the conversion.
    # Keep the manifest of the converter that actually wrote the snapshot.
    changed = (old is None or old.get("packageSha256") != digest or old["files"].keys() != staged.keys() or
               (old.get("converterSha256") != converter and old["files"] != staged))
    return dict(source=source, target=target, output_root=output_root,
                old=old, files=staged, packageSha256=digest, converterSha256=converter, changed=changed)


def publish(plan):
    if not plan["changed"]:
        return
    root = plan["target"]
    if not root.resolve().is_relative_to(plan["output_root"].resolve()) or previous(root) != plan["old"]:
        raise ValueError("Editable destination changed since validation")
    root.mkdir(parents=True, exist_ok=True)
    for relative in sorted(plan["files"]):
        source, target = plan["source"] / relative, root / relative
        if not target.resolve().is_relative_to(root.resolve()):
            raise ValueError("Editable file escapes its snapshot directory")
        target.parent.mkdir(parents=True, exist_ok=True)
        temporary = target.with_name(target.name + ".regenerating")
        try:
            temporary.write_bytes(source.read_bytes())
            os.replace(temporary, target)
        finally:
            temporary.unlink(missing_ok=True)
    # Only remove old, manifest-owned files already checked above. No recursive
    # deletion or traversal through links is used, and unknown files are rejected.
    for relative in set((plan["old"] or {}).get("files", {})) - set(plan["files"]):
        target = root / relative
        if not target.resolve().is_relative_to(root.resolve()):
            raise ValueError("Obsolete editable file escapes its snapshot directory")
        target.unlink()
    data = dict(schema=1, packageSha256=plan["packageSha256"], converterSha256=plan["converterSha256"], files=plan["files"])
    temporary = root / (MANIFEST + ".regenerating")
    try:
        temporary.write_text(json.dumps(data, indent=2, sort_keys=True) + "\n", encoding="utf-8")
        os.replace(temporary, root / MANIFEST)
    finally:
        temporary.unlink(missing_ok=True)
