"""Export the private X3 camera-to-loader clock inputs outside Git."""
import argparse
from base64 import b64encode
import json
from pathlib import Path

from linux_movie_audit import require
from linux_x2_water import private
import native_x3_catfish_cpu as cpu
from native_x3_catfish_scenes import load_scene

SITES = frozenset((0x9987, 0x9C54, 0x998C, 0x8131, 0x8159, 0xB730))


class Staging(cpu.carry.Drive):
    """Observe one event scan before lists, CX4 work and either yield."""

    snapshot = None

    def append(self, pc):
        p = self.p
        if pc == 0x9C54 and p.byte(0x40):
            require(self.snapshot is None and p.s == 0x13B, "Unexpected event scan")
            self.snapshot = p.low(), bytes(p.byte(0x7EFA02 + 5*i) for i in range(151))
        super().append(pc)


def capture(key, sample, display, snapshot, *, scatter=False):
    grants = [r for r in display.rows if r[0] == 0xB730 or r[0] == 0x8159 and r[-1] == 0x2BA]
    if scatter:
        if snapshot is None or grants:
            return None
        require(snapshot[0][0x40] == 2 and not snapshot[0][0x90] and not display.low[0x90] and
                display.low[0x40] in (0, 2),
                "Unexpected loader without a worker")
    else:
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

    camera, end = stamp(0x9C54, 0x13B), stamp(0x998C, 0x13D)
    if scatter:
        stack = int.from_bytes(display.low[0x44:0x46], "little") if display.low[0x40] else 0x17F
        clear = stamp(0x8131, stack)
        require(camera < end < clear and (not display.low[0x40] or stack in (0x16C, 0x174)),
                "Unexpected loader return")
        return dict(Key=key, Sample=sample, Camera=camera, Memory=b64encode(memory).decode("ascii"),
                    Links=b64encode(links).decode("ascii"), Yield=end, Clear=clear,
                    Device=device, Pages=pages, Reads=reads)
    clear = stamp(0x8131, 0x174)
    require(camera < end < clear < worker[1], "Reordered staging events")
    return dict(Key=key, Sample=sample, Camera=camera, Memory=b64encode(memory).decode("ascii"),
                Links=b64encode(links).decode("ascii"), Yield=end, Clear=clear,
                Grant=worker[1], Request=display.low[0x98], Device=device, Pages=pages, Reads=reads)


def visits(image, root, key, *, scatter=False):
    """The prior vectors bound the export window but do not drive the CPU."""
    name = cpu.capture.KEYS[key]
    reference = load_scene(root, name)
    archive = root / name / "source.bk2"
    data = cpu.rx.read_verified_state(archive, cpu.scenes.SCENES[name][2])
    p, phase, offset, _ = cpu.restore(image, data)
    require(p.low() == reference.sample(0), "Unexpected initial WRAM")
    pc, pending = cpu.WAIT + 3, []
    last = max(cpu.WORKERS[name])
    previous = None
    for sample, pad in enumerate(cpu.origin.inputs(archive, scene=name), 1):
        step, pending = cpu.carry.advance(p, phase.at(sample), pc, offset, pad, pending, sites=SITES, driver=Staging)
        require(step.display.low == reference.sample(sample), "Changed staging replay")
        pc, offset = step.display.following
        if previous is not None:
            following, = (r for r in step.display.rows if r[0] == 0x9987)
            require(previous["Clear"] < following[1] and following[-1] == 0x13D, "Unexpected player return")
            yield dict(previous, Next=following[1])
            previous = None
        row = capture(key, sample, step.display, p.trace.snapshot, scatter=scatter)
        if row is not None:
            if scatter:
                previous = row
            else:
                yield row
        if sample >= last and (not scatter or (previous is None and not step.display.low[0x40])):
            return
    raise ValueError("Incomplete staging replay")


def export(captures, work, *, scatter=False):
    root = private(captures)
    out = private(work)
    path = private(out / ("scatter.jsonl" if scatter else "staging.jsonl"))
    require(not path.exists(), "Choose a new private staging output")
    image = cpu.fp.asm.load_game("X3")
    rows = []
    counts = (("HC", 7), ("NC", 8), ("AC", 4)) if scatter else (("HC", 14), ("NC", 19), ("AC", 9))
    for key, count in counts:
        group = list(visits(image, root, key, scatter=scatter))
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
    parser.add_argument("--scatter", action="store_true", help="export the separate transfer and completion visits")
    args = parser.parse_args()
    print(export(args.captures, args.work, scatter=args.scatter), "private staging visits")
