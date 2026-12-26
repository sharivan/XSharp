# X3 Frog swim renewal and surface crossing

[CPU branches](../native-code/x3/x3-shared-039815.md) ·
[Vehicle controller](../../../XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs) ·
[Input decision](../../../XSharp/Engine/Entities/Objects/X3RideArmorMotion.cs) ·
[Pulse table](renewals.csv)

Second Dash edges on independent deep-water visits 27 through 46 give
**2 different renewal decisions**. The two no-input
continuations measure how the same first stroke ends.

- CPU accepts visits 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44.
- Managed code accepts visits 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43.
- Different decisions occur at visits 28, 44.

| Origin | First dry CPU / C# | First fall CPU / C# | First differing Y | First differing window while swimming | First differing gravity while swimming |
| --- | --- | --- | ---: | ---: | ---: |
| (384,1759) | — / — | 46 / 45 | 45 | 28 | — |
| (6080,991) | 8 / 8 | 29 / 18 | 8 | — | 8 |

## What the traces distinguish

With the original foreground and a right-facing pilot, the first Dash
sets a velocity of 376 right and 832 up. Visit 27 finishes with zero
vertical velocity. At `$03:98A7`, BPL includes zero. The CPU first moves
down on visit 28 without spending the window. Only the next visit can
consume it. An edge with one tick left still reaches `$03:98C1`, restores
16 ticks and consumes one of five renewals. This visit skips integration.
With no edge, a tick starting at zero clears the budget. Falling is
selected on the following visit.

The surface run separately tests the acceleration in `$0CE6`. The first
dry result at `$0D14` happens on visit 8 with both bodies at the same
pre-movement position. The CPU continues the stroke with acceleration
32 through the fall decision on 29, then stores 64 on 30. Check the
velocity increment as well as the reported property. The managed
`VehicleGravity` is a candidate value after the physics call. A falling
state may reassign the timer for another purpose. Window and gravity
comparisons in the table therefore require both actions to remain 36.

## Scope and reproduction

- Native setup uses stage 4, `$1F53=1`, camera (X−128,Y−160) and 22
  boarding visits. Visit 1 is the first occupied idle dispatch. The
  managed setup supplies the matching pose, rider, support and type,
  calls the actual rider input, think and physics methods, and removes
  support on visit 2. It uses synthetic sprites and a level stub.
  Neither path simulates the complete stage scheduler or the renderer.
- [CPU](native.csv) and [managed](managed.csv) rows start with the case
  name, then `visit action x y vx vy gravity wet strokes window renewed`.
  Coordinates and velocities use 1/256 pixel units with Y positive down.
  Swimming maps to 36 and falling to 24. CPU renewal records entry to
  the impulse. Managed renewal requires an edge, one fewer stroke, 16
  ticks and upward velocity. Every pulse repeats the no-pulse history
  up to the preceding visit on its own side.
- Run `python -B tools/parity/native_frog_swim.py` with the X3 image
  configured. Add `--compare-managed` for a new .NET run and `--write`
  to accept that result. This comparison covers the X3 Frog only.
