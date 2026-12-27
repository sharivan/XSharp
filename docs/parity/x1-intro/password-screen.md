# X1 Intro completion and password display

The final 186 samples of [the Vile movie](6.json) cover a menu, beginning
with the removal of the gameplay scene. The evidence is the archived
BSNESv115+ low-WRAM recording and a static reading of X1 USA Rev 1
(SHA-1 `C65216760BA99178100A10D98457CF11496C2097`). Sample 0 is the
starting state. The movie ends at 3107 with no confirmation input.

## From the exit teleport to the menu

At 2921, `$B3` becomes `$80` (forced blank). The call at `$80:9BCC` to
`$80:DB3F` clears `$09D1` words from `$0BA8` through `$1F49`. This removes
the player, actor pools and scroll controllers at 2922 while preserving
the RNG at `$0BA6`. With `$1FA0=$16` the caller skips `$80:AB9A`. With
`$1F7B=0` it calls `$80:EFBE` at `$80:9BF0` before the next scene.
The menu repurposes `$1E48` as its direct page. Interpreting those bytes
as camera coordinates would report fictitious movement.

The gameplay clock `$0B9C` stays at `$DF`, while `$0B9E` increments every
sample. The controller advances on video intervals. Its age starts at
zero when the stage clears, with the first call to `Advance` at 2923.

| Movie sample | Age | Phase at `$1E49` | Observed state |
| --- | --- | --- | --- |
| 2922 | 0 | 0 | Scene cleared, RNG `$2789` |
| 2923–2925 | 1–3 | 0 | Setup under forced blank |
| 2926–2933 | 4–11 | 2 | Choices generated once, music cue `$28` requested, RNG `$76FF` |
| 2934–2950 | 12–28 | 2 | Four graphics transfers under forced blank |
| 2951 | 29 | 2 | Both slot banks initialized, RNG `$3B1E`, still blank |
| 2952–2981 | 30–59 | 2 | Brightness 1 through 15, two intervals per step, no random calls |
| 2982 | 60 | 4 | Fade returns, first idle update, RNG `$8608` |
| 2983–3107 | 61–185 | 4 | Confirmation polled, still waiting at movie end, RNG `$A663` |

`$80:EFF8` sets the cursor to (3, 3) and writes 4 to `$1F11` and
`$1F12`. The music call at `$80:F014` precedes four calls to `$80:B2EB`
with Y values `$48,$4A,$4C,$56`. The page byte `$98` changes to
`$52,$53,$54,$4C` at 2934, 2942, 2945 and 2948. The controller uses
these observed transfer durations of 8, 3, 3 and 3 intervals for this
screen. On the first populated sample both `$1F11` and `$1F12` are 6.
The initial fade at `$80:F04D` calls `$80:8973` and blocks both actor
banks until it returns.

## Empty Intro inventory

`$80:F090` reads inventory, heart flags and weapon ownership. In a
normal Intro clear the three resulting bytes are zero, `$1F7E` bit 7
is clear and `$1F9B` is nonzero. The fourth byte combines the high
three bits of one random low byte with `$10`. Write this as `m`, its
upper nibble as `u = m >> 4`, and the repeated nibble as `r = m | u`.
The five fields at `$1E60..64` then hold `r, r, r, m, u`. For the
recorded seed they are `FF FF FF F0 0F`.

The five rows of masks at `$86:BD24` select three bits per column, in
field order. They fill the twelve choices at `$1E54..5F`. Each position
has its own eight-entry digit image table starting at `$86:BD6F`.
`$86:BD67` supplies the palette attribute. Image indices are zero-based,
and the visible numerals run from 1 to 8. The first sixteen rows of the
eight glyphs in page `$54` (upload descriptor `$86:F69D`, VRAM word
address `$6000`) use successive pairs of tile columns in this order.
The captured choices are `7677 7677 7766`, the image indices are
`4271 7555 3545`, and the displayed number is **5382 8666 4656**.

This rule only generates the normal empty-inventory Intro display.
The tests cover all eight possible random prefixes. The other seven
are table-derived cases. There is no password entry or reconstruction
of progress from user input.

## Display actors and random schedule

The controller calls `$87:813B` and then `$87:8000`. Each cell index
`i = 4 * row + column` has two records. The first byte of each record
is zero even when visible. Gameplay occupancy tests would miss them.

| Record | Address | State at +1 | Object at +$16 | Center |
| --- | --- | --- | --- | --- |
| Figure | `$1628 + 48 * (11 - i)` | 2 when idle | `$4D` | (60 + 48 × column, 55 + 48 × row) |
| Digit | `$1928 + 32 * i` | 1 | `$55` | (53 + 48 × column, 34 + 48 × row) |

Offset `+$0B` holds the cell index, `+$05` and `+$08` the center and
`+$17 & $7F` the image. Attribute `+$11` carries the figure flip in
bit 6 and the digit palette in bits 1–3. Both slot banks and the OAM
shadow at `$0700..091F` are byte-identical from 2951 through 3107.
The OAM cursor advances from 16 to 111 on the first draw, accounting
for 60 figure components and 35 digit components.

* `$87:817A` draws bit 6 once per figure, going from index 11 down to
  0. In display order the resulting flips are `0111 1111 0001`.
* The cursor remains outside the twelve cells. Each idle figure at
  `$87:81C1` draws once. Only low byte `$3A` triggers a second draw,
  whose two low bits must both be zero to start the animation.
  Every sample from 2982 to 3107 advances the RNG twelve times except
  3002, 3015, 3018, 3050, 3094 and 3096, which advance it thirteen times.
  None of these extra draws starts an animation.
* Static analysis of `$87:81E1..822A` and `$84:8EEA` gives a 39-update
  animation when both draws succeed. The first selector at `$AF:C534`
  holds images 0, 1, 2, 3, 2, 3, 2 for 4, 3, 3, 3, 3, 3, 8 intervals.
  The next selector at `$AF:C55C` holds 2, 1, 0, 1 for 5, 3, 2, 2.
  End markers switch selectors immediately. The figure resumes rolling
  on the update after returning to idle. A synthetic random source
  exercises this branch and snapshot restoration in the managed tests.

## Stage lifetime and regression coverage

The host opts in through `GameManager.ShowX1IntroPassword`. The parity
runner enables it on the Intro. The Sandbox and demo keep their usual
level policy by default. This controller models the empty inventory at
the end of the Intro. It does not generate campaign passwords with
acquired items or decode user-entered passwords. The layout uses the
engine font and geometric HUD elements.

`snapshots0` and `snapshots6` capture and restore phases 0, 2 and 4.
Restoring the level first creates its gameplay menus. The engine must
discard those layouts and unload the level callbacks before binding
the saved menu. The tests compare layout names across each restore
and compare every emitted scene record with uninterrupted playback.
Checking only the live entities missed empty layouts from the map.

After the final input, the independent snapshot test also resets the
graphics device and verifies that no pause HUDs or layouts return.
Both tests then set the session to seven lives, press Start, wait for
the player to spawn at the configured level's first checkpoint and
verify the remaining lives. These synthetic updates do not contribute
to the recorded frame counts.

## Scene traces at the Intro handoff

The LevelSmoke movie host enables the same opt-in for original-slot
traces starting in X1 stage zero on the reviewed Intro route. The
decoder checks the scene branch, health capacity, ownership flags,
equipment and reserve meters before startup. The selector is independent
of the file name, checkpoint, input count and scene capture. A normal
Sandbox or demo session retains its own completion policy. Confirmation
still hands control to the configured game manager.

At the last ally displacement, $88:A6F5 requests the walk and stops
the ordinary $80:9A6A gameplay clock. The player retains that clock
while the exit controller moves. The last 30 nonblank fade updates
follow $80:8995 with each intensity from 14 to 0 held twice.
$80:89B6 then forces blank for one interval. The diagnostic derives
these discrete levels from the remaining host fade, independently of
continuous rendering. During the menu, the HUD owns brightness and
forced blank. The menu keeps the last gameplay clock and checkpoint
as optional named snapshot fields. No gameplay checkpoint or player
entity survives the clear.

The video byte at $0B9E advances on every accepted interval while
$0B9B counts new task scans. In the retained Rev 1 sample the latter
starts at $8F on entry and finishes at $3C after 185 intervals. Its
12 holds agree with the task stack and the controller's transfer
phases. Ages below are relative to the actual gameplay clear.

| Work | Stack and transfer evidence | Age of continued scan |
| --- | --- | --- |
| Setup | $013A changes from $9BE2 to $9BE8 as task $30 returns | 2 |
| Music | $0132 holds $F017 during the call at $80:F014, then $0131 becomes $F021 for page $52 | 4–12 |
| Digit and figure transfers | $0131 retains $F031 and $F039 across the starts of pages $54 and $4C | 24 and 27 |

This timing model covers the normal empty Intro display only.
The general scene comparison reports `x1Password` when either side
enters it. The gameplay camera and bounds become unavailable while
$1E48 is the menu's direct page. The separate menu report checks
the actual viewport, absence of the gameplay scene, all thirteen HUDs
including pending registrations, the twelve digit and figure pairs,
and their live widget indices. A premature reload is a presence and
teardown mismatch. An absent controller cannot supply the menu fields.
Neither this report nor the older Intro controller audit establishes
whole-scene parity.

Run `X1MovieTerminalTests`, the `X1MovieTerminal` cases in
`LadderGapPhysicsTests`, and `X1PasswordScreenTests` with the managed
suite. Run the offline checks from the repository root.

```powershell
python -B -m unittest discover -s tools/parity -p test_movie_scene_x1_password.py
python -B -m unittest discover -s tools/parity -p test_x1_password_screen.py
```

## Confirmation and limits of the evidence

Phase 4 enables input on the next dispatch. `$80:F05E` reads the current
levels of B, Y, Start, A and X through `$A8 & $D0` and `$A7 & $C0`.
Holding a button through the fade counts. A tap released before polling
leaves no pending confirmation. The confirming update sets phase 6 and
still runs both slot banks. Next, `$80:F071` requests the music fade and
`$80:8995` steps brightness down from 14 through 0 twice each. The
forced blank at `$80:89B6` and the wait at `$80:F083` add one interval
each. Clearing the controller ends the screen. The caller owns the
subsequent scene.

The confirmation path follows code inspection and synthetic input tests.
The archived movie contains only neutral inputs in this interval. The
managed controller and the low-WRAM audit check menu state, timing and
slot data. Pixel output, sound mixing and the scene after confirmation
remain outside this measurement.
