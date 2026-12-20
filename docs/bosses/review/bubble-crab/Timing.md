# Bubble Crab selector clocks and barrier scanlines

The supplied X2 USA image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
The body, summons, shots and splash effects all use group $33.
See [body behavior](../X2-BubbleCrab.md) and [room integration](../../encounters/X2-BubbleCrab.md).

## Selectors

`$2F:A099` points to `$2F:E045..E224`. The 27 offsets are relative to
the table start. Each record supplies duration, flags and pose. The
signed displacement after a terminal step is relative to the displacement
word itself. In this group every branch restarts the sequence or repeats
a single-tick terminal step. `$08:C690` selects age zero. `$08:C673`
consumes one animation tick. Ages count completed advances. Terminal
gives the first age with flag $80. Selector IDs are hexadecimal.

| Selector | First step | Duration | Terminal | Restart | Raw poses |
| --- | --- | ---: | ---: | ---: | --- |
| 00 | 2F:E07B | 16 | 0 | 0 | 0 |
| 01 | 2F:E080 | 16 | 12 | 0 | 1, 2, 3, 4 |
| 02 | 2F:E08E | 6 | 4 | 0 | 10, 11, 12 |
| 03 | 2F:E099 | 117 | 116 | 116 | 0, 10, 11, 12, 10, 11, 12, 10, 11, 12, 10, 0, 8, 9, 7, 0, 5, 6, 5, 5 |
| 04 | 2F:E0D7 | 23 | 22 | 22 | 0, 10, 10 |
| 05 | 2F:E0E2 | 16 | 0 | 0 | 13 |
| 06 | 2F:E0E7 | 16 | 0 | 0 | 14 |
| 07 | 2F:E0EC | 26 | 25 | 25 | 10, 5, 6, 5, 5 |
| 08 | 2F:E0FD | 6 | 4 | 0 | 13, 15, 16 |
| 09 | 2F:E108 | 6 | 4 | 0 | 17, 18, 14 |
| 0A | 2F:E113 | 77 | 76 | 76 | 0, 8, 9, 7, 21, 7, 19, 20, 20 |
| 0B | 2F:E130 | 14 | 7 | 0 | 20, 22 |
| 0C | 2F:E138 | 48 | 47 | 47 | 20, 19, 7, 9, 0, 0 |
| 0D | 2F:E14C | 42 | 41 | 41 | 0, 8, 10, 10 |
| 0E | 2F:E15A | 47 | 46 | 46 | 10, 23, 24, 24 |
| 0F | 2F:E168 | 74 | 73 | 73 | 0, 9, 23, 24, 6, 5, 6, 6 |
| 10 | 2F:E182 | 26 | 25 | 25 | 27, 28, 29, 30, 31, 31 |
| 11 | 2F:E196 | 18 | 17 | 17 | 25, 26, 26 |
| 12 | 2F:E1A1 | 14 | 9 | 0 | 5, 6 |
| 13 | 2F:E1A9 | 40 | 30 | 0 | 32, 33, 32, 34 |
| 14 | 2F:E1B7 | 28 | 21 | 0 | 35, 37, 36, 38 |
| 15 | 2F:E1C5 | 39 | 38 | 38 | 39, 40, 41, 42, 42 |
| 16 | 2F:E1D6 | 13 | 8 | 0 | 43, 44, 45 |
| 17 | 2F:E1E1 | 37 | 36 | 36 | 46, 47, 48, 49, 50, 51, 51 |
| 18 | 2F:E1F8 | 27 | 26 | 26 | 52, 53, 54, 58, 59, 60, 60 |
| 19 | 2F:E20F | 3 | 2 | 0 | 55, 56, 57 |
| 1A | 2F:E21A | 15 | 14 | 14 | 61, 62, 62 |

- `$07:C1FD` reads terminal $07 at age 25 and selects $03. At age 116
  `$07:C210` plays the challenge cue and requests the small splash.
- `$07:C7BF` tests bit 7 of $0A. The earlier flag $01 on ages 45..75
  does not satisfy the test. Terminal age 76 triggers allocation. During
  the wait the body cycles $0B. `$07:E64A` reads terminal $18 at age 26,
  offsets the shot again and selects $19. The parent reacts to the
  secondary state, including the failed allocation path.
- `$07:C9FF` tests bit 6 of $0E on ages 15..45. At age 46 the pose still
  reads 24, but bit 7 replaces bit 6. `$07:CA2A` ends the wave.
- Hostile $09 uses $13 for the bouncing projectiles and $14 for a
  helper's shield. Event $25 uses $13. Table `$06:EA05` gives $15 and
  $16 to the visual roles of small $1C. The moving waterline uses a
  different handler at `$04:D971`.

## Barrier

Event $1E variant 2 follows the body at integer coordinates. It uses
background scroll transfers. `$07:CBD8` disables vertical distortion
while the stable barrier can remain visible. The active flag and
vertical mode have separate roles.

- `$07:CCEC` sets HP to 35 and the formation counter to 46. It decrements
  before drawing. `$07:CFF4` masks both edges of a 96-line surface.
  The first inner band has six lines. The controller leaves formation
  on decrement to 1. During burst `$07:CC8C` starts at 2, adds 4 before
  drawing and clears protection on the twelfth update.
- `$07:CD45/CDDE` read `$06:C6B8/C6D9`. Each coefficient n emits two
  ramps of n steps, each repeated floor(56/n) times. Unused trailing
  lines use the original scroll. Landing starts at index 12. Falling
  reverses the previous rise index via 31 minus index. For a shortened
  ascent on custom terrain the helper bounds this result to the valid
  falling interval 16..28.
- `$07:CE77` divides the 112-line interval starting at body Y minus 56
  into 16 bands of seven lines. The offset table `$06:C6F7` contains
  sixteen phases. The second half has the opposite signs of the first.
  Phase advances before sampling, and resets whenever the wave is off.
  Add these signed offsets to the source coordinates of each output row.

The ROM-backed tests cover 1,018 selector samples over two backward branches
and all 1,792 horizontal samples. Additional tests cover the vertical ramps
and forming and bursting edges. The checks use actor-relative rows. Camera
clipping, transfer-buffer latency, blending and complete fight playback
still require visual comparison.
