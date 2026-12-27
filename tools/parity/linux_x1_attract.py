"""Measure the first X1 title demo at frame boundaries on Snes9x, without exporting inputs."""
import argparse
import csv
import json
from pathlib import Path

import linux_movie_audit as audit
import linux_x3_attract as title
from linux_movie_audit import require
from linux_probe_series import private

BYTES = dict(task=0x30, loader=0x40, map=0x50, light=0x70, level=0xB3, family=0x38,
             index=0x39, init=0x3A, phase=0x3B, sub=0x3C, video=0xB9B, logic=0xB9C,
             stage=0x1F7A, cp=0x1F81, skip=0x1F82, player=0xBA8, action=0xBAA, step=0xBAB,
             hp=0xBCF, state=0x18400, counter=0x18401, gate=0x1F24, result=0x1F23,
             exit=0x1F0B, passFlag=0x1E08, oldStage=0x1840B, oldCp=0x1840C, savedClock=0x1840A,
             selector=0xFFC6, trial=0xFFC7, ext80=0x1F80, guard=0x1F9A, flags=0xBB6, facing=0xBB9,
             hud=0x1F11, hudNext=0x1F12, faceMask=0xC11, status=0xBA9, readerMode=0x1F26)
WORDS = dict(x=0xBAD, y=0xBB0, seed=0xBA6, buttons=0xBDE, before=0xBE0, rise=0xBE2,
             cursor=0x18408, oldSeed=0x18402, savedY=0xD7, left=0x1E4D, top=0x1E50,
             previousTop=0x1E6C, vx=0xBC2, vy=0xBC4, remaining=0x1840D, task60=0x60, task70=0x70, scrollX=0xB4)
DEMO = title.Window((), BYTES, WORDS, 36000, 40, game="X1")
LUA = r"""
local out=[[@ROOT@/]]
local STEP=@STEP@
local function main()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 assert(client.getversion()=="2.11" and _VERSION=="Lua 5.4")
 assert(gameinfo.getromhash():upper()=="@SHA@" and cfg.PreferredCores["SNES"]=="Snes9x")
 assert(emu.getsystemid()=="SNES" and not movie.isloaded() and emu.framecount()==0)
 assert(memory.getmemorydomainsize("WRAM")==131072 and memory.getmemorydomainsize("VRAM")==65536)
 local bytes={@BYTE@}
 local words={@WORD@}
 local states=assert(io.open(out.."states.csv","w"))
 local memorylog=assert(io.open(out.."domains.csv","w"))
 local progress=assert(io.open(out.."progress.csv","w"))
 states:write("@HEADER@\n")
 memorylog:write("frame,WRAM,VRAM\n")
 progress:write("frame,family,index,init,phase,stage,cp,state,counter,cursor,logic\n")
 local started,active,last=false,false,0
 local function b(a)return memory.read_u8(a,"WRAM")end
 local function w(a)return memory.read_u16_le(a,"WRAM")end
 if not STEP then client.unpause() end
 for i=1,@LIMIT@ do
  while emu.framecount()<i do
   if client.ispaused() then client.unpause() end
   emu.yield()
  end
  if STEP then client.pause() end
  assert(emu.framecount()==i and not client.isturbo() and not client.isseeking() and client.ispaused()==STEP)
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.SpeedPercent==100 and cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping)
  local family,index,stage,state=b(0x38),b(0x39),b(0x1F7A),b(0x18400)
  if i%30==0 or started or stage==3 then
   progress:write(table.concat({i,family,index,b(0x3A),b(0x3B),stage,b(0x1F81),state,b(0x18401),w(0x18408),b(0xB9C)},","),"\n")
   progress:flush()
  end
  if family==0 and index==6 and stage==3 then started=true end
  if started then
   local r={i,"end"}
   for _,a in ipairs(bytes)do r[#r+1]=b(a)end
   for _,a in ipairs(words)do r[#r+1]=w(a)end
   states:write(table.concat(r,","),"\n")
   memorylog:write(table.concat({i,memory.hash_region(0,131072,"WRAM"),memory.hash_region(0,65536,"VRAM")},","),"\n")
   client.screenshot(out.."native-"..i..".png")
   states:flush()
   memorylog:flush()
   if state==2 then active=true end
   if active and last==0 and (index~=6 or family~=0) then last=i+@POST@ end
  end
  if i==last then break end
 end
 client.pause()
 progress:close()
 states:close()
 memorylog:close()
 assert(active and last==emu.framecount(),"No title exit")
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""


def render(folder, mode, window=DEMO):
    folder = private(folder)
    require(mode in title.MODES and not any(c in str(folder) for c in ("\n", "\r", "]]", "@")), "Unsafe run path")
    code = LUA
    values = dict(ROOT=str(folder), STEP="true" if mode == "paused" else "false",
                  SHA=audit.REVISIONS["X1"].upper(), BYTE=",".join(map(str, window.bytes.values())),
                  WORD=",".join(map(str, window.words.values())),
                  HEADER=",".join(("frame", "site", *window.bytes, *window.words)),
                  LIMIT=str(window.limit), POST=str(window.post))
    for k, v in values.items():
        code = code.replace("@"+k+"@", v)
    return code


def read_states(path, window=DEMO):
    """Snes9x has no usable instruction callback here. Require a dense end-of-frame series."""
    require(window.game == "X1" and not window.sites, "Expected X1 end-of-frame samples")
    result = []
    header = ["frame", "site", *window.bytes, *window.words]
    with path.open(encoding="ascii", newline="") as stream:
        rows = csv.reader(stream)
        require(next(rows, None) == header, "Wrong X1 header")
        for row in rows:
            require(len(row) == len(header) and row[1] == "end", "Unexpected callback or truncated X1 sample")
            r = dict(zip(header, (v if i == 1 else int(v) for i, v in enumerate(row)), strict=True))
            require(0 < r["frame"] <= window.limit and
                    (not result or r["frame"] == result[-1]["frame"]+1), "Missing or repeated X1 frame")
            require(all(0 <= r[k] < 256 for k in window.bytes) and all(0 <= r[k] < 65536 for k in window.words),
                    "Out-of-range X1 field")
            result.append(r)
    require(result and (result[0]["family"], result[0]["index"], result[0]["stage"]) == (0, 6, 3),
            "Missing first demonstration")
    return result


def progression(previous, current):
    """Infer a tick from duration and cursor. A reloaded duration can equal its predecessor."""
    keys = ("counter", "cursor")
    changed = any(previous[k] != current[k] for k in keys)
    delta = (current["logic"]-previous["logic"]) & 255
    require(delta == int(changed), f"Changed inferred input clock at {current['frame']}")
    return changed


def compare_inputs(states, image):
    import native_attract_inputs as native
    report = native.catalogue("X1", image)
    profile = native.PROFILES["X1"]
    cpu = native.load(image, report, 0)
    calls = 0
    gaps = []
    from test_x1_attract_edges import rapid_trace
    rapid = {r["frame"]: r for r in rapid_trace(image)}
    require(list(rapid) == list(range(12184, 12386)), "Missing Fire Wave replay")
    pulses = []
    reloads = 0
    start = stop = None
    keys = ("state", "counter", "cursor", "logic", "stage", "oldSeed", "buttons", "before", "rise")
    for prev, r in zip(states, states[1:]):
        if start is None:
            if r["state"] != 2:
                continue
            require(prev["state"] == 0 and prev["phase"] == 2 and r["frame"] == 8668, "Different setup")
            start = r["frame"]
            cpu.put(profile.clock, (prev["logic"]+1) & 255)
            cpu.put(profile.random, prev["seed"], 2)
        elif not progression(prev, r):
            gaps.append(r["frame"])
            require(all(prev[k] == r[k] for k in keys), "Reader fields changed during a hold")
            continue
        else:
            reloads += prev["counter"] == r["counter"]
            cpu.put(profile.clock, (cpu.byte(profile.clock)+1) & 255)
        cpu.run(profile.entry)
        calls += 1
        actual = (cpu.byte(0x7F8400), cpu.byte(0x7F8401), cpu.word(0x7F8408), cpu.byte(profile.clock),
                  cpu.byte(profile.stage), cpu.word(0x7F8402),
                  *native.controller(cpu, profile))
        if calls == 1:
            require(r["cp"] == cpu.byte(profile.checkpoint) == 0, "Unexpected initial X1 checkpoint")
        # $80:E2D2 produces the raw edge. Later $81:9FD7 can set it again
        # for Fire Wave, so compare the raw input before comparing the frame.
        if extra := rapid.get(r["frame"]):
            require(extra["raw"] == actual[-1] and
                    extra["rise"] == (extra["raw"] | (0x4000 if extra["issue"] else 0)),
                    f"Changed Fire Wave ordering at {r['frame']}")
            if extra["raw"] != extra["rise"]:
                pulses.append(r["frame"])
            actual = (*actual[:-1], extra["rise"])
        for k, value in zip(keys, actual, strict=True):
            require(r[k] == value, f"Different {k} at frame {r['frame']}, inferred call {calls}")
        if r["state"] == 4:
            stop = r["frame"]
            break
    require(stop is not None and calls == report["visits"] and stop+1-start == calls+len(gaps) and
            cpu.word(0x7F8408) == report["pairBytes"], "Incomplete X1 input sequence")
    require(pulses == list(range(12191, 12376, 2)), "Unexpected number or timing of added shot edges")
    return dict(first=start, last=stop, elapsed=stop+1-start, inferredCalls=calls, holds=gaps,
                equalDurations=reloads, endFields=len(keys)*calls, heldFields=len(keys)*len(gaps),
                firstAdded=pulses[0], lastAdded=pulses[-1], added=len(pulses))


def check_fields(row, sample, names):
    for k in names:
        require(row[k] == sample[k], f"Different {k} at {row['frame']}")
    return len(names)


def check_entry(rows, image):
    from test_x1_attract_edges import entrance_trace, first_hud, light_trace
    inherited = rows[8577]
    require((inherited["seed"], inherited["logic"], inherited["state"], inherited["counter"],
             inherited["oldSeed"], inherited["trial"]) == (21231, 97, 85, 85, 21845, 1),
            "Unexpected title residue")
    trace = entrance_trace(image, inherited["seed"], clock=inherited["logic"], fill=inherited["state"])
    trace["visible"] = first_hud(image, trace["firstBoundary"])
    checks = dict(copied=8577, reset=8604, loader=8658,
                  **{f"preload{i}": 8658+i for i in range(1, 9)}, armed=8667, visible=8668)
    common = ("index", "init", "phase", "sub", "stage", "cp", "skip", "loader", "map", "state",
              "oldStage", "oldCp", "savedClock", "trial", "remaining", "cursor", "savedY", "left", "top",
              "scrollX", "previousTop", "hud", "hudNext")
    measurements = 0
    for name, t in checks.items():
        fields = common
        if name != "copied":
            fields += ("player", "action", "x", "y", "vx", "vy", "hp", "facing", "status", "step")
        if name == "visible":
            fields += ("logic", "counter", "oldSeed", "buttons", "rise", "before", "seed")
        measurements += check_fields(rows[t], trace[name], fields)
    grants = light_trace(image, trace["armed"])
    require(len(grants) == 29 and rows[8666]["level"] == 128 and rows[8693]["level"] == 15 and
            rows[8695]["task70"] == 0, "Different light worker")
    for i, sample in enumerate(grants, 8667):
        check_fields(rows[i], sample, ("level", "task70"))
    return dict(start=checks["copied"], reset=checks["reset"], loader=checks["loader"], armed=checks["armed"],
                setupSamples=len(checks), setupFields=measurements, lightVisits=len(grants),
                lightFields=2*len(grants), lightEnd=8666+len(grants))


def check_exit(rows, image):
    from test_x1_attract_edges import finish_trace, fade_trace
    last = rows[18253]
    supplied = ("seed", "logic", "hp", "result", "level", "cp", "task60", "task70")
    require(tuple(last[k] for k in supplied) == (60292, 32, 31, 0, 15, 1, 0, 0), "Unexpected final inputs")
    trace = finish_trace(image, last["oldSeed"], last_seed=last["seed"], clock=last["logic"], hp=last["hp"],
                         result=last["result"], brightness=last["level"], cp=last["cp"],
                         task60=last["task60"], task70=last["task70"])
    fields = ("index", "init", "phase", "sub", "logic", "counter", "cursor", "state", "passFlag",
              "buttons", "before", "rise", "seed", "level")
    checks = (("terminal", 18254), ("leaving", 18255), ("exit", 18285))
    total = sum(check_fields(rows[t], trace[step], fields) for step, t in checks)
    require(trace["restored"]["seed"] == 21231 and
            [rows[i]["y"] for i in (18253, 18254, 18255)] == [2410, 2415, 2416],
            "Unexpected restoration or player movement")
    visits = fade_trace(image, trace["terminal"])
    require(len(visits) == 31 and (rows[18283]["level"], rows[18285]["level"], rows[18287]["index"]) ==
            (0, 128, 2), "Different title return")
    for i, sample in enumerate(visits, 18255):
        check_fields(rows[i], sample, ("level", "task"))
    return dict(terminalFields=total, restoredSeed=trace["restored"]["seed"], nextSeed=rows[18254]["seed"],
                fadeVisits=len(visits), fadeFields=2*len(visits), forcedBlank=18285, titleReturn=18287)


def check(run, image, folder):
    states = run["states"]
    rows = {r["frame"]: r for r in states}
    require(list(rows) == list(range(8577, 18296)), "Truncated demonstration")
    require(title.changes(states, "cp") == [[8577, 0], [14678, 1]] and
            title.changes(states, "state") == [[8577, 85], [8604, 0], [8668, 2], [18254, 4]] and
            title.changes(states, "stage") == [[8577, 3]], "Unexpected checkpoint or reader state")
    timeline = compare_inputs(states, image)
    # Keep only totals and the longest hold. No controller words or frame stream leave the private tree.
    missing = timeline.pop("holds")
    runs = []
    for frame in missing:
        if runs and frame == runs[-1][1]+1:
            runs[-1][1] = frame
        else:
            runs.append([frame, frame])
    require((timeline["last"], len(missing), timeline["inferredCalls"], timeline["equalDurations"]) ==
            (18254, 611, 8976, 64), "Unexpected reader progression")
    return dict(**check_entry(rows, image), **timeline, holds=len(missing), holdRuns=len(runs),
                longestHold=max(runs, key=lambda r: r[1]-r[0]), **check_exit(rows, image))


def verify(output, marker):
    import linux_x1_attract_marker as detail
    session = []
    output, marker = private(output), private(marker)
    require(output != marker, "Use separate observation directories")

    def run(base, window, script, compare):
        def attach(sample, image, folder):
            at = zip(sample["frames"], sample["states"], sample["memory"], sample["visual"], strict=True)
            session.append((window, {i: (state, memory, visual) for i, state, memory, visual in at}))
            return compare(sample, image, folder)
        return title.verify_window(base, window, attach, script=script, decode=read_states)

    playback = run(output, DEMO, render, check)
    extra = run(marker, detail.WINDOW, detail.render, detail.check)
    for field in ("romSha1", "cx4Sha1", "core", "coreFileSha256", "emuHawkSha256", "modes", "domains"):
        require(playback[field] == extra[field], "Different playback or core")
    overlap = title.common_frames(*session)
    require(overlap["frames"] == extra["frames"] == 2641 and playback["added"] == extra["fire"]["extra"],
            "Incomplete overlap or extra input count")
    return dict(frames=playback["frames"], pairs=playback["frames"]+extra["frames"],
                overlap=overlap, playback=playback, detail=extra)



def describe(data):
    sequence = data["playback"]
    extra = data["detail"]
    fire, marker = extra["fire"], extra["checkpoint"]
    require((data["frames"], data["pairs"], sequence["inferredCalls"], sequence["holds"],
             sequence["holdRuns"], sequence["longestHold"], fire["extra"], marker["checkpointFrame"]) ==
            (9719, 12360, 8976, 611, 399, [16514, 16549], 93, 14678), "Review the X1 demo receipt")
    warnings = [v for part in (sequence, extra) for v in part["warnings"].values()]
    return f"""# X1 from title copy to the next title task

The first demonstration plays stage 03 on the project's USA revision.
The reader advances on **{sequence['inferredCalls']:,} of {sequence['elapsed']:,} active video frames**.
Snes9x exposes WRAM and VRAM at the end of each frame here. An execution
callback pilot gave no instruction visits. Reader counts here are
inferred from state, cursor, remaining time and logic clock. They are
less direct than the bus observations in [X2](x2-playback.md) and
[X3](exit.md).

## Separate the clocks

| Video frame | Observation |
| --- | --- |
| 8577 | First sample with index six, stage three and the copied header. The reader state still holds $55 |
| 8604 | Reader state cleared. The duration and saved seed still hold the old values |
| 8658–8666 | Loader endpoint followed by eight camera steps |
| 8667 | The $70 worker has already run. Brightness at $B3 is two |
| 8668 | First accepted input. The life display has converted $A0 to 32 HP |
| 8693, 8695 | Brightness reaches 15, then the light worker retires |
| 12191–12375 | Fire Wave adds 93 rising edges after the reader |
| 14678 | Second approach advances the checkpoint from zero to one |
| 16514–16549 | Longest stretch with unchanged reader fields, 36 frames |
| 18254 | State four, cursor 1818, clock 33 and all input words clear |
| 18255 | Phase zero and clock 34. The first brightness decrease leaves 14 |
| 18283, 18285, 18287 | Zero, then forced blank, then title index two |

The byte at `$B3` controls display brightness. The word at `$B4`
holds the horizontal BG1 scroll, still 1922 at the end. Separate the
[slot installer and shadows](../native-code/x1/x1-shared-80891b.md)
from the worker's first chance to run. The
[CPU test](../../../tools/parity/test_x1_attract_edges.py) compares
{sequence['setupFields']} fields across {sequence['setupSamples']} setup points, then
{sequence['lightFields']} values across {sequence['lightVisits']} light visits. Its inputs include
seed $52EF, logic clock 97 and a residue of $55. It supplies the loader
completions. At `$81:8246` it stops before the device access. A separate
orientation store and HUD pass produce the first displayed state.

After setup, a new cursor or a changed countdown agrees with a one-step
logic clock advance. The cursor catches {sequence['equalDurations']} changes with equal durations.
The {sequence['holds']} holds form {sequence['holdRuns']} runs. All nine tracked fields agree for
each inferred visit and each hold, including the adjustments below.
Within-frame writes are predictions from the CPU tests. End-of-frame
agreement alone cannot exclude an unobserved intermediate change.

## One held button and two independent counters

Run the [reader](../native-code/x1/x1-shared-80e3df.md), then the
[Fire Wave repeat logic](../native-code/x1/x1-shared-819fd7.md), then
charge, then a separate post-contact health pickup. The test supplies
weapon eight, 30 HP, action four at the pickup and the starting reader
position. `$81:9FF7` sets bit six of the high edge byte on every other
visit from 12191 through 12375. The charge state reaches three at 12218,
two at 12297 and one at 12375. The pickup keeps `$1F18` active from
12275 through 12283. HP rises at 12279 and 12283. The nine held charge
updates leave repetition active. Removing that hold moves the last
charge change to {fire['noRecoveryEnd']} and yields {fire['noRecoveryPulses']} extra edges.
The {fire['fields']:,} checks on {fire['visits']} consecutive frames agree. Either pickup
size reaches the cap here, so these values do not identify its size.

## A checkpoint can leave and return

[Event 152](../native-code/x1/x1-event-0b.md) at `$85:8E9F` is type
two, ID $0B, parameter one, at (8016, 1392). It claims `$FCFA` and
uses `$1D28` on both approaches. The first admission is frame 13716,
with the mode set one frame later. The retreat to camera X 7695 at
14007 releases it without saving. Re-entry at 14602 arms it again at
14603. The checkpoint changes as player X moves from 8014 to 8018.
The equality case at 8016 is a separate CPU test. The two intervals
occupy {marker['reservedFrames']} frames. Supplying sampled camera and player positions,
with two earlier events taking the first two slots, gives {marker['fields']} matching
fields at {marker['samples']} boundaries.

## Ending seed and fade

The [last input](../native-code/x1/x1-shared-809126.md) starts at
clock 32 with 31 HP and seed `${60292:04X}`. The CPU reader restores
`${sequence['restoredSeed']:04X}`. After `$84:9086` the value is already `${sequence['nextSeed']:04X}`,
which is the seed observed at frame end. The release test supplies
the last state, runs a separate interrupt prefix for `$1E08` and
omits gameplay and camera callbacks. It checks {sequence['terminalFields']} fields at three
points and {sequence['fadeFields']} more over {sequence['fadeVisits']} scheduler visits. The changes of
player Y from 2410 to 2415 and 2416 are recorded separately.

## Reproduction

BizHawk 2.11 for Linux, Snes9x, Lua 5.4 and a separate Xvfb display per
process with MIT-SHM disabled. Audio was muted, speed 100% and frame
skip zero. Each of the two windows ran once continuously and once with
a pause at each frame. The {data['pairs']:,} pairs agree on the selected fields,
WRAM and VRAM hashes, PNG bytes and decoded RGBA pixels. Of these,
{data['overlap']['frames']:,} overlap and also agree across windows. The four processes
reported {sum(v['x11BadMatch'] for v in warnings)} X11 BadMatch warnings in total and
{sum(v['waterboxHashMismatch'] for v in warnings)} Waterbox hash warnings. This
uses a cold boot. No Rev 1 recording or full XSharp scene was used.

Use Python with Pillow and two new directories outside Git. Omit
`--capture` to check existing results. Use `--write` to regenerate
the [aggregate](x1-playback.json) and this guide. Set `XSHARP_TEST_X1_TITLE_PAIR`
and `XSHARP_TEST_X1_MARKER_PAIR` to run the optional private regression.

```sh
p=tools/parity/linux_x1_attract.py
python -B "$p" --output "$MAIN" --marker "$DETAIL" --capture --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X1"
python -B "$p" --output "$MAIN" --marker "$DETAIL"
```

Keep the cartridge, raw logs and all images private.
"""


def main():
    import linux_x1_attract_marker as detail
    parser = argparse.ArgumentParser(description=__doc__)
    for k in ("output", "marker"):
        parser.add_argument("--"+k, required=True, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--timeout", type=int, default=4200)
    args = parser.parse_args()
    output, marker = private(args.output), private(args.marker)
    if args.capture:
        if not (args.emulator and args.rom):
            parser.error("Provide --emulator and --rom")
        require(output != marker and not output.exists() and not marker.exists(), "Use new private directories")
        for base, window, script in ((output, DEMO, render), (marker, detail.WINDOW, detail.render)):
            title.capture(base, args.emulator, args.rom, None, args.timeout, window=window, script=script)
    data = verify(output, marker)
    for name, value in (("x1-playback.md", describe(data)), ("x1-playback.json", json.dumps(data, indent=2)+"\n")):
        path = title.DEST/name
        if args.write:
            path.write_text(value, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == value, f"Changed {name}")
    print(f"Verified {data['pairs']} pairs over {data['frames']} distinct frames")


if __name__ == "__main__":
    main()
