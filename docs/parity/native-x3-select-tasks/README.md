# X3 Stage Select saves its loop on the screen's direct page

**The screen resumes after each weapon transfer.** The next weapon
sees an empty queue. The [Stage Select listing](../native-code/x3/x3-shared-03807d.md)
leaves a question about direct-page addressing at `$00:C32E`. In the
three private trials below the grant uses the temporary page throughout.
The [byte-list checks](../native-select-packets/README.md) separately
verify the source reads and channel-zero writes on the CPU.

| Ownership | Progress | Common request | Weapon requests | Phase 4 | Inline DMA writes | Matched samples |
| --- | ---: | ---: | --- | ---: | ---: | ---: |
| `$A5` | 1 | none | 119–122 | 123 | 20 | 191 |
| `$FF` | 1 | 102 | 103–110 | 111 | 44 | 191 |
| `$FF` | 0 | 288 | 103–110 | 111 | 44 | 373 |

Frames start at the loaded movie state (0). The engine requests
selectors 4, 5, 3 and 7 for mask `$A5`. With all bits present the order
is 4, 1, 5, 6, 8, 3, 2, 7. The full-inventory branches differ only in
their supplied `$1FAF`. The same four-record common request moves from
102 to 288. In the delayed branch `$00:C3F9` sees 120 on 284, 116 on
288 and 115 on 289. None of the individual weapon grants moves.

## One wait and resume

1. `$00:C32A` calls `$03:807D` with D=`$1E58`. Each weapon writes
   80 bytes. At `$00:C32E` X=80 and Y=75 are byte offsets. The saved
   mask and bit number remain on the stack. S is `$0135`.
2. `$00:8162` saves X, Y and P. `$00:8178` reads D+`$A0` at `$1EF8`,
   which holds zero here. At `$00:817F` the word at `$1E88` is `$0102`
   and `$1E8C` holds S=`$0130`. The ordinary task at `$0030` remains 3.
3. The next NMI enters with D=`$1E58`, changes D to zero, reaches
   `$7E:227F` with cursor 80 and starts five transfers. At `$7E:22CA`
   X and the published end both equal 80. By `$7E:203E` the cursor is
   zero. At `$7E:2042` D is `$1E58` again.
4. `$00:810B` scans that page. At `$00:814B` the high byte of the
   saved word is zero. At `$00:8159` the state is 3 and S=`$0133`.
   `$00:C331` resumes with X, Y, P and S as at the call. P is `$74` for
   bit 6 and `$34` otherwise. `BIT $9C76,X` supplies V from the mask
   byte at `$06:9C76+X`. The loop then restores its index and mask.
5. After the final wait `$00:C33A` sees X=7, the original mask in A.low
   and S=`$0137`. At `$00:C20D` the screen is in phase 4, action zero.

## Scope and verification

Each run loads the private X3 stage 05 climb movie with BSNESv115+
and CX4 in BizHawk 2.11 on Linux. After sample zero the script stops
the read-only movie, supplies neutral input and changes WRAM once at
the first `$00:99F9`. It clears `$D1/$D2`, sets `$1FD3` to 1, supplies
the indicated `$1FAF` and ownership bits, and clears `$1FB2` bit 5.
These are controlled transitions. The ordinary route into this menu
and full-scene XSharp parity are separate questions.

Normal and individually paused runs matched at all 755 samples.
Checks include the complete captured event logs, PNG bytes, decoded
pixels, game fields and WRAM, VRAM, CGRAM, OAM and APURAM hashes.
Both paths were muted at 100 percent with clock throttle and no frame
skipping. The six runs logged 6 Waterbox mismatch warnings
and 12 X11 BadMatch reports. Repetition establishes consistency
in this environment. It cannot certify interchange with another host.

The [receipt](observed.json) includes the grants, requests and digests.
Use `python tools/parity/linux_x3_select_tasks.py --help` for private
capture and replay. Pair the three directories using `--verify` in the
order `some all later`. Rebuild the report from those directories with
`--write`. Retain all images, machine state and logs outside Git.
