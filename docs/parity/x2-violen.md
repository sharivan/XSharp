# X2 Violen in Counter Hunter Stage I

B40 reproduced at the registry. Stage 09 record 103 is a type 3 placement
at (2768,16), ID $5A, subtype zero. The package already had both doors.
The module had no factory for the marker. The second door can now schedule
a single body. The roaming $36 reward route remains separate.

## B252. Flail and chain

All three actors share the same OBJ plane. The [object list](cloud-reviews/object-order.md)
submits the body in queue 2, the flail in 4 and each of the seven links in
6. Submission starts with the frontmost sprite. Using allocation order put
the coiled links over the face even before Violen landed. The ordering
belongs to the three pieces and does not move the fragments or either map
layer.

The bank 29 probe covers the first 70 visits in both rooms, including
descent, landing and idle. The packaged stage 09 regression follows both
slot configurations from the last door through the first extended attack,
checking layer, queue, active poses and relative list order on each update.
This checks submission order, without sampling pixels on a graphics device.

## Source and controls

The supplied level, [body dispatch](native-code/x2/x2-shared-29a3be.md),
[damage rows](native-damage-rows/x2.csv), [stage selector](native-code/x2/x2-shared-29ae6d.md),
[volley](native-code/x2/x2-pool-fa37-28.md) and the existing bank 29 tests
locate the encounter. The isolated X2 USA CPU controls below address timing
and contact questions left open by static inspection. They use a stationary
player and the level's foreground, with the initial transfer acknowledged.
Visit one follows the constructor.

| Boundary | Check |
| --- | --- |
| $29:A295 | Entry at Y 0. The first 30 visits precede the floor test. Contact at 36 puts Y at 165 and requests a shake. The opening changes at 55 and 56. |
| $29:A3AA | The gauge completes on 122. The weapon scan begins on 123 with the block action. A centered basic shot fails on 172 and can hit on 173. |
| $29:AE6D | Row $1F is the stage 09 normal response. Changing platforms selects row zero. A surviving hit selects row five, which still has damage exceptions. |
| $2A:A800 | Nine map commands at $04:E90C change three groups of cells, including the art underneath. The controller tests the current maps through the same world offset as the player. |
| Flail and links | Independent assembly cursors, attached motion, straight and arcing throws, recall, and seven half-sum positions. In the $634B control the first impact at visit 316 consumes ten random draws for five fragments when capacity allows. |
| $FA37, ID $28 | The projectile dispatcher precedes the body. Launch preserves slot fractions and initializes pose and velocity. The next pass moves it. An outside result retires the shot on the following pass. |
| Defeat | A lethal result suppresses outgoing body contact. The following visit freezes the room for 60 visits. Release waits for the player to land before requesting message $39. After the text and the shared defeat sequence, the room posts the 480-tick victory request. |

The two supplied object transfers use independent body, flail and projectile
draws. Tests check pivot, bounds and colors for all 27 group $72 assemblies
and eight group $7A assemblies. No binary extracts are added.

## Release audio and entry

The stage 09 value $5A selects the actor. The bank comes from the load at
$29:A301, where $60 is sent to $00:849D. Stage 09 selects music $26 at
$29:A310 and sends $1B at $29:A3AA, on visit 122. The roaming entry takes
the other branch directly to $1B. For the stage 09 seed above, $29:A6B2
requests effect $70 on visit 143, before the first visible map edit on
visit 173. The shot code at $29:ACB6 requests $71 in the same bank.

The initial report came from a Release build with active sound channels.
A missing WaveStreamFactory or fewer than eight channels skips the
playback path altogether. The regression runs the packaged body and
weapon with a mock factory, eight channel slots and sealed asset loading.
Before the fix the first block cue raised an InvalidOperationException
in RequireAssetPrecache for Overlay-5A. The actor now declares Common,
Overlay-60 and both music commands before spawning. The entry request
waits for a free flail slot, and the full gauge releases control and
changes music in the same visit. Missing optional banks remain silent.
The tests cover command dispatch and resource ownership. They do not
measure the sound device or decoded audio.

## Repeatable scope

Run the .NET filters `Violen`, `X2Fortress` and `BossVictory` with output muted.
For local CPU checks, set `XSHARP_TEST_ROM_X2` to the supplied USA revision and
run from `tools/parity`.

```sh
python3 -B -m unittest test_x2_violen_fortress test_x2_bank29_violen test_x2_bank29_weapon
```

The independent paths digest 22 signed integer fields per visit, including
body and flail action, step, subpixel position, velocity, image, counters,
health, impact count and random state. The three runs use seeds $634B, 1 and
8 with player X 2624, 2624 and 2797 respectively. They cover 1450, 340 and
376 visits. The isolated controller assumes enough free fragment slots. The
actor tests separately exercise limited and unlimited object pools.

Live DMA timing, complete slot recycling, original audio playback, every
background layer and a full attempt through defeat and retry still need
independent validation. These tests establish local behavior only.
