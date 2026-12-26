# CPU transfer framing at $2140 through $2143

This study follows the 65C816 uploader from a selector to the terminal header. It covers directory words, source bounds, counters and CPU-visible port traffic. The contents of all transfers remain opaque. No receiving processor, playback, timing or device state is modeled.

| Game | Slots | Assigned | Distinct | Blocks | Directory | Headers | Opaque | Bank crossings | Excluded gaps |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 73 | 60 | 60 | 79 | 219 | 556 | 100,411 | 3 | 11 |
| [X2](x2.md) | 100 | 86 | 86 | 122 | 300 | 832 | 117,789 | 3 | 25 |
| [X3](x3.md) | 100 | 84 | 82 | 116 | 300 | 792 | 105,079 | 3 | 23 |

## Source and limits

The first pointer supplies the inferred end of the three-byte table. All other assigned starts follow it. Directory self-references are excluded, since their destination is the table itself. The uploader lacks this bounds check. A listed slot establishes a structural candidate. Its use in a scene needs a caller. On X3, 2B shares 2A and 32 shares 28. Aliases receive independent CPU tests and contribute one physical interval per distinct start.

The low 15 bits of the first word initialize Y. The third byte adds to the table bank in M8. The pointer at direct-page 10 has low word 8000h. Each increment that turns Y negative resets it to zero and increments the bank. The directory and each distinct transfer have bank-local digests, split at FFFFh. Gaps remain outside these spans.

## Observed contract

Enter in native mode with M8, X8, decimal clear, D zero, A as selector and Y as command. Tests set DB to 86h on X1 and 06h on X2/X3. A zero selector skips queue clearing and command submission. For a nonzero selector, a matching 2142h and 7E:FFFE permits the command. X3 accepts F9h or FAh here and diverts other commands to 00:80F5. A word read of BBAAh at 2140h starts the transfer with token CCh.

Each little-endian header supplies a count in X16 and a destination word. The uploader writes its high byte first to 2143h, then its low byte to 2142h. CPX #0001 supplies carry to ROL. The resulting byte goes to 2141h and ADC #7F sets V on a nonzero count. PLA and the token comparison preserve V, so BVS enters the data path only for nonzero X. The zero-count path still publishes the destination, waits for the echoed token, sets M8 and X8, stores 01h to 7E:FFFE and returns via RTS.

A word store at 2140h combines a modulo-256 sequence and one opaque byte. The first sequence is zero. A successful CMP leaves carry set at the last byte. ADC #03 therefore advances that sequence by four. A zero result takes the branch and adds four again. Delayed acknowledgements repeat the wait without advancing the source again.

## XSharp and tests

`AudioExtractor/AudioRom.cs`, method `ReadBank`, follows the same nonempty headers on the assigned slots. The managed list omits the last zero-count header, including its destination. It cannot provide the final pair of port writes on its own. Its bounds guard also permits directory indices beyond the inferred slot count when the file still has space. Verify the selector separately before using metadata in an editor.

Run `python -B tools/parity/native_port_transfers.py` to verify structure. Add `--write` to regenerate. With `--execute-all` the probes use only the reviewed uploader, directory and headers in a zero-filled fixture. Each opaque load returns zero and checks its address. The harness checks every sequence, header and termination against the structural scan. It supplies readiness and echoes explicitly. These synthetic probes stay outside the [original image execution counts](../cloud-reviews/execution.md).

`--compare-managed` includes those probes, builds the checkout’s reader with .NET 9 and compares each nonempty header. The reader receives only control fields and zeros. The unused core dependency throws if called. Neither route runs a sound processor.
