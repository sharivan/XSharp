# B162 · Pararoid scrap shots and the released body

A shot from the Pararoid S-38 chassis can cost two HP without armor.
The only HP loss in the first [room control](b164-pararoid-stacking.md)
comes from the released parasite itself. The report has no confirmed
coordinate or image for this check. Keep the shot, the late effects,
the [Garakuta piles](b162-moth-scraps.md) and the
[door approach](b162-moth-scrap-door.md) separate.

## Observed room and a one-pass replay

The private normal branch continues Slope Jumps for 1,147 visits
after input 568. No end sample has an occupied enemy projectile
slot in `$1318..$1517`. The late pool at `$1818..$1D17` has
4,876 occupied slot-visits of ID `$16` and 707 of ID `$2B` in
group `$14`. These counts say nothing about a slot allocated and
freed within a visit.

X has 28 HP through +958 and 27 from +959 to +1147. Start the CPU
with the observed low WRAM at +958, restore the tube floor from
the native stage data and use the default action bindings. Run
`$00:98EE` to `$00:9902` with pad `$C000` and acknowledge the HUD
at `$00:D564..D568`. With ordinary strength and armor, `$09CC` and
all 4,930 bytes of `$09D6..$1D17` match +959. This is a bounded
gameplay replay, with presentation queues consumed between visits.

At `$08:D9E9` the direct page is `$0D18`, ID `$12`, at (2899,382).
The [same dispatch](b96-moth-finish.md) leaves its own HP byte
at `$80` in all four controls. The differences below include the
changed input strength itself. The armor byte lies outside the
compared interval.

| Initial change at +958 | HP after acknowledgement | Bytes changed relative to observed +959 |
|---|---:|---|
| None, strength 2 and `$1FD0 = $6F` | 27 | None |
| Clear strength at `$0D3E` | 28 | `$09FF,$0A08,$0A62,$0A7B,$0D3E` |
| Clear only bit 2 of `$1FD0` | 26 | `$09FF` |
| Double strength to 4 | 25 | `$09FF,$0D3E` |

## Separate controlled projectile

Take the chassis position (3024,406) from frame 2799 of
`pararoid-s38-junk.csv`. Force the [shoot action](../native-code/x2/x2-actor-pararoid-s38.md)
at `$04:88CF` and place X seven pixels to either side and one pixel
lower. There is no claim that this input occurred on the movie.
The owner queues ID 6 in `$1318`. On its first `$00:D15A` pass
`$04:CD54` draws once for the pose and both centered box records.
Each listed seed remains unchanged after this draw. The pose is the
low seven bits of `+$17` in group `$14`. The part offset uses the
left-facing origin. A mirrored offset is `-dx-side`.

| Seed | Pose | Box in bank 06 | Full contact size | Part in bank 0D | Offset | OBJ side | Host frame |
|---:|---:|---|---|---|---|---:|---:|
| 1 | 47 | DE64 | 8×6 | E8F1 | (−4,−4) | 8 | 54 |
| 3 | 48 | DE6E | 12×10 | E8F6 | (−10,−10) | 16 | 55 |
| 5 | 48 | DE6E | 12×10 | E8F6 | (−10,−10) | 16 | 56 |
| 7 | 49 | DE78 | 16×14 | E8FB | (−7,−8) | 16 | 61 |

* First projectile visit. Strength 2, HP 4 and receiver row 3
  are live. The contact gate at `+$0E` is zero at `$08:D752`.
  No debit occurs.
* Second visit. At `$04:CD9D` the contact path reduces X from
  16 to 14, stored as `$8E` pending HUD acknowledgement. The
  projectile is at (3017,406) or (3031,406), enters state 4 and
  skips the subsequent weapon check.
* Third visit. Even after restoring X to 16 and clearing the
  protection timer, `$04:CDD5` skips contact and reverses the
  horizontal step from ±3.5 to ∓1.75 pixels.

## Compiled control

The private .NET 9 projection of `b278f85d` excluded
`X3GravityWellLightTests.cs` due to CS0103. Its existing rightward
wall test confirms the four initial box sizes, strength 2, the
3.5 to −1.75 reversal and the empty box and zero contact damage on
rebound. Reading the frozen host animation gives the last column
above. All four selected records in `PararoidS38.json` have size
8×8 and origin (4,4). Native choices 1 through 3 use a 16-pixel OBJ.
This distinguishes the submitted bounds and their origins. It does
not establish pixel coverage, palette, final composition or the
player-contact schedule in the host wall fixture.

## Repeat

Use `XSHARP_TEST_ROM_X2` for the approved image and
`XSHARP_TEST_PARAROID_DISPLAY` for the private room receipt root.
The compiled check takes `XSHARP_TEST_B2_BUILD` pointing at the
test output for the revision above. From `tools/parity` run

```sh
python -B -m unittest -v test_x2_pararoid_scraps test_x2_pararoid_scraps_managed
```
