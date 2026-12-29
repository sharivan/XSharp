# Crash and load checks

The six crash reports came from two builds. The four named X2
occurrences and their recoverable boundaries are described in
[the X2 recovery notes](x2-sandbox-recovery.md). The other two have
separate causes.

* A18. During the player weapon pass the intro armor could take
  lethal damage and release its passenger. The same visit then tried
  to use the missing combat controller. The original at `$83:CFCB`
  restores 48 HP. The hit impulse uses at most the remaining HP.
  The host now restores health before ordinary destruction and ends
  the visit if an event handler explicitly removes the actor. Nine of
  22 checks failed on the original host. All 22 passed after the fix,
  including the carrier, flash, rescue and explicit-removal controls.
* B172. Ordinary allocation tracked aircraft owners even when the
  slot address was zero. Death skipped the release in that case.
  The carrier could reuse the same entity index while the old owner
  was still registered. The new release test checks the actor role.
  The ordinary packaged intro reproduced the failure before the change.
  All 18 intro controls passed afterwards, including both allocation
  modes through player control. The ordinary camera ended at
  (2560, 1024) with the player at (2656.5, 1199).

The level selector used to show only the reflection wrapper and did
not publish the exception. A failing selection now shows the inner
exception type and message. **Details** includes the selected game,
stage, checkpoint, variant and stack. If the previous level cannot be
restored, both exceptions survive. The console and local log receive
the error while the modal window is still open. The default log folder
is `%LOCALAPPDATA%\XSharp\Logs`. Keep these logs private.

The dialog handler was exercised with a wrapped error before and after
the change. It now shows the underlying data error, emits one console
entry and one log entry and permits a retry. The four local logging
tests passed and the WinForms selector and smoke test compiled against
the Windows references. The actual Windows dialog and graphics driver
have not run here.

The silent package host loaded X3 stages 00–13, including Gravity
Beetle checkpoint 1 and the nominal checkpoint 0 on the others.
It also went from the default Doppler II route to Vile alive and
back. This exercises the catalog, loading and initial logical updates
with memory textures. It does not rule out a failure specific to the
Windows host, the local asset set or a longer session. B173, B176,
B177, B178, B181, B182, B183 and B189 remain open pending a matching
underlying failure.

For B174, all seven Blizzard Buffalo placements for ID `$23` were
checked against the module. Rows 81, 82, 83, 85 and 88 carry subtype
2 and start on foot. Rows 84 and 91 carry zero and mount the vehicle.
All five foot rows failed before the subtype registration. The seven
rows passed after the correction. An ejection still comes from vehicle
destruction. The precise row shown by the user is unknown.
