# B186 · The unsupported walk and Volt Kurageil's intro

**Keep the current walk image for the first unsupported dispatch.**
The following visit selects the fall pose and zeros horizontal speed.
Gravity starts one visit later. The gauge begins with a timer. Its
increments request `$15`. The battle music request `$1A` arrives only
after all 32 increments.

R38 supplied no frame number. This test uses the controlled Doppler II
route from the [last open port](../native-kurageil-display/README.md)
up to advance 2023, before the later defeat intervention. Numbers count
completed emulator advances from cold start, including suspended work.
These are the two US BSNESv115+ runs of this route.

## First unsupported pass

The placement installs ID `$4A` at `$0D18` on 1368. At 1636
`$04:D261` requests `$E6` through `$0A7B`. The player reaches
action `$66`, step 4 on 1637 and step 6 on 1638.

| Advance | Step | Image | Timer | Saved floor $0A36 | New floor $0A03 | X, Y in 1/256 px |
|---:|---:|---:|---:|---:|---:|---:|
| 1655 | 6 | $0A | 3 | 4 | 4 | 1127640, 93952 |
| 1656 | 6 | $0A | 2 | 4 | 0 | 1128016, 93952 |
| 1657 | 0 | $0A | 1 | 0 | 0 | 1128016, 93952 |
| 1658 | 2 | $1B | 4 | 0 | 0 | 1128016, 93952 |
| 1659 | 2 | $1B | 4 | 0 | 0 | 1128016, 94016 |
| 1710 | 2 | $1B | 4 | 0 | 4 | 1128016, 176007 |
| 1711 | 4 | $1B | 4 | 4 | 4 | 1128016, 176007 |

* On 1656 the late terrain pass first reports loss of support. The
  next `$04:800E` combines `+$2B | +$2C` into `+$5E`. On 1657
  `$04:A239` resets step and skips `$04:B862`. The old walk speed
  remains 376, with no displacement. `$04:A240` still advances
  the current image clock through `$04:B8FB`.
* Supplying 4 in either source independently before 1657 preserves
  step 6 and adds 376 in X. Supplying 1 and 2 gives a nonzero result
  without bit 2 and takes the unsupported path.
* On 1658 `$04:A1DA` loads selector `$57` for `$04:B8F4`.
  The logical image is `$1B`. Vertical movement begins on 1659.
  There are 52 calls at `$04:A15C` through 1710. On 1711
  `$04:A157` accepts the preceding terrain result. Walking resumes
  from step 6 on 1712.

The [compiled walk control](../../../tools/parity/test_x3_volt_walk_managed.py)
places a WALK player in the device-free test layout, translated by
(4288,256) pixels. It supplies the observed speed and fractional
position just after support disappears. It uses `WalkTo` with the same
destination as `VoltKurageil.OnSpawn`. On the first tick without
support b278f85d stays in WALK and moves by (+376,+64) in 1/256 px.
On the second it is still in WALK at cumulative (+752,+192).
This occurs with both values of the input and invincibility locks.
Without the scripted walk both controls enter FALL on the first tick
and begin vertical movement on the second. Test the scripted state
transition independently of the ordinary ledge path. This fixture
compares state and motion. Its animation indices belong to the dummy
test sequence.

## Gauge and requests

| Advance | Observed field or call |
|---:|---|
| 1554 | `$3C:B627` requests `$27` through `$00:84BC` |
| 1603 | `$3C:B659` continues, with `$1F5F` bit 7 set |
| 1635–1636 | The first transition finishes, then `$3C:B666` starts the walk |
| 1845 | X crosses the target. `$3C:B729` enters substate 2 and installs five attachments |
| 1846–1877 | 32 update visits before the second transition reports completion |
| 1878 | `$3C:B763` clears `$1F5F` bit 7, selects substate 4 and sets timer 2. HP is 0 |
| 1880–1942 | Every two visits `$3C:B799` calls `$01:802B` with A=`$15`. The first increment also writes 456 to `$1E78` |
| 1944 | `$3C:B7A0` selects battle with timer 30. `$3C:B7B0` requests `$1A` through `$00:84BC` |
| 1993 | First new player visit after the second wait. Pending `$80` becomes zero |
| 2022 | First port selection on this route, lower right |

Both `$00:84BC` requests enter with `$1FB2=0` and carry the same
low A byte to `$00:84E1`. The gauge checks `HP & $7F` *before*
incrementing. HP 31 requests another increment even if bit 7 is set.
HP 32 takes the completion branch at the next expiry. The
[boss meter](../native-code/x3/x3-shared-0392bf.md) consumes the
dirty bit. Equating the first increment with the start of battle
would advance the battle request by 64 visits.

In b278f85d `VoltKurageilControl.Advance` returns Sound=`$15`
on each increment. Its Started result takes `Boss.OnStartBattle`
to `VoltKurageil.OnPlayBossBattleOST`, which selects `$1A` when
enabled. Check the timing of approach completion and the 32 visits
before gauge entry. The control enters Fill as soon as its approach
condition succeeds. The original observations identify request
numbers only. They do not identify a playback asset or verify audible output.

## Reproduction and scope

The [observer](../../../tools/parity/linux_x3_volt_entry.py) selects
stage 11, progress 1 and checkpoint 2 at `$00:9ABC` on 828 and sets
`$1FD8` bit 4. The remaining path uses the controller alone, Start at
636 and 720, Right from 1230 and A from 1994. Two muted runs, one
continuous and one pausing between advances, gave identical 2,512
callback rows and 6,750,208 low WRAM bytes per mode. Each log had
two X11 BadMatch warnings and no Waterbox mismatch. No pictures,
payloads, state files or local images are part of this report.

The [CPU replay](../../../tools/parity/native_x3_volt_entry.py) starts
from the single low WRAM sample at 1553 and independently expands the
US foreground. It runs `$00:D957` and the boss meter `$03:92BF`
through 2023. It treats the two device calls as request boundaries.
The end samples for the two suspended dispatches are observed at
1603 and 1992. `$09CE=$FF` spans 1554–1602 and 1944–1991.
These waits and the external event loader are outside the prediction.
The checks compare all 238,720 bytes of the player and six actor
records at 373 completed visits, 1,923 selected pre-instruction
observations and 36 request IDs. No later actor state enters the CPU.

Use `tools/parity` on PYTHONPATH. To regenerate the private pair use
a fresh directory, the local Linux BizHawk 2.11 wrapper environment
and the pinned image and firmware.

```sh
python -BuP -m linux_x3_volt_entry --capture --base "$XSHARP_TEST_VOLT_ENTRY" \
  --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -BuP -m unittest -v test_linux_x3_volt_entry test_x3_volt_walk_managed
```

The [tests](../../../tools/parity/test_linux_x3_volt_entry.py) also
accept an existing verified pair. Set `XSHARP_TEST_B2_BUILD` to the
compiled test directory for the walk comparison. The private b278f85d
build excluded `X3GravityWellLightTests.cs` after CS0103.
The [upper volley](b187-volt-upper.md) and [lower claw](b188-volt-claw.md)
tests have their own forced selectors and visit numbering.
