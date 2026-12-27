# X1 Sting Chameleon subscreen

## Reproduction and scope

The actor originally used `Visible = shade != 0`. That dropped every body
pixel at the black end of the palette ramp. A black OAM color at a nonzero
index still participates in SNES color math. The zero index remains transparent.

A headless actor test uses the Sandbox X1/02 and X1/11 packages, their original
markers 74 and 23, the foreground and background maps, a stationary player and
the reviewed camera origins. Before the change both actors failed the visibility
assertion on the hover admission. After the change both keep the pose on that
visit. The test drives the same controllers through landing, health fill,
release and the first combat call.

The [native review](native-code/x1/x1-sting-chameleon.md) and
[bounded CPU runs](native-x1-chameleon-tables/README.md) separate the
following state from weapon and body contact eligibility.

| Native write | Rendering behavior |
| --- | --- |
| $88:8573..8588 | Main mask $15 excludes BG2. The actor holds the authored page at (0,512) in the original room and (0,256) in the rematch. |
| $88:85AD..85BD | Attribute $2B selects OAM palette 5. The working colors begin at black. |
| $88:85D1..85E5 | Prime phase one. Subscreen mask $02, CGADSUB $10 and CGWSEL $02 select full additive BG2 color math on eligible object pixels. |
| $88:85F0, $88:864E | The entrance refreshes the table on each call. Transition to the entry fall disables BG2 on the subscreen. |
| $88:88FF..8948 | The cloak rebuilds the table on waiting and even fade visits too. Darkening still consumes odd visits only. |
| $88:8959, $88:8A44, $88:8A57, $88:8AC0 | Travel keeps the previous phase. Reveal, volley wait and tongue hold advance it. |
| $88:8A64, $88:8AD7, $88:8AE1 | Each exit disables BG2 and restores combat eligibility on that same visit. The fallback exit does not consume a second countdown. |
| $88:8763..876A | Defeat releases the encounter's layer override. |

The admission delay primes the first list on its final count. Under the
controlled landing at visit 263, visits 60 through 531 build 472 lists.
Visit 532 retains phase 24. The effect uses controller state, independent
of a movie clock. Named saves retain the phase. Older positional snapshots
lack it and resume from the default phase.

## Composition and controls

The renderer draws the current pose into a transparent pass, then both
priorities of the authored BG2 page into a separate pass. A horizontal
offset applies at the source row of each opaque pose pixel. Seven
32-line indirect records restart with the same phase. The signed period
ranges from -2 to +2. A check over the union of 63 requested words matches
the SHA-256 digest under `hdmaRanges` in the [receipt](native-x1-chameleon-tables/x1.json).
The CPU publication does not prove actual HDMA fetch timing.

The masked pass adds each channel independently and saturates at 31 before
expanding to eight bits. It reuses the normal color composition targets.
Actors drawn before and after this sprite retain their original draw order.
An unsupported readback host or a nested foreground blend keeps ordinary
palette rendering and suppresses the black-only pose. Both published rooms
clear the stage blend before the encounter.

`X1ChameleonSubscreenTests.cs` checks each phase and scanline, transparent
indices, black and colored mask pixels, per-channel saturation, signed
displacements, target scaling and all three combat exits. The two package
tests check the dedicated BG2 rooms, with 46 and 51 distinct maps,
respectively. Each test also takes the real alpha cut from the embedded
sheet and checks the displaced palette colors against the loaded stage
atlas, entirely in memory. Together with the existing controller and
atlas tests, 53 isolated C# cases passed. The independent
`test_x1_chameleon_tables` suite passed eight controls including the
original descriptor publication.

Full Windows graphics validation remains open for Direct3D 9, SDL Direct3D
11 and OpenGL. Compare output order, shake and fade, one-pixel edges,
rematch resource swaps, effects on other eligible OAM palettes, physical
scanline timing and the transition to defeat. The implemented mask is
specific to the boss body. The tests provide no evidence of complete
replay parity across X, the camera and every visible or invisible actor.
