# God mode and abyss recovery

`sv_god` protects the player from the camera-relative abyss death path as well as
ordinary damage. That path previously called `Die()` directly and ignored the
shared damage-immunity gate. Six new regression cases reproduced the missing
recovery before the correction.

After ordinary physics, Player remembers its latest supported position on map
geometry and the accompanying camera origin. Tracking also occurs while god is
off, so enabling god in midair can use the preceding floor. Flat terrain, slopes
and ladder tops use the existing world collider. Solid-sprite support, spikes,
NoClip, capture, vehicles, teleport/spawn and boss-door movement do not replace
this anchor. An external controller placement is sampled after it is committed.
The ordinary collision integration and profile-specific contact timing remain
unchanged.

When the existing abyss boundary is reached with god enabled, Player restores
the anchor and camera, ends teleport descent, clears locomotion/external velocity
and command-dash history, cancels an air dash and selects grounded idle. Health,
god and ordinary gravity/jump behavior are retained. NoClip keeps its existing
exemption and does not trigger recovery. Temporary hurt/scene invincibility by
itself still allows ordinary abyss death; it is independent of the god setting.

A new spawn replaces the old anchor with that spawn's position until actual
map support is found. No anchor crosses a level/checkpoint spawn. A custom player
that bypasses Spawn and has never touched terrain is placed above the current
abyss boundary rather than killed.

## Snapshot compatibility

Recovery state is an optional `xsharp-player-god-recovery:v1` engine envelope,
containing initialization and raw fixed-point player/camera coordinates. The
three runtime fields are `NotSerializable`: the legacy positional Player binary
layout is unchanged. A state without this envelope uses its restored player and
camera as a temporary fallback, then resumes tracking actual map support.
Recovery does not restore or alter the separately serialized `sv_god` setting.

The complete-host regression changes the anchor after saving, loads the snapshot,
falls past the camera boundary and requires the original saved anchor, full HP
and a subsequent normal jump. Merely restoring the current player position would
not pass this test.

## Scope

This is an engine cheat feature, not a new original-ROM physics rule. Tests cover
profile-specific grounded contacts and ordinary fatal abyss behavior, moving
sprite versus map support, spike exclusion, NoClip, camera restoration, respawn,
optional/absent state and full engine save/load. The bounded Iceless reference
is retained independently. Tests run muted.

The feature restores a position and camera, not earlier level scripts, camera-lock
outputs or modified map geometry. If a project removes the saved support or makes
that region inaccessible afterward, recovery is not a world-state rollback.
See [validation](god-mode-abyss-recovery-validation.json) for executed checks.
