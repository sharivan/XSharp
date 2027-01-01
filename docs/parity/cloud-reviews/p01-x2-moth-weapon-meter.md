# X2 weapon meter on the first player task

At Burner 189 the player had selected Item Tracer with full energy. The
weapon meter still had value zero and remained hidden until 191. The
native output displayed the selection at 190. The first two outputs
each lacked 1,052 pixels. At 192 the filled bars and the lower cap had
121 color differences.

The two imported weapon dispatches now refresh the meter before the
ordinary HUD update loop starts. A display test exposed an independent
handoff issue. Keeping the previously displayed READY image left 411
banner pixels at 189. The pending READY submission had already removed
the banner. Where an X2 admission clock is available the renderer prepares
the current banner while displaying the preceding submission. The final
READY submission passes to the first player task only with the same
clock and consecutive task byte. Brightness still follows the visible
post. Other entrances retain the direct banner path.

The common X2 weapon HUD now indexes the existing life bar artwork with
the five colors used by the selected weapon's OBJ row. The game still
uses its existing 12 × 11 icons. The source test executes all ten
selection programs and checks 50 colors at CGRAM $B0. It also compares
the 920 surrounding cells to the transfers selected by $06:96A2. The
lower cap's bright corner moves to the opposite side for Strike Chain.
A device reset test checks that the icon and the filling both use the
replacement textures.

The same-display check now passes at Burner 1–259. Three pixels differ
at 260, at the same positions as Neons 261. These are partial renderer
checks. They do not certify either movie.

| Replay | Exact RGB24 before | Exact RGB24 after | Previously exact images lost |
| --- | ---: | ---: | ---: |
| Burner | 204 of 797 | 446 of 797 | 0 |
| Neons | 552 of 917 | 552 of 917 | 0 |
| Slope Jumps | 1 of 568 | 58 of 568 | 0 |

The indexed color correction applies to Slope Jumps as well. That
initialized state lacks the admission clock and retains its direct
display path. Neons and Gator Capsule 1–512 kept all prior hashes.
The four checks retained the engine positions, camera and input
positions reported alongside every draw.
