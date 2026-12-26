# X2 — Stage 03/5 role ten, eight short palette updates independent of the exit signal

Entry `$2F:FAF6` at file offset `$17FAF6` in the unheadered image. The second $00:A6C6 call at $A495 passes role $0A after role eight. D is the actor and DBR=$06. The first visit shares the $FA8B setup. On subsequent active visits this separate handler consumes the one-byte timer without polling $1F54. On expiry the source is $05:FEB8 + 16 times the low frame byte. $FDB1 receives M16, X8, X=$50 and Y=$0E, returning with M8 and X8. Eight descending word transfers touch $0342..$0351 inclusive. The first call marks the palette dirty before the caller increments the frame. Frame eight selects the common cleanup mode.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Mode, changed to four at frame eight. | `2F:FAF6`, `2F:FB31` |
| Actor at D | +$33 | 1 | Timer, 79 after each transfer. | `2F:FB01`, `2F:FB07` |
| Actor at D | +$36 | 1 | Current frame, then number of bands submitted. | `2F:FB10`, `2F:FB27`, `2F:FB29` |
| Low WRAM | $0010 | 3 | Absolute long pointer to the selected bank-five band. | `2F:FB0B`, `2F:FB1D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:FAFB` | `8B FA` | `2F` | `2F:FA8B` | `2F:FAF8` | Shared one-count initialization |
| `2F:FAFD` | `01 FB` | `2F` | `2F:FB01` | `2F:FAF8` | Eight short bands |
| `2F:FAFF` | `8D F9` | `2F` | `2F:F98D` | `2F:FAF8` | Common cleanup |
| `2F:FB25` | `B1 FD` | `2F` | `2F:FDB1` | `2F:FB24` | Copy eight words and return with A8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:FAF6

Choose the shared initializer or a separate active handler

```asm
; Source    M   X   Instruction       Interpretation
2F:FAF6   8   8   LDX $01           ; Read the mode.
2F:FAF8   8   8   JMP ($FAFB,X)     ; Jump through the local mode words.
```

### 2F:FB01

Form the 16-byte-stride long source and copy eight words

```asm
; Source    M   X   Instruction       Interpretation
2F:FB01   8   8   DEC $33           ; Consume one timer count.
2F:FB03   8   8   BNE $2F:FB33      ; Nonzero returns without checking the scene signal.
2F:FB05   8   8   LDA #$4F          ; Load 79.
2F:FB07   8   8   STA $33           ; Reset the delay.
2F:FB09   8   8   LDA #$05          ; Select bank five.
2F:FB0B   8   8   STA $0012         ; Store pointer bank.
2F:FB0E   8   8   REP #$20          ; Widen A only.
2F:FB10  16   8   LDA $36           ; Fetch the frame and its neighbor together.
2F:FB12  16   8   AND #$00FF        ; Keep the low byte.
2F:FB15  16   8   ASL A             ; Multiply by two.
2F:FB16  16   8   ASL A             ; Multiply by four.
2F:FB17  16   8   ASL A             ; Multiply by eight.
2F:FB18  16   8   ASL A             ; Multiply by sixteen.
2F:FB19  16   8   CLC               ; Clear carry.
2F:FB1A  16   8   ADC #$FEB8        ; Add the base offset.
2F:FB1D  16   8   STA $0010         ; Complete the long source address.
2F:FB20  16   8   LDX #$50          ; Select the highest destination word at $0350.
2F:FB22  16   8   LDY #$0E          ; Select the highest source word at offset fourteen.
2F:FB24  16   8   JSR $FDB1         ; Copy eight words and return with A8.
```

### 2F:FB27

Check the post-transfer frame using byte A

```asm
; Source    M   X   Instruction       Interpretation
2F:FB27   8   8   INC $36           ; Increment after publishing the current band.
2F:FB29   8   8   LDA $36           ; Read the new frame.
2F:FB2B   8   8   CMP #$08          ; Test for eight.
2F:FB2D   8   8   BNE $2F:FB33      ; Keep active until equality.
2F:FB2F   8   8   LDA #$04          ; Select cleanup.
2F:FB31   8   8   STA $01           ; Set mode four for the following dispatch.
2F:FB33   8   8   RTL               ; Return long.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-00a409.md`
- `docs/parity/native-code/x2/x2-shared-2ffb34.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `tools/parity/test_x2_banks15_29.py`
- `tools/parity/test_x2_late_successors.py`

## Open questions

- Count from initialization after the two successful requests. With $1F54=$FF throughout, role eight releases on visit three. Role ten transfers on visits 2,81,160,239,318,397,476,555. Its mode becomes four immediately after the eighth transfer and the actor is cleared on the following dispatch. The test checks the ordered destination addresses, unmodified sentinels at $0340 and $0352, and the exact 16 bytes against private ROM reads. It saves no palette data.
- This schedule assumes uninterrupted admissions at a fixed phase. The final controller and the active camera path in XSharp would need independent lifetimes for the two roles. Verify how long the real scene continues dispatching each actor and which transfers reach CGRAM before the next scene.
