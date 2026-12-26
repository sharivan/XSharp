# X1 — Paired moving platforms in the stage 12 Sigma sequence

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No direct type 3 placement uses $6B. The stage 12 type 3 record for $65 at index 1, parameter zero and position (128,176), reaches a directory with a state that requests two $6B regular actors, first parameter $00 then $80. These occupy opposite sides, use opposite traversal directions, carry the player, respond to independent command bytes, emit actor $30 in a different pool and enter a two-impact fall on the shared defeat signal. The pairing fits the Wolf Sigma hand platforms. The direct evidence is the $65 controller and its late-phase coordination. The same parent continues through command and defeat states. The scan probe enters $88:E53F at file $04653F. A lower-address hand sees a fresh request one visit later but can release its owner on the same scan as the animation marker.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$01 | 1 | Primary byte offset 0, 2, 4, 6, 8 or 10. The two idle offsets alias. | `88:E53F`, `88:E584`, `88:E5C9`, `88:E5F1`, `88:E831` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$02 | 1 | Even byte offset into the active substate table. Seven entries for travel and four each for stationary action and defeat. | `88:E5F8`, `88:E716`, `88:E774` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$0B | 1 | Parameter sign selects left ($80) or right ($00), phase direction and command acknowledgment byte. | `88:CAB6`, `88:CAC9`, `88:E558`, `88:E59F`, `88:E5BE`, `88:E706` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$1A | 4 | Signed 8.8 horizontal then upward speed. The outbound vector is doubled, the return uses the original magnitude. | `88:E631`, `88:E637`, `88:E69E`, `88:E6A3`, `88:E7BA` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$20 | 2 | Descriptor pointer in DBR $86. Three successive choices select rider, secondary flag and regular contact handling. | `88:E80C`, `88:E815`, `88:E81E` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$2C | 1 | Prior rider marker. Initialization clears it and the $84:AB77 service consumes it before testing contact again. | `88:E576`, `88:E80E` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$35 | 2 | Integer orbit center X, 214 for the first allocation and 42 for the second. | `88:E569`, `88:E85D` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$37 | 1 | Phase masked to 0 through 31. Only the idle branch advances it, once per even global counter. | `88:E574`, `88:E5A3`, `88:E5A7`, `88:E5AB`, `88:E841` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$38 | 1 | Byte countdown for outward travel, the 60-visit hold or the 120-visit final wait. | `88:E65E`, `88:E667`, `88:E671`, `88:E7D6`, `88:E7DC` |
| Regular $6B record at $0E68 + $40 * i, 0 <= i < 15 | +$39 | 4 | Latched player integer X and Y at departure. Travel uses the chosen vector without retargeting each step. | `88:E63C`, `88:E644` |
| Shared WRAM | $1F3F | 1 | Bit 7 signals defeat, read in the common interactive tail. | `88:CBF6`, `88:E822`, `88:E825` |
| Shared WRAM | $1F40 | 2 | Two independent byte commands, right then left. Parent polls both as one word. | `88:CC55`, `88:CC8E`, `88:E5D0`, `88:E5C2`, `88:E710`, `88:E70A` |
| Shared WRAM | $1F43 | 1 | Nonzero enables a random selection only in the absence of a command for this side. | `88:CBAE`, `88:CC02`, `88:E5DE` |
| ROM in DBR $86 | $EE37 | 128 | 32 directional pairs of signed 8.8 words at four-byte stride. The direction helper maps to indices 0 through 31. | `88:E62D`, `88:E633`, `88:E69B`, `88:E6A0` |
| ROM in DBR $86 | $EEB7 | 128 | 32 orbit pairs at four-byte stride. Components span -512 through 512. The high byte after multiplication by eight gives signed offsets -16 through 16 pixels. | `88:E848`, `88:E862` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9C9` | `DE FB` | `80` | `80:FBDE` | `80:D55A` | Bridge selected by the two-byte entry in bank $80. |
| `80:FBDF` | `3F E5 88` | encoded | `88:E53F` | `80:FBDE` | Long operand of the bridge JSL. |
| `80:F9BD` | `C0 FB` | `80` | `80:FBC0` | `80:D55A` | Regular-pool selector $65, placed on stage 12. |
| `80:FBC1` | `B2 C3 88` | encoded | `88:C3B2` | `80:FBC0` | Parent controller containing the pair constructor. |
| `88:C3C3` | `36 CA` | `88` | `88:CA36` | `88:C3B4` | Construction gate. |
| `88:C3C5` | `D1 CA` | `88` | `88:CAD1` | `88:C3B4` | Transition sequence. |
| `88:C3C7` | `C6 CB` | `88` | `88:CBC6` | `88:C3B4` | Command and defeat checks. |
| `88:C3C9` | `30 CD` | `88` | `88:CD30` | `88:C3B4` | Defeat continuation. |
| `88:CC39` | `41 CC` | `88` | `88:CC41` | `88:CBCE` | Parent command chooser. |
| `88:CC3B` | `8C CC` | `88` | `88:CC8C` | `88:CBCE` | Parent waits for both request bytes to clear. |
| `88:E544` | `50 E5` | `88` | `88:E550` | `88:E541` | Byte offset $00. Initialize. |
| `88:E546` | `98 E5` | `88` | `88:E598` | `88:E541` | Byte offset $02. Orbit before the first attack. |
| `88:E548` | `98 E5` | `88` | `88:E598` | `88:E541` | Byte offset $04. Orbit after an attack. |
| `88:E54A` | `F8 E5` | `88` | `88:E5F8` | `88:E541` | Byte offset $06. Commanded excursion. |
| `88:E54C` | `16 E7` | `88` | `88:E716` | `88:E541` | Byte offset $08. Independent in-place action. |
| `88:E54E` | `74 E7` | `88` | `88:E774` | `88:E541` | Byte offset $0A. Defeat and fall. |
| `88:E5FD` | `0B E6` | `88` | `88:E60B` | `88:E5FA` | Byte offset $00. Prepare. |
| `88:E5FF` | `18 E6` | `88` | `88:E618` | `88:E5FA` | Byte offset $02. Aim. |
| `88:E601` | `63 E6` | `88` | `88:E663` | `88:E5FA` | Byte offset $04. Travel. |
| `88:E603` | `76 E6` | `88` | `88:E676` | `88:E5FA` | Byte offset $06. Hold. |
| `88:E605` | `81 E6` | `88` | `88:E681` | `88:E5FA` | Byte offset $08. Return. |
| `88:E607` | `DA E6` | `88` | `88:E6DA` | `88:E5FA` | Byte offset $0A. Emit. |
| `88:E609` | `F2 E6` | `88` | `88:E6F2` | `88:E5FA` | Byte offset $0C. Acknowledge. |
| `88:E71B` | `23 E7` | `88` | `88:E723` | `88:E718` | Byte offset $00. Start. |
| `88:E71D` | `30 E7` | `88` | `88:E730` | `88:E718` | Byte offset $02. Wait. |
| `88:E71F` | `45 E7` | `88` | `88:E745` | `88:E718` | Byte offset $04. Emit. |
| `88:E721` | `5D E7` | `88` | `88:E75D` | `88:E718` | Byte offset $06. Finish. |
| `88:E779` | `81 E7` | `88` | `88:E781` | `88:E776` | Byte offset $00. Set gravity. |
| `88:E77B` | `9E E7` | `88` | `88:E79E` | `88:E776` | Byte offset $02. Bounce. |
| `88:E77D` | `C2 E7` | `88` | `88:E7C2` | `88:E776` | Byte offset $04. Land. |
| `88:E77F` | `DC E7` | `88` | `88:E7DC` | `88:E776` | Byte offset $06. Retire. |
| `88:E8A7` | `AD E8` | `88` | `88:E8AD` | `88:E8A0` | Byte offset $00. Initialize. |
| `88:E8A9` | `E3 E8` | `88` | `88:E8E3` | `88:E8A0` | Byte offset $02. Single box. |
| `88:E8AB` | `05 E9` | `88` | `88:E905` | `88:E8A0` | Byte offset $04. Paired boxes and removal. |
| `80:F7F3` | `E4 F8` | `80` | `80:F8E4` | `80:D4FD` | Attack selector $30. |
| `80:F8E5` | `9E E8 88` | encoded | `88:E89E` | `80:F8E4` | Long attack controller address. |
| `88:CAA9` | `21 83 82` | encoded | `82:8321` | `88:CAA8` | Right platform. |
| `88:CABA` | `21 83 82` | encoded | `82:8321` | `88:CAB9` | Left platform. |
| `88:E5AE` | `41 E8` | `88` | `88:E841` | `88:E5AD` | Idle target. |
| `88:E682` | `41 E8` | `88` | `88:E841` | `88:E681` | Frozen return target. |
| `88:E6ED` | `80 E8` | `88` | `88:E880` | `88:E6EC` | Commanded attack. |
| `88:E758` | `80 E8` | `88` | `88:E880` | `88:E757` | Independent attack. |
| `88:E881` | `58 83 82` | encoded | `82:8358` | `88:E880` | Eight-slot attack allocator. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Dispatch with byte A and X using the local record ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the selector from actor direct page.
80:D558   8   8   ASL A             ; Double the byte for the word directory.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $6B selects the program-bank word at $80:F9C9.
```

### 80:FBDE

Bridge from the bank $80 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:FBDE   8   8   JSL $88E53F       ; Call the assigned long controller address with D at the actor.
80:FBE2   8   8   RTS               ; Return to the scanner. RTS does not depend on widths left by the controller.
```

### 80:FBC0

The placed actor uses a different bridge in the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $88C3B2       ; ID $65 reaches the parent state machine.
80:FBC4   8   8   RTS               ; Return to the regular scanner.
```

### 88:C3B2

Use the parent primary offset as a byte index.

```asm
; Source    M   X   Instruction       Interpretation
88:C3B2   8   8   LDX $01
88:C3B4   8   8   JMP ($C3B7,X)     ; Ten consecutive bank $88 words include the constructor, transition, attack and defeat paths.
```

### 88:CA36

Parent state $0C starts with a shared service result.

```asm
; Source    M   X   Instruction       Interpretation
88:CA36   8   8   JSL $84A66D       ; Call the shared service before inspecting the sign.
88:CA3A   8   8   BPL $88:CA48      ; Nonnegative continues into the setup gate.
88:CA3C   8   8   LDA #$0E
88:CA3E   8   8   STA $01           ; Negative selects transition state $0E.
88:CA40   8   8   STZ $02           ; Reset secondary offset.
88:CA42   8   8   STZ $03           ; Reset tertiary offset.
88:CA44   8   8   JML $8280B4       ; Finish through the visibility service.
```

### 88:CA48

Require the parent tertiary value to reach $14.

```asm
; Source    M   X   Instruction       Interpretation
88:CA48   8   8   LDA $03
88:CA4A   8   8   CMP #$14
88:CA4C   8   8   BCS $88:CA52      ; Only values at least $14 reach setup.
88:CA4E   8   8   JML $8280B4       ; Otherwise update visibility.
```

### 88:CA52

Parent setup latch.

```asm
; Source    M   X   Instruction       Interpretation
88:CA52   8   8   LDA $3D
88:CA54   8   8   BMI $88:CACD      ; A negative latch bypasses further allocation attempts.
88:CA56   8   8   BNE $88:CA61      ; A positive nonzero latch tests shared readiness.
88:CA58   8   8   INC $3D           ; The zero case increments the latch first.
88:CA5A   8   8   INC $1F08         ; Advance the shared byte.
88:CA5D   8   8   JML $80B087       ; Transfer out for this visit.
```

### 88:CA61

Wait for readiness and reserve a small record before requesting the pair.

```asm
; Source    M   X   Instruction       Interpretation
88:CA61   8   8   LDA $0040
88:CA64   8   8   BNE $88:CACC      ; Nonzero absolute $0040 postpones setup.
88:CA66   8   8   LDA #$3E
88:CA68   8   8   STA $16           ; Set parent program group.
88:CA6A   8   8   LDA #$02
88:CA6C   8   8   JSL $848F07       ; Initialize the parent program.
88:CA70   8   8   LDA #$2D
88:CA72   8   8   STA $11           ; Set its attributes.
88:CA74   8   8   LDA #$06
88:CA76   8   8   STA $12           ; Choose draw order.
88:CA78   8   8   REP #$20
88:CA7A  16   8   LDA #$0080
88:CA7D  16   8   STA $05           ; Parent integer X becomes 128.
88:CA7F  16   8   LDA #$003E
88:CA82  16   8   STA $08           ; Parent integer Y becomes 62.
88:CA84  16   8   JSL $8282D3       ; Reserve from the $1928 small pool. Both exits supply a byte accumulator and word indexes.
```

### 88:CA88

Claim the small record before either regular allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:CA88   8  16   BNE $88:CACC      ; Failure exits with no regular request. The negative latch has yet to be written.
88:CA8A   8  16   INC $0000,X       ; Activate the small record.
88:CA8D   8  16   LDA #$43
88:CA8F   8  16   STA $000A,X       ; Assign small ID $43.
88:CA92   8  16   STZ $000B,X       ; Clear its parameter.
88:CA95   8  16   LDA #$80
88:CA97   8  16   STA $3D           ; Set the negative setup latch before either $6B request.
88:CA99   8  16   REP #$20
88:CA9B  16  16   TDC
88:CA9C  16  16   STA $000C,X       ; Store parent D at small record +$0C. No analogous link is written into the two regular actors.
88:CA9F  16  16   STZ $1F3F         ; Clear $1F3F and $1F40 together.
88:CAA2  16  16   STZ $1F41         ; Clear $1F41 and $1F42 together.
88:CAA5  16  16   STZ $1F43         ; Clear $1F43 and $1F44 together.
88:CAA8  16  16   JSL $828321       ; Request the first free regular header through $82:8321.
```

### 88:CAAC

Two ordered requests without rollback. The regular allocator returns byte A, word X and Z set on success.

```asm
; Source    M   X   Instruction       Interpretation
88:CAAC   8  16   BNE $88:CACC      ; First failure returns without attempting the second allocation.
88:CAAE   8  16   INC $0000,X       ; Activate the first record.
88:CAB1   8  16   LDA #$6B
88:CAB3   8  16   STA $000A,X       ; Assign regular ID $6B.
88:CAB6   8  16   STZ $000B,X       ; Parameter zero selects the right anchor.
88:CAB9   8  16   JSL $828321       ; Try a second free slot.
88:CABD   8  16   BNE $88:CACC      ; Failure keeps the first actor. The setup latch is already negative.
88:CABF   8  16   INC $0000,X       ; Activate the second record.
88:CAC2   8  16   LDA #$6B
88:CAC4   8  16   STA $000A,X       ; Use the same ID.
88:CAC7   8  16   LDA #$80
88:CAC9   8  16   STA $000B,X       ; Parameter $80 selects the left anchor.
88:CACC   8  16   RTL               ; Return without publishing a pair count or slot addresses.
```

### 88:CACD

Already-issued setup path.

```asm
; Source    M   X   Instruction       Interpretation
88:CACD   8   8   JML $8280B4       ; Perform the visibility update without reissuing failed regular requests.
```

### 88:CB9A

Relevant end of parent transition before regular attacks.

```asm
; Source    M   X   Instruction       Interpretation
88:CB9A   8   8   REP #$20
88:CB9C  16   8   LDA #$0040
88:CB9F  16   8   STA $1A           ; Set parent movement word.
88:CBA1  16   8   SEP #$20
88:CBA3   8   8   LDA #$10
88:CBA5   8   8   STA $33           ; Set the first attack delay to sixteen.
88:CBA7   8   8   STZ $1F3F         ; Clear the phase signal.
88:CBAA   8   8   STZ $35           ; Clear local cooldown.
88:CBAC   8   8   STZ $30           ; Clear the parent receiver gate.
88:CBAE   8   8   INC $1F43         ; Enable the independent random branch in idle children by incrementing $1F43.
```

### 88:CBC6

Attack state uses another table indexed by the parent secondary byte.

```asm
; Source    M   X   Instruction       Interpretation
88:CBC6   8   8   LDA $34
88:CBC8   8   8   TSB $11           ; Restore cached attribute bits.
88:CBCA   8   8   STZ $30           ; Clear the receiver gate.
88:CBCC   8   8   LDX $02
88:CBCE   8   8   JSR ($CC39,X)     ; Offsets zero and two choose command selection and waiting for acknowledgment.
```

### 88:CC41

The parent can ask either platform to travel.

```asm
; Source    M   X   Instruction       Interpretation
88:CC41   8   8   DEC $33
88:CC43   8   8   BNE $88:CC8B      ; Return before choosing if the timer has time remaining.
88:CC45   8   8   JSL $849086       ; Draw a random byte.
88:CC49   8   8   LSR A
88:CC4A   8   8   BCC $88:CC5D      ; Low bit zero takes a different attack branch.
88:CC4C   8   8   JSL $849086       ; A second draw selects a side.
88:CC50   8   8   AND #$01          ; Mask to a byte index of zero or one.
88:CC52   8   8   TAX
88:CC53   8   8   LDA #$01
88:CC55   8   8   STA $1F40,X       ; Write one into $1F40 or $1F41.
88:CC58   8   8   LDA #$02
88:CC5A   8   8   STA $02           ; Select the two-byte acknowledgment wait.
88:CC5C   8   8   RTS
```

### 88:CC8C

Parent polls the entire command word.

```asm
; Source    M   X   Instruction       Interpretation
88:CC8C   8   8   REP #$20
88:CC8E  16   8   LDA $1F40         ; Read both side request bytes.
88:CC91  16   8   SEP #$20
88:CC93   8   8   BNE $88:CCA2      ; Either nonzero byte holds this state. A missing child could leave a request uncleared.
88:CC95   8   8   JSL $849086       ; Draw a fresh delay only on completion.
88:CC99   8   8   AND #$3F
88:CC9B   8   8   CLC
88:CC9C   8   8   ADC #$10          ; Range 16 through 79 visits.
88:CC9E   8   8   STA $33           ; Install the delay.
88:CCA0   8   8   STZ $02           ; Return to normal selection.
88:CCA2   8   8   RTS
```

### 88:CBE4

Parent attack state signals teardown on a negative weapon response.

```asm
; Source    M   X   Instruction       Interpretation
88:CBE4   8   8   JSL $849B43       ; Call the weapon receiver.
88:CBE8   8   8   BEQ $88:CC19      ; Zero skips the hit branches.
88:CBEA   8   8   BPL $88:CC0F      ; A positive response bypasses defeat.
88:CBEC   8   8   LDA #$12
88:CBEE   8   8   STA $01           ; Choose state $12.
88:CBF0   8   8   STZ $02           ; Clear substate.
88:CBF2   8   8   STZ $03           ; Clear tertiary state.
88:CBF4   8   8   LDA #$80
88:CBF6   8   8   STA $1F3F         ; Set bit 7 of the shared signal consumed by both platforms.
88:CBF9   8   8   STZ $1F40         ; Cancel the right request.
88:CBFC   8   8   STZ $1F41         ; Cancel the left request.
88:CBFF   8   8   STZ $1F42         ; Clear another attack byte.
88:CC02   8   8   STZ $1F43         ; Disable random requests.
88:CC05   8   8   INC $0BD8         ; Increment the shared player byte.
88:CC08   8   8   INC $1F0C         ; Increment the shared contact gate.
88:CC0B   8   8   JML $8280B4       ; Return via the common visibility path.
```

### 88:E53F

Regular $6B controller, with the actor record as direct page.

```asm
; Source    M   X   Instruction       Interpretation
88:E53F   8   8   LDX $01           ; Read the primary byte offset. Dispatch after owner creation in ascending slot order. The two new actors initialize at (214,112) then (42,112).
88:E541   8   8   JMP ($E544,X)     ; Six bank $88 word entries. Offsets two and four intentionally share one destination.
```

### 88:E550

Establish one of two independent orbit centers.

```asm
; Source    M   X   Instruction       Interpretation
88:E550   8   8   LDA #$2D
88:E552   8   8   STA $11           ; Set initial attributes.
88:E554   8   8   STZ $18           ; Clear the resource selector.
88:E556   8   8   REP #$20
88:E558  16   8   LDA $0A           ; Word load combines actor ID and parameter.
88:E55A  16   8   ASL A             ; Carry receives bit 7 of parameter +$0B.
88:E55B  16   8   LDA #$002A
88:E55E  16   8   LDX #$0C
88:E560  16   8   BCS $88:E567      ; Set carry keeps X coordinate 42 and the byte value $0C in X.
88:E562  16   8   LDA #$00D6        ; Otherwise use coordinate 214.
88:E565  16   8   LDX #$00          ; Use a zero byte for the other side.
88:E567  16   8   STA $05           ; Store the starting integer X.
88:E569  16   8   STA $35           ; Remember this center for later orbit calculations.
88:E56B  16   8   STX $33           ; Save the side-specific byte. This routine does not consume it as the orbit phase.
88:E56D  16   8   LDA #$0070
88:E570  16   8   STA $08           ; Both start at Y 112.
88:E572  16   8   SEP #$20
88:E574   8   8   STZ $37           ; Clear orbit phase.
88:E576   8   8   STZ $2C           ; Clear the previous rider marker.
88:E578   8   8   LDA #$3E
88:E57A   8   8   STA $16           ; Choose the program group.
88:E57C   8   8   LDA #$04
88:E57E   8   8   JSL $848F07       ; Select program four.
88:E582   8   8   LDA #$02
88:E584   8   8   STA $01           ; Start idle at primary offset two.
88:E586   8   8   LDA #$04
88:E588   8   8   STA $12           ; Set draw selector.
88:E58A   8   8   STZ $04           ; Clear the horizontal fraction only.
88:E58C   8   8   LDA #$08
88:E58E   8   8   STA $27           ; Set the health byte to eight.
88:E590   8   8   STA $26           ; Set contact value eight.
88:E592   8   8   STA $30           ; Set the receiver gate to eight.
88:E594   8   8   JML $8280B4       ; Return through the visibility service.
```

### 88:E598

Opposite orbit directions on even global counter values.

```asm
; Source    M   X   Instruction       Interpretation
88:E598   8   8   LDA $0B9C
88:E59B   8   8   AND #$01
88:E59D   8   8   BNE $88:E5A9      ; Odd counters keep the previous phase.
88:E59F   8   8   LDA $0B
88:E5A1   8   8   BPL $88:E5A7      ; A clear parameter sign selects increment.
88:E5A3   8   8   DEC $37           ; The left platform decrements its phase.
88:E5A5   8   8   BRA $88:E5A9      ; Join the common mask.
```

### 88:E5A7

Commit the new orbit point before testing for requests.

```asm
; Source    M   X   Instruction       Interpretation
88:E5A7   8   8   INC $37           ; The right platform increments its phase.
88:E5A9   8   8   LDA #$E0
88:E5AB   8   8   TRB $37           ; Clear the upper three phase bits for modulo 32 indexing.
88:E5AD   8   8   JSR $E841         ; Compute the two projected integer coordinates.
88:E5B0   8   8   REP #$20
88:E5B2  16   8   LDA $0004
88:E5B5  16   8   STA $05           ; Set integer X.
88:E5B7  16   8   LDA $0006
88:E5BA  16   8   STA $08           ; Set integer Y.
88:E5BC  16   8   SEP #$20
88:E5BE   8   8   LDA $0B
88:E5C0   8   8   BPL $88:E5D0      ; The right anchor tests the other request byte.
88:E5C2   8   8   LDA $1F41         ; Read the left request. A first-slot owner choosing this channel puts the later hand in state six on the same visit.
88:E5C5   8   8   BEQ $88:E5DE      ; Without it consider the random branch.
88:E5C7   8   8   LDA #$06
88:E5C9   8   8   STA $01           ; Enter commanded motion.
88:E5CB   8   8   STZ $02           ; Reset its secondary offset.
88:E5CD   8   8   JMP $E807         ; Handle platform interactions on this same visit.
```

### 88:E5D0

Right request has priority over independent selection.

```asm
; Source    M   X   Instruction       Interpretation
88:E5D0   8   8   LDA $1F40         ; With an owner first and PRNG state $0157 at the decision, this channel is chosen. Two earlier hands consume draws first and the owner takes the other attack path.
88:E5D3   8   8   BEQ $88:E5DE      ; Zero goes to the random gate.
88:E5D5   8   8   LDA #$06
88:E5D7   8   8   STA $01           ; Select commanded motion.
88:E5D9   8   8   STZ $02           ; Start the new state at zero.
88:E5DB   8   8   JMP $E807         ; Join the shared interaction tail.
```

### 88:E5DE

Uncommanded attacks consume one random result only when enabled.

```asm
; Source    M   X   Instruction       Interpretation
88:E5DE   8   8   LDA $1F43
88:E5E1   8   8   BEQ $88:E5F5      ; A zero gate skips the random call.
88:E5E3   8   8   JSL $849086       ; Use the low return byte.
88:E5E7   8   8   CMP #$3A
88:E5E9   8   8   BEQ $88:E5EF      ; Exact value $3A selects the action.
88:E5EB   8   8   CMP #$7F
88:E5ED   8   8   BNE $88:E5F5      ; Only $7F also qualifies.
88:E5EF   8   8   LDA #$08
88:E5F1   8   8   STA $01           ; Select the stationary action.
88:E5F3   8   8   STZ $02           ; Reset its substate.
88:E5F5   8   8   JMP $E807         ; Continue to the interaction tail.
```

### 88:E5F8

Commanded action substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:E5F8   8   8   LDX $02
88:E5FA   8   8   JMP ($E5FD,X)     ; Index seven words using the even byte offset in +$02.
```

### 88:E60B

Start the preparation clock.

```asm
; Source    M   X   Instruction       Interpretation
88:E60B   8   8   LDA #$02
88:E60D   8   8   STA $02           ; Advance to the wait for an end flag.
88:E60F   8   8   LDA #$04
88:E611   8   8   JSL $848F07       ; Initialize program four.
88:E615   8   8   JMP $E807         ; Continue interacting.
```

### 88:E618

Latch the aim, player position and travel count only on the program marker.

```asm
; Source    M   X   Instruction       Interpretation
88:E618   8   8   JSL $848EEA       ; Advance the script.
88:E61C   8   8   LDA $0F
88:E61E   8   8   BPL $88:E660      ; Wait for flag bit 7.
88:E620   8   8   LDA #$04
88:E622   8   8   STA $02           ; Schedule outward movement.
88:E624   8   8   JSL $84A07C       ; The direction service uses the actor and player coordinates and returns a direction index.
88:E628   8   8   ASL A
88:E629   8   8   ASL A
88:E62A   8   8   TAX               ; Two shifts give a four-byte stride.
88:E62B   8   8   REP #$20
88:E62D  16   8   LDA $EE37,X       ; The horizontal component is the first signed 8.8 word in a DBR $86 row.
88:E630  16   8   ASL A
88:E631  16   8   STA $1A           ; Store twice the horizontal component.
88:E633  16   8   LDA $EE39,X       ; Read the second word.
88:E636  16   8   ASL A
88:E637  16   8   STA $1C           ; Store twice the upward component.
88:E639  16   8   LDA $0BAD
88:E63C  16   8   STA $39           ; Latch target integer X.
88:E63E  16   8   STA $0004         ; Pass it in shared scratch too.
88:E641  16   8   LDA $0BB0
88:E644  16   8   STA $3B           ; Latch target integer Y.
88:E646  16   8   STA $0006         ; Complete the target argument.
88:E649  16   8   LDA $05
88:E64B  16   8   STA $0000         ; Pass actor X.
88:E64E  16   8   LDA $08
88:E650  16   8   STA $0002         ; Pass actor Y.
88:E653  16   8   JSL $80CEB0       ; The distance helper returns a word at $0000 and restores the caller status.
88:E657  16   8   LDA $0000
88:E65A  16   8   LSR A
88:E65B  16   8   LSR A
88:E65C  16   8   SEP #$20
88:E65E   8   8   STA $38           ; Write the low byte of the result shifted right twice. There is no minimum clamp.
88:E660   8   8   JMP $E807         ; Return to the common tail.
```

### 88:E663

Outward travel moves before the countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:E663   8   8   JSL $82820A       ; Advance using the two stored velocities.
88:E667   8   8   DEC $38           ; Decrement as a byte. A starting zero wraps to 255 and takes 256 visits to reach zero again.
88:E669   8   8   BNE $88:E673      ; Repeat movement while nonzero.
88:E66B   8   8   LDA #$06
88:E66D   8   8   STA $02           ; Select stationary wait.
88:E66F   8   8   LDA #$3C
88:E671   8   8   STA $38           ; Set 60 visits.
88:E673   8   8   JMP $E807         ; Keep interactions active.
```

### 88:E676

Hold before the return.

```asm
; Source    M   X   Instruction       Interpretation
88:E676   8   8   DEC $38
88:E678   8   8   BNE $88:E67E      ; Only zero changes state.
88:E67A   8   8   LDA #$08
88:E67C   8   8   STA $02           ; Select return motion.
88:E67E   8   8   JMP $E807         ; Join the tail with no displacement.
```

### 88:E681

Return toward the orbit point. The idle phase is frozen throughout the attack.

```asm
; Source    M   X   Instruction       Interpretation
88:E681   8   8   JSR $E841         ; Rebuild the target in scratch $0004 and $0006.
88:E684   8   8   REP #$20
88:E686  16   8   LDA $05
88:E688  16   8   STA $0000         ; Pass current X.
88:E68B  16   8   LDA $08
88:E68D  16   8   STA $0002         ; Pass current Y.
88:E690  16   8   SEP #$20
88:E692   8   8   JSL $84A097       ; Aim using the supplied scratch endpoints.
88:E696   8   8   ASL A
88:E697   8   8   ASL A
88:E698   8   8   TAX               ; Convert index to a four-byte row offset.
88:E699   8   8   REP #$20
88:E69B  16   8   LDA $EE37,X
88:E69E  16   8   STA $1A           ; Return uses the unscaled horizontal component.
88:E6A0  16   8   LDA $EE39,X
88:E6A3  16   8   STA $1C           ; Store unscaled upward speed.
88:E6A5  16   8   JSL $82820A       ; Move with the word accumulator restored on return.
88:E6A9  16   8   LDA $08
88:E6AB  16   8   SEC
88:E6AC  16   8   SBC $0006
88:E6AF  16   8   BCS $88:E6B5      ; Negate a negative Y difference to get the magnitude.
88:E6B1  16   8   EOR #$FFFF
88:E6B4  16   8   INC A
88:E6B5  16   8   CMP #$0002
88:E6B8  16   8   BCS $88:E6D7      ; At two pixels or more continue returning in word mode.
88:E6BA  16   8   LDA $05
88:E6BC  16   8   SEC
88:E6BD  16   8   SBC $0004
88:E6C0  16   8   BCS $88:E6C6      ; The X comparison also takes an absolute difference.
88:E6C2  16   8   EOR #$FFFF
88:E6C5  16   8   INC A
88:E6C6  16   8   CMP #$0002
88:E6C9  16   8   SEP #$20
88:E6CB   8   8   BCS $88:E713      ; Require both integer differences to be below two. The X miss exits in byte mode.
88:E6CD   8   8   LDA #$0A
88:E6CF   8   8   STA $02           ; Advance to the emission lead-in.
88:E6D1   8   8   LDA #$05
88:E6D3   8   8   JSL $848F07       ; Select program five.
```

### 88:E6D7

Common return exit.

```asm
; Source    M   X   Instruction       Interpretation
88:E6D7   8   8   JMP $E807         ; The destination starts with REP. A Y miss arrives with word A, a successful arrival with byte A.
```

### 88:E6DA

One child request on the next animation end.

```asm
; Source    M   X   Instruction       Interpretation
88:E6DA   8   8   JSL $848EEA       ; Advance program five.
88:E6DE   8   8   LDA $0F
88:E6E0   8   8   BPL $88:E6EF      ; Wait until bit 7 is set.
88:E6E2   8   8   LDA #$0A
88:E6E4   8   8   JSL $848F07       ; Start program ten.
88:E6E8   8   8   LDA #$0C
88:E6EA   8   8   STA $02           ; Advance before trying the allocation.
88:E6EC   8   8   JSR $E880         ; Request a separate attack actor once.
88:E6EF   8   8   JMP $E807         ; The caller does not retry a failed allocation.
```

### 88:E6F2

Acknowledge only after the last script ends.

```asm
; Source    M   X   Instruction       Interpretation
88:E6F2   8   8   JSL $848EEA       ; Advance the final program. The isolated program-ten tail starts on frame byte $8B. Six visits each of $8B and $8A precede the acknowledgement.
88:E6F6   8   8   LDA $0F
88:E6F8   8   8   BPL $88:E713      ; Leave the parent waiting while the flag is clear.
88:E6FA   8   8   LDA #$04
88:E6FC   8   8   STA $01           ; Return to primary offset four, the second orbit alias.
88:E6FE   8   8   STZ $02           ; Reset secondary state.
88:E700   8   8   LDA #$04
88:E702   8   8   JSL $848F07       ; Restore program four.
88:E706   8   8   LDA $0B
88:E708   8   8   BPL $88:E710      ; A nonnegative side clears the right request.
88:E70A   8   8   STZ $1F41         ; The left side clears $1F41. A later owner reads zero in this scan if the other byte is clear. An earlier owner releases on visit 13 of this fixture.
88:E70D   8   8   JMP $E807         ; Join the shared tail.
```

### 88:E710

Right-side acknowledgment and common exit.

```asm
; Source    M   X   Instruction       Interpretation
88:E710   8   8   STZ $1F40         ; Clear the right request only. The right side also clears on update 12 of the isolated tail.
88:E713   8   8   JMP $E807         ; Continue through the shared interaction checks.
```

### 88:E716

Independent action substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:E716   8   8   LDX $02
88:E718   8   8   JMP ($E71B,X)     ; Four bank $88 words indexed by secondary byte offset.
```

### 88:E723

Begin the stationary sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:E723   8   8   LDA #$02
88:E725   8   8   STA $02           ; Select the first wait.
88:E727   8   8   LDA #$04
88:E729   8   8   JSL $848F07       ; Start program four.
88:E72D   8   8   JMP $E807         ; No travel is performed.
```

### 88:E730

Advance on the end marker.

```asm
; Source    M   X   Instruction       Interpretation
88:E730   8   8   JSL $848EEA       ; Tick the program.
88:E734   8   8   LDA $0F
88:E736   8   8   BPL $88:E742      ; Wait for bit 7.
88:E738   8   8   LDA #$04
88:E73A   8   8   STA $02           ; Select the emission state.
88:E73C   8   8   LDA #$05
88:E73E   8   8   JSL $848F07       ; Start program five.
88:E742   8   8   JMP $E807         ; Join the tail.
```

### 88:E745

Emit without travel.

```asm
; Source    M   X   Instruction       Interpretation
88:E745   8   8   JSL $848EEA       ; Tick the program.
88:E749   8   8   LDA $0F
88:E74B   8   8   BPL $88:E75A      ; Wait for bit 7.
88:E74D   8   8   LDA #$06
88:E74F   8   8   STA $02           ; Select the final wait.
88:E751   8   8   LDA #$0A
88:E753   8   8   JSL $848F07       ; Start program ten.
88:E757   8   8   JSR $E880         ; Use the same attack allocator as the travel branch.
88:E75A   8   8   JMP $E807         ; Proceed even after failure.
```

### 88:E75D

Finish independent action.

```asm
; Source    M   X   Instruction       Interpretation
88:E75D   8   8   JSL $848EEA       ; Advance the final program.
88:E761   8   8   LDA $0F
88:E763   8   8   BPL $88:E771      ; Wait for the marker.
88:E765   8   8   LDA #$04
88:E767   8   8   JSL $848F07       ; Restore program four.
88:E76B   8   8   LDA #$04
88:E76D   8   8   STA $01           ; Select the orbit alias.
88:E76F   8   8   STZ $02           ; Clear substate.
88:E771   8   8   JMP $E807         ; No parent request is cleared by this path.
```

### 88:E774

Defeat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:E774   8   8   LDX $02
88:E776   8   8   JMP ($E779,X)     ; Four even substate offsets select fall preparation, first impact, second impact and the terminal countdown.
```

### 88:E781

Begin the defeat fall.

```asm
; Source    M   X   Instruction       Interpretation
88:E781   8   8   LDA #$02
88:E783   8   8   STA $02           ; Advance to first impact.
88:E785   8   8   REP #$20
88:E787  16   8   STZ $1A           ; Stop X motion.
88:E789  16   8   STZ $1C           ; Stop Y motion.
88:E78B  16   8   LDA #$D859
88:E78E  16   8   STA $20           ; Install the terrain descriptor.
88:E790  16   8   SEP #$20
88:E792   8   8   LDA #$40
88:E794   8   8   STA $1E           ; Gravity is 64 subpixels per update squared.
88:E796   8   8   LDA #$FF
88:E798   8   8   STA $2F           ; Set the vertical-probe modifier.
88:E79A   8   8   JML $8280B4       ; Bypass the normal interaction tail.
```

### 88:E79E

Bounce once on the first floor result.

```asm
; Source    M   X   Instruction       Interpretation
88:E79E   8   8   JSL $8281E8       ; Subtract gravity and move.
88:E7A2   8   8   JSL $8491BE       ; Resolve terrain before testing the new mask.
88:E7A6   8   8   LDA $2B
88:E7A8   8   8   AND #$04
88:E7AA   8   8   BEQ $88:E7BE      ; No floor bit keeps falling.
88:E7AC   8   8   LDA #$04
88:E7AE   8   8   STA $02           ; Select the second landing state.
88:E7B0   8   8   REP #$20
88:E7B2  16   8   LDA $1C
88:E7B4  16   8   EOR #$FFFF
88:E7B7  16   8   INC A
88:E7B8  16   8   LSR A
88:E7B9  16   8   LSR A
88:E7BA  16   8   STA $1C           ; Negate the signed downward word and shift right twice. The rebound gets one quarter of the magnitude.
88:E7BC  16   8   SEP #$20
88:E7BE   8   8   JML $8280B4       ; Return through visibility only.
```

### 88:E7C2

A second floor result starts retirement.

```asm
; Source    M   X   Instruction       Interpretation
88:E7C2   8   8   JSL $8281E8       ; Apply gravity and move.
88:E7C6   8   8   JSL $8491BE       ; Resolve terrain.
88:E7CA   8   8   LDA $2B
88:E7CC   8   8   AND #$04
88:E7CE   8   8   BEQ $88:E7D8      ; Continue while the floor bit is clear.
88:E7D0   8   8   LDA #$06
88:E7D2   8   8   STA $02           ; Select terminal substate six.
88:E7D4   8   8   LDA #$78
88:E7D6   8   8   STA $38           ; Load a byte count of 120.
88:E7D8   8   8   JML $8280B4       ; Update visibility.
```

### 88:E7DC

Run 119 nonterminal countdown visits before clearing the slot.

```asm
; Source    M   X   Instruction       Interpretation
88:E7DC   8   8   DEC $38
88:E7DE   8   8   BEQ $88:E803      ; Visit 120 retires before any effect attempt.
88:E7E0   8   8   REP #$20
88:E7E2  16   8   LDA #$FFF0
88:E7E5  16   8   STA $0000         ; Use horizontal offset -16.
88:E7E8  16   8   STA $0002         ; Use vertical offset -16.
88:E7EB  16   8   LDA #$001F
88:E7EE  16   8   STA $0004         ; Set the X random mask to 31.
88:E7F1  16   8   STA $0006         ; Use the same mask for Y.
88:E7F4  16   8   SEP #$20
88:E7F6   8   8   LDA #$07
88:E7F8   8   8   STA $0008         ; Set the timing mask to seven.
88:E7FB   8   8   JSL $84A4C6       ; The effect service requires the low three global counter bits clear and samples offsets from -16 through 15.
88:E7FF   8   8   JML $8280B4       ; Continue through visibility.
```

### 88:E803

Terminal release.

```asm
; Source    M   X   Instruction       Interpretation
88:E803   8   8   JML $828398       ; Clear the regular slot without touching a placement link.
```

### 88:E807

Perform rider and secondary interactions before testing the global defeat flag.

```asm
; Source    M   X   Instruction       Interpretation
88:E807   8   8   REP #$20          ; Normalize word A on all incoming paths.
88:E809  16   8   LDA #$D859
88:E80C  16   8   STA $20           ; Install the $86:D859 platform descriptor.
88:E80E  16   8   JSL $84AB77       ; The service can add movement since +$22 and +$24 to the player when +$2C was set. It then retests contact. PHP and PLP preserve word A.
88:E812  16   8   LDA #$D867
88:E815  16   8   STA $20           ; Select the second descriptor at $86:D867.
88:E817  16   8   JSL $84AB4C       ; Update shared $0BD4 bits on overlap. This service also preserves word A.
88:E81B  16   8   LDA #$D863
88:E81E  16   8   STA $20           ; Install the contact descriptor at $86:D863.
88:E820  16   8   SEP #$20
88:E822   8   8   LDA $1F3F         ; The shared signal is already negative when the owner dies earlier on this regular pass.
88:E825   8   8   BMI $88:E82F      ; A negative $1F3F selects defeat before the final player contact call.
88:E827   8   8   JSL $849B03       ; Use the current box for the regular contact service.
88:E82B   8   8   JML $8280B4       ; End through visibility.
```

### 88:E82F

Global defeat overrides the primary choice made earlier in this visit.

```asm
; Source    M   X   Instruction       Interpretation
88:E82F   8   8   LDA #$0A
88:E831   8   8   STA $01           ; Select primary offset ten.
88:E833   8   8   STZ $02           ; Reset the fall substate.
88:E835   8   8   STZ $03           ; Clear tertiary scratch.
88:E837   8   8   LDA #$04
88:E839   8   8   JSL $848F07       ; Select program four.
88:E83D   8   8   JML $8280B4       ; Gravity starts on the next dispatch.
```

### 88:E841

Compute orbit X using the masked phase and signed table words.

```asm
; Source    M   X   Instruction       Interpretation
88:E841   8   8   LDA $37
88:E843   8   8   ASL A
88:E844   8   8   ASL A
88:E845   8   8   TAX               ; Double twice for one of 32 four-byte pairs.
88:E846   8   8   REP #$20
88:E848  16   8   LDA $EEB7,X       ; Read the signed X component at $86:EEB7 plus X.
88:E84B  16   8   ASL A
88:E84C  16   8   ASL A
88:E84D  16   8   ASL A
88:E84E  16   8   XBA               ; After three shifts XBA exposes the scaled high byte.
88:E84F  16   8   BIT #$0080
88:E852  16   8   BEQ $88:E859      ; Bit 7 distinguishes a nonnegative byte.
88:E854  16   8   ORA #$FF00        ; Sign extend a negative offset.
88:E857  16   8   BRA $88:E85C      ; Join the center addition.
```

### 88:E859

Complete X and begin orbit Y.

```asm
; Source    M   X   Instruction       Interpretation
88:E859  16   8   AND #$00FF        ; Zero extend the positive byte.
88:E85C  16   8   CLC
88:E85D  16   8   ADC $35           ; Add the per-side horizontal center.
88:E85F  16   8   STA $0004         ; Store the target in absolute scratch.
88:E862  16   8   LDA $EEB9,X       ; Read the second word at $86:EEB9 plus X.
88:E865  16   8   ASL A
88:E866  16   8   ASL A
88:E867  16   8   ASL A
88:E868  16   8   XBA
88:E869  16   8   BIT #$0080
88:E86C  16   8   BEQ $88:E873      ; Apply the same signed high-byte extraction.
88:E86E  16   8   ORA #$FF00        ; Extend the negative byte.
88:E871  16   8   BRA $88:E876      ; Join the common addition.
```

### 88:E873

Finish the orbit target.

```asm
; Source    M   X   Instruction       Interpretation
88:E873  16   8   AND #$00FF        ; Zero extend a positive offset.
88:E876  16   8   CLC
88:E877  16   8   ADC #$0070        ; Add 112 to center the vertical orbit.
88:E87A  16   8   STA $0006         ; Store the target Y word.
88:E87D  16   8   SEP #$20          ; Restore byte A for the caller.
88:E87F   8   8   RTS
```

### 88:E880

Request an attack record from a different pool.

```asm
; Source    M   X   Instruction       Interpretation
88:E880   8   8   JSL $828358       ; $82:8358 searches $1428 through $15E8 in $40-byte steps for a zero header. It returns byte A and word X.
```

### 88:E884

Successful emission inherits only integer X from the platform.

```asm
; Source    M   X   Instruction       Interpretation
88:E884   8  16   BNE $88:E89B      ; Failure skips the child writes.
88:E886   8  16   INC $0000,X       ; Activate the record.
88:E889   8  16   LDA #$30
88:E88B   8  16   STA $000A,X       ; Assign ID $30 local to the $F793 directory.
88:E88E   8  16   REP #$20
88:E890  16  16   LDA #$0070
88:E893  16  16   STA $0008,X       ; The new Y is 112 regardless of the orbit offset.
88:E896  16  16   LDA $05
88:E898  16  16   STA $0005,X       ; Copy parent X without its fraction.
88:E89B  16  16   SEP #$30          ; Restore byte widths on either outcome.
88:E89D   8   8   RTS
```

### 80:D4F9

Dispatch the emitted record in the attack pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A           ; Fetch the local selector.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; ID $30 indexes the word at $80:F7F3.
```

### 80:F8E4

Attack-pool bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8E4   8   8   JSL $88E89E       ; Reach the linked child controller.
80:F8E8   8   8   RTS               ; Return to the attack scan.
```

### 88:E89E

The spawned actor uses its own primary table.

```asm
; Source    M   X   Instruction       Interpretation
88:E89E   8   8   LDX $01
88:E8A0   8   8   JSR ($E8A7,X)     ; Three entries cover initialization, one contact and paired contacts.
88:E8A3   8   8   JML $8280B4       ; Common visibility tail.
```

### 88:E8AD

Child initializes its own contact data and attempts contact immediately.

```asm
; Source    M   X   Instruction       Interpretation
88:E8AD   8   8   LDA #$02
88:E8AF   8   8   STA $01           ; Advance to primary two.
88:E8B1   8   8   LDA #$2D
88:E8B3   8   8   STA $11           ; Set attributes.
88:E8B5   8   8   STZ $18           ; Clear resource selector.
88:E8B7   8   8   LDA #$06
88:E8B9   8   8   STA $12           ; Set draw order.
88:E8BB   8   8   LDA #$3E
88:E8BD   8   8   STA $16           ; Use the same program group.
88:E8BF   8   8   LDA #$06
88:E8C1   8   8   JSL $848F07       ; Select program six.
88:E8C5   8   8   LDA #$44
88:E8C7   8   8   JSL $8088A2       ; Issue a single effect request.
88:E8CB   8   8   LDA #$0C
88:E8CD   8   8   STA $27           ; Set health byte 12.
88:E8CF   8   8   STA $26           ; Set contact value 12.
88:E8D1   8   8   STA $30           ; Set receiver gate.
88:E8D3   8   8   STZ $28           ; Clear row selector.
88:E8D5   8   8   REP #$20
88:E8D7  16   8   LDA #$D86B
88:E8DA  16   8   STA $20           ; Use the fixed box at $86:D86B.
88:E8DC  16   8   SEP #$20
88:E8DE   8   8   JSL $849B03       ; The contact service may reject the attempt before overlap.
88:E8E2   8   8   RTS
```

### 88:E8E3

One contact box per visit.

```asm
; Source    M   X   Instruction       Interpretation
88:E8E3   8   8   JSL $848EEA       ; Advance script.
88:E8E7   8   8   LDA $0F
88:E8E9   8   8   BPL $88:E8EF      ; A nonnegative flag stays in this phase.
88:E8EB   8   8   LDA #$04
88:E8ED   8   8   STA $01           ; Schedule the next phase without skipping this visit.
88:E8EF   8   8   LDA $0F
88:E8F1   8   8   REP #$20
88:E8F3  16   8   AND #$007F        ; The low seven flag bits form a box index.
88:E8F6  16   8   ASL A
88:E8F7  16   8   ASL A
88:E8F8  16   8   CLC
88:E8F9  16   8   ADC #$D86B        ; Add the index times four to $D86B.
88:E8FC  16   8   STA $20           ; Store the single-box pointer.
88:E8FE  16   8   SEP #$20
88:E900   8   8   JSL $849B03       ; Attempt contact once.
88:E904   8   8   RTS
```

### 88:E905

Next script end releases the attack.

```asm
; Source    M   X   Instruction       Interpretation
88:E905   8   8   JSL $848EEA       ; Advance the script.
88:E909   8   8   LDA $0F
88:E90B   8   8   BPL $88:E912      ; Without the end flag, select the pair of boxes.
88:E90D   8   8   JSL $8283A3       ; Clear the attack record.
88:E911   8   8   RTS               ; Return to the common tail.
```

### 88:E912

Two successive boxes per flag index.

```asm
; Source    M   X   Instruction       Interpretation
88:E912   8   8   LDA $0F
88:E914   8   8   REP #$20
88:E916  16   8   AND #$007F        ; Keep the same seven selector bits.
88:E919  16   8   ASL A
88:E91A  16   8   ASL A
88:E91B  16   8   ASL A
88:E91C  16   8   CLC
88:E91D  16   8   ADC #$D873        ; Use an eight-byte stride from $D873.
88:E920  16   8   STA $20           ; Store the first box pointer.
88:E922  16   8   SEP #$20
88:E924   8   8   JSL $849B03       ; First contact call.
88:E928   8   8   REP #$20
88:E92A  16   8   LDA $20
88:E92C  16   8   CLC
88:E92D  16   8   ADC #$0004        ; Advance four bytes in the selected pair.
88:E930  16   8   STA $20           ; Store the second pointer.
88:E932  16   8   SEP #$20
88:E934   8   8   JSL $849B03       ; Second contact call.
88:E938   8   8   RTS
```

## Sources

- `docs/bosses/X1.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `docs/parity/native-code/x1/x1-actor-65.md`
- `tools/parity/test_x1_sigma_handoff.py`

## Open questions

- The factory maps $65 to JediSigma and the reviewed WolfSigma class has no local controller implementation. No dedicated stage-event ID for the second form is required by this native construction path. The exact visual association of the paired actors was not checked.
- A controlled worker completion and synthetic capacity limits isolate creation. Tested outcomes include zero, one and two hands. The terminal animation probe starts directly at +$02=$0C after selecting program ten. Its 12 updates omit the preceding distance calculation and movement. Real channel latency and weapon interception require a live trace.
- Absolute ROM data uses the normal DBR $86 assumption. The commanded timer derives from the distance helper output. No claim of an exact real-valued distance or guaranteed arrival on a given frame is made.
