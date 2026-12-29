# B72 · The first Crystal Snail door and the last pixel at the center

The first $07/0A marker at (5112, 679) accepts a walking X at
**5093**. On two approaches the XSharp trigger waits one player
visit longer. A second difference becomes visible with the contact
edge aligned. The camera advances three pixels where the CPU
advances two. Both differences are reproducible independently of
the [73-pixel vertical error](b72-snail-passage.md) and the
[impact timer](b72-snail-impact.md).

## What to check on Windows

At [999a448e](https://github.com/sharivan/XSharp/tree/999a448e642383ac27becbd99b747a622864db12)
use the standard vertical panels of X2 stage 06. Keep the fraction
of the last walking step and log the integer left edge before
presentation. Compare `BossDoor.OnSpawn`, `Entity.IntersectsHitbox`
and `BossDoor.OnPlayerCrossing`. Make two independent checks.

1. Compare the **whole-pixel** coordinates of the walking body at
   contact. The managed trigger excludes both extreme horizontal
   columns. The existing vertical span already agrees. Changing the
   common overlap function would affect unrelated triggers.
2. At the center, compare the *current* integer player coordinate
   with the left edge plus 128. The leading bound can be three
   pixels ahead, yet the player may only require two. The forward
   room-panel path already limits this extra displacement. Inspect
   the standard forward X2 path specifically.

The [comparison](../../../tools/parity/test_x2_snail_door.py)
keeps the engine unchanged. Its two diagnostic switches act only
on the temporary fixture. There is no per-visit input of player
coordinates, door states, destination times or camera positions.

| Approach | Contact visit | Incoming X in pixels | First opening in XSharp | First X2 crossing step | End of native slot |
|---|---:|---:|---:|---:|---:|
| Right ledge | 103 | 5093 + 200/256 | 104 | 156 | 355 |
| Wall jump 313 | 407 | 5094 | 407 | 460 | 659 |
| Wall jump 296 | 411 | 5093 + 122/256 | 412 | 464 | 663 |

The right ledge starts with the [CP2-based window](b72-snail-cliff.md).
The other two use the [same ledge on the left](b72-snail-passage.md)
and differ only in the last wall jump. The CPU continues through
retirement in all three runs. In the managed comparison the real
player starts walking one visit before contact, with confirmed
floor support. It receives Right throughout. The test loads the
packaged terrain, both door rows and their matching type 0 markers.
It runs the player, trigger, transient stage objects, panels and
camera scanner. Empty cells use the production X2 panel durations.
The full scene, enemy motion, initial approach in the engine,
rendering, sound and free movement after release remain separate.

## Inclusive edges

Use the [door listing](../native-code/x2/x2-pool-f59a-07.md)
at $01:DFC8 (file $00DFC8, no header). D=$1518, DB=$06,
M8/X8. The low byte of $09DA must differ from $58 and bit 4 of
$0A7D must be clear. Nonzero $0A08 additionally requires nonzero
$0A43. Each failure skips the comparison. The test checks these
guards on a fork of the right-ledge dispatch just before contact.

```asm
01:DFE0  REP #$10       ; accept word indexes
01:DFE2  LDX #$09D8     ; pass the player slot
01:DFE5  JSL $08D865    ; D still addresses the stage object
01:DFE9  SEP #$10       ; restore byte indexes, keep carry
01:DFEB  BCS $01:DFEE   ; C set includes exact equality
01:DFED  RTS            ; no admission
```

The two pointers at slot +$20 select four-byte descriptors.
The first two bytes are signed center offsets. The other two
are unsigned radii.

| Owner | Bus | File | Offset X, Y | Radius X, Y |
|---|---|---|---|---|
| Player | $06:A153 | $032153 | 0, −1 | 6, 14 |
| Standard door | $06:E371 | $036371 | 0, 0 | 13, 12 |

At $08:D865 (file $045865), admission covers 5093–5131 and
654–706 inclusive. Test every integer pair in 5091–5133 and
651–709 twice, once with both fractions zero and once with
both 255. Each 2,537-point grid contains 2,067 native contacts.
The XSharp trigger rounds both origins down and finds 1,961
contacts, X=5094–5130 and the same Y range. Setting its local
box to (−14,−13)..(14,13) restores all 106 missing contacts
per grid with the walking profile. Other poses and other door
families require their own descriptors.

## Why one extra pixel lasts 66 visits

Set age zero to the original contact. During opening the player
holds its incoming position. At age 52 the door changes to phase
$06, installs VX=$0074 and requests 5120. Ages 53–170 each add
116/256 pixel. Scroll reaches 5120 at 169. The equality test
on the following visit still allows the 118th movement, then
selects $08. At 252 the slot retires. The player animation flag
in the fixture stays off through the opening and returns at 52.

In the [camera pass](../native-code/x2/x2-camera-scroll.md)
D=$1E58, M16/X8. $00:DE54 (file $005E54) calls $00:DE9E to
follow the current integer position. $00:DE57 caps movement
before $00:E08F (file $00608F) clamps it to the **previously**
computed limits. Only later do $00:E166 and $00:E1BB compute
the next limits. The minimum advances from the current scroll
by two. The expanding maximum can also include the player's
positive integer displacement, read from $09DD minus $09FA at
$00:E1CC. Near the focus it can release to the exact request.

| Right ledge age | Player X | Incoming limits | CPU left | XSharp left with contact alone |
|---:|---:|---|---:|---:|
| 101 | 5115 + 252/256 | 4984–4984 | 4984 | 4984 |
| 102 | 5116 + 112/256 | 4986–4986 | 4986 | 4986 |
| 103 | 5116 + 228/256 | 4988–4989 | 4988 | 4989 |
| 104 | 5117 + 88/256 | 4990–5120 | 4990 | 4991 |

At 103 the previous whole-pixel increase allows 4989, while
5116 minus 128 is 4988. The managed extra step uses the older
focus. The difference survives through 168 and disappears at
the destination. The diagnostic control limits the proposed
forward step to the larger of two pixels and the current integer
distance past the center. It trims one pixel **once** on each
affected run. No condition uses the visit or the door address.

| Fixture | Right ledge, differing left positions | Jump 313 | Jump 296 |
|---|---:|---:|---:|
| Unchanged | 117 | 0 | 117 |
| Contact edge alone | 66 | 0 | 66 |
| Center limit alone | 117 | 0 | 117 |
| Both controls | 0 | 0 | 0 |

The 24 windows cover 6,072 managed visits across both object-slot
settings. With both controls, all 759 positions per setting match
in X and Y including fractions, camera X and Y, and door phase.
For the base scroll remove the positive three-pixel pulse only
when the CPU executes $00:E12B. The scanner activates the next
controller while the first is still crossing. The slot count
is checked separately. No claim extends to the final door, a
different stage, or a complete movie.

## Reproduce

From `tools/parity` set `XSHARP_TEST_ROM_X2` to the approved
image. Run `python -m unittest -v test_x2_snail_door.NativeContact`.
For the six tests set `XSHARP_TEST_CLOCK_BUILD` to the directory
of the existing .NET 9 XSharp.Tests build at the revision above
and run `python -m unittest -v test_x2_snail_door` with the
matching stage 06 package available. The test verifies its digest
and uses a temporary control project outside Git.
