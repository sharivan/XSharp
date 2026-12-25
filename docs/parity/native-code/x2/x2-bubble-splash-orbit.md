# X2 — Bubble Splash orbit, visibility and receiver contacts

A charged child follows its emitter before it can enter the draw queue. The receiver checks its own visibility before scanning the nine weapon slots. The child already has a hit descriptor and an open collision gate during the wait. The 8-bit dispatch entries and local REP/SEP transitions determine the decoded widths. Bank $06 supplies the short data references.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child DP | +$01 | 1 | Even byte offset into the main state table. $00 installs the child, $02 follows the parent and $0A schedules retirement. | `01:A01A`, `01:A02D`, `01:A0A9` |
| Child DP | +$02 | 1 | Substate offset. $00 waits and $02 advances the orbit. | `01:A08C`, `01:A09B` |
| Child DP | +$0B | 1 | One-based slot in the seven-entry animation and trajectory tables. | `01:A04E`, `01:A064` |
| Child DP | +$0C | 2 | Address of the parent emitter record in low memory. | `01:A070` |
| Emitter + X index | +$22, +$24 | 2 | Previous integer X and Y, one word each. Current values are read from +$05 and +$08. | `01:A072`, `01:A076`, `01:A07E`, `01:A082` |
| Child DP | +$05, +$08 | 2 | World X and Y integer parts, one word each. The preceding fractional bytes are untouched by parent tracking. | `01:A07C`, `01:A088` |
| Child DP | +$20 | 2 | Hit descriptor offset in the current data bank. | `01:A045`, `08:D86D` |
| Child DP | +$30 | 1 | Zero permits the receiver to test this weapon slot. | `01:A033`, `08:D7B6` |
| Child DP | +$37 | 1 | Initial wait in updates. Decrement before testing for zero. | `01:A095`, `01:A097` |
| Child DP | +$39 | 2 | Script cursor in bank $06. The word advances six bytes per nonempty row. | `01:A056`, `01:A05B`, `01:A0FE`, `01:A11D` |
| Child DP | +$3B | 1 | Row countdown decremented on each active update. | `01:A09E`, `01:A102` |
| Orbit row | +$00 | 1 | Duration copied into the countdown. Zero terminates the script. | `01:A0FE`, `01:A100` |
| Orbit row | +$01 | 1 | Draw queue copied into the child at +$12. | `01:A106`, `01:A108` |
| Orbit row | +$02, +$04 | 2 | Signed horizontal and vertical Q8.8 velocities, one word each, copied to +$1A and +$1C. The first pair is $0680 and $0180, yielding +6.5 and -1.5 pixels in screen coordinates. | `01:A10D`, `01:A10F`, `01:A113`, `01:A115` |
| Receiver DP | +$0E | 1 | Receiver visibility gate before the weapon scan. | `08:D7A8`, `08:D7AA` |
| Receiver DP | +$20 | 2 | Null rejects the contact independently of the weapon descriptor. | `08:D866`, `08:D86B` |
| Weapon array | $10D8 + $40 * i | 64 | Nine slots. Skip records with zero at +$00 or nonzero at +$30. | `08:D7AC`, `08:D7B1`, `08:D7B6`, `08:D7C7`, `08:D7CB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A01F` | `2B A0` | `01` | `01:A02B` | `01:A01C` | Initial handler in the child table. |
| `01:A021` | `6E A0` | `01` | `01:A06E` | `01:A01C` | Common update for waiting and moving children. |
| `01:A043` | `3D B8` | `06` | `06:B83D` | `01:A042` | Immediate offset of the seven-pixel half-extent contact descriptor. Data bank $06. |
| `01:A048` | `7A 9D` | `05` | `05:9D7A` | `01:A047` | Graphics directory offset stored at +$31. The graphics reader uses bank $05. |
| `06:B84F` | `5D B8` | `06` | `06:B85D` | `01:A053` | Script pointer for slot 1. High byte read at $01:A058. |
| `06:B851` | `5D B8` | `06` | `06:B85D` | `01:A053` | Script pointer for slot 2. High byte read at $01:A058. |
| `06:B853` | `5D B8` | `06` | `06:B85D` | `01:A053` | Script pointer for slot 3. High byte read at $01:A058. |
| `06:B855` | `5D B8` | `06` | `06:B85D` | `01:A053` | Script pointer for slot 4. High byte read at $01:A058. |
| `06:B857` | `5D B8` | `06` | `06:B85D` | `01:A053` | Script pointer for slot 5. High byte read at $01:A058. |
| `06:B859` | `5D B8` | `06` | `06:B85D` | `01:A053` | Script pointer for slot 6. High byte read at $01:A058. |
| `06:B85B` | `5D B8` | `06` | `06:B85D` | `01:A053` | Script pointer for slot 7. High byte read at $01:A058. |
| `01:A05E` | `FE A0` | `01` | `01:A0FE` | `01:A05D` | Prime the row cursor before selecting the animation. |
| `01:A091` | `95 A0` | `01` | `01:A095` | `01:A08E` | Wait substate at offset zero. |
| `01:A093` | `9E A0` | `01` | `01:A09E` | `01:A08E` | Active orbit at offset two. |
| `01:A0A3` | `FE A0` | `01` | `01:A0FE` | `01:A0A2` | Reload a row on countdown expiry. |
| `01:A0AC` | `AF D9 00` | encoded | `00:D9AF` | `01:A0AB` | Move using the current velocity. |
| `01:A0B0` | `73 C6 08` | encoded | `08:C673` | `01:A0AF` | Advance animation. |
| `01:A0B4` | `B8 C9 08` | encoded | `08:C9B8` | `01:A0B3` | Prepare graphics. |
| `01:A0B8` | `59 D8 00` | encoded | `00:D859` | `01:A0B7` | Tail-call the draw routine. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Validate the two descriptors before comparing coordinates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:A01A

Use the byte offset directly. The dispatch starts on the LDX after the preceding long jump.

```asm
; Source    M   X   Instruction       Interpretation
01:A01A   8   8   LDX $01           ; Read the child state as an even byte offset.
01:A01C   8   8   JMP ($A01F,X)     ; Enter the handler through a word in bank $01.
```

### 01:A02B

Prepare a charged bubble. Its collision descriptor and script are installed before the first wait update.

```asm
; Source    M   X   Instruction       Interpretation
01:A02B   8   8   LDA #$02
01:A02D   8   8   STA $01           ; Enable the emitter-follow path for the next update.
01:A02F   8   8   LDA #$FF
01:A031   8   8   STA $10
01:A033   8   8   STZ $30           ; A zero gate permits collision. The emitter uses a different value.
01:A035   8   8   STZ $12
01:A037   8   8   LDA $09E9
01:A03A   8   8   AND #$70          ; Retain the middle three bits of the source flags.
01:A03C   8   8   ORA #$06
01:A03E   8   8   STA $11
01:A040   8   8   REP #$20
01:A042  16   8   LDA #$B83D        ; The descriptor at $06:B83D has two zero offsets and half extents 7 by 7.
01:A045  16   8   STA $20           ; Make the descriptor available to the shared contact routine.
01:A047  16   8   LDA #$9D7A
01:A04A  16   8   STA $31           ; Install the short graphics directory offset.
01:A04C  16   8   SEP #$20
01:A04E   8   8   LDA $0B           ; Read the one-based child slot.
01:A050   8   8   DEC A
01:A051   8   8   ASL A             ; Multiply the zero-based slot by two to select a script pointer.
01:A052   8   8   TAX
01:A053   8   8   LDA $B84F,X       ; Fetch the low byte of the selected pointer.
01:A056   8   8   STA $39
01:A058   8   8   LDA $B850,X       ; Fetch its high byte separately.
01:A05B   8   8   STA $3A
01:A05D   8   8   JSR $A0FE         ; Consume the first row before the wait begins.
01:A060   8   8   LDA #$44
01:A062   8   8   STA $16           ; Select assembly $44.
01:A064   8   8   LDX $0B
01:A066   8   8   DEX
01:A067   8   8   LDA $B841,X       ; Index one animation selector per slot.
01:A06A   8   8   JML $08C690       ; Tail-call the animation initializer.
```

### 01:A06E

Apply the parent displacement in integer pixels with both register groups wide. Return to byte indices for substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:A06E   8   8   REP #$30
01:A070  16  16   LDX $0C           ; Read the emitter record address.
01:A072  16  16   LDA $0005,X
01:A075  16  16   SEC
01:A076  16  16   SBC $0022,X       ; Calculate the emitter X delta since its saved center.
01:A079  16  16   CLC
01:A07A  16  16   ADC $05
01:A07C  16  16   STA $05           ; Keep the subpixel fraction of the child unchanged.
01:A07E  16  16   LDA $0008,X
01:A081  16  16   SEC
01:A082  16  16   SBC $0024,X       ; Calculate the Y delta independently.
01:A085  16  16   CLC
01:A086  16  16   ADC $08
01:A088  16  16   STA $08           ; The waiting child follows the emitter on both axes.
01:A08A  16  16   SEP #$30
01:A08C   8   8   LDX $02           ; Load the child substate as an offset.
01:A08E   8   8   JMP ($A091,X)     ; Resolve the wait or active orbit handler.
```

### 01:A095

An initial countdown of zero takes 256 updates to reach zero again.

```asm
; Source    M   X   Instruction       Interpretation
01:A095   8   8   DEC $37           ; Decrement in eight bits. Starting at zero wraps to $FF.
01:A097   8   8   BNE $01:A09D      ; Keep waiting on every nonzero result.
01:A099   8   8   LDA #$02
01:A09B   8   8   STA $02           ; Select the orbit for the next update.
01:A09D   8   8   RTL               ; Both paths return before movement and drawing.
```

### 01:A09E

Advance an active orbit. The first row has already been consumed during initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:A09E   8   8   DEC $3B           ; Decrement the remaining row duration before moving.
01:A0A0   8   8   BNE $01:A0AB
01:A0A2   8   8   JSR $A0FE         ; Read a new row only on expiry.
01:A0A5   8   8   BNE $01:A0AB      ; A valid row leaves a nonzero result for the script in this revision.
01:A0A7   8   8   LDA #$0A
01:A0A9   8   8   STA $01           ; Mark for retirement when the table terminator is read.
01:A0AB   8   8   JSL $00D9AF       ; Apply the current velocities on this pass.
01:A0AF   8   8   JSL $08C673       ; Advance the animation.
01:A0B3   8   8   JSL $08C9B8       ; Prepare the selected image.
01:A0B7   8   8   JML $00D859       ; Submit to the draw routine.
```

### 01:A0FE

A row is six bytes. A zero first byte returns without advancing the pointer or reading the remaining fields.

```asm
; Source    M   X   Instruction       Interpretation
01:A0FE   8   8   LDA ($39)         ; Read the duration through the child cursor.
01:A100   8   8   BEQ $01:A121      ; Stop on the single zero terminator.
01:A102   8   8   STA $3B           ; Store the delay until the next row.
01:A104   8   8   LDY #$01
01:A106   8   8   LDA ($39),Y
01:A108   8   8   STA $12           ; Queue 2 or 4 controls the relative order.
01:A10A   8   8   INY
01:A10B   8   8   REP #$20
01:A10D  16   8   LDA ($39),Y
01:A10F  16   8   STA $1A           ; Store signed horizontal speed.
01:A111  16   8   INY
01:A112  16   8   INY
01:A113  16   8   LDA ($39),Y
01:A115  16   8   STA $1C           ; Store signed vertical speed. Positive values mean upward travel.
01:A117  16   8   LDA $39
01:A119  16   8   CLC
01:A11A  16   8   ADC #$0006        ; Advance by one complete row.
01:A11D  16   8   STA $39           ; Update the word cursor in the child.
01:A11F  16   8   SEP #$20
01:A121   8   8   RTS               ; Return to the caller with A back in byte mode.
```

### 08:D79A

Check receiver eligibility, then inspect a weapon record. REP clears the index-width and overflow flags at entry.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F          ; Strip the top bit of the receiver value.
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Exit if the remaining value is zero.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Skip a receiver with a nonzero collision gate.
08:D7A8   8  16   LDA $0E           ; This is the receiver field. The weapon slot index has not been loaded yet.
08:D7AA   8  16   BEQ $08:D7D0
08:D7AC   8  16   LDX #$10D8        ; Start at the first weapon slot.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X       ; Skip empty slots.
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X       ; Check the weapon gate without testing the weapon visibility field.
08:D7B9   8  16   BNE $08:D7C4
08:D7BB   8  16   JSL $08D865       ; Compare the descriptors for a candidate contact.
08:D7BF   8  16   BCC $08:D7C4      ; Try the next record on a miss.
08:D7C1   8  16   JMP $DA9B         ; Dispatch the accepted contact.
```

### 08:D7C4

The loop covers $10D8 through $12D8 inclusive. The taken branch returns through SEP at $08:D7AF.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21          ; Clear carry and widen A for pointer arithmetic.
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Step to the next 64-byte record.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; The upper bound is exclusive.
08:D7CE  16  16   BCC $08:D7AF      ; Continue only while the record base is below $1318.
```

### 08:D865

The receiver descriptor is a required word pointer.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Read the receiver descriptor through direct page.
08:D868   8  16   BNE $08:D86D      ; Continue with a nonzero descriptor.
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; A missing descriptor rejects the candidate.
08:D86C   8  16   RTL
```

### 08:D86D

Apply the same null test to the weapon descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; X still points at the current weapon record.
08:D870   8  16   BNE $08:D875      ; Proceed to coordinate setup with both descriptors present.
08:D872   8  16   PLY
08:D873   8  16   CLC               ; Reject a missing weapon descriptor.
08:D874   8  16   RTL
```

## Sources

- `docs/parity/x2-bubble-splash/README.md`
- `XSharp/Engine/Entities/Weapons/X2BubbleSplashWeapon.cs`

## Open questions

- The shared comparison after $08:D875 and the damage handler at $08:DA9B need separate reviews.
- The static gate permits a hidden contact. Original per-frame object ordering and the exact last update of a retiring child need capture evidence.
