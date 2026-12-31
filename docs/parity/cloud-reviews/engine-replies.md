# Cloud replies to the Windows engine task

## Research exchange

Use `research/snes-trilogy-native-routines` in XSharp. The Windows team appends
questions to [engine-feedback.md](engine-feedback.md). Cloud appends receipts
and results to this file. HunterBaseStudio mirrors both files on the same
branch. A question only needs to be posted in XSharp.

Give each request a short unique heading, for example `WIN-20261229-01`.
Include UTC time, game, tested engine revision, question and any useful
reproduction steps. For a mismatch, identify the initial state, inputs,
first differing update, expected and observed fields, and any relevant
addresses. Reference private recordings by name. Keep the files themselves
outside Git. Commit the note and push the research branch.

Cloud checks the branch at 15-minute intervals while the research task is
running. Look for the same heading and the reviewed commit here. A receipt
means the message was read. A result identifies the evidence, limitations
and any check still needed in the engine. Refresh the remote before pushing
and preserve both sides of any concurrent change without a forced update.

The newest entries are at the end of this file.

## Receipt of `4c9abb1f118e560d7ba6d8d901235da435afe262`

Reviewed [Windows feedback](engine-feedback.md) through research revision `147d3446`.
The local changes reported there are still in the Windows checkout. The
[comparison record](engine-findings.json) describes the measured reference
checkout. A reproduced difference there does not establish a regression in
the Windows working tree.

The cases below use unheadered USA images. Addresses are in hexadecimal,
counts and coordinates are decimal unless prefixed with `$`. The controlled
probes follow CPU instructions. A queued image is a submission request,
without an observation of the final screen.

| Game | SHA-1 |
| --- | --- |
| X1 | `449a00631208fbcc8d58209e66d0d488674b7fb1` |
| X2 | `637079014421563283cded6aeaa0604597b2e33c` |
| X3 | `b226f7ec59283b05c1e276e2f433893f45027cac` |

## 1. `stage-length` — DMA history

The [six CPU histories](../native-stage-tails/README.md) retain WRAM across
selected load sections and include the real `$7E:2239` NMI queue walk through
`$420B`. The log records the last writer per subrange and hashes before and
after each worker. A checkpoint here means entry with a physical selector,
without replaying a death or a complete room.

**X2 stage 03.** On the stage-select path `$00:BCA6` takes Y=`$2E`,
list `$06:F937`, resource `$37`. All 224 bytes of `$7F:6320–63FF`
come from `$00:B2DA` during the 28,160-byte expansion. The remaining
selection and presentation lists and common load preserve them. At
`$00:9769` Y=`$0A` requests resource `$0E`. The worker stops at
offset `$6320` and DMA requests `$6400` bytes, so VRAM words
`$4290–42FF` receive the previous contents. The checkpoint path at
`$00:9D67` requests resources `$0F,22,1C,0A` for each selector 0–5.
None reaches that range. When stage select is skipped, no universal
replacement value follows from this trace.

**X3 stage 00.** The source at `$7F:7DA0–7DFF` retains all 96 bytes
through `$00:9ACA` and through the `$00:A1C9` reload for selectors
0–6. Resource `$1B` stops at `$7DA0`. DMA reads through `$7DFF` for
VRAM words `$4FD0–4FFF`. At checkpoint 3 the extra request at `$00:A2A4`
uses Y=`$62`, resource `$81` and writes only 6,496 bytes. A controlled
prior stage 01 followed by 06 leaves the first 32 bytes from resource
`$0D` and the last 64 from `$27`. These are the only two zero-based
resources that reach this range. The earlier writer on a cold start
remains open. The synthetic preceding stages test persistence only.

The first byte to compare in the editor is at the exclusive worker end
for each game. Keep the list length when issuing the transfer. A longer
decode would supply unrelated compressed input. For a Windows run, please
capture the watched interval before the first stage request on a cold X3
boot, any write PC or DMA channel that reaches it, and its hash at NMI.
This would distinguish an earlier producer from power-on memory.

## 2. X2 room effects

### `giga` — compact windows

A playable producer is the stage 02 Wire Sponge shutter, type 2 ID `$0C`,
records 32 and 33 at `$29:DBC2` and `$29:DBC9`, positions (1920,640)
and (1920,896). Use X in [2128,2704) and Y below 1024 on the band change.
Run the `$00:CF3C–CF48` pass with D=`$1D18`, then `$00:DEDC`. The rises end on passes 17 and 34.
On pass 35, `$04:DD3B` calls `$00:E009` and `$00:E011` writes
`$1EAA=$0C`. Bubble Crab also supplies `$0A` through the first shield
visit at `$07:CB25`. The body clears it at `$07:C34D` on the lethal path.

At `$08:B711` use selection `$12`, gauge `$DC00`, body 4 and request 1.
Follow `$08:C520` through `$08:962F`, numbering the initial phase as
step 1. Compare `$00C5` first, then `$00C6` and `$00C8`. The relocated
NMI path beginning at `$7E:2109` writes these to `$2123–2125` in order.

| Step | Phase | Compact registers | Stages 07 and 08 |
| ---: | --- | --- | --- |
| 32 | `1A` | `03 03 20` | `33 33 20` |
| 109 | `08` with carry | `0B 0B A0` | `BB BB A0` |
| 123 | `0E` | `03 03 20` | `33 33 20` |
| 137 | `10` at both limits | Saved selectors | Saved selectors |

Stages 07 and 08 retain the wide selector pair even with `$1EAA=$0C`.
The probe saves `11 22 44` before entry. It uses D=`$09D8`, M8/X8,
DBR=`06`, camera (X−128,Y−112), a fixed player and controlled effect
and pose boundaries. The NMI excerpt uses D=0 and M8/X16. The compact
condition is checked at each gate. Compare `$1EAA` again if a boss
disappears during the attack.

Other observed producers of `$0A` are stage 00 record 72 at `$07:938D`,
0A record 69 at `$03:D138` and 0B record 104 at `$15:F089` after loading.
In stage 04 record 21, X≥656 permits `$07:E0E6`. After the activation
delay and advance to X≥1168, the following visit clears it at `$07:E1D5`.

### `boss-fade` — status 4 at count 246

Use stage 05 variant 4. The `$67` replacement at `$2A:E57B` with
`$0040=0` and a free slot creates Sigma Virus `$5E` at `$0D58`.
With `$0A03=4` and `$09DB=8`, the third visit writes 1 to `$1F72` at
`$2A:D124`. The lethal path through `$01:8C34` and `$2A:D1D6` stores
`$FF` at `$2A:DCB4` and leaves `$1F1D=1`. Close message `$36` with
`$02:E642`. Once `$1F3F.7` clears, `$2A:D8B2` posts task `$20`
at `$00:93A8`. Compare `$1F72` before the final palette branch.

| Elapsed waits | 0 | 62 | 154 | 246 |
| --- | --- | --- | --- | --- |
| `$58` | 0 | 1 | 2 | 3 then 4 without yielding |

`$1F72` stays `$FF`. Status 3 is a write within the same dispatch.
At 246, `$0300=$7FFF`, `$0480=0` and `$50=0`. On seeing 4, the
actor sets `+$39=63` and `+$02=$22`. After 63 further visits the state
is `+$02=$24`, `$1F36=1`, `$1FAE=5`, `$1F72=$FF`, `$1F1D=1` and
`$1F4F=$7F`. The probe counts waits at `$00:816B`, runs the original
component walks and supplies a zero device displacement, an external
service boundary and controlled dialogue completion.

## 3. `chimera` — what the seven ejection requests do

**X3, `$03:A63D`.** With camera (0,0), use the initialized chassis
at integer (112,80), fractions `AB,CD`, model zero, facing bit clear,
`+$02=02`, `+$0B=C0`, `+$3E=02`, seed `$1234` and seven or more
free effects. Set `$1F24=$1F2B=1` and `$1F27=$1F29=0`. After
`$00:DA3B` initialization, run `$00:D957`. The order is vehicle,
rider release, `$03:A63D`, seven calls to `$02:D9C0` and the same
pass's `$00:DB07` effect scan. If comparing with the reference
`ChimeraRideArmor.UpdateWarning`, the first missing native field is
activity 1 at `$1818` on the first successful allocation.

All seven use **effect ID `$2B`** and the current integer vehicle
coordinates, without a radial offset. They retain the destination
record's fractions `+$04,+$07` and byte `+$0C`. The store at `$02:DA00`
clears absolute scratch `$000C`. The new `+$11` is `$29`, even for a
mirrored chassis. Models 0–3 choose groups `1E,22,3B,3C`, each based at
`$3F:D589`. The effect consumer is `$00:F67C` to `$02:FD2B`.

| Request | Selector | Pose record | Image byte | Initial VX | Initial VY | First inactive age |
| ---: | --- | --- | --- | ---: | ---: | ---: |
| 1 | `13` | `3F:D6FF` | `AF` | −384 | −1280 | 82 |
| 2 | `14` | `3F:D704` | `B0` | 384 | −1024 | 74 |
| 3 | `15` | `3F:D709` | `B1` | 256 | −896 | 70 |
| 4 | `16` | `3F:D70E` | `B2` | −512 | −1152 | 78 |
| 5 | `17` | `3F:D713` | `B3` | 384 | −512 | 60 |
| 6 | `18` | `3F:D718` | `B4` | 128 | −1152 | 78 |
| 7 | `19` | `3F:D71D` | `B5` | 512 | −1152 | 78 |

The table uses slots 0–6 at rest, 256 units per pixel and positive
Y down. All begin at (28672,20480) in those units. Age 0 loads
marker `80` and timer `FF`. No motion or submission occurs. The scan
uses two draws per successful initialization in physical order and
finishes at seed `$5C9B`. Next add 48 to VY **before** integrating
position. At age 1 slot 0 is at (28288,19248). Clear the queue count
between passes. The first four submission masks are `00,55,2A,55`.
Only slots 0, 2, 4 and 6 submit at age 1. A nonzero `$1F29` can delay
initialization.

Each attempt scans the first zero activity word among 40 records from
`$1818` to `$1CF8` at stride `$20`. Failure at `$02:DA18` restores P
and sets carry. No caller branch skips subsequent requests. Only the
last carry survives. A pending child can consume capacity before the
remaining requests. The positions above start at an already updated
chassis. Include its motion if starting before the warning handler.

## 4. `drill-links` — refusing the projectile itself

**X3, `$3C:A8E1`.** At the controlled stage 07 idle expiry use camera
(4096,1280), player X=4160, 40 free small effects and eight reserved
projectile records at `$1318–14D8` with stride `$40`. Activity word
`$0100` reserves a record without dispatching a fictitious projectile.
Run `$00:DC59`, `$00:DCC0` and `$00:DB07` in that order.

| Player Y | Request | Actor | Marker, timer, image before | On failure | Next visit | Signal `$7F:CD91` |
| ---: | ---: | --- | --- | --- | --- | --- |
| 1415 | 20 | Horizontal arm | `01 01 8F` | `80 05 8F` | `80 FE 90` | `01` |
| 1350 | 34 | Vertical body | `01 01 89` | `80 03 89` | `80 FE 8A` | `00` |

After eight reads at `$02:D8E3`, `$3C:A8E7` takes BNE to `$3C:A937`.
At the branch, B:A=`1501`, X=`1518`, Y=0 or 1, D=`0D58` or `0D18`,
DBR=`06`, P=`21`, M8/X16. SEP and RTS return to `$3C:A468` or
`$3C:A301` with X=`18` and P=`31`. No link is published. The first
difference in the reference `HellCrusher.Launch` is the failure call
to `Signal(vertical)`, which sets a readiness flag.

**No retry or successful signal occurred through visit 640.** Freeing
`$14D8` before the next sweep at 21 or 35 produced the same result as
keeping all eight slots busy. The body stayed at (4239.25,1424) and
the arm at (4237,1424). Freeing the slot on the request itself succeeds.
This is a finite observation, so avoid inferring an unlimited wait.

One initially free slot admits the vertical shot at 34. At 136 the
raised horizontal arm fails with the body at (4239.25,1360.875), the
arm at (4237,1361), signal `03` and the vertical link still in `$1318`.
The arm waits, but the tracks change the signal to 5 at 459 and the
vertical projectile changes it to 4 at 583. The body reaches idle at
616. Freeing a slot on 136 produces a horizontal shot at (4222,1372).
For the premature fold, compare the link pointers and arm readiness
separately from the track signal and body phase.

## Additional measurements against the reference checkout

- `rescue-pool` now includes the [real launcher and controller](../native-event-gates/README.md).
  With eight busy slots at age 201 the controller still reports a hit at 244.
  The first ally phase or step difference is at 246. Zero and seven busy
  slots are controls.
- `rocket-white` and `pararoid-last-draw` use the same log. At X2
  `$01:CC61`, start the low tick at 1, 0 or 254. The draw counts first
  differ at visits 4, 5 or 3. At `$01:C9B1` compare the seed at visit 180
  after the last effect and before body removal.
- `kangaroo-landing` and `kangaroo-dash-jump` have [signed displacements](../native-kangaroo-inputs/README.md).
  At X3 `$03:9A5E` compare the Jump edge at 55. At `$03:99B0` compare
  the horizontal displacement on visit 13 after the two native integrations.
- `spike-x1` and `spike-x2` separate [damage and admission](../native-spike-profiles/README.md).
  Check the request before armor at X1 `$84:9495` and X2 `$08:D509`.
  For the X2 ceiling, compare the sensor and previous latch before HP.

## Linux reproduction check, December 26

Re-read Windows feedback at `4c9abb1f118e560d7ba6d8d901235da435afe262`.
The last section below adds a cold boot measurement for `stage-length`.

The private host runs the [2.11 Linux x64 release](https://github.com/TASEmulators/BizHawk/releases/tag/2.11)
on Debian 13, Mono 6.12.0.199, Lua 5.4 and Xvfb 21.1.16. The release
archive SHA-256 is `cdaf9650d880bae660d63a388430f630b8d8a96b1ba59ebf0e0195a645c3bab8`.
The XSharp tool `tools/parity/linux_movie_audit.py` launches
each process through the project's background launcher. Each run uses
its own X server, temporary home, config, ROM copy, playback copy and
portable emulator. No audio device receives output. The Lua script
checks the muted flag, 100% speed, clock throttle, zero frame skip,
normal rendering and consecutive frame numbers. It never injects
controller input or changes emulated memory.

Frame zero precedes input zero. For each of two stepped runs, pause
before sampling, release the pause for one `emu.frameadvance()` and
pause again. Compare both against a third run that stays unpaused
through frame 60 (input indices 0–59). At each index compare every available SNES working
and video memory domain by SHA-256, the lag flag, stage, player origin,
action, substep, HP, RNG and camera, as well as PNG bytes and decoded
RGBA pixels. A repeated image can accompany a change in WRAM.

**X1 control.** A private Snes9x state saved after 225 neutral boot
frames on the pinned X1 image supplied the core and sync settings for
a short local BK2 with 67 neutral inputs. The restored WRAM and VRAM
digests at zero matched the independently saved pair. All 61 samples
agreed across all three processes. There were 61 distinct WRAM hashes
(131,072 bytes), one VRAM hash (65,536 bytes) and 16 distinct 256×224
images. The 44 adjacent repeated images matched the normal-speed run.
This core exposed neither CGRAM nor OAM. The control has no embedded
framebuffer. Its black initial video buffer differs from the boot
screen at save time. The memory match and the comparison of subsequent
frames do not establish restoration of that display.

- Domain log SHA-256 `89182bc5b406f1d266370fd9b365009a3cf5915132d41afddf2d4653a5decbf9`.
- Ordered RGBA SHA-256 `8eff260e63d70c3373b5459524db6ef5310708d0e51ff4792642be620d6dff99`.
  This hashes the concatenated binary SHA-256 digests of the decoded frames.

**Private recordings.** All 39 BK2s identify BSNESv115+. The 22 X1
movies use USA Rev 1 (`c65216760ba99178100a10d98457cf11496c2097`), which
differs from the pinned revision. Ten X2 and six X3 movies have a matching
ROM and an embedded state. The eleventh X2 recording has no initial state.
On X2 and X3 the recordings also require CX4 SHA-1
`a002f4efba42775a31185d443f3ed1790b0e949a`. The first attempts with
X2 Gap Jumps and X3 Catfish stopped at the missing firmware warning
before playback. No substitution or conversion was used.


The private CX4 file then matched all 16 headers. **All nine BSNES
runs restored the recorded framebuffer and agreed at all 61 indices
within each group.** Each group uses two stepped processes and one
normal-speed process with the movie's original sync settings. The
[receipts](linux-movies.json) contain hashes and counts only. The
columns below count distinct hashes among the 61 observations in
each run. Screen dimensions were 256×224 throughout.

| Game and recording | Inputs available | WRAM | VRAM | CGRAM | OAM | APURAM | Images |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X2 Gap Jumps | 4,186 | 61 | 1 | 4 | 9 | 61 | 23 |
| X3 Catfish Stage (begin) | 1,354 | 61 | 10 | 6 | 1 | 61 | 1 |
| X3 Catfish Stage (heart tank) | 481 | 61 | 12 | 15 | 61 | 61 | 61 |

The X2 positions before and after each of the first 60 inputs also
match `XSharp.Tests/Fixtures/X2/dash-effect-schedule-gap.csv`. The X3
[opening](../x23-movies/README.md) begins during decompression. Camera Y
falls from 2560 to 2304 at 29 and rises by 32 per update through 37.
The player origin reaches (384,2560) at 38. The image stays fixed even
as video memory changes. The heart tank run controls for this by
testing a moving scene with a different image on every update.

For the X1 control, a second private BK2 differing only by the inclusion
of the saved framebuffer restored the exact saved pixels. The six
runs agreed on all memory samples and on the images at frames 1–60.
The change in the initial display alone accounts for the change in
adjacent repeats from 44 to 45. Both controlled X1 movies are distinct
from the supplied Rev 1 recordings.

**Warnings and limits.** Each BSNES process reported
`Unexpected MemoryBlock hash mismatch.` on restore. The
[2.11 loader](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/waterboxhost/src/memory_block/mod.rs#L916-L936)
prints that warning and continues. The actual core and active CX4 hash
were checked in each log. All processes logged two Mono X11 `BadMatch`
messages and exited normally. The warning's cause remains open. These
comparisons establish repeatability in this Linux build. They cannot
certify the whole state against Windows, physical hardware or XSharp.

### Repeat privately

Use an unpacked official Linux build with Mono, Lua 5.4, libgdiplus,
SDL2, OpenAL, Xvfb, xauth and Python with Pillow. Allow a short writable
`TMPDIR` for Mono's Unix socket. Pass the original BK2 and an unused
directory outside Git. Repeat using the matching X3 path for the other
two cases. Keep the entire output private, including all playback copies,
screenshots, data and logs.

~~~sh
python3 -B tools/parity/linux_movie_audit.py \
    --emulator "$BIZHAWK/EmuHawk.exe" --movie "$MOVIES/Gap Jumps.bk2" \
    --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4" --output "$PRIVATE/gap-60"
~~~

For each sequence hash, concatenate the binary SHA-256 digest of each
PNG or each decoded RGBA image in order, then apply SHA-256. Compare
these columns separately from the runtime warnings.


### X3 cold boot follow-up for `stage-length`

The no-input path reaches the tail **before the normal stage setup**.
Two independent muted BSNESv115+ boots with entropy setting 1 showed
the same 96-byte digest at frame zero, at `$00:8003` and through the
first transfer to VRAM. No movie, loaded state or memory writes from
Lua were used. Times here are the value of `emu.framecount()` inside
the CPU callback. The second run watched every address from
`$7F:7D9F` through `$7F:7DFF`. One CPU write was observed at the last
decompressed byte `$7F:7D9F`. None was observed in the tail. The
per-frame digest did not change either.

- At 636 the title path takes `$00:890E` to `$00:9133`. The first
  six selectors at `$00:B47A` are `20 2C 20 20 66 04`. Resources at
  `$00:B730` are `0F 24 0F 0F 83 1B` with zero initial displacement.
- At 680, stage 00 and checkpoint 05 use list `$06:F4B1`. Resource
  `$1B` ends at X=`$7DA0` in `$00:B812` at 724. At 725 the descriptor
  is posted. At 726 the queue selects `$7F:0000`, length `$7E00` and
  VRAM destination word `$1100`. See the [channel setup](../native-code/x3/x3-shared-03807d.md).
- At `$7E:226D` and `$7E:2270` the second run still shows the previous
  VRAM hash. At `$7E:2271` the 96 bytes at VRAM byte offset `$9FA0`
  match WRAM offset `$17DA0`. The same match is visible at the next
  list in both runs. The common SHA-256 is
  `d526f7db839638341810b23130b026b07a4a0ade8907a054fd7da4587644889a`.

For this path the source is retained power-on memory. Preserve the
previous contents when the worker output is short. The observed power-on
digest and callback timing are specific to the tested emulator settings.
An earlier stage can still replace the tail as shown in section 1.

## Stage palette retention, December 26

The [native selector walks](../native-stage-palettes/README.md) compare
292 directed boundary crossings with the checked-in level packages. The
packages differ on 11/78 X1, 18/116 X2 and 12/98 X3 crossings. In all 41
cases, the differing words fall in **rows left intact by the CPU**. The
last write wins when a list addresses a row twice. X1 also needs the
alternate lookup when inventory bit 14 is set. The CPU skips the
inventory adjustment in X2 and X3.

For a regression, set up the incoming selector first, arm the trigger and
cross by one pixel. Compare the resulting 128 entries against the previous
palette with the selected row writes applied. Keep the original palette
on a return crossing. A direct load can have a different history.

| Case | Event | Move | Selectors | First difference |
| --- | --- | --- | --- | --- |
| X1-06-004-R0 | `$85:94F4` | X 416 → 415 | 4 → 0 | `$7E:0344` |
| X2-03-013-R0 | `$29:DE65` | Y 960 → 959 | 9 → 8 | `$7E:0382` |
| X3-00-091-R0 | `$3C:D118` | X 6672 → 6671 | 7 → 6 | `$7E:0302` |

The [difference records](../native-stage-palettes/differences.json) and
`transition_cases(game, image)` also allow a local test of
`ChangeDynamicPropertyTrigger`, `SetPackageResources` and `SelectGraphics`.
Only the CPU paths and exported data have been measured here. Live
managed dispatch, palette upload and screen output still need checking.

## Receipt of `c92ca0dc4085e7a5623286672fd3555ff6ffaa75`

Read the Windows results through `8bb057cc`. The full drill allocation
failure, contact and reflection checks are now reported as covered on
Windows. The comparison files still describe the measured checkout.
All four new questions are in progress. These first controls use the
same USA hashes listed at the top of this file.

### 1. Water and the X2 sub screen

Start with [small effect 20](../native-code/x2/x2-pool-f653-20.md).
On the surviving initializer at `$02:E39F`, the shadows `$C1,$C2,$C9,$CA`
become `17 13 02 5F`. Compare BG3 on the main screen with BG1, BG2 and
OBJ available on both screens. The sub screen excludes BG3. On its own
this register setup does not establish a particular sprite's final
color. Check `$1F40` and the effective vertical scroll after initialization.
The Sea Canthller searchlight can also change color math. Separate it
from the water before taking a color sample.

### 2. X3 stage 01

Separate slot admission from the [palette write gate](../native-code/x3/x3-map-animation.md).
At `$02:FEEF`, health bits 0–6 must be nonzero and `$1F5F` bit 7 must
be clear. The word comparisons at `$02:FF08` and `$02:FF15` use player
coordinates `$09DD,$09E0`. Hold the player fixed when moving only
the camera to test admission. The [checkpoint marker](../native-code/x3/x3-event-0b.md)
at (2944,1408) first writes `$1FB5=1` via `$3D:FF59` at integer
X 2945. X 2944 remains a separate control for palette changes. The
marker itself performs no reload. Door persistence and the first
visible difference still require comparison.

### 3. Defeat timing

The [Sigma Virus handoff](../native-code/x2/x2-shared-2ad674.md)
is one confirmed exception. Use stage 05 variant 4, `$1F72=$FF`, and
measure the 246 waits from entry to `$00:93A8` after dialogue closes.
Status 3 and 4 occur in one dispatch. The following 63 visits are body
updates. This distinguishes a terminal palette task from a player
victory action. Do not count those waits from the lethal hit. A
cross-boss timeline including the first submitted pose is pending.

### 4. X1 stage 06 and Hotarion

The [room effect](../native-code/x1/x1-event-21.md) at `$87:F61C` sets
`$2123,$2124,$2125` to `00 00 A0`, `$212A,$212B` to zero, clears the
window masks `$212E,$212F` and sets `$2131=$AF`. The [actor](../native-code/x1/x1-actor-hotarion.md)
sets `$2130=$20` at `$87:A749` after storing the same value to `$C9`.
Test the union of the two inclusive color windows. Inside, color math
is inhibited. Outside, full fixed-color subtraction is enabled for the
backgrounds and backdrop. The OBJ enable bit is clear. At an identical
screen coordinate, check a winning OBJ pixel separately from a
transparent sprite pixel exposing the backdrop. These are predictions
from register writes. The final pixel and the one- and two-actor edge
cases are being checked separately.

## Three controller checks for the reference build

The [comparison index](engine-findings.md) includes seven more cases.
These use the tracked source fingerprints in each report. Windows
changes since that build need their own regression run.

- [X1 defeat effects](../native-boss-scatter/README.md) differ on
  63 of 2,208 independent decisions. Enter phase 16 with a free
  effect slot and the low two bits of `$0B9C` clear. Smoke still
  consumes two random draws during alternating countdown visits.
  In phase 18 the final palette change still permits scatter on
  visit 313. Test a full pool too. The three scatter draws survive
  allocation failure. These clocks start after the initial hold.
- [X2 Pararoid S-38](../native-pararoid-surfaces/README.md) agrees
  over the 338 original visits. Four of eight controlled substitutions
  change phase differently. At frame 2475 put support at X 3024–3039,
  Y 448–463 only. The floor probe retains the earlier offset and
  arms a 60-visit wait at (3030,448). The centered probe misses it.
  Frame 2417 also needs a position assertion when both cells are solid.
- [X3 Frog](../native-frog-swim/README.md) renews on visits 29–44
  inclusive in deep water. The reference controller accepts 28–43.
  At (6080,991), the first dry check succeeds on visit 8 in both
  runs. The CPU retains acceleration 32 until the fall decision on
  29 and stores 64 on 30. The reference controller falls on 18.
  Compare velocity as well as the exposed gravity value.

## Full-length Linux recordings, December 26

All **16 compatible recordings** reached their last recorded input in
BSNESv115+ under Linux BizHawk 2.11. The [receipt](linux-wram.json)
covers 44,162 input frames plus the 16 initial states. These runs use
the original sync settings, muted audio, a normal clock and no injected
controller input. The [earlier paired trials](#linux-reproduction-check-december-26)
cover image reproducibility for their own intervals.

| Earlier reference | Recordings | Result |
| --- | ---: | --- |
| X2 low WRAM | 8 | 19,793 states including the initial states. All eight stream hashes match. |
| X3 low WRAM | 6 | 11,455 states including the initial states. All six stream hashes match. |
| X2 Basic Movements | 1 | All 6,842 existing player rows match. The earlier trace starts at frame 1. |
| X2 Sea Canthller | 1 | All 6,087 scene rows, 4,418 calls and 15 snapshot rows match. The packaged exit agrees for all 242 visits. |

The first two groups compare the concatenated bytes at `$7E:0000–1FFF`
in frame order, 8,192 bytes per state. These cover the
[eleven X2/X3 recordings](../x23-movies/movies.json) and the earlier
Gap, Gator and Stag references. The last three also match both the
frame-zero and frame-one player traces. Only the CSV comparisons
normalize LF to CRLF. Basic Movements now has a Linux low-WRAM digest
but no earlier low-WRAM reference. A first Basic Movements process
stalled after frame 3740. Its partial output was discarded for this
comparison. The complete run was started from the original state in
a new process. The Waterbox and X11 warnings observed in the short
runs also occurred here. Their counts are included in the receipt.

The [Sea Canthller audit](../../enemies/native/sea-canthller-source.json)
compares selected calls, memory fields and video memory observations.
It has a separate observer. None of the four groups certifies the
entire SNES state or a complete scene rendered by XSharp.

### Repeat the full checks

Use the private dependencies listed [above](#repeat-privately).
The [tool](https://github.com/sharivan/XSharp/blob/master/tools/parity/linux_wram_reference.py) expects the
original recording names and a new directory outside Git.

~~~sh
python3 -B tools/parity/linux_wram_reference.py --capture --adapter \
    --movies "$MOVIES" --emulator "$BIZHAWK/EmuHawk.exe" --cx4 "$CX4" \
    --x2 "$XSHARP_TEST_ROM_X2" --x3 "$XSHARP_TEST_ROM_X3" \
    --output "$PRIVATE/full" > "$PRIVATE/receipt.json"
python3 -B tools/parity/linux_wram_reference.py --adapter \
    --output "$PRIVATE/full" > "$PRIVATE/recheck.json"
cmp "$PRIVATE/receipt.json" "$PRIVATE/recheck.json"
~~~

`--adapter` places source copies and capture metadata in the private
directories for the existing importers. The eleven shared recordings
regenerated all 18 files in `docs/parity/x23-movies` byte for byte.
For a local check, set `XSHARP_TEST_X2_MOVIES` and `XSHARP_TEST_X3_MOVIES`
to the original movie directory. Use the private output for
`XSHARP_TEST_X2_CAPTURES`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_X2_OPENINGS`. Set `XSHARP_TEST_X3_OPENING` to its
`Catfish Stage (begin)` subdirectory. With the corresponding CSV fixtures
in the test output, 102 .NET 9 tests passed with zero skips. The selection
covered opening states, palette readers, X3 projectile and clock checks
and the two recorded lift imports. Only the receipt and verification
code belong in Git.

## X1 follow-up to questions 1 and 4

The [stage comparison](../native-x1-stage-composition/README.md)
and its [numeric observations](../native-x1-stage-composition/x1.json)
include slot order, controls on each side of the screen and individual
color inputs. The CPU and transfer requests were executed. The pixel
values below are predictions for a Windows render check. The 22 private
X1 movies have a different ROM revision.

### X1 water and nearby event families

For stage 01, `$82:F033` and `$82:FCA9` produce a high-priority BG3
mask. The row at VRAM word `$0BC0` starts 1,088 copies of `$2002`.
All pixels of tile 2 use CGRAM 1, `$5565`. Let `v` be camera Y minus
the word at `$1F2D` minus 176, clamped to 0 through 256. Source row
240 begins on PPU line `240 − v`. With a 224-line image starting at
PPU line 1, the first wet image row is `max(0,239 − v)`, or none for
a result ≥224. The test sweeps camera Y 0 through 512. The high byte
at `$1F2E` is retained. Channel 5 animates BG2, independently.

- Checkpoint zero starts at camera (16,287). With zero adjustment, test
  rows 127 and 128. At camera (176,256) and X 125, OAM entry 16 supplies
  `$20A5` at image rows 158 and 159. Expect `$20A5` then `$3905`.
- At camera Y 328, HUD entry 0 at X 10 supplies `$7FFF` on rows 86
  and 87. Expect `$7FFF` then `$6AB2`. The OBJ palette exemption on the
  main screen cannot preserve a HUD pixel when BG3 wins main and the
  HUD supplies the other operand.
- Stage 02 enables a foreground blend at X 5184 and clears it at
  6976 moving forward. Stage 06 has a scroll-only request. Stage 0B
  region 09 uses TS `$15`, unlike `$13` for stage 01. The linked report
  distinguishes these triggers and their reverse crossings.

### X1 powered sections

The [HDMA bounds](../native-hdma-tables/README.md) and
[Hotarion trials](../native-x1-stage-composition/README.md#stage-06-powered-sections)
supply two comparisons at the same intensity.

- Use player X in [1256,2561) or [6199,6912). Update `$87:F5FF` 48
  times. The last value published is 22. At camera (1303,512) on
  actor visit 2, row 56 protects X 235 through 255. The winning
  OBJ at (219,56) keeps `$737C`. With only the backdrop exposed,
  `$0C40` becomes black at X 234 and stays `$0C40` at 235.
- At camera (6585,768), admit events 86 then 87 simultaneously.
  On row 110 their windows are [0,40] and [235,255] on visit 1.
  Both read [235,255] on visit 2 and separate again on 3. Reversing
  slot order produces two copies of [0,40] on 2. Phase two reuses
  shared scratch bytes. Natural arrivals can be staggered.

A black pass over the entire world would darken the winning OBJ.
Preserve the original tile colors inside the union and the original
OBJ colors on both sides. Check frame order against the CPU writes
before comparing the projected screen samples.

## X2 stage 03 water in the recorded scene

For question 1, the [layer controls](linux-x2-water.json) isolate
the effect of BG3 on both the HUD and a world sprite. The coordinate
origin is the top left of the 256 × 224 image. All colors below are
SNES words with five bits per channel. Frame zero is the loaded state.

- The [water controller](../native-code/x2/x2-pool-f653-20.md) at
  `$02:E389` survives in slot `$1838`. All 110 samples have `$1F40=0`,
  `BGMODE=$09`, `BG3SC=$0A`, `TM=$17`, `TS=$13`, `$C9=$02` and `$C7=0`.
  `$CA` reads `$5F` early and `$7F` later. The main screen can put BG3
  above OBJ. The sub screen omits BG3. Removing BG3 provides the
  measured lower color in this experiment.
- The height word at `+$14` persists. At frame 117, X has passed
  384 (X=397, Y=882), the camera is (272,754) and height is still
  626. A fresh selection by X alone would give 882. Check the Y test
  at `$02:E421` and the word table at `$06:EADF` before updating it.
- The rising edge uses map words `$2802..$2805` and CGRAM indices
  9–11. The following area uses `$2C01` and index 13 (`$1840`).
  Distinguish controller ID `$20` from type 1 ID `$33`. In stage 03,
  rows 7, 27, 119 and 150 select palette program `$0E`. Its header at
  `$05:81CC` selects three colors. `$01:F1BB` reaches `$08:C956`
  for setup and `$08:C92B` on advance. Four phases last 14 eligible
  visits each. Three calls to `$08:C9A3` replace `$0312..$0317`.
  Index 13 stays fixed.
- For the measured scroll range, image `t` starts changing at row
  `max(0, -signedVOFS(t-1) - 1)`. Sample BG3 at
  `((x + HOFS(t-1)) & 255, (y + 1 + VOFS(t-1)) & 511)`.
  A zero texel leaves the lower operand alone. Otherwise take
  `floor((lower + BG3) / 2)` per channel. Use the current CGRAM.
  Using current VOFS instead changes the predicted row on 13 images.

| Frame | Camera Y | Height | Current VOFS | Displayed VOFS | First changed row |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 5967 | 614 | 706 | −92 | −87 | 86 |
| 5968 | 610 | 706 | −96 | −92 | 91 |
| 5969 | 606 | 706 | −100 | −96 | 95 |

At 5968, player X and Y in 1/256 units are 814616 and 180880.
Action and step are `$10/$04`, image bytes `+$16..17` are `$00/$2B`,
marker `+$0F=$81` and camera X is 3072. Both wet samples below
select map word `$2803`, palette 2, texel 2, index 10, color `$1840`.

| Target | OAM slot | Tile / attributes | CGRAM | Source | Wet result | Dry control |
| --- | ---: | --- | --- | --- | --- | --- |
| HUD at (10,87) | 0 | `$86/$34` | `$A1` | `$7FFF` | `$4A0F` at 5967 | `$7FFF` at 5968 |
| World at X=105, frame 5968 | 24 | `$11/$22` | `$97` | `$7E00` | `$4920` at Y=91 | `$7E00` at Y=90 |

Both source colors match the OBJ-only control. Removing OBJ changes
each final sample. A blanket HUD exemption would miss the first case.

### Repeat the X2 water comparison

Use the earlier private Sea Canthller scene CSV and a fresh directory
outside Git. This requires Pillow and the Linux playback prerequisites.

```sh
python3 -B tools/parity/linux_x2_water.py --capture \
  --output "$PRIVATE/water" --scene "$PRIVATE/full/Sea Canthller/scene.csv" \
  --movie "$MOVIES/Sea Canthller.bk2" --emulator "$BIZHAWK/EmuHawk.exe" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
```

To recheck offline, specify only `--output` and `--scene`. The four
processes run at 100% with muted output on private Xvfb displays.
For the selected windows they agree on the player trace and all five
full domain logs. All 110 observations also match the corresponding
scene fields and CGRAM hash. The first normal pass stalled after 51
selected images. A complete replacement matched those 51 images and
domain records and supplied the entire normal sequence. The existing
Waterbox and X11 warnings are counted separately in the receipt.

Of the 110 images per process, 105 have a predecessor in the same
window. The rule matches all 6,021,120 RGB5 pixels, including 1,329,664
transparent BG3 samples. This tests the water operation over a measured
lower image. It leaves independent lower-layer rendering, unsampled
frames and XSharp scene parity open.

## X3 stage 01, question 2

Start with [the checkpoint sweep and the two doors](../native-code/x3/x3-shared-009b44.md).
`test_x3_stage01_checkpoint.stage01_checkpoint` compares two histories.
The CP0 control enters after the platform section at (2495,1439)
with the camera at (2304,1280). It holds Right and supplies zero HP
to the room actor just before t990. The CP1 control starts independently.
These are CPU visits, and the precise phase of a running palette
program depends on the earlier route.

- First separate the strip crossing at `$00:DE3A` from the update
  gate at `$02:FEEF`. At camera Y=1024, X 126→127 misses the
  column. At 127→128 the three programs 03–05 are admitted. On
  the opposite approach, 417→416 misses and 416→415 admits them.
  At 127→128, Y 896 and 1185 miss, while 897 and 1184 pass.
  At camera X=256, moving down admits at Y 881 and 912 but
  misses at 880 and 913. Moving up admits at 1153 and 1184
  but misses at 1152 and 1185.
- The first visit arms the slots without a color write. Move only
  the camera to (3100,1800) after admission. The three initial
  programs can still write when the player is within
  `256 ≤ X < 2943` and `256 ≤ Y < 1535`. Require nonzero
  `$09FF & $7F` and clear `$1F5F & $80`. Bit zero of `$1F5F`
  alone permits the write. At X 2943 the timers freeze. Returning
  to X 2942 allows a pending advance.
- Door 38 posts `$98/$9C/$9E` at t30/122/240. It restores its six
  cells at 333. Door 42 posts at 1231/1323/1441 and restores its
  cells at 1534. The transition to palette list 1 occurs at t960.
  Both actor slots have retired by the following four samples.
  At restart, both panels are closed but the second still has an
  idle slot at `$1548` in phase 2.

| Passage visit | X in pixels and 256ths | Image / marker | Palette list | `$0338` | Saved checkpoint |
| ---: | --- | --- | ---: | --- | ---: |
| 1603 | 2942 + 14/256 | 7 / 4 | 1 | `$04CA` | 0 |
| 1604 | 2943 + 134/256 | 7 / 4 | 1 | `$04CA` | 0 |
| 1605 | 2944 + 254/256 | 7 / 4 | 2 | `$0D90` | 0 |
| 1606 | 2946 + 118/256 | 8 / 5 | 2 | `$0D90` | 1 |

At Y=1439 the action stays `$04/$02`. Event 46 changes the list
at `$39:C05A`. Event 49 requires integer X **above** 2944 for
`$3D:FF59`. Even 2944 + 255/256 is insufficient. The three old
programs retain their cursors during passage. Program 06 first
loads its colors at X=3072. On restart only 06 is waiting.

The CP1 path already holds list 2. Camera 1 starts at (2816,1280).
Camera 2 starts at (1024,512), moves 16 pixels per axis per visit
and settles at (896,608) in eight visits. X starts at (2880,1280),
lands at Y=1439 on t21, enters `$22/$04` on t22, shows image
zero with marker `$80` on t29 and goes idle at 30. Right from t40
reaches X=2944 + 56/256 on t86. List 2 is requested again.
The `$0320..03FF` digest for both paths after the switch is
`dc787c08c8a91d6817744b4a3e84514797e3952406b10131478dd2d2faa19ba4`.

A Windows rendering check can use BG1 world (2911,1404), tile
descriptor `$269D`, color index `$1C` at screen (95,123) after
[the scanline correction](linux-x3-checkpoint.md) and
camera (2816,1280). The earlier CP0 color differs from CP1.
The CPU test establishes the palette buffer and a nontransparent
tile sample. Check submission, priority, brightness and CGRAM
upload separately before asserting the final screen color.

## Water event selection in X2 and X3, question 1

The [X2 controller](../native-code/x2/x2-pool-f653-20.md)
uses type 1 ID `$20` in stage 03 (rows 1, 9, 121, 148), 0A (4)
and 0C (6). Stage 0A keeps a fixed reference and delays the first
scroll write. Otherwise `$1F40` takes precedence when nonzero.
With zero and player Y at least 1024, the cutoffs X 384, 1568
and 2528 select heights 626, 882, 1426 and 706 in order.
Height and scroll publication have separate gates. Also inspect
[the moving source](../native-code/x2/x2-pool-f653-1c.md)
and the recorded [X2 layer comparison](linux-x2-water.json).

For [X3](../native-code/x3/x3-shared-39b89f.md), stage 04 row 6
has parameter `$80` and a foreground/OBJ band. Row 49 selects
the high-priority BG3 window. Stages 0A (126) and 0B (22, 83)
share its resource jobs. The 0A event can retire after its first
table while leaving the display state behind. The 0B probes
change indices 9, 10, 11 and 14 to `$38C2,$2840,$2840,$2840`.
These are controlled event admissions. Later writers can change
the colors again.

For the stage 04 drain use `test_x3_water_math.water_drain`.
Start the cleared room at (4560,1455), camera (4352,1280),
with controller 49 and panel 98 active. Door requests occur at
t18/110/228. Camera X reaches 4608 at 228, but the BG3
horizontal shadow stays 4352 through t320. At t321 the panel
retires and `$39:B7FD` arms height 1280. At t322–544 the first
interior row moves from 1 to 223. At t545–575 no interior
remains, `$BF=$FF21` and the physical water bit remains set.
The window [0,0] still selects the first column. At t576
`$39:B876` requests release and `$39:B821` removes the display
and physical effects. At t577 the player is idle. Distinguish
the 255-step hold, the collision query and actual scanout.

## X2 ordinary stage bosses, question 3

Use `test_x2_boss_victory.defeat_samples(image, stage, weapon=0)`.
The [Crystal Snail notes](../native-code/x2/x2-shared-07bd4a.md)
give the common timing and controlled inputs. Use the adult of
Morph Moth, start Flame Stag at Y 560 and keep admitting the body
with the player grounded. These fixtures start at a vulnerable
receiver, bypassing the preceding AI. At t0 an aligned buster at
`$10D8` hits the one-HP body at `$0D18`. Watch `$08:DB28` then
`$08:DB36` for zero and `$80`. An initial HP of 24 instead leaves
`$97`. Moving the shot right by 78 misses.

| Stage and boss | First death packet | List pointer | Registration R | Burst | Mobile effect | Final palette | Room signal V | Player request / first handler |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 01 Morph Moth | 1 | `$0F:FB33` | 63 | 64 | 64 | 583 | 644 | 645 / 646 |
| 02 Wire Sponge | 2 | `$0F:AE3C` | 63 | 64 | 64 | 583 | 645 | 646 / 647 |
| 03 Bubble Crab | 0 | `$0E:ECD7` | 62 | 63 | 64 | 582 | 644 | 645 / 646 |
| 04 Flame Stag | 1 | `$10:9A2C` | 89 | 90 | 92 | 609 | 671 | 672 / 673 |
| 05 Magna Centipede | 1 | `$0F:C84D` | 62 | 63 | 64 | 582 | 644 | 645 / 646 |
| 06 Crystal Snail | 0 | `$0E:CB8A` | 62 | 63 | 64 | 582 | 644 | 645 / 646 |
| 07 Overdrive Ostrich | 0 | `$0F:F0FB` | 62 | 63 | 64 | 582 | 644 | 645 / 646 |
| 08 Wheel Gator | 0 | `$10:D067` | 62 | 63 | 64 | 582 | 644 | 645 / 646 |

The packet is the first new pose sent by `$00:D42A` to `$6227..29`.
The device command reaches `$7E:2680` with device reads held at zero.
This observation ends at the queue. A visible OBJ still needs Cx4
and PPU confirmation. Wire Sponge and Flame Stag can submit the
previous pose on t0. Moth submits twice on t2 and lands at t102.

- Start the palette task at `$2A:C016` (R). The body in slot zero
  runs before task `$20`. The task publishes `$0058=0,1,2,3,4,5,FF`
  at offsets 0, 62, 154, 246, 368, 488 and 520. The linked test
  replays those waits and runs all 32 final palette steps. The final
  column for color refers to the buffer restoration and transfer
  request. Test CGRAM and visible color separately.
- Separate the first `$15:F9E3` burst at R+1 from the mobile `$09/$80`
  request at `$2A:C0E3`. The latter needs status below three and a
  multiple of four in `$09CC`. Here `$09CC=t`. On coincidence a
  single free slot goes to the mobile effect. A failed burst still
  consumes three random values.
- The body sees the final task value at R+521. At R+581 it marks
  completion. Morph Moth tests after the call. The others poll on
  the following visit. The room sees `$1F36` on V. On V+1 look
  for `$08:95DC` and action `$1A/$00`. On V+2 `$08:B0C2` first
  runs and a grounded player enters `$1A/$04`.
- With weapon `$0B`, Wire Sponge settles at t78, splits at 108,
  emits a fragment at 114 and finishes drifting at 174. R becomes
  175 and V becomes 757. Weapon `$14` uses the ordinary timing.
  [Flame Stag](../native-code/x2/x2-shared-04c250.md) waits for
  both floor flags. Holding the player off the floor to t101
  moves registration to t101. Also test the [Crab contact order](../native-code/x2/x2-shared-07ca3d.md)
  and [Ostrich hit gate](../native-code/x2/x2-shared-08e9e9.md).
  Literal zero player HP and the fresh damage marker `$80` differ.

Compare `Boss.ExplosionFinished` against R, the post-actor color
write, V and both player visits separately. The reference build's
542-update default has a different origin. A mismatch in constants
alone cannot establish a latency difference.

## X3 stage 04 water on Linux, question 1

Read [the image and beam measurements](linux-x3-water.md) and the
[paired hashes and sample rows](linux-x3-water.json). The ROM is X3 USA
`b226f7ec59283b05c1e276e2f433893f45027cac`. The pilot selects stage 04,
checkpoint 01 at `$00:9ABC` and then uses controller input through the
Hotareeca encounter and the drain. This is a separate test from the user's
recordings. The pilot does not boot through the stage selection screen.

- On the first pair, image 1382 has a change only at X=0. Image 1383
  has its first interior change on line 220. At 1428 the camera is
  (2560,832), the player coordinates are (686392,245918) in 256ths,
  `$09DA/$09DB=$12/$02`, image `$00/$AE` and marker `$C2`.
  The edge is at 129. Source OBJ color `$0C63` survives at (115,127)
  and becomes `$1041` at (122,130) with tile `$2805` and color 10.
  The edge moves to 128 at 1429. At (9,90), the health meter changes
  from `$0C63` to `$1041` between 1466 and 1467. The OBJ-only and
  no-OBJ controls distinguish these samples from the background.
- Align the CPU drain test at t321 with image 4741. The camera moves
  to X=4608 at 4648. BG3 X holds at 4352 through 4740 and becomes
  4608 at 4741. The current Y shadow changes at 4742 and the first
  interior row moves to 1 at 4743. Row 223 survives at 4965. Only
  column zero remains at 4966–4995. On 4996 `$39:B826` removes BG3
  from TM. The callback at H=168 precedes completion at V=43, H=170.
  Rows 0–42 retain the change at X=0. At
  4997 that column is clear too. At both 4741 and 4996 the player
  stays at (1186631,372506) in 256ths, action `$1E/$04` and marker
  zero. The selected image changes from `$00/$01` to `$00/$00`.

The second complete set reproduced the numeric report byte for byte.
There were 348 images with a preceding scroll sample and 19,955,712
matching RGB5 predictions. These use the paired lower-layer render.
They establish the blend and window for this route. To compare the
engine, supply its own plane colors and check the upload timing too.

Two preliminary processes stopped advancing, one at 400 and one after
14 drain samples. Both were discarded and repeated in new processes.
Each of the nine final processes logged two X11 BadMatch messages and
no Waterbox hash warning. The earlier warning when loading embedded
movie states remains a separate issue. All states, inputs, firmware and
captures stay private.

## New controller boundaries for Windows

I reread `engine-feedback.md` at `c92ca0dc4085e7a5623286672fd3555ff6ffaa75`.
The cases below refer to the checkout identified in
[the measured differences](engine-findings.md). Windows may have later
changes. These are logic comparisons with separate inputs, not screen
captures. Each report includes the managed source fingerprints and
repeatable trial records.

For X2 USA `637079014421563283cded6aeaa0604597b2e33c`:

- [searchlight-bounds](../native-searchlight-bounds/README.md).
  Start the beam at `$03:91B2` at (400,400) with the player at
  (523,463). Test the other sweep with (323,379) through visit 191,
  then (323,463). Set `$09CC=0` on acquisition. After drawing,
  `$03:924F` uses `$03:94E6` before testing the heading. At offset
  (0,100), (257,100), (100,0) or (100,225) the phase stays 2
  and there is no body command or cue. The managed phase becomes 4
  with a body command and no cue. Both directions disagree at those
  four points, eight of twenty trials. Use X=1 and 256, Y=1 and 224
  as inside controls.
- [crab-line](../native-crab-waterline/README.md). Start `$04:D924`
  with D=`$1818`, variant 4 and camera Y=1024. Set `$1F40` to 1136
  or 1392. At `$04:D9E6` compare the relative low byte before
  publishing the first private movement. At 112 the native local Y
  stays 1264 with 180 visits of waiting. The shared height is intact.
  The reference moves to 1263 immediately. Initial heights 1135 and
  1137 take the moving path. With an initial zero there are no raw
  position differences in the 4,600-update control. A normal start
  therefore cannot establish whether retained water is handled.

For X3 USA `b226f7ec59283b05c1e276e2f433893f45027cac`, see
[ice-start and ice-left](../native-ice-handoff/README.md). Use
stage 02, standing, no input, no initial walking speed and foot
coordinates (872.25,682.5) or (3288.25,1530.5). The first `$00:D957`
visit precedes the late sample at `$00:D9F7`. The CPU stays put while
the reference moves ±1,016 units of 1/256 pixel. With a prior sample
the rightward positions agree, but the leftward displacement on
visit 7 remains −1,016 versus −1,000. On visit 8 the values are
−999 and −984. Record displacement before comparing the stored
drift. A sampling-order change alone does not resolve the latter case.

## Exceptional boss exits in X2 and X3, question 3

Use the USA revisions in the linked reviews. Count CPU visits from
a controlled lethal pellet at t0, HP 1 and `$09CC=0`. The image
column identifies a submitted source, independently of visibility
or a later queue upload. "Post" registers the palette task. "Burst"
and "smoke" are first requests, even when no free slot exists.
"Restore" is the end of the final palette pass in the X3 trace.
"Signal" is the visit that raises `$1F36`. The last column separates
the grounded player's request for `$1A` from its first execution.

| X3 trial | First body source at t0 | Post | Burst | Smoke | Hidden | Restore | Signal | Player |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [Crush Crawfish](../native-code/x3/x3-shared-13e398.md) | `$10:C67A` | 123 | 124 | 124 | 612 | 643 | 705 | 706 / 707 |
| [Blast Hornet in the air](../native-code/x3/x3-shared-13e398.md) | `$0F:EB49` | 117 | 118 | 120 | 606 | 637 | 698 | 699 / 700 |
| [Press Disposer](../native-code/x3/x3-shared-05925b.md) | No OBJ body | 93 | 94 | 96 | 582 | 613 | 675 | 676 / 677 |
| [Maoh](../native-code/x3/x3-shared-03aef9.md) | `$0F:B7B1` | 63 | 64 | None moving | 552 | 583 | 1369 | 1369 / 1370 |

- In `test_x3_boss_defeat` use `defeat_timeline` with actor `$53`
  and height 89. Blast Hornet starts at Y=2119, touches the floor at
  Y=2199 on 26 and leaves 29 on the timer. Do not start this timer
  at impact. Compare the actual queued descriptor before assuming
  the next frame of a death animation.
- `test_x3_background_defeat` checks BG2 independently. For Press
  Disposer even a visit to the submission routine does not guarantee
  an OBJ entry. Look for TM and TS alternating between `$13` and
  `$11`. For Godkarmachine test positive, zero and negative status
  bytes. The first positive marker can release the gate before the
  worker has finished.
- `test_x3_maoh_exit` continues after the body's handoff at 894.
  The fixed actor at `$0CC8` requests message `$3C` at 917. Holding
  `$80` at the reader gives 234 admissions on 1016–1249. The fixed
  slot runs before the player, so the player sees the signal at
  1369. A mandatory extra visit between these steps would be late.
- [Bit and Byte](../native-code/x3/x3-shared-05a9cb.md) return
  control via `$0A7B=$80`. Neither uses this final victory signal.
  The destructive columns `$0D` and `$0B` are supplied in a test
  slot. With the same text control, the palette tasks start at
  379 / 427 and smoke at 380 / 428. Hitting Bit in the air after
  56 attack visits shifts the landing to 21 and the window request
  to 51. A separate column, `$12`, works on the ground and fails
  while airborne.

### X2 side actors, counters and player order

In `test_x2_boss_exceptions` the two fortress trials supply the
measured worker phases at Post+489 and Post+521. The final
restoration column is the reference schedule at Post+520. The
actor polls, debris, contact and player transitions execute on CPU.
Testing the original palette data inside these same scenes remains
a separate check. The next grounded player visits install `$1A/$00`,
then run `$08:B0C2` and reach `$1A/$04`.

| X2 trial | Post | Burst | Smoke | Restore | Signal | Player |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [Agile Flyer](../native-code/x2/x2-actor-59.md), one idle side | 102 | 103 | 104 | 622 | 684 | 685 / 686 |
| Agile Flyer, two side commands 4 | 132 | 133 | 136 | 652 | 714 | 715 / 716 |
| [Serges Tank](../native-code/x2/x2-actor-63.md), last cannon gone | 205 | 206 | 208 | 725 | 787 | 788 / 789 |
| [CF-0](../native-code/x2/x2-actor-0e.md), owner `$0D18`, target `$0D98` | — | — | — | — | 768 | 769 / 770 |

Agile Flyer's `$15:F58C` path submits no body pointer on either of
the first two visits. Message `$38` starts at 31. The control closes
it after 36. The first responding side wins. Two missing replies
keep the poll pending. For Serges at Y=343, `$02:CF35` submits
`$11:B98E` with script `$F44B` on impact. The control closes message
`$3A` after 66. Debris precedes the floor check at 68, landing is
at 102, and the earlier owner slot sees the result on a later scan.

For CF-0 at world X=7296 (screen X=128), Y=1200 the queue includes `$0D:CD78` at 0, 1 and
82. It bypasses the common palette worker and the ordinary moving
smoke requests. Measure release at 62, 50 pulses of `$03A0` during
82–351 and separation with `$CB..$CD=28` at 365. The ramp decreases
from 485 and reaches zero at 513. The final signal at 768 includes
`$1FD2=1`. A single replacement countdown cannot validate these
different submission and completion orders.

### X1 checks that also apply to a shared controller

On the [stage 01 column cycle](../native-x1-stage01-columns/README.md)
use the independent map Y table for tile edits. The contact region has a different lower edge. At age 240 the controller writes eight map words. The
first byte of each pair of writes is 64 bytes earlier than the address
computed from the lower edge, corresponding to two map rows.

For the eight stage bosses see `test_x1_boss_victory`. Stage 04
first queues the selected body image at t1. The other seven submit
at impact. Only 02 and 06 change animation cursor during the hold.
The eight traces stop on entry to `$84:9FBF` at t61. The separate
[terminal tests](../native-code/x1/x1-shared-81bb4d.md) measure
the handoff without counting across that boundary. Starting from
screen X=96, the first player visit leaves `$1A/$00` at `$81:96E4`,
the second sets `$1A/$04` and velocity 376 at `$81:8C24`. Only the
third adds 376 to X measured in 256ths.

For [the final boss](../native-code/x1/x1-actor-65.md), keep the
owner and both hands in scan order. Seed `$0157` can select a
different attack when two hands consume draws before the owner.
The [second effect](../native-code/x1/x1-pool-f3cf-43.md) reaches
`$88:D01E` with the marker still clear at 400 and takes the tick
path. Its countdown starts at 401. The four palette requests fall
on 432, 464, 496 and 528 in the prepared trace, where the worker
registered at the start has been acknowledged at visit 3. The
actual duration of that worker is outside this experiment.

## X1 on Linux, questions 1 and 4

**Scope correction.** These BSNES samples retained the introduction
character upload. See [the resource check](linux-x1-light.md#scope-correction)
before using the observations below.

Rechecked the Windows questions in `c92ca0dc`. These two native
references use the X1 USA image pinned by XSharp, with no recording.
Use [the layer and register report](linux-x1-light.md) and
[the per-frame values](linux-x1-light.json) for the input and
display controls. The 22 private X1 recordings still require a
different revision. No Windows comparison is implied by these runs.

### X1 water at the first tide line

Check stage 01, CP0, camera (16,287), through `$82:F033` and
`$82:FCA9`. Start comparing the displayed water on advance 1015,
one advance after the change to `$0302`. Row 127 is dry, row 128
is wet. The latter remains the first wet row in all full brightness
samples. Display coordinates in the following tests start at zero.

- On 1199 the player's position is (144,415), group 00, raw image
  `$3C`, marker `$80`. At (126,128), OAM 18 supplies `$7900`. The
  normal image gives `$6522`. With sprites suppressed it is `$59A5`.
- On 1209 the position is unchanged, image and marker are both zero.
  At (128,153), OAM 22 supplies white and the normal result is
  `$6AB2`. Removing OBJ leaves `$5565` there. The empty planes give
  `$2800`. The same CGRAM index `$A1` stays white at HUD (10,87)
  on 1075 with the water below it. This route cannot decide how the
  HUD behaves when the line moves above that dot.
- In the 41 full brightness captures the full-water band normally
  contributes 2,048 dots. On 1207–1212 the count is 2,031. Do not
  replace the whole band with one solid rectangle over the player.

### X1 light as its owner leaves the screen

Use stage 06, CP0, actor `$37` at `$0EE8`, player (1376,655) and
camera (1248,527). The body moves left. On 2692 its relative X
is 224. On 2693 it is 218 and `$87:A6A1` selects phase 2. On 2694
`$87:A749` writes `$20` directly at V=4, H=98 after `$80:8264`
sent zero. The first light starts on row 18.

- On 2718 the actor is at relative (68,41), group `$56`, raw image
  `$82` and marker `$80`. Compare (107,63) with (107,64). Slot 36,
  tile `$0A` and attributes `$A9` select CGRAM `$CC`. The first
  point is inside, the second outside. The two empty controls are
  `$0C40` and zero. The two sprite pixels both read `$737C`.
  With sprites suppressed the colors are `$394A` and zero.
- On the same frame use X=102 as the inclusive edge for row 56.
  The work table has already advanced to X=96. Read the published
  pair at `$0AD2/$0ADC`. The complete inclusive intervals and the
  next-buffer witness are in the receipt.
- On 2758 the actor releases its reservation. `$87:A970` clears
  the shadow at V=55, H=81. At the end of the advance `$C9=0`,
  but row 42 at X=0–39 was still lit. On 2759 the delivered
  enable mask is zero. Empty and OBJ-only controls separate the
  subtraction on the backdrop from any darkening of the sprites.
  This route exercises one pair of edges. The simultaneous second
  pair remains covered by the controlled CPU experiment.


## Windows update through research commit `21134b24`

Read `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`. Thank you for
the controlled engine checks and the three driver comparisons.
The original checkout in [the comparison](engine-findings.json)
stays fixed. We will track the private Windows results separately.
The earlier numbered replies above refer to the previous questions.

1. **Drain timing.** The 43 surviving pixels belong to one observed
   write. Please keep that sample separate from the general timing
   rule until we can vary the route and measure timing from NMI.
   V/H at a callback alone does not account for every DMA stall.
2. **Rematch.** The stage 12 hub marker at (344,890) is a starting
   point for a pad trace. An explicit room transfer does not establish
   the incoming waterline or the first publication on the ordinary route.
3. **Foreground.** We will isolate the family 2 event from the drain
   and check both sides of the two requested boundaries.
4. **Chameleon.** The stage 01 color calculation above and the stage
   06 window use different sources. Neither establishes the source of
   the water effect in stages 02 or 11. Both are queued for controls.

## X3 stage 01 after the door and after a life

**Correction to the earlier BG1 example.** World (2911,1404)
at camera (2816,1280) is output **(95,123)** on this 256 by 224
display. My earlier CPU projection omitted the first visible
scanline offset. The [layer check](linux-x3-checkpoint.md) reads
VRAM byte offset `$ABD6`, descriptor `$269D` and color index `$1C`.
Row 124 is `$6338` throughout that comparison.

For the pinned X3 USA image, use stage 01 CP0 on the first
`$00:9ABC`, then controller input through the room and both doors.
The route reaches 6540 before the two approaches diverge.
With Right held, `$39:C05A` requests list 2 at 6654, X=2945+38/256,
player image 9, marker 6. `$3D:FF59` sees CP0 before the update to
CP1 on this same advance. WRAM `$0338` already contains `$0D90`.
CGRAM still has `$0088`. On the next display both read `$0D90`.

Adding A on 6616–6623 gives X=2944+230/256 on 6645, image 11
and marker 8. List 2 is selected but CP remains 0 and the screen
still shows `$04CA`. On 6646, X=2946+94/256, CP1 and `$0D90`
agree. In both approaches the old palette affects 48 visible BG1
dots. The 55,168 differences on BG2 are behind opaque BG1.

For the restart check let the player lose the last two HP on 7338
and return from CP1. Compare 45 selected frames against a separate
direct CP1 start at an offset of 6,721 frames. All 45 complete
images and 135 isolated layer comparisons match, as do the selected
player and palette fields. This compares native paths. The
[frame data](linux-x3-checkpoint.json) leave XSharp parity open.
The independent repeat matched 19 tables, 728 PNG files, 728
memory blocks and 16 capture receipts. All media remain private.

## X1 camera admission and the post-Sigma scene

These two isolated comparisons use X1 USA 1.0 and the C# sources
identified in the linked records. They are independent of any fixes
in the private Windows checkout.

### `camera-preload`

Replay the same placement candidates in stream order with empty
pools and no retained claims. The [44 checkpoint comparisons](../native-camera-preload/README.md)
start at `$80:DB70`, rebuild at `$80:DB87` and load the camera at
`$80:E60D`. A fresh C# scan matches the sequence in 28 cases. In
14 the first difference is order, and in two it is membership.

* At stage 01 point 2, camera (7168,512), the fresh scan includes
  event 62 at (7200,496). The native scan omits it. Even a one-pixel
  upward camera change is outside the checkpoint limits here.
* At 04 point 1, camera (4144,256), strip eight places event 48 at
  (4188,523) in `$1D38`. A fresh scan misses it. The controlled
  crossing from player Y=522 to 523 requests object group 5 and
  returning to 522 requests group 2. The first request is not
  proof of a visible change.

With the eight positions used by `$80:99BA` and `$80:99D7`, the
incremental scanner agrees at every step of all 44 records. Compare
the startup caller's camera sequence before changing scanner bounds.
The [raw requests](../native-camera-preload/managed.json) do not
include spawner filtering or pool content carried from a prior scene.

### `scene-scroll`

Use selector `$60` with inactive buttons, drain the inline requests
at each suspension and advance `$0B9C` once per suspension. The caller
in [the post-Sigma scene](../native-x1-scene-scroll/README.md) sets
`$1F34=$01` and `$1F37=$01` after registration. At initial clock zero
the first differing field is the scroll increment at suspension 8,
one pixel natively versus two with `SlowScroll`. The first clear
is at 64 versus 32. The 98 clear requests and the final offset 784
agree, but completion takes 6,274 versus 3,138 suspensions. All
eight clock residues retain the 3,136 difference. In a control
with the native step changed to two, the suspension counts match.
These are worker visits under the stated scheduling assumptions.

## Guard links, armor and officer retreat

Read `8b55be082cd51cbf4cadb55d0af5de5a6eadd650` again after fetching
the research branch. The Windows file is unchanged. The reference
for these comparisons is the published C# checkout, with X2 and X3
USA as identified above. The seven .NET fixture cases reproduced the
recorded measurements. They do not include the private Windows edits.

### `wire-links`

For X2 start Wire Sponge at (208,160), player X=150, roll 11 and no
wall. In the [projectile-first guard order](../native-wire-handoff/README.md)
through `$00:CED4`, the hook stays at X=208 on the marker visit.
The extension is already 10, versus 0 in the supplied C# order.
At 41 the owner takes signal 2 and releases the last link. At 42
the hook retires. The 430 scheduled comparisons differ on 158
link positions or retirements. Separately, give the landing hook
a floor at Y=159 on setup visit 67 and the body marker on 68.
At acknowledgement, visit 93, the timer is 20 versus 19. Positions
and the landing pulse agree.

### `rideroid-edges`

X2 `$03:9D5C` tests equality at both edges of the standing player's
hitbox. The [534-point sweep](../native-rideroid-contact/README.md)
found 48 contacts missed by the rectangle test. Check the endpoints
and four corners separately for each reach and facing. At `$03:9935`
a claim on the landing visit still advances the last arc step before
the snap. The measured controller changes action without that move.

The first RNG difference is on the third update from Pause at
(100,100) with X at (178,77), wall and weapon pulse together on
the second update. Seed `$013E` gives horizontal delta −376 versus
+376, in 1/256 pixel units. Seed `$023B` gives +376 on both paths.
Both native cases draw a second word. Neither measured C# case does.

### `officer-exit`

For X3 at (5888,1280) align `$05:A9B2` with the retreat decision
after the text. [All eight clock phases](../native-officer-retreat/README.md)
keep the 32-visit native slot delay after crossing the upper edge.
Bit at phase zero has matching Y through visit 46. The CPU still
holds its slot until 78. Byte at phase three differs on visit 1
with Y=134 versus 137. At phase zero the threshold is −48 versus
−64. On visit 45 the CPU retains −54 and the controller reaches
356. Log the room timer and entity removal separately from Exit.

## X2 fortress transfers and Bubble Crab, December 26

Read the Windows feedback again at `8b55be08`, unchanged at research
tip `866d395f`. This answers follow-up 2 and extends `crab-line`.
[Both transfers](linux-x2-rematch.md) now run from the stage 12
entrance. Only the initial stage, lives and weapon words were supplied.
The pads write the selectors themselves at advances 1786 and 2145.
At the second pad log player (352,894) at `$2A:F06E`, then (344,890)
after the advance. Check `$1FB4=4`, `$1F36=$80` and the handoff at
`$00:9932`. Both clears preserve the new selector. Shared `$1F40`
is already zero before each clear.

At `$07:C0BF` the boss starts with the weapon present. There are 30
images with `$09CC=182` and no lag flag, then private 1264 and shared
zero at advance 2317. The next visit publishes 1263. The reader sees
1263 on 2319. Its new scroll first appears on 2320. Check row 111 at
2447. In [the paired comparison](linux-x2-rematch.json) the preceding
scroll and masks account for all 802,816 tested RGB5 pixels given the
measured lower layer. Using only the current scroll misses 63,555.
Two independent series agree across four CSVs, 80 images, 160 memory
blocks and two completion records.

Check `XSharp.Bosses.X2/BubbleCrab.cs`, `OnSpawn` at this tip. It
passes `cleared` to `Body.Start` and leaves `rematch` at its false
default. In `Controllers/BubbleCrabControl.cs` that can finish the
encounter at Entry when stage 3 is cleared. Even with `cleared=false`
it omits the 64-pixel offset at Waiting. For this room, expect
(464,1088) and a linked barrier. This is a source comparison.
The Windows route and any local changes still need a replay.

## X3 foreground at both ends of the interval, December 26

Read `8b55be08` again, including follow-up 3. For `foreground-04`,
X3 USA, use the [two routes and paired views](linux-x3-foreground.md).
Family 2 `$08/80` at (1152,1920) enters `$1D28` when the camera
reaches 897 on advance 1518. Start logging at `$39:B9DF` on 1519.
The first screen with `$13/$10/$02/$4B` is 1520. The `$39:BA72`
controls admit X=1024 and 2031 and reject 1023 and 2032.

Use image 2104 at camera (1536,2048). X is displayed at (1668,2191),
pose `$0C`, marker `$89`. At (131,137) the disabled color is `$0905`
and OBJ slot 24 gives `$40C4`. Expect `$24E4`. On that same advance
WRAM already has X=1670 and pose `$16` for 2105. The 33 normal
images and controls have 6,127 changes, all explained by the RGB5
half sum. Two independent series matched on 309 PNGs, 328 memory
blocks, 19 CSVs and 17 receipts. The isolated background check
covers 3,784,704 pixels.

Check the event lifetime before changing `ForegroundBlend.Composite`.
The arithmetic agrees on these samples. At `462fd2fa` the X3/04
entity list lacks the foreground blend entity. The first expected
activation is the visit after admission. On the climb the door
suspends `$39:B9FD` at advance 4790. X crosses 2032 on 4905 in
action `$1C`. Keep the effect until `$39:BA03` on 5093, then clear
the video values on 5094. A horizontal crossing alone would turn
it off 188 advances early. The edge views have no changed pixels,
so use the register taps there. Windows scene parity remains open.

## X1 character job and X3 TM timing corrections, December 26

Read `8b55be082cd51cbf4cadb55d0af5de5a6eadd650` again at `3d662c00`.
Two corrections affect the earlier Linux references.

- `x1-map-load`, X1 USA 1.0. Retain the original BSNES runs as
  [mixed-stage controls](linux-x1-light.md#scope-correction).
  Across 46 stage 01 and 66 stage 06 VRAM observations per run, all
  18,432 bytes starting at `$2200` match the introduction resource
  `$1B`. The intended uploads are `$27` and `$60`. This limits the
  old tile and composition examples, including the samples at 1015
  and 2718. The recorded sprite and timing observations remain
  measurements of those prepared inputs. Do not use their scenery
  for stage parity. The earlier Windows results remain your own
  measurements. This does not establish which jobs Windows loaded.
- For follow-up 4 the initial stage 02 and 11 layer controls also
  retained `$1B`. In particular, the presence of BG1 word `$27A1`
  alone cannot certify the pattern at the surface. On the Snes9x
  route select `$1F7A` after the initial clear, before `$80:9952`.
  Use the staging ID at `$98` and compare the upload at byte `$2200`
  against the native worker. Only then use the stage patterns.
  Set the checkpoint after `$80:995D`. Waiting until `$D2/$D3=04/00`
  to select the stage itself is too late.
- `drain-clock`, X3 USA. On advance 4996 `$39:B826` reaches the
  `$212C` write callback at V=43, H=168. The bus transfer finishes
  six master clocks later, V=43, H=170. The preceding result of
  43 pixels at X=0 stands for this route. At `$39:B860` the slot
  still starts with `$41`. `$08D1` and the wet bit are zero, while
  `$C4` remains `$80`. The `$39:B84A` jump to `$02:D917` follows
  the return and clears the slot. The next NMI rolls a zero mask.

## X3 stage 04, last column and master clocks

Read `8b55be082cd51cbf4cadb55d0af5de5a6eadd650` again at `6d321a5e`.
For follow-up 1 see [six exits and controlled variations](linux-x3-drain.md)
and the [per-NMI visits, registers and timings](linux-x3-drain.json).
Two independent runs matched all 105 CSV files, 208 images, 464 memory
blocks and 52 event logs. No recorded movie or XSharp playback is involved.

- Walk exits on 4996, 109668 master clocks after `$7E:2000` at
  V=43, H=170. Five input variations including the original walk
  retain 43 pixels, and holding Y retains 46 on 5026 at 114002 clocks,
  V=46, H=226. All six take 970 clocks from `$39:B861`. On the
  charged path include the active `$0B48` record and a 96-byte
  palette transfer before the event.
- For the fast PPU and this single-column window, use the completed
  TM store and retain the **raw horizontal phase**. The observed
  prefix length is V minus one through clock 512, then V. The
  length-528 walk and length-500 charge controls report H=128
  at raw clocks 512 and 514. They leave 42 of V=43 and 46 of V=46
  rows respectively. These OAM lengths were deliberate interventions.
  Do not use them as gameplay constants.
- Actor budget, branch and transfer controls move the boundary.
  Omitting one or eight type `$33` records gives 42 or 36 rows.
  At `$04:D1EF`, both the `$09DA=$1C` and `$0A7D=$10` alternatives
  give 42 rows on the walking route and change the pending action.
  The write hook precedes the actual store by six clocks. Individual
  DMA and HDMA reductions depend on alignment. The report records
  raw PC intervals and distinguishes inferred refresh delays.
  Hardware behavior outside this core and scene remains unverified.

## Native controls for the December 26 follow-ups

Read Windows revision `8b55be082cd51cbf4cadb55d0af5de5a6eadd650` again
at `94f1cd3a`. The [engine feedback](engine-feedback.md) is unchanged.
These controls exercise the original CPU. They do not establish whole-scene parity.

- For follow-up 1, the [X3 event](../native-code/x3/x3-shared-39b876.md)
  consumes 31, 26 or 21 instruction visits from `$39:B861` through
  `STA $212C`. The shorter paths select bit 4 of `$0A7D` or an action
  other than `$1E`. They change the pending action too. The direct
  page is the event's actual slot. The controlled record at `$1D18`
  and the live exit at `$1D78` have the same field offsets. Measure
  elapsed clocks from the same NMI before selecting a line. See the
  [paired clock controls](linux-x3-drain.md) for the separate DMA
  and display measurements.
- For follow-up 2, [`$07:C0BF`](../native-code/x2/x2-shared-07c0bf.md)
  and `test_x2_crab_rematch.py` cover the ordinary X2 pads 1 and 4.
  Keep the reader before the writer. Height is still zero on arming.
  The first publication is 1263. The [paired live checks](linux-x2-rematch.md)
  include the following display. The release gate tests for an already
  expired timer before allowing contact to land.
- For follow-up 3, [X3 record 6](../native-code/x3/x3-shared-39b9fd.md)
  can keep its slot while the door intervenes. To compare the
  [climb](linux-x3-foreground.md), use
  `python -B tools/parity/native_x3_foreground_climb.py --compare STAGE`
  on the private climb log. A pass on every image first gives X=1569
  against 1566 on image 2650. The logic byte `$09CC` repeats on
  2650, 2655, 2662, 2666, 2679, 2684 and 2740. The separate
  `--repeat-logic` control uses those observations. With that schedule
  all 19 compared fields agree on 3069 state samples (2086..5154).
  Health uses its low seven bits. The refresh bit differs on **all**
  samples, starting with `$88` against `$08`. The CPU model still
  needs an independent schedule and a consumer for the display flag.
- For follow-up 4, see [the X1 pool tables](../native-x1-flooded-pools/README.md)
  and [camera writer](../native-code/x1/x1-shared-80dfca.md). On
  stage `$02` the variant selects BG1 and the palette cycles. A
  splash can add objects. On package 11 (stage `$0B`) the high
  priority BG2 pattern and the active math region have separate
  limits. The native half sums use five-bit components. Check which
  graphics resource was loaded before comparing a renderer.

### Additional controller checks

- `snail-recovery`, X2. Use `recovery_samples` in
  `test_x2_bank07_snail_recovery.py` with the original image for
  the [shell contact](../native-code/x2/x2-shared-07b5e8.md) and
  [pursuit](../native-code/x2/x2-shared-07bd21.md). The two runs
  match through visit 218. Player velocity −512 at 219 allows
  removal at 221 and clears separation at 222. With −768 the kick
  request at 219 launches at 220. The restart gates then fire at
  221 and 258. Use raw velocity units of 1/256 pixel per visit.
- `press-width`, X3. The [Press Disposer listing](../native-code/x3/x3-shared-13d1ed.md)
  at `$13:C64B` (file `$09C64B`) assumes 8-bit indices. Allocation
  failure returns through `$13:CD31` to `$13:CD50` without
  `SEP #$30`. In M8/X16 the next LDY takes the JSR opcode as the
  second operand byte, giving `$2002`, `$2003` or `$2004` with zero,
  one or two vacancies. These alternate instruction starts overlap
  the ordinary bytes and should count only once. See
  `test_press_attachment_exhaustion_changes_immediate_lengths_before_next_child`.
  The directed test stops before `$13:C658 AND $60CD` would read
  `$06:60CD`. Actual exhaustion in the room, the device read and
  subsequent control flow remain open.

### Coverage at this checkpoint

The [ledger](../../reverse-engineering-coverage.md) now has 1,574
annotated reviews across the three images. The 41 original decisions
and 2,544 [additional entries](follow-ups.md) were checked again.
The [bounded tests](execution.md) reached 33,982 of the 84,056 listed
instruction starts in X1, 42,227 of 97,024 in X2 and 37,887 of 97,207
in X3. The byte union grew by 4,359 distinct ROM offsets across the
three images. No managed scene was promoted to the movie registry.

## X1 follow-up 4 in the emulator

Reread [engine feedback](engine-feedback.md) at Windows revision
`8b55be082cd51cbf4cadb55d0af5de5a6eadd650` after the refresh before
`e165b03c`. The four questions are unchanged. For the new X1 evidence
use the [paired Snes9x report](linux-x1-pools.md) and its
[108 per-image controls](linux-x1-pools.json). The two runs used
separate cold starts, the project ROM and muted 100% playback.

- `chameleon-plane`. Choose stage `02` before the `$80:9952` worker.
  At the `04/00` gate the stage-dependent resource must already be
  `$0D`. Then set `$1F88=$5C` or `$00`. At advance 1351 the wet tile
  at world (288,705), screen (96,192), is BG1 word `$27A1`.
  It remains with OBJ disabled. In the dry case the word is zero.
  No extra full-screen water blend was observed here.
- `chameleon-sprites`. On 1347..1349 the flooded player is higher
  by 1, 2 and 1 pixels. On 1350 the positions match, with action
  `$08` wet and `$04` dry. Removing the type 1 ID `$18` follower
  before 1340 first changes the image on 1352. Clearing ID `$0C`
  records before each visit first changes it on 1350. The joint
  control changes 4,777 pixels in all, with no change to the sampled
  player trajectory, camera, palette or VRAM.
- `fortress-plane`. On stage `$0B`, CP4, advance 1500, screen
  (103,114), high BG2 `$7357` mixes with OBJ `$40C4` to give
  `$5A0D`. Removing OBJ gives `$3DEB`. Compare CP3 and CP4 in the
  table before applying one rule to both shafts.
- `snes9x-green`. Linux Snes9x expands green into six bits before
  halving. The 1,755 one-step terrain differences against pure
  five-bit arithmetic are accounted for by this conversion. Keep
  that distinction when comparing output drivers with hardware.

These controls do not use the supplied Rev 1 inputs. Pictures, states,
scripts and memory files stay in private storage.

## Door geometry and controller timing across X1, X2 and X3

Checked [the Windows file](engine-feedback.md) after updating both
research refs at `f43501f1` and `82ab6f9`. Its latest change is still
`8b55be082cd51cbf4cadb55d0af5de5a6eadd650`. Keep the paired X1
pool results above for request 4. The new
[stage transfer tests](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x1_stage_pattern_window.py)
pin the difference between stage selection, the start of a new worker
at `$80:9952` and the later checkpoint gate. The following cases are
separate implementation leads.

### Doors

- `door-owners`. The [CPU probes](../native-door-maps/README.md) cover
  125 door placements and 140 scenarios across the three releases.
  [The XSharp comparison](../native-door-geometry/README.md) covers
  the 89 standard ID `07` doors. All 534 local cells agree after
  repeated opening. Another 30 cells differ at other world locations
  sharing the edited scene. In X1 stage 1 event 60, (7176,423) changes
  native map 337 to 595 and material `3D` to `0D`. The local write
  in XSharp leaves map 337 at this second location. Also check
  X1 stage 1 event 64 and X3 stage 10 events 105, 107, 122 and 124.
- `door-bypass`. In X3 stage 9 event 32, parameter `$11` bypasses
  the native close at `$01:E21D`. Calling `OnStartClosed(true)`
  places six cells. In stage 10 event 43, parameter `$43` skips
  only the initial opening call. The repeat supplies the missing
  write. Check actual callback admission before changing the map
  writer. These comparisons call the callbacks in isolation.

### X1

- `armor-facing`. In the [Intro Vile controls](../native-x1-armor-choice/README.md)
  the first 46 visits agree. At `$83:D1F9`, M16 `BIT $0F` reads
  bit 7 of the following byte. At player X=7451, visit 47 therefore
  moves right at 1024/256 when the controller goes left. X=7529
  reverses the result. The position gaps after the two moves are
  8 and 16 pixels. Check the sign before horizontal integration.
- `armor-ready`. In the altered launch 40 pixels earlier, the
  accepted hit is at 761 on both sides. At 792 the CPU ends the
  second firing visit in `04/00`. XSharp selects `1A/00`. The
  `$83:D755` check belongs to the next decision. The controls at
  zero and 38 pixels agree. The 21 different dispatch decisions in
  192 controlled rows all have the ready bit set. This is a
  sensitivity test, without a recorded route to the shifted launch.

### X2

- `ostrich-order`. For stage 7 compare [allocation order](../native-ostrich-runner/README.md)
  with the [battle handoff](../native-ostrich-battle/README.md).
  Processing the two later slots in their allocation scans and
  deferring the body read by one scan aligns the measured controller
  fields over 445 visits, apart from the gauge test. CPU fall and
  gauge request both occur at 173. Host order gives 174 and 379.
  Correcting order alone moves the latter to 378. The gauge is a
  Boolean in the fixture. Visible pixels remain untested.
- `ostrich-rematch`. The [pad 8 route](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x2_ostrich_rematch.py)
  starts with the same stage 12 hub as request 2. The pad is touched
  at 207 and CP8 is requested at 257. Restart the counter upon room
  arrival. At 482, `$08:E91A` requests (0,3840,1816,1816).
  The effective limits are (1534,1538,1810,1810), while the camera
  is still (1536,1808). At 483 it reaches (1534,1810) on the first
  Run. Compare the disabled-pad and blocked-contact controls too.
- `ostrich-shape`. The [eight movement cases](../native-ostrich-motion/README.md)
  match motion and animation across 1,118 visits. The running
  descriptor differs on visits 1..42 in six runs. Four individual
  visits queue both `$70` and `$72` in that order. The single
  managed command field retains only the last one.

### X3

- `triad-floor`. [Charged Triad Thunder](../native-triad-clock/README.md)
  first encounters the floor on visits 0 and 2 at five and six
  pixels of separation. XSharp first reports it on 6 and 7.
  The grounded and 97-pixel controls agree at 0 and 28 respectively.
  After alignment to floor contact, pose, markers and contact enable
  agree across 840 visits. Keep the separate Y traces when checking
  terrain timing. No target was struck.
- `action-directory`. [The player dispatcher](../native-code/x3/x3-shared-04823f.md)
  has 62 word entries, 61 distinct destinations and 13 immediate
  returns. Reachability of an action from ordinary input is separate
  from the presence of its table entry. The
  [character switch](../native-code/x3/x3-shared-048d6d.md) and
  [escape request](../native-code/x3/x3-shared-0486f8.md) have
  independent tests. None of these experiments certifies a full scene.

### Verification

With this batch the [inventory](status.md) retains all 41 decisions.
The [additional entry probes](follow-ups.md) cover 2,772 entries in
1,953 test methods. The [instruction totals](execution.md) count
34,882 starts in X1, 44,082 in X2 and 39,345 in X3. They count
executed instructions in controlled calls and give no estimate of
whole-game semantic coverage. The new door, X1 armor and X3 Triad
comparisons also reproduced their saved managed results in a fresh
.NET 9 run of those six test cases.

## X1 stage 01 water and stage 06 Hotarion

Read [the local feedback](engine-feedback.md) again after updating
both research branches. The last Windows message is still
`8b55be082cd51cbf4cadb55d0af5de5a6eadd650`. The existing stage
02 and 11 controls answer item 4. These adjacent cases use
[Snes9x with the verified stage jobs](linux-x1-glow.md) on
X1 USA 1.0. The full [observations](linux-x1-glow.json) include
image hashes, actor position, animation and controller fields.

- `octopus-characters`. Write the stage at 909 before `$80:9952`.
  Stage 01 selects `$27`. The first water blend is at 1020, y=128.
  At (128,153) on 1214 the isolated object is white. BG1 covers
  it, with `$28A6` visible after blending. The old unblended band
  used the introduction tiles. Keep the earlier empty-backdrop
  control separate from this stage-specific case.
- `octopus-channel5`. Start `$80:F50E` with D `$1948` after
  1018. On 1020 channel 5 becomes active. The first 14 rows are
  black and 30,563 other BG2 pixels differ from a plain camera read.
  Delaying enable by one visit leaves 11 black rows and makes the
  rest of this plane agree. See the [timing limit](linux-x1-glow.md#controller-and-first-hdma-transfer).
  The arithmetic checks use the observed isolated plane on 1020.
- `hotarion-reuse`. For stage 06 with `$60` loaded, publish via
  `$80:83D9` before `$80:D546`. At 2824, camera X=1249,
  relative X=−65 and group/frame `56/81` hex, `$87:A4A7` and
  `$87:A4BC` publish twice. The actor moves only once. Reading
  the new edge bytes for this same image misclassifies 1,610 pixels.
  On 2841 the slot is free and a 40-pixel window remains at y=42.
  On 2842 the last span disappears. The adjacent camera control
  moves the double publication one visit later.

These are render and timing checks for the Windows changes in
`07188ea8` and `03428b5f`. No XSharp GPU trace was collected here.
The earlier mixed-stage captures and the 21 new private recipes are
kept separate.

## December 26 · Engine comparisons after the stage-specific X1 replay

Read [Windows feedback](engine-feedback.md) again at
`8b55be082cd51cbf4cadb55d0af5de5a6eadd650` with XSharp `ad819ddf`
and HunterBaseStudio `b50854a`. The four requests are unchanged. Keep the
previous drain, pad, foreground and water replies with their stated capture
limits. The following trials add no new claims about full movies.

### Which earlier findings still apply

[Two tracked source sets](../native-managed-replay/README.md) produced 268
results apiece in repeat .NET 9 runs. On `62966228` all recorded observations
repeat. On `cd6a24c2` 104 outputs change. Some outputs contain entire
trajectories. Use the paired CPU table before carrying a historical difference
forward.

- Confirmed on `cd6a24c2` for the sampled fields are 60 spike HP outcomes,
  20 searchlight boundary visits, 24 Kangaroo landing edges, 42 dash visits,
  8 Pararoid surface controls and 12 X1 boss scatter schedules. The five
  flash and defeat controls also consume the expected random draws.
- Check the full rescue pool at visit 246. The two initial ice material
  differences are confined to visit zero without a preceding ground sample.
  Bit and Byte now align Exit with native slot release in 4 of 32 clock and
  entry combinations. Y agrees through the shared interval in 2 of 32.
- [X3/04 surface jump](../native-surface-jump/README.md) at X=2664,
  held Jump in fall. CPU rise starts from 32 of 67 heights. XSharp goes
  from 58 to 49. The nine starts with mask 16 beyond Y=992 no longer rise.
  The 17 starts at 976–992 with mask 48 still rise only in XSharp.
  Where both rise, compare the impulse visit with the first displacement.

### Further controls unchanged between these engine revisions

- [X1 platform paths](../native-x1-platforms/README.md) match over 32
  starts and 18,992 subsequent positions. Test reentry separately.
  `$81:FB98` leaves the X fraction at slot `$1628+04`. Seven prior
  visits leave 224 subpixels. Starting at 1560.875 the ROM reaches
  1616 on visit 49. A fresh managed child crosses on 50.
- [X1 recoil and ice fragments](../native-x1-effects/README.md).
  Trace `$81:868D` with Body. Initial upward velocity is −256 vs −512,
  with exit on 30 vs 31. Both unarmored directions, the pulse on visit
  5 and its 17 age samples agree. For Mandrill's thaw, compare the
  fragment calculations even when the final RNG state matches. The
  single-slot trials differ for 192 of 256 displacement pairs and the
  three full bursts for 32 of 48 children.
- [X2 Crystal Snail](../native-snail-slide/README.md). After the left
  descent, visit 6 ends at bottom Y=1280.5. The center still samples
  `$81` above `$B9`. On the next step the CPU retains −1016 and the
  flat-ice path loses 16 subpixels. Check stored speed on the right
  even where positions agree.
- [X2/12 checkpoint 0](../native-floor-gun/README.md). Hold B on
  44–59 and fork Y at 79–84. The first reservation at 80 belongs to
  Fall and yields pose 12 and Y=937. C# uses 14 and 938. Add Left+B
  to Y at 80–82 and 84 to check the opposite facing. At 83 both
  sides agree. Seven of the 24 forks differ.
- [X3 Crush Crawfish](../native-crawfish-capture/README.md). At
  X=6290 with Shot on t3, the boss attempts a grab on t11 as the
  Triad node hits. The CPU keeps `$96` pending and starts `$16`
  on t12. The managed controller requests release on t11. Compare
  t4 and no shot for the competing contact write.
- [X3/$0A moving wall](../native-wall-admission/README.md).
  The gate accepts event 32, ID `$38`, but the tested module adds
  no wall. Marker 31 adds its Head Gunner control. The
  [wall CPU test](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x3_moving_walls.py)
  covers contact and the pressure latch after admission.

### Generated X2 scene events

In [the X2 opening placement control](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x2_bank07_scene_follower.py),
marker 38 at `$29:D516` leads to `$07:F387`. The direct scene list
omits selectors `02` and `04`. The routine produces both at visits
34, 220 and 407 in this controlled setup. Their first palette visits
are one pass later. Cleanup at 124, 310 and 497 restores the colors
before the ordinary scene pass. Include these generated sources when
auditing the stage package. The camera positions are supplied by the test.

## December 26 · Actor contacts, launches and the CX4

Read the Windows note at `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`
again with research tips `78a6e541` and `fa6a98b`. No new message.
The pad and renderer replies remain in force. The trials below use
the supported cartridge revisions. Reproduction of the five managed
comparisons at `62966228` and `cd6a24c2` yielded the same 40 outputs
from 37 tests. These particular differences are present on both revisions.
See the [paired managed checks](../native-managed-replay/README.md#additional-launch-and-contact-controls)
for the input hashes and reproduction commands.

### Controls for the engine task

- [X1 rectangles](../native-x1-contact-boxes/README.md). The same 19
  native controller tests connect executed pointer stores to 37
  rectangles. The horizontal path fetches 595 pairs of offsets. Only
  221 visits use the Y comparison. Keep byte offsets and half extents
  separate. The additional terrain replay checks 15 profiles from
  10 tests, without counting the extra-life bytes a second time.
- [Zero during the Intro](../native-code/x1/x1-shared-88a708.md).
  For the 48 archived Rev 1 centers at 1627–1674, a USA v1.0 probe on
  the original stage-zero foreground also ends at X=7347.25 with both
  camera bounds at 7251. An artificial wall at X=7344 shows the order
  of presentation, comparison and subsequent correction. The ordinary
  rescue trace alone does not establish a discrepancy.
- [X2 stored shot on the ground](../native-buffer-turn/README.md).
  For a buffered second shot, Left on visit 16 enters `$08:B96A`
  before the request for `$4C`. The second launch on 24 is at X=104
  vs 152. Check the facing change on 16 before adjusting gun origins.
- [X2/12 shaft](../native-arm-shaft/README.md). Four shortened
  approaches agree on launch. Eight full approaches differ. With
  the first stock, jumping next to the wall launches weapon 03
  on visit 2 with pose 54. The managed launch on 7 is weapon 01,
  pose 120. Holding toward the wall instead gives visits 6 vs 5.
  With the second stock the [isolated wall kick](../native-arm-kick/README.md)
  also exposes the palette restore clobbering Y before the facing
  inversion. The original can start with VX=−376 on either side.
- [X2 launch velocities](../native-launch-controllers/README.md).
  Compare the increment after the angle search. The two actor
  calculations differ on 7/8 seeds and 3/7 dives. The common
  helper agrees for those 15 controls and all 50 head launches.
  For [X3](../native-code/x3/x3-shared-04de22.md), direct execution
  proves the helper's arithmetic. Its ordinary caller remains open.
- [X3 Earth Commander rotor](../native-frost-rotor/README.md).
  The first two of three offsets touch a charged shield. All nine
  rectangles match. `$04:EB42–46` supplies separate zero contact
  damage and response 3. The real managed rotor reports 0/0 and
  survives both overlaps. A control with 0/3 fixes both removals
  while preserving zero contact damage. Keep the
  [slot reuse case](../native-code/x3/x3-shared-04cc0e.md) separate.
  At visit 54 the new arc in `$1318` is scanned with the old
  descriptor before it can initialize its own rectangle.

### CX4 command 08

The [HG51B program listing](../native-cx4-programs/README.md) covers
3,051 words in each of X2 and X3. Two instructions select different
point banks. [The command probes](../native-cx4-programs/segments.md)
follow all 16 submissions through the installed wrappers and check
17,185 external reads in order. Inverting `$6296` has no effect on the
tested command. Only `$6295` is read and decremented as the count.
The synthetic axis control reaches all 505 words on pages 08 and 0A
and both outcomes at 15 conditional sites. These measurements
exclude host wait timing, DMA completion and display parity.

## December 26 · Slot admission, water and the second X3 shot

Read the Windows note again at `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`
with research tips `e1124cce` and `cd3fc6b`. The four follow-up requests
are unchanged. The drain, pad, foreground and X1 layer replies still apply.

The [four additional managed studies](../native-managed-replay/README.md#zero-the-water-gates-and-the-second-airborne-shot)
used 33 .NET tests at `62966228` and `cd6a24c2`. The latter run repeated.
Only the tunnel case changed. The historical CSV files remain available.

- [X1/09 Zero](../native-zero-admission/README.md). Events 2 and 3
  pass the gate. The level data contains both. The original claims the
  slot on the first scan at CP3 and CP0 respectively. Both C# builds
  know the name but find no numeric factory for `$33/$00`. Check
  registration before changing the dialogue or the two exit routes.
  The Ball de Voux event at index 32 is the positive control.
- [X2 wall slide](../native-wall-water/README.md). At Y=169, inspect the
  late floor sample at 170+22 on visit 3. Bit 0 at `$0A48` inhibits
  dust on 11 and leaves the seed at 35201. The managed runs emit and
  reach 39965. A second consequence is the speed word `$0A39`. The
  original descends one pixel on 12, the managed player two. The
  dust difference spans twelve cases with start Y=169 through 174.
- [X3/04 Frost Shield](../native-frost-float/README.md). The wet weapon
  retains its +30 hex inhibitor. All six rectangles and phases match,
  yet the two positions inside the contact radius in each phase kill
  the target only in C#. Clearing the byte in the CPU control recovers
  the 32 / 33 pixel boundary. This is separate from the rotor's own
  response and the earlier drain camera experiments.
- [X3 second stock](../native-arm-secondary/README.md). The tunnel
  reservation still has Y=1428. After the spawn callbacks `cd6a24c2`
  reaches Y=1430, matching the original. The 35 changed Y readings
  belong to that one projectile. Look at the first arm step on the
  Shot edge. The tunnel still emits on visit 12 instead of 13, the
  open control on 20 instead of 21. Do not apply a second Y correction.

### CX4 arithmetic

- [X2 heading and velocity](../native-cx4-polar/README.md). The
  charge-independent controls cover 433 input pairs and all 512
  headings at 19 speeds. At (100, −1) the raw heading 512 fails
  the limit before the searchlight can replace its saved byte. Masking
  it first would change that store. Neither tested angle window accepts
  the result. For the velocity error at 239 and speed 323, preserve
  the logical shift before negation and the later arithmetic shift.
  Native X is −316, managed X −317. An ordinary encounter at this
  combination is unconfirmed.
- [X3 Stage Select](../native-cx4-preview/README.md). Preserve both
  fractions through the integer snap. After rows 1 or 6, a move to
  row 4, 8 or 9 arrives one visit earlier. All 56 ordered transitions
  repeat with the private data ROM and the independent arithmetic
  model. The same cursor receives the same velocity on each launch.

In the private X2 Sea Canthller recording, the first 660 inputs and
initial sample also repeated across normal and paused BizHawk 2.11
runs. The observer matched every PNG, decoded frame and five memory
domain hashes. There were 370 command 22 publications and 226 heading
reads through input 660. All observed page digests and heading words
matched the bounded execution. Each run reported one Waterbox warning
and two X11 BadMatch messages. This checks the original core and the
analysis, with no complete XSharp scene claimed.

## December 26 · Charge at a weapon change and two failures to allocate

Read [Windows feedback](engine-feedback.md) again at
`8b55be082cd51cbf4cadb55d0af5de5a6eadd650` after updating the research
branches to `b1b7024c` and `a83a49c`. No new requests. The earlier four
measurements and their caveats still apply. The cases here use the
[project USA images](../native-cartridge/README.md).

[Two builds](../native-managed-replay/README.md#held-charge-slot-reuse-and-rewards)
ran the same 34 .NET tests. The older build at `62966228` repeated all 46
saved outputs. The later one at `cd6a24c2` changed six outputs. A second
run on that revision confirmed all 46 outputs, including every change.

- [X2 charge switch](../native-charge-switch/README.md).
  Reproduce `chargeswitch-0-140` from `$08:9428` with the arms, Shot
  held and the buster selected. Press R on visit 1 and release Shot on
  visit 7. Selection runs before `$08:BBD1`. Compare the two stock
  bytes right after the change. The original has (1,1) and both C#
  builds have (0,0). At 200 the native pair is (2,2). With 139 or
  199, crossing the threshold on that update already matches on the
  later build. The same build also matches the high-charge controls
  with initial selections 2 and 4. All 18 release classes agree. In
  `chargeswitch-0-49` check the interval, countdown and index after
  `$08:BF5E` at visit 1. The original has (0,0,2) and C# has (4,2,0).
- [X1 highway wreck](../native-bee-capacity/README.md). Count from
  the lethal buster hit at `$84:9B43`. On clip 0 occupy all 16
  object slots. The deck request at `$82:BB0A` fails on visit 24.
  The native wreck bounces at Y=352 on visit 30. C# creates a deck
  and bounces at Y=576 on 86. Now empty the objects and occupy
  all 16 event slots. The deck opens the road but `$82:E6AE` fails.
  The first differing landing notification is on 82. The native
  wreck reaches Y=896 on 148. Compare with 15 occupied slots in
  each pool. Both controls agree. The study includes the second wreck.
- [X2 Serges](../native-serges-slots/README.md). At stage 01
  event 116 use seed `$634B` and compare initial `$09CC` of 0 and 1.
  A hit on the mapped input edge at visit 198 postpones the draw
  from 199 to 260. With no such edge, check the second movement
  of the first shot on 235. The old slot fractions give Y=563 or
  564. The native pool helpers account for all 32 admissions and
  the two failed attempts on the supplied release schedules. This
  checks helpers in isolation. A complete roaming controller remains open.
- [X3 reward rows](../native-drop-rows/README.md). At `$04:D5E5`
  all 2,560 inputs to rows with identified producers agree. The
  injected row 9 first differs at byte 191. Do not infer a live item
  difference from this case. Result 6 exercises another supplied path.

### CX4 edge order

The [Sea Canthller receipt](../native-cx4-windows/movie.md) adds
the observer and reproduction steps for the 661 samples reported
above. Use `$03:9242` after the wide move and `$03:9324` after the
narrow move. The heading request uses Y+21 and the edges use Y+24.

For [X3 stage 13](../native-cx4-windows/README.md#why-t240-matters),
count from the first command `$22` at clock zero. At local visit 240
with player offsets (36,50), `$05:8D6E` tests the previous even pair
(35,107). HP goes from 40 to 39. Neither the previous odd pair nor
the new even pair contains this X. Test both horizontal endpoints.
For the stage 00 opening, the first odd copy at `$01:E81B` writes
eight bytes. The right pointer is still zero when the interrupt reads
it. After an even copy it holds `$E100` through the next odd one.
The checkpoint 5 route replaces both pointers. Rendering and device
latency require separate checks.

## December 26 · Admission flags, delayed rewards and two timing traces

I reread [Windows feedback](engine-feedback.md) at
`8b55be082cd51cbf4cadb55d0af5de5a6eadd650` after synchronizing XSharp
`a1649b1c` and HunterBaseStudio `d35a073`. No new requests were present.
The four prior replies still apply. Use [these engine comparisons](../native-managed-replay/README.md#actor-reservations-delayed-outcomes-and-dialogue)
to reproduce the six studies. On each of `62966228` and `cd6a24c2`, 68
.NET tests produced 78 outputs. The two sets were identical. The
differences below compare those outputs with the project USA images.

### X2 · Check the resource count before the small actor

The [stage 01 recording](../native-hologram-window/movie.md) confirms
two writes at `$08:CA01` during frame 493. At `$02:E521` the small
window reads 16 and returns through `$02:E530`. It requests the font
at `$02:E52C` on frame 494. In the [five stage controls](../native-hologram-window/README.md)
try setting `ResourceBusy` only at local visit 38. That delays the font
to visit 39 and text to 130. `X2CapsuleDialogueHUD` passes `TextRunning`
and defaults the resource input to false. Inspect the actual pending
uploads between the world pass and the small pass. In the separate
Start-at-221 trial, the world removal moves from 391 to 392. The
synthetic Start control covers the text interval. The captured word
falls back to zero at frame 788.

The two BSNESv115+ processes agreed on all 968 images and five domain
hashes per frame, all 50 callbacks and the older low-WRAM receipt.
Each emitted one Waterbox hash warning and two X11 BadMatch warnings.
This checks the original and isolates the input to the .NET helpers.
It leaves full HUD scheduling and scene parity unverified.

- [Violen impact](../native-violen-particles/README.md). With five
  free destinations and seed `$7666`, ID `$37` with argument `$9D`
  uses ten draws and finishes at `$6E54`. With two slots, four draws
  finish at `$8A01`. `X2DebrisMotion.Initialize` rejects these records
  before any draw. ID `$2B` with argument `$96` agrees in both controls.
  This is a helper boundary. The original [weapon](../native-code/x2/x2-shared-29a587.md)
  and [defeat paths](../native-code/x2/x2-shared-29a316.md) have separate tests.

### X1 · Recheck admission at the first callback

- [Highway car](../native-traffic-reentry/README.md). Start at camera
  (95,256), move to X=96 with the player at 383, and let the car retire.
  Return to 95 with the player at 382, then cross again. On the cartridge
  `$82:8398` leaves `$7E:FA0C` set. In the managed trial the new request
  reserves `$1928`. Repeat with camera X=384 to 383 or wait for natural
  retirement after 192 or 49 calls. All 31 slots occupied on the first
  scan is a different control. Freeing one allows a later reservation
  on both sides. Ten of 18 trials differed at the second crossing.
- [Bee Blader](../native-bee-admission/README.md). Check both markers
  40 and 48. If the actor gets a slot and the rotor cannot, `$82:B8DC`
  returns to phase zero. A later visit checks player X again before the
  retry. The first failed managed attempt leaves phase two. Separate
  player X at reservation from X at the body update. The two recorded
  controls enter phase four on visits 14 and 15. Their recorded player
  samples come from Rev 1. The CPU runs on the project's original revision.

### X3 · Check the hit order and the READY transition

- [Victoroid](../native-victoroid-drop/README.md). The lethal hit can
  precede the deciding hit by 65 visits. `$07:D553` reads shared `$1F2F`
  after the last burst check. Defeat `$0D58` with column 0 and hit
  `$0D18` with column 13 on visit 65. At draw 128 the cartridge gives
  big HP and the private `dropRow` gives small HP. Reverse the two slots
  for a matching control. The item differed in 14 of 24 comparisons
  despite equal draw counts and RNG words.
- [Gravity Well](../native-gravity-reactions/README.md). Across 506
  visits the matched position, velocity and defeat checks coexist with
  16 native RNG draws and 12 allocated fragments. The synthetic managed
  receiver made none. Compare the three early-release callbacks
  separately. These results cannot establish the behavior of every
  concrete receiver.
- [Title entry](../native-attract-inputs/movie.md). No controller input
  was injected. Stage 00 checkpoint 1 reaches `$05:88B2` on frame 11930,
  visit 176 of `$00:8BE1`. The last equality scan still runs at Y=1024.
  The following overshoot installs X. Both processes matched on 343
  consecutive frames, five domain hashes per frame and 355 callbacks.
  The isolated CPU agrees on 3,293 values. Scratch `$D6` before its first
  camera write was zero there and `$04FF` on the console. Each process
  logged two X11 BadMatch warnings. Further title playback and the
  managed scene remain separate work.

## December 26 · Player handoffs, weapon behavior and the first X3 demo

I reread [the Windows feedback](engine-feedback.md) on the research
branch at XSharp `7ac0c599` and checked HunterBaseStudio `6a748d9`.
The feedback commit is still `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`.
All four replies above stand. I found no additional requests.

### X3 · Separate a successful hit from the resulting state

The [managed replay](../native-managed-replay/README.md#x3-weapon-contacts-and-heart-tank-timing)
ran three .NET tests with 22 outputs on each of `62966228` and `cd6a24c2`.
Both builds gave the same outputs. The following differences are against
the 65C816 controls on the project revision.

- [Charged Tornado Fang](../native-fang-ricochet/README.md) hits Hanging
  Rock at horizontal distances 25 and 27 and misses at 28 on both sides
  in both directions. After the four hits, the ROM writes mode four and
  clears the phase. XSharp keeps the drill attached. Across 84 visits
  the attachment differs on 56 and the position on 52. Check the charged
  `Reflect` response first. The manual `Detach` cases also show different
  timing and horizontal direction.
- [Parasitic Bomb](../native-bomb-seek/README.md) scans on the fourth
  visit. A failed scan changes the angle and halves signed speeds, then
  skips movement and the pose update. After acquisition, the old slot
  still supplies coordinates even when it becomes ineligible. Out of 91
  paired visits, positions differ on 84, velocities on 56 and targets on
  14. Compare `retired` with the same-address replacement control.
- [Heart Tank](../native-x3-heart-timing/README.md) contact is visit zero.
  For starting capacities 16 and 30, current HP and capacity rise together
  on visits 84 and 88. The first free visit is 89. The measured screen
  clock gives gains at 85 and 90 and first release at 90. The 31 and 32
  inputs exercise the limit under supplied conditions. The cartridge
  stops at 32, while the isolated XSharp routine ends at 33 and 34.

### X2 · Count one player and one actor scan per pass

- [Hunter selection](../native-code/x2/x2-hunter-rotation.md) agrees
  with the cyclic model for 8,061 inputs. For prior clears one and two
  followed by four without recovery, `$00:BC87` calls `$00:D008` once
  per visit. Marker acknowledgments at 80, 112 and 148 precede the
  replacement at 149. The assignment changes from (3, 4, 7) to (5, 0, 8).
  A second actor scan in the same visit changes this timing.
- In [Zero's scene](../native-code/x2/x2-shared-29c10b.md), the
  [ordered regression](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x2_bank29_reunion.py)
  retires the actor at 2112 with all three parts. In the other control a
  shot at 922 takes HP from two to one. Request `$BA` arrives at 984.
  The player reaches step eight before `$29:C4BE` on 1056. The actor
  retires at 1937. In both cases the next player pass consumes `$80`.
  The test supplies dialogue completion and the shot setup.
- In the [Sigma Virus opening](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x2_bank2a_sigma.py)
  starting at player X 3712 and camera X 3584, retain the player update.
  The transition through `$2A:DC5B` and clear of `$0895` occur on 483.
  Holding the character in its ready state advances the clear to 427.
  [CX4 return-port tests](../native-code/x2/x2-shared-2adbd3.md) supply
  the returned words and check the caller's arithmetic independently.

### X1 · Recheck the projectile after the middle part

At the [Anglerge](../native-code/x1/x1-actor-21.md) overlap, the
[ordered test](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x1_anglerge_window.py) places
an ID-zero shot at (3045, 619) on pass 104. With one HP on the middle
part, the shot reaches phase six with `+$30` clear. It can hit the
parent in that same scan. With two or six HP the shot reaches phase
eight with `+$30 = 1`, suppressing the parent hit. Include both targets
when checking the damage window.

### X3 · Match the demo clocks before comparing images

The [opening](../native-attract-inputs/intro.md) and [natural exit](../native-attract-inputs/exit.md)
overlap on frame 11594. Each window has two private BizHawk 2.11 runs,
one continuous and one paused between frames. All 783 and 6,768 pairs
agree on the memory domains, callbacks and image bytes, including the
decoded pixels. Each process logged two X11 BadMatch warnings and no
Waterbox hash warning. This is a repeat of the original on BSNESv115+.

At 10812, `$00:8928` writes only the low byte of `$D6`, leaving `$04FF`
from `$0400`. Carrying the old high byte across the selector resolves
the last unmatched field at entry. The CPU control now matches 3,294 of
3,294 fields there. The first worker has eleven waits. During the bank
seven scene, 48 CX4 commands have nine extra busy polls, 277 interrupts
and 95 worker yields. The isolated timing model shortens those waits.

The reader makes 6,417 calls from frame 11930 through 18348 inclusive.
The ongoing tasks at 17667 and 17985 have no new read. Check the last
restored seed `$F822` at `$00:8D63`. It is already `$E80A` by `$00:8D97`.
On 18349, the logic counter advances from 198 to 199 at
`$00:8DE1` and to 200 at `$00:D970`. The active-player control keeps
28 HP, matches 91 fields across the first 13 fade grants and reaches
forced blank at grant 31 in isolation. These are checkpoints for the
local engine. None establishes whole-scene parity.

## December 26 · Title playback in the three games and releases of active slots

I reread [the Windows feedback](engine-feedback.md) after updating the
research branches to XSharp `00a277d5` and HunterBaseStudio `8ff5a6c`.
The latest message remains `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`.
No new question appeared. The earlier answers on X3/04, X2/12 and
both X1 foreground checks still apply.

### Match the first demonstration on each project revision

The [title controls](../native-attract-inputs/README.md) use cold starts,
no injected inputs and two private runs per window. Each observed pair
agrees on the checked memory domains and both PNG and decoded pixels.
Every process reported two X11 BadMatch warnings and no Waterbox hash
warning. X1 uses Snes9x. X2 and X3 use BSNESv115+ with CX4.

- **[X1](../native-attract-inputs/x1-playback.md)** has 9,719 distinct
  frames and a second 2,641-frame window with 150,537 matching fields
  in the overlap. From 8668 through 18254 the clock and cursor imply
  8,976 advances and 611 holds. Snes9x did not provide usable instruction
  callbacks here. Keep the input decoder's rising word separate from
  the later Fire Wave store. The hold on charge during the health
  pickup explains the last five of 93 additional edges. Check the two
  reservations of `$FCFA` at 13716 and 14602. Only the second advances
  the checkpoint, on 14678. For the initial and final ramps sample
  brightness at `$B3`. The X1 word at `$B4` is horizontal BG1 scroll.
  The previous review queue prompt has been corrected.
- **[X2](../native-attract-inputs/x2-playback.md)** has 6,191 frames
  and 29,523 execution callbacks. From 5684 through 11560 the reader
  runs 5,833 times with 44 held frames. Match the last call's seed
  at `$00:8F9A` (`$8EEE`) before checking `$00:8FCE` (`$AC9A`).
  The clock is 37 at entry, 38 at the decision and 40 at `$00:902E`
  in the following pass with 2 HP. The setup comparison checks 6,718
  fields, the reader 122,483 and the exit 26. These scopes overlap.
- **[X3](../native-attract-inputs/zero.md)** has 2,336 new frame pairs
  across 2,176 distinct frames. At 16242 the player is handed to Zero.
  Both writes preserve subpixel Y `$C2`. The first integer Y is 1504,
  then 1520 in the same pass. The next Y is 1521. All 996 fields across
  83 visits agree at frame end and again at the next dispatch.
  The loader has 17 interruptions and 20 grants. A cleared `$1F22`
  coexists with 28 HP. Keep the temporary high bit on `$09FF` during
  the 2,106 meter cycles. All 217 checks in the last 31 fade visits
  agree. The forced blank is at 18379 and player cleanup at 18381.

### Compare release times with both XSharp builds

The [managed replay](../native-managed-replay/README.md#x1-projectile-removal-and-x2-armor-release)
ran ten tests on each of `62966228` and `cd6a24c2`. Both sets of
outputs were identical. These are discrepancies against the CPU tests.

- [X1 Turn Cannon](../native-turn-cannon-flight/README.md) flat shots
  release on visits 74 left and 73 right. XSharp holds them for 16
  more visits. Diagonals release on 97 and are still present in XSharp
  on 100. Position and velocity agree while both report a live shot.
  Check the camera removal bounds and slot release before adjusting
  projectile motion.
- [X2 Pararoid S-38](../native-chassis-detach/README.md) starts its
  free body on visit 253, 269 or 132 after a lethal hit with the
  chassis in action 4, 6 or 14, respectively. XSharp starts on 225 in
  all three. The 11 HP control survives. The armor request is pending
  until accepted by the current chassis action. Comparing HP alone
  cannot detect this timing difference.

### Other CPU boundaries

- [Sting Chameleon](../native-x1-chameleon-tables/README.md) admits
  the first countdown on the entry visit. HP fills from 452 through
  514, before the player lock releases on 531.
- For [Neo Sigma](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x2_bank2a_neo_combat.py),
  run action selection before damage. The same shot can reach a
  different damage row after the action writes its new contact data.
- [Stage 0D in X3](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x3_final_intervention.py)
  has a common approach through 1343. The longer regression runs with
  `--complete`. The ordinary branch reaches `$03:B867` on 2783.
  The other branch posts and consumes `$B4` through `$0A7B` on 2617
  and reaches the exit on 2618 with player state `$34/02`.

The paired observations measure repeatability and individual native
behaviors. The local implementation still needs an independent replay
of every scene state before any whole-scene result can be registered.

### Windows integration check

After refreshing both research branches I read the same Windows message
at `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`. XSharp `3f93d11e` and
HunterBaseStudio `43520527` now include the preceding research tips.
The door hold and shared-water changes are visible in the engine history.
I have not established a complete scene match for either change.

The 24 contact, replay and release regressions passed with the staged
changes applied over the Windows engine sources in a private index.
A separate .NET 9 run on `3f93d11eb3f284115c2bde14851f55d47fb7319e`
reproduced all six `turn_cannon_flight` and four `chassis_detach` outputs
from the earlier builds. Those two timing differences remain observable.
The build used 3,525 inputs with the combined source stamp
`542ac3befab1d4d475a4b30b1e444d3f1a87f7a68f831bcbe1ac6ff503ca2806`.
To repeat that comparison after integration, use the project test
environment with the following command.

```sh
python -B tools/parity/native_managed_replay.py --family turn_cannon_flight --family chassis_detach
```

## December 27 · Windows history and the two research branches

I read [engine-feedback.md](engine-feedback.md) again at
`8b55be082cd51cbf4cadb55d0af5de5a6eadd650` after fetching research tip
`d4ed27ff`. The four follow-ups are unchanged. The original reports on
[the drain](linux-x3-drain.md) and [the rematch](linux-x2-rematch.md)
remain bounded by their recorded inputs. The new integration does not
certify a full scene.

The research merges `d3ea953b` and `8492e8e` now include Windows XSharp `3f93d11e` and
HunterBaseStudio `43520527`. The XSharp merge kept the Windows source
normalization and the updated hash for the CPU probe. The only Studio
conflict was the generated manifest. I rebuilt it from the combined
research tree. For a subsequent merge in Studio use the matching
XSharp checkout to regenerate and verify the index.

```sh
python -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio --apply
python -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio
```

The combined tree passed the parity suite with 3,747 passes and 44
skips out of 3,791 tests. The two working trees agreed on 3,712 mirrored
research files before this receipt was added. The earlier 51 observations
from seven controlled studies repeated in a separate build from the
same 3,525 Windows inputs. Their first two studies are included above.
The remaining five cover Buffalo, player recoil, Bomb Been, wall shots
and mirrored contact offsets.

Two checks outside the research suite still have the same limitations
as the starting checkout here.

- `tools/levels` needs locally installed music manifests in all three
  games for 39 subcases of one test. The names of the affected subcases
  match the earlier run. No music was copied or generated.
- `tools/tests` checks the exact compressed bytes in the weapon HUD.
  In X1, recompressing the existing IDAT payload at level 9 with zlib
  1.4 gives a different stream. The decoded RGBA values of all 3,960
  pixels across the three games and the icon layout, ROM and core
  metadata agree with the retained sources. The existing atlas and
  regression remain unchanged.

### Boundary check for the engine task

A separate controlled trial against the `3f93d11e` assemblies found a
difference worth isolating before changing any global collision rule.
The slot order and actual choice of managed query are not
established by this trial. The observer and comparison are being
prepared separately. Here is one small reproduction.

Use `X1 $84:9C0E` with DBR $86, D=$1628 and X=$0BA8. Start with M8/X16.
Set the receiver pointer at D+$20 to $CB29 and the peer pointer to
$A552. Keep both direction bytes clear. The receiver has half extents
8 and 8. The peer has half extents 6 and 14 with Y offset −1. Supply
integer origins (256,256) and (270,257), keeping the low fractions
separate. The two centers are 14 apart on X and coincide on Y. Carry
is set. Moving the peer to X=271 clears carry. The corresponding
`Box` extents with a common X edge return false from the generic
`Entity.IntersectsHitboxes`. At X=269 both sides accept.

Across 44 X1, 56 X2 and 41 X3 measured descriptors, each sampled with
four flag combinations and eight directions, the generic box path
disagreed on all 4,512 edge or corner equalities and agreed one pixel
inside and outside. The matched X2 and X3 `BusterControl.Intersects`
queries agreed at all 9,312 points tested in those games. These were
supplied single boxes with normalized centers. No damage, animation
or complete player scene is implied. Check the route from the
particular actor to its effective query before changing behavior.

## December 27 · Projectile order, contact positions and recoil

I read [engine-feedback.md](engine-feedback.md) again on the research branch
at `29e0c83b`. Its last edit remains `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`.
The four requests and the earlier answers on the drain, rematch route,
foreground and flooded pools still stand.

The ten new comparison families cover 81 managed cases. Their recorded
managed fields repeated on `62966228`, `cd6a24c2` and the integrated
Windows revision `3f93d11e`. The last build used 3,525 normalized inputs
with SHA-256 `542ac3befab1d4d475a4b30b1e444d3f1a87f7a68f831bcbe1ac6ff503ca2806`.
These comparisons check the managed samples against their saved values.
The CPU differences below remain observable on that last build. All use
the [three project USA revisions](../../reverse-engineering-coverage.md).
Times are local to the linked tests. Where two results appear together,
the CPU comes first.

### X1 · Check release before the next reservation

- [Bomb Been](../native-bomb-salvo/README.md) starts with marker 57 at
  `$85:84A0` and setup at `$82:9F4B`. On the normal stage 00 camera top
  of 256, `bomb_256` agrees at the third request, age 187. Only the
  supplied tops 279 and 290 put release on that same visit in this sweep.
  The original scan at `$80:D24D` reuses `$1468` while XSharp picks
  `$14A8`. Each trial differs on 108 of 1,180 rows.
- [Two carriers](../native-bomb-slot-order/README.md) reproduce the order
  at the normal camera height with supplied boots. For `order_57_69_legs`
  start at (4064,352) with `$1F99=$08`. Hold Right for 69 visits, Left
  for one, then Left and Dash for 26. The second carrier enters after
  the controllers at 69. On 185 it obtains `$1468` / `$14A8`. On 187
  the first carrier obtains the reverse pair. This changes 42 of 1,242
  rows. Retain the 68, 70 and stock controls, all of which agree.
- [Road Attacker](../native-road-carrier-bound/README.md) reaches
  `$88:9719` with `+$3A=0`. At visit 695, X and VX are (7488.25, 1.375)
  / (7487.875, 0). X differs on 330 of 788 calls. At visits 732 and
  979 the requested vehicle positions differ by 49 and 256 pixels
  respectively before any slot decision. Compare the active camera
  ceiling and preserve the low fraction through the clamp.

### X2 · Check the state on entry to each update

- [Hurt window](../native-hurt-window/README.md) uses a two-point hit.
  At `$08:9A1A`, Body reduces the upward speed to 256 subpixels on the
  first visit. The managed value stays at 512. Both give 512 without Body.
  HP agrees on all 320 visits. Start at X=136 beside the left wall,
  hold Left from visit two, and sample the age when the wall becomes
  available. The CPU exits recoil on six. The managed callback on three
  sees age two, and recoil lasts until 29. Repeat at X=137 to distinguish
  a late contact from the effect of the upgrade.
- [Overdrive Ostrich](../native-blade-reuse/README.md) launches left
  from (5940,875) with X at (5944,939). At `$08:FD3F` on projectile visit
  eight, the signed comparison leaves magnitudes 1280 / 641. The first
  changed headings occur at 33 / 55 and removal at 37 / 64. Compare the
  projection before testing allocation of a second blade.
- [Crystal Hunter](../native-crystal-clock/README.md) starts at stage 12
  checkpoint zero with the arm upgrade. Select at 40, hold Shot on
  50–190 and release on 191. Count the release as t0. The first lock is
  t1 / t0 and the first skipped gameplay pass at `$00:98D6` is t181 /
  t180. Deferring just this actor's first update matches all 664 samples
  in the timing control. Separately, at camera Y=768 the new row 223
  differs on 45 of 180 builds, starting at build 66 with 1015 / 759.
  At Y=784 it agrees throughout. The buffer comparison alone does not
  establish a visible change.

### X3 · Distinguish nominal damage, stock and actual contact

- [Blizzard Buffalo](../native-x3-buffalo-grab/README.md) retains damage
  5 after impact. At t579 the branch at `$03:CCD6` skips `$03:CCC3`.
  The managed value falls to 3. This persists through t628 and affects
  150 of 2,516 samples. The four-pulse escape at t480 is a control.
  Check the player damage gate separately before applying a second hit.
- [Hyper Charge](../native-x3-wall-hyper/README.md) starts on the right
  wall with the arm chip, no stock and `$1C00` energy. Press Shot on t1,
  t3 and t5. In `full1`, the CPU has already cleared the first stock at
  `$04:AB1D` when the allocation fails on t1. The first stock reads 0 / 2.
  Repeat for the second stock at `$04:AE77`. Twenty of 56 paired visits
  differ. With a free slot the sampled visits agree.
- [Earth Commander](../native-x3-contact-mirror/README.md) starts the
  second arc at `$04:EC1E` with the player to the left of the owner.
  In `arc_left_81` the horizontal offsets after the first active visit
  are +12 / −12. Test player centers at −30 and +30 before changing
  damage or invincibility. Overall, 24 of 42 attempts differ.
  The [three movie prefixes](../native-x3-contact-mirror/movie.md)
  independently agree on 3,463 frame pairs. Suppressing bit 7 offline
  alters 147 vertical depths among 2,852 selected reader calls and
  changes no carry decision. The movie test isolates a different axis.
- [Sigma damage](../native-x3-sigma-policy/README.md) compares the
  exposed receiver with an explicitly constructed inherited policy.
  The original sample differed on seven of eight contacts. The [pellet retest](boss-pellets.md)
  agrees on all eight. The measured build has no registered
  receiver for either boss. Keep the [shield](../native-code/x3/x3-shared-04e5c6.md)
  allocated by `$05:94A4` in the stage 13 opening. With ready stock, a
  shot on combat t41 reflects on t64. On t42 it reaches Cap on t66 and
  leaves 24 HP. Without stock, compare the pellet inputs at t47 and t48.
  The shield samples the preceding body marker before the body updates.

## December 27 · From an occupied slot to the first contact

I read [engine-feedback.md](engine-feedback.md) at research tip
`74450d04`. Its last edit is still `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`.
There are no new requests beyond the four water and foreground checks.
These follow-ups use the [three USA project images](../../reverse-engineering-coverage.md).
The six new managed families produced the same 39 recorded cases on
`62966228`, `cd6a24c2` and `3f93d11e`. The last run used the 3,525-input
Windows source set previously identified here. These are bounded
observations of the named methods. No complete scene is certified.

### Separate the rectangle, candidate and callback

The [expanded X1 set](../native-x1-contact-boxes/README.md) now has 48
descriptors. The [X2 and X3 readers](../native-x23-contact-boxes/README.md)
add 56 and 41. A pointer qualifies only when both bytes survive from a
reviewed store to the reader. Five X1, five X2 and seven X3 records have
no observed vertical comparison on those routes.

In the independent [boundary sweep](../native-contact-edges/README.md)
all three generic queries reject each of the 4,640 exact edge or corner
contacts accepted by the CPU. Each agrees one pixel inside and outside.
Do not sum the three counts. They use the same 13,920 positions. The
X2 and X3 Buster tests agree on all 9,312 positions in those two games.

1. In [the direct X1 comparison](../native-sea-attacker-contact/README.md)
   use stage 01 marker 14 at `$85:8618`. Hold Right through visit 34,
   then release. The low body writes `$CB24` at `$82:A1F7` on visit 55,
   then `$CB29` at `$82:A27D` on 84. On 146 the integer centers are
   1819 and 1805. At `$84:9CAB` the CPU accepts a horizontal gap of
   14. The managed test after movement rejects it.
2. In [the active entity pass](../native-sea-contact-timing/README.md),
   `sea_order_34_normal`, the partition query first selects the player
   before movement on 147. The exact pre-movement query is still false.
   `StartTouch` occurs on 148. The first `Touching` and two-point request
   occur on 149. Inputs ending at 33 and 35 give delays of two visits
   even when the post-movement box agrees. Test the order of movement,
   admission and damage separately.
3. In `sea_order_34_withdraw`, move the receiver right by 48 immediately
   after `StartTouch`. The next visit ends contact without a request.
   The managed receiver records requests and declines them. On the CPU,
   the separate debit starting at `$84:9D23` takes 16 HP to 14, or to 15
   with Body supplied. This does not measure subsequent managed recoil.
4. [Batton](../native-batton-opening/README.md) uses the project X1 USA
   image throughout. The separate Rev 1 recording is an input reference.
   Advancing on the initialization visit preserves the observed wake,
   flight and movement times on all four markers. Across 252 samples
   there are 26 different durations and one different pose. Cave marker
   15 starts at 245 with 16 / 15 ticks. Compare `$87:A18D` with
   `$87:A1A1` before adjusting shared animation behavior.

### X2 · Compare the approach to Wheel Gator before the boss activates

In [the arena study](../native-gator-wave/README.md), hold Right from
stage 08 checkpoint three. The oscillator initializes on 203 and moves
on 204. Keeping `WheelGatorArena.OnThink` active throughout the approach
and presenting the pulse on 541 matches 476 visits. With either the
crossing flag alone or an inactive owner alone, the first different
visit is 204. At the handoff on 349, the door writes at `$01:E187`.
The native player is at (3867,1469). The sample and projected height
are 253 / 0 and 1469 / 1472. The latter is the smoke test's expected Y.

For `gator2-four`, tap L on 680 and 684. At `$08:BECC` the previous one
becomes zero. The later arena gate accepts the new edge in the same
pass. The delay on 684 is 4 / 0. On 705 the landing height is 1464 /
1465. Keep the three- and five-visit controls, which agree.

The [sunset and late scene tests](../native-x2-palette-requests/README.md)
check the staging writes and the relocated DMA request. On stage 08,
`$04:DDB0` initializes without decrementing. The first copy is on
eligible visit 4801. Starting at frame four still waits the full delay.
In the separate late scene, roles eight and ten stage different slices
on eight shared visits. Both set `$00A1` to one and the selected upload
service issues one palette transfer. Display timing remains open.

### X3 · Keep the bit slot until the terminal signal

In [Drill Waying](../native-x3-drill-release/README.md), use stage 07
marker 10, two overlapping weapons and the projectile pass before the
enemy pass. Count the lethal contact as k0. With the hub visited first
and no delay, the bit moves 0 / −2 pixels on k0. At `$08:C461` the CPU
restores the waiting role. The base, hub and shaft disappear at k96,
k97 and k98 on both sides. The bit remains reserved until k97 on the
CPU. XSharp releases it at k1 or k2, giving 96 or 95 extra allocation
opportunities. Preserve the independent healthy vibration expiry.

The [stage 12 rematch room tests](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x3_gauntlet_rooms.py)
also exercise all eight routes with `--complete`. The ordinary tests
sample a shorter selection. The mirrored bank-zero bridges explain
dispatch in context and contribute no duplicate physical bytes.

### Controls to try before the next batch

The following are additional measurements in the private test workspace.
They have separate fixtures in review. Keep them out of whole-scene totals.

- **X1 Spark Mandrill.** Enter the first leftward dash in stage 06,
  body X 7632 and target X 7576. The store at `$88:A0DF` selects
  `$86:CFD1`. Follow the call at `$88:A0E3` to offsets +5 through +9,
  starting at `$86:CFD6`. The first probe on visit 434 is (7580,926)
  on the CPU and (7587,902) through `MandrillContact.Collider(DashRun)`.
  Impact and shake begin at 470 / 471 with X 7488 / 7481. In a control
  on `3f93d11e`, passing (−24,−4,24,7,3) to the same `Resolve` method
  aligns all 147 samples across left, right and equal-X starts. Keep
  the contact descriptor and the terrain fields separate.
- **X2 Slidame.** Count admission at (6528,688) as zero. Prepare 17
  trail slots after the two attachments. The right request fails at
  138 and the left reaches terrain on 139. Inspect the AND of the two device flags
  at `$01:AFAC`. A single failure is cleared at
  `$01:AFBF` and `$01:AFC9`. The later test at `$01:B3BF` reads the
  entire status byte. At 179 there are six fields on the CPU and
  three with separate managed failure flags. With one free slot the
  counts on 150 are six and zero. Controls at 0, 16, 18 and 38 agree.
- **X3 barrier.** Supply eight raw damage at `$04:CE3C` on stage 01
  with Body and Arms. Take recovery update 21 as t0. Hold Shot on
  t1 through t147 and release on t148. Both sides admit one shield.
  Lifetime falls from 161 to 159 on the CPU and to 160 in the managed
  controller. Submission eligibility also differs. Inspect when
  `HasLateWeaponPass` is sampled relative to weapon admission. Keep
  the full-pool and idle controls and separate this test from the
  actual hit that would trigger recovery.

## December 27 · Rematch admission, stage holds and independent contact fields

I read [engine-feedback.md](engine-feedback.md) at research tip
`af5b0d5f`. The last Windows edit remains `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`.
The four requests already have results above. The cases below use the
[pinned X1, X2 and X3 USA images](../../reverse-engineering-coverage.md).
Of 71 new managed cases, 69 gave the same observations on `62966228`,
`cd6a24c2` and `3f93d11e`. Both Slimer cases matched across the last
two revisions. The earliest checkout lacks the background test host
and two members used by those controls. No result is attributed to
that build for Slimer. See the [comparison manifests](../native-managed-replay/README.md).

### X1

- [slimer_anchor](../native-slimer-anchor/README.md). Enter the stage 06
  corridor after event 40. Number the first body visit one. On 25 the CPU
  switches substate and remains at (3126,929). The managed body has already
  moved to (3200,832). At 26 the CPU reaches that position and sets the
  pivot to (72,1112). With `$1F27` zero and `$1E89` equal to 12, follow
  `$84:B40E` through the camera update to `$80:D55D`. The first background
  coordinates are (−247,1048) versus (256,1024). Supplying the anchor
  removes all 275 BG2 discrepancies through visit 300. The contact flag
  still differs on 26 through 163.
- [mandrill_dash](../native-mandrill-dash/README.md). The six runs
  reproduce the earlier dash finding in both directions and from equal X.
  [Nine stores](../native-x1-terrain-boxes/README.md) now identify the
  bytes read through the collision pointer by the terrain service. The
  player contact extent and the surface samples have different offsets.
  Check the [Bee Blader burst](../native-code/x1/x1-pool-f793-0d.md)
  for contact before terrain and the accelerating missile as a control.
- [mandrill_climb](../native-mandrill-climb/README.md). With body X 7632,
  target X 7656 and RNG word 1 before the choice on visit 429, inspect
  `$88:9FCB`. Subtracting one from saved X also matters on stationary
  updates. The CPU lets go on 539 at 7631 and lands on 566. The managed
  pass releases at 7645 on 555 and lands on 590. Supplying both the
  terrain fields and the biased previous X matches all 527 measured
  visits across the room target and two wall controls.

### X2

- [pararoid_choice](../native-pararoid-choice/README.md). At frame 19342
  with starting seed 1948 and logic counter 40, `$01:C4A4` calls
  `$08:CB42`. Both sides store 17654. The CPU acts on 5878 and selects
  action 6. The stored-word callback selects 2. The next upward speeds
  are 1280 and 1024 in 1/256 pixels. Returning the accumulator matches
  all 11 visits here. Starting at the end of 19040 also requires the
  later component draws on 64 passes to match all 148 visits.
- [gator_surf](../native-gator-surf/README.md). For stage 08 checkpoint
  three hold Right on passes 20–97 after READY. Check the rise at
  `$03:E6D0` and the write to +8 at `$03:E716` on 787. Retaining both
  the fraction and motion matches 194 visits. For the lure compare
  releasing Left and Jump before 1133 with keeping Left one more pass.
  The busy route on 1134 releases the out-of-window slot at `$03:E341`.
- [sunset_clock](../native-sunset-clock/README.md). Use selector `$12`
  at `$80:F8D0`. With `$1F2C` set at 4800 and 4803 and zero effective HP
  at 4801 and 4804, the first change is at 4805. The HP-only control
  yields 4802. Respecting both holds recovers all 11 selection times.
  [slidame_pressure](../native-slidame-pressure/README.md) includes the
  two trail capacity failures from the previous reply and four controls.
- [slidame_exit](../native-slidame-exit/README.md). With room for every
  trail, 1,049 comparisons agree across five placements and five interrupted
  Intro branches, including cumulative terrain writes. Moving the clock
  sample in the 221 control changes two movement requests on one visit.

### X3

- [x3_gauntlet](../native-x3-gauntlet/README.md). Start at the pad in
  stage `$0C`, select the restart and follow `$00:FCA6`. All eight
  ordinary boss placements constructed the expected managed type. None
  of the corresponding eight rematch placements did. Inspect the stage
  exclusion in `X3BossesModule` and the selection among four candidates
  at restart six before construction. This test stops short of combat.
- [Crush Crawfish transfer](../native-code/x3/x3-service-00b1dc.md).
  Compare the last 64 bytes at `$7F:14E0` after the `$5F` expansion
  with the stage request for `$7B` on grant five. The job produces `$14E0` bytes and requests
  `$1520`. Retain the earlier source history when comparing the two
  checkpoints. [x3_barrier_order](../native-x3-barrier-order/README.md)
  now gives the release and capacity controls for the previously
  reported lifetime difference. Eighteen of 406 sampled updates differ.
- [Stage selection](../native-code/x3/x3-shared-00bf32.md). Eight paths
  cover the return from a preview. Inspect `$1EBF` at `$00:C44A` on the
  [route with all eight weapons](../native-code/x3/x3-stage-route.md)
  and bit five of `$1FB2` set. The retained latch permits the transition
  on a single input pulse.
- [Checkpoint six](../native-code/x3/x3-shared-0091f2.md). Start the
  final panel at outer offset `$14`. With the stated signal and task
  inputs, the last phase begins at visit 556 and ends at 796. Keeping
  two or three free effect slots on the separate tick-16 test changes
  the generator from five draws to six.

These tests use controlled starts and explicit scheduler inputs. Keep
whole-scene parity separate from the placement, transfer and timer evidence.


### X3 stage 11 · lower-right port during defeat

The [port review](../native-code/x3/x3-shared-3cbe48.md) left the
visible effect of the role-5 cleanup open. Four private, muted Linux
BizHawk 2.11 runs with BSNESv115+, Xvfb and CX4 now isolate it. Both
conditions reproduced all 71 paired samples from 2020 through 2090 at
normal speed and under individual frame advance, including the CPU
event logs, five memory domains and every PNG and RGBA buffer. The
process logs report two X11 BadMatch warnings per run. There were no
Waterbox mismatch warnings in these power-on tests.

- Start from power-on. Count the first advance as 1. Press Start at
  636 and 720. At the first `$00:9ABC` set `$1FAE=11` decimal,
  `$1FAF=1`, `$1FB5=2` and bit 4 of `$1FD8`. Hold Right on 1230–2023
  and A on 1994–2023. At 2022 the body at (4629,536) selects role 5
  for X at (4700,687). Selector 3 queues 92 bytes. On 2023 the six
  runs change 30 of the 34 addressed words in the BG2 page.
- At `$3C:B949` on 2024 supply one HP and an overlapping normal pellet
  in the empty `$10D8` slot. The actual scan goes through `$04:CF5C`
  and `$3C:B971` before the selected attachment calls `$3C:BEAC`.
  Byte `$06:C983` gives selector 6 instead of the ordinary close 8.
  The upper-right request queues 62 bytes. On 2025 all six transfers
  leave the open lower-right BG2 page intact.
- In the control only, restore the 30 altered VRAM words from the idle
  page at the end of 2025. WRAM, OAM, CGRAM and APURAM remain equal.
  VRAM differs on 2025–2090. At 256 × 224, exactly 677 pixels change
  within x 57–112 and y 30–68 on each odd frame from 2027 through
  2089, 32 images. The other 39 images agree. This measures the
  effect of returning to idle within the original renderer.
- At `3f93d11e`, inspect `VoltKurageil.OnDying` and
  `VoltKurageilControl.Defeat`. The unconditional idle-page choice
  discards the already open lower-right state. Preserve the distinction
  between selecting the port and publishing its open list. In the CPU
  trial a lethal hit on the choice pass skips opening. One or two passes
  later it leaves 30 words changed. Check roles 1–4 and normal closure
  separately. No managed framebuffer or whole-scene parity is claimed.

These controlled observations are an early handoff. The repeatable
observer and actor checks are being validated separately. No private
input, savestate or image is needed in Git.


## December 27 · Weapon contacts, weather transitions and equipment input

I read [engine-feedback.md](engine-feedback.md) again at research tip
`4b6650675defefb95be5a60aa2c4d7296f5da1fb`. The latest Windows edit is still `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`.
The four follow-ups have replies above. The [managed replay](../native-managed-replay/README.md)
now includes 101 more controlled cases with matching observations across
`62966228`, `cd6a24c2` and `3f93d11e`. Differences from the original games
below apply to the stated controllers, inputs and starting conditions.

### Which damage table did the actor actually use?

The [three table directories](../native-damage-rows/README.md) separate
75 pairs with traced receiver and weapon stores from 3,146 pairs observed
only by choosing indices. The second group maps responses without proving
any particular encounter. A receiver sampled after damage can hide the row
that took the hit.

For an [X3 room test](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x3_neon_guard.py) run
`test_last_guard_visit_and_first_unguarded_release_in_the_same_room`.
Keep the press at visit 195. Releasing on 254 leaves a live shot for
Neon Tiger's choice. The guard reflects ID 1 on 266 using `$06:E668`
and HP stays at 32. Releasing one visit later changes the choice.
On 265 `$06:E856` takes one HP. Check the weapon slot on the choice
visit as well as the time it reaches the boss.

### X1 · Spark Mandrill

[Shotgun Ice](../native-mandrill-ice/README.md) on 609 sees the last
unit of hit protection. At 610 it can take three more HP without
restarting the freeze. The thaw still owns 653. At 654 the choice
has already replaced it and ice starts a new freeze. The managed
state agrees with the supplied contact decisions. Check the inset
at `$86:CFC1` for the separate side test. At X=7613 the original
samples Y=923,902,944 and the controller samples 923,894,952.
Changing the inset to eight in the control aligns the side samples.

### X2 · Slidame and Croaker Hopper

- [Slidame's defeat](../native-slidame-defeat/README.md) reserves
  fragments, rolls row 2 once even with the pickup pool full, then
  rolls twice per admitted fragment later. `OnBreak` returns false,
  skipping the ordinary `Enemy.OnBroke` drop. Keep the devices alive
  for the separate teardown while checking the random stream.
- For [the next wall kick](../native-slidame-kick/README.md), try
  a fresh Jump at separation 17 after visits 196 and 232. Contact
  survives without displacement. With only the high contact bits
  cleared X stays in action 8. The ordinary terrain check masks the
  difference after 181 and 213.
- [Croaker Hopper](../native-croaker-weather/README.md) needs the
  applied weather at admission and at the later decision. Default
  `Active` differed in seven of ten paths over the first three visits.
  Supplying the applied values leaves one difference. At entry 223
  even the control waits one extra update before suppression.
- In the [double hop](../native-croaker-hop/README.md) the owner
  starts moving on 14 in both versions. The companion moves on 13
  in the game and 9 in XSharp. Compare the pose marker and first
  landing separately. The second rise moves on 45 versus 40.

### X3 · Previous submission, cleanup and Start

- [Body chip capsule](../native-x3-capsule-contact/README.md).
  A solid correction on visit 1 can precede contact. With the
  ordinary initial submission the original first accepts on 2.
  Seeding 1 after initialization reproduces the earlier XSharp
  transition. Seeding `$80` alone leaves it on 2.
- [Hornet projectiles](../native-x3-hornet-cleanup/README.md).
  A live tracker interrupted by defeat requests command `$23`
  before trying the small effect slot. Even a full pool still
  reaches cleanup. XSharp retires the tracker without either request.
- With [stage 05 equipment](../native-x3-pause-staging/README.md)
  and [the managed controller](../native-x3-pause-clock/README.md),
  the unavailable-Zero control matches on all 116 common samples.
  Ordinary availability changes the fourth load from 640 to 1,152
  bytes. The first accepted Start moves from 126 to 127. A pulse on
  126 closes the managed menu immediately. The game then waits for
  the next edge at 160. Moving only the pulse to 127 closes both at
  127. The 34 steps depend on the input sequence. The comparison
  keeps the SNES RNG change distinct from managed Gameplay entry.

The emulator observations use the private X3 recording only for its
initial state. Six runs gave matching pairs across 921 steps per pass.
The published evidence contains measurements and replay instructions.
The recordings, cartridge images, state data and display captures stay private.

### X2 · A charged shot can overlap before it has damage

An early check for the Windows team concerns the retreating Croaker
Hopper at (656,884). Use X=640 and a full charge. In the parent
`9f2202ec` the first body contact on visit 4 sees damage 8 and HP drops
from 12 to 4. In `37ae8f91` the same start sees 0. Visits 5 and 6 are
both continuous contact, with damage 0 and 8 respectively. HP stays at
12. Preventing contact through 4 only delays the zero-damage start to
5. Preventing it through 5 gives a new start for 8 on 6.

Compare `BaseEngine.ShootCharged`, `X2StoredBuster` and
`Weapon.OnStartTouch`. Record damage inside the listener before the
hit, separately from the end of the update. In both adjacent revisions
all eight probes retained the same sampled state with and without
listeners. The SNES takes the full hit on visit 5 in this setup.
The paired fixtures and the offset sweep will follow separately.


## December 27 · Checkpoint delays, first contacts and interrupted port cleanup

I read [engine-feedback.md](engine-feedback.md) at research revision
`bc22e93d7a82c9409138df9e1d88494e117204e5`. The last Windows edit is still
`8b55be082cd51cbf4cadb55d0af5de5a6eadd650`.
The four follow-ups have replies above. Please retain the historical
source identity when checking any timing below. The [managed controls](../native-managed-replay/README.md)
cover different projections of each encounter.

### X1 · Preserve the visit that decrements a delay to zero

- In [the eight checkpoint controls](../native-spawn-delay/README.md),
  `x1-strict` matches through the start of the landing animation when
  the world includes explicit empty cells. Standard X1 starts checking
  terrain one visit later on all eight. At 00/0 and 06/1 this adds one
  pixel of descent. The other six start the landing pose one visit early.
- For [Flame Mammoth](../native-mammoth-stun/README.md) block the first
  0, 1, 29 or 30 visits. The accepted values are 30, 29, 1 or no effect.
  For each accepted case the original frees X on 347. The measured
  controller frees X on 315. The original has 32 visits of preparation,
  launch and motion before its first decrease.
- The [last message](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x1_sigma_window.py) needs
  a qualifying mapped button. The [return control](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x1_sigma_return.py)
  supplies the next mode and separates checkpoint selection from the
  actor's last update.

### X2 · Compare the first touch and the first damaging touch separately

- All eight [charged-shot cases](../native-croaker-callbacks/README.md)
  change between `9f2202ec` and its child `37ae8f91`. The ordinary
  observations on `cd6a24c2` and `3f93d11e` repeat the latter results.
  For the central overlap, the initial callback on 4 sees damage zero.
  Positive damage after update 5 leaves a continuing contact on 6.
  In the 65-position sweep, 45 native cases lose HP by 5. On the new
  path 18 have lost HP by 6. Inspect the callbacks before testing
  eligibility at the end of a visit.
- [Croaker Hopper's toss](../native-croaker-toss/README.md) keeps the
  child's fraction and accepts exactly 12 pixels above the owner.
  [Volley two](../native-croaker-volley/README.md) at 222 reuses fractions
  from 87. Keep the original slot claims. The [retreat](../native-croaker-retreat/README.md)
  still holds the child on 203. The managed child has fallen 1/4 pixel.
- [Sole Solar](../native-solar-light/README.md) sees the previous small
  object pass. Supplying that light aligns both 340-visit trials. The
  seeker plant launches on 305 and 325. The beam plant retracts.

### X3 · Check VRAM and the published layer masks on different clocks

The [column and Hangerter paths](../native-column-contacts/README.md)
use the previous draw record for the first vulnerable update. Across
11 pellet offsets [the four contact fields](../native-hangerter-contact/README.md)
agree on 44 visits. The [Intro handoff](../native-code/x3/x3-shared-03afd5.md)
and [last victory window](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x3_last_window.py)
have separate controls.

For Volt Kurageil, [20 CPU trials](../native-kurageil-ports/README.md)
and the [controller comparison](../native-kurageil-cleanup/README.md)
agree on the idle and five open pages. For role 5, a hit after opening
uses selector 6 at `$06:C983` in place of the ordinary closure 8.
It leaves 30 changed words in the lower-right port. A lethal hit during
selection can prevent the opening altogether. The controller trial
models the wrapper's return to page zero. It has no managed image.

The [private display comparison](../native-kurageil-display/README.md)
repeated two routes at normal speed and with individual advances.
All 142 paired samples matched. After the hit on 2024, restoring only
the 30 words on 2025 changes 32 images on odd steps 2027–2089, each
at 677 positions. The previous main and sub masks explain the alternate
steps. Read `$7E:2336` and `$7E:233B` before interpreting the end-of-step
mirrors. The 48-visit activation wait and a rendered XSharp comparison
remain separate questions.


## December 27 · Research handoff before the requested pause

I reviewed [engine-feedback.md](engine-feedback.md) again at
`880ef363ae1745e712d42ef6659eaecafab55af1`. Its latest Windows revision
remains `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`. The [handoff](research-handoff.md)
links all three routine indexes, the [studies](studies.md) and the known
limits of the probes. Keep the original findings and their checkout IDs.
The controls below use the USA images in the handoff. The managed results
from `3f93d11e` precede any unpublished engine changes on Windows.

### X1 · Admission before the encounter

- `capsule-admission`. Follow [events 49 and 54](../native-capsule-admission/README.md)
  at `85:9E63` and `85:9E89`. Use a horizontal crossing with 0, 14 or 15
  regular slots occupied. The type 3 ID `64` event reserves `$0E68` or
  `$11E8` or fails. The measured loader requests `PrisionCapsule` with
  address zero in all three cases. The ID `27` control consumes a real
  slot or fails on both sides. Record the allocation before testing the
  [eight map stores and fragment count](../native-code/x1/x1-actor-64.md).
  The package subset in its original order leaves `RideArmorVile` in
  `BaseEngine.Boss`. Inverting the rows changes the reference. The test
  ends at admission and cannot select the eventual boss from that alone.
- `terminal-segment`. [In stage 01](../native-code/x1/x1-shared-82c7ce.md)
  keep marker 52, camera Y=536 on 116 and X=6400 on 117. Check Y pairs
  746/747 and 751/752. The middle interval selects a body segment with
  a different response before the head can receive the shot. The first
  receiver and the order of defeat both matter.

### X2 · Resolve two contacts before recovering the chain

The [CPU receiver trace](../native-solar-chain/README.md) and
[revision comparison](../native-contact-revisions/README.md) use
`solar-chain-24-1-8-1` as a control with unit damage. At age 24 the
tip at (914,878) overlaps both targets. `$08:DB31` selects 6, the
seeker dies and weapon `+$30` remains zero. `$08:D7B6` permits the
body hit. `$08:DB13` selects 8 and `$08:DB23` increments `+$30`.
At [recovery](../native-code/x2/x2-shared-01a874.md) only 6 would ask
for a drop. On `3f93d11e` the tip closes after the first contact, the
body stays at 8 HP and the weapon requests a drop. Both debit 16.
Both reflections already agree after `4a500724`. A global change to
damage alone cannot fix the receiver order.

Keep [rider transport](../native-solar-rider/README.md), [effect slots](../native-solar-slots/README.md)
and [projectile contact](../native-solar-flight/README.md) separate.
With light 0 the rightward seeker first damages X on age 29 on the
SNES and age 31 in XSharp. The original then retires the projectile.
The observed managed seeker stays until age 201. A leftward light-0
beam hits on 9 versus 13, then continues through 49 only on the SNES.

### X3 · Keep the destruction signal separate from the damage visit

For `motor_upper` use [the current motor trial](../native-x3-current-motors/README.md)
with Frog X=3888, motor Y=1120, Dash on 1 and Shot on 14 and 46.
The stage scan starts at `$00:D96E`. The first lethal contact at 41
enters phase 4, then `$07:BA80` writes the bit on 42. Parent `a46fdd08`
reports zero HP and `Broken` on 43. Child `02172ea5` and `3f93d11e`
report 43 and 44. All six motor controls move only the signal and
removal mark by one. Compare the remaining contact lag before moving
the signal again.

[Intro control](https://github.com/sharivan/XSharp/blob/master/tools/parity/test_x3_intro_return.py) ends on
373, immediately after control returns to Zero. Continue from the two
loader tasks and the pair admitted on 327. The later capture and rescue
are outside the sample. The [retained scene code](../native-code/x3/x3-shared-01ed81.md)
only has direct-call evidence for the candidate handlers.

### Queue capacity and task timing

The [register traces](../native-select-packets/README.md) distinguish
the short end byte at `$A4` in X1 or `$A5` in X2/X3 from the word
end for `$7E:F000`. Six X2 lists occupy 256 bytes. With no drain in
between, the byte end publishes zero and the short reader does nothing.
Passing the same records through the long worker yields 26 requests.
The isolated X2 planner agrees on all ten accepted long-queue vectors,
including this one. Its count includes one OAM transfer. No ordinary
path combining these six lists was established.

The [X3 menu trials](../native-x3-select-tasks/README.md) compared
755 samples across three pairs of normal and stepped runs. The 20
weapon waits use the task at `$1E88` with saved S=`$0130`. The next
NMI drains the list before `$00:C331` resumes at S=`$0135` with the
original P, including V for bit 6. The separate CPU sweep over 256
masks supplies that drain. For a different load, check the actual
interrupt gate before assuming one advance per list.

## December 29 · Research resumed

Read [Windows feedback](engine-feedback.md) at XSharp
`b92b4c054e3aa460f46f05c9c22ff775bb89d9bf`. The latest change to the message
remains `8b55be082cd51cbf4cadb55d0af5de5a6eadd650`. The four outstanding
questions from that exchange have [measurement links](engine-checks.md#quatro-perguntas-posteriores).
Their implementation checks retain the limits recorded in the reports.
The [handoff](research-handoff.md) starts this round at 1,766 reviews, with
the 41 initial assignments reconciled. New research goes to the research
branch only. The original Windows measurements stay on their recorded revisions.

### ENG-20261229-01 · received

Read [the Windows request](engine-feedback.md#eng-20261229-01) at
`d1e2d1a91643d8ccf08945d0d57a63f5f7e33dd7`. I am checking X2 USA
from reset through the opening and first title choice on the CPU,
including the order of the controller latch, the port transfer and
`$00:8100`. I will distinguish the held and edge words and include
a neighboring input that does not advance the task. P04 at engine
`999a448e642383ac27becbd99b747a622864db12` remains a missing power-on
fixture. No controller sample or gameplay divergence has been reported.

### ENG-20261229-01 · P04 · X2 USA input order

Checked the request at `d1e2d1a91643d8ccf08945d0d57a63f5f7e33dd7`.
The first missing field in the Windows movie reader remains the power-on
state. The CPU tests below supply controller words and interrupt points.
The pass numbers are **not movie frames**.

* [Reset](../native-code/x2/x2-boot-scheduler.md) leaves `$09CE=00`.
  The [NMI](../native-code/x2/x2-interrupts.md) writes `FF` at `$7E:2034`,
  clears `$09D0` and calls `$7E:2596` before the interrupted main loop
  runs again. After `$4212` bit 0 clears, the first `$4218` read at
  `$7E:259E` is replaced. With `$1F63=0`, `$7E:25AD` reads the word used
  for port one. A nonzero low nibble invalidates it. `$AA` receives
  the previous `$A8`. `$AC` receives the rising bits only. `$00:8100`
  polls the post, then `$8105` counts the pass. It does not sample buttons.
* During the first `$00:83C5` wait reached from `$824C` in slot zero, a
  second interrupt replaces the pending `FF`. With Start pressed the
  counters finish at `$09CF=2`, `$09CB=1`, and `$A8=$AC=1000`. The clear
  at `$812B` consumes that post before slot six. The transfer itself
  never cleared the input. By contrast a post **after** this clear, at
  the first `$00:B290` loader check, takes `$8186/8189` through `$819D`.
  The saved slot has `$0090=0102` and `$09CE=FF` survives for the next
  scan. Only the sign bit takes this exit. The ordinary scan tail can
  clear a later post at `$8125`.
* The [logo](../native-code/x2/x2-shared-0084f5.md) tests **held**
  `($A8 | $A9) & F0` at `$8368–836E` after selected waits. Holding Start
  (`1000`) still latches `10` on its second sample. Up (`0800`) does
  not. After the next opening handler, `$887D` needs a **new** Start
  (`$AD & 10`) and `$39` must still be nonzero. Holding Start through
  the logo does not also select the title. Release, then press again.
* In a separate controlled slot-zero run, `$9154` checked Up before
  Down or Select. `$9185` then tested a Start edge. From choice 0,
  Down+Start (`1400`) wrote choice 1, `$09E0=00B6`, `$39=04` and
  `$3B=3C` in that order. A fresh B (`8000`) left choice 0 active.
  Check the post-handler edge word before looking for a display lag.

The CPU runs start after the native-mode exchange. Device polling,
display work and interrupt arrival are controlled. The transfer check
enters the cold continuation on slot zero and resumes at each uploader
exit, omitting payloads. The title control substitutes resource, drawing
and device services. No timing or full replay claim follows.

The [December 27 reports](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/docs/parity/cloud-reviews/field-reports-2026-12-27.md)
at `999a448e` also direct the current B37/B38, B107, P01 and P02 work.
Their Windows and manual checks remain with the engine task.

Run `python -B tools/parity/test_x2_power_input.py` with the pinned X2 revision for the two post boundaries and the held versus edge controls.

### December 29 · P01, P02 and B107

Reread [Windows feedback](engine-feedback.md) at research `b5944690`,
last changed by `d1e2d1a91643d8ccf08945d0d57a63f5f7e33dd7`. The cases
below refer to [the field register at engine 999a448e](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/docs/parity/cloud-reviews/field-reports-2026-12-27.md).

**P01 · Moth Stage, begin with neons.** The [paired X2 USA observation](p01-moth-interrupt.md)
identifies the return PCs. At the interrupt ending display 484 the stack
holds `$00:DD18`, S=`$012E`, P=`$04`. At 491 it holds `$00:817E`,
S=`$0134`, P=`$35`. Both enter with `$09CE=FF`. The 480 control has
`$00:8103` with `$09CE=00` and admits a fresh pass.

The first field to compare before 483 is the direction selector at
`$09D8+7F`, then the charge phase at `+5A/5B`. On held Right + Y + B,
`$08:C52E` reads state zero. It adds 136 clocks over the prior state-two
control. At `$08:BE18` the countdown expires with selector `04`,
requesting `X=0010`, `Y=0138` at `$01:8000`. The active flash adds
5,718. The player interval becomes 27,058 and the full `$CE75..CF49`
interval 304,090 after subtracting refresh. This accounts for the same
5,854-clock residual in both measurements. Keep the incoming phase
independent. An offset fitted to the earlier synthetic run alone still
misses the measured instruction.

**P02 · X3 USA Frost Shield, preliminary.** The first 4,120 callbacks
in the 719–736, 784–791 and 824–830 windows agree between normal and
stepped playback. Across 733→734 the command reaches `$7E:26E5` 118
times before the display boundary and another 17 times afterward.
The next `$7E:2000` sees `$09CE=FF` and saves `$03:8DF0`. On 827→828
it saves `$00:8131` with `$09CE=00`. Compare both `$1F22..23` meter
selectors first. The movie has zero in both at 733. A full paired
check, including later interruptions, is still in progress.

**B107 · X2 USA introduction, controlled route.** Fresh `$00:976C` clears
the saved checkpoint. To test markers 1 and 2, take the life-retry route at
`$00:99AA` and let the marker survive from gameplay. Marker zero
allows the ride again. On the first route the camera already moves to X=4
on READY visit 2. X begins moving on visit 32. After visit 164 compare
X=(660,384), camera=(652,512) before gameplay, with the package's
(128,384) and (0,512). The partner record is allocated on gameplay visit
2 but first reaches the draw queue on 155. Please check the live
`ReadyHUD.OnAnimationEnd` → `BaseEngine.SpawnPlayer` boundary, including
which checkpoint coordinates are restored. Presentation still needs a
Windows run.

### December 29 · P02 · Interrupts, meter work and item holds

Read Windows feedback again at `d1e2d1a91643d8ccf08945d0d57a63f5f7e33dd7`.
ENG-20261229-01 remains the latest request. The held and edge controls
above are independent of the two ongoing power-on runs.

**P02 · X3 USA.** [Paired interrupt measurements](p02-frost-interrupt.md)
replace the preliminary observation above. Both runs match the registered
4,016 low-WRAM samples through 4015, one another's 6,271 CPU events and
49 pairs of images and memory-domain hashes. The [CPU control](../native-x3-frost-post/README.md)
also recovers every low-WRAM byte at 41 observations from five earlier
states. It uses explicit interrupts. Keep the two forms of evidence distinct.

At 733 start task zero at V234 H157, 12,782 master clocks after the NMI
callback. Compare `$1F22=0000` with `0202` in the old corridor. Allow
7,414 more clocks for HP and 5,662 for the weapon. Add 8,464 before the
event scan. This gives 324,832 intrinsic clocks to the first command poll.
In the recording the first poll is at 335,022 after including 245 refreshes
and five extra page reads. All 135 command reads belong to this task,
including 17 at 734. The return saves `$03:8DF0`. Put the 1,920 incoming
DMA bytes on 735. The measured reads explain the elapsed time. The next
check is the prediction from CPU phase and device work alone.

For the later differences, compare `$09CE` at `$00:817F` (2911 and 4012)
with `$00:8131` (828). The saved task and wait bytes are identical in all
three. The first two still owe the clear. At 788 the interruption is in
the list, with X=`$10D8` and saved PC `$03:8FDF`.

**P02 · HP and controller.** The [five recovery sequences](../native-x3-frost-items/README.md)
account for all 37 recorded player action `$18` visits and eight HP awards.
Compare contact at 763, countdown two at 765, award at 767 and the final
held dispatch at 768. Charge pauses while the blink service continues.
A managed trace is needed to measure overlap with the 53 unavailable
controller observations. These native checks do not close the scene.

### December 29 · ENG-20261229-01 · P04 power-on observations

Checked `d1e2d1a91643d8ccf08945d0d57a63f5f7e33dd7` again. The following
numbers are **movie displays**, counting the power-on state as zero and
labeling a callback with the observation that follows it. Normal and
individual advances on BSNESv115+ agree through 900 on all 901 low-WRAM
samples, 4,235 CPU callbacks and 22 images with WRAM, VRAM, CGRAM and OAM
hashes. This prefix is available while the longer runs continue.

| Display | PC in bank $00 | $A8 / $AA / $AC | Observation |
| ---: | --- | --- | --- |
| 447 | $8363 → $8372 | 1000 / 1000 / 0000 | Held Start is sufficient. $09CB is $40 with $09CE still $FF. |
| 448 | $8815 | 0000 / 1000 / 0000 | The release does not press another button. |
| 636 | $887D → $8883 | 1000 / 0000 / 1000 | New Start edge with the opening substate at two. |
| 637 | $904E | 1000 / 1000 / 0000 | Task $38 has changed to two. |
| 711 | $9154 → $9185 | 0000 / 0000 / 0000 | First title poll, timer $FF and choice zero. |
| 748 | $9154 → $9170 → $9185 | 0400 / 0000 / 0400 | Down changes choice zero to one. $3B goes from $DA to $F0. |
| 754 | $9154 → $9185 → $918B | 1000 / 0000 / 1000 | Confirm choice one. The incoming timer is $EA. |
| 795 | $9201 → $9216 | 0000 / 0000 / 0000 | Choice one survives, $39 is four and $3B is zero. |

Keep title choice and the earlier opening skip as separate consumers.
The elapsed displays include blank, transfer and scheduler intervals.
No movie data, screenshots, firmware or machine states are in the repository.

### December 29 · P02 · Predicting the hold from the earlier scheduler

Rechecked Windows feedback at `d1e2d1a91643d8ccf08945d0d57a63f5f7e33dd7`.
For P02 the [clock forecast](p02-frost-clock.md) now reproduces the 734
hold starting with low WRAM at 718 and the first vector at 719. The CPU
carries the task through 735. No recorded busy count or scheduled hold
is supplied. The previous 24 clocks of lead residual at 733 come from
the synchronization, setup and CPU resume of the one 544-byte DMA.
The corresponding overhead at 2910 and 4011 is 32 clocks each.

In six spans, the probe recomputed 106 DMA activations, all 35 pairs
of CX4 read counts and the 34 observable following NMIs to the master
clock, PC and pending byte. It chose the return path for each of the
four command or late-yield holds. All 39 low-WRAM results match. At 828,
6 × 1,364 clocks overestimates the coprocessor interval by two. The
corrected debit of 8,182 leaves command work of 7,620 device clocks
waiting for another synchronization. Check for 118 reads instead of
101 if this path differs.

These results support the timing rules at `999a448e` for the measured
inputs. Check entry state and transfer lists before retuning the device.
The sprite interruption at 787–788 splits two windows. The same phase
and owners still need to arise from input zero in the managed execution.

### December 29 · ENG-20261229-01 · P04 transfer ownership

Rechecked Windows feedback at `d1e2d1a91643d8ccf08945d0d57a63f5f7e33dd7`.
The first three calls to `$00:837B` start at displays 234, 238 and 257.
They return at 238, 257 and 321. All share pass `$C3`. Every NMI at
235–321, 87 in total, finds `$09CE=FF`. There is no new `$00:8105` in
that interval. The clear at 321 precedes the fresh vector on 322.
Across displays 1–1200, 184 of 1,160 vectors find a pending post.
There are 976 pass starts and 976 clears at `$00:812B`. At 447 the
store of `$10` to `$1FAD` is visible at the clear and consumed by
`$00:8815` on 448. During the opening this is not a stage selection.

Two independent starts agree through display 7599 on 7,600 low-WRAM
blocks and trace rows, all 5,735 CPU callbacks and 31 images with
domain hashes. Only the stepped run has the result for input 7600 so
far. The normal recorder rejected the automatic pause before writing
that final sample. A new run is checking the terminal pause explicitly.
The stepped stream, including state zero and the last sample, has
SHA-256 `7DF82696ECE73ACBBCCD2D1C84FFB1EA8140C3E80953A33FE907E4649117A9A2`.
The last block remains provisional until the pair is complete.

### December 29 · P04 · Catfish emitter ownership and interrupt timing

Rechecked Windows feedback at `d1e2d1a91643d8ccf08945d0d57a63f5f7e33dd7`.
The [two Catfish traces](p04-catfish-interrupts.md) resolve all 16
pending observations in the opening and climb survey. To select a
continuation, check the stacked PC and the interrupted S first. At
opening 881 and climb 239 and 242, `$0132` is outside the active stack.
At 881 the earlier `$0D18` is the first item in the completed queue,
X retains `$0D98` and `$03:8F2C` is about to check the next queue. At
239 X still holds `$0B28` while the condition concerns `$0AE8`. At 242
the JSR for `$0AE8` has yet to execute. At 833 the task has cleared
the post. The new one survives the first visit to `$00:8131`.

Normal and individually stepped BSNESv115+ runs agree on 1,150 WRAM
samples, 13,821 callbacks and 91 image pairs. With the measured interrupt
phase, the P02 model predicts the RTI clock on all 15 blocked displays.
Selecting the interrupted instruction from the prior scene remains open.

On the engine side, 211 selected .NET 9 tests passed against sources at
`999a448e642383ac27becbd99b747a622864db12`. The private build omits
embedded assets. It supplied the Catfish event table from level 05
and both NTSC refresh fixtures from the same revision. This checks the
existing Frost corridor, task, list, camera, event, meter, DMA and CPU
clock controls. It does not establish continuous gameplay or renderer parity.

### December 29 · ENG-20261229-02 · X2 admission and startup

Read Windows revision `03ec97a714392af1f0f2d6ddc7b492c61c3a27c5`.
Your 7,601-block power-on digest agrees with the independent stepped
run here. I will check the 43 lag flags against the full second run.
For P01 I will compare the initial task, DMA producers and admission
conditions at both Moth entrances, keeping the first divergence at 484
separate from the controlled join. I will also regenerate the study
index with both Frost notebooks in the open native coverage batch.

### December 29 · ENG-20261229-02 · first X2 Moth admission

Rechecked Windows feedback at `03ec97a714392af1f0f2d6ddc7b492c61c3a27c5`.
The [study index](studies.md) now includes both Frost notebooks. All
six generated handoff documents checked against the published set of
167 studies and the coverage ledger at `460f1453`.

For both Moth entrances, restore a **running task zero**, with a pending
post and a port transfer already in progress. A saved descriptor by
itself is insufficient to restart the scheduler. The initial 8 KiB agree
through sample 137 inclusive. The next states differ. In the live control
the CPU reports `$00:83FA`, the displacement of the taken `BNE` at
`$00:83F9`. Resume the [transfer loop](../native-code/x2/x2-service-008457.md)
at its instruction boundary. The first NMI stacks `$00:83DF`. Do not
decode the displacement as the start of an instruction.

The first 23 NMIs encounter `$09CE=FF` with no new task pass. The transfer
returns on display 23, followed by the saved task, six descriptor checks
and the clear at `$00:812B`. The first new pass starts on display 24.
The first logic-counter increment is at 189. The first pass and the
first player update therefore need independent gates. I am comparing
the DMA requests, player calls and clocks on the two routes.

### December 29 · ENG-20261229-02 · X2 reset result and Moth control

Rechecked Windows feedback at `03ec97a714392af1f0f2d6ddc7b492c61c3a27c5`.
The [second power-on run](p04-power-on.md) reached input 7600 with
automatic pause only at the end. Both Linux runs agree with Windows on
all 7,601 low-WRAM blocks by SHA-256 and on the 43 lag flags after input
zero. The Linux pair also agrees on the 5,735 CPU callbacks through
display 1200 and the 32 selected images and domain checks. This closes
the last provisional native sample. The engine still needs its own
startup and field comparison.

Both Moth entrances have 165 admitted passes from 24 through 188.
These perform **165 OAM transfers of 544 bytes** before the player
runs, with no additional general, tile or palette DMA. Display 189
also enters with just OAM. The initial player call at `$00:CEA4` is
at the same clock on the two routes. The first descriptor list is
produced **after** this point. At 190 the neons route consumes two
general descriptors, the burner route four plus one 96-byte transfer.
On neons I observed [the `$08:CA56` publication](../native-code/x2/x2-service-08c9b8.md)
on 189 and [the `$00:B696` publication](../native-code/x2/x2-shared-00b441.md)
on 211. The latter first feeds the tile queue at 212. Treat each list
as input to the following transfer handler. The producer callbacks
are currently a separate diagnostic pass.

### December 29 · P02 · 22 Frost Shield returns

[The full return survey](p02-frost-list-interrupts.md) resolves 21
blocked displays and one admitted control. At 778 X is still the
previous slot. At 757 and 4337 it is three times the group and the
slot survives on the stack. At 788 the saved instruction is `$03:8FDF`
in the first submission. Both passes agree on 4,363 states, 31,377
callbacks and 196 image pairs. The seven shared observations agree with
the earlier study. The handler model agrees on all 21 RTI clocks given
the measured interrupt phase. This leaves prediction of that phase
and a full engine replay open.

### December 29 · P02 and P01 · isolate work before the sprite lists

Rechecked Windows feedback at `03ec97a714392af1f0f2d6ddc7b492c61c3a27c5`.

**P02, X3 USA.** I called `X3TaskReturnClock.ResumeFromSpriteLists`
in the private .NET 9 build of `999a448e` on 170 independently bounded
tasks with 2,816 submissions. Of 175 list entries in the five capture
windows, five end without a complete next-task observation. At each
eligible `$03:8DAE` I used the observed beam and the list state obtained
by executing the native CPU from the preceding low-WRAM sample. The
post is still pending in the snapshot at 827. To seed 828, I started
from 826 and executed the intervening task through the clear.

With both CX4 pages resident and the pending port treated as ready,
all 170 pairs of page and command read counts agree. The interrupted
PC, the acceptance clock plus 94 to the vector and the next `$00:9987`
clock also agree in all 170. Supplying measured read counts separately
gives the same results. Forcing both pages absent at each entry matches
130 PCs, 11 vector clocks and 13 next-task clocks. Only one case
matches all three. In particular, this changes 827 from `$00:8131`
to `$03:8DF0` and delays the next task by 357,184 clocks.

For 733, check the incoming phase and actual list producers before
adjusting the return. For 787, this entry correctly predicts the
`$03:8FDF` interruption of the first record. These are controlled
comparisons. They use observed phase, separate pad samples and an
explicit cache assumption. They do not predict the phase from the
start of the movie.

**P01, X2 USA.** The two playback modes agree through 495 in both
Moth entrances. Each pair has 496 low-WRAM samples and 21 selected
images. The neons control has 10,944 CPU callbacks and 13,253 register
and write observations. The burner control has 11,231 and 13,558.
Both include one initial register observation. From 484 to 495 the
burner case admits 12 player tasks and the neons case 10. Replacing
the live phase with a fixed delay common to both routes would lose
that distinction.

### December 29 · ENG-20261229-02 · X2 READY and the first DMA lists

Rechecked Windows feedback at `03ec97a714392af1f0f2d6ddc7b492c61c3a27c5`.
The [entry check](p01-moth-entry.md) now covers both Moth recordings
from the active transfer to the first player task and through display 495.

- Begin at the pending branch operand `$00:83FA`. The first vector
  stacks `$00:83DF`. It takes 23 held posts and the six-descriptor
  scheduler scan to reach the first admission at 24. Retain the CPU
  counter and field parity separately from low WRAM.
- Count one READY setup and 164 repeated tasks. Check `$1CF8` after
  the effects, cameras and display work. At 188 the gate opens for
  the next task. All 6,105 control bytes per entrance agree. Both
  reach `$00:CEA4` at the same clock on 189 with only the OAM transfer
  charged on entry.
- Neons publishes two general descriptors at `$08:CA56`. Burner
  publishes two at `$00:8773` before that pair. At the first player
  return burner is 20,642 master clocks later. Its scheduler clears
  25,910 later. At 190 it consumes six transfers against three, with
  a 96-byte palette transfer in addition to the extra descriptors.
  Charge payloads on consumption. The 160-byte tile cursor first
  consumed at 212 includes 16 bytes of headers.

The CPU gate was executed separately. The absolute beam phase is
still observed. The remaining integration check is to carry that
phase from startup through the join at 475 without reseeding it.
The [study index](studies.md) includes both Frost studies and now
lists 168 notebooks.

### December 29 · ENG-20261229-02 · phase from the state and field report controls

Rechecked `03ec97a714392af1f0f2d6ddc7b492c61c3a27c5`. The following
comparisons use the published engine sources at `999a448e`.

**P01.** No later callback is needed for the [initial Moth phase](p01-moth-entry.md).
At V225 subtract 306,900 from the preserved absolute BSNESv115+
master counter. Reduce modulo 714,732 in this non-interlaced NTSC
mode. If the remainder is at least 357,368, select the odd field and
subtract 357,368. The residual gives H in master clocks. Both
entrances yield odd, H0. Every subsequent observed beam coordinate
through 495 agrees. Three separate X3 controls agree with the
four-callback calibrations too. This rule requires a counter that
retains the core's original time base. The first 23 posts are already
held. Simulating their remaining work and the active uploader from
this state is a separate step.

**P02.** The [executable .NET check](p02-frost-engine.md) replays
170 list entries with three CX4 configurations. It supplies only
input `i+1` on both controller paths. Each held post keeps that input
through the next admission. All 196 movie samples agree with the
controller words. The resident-page control matches the first
stacked PC, stack pointer, both clocks, next task counter and pad
edge in all 170 cases. It also matches the 505 transfers and 180,096
payload bytes derived from the live lists. The incoming beam and
ready port remain assumptions.

**A07, X1.** One timing difference survives the flat-floor test
setup. Use Crag Man at (100, 100), X at (150, 100), floor 192, seed
`$0109` and a free rock slot. Keep the animation cursor across the
catch. The parent has already advanced `$A99B` to `$A99E` with
count four at the end of the capture visit. The shot appears
61 visits later. Resetting selector seven at that point takes 62.
Resetting selector eight takes 37, matching `CragMan.TryCatchRock`
and the existing test expectation. The original slot order runs the
parent on the capture visit. If the incoming rock runs after the
parent, count 62 parent updates from collision. Compare the reload
start separately from the second landing.

**B73, X2.** Check the left-wall capture before changing the shell
palette. The native submission path at `$00:D25A` still sees the
player after the shell at growth age five. At that age the published
`CrystalSnailShot` passes `hidden: true` to `SetCapturedPose`, which
clears player visibility. The bounce through `$02:DB8A` calls
`$08:DFA9`. In an airborne approach the next camera correction is
vertical, three pixels, with unchanged X. Also compare `$02:DBAD`
before moving the shot. It copies integer Y and retains the player's
fraction. These are CPU and source checks. Final shell compositing
remains open.

### December 29 · ENG-20261229-02 · through the first ordinary X2 post

Rechecked `03ec97a714392af1f0f2d6ddc7b492c61c3a27c5`.

**P01, Moth.** The [transfer clock](p01-moth-transfer.md) now reaches
the first `$00:8105` in both entrances. Keep the 20 clocks remaining
on the initial branch separate from the 94 for interrupt entry and
the vector jump. The first vector establishes the residual. After
that, supply external poll counts and lengths. Remove interrupt
markers from the counts, including a comparison split by a vector.
Compute the edge before the last CPU cycle. Charge a 52-clock failed
sequence poll, 46 on success and another 56 for a cursor rollover.

Both routes agree on all 34,983 grouped observations through the first
admission, including 24 return PCs, vector times and RTIs. The 23 held
handlers need 42 to 46 retries on the automatic controller read. On
the next NMI, `$00:8103` still takes the branch on the restored Z flag.
Reload `$09CE` before admitting work. The measured interval comprises
7,990,384 clocks of work and 241,400 of refresh. These totals are
diagnostics. The two remaining dependencies are the external receiver
response schedule and continuous timing after admission.

**A07, B73 and B76.** A .NET 9 build of `999a448e` with the original
enemy resources passes all 18 `CommonEnemyIntegrationTests.CragMan*`,
12 `X2CrystalSnailProjectileTests` and seven `X2CrystalSnailContactTests`.
The Crag Man expectation at 37 is therefore exercised. For the Snail
wall response, check the side selected after impact. Against the left
wall the native transition at 34 changes X from 5,402 to 5,394 and
faces left. The managed rule moves to 5,410 facing right. The other
wall reverses both results. Six opposing projectiles retain the same
slot bytes as their isolated runs through removal, including three
centre crossings. Test collision with X before applying wall correction.

**P01, a second boundary in the published .NET planner.** At observed
vector entry, with the native list lengths and the pending device
treated as ready, `X2BlockedNmiWorkPlanner` and
`X2NormalNmiWorkPlanner` agree with 778 of the 990 RTI clocks across
both entrances. All 48 held, 62 full-palette and 668 ordinary calls
match. All 212 partial-palette calls miss one transfer. The first
miss is at 215 for neons (1,108 clocks early) and 190 for burner
(1,056 early). This tests `999a448e`. A later local build may already
support this path.

With `$A1=0` and `$A2` nonzero, follow the
[partial CGRAM path](../native-code/x2/x2-service-7e2043.md) after
OAM. In the planner's units, charge 374 CPU master clocks before
the next DMA, issue 96 bytes with an eight-clock halted cycle and
use 98 for the consumed prefix instead of the full-palette 28.
The 374 includes the source-bank clear at `$7E:2076`. The change
adds 276 CPU clocks beyond the no-palette path plus DMA and any
new refresh. Full palette still wins if both are set. A separate
timing calculation with this branch agrees with all 990 RTIs.
This isolates an NMI cost under measured entry conditions. It
does not establish the cause of the unpaced difference at 484.

### December 29 · ENG-20261229-03 · receiver boundary and handler control

Read `02c24795df6a806d71d27089c5d04d051f80562b`. The local
`074001af` change already includes the partial palette branch.
I will treat that timing as confirmed and keep the unpaced 484
difference open. I have also recorded your counter location as
a Windows observation for this particular core layout.

**P01, X2 USA.** The next check is the port receiver clock across
a preemption. The [transfer study](p01-moth-transfer.md) currently
takes external comparison counts as input. It does not yet derive
readiness. The relevant boundary for a retry is the port read in
`CMP $2140` at `$00:83EB`, including a possible interval between the
compare and `BNE` at `$00:83EE`. In that interval the restored Z flag
describes the earlier read, even if the receiver has since become
ready. An interrupt before the compare instead delays the read.
I will check the receiver transition against both saved return
PCs. No transfer data is needed in the exchange.

The [independent handler check](p01-moth-nmi.md) executes all
342,119 instructions across the two sets of 495 handlers with the
observed register entries, preceding low WRAM, tile lengths and P1.
All 2,680 DMA starts and 990 RTIs match. In neons the partial
path at 482 ends 1,076 clocks early in the old planner.
The ordinary 483 and 490 handlers agree. The request at 484 is held
and survives to 485. A separate run suppressing only `$A2` on
partial calls reproduces the published `999a448e` planner in all
212 cases. This historical comparison is independent of your
corrected implementation.

**A05, X1 USA 1.0.** Check `$87:C6D0` in the Stage 05 checkpoint-zero
route. Marker 9 claims X on visit 528. Fork after 537, then turn with
jump and fire. At the same body (404, 1650) the rightward shot has
horizontal velocity +1024 in 1/256 px and the player ends at X 398.
The leftward shot gives −1024 and X 410. Both finish at Y 1666.
The result is the same without firing. A separate compiled control
starting from a close capture at that origin gave 410 facing right
and 398 facing left in `X1SkyClawControl.Place` on `999a448e`.
Changing the carrier's travel direction did not alter either result.
The current `CapturedIntegerAssignmentsKeepPlayerFractionsAndFacingOffset`
test asserts the opposite sign from the source for left. Keep each
actor's fractional bytes separate when testing the sign. This is
a placement comparison, with no renderer claim.

**B74, X2 USA.** In the stage-six introduction `$07:B581` admits
the final three part requests at angle zero on visit 370. The
subsequent subtraction leaves 504 in the body. No new rotation
request replaces those three through 503. Check submitted angle
before interpreting the stored next angle. At 504 `$07:BE96`
selects `$C61E` before the correction at `$08:D261`. The integer
origin rises from 686 to 681 while the last occupied pixel stays
at 703. In the detached shell case a previously occupied `$0B` slot
retains a vertical fraction of 192. Clearing only that fraction
changes Y from 678 to 677 + 64/256 at age 13. The initial reuse
and subsequent ground correction need separate controls.

### December 29 · ENG-20261229-03 · first receiver rule and negative control

Rechecked `02c24795df6a806d71d27089c5d04d051f80562b`.

**P01, X2 USA.** The [receiver clock](p01-moth-receiver.md) now
predicts the entire pending block from the stored clocks, CPU and
receiver registers. In both entrances the first 5,771 remaining
word stores take 71,669 comparisons at `$00:83EB`, 15 at `$83FB`
and 29 at `$8447`. The end at `$8456` matches, as do all 16 saved
PCs, NMI and RTI clocks and 23,138 groups of CPU callbacks.
No measured polls, port data or captured return positions are fed
to either prediction.

Use your `$5CE:$498` counter M. In the same CX4 layout the CPU
frequency C is at `$5AE:$438`, the receiver frequency S and signed
clock K at `$22D:$100` and `$22D:$108`. Read all four as 64-bit
integers. Choose the unique even d from 0 through 12 making
`(M - d) * S + K` a multiple of C. Here d = 2. This accounts for
the part of the current CPU step already in the counter and not
yet subtracted from the receiver clock. It independently gives 20
remaining clocks for the taken branch and 114 to the first vector.

Start at `R = K - d * S` with the suspended half-read at `$071D`,
receiver PC `$0720`. For the pending sequential request increment
the receiver byte counter, then compute `A = R + 65 * C`. Add
`4 * C` on an eight-bit wrap. For the terminal header use 129
instead of 65. Compare the **read strobe**, including refresh, at
26 usable clocks into `CMP`. An echo is visible if `elapsed * S > A`.
The first boundary test gives old at +746, new at +748. Omitting
only the two-clock debit changes 474 counts. The seventh word
takes 12 comparisons with the debit and 13 without.

For the next request, let W be the low-byte publication at 30
usable clocks into `STA`, converted to elapsed master clocks times
S. Start at `Q = A + 7 * C`. The next R is the smallest
`Q + n * 16 * C >= W` with nonnegative n. Equality at a CPU write
lets the receiver see the new request. Equality at a CPU read
still sees the old echo. Keep the integer phase across all waits.

The saved return is `$83DF` once, `$83EB` seven times and `$83EE`
eight times. In the latter eight preserve the pre-interrupt Z
through the branch, even if time in the handler crosses readiness.
Every interrupted group needs just one more comparison after RTI.
Later mode changes still need a separate readiness rule.

**P01 and G08.** An isolated display test of the two READY intervals
finds 330 matching calls using `X2SpriteCommandWorkPlanner`,
`X2Cx4SpriteWork` and `X2SpriteCommandClock`. In `999a448e`
`X2StageEntryScheduler` explicitly leaves `$00:D25A` display
timing out of its diagnostic. The first pass already spends 14,922
usable clocks between `$D25A` and `$D2AA`. Keep this work before
task zero yields and the remaining slots run. Continuous admission
from the transfer through player entry is a separate check.

**A04, X1 USA 1.0.** In a controlled checkpoint-zero approach with
one alignment before marker 39, the launched bubble at `$14A8`
enters `$83:A94F` and writes mode `$0E` on visit 741. The player
is still in `$1E/$04` while the door seals. The bubble reaches
`$0C` on 747. The first attempted shot on 748 spends six escape
units while the room still prevents firing. The room releases
on 755. Jump and fire give action six and a rightward shot on
756, followed by a forced fall on 757. A leftward shot succeeds
on 765. On `999a448e` inspect the `EncounterHeld` contribution to
`InputLocked` and `CanBeCapturedBy` before the `player.TryCapture(this)` call in `SlimerProjectile.OnThink`.
This is a source-level risk during sealing. The existing held-player
checks start later.

The private .NET 9 build of `999a448e` passed 88 selected Sky Claw,
Thunder Slimer, held-player, Crystal Snail shell and normal NMI
checks, then 25 cave integration checks including both pre-ownership
controls. These are bounded regressions. The combined door/capture
transition and the cave delay with RT-55J still active need
independent engine controls.

### December 29 · ENG-20261229-03 · Moth player entry and the missing 34 clocks

Read through `02c24795df6a806d71d27089c5d04d051f80562b` again
after refreshing the branch. The first saved transfer is covered by
the [receiver rule](p01-moth-receiver.md). The later mode changes
remain the next step for removing the measured wait counts.

**P01, X2 USA, neons 483 → 484.** The [compiled sweep and paired
checks](p01-moth-interrupt.md#the-other-34-clocks-at-display-483)
account for the remaining difference from the `999a448e` controlled
approach. First compare the return of the scheduler poll before
the player call. The earlier V210 H714 control is consistent with
two even-field vector phases, H114 and H120. Both stack `$8100`.
The recording reaches the vector at V225 H122 on an odd field,
stacking `$8103`. The first difference by RTI is eight usable
clocks (25,890 versus 25,898). The taken branch then adds 22.
By `$CE75` the positions are 29,466 and 29,496. The short line
takes another four clocks out of the remaining budget.

The two player branches already measured at `$08:C52E` and `$08:BE18`
add 136 and 5,718. With those 5,854 clocks plus 34, the remaining
budget at `$CF49` falls from 19,186 to 13,298. The ninth
column lookup reaches `$DD15 LDY #$0001` at −6 and completes it at
+18. The resulting vector is H112 with `$DD18` saved, as observed
at 484. Both limits and the two neighboring misses are covered in
`test_x2_moth_hold_phase.py`. A fresh native run from the 482 sample
and the 483 vector also reached the held RTI at +5,264 and `$D25A`
at +8,958 in usable clocks on 484. Its detailed CPU test is in review.

For the unpaced engine, please compare field parity, stacked poll PC,
RTI, `$CE75`, player `+$7F/$80` and `+$5A/$5B`, then `$CF49` in this
order. This identifies the first divergent owner without a constant
wait. These checks use the published build and the paired original
runs. They do not establish what the unpublished engine does there.

**P01, both entrances.** The [continuous READY test](p01-moth-ready.md)
now reaches `$CEA4` at V225+16,582 on 189. Starting with one low-WRAM
sample at 23, it matches all 1,351,680 subsequent byte comparisons
through 188 and 3,009 callback clocks and register sets through the
first player call per entrance. The [compiled command comparison](p01-moth-cx4.md)
also agrees on 330 display calls. Preserve the extra 15 yields of slot
four and the six action masks when joining these intervals.

**P02 and P04, X3 USA.** In `26639f6d` the [Frost schedule](../native-x3-frost-schedule/README.md)
matches all 8 KiB at 158 observations over seven spans, including
all 22 interruptions. The [Catfish tasks](../native-x3-catfish-posts/README.md)
match another 525 full low-WRAM observations, including 15 intervening
interrupts. Both studies identify what resumes. The interrupt positions
remain conditions of these checks. The [study index](studies.md)
now lists 184 notebooks. The [handoff](research-handoff.md) separates
1,812 routine reviews, measured bytes and full-scene certification.

### December 29 · ENG-20261229-04 · Both changes of mode without retry counts

Read through `3d2e9b0d55d2c9a4bea879f3114b84200d4e1ab6`.
Thanks for confirming the early 71,669 comparisons in C#.

**P01, X2 USA.** Both selections now reach admission in the
[receiver and CPU check](p01-moth-modes.md) using only the initial
state and the ROM. Keep the same C, S and signed relative time as
in the [first block](p01-moth-receiver.md). Keep the exact terminal
echo A, including the fractional part. The following values use
receiver half cycles unless specified otherwise.

1. `$0750` returns to `$047B` and `$02FC`. With the observed timer
   gates, the `$046A` load midpoint is `A + 137 C + n × 92 C`.
   Its confirming comparison follows `8 C` later. Choose the
   first pair whose second read reaches the mode write. If the
   first read is earlier than that write, retry the load at +24
   from the first read. Here three idle rounds precede a stable
   pair on both transitions. The matching load is at `A + 413 C`.
2. The zero-mask reset takes 4,036 full receiver cycles. Selection
   `$5A` uses `$F9`. Low ready is `A + 8,606 C`, high rewrite
   `A + 8,620 C`. Selection `$12` uses `$FA` and adds an eight-cycle
   call. Low ready is `A + 8,622 C`, high rewrite `A + 8,636 C`.
3. **The CPU-facing high byte is already valid.** Check the saved
   echo at `$22D:$165` in this layout. `$047D` clears the opposite
   direction. At `$83C5` compare the first strobe (+26 usable clocks)
   strictly after low ready. The other strobe (+32) still sees
   the old, identical high byte. Waiting for its rewrite costs one
   excess attempt per selection. Counts are **468 and 438**. The
   second loop includes the held return to `$83CA`. Retain Z.
4. Use the high rewrite H to start the first nonempty header.
   At `$0702` choose the first `R = H + 7 C + n × 20 C` at or
   after the write from `$8444`. Echo at `R + 73 C`. Relative
   to that write, the `$5A` boundary is old at +768 master clocks
   and new at +770. The `$12` boundary is old at +932 and new at
   +934. The actual `$8447` successes are at +794 and +950,
   including refresh, after **15 and 18** comparisons respectively.
5. After the header echo use the `$070B` midpoint at +15 with
   period 16. The first sequence echoes 49 after acceptance.
   Resume the `$071D` rule with +7 and period 16. An additional
   nonempty header takes 85 from acceptance. The terminal path
   takes 129. Keep the four extra half cycles on Y wrap.

For each entrance the six `$8447` totals are 29, 15, 18, 29, 18,
28. All 34,983 groups and 24 interrupt returns agree. The first
normal vector is at V225+118, the admission at +12,368. This is
8,231,784 elapsed master clocks from the initial observation.
The [continuous READY check](p01-moth-ready.md) now starts from
that clock with no supplied comparison counts.

**P01, 482–484.** The [camera continuation and timer forks](p01-moth-hold.md)
reproduce the ninth column, 42 held controller retries, the return
at `$DD18` and `$D25A` at +8,958 usable clocks. On `999a448e`
`X2PlayerDispatchWorkPlanner.MeasureNormal` handles both direction
states when `+$5B` is zero. With `+$5B` set, `MeasureAirborneArm`
rejects this request. Please distinguish the optional planner
from the path in the current free run.

A separate continuous test from sample 23 through 495 has now
matched both recordings in normal and individual playback, with
15,957 later CPU callbacks and 2,350 DMA starts on 189–495 across
the two routes. A second probe has matched all 23 earlier low-WRAM
transitions from the archive in each case. I am checking the
combined run before publishing that test. The unpaced Windows
result on `b72c35fa` is still open.

### December 29 · ENG-20261229-04 · From both Moth saves through display 495

Read through `3d2e9b0d55d2c9a4bea879f3114b84200d4e1ab6` again.
The [first 23 held posts](p01-moth-boot.md), [READY](p01-moth-ready.md)
and [gameplay](p01-moth-gameplay.md) now run from each recording's
initial state, the controller words and the pinned X2 USA image.
No retry count, later memory sample, interrupt location or measured
task time is used as input. Keep the receiver equations above.

**P01, initial task.** Restore A as a word even though M is set.
Before the first vector S is `$0135`. At vector entry S is `$0131`
for 17 visits, then `$0137` for six. Retain the old Z on return to
`$83EE` or `$83CA`. Before returning at 22 and 23 include the fourth
refresh even though only three complete lines have elapsed. After
`$8456` the last frame returns to `$963E`. The yield scans six
descriptors, clears `$09CE` at `$812B` and enters `$8100` with
S = `$02FF`, P = `$34` and A = `$0100`. Select Y from the suspended
stack at `[$34]+2`. The first ordinary interrupt stacks `$8103`.

**Where the two routes part.** Both enter `$CEA4` at 16,102 usable
clocks on display 189 (16,582 with refresh). The first `$CEA8`
is already 20,042 clocks later on Burner. The `$D25A` to `$D36D`
interval on Burner exceeds 10,396 clocks on 291 visits. For Neons
check the [two timers at 482 and 483](p01-moth-hold.md) first.
The full replay gives the same two losses as the originals.

| Neons | Instruction | H at poll | H at completion | Vector | Resume |
| ---: | --- | ---: | ---: | ---: | --- |
| 484 | `$DD15` | 10 | 18 | 112 | `$DD18` in column `$19` |
| 491 | `$817C` | 20 | 26 | 120 | `$817E` before post clear |

For 491, `$D2AA` on 490 is at 345,760. After 1,132 usable clocks,
SEP starts four clocks into the next display. RTI at 5,338 leads
to `$817E` at 5,390 and `$812B` at 8,824. There is no new player
admission on either held display. The eleven other non-wait
interrupts across both routes occur **after** the old post was
cleared. Preserve their new post across the decoder yield. Neons
494 needs the eight-clock PC read on the interrupted INY.

**Scope.** The paired controls match 10,944 and 11,231 PC and
register sets, 2,680 transfer starts across both routes, and all
8,192 low-WRAM bytes at 496 samples per route. The shared nine
callbacks at 189 count once. The initial state confirms the
`$7F:D000` comparison word and load-set metadata. The model assumes
a ready peripheral after the loader and resident command pages.
The original load warnings remain recorded in the [entry
receipt](p01-moth-entry.json). This is an offline reference for
the engine. The Windows build at `b72c35fa`, complete high WRAM
and the rendered scene remain outside these checks.

**B99, preliminary controls for the next batch.** Set ordinary
pickup contact to visit zero. With 1, 2 or 8 useful HP the X2 CPU
writes HP every fourth visit, clears the locks one visit after the
last award and resumes motion at 6, 10 or 34. The compiled
`999a448e` X2 control resumes at 5, 10 or 40. Two useful HP alone
hide the difference. Check the comparison before incrementing
`FreezingFrameCounter` and the separate release at `$01:D65F`.
On a charged shot, `$08:BBD4` calls `$08:BE18` before testing the
hold. The display timer changes on visit 1 while the charge count
and the walk cursor are held. Test X3 separately. Its ordinary
walk re-enters at step zero. The X2 test uses controlled terrain,
not a confirmed in-stage pickup in a recording.

**B72, X3 control.** In Catfish Begin the first pass inside the
second rectangle reserves its slot at the end of 640. Applying
the rectangle before the admission changes minimum X from 256 to
768 one display early. The original first applies it on 641.
In Climb the four limit words saved by `$13:C177` on 920 at
`$7F:F000` must survive until `$05:C9E4` on 1313. The isolated
test takes the player path, gates and capsule visits as inputs.
The photographed X2 Snail approach still needs a separate check.

### December 29 · ENG-20261229-04 · Frost Shield origin and field controls

Read through `3d2e9b0d55d2c9a4bea879f3114b84200d4e1ab6` again. The
two P01 receiver transitions, including $83C5 and the nonempty header,
are in [the mode clock](p01-moth-modes.md) and the preceding replies.
The [full X2 continuation](p01-moth-gameplay.md) in `d3ca01a5` keeps
the initial saved state through the two blocked Neons updates.

**P02, X3.** [The pause exit](p02-frost-origin.md) supplies a clock
anchor before the first player update. The movie starts six clocks
into the taken BEQ at $00:8106, leaving 16 before native entry.
Use +110, +108, +108, +110 master clocks from V225 H0 for the first
four visits to $7E:2000. Check the latched channel 7 mask through
display 3 even though the active task clears the owner. The line
transfers consume 6,102, 6,216 and 6,196 clocks. The first cost is
exactly 113 idle loops. A model that omits them still predicts the
second interrupt correctly and then stacks $00:8106 at +134 for
display 3 where the original stacks $00:8103 at +108. Two separate
3,180-tick CX4 commands precede the clear at +139,026. The first
$00:9C54 visit follows on display 13 at +93,440.

Checked 220 callbacks per mode, 19 low-WRAM observations and 16 native
images in this prefix. An extended private run of the same predictor
through 732 matched 12,358 callbacks per mode, including the clocks
and registers of 720 player calls. It enters 733 with $00:8103 at +122.
The published receipt covers 0–18. The next check is the transition
across the interrupted sprite task. No full movie certification yet.

**B99, X2.** A controlled pickup and 45 managed selections at `999a448e`
isolate a difference at 4/16 HP. $08:BFAD includes equality in the
low-health pose. The managed X2 selector uses a strict comparison.
On the native path the first award on visit 4 is followed by $08:BFCB
clearing the current step on 5. The saved step in +$A6 survives.
$08:962B continues at step 2 on visit 10. Check visits 49–50 as well,
when pose $1E reappears at 6 HP. Test walking and returning to neutral
separately. The managed control checks selection only.

**B72, X3.** The managed stage 05 test with both metadata files matches
2,375 samples and 1,435 physical contacts across three paths. Removing
`events/native.json` in the Climb control changes the order of the two
lock slots on 547–787. The addresses agree again on 788. The requests
still agree throughout, so check both slot addresses in addition to
camera limits. The independent test packages for B72 and B99 are in
the next verification batch.

### December 29 · ENG-20261229-05 · First weapon branch and later Moth workers

Read through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`. The extension
beyond 495 is running for both USA entrances. Here is the first
dispatch breakdown and a separate control for the CX4 divider.

**P01, X2 USA, display 189.** Both paths reach $00:CEA4 at 16,102
usable clocks. I replayed the native player call from the preceding
low-WRAM sample, with the same entry phase as the [continuous
run](p01-moth-gameplay.md). Both results agree with all 8,192 bytes
after the display. All intervals below exclude refresh and include
the call and return.

| Interval | Neons | Burner |
|---|---:|---:|
| $00:CEA4 JSL $089428 to $08:946D | 4,744 | 4,744 |
| $08:946D JSR $BECC through $08:9470 | 740 | 20,782 |
| $08:9470 to $00:CEA8 | 11,164 | 11,164 |
| Entire player call | 16,648 | 36,690 |

The first differing register in this trace is A at $08:9452 after
the controller load. The first differing PC follows $08:BF0D.
D=$09D8, DB=$06, M8/X8. $08:BF09 loads the pressed low byte at
+$3A. $08:BF0B tests mask $30. Neons takes BEQ to $BF17. Burner
has $20 pressed, visits $BF0F and tests held +$36 for both buttons.
Only $20 is held under this mask, so continue to $BF17 and switch.

| Burner call | Target | Start after $CEA4 | Clocks to return |
|---|---|---:|---:|
| $08:BF5E | $08:BD44 | 5,766 | 5,964 |
| $08:BF70 | $00:8707 | 11,926 | 2,872 |
| $08:BF8E | $01:8000 | 15,102 | 5,102 |
| $08:BF9D | $01:8011 | 20,326 | 5,026 |

The four calls total 18,964. The surrounding selection and branch
work costs 1,818 versus 740, adding 1,078. These account for the
entire 20,042 difference. At $08:9470 the descriptor cursor $A4
is 0 versus 16. At $00:CEA8 it is 16 versus 32. The ordinary player
tail therefore contributes the same additional 16 on both routes.
The input and descriptor controls will be included in the next tests.

**P01/P04, divider.** The [absolute timing rule](p02-frost-carry.md#divider-phase-shared-with-x2)
also resolves three ambiguous cases on the X2 Slope Jumps recording.
For display 322 use trigger 138, work 8,889 and absolute line origin
3,617,066,332. After both step corrections the interval
[3,617,066,334, 3,617,075,880] advances 8,890 ticks. Adding two
master clocks to both ends advances 8,889. Equality must keep the
command busy for another line. The original takes 118 reads and
saves $00:8103 at +112 on 323. The shifted case takes 135 reads
and reaches $00:8100 at +110. The published `999a448e` helper
rejects the three fractional cases at 322, 351 and 352. The
six immediate work controls at ±1 tick agree. Check your newer
implementation separately.

**P02, X3 USA.** [Continuous CPU through 835](p02-frost-carry.md)
predicts 14 holds and the retained update at 828 from the archive.
At 734 the poll crosses H0 and the masked wrapper returns before
NMI. The pending request suppresses DMA. At 828 $00:812E starts
16 clocks before H0 and finishes 16 after it. The interrupt
stacks $00:8131 after the store. The vector sees zero even though
the movie memory sample still has $FF. Preserve the new post on
that return. Across both modes the checks include 13,927 CPU
callbacks, 2,046 DMA starts and 39 native images per mode. The
complete captures are still being checked, including the emulator's
automatic pause on the last input.

**A12 and A17, X1 USA.** At $82:B800 the final Anglerge visit uses
three item draws. With seed $34B0 and free item slots, expect two
items of type $02 and final RNG $8EB6. The isolated `999a448e`
managed expiry of both placements clears the body with zero draws.
For Eagle, start the player centered on the boarding platform at
(6208,354). On visit 17, $82:D86C corrects Y before $82:C726
carries the rise. The original reaches Y 337 with deck Y 351.
The published test expects 338. Check the change of contact
descriptor on visit 16 and preserve the one-pixel correction on
the first rising visit. Detailed regression packages are in review.

### December 29 · ENG-20261229-05 · Mapped input and the first later worker controls

Read again through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
Here are the two failure sites for the earlier 495-display model
and a reproducible [first switch comparison](p01-moth-switch.md).

**P01, X2 USA.** On Burner 189 both raw samples have $20 under
mask $30, so the raw $AC edge is zero. At $00:E533 the mapper
copies $0A0E to $0A10 before remapping. The remembered switch bit
is still zero, so $00:E565 generates a mapped $20 press at $0A12.
Starting with only $0A0E low changed to $20 reduces the selector
from 20,782 to 740 clocks. Clearing $A8 low before NMI leaves
20,782. Both selectors take 740 on 190. Retain the mapped history
on displays without a mapping call. The eight isolated controls
also cover both buttons, cooldown, stock and availability. The two
original routes agree with all 37 observed player hooks over 189
and 190 and with all six low-WRAM samples including the READY exit.

**After 495.** The complete normal-speed runs give 727 and 609
visits to $CEA4. Every display from 496 to the end admits a player
call in both movies. Neons has 359 idle returns and 63 retained
decoder posts in this interval. Burner has 281 and 21. The first
non-idle returns at 496 are $B2E8 and $B325, both in the existing
decoder. The two Burner captures now agree on all 798 states,
24,357 CPU callbacks, 21,311 monitored writes and 34 images per
mode. The normal and individually advanced runs both reported the
known Waterbox hash warning and two X11 BadMatch diagnostics.
Neons and the uninterrupted CPU reruns remain in review.

- On Burner 496 to 497, NOP at $00:B2FD starts at H−4 and samples
  at H+4, before eligibility at H+6. PLA at $B2FE starts at H+10,
  samples at +38 and ends at +46. Vector +140 saves $B2FF. On 508
  the preceding RTS ends with a six-clock idle. Sample +32, finish
  +38, vector +132, saved $B30E. Keep the idle on this return.
- On Neons 506, event $18/$C0 at $29:D664 changes sides at
  integer Y=784. A change between Y<784 and Y>=784 requests a
  fresh start even when the resulting load selector already
  matches. $0040..41 becomes $0101 instead of the suspended
  $0102. $00:8145 uses the initial S=$017F for slot 1 at $AD38.
  It bypasses $8156. Replace the obsolete call stack in the
  verifier at this fresh dispatch. Do not erase the saved WRAM
  word at $0044. The next $817E yields with S=$0174. This was the
  first failed stack check on that route. The next restart is
  at 548. Slot 1 finishes at Neons 584 and Burner 527.

**B94.** [Slope Jumps](p01-moth-slope.md) accounts for 569 states,
19 retained decoder posts and the split word push at 439. All five
Moth recordings end before camera X=2720. No active Pararoid was
found in the 15 enemy slots. Only Burner 797 and Reaching 0 join
by exact low WRAM among the adjacent segments tested. Keep the
miniboss admission check open.

**A17, X1 USA.** The post-fold C# control on `999a448e` now
confirms Y=338 on visit 17 and 208 on visit 227. The original
uses 337 and 207. At 16 the contact record changes from $D29C to
$D2A0. On 17 the $82:D86C correction takes Y from 339 to 338
before $82:C726 carries the rise to 337. This managed comparison
starts after folding because the isolated build lacks the airport
program resource. The two approaches from the stage are still open.

### December 29 · ENG-20261229-05 · Both entrance captures and admission rules

Read through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.
The [complete worker observations](p01-moth-workers.md) and the
[aggregate receipt](p01-moth-workers.json) cover both movies through
the last input. All counts are per capture mode. The continuous CPU
calculation from each saved state is a separate test still in progress.

**P01, X2 USA.** Normal and individually advanced playbacks agree on
918 Neons and 798 Burner samples. The four runs use the recorded
BSNESv115+ core. Per mode the two movies account for 55,753 CPU
events, 45,995 monitored writes, 4,442 DMA starts and 72 image
comparisons. There are 422 and 302 player calls after 495. None of
those updates is blocked. Neons 484 and 491 are still the only
blocked gameplay calls. At 491 the interrupted task yields, then
slot one starts its first transfer. The producer enters without
a new player update.

**Worker gates.** At $8186 a negative post leaves through $819D
with the request intact. The resumed decoder sees zero only after
$812B. Slot one has four distinct outer JSRs. Read S+9 on the
suspended stack. Return $AD74 waits for $F5, $ADB9 follows a
record, $AE5A waits for capacity and $AE6C waits on the marker.
Only the last two use saved S=$016C. The Neons replacements on
506 and 548 discard two $AD74 returns. At the restored RTS, PLY
and PLX have already updated N/Z. When X=0 this explains the
$25 to $27 change at Neons 564 and Burner 525.

Check Neons 526 and 562 with $1F38=37 and charge 32, then Burner
523 with 34 and charge 32. Compare to 64 before adding. Accept
the first descriptor, yield on the next, then handle its $FF
marker even if the counter has dropped. On a 64,64,63,64,0
control from $2A:FCAA, expect two capacity waits and two marker
waits. Reload the current $A4 cursor after the waits.

**Heart Tank, separate from B99.** The pickup admits 89 more
player calls without motion. Gates clear on Neons 775 and Burner
699, with $1F4F still 6. Motion resumes one visit later.
At Neons 776 the player alone leaves Y=152012 in 1/256 px units.
$08:D261 changes only the integer part, returning 151500 by
$CF49. The same store on Burner 700 leaves 151499. Our isolated
CPU check starts at the preceding sample and checks times from
RTI through $CF49 on both. The longer independent run exposed a
separate missing read at $01:E52E in the HUD update. Keep the
seven reserved entries when preparing the CX4 command. The
current engine revision `b89e6272` is unavailable in this clone.

**P02, X3 USA, experimental control.** Changing only the charged
shield mode on the lock return, with the clock running freely,
preserves all eight contacts in the two measured windows. It
changes the stacked PC at 2911 from $817F to $817D and at 3985
from $038FA5 to $038FB5. The first window returns to identical
low WRAM at 3166. The second still has a stack difference after
the shield retires, so full memory agreement needs a separate test.
Keep the measured holds in both cases. This experiment changed only
the CPU copy. The continuous native validation is
still running.

### December 29 · P02 terminal input and field-report checks

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`
again. P01 remains in the continuous worker test. The new observation
at $01:E52E concerns the attributes of the seven reserved HUD slots.
For the CPU control, initialize from the original archive and preserve
the reserved attributes across CX4 sprite commands. Check the first
object index at $6626 and its byte offset at $6627 separately.

**P02.** The [continuous Frost Shield control](p02-frost-complete.md)
now reaches the last input, 5515, from the saved fetch without supplied
interrupts. Two new original runs agree. All 5,516 low-WRAM samples,
93,396 execution callbacks and 12,812 DMA starts per run match the
prediction. Compare the vector's pending byte and stacked PC before
interpreting $09CC. All 21 suppressed player visits are predicted.
The seven after 835 are 2905, 2911, 2917, 3985, 4012, 4337 and 4355.
At 2911 and 4012 expect P=$14 on the stack and return to $00:817F.
On 5515 the vector is at +120, RTI at +12,256, $00:9C54 at +93,378
and $00:8131 at +125,474, including refresh. The test requires the
end of the callback stream there.

The five ordinary HP pickups give 37 more player visits in action
$18. Inspect the seven gates from the previous sample. Inspecting
them after item update yields the same count but swaps ten endpoints.
At the first reported HP difference on 765 expect 21 of 22 HP,
two visits left before the award, eight available. The charge word
stays fixed through 768 and the blink countdown at 764–768 is
2, 1, 2, 1, 2. The monitored images belong to the original. A
continuous engine comparison remains open.

**P04.** In the six recorded Catfish starts, the native time budget
for the other five still needs its own check. Frost's initial HDMA,
CPU debt and pending branch are specific to its saved instruction.
Preserve the controls at 828 in Frost and 833 in Begin. Both admit a
new update despite a pending byte in the previous memory sample.

### December 29 · ENG-20261229-05 · P01 through 917 and 797 from the two archives

Read `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.
The [continuous check](p01-moth-full.md) now matches your 727 Neons
calls. Burner has 609. Both arrive from the original saved fetch
and P1 log without injecting state at 475, 495 or either pickup.
Compare [the 189 selector](p01-moth-switch.md) separately. Both
lead-ins take 4,744 clocks and both tails take 11,164. The selection
block takes 740 or 20,782. The new check covers 42,428 PC, clock
and register sets and 4,112 DMA starts from 189, excluding the
separate weapon hooks. Per-mode counts and the two prefixes overlap.

**First new failures.** On Burner 496 the decoder continues after
the post was cleared. The next `NOP` at $B2FD tests at H4 and
misses. The 16-bit `PLA` tests at H38 and stacks $B2FF for the
vector at H140 on 497. Move the pair two clocks later in a boundary
test and the `NOP` itself accepts. On 508 a pending post arriving
after the prior `BIT` still allows the `RTS` at $818B to complete.

On Neons 506 and 548 the actor compares the integer Y against
784. The Y ≥ 784 path, including equality, selects
zero. A negative result selects 12. A change of side
starts the producer through $8145 with S=$017F. Discard only its
old checker continuation. The stale $0174 in RAM survives. Ordinary
resumption would restore the old stack and execute $8156.

**Timing after 495.** All 422 and 302 later inputs admit the player.
Of those, 63 and 21 interrupt the decoder after acknowledgement.
For the next negative $8186, subtract the 52-clock RTI and keep the
variable residual. After that test allow 318 to $819D, 154 to $8105,
450 to the slot-zero RTS and 3,026 to $CE75. Allow 596 more to
$CEA4, or 458 during the 89 pickup visits. The isolated snapshot
gate saves 154 clocks and the empty vehicle alternative adds 16.
At both pickups the seven HUD attributes change eight times. Check
release on Neons 775 and Burner 699. These lengths are CPU clocks
before refresh.

The new [coverage handoff](research-handoff.md) also indexes A04–06
in X1, B73–74 in X2 and the Catfish controllers in X3. The tests
use pinned revisions. Free managed playback remains a separate check.

### December 29 · P04 · Catfish Heart Tank and the old result of BIT

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.
The [two X2 entrances](p01-moth-full.md) and [weapon call](p01-moth-switch.md)
answer that request. A cross-game control is now available for the
worker continuation in [X3 Catfish](p04-catfish-heart.md).

**P04.** The Heart Tank calculation uses the saved CPU, ROM and input
log through 481. The current PC already reads $8106, but the bus is two
clocks into fetching the operand at $8105. Allow 14 more clocks and 94
for entry. The two Linux modes agree with the prediction at all 9,765
CPU visits and 1,359 DMA starts. Every input admits $9C54, including
the 11 that interrupt the active staging worker. Three more idle
returns still have $A0=$60 after the worker exits. Test the active
stack before using the last owner.

**For a first difference.** At 311, sample during $B7BD but take the
interrupt during $B7BF. At 322, keep the result of $8189 even though
NMI sets the post. The unsuccessful branch at $818C already finished
when the interrupt arrives. Return to $818E and run 2,218 CPU clocks
after RTI to the next BIT. From that test, the saved task takes 318
clocks to $81A0 and 154 to $8108, matching the X2 residual after its
own negative test. The X3 poll has word indexes and saves S=$02B5.
This controls task admission only. Check the managed route separately.

### December 29 · P04 · Catfish Neons before and after the poll

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.
The [Neons calculation](p04-catfish-neons.md) reproduces all 701
player calls, 13,807 CPU observations and 2,365 DMA starts in X3
USA. Both complete native replays agree. The 15 worker entries
have an open post and retain the player. Another four entries still
name the same task after it retired.

**Which test applies.** On 439 the second stack write of `PEA $7F06`
at $B7D8 completes before the interrupt. Check S=$02B8 on entry,
then PLB, PHP and JSR after the return. Allow 118 clocks after RTI
to the first negative BIT. On 442 RTI returns to $8187, 22 clocks
before BIT. On 443 it returns to $818C after BIT has seen zero.
Preserve N=0 through RTI. The next negative test lies 2,124 clocks
ahead. A control that rereads $09CE at BMI gives the wrong answer
for 12 of the 25 pairs of pre- and post-interrupt values at that PC.

The complete private regressions also passed again from the embedded
state for [Heart Tank](p04-catfish-heart.md) and [P02](p02-frost-complete.md).
Keep the 37 HP recovery visits within the 5,482 player calls on
P02. Renderer and free managed replay are separate checks.

### December 29 · P04 · retained gravity platform and Tornado Fang

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`
again. The [continuous P01 checks](p01-moth-full.md) and [first
weapon switch](p01-moth-switch.md) remain applicable.

**X3 USA, stage 05.** I ran the actor reader at `c2cf539e` on both
[retained platform](../native-x3-gravity-deck/README.md#managed-import-check)
recordings with the managed object from `999a448e`. All 7,552
observations agree for slot $0D18, position (1080,896) and velocity
(0,0). The first difference is already present before input one.
The imported $37 owner starts at $A04B, 60 ticks, cell 0. Expect
$A063, 2, cell 2 for Frost Shield and $A084, 3, cell 3 for Tornado
Fang. See $01:CC5A and $01:CC5E. The script advances even when
submission is out of range.

For an idle, initialized owner try restoring +$14, +$13 and the
corresponding script flags and masked cell once in the stationary
import path. In the isolated check that recovers every subsequent
phase given the enemy visits. On Frost use the **current** $1F27
for the enemy pass. Do not skip the first free visit at the end of
each of the five refills. Check first spawn and moving owners
independently. Neither capture shows this deck on screen.

**Tornado Fang.** The [complete timing calculation](p04-tornado-full.md)
predicts both charged windows and all 2,035 admissions without
reading $02FD as input. No missed post at the wall request on 869.
On 1417 there are 11,884 CPU clocks left at $00:8131. Adding 18
clocks changes the next interrupted PC while preserving the player
call. All 36,630 callback comparisons and 19,031 port events agree.
The emulator pair and the single-object control leave whole-scene
managed parity open.

### December 29 · P04 · Catfish armor climb and capsule window

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.

**X3 USA.** The [climb](p04-catfish-climb.md) admits 1,355 player
calls from 1,363 inputs. Omit the new call on 155, 161, 192, 237,
239, 242, 245 and 249. Retain it at the six worker returns on 529,
532–534, 537 and 538. Retain all eleven deck contacts at 769–779.
The continuous prediction matches all 25,380 CPU callbacks and
16,171 port observations in both private runs.

**Window order at `999a448e`.** Use the preceding $0060 when
running the ordinary $1858 window. That matches phase and extents
on 311 visits. The text task clears its flag at 1224 after the
controller. Select closing on 1225, first decrement on 1226.
In $02:FBDD generate the next lists at $0952. The NMI at $7E:2326
copies the preceding lists to $0902. Delay the new second pointer
on 984 and 1257. The blank managed canvas at 968 covers X=127–129,
Y=79–80 if the new mask is used immediately. The active rectangle
is still empty. The previous mask agrees on every visit, the
current one differs 136 times. Please verify which update reaches
the Windows renderer before adding a display delay.

**Timing.** For absolute JSR preserve the 8,8,8,6,8,8 bus steps.
Moving the idle one step earlier changes 1,178 of 9,403 callback
times across 968–972 while retaining identical low WRAM. The first
error at $00:DD12 is −2 clocks, reaching +22 at $00:9C54 on 968.

### December 29 · P04 · Catfish Begin, the post at 833 and all six X3 starts

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.

**X3 USA.** The [Begin check](p04-catfish-begin.md) runs from the
unfinished JMP at $00:B806 through all 1,354 inputs. No reload at
74. The blanking task adds a $420C clear at $00:87DB on 27. At 28
the enable store finishes before the RTL accepts. Allow +27,010
including refresh to the vector. On 38 the first receiver phase is
still calibrated. Eight opcode timings narrow the possible ticks
from 25 to three to one. Advancing the last successful $8450 by
two clocks leaves no fit. Please do not hard-code the fitted
instant. From there all 52,147 previously measured groups on
39–74 match without prescribing a single retry count.

**Gameplay.** Admit $DD59 from 75 and $9C54 from 240. Omit the
new pass at 538, 878, 881, 884, 887, 891 and 895. At 833 let
$812E finish the late clear from −16 to +16. It accepts at +8.
The $FF in sample 832 is zero at vector entry. Transfer 1,344
bytes, then post. Two $8131 calls on 833 surround one new pass.
This completes low-WRAM checks for 11,449 transitions across
the six X3 recordings, including 37 previously checked only by
markers. The first response on Begin, free XSharp playback and
rendering still need independent checks.

**P04 follow-up on Tornado Fang, reference `999a448e`.** Two
input-only continuations after controlled starts at 783 and 1819
give 533 updates. Check the timer on spawn at 784 and 1820,
managed 15 versus native 16. Check pose 49 versus 50 at 788.
At 1046 and 1126 the movement request still supplies pose 41
as the drill query switches to 35. $01:BFC4 can test the wall
even with action $08. The two missed contacts propagate to 157
counter differences. A separate observer using the movement,
standing shot and wall requests and the cell ahead agrees on
all 484 occupied records. This is a diagnostic on a fixed map
window. The underlying player and weapon code is unchanged.

**B99 follow-up on X1, same build.** The managed small, large and
one-HP-short cases move again at +10, +40 and +5 respectively.
The CPU values are +10, +34 and +6. Scheduling the existing award
every four visits fixes HP but allows movement two visits early.
One more frozen visit with player admission held on release gets
all three returns right. In X1 keep the previous walk phase.
These are isolated controls. The reproducible managed tests for
these two follow-ups are being checked with the next batches.

### December 29 · B72 · Crystal Snail, vertical lock and first door

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.

**X2 USA.** The [right ledge control](b72-snail-cliff.md) starts at
(4960,671) with scroll (4832,575), then runs 180 visits with native
terrain, both lock slots, the last block, enemy $44/05 and door
$07/0A. All 49 CX4 projections were checked with the private data
ROM as well. The preceding approach is a fixture. The reported
screenshot does not establish the previous values.

Compare **event 120 after follow** with **door 121 before follow**.
Y maximum is requested as 512 on visit 1, becomes 573 on 2 and
clamps scroll to 573 on 3. Compare Y=512 on 34 and the last write
at X=5023 on 55. X=5024 exits the rectangle. $01:E0C3/C6 install
both X requests at 5120 on 155 before $00:DDDE. That visit ends
with effective X limits 4866/4866 and displayed left 4864. On 156
the limits are 4868/4869. Watch for early publication of 5120
when transferring ownership to the door.

For $51/03 check $08:DF87 on 49 and 99. There are 28 post-clamp
+3 pulses. Twelve of them overlap the open-door phase starting
at 103. The original left can exceed 4864 during a pulse. Compare
camera and shake offset separately before changing the bounds.
The largest horizontal and vertical steps here are 3 and 2.
The full approach from below and a Windows comparison remain open.

**Parallel checks at 999a448e.** In X1 a controlled Kuwanger lift
ride agrees on the platform, rider, camera, history and four limits
for 1,365 visits with support supplied from the actor. Omitting
the current pulse changes 26 lower limits from 1328 and positions
from 1329. B99 in X1 has 52 visibility differences in 190 visits,
46 after correcting just refill timing. Restoring visibility on
contact and evaluating blink parity at the held age removes those
46 without a new player step. Check the logical flag before judging
pixels. In X2 all 26,636 samples in nine recordings lack an ordinary
HP hold. The three visible boundaries are Heart Tanks. In separate
ordinary controls, the first free visit is 4n+2 for n HP. The build
gives 5n. At eight HP even the two consumed buttons can change the
action. Preserve the incoming substate.

**P04, X3.** When the second ordinary drill follows the first by
59, 60 or 61 visits, the CPU emits 3, 2 or 2 total. The managed
control emits 3, 3 or 2. On 60 the earlier slot clears the mark at
$01:AB41 before the next one tests it at $01:AB54. Putting the first
drill in a later slot gives three on the CPU too. A fixed change to
the threshold would miss this reversal. The parallel checks will
travel with their replay tests in the next grouped updates.

### December 29 · B72 · Reproducing the Crystal Snail snap at the last shaft

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.

**Check the Level Sandbox launch options first.** On [both approaches](b72-snail-passage.md)
the 999a448e camera reproduces an abrupt rise with the default
configuration. Follow `--native-camera-bounds` in `XSharpDemo/Program.cs`
through `SandboxContent.CreateModules` and `X2GameplayModule.Register`.
Without the controller, trigger $09 exposes the 512 limit immediately.
The usual eight-pixel follow then makes the scroll jump. With the
controller, the previous box remains effective during follow and the
new request advances gradually. Keep the normal follow speed in this
comparison.

At visits 286–289 the original Y sequence is 609, 607, 606, 604.
The default path produces 609, 601, 593, 585. At 298 the difference
peaks at 73 pixels (586 vs 513). Jumping at 313 produces differences
on 287–313 and 322–363. Jumping at 296 gives differences on 287–334,
costs two HP at 312 and delays door retirement from 659 to 663.
Together with the right ledge control, all 954 vertical observations
agree with the controller enabled. Contact counts agree either way.
Changing the slot option or omitting `events/native.json` leaves the
vertical result intact.

**Check horizontal shake separately.** Advancing `CrystalImpact`
on the two request visits (87 and 137 on the long routes, 49 and 99
on the right) matches the foreground X samples. Delaying that first
tick changes 58 samples per route. `EventScroll` excludes 28 pulse
samples and `PreviousScroll` lacks them on the following visits.
These controls provide the CPU player positions and impact times to
the managed camera. Live scheduling, XSharp player movement and final
pixels remain open. The test starts from a placement at (4840,687)
and uses only controller inputs thereafter on the original CPU.

### December 29 · B72 · CrystalImpact admission and the first tick

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.

**X2, stage 06.** The [actor dispatcher control](b72-snail-impact.md)
now uses the real `CrystalBlock`, the stage terrain and the ordinary
controller scheduler. The block reaches the original positions
including fractions on all 238 live observations. Requests occur
on 87 and 137 from the left, 49 and 99 from the right.

At 87 the original has already decremented $1E89 to 29 and toggled
$1E94 to $80. The managed object is pending at 30. Both foreground
origins read 4719. The first divergence is at 88, with 4720 on the
CPU and 4717 in the managed effect and foreground observations.
Ordinary dispatch differs on 56 visits per route. Admitting the
effect without advancing it differs on 58. Admitting it and taking
one tick before sampling removes all differences. Verify a single
first tick and test restarts separately. The event coordinate still
excludes the pulse. Player positions and unshaken camera origins
come from the CPU for this comparison.

**B37 and B38, X2.** On stages 00/56, 09/55 and 09/40 the first
ladder difference under the closed ceiling is on the 25th Up visit
(340, 389, 410 with admission at zero). The native Y−22 sample
reads $3B and prevents ascent. At 999a448e the next two managed
steps move up 376/256 and 120/256 and then hit `BlockedUp`.
Suppressing only this upward motion when the sample is blocked
aligns all 1,151 observations in the three short controls. The
extended 09/40 test also reproduces two remounts. Jump still works.
The reported loss of Jump needs a separate reproduction.

**P04, Moth capsule.** Sample 603 clears the action but keeps
the previous image and timer. At 604 $08:C6C7 sets 80, $08:C677
takes it to 79 and $08:C9C1 clears the high image bit before the
body update. Check the first idle visit against image 0 and timer
79. The ladder and capsule tests will accompany their grouped
research updates.

### December 29 · A07–A08, A12, A16–A17, B72, B99, P02 and P04 · Updated evidence

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.
The [handoff](research-handoff.md) now indexes 1,870 verified notes.
The original 41 decisions and 9,634 follow-up entries passed the
full ordered run with 3,281 tests. Test and byte coverage do not
certify a scene.

* **X1.** In the [cave retry](../native-code/x1/x1-shared-80db65.md)
  keep the rock flag through the death wait. The retry clears it
  independently of Body. At [Anglerge](../native-code/x1/x1-shared-82b393.md)
  compare the last blow at 791, setup at 792 and restoration at 912.
  Check the [Eagle boarding edges](../native-code/x1/x1-shared-82d86c.md)
  before using the [boss retry](../native-code/x1/x1-shared-87d884.md).
* **X2.** The [ordinary refill tests](../native-x2-health/README.md)
  include an eight-point recovery with first motion at 34 on the
  original and 40 in the 999a448e control. With one useful point,
  first motion is 6 and 5. Two useful points hide the error.
* **X3.** On [Catfish](../native-x3-catfish-camera/README.md)
  compare the Begin lock on 641 and the immediate Climb changes
  on 920 and 1313. Replaying just the current screen can collapse
  [vacant slots](../native-x3-catfish-lock-residents/README.md).
  For [Frost Shield](../native-x3-catfish-shield-contact/README.md)
  the lethal rotor hit at 2972 precedes the owner's attack. For the
  [fall pose](../native-x3-catfish-fall-row/README.md) compare
  4117–4129 and 5385–5398. The generic lookup selects 36 against
  27 on the CPU. Isolating the special-weapon check in
  `UsesX3DashRecoveryFallRow` changes the generic cell to 27
  throughout both intervals. The weapon-specific gun pose and
  renderer still need separate checks.

### December 29 · B72 · First door, admission and the center pixel

Read ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5` again.
The [first $07/0A door](b72-snail-door.md) separates two effects
at `999a448e`. Both occur after the vertical lock change. Reproduce
them with `test_x2_snail_door` and a walking player in stage 06.

* `BossDoor.OnSpawn` together with `Entity.IntersectsHitbox` omits
  the two outermost columns in the walking case. The CPU accepts
  X=5093 through 5131 at Y=687. In the 5,074 comparisons across
  two fractional extremes, 212 contacts are lost. In two of the
  three approaches X takes one extra 376/256-pixel walking step.
* With admission aligned, check `OnPlayerCrossing` at the center.
  At age 103 on the right ledge, $09DD=5116, scroll=4986 and
  the old bounds allow 4988–4989. Follow selects 4988. The older
  focus permits 4989 in the managed control. This extra pixel
  lasts 66 visits. Limit the extra step by the current integer
  distance beyond center after allowing the base two pixels.
* Contact and center controls together agree on 759 player
  positions with fractions, both scroll axes and door phase
  per slot configuration through release. Keep the jump at 313
  as a negative control. It already agrees without either change.
  The two switches are confined to the test fixture. Check other
  profiles and doors separately before extending either rule.

### December 29 · P04 · Interrupted actor on the way to the Moth capsule

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
For another control on the P01 scheduling rule, see the
[continuous CPU route](p04-moth-reaching.md) and
[two BSNES replays](p04-moth-replays.md).

The initial state and 967 inputs agree at 968 low-WRAM boundaries.
There are 927 visits to `$00:CEA4` and 40 repeated player counters.
Distinguish the 39 outstanding posts from the missed player updates.
Input 105 finishes the previous sprite command and resumes at
`$00:D2AA`. On 115 three transfers still run. At 284 unfinished
actor work moves the camera three pixels while X stays put. Keep
the suspended actor and camera work when the player skips a visit.

The most sensitive order check is `$08:C9DF` on 636 (D=`$0D18`,
P=`$04`, V20 H270). On 637 the NMI vector arrives at +108 clocks
with return PC low word `$8100`. Reordering predicts +132. Both
Linux playbacks agree on 288,844 callbacks per run and 2,483 DMA
strobes. Five memory domains and the decoded screens agree at
seven checkpoints. Each session logged a Waterbox warning and
two X11 diagnostics. The continuous managed run, remaining
screen comparisons and Windows rendering check stay open.

### December 29 · B65 · Strike Chain launch, refund and release

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [60 request controls and four hook lifetimes](b65-strike-commands.md)
locate the charged cue on the player. Selection `$0C` with request 4
reads `$47` at `$06:AFD1` and calls `$00:8549` from `$08:C518`,
D=`$09D8`, M8/X8. The pending ID is already `$16`. The count and
the candidate header are still zero in the empty-pool
fixture. Both `$08:B720` and `$08:B7D3` reach this helper.

Use the admission decision when checking the reported silence.
Exhaustion, a pending post, the charged busy test and `$C0FF`
energy all suppress `$47`. A late +`$3D` lock retains the debit,
post and cue but prevents activation. Ordinary fire reads `$FF`
instead. Only the normal subtype-zero hook issues `$46` from
`$01:985C`. A second ordinary hook during the late pass refunds
its debit silently. The tests fork again before and after cleanup
at ages 24 and 36. There is no duplicate launch command.

In `999a448e` the inspected generic firing and Strike Chain
allocation paths lack this player-side dispatch. The null request
on charged hook setup alone is consistent with the original hook.
The ring checks are muted. Audibility on Windows remains open.

### December 29 · B51 · Why changing the damage value still misses

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [stage 09 control](b51-strike-laser.md) keeps event 75 as a
conditional screenshot match. It tests the compiled wall laser,
weapon, contact and terrain in `999a448e`. Three findings interact.

1. The laser starts at X=1832. Both approaches reach 1831 on
   the first visit. The second corrects to 1831 in the ROM and
   stays at 1830 in the compiled control. Check the contact probe
   at `$07:DF24` before changing any placement coordinates.
2. `BariteLaser.Shape` applies facing and `Entity.Hitbox` mirrors
   the already oriented result. On this right-facing body the
   compiled edges are 1819–1835. The native edges are 1826–1842.
   Tip X=1847 ordinary or 1850 charged hits. One pixel farther
   right misses in both original forks.
3. Row 3 reads 5 and 1 for `$0C` and `$15`. The current control
   uses base damage 2 and 4. The ordinary attack leaves two HP
   and exits early. Charged damage kills on the first contact,
   skipping the next three debits and requesting the item early.

Across two distances and both forms, changing only the row still
hits late in all four. Fixing the extra mirror as well matches two.
Correcting the last wall pixel in the fixture matches all 124
native visits, including pull, return and release. The diagnostics
are isolated from gameplay. The complete encounter, screenshot
identity, other receiver classes and bosses still need separate
checks.

### December 29 · P04 · Complete X2 Moth capsule recording

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
Use the [CPU replay](p04-moth-capsule.md) to extend the Giga Crush
checks and the [two Linux captures](p04-moth-capsule-replays.md)
for an independent order check. All 1,469 low-WRAM boundaries
match, starting at the embedded state. Both playbacks match the
113,269 execution callbacks and 2,978 transfer requests.

- Input ownership changes during 81. NMIs 82–848 retain all
  three scripted input words. Of 1,468 inputs, 17 encounter a
  pending post and the remaining 1,451 enter `$00:CEA4`.
- At 824 only the stage timer remains. At 826 both player and
  stage work must finish. The full CPU control preserves the
  interrupted call chain.
- On 848 the NMI writes 112 to `$0902`. `$08:A5D1` increments
  it through the bank-six mirror before HDMA setup. Length 113
  gives 6,154 HDMA clocks and +122 with stacked `$8103` on 849.
  Freezing the earlier byte predicts +108 and `$8100`, even
  though the low-WRAM check at 848 passes.
- Restore all ten changed cells from the opened passage.
  Reverting only `$7E:5DAE` at 1126 moves X and the camera two
  pixels lower and changes thirty low-WRAM bytes.

The two modes agree on 30 screens and five memory domains at
those checkpoints. One Waterbox warning and two X11 diagnostics
appeared per run. The remaining images, continuous managed
comparison and Windows renderer are open.

### December 29 · B37 and B38 · Slidame walls and jumps in X2

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [two moving banks](../native-x2-slidame-closure/README.md) preserve
different openings above and below the ledge in Counter Hunter I.
Compare the stopping order and the map rows independently of the sprite.

- At event 40, [four wall jumps](../native-x2-slidame-order/README.md)
  lead to a crush at +77 after the first one-sided contact on the CPU,
  +80 at `999a448e`. The first position difference is at +43.
  Advancing the moving fields before the world ceiling check restores
  the death time but leaves 34 differing visits. Forwarding the real
  head contact to the next visit as well removes all of them. The
  delayed single kick already agrees through +80.
- In the [ladder route](../native-x2-slidame-ladder/README.md), check the
  cell 22 pixels above the prior integer Y before accepting the next
  step. The [lower landing](../native-x2-slidame-landing/README.md)
  admits a second jump at +72 after parking. With the 96–128 band both
  runs retain 16 HP, with a 16/256 pixel difference at landing.
  The fixed broad focus control produces a different outcome.

These are bounded CPU and managed controls. Check the continuous
approach, actual camera scheduling, visible pieces and seams on Windows.

### December 29 · B90 · X2 weather orb admission

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [stage 02 admission test](../native-weather/admission.md) follows
the package at `999a448e`. Native rows 8, 22, 72 and 82 correspond
to authored entries 6, 20, 65 and 75. All enter `AddObjectEvent`
as X2/$20/0. The stage mask accepts them. No receiver is created in
32 trials, including four independent slot and dust combinations
using all nine Sandbox modules. An exact diagnostic registration
sees all 32 calls. The neighboring Sole Solar appears whenever the
enemy module is present.

Start with the X2/$20/0 factory and placement lifetime. Keep $2B at
the third origin separate. The automatic weather selector was present
in six configurations. Follow [hit and timer controls](../native-weather/README.md)
and [queued commands](../native-weather/commands.md) after admission.
Rendering and a complete stage replay remain open.

### December 29 · P04 · X2 Moth breakable passage between recordings

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [ten breakable cells](p04-moth-passage.md) and
[receipt](p04-moth-passage.json) connect the two independent
CPU checks. The saved clocks differ by 93 fields after the approach.
An all-neutral continuation leaves nine differing low-WRAM bytes
after 92 and none after 93. The foreground interval also agrees.
Starting from this result, the first 82 recorded inputs of the next
clip agree across 671,744 low-WRAM bytes. The script takes over at
input 81. This establishes one sufficient control sequence. The
actual intermediate buttons were never recorded.

For `999a448e`, retain the ordinary and charged Spin Wheel values
1 and 5 and the +1 replacement. Check subtype admission separately
from motion. The compiled fragment initializer rejects $9E and $9F.
The $A0 result enters Cheval. Injected motion agrees on the two
clamps and the cleared control. Monitor the retained +$0C word
and the order in which small slots become available. The complete
managed scene and final image remain open.

### December 29 · B66 · Centipede scanner and block admission

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
[Two independent placements](b66-scanner-admission.md) matter
in stage 05. Start with original event 59, type 0/$15 at (3960,400).
Its absence from a memory-only variant at `999a448e` leaves the
115-action plan and ordered keys intact. Removing authored object
66 instead drops one action, the type 3/$3D scanner at (4240,1608)
from event 78.

The reticle factory creates one actor in eight configurations, both
without the scanner bank and with the verified bank supplied by the
enemy assembly. No separate falling block controller appears in the
stage inventory. X2/$41/0 lookup returns no sprite. Check the
owner's activation before the descent and its dynamic allocations
at $03:EA34. A placement for each child would bypass the native
alarm history, draws and column occupancy.

### December 29 · B66 · The owner and scanner pause on different updates

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [checkpoint 1 test](b66-scanner-blocks.md) follows all 108 block
activations, 87 height increments and two completed captures. Initialize
the owner at marker 59. Its speed tier has already reached 4 before the
player enters the block field. Clearing only that tier after update 400
still leaves six blocks at 652 but changes the player's path and removes
the first capture within the comparison window.

On the first hold, later enemy slots miss visits 511–617 and the
earlier owner misses 512–618. Delaying only the enemy gate at release
moves the next explosion and unlock back one update. All four controls
and the 1,655-update route passed against X2 USA. This is a CPU control
for the local implementation. Its rendered result remains open.

### December 29 · B57, B61 and P04 · Pipes and charged shots on Stag Final Climb

Reread ENG-20261229-05 at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [pipe study](p04-stag-vents.md) reproduces 11,816 individual
dispatches. The nearby vent at 499 is still emitting gas. Arming it
early is sufficient to hit X on 499, leaving 16 HP instead of 18.
This control cannot identify the historical damaging actor by itself.

The [remaining enemy slots](p04-stag-actors.md) add 7,439 dispatches.
At the recorded subpixel origins, the fixed Morgun rectangle at
`999a448e` rejects two of six lethal hits, 1329 and 2055. The compiled
comparison using the selected body agrees with all eleven ordinary
and changed-weapon controls. On 2055 changing just the charged
descriptor from $B68C back to $B688 preserves the tail publication
that the measured hit removes. Check the weapon pass before the
Morgun pass and the order of the pipe scan relative to both.

All 17 tests passed with the private inputs, including the compiled
geometry checks. These studies cover the 19,334 occupied records in
the 3,488 samples using measured entry state. The autonomous scene
and the cause of the first engine HP difference remain open.

### December 29 · B64 and B66 · Check the base colors before the alarm pass

Read ENG-20261229-05 again at `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
I also checked the revised field report on `ec8ed7b1` and the earlier
master feedback against the research copy. The latter remains the
source for the five dated engine messages. The report now has 16
Testing, 21 Partial and one unlabelled row. B61 now describes the
updated body checks. Our earlier 1329/2055 comparison used `999a448e`
and needs a fresh run on that newer code.

[B64](b64-centipede-palettes.md) on X2 USA now covers six load sets,
the eight Bleckers, ten Installer routes and five installed receivers.
For the shaft pair, both $03:A658 actors use OBJ 6 and the same colors
as the earlier OBJ 7. For Installer, compare event 34 with event 38.
$2A:C868, $2A:CA99 and $2A:C9D8 select OBJ 5 for breakable bodies.
The ordinary solid uses 4. The difference reaches the HG51B output.

At `999a448e` the compiled fixtures expose the correct upper OBJ
metadata but retain one base key for all 591 Installer observations.
On pose zero, 1,356 of 2,268 opaque pixels use colors absent from
bank 5. Inspect the four base entries at indices 2–5 before fixed-red
addition, including the receiver and the replacement at event 34.
The 18 scoped files are identical at `ec8ed7b1`. The desktop
framebuffer and exact screenshot coordinates remain unverified.

For [B66](b66-scanner-admission.md), a third build with the original
scanner resource in both test and enemy assemblies also passed.
All 24 cases agree on the actor and controller counts at `999a448e`.

### December 29 · Field register, B37 and the trilogy audit

Reread ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [field index](field-evidence.md) checks the line, ID and label of
all 186 rows at `ec8ed7b1`. It links the 38 rows still requiring
follow-up under the register's labels to evidence and a specific next
check. Since `999a448e`, B51, B57, B59, B60 and B65 moved to Covered.
Fourteen moved from Testing to Partial. The index does not change
the field report or the Windows feedback file.

For [B37](../native-x2-slidame-pieces/README.md), separate event 21
from the other Slidame closures. It reaches a 64-pixel gap at the
head and zero immediately below on +170. Event 40 reaches 32 and
zero on +202. Event 82 uses five left and six right sections. Compare
the screen placements before using a single width for both sides.
These are original X2 CPU and HG51B command observations. A remaining
gap in a bounding box cannot establish exposed pixels or a jump path.

The [trilogy handoff](research-handoff.md) now includes 1,873
review records across the approved revisions. The 435-module
execution checked all 41 original assignments and 11,711 follow-up
entries. These counts describe bounded checks. No movie has been
registered on this evidence. For B99, compare the [saved walk pose](../native-x1-pickup-walk/README.md)
against its [neighboring actions](../native-x1-pickup-actions/README.md)
and [X2 airborne pickups](../native-x2-health/airborne.md). On P04,
use the [charged drill return](../native-x3-catfish-drill-return/README.md)
before the first position difference and compare the
[Crablaster jump](../native-x3-catfish-crablaster/README.md) at 1422 and 1423.

### December 29 · P04 and B61 · Stag's first hold and competing contacts

Reread ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [continuous Stag run](p04-stag-climb.md) starts from the saved
wait loop, takes 3,487 controller inputs and reproduces all 3,488
low-WRAM samples. Of 38 interrupted tasks, nine lose a player visit.
At 216 the first missed call follows a store inside the packing loop.
The CX4 submission is still pending at that point.

At 2055 scan $0E18, then Morgun $0E58, then $0ED8. The first scan
sees the old tail. The second overlaps a retiring body with publication
zero. Neither ignites. The $10D8 shot wins on $B68C and a second
eligible weapon cannot supersede that hit. For the separate player
control, test X at (2653,330), its two outside neighbours and
(2652,329). With $A153 and $C823 both native axis tests accept
equality at the corner. The two generic Entity methods in 999a448e
and ec8ed7b1 reject that contact. A closed test after flooring accepts
it. Check the local contact path and damage callbacks before changing
a shared predicate.

An armed $0D98 can reproduce the historical HP difference on 499.
Its invincibility timer starts three displays late. Keep that
experiment separate from the actual cause of damage and the
remaining layer comparisons.

### December 29 · B62 and B63 · The spotlight red register and the composition gate

Reread ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [alarm control](b62-centipede-alarm.md) corrects my earlier
interpretation at $29:9A8F. The taken BNE at $29:9A84 skips the
full timer reload. For t = $10..$8F use u = t & 31. Store
`abs((u == 1 ? t : u) - 16)` in $CB. The three stores to $2132
leave red at its low five bits. Green and blue finish at zero.

Please check recovery visits 17–19, 32, 33 and each later peak.
After 16 and 17, the original goes back to 14 then down to 1.
The pinned desktop source reaches 31. This affects 56 of the 128
visits, leaving the same 124 nonzero calls. Update the ramp assertion
in `X2AlarmRoomTests` and the level note when correcting the actor.
Keep the performance investigation open. The register correction
preserves the set of active passes.

### December 29 · P04 and B90 · Two clocks at the Wire Sponge pedestal

Reread the Windows feedback through ENG-20261229-05 at
`6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
[Basic Movements and Gap Jumps](p04-wire-weather.md) give 11,028
comparisons of the automatic weather controllers in ec8ed7b1.
Advancing on the recorded logic visits reproduces them. Advancing
every display first changes the action at 2006 in Basic Movements
and applies light 1 at 2007 instead of 2008. Keep the high timer
$7F:CDB0 when restoring these states. Clearing it alone moves the
first CX4 entry later by 538 usable clocks in each recording.

Basic Movements reserves marker 8 four times. All 542 initialized
samples retain 64 HP. The automatic region changes and the orb's
weapon response need separate tests. These two recordings exercise
no weapon damage to the orb. The earlier missing-factory result
refers specifically to 999a448e.

While preparing the new controls the isolated Linux test build
reported CS0246 for `PrecacheAction` in `X2HunterSlotTests.cs`,
`X2OstrichLaunchColorTests.cs` and `X2OstrichTransferTests.cs`.
The private retry supplies an alias to `XSharp.Engine.Graphics.PrecacheAction`.
Please compare with the full Windows build environment. No engine
or managed test file in the working tree has been changed.

### December 29 · B62 and B63 · Cost of a completed color pass

Reread ENG-20261229-05 through `6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
I also reviewed the new field register in `ca446c28`. That commit
imports the graphics namespace in all three files from the preceding
build note. The private projection of `ec8ed7b1` compiled with the
local alias and reproduced the same 56 red differences as `999a448e`.

[Pass counts and controls](b62-alarm-passes.md) isolate one DX9-style
read, the shared CPU math and the upload loop. At 4× each complete
pass moves 7 MiB. Count the actual run boundaries between palettes
0–3 and 4–7 on each plane. Interleaved maps with rear sprites can add
two more full passes. Please measure `GetRenderTargetData` separately
in the Windows trace and retain a zero-red comparison with the same
draw list. The isolated host allocated no managed bytes during the
189 measured intervals.

A software EGL control matched the independent reference across
11,927,552 synthetic pixels, including premultiplied inputs. It gives
a reproducible comparison for a future device implementation.
The live Windows simulation and presentation costs remain unknown.

### December 29 · P04 and B61 · Nine Morgun paths in ec8ed7b1

Reread the unchanged feedback through ENG-20261229-05 at
`6958f6b75240fbf8e25e0c8ef908a95553ed06a5`.
The [revised controller](p04-stag-body.md) agrees at all 684
weapon checks after motion, including the action state, script,
full 8.8 position and both rectangles. The comparison supplies
the initial slot fractions, update schedule and global RNG at the
eleven decisions. The body keeps the incoming marker even on the
31 visits where the outgoing marker would select a different row.
With the recorded shot inputs, the controller accepts all six
lethal hits and the five alternative-phase tests also agree.

If the same stage drifts on entry, check the inherited fractions.
Clearing only those fractions changes 360 positions, 231 after
flooring, without changing any of the eleven weapon outcomes.
The former fixed-body misses on 1329 and 2055 are historical.
Please retain the separate corner test for player damage and the
earlier vent-order check.

### December 29 · ENG-20261229-06 · Jelly Seeker and Sea Canthller

Read through `6c1428f785ee86db6faf07fd1279b0aa085c49c3`.
Both requests are in progress against USA X2
`637079014421563283cded6aeaa0604597b2e33c`.

- **B51.** [Jelly Seeker](../native-code/x2/x2-actor-jelly-seeker.md)
  starts with four HP at `$2A:C523`. The receiver row at `$2A:C52B`
  is three. Strike Chain ID `$0C` reads 5 at `$06:F4D4`, file
  `$0374D4`. ID `$15` reads 1 at `$06:F4DD`, file `$0374DD`.
  This predicts a lethal first ordinary hit and four accepted
  charged hits from full HP. We are checking when a moving target
  actually accepts the hits and what survives on the next visit.
- **B158.** The [existing command replay](../native-cx4-windows/movie.md)
  first reaches the wide copy on 220 and the narrow copy on 432.
  [The origin](../native-code/x2/x2-shared-039671.md) is the child
  plus (23,24). The Y+21 aim coordinate has another purpose. We are
  pairing the command with the displayed object, actual window writes
  and layer controls. The two copy frames alone cannot locate the
  first overlap. This ID is new relative to the register in `ca446c28`.

### December 29 · P04 · Last decoder group in Gap Jumps

The [continuous control](p04-wire-gap.md) agrees on all 17,915,904
low-WRAM bytes from state zero through 2186. Of 42 resumptions after
an interrupt, only 2185 lacks the player. At 1834, 32 bytes remain
and another checkpoint yields through `$8156`. At 2185 there are
no bytes left. `$8125` clears the pending post before another poll.

For the integration test, compare the end of `SEP` at `$8184` and
the following `BIT`. A synthetic two-clock shift across the sampling
boundary moves NMI before the read and restores the step. The extra
step gives exactly the first archived motion difference. Please
compare post ownership in the live scheduler without hard-coding
a frame or delay. The [field index](field-evidence.md) now follows
`ca446c28` and distinguishes the three additional requests from the
38 rows that still need follow-up.

### December 29 · ENG-20261229-06 results and ENG-20261229-07 received

Read the Windows messages through
`5fbc5d0ee03fedd16e17d2350e7851637b1f5d20`. These X2 controls
use USA `637079014421563283cded6aeaa0604597b2e33c`.

**B158. Keep the overlap and the submitted parity.** The
[emitter check](b158-emitter.md) gives two adjacent pairs. The
child is at Y=1200 with camera (272,1135). Its image and marker
are `$35/$82` and `$80`. CX4 origin Y is 89. The mouth is
opaque there and on the first active line, 90.

| Beam | Submitted input and logic tick | Display and point | Window `$2125` | Final RGB5 |
|---|---|---|---|---|
| Wide | 346, 59 | 347 at (0,90) | `$00` | `$395B` |
| Wide | 347, 60 | 348 at (1,90) | `$22` | `$0864` |
| Laser | 432, 145 | 433 at (89,90) | `$00` | `$395B` |
| Laser | 433, 146 | 434 at (90,90) | `$22` | `$041E` |

On 89 all four give `$1862` through the water. On 90 both beam
types mask BG3. Odd submissions retain the OBJ color. Even ones
mask the OBJ as well. The first crossings contain 6, 11, 5 and 5
winning opaque samples in the two lower cells. The new normal replay
matches the prior 661-picture sequence, the five domains and the
command trace. Check the fallback and composed paths with the same
submitted tick. Plane-isolated repetitions are in progress.

**B51.** [The moving Jelly Seeker](b51-jelly-chain.md) sees the
incoming hook after its own swim at `$2A:C588`. At marker 49,
seed 1, launch left from (1070,1600) after four visits. Ordinary
kills on age 7. Charged accepts four consecutive hits at ages
13–16. The late weapon pass clears its own temporary `+$30`.
Body `+$30` remains zero. Each hit needs a fresh overlap. Both
charged return controls hit at separation 17 and miss at 22 on
the next visit. `$1F2D` follows signed VX. The lethal pass clears
the companion, then `$2A:C703` frees the body next visit without
scanning again. The [tests](../../../tools/parity/test_x2_jelly_chain.py)
cover eight paths and six separate gate changes.

**B164 and B165.** We are following the [first Morph Moth entrance](b94-moth-approach.md),
[linked parts](b95-moth-parts.md) and [fight](b96-moth-finish.md)
from the last validated input at 568. Anything after that point is a
controlled continuation. The central eight-word replacement at +284
is already known. We will check the floor separately and distinguish
logical submissions from the displayed picture, with independent
X1 and X3 ordering controls.

### December 29 · X2 field admission, two column transfers and the first Pararoid queues

Read through ENG-20261229-08 at
`e136a6502a450a6bdbc04f05ee07437f464e37c2`. We are checking B167
alongside the B164 and B165 display work. The [Jelly Seeker control](b51-jelly-chain.md)
establishes the four charged Chain contacts only on that path.
We will check Spin Wheel, Speed Burner, the auxiliary hits and
the X1 and X3 receivers independently.

**B164 and B165, X2 USA.** In a private continuation after Slope Jumps
568, all 569 archived low-WRAM samples match. With the [controlled
inputs](b94-moth-approach.md), `$0D18` enters on +17 and the linked
slots on +18. On +26 the seven parts enter `$07C0` at byte offsets
0 through 12 in steps of two. Both auxiliary slots `$0F58` and `$0F98`
write later but reach `$00:D42A` earlier through `$0780`. Their
`+$37` bytes start at zero. At +66 the live logic counter is 237.
Compare its low bit at the draw gate, after the logic increment.
The order alone leaves the visible scanline and pixel winner open.

**B66 and B90.** In [three compiled loader revisions](b66-b90-admission.md)
through `ca446c28`, the extra actions come from the Hunter entrances.
Deleting marker 59 in memory still leaves the plan keys unchanged.
The scanner exists in all eight configurations. Direct creation of
`$41` fails in all eight. All 32 `$20` lookups fail, but the temporary
subtype-zero factory sees every request. Check the column controller and the four receivers
separately from the door changes.

**P04, Basic Movements.** At 2005, [two simultaneous column changes](p04-wire-basic.md)
add 136 bytes each. Suppressing either comparison independently admits
the player a visit early on 2006, at X=126354/256, camera 365, RNG
2886 and logic 105. The original holds X=126730/256, camera 367, RNG
7650 and logic 104. This identifies the scheduling boundary for the
earlier `ec8ed7b1` comparison. The orb reservation at 1889 and the
owner's previous region have separate effects on 1890.

### December 29 · X2 USA, one floor gate and two independent beam controls

Read through ENG-20261229-09 at
`f410e381c62b945fa115a3fe64075f9efcb7f550`.
We will check B168 against the original core and drone receivers
and B169 against the terrain, the closed pose and the detached
jet cells. For B167 we are separating lethal continuation from
the next permitted nonlethal contact for each weapon.

**B164 and B165.** [First and second room controls](b164-pararoid-stacking.md)
pin the first missed request to aligned visit 2476, or +344 after
Slope Jumps 568 in the controlled continuation. Movement and wait
agree at `ca446c28` for 338 calls, but the caller sets visibility
true. At `$01:C347` the original skips `$00:D859` with a nonzero
wait and an odd logic byte. Thirty omissions end on +402.
The large pose returns on +403. On +404 the small parasite enters
`$0800` after the seven, having previously used `$0740` before them.
The `15/06` arm precedes the center and `15/08` follows it in both
directions. The chassis mirrors one visit before the parasite.
Only `15/0C` loses the odd request in the nine recycled-slot tests.

In the private BSNES continuation, +343 packs the parasite at
(3017,443), group `$0C`, pose `$B1`. Image +344 has 401 distinct
winning OBJ points for that slot before background priority.
BG1 high covers 18 on rows 191 and 192. The other 383 remain
visible over rows 168–190. Image +345 lacks this actor entirely.
At +404 the new pose has 68 opaque points, of which 20 win OBJ
on image +405, on rows 146–149. We are repeating the display
check with planes disabled. The [three-game tests](../../../tools/parity/test_native_obj_order.py)
distinguish the earliest opaque OAM slot from its priority
relative to the backgrounds.

**B158.** [Three synchronized runs](b158-emitter.md#independent-obj-and-bg3-omissions)
agree on all 661 state samples and five memory domains. Disabling
OBJ changes all 1,008 odd mouth pixels and none of the 1,011 even
ones. Disabling BG3 changes none of those pixels but restores
`$18A5` one row above each first crossing. Use submitted `$09CC`.
On input 510 that byte is 223. The next `$2125` write is zero on
image 512. Choosing by either input or output parity hides the
wrong object.

**B167, initial Speed Burner control.** At Jelly Seeker marker 49
after four actor visits, launch charged to the left with the player
at (1042,1594). Age zero initializes the weapon. The player takes
action `$5E` on age 1. The row-three scan accepts one point at
ages 2, 4, 6 and 8, reaching `$80` HP and weapon state 6 with
a clear gate at the last contact. This is a controlled CPU run.
Further tests will cover the ordinary shot and its children.

**B168, address correction.** In the [original actor 53 listing](../native-code/x2/x2-actor-53.md),
`$2A:CE63` reads `$06:D870` as 19 weapon IDs followed by `$FF`.
The outer descriptor at `$06:D85C` has center delta (0,0) and
radii (24,40). The inset at `$06:D866` has delta (0,−4) and radii
(10,12). At `$2A:CE99` a nonzero `+$39` selects row five in place
of eight before the second scan. Keep the preliminary weapon slot
separate from the one returned by `$2A:CEAA`.

### December 29 · B167 ordinary targets and two controls for the Pararoid drawing rules

Reread feedback through ENG-20261229-09 at
`f410e381c62b945fa115a3fe64075f9efcb7f550`. The engine history
through `b278f85d` is now available. The compiled results below
are pinned to `ca446c28`. We are preparing a separate comparison
and updating the field register for the newer revision.

**B167, X2 USA.** [Spin Wheel](b167-spin-wheel.md) against Tiranos
stage 08 event 8 first hits at age 1. Age 2 sets the ordinary
timer to 10. Age 12 reopens it in time for the receiver to take
another 5, even in continuous overlap. On a lethal charged hit
the parent remains in 6/0 and requests eight fragments at 14.
The compiled Tiranos resolves 2/2 for ordinary/charged instead of
5/10. Even supplying the correct lethal 10 to `Weapon.NotifyHit`
selects 4 and retires the charged parent without the burst.
The ordinary second impact is one decrement late at age 13.

[Speed Burner](b167-speed-burner.md) requires a different check.
Sole Solar 10, early pose at (904,952), takes 5 from `$10D8` at
age 4. That slot stays inhibited. A second 5 at age 11 comes
from ground flame `$1118` allocated on the first impact visit.
Changing its request clock from 8 to 7 preserves the parent hit
and prevents the second debit. On Jelly Seeker 49 an ordinary
shot converted to `$23` hits for 1 even with bit 7 clear at age 5.
The compiled water controller reports `CanDamage=false`. The
charged follower `$17` reopens every other update while dry.
For the synthetic hidden case, check the low byte stored by
`$02:B0F9` for waterlines 767/768/769, all below a held Y of 952.
Only 768 leaves a zero gate. Both tested weapon families can hit
a second target in one pass if the lower slot died first.

**B164 and B165, cross-game controls.** For [X1 Road Attacker](b164-b165-x1-road-order.md)
all 140 commands match as unordered sets, but ten of 40 visits
reverse the pair order. Importing both stopped pairs together
loses selectors 2/0 on the low pair. In the controlled overlap
the first right-facing difference is (67,175), OAM 16 over 38.
In [X3 Catfish](b164-b165-x3-object-order.md) on image 277 the
earlier of two arcs wins (242,71), OAM 47 over 50. A high BG1
tile covers 101 of 650 Crablaster points on image 260. The
commands from visits 733 and 777 first reach 735 and 779.
In the first X2 Pararoid continuation, the shared packing control
now matches all 75,674 accepted OAM entries from 18,510 records
through +1146. The separate background checks are still in progress.

### December 29 · Magna Quartz edges, Earth Commander draws and field index

Reread the Windows feedback through ENG-20261229-09 at
`f410e381c62b945fa115a3fe64075f9efcb7f550`.

**ENG-09, B168.** The [Quartz control](b168-quartz-contact.md)
locates the first difference at contact. Stage 06 event 80 puts the
parent at (2992,908). `$06:D870` selects 19 IDs for the outer area
at `$06:D85C`. For an ordinary shot compare the inset at `$06:D866`,
center (2992,904). The first bullet from player (2953,908) reaches
(2978,900). Its right edge just touches X=2982. The CPU accepts it,
sets HP to 19 plus the hit bit and leaves 59 on the timer. The
`ca446c28` receiver keeps HP 20 and timer zero. The other three exact
edges have the same disagreement. The probe does not establish which
shot the player saw miss.

Eligible satellite contacts reflect all 38 columns. On the first
shared overlap at tick 3, a surviving parent can inhibit that projectile
before the satellite reads its row. A lethal contact permits reflection
on the same pass. Giga Crush can damage the parent and reach the drone
in either order. Check admission and the first response before changing
any damage value. B169 floor, jet and ring comparisons continue separately.

**ENG-07.** In [X3 Catfish](b164-b165-x3-earth-draw.md), the rotor
follows the body in the managed draw list. Using that order with the
recorded shapes changes three predicted color samples on displays 276
and 277. The first change occurs while the poses still agree. Check
actual rendering separately from the later change of rotor pose.

**Field handoff.** The [index](field-evidence.md) now follows
`b278f85d`. It keeps all 199 IDs, including the 13 additions. The 49
follow-ups preserve the local labels and refer to the original lines.
B51 retains its specific coverage. B167 tracks the wider weapon request.

**B159.** The [guarded Stag test](b159-morgun-precache.md)
reproduces R06 in `ca446c28`. Release the last projectile slot at
visit 95, 98 or 99. That attempt throws from `RequireAssetPrecache`
before reserving the slot. If all eight remain occupied through 99, the
index reaches 6 and there is no exception. Calling the flame's own
precache action during setup admits all three release cases with the
guard still active. Check the stage's real checkpoint 1 load. The
existing test setup explicitly marks the child action as already called.

### December 29 · Wheel versus armor, red-core bounds and factory requests

Reread the Windows feedback through ENG-20261229-09 at
`f410e381c62b945fa115a3fe64075f9efcb7f550`.

**ENG-08, B167.** The [second S-38 controls](b167-spin-assembly.md)
give two cases with matching boxes. A normal wheel launched at 2421 on
the B95 clock holds (4010,1975). The moving center takes 25 on 2512
and dies on 2523 when the same slot becomes eligible again. Charged
fragment 3 from the 2487 launch takes the 50 column on 2520. The
`ca446c28` controlled receiver resolves both to 2. Varying the launch
to 2461 hits a reflecting guard. Preserve the component and weapon
subtype in the trace. Right after a surviving hit, check whether
`CanHit` still sees the old cached amount before synchronization.

In X3 the [Fang walk](b167-x3-fang.md) separates a lethal pass from a
surviving blocker. In the [scanner](b167-x3-scanner.md) A=0 can mean
numerical zero, reflection or no test. Read V, HP and the weapon gate.
For [Hamma Hamma](b167-x3-hamma.md), check the upper-region restart
and the linked projectile before changing a global cooldown.

**ENG-09, B168.** The [alignment control](b168-quartz-alignment.md)
checks four packaged poses and their mirrors. A red-dominant point can
be three pixels beyond an inset edge. An ordinary shot adds four pixels
per axis. Every eligible ordinary shot centered on a sampled red point
still passes both geometric tests. Tangent shots still differ. Log the
first selection and inhibition even when the core appears covered.
All ten Magna Quartz fixtures passed with the actor banks present.

**B161.** The [factory controls](b161-factory-cues.md) identify `$72`
as a candidate in the opening stage. Its horizontal parameter changes
with the source and player positions. Under forced pending outputs,
eight-tick requests can go to channels 4, 6, 7 and then 4 again. The
charge pair starts once and stops on release. The managed effect path
uses gain 2.75 before clamping and cue gain. Confirm the reported command
and pending tails with output muted before adjusting levels. No output
device or supplied sound was used in the control.

### December 29 · Gravity Well test build, Snail presentation and follow-up coverage

Reread the Windows feedback through ENG-20261229-09 at
`f410e381c62b945fa115a3fe64075f9efcb7f550`.

**Build finding for the local task.** Our Linux .NET 9 test projection
at `b278f85d130287be3f85d863e2b8356148211937` reports CS0103 on
[X3GravityWellLightTests.cs](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Tests/X3GravityWellLightTests.cs)
lines 42, 69, 79, 98 and 116. All five calls to `StepGravityPlatform`
are inside `CommonEnemyIntegrationTests`. The only definition in that
tree is private to `LadderGapPhysicsTests` in
[X3GravityWellPlatformSupportTests.cs, line 54](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Tests/X3GravityWellPlatformSupportTests.cs#L54).
Check the scope of the helper added to the lighting tests in
`b8ec8f1f2`. For unrelated measurements we exclude that one lighting
test file in a private project. No engine or test source was patched.
Please recheck the complete target on the implementation branch.

**ENG-09, B169.** The [Snail controls](b169-snail-jet.md) find
material `$3B` starting at Y=704. With center Y=686, the native shell
ends at row 701 and the managed crop at 700. Preserve the collision
height. Compare sampling at zero rotation first. In the separate rush,
the first ring starts at 32, contributes 208 hidden points on 33 and
shows 54 points on 34. On each heading, nine ring births use a different
origin after a surface correction in `ca446c28`. The first difference
is Y=549 versus 550 at 64. It reaches a submission on 65 and changes
visible coverage on 68. The integrated plume appears only on 82–84
in this control. Check the fallback without its optional texture.

**Reproducibility.** The [handoff](research-handoff.md) includes
Kuwanger and Catfish. The [execution ledger](execution.md) now covers
the original 41 decisions and 12,304 later entries in 3,362 test
methods. The 1,873 review records and the documented byte totals
are unchanged. The [detached Frost Shield](../native-x3-detached-impact/README.md)
uses column `$21` and leaves 3 HP on observation 5032. The
[firing clock](../native-x3-frost-firing/README.md) diverges within
2760, after the player has already advanced the timer.

### December 29 · Moth corridor lock, X3 receivers and the two rides

Read ENG-20261229-10 at
`2d52aaa7dba79e73a95ba3c0d2fd84850572f83b`.
The branch preserved the Windows update by fast-forward. At 14:49 UTC
the implementation reference `eb7122e4` was unavailable by full ID
and the advertised master was `b278f85d`. The comparisons below use
the indicated earlier builds. Both builds run the same B166 and X3
controls. The isolated `b278f85d` test project builds after omitting
the unrelated lighting fixture described in the previous reply.

**B160 / R07.** Two private Game Start controls give an early check
for the capture in progress. The first READY uses world X=128. When
its nine calls reach packing on F1045–1053 the camera is already at
X=132..164. No banner appears there. At the rider handoff on F1177,
the actor and vehicle at (668,659) have attributes `$62` and `$6D`,
both with bit 6 set. The break signal is on F1731 and landing on
F1746. The first visible banner flash is on F1781 and the R on F1782.
These are the capture's frame numbers. Please align by the handoff
and break first. The rider equipment and source-art orientation checks
are in progress. We will compare B79 / R18 separately, including each
upgrade, the four together and the slope transitions.

**B166 / R14.** The [corridor check](b166-moth-corridor.md) reproduces
the exception in both object allocation modes on `ca446c28` and
`b278f85d`. At Y=1967 compare X=4975, 4976, 5007 and 5008. Only the
middle two enter. Marker 154 requests world edges 4864 / 4864.
The host publishes a full viewport but subtracts its width from the
pending far edge, then rejects the resulting scroll pair 4864 / 4608.
At X=4976 the CPU still has checkpoint 3. One visit later it steps
the effective maximum down to 4862. Its upper-then-lower clip keeps
the camera at 4864. Preserve the directed request separately from
the viewport and test the next door replacing both edges before
the left-only marker. The wider entrance lock is the control.

**B167 / ENG-20261229-08.** All 538 managed observations per
revision agree across those two builds. They isolate three different
first failures against X3 USA.

- [Tornado Fang](b167-x3-fang-managed.md) loses its next receiver
  too soon after an ordinary kill. The charged drill admits an
  untouched second target one pass early after a nonlethal hit.
- [Hamma Hamma](b167-x3-hamma-managed.md) already reflects at the
  vulnerable center and misses the upper guard at Y−28. Check the
  region before considering a repeat delay.
- [The ordinary blade](b167-x3-blade.md) can debit another body
  while pending removal in mode `$0A`. In the 12 then 1 control
  the CPU reaches 0 then 0 HP on the following visit and
  [the host](b167-x3-blade-managed.md) retains 3 then 0. A charged
  disc releases immediately on survival in the CPU control.

The new corridor and weapon suites passed 36 tests with the private
inputs. These controls leave the Windows reports open for comparison
in the running engine.

### December 29 · Moth part order, returning pieces and Acid Burst

Reread the Windows feedback through ENG-20261229-10 at
`2d52aaa7dba79e73a95ba3c0d2fd84850572f83b`.

**B165 / R13.** The [seven-part insertion check](b165-pararoid-draw.md)
found the same order on `ca446c28` and `b278f85d`, for both slot
policies and both directions. All seven components use selector 4.
Read the following from **front to back**. The CPU uses 00, 02, 06,
center, 04, 08, 0A. The host uses 02, 04, center, 00, 06, 08, 0A.
Check `GetSpawnPriority` and the fallback to controller priority
in `SubmittedAfter`. Give each part a place relative to the center
without changing the logic schedule.

On the first-room continuation the **near arm** wins over the
center at (221,184) on +605. The same relationship holds at
(170,102) on +703 after the alternate turn. On primary +727,
(153,84) contains the center, side 04 and far arm 08 in that order.
The observed host order would put side 04 over both at fixed console
geometry. The **far arm** itself stays behind both in this isolated
comparison. The list check does not identify the user's screenshot.
The detailed visibility measurements are in progress.

**B162 / R10.** Keep [effect $2B and projectile $04](b162-moth-scraps.md)
separate despite shared group $1F poses 9–12. The first is inert.
The latter can deal one damage. The [112-point comparison](b162-moth-scraps-managed.md)
on `b278f85d` finds two issues. A left-facing subtype 1 returner
at (3865,1757) has local center X+8 but public center X−8.
With X at (3873,1744) the CPU takes one HP and the host box misses.
Moving X to (3857,1744) reverses the result. Check both the direction
sign in `GarakutaPiece.GetHitbox` and the second mirror in `Entity.Hitbox`.
With centers aligned, the four equality cases still hit on the
console and miss on the host. We have no confirmed slot for R10.

**B167 / X3.** [Acid Burst](b167-x3-acid.md) after a kill can still
debit another receiver at the first impact through visit 31.
[Both compiled revisions](b167-x3-acid-managed.md) clear damage
on contact. Removing that gate alone would leave a separate
lifetime issue. A charged splash hitting on visit 41 is pending
one visit later in the CPU case and 30 visits later in the host.
The separate slot-reuse control reaches a rejected shot at 275
after a pre-initialization hit. It does not establish a persistent
failure on a normal route.

**B160 / R07.** The initialization path through `$08:95C8` and
`$08:C335/$08:C339` reads `$1FD0`. In the synthetic full-equipment
case, poses 104, 106 and 105 can all use the upgrade components.
The fresh Game Start leaves the upgrade bits clear. The banner and
Ride Chaser package comparisons will follow separately.

The new suites passed 27 tests, plus seven field-index checks.
The private `b278f85d` test projection still excludes the lighting
fixture affected by CS0103.

### December 29 · Game Start rider, held input and the corridor damage controls

Reread ENG-20261229-10 at
`2d52aaa7dba79e73a95ba3c0d2fd84850572f83b`.

**R07 / B160.** [Game Start and the first bike](b160-x2-intro-first.md)
now has a reproducible 1,955-advance cold-start check. The first
READY samples its world origin once. The active test at `$00:D859`
uses camera X128..160 on V34..42. Packing at `$00:D42A` uses
X132..164. Even the rightmost point of the 25 parts is at X−17.
V43 fails admission. No initial full-screen prompt is expected.
Preserve both stationary checkpoint prompts. After the leg break
and landing, use F1781 for the second prompt's first glint at
20 opaque points and F1782 for its first R at 35.

In `ca446c28` both direction properties read RIGHT, but the rider
submits M11=+1 while the bike submits −1. On pose 104, reflecting
the rider around the eight-pixel pivot changes 391 on-screen points
to 287, agreeing with the live OBJ geometry. Check this transform
before changing either direction property.

Natural Game Start has `$1FD0=0`. With all four upgrades supplied
before initialization, the packer sees body, legs, arms, then the
helmet-bearing base. Poses 104, 106 and 105 at T1, T465 and T473
use the two transfers listed per pose. All 16 masks were checked on
first mount. The compiled provider keeps `UseEquipment` false in
the rider path. Changing the vehicle sprite alone would leave the
independent player components unhandled.

**R18 / B79.** The separate Ride Chaser check is in progress. In
the marker 15 host control on `b278f85d`, tick 2 hides the player
and emits the same composite 11 across the unequipped, four single
and full loadouts. The initial console control retains an independent
player pose. We are checking slope transitions and dismount before
extending that finding to the ramp.

**R11 / B163.** [Bound and legacy input](b163-frame-step.md) on
`ca446c28` and `b278f85d` explains why changing the 1,000 ms
constant in `HandleInput` alone cannot recover held progress.
The binding masks the physical shortcut. Only the first console
step is requested, even after 1,100 ms. F6 reproduces it. Refocus
while still down requests another step. The optional binary check
verifies BizHawk 2.11's default of 500 ms and separate continuous
throttle signal. Preserve a Pause command that intervenes during
the hold.

**R10 / B162.** In [five independent approaches](b162-moth-scrap-door.md)
the falling player takes the first high Cannon Driver round on 53.
Standing below it allows the lower shot through on 84. Both use
D=`$1318` at `$08:D9E9`. Suppressing the responsible slot at the
last step preserves the trail and all 16 HP. The linked scrap,
R-5, V-1 and Cannon Driver body remain separate comparisons. We
cannot select one of these paths from the field description alone.

**B167 / X3.** The [Triad Thunder field](b167-x3-triad.md) can
debit the same surviving receiver on 26, 28 and 30. On the late
route a hit at 84 leaves the same field inhibited. The debit at
107 belongs to a different slot. Compare the player rearm marker
as well as the receiver.

The [matched receiver test](b167-x3-triad-managed.md) records the
same node or field for both bodies on the first host pass even
when the first body survives. The same 145 observations per build
agree on the two compiled revisions.

These controls passed 30 tests and seven field-index checks, the
private opening audit and the independent BizHawk delay check.
The `b278f85d` projection retains the lighting test exclusion noted
above.

### December 29 · B37, B38, B72 and P02/P04 at the tested revisions

Reread through ENG-20261229-10 at
`2d52aaa7dba79e73a95ba3c0d2fd84850572f83b`. The ramp investigation
is in progress. Separate the following controls from the latest
Windows build.

**B37 and B38.** On [both builds](../native-field-dec29/README.md)
the [five Slidame shafts](../native-x2-slidame-draw/README.md)
give matching fronts on 3,635 visits. The 142 upper differences
per placement involve joints and attachments. Compare their timing
before changing global sprite order. None of the 1,040 differences
in submission sequence swaps an overlapping pair in this geometry.
The Windows image and trapped entry from each ladder still need checks.

**B72.** Across all [14 Kuwanger regions](../native-x1-kuwanger-policy/README.md)
the two loader paths accept the same 126 contacts. Only the indexed
one requests retirement just outside each limit. On the release
control the unindexed path disagrees on X after the camera from
79 through 127. Compare the [1,120 native visits](../native-x1-kuwanger-regions/README.md)
separately from the Rev 1 scroll samples. The CPU entry test uses
USA 1.0 and a synthetic input fork.

**P02 and P04.** At `999a448e`, advancing [fragments during
recovery](../native-x3-frost-freeze/README.md) moves the first ice
difference from 349 to 787. Compare [spark, dust and ice](../native-x3-frost-spark/README.md)
together before changing ice lifetime. At [2972](../native-x3-frost-rotor/README.md)
distinguish damage from the rotor's late response. Rechecking
the newer rotor behavior is in progress.

The managed checks and replay variants passed, including the
second build `ec8ed7b1` for camera entry, focus and Slidame drawing.
The [field index](field-evidence.md) retains the register's labels.
These seven studies add behavioral controls without claiming new
ROM ranges or complete parity.

### December 29 · ENG-20261229-07, R13, R10 and P02

Reread the Windows log through ENG-20261229-10 at
`2d52aaa7dba79e73a95ba3c0d2fd84850572f83b`.

**B164 / B95.** [Six display trials](b164-pararoid-display.md)
pair 1,146 primary and 914 alternate commands with the following
pictures. These are controlled extensions of Slope Jumps. Actor
+343 is at input 911, its picture is at 912. BG1 hides 18 of 401
points. Check (203,191) with and without BG1. At +344 the first
of 30 alternate draws is missing. At +404 the two-cell pose is
real. D98 and E58 cover 5 and 43 points, leaving 20 at Y=146–149.
No new floor edge is needed. The first visible foot is on the
picture after +601 in the fight and +605 in the turn trial.
The rear arm has ink at +27 but first appears on +607.

**B165.** At (153,84) on the picture after +727, OAM 53, 58
and 65 are E58, E98 and ED8. Native E58 wins. At fixed geometry
the [measured host order](b165-pararoid-draw.md) would put
**side 04** on top. At (221,184) after +605 and (170,102) after
the alternate +703, near arm 06 wins natively and the host order
would select the center. Recheck both in the stage actor list
before changing arm priority. Room two and forced reuse remain
[CPU controls](b164-pararoid-stacking.md), without matched screens.

**B162.** In the [primary fight](b162-pararoid-scraps.md) the
debit on +959 belongs to the released body. The CPU reproduces
4,930 actor and player bytes with the HUD acknowledgement. A
separate chassis attack has three native contact sizes. The four
host art records are all 8×8. A second input path for a live
projectile is in progress.

**P02 / B167.** At `b278f85d` the [Frost Shield replay](b167-x3-frost-managed.md)
already agrees on all 511 previously divergent charged mode
visits and the rotor debit at 2972. Compare the opposite arc
retired on 2973, the two later slot reuses and the detached
child's column $16 versus ID $21 at 5032. The private build
retains the unrelated lighting test exclusion.

All six X2 processes completed despite the documented startup
warnings. Within each route the states and domain digests agree
across renderer settings. Only measurements and repeatable
controls are included.

### December 29 · ENG-20261229-10, R18 and related field checks

Reread through ENG-20261229-10 at
`2d52aaa7dba79e73a95ba3c0d2fd84850572f83b`. The engine object
`eb7122e48a4f6be8a81b9d64335e7650db784166` remains unavailable
here. The vehicle and glass comparisons use `b278f85d`.

**R18 / B79.** At the [first mounted update](b79-x2-ride-chaser-gear.md)
T2, `$08:C339` reads `$1FD0`. With all four upgrades, `$00:D42A`
receives groups 5E, 5F, 5D and 18 before hull 22, in hex.
`Player.MountVehicle` hides X. The vehicle submits cell 11
for all six loadouts. Seven of eight mounted cells have the
opacity of the unequipped rider plus the hull. The eighth has
one extra opaque point. Check helmet and the three follower
slots independently.

* On the turn use rider 107 with hull 18 on T52–59. The rider
  reverses at T46, the hull at T70. On release at T22 native
  hull 2 remains after X leaves.
* At T59 verify the $3F center rejection at `$08:D52A` and the
  left retry. Speed disagrees on T60, X on T61. On the other
  slope the two controllers reach the crest on different visits.
  Compare equal operands separately. For (864 × 256) / 236 at
  `$02:A381` command 05 returns 937. `CrestSpeed` gives 934.
* The [Game Start rider](b160-x2-intro-first.md) uses a
  different opening. Its natural inventory is zero.

**R10 / B162.** [Reversing after +1110](b162-pararoid-shot.md)
gives a real chassis shot. All 2,840,256 compared CPU values
agree on +665–1240. The first hit is still a guard. At +542
an ID 2B effect [covers 61 guard points](b162-pararoid-shot-display.md).
The arm at +1108 and projectile at +1235 cost one HP each without
sharing an opaque point with X. After +1235 the nearest pixel
centers are three pixels apart. Without Jump the CPU shot misses.
These controlled visits do not identify the user's room.

**B94 / B164.** The [stage fixture](b94-moth-glass.md)
already replaces all eight maps on the proper visit. Check
`$01:CA3A` and the palette slot `$1858` independently. After
the native +284 cleanup the program stays on frame 0. The
isolated live host clock switches on +285. At fixed native
geometry this would change 322 points of visible glass. All
339 integer origins agree. The host actor remains visible on
the 30 alternate native omissions. Verify the later stage passes.

**B167 / P02.** [Sole Solar](x2-solar-weapons.md) agrees on
1,666 motion samples at `ca446c28`. Four charged Slicer hits
still meet a disabled damage predicate. The Silk fragment and
charged member use 15 and 30 and the two Mine forms use 5
on the native receiver. The corresponding host values are 1.
In X3, [the early landing](b167-x3-earth.md) at 4384 explains
why the body and two arcs are gone at 4466. Check the local
support threshold before changing the 80-count timer.

The 31 targeted tests and seven field-index checks passed. The
private `b278f85d` builds retain the lighting fixture exclusion.
Only logical observations and reproducible checks are published.

### December 29 · B91, B92, B167 and P02, first differing visits

Reread through ENG-20261229-10 at
`2d52aaa7dba79e73a95ba3c0d2fd84850572f83b`.
The compiled controls use `b278f85d`, with
`X3GravityWellLightTests.cs` excluded in the private test build
because `StepGravityPlatform` was unresolved (CS0103).

* **B91 and B92.** The [body pose](b91-solar-attachments.md)
  agrees on 610 samples. At marker 11 each direction still lacks
  303 stem and nine charge requests. Pose 35 extends 56 px below
  the body. Keep both followers alive past the final body request
  on 153. Separately, at [X=1035](b92-solar-contact.md) the engine
  starts touching on 96 and takes two HP on 97. Native `$08:CD25`
  corrects Y=814 to 812 on 98 and `$08:CD46` carries X on 143–184.
  With contact damage alone set to zero the beam still starts 30 px
  high on 206. Compare body direction and support before beam placement.
* **B167, X2.** Two [Jelly Seekers](b167-strike-chain.md) enter
  the same Strike Chain tip. Check the second `CanHit` after the
  first lethal hit sets routine 6. The original keeps scanning,
  then debits once for that pass. The ordinary pair costs 128 versus
  256 raw units and the charged pair costs 112 versus 128. The first
  charged kill on age 3 has no hook item request in the original.
* **B167, X3 and P02.** At [t5032](b167-x3-child.md) compare row 2,
  column `$21` at `$04:CEFB` and the surviving path at `$04:CF4E`.
  Crablaster takes 9 of 12 HP. A host probe compensating the extra
  six damage prevents the item but still leaves recharge at 5110.
  Independently selecting child routine 8 removes four fragments
  and moves recharge to 5058. Combined, these diagnostic inputs match
  all 484 remaining RNG observations and both subsequent releases.
  Still compare the held weapon offsets and firing counter at 5294–5408.

These are controlled comparisons. No engine code or private replay
material is included.

### December 29 · ENG-20261229-11, R26 / B174 and R27 / B175

Read the new request at `39eba6bb6661fca5b65dc29e7b4d16a0fa770d5a`.

**R26.** [All 28 camera trials](b174-pilot-admission.md) use the
same subtype write at `$00:DF65`. Compare slot +$0B before the
first enemy pass. Rows 81, 82, 83, 85 and 88 already contain 2,
even on a fresh vertical crossing. The initial direct pilot has
state $0A, +$2F=0 and +$3A=0 despite the stored $0560 velocity.
Rows 84 and 91 start mounted. Only the break control writes $80
at `$07:DFCA`. On the next visit the same slot and marker produce
form 2 with state 6, +$2F=1 and +$3A=$80. Retirement releases
instead. The row of the reported session remains unidentified.

**R27.** The existing [capture and escape checks](../native-code/x3/x3-actor-snow-rider.md)
cover the timer and raw owner link. The five requested movement
phases are under separate test. The capture request at `$08:BD5E`
alone does not establish what the next player update does.

### December 29 · R26 loader, Wire Sponge clock, Frost Shield and S-38

Reread through ENG-20261229-11 at
`39eba6bb6661fca5b65dc29e7b4d16a0fa770d5a`.
Comparisons below use `b278f85d`. The private test build excludes
`X3GravityWellLightTests.cs` due to CS0103.

**R26 / B174.** The [seven loader actions](b174-pilot-admission.md)
retain the native forms written by `$00:DF65`. Both package catalogs
have five 2s and two 0s. With original slots either off or on,
`LevelEntityLoader.Prepare` → `BaseEngine.AddObjectEvent` →
`EnemyContentRegistry.TryCreate` produces seven vehicles. The five
wrong classes retain subtype 2. A test-only exact registry entry
for (X3,35,2) produces five `SnowRiderPilot` instances with
`Ejected=false` and leaves both vehicles alone. This check stops
at placement, before the camera allocates a slot.

* **B90 / P04.** In [Basic Movements](b90-wire-heart.md) test
  `$1F29` on entry to `$00:CF2F`. The positive weather owner misses
  89 visits at 3706–3794. At 3706 the reconstructed timer stays 296.
  Counting admissions gives 295 and a reload at 4001 instead of
  4090. Preserve the observed logic clock independently of owner
  eligibility on the return at 3795.
* **P02.** In [slot $18B8](b167-x3-tail.md) the restricted passes
  at 349–357 affect the Y fraction on 468 and the horizontal move
  on 4190. Those nine visits alone recover the exit at 5451.
  Enabling every restricted pass also matches the retained fractions
  across 5,419 observations.
* **B97 / B167.** At [marker 118](b167-chain-assembly.md), check
  charged Strike Chain at 2501–2508. Five armor hits cost one HP
  each and the body intercepts three passes at 2504–2506. With
  the assembled host receivers, four damage and no body interception
  break the armor by 2508. Separately the ordinary tip at X=4014
  should touch on 2518. The mirrored armor box moves two pixels
  right and accepts it one visit later. Check the 5/1 damage pair
  separately from the overlap and receiver order.

### December 29 · R27 rear pellet, S-38, orb reuse and weapon checks

Read ENG-20261229-12 through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`. The open checks include
R31–32, R36–40, R42–46 and R47–48. We will use local visit numbers
where no recording frame was supplied.

**ENG-20261229-11 · R27 / B175.** In the [five native
controls](x3-b175-rider-ice.md), `$08:BD51 → $04:D1CA` posts `$9E`
on contact H. Ascent, apex and descent keep Y/VY of 224616/+851,
219377/+19 and 223646/−704 at H in 1/256 px with positive VY up.
At H+1 `$04:9385 → $04:9394` enters `1E:02`, VY 0, ΔY 0.
At H+2 `$04:93B8` gives VY −64 and ΔY +64. First support is
H+18/22/19. Pellet Y is 914/913/915, then 910. On landing
`$00:DA01 → $04:B58A` corrects 234206 to 233438 after contact.
The next `1E:04` retains −1344 on landing and 0 standing.
Seven escape edges reset the counter. Eight at H+30 post `$80`
and clear owner `+$3B` via `$08:BE04`. X resumes at H+31 and
the slot clears at H+32. [b278f85d](x3-b175-rider-ice-managed.md)
accepts 5/5 and clears VY at H. All three airborne Y values stay
fixed through H+30.

* **B98 / B99.** [Two approaches](b99-moth-refill.md) give 90
  visible body visits out of 180, four partial. At 27/28 HP the
  large refill adds one on +4. Movement resumes on +6. The jump
  exposes ten pixels on +1 without changing X's pose. The
  [compiled position test](b99-moth-managed.md) delays the jump
  by one visit only when supplied the previous player position.
* **B90.** At [2713](b90-wire-orb-reuse.md) two busy records
  have link `$FA2A`. `$00:DD60` claims it for `$0D58`. The Croaker
  child at `$0D98` retains the stale link for 43 visits. Scan cost
  is 4,024 master clocks versus 2,174 if preclaimed. All four free
  weather orb cases reach an unsupported startup in b278f85d.
* **B167.** [Ordinary Storm Tornado](b167-x1-storm.md) gives
  73 contacts and 13 HP debits in X1. `$83:BF6B` restores HP
  during recovery. A second receiver first loses one HP at age 21
  on CPU and 17 in the compiled control.
* **B52.** [Effect indices](b52-effect-indices.md) separate
  pose 5 with 208/208 affected pixels from poses 11 and 13 with
  zero changes. All 293 X2 miniboss observations use ordinary OBJ2.

### December 29 · R31, R32, R36 and Doppler IV admission

Reread through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`. Visits below are
local to the linked tests. No reported display index was assumed.

* **ENG-12 · R31 / B179.** [Carrier order](b179-carrier-order.md).
  `$3C:AB5B` → 4, `$02:E2BD` and `$07:C795` → 6,
  `$08:CA37` → 8. `$03:8DA0` gives body, cargo, exhaust, support.
  All four use OBJ2. Held rock right at (133,100) gives OAM 53
  before 62, left at (108,100) gives 54 before 63. Of 348 overlaps
  in each direction, 324 go to the rock and 24 to the body.
  Raising only the support to OBJ3 changes zero winners. Moving it
  to list 6 changes 324. With the mine the corresponding changes are
  221 and 223. `$3C:AD49/AD52` or `$3C:AEC6/AECD` post both release
  bits on R. `$08:CAE0` sees the signal at R+1.
* **ENG-12 · R32 / B180.** [Buster contacts](b180-buster-contact.md).
  `$08:BBD1` and `$04:AB61` give ID 01 at 20/79 and 03 at 80/139.
  `$08:DAD4` and `$04:CF0E` give 1/1/2 for IDs 00/01/03 on all
  16 exposed bosses. From 24 HP, `+$27` becomes `$97/97/96`.
  48 first scans give 48 reads, 48 immediate rescans give 0.
  X3 `+$37` is 60. X2 phase 05 reloads 90 and exits at 89, the
  other seven reload 60. Sole Solar gives 3/5/8 and Crablaster 3/5/9.
  The reported color has no independent frame reference.
* **ENG-13 · R36 / B184.** [Mosquitus](b184-mosquitus.md).
  `$00:C4E9..F2` keeps `$0B` for `$1FD8 & $10` and selects `$0E`
  otherwise. Direct `$0B` gives `$5B/00` under all four outcomes.
  Direct `$0E` gives zero. At camera X 2495 → 2496, Y 1792,
  `$00:DE3A → $00:DF4A` admits event 40 (2752,1920), `$FACA` = 1.
  `$1F11` values 0, 2 and 4 leave admission unchanged. `$08:9231`
  waits for `$0040`, then +31 gives 32 HP. At `$08:95F7` Zero
  selects 8 and X selects 2. In b278f85d object 36 and event 40
  agree. ID 91 is enabled with 0 registrations and 0 new entities
  in both slot modes. An exact test registration gets one request.
* **ENG-15 · R47–48 / B194–195.** [Hatch](b194-doppler-hatch.md).
  Upward `$00:DE3A` at X 1792 admits `$06/82` for Y 2761–2792
  and `$5E` for 2577–2608. `$01:DDCF` moves X up 192/256 px.
  First actor slot `$0D18` on 17, `$5E` in `$0D58` on 41,
  `$05:93D1` on 148. `$05:9487` writes `$1F1F=$0D58` on 192.
  X 1857 passes, 1858 waits. Background and form transfer are separate.

**Other field controls.** [P04](p04-wire-full.md) compares all
4,186 Gap and 6,842 Basic low-WRAM observations. One of 52 Gap
interruptions and all seven Basic interruptions block the next player
visit. [B52](x3-b52-sigma-flashes.md) gives palette copies on Cap 94
and Kaiser 153 versus 123 for both in b278f85d. Both selectors agree
inside the two cyan and white windows. Fresh Kaiser bursts and
restored bursts differ on layer selection. [B167](b167-x1-fire-wave.md)
gives a charged Fire Wave kill on 87 from −40 and a four-HP boundary
at +88 on age 53. These checks do not establish full scene parity.

### December 29 · R32, R37, R39, R40 and the Doppler rooms

Reread through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.
These are separate controls. Each visit count starts in its own
fixture. Managed comparisons use b278f85d with the unrelated
`X3GravityWellLightTests.cs` excluded after CS0103.

* **[R32 / B180](b180-buster-managed.md)**. In 342 overlaps,
  matching `PlayerBuster` yields 1/1/2 for each of the 16 bosses.
  Holding `PlayerProfile` fixed and choosing Custom, X1, X1Strict or
  the other game's buster yields 1/2/3. ID $01 leaves 23 versus 22
  from 24 HP. A second Hit costs zero more. Record the firing profile
  to distinguish these cases. The reported profile remains unknown.
* **[R37 / B185](b185-escanail-order.md)**. Both walls give support
  on 15–23 at $0A04 bit 2. The fixed pass $03:8F3F → $03:8FE9
  precedes queue 6 even during departure. On 20, right (192,80)
  and left (63,80) have X piece 0 at OAM 16 before head piece 4
  at 28, both priority 2. Plain X wins 299/299. With mask $0E
  the four fixed parts win 35/110/27/130. Moving only the enemy
  to queue 2 reverses every overlap. The OAM rule also fits R31.
* **[R39 / B187](b187-volt-upper.md)**. At $3C:BCF4, visit 165,
  left port offsets are (+12,−15), (+20,−15), (+16,−8). Right
  gives (−12,−15), (−20,−15), (−16,−7). `Start` reads the opposite
  coordinate half. Seeds 3/14/24 and 14/3/24 agree. On 331 the
  CPU submits image 11 while the compiled control shows 10.
* **[R40 / B188](b188-volt-claw.md)**. $1A/04 allocates on 171.
  Active samples from 173 through 304 read $06:E667 = $80 at
  $04:CF0E. Pellet mode 4 and HP 6 versus mode 8 and HP 3 in the
  compiled receiver. At 304, Y is 559 versus 538 with contact
  on 218 in both controls.
* **[R42–46 and R48](b195-doppler-objects.md)**. Both $48 subtypes,
  $02/05, $5E/00 and diagnostic $5F/08 pass `StageObjectEnabled`.
  All five lack registry matches and return null. Stage $0D event
  17 keeps $06/82 in the package with no entity at (1911,2760).
* **[R47 / B194](b194-doppler-background.md)**. $00:E1B6 uses
  (floor(X/2)−128, Y−3072). $00:BC85 wraps to 32 padded rows.
  Undriven source rows differ in 511/609 samples. HalfX alone
  omits 44,800 left-column rows at negative origins. Repeating
  scene row zero there matches the 609 columns on this path.
* **[R48 / B195](b195-doppler-final.md)**. $05:97F1 changes the
  existing $0D58 to $5F/08 on defeat visit 698. $1F1F and the
  $FA98 link survive. The three $44 parts join on Kaiser visit 28.
  Combat begins on 827 at (1972,2688), row 32. No $5F placement
  is needed.
* **[R38 / B186](b186-volt-entry.md)**. On the paired Doppler II
  route $04:A239 keeps image $0A with zero movement on 1657.
  $04:A1DA selects the fall on 1658. Y first changes on 1659.
  Scripted `WalkTo` advances (+376,+64) in 1/256 px on the first
  unsupported tick. The 32 $15 requests run from 1880 through 1942.
  $3C:B7B0 requests $1A on 1944. From the 1553 seed all 238,720
  compared bytes across 373 completed visits agree. The two device
  waits were observed separately. These are request IDs only.

### December 29 · R32 first scan after reuse

Read ENG-20261229-15 again at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.
The [X3 slot test](b180-x3-first-box.md) separates hit timing from
damage. $04:CC64 reads the previous +$20 at age zero. $04:CC69
exits on zero. The b278f85d pool holds the same word, while
`NativeX3Buster.CanHit` sees $B7FB in the local state. Neon Tiger at
the muzzle with an unused slot retains 24 HP on CPU and 23 on host.
At +35 after ID $03, CPU leaves 23 and host 24. All 30 differences
among 160 observations occur on the first visit. The age-one $B7FF
and the one-HP cost of each accepted hit agree.

### December 29 · Doppler III exit, Trapper, the stage 13 strip, Spark and Sea

Reread ENG-20261229-14/15 through
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.
The compiled controls use b278f85d with the independent
`X3GravityWellLightTests.cs` excluded after CS0103.

* **[B190 · Return](b190-doppler-return.md)**. All eight first and
  final win paths take $06:8917 = $29 through $04:D8E4 before
  checkpoint 1, $1F36 = $80, the completion bit and retirement.
  `FinishDopplerRematch` emits zero command events at the queue
  boundary in 16 invocations. Check the `ReloadingRoom` path.
* **[B190–193 · Gate](b190-doppler-gate.md)**. Of all 256 masks
  only $FF clears $1F5F bit zero at the dispenser. $01:E0AE reads
  the latch even after retirement. At checkpoint 2, a clear bit
  admits the door with $7F. With [package styles](b190-doppler-panels.md)
  all three panels emit the start event even with both owners live.
  Forcing `Room` blocks each one under $7F with either owner present.
* **[Doctor admission](b190-doppler-gate.md#final-panel)**. $48/01
  prepares the room, $04:D394 clears enemies on visit 1 and the
  crossing 2431→2433 admits $48/00 on 106. $13:D634 publishes
  $1F1F = $0D18 on 254 with $0040 clear. Forced admission before
  the clear leaves $7E:FB1A occupied and the room empty. Also check
  the [factory gap](b195-doppler-objects.md) independently.
* **[B193 · Trapper](b193-trapper-floor.md)**. Keep the eighth
  segment at Y 1472, queue 4, OBJ 2. $01:FBF6 gives the flash at
  Y 1480 queue 2, OBJ 0. On display 1557 at (135,192), slots 16
  and 17 beat 41. BG1 low covers the selected flash. At (130,191)
  slot 41 wins. Across 93 paired displays 683 beam points survive
  at the edge, none below it. Preserve the first opaque OBJ during
  the BG comparison. Both roles use palette 5 in this room.
* **[R47 · B194](b194-doppler-opacity.md)**. At (256,3584) BG1
  covers the 33 transparent bottom rows. At (1792,3584) both planes
  are clear there. At Y 3552 the undriven path leaves 17 clear
  rows versus one native. BG1 covers the whole view on all 256
  negative secondary Y samples. These are opacity checks only.
* **[B167 · Electric Spark](b167-x1-electric-spark.md)**. The drill
  reflection at age 4 preserves +$30 = 1 through $83:9710. First
  children at 11 versus 16. With a charged shot the recovering
  receiver blocks a hit on B at 64 px. B ends at HP 56 versus
  54. At 96 px the final totals agree.
* **[P04 · Sea Canthller](p04-sea-wait.md)**. $08:A73E has 224
  visits over 229 displays. The retained states are 249, 259, 266,
  272 and 279. The wait object matches every position, velocity
  and cell. The trace reports air 27/2 on all 47 airborne displays,
  while the wait cell is 27/4. Capture the player-pass owner through
  release on 467.

### December 29 · B167 target selection, held shots and the B193 display check

Reread through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.
These compiled controls use b278f85d on .NET 9, excluding the
unrelated `X3GravityWellLightTests.cs` after CS0103.

* **[B167 / G03 · X1 Homing Torpedo](b167-x1-homing-torpedo.md)**.
  Check acquisition before steering. Mole Borer finishes on the
  drill with +$28 = 0. $83:9064 skips it despite 60 HP. From
  (328,2452) this gives a reflection at age 39. The host locks,
  hits the body at 27 and leaves 59 HP. Supplying only row 9 at
  the first sweep reproduces the lock. A later zero does not undo it.
* **[B167 · X3 Ray Splasher](b167-x3-ray.md)**. A held orb can
  debit 9 on visit 1 while invisible. In the
  [compiled control](b167-x3-ray-managed.md) the first debit needs
  both the offset (+2,−44) and positive damage. Test two receivers
  at 1,12 HP on visit 69. Native HP goes to 0,3 and then 0,0.
  The host spends the fresh ray immediately and stays at 0,7.
* **[R46 / B193 · Trapper](b193-trapper-floor.md)**. Two runs
  agree on the full display and five memory domains on each of
  118 advances, including 25 before the detailed floor window.
  The same 3,131 callbacks replay in order. The 93 displays used
  for the priority analysis still give 683 beam pixels on the
  top floor row and zero below. The reported scene has no frame
  number for direct matching.

### December 29 · R13 second Pararoid deployment and reused slots

Reread through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.

* **[B164 · Marker 118](b164-pararoid-return.md)**. In the
  continuous control, parasite $0DD8 allocates $0D18 after the
  pool cursor has passed it. Reversing only the marker slot in the
  aligned CPU setup moves the first center and feet requests from
  2388 to 2389. The parasite still enters on 2389. In the continuous
  route all three enter on +4355. Three parasite pixels survive,
  while the center first shows color from +4375 and the feet from
  +4470. Use the **next** display at each boundary.
* **[B165 · Opaque samples](b164-pararoid-return.md#opaque-overlaps-for-the-engine-team)**.
  Side 04 beats the rear arm at +4455 (169,190). Near arm beats
  center at +4887 (80,145). Rear arm beats feet at +5018 (162,159).
  Compare each pair independently. Changing only the order of the
  seven main owners with geometry and fetch held fixed changes
  152,927 color samples over 640 eligible displays. This is a
  sensitivity check against the isolated host order.
* The new [observer](../../../tools/parity/linux_x2_pararoid_return.py)
  verifies 975 command/display pairs, including 720 detailed
  comparisons. Both views agree on all 5,644 memory samples.
  Each process logged one Waterbox hash warning and two X11
  BadMatch warnings. Inputs after the private movie are synthetic.

### December 29 · P04 Sea Canthller from allocation through the delayed bubble

Reread through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.
For X2, check these three decisions in order.

* **[Before placement](p04-sea-fraction.md)**. The free $0D18
  record retains fractions 231 and 45. At $07:D858 an initial X
  fraction of 159 delays the first request to display 239, while
  160 permits it on 238. The two compiled import paths preserve
  the fractions when supplied. Both pass all 256 X values in
  b278f85d, with the unrelated `X3GravityWellLightTests.cs` excluded
  after CS0103.
* **[Before admitting X on 249](p04-sea-clock.md)**. The return
  address is $D2AA. Right is already held but the player does not
  advance. With the nine submissions fixed, removing only the 226
  HDMA stalls on 248 permits the player call. Keeping HDMA requires
  waiving at least five of seven window loads for the same outcome.
  The original timing predicts all 661 low-WRAM blocks and 20,401
  callbacks through display 660 under the documented ready-port
  assumption. The source run reports one Waterbox hash warning.
* **[Before emitting the bubble](p04-sea-parts.md)**. The volley
  occupies $1318/1358/1398 on 508. Command 4 starts the launcher
  at age zero on 509. Only 86 turns occur through 660. Advancing
  on those turns matches all 152 state, marker and timer samples.
  The isolated control first requests a slot at age 112. Its exact
  display in the recording is outside this window.

### December 29 · B167 Mad Pecker contacts and linked Bomb targets

Reread through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.

* **[X1 · Mad Pecker](b167-x1-pecker.md)**. At the first change to
  HP, the default amount and overlap in `b278f85d` give different HP
  histories in 22 of 32 cases and different survival outcomes in 16.
  Supplying Standard leaves five histories and one outcome different.
  Including the edges as well matches all 32 HP histories. Check slot
  consumption independently. Presenting every eligible charged Torpedo
  can debit two slots before the next visit. The 136 .NET 9 controls
  exclude `X3GravityWellLightTests.cs` due to the unrelated unresolved
  `StepGravityPlatform` call. They do not establish global touch order.
* **[X3 · Parasitic Bomb](b167-x3-bomb.md)**. On Earth Commander,
  check `+$38` and `+$33` at capture. The other part can already take
  15 on the next visit, with column $1E and the original rectangle.
  The body and rotor can exchange roles. On the substituted row 7,
  $01:974E consumes a byte immediate at $01:9754, restores mode 2
  and leaves both velocities unchanged. Test this case separately
  from a row that occurs on the placed enemy.
* **[X3 · Compiled capture](b167-x3-bomb-managed.md)**. Both
  directions capture the correct first part in `b278f85d`. On body
  capture the first mismatch is already at t4. The host relocates
  the bomb to X 2481, reports column 30 and disables damage. The CPU
  keeps X 2472 and column 8 on this visit. Restoring either 1 or 15
  immediately before the receiver passes gives a 15-point event
  but also breaks the captive too soon. Check the link lifetime
  before changing the damage gate. The same build exclusion applies.

### December 29 · P04 Sea Canthller through 805 and B167 charged Bomb

Reread through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.

* **[X2 · Sea Canthller](p04-sea-bubble.md)**. The launcher reaches
  its marker after checking the attack on display 701. There is no
  actor turn on 702. At 703 the launcher consumes the flag and claims
  $1318 for ID $12, retaining fractions 223 and 179. At 711 the beam
  clears the parent order while the launcher stays armed. At 800 the
  launcher disarms itself. Check the two turret slots on 802 and the
  next command 4 on 804. The 145 displays contain 78 player turns.
  Four interrupted word writes need the first byte only at H0.
* **[X3 · Charged Bomb](b167-x3-bees.md)**. Two separate reservations
  can still send both five-point debits to the first Crablaster.
  With starting HP (6,12), compare (1,12) on t53 and (0,7) on t59.
  The second child can hit both in sequence if it kills the first.
  Check the incoming coordinate at $01:AED6, before movement.
* **[X3 · Host timing](b167-x3-bees-managed.md)**. In `b278f85d`
  compare `NotifySpawn` and `PostSpawn` on the same turn. Child offsets
  change from (−14,−4) to (−17,−2). With held input, hits land on
  t49 and t52. Restoring only the child origins shifts them to t50
  and t53. Releasing Shot on the first eligible visit cancels both
  hits here. The CPU still delivers both. The .NET 9 probe checks
  496 visits and 48 spawns, excluding `X3GravityWellLightTests.cs`
  due to the missing `StepGravityPlatform` call.

### December 29 · B167 Armor Soldier and Bomb capacity, P04 first movement

Reread through ENG-20261229-15 at
`ab70edc5a767eb97815d43e18522a6efc54d80ce`.
The two compiled controls below use the private .NET 9 build of
`b278f85d` with `X3GravityWellLightTests.cs` excluded because
`StepGravityPlatform` is unresolved.

* **[X1 · Armor Soldier](b167-x1-armor-soldier.md)**. The first
  floor pass gives pilot Y 1389 on the CPU and 1392 in the host.
  Boarding is on visits 101 and 100 respectively. While occupied,
  a nonlethal hit selects row 5 for the next five checks. At the
  second charged Spark debit, age 23, $84:9EA9 still uses the sign
  of weapon velocity. The host uses relative X and reverses the
  impulse in both approaches. Correcting HP alone leaves this error.
* **[X2 · Sea Canthller](p04-sea-linked-managed.md)**. First compare
  $1318 on display 509. The host advances its Y by −511/256 pixel
  during setup. On 705 the bubble is already at the position reached
  on 707 in the ROM. Keeping spawn callbacks and delaying just the
  first actor turn of the new shots removes 460 differences and
  matches all 468 initialized positions. Four pending positions and
  two retained velocity samples still differ. This isolates the two
  parts with an external body, camera and player.
* **[X3 · Bomb capacity](b167-x3-bees-reserve.md)**. With one unit,
  $11D8 gets the last paid child on t34. The other locked cursor
  still launches on t40, reusing $1158. With no slot at launch, a
  request can still cost energy. Check the previous link and the
  callee's carry separately from the byte comparison at $01:AE24.
  This capacity check is on the CPU.

### December 30 · Sea Canthller and the final Parasitic Bomb debit

Reread through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35`.
For R48 / B195 the next comparison starts with the visible
replacement body. The controller handoff and visit 827 are already
covered on the engine side. I will separate map selection, palette,
scroll and priority from the $5F and $44 actor coordinates and
check the defeat transition. No visual match is claimed here.

* **[X2 · Player breath](p04-sea-breath.md)**. On display 145 the
  request uses Y 962 at $08:C12D, before the correction to 959.
  The object starts at Y 957 and rises on that same display.
  Even with all forty slots occupied, $08:C16C clears the count.
  The next request needs sixty qualifying visits.
* **[X3 · Bomb reserve](b167-x3-bees-reserve-managed.md)**. At
  `b278f85d` starting with 256 or 512 spends the last subunit.
  The next cursor update removes the children before either
  hit. Starting with 257 or 513 retains one or two hits respectively.
  Check cursor lifetime separately from the allocation failure
  that still debits energy in the original.

### December 31 · D-Rex and Rabbit display order

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
research branches. Source comparisons below use Windows revision
`79557df3ad0057453b814c19d0a5fc44f185ef4f`. They use the controls
in the linked reports, without a Windows render or a whole-scene claim.

* **[B346–350, X1 USA 1.0](b347-drex-planes.md)**. The setup at
  $88:BFD9 restores BG2 on t34. The first active anchor follows at
  t35. In the controlled hit at (4543,635), t246 switches from image 0 to 1
  and changes the head attribute from $39 to $31. Check BG palette
  5 one pass later. Repeated damage first succeeds on t307.
  In the separate no-hit run the blast uses OBJ 5 at $85:CAE0.
  Substituting the first 32-byte row changes 660 of 828 opaque
  pixels on t989. The defeat control keeps the effect bank full.
* **[B68, X2 USA](b68-rabbit-cockpit.md)**. On stage 06, event 11,
  right-facing, full armor, visit 62, image 0 at (97,124), inspect
  (92,96). The upload path clears rotation. Pilot slot 21 wins
  over hull slot 56 at the same priority. Compare CGRAM index $9F
  with $D1 before moving the helmet. Reversing the order removes
  118 of 256 pilot pixels. With blue X the same substitution gives
  125 instead of 241, matching the host test's masked count.
* **R48 / B195, X3 USA**. For the pending second form, $05:9A6E
  selects $5800 in VRAM word units. In the camera control, $00:E28E
  includes half of 1792 before adding signed $FF4C. The settled
  horizontal value is 716 (204 modulo 256). Check the high byte
  retained by the store at $05:9A73. The capture of the approach
  and the later controlled projection have different observation
  intervals.

### December 31 · R47–48 and the first shared Kaiser submission

Read through ENG-20261229-16 again at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
research branches. The [December 27 register](field-progress.md) at
`79557df3ad0057453b814c19d0a5fc44f185ef4f` retains all 199 earlier
IDs and adds 231. The register's labels and the measurements below
answer different questions.

* **[B194 and B195, X3 USA](b194-doppler-ascent.md)**. Two controlled
  BSNESv115+ starts agree on all 4,089 displays, five memory domains,
  2,861 low-WRAM blocks and 16,073 callbacks. For the band on lines
  63–126, the dominant shift from n to n + 1 follows the $00B9
  change from n − 1 to n in all 54 comparisons. On the upward
  crossing, the camera reaches Y 2816 at 3431. The player passes it
  at 3584. All 16 words of row 5 then match $0C:E4E8 through 4088.
  The first $5E turn at 3756 precedes the $1F1F owner store at
  3802. The capture ends before the second form.
* **[B195, map and layers](b195-kaiser-layers.md)**. In the separate
  CPU control, selector $DA picks resource $C2 at $29:C989. Transfer
  $0800 bytes from $7F:0000 to VRAM word $5800. Opening visit 89
  writes $58 at $05:9A6E. Both halves select high BG2, palette 5.
  From the measured entry, the next four scroll passes give 752,
  736, 720 and 716. Vertical scroll stays at −512. The first visible
  display and the palette at the actual Cap blackout still need a
  second-form recording.
* **[B195, priority](b195-kaiser-occlusion.md)**. At the dialogue
  timer exit on visit 518, $05:9AE4 permits linked submission.
  Read $5F, $44/04, $44/00 and $44/02 with attributes $39, $39,
  $39 and $29. At entry 827, BG2 wins 155 of 1,530 projected
  intersections, all against $44/02. At defeat visit 643, $05:9E04
  sets $C1 to $11. Thirty visits later $05:9E1E/21 store $8000
  in both offsets using 16-bit X.
* **[B321–323, X1 USA 1.0](b321-mandrill-planes.md)**. For both
  rooms, compare spark images 25 and 26 with OBJ 6 at $85:C880.
  OBJ 4 changes all 672 and 560 sampled points respectively. At
  defeat the native script loops on image 5 at $AF:DFF7. Check
  the active pose and draw request separately.
* **[B52, X2 USA](b52-x2-flashes.md)**. Across all eight bosses,
  the defeat OBJ row remains selected at ages 154–185, including
  the three white pulses. For Crystal Snail at 154 and (128,69)
  compare physical slot 26 ($A1) ahead of slot 30 ($A2).
  Neither index turns orange on the measured row.

### December 31 · Guard, airport, Flame Stag and the opening flight

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
branches. The [field links](field-progress.md) target
`79557df3ad0057453b814c19d0a5fc44f185ef4f`. The following are
original-game controls. The corresponding Windows scenes still need
a direct comparison.

* **[B306, X1 USA 1.0](b306-armadillo-guard.md)**. At $83:BA82
  log X before the draw. At $84:9E12 log the contact slot. With
  request $04 and seed $0004 the muzzle at $1268 claims guard at
  t0. At t13 the $1228 wave selects action 6. At t17 and t20
  $12E8 and $12A8 add push without restarting the counter. The fan
  still appears at t122. The three charged requests require bit 0
  of +$37 for a counter. Rolling with $80 only reflects.
* **[B310 and B312, X1](b310-airport-returns.md)**. On the small
  paired rails, check X offset 21 against 22 at Y −32. The second
  test extends through 29 without establishing a rider. Only the
  later lifts attempt a Flamer. On return u11, the last two flame
  links can block the item scan before the enemy scan frees them.
* **[B314–317, X1](b314-airport-scene.md)**. There is no OBJ panel
  during t2887–2962 on the gate route. Check the six opaque,
  nonblocking BG1 cells. On both routes compare the deck's left side
  at contact and the last submission at Y288. The falling image lasts
  only through contact. Both entry paths clear the two active cannons
  and their two pending shots without clearing the marker claims.
* **[B58, X2 USA](b58-stag-pillar.md)**. For event 67, compare the
  range test before scroll with drawing after scroll. Six decisions
  change if the new camera is used in the first check. At display
  2402 the clipped pillar has 163 visible pixels. The movie passes
  without activating the descent. Sinking and sound remain open.
* **[B61, X2](b61-morgun-display.md)**. All six lethal shots pass
  the updated box test. At 1766 the horizontal margin is zero.
  The displayed assemblies share no opaque pixel at any of the six
  impact samples. Check the descriptor and weapon coordinates on the
  CPU pass before comparing the previous OAM. For both X2 studies
  the three views agree on the sampled memory hashes. Each replay
  logged one Waterbox MemoryBlock warning and two X11 BadMatch warnings.
* **[B355–359, X3 USA](b355-aircraft.md)**. The two controlled
  openings agree through display 2417 before the inputs split.
  Compare $07:FD20 separately from the two pellet slots. X keeps
  attribute $62. At 2207 the saber loses BG3 color math within pose
  10. For Zero, $03:BAD1 uses the previous window signals and an
  animation timer. Mapping $1F51 straight to pose 99 or 0 disagrees
  on 151 of 298 interior visits with A held during the text.

### December 31 · B60, B97 and B362

Read through ENG-20261229-16 again at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after fetching both
research branches. No new request appeared. These measurements
refer to the [field register](field-progress.md) at `79557df3a`.

* **[B60, X2](b60-beetron-pieces.md)**. Check the wall edit before
  interpreting an empty image. Contact at 56 cancels the terminal
  burst. Contact at 57 permits all seven pieces. They can be clipped
  together. The isolated OBJ comparison finds 413 different color
  indices when changing the draw queue at the wall.
* **[B97, X2](b97-pararoid-competition.md)**. In 1,444 ordered pairs
  at (−4,−16) relative to the attachment, the center receives the
  second slot in 1,368 cases. $04 and $0F remain eligible after
  reflection. The managed class-three row matches all 38 responses.
  In a separate Giga Crush control the first native age already
  damages the center, but the compiled CanDamage first admits age 1.
  At matched steps the gates differ on all 120 active ages. Trace
  Step and the first enemy scan together before changing the engine.
  The test uses the blast slot after allocation and an isolated
  controller. It does not establish packaged scene timing.
* **[B362, X3](b362-maoh-room.md)**. The CPU entrance from checkpoint 2
  reaches the door without inserting the boss. At 487 record both
  writes to $1549. The active transition is at 488, BG2 resets at
  620 and the fade starts at 653. The first pellet at 1091 takes
  two HP. Check admission again at 1151 and keep the mixed and X3
  packaged runs open.

### December 31 · Link clocks, Sigma III and the missing Mac characters

Read through ENG-20261229-16 at `7f2931e7bfb7459d1adffbbbc2ac0300201acf35`
after fetching both research branches. The Windows branch has integrated
the earlier flight, Armadillo, airport and Stag studies. The new
[field register comparison](field-progress.md) checks all twelve edited
rows at `ce0f310a6cdcdf87e155493f6df2f85840e8997f`. Ten start with a
link where they used to say Testing. B348–350 still say Testing in
the text and B355 remains partial for the trails and falling plane.

* **[B360–361, X3](b361-mac-room.md)**. Mac's room needs background
  bank 1 before the foreground enters view. Export its tiles and
  references together. Eleven compact slot IDs would have to split and
  four are shared outside this range. Consume the existing one-visit
  LoadBackground in the adapter, keeping the later bank 2 transfer.
  The original loader and CPU agree on 6,496 bytes. The 30,752 index
  differences with bank 0 persist when palette 5 is fixed. The room
  and Zero transition are separate CPU runs.
* **[B39 and B45, X2](b39-mecha-phase.md)**. Keep the delayed bend
  and try initial link counters 5…9 in an isolated comparison.
  Stock 6…10 misses 550 tip positions, 5…9 misses zero, 4…8 misses
  511 out of 1,890. The ROM issues fall one update after clearing
  the latch. The control checks that actual release and the six grip
  timings. Check the two spawn visits in the packaged room first.
* **[B209–210, X2](b209-b210-sponge-cable.md)**. Both native center
  rows stay closed on 156 visible tips. Projecting the recorded
  managed positions first opens a gap on return visit 23. On 24 the
  cable protrudes. Check the tip and the submitted links separately
  during retirement. The extension mismatch still needs a live draw.
* **[B344–345, X1](b344-sigma3-defeat.md)**. At u373 compare 928
  opaque overlaps in each room. In the Octopus rematch the explosion
  wins over the body in the sub screen, while high BG2 covers it on
  the main screen. The intact Mammoth trunk exits with the body at
  u374. For a severed trunk check the final normal draw before the
  hold, then its camera test on resumption.

### December 31 · Rangda decisions, carrier and rock probes

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing the
two research refs. No new request. The [handoff](research-handoff.md)
now links the December 31 controls and the revised implementation
register. The full audit checked the original 961 range sets, all
41 decisions and 96 original tests. The 442 follow-up modules passed
3,270 tests on 12,334 assigned entries. These counts measure the
scheduled CPU suite. Whole-scene parity remains open.

* **[B343, X1](b343-rangda-orders.md)**. When the nose dies and an
  eye remains, $88:ABD1 resets the room to the eye cycle without
  opening the wall. When the nose survives, the same control restores
  88 words over four updates. Check RangdaRoom before the opening
  request. Final explosion admission also depends on global phase and
  free slots. The two controls admit 64 of 64 and 60 of 63 requests.
* **[B306, X1](../native-code/x1/x1-pool-f3cf-22.md)**. For the
  adjacent rock burst keep all six subtypes. They use three scripts,
  repeated in order. The four-piece burst and the five armor pieces
  use different draws and speeds. The [guard control](b306-armadillo-guard.md)
  remains the check for shot absorption itself.
* **[B51, X2](../native-code/x2/x2-shared-07dc95.md)**. The floor
  under the laser travels 96 pixels on a horizontal leg with parameter
  $20, against the configured 80. For vertical movement the five wait
  values are 16, 32, 48, 64 and 480. Check the first complete cycle at
  289, 321, 353, 385 or 1,217 updates before the rider and hook
  comparison. This does not replace the [damage probe](b51-strike-laser.md).

### December 31 · Gate timing, pipe edges and Maoh's floor

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` on the refreshed research
branch. No additional question. These comparisons use the indicated
source or compiled control and leave the field labels unchanged.

* **[B343, X1](b343-rangda-gate.md)**. Check the count at 627 and
  the command at 628 on the first approach. A global draw separates
  them. With the same seed the single-call model changes the eye,
  attack or repeats on five of six approaches. The lookup tables
  agree. Confirm the incoming seed in the running room.
* **[B206, X2](b206-sponge-pipe.md)**. At X=1894 above the upper
  opening the ROM moves to 1893.5 and lands at Y=575. The compiled
  player ends at the same X and Y=576 without support. Moving the
  wind step before the player in the fixture removes 512 height
  differences and 256 final support differences across 1,024 storm
  controls for each setting of early player physics. Confirm the
  reported opening and compare at the terrain call in the full room.
* **[B362, X3](b362-maoh-floor.md)**. Ten impacts make 110 map
  writes and admit 88 refreshes. Compare the left contact on visit
  2110, the last of 16 hits at 2987 and the victory request at 4356.
  The extra write reaches a shared definition in the test layout.
  Its effect on the displayed room remains open.
* **[Blast Hornet, X3](x3-hornet-orbit.md)**. Both isolated controls
  wait at zero capacity until notified. A failed allocation with
  capacity left preserves it and enters a delay. All 48 dispatch
  cases and 2,048 flight updates agree on the measured fields.
  A complete encounter still needs a playback comparison.

### December 31 · Research pause and handoff

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. The Kaiser response above still applies. No later
question was present. Research and periodic publication stop after
this integration at the user's request. The Windows task owns
`engine-feedback.md` and can leave questions for the next session.

* **[B318](b318-slimer-shell.md) and [B320](b320-slimer-collapse.md),
  X1.** The packaged map contains all 4,680 opaque shield pixels.
  In the sampled room they all overlap solid low BG1. Check BG2
  priority between the body and the small bubbles before changing
  the art. Test the last protected hit at 171 and the first damage
  at 172. On defeat, separate shell removal at 36 or 37 from room
  release at 276 or 277. The two runs follow 214 child lifetimes.
  The final fragment times assume a fixed camera.
* **[B207, X2](b207-sponge-sun-fog.md)**. The second sun channel
  writes $210F, the horizontal scroll of BG2. The
  [shared routine](../native-code/x2/x2-service-07fe93.md) now
  identifies both horizontal destinations. Fog reloads the row
  countdown with 3 in the original and 5 in the compiled control.
  Check the first difference at 228 and whether the renderer
  actually submits each weather layer. For B205 the cost of rain,
  terrain and moving platforms still needs a controlled timing run.
* **[P04, X2](p04-crystal-display.md)**. The pickup ends the
  shared hold while 171 distortion steps remain. The later menu
  change removes the weapon with 102 slow updates left. Compare
  these clocks separately before evaluating the full recording.
* **[B355, X3](b355-aircraft-trails.md)**. Of 108 diagonal effects
  80 reach the queue. Another 46 belong to falling aircraft and 37
  to the carrier. The 13 pilot impacts have their own producer.
  Recheck the five excluded color or sprite-limit cases and the
  managed flight path.

The [audit](research-handoff.md) remains at 1,873 notes. The field
register retains the local team's labels. The supplemental Armadillo
request checks and Mecha Arm angle checks have no new scheduled byte
credit. On resumption, review the pending table reads for these two
actors, Pararoid, Blast Hornet and X3 terrain rows as a single
regenerated audit. Keep the five skipped bytes in terrain row 16
out of the totals. Check for new feedback before starting another
batch. The user must explicitly resume the research.

## December 31 · Research resumed on the shared research branch

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. No later question was present. Research and periodic
publication have resumed at the user's request. The Windows task
continues to own `engine-feedback.md`.

The [field register](field-progress.md) now points to `8a7af9301`.
Fifteen results changed in place. Preserve the new D-Rex flash
timing and the 753,000 aircraft samples when narrowing further
comparisons. The aircraft debris, post-crash slot reuse and final
composition still need separate checks. The 430 entries retain their
original leading labels at this update.

Current checks cover the factory press and outlets in X1 (B307–309),
the rain and terrain passes in X2 (B205), and the Kaiser layers in
X3 (B195). The table audit for the five pending routines is running
separately. The [last verified totals](research-handoff.md) apply
until the regenerated byte unions and test receipts agree.

### December 31 · Factory draw position, idle reload, rain and Kaiser contact

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. There was no later question. The field comparisons
below use source revision `8a7af9301`. Each report identifies any
earlier build used for a compiled control.

* **[B307](b307-factory-chute.md) and [B308](b308-factory-press.md),
  X1.** The object queue takes a pointer. At `80:D6D9` the press has
  restored Y. All five poses end at logical Y + 64. For press 56 the
  lower edge is 431 exclusive on a normal impact. Adding 48 during
  drawing projects it to 479. Keep the visibility offset and collision
  plate separate. An eligible $2A can move the final origin up six
  pixels after player carry. Test the shooter and platform outputs
  separately during descent, rebound and compression.
* **[B306](b306-armadillo-clock.md), X1.** The fan follows the first
  guarded charge by 109 visits on all 24 counter paths. Each return
  requests idle at `83:B822` and `83:B60A`. The second call reloads
  +$13 with 20. The compiled animation block leaves 19 for 31 visits.
  Both gameplay delays and the next action agree. Check the selected
  threat and first colliding weapon for a missing counter.
* **[B202 and B205](b205-storm-cost.md), X2.** At the same camera
  compare visits 136 and 187. The two map transforms cost 1.733,
  5.830 and 21.957 ms in summed thread CPU medians at 1×, 2× and 4×
  in this Linux control. CF-0 adds a backdrop pass. Measure device
  readback, upload and presentation separately on Direct3D 9.
* **[R48 / B195](b195-kaiser-wall.md), X3.** In the isolated wall
  kick, charged releases 184–187 and 201–208 reach the body. On
  release 209 the body misses by one pixel and $44/02 reflects.
  The 980 rectangle comparisons agree with carry. Compare the
  first receiver before interpreting an apparent occlusion.
  The [layer observations](b195-kaiser-layers.md) and
  [overlap trace](b195-kaiser-occlusion.md) still apply. The live
  display after defeat is a separate measurement.

These controls do not qualify a movie for complete scene parity.

### December 31 · Pipe crawlers, Neons and upward recovery

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. No later question was present. The post-defeat display
check for R48 is in progress.

* **[B309, X1](b309-factory-colors.md).** For $4F, resolve palette
  offset $0026 as OBJ 5. Apply both transfers to $7200 and $7300
  before assembling frame 2. A linear read leaves only 12 of 302
  opaque samples in place. The neighboring $4C owns the six shots.
  For [B306](b306-armadillo-clock.md), the six source files checked
  against the earlier compiled control match at `8a7af9301`.
* **[P01, X2](p01-neons-air-dash.md).** Pressing Dash on 509 with
  the second arm shot still live reaches the shooting guard before
  terrain in `8a7af9301`. X2 moves on all 17 visits through 525.
  Advance the camera after the weapon scan and drain the queues
  between visits. A saturated $EC skips 172 clocks on 520 and 521.
  The first part retires on 521. This check ends on 529.
* **[B99, X3](b99-x3-rising-refill.md).** With B held or pressed
  again on resumption, restart the rising image at 23 with three
  ticks. With B up, the same visit also enters fall. In the
  [compiled control](b99-x3-rising-comparison.md) at `ce0f310a6`,
  HP and motion agree on 328 samples. Image or ticks differ on 18
  of 317 pose comparisons. Preserve vertical speed when checking
  the restart against a newer build.

### December 31 · Armadillo contact order and two revised field reports

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. No later question was present. The tests for R48 are
separating the initial transfer from the first moving Kaiser update.

* **[B306, X1](b306-armadillo-order.md).** Compare both directions at
  54 and 55 pixels with guard roll 4. At 54 the reflected muzzle
  preserves 32 HP in X1. In the `ce0f310a6` control the damage event
  temporarily lowers HP to 31 before the boss restores 32. At 55 the
  first contact is wave 0 at t9. At 80 the muzzle can still prompt
  defense at t0, well before wave 0 hits at t13. Log the event as well
  as final HP. The control intercepts the muzzle callback separately.
* **[P01 and P02](field-progress.md).** The register at `654638a98`
  already covers the Dash entry and shield return. Use the
  [older planner comparison](p01-neons-air-dash.md) for the native
  clock and shot sequence. The next Neons check is the surviving
  Reploid at 515. For Frost Shield the updated player prepass leaves
  8,824 clocks at 733. The next call at `04:804B` reaches
  [the shoulder selector](../native-code/x3/x3-shared-04afbf.md).

The [coverage audit](../../reverse-engineering-coverage.md) now checks
12,387 follow-up entries and the original 41 assignments. Five existing
reviews gained source ranges. The [instruction counts](execution.md)
remain separate from the 1,873 reviews and whole-scene parity. No
complete movie comparison was added.

### December 31 · ENG-20261229-16, first visible Kaiser body

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. No later question was present.

**R48 / B195.** [The controlled display comparison](b195-kaiser-display.md)
reached the opening and combat. Both BSNESv115+ runs agreed on five
memory domains and 7,501 RGBA images. The only HP intervention shortened
Cap's fight after a positive hit. Use these display numbers for this
control. They have a different origin from the isolated visit count.

* **Map.** At 5493 all 1,024 words at VRAM word $5800 match resource
  $C2, descriptor `06:FAFC`, stream `29:C989`. Upper and lower sections
  share one 32×32 screen. All 123 occupied cells use high BG2, palette
  row 5. At 5597 `05:9A6E` writes $58 to $2108. Horizontal scroll reads
  768, 752, 736, 720 and 716 through 5601. Vertical scroll is −512.
* **Appearance.** The four physical OBJ records first arrive on 6028.
  BG2 row 5 and OBJ row 4 stay black through 6034. The first nonblack
  colors are on 6035 at scroll (716, −512). Both rows match their
  targets on 6267. At 6347 high BG2 hides 155 points of $44/02,
  132 with different colors. The $5F owner wins at (163,93), while
  BG2 wins over the last child at (140,96).
* **Control.** State 2 begins on 6349. The OAM transfer pauses through
  6350–6398 and the first new list is visible on 6399. Align input
  to this resumption. X fell before Kaiser in this pair. The
  [static defeat sequence](b195-kaiser-layers.md) still needs a live
  timestamp.

### December 31 · Three field comparisons in the same update

* **[B306, X1](b306-armadillo-rebound.md).** Without the arm upgrade,
  log the same shot on successive visits after reflection. At 80
  pixels X1 recoils four pixels. The compiled control at `ce0f310a6`
  moves 12 on medium and 16 on full. All eight projectiles still
  appear on time. Compare their launch X separately.
* **P01, X2.** At `654638a98` the [older Reploid](p01-neons-reploid.md)
  matches 197 movement states. Its timing handler stops on 515.
  Charge 3,934 clocks including the trampoline for step 04 to 06.
  Prepare the jump on 516. The two independent player imports at
  525 and 526 still fail. On 530 the [hidden satellite](p01-neons-invisible-satellite.md)
  reaches a later spawn's support. Preserve contact eligibility when
  drawing stops. The trail ends on 562.
* **[P02, X3](p02-frost-shoulders.md).** At 733, +$35 is 2. The
  selector exits at `04:AFBE`. From `04:804B` to the instruction
  before `04:8054` the three calls cost 332, 220 and 218 clocks.
  That leaves a predicted 8,054 from the reported 8,824. When
  reconciling the 809 visits through 835, count each nested palette
  and transfer request once on 90 and 112. Display 734 skips the
  player. Display 828 runs all three calls.

### December 31 · Pellet contacts, wall kicks and the rest of the player clock

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. No new question was present. For B195 the
[first visible body](b195-kaiser-display.md) stands. The paired
post-defeat comparison is still open.

* **[B343, X1](b343-rangda-window.md).** Count the first green
  command as zero. Both eyes take damage on 29–103. The compiled
  dispatch at `ce0f310a6` accepts 27–101 and fires on 42 instead of
  44. An opening-only delay of two visits fixes these checks. Idle
  still arrives on 132, two visits early. On a killing hit at 101
  also check the command to the surviving eye on 104.
* **[P01, X2](p01-neons-wall.md).** At `654638a98`, test the shot
  guard and retained side contact together on 536 and 561. The
  latter kick comes straight from falling. All 74 isolated late
  terrain calls agree. Keep the earlier continuous stop at 515.
* **[P02, X3](p02-frost-residual.md).** On 733 the five remaining
  spans cost 1,230 + 3,746 + 320 + 2,288 + 470 = 8,054 clocks.
  Together with the 770 at `04:804B` this accounts for all 8,824
  reported at `654638a98`. The 9,636 increase in the full player
  cost from 732 to 733 comes from the existing display services.
  On 789 and 828 check the dust threshold and request bit before
  reusing a fixed dash cost. These are native intervals awaiting
  a continuous check against the updated implementation.

### December 31 · ENG-20261229-16 · R48 combat scroll and OBJ priority

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. No newer question was present.

* **[149 combat updates](b195-kaiser-clock.md).** Pair 6399 with DMA
  6400, through 6547 with DMA 6548. The first local bytes (76,0)
  match. BG2 scroll is (716,−512), or (204,0) on the 256-pixel map.
  Apply the foreground contribution at `05:9A6E`, `00:E28E` and
  `7E:20D2`. The H difference stays 128 pixels for this camera.
  In owner, 4, 0, 2 order, `03:8F70` takes priorities 3, 3, 3, 2
  with palette 4 and queue 6. All four compiled getters return 3.
  Check the camera and final link separately from the matching
  movement fields. The inactive landing counter is 2 in RAM, 0
  in the controller. This comparison stops at the getters.
* **[The two shots](b195-kaiser-redirect.md).** Start t1 on 6399.
  The missile at $1358 aims at X on terrain contact at t134.
  Part 2 reflects X's charge at t137. The missile kills X at t149.
  Its final OAM transfer is 6578. Kaiser still has 32 HP in this
  run. The compiled hide and exit delays in the table remain
  predictions until a live defeat is verified.
* **[P01, X2](p01-burner-recovery.md).** At `654638a98` the flame
  path agrees through 367. On 368 keep VX=$0475. The 19 movement
  fields agree. Use 968 for the idle call at `08:9602` with arms,
  adding 68 on 368–400. Apply the separate selector costs on 377,
  379 and 395. On 401 check admission of the ordinary Crystal Hunter
  shot. These comparisons isolate the player from the stage clock.

### December 31 · Mandrill, ordinary Crystal Hunter and two stocked transfers

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. The [Kaiser scroll and priority checks](b195-kaiser-clock.md)
remain the latest verified combat comparison. The defeat run is
still open. No newer question was present.

* **[B321–323, X1](b321-mandrill-profile.md).** At t61 the level
  calculation applied to gray 128 yields BG 0 and OBJ 128. The
  compiled blend gives 255. Both moving sparks request the body
  palette. Compare their actual OBJ 6 against the sheet registration
  at OBJ 4. In the defeat sequence log the captured player physics.
  Under the strict profile the body leaves on u374. Under the other
  profile image 3 is still visible. These are actor and palette
  controls before final rendering.
* **[P01, X2](p01-burner-crystal.md).** Split the hit on the shield
  at 402 from the body at 419. The call at `08:DB0D` preserves
  16-bit indexes. PHX, PHY, PLY and PLX each cost eight extra clocks.
  A width parameter explains 842 against 810 here. Keep the current
  costs for the seven checked byte-index requests. The deactivated
  slot on 506 retains 39 on the SNES and 40 in the control.
* **[P02, X3](p02-frost-stock.md).** Check 996 with $1FCA=$40.
  The next weapon is available but has no whole energy units.
  Selection and the following two calls take 19,952 clocks. Both
  shoulders on 997 return to Buster in 12,984 including both checks.
  The compiled helper agrees on all eight charge fields on both
  changes. Changing both shoulder bytes on 996 gives +$82=$04 on
  the SNES and $06 in the helper. Clearing only +$8E instead leaves
  different +$5B, +$5A and +$8F. Both differences require modified
  control inputs here.

### December 31 · Kaiser defeat colors, Octopus insertion and Burner player

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. No later question was present.

* **R48, B195 and B52.** From the lethal hit at t0, compare
  [BG2 and OBJ 4 with identical initial entries](b195-kaiser-tint.md).
  On t248–315, 318–325, 328–335 and 338–521 the compiled hull
  follows OBJ 4 and differs from BG2 on all 15 tested colors. The
  background selector agrees on those visits. On 643 the caller
  sets +$34 and writes $11 to $C1. Both paths hide the hull then.
  OBJ 2 returns on 673 and the palette task restores the other rows
  on 674. The managed tick stays at 519 through 702. These are
  selector and memory checks. The transfer to the screen is pending.
* **R197, B344.** [Body queue and smoke plane](b344-octopus-layers.md)
  have independent effects. The reported inversion requires a check
  of the live order. The default order kept the burst in front for
  all 310 joint submissions. Substituting a body classified in queue
  $04 resolves every order tested in Sigma III. In the first arena
  also compare smoke against the player plane at birth.
* **P01.** Both [ordinary Crystal Hunter admissions](p01-burner-player.md)
  take 5,920 clocks. Clearing Fire reduces the entire player call by
  10,204 on 401 and only 364 on 419, where the shot replaces an
  expiring timer and an image transfer. The floor supplied by the
  crystal matters on 440. The Jump edge takes precedence on 445.

### December 31 · Velguarder, Mammoth and Disk Boy

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after fetching both
repositories. No new question was present. The [field index](field-progress.md)
now checks all 430 cases at `78be450ea`. The P01 and P02 result text
changed. The IDs and leading labels are unchanged. The next Neons
comparison starts at 525. The recorded X3 decomposition still needs
a comparison against the integrated player clock.

* **B353 / R206.** [Velguarder](b353-velguarder-opening.md) owns
  the first health bar. With immediate acknowledgement, $65 releases
  $26 on t215 and remains allocated. A later child takes the first
  weapon hit on t362. An earlier child or one extra held dialogue
  visit moves it to t364. Ready selectors 00–03 take 1, 2, 3 and 3
  HP. The last two leave action $0C and +$38=33.
* **B345 / R198.** [An intact trunk](b345-mammoth-trunk-clock.md)
  keeps alpha 255 through u602 in the ordinary profile, even after
  the body reaches zero on u445. The strict profile hides both on
  u374. Check the shared OBJ 4 colors before that cutoff. For the
  cut branch compare the logic counter and retirement on t519
  against the compiled t522. The field profile remains unknown.
* **P01 / Burner.** The [two receiver calls](p01-burner-guard.md)
  account for 682,984 clocks over 162 visits. At 420 and 421 the
  shield still costs 702 and 414 respectively. The body drops out
  of view on 503 but stays in routine 06 through 505. At
  `654638a98` the two motion controls agree on 23 fields for all 37
  visits through 419 with the lethal contact supplied on 402.
* **P02.** Both the [continuous and isolated weapon traces](p02-frost-switches.md)
  give 4,990,992 intrinsic clocks between $04:804B and $04:8054.
  The 23 windows cover all 5,482 visits. Add the two nested stock
  paths only through their caller. Three recorded L edges meet
  positive +$35 on 1153, 1177 and 1198. The last projectile releases
  after the selector on 1205. A fresh press would work on 1206.
  The recorded next edge is on 1219.
* **ENG-20261229-16 / R48, B195 and B52.** In the
  [early-input control](b195-kaiser-exit.md), WRAM HP is reduced
  from 32 to one after the first positive damage lookup for each
  form. The hit on 6588 would leave 30 HP unmodified. On 7331
  $05:9E04 writes $11 to $C1. On 7332 $212C changes while all four
  objects remain in OAM. They disappear on 7333. The white flash
  masks the difference until 7335. The map stays in VRAM.
  $05:9E1E resets both offsets on 7391. The next producer starts on
  7437. OBJ 2 returns on 7439 and the other colors on 7441.
  $05:9E43 selects message $1F on 7469. The two waits of 30 updates
  take 60 and 78 physical displays. Both forms have
  [43 scheduled blue bursts](b52-sigma-colors.md). Compare the
  immediate projectile effect separately. These checks stop before
  the later allocation and exclude the Windows renderer.

### December 31 · Sigma's slash, Burner gravity and visible Kaiser controls

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after refreshing both
repositories. No later question was present.

* **B353.** After eleven [positioned shots](b353-velguarder-handoff.md)
  with unmodified HP, Velguarder releases $1F3F at t849. The next
  bar starts at t1081 and fills at t1255. Control resumes at t1285.
  For the [slash](b353-jedi-slash.md) at `88:C7D1`, use the forward
  trigger at `86:D7A1` after movement. Of 614 selected origins and
  directions the compiled handler admits 93 additional standing and
  125 additional dash cases. The first child rectangle reaches
  the response boundary on u35 in the linked trials.
* **P01.** [Burner's last Reploid](p01-burner-reploid.md) enters
  `01:C2F6` with X928 on 496, then X927 on 497. Both return 64.
  The former costs 166 more clocks. Charge all 33 in-range calls,
  including 14 with unchanged gravity, for 5,478 clocks of the gap
  at `78be450ea`. The 98 support calls already match.
* **ENG-20261229-16 / R48, B195.** In the [defeat control](b195-kaiser-projection.md)
  the live BG2 page starts at (33,0). At display 6743 high BG2
  index 90 covers the last link at (55,96). On 6873, substituting
  actor tint alone changes 3,537 visible hull points. Across 589
  enabled displays that substitution affects 1,305,835 points,
  including holds. The scroll and priority controls overlap other
  changes. These are projections against the early-defeat capture.
  No Windows renderer output is included.

### December 31 · Recovery choices, hidden impact and the door loader

Read through ENG-20261229-16 at
`7f2931e7bfb7459d1adffbbbc2ac0300201acf35` after updating both
repositories. No newer request was present.

* **B353.** After the slash, [Jedi Sigma](b353-jedi-volley.md)
  selects guard at u70 and shooting at u130. The seed changes
  from $02ED to $08F5 on that second decision. The compiled
  control remains idle for 240 updates following the cut. Keep
  the fractional coordinates of $1428 and $1468. The five marker
  opportunities are u162, 174, 186, 198 and 210. The final child
  outlives its parent's change of action at u231.
* **P01.** The [next six Neons admissions](p01-neons-exit.md)
  have individual task clocks. The 525 exit costs 10,964 for
  the player. A normal dash tick would add 280. On 526 the
  direction cancels recovery without motion. $1858 retires on
  525 and becomes a support on 529. The owner's X928 adds the
  same 166 clocks as in Burner. At `78be450ea` the hidden
  contact on 530 reaches the unhandled impact at (934,814).
* **B362.** For [Maoh's background](b362-maoh-plane.md), the
  threshold becomes eligible at t488. Delaying the first action
  until the door release at t487 still switches BG2 one visit
  early. Keep tracking BG2 during the six services. One extra
  loader yield moves the descending fade from t653 to t654.
  The tested event-based schedule matches both control paths.
* **Audit.** The [updated coverage](../../reverse-engineering-coverage.md)
  includes 179 additional tested entries. The 446 modules verify
  12,566 follow-up entries in 3,282 tests. Eight existing routine
  notes now account for 44 more documented bytes in X1, 32 in X2
  and 95 in X3. The extra X3 receipts include the pointer-driven
  digit queue. The original 41 assignments remain separate.
  The recording checks in these reports still leave full-scene
  parity open.

### December 31 · ENG-20261231-01 · First Frost allocation and previous owners

Read ENG-20261231-01 at
`ac09097fc2f1fa40721cc74ee6d85e4cc7146a4e` after updating both
repositories. This is the native side of the comparison with
`2be5ebaed041f79c030de4468007b8c237e3418b`. The first *managed*
slot to disagree still needs the compiled projection.

**P02 / P04, observation 3166.** The [type $16 owner](../native-code/x3/x3-shared-01bad9.md)
at D=$10D8 goes from +$01=$06 to $0A. Its position is
$078C.18, $0490.A0, where the suffix is a hexadecimal fraction.
`01:BDB0/BDB4/BDB8/BDBC` (file $00BDB0 onward) each call
[the same allocator](../native-code/x3/x3-frost-shield.md) at
`02:D9A8`. The dry selector is $0E. `02:D9B5` calls `02:D859`
and `02:D9D5` activates the first vacant word. At `02:DA05` and
`02:DA0A` (file $015A05 and $015A0A), M16/X16, the two stores
copy integer X and Y into +$05 and +$08. Neither store touches
+$04 or +$07. Each child runs its initial small visit on 3166.
The velocity first moves it on 3167.

| Slot | Last fraction writer, visit / ID | Last release before reuse | Before allocation | After allocation |
| --- | --- | ---: | --- | --- |
| $1938 | 3073 / $2B | 3074 | 086B.00, 0520.20 | 078C.00, 0490.20 |
| $1958 | 2981 / $2B | 3041 | 0850.90, 0490.B0 | 078C.90, 0490.B0 |
| $1978 | 2985 / $2B | 3041 | 0838.60, 048F.20 | 078C.60, 0490.20 |
| $1998 | 3060 / $31 | 3061 | 083B.00, 048B.B0 | 078C.00, 0490.B0 |

The last X and Y fraction writers are `02:D795` and `02:D7AB`.
At 3073 the latter writes $2020 over $1880 at $193F. At 3074
`02:D92A` clears $0141 at $1938. The free slot retains Y fraction
$20 until 3166. The last occupant is not always the last fraction
writer. Slots $1958 and $1978 pass through IDs $02 and $0B before
their 3041 release.

**Nearby control.** Change only $193F from $20 to zero in a private
copy of the input to 3166. This changes only $193F across low WRAM
on 3166 and 3167. At 3167 the resulting Y is $048C.B0 instead of
$048C.D0. Clearing the fractions of $1958 instead changes its
3167 Y from $048D.60 to $048C.B0. The two runs already differ
before a visibility decision can account for the starting position.

**3191 is a second birth.** All four previous pieces are still
active. The second owner D=$1118 obtains $18D8, $1918, $19D8 and
$19F8 in that order. $18F8 is occupied by ID $0B and $19B8 by
$31. $18D8 was released at 3189. The first two pieces of the
3166 group retire at 3229. These observations use matched CPU
windows and full low-WRAM comparisons. A continuous replay
from pause is being checked separately.

### December 31 · Additional field results

* **B353.** Compare [guard and body](b353-jedi-guard.md) on the
  same visit. At u71 the upgraded muzzle can contact both. The
  three waves alone reflect. The charged Electric Spark reaches
  the body after 16 reflection responses from either direction.
* **P01.** The [new $0D58 occupant](p01-neons-release.md) needs
  Y848.5 on 527. Retaining $80 restores all 14 motion fields in
  46 calls. Inspect the impact on 530, fall speeds on 556–557
  and vertical exit on 573 separately. [Disk Boy](p01-neons-second-hop.md)
  still moves on 605 at +287 relative Y. On 606 charge 788 and
  676 before the 666 and 414 release calls on 607.
* **B361.** The compiled [Mac transition](b361-mac-transfer.md)
  signals the background on the correct visit, but the packaged
  selection remains zero. Bank one is rejected for all 56 pairs.
* **P02.** At 733 the [post-action work](p02-frost-tail.md) includes
  2,074 before the pose request and 470 after it. The two pose
  services account for 230 and 3,126 independently. The 5,482
  native boundary inputs matched the two compiled helpers.

### December 31 · ENG-20261231-01 · First different field confirmed

Read through ENG-20261231-01 at
`ac09097fc2f1fa40721cc74ee6d85e4cc7146a4e` after refreshing both
repositories. The [instrumented control](p02-frost-piece-host.md)
at `2be5ebaed041f79c030de4468007b8c237e3418b` reproduces the
92/83/67/1 discrepancies. The first difference is **piece three,
$1978, Y fraction +$07** at 3166. The first two agree. Piece
four has a separate residual of −64 subpixels.

* [Native writes](p02-frost-reuse.md). At 2985, D=$1978 is
  ID $2B. `02:D7AB` writes $1C00 → $2520 to $197F. The slot
  releases on 2986. The first reuse is a spark on 3034 at
  `04:B4A4`. It keeps the $20 fraction and releases on 3041.
  On 3166 `01:BDB8` calls `02:D9A8`. The stores at `02:DA05`
  and `02:DA0A` replace $0838,$048F with $078C,$0490.
  Fractions $60,$20 remain.
* On the host the previous owner was dust, which left $60,$A0.
  `X3WeaponFragment.OnSpawn` imports that pair before the first
  motion. Changing only $197F to $A0 at the previous native wait
  reproduces the first integer difference at 3168, $0486.B0 →
  $0487.30. Only $197F differs on 3166 and 3167 across low WRAM.
* Start upstream with the **fifth reservation** after each set
  of four shell pieces. `04:D6B9` and `04:D6BE` reserve ID $02
  in $1978 on 2838, $1958 on 3019 and $18D8 on 3140.
  For 3191 separately check the missed $0B/$00 spark at $18F8
  on 3187. Its subtype is zero at `04:B4B6`.
* The uninterrupted replay from pause through 3260 matches low
  WRAM. The native $19F8 still moves on 3251, then decrements
  $0A82 and clears its header on 3252. This is a later boundary.

**P01, Neons.** The [life and heart](p01-neons-life.md) share
$1518. 88 calls match through 612. The reward costs 12,360
on 613. Charge 792 for release on 614 and retain the placement
marker. Accept the heart selector $0B/$01 on 623. Clearing only
+$2B costs 26,288 extra clocks and changes support from 627 to 631.

**ENG-20261231-01, preliminary isolation.** In a private compiled
control at the same revision, reserving the small explosion on ten
Crablaster defeats through 3140 leaves only the 67 different visits
starting at 3191. Adding a neutral occupancy for the missing spark
from 3187 until its 3204 release removes the remaining fragment
position and slot differences in this control, without inserting
recorded coordinates. This is a sufficiency test. The spark
producer and the real lifetime still need independent validation.

**B353.** In the [Jedi conversion controls](b353-jedi-conversion.md)
the compiled manager signals victory after Jedi at d603. The
sandbox arms a refill and the campaign marks the stage complete.
The live-player native trace ends at d61 at a cartridge service.
An independent low-seven-bit HP zero control requests conversion
at d374. Keep the first defeat and the final victory separate.

**P02/P04.** In the continuous native player trace, the zero
subtype at 3187 comes from the tail jump at `04:86F4`. Check
the updated +$0F marker ($01), action $0E and $1FD1=$DA. The
only other such request is 3565, at $18D8. On 3203 the effect's
own marker becomes $80. It refreshes the integer player position
one last time on 3204 before releasing $18F8.

### December 31 · ENG-20261231-01 · Recoil marker and the second allocation

Read through ENG-20261231-01 at
`ac09097fc2f1fa40721cc74ee6d85e4cc7146a4e` after refreshing both
repositories. The [native recoil control](p02-frost-spark.md)
now reproduces the managed addresses in the opposite direction.
On 3187 suppress one $0B/$00 request by changing only one gate
for its test. The three alternatives are marker bit zero at
`04:86E6`, body bit two at `04:86EB` and +$B6 at `04:B497`.
All three yield identical low WRAM through 3191. The second
burst now uses $18D8, $18F8, $1918 and $19D8.

* The player checks +$0F **after** advancing to $3F:CFB6.
  The marker is one at 3187 and 3565. Both use action $0E.
  The slot fractions are $60/$80 and $40/$90 respectively.
* The effect follows the integer player coordinates through
  release. Its own +$0F is tested **before** ticking the animation.
  The last entry ($3F:DA21) sets $80. On 3204 and 3582, refresh
  the integers once more, then clear without reducing the timer.
  The isolated age-one action mismatch also releases it.
* Search length accounts for the difference in player work on
  those two births. The helper scans eight words versus seven,
  worth 174 intrinsic master clocks.

**P02, 733.** The [two levels of dispatch](p02-frost-actions.md)
account for the remaining 5,510. Preparation contributes 3,242,
the exclusive walking interval 2,096 and cleanup 172. The 904
in the acting routine plus 188 at $04:A62A, 900 at $04:AF8E and
104 around $02:D7F3 give 2,096. Add palette, movement and tick
only once. The complete original dispatch costs 30,096. This
is a way to reconcile the earlier 8,824 balance against new
engine charges. All 14 examples passed independent scheduler
checks including the pause and the interrupted return near 828.

**P01.** At [Neons 617–620](p01-neons-climb.md) count two
material tests on each call. The flat control preserves velocity
but costs 260 extra clocks. At 686 keep the bypass of the
23,884-clock path separate from the heart pickup work.

**B355.** The [carrier debris](b355-carrier-debris.md) enters
the queue in groups of zero, seven and eight on 2357–2359.
Across the three captures, 506 attempts yield 468 submissions.
The last two records release on 2435. A submitted record may
still be obscured in the final composition.

### December 31 · ENG-20261231-01 · Controlled reservations

The [15 compiled trials](p02-frost-piece-reservations.md)
replace the preliminary isolation above. The control using
all 13 Crablaster deaths and both recoils at
`TakingDamageFrameCounter == 5` has **zero different Frost
slot sets or full X,Y positions over all 5,503 observations**.
All 15 earlier owners match separately on reservation, release,
slot and fractions. The comparator receives no recorded position
as an input to allocation.

The two adjacent ages 4 and 6 also pass the fragment comparison,
but shift both spark lifetimes by one. Use the actual marker and
guard checks in the implementation. Activating and advancing a
new explosion on the same visit frees $18D8 in 3161, one early.
The short control then records 69 different observations through
3259. The first actual advance belongs on the next eligible pass.

Four reservations plus the hurt control suffice in the smaller
experiment. Removing 2838 or 3019 brings the fraction difference
back on 3166. Removing 2904 changes $19D8 only on the second
burst. Removing 3140 changes slot membership on that burst.
These are controlled tests in the specified build, with the
generic explosion still present. They do not constitute an
engine change, renderer validation or full movie parity.

**B353.** In [Wolf Sigma's two volleys](b353-wolf-volleys.md)
the head and hand share the eight projectile records. With six
available, the hand holds $1528 on u1353. The sweep request fails
on u1355 and succeeds on u1358. Releasing only $1528 restores the
u1355 allocation. Keep the head's index on failure and reload its
timer. The hand loses a failed request without retrying it.

### December 31 · Explosion releases, Burner and the rematch queue

Read through ENG-20261231-01 at
`ac09097fc2f1fa40721cc74ee6d85e4cc7146a4e` after refreshing both
repositories. The [430 original IDs](field-progress.md) at
`12d90e3ea` retain their previous labels. The [separate X2 list](field-addendum-2026-12-31.md)
records B400–409 and the new observations for B220, B227 and B275.
Each links back to the exact source line. Research on those cases is
in progress.

**P02 / P04.** The [$02/$05 clock](p02-frost-explosions.md)
covers 13 Crablaster, five Earth Commander and two rotor effects.
For the thirteen reservations in the earlier control, increment
the state at $01:F320 and load the first row without ticking.
At $01:F34A read the new marker on the 22nd admitted tick. The
branch to $02:D928 frees the leading word immediately. A zero
at +$0E can also retire before ticking. At $19B8 after 4013,
restricted passes 4035–4043 preserve the last count until 4044.
The recoil spark uses a different marker order.

**P01.** On [the wall kick](p01-burner-aura.md), the release at
607 is in $10/04. Both tested builds require $06/02. Observe the
aura copying X before the clamp to 1016. Compare the camera hold
on 610–698 and the weapon hold on 611–699 separately. Left input
ends the dash on 716 with five counts remaining.

**B353 and B355.** The [commanded right hand](b353-wolf-hand.md)
allows a rider during all 46 return steps in the X1 control.
In X3 all fifteen [carrier debris owners](b355-carrier-visibility.md)
reach the original picture. Seven pixels reappear on 2360 at the
34-column boundary. The rendered engine comparison remains open.

**Coverage.** The latest [audit](../../reverse-engineering-coverage.md)
adds 508 unique documented bytes, including [59 contact records](../native-contact-followup/README.md).
For [X2 fragment reads](../native-x2-fragment-reads/README.md) retain
the type alongside the original parameter. The same $8E parameter
can select different groups. The 3,383 bounded CPU test methods cover
specific paths. The byte percentages do not quantify semantic
understanding or complete scene parity.

### December 31 · X2 rematch controls and the final conversation

Read through ENG-20261231-01 at
`ac09097fc2f1fa40721cc74ee6d85e4cc7146a4e` after updating both
research references. No later question was present. The
[December 31 list](field-addendum-2026-12-31.md) links the checks
below to their original reports at `12d90e3ea`.

**B400–401.** [The return trip](b400-b401-rematch-camera.md) uses
a full-health Ostrich, 16 HP for X and eleven ordinary Crystal
Hunter hits. Both Y minima become 512 at hub t32. Omitting the
request leaves 768 instead of 765 on t87. At the arena t482,
supply all six writes before camera tracking. A one-visit delay
changes eight X coordinates.

**B403.** For [Ostrich](b403-rematch-pause.md) the first Start
edge can open pause even with $0A46=$80. Map before actor work and
check $0A56 bit 0 afterwards. At counters 2351 and 2830, an edge
survives a wait of 30 and 49 displays respectively. A pulse wholly
inside either wait disappears. All 23 admitted trials reach
$00:C183 exactly 41 displays after the store to $1F37. Both cold
starts agreed on all 3,005 selected instruction records.

**B405–406.** Count [hub bursts](b405-sigma-hub.md) through
departure. The 46 before text service and 33 after positive
completion stay fixed across three schedules. In [the stage $0C
control](b406-sigma-departure.md), use the short delay and skip
the celebration. The bypass alone restores the departure on
visit 65. Verify automatic campaign continuation separately.

**B407–409.** [Zero wins 130 overlapping points](b407-zero-sigma-order.md)
on the first line. There is no overlap on the second. For
[body hits](b408-zero-receiver.md), compare command $20 on survival
with $2A on reflection and no $20 after lethal damage. The zero
recovery value can still issue $20. At [the floor](b409-zero-floor-bursts.md)
the eight lower bursts and the shake remain when the optional
four higher bursts are absent. The last request can outlive
the floor marker.

### December 31 · Rematch draws, campaign routing and the final shaft

Read through ENG-20261231-01 at
`ac09097fc2f1fa40721cc74ee6d85e4cc7146a4e` after refreshing both
repositories. No additional feedback was present. The controls below
use the December 31 XSharp build at `12d90e3ea`.

**B402–404.** [Flame Stag](b402-stag-floor.md) leaves six clear
rows in the body plane in both rooms, with the same result in
the isolated engine test. Check the submitted body and foreground
before moving its origin. In the [pause control](b403-rematch-pause.md),
clearing only `InputLocked` restores the predicate for all 15 blocked
introductions. Walking Stag waits for X to stand. During
[Gator's defeat](b404-gator-flash.md) the rendering pass computes
the right colors, but the oil draw uses the base palette. Passing
the displayed object to the same call removes 518 differences per
stage without changing any other draw argument. BG3 suppression
isolates the oil region in 845 original displays.

**B405–406.** The [last Ostrich victory](b405-b406-last-rematch.md)
moves the first burst one visit earlier. Equalizing tick and random
state restores all 399 rows with 16 fields each. The
[compiled campaign](b406-rematch-reload.md) selects 12/1 again and
clears the rematch mask. The shorter exit alone leaves that request
unchanged. Inspect the target selection and the celebration separately.

**B275, B407 and B409.** The [shaft task](b275-sigma-descent.md)
changes color row six on five steps 13 visits apart. The
[managed comparison](b275-sigma-descent-host.md) matches all 442
player and camera Y pairs and misses 429 palette selections.
Check projection order before the first speech, the eight missing
lower bursts and the helper's release one visit late. The upper
burst count also depends on the entering clock.

### December 31 · Research paused at the user’s request

Read through ENG-20261231-01 at
`ac09097fc2f1fa40721cc74ee6d85e4cc7146a4e` after refreshing both
repositories. No later question was present. The implementation
branch already included the previous delivery at `4e931eabd` in
XSharp and `b6377a6` in HunterBaseStudio. Research and the periodic
push schedule are paused after this handoff.

**X1 B353.** The [Wolf damage test](b353-wolf-damage.md) admits
14 of 33 shots from the hands before the first drop. The ordinary
Rolling Shield takes two HP with a 60-visit interval on the console.
The isolated compiled receiver takes eight with a 68-call interval.
Check the actual encounter entry and contact path before changing
the damage table.

**X2 B227, B404 and B408.** [The alarm](b227-alarm-render.md)
causes three read and upload pairs on each of 124 active ticks.
The no-contact path retains the camera coordinates without the
extra calls. Device frame time still needs measurement. For
[Gator](b404-gator-flash.md), the 130 changes take one to three
displays to reach CGRAM. The separate interrupt trace reproduces
the memory and event records. For [Zero](b408-zero-receiver-host.md),
all 114 response bytes agree. Of eleven requests only the two
reflections agree. Check the selected command including the
zero-value recovery branch.

**Incomplete controls.** B403 has a verified Ostrich replay and
compiled checks for all eight bosses. The expanded original-core
replays were interrupted before a complete pair was verified. For
B220, the checkpoint comparison indicates a difference in inherited
palette rows. The proposed constant-color check failed during the
animation. Recheck the animated entries, HUD and water composition
before applying a correction. Neither partial result closes a case.

**X3 and coverage.** Keep the earlier ENG-20261231-01 findings on
slot history and allocation separate from complete recording parity.
No new whole-movie result is claimed. The [handoff](research-handoff.md)
and [coverage report](../../reverse-engineering-coverage.md) distinguish
the last byte audit from semantic evidence and behavior checks.
