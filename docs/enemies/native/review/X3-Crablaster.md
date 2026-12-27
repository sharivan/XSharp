# X3 Crablaster discharge during patrol

X3 USA, event 11 (hex), source packet `x3/11-crablaster`. The existing
[Tornado Fang encounter](../../../parity/x3-tornado-fang/README.md#crablaster-contact)
ends at the first post-discharge rest for the surviving body. The subsequent
turn is covered here by static source review and a synthetic regression.

The body keeps its discharge stage across strides and turns ($07:B786..B7CA).
After the first ring allocation, $07:B839..B888 enters patrol with stage 2.
The next turn arms one tick, then stage 3 lasts 144 active updates and stage
4 lasts 29 before patrol resumes. Only stage 1 requests a new ring. The
previous controller reset the stage during patrol and requested another
ring on each turn. A destroyed discharge separately clears the stage at
$04:F1F0 after its release countdown.

The attached projectile reads the parent's stage at $04:F143. On clock
phase 3, $04:F184 chooses selector 0F during stage 3 and 0E otherwise.
The supplied assembly 20 animation metadata gives 31/32 and 31/30,
respectively, with two ticks per image.

`CrablasterKeepsOneDischargeThroughPatrolTurns` checks the first turn
at an unsupported edge and after six strides, on floor and ceiling. It
checks timer boundaries, the same attached receiver, tracking, velocity,
script changes and the return to rest. The old controller would load 29
instead of 144 on the first update after the turn.

## Limited projectile slots

$07:B817 requests two sparks independently, left before right. Each call
to $07:B930 attempts allocation before reading the muzzle offsets at
$06:BDCD or emitting sound 38. A single free slot therefore gives one
left shot and one cue, including on a ceiling. Coordinates are written
as integers, preserving each reused slot's own fractions.

$07:B85A always sets +3B, the 29-count timer and stage 4 on return from
$07:B989, even if the projectile pool was full. $07:B729 then bypasses
the body weapon and player checks. Freeing a slot later does not repeat
the request on the next turn. When present, the ring copies the integer
Y and X words at $04:F154, retaining its own fractions. After the release
countdown, $04:F1E3 clears the parent flag and resets patrol counters.

The additional tests in `X3CrablasterReviewTests.cs` exercise zero, one
and two free slots, retained fractions and the failed discharge through
the next turn. The allocation cases use controlled slot contents.
Independent capture of the failure path and whole-scene parity remain open.

## Lateral spark submission

The [projectile handler](../../../parity/native-code/x3/x3-actor-crablaster.md)
returns at $04:F093 after initialization. $04:F100 moves first, tests
terrain and checks player contact against the preceding submission.
$04:F114 then submits through $02:D636. During the final blinking phase,
$04:F1DE uses the same window on the selected ticks. Crossing the margin
alone does not retire a spark.

In the X3 USA Frost Shield capture, the rotor holds $1318 and the two
vacant arc records $1358 and $1398 supply fractions 6B and 09. Both sparks
have +0E = 00 at allocation (290) and initialization (291), then 81 after
moving 361 subpixels per axis at 292. At 372 the right spark has integer
X 2069 against previous scroll 1782. At 373 the pair becomes 2071 and
1779, so +0E clears. Its animation advances to image 12 at 374 while the
record remains active.

`X3CrablasterFrostVolleyTests.cs` starts with these vacant fractions
and checks both initial moves and the right spark crossing the margin.
It counts active dispatches only, omitting the pause at 350 through 358.
The tests use an empty flight path and explicit scroll samples.

## Leaving the viewport during a drill response

$07:B6F2 handles drill stun separately from $07:B714. When ordinary
dispatch resumes, $02:D636 adds 32 to each integer position relative
to the previous scroll and compares unsigned against 320 and 288.
$07:B71B branches on +0E to $07:B753 outside that region. Routine
04/02 stops contact immediately and releases the slot next update.
The engine scales the range to the viewport while keeping the 32-pixel
margin. Disabling KillOnOffscreen bypasses this check.

In Catfish the stun ends at 770. At 771 the body at Y 2720 is exactly
256 pixels below the previous scroll 2464. $0D58 clears at 772.
The ordinary drill occupies $10D8 through 772 and clears at 773.
