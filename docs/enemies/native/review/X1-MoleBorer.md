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

The host still handles shot ordering, the frontal shield, placement, visual
pool pressure and offscreen lifetime. The second rotating drill hitbox,
frame-dependent map digging and associated debris at $83:C0D7 remain
unimplemented. The host explosion visual also accompanies the initial
mechanical cue. Explicit forced removal of a healthy actor keeps the host
break contract. No projectile firing branch was found in the body dispatch.

Run the MoleBorer filter for source receipts, activation edges, movement,
landing, cooldown, breakup and sound checks. Set XSHARP_TEST_ROM_X1 for
the optional source test. Whole-scene and render parity remain unverified.
