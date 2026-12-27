# Byte in the X3 Maverick rooms

Event $47 shares the placed room with [Bit](X3-Bit.md). Each actor has
its own controller. PoliceOfficer handles admission, the exit lock,
dialogue lifetime, final hit, cleanup and music. The boss normally
registered for the level is restored after either conclusion.

## X3 USA

- $3C:C444 dispatches the body. $3C:C486 checks stage clearance,
  remembered stage ($1FD9 high nibble), weapon count and the two result
  bits ($1FD8 mask $0C). At five or six weapons the first encounter rolls.
  Seven guarantees it in the remaining uncleared stage. See
  [stage variants](../../levels/native-stage-variants.md).
- $3C:C50F initializes the body at room (192,-32). It drops at three
  pixels per update. $3C:C5B8 tests $1FB2 bit $08 for the introduction.
  $3C:C607 adds one HP every two ticks to 32, then starts command $1A.
- $3C:C6E2 uses selector 14 to launch the magnet on flag $40. Selector
  15 recovers. After a 60-tick facing interval, selector 1 winds up
  and selector 2 carries the four-pixel rush. A wall hit causes a shake
  and two 60-tick intervals before the next throw. A player contact
  instead leads to selector 3. Its marker creates the vertical carrier.
  After turning, $3C:C819 tests player minus officer in [-56,56) and
  [-64,64). Selector 6 gives the follow-up horizontal punch if in range.
- $3C:C9D9 explicitly stores projectile ID $1F. The entry at
  $00:F8D8 + 2 * $1F points to $00:F9D4, which calls $05:B333.
  The neighboring $39:AE36 handler belongs to projectile $2B.
  $05:B368 launches the magnet at +/-4 from (facing * 28,-2).
  The attached lifetime is $01E0 updates or until the rush hits a wall.
  $05:B4E0 uses the low byte of player X relative to 16 or 240.
  Distances 0-29, 30-49 and 50-71 repel by one pixel every 1, 2 or 4
  updates respectively. The clock is $09CC. $05:B38A and $05:B3C1
  create invisible carriers. Initial velocities in screen coordinates
  are -8 vertically with +1/16 gravity and +/-6 horizontally.
- $06:E3EC identifies the body, $06:EA5C the collision record and
  $06:E8A1 the 38 damage entries. $3C:C6AB checks the lethal weapon
  column against $0B, $14, $1C, $0E, $17. $3C:C913 sets $0C on
  destruction and $3C:C972 sets $04 on retreat.

Stage load 17 at $08:914C provides graphics $CC. The build reads 172
static tiles, the palette source at $0C:F1C8, pose-specific transfers
at $05:F505, 43 assemblies at $0D:B59A, script $3F:C413 and dialogue
entries $35 through $37 via $39:C1BC. No alternate level or redrawn
sprite is required.

## Regression scope

ByteRoomTests checks the dispatch, transfers, pose records, animation
script, dialogue and resistance bytes against the local ROM. It also
exercises both sides of the magnet, the throw marker and the range
boundaries for both follow-up branches.

LevelSmoke --byte-room uses installed X3 packages 01 and 02. It prepares
seven acquired weapons (including inventory entries for unported weapons),
a destroyed Bit, invulnerability and the approach to the entrance.
It enters using directional input. Hornet uses 30 setup damage and
an actual Tornado Fang for the lethal hit. Buffalo checks both magnet
directions, disables invulnerability for a rush, checks capture and
release, then supplies a synthetic retreat hit. Both runs check that
the exit opens and the stage boss is restored. Each loads the same
Doppler I package with automatic progression and verifies the exclusive
presence of the expected boss.

These are targeted room checks. Remaining gaps include exact wall and
ceiling contacts in all eight rooms, the native freeze during certain
impacts, dash dust, sound timing, an independent introduction flag on
retry, and live original comparisons of carrier and defeat timing.
The [shared X3 defeat](../review/X3-BossDefeat.md) now follows the
original dispatch and effect tables. Whole-movie parity remains unverified.
