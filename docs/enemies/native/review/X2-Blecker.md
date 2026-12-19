# X2 Blecker review

Source packet `x2/37-blecker`, local X2 SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Static controller review only.

## Body

Event 0x37 dispatches to `$03:A64B`. Initialization sets 18 HP and 2 contact
damage. The suspended block runs the platform path without the usual receiver
passes. Spotlight event 0x55 (`$00:FE03` to `$29:9975`) raises the room alarm
at `$29:99FF` after player overlap and a tile exclusion. Its recovery clears
the alarm at `$29:9A9B`. Blecker samples that value at `$03:A6E3` and
`$03:A742`. A host can hold `AlarmActive` high or call `SignalRelease()`
for one update. The controller also reads the shared room alarm from
[Spotlight event 0x55](X2-BleckerSpotlight.md). Placements stay solid and
dormant until signaled.

The next dispatch stores an upward 2 px/tick launch, then `$00:D98D` subtracts
64 subpixels before each move. Bottom contact starts script 1 and requests
impact 33 once. Assembly 53 at `$2F:C3EF` selects frame 3 while suspended.
The opening holds it for 14 updates, shows frames 4 through 8 for three each,
then 9 and 10 for four each. The marker at update 37 starts script 2 immediately.
The firing state advances that script only while counting down. Each alarm
update raises the reload tier up to three. The delays at `$06:D040` are
60, 50, 40 and 30, latched on a separate reload update.

The receiver switches from `$06:D022` to `$06:D02C` on impact. The adapter
uses the engine's solid collision and terrain sweep. The separate side-contact
player flags at `$03:A82C`, exact terrain pushout and platform carrying still
need comparison. X2 native weapon columns use receiver row 3 at `$06:F4C8`.
Break, explosion and drops use the existing engine services.

## Projectile 1B

`$03:A76A` requests 7C from Overlay-5B before allocation. The muzzle is 20
pixels above the body. `$03:A7A8` uses the 32-way selector at `$08:DD6A`,
octants at `$06:B04F` and components at `$06:F324`. The signed half-add at
`$03:A817` preserves negative odd rounding. Script 3 cycles frames 14 through
17 each update. The shared shot's persistent-contact mode expires on update
45. Below 20 remaining, the draw request depends on counter parity.

At `$03:A7D3`, projectile initialization selects the contact record at
`$06:D03B`. Both center offsets are zero and both half extents are six pixels.
Blecker supplies that centered 12 by 12 box when the shared shot is configured.
The four visible frames remain 16 by 16. Other shared shots retain the existing
frame-derived bounds and size limits.

The engine adapter uses its own frame counter and entity capacity. Slot
ordering, offscreen retirement, precise player damage timing, draw timing and
complete stage behavior remain unverified.

`X2BleckerReviewTests.cs` exercises the untriggered platform, release and apex,
impact, script boundary, reload tiers, weapon columns, directional rounding,
projectile persistence after owner removal, blinking and retirement. Contact
tests check the pixels immediately inside and outside all four edges on both
headings across the four spin frames, plus an unaffected shared shot. Existing
sound checks also cover rejected allocation. Integration and runtime validation
are separate.
