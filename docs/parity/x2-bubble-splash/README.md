# X2 Bubble Splash

Source is the USA cartridge with SHA1 `637079014421563283CDED6AEAA0604597B2E33C`.
The optional X2 package reads the original transfers during the build.
Neither the runtime nor the X1 demo requires an X2 cartridge.

## Dispatch and motion

- Selection $04 uses $06:AF63/$06:AF6E and the trampolines at
  $00:F981/$00:F9AE to invoke $01:8FDB (actor $08) or $01:9F1D (actor $11).
  The native hit descriptors $06:B6AE and $06:B83D both have half extents
  7 by 7. Receivers use their respective weapon column.
- $08:94D8 initializes the repeat timer to four. $08:C452 decrements on
  held Shot before player dispatch, excluding the full charge palette and
  the occupied +7D gate. On zero it reloads two and sets the pressed bit.
  Releasing Shot leaves the partially consumed timer intact.
- $08:B6EA and $08:B888 check occupancy and at least one whole point.
  $06:AF2C charges 32/256 and $06:AF42 adds zero for the charged request.
  The normal equipment discount applies to the initial debit. $06:AFC8
  and $06:AFC9 both select cue $3F. The pose gate $06:AFDB indexed by
  actor plus one leaves the charged emitter without an arm pose.
- $01:9155 finds the lowest unused bit in $1F64, skipping bit zero.
  Both bubble types retain that entry through the burst. $01:9024 adds
  half of X's absolute whole-pixel travel and the low byte of the first
  random result to $0100. The next two random results select the float
  counter (6 through 21) and flight script. $01:90A3 reloads selector 1.
  $01:90AE still uses horizontal movement on the update selecting the
  expansion script. $01:9170 applies $0C upward acceleration in air and
  $40 on collision material $0D. $01:90FC selects the impact script and
  cue $41.
- At $01:910F the ordinary burst reads the float counter at +$37. A
  nonzero counter calls $01:9130. Natural expiry skips the call, and
  the charged burst at $01:A0D2 only selects its animation. The early
  burst requests a large effect through $00:DA97. On success it writes
  actor $31, subtype zero, copies the source flags from +$11 and copies
  the integer halves of Y and X. The slot retains its own fractions.
  Failure drops only the effect and consumes no random number.
- The table at $00:F653 resolves $31 through $00:F7CC to $01:F177.
  This is the expanding vapor shared with [Speed Burner](../x2-speed-burner/).
  It starts on image 3, hidden, then rises for 24 updates with an upward
  acceleration of $10 subpixels per update and no horizontal motion.
- $01:9F2F creates an invisible emitter. $01:9F74 attempts one replacement
  per update, charging another $20 only on allocation. Subtraction that
  lands on zero succeeds. Borrow schedules disposal. The emitter requests
  $40 every 16 ticks. $01:9FF3 checks its previous center for water and
  player state $06 before lifting X by three pixels during ascent.
- $01:A02B selects a script by slot. $01:A06E adds the integer movement
  of the emitter. $01:A095 uses a byte countdown, so a zero roll waits
  256 updates. All seven $06:B84F pointers select $06:B85D. Each six-byte
  row gives a duration, OAM queue and signed X/Y speeds. The zero duration
  after 29 rows terminates the orbit. The two queues are represented by
  moving the bubble in front of or behind the player.

## Waiting bubbles and collision

The X2 child initializer clears +$30 at $01:A033 and installs the hit
descriptor $B83D at $01:A042. The standard receiver checks its own +$0E
at $08:D7A8. The loop at $08:D7AC then checks the occupied weapon record
and its +$30 collision gate. $08:D865 reads both +$20 descriptors. A
waiting child can already hit a receiver. The separate emitter sets +$30
to two at $01:9F33 and never supplies such a hit.

The child still follows the emitter while waiting. Both paths at $01:A095
return at $01:A09D. A countdown of one selects the moving state but skips
the draw queue on that update. The following pass at $01:A09E moves the
child by (+6.5, -1.5), advances the animation and calls $00:D859. Rows
0 through 2 use queue 2. Rows 3 through 6 use queue 4. The predecrement
of +$3B places the first change on movement tick 6 and the return to
queue 2 on tick 14.

## Graphics and verification

Assembly $44 uses 32 poses, each with two 64-byte transfers from the
$05:9D7A directory. Each pose supplies its own 16 by 16 tile group.
$2F:ECE0 contains the 14 selector offsets and animation scripts. Palette
$44 at $05:BA60 belongs to the weapon and $104 at $05:CC60 to X.

`BubbleSplashTests` checks the controller data, every decoded pixel,
all seven slot pairs and the animation and trajectory tables.
LevelSmoke `--bubble-splash` on X2/01 checkpoint 0 with and without
`--original-object-slots` exercises the repeat cadence, both launch
directions, changing water material, shield allocation, energy drain,
reflection, exhaustion and 80 replay updates after restoring a save.
Two jumps from the same restored state, with the player center on a water
cell, verify three extra pixels of lift on jump entry with the emitter.

The shield checks force delay values zero and one on a live waiting child,
save and restore the last wait tick, and compare the first movement and
relative order through two queue changes. A separate run isolates the
child with one receiver and verifies contact during the hidden wait.

The impact check calls reflection twice on one ordinary bubble. It
requires one independent effect, the initial hidden pose and the next
24 positions, velocities and poses from the large $31 behavior, followed
by retirement. It checks that natural expiry, a charged impact and
exhaustion of the 40 original effect slots create no vapor. The animation
reference comes from the [existing vapor capture](../x2-speed-burner/native-water.json).
The test drives the impact directly and does not measure its timing
against an enemy in an original Bubble Splash recording.

## Save and transition regressions

The repeat timer is a named field so earlier positional player saves keep
their field order. When the field is absent, the first repeat takes four
held ticks. Saving after the third tick and restoring after the next shot
must reproduce that shot with the same slot, motion, pose and energy.

On ordinary and victory teleport, a free shield slot must stay empty.
The smoke test frees one slot immediately before each transition and
checks that the emitter and its children retire without spending an extra
32/256 point. A normal shot already in flight remains independent. These
are XSharp lifecycle checks. Native exit timing still needs a recording.

These checks use static source data and muted headless execution.
A full original movie comparison is pending. In particular, verify
underwater jump displacement against terrain pushout, relative draw order,
exact object-pass scheduling on impact and
charged bubbles that outlive the original emitter record.
