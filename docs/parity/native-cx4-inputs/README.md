# CX4 command 08 input directories

The X2 and X3 CPU paths select 16 directory rows in all. Each row links a near pointer to a byte count. The cartridge probes check the CPU writes and argument order. The structural analysis checks the lists and references in place. It does not export point values or segment sequences, execute the device command, draw a frame or time a DMA.

| Game | Directory | File | Entries | Directory bytes | List bytes | Referenced point bytes | Shared points | Unique bytes |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X2](x2.json) | `28:E000` | `146000` | 5 | 20 | 2,175 | 1,758 | 0 | 3,953 |
| [X3](x3.json) | `08:E000` | `046000` | 11 | 44 | 4,030 | 2,892 | 9 | 6,966 |

## CPU contract

The producer writes one or two records at `$1E28`. Each is eight bytes long, starting with the directory displacement followed by three channels, a two-byte parameter, a constant and a live count. `$1F69` increases by eight per record. Producer rows are published at fixed destinations. Each trial begins with an empty queue, DBR 06 and eight-bit registers. D is 0D58 for actor 10 and 0D18 otherwise. Contact, placement, scheduler and rendering paths are outside the trial.

With D zero the consumer uses byte indexes even during REP #20. The selected little-endian word goes to `$7F80` and the fixed bank to `$7F82`. The word at offset seven writes the count and the following byte to `$6295..96`. That high byte is the next header or an untouched sentinel (CD here). Command 08 uses X=1 and Y=1 on the first row, Y=0 thereafter. The closing call at the service plus six uses A=2, X=0 and Y equal to the queue size. The CPU then clears `$1F69` and increments `$1F67`. Both relocated calls are intercepted. An additional test changes the live count before consumption to distinguish the two sources of data.

The separate [HG51B command study](../native-cx4-programs/segments.md) runs the relocated service and verifies the count, continuation markers, point fetches and low attribute bits on all sixteen lists. It also checks a change to the adjacent byte at `$6296` for each submission.

## List layout

These inputs are consistent with five-byte segment records. The first two words are big-endian near references in the selected bank. FFFF occurs only at the first endpoint after the first record, consistent with continuing the preceding segment. The fifth byte is an attribute. Its visible effect is unverified. Non-sentinel references point to six-byte records and may be shared. All ranges below exclude unreferenced bytes. The final byte of each directory row is zero. The tested producers read only the preceding count byte.

## X2

[Consumer 08:E48E](../native-code/x2/x2-shared-04cb8e.md) calls `7E:2680`. The initializer column identifies an isolated seed fragment executed before the producer. A dash means the producer loads the count itself.

| Producer | Raw | Initializer | Writer | Header | Source | File | Count | FFFF | Unique points | $6296 |
| --- | --- | --- | --- | --- | --- | --- | ---: | ---: | ---: | --- |
| Chop Register | – | – | `29:8534` | `00` | `28:E014` | `146014` | 73 | 35 | 45 | `CD` |
| Actor 5E | – | 2A:D162 | `2A:D939` | `04` | `28:E28F` | `14628F` | 114 | 30 | 77 | `08` |
| Actor 5E | – | 2A:D162 | `2A:D939` | `08` | `28:E6A3` | `1466A3` | 31 | 5 | 26 | `CD` |
| Actor 6D | – | – | `04:CB8E` | `10` | `28:EECA` | `146ECA` | 13 | 1 | 22 | `0C` |
| Actor 6D | – | – | `04:CB8E` | `0C` | `28:E7DA` | `1467DA` | 204 | 43 | 123 | `CD` |

Unreferenced bytes within the envelope begin at `28:E595` (6), `28:E673` (6), `28:EE4C` (6), `28:EE76` (12).

## X3

[Consumer 04:DA7E](../native-code/x3/x3-shared-05a216.md) calls `7E:26A0`. The initializer column identifies an isolated seed fragment executed before the producer. A dash means the producer loads the count itself.

[Actor 10](../native-code/x3/x3-actor-10.md) uses the same saved index at 07:B4CC and 07:B641. With DBR 06, raw values 1 through 8 at `$0D4F` index the map starting at 06:BD82 and select eight distinct rows. Their source count is copied via `$0882..83`. [Actor 4F](../native-code/x3/x3-actor-4f.md) uses a fixed displacement of eight. These results establish the consumer for both publications under the indicated bank assumption. The test does not exhaust all routes to that bank or all possible saved indexes.

| Producer | Raw | Initializer | Writer | Header | Source | File | Count | FFFF | Unique points | $6296 |
| --- | --- | --- | --- | --- | --- | --- | ---: | ---: | ---: | --- |
| Actor 60 | – | 05:A018 | `05:A216` | `00` | `08:E163` | `046163` | 114 | 30 | 77 | `04` |
| Actor 60 | – | 05:A018 | `05:A216` | `04` | `08:E02C` | `04602C` | 31 | 5 | 26 | `CD` |
| Actor 4F | – | 3C:BF7C | `3C:C3C9` | `08` | `08:F170` | `047170` | 48 | 37 | 28 | `CD` |
| Actor 10 | 1 | 07:B4CC | `07:B641` | `10` | `08:E757` | `046757` | 78 | 46 | 48 | `CD` |
| Actor 10 | 2 | 07:B4CC | `07:B641` | `24` | `08:EF2C` | `046F2C` | 64 | 51 | 31 | `CD` |
| Actor 10 | 3 | 07:B4CC | `07:B641` | `20` | `08:EDCE` | `046DCE` | 70 | 57 | 38 | `CD` |
| Actor 10 | 4 | 07:B4CC | `07:B641` | `0C` | `08:E577` | `046577` | 96 | 79 | 48 | `CD` |
| Actor 10 | 5 | 07:B4CC | `07:B641` | `14` | `08:E8DD` | `0468DD` | 84 | 46 | 52 | `CD` |
| Actor 10 | 6 | 07:B4CC | `07:B641` | `18` | `08:EA81` | `046A81` | 97 | 80 | 54 | `CD` |
| Actor 10 | 7 | 07:B4CC | `07:B641` | `28` | `08:F06C` | `04706C` | 52 | 43 | 31 | `CD` |
| Actor 10 | 8 | 07:B4CC | `07:B641` | `1C` | `08:EC66` | `046C66` | 72 | 64 | 58 | `CD` |

Unreferenced bytes within the envelope begin at `08:E469` (6), `08:E547` (6).

## Cross-game checks

After subtracting the minimum point address in each list, X2 headers 04 and 08 match X3 headers 00 and 04 respectively. The comparison hashes the rebased records, including sentinels and attributes, followed by the referenced six-byte records in ascending address order. These are the two rows of actors 5E and 60. This proves reuse of input data under relocation. Runtime channels, scale, visibility and pixels can still differ. X1 has no CX4 in the [cartridge inventory](../native-cartridge/README.md).

Run `python -B tools/parity/native_cx4_inputs.py` with the X2 and X3 USA revisions. Add `--write` to regenerate the address inventories, [CPU calls](calls.json) and this report. A lookup by physical offset identifies the field and every header that references a shared point.
