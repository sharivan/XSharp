# Water surfaces and contact effects

The foreground map, the display controller and the player each track a different boundary.
`PlayerWaterEffects.cs` reads the live foreground after stage variants and map edits.
`WaterSurface.cs` supplies the controller reference and clipping rectangle to the
[water color pass](water-color-math.md). The renderer applies the final BG3
scroll and scanline adjustments. Only moving water also supplies a world
Y threshold to `Sprite.Underwater`. A moving display edge in X1 leaves the terrain in place.

## Stage coverage

Cell counts include all stored foreground scenes in each base level package.
They count material `$0E`, including stored alternate scenes. All coordinates
in this section are integer world pixels. Right and bottom bounds are exclusive.

| Package | Surface cells | Marker Y | Display source |
| --- | ---: | --- | --- |
| X1/01 | 394 | 416 | Type 1 `$19` at `$82:F033`. The standard world reference stays at 416. |
| X1/02 | 63 | 1360, 1456, 1472 in storage | Live foreground pools after the Homing Torpedo variant. |
| X1/11 | 8 | 768 | Foreground pool, with wet columns continuing to Y 960. |
| X2/03 | 83 | 624, 704, 880, 1424 | Type 1 `$20`, the approach drain and Bubble Crab's own controller. |
| X2/10 | 26 | 736 | Type 1 `$20` uses Y 738 at `$02:E3C4`. |
| X2/12 | 0 | — | The live Crab rematch actor supplies the moving line. |
| X3/04 | 80 | 960 | Type 2 `$08`, parameter 0. X 2496 through 4863, bottom 1536. |
| X3/11 | 80 | 512, 2096 | Parameter 1 covers [1536, 2560) at Y 2096 to 2560. Parameter 2 covers [4352, 4864) at Y 512 to 768. |

A level package must enable native controllers and include its display event to
activate the associated display. A tile still has its independent collision meaning.
`CurrentWaterSurfaceAt(x)` uses live map columns for X1/02 and X1/11. The
Homing Torpedo variant copies scenes 160–163 to 100–103 and 164–167 to 65–68.
This moves surface cells into the route at Y 688, 704 and 848. Two different
surfaces can occupy the same X column. The query chooses the one nearest the
camera center among pools intersecting the current vertical view. X1/02 and
X1/11 retain their own foreground presentation.

## Player and effect order

| Native location | Meaning in the managed update |
| --- | --- |
| X1 `$81:814B`, X2 `$08:9448`, X3 `$04:8020` | Before motion, sample integer X and Y + 8. Entering a `$0E` cell raises a single request. Repeated samples inside it stay latched. |
| Player slot `+$24` | Prior integer Y chooses entry or exit. With no saved position, the first integer velocity step supplies the direction. |
| X1 `$81:9B23`, X2 `$08:C0DF`, X3 `$04:B332` | Entry starts a 32-update counter. Decrement first. Every fourth update reserves up to three spray slots. A failed request consumes no random offsets. |
| X2 `$08:C029` | After movement, compare both player positions against the same current `$1F40` line. A player at exact equality is dry. A line moving past a stationary player produces no splash. |
| X1 `$81:9BB0`, X2 `$08:C16C`, X3 `$04:B3BF` | Clear the breath counter at `+$71` after 60 qualifying tile-water updates, including an unsuccessful allocation. |
| X1 `$81:F13D`, X2 `$01:EB94`, X3 `$01:F651` | Small effect `$0C` integrates bubble motion immediately and starts at the selector's first animation record. |

Collision flag `WATER_SURFACE` combines `WATER` with a bit also used by top
ladders, conveyors and certain spikes. The player additionally checks the actual
placement so adjacent water and ladder cells cannot impersonate a surface.
Surface and body cells both qualify for tile-water contact.

The shared `Sprites.Water` sheet supplies entry images 0–6 and exit images
0, 1, 13, 14, 15, 5, 6. Successful splash allocation requests sound `$2E`
in X1 or `$14` in X2 and X3. Selector 2 rises by 512/256 pixel per update.
Selectors 3 and `$83` begin four five-tick records later in the shared
bubble sequence and rise by 320/256 and 192/256 respectively. The X1 probe
tests the post-motion Y minus three pixels and the tide offset.

## X1 tide and follower

The [BG3 controller](../parity/native-code/x1/x1-event-10.md) reads the
first pair at `$86:E47F` and initializes `$1F2D` to zero with a delay of 48.
The branch at `$82:FCE4` skips both the countdown and the table advance.
The ordinary reference stays at world Y 416 as the player clock advances.

The scroll calculation subtracts the word beginning at `$1F2D` and 176
from camera Y, then clamps the signed 16-bit result to 0 through 256.
The adjacent byte at `$1F2E` belongs to a transient camera pointer that
`$80:D57F` clears after use. A movie import retains just the live low byte.
`$81:F16F` reads that byte for the splash's display offset and `$81:F1A1`
masks to the same byte for the bubble probe. The splash keeps its integer
world Y and fraction.

Amenhopper reads the current displacement at `$82:ABB3`, `$82:AC1E` and
`$82:AD88`. Its detached splash follows the same displacement, even when
the parent is gone. An explicit offset is used only without the stage
controller. Zero is a valid live displacement.

Type 1 `$18` at `$82:EF0D` follows the player in the initial route of X1/01 and
X1/02. `$82:EF35` aligns the player's Y + 8 to a 16-pixel row. Action history
advances even when the material hides the follower. An unchanged eligible
moving action on a four-tick boundary requests a selector `$83` bubble at
the aligned row plus 16. `$82:F017` draws one random horizontal offset in
[−8, 7] only after obtaining a child slot.

The group `$2B` directory at `$AF:B8A5` points to the moving sequence
at `$AF:B8DC`, idle at `$AF:B8F0` and the transition at `$AF:B8FE`.
The repository's `GulpferBubble` sheet supplies only images 0–11.
The follower needs images 12–22. A read-only comparison checked flipped
8-by-8 silhouettes and indexed color groups across local sprite images and
packaged tile sets. The first bubble tiles matched. Several required wake
tiles had no matching silhouette. No substitute artwork is drawn. The actor
still runs its slot, action clock and bubble requests. It can submit the
specified poses if a complete 23-frame group is already registered.

## X2 water references and drain

`$02:E3CA` and `$02:E413` seed the display reference at 626 or 1504 for the
last checkpoint. At player Y 1024 or greater, three X thresholds at
`$06:EAD9` (384, 1568, 2528) select the values at `$06:EADF` (626, 882,
1426, 706). Returning above the threshold retains the last value.

Type 1 `$20` starts on camera admission. The same controller survives an
ordinary change of checkpoint. A direct start at checkpoint 3 of X2/03
selects 1504. Entering the same room after the approach can retain 706.
Door travel holds the submitted scroll. In X2/10 the fixed marker at the
entrance sets 738, then `$02:E3C9` returns without writing the scroll on
that first visit. At camera Y 514 the next submitted VOFS of −224 first
reaches the edge on the bottom line of a 224-line display.

The rematch in X2/12 uses the Crab object set 4. The exported stage
currently starts in set 0. `X2WaterArenaTests` checks the two arenas with
an allocated actor and explicit resource sets. In both arenas the floor
contains no water cells. Motion of the boss's own line supplies contact
and the display height independently of the static terrain.

With set 0, the packaged rematch requires both the live water actor and
its published surface on the exact camera page (256, 1024). An empty
page, a dormant placement and a retired boss leave the room dry.

At `$08:9445`, X2 calls `$08:C00B` before dispatching player control.
The unsigned comparison at `$08:C01D` preserves the previous gravity on
exact equality. Greater integer Y selects 32 subpixels per update squared,
smaller Y selects 64. Contact at equality is dry in both directions.
The moving-line override applies to X2 physics in an X2 level. Static
water still uses the configured profile, including the common value 33.
The contact and gravity assertions in `X2WaterArenaTests` use consecutive
visits at equality from both sides.

[The approach event](../parity/native-code/x2/x2-pool-f59a-10.md) uses
family 0 `$10`, record 117 in X2/03 at (3104, 1384). `$2A:F544` saves
the requested maximum camera X. Admission requires player X below the
marker. At X 3105 the controller requests both scroll limits at 2976,
publishes the camera top as `$1F40`, and holds the player. Subsequent
updates increase Y by one until the original top plus 224. Only the
maximum scroll limit is restored. The stepped shake uses 240 camera
updates, amplitude two and period two, including the activation update.
The last line remains available until the encounter takes ownership.

The two [passage shutters](../parity/native-code/x2/x2-pool-f59a-0f.md)
and the drain all use the camera column scanner and, when enabled, the
same 16 stage slots at `$1518`. The expanded rectangle at `$00:D813`
decides retirement. Using it to start the drain during a lower approach
saved the previous room's right boundary (3072). Restoring that maximum
after setting a minimum of 2976 left only 96 pixels for a 256-pixel view.
The entering column instead sees the destination request. The drain
releases its record on the visit after the last water write.

Records 113 and 125 each check an inclusive 8 by 20 half-extent at
X minus 16, open from the bottom, then wait for X plus 80 and close
from the top. Each pass writes at 2, 10 and 18 visits after the contact.
Map 10 clears the solid map 3. `test_x2_crab_shutters.py` checks both
packaged placements and the original writes. `X2CrabShutterTests` checks
edge and near-miss contacts. `X2CrabDrainCameraTests` exercises upper and
lower approaches, both camera policies, ownership, release and forward
movement. The actual controller sequence still needs a Windows replay.

The managed hold uses the existing encounter ownership API. Leaving the
expanded retirement rectangle or disabling the controller during a custom
warp releases its own hold to prevent a stranded player. Native uninterrupted
descent and the documented managed cancellation path are distinct cases.

[The X-Hunter event](x2-hunter-water.md) in X2/03 is a separate type 1
`$36` placement. Its waterline and camera comparisons have a test-only
reference model. The roaming encounter owns the eventual room release
and remains outside the gameplay host.

The Speed Burner launch path enters `$02:B018` with the player's tile latch
from before movement. Later projectile visits enter `$02:B01D` and use the
shot's position. Only the water comparison masks to six bits (`$02:B023`).
The floor check 24 pixels down compares the whole byte at `$02:AF8A`.
The charged aura samples the player at creation and the moving line as
well on subsequent visits. The player collider is a managed approximation
of the vertical terrain probes that produce the original latch.

Jelly Seeker requests one `0C/03` bubble on destruction at `$2A:C734`.
The request reserves the short effect slot before copying integer X and Y.
The effect performs its own material check. Retirement outside the room
does not request a bubble.

## X3 window release

[The X3 controller](../parity/native-code/x3/x3-event-07.md) reads four
words per row at `$06:DFF3` in the order inclusive right, left, inclusive
bottom, initial top. Stage 04 suppresses the window at scroll X 4096 or
greater and player Y below 704. The door-side threshold at `$39:B7F3`
is scroll X 4608. Setup seeds Y 1280 without rebuilding. The following
254 updates use Y 1281–1534. Update 255 releases the gate and the next
visit is idle. The managed display observes the
[existing door hold](native-boss-doors.md) without controlling the door
or player release. The [screen window](water-color-math.md#what-reaches-the-screen-in-x3)
arrives one update after submission. Contact tests read the current
controller instead.

Event family 2, ID 8 selects the display row. The marker claims bit 0 of
`$1F53` at `$39:B6F5`. `$39:BA84` suspends its effect in the upper passage.
`$39:B85D` releases it. The managed loader retains marker order, column
and Y from the level's event stream. Admission checks ten camera columns,
including the initial view after a checkpoint load. Retention follows
`$39:BA15`, `$39:BA3F` and `$02:D58A`. Contention for the 16 native
event slots remains unmodeled.

Drawing and contact can disagree. The displayed row comes from `$39:B7D1`.
The `$02:DF16` service reads the enable bit and the stage/scroll comparison.
During the stage 04 drain this service continues to return 960 until release.
On stage 11 at camera X 4095 the second display can start at 512 while
the comparison still returns 2096. At X 4096 it returns 512. These two
heights are tested independently for the display and for consumers including
Frost Shield, Acid Burst, Mine Tortoise and ride armor projectiles.

Frog samples integer Y minus 16 at `$03:A7BF`. At `$03:98A7` a renewal
requires positive vertical speed at entry. The visit that first moves down
from zero leaves the 16-visit renewal interval intact. Dash edges on visits
29 through 44 can renew the first stroke. Each renewal resets the interval
and spends one of five remaining strokes. The first falling dispatch restores
dry gravity after leaving the water. `X3FrogSwimTests` replays the motion
fixture and checks ceiling and floor precedence separately.

## Verification scope

`PlayerWaterContactTests`, `PlayerWaterEffectTests`, `PlayerWaterMapTests`
and `PlayerWaterDrainTests` share test fixtures. Filter by test method names
containing `PlayerWater`. `WaterGraphicsSourceTests` additionally compares
the atlas, scripts and controller data against the three local references
when `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` are set.
These checks exercise package geometry, simulation and reference data.
They do not establish frame-for-frame parity along an entire stage route.
