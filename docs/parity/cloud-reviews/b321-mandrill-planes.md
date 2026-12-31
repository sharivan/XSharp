# B321–323 · Spark Mandrill across the power plant and refight

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The two
[room placements](../../bosses/encounters/X1-SparkMandrill.md) produce
the same entrance masks and relative spark trajectories. The native
projectiles use **OBJ 6**. The defeat script settles on **image 5**.
The body and arcs share assembly `$91` but use different colors.

This extends [the entrance check](../../../tools/parity/test_x1_mandrill_admission.py)
and [the first-hit survey](../../../tools/parity/test_x1_boss_victory.py)
with both physical rooms, native OAM packing, indexed color comparisons and
lethal hits from four motions. It uses no demo or recorded frame.

## B321 · Which layers go dark

Here t1 is the first visit to a placed record at `$0E68`. Stage 6 #94,
subtype 00, uses set 7 and camera (7424,768). Stage 11 #36, subtype 04,
uses set 5 and camera (1280,512). The refight retains the plant clear bit.
Both use the stage's terrain, the rightward load choice and an initially
stationary target 56 pixels left of the body. The probe starts after the
door, with no stage power or lightning task. It checks `$2100 = $0F`,
`$212C = $17`, `$2130 = $00` and all three `$2132` writes at each sample
using the native publisher. The event loop and a full PPU are outside scope.

| t | $2131 | Fixed level | Image | OBJ pieces | Opaque pixels | Nonblack pixels |
| ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 1 | `$AF` | 1 | — | 0 | 0 | 0 |
| 16 | `$AF` | 16 | — | 0 | 0 | 0 |
| 31 | `$AF` | 31 | — | 0 | 0 | 0 |
| 60 | `$AF` | 31 | 14 | 0 | 0 | 0 |
| 61 | `$AF` | 31 | 14 | 15 | 180 | 180 |
| 68 | `$AF` | 31 | 15 | 0 | 0 | 0 |
| 100 | `$AF` | 31 | 14 | 15 | 180 | 180 |
| 108 | `$AF` | 31 | 15 | 0 | 0 | 0 |
| 140 | `$AF` | 31 | 14 | 15 | 180 | 180 |
| 148 | `$AF` | 31 | 15 | 0 | 0 | 0 |
| 179 | `$AF` | 31 | 15 | 0 | 0 | 0 |
| 180 | `$9F` | 31 | 13 | 32 | 2514 | 0 |
| 181 | `$9F` | 30 | 13 | 32 | 2514 | 182 |
| 195 | `$9F` | 16 | 13 | 32 | 2514 | 1050 |
| 210 | `$9F` | 1 | 13 | 32 | 2514 | 2514 |
| 211 | `$9F` | 0 | 13 | 32 | 2514 | 2514 |
| 212 | `$00` | 0 | 13 | 32 | 2514 | 2514 |
| 239 | `$00` | 0 | 0 | 28 | 2230 | 2230 |

[The entrance script](../native-code/x1/x1-shared-889bee.md) ramps to 31
at t31. `$AF` subtracts from BG1–4 and the backdrop, leaving OBJ untouched.
t60 selects image 14 without a queue entry. The next seven visits show
180 pixels on the dark field. Further pulses occur at t100–107 and
t140–147. Image 15 is queued but contributes no visible piece here.
At t180 marker 1 selects `$9F`. The backdrop leaves the mask and OBJ
palettes 4–7 join it. Image 13 is initially black. Each channel returns
as `max(0, component − level)`. The fixed level reaches zero at t211.
The negative marker clears the mask at t212. The nonblack column measures
each object's own opaque samples before other layers or objects overlap it.

[Mandrill.cs at 79557df3a](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Mandrill.cs#L168-L177) sets a white
fade with level `Brightness / 31`. A uniform black overlay would also
cover the early pulses. Check the OBJ exemption, mask switch and channel
clipping separately. The host [selects Reveal](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs#L123-L143)
on the timer expiry and [sets visibility](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Mandrill.cs#L200-L203)
in the same update. Compare its first presented image against t61.

## B322 · Floor, wall and ceiling arcs

Both load records point to resource `$8A` and palette selector `$01D2`.
The loader stages 64 words from `$85:C840` at `$0480–04FF`. The discharge
body uses OBJ 7 when it allocates the pair at t440. The new slots first
submit on t441 at the same center. From there the test runs only the
[projectile sweep](../native-code/x1/x1-pool-f793-28.md), holding the owner
alive. Left and right slots retain `+$11 = $2D` and group `$91` on all 120
active visits apiece. The first pass initializes without moving. Both
retire at t561. Color math stays disabled.

| t | Slot | New movement axis | Room-relative X, Y |
| ---: | --- | --- | --- |
| 441 | `$1428` | X | 182, 186 |
| 441 | `$1468` | X | 182, 186 |
| 455 | `$1468` | Y | 234, 186 |
| 482 | `$1428` | Y | 21, 186 |
| 497 | `$1468` | X | 234, 21 |
| 524 | `$1428` | X | 21, 21 |
| 551 | `$1468` | Y | 21, 21 |

Each direction uses priority 2 and OBJ 6, source `$85:C880`, color
shadow `$04C0`, CGRAM indices `$E0–EF`. The samples at initialization,
first movement, image change, every turn and the last active visit
agree. The test keeps the first opaque piece per point within a slot
and substitutes only OBJ 4. It counts the two sparks separately even
when they coincide. Image numbers and local color indices are decimal.

| Image | Pieces | Local indices | Opaque pixels | Different on OBJ 4 |
| ---: | ---: | --- | ---: | ---: |
| 25 | 4 | 1, 5, 6, 7, 8, 9 | 672 | 672 |
| 26 | 4 | 1, 5, 6, 7, 8, 9, 10 | 560 | 560 |

[MandrillShot](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/MandrillShot.cs#L81-L104) starts with the body sheet
and changes palette for ice. [MandrillAtlas](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/MandrillAtlas.cs#L22-L44)
registers rows 0 and 1. In the pinned source these are the first 64
bytes of the transfer. The indexed spark needs row 2. Keep the original
indices and inspect palette binding before changing geometry or timing.

## B323 · Which pose survives the hold

The seed before the t429 draw is 0, 1, 2 or 3 in the order below. A
copy stops at `$84:9B43` to measure the current box. The original branch
executes a normal pellet aimed from the left at that center with one HP
remaining. The values before and after refer to the same actor visit.
The two-HP wall controls keep image 22 and leave one HP in both rooms.

| Stage | Motion | t | Descriptor | Body X, Y | Before | After |
| ---: | --- | ---: | --- | --- | ---: | ---: |
| 6 | Discharge | 441 | `$86:CFA0` | 7632, 930 | 20 | 3 |
| 6 | Climb | 489 | `$86:CFA4` | 7632, 842 | 24 | 3 |
| 6 | Wall impact | 477 | `$86:CFA0` | 7488, 930 | 22 | 3 |
| 6 | Leap | 467 | `$86:CF9C` | 7617, 848 | 7 | 3 |
| 11 | Wall impact | 477 | `$86:CFA0` | 1344, 674 | 22 | 3 |

The [lethal tail](../native-code/x1/x1-spark-mandrill.md) clears attack
and substate, selects `$11` (17), stores `$29`, faces the target and
queues image 3. The contact itself is u0. The first shared call at u1
arms the restricted walker. u2–60 use that walker. The image lasts two
visits at each step in 3, 4, 5, 6, 5, 6, 5, 6. At u16 the marker becomes
`$80` and image 5 loops on `$AF:DFF7` with a 127-visit countdown.
Image 6 has exactly the same opaque pixels shifted one pixel right.
The anchor stays at impact even for the airborne cases.

The living-player trace stops before the cartridge read `$84:9FBF`
on u61. A separate copy of the plant wall case takes player HP `$80`
at that boundary and keeps all 31 small slots occupied. This exercises
the common burst clock without creating visible explosions or simulating
the cartridge response. Rows from u61 onward apply only to that control.

| u | Image | Body pieces | Opaque pixels |
| ---: | ---: | ---: | ---: |
| 0 | 3 | 29 | 2117 |
| 2 | 4 | 28 | 2369 |
| 4 | 5 | 31 | 2235 |
| 6 | 6 | 31 | 2235 |
| 16 | 5 | 31 | 2235 |
| 60 | 5 | 31 | 2235 |
| 61 | 5 | 31 | 2235 |
| 193 | 5 | 31 | 2235 |
| 253 | 5 | 31 | 2235 |
| 373 | 5 | 31 | 2235 |
| 374 | 5 | 0 | 0 |

[The shared return](../native-code/x1/x1-shared-88a334.md) advances
the animation through u503. The phase reaches `$14` at u374 and the
body leaves the queue. u504 retires without advancing. The live-player
release and composited burst scene still need a playback comparison.

[ResolveHit](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs#L370-L380) selects
17 and [OnX1DefeatBody](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Mandrill.cs#L98-L106) advances only while
the control remains in Defeat. The pinned [base path](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L514-L526)
gates submission and [depends on the physics profile](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L644-L647).
The atlas comparison found no mismatched visible pixel or hotspot after
applying OBJ 4 to the nine sampled images, including 3–6 and 25–26.
All 424 exported script bytes match the ROM. Check the active profile,
lethal dispatch, current body frame and draw submission at u0, u2, u16
and u60 in the reported build. A host pose defect remains unconfirmed.

## Source checks and reproduction

The following decoded instructions have 8-bit A, X and Y, DBR `$86`
and D at the current record. The final branch tests unsigned carry.

| Bus | Headerless offset | Instruction | Effect |
| --- | --- | --- | --- |
| `88:9C0C` | `041C0C` | `LDA #$AF` | Use subtraction on BG and backdrop. |
| `88:9C7B` | `041C7B` | `LDA #$9F` | Replace backdrop with eligible OBJ in the mask. |
| `88:9C90` | `041C90` | `STZ $00CA` | Disable color math on the negative marker. |
| `88:805D` | `04005D` | `LDA #$2D` | Spark attribute for OBJ 6, priority 2. |
| `88:8065` | `040065` | `LDA #$0C` | Select animation 12 in group $91. |
| `88:9DB5` | `041DB5` | `LDA #$11` | Override the previous attack pose. |
| `88:9DB7` | `041DB7` | `JSL $848F07` | Initialize selector 17 immediately. |
| `88:A353` | `042353` | `JSL $848EEA` | Advance on every nonterminal defeat visit. |
| `88:A359` | `042359` | `CMP #$14` | Read the shared phase after the controller. |
| `88:A35B` | `04235B` | `BCS $88:A361` | C set skips the display queue. |

| Bus | Headerless offset | Data |
| --- | --- | --- |
| `85:97A6` | `0297A6` | Stage 6 load request |
| `85:97AE` | `0297AE` | Stage 6 actor |
| `85:A3C9` | `02A3C9` | Stage 11 load request |
| `85:A3D1` | `02A3D1` | Stage 11 actor |
| `86:B386` | `033386` | Set 7 |
| `86:B06D` | `03306D` | Set 5 |
| `86:87F7` | `0307F7` | Palette transfer |
| `85:C840` | `02C840` | OBJ 4 |
| `85:C880` | `02C880` | OBJ 6 |
| `8D:A51D` | `06A51D` | Assembly $91 |
| `AF:DE6B` | `17DE6B` | Selector offsets |
| `AF:DFDF` | `17DFDF` | Defeat script |
| `AF:DFF7` | `17DFF7` | Hold and loop |

Use the [private X1 image](../native-code/README.md). Run
`python -B tools/parity/native_x1_mandrill_planes.py --write` to regenerate,
omit `--write` to verify and add `--check-host` for the pinned local
[sheet and metadata](../../../XSharp.Bosses.X1/Controllers/MandrillArt.g.cs)
comparison. Run `python -B tools/parity/test_x1_mandrill_planes.py`
for regression cases. The probe saves no pixels. This is a source and
CPU comparison for X1 only. No X2 or X3 behavior is inferred.
