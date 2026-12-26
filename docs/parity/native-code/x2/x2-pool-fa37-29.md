# X2 — Aclanda body volleys and head shots in the $FA37 pool

The X2 USA $80:FA37 scheduler reaches $29:CA69 through local ID $29. This pool has no event family. Six allocation sites in the separate type 3 ID $5B controller produce narrow, wide or ballistic shots. Eight eligible $5B records occur in stages $02 (index 101), $07 (8, 101, 108, 120) and $09 (13, 22, 92). Only $09 index 13 has parameter $40. All eight have low nibble zero and enter the body path. The body creates role 2 separately. Body projectiles consult linked health only during charge. After launch the two widths differ both in movement count and the time at which contact begins. Absent earlier culling or another removal, final flight requests submission on visits 1 through 42, gates visits 43 through 58 by counter parity and releases on visit 59 after motion and contact. Head shots inherit initial velocity and apply gravity immediately without that countdown.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile direct page | +$00 | 1 | Activity byte. The allocator tests it together with the routine as a word. Producers increment it only on success. | `80:D162`, `00:DB21`, `29:AFA4`, `29:B06E`, `29:B250`, `29:B2A7`, `00:DB69` |
| Projectile direct page | +$01 | 1 | Even routine offset. Subtypes 0, 2 and 4 have four, five and two state words respectively. | `29:CA74`, `29:CB5B`, `29:CC70`, `29:CA89`, `29:CB72`, `29:CC81` |
| Projectile direct page | +$04 | 6 | X then Y, each a fraction followed by the integer word. Producers initialize the integer portions. Regular dispatch snapshots the words. | `29:AFC4`, `29:AFCD`, `29:B27E`, `29:B287`, `80:D1AC`, `80:D1B0` |
| Projectile direct page | +$0A | 1 | Pool-local ID $29. All six producers publish this same byte. | `29:AFA9`, `29:AFF8`, `29:B073`, `29:B0BE`, `29:B255`, `29:B2AC`, `80:D1BA` |
| Projectile direct page | +$0B | 1 | Kind is an unscaled byte offset. Body writes 0 or 2. Both head branches write 4. | `29:AFAC`, `29:AFFB`, `29:B078`, `29:B0C3`, `29:B25A`, `29:B2B1`, `29:CA69` |
| Projectile direct page | +$0E | 1 | Previous submission flag in bit 7. Cleared before dispatch and used by the restricted pass. | `80:D18F`, `80:D1B8` |
| Projectile direct page | +$0F | 1 | Sequence marker tested by sign before the current advance. The wide shot needs two distinct transition tests. | `29:CAFE`, `29:CBE7`, `29:CC0F` |
| Projectile direct page | +$10 | 2 | Low byte $3B. The merged flags in the high byte supply bit 14 to BIT when M16, selecting the horizontal velocity sign. | `29:CA99`, `29:CA9D`, `29:CAB0`, `29:CB99`, `29:CC91` |
| Projectile direct page | +$1A | 4 | Two signed 8.8 velocities. Horizontal is added to X, positive vertical is subtracted from Y. The head supplies both before dispatch. | `29:CAB7`, `29:CAB9`, `29:B274`, `29:B277`, `29:B2F6`, `29:B2FC`, `29:CCBC` |
| Projectile direct page | +$1E | 1 | Gravity magnitude $40 subtracted from upward speed per ballistic integration. | `29:CCB0`, `29:CCBC` |
| Projectile direct page | +$20 | 2 | Collision descriptor offsets $E181, $E185 and $E189 in normal DBR $06, established at $00:8038. Four-byte records have zero center offsets and extent pairs (3,1), (16,16), (1,1). | `29:CABE`, `29:CBA7`, `29:CCAA` |
| Projectile direct page | +$22 | 4 | Prior integer X and Y written before normal logic only. | `80:D1AE`, `80:D1B2` |
| Projectile direct page | +$26 | 3 | Contact values at +$26, +$27, +$28 are 3,3,0 for body shots and 2,2,3 for head shots. | `29:CAA5`, `29:CAA7`, `29:CAA9`, `29:CB8E`, `29:CB90`, `29:CB92`, `29:CC9D`, `29:CC9F`, `29:CCA3` |
| Projectile direct page | +$37 | 1 | Body countdown. Charge predecrements 30. Final flight postdecrements 42 through zero. The zero visit is already parity gated before underflow. | `29:CACE`, `29:CADD`, `29:CB1C`, `29:CB3C`, `29:CB54`, `29:CC1F`, `29:CC51`, `29:CC69` |
| Projectile direct page | +$38 | 2 | Raw body direct-page address. In charge, read linked +$27 masked by $7F with no generation check. Ballistic shots ignore the link. | `29:AFD1`, `29:B020`, `29:B09D`, `29:B0E8`, `29:CAD2`, `29:CAD4`, `29:CBBB`, `29:CBBD` |
| Projectile direct page | +$3A | 1 | Sixteen negative-timer visits remain when primed. Zero after decrement releases immediately. | `29:CB20`, `29:CB42`, `29:CC23`, `29:CC57` |
| Actor direct page | +$02 | 2 | Action then substate, each an even byte offset. The head reads action 6 from the body through its saved link. | `29:AEFA`, `29:AF72`, `29:AF77`, `29:B02A`, `29:B1E1`, `29:B1F5` |
| Body direct page | +$33 | 1 | Body cooldown, pair spacing and recovery. Allocation failure does not undo its new value. | `29:AF37`, `29:AF9C`, `29:AFDB`, `29:AFEB`, `29:B066`, `29:B0A7`, `29:B0B1`, `29:B0F2` |
| Body direct page | +$35 | 1 | Body status used in the action override and command wait. Distinct from the head's word at the same offset. | `29:AEB5`, `29:AF3F`, `29:B103` |
| Head direct page | +$35 | 2 | Direct-page address of the spawning body, written by the body into the head actor. | `29:AEF1`, `29:B1DF` |
| Low WRAM | $09CC | 1 | Global low counter bit controls submission during the late flashes only. | `29:CB4A`, `29:CC5F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA89` | `65 FB` | `80` | `80:FB65` | `80:D1BE` | $FA37 + 2 * $29 in program bank $80. |
| `80:FB66` | `69 CA 29` | encoded | `29:CA69` | `80:FB65` | Long target of the projectile bridge. |
| `29:CA6E` | `74 CA` | `29` | `29:CA74` | `29:CA6B` | Offset 0. Narrow body. |
| `29:CA70` | `5B CB` | `29` | `29:CB5B` | `29:CA6B` | Offset 2. Wide body. |
| `29:CA72` | `70 CC` | `29` | `29:CC70` | `29:CA6B` | Offset 4. Head. |
| `29:CA7F` | `87 CA` | `29` | `29:CA87` | `29:CA76` | Offset 0. Initialize narrow. |
| `29:CA81` | `D0 CA` | `29` | `29:CAD0` | `29:CA76` | Offset 2. Charge. |
| `29:CA83` | `FE CA` | `29` | `29:CAFE` | `29:CA76` | Offset 4. Wait for launch. |
| `29:CA85` | `2A CB` | `29` | `29:CB2A` | `29:CA76` | Offset 6. Timed flight. |
| `29:CB66` | `70 CB` | `29` | `29:CB70` | `29:CB5D` | Offset 0. Initialize wide. |
| `29:CB68` | `B9 CB` | `29` | `29:CBB9` | `29:CB5D` | Offset 2. Charge. |
| `29:CB6A` | `E7 CB` | `29` | `29:CBE7` | `29:CB5D` | Offset 4. Wait for launch. |
| `29:CB6C` | `0F CC` | `29` | `29:CC0F` | `29:CB5D` | Offset 6. Moving expansion. |
| `29:CB6E` | `3F CC` | `29` | `29:CC3F` | `29:CB5D` | Offset 8. Timed flight. |
| `29:CC7B` | `7F CC` | `29` | `29:CC7F` | `29:CC72` | Offset 0. Initialize ballistic. |
| `29:CC7D` | `BC CC` | `29` | `29:CCBC` | `29:CC72` | Offset 2. Integrate. |
| `80:FC44` | `21 FE` | `80` | `80:FE21` | `80:D225` | Actor table $FB8E + 2 * $5B. |
| `80:FE22` | `7B AE 29` | encoded | `29:AE7B` | `80:FE21` | Actor bridge target, independent of projectile ID. |
| `29:AE84` | `88 AE` | `29` | `29:AE88` | `29:AE80` | Offset 0. Body. |
| `29:AE86` | `51 B1` | `29` | `29:B151` | `29:AE80` | Offset 2. Head. |
| `29:AE8D` | `93 AE` | `29` | `29:AE93` | `29:AE8A` | Offset 0. Body setup. |
| `29:AE8F` | `F6 AE` | `29` | `29:AEF6` | `29:AE8A` | Offset 2. Body active. |
| `29:AE91` | `10 B1` | `29` | `29:B110` | `29:AE8A` | Offset 4. Body exit path. |
| `29:AF29` | `31 AF` | `29` | `29:AF31` | `29:AEFC` | Offset 0. Cooldown and choose. |
| `29:AF2B` | `77 AF` | `29` | `29:AF77` | `29:AEFC` | Offset 2. Narrow pair. |
| `29:AF2D` | `2A B0` | `29` | `29:B02A` | `29:AEFC` | Offset 4. Wide pair. |
| `29:AF2F` | `03 B1` | `29` | `29:B103` | `29:AEFC` | Offset 6. Signal the head. |
| `29:AF7C` | `82 AF` | `29` | `29:AF82` | `29:AF79` | Offset 0. Prepare. |
| `29:AF7E` | `8C AF` | `29` | `29:AF8C` | `29:AF79` | Offset 2. First marker. |
| `29:AF80` | `DB AF` | `29` | `29:AFDB` | `29:AF79` | Offset 4. Delayed second attempt. |
| `29:B02F` | `39 B0` | `29` | `29:B039` | `29:B02C` | Offset 0. Setup. |
| `29:B031` | `43 B0` | `29` | `29:B043` | `29:B02C` | Offset 2. Preparation marker. |
| `29:B033` | `56 B0` | `29` | `29:B056` | `29:B02C` | Offset 4. First attempt. |
| `29:B035` | `A7 B0` | `29` | `29:B0A7` | `29:B02C` | Offset 6. Second attempt. |
| `29:B037` | `F2 B0` | `29` | `29:B0F2` | `29:B02C` | Offset 8. Recovery. |
| `29:B156` | `5C B1` | `29` | `29:B15C` | `29:B153` | Offset 0. Head setup. |
| `29:B158` | `8F B1` | `29` | `29:B18F` | `29:B153` | Offset 2. Head active. |
| `29:B15A` | `2E B3` | `29` | `29:B32E` | `29:B153` | Offset 4. Head exit path. |
| `29:B1D9` | `DD B1` | `29` | `29:B1DD` | `29:B195` | Offset 0. Read linked command. |
| `29:B1DB` | `F5 B1` | `29` | `29:B1F5` | `29:B195` | Offset 2. Attack. |
| `29:B1FA` | `04 B2` | `29` | `29:B204` | `29:B1F7` | Offset 0. Prepare. |
| `29:B1FC` | `0E B2` | `29` | `29:B20E` | `29:B1F7` | Offset 2. Range choice. |
| `29:B1FE` | `46 B2` | `29` | `29:B246` | `29:B1F7` | Offset 4. Close shot. |
| `29:B200` | `9D B2` | `29` | `29:B29D` | `29:B1F7` | Offset 6. Aimed shot. |
| `29:B202` | `18 B3` | `29` | `29:B318` | `29:B1F7` | Offset 8. Recovery. |
| `29:AF9F` | `1C DB 00` | encoded | `00:DB1C` | `29:AF9E` | Request one $FA37 pool record. |
| `29:AFEE` | `1C DB 00` | encoded | `00:DB1C` | `29:AFED` | Request one $FA37 pool record. |
| `29:B069` | `1C DB 00` | encoded | `00:DB1C` | `29:B068` | Request one $FA37 pool record. |
| `29:B0B4` | `1C DB 00` | encoded | `00:DB1C` | `29:B0B3` | Request one $FA37 pool record. |
| `29:B24B` | `1C DB 00` | encoded | `00:DB1C` | `29:B24A` | Request one $FA37 pool record. |
| `29:B2A2` | `1C DB 00` | encoded | `00:DB1C` | `29:B2A1` | Request one $FA37 pool record. |
| `29:AECD` | `E5 DA 00` | encoded | `00:DAE5` | `29:AECC` | Request a separate actor for the head. |
| `29:B2EF` | `C1 81 04` | encoded | `04:81C1` | `29:B2EE` | Aim from source toward player using scratch words. |
| `29:CAC9` | `90 C6 08` | encoded | `08:C690` | `29:CAC8` | Start the selected sequence. |
| `29:CAF0` | `73 C6 08` | encoded | `08:C673` | `29:CAEF` | Advance before the visibility decision. |
| `29:CAEC` | `AF D9 00` | encoded | `00:D9AF` | `29:CAEB` | Integrate both velocities. |
| `29:CB2F` | `52 D7 08` | encoded | `08:D752` | `29:CB2E` | Test contact after movement. |
| `29:CB37` | `13 D8 00` | encoded | `00:D813` | `29:CB36` | Carry set requests removal. |
| `29:CB51` | `59 D8 00` | encoded | `00:D859` | `29:CB50` | Request submission within the narrower visibility window. |
| `29:CB58` | `67 DB 00` | encoded | `00:DB67` | `29:CB57` | Tail release returns through the projectile bridge. |
| `29:CCBD` | `8D D9 00` | encoded | `00:D98D` | `29:CCBC` | Apply gravity before motion. |
| `29:AF3A` | `25 F6 08` | encoded | `08:F625` | `29:AF39` | Facing-side test returns the decision in carry. |
| `29:AF65` | `42 CB 08` | encoded | `08:CB42` | `29:AF64` | Update the generator state before masking its low nibble. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Ordinary pass over eight $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD               ; D selects the current record. Each pass starts the record with byte registers.
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; Nonzero activity enters the snapshot path.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A mode change rejoins the alternate loop before incrementing D.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518        ; First excluded base is $1518.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; A positive active byte bypasses logic.
80:D18A   8   8   JSR $D1B4         ; A negative one still runs the dispatcher without a position snapshot.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Restricted submission and common mode test.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197
80:D193   8   8   JSL $00D859       ; Only a previously marked record requests submission here.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Resume regular iteration if the mode cleared.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Snapshot and dispatch by pool-local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save previous integer X and Y to +$22 and +$24.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20          ; Restricted entry arrives with M8. Both paths continue at M8/X8.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear bit 7 of +$0E before running logic.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; $29 doubled selects byte offset $52 in the bank $80 word table.
```

### 80:FB65

Bridge from the scheduler's short call.

```asm
; Source    M   X   Instruction       Interpretation
80:FB65   8   8   JSL $29CA69       ; Long call into bank $29 with D still on this projectile.
80:FB69   8   8   RTS               ; Return to the scheduler after RTL.
```

### 29:CA69

Projectile kind is an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
29:CA69   8   8   LDX $0B           ; Read +$0B directly. No doubling or range check.
29:CA6B   8   8   JMP ($CA6E,X)     ; Program bank $29 supplies all three word targets.
```

### 29:CA74

Narrow body shot states.

```asm
; Source    M   X   Instruction       Interpretation
29:CA74   8   8   LDX $01
29:CA76   8   8   JMP ($CA7F,X)     ; Four words at $CA7F.
```

### 29:CA79

Missing body health during narrow charge.

```asm
; Source    M   X   Instruction       Interpretation
29:CA79   8  16   SEP #$10          ; Restore X8 before tail release.
29:CA7B   8   8   JML $00DB67
```

### 29:CA87

Initialize the narrow shot and fall into charge.

```asm
; Source    M   X   Instruction       Interpretation
29:CA87   8   8   LDA #$02
29:CA89   8   8   STA $01           ; Advance to routine 2.
29:CA8B   8   8   LDA $7F823B
29:CA8F   8   8   STA $18
29:CA91   8   8   LDA $11
29:CA93   8   8   AND #$C0
29:CA95   8   8   ORA $7F833B       ; Merge cached flags with inherited top bits.
29:CA99   8   8   STA $11
29:CA9B   8   8   LDA #$3B
29:CA9D   8   8   STA $10
29:CA9F   8   8   LDA #$02
29:CAA1   8   8   STA $12
29:CAA3   8   8   LDA #$03
29:CAA5   8   8   STA $26
29:CAA7   8   8   STA $27
29:CAA9   8   8   STZ $28
29:CAAB   8   8   REP #$20
29:CAAD  16   8   LDA #$FB80
29:CAB0  16   8   BIT $10           ; With M16 the V bit reads bit 6 of +$11.
29:CAB2  16   8   BVC $29:CAB7
29:CAB4  16   8   LDA #$0480
29:CAB7  16   8   STA $1A           ; Store signed 8.8 speed of minus or plus 4.5.
29:CAB9  16   8   STZ $1C
29:CABB  16   8   LDA #$E181
29:CABE  16   8   STA $20           ; Install the $06:E181 collision record under the normal data bank.
29:CAC0  16   8   SEP #$20
29:CAC2   8   8   LDA #$98
29:CAC4   8   8   STA $16
29:CAC6   8   8   LDA #$02
29:CAC8   8   8   JSL $08C690
29:CACC   8   8   LDA #$1E
29:CACE   8   8   STA $37           ; Load 30 before the same update's decrement.
```

### 29:CAD0

Narrow charge, first displacement and parity.

```asm
; Source    M   X   Instruction       Interpretation
29:CAD0   8   8   REP #$10
29:CAD2   8  16   LDX $38           ; Load the body slot as a 16-bit absolute index.
29:CAD4   8  16   LDA $0027,X
29:CAD7   8  16   AND #$7F
29:CAD9   8  16   BEQ $29:CA79      ; Only low seven health bits matter. No activity or ID test.
29:CADB   8  16   SEP #$10
29:CADD   8   8   DEC $37           ; The first visit leaves 29.
29:CADF   8   8   BNE $29:CAEF
29:CAE1   8   8   LDA #$04
29:CAE3   8   8   STA $01
29:CAE5   8   8   LDA #$03
29:CAE7   8   8   JSL $08C690       ; Zero selects sequence 3 and routine 4.
29:CAEB   8   8   JSL $00D9AF       ; Move once before advancing the sequence.
29:CAEF   8   8   JSL $08C673
29:CAF3   8   8   LDA $37
29:CAF5   8   8   AND #$01
29:CAF7   8   8   BEQ $29:CAFD      ; Even values including zero skip submission.
29:CAF9   8   8   JML $00D859
```

### 29:CAFD

Even charge return.

```asm
; Source    M   X   Instruction       Interpretation
29:CAFD   8   8   RTL               ; Return through the long bridge.
```

### 29:CAFE

Narrow launch marker.

```asm
; Source    M   X   Instruction       Interpretation
29:CAFE   8   8   BIT $0F           ; Test the sign before sequence advance.
29:CB00   8   8   BPL $29:CB22
29:CB02   8   8   LDA #$06
29:CB04   8   8   STA $01
29:CB06   8   8   LDA #$04
29:CB08   8   8   JSL $08C690
29:CB0C   8   8   LDA #$2E
29:CB0E   8   8   JSL $00851E       ; Issue control request $2E on the transition.
29:CB12   8   8   JSL $00D9AF       ; Move twice on the marker. Contact starts on the next routine.
29:CB16   8   8   JSL $00D9AF
29:CB1A   8   8   LDA #$2A
29:CB1C   8   8   STA $37           ; Prime 42 and 16.
29:CB1E   8   8   LDA #$10
29:CB20   8   8   STA $3A
29:CB22   8   8   JSL $08C673       ; Both outcomes advance and request submission.
29:CB26   8   8   JML $00D859
```

### 29:CB2A

Narrow final flight.

```asm
; Source    M   X   Instruction       Interpretation
29:CB2A   8   8   JSL $00D9AF       ; Integrate before contact, advance and bounds test.
29:CB2E   8   8   JSL $08D752
29:CB32   8   8   JSL $08C673
29:CB36   8   8   JSL $00D813
29:CB3A   8   8   BCS $29:CB57      ; An outside result releases immediately.
29:CB3C   8   8   LDA $37
29:CB3E   8   8   BPL $29:CB46
29:CB40   8   8   STZ $37           ; A negative timer becomes zero before decrementing the flash count.
29:CB42   8   8   DEC $3A
29:CB44   8   8   BEQ $29:CB57      ; The sixteenth negative visit releases before submission.
29:CB46   8   8   LDA $37
29:CB48   8   8   BNE $29:CB50
29:CB4A   8   8   LDA $09CC
29:CB4D   8   8   LSR A
29:CB4E   8   8   BCC $29:CB54      ; At zero only odd $09CC requests submission.
29:CB50   8   8   JSL $00D859
29:CB54   8   8   DEC $37           ; Zero wraps to $FF even on a skipped submission.
29:CB56   8   8   RTL
```

### 29:CB57

End narrow flight.

```asm
; Source    M   X   Instruction       Interpretation
29:CB57   8   8   JML $00DB67       ; Tail release on bounds or timeout.
```

### 29:CB5B

Wide body shot states.

```asm
; Source    M   X   Instruction       Interpretation
29:CB5B   8   8   LDX $01
29:CB5D   8   8   JMP ($CB66,X)     ; Five words include a separate moving expansion state.
```

### 29:CB60

Missing body health during wide charge.

```asm
; Source    M   X   Instruction       Interpretation
29:CB60   8  16   SEP #$10          ; Restore X8 before tail release.
29:CB62   8   8   JML $00DB67
```

### 29:CB70

Initialize the wide shot.

```asm
; Source    M   X   Instruction       Interpretation
29:CB70   8   8   LDA #$02
29:CB72   8   8   STA $01
29:CB74   8   8   LDA $7F823B
29:CB78   8   8   STA $18
29:CB7A   8   8   LDA $11
29:CB7C   8   8   AND #$C0
29:CB7E   8   8   ORA $7F833B       ; Merge cache flags after keeping bits 7 and 6.
29:CB82   8   8   STA $11
29:CB84   8   8   LDA #$3B
29:CB86   8   8   STA $10
29:CB88   8   8   LDA #$02
29:CB8A   8   8   STA $12
29:CB8C   8   8   LDA #$03
29:CB8E   8   8   STA $26
29:CB90   8   8   STA $27
29:CB92   8   8   STZ $28
29:CB94   8   8   REP #$20
29:CB96  16   8   LDA #$FB80
29:CB99  16   8   BIT $10
29:CB9B  16   8   BVC $29:CBA0
29:CB9D  16   8   LDA #$0480
29:CBA0  16   8   STA $1A           ; Signed horizontal speed has the same magnitude as narrow.
29:CBA2  16   8   STZ $1C
29:CBA4  16   8   LDA #$E185
29:CBA7  16   8   STA $20           ; The wider collision record is already assigned at setup.
29:CBA9  16   8   SEP #$20
29:CBAB   8   8   LDA #$98
29:CBAD   8   8   STA $16
29:CBAF   8   8   LDA #$07
29:CBB1   8   8   JSL $08C690       ; Select sequence 7 before falling into charge.
29:CBB5   8   8   LDA #$1E
29:CBB7   8   8   STA $37
```

### 29:CBB9

Wide charge.

```asm
; Source    M   X   Instruction       Interpretation
29:CBB9   8   8   REP #$10
29:CBBB   8  16   LDX $38
29:CBBD   8  16   LDA $0027,X
29:CBC0   8  16   AND #$7F
29:CBC2   8  16   BEQ $29:CB60      ; Release immediately if the linked health test fails.
29:CBC4   8  16   SEP #$10
29:CBC6   8   8   DEC $37           ; Consume one of 30 updates, including setup.
29:CBC8   8   8   BNE $29:CBD8
29:CBCA   8   8   LDA #$04
29:CBCC   8   8   STA $01
29:CBCE   8   8   LDA #$08
29:CBD0   8   8   JSL $08C690       ; Select sequence 8 at zero. Move once on this visit.
29:CBD4   8   8   JSL $00D9AF
29:CBD8   8   8   JSL $08C673
29:CBDC   8   8   LDA $37
29:CBDE   8   8   AND #$01
29:CBE0   8   8   BEQ $29:CBE6      ; Suppress even submissions after advance.
29:CBE2   8   8   JML $00D859
```

### 29:CBE6

Even wide charge return.

```asm
; Source    M   X   Instruction       Interpretation
29:CBE6   8   8   RTL               ; Return without requesting submission.
```

### 29:CBE7

First wide marker.

```asm
; Source    M   X   Instruction       Interpretation
29:CBE7   8   8   BIT $0F
29:CBE9   8   8   BPL $29:CC07      ; Without the marker only advance and request submission.
29:CBEB   8   8   LDA #$06
29:CBED   8   8   STA $01
29:CBEF   8   8   LDA #$09
29:CBF1   8   8   JSL $08C690       ; Enter routine 6 with sequence 9.
29:CBF5   8   8   LDA #$2E
29:CBF7   8   8   JSL $00851E
29:CBFB   8   8   JSL $00D9AF       ; Execute three individual displacements before advance.
29:CBFF   8   8   JSL $00D9AF
29:CC03   8   8   JSL $00D9AF
29:CC07   8   8   JSL $08C673
29:CC0B   8   8   JML $00D859
```

### 29:CC0F

Moving wide expansion until a second marker.

```asm
; Source    M   X   Instruction       Interpretation
29:CC0F   8   8   BIT $0F
29:CC11   8   8   BPL $29:CC25      ; Motion and contact run even before the next marker.
29:CC13   8   8   LDA #$08
29:CC15   8   8   STA $01
29:CC17   8   8   LDA #$0A
29:CC19   8   8   JSL $08C690       ; Sequence $0A accompanies the change to routine 8.
29:CC1D   8   8   LDA #$2A
29:CC1F   8   8   STA $37
29:CC21   8   8   LDA #$10
29:CC23   8   8   STA $3A           ; Prime timers but leave them unchanged during this visit.
29:CC25   8   8   JSL $00D9AF
29:CC29   8   8   JSL $08D752       ; Contact after motion. Release on the later bounds test.
29:CC2D   8   8   JSL $08C673
29:CC31   8   8   JSL $00D813
29:CC35   8   8   BCS $29:CC3B
29:CC37   8   8   JML $00D859
```

### 29:CC3B

End wide expansion outside bounds.

```asm
; Source    M   X   Instruction       Interpretation
29:CC3B   8   8   JML $00DB67       ; Release without entering timed flight again.
```

### 29:CC3F

Wide final flight.

```asm
; Source    M   X   Instruction       Interpretation
29:CC3F   8   8   JSL $00D9AF
29:CC43   8   8   JSL $08D752       ; Motion precedes contact on every visit.
29:CC47   8   8   JSL $08C673
29:CC4B   8   8   JSL $00D813
29:CC4F   8   8   BCS $29:CC6C      ; Cull before touching either counter.
29:CC51   8   8   LDA $37
29:CC53   8   8   BPL $29:CC5B
29:CC55   8   8   STZ $37
29:CC57   8   8   DEC $3A           ; Only a negative timer spends a flash unit.
29:CC59   8   8   BEQ $29:CC6C
29:CC5B   8   8   LDA $37
29:CC5D   8   8   BNE $29:CC65
29:CC5F   8   8   LDA $09CC
29:CC62   8   8   LSR A
29:CC63   8   8   BCC $29:CC69      ; Suppress even global ticks when the timer reads zero.
29:CC65   8   8   JSL $00D859
29:CC69   8   8   DEC $37           ; Wrap zero to $FF to repeat the negative test.
29:CC6B   8   8   RTL
```

### 29:CC6C

End wide flight.

```asm
; Source    M   X   Instruction       Interpretation
29:CC6C   8   8   JML $00DB67       ; Both expiration and culling release here.
```

### 29:CC70

Head projectile states.

```asm
; Source    M   X   Instruction       Interpretation
29:CC70   8   8   LDX $01
29:CC72   8   8   JMP ($CC7B,X)     ; Only offsets 0 and 2 have evidenced table entries.
```

### 29:CC7F

Initialize a head shot using inherited velocities.

```asm
; Source    M   X   Instruction       Interpretation
29:CC7F   8   8   LDA #$02
29:CC81   8   8   STA $01           ; Proceed directly to routine 2.
29:CC83   8   8   LDA $7F823B
29:CC87   8   8   STA $18
29:CC89   8   8   LDA $11
29:CC8B   8   8   AND #$C0
29:CC8D   8   8   ORA $7F833B
29:CC91   8   8   STA $11
29:CC93   8   8   LDA #$3B
29:CC95   8   8   STA $10
29:CC97   8   8   LDA #$02
29:CC99   8   8   STA $12
29:CC9B   8   8   LDA #$02
29:CC9D   8   8   STA $26           ; Use values 2, 2 and 3 for the contact fields.
29:CC9F   8   8   STA $27
29:CCA1   8   8   LDA #$03
29:CCA3   8   8   STA $28
29:CCA5   8   8   REP #$20
29:CCA7  16   8   LDA #$E189
29:CCAA  16   8   STA $20           ; Select the smallest of the three collision records.
29:CCAC  16   8   SEP #$20
29:CCAE   8   8   LDA #$40
29:CCB0   8   8   STA $1E           ; Set gravity to $40, one quarter in 8.8 units.
29:CCB2   8   8   LDA #$98
29:CCB4   8   8   STA $16
29:CCB6   8   8   LDA #$10
29:CCB8   8   8   JSL $08C690       ; Sequence $10 precedes immediate motion.
```

### 29:CCBC

Ballistic motion, contact and clipping.

```asm
; Source    M   X   Instruction       Interpretation
29:CCBC   8   8   JSL $00D98D       ; Subtract gravity from upward velocity before integrating.
29:CCC0   8   8   JSL $08D752       ; No body health or timer test precedes contact.
29:CCC4   8   8   JSL $08C673
29:CCC8   8   8   JSL $00D813
29:CCCC   8   8   BCS $29:CCD2      ; Bounds failure goes to release.
29:CCCE   8   8   JML $00D859
```

### 29:CCD2

Head shot release.

```asm
; Source    M   X   Instruction       Interpretation
29:CCD2   8   8   JML $00DB67       ; Clear the active record via a long tail call.
```

### 80:D221

Separate actor dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Type 3 ID $5B doubles to offset $B6 in $FB8E.
```

### 80:FE21

Actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE21   8   8   JSL $29AE7B       ; Enter the paired body and head controller in bank $29.
80:FE25   8   8   RTS
```

### 29:AE7B

Parent role selector.

```asm
; Source    M   X   Instruction       Interpretation
29:AE7B   8   8   LDA $0B
29:AE7D   8   8   AND #$0F          ; Keep the parameter low nibble as a byte offset.
29:AE7F   8   8   TAX
29:AE80   8   8   JSR ($AE84,X)     ; 0 selects body. The separately allocated head uses 2.
29:AE83   8   8   RTL
```

### 29:AE88

Body routine switch.

```asm
; Source    M   X   Instruction       Interpretation
29:AE88   8   8   LDX $01
29:AE8A   8   8   JMP ($AE8D,X)     ; Table begins after this jump.
```

### 29:AE93

Body setup requests a separate actor.

```asm
; Source    M   X   Instruction       Interpretation
29:AE93   8   8   JSL $00DA22       ; Shared setup selects routine 2.
29:AE97   8   8   LDA $0B
29:AE99   8   8   AND #$F0
29:AE9B   8   8   ORA $11
29:AE9D   8   8   STA $11           ; Merge the high parameter nibble into flags.
29:AE9F   8   8   AND #$0E
29:AEA1   8   8   STA $34
29:AEA3   8   8   LDA #$30
29:AEA5   8   8   STA $27           ; Write body health $30.
29:AEA7   8   8   LDA #$04
29:AEA9   8   8   STA $26
29:AEAB   8   8   LDA #$03
29:AEAD   8   8   STA $28
29:AEAF   8   8   LDA #$04
29:AEB1   8   8   STA $12
29:AEB3   8   8   STZ $2F
29:AEB5   8   8   STZ $35           ; Clear the head-related status byte.
29:AEB7   8   8   REP #$20
29:AEB9  16   8   LDA #$DA6A
29:AEBC  16   8   STA $20
29:AEBE  16   8   SEP #$20
29:AEC0   8   8   LDA #$00
29:AEC2   8   8   JSL $08C690
29:AEC6   8   8   LDA #$1E
29:AEC8   8   8   STA $33
29:AECA   8   8   STZ $03
29:AECC   8   8   JSL $00DAE5       ; Actor allocator returns M8/X16 on both exits.
```

### 29:AED0

Publish a linked head when allocation succeeds.

```asm
; Source    M   X   Instruction       Interpretation
29:AED0   8  16   BNE $29:AEF6      ; Failure skips all head writes and continues body logic.
29:AED2   8  16   INC $0000,X
29:AED5   8  16   LDA #$5B
29:AED7   8  16   STA $000A,X       ; Head remains actor ID $5B.
29:AEDA   8  16   LDA #$02
29:AEDC   8  16   STA $000B,X       ; Low nibble 2 dispatches the head.
29:AEDF   8  16   LDA $11
29:AEE1   8  16   STA $0011,X
29:AEE4   8  16   REP #$20
29:AEE6  16  16   LDA $05
29:AEE8  16  16   STA $0005,X
29:AEEB  16  16   LDA $08
29:AEED  16  16   STA $0008,X
29:AEF0  16  16   TDC
29:AEF1  16  16   STA $0035,X       ; Save D in head +$35.
29:AEF4  16  16   SEP #$20
```

### 29:AEF6

Recurring body attack selection.

```asm
; Source    M   X   Instruction       Interpretation
29:AEF6   8   8   LDA $34
29:AEF8   8   8   TSB $11
29:AEFA   8   8   LDX $02           ; Recurring entry uses X8. Setup falls through with X16 and +$03 cleared, so the initial high byte is zero.
29:AEFC   8   8   JSR ($AF29,X)     ; Index the body action table with +$02.
```

### 29:AF31

Cooldown and head status override.

```asm
; Source    M   X   Instruction       Interpretation
29:AF31   8   8   DEC $33
29:AF33   8   8   BNE $29:AF76
29:AF35   8   8   LDA #$1E
29:AF37   8   8   STA $33
29:AF39   8   8   JSL $08F625       ; Reload 30 before testing whether the player is on the facing side.
29:AF3D   8   8   BCC $29:AF76      ; Clear carry leaves this cooldown in place.
29:AF3F   8   8   LDA $35
29:AF41   8   8   BEQ $29:AF47      ; Zero allows the indexed choice. Nonzero forces action 4.
29:AF43   8   8   LDA #$04
29:AF45   8   8   BRA $29:AF72
```

### 29:AF47

Choose a body pair or a head command.

```asm
; Source    M   X   Instruction       Interpretation
29:AF47   8   8   REP #$20
29:AF49  16   8   STZ $0000
29:AF4C  16   8   LDA $05
29:AF4E  16   8   SEC
29:AF4F  16   8   SBC $09DD
29:AF52  16   8   BPL $29:AF58
29:AF54  16   8   EOR #$FFFF
29:AF57  16   8   INC A
29:AF58  16   8   CMP #$0096        ; Compare the magnitude of horizontal separation against 150.
29:AF5B  16   8   SEP #$20
29:AF5D   8   8   BPL $29:AF64
29:AF5F   8   8   LDA #$10
29:AF61   8   8   STA $0000         ; Near uses the second 16-byte row.
29:AF64   8   8   JSL $08CB42
29:AF68   8   8   AND #$0F          ; Mask the generator result to a nibble.
29:AF6A   8   8   CLC
29:AF6B   8   8   ADC $0000
29:AF6E   8   8   TAX
29:AF6F   8   8   LDA $DA72,X       ; With DBR $06, the first row has 3, 3, 10 selectors for actions 2, 4, 6. Near has 4, 5, 7.
29:AF72   8   8   STA $02           ; Publish action and clear its substate.
29:AF74   8   8   STZ $03
29:AF76   8   8   RTS
```

### 29:AF77

Narrow pair substate.

```asm
; Source    M   X   Instruction       Interpretation
29:AF77   8   8   LDX $03
29:AF79   8   8   JMP ($AF7C,X)     ; Dispatch by even +$03.
```

### 29:AF82

First narrow attempt.

```asm
; Source    M   X   Instruction       Interpretation
29:AF82   8   8   LDA #$02
29:AF84   8   8   STA $03
29:AF86   8   8   LDA #$01
29:AF88   8   8   JSL $08C690
29:AF8C   8   8   BIT $0F
29:AF8E   8   8   BPL $29:AFD6      ; A missing marker bypasses allocation.
29:AF90   8   8   LDA #$04
29:AF92   8   8   STA $03
29:AF94   8   8   LDA #$00
29:AF96   8   8   JSL $08C690
29:AF9A   8   8   LDA #$3C
29:AF9C   8   8   STA $33           ; Set the 60-update delay before requesting the first slot.
29:AF9E   8   8   JSL $00DB1C       ; Both returns leave X16.
```

### 29:AFA2

Publish first narrow shot or skip its writes.

```asm
; Source    M   X   Instruction       Interpretation
29:AFA2   8  16   BNE $29:AFD6      ; A full pool still leaves the delay running.
29:AFA4   8  16   INC $0000,X
29:AFA7   8  16   LDA #$29
29:AFA9   8  16   STA $000A,X
29:AFAC   8  16   STZ $000B,X       ; Subtype zero.
29:AFAF   8  16   LDA $11
29:AFB1   8  16   STA $0011,X
29:AFB4   8  16   REP #$20
29:AFB6  16  16   LDA #$FFEA
29:AFB9  16  16   BIT $10
29:AFBB  16  16   BVC $29:AFC1
29:AFBD  16  16   EOR #$FFFF
29:AFC0  16  16   INC A
29:AFC1  16  16   CLC
29:AFC2  16  16   ADC $05
29:AFC4  16  16   STA $0005,X       ; X offset is -22 with facing bit clear, +22 when set.
29:AFC7  16  16   LDA $08
29:AFC9  16  16   CLC
29:AFCA  16  16   ADC #$FFF4
29:AFCD  16  16   STA $0008,X       ; Y offset -12.
29:AFD0  16  16   TDC
29:AFD1  16  16   STA $0038,X       ; Body direct page becomes the link.
29:AFD4  16  16   SEP #$20
29:AFD6   8  16   JSL $08C673       ; The marker bypass can also arrive with X8. The shared advance preserves P.
29:AFDA   8  16   RTS
```

### 29:AFDB

Second narrow attempt.

```asm
; Source    M   X   Instruction       Interpretation
29:AFDB   8   8   DEC $33
29:AFDD   8   8   BNE $29:B025      ; Nonzero timer advances the sequence and returns.
29:AFDF   8   8   STZ $02           ; Leave the attack before trying to allocate.
29:AFE1   8   8   STZ $03
29:AFE3   8   8   LDA #$00
29:AFE5   8   8   JSL $08C690
29:AFE9   8   8   LDA #$1E
29:AFEB   8   8   STA $33
29:AFED   8   8   JSL $00DB1C       ; The cooldown is already 30.
```

### 29:AFF1

Publish second narrow shot.

```asm
; Source    M   X   Instruction       Interpretation
29:AFF1   8  16   BNE $29:B025      ; Failure returns through the common advance.
29:AFF3   8  16   INC $0000,X
29:AFF6   8  16   LDA #$29
29:AFF8   8  16   STA $000A,X
29:AFFB   8  16   STZ $000B,X       ; Same subtype zero.
29:AFFE   8  16   LDA $11
29:B000   8  16   STA $0011,X
29:B003   8  16   REP #$20
29:B005  16  16   LDA #$FFF6
29:B008  16  16   BIT $10
29:B00A  16  16   BVC $29:B010
29:B00C  16  16   EOR #$FFFF
29:B00F  16  16   INC A
29:B010  16  16   CLC
29:B011  16  16   ADC $05
29:B013  16  16   STA $0005,X       ; X offset is now -10 or +10.
29:B016  16  16   LDA $08
29:B018  16  16   CLC
29:B019  16  16   ADC #$FFF4
29:B01C  16  16   STA $0008,X
29:B01F  16  16   TDC
29:B020  16  16   STA $0038,X       ; Save D again after the same Y offset.
29:B023  16  16   SEP #$20
29:B025   8  16   JSL $08C673       ; The timer bypass can arrive with X8.
29:B029   8  16   RTS
```

### 29:B02A

Wide pair substate.

```asm
; Source    M   X   Instruction       Interpretation
29:B02A   8   8   LDX $03
29:B02C   8   8   JMP ($B02F,X)     ; Five words indexed by +$03.
```

### 29:B039

Prepare wide attack.

```asm
; Source    M   X   Instruction       Interpretation
29:B039   8   8   LDA #$02
29:B03B   8   8   STA $03
29:B03D   8   8   LDA #$01
29:B03F   8   8   JSL $08C690
29:B043   8   8   BIT $0F
29:B045   8   8   BPL $29:B051      ; Wait for a marker before selecting sequence 5 and substate 4.
29:B047   8   8   LDA #$04
29:B049   8   8   STA $03
29:B04B   8   8   LDA #$05
29:B04D   8   8   JSL $08C690
29:B051   8   8   JSL $08C673
29:B055   8   8   RTS
```

### 29:B056

First wide attempt.

```asm
; Source    M   X   Instruction       Interpretation
29:B056   8   8   BIT $0F
29:B058   8   8   BPL $29:B0A2      ; Wait for another marker.
29:B05A   8   8   LDA #$06
29:B05C   8   8   STA $03
29:B05E   8   8   LDA #$06
29:B060   8   8   JSL $08C690
29:B064   8   8   LDA #$3C
29:B066   8   8   STA $33           ; Set 60 before the allocation request.
29:B068   8   8   JSL $00DB1C
```

### 29:B06C

Publish first wide shot.

```asm
; Source    M   X   Instruction       Interpretation
29:B06C   8  16   BNE $29:B0A2      ; Failure still advances the pair.
29:B06E   8  16   INC $0000,X
29:B071   8  16   LDA #$29
29:B073   8  16   STA $000A,X
29:B076   8  16   LDA #$02
29:B078   8  16   STA $000B,X       ; Subtype 2.
29:B07B   8  16   LDA $11
29:B07D   8  16   STA $0011,X
29:B080   8  16   REP #$20
29:B082  16  16   LDA #$FFEA
29:B085  16  16   BIT $10
29:B087  16  16   BVC $29:B08D
29:B089  16  16   EOR #$FFFF
29:B08C  16  16   INC A
29:B08D  16  16   CLC
29:B08E  16  16   ADC $05
29:B090  16  16   STA $0005,X       ; Use -22 or +22 as in the narrow pair.
29:B093  16  16   LDA $08
29:B095  16  16   CLC
29:B096  16  16   ADC #$FFF4
29:B099  16  16   STA $0008,X
29:B09C  16  16   TDC
29:B09D  16  16   STA $0038,X       ; Save D after placing Y at -12.
29:B0A0  16  16   SEP #$20
29:B0A2   8  16   JSL $08C673       ; The marker bypass can arrive with X8.
29:B0A6   8  16   RTS
```

### 29:B0A7

Second wide attempt.

```asm
; Source    M   X   Instruction       Interpretation
29:B0A7   8   8   DEC $33
29:B0A9   8   8   BNE $29:B0ED      ; Wait out the delay.
29:B0AB   8   8   LDA #$08
29:B0AD   8   8   STA $03
29:B0AF   8   8   LDA #$1E
29:B0B1   8   8   STA $33           ; Set recovery to 30 before allocation.
29:B0B3   8   8   JSL $00DB1C
```

### 29:B0B7

Publish second wide shot.

```asm
; Source    M   X   Instruction       Interpretation
29:B0B7   8  16   BNE $29:B0ED      ; Failure consumes this request.
29:B0B9   8  16   INC $0000,X
29:B0BC   8  16   LDA #$29
29:B0BE   8  16   STA $000A,X
29:B0C1   8  16   LDA #$02
29:B0C3   8  16   STA $000B,X       ; Subtype 2.
29:B0C6   8  16   LDA $11
29:B0C8   8  16   STA $0011,X
29:B0CB   8  16   REP #$20
29:B0CD  16  16   LDA #$FFF6
29:B0D0  16  16   BIT $10
29:B0D2  16  16   BVC $29:B0D8
29:B0D4  16  16   EOR #$FFFF
29:B0D7  16  16   INC A
29:B0D8  16  16   CLC
29:B0D9  16  16   ADC $05
29:B0DB  16  16   STA $0005,X       ; Use -10 or +10.
29:B0DE  16  16   LDA $08
29:B0E0  16  16   CLC
29:B0E1  16  16   ADC #$FFF4
29:B0E4  16  16   STA $0008,X
29:B0E7  16  16   TDC
29:B0E8  16  16   STA $0038,X       ; Store the body link.
29:B0EB  16  16   SEP #$20
29:B0ED   8  16   JSL $08C673       ; The timer bypass can arrive with X8.
29:B0F1   8  16   RTS
```

### 29:B0F2

Wide recovery.

```asm
; Source    M   X   Instruction       Interpretation
29:B0F2   8   8   DEC $33
29:B0F4   8   8   BNE $29:B0FE
29:B0F6   8   8   STZ $02           ; When the timer expires, clear attack and substate and reload 30.
29:B0F8   8   8   STZ $03
29:B0FA   8   8   LDA #$1E
29:B0FC   8   8   STA $33
29:B0FE   8   8   JSL $08C673
29:B102   8   8   RTS
```

### 29:B103

Body's head command.

```asm
; Source    M   X   Instruction       Interpretation
29:B103   8   8   LDA $35
29:B105   8   8   BEQ $29:B10F      ; Leave action 6 pending while +$35 is zero.
29:B107   8   8   STZ $02
29:B109   8   8   STZ $03
29:B10B   8   8   LDA #$1E
29:B10D   8   8   STA $33
29:B10F   8   8   RTS
```

### 29:B151

Head routine selector.

```asm
; Source    M   X   Instruction       Interpretation
29:B151   8   8   LDX $01
29:B153   8   8   JMP ($B156,X)     ; Separate table for role 2.
```

### 29:B18F

Head action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:B18F   8   8   LDA $34
29:B191   8   8   TSB $11
29:B193   8   8   LDX $02
29:B195   8   8   JSR ($B1D9,X)     ; Call the action before the later linked-body checks.
```

### 29:B1DD

Latch a head command.

```asm
; Source    M   X   Instruction       Interpretation
29:B1DD   8   8   REP #$10
29:B1DF   8  16   LDX $35
29:B1E1   8  16   LDA $0002,X       ; Read body +$02 using the head's saved +$35 link.
29:B1E4   8  16   SEP #$10
29:B1E6   8   8   CMP #$06          ; Only action 6 starts the head attack.
29:B1E8   8   8   BNE $29:B1F0
29:B1EA   8   8   LDA #$02
29:B1EC   8   8   STA $02
29:B1EE   8   8   STZ $03
29:B1F0   8   8   JSL $08C673
29:B1F4   8   8   RTS
```

### 29:B1F5

Head attack substate.

```asm
; Source    M   X   Instruction       Interpretation
29:B1F5   8   8   LDX $03
29:B1F7   8   8   JMP ($B1FA,X)     ; Byte offset in +$03 selects one of five evidenced words.
```

### 29:B204

Choose at a head sequence marker.

```asm
; Source    M   X   Instruction       Interpretation
29:B204   8   8   LDA #$02
29:B206   8   8   STA $03
29:B208   8   8   LDA #$0D
29:B20A   8   8   JSL $08C690
29:B20E   8   8   BIT $0F
29:B210   8   8   BPL $29:B241      ; Skip the range decision while the sign flag is clear.
29:B212   8   8   LDA #$04
29:B214   8   8   STA $03
29:B216   8   8   REP #$20
29:B218  16   8   LDA $05
29:B21A  16   8   SEC
29:B21B  16   8   SBC $09DD
29:B21E  16   8   BPL $29:B224
29:B220  16   8   EOR #$FFFF
29:B223  16   8   INC A
29:B224  16   8   CMP #$0040        ; Use magnitude of the horizontal difference only.
29:B227  16   8   SEP #$20
29:B229   8   8   BPL $29:B237      ; BPL after CMP selects the aimed branch at exactly 64 pixels and above in the normal coordinate range.
29:B22B   8   8   LDA #$04
29:B22D   8   8   STA $03
29:B22F   8   8   LDA #$0E
29:B231   8   8   JSL $08C690       ; Close uses substate 4 and sequence $0E.
29:B235   8   8   BRA $29:B241
```

### 29:B237

Aimed selection and common advance.

```asm
; Source    M   X   Instruction       Interpretation
29:B237   8   8   LDA #$06
29:B239   8   8   STA $03           ; Far uses substate 6.
29:B23B   8   8   LDA #$0F
29:B23D   8   8   JSL $08C690
29:B241   8   8   JSL $08C673       ; Advance even without a marker.
29:B245   8   8   RTS
```

### 29:B246

Head close fire.

```asm
; Source    M   X   Instruction       Interpretation
29:B246   8   8   BIT $0F
29:B248   8   8   BPL $29:B298      ; Wait for the marker before requesting a projectile.
29:B24A   8   8   JSL $00DB1C
```

### 29:B24E

Publish a close ballistic shot.

```asm
; Source    M   X   Instruction       Interpretation
29:B24E   8  16   BNE $29:B28C      ; A full pool still selects recovery.
29:B250   8  16   INC $0000,X
29:B253   8  16   LDA #$29
29:B255   8  16   STA $000A,X
29:B258   8  16   LDA #$04
29:B25A   8  16   STA $000B,X       ; Subtype 4 does not receive a body link.
29:B25D   8  16   LDA $11
29:B25F   8  16   STA $0011,X
29:B262   8  16   REP #$20
29:B264  16  16   LDA #$FC00
29:B267  16  16   LDY #$0007
29:B26A  16  16   BIT $10
29:B26C  16  16   BVC $29:B274
29:B26E  16  16   LDA #$0400
29:B271  16  16   LDY #$FFF9
29:B274  16  16   STA $001A,X       ; Facing clear gives X speed -4 and origin X+7. Set gives +4 and X-7.
29:B277  16  16   STZ $001C,X       ; Initial upward speed is zero.
29:B27A  16  16   TYA
29:B27B  16  16   CLC
29:B27C  16  16   ADC $05
29:B27E  16  16   STA $0005,X
29:B281  16  16   LDA #$FFD4
29:B284  16  16   CLC
29:B285  16  16   ADC $08
29:B287  16  16   STA $0008,X       ; Spawn at head Y-44.
29:B28A  16  16   SEP #$20
29:B28C   8  16   SEP #$10          ; Both allocator outcomes restore X8 before recovery.
29:B28E   8   8   LDA #$08
29:B290   8   8   STA $03
29:B292   8   8   LDA #$0B
29:B294   8   8   JSL $08C690
29:B298   8   8   JSL $08C673
29:B29C   8   8   RTS
```

### 29:B29D

Head aimed fire.

```asm
; Source    M   X   Instruction       Interpretation
29:B29D   8   8   BIT $0F
29:B29F   8   8   BPL $29:B313      ; Wait for the marker before allocating.
29:B2A1   8   8   JSL $00DB1C
```

### 29:B2A5

Publish an aimed ballistic shot.

```asm
; Source    M   X   Instruction       Interpretation
29:B2A5   8  16   BNE $29:B307      ; Failure skips velocity calculation and the control request.
29:B2A7   8  16   INC $0000,X
29:B2AA   8  16   LDA #$29
29:B2AC   8  16   STA $000A,X
29:B2AF   8  16   LDA #$04
29:B2B1   8  16   STA $000B,X       ; Same ballistic subtype.
29:B2B4   8  16   LDA $11
29:B2B6   8  16   STA $0011,X
29:B2B9   8  16   REP #$20
29:B2BB  16  16   LDA $09DD
29:B2BE  16  16   STA $0000         ; Pass player X and Y in scratch $0000 and $0002.
29:B2C1  16  16   LDA $09E0
29:B2C4  16  16   STA $0002
29:B2C7  16  16   LDY #$000A
29:B2CA  16  16   BIT $10
29:B2CC  16  16   BVC $29:B2D1
29:B2CE  16  16   LDY #$FFF6
29:B2D1  16  16   TYA
29:B2D2  16  16   CLC
29:B2D3  16  16   ADC $05
29:B2D5  16  16   STA $0005,X
29:B2D8  16  16   STA $0004         ; Source X equals head X+10 if facing clear or X-10 if set.
29:B2DB  16  16   LDA #$FFCD
29:B2DE  16  16   CLC
29:B2DF  16  16   ADC $08
29:B2E1  16  16   STA $0008,X
29:B2E4  16  16   STA $0006         ; Source Y is head Y-51.
29:B2E7  16  16   LDA #$0580
29:B2EA  16  16   STA $0008         ; Supply magnitude $0580.
29:B2ED  16  16   PHX
29:B2EE  16  16   JSL $0481C1       ; PHX and PLX protect the slot. The helper restores D and P for M16/X16 output reads.
29:B2F2  16  16   PLX
29:B2F3  16  16   LDA $0000
29:B2F6  16  16   STA $001A,X
29:B2F9  16  16   LDA $0002
29:B2FC  16  16   STA $001C,X       ; Copy the returned velocity pair to +$1A and +$1C.
29:B2FF  16  16   SEP #$20
29:B301   8  16   LDA #$13
29:B303   8  16   JSL $00851E
29:B307   8  16   SEP #$10          ; Both outcomes restore X8 and select recovery.
29:B309   8   8   LDA #$08
29:B30B   8   8   STA $03
29:B30D   8   8   LDA #$0C
29:B30F   8   8   JSL $08C690
29:B313   8   8   JSL $08C673
29:B317   8   8   RTS
```

### 00:DAE5

Actor allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Scan word headers at $40 stride.
00:DAED  16  16   BEQ $00:DAFF      ; Free actor and free projectile share the same success return.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Failure returns A=1, Z clear, M8/X16.
00:DAFE   8  16   RTL
```

### 00:DAFF

Both allocators return a free index.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. X remains 16 bits and points at the free header.
00:DB01   8  16   RTL
```

### 00:DB1C

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Test the whole +$00 word, including +$01.
00:DB24  16  16   BEQ $00:DAFF      ; Branch on zero to the common success return.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Stop after eight $40-byte slots.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns A=1 with Z clear, M8/X16.
00:DB35   8  16   RTL
```

### 00:DB67

Projectile release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear four words at offsets 0, 2, $0E and $2C. Remaining fields can persist.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Restore M8 for long return.
00:DB73   8   8   RTL
```

## Sources

- `docs/aclanda-port.md`
- `XSharp.Enemies.X2/Enemies/AclandaBody.cs`
- `XSharp.Enemies.X2/Enemies/AclandaHead.cs`
- `XSharp.Enemies.X2/Enemies/AclandaProjectile.cs`
- `XSharp.Enemies.X2/Enemies/AclandaProjectileControl.cs`
- `XSharp.Tests/AclandaProjectileTests.cs`
- `XSharp.Tests/AclandaRomTests.cs`
- `XSharp.Tests/Fixtures/X2/aclanda-projectiles-source.json`
- `XSharp.Tests/Fixtures/X2/aclanda-head-protocol-source.json`
- `XSharp.Tests/Fixtures/X2/aclanda-body-source.json`

## Open questions

- Static review only. Eligible placements and producer branches do not establish successful allocation or a complete census of indirect creators. The existing projectile fixture samples wide shots. Other launches and loss of a linked body need separate runtime comparisons.
- AclandaProjectile passes object liveness and health into Step. The ROM tests only low seven health bits at the saved address in state 2. A freed or reused parent record could diverge. Whether that happens during normal play is unresolved.
- Visibility requests are conditional on the submission helper. Actual display, damage outcomes, sequence marker timing and the exact rounded velocity for every aim vector were not tested.
