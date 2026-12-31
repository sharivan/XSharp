# B195 · Where the Kaiser body hides its last linked part

ENG-20261229-16, X3 USA. At the controlled combat entry the [BG2
page](b195-kaiser-layers.md) and the four actor records have
**1,530 opaque intersections**. BG2 wins at **155** of them.
The hidden points belong to `$44/02`. No other actor or background
participates in this comparison.

## First contact between the planes

Use screen X and the OAM Y row. For example, at (157,134) the
first opaque object is slot 58, from `$44/02` with palette index
195. The map source is (105,135), palette index 95. High BG2
covers OBJ2. At (167,90) the first object is slot 16 from `$5F`
with palette index 207. Its OBJ3 outranks the opaque source at
(115,91), also index 95. These numbers identify CGRAM entries.
They do not specify final RGB values.

| Queue 6, in order | First opaque OBJ points | Also opaque on BG2 | Winner there |
| --- | ---: | ---: | --- |
| `$5F` | 124 | 124 | OBJ3 |
| `$44/04` | 2,618 | 504 | OBJ3 |
| `$44/00` | 865 | 747 | OBJ3 |
| `$44/02` | 804 | 155 | BG2 high |

Keep the [controller's horizontal offset](b195-kaiser-layers.md#engine-checks)
separate from the BG2 scroll. At entry, substituting 76 for 716
reduces the intersection count to 0. Keeping 716 and raising
only OBJ2 to OBJ3 leaves all 1,530 intersections but reduces
the number won by the background to 0. Changing one input
at a time isolates displacement from priority. These are projected
controls. They do not run the Windows renderer.

## Movement through both reversals

Visit 0 is the end of the [opening](b195-doppler-final.md), visit 827
on its original clock. Coordinates are integers. Poses are the low
seven bits of `+$17` in the queue order above. Slots count the
projected pieces excluding the reserved 16. OBJ points count each
screen coordinate once after selecting the first opaque object. The
last two columns count the intersections with BG2 and the subset
where BG2 wins.

| Visit | Body X,Y | HOFS,VOFS | Poses | Slots | OBJ points | Shared | BG2 wins |
| ---: | --- | --- | --- | ---: | ---: | ---: | ---: |
| 0 | 1972,2688 | 716,-512 | `28/00/0B/0E` | 55 | 4,411 | 1,530 | 155 |
| 3 | 1972,2687 | 716,-511 | `28/04/0B/0E` | 59 | 4,411 | 1,621 | 155 |
| 67 | 1972,2623 | 716,-447 | `28/05/0B/0E` | 53 | 4,419 | 1,452 | 155 |
| 68 | 1971,2623 | 717,-447 | `28/06/0B/0E` | 55 | 4,607 | 1,452 | 155 |
| 151 | 1888,2623 | 800,-447 | `28/05/0B/0E` | 53 | 4,419 | 1,452 | 155 |
| 152 | 1888,2623 | 801,-447 | `28/06/0B/0E` | 55 | 4,607 | 1,461 | 185 |
| 175 | 1888,2688 | 801,-512 | `28/00/0B/0E` | 55 | 4,411 | 1,536 | 185 |
| 560 | 1888,2623 | 801,-447 | `2B/08/0B/0E` | 52 | 4,534 | 1,460 | 185 |
| 561 | 1889,2623 | 800,-447 | `2B/09/0B/0E` | 54 | 4,654 | 1,460 | 185 |
| 643 | 1971,2623 | 718,-447 | `2B/08/0B/0E` | 52 | 4,534 | 1,460 | 185 |
| 644 | 1972,2623 | 716,-447 | `28/00/0B/0E` | 55 | 4,411 | 1,530 | 155 |
| 667 | 1972,2688 | 716,-512 | `28/00/0B/0E` | 55 | 4,411 | 1,530 | 155 |

The [left clamp](../native-code/x3/x3-shared-059c9d.md) at
`$05:9C38–49` increments the offset once more on visit 152, while
returning the body to the same X. The map consequently shifts left
one pixel relative to the body. On visit 644, `$05:9C5D` restores
the offset to 76. For all 668 successive controls, body screen X plus
HOFS modulo 256 is 129 at visits 152–643 and 128 elsewhere. Body
screen Y plus VOFS modulo 256 stays 128. The projection uses
`(x + HOFS, y + VOFS + 1)` modulo 256. The extra row converts OAM
Y to the background sample scanline.

## Reproduction and limits

Run `python -B tools/parity/native_x3_kaiser_occlusion.py` in XSharp with
`XSHARP_TEST_ROM_X3` set. Add `--write` to regenerate the table. The
image SHA-1 is `B226F7EC59283B05C1E276E2F433893F45027CAC`. The test uses the
following private inputs in memory.

| Use | Descriptor on bus / file | Stream on bus / file | Output bytes |
| --- | --- | --- | ---: |
| Stage characters `$7C` | `06:F99E / 03799E` | `25:FF81 / 12FF81` | 19,776 |
| Map `$C2` | `06:FAFC / 037AFC` | `29:C989 / 14C989` | 2,048 |
| OBJ characters `$CF` | `06:FB3D / 037B3D` | `2A:B464 / 153464` | 7,680 |

The stage transfer at `$06:F4FF` begins at VRAM word `$1100`.
The [object program](../native-object-programs/x3.md) for stage 13,
selector 3, starts at `$08:90BD`. The map contains 5,822 opaque
points. Tile zero is transparent in the forced-blank initialization.

After the isolated opening, restore the settled HalfX record from
the [ascent and page checks](b195-kaiser-layers.md). Keep the foreground
camera at (1792,2560). Run the projectile and enemy passes followed by
the secondary camera, then check the four scroll port stores on each
visit. At the 12 selected visits, take the four queued pointers,
repeat selection at `$02:D65B`, run the packer at `$03:8DA0` and CX4
command zero, and compare all accepted entries to the assembly
projection. Reject missing tiles and possible line overflows.
Use mode 1 with BG3 priority enabled, retaining just OBJ and BG2.

These tests isolate the two layers on the same update. The actual
display can combine an older OBJ transfer with a later scroll.
Checking that delay, camera shake, BG1, windows, shots, HUD and color
math requires a second-form display capture. The [private
ascent](b194-doppler-ascent.md) only reaches the first form.
