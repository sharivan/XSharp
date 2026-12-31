## Hostile acid impact effects and actor adapter

The adapter uses `ToxicSeahorseProjectileControl` for `$23` subtypes 0/2/4.
A newborn completes the initialization dispatch only. Later dispatches use
controller priority −1 before the boss. The owner remains alive during explosion,
allowing `$39:A61C` and `$39:A95F` to execute in sequence. The shared
`$04:D6E0` death effect requests cue `$23` even if no visual slot is available.
Player and vehicle contact is checked after movement, including the final floor
update for droplets. The paired orbs only retire on successful contact. XSharp
delivers the player weapon hit through `Enemy` with the original weapon column
captured before notification can change it. The simulation receives the accepted
HP difference separately to retain custom and cross-game damage amounts.

Small effects dispatch after the camera via `$00:DB07`. The `$1818` pool has
40 records of 32 bytes in the native-slot configuration. The effect actor reserves
the record and imports its fractional position when that mode is active.

- `$39:A9AD` preselects group `$93` script 4. `$00:F600` dispatches through
  `$02:F263` to `$02:F2CE`. It checks the old marker before advancing. The
  first update follows allocation in the same effect pass. Script `$3F:B8CD`
  therefore exposes 7, 7, 8, 8, 8, 9 and retires on the next check. The
  `$BB` floor form is vertically flipped at Y+5. The `$3B` ceiling form uses Y−4.
- `$39:AA37` consumes one draw for every successful spray allocation. The
  upward speed is `256 + (draw & 255)` subpixels. `$06:D912` chooses group
  `$17`, script 0. Its initialization takes one update. `$02:F35B` tests the
  previous marker, then advances and moves without gravity. `$3F:A98E`
  reaches that marker after 24 movements. The controller uses the common
  `Smoke` sequence on `X3DefeatEffects`. A missing optional bank leaves
  the slot and RNG path active even though the art cannot be submitted.
- `$39:A986` and `$39:A992` issue four `$2B/00` fragments. `$02:FD2B`
  consumes two draws at first dispatch using `$06:DAE6/DAF6`. `$02:FD95`
  tests the 64-pixel culling window before adding downward gravity 48 and
  moving. Visibility alternates by slot parity with a 32-pixel margin.
  Frozen and normal fragments retain distinct effect kinds. The alternate
  palette for frozen fragments remains to be mapped.

The tests cover script timing, orientation, RNG order, fraction-preserving
motion, save continuation, receiver damage and source tables. Native slot
residue in the projectile pool, ordering of droplets allocated during the
projectile pass, cross-module effect pressure and full-scene pixel parity
remain outside this check.

## Contact and OAM evidence

`tools/parity/linux_x3_acid.py` starts the supplied USA revision with
BSNESv115+ in BizHawk 2.11. It selects stage 04, checkpoint 2 at
`$00:9ABC` and changes only boss HP from 32 to 12 at `$13:E621` after
the gauge refill. The attack, camera, terrain, small slots, graphics and
player contact then run normally. The private normal and pause-before-read
runs agree for every 256 × 224 image on updates 1740–2570 inclusive,
five domain digests per update, the sampled memories and the CPU visits.
The setup changes make this a focused reference, not a movie comparison.

| Visit | Result |
| --- | --- |
| 1923–1927 | Both records begin at (6174, 1152) and reach (6169 + 16/256, 1152 + 192/256) at the left wall. The first three offsets are (0, 9), (4, 9) and (−4, 9). |
| 1945 | The corrected center is (6230 + 96/256, 1206 + 128/256). The floor begins at Y 1216. Each projectile requests three sprays at Y 1215 and one splash at Y 1211. |
| 1946–1947 | The PPU shows the flipped group-$93 tiles at screen Y 171 and 179 on the first sample, then the first $17 tiles at Y 185. The latter cover the contact edge. The first splash has OBJ row 5 and priority 3. The spray has row 2 and priority 2. Both use queue 2. |
| 1981, 2018 and 2055 | Both members land on 1981. The first member also lands on 2018 and 2055. All 18 floor particles retain their own Y fraction and move for 24 visits. |
| 1983 | The second member hits X. The inclusive depth in `$04:CD3B–CD5D` is −16, so the three records start at Y 1190. |
| 2063 | On the rising wall contact, `$04:BE87` leaves the absolute probe height 1175 in `$0002`. The allocator adds it to 1184. These three effects advance outside the viewport. |

`$04:C525` writes the lower probe offset to `$0002` on the descending
path. `$39:AA68` adds that word to the integer projectile Y. Separately,
`$39:A830` and `$39:A92D` raise the numerical Y by nine temporarily and
`$39:A9E4` subtracts four. Moving that splash to the floor would lose the
distinction between the two groups. At all six samples spaced 40 frames
apart from 1880 through 2080, the common OBJ page at VRAM $D000 and the
32 bytes of row 2 match the existing X3 defeat-effects resource.

For a repeat, run `normal` and `paused` with separate fresh private
directories and `--emulator`, `--rom` and `--cx4`. Run `compare` on the
normal folder with `--paused` pointing at the second one. Set
`XSHARP_TEST_X3_ACID` to the parent of `normal` and `paused` for
`test_linux_x3_acid.py`. It checks the images and domain hashes against
the recorded digests and verifies the six landings, small-slot lifetimes
and OAM. Keep source binaries, memory dumps and frames outside Git.
