# Volt Catfish projectile $27

Static review of the supplied X3 image, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
The body allocates children at `$13:F117..F1F8`. Each successful slot gets its own
`+$3A` index, integer position, receiver $16 and owner. The constructor models
`$08:AE7B` and the six entries at `$08:AE88`. It selects a script without advancing
it. Group $AF uses the two-tick pose records at `$3F:BB4B`.

| Form | Script | Contact damage | Centered half-extents | Dispatch |
| --- | --- | --- | --- | --- |
| $00 single | 0 | 2 | 6 × 6 | $08:AFFF |
| $02 first volley | 1 → 2 | 2 | 6 × 6 | $08:B030 |
| $04 second volley | 3 | 2 | 6 × 6 | $08:B0B6 |
| $06 finisher | 4 → 5 | 6 | 6 × 24 | $08:B0D0 |
| $08 pulse | 11 | 2 | 6 × 6 | $08:B149 |
| $0A charge pair | 8 → 9 | 4 | 6 × 24 | $08:B104 |

- `$06:EFF7..F026` supplies combat boxes, the small terrain descriptor and spawn
  offsets. Single and volley shots move three pixels forward. The single starts
  16 pixels below the owner, changes to vertical-only motion on a wall, then
  retires at the ceiling. Volleys start 24 pixels above the owner. Vertical
  speed levels on floor contact or after 40 free updates.
- Side contact reports First for both waves. The second wave reports Second
  on its next dispatch. The first waits for the parent's pull, reverses stored
  X speed, then counts down ten complete updates before moving. The low-byte
  helper at `$08:B170` corrects Y by one when separated by at least four pixels.
  Horizontal separation below eight alone reports Finish. The two finishing
  columns wait for bit 6 of parent script 12, then rise three pixels per update.
- `$08:AF4A` uses the first draw's low three bits for the signed velocity bytes
  at `$06:F027`, then consumes X and Y fractional bytes. Gravity subtracts $40
  from the original upward velocity before movement. The inner pulse collision,
  visibility and animation pass precedes the common tail at `$08:AFE6`.
- Attached columns follow parent X ±40 and Y. They change script on the last
  record of script 8, have 32 independent HP and check weapons before updating
  visibility. The host supplies accepted damage and player contact handling.
  Defeat cancels every form. Stagger exempts the single. Returning a signal and
  releasing a slot are separate updates.

`X3VoltCatfishProjectileControlTests` covers synthetic flat terrain, movement,
markers, signals, return-delay restoration, pulse draws and charge damage.
The controller assumes cleared fractional bytes at allocation and uncongested
visibility queues. It omits the stagger cleanup effect at `$04:D6E0`. Sprite
priority, slot reuse, actual weapon routing and original-game frame parity
require separate integration evidence.
