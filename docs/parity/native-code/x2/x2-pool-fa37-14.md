# X2 — Magna Centipede projectile $14 with mirrored launch offsets and a timed steering window

Magna Centipede combat action $08 checks the animation end marker before accepting a volley request. The projectile $14 producer requests three separate children in descending subtype order. Each launch mirrors a signed displacement on each axis and selects an independent angle row for that orientation. The update uses the previous display status to decide whether to release before steering, motion and resubmission. The first steering visit only projects the launch velocity. If the projectile stays active, visits ten through ninety of the movement countdown sample the target, for 81 possible samples. Straight flight begins after that countdown.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Magna Centipede body | +$02 | 1 | Combat action offset. Eight selects this volley. A terminal animation marker changes the action to zero. | `04:ACA9`, `04:ACAB`, `04:AEE9`, `04:B38F` |
| Magna Centipede body | +$03 | 1 | Entry latch. Nonzero selects the firing marker test. | `04:AED5`, `04:AED9`, `04:B391` |
| Magna Centipede body | +$0F | 1 | Animation marker. Bit seven cancels firing before bit six can request a volley. | `04:AEE3`, `04:AEE5`, `04:AEEC` |
| Magna Centipede body | +$33 | 1 | Orientation merged after masking the inherited attributes. The child uses bits six and seven for its two independent mirrors. | `04:B485`, `04:B487`, `04:B489` |
| Projectile record at D or child at X | +$00 | 1 | Occupancy. A free slot must have both its occupancy and phase zero. | `00:DB21`, `04:B40F`, `80:D162`, `00:DB69` |
| Projectile record at D or child at X | +$01 | 1 | Primary even table offset. Setup stores two, and release clears the word starting at occupancy. | `04:CE79`, `04:CE84`, `00:DB69` |
| Projectile record at D or child at X | +$02 | 1 | Movement phase. Zero steers and two integrates without further sampling. Cleared together with its latch. | `04:CF1F`, `04:CF96`, `00:DB6B` |
| Projectile record at D or child at X | +$03 | 1 | First-visit steering latch. The zero path initializes both counters before projecting velocity. | `04:CF37`, `04:CF3B`, `00:DB6B` |
| Projectile record at D or child at X | +$04 | 3 | X in fractional, low integer and high integer order. Spawn copies only the two integer bytes. | `08:E2D6`, `04:CEC0`, `00:D9B6`, `00:D9C3` |
| Projectile record at D or child at X | +$07 | 3 | Y in the same order. Positive velocity moves up. | `08:E2DB`, `04:CEDB`, `00:D9CC`, `00:D9DF` |
| Projectile record at D or child at X | +$0A | 1 | Projectile directory ID $14. This is independent of level placement IDs. | `04:B414`, `80:D1BA`, `80:D1BE` |
| Projectile record at D or child at X | +$0B | 1 | Subtype written in order two, one, zero. The displacement and angle use word strides, the target X bias uses byte stride. | `04:B418`, `04:CEA0`, `04:CEF6`, `04:CFD7` |
| Projectile record at D or child at X | +$0E | 1 | Previous display status, $81 in the window and zero after a miss. The scheduler clears bit seven before a normal update. | `00:D882`, `00:D87B`, `80:D1B8`, `04:CF17` |
| Projectile record at D or child at X | +$10 | 1 | Steering budget loaded with 90. The first steering visit does not consume it. Reaching zero selects straight flight. | `04:CF43`, `04:CF8E`, `04:CF96` |
| Projectile record at D or child at X | +$11 | 1 | Orientation and attributes. Bit six mirrors X and bit seven mirrors Y. Their XOR chooses turn sign. Bit zero must survive the post-phase test. | `04:B489`, `04:CE96`, `04:CE9C`, `04:CEB5`, `04:CED0`, `04:CF24`, `04:CF6E`, `04:CF74` |
| Projectile record at D or child at X | +$12 | 1 | Display control two, the byte offset of the queue handler. | `04:CE86`, `00:D886`, `00:D88C` |
| Projectile record at D or child at X | +$16 | 1 | Display index $3F. | `04:CE92` |
| Projectile record at D or child at X | +$18 | 1 | Companion display property copied from the parent. | `04:B480` |
| Projectile record at D or child at X | +$1A | 2 | Horizontal velocity in signed 8.8 units, copied from the first projection output. | `04:CFC7`, `00:D9B4`, `00:D9BC` |
| Projectile record at D or child at X | +$1C | 2 | Vertical 8.8 velocity, negated from the second projection output and subtracted during motion. | `04:CFD0`, `00:D9CA`, `00:D9D3` |
| Projectile record at D or child at X | +$20 | 2 | Offset $E049 for the shot contact rectangle in the normal data bank. | `04:CF06`, `04:CF09` |
| Projectile record at D or child at X | +$22 | 2 | Previous X saved on the normal dispatch path. | `80:D1AE` |
| Projectile record at D or child at X | +$24 | 2 | Previous Y saved on the normal dispatch path. | `80:D1B2` |
| Projectile record at D or child at X | +$26 | 1 | Local combat value initialized to three. | `04:CE8C` |
| Projectile record at D or child at X | +$27 | 1 | Local health initialized to two. The shared contact service diverts on zero. | `04:CE88`, `08:D754`, `08:D756` |
| Projectile record at D or child at X | +$28 | 1 | Local contact value initialized to three. | `04:CE8E` |
| Projectile record at D or child at X | +$37 | 1 | Initial delay ten, then one per direction sample. Decay of this delay and the 90-move countdown overlap. | `04:CF3F`, `04:CF48`, `04:CF4E` |
| Projectile record at D or child at X | +$38 | 2 | Angle modulo 512. Exactly equal targets still invoke projection. Nonzero differences from -5 through +4 bypass it. The biased comparison uses word wrap before the nine-bit update mask. | `04:CF04`, `04:CF58`, `04:CF60`, `04:CF69`, `04:CF82`, `04:CF85`, `04:CFA7` |
| Low WRAM | $09DD | 2 | Player integer X, adjusted by subtype before the target vector is formed. | `04:CFE8` |
| Low WRAM | $09E0 | 2 | Player integer Y used without a subtype bias. | `04:CFF1` |
| Low WRAM | $00EA | 1 | Number of word addresses in the display queue, limited to 32 by this handler. | `00:D8C5`, `00:D8C8`, `00:D8D6` |
| Low WRAM | $0780 | 64 | Control-two display queue of 32 record addresses indexed by twice the count. | `00:D8CC`, `00:D8D0`, `00:D8D1` |
| ROM bank $06 | $E049 | 4 | Contact descriptor at the installed offset, with zero center offsets and two extent bytes equal to four. | `04:CF06`, `04:CF09` |
| ROM bank $06 | $E04D | 6 | Signed displacement pairs indexed by subtype zero to two. Before mirroring these are (0, -16), (-16, -16) and (-16, 0). | `04:CEA7`, `04:CEC2` |
| ROM bank $06 | $E053 | 24 | Four rows of three little-endian angle words. With flags $00, $40, $80, $C0 the rows respectively hold (384,320,256), (384,448,0), (128,192,256), (128,64,0). | `04:CEE3`, `04:CEEB`, `04:CEFD`, `04:CF01` |
| ROM bank $06 | $E06B | 3 | Signed player X biases of -24, zero and +24 for subtypes zero, one and two. They are applied without a mirror test. | `04:CFD9`, `04:CFE4`, `04:CFE8` |
| Long WRAM | $7F8348 | 1 | Shared attribute byte merged after clearing bits one through three. The merge does not independently force bit zero. | `04:CE96`, `04:CE98`, `04:CE9C` |
| Cx4 register area | $7F80 | 3 | First argument. Angle for operation $10 or relative X for $1F. The high extension byte is cleared in both paths. | `04:CFA9`, `04:CFB4`, `04:CFEE`, `04:CFFC` |
| Cx4 register area | $7F83 | 3 | Second argument. Magnitude $0400 for operation $10 or relative Y for $1F. The extension byte is cleared. | `04:CFAF`, `04:CFB7`, `04:CFF7`, `04:CFFF` |
| Cx4 register area | $7F86 | 2 | First output word, interpreted as either a heading or the horizontal component depending on operation. | `04:CF55`, `04:CF5C`, `04:CFC4` |
| Cx4 register area | $7F89 | 2 | Second component from operation $10. Negation precedes storage at +$1C. | `04:CFC9`, `04:CFCC`, `04:CFD0` |
| Cx4 control | $00:7F4F | 1 | Command from the low Y byte in the copied wrapper. The two caller arguments request projection and heading respectively. | `00:CD65`, `00:CD66`, `04:CFBC`, `04:D004` |
| Cx4 control | $00:7F5E | 1 | Busy bit six is polled before the request and after submitting the command. | `00:CD48`, `00:CD4E`, `00:CD6A`, `00:CD70` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAFD` | `79 CE 04` | encoded | `04:CE79` | `80:FAFC` | Long operand identifying the assigned actor entry. |
| `80:FA5F` | `FC FA` | `80` | `80:FAFC` | `80:D1BE` | Directory ID $14 uses a two-byte slot in program bank $80. |
| `04:CE7E` | `82 CE` | `04` | `04:CE82` | `04:CE7B` | Offset zero initializes a newly allocated projectile. |
| `04:CE80` | `17 CF` | `04` | `04:CF17` | `04:CE7B` | Offset two handles regular updates. |
| `04:CF33` | `37 CF` | `04` | `04:CF37` | `04:CF21` | Offset zero selects the timed steering phase. |
| `04:CF35` | `98 CF` | `04` | `04:CF98` | `04:CF21` | Offset two integrates continuously without further direction samples. |
| `04:CF10` | `90 C6 08` | encoded | `08:C690` | `04:CF0F` | Set initial script. |
| `04:CF14` | `59 D8 00` | encoded | `00:D859` | `04:CF13` | Check the initial display window. |
| `04:CF1C` | `67 DB 00` | encoded | `00:DB67` | `04:CF1B` | Release an omitted record. |
| `04:CF2C` | `52 D7 08` | encoded | `08:D752` | `04:CF2B` | Shared contact processing. |
| `04:CF30` | `59 D8 00` | encoded | `00:D859` | `04:CF2F` | Submit the new position. |
| `04:CF46` | `A5 CF` | `04` | `04:CFA5` | `04:CF45` | Initial direction to velocity conversion. |
| `04:CF51` | `D5 CF` | `04` | `04:CFD5` | `04:CF50` | Sample target direction. |
| `04:CF8A` | `A5 CF` | `04` | `04:CFA5` | `04:CF89` | Refresh velocity. |
| `04:CF99` | `AF D9 00` | encoded | `00:D9AF` | `04:CF98` | Shared motion service. |
| `04:CF9D` | `73 C6 08` | encoded | `08:C673` | `04:CF9C` | Advance script. |
| `04:CFBF` | `83 26 7E` | encoded | `7E:2683` | `04:CFBE` | Operation $10 with angle and magnitude. |
| `04:D007` | `83 26 7E` | encoded | `7E:2683` | `04:D006` | Operation $1F with the player-relative vector. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Normal projectile update. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Restricted dispatch bypasses previous-coordinate writes. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Positive records can submit without advancing. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Control two selects the second display handler. |
| `04:AEEA` | `8F B3` | `04` | `04:B38F` | `04:AEE9` | Set action zero. |
| `04:AEF1` | `1E 85 00` | encoded | `00:851E` | `04:AEF0` | Issue control request before the volley. |
| `04:AEF5` | `04 B4` | `04` | `04:B404` | `04:AEF4` | Construct projectile $14 children. |
| `04:AEF8` | `94 B3` | `04` | `04:B394` | `04:AEF7` | Parent continuation. |
| `04:B40A` | `1C DB 00` | encoded | `00:DB1C` | `04:B409` | Projectile allocation. |
| `04:B41C` | `7E B4` | `04` | `04:B47E` | `04:B41B` | Copy flags. |
| `04:B421` | `D4 E2 08` | encoded | `08:E2D4` | `04:B420` | Copy integer position. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Check the player. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Check the alternate candidate. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Player contact response. |
| `08:D790` | `72 DA` | `08` | `08:DA72` | `08:D78F` | Nonzero alternate response. |
| `08:D793` | `28 DA` | `08` | `08:DA28` | `08:D792` | Zero alternate response. |
| `04:AD71` | `D5 AE` | `04` | `04:AED5` | `04:ACAB` | Action $08 enters the three-projectile volley. |
| `04:AEDC` | `99 B3` | `04` | `04:B399` | `04:AEDB` | Parent action setup. |
| `04:AEE1` | `52 B3` | `04` | `04:B352` | `04:AEE0` | Linked animation selector. |
| `04:B395` | `73 C6 08` | encoded | `08:C673` | `04:B394` | Parent script update. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1AA

Snapshot integer coordinates and select a projectile handler from the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20          ; Widen A to read whole coordinates.
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save Y.
80:D1B4  16   8   SEP #$20          ; Return to byte A.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear bit seven of the display status while retaining the low bits.
80:D1BA   8   8   LDA $0A           ; Read the projectile ID.
80:D1BC   8   8   ASL A             ; Double it to a byte offset.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; $14 selects the word at $80:FA5F.
```

### 80:FAFC

Same-bank trampoline to the assigned controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FAFC   8   8   JSL $04CE79       ; Enter the banked controller with the current record in D.
80:FB00   8   8   RTS               ; Return to the dispatch caller.
```

### 04:CE79

Dispatch on the primary even phase.

```asm
; Source    M   X   Instruction       Interpretation
04:CE79   8   8   LDX $01           ; Load the phase as a byte displacement.
04:CE7B   8   8   JMP ($CE7E,X)     ; Use a program-bank word at $04:CE7E plus X.
```

### 04:CE82

Initialize local controls and merge display attributes.

```asm
; Source    M   X   Instruction       Interpretation
04:CE82   8   8   LDA #$02
04:CE84   8   8   STA $01           ; Set the primary phase to two.
04:CE86   8   8   STA $12           ; Set display priority or control to two.
04:CE88   8   8   STA $27           ; Initialize +$27 to two.
04:CE8A   8   8   LDA #$03
04:CE8C   8   8   STA $26           ; Initialize +$26 to three.
04:CE8E   8   8   STA $28           ; Initialize +$28 to three.
04:CE90   8   8   LDA #$3F
04:CE92   8   8   STA $16           ; Assign display index $3F.
04:CE94   8   8   LDA #$0E
04:CE96   8   8   TRB $11           ; Clear attribute bits one through three.
04:CE98   8   8   LDA $7F8348       ; Read the shared attribute byte.
04:CE9C   8   8   TSB $11           ; OR this value into the existing flags.
```

### 04:CE9E

Resolve a signed horizontal launch offset.

```asm
; Source    M   X   Instruction       Interpretation
04:CE9E   8   8   REP #$20          ; Widen A only. X remains an eight-bit table displacement.
04:CEA0  16   8   LDA $0B
04:CEA2  16   8   AND #$00FF        ; Isolate the subtype.
04:CEA5  16   8   ASL A             ; Double for two bytes per offset pair.
04:CEA6  16   8   TAX
04:CEA7  16   8   LDA $E04D,X       ; Load at the X member of this pair.
04:CEAA  16   8   AND #$00FF        ; Discard the adjacent byte.
04:CEAD  16   8   BIT #$0080
04:CEB0  16   8   BEQ $04:CEB5      ; Positive or zero needs no extension.
04:CEB2  16   8   ORA #$FF00        ; Sign-extend negative offsets.
04:CEB5  16   8   BIT $10           ; Word BIT reads bit six of +$11 into V.
04:CEB7  16   8   BVC $04:CEBD      ; If V is clear retain the extension.
04:CEB9  16   8   EOR #$FFFF
04:CEBC  16   8   INC A             ; Complete negation when mirrored.
04:CEBD  16   8   CLC
04:CEBE  16   8   ADC $05
04:CEC0  16   8   STA $05           ; Add to the integer spawn X.
```

### 04:CEC2

Resolve the signed vertical launch offset.

```asm
; Source    M   X   Instruction       Interpretation
04:CEC2  16   8   LDA $E04E,X       ; Read the Y byte of the pair.
04:CEC5  16   8   AND #$00FF
04:CEC8  16   8   BIT #$0080
04:CECB  16   8   BEQ $04:CED0      ; Skip sign extension for a nonnegative byte.
04:CECD  16   8   ORA #$FF00        ; Extend to a signed word.
04:CED0  16   8   BIT $10
04:CED2  16   8   BPL $04:CED8      ; Bit seven of +$11 controls vertical negation.
04:CED4  16   8   EOR #$FFFF
04:CED7  16   8   INC A             ; Complete the negation.
04:CED8  16   8   CLC
04:CED9  16   8   ADC $08
04:CEDB  16   8   STA $08           ; Add to the integer spawn Y.
```

### 04:CEDD

Choose one of four orientation rows with three word angles each.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDD  16   8   LDX #$00          ; Start at byte displacement zero.
04:CEDF  16   8   BIT $10
04:CEE1  16   8   BVC $04:CEE5      ; Bit six clear retains this value.
04:CEE3  16   8   LDX #$06          ; Bit six adds six bytes.
04:CEE5  16   8   BIT $10
04:CEE7  16   8   BPL $04:CEEF      ; Bit seven clear skips the additional row displacement.
04:CEE9  16   8   TXA
04:CEEA  16   8   CLC
04:CEEB  16   8   ADC #$000C        ; Bit seven adds twelve bytes.
04:CEEE  16   8   TAX
04:CEEF  16   8   TXA
04:CEF0  16   8   AND #$00FF
04:CEF3  16   8   STA $0000         ; Save the orientation row in absolute scratch.
04:CEF6  16   8   LDA $0B
04:CEF8  16   8   AND #$00FF
04:CEFB  16   8   ASL A             ; Multiply the subtype by two.
04:CEFC  16   8   CLC
04:CEFD  16   8   ADC $0000         ; Add the row offset.
04:CF00  16   8   TAX
04:CF01  16   8   LDA $E053,X       ; Read the starting angle from the computed displacement.
04:CF04  16   8   STA $38           ; Record the initial direction.
04:CF06  16   8   LDA #$E049
04:CF09  16   8   STA $20           ; Install the collision record offset.
```

### 04:CF0B

Initialize the script and submit before the first movement.

```asm
; Source    M   X   Instruction       Interpretation
04:CF0B  16   8   SEP #$20          ; Restore narrow A.
04:CF0D   8   8   LDA #$17
04:CF0F   8   8   JSL $08C690       ; Select script $17.
04:CF13   8   8   JML $00D859       ; Submit the newly displaced position through the camera gate.
```

### 04:CF17

Check the prior display result.

```asm
; Source    M   X   Instruction       Interpretation
04:CF17   8   8   LDA $0E           ; Inspect status after the scheduler cleared its top bit.
04:CF19   8   8   BNE $04:CF1F      ; Any remaining bit permits an update.
04:CF1B   8   8   JML $00DB67       ; A zero status immediately releases this record.
```

### 04:CF1F

Call the steering or straight phase and check the orientation byte.

```asm
; Source    M   X   Instruction       Interpretation
04:CF1F   8   8   LDX $02           ; Read the even phase offset.
04:CF21   8   8   JSR ($CF33,X)     ; Invoke a local subroutine through the two-word directory.
04:CF24   8   8   LDA $11
04:CF26   8   8   LSR A             ; Move bit zero of +$11 into carry.
04:CF27   8   8   BCS $04:CF2B      ; Set carry admits contact and submission.
04:CF29   8   8   BRA $04:CF29      ; A literal branch to itself is reached if bit zero is clear. This path does not return to the scheduler.
```

### 04:CF2B

Finish an update admitted by the attribute check.

```asm
; Source    M   X   Instruction       Interpretation
04:CF2B   8   8   JSL $08D752       ; Invoke the contact service before testing the new position.
04:CF2F   8   8   JML $00D859       ; Tail-transfer to the same camera gate used during setup.
```

### 04:CF37

Enter the timed steering phase.

```asm
; Source    M   X   Instruction       Interpretation
04:CF37   8   8   LDX $03
04:CF39   8   8   BNE $04:CF48      ; Already initialized proceeds to the delay decrement.
04:CF3B   8   8   INC $03           ; Mark the first visit.
04:CF3D   8   8   LDA #$0A
04:CF3F   8   8   STA $37           ; Set the initial sampling delay to ten.
04:CF41   8   8   LDA #$5A
04:CF43   8   8   STA $10           ; Set a separate 90-visit steering countdown.
04:CF45   8   8   JMP $CFA5         ; Compute velocity and return through the local helper. This visit bypasses both the integration and timer decrements.
```

### 04:CF48

Start sampling on the tenth subsequent update.

```asm
; Source    M   X   Instruction       Interpretation
04:CF48   8   8   DEC $37           ; Decrement the remaining sample delay.
04:CF4A   8   8   BNE $04:CF8C      ; Nonzero skips direction work but still decrements the 90-visit budget.
04:CF4C   8   8   LDA #$01
04:CF4E   8   8   STA $37           ; Reload one so every later visit samples.
04:CF50   8   8   JSR $CFD5         ; Build the target vector and request a direction.
```

### 04:CF53

Choose a fixed turn sign from orientation when outside the comparison band.

```asm
; Source    M   X   Instruction       Interpretation
04:CF53   8   8   REP #$30          ; Widen both register classes.
04:CF55  16  16   LDA $7F86
04:CF58  16  16   CMP $38           ; Compare the returned target direction to the saved angle.
04:CF5A  16  16   BEQ $04:CF87      ; Exact equality recomputes velocity without changing direction.
04:CF5C  16  16   LDA $7F86
04:CF5F  16  16   SEC
04:CF60  16  16   SBC $38           ; Compute the word difference without a nine-bit mask.
04:CF62  16  16   CLC
04:CF63  16  16   ADC #$0005
04:CF66  16  16   CMP #$000A
04:CF69  16  16   BCC $04:CF8C      ; Skip recomputation when the biased unsigned difference is below ten. Equality already took its own branch.
04:CF6B  16  16   LDX #$0004        ; Default to plus four.
04:CF6E  16  16   LDA $11
04:CF70  16  16   AND #$0040
04:CF73  16  16   ASL A             ; Move attribute bit six into the bit-seven position.
04:CF74  16  16   EOR $11           ; XOR against the original bit seven.
04:CF76  16  16   BIT #$0080
04:CF79  16  16   BNE $04:CF7E      ; Unlike bits retain plus four.
04:CF7B  16  16   LDX #$FFFC        ; Matching bits choose minus four.
04:CF7E  16  16   TXA
04:CF7F  16  16   CLC
04:CF80  16  16   ADC $38
04:CF82  16  16   AND #$01FF        ; Mask the new angle to nine bits.
04:CF85  16  16   STA $38           ; Commit the step.
```

### 04:CF87

Rebuild velocity after equality or a turn.

```asm
; Source    M   X   Instruction       Interpretation
04:CF87  16  16   SEP #$30          ; Restore byte registers.
04:CF89   8   8   JSR $CFA5         ; Recompute components for the saved angle.
```

### 04:CF8C

Count down and enter straight flight on the same visit as the last steering step.

```asm
; Source    M   X   Instruction       Interpretation
04:CF8C   8   8   SEP #$30          ; Normalize widths after either direction branch.
04:CF8E   8   8   DEC $10           ; Consume one of 90 movement visits.
04:CF90   8   8   BNE $04:CF98      ; A nonzero count bypasses phase change.
04:CF92   8   8   SEP #$30
04:CF94   8   8   LDA #$02
04:CF96   8   8   STA $02           ; Set phase two and fall through to motion.
```

### 04:CF98

Common integration and script step.

```asm
; Source    M   X   Instruction       Interpretation
04:CF98   8   8   JSL $00D9AF       ; Apply the current velocity.
04:CF9C   8   8   JSL $08C673       ; Advance script state.
04:CFA0   8   8   RTS               ; Return to the attribute test in the update body.
```

### 04:CFA5

Form the angle and magnitude request.

```asm
; Source    M   X   Instruction       Interpretation
04:CFA5   8   8   REP #$20          ; Widen A for word arguments.
04:CFA7  16   8   LDA $38
04:CFA9  16   8   STA $7F80         ; Write the heading to the first argument.
04:CFAC  16   8   LDA #$0400
04:CFAF  16   8   STA $7F83         ; Write magnitude $0400 to the second argument.
04:CFB2  16   8   SEP #$20
04:CFB4   8   8   STZ $7F82         ; Clear the first high extension byte.
04:CFB7   8   8   STZ $7F85         ; Clear the second high extension byte.
04:CFBA   8   8   LDA #$02          ; Set command argument two.
04:CFBC   8   8   LDY #$10          ; Select operation $10.
04:CFBE   8   8   JSL $7E2683       ; Call the WRAM entry.
```

### 04:CFC2

Store output components in the projectile convention.

```asm
; Source    M   X   Instruction       Interpretation
04:CFC2   8   8   REP #$20          ; Read both results as words.
04:CFC4  16   8   LDA $7F86
04:CFC7  16   8   STA $1A           ; Store the first result unchanged as X velocity.
04:CFC9  16   8   LDA $7F89
04:CFCC  16   8   EOR #$FFFF
04:CFCF  16   8   INC A             ; Form the modular negative of the second result.
04:CFD0  16   8   STA $1C           ; Store the upward-positive Y velocity.
04:CFD2  16   8   SEP #$20          ; Restore byte A.
04:CFD4   8   8   RTS               ; Return to the phase caller or directly to the post-phase test.
```

### 04:CFD5

Request a target angle from a player-relative vector.

```asm
; Source    M   X   Instruction       Interpretation
04:CFD5   8   8   REP #$20
04:CFD7  16   8   LDX $0B           ; Use the original subtype as a byte index.
04:CFD9  16   8   LDA $E06B,X       ; Read a signed X bias.
04:CFDC  16   8   AND #$00FF
04:CFDF  16   8   BIT #$0080
04:CFE2  16   8   BEQ $04:CFE7      ; Skip sign extension for nonnegative offsets.
04:CFE4  16   8   ORA #$FF00        ; Extend the negative case.
04:CFE7  16   8   CLC
04:CFE8  16   8   ADC $09DD         ; Add to player X.
04:CFEB  16   8   SEC
04:CFEC  16   8   SBC $05           ; Subtract projectile X.
04:CFEE  16   8   STA $7F80         ; Write the first vector component.
04:CFF1  16   8   LDA $09E0
04:CFF4  16   8   SEC
04:CFF5  16   8   SBC $08           ; Subtract projectile Y from player Y.
04:CFF7  16   8   STA $7F83         ; Write the second component.
04:CFFA  16   8   SEP #$20
04:CFFC   8   8   STZ $7F82         ; Clear the first extension byte.
04:CFFF   8   8   STZ $7F85         ; Clear the second extension byte.
04:D002   8   8   LDA #$02
04:D004   8   8   LDY #$1F          ; Select operation $1F.
04:D006   8   8   JSL $7E2683       ; Call the WRAM entry.
04:D00A   8   8   RTS               ; Return with the direction result available at $7F86.
```

### 80:D15A

Normal projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Begin at $1318.
80:D15F  16   8   TCD               ; Install the direct page.
80:D160  16   8   SEP #$30          ; Use byte widths for dispatch.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip free records.
80:D166   8   8   JSR $D1AA         ; Capture position and dispatch.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A nonzero global changes scan policy.
80:D16E   8   8   REP #$21          ; Widen A and clear carry for the stride.
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance one 64-byte slot.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Continue below $1518.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318        ; Start from the same pool.
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Zero occupancy skips this record.
80:D188   8   8   BPL $80:D18F      ; Positive slots may submit without running AI.
80:D18A   8   8   JSR $D1B4         ; Negative slots enter after the coordinate snapshots.
80:D18D   8   8   BRA $80:D197      ; Continue with the mode check.
```

### 80:D18F

Conditional display and scan-mode transition.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip a positive slot without the high display bit.
80:D193   8   8   JSL $00D859       ; Submit directly when the bit is set.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; A cleared global rejoins the normal path.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Advance one record.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Continue the restricted scan below the exclusive boundary.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 04:AEE3

Prioritize the body animation end marker.

```asm
; Source    M   X   Instruction       Interpretation
04:AEE3   8   8   BIT $0F           ; Test the parent marker in byte mode.
04:AEE5   8   8   BPL $04:AEEC      ; Clear bit seven permits a separate bit-six check.
04:AEE7   8   8   LDA #$00
04:AEE9   8   8   JMP $B38F         ; Otherwise select action zero before any shot request.
```

### 04:AEEC

Trigger one volley on the eligible animation marker.

```asm
; Source    M   X   Instruction       Interpretation
04:AEEC   8   8   BVC $04:AEF7      ; A clear bit six bypasses both requests.
04:AEEE   8   8   LDA #$7B
04:AEF0   8   8   JSL $00851E       ; Send the control request with selector $7B.
04:AEF4   8   8   JSR $B404         ; Enter projectile construction.
04:AEF7   8   8   JMP $B394         ; Continue through the shared parent path.
```

### 04:B404

Allocate the volley from subtype two down through zero.

```asm
; Source    M   X   Instruction       Interpretation
04:B404   8   8   REP #$10          ; Widen X and Y for a child pointer and loop index.
04:B406   8  16   LDY #$0002        ; Start with subtype two.
04:B409   8  16   JSL $00DB1C       ; Request one free slot.
04:B40D   8  16   BNE $04:B429      ; A nonzero result abandons remaining attempts without rolling back earlier children.
04:B40F   8  16   INC $0000,X       ; Mark the selected slot active.
04:B412   8  16   LDA #$14
04:B414   8  16   STA $000A,X       ; Assign local projectile ID $14.
04:B417   8  16   TYA
04:B418   8  16   STA $000B,X       ; Copy the low byte of the current descending index.
04:B41B   8  16   JSR $B47E         ; Copy display attributes and orientation.
04:B41E   8  16   REP #$20
04:B420  16  16   JSL $08E2D4       ; Copy integer coordinates with word A.
04:B424  16  16   SEP #$20
04:B426   8  16   DEY
04:B427   8  16   BPL $04:B409      ; Retry until word Y underflows.
04:B429   8  16   SEP #$10          ; Return both index registers to byte width.
04:B42B   8   8   RTS
```

### 04:B47E

Transfer parent attributes into the child record.

```asm
; Source    M   X   Instruction       Interpretation
04:B47E   8  16   LDA $18
04:B480   8  16   STA $0018,X       ; Copy the companion display byte.
04:B483   8  16   LDA $11
04:B485   8  16   AND #$3F          ; Keep six low bits of parent +$11.
04:B487   8  16   ORA $33           ; Merge the parent orientation byte without further masking.
04:B489   8  16   STA $0011,X       ; Store the composite at child +$11.
04:B48C   8  16   RTS
```

### 08:E2D4

Copy integer components only.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Copy parent X to the child.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Copy parent Y to the child.
08:E2DE  16  16   RTL               ; Neither fractional byte was initialized here.
```

### 00:DB1C

Search the eight-slot projectile pool from the beginning for every attempt.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318        ; Point X to $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; The full occupancy and phase word must be zero.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Retry while below $1518.
00:DB31  16  16   SEP #$20          ; Return byte A while retaining word indices.
00:DB33   8  16   LDA #$01          ; Nonzero reports exhaustion.
00:DB35   8  16   RTL
```

### 00:DAFF

Report an available projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set byte A and Z with word X intact.
00:DB01   8  16   RTL               ; Return the child address in X.
```

### 00:DB67

Clear selected words on release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear occupancy and primary phase.
00:DB6B  16   8   STZ $02           ; Clear movement phase and its entry latch.
00:DB6D  16   8   STZ $0E           ; Clear status and script flags.
00:DB6F  16   8   STZ $2C           ; Also clear the auxiliary word at +$2C.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL               ; Return through the original long-call bridge.
```

### 00:D859

Camera-relative display gate for launch and ordinary movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Subtract camera X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Test biased X against 320.
00:D868  16   8   BCS $00:D879      ; A miss skips the Y test.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Subtract camera Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Test biased Y against 256.
00:D877  16   8   BCC $00:D87E      ; The accepted intervals are X from -32 to 287 and Y from -16 to 239.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; A miss writes zero status. The next ordinary handler visit can release the slot.
00:D87D   8   8   RTL
```

### 00:D87E

Mark the projectile in range and select submission by control byte.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Store $81. Clearing the high bit on the next normal dispatch leaves one.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Load the display control.
00:D888   8   8   BPL $00:D88C      ; Nonnegative means direct offset.
00:D88A   8   8   LDX #$0A          ; Negative uses offset ten.
00:D88C   8   8   JMP ($D88F,X)     ; Control two uses the second word.
```

### 08:D752

First contact filter and player overlap call.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Use word X for the candidate address.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Zero +$27 diverts to another service branch.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Zero status bypasses the test.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A nonzero global suppresses this contact.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Nonzero selects an alternative candidate.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777      ; The second nonzero status does the same.
08:D76B   8  16   LDX #$09D8        ; Select the player record at $09D8.
08:D76E   8  16   JSL $08D865       ; Test for overlap.
08:D772   8  16   BCC $08:D795      ; Clear carry leaves without hit processing.
08:D774   8  16   JMP $D963         ; Continue through the hit response.
```

### 08:D777

Alternate contact candidate.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; Require active +$00 at $0CC8.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795      ; An active gate at $0CF8 skips contact.
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865       ; Test overlap against $0CC8.
08:D788   8  16   BCC $08:D795      ; Clear carry takes the no-contact exit.
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; The alternate record ID determines the response.
08:D78F   8  16   JMP $DA72         ; Nonzero uses a separate response.
```

### 08:D792

Alternate response for a zero ID.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Tail-transfer to the zero-ID response.
```

### 04:ACA9

Dispatch the combat action in the Magna Centipede body.

```asm
; Source    M   X   Instruction       Interpretation
04:ACA9   8   8   LDX $02           ; X receives the even body action byte.
04:ACAB   8   8   JSR ($AD69,X)     ; The fifth word is the volley action.
```

### 04:AED5

Arm the volley on the first body visit.

```asm
; Source    M   X   Instruction       Interpretation
04:AED5   8   8   LDX $03
04:AED7   8   8   BNE $04:AEE3      ; Nonzero subphase selects the marker test.
04:AED9   8   8   INC $03           ; Change the latch before calling the parent helper.
04:AEDB   8   8   JSR $B399         ; Parent setup.
04:AEDE   8   8   LDA #$06
04:AEE0   8   8   JMP $B352         ; Transfer to the linked selector with animation six.
```

### 04:B38F

Set a new combat action.

```asm
; Source    M   X   Instruction       Interpretation
04:B38F   8   8   STA $02           ; Store the chosen action.
04:B391   8   8   STZ $03           ; Clear its local entry latch.
04:B393   8   8   RTS
```

### 04:B394

Parent continuation with or without a volley.

```asm
; Source    M   X   Instruction       Interpretation
04:B394   8   8   JSL $08C673       ; Advance the body script.
04:B398   8   8   RTS               ; Return to the combat dispatch.
```

### 00:D9AF

Advance signed fixed-point velocity into the three-byte coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save the current mode.
00:D9B0   8   8   REP #$21          ; Widen A and clear carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Store X fraction and low integer byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Positive velocity uses zero extension.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Propagate sign and carry into the high X byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract the vertical velocity.
00:D9CC  16   8   STA $07           ; Store Y fraction and low integer byte.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Start the sign extension at zero.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; A nonnegative velocity needs no change.
00:D9D7   8   8   DEC $0000         ; Use $FF for negative velocity.
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Propagate sign and borrow into high Y.
00:D9E1   8   8   PLP               ; Restore the caller flags.
```

### 00:D9E2

Finish the projectile movement call.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return to the script advance for this caller.
```

### 08:D795

Return without contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore byte indices.
08:D797   8   8   LDA #$00          ; Return zero.
08:D799   8   8   RTL               ; The projectile proceeds to display submission.
```

### 00:D8C5

Control-two display queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D8C5   8   8   LDA $00EA
00:D8C8   8   8   CMP #$20          ; Compare the queue count with 32.
00:D8CA   8   8   BCS $00:D8D9      ; A full queue returns without undoing the $81 status already stored.
00:D8CC   8   8   ASL A             ; Double the count to address a word pointer.
00:D8CD   8   8   TAX
00:D8CE   8   8   REP #$20
00:D8D0  16   8   TDC
00:D8D1  16   8   STA $0780,X       ; Store the record base from D.
00:D8D4  16   8   SEP #$20
00:D8D6   8   8   INC $00EA         ; Increment the queue length.
00:D8D9   8   8   RTL               ; Return via the bridge.
```

### 00:CCF5

ROM source of the second relocated Cx4 entry.

Executed from `7E:2683` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF5  7E:2683   8   8   BRL $00:CD47      ; BRL reaches $00:CD47 in source coordinates. The runtime copy at $7E:2683 reaches $7E:26D5.
```

### 00:CD47

ROM source of the copied Cx4 command wrapper.

Executed from `7E:26D5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD47  7E:26D5   8   8   PHA               ; Save A across the initial busy test.
00:CD48  7E:26D6   8   8   LDA $007F5E
00:CD4C  7E:26DA   8   8   AND #$40
00:CD4E  7E:26DC   8   8   BNE $00:CD48      ; Wait while bit six is set.
00:CD50  7E:26DE   8   8   PLA
00:CD51  7E:26DF   8   8   STA $007F4D       ; Write the saved argument two to $00:7F4D.
00:CD55  7E:26E3   8   8   LDA #$00
00:CD57  7E:26E5   8   8   STA $007F4E       ; Clear the companion byte.
00:CD5B  7E:26E9   8   8   LDA $0000C3
00:CD5F  7E:26ED   8   8   AND #$01
00:CD61  7E:26EF   8   8   STA $004200       ; Temporarily apply only bit zero of the control shadow.
00:CD65  7E:26F3   8   8   TYA
00:CD66  7E:26F4   8   8   STA $007F4F       ; Y supplies command $10 or $1F.
00:CD6A  7E:26F8   8   8   LDA $007F5E
00:CD6E  7E:26FC   8   8   AND #$40
00:CD70  7E:26FE   8   8   BNE $00:CD6A      ; Wait again for busy to clear.
00:CD72  7E:2700   8   8   LDA $0000C3
00:CD76  7E:2704   8   8   STA $4200         ; Restore the control shadow.
00:CD79  7E:2707   8   8   RTL               ; Return to the command caller.
```

### 08:D865

Reject a missing projectile contact descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Load the local offset as a word.
08:D868   8  16   BNE $08:D86D      ; A supplied descriptor continues.
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; Zero reports no overlap.
08:D86C   8  16   RTL
```

### 08:D86D

Require a second descriptor from the candidate record.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Read candidate +$20.
08:D870   8  16   BNE $08:D875      ; Both offsets are present on the taken branch.
08:D872   8  16   PLY
08:D873   8  16   CLC               ; Missing counterpart clears carry.
08:D874   8  16   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `tools/parity/native_dispatch.py`
- `docs/parity/native-code/x2/x2-actor-blecker.md`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/bosses/review/magna-centipede/Contact.md`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeProjectile.cs`
- `XSharp.Tests/X2MagnaCentipedeProjectileTests.cs`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`

## Open questions

- The managed projectile samples at pre-increment ages 11 through 91. This matches movement visits ten through ninety. At exact heading equality the ROM reissues projection while the managed controller retains its components. The angle stays unchanged in both. Whether this extra Cx4 operation has an observable effect is untested.
- The managed constructor starts both coordinate fractions at zero. The native allocation, coordinate copy and release shown here leave them unwritten. Existing slot contents and the bit-zero condition at $04:CF29 require a live trace. No actual stall is claimed.
- The normal DBR $06 interpretation is consistent with $00:8038 through $00:803B. Cx4 command setup and polling were checked statically. Chip rounding, collision responses beyond the first candidate gates, and real-time slot pressure remain unmeasured. No gameplay or managed tests ran.
