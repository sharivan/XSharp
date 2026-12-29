"""Verify CF-0's hatch, draw order and departure with controller inputs only."""
from hashlib import sha256
from pathlib import Path
import re
import sys

import linux_movie_audit as audit
import linux_x3_tunnel as ppu
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private, u16


ROOT = audit.ROOT / "docs/parity/cloud-reviews/cf-0"
LENGTH = 10350
COMPOSITES = (5480, 5528, 5529, 5540, 5580, 5852, 5853, 5860, 5889, 5900, 6940, 6960, 6980, 7260, 7300,
              9850, 9900, 9970, 10100, 10104, 10108, 10110, 10140, 10160)
CONTROLLER = "84573c6d222f78a493a9d55705831d33a97ad0ceac6892de015174cc8c5ad91c"


def read_pad():
    raw = (ROOT / "controller.txt").read_text(encoding="ascii")
    require(sha256(raw.encode("ascii")).hexdigest() == CONTROLLER, "Different controller input")
    count = 0
    for run in raw.split():
        token = re.fullmatch(r"([1-9][0-9]{0,4})(-|[LRUDSABY]+)", run)
        require(token is not None, "Invalid controller run")
        count += int(token[1])
    require(count == LENGTH, "Invalid controller length")
    return raw


def script(folder, mode):
    trace_open = """ local f=assert(io.open(out..'pad.tsv','w'))"""
    trace_frame = r"""   f:write(n,'\t',token=='-' and '' or token,'\n')
   if n%100==0 then hashes:flush();f:flush() end
   if n>=4875 then
    dump(n,'WRAM',8192)
    dump(n,'OAM',544)
    dump(n,'CGRAM',512)
    if n%20==0 or n>=5525 and n<=5535 or n>=5848 and n<=5890 or n>=9340 and n%5==0 then
     dump(n,'VRAM',65536)
    end
   end"""
    return ppu.controller_script(folder, mode, "X2", LENGTH, read_pad(), trace_open, trace_frame)


def capture(folder, emulator, rom, firmware, mode, timeout=10800):
    folder = private(folder)
    check_inputs("X2", rom, firmware)
    require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Choose a new private directory and a BizHawk 2.11 Linux installation")
    audit.capture(folder, emulator, None, rom, firmware, "X2", "normal", timeout,
                  script_text=script(folder, mode), x11_shm=False)
    return audit.playback_checks(folder, mode, "X2")



def validate_capture(folder, mode):
    check_inputs("X2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
    require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode),
            f"Unexpected controller or observer in {mode}")
    return audit.playback_checks(folder, mode, "X2")


def pad_lines(runs):
    n = 0
    for word in runs.split():
        size, token = re.fullmatch(r"(\d+)(-|[LRUDSABY]+)", word).groups()
        buttons = "" if token == "-" else token
        for _ in range(int(size)):
            n += 1
            yield f"{n}\t{buttons}\n"


def compare_frames(normal, paused, n, runs):
    require(normal != paused and n > 0, "Need two different runs")
    domains = {key: sha256() for key in ppu.DOMAINS}
    images, pads, low = sha256(), sha256(), sha256()
    samples = {}
    for folder in (normal, paused):
        require(sum(1 for _ in folder.glob("*.png")) == n, "Unexpected image count")
    a, b = (ppu.read_csv(folder/"domains.csv", ppu.DOMAINS, n, hashes=True) for folder in (normal, paused))
    with (normal/"pad.tsv").open(encoding="ascii") as left, (paused/"pad.tsv").open(encoding="ascii") as right:
        rows = zip(a, b, left, right, pad_lines(runs), strict=True)
        for frame, (da, db, ka, kb, expected) in enumerate(rows, 1):
            require(ka == kb == expected, f"Controller mismatch at {frame}")
            pads.update(expected.encode("ascii"))
            rgba = ppu.check_frame(normal, paused, frame, da, db, domains, images)
            if frame in COMPOSITES:
                samples[str(frame)] = sha256(rgba).hexdigest()
            if frame >= 4875:
                vram = (frame % 20 == 0 or 5525 <= frame <= 5535 or 5848 <= frame <= 5890
                        or frame >= 9340 and frame % 5 == 0)
                ppu.check_samples(normal, paused, frame, da, vram=vram)
                low.update((normal/f"{frame}-WRAM.bin").read_bytes())
    return dict(frames=n, rgba=images.hexdigest(), pad=pads.hexdigest(), lowWram=low.hexdigest(),
                domains={key: value.hexdigest() for key, value in domains.items()}, samples=samples)


def arm_order(folder, scroll):
    """Frame 5889. Prove which part wins when two opaque OBJ1 pixels disagree."""
    vram, oam, colors = [(folder/f"5889-{key}.bin").read_bytes() for key in ("VRAM", "OAM", "CGRAM")]
    x1, y1, x2, y2 = scroll
    cutoff = ppu.object_cutoffs(oam)
    winners = ppu.visible_objects(vram, oam, colors)

    def group(start, count, palette):
        result = {}
        for slot in range(start, start+count):
            for point, value in ppu.object_colors(vram, oam, colors, [slot], 1, palette).items():
                if point[0] < cutoff.get((slot, point[1]), 256):
                    result.setdefault(point, value)
        return result

    def overlap(first, after):
        different = visible = 0
        for point in groups[first].keys() & groups[after].keys():
            if groups[first][point] == groups[after][point]:
                continue
            different += 1
            obj = winners[point]
            if obj[2] < first:
                continue  # another, earlier object masks both groups
            x, y = point
            src, value = ppu.visible_source(ppu.stage_cell(vram, 1, x+x1, y+1+y1),
                                            ppu.stage_cell(vram, 2, x+x2, y+1+y2), obj, mode=2)
            if src == "OBJ1":
                require(value == groups[first][point] and obj[2] < first + parts[first][0],
                        f"Later part won at {point}")
                visible += 1
        require(visible > 0, f"No visible overlap between slots {first} and {after}")
        return dict(first=first, after=after, different=different, visible=visible)

    # Slot 100 is the other pin and uses OBJ2. Verify the map and the
    # complete OAM result against the actual framebuffer in verify_stage_frame.
    parts = {96: (4, 5), 101: (1, 4), 102: (9, 4), 111: (4, 5), 119: (9, 4)}
    groups = {start: group(start, *pair) for start, pair in parts.items()}
    return dict(handWrist=overlap(96, 102), pinShoulder=overlap(101, 119), wristJoint=overlap(102, 111))


def read(folder, n):
    return (folder/f"{n}-WRAM.bin").read_bytes()


def gate(folder, start):
    """Observe the hatch release, independent loader, head, eye, and input release."""
    marks = {}
    for frame in range(start, start + 900):
        ram = read(folder, frame)
        state, action = ram[0xD19:0xD1B]
        player = u16(ram, 0x9DA)
        if state == 2 and ram[0x40] == 1:
            marks.setdefault("load", frame)
        if player == 0x021E:
            marks.setdefault("fall", frame)
        if "fall" in marks and ram[0x40] == 0:
            marks.setdefault("ready", frame)
        if state in (4, 6, 8):
            marks.setdefault({4: "wait", 6: "allocate", 8: "link"}[state], frame)
        if player == 0x041E:
            marks.setdefault("standing", frame)
        if state != 10:
            continue
        marks.setdefault("assembled", frame)
        if ram[0xDAA] == 4:
            marks.setdefault("headFront", frame)
        if ram[0xD3F] & 127 == 32:
            marks.setdefault("meter", frame)
        if action == 4:
            marks.setdefault("walk", frame)
            if ram[0x9DA] != 0x1E:
                marks["input"] = frame
                break
    keys = ("load", "fall", "ready", "wait", "standing", "allocate", "link", "assembled",
            "headFront", "meter", "walk", "input")
    require(tuple(marks) == keys, f"Out-of-order room transition after {start}")
    marks["land"] = marks["standing"] - 1
    before, land, after = [read(folder, marks["land"] + step) for step in (-1, 0, 1)]
    # With subpixel descent the last airborne and first grounded integer Y can coincide.
    require(before[0xA06] == 0 and land[0xA06] == after[0xA06] == 0x3B
            and land[0x9DF:0x9E2] == after[0x9DF:0x9E2], "Unconfirmed touchdown")
    marks["floorY256"] = u16(land, 0x9E0)*256 + land[0x9DF]
    require(marks["ready"] + 1 == marks["wait"] and marks["wait"] + 33 == marks["allocate"]
            and marks["allocate"] + 2 == marks["assembled"] and marks["walk"] + 1 == marks["input"],
            "Different allocation or release boundary")
    return marks


def submission(ram):
    """Scan the X2 head, four linked actors and small slots in submission order."""
    result = []
    for start, stop, step, id_ in ((0xD98, 0xDD8, 64, 14), (0xED8, 0xFD8, 64, 15), (0x1818, 0x1C18, 32, 1)):
        for slot in range(start, stop, step):
            eye = step == 32 and ram[slot+10] == 0x1D and ram[slot+1] == 2
            if ram[slot] and (ram[slot+10] == id_ or eye):
                result.append([slot, ram[slot+0x12], ram[slot+0x11]])
    return result


def debris(folder, frame):
    """Record the admitted links and initial flight in the engine's 8.8 position units."""
    ram = read(folder, frame)
    left, top = u16(ram, 0x1E5D), u16(ram, 0x1E60)
    rows = submission(ram)[1:]  # the head is separate
    records = []
    for slot, _, _ in rows:
        velocity = [u16(ram, slot+i) for i in (0x1A, 0x1C, 0x1E)]
        records.append(dict(slot=slot, pose=ram[slot+23] & 127, speed=velocity[:2], gravity=velocity[2],
                            x256=(u16(ram, slot+5)-left)*256+ram[slot+4],
                            y256=(u16(ram, slot+8)-top)*256+ram[slot+7]))
    return records


def departure(folder, start):
    """Observe the actual HP writes, owner phases, and the stage-zero departure latch."""
    hp, phases, player, retired = [], [], [], []
    last = None
    for frame in range(start, LENGTH+1):
        ram = read(folder, frame)
        remaining = ram[0xDBF] & 127
        if not hp or hp[-1][1] != remaining:
            hp.append([frame, remaining])
        if ram[0xD19] != 0x0C:
            continue
        phase = ram[0xD1A]
        if not phases or phase != phases[-1][1]:
            phases.append([frame, phase])
        if phase in (10, 12, 14):
            slots = len(submission(ram))
            if slots != last:
                retired.append([frame, slots])
                last = slots
        require(ram[0x1FD4] == 1, "Missing victory bypass flag")
        if ram[0x1FD2] == 0:
            continue
        state = list(ram[0x9DA:0x9DC])
        if not player or player[-1][1:] != state:
            player.append([frame, *state])
        if ram[0xD2] == 10:
            break
        require(ram[0x1F36] == 1 and ram[0xD2] == 8, "Missing stage-clear signal")
    require(hp[0][1] == 32 and hp[-1][1] == 0 and hp[-1][0] + 1 == phases[0][0], "Missing last hit")
    require(player and ram[0xD2] == 10, "Missing stage exit")
    return dict(hp=hp, phases=phases, remaining=retired, exit=player)


def compare(normal, paused):
    roots = tuple(map(private, (normal, paused)))
    warnings = {m: validate_capture(f, m) for f, m in zip(roots, ppu.MODES, strict=True)}
    paired = compare_frames(*roots, LENGTH, read_pad())
    folder = roots[0]
    # The final joint appears on alternate fields. Reuse the intervening
    # VRAM sample only if it matches the live hash for that exact field.
    hashes = ppu.read_csv(folder/"domains.csv", ppu.DOMAINS, LENGTH, hashes=True)
    same = {n: (10105, row[1]) for n, row in enumerate(hashes, 1) if n in (10104, 10108)}
    planes = {str(i): ppu.verify_stage_frame(folder, i, mode=2, vram_sample=same.get(i)) for i in COMPOSITES}
    first, retry = gate(folder, 5180), gate(folder, 6640)
    tail = departure(folder, retry["input"])
    scatter = next(frame for frame, phase in tail["phases"] if phase == 10)
    frames = [visit[key] for visit in (first, retry) for key in ("walk", "input")]
    frames.extend((first["assembled"]+1, first["headFront"], 5888, scatter-1, scatter))
    return dict(game="X2", region="USA", revision=audit.REVISIONS["X2"], firmware=audit.CX4,
                emulator="BizHawk 2.11", core=audit.selected_core("X2"), speed=100, size=[256, 224],
                controller=CONTROLLER, paired=paired, warnings=warnings, planes=planes,
                order=arm_order(folder, planes["5889"]["scroll"]), first=first, retry=retry,
                fragments=debris(folder, scatter),
                submission={str(n): submission(read(folder, n)) for n in sorted(frames)}, defeat=tail)


if __name__ == "__main__":
    ppu.controller_main(__doc__, capture, compare, ROOT)
