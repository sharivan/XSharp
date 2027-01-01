"""Export the private X3 camera-to-worker clock inputs outside Git."""
import argparse
from base64 import b64encode
import json
from pathlib import Path

from linux_movie_audit import require
from linux_x2_water import private
import native_x3_catfish_cpu as cpu
from native_x3_catfish_scenes import load_scene

SITES = frozenset((0x9C54, 0x998C, 0x8131, 0x8159, 0xB730))


class Staging(cpu.carry.Drive):
    """Observe one event scan before lists, CX4 work and either yield."""

    snapshot = None

    def append(self, pc):
        p = self.p
        if pc == 0x9C54 and p.byte(0x40):
            require(self.snapshot is None and p.s == 0x13B, "Unexpected event scan")
            self.snapshot = p.low(), bytes(p.byte(0x7EFA02 + 5*i) for i in range(151))
        super().append(pc)


def capture(key, sample, display, snapshot):
    grants = [r for r in display.rows if r[0] == 0xB730 or r[0] == 0x8159 and r[-1] == 0x2BA]
    if not grants:
        return None
    worker, = grants
    require(snapshot is not None, "Missing event scan before worker")
    require((worker[0], worker[-1]) in ((0xB730, 0x2BF), (0x8159, 0x2BA)), "Unexpected worker stack")
    memory, links = snapshot
    (device, pages, reads), = display.tasks

    def stamp(pc, stack):
        row, = (r for r in display.rows if r[0] == pc)
        require(row[-1] == stack, "Unexpected scheduler stack")
        return row[1]

    camera, end, clear = stamp(0x9C54, 0x13B), stamp(0x998C, 0x13D), stamp(0x8131, 0x174)
    require(camera < end < clear < worker[1], "Reordered staging events")
    return dict(Key=key, Sample=sample, Camera=camera, Memory=b64encode(memory).decode("ascii"),
                Links=b64encode(links).decode("ascii"), Yield=end, Clear=clear,
                Grant=worker[1], Request=display.low[0x98], Device=device, Pages=pages, Reads=reads)


def visits(image, root, key):
    """The prior vectors bound the export window but do not drive the CPU."""
    name = cpu.capture.KEYS[key]
    reference = load_scene(root, name)
    archive = root / name / "source.bk2"
    data = cpu.rx.read_verified_state(archive, cpu.scenes.SCENES[name][2])
    p, phase, offset, _ = cpu.restore(image, data)
    require(p.low() == reference.sample(0), "Unexpected initial WRAM")
    pc, pending = cpu.WAIT + 3, []
    last = max(cpu.WORKERS[name])
    for sample, pad in enumerate(cpu.origin.inputs(archive, scene=name), 1):
        step, pending = cpu.carry.advance(p, phase.at(sample), pc, offset, pad, pending, sites=SITES, driver=Staging)
        require(step.display.low == reference.sample(sample), "Changed staging replay")
        pc, offset = step.display.following
        row = capture(key, sample, step.display, p.trace.snapshot)
        if row is not None:
            yield row
        if sample == last:
            return
    raise ValueError("Incomplete staging replay")


def export(captures, work):
    root = private(captures)
    out = private(work)
    path = private(out / "staging.jsonl")
    require(not path.exists(), "Choose a new private staging output")
    image = cpu.fp.asm.load_game("X3")
    rows = []
    for key, count in (("HC", 14), ("NC", 19), ("AC", 9)):
        group = list(visits(image, root, key))
        require(len(group) == count, "Unexpected worker visit count")
        rows.extend(group)
    out.mkdir(mode=0o700, parents=True, exist_ok=True)
    with path.open("x", encoding="ascii", newline="\n") as stream:
        for row in rows:
            print(json.dumps(row, separators=(",", ":")), file=stream)
    return len(rows)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("captures", type=Path, help="XSHARP_TEST_X3_CAPTURES")
    parser.add_argument("work", type=Path, help="XSHARP_TEST_X3_CLOCK")
    args = parser.parse_args()
    print(export(args.captures, args.work), "private staging visits")
