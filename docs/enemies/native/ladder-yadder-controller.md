# Ladder Yadder native controller

X1 USA SHA1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The [source packet](ladder-yadder-controller-source.json) retains
`87:A9DF..ABA2`, the signed point-query prefix, combat descriptor, resistance
row and all four group78 programs. The C# adaptation is manual; Shared stores
no renderer, audio, ROM or engine state. Optional X1 content supplies terrain,
combat, presentation, lifetime and native common audio.

## Normal climb and dormant branches

The source initializes HP3, contact2, resistance row3, home integer X and a
32-update turn counter. Each end holds32 updates, then up to31 one-pixel moves
precede another turn/hold. Movement probes `(X,Y-16)` while ascending and
`(X,Y+16)` while descending. Only raw collision12 permits that direction;
a missing ladder reverses velocity and resets the turn counter before moving.
Coordinate fractions survive both movement and integer anchor assignments.

The standard controller stays in phase0. Its source contains phases2/4/6 for
extension, opposite-side climb and retraction, but the reviewed normal climb
does **not** assign phase2. No proximity transition or attack has been invented.
Those branches are retained and covered using explicitly supplied phase
contexts. Programs1/3 use low flag bits to select X offsets10/15/14; bit40
suppresses both weapon reception and player contact. The return branch counts
60 active motion/turn updates, excluding holds. Source flag34 and its facing
bit40 are preserved; priority against background planes remains a precision gap.

The normal climb uses source program0 and the opposite side program2. All nine
existing atlas frames remain unchanged. A fresh packet extraction was inspected:
the 256x64 RGBA atlas had zero different pixels (the PNG compression differed).
A retained automated test now recomposes the ROM atlas, decompresses the existing
PNG scanlines and compares every RGBA pixel and every frame origin.
The exact native programs are an independent generated animation sidecar, so
art re-export does not discard them. The normal combat box is centered(0,0)
with half-extents7/12. Canonical geometry is mirrored once by the entity.

## Combat, lifetime and regeneration

Native weapon requests use row3, including normal buster1, semi2 and charged4.
Common hit/destruction sounds reuse the prepared X1 bank. There is no projectile,
direct action queue or RNG call in the body. Its lethal path invokes the shared
explosion23 helper; it never invokes the pickup helper. Generic drops are off.
The engine's shared explosion supplies the visual; exact task/effect allocation
and destruction ordering remain a later precision comparison.

The outer retirement window is64 pixels around the camera, independent from
the32-horizontal/16-vertical draw margin. Engine camera dimensions extend these
native256x224 windows for custom resolutions. Removal uses the normal entity
respawn services. Admission/proximity scheduling and original slot residue are
not newly certified by this controller port.

The body never reads its packed placement byte. The import callback keeps
only Origin; no new native subtype setting is exposed. Existing four Kuwanger
placements already resolve this factory, so no level-data rewrite is required.

```powershell
python tools/parity/extract_x1_ladder_yadder_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
& ./tools/Test-Regressions.ps1 -NoRestore
```

The extractor regenerates the source receipt, Shared tables and animation
sidecar. `docs/enemies/x1-art-recipes.json` retains the native combat geometry.
The original packet remains extractable by EnemyExtractor ID3B.

## Validation limits

Native buster damage in the host is checked with a native-identity receiver
probe, separate from input-driven projectile timing and flight.

See the [validation receipt](ladder-yadder-controller-validation.json) for actual
commands and results. Controlled branch checks are not original-game traces.
No new original-game movie, PPU or acoustic comparison was performed. Original
priority/contact/task timing, external activation of dormant branches, native
slot residue and exact admission remain open. This functional source adaptation
does not establish full runtime parity with the original.
