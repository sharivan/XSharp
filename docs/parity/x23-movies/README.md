# X2 and X3 movie checks

Eleven user-recorded BSNESv115+ savestate movies captured with BizHawk 2.11.
The manifest identifies the recordings and the reference stream. Frame 0 is
the initial state. Each following frame is sampled after one input. Keep
movies, savestates and full 8192-byte low-WRAM snapshots outside Git.

From the repository root, use a private output directory and repeat the
capture for each basename in MOVIES. For Moth use XSHARP_TEST_ROM_X2 and
omit --x3. For Catfish and both weapons use X3. The stage byte moves from
$1FAD to $1FAE. X2 instruction probes do not apply to X3.

~~~powershell
$root = "$env:TEMP/xsharp-x23-dec13"
$name = "Frost Shield"
python tools/parity/capture_bizhawk_movie.py --movie "C:/Program Files/BizHawk/Movies/$name.bk2" --rom "$env:XSHARP_TEST_ROM_X3" --bizhawk "C:/Program Files/BizHawk/EmuHawk.exe" --output "$root/$name" --scene-memory --timeout 600 --x3
python tools/parity/extract_x23_movie_checks.py $root docs/parity/x23-movies
dotnet test XSharp.Tests --filter FullyQualifiedName~X3MovieProjectileTests
~~~

Ten ordinary shot windows cover 1462 samples at $10D8, $1118 and $1158.
Positions and signed speeds use 1/256 pixel units, positive speed Y upward.
Each test aligns the initial origin once and compares position, speed,
phase, image and disable timer. A repeated $09CC holds the actor. Frost
frames 764-768 additionally hold the projectile during player hurt ($18).
The tests supply the observed Frost contact before 291 and twelve drill
responses across three overlapping shots. Camera coordinates are from
the preceding frame at $1E5D/$1E60. Tornado Fang checks the draw flag
and logical retirement in addition to motion. The detached ice test uses
the separate frost-trail.csv with recorded floor and ceiling contacts.
These isolate movement and presentation state from collision detection,
player firing and rendering. They do not establish whole-movie parity.

## Neon Jump launch

Run the MovieNeonLaunchMatchesMothAndCatfish tests against neons.csv.
Each four-frame window includes the preceding dash, activation and two
subsequent inputs. The test sets up the dash axis and stored charge, aligns
position and velocity once, then compares both vectors after each input.
It does not test entry into the dash or the rest of the level.

| Movie | Release ($4E) | Press ($50) |
| --- | --- | --- |
| Moth Stage (begin with neons) | 428 | 474 |
| Catfish Stage (neons to heart tank) | 380 | 535 |
| Catfish Stage (climbing to body armor) | | 205, 832 |

From horizontal ($54) and vertical ($68) air dash, both actions set upward
speed to 1363 without moving. Release applies gravity and moves by 1299 on
the next tick. Press retains the position and speed through $50/02 for
one more tick before moving. $09CC advances throughout. In particular,
frame 206 keeps VX=-885 with left released, then frame 207 applies right
input at VX=376. This concerns the dash-to-air transition only.
