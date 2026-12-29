# Doppler IV background and upward hatch

R47 / B194, X3 US. This is a stage-level regression. No movie is
registered by these checks. The report identifies no screen or frame
for a reference raster.

## Secondary plane

The shipped stage 13 checkpoint selects mode $0E, but this map has no
type 2 / $04 changes. The exporter used to omit the initial background
controller in that case. In the packaged stage the first assertion on
a live controller therefore failed with an empty set. New exports keep
the checkpoint program. For old native packages the runtime reads the
last byte of every 32-byte checkpoint record when no authored background
controller is present. A different source, a truncated record, an unknown
mode or an all-default list leaves the original path alone.

$00:E552 starts the foreground at (256,3584) and BG2 at (0,512).
$00:E0C6 and $00:E1B6 halve horizontal displacement while preserving
vertical displacement. With the checkpoint offsets, the observed scroll
is (floor(X / 2) − 128, Y − 3072) for camera changes within the tracking
limit. The 609 samples in X3DopplerBackgroundTests cover X up to 1792
and Y down to 2560. A separate CPU run retained this relationship at
all 193 steps from hatch setup through admission of the boss encounter.

The original tile maps also contain transparent strips. The occupancy
control in the research branch at 9265a286 counted 33 clear rows across
both planes at (1792,3584) for either origin. One step up at Y 3582,
the correct origin has 31 clear rows and the previous one has 32.
Keeping the original strips avoids inventing replacement tiles. The
exact reported image and a rendered comparison remain open.

## Room programs

* Object $02/05 affects BG1 tiles $11E–$12A in three transfers of 416
  bytes at six visits per page. $02/06 affects BG2 tiles $26A–$279 in
  eight transfers of 512 bytes at twelve visits per page. The visible
  transfer was submitted on the previous visit, even on exit. Only the
  quadrants using those ranges are replaced. The two owners can coexist.
  $02/00 retains its existing player-upload hold.
* The type 0 / $06 event with subtype $82 owns a stage-object record.
  Its camera admission boundary is Y 2792 when going up. This program
  has no opening patch. $01:DCC7 waits for the two inclusive descriptors,
  retains the pilot and requests a fixed camera top. $01:DDCF applies
  −192/256 before reading the camera word. Equality with the requested
  top starts the closing script. Other camera admissions remain enabled
  throughout the hold.
* The seeded CPU run from 460f12fe reaches the camera limit at visit
  65. The panel takes the branch on 66 after 64 moves. The 83 tuples
  from 66 through 148 include phase, image, remaining delay and the low
  seven animation flags. The test compares their digest through the
  last marker. $01:DFD5 restores three foreground maps and allows
  landing before input is released. There is no ordinary boss-door
  horizontal walk.

## Evidence and limits

DopplerBackgroundControls and X3DopplerBackgroundTests cover checkpoint
decoding, authored controllers and the packaged room. DopplerHatchTests
checks the collision edges, both neighbors of camera equality, the
closing script and a host without the optional image bank.
DopplerHatchStageTests starts from the packaged checkpoint, positions
the camera before the admission crossing, then seeds an incoming jump.
It exercises the live lock, transfer owner, floor patch and release.
DopplerTransferTests checks both window edges, one-visit publication,
slot ownership across reload and the tile hashes of every page while
preserving adjacent cells.

The object, foreground and background banks are generated locally by
StageEffectResources.targets with an authorized X3 source. The two
resource-specific tests report missing banks separately. No bank,
savestate, frame or screenshot accompanies these checks. The focused
room setup does not validate navigation from the start, the later boss
fight, the complete PPU composition or an uninterrupted player recording.
