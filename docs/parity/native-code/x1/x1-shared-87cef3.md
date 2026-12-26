# X1 — Two capsule pulse directions and the delayed period change

X1 USA v1.0, $87:CEF3 at headerless file offset $03CEF3. Both nonterminal acquisition steps jump to this palette clock with M8/X8 and D on the capsule. An expiry reloads the old period before changing the period on every third pulse. The ordinary sequence makes 163 pulse requests in 254 eligible charge visits and 26 in 127 eligible receding visits. Neither terminal visit runs the clock. Receding visit 128 makes two separate restoration calls. These are scheduled visits, with no inference about display frames.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | Outer substep. Four charges, six recedes, eight waits after the last receding update. | `87:CD2A`, `87:CD54`, `87:CD76` |
| Actor direct page | +$33 | 1 | Outer visit counter. The charge and recede expiry paths both omit $CEF3. | `87:CD2E`, `87:CD4E`, `87:CD58`, `87:CD70`, `87:CD7A` |
| Actor direct page | +$37 | 1 | Live visits until a pulse, initially eight. Reload from the current period. | `87:CD34`, `87:CEF3`, `87:CEF9` |
| Actor direct page | +$38 | 1 | Period in eligible visits. Three requests trigger a change, within 1..8 for valid input. | `87:CD32`, `87:CEF7`, `87:CF2C`, `87:CF35` |
| Actor direct page | +$39 | 1 | Modulo-four frame, initially zero. Request order $0162, $0164, $0166, $0160. | `87:CD3A`, `87:CF0E`, `87:CF13` |
| Actor direct page | +$3A | 1 | Pulses remaining until the next period adjustment. Reload three on expiry. | `87:CD38`, `87:CEFB`, `87:CF01` |
| Program directory in DBR $86 | $8293..$829A | 8 | Four little-endian program words reached through the selector. Three distinct destinations. | `82:8021`, `82:8026` |
| Low WRAM | $0BDB | 1 | Current weapon. Only its low byte contributes to the second restoration. | `87:CD85`, `87:CD88` |
| Actor direct page | +$20 | 2 | Contact pointer in DBR $86. Its bounded increment clears carry before dispatch. | `87:CB44`, `87:CFE1`, `87:CFE7` |
| Actor direct page | +$34 | 1 | Particle growth stage 1..7. Reload uses the old value. | `87:CD46`, `87:CE5D`, `87:CEB9`, `87:CEC6` |
| Actor direct page | +$35 | 1 | Particle interval. At receding visit 127 the stage is one, so expiry reloads eight before visit 128. | `87:CD42`, `87:CE56`, `87:CE5F` |
| Actor direct page | +$36 | 1 | Growth countdown. Initially eight, reloaded to three in charge or one in recede. | `87:CD3E`, `87:CE61`, `87:CEBD`, `87:CECA` |
| Low WRAM | $0BD4 | 1 | Player contact bits 7 and 6. The marker service restores P regardless of those bits. | `84:9A10`, `84:9A15`, `84:9A1F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:CD4C` | `53 CE` | `87` | `87:CE53` | `87:CD4B` | Charge particle pass. |
| `87:CD64` | `CD CE` | `87` | `87:CECD` | `87:CD63` | Incoming overlay attempt. |
| `87:CD69` | `F3 CE` | `87` | `87:CEF3` | `87:CD68` | Charge tail, X zero. |
| `87:CD6E` | `53 CE` | `87` | `87:CE53` | `87:CD6D` | Receding particle pass. |
| `87:CD82` | `11 80 82` | encoded | `82:8011` | `87:CD81` | Beam restoration. |
| `87:CD90` | `11 80 82` | encoded | `82:8011` | `87:CD8F` | Player restoration. |
| `87:CD99` | `F3 CE` | `87` | `87:CEF3` | `87:CD98` | Receding tail, X one. |
| `87:CF07` | `2F CF` | `87` | `87:CF2F` | `87:CF06` | Adjust toward period eight. |
| `87:CF0C` | `26 CF` | `87` | `87:CF26` | `87:CF0B` | Adjust toward period one. |
| `87:CF20` | `11 80 82` | encoded | `82:8011` | `87:CF1F` | Pulse selector in word Y. |
| `86:8293` | `B3 86` | `86` | `86:86B3` | `82:8021` | Frame 0, byte selector $0160. |
| `86:8295` | `BC 86` | `86` | `86:86BC` | `82:8021` | Frame 1, byte selector $0162. |
| `86:8297` | `C5 86` | `86` | `86:86C5` | `82:8021` | Frame 2, byte selector $0164. |
| `86:8299` | `BC 86` | `86` | `86:86BC` | `82:8021` | Frame 3, byte selector $0166. |
| `87:CE95` | `86 90 84` | encoded | `84:9086` | `87:CE94` | Particle horizontal offset. |
| `87:CED1` | `21 83 82` | encoded | `82:8321` | `87:CED0` | First free regular enemy record. |
| `87:CEEB` | `62 D3` | `86` | `86:D362` | `87:CEEA` | Stage-indexed overlay subtype bytes. |
| `87:CB47` | `D0 D7 82` | encoded | `82:D7D0` | `87:CB46` | Solid contact with the first descriptor. |
| `87:CB4B` | `E1 CF` | `87` | `87:CFE1` | `87:CB4A` | Carry-producing descriptor adjustment. |
| `87:CB4E` | `02 9A 84` | encoded | `84:9A02` | `87:CB4D` | Status-preserving marker test. |
| `84:9A09` | `0E 9C 84` | encoded | `84:9C0E` | `84:9A08` | Player overlap. |
| `87:CE6B` | `B3 CE` | `87` | `87:CEB3` | `87:CE6A` | Charge growth. |
| `87:CE70` | `C0 CE` | `87` | `87:CEC0` | `87:CE6F` | Receding growth. |
| `87:CE78` | `D3 82 82` | encoded | `82:82D3` | `87:CE77` | First free small effect slot. |
| `87:CB68` | `B2 CC` | `87` | `87:CCB2` | `87:CB55` | Acquisition substate eight. |
| `87:CCBB` | `49 CD` | `87` | `87:CD49` | `87:CCB4` | Charge substep four. |
| `87:CCBD` | `6B CD` | `87` | `87:CD6B` | `87:CCB4` | Receding substep six. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:CD24

Warmup expiry sets initial conditions. The separate particle clocks share neither the palette period nor its countdown.

```asm
; Source    M   X   Instruction       Interpretation
87:CD24   8   8   DEC $33
87:CD26   8   8   BNE $87:CD48      ; Return early until the outer timer reaches zero.
87:CD28   8   8   LDA #$04
87:CD2A   8   8   STA $03           ; Start substep four with 255 visits remaining.
87:CD2C   8   8   LDA #$FF
87:CD2E   8   8   STA $33
87:CD30   8   8   LDA #$08
87:CD32   8   8   STA $38           ; Initialize the period and its active countdown to eight.
87:CD34   8   8   STA $37
87:CD36   8   8   LDA #$03
87:CD38   8   8   STA $3A           ; A group contains three pulses.
87:CD3A   8   8   STZ $39           ; Frame starts at zero. The first request will use frame one.
87:CD3C   8   8   LDA #$08
87:CD3E   8   8   STA $36           ; The neighboring particle fields are held at +$34..+$36.
87:CD40   8   8   LDA #$08
87:CD42   8   8   STA $35
87:CD44   8   8   LDA #$01
87:CD46   8   8   STA $34
87:CD48   8   8   RTS
```

### 87:CD49

Charge. The particle pass precedes the outer timer decrement even on visit 255.

```asm
; Source    M   X   Instruction       Interpretation
87:CD49   8   8   LDA #$00
87:CD4B   8   8   JSR $CE53         ; Pass direction zero to the separate particle clock.
87:CD4E   8   8   DEC $33
87:CD50   8   8   BNE $87:CD5B      ; Only a nonzero result reaches the pulse tail.
87:CD52   8   8   LDA #$06
87:CD54   8   8   STA $03           ; Switch to substep six with 128 visits. Keep all four palette fields.
87:CD56   8   8   LDA #$80
87:CD58   8   8   STA $33
87:CD5A   8   8   RTS
```

### 87:CD5B

An incoming overlay attempt does not consume the pulse opportunity.

```asm
; Source    M   X   Instruction       Interpretation
87:CD5B   8   8   LDA $33
87:CD5D   8   8   CMP #$14          ; Visit 235 leaves 20 counts.
87:CD5F   8   8   BNE $87:CD66
87:CD61   8   8   LDA #$00
87:CD63   8   8   JSR $CECD         ; Request an overlay with selector zero before loading X.
87:CD66   8   8   LDX #$00          ; X = 0 accelerates the pulse clock.
87:CD68   8   8   JMP $CEF3         ; Tail jump. The palette helper returns directly to the dispatch caller.
```

### 87:CD6B

Recede. On expiry the two restoration requests bypass the ordinary clock.

```asm
; Source    M   X   Instruction       Interpretation
87:CD6B   8   8   LDA #$01
87:CD6D   8   8   JSR $CE53         ; Particle direction one.
87:CD70   8   8   DEC $33
87:CD72   8   8   BNE $87:CD96      ; Visits 1..127 use the other tail jump.
87:CD74   8   8   LDA #$08
87:CD76   8   8   STA $03           ; Start the 30-visit wait.
87:CD78   8   8   LDA #$1E
87:CD7A   8   8   STA $33
87:CD7C   8   8   REP #$30
87:CD7E  16  16   LDY #$0160
87:CD81  16  16   JSL $828011       ; First restore with $0160. The service preserves incoming P.
87:CD85  16  16   LDA $0BDB
87:CD88  16  16   AND #$00FF
87:CD8B  16  16   ADC #$0100        ; Second selector is $0100 plus weapon plus incoming C. REP #$30 did not clear carry.
87:CD8E  16  16   TAY
87:CD8F  16  16   JSL $828011
87:CD93  16  16   SEP #$30          ; Restore byte widths.
87:CD95   8   8   RTS
```

### 87:CD96

Receding tail.

```asm
; Source    M   X   Instruction       Interpretation
87:CD96   8   8   LDX #$01          ; X = 1 slows the clock.
87:CD98   8   8   JMP $CEF3         ; Transfer to the same byte-mode entry as charge.
```

### 87:CEF3

Palette countdown. No incoming A, carry or status flags select the path.

```asm
; Source    M   X   Instruction       Interpretation
87:CEF3   8   8   DEC $37           ; Decrement the live countdown as an unsigned byte. An invalid zero wraps to $FF.
87:CEF5   8   8   BNE $87:CF25      ; When still nonzero, return with A, X, Y, C and V unchanged. N/Z reflect the decrement.
87:CEF7   8   8   LDA $38
87:CEF9   8   8   STA $37           ; Copy the old period before any adjustment.
87:CEFB   8   8   DEC $3A           ; Only an expired countdown decrements the pulse group.
87:CEFD   8   8   BNE $87:CF0E      ; A partial group still requests the next palette frame.
87:CEFF   8   8   LDA #$03
87:CF01   8   8   STA $3A           ; Reset the group on its third pulse.
87:CF03   8   8   TXA
87:CF04   8   8   BEQ $87:CF0B      ; X zero chooses charge. Every nonzero X takes the increase path.
87:CF06   8   8   JSR $CF2F         ; Raise the future period by one unless already eight.
87:CF09   8   8   BRA $87:CF0E
```

### 87:CF0B

Charge adjustment.

```asm
; Source    M   X   Instruction       Interpretation
87:CF0B   8   8   JSR $CF26         ; Lower the future period by one unless already one.
```

### 87:CF0E

Every pulse advances the frame modulo four and issues a wide Y selector.

```asm
; Source    M   X   Instruction       Interpretation
87:CF0E   8   8   LDA $39
87:CF10   8   8   INC A             ; Increment before using the index.
87:CF11   8   8   AND #$03
87:CF13   8   8   STA $39           ; Store the frame masked to 0..3.
87:CF15   8   8   REP #$31          ; Select word A and indices and clear C. Mask away the previous hidden byte.
87:CF17  16  16   AND #$00FF
87:CF1A  16  16   ASL A             ; Doubling a 0..3 index also leaves C clear.
87:CF1B  16  16   ADC #$0160        ; In binary mode the resulting selector is $0160 + 2*frame. N, V, Z and C clear.
87:CF1E  16  16   TAY
87:CF1F  16  16   JSL $828011       ; Call the ordinary DBR $86 loader. It restores P and D but uses A, X and Y as scratch.
87:CF23  16  16   SEP #$30          ; Return to byte widths, truncating the loader's indices.
87:CF25   8   8   RTS               ; RTS for both tails. Only the sending path establishes the clear arithmetic flags.
```

### 87:CF26

Charge period adjustment.

```asm
; Source    M   X   Instruction       Interpretation
87:CF26   8   8   LDA $38
87:CF28   8   8   CMP #$01
87:CF2A   8   8   BEQ $87:CF2E      ; An equality test holds period one. The code assumes the input period is valid.
87:CF2C   8   8   DEC $38           ; The live countdown is already reloaded, so this decrease affects a later reload.
87:CF2E   8   8   RTS
```

### 87:CF2F

Receding period adjustment.

```asm
; Source    M   X   Instruction       Interpretation
87:CF2F   8   8   LDA $38
87:CF31   8   8   CMP #$08
87:CF33   8   8   BEQ $87:CF37      ; Hold period eight by equality.
87:CF35   8   8   INC $38           ; Only the saved period increases.
87:CF37   8   8   RTS
```

### 82:8021

The ordinary loader splits the word at DBR:$8133+Y. See x1-service-828011 for the row loop.

```asm
; Source    M   X   Instruction       Interpretation
82:8021   8  16   LDA $8133,Y       ; Index by a byte displacement. Low byte of the program pointer.
82:8024   8  16   STA $10
82:8026   8  16   LDA $8134,Y       ; Adjacent high byte. $0162 and $0166 alias the same program.
82:8029   8  16   STA $11
```

### 87:CB3B

Carry before the acquisition dispatch. Start at the second contact check in the active capsule path.

```asm
; Source    M   X   Instruction       Interpretation
87:CB3B  16   8   LDA $0F
87:CB3D  16   8   AND #$000F        ; Keep only the low nibble of the current marker.
87:CB40  16   8   CLC
87:CB41  16   8   ADC #$D31A        ; With C clear, select $D31A..$D329 in DBR $86.
87:CB44  16   8   STA $20
87:CB46  16   8   JSL $82D7D0       ; The solid contact helper preserves P and does not write +$20. See x1-actor-lift-cannon.
87:CB4A  16   8   JSR $CFE1         ; Increment the descriptor by $10. The sum is below $10000 for all 16 inputs.
87:CB4D  16   8   JSL $849A02       ; The player contact marker service preserves that clear C through PHP and PLP.
87:CB51  16   8   SEP #$20          ; Set only M. Neither LDX nor the indexed JSR changes C.
87:CB53   8   8   LDX $02
87:CB55   8   8   JSR ($CB60,X)     ; Substate eight calls $CCB2.
```

### 87:CFE1

Advance the descriptor to the second box.

```asm
; Source    M   X   Instruction       Interpretation
87:CFE1  16   8   LDA $20
87:CFE3  16   8   CLC               ; Independent of prior service flags.
87:CFE4  16   8   ADC #$0010        ; $D31A..$D329 becomes $D32A..$D339 with C clear in binary mode.
87:CFE7  16   8   STA $20           ; Store the descriptor in the same actor.
87:CFE9  16   8   RTS
```

### 84:9A02

Player contact marker service. On entry M16/X8 from the capsule.

```asm
; Source    M   X   Instruction       Interpretation
84:9A02  16   8   PHP               ; Save the incoming status including C.
84:9A03  16   8   REP #$10
84:9A05  16  16   LDX #$0BA8        ; Use X = $0BA8 to select the player.
84:9A08  16  16   JSL $849C0E       ; A successful check returns M8/X16. The no-descriptor exit can retain M16.
```

### 84:9A0C

Contact hit path, with the miss branch shown in the same widths. BCC and PLP have fixed instruction lengths.

```asm
; Source    M   X   Instruction       Interpretation
84:9A0C   8  16   BCC $84:9A22      ; A miss branches directly to status restoration.
84:9A0E   8  16   LDA #$80
84:9A10   8  16   TSB $0BD4         ; Set bit 7 of the player contact mask.
84:9A13   8  16   LDA #$40
84:9A15   8  16   TSB $0BD4         ; Set bit 6 too.
84:9A18   8  16   LDY $0000
84:9A1B   8  16   BPL $84:9A22      ; Keep bit 6 for nonnegative signed X overlap.
84:9A1D   8  16   LDA #$40
84:9A1F   8  16   TRB $0BD4         ; Clear it for a negative overlap.
84:9A22   8  16   PLP               ; Return the caller's original carry independently of the overlap result.
```

### 84:9A23

Back to the active capsule.

```asm
; Source    M   X   Instruction       Interpretation
84:9A23  16   8   RTL               ; Status restored to M16/X8 here.
```

### 87:CCB2

Acquisition selector preserves dispatch carry.

```asm
; Source    M   X   Instruction       Interpretation
87:CCB2   8   8   LDX $03           ; Substep six takes the $CD6B path. This LDX changes only N/Z.
87:CCB4   8   8   JMP ($CCB7,X)     ; The JMP pushes nothing and preserves C.
```

### 87:CE53

Particle interval preceding each pulse. When the countdown is nonzero the early return keeps the dispatch carry.

```asm
; Source    M   X   Instruction       Interpretation
87:CE53   8   8   STA $0000         ; Store the direction byte without changing flags.
87:CE56   8   8   DEC $35           ; The ordinary last receding visit enters with +$35 = 8, leaving seven.
87:CE58   8   8   BNE $87:CEB2      ; A nonzero count returns directly with unchanged C.
87:CE5A   8   8   LDA #$09
87:CE5C   8   8   SEC
87:CE5D   8   8   SBC $34           ; Expired counts reload with 9 minus the old growth value.
87:CE5F   8   8   STA $35
87:CE61   8   8   DEC $36           ; Only an expired interval decrements the growth counter.
87:CE63   8   8   BNE $87:CE72
87:CE65   8   8   LDA $0000
87:CE68   8   8   BNE $87:CE6F      ; Choose the growth adjustment before any particle allocation.
87:CE6A   8   8   JSR $CEB3         ; Charge moves toward stage seven.
87:CE6D   8   8   BRA $87:CE72
```

### 87:CE6F

Recede adjustment.

```asm
; Source    M   X   Instruction       Interpretation
87:CE6F   8   8   JSR $CEC0         ; Move toward stage one.
```

### 87:CE72

Pool pressure cannot change the completed countdown writes.

```asm
; Source    M   X   Instruction       Interpretation
87:CE72   8   8   REP #$10
87:CE74   8  16   LDY #$0003        ; Up to four particle requests.
87:CE77   8  16   JSL $8282D3       ; Only successful allocations reach RNG. The remaining stores target children and low scratch, per the earlier acquisition receipt.
87:CE7B   8  16   BNE $87:CEB0      ; Failure ends this burst with the same local countdown values.
```

### 87:CE7D

Successful particle claim in the early acquisition receipt.

```asm
; Source    M   X   Instruction       Interpretation
87:CE7D   8  16   INC $0000,X       ; Reserve the small effect before drawing.
87:CE80   8  16   LDA #$37
87:CE82   8  16   STA $000A,X       ; Child ID $37.
87:CE85   8  16   LDA $34
87:CE87   8  16   STA $000B,X       ; Copy the current growth stage.
87:CE8A   8  16   REP #$21
87:CE8C  16  16   LDA $08
87:CE8E  16  16   ADC #$FFE8
87:CE91  16  16   STA $0008,X       ; Child integer Y is owner Y minus 24.
87:CE94  16  16   JSL $849086       ; One RNG advance per successful slot.
87:CE98  16  16   AND #$001F
87:CE9B  16  16   STA $0000         ; Replace the old direction in global scratch with an offset 0..31.
87:CE9E  16  16   LDA $05
87:CEA0  16  16   CLC
87:CEA1  16  16   ADC #$FFF0
87:CEA4  16  16   CLC
87:CEA5  16  16   ADC $0000
87:CEA8  16  16   STA $0005,X       ; Child integer X spans owner X minus 16 through owner X plus 15.
87:CEAB  16  16   SEP #$20
87:CEAD   8  16   DEY
87:CEAE   8  16   BPL $87:CE77      ; Return to the allocator until four children or a failed request.
```

### 87:CEB0

Particle service exits.

```asm
; Source    M   X   Instruction       Interpretation
87:CEB0   8   8   SEP #$10          ; Normalize indices after the burst.
87:CEB2   8   8   RTS               ; The nonexpired interval jumps directly here, preserving C.
```

### 87:CEB3

Charge particle growth.

```asm
; Source    M   X   Instruction       Interpretation
87:CEB3   8   8   LDA $34
87:CEB5   8   8   CMP #$07
87:CEB7   8   8   BEQ $87:CEBB      ; Increase up to seven, then hold.
87:CEB9   8   8   INC $34
87:CEBB   8   8   LDA #$03
87:CEBD   8   8   STA $36           ; Three further expiries until the next adjustment.
87:CEBF   8   8   RTS
```

### 87:CEC0

Receding particle growth.

```asm
; Source    M   X   Instruction       Interpretation
87:CEC0   8   8   LDA $34
87:CEC2   8   8   CMP #$01
87:CEC4   8   8   BEQ $87:CEC8      ; Only decrease above the valid minimum one.
87:CEC6   8   8   DEC $34
87:CEC8   8   8   LDA #$01
87:CECA   8   8   STA $36           ; Readjust on the next interval expiry.
87:CECC   8   8   RTS
```

### 87:CECD

Overlay on charge visit 235. A low zero comes from $87:CD61.

```asm
; Source    M   X   Instruction       Interpretation
87:CECD   8   8   STA $0000         ; Save the overlay direction.
87:CED0   8   8   JSL $828321       ; Search the 15 regular enemy slots independently of the small particle pool.
```

### 87:CED4

Overlay admission returns in byte mode on both outcomes.

```asm
; Source    M   X   Instruction       Interpretation
87:CED4   8  16   BNE $87:CEF0      ; Failure skips all child writes.
87:CED6   8  16   INC $0000,X
87:CED9   8  16   LDA #$4E
87:CEDB   8  16   STA $000A,X       ; Set child $4E.
87:CEDE   8  16   LDA $0000
87:CEE1   8  16   STA $0003,X       ; Use the saved direction as the child's substep.
87:CEE4   8  16   LDA $1F7A
87:CEE7   8  16   AND #$FF
87:CEE9   8  16   TAY               ; The successful zero-word allocation left hidden B zero, so word Y contains the stage byte.
87:CEEA   8  16   LDA $D362,Y       ; Read one subtype byte at DBR $86 plus the stage displacement.
87:CEED   8  16   STA $000B,X
87:CEF0   8  16   SEP #$10          ; Return to byte indices before loading X for the pulse.
87:CEF2   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-4e.md`
- `docs/parity/native-code/x1/x1-service-828011.md`
- `docs/parity/native-code/x1/x1-actor-lift-cannon.md`
- `docs/parity/x1-capsule-acquisition.md`
- `docs/parity/x1-capsule-acquisition-source.json`
- `docs/parity/x2-capsule-world.md`
- `XSharp/Engine/Players/ArmorCapsulePulseClock.cs`
- `XSharp/Engine/Players/X1ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/X1ArmorCapsulePulseControl.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/X3ArmorCapsulePulseControl.cs`
- `XSharp.Tests/X1CapsuleAcquisitionTests.cs`
- `tools/parity/test_x1_shared_queue.py`

## Open questions

- Regression case. Charge visits 8, 16 and 24 issue $0162, $0164 and $0166. Visit 24 leaves countdown eight and period seven. The next pulse is visit 32, then 39. The receding count carries over from charge. The first two receding visits both issue requests.
- ArmorCapsulePulseClock.Palette and X1ArmorCapsuleAcquisitionControl implement this order and the $0160 base. X2 and ordinary X3 use $0162, enhanced X3 uses $00D6. The fixed recede count applies to X1 and X2. X3 observes the child state.
- Reuse the existing acquisition receipt and tests for particles and overlay ownership. The normal initialized path resolves the carry question in x1-service-828011. The descriptor addition clears C and the final particle interval returns early, so restoration uses $0100 + weapon. Altered counters or another entry can change that argument. Live shadow-buffer transfer timing is unmeasured.
