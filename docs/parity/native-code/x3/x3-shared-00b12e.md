# X3 — Actor 66 action 20, seventeen table positions and the shared release pointer

$00:B12E (headerless file offset $00312E). The phase-ten JSR at $00:AFDB supplies A=$E1, an even byte offset, with D zero and DBR=$06. $DF has already advanced. The first position attempts two actors. Thirteen other positions attempt one actor each. The sentinel at zero-based index ten raises the shared lifetime byte but allocates nothing. The last two positions do not touch the pointer table. Family-three selector $66 reaches $02:F263 via $80:FAFB and $80:FD05. Reuse the documented initialization there, then follow active action $20 into $02:F456 (file $017456).

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 1 | Original byte cursor, used again to install +31. | `00:B130`, `00:B14D`, `00:B170`, `00:B19A` |
| Low WRAM | $0002 | 1 | Subtype ordinal. The second request overrides this with fifteen. | `00:B135`, `00:B154`, `00:B174` |
| Low WRAM | $00DE | 1 | Nonzero keeps all actors alive. Cleared by phase sixteen on its first all-equal poll. | `00:B13E`, `00:B1A3`, `02:F45C` |
| Low WRAM | $1F38 | 1 | Nonzero postpones the transfer attempt only for a nonzero pointer and zero latch. | `02:F471` |
| Actor D | +$02 | 1 | Action $20, selected on every active scan. | `00:B189`, `02:F2A7` |
| Actor D | +$03 | 1 | One-time attempt latch. Initialized by prior clearing of the slot, not by $B189. | `02:F46D`, `02:F47B` |
| Actor D | +$05 | 2 | Integer X coordinate. | `00:B191` |
| Actor D | +$08 | 2 | Integer Y coordinate. | `00:B197` |
| Actor D | +$0A | 2 | Type $66 followed by the subtype consumed on initialization. | `00:B16A`, `00:B17A` |
| Actor D | +$0C | 2 | Absolute WRAM offset pointing to $00DE. | `00:B1A3`, `02:F45A` |
| Actor D | +$31 | 2 | Optional transfer directory in bank $05. Zero bypasses the upload. | `00:B19D`, `02:F467`, `02:F469` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:F2CC` | `56 F4` | `02` | `02:F456` | `02:F2A9` | Action $20 of the shared family-three handler. |
| `00:B14B` | `5D B1` | `00` | `00:B15D` | `00:B14A` | Try the selected subtype. |
| `00:B158` | `5D B1` | `00` | `00:B15D` | `00:B157` | Second request at the first index. |
| `00:B160` | `A7 D8 02` | encoded | `02:D8A7` | `00:B15F` | Find an empty word header. |
| `02:F462` | `28 D9 02` | encoded | `02:D928` | `02:F461` | Release the record. |
| `02:F478` | `A2 BC 04` | encoded | `04:BCA2` | `02:F477` | Try the pose transfer. |
| `02:F47E` | `36 D6 02` | encoded | `02:D636` | `02:F47D` | Check camera-relative eligibility. |
| `06:898D` | `DD F0` | `05` | `05:F0DD` | `00:B19A` | Position 1, selected again at the successful slot and interpreted by $04:BCA2 in bank $05. |
| `06:8991` | `4E F3` | `05` | `05:F34E` | `00:B19A` | Position 3, selected again at the successful slot and interpreted by $04:BCA2 in bank $05. |
| `06:8993` | `B0 F5` | `05` | `05:F5B0` | `00:B19A` | Position 4, selected again at the successful slot and interpreted by $04:BCA2 in bank $05. |
| `06:8995` | `28 F1` | `05` | `05:F128` | `00:B19A` | Position 5, selected again at the successful slot and interpreted by $04:BCA2 in bank $05. |
| `06:8999` | `3C F2` | `05` | `05:F23C` | `00:B19A` | Position 7, selected again at the successful slot and interpreted by $04:BCA2 in bank $05. |
| `06:899D` | `05 F5` | `05` | `05:F505` | `00:B19A` | Position 9, selected again at the successful slot and interpreted by $04:BCA2 in bank $05. |
| `06:89A1` | `D7 F1` | `05` | `05:F1D7` | `00:B19A` | Position 11, selected again at the successful slot and interpreted by $04:BCA2 in bank $05. |
| `06:89A3` | `EB F3` | `05` | `05:F3EB` | `00:B19A` | Position 12, selected again at the successful slot and interpreted by $04:BCA2 in bank $05. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:898B` | `03098B` | `00:B142` | 15 | 2 | 2 | 30 | Fifteen words. Six zero entries, eight optional bank-$05 pointers and one sentinel. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:B12E

Validate the post-increment command before reading a 16-bit optional pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:B12E   8   8   SEP #$30          ; Force byte A and indices. The even cursor is already an offset into a word table.
00:B130   8   8   STA $0000
00:B133   8   8   TAY
00:B134   8   8   LSR A
00:B135   8   8   STA $0002         ; Save cursor divided by two separately for subtype selection.
00:B138   8   8   LDA $DF
00:B13A   8   8   CMP #$79
00:B13C   8   8   BPL $00:B15A      ; BPL after an eight-bit subtraction. Normal $79 and $7A bypass every load. This is not BCS.
00:B13E   8   8   INC $DE           ; Raise the shared byte before testing the sentinel or checking slot availability.
00:B140   8   8   REP #$20
00:B142  16   8   LDA $898B,Y       ; DBR $06, byte Y, word A. Zero is a valid pointer value for an actor without a transfer.
00:B145  16   8   CMP #$FFFF
00:B148  16   8   BEQ $00:B15A      ; At offset $14 the word is $FFFF. Skip the allocator.
00:B14A  16   8   JSR $B15D         ; The callee returns M8/X8 whether or not it succeeds.
```

### 00:B14D

Attempt another allocation only for the first position.

```asm
; Source    M   X   Instruction       Interpretation
00:B14D   8   8   LDA $0000         ; Reload the original byte. There is no check of the previous allocator result.
00:B150   8   8   BNE $00:B15A
00:B152   8   8   LDA #$0F
00:B154   8   8   STA $0002         ; Replace only the subtype index. The pointer-table cursor stays zero.
00:B157   8   8   JSR $B15D         ; Request subtype $3E, including after a failed $2F request.
```

### 00:B15A

Normalize all exits.

```asm
; Source    M   X   Instruction       Interpretation
00:B15A   8   8   SEP #$30          ; The $FFFF branch can enter with M16. The width mask has a fixed one-byte operand.
00:B15C   8   8   RTS
```

### 00:B15D

Test the word-header allocator and initialize a successful record.

```asm
; Source    M   X   Instruction       Interpretation
00:B15D   8   8   SEP #$30          ; The first call can arrive with M16. The second is M8.
00:B15F   8   8   JSL $02D8A7       ; $02:D8A7 scans $0D18 through $1098 inclusive, stride $40. X16 on return.
00:B163   8   8   BNE $00:B1A6      ; Z clear on exhaustion. A header with only the high byte nonzero is unavailable.
00:B165   8   8   INC $0000,X       ; Increment the low header byte only. No call to a general slot reset here.
00:B168   8   8   LDA #$66
00:B16A   8   8   STA $000A,X
00:B16D   8   8   LDA #$00
00:B16F   8   8   XBA               ; Supply a zero high byte to the following TAY with X16.
00:B170   8   8   LDA $0000
00:B173   8   8   TAY
00:B174   8   8   LDA $0002
00:B177   8   8   CLC
00:B178   8   8   ADC #$2F          ; Add $2F to the ordinal, not the original even offset.
00:B17A   8   8   STA $000B,X
00:B17D   8   8   LDA #$60
00:B17F   8   8   STA $0011,X
00:B182   8   8   LDA #$FF
00:B184   8   8   STA $0010,X       ; Supply $FF in +10 and $60 in +11 before actor initialization.
00:B187   8   8   LDA #$20
00:B189   8   8   STA $0002,X       ; Write only +02. A stale +03 can suppress the one-time upload.
00:B18C   8   8   REP #$20
00:B18E  16   8   LDA #$0038
00:B191  16   8   STA $0005,X       ; World X=56.
00:B194  16   8   LDA #$0740
00:B197  16   8   STA $0008,X       ; World Y=1856.
00:B19A  16   8   LDA $898B,Y       ; Reuse the original cursor even on the second request.
00:B19D  16   8   STA $0031,X
00:B1A0  16   8   LDA #$00DE
00:B1A3  16   8   STA $000C,X       ; Pointer to a shared lifetime byte, not a copy of its current value.
```

### 00:B1A6

Normalize allocation success and failure.

```asm
; Source    M   X   Instruction       Interpretation
00:B1A6  16  16   SEP #$30          ; M16/X16 on the store path and M8/X16 on exhaustion. Return M8/X8 in both.
00:B1A8   8   8   RTS
```

### 02:F2A7

Resolve the active action on the next family-three scan.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; D is the actor. $02:F263 has initialized +01, consumed +0B and kept +02.
02:F2A9   8   8   JMP ($F2AC,X)     ; Use X=$20 with no scaling, independent of the subtype.
```

### 02:F456

Check the pointed byte before upload or visibility work.

```asm
; Source    M   X   Instruction       Interpretation
02:F456   8   8   SEP #$20
02:F458   8   8   REP #$10
02:F45A   8  16   LDX $0C           ; Read the low WRAM pointer as a word.
02:F45C   8  16   LDA $0000,X       ; Read the pointed byte through the current DBR.
02:F45F   8  16   BNE $02:F465
02:F461   8  16   JML $02D928       ; Release clears words +00, +02 and +0E. It leaves +31 intact.
```

### 02:F465

Choose between a transfer, a retry and the common visibility path.

```asm
; Source    M   X   Instruction       Interpretation
02:F465   8  16   SEP #$10
02:F467   8   8   LDA $31
02:F469   8   8   ORA $32           ; Both bytes of +31 must be zero to bypass this first gate.
02:F46B   8   8   BEQ $02:F47D
02:F46D   8   8   LDA $03
02:F46F   8   8   BNE $02:F47D      ; Once +03 is nonzero, bypass the busy test too.
02:F471   8   8   LDA $1F38
02:F474   8   8   BEQ $02:F477      ; If busy, postpone without consuming +17 or +03.
02:F476   8   8   RTL               ; No call to the visibility gate on this visit.
```

### 02:F477

Consume the transfer opportunity once and tail-enter the positioning test.

```asm
; Source    M   X   Instruction       Interpretation
02:F477   8   8   JSL $04BCA2       ; The helper switches to bank $05 and reads the selected entry through (+31),Y only on a pending pose.
02:F47B   8   8   INC $03           ; Count the attempt even when no transfer was queued.
02:F47D   8   8   JML $02D636       ; $02:D636 checks camera-relative coordinates. Entry alone proves no visible pixels.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-20.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-dispatch/x3.md`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- Regression. test_x3_final_slots.py scans the installed records, tests zero, one and two slots for the initial pair, and checks a busy gate, artificial stale latch and suppressed marker. In isolation the eight nonzero entries produce $A4 deltas of 16, 16, 32, 32, 32, 24, 0 and 40 bytes. At index eleven the attempt still sets +03. The helper returns through visibility even with no queued work.
- In the --complete grant history, $02:F456 removes the first two actors at $0D18 and $0D58 when the release is written on grant 763. Thirteen later records reuse $0D18. The eight calls to $04:BCA2 with this slot occur one to four grants after the allocation visit, depending on the shared busy byte.
- XSharp.Enemies.X3/Roster.cs registers stage enemies and subtype overrides. No explicit $66 action-$20 registration was found there. This CPU path constructs records directly inside a scene, independent of a stage placement. Check for a separate scene owner before drawing conclusions about engine behavior.
