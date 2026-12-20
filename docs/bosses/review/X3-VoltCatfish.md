# X3 Volt Catfish body

Event `$58` on the supplied X3 USA revision
`B226F7EC59283B05C1E276E2F433893F45027CAC` dispatches at `$13:EA67`.
The initializer record selects assembly `$AE`, graphics `$CD`, HP 32 and
receiver `$16`. The body overwrites HP with zero, sets contact damage to
two and samples facing before writing the camera-relative position.

See [the integrated stage encounter](volt-catfish/README.md) for the live host and remaining work.

## Control evidence

- `$13:EAA5..EBEB` checks the room and transition gates. The drop advances
  three pixels before testing the camera-relative threshold. Only integer Y
  greater than camera top + 152 reaches the terrain helper. The landing
  counter must already be zero before the intro starts. After the intro
  marker, each second update adds a point. One more two-tick interval after
  the 32nd point transfers directly to the jump.
- `$13:EC9A..ED8F` waits for signed timer underflow on subsequent decisions.
  Player state `$74` restarts the wait. HP below 16 selects the center jump.
  The ordinary jump applies gravity before the first displacement without
  checking terrain. Later updates prioritize floor over side contact. The
  first landing rebounds at three pixels per tick upward. The second selects
  the landing script, then the low bit from `$04:BE35` selects an attack.
- `$13:ED90..EEBE` handles a single shot or a volley facing into the room.
  The volley requires three separate child acknowledgements. During the pull
  the body requests a one-pixel change in the player's low X byte when the
  low two movement flags permit it. The controller only reports the delta.
- `$13:EEBF..F055` uses five subpixels per pixel of horizontal distance to
  camera left + 128. The first vertical step occurs on the windup marker.
  The falling pose checks stored speed before acceleration. Receiver
  `$0D` begins after the landing delay. Each of eight groups requests pulses
  at 32, 16 and 0 remaining, then takes a separate boundary update. The dash
  integrates only X. Side contact restores damage two and receiver `$16`.
- `$13:EBEC..EC8D`, `$13:F056..F0A0` and `$02:DF64` order body logic,
  resolved damage and recovery. The adapter supplies accepted damage or
  deflection and identifies weakness projectiles `$0E` and `$17`. A deflected
  weakness subtracts two HP. Defeat ends at the transfer to the shared
  defeat routine.

## Markers and requests

The timing review used `$04:B967`, `$04:B94A` and the assembly's control
table at `$3F:BA24`. Selection counts as the first advance. The following
ages are tested before the update's final advance. Only markers read by
body logic are represented.

| Selector | Release age | Terminal age |
| --- | --- | --- |
| 2 | | 20 |
| 3 | | 6 |
| 4, 7 | | 8 |
| 8 | 8 | 12 |
| 9 | 8 | 14 |
| 12 | | 24 |
| 14 | | 72 |

`$13:F117..F1F8` requests projectile `$27` with forms 0, 2, 4, 6, 8 and
10 for single, first volley, second volley, finisher, pulse and charge pair.
The two triple volleys allocate indices 2 down to 0, the finisher 1 then 0
and the charge pair 0 then 1. The caller supplies the available slots.
Allocation failure consumes the marker. The controller supplies no fallback
acknowledgement. A volley can wait indefinitely without the child signal.

## Validation boundary

`X3VoltCatfishControlTests` exercises adjacent timing boundaries, exact
subpixel motion, selection at 15 and 16 HP, partial allocation, early signals
across serialization, the pulse schedule, wall contact, stun and defeat.
Terrain inputs are already-resolved integer origins. The host remains
responsible for room binding, the shared RNG, terrain and weapon resolution,
projectile simulation, child signals, visual and sound effects, player
motion and defeat processing. No rendering, registration, emulator capture
or whole-scene parity is covered.
