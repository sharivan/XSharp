# Blast Hornet · indoor crate columns

Stage 01 has [four type 3 events with id $4B](../native-code/x3/x3-actor-4b.md).
They use pose 2 of the deck object group. Their priority, hit response and
allocator differ from the [airborne cargo](x3-hornet-cargo.md).

| Event | Position | Argument | Result on first approach |
| --- | --- | --- | --- |
| 107 | 6656, 2216 | $80 | Clear $7F:CD90 and retire |
| 108 | 6792, 2264 | 1 | Six crates, with the top one hidden above the screen |
| 110 | 7000, 2216 | 2 | Five crates |
| 112 | 7208, 2216 | 4 | Five crates |

## Collision and lifetime

The stationary parent owns the ±24 by ±224 receiver. It has 8 HP and
reads row $0F. Three normal shots left 5, 2, then 0 HP on updates 33615,
33617 and 33619. Each child consumes one enemy slot. Children skip the
weapon scan. Both $04:BFAE and $04:CA30 run on the stack. At the last
column X stopped at 7178 and changed from action $00 to $12 while
remaining 30 pixels to the left of the parent.

The base requests six bursts, signals its children on the next visit and
sets its bit in the stage mask. Each child then requests six bursts before
retiring. When the first column left the camera, its slot $D58 returned to
the pool. On the reverse trip the same placement in $D18 started at Y 2024
with a single falling crate. The second column was still standing.

The first falling body waits 30 visits 24 pixels above the viewport.
Acceleration is 64 subpixels per visit. The next check after passing
camera Y + 240 resets the integer part to camera Y − 28 and waits 60.
A free crate uses ±18 by ±20 for contacts and ±22 by ±24 for terrain.
At the first gap Y changed from 2294.25 to 2020.25. Above solid ground
the second crate stopped at 2215 on update 34230 with terrain flags 4.
A vertical shake, sound request $31 and six bursts precede the next wait.

## What the original submitted

The 16-pixel pieces use tile base $60, OBJ2, palette 6 and queue 6.
The outdoor cargo uses OBJ3 and queue 4. At 33778 the list contained
20 Head Gunner pieces, 3 crate pieces and 20 more Head Gunner pieces.
At 33806 the sequence was 9 crate pieces, 20 gunner pieces and 27 crate
pieces. Compare occupied enemy slots in ascending address order within a
queue, even when a low address has just been reused.

The private checks read the built pose and compare X, Y, tile, size,
flip flags, palette and order against OAM. A repeated display when the
logic clock holds must retain the previous OAM. Across 1,835 display
samples the four routes packed 32,779 crate pieces. The two destruction
routes lost 336 and 107 pieces over 11 and 7 saturated frames respectively.
The check uses the remaining capacity after other objects are counted.
This measures the original's 128-entry limit. XSharp's combined frames
still cannot discard part of a sprite at that limit. No whole-movie or
Windows pixel parity claim follows from these checks.

## Reproduction

Run `dotnet test XSharp.Tests -c Release --filter 'FullyQualifiedName~HornetCrate|FullyQualifiedName~HeadGunner'`.
With the private runs directory in `XSHARP_TEST_HORNET_CRATES`, run
`python -B -m unittest tools.parity.test_x3_hornet_crates` after building Release.
Private visits 43/44 cover arrival, 46/47 fire on the first column,
53/54 walk back from the second and 59/60 continue to the third.
Both branches begin at the same controller-only state from visit 46.

BizHawk 2.11 BSNESv115+, X3 USA, output muted, 256 × 224. Normal 100%
and paused frame advance matched on all 2,100 inputs, complete RGBA
frames and per-frame WRAM, VRAM, CGRAM, OAM and APURAM records. The
columns below are SHA-256 over the input lines, domain rows and raw
RGBA stream for each interval, including repeated images.

| Frames | Controls | Domain records | RGBA |
| --- | --- | --- | --- |
| 33151–33600 | `e13f7da345a70d935b12f7fec50e33c308826bff0ba7990008f4c4e42ed3bbe5` | `5fc364141199eefa1b78a5fbc0944b58867d78553e1dbb5d44322ce23cc148b3` | `ba987eb6b89381827b7ab685ce33b40b8dbd4bcc7d74884d1760189795279d39` |
| 33601–34200 | `5fa05bb19c1bd76f9c9fb34d3d4b170de0e3b179e9184b06eaec12aa24296eec` | `697369740c4a2c012fef2d1bb8006317db592c082f6c0216a672042c0d299f40` | `6547c6b37b1581b8c3d3f068dbe11834fb62518c0b453d3e49100f7509fedea7` |
| 33751–34050 | `5ad49aaca6d00f809fa0f1c02ec118e00c61f89e80604fb9171735aec34edd9c` | `9eabd776dcb21aad097d248e7c137bd3905d7657e3871f1bb3e11424fbdc11a2` | `5bd1f34f6ad2349f4a8a36288d6e66b18c02ebcad82e849ba52c791d449080b4` |
| 33751–34500 | `1e89ef38dab4d712ca9a1ac5ed3710f0185e5c3381445d3996f53d35e9e73396` | `392c33afba2fea2984753c733782130b01fb94a484aa6ae70ec76d5f268496ec` | `ab76c707cdf8386a8914b21ae0f99d85ea70ebc1cbc147abc10afd7641137367` |
