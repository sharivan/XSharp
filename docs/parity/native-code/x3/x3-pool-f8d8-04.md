# X3 — Earth Commander paired arcs and parent-relative motion

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The $F8D8 pool has no direct stage family. Earth Commander makes two independent requests for ID $04, first $00 then $01 or first $80 then $81. Regular arcs run up to seven active calls and can still test contact on the call that sets phase four. Rotating arcs start at step two, select bytes 4 through 7 by step, and change after five calls then every six. Their collision words depend on the parameter, independent of the step. The position calculation at $04:ED55 uses incoming carry. Substate zero preserves the clear carry from doubling ID four. Substate two instead preserves the unsigned full-byte parent attribute comparison at $04:ECC3, so even equality adds one horizontal subpixel.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X3 hostile projectile record at D | +$0A | 1 | ID $04 selects this bridge only in the hostile projectile pool. | `80:DCB9`, `80:DCBD` |
| X3 hostile projectile record at D | +$0E | 1 | Display flag with bit 7 cleared by the dispatcher. | `80:DCB7` |
| X3 hostile projectile record at D | +$22 | 2 | X integer copy before the projectile update. | `80:DCAB`, `80:DCAD` |
| X3 hostile projectile record at D | +$24 | 2 | Y integer copy before the projectile update. | `80:DCAF`, `80:DCB1` |
| X3 hostile projectile record at D | +$30 | 1 | Initial countdown one, decremented only through phase six when +$33 is nonnegative. | `04:EC2A`, `04:EC65`, `04:EC67` |
| X3 hostile projectile record at D | +$00 | 1 | Activity. The allocator checks this and the phase together, then the parent increments only this byte. | `07:9D36`, `80:DC61`, `80:DC83`, `02:D8E3`, `02:D935` |
| X3 hostile projectile record at D | +$01 | 1 | Raw even phase offset $00 through $0A. Phase $04 releases the slot on the next dispatch. | `07:9D3F`, `04:EC0C`, `04:EC44`, `04:EC70`, `04:ECA7`, `04:ECB9`, `04:ED13` |
| X3 hostile projectile record at D | +$02 | 1 | Substate zero counts down from seven. Substate two tracks parent changes and cycles through four steps. | `07:9D42`, `04:EC46`, `04:EC79`, `04:ECFF` |
| X3 hostile projectile record at D | +$03 | 1 | Reset with the substate. | `07:9D45`, `04:EC48`, `02:D937` |
| X3 hostile projectile record at D | +$04 | 3 | Horizontal coordinate with fraction first. The active update computes a fresh 24-bit value using inherited carry. | `07:9D28`, `04:ED58`, `04:ED67` |
| X3 hostile projectile record at D | +$07 | 3 | Vertical coordinate with fraction first. Active Y subtracts the signed parent speed. | `07:9D23`, `04:ED72`, `04:ED87` |
| X3 hostile projectile record at D | +$0B | 1 | Parameter $00/$01 or $80/$81. Sign controls the substate. Low bit also affects initial attributes. | `07:9D3C`, `04:EC4A`, `04:ECE1`, `04:ED41` |
| X3 hostile projectile record at D | +$11 | 1 | Inherited attributes with conditional flips of bits 6 and 7. | `07:9D54`, `07:9D62`, `04:ECEB`, `04:ECCD` |
| X3 hostile projectile record at D | +$12 | 1 | Initialized to six. | `04:EC20` |
| X3 hostile projectile record at D | +$16 | 1 | Group copied from the parent before the selection call. | `07:9D4A`, `04:EC32` |
| X3 hostile projectile record at D | +$18 | 1 | Inherited byte copied on allocation. | `07:9D4F` |
| X3 hostile projectile record at D | +$1A | 2 | Local horizontal speed is cleared. Parent speed drives position. | `04:EC3A`, `04:EC3C`, `04:ED55` |
| X3 hostile projectile record at D | +$1C | 2 | Local upward speed is cleared. Parent upward speed drives position. | `04:EC36`, `04:EC38`, `04:ED6F` |
| X3 hostile projectile record at D | +$1E | 2 | Two consecutive movement parameters reset on initialization. | `04:EC3E`, `04:EC40` |
| X3 hostile projectile record at D | +$20 | 2 | Collision descriptor word. The regular pair uses $D17D. The rotating pair uses $D15F or $D173. | `04:EC57`, `04:ED48`, `04:ED4B` |
| X3 hostile projectile record at D | +$26 | 1 | Initialized to three. | `04:EC24` |
| X3 hostile projectile record at D | +$27 | 1 | Initialized to one and tested by the common contact routine. | `04:EC28`, `04:CB33` |
| X3 hostile projectile record at D | +$2C | 2 | Additional control word erased on release. | `02:D93B` |
| X3 hostile projectile record at D | +$33 | 1 | Bit 7 bypasses phase-six countdown. The shared helper interprets the low bits. | `04:EC61`, `04:EC63`, `02:DB3F` |
| X3 hostile projectile record at D | +$38 | 1 | Last parent attributes. The initializer seeds this with bit 6 inverted. | `04:ECF6`, `04:ECC3`, `04:ECC7` |
| X3 hostile projectile record at D | +$39 | 1 | Seven-call countdown for regular variants. Rotating variants start at five then reload six. | `04:EC50`, `04:ECB3`, `04:ECDF`, `04:ED1A`, `04:ED20` |
| X3 hostile projectile record at D | +$3A | 1 | Step index starting at two and cycling through three, zero, one and two. | `04:EC2E`, `04:ED22`, `04:ED28`, `04:ED2C`, `04:ED36` |
| X3 hostile projectile record at D | +$3E | 2 | Parent direct-page address. The controller assumes a live record and reads it before checking phase or visibility. | `07:9D2C`, `04:EC80`, `04:ECBE`, `04:ECEF`, `04:ED08` |
| X3 parent record addressed by the child at +$3E | +$01 | 1 | Parent phase exactly four requests removal of either variant. | `04:EC85`, `04:EC8A` |
| X3 parent record addressed by the child at +$3E | +$02 | 1 | Unsigned parent substate at least four ends the regular variant. | `04:ED0A`, `04:ED0D` |
| X3 parent record addressed by the child at +$3E | +$0E | 1 | A zero parent display byte ends the projectile. | `04:EC8C`, `04:EC8F` |
| X3 parent record addressed by the child at +$3E | +$11 | 1 | Comparison against the prior full byte drives both the bit-6 flip and horizontal addition carry. | `04:ECC0`, `04:ECC3`, `04:ECF1` |
| X3 parent record addressed by the child at +$3E | +$1A | 2 | Signed horizontal speed, scaled by 256. | `04:ED55`, `04:ED5E` |
| X3 parent record addressed by the child at +$3E | +$1C | 2 | Signed upward speed, scaled by 256. | `04:ED6F`, `04:ED79` |
| X3 hostile projectile record at D | +$28 | 1 | Allocator default three on a successful request. | `02:D8FC` |
| X3 Earth Commander parent at D | +$39 | 1 | Regular emission cooldown, reloaded to 23 after a pair of attempts. | `07:9BCC`, `07:9BDB`, `07:9BDF` |
| X3 Earth Commander parent at D | +$3C | 2 | Linked record address for the parent transition to rotating arcs. | `07:9C49`, `07:9C4B`, `07:9C50` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8E0` | `4D F9` | `80` | `80:F94D` | `80:DCBD` | Projectile $04 indexes $80:F8D8 + $08. The bank-zero mirror holds the same bytes. |
| `80:F94E` | `0A EC 04` | encoded | `04:EC0A` | `80:F94D` | Projectile $04 call operand. |
| `04:EC12` | `1E EC` | `04` | `04:EC1E` | `04:EC0E` | Phase $00. Initialize. |
| `04:EC14` | `79 EC` | `04` | `04:EC79` | `04:EC0E` | Phase $02. Run the active substate. |
| `04:EC16` | `D5 EC` | `04` | `04:ECD5` | `04:EC0E` | Phase $04. Release the projectile. |
| `04:EC18` | `61 EC` | `04` | `04:EC61` | `04:EC0E` | Phase $06. Check the sign flag and countdown. |
| `04:EC1A` | `6E EC` | `04` | `04:EC6E` | `04:EC0E` | Phase $08. Restore active phase and step immediately. |
| `04:EC1C` | `74 EC` | `04` | `04:EC74` | `04:EC0E` | Phase $0A. Delegate to the common routine. |
| `04:EC33` | `67 B9 04` | encoded | `04:B967` | `04:EC32` | Initialize the selection. |
| `04:EC5E` | `DA EC` | `04` | `04:ECDA` | `04:EC5D` | Alternate initialization. |
| `04:EC6A` | `3F DB 02` | encoded | `02:DB3F` | `04:EC69` | Phase six response dispatch. |
| `04:EC75` | `F6 DD 02` | encoded | `02:DDF6` | `04:EC74` | Phase ten shared response. |
| `04:ECAC` | `B0 EC` | `04` | `04:ECB0` | `04:EC7B` | Byte offset $00 selects the short-lived nonnegative path. |
| `04:ECAE` | `BC EC` | `04` | `04:ECBC` | `04:EC7B` | Byte offset $02 selects the repeating negative path. |
| `04:EC83` | `4F ED` | `04` | `04:ED4F` | `04:EC82` | Position from parent motion. |
| `04:EC92` | `4A B9 04` | encoded | `04:B94A` | `04:EC91` | Advance the selected sequence. |
| `04:EC96` | `8A D5 02` | encoded | `02:D58A` | `04:EC95` | Position test. |
| `04:EC9C` | `31 CB 04` | encoded | `04:CB31` | `04:EC9B` | Player contact test. |
| `04:ECB1` | `03 ED` | `04` | `04:ED03` | `04:ECB0` | Test the parent substate. |
| `04:ECD2` | `17 ED` | `04` | `04:ED17` | `04:ECD1` | Repeat on a six-call countdown after the first five calls. |
| `04:ECD6` | `33 D9 02` | encoded | `02:D933` | `04:ECD5` | Clear the record control words. |
| `04:ECFB` | `33 ED` | `04` | `04:ED33` | `04:ECFA` | Initial selection for the negative pair. |
| `04:ED2F` | `33 ED` | `04` | `04:ED33` | `04:ED2E` | Refresh the selected step. |
| `04:ED3C` | `67 B9 04` | encoded | `04:B967` | `04:ED3B` | Initialize the step selection. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal pass. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Restricted pass. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Restricted display path. |
| `07:9CF8` | `19 9D` | `07` | `07:9D19` | `07:9CF7` | One independent arc request. |
| `07:9D00` | `19 9D` | `07` | `07:9D19` | `07:9CFF` | One independent arc request. |
| `07:9D0D` | `19 9D` | `07` | `07:9D19` | `07:9D0C` | One independent arc request. |
| `07:9D15` | `19 9D` | `07` | `07:9D19` | `07:9D14` | One independent arc request. |
| `07:9D1A` | `DE D8 02` | encoded | `02:D8DE` | `07:9D19` | Allocate from the $1318 pool. |
| `04:EC55` | `7D D1` | `06` | `06:D17D` | `04:EC54` | Literal regular-pair descriptor address, interpreted with DBR $06. |
| `04:ED39` | `87 D1` | `06` | `06:D187` | `04:ED38` | Byte-indexed four-step sequence table under DBR $06. |
| `04:ED49` | `57 D1` | `06` | `06:D157` | `04:ED48` | Base of the word table under DBR $06. |
| `06:D157` | `5F D1` | `06` | `06:D15F` | `04:ED48` | Parameter $80 truncates to byte index $00 after doubling. |
| `06:D159` | `73 D1` | `06` | `06:D173` | `04:ED48` | Parameter $81 truncates to byte index $02 after doubling. |
| `80:D9B7` | `7B DC` | `80` | `80:DC7B` | `80:D9B6` | Restricted projectile loop. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Normal projectile loop. |
| `07:9BD1` | `F1 9C` | `07` | `07:9CF1` | `07:9BD0` | Request the regular pair. |
| `07:9C69` | `04 9D` | `07` | `07:9D04` | `07:9C68` | Request the rotating pair. |
| `04:ECA0` | `36 D6 02` | encoded | `02:D636` | `04:EC9F` | Update the display byte after checking contact. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Descriptor overlap test. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Shared contact response. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Display list chosen by the initial byte offset six. |
| `02:DB6C` | `76 DB` | `02` | `02:DB76` | `02:DB50` | Shared response subcode 1. Its occurrence for this projectile has not been observed. |
| `02:DB6E` | `83 DC` | `02` | `02:DC83` | `02:DB50` | Shared response subcode 2. Its occurrence for this projectile has not been observed. |
| `02:DB70` | `0A DD` | `02` | `02:DD0A` | `02:DB50` | Shared response subcode 3. Its occurrence for this projectile has not been observed. |
| `02:DB72` | `20 DD` | `02` | `02:DD20` | `02:DB50` | Shared response subcode 4. Its occurrence for this projectile has not been observed. |
| `02:DB74` | `4F DD` | `02` | `02:DD4F` | `02:DB50` | Shared response subcode 5. Its occurrence for this projectile has not been observed. |
| `02:DB5A` | `36 D6 02` | encoded | `02:D636` | `02:DB59` | Optional display check. |
| `02:DB5E` | `8A D5 02` | encoded | `02:D58A` | `02:DB5D` | Outer bounds after the response. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCA9

Snapshot the position before dispatching the projectile.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20          ; Use word A for the position snapshot.
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Preserve the old integer X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Preserve the old integer Y.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit 7 of the display byte before calling the selected entry.
80:DCB9   8   8   LDA $0A           ; Read the projectile ID.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; An indexed jump uses one program-bank word per ID and inherits the loop return address.
```

### 80:F94D

Bridge projectile $04 to bank $04.

```asm
; Source    M   X   Instruction       Interpretation
80:F94D   8   8   JSL $04EC0A       ; Long call with the projectile as direct page.
80:F951   8   8   RTS               ; After the long return, resume the pool loop.
```

### 04:EC0A

Dispatch six phases by the raw even offset at +$01.

```asm
; Source    M   X   Instruction       Interpretation
04:EC0A   8   8   SEP #$30          ; Force byte accumulator and index registers.
04:EC0C   8   8   LDX $01           ; The caller supplies an even byte offset, without a multiply or a range check.
04:EC0E   8   8   JSR ($EC12,X)     ; Resolve a short subroutine within program bank $04.
04:EC11   8   8   RTL               ; Return to $80:F951.
```

### 04:EC1E

Initialize shared parameters and request selection three.

```asm
; Source    M   X   Instruction       Interpretation
04:EC1E   8   8   LDA #$06
04:EC20   8   8   STA $12           ; Set +$12 to six.
04:EC22   8   8   LDA #$03
04:EC24   8   8   STA $26           ; Set +$26 to three.
04:EC26   8   8   LDA #$01
04:EC28   8   8   STA $27
04:EC2A   8   8   STA $30           ; Seed +$27 and +$30 with one.
04:EC2C   8   8   LDA #$02
04:EC2E   8   8   STA $3A           ; Seed +$3A with two.
04:EC30   8   8   LDA #$03
04:EC32   8   8   JSL $04B967       ; Request selection three. The caller supplies the inherited group.
```

### 04:EC36

Reset motion and branch on the parameter sign.

```asm
; Source    M   X   Instruction       Interpretation
04:EC36   8   8   STZ $1C           ; Clear both bytes of each speed and zero +$1E and +$1F.
04:EC38   8   8   STZ $1D
04:EC3A   8   8   STZ $1A
04:EC3C   8   8   STZ $1B
04:EC3E   8   8   STZ $1E
04:EC40   8   8   STZ $1F
04:EC42   8   8   LDA #$02
04:EC44   8   8   STA $01           ; Select active phase $02 for the next dispatch.
04:EC46   8   8   STZ $02
04:EC48   8   8   STZ $03           ; Clear the substate and its adjacent byte.
04:EC4A   8   8   LDA $0B
04:EC4C   8   8   BMI $04:EC5D      ; Negative parameters enter the alternate initializer.
04:EC4E   8   8   LDA #$07
04:EC50   8   8   STA $39           ; The nonnegative path stores seven.
04:EC52   8   8   REP #$20
04:EC54  16   8   LDA #$D17D
04:EC57  16   8   STA $20           ; Store word $D17D at +$20.
04:EC59  16   8   SEP #$20
04:EC5B   8   8   BRA $04:EC60      ; Skip the alternate initializer and finish.
```

### 04:EC5D

Initialize the negative-parameter path.

```asm
; Source    M   X   Instruction       Interpretation
04:EC5D   8   8   JSR $ECDA         ; Call the shared local routine.
```

### 04:EC60

Complete phase zero.

```asm
; Source    M   X   Instruction       Interpretation
04:EC60   8   8   RTS               ; No immediate call to the active substate.
```

### 04:EC61

Phase six examines +$33 before decrementing the timer.

```asm
; Source    M   X   Instruction       Interpretation
04:EC61   8   8   LDA $33
04:EC63   8   8   BMI $04:EC69      ; Bit 7 set bypasses the countdown.
04:EC65   8   8   DEC $30           ; With the initial value of one, the first decrement reaches zero. An entering zero wraps to $FF.
04:EC67   8   8   BNE $04:EC79      ; Nonzero falls into the active logic via branch, leaving the phase alone here.
04:EC69   8   8   JSL $02DB3F       ; Negative flags or timer expiry call the shared helper.
04:EC6D   8   8   RTS
```

### 04:EC6E

Phase eight resumes active processing.

```asm
; Source    M   X   Instruction       Interpretation
04:EC6E   8   8   LDA #$02
04:EC70   8   8   STA $01           ; Set the primary phase to two.
04:EC72   8   8   BRA $04:EC79      ; Enter the active substate in this same call.
```

### 04:EC74

Phase ten delegates to the common routine.

```asm
; Source    M   X   Instruction       Interpretation
04:EC74   8   8   JSL $02DDF6       ; The helper returns to a local RTS.
04:EC78   8   8   RTS
```

### 04:EC79

Run the substate and compute projectile coordinates from the parent.

```asm
; Source    M   X   Instruction       Interpretation
04:EC79   8   8   LDX $02           ; Use +$02 as a byte offset into two words.
04:EC7B   8   8   JSR ($ECAC,X)     ; The selected substate may request phase $04 without aborting the rest of this update.
04:EC7E   8   8   REP #$10          ; Widen both indices without touching carry.
04:EC80   8  16   LDX $3E           ; Load the 16-bit parent record address from the tail of this slot.
04:EC82   8  16   JSR $ED4F         ; Use the parent position, parent velocity and the carry bit left by the substate.
```

### 04:EC85

Check parent validity, advance the selection, and test the window.

```asm
; Source    M   X   Instruction       Interpretation
04:EC85   8  16   LDA $0001,X       ; Read the parent phase before dereferencing the display byte.
04:EC88   8  16   CMP #$04
04:EC8A   8  16   BEQ $04:ECA5      ; Exactly phase four forces projectile phase four.
04:EC8C   8  16   LDA $000E,X
04:EC8F   8  16   BEQ $04:ECA5      ; A zero parent display byte also requests removal. The test uses the whole byte.
04:EC91   8  16   JSL $04B94A       ; Advance the selection on a retained parent.
04:EC95   8  16   JSL $02D58A       ; Test the projectile position after calculating it from the parent.
04:EC99   8  16   BCS $04:ECA5      ; Carry set skips contact and schedules phase four.
04:EC9B   8  16   JSL $04CB31       ; Invoke the common contact helper.
```

### 04:ECB0

Substate zero lasts up to seven active calls.

```asm
; Source    M   X   Instruction       Interpretation
04:ECB0   8   8   JSR $ED03         ; Check the linked parent substate first. This helper preserves P.
04:ECB3   8   8   DEC $39           ; Decrement the seven-count even if the parent test has requested removal.
04:ECB5   8   8   BNE $04:ECBB      ; A nonzero result leaves the previous phase decision in place.
04:ECB7   8   8   LDA #$04
04:ECB9   8   8   STA $01           ; A zero result selects phase four for the next dispatch.
04:ECBB   8   8   RTS
```

### 04:ECBC

Substate two watches parent attributes and advances the repeating selection.

```asm
; Source    M   X   Instruction       Interpretation
04:ECBC   8   8   REP #$10
04:ECBE   8  16   LDX $3E           ; Reload the linked parent address.
04:ECC0   8  16   LDA $0011,X
04:ECC3   8  16   CMP $38           ; Compare the entire attributes byte, recording carry for the later X calculation.
04:ECC5   8  16   BEQ $04:ECCF      ; No change skips the bit flip. Equality leaves carry set.
04:ECC7   8  16   STA $38           ; Cache the new byte on any difference.
04:ECC9   8  16   LDA $11
04:ECCB   8  16   EOR #$40
04:ECCD   8  16   STA $11           ; Toggle only bit 6 of the projectile attributes.
04:ECCF   8  16   SEP #$10
04:ECD1   8   8   JSR $ED17         ; Save and restore status around the periodic helper. This preserves the comparison carry.
04:ECD4   8   8   RTS
```

### 04:ECD5

Phase four releases the projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:ECD5   8   8   JSL $02D933       ; The phase switch does not release the record until this entry is dispatched.
04:ECD9   8   8   RTS
```

### 04:ECDA

Configure the second parameter pair.

```asm
; Source    M   X   Instruction       Interpretation
04:ECDA   8   8   PHP
04:ECDB   8   8   SEP #$20
04:ECDD   8   8   LDA #$05
04:ECDF   8   8   STA $39           ; First countdown is five active calls.
04:ECE1   8   8   LDA $0B
04:ECE3   8   8   BIT #$01          ; Test the low bit independently of the parameter sign.
04:ECE5   8   8   BEQ $04:ECED
04:ECE7   8   8   LDA $11
04:ECE9   8   8   EOR #$80
04:ECEB   8   8   STA $11           ; Only the odd variant toggles attribute bit 7 at this step.
04:ECED   8   8   REP #$10
04:ECEF   8  16   LDX $3E           ; Load the parent pointer.
04:ECF1   8  16   LDA $0011,X
04:ECF4   8  16   EOR #$40          ; Initialize the comparison cache with parent bit 6 inverted. An unchanged parent will differ on the first active pass.
04:ECF6   8  16   STA $38
04:ECF8   8  16   SEP #$10
04:ECFA   8   8   JSR $ED33         ; Select the current step and the parameter-dependent descriptor.
04:ECFD   8   8   LDA #$02
04:ECFF   8   8   STA $02           ; Enable substate two.
04:ED01   8   8   PLP               ; Restore the caller status.
```

### 04:ED02

Return from alternate initialization.

```asm
; Source    M   X   Instruction       Interpretation
04:ED02   8   8   RTS               ; Resume at the common phase-zero RTS.
```

### 04:ED03

A parent substate of at least four ends the short-lived path.

```asm
; Source    M   X   Instruction       Interpretation
04:ED03   8   8   PHP
04:ED04   8   8   SEP #$20
04:ED06   8   8   REP #$10
04:ED08   8  16   LDX $3E           ; Use the word at +$3E for this read.
04:ED0A   8  16   LDA $0002,X       ; This reads parent +$02, distinct from the later +$01 check.
04:ED0D   8  16   CMP #$04
04:ED0F   8  16   BCC $04:ED15      ; Unsigned values below four do not request a phase change.
04:ED11   8  16   LDA #$04
04:ED13   8  16   STA $01           ; Set the projectile phase to four.
04:ED15   8  16   PLP               ; Restore status, including the original carry and byte indices.
```

### 04:ED16

Return to the short countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:ED16   8   8   RTS               ; The countdown still runs.
```

### 04:ED17

Advance the repeating step when the countdown reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
04:ED17   8   8   PHP
04:ED18   8   8   SEP #$20
04:ED1A   8   8   DEC $39           ; The initial five-count later becomes six.
04:ED1C   8   8   BNE $04:ED31      ; Return while the decremented byte remains nonzero.
04:ED1E   8   8   LDA #$06
04:ED20   8   8   STA $39           ; Reload six.
04:ED22   8   8   LDA $3A
04:ED24   8   8   CMP #$03
04:ED26   8   8   BPL $04:ED2C      ; Branch on the sign of the byte difference from three. For the normal steps 0 through 3 this wraps step three.
04:ED28   8   8   INC $3A           ; Advance to the next step.
04:ED2A   8   8   BRA $04:ED2E
```

### 04:ED2C

Wrap the step or join after increment.

```asm
; Source    M   X   Instruction       Interpretation
04:ED2C   8   8   STZ $3A           ; Step three wraps to zero.
04:ED2E   8   8   JSR $ED33         ; Both branches select the new step.
04:ED31   8   8   PLP               ; Restore the carry originating at the parent comparison.
```

### 04:ED32

Return to substate two.

```asm
; Source    M   X   Instruction       Interpretation
04:ED32   8   8   RTS               ; Resume at the substate return.
```

### 04:ED33

Select a byte by step and a descriptor word by parameter.

```asm
; Source    M   X   Instruction       Interpretation
04:ED33   8   8   PHP
04:ED34   8   8   SEP #$30
04:ED36   8   8   LDX $3A           ; Use a byte index for the step, initially two.
04:ED38   8   8   LDA $D187,X       ; One byte per sequence step.
04:ED3B   8   8   JSL $04B967       ; Initialize the selected sequence.
04:ED3F   8   8   REP #$20          ; Only A widens.
04:ED41  16   8   LDA $0B
04:ED43  16   8   AND #$00FF        ; Keep the parameter byte, dropping +$0C.
04:ED46  16   8   ASL A
04:ED47  16   8   TAX               ; X remains eight bits. Parameters $80 and $81 doubled in A become offsets zero and two in X.
04:ED48  16   8   LDA $D157,X       ; Read the corresponding word.
04:ED4B  16   8   STA $20           ; Replace +$20 with that word.
04:ED4D  16   8   PLP               ; Restore status.
```

### 04:ED4E

Return after the selection change.

```asm
; Source    M   X   Instruction       Interpretation
04:ED4E   8   8   RTS               ; The caller restores its own status separately.
```

### 04:ED4F

Recompute both 24-bit positions from the parent on each active pass.

```asm
; Source    M   X   Instruction       Interpretation
04:ED4F   8  16   PHP
04:ED50   8  16   REP #$30          ; REP #$30 leaves carry unchanged. There is no CLC before ADC.
04:ED52  16  16   LDA $0004,X
04:ED55  16  16   ADC $001A,X       ; X = parent X + signed horizontal speed + incoming carry in 1/256 pixel units.
04:ED58  16  16   STA $04           ; Store the low word including the fraction.
04:ED5A  16  16   SEP #$20
04:ED5C   8  16   LDA #$00
04:ED5E   8  16   BIT $001B,X       ; Test the parent horizontal sign without modifying carry.
04:ED61   8  16   BPL $04:ED64
04:ED63   8  16   DEC A
04:ED64   8  16   ADC $0006,X       ; Propagate carry and sign extension through the top byte.
04:ED67   8  16   STA $06
04:ED69   8  16   REP #$20
04:ED6B  16  16   SEC               ; Set carry deliberately for Y.
04:ED6C  16  16   LDA $0007,X
04:ED6F  16  16   SBC $001C,X       ; Subtract the signed upward speed from parent Y.
04:ED72  16  16   STA $07
04:ED74  16  16   SEP #$20
04:ED76   8  16   STZ $0000         ; Prepare scratch for sign extension without clobbering borrow.
04:ED79   8  16   BIT $001D,X
04:ED7C   8  16   BPL $04:ED81
04:ED7E   8  16   DEC $0000
04:ED81   8  16   LDA $0009,X
04:ED84   8  16   SBC $0000         ; Propagate the subtraction through the top byte.
04:ED87   8  16   STA $09
04:ED89   8  16   PLP               ; Restore byte A and word indices for the next parent checks.
```

### 04:ED8A

Return from the position helper.

```asm
; Source    M   X   Instruction       Interpretation
04:ED8A   8  16   RTS               ; The same X register still addresses the parent.
```

### 80:DC59

Normal pass through eight hostile projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at the first 64-byte record.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00           ; Use byte activity. Zero skips the slot.
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Call the position snapshot and dispatch routine.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; If $1F26 changed, continue through the alternate pass gate.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance the direct page by 64.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; The last valid record starts at $14D8.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Restricted pass, active records with bit seven set.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; A positive activity byte uses the display-only branch.
80:DC89   8   8   JSR $DCB3         ; A negative activity byte enters after the saved-position stores.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Display-only path and restricted pass stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Only redisplay a positive record if its display flag has bit seven set.
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Return to the ordinary advance path if the mode has changed.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518        ; The same exclusive end applies.
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 02:D8DE

Find an unoccupied projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30
02:D8E0  16  16   LDX #$1318        ; First base $1318.
02:D8E3  16  16   LDA $0000,X       ; Check activity and phase together as a word.
02:D8E6  16  16   BEQ $02:D8F8      ; Only two zero bytes indicate a free record.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Skip 64 bytes on a miss.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Continue while below $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; A = 1, Z clear on failure. X and Y remain wide.
02:D8F7   8  16   RTL
```

### 07:9CF1

Regular pair, request parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
07:9CF1   8   8   PHP
07:9CF2   8   8   SEP #$20
07:9CF4   8   8   STZ $0000         ; Overwrite scratch parameter with zero.
07:9CF7   8   8   JSR $9D19         ; First request returns with byte A and word indices.
```

### 07:9CFA

Regular pair, request parameter one regardless of the first result.

```asm
; Source    M   X   Instruction       Interpretation
07:9CFA   8  16   LDA #$01
07:9CFC   8  16   STA $0000         ; Set the odd parameter independently of the first allocation.
07:9CFF   8  16   JSR $9D19         ; Try the same allocator again.
07:9D02   8  16   PLP               ; Restore caller widths.
```

### 07:9D03

Return from the regular pair.

```asm
; Source    M   X   Instruction       Interpretation
07:9D03   8   8   RTS               ; Neither result is required by the caller.
```

### 07:9D04

Rotating pair, request $80 then $81.

```asm
; Source    M   X   Instruction       Interpretation
07:9D04   8  16   PHP
07:9D05   8  16   SEP #$20
07:9D07   8  16   LDA #$80
07:9D09   8  16   STA $0000         ; The negative parameter selects the repeating substate.
07:9D0C   8  16   JSR $9D19         ; Request the even parameter.
07:9D0F   8  16   LDA #$81
07:9D11   8  16   STA $0000         ; Overwrite scratch with $81.
07:9D14   8  16   JSR $9D19         ; Try the odd member even after an allocation failure.
07:9D17   8  16   PLP               ; Restore saved status.
```

### 07:9D18

Return from the rotating pair.

```asm
; Source    M   X   Instruction       Interpretation
07:9D18   8  16   RTS               ; Return to the parent controller.
```

### 07:9D19

Request one projectile record.

```asm
; Source    M   X   Instruction       Interpretation
07:9D19   8   8   JSL $02D8DE       ; First regular call enters with byte indices. Other calls use word indices. The allocator widens both on entry.
```

### 07:9D1D

Initialize the child in the allocated record and link it to D.

```asm
; Source    M   X   Instruction       Interpretation
07:9D1D   8  16   BNE $07:9D65      ; Failure returns with no writes to a child.
07:9D1F   8  16   REP #$30
07:9D21  16  16   LDA $08
07:9D23  16  16   STA $0008,X       ; Copy the parent integer Y.
07:9D26  16  16   LDA $05
07:9D28  16  16   STA $0005,X       ; Copy the parent integer X.
07:9D2B  16  16   TDC
07:9D2C  16  16   STA $003E,X       ; Store the direct-page address at child +$3E as a word.
07:9D2F  16  16   SEP #$20
07:9D31   8  16   LDA #$04
07:9D33   8  16   STA $000A,X       ; Write local ID four.
07:9D36   8  16   INC $0000,X       ; Activate the slot.
07:9D39   8  16   LDA $0000
07:9D3C   8  16   STA $000B,X       ; Copy the parameter from scratch.
07:9D3F   8  16   STZ $0001,X
07:9D42   8  16   STZ $0002,X
07:9D45   8  16   STZ $0003,X       ; Clear the first three state bytes.
07:9D48   8  16   LDA $16
07:9D4A   8  16   STA $0016,X       ; Inherit group +$16.
07:9D4D   8  16   LDA $18
07:9D4F   8  16   STA $0018,X       ; Inherit +$18.
07:9D52   8  16   LDA $11
07:9D54   8  16   STA $0011,X       ; Copy attributes.
07:9D57   8  16   LDA $0000
07:9D5A   8  16   BIT #$01
07:9D5C   8  16   BNE $07:9D65      ; Odd members keep the original attributes.
07:9D5E   8  16   LDA $11
07:9D60   8  16   EOR #$40
07:9D62   8  16   STA $0011,X       ; Even members begin with bit 6 inverted.
07:9D65   8  16   RTS
```

### 02:D933

Release the projectile.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activity and phase.
02:D937  16   8   STZ $02           ; Clear the substate pair.
02:D939  16   8   STZ $0E           ; Clear display flags.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. The parent pointer and coordinates survive in the unoccupied record.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D58A

Reject positions beyond the outer camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8  16   REP #$20
02:D58C  16  16   SEC
02:D58D  16  16   LDA $05
02:D58F  16  16   SBC $1E5D
02:D592  16  16   CLC
02:D593  16  16   ADC #$0040
02:D596  16  16   CMP #$0180        ; Use the biased unsigned X distance.
02:D599  16  16   BCS $02:D5A8      ; Accept X offsets -64 through 319.
02:D59B  16  16   SEC
02:D59C  16  16   LDA $08
02:D59E  16  16   SBC $1E60
02:D5A1  16  16   CLC
02:D5A2  16  16   ADC #$0040
02:D5A5  16  16   CMP #$0160        ; Accept Y offsets -64 through 287.
02:D5A8  16  16   SEP #$20          ; Return the last comparison carry in byte mode.
02:D5AA   8  16   RTL
```

### 00:8038

Establish the usual X3 data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; The startup sequence loads $06 into DBR. The indexed sequence and descriptor reads assume this bank.
00:803A   8   8   PHA
00:803B   8   8   PLB
```

### 80:D9B1

Choose the restricted or normal projectile loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; Zero requests the normal loop.
80:D9B6   8   8   JSR $DC7B         ; Nonzero requests the restricted loop.
80:D9B9   8   8   BRA $80:D9BE
```

### 80:D9BB

Run the normal loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Call the loop that also copies X and Y.
```

### 02:D8F8

Return a newly reserved candidate.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set the candidate byte at +$28 to three before the caller activates it.
02:D8FF   8  16   SEP #$22          ; Return byte A with Z explicitly set. Success is signalled by Z despite A containing three.
02:D901   8  16   RTL
```

### 07:9BC9

Regular parent emission and cooldown.

```asm
; Source    M   X   Instruction       Interpretation
07:9BC9   8   8   PHP
07:9BCA   8   8   SEP #$20
07:9BCC   8   8   LDA $39           ; Test the parent counter, separate from the child timer at the same offset.
07:9BCE   8   8   BNE $07:9BDF      ; A nonzero counter decrements without attempting a pair.
07:9BD0   8   8   JSR $9CF1         ; Invoke both attempts.
07:9BD3   8   8   LDA #$13
07:9BD5   8   8   JSL $018000       ; Issue the control request after the attempts, irrespective of success.
07:9BD9   8   8   LDA #$17
07:9BDB   8   8   STA $39           ; Reload $17. Twenty-three decrement calls and the next zero test separate regular pairs.
07:9BDD   8   8   BRA $07:9BE1
```

### 07:9BDF

Parent cooldown decrement and status restoration.

```asm
; Source    M   X   Instruction       Interpretation
07:9BDF   8   8   DEC $39           ; Decrement only when entering with a nonzero count.
07:9BE1   8   8   PLP               ; Restore saved flags.
```

### 07:9C44

Rotor-loss transition requests the rotating pair.

```asm
; Source    M   X   Instruction       Interpretation
07:9C44   8   8   PHP
07:9C45   8   8   SEP #$20
07:9C47   8   8   REP #$10
07:9C49   8  16   LDX $3C           ; Use the parent link at +$3C.
07:9C4B   8  16   LDA $0001,X
07:9C4E   8  16   CMP #$04
07:9C50   8  16   BNE $07:9C7B      ; Skip the transition unless the linked phase is exactly four.
07:9C52   8  16   STA $02           ; Write four to the parent substate.
07:9C54   8  16   INC $26
07:9C56   8  16   JSL $02E13F
07:9C5A   8  16   LDA $11
07:9C5C   8  16   EOR #$40
07:9C5E   8  16   STA $11           ; Toggle parent attribute bit 6 before the pair inherits it.
07:9C60   8  16   STA $10
07:9C62   8  16   STZ $1A
07:9C64   8  16   STZ $35
07:9C66   8  16   STZ $36
07:9C68   8  16   JSR $9D04         ; Invoke both rotating requests.
07:9C6B   8  16   LDA #$50
07:9C6D   8  16   STA $38           ; Set the parent counter to $50.
07:9C6F   8  16   LDA #$13
07:9C71   8  16   JSL $018000       ; Request the control cue even after failed allocations.
```

### 04:EC9F

Test display only after checking contact.

```asm
; Source    M   X   Instruction       Interpretation
04:EC9F   8   8   JSL $02D636       ; The ordinary no-contact return from $04:CB6F uses byte indices. The display helper selects a tighter rectangle.
04:ECA3   8   8   BRA $04:ECA9      ; Skip the phase-four store.
```

### 04:ECA5

Request retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:ECA5   8  16   LDA #$04
04:ECA7   8  16   STA $01           ; A failed parent or outer-window test schedules phase four.
```

### 04:ECA9

Return to the primary dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
04:ECA9   8  16   SEP #$10          ; Normalize indices on both exit paths. The display route may already have byte indices.
04:ECAB   8   8   RTS
```

### 04:CB31

Begin the shared contact check.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8  16   REP #$10
04:CB33   8  16   LDA $27           ; Check +$27, initialized to one on these projectiles.
04:CB35   8  16   BNE $04:CB3A
04:CB37   8  16   JMP $CBBF         ; A zero value redirects to the alternate contact path.
```

### 04:CB3A

Check prior visibility and player contact gates.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; A zero display byte skips contact. This precedes the current display test.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; Nonzero global state suppresses contact.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8        ; Select the player record for this path.
04:CB50   8  16   JSL $04CC5C       ; Invoke the descriptor-based overlap test.
04:CB54   8  16   BCC $04:CB6F      ; Carry clear exits without contact.
04:CB56   8  16   JMP $CD6A         ; Carry set continues through the shared response.
```

### 04:CB6F

No-contact return.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indices.
04:CB71   8   8   LDA #$00
04:CB73   8   8   RTL
```

### 04:CC5C

Read the descriptor for overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Load the word at +$20 into word Y.
04:CC5F   8  16   BNE $04:CC64      ; A nonzero pointer continues into the common overlap routine.
04:CC61   8  16   PLY
04:CC62   8  16   CLC               ; A null pointer returns carry clear.
04:CC63   8  16   RTL
```

### 04:CD6A

Initial shared response for a positive contact amount.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26           ; Read the amount from +$26, initialized to three.
04:CD70   8  16   BEQ $04:CD65
04:CD72   8  16   BMI $04:CD65      ; A zero or negative amount bypasses these writes.
04:CD74   8  16   INC $0A08
04:CD77   8  16   INC $0A62
04:CD7A   8  16   LDA $26
04:CD7C   8  16   STA $0000         ; Set up the unsigned amount before later adjustments.
04:CD7F   8  16   STZ $0001
```

### 02:D636

Apply the tighter display window.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Accept camera-relative X from -32 through 287.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept camera-relative Y from -32 through 255.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the display byte on a miss.
02:D65A   8   8   RTL
```

### 02:D65B

Mark the slot for display and dispatch by list offset.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +$0E to $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; Use the byte initialized to six by the projectile.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Offset six selects the word at $02:D672.
```

### 02:DB3F

Phase six shared response dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:DB3F   8   8   LDA $33
02:DB41   8   8   AND #$07          ; Use the low three bits, subtract one and double. A zero subcode would wrap to offset $FE.
02:DB43   8   8   DEC A
02:DB44   8   8   ASL A
02:DB45   8   8   TAX
02:DB46   8   8   LDA $33
02:DB48   8   8   AND #$18          ; Convert bits 3 and 4 to a second even offset in scratch.
02:DB4A   8   8   LSR A
02:DB4B   8   8   LSR A
02:DB4C   8   8   STA $0000
02:DB4F   8   8   PHP
02:DB50   8   8   JSR ($DB6C,X)     ; Call through the response table in bank $02.
02:DB53   8   8   BCS $02:DB58      ; Carry set requests a display test before the lifetime check.
02:DB55   8   8   PLP
```

### 02:DB56

Skip the display test.

```asm
; Source    M   X   Instruction       Interpretation
02:DB56   8   8   BRA $02:DB5D      ; Proceed directly to the lifetime check.
```

### 02:DB58

Restore status for the display path.

```asm
; Source    M   X   Instruction       Interpretation
02:DB58   8   8   PLP               ; Recover the saved byte widths.
```

### 02:DB59

Conditional display and lifetime check.

```asm
; Source    M   X   Instruction       Interpretation
02:DB59   8   8   JSL $02D636       ; Only the carry-set path enters here.
02:DB5D   8   8   JSL $02D58A       ; Both paths check the outer bounds.
02:DB61   8   8   BCC $02:DB6B      ; Carry clear retains the record.
02:DB63   8   8   LDA #$04
02:DB65   8   8   STA $01           ; On failure schedule phase four.
02:DB67   8   8   LDA #$40
02:DB69   8   8   TRB $33           ; Also clear bit 6 of the response byte.
02:DB6B   8   8   RTL
```

### 02:DDF6

Phase ten enters a shared response path.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Clear $7F:CFE0.
02:DDFC   8   8   BRA $02:DE04      ; Join the common path at $02:DE04.
```

### 02:DE04

First phase-ten gates.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7
02:DE07   8   8   LDA $0A0B         ; Check the global mode after the shared helper.
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Mode $10 takes a separate branch.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Mode four also takes a separate branch.
02:DE12   8   8   BIT $27
02:DE14   8   8   BVS $02:DE1C      ; Bit 6 of +$27 selects another response.
02:DE16   8   8   DEC $30           ; The default path decrements +$30 and tests the sign.
02:DE18   8   8   BMI $02:DE2F
02:DE1A   8   8   BRA $02:DE88
```

## Sources

- `XSharp.Enemies.X3/Enemies/Functional/EarthCommander.cs`
- `XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs`
- `docs/parity/native-code/x3/x3-actor-earth-commander.md`
- `docs/parity/native-code/x3/x3-gravity-beetle.md`
- `docs/enemies/projectile-review.md`

## Open questions

- The current LaunchPair and EarthCommanderArc code already model independent pair requests and distinct timers. The older single-projectile observation in projectile-review.md is stale. The reviewed C# expression body.Origin + body.Velocity has no explicit comparison-carry term, and uses direction in place of the complete attribute cache. Runtime effects of either difference have not been measured.
- The local phases and two substates were traced statically. The external triggers for phases six, eight and ten, individual common response targets, final damage adjustments, parent slot reuse and actual frame ordering were not verified in play. The cross-bank data reads assume the normal $06 DBR.
