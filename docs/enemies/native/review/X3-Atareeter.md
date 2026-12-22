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
* The byte at `$06:E337` selects receiver 04. The 38 columns at `$06:E5A9` match
  receiver 02 except for the special command in column 08, which skips HP
  subtraction. `$04:CEDC` records the weapon column. A surviving column 09 hit
  clears the eating flag at `$07:DC7A`.

## Submission, weapons and removal

The five-byte header starts at $06:E333. Its last three bytes select
contact 8, HP 30 and receiver 04. At $07:DC52 the actor moves and tests
the new position against the 32-pixel draw margin before advancing the
animation and jaw. Both boxes at $06:C184 use radii 22 and 9. Their center
is one pixel forward and nine pixels above the origin. $07:DC6B takes the
first overlapping weapon in slot order and then checks player contact
only if the body survived. A column 09 hit can prevent the next bite,
but the terrain change on this tick has already happened. The drill
path at $07:DC4D uses the shared $02:DDF6 pause.

The next mode 04 update releases the record. Offscreen removal skips
the effects. A lethal hit takes $07:DC9C and requests selectors 0 to 3
through $02:D96D. Each attempt advances the orientation RNG before
reading $06:A69F + 4 * $22. All four bytes at $06:A727 are FF, so none
allocates a fragment. A small explosion and drop row 0 follow before
release. The fifth random draw selects the item.

## Effects while eating

* $07:DD03 checks the low three bits of the global counter $09CB before
  the eating flag. On zero it requests two rising effects through
  $07:DE18, ten pixels forward and at the center, both at Y+4. Effect
  10 uses assembly 17 script zero and rises 64 subpixels per tick.
* $07:DDCD requests three pieces after each successful terrain edit.
  The selector table at $06:C18E maps the low two random bits to scripts
  6, 7, 8 and 5. Assembly 48 stores poses 5, 6, 7 and 4 for those scripts.
  The draws occur even if the shared small-effect pool is full.

## Regression coverage

`X3AtareeterReviewTests` checks both directions, animation markers, map
boundaries, contact ordering, drill recovery, drop thresholds, partial and
full effect pools, and custom terrain. Run `XSharp.LevelSmoke` with
`--atareeter` on X3/08 checkpoint 0 with and without `--original-object-slots`.
It approaches events 87, 89, 90, 91 and 95 from the left, checking the first
changed cell, adjacent terrain and the three fragment poses.

In this test route event 91 starts at X=6416 in the default mode and at
6416.375 with retained slot fractions. Both steps subtract 32 subpixels.
The first bite therefore replaces map 15 at X=6415 in the first run and
map 19 at X=6416 in the second. These are XSharp observations for this
camera route. The test derives the cell from the actual starting position.

Linked weapon
response 84, pixel-level effects and whole-scene parity remain open.
