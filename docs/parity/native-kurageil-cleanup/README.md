# X3 Volt Kurageil · closing the selected port

The [CPU experiment](../native-kurageil-ports/README.md) runs the actor and
the relocated interrupt reader. The [.NET test](../../../tools/parity/native_kurageil_cleanup.py)
calls the production `VoltKurageilControl` with the same target offsets.
[The display experiment](../native-kurageil-display/README.md) checks one
controlled hit and one VRAM intervention in the original game.

| Role | Open | Words changed | Controller shot at + | Normal close + CPU / controller | Normal ID | Defeat ID | Native words left after later hit |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 0 | 19 | 67 | 294 / 294 | 5 | 5 | 0 |
| 2 | 1 | 19 | 67 | 294 / 294 | 6 | 6 | 0 |
| 3 | 4 | 30 | 47 | 319 / 319 | 9 | 9 | 0 |
| 4 | 2 | 30 | 73 | 160 / 160 | 7 | 7 | 0 |
| 5 | 3 | 30 | 73 | 160 / 160 | 8 | 6 | 30 |

## Compared inputs

- Both tests keep X at chamber coordinates (256,431) until choice,
  then supply a fixed offset from the boss. The managed controller
  starts in Approach, fills on 64, activates on 66 and selects on 96.
  The CPU walk includes initialization of the five children. Its
  corresponding visits are 66, 68 and 98. Compare relative to the
  choice. This is a difference in fixture starting points.
- `BackgroundPages` gets a full 2,048-byte idle page from stream C1 and
  the original directory with its ten lists. SHA-256 of the idle and
  selected open pages matches the CPU projection in every trial.
  All five ordinary closures reach idle. Both lower ports receive an
  explicit return on +160. The shot field is the first controller
  request and excludes the subsequent life of a projectile.
- For the three interrupted cases, the CPU receives a lethal pellet
  on selection, on +1 or on +2. The controller receives `Defeat()`
  just after `Advance` at the matched relative point. No collision
  routine or framebuffer is executed in that test. The controller
  clears its selected role. The fixture models the wrapper's animation
  choice from `VoltKurageil.OnDying` as page zero. The fields `before`
  and `after` track that supplied page policy. The two source files
  have separate receipts in [comparison.json](comparison.json).
- On the selection visit the CPU skips opening, so the final page
  agrees even if the controller has returned an opening selector.
  For a later hit on role 5, selector 6 targets the upper-right port.
  Its six runs leave the already open lower-right page unchanged.
  The only differences in final page content occur on role 5 at +1
  and +2. Retain an explicit check for a published opening before
  using this finding in the engine.

## Regeneration

[Managed samples](managed.csv) contain the case label, then
`record, full, active, choice, role, patch, changed, shot, waiting, stop, close, before, after, selected, phase, timer, fighting, bodyX`, then 32 decimal digest bytes for
the idle page and 32 for the opening page. Each word is serialized
little-endian. A missing controller event uses -1. The final X is
chamber-relative. The native selector and relative times appear in
the JSON outcomes.

Regenerate the CPU report first. Run `tools/parity/native_kurageil_cleanup.py`
to check the archived comparison. Add `--compare-managed` to take fresh
measurements with .NET and the pinned private X3 image. Use `--write` only
with a fresh comparison, after reviewing the wrapper if its inputs changed.
