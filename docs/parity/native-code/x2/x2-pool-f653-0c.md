# X2 — Small $0C water splashes, rising bubbles and allocation cadence

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The type 1 $0C controller has no direct placement in the reviewed streams. Player water checks, small $18 and Jelly Seeker create it. Selectors zero and one follow a nonzero surface height and retire as soon as the final clock record is loaded. Selectors two, three and $83 instead rise immediately at 2, 1.25 or 0.75 pixels per motion visit. A moving record checks material at Y minus three before comparing its center with the surface. All surviving cases must also pass the camera gate.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small D | +$00 | 1 | Active byte. Bit seven permits restricted updates. | `80:D010`, `80:D035`, `00:DB5E` |
| Small D | +$01 | 1 | Zero initializes, one continues. | `01:EB6A`, `01:EB6E` |
| Small D | +$04 | 3 | Fraction and integer X. | `00:D9B2`, `01:EC00` |
| Small D | +$07 | 3 | Fraction and integer Y. | `01:EBC5`, `00:D9C8`, `01:EC05` |
| Small D | +$0A | 1 | Small-pool ID. | `80:D018`, `80:D03F` |
| Small D | +$0B | 1 | Low seven bits index the selector. Bit one enables motion. Bit seven overrides its speed, otherwise bit zero chooses the slower positive value. | `01:EB80`, `01:EB8A`, `01:EB94`, `01:EBB8` |
| Small D | +$0E | 1 | Status checked after submission. | `00:D882`, `01:EBF9` |
| Small D | +$0F | 1 | Current clock control. A negative value ends surface effects. | `08:C6CD`, `01:EBC9` |
| Small D | +$11 | 1 | Runtime attributes. | `01:EB7A` |
| Small D | +$12 | 1 | List offset zero. | `01:EB88`, `00:D886` |
| Small D | +$13 | 1 | Current countdown in clock calls. | `08:C6C7`, `08:C677` |
| Small D | +$14 | 2 | Sequence directory address during setup, then current three-byte record. | `08:C6A9`, `08:C6C1`, `08:C681` |
| Small D | +$16 | 1 | Family $1A. | `01:EB7E`, `08:C697` |
| Small D | +$18 | 1 | Runtime value read from $7F:8218. | `01:EB74` |
| Small D | +$19 | 1 | Explicitly cleared on terminal surface exit. | `01:EBCD` |
| Small D | +$1A | 2 | Horizontal velocity fixed at zero for moving variants. | `01:EBAE`, `00:D9B4` |
| Small D | +$1C | 2 | Positive-up speed in 1/256 pixel units. | `01:EBAC`, `00:D9CA` |
| Small D | +$1E | 2 | Two bytes cleared on moving setup. | `01:EB90`, `01:EB92` |
| Player D | +$72 | 1 | Current and previous surface marker in bits zero and one. | `08:C051`, `08:C066`, `08:C06A` |
| Player D | +$74 | 1 | Burst countdown. Post-decrement values 28 through zero at intervals of four request up to three objects each. | `08:C03C`, `08:C094`, `08:C0E6` |
| Player D | +$71 | 1 | Breath counter cleared after a threshold attempt. | `08:C135`, `08:C137`, `08:C16C` |
| Player D | +$70 | 1 | Periodic request enable. | `08:C12D` |
| Shared | $1F40 | 2 | Moving surface integer Y, zero disables. | `08:C02B`, `08:C0D6`, `01:EBC0`, `01:EBE4` |
| Shared | $09C2 | 3 | Dynamic material table pointer copied into direct-page scratch. | `01:EC1C`, `01:EC24`, `01:EC29` |
| Zero D | $10 | 3 | Long pointer initially selects the layout and then the material table. | `08:CC3F`, `08:CC44`, `08:CC72`, `01:EC1F`, `01:EC27`, `01:EC29` |
| WRAM | $7E:E800 | 1 | Foreground grid entry per screen, row stride 32. | `08:CC3C`, `08:CC72` |
| WRAM | $7E:2800 | 2 | Expanded scene map words at a 512-byte screen stride. | `01:EC17` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F66B` | `17 F7` | `80` | `80:F717` | `80:D01C` | Ordinary small $0C. Indexed word at byte offset $18. |
| `80:F66B` | `17 F7` | `80` | `80:F717` | `80:D043` | Restricted small $0C. Indexed word at byte offset $18. |
| `80:F683` | `4F F7` | `80` | `80:F74F` | `80:D01C` | Small $18 producer. Indexed word at byte offset $30. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | List zero. Indexed word at byte offset $00. |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | Refresh presentation without calling the local controller. |
| `80:F718` | `6A EB 01` | encoded | `01:EB6A` | `80:F717` | Call the shared water-effect controller. |
| `01:EB85` | `90 C6 08` | encoded | `08:C690` | `01:EB84` | Install the first clock record. |
| `01:EBB5` | `73 C6 08` | encoded | `08:C673` | `01:EBB4` | Advance the common clock before classification. |
| `01:EBD0` | `5C DB 00` | encoded | `00:DB5C` | `01:EBCF` | Clear slot with no further submission. |
| `01:EBD4` | `AF D9 00` | encoded | `00:D9AF` | `01:EBD3` | Integrate before sampling. |
| `01:EBD8` | `FE EB` | `01` | `01:EBFE` | `01:EBD7` | Read foreground material at the moved center minus three in Y. |
| `01:EBF2` | `5C DB 00` | encoded | `00:DB5C` | `01:EBF1` | Clear the slot, including its visibility word. |
| `01:EBF6` | `59 D8 00` | encoded | `00:D859` | `01:EBF5` | Check camera bounds and attempt list insertion. |
| `01:EC14` | `28 CC 08` | encoded | `08:CC28` | `01:EC13` | Compute a word offset into the expanded map. |
| `08:CC29` | `3C CC` | `08` | `08:CC3C` | `08:CC28` | Use the foreground grid. |
| `08:9449` | `51 C0` | `08` | `08:C051` | `08:9448` | Probe a marker before running the countdown. |
| `08:944C` | `DF C0` | `08` | `08:C0DF` | `08:944B` | A marker can start and decrement the countdown on this same pass. |
| `08:947F` | `29 C0` | `08` | `08:C029` | `08:947E` | Compare old and new Y after player action. |
| `08:949A` | `2D C1` | `08` | `08:C12D` | `08:9499` | Try a breath after surface comparison. |
| `08:C041` | `B2 C0` | `08` | `08:C0B2` | `08:C040` | Request subtype zero. |
| `08:C04C` | `B2 C0` | `08` | `08:C0B2` | `08:C04B` | Request subtype one. |
| `08:C05A` | `27 C3` | `08` | `08:C327` | `08:C059` | Query material if allowed. |
| `08:C06F` | `97 DA 00` | encoded | `00:DA97` | `08:C06E` | Reserve a small slot. |
| `08:C077` | `49 85 00` | encoded | `00:8549` | `08:C076` | Request cue $14 with X preserved. |
| `08:C0B6` | `97 DA 00` | encoded | `00:DA97` | `08:C0B5` | Attempt one reservation. |
| `08:C0BE` | `49 85 00` | encoded | `00:8549` | `08:C0BD` | Request cue $14. |
| `08:C0F0` | `97 DA 00` | encoded | `00:DA97` | `08:C0EF` | Wide indexes are already selected. Allocation leaves Y intact. |
| `08:C105` | `42 CB 08` | encoded | `08:CB42` | `08:C104` | First random draw after allocation, restoring the saved clear carry. |
| `08:C115` | `42 CB 08` | encoded | `08:CB42` | `08:C114` | Second draw. |
| `08:C13E` | `97 DA 00` | encoded | `00:DA97` | `08:C13D` | Try one small slot. |
| `08:C32E` | `5C CB 08` | encoded | `08:CB5C` | `08:C32D` | Query using player sample offsets. |
| `80:F750` | `51 EE 01` | encoded | `01:EE51` | `80:F74F` | Enter another producer from the same pool. |
| `01:EE94` | `5C CB 08` | encoded | `08:CB5C` | `01:EE93` | Probe after installing offsets zero and eight. |
| `01:EEE9` | `59 D8 00` | encoded | `00:D859` | `01:EEE8` | Submit the producer. |
| `01:EF0D` | `90 C6 08` | encoded | `08:C690` | `01:EF0C` | Install its sequence. |
| `01:EF1A` | `3E EF` | `01` | `01:EF3E` | `01:EF19` | Request subtype $83. |
| `01:EF3F` | `97 DA 00` | encoded | `00:DA97` | `01:EF3E` | Return A8, X16. |
| `01:EF5C` | `42 CB 08` | encoded | `08:CB42` | `01:EF5B` | One random draw after reservation. |
| `2A:C5B7` | `F0 E0 08` | encoded | `08:E0F0` | `2A:C5B6` | Ask for a termination effect. |
| `2A:C5C1` | `56 C7` | `2A` | `2A:C756` | `2A:C5C0` | Debris attempt inside the six-iteration loop. |
| `2A:C5C8` | `34 C7` | `2A` | `2A:C734` | `2A:C5C7` | Final type 1 request follows the debris attempts. |
| `2A:C735` | `97 DA 00` | encoded | `00:DA97` | `2A:C734` | Reserve one more slot. |
| `2F:A04E` | `21 C8 2F` | encoded | `2F:C821` | `08:C6A5` | Family $1A long pointer. The word read and separate bank load at $08:C6AD assemble the three bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Ordinary small pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Use this $20-byte slot as direct page.
80:D00E  16   8   SEP #$30          ; Narrow A and indexes.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Zero active byte skips dispatch.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear the previous presentation bit.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; ID doubled into a word table in program bank $80.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Stride 32.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Stop before $1D18 after 40 records.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip inactive.
80:D039   8   8   BPL $80:D048      ; A positive status such as one takes only the visibility path.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E           ; Negative status clears the old bit before updating.
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; The second dispatch uses the same $F653 table.
80:D046   8   8   BRA $80:D050      ; Continue to the next slot.
```

### 80:D048

Restricted presentation and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Only submit retained bit seven.
80:D04C   8   8   JSL $00D859       ; Refresh presentation without calling the local controller.
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Same pool boundaries.
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F717

Type 1 ID $0C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F717   8   8   JSL $01EB6A       ; Call the shared water-effect controller.
80:F71B   8   8   RTS               ; Return to the selected slot loop.
```

### 01:EB6A

Initialize once and classify the effect.

```asm
; Source    M   X   Instruction       Interpretation
01:EB6A   8   8   LDA $01
01:EB6C   8   8   BNE $01:EBB4      ; Every nonzero phase skips setup.
01:EB6E   8   8   INC $01           ; Increment zero to one.
01:EB70   8   8   LDA $7F8218
01:EB74   8   8   STA $18           ; Copy the runtime value indexed by $18.
01:EB76   8   8   LDA $7F8318
01:EB7A   8   8   STA $11           ; Use matching attributes.
01:EB7C   8   8   LDA #$1A
01:EB7E   8   8   STA $16           ; Sequence family $1A.
01:EB80   8   8   LDA $0B
01:EB82   8   8   AND #$7F          ; Remove bit seven only for the sequence lookup.
01:EB84   8   8   JSL $08C690       ; Install the first clock record.
01:EB88   8   8   STZ $12           ; Choose list zero.
01:EB8A   8   8   LDA $0B
01:EB8C   8   8   BIT #$02
01:EB8E   8   8   BEQ $01:EBB4      ; Bit one clear enters the clock update on this same visit.
01:EB90   8   8   STZ $1E           ; Moving variants clear both extra bytes.
01:EB92   8   8   STZ $1F
01:EB94   8   8   LDA $0B
01:EB96   8   8   BMI $01:EBA7      ; Negative subtype overrides bit zero for speed.
01:EB98   8   8   LSR A             ; Otherwise carry receives bit zero.
01:EB99   8   8   REP #$20
01:EB9B  16   8   BCC $01:EBA2      ; Clear chooses $0200.
01:EB9D  16   8   LDA #$0140        ; Odd positive chooses $0140.
01:EBA0  16   8   BRA $01:EBAC      ; Join speed storage.
```

### 01:EBA2

Fast rising case.

```asm
; Source    M   X   Instruction       Interpretation
01:EBA2  16   8   LDA #$0200        ; Two pixels per update.
01:EBA5  16   8   BRA $01:EBAC      ; Join speed storage.
```

### 01:EBA7

Negative subtype and common speed write.

```asm
; Source    M   X   Instruction       Interpretation
01:EBA7   8   8   REP #$20
01:EBA9  16   8   LDA #$00C0        ; Three quarters of a pixel per update.
01:EBAC  16   8   STA $1C           ; Set upward velocity.
01:EBAE  16   8   STZ $1A           ; Zero horizontal velocity.
01:EBB0  16   8   SEP #$20
01:EBB2   8   8   BRA $01:EBD3      ; Move immediately without ticking the clock.
```

### 01:EBB4

Subsequent motion or surface clock.

```asm
; Source    M   X   Instruction       Interpretation
01:EBB4   8   8   JSL $08C673       ; Advance the common clock before classification.
01:EBB8   8   8   LDA $0B
01:EBBA   8   8   BIT #$02
01:EBBC   8   8   BNE $01:EBD3      ; Moving variants ignore terminal flags.
01:EBBE   8   8   REP #$20
01:EBC0  16   8   LDA $1F40
01:EBC3  16   8   BEQ $01:EBC7      ; No nonzero surface value means retain the current Y.
01:EBC5  16   8   STA $08           ; Replace integer Y alone.
01:EBC7  16   8   SEP #$20
01:EBC9   8   8   LDA $0F
01:EBCB   8   8   BPL $01:EBF5      ; Nonnegative clock flag reaches camera testing.
01:EBCD   8   8   STZ $19           ; Terminal surface cleanup alone clears +$19 here.
01:EBCF   8   8   JML $00DB5C       ; Clear slot with no further submission.
```

### 01:EBD3

Motion and material precedence.

```asm
; Source    M   X   Instruction       Interpretation
01:EBD3   8   8   JSL $00D9AF       ; Integrate before sampling.
01:EBD7   8   8   JSR $EBFE         ; Read foreground material at the moved center minus three in Y.
01:EBDA   8   8   CMP #$0D
01:EBDC   8   8   BEQ $01:EBF5      ; Material $0D bypasses the surface comparison.
01:EBDE   8   8   CMP #$0E
01:EBE0   8   8   BEQ $01:EBF5      ; So does $0E.
01:EBE2   8   8   REP #$20
01:EBE4  16   8   LDA $1F40
01:EBE7  16   8   BEQ $01:EBEB      ; Zero surface skips CMP and preserves Z through SEP.
01:EBE9  16   8   CMP $08           ; Compare the surface word against center Y, not the sample point.
01:EBEB  16   8   SEP #$20
01:EBED   8   8   BEQ $01:EBF1      ; Zero line or equality retires.
01:EBEF   8   8   BCC $01:EBF5      ; Only an unsigned surface strictly below center Y numerically permits submission.
```

### 01:EBF1

Common rejection.

```asm
; Source    M   X   Instruction       Interpretation
01:EBF1   8   8   JML $00DB5C       ; Clear the slot, including its visibility word.
```

### 01:EBF5

Submit or remove.

```asm
; Source    M   X   Instruction       Interpretation
01:EBF5   8   8   JSL $00D859       ; Check camera bounds and attempt list insertion.
01:EBF9   8   8   LDA $0E
01:EBFB   8   8   BEQ $01:EBF1      ; Zero status tails to cleanup.
01:EBFD   8   8   RTL               ; Nonzero survives regardless of list capacity.
```

### 01:EBFE

Foreground query with saved direct page.

```asm
; Source    M   X   Instruction       Interpretation
01:EBFE   8   8   REP #$30
01:EC00  16  16   LDA $05
01:EC02  16  16   STA $0000         ; Save center X.
01:EC05  16  16   LDA $08
01:EC07  16  16   SEC
01:EC08  16  16   SBC #$0003        ; Subtract three from integer Y with word wrapping.
01:EC0B  16  16   STA $0002
01:EC0E  16  16   PHD               ; Save the current slot base.
01:EC0F  16  16   LDA #$0000
01:EC12  16  16   TCD               ; Select zero direct page.
01:EC13  16  16   JSL $08CC28       ; Compute a word offset into the expanded map.
01:EC17  16  16   LDA $7E2800,X     ; Fetch a material-record offset, used directly as Y.
01:EC1B  16  16   TAY
01:EC1C  16  16   LDA $09C2
01:EC1F  16  16   STA $10           ; Install the low word of the material table base.
01:EC21  16  16   LDA $09C4
01:EC24  16  16   LDA $09C4         ; This repeats the preceding word read.
01:EC27  16  16   STA $12           ; Low byte supplies the bank. The next scratch byte is outside the long pointer.
01:EC29  16  16   LDA [$10],Y       ; Long indirect indexed read.
01:EC2B  16  16   AND #$00FF        ; Keep the material byte.
01:EC2E  16  16   SEP #$30          ; Return in byte widths.
01:EC30   8   8   PLD               ; Restore the original slot direct page.
01:EC31   8   8   RTS
```

### 08:CC28

Map helper entry.

```asm
; Source    M   X   Instruction       Interpretation
08:CC28  16  16   JSR $CC3C         ; Use the foreground grid.
08:CC2B  16  16   RTL
```

### 08:CC3C

Map indexing with D zero.

```asm
; Source    M   X   Instruction       Interpretation
08:CC3C  16  16   LDA #$E800
08:CC3F  16  16   STA $10           ; Layout base $E800.
08:CC41  16  16   LDA #$007E
08:CC44  16  16   STA $12           ; Bank $7E.
08:CC46  16  16   LDA $02
08:CC48  16  16   AND #$00F0
08:CC4B  16  16   ASL A
08:CC4C  16  16   STA $04           ; Local row times 32.
08:CC4E  16  16   LDA $00
08:CC50  16  16   AND #$00FF
08:CC53  16  16   LSR A
08:CC54  16  16   LSR A
08:CC55  16  16   LSR A
08:CC56  16  16   AND #$FFFE        ; Even column byte offset from local X.
08:CC59  16  16   CLC
08:CC5A  16  16   ADC $04
08:CC5C  16  16   STA $06           ; Save the row plus column offset.
08:CC5E  16  16   LDA $00
08:CC60  16  16   XBA
08:CC61  16  16   AND #$001F        ; Horizontal screen coordinate modulo 32.
08:CC64  16  16   STA $04
08:CC66  16  16   LDA $02
08:CC68  16  16   AND #$1F00        ; Vertical screen bits.
08:CC6B  16  16   LSR A
08:CC6C  16  16   LSR A
08:CC6D  16  16   LSR A
08:CC6E  16  16   CLC
08:CC6F  16  16   ADC $04           ; Add horizontal screen number to 32 times the vertical screen number.
08:CC71  16  16   TAY
08:CC72  16  16   LDA [$10],Y       ; Read the screen ID.
08:CC74  16  16   AND #$00FF        ; Keep its low byte.
08:CC77  16  16   TAY
08:CC78  16  16   XBA
08:CC79  16  16   ASL A             ; After XBA this multiplies the scene number by 512 with word wrap.
08:CC7A  16  16   CLC
08:CC7B  16  16   ADC $06
08:CC7D  16  16   TAX               ; X is the offset relative to $7E:2800.
08:CC7E  16  16   RTS
```

### 08:C690

Install a clock record.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30          ; Widen both registers temporarily.
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Three-byte family index.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Family $1A uses entry $2F:A04E.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Load the bank byte separately.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the selector for a relative word.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read a relative offset, not a bank-local absolute address.
08:C6BF  16  16   ADC $14           ; Add the sequence directory base.
08:C6C1  16  16   STA $14           ; Store record pointer. Setup has X16 here and the clock path has X8. SEP normalizes both.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Install duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Install control byte.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore entering widths.
```

### 08:C6DA

Clock return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; A8 and X8 on this effect path.
```

### 08:C673

Advance a clock, including signed-flag records.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement first.
08:C679   8   8   BNE $08:C6D8      ; Nonzero countdown preserves the current record.
08:C67B   8   8   LDA #$2F          ; Use bank $2F.
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Step three bytes.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; Nonnegative flag selects that record directly.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Otherwise add the signed relative word there.
08:C68E  16   8   BRA $08:C6C1      ; Merge at the record installation path.
```

### 00:D9AF

Integrate fixed-point coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Widen A and clear carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Apply the horizontal word.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Propagate carry and sign.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract positive upward velocity.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Correct the high coordinate byte.
00:D9E1   8   8   PLP               ; Return original widths.
```

### 00:D9E2

Integrator return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Byte caller.
```

### 00:D859

Camera gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Unsigned X distance plus 32 must be below 320.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Unsigned Y distance plus 16 must be below 256.
00:D877  16   8   BCC $00:D87E      ; Inside uses the submission path.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside clears status.
00:D87D   8   8   RTL
```

### 00:D87E

List selection.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20          ; Incoming carry branch at $00:D877 preserves word A and byte X. Narrow A here.
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set status $81 before testing queue capacity.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use +$12 as list offset.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; The zero selector uses the first list.
```

### 00:D8B0

List zero.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Capacity 32, no status reset on overflow.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Queue the direct page address.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Increase count.
00:D8C4   8   8   RTL
```

### 00:DB5C

Release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the active and phase bytes.
00:DB60  16   8   STZ $02           ; Clear the second word.
00:DB62  16   8   STZ $0E           ; Clear status and record flags. Positions are retained.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:DA97

Shared small allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Free requires a zero word.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Step 32.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; End before $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns A8 and X16 with Z clear.
00:DAB0   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Select byte A and set Z, leaving wide X.
00:DB01   8  16   RTL
```

### 08:9445

Player call order before action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:9445   8   8   JSR $C00B
08:9448   8   8   JSR $C051         ; Probe a marker before running the countdown.
08:944B   8   8   JSR $C0DF         ; A marker can start and decrement the countdown on this same pass.
```

### 08:9479

Player action and surface checks.

```asm
; Source    M   X   Instruction       Interpretation
08:9479   8   8   LDX $01
08:947B   8   8   JSR ($94C6,X)
08:947E   8   8   JSR $C029         ; Compare old and new Y after player action.
```

### 08:9499

Player periodic effect.

```asm
; Source    M   X   Instruction       Interpretation
08:9499   8   8   JSR $C12D         ; Try a breath after surface comparison.
```

### 08:C029

Enter a moving water surface.

```asm
; Source    M   X   Instruction       Interpretation
08:C029   8   8   REP #$20
08:C02B  16   8   LDA $1F40
08:C02E  16   8   BEQ $08:C04E      ; A zero line disables this route.
08:C030  16   8   CMP $08
08:C032  16   8   BCS $08:C043      ; Current Y at or above the line follows the exit check.
08:C034  16   8   CMP $24
08:C036  16   8   BCC $08:C04E      ; If previous Y was already greater than this line, skip.
08:C038  16   8   SEP #$20
08:C03A   8   8   LDA #$20
08:C03C   8   8   STA $74           ; Seed 32 before any allocation.
08:C03E   8   8   LDA #$00
08:C040   8   8   JMP $C0B2         ; Request subtype zero.
```

### 08:C043

Exit a moving water surface.

```asm
; Source    M   X   Instruction       Interpretation
08:C043   8   8   CMP $24
08:C045   8   8   BCS $08:C04E      ; Previous Y must have been strictly greater than the same line.
08:C047   8   8   SEP #$20
08:C049   8   8   LDA #$01
08:C04B   8   8   JMP $C0B2         ; Request subtype one.
```

### 08:C04E

No crossing.

```asm
; Source    M   X   Instruction       Interpretation
08:C04E   8   8   SEP #$20          ; Normalize A to byte.
08:C050   8   8   RTS
```

### 08:C051

Marker entry path before allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:C051   8   8   ASL $72           ; Shift old marker into bit one.
08:C053   8   8   STZ $29
08:C055   8   8   LDA #$08
08:C057   8   8   STA $2A           ; Center X, Y plus eight.
08:C059   8   8   JSR $C327         ; Query material if allowed.
08:C05C   8   8   CMP #$0E
08:C05E   8   8   BNE $08:C0AF      ; Require $0E.
08:C060   8   8   LDA $27
08:C062   8   8   BEQ $08:C0AF      ; Also require nonzero +$27.
08:C064   8   8   LDA #$01
08:C066   8   8   TSB $72           ; Mark current presence before attempting a slot.
08:C068   8   8   LDA #$02
08:C06A   8   8   BIT $72
08:C06C   8   8   BNE $08:C0AF      ; Previous presence prevents repeat requests.
08:C06E   8   8   JSL $00DA97       ; Reserve a small slot.
```

### 08:C072

Marker result.

```asm
; Source    M   X   Instruction       Interpretation
08:C072   8  16   BNE $08:C0AF      ; Failure suppresses cue and countdown setup.
08:C074   8  16   LDA #$14
08:C076   8  16   JSL $008549       ; Request cue $14 with X preserved.
08:C07A   8  16   INC $0000,X
08:C07D   8  16   LDA #$0C
08:C07F   8  16   STA $000A,X       ; Store ID $0C.
08:C082   8  16   LDY #$0001        ; Default to exit subtype one.
08:C085   8  16   REP #$20
08:C087  16  16   LDA $08
08:C089  16  16   SEC
08:C08A  16  16   SBC $24           ; Current Y minus prior Y.
08:C08C  16  16   SEP #$20
08:C08E   8  16   BEQ $08:C092
08:C090   8  16   BMI $08:C097      ; Negative leaves the default.
08:C092   8  16   LDA #$20
08:C094   8  16   STA $74           ; Other results arm the burst countdown.
08:C096   8  16   DEY               ; Decrement the selector to zero.
08:C097   8  16   TYA
08:C098   8  16   STA $000B,X       ; Store the subtype.
08:C09B   8  16   REP #$21
08:C09D  16  16   LDA $05
08:C09F  16  16   STA $0005,X
08:C0A2  16  16   LDA $2A
08:C0A4  16  16   AND #$00FF
08:C0A7  16  16   ADC $08
08:C0A9  16  16   AND #$FFF0        ; Align the sampled Y down to a 16-pixel boundary.
08:C0AC  16  16   STA $0008,X
08:C0AF  16  16   SEP #$30          ; Restore byte widths, including on failure.
08:C0B1   8   8   RTS
```

### 08:C0B2

Moving-line request.

```asm
; Source    M   X   Instruction       Interpretation
08:C0B2   8   8   STA $0000         ; Preserve subtype outside the actor.
08:C0B5   8   8   JSL $00DA97       ; Attempt one reservation.
```

### 08:C0B9

Moving-line spawn.

```asm
; Source    M   X   Instruction       Interpretation
08:C0B9   8  16   BNE $08:C0DC      ; If full, skip cue and writes. An entry has already armed the countdown.
08:C0BB   8  16   LDA #$14
08:C0BD   8  16   JSL $008549       ; Request cue $14.
08:C0C1   8  16   INC $0000,X
08:C0C4   8  16   LDA #$0C
08:C0C6   8  16   STA $000A,X       ; Store ID $0C.
08:C0C9   8  16   LDA $0000
08:C0CC   8  16   STA $000B,X       ; Store the selected crossing direction.
08:C0CF   8  16   REP #$21
08:C0D1  16  16   LDA $05
08:C0D3  16  16   STA $0005,X       ; Use player X.
08:C0D6  16  16   LDA $1F40
08:C0D9  16  16   STA $0008,X       ; Copy the current line.
08:C0DC  16  16   SEP #$30          ; Restore byte widths.
08:C0DE   8   8   RTS
```

### 08:C0DF

Three-at-a-time spray.

```asm
; Source    M   X   Instruction       Interpretation
08:C0DF   8   8   REP #$10
08:C0E1   8  16   LDA $74
08:C0E3   8  16   BEQ $08:C12A      ; Do nothing at zero.
08:C0E5   8  16   DEC A
08:C0E6   8  16   STA $74           ; Save the decremented value.
08:C0E8   8  16   AND #$03
08:C0EA   8  16   BNE $08:C12A      ; Only multiples of four enter the allocation loop.
08:C0EC   8  16   LDY #$0003        ; Allow up to three requests.
08:C0EF   8  16   JSL $00DA97       ; Wide indexes are already selected. Allocation leaves Y intact.
08:C0F3   8  16   BNE $08:C12A      ; Failure skips remaining attempts for this group.
08:C0F5   8  16   INC $0000,X
08:C0F8   8  16   LDA #$0C
08:C0FA   8  16   STA $000A,X       ; ID $0C.
08:C0FD   8  16   LDA #$02
08:C0FF   8  16   STA $000B,X       ; Choose subtype two.
08:C102   8  16   REP #$21
08:C104  16  16   JSL $08CB42       ; First random draw after allocation, restoring the saved clear carry.
08:C108  16  16   AND #$000F
08:C10B  16  16   ADC $05
08:C10D  16  16   SEC
08:C10E  16  16   SBC #$0008
08:C111  16  16   STA $0005,X       ; X offset minus eight through seven.
08:C114  16  16   JSL $08CB42       ; Second draw.
08:C118  16  16   AND #$0007
08:C11B  16  16   CLC
08:C11C  16  16   ADC $08
08:C11E  16  16   CLC
08:C11F  16  16   ADC #$0008
08:C122  16  16   STA $0008,X       ; Y offset eight through fifteen.
08:C125  16  16   SEP #$20
08:C127   8  16   DEY
08:C128   8  16   BNE $08:C0EF      ; Continue until all three have succeeded.
08:C12A   8  16   SEP #$30          ; Restore byte widths.
08:C12C   8   8   RTS
```

### 08:C12D

Periodic breath gate.

```asm
; Source    M   X   Instruction       Interpretation
08:C12D   8   8   LDA $70
08:C12F   8   8   BEQ $08:C16E      ; Require nonzero +$70.
08:C131   8   8   LDA $27
08:C133   8   8   BEQ $08:C16E      ; Require nonzero +$27.
08:C135   8   8   INC $71           ; Increment only on qualified visits.
08:C137   8   8   LDA $71
08:C139   8   8   CMP #$3C
08:C13B   8   8   BCC $08:C16E      ; Below 60 waits.
08:C13D   8   8   JSL $00DA97       ; Try one small slot.
```

### 08:C141

Periodic breath result.

```asm
; Source    M   X   Instruction       Interpretation
08:C141   8  16   BNE $08:C16A      ; Failure still reaches the reset.
08:C143   8  16   INC $0000,X
08:C146   8  16   LDA #$0C
08:C148   8  16   STA $000A,X       ; ID $0C.
08:C14B   8  16   LDA #$03
08:C14D   8  16   STA $000B,X       ; Subtype three.
08:C150   8  16   REP #$21
08:C152  16  16   LDA #$0007
08:C155  16  16   BIT $68           ; Use bit six of +$69.
08:C157  16  16   BVS $08:C15C      ; Set chooses plus seven, clear chooses minus seven.
08:C159  16  16   LDA #$FFF9
08:C15C  16  16   CLC
08:C15D  16  16   ADC $05
08:C15F  16  16   STA $0005,X       ; Save X without changing carry.
08:C162  16  16   LDA $08
08:C164  16  16   ADC #$FFFA        ; Add minus six and the carry from computing X.
08:C167  16  16   STA $0008,X
08:C16A  16  16   SEP #$20
08:C16C   8  16   STZ $71           ; Reset the timer on both outcomes.
08:C16E   8  16   SEP #$30          ; Restore byte widths.
08:C170   8   8   RTS
```

### 08:C327

Player material gate.

```asm
; Source    M   X   Instruction       Interpretation
08:C327   8   8   LDA $7E
08:C329   8   8   BIT #$10
08:C32B   8   8   BNE $08:C332      ; Suppress probing when mask $10 is present.
08:C32D   8   8   JSL $08CB5C       ; Query using player sample offsets.
08:C331   8   8   RTS
```

### 08:C332

Suppressed probe.

```asm
; Source    M   X   Instruction       Interpretation
08:C332   8   8   LDA #$00          ; Supply zero.
08:C334   8   8   RTS
```

### 80:F74F

Small $18 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F74F   8   8   JSL $01EE51       ; Enter another producer from the same pool.
80:F753   8   8   RTS
```

### 01:EE51

Producer lifecycle test.

```asm
; Source    M   X   Instruction       Interpretation
01:EE51   8   8   LDA $01
01:EE53   8   8   BNE $01:EE79      ; An initialized record reaches the player-relative update.
```

### 01:EE79

Producer sample and first state check.

```asm
; Source    M   X   Instruction       Interpretation
01:EE79   8   8   REP #$21
01:EE7B  16   8   LDA $09DD
01:EE7E  16   8   STA $05           ; Follow player X.
01:EE80  16   8   LDA $09E0
01:EE83  16   8   ADC #$0008
01:EE86  16   8   AND #$FFF0
01:EE89  16   8   STA $08           ; Align player Y plus eight.
01:EE8B  16   8   LDA $29
01:EE8D  16   8   PHA
01:EE8E  16   8   LDA #$0800
01:EE91  16   8   STA $29
01:EE93  16   8   JSL $08CB5C       ; Probe after installing offsets zero and eight.
01:EE97  16   8   TAX
01:EE98  16   8   PLA
01:EE99  16   8   STA $29
01:EE9B  16   8   SEP #$20
01:EE9D   8   8   CPX #$0E
01:EE9F   8   8   BNE $01:EEEC      ; Require material $0E.
01:EEA1   8   8   LDA #$04
01:EEA3   8   8   CMP $09DA
01:EEA6   8   8   BNE $01:EEAE      ; Compare player state with four.
01:EEA8   8   8   CMP $1F
01:EEAA   8   8   BEQ $01:EF12      ; If also equal to the prior sample, enter the periodic branch.
01:EEAC   8   8   BRA $01:EF04      ; Changed state goes to setup instead.
```

### 01:EEAE

Check player state two.

```asm
; Source    M   X   Instruction       Interpretation
01:EEAE   8   8   LDA #$02
01:EEB0   8   8   CMP $09DA
01:EEB3   8   8   BNE $01:EEBB
01:EEB5   8   8   CMP $1F
01:EEB7   8   8   BEQ $01:EF12      ; Require the saved sample to match.
01:EEB9   8   8   BRA $01:EF04      ; Changed state enters setup.
```

### 01:EEBB

Check player state $14.

```asm
; Source    M   X   Instruction       Interpretation
01:EEBB   8   8   LDA #$14
01:EEBD   8   8   CMP $09DA
01:EEC0   8   8   BNE $01:EEC8
01:EEC2   8   8   CMP $1F
01:EEC4   8   8   BEQ $01:EF12      ; Same match and cadence.
01:EEC6   8   8   BRA $01:EF04      ; Changed state enters setup.
```

### 01:EEDD

Producer submission and remembered state.

```asm
; Source    M   X   Instruction       Interpretation
01:EEDD   8   8   LDA #$25
01:EEDF   8   8   BIT $09E9
01:EEE2   8   8   BVC $01:EEE6
01:EEE4   8   8   LDA #$65
01:EEE6   8   8   STA $11
01:EEE8   8   8   JSL $00D859       ; Submit the producer.
01:EEEC   8   8   LDA $09DA
01:EEEF   8   8   STA $1F           ; Remember the player state for subsequent calls.
01:EEF1   8   8   RTL
```

### 01:EF04

Transition into a qualifying state.

```asm
; Source    M   X   Instruction       Interpretation
01:EF04   8   8   LDA #$02
01:EF06   8   8   STA $02
01:EF08   8   8   INC $03
01:EF0A   8   8   LDA #$03
01:EF0C   8   8   JSL $08C690       ; Install its sequence.
01:EF10   8   8   BRA $01:EEDD      ; Submit and remember without a child request this visit.
```

### 01:EF12

Periodic producer branch.

```asm
; Source    M   X   Instruction       Interpretation
01:EF12   8   8   LDA $09CC
01:EF15   8   8   BIT #$03
01:EF17   8   8   BNE $01:EF1C      ; Only counter values divisible by four spawn.
01:EF19   8   8   JSR $EF3E         ; Request subtype $83.
01:EF1C   8   8   JSL $08C673
01:EF20   8   8   BRA $01:EEDD      ; Rejoin the producer path.
```

### 01:EF3E

Producer requests another small slot.

```asm
; Source    M   X   Instruction       Interpretation
01:EF3E   8   8   JSL $00DA97       ; Return A8, X16.
```

### 01:EF42

Slow rising variant.

```asm
; Source    M   X   Instruction       Interpretation
01:EF42   8  16   BNE $01:EF74      ; On failure skip writes and RNG.
01:EF44   8  16   INC $0000,X
01:EF47   8  16   LDA #$0C
01:EF49   8  16   STA $000A,X       ; ID $0C.
01:EF4C   8  16   LDA #$83
01:EF4E   8  16   STA $000B,X       ; Subtype $83 shares selector three but takes speed $00C0.
01:EF51   8  16   REP #$21
01:EF53  16  16   LDA $08
01:EF55  16  16   ADC #$0010
01:EF58  16  16   STA $0008,X       ; Y plus sixteen.
01:EF5B  16  16   JSL $08CB42       ; One random draw after reservation.
01:EF5F  16  16   AND #$000F
01:EF62  16  16   STA $0000
01:EF65  16  16   LDA $05
01:EF67  16  16   SEC
01:EF68  16  16   SBC #$0008
01:EF6B  16  16   CLC
01:EF6C  16  16   ADC $0000
01:EF6F  16  16   STA $0005,X       ; X plus a signed offset from minus eight to seven.
01:EF72  16  16   SEP #$20
01:EF74   8  16   SEP #$10          ; Narrow indexes.
01:EF76   8   8   RTS
```

### 2A:C5B2

Jelly Seeker defeat excerpt.

```asm
; Source    M   X   Instruction       Interpretation
2A:C5B2   8   8   LDA $33
2A:C5B4   8   8   STA $11
2A:C5B6   8   8   JSL $08E0F0       ; Ask for a termination effect.
2A:C5BA   8   8   LDX #$05
2A:C5BC   8   8   PHX
2A:C5BD   8   8   LDA $CE00,X
2A:C5C0   8   8   JSR $C756         ; Debris attempt inside the six-iteration loop.
2A:C5C3   8   8   PLX
2A:C5C4   8   8   DEX
2A:C5C5   8   8   BPL $2A:C5BC      ; Loop until negative.
2A:C5C7   8   8   JSR $C734         ; Final type 1 request follows the debris attempts.
```

### 2A:C734

Jelly Seeker requests the same pool.

```asm
; Source    M   X   Instruction       Interpretation
2A:C734   8   8   JSL $00DA97       ; Reserve one more slot.
```

### 2A:C738

Jelly Seeker result.

```asm
; Source    M   X   Instruction       Interpretation
2A:C738   8  16   BNE $2A:C753      ; Skip all writes if full.
2A:C73A   8  16   INC $0000,X
2A:C73D   8  16   LDA #$0C
2A:C73F   8  16   STA $000A,X       ; ID $0C.
2A:C742   8  16   LDA #$03
2A:C744   8  16   STA $000B,X       ; Subtype three.
2A:C747   8  16   REP #$20
2A:C749  16  16   LDA $05
2A:C74B  16  16   STA $0005,X       ; Copy integer X.
2A:C74E  16  16   LDA $08
2A:C750  16  16   STA $0008,X       ; Copy integer Y.
2A:C753  16  16   SEP #$30          ; Normalize both widths.
2A:C755   8   8   RTS
```

### 08:CB42

RNG service on wide producer paths.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16  16   PHP
08:CB43  16  16   REP #$20
08:CB45  16  16   LDA $09D6
08:CB48  16  16   ASL A
08:CB49  16  16   CLC
08:CB4A  16  16   ADC $09D6         ; Compute three times state and swap.
08:CB4D  16  16   XBA
08:CB4E  16  16   SEP #$20
08:CB50   8  16   STA $09D7
08:CB53   8  16   CLC
08:CB54   8  16   ADC $09D6
08:CB57   8  16   STA $09D6         ; Update low state byte.
08:CB5A   8  16   PLP               ; Restore caller widths and carry.
```

### 08:CB5B

Wide producer return.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B  16  16   RTL               ; A16 and X16 are restored at the two reviewed producers.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-jelly-seeker.md`
- `XSharp.Enemies.X2/Enemies/Functional/JellySeeker.cs`
- `XSharp/Engine/Entities/PlayerWaterEffects.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The directory at $2F:A04E points to $2F:C821. Relative offsets for selectors zero through three resolve to $C829, $C843, $C85D and $C869 in that bank. For either surface route the first seven delays total 42. The first clock tick occurs on setup and the negative flag is checked immediately after a record changes, so an uninterrupted visible effect exits on call 42 before waiting out the flagged duration. For rising variants the word at $2F:C875 adds minus twelve back to $C869. No bounds check protects selectors outside the observed set.
- PlayerWaterEffects.cs uses the same 40-slot geometry with original slots enabled, preserves fractional coordinates and orders marker, burst, line and breath logic similarly. Its breath counter resets only if EmitWaterEffect succeeds. Native $08:C141 also resets it on allocation failure at $08:C16C. Under continued qualifying visits, a failed attempt can retry on the next managed call versus 60 qualifying calls on the native path. This comparison assumes corresponding gates and an available slot after failure. Reachability in play was not tested.
- The Jelly Seeker review names the final request. The reviewed JellySeeker class covers movement and discharge, with no local equivalent of this final allocation found. Other lifecycle or host hooks remain possible. The type 1 $18 branch uses +$29 and +$2A beyond one small record temporarily and restores the old word. Other dynamic producers were not ruled out.
- HunterBaseStudio describes shared X2 runtime research independently of a working emulator bridge. No live rendering, collision sample, pool exhaustion or actual frame cadence was tested in either host.
