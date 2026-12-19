# X3 Atareeter (event 22)

The local USA image matches SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
The SHA-256 of `$07:DC00..DE17` matches the existing receipt in
[direct-control-source.json](../direct-control-source.json). Event records
`$3C:EF27, EF37, EF3F, EF47, EF65` place this actor in stage 8.

* Initialization calls `$02:E13F` to face X, including right on an integer
  tie. `$02:D78E` integrates velocity before animation dispatch. The retained
  assembly 48 scripts arm horizontal speed on update 28, with the first
  displacement on update 29. Closing clears the stored velocity immediately.
* `$07:DD26..DD89` reads collision bytes through `$04:BE4F` at signed
  offsets (21, -5) and (22, 2) in the facing direction. Strip bit 7.
  A nonzero upper code or lower code 0, 3 or 4 closes the jaw.
* The center check at Y+8 first rejects collision 0 and 3F. The comparison
  at `$07:DD9A` uses the **map ID** returned by `$04:BEF3`. Stage 8 patch 1
  via `$02:C411` and `$05:E739` resolves to `$05:EDC9`. The single write at
  offset 19 hex selects map 17 hex for source maps 15, 16, 18 and 19 hex.
  This change uses the prepared foreground atlas and a placement-local write
  only for matching stage 8 packages. Custom terrain stays untouched.
* Header `$06:E335` selects receiver 04. The 38 columns at `$06:E5A9` match
  receiver 02 except for the special command in column 08, which skips HP
  subtraction. `$04:CEDC` records the weapon column. A surviving column 09 hit
  clears the eating flag at `$07:DC7A`.

The focused tests exercise the opening, advance, closing and terminal idle,
both directions, tile boundaries, collision masking, prepared map edits and
weapon columns through the damage path. The map tests supply stage context in
memory. Package loading, special column 08 control transfer, exact weapon
ordering, culling, dust, debris, death effects and live replay remain unverified.
