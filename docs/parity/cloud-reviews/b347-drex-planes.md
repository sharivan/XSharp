# B346–350 · D-Rex's lower jaw, hit feedback and blast colors

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Stage 11 places the
[lower jaw](../native-code/x1/x1-actor-62.md) at (4576,640). It moves a BG2
scene. The [head](../native-code/x1/x1-actor-61.md) and both
[blast records](../native-code/x1/x1-pool-f793-2a.md) use OBJ. The ordinary
head, charging head and blast use **three distinct rows** from one load.

Here t0 is the first actor pass. The camera is fixed at (4352,512).
The [room fixture](../../../tools/parity/test_x1_fortress_victory.py) supplies
a stationary player, seed `$1234` and a full small-effect bank. The no-hit
control runs from `$80:D24D` to `$80:D2A0`. Two copies after t245 take a
real pellet centered at (4543,635) with 12 HP or 1 HP supplied to the head.
Those copies use the ordinary enemy scan from `$80:D267`. Times are admitted
CPU passes. Display requests and prepared pixels do not establish live timing.

## B346 and B347 · Which plane to inspect

On the right of event 85 the stage loader uses selector 1, which copies
`$85:F0A0` to background row 5 at `$03A0`. Event 87 requests set 11 in both
directions. The probe seeds those verified loads and main-screen mask
`$17`. The two setup sweeps explicitly disable BG2 at `$88:BFA9`.
`$88:BFD9` restores bit 1 **before** the first active anchor update.

| t | $212C | BG2 X | BG2 Y | Lower X, Y | Head OAM pieces |
| ---: | --- | ---: | ---: | --- | ---: |
| 0 | `$15` | 722 | 408 | 4544, 488 | 0 |
| 16 | `$15` | 722 | 152 | 4544, 488 | 0 |
| 17 | `$15` | 978 | 408 | 4544, 488 | 0 |
| 33 | `$15` | 978 | 152 | 4544, 488 | 0 |
| 34 | `$17` | 978 | 152 | 4544, 488 | 0 |
| 35 | `$17` | 530 | 176 | 4544, 488 | 0 |
| 89 | `$17` | 530 | 154 | 4544, 510 | 0 |
| 100 | `$17` | 530 | 101 | 4544, 563 | 0 |
| 200 | `$17` | 530 | -1 | 4544, 665 | 29 |
| 245 | `$17` | 530 | -1 | 4544, 665 | 29 |

The actor writes its slot `$0E68` to `$1F2E` after saving the old scroll in
`$1EAA/$1EAC`. With M16 and X16, `$80:D55D` computes each component as
pivot + camera − integer actor position. The pivot is (722,152) at offsets
`+$12/+$14`. The routine clears the slot pointer. `$80:DF13` and `$80:DF18`
publish the new words to `$B8/$BA`. The display pass sends both bytes of each
word to `$210F/$2110`. The resting Y is `$FFFF`, or −1.

In the two BG2 scene columns spanning X 512–1023 on row zero, only scene 1
in column 2 contributes ink. Stage resource `$94` gives
**3,276 opaque pixels** within X 673–763,
Y 134–175. All are high-priority palette 5.
The pivot reads `$34DA` at `$95:A864`.
At the resting scroll every one covers low BG1, none covers high BG1, for
both tested line origins. In mode `$09` BG2 high beats BG1 low. This test
excludes sprites, BG3, windows and shake. Check scene column 2 directly
before trying to change the already matching active scroll formula in
[DRexRoom](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/DRexRoom.cs#L42-L49). A two-column repeat would read
column zero. The controller requests no repeat. The actual Windows draw is open.

The CPU command boundary receives `$23` at t35
and `$24` at t242 from `$88:C041` and `$88:C10C`.
The fixture substitutes the command sink at `$80:87B0`. Audible playback
and track ownership are outside this check.

## B348 · Head first, background next

The normal actor scan uses M8, X8 and DBR `$86`. Set 11 places `$29` at
`$7F:8398`. With D = `$0EA8`, the [head listing](../native-code/x1/x1-actor-61.md)
has these separate operations.

```asm
88:B6BC  LDA $7F8398    ; Load the placement metadata.
88:B6C0  ORA #$30       ; Select OBJ priority 3.
88:B6C2  STA $11        ; Live attribute $39, OBJ row 4.
88:B6C4  STA $36        ; Saved value for even counts and expiry.
88:B774  LDA #$0E       ; Accepted nonlethal hit, after row 5 selection.
88:B776  TRB $11        ; Clear palette bits, leaving priority and tile page.
88:B7A7  LDA $35        ; Remaining count after the decrement.
88:B7A9  LSR A          ; Carry receives the low bit.
88:B7AA  BCC $B7B3      ; Even restores $36. Odd selects the light row.
```

| t | HP | Damage row | +$35 | +$11 | Image | Head pieces | BG palette 5 source written |
| ---: | ---: | ---: | ---: | --- | ---: | ---: | --- |
| 246 | 11 | 5 | 60 | `$31` | 1 | 30 | unchanged |
| 247 | 11 | 5 | 59 | `$31` | 1 | 30 | `$85:B7E0` |
| 248 | 11 | 5 | 58 | `$39` | 1 | 30 | `$85:F0A0` |
| 249 | 11 | 5 | 57 | `$31` | 1 | 30 | `$85:B7E0` |
| 305 | 11 | 5 | 1 | `$31` | 0 | 29 | `$85:B7E0` |
| 306 | 11 | 6 | 0 | `$39` | 0 | 29 | `$85:F0A0` |
| 307 | 11 | 6 | 0 | `$39` | 0 | 29 | unchanged |

The damage row `+$28` is independent of both color selectors. A second
centered pellet on independent copies removes no HP at t247, t248, t305
or t306. At t306 the receiver still sees row 5 **before** the counter
reaches zero. At t307 it removes one HP and reloads 60. The table above
continues without that extra pellet. `$88:BD90` passes byte Y = `$A4` and
`$88:BD71` passes word Y = `$019C` to the
[palette loader](../native-code/x1/x1-service-828011.md). The row change
affects 3,276 of the 3,276 opaque jaw pixels
before any other layer is applied.

## B349 · Release-time palette control

Object set 11 uses graphics `$98` and palette selector `$01DA` with
displacement 64. Its descriptor at `$86:880B` transfers **48 words**.
OBJ 4 starts at `$85:CAC0`, OBJ 5 at `$85:CAE0`, OBJ 6 at `$85:CB00`.
On the uninterrupted volley, `$88:BD97` alternates head `$3D` on odd
passes and `$39` on even passes. BG palette 5 alternates `$85:F0C0`
and `$85:F0A0` on t833–952, changing 3,249 lower pixels.
This is distinct from the hit reaction. Each projectile overwrites its
inherited attribute with `$EB` at `$88:BDD1`. Every sampled shot piece
uses OBJ 5, priority 2, through the [OAM writer](../native-code/x1/x1-service-8280b4.md).

| t | Slot | Phase | Image | Pieces | Opaque pixels | Changed with OBJ 4 |
| ---: | --- | --- | ---: | ---: | ---: | ---: |
| 834 | `$1428` | `$00` | 7 | 16 | 148 | 140 |
| 864 | `$1428` | `$02` | 8 | 8 | 74 | 70 |
| 865 | `$1428` | `$02` | 11 | 16 | 692 | 550 |
| 865 | `$1468` | `$04` | 15 | 1 | 24 | 20 |
| 895 | `$1428` | `$02` | 13 | 16 | 692 | 550 |
| 895 | `$1468` | `$06` | 15 | 1 | 24 | 20 |
| 926 | `$1468` | `$08` | 18 | 4 | 188 | 108 |
| 952 | `$1468` | `$08` | 19 | 12 | 828 | 660 |
| 958 | `$1468` | `$0A` | 19 | 12 | 828 | 660 |
| 988 | `$1468` | `$0C` | 19 | 12 | 828 | 660 |
| 989 | `$1468` | `$0C` | 19 | 12 | 828 | 660 |
| 1000 | `$1468` | `$0C` | 20 | 12 | 810 | 594 |
| 1022 | `$1468` | `$0E` | 21 | 10 | 402 | 298 |

The comparison keeps the first opaque piece per pixel within each
projectile and changes only the color row. It excludes inter-actor overlap.
At [XSharp `79557df3a`](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/build/X1FortressActors.targets#L9-L11)
the group uses the same palette selector, but
[the build task](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/build/X1ActorResources.targets#L74-L75)
copies only 32 bytes. [The art comparison](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Tests/X1OceanArtTests.cs#L57-L69)
also uses the first row. [DRexShot](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/DRexShot.cs#L20-L23) labels
the projectile 5, which alone cannot supply the second row's colors.
[DRexHead](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/DRexHead.cs#L24-L28) reports 5 or 0 and the
[charging step](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Controllers/DRexHeadControl.cs#L373-L380)
uses the Flash flag. Compare the resource bytes and row selection separately.
This is a source comparison against the pinned revision, without a host run.

## B350 · Lethal control

| t | Head image | Head pieces | $212C | $2131 | $0AA1 |
| ---: | ---: | ---: | --- | --- | ---: |
| 246 | 0 | 29 | `$17` | `$00` | 0 |
| 287 | 0 | 29 | `$17` | `$00` | 0 |
| 288 | 24 | 30 | `$17` | `$00` | 0 |
| 292 | 24 | 30 | `$17` | `$00` | 0 |
| 543 | 24 | 30 | `$17` | `$00` | 0 |
| 544 | 24 | 30 | `$17` | `$3F` | 1 |
| 551 | 24 | 30 | `$17` | `$3F` | 1 |
| 561 | 24 | 30 | `$17` | `$3F` | 1 |
| 735 | 24 | 30 | `$17` | `$3F` | 1 |
| 736 | 24 | 0 | `$17` | `$3F` | 0 |
| 737 | 24 | 0 | `$15` | `$3F` | 0 |

During the 255 head burst passes t289–543 the head retains
`$39`, image 24. The three loaded OBJ rows and BG palette 5 retain their
initial values. The later `$3F` enables additive color math. The
[strip producer test](../../../tools/parity/test_x1_strip_flash.py) follows
the scanline buffer. A single [layout fade](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/DRexRoom.cs#L246-L253)
does not describe that spatial distribution. The last head submission
precedes BG2 removal. The experiment cannot rule out another scheduler
task darkening the body while bursts run. The free-slot explosion colors,
full display order and visible defeat remain open.

## Source locations and reproduction

| X1 bus | Headerless file | Role |
| --- | --- | --- |
| `85:A565` | `02A565` | Stage 11 placement 88 |
| `86:B0EB` | `0330EB` | Stage 11 object set 11 |
| `88:BF48` | `043F48` | Lower jaw |
| `88:C2FB` | `0442FB` | Save old scroll and publish D |
| `80:D55D` | `00555D` | Consume the lower jaw anchor |
| `88:B689` | `043689` | Upper jaw |
| `88:B761` | `043761` | Hit reaction |
| `88:BD97` | `043D97` | Charging alternation |
| `82:8011` | `010011` | Background palette loader |
| `88:BDB4` | `043DB4` | Both hostile projectile records |
| `80:D6BD` | `0056BD` | OAM writer |
| `88:BC30` | `043C30` | Final light ramp |
| `80:83D9` | `0003D9` | Ordinary display publisher |

Use the X1 ROM path from [the routine index](../native-code/README.md).
Run `python -B tools/parity/native_x1_drex_planes.py --write` to regenerate,
omit `--write` to verify and run `python -B tools/parity/test_x1_drex_planes.py`
for the regression cases. These selectors and rows are specific to X1.
No X2 or X3 behavior is inferred.
