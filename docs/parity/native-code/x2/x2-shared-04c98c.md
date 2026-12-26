# X2 — Flame Stag head flame uses horizontal carry in its vertical anchor

Entry `$04:C98C` at file offset `$02498C` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $38 body or its indicated companion. For role two, X16 points to the owner and Y16 indexes four-byte records in bank six. The head adds a signed mirrored offset to the owner X word. The carry out of that ADC survives both the vertical byte extraction and sign extension. The Y addition therefore includes one extra pixel whenever that unsigned word sum overflows. This occurs for negative effective X offsets at ordinary room coordinates.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $38 role 0 | +$01 | 1 | Owner phase four retires the head immediately. Phase zero permits zero HP. | `04:C974`, `04:C980` |
| Type 3 ID $38 role 0 | +$05 | 2 | Owner integer X before the first addition. | `04:C9B1` |
| Type 3 ID $38 role 0 | +$08 | 2 | Owner integer Y receives the propagated carry. | `04:C9C7` |
| Type 3 ID $38 role 0 | +$0F | 1 | Low six animation flag bits select the anchor. | `04:C98E` |
| Type 3 ID $38 role 0 | +$11 | 1 | Owner facing, read through a word starting one byte earlier as well. | `04:C99A`, `04:C9D2` |
| Type 3 ID $38 role 0 | +$27 | 1 | Low seven owner health bits. | `04:C985` |
| Type 3 ID $38 role 2 | +$01 | 1 | Head lifetime. | `04:C923`, `04:C92E` |
| Type 3 ID $38 role 2 | +$05 | 2 | Head integer X. | `04:C9B4` |
| Type 3 ID $38 role 2 | +$08 | 2 | Head integer Y. | `04:C9CA` |
| Type 3 ID $38 role 2 | +$10 | 1 | Resource key $5D. | `04:C949` |
| Type 3 ID $38 role 2 | +$11 | 1 | Independent orientation and palette. | `04:C941`, `04:C96E`, `04:C9DA`, `04:C9E5` |
| Type 3 ID $38 role 2 | +$12 | 1 | Submission priority eight. | `04:C945` |
| Type 3 ID $38 role 2 | +$16 | 1 | Animation group $58. | `04:C960` |
| Type 3 ID $38 role 2 | +$18 | 1 | Assigned graphics entry. | `04:C934` |
| Type 3 ID $38 role 2 | +$20 | 2 | Initial pointer $D0CC. | `04:C95A` |
| Type 3 ID $38 role 2 | +$33 | 2 | Back pointer to the body. | `04:C972` |
| Type 3 ID $38 role 2 | +$35 | 1 | Last script selector. | `04:C953`, `04:C9EA`, `04:C9EE` |
| Low WRAM | $0000 | 2 | Zero-extended offset scratch. Bank seven low WRAM aliases the low byte. | `04:C9A6`, `04:C9BC` |
| Bank $7F | $CD90 | 1 | Head suppression gate. | `04:C9FC` |
| Bank $7F | $CD91 | 1 | Powered attribute override. | `04:C962` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C928` | `2C C9` | `04` | `04:C92C` | `04:C925` | Head phase offset $00. |
| `04:C92A` | `62 C9` | `04` | `04:C962` | `04:C925` | Head phase offset $02. |
| `04:C958` | `CC D0` | `06` | `06:D0CC` | `04:C957` | Start of the four-byte anchor records. |
| `04:C97E` | `07 CA` | `04` | `04:CA07` | `04:C97D` | Retire the head. |
| `04:C9F3` | `90 C6 08` | encoded | `08:C690` | `04:C9F2` | Install the new script with byte indices. |
| `04:C9F9` | `73 C6 08` | encoded | `08:C673` | `04:C9F8` | Advance the head even if hidden. |
| `04:CA03` | `59 D8 00` | encoded | `00:D859` | `04:CA02` | Submit the independent head. |
| `04:CA08` | `5C DB 00` | encoded | `00:DB5C` | `04:CA07` | Release the actor. The zero-HP branch also executes this call in X16. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D0CC` | `0350CC` | `04:C9E7`, `04:C997`, `04:C9E0` | 38 | 4 | 1 + 2 + 1 | 152 | Selector, packed signed X and Y and orientation mask. The 38-row domain follows the body animation flags and the isolated controls. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C923

Role-two lifetime dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:C923   8   8   LDX $01           ; Read the child lifetime.
04:C925   8   8   JMP ($C928,X)     ; Jump via the two local handler words.
```

### 04:C92C

Initialize and continue into the owner check.

```asm
; Source    M   X   Instruction       Interpretation
04:C92C   8   8   LDA #$02
04:C92E   8   8   STA $01           ; Set active phase.
04:C930   8   8   LDA $7F825D       ; Fetch the graphics assignment for key $5D.
04:C934   8   8   STA $18
04:C936   8   8   LDA $11
04:C938   8   8   AND #$C0
04:C93A   8   8   ORA $7F835D       ; Merge existing orientation and the resource attributes.
04:C93E   8   8   CLC
04:C93F   8   8   ADC #$02          ; Add two before the powered override.
04:C941   8   8   STA $11
04:C943   8   8   LDA #$08
04:C945   8   8   STA $12           ; Select submission priority eight.
04:C947   8   8   LDA #$5D
04:C949   8   8   STA $10           ; Save the graphics key.
04:C94B   8   8   LDA #$02
04:C94D   8   8   STA $26           ; Set the two contact bytes to two.
04:C94F   8   8   STA $27
04:C951   8   8   STZ $30           ; Clear the interaction gate.
04:C953   8   8   STZ $35           ; Clear the prior selector.
04:C955   8   8   REP #$20
04:C957  16   8   LDA #$D0CC        ; Install the same bank-six address used by the anchor table.
04:C95A  16   8   STA $20
04:C95C  16   8   SEP #$20
04:C95E   8   8   LDA #$58
04:C960   8   8   STA $16           ; Use body animation group $58.
```

### 04:C962

Powered attributes and explicit defeat.

```asm
; Source    M   X   Instruction       Interpretation
04:C962   8   8   LDA $7FCD91       ; Read the shared power byte.
04:C966   8   8   BEQ $04:C970
04:C968   8   8   LDA $11
04:C96A   8   8   AND #$F1
04:C96C   8   8   ORA #$0C          ; Force palette bits to $0C when set.
04:C96E   8   8   STA $11
04:C970   8   8   REP #$10          ; Widen index registers.
04:C972   8  16   LDX $33           ; Fetch the owner address from the child.
04:C974   8  16   LDA $0001,X
04:C977   8  16   CMP #$04          ; Owner phase four means defeat.
04:C979   8  16   BNE $04:C980      ; Other phases still need the HP rule.
04:C97B   8  16   SEP #$10          ; Restore byte indexes on this exit.
04:C97D   8   8   JMP $CA07         ; Retire the head.
```

### 04:C980

Allow the introduction with HP zero.

```asm
; Source    M   X   Instruction       Interpretation
04:C980   8  16   LDA $0001,X       ; Read the owner phase again.
04:C983   8  16   BEQ $04:C98C      ; The introduction bypasses HP.
04:C985   8  16   LDA $0027,X
04:C988   8  16   AND #$7F          ; Ignore the display bit.
04:C98A   8  16   BEQ $04:CA07      ; Zero HP branches directly to cleanup with indexes still wide.
```

### 04:C98C

Compute the origin, orient and select the animation.

```asm
; Source    M   X   Instruction       Interpretation
04:C98C   8  16   REP #$20          ; Widen A as well as the live owner index.
04:C98E  16  16   LDA $000F,X       ; Read owner flags and the following byte.
04:C991  16  16   AND #$003F        ; Keep the low six bits.
04:C994  16  16   ASL A
04:C995  16  16   ASL A             ; The second shift makes a byte displacement and leaves C clear.
04:C996  16  16   TAY
04:C997  16  16   LDA $D0CD,Y       ; Read the packed X and Y offset bytes.
04:C99A  16  16   BIT $0010,X       ; Word BIT obtains V from owner attribute bit six, preserving C.
04:C99D  16  16   BVC $04:C9A3
04:C99F  16  16   EOR #$00FF        ; Complement only the horizontal byte when facing right.
04:C9A2  16  16   INC A             ; Complete the negation without writing carry.
04:C9A3  16  16   AND #$00FF
04:C9A6  16  16   STA $0000         ; Store the low offset byte at mirrored WRAM zero.
04:C9A9  16  16   BIT $FFFF         ; Word BIT obtains N from $07:0000, the same scratch byte.
04:C9AC  16  16   BPL $04:C9B1
04:C9AE  16  16   ORA #$FF00        ; Sign-extend a negative value without changing carry.
04:C9B1  16  16   ADC $0005,X       ; Add the owner integer X. Its carry survives through the Y calculation.
04:C9B4  16  16   STA $05           ; Publish integer X.
04:C9B6  16  16   LDA $D0CE,Y       ; Read the Y offset with the row flags in the high byte.
04:C9B9  16  16   AND #$00FF
04:C9BC  16  16   STA $0000         ; Store Y for the same mirrored sign test.
04:C9BF  16  16   BIT $FFFF         ; BIT obtains N and preserves the horizontal carry.
04:C9C2  16  16   BPL $04:C9C7
04:C9C4  16  16   ORA #$FF00        ; Sign extension still preserves carry.
04:C9C7  16  16   ADC $0008,X       ; Add owner integer Y and the horizontal carry.
04:C9CA  16  16   STA $08           ; Publish integer Y.
04:C9CC  16  16   SEP #$20
04:C9CE   8  16   LDA #$40          ; Clear horizontal orientation.
04:C9D0   8  16   TRB $11
04:C9D2   8  16   LDA $0011,X
04:C9D5   8  16   AND #$40
04:C9D7   8  16   EOR $D0CF,Y       ; XOR the owner orientation with the row flags.
04:C9DA   8  16   TSB $11
04:C9DC   8  16   LDA #$80
04:C9DE   8  16   TRB $11           ; Clear vertical orientation before reapplying that bit alone.
04:C9E0   8  16   LDA $D0CF,Y
04:C9E3   8  16   AND #$80
04:C9E5   8  16   TSB $11
04:C9E7   8  16   LDA $D0CC,Y       ; Read the script selector.
04:C9EA   8  16   CMP $35           ; Compare with the cached value.
04:C9EC   8  16   BEQ $04:C9F6      ; Skip restart when unchanged, still in X16.
04:C9EE   8  16   STA $35           ; Save the new selector.
04:C9F0   8  16   SEP #$10
04:C9F2   8   8   JSL $08C690       ; Install the new script with byte indices.
```

### 04:C9F6

Tick before testing suppression.

```asm
; Source    M   X   Instruction       Interpretation
04:C9F6   8  16   SEP #$10          ; Normalize to X8 on the unchanged path. Also reached in X8 after a restart.
04:C9F8   8   8   JSL $08C673       ; Advance the head even if hidden.
04:C9FC   8   8   LDA $7FCD90       ; Read the suppression byte.
04:CA00   8   8   BNE $04:CA06      ; Suppression skips only submission.
04:CA02   8   8   JSL $00D859       ; Submit the independent head.
04:CA06   8   8   RTS               ; Return to the role dispatcher.
```

### 04:CA07

Retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:CA07   8   8   JSL $00DB5C       ; Release the actor. The zero-HP branch also executes this call in X16.
04:CA0B   8   8   RTS               ; Return to the outer role handler.
```

## Sources

- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-04c250.md`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Timing.md`
- `docs/bosses/review/flame-stag/Terrain.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagAnimation.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagProjectile.cs`
- `XSharp.Bosses.X2/FlameStagShot.cs`
- `XSharp.Tests/X2FlameStagTerrainTests.cs`
- `XSharp.Tests/X2FlameStagProjectileTests.cs`
- `tools/parity/test_x2_bank04_stag.py`

## Open questions

- head_anchor_samples covers all 38 rows in both orientations, with flag bits six and seven also set to prove the index mask. At (100,160) the Y carry occurs for 22 left-facing and 11 right-facing rows. At X=0 it never occurs. At X=$FFFF it occurs for the 33 nonzero offsets in each orientation. For anchor 14 facing left with Y=160, X=13 produces ($FFFF,138), X=14 produces (0,139), and X=15 produces (1,139). Both initial carry states agree.
- The $04:C9A9 and $04:C9BF word BIT instructions start at $06:FFFF. Their high byte at $07:0000 observes the low WRAM scratch mirror just populated by STA $0000. Bit seven of that scratch byte supplies N. Both BIT operations preserve C, as do the conditional ORA instructions. The isolated test checks the temporary byte, carry and 16-bit A immediately before the Y addition.
- entry_head_samples uses the event coordinates, loader completion, standing player position and held camera of the room probes. t0 is admission. From t1 through t237 in stage 04 the body precedes the head on every visit. The first carry occurs at t26, owner (3557,624.25) facing right, flags $0F. The head integer position is (3553,588). Stage 12 gives (1489,1348) at t22, from owner (1493,1384.75). Carry contributes on 203 of 237 updates and 208 of 238 respectively.
- FlameStagProjectile.Head uses the matching offset and orientation tables, then adds anchor.Y independently. For the same input that expression gives 587 and 1347 in the first differing rows. At t1 it agrees in both rooms because mirroring anchor 14 makes its X offset positive. Compare after body.Advance and then head.Advance on each visit, including spawn. These results concern integer origins and script clocks only. Renderer alignment and the entity scheduler require separate evidence.
- Zero owner mode bypasses the HP check. Mode four retires the head with byte indices. A different nonzero mode and zero masked HP reaches the same retirement while still in X16. The owner suppression byte skips only submission. Script selection and ticking still occur, including the first tick after a selector change.
