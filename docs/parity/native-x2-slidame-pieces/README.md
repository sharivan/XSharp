# B37 Slidame submissions in the opening and closing shaft

The [earlier movement check](../native-x2-slidame-closure/README.md)
covers the Intro and two lower placements in Counter Hunter I.
The [exit check](../native-slidame-exit/README.md) follows all five
events. The field visibility bit feeds a coarse range check for
contact. This control follows all five events through the drawing
queues, assembly lookup and component clipping.

## Original CPU and command processor

The [X2 USA probe](../../../tools/parity/test_x2_slidame_submissions.py)
uses the approved revision
`637079014421563283CDED6AEAA0604597B2E33C`. It starts enemy $04 from
the [placement list](../native-placements/x2.md). The camera X origin
is 128 pixels left of the marker. The player coordinate stays 73
pixels left of that marker at its original Y. The player controller
is outside this probe. These are controlled top and lower views,
independent of the player's path through the shaft.

| Stage | Event | Layout | Marker | Anchor Y | Arrival | Release | First field motion |
|---|---:|---:|---|---:|---:|---:|---:|
| 00 | 56 | 0 | 6528, 688 | 410 | 105 | 179 | 180 |
| 09 | 55 | 1 | 1408, 3744 | 3338 | 154 | 228 | 229 |
| 09 | 40 | 2 | 896, 2928 | 2466 | 175 | 249 | 250 |
| 09 | 21 | 3 | 640, 1904 | 1442 | 175 | 249 | 250 |
| 09 | 82 | 4 | 1920, 816 | 258 | 212 | 286 | 287 |

Visits count from activation at zero. The first view follows the
nominal rise of 672/256 pixels per visit, with the top 64 pixels
above the moving focus. The focus stops at the anchor. At +75, +113, +201 and +202
the test also forks the same pre-visit state with the top 64, 208
and 320 pixels below the anchor. Event 21 has additional forks
at +169 and +170. Event 82 has another camera 448 pixels below
the anchor. The lower views let the test reach
the joins that cannot be visible in the top 224 pixels of the shaft.

The [object load sets](../native-object-programs/README.md) supply
tile bases and palette attributes through the original metadata
and color routines. The test reuses their worker-completion and
queue-drainage boundaries. Only the metadata enters the actor probe.
For each chosen set these are the actual load bindings. The last two
columns give the sprite graphics group, low tile base and OBJ palette.

| Stage / event | Resource selector | Body, devices, joints | Fronts |
|---|---|---|---|
| 00 / 56 | $06 | $02, $90, 5 | $04, $C0, 6 |
| 09 / 55 | $02 | $02, $80, 6 | $95, $C0, 7 |
| 09 / 40 | $03 | $02, $80, 6 | $95, $C0, 7 |
| 09 / 21 | $04 | $02, $80, 6 | $95, $C0, 7 |
| 09 / 82 | $08 | $02, $00, 4 | $95, $40, 5 |

For each encounter $01:FD64 sees the forward side of one nearby
splitter. Events 50, 54, 39, 19 and 81 request the low nibbles of
$56, $32, $43, $54 and $98 at the player positions above. Each writes $1F18 and posts
the $AD38 task. The controlled dispatch starts with the opposite
selector active. This is a local crossing check. A different approach
could already have a different set loaded. The probe compares all 16 words of each row
against $05:B1A0 for the head and $05:B1E0 or $05:C640 for the fronts.

The [existing actor and small-slot passes](../native-slidame-exit/README.md)
reach the two devices and the telescoping joints. $00:D25A then
packs the six queues before $00:D29D. The standard HUD consumes 16
entries. For every remaining submission the test checks the actor,
world position, attribute, tile base, orientation and both steps of
the [assembly pointer lookup](../native-sprite-assemblies/README.md).
The bounded [HG51B command](../native-cx4-programs/README.md)
visits each part. It accepts top positions from −15 through 223
at 00:84–86. The check compares the position bytes, tile and
attribute at each committed entry, plus the cursor advance at
00:BA. Ordering is the order of submission to this command.
There is no NMI, PPU evaluation, scanline limit or final raster.

| Event | Top visits | Lower snapshots | Submissions | Bounds touching screen | Parts attempted | Parts committed | Peak after HUD |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 56 | 321 | 12 | 4,050 | 4,050 | 13,688 | 12,642 | 68 |
| 55 | 370 | 12 | 4,205 | 4,189 | 12,809 | 12,415 | 60 |
| 40 | 391 | 12 | 4,292 | 4,268 | 13,227 | 12,769 | 61 |
| 21 | 391 | 18 | 4,602 | 4,590 | 14,611 | 12,937 | 61 |
| 82 | 428 | 16 | 4,564 | 4,536 | 15,032 | 13,414 | 61 |
| Total | 1,901 | 70 | 21,713 | 21,633 | 69,367 | 64,177 | 68 |

The top series runs through 215 visits after arrival. All 1,901
top views include the central body, which uses ten parts in a 32 by
24 envelope. Its poses cycle through 8 to 13. The body moves down
one pixel on odd poses. The independently submitted rotor uses poses
0 to 5, with widths 32, 24, 12, 8, 12 and 24. Its bounds extend six
or seven pixels into the body. The 38-pixel mount is present before
arrival and again from +209. At +1 two side devices and two first
joints appear. By +33 there are nine joints on each side. At +74
there are 22 submissions. At +75 the first three events add four
front submissions in the top view. Events 21 and 82 add six and
five, respectively. The lower snapshots contain the remaining
front bands. All 80 submissions with bounds entirely outside the
screen are fronts in the lower views of stage 09.

## Shaft joins

Every front is one 16-pixel column built from four, eight or nine
16 by 16 parts. These bounds are relative to the anchor, with the
bottom excluded. Poses are listed in order from the upper band.
The last column gives the horizontal displacement of the center of
each passage from the marker, ignoring half-pixel rounding.

| Event | Y bands | Left poses | Right poses | X displacement |
|---:|---|---|---|---|
| 56 | −59..85, 69..213, 213..357 | 0, 1, 2 | 0, 1, 2 | 0, 0, 0 |
| 55 | −11..53, 53..181, 181..309, 309..437 | 0, 1, 2, 9 | 0, 1, 2, 9 | 0, 0, 0, 0 |
| 40 | −3..61, 61..189, 189..317, 317..381, 381..509 | 0, 1, 1, 4, 5 | 0, 6, 2, 7, 8 | 0, 0, 16, 16, 0 |
| 21 | −3..61, 61..125, 125..253, 253..381, 381..509 | 0, 0, 3, 3, 9 | 0, 0, 3, 3, 9 | 0, 0, 0, 0, 0 |
| 82 | −3..61, 61..125, 125..253, 253..317, 317..445, 445..509 | 6, 6, 10, 11, 12, 13 | 0, 14, 1, 15, 5, 15 | 0, −16, −32, −32, −16, 0 |

The first two Intro bands share 16 pixels vertically. Their columns
are adjacent in X. The stage 09 bands meet end to end in Y. Event
82 has five fronts on the left and six on the right. The first
left pose 6 spans both right poses 0 and 14. It appears twice in
the table only to align the edges at the same heights.

Joining the camera views at each age gives inner edge separations in
pixels, in the same order. They describe moving sprite bounds. The
earlier movement check tests foreground writes and controller contact
independently.

| Event | +75 | +113 | +201 | +202 |
|---:|---|---|---|---|
| 56 | 159, 127, 127 | 121, 89, 89 | 33, 1, 2 | 32, 0, 2 |
| 55 | 159, 127, 127, 127 | 121, 89, 89, 89 | 33, 1, 2, 2 | 32, 0, 2, 2 |
| 40 | 159, 127, 127, 127, 127 | 121, 89, 89, 89, 89 | 33, 1, 2, 2, 2 | 32, 0, 1, 2, 2 |
| 21 | 159, 95, 95, 95, 95 | 121, 57, 57, 57, 57 | 64, 0, 2, 2, 2 | 64, 0, 2, 2, 2 |
| 82 | 159, 127, 127, 127, 127, 127 | 121, 89, 89, 89, 89, 89 | 33, 1, 1, 2, 2, 2 | 32, 0, 0, 1, 1, 1 |

Event 21 closes earlier. Its gaps change from 65, 1, 2, 2, 2 at +169
to 64, 0, 2, 2, 2 at +170 and stay there at +201 and +202. The
difference between the upper opening and the ledge below is also
larger than at the two lower placements. An apparent one- or
two-pixel separation of the moving bounds can coincide with solid
foreground. It cannot establish an exposed pixel or an escape path.

## Reproduction

With `XSHARP_TEST_ROM_X2` pointing to the local approved image, run
the quick splitter and initial command checks, then the optional
complete replay.

```sh
python tools/parity/test_x2_slidame_submissions.py
python tools/parity/test_x2_slidame_submissions.py --replay
```

The replay checks ordered numeric receipts, counts, poses, component
positions and the joins above. It writes no image, tile, palette
or OAM data. The screen composition, actual player trajectory and
platform renderer still need independent checks.
