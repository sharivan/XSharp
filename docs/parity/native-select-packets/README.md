# Stage Select transfer lists and the byte cursor

**A full 256-byte buffer publishes the same zero as an empty one.**
The inventory loop in X3 can place 640 bytes in the queue over eight
waits. The [live scheduler observations](../native-x3-select-tasks/README.md)
show each 80-byte list draining before the next one in those trials.
The CPU checks below isolate the consequences of a missing drain.

## Producer and consumer

The [X2 writer](../native-code/x2/x2-shared-2aad17.md) at `$2A:AD17`
and the [X3 writer](../native-code/x3/x3-shared-03807d.md) at `$03:807D`
enter with D=`$1E58`, DBR=6 and byte registers. In each case the
writer saves D, sets D=0, stores A.low at `$02` and uses twice its
low seven bits to load `$10:11`. Both values of bit 7 produce the
same reads and buffer. The low selector byte in `$02` keeps that bit.

For each nonzero length N, the source contains N, a little-endian
VRAM word address and N literal bytes. At `$0600+X` the packet holds
mode `$80`, the address, N and the N bytes. The count at `$0603+X`
is written first. On the source terminator Y indexes that zero and
X holds the published end at `$A5`. The return restores D and S.
Every byte and the order of reads and stores are checked privately.

The [X1 reader](../native-code/x1/x1-service-8082c8.md) starts at
`$80:8378` with end `$A4`. X2 and X3 use the reset copy at `$7E:227F`
and `$A5`. With D=0 a nonzero end enables the worker. All three
program channel 0 for `$2118/19`, set `$2115..17`, transfer length
and source `$00:0604+X`, request DMA through `$420B` and advance by
4+N. Checks end before subsequent video work. The probe inspects
register writes, leaving device behavior to separate tests.

## Reviewed streams

Source lengths include the terminator. The last column is the
largest initial cursor for which the new end still fits in one byte.

| Game | Index | Directory word | Source | File offset | Bytes | Records | Queued | Latest start |
| --- | ---: | --- | --- | --- | ---: | ---: | ---: | ---: |
| X2 | 0 | `06:998C` | `06:99A0` | `0319A0` | 61 | 4 | 64 | 191 |
| X2 | 1 | `06:998E` | `06:99DD` | `0319DD` | 91 | 6 | 96 | 159 |
| X2 | 2 | `06:9990` | `06:9A38` | `031A38` | 54 | 5 | 58 | 197 |
| X2 | 3 | `06:9992` | `06:9A6E` | `031A6E` | 41 | 4 | 44 | 211 |
| X2 | 4 | `06:9994` | `06:9A97` | `031A97` | 58 | 7 | 64 | 191 |
| X2 | 5 | `06:9996` | `06:9AD1` | `031AD1` | 20 | 3 | 22 | 233 |
| X2 | 6 | `06:9998` | `06:9AE5` | `031AE5` | 57 | 8 | 64 | 191 |
| X2 | 7 | `06:999A` | `06:9B1E` | `031B1E` | 37 | 4 | 40 | 215 |
| X2 | 8 | `06:999C` | `06:9B43` | `031B43` | 42 | 5 | 46 | 209 |
| X2 | 9 | `06:999E` | `06:9B6D` | `031B6D` | 42 | 5 | 46 | 209 |
| X3 | 0 | `06:9CB2` | `06:9CC4` | `031CC4` | 53 | 4 | 56 | 199 |
| X3 | 1 | `06:9CB4` | `06:9CF9` | `031CF9` | 76 | 5 | 80 | 175 |
| X3 | 2 | `06:9CB6` | `06:9D45` | `031D45` | 76 | 5 | 80 | 175 |
| X3 | 3 | `06:9CB8` | `06:9D91` | `031D91` | 76 | 5 | 80 | 175 |
| X3 | 4 | `06:9CBA` | `06:9DDD` | `031DDD` | 76 | 5 | 80 | 175 |
| X3 | 5 | `06:9CBC` | `06:9E29` | `031E29` | 76 | 5 | 80 | 175 |
| X3 | 6 | `06:9CBE` | `06:9E75` | `031E75` | 76 | 5 | 80 | 175 |
| X3 | 7 | `06:9CC0` | `06:9EC1` | `031EC1` | 76 | 5 | 80 | 175 |
| X3 | 8 | `06:9CC2` | `06:9F0D` | `031F0D` | 76 | 5 | 80 | 175 |

The streams occupy 503 bytes in X2 and 661 bytes in X3.
These reads do not establish the meaning of the next 5 and
12 bytes respectively, up to the search bounds. The [receipt](observed.json)
lists each record as source, buffer offset, destination word and length.
It includes the hash of each source range. Directory words are already
in the listings. Literal contents stay in the private images.

## Three games, one boundary

A single artificial packet ending at 254 or 255 produces one DMA
request in each game. At 256 the worker leaves X unchanged and
writes no registers. The 255 case is a byte-width test with odd length.

The [X2 screen test](../../../tools/parity/test_x2_bank00_select.py)
reaches 160 bytes on visit 2 of its complete path. Calling the writers
for selectors 0 and 1 in sequence gives that end and ten requests.
The remaining two controls call the writers directly with six existing
streams. They test capacity without asserting a screen takes this path.

| Lists before each drain | Published ends | Bytes | Records | DMA requests |
| --- | --- | ---: | ---: | ---: |
| 0, 1 | 64, 160 | 160 | 10 | 10 |
| 2, 3, 5, 7, 8, 9 | 58, 102, 124, 164, 210, 0 | 256 | 26 | 0 |
| 2, 3, 5 | 58, 102, 124 | 124 | 12 | 12 |
| 7, 8, 9 | 40, 86, 132 | 132 | 14 | 14 |

## X3 ownership loop

The screen starts at `$00:C203` with phase and substate both 2,
S=`$013B`, P=`$34`, DBR=6, D=0 and `$30`=3. Only bit 6 at the eight
even addresses `$1FBC..1FCA` varies. The CPU builds its own mask at
`$00:A493`. For each owned bit `$00:C32A` calls the producer, `$00:C32E`
saves the task and `$00:C331` restores the loop. The temporary task
at `$1E88` changes from `$0102` to `$0002` to `$0003`. Its saved stack
is `$0130` at `$1E8C`. The scan uses the same direct page throughout.

At `$00:8103` this control runs the relocated inline worker on shared
WRAM with D=0 and supplies a nonzero `$09CE`. This models one completed
interrupt per wait. It does not run the full interrupt or predict stalls.
All 256 masks finished in phase 4 and substate zero.
The 1,024 grants each drained five records. Only the live
pairs establish the interleaving and timing for the measured branches.

## XSharp planner boundary

The [X2 planner](../../../XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs)
at `3f93d11e` accepts explicit payload sizes. An isolated .NET 9 build
uses a fresh clock, no general uploads and no pending palette or audio.
The empty vector still schedules one transfer for OAM. Subtract that
one to compare inline counts. Clock values below come from XSharp alone.

| Input | Expanded bytes | Tile records | All transfers | Elapsed master cycles |
| --- | ---: | ---: | ---: | ---: |
| empty | 0 | 0 | 1 | 12128 |
| zero | 4 | 1 | rejected | — |
| end254 | 254 | 1 | 2 | 15194 |
| end255 | 255 | 1 | 2 | 15202 |
| end256 | 256 | 1 | 2 | 15210 |
| end257 | 257 | 1 | 2 | 15218 |
| end2047 | 2047 | 8 | 9 | 35766 |
| end2048 | 2048 | 8 | rejected | — |
| prefix | 160 | 10 | 11 | 21878 |
| together | 256 | 26 | 27 | 35910 |
| splitA | 124 | 12 | 13 | 23238 |
| splitB | 132 | 14 | 15 | 24950 |

## Matching the worker to the planner

**The planner agrees with the long queue on all ten accepted vectors.**
The same serialized X2 records were supplied in memory at `$7E:F000`
with a word end. For the six streams together X2 issued 26 requests
there and none from `$0600`. The planner returned 27 transfers including
OAM. Compare its tile count to the word-cursor worker. Applying it to
the byte cursor without checking publication would overcount work.

| Game | Short carry loop at 257 | Long worker | Word end | Long carry loop at 2048 |
| --- | --- | --- | --- | --- |
| X1 | `80:83BC` | `80:BA09` | `$A5` | `80:BA5E` |
| X2 | `7E:22C3` | `7E:2408` | `$A6` | `7E:245D` |
| X3 | `7E:22C3` | `7E:244E` | `$A6` | `7E:24A3` |

With a short end of 1 and a synthetic count of 253 the worker issues
one request before adding the length to 4 and branching to itself on
carry. With a word end of 2047 all three long workers return after
eight requests. At 2048 the eighth request precedes the carry loop
and the cursor stays published. Each probe stops on the first repeated
branch. These are direct worker inputs. Ordinary gameplay reaching
either invalid boundary has not been established.

The planner rejects a zero payload or an expanded end at 2048 before
advancing the clock. The zero payload was tested only in .NET. The
planner is disconnected from default pacing. Transfer counts alone
do not validate the cost model or establish a gameplay failure.

## Regeneration

Run `python -B tools/parity/native_select_packets.py` with the three
project revisions. Add `--compare-managed` to build the four recorded
sources in a temporary directory and repeat the planner checks.
Add `--write` to regenerate the files. Without the managed option
the program reuses the recorded counts and source identities.
