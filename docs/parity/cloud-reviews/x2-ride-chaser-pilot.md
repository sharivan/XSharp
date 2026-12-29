# X2 mounted player art (B79 and R07)

The [indoor ramp report](field-reports-2026-12-29.md#r18-x2-ride-chaser-armor-on-the-indoor-ramp-b79)
shows blue X on the Cheval. The old combined image contains that rider
permanently. It cannot select an equipped part. X's sprites and the
hull use different graphics sources in the original.

## A common bank for two controllers

Each native image from 104 to 108 selects two dynamic tile transfers
from $05:9609. The same tiles serve the base X and each follower.
Group $00 is the stock base. The helmet substitutes group $18. The
other parts use the independent pose directories for $5D, $5F and
$5E in draw order. $0D:8000 locates the groups. The current equipment
chooses the layers. The player controls the heading after conversion
to the engine's right-facing convention.

| Player image | Stock | With helmet | Arms | Legs | Body |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 104 | 391 | 398 | 44 | 109 | 102 |
| 105 | 387 | 394 | 46 | 110 | 125 |
| 106 | 393 | 400 | 51 | 110 | 121 |
| 107 | 288 | 302 | 81 | 43 | 30 |
| 108 | 256 | 267 | 74 | 0 | 56 |

The table counts nontransparent samples of each layer separately.
The leg entry for image 108 references a blank tile above the rider.
It stays blank. Each body direction uses the same transfer and the
player transform mirrors the complete assembly. These are the X2
parts. An explicitly equipped part from another game does not select
the corresponding X2 art.

## Checks and limits

[The extraction check](../../../XSharp.Tests/X2RideChaserPilotTests.cs)
covers the five poses with all sixteen equipment masks, rejects the two
neighboring images and checks the 25 aligned layers against their
reference pixel indices. The optional local resource is generated below
the build intermediates. If it is unavailable the selector returns no
override. The existing four opening banks retain their checksums.

The two riders have separate clocks. A fresh Game Start has no equipment,
whereas the controlled full-equipment initialization can select all four
pieces in the opening poses 104, 106 and 105. This bank check alone cannot
establish the completed draw, layer order or dismount on either route.
