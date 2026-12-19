# X2 Barrier Attacker

Event `3A`, source packet `x2/3a-barrier-attacker`, USA SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. The review used the supplied
local revision and existing sprite frames. No new asset is required.

## Source review

- `03:A866–A8B9` initializes two HP and two contact damage. Placement bit 6
  selects the starting direction. The four distance words at `06:D2EE`
  describe 128, 192, 224 and 256 pixels. Other low nibbles remain idle because
  the next bytes are fragment selectors.
- `03:A90D–A9EB` opens on script 1, patrols on script 2 and integrates the
  stored two-pixel velocity only in the moving step. The right endpoint is
  inclusive and the left endpoint is strict. Turning holds position for the
  script 4 setup and four advances. Loss of the field overrides a pending
  turn after the movement step. Script 3 holds its first pose for 30 ticks
  before advancing to its marker. Script timing and pose flags use sprite
  `51` at `2F:C43B`. The active routine has no projectile release.
- `03:A9FE–AA8C` and `06:D29B–D2ED` select two guards, a temporary field
  and a core by animation flags. The guards reflect first. Common X2 row 12
  reflects a normal lemon while a damaging hit breaks the field, queues
  cue `2C` and blocks the core for the remainder of the 16-update window.
  The core uses common row 1. Both rows are already available in the
  reviewed Disk Boy metadata.

## Coverage and limits

`X2BarrierAttackerReviewTests.cs` covers import, opening, stored velocity,
both turn boundaries, mirrored hit regions, reflection, recovery and rear
core death. The optional `XSHARP_TEST_ROM_X2` check verifies SHA-256 receipts
for control, collision, placement, weapon rows and animation data.

The engine still delivers weapon contacts through its normal callbacks.
Simultaneous native collision ordering, Crystal Hunter interactions and
frame-level playback remain unverified. The common death effect and drops
remain in use. The ten fragment requests and drop selector at `03:A8F0`
need separate dispatcher support.
