"""Private X3 camera producer observations. Keep the export outside Git."""
import argparse
from base64 import b64encode
import gzip
from hashlib import sha256
import json
from pathlib import Path
from struct import pack

from linux_movie_audit import require
from linux_x2_water import private
import native_x3_catfish_cpu as cpu
import native_x3_catfish_window as window
from native_x3_catfish_scenes import load_scene


def scroll(steps, gate, queue):
    """The two camera calls include their RTS and exclude the caller between them."""
    if gate:
        require(gate == 1 and not steps and queue == 0, "Unexpected camera work during recovery")
        return 0, 0
    require([pc for pc, _, _ in steps] == [0xDFC6, 0xDFFD, 0xE0C6, 0xE0F2],
            "Missing or repeated camera plane")
    (_, start, empty), (_, end, first), (_, resume, same), (_, finish, total) = steps
    require(start < end < resume < finish and empty == 0 and 0 <= first == same <= total == queue,
            "Overlapping scroll intervals or an additional tile producer")
    return end - start + finish - resume, total


class Camera(cpu.carry.Drive):
    """Measure CPU work between the player dispatch and post-scroll scan."""

    dispatch = snapshot = None

    def __init__(self, p, scan):
        super().__init__(p, scan)
        self.planes = []

    def append(self, pc):
        p = self.p
        if pc in (0xDFC6, 0xE0C6):
            self.planes.append((pc, self.elapsed, p.word(0xA6)))
        if pc == 0x9987:
            require(self.dispatch is None and p.s == 0x13D, "Unexpected player dispatch")
            self.dispatch = self.elapsed
        if pc == 0x9C54:
            require(self.dispatch is not None and self.snapshot is None and p.s == 0x13B, "Unexpected camera scan")
            self.snapshot = (self.elapsed - self.dispatch, self.scan.total, p.low(),
                             bytes(p.byte(0x7EFA02 + 5*i) for i in range(151)))
        super().append(pc)
        if pc in (0xDFFD, 0xE0F2):
            self.planes.append((pc, self.elapsed, p.word(0xA6)))


class WindowCamera(Camera):
    """Record instruction widths before the camera, excluding stalls and refresh."""

    def __init__(self, p, scan):
        super().__init__(p, scan)
        self.bus = bytearray()

    def append(self, pc):
        if not self.scan.window:
            return super().append(pc)
        before = self.elapsed
        op = self.p.executed[pc, self.p.p & (cpu.fp.M | cpu.fp.X)]
        super().append(pc)
        if self.dispatch is not None and self.snapshot is None:
            work = self.elapsed - before
            widths = window.cycles(op, work, cpu.origin.cycles)
            require(sum(widths) == work and all(n in (6, 8) for n in widths), "Unknown dialogue bus step")
            self.bus.extend(widths)


def scene_only(memory):
    """Keep the producer's scene, excluding the two jobs and polled inputs."""
    require(len(memory) == 8192 and memory[0x40] in (0, 1, 2), "Unknown object request")
    require(memory[0x30] == 3 and memory[0xA0] == 0 and memory[0x9CE] == 255, "Unexpected player task")
    require((memory[0x90], memory[0xF5]) == (0, 0) or
            (memory[0x40], memory[0x90], memory[0xF5]) == (2, 2, 1), "Inconsistent staging worker")
    state = bytearray(memory)
    for start, length in ((0x40, 16), (0x90, 16), (0xA8, 12), (0xEE, 4), (0xF5, 11),
                          (0x140, 64), (0x280, 64), (0x9CB, 1), (0x9CF, 1), (0x1F18, 1)):
        state[start:start + length] = bytes(length)
    return b64encode(state).decode("ascii"), memory[0x1F18] if memory[0x40] == 1 else None


def visits(image, root, key, *, dialogue=False):
    name = cpu.capture.KEYS[key]
    reference = load_scene(root, name)
    archive = root / name / "source.bk2"
    data = cpu.rx.read_verified_state(archive, cpu.scenes.SCENES[name][2])
    p, phase, offset, _ = cpu.restore(image, data)
    require(p.low() == reference.sample(0), "Changed initial memory")
    pc, pending = cpu.WAIT + 3, []
    rows, buses = [], []
    digest, cycles, queue = sha256(), 0, 0
    for sample, pad in enumerate(cpu.origin.inputs(archive, scene=name), 1):
        step, pending = cpu.carry.advance(p, phase.at(sample), pc, offset, pad, pending,
                                          sites=cpu.SITES, driver=WindowCamera if dialogue else Camera)
        require(step.display.low == reference.sample(sample), "Changed scene replay")
        pc, offset = step.display.following
        if dialogue and p.trace.scan.window:
            require(not step.posted and p.trace.snapshot is not None and
                    sum(p.trace.bus) == p.trace.snapshot[0], "Incomplete actor bus interval")
            buses.append(dict(Sample=sample, Widths=b64encode(p.trace.bus).decode("ascii"),
                              TotalHdma=p.trace.scan.total))
        if step.posted:
            require(p.trace.snapshot is None and rows and rows[-1]["Sample"] == sample - 1, "Unexpected blocked post")
        else:
            require(p.trace.snapshot is not None, "Missing camera producer")
            front, stalls, memory, links = p.trace.snapshot
            work, length = scroll(p.trace.planes, memory[0x1F2B], int.from_bytes(memory[0xA6:0xA8], "little"))
            digest.update(pack("<III", sample, work, length))
            cycles += work
            queue += length
            scene, group = scene_only(memory)
            player, = (r[1] for r in step.display.rows if r[0] == 0x9987)
            camera, = (r[1] for r in step.display.rows if r[0] == 0x9C54)
            require(front > 0 and player < camera, "Reversed dispatch")
            rows.append(dict(Sample=sample, Player=player, Camera=camera, Front=front, Stalls=stalls,
                             Memory=scene, Links=b64encode(links).decode("ascii"), Group=group))
        if step.display.tasks:
            (device, pages, reads), = step.display.tasks
            require("Device" not in rows[-1], "Repeated command in one player visit")
            rows[-1].update(Device=device, Pages=pages, Reads=reads)
        for r in step.display.rows:
            if r[0] == 0x8131:
                require("Clear" not in rows[-1], "Repeated acknowledgement")
                rows[-1]["Clear"] = r[1]
    require(not pending and pc in cpu.carry.IDLE and len(reference) == rows[-1]["Sample"] + 1 and
            all("Device" in row and "Clear" in row for row in rows), "Incomplete camera run")
    require(not dialogue or buses, "No two-channel dialogue window")
    fixture = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor/x3-camera-scroll.json"
    summary = dict(Visits=len(rows), Cycles=cycles, QueueBytes=queue, Digest=digest.hexdigest().upper())
    require(summary == json.loads(fixture.read_bytes())[key], "Different camera dispatch costs")
    return buses if dialogue else rows


def export(captures, work, key, *, dialogue=False):
    root = private(captures)
    out = private(work)
    require(key in ("HC", "NC", "AC"), "Unsupported camera scene")
    require(not dialogue or key == "AC", "Expected the capsule route")
    path = private(out / (key + (".window.jsonl.gz" if dialogue else ".camera.jsonl.gz")))
    require(not path.exists(), "Choose a new private clock output")
    rows = visits(cpu.fp.asm.load_game("X3"), root, key, dialogue=dialogue)
    out.mkdir(mode=0o700, parents=True, exist_ok=True)
    digest = sha256()
    with path.open("xb") as raw, gzip.GzipFile(filename="", mode="wb", fileobj=raw, mtime=0) as stream:
        for row in rows:
            data = (json.dumps(row, separators=(",", ":")) + "\n").encode("ascii")
            digest.update(data)
            stream.write(data)
    return len(rows), digest.hexdigest()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("captures", type=Path, help="XSHARP_TEST_X3_CAPTURES")
    parser.add_argument("work", type=Path, help="XSHARP_TEST_X3_CLOCK")
    parser.add_argument("keys", nargs="+", choices=("HC", "NC", "AC"))
    parser.add_argument("--dialogue", action="store_true", help="export actor bus widths instead (AC only)")
    args = parser.parse_args()
    for key in args.keys:
        print(key, *export(args.captures, args.work, key, dialogue=args.dialogue), flush=True)
