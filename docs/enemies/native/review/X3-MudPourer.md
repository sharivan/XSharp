# X3 Mud Pourer (event 3F)

Verified against the supplied X3 USA revision `B226F7EC59283B05C1E276E2F433893F45027CAC`, packet `x3/3f-mud-pourer`. The $07:F989–FBDA controller span has SHA-256 `168aca4e8dacb5fc4cd258d1fe8d2fb342a53ce6e4f370d8fcf1fae3eb597140`.

- $07:F99B overrides the initial $06:E3C4 enemy row with 16 HP and zero damage. The active dispatch calls contact helper $04:CB31 only during descent and spread. It has no ordinary weapon collision pass. $06:C6CB and $06:C6D5 describe the two contact shapes.
- $07:FA10–FA49 decrements two signed counters. Counting the first arm update as 1 gives warnings at 2, 13, 24, 35, 46 and 57. The next expiry selects growth at 68. The $3F:A588 script table uses two updates per image for growth, fall and spread. Entering a terminal image switches the selector in that same update. First descent occurs at 95.
- $07:FA61–FACA moves the mass down four pixels per update. $07:FB6E uses the actual Y delta for an overlapping player. $07:FB92 places overlapping players at body Y + 20 during spread. After 42 spread updates the body returns to the source. The 96-count delay precedes a fresh initialization and arm.
- $02:D859 allocates effects. $02:F65B handles alternating warning drops, $02:F6F6 the owner-linked puddle and $02:FD2B the paired fragments. $06:DAE6 and $06:DAF6 match the existing fragment controller tables. The packet's suggested shot images 16–19 belong to the body spread. Existing images 36–38 are used for effects. No hostile shot is created.

The focused `CommonEnemyIntegrationTests.MudPourer*` cases exercise placement, culling, warnings, animation boundaries, movement, contact, effects and restart. The previous generic idle actor could never enter this sequence.

The engine supplies terrain resolution and player hitboxes. Native ride armor contact, player immunity details, scheduler order, simultaneous owners sharing the original scratch pointer, offscreen reactivation and rendering remain unverified. Unknown placements use the first droplet lifetime. No live comparison or frame parity claim.
