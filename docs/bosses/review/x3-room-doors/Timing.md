# X3 interior door timing

Static check of the supplied USA image
`B226F7EC59283B05C1E276E2F433893F45027CAC` and the installed X3 packages.
Addresses and values prefixed with a dollar sign are hexadecimal. Other
numbers, including durations and event indexes, are decimal.

## Identification

These are item events of type 0 and ID `$11`. The handler at `$00:DB03`
uses table `$00:F49B`. Entries `$07` and `$11` lead through different
trampolines at `$00:F4EB` and `$00:F50E` to the same `$01:E037` dispatcher.
The two IDs select different assemblies and foreground tables.

The eight Maverick stages contain 25 interior doors in total. The
following pairs bracket the concurrent Bit and Byte events (type 3,
IDs `$46` and `$47`). Indexes refer to `events/native.json`. Additional
interior doors in the same stage use the same dispatcher. The door itself
does not select either boss.

| Stage | Entry index | Exit index | Other interior door indexes |
| --- | ---: | ---: | --- |
| 01 | 88 | 91 | 38, 42 |
| 02 | 41 | 44 | |
| 03 | 30 | 33 | 81 |
| 04 | 34 | 38 | 94, 98 |
| 05 | 81 | 95 | |
| 06 | 38 | 43 | 103 |
| 07 | 50 | 54 | 97 |
| 08 | 74 | 78 | 43, 50 |

All 25 have a parameter in `$00..$0F`. None requests the bit 6 opening
bypass, the bit 7 boss music/close cue or the low-five-bit `$11` special
case. Event ID `$11` and a low-five-bit parameter of `$11` are distinct.

## Admission

`$01:E065` selects resource slot `$56`, assembly `$4C`, saves the initial
X coordinate at `+$1A`, assigns the centered trigger at `$06:D597` with
half extents 13 by 12 and selects animation 0. The trigger stays idle
until all checks at `$01:E0AE..E0F0` pass on the same item update.

- `$1F5F` bit 0 must be clear. The player state at `$09DA` must differ
  from `$58` and `$12` (wall slide), and `$0A7D` bit 4 must be clear.
  State `$58` maps to an immediate RTS at `$04:8C73` in this revision.
- A nonzero `$0A08` blocks entry only while `$0A43` is zero. The pair
  distinguishes the early hurt interval from the blink interval.
  See `$04:861C..86CA` and `$04:81E4..81FD`.
- `$01:E0D1` subtracts eight from door Y and compares the result to
  the integer player Y with BMI. In ordinary map coordinates player Y
  must be strictly greater than door Y minus eight. Exactly minus eight
  fails. Minus seven can pass.
- `$04:CC5C` also requires both descriptors and checks the player
  rectangle using integer positions, mirrored offsets and inclusive
  edges. Test the gate again while touching, e.g. when sliding down
  into the allowed range. There is no explicit facing or input test.

## Sequence

1. `$01:E0F1..E166` saves the player's horizontal speed, requests
   player state `$18` through `$04:D0E8`, sets update masks
   `$1F25..$1F2A` and invokes cleanup at `$04:D394`, `$04:D4A3` and
   `$04:D4C9`. The item sets its own active byte to `$FF` so it keeps
   updating through `$00:DAC2`. Reveal the panels immediately, render
   the opening pose and request sound `$36` on this update.
2. `$01:E167` advances animation 0 **before** checking bit 7.
   On the 92nd subsequent update, restore the approach state via
   `$04:D130`, request crossing state `$1C` through `$04:D19E` and
   reveal the foreground again. At `$01:E191` set X speed to
   `$0074` (116/256 pixels per update). Both horizontal scroll limits
   `$1E70` and `$1E6E` become saved door X plus eight. Vertical limits
   survive. Helper `$01:E3DD` returns one.
3. `$01:E1BC` calls `$02:D7F3` on X before comparing scroll `$1E5D`
   to the target. The equality update still integrates X. There is no
   fixed crossing duration. Equality selects closing script 1 and
   moves the sprite to saved door X plus 16. `$04:D1B9` ends crossing,
   `$04:D1CA` requests state `$1E`, and `$01:E1FB` issues `$36`
   again. `$37` is confined to the bit 7 branch.
4. `$01:E202` advances animation 1 before checking bit 7. On the 93rd
   subsequent update, write the closed pattern at the **saved** door X.
   Ordinarily `$04:D1EF` releases state `$1E`, then the code clears the
   masks and restores saved horizontal speed. The item advances to
   mode `$0A`, dispatched to `$02:D928`. The foreground remains closed.
   The special exit below delays part of that handoff.

`$01:E317` reads six words at `$06:D737 + 12 × (parameter & $3F)`.
`$01:E269` reads three words at `$06:D5F9 + 6 × stage` and repeats them
in both columns. Sample X and X+16, each at Y−16, Y and Y+16.
These are foreground map IDs including collision. The same helpers use
`$06:D653` and `$06:D59F` respectively for standard boss doors.

## Animation data

Assembly pointer `$3F:80E4` leads to `$3F:DB5D`. The following pairs
are pose × update count, starting with age zero on selection.
`$04:B94A` enters a final step with bit 7, causing the door controller
to leave the animation immediately. Its duration of 80 contributes no
additional wait. Consecutive identical poses can carry different flags.

| Script | Visible steps before terminal | Terminal |
| --- | --- | --- |
| 0 opening | 0×6, 1×6, 2×16, 4×4, 5×4, 6×4, 2×4, 4×4, 5×4, 6×4, 2×4, 3×4, 2×4, 3×4, 2×5, 7×5, 8×5, 9×5 | 9 at age 92 |
| 1 closing | 9×6, 8×5, 7×5, 2×5, 3×4, 2×4, 3×4, 2×4, 6×4, 5×4, 4×4, 2×4, 6×4, 5×4, 4×4, 2×16, 1×6, 0×6 | 0 at age 93 |

## Toxic Seahorse exit at (4600,1447)

Stage 04 event 98, parameter `$0A`, is the only matching event.
`$01:E222..E22D` branches to `$01:E23B`, leaving X held and
`$1F25..$1F27` set. It clears `$1F29`, `$1F28` and `$1F2A`
and restores the saved speed in the same update.

Stage 04 event 49 at (2688,640) is a type 2, ID `$08`, parameter
zero window/color-math controller. `$00:F6CF` dispatches it through
`$00:F738` to `$39:B6C4`. Its ordinary active byte starts at one
(`$00:DF75`) and gains bit 6 at `$39:B789`. While `$1F2A` is set,
`$00:DB7E` advances only slots with bit 7. Clearing this mask permits
the ordinary pass `$00:DB5D` later in the closing update.

With the controller active and in its steady state, `$39:B7F3` sees
scroll at least `$1200` (4608, exactly the new door target), stores
`$0500` and switches to mode 4. `$39:B861` increments the word before
testing against `$05FF`. The first 254 updates adjust the window
boundary through `$39:B89F`. The 255th invokes `$04:D1EF` and clears
the remaining three masks at `$39:B876`. This is a separate post-close
effect. The other 24 doors do not use this delay.

These are static controller and package findings. They do not establish
frame-for-frame equivalence of the camera, player, PPU or sound output.
