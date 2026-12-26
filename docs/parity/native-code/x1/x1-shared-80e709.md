# X1 — Text attributes and the optional next-cell write

X1 USA v1.0, $80:E709 at headerless file offset $006709. The task appends a six-byte inline request per glyph. Attribute controls at $80:E7E4 (file $0067E4) select three bits from the command plus priority from the script selector. A scene can enable a second request at the next column without consuming that column. The next ordinary glyph therefore overwrites the provisional cell. Cursor and fetch indexes wrap independently.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0068 | 2 | Program word in bank $84. | `80:E6E0`, `80:E998`, `80:E809`, `80:E80B` |
| Low WRAM | $006A | 2 | Word base. | `80:E71A`, `80:E759`, `80:E804`, `80:E982` |
| Low WRAM | $006C | 2 | Word column. | `80:E71C`, `80:E72B`, `80:E75B`, `80:E806`, `80:E854` |
| Low WRAM | $006E | 2 | Attributes then delay. | `80:E6E4`, `80:E6F5`, `80:E70E`, `80:E7EA`, `80:E7F2`, `80:E967` |
| Low WRAM | $00A4 | 1 | Byte end of inline queue. | `80:E709`, `80:E738`, `80:E73F`, `80:E775` |
| Low WRAM | $00BE | 2 | Vertical scroll. | `80:E6E8`, `80:E978` |
| Low WRAM | $1F32 | 1 | Selector and priority. | `80:E6D3`, `80:E7EC` |
| Low WRAM | $1F35 | 1 | Additional next-cell request enabled. | `80:A8DF`, `80:E73A` |
| Low WRAM | $1F36 | 1 | Batch counter. | `80:E6FC`, `80:E777`, `80:E77C` |
| Low WRAM $0600 + byte cursor | +$00 | 6 | Control, word destination, payload length and two payload bytes. | `80:E715`, `80:E728`, `80:E731`, `80:E70B`, `80:E710`, `80:E741` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:C8A6` | `92 D5` | `84` | `84:D592` | `80:E6DC` | Selector $90 masked to $10. |
| `80:E7CE` | `F7 E7` | `80` | `80:E7F7` | `80:E7CB` | Offset $00. New line. |
| `80:E7D0` | `14 E8` | `80` | `80:E814` | `80:E7CB` | Offset $02. Page wait. |
| `80:E7D2` | `3C E8` | `80` | `80:E83C` | `80:E7CB` | Offset $04. Exit. |
| `80:E7D4` | `4A E8` | `80` | `80:E84A` | `80:E7CB` | Offset $06. Spacing. |
| `80:E7D6` | `5B E8` | `80` | `80:E85B` | `80:E7CB` | Offset $08. Paired transfer A. |
| `80:E7D8` | `61 E8` | `80` | `80:E861` | `80:E7CB` | Offset $0A. Paired transfer B. |
| `80:E7DA` | `B5 E8` | `80` | `80:E8B5` | `80:E7CB` | Offset $0C. Scroll. |
| `80:E7DC` | `42 E9` | `80` | `80:E942` | `80:E7CB` | Offset $0E. Delay. |
| `80:E7DE` | `64 E9` | `80` | `80:E964` | `80:E7CB` | Offset $10. Speed. |
| `80:E7E0` | `6C E9` | `80` | `80:E96C` | `80:E7CB` | Offset $12. Position. |
| `80:E7E2` | `8B E9` | `80` | `80:E98B` | `80:E7CB` | Offset $14. Progress marker. |
| `80:A8DA` | `EE E9 80` | encoded | `80:E9EE` | `80:A8D9` | Launch selector $90 through x1-capsule. The service clears $1F35 and publishes $E6C7 in the slot at $60. |
| `80:E6CA` | `D8 E9` | `80` | `80:E9D8` | `80:E6C9` | Check the startup threshold. |
| `80:E6CD` | `00 81` | `80` | `80:8100` | `80:E6CC` | One more task wait. |
| `80:E700` | `94 E9` | `80` | `80:E994` | `80:E6FF` | Fetch one byte. A retains that byte through PLB. |
| `80:E707` | `C3 E7` | `80` | `80:E7C3` | `80:E706` | All higher values go to command decoding. |
| `80:E7F5` | `FF E6` | `80` | `80:E6FF` | `80:E7F4` | Continue without a wait or column advance. |
| `80:E782` | `FF E6` | `80` | `80:E6FF` | `80:E781` | A nonzero remainder fetches immediately. |
| `80:E812` | `FF E6` | `80` | `80:E6FF` | `80:E811` | Continue fetching. |
| `80:E84E` | `94 E9` | `80` | `80:E994` | `80:E84D` | Read unsigned gap. |
| `80:E859` | `FF E6` | `80` | `80:E6FF` | `80:E858` | Continue. |
| `80:E965` | `94 E9` | `80` | `80:E994` | `80:E964` | Read speed. |
| `80:E96A` | `FF E6` | `80` | `80:E6FF` | `80:E969` | Continue. |
| `80:E96D` | `94 E9` | `80` | `80:E994` | `80:E96C` | Read low. |
| `80:E972` | `94 E9` | `80` | `80:E994` | `80:E971` | Read high. |
| `80:E989` | `FF E6` | `80` | `80:E6FF` | `80:E988` | Continue. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:A8B7

A caller with D = $0E68, DBR $86, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:A8B7   8   8   LDA #$14
80:A8B9   8   8   STA $02           ; Select scene step $14.
80:A8BB   8   8   LDA #$0F
80:A8BD   8   8   STA $00B3         ; Raise the brightness shadow to 15.
80:A8C0   8   8   LDA #$02
80:A8C2   8   8   STA $00C9
80:A8C5   8   8   LDA #$20
80:A8C7   8   8   STA $00CA
80:A8CA   8   8   STZ $00CB
80:A8CD   8   8   STZ $00CC
80:A8D0   8   8   STZ $00CD
80:A8D3   8   8   LDA #$01
80:A8D5   8   8   STA $33           ; Set scene-local delta one.
80:A8D7   8   8   LDA #$90
80:A8D9   8   8   JSL $80E9EE       ; Launch selector $90 through x1-capsule. The service clears $1F35 and publishes $E6C7 in the slot at $60.
80:A8DD   8   8   LDA #$01
80:A8DF   8   8   STA $1F35         ; Re-enable this option after registration and before returning.
80:A8E2   8   8   RTS
```

### 80:E6C7

Text task startup in x1-shared-80e9d8. D zero, DBR $86, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:E6C7   8   8   SEP #$30
80:E6C9   8   8   JSR $E9D8         ; Check the startup threshold.
80:E6CC   8   8   JSR $8100         ; One more task wait.
80:E6CF   8   8   LDA #$04
80:E6D1   8   8   TSB $C0
80:E6D3   8   8   LDA $1F32
80:E6D6   8   8   AND #$3F
80:E6D8   8   8   ASL A             ; Low six selector bits times two.
80:E6D9   8   8   TAX
80:E6DA   8   8   REP #$20
80:E6DC  16   8   LDA $84C886,X     ; Read a bank $84 program word.
80:E6E0  16   8   STA $68           ; Set fetch base.
80:E6E2  16   8   STZ $6C           ; Column zero.
80:E6E4  16   8   STZ $6E           ; Clear attributes and delay.
80:E6E6  16   8   STZ $BC
80:E6E8  16   8   STZ $BE
80:E6EA  16   8   STZ $1F38
80:E6ED  16   8   SEP #$20
80:E6EF   8   8   STZ $1F3C
80:E6F2   8   8   STZ $1F3D
80:E6F5   8   8   INC $6F           ; Initial delay one.
80:E6F7   8   8   LDY #$00
80:E6F9   8   8   LDA $1F33
80:E6FC   8   8   STA $1F36         ; Load initial batch.
80:E6FF   8   8   JSR $E994         ; Fetch one byte. A retains that byte through PLB.
80:E702   8   8   BIT #$80          ; BIT immediate uses bit seven to set Z independently of PLB flags.
80:E704   8   8   BEQ $80:E709      ; A below $80 appends a glyph.
80:E706   8   8   JMP $E7C3         ; All higher values go to command decoding.
```

### 80:E994

Shared byte fetch.

```asm
; Source    M   X   Instruction       Interpretation
80:E994   8   8   PEA $8684
80:E997   8   8   PLB               ; Select DBR $84.
80:E998   8   8   LDA ($68),Y       ; Read through the pointer at D+$68 with byte Y.
80:E99A   8   8   INY               ; Increment Y modulo 256. No implicit pointer advance.
80:E99B   8   8   PLB               ; Set DBR $86 unconditionally. N set, Z clear.
80:E99C   8   8   RTS
```

### 80:E7C3

Command decoding.

```asm
; Source    M   X   Instruction       Interpretation
80:E7C3   8   8   BIT #$40
80:E7C5   8   8   BNE $80:E7E4      ; $C0..FF set attributes.
80:E7C7   8   8   AND #$0F
80:E7C9   8   8   ASL A             ; Other commands double the low nibble.
80:E7CA   8   8   TAX
80:E7CB   8   8   JMP ($E7CE,X)     ; Directory has eleven words before the attribute handler. No bounds check here.
```

### 80:E7E4

Attribute selection.

```asm
; Source    M   X   Instruction       Interpretation
80:E7E4   8   8   AND #$0F
80:E7E6   8   8   ASL A
80:E7E7   8   8   ASL A
80:E7E8   8   8   AND #$1C          ; Only bits zero through two survive in positions two through four.
80:E7EA   8   8   STA $6E           ; Replace the old attribute.
80:E7EC   8   8   LDA $1F32
80:E7EF   8   8   AND #$40
80:E7F1   8   8   LSR A             ; Move selector bit six to priority bit five.
80:E7F2   8   8   TSB $6E           ; OR into the attribute byte.
80:E7F4   8   8   JMP $E6FF         ; Continue without a wait or column advance.
```

### 80:E709

Append one or two inline requests.

```asm
; Source    M   X   Instruction       Interpretation
80:E709   8   8   LDX $A4           ; Byte end cursor.
80:E70B   8   8   STA $0604,X       ; Payload low = glyph.
80:E70E   8   8   LDA $6E
80:E710   8   8   STA $0605,X       ; Payload high = current attribute.
80:E713   8   8   LDA #$80
80:E715   8   8   STA $0600,X       ; Inline control $80.
80:E718   8   8   REP #$21
80:E71A  16   8   LDA $6A
80:E71C  16   8   ADC $6C           ; Add the word column to the base.
80:E71E  16   8   CLC               ; Discard overflow before adding 32.
80:E71F  16   8   ADC #$0020
80:E722  16   8   AND #$07FF
80:E725  16   8   ORA #$0800
80:E728  16   8   STA $0601,X       ; Word destination = ((base + column + 32) AND $07FF) OR $0800.
80:E72B  16   8   INC $6C           ; Increment the column once.
80:E72D  16   8   SEP #$20
80:E72F   8   8   LDA #$02
80:E731   8   8   STA $0603,X       ; Length two.
80:E734   8   8   TXA
80:E735   8   8   CLC
80:E736   8   8   ADC #$06
80:E738   8   8   STA $A4           ; Advance the byte end by six.
80:E73A   8   8   LDA $1F35
80:E73D   8   8   BEQ $80:E777      ; Without the option go directly to the batch gate.
80:E73F   8   8   LDX $A4
80:E741   8   8   LDA $05FE,X       ; Reload at $05FE plus the new byte end. Ordinarily this is the previous payload low.
80:E744   8   8   CMP #$20
80:E746   8   8   BEQ $80:E777      ; Suppress the second request on $20.
80:E748   8   8   LDA #$2B
80:E74A   8   8   STA $0604,X       ; Extra payload low $2B.
80:E74D   8   8   LDA $6E
80:E74F   8   8   STA $0605,X       ; Reuse the attribute.
80:E752   8   8   LDA #$80
80:E754   8   8   STA $0600,X       ; Same control.
80:E757   8   8   REP #$21
80:E759  16   8   LDA $6A
80:E75B  16   8   ADC $6C
80:E75D  16   8   CLC
80:E75E  16   8   ADC #$0020
80:E761  16   8   AND #$07FF
80:E764  16   8   ORA #$0800
80:E767  16   8   STA $0601,X       ; Target the incremented column.
80:E76A  16   8   SEP #$20
80:E76C   8   8   LDA #$02
80:E76E   8   8   STA $0603,X       ; Length two. No second column increment.
80:E771   8   8   TXA
80:E772   8   8   CLC
80:E773   8   8   ADC #$06
80:E775   8   8   STA $A4           ; Advance byte end another six.
```

### 80:E777

Batch boundary in x1-shared-80e9d8.

```asm
; Source    M   X   Instruction       Interpretation
80:E777   8   8   LDA $1F36
80:E77A   8   8   BMI $80:E784      ; A negative count bypasses decrement.
80:E77C   8   8   DEC $1F36         ; Only one decrement even if two requests were appended.
80:E77F   8   8   BEQ $80:E784
80:E781   8   8   JMP $E6FF         ; A nonzero remainder fetches immediately.
```

### 80:E7F7

Command $80, next line.

```asm
; Source    M   X   Instruction       Interpretation
80:E7F7   8   8   REP #$21
80:E7F9  16   8   LDA $6A
80:E7FB  16   8   ADC #$0020        ; Advance base by 32.
80:E7FE  16   8   AND #$07FF
80:E801  16   8   ORA #$0800
80:E804  16   8   STA $6A           ; Apply the same mask and origin.
80:E806  16   8   STZ $6C           ; Reset column.
80:E808  16   8   TYA
80:E809  16   8   ADC $68           ; Add consumed Y to the program pointer. Carry is still from the base plus 32. Normal $08xx..0Fxx bases cannot set it.
80:E80B  16   8   STA $68
80:E80D  16   8   SEP #$20
80:E80F   8   8   LDY #$00          ; Restart Y at zero.
80:E811   8   8   JMP $E6FF         ; Continue fetching.
```

### 80:E84A

Command $83, spacing.

```asm
; Source    M   X   Instruction       Interpretation
80:E84A   8   8   LDA #$00
80:E84C   8   8   XBA               ; Clear hidden high byte.
80:E84D   8   8   JSR $E994         ; Read unsigned gap.
80:E850   8   8   REP #$21
80:E852  16   8   ADC $6C
80:E854  16   8   STA $6C           ; Add to word column.
80:E856  16   8   SEP #$20
80:E858   8   8   JMP $E6FF         ; Continue.
```

### 80:E964

Command $88, delay.

```asm
; Source    M   X   Instruction       Interpretation
80:E964   8   8   JSR $E994         ; Read speed.
80:E967   8   8   STA $6F           ; Set per-character delay.
80:E969   8   8   JMP $E6FF         ; Continue.
```

### 80:E96C

Command $89, position.

```asm
; Source    M   X   Instruction       Interpretation
80:E96C   8   8   JSR $E994         ; Read low.
80:E96F   8   8   STA $6A
80:E971   8   8   JSR $E994         ; Read high.
80:E974   8   8   STA $6B
80:E976   8   8   REP #$20
80:E978  16   8   LDA $BE
80:E97A  16   8   AND #$01F8        ; Extract the row-aligned portion of vertical scroll.
80:E97D  16   8   ASL A
80:E97E  16   8   ASL A
80:E97F  16   8   CLC
80:E980  16   8   ADC $6A           ; Add four times that offset to the supplied base.
80:E982  16   8   STA $6A
80:E984  16   8   STZ $6C           ; Column zero.
80:E986  16   8   SEP #$20
80:E988   8   8   JMP $E6FF         ; Continue.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f3cf-3d.md`
- `docs/parity/native-code/x1/x1-shared-80e9d8.md`
- `docs/parity/native-code/x1/x1-shared-8089e1.md`
- `docs/parity/native-code/x1/x1-shared-80a520.md`
- `docs/parity/native-code/x1/x1-shared-808147.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs`
- `XSharp.Tests/X1CapsuleDialogueNativeTaskTests.cs`
- `tools/parity/test_x1_bank80_returns.py`

## Open questions

- Regression case. Test all 64 attribute commands with both priorities. Place a glyph at word $0FFF and check the optional second request wraps to $0800. The next glyph also targets $0800. Repeat with space, then with a synthetic queue cursor of $FC, where the first payload lands at $0700 and the space test reads $0600 after cursor wrap.
- X1CapsuleDialogueTextControl.Advance emits one WriteTile per glyph and computes the same priority, column and destination for the reviewed ordinary case. Its capsule subset omits the extra $2B request enabled by this separate scene. Compare ordered queue entries before extending that control to other scripts. A high-level visible string alone would miss the provisional overwrite.
- Tests use a short synthetic stream in the low WRAM mirror and invoke the actual scene launcher and decoder. They stop at the existing batch gate. The $FC case is a width boundary, with no evidence of a live overflow. Script content, rendered glyphs, other command ranges and non-X1 dialogue timing remain separate.
