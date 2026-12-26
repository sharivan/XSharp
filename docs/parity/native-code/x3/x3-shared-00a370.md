# X3 — Pause snapshot, two restore gates and stale list entries

$00:A370 (headerless file offset $002370). Pause saves the twelve-byte control block before display submission, followed by six arrays of 32 word pointers. The adjacent $00:A38F restores both ranges from bank $7F. The four middle arrays can drive a position rewrite even with zero live counts. The two restore callers disagree about bit zero of $1F37. The snapshot uses explicit banks, independently of D. Ordinary calls use D zero and DBR=$06. X2 uses the same 396-byte layout. X1 saves ten control bytes and the same number of pointer bytes, shifting its pointer backup two bytes earlier.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D zero | $E2 | 6 | Previous and current reservation words, then two further display-control bytes. | `00:A373`, `00:A37C`, `00:A395`, `00:A39B`, `03:8E40`, `03:8E42` |
| D zero | $E8 | 6 | Six counts. Save, restore and the optional position pass do not bound their loops by these counts. | `00:A37C`, `00:A39B`, `03:8E44`, `03:8E4A` |
| Low WRAM | $0700 | 384 | Six 64-byte pointer arrays. The optional pass examines only $0740, $0780, $07C0 and $0800. | `00:A37F`, `00:A388`, `00:A3A1`, `00:A3A7`, `00:A3FB` |
| Bank $7F | $B400 | 12 | Saved controls, ending one byte before the pointer backup. | `00:A376`, `00:A37C`, `00:A392`, `00:A39B` |
| Bank $7F | $B40C | 384 | Pointers through $B58B. A slot can change independently of the saved address. | `00:A382`, `00:A388`, `00:A39E`, `00:A3A7` |
| Low WRAM | $1F37 | 1 | Bit seven admits a return. Bit zero diverts only the second gate. Bit six requests optional refresh. | `00:A33F`, `00:8DB7`, `00:8DC4`, `00:9C9A`, `00:9C9F`, `00:9CB7` |
| Low WRAM | $1F71 | 1 | Set before either restore. | `00:8DBE`, `00:9CB1` |
| D zero | $D6 | 1 | Separate control backup, outside both MVNs. | `00:8DD2`, `00:9CC5` |
| Listed object | +$05 | 2 | Integer X rewritten from camera plus 384. Fractional +$04 survives. | `00:A3F0`, `00:A3F3`, `00:A417` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A346` | `70 A3` | `00` | `00:A370` | `00:A345` | Save. |
| `00:DD5A` | `A0 8D 03` | encoded | `03:8DA0` | `00:DD59` | Display path. |
| `00:A529` | `EE A3` | `00` | `00:A3EE` | `00:A528` | List pass. |
| `00:8DDC` | `25 86` | `00` | `00:8625` | `00:8DDB` | Brightness return. |
| `00:9CD6` | `25 86` | `00` | `00:8625` | `00:9CD5` | Brightness return. |
| `00:9CD9` | `A6 A5` | `00` | `00:A5A6` | `00:9CD8` | Stage-two return. |
| `00:8DDF` | `CE C5` | `00` | `00:C5CE` | `00:8DDE` | Pause handler. |
| `00:9CDC` | `CE C5` | `00` | `00:C5CE` | `00:9CDB` | Pause handler. |
| `00:8DC2` | `8F A3` | `00` | `00:A38F` | `00:8DC1` | Restore. |
| `00:9CB5` | `8F A3` | `00` | `00:A38F` | `00:9CB4` | Restore. |
| `00:8DCA` | `FD A4` | `00` | `00:A4FD` | `00:8DC9` | Optional refresh. |
| `00:9CBD` | `FD A4` | `00` | `00:A4FD` | `00:9CBC` | Optional refresh. |
| `00:A349` | `59 DD` | `00` | `00:DD59` | `00:A348` | Submit lists. |
| `00:8DCD` | `59 DD` | `00` | `00:DD59` | `00:8DCC` | Submit lists. |
| `00:9CC0` | `59 DD` | `00` | `00:DD59` | `00:9CBF` | Submit lists. |
| `00:A374` | `E2 00` | `00` | `00:00E2` | `00:A373` | Header. |
| `00:A377` | `00 B4` | `7F` | `7F:B400` | `00:A376` | Saved header. |
| `00:A380` | `00 07` | `00` | `00:0700` | `00:A37F` | Arrays. |
| `00:A383` | `0C B4` | `7F` | `7F:B40C` | `00:A382` | Saved arrays. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A33D

Snapshot before display consumption.

```asm
; Source    M   X   Instruction       Interpretation
00:A33D   8   8   LDA #$01
00:A33F   8   8   STA $1F37         ; Entry control becomes one.
00:A342   8   8   STZ $1F24
00:A345   8   8   JSR $A370         ; Copy live counts and pointers before the display pass.
00:A348   8   8   JSR $DD59         ; This call can clear the saved counts in live memory.
00:A34B   8   8   LDA #$F1
00:A34D   8   8   JSR $8579         ; Only then append the second command.
```

### 00:A370

Save two discontiguous live spans to one contiguous snapshot.

```asm
; Source    M   X   Instruction       Interpretation
00:A370   8   8   PHB               ; Save DBR because each MVN sets it to the destination bank.
00:A371   8   8   REP #$30
00:A373  16  16   LDX #$00E2
00:A376  16  16   LDY #$B400
00:A379  16  16   LDA #$000B
00:A37C  16  16   MVN $00,$7F       ; Twelve bytes $00:E2..ED to $7F:B400..B40B. The count is A plus one.
00:A37F  16  16   LDX #$0700
00:A382  16  16   LDY #$B40C
00:A385  16  16   LDA #$017F
00:A388  16  16   MVN $00,$7F       ; 384 bytes $00:0700..087F to $7F:B40C..B58B, regardless of the six counts.
00:A38B  16  16   SEP #$30          ; Narrow both indexes, discarding their high bytes.
00:A38D   8   8   PLB               ; The restored data bank determines N/Z. C and V survive.
00:A38E   8   8   RTS               ; B:A=$FFFF, X=$80, Y=$8C. M and index width are eight. D is unchanged.
```

### 00:A38F

Existing inverse copy.

```asm
; Source    M   X   Instruction       Interpretation
00:A38F   8   8   PHB
00:A390   8   8   REP #$30
00:A392  16  16   LDX #$B400
00:A395  16  16   LDY #$00E2
00:A398  16  16   LDA #$000B
00:A39B  16  16   MVN $7F,$00       ; Restore the control bytes before the list storage.
00:A39E  16  16   LDX #$B40C
00:A3A1  16  16   LDY #$0700
00:A3A4  16  16   LDA #$017F
00:A3A7  16  16   MVN $7F,$00       ; Restore all 192 pointer words. No dereference inside the copy.
00:A3AA  16  16   SEP #$30
00:A3AC   8   8   PLB
00:A3AD   8   8   RTS               ; Same status contract as save. B:A=$FFFF, X=$8C, Y=$80.
```

### 00:DD59

Display bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:DD59   8   8   JSL $038DA0       ; The same call follows a restore on either path.
00:DD5D   8   8   RTS
```

### 03:8E3C

Existing submission tail.

```asm
; Source    M   X   Instruction       Interpretation
03:8E3C   8  16   REP #$30
03:8E3E  16  16   LDA $E4
03:8E40  16  16   STA $E2           ; Retain the current reservation as the previous word.
03:8E42  16  16   STZ $E4           ; Clear the current reservation.
03:8E44  16  16   STZ $E7           ; Begin clearing $E7 and the count bytes.
03:8E46  16  16   STZ $E9
03:8E48  16  16   STZ $EB
03:8E4A  16  16   STZ $EC           ; Overlapping last word ends at $ED. The saved $E6 is outside this clear.
03:8E4C  16  16   SEP #$30
03:8E4E   8   8   PLP
```

### 00:8DB7

First restore gate.

```asm
; Source    M   X   Instruction       Interpretation
00:8DB7   8   8   LDA $1F37
00:8DBA   8   8   BPL $00:8DDE      ; Bit seven alone admits restore. Bit zero has no local test.
00:8DBC   8   8   LDA #$01
00:8DBE   8   8   STA $1F71
00:8DC1   8   8   JSR $A38F         ; Copy before testing bit six.
00:8DC4   8   8   BIT $1F37
00:8DC7   8   8   BVC $00:8DCC      ; Skip the extra list pass when bit six is clear.
00:8DC9   8   8   JSR $A4FD
00:8DCC   8   8   JSR $DD59         ; Display submission.
00:8DCF   8   8   STZ $1F37         ; Clear the control byte.
00:8DD2   8   8   LDA $D6
00:8DD4   8   8   STA $09D1         ; Restore the independent pre-pause byte from $D6.
00:8DD7   8   8   LDX #$01
00:8DD9   8   8   LDY #$02
00:8DDB   8   8   JMP $8625         ; Common brightness return.
```

### 00:8DDE

First gate still active.

```asm
; Source    M   X   Instruction       Interpretation
00:8DDE   8   8   JMP $C5CE         ; Continue the pause handler.
```

### 00:9C9A

Second restore gate.

```asm
; Source    M   X   Instruction       Interpretation
00:9C9A   8   8   LDA $1F37
00:9C9D   8   8   BPL $00:9CDB      ; Require bit seven.
00:9C9F   8   8   LDA $1F37
00:9CA2   8   8   LSR A
00:9CA3   8   8   BCC $00:9CAF      ; With bit zero clear proceed to restore.
00:9CA5   8   8   LDA #$0A
00:9CA7   8   8   STA $D2           ; Otherwise select phase $0A.
00:9CA9   8   8   STZ $D3
00:9CAB   8   8   STA $1FD5         ; Mirror that selection and return without touching the snapshot.
00:9CAE   8   8   RTS
```

### 00:9CAF

Second restore path.

```asm
; Source    M   X   Instruction       Interpretation
00:9CAF   8   8   LDA #$01
00:9CB1   8   8   STA $1F71
00:9CB4   8   8   JSR $A38F         ; Restore before the bit-six test.
00:9CB7   8   8   BIT $1F37
00:9CBA   8   8   BVC $00:9CBF
00:9CBC   8   8   JSR $A4FD         ; Only called if bit six is set.
00:9CBF   8   8   JSR $DD59         ; Consume the restored lists.
00:9CC2   8   8   STZ $1F37
00:9CC5   8   8   LDA $D6
00:9CC7   8   8   STA $09D1         ; Restore the separately saved control.
00:9CCA   8   8   LDA $1FAE
00:9CCD   8   8   CMP #$02
00:9CCF   8   8   BEQ $00:9CD8      ; Stage two uses its own brightness path.
00:9CD1   8   8   LDX #$01
00:9CD3   8   8   LDY #$02
00:9CD5   8   8   JMP $8625
```

### 00:9CD8

Stage two.

```asm
; Source    M   X   Instruction       Interpretation
00:9CD8   8   8   JMP $A5A6         ; Restore toward $1F5B.
```

### 00:9CDB

Second gate still active.

```asm
; Source    M   X   Instruction       Interpretation
00:9CDB   8   8   JMP $C5CE         ; Continue the pause handler.
```

### 00:A4FD

Existing optional refresh path.

```asm
; Source    M   X   Instruction       Interpretation
00:A4FD   8   8   LDA $0A66
00:A500   8   8   BNE $00:A517      ; A nonzero player byte skips palette refresh but still reaches the pointer pass.
00:A502   8   8   JSL $04B6D0
00:A506   8   8   SEP #$30
00:A508   8   8   STZ $0A33
00:A50B   8   8   STZ $0A32
00:A50E   8   8   STZ $0A66
00:A511   8   8   STZ $0A67
00:A514   8   8   STZ $0A8F
00:A517   8   8   STZ $1F45
00:A51A   8   8   STZ $1F32
00:A51D   8   8   STZ $1F64
00:A520   8   8   STZ $1F35
00:A523   8   8   LDA #$04
00:A525   8   8   TRB $0A7D         ; Clear only bit two.
00:A528   8   8   JMP $A3EE         ; Process the restored lists.
```

### 00:A3EE

First restored middle list.

```asm
; Source    M   X   Instruction       Interpretation
00:A3EE   8   8   REP #$31
00:A3F0  16  16   LDA $1E5D
00:A3F3  16  16   ADC #$0180        ; Camera X plus 384 modulo 65536.
00:A3F6  16  16   STA $00
00:A3F8  16  16   LDX #$003E        ; Start from the last word, independent of $E9.
00:A3FB  16  16   LDA $0740,X
00:A3FE  16  16   CMP #$10D8
00:A401  16  16   BCC $00:A40A
00:A403  16  16   CMP #$1318
00:A406  16  16   BCS $00:A40A
00:A408  16  16   BRA $00:A414      ; Accept offsets from $10D8 through $1317.
```

### 00:A40A

Also accept the lower interval.

```asm
; Source    M   X   Instruction       Interpretation
00:A40A  16  16   CMP #$0B48
00:A40D  16  16   BCC $00:A41A
00:A40F  16  16   CMP #$0CC8
00:A412  16  16   BCS $00:A41A      ; Lower interval is $0B48 through $0CC7.
00:A414  16  16   TAY
00:A415  16  16   LDA $00
00:A417  16  16   STA $0005,Y       ; Write only integer X at the selected offset plus five. The test does not require alignment or a live slot.
00:A41A  16  16   DEX
00:A41B  16  16   DEX
00:A41C  16  16   BPL $00:A3FB      ; All 32 entries. The existing palette review follows the next three arrays.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-008641.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-shared-00e49e.md`
- `docs/parity/native-code/x1/x1-shared-809ec3.md`
- `tools/parity/test_x1_shared_services.py`
- `XSharp/Engine/NativePauseMenu.cs`

## Open questions

- Regression. Round-trip every byte and guard each boundary. Compare $80, $81, $C0 and $C1 at the two gates. Seed all counts zero but stale words in the four middle arrays. A camera X of $FE90 still produces $0010 at eligible pointers plus five when bit six is set. Verify that the first and sixth arrays never trigger this rewrite.
- CaptureNativePauseMenuSnapshot records the managed controller, pages, video frames and other menu state. That save-state payload does not model the twelve live controls and 192 slot addresses consumed here. Compare object visibility and integer positions at pause return, including reused or retired records. A stale address in a synthetic list does not establish that it occurs in play.
