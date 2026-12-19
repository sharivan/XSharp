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
These are isolated source-based regressions. No room registration, sprite or
palette playback, audio, tile collision solver, weapon table adapter, shared
defeat sequence, room exit or original-stage comparison is included.
