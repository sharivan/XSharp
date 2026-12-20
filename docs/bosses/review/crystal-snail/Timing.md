# Crystal Snail timing and dispatch

The US X2 image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
The [catalog](../../../../MegaEDXCore/Research/mmx2-crystal-snail.json)
contains 187 named spans with independent SHA-256 checks. Bank addresses,
commands and memory offsets below use hex. Durations use decimal dispatched
updates. These observations come from static code and data.

## Player and weapon timing

At `00:CE8C`, increment `09CC` and clear `1F1E` before the player turn.
At `00:CE9F`, a nonzero `1F24` skips the call to `08:9428`. Then
`00:CEAB` checks `1F35`. In the normal order, `1F25` selects the
weapon pass before the boss. When `1F35` is set, `00:CEF1` checks
`1F25` after the boss. The `10D8` and `0B48` pools have their own held
paths at `00:D0C2` and `00:D124`. Ordinary positive slots retain their
previous image. Negative slots still dispatch. Enemy projectiles use
`1F26` and enemies including this boss use `1F27`.

The idle route reads `1F1E` at `07:B6E7`. Examples of writes include
`08:B06B`, `08:B090`, `08:B71D` and `08:B7D0` after weapon allocation.
Holding the attack button does not generate a pulse by itself. An idle
reaction falls through the countdown at `07:B703`. When hiding at
`07:B780` a pulse gives one chance in eight to leave early. Otherwise
the remaining byte increases by 30, wrapping on overflow.

## Slow time and the screen effect

At `07:B84B`, rejoining forces the special. Otherwise the low byte
of the old counter must be zero and health must be less than ten.
The timer therefore also passes that check at 512 and 256. The
slow route accelerates up to 64, holds for 60 to 123 visits, resets
the angle and processes three rotation parts. It switches from the
shell to body script 9, plays command `70`, then uses script 4.

At `07:BB2D`, when the terminal flag is set, load 600 into the
16-bit counter at `+0C`. Command `44` precedes the request for
projectile `0C`. Slot exhaustion leaves the timer intact.

`07:BF19` is called from the combat tail, including the triggering
turn. If player HP is zero the count becomes one. For a nonzero
value, emit centered command `45` before decrement when divisible
by 64 (576, 512, 448, 384, 320, 256, 192, 128 and 64 on a full run).
The initial decrement yields 599. Write one to both `1F24` and
`1F25` only when the remainder is nonzero and the current frame
is odd. Otherwise clear both. Under normal dispatch order this holds
the *next* player and weapon turns. Rotation, enemy shots and the
boss keep advancing. Lethal damage also clears the player gate at
`07:B643`, prior to the usual combat tail.

The screen distortion has its own lifetime. Actor `0C` arms on its
first turn at `01:CEC1`. The next turn installs the HDMA setup at
`01:CECC`, loads a 180-count byte and falls through to the first
decrement. `01:CEF6` alternates buffers at `7F:D000` and `7F:D200`.
The center pair is displaced every 16 ticks. The table update first
waits 32 ticks, then uses a period of 16. `01:D03A` releases the
effect after its own timer expires.

## Rotating shell

Group `2E` starts at `2F:C978`, group `2F` at `2F:CB38` and
group `30` at `2F:CB5C`. At `07:BDC6` the Cx4 path uses
`+3B/+3C` as a nine-bit angle. `+3D` selects the part offsets
`00/10/20` at `06:C62C`. Each part requests a transfer, but only
the third publishes the composite and subtracts the angular speed
modulo 512. A change in bit eight requests panned command `71`.
For three consecutive calls the code advances the angle once even
if the batch begins midway through the part sequence. A live capture
is still needed to verify the precise composite during partial transfers.

## Crystal capture and sound

The room latch `1F55` is owned by the crystal shot. At `02:DA29`
the first successful trap writes `08` and prevents competing traps.
At `02:DB0D` invalid player state, player death or encounter end
releases it. The struggle countdown clears it at `02:DBD1`.
While set, `07:B6E2` chooses the rise route when able to react and
`07:B92D` bypasses the optional three-direction offset in dive aim.

`07:B408` selects overlay `5F`. Tracks `27` and `1A` are conditional
on `00:1F39`. The health sound `15`, roar `70`, rotation `71`,
ejection `72`, bounce `73`, landing `09`, hit `21`, crystal volley
`42` and trail `0B` use `00:851E`. The slow start and tick use
`00:8549`. At `07:BAA2`, the volley sound precedes up to three
allocation attempts in index order 2, 1, 0. At `07:C021`, trail
requests run on even frames with sound every 32 before allocation.
