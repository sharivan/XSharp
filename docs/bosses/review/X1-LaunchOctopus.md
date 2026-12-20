# X1 Launch Octopus control review

The supplied US X1 image has SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The catalog identifies event 07. The enemy table at $80:F8F3 sends that entry
through $80:F9EA to $81:C429. The optional controller uses the corrected
spelling and retains the original editor alias `boss_launch_octupus`.
Both the alias and numeric object 07 now pass through the content registry.
The old class remains the fallback when the X1 module is absent.

## Source checks

| Area | Review |
| --- | --- |
| $81:C436–C52F | Stage clear check and rematch exception, lock on admission, 60 updates including admission, 16-pixel entry lift, delayed floor test on descent update 40, health on odd updates through 63, then the end marker. |
| $81:C530–C5D6, $81:C976–C9C3 | Receive a weapon after the attack step. Save the interrupted animation on a vulnerable hit. The 60-update recovery decrements immediately. A lethal result bypasses contact and hands off to the shared defeat handler. |
| $81:C5E3–C693, $81:C92E–C975, $81:CA35–CAA6 | Jump velocity uses the low two random bits. Facing can change while the horizontal launch velocity remains fixed. Volley markers choose a muzzle offset. Both volleys allocate in descending order until the first failure. |
| $81:C694–C8B5 | Targeted jump uses the low byte of absolute distance divided over 42 updates. The first negative vertical speed starts descent. Floor wins over capture. A grab lasts 481 ticks without escape inputs and drains on every 32nd tick. A finishing hit skips the ordinary eight-pixel release lift. |
| $81:C8B6–C92D, $81:CAF6–CC02 | Four homing missiles have independent offsets. They move before steering, turn on alternating updates and accelerate after locking. The parent health gate precedes movement. |
| $81:C9F7–CA34, $86:C61B–C6FC | Distance boundaries are 80 and 128 pixels. Six decision rows use the low five random bits. The final three rows permit only jump and standing volleys. |
| $81:CAA7–CAF5, $84:9E10 | Accepted hits with original weapon indices 13 or 22 count toward severing. The third selects disarmed recoil, requests up to four debris actors and forces a falling recovery. Resistance rows 12, 5 and 0 govern normal, recovering and extended states. |
| $87:83FF–858E, $84:A07C, $86:EE37 | The vortex pulls by 384 subpixels before testing the owner. Torpedoes accelerate immediately. Homing steering uses the shared integer bearing rule and symmetric heading components. |

The body span $81:C429–CAF5 has SHA-256
`8612e77bb7246571512b719111490266c708d6edc5814fd6cd3bb28707d3f4ec`.
The selector, decision, offset and launch tables at $86:C61B–C6FC have SHA-256
`1bfcd772c66a5791ac802e2eb828a25febd699b6b98c8cac6406e69def6be481`.

## Disarmed selection boundaries

$81:C9F7 uses unsigned absolute distance. It selects offsets 00, 40 and
20 for distances below 80, from 80 through 127, and at least 128.
The arm-loss path adds 60 hex before adding the low five random bits.
The three rows at $86:C685, $86:C6C5 and $86:C6A5 therefore select
jump volley for rolls below 11, 21 and 14 respectively. All remaining
rolls select standing volley. The previous middle and far thresholds
were 22 and 16. In particular a far roll of 47 masks to 15 and selects
standing volley. The regression now checks each table entry as well as
the adjacent distance and roll boundaries.

## Static OBJ transfers

The 24 bytes at $86:B805 (stage 01, load 08) and $86:B093 (stage 11,
load 07) are identical. The final two records select graphics 6A and 6B.
The loader at $80:B171 reads a relative word from $86:F1B7 + 2 × ID.
Each command consumes its first byte times 16 bytes from the source. The
low seven bits of the second byte give the high byte of the destination
word offset. Bit 7 ends the list. A leading FF waits for another transfer
queue while retaining the source cursor. For these OBJ layouts the origin
relative to the record is $6000 words. One 4bpp tile occupies 16 words.

| ID | Commands | Packed source tiles (decimal) | Relative OBJ slots (decimal) |
| --- | --- | --- | --- |
| 6A | $86:F472 | 0–210 | 0–210 in four runs |
| 6B | $86:F47D | 0–11, 12–23 | 0–11, 16–27 |

Slots 12–15 of the vortex were never written by this upload. Reading the
packed source as OBJ memory shifted the lower halves of the large objects
and incorrectly reported slots 24–27 as absent. A gap remains a missing tile
if referenced. No assumption about the previous contents of VRAM is needed.

Run `EnemyExtractor --rom <X1-USA.sfc> --x1-object-layout 6B` to inspect
the transfer indices. The [source catalog](../../../MegaEDXCore/Research/mmx1-launch-octopus.json)
records the script directories, individual selectors and pose spans. The
layout regression uses synthetic tile data and the real assembly indices
for all 93 body and 16 vortex poses. This checks address coverage only.

## Host contract and limits

One call represents a scheduled actor update. The host owns actual animation
scripts and their saved cursors. Supply the marker after advancement and the
new-pose latch. Advance the random stream only for the `UseRandom` result.
Provide the initial facing from the spawn context. Terrain returns corrected
16.8 coordinates. The host checks hitboxes and receiver eligibility before
supplying the weapon index and capture flag. Escape input means a qualifying
press after the original button mask.

On `HoldPlayer` use the body position at update entry plus 32 pixels vertically.
The host applies drain, release, ordinary contact damage 4, the final shared
damage request of 2, global player locks and the shared $84:A66D victory steps.
The projectile models take integer spawn positions and keep the two
fraction bytes of a reused slot when native object slots are active.
Their contact callback supplies accepted contacts and draw eligibility.
Vortex and moving shots remain separate objects with independent scheduling.

`X1LaunchOctopusControlTests` covers transitions, adjacent timers and markers,
failed allocation, shot motion, vortex retirement, severing, defeat handoff
and a binary continuation during capture. Source tests also compare all 192
decision entries and the three 30-column response tables.

## Packaged encounters

The X1 module connects `Octopus`, `OctopusShot` and `OctopusFragment` to
the existing type 3 event 07. No changes to individual level packages or
manual room scripts are required. Regenerate the two sheets and related
metadata with the existing EnemyExtractor project and option
`--x1-octopus-art`. The graphics tests compare the rebuilt data to both
embedded resources. They also advance each of the 37 body and three vortex
selectors through 512 updates, checking frame, flags and remaining duration.

Run the `--octopus` LevelSmoke cases registered in `tools/Test-Regressions.ps1`.
Stage 01 starts at checkpoint 2. Stage 11 starts at checkpoint 0 and places
the player just before the actual door, using `--original-object-slots`.
Both cases use the strict X1 profile, packaged assets and muted output.
The following elapsed updates are measured in the engine, relative to the
first admission update, on the scripted test route.

| Observation | Updates since admission |
| --- | ---: |
| Visible above the room | 60 |
| Ground contact | 242 |
| Full health after 32 fill requests | 305 |
| Player control returned | 414 |
| First three live torpedoes | 421 |

The test restores the first volley and compares 24 consecutive updates
including position, velocity, pose and RNG. It branches from a later save
using controlled random seeds at close range. A physical buster hit removes
one HP. The homing branch produces four missiles. The whirlpool branch checks
God Mode, captures a vulnerable player, then drains one HP after 32 updates
even with a full boss gauge. Restoring a captured player and enabling God
Mode before the drain must release X without a debit. The fortress case also
reserves slots to allow only one torpedo or no homing missiles. Launch sound
1E follows successful torpedo allocation but precedes the homing attempt.
Three accepted cutter probes produce four arm fragments. The lethal probe
starts shared defeat once. The rematch restores D-Rex, requests track 1C and
releases the camera to X=2816.

These are focused simulations. The tests inject the cutter and lethal
contacts and control branch selection. No paired recording establishes
full parity. Exact draw order, simultaneous contacts, hitstop, release
knockback, the shared explosion mix and the entire fortress route remain
to be compared. No verified movie was added.
