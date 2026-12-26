# X2 — Stage Select conditionally appends two base and three independent template groups

Entry `$00:BD62` at file offset `$003D62` in the unheadered image. This phase runs immediately after initialization with D=$1E58, DBR=$06, byte registers and decimal clear. The five byte offsets at +$02 select one action per call. Count +$2C at least eight selects templates zero and one together. The next three actions each test bit six of a different weapon byte and may append template 3, 4 or 5. Last, ordinal +$27 increases once per additional request, producing template 6 and higher. The transition call issues no transfer and changes the outer phase to four.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu D | +$02 | 1 | Even byte displacement into the local table. | `00:BD62`, `00:BD85`, `00:BD95`, `00:BDA5`, `00:BDB7`, `00:BDD9` |
| Menu D | +$2C | 1 | Startup count compared with eight. | `00:BD71`, `00:BD73` |
| Low WRAM | $1FC1 | 1 | Bit six admits template three. | `00:BD88`, `00:BD8B` |
| Low WRAM | $1FC9 | 1 | Bit six admits template four. | `00:BD98`, `00:BD9B` |
| Low WRAM | $1FBD | 1 | Bit six admits template five. | `00:BDA8`, `00:BDAB` |
| Menu D | +$27 | 1 | Ordinal of the last extra request. | `00:BDB3`, `00:BDBF`, `00:BDCB` |
| Low WRAM | $1FAE | 1 | Unsigned limit tested before the local maximum. | `00:BDBA`, `00:BDC1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:BD67` | `71 BD` | `00` | `00:BD71` | `00:BD64` | Base pair. |
| `00:BD69` | `88 BD` | `00` | `00:BD88` | `00:BD64` | Template three. |
| `00:BD6B` | `98 BD` | `00` | `00:BD98` | `00:BD64` | Template four. |
| `00:BD6D` | `A8 BD` | `00` | `00:BDA8` | `00:BD64` | Template five. |
| `00:BD6F` | `BA BD` | `00` | `00:BDBA` | `00:BD64` | Additional variant templates. |
| `00:BD7A` | `17 AD 2A` | encoded | `2A:AD17` | `00:BD79` | Append template zero. |
| `00:BD80` | `17 AD 2A` | encoded | `2A:AD17` | `00:BD7F` | Append template one after it without a wait. |
| `00:BD90` | `17 AD 2A` | encoded | `2A:AD17` | `00:BD8F` | Append template 3. |
| `00:BDA0` | `17 AD 2A` | encoded | `2A:AD17` | `00:BD9F` | Append template 4. |
| `00:BDB0` | `17 AD 2A` | encoded | `2A:AD17` | `00:BDAF` | Append template 5. |
| `00:BDD1` | `17 AD 2A` | encoded | `2A:AD17` | `00:BDD0` | Issue the single extra request, retaining this substate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:BD62

Second-level dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:BD62   8   8   LDX $02
00:BD64   8   8   JMP ($BD67,X)     ; Five words addressed by +$02.
```

### 00:BD71

Combined base group.

```asm
; Source    M   X   Instruction       Interpretation
00:BD71   8   8   LDA $2C
00:BD73   8   8   CMP #$08          ; Unsigned count from the previous initialization.
00:BD75   8   8   BCC $00:BD83      ; Below eight suppresses both calls.
00:BD77   8   8   LDA #$00
00:BD79   8   8   JSL $2AAD17       ; Append template zero.
00:BD7D   8   8   LDA #$01
00:BD7F   8   8   JSL $2AAD17       ; Append template one after it without a wait.
00:BD83   8   8   LDA #$02
00:BD85   8   8   STA $02           ; Advance to the first independent gate.
00:BD87   8   8   RTS
```

### 00:BD88

Independent bit-six gate 1.

```asm
; Source    M   X   Instruction       Interpretation
00:BD88   8   8   BIT $1FC1         ; BIT copies bit six from the full byte to V.
00:BD8B   8   8   BVC $00:BD93      ; Skip the request if V is clear.
00:BD8D   8   8   LDA #$03
00:BD8F   8   8   JSL $2AAD17       ; Append template 3.
00:BD93   8   8   LDA #$04
00:BD95   8   8   STA $02           ; Advance to offset 4.
00:BD97   8   8   RTS
```

### 00:BD98

Independent bit-six gate 2.

```asm
; Source    M   X   Instruction       Interpretation
00:BD98   8   8   BIT $1FC9         ; BIT copies bit six from the full byte to V.
00:BD9B   8   8   BVC $00:BDA3      ; Skip the request if V is clear.
00:BD9D   8   8   LDA #$04
00:BD9F   8   8   JSL $2AAD17       ; Append template 4.
00:BDA3   8   8   LDA #$06
00:BDA5   8   8   STA $02           ; Advance to offset 6.
00:BDA7   8   8   RTS
```

### 00:BDA8

Independent bit-six gate 3.

```asm
; Source    M   X   Instruction       Interpretation
00:BDA8   8   8   BIT $1FBD         ; BIT copies bit six from the full byte to V.
00:BDAB   8   8   BVC $00:BDB3      ; Skip the request if V is clear.
00:BDAD   8   8   LDA #$05
00:BDAF   8   8   JSL $2AAD17       ; Append template 5.
00:BDB3   8   8   STZ $27           ; Reset the extra ordinal whether or not the call ran.
00:BDB5   8   8   LDA #$08
00:BDB7   8   8   STA $02           ; Advance to offset 8.
00:BDB9   8   8   RTS
```

### 00:BDBA

One extra request per admitted visit.

```asm
; Source    M   X   Instruction       Interpretation
00:BDBA   8   8   LDA $1FAE         ; Read the game variant byte.
00:BDBD   8   8   BEQ $00:BDD5      ; Zero transitions immediately.
00:BDBF   8   8   LDA $27
00:BDC1   8   8   CMP $1FAE         ; Compare prior ordinal with variant.
00:BDC4   8   8   BCS $00:BDD5      ; Equality stops.
00:BDC6   8   8   CMP #$05
00:BDC8   8   8   BCS $00:BDD5      ; Reject a prior value of five or more.
00:BDCA   8   8   INC A             ; Increment before computing the selector.
00:BDCB   8   8   STA $27
00:BDCD   8   8   CLC
00:BDCE   8   8   ADC #$05          ; New ordinal plus five.
00:BDD0   8   8   JSL $2AAD17       ; Issue the single extra request, retaining this substate.
00:BDD4   8   8   RTS
```

### 00:BDD5

Advance to the brightness phase.

```asm
; Source    M   X   Instruction       Interpretation
00:BDD5   8   8   LDA #$04
00:BDD7   8   8   STA $01           ; Offset four.
00:BDD9   8   8   STZ $02           ; Clear the next substate.
00:BDDB   8   8   STZ $03
00:BDDD   8   8   RTS               ; RTS with A.low four and N=Z=0.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-hunter-rotation.md`
- `docs/parity/native-code/x2/x2-pool-f653-25.md`
- `docs/parity/native-code/x2/x2-pool-f653-3d.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `tools/parity/test_x2_bank00_select.py`

## Open questions

- All eight combinations of the three independent gates are exercised with the other bits set on rejected entries. In the integrated all-weapons case and variant four the queue ends after visits 2 through 9 are 160,44,64,22,64,40,46,46, draining the short queue between visits. In the zero-weapons, zero-variant case every end is zero. The offset four transition takes visit 10 or 6 respectively.
- Forced variant five with prior ordinal four passes both comparisons. The subsequent increment selects 10, whose two directory bytes are also the start of template zero at $06:99A0. They resolve to $06:6D0C. The test stops before the dependent read. A prior ordinal of five and variant six hit the local cap. The known $9A6E variant-five branch takes a separate post-stage route. There is no evidence here that the injected selector reaches Stage Select normally.
- NativeStageExitRules.CanExit applies a separate single-weapon and variant gate. Counting completed levels or reusing that Boolean cannot reproduce the three independent tests and the ordered requests. Confirm the permitted variant set at Stage Select admission before deciding how to handle selector ten in the host.
