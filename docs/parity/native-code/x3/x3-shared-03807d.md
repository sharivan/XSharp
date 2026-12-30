# X3 — Stage Select transfer requests from weapon ownership flags

X3 USA revision $00, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The three direct calls to $03:807D enqueue inline transfers in the byte-indexed $0600 buffer. The selector in A low chooses a directory word in data bank $06. A zero source count ends the list and publishes its new end at $00A5. Selector zero appends 56 bytes. Each of selectors one through eight appends 80. The per-weapon selector order is the inverse of the stage-to-weapon mapping in XSharp NativeStageExitRules. The first full-inventory visit can defer the separate selector zero request until countdown value 116.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 1 | Remaining bytes for the current source record. The ownership mask builder reuses the same address before the caller saves its result on the stack. | `03:809C`, `03:80BE`, `00:A49D`, `00:A4A3`, `00:A4AC`, `00:A4B4` |
| Low WRAM | $0001 | 1 | Scratch count produced alongside the bit mask and independent of the cached screen count. | `00:A49F`, `00:A4AE` |
| Low WRAM | $0002 | 1 | Unmasked input selector, written once by this service. Its high bit has no effect on the data loop. | `03:8084` |
| Low WRAM | $0010 | 2 | Low and high bytes of a pointer assembled from $06:9CB2. The indirect reads use DBR as the source bank. | `03:808D`, `03:8092`, `03:8098`, `03:80A8`, `03:80AF`, `03:80B7` |
| Low WRAM | $00A5 | 1 | Committed byte end of the $0600 inline queue. Read once before appending, updated once at the terminator, cleared by the consumer at exact equality. | `03:8094`, `03:80C4`, `08:827F`, `08:82C6`, `08:82CA` |
| Low WRAM | $00A4 | 1 | Independent byte end for the preceding external-source descriptors. | `08:8239`, `08:8276`, `08:827A` |
| Low WRAM | $00A6 | 2 | Word end for the subsequent queue. | `08:8453` |
| Record at $0600 plus start offset | +$00 | 1 | VRAM increment control $80. | `03:80A4`, `08:8290`, `08:8293` |
| Record at $0600 plus start offset | +$01 | 2 | Little-endian destination word taken from the source bytes after the count. | `03:80AA`, `03:80B1`, `08:8296`, `08:829C` |
| Record at $0600 plus start offset | +$03 | 1 | Payload length in bytes. It excludes the four-byte header. | `03:809E`, `08:82A2`, `08:82A5`, `08:82C0` |
| Record at $0600 plus start offset | +$04 | 1 | First inline byte of a variable-length payload. Both source and output cursors advance by one per byte. | `03:80B9`, `03:80BC`, `03:80BD`, `08:82AF` |
| Source record addressed by $06:($0010)+Y | +$00 | 1 | Nonzero byte count or a zero list terminator. Y stays on the terminator at return. | `03:8098`, `03:809A` |
| Source record addressed by $06:($0010)+Y | +$01 | 2 | The two address bytes are copied to the queue in the same order. | `03:80A8`, `03:80AF` |
| Source record addressed by $06:($0010)+Y | +$03 | 1 | First byte of a span as long as the count. The next count immediately follows this span. | `03:80B7`, `03:80C2` |
| Stage Select record at $1E58 | +$01 | 1 | Even phase displacement. Two schedules requests, four handles transition, six is optional, and ten enters active input. | `00:C208`, `00:C2F4`, `00:C33C`, `00:C388`, `00:C416` |
| Stage Select record at $1E58 | +$02 | 1 | Subordinate dispatch displacement. This belongs to the screen record because the request restores D. | `00:C2F6`, `00:C2FB`, `00:C317`, `00:C33E`, `00:C343`, `00:C356`, `00:C38F`, `00:C3A9`, `00:C3BC`, `00:C3F4`, `00:C40D`, `00:C418` |
| Stage Select record at $1E58 | +$03 | 1 | Secondary state byte cleared together with the first on phase changes. | `00:C2F8`, `00:C340`, `00:C38C`, `00:C41A` |
| Stage Select record at $1E58 | +$26 | 1 | Transition divider and later countdown. During the 120-update interval a pre-decrement 116 triggers selector zero. | `00:C352`, `00:C359`, `00:C360`, `00:C3A5`, `00:C3AC`, `00:C3B8`, `00:C3EA`, `00:C3F0`, `00:C3F7`, `00:C403`, `00:C409`, `00:C410` |
| Stage Select record at $1E58 | +$28 | 1 | Transition value published before increment. | `00:C34E`, `00:C362`, `00:C368` |
| Stage Select record at $1E58 | +$29 | 1 | Cursor offset, separate from a stream selector. Full inventory places $3F here. | `00:C2CA`, `00:C2DC` |
| Stage Select record at $1E58 | +$2C | 1 | Cached count at $1E84. The same counter helper previously addressed $002C under D zero. | `00:C2CC`, `03:8073`, `00:C304`, `00:C41D` |
| Low WRAM | $1FBC | 1 | Bit six of the first of eight ownership bytes at stride two, ending at $1FCA. The pause-exit lookup selects this same bit. | `03:8069`, `00:A4A5`, `00:CF0C`, `00:CF0F` |
| Low WRAM | $1FAE | 1 | One-based stage index for the separate pause-exit check. | `00:CEF4` |
| Low WRAM | $1FAF | 1 | Progression must be zero for deferred selector zero. Value four also participates in the stage-five pause-exit exception. | `00:C423`, `00:CF01` |
| Low WRAM | $1FB2 | 1 | Bit five records that the optional sequence was entered, before its delayed request. | `00:C428`, `00:C42B`, `00:C3A0` |
| Low WRAM | $09CE | 1 | First transfer inhibit operand on the ordinary display path. | `08:8303` |
| Low WRAM | $09D0 | 1 | Second inhibit operand, ORed before the branch. | `08:8306` |
| Data bank $06 | $9CB2 | 2 | First of nine verified same-bank pointers at a two-byte stride, chosen by the low seven selector bits. | `03:808A`, `03:808F` |
| Data bank $06 | $9C5E | 1 | First of eight selectors, one per ascending weapon bit. | `00:C327` |
| Data bank $06 | $9C76 | 1 | First of eight one-hot mask bytes. | `00:C320` |
| Task direct page | +$A0 | 1 | Scheduler displacement read relative to D after the per-slot request. | `00:8178`, `00:814B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:808B` | `B2 9C` | `06` | `06:9CB2` | `03:808A` | Low-byte address for the data-bank word directory. |
| `03:8090` | `B3 9C` | `06` | `06:9CB3` | `03:808F` | High-byte address for the same directory. |
| `06:9CB2` | `C4 9C` | `06` | `06:9CC4` | `03:808A` | Selector 0 has 4 records of 10 payload bytes. Terminator at 069CF8. The queue advances by 56 bytes. |
| `06:9CB4` | `F9 9C` | `06` | `06:9CF9` | `03:808A` | Selector 1 has 5 records of 12 payload bytes. Terminator at 069D44. The queue advances by 80 bytes. |
| `06:9CB6` | `45 9D` | `06` | `06:9D45` | `03:808A` | Selector 2 has 5 records of 12 payload bytes. Terminator at 069D90. The queue advances by 80 bytes. |
| `06:9CB8` | `91 9D` | `06` | `06:9D91` | `03:808A` | Selector 3 has 5 records of 12 payload bytes. Terminator at 069DDC. The queue advances by 80 bytes. |
| `06:9CBA` | `DD 9D` | `06` | `06:9DDD` | `03:808A` | Selector 4 has 5 records of 12 payload bytes. Terminator at 069E28. The queue advances by 80 bytes. |
| `06:9CBC` | `29 9E` | `06` | `06:9E29` | `03:808A` | Selector 5 has 5 records of 12 payload bytes. Terminator at 069E74. The queue advances by 80 bytes. |
| `06:9CBE` | `75 9E` | `06` | `06:9E75` | `03:808A` | Selector 6 has 5 records of 12 payload bytes. Terminator at 069EC0. The queue advances by 80 bytes. |
| `06:9CC0` | `C1 9E` | `06` | `06:9EC1` | `03:808A` | Selector 7 has 5 records of 12 payload bytes. Terminator at 069F0C. The queue advances by 80 bytes. |
| `06:9CC2` | `0D 9F` | `06` | `06:9F0D` | `03:808A` | Selector 8 has 5 records of 12 payload bytes. Terminator at 069F58. The queue advances by 80 bytes. |
| `00:C228` | `36 C2` | `00` | `00:C236` | `00:C20A` | Initialize the screen. |
| `00:C22A` | `FB C2` | `00` | `00:C2FB` | `00:C20A` | Prepare initial requests. |
| `00:C22C` | `43 C3` | `00` | `00:C343` | `00:C20A` | Advance entry transition. |
| `00:C22E` | `8F C3` | `00` | `00:C38F` | `00:C20A` | Run the optional delayed sequence. |
| `00:C230` | `33 C4` | `00` | `00:C433` | `00:C20A` | Empty phase. |
| `00:C232` | `34 C4` | `00` | `00:C434` | `00:C20A` | Process active input. |
| `00:C234` | `10 C5` | `00` | `00:C510` | `00:C20A` | Run exit steps. |
| `00:C237` | `41 88` | `00` | `00:8841` | `00:C236` | Clear working memory. |
| `00:C23F` | `63 80 03` | encoded | `03:8063` | `00:C23E` | This first count writes absolute $002C. |
| `00:C2BA` | `A6 26 7E` | encoded | `7E:26A6` | `00:C2B9` | Issue a setup request in WRAM. |
| `00:C2CD` | `63 80 03` | encoded | `03:8063` | `00:C2CC` | Count the eight flags at the current D, placing the result at $1E84. |
| `00:C2D5` | `BC 84 00` | encoded | `00:84BC` | `00:C2D4` | Send the partial-inventory setup request. |
| `00:C2E1` | `BC 84 00` | encoded | `00:84BC` | `00:C2E0` | Send the complete-inventory setup request. |
| `00:C300` | `04 C3` | `00` | `00:C304` | `00:C2FD` | Decide whether selector zero is needed immediately. |
| `00:C302` | `1A C3` | `00` | `00:C31A` | `00:C2FD` | Submit one request per owned slot. |
| `00:C30B` | `1D C4` | `00` | `00:C41D` | `00:C30A` | Test count, progression and previous visit. |
| `00:C312` | `7D 80 03` | encoded | `03:807D` | `00:C311` | Append four records totaling 56 bytes. The caller ignores queue registers and status. |
| `00:C31B` | `93 A4 00` | encoded | `00:A493` | `00:C31A` | Build a fresh ownership mask. The cached count alone does not identify the slots. |
| `00:C32B` | `7D 80 03` | encoded | `03:807D` | `00:C32A` | Queue five records totaling 80 bytes. X now points past the queue data and no longer holds the loop index. |
| `00:C32F` | `62 81` | `00` | `00:8162` | `00:C32E` | Request a scheduler yield before restoring the loop variables. The service itself performs no yield. |
| `00:C321` | `76 9C` | `06` | `06:9C76` | `00:C320` | One-hot mask table. The eight entries in order are $01 through $80 by successive left shifts. |
| `00:C328` | `5E 9C` | `06` | `06:9C5E` | `00:C327` | Weapon bit zero through seven maps to stage selectors 4, 1, 5, 6, 8, 3, 2 and 7. |
| `00:A499` | `9D A4` | `00` | `00:A49D` | `00:A498` | Call the short mask builder. |
| `00:CF17` | `2B 80 01` | encoded | `01:802B` | `00:CF16` | Submit a control request. |
| `00:CF09` | `BA BC` | `06` | `06:BCBA` | `00:CF08` | Stage-indexed byte table. Stages one through eight yield offsets 2, 12, 10, 0, 4, 6, 14 and 8. |
| `00:C348` | `4C C3` | `00` | `00:C34C` | `00:C345` | Start at transition value one. |
| `00:C34A` | `59 C3` | `00` | `00:C359` | `00:C345` | Advance every second update. |
| `00:C37E` | `1D C4` | `00` | `00:C41D` | `00:C37D` | Evaluate the predicate a second time. The earlier decision is not stored as a separate latch. |
| `00:C394` | `9E C3` | `00` | `00:C39E` | `00:C391` | Set the visit flag and start the first delay. |
| `00:C396` | `AC C3` | `00` | `00:C3AC` | `00:C391` | Count down from 80. |
| `00:C398` | `BF C3` | `00` | `00:C3BF` | `00:C391` | Run the 60-update interval. |
| `00:C39A` | `F7 C3` | `00` | `00:C3F7` | `00:C391` | Queue selector zero during the 120-update interval. |
| `00:C39C` | `10 C4` | `00` | `00:C410` | `00:C391` | Finish the last 80 updates. |
| `00:C3B3` | `2B 80 01` | encoded | `01:802B` | `00:C3B2` | Issue the transition control request. |
| `00:C3E3` | `2B 80 01` | encoded | `01:802B` | `00:C3E2` | Issue a control request on an even timer. |
| `00:C3E7` | `E9 86 03` | encoded | `03:86E9` | `00:C3E6` | Call the companion effect allocator. |
| `00:C400` | `7D 80 03` | encoded | `03:807D` | `00:C3FF` | On the fifth update of this step, append the same 56 bytes as the immediate request. |
| `00:868E` | `91 86` | `00` | `00:8691` | `00:868D` | This long-call wrapper invokes the paired-byte writer without changing D. |
| `00:869A` | `9A 8D` | `06` | `06:8D9A` | `00:8699` | Different word directory for the paired-byte writer. |
| `00:869F` | `9B 8D` | `06` | `06:8D9B` | `00:869E` | High byte of the alternate word directory. |
| `00:802C` | `00 80` | `08` | `08:8000` | `00:802B` | Source base of the wordwise boot copy in DBR eight. |
| `00:802F` | `00 20 7E` | encoded | `7E:2000` | `00:802E` | WRAM execution base for the relocated interrupt code. |
| `00:803F` | `75 80` | `06` | `06:8075` | `00:803E` | Twelve bytes of stubs read in bank six. |
| `06:8076` | `00 20 7E` | encoded | `7E:2000` | `00:803E` | The first copied JML has this long target. Its opcode is at $06:8075. |
| `00:FFEA` | `F3 1F` | `00` | `00:1FF3` | `00:8041` | Native NMI vector points at the first installed stub. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | Dispatch the display pass at runtime $7E:22E0. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Offset zero sets up timers before the transfer gate. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Offset two goes straight to the gate. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Offset four runs the transfer pass directly. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Run the display setup routine at runtime $7E:2043. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Invoke the transfer service at runtime $7E:219D. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Call the same setup routine. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Invoke $7E:219D without the preceding inhibit test. |
| `08:81A2` | `36 22` | `7E` | `7E:2236` | `08:81A1` | Otherwise jump to runtime $7E:2236 for queue processing. |
| `08:8237` | `D6 25` | `7E` | `7E:25D6` | `08:8236` | Call the probe at $7E:25D6. |
| `08:82CD` | `4E 24` | `7E` | `7E:244E` | `08:82CC` | Tail-jump to runtime $7E:244E, a different queue with a word cursor. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9C5E` | `031C5E` | `00:C327` | 8 | 1 | 1 | 8 | With DBR=$06, X=0..7 selects stage IDs 4, 1, 5, 6, 8, 3, 2, 7 on set bits only. The inverse order matches the one-based X3WeaponSlots in NativeStageExitRules.cs. |
| `06:9C76` | `031C76` | `00:C320` | 8 | 1 | 1 | 8 | DBR=$06. All eight iterations read one-hot bytes, including absent weapons. The first also serves as the high byte of the reward word read at $00:A682 for stage 8. |
| `06:BCBB` | `033CBB` | `00:CF08` | 8 | 1 | 1 | 8 | Operand `06:BCBA`, first byte index 1. Stage 1..8 in X. The inverse byte displacement indexes $1FBC. All eight equal the second table at $06:9C6E. Stage five variant four returns before this load. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:807D

Normalize the register widths, install direct page zero and read a same-data-bank pointer.

```asm
; Source    M   X   Instruction       Interpretation
03:807D   8   8   SEP #$30          ; Set M and X for byte operations. The three callers already use byte registers.
03:807F   8   8   PHD               ; Save the Stage Select direct page.
03:8080   8   8   PEA $0000
03:8083   8   8   PLD               ; Install D zero. Neither DBR nor the program bank is changed.
03:8084   8   8   STA $02           ; Keep a copy of the unmasked input in $0002. This routine does not read it back.
03:8086   8   8   AND #$7F          ; Ignore bit seven for indexing.
03:8088   8   8   ASL A             ; Double the low seven bits. The outgoing carry must be clear.
03:8089   8   8   TAY
03:808A   8   8   LDA $9CB2,Y       ; Fetch the low byte of the selected word from data bank $06.
03:808D   8   8   STA $10
03:808F   8   8   LDA $9CB3,Y       ; Fetch its high byte at the adjacent address.
03:8092   8   8   STA $11
03:8094   8   8   LDX $A5           ; Start at the previously published end. The caller need not begin with an empty queue.
03:8096   8   8   LDY #$00          ; Reset the source index only.
```

### 03:8098

Convert each count, address and byte sequence into one four-byte header followed by inline data.

```asm
; Source    M   X   Instruction       Interpretation
03:8098   8   8   LDA ($10),Y       ; Read one byte from DBR at the address in $0010 plus byte Y.
03:809A   8   8   BEQ $03:80C4      ; Zero terminates the entire stream without writing a queue header.
03:809C   8   8   STA $00           ; Keep the nonzero count for the byte loop.
03:809E   8   8   STA $0603,X       ; Write the count to queue byte three before filling the first three bytes.
03:80A1   8   8   INY
03:80A2   8   8   LDA #$80
03:80A4   8   8   STA $0600,X       ; Write control $80 at the record start.
03:80A7   8   8   INX
03:80A8   8   8   LDA ($10),Y       ; Fetch the low destination byte.
03:80AA   8   8   STA $0600,X       ; Write it at record offset one.
03:80AD   8   8   INY
03:80AE   8   8   INX
03:80AF   8   8   LDA ($10),Y       ; Fetch the high destination byte.
03:80B1   8   8   STA $0600,X       ; Write it at offset two.
03:80B4   8   8   INY
03:80B5   8   8   INX               ; Advance X to the count field.
03:80B6   8   8   INX               ; Skip the count already stored there.
03:80B7   8   8   LDA ($10),Y       ; Read the next inline byte.
03:80B9   8   8   STA $0600,X       ; Append it at record offset four or later.
03:80BC   8   8   INY               ; Advance the byte source index.
03:80BD   8   8   INX               ; Advance the byte output index.
03:80BE   8   8   DEC $00           ; Decrement the local count only after copying a byte.
03:80C0   8   8   BNE $03:80B7      ; Repeat exactly the original nonzero byte count.
03:80C2   8   8   BRA $03:8098      ; Continue at the next source header. No additional padding is written.
```

### 03:80C4

Return the updated queue boundary and restore the original direct page.

```asm
; Source    M   X   Instruction       Interpretation
03:80C4   8   8   STX $A5           ; Publish X once after the terminating zero. At this point A low is zero, Y is the byte displacement of the terminator and carry is still clear.
03:80C6   8   8   PLD               ; Restore D. PLD sets N and Z from the restored sixteen-bit direct page, so a zero A does not guarantee Z on return.
03:80C7   8   8   RTL               ; RTL leaves M and X in byte mode. No incoming register save other than D is undone.
```

### 00:C203

Stage Select temporarily installs its own direct page for phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C203   8   8   PHD               ; Preserve the outer D.
00:C204   8   8   PEA $1E58
00:C207   8   8   PLD               ; Set D to $1E58.
00:C208   8   8   LDX $01           ; Use an even phase byte directly as an offset.
00:C20A   8   8   JSR ($C228,X)     ; Program-bank indexed JSR uses the $00:C228 table.
00:C20D   8   8   PLD               ; Restore caller D after the phase returns.
```

### 00:C236

Distinguish the first ownership count from the one used by the request gates.

```asm
; Source    M   X   Instruction       Interpretation
00:C236   8   8   JSR $8841         ; Clear working memory.
00:C239   8   8   PHD               ; Preserve the screen record D.
00:C23A   8   8   PEA $0000
00:C23D   8   8   PLD               ; Switch to D zero.
00:C23E   8   8   JSL $038063       ; This first count writes absolute $002C.
```

### 00:C286

Return to the screen record after the initial setup calls.

```asm
; Source    M   X   Instruction       Interpretation
00:C286   8   8   PLD               ; Restore D=$1E58.
00:C287   8   8   REP #$10          ; Widen indices for intervening setup calls.
```

### 00:C2AE

Read saved selection and recompute ownership in the screen record.

```asm
; Source    M   X   Instruction       Interpretation
00:C2AE   8  16   SEP #$10          ; Return indices to byte mode.
00:C2B0   8   8   LDA #$04
00:C2B2   8   8   STA $1F23
00:C2B5   8   8   LDA #$02
00:C2B7   8   8   LDX #$00
00:C2B9   8   8   JSL $7E26A6       ; Issue a setup request in WRAM.
00:C2BD   8   8   LDA #$01
00:C2BF   8   8   STA $7F4C
00:C2C2   8   8   LDA #$09
00:C2C4   8   8   STA $00CF
00:C2C7   8   8   LDA $1FD6
00:C2CA   8   8   STA $29           ; Restore the retained cursor.
00:C2CC   8   8   JSL $038063       ; Count the eight flags at the current D, placing the result at $1E84.
00:C2D0   8   8   BEQ $00:C2DA      ; The final CMP in the helper sets Z for exactly eight.
00:C2D2   8   8   LDA #$1D
00:C2D4   8   8   JSL $0084BC       ; Send the partial-inventory setup request.
00:C2D8   8   8   BRA $00:C2E4      ; Join initialization after the complete-inventory branch.
```

### 00:C2DA

Full inventory overrides the cursor before starting phase two.

```asm
; Source    M   X   Instruction       Interpretation
00:C2DA   8   8   LDA #$3F
00:C2DC   8   8   STA $29           ; Set cursor offset $3F.
00:C2DE   8   8   LDA #$23
00:C2E0   8   8   JSL $0084BC       ; Send the complete-inventory setup request.
00:C2E4   8   8   LDA #$FF
00:C2E6   8   8   STA $2A           ; Seed the prior cursor byte with $FF.
00:C2E8   8   8   STZ $2E
00:C2EA   8   8   STZ $2B
00:C2EC   8   8   STZ $1F57
00:C2EF   8   8   STZ $1F58
00:C2F2   8   8   LDA #$02
00:C2F4   8   8   STA $01           ; Select phase two.
00:C2F6   8   8   STZ $02           ; Clear the two nested state bytes.
00:C2F8   8   8   STZ $03
00:C2FA   8   8   RTS
```

### 03:8063

Count bit six in eight distinct ownership bytes, two bytes apart.

```asm
; Source    M   X   Instruction       Interpretation
03:8063   8   8   SEP #$30          ; Use byte widths.
03:8065   8   8   LDA #$00          ; Start the count at zero.
03:8067   8   8   LDX #$0E          ; First index is fourteen.
03:8069   8   8   BIT $1FBC,X       ; In byte mode BIT copies the tested ownership bit to V.
03:806C   8   8   BVC $03:806F      ; Skip the increment when V is clear.
03:806E   8   8   INC A
03:806F   8   8   DEX               ; Step back by two.
03:8070   8   8   DEX
03:8071   8   8   BPL $03:8069      ; Stop after processing index zero.
03:8073   8   8   STA $2C           ; Store the result relative to incoming D.
03:8075   8   8   CMP #$08          ; Set Z for eight and C for at least eight. The count cannot exceed eight in this loop.
03:8077   8   8   RTL
```

### 00:C2FB

Second phase dispatch uses substate offsets zero and two.

```asm
; Source    M   X   Instruction       Interpretation
00:C2FB   8   8   LDX $02
00:C2FD   8   8   JMP ($C300,X)     ; Use the unscaled byte as the word-table offset.
```

### 00:C304

Supplied site one. The common request requires a full inventory and a rejected first-visit gate.

```asm
; Source    M   X   Instruction       Interpretation
00:C304   8   8   LDA $2C
00:C306   8   8   CMP #$08
00:C308   8   8   BCC $00:C315      ; Unsigned counts below eight bypass selector zero entirely.
00:C30A   8   8   JSR $C41D         ; Test count, progression and previous visit.
00:C30D   8   8   BCS $00:C315      ; Carry set defers selector zero to the optional sequence.
00:C30F   8   8   LDA #$00          ; Select the common stream when carry is clear.
00:C311   8   8   JSL $03807D       ; Append four records totaling 56 bytes. The caller ignores queue registers and status.
00:C315   8   8   LDA #$02          ; All three branches reach this constant load.
00:C317   8   8   STA $02           ; Store substate two through the restored screen D.
00:C319   8   8   RTS
```

### 00:C31A

Supplied site two. Scan the ownership mask from bit zero to bit seven.

```asm
; Source    M   X   Instruction       Interpretation
00:C31A   8   8   JSL $00A493       ; Build a fresh ownership mask. The cached count alone does not identify the slots.
00:C31E   8   8   LDX #$00          ; Start at bit zero.
00:C320   8   8   BIT $9C76,X       ; BIT tests the mask in A against the corresponding one-hot table byte.
00:C323   8   8   BEQ $00:C333      ; Skip missing bits without requesting work or yielding here.
00:C325   8   8   PHA               ; Save the mask on the stack.
00:C326   8   8   PHX               ; Save the byte loop index too.
00:C327   8   8   LDA $9C5E,X       ; Read a one-based stage selector for the owned weapon slot.
00:C32A   8   8   JSL $03807D       ; Queue five records totaling 80 bytes. X now points past the queue data and no longer holds the loop index.
00:C32E   8   8   JSR $8162         ; Request a scheduler yield before restoring the loop variables. The service itself performs no yield.
00:C331   8   8   PLX               ; Restore the previous index.
00:C332   8   8   PLA               ; Restore the mask, discarding the returned A.
00:C333   8   8   CPX #$07
00:C335   8   8   BEQ $00:C33A      ; Test index seven after handling it, including when absent.
00:C337   8   8   INX
00:C338   8   8   BRA $00:C320      ; Loop over the remaining bits.
```

### 00:C33A

After all eight tests select phase four.

```asm
; Source    M   X   Instruction       Interpretation
00:C33A   8   8   LDA #$04
00:C33C   8   8   STA $01           ; Advance even when the ownership mask was zero.
00:C33E   8   8   STZ $02           ; Reset the nested states.
00:C340   8   8   STZ $03
00:C342   8   8   RTS
```

### 00:A493

Long-call wrapper for the mask builder.

```asm
; Source    M   X   Instruction       Interpretation
00:A493   8   8   PHD
00:A494   8   8   PEA $0000
00:A497   8   8   PLD               ; Use direct page zero for both mask and temporary count.
00:A498   8   8   JSR $A49D         ; Call the short mask builder.
00:A49B   8   8   PLD               ; Restore the screen D. Its N and Z replace the compare result, while carry survives.
00:A49C   8   8   RTL
```

### 00:A49D

Build an eight-bit mask from ownership rows at $1FBC plus twice the slot index.

```asm
; Source    M   X   Instruction       Interpretation
00:A49D   8   8   STZ $00           ; Clear both scratch bytes.
00:A49F   8   8   STZ $01
00:A4A1   8   8   LDX #$0E          ; Visit the last slot first.
00:A4A3   8   8   ASL $00           ; Shift earlier results up one bit.
00:A4A5   8   8   BIT $1FBC,X       ; V receives bit six of the current row.
00:A4A8   8   8   BVC $00:A4B0      ; A clear bit leaves the new low bit zero.
00:A4AA   8   8   LDA #$01
00:A4AC   8   8   TSB $00           ; Set the low mask bit.
00:A4AE   8   8   INC $01           ; Count the owned row.
00:A4B0   8   8   DEX
00:A4B1   8   8   DEX
00:A4B2   8   8   BPL $00:A4A3      ; Repeat through index zero. Row $1FBC becomes mask bit zero.
00:A4B4   8   8   LDA $00           ; Return the entire mask in A.
00:A4B6   8   8   CMP #$FF          ; Carry is set only for $FF. The caller uses the mask instead.
00:A4B8   8   8   RTS
```

### 00:CEF4

Independent pause-exit check corroborates stage-to-slot indexing in XSharp.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF4   8   8   LDX $1FAE
00:CEF7   8   8   BEQ $00:CF14      ; Reject stage zero.
00:CEF9   8   8   CPX #$09
00:CEFB   8   8   BCS $00:CF14      ; Reject stages nine and above.
00:CEFD   8   8   CPX #$05
00:CEFF   8   8   BNE $00:CF08      ; Only stage five has the extra test here.
00:CF01   8   8   LDA $1FAF
00:CF04   8   8   CMP #$04
00:CF06   8   8   BEQ $00:CF14      ; Reject progression value four on that stage.
00:CF08   8   8   LDA $BCBA,X       ; Stage one indexes the second byte at $06:BCBB. Each entry is an even byte displacement.
00:CF0B   8   8   TAX
00:CF0C   8   8   LDA $1FBC,X       ; Read the same ownership field consumed by both Stage Select loops.
00:CF0F   8   8   AND #$40          ; Isolate bit six.
00:CF11   8   8   BEQ $00:CF14      ; A clear bit rejects exit.
00:CF13   8   8   RTS               ; Return the nonzero bit on success.
```

### 00:CF14

Rejected pause exit.

```asm
; Source    M   X   Instruction       Interpretation
00:CF14   8   8   LDA #$5A
00:CF16   8   8   JSL $01802B       ; Submit a control request.
00:CF1A   8   8   LDA #$00          ; Return zero.
00:CF1C   8   8   RTS
```

### 00:C343

Select the transition initializer or countdown step.

```asm
; Source    M   X   Instruction       Interpretation
00:C343   8   8   LDX $02
00:C345   8   8   JMP ($C348,X)     ; Use the even substate byte.
```

### 00:C34C

Initialize the transition.

```asm
; Source    M   X   Instruction       Interpretation
00:C34C   8   8   LDA #$01
00:C34E   8   8   STA $28           ; First published value is one.
00:C350   8   8   LDA #$02
00:C352   8   8   STA $26           ; Seed the two-update divider.
00:C354   8   8   LDA #$02
00:C356   8   8   STA $02           ; Enter substate two.
00:C358   8   8   RTS
```

### 00:C359

Wait for expiry before publishing a new transition value.

```asm
; Source    M   X   Instruction       Interpretation
00:C359   8   8   DEC $26
00:C35B   8   8   BEQ $00:C35E      ; Zero enters the publish step.
00:C35D   8   8   RTS               ; Otherwise return.
```

### 00:C35E

Publish values one through fifteen before deciding on the optional sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:C35E   8   8   LDA #$02
00:C360   8   8   STA $26           ; Reload two before publication.
00:C362   8   8   LDA $28
00:C364   8   8   STA $00B4         ; Write the current value.
00:C367   8   8   INC A
00:C368   8   8   STA $28           ; Save its incremented successor.
00:C36A   8   8   CMP #$10
00:C36C   8   8   BCS $00:C36F      ; Enter the decision when the next value reaches sixteen.
00:C36E   8   8   RTS
```

### 00:C36F

Recheck the gate after the transition.

```asm
; Source    M   X   Instruction       Interpretation
00:C36F   8   8   PHD
00:C370   8   8   PEA $0D98
00:C373   8   8   PLD               ; Temporarily address $0D98.
00:C374   8   8   STZ $34
00:C376   8   8   LDA #$FF
00:C378   8   8   STA $35
00:C37A   8   8   PLD               ; Restore the screen record.
00:C37B   8   8   STZ $26           ; Clear its divider.
00:C37D   8   8   JSR $C41D         ; Evaluate the predicate a second time. The earlier decision is not stored as a separate latch.
00:C380   8   8   BCC $00:C386      ; Carry clear skips the optional sequence.
00:C382   8   8   LDA #$06          ; Choose phase six if carry is set.
00:C384   8   8   BRA $00:C388      ; Join the common phase write.
```

### 00:C386

Commit either optional or active phase.

```asm
; Source    M   X   Instruction       Interpretation
00:C386   8   8   LDA #$0A          ; Choose active phase $0A on rejection.
00:C388   8   8   STA $01           ; Store the phase and reset both nested states.
00:C38A   8   8   STZ $02
00:C38C   8   8   STZ $03
00:C38E   8   8   RTS
```

### 00:C41D

The shared gate returns carry set only for the first full-inventory visit at progression zero.

```asm
; Source    M   X   Instruction       Interpretation
00:C41D   8   8   LDA $2C
00:C41F   8   8   CMP #$08
00:C421   8   8   BNE $00:C431      ; Require exactly eight.
00:C423   8   8   LDA $1FAF
00:C426   8   8   BNE $00:C431      ; Require zero progression.
00:C428   8   8   LDA $1FB2
00:C42B   8   8   BIT #$20          ; Test bit five of the persistent visit flags.
00:C42D   8   8   BNE $00:C431      ; A previous visit bypasses the sequence.
00:C42F   8   8   SEC               ; Return carry set.
00:C430   8   8   RTS
```

### 00:C431

All rejections clear carry.

```asm
; Source    M   X   Instruction       Interpretation
00:C431   8   8   CLC               ; Both callers branch on this explicit result.
00:C432   8   8   RTS
```

### 00:C38F

Optional phase contains five timed steps.

```asm
; Source    M   X   Instruction       Interpretation
00:C38F   8   8   LDX $02
00:C391   8   8   JMP ($C394,X)     ; Use substate zero, two, four, six or eight.
```

### 00:C39E

The visit flag is set before the delayed request occurs.

```asm
; Source    M   X   Instruction       Interpretation
00:C39E   8   8   LDA #$20
00:C3A0   8   8   TSB $1FB2         ; Set bit five without clearing adjacent flags.
00:C3A3   8   8   LDA #$50
00:C3A5   8   8   STA $26           ; Start at eighty.
00:C3A7   8   8   LDA #$02
00:C3A9   8   8   STA $02           ; Select the next step.
00:C3AB   8   8   RTS
```

### 00:C3AC

Countdown from eighty.

```asm
; Source    M   X   Instruction       Interpretation
00:C3AC   8   8   DEC $26
00:C3AE   8   8   BNE $00:C3BE      ; Only zero advances the step.
00:C3B0   8   8   LDA #$48
00:C3B2   8   8   JSL $01802B       ; Issue the transition control request.
00:C3B6   8   8   LDA #$3C
00:C3B8   8   8   STA $26           ; Seed the next sixty updates.
00:C3BA   8   8   LDA #$04
00:C3BC   8   8   STA $02           ; Select substate four.
00:C3BE   8   8   RTS
```

### 00:C3BF

Use bit one of the current countdown to choose between two word writes and two clears.

```asm
; Source    M   X   Instruction       Interpretation
00:C3BF   8   8   LDA $26
00:C3C1   8   8   BIT #$02          ; Test the byte before widening A.
00:C3C3   8   8   REP #$20
00:C3C5  16   8   BEQ $00:C3D2      ; REP preserves Z from BIT.
00:C3C7  16   8   LDA #$0002
00:C3CA  16   8   STA $00B7         ; The set path writes two to both words.
00:C3CD  16   8   STA $00BB
00:C3D0  16   8   BRA $00:C3D8      ; Join at the width reset.
```

### 00:C3D2

Reset the word pair or rejoin here, then count down from sixty.

```asm
; Source    M   X   Instruction       Interpretation
00:C3D2  16   8   STZ $00B7         ; Clear both words when bit one was clear.
00:C3D5  16   8   STZ $00BB
00:C3D8  16   8   SEP #$20          ; Normalize A to byte width.
00:C3DA   8   8   LDA $26
00:C3DC   8   8   AND #$01
00:C3DE   8   8   BNE $00:C3EA      ; Odd timer values bypass both requests.
00:C3E0   8   8   LDA #$23
00:C3E2   8   8   JSL $01802B       ; Issue a control request on an even timer.
00:C3E6   8   8   JSL $0386E9       ; Call the companion effect allocator.
00:C3EA   8   8   DEC $26
00:C3EC   8   8   BNE $00:C3F6      ; Return while the decremented timer is nonzero.
00:C3EE   8   8   LDA #$78
00:C3F0   8   8   STA $26           ; Set the next count to $78, decimal 120.
00:C3F2   8   8   LDA #$06
00:C3F4   8   8   STA $02           ; Enter substate six.
00:C3F6   8   8   RTS
```

### 00:C3F7

Supplied site three. The delayed selector zero trigger is an equality check before decrement.

```asm
; Source    M   X   Instruction       Interpretation
00:C3F7   8   8   LDA $26
00:C3F9   8   8   CMP #$74          ; Test for $74, decimal 116.
00:C3FB   8   8   BNE $00:C403      ; Skip on any other value.
00:C3FD   8   8   LDA #$00          ; Load selector zero.
00:C3FF   8   8   JSL $03807D       ; On the fifth update of this step, append the same 56 bytes as the immediate request.
00:C403   8   8   DEC $26           ; Decrement the screen timer through restored D, ignoring the queue result. The trigger update leaves 115.
00:C405   8   8   BNE $00:C40F      ; Wait until zero.
00:C407   8   8   LDA #$50
00:C409   8   8   STA $26           ; Seed the final eighty updates.
00:C40B   8   8   LDA #$08
00:C40D   8   8   STA $02           ; Select substate eight.
00:C40F   8   8   RTS
```

### 00:C410

Return to the active input phase on final expiry.

```asm
; Source    M   X   Instruction       Interpretation
00:C410   8   8   DEC $26
00:C412   8   8   BNE $00:C41C      ; Remain in this step until zero.
00:C414   8   8   LDA #$0A
00:C416   8   8   STA $01           ; Set phase $0A.
00:C418   8   8   STZ $02           ; Clear both subordinate bytes.
00:C41A   8   8   STZ $03
00:C41C   8   8   RTS
```

### 00:8162

The per-weapon caller requests a one-count yield after every appended list.

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Push the current X and Y above the saved loop state.
00:8163   8   8   PHY
00:8164   8   8   PHP               ; Save status.
00:8165   8   8   REP #$20
00:8167  16   8   SEP #$10
00:8169  16   8   LDA #$0102        ; Combine wait state two and countdown one.
00:816C  16   8   BRA $00:8178      ; Branch to the shared stack save.
```

### 00:8178

This scheduler entry uses the incoming D.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0           ; The offset is read relative to current D. The preceding queue call restored D=$1E58.
00:817A  16   8   STA $30,X         ; Store the task status and countdown through the same page.
00:817C  16   8   TSC               ; Read the stack pointer.
00:817D  16   8   STA $34,X         ; Save it with the descriptor.
00:817F  16   8   SEP #$30
00:8181   8   8   BRA $00:811B      ; Branch to the scan of later slots.
```

### 00:814B

On a resumed task the saved stack precedes the register pulls.

```asm
; Source    M   X   Instruction       Interpretation
00:814B   8   8   STX $A0           ; Publish the task offset.
00:814D   8   8   LDA #$03
00:814F   8   8   STA $30,X
00:8151   8   8   REP #$30
00:8153  16  16   LDA $34,X         ; Read the saved stack.
00:8155  16  16   TCS               ; Restore S.
00:8156  16  16   PLP               ; Pull status to restore the saved widths.
```

### 00:8157

Continuation for byte indices.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   PLY               ; Restore the scheduler-saved registers.
00:8158   8   8   PLX
00:8159   8   8   RTS               ; The separate loop state is then pulled at $C331 and $C332.
```

### 00:868D

Compare a different producer of the same inline queue format.

```asm
; Source    M   X   Instruction       Interpretation
00:868D   8   8   JSR $8691         ; This long-call wrapper invokes the paired-byte writer without changing D.
00:8690   8   8   RTL               ; Return via RTL.
```

### 00:8691

The paired-byte writer uses a separate directory and expands each source item into two output bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:8691   8   8   SEP #$30          ; Use byte mode.
00:8693   8   8   STA $02           ; Preserve the input for a later sign test.
00:8695   8   8   AND #$7F          ; Mask off the high selector bit for indexing.
00:8697   8   8   ASL A
00:8698   8   8   TAY
00:8699   8   8   LDA $8D9A,Y       ; Read the alternate directory.
00:869C   8   8   STA $10
00:869E   8   8   LDA $8D9B,Y
00:86A1   8   8   STA $11
00:86A3   8   8   LDX $A5           ; Load the queue end relative to the caller page.
00:86A5   8   8   LDY #$00
00:86A7   8   8   LDA ($10),Y
00:86A9   8   8   BEQ $00:86F2      ; Zero terminates here too.
00:86AB   8   8   STA $00
00:86AD   8   8   ASL A             ; Double the item count for the output length.
00:86AE   8   8   STA $0603,X
00:86B1   8   8   INY
00:86B2   8   8   LDA ($10),Y
00:86B4   8   8   STA $01           ; Save a shared second byte for the whole group.
00:86B6   8   8   INY
00:86B7   8   8   LDA #$80
00:86B9   8   8   STA $0600,X       ; Write control $80.
00:86BC   8   8   INX
00:86BD   8   8   LDA ($10),Y
00:86BF   8   8   STA $0600,X
00:86C2   8   8   INY
00:86C3   8   8   INX
00:86C4   8   8   LDA ($10),Y
00:86C6   8   8   STA $0600,X
00:86C9   8   8   INY
00:86CA   8   8   INX
00:86CB   8   8   INX
00:86CC   8   8   LDA $02           ; Read back the unmasked selector.
00:86CE   8   8   BMI $00:86E3      ; A negative byte chooses zero-fill.
00:86D0   8   8   LDA ($10),Y
00:86D2   8   8   STA $0600,X       ; Copy a source byte.
00:86D5   8   8   INY
00:86D6   8   8   INX
00:86D7   8   8   LDA $01
00:86D9   8   8   STA $0600,X       ; Pair it with the saved shared byte.
00:86DC   8   8   INX
00:86DD   8   8   DEC $00
00:86DF   8   8   BNE $00:86D0      ; Repeat until the count expires.
00:86E1   8   8   BRA $00:86A7      ; Read the next group.
```

### 00:86E3

High-bit mode skips each source item and writes two zero bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:86E3   8   8   STZ $0600,X       ; Clear the first output byte.
00:86E6   8   8   INY               ; Still advance the source index.
00:86E7   8   8   INX
00:86E8   8   8   STZ $0600,X       ; Clear the second output byte.
00:86EB   8   8   INX
00:86EC   8   8   DEC $00
00:86EE   8   8   BNE $00:86E3      ; Repeat for the remaining items.
00:86F0   8   8   BRA $00:86A7      ; Return to the header check.
```

### 00:86F2

End the paired-byte list.

```asm
; Source    M   X   Instruction       Interpretation
00:86F2   8   8   STX $A5           ; Store the same queue end when D is zero.
00:86F4   8   8   RTS               ; Return to the short caller or long wrapper.
```

### 00:801A

Boot relocates the code that later consumes the queue.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Select data bank $08 to read the ROM image.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$8623
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE
00:802A  16  16   TAX               ; Begin with even offset $0622.
00:802B  16  16   LDA $8000,X       ; Read the word from $08:8000 plus the descending offset.
00:802E  16  16   STA $7E2000,X     ; Write the matching word to $7E:2000 plus that offset.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Repeat through offset zero, covering $624 bytes.
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Select data bank $06 for register mirrors and data directories.
00:803C   8   8   LDX #$0B
00:803E   8   8   LDA $8075,X       ; Read twelve bytes from the interrupt-stub area.
00:8041   8   8   STA $1FF3,X       ; Install them at $1FF3 through $1FFE.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E
```

### 08:8000

NMI at runtime $7E:2000. The listing uses the copied ROM source addresses.

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Widen A, X and Y and clear decimal mode before any width-dependent operation.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD               ; Preserve interrupted D and DBR.
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Set D zero.
08:800B  7E:200B  16  16   SEP #$30          ; Use byte registers.
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; Install DBR six for the low memory mirrors.
08:8011  7E:2011   8   8   STZ $1E18
08:8014  7E:2014   8   8   INC $09CF
08:8017  7E:2017   8   8   LDA $4210
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100
08:8024  7E:2024   8   8   JSR $22E0         ; Dispatch the display pass at runtime $7E:22E0.
```

### 08:82E0

Select the display path with a byte displacement in the WRAM copy.

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04          ; Default to offset four.
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; Nonzero $09D5 takes that default.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1         ; Otherwise load the offset from $09D1.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; Index the table copied into $7E:22F2.
```

### 08:82F8

Normal display path conditionally runs the transfer service.

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2         ; Reset the display phase before timer programming.
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209
08:8303  7E:2303   8   8   LDA $09CE         ; Offset two rejoins the test here.
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; If either inhibit byte is set the transfer service is bypassed.
08:830B  7E:230B   8   8   JSR $2043         ; Run the display setup routine at runtime $7E:2043.
08:830E  7E:230E   8   8   JSR $219D         ; Invoke the transfer service at runtime $7E:219D.
```

### 08:8332

Display offset two.

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; Reuse the normal gate without timer setup.
```

### 08:833F

Alternate display path.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; Call the same setup routine.
08:8342  7E:2342   8   8   JSR $219D         ; Invoke $7E:219D without the preceding inhibit test.
```

### 08:819D

Earlier fixed-source work can precede both queues.

Executed from `7E:219D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:819D  7E:219D   8   8   LDA $A3           ; Test the fixed-source request bits.
08:819F  7E:219F   8   8   BNE $08:81A4      ; Nonzero runs that work first.
08:81A1  7E:21A1   8   8   JMP $2236         ; Otherwise jump to runtime $7E:2236 for queue processing.
```

### 08:8234

Earlier descriptor queue and transition to the inline queue.

Executed from `7E:2234` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8234  7E:2234   8   8   SEP #$30          ; Restore byte widths after earlier fixed-source work.
08:8236  7E:2236   8   8   JSR $25D6         ; Call the probe at $7E:25D6.
08:8239  7E:2239   8   8   LDA $A4           ; Test the separate external-source list.
08:823B  7E:223B   8   8   BEQ $08:827F      ; An empty list goes directly to the $A5 test.
08:823D  7E:223D   8   8   LDA #$18
08:823F  7E:223F   8   8   STA $4301
08:8242  7E:2242   8   8   LDA #$01
08:8244  7E:2244   8   8   STA $4300
08:8247  7E:2247   8   8   LDX #$00          ; Start the external queue at byte zero.
```

### 08:8249

External descriptors use eight bytes each before entering the inline queue.

Executed from `7E:2249` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8249  7E:2249   8   8   LDA $0500,X
08:824C  7E:224C   8   8   STA $2115
08:824F  7E:224F   8   8   REP #$21          ; Use word A and clear carry while keeping byte X.
08:8251  7E:2251  16   8   LDA $0501,X
08:8254  7E:2254  16   8   STA $2116         ; Set the destination word.
08:8257  7E:2257  16   8   LDA $0503,X
08:825A  7E:225A  16   8   STA $4305         ; Write the count word.
08:825D  7E:225D  16   8   LDA $0505,X
08:8260  7E:2260  16   8   STA $4302         ; Set the source offset.
08:8263  7E:2263  16   8   SEP #$20
08:8265  7E:2265   8   8   LDA $0507,X
08:8268  7E:2268   8   8   STA $4304         ; Set the source bank.
08:826B  7E:226B   8   8   LDA #$01
08:826D  7E:226D   8   8   STA $420B         ; Start channel zero.
08:8270  7E:2270   8   8   TXA
08:8271  7E:2271   8   8   ADC #$08          ; Advance by eight.
08:8273  7E:2273   8   8   BCS $08:8273      ; Carry branches to the same instruction.
08:8275  7E:2275   8   8   TAX
08:8276  7E:2276   8   8   CPX $A4
08:8278  7E:2278   8   8   BNE $08:8249      ; Continue until X equals the external end byte.
08:827A  7E:227A   8   8   STZ $A4           ; Clear that end byte.
08:827C  7E:227C   8   8   STZ $1F38
```

### 08:827F

Inline queue consumer executes at $7E:227F. It uses the published end offset to delimit records.

Executed from `7E:227F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827F  7E:227F   8   8   LDA $A5           ; Read the committed $00A5 end byte.
08:8281  7E:2281   8   8   BEQ $08:82CC      ; Zero means no inline work.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300         ; Select incrementing mode one for channel zero.
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301         ; Use alternating ports starting at $2118.
08:828D  7E:228D   8   8   CLC               ; Clear carry for the first byte cursor addition.
08:828E  7E:228E   8   8   LDX #$00          ; Read the first record at offset zero.
08:8290  7E:2290   8   8   LDA $0600,X
08:8293  7E:2293   8   8   STA $2115         ; Set VMAIN from the control byte.
08:8296  7E:2296   8   8   LDA $0601,X
08:8299  7E:2299   8   8   STA $2116         ; Write the low address byte.
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117         ; Write the high address byte.
08:82A2  7E:22A2   8   8   LDA $0603,X
08:82A5  7E:22A5   8   8   STA $4305         ; Set the low count byte.
08:82A8  7E:22A8   8   8   STZ $4306         ; Clear the high count byte.
08:82AB  7E:22AB   8   8   INX               ; Advance X four times to reach the inline payload.
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; Set the low source address byte to this cursor.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303         ; The high address byte is six.
08:82B7  7E:22B7   8   8   STZ $4304         ; Set bank zero, giving source $00:0600 plus the payload offset.
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Start the transfer on channel zero.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X       ; Add the preceding byte at $05FF plus X, the header length field. For a well-formed queue the prior CPX leaves carry clear until the end.
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; A carry branches to this same instruction. No recovery path appears in this loop.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5           ; Compare the new offset to the committed end.
08:82C8  7E:22C8   8   8   BNE $08:8290      ; Continue on inequality. A valid next offset remains below the end.
08:82CA  7E:22CA   8   8   STZ $A5           ; Clear the cursor on exact equality.
08:82CC  7E:22CC   8   8   JMP $244E         ; Tail-jump to runtime $7E:244E, a different queue with a word cursor.
```

### 08:844E

Confirm the next consumer changes cursor width.

Executed from `7E:244E` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:844E  7E:244E   8   8   PHP               ; Preserve the incoming status.
08:844F  7E:244F   8   8   SEP #$20
08:8451  7E:2451   8   8   REP #$10          ; Widen the index registers.
08:8453  7E:2453   8  16   LDX $A6           ; Read the independent word at $00A6.
08:8455  7E:2455   8  16   BEQ $08:84AC      ; Skip that list if the word is zero.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `tools/parity/native_notes/x3-stage-route.json`
- `tools/parity/native_notes/x3-boot-scheduler.json`
- `tools/parity/native_notes/x3-interrupts.json`
- `tools/parity/native_notes/x3-service-7e219d.json`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `tools/parity/native_select_packets.py`
- `tools/parity/test_x3_select_packets.py`
- `tools/parity/linux_x3_select_tasks.py`
- `tools/parity/test_linux_x3_select_tasks.py`
- `tools/parity/test_x3_cursor_sources.py`

## Open questions

- The C# stage-to-slot array in NativeStageExitRules agrees with the inverse of the eight selectors. StageProgress can use campaign completion or the weapon dictionary keyed through X3MenuWeaponIds. That comparison establishes the index relationship only. It does not verify a host implementation of this queue, its timing or the native bit-six policy.
- The gate is evaluated twice. Conclusions about an immediate versus delayed request assume the count, progression and prior-visit fields remain consistent across those evaluations.
- The byte writer contains no queue-capacity check. To keep a nonwrapping byte end, selector zero requires an initial end no higher than $C7 and the other eight lists require no higher than $AF. The per-owned-bit caller yields after each list. A scheduler yield alone does not establish that the NMI consumed the buffer, especially when the ordinary transfer gate is inhibited.
- At $C32E the queue service restores D=$1E58. The three controlled BizHawk pairs in docs/parity/native-x3-select-tasks show 20 waits. At $817F the word at $1E88 is $0102 and $1E8C holds $0130. Each following NMI uses D=0, requests five transfers and clears $A5 before restoring D. At $C331 S=$0135, P=$74 for bit 6 or $34 otherwise. Other pending tasks and inhibited transfers remain open.
- The CPU controls in docs/parity/native-select-packets check all nine source streams and both selector high bits. The complete 256-mask sweep supplies one drain and a wake at $8103 per wait. Only the live trials measure actual grants. Visual identities of individual records remain open.
- For each one-hot mask, the accepted selector and the independent pause-exit check identify the same weapon. The 64 stage/slot trials stop on rejection before any external request. A matching selector does not establish common exit timing.
