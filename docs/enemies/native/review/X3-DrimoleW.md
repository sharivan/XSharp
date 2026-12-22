# Drimole-W (X3 event 0C)

Source review used the existing x3/0c-drimole-w project materials and local X3 USA revision B226F7EC59283B05C1E276E2F433893F45027CAC. The body and projectile share the existing assembly 15 atlas. No new graphics or animation files are required.

- $07:A5B3..A68F initializes a 40-step patrol at 288 subpixels per update. The leading probes are 24 pixels ahead at y+4 and y+18. The first must clear and the second must support. Reversals mirror the remaining count.
- $07:A78E and $02:DAB8 check the player's vertical delta in [-16,16). One random low bit selects the lob on odd values and the paired drills on even values. $07:A691..A735 gates reload timers on the last-pose flag. The frame schedule follows $3F:8E92 and the post-action advance at $07:A63B.
- $07:A7EC..A8AD and $06:BD2F..BD46 specify independent muzzle offsets, an asymmetric lob clamp and successful-allocation sound commands. $07:A736 releases both drills on destruction. The existing projectile-source.json record identifies projectile 07 and its launch sites.
- $08:BE75..BFDE initializes and dispatches the two projectile forms. The first 16 drill movements use 80 subpixels each, then 512 until horizontal impact. The later 48-step countdown requests command 45 on each nonterminal step. The lob uses upward speed 1280 and downward acceleration 64, applied before movement by $02:D7C2.

The previous idle controller could not reach any of these attacks. X3DrimoleWReviewTests exercises the height edges, RNG gate, patrol turn and missing support, both reloads and muzzles, lob clamp and gravity, accepted or rejected allocations, drill flight frames and wall decay, and destruction launches. These are focused managed regressions.

## Shared projectile records and damage

With original slots enabled, each launch calls the shared allocator modeled
after $02:D8DE. A failed upper launch consumes the stage and the lower
launch checks again after reload. On destruction $07:A736 requests the
upper drill first. With one empty slot only that drill fires. A failed
request emits no launch cue. Reused records keep their subpixel fractions.

Mode zero initializes projectile 07 without drawing or moving. The next
dispatch at $08:BF17 moves before checking visibility. Crossing the 32-pixel
margin schedules silent removal. The last drilling step has already
submitted the sprite. Both paths release the record on the following pass.
A lob that hits terrain or deals damage to the player schedules an explosion
instead. The tests exercise the accepted damage callback separately from
the player collision system.

The centered body uses 16-pixel half extents at $06:BD25 and receiver 02
at $06:E2C5. Drill receiver 0D points to $06:E667. Its 38 columns are
checked against the responses extracted by extract_x3_buster_damage.py.
Columns 08, 0C, 15 and 1E ignore hits. Other columns dispatch response 80
through the existing weapon reflection method. The lob skips incoming
attacks via flag +30. The original $04:CFEC skips cue 2A for column 12.
Exact per-weapon reflection audio and state changes remain to be compared.

Engine adaptations remain for map masks and collision correction, body offscreen cleanup, hit ordering and drop selection. Cosmetic smoke, wall chips and debris are omitted. No live playback or full-scene parity is claimed.
