# X2 cooperative graphics loading and held logic updates

The autonomous `Gap Jumps.bk2` run first diverges on display frame 2185, although
BizHawk reports no joypad lag. Read-only BSNESv115+ callbacks confirm that no
game update executes on this frame. This is separate from player physics.
The optional native cadence diagnostic supplies the held update explicitly;
the engine does not yet derive it from its own simulated loading workload.

`parity/gap-graphics-scheduler-boundaries.csv` records executed scheduler and
decompressor boundaries in two independent windows. Frame numbers identify the
input/display frame currently executing. `cycles` is the value returned by
BizHawk's `emu.totalexecutedcycles()`. Source/destination fields are diagnostic
register observations: Y temporarily becomes a back-reference source offset
inside a copy, so `source` on `display-start` is not necessarily a ROM pointer.

Both windows request graphics resource **25 decimal (`$19`)**, compressed at
`$1D:C7C9`, with `$0160` output bytes. The scheduler runs that cooperative task
at `$00:B25E`; `$00:8184` checks `09CE` between groups/tokens and yields if a
new display update has arrived. The compressed copy itself has no such check.
On completion `$00:B342` clears `00F5`, and `$00:8125` clears `09CE` before
returning to its wait loop.

| Boundary | Native observation |
| --- | --- |
| 1833, task starts | Cycle 4,641,982,264; logic counter 07 |
| 1834, next yield point | 32 bytes remain; `09CE=FF`, so task yields |
| 1834, task resumes | Logic counter advances to 08 before decompression resumes |
| 1834, completion | Cycle 4,642,294,408; `09CE=00` |
| 2184, task starts | Cycle 4,767,405,438; logic counter 66 |
| 2184, final yield point | Cycle 4,767,567,722; 10 bytes remain, `09CE=00` |
| 2185, completion | Cycle 4,767,588,902; `09CE=FF`, logic counter still 66 |
| 2185, scheduler end | Cycle 4,767,589,210; clears pending `09CE` without running game logic |
| 2186 | Next game update advances logic counter to 67 |

The final copy at 2184 crosses the display boundary and completes before another
yield check. The scheduler then discards the pending update signal. The earlier
1833 request of the same resource instead reaches another yield point after the
boundary and retains normal game updates. This comparison rules out a policy
that always stalls for this resource ID or byte length. An autonomous compatibility
policy needs task phase, execution budget and yield boundaries, independently
of the renderer/audio and the player's selected physics profile. Hardcoding a
movie frame or feeding the reference counter back into a certified run would
not reproduce that behavior.

Provenance: X2 USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`,
movie SHA-256 `7A880EF4635D2B15F8AF963DF6E2915C7D37A09B43160ED37F4E5BEC62134E4E`.
The normalized LF UTF-8 CSV SHA-256 is
`03E70EC904851F86FFA089AC38EBB9F093C03D4842803148BE37FDFB6C9150A6`.
The private emulator uses an isolated configuration and an unchanged movie copy;
callbacks only read memory/registers and observe execution. No ROM, state or
input writes are used by the measurement.
