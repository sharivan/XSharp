# X3 — The capsule spends one enemy slot and the hologram reverses facing in stages $06 and $0A

$13:C591 (headerless file offset $09C591). Actor $4D enters phase $06 before its single $5C allocation attempt. The preserving cleanup leaves the enemy pool intact. Slot order decides whether the child initializes in this normal enemy sweep. Its initializer overwrites the copied attribute before applying the stage flip and writing the opposite facing request. D is the parent record at $0D18+$40*n, DBR=$06, M8/X8 and binary arithmetic at entry. This joins the admission, cleanup and palette reviews through the actual slot dispatcher.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Capsule D | +$02 | 2 | Phase and subphase move from $04/$04 to $06/$00 regardless of capacity. | `13:C0FB`, `13:C1B9`, `13:C204`, `13:C206` |
| Capsule D | +$0F | 1 | Sign bit releases the opening wait. | `13:C1FE` |
| Low WRAM | $0D18 | 960 | Fifteen 64-byte enemy records. The search and sweep use different status widths. | `02:D8A9`, `02:D8AC`, `02:D8B7`, `00:DCC2`, `00:DCC8`, `00:DCDA` |
| Child | +$00 | 2 | Active status and initial phase. | `13:C597`, `05:C837` |
| Child | +$05 | 2 | Copy integer X. | `13:C5B5`, `13:C5B7` |
| Child | +$08 | 2 | Add ten to integer Y. | `13:C5AD`, `13:C5B2` |
| Child | +$0A | 2 | ID $5C then reason from $7F:CFFF. Zero allows admission, 1 and 2 identify refusals. | `13:C59C`, `13:C5A4`, `13:C5A8`, `00:DD20` |
| Child | +$11 | 1 | Attributes copied, reloaded from $7F8389, masked and conditionally flipped. | `13:C5A1`, `02:E1A5`, `05:C84E`, `05:C852`, `05:C882` |
| Low WRAM | $1FAE | 1 | Stage code, including $0A for the Hyper Chip. | `05:C873` |
| Player | $0A41 | 1 | Requested bit 6 opposite the final child bit. | `05:C88A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:C101` | `11 D6 02` | encoded | `02:D611` | `13:C100` | Body submission. |
| `13:C209` | `BF D4 04` | encoded | `04:D4BF` | `13:C208` | Preserving cleanup. |
| `13:C20D` | `91 C5` | `13` | `13:C591` | `13:C20C` | Creation tail. |
| `13:C592` | `A7 D8 02` | encoded | `02:D8A7` | `13:C591` | Enemy slot search. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Save prior coordinates then dispatch. |
| `00:FCD4` | `37 C8 05` | encoded | `05:C837` | `00:FCD3` | Hologram actor. |
| `05:C843` | `5C E1 02` | encoded | `02:E15C` | `05:C842` | Shared initializer. |
| `05:C849` | `5B 80 01` | encoded | `01:805B` | `05:C848` | Palette loader. |
| `05:C892` | `6D 85 00` | encoded | `00:856D` | `05:C891` | CPU command boundary. |
| `13:C104` | `0E C1` | `13` | `13:C10E` | `13:C0FD` | Initial body phase. |
| `13:C106` | `45 C1` | `13` | `13:C145` | `13:C0FD` | Outer admission. |
| `13:C108` | `B9 C1` | `13` | `13:C1B9` | `13:C0FD` | Opening. |
| `13:C10A` | `14 C2` | `13` | `13:C214` | `13:C0FD` | Open body. |
| `13:C10C` | `61 C2` | `13` | `13:C261` | `13:C0FD` | Acquisition or refusal. |
| `13:C1BE` | `C4 C1` | `13` | `13:C1C4` | `13:C1BB` | Settle. |
| `13:C1C0` | `EE C1` | `13` | `13:C1EE` | `13:C1BB` | Begin animation. |
| `13:C1C2` | `FE C1` | `13` | `13:C1FE` | `13:C1BB` | Wait for marker. |
| `00:FAE7` | `D3 FC` | `00` | `00:FCD3` | `00:DD24` | ID $5C in the enemy family. |
| `05:C83C` | `42 C8` | `05` | `05:C842` | `05:C839` | Hologram phase zero. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E456` | `036456` | `02:E193` | 1 | 1 | 1 | 1 | Operand `06:E28F`, first byte index 455. Actor $5C resource ID. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:C0F9

Active body dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:C0F9  16   8   SEP #$20
13:C0FB   8   8   LDX $02           ; Phase $04 selects the opening table. The next phase $06 selects $C214 and checks the reason again.
13:C0FD   8   8   JSR ($C104,X)
13:C100   8   8   JML $02D611       ; The RTS in the allocator returns here for submission.
```

### 13:C1B9

Opening dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:C1B9   8   8   LDX $03           ; The second phase byte is a byte offset into three local words.
13:C1BB   8   8   JMP ($C1BE,X)
```

### 13:C1FE

Opening marker.

```asm
; Source    M   X   Instruction       Interpretation
13:C1FE   8   8   LDA $0F
13:C200   8   8   BPL $13:C20F      ; Bit seven clear continues the body animation at $C20F.
13:C202   8   8   LDA #$06
13:C204   8   8   STA $02           ; Advance even if the upcoming search fails.
13:C206   8   8   STZ $03
13:C208   8   8   JSL $04D4BF       ; The policy keeps $1F45. The first unconditional clear starts at $10D8, just beyond the enemy pool.
13:C20C   8   8   JMP $C591         ; Retain the return address from $C0FD.
```

### 13:C591

Find one empty two-byte header.

```asm
; Source    M   X   Instruction       Interpretation
13:C591   8   8   JSL $02D8A7       ; The search returns M8/X16 with Z set on success. No owner pointer is stored.
13:C595   8   8   BNE $13:C5BA      ; Nonzero result goes directly to the common width reset.
```

### 02:D8A7

Enemy slot search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8   8   REP #$30
02:D8A9  16  16   LDX #$0D18
02:D8AC  16  16   LDA $0000,X       ; Any nonzero byte of the status and phase pair occupies the slot. The normal sweep itself tests only status.
02:D8AF  16  16   BEQ $02:D8C1
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8        ; Fifteen starts through $1098. Failure leaves X=$10D8, A=$1001, C set and N/V/Z clear.
02:D8BA  16  16   BCC $02:D8AC
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01
02:D8C0   8  16   RTL
```

### 02:D8C1

Available record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z and byte A. X retains the full offset.
02:D8C3   8  16   RTL
```

### 13:C597

Populate the new record.

```asm
; Source    M   X   Instruction       Interpretation
13:C597   8  16   INC $0000,X       ; Increment only the status from zero to one. +$01 stays zero for initialization.
13:C59A   8  16   LDA #$5C
13:C59C   8  16   STA $000A,X
13:C59F   8  16   LDA $11           ; Copy the whole byte, including the old facing bit, before the common initializer replaces it.
13:C5A1   8  16   STA $0011,X
13:C5A4   8  16   LDA $7FCFFF       ; Snapshot global admission at opening. Neither refusal reason suppresses this call.
13:C5A8   8  16   STA $000B,X
13:C5AB   8  16   REP #$21          ; Switch to A16 with carry clear. DBR still maps low WRAM.
13:C5AD  16  16   LDA $08
13:C5AF  16  16   ADC #$000A        ; Down ten pixels modulo 65536. Preserve both fractional bytes in the destination.
13:C5B2  16  16   STA $0008,X
13:C5B5  16  16   LDA $05           ; N/Z from the X word. C/V still reflect the Y addition.
13:C5B7  16  16   STA $0005,X
```

### 13:C5BA

Common exit.

```asm
; Source    M   X   Instruction       Interpretation
13:C5BA  16  16   SEP #$30          ; SEP truncates X to the selected low offset or $D8 on failure. The success edge arrives M16/X16 and the failure edge M8/X16. Both decode these two instructions identically.
13:C5BC   8   8   RTS               ; Return M8/X8 with D, DBR and Y preserved from $C591.
```

### 00:DCC0

Normal enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18
00:DCC5  16   8   TCD
00:DCC6  16   8   SEP #$30
00:DCC8   8   8   LDA $00           ; A newly filled later record is dispatched before this sweep returns.
00:DCCA   8   8   BEQ $00:DCCF
00:DCCC   8   8   JSR $DD10
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; This timing check assumes $1F27 remains zero throughout. The alternate pass has separate eligibility tests.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; There is no restart at slot zero after a child is created.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD20

Dispatch by ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DD20   8   8   LDA $0A           ; ID $5C indexes the local wrapper at byte offset $B8.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)
```

### 00:FCD3

Hologram wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:FCD3   8   8   JSL $05C837       ; This is a fresh D equal to the child slot.
00:FCD7   8   8   RTS
```

### 05:C837

Child main state.

```asm
; Source    M   X   Instruction       Interpretation
05:C837   8   8   LDX $01           ; Phase zero enters $C842.
05:C839   8   8   JMP ($C83C,X)
```

### 05:C842

First writes to the initialized attributes.

```asm
; Source    M   X   Instruction       Interpretation
05:C842   8   8   JSL $02E15C       ; Initialize from the five-byte actor row with index ($5C-1)*5=$01C7.
05:C846   8   8   LDY #$E4
05:C848   8   8   JSL $01805B
05:C84C   8   8   LDA #$0E
05:C84E   8   8   TRB $11           ; Clear bits 1..3, turning $2F into $21.
05:C850   8   8   LDA #$01
05:C852   8   8   TSB $11           ; Force bit 0. The following calls and counters are covered in the palette review.
```

### 02:E193

Late part of the shared initializer.

```asm
; Source    M   X   Instruction       Interpretation
02:E193   8  16   LDA $E28F,X       ; The resource selector for this record is $89. Clear the accumulator high byte before TAX.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18
02:E1A1   8  16   LDA $7F8300,X     ; Read $7F8389 from the object load set. The nine relevant programs all produce $2F.
02:E1A5   8  16   STA $11           ; Replace the entire copied byte, even if the capsule attribute had bit 6 set.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30
02:E1AB   8   8   RTL
```

### 05:C873

Stage flip and player request.

```asm
; Source    M   X   Instruction       Interpretation
05:C873   8   8   LDA $1FAE
05:C876   8   8   CMP #$0A          ; Stage $0A shares the inversion with $06.
05:C878   8   8   BEQ $05:C87E
05:C87A   8   8   CMP #$06
05:C87C   8   8   BNE $05:C884
05:C87E   8   8   LDA $11
05:C880   8   8   EOR #$40          ; Toggle bit 6 after the resource flags and palette bits take effect.
05:C882   8   8   STA $11
05:C884   8   8   LDA $11
05:C886   8   8   AND #$40
05:C888   8   8   EOR #$40
05:C88A   8   8   STA $0A41         ; Request the opposite bit for the player. With these resources, write zero at $06 and $0A, $40 elsewhere.
05:C88D   8   8   LDY #$02
05:C88F   8   8   LDA #$F6
05:C891   8   8   JSL $00856D       ; Stop at the CPU request boundary with A low=$F6 and Y=2.
05:C895   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-shared-00b297.md`
- `tools/parity/native_object_programs.py`
- `tools/parity/extract_x3_capsule_hologram.py`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.cs`
- `XSharp/Engine/Entities/Effects/X3ArmorCapsuleHologramEffect.cs`
- `XSharp/Engine/Players/X3ArmorCapsuleHologramControl.cs`
- `XSharp/Engine/Players/X3CapsuleHologramData.g.cs`
- `tests/XSharp.LevelSmoke/X3CapsuleHologramSmoke.cs`

## Open questions

- Regression. test_x3_banks13_3f.py exercises the preserving call with only slot 15 available or all busy, coordinate and flag boundaries, both slot orders and all nine load sets containing resource $89. The opening state is synthetic. The object task intercepts staging and suspension, then supplies four metadata bytes to the actual enemy sweep. The run ends before the CPU request at $00:856D. This does not establish camera, rendered pose or dialogue timing.
- XSharp. ArmorCapsule.CreateHologram supplies integer coordinates plus ten and returns on allocation failure. It passes the per-capsule admission and direction. The native path rereads global admission and replaces the copied flags during initialization. Check simultaneous capsule visibility and slot saturation separately.
- Facing discrepancy. BaseEngine.AddCapsule accepts stage 10. extract_x3_capsule_hologram.py assigns mirrorSourceFacing only for stage 6. The generated table and X3ArmorCapsuleHologramControl therefore return false for stage 10, where the CPU toggles bit 6. X3ArmorCapsuleHologramEffect uses that boolean at spawn. X3CapsuleHologramSmoke exercises stages 1 through 8. Compare stage 10 with the same starting direction and separately check the opposite player request. The differing control bit alone does not prove the final screen orientation.
