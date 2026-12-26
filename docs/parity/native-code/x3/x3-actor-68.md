# X3 — Press Disposer pipe links and nozzle recoil

X3 USA revision 00, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. No type 3 event $68 appears in the supplied placement list. Stage $0A index 128 instead places $5A parameter zero at (5856,1600). Its ordinal-one nozzle spawns up to three separate $68 pipe links when $7F:CD90 equals two. Each stores the nozzle address, starts at an ordinal offset, then independently integrates one half, one quarter or zero of the nozzle velocities. The nozzle phase controls both movement and delayed retirement. PressDisposerPart.cs uses a position computed from current nozzle displacement and the body offset. That reproduces the initial spacing but bypasses slot order, residual fractions, the velocity reversal boundary and delayed release.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$00 | 1 | Activated by increment, then bit six set on initialization. | `13:D19F`, `32:F764` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$01 | 1 | Even mode. Zero initializes, two follows, four clears. Six, eight and ten share the follow routine. | `32:F73A`, `32:F74E`, `32:F7DC` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$02 | 1 | Preset four at creation. Zeroed at initialization. | `13:D1B8`, `32:F750` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$03 | 1 | Local phase cleared at initialization. The operative phase is read through the nozzle address. | `32:F752`, `32:F775` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$04 | 3 | X with a fractional low byte and a signed integer displacement from the nozzle on creation. | `13:D1DD`, `02:D791`, `02:D7A2` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$07 | 3 | Y with a fractional low byte. Initial integer Y is nozzle Y minus one. | `13:D1E6`, `02:D7A7`, `02:D7BE` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$0A | 1 | Type 3 directory selector $68. | `80:DD20`, `13:D1A4` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$0B | 1 | Ordinal zero, one or two from the caller. Selects both the initial offset and velocity divisor. | `13:D1BC`, `32:F79A`, `32:F7BA` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$11 | 1 | Inherit the nozzle flags and set mask $30. | `13:D1B3`, `32:F758` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$12 | 1 | Submission selector eight. | `32:F75C` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$16 | 1 | Assembly copied from nozzle. | `13:D1AE` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$18 | 1 | Attribute copied from nozzle. | `13:D1A9` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$1A | 2 | Signed X speed in 1/256 pixel units, recomputed from nozzle speed. | `32:F796`, `32:F7AE`, `32:F7C8`, `02:D793` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$1C | 2 | Signed upward speed, subtracted from Y. | `32:F798`, `32:F7B8`, `32:F7D1`, `02:D7A9` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$28 | 1 | Receiver class two. | `32:F768` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$30 | 1 | Set to one at initialization. No timer update in this controller. | `32:F760` |
| Pipe link, actor $68 at D = $0D18 + $40*n | +$3E | 2 | Nozzle slot address, read with word indexes. No owner ID, activity or generation check before dereference. | `13:D1C7`, `32:F773`, `32:F7A4` |
| Nozzle, actor $5A child ordinal one | +$03 | 1 | Current phase. Both controllers use this raw offset with different six-entry tables. | `13:C994`, `13:C9F8`, `13:CA22`, `13:CA32`, `32:F775` |
| Nozzle, actor $5A child ordinal one | +$1A | 2 | Parent X velocity. Outward +512, return -512. | `13:C9ED`, `13:CA14`, `32:F7A6` |
| Nozzle, actor $5A child ordinal one | +$1C | 2 | Upward velocity in the same units as X. | `13:C9F2`, `13:CA1C`, `32:F7B0` |
| Nozzle, actor $5A child ordinal one | +$39 | 1 | Four-visit outward and return timers, 60-visit cooldown and 32-visit destruction delay. | `13:C9E6`, `13:CA04`, `13:CA29`, `13:CA75`, `13:C9B2` |
| Nozzle, actor $5A child ordinal one | +$3A | 1 | Remaining shots in a pair. | `13:C9D3`, `13:CA3D`, `13:CA47` |
| Nozzle, actor $5A child ordinal one | +$3B | 1 | Remaining pairs. | `13:C9CF`, `13:CA41` |
| Nozzle, actor $5A child ordinal one | +$3E | 2 | Encounter body pointer. This is one level above the nozzle address carried by the pipe links. | `13:CD4B`, `13:C984`, `13:D167` |
| WRAM bank $7F | $CD90 | 1 | Encounter request. Two starts a volley, five interrupts between shots, one ends cooldown, three indicates nozzle destruction. | `13:C9C5`, `13:CA35`, `13:CA82`, `13:CA8F` |
| ROM, ordinary data bank $06 | $CEB5 | 12 | Three signed word pairs, stride four. Initial nozzle-relative coordinates (14,-1), (21,-1), (28,-1). | `13:D1DA`, `13:D1E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAFF` | `0F FD` | `80` | `80:FD0F` | `80:DD24` | Enemy directory word for ID $68 in the bank $80 mirror. |
| `80:FD10` | `3A F7 32` | encoded | `32:F73A` | `80:FD0F` | Long operand for the pipe controller. |
| `32:F740` | `4C F7` | `32` | `32:F74C` | `32:F73C` | Initialize. |
| `32:F742` | `71 F7` | `32` | `32:F771` | `32:F73C` | Follow nozzle. |
| `32:F744` | `8F F7` | `32` | `32:F78F` | `32:F73C` | Release. |
| `32:F746` | `71 F7` | `32` | `32:F771` | `32:F73C` | Mode six also follows. |
| `32:F748` | `71 F7` | `32` | `32:F771` | `32:F73C` | Mode eight also follows. |
| `32:F74A` | `71 F7` | `32` | `32:F771` | `32:F73C` | Mode ten also follows. |
| `32:F783` | `DA F7` | `32` | `32:F7DA` | `32:F77B` | Idle schedules removal. |
| `32:F785` | `94 F7` | `32` | `32:F794` | `32:F77B` | Outward motion. |
| `32:F787` | `94 F7` | `32` | `32:F794` | `32:F77B` | Return motion. |
| `32:F789` | `94 F7` | `32` | `32:F794` | `32:F77B` | Between shots still integrates. |
| `32:F78B` | `DA F7` | `32` | `32:F7DA` | `32:F77B` | Cooldown schedules removal. |
| `32:F78D` | `DA F7` | `32` | `32:F7DA` | `32:F77B` | Break phase schedules removal. |
| `32:F790` | `28 D9 02` | encoded | `02:D928` | `32:F78F` | Clear the slot header and status words. |
| `32:F7D6` | `8E D7 02` | encoded | `02:D78E` | `32:F7D5` | Signed position integration in 1/256 pixel units. |
| `13:D198` | `A7 D8 02` | encoded | `02:D8A7` | `13:D197` | Allocate a free 64-byte actor slot. |
| `13:D1C1` | `CD D1` | `13` | `13:D1CD` | `13:D1C0` | Set up ordinal-dependent position. |
| `13:C9B9` | `C5 C9` | `13` | `13:C9C5` | `13:C996` | Check request. |
| `13:C9BB` | `00 CA` | `13` | `13:CA00` | `13:C996` | Move outward. |
| `13:C9BD` | `25 CA` | `13` | `13:CA25` | `13:C996` | Return and fire. |
| `13:C9BF` | `35 CA` | `13` | `13:CA35` | `13:C996` | Check repetition. |
| `13:C9C1` | `7C CA` | `13` | `13:CA7C` | `13:C996` | Cooldown. |
| `13:C9C3` | `89 CA` | `13` | `13:CA89` | `13:C996` | Break. |
| `13:C9D8` | `97 D1` | `13` | `13:D197` | `13:C9D7` | Allocate link 0. |
| `13:C9DD` | `97 D1` | `13` | `13:D197` | `13:C9DC` | Allocate link 1. |
| `13:C9E2` | `97 D1` | `13` | `13:D197` | `13:C9E1` | Allocate link 2. |
| `80:FAE3` | `C9 FC` | `80` | `80:FCC9` | `80:DD24` | Parent selector $5A, at $FA2F + $B4. |
| `80:FCCA` | `FD C5 13` | encoded | `13:C5FD` | `80:FCC9` | Press Disposer controller. |
| `13:C603` | `0F C6` | `13` | `13:C60F` | `13:C5FF` | Mode zero initializes the parent and its attachments. |
| `13:C605` | `C5 C7` | `13` | `13:C7C5` | `13:C5FF` | Mode two dispatches the body part. |
| `13:C649` | `2D CD` | `13` | `13:CD2D` | `13:C648` | Create the nozzle. |
| `13:C7CD` | `7B C9` | `13` | `13:C97B` | `13:C7C7` | The nozzle uses action two in parent mode two. |
| `13:C615` | `23 C6` | `13` | `13:C623` | `13:C611` | Encounter owner initialization. |
| `13:C61B` | `E6 C6` | `13` | `13:C6E6` | `13:C611` | Nozzle initialization. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Scan the ordinary type 3 slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start D at $0D18.
80:DCC5  16   8   TCD
80:DCC6  16   8   SEP #$30          ; Narrow both widths.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip a zero activity byte.
80:DCCC   8   8   JSR $DD10         ; Visit a live slot.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A change of restriction flag diverts the loop.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance by $40.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Fifteen slots end before $10D8.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Save integer positions and dispatch the actor.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save previous X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save previous Y.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the previous submission bit.
80:DD20   8   8   LDA $0A           ; Read actor ID.
80:DD22   8   8   ASL A             ; Double $68 to $D0 in byte A.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read one program-bank word at $FA2F + $D0.
```

### 80:FD0F

Bridge ID $68 into bank $32.

```asm
; Source    M   X   Instruction       Interpretation
80:FD0F   8   8   JSL $32F73A       ; Call the pipe link controller.
80:FD13   8   8   RTS               ; Return to the pool scan.
```

### 32:F73A

Dispatch a pipe link by its own mode.

```asm
; Source    M   X   Instruction       Interpretation
32:F73A   8   8   LDX $01           ; Read +$01 as a byte offset.
32:F73C   8   8   JSR ($F740,X)     ; Indirect JSR uses one of six bank $32 words.
32:F73F   8   8   RTL               ; Return via the bank $80 bridge.
```

### 32:F74C

Initialize the link without loading ordinary enemy statistics.

```asm
; Source    M   X   Instruction       Interpretation
32:F74C   8   8   LDA #$02
32:F74E   8   8   STA $01           ; Enter mode two.
32:F750   8   8   STZ $02           ; Discard the creator preset four.
32:F752   8   8   STZ $03           ; Clear the local phase.
32:F754   8   8   LDA $11
32:F756   8   8   ORA #$30
32:F758   8   8   STA $11           ; Merge mask $30 into the inherited flags.
32:F75A   8   8   LDA #$08
32:F75C   8   8   STA $12           ; Use submission selector eight.
32:F75E   8   8   LDA #$01
32:F760   8   8   STA $30           ; Set +$30 to one. No local countdown reads it.
32:F762   8   8   LDA #$40
32:F764   8   8   TSB $00           ; Set activity bit six.
32:F766   8   8   LDA #$02
32:F768   8   8   STA $28           ; Set receiver class two.
32:F76A   8   8   LDA #$0C
32:F76C   8   8   JSL $04B967       ; Select script twelve. This pass does not enter the active handler.
32:F770   8   8   RTS
```

### 32:F771

Choose movement from the nozzle phase and always submit.

```asm
; Source    M   X   Instruction       Interpretation
32:F771   8   8   REP #$10
32:F773   8  16   LDX $3E           ; Read the word nozzle address from +$3E.
32:F775   8  16   LDA $0003,X       ; Fetch nozzle +$03 as a byte.
32:F778   8  16   SEP #$10          ; Narrow indexes before TAX.
32:F77A   8   8   TAX
32:F77B   8   8   JSR ($F783,X)     ; Use the phase directly as an even byte offset.
32:F77E   8   8   JSL $02D636       ; Submit even when the selected action just scheduled retirement.
32:F782   8   8   RTS
```

### 32:F78F

Release on the next mode-four visit.

```asm
; Source    M   X   Instruction       Interpretation
32:F78F   8   8   JSL $02D928       ; Clear the slot through the common service. No stage marker is followed.
32:F793   8   8   RTS
```

### 32:F794

Derive signed velocities afresh for each admitted motion visit.

```asm
; Source    M   X   Instruction       Interpretation
32:F794   8   8   REP #$30
32:F796  16  16   STZ $1A           ; Clear both speed words.
32:F798  16  16   STZ $1C
32:F79A  16  16   LDA $0B
32:F79C  16  16   AND #$00FF        ; Keep only the parameter byte.
32:F79F  16  16   CMP #$0002
32:F7A2  16  16   BEQ $32:F7D3      ; Exactly two leaves both speeds zero and still calls the integrator.
32:F7A4  16  16   LDX $3E           ; Use the parent address again.
32:F7A6  16  16   LDA $001A,X
32:F7A9  16  16   CLC
32:F7AA  16  16   BPL $32:F7AD      ; CLC preserves N. Negative horizontal velocity executes SEC to copy its sign into carry.
32:F7AC  16  16   SEC
32:F7AD  16  16   ROR A             ; Rotate the sign back into bit 15. For example -3 becomes -2.
32:F7AE  16  16   STA $1A
32:F7B0  16  16   LDA $001C,X
32:F7B3  16  16   CLC
32:F7B4  16  16   BPL $32:F7B7
32:F7B6  16  16   SEC
32:F7B7  16  16   ROR A             ; The same arithmetic right shift halves upward velocity.
32:F7B8  16  16   STA $1C
32:F7BA  16  16   LDA $0B
32:F7BC  16  16   AND #$00FF
32:F7BF  16  16   BEQ $32:F7D3      ; Parameter zero uses these halves directly.
32:F7C1  16  16   LDA $1A
32:F7C3  16  16   CLC
32:F7C4  16  16   BPL $32:F7C7
32:F7C6  16  16   SEC
32:F7C7  16  16   ROR A             ; All other nonzero values except two shift X a second time.
32:F7C8  16  16   STA $1A
32:F7CA  16  16   LDA $1C
32:F7CC  16  16   CLC
32:F7CD  16  16   BPL $32:F7D0
32:F7CF  16  16   SEC
32:F7D0  16  16   ROR A             ; Shift Y again, producing signed quarters rounded toward negative infinity.
32:F7D1  16  16   STA $1C
32:F7D3  16  16   SEP #$30          ; Restore byte widths on every path.
32:F7D5   8   8   JSL $02D78E       ; Add horizontal speed to fixed-point X and subtract upward speed from Y.
32:F7D9   8   8   RTS
```

### 32:F7DA

Schedule retirement.

```asm
; Source    M   X   Instruction       Interpretation
32:F7DA   8   8   LDA #$04
32:F7DC   8   8   STA $01           ; Write mode four and return to the submit call.
32:F7DE   8   8   RTS
```

### 13:D197

Allocate one independent type 3 link.

```asm
; Source    M   X   Instruction       Interpretation
13:D197   8   8   JSL $02D8A7       ; Try the common enemy allocator.
13:D19B   8   8   BNE $13:D1CC      ; Failure jumps over the width restore and returns with word indexes. Read the caller listing as its success path.
13:D19D   8   8   REP #$10
13:D19F   8  16   INC $0000,X       ; Activate the free slot using word X and byte A.
13:D1A2   8  16   LDA #$68
13:D1A4   8  16   STA $000A,X       ; Install selector $68.
13:D1A7   8  16   LDA $18
13:D1A9   8  16   STA $0018,X       ; Copy parent attribute.
13:D1AC   8  16   LDA $16
13:D1AE   8  16   STA $0016,X       ; Copy assembly.
13:D1B1   8  16   LDA $11
13:D1B3   8  16   STA $0011,X       ; Copy flags.
13:D1B6   8  16   LDA #$04
13:D1B8   8  16   STA $0002,X       ; Preset +$02 to four, later reset on initialization.
13:D1BB   8  16   TYA
13:D1BC   8  16   STA $000B,X       ; Copy low Y as ordinal.
13:D1BF   8  16   PHX
13:D1C0   8  16   JSR $D1CD         ; Apply the relative offset.
13:D1C3   8  16   PLX
13:D1C4   8  16   REP #$20
13:D1C6  16  16   TDC
13:D1C7  16  16   STA $003E,X       ; Store the parent D as a word in child +$3E.
13:D1CA  16  16   SEP #$30          ; Success restores byte indexes. The failure branch skips this instruction.
13:D1CC   8   8   RTS
```

### 13:D1CD

Read one coordinate pair with 16-bit arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
13:D1CD   8  16   PHP
13:D1CE   8  16   REP #$30
13:D1D0  16  16   TYA
13:D1D1  16  16   AND #$00FF        ; Mask Y to a byte before scaling by four.
13:D1D4  16  16   ASL A
13:D1D5  16  16   ASL A
13:D1D6  16  16   TAY
13:D1D7  16  16   LDA $05
13:D1D9  16  16   CLC
13:D1DA  16  16   ADC $CEB5,Y       ; Add a signed X word from $06:CEB5.
13:D1DD  16  16   STA $0005,X       ; Store only the integer coordinate.
13:D1E0  16  16   LDA $08
13:D1E2  16  16   CLC
13:D1E3  16  16   ADC $CEB7,Y       ; Y offset is -1 for all three ordinals.
13:D1E6  16  16   STA $0008,X
13:D1E9  16  16   SEP #$20
13:D1EB   8  16   PLP               ; Restore the caller widths.
```

### 13:D1EC

Return with the saved widths.

```asm
; Source    M   X   Instruction       Interpretation
13:D1EC   8  16   RTS               ; A is byte-sized and X remains a word.
```

### 02:D8A7

Find a vacant regular slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8   8   REP #$30
02:D8A9  16  16   LDX #$0D18
02:D8AC  16  16   LDA $0000,X       ; Test the first two bytes together.
02:D8AF  16  16   BEQ $02:D8C1      ; A zero word returns the slot address in X.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Use a 64-byte stride.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Stop before $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Exhaustion returns A=1 with X still wide.
02:D8C0   8  16   RTL
```

### 02:D8C1

Report successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z set and restore byte A. The index registers remain wide.
02:D8C3   8  16   RTL
```

### 02:D928

Release the slot header.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and mode.
02:D92C  16   8   STZ $02           ; Clear action and phase.
02:D92E  16   8   STZ $0E           ; Clear submission and marker bytes. The remaining position and link fields are untouched.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 02:D78E

Apply both signed velocity components.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add speed to fraction and low X.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate sign and carry into high X.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract speed from fraction and low Y.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate sign and borrow into high Y.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore caller flags.
```

### 02:D7C1

Return to the caller.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; This caller used byte A and indexes.
```

### 13:C97B

Resolve the nozzle against its owner, then update and test weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
13:C97B   8   8   LDA $38
13:C97D   8   8   TSB $11
13:C97F   8   8   JSR $D165         ; Apply the owner vertical displacement.
13:C982   8   8   REP #$10
13:C984   8  16   LDX $3E           ; Here +$3E points at the encounter owner.
13:C986   8  16   LDA $0000,X
13:C989   8  16   BEQ $13:C9AA      ; Inactive owner skips nozzle logic.
13:C98B   8  16   LDA $0001,X
13:C98E   8  16   CMP #$04
13:C990   8  16   BEQ $13:C9AA      ; Owner mode four takes the same exit.
13:C992   8  16   SEP #$10          ; Restore byte indexes before reading phase.
13:C994   8   8   LDX $03
13:C996   8   8   JSR ($C9B9,X)     ; Six even phases use the nozzle table.
13:C999   8   8   JSL $02D636
13:C99D   8   8   JSL $04CB74       ; Weapon contact is checked after the phase.
13:C9A1   8   8   BMI $13:C9B0      ; A negative result selects the break delay.
13:C9A3   8   8   BEQ $13:C9A9      ; Zero preserves flags.
13:C9A5   8   8   LDA #$0E
13:C9A7   8   8   TRB $11           ; Other results clear the $0E mask.
13:C9A9   8   8   RTS
```

### 13:C9AA

Exit nozzle logic with an inactive or defeated owner.

```asm
; Source    M   X   Instruction       Interpretation
13:C9AA   8  16   SEP #$10          ; Restore byte indexes before the shared exit.
13:C9AC   8   8   JSR $CEB7         ; Call the attachment exit helper.
13:C9AF   8   8   RTS
```

### 13:C9B0

Begin the break phase.

```asm
; Source    M   X   Instruction       Interpretation
13:C9B0   8   8   LDA #$20
13:C9B2   8   8   STA $39           ; Set the nozzle timer to 32.
13:C9B4   8   8   LDA #$0A
13:C9B6   8   8   STA $03           ; Phase ten tells the links to retire.
13:C9B8   8   8   RTS
```

### 13:C9C5

Issue three link requests and start the first recoil.

```asm
; Source    M   X   Instruction       Interpretation
13:C9C5   8   8   LDA $7FCD90
13:C9C9   8   8   CMP #$02
13:C9CB   8   8   BNE $13:C9FF      ; Only command two in $7F:CD90 starts the sequence.
13:C9CD   8   8   LDA #$02
13:C9CF   8   8   STA $3B           ; Set two groups.
13:C9D1   8   8   LDA #$02
13:C9D3   8   8   STA $3A           ; Set two shots per group.
13:C9D5   8   8   LDY #$00
13:C9D7   8   8   JSR $D197         ; Request ordinal zero.
13:C9DA   8   8   LDY #$01          ; One-byte immediate assumes the first allocation succeeded.
13:C9DC   8   8   JSR $D197         ; Request ordinal one.
13:C9DF   8   8   LDY #$02          ; A second one-byte immediate assumes byte indexes.
13:C9E1   8   8   JSR $D197         ; Request ordinal two.
13:C9E4   8   8   LDA #$04
13:C9E6   8   8   STA $39           ; Load four visits.
13:C9E8   8   8   REP #$20
13:C9EA  16   8   LDA #$0200
13:C9ED  16   8   STA $1A           ; Set X velocity to 512.
13:C9EF  16   8   LDA #$0200
13:C9F2  16   8   STA $1C           ; Set upward velocity to 512.
13:C9F4  16   8   SEP #$20
13:C9F6   8   8   LDA #$02
13:C9F8   8   8   STA $03           ; Enter phase two.
13:C9FA   8   8   LDY #$0E          ; The mode after the final successful request gives this LDY a one-byte operand.
13:C9FC   8   8   JSR $D002
13:C9FF   8   8   RTS
```

### 13:CA00

Integrate outward before reversing both speeds.

```asm
; Source    M   X   Instruction       Interpretation
13:CA00   8   8   JSL $02D78E
13:CA04   8   8   DEC $39           ; Predecrement the four-visit timer.
13:CA06   8   8   BNE $13:CA24      ; Wait if nonzero.
13:CA08   8   8   LDA #$04
13:CA0A   8   8   STA $39           ; Reload four.
13:CA0C   8   8   REP #$20
13:CA0E  16   8   LDA $1A
13:CA10  16   8   EOR #$FFFF
13:CA13  16   8   INC A
13:CA14  16   8   STA $1A           ; Negate X in 16 bits.
13:CA16  16   8   LDA $1C
13:CA18  16   8   EOR #$FFFF
13:CA1B  16   8   INC A
13:CA1C  16   8   STA $1C           ; Negate Y as well.
13:CA1E  16   8   SEP #$20
13:CA20   8   8   LDA #$04
13:CA22   8   8   STA $03           ; Set phase four. Links updating later in the pass see the new velocities.
13:CA24   8   8   RTS
```

### 13:CA25

Return and request a shot on the fourth visit.

```asm
; Source    M   X   Instruction       Interpretation
13:CA25   8   8   JSL $02D78E
13:CA29   8   8   DEC $39
13:CA2B   8   8   BNE $13:CA34      ; Only zero fires.
13:CA2D   8   8   JSR $CDD0         ; Call the projectile helper.
13:CA30   8   8   LDA #$06
13:CA32   8   8   STA $03           ; Enter phase six without clearing the negative speeds here.
13:CA34   8   8   RTS
```

### 13:CA35

Count two groups of two shots.

```asm
; Source    M   X   Instruction       Interpretation
13:CA35   8   8   LDA $7FCD90
13:CA39   8   8   CMP #$05
13:CA3B   8   8   BEQ $13:CA60      ; Command five interrupts before decrement.
13:CA3D   8   8   DEC $3A
13:CA3F   8   8   BNE $13:CA49      ; Another shot in this group restarts directly.
13:CA41   8   8   DEC $3B
13:CA43   8   8   BEQ $13:CA6E      ; No groups left enters cooldown.
13:CA45   8   8   LDA #$02
13:CA47   8   8   STA $3A           ; Reload the two-shot group.
13:CA49   8   8   LDA #$04
13:CA4B   8   8   STA $39           ; Set another four outward visits.
13:CA4D   8   8   REP #$20
13:CA4F  16   8   LDA #$0200
13:CA52  16   8   STA $1A           ; Restore positive X velocity.
13:CA54  16   8   LDA #$0200
13:CA57  16   8   STA $1C           ; Restore positive upward velocity.
13:CA59  16   8   SEP #$20
13:CA5B   8   8   LDA #$02
13:CA5D   8   8   STA $03           ; Phase two resumes without creating new links.
13:CA5F   8   8   RTS
```

### 13:CA60

Accept a stop command.

```asm
; Source    M   X   Instruction       Interpretation
13:CA60   8   8   LDY #$13
13:CA62   8   8   JSR $D002
13:CA65   8   8   LDA #$00
13:CA67   8   8   STA $7FCD90       ; Clear the shared request.
13:CA6B   8   8   STZ $03           ; Phase zero tells existing links to retire.
13:CA6D   8   8   RTS
```

### 13:CA6E

Prepare the cooldown.

```asm
; Source    M   X   Instruction       Interpretation
13:CA6E   8   8   LDY #$13
13:CA70   8   8   JSR $D002
13:CA73   8   8   LDA #$3C
13:CA75   8   8   STA $39           ; Load 60.
13:CA77   8   8   LDA #$08
13:CA79   8   8   STA $03           ; Phase eight tells existing links to retire.
13:CA7B   8   8   RTS
```

### 13:CA7C

Finish the cooldown.

```asm
; Source    M   X   Instruction       Interpretation
13:CA7C   8   8   DEC $39
13:CA7E   8   8   BNE $13:CA88      ; Wait for the decrement to reach zero.
13:CA80   8   8   LDA #$01
13:CA82   8   8   STA $7FCD90       ; Publish command one.
13:CA86   8   8   STZ $03           ; Return to the idle phase.
13:CA88   8   8   RTS
```

### 13:D165

Carry the nozzle by the owner vertical displacement.

```asm
; Source    M   X   Instruction       Interpretation
13:D165   8   8   REP #$30
13:D167  16  16   LDX $3E           ; Read the owner slot.
13:D169  16  16   LDA $0008,X
13:D16C  16  16   SEC
13:D16D  16  16   SBC $0024,X       ; Subtract the saved previous integer Y from the current one.
13:D170  16  16   STA $0000
13:D173  16  16   LDA $08
13:D175  16  16   CLC
13:D176  16  16   ADC $0000
13:D179  16  16   STA $08           ; Update the nozzle coordinate.
13:D17B  16  16   SEP #$30          ; Restore byte widths.
13:D17D   8   8   RTS
```

### 13:CA89

Complete nozzle destruction.

```asm
; Source    M   X   Instruction       Interpretation
13:CA89   8   8   DEC $39
13:CA8B   8   8   BNE $13:CA9F      ; A nonzero decrement skips completion.
13:CA8D   8   8   LDA #$03
13:CA8F   8   8   STA $7FCD90       ; Publish command three.
13:CA93   8   8   LDY #$0E
13:CA95   8   8   JSR $D002
13:CA98   8   8   JSR $D17E
13:CA9B   8   8   JSR $CEB7         ; Request the nozzle exit.
13:CA9E   8   8   RTS
```

### 80:FCC9

Bridge parent actor $5A.

```asm
; Source    M   X   Instruction       Interpretation
80:FCC9   8   8   JSL $13C5FD       ; The same directory routes the encounter and nozzle to the parent controller.
80:FCCD   8   8   RTS
```

### 13:C5FD

Select the parent mode.

```asm
; Source    M   X   Instruction       Interpretation
13:C5FD   8   8   LDX $01
13:C5FF   8   8   JSR ($C603,X)     ; A child retaining ID $5A uses this same dispatch.
13:C602   8   8   RTL
```

### 13:C643

Request the four encounter attachments.

```asm
; Source    M   X   Instruction       Interpretation
13:C643   8   8   JSR $D1ED
13:C646   8   8   LDY #$01          ; Ordinal one is the nozzle.
13:C648   8   8   JSR $CD2D         ; Create it as another $5A.
13:C64B   8   8   LDY #$02
13:C64D   8   8   JSR $CD2D
13:C650   8   8   LDY #$03
13:C652   8   8   JSR $CD2D
13:C655   8   8   LDY #$04
13:C657   8   8   JSR $CD2D         ; Last of four attachment requests. Listed widths follow successful allocations.
13:C65A   8   8   RTS
```

### 13:CD2D

Construct the parent nozzle for pipe links.

```asm
; Source    M   X   Instruction       Interpretation
13:CD2D   8   8   JSL $02D8A7
13:CD31   8   8   BNE $13:CD50      ; Allocation failure returns without setting fields.
13:CD33   8   8   REP #$10
13:CD35   8  16   INC $0000,X
13:CD38   8  16   LDA #$5A
13:CD3A   8  16   STA $000A,X       ; Install the same $5A selector as the owner.
13:CD3D   8  16   TYA
13:CD3E   8  16   STA $000B,X       ; Copy the ordinal.
13:CD41   8  16   CLC
13:CD42   8  16   ADC #$02
13:CD44   8  16   ASL A
13:CD45   8  16   STA $0002,X       ; Set the initialization action to twice ordinal plus four. Ordinal one starts at offset six.
13:CD48   8  16   REP #$20
13:CD4A  16  16   TDC
13:CD4B  16  16   STA $003E,X       ; Save the owner address at nozzle +$3E.
13:CD4E  16  16   SEP #$30
13:CD50   8   8   RTS
```

### 13:C7C5

Dispatch the active encounter part.

```asm
; Source    M   X   Instruction       Interpretation
13:C7C5   8   8   LDX $02           ; Read the action byte.
13:C7C7   8   8   JSR ($C7CB,X)     ; The second of five word entries handles the nozzle.
13:C7CA   8   8   RTS
```

### 13:C60F

Initialize the encounter part selected by action.

```asm
; Source    M   X   Instruction       Interpretation
13:C60F   8   8   LDX $02
13:C611   8   8   JSR ($C615,X)     ; The body uses offset zero. Newly created nozzle ordinal one uses offset six.
13:C614   8   8   RTS
```

### 13:C623

Prepare the room before creating attachments.

```asm
; Source    M   X   Instruction       Interpretation
13:C623   8   8   LDY #$01
13:C625   8   8   LDA #$F6
13:C627   8   8   JSL $00856D
13:C62B   8   8   JSL $02E15C       ; The common initializer installs the record for ID $5A.
13:C62F   8   8   LDA #$02
13:C631   8   8   STA $02
13:C633   8   8   STZ $01           ; Return the owner to mode zero.
13:C635   8   8   STZ $03
13:C637   8   8   STZ $37
13:C639   8   8   JSL $04D1CA
13:C63D   8   8   LDA #$00
13:C63F   8   8   STA $7FCD90       ; Clear the shared request before the attachment calls.
```

### 13:C6E6

Initialize the nozzle that will own the three links.

```asm
; Source    M   X   Instruction       Interpretation
13:C6E6   8   8   JSL $02E15C       ; Common initialization sets mode two.
13:C6EA   8   8   LDA #$0D
13:C6EC   8   8   JSL $04B967
13:C6F0   8   8   STZ $2F
13:C6F2   8   8   JSR $CE4E         ; Resolve part placement.
13:C6F5   8   8   LDA $11
13:C6F7   8   8   STA $38
13:C6F9   8   8   REP #$20
13:C6FB  16   8   LDA #$CE61
13:C6FE  16   8   STA $20           ; Set the descriptor offset to $CE61.
13:C700  16   8   SEP #$20
13:C702   8   8   LDA #$02
13:C704   8   8   STA $02           ; Assign action two for the entry at $13:C7CD.
13:C706   8   8   LDA #$08
13:C708   8   8   STA $12           ; Set submission selector eight.
13:C70A   8   8   LDA #$00
13:C70C   8   8   STA $7FCD96
13:C710   8   8   STA $7FCD97
13:C714   8   8   RTS
```

### 13:CEB7

Mark the nozzle for removal.

```asm
; Source    M   X   Instruction       Interpretation
13:CEB7   8   8   LDA #$04
13:CEB9   8   8   STA $01           ; Write mode four.
13:CEBB   8   8   STZ $02
13:CEBD   8   8   STZ $03           ; Clearing phase to zero is also visible to the links.
13:CEBF   8   8   LDA #$04
13:CEC1   8   8   STA $3B
13:CEC3   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/encounters/X3-PressDisposer.md`
- `XSharp.Bosses.X3/PressDisposerPart.cs`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`
- `XSharp.Bosses.X3/PressDisposer.cs`

## Open questions

- Static reachability and controller ordering only. Ordinary scans proceed by slot address. The same link can see a different velocity at reversal depending on whether the nozzle updates before it. Exact positions require a slot trace.
- Allocation failure returns with 16-bit indexes because $13:D19B skips $13:D1CA. The one-byte LDY operands at $13:C9DA, $13:C9DF and $13:C9FA assume successful allocation. A failure can change instruction boundaries, so graceful omission or retry cannot be inferred. No pool exhaustion was observed dynamically.
- Absolute ROM reads use the startup data bank $06. No full room, damage or rendering simulation was performed.
