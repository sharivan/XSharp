# B52 · X3 Sigma bursts during the flash groups

For each Sigma form, 53 burst submissions in the cyan and white
window contain 23,958 opaque pixels when counted separately. Of those,
10,834 use a changed OBJ 2 color. All five affected visible indices
switch from red greater than blue to blue greater than red. No smoke
pixel uses one of the changed colors. These counts include repeated
submissions. They exclude screen clipping and occlusion between effects.

## Clock and color source

Times start at the lethal weapon contact. The CPU control shares WRAM
between the enemy and effect walkers and the later task slot. It starts
each form separately in the stage 13 encounter with a fixed camera.
It consumes pending player requests with floor contact, supplies an empty
transfer queue and admits the task once per visit. It runs the actual
flash loops through both groups. The black BG entry is a measurement
control at `$0302`. This is the CPU palette state before a video upload.

| Form | `$C8` copy | Task post | First burst | Burst attribute | Cyan and white window |
| --- | ---: | ---: | ---: | --- | --- |
| Cap `$5E` | 94 | 95 | 96 | `$24` | 249–280 |
| Kaiser `$5F` | 153 | 154 | 155 | `$34` | 308–339 |

`$3F:E1FE → $3F:E2BA` releases the hold. At `$3F:E2D3` the pair
`$01:805B → $01:80A4` copies all 16 words from `$0C:B760` to
`$0440..045F`. Entry zero is unchanged. Compared with `$0C:B0E0`,
the changed indices are 2 through 6 and 12. Index 12 occurs in neither
script. The first burst uses pose 5 with all 208 opaque pixels changed.

`$3F:E21B` installs `$00:96F6` one visit later. Slot `$20` starts on the
post visit, after the actor and small-effect passes. Each later visit
resumes at `$00:810D` with X=`$20` and the saved stack. The black BG
entry is white on task ages 70–71, 80–81 and 90–91. At ages 154–185
the value is cyan (`$7FE0`) except for white (`$7FFF`) at ages 162–163,
172–173 and 182–183. OBJ 2 keeps the replacement colors throughout.

| Task ages 154–185, per form | Bursts | Opaque | Changed |
| --- | ---: | ---: | ---: |
| 26 cyan visits | 44 | 19,902 | 8,802 |
| 6 white visits | 9 | 4,056 | 2,032 |
| Smoke on all 32 visits | 256 | 15,128 | 0 |

`$00:DA16` processes the small-effect records. The tests compare their
queue entries with `$03:8EB3` submissions using a free command cursor.
Burst `$02/$05` uses group 8, queue 0 and list 1. Smoke `$09/$80` uses
group `$17`, queue `$FF`, list 0 and attribute `$24`. The per-pose
counts decode resource 10 privately and count the first opaque OBJ
part at each point. They do not certify the Windows renderer or identify
a screenshot frame.

## b278f85d controls

`CapSigma` and `KaiserSigma` both inherit the worker visit 62,
palette post 123 and first scheduled burst 124. The first scheduled
burst is 28 visits later for Cap and 31 earlier for Kaiser than the
respective CPU result. In the managed controls, the actor is created
from its actual class and given a specified explosion counter. This
isolates palette selection from the question of admission.

- `WorldSpritePalette` selects the alternate OBJ 2 row for both effects
  from 123 while the boss is exploding. At equal contact-relative visits
  the selected row differs from the CPU on 94–122 for Cap and 123–152
  for Kaiser. Neither interval is a cyan flash. A palette difference at
  an absolute visit does not imply that both sides show a burst then.
- At matched task ages 0–185, the black BG sample and the effect colors
  agree. Even with the clock offset both selectors use the active row
  throughout each form's native cyan and white window. The controls do
  not reproduce orange pixels on the submitted bursts in that interval.
- With lower player priority, `$01:F322` sees bit 0 of `$1F5D` clear
  for Cap (`$08`) and set for Kaiser (`$01`). A restored pending burst
  correctly switches to the upper layer on Kaiser and a restored active
  burst retains its layer. A new `BossDefeatExplosion` still follows the
  lower player layer on Kaiser. Both slot modes give that result.
  The independent upper-player controls agree for all three paths.

## Reproduction

Run `python -B -m unittest test_x3_b52_sigma test_x3_b52_sigma_managed`
from `tools/parity`. Set `XSHARP_TEST_ROM_X3` to the pinned local
image. For the two managed checks set `XSHARP_TEST_X3_SIGMA_B2_MANAGED`
to the trusted .NET 9 test assembly directory for `b278f85d`. The test
build excluded only `X3GravityWellLightTests.cs` because of CS0103 for
`StepGravityPlatform`. The screenless palette control supplies the
ordinary OBJ 2 colors in memory and uses the build's normal defeat
palette loader. The layer control reuses the prior empty-cell fixture.
It exercises fresh and imported effects independently of the stage
boss, and the schedule control queries the existing boss schedules.
No assets or scene recordings enter the result.
