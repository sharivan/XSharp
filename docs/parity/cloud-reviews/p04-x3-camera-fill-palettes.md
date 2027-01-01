# P04. X3 palette admission during the opening camera fill

The US Catfish opening lifts the camera by 256 pixels under forced
blank. Each subsequent row descends by 32 pixels. The first native
placements at (384, 2688) enter the event band when the camera top
reaches 2432. In the recorded opening this is observation 33.

The previous standing host kept both palette owners across the
checkpoint import. Its first 33 states linked two empty records per
state. The bounded importer now returns respawnable camera placements
to the scanner. Each exposed band uses the ordinary event scan and
slot allocator. The gameplay scanner retains its checkpoint position.
Cancelling the fill immediately scans the restored checkpoint view.

At $00:DF3B the camera pass reserves $1818 and $1838 through $02:D859.
The programs stay pending until the first $00:9C09 small effect pass
after READY allocation. $02:FE6C initializes them on observation 76.
Both clocks start on 77. The neighboring effect remains vacant.

Run `test_x3_catfish_opening` for the CPU requests and
`X3OpeningPaletteTests` for the independent import through observation
243 and cancellation at 32. `X3StageOpeningTests` also checks the
camera lift and row steps. This scope excludes the READY artwork
and the contents of the transferred graphics.
