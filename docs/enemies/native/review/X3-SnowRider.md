# X3 SnowRider

Revision B226F7EC59283B05C1E276E2F433893F45027CAC, packet `x3/23-snow-slider`, event 23.
This review covers the mounted branch of $07:DE81. The foot branch has a separate pilot review.

- $07:DE93..DEF8 initializes the facing, horizontal speed of 640 subpixels per tick,
  turn acceleration of 16 and 48-tick shot timer. $06:C1A0 supplies the contact box.
  The two mounted poses at $3F:91A1 alternate every two updates.
- $07:DFD4..E042 moves first, then updates the shot clock. $07:E192 tests the low
  two map bits at horizontal offset +16 or -32 and vertical offsets +10 and +18.
  A solid upper sample stops the rider immediately. With a clear upper
  sample, a missing support also stops it. The speed stays fixed for 129 waiting
  updates, until the signed countdown underflows. Acceleration starts with a
  zero-displacement tick and ends after one move at full speed.
- $07:E10A..E167 copies the integer origin into projectile 01. The mounted branch
  $08:BC6B..BCC8, $08:BD1F..BD74 and $08:BE13..BE56 uses the $06:D113..D126
  rear launch offsets and speeds. Initial vertical velocity is -4 in engine
  coordinates, with +0.25 applied before each move. The terrain sweep uses the
  smaller of the two boxes at $06:D0FF.
- $07:DF91..DFD3 reinitializes the destroyed vehicle as an airborne pilot.
  Engine destruction spawns one pilot with `Ejected` set before initialization.
  Camera retirement ($02:D58A and $07:E0DC) skips this path.

`X3SnowRiderReviewTests.cs` covers probes in both directions, pose changes,
turn and acceleration boundaries, pellet timing, motion, retirement and ejection.
The previous idle controller skipped movement, fire and pilot creation.

## Slot ownership

At $07:DFC4 the mounted actor changes form in the same record. When original
slots are enabled the two XSharp actors transfer ownership of that record
without freeing it. This retains the address, bytes and position even with
all 15 enemy slots occupied or a lower address available. The placement
cannot spawn again while its pilot is pending or alive. Killing the pilot
releases the record using its last position. XSharp still needs a separate
engine entity for the pilot. At the global entity limit, ejection can fail
even though it requires no additional native enemy slot.

Both forms call $02:D8DE, which scans eight 64-byte enemy projectile
records from $1318 through $14D8. A failed call at $07:E10A still resets
the mounted timer to 48. $07:E123 consumes the pilot's firing pose even
when full. The direct foot placement tests exercise updates 77 and 178
and verify no delayed launch between them.

$07:E136 copies only integer coordinates. $08:BE13 and $08:BE2D add muzzle
offsets to those words. The old +04 and +07 fractions survive spawn and
the +05 and +08 writes during capture at $08:BD95. $08:BC90 sets +28
to 2 for both forms. The Frost Shield sees this value in slot order even
though the rear pellet freezes X without direct damage. The tests cover
the last free slot, its reuse by the other form, and a full list.

## Projectile retirement

$08:BC6B selects the main handler by +01. The flight handler at
$08:BCFD calls $02:D636 and then dispatches by projectile type. A rear
pellet outside the camera margin or blocked by terrain sets +01 to 04
at $08:BD2D before moving or checking player contact. After capture,
+02 = 04 selects the shatter handler at $08:BDBC instead. It requests
three fragments and then sets +01 to 04. The next main dispatch runs
$08:BD09 and $02:D933, clearing words +00, +02, +0E and +2C.

In original-slot mode the terminal actor is hidden and stops contacting
the player. Its record stays occupied until that next update. The
unbounded mode removes it on the terminal update. Direct removal by a
shield or cleanup still bypasses the extra update. Unit tests cover both
flight exits and shattering, including the fragment count after release.
See the [pilot bullet](X3-SnowRiderPilot.md#bullet-flight) for the timer
branch of the same dispatcher.

## Weapon damage

Both branches call $02:E15C at $07:DE93. The event record at $06:E338
loads 3 contact, 9 HP and receiver 02. $04:CEDE uses weapon +0A to index
$06:E55D, including 3 for a normal buster, 5 for a dash lemon or half
charge and 9 for a full charge. The full charge therefore ejects a fresh
rider in one hit. The separate pilot starts with 9 HP again. State 06
bypasses $04:CB74 while rising. At $07:E043 the transition into state 08
re-enables damage on the first descending update.

The X3 table is shared with other confirmed receiver 02 actors. Foreign
profiles, custom damage and unknown columns retain the engine fallback.
The tests cover the dispatch, actual HP changes and both sides of the
apex. These checks do not establish all secondary weapon effects.

## Pellet terrain and update order

$08:BD1F checks camera admission and the preceding displacement with
$04:C0F7 before the next $02:D6F8 motion and $04:CB31 player check.
The 12 by 12 contact area and the centered 6 by 6 terrain box are
distinct records at $06:D0FF. The pellet uses the latter and an inset
of zero for the horizontal samples. A hit retires it before it can
freeze a player occupying the same location.

The shared projectile probe also serves the detached Frost Shield
($01:BCB0). $04:C1E5 tests the moving side at its middle and corners.
$04:C126 compares integer Y and branches to $04:C11E on a tie.
For the pellet, upward velocity still selects the ceiling on that tie.
$04:C4F7 samples four pixels below the bottom. Only the center sample
can land on slopes because $04:C1B0 clears the enabling bit for corners.
The probe reads live 16-pixel cells and preserves the fractional position
on correction. The shield retains its tested floor sampling on equal Y.

The tests cover flat and slippery floors, the top of a ladder, water,
center versus corner slope samples, fractional movement near the apex,
and both leading corners against a simultaneous player contact.
Special material responses such as mud and slope bases and the shield's
upward equal-Y case still need separate reference checks.

## Rear pellet contact

- $08:BD45..BD74 checks player health and immunity before the overlap test
  at $04:CB31. Immune contact leaves the shot in flight. Successful contact
  requests player action $1E via $04:D1CA, selects animation 2 and starts a
  30-update hold with no direct damage.
- $08:BD75..BDBB checks that the player action is still active and follows
  integer player X and Y minus one. $3F:91AE shows poses 3, 4 and 5 for
  2, 3 and 4 updates. Pose 6 holds until release.
- $08:BE57 counts one press per update with any new input in $AC or $AD.
  The final update counts before the threshold check. Eight or more presses
  release X via $04:D1EF at the end of the window. Otherwise both counters
  reset. Blizzard Buffalo uses the same rule at $01:D114 after its own startup.

XSharp uses the pellet as the owner of the on-foot hold. Losing ownership,
taking damage, removal, GodMode or NoClip ends the effect. The tests exercise
persistent overlap, held inputs, failed windows, competing locks and restoring
a snapshot one input before release. The packaged level check
`X3/02.xlevel 2 --snow-rider` injects a pellet at the checkpoint and runs
the normal input and collision loop for two full windows. It checks that X
stays still without firing or losing HP, then regains control.

## Capture ownership and shattering

$07:E15C records the firing slot at +3C. $08:BD3B reads its +3B latch
and $08:BE04 toggles the latch on capture and release. The engine keeps an
owner reference instead of a raw slot address. A second pellet cannot steal
the hold. Removing an older pellet cannot release a newer capture. The
references survive the named snapshot test. Cleanup and cheats release X
without creating fragments. Loss of the player action and normal escape
both select substate +02 = 04, which emits the fragments on the next dispatch.

$08:BDBC requests selector 3 three times. $07:DF91 and $07:E0B6 request
selectors 4..7 for the vehicle and 13..16 for the pilot. Reading the pointers
relative to $3F:917F gives pose 7 for ice, 15..18 for the vehicle and 19..22
for the pilot. All are already in the supplied assembly. The common effect
$2B at $02:FD2B uses the same speed tables and gravity as the Escanail pieces.
Each request competes independently for a 32-byte slot starting at $1818
in original-slot mode. Failed requests do not postpone escape or ejection.

The packaged test also checks the setup tick, alternating fragment visibility
and retirement. Unit tests cover 0, 1 and 2 remaining slots and retained
fractional coordinates. Special terrain, secondary weapon effects and
full-scene timing remain open.

## Character-specific ice anchor

$08:BD85 reads $0A8E and adds eight pixels to the ice Y when nonzero.
This is the character selector, independent of X's equipped armor.
The player record starts at $09D8, so its direct-page +B6 is $0A8E.
$04:80C3 initializes it to zero. The character change at $00:CA65 toggles
bit 1 of $1FFF and requests player action $76. $04:8DC3 clears that bit
in +B6 and copies the requested bit from $1FFF. It loads graphics index
$5A or $5C and switches between the saved HP and a 28 HP character.
The intro also sets both selectors at $03:AC74 and clears them at
$03:B2F1. The ordinary gun reads this same selector at $01:8BA9.

Keep the X-only hold at integer Y minus one for every armor combination.
The Y plus seven branch belongs with playable Zero support. It does not
apply to a Zero NPC or to an X player carrying the Z-Saber.

## Movement trail

$07:DECB sets a 16-update clock. $07:DFD4 and $07:E019 call $07:E168
after movement and the weapon timer. The 129 stopped updates skip the dust
clock. The zero-displacement acceleration tick counts. $07:E174 requests
a puff 28 pixels behind and 16 below the moved origin. Allocation failure
still restarts the clock. $02:DF8A uses group $17, selector 0, with no
horizontal motion and a rise of 192 subpixels per update.

The controller at $02:F35B samples the previous end marker before advancing
$3F:A98E. The 24 submitted poses use images 3, 4, 5, 6, 7 and 31. The
existing WallSlideEffect sequence stores the same six images as the
Buffalo trail in the opposite direction. SnowRiderTrailTests checks the
mirrored common sheet against each Buffalo crop. The last six pixels
occupy a padded 14x14 cell and require a four-pixel vertical correction.
No artwork is added. Tests cover the two directions, frozen timer,
full pool, retained subpixels and the terminal update. This comparison is
between repository sheets and does not certify live PPU output.

## Mounted terrain check

```asm
07:DFDE  LDA #$0A
07:DFE0  JSR $E192     ; Probe Y+10 first, after movement
07:DFE3  BNE $DFEC     ; Obstacle, skip the support read
07:DFE5  LDA #$12
07:DFE7  JSR $E192     ; Probe Y+18
07:DFEA  BNE $DFF4     ; Continue with support
07:DFEC  LDA #$02
07:DFEE  STA $02       ; Begin the wait
```

Research snapshot `3710007c` supplies the upper-obstacle case.
`X3SnowRiderReviewTests` checks the sample order in both directions.
The Buffalo smoke test follows the placement at (5168,910) through 45 moves
to (5055.5,910) and 129 stationary updates with and without Catfish defeated.
