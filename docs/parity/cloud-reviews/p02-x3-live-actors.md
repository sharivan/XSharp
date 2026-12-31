# P02. Live Catfish actor services around the shield impacts

The packaged US X3 stage projects the following calls between tasks
13 and 733 of Frost Shield. Counts include both ends of the interval.
Each row gives the controller's cost after removing the services
charged separately for motion, terrain, animation, visibility and
collision. The final column is limited to task 733.

| Service | Visits | Master clocks | Clocks at 733 |
| --- | ---: | ---: | ---: |
| $01:A672 ordinary shield after windup | 424 | 421,972 | 1,932 |
| $07:995D Earth Commander | 146 | 409,384 | 2,550 |
| $01:D6BD launched health | 80 | 141,266 | 1,704 |
| $04:EB26 rotor and $01:F31C small explosion | 180 | 122,018 | 988 |
| Total | 830 | 1,094,640 | 7,174 |

## Shield, receiver and debris

On 290 and 720 the first weapon returns in routine 2. The later
Crablaster scan at $0D58 finds $10D8 and schedules routine 6. The next
weapon visit requests four fragments before the enemy pass, taking
the small pool from mask 3 to 63. The shot enters phase 4 with an
eight-visit contact inhibit. The first impact keeps timer 4. The
second keeps timer 5. At 733 the second shield is still flying and
its own timer wraps from 7 to 0.

Support changes phase 4 to 6 at 342. The script markers advance it
to 8 at 363 and to 10 at 417. The offscreen test at 502 changes the
routine to 10 while leaving that phase intact. The ten visits from
644 through 653 each have one flying shield and a second weapon in
windup. Only the first contributes to this row of the table.

## Projectile pass and owner

The first commander starts at 264 and reserves $1318. Its rotor starts
on the next projectile pass. At 395 the rotor sees the old owner in
routine 2 and exits the draw window. The following owner call sees
the rotor in routine 4 and starts a pair of arcs with occupancy
mask 5 and allocation mask 10. Both clear on 396. The second commander
reuses the same slot at 712, retaining vertical fraction 25 instead
of the original 217. The ordinary small explosion at $1958 initializes
on 291 and 721. Its terminal tick at 313 precedes removal and has
no visibility test.

## Health item and recovery

The small item starts in $1518 at 292. The first floor contact at
324 still returns in phase 2. The next visit uses the retained contact
and settles to phase 4 with fraction 170. Collection at 349 requests
$98 before the saved action changes to $14. Health advances from 19 to
20 and 21 at 353 and 357. The release at 358 requests $94. The rotor
has a direct call on the pickup edge and the commander on release.
The item has direct calls on both edges and throughout the hold.

The large item reuses $1518 at 722. Fraction 170, speed −990 and
the old floor flag survive the initial setup. Speed first changes to
757 at 723. The large item selects row 1 of group $12. The small
item selects row 3.

## Reproduction and limits

Run `python -B -m unittest test_x3_live_dispatch test_x3_live_display test_x3_commander_work test_x3_health_item_work test_x3_rotor_work test_x3_frost_body_work test_x3_frost_burst_work test_x3_frost_explosions` from `tools/parity`. The CPU controls use the preceding
WRAM sample. Run the Release filters `X3FrostSubmissionOrderTests` and
`X3TaskClockCaptureTests` with the private US movie, stage and clock data
and muted output. The game receives the initial BK2 state and inputs.
The companion calculation checks the generated fields against the
CPU calls and uses the measured residuals outside the modeled services.
It does not yet establish an independent discard at display 734.

## P02 handoff

This batch changes the following files.

* `XSharp.Tests/X3FrostActorWalk.cs` calls the new projections.
* `XSharp.Tests/X3FrostEnemyActors.cs` retains slot fields and links
  the commander, rotor, small explosion and item to shared calls.
* `XSharp.Tests/X3FrostShieldActors.cs` tracks ordinary shield visits.
* `XSharp.Tests/X3FrostScriptTicks.cs` adds large health initialization.
* `XSharp.Tests/X3FrostSubmissionOrderTests.cs` checks totals and
  runs the generated inputs through the companion clock.
* `tools/parity/test_x3_live_dispatch.py` exercises native boundaries.
* `docs/parity/cloud-reviews/p02-x3-live-actors.md` records this handoff.

Use `XSHARP_TEST_MOVIES` for the private BK2 directory,
`XSHARP_TEST_ROM_X3` for the US image, `XSHARP_TEST_X3_CAPTURES`
for the isolated Linux references and `XSHARP_TEST_X3_CLOCK` for a
separate export. Reuse verified captures. To regenerate the CPU
export from those inputs, run the following at the project root with
a new private output directory outside Git.

```sh
python -B tools/parity/linux_x3_task_clock.py "$XSHARP_TEST_X3_CAPTURES" \
  --rom "$XSHARP_TEST_ROM_X3" --work "$XSHARP_TEST_X3_CLOCK" --complete-frost
```

If captures are missing, first use that tool's isolated `--capture`
mode with `--emulator`, `--movies`, `--rom` and `--cx4` following
the project rules. Keep normal speed and mute the audio output.
A test skipped for missing inputs is still unverified.

The [next projection](#final-sweeps-before-the-first-hold) covers the
last 70 sweeps. Earlier tasks still use `X3TaskClockCaptureTests.Recovery.cs`,
`X3TaskClockCaptureTests.Windups.cs` and `X3TaskClockCaptureTests.Idle.cs`.
Preserve the independent [phase controls](p02-x3-phase-margin.md).

For the independent check, set `XSHARP_TRACE_MOVIE` to the original
`Frost Shield.bk2` and `XSHARP_TRACE_OUTPUT` to a new private
`.jsonl.gz`. Run `PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState`
then compare that trace using `tools/parity/compare_movie_scene.py`
with `--movie`, `--trace`, `--captures` and a private `--output`.
Before these test changes the first extra task at 734 produced
logic 235 instead of 234, task 82 instead of 81, X ahead by 376/256
pixel and camera ahead by 2 pixels. Seed 42887 should still be 14304.

This batch passed 52 CPU tests and 387 Release checks, including the
11 focused package and pause tests. The first package run caught
the commander's inherited group $20. Installation of group $09 now
overwrites it while the slot's fractional position survives.

## Final sweeps before the first hold

The 20:30 UTC batch extends the .NET companion. The initial red checks
reported zero calls and clocks in each of the following categories.
The updated assertions count master clocks only once per service.

| Service | Tasks 13–733, visits / clocks | Tasks 664–733, visits / clocks |
| --- | ---: | ---: |
| Flight arcs `$04:EC0A` | 108 / 239,416 | 18 / 39,636 |
| Marker `$39:BF8D` and `$03:C473` | 745 / 587,750 | 49 / 38,240 |
| Crablaster `$07:B68F` | 79 / 116,834 | 30 / 43,906 |
| Defeat `$07:B7CB` | 2 / 42,920 | 1 / 21,512 |
| Fragment startup `$02:FD23/FD2B` | 16 / 50,256 | 8 / 25,128 |
| Total | 950 / 1,037,176 | 106 / 168,422 |

* Project the flight pool before its owner, including six paired volleys.
  Keep rotation separate. Check both the owner link and the post-call record.
* Markers cross the palette boundary on tasks 127, 516 and 547. Two
  requests can overlap. Preserve stale fields on release and test reuse.
* Initialize Crablaster from the stage group at `$08:8623`. Both shots
  and sound command `$38` precede lethal contact at 290. The other
  defeat at 720 has no such volley. Use the reflected shield hit point,
  not the projectile centre. At 290 the horizontal values were 1930
  and 1910 respectively, at 720 they were 1931 and 1912.
* Carry the post-input seed into the actor walk. After the ice and sound
  reservations, check four shell draws, explosion and drop in order.
  Task 291 produces small health and 721 large health. Keep fractions
  and the limit slot (`$10D8` or `$1198`) through the launch handoff.
  Zeroing the latter broke the first field comparison at offset 12.

Re-run `X3FrostSubmissionOrderTests.ManagedActorsMatchTheSixQueuesOnTheWayToTheFirstInterruption`
and `X3TaskClockCaptureTests` with the live inputs above. The 70 final
sweeps check 811 wrappers and 12,342,858 front clocks including camera,
of which 9,118,574 are actor work. Each has zero unassigned clocks
and no idle, recovery or windup input. Earlier sweeps retain 870,718
clocks across 278 records through 663 (2,512 there). Derive those services
next, including the 172 idle, 152 windup (213 calls) and 10 recovery
records. Keep the captured interstitial checks separate from independent
timing. Check the 135 reads and 20 retries at `$03:8DF0` at the boundary
before considering an engine change.

The focused CPU rerun passed 79 cases and the broader Release filter
passed 744. A fresh unassisted run still reports the same first extra
update at 734 across 5,516 states. No fixed delay or movie-specific
condition has been added to the engine.

## Paired CPU replay on 31 December

The 20:45 UTC check used a fresh isolated BizHawk 2.11 process in
each mode. Both used BSNESv115+, clock throttling at 100%, muted
output and zero frame skip. Following [the capture instructions](p02-frost-origin.md),
create a new private parent before running `linux_x3_frost_capture.py`
in `normal` and `paused-a`. For a full run use the same parent for
`XSHARP_TEST_X3_FROST_PAIR` and `XSHARP_TEST_X3_FROST_END`. With the
original image, previous capture directory, Python 3.14 and Pillow,
run the following from `tools/parity`.

```sh
python -B -m unittest -v test_x3_frost_origin test_x3_frost_carry test_x3_frost_complete
```

All 19 checks passed. The initial 72-case auxiliary suite had one skip
for lack of the pair. That origin test now ran in the 19-case selection.
The [full CPU prediction](p02-frost-complete.md) reaches 5,515 inputs
and 5,482 player calls. The normal and stepped controls agree at all
5,516 sample points for WRAM, VRAM, CGRAM, OAM and APURAM, all 51
selected images, 93,396 callbacks and the port stream. These are
samples of the original playback. The engine still needs the independent
check above. The image checks cover only the selected frames.

Both processes reported one Waterbox memory block hash warning and
two X11 BadMatch warnings apiece. Core and recording checks passed.
Keep these warnings with the comparison results when repeating the
test on another host.
