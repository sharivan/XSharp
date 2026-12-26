# Attract-mode input counts

These are calls to the title demonstration reader in each supplied USA image. The scene can omit a call, divert through another routine, or leave early on death or interruption. The counts assume continuous admission. A clock in rendered frames requires a scheduler trace.

| Game | Source | ROM bytes copied | MVN bytes | Pairs | Ordinary reads | Visits through stop |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | `8C:E000` | 8,192 | 8,193 | 909 | 8,974 | 8,976 |
| [X2](x2.md) | `0C:E000` | 1,024 | 1,024 | 311 | 5,831 | 5,833 |
| [X3](x3.md) | `0C:A000` | 1,024 | 1,024 | 397 | 6,415 | 6,417 |

## Count the visits

The move starts at $7F:8406. The header supplies the stage at +5, checkpoint at +6 and a little-endian byte length at +7. The cursor at $8408 counts by two relative to $8440. Offsets into the program-bank dispatch table are 0, 2 and 4.

1. **Setup** reads the first pair, loads its duration, saves a seed and clears the cursor. A final unaligned word read at $843F with mask $FF00 writes the same word to current, previous and rising input. This replaces the provisional button decode. Setup uses one visit of the first pair.
2. **Countdown** decrements an eight-bit counter. Zero at entry wraps to 255. Expiry advances the 16-bit cursor and fetches the next count before checking equality with $1BFE or an unsigned cursor at least equal to the declared byte length. For an admitted pair (a,b), the high button byte is `(a & $CF) | ((b >> 2) & $10)`. The low byte is `(a & $30) | (b & $80)`. The rising word is current AND complement of previous. Duration comes from bits 0 through 5 of b.
3. **Stop** restores the seed and clears all three input words on the expiration visit. Subsequent calls clear the words again without repeating the restore. Total visits through the first stop equal one plus the sum of effective durations. The terminal lookahead is a single byte beyond the unused first byte of the next pair.

## Verification and limits

`python -B tools/parity/native_attract_inputs.py --write --execute-all` verifies the input images, executes every valid title selection and follows each distinct reader to its first stop. It checks the three words, countdown, cursor and state on every admitted input, then checks a second clear with a different seed. Run without `--write` to check the reports. The receipts include the whole ROM transfer and the directory. The address lookup distinguishes fields, controls, the last count read and bytes only copied. This leaves the purpose of unused bytes open. No movie or controller stream is exported.

For X3, [the power-on trace](movie.md) follows checkpoint 1 through seven reads. The first input is accepted on visit 176 at frame 11930. The [CPU setup](../native-code/x3/x3-shared-008c65.md) explains the sweep and READY transition.

A [longer opening trace](intro.md) identifies the high byte left in camera scratch. The [first natural exit](exit.md) follows all 6,417 X3 calls across 6,419 video frames. The [switch to Zero](zero.md) measures both Y stores, the interrupted reader and forced blank.

The [X2 demonstration](x2-playback.md) has 5,833 reader entries on 5,877 active video frames. The [X1 demonstration](x1-playback.md) has 8,976 inferred reads on 9,587 active frames. The X1 frame samples include 93 extra Fire Wave edges after the reader and two admissions of the first checkpoint marker.

XSharp's `DemoController` consumes external recordings through `BaseEngine`. That API alone does not establish the title reader's first-word rule or admission gates. Compare actual input words immediately before and after the first accepted call and the final active pass in a title trace.
