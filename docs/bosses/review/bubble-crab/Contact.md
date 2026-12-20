# Bubble Crab contact and sound

Static review of X2 USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
Addresses and actor/command IDs use hex. Damage, indices and geometry use decimal.

## Collision and damage

`$08:D865` compares the integer coordinates of the two combat records.
Equality on both axes counts as contact. The horizontal offset reverses when
the sprite faces right. The second half of each ten-byte record supplies the
terrain probes. The following centers are relative to a left-facing actor.

| Actor | Address | Center | Radii | Terrain inset | Damage to player | Receiver |
| --- | --- | --- | --- | --- | --- | --- |
| Body | $06:C644 | −2, 0 | 16, 16 | 12 | 3 | 8 or 5 |
| Raised claws | $06:C64E | −3, −13 | 22, 29 | 12 | 3 | 8 or 5 |
| Barrier | $06:C6A0 | 0, 0 | 28, 28 | 0 | 2 | 11 |
| Linked shot $09/00 | $06:DEB6 | 0, 0 | 14, 9 | 0 | 2 | 3 |
| Spread $09/04 | $06:DEC0 | 0, −1 | 8, 6 | 3 | 2 | 3 |
| Summon bubble $09/06 | $06:DECA | 0, 0 | 12, 12 | 3 | 2 | 3 |
| Summon $25 | $06:C9F0 | 0, −1 | 8, 6 | 3 | 2 | 8 |

The raised claws keep the ordinary terrain box. The other six records
have matching terrain and combat geometry. The host must still respect each
actor's scan phase. For example, `$07:E689` only calls the player check for
the moving linked shot. Spread and summon bubbles also scan weapons.

The body calls `$08:D752` before `$08:D79A` at `$07:C2F9` and `$07:C30A`.
The barrier and summon bubble each block their owner's weapon scan through
field `+$30`. Player contact remains possible. The weapon scan takes the
first eligible overlap, starting at `$10D8` in 64-byte steps. The result's
high HP bit is a hit flag. Remaining HP occupies the low seven bits.
`$08:DB3B` chooses hit direction from horizontal velocity. At zero velocity
the integer shot X must be at least the actor X to face right.

`$08:DA9B` fetches the receiver's offset relative to `$06:F3A4`, then adds the
weapon column. Rows 3, 5, 8 and 11 start at `$06:F4C8/F430/F53A/F5AC`.
All four reflect column 7. During hurt, row 5 accepts only columns 4 and 29
for 8 and 1 damage. Both Spin Wheel columns (10 and 19) break the 35 HP
barrier with 127, while body damage is 3 and 4. The normal wheel selects
the long dash response.

**Correction to the earlier encounter survey.** Row 11 begins just 37 bytes
before row 12. The final three values at columns 35, 36 and 37 are 7, 127
and reflection. The ordinary body's final two values are 7 and 127.

## Sound context

`$07:C0DA` loads `$5D` before calling `$00:849D`. The subsequent conditional
song request uses `$27`. For the installed schema 3 captures, `Overlay-5D`
loads banks `4D/4F/50/53/5D`. The stage's `Song-15` uses `4E/53/55/5D`.
All six encounter commands below have equal PCM hashes in these two contexts.
The overlay remains the encounter's explicit selection.

| Call to $00:851E | Command | Event | Context | Samples at 32040 Hz |
| --- | --- | --- | --- | ---: |
| $07:C21E | 75 | Challenge | Overlay-5D | 20079 |
| $07:C271 | 15 | HP tick | Common | 3193 |
| $07:C317 | 21 | Accepted body hit, including lethal | Common | 13146 |
| $07:C7EA | 3F | Successful linked shot allocation | Common | 11533 |
| $07:CA21 | 71 | Barrier | Overlay-5D | 11903 |
| $07:CAF3 | 72 | Guard with frame bit 0 clear | Overlay-5D | 16140 |

The local `Common` manifest lacks commands 71, 72 and 75. Its entries for
15, 20, 21, 2A and 3F match the overlay PCM hashes. The FLAC files for
these checks matched the respective manifest SHA-256 values. This verifies
asset selection independently of speaker output or live SPC arbitration.

`X2BubbleCrabContactTests` checks inclusive boundaries, mirrored guard,
separate child receivers and reaction values. Setting `XSHARP_TEST_ROM_X2`
also checks all 152 table reads, seven records, the overlay request and six
cue call sites against the supplied revision.
