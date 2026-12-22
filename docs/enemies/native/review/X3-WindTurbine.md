# X3 Wind Turbine (24)

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC, packet x3/24-wind-turbine.

## Camera event and housing

Buffalo event 78 (type 3, ID $24) enters the camera scanner at (4096,864).
The controller waits there invisibly. $07:E1BB compares integer player X
at $09DD with $1138 (4408), even while the event still holds its old position.
A distance below 160 activates the housing at (4408,912). The two word stores
preserve slot fractions. The controller has no offscreen retirement check.
$02:D636 gates submission, leaving the controller active.

At $07:E2D4 the running gate compares integer player Y/X at $09E0/$09DD
against the housing words at +08/+05. The six-pixel subtraction writes only
$09E0, preserving subpixels and stored velocity. XSharp recognizes the source
placement on the imported X3/02 level when native controllers are enabled.
The existing export retains the scanner event in both editable and binary
levels. Other placements use their authored position and leave terrain alone.

## Combat and destruction

- $02:E15C loads the event's five-byte initializer at $06:E33D. The final
  bytes select 1 contact damage, 32 HP and weapon receiver 02. $06:C1B4
  is centered with half extents 24 and 16. $04:CEEC resolves the weapon
  column against receiver 02 at $06:E55D.
- $07:E23C selects state 04 after lethal damage. The following update at
  $07:E243 skips the lift, requests debris, then calls $07:E309 for the
  four signed explosion offsets at $06:C1BE. There is no item roll.
- $07:E2B4 requests patch 8 at housing X-16, Y-24. The stage 2 entry in
  $05:E739 resolves to $05:EA64 via $02:C411. Two horizontal runs point to
  offset $65 (map zero three times), the last to $6B (maps 89, 90, 91).
  The upper left cell starts at (4384,880). The three rows originally
  contain maps 77 through 85. Only this instance of the blocks changes.
- $07:E26F sets $1F53, clears the lift bit at $0A14 and calls $02:D928,
  bypassing the event rearm at $02:D917. XSharp clears the player's
  updraft source and prevents re-entry from restoring this machine.
  The exported OnKilled output also stops the three placements of
  buffalo_snow. See [Buffalo event 02/03](../../../levels/native-level-animation.md#x3-event-controlled-scenery)
  for the controller, tile transfers and fade timings.

## Validation and limits

The old fixed-point checks admitted X offsets of -160 or -32 plus a fraction
and excluded players fractionally below the housing in the same integer Y row.
X3WindTurbineReviewTests.cs exercises both edges, activation without immediate
lift, subpixel retention and release of the flag read by Triad Thunder.
It also checks the ROM spans, receiver damage, lethal transition and explosion
origins. The packaged X3/02 checkpoint 0 test `--wind-turbine` drives camera
and player coordinates and injects lethal damage. It checks activation,
lift, the nine replacements, three neighboring cells, duplicate snow
prevention, gradual shutdown and camera re-entry.
Run it with and without `--original-object-slots`.

## Wind and fragments

$07:E208 requests effect $1F immediately. $07:E219 decrements the delay
before checking it, so the following attempts occur on updates 5, 11, 17
and so on even if the shared forty-slot pool was full. $07:E27E writes the
integer X and Y minus eight and stores the owner. The running machine checks
weapons before lifting the player. There is no normal player contact pass.

$00:F565 points to $00:F645 and then $02:F7C7. After initialization the
gust checks visibility, advances selector 1 of assembly $43 and rises
16 pixels. Frames 1 through 4 last six updates each. The first position
strictly above Y=504 selects removal for the next update, as does an absent
or retiring owner. Custom placements use the same 408-pixel cutoff relative
to their own housing. $06:A72F selects scripts 2 through 5 for the four
randomly oriented fragments at destruction. They reference frames 5 through
8 in the existing sheet.

Tests cover the spawn intervals, failed requests, animation loop, height
boundary, delayed release and partial allocation. Both packaged Buffalo
modes check a moving gust and four fragments alongside the terrain changes.
Visual parity of the individual pixels and competing native effects during
a complete playthrough remain unverified.
