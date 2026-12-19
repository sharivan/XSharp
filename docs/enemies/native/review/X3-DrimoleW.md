# Drimole-W (X3 event 0C)

Source review used the existing x3/0c-drimole-w project materials and local X3 USA revision B226F7EC59283B05C1E276E2F433893F45027CAC. The body and projectile share the existing assembly 15 atlas. No new graphics or animation files are required.

- $07:A5B3..A68F initializes a 40-step patrol at 288 subpixels per update. The leading probes are 24 pixels ahead at y+4 and y+18. The first must clear and the second must support. Reversals mirror the remaining count.
- $07:A78E and $02:DAB8 check the player's vertical delta in [-16,16). One random low bit selects the lob on odd values and the paired drills on even values. $07:A691..A735 gates reload timers on the last-pose flag. The frame schedule follows $3F:8E92 and the post-action advance at $07:A63B.
- $07:A7EC..A8AD and $06:BD2F..BD46 specify independent muzzle offsets, an asymmetric lob clamp and successful-allocation sound commands. $07:A736 releases both drills on destruction. The existing projectile-source.json record identifies projectile 07 and its launch sites.
- $08:BE75..BFDE initializes and dispatches the two projectile forms. The first 16 drill movements use 80 subpixels each, then 512 until horizontal impact. The later 48-step countdown requests command 45 on each nonterminal step. The lob uses upward speed 1280 and downward acceleration 64, applied before movement by $02:D7C2.

The previous idle controller could not reach any of these attacks. X3DrimoleWReviewTests exercises the height edges, RNG gate, patrol turn and missing support, both reloads and muzzles, lob clamp and gravity, accepted or rejected allocations, drill flight frames and wall decay, and destruction launches. These are focused managed regressions, pending integration execution.

Engine adaptations remain for map masks and collision correction, offscreen cleanup, weapon damage and hit ordering, drop selection and projectile slots. Cosmetic smoke, wall chips and debris are omitted. No live playback or full-scene parity is claimed.
