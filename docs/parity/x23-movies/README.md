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

Eight ordinary shot windows cover 1019 samples at $10D8, $1118 and $1158.
Positions and signed speeds use 1/256 pixel units, positive speed Y upward.
Each test aligns the initial origin once and compares position, speed,
phase, image and disable timer. A repeated $09CC holds the actor. Frost
frames 764-768 additionally hold the projectile during player hurt ($18).
The tests supply the observed Frost contact before 291 and drill contact
on 1343. They isolate motion from collision detection, player firing,
rendering and terrain correction. They do not establish whole-movie parity.
