# B99 • Which buttons reach the first free airborne visit?

A six-visit delay can change both the action and the firing pose.
In the controlled eight-HP refill below, X resumes a fall at +34.
Applying just the buttons from +39 and +40 to that same CPU state
keeps the jump active and fires a shot.

## Recorded boundaries

The [capture test](../../../tools/parity/test_x2_health_airborne.py)
checks all 26,636 low-WRAM samples in the nine X2 recordings in the
[Linux receipt](../cloud-reviews/linux-wram.json). None shows an
ordinary HP hold. The three windows below are **Heart Tanks**.
They supply starting states and input histories for the separate
ordinary-pickup controls. Sample numbers include the initial state.

| Recording | Contact | First free | Action/step at contact | Raw image/ticks |
|---|---:|---:|---|---|
| Basic Movements | 3705 | 3795 | Jump $06/02 | $99/4 |
| Moth Stage, begin with burner | 610 | 700 | Airborne Speed Burner $5E/01 | $B7/1 |
| Moth Stage, begin with neons | 686 | 776 | Fall $08/02 | $1B/3 |

At both boundaries in each row, the CPU control starts from the
previous sample, builds the stage foreground and runs $00:CE73 with
the mapped buttons. Each of the six independent one-pass results
matches all 192 player bytes at $09D8..0A97. The 398 samples with
$0A46=$80 in *reaching the capsule* are separate from the $01
pickup latch. No ordinary pickup is inferred from that lock.

## Synthetic ordinary pickups

Just before each contact the control changes the player's current
HP and the supported item's two selector bytes in test RAM. The
original location, slot, collection test and other actors remain.
The CPU computes the resulting hold and release, using mapped
buttons from each later sample. The tests cover one through eight
missing HP for a large refill. For a small refill they use one and
eight missing HP, so one or both awards are useful.

All 30 trials keep the contact position, speed and script state
for 4n + 1 visits, where n is useful HP. Each fourth visit awards
one HP. The player returns on visit 4n + 2. The [compiled clock
control](../../../tools/parity/test_x2_health_release_clock.py)
checks the actual X2 player gate and HP in the `999a448e` floor
fixture for all eight amounts. It returns on visit 5n. Both clocks
agree at two HP.

To isolate the input effect, fork the CPU at native release. Keep
the same saved action, timer, charge, terrain and actor state. In
one branch supply the next mapped buttons. In the other, supply
the preceding and current buttons at the managed gate, which also
determines the fresh edges. This substitutes one pair of samples.
It does not simulate additional waiting or execute managed airborne
physics.

| Recording | Useful HP | Native / managed visit | Mapped held word at each visit | Effect of the second input pair |
|---|---:|---|---|---|
| Burner | 5 | 22 / 25 | $4000 → $0000 | Same action, cell, displacement and tested charge fields |
| Neons | 6 | 26 / 30 | $4000 → $0000 | Charge count/phase 134/6 → 133/0 and $0A7D 11 → 10 |
| Basic | 7 | 30 / 35 | $0000 → $0100 | Horizontal movement 0 → +885/256 pixel |
| Basic | 8 | 34 / 40 | $0100 → $C180 | Fall $08/02 → jump $06/02 and raw image $99 → $22 |

These are the only four trials with a different current held word.
The comparison checks action, step, image, ticks, X and Y movement,
charge count, phase, firing timer and $0A7D. Burner moves +1141/256
pixel in X and resumes with $38/2 for every amount. Neons keeps
$1B/2 and moves +128/256 pixel in Y after terrain correction.

## Separate Jump and Shot on Basic Movements

At +39 the held word is $0180. Holding those same bits into +40
alone leaves the +34 result intact. Adding Jump takes $08:987E
instead of $08:9878. Adding Shot calls $08:9853 and sets the firing
timer to 15. Each trial moves +885/256 pixel in X.

| Added at +40 | Action/step | Raw image/ticks | Y change in 1/256 pixel |
|---|---|---|---:|
| Neither | $08/02 | $99/3 | −1472 |
| Jump | $06/02 | $99/3 | −83 |
| Shot | $08/02 | $22/3 | −1472 |
| Both | $06/02 | $22/3 | −83 |

The fall path first moves down by 64/256, then the
[terrain writer](../native-code/x2/x2-terrain-slopes.md) at
$08:D261 corrects integer Y from 821 to 815. The final displacement
includes that six-pixel correction. The jump path bypasses the
correction here. These measurements cover logic and script state.
They make no claim about rendered pixels.

Run the two test modules with `XSHARP_TEST_ROM_X2`,
`XSHARP_TEST_SCENE_DIR` and `XSHARP_TEST_CLOCK_BUILD` set to local
inputs. The archive test reads the original sample streams only.
