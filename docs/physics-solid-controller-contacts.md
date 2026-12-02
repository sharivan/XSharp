# Solid-controller contact sources

`IPlayerSolidContactSource` lets an optional entity controller supply resolved
contact without coupling the player to that actor, original-game flags or a
render/audio host. `PlayerSolidContact` uses semantic engine directions:

- `BlockingSides`: LEFT/RIGHT for side contact, DOWN for support, UP for a ceiling.
- `WallJumpSide`: LEFT or RIGHT for an authoritative object-wall jump contact.
  NONE retains ordinary map/sprite probing. A blocking side alone need not be
  climbable, and a wall-jump tolerance need not physically block movement.

The engine unions blocking sides from live, nonremoved sources. The last live
nonempty wall-jump source wins, matching a controller that replaces an earlier
object-side decision. A source must check player ownership and its own geometry;
it must not return contacts belonging to another player. The player samples once
at the beginning of its AI update and retains that sample through its physics.
Actor callbacks later in the update therefore affect the next player update,
including when legacy dispatch runs player physics after actors. Pausing retains
the sample without advancing it. Removing the source clears it on the next
player update. Normal player save states retain both semantic direction fields.

These are additive contacts. Ordinary world and sprite sweeps still constrain
motion; the API itself neither teleports nor moves the player. Downward support
does not count as landed during an upward impulse, so a cached platform contact
cannot cancel a newly launched jump. NoClip, disabled solid-sprite collision,
spawn, death, capture and mounted-vehicle control do not consume these contacts.

An authoritative object-wall contact precedes the ordinary map head-clearance
probe. This is intentional: X3's04:8529..8534 and04:88E7..88F2 accept the actor
contact at player offset2C before calling04:C988. Without this distinction,
expanded object-side tolerance would be lost in a second, narrower geometry
query. The capsule's native side test is documented in
[the capsule investigation](parity/armor-capsules.md). A provider is responsible
for applying its reviewed clearance policy before returning such a contact.

Headless production-player tests exercise both jump directions with all four
physics profiles, actual kick impulses, nonclimbable blocking sides, contact
withdrawal, source removal, NoClip, preservation of upward velocity, once-per-
update sampling, source ordering and the distinction from world head clearance.
Existing ledge-clearance tests remain unchanged and continue to cover map-only
wall jumps. This API does not by itself establish original actor scheduling or
replace a particular actor's sweep/collision implementation.
