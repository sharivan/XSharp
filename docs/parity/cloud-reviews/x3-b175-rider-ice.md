# R27 / B175 · Buffalo rear pellet and wait gravity

**X3 USA · ENG-20261229-11.** The first airborne wait visit holds position
for one update. Gravity moves X on the second. The pellet follows
the player before the late terrain correction. The correction can move
the player several pixels after the pellet has sampled Y.

## Contact and landing

The table uses local visits to `$00:D957`. Y at H is the
end-of-visit position. A zero in the support column means contact with
the floor by the end of H. Coordinates and VY
are decimal in 1/256 px, except integer X. Positive VY rises. Actions and
substates are hex. H denotes the first accepted overlap.

| Phase | X | Jump | H | Action at H | Y at H | VY at H | First support after H | First `1E:04` after H | Settled Y | Retained VY |
| --- | ---: | ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Ascent | 5130 | 57 | 65 | `06:02` | 224616 | 851 | 18 | 19 | 233384 | −1088 |
| Apex | 5130 | 44 | 65 | `06:02` | 219377 | 19 | 22 | 23 | 233393 | −1344 |
| Descent | 5130 | 32 | 65 | `08:02` | 223646 | −704 | 19 | 20 | 233310 | −1152 |
| Landing | 5160 | 37 | 80 | `08:02` | 233438 | −1344 | 0 | 1 | 233438 | −1344 |
| Standing | 5160 | — | 80 | `00:02` | 233216 | 0 | 0 | 1 | 233216 | 0 |

Apex is the minimum Y of the discrete jump. VY goes from +83 to +19
there. Landing has current support `+$2B & 4` set and prior support
`+$5E & 4` clear. Standing has both set. VX stays zero and HP stays 16.

1. **H.** After the player pass, `$08:BD36` integrates the projectile.
   `$08:BD51 → $04:CB31 → $04:CC5C` succeeds at (5119,872) or
   (5149,902), with a horizontal gap of 11 after a miss at 13.
   `$08:BD5B → $08:BE04` toggles the owner latch. `$04:D1CA`
   posts `$9E` to `$0A7B` and `$80` to `$0A46`. The player action,
   velocity and coordinates survive the request. For landing, the overlap
   and the return at `$08:BD62` see Y = 234206. The later
   `$00:DA01 → $04:B58A → $04:B597 → $04:C0F7` updates Y to 233438
   by `$00:DA05`. The other four positions survive H unchanged.
   The pellet enters `02:02` with 30 visits and zero presses.
2. **H+1.** `$04:8213 → $04:822B → $04:B900` selects `1E:00`.
   `$04:823A` clears the request. `$04:9379` tests the saved support
   at `$04:9385`. In air, `$04:9394 → $04:AF67` enters `1E:02`
   with VX = VY = 0 and acceleration 64. The grounded path at
   `$04:9397` enters `1E:04` retaining VY. Y is unchanged in all five.
3. **H+2 onward.** `$04:93B8 → $04:B86C → $02:D6F8` applies
   VY = −64 and Y += 64 on the first integration. Before floor correction,
   after n integrations VY = −64n and Y = Y(H) + 32n(n+1).
   Floor correction preserves the low eight position bits. On the
   first supported visit after capture in ascent, apex and descent,
   the pellet reads Y = 234408, 234161 and 234590 respectively.
   Its integer anchors are 914, 913 and 915. After late correction the
   player is at integer Y = 911. All three anchors reach 910 next visit.
   `$04:93AD` enters `1E:04` one player pass after support appears.
   `$04:93C8` keeps that state on these supported passes.
4. **Attachment and release.** `$08:BD75` sees each new player state.
   `$08:BD95..BDA4` writes integer X and floor(Y/256) − 1 in normal form.
   `$08:BE57` counts edges on H+16,18,20,22,24,26,28,30 before testing
   the timer. Seven at H+30 restarts 30/0. Eight invokes `$04:D1EF`,
   posts `$80`, clears owner `+$3B` via `$08:BE04` and sets pellet
   `02:04`. Player action remains `1E:04` until H+31. Then `00:02`
   has zero speed, `$08:BDBC` selects projectile retirement and
   `$08:BD09` frees its slot on H+32.

## Boundary and controls

Run `python -B -m unittest test_x3_rider_ice` from `tools/parity` with
`XSHARP_TEST_ROM_X3` set to the pinned image. No field frame was supplied.
These are controlled CPU visits with the stage 2 foreground at row 2 and
fixed camera (4992,800). Marker 91 starts at (5168,910). An actor-only
warm-up through move 31 avoids a separate body hit. A standing player
at Y=911 joins at visit 32. Jump is held from the listed visit.
Mapped Jump and raw escape edges are independent test inputs.

The rider stops at X=5055.5 on visit 45. `$07:E110 → $07:E136`
allocates `$1318` on visit 48, pointing to `$0D18`. The rear muzzle is
(5087,902) on visit 49. No capture state is seeded. At the apex, immunity
blocks `$08:BD51`, while a busy owner still reaches `$08:BD57` and
blocks the request. A second identical live slot on the same visit yields
two overlaps and one request. These checks cover normal X and a live
mounted owner. They do not identify the field recording or its exact
admission time.
