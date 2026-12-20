# Sting Chameleon control review

The supplied X1 USA image matches SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The catalog's type 3 event `0A` follows the X1 enemy table at `$80:F8F3` through
`$80:F9F9` to `$88:853E`. This is the stage 02 boss and stage 11 rematch.
The Body capsule arena uses a separate encounter.

## Controller boundaries

- `$88:854B..8709` checks admission and sequences the 60, 30, 60 and 90 update
  intervals through the fall. The pose freezes at the health marker. Odd fill
  ticks raise HP to 32. At `$86F1` the zero result returns early, so the initial
  countdown of 30 releases the player on its first decrement.
- `$88:87BD..88FE` selects the jump, ordinary fall and landing. The center
  comparison includes equality on the rightward path. At `$886F` the second
  write changes vertical velocity to `$0740` and retains gravity. The common
  integrator `$82:81E8` subtracts gravity before moving.
- `$88:88FF..8AE6` runs the cloak and alternate routes. The fade decrements
  only on odd global ticks. A diagonal trip uses `$84:A097` and `$80:CEB0`.
  Horizontal pursuit retries three times. The final missed retarget preserves
  a successful tongue direction. Probe order and inclusive overlap follow
  `$88:8E4F..8EB8` and `$84:9C0E`.
- `$88:8AE7..8C8E` runs ceiling rain, directed volleys and both tongue paths.
  Control markers derive from the script clock at `$84:8EEA` and assembly
  23 hex at `$AF:B44B`. Only gameplay thresholds are represented. The rain
  marker starts set and the volley event fires once on advance eight. Ground
  tongue uses the fixed contact box, aerial markers select the eight boxes
  beginning at `$86:C77F`.
- `$88:8EB9..8F29` attempts the spread in descending direction order and
  stops at the first failed slot. Projectile 11 hex resolves to `$87:8328`.
  Instantiate each accepted slot on its own initialization tick so the
  falling spike's two random draws occur in child order. The parent HP
  check precedes both initialization and subsequent movement.
- `$88:870A..87BC` processes weapon hits after the action. The host supplies
  resolved damage and identifies the two cutter cases (0D and 16 hex).
  `$88:8C8F..8D2E` handles recoil and hands defeat to `$84:A66D`.

## Scope and validation

The controller uses subpixel positions, native upward velocity and integer
camera and player positions. The caller provides post-move terrain correction,
the mirrored player box, available projectile slots, RNG, resolved hits and
shared defeat completion. Contact signals request checks, not confirmed damage.
The caller must handle slot ownership and consume each batch once.

`X1StingChameleonControlTests` covers entry, jump boundaries, rain and volley
markers, partial allocation, projectile retirement, cloak routes, tongue
selection, recoil, refight defeat handoff and a binary snapshot continuation.
These are isolated source-based regressions.

## Packaged encounters

`Chameleon` and `ChameleonShot` run in the optional X1 module. The numeric
event and `boss_sting_chameleon` editor alias use the same registry entry.
Both rooms reuse the same original graphics record at `$86:B45B` (02 load 8)
and `$86:B053` (11 load 3). The separate Body capsule encounter is unchanged.
Run `EnemyExtractor --rom <X1-USA.sfc> --x1-chameleon-art --output <directory>`
to rebuild the sheet and its C# data from the reviewed revision. The source
test compares all image pixels, the original palette at `$85:BA60`, scripts,
damage and contact tables. A separate digest checks 512 advances per selector.

- Appearance increments RGB components toward the original limits on odd
  updates. Cloaking suppresses damage first, waits 32 updates, then darkens
  each component independently on odd updates. Reappearing increments them on
  every update. Contact resumes one update before the weapon scan.
- `$86:C771` places the movement box six pixels above the actor with radii
  16 and 23 and inset 8. Use the current frame for the combat box. The
  ground tongue and eight aerial contacts use distinct mirrored rectangles.
- `$87:835F` calls the horizontal shake service at `$84:A311` for eight
  updates, amplitude three and period one. `$80:E169` toggles before applying
  the offset, so the first two offsets are zero and three. The second
  spike RNG result selects 7A or 7B. A failed spike allocation consumes no RNG.
- `$88:8D1F` advances selector 21 during the defeat sequence. The shared
  explosion used to leave the first pose on screen. The packaged tests
  now check poses 4 and 5 at explosion updates 4 and 8.

### Regression evidence

`ChameleonSmoke` reaches the stage 02 door from checkpoint 2. The stage 11
case begins at checkpoint 0, positions X before the real door, and enables
original slots. Both use the strict X1 player profile. The following times
are simulation updates relative to admission on these routes.

| Observation | Updates |
| --- | ---: |
| Hover selector | 59 |
| Land | 262 |
| Start gauge fill | 450 |
| Full gauge | 513 |
| Player control | 530 |
| First three darts initialized on the volley branch | 583 |
| Rain begins on the separate rain branch | 594 |

The test uses a real buster shot from a staged position. It restores the
initial battle state for separate seeded branches and compares 24 consecutive
updates after saving the dart spread. The refight checks the volley cue even
with all eight projectile slots occupied. Cutter and lethal hits use direct
contact probes. The gate must restore D-Rex, track 1C, right limit 1280
and checkpoint 2 with camera (1024, 256).

The [symbol catalog](../../../MegaEDXCore/Research/mmx1-sting-chameleon.json)
records 106 checked source spans. Original scanline distortion and blending,
exact offscreen cutoffs, simultaneous hits, all targeting routes, audio mix
and uninterrupted fortress traversal still need a live comparison.
No whole-scene movie was certified.
