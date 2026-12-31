# X2 B405–406 · The final Ostrich fight changes the hub effect clock

**Carry the running logic tick and random state through the transfer.**
After an actual last fight, the first burst is one visit earlier than in
the [B405 reference](b405-sigma-hub.md). The hub schedules five shake
requests instead of six and the first point moves from (518,958) to
(486,1021). Both paths still issue 187 bursts, start the message task
on visit 117 and finish the observed stage scan on visit 398.

Replacing only the incoming logic tick restores the original schedule.
It leaves different positions. Replacing the incoming random word as
well reproduces every recorded field on all 399 reference visits. These
two inputs are sufficient for this measured pair of histories. The tests
do not establish that every other route is independent of other state.

## Last victory and return

Use the project X2 USA image and the [B400–401 camera route](b400-b401-rematch-camera.md).
Immediately before transferring from the entrance into the hub for the
first time, give $1FD9 the seven earlier clear bits $BF. This leaves
Overdrive Ostrich available. Both the hub and the arena transfer retain
$BF. The seven earlier fights are outside the fixture. This replaces
B405's direct supply of $FF with the actual last fight and return.

Room visit indices reset at each new room. The player enters the
Ostrich battle with 16 health against 32. Movement, equipment and fire
inputs yield these eleven damage observations, written as arena visit
and remaining enemy health.

552→29, 754→26, 815→23, 959→20, 1020→17, 1163→14, 1223→11, 1364→8, 1424→5, 1565→2, 1626→0.

X keeps 16 health. As in B400–401, the projectile bridge supplies five
integer division results and the separate defeat-task status schedule is
fed back at its measured visits. On arena visit 2270, D=$0D18 and DB=$06
at all three observed writes. The boss first selects checkpoint one,
then publishes $80 at $1F36. Only then does the bit-set instruction
append $40 to $BF. The stage chooses phase $0E with the new $FF mask in
place. The transfer starts with D=0, S=$01FF, DB=$06 and 8-bit A/X/Y.
No subsequent mask, stage, position, checkpoint or player action is
supplied to the principal run.

At hub release X is at (512,768), camera (384,768), with checkpoint one
and the full mask intact. Define **t0** as the first gameplay pass here.
Use the B405 Start schedule and the same slot-three message worker. The
stage itself receives no pad input. The window request still occurs at
t24, now on logic tick 133. The next pass sees
tick 134. Its two displacement draws are
102 and 253, measured from
the lower coordinate bounds (384,768). Tick parity explains the immediate
allocation. The grant never emits a burst during the requesting visit.

## Clock and random-state controls

The three middle rows fork the same **post-battle** arrival before t0.
Substitute the reference byte at $09CC, the reference little-endian
word at $09D6 or both. The last row reruns the independent B405 route.
First and last refer to birth visits, not the lifetime of a visible effect.

| arrival | $09CC decimal | $09D6 hex | first | first world X,Y | last | shakes | camera Y after t398 |
|---|---:|---:|---:|---|---:|---:|---:|
| Last fight | 108 | FFA7 | 25 | 486,1021 | 397 | 5 | 790 |
| Clock only | 139 | FFA7 | 26 | 637,964 | 398 | 6 | 784 |
| Seed only | 108 | 9459 | 25 | 585,902 | 397 | 5 | 790 |
| Clock and seed | 139 | 9459 | 26 | 518,958 | 398 | 6 | 784 |
| B405 reference | 139 | 9459 | 26 | 518,958 | 398 | 6 | 784 |

- With incoming 108, shake requests occur at t83, 147, 211, 275 and 339.
  With 139 they occur at t52, 116, 180, 244, 308 and 372.
- In every run, 46 births precede the text worker, 83 occur while it
  runs, 25 occur during the window close and 33 from positive completion
  through the last stage pass.
- Relative to (512,896), ties count rightward and downward. Quadrants
  below use upper left, upper right, lower left, lower right. Early
  releases at ages one and two follow a missed visibility check. A
  normal release has age 22. Live slots are counted at the cutoff.

| arrival | X bounds | Y bounds | quadrants | early 1 / 2 | normal | live |
|---|---|---|---|---|---:|---:|
| Last fight | 384–638 | 768–1021 | 40 / 42 / 57 / 48 | 0 / 2 | 174 | 11 |
| Clock only | 384–638 | 768–1023 | 47 / 53 / 50 / 37 | 0 / 2 | 174 | 11 |
| Seed only | 384–638 | 769–1023 | 39 / 45 / 45 / 58 | 1 / 1 | 174 | 11 |
| Clock and seed | 384–639 | 769–1023 | 44 / 54 / 41 / 48 | 0 / 5 | 171 | 11 |
| B405 reference | 384–639 | 769–1023 | 44 / 54 / 41 / 48 | 0 / 5 | 171 | 11 |

## The player clock is stable

All five runs agree on the gate phase, busy byte, window state, task
state, worker visits, program fetch count and the stage exit tuple on
every visit. The worker releases at t282, the window finishes at t332
and the stage promotes variant four at t333. On the **last fight** path,
the additional [B406 player replay](b406-sigma-departure.md) again sees
a delay of 32, no celebration request and no pose. The
rise moves 21 times. At t398 the room timer is 415,
Y is 719+98/256 and $1F36=$FF.
Checkpoint one remains unchanged. This is a CPU fixture with the same
loader waits, queue stubs, message scheduling and final stop boundary as
B405. It does not cover the next campaign load, rendering or hardware
frame counts.

For an engine comparison, record both inherited values at the **release**
of the final transporter. A replay that seeds the point generator
correctly but restarts the effect clock can still get both the shake
schedule and the positions wrong. The first burst on t25 is a useful
counterexample to a fixed two-visit delay after the window request.
These controls make no new assertion about the compiled renderer.

## Executed instructions

The offsets refer to the headerless image. The selected sites require
the stated widths in the trace. The earlier B405 and B406 pages contain
the two dispatch tables, the message slot and the remaining player gates.

| bus / ROM | A / X,Y bits | decoded instruction | observed role |
|---|---|---|---|
| `08:F095` / `047095` | 8/8 | `JSL $08E2DF` | D=$0D18. Query the rematch condition as the Ostrich retires. |
| `08:F099` / `047099` | 8/8 | `BEQ $08:F0A8` | Z set selects a rematch return. |
| `08:F0A8` / `0470A8` | 8/8 | `JSL $08E2F1` | Enter the shared return routine before setting this boss's bit. |
| `08:E2FA` / `0462FA` | 8/8 | `STA $1FB4` | Select the hub checkpoint. |
| `08:E2FF` / `0462FF` | 8/8 | `STA $1F36` | Signal a room transfer with bit seven. |
| `08:F0AC` / `0470AC` | 8/8 | `LDA #$40` | Supply the Ostrich completion bit. |
| `08:F0AE` / `0470AE` | 8/8 | `TSB $1FD9` | OR A into the rematch mask. Z set against the old mask means this bit was clear. |
| `00:9932` / `001932` | 8/8 | `STA $D2` | D=0. Consume the negative signal by selecting stage phase $0E. |
| `2A:EFCF` / `156FCF` | 8/8 | `BIT #$04` | D=$1518. Test the grounded bit at $0A03. |
| `2A:EFD6` / `156FD6` | 8/8 | `CMP #$FF` | Require all eight bits on the same visit as ground contact. |
| `2A:EFDC` / `156FDC` | 8/8 | `STA $01` | Latch phase two before holding X and requesting the window. |
| `2A:EFFA` / `156FFA` | 8/8 | `LDA $09CC` | The next visit reads the running stage clock. |
| `08:E126` / `046126` | 8/8 | `BIT $0008` | An even tick admits a point in this scene. |
| `08:E161` / `046161` | 16/8 | `JSL $08E0BE` | Pass the selected point to the small-slot service. |
| `2A:EFF2` / `156FF2` | 8/8 | `INC $1F36` | After the window, publish a positive signal in place of the room-transfer path. |
| `2A:EFF7` / `156FF7` | 8/8 | `STA $1FAE` | Promote the stage variant while preserving checkpoint one. |
| `08:B23F` / `04323F` | 8/8 | `STA $1F36` | D=$09D8. Publish departure after the 21st rise step. |

## Reproduction

Use the private approved image in `XSHARP_TEST_ROM_X2`. The longer test
runs the final arena and five complete hub schedules. The SHA-256 values
cover the ordered B405 observation rows encoded as compact ASCII JSON.
Every row has the 16 fields declared in
[`native_x2_sigma_hub.Row`](../../../tools/parity/native_x2_sigma_hub.py).
The observations exclude ROM bytes, graphical assets and savestates.

| arrival | observation digest |
|---|---|
| Last fight | `2e9f0ce14a55b5405d3d783f1d48546f0866d0c5da3c0c3ac39dcb3f0e33db95` |
| Clock only | `2abdb2ce6f204fe63368ca02c668f17017bc3859dd434c96f5dffe002c38e3f8` |
| Seed only | `8e8fd31536c26a0478707f6e0cc262ae689e69898b80576a7cff0ffe6b428c42` |
| Clock and seed | `4f25cf216fc03ccd92dc40d713ec8da75dedd592001c48c37f18db3550950bf8` |
| B405 reference | `4f25cf216fc03ccd92dc40d713ec8da75dedd592001c48c37f18db3550950bf8` |

```sh
python tools/parity/native_x2_last_rematch.py --write
python -m unittest tools/parity/test_x2_last_rematch.py -v
```
