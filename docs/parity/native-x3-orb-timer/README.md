# P04 • An orbiter history pointer in a reused Frost Shield slot

The arm shot and an ordinary shield share a 64-byte record. While
the arm orbiter is active, +$39 and +$3A hold a 16-bit offset into
bank $7F. On reuse by ordinary ice, +$39 selects the launch material
and +$3A becomes the eight-update steering timer. The latter is
uninitialized during the windup.

## From the volley to slot release

The [CPU test](../../../tools/parity/test_x3_arm_frost_residue.py)
uses the stationary [arm exit](../native-x3-catfish-arm-exit/README.md)
setup. All three [orbiters](../native-code/x3/x3-pool-f7a8-1d.md)
start during the weapon walk at 1127. $01:C2C3–CE masks the variant,
subtracts one, exchanges the accumulator bytes, clears carry and
adds $B800. With A16 and 8-bit indices the store spans both bytes.
At $01:C528 the routine installs DB=$7F and writes all 256 bytes
of each history page with A16 and 16-bit indices. Each of the
32 records starts with two $7F00 position words and two zero words.
The caller gets DB=$06 and byte-width registers back.

| Slot | Variant | Page | Release | Remaining +$3A |
| --- | ---: | --- | ---: | --- |
| $1118 | 3 | $7F:BA00 | 1205 | $BA |
| $1158 | 2 | $7F:B900 | 1203 | $B9 |
| $1198 | 1 | $7F:B800 | 1204 | $B8 |

At each release $01:C3BA jumps to $02:D933. The four word stores
clear +$00, +$02, +$0E and +$2C. The page offset survives.

## Reusing a free record

The next control copies all four 64-byte weapon records from
1205 into the stationary stage 01 setup. It selects Frost, turns
left and marks its graphics resident. The player receives two
shot edges twenty updates apart, with no intervening input. This
is a controlled reuse of the old slots. It does not reconstruct the
walk and weapon changes before the second cast in the movie.

The dry [ordinary shield](../native-code/x3/x3-frost-shield.md)
activates at $01:A683. The byte stores at $01:A6AC and $01:A6AE
clear +$39 and +$3B, skipping +$3A. Two controls exchange free
records before allocation to check all three possible page bytes.
The first shield takes the former arm core slot and a second takes
$1118.

On a separate repeat only +$3A changes from $BA to 2 before the
second shot. During all seventy windup observations, the instruction
sequences, final registers and other WRAM agree. On the next call
the animation cue at $01:A74D selects phase two. The byte store at
$01:A756 clears the steering timer in both runs. Eight calls later
$01:A7BF increments it to eight. $01:A7C7 clears it again before
the first input sample. The test isolates the reused field. It makes
no claim about the path after the first steering update.

Set `XSHARP_TEST_ROM_X3` for X3 USA and run from the project root.

```sh
python -m unittest discover -s tools/parity -p test_x3_arm_frost_residue.py
```
