# X2 — Stage 05 scanner chain and capture count

X2 USA review, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The only type 3 ID $3D match across 13 ROM streams is stage 05, native index 78 at $29:E7E7, subtype 0, (4240,1608), flags 4. The stage package agrees. This actor can allocate two successors, one at each handoff. In subtype order the player X admission thresholds are 4184, 4496 and 4856. The scanner centers are (4240,1608), (4560,1608) and (4912,1608). Pursuit uses exit thresholds 4464, 4864 and 5344. An escape advances local +$33, increasing the next contact half extents. A completed capture increments shared $1F59 instead. Only subtype zero setup clears the shared count. Active ID $33 code at $03:A152 reads this same byte as a dispatch index. The distinction matters when tracking the result of the three encounters.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scanner direct page, 64-byte slot | +$00 | 1 | Normal active value 1. Value $80 allows the capture sequence to run in the restricted pass. | `03:C4A1`, `03:C566`, `00:D1EB`, `00:D1EF` |
| Scanner direct page, 64-byte slot | +$01 | 1 | Main byte offset 0 for activation, 2 for active phases and 4 for release. | `03:C1D8`, `03:C23A`, `03:C409` |
| Scanner direct page, 64-byte slot | +$02 | 1 | Initially a crossing latch. Reset at setup and then used as an even active phase offset. | `03:C1E3`, `03:C1F7`, `03:C23C`, `03:C241`, `03:C25D`, `03:C330`, `03:C3D7`, `03:C58D` |
| Scanner direct page, 64-byte slot | +$03 | 1 | Byte offset in the current inner table. The phase determines the valid entries. | `03:C24E`, `03:C310`, `03:C3DC`, `03:C46C` |
| Scanner direct page, 64-byte slot | +$05 | 2 | Integer center X. Setup replaces any prior slot position. Capture alignment adjusts by one pixel per visit. | `03:C214`, `03:C4C7`, `03:C5E9` |
| Scanner direct page, 64-byte slot | +$08 | 2 | Integer center Y. Child targets inherit this integer coordinate. | `03:C219`, `03:C4D7`, `03:C5EE` |
| Scanner direct page, 64-byte slot | +$0B | 1 | Station subtype. Only 0 is placed. Departure constructs 1 then 2 if slots permit. | `03:C1E7`, `03:C204`, `03:C21D`, `03:C412`, `03:C429` |
| Scanner direct page, 64-byte slot | +$0F | 1 | Sequence flags. Bit 7 indicates an end marker. Low bits can signal an event during capture. | `03:C2E7`, `03:C3C0`, `03:C57F`, `03:C5FA` |
| Scanner direct page, 64-byte slot | +$20 | 2 | Bank-$06 receiver descriptor address. The local level selects one of three five-byte records. | `03:C307`, `03:C326` |
| Scanner direct page, 64-byte slot | +$33 | 1 | Local escape level passed to the next scanner. Normal values 0..2 select sequences and contact extents. | `03:C221`, `03:C2D5`, `03:C2F6`, `03:C3C4`, `03:C3CB`, `03:C42C`, `03:C42E`, `03:C50A` |
| Scanner direct page, 64-byte slot | +$34 | 1 | Visit counter reused for the five-step approach extension, 15-step pause and 60-step capture hold. | `03:C37E`, `03:C391`, `03:C508`, `03:C51F` |
| Scanner direct page, 64-byte slot | +$35 | 1 | Outstanding child count or negative release signal. The exit phase uses equality with four before setting $FF. | `03:C27D`, `03:C2D3`, `03:C433`, `03:C45D`, `03:C465`, `03:C5CC`, `03:C69E`, `03:C6F7` |
| Scanner direct page, 64-byte slot | +$36 | 1 | Outer countdown. Three intervals of 24 for assembly and two of 32 for departure. | `03:C232`, `03:C253`, `03:C264`, `03:C3CF`, `03:C3E1`, `03:C3EF`, `03:C585` |
| Scanner direct page, 64-byte slot | +$37 | 1 | Assembly masks 7, 3 and 1. Departure starts at 3 and sets bit 7 to invert the mask test. | `03:C236`, `03:C257`, `03:C269`, `03:C3D3`, `03:C3EB`, `03:C589` |
| Scanner direct page, 64-byte slot | +$38 | 2 | Target X sampled once before moving. | `03:C347`, `03:C35D`, `03:C5A2` |
| Scanner direct page, 64-byte slot | +$3A | 2 | Target Y sampled at the same time. | `03:C34C`, `03:C36D`, `03:C5A7` |
| Scanner direct page, 64-byte slot | +$3C | 2 | Live player X threshold for an escape attempt. | `03:C20F`, `03:C3A8` |
| Scanner direct page, 64-byte slot | +$1A | 2 | Horizontal speed in signed 1/256 pixel per update units. | `03:C5BA`, `03:C5C3` |
| Scanner direct page, 64-byte slot | +$1C | 2 | Vertical speed in signed 1/256 pixel per update units, positive upward. | `03:C5BF`, `03:C5C3` |
| Type 0 child, 48-byte slot | +$01 | 1 | Main offset 0, 2 or 4. Release is scheduled after a signal or an outbound exit. | `03:C609`, `03:C666`, `03:C6B1`, `03:C6FE` |
| Type 0 child, 48-byte slot | +$02 | 1 | Inward offsets zero and two, or a one-byte release latch for delayed outbound movement. | `03:C668`, `03:C672`, `03:C698`, `03:C6B8`, `03:C6C7` |
| Type 0 child, 48-byte slot | +$0A | 1 | Type 0 class $14. Its dispatch uses a separate directory from the scanner. | `03:C5D3`, `00:D001` |
| Type 0 child, 48-byte slot | +$0B | 1 | Bit 7 selects outbound. Low index 0..3 selects diagonal vectors and 4..7 cardinal vectors. | `03:C293`, `03:C2BE`, `03:C448`, `03:C614`, `03:C638`, `03:C66E` |
| Type 0 child, 48-byte slot | +$29 | 2 | Target or launch center X copied from the parent. | `03:C5EB`, `03:C61D`, `03:C63F`, `03:C683` |
| Type 0 child, 48-byte slot | +$2B | 2 | Target or launch center Y copied from the parent. | `03:C5F0`, `03:C624`, `03:C643`, `03:C689` |
| Type 0 child, 48-byte slot | +$2D | 2 | Direct parent address for the shared count. The child dereferences it with 16-bit X. | `03:C5F4`, `03:C69C`, `03:C6A6`, `03:C6BE`, `03:C6F5` |
| Low RAM | +$09CC | 1 | Low global logic counter byte used by both visibility masks. | `03:C266`, `03:C3F5`, `03:C3FE` |
| Low RAM | +$09DD | 2 | Player integer X. Used for admission, target snapshot, escape and exact alignment. | `03:C1ED`, `03:C344`, `03:C3A5`, `03:C4BB` |
| Low RAM | +$09E0 | 2 | Player integer Y for the snapshot and live alignment. | `03:C349`, `03:C4CB` |
| Low RAM | +$00CB | 3 | Three shared ramp bytes written with matching levels 0 through 16 and back to zero. | `03:C4E7`, `03:C4F9`, `03:C4FC`, `03:C4FF`, `03:C537`, `03:C53A`, `03:C53D` |
| Low RAM | +$1F25 | 8 | Shared update gates written $7F on entry and zero on release. The third byte selects restricted enemy scheduling. | `03:C487`, `03:C48D`, `03:C49C`, `03:C54C`, `03:C552`, `03:C561`, `00:D1FE` |
| Low RAM | +$1F59 | 1 | Capture count cleared by the initial scanner. During a hold it changes only on expiry and only if not already three. | `03:C223`, `03:C523`, `03:C528`, `03:C52B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC08` | `8B FD` | `80` | `80:FD8B` | `00:D225` | ID $3D selects $FB8E + $7A. The recorded $80 bank mirrors $00. |
| `00:F5C2` | `30 F6` | `00` | `00:F630` | `00:D005` | ID $14 selects $F59A + $28 in the type 0 table. |
| `03:C1F1` | `85 D4` | `06` | `06:D485` | `03:C1F0` | Admission X thresholds. Three subtype-indexed words. |
| `03:C20D` | `8B D4` | `06` | `06:D48B` | `03:C20C` | Exit X thresholds. Three subtype-indexed words. |
| `03:C212` | `79 D4` | `06` | `06:D479` | `03:C211` | X component of the three center records, stride four. |
| `03:C217` | `7B D4` | `06` | `06:D47B` | `03:C216` | Y component, stride four. |
| `03:C305` | `6A D4` | `06` | `06:D46A` | `03:C304` | Immediate collision base. Three centered rectangles, stride five. |
| `03:C5B8` | `24 F3` | `06` | `06:F324` | `03:C5B7` | Horizontal speed in 32 direction pairs, four-byte stride. |
| `03:C5BD` | `26 F3` | `06` | `06:F326` | `03:C5BC` | Upward speed in those same pairs. |
| `03:C620` | `91 D4` | `06` | `06:D491` | `03:C61F` | Inward start X offsets, eight word pairs. |
| `03:C628` | `93 D4` | `06` | `06:D493` | `03:C627` | Inward start Y offsets, stride four. |
| `03:C62D` | `B1 D4` | `06` | `06:D4B1` | `03:C62C` | Inward X speeds, eight word pairs. |
| `03:C632` | `B3 D4` | `06` | `06:D4B3` | `03:C631` | Inward upward speeds, stride four. |
| `03:C648` | `D1 D4` | `06` | `06:D4D1` | `03:C647` | Outbound X speeds, eight word pairs. |
| `03:C64D` | `D3 D4` | `06` | `06:D4D3` | `03:C64C` | Outbound upward speeds, stride four. |
| `03:C1DD` | `E3 C1` | `03` | `03:C1E3` | `03:C1DA` | Activation, offset $00. |
| `03:C1DF` | `41 C2` | `03` | `03:C241` | `03:C1DA` | Active dispatcher, offset $02. |
| `03:C1E1` | `92 C5` | `03` | `03:C592` | `03:C1DA` | Release, offset $04. |
| `03:C246` | `4E C2` | `03` | `03:C24E` | `03:C243` | Assembly, offset $00. |
| `03:C248` | `10 C3` | `03` | `03:C310` | `03:C243` | Pursuit, offset $02. |
| `03:C24A` | `DC C3` | `03` | `03:C3DC` | `03:C243` | Departure, offset $04. |
| `03:C24C` | `6C C4` | `03` | `03:C46C` | `03:C243` | Capture, offset $06. |
| `03:C271` | `7D C2` | `03` | `03:C27D` | `03:C250` | Axis group, offset $00. |
| `03:C273` | `A2 C2` | `03` | `03:C2A2` | `03:C250` | Axis wait, offset $02. |
| `03:C275` | `AB C2` | `03` | `03:C2AB` | `03:C250` | Diagonal group, offset $04. |
| `03:C277` | `CD C2` | `03` | `03:C2CD` | `03:C250` | Final arrival wait, offset $06. |
| `03:C279` | `E3 C2` | `03` | `03:C2E3` | `03:C250` | Rectangle setup, offset $08. |
| `03:C27B` | `0F C3` | `03` | `03:C30F` | `03:C250` | Assembly idle, offset $0A. |
| `03:C338` | `42 C3` | `03` | `03:C342` | `03:C312` | Sample, offset $00. |
| `03:C33A` | `55 C3` | `03` | `03:C355` | `03:C312` | Approach, offset $02. |
| `03:C33C` | `88 C3` | `03` | `03:C388` | `03:C312` | Extension, offset $04. |
| `03:C33E` | `99 C3` | `03` | `03:C399` | `03:C312` | Pause, offset $06. |
| `03:C340` | `BC C3` | `03` | `03:C3BC` | `03:C312` | Escape, offset $08. |
| `03:C40C` | `12 C4` | `03` | `03:C412` | `03:C3DE` | Handoff, offset $00. |
| `03:C40E` | `5D C4` | `03` | `03:C45D` | `03:C3DE` | Wait for four, offset $02. |
| `03:C410` | `6B C4` | `03` | `03:C46B` | `03:C3DE` | Departure idle, offset $04. |
| `03:C475` | `81 C4` | `03` | `03:C481` | `03:C46E` | Restrict updates, offset $00. |
| `03:C477` | `B5 C4` | `03` | `03:C4B5` | `03:C46E` | Align, offset $02. |
| `03:C479` | `F5 C4` | `03` | `03:C4F5` | `03:C46E` | Ramp up, offset $04. |
| `03:C47B` | `18 C5` | `03` | `03:C518` | `03:C46E` | Hold, offset $06. |
| `03:C47D` | `33 C5` | `03` | `03:C533` | `03:C46E` | Ramp down, offset $08. |
| `03:C47F` | `7B C5` | `03` | `03:C57B` | `03:C46E` | Resume, offset $0A. |
| `03:C60E` | `14 C6` | `03` | `03:C614` | `03:C60B` | Child setup, offset $00. |
| `03:C610` | `6E C6` | `03` | `03:C66E` | `03:C60B` | Child active, offset $02. |
| `03:C612` | `07 C7` | `03` | `03:C707` | `03:C60B` | Child release, offset $04. |
| `03:C67B` | `7F C6` | `03` | `03:C67F` | `03:C674` | Approach center, offset $00. |
| `03:C67D` | `A4 C6` | `03` | `03:C6A4` | `03:C674` | Wait for parent, offset $02. |
| `80:FD8C` | `D8 C1 03` | encoded | `03:C1D8` | `80:FD8B` | Long call from the assigned scanner bridge. |
| `00:F631` | `09 C6 03` | encoded | `03:C609` | `00:F630` | Long call from the linked child bridge. |
| `03:C285` | `7D DA 00` | encoded | `00:DA7D` | `03:C284` | First type 0 batch. |
| `03:C2B3` | `7D DA 00` | encoded | `00:DA7D` | `03:C2B2` | Second type 0 batch. |
| `03:C419` | `E5 DA 00` | encoded | `00:DAE5` | `03:C418` | Only attempt to allocate the next enemy slot. |
| `03:C43B` | `7D DA 00` | encoded | `00:DA7D` | `03:C43A` | Outbound batch. |
| `03:C327` | `65 D8 08` | encoded | `08:D865` | `03:C326` | Inclusive overlap against the player. |
| `03:C5AF` | `85 DD 08` | encoded | `08:DD85` | `03:C5AE` | Quantize direction using the saved target. |
| `03:C5C4` | `AF D9 00` | encoded | `00:D9AF` | `03:C5C3` | Integrate position using the selected speed pair. |
| `03:C593` | `5C DB 00` | encoded | `00:DB5C` | `03:C592` | Local parent release. |
| `03:C708` | `5C DB 00` | encoded | `00:DB5C` | `03:C707` | Local child release. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D221

Regular enemy dispatch with D at the actor.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double ID $3D to byte offset $7A.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Read the bank-$00 near word mirrored by $80:FC08.
```

### 80:FD8B

Recorded type 3 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD8B   8   8   JSL $03C1D8       ; The long operand enters bank $03. The short return belongs to the slot pass.
80:FD8F   8   8   RTS
```

### 03:C1D8

Main state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C1D8   8   8   LDX $01
03:C1DA   8   8   JMP ($C1DD,X)     ; Use +$01 directly as an even byte displacement into three words.
```

### 03:C1E3

Wait for the player to reach the subtype threshold.

```asm
; Source    M   X   Instruction       Interpretation
03:C1E3   8   8   LDA $02
03:C1E5   8   8   BNE $03:C1FA      ; A prior crossing permits setup on this next visit.
03:C1E7   8   8   LDA $0B
03:C1E9   8   8   ASL A
03:C1EA   8   8   TAX               ; X = twice the subtype.
03:C1EB   8   8   REP #$20
03:C1ED  16   8   LDA $09DD
03:C1F0  16   8   CMP $D485,X       ; Compare player integer X against the bank-$06 word.
03:C1F3  16   8   SEP #$20
03:C1F5   8   8   BCC $03:C1F9      ; Unsigned below leaves the latch clear.
03:C1F7   8   8   INC $02           ; Equality also latches. Return now without initializing.
03:C1F9   8   8   RTL
```

### 03:C1FA

Replace admitted coordinates and initialize the scanner.

```asm
; Source    M   X   Instruction       Interpretation
03:C1FA   8   8   JSL $00DA22       ; Common enemy setup selects main state 2 and clears velocity words.
03:C1FE   8   8   STZ $12           ; Clear the local display selector.
03:C200   8   8   LDA #$01
03:C202   8   8   STA $2F           ; Set the floor lookahead override.
03:C204   8   8   LDA $0B
03:C206   8   8   ASL A
03:C207   8   8   TAX               ; X = 2 * subtype for threshold words.
03:C208   8   8   ASL A
03:C209   8   8   TAY               ; Y = 4 * subtype for coordinate pairs.
03:C20A   8   8   REP #$20
03:C20C  16   8   LDA $D48B,X
03:C20F  16   8   STA $3C           ; Store the subtype-specific exit X.
03:C211  16   8   LDA $D479,Y
03:C214  16   8   STA $05           ; Install the scripted X word.
03:C216  16   8   LDA $D47B,Y
03:C219  16   8   STA $08           ; All three scripted Y words equal 1608.
03:C21B  16   8   SEP #$20
03:C21D   8   8   LDA $0B
03:C21F   8   8   BNE $03:C226      ; A generated successor keeps the inherited local level and shared capture count.
03:C221   8   8   STZ $33           ; Reset local level on the first instance.
03:C223   8   8   STZ $1F59         ; Reset the shared capture count once.
03:C226   8   8   STZ $1F
03:C228   8   8   STZ $1E           ; Both acceleration bytes are zero.
03:C22A   8   8   LDA #$0A
03:C22C   8   8   JSL $08C690       ; Start sequence $0A.
03:C230   8   8   LDA #$18
03:C232   8   8   STA $36           ; Start a 24-visit interval.
03:C234   8   8   LDA #$07
03:C236   8   8   STA $37           ; Use initial mask seven.
03:C238   8   8   LDA #$02
03:C23A   8   8   STA $01           ; Commit active state.
03:C23C   8   8   STZ $02           ; Begin assembly.
03:C23E   8   8   STZ $03           ; Reset its inner offset.
03:C240   8   8   RTL
```

### 03:C241

Active phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C241   8   8   LDX $02
03:C243   8   8   JMP ($C246,X)     ; Offsets 0, 2, 4 and 6 select assembly, pursuit, departure and capture.
```

### 03:C24E

Run the assembly step before its independent timer.

```asm
; Source    M   X   Instruction       Interpretation
03:C24E   8   8   LDX $03
03:C250   8   8   JSR ($C271,X)     ; Dispatch the current assembly step.
03:C253   8   8   DEC $36
03:C255   8   8   BNE $03:C266      ; Continue until 24 visits elapse.
03:C257   8   8   LSR $37           ; Shift the mask 7 to 3 to 1 to 0.
03:C259   8   8   BNE $03:C262      ; Only a nonzero new mask reloads the interval.
03:C25B   8   8   LDA #$02
03:C25D   8   8   STA $02           ; After 72 visits enter pursuit regardless of inner step completion.
03:C25F   8   8   STZ $03           ; Reset the pursuit step.
03:C261   8   8   RTL
```

### 03:C262

Intermittent visibility during assembly.

```asm
; Source    M   X   Instruction       Interpretation
03:C262   8   8   LDA #$18
03:C264   8   8   STA $36           ; Reload 24.
03:C266   8   8   LDA $09CC
03:C269   8   8   AND $37
03:C26B   8   8   BEQ $03:C261      ; Return directly when the global counter AND mask is zero.
03:C26D   8   8   JML $00D859       ; Otherwise invoke visibility processing.
```

### 03:C27D

Begin the first inward group.

```asm
; Source    M   X   Instruction       Interpretation
03:C27D   8   8   STZ $35           ; Clear the outstanding child count.
03:C27F   8   8   LDA #$03
03:C281   8   8   STA $0000         ; Scratch countdown begins at three.
03:C284   8   8   JSL $00DA7D       ; Type 0 allocator scans sixteen $30-byte records at $1518..$17E8. It returns byte A and word indexes, including on loop reentry.
```

### 03:C288

Create the four axis children.

```asm
; Source    M   X   Instruction       Interpretation
03:C288   8  16   BNE $03:C29B      ; A full pool ends this batch while preserving any successes.
03:C28A   8  16   JSR $C5CC         ; Install child and owner metadata.
03:C28D   8  16   LDA $0000
03:C290   8  16   CLC
03:C291   8  16   ADC #$04
03:C293   8  16   STA $000B,X       ; Write subtypes 7, 6, 5, 4 in order.
03:C296   8  16   DEC $0000
03:C299   8  16   BPL $03:C284      ; Loop while the absolute countdown is nonnegative.
03:C29B   8  16   SEP #$10          ; Restore byte indexes.
03:C29D   8   8   LDA #$02
03:C29F   8   8   STA $03           ; Wait for arrivals.
03:C2A1   8   8   RTS
```

### 03:C2A2

First arrival gate.

```asm
; Source    M   X   Instruction       Interpretation
03:C2A2   8   8   LDA $35
03:C2A4   8   8   BNE $03:C2AA      ; Remain here while +$35 is nonzero.
03:C2A6   8   8   LDA #$04
03:C2A8   8   8   STA $03           ; Start the second inward group on the next dispatch.
03:C2AA   8   8   RTS
```

### 03:C2AB

Begin the second inward group.

```asm
; Source    M   X   Instruction       Interpretation
03:C2AB   8   8   STZ $35           ; Reset the outstanding count.
03:C2AD   8   8   LDA #$03
03:C2AF   8   8   STA $0000         ; Use the same countdown.
03:C2B2   8   8   JSL $00DA7D       ; Return with word indexes regardless of allocation outcome.
```

### 03:C2B6

Create the four diagonal children.

```asm
; Source    M   X   Instruction       Interpretation
03:C2B6   8  16   BNE $03:C2C6      ; Do not retry a failed suffix of this batch.
03:C2B8   8  16   JSR $C5CC         ; Store the common link and target.
03:C2BB   8  16   LDA $0000
03:C2BE   8  16   STA $000B,X       ; Use subtypes 3, 2, 1, 0.
03:C2C1   8  16   DEC $0000
03:C2C4   8  16   BPL $03:C2B2      ; Repeat until the countdown becomes negative.
03:C2C6   8  16   SEP #$10
03:C2C8   8   8   LDA #$06
03:C2CA   8   8   STA $03           ; Select the second arrival gate.
03:C2CC   8   8   RTS
```

### 03:C2CD

Signal all inward children to release.

```asm
; Source    M   X   Instruction       Interpretation
03:C2CD   8   8   LDA $35
03:C2CF   8   8   BNE $03:C2E2      ; Require zero remaining arrivals.
03:C2D1   8   8   LDA #$FF
03:C2D3   8   8   STA $35           ; Write the negative release sentinel $FF.
03:C2D5   8   8   LDA $33
03:C2D7   8   8   CLC
03:C2D8   8   8   ADC #$04
03:C2DA   8   8   JSL $08C690       ; Start sequence 4 + local level.
03:C2DE   8   8   LDA #$08
03:C2E0   8   8   STA $03           ; Advance to the completion check.
03:C2E2   8   8   RTS
```

### 03:C2E3

Publish the level-specific collision rectangle.

```asm
; Source    M   X   Instruction       Interpretation
03:C2E3   8   8   JSL $08C673       ; Advance the sequence.
03:C2E7   8   8   LDA $0F
03:C2E9   8   8   BPL $03:C30F      ; Wait for flag bit 7.
03:C2EB   8   8   LDA $33
03:C2ED   8   8   CLC
03:C2EE   8   8   ADC #$00
03:C2F0   8   8   JSL $08C690       ; Select the base sequence by local level.
03:C2F4   8   8   REP #$20
03:C2F6  16   8   LDA $33
03:C2F8  16   8   AND #$00FF
03:C2FB  16   8   STA $0000         ; Preserve zero-extended level in absolute scratch.
03:C2FE  16   8   ASL A
03:C2FF  16   8   ASL A
03:C300  16   8   CLC
03:C301  16   8   ADC $0000         ; The two ASLs followed by this addition form 5 * level.
03:C304  16   8   ADC #$D46A
03:C307  16   8   STA $20           ; Install $D46A + 5 * level. Half extents are 11, 19 or 27 pixels.
03:C309  16   8   SEP #$20
03:C30B   8   8   LDA #$0A
03:C30D   8   8   STA $03           ; Point to the idle return until the outer timer finishes.
03:C30F   8   8   RTS               ; The last assembly entry is this return.
```

### 03:C310

Evaluate contact after the current pursuit step.

```asm
; Source    M   X   Instruction       Interpretation
03:C310   8   8   LDX $03
03:C312   8   8   JSR ($C338,X)     ; Call the current step first.
03:C315   8   8   LDA $1F1D
03:C318   8   8   BNE $03:C334      ; A nonzero global gate skips contact.
03:C31A   8   8   LDA $09FF
03:C31D   8   8   AND #$7F
03:C31F   8   8   BEQ $03:C334      ; Zero player HP after masking bit 7 also skips it.
03:C321   8   8   REP #$10
03:C323   8  16   LDX #$09D8        ; Use the player slot as candidate.
03:C326   8  16   JSL $08D865       ; Inclusive overlap returns carry with A byte and indexes wide.
03:C32A   8  16   SEP #$10
03:C32C   8   8   BCC $03:C334      ; Narrowing the indexes preserved carry. Miss continues to visibility.
03:C32E   8   8   LDA #$06
03:C330   8   8   STA $02           ; Contact can override even a departure selected earlier in this visit.
03:C332   8   8   STZ $03           ; Start capture at step zero.
03:C334   8   8   JML $00D859       ; Tail-call visibility processing.
```

### 03:C342

Sample the target once per pursuit cycle.

```asm
; Source    M   X   Instruction       Interpretation
03:C342   8   8   REP #$20
03:C344  16   8   LDA $09DD
03:C347  16   8   STA $38           ; Remember integer player X.
03:C349  16   8   LDA $09E0
03:C34C  16   8   STA $3A           ; Remember integer player Y.
03:C34E  16   8   SEP #$20
03:C350   8   8   LDA #$02
03:C352   8   8   STA $03           ; Begin steering on a subsequent visit.
03:C354   8   8   RTS
```

### 03:C355

Approach the frozen target and test a strict 24-pixel box.

```asm
; Source    M   X   Instruction       Interpretation
03:C355   8   8   JSR $C596         ; Steer before testing the remaining distance.
03:C358   8   8   REP #$20
03:C35A  16   8   LDA $05
03:C35C  16   8   SEC
03:C35D  16   8   SBC $38
03:C35F  16   8   BPL $03:C365      ; Negate negative X differences as words.
03:C361  16   8   EOR #$FFFF
03:C364  16   8   INC A
03:C365  16   8   CMP #$0018
03:C368  16   8   BCS $03:C384      ; A magnitude of 24 or more skips the next step.
03:C36A  16   8   LDA $08
03:C36C  16   8   SEC
03:C36D  16   8   SBC $3A
03:C36F  16   8   BPL $03:C375      ; Take the magnitude of the Y difference.
03:C371  16   8   EOR #$FFFF
03:C374  16   8   INC A
03:C375  16   8   CMP #$0018
03:C378  16   8   BCS $03:C384      ; Require both axes below 24.
03:C37A  16   8   SEP #$20
03:C37C   8   8   LDA #$05
03:C37E   8   8   STA $34           ; Continue moving for five more visits.
03:C380   8   8   LDA #$04
03:C382   8   8   STA $03           ; Switch to the timed step.
03:C384   8   8   SEP #$20
03:C386   8   8   BRA $03:C3A3      ; Check the live player exit threshold on both outcomes.
```

### 03:C388

Continue moving before pausing.

```asm
; Source    M   X   Instruction       Interpretation
03:C388   8   8   JSR $C596         ; Keep the same target.
03:C38B   8   8   DEC $34
03:C38D   8   8   BNE $03:C397      ; Count five visits.
03:C38F   8   8   LDA #$0F
03:C391   8   8   STA $34           ; Start a 15-visit pause.
03:C393   8   8   LDA #$06
03:C395   8   8   STA $03           ; Select the pause step.
03:C397   8   8   BRA $03:C3A3      ; Continue testing the exit threshold.
```

### 03:C399

Pause and check whether the player passed this station.

```asm
; Source    M   X   Instruction       Interpretation
03:C399   8   8   JSL $08C673       ; Only advance the sequence during the pause.
03:C39D   8   8   DEC $34
03:C39F   8   8   BNE $03:C3A3      ; Retain the pause until zero.
03:C3A1   8   8   STZ $03           ; Request another target sample.
03:C3A3   8   8   REP #$20
03:C3A5  16   8   LDA $09DD
03:C3A8  16   8   CMP $3C           ; Compare live player X to the saved station boundary.
03:C3AA  16   8   SEP #$20
03:C3AC   8   8   BCC $03:C3BB      ; Unsigned below stays in pursuit.
03:C3AE   8   8   LDA $33
03:C3B0   8   8   CLC
03:C3B1   8   8   ADC #$13
03:C3B3   8   8   JSL $08C690       ; Start escape sequence $13 + local level.
03:C3B7   8   8   LDA #$08
03:C3B9   8   8   STA $03           ; Select the escape completion step.
03:C3BB   8   8   RTS
```

### 03:C3BC

An escape increases the next local level.

```asm
; Source    M   X   Instruction       Interpretation
03:C3BC   8   8   JSL $08C673
03:C3C0   8   8   LDA $0F
03:C3C2   8   8   BPL $03:C3DB      ; Wait for sequence flag bit 7.
03:C3C4   8   8   LDA $33
03:C3C6   8   8   CMP #$02
03:C3C8   8   8   BEQ $03:C3CD      ; Level two remains two.
03:C3CA   8   8   INC A
03:C3CB   8   8   STA $33           ; Otherwise increment only the local byte.
03:C3CD   8   8   LDA #$20
03:C3CF   8   8   STA $36           ; Start a 32-visit departure interval.
03:C3D1   8   8   LDA #$03
03:C3D3   8   8   STA $37           ; Initialize mask three.
03:C3D5   8   8   LDA #$04
03:C3D7   8   8   STA $02           ; Enter departure. The caller still tests contact.
03:C3D9   8   8   STZ $03           ; Reset the inner step.
03:C3DB   8   8   RTS
```

### 03:C3DC

Run handoff logic and the two-stage departure timer.

```asm
; Source    M   X   Instruction       Interpretation
03:C3DC   8   8   LDX $03
03:C3DE   8   8   JSR ($C40C,X)     ; Dispatch the handoff step before decrementing.
03:C3E1   8   8   DEC $36
03:C3E3   8   8   BNE $03:C3F1      ; A nonzero timer goes directly to the visibility gate.
03:C3E5   8   8   LDA $37
03:C3E7   8   8   BMI $03:C407      ; When bit 7 is already set, the second expiry ends the phase.
03:C3E9   8   8   ORA #$80
03:C3EB   8   8   STA $37           ; Mark the second interval.
03:C3ED   8   8   LDA #$20
03:C3EF   8   8   STA $36           ; Reload 32 for that interval.
03:C3F1   8   8   LDA $37
03:C3F3   8   8   BMI $03:C3FC      ; Use the complementary test in the second interval.
03:C3F5   8   8   AND $09CC
03:C3F8   8   8   BEQ $03:C40B      ; During the first interval skip visibility when masked phase is zero.
03:C3FA   8   8   BRA $03:C403      ; Other phases reach the tail call.
```

### 03:C3FC

Invert the visibility gate during the second interval.

```asm
; Source    M   X   Instruction       Interpretation
03:C3FC   8   8   AND #$0F
03:C3FE   8   8   AND $09CC
03:C401   8   8   BNE $03:C40B      ; Use only low mask bits and skip on nonzero.
03:C403   8   8   JML $00D859       ; Run the visibility service otherwise.
```

### 03:C407

Finish departure regardless of child acknowledgments.

```asm
; Source    M   X   Instruction       Interpretation
03:C407   8   8   LDA #$04
03:C409   8   8   STA $01           ; Select main state 4 after the second expiry.
03:C40B   8   8   RTL               ; Return to the slot pass.
```

### 03:C412

Allocate the next station at most once.

```asm
; Source    M   X   Instruction       Interpretation
03:C412   8   8   LDA $0B
03:C414   8   8   CMP #$02
03:C416   8   8   BEQ $03:C433      ; Subtype two skips the successor.
03:C418   8   8   JSL $00DAE5       ; Find a free type 3 slot at $0D18..$10D8 exclusive in $40-byte steps. Returns word indexes.
```

### 03:C41C

Transfer only the successor identity, subtype and level.

```asm
; Source    M   X   Instruction       Interpretation
03:C41C   8  16   BNE $03:C431      ; Pool exhaustion skips the successor but continues departure.
03:C41E   8  16   INC $0000,X       ; Activate the returned slot.
03:C421   8  16   LDA #$3D
03:C423   8  16   STA $000A,X       ; Publish another ID $3D.
03:C426   8  16   LDA $0B
03:C428   8  16   INC A
03:C429   8  16   STA $000B,X       ; Use the next subtype. Its setup supplies coordinates.
03:C42C   8  16   LDA $33
03:C42E   8  16   STA $0033,X       ; Copy the local level into the successor.
03:C431   8  16   SEP #$10          ; Restore byte indexes.
```

### 03:C433

Start the outbound group.

```asm
; Source    M   X   Instruction       Interpretation
03:C433   8   8   STZ $35           ; Reset the outstanding count.
03:C435   8   8   LDA #$07
03:C437   8   8   STA $0000         ; Countdown from seven.
03:C43A   8   8   JSL $00DA7D       ; Request type 0 slots. Later loop entries already have wide indexes.
```

### 03:C43E

Create outbound children in descending order.

```asm
; Source    M   X   Instruction       Interpretation
03:C43E   8  16   BNE $03:C450      ; Failure ends attempts immediately.
03:C440   8  16   JSR $C5CC         ; Set link and origin.
03:C443   8  16   LDA $0000
03:C446   8  16   ORA #$80
03:C448   8  16   STA $000B,X       ; Write subtypes $87 down to $80.
03:C44B   8  16   DEC $0000
03:C44E   8  16   BPL $03:C43A      ; Loop through zero.
03:C450   8  16   SEP #$10          ; Restore byte indexes.
03:C452   8   8   LDA #$0A
03:C454   8   8   JSL $08C690       ; Select sequence $0A.
03:C458   8   8   LDA #$02
03:C45A   8   8   STA $03           ; Start checking the remaining count.
03:C45C   8   8   RTS
```

### 03:C45D

Release the delayed outbound group.

```asm
; Source    M   X   Instruction       Interpretation
03:C45D   8   8   LDA $35
03:C45F   8   8   CMP #$04
03:C461   8   8   BNE $03:C46B      ; Require exactly four outstanding entries.
03:C463   8   8   LDA #$FF
03:C465   8   8   STA $35           ; Signal by setting the parent count negative.
03:C467   8   8   LDA #$04
03:C469   8   8   STA $03           ; Select the idle step.
03:C46B   8   8   RTS               ; Idle returns immediately.
```

### 03:C46C

Dispatch capture then process visibility.

```asm
; Source    M   X   Instruction       Interpretation
03:C46C   8   8   LDX $03
03:C46E   8   8   JSR ($C475,X)     ; Six even offsets select the capture steps.
03:C471   8   8   JML $00D859       ; All steps return here.
```

### 03:C481

Hold other update classes and keep this scanner dispatchable.

```asm
; Source    M   X   Instruction       Interpretation
03:C481   8   8   JSL $08DC64       ; Shared player setup saves caller status.
03:C485   8   8   LDA #$7F
03:C487   8   8   STA $1F25         ; Begin writing $7F to eight adjacent global gates.
03:C48A   8   8   STA $1F26
03:C48D   8   8   STA $1F27         ; The enemy scheduler reads $1F27.
03:C490   8   8   STA $1F28
03:C493   8   8   STA $1F29
03:C496   8   8   STA $1F2A
03:C499   8   8   STA $1F2B
03:C49C   8   8   STA $1F2C         ; Complete the range through $1F2C.
03:C49F   8   8   LDA #$80
03:C4A1   8   8   STA $00           ; Set the negative active byte so the restricted pass still calls this actor.
03:C4A3   8   8   LDA #$01
03:C4A5   8   8   STA $09E6         ; Write one to player +$0E.
03:C4A8   8   8   LDY #$80
03:C4AA   8   8   LDA #$FF
03:C4AC   8   8   JSL $0084FB       ; Call the shared wrapper with byte arguments. It restores status and indexes.
03:C4B0   8   8   LDA #$02
03:C4B2   8   8   STA $03           ; Select alignment.
03:C4B4   8   8   RTS
```

### 03:C4B5

Move X one integer pixel toward the current player position.

```asm
; Source    M   X   Instruction       Interpretation
03:C4B5   8   8   REP #$20
03:C4B7  16   8   LDX #$00          ; X counts changed axes.
03:C4B9  16   8   LDA $05
03:C4BB  16   8   CMP $09DD
03:C4BE  16   8   BEQ $03:C4C9      ; Equal X needs no write.
03:C4C0  16   8   BCS $03:C4C5      ; Larger scanner X takes the decrement.
03:C4C2  16   8   INC A
03:C4C3  16   8   BRA $03:C4C6      ; Smaller X just incremented.
```

### 03:C4C5

Track each changed axis separately.

```asm
; Source    M   X   Instruction       Interpretation
03:C4C5  16   8   DEC A
03:C4C6  16   8   INX
03:C4C7  16   8   STA $05           ; Write adjusted X and count that movement.
03:C4C9  16   8   LDA $08
03:C4CB  16   8   CMP $09E0
03:C4CE  16   8   BEQ $03:C4D9      ; Equal Y skips its adjustment.
03:C4D0  16   8   BCS $03:C4D5      ; Larger Y takes the decrement.
03:C4D2  16   8   INC A
03:C4D3  16   8   BRA $03:C4D6      ; Smaller Y just incremented.
```

### 03:C4D5

Require one visit with neither axis moving.

```asm
; Source    M   X   Instruction       Interpretation
03:C4D5  16   8   DEC A
03:C4D6  16   8   INX
03:C4D7  16   8   STA $08           ; Publish updated Y.
03:C4D9  16   8   SEP #$20
03:C4DB   8   8   CPX #$00
03:C4DD   8   8   BNE $03:C4F4      ; Even a final one-pixel movement defers the next step.
03:C4DF   8   8   STZ $00C9         ; Zero the first control byte.
03:C4E2   8   8   LDA #$83
03:C4E4   8   8   STA $00CA         ; Set the second control byte to $83.
03:C4E7   8   8   STZ $00CB         ; Clear the first ramp channel.
03:C4EA   8   8   STZ $00CC         ; Clear the second.
03:C4ED   8   8   STZ $00CD         ; Clear the third.
03:C4F0   8   8   LDA #$04
03:C4F2   8   8   STA $03           ; Select ramp-up.
03:C4F4   8   8   RTS
```

### 03:C4F5

Raise three mirrored bytes over 16 visits.

```asm
; Source    M   X   Instruction       Interpretation
03:C4F5   8   8   LDA $00CB
03:C4F8   8   8   INC A
03:C4F9   8   8   STA $00CB         ; Increment the common level.
03:C4FC   8   8   STA $00CC         ; Mirror to the next byte.
03:C4FF   8   8   STA $00CD         ; Mirror to the third byte.
03:C502   8   8   CMP #$10
03:C504   8   8   BNE $03:C517      ; Wait for exactly $10.
03:C506   8   8   LDA #$3C
03:C508   8   8   STA $34           ; Arm a 60-visit hold.
03:C50A   8   8   LDA $33
03:C50C   8   8   CLC
03:C50D   8   8   ADC #$07
03:C50F   8   8   JSL $08C690       ; Select sequence 7 + local level.
03:C513   8   8   LDA #$06
03:C515   8   8   STA $03           ; Enter the hold.
03:C517   8   8   RTS
```

### 03:C518

Commit one capture only on hold expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:C518   8   8   JSL $08C673       ; Advance the current sequence.
03:C51C   8   8   JSR $C5FA         ; Consume a nonzero low-seven-bit event marker through the local helper.
03:C51F   8   8   DEC $34
03:C521   8   8   BNE $03:C532      ; Decrement the timer each visit and leave the shared count alone until zero.
03:C523   8   8   LDA $1F59         ; Read the shared count.
03:C526   8   8   CMP #$03
03:C528   8   8   BEQ $03:C52E      ; Equality with three alone bypasses the increment.
03:C52A   8   8   INC A
03:C52B   8   8   STA $1F59         ; Write the incremented byte. The normal chain therefore reaches at most three.
03:C52E   8   8   LDA #$08
03:C530   8   8   STA $03           ; Select ramp-down.
03:C532   8   8   RTS
```

### 03:C533

Reverse the ramp and clear the update gates.

```asm
; Source    M   X   Instruction       Interpretation
03:C533   8   8   LDA $00CB
03:C536   8   8   DEC A
03:C537   8   8   STA $00CB         ; Store the decremented common byte.
03:C53A   8   8   STA $00CC         ; Mirror to the second.
03:C53D   8   8   STA $00CD         ; Mirror to the third.
03:C540   8   8   BNE $03:C57A      ; Keep the restrictions until zero.
03:C542   8   8   STZ $00C9         ; Clear the control pair.
03:C545   8   8   STZ $00CA
03:C548   8   8   JSL $08DC9C       ; Invoke the player release helper.
03:C54C   8   8   STZ $1F25         ; Clear the eight gates without restoring their prior contents.
03:C54F   8   8   STZ $1F26
03:C552   8   8   STZ $1F27         ; Clear the enemy scheduler gate.
03:C555   8   8   STZ $1F28
03:C558   8   8   STZ $1F29
03:C55B   8   8   STZ $1F2A
03:C55E   8   8   STZ $1F2B
03:C561   8   8   STZ $1F2C         ; End the gate range.
03:C564   8   8   LDA #$01
03:C566   8   8   STA $00           ; Restore the ordinary active byte.
03:C568   8   8   LDY #$FF
03:C56A   8   8   LDA #$FE
03:C56C   8   8   JSL $0084FB       ; Call the corresponding wrapper on release.
03:C570   8   8   LDA #$15
03:C572   8   8   JSL $08C690       ; Select sequence $15.
03:C576   8   8   LDA #$0A
03:C578   8   8   STA $03           ; Await completion.
03:C57A   8   8   RTS
```

### 03:C57B

A capture ends through the same departure timer.

```asm
; Source    M   X   Instruction       Interpretation
03:C57B   8   8   JSL $08C673
03:C57F   8   8   LDA $0F
03:C581   8   8   BPL $03:C591      ; Wait for the sequence end.
03:C583   8   8   LDA #$20
03:C585   8   8   STA $36           ; Start a 32-visit interval.
03:C587   8   8   LDA #$03
03:C589   8   8   STA $37           ; Set the initial mask to three.
03:C58B   8   8   LDA #$04
03:C58D   8   8   STA $02           ; Choose departure without incrementing the local level.
03:C58F   8   8   STZ $03           ; Reset the inner step.
03:C591   8   8   RTS
```

### 03:C592

Terminal state.

```asm
; Source    M   X   Instruction       Interpretation
03:C592   8   8   JML $00DB5C       ; Free local state via $00:DB5C. This bypasses the camera-link clear at $00:DB4B.
```

### 03:C596

Advance toward a previously sampled target.

```asm
; Source    M   X   Instruction       Interpretation
03:C596   8   8   REP #$20
03:C598  16   8   LDA $05
03:C59A  16   8   STA $0000         ; Place scanner X in absolute scratch.
03:C59D  16   8   LDA $08
03:C59F  16   8   STA $0002         ; Place scanner Y.
03:C5A2  16   8   LDA $38
03:C5A4  16   8   STA $0004         ; Copy target X.
03:C5A7  16   8   LDA $3A
03:C5A9  16   8   STA $0006         ; Copy target Y.
03:C5AC  16   8   SEP #$20
03:C5AE   8   8   JSL $08DD85       ; The direction helper returns a byte via $06:B04F with caller widths restored.
03:C5B2   8   8   ASL A
03:C5B3   8   8   ASL A
03:C5B4   8   8   TAX               ; Multiply a direction 0..31 by four.
03:C5B5   8   8   REP #$20
03:C5B7  16   8   LDA $F324,X
03:C5BA  16   8   STA $1A           ; Load signed horizontal speed.
03:C5BC  16   8   LDA $F326,X
03:C5BF  16   8   STA $1C           ; Load signed upward speed. Cardinal magnitudes are 512 subpixels per update.
03:C5C1  16   8   SEP #$20
03:C5C3   8   8   JSL $00D9AF       ; Integrate stored velocities without acceleration.
03:C5C7   8   8   JSL $08C673       ; Advance the animation.
03:C5CB   8   8   RTS
```

### 03:C5CC

Initialize a type 0 ID $14 child with a direct parent link.

```asm
; Source    M   X   Instruction       Interpretation
03:C5CC   8  16   INC $35           ; Increment the parent count only on a successful allocation.
03:C5CE   8  16   INC $0000,X       ; Activate the child.
03:C5D1   8  16   LDA #$14
03:C5D3   8  16   STA $000A,X       ; Assign ID $14.
03:C5D6   8  16   LDA $18
03:C5D8   8  16   STA $0018,X       ; Copy resource page.
03:C5DB   8  16   LDA $16
03:C5DD   8  16   STA $0016,X       ; Copy sequence group.
03:C5E0   8  16   LDA $11
03:C5E2   8  16   AND #$BF
03:C5E4   8  16   STA $0011,X       ; Copy attributes without bit 6.
03:C5E7   8  16   REP #$20
03:C5E9  16  16   LDA $05
03:C5EB  16  16   STA $0029,X       ; Save integer center X in child +$29.
03:C5EE  16  16   LDA $08
03:C5F0  16  16   STA $002B,X       ; Save integer center Y in child +$2B.
03:C5F3  16  16   TDC
03:C5F4  16  16   STA $002D,X       ; Store parent D at +$2D.
03:C5F7  16  16   SEP #$20          ; Return with byte A and word indexes.
03:C5F9   8  16   RTS
```

### 03:C5FA

Gate one local sequence event.

```asm
; Source    M   X   Instruction       Interpretation
03:C5FA   8   8   LDA $0F
03:C5FC   8   8   AND #$7F
03:C5FE   8   8   BEQ $03:C608      ; Return if the low seven marker bits are zero.
03:C600   8   8   STZ $0F           ; Otherwise clear the marker before the external request.
```

### 00:D001

Type 0 directory used by the linked children.

```asm
; Source    M   X   Instruction       Interpretation
00:D001   8   8   LDA $0A
00:D003   8   8   ASL A
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; ID $14 selects offset $28 in the distinct table at $F59A.
```

### 00:F630

Type 0 ID $14 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F630   8   8   JSL $03C609       ; Enter the linked child controller.
00:F634   8   8   RTS
```

### 03:C609

Dispatch the linked child.

```asm
; Source    M   X   Instruction       Interpretation
03:C609   8   8   LDX $01
03:C60B   8   8   JMP ($C60E,X)     ; Offsets zero, two and four select setup, active and release.
```

### 03:C614

Inward children start 264 pixels from the parent on each moving axis.

```asm
; Source    M   X   Instruction       Interpretation
03:C614   8   8   LDA $0B
03:C616   8   8   BMI $03:C638      ; Negative subtype selects the outbound path.
03:C618   8   8   ASL A
03:C619   8   8   ASL A
03:C61A   8   8   TAX               ; Use a four-byte stride for each of eight entries.
03:C61B   8   8   REP #$21
03:C61D  16   8   LDA $29
03:C61F  16   8   ADC $D491,X
03:C622  16   8   STA $05           ; Compute X from center plus signed offset.
03:C624  16   8   LDA $2B
03:C626  16   8   CLC
03:C627  16   8   ADC $D493,X
03:C62A  16   8   STA $08           ; Compute Y from center plus signed offset.
03:C62C  16   8   LDA $D4B1,X
03:C62F  16   8   STA $1A           ; Set X speed.
03:C631  16   8   LDA $D4B3,X
03:C634  16   8   STA $1C           ; Set upward Y speed. Magnitudes are zero or 3072 subpixels per update.
03:C636  16   8   BRA $03:C651      ; Skip the outbound table.
```

### 03:C638

Outbound children start at the center and share the initialization tail.

```asm
; Source    M   X   Instruction       Interpretation
03:C638   8   8   AND #$7F          ; Clear the direction flag. This branch arrives with byte A.
03:C63A   8   8   ASL A
03:C63B   8   8   ASL A
03:C63C   8   8   TAX               ; Multiply the low index by four.
03:C63D   8   8   REP #$20
03:C63F  16   8   LDA $29
03:C641  16   8   STA $05           ; Start at center X.
03:C643  16   8   LDA $2B
03:C645  16   8   STA $08           ; Start at center Y.
03:C647  16   8   LDA $D4D1,X
03:C64A  16   8   STA $1A           ; Set outbound X speed.
03:C64C  16   8   LDA $D4D3,X
03:C64F  16   8   STA $1C           ; Set outbound upward Y speed.
03:C651  16   8   SEP #$20
03:C653   8   8   STZ $12           ; Clear local display selector.
03:C655   8   8   STZ $1F           ; Clear horizontal acceleration.
03:C657   8   8   STZ $1E           ; Clear vertical acceleration.
03:C659   8   8   LDA $0B
03:C65B   8   8   AND #$7F
03:C65D   8   8   CLC
03:C65E   8   8   ADC #$0B
03:C660   8   8   JSL $08C690       ; Select sequence $0B plus low subtype.
03:C664   8   8   LDA #$02
03:C666   8   8   STA $01           ; Select active child state.
03:C668   8   8   STZ $02           ; Reset the movement step.
03:C66A   8   8   JML $00D859       ; Update visibility.
```

### 03:C66E

Choose inward or outbound movement.

```asm
; Source    M   X   Instruction       Interpretation
03:C66E   8   8   LDA $0B
03:C670   8   8   BMI $03:C6B4      ; Subtype bit 7 bypasses the inward table.
03:C672   8   8   LDX $02
03:C674   8   8   JSR ($C67B,X)     ; Dispatch approach or wait.
03:C677   8   8   JML $00D859       ; Continue through visibility.
```

### 03:C67F

Compare integer coordinates before moving.

```asm
; Source    M   X   Instruction       Interpretation
03:C67F   8   8   REP #$20
03:C681  16   8   LDA $05
03:C683  16   8   CMP $29
03:C685  16   8   BNE $03:C68D      ; Unequal X requires another movement.
03:C687  16   8   LDA $08
03:C689  16   8   CMP $2B
03:C68B  16   8   BEQ $03:C694      ; Only exact Y as well acknowledges arrival.
03:C68D  16   8   SEP #$20
03:C68F   8   8   JSL $00D9AF       ; The eight inbound table pairs cancel their initial offset after 22 movements. Arrival is checked on the following visit.
03:C693   8   8   RTS
```

### 03:C694

Acknowledge arrival once.

```asm
; Source    M   X   Instruction       Interpretation
03:C694  16   8   SEP #$20
03:C696   8   8   LDA #$02
03:C698   8   8   STA $02           ; Switch to the waiting step.
03:C69A   8   8   REP #$10
03:C69C   8  16   LDX $2D           ; Fetch the parent address.
03:C69E   8  16   DEC $0035,X       ; Decrement the parent byte.
03:C6A1   8  16   SEP #$10          ; Restore narrow indexes.
03:C6A3   8   8   RTS
```

### 03:C6A4

Wait for the shared release signal.

```asm
; Source    M   X   Instruction       Interpretation
03:C6A4   8   8   REP #$10
03:C6A6   8  16   LDX $2D
03:C6A8   8  16   LDA $0035,X       ; Read parent +$35.
03:C6AB   8  16   SEP #$10
03:C6AD   8   8   BPL $03:C6B3      ; Remain while its sign bit is clear.
03:C6AF   8   8   LDA #$04
03:C6B1   8   8   STA $01           ; Otherwise schedule release.
03:C6B3   8   8   RTS
```

### 03:C6B4

Outbound axis children wait for the second signal.

```asm
; Source    M   X   Instruction       Interpretation
03:C6B4   8   8   CMP #$84
03:C6B6   8   8   BCC $03:C6CD      ; Subtypes $80..$83 move immediately.
03:C6B8   8   8   LDA $02
03:C6BA   8   8   BNE $03:C6CD      ; Once latched, $84..$87 also move.
03:C6BC   8   8   REP #$10
03:C6BE   8  16   LDX $2D
03:C6C0   8  16   LDA $0035,X       ; Read the owner count.
03:C6C3   8  16   SEP #$10
03:C6C5   8   8   BPL $03:C6C9      ; Nonnegative values preserve the wait.
03:C6C7   8   8   INC $02           ; Latch readiness. Movement starts on the following visit.
03:C6C9   8   8   JML $00D859       ; Refresh visibility without moving.
```

### 03:C6CD

Move outbound and acknowledge crossing the camera window.

```asm
; Source    M   X   Instruction       Interpretation
03:C6CD   8   8   JSL $00D9AF       ; Integrate one velocity step.
03:C6D1   8   8   REP #$20
03:C6D3  16   8   LDA $05
03:C6D5  16   8   SEC
03:C6D6  16   8   SBC $1E5D
03:C6D9  16   8   CLC
03:C6DA  16   8   ADC #$0020
03:C6DD  16   8   CMP #$0140
03:C6E0  16   8   BCS $03:C6F1      ; Reject X outside the relative interval [-32,288), using wrapped unsigned arithmetic.
03:C6E2  16   8   LDA $08
03:C6E4  16   8   SEC
03:C6E5  16   8   SBC $1E60
03:C6E8  16   8   CLC
03:C6E9  16   8   ADC #$0010
03:C6EC  16   8   CMP #$0100
03:C6EF  16   8   BCC $03:C701      ; Inside Y interval [-16,240) continues through visibility.
03:C6F1  16   8   SEP #$20
03:C6F3   8   8   REP #$10
03:C6F5   8  16   LDX $2D
03:C6F7   8  16   DEC $0035,X       ; On exit decrement the parent count at the linked address.
03:C6FA   8  16   SEP #$10
03:C6FC   8   8   LDA #$04
03:C6FE   8   8   STA $01           ; Schedule child release.
03:C700   8   8   RTL
```

### 03:C701

Outbound continuation inside the window.

```asm
; Source    M   X   Instruction       Interpretation
03:C701  16   8   SEP #$20
03:C703   8   8   JML $00D859       ; Tail-call visibility with byte A.
```

### 03:C707

Release a finished child.

```asm
; Source    M   X   Instruction       Interpretation
03:C707   8   8   JML $00DB5C       ; Free this type 0 slot without touching a linked camera event.
```

### 00:D1E3

Restricted enemy pass relevant to the capture lock.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD               ; D points at the current enemy slot.
00:D1E9  16   8   SEP #$30
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Skip zero active bytes.
00:D1EF   8   8   BPL $00:D1F6      ; Positive active records skip normal actor logic.
00:D1F1   8   8   JSR $D21B         ; A negative active byte, including the scanner $80, enters dispatch.
00:D1F4   8   8   BRA $00:D1FE      ; Recheck the scheduler gate after returning.
```

### 00:D1F6

Release changes the remainder of the slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D1F6   8   8   LDA $0E
00:D1F8   8   8   BPL $00:D1FE      ; The positive branch can refresh visibility only.
00:D1FA   8   8   JSL $00D834       ; Call the visibility service.
00:D1FE   8   8   LDA $1F27
00:D201   8   8   BEQ $00:D1D0      ; Clearing $1F27 returns processing to the ordinary slot path.
00:D203   8   8   REP #$21
00:D205  16   8   TDC
00:D206  16   8   ADC #$0040        ; Step by $40.
00:D209  16   8   CMP #$10D8
00:D20C  16   8   BCC $00:D1E8      ; Continue below $10D8 exclusive.
00:D20E  16   8   SEP #$30
00:D210   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `tools/parity/test_x2_scanner_route.py`

## Open questions

- The stage 05 original_object with id 61 and subtype 0 matches this placement. LevelEntityLoader delegates to available factories. The X2 content registrations reviewed do not establish a scanner controller. Preserve the type 0 fragment links, the per-station +$33 and the independent tally at $1F59.
- test_x2_scanner_route.py follows the unmodified X2 image from stage 05 checkpoint 1, HP 16, seed $634B. It supplies the initial map, queue and task boundaries and idle coprocessor status. From the first normal $D2=4 visit zero, hold $0100 over [36,92), [239,263), [320,2025). Substitute $8180 on [400,1720) except multiples of 20, and use $0200 over [156,169). Give zero elsewhere. The two resource jobs start at 363 and 1839, polling 12 and 18 times respectively. No scanner, player position, map change or capture count is injected during play. Times count CPU gameplay passes and exclude any independent video clock.
- Successor allocation is attempted once. Both sequences advance after a failed child allocation. In the exit sequence the signal requires a count of exactly four. A partial set or several departures before the parent next runs can miss the equality. The independent exit timer still advances.
- Three cases are evidenced by the placement and the increment-until-subtype-two producer. The table accesses do not clamp arbitrary external inputs. The static widths assume the ordinary DBR $06 setup at $00:8038..803B. Program-bank indirect dispatch uses its own bank. Audio content, rendered effects and the downstream ID $33 AI are outside this review.
- The placed scanner takes $0D18 at t384. The three threshold successes are 420, 694 and 955, initialization 421, 695 and 956. The first successor gets $0ED8 at t637 and can already test its threshold in that ascending scan. The second gets the earlier $0E58 at 954, deferring its first check to 955. Player X advances from 4862 to 4866 on 944→945. Station one finishes its escape on 953 and passes level one to station two. Contacts at 510 and 1445 select capture. After alignment, the 16-step rise and 60-step hold, $03:C52B writes counts one and two on 602 and 1555. The eight $7F gates clear on 618 and 1571. The three owners retire at 701, 1018, 1654. The route carries two to Raider Killer at t2023.
- Controlled checks start each subtype at threshold minus one then equality. A stationary centered player reaches the hold on t92, the count update on 152 and gate release on 168 relative to the successful threshold visit. A count already at three remains three. With descriptor $A153 on the player and facing offsets zero, the scanner box includes |dx| up to 17, 25 or 33 and |dy| up to 25, 33 or 41 at levels 0, 1 or 2. Measure dy from player Y minus one. Exact edges still override the pending escape at threshold 5344 because $03:C326 checks contact after the local step. One pixel beyond leaves escape step eight armed. The extents apply to that descriptor only.
