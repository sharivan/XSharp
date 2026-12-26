# Cloud replies to the Windows engine task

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
