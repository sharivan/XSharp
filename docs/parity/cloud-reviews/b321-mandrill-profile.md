# B321–323 · Spark Mandrill on the compiled X1 actor path

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Both stage 6 and the
stage 11 rematch give the same verdict in the controlled rooms.

| Report | Observed boundary | Check in the engine |
| --- | --- | --- |
| [B321](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r174-mandrill-entrance-fade-color-b321) | The fade timer agrees. The host blends toward white. The ROM subtracts a fixed level from selected planes. | Separate color math from actor visibility. Check the first submission on t61 and the mask change on t180. |
| [B322](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r175-mandrill-spark-palette-b322) | The two shots match every measured position, axis and image. Both request the body palette, including at each turn. | Select OBJ 6 for the moving pair, independently of the discharging body on OBJ 7 and the ice fragments. |
| [B323](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r176-mandrill-defeat-pose-b323) | A lethal pellet selects image 3 immediately in both profiles. The captured player physics determines whether the pose advances during the hold and explosions. | Record `Player.Physics`, `UseX1DefeatSequence` and the freeze owner. Check image 4 at u2, image 5 at u16 and visibility at u374. |

[The cartridge study](b321-mandrill-planes.md) identifies the visible
parts and indexed colors. This follow-up tests actual actor updates,
sprite frame selection, palette names, the CPU fade helper and the
freeze callback. It uses empty frame rectangles and muted sound sinks.
The GPU, atlas pixels, scanout and the original field captures do not
participate in these comparisons.

## B321 · First visible pose and per-plane subtraction

The first control visit takes admission with the target at room X 152.
The probe skips the presentation services of that visit. It invokes
[Mandrill.OnThink](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Mandrill.cs#L108-L203) on t2–212, before
the fall moves the actor. The timer and all selected frame IDs agree
throughout. On t60 the native actor returns with image 14 selected.
The first queue call follows one visit later. The host already sets
`Visible` and binds image 14 at t60. A frame capture must establish
whether the renderer presents this earlier.

Each row uses a neutral input of 16 on the SNES 5-bit scale, expressed
below as 128 on the host scale. The CPU column calls
[FadingControl.Apply](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/FadingControl.cs#L24-L44) with the
actor's actual engine fade. The plane columns independently apply
`8 × max(0, 16 − level)` to each enabled channel. The OBJ column
describes an eligible object color even when this actor is absent.

| t | Mask | Level | Image | Queue / Visible | BG | OBJ 4–7 | Backdrop | Host CPU |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 2 | `$AF` | 2 | — | 0 / 0 | 112 | 128 | 112 | 136 |
| 16 | `$AF` | 16 | — | 0 / 0 | 0 | 128 | 0 | 194 |
| 31 | `$AF` | 31 | — | 0 / 0 | 0 | 128 | 0 | 255 |
| 60 | `$AF` | 31 | 14 | 0 / 1 | 0 | 128 | 0 | 255 |
| 61 | `$AF` | 31 | 14 | 1 / 1 | 0 | 128 | 0 | 255 |
| 68 | `$AF` | 31 | 15 | 1 / 1 | 0 | 128 | 0 | 255 |
| 179 | `$AF` | 31 | 15 | 1 / 1 | 0 | 128 | 0 | 255 |
| 180 | `$9F` | 31 | 13 | 1 / 1 | 0 | 0 | 128 | 255 |
| 181 | `$9F` | 30 | 13 | 1 / 1 | 0 | 0 | 128 | 251 |
| 195 | `$9F` | 16 | 13 | 1 / 1 | 0 | 0 | 128 | 194 |
| 210 | `$9F` | 1 | 13 | 1 / 1 | 120 | 120 | 128 | 132 |
| 211 | `$9F` | 0 | 13 | 1 / 1 | 128 | 128 | 128 | 128 |
| 212 | `$00` | 0 | 13 | 1 / 1 | 128 | 128 | 128 | 128 |

Across 211 visits and 32 synthetic gray levels per visit, the CPU
output differs from BG1 on 6688 of 6752 samples,
from eligible OBJ on 6687 and from the backdrop on
6685 in each room and profile. A uniform fade to
black would also obscure the three image-14 pulses while `$AF` exempts
OBJ. At t180 `$9F` includes eligible OBJ and exempts the backdrop.
Level zero returns at t211. The mask clears at t212.

## B322 · Replay the arcs with the two actual room layouts

A fork reads 208 material cells per room via `$84:90A0` (offset
`0210A0`) and supplies the 54 occupied cells to the host foreground.
In the power plant the left wall uses `$3D` at Y 80, 96 and 112.
The rematch moves these cells to 144, 160 and 176. The remaining
occupied cells are `$3B`. No stage graphics are needed.

The native draw uses seed zero at t429. The compiled control starts
the discharge at t430 with Mandrill at (208, 162), facing left. It
allocates both shots at t440. Both launch on t441. Each visit calls
[MandrillShot.OnThink](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/MandrillShot.cs#L135-L180), including
its terrain queries and the bound animation. The sweep holds the owner
alive. The table lists every change of motion axis. Values are shared
by both rooms. Coordinates are relative to the camera.

| t | Slot | Axis | X, Y | Image |
| ---: | --- | --- | --- | ---: |
| 441 | `$1428` | X | 182, 186 | 25 |
| 441 | `$1468` | X | 182, 186 | 25 |
| 455 | `$1468` | Y | 234, 186 | 26 |
| 482 | `$1428` | Y | 21, 186 | 26 |
| 497 | `$1468` | X | 234, 21 | 26 |
| 524 | `$1428` | X | 21, 21 | 26 |
| 551 | `$1468` | Y | 21, 21 | 26 |

All 960 active host samples (two rooms × two profiles × two shots ×
120 visits) match the native sequence. The native slots empty on
t561. Both host shots enter `Retired` and request removal then.
Their last `Visible` value is still true at that call boundary.

The native body uses attribute `$2F` on allocation. Every native
shot sample uses `$2D`, with OBJ 6 from `$85:C880` (offset `02C880`).
The compiled launch body and both projectiles request
`X1.SparkMandrill`. The compiled palette metadata hashes to the
same value as the 64 bytes at `$85:C840` (offset `02C840`).
[Registration](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/MandrillAtlas.cs#L22-L44) associates the
sheet name with row 0 (OBJ 4) and the ice name with row 1 (OBJ 5).
The [spark actor](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/MandrillShot.cs#L81-L104) keeps the sheet
name on the non-ice path. A dedicated arc palette can preserve both
existing rows. Validate the final color binding in the renderer.

## B323 · Change only the player's captured physics

The native attack draw uses seed two. The host starts wall impact
at (64, 162), timer 2, facing left, image 22. On t477, called u0,
[the normal pellet](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Weapons/BusterLemon.cs) from
(35, 166) reaches (51, 163) in both implementations, centered on
descriptor `$86:CFA0` (offset `034FA0`). With two HP the hit leaves
one HP and image 22. With one HP the same action reaches the lethal
tail and immediately selects image 3. The ROM retains `$80` in the
masked HP field. The host reports zero.

The test configures `PlayerProfile.X1` or `X1Strict`, fixes
`BusterProfile.X1Strict` and repeats each lethal run with the opposite
physics passed to `CapturePhysics`. The crossed runs are deliberate
fixture controls. The outcome follows the physics captured on X in
all eight runs, even when the configured bundle name differs.
The [base predicate](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L643-L647)
tests that live profile. The [freeze callback](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/BaseEngine.cs#L2068-L2085)
uses its saved owner to invoke the strict body path. The
[Mandrill override](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Mandrill.cs#L98-L106) advances the selector
and updates the bound image when submission is enabled.

| u | ROM image / queue | Strict image / Visible | X1 image / Visible |
| ---: | ---: | ---: | ---: |
| 0 | 3 / 1 | 3 / 1 | 3 / 1 |
| 1 | 3 / 1 | 3 / 1 | 3 / 1 |
| 2 | 4 / 1 | 4 / 1 | 3 / 1 |
| 4 | 5 / 1 | 5 / 1 | 3 / 1 |
| 6 | 6 / 1 | 6 / 1 | 3 / 1 |
| 8 | 5 / 1 | 5 / 1 | 3 / 1 |
| 10 | 6 / 1 | 6 / 1 | 3 / 1 |
| 12 | 5 / 1 | 5 / 1 | 3 / 1 |
| 14 | 6 / 1 | 6 / 1 | 3 / 1 |
| 16 | 5 / 1 | 5 / 1 | 3 / 1 |
| 60 | 5 / 1 | 5 / 1 | 3 / 1 |
| 61 | 5 / 1 | 5 / 1 | 3 / 1 |
| 193 | 5 / 1 | 5 / 1 | 3 / 1 |
| 373 | 5 / 1 | 5 / 1 | 3 / 1 |
| 374 | 5 / 0 | 5 / 0 | 3 / 1 |

u1–60 invoke the real `HandleScreenEffects` freeze path with the
hit-selected owner. At u61 the saved callback starts `Explode`.
Subsequent samples advance the base and Mandrill actor methods in
order. The [strict base clock](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L398-L428)
hides the body after processing effect tick 313 on u374. The ordinary
profile still binds image 3 and keeps `Visible` true at that boundary.

For u61–374 both sides hold the 31 small effect slots full. The
native branch uses the earlier study's zero-player-HP control from
u61, while the host keeps a live stationary player. These late rows
compare the isolated body clock and submission flags. They leave
live release, burst placement, overlapping explosions and final
display timing open. The captured profile in R176 is unknown.

## Native checks and reproduction

A and index widths are in bits. D selects the current boss or shot
record. DBR is `$86`. The HUD and stage lightning are outside the
entrance fixture. No behavior is inferred for X2 or X3.

| Bus / headerless offset | A / index | Instruction | Effect |
| --- | --- | --- | --- |
| `88:9C24` / `041C24` | 8/8 | `BEQ $88:9C38` | Z set after the decrement enters the reveal setup. |
| `88:9C53` / `041C53` | 8/8 | `JSL $848F07` | Initialize sequence 6. The return at $9C5B precedes any queue call. |
| `88:9C75` / `041C75` | 8/8 | `BEQ $88:9C80` | Z set on +$0F preserves the $AF mask. |
| `88:9C7D` / `041C7D` | 8/8 | `STA $00CA` | Write $9F to the color math shadow before queuing. |
| `88:9C8A` / `041C8A` | 8/8 | `BPL $88:9CA4` | N clear continues the decreasing ramp. N set clears the mask. |
| `88:803E` / `04003E` | 8/8 | `LDA ($0C),Y` | Read owner +$27 through the spark pointer at +$0C. |
| `88:805F` / `04005F` | 8/8 | `STA $11` | Write $2D to the shot attribute, selecting OBJ 6. |
| `88:8067` / `040067` | 8/8 | `JSL $848F07` | Initialize selector 12 in group $91. |
| `88:9DB7` / `041DB7` | 8/8 | `JSL $848F07` | Replace the wall pose with selector 17 on a lethal hit. |
| `88:9DC9` / `041DC9` | 8/8 | `JML $8280B4` | Submit after the facing update in the same visit. |
| `88:A353` / `042353` | 8/8 | `JSL $848EEA` | Advance the pose after each nonterminal shared defeat return. |
| `88:A359` / `042359` | 8/8 | `CMP #$14` | Compare the updated phase with $14. |
| `88:A35B` / `04235B` | 8/8 | `BCS $88:A361` | C set skips the queue call while the internal clock continues. |

The private .NET 9 Release test build is `ce0f310a6cdcdf87e155493f6df2f85840e8997f`.
Assembly identifiers and 49 source documents are checked
against its portable symbols. The comparison revision is
`8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b`. Source checks cover the actor and terrain
paths, the selected player firing and capture code and the boss
methods. The later base class adds an X3 palette property. This
test did not rebuild the later revision. The digest of the 4832
host output rows, each terminated by LF, is
`d6f0fdf62e38a0309b61391eabf06c1e3a1ea688572e936b747b5439f8aa3646`.

Set `XSHARP_TEST_ROM_X1` to the private [X1 image](../native-code/README.md)
and `XSHARP_TEST_MANDRILL_BUILD` to the trusted test output directory.

```sh
python -B tools/parity/native_x1_mandrill_profile.py --write
python -B tools/parity/test_x1_mandrill_profile.py -v
```
