# X2 CF-0 object loading during the locked fall

Both entries use the [same player and owner order](x2-mechaniloid.md).
The ordinary steady stage client rejected the first live decoder at
$0090 and the charged retry at its player check. The locked-fall client
accepts an existing gameplay clock and its active object task. It runs
the owner once after each admitted player visit, before the camera,
palette actors, event triggers, sprite service and the two graphics
slots. A retained display signal resumes without another interrupt.
The client refuses unrelated live actors instead of assigning them zero
cost.

## What was measured

BizHawk 2.11 on Linux ran the existing controller-only route from reset
with BSNESv115+, sound off from launch, 100% clock throttle, no
frameskip and 256 × 224 output (8:7). Through 6,920 fields, the five
domain hashes matched the independent normal run. All 165 samples in
the two observation windows matched its low 8 KiB of WRAM. Each
complete WRAM sample also matched its full-domain hash. There were two
X11 BadMatch messages and no Waterbox hash warning. No new image
comparison was used.

The managed test takes the setup state during the control-port wait.
The graphics task is already requested, with slot zero running and
the 96-byte tile queue left by the preceding dispatch. Align once on
return to $00:B1A8. The palette command, remaining enemy slots, late
contact, camera, live small actors, sprite preparation and task scan
all precede the first $00:812B. The next visits use the pad alone. The owner is the live CF-0 controller attached to the
same loader. The test restores a named in-memory snapshot at +36 on
both runs, with the player and interrupted decoder still active. It
never applies another measured clock or actor state.

| Observation | First entry | Checkpoint return |
| --- | ---: | ---: |
| Setup observation during the hold | 5391 | 6837 |
| Palette service at $B1A8 | 5418 | 6863 |
| First field at $812B | 5418 | 6864 |
| Scanline and horizontal master clocks | 89, 836 | 237, 854 |
| First falling visit, zero relative to this table | 5419 | 6865 |
| Checked owner visits, including the next wait step | 48 | 49 |
| Returns through $00:819D including the initial decoder | 36 | 37 |
| Output still owed after suspension at +35 | 614 | 943 |
| Output still owed after suspension at +36 | 278 | 582 |
| Output still owed after service at +37 | 0 | 312 |
| Seven uploads of resource 5 | +38…+44 | +39…+45 |
| Slot one releases | +45 | +46 |
| Owner enters mode 4 with 33 visits left | +46 | +47 |
| Next owner visit with 32 left | +47 | +48 |

On the first run sprite preparation finishes before the display edge.
On the return a blocked interrupt reaches $7E:2000 at master cycle
2,452,552,514 between $D36D and the slot-one dispatch. The handler
takes 5,444 clocks and leaves the queues intact. The decoder then
reaches the next normal interrupt at 2,452,909,870. The earlier caller
rejected those two interrupts in one pass. The current caller discards
the intervening pad without drawing RNG or visiting an actor, then uses
the new pending signal without waiting through a third interrupt.
A single blocked interrupt, without a subsequent decoder post, still
returns to the ordinary wait.

At +37 on the return the display sample reports 315 bytes. The
processor continues until the interrupt enters $7E:2000 with 314.
The next decoder poll yields at $00:819D with 312. These readings
describe three different moments of the same visit. The return takes
24 intrinsic master clocks and can also cross refresh. The first
entry completes the decoder at +37, so slot one can submit its first
32 units on the following visit. Both sequences finish with the same
half batch, a yield, then an owner poll.

The comparisons include the seven arrivals at $CE75, $CF26, $CF2F,
$CF49, $DC50, $D25A and $812B on each gameplay visit, interrupt and
decoder returns, player dispatch state and stored velocity, mapped
controls, low health, the charge particle, foreground and background
scroll, seed, active camera and palette triggers, palette tasks, tile
requests, graphics units outside the suspended decoder, and owner
admission and wait. Slot one can still post a palette after the HUD
and before $812B. The two observations stay separate.

## Controlled variations

Only the two unmodified rows above are source captures. Four managed
controls exchange the initial Y and previous integer Y or exchange
the pose, buster, particle and held input as a group. Other initial
conditions, including the CPU phase, stay with the original route.
These controls start later, at $812B, to hold each pre-fall dispatch
constant while exchanging state.

| Route | Exchanged group | Bytes owed after +37 | Admission |
| --- | --- | ---: | ---: |
| First | Height | 36 | +47 |
| Return | Height | 170 | +47 |
| First | Charge and pose | 159 | +47 |
| Return | Charge and pose | 0 | +45 |

All six controls request 1,600 tile queue bytes over +21…+36. Their
timing relative to the transfer, the charge work and the starting
processor phase matter. A retry flag or a count of palette changes
would not predict these outcomes.

## Repeating the check

Run these commands with the local X2 USA image and a private output
directory outside Git. The script looks for CX4 in the active
installation first. A private fallback may be supplied with
`--firmware`. The optional `--compare` directory is the existing
normal graphical run from `linux_x2_mechaniloid.py`.

```sh
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_INTERRUPTS" \
    --capture --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X2" --compare "$CF0_NORMAL"
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_INTERRUPTS"
dotnet test XSharp.Tests --filter 'FullyQualifiedName~X2MechaniloidTracksTheDecoderThroughBothLockedFalls|FullyQualifiedName~X2LockedFallTests'
```

## Still open

A [separate comparison](x2-mechaniloid-ports.md) now covers the
earlier hold from the hatch request through the same two falls. Its
control comparisons still come from the separate private replay.
The managed test uses a clear tile probe for the unobstructed fall and the
resident sprite command path. It does not reconstruct the full
prehistory, prove complete PPU state or replay every actor through
the whole introduction. The default host without a running graphics
task still uses preloaded art. This evidence does not qualify a movie
for the verified registry.
