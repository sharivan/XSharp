# Crawfish floor events in X3

Stage $06 has one type-3 event for each of the two controllers below.
Both were absent from the factory. Neither draws a sprite. The event
marker determines the start of the record even when the map is already
in its final state.

## Route gate, $3B

[The native entry at $01:CD9B](native-code/x3/x3-actor-3b.md) reads
eight ownership bits and $1FD8. Recipe 7 closes four cells with map
$97 when fewer than two weapons are present, all eight are present or
either bit in $30 is set. The first map cell is at ($0C68,$06C8),
independently of the marker. The next visit releases the record with
no second decision. This bypasses the ordinary enemy defeat path.

The engine uses the existing access decision for the transporter,
including explicit level variants. It preserves an accessible route
and skips redundant writes when the unavailable variant was loaded.
The native test covers the nine counts with four flag patterns,
including flags outside the mask. The managed test changes the active
variant between visits to check that the decision is final.

## Charged Triad Thunder field, $3C

[The other entry at $01:CDF5](native-code/x3/x3-actor-3c.md) arms
receiver $08 on its first visit. The target enters the weapon pass
inside the padded draw window. Only the active field in column $12
can start the countdown. Other columns use the neutral or reflection
responses from $06:E6FF. The target leaves the weapon pass once hit.

Starting on the next visit, the counter at +$34 drops from 180. Each
positive multiple of 16 requests six small bursts. The first group
arrives on visit 4 and the last on 164. Each row runs left to right
at offsets −16, 0, +16. The lower row at +8 precedes the row at −15.
Every request sends cue $23, even if the pool is full. Moving the
camera away after the hit leaves the countdown and requests running.
Visit 180 clears six maps in two rows starting at (−16,−8). The
following visit releases the record.

## Verification

Run from the repository root with a private X3 USA image configured
for the CPU tests and an X3 stage package for the map checks.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_crawfish_terrain)
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3Crawfish'
```

The native tests enter the actual routines with a prepared field
record. The managed tests cover both the response by weapon column
and the live Triad Thunder field in the weapon scan. The latter uses
both the ordinary entity list and the original slot pool. An inactive
damage byte and a separated hitbox each prevent a hit. The first
active overlap consumes the receiver once.

Charging and releasing the weapon from player input, the full
approach to both markers, map streaming during the transition,
presentation and display order still need an end-to-end run. No
recorded X3 scene in the current set covers stage $06.
