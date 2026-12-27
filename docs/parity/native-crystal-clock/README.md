# X2 · Crystal Hunter release, slowdown and the last scanline

## Release clock

Take release as t0. Each later t is one opportunity to enter gameplay at
`$00:98D6`, including the skipped opportunities. Count admissions from t0.
The [stage test](../../../tools/parity/test_x2_crystal_clock.py) starts at
stage 12 checkpoint 0 on X2 USA. It uses the completed map and task stubs
from [the rematch route](../../../tools/parity/test_x2_crab_rematch.py),
adding arms bit 1 at `$1FD0` before level load. From the first `$D2=4` pass
numbered zero, press `$0010` on 40, hold `$4000` on 50–190, and give zero on
all other passes through 854. Release on 191 at (128,943) with camera (0,768)
follows an ordinary shot and the charge particle. Counter 140, phase 8
produce weapon ID `$10` in `$10D8`. No weapon slot, timer or camera is supplied.

The [actor](../native-code/x2/x2-pool-f90d-10.md) sets bit 7 and phase 6
at `$01:9CEE` and returns. The first build starts one visit later. The early
primary scan sees the old `$1F25`. The reread at `$00:CEBD` and the later
camera check already see the changed value at both t1 and t180.
The short replay used here runs the same gate and primary and secondary
passes with a prepared ID. The stage test checks all ten columns against it.

| Route | First lock | Slow armed | First skip | Cleanup pending | Retired | Admissions through t663 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 65C816 | 1 | 180 | 181 | 660 | 662 | 423 |
| Same update | 0 | 179 | 180 | 659 | 661 | 423 |
| Deferred control | 1 | 180 | 181 | 660 | 662 | 423 |

The managed fixture uses the X2 departure test host with equipped arms,
Crystal Hunter already selected and SHOT already down. Preloading two SHOT
samples before 141 weapon-input calls isolates charged release from the
ordinary shot. Both sides reach charge 140 and phase 8. The comparison starts
with the release call. The managed trial uses the production gate, increments
the frame counter only on admissions and calls `DispatchRemainingActors` with
no other actors. Its late-spawn pass initializes the effect. Further admitted
updates run that entity's PreThink, DoFrame and PostThink. This excludes the
rest of player movement, other actors, weapon costs, presentation and pauses.

`X2CrystalHunterTimeEffect.OnSpawn` begins the controller and calls Step.
On t0 the CPU has 0 active transition ticks stored
and the managed effect has 179. The same-update trial
differs in 662 of 664 rows and in
482 admission decisions. Both clocks include a
skip between entering cleanup and actually retiring the actor. The control
defers only the managed late-spawn pass from t0 to t1. It differs in
0 rows. This isolates a scheduling boundary. It does
not establish how moving an entire dispatcher would affect other entities.

## Buffer check independent of release timing

Start at build one on both sides. Compare 180 builds at each fixed Y.
The [existing BSNESv115+ capture](../x2-crystal-hunter/native-warp.json)
uses Y=784. The CPU test rechecks the complete hashes of both buffers,
clocks, hold flags, header and prepared table at that anchor. At Y=768,
the full pad route checks both CPU buffers against the shorter test.
Each prefix check covers both buffers through row 222 inclusive. The
remaining words at row 223 are compared separately, including the stale
buffer. The newly built buffer is first on post-build parity 1.

| Camera Y | Prefix differences | Builds with any difference | New row 223 differences | First build / CPU / managed |
| --- | ---: | ---: | ---: | --- |
| 768 | 0 | 52 | 45 | 66 / 1015 / 759 |
| 784 | 0 | 0 | 0 | none |

On build 65 at Y=768, the first buffer ends with words `$02F7 $0300 $0300`.
On build 66 the CPU copies all 448 bytes to the second, then
`$01:9DD0` starts the 220-byte backward move at `$7F:C9FA` to `$7F:C9FE`.
The last low byte becomes `$F7` and `$7F:C9FF` keeps `$03`. The managed
lower-half Array.Copy takes both bytes of row 221. The first buffer uses
the corresponding backward move at `$01:9D84`. Build 180 clears the channel
enable. These results concern prepared WRAM. HDMA timing and any visible
difference on the last line remain open.

## Reproduction

Set `XSHARP_TEST_ROM_X2` to the matching image. Run
`python -B tools/parity/native_crystal_clock.py` to verify the saved rows or
append `--compare-managed` for fresh measurements in the isolated .NET fixture.
The first CSV field is the case. Clock fields are `t admitted advances present transition slow gate cleanup playerFree cameraFree`.
Present includes pending spawn and ends on the removal request. Timers are
zero outside their phases. The last two fields compare permissions after
dispatch, using clear `$0A46` and `$1F2B` against `CrystalHunterAllowsUpdate`.
The historical capture's `playerLock` names the longer-lived `$0A55`.
Warp fields are `build remaining parity pulse spread first223 second223` followed by the SHA-256 digest of rows
0–222 of the first buffer then the second, parsed as eight little-endian
signed 32-bit integers. Buffer words are little-endian.
