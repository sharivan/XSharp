# B59 · X2 Beetron contact and recovery

The [B57 wall runs](README.md) place X near the horn on both stage 04
markers, with no weapon. The [contact tests](../../../tools/parity/test_x2_beetron_contacts.py)
add isolated player and shot positions to the [same activation path](../native-code/x2/x2-shared-07d47b.md).
The [contact listing](../native-code/x2/x2-shared-07d6b6.md) checks
which descriptor each probe uses. All offsets below use the integer
player or weapon origin minus the right-facing body origin.

## First difference at the platform

With an active, tracking body, place the player at **(+20,0)**.
Both implementations have a platform centered at (+20,-11), with
radii 15 and 7. Both give the player a six-pixel push to the left.
The first difference occurs when Beetron chooses its next action.

* The CPU writes player side bit one at `$0A04`. Actor offset `+$2C`
  stays at `$80`. The mask at `$07:D222` leaves zero, so the corrected
  offset (+14,0) starts windup. The body test takes four HP.
* At XSharp `999a448e642383ac27becbd99b747a622864db12`,
  `Beetron.Platform.cs:36–40` keeps the side result.
  `Beetron.cs:103–112` in `XSharp.Enemies.X2/Enemies/Functional`
  starts Lift on any nonempty result. The same condition also applies
  to an underside contact.

For a top control use (+20,-25). The player moves up two, actor
`+$2C` becomes `$81`, the current vertical speed clears and the CPU
enters Lift. At (+20,+5) the ordinary player moves down three, remains
in body range and does not trigger Lift. The actor is now eight
pixels above the corrected target, so tracking continues. The tests
repeat these comparisons at all three B57 coordinates.

### Deck ranges

Both player shapes require X from -1 through 41 inclusive. The
bounds apply before movement, with the actor and player camera gates
open. A side result can have zero correction at either X endpoint.

| Player shape | Top, player bit 4 | Side, bit 1 or 2 | Underneath, bit 8 |
| --- | --- | --- | --- |
| Ordinary $A153 | -31 through -25 | -24 through 4 | 5 through 11 |
| Dash $B045 | -31 through -25 | -24 through -8 | -7 through -1 |

Only the top sets the actor carry flag. After the action, `$08:CD2E`
adds the corrected integer displacement to the rider. Player fractions
`$57` and `$A1` survive. The ceiling-bit branch at `$07:D625`
is also conditional on this flag.

The entrance target height is 2336. With a rider and controlled
starting Y 2338, visit 11 reaches 2335 + 240/256 with native upward
speed 88/256. Visit 12 changes substate at the same position and
speed. Visit 13 integrates 80/256 upward. At X offset 42 the next
adjustment finishes without transport and returns to tracking.

## The horn, the upper rear and the player

Each actor visit tests the deck first. The action updates position
before the weapon and damage tests. The following shapes have different
uses. Radius comparisons are inclusive.

| Descriptor | Center | Radii | Use |
| --- | --- | --- | --- |
| $C932 | (+20,-11) | (15,7) | Solid contact before movement |
| $C950 | (+54,0) | (5,11) | Extra weapon probe while flag $02 is set |
| $C946 | (-12,-20) | (13,9) | Upper rear weapon probe, retained on a damaging hit |
| $C928 | (+13,0) | (39,11) | Ordinary body |
| $C93C | (0,-2) | (30,15) | Body after the strip edit |

With no weapon and player shape `$A153`, the ordinary body overlaps
X from -32 through 58 and Y from -24 through 26 **after deck correction**.
The dash ends at Y 14. In particular, (+58,0) hurts and (+59,0) does
not, even after the drill spins. A hit writes the player request
`$8E`, sets `$0A62` and changes 16 HP to 12 plus the high marker.
Armor mask `$04` changes that result to 13. Test the unarmored case
against the profile's damage three separately. The camera admission
path sets HP 48 on the enemy in `Beetron.ContactWait.cs`.

A normal buster with descriptor `$B5DA` has radii 4 and 4. At Y zero,
before spin, hits from X -30 through 56 use damage row two. The spin
request enables a new first probe. X 45 through 63 now reflects on row
zero, X 44 still hits the body and X 64 misses both. Normal, intermediate
and full buster controls take three, five and eight points respectively
on row three. The same shots at (+54,0) reflect without reducing HP.
The tests let the weapon dispatch prepare the slot and supply the
relative origin before each contact.

The final player comparison uses the shape that survived this scan.
A normal shot at (-29,-20) hits the upper rear. This leaves `$C946`
for the player comparison and a player at (+54,0) is safe. Move that
shot to (-30,-20) and it misses. The body descriptor is restored and
the same player takes damage. After the wall edit, player (+20,-25)
can take damage from `$C93C` even on the last carried visit. Health,
visibility, prior damage and the current descriptor must all match
before comparing frames.

The managed source uses `Definition.Hitbox` for the active body in
`XSharp.Enemies.Common/ContentEnemy.cs:92–100`.
`Beetron.Platform.cs:43–46` suppresses top damage. The common
weapon override at `ContentEnemy.cs:262–272` only selects a directional
reflection for FrontalShield. Beetron declares Normal defense. Check
the phase-dependent horn separately in the actual runtime. No host
collision trace or rendering was run here.

## Windup and the ordinary wall

Use the first successful alignment as relative tick zero. This is
visit 98 in the [B57 table](README.md). The XSharp fixture
`XSharp.Tests/X2BeetronReviewTests.cs:12–16,158–173` runs one
PreThink, DoFrame and PostThink per tick. Its alignment and twelve
further ticks are stationary. Lines 97–111 expect the next tick to
move 24/256 pixel. This provides a separate check on both endpoints.

| Transition | Native relative tick | XSharp source and test |
| --- | ---: | ---: |
| Alignment, no motion | 0 | 0 |
| Body request 3 or managed Attack name | 1 | 0 |
| Drill and jet spin requests | 1 | 1 |
| Horizontal jet and charge armed | 23 | 12 |
| First horizontal displacement | 24 | 13 |

The body name and native program are separate observations. The
first directly comparable **jet** difference is relative tick 12.
The first **motion** difference is 13.

For the ordinary wall control start the entrance actor at Y 2712
after activation, holding the target at the same height. Tick 56
hits the solid cap `$3B` at X 331 + 152/256. Three `$2B` records
start at (383,2712), both links remain and the maps stay unchanged.
Speed reverses to -792/256. Ticks 57–89 add 24/256 and integrate,
ending at X 282 + 24/256 and zero speed.

The checks at 90 and 91 fail. On 92 the body requests program 4,
the drill consumes `$0B` and the jet consumes `$10`. The horn mask
remains through 113. Tick 114 clears it and requests program zero.
Tick 115 can start another windup. A matched managed rebound in
`Beetron.cs:149–162` would request both partner changes and enter
Align at 90. Matching the speed alone therefore misses both waits.
