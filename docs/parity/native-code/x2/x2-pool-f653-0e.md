# X2 — Player-state bursts into type 1 $0E with increasing turn intervals

No type 1 $0E appears in the direct placement tuples. The player state at $08:A632 attempts an initial group of eight children with inputs 7..0, followed by up to five groups of eight with inputs 15..8. Each group stops on the first allocation failure. The children initialize phase and a 64-update lifetime. Motion runs once and the shared control clock twice per active update. Successive turns wait 1, 2, 3 and more updates. A failed camera check can retire a child earlier.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 record at D | +$04 | 3 | X with one fractional byte and a 16-bit integer, incremented by signed +$1A. | `00:D9B2`, `00:D9B6`, `00:D9C3`, `00:D85C` |
| Type 1 record at D | +$07 | 3 | Y with one fractional byte and a 16-bit integer, decremented by signed +$1C. | `00:D9C8`, `00:D9CC`, `00:D9DF`, `00:D86B` |
| Type 1 record at D | +$0E | 1 | Camera admission marker. Rejection clears it, acceptance installs $81 before checking queue capacity. | `00:D87B`, `00:D882` |
| Type 1 record at D | +$0F | 1 | Second control record byte, including sign bit for cursor continuation. | `08:C6CD` |
| Type 1 record at D | +$13 | 1 | Byte control duration loaded from the current record. | `08:C6C7` |
| Type 1 record at D | +$14 | 2 | Group base, then control cursor in the group bank. | `08:C6A9`, `08:C6C1` |
| Type 1 record at D | +$16 | 1 | Control group, zero extended to form a three-byte directory index. | `08:C697`, `08:C69C` |
| Type 1 record at D | +$17 | 1 | Third control byte with bit 7 set. | `08:C6D2`, `08:C6D6` |
| Type 1 record at D | +$00 | 1 | Live byte, initialized by increment without setting bit 7. The restricted scan therefore skips active motion. | `08:A6D3`, `80:D039`, `00:DB5E` |
| Type 1 record at D | +$01 | 1 | Even offset 0 or 2. Allocation tests the first two bytes together. | `00:DA9C`, `01:EC61`, `01:EC79` |
| Type 1 record at D | +$03 | 1 | Elapsed active calls in the current turn interval. Increments before comparison, resets on a turn. | `01:EC7F`, `01:ECC9`, `01:ECD1` |
| Type 1 record at D | +$0A | 1 | Local table ID $0E. | `08:A6D8`, `80:D018`, `80:D03F` |
| Type 1 record at D | +$0B | 1 | Producer's Y value 7 down to 0. Replaced by mapped phase. Turn adds two modulo 256 and indexes using only bits 0..4. | `08:A6E0`, `01:EC93`, `01:EC98`, `01:ECD3`, `01:ECD9` |
| Type 1 record at D | +$0C | 1 | Turn interval, initially 1. Increments after each completed turn. | `01:EC83`, `01:ECCB`, `01:ECCF` |
| Type 1 record at D | +$0D | 1 | Lifetime $40. Once initialized it decrements once per state 2 call, independent of phase updates. | `01:EC91`, `01:ECF2` |
| Type 1 record at D | +$11 | 1 | Initialized to $32. | `01:ECB1` |
| Type 1 record at D | +$12 | 1 | Output list selector, explicitly zeroed for this route. | `01:EC7D`, `00:D886` |
| Type 1 record at D | +$18 | 1 | Cleared on initialization. Further interpretation unverified. | `01:EC7B` |
| Type 1 record at D | +$1A | 2 | Signed horizontal increment, twice the selected component in 8.8 format. | `01:ECA3`, `01:ECE4`, `00:D9B4` |
| Type 1 record at D | +$1C | 2 | Signed vertical increment in 8.8 format, initially unscaled then doubled on each turn. | `01:ECA9`, `01:ECEA`, `00:D9CA` |
| Type 1 record at D | +$1E | 2 | Cleared on initialization. Velocity-only movement bypasses acceleration. | `01:ECAB` |
| ROM in DB $06 | $F2A4 + 4 * phase | 4 | Two signed 16-bit components in each of 32 phase rows. The eight initial directions use multiples of four. | `01:EC9F`, `01:ECA6`, `01:ECE0`, `01:ECE6` |
| Low WRAM | $00E9 | 1 | Count of D pointers in the $0740 list, max 32. | `00:D8B0`, `00:D8C1` |
| Player record at D | +$03 | 1 | Substate byte. Two produces the first burst, four can repeat, six only returns. | `08:A632`, `08:A68D`, `08:A71A` |
| Player record at D | +$8B | 1 | Wait counter then periodic lifetime. Replaced with $A0 before initial child allocation. | `08:A687`, `08:A6BD`, `08:A702`, `08:A714` |
| Low WRAM | $0000 | 1 | Seed zero for the first group, eight for the periodic groups. Added to descending Y before writing child +$0B. | `08:A6C5`, `08:A70E`, `08:A6DD` |
| ROM in DB $06 | $E7DF | 16 | Directions 0..7 yield 4*i. Directions 8..15 yield 2 + 4*(i-8). All sixteen produce even phases. | `01:EC95` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F66F` | `21 F7` | `80` | `80:F721` | `80:D01C` | Ordinary ID $0E table entry, $F653 + $1C. |
| `80:F66F` | `21 F7` | `80` | `80:F721` | `80:D043` | Restricted dispatch uses the same word. |
| `01:EC73` | `77 EC` | `01` | `01:EC77` | `01:EC63` | State zero initialization. |
| `01:EC75` | `BE EC` | `01` | `01:ECBE` | `01:EC63` | State two movement. |
| `01:EC96` | `DF E7` | `06` | `06:E7DF` | `01:EC95` | Byte phase map in normal stage DB=$06. |
| `01:ECA0` | `A4 F2` | `06` | `06:F2A4` | `01:EC9F` | Initial first component of the signed word pair. |
| `01:ECA7` | `A6 F2` | `06` | `06:F2A6` | `01:ECA6` | Initial second component. |
| `01:ECE1` | `A4 F2` | `06` | `06:F2A4` | `01:ECE0` | New X component using the low five phase bits. |
| `01:ECE7` | `A6 F2` | `06` | `06:F2A6` | `01:ECE6` | New Y component using the same stride. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Output queue for the initialized zero selector. |
| `08:A637` | `3F A6` | `08` | `08:A63F` | `08:A634` | Initial substate. |
| `08:A639` | `7D A6` | `08` | `08:A67D` | `08:A634` | Delay and initial burst. |
| `08:A63B` | `F7 A6` | `08` | `08:A6F7` | `08:A634` | Periodic bursts. |
| `08:A63D` | `25 A7` | `08` | `08:A725` | `08:A634` | Terminal return. |
| `08:9640` | `32 A6` | `08` | `08:A632` | `08:9631` | Player state $0C enters the four-way dispatch. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Nonzero uses the restricted traversal. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | JSR enters the ordinary $20-stride loop. |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | Bypasses this controller. |
| `80:F722` | `61 EC 01` | encoded | `01:EC61` | `80:F721` | JSL to the byte-width handler with D at the type 1 record. |
| `08:A6C2` | `07 87 00` | encoded | `00:8707` | `08:A6C1` | Service call before the initial group. |
| `08:A700` | `53 C2` | `08` | `08:C253` | `08:A6FF` | Separate service before the group timer test. SEP at $08:C29B restores both byte widths. |
| `08:A712` | `C8 A6` | `08` | `08:A6C8` | `08:A711` | Start at REP, bypassing the zero-seed store. Restores M8 X8. |
| `08:A6CE` | `97 DA 00` | encoded | `00:DA97` | `08:A6CD` | Request the first free type 1 slot. M8 X16 on return. |
| `01:EC67` | `59 D8 00` | encoded | `00:D859` | `01:EC66` | The state returns here. This also executes after $01:ECF6 cleared the slot. |
| `01:EC6F` | `5C DB 00` | encoded | `00:DB5C` | `01:EC6E` | Zero after output testing clears the slot with no placement link. |
| `01:ECBA` | `90 C6 08` | encoded | `08:C690` | `01:ECB9` | Initialize sequence zero. Restores M8 X8. |
| `01:ECBF` | `AF D9 00` | encoded | `00:D9AF` | `01:ECBE` | Advance position once using the previous heading. |
| `01:ECC3` | `73 C6 08` | encoded | `08:C673` | `01:ECC2` | First shared timer call. |
| `01:ECEF` | `73 C6 08` | encoded | `08:C673` | `01:ECEE` | Second shared timer call, regardless of the turn. |
| `01:ECF7` | `5C DB 00` | encoded | `00:DB5C` | `01:ECF6` | At zero clear the slot, then RTS to the unconditional camera call. |
| `08:A64A` | `D0 A4` | `08` | `08:A4D0` | `08:A649` | Player substate zero establishes the delay and restricts other objects. |
| `08:A665` | `00 C4` | `08` | `08:C400` | `08:A664` | Player substate zero establishes the delay and restricts other objects. |
| `2F:A057` | `53 C9 2F` | encoded | `2F:C953` | `08:C6A5` | Three-byte group pointer. $08:C6A5 reads the word, $08:C6AD reads its bank. |
| `08:C6A6` | `00 A0 2F` | encoded | `2F:A000` | `08:C6A5` | Long indexed directory operand. X is three times the group. |
| `08:C6AE` | `02 A0 2F` | encoded | `2F:A002` | `08:C6AD` | Long indexed directory operand. X is three times the group. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CF2F

Select full or restricted traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29         ; Test scheduler byte $1F29.
80:CF32   8   8   BEQ $80:CF39
80:CF34   8   8   JSR $D02D         ; Nonzero uses the restricted traversal.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Full traversal when the restriction clears.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; JSR enters the ordinary $20-stride loop.
```

### 80:D008

Ordinary type 1 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; D points at the slot, starting at $1818.
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip empty slots.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Reset the per-tick output bit before running this slot.
80:D018   8   8   LDA $0A           ; Unsigned ID in +$0A, scaled by two in byte mode.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Dispatch through a bank-$80 word.
```

### 80:D01F

Step and enforce the exclusive pool end.

```asm
; Source    M   X   Instruction       Interpretation
80:D01F   8   8   REP #$21          ; Restore word A and clear carry. X may return in word mode.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18        ; Forty slots, $1818 through $1CF8 by $20.
80:D028  16   8   BCC $80:D00D      ; Next TCD and SEP restore both byte widths.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted scan still updates occupied slots whose +$00 has bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00           ; Zero bypasses both routes.
80:D037   8   8   BEQ $80:D050
80:D039   8   8   BPL $80:D048      ; Positive skips this update.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A           ; Same byte index as in the ordinary traversal.
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Use the same table and bridge.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Restricted positive slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Only an existing negative +$0E requests the shared output call.
80:D04C   8   8   JSL $00D859       ; Bypasses this controller.
```

### 80:D050

Restricted pool step.

```asm
; Source    M   X   Instruction       Interpretation
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18        ; Same end address and stride.
80:D059  16   8   BCC $80:D032
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 00:DA97

Type 1 free-slot scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97  16  16   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Test +$00..01 as one word.
00:DA9F  16  16   BEQ $00:DAFF      ; First zero word selects the slot.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Exhaustion leaves Z clear after LDA #1.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01
00:DAB0   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z, restore byte A, keep word X.
00:DB01   8  16   RTL
```

### 80:F721

Type 1 ID $0E bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F721   8   8   JSL $01EC61       ; JSL to the byte-width handler with D at the type 1 record.
80:F725   8   8   RTS               ; RTS to the traversal that used the word at $80:F66F.
```

### 08:A632

Player state $0C dispatch by even +$03.

```asm
; Source    M   X   Instruction       Interpretation
08:A632   8   8   LDX $03
08:A634   8   8   JMP ($A637,X)     ; Word table at $08:A637 selects four substates.
```

### 08:A67D

Substate 2 waits for the initial timer.

```asm
; Source    M   X   Instruction       Interpretation
08:A67D   8   8   LDA $8B
08:A67F   8   8   CMP #$02
08:A681   8   8   BNE $08:A687      ; Only the value two clears the selected bits of +$11.
08:A683   8   8   LDA #$0E
08:A685   8   8   TRB $11
08:A687   8   8   DEC $8B
08:A689   8   8   BNE $08:A67C      ; After decrement a nonzero timer returns through the preceding RTS.
08:A68B   8   8   LDA #$04
08:A68D   8   8   STA $03           ; Switch to substate 4 and continue through setup.
```

### 08:A67C

Wait return.

```asm
; Source    M   X   Instruction       Interpretation
08:A67C   8   8   RTS               ; Bypass burst creation until the timer expires.
```

### 08:A695

Substate 2 setup following a service call.

```asm
; Source    M   X   Instruction       Interpretation
08:A695   8   8   STZ $19
08:A697   8   8   STZ $0E           ; Clear the player's +$0E.
08:A699   8   8   STZ $0AE8
08:A69C   8   8   STZ $0B08
08:A69F   8   8   STZ $0B28
08:A6A2   8   8   STZ $1F25
08:A6A5   8   8   STZ $1F26
08:A6A8   8   8   STZ $1F27
08:A6AB   8   8   STZ $1F28
08:A6AE   8   8   STZ $1F29         ; Clear the type 1 restriction among seven consecutive scheduler flags.
08:A6B1   8   8   STZ $1F2A
08:A6B4   8   8   STZ $1F2B
08:A6B7   8   8   LDA #$3C
08:A6B9   8   8   STA $4F           ; Initialize a separate delay of 60.
08:A6BB   8   8   LDA #$A0
08:A6BD   8   8   STA $8B           ; Load the periodic countdown with $A0.
08:A6BF   8   8   LDY #$04
08:A6C1   8   8   JSL $008707       ; Service call before the initial group.
```

### 08:A6C5

First group only.

```asm
; Source    M   X   Instruction       Interpretation
08:A6C5   8   8   STZ $0000         ; Zero absolute scratch seed. Later JSRs skip this instruction.
```

### 08:A6F7

Substate 4 schedules more groups and the final transition.

```asm
; Source    M   X   Instruction       Interpretation
08:A6F7   8   8   DEC $4F
08:A6F9   8   8   BNE $08:A702      ; Only a zero result triggers the separate service.
08:A6FB   8   8   LDA #$03
08:A6FD   8   8   STA $4F           ; Reload its counter to three.
08:A6FF   8   8   JSR $C253         ; Separate service before the group timer test. SEP at $08:C29B restores both byte widths.
08:A702   8   8   LDA $8B
08:A704   8   8   CMP #$01
08:A706   8   8   BCC $08:A714      ; Zero skips group production.
08:A708   8   8   AND #$1F
08:A70A   8   8   BNE $08:A714      ; Only multiples of $20 pass, tested before decrement.
08:A70C   8   8   LDA #$08
08:A70E   8   8   STA $0000         ; Set seed eight, giving initial direction inputs 15 down to 8.
08:A711   8   8   JSR $A6C8         ; Start at REP, bypassing the zero-seed store. Restores M8 X8.
08:A714   8   8   DEC $8B           ; The normal sequence tests $A0, $80, $60, $40 and $20.
08:A716   8   8   BNE $08:A725
08:A718   8   8   LDA #$06
08:A71A   8   8   STA $03           ; Select terminal substate 6.
08:A71C   8   8   INC $1F1C         ; Increment $1F1C and clear two further transition bytes.
08:A71F   8   8   STZ $1F1F
08:A722   8   8   STZ $1F20
08:A725   8   8   RTS               ; Also serves as the terminal table target.
```

### 08:A6C8

Dynamic producer for pool $1818.

```asm
; Source    M   X   Instruction       Interpretation
08:A6C8   8   8   REP #$10
08:A6CA   8  16   LDY #$0007        ; Start Y at seven and descend to zero.
08:A6CD   8  16   JSL $00DA97       ; Request the first free type 1 slot. M8 X16 on return.
08:A6D1   8  16   BNE $08:A6F4      ; Stop at the first failure, retaining earlier children.
08:A6D3   8  16   INC $0000,X       ; Mark this slot occupied.
08:A6D6   8  16   LDA #$0E
08:A6D8   8  16   STA $000A,X       ; Install local ID $0E.
08:A6DB   8  16   TYA
08:A6DC   8  16   CLC
08:A6DD   8  16   ADC $0000
08:A6E0   8  16   STA $000B,X       ; Input is Y plus the seed byte. The allocator leaves Y and this seed unchanged.
08:A6E3   8  16   REP #$20
08:A6E5  16  16   LDA $05
08:A6E7  16  16   STA $0005,X       ; Copy parent integer X only.
08:A6EA  16  16   LDA $08
08:A6EC  16  16   STA $0008,X       ; Copy parent integer Y only.
08:A6EF  16  16   SEP #$20
08:A6F1   8  16   DEY
08:A6F2   8  16   BPL $08:A6CD      ; Repeat while Y remains nonnegative.
08:A6F4   8  16   SEP #$10          ; Restore byte indices.
08:A6F6   8   8   RTS
```

### 01:EC61

Call the current state and then the camera helper, even on expiry.

```asm
; Source    M   X   Instruction       Interpretation
01:EC61   8   8   LDX $01
01:EC63   8   8   JSR ($EC73,X)     ; Even +$01 chooses a word in bank $01.
01:EC66   8   8   JSL $00D859       ; The state returns here. This also executes after $01:ECF6 cleared the slot.
01:EC6A   8   8   LDA $0E
01:EC6C   8   8   BNE $01:EC72      ; Nonzero +$0E returns immediately.
01:EC6E   8   8   JML $00DB5C       ; Zero after output testing clears the slot with no placement link.
```

### 01:EC72

Return from the accepted route.

```asm
; Source    M   X   Instruction       Interpretation
01:EC72   8   8   RTL               ; RTL to the bridge.
```

### 01:EC77

State zero sets the initial turn interval.

```asm
; Source    M   X   Instruction       Interpretation
01:EC77   8   8   LDA #$02
01:EC79   8   8   STA $01           ; Select state 2 for the next update.
01:EC7B   8   8   STZ $18           ; Clear +$18, +$12 and elapsed turn count.
01:EC7D   8   8   STZ $12
01:EC7F   8   8   STZ $03
01:EC81   8   8   LDA #$01
01:EC83   8   8   STA $0C           ; Set turn threshold to one. +$0C is local state here.
01:EC85   8   8   LDA $0B
01:EC87   8   8   CMP #$08          ; Compare with eight, but the next branch ignores all flags.
01:EC89   8   8   BRA $01:EC8F      ; Unconditionally select $40. The neighboring $20 literal is skipped.
```

### 01:EC8F

Initialize from the phase map using DB=$06.

```asm
; Source    M   X   Instruction       Interpretation
01:EC8F   8   8   LDA #$40
01:EC91   8   8   STA $0D           ; Install 64 active calls of lifetime.
01:EC93   8   8   LDX $0B
01:EC95   8   8   LDA $E7DF,X       ; Direction input selects a byte. Inputs 0..7 give 0, 4, ..., 28.
01:EC98   8   8   STA $0B           ; Replace the input by its mapped phase.
01:EC9A   8   8   ASL A
01:EC9B   8   8   ASL A
01:EC9C   8   8   TAX               ; Byte X = phase * 4.
01:EC9D   8   8   REP #$20
01:EC9F  16   8   LDA $F2A4,X       ; Read X component of the signed word pair.
01:ECA2  16   8   ASL A
01:ECA3  16   8   STA $1A           ; Initial vx is doubled.
01:ECA5  16   8   ASL A             ; The extra shift is overwritten by LDA before use.
01:ECA6  16   8   LDA $F2A6,X
01:ECA9  16   8   STA $1C           ; Initial vy is the unscaled second word.
01:ECAB  16   8   STZ $1E           ; Clear +$1E as a word.
01:ECAD  16   8   SEP #$20
01:ECAF   8   8   LDA #$32
01:ECB1   8   8   STA $11           ; Set +$11 to $32.
01:ECB3   8   8   LDA #$1D
01:ECB5   8   8   STA $16           ; Use control group $1D.
01:ECB7   8   8   LDA #$00
01:ECB9   8   8   JSL $08C690       ; Initialize sequence zero. Restores M8 X8.
01:ECBD   8   8   RTS               ; Return for the first camera check without moving.
```

### 01:ECBE

State two moves, turns conditionally and checks lifetime.

```asm
; Source    M   X   Instruction       Interpretation
01:ECBE   8   8   JSL $00D9AF       ; Advance position once using the previous heading.
01:ECC2   8   8   JSL $08C673       ; First shared timer call.
01:ECC6   8   8   LDA $03
01:ECC8   8   8   INC A
01:ECC9   8   8   STA $03           ; Increment elapsed count.
01:ECCB   8   8   CMP $0C
01:ECCD   8   8   BCC $01:ECEE      ; If elapsed is below threshold, leave the heading unchanged.
01:ECCF   8   8   INC $0C           ; Otherwise extend the next interval and reset elapsed.
01:ECD1   8   8   STZ $03
01:ECD3   8   8   INC $0B           ; Increase the phase byte by two, without storing its masked form.
01:ECD5   8   8   INC $0B
01:ECD7   8   8   LDA $0B
01:ECD9   8   8   AND #$1F          ; Mask to five bits just for the table index.
01:ECDB   8   8   ASL A
01:ECDC   8   8   ASL A
01:ECDD   8   8   TAX
01:ECDE   8   8   REP #$20
01:ECE0  16   8   LDA $F2A4,X
01:ECE3  16   8   ASL A
01:ECE4  16   8   STA $1A           ; Install twice the new X component.
01:ECE6  16   8   LDA $F2A6,X
01:ECE9  16   8   ASL A
01:ECEA  16   8   STA $1C           ; After the first turn the Y component is also doubled.
01:ECEC  16   8   SEP #$20
01:ECEE   8   8   JSL $08C673       ; Second shared timer call, regardless of the turn.
01:ECF2   8   8   DEC $0D           ; Lifetime decreases exactly once.
01:ECF4   8   8   BNE $01:ECFA
01:ECF6   8   8   JSL $00DB5C       ; At zero clear the slot, then RTS to the unconditional camera call.
01:ECFA   8   8   RTS
```

### 00:D9AF

Save flags for velocity-only movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; No acceleration step in this path.
```

### 00:D9B0

Add signed X and subtract signed Y fixed-point velocities across three-byte coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04           ; Read the fractional and low integer bytes of X as one word.
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Store their sum with +$1A.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B           ; Select $00 or $FF extension while preserving carry.
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Update X high including the carry.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract +$1C from the low word of Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D           ; Select sign extension for Y without altering borrow.
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Finish the high byte of Y.
00:D9E1   8   8   PLP               ; Restore entry flags.
```

### 00:D9E2

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The callers here entered M8 X8.
```

### 08:C673

Update the shared control timer once per call.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement modulo 256.
08:C679   8   8   BNE $08:C6D8      ; Nonzero bypasses cursor changes.
08:C67B   8   8   LDA #$2F          ; Use control bank $2F on expiry.
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance past the three-byte record.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; If cached sign is clear, load that record immediately.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Otherwise add the indirect displacement with carry from the prior +3.
08:C68E  16   8   BRA $08:C6C1      ; Both paths converge on the loader.
```

### 08:C690

Initialize the shared control cursor using a byte group and sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save the sequence, masking off the hidden accumulator byte on reload.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Save the zero-extended group.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX               ; X = 3 * group.
08:C6A5  16  16   LDA $2FA000,X     ; Read the low word of a 24-bit directory entry.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Load the bank from the third byte.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the low sequence byte. The shift clears carry.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Fetch a 16-bit displacement at group base + 2 * sequence.
08:C6BF  16  16   ADC $14           ; Add the group base to form the first control record address.
```

### 08:C6C1

Load the timing record and leave the caller's status intact.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Save the selected record offset. Initialization enters with X16. Shared updates may have X8.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Load the byte timer.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Cache flags including the sign bit for relative continuation.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set bit 7 on the third byte.
08:C6D8   8   8   PLB               ; Restore the caller DB.
08:C6D9   8   8   PLP               ; Restore caller M/X.
```

### 08:C6DA

Shared cursor return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Both widths byte for the documented caller.
```

### 00:D859

Check the integer origin against the camera in unsigned 16-bit arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject when (X - cameraX + 32) modulo 65536 is at least 320.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Accept if (Y - cameraY + 16) modulo 65536 is below 256.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear +$0E on rejection.
00:D87D   8   8   RTL               ; Return in byte mode.
```

### 00:D87E

Mark accepted records and dispatch the output path.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Install $81 into +$0E.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use +$12 as an unscaled offset. Negative values map to $0A.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Bank-$00 output selector.
```

### 00:DB5C

Clear the record without dereferencing a placement link.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear occupancy and state as a word.
00:DB60  16   8   STZ $02           ; Clear +$02 and +$03.
00:DB62  16   8   STZ $0E           ; Clear +$0E and +$0F.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL               ; Byte A restored. X width unchanged.
```

### 00:D8B0

Output queue for +$12 equal to zero.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; At 32 entries the append is dropped. +$0E remains $81.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Write the slot D to a word list.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Increment the queue count after insertion.
00:D8C4   8   8   RTL
```

### 08:962F

Player's active-state parent dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Use +$02 as an offset without shifting.
08:9631   8   8   JMP ($9634,X)     ; The $0C entry at $08:9640 points to this substate dispatcher.
```

### 08:A63F

Player substate zero establishes the delay and restricts other objects.

```asm
; Source    M   X   Instruction       Interpretation
08:A63F   8   8   LDA #$02
08:A641   8   8   STA $03           ; Select substate two.
08:A643   8   8   LDA $87
08:A645   8   8   BIT #$10
08:A647   8   8   BEQ $08:A64C      ; Only bit 4 of +$87 requests the optional call.
08:A649   8   8   JSR $A4D0
08:A64C   8   8   REP #$20
08:A64E  16   8   LDA #$0101
08:A651  16   8   STA $1F25
08:A654  16   8   STA $1F27
08:A657  16   8   STA $1F29         ; Word $0101 sets the type 1 scheduler gate and its neighbor.
08:A65A  16   8   LDA #$9609
08:A65D  16   8   STA $31
08:A65F  16   8   SEP #$20
08:A661   8   8   STA $1F2B
08:A664   8   8   JSR $C400
08:A667   8   8   STZ $6B
08:A669   8   8   STZ $58
08:A66B   8   8   LDA #$1E
08:A66D   8   8   STA $8B           ; Load $1E into the delay counter.
08:A66F   8   8   STA $64
```

## Sources

- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `XSharp.Tests/CannonDriverLightMotionTests.cs`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/HUD/XDieExplosion.cs`
- `docs/parity/native-code/x2/x2-player-states.md`

## Open questions

- The predicted turn calls are 1, 3, 6, 10, 15, 21, 28, 36, 45 and 55 if admitted throughout. At call 64 +$00 clears before a final camera check. A passing check can still append D on that update. Visibility after that append has not been tested.
- The producer writes integer origins without explicitly initializing the two fractional bytes. Earlier contents may survive reuse. No general limit on other producers or malformed input selectors was established.
- A zero direct placement count applies only to this family. The adjacent short lifetime literal at $01:EC8B is bypassed by $01:EC89 on this path.
- BaseEngine uses a frame-1 extra group and a 32-frame cadence with alternating phases while the managed dying effect runs. XDieExplosion.OnPostThink computes a growing radius with a constant angular step and a 68-count default. The ROM periodic seed stays eight and the individual velocity changes occur on triangular update counts. No synchronization between host counters and player substates was assumed. CannonDriverLightMotionTests documents the shared component table for a different consumer.
