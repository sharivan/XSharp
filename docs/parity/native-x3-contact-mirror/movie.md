# X3 vertical contact centers in three movie prefixes

[Managed and CPU controls](README.md) · [Aggregated receipts](movie.json) · [Private verifier](../../../tools/parity/linux_x3_contact_mirror.py)

Two independent runs per prefix agreed on **3,463 pairs of frames**
including the restored state for each recording. Of 14,522 calls to
[`$04:CC5C`](../native-code/x3/x3-buster-hit.md), 2,852 involved
one of the four selected descriptors. Replaying these calls from the
project image reproduced all eight checked fields, including the two
intermediate offsets when the horizontal test succeeded. Clearing bit 7
on the receiver alone changed 147 vertical depths and signed
corrections, including 12 contacts, with
**0 carry changes**. This modification is confined
to the offline control.

## Where the offsets mattered

“Bit 7” counts incoming receivers with that flag. “Y test” counts calls
that passed the horizontal check. “Hits” counts set carry on return.
“Changed hits” counts original hits with a changed intermediate or result
field. Frame intervals give the first and last selected calls.

| Prefix | Pointer in bank 06 | Frames | Calls | Bit 7 | Y test | Hits | Changed | Changed hits |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| climb | C079 | 80–222 | 314 | 314 | 54 | 2 | 54 | 2 |
| climb | D211 | 118–273 | 230 | 230 | 22 | 0 | 22 | 0 |
| begin | BDC3 | 348–1096 | 503 | 398 | 88 | 20 | 71 | 10 |
| shield | BDC3 | 243–2072 | 1,792 | 0 | 10 | 10 | 0 | 0 |
| shield | D173 | 2046–2058 | 13 | 13 | 0 | 0 | 0 | 0 |

- At climb frame 107, call 74, `$C079` against `$BB1A` uses −2.
  Substituting +2 moves the signed Y result from −33 to −29. Neither hits.
  The first carried difference for this receiver is frame 222, call 952.
- At begin frame 348, call 110, `$BDC3` against `$B80F` uses −2.
  Substituting +2 changes −17 to −13. Both hit.
- At shield frames 2046–2058, `$D173` against `$B404` already fails X.
  Keeping bit 7 and toggling only horizontal bit 6 is a second control.
  The 13 origin differences are 75 or 76. Inclusive X depth changes
  from −68 or −69 to −44 or −45. Every value is negative. These calls
  cannot establish a live damage difference for the rotating arc.

## What was read

D addresses the receiver and X addresses the peer. At entry A is eight
bits, indexes are sixteen bits and DBR is 06. +`$05` and +`$08` are
integer coordinates. +`$11` contains the two signs and +`$20` addresses
the four-byte descriptor. The Lua observer saves A just before
`$04:CD20` (peer) and `$04:CD3A` (receiver), then the return PC, carry and
words `$04`, `$06`, `$00`, `$02`. A horizontal miss leaves both observer
sentinels at −1. The unused Y words then still hold the peer Y coordinate
and sum of vertical half-extents. The sentinels differ from observed
word `$FFFF`. No actor update, HP change or movement is inferred from
those words.

A separate frame-end scan over 15 low-WRAM traces
covers 26,636 X2 and 11,455 X3 samples. It checks body,
weapon, hostile projectile and item slots with nonzero +`$00`, bit 7 at
+`$11`, a mapped word at +`$20` and a nonzero second descriptor byte.
X2 has 0 such candidates. Of 1,106 in X3,
7 have phase zero and may retain the previous occupant's
pointer. The remaining 1,099 are frame-slot
observations. They motivated the four filters. Only the callbacks prove
actual reader visits. X1 and X2 use horizontal orientation at their
[corresponding entry points](../../../tools/parity/test_x1_contact_comparator.py).

## Reproduction

Keep the three matched movies, the project cartridge, CX4, screenshots
and generated states outside Git. Use the [full low-WRAM reference](../cloud-reviews/linux-wram.json)
and the project parity environment. The Linux runs use BizHawk 2.11,
BSNESv115+, muted audio, 100% clock, no frame skipping, Xvfb and Lua.
Each of the six processes reported one Waterbox memory hash warning
and two X11 BadMatch warnings. The runs agree under those conditions.
The comparison includes WRAM, VRAM, CGRAM, OAM and APURAM digests,
sample fields, callback rows, PNG bytes and decoded RGBA. The first
8 KiB of each WRAM frame also match the earlier scan.

```sh
python -B tools/parity/linux_x3_contact_mirror.py --full "$WRAM" \
  --climb "$CLIMB" --begin "$BEGIN" --shield "$SHIELD"
```

To capture, use three new private output directories and add
`--capture --emulator "$EMUHAWK" --movies "$MOVIES" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"`.
The movie names and hashes come from the input manifest. The survey
also needs `XSHARP_TEST_ROM_X2`. Add `--write` to refresh only this page
and its numerical receipt. To run the optional test, export
`XSHARP_TEST_X3_MIRROR_FULL` and the same prefix followed by `CLIMB`,
`BEGIN` and `SHIELD` in place of `FULL`.
