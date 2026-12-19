# X1 Mole Borer, event 2C

The 403-byte controller span at $83:BF44 matches the previously pinned
[movement-audio source](../mole-borer-sound-source.json). The new source
test also checks the body and terrain descriptor at $86:CE79, weapon row 9
at $86:F06D and the destruction effect helper at $84:A4C6.

- The first dispatch loads 60 HP, two points of contact damage and positive
  horizontal speed 320/256. A vertical separation below 32 whole pixels or
  a hit wakes the body. The next walking dispatch advances selector 0,
  requests sound 42 on frame 3 entry and integrates X only.
- Walking and falling share the original X1 terrain resolver. No contact
  stops horizontal travel and clears both speeds. The fall adds 64/256
  downward per update. Landing restores horizontal speed and retains the
  vertical register. The next walking update still integrates X alone.
- A lethal hit triggers sound 21 once and starts a 180-update breakup.
  The airborne branch keeps falling and counts the landing update.
  The remaining counter controls visibility. Before retirement the global
  four-update gate requests a burst with three RNG calls.

## Drill and terrain

The attack box is selected by the low seven flags of the current selector 0
entry. The loop flag on the return pose leaves selector 1 for this lookup.
$83:BF4F..BFA6 checks the body and drill in that order. Body hits use row 9
and normal two-point contact. Drill-only contact deals 127. Receiver row 0
at $86:EFB9 reflects ordinary shots. Columns 27 and 28 deal 127 and 16.
The broad box spans both parts. The engine's per-part overlap test leaves
the open space under a raised drill harmless.

$84:8F07 marks the initial pose as entered. $83:C036 consumes this event on
the first walking update, then at script entries only. Before horizontal
movement, $83:C0D7..C386 tests a 3 by 2 area at the offsets in $86:CE93.
Only raw collision values of at least $34 break. The second pass rebuilds
each cut and non-solid cardinal neighbors in descending row and column
order, indexing $86:CE9B with four solid-edge bits. Replacement maps use
the existing ForegroundTilemap atlas and placement-local map changes.
This adapter accepts only X1 packages carrying the matching source SHA-1.
UseOriginalTerrainPatches can disable it for custom content.

$83:C316 requests four small-effect 23 chips per broken cell, with one
random draw before allocation. The high variant bit selects the supplied
Mole Borer images 4 through 6. The effect reuses the existing motion and
slot APIs. A failed slot ends only that burst.

## Coverage and remaining limits

Run the MoleBorer filter with XSHARP_TEST_ROM_X1 for the source hash checks.
The focused regressions cover activation, movement, contact and reflection,
the gap under the drill, animation entry, cut order, masks, allocation
pressure, revision gating, debris images, cooldown, breakup and audio.

The brief vertical tremor requested at $83:C178 remains unbound. The host
still owns placement, effect scheduling, non-native weapon ordering and
offscreen lifetime. The initial mechanical cue retains its existing host
explosion. Forced removal of a healthy actor retains the ordinary break
contract. No projectile firing branch was found in the body dispatch.
These source and fixture checks do not establish scene or rendering parity.
