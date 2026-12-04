# Optional native glitches

User requirements recorded on2026-12-04. The following switches are planned,
not implemented convars. They must all default to disabled. Functional weapons
or bosses alone must not be reported as proof that their associated glitch is
supported. Keep the engine's ordinary operation independent of console lag and
native entity-slot accidents; implement reviewed compatibility semantics.

| Planned option | Default | Required behavior and investigation |
| --- | --- | --- |
| Charged Crystal Hunter / Crystal Storage Glitch (X2) | Off | An optional original-compatible charged-weapon lifecycle must preserve the interactions needed for CSG. Review storage, interruptions, player state and weapon switching together. See the [current compatibility boundary](../parity/x2-crystal-hunter/crystal-storage-glitch.md). |
| Boomerang Cutter / Phantom Grab (X1) | Off | When this weapon is implemented, add a convar that independently allows or prevents Phantom Grab. Ordinary item retrieval must remain available with the glitch disabled. |
| Magna Quartz skip, Crystal Snail stage (X2) | Off | When the miniboss is implemented, add a convar controlling its original glitch skips. The user describes multiple lag-related routes, principally a charged Speed Burner from a particular point in the approach corridor. Investigate trigger admission and native lag scheduling rather than inferring the skip from a coordinate alone. |
| Armored Armadillo refight skip, Sigma Stage3 (X1) | Off | When this refight is implemented, add a convar controlling the original skip. The user describes charged Shotgun Ice pushing X through a particular approach into the door while bypassing the camera trigger, so the boss does not spawn and the right passage remains open. Review the sled, door, trigger, camera and room-controller interaction together. |

The descriptions above are user-provided references, not newly verified ROM
findings. Before analyzing or implementing each case, ask the user for a BizHawk
movie demonstrating that route. Ask at that point, not now. Retain the game/core,
ROM revision, inputs, setup and state/trigger evidence alongside the resulting
source review; multiple distinct skip routes may need separate recordings.

Each eventual convar must participate in initialization/environment settings,
save-state/demo determinism and the existing convar access/persistence policy.
Tests must cover both enabled and disabled behavior and ordinary operation.
Do not silently enable stock SNES overload/lag precision when enabling a single
compatibility feature; document any timing prerequisites explicitly.

Neon Jump switches are a separate current requirement: X2 has one switch; X3
has independent frontal/upward switches for normal Neon and Saber Neon. All five
default to enabled, unlike the future switches listed above.
