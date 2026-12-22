# X3 Mud Pourer (event 3F)

Verified against the supplied X3 USA revision `B226F7EC59283B05C1E276E2F433893F45027CAC`, packet `x3/3f-mud-pourer`. The $07:F989–FBDA controller span has SHA-256 `168aca4e8dacb5fc4cd258d1fe8d2fb342a53ce6e4f370d8fcf1fae3eb597140`.

- $07:F99B overrides the initial $06:E3C4 enemy row with 16 HP and zero damage. The active dispatch calls contact helper $04:CB31 only during descent and spread. It has no ordinary weapon collision pass. $06:C6CB and $06:C6D5 describe the two contact shapes.
- $07:FA10–FA49 decrements two signed counters. Counting the first arm update as 1 gives warnings at 2, 13, 24, 35, 46 and 57. The next expiry selects growth at 68. The $3F:A588 script table uses two updates per image for growth, fall and spread. Entering a terminal image switches the selector in that same update. First descent occurs at 95.
- $07:FA61–FACA moves the mass down four pixels per update. $07:FB6E uses the actual Y delta for an overlapping player. $07:FB92 places overlapping players at body Y + 20 during spread. After 42 spread updates the body returns to the source. The 96-count delay precedes a fresh initialization and arm.
- $02:D859 allocates effects. $02:F65B handles alternating warning drops, $02:F6F6 the owner-linked puddle and $02:FD2B the paired fragments. $06:DAE6 and $06:DAF6 match the existing fragment controller tables. The packet's suggested shot images 16–19 belong to the body spread. Existing images 36–38 are used for effects. No hostile shot is created.

The focused `CommonEnemyIntegrationTests.MudPourer*` cases exercise placement, culling, warnings, animation boundaries, movement, contact, effects and restart. The previous generic idle actor could never enter this sequence.

## Terrain, contact and timing

- $07:F9EC tests the draw window before the active phase. Losing the draw flag selects removal on the following update. XSharp marks a proximity retirement and honors the object's offscreen setting. The body and warning drops use the active viewport.
- $04:C17B reads the second five-byte record at $06:C6D0. The first floor sample is one pixel right of the origin, followed by the sides at -12 and +14. The bottom is +34. With default lookahead 4, a flat floor starting at 192 can already trigger impact at Y=154. $04:C5EB corrects the integer origin to 157. Special materials can still fall back to the engine collider.
- $04:CB31 and $04:CC5C check contact. Zero damage returns success via $04:CD65. $07:FB6E and $07:FB92 write only integer words, preserving both player fractions. XSharp excludes immune players and mounted pilots from direct displacement. The separate armor branch at $04:CE8F remains open.
- $02:F667 initializes without integrating. $02:F6D9 submits even remaining counts before movement. $02:F6A5 selects mode 4, then $02:F6F1 releases the slot on the next dispatch. Puddles use the owner flag at $02:F717. XSharp keeps individual warning owners. Concurrent replacement of the shared native pointer at $7F:CD90 remains unverified.

## Regression scope

Level 07 contains all seven placement lifetimes. The muted level smoke test follows the placement at (1664, 1400) through first movement at update 95, impact at (1664, 1405) on 96 and return after 42 spread ticks, both with and without original object slots. This exercises the exported map and XSharp scheduler. No original movie, rendered-frame comparison or whole-scene parity is claimed. Unknown placements use the first lifetime.
