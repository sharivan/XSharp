# Fatal error reports

The Demo and LevelSandbox install FatalErrorReports before creating a
window. Other hosts can call FatalErrorReports.Install() once and call
Capture(exception) for fatal exceptions they handle themselves. Capture
returns the local log path or null if writing fails. Ordinary handled
gameplay warnings stay on the existing console path.

Reports go to `%LOCALAPPDATA%\XSharp\Crashes`. Each file identifies the
host, UTC timestamp, process and a unique ID. The log includes the exception
chain, stack trace, HRESULT, runtime, build, and, when available, renderer,
game, level, checkpoint, simulation frame and player position and velocity.
Failures during entity removal also record the entity type, slot, lifecycle
flags and forced removal flag. For sprites, the report includes the render
layer and priority, plus the layer count and actual list index when available.
These values reflect the instant of failure, possibly after partial cleanup.
The desktop exception filter runs before engine teardown. Release exits
with status 1. Debug passes the exception on to the debugger. Launches
from the editor retain their separate diagnostic file.

Set `XSHARP_CRASH_DUMP=1` before launch for a matching Windows DbgHelp
MiniDumpNormal snapshot. This is a stack and module snapshot taken while
reporting the error. It does not include the full managed heap or an
original native exception record. Keep the matching executable and PDBs.
Open the .dmp in Visual Studio and use the log for the original exception.
Reports remain local and may contain paths and private process data.
Remove old reports when they are no longer useful.

Reporting is best effort. Forced termination, stack overflow, runtime
corruption, native crashes, insufficient memory or disk failure can
prevent it. A debugger stopping at first chance precedes the fatal filter.

After building both desktop hosts in Release, run
`python tools/test_fatal_reports.py` on Windows to exercise missing
content directories, the editor diagnostic path and the opt-in snapshot.
The test removes only its own reports after successful verification.
