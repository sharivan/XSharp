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
instead. The contact tests exercise both accepted and rejected hits after
motion, including the boundary where the projectile first touches X.

The centered body uses 16-pixel half extents at $06:BD25 and receiver 02
at $06:E2C5. Drill receiver 0D points to $06:E667. Its 38 columns are
checked against the responses extracted by extract_x3_buster_damage.py.
Columns 08, 0C, 15 and 1E ignore hits. Other columns dispatch response 80
through the existing weapon reflection method. The lob skips incoming
attacks via flag +30. The original $04:CFEC skips cue 2A for column 12.
Exact per-weapon reflection audio and state changes remain to be compared.

## Terrain and contact order

At $07:A61A the body checks $02:D636 before moving. Leaving the draw
window schedules silent retirement through $07:A736. Patrol uses the raw
material from $07:A7D7 and $04:BE4F, masked with 03. The body checks
weapons after its action and skips player damage on a lethal hit.

The drills check the player before terrain in all three phases. The first
record at $06:D1CB has half extents 9 by 7 for player contact. The next
record at $06:D1D0 has half extents 9 by 2 for weapons and terrain. After
acceleration $08:BF67 uses $04:C0F7 to correct position on both axes.
Only flags 01 and 02 start boring. Water, ladders and slopes are not walls.
The lob has two 4 by 4 half-extent records. Its +2F disables the four-pixel
floor lookahead. At $08:BFBB any terrain flag preempts player contact.

On destruction, the body requests four effect 2B fragments after the two
drills. $06:A6CF selects scripts 04 through 07, frames 19 through 22 on
the existing sheet. The drop uses row 04 ($06:B493) with weapon overrides
to 07 or 08 from $06:BC26.

The muted X3/07 level smoke checks patrol and both attacks near the first
placement with normal and original object allocation. The impact position,
speed, timer and pose are XSharp regression baselines. A full-scene movie
comparison remains open.

## Drilling effects

- $00:F553 and $00:F567 dispatch small effects 16 and 20 via $00:F61D
  and $00:F64A. Both use existing assembly 15 images. Selector 0F holds
  frame 23 (24 by 16 pixels), selector 08 holds frame 18 (8 by 8 pixels).
- $08:C026 requests effect 16 at the corrected integer drill position plus
  22 pixels in the firing direction. $02:F6F6 initializes it without drawing.
  $02:F717 draws at that fixed point and tests the owner flag at +3B.
  $08:BF96 signals release on the last of 48 drilling updates. XSharp also
  removes the effect if its owner disappears before signaling.
- $08:BFDF requests effect 20 after countdown decrements to 40, 32, 24,
  16 and 8. It uses the moving drill position. X and Y fractions belong to
  the effect record. Its initial horizontal speed is 384 subpixels away
  from the wall. $02:F831 samples the low ten bits of the full accumulator
  returned by $04:BE35 for upward speed. Rejected allocations skip this draw.
- $02:F855 integrates acceleration (48 subpixels downward) before motion.
  Odd ticks of $09CB skip submission and culling. A failed even-tick draw
  sets mode 4 for release on the next pass. XSharp uses its frame counter
  as the phase source. Matching its initial phase to an imported movie
  and verifying the rendered output against consecutive PPU frames remain open.

DrimoleWArtTests reads the existing atlas without writing images. The USA
ROM event data at $06:E2C5 selects assembly 15 and graphics 03. Tunnel
Rhino load set 1 at $08:8D1D binds palette 001E. The test samples the
decompressed 4bpp tiles in native part order, including flips and transparent
indices, and compares the palette, origins, dimensions and every pixel
inside all 24 retained crops. Frame 18 uses the single part at $0D:FB28.
Frame 23 uses the three parts at $0D:FB5C.

The X3/07 smoke follows the upper drill to the wall and through all 48
ticks. A previously used projectile slot changes the first chip's integer
X by one pixel while the fixed impact stays at (2988, 1701) in both modes.
The unit tests cover the opposite direction, allocation failure, recycled
effect fractions, motion, submission and release.
