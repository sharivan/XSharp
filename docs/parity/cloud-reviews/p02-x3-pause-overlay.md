# P02. X3 pause overlays on gameplay palette records

During the US pause return, $00:CD7C and $00:CE33 use up to six
of the seven saved small effects for the equipment menu. A latched
+$01 of one marks a menu part. Its +$0B selects that part while
+$0A can still identify the original gameplay palette. $00:CB54
copies the saved page back before the first ordinary dispatch.

The initial Frost Shield observations exposed the first mismatch.
$1818 held the armor selector 4 at (208, 49), while the managed
owner reported its stage program $36 at (384, 2688). The neighbor
at $1838 retained selector $35 with the latch clear.

On a supported pause return, the native slot owner borrows the
menu position and selector while its stage sequence is suspended.
The importer checks both the active record and the saved owner.
The comparator checks the latch, the selected part and its position.
A stale stage owner still fails the latch check. On the third task
the saved programs resume with ten and three ticks remaining.

Use `test_x3_frost_pause_effects` for the saved page and the 65816
copy, `test_movie_scene_actors_x3` for the two meanings of +$0B,
and `X3PauseEffectImportTests` for independent playback. The
synthetic `X3MoviePaletteKeepsItsProgram` test also moves a borrowed
record twice and verifies the suspended clock. This scope covers
the logical owner and position. The menu artwork remains unverified.
