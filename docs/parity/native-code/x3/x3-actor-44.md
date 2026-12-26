# X3 — Three linked actors follow commands from actor $5F

The X3 type 3 loop uses byte registers and doubles +$0A. Selector $44 has no direct records among 1,637 stage events. The $5F path allocates three independent $40-byte enemy slots and records its direct page as their parent. Each child follows the parent before processing its own command, testing interactions and stepping animation. Changed commands reset the script without publishing status until a later unchanged update. Simulate this order even on the update that observes parent state 4. No $5F placements either. The separate $01F02D literal $44 belongs to the $02D859 pool with $20-byte stride. Descriptor words assume DBR $06 from $008036. The default $EA41 byte tuple is (+6,+40,42,24), replaced by $EA45 (0,+40,30,24) on requests 2 through 4. Stage $0D event 30 is $5E (Sigma per docs/bosses/X3.md). Its state 4 phase $0E converts that slot to $5F. This links the controller without identifying a separate named stage event.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child | +$01 | 1 | Even state selects a word. Retirement becomes effective on the next dispatch. | `07:8E07`, `07:8E28`, `07:8E82`, `07:8F19` |
| Child | +$0B | 1 | Even part offset 0, 2 or 4 indexes both tables. | `07:8E33`, `07:8E8D`, `05:9E85`, `05:9E95`, `05:9EA7` |
| Child | +$05 | 2 | Integer X follows the parent without the fractional byte. | `07:8F09` |
| Child | +$08 | 2 | Integer Y follows the parent. | `07:8F0E` |
| Child | +$0F | 1 | Feedback byte published before animation advances. | `07:8EB2`, `07:8ECC`, `07:8EFC` |
| Child | +$11 | 1 | Flags reset to $39 each sync. Part 2 later clears bit 4. | `07:8F1D`, `07:8EBC` |
| Child | +$12 | 1 | Submission selector 6. | `07:8E7E` |
| Child | +$20 | 2 | Descriptor offset in assumed DBR $06. Part 4 switches on command changes. | `07:8E40`, `07:8E55`, `07:8E65`, `07:8EEE`, `07:8EF3` |
| Child | +$26 | 1 | Contact damage byte initialized to 8. | `07:8E7A` |
| Child | +$27 | 1 | Initial health $7F. | `07:8E72` |
| Child | +$28 | 1 | Receiver selector $0D. | `07:8E76` |
| Child | +$30 | 1 | Countdown in state 6 unless +$33 has bit 7 set. | `07:8E1C` |
| Child | +$33 | 1 | Sign bit forces the state 6 service. | `07:8E18` |
| Child | +$34 | 1 | Last script request for this part. | `07:8E4B`, `07:8E5C`, `07:8E6E`, `07:8EAB`, `07:8EC5`, `07:8ED9` |
| Child | +$3E | 2 | Absolute parent slot base, dereferenced without a generation check. | `07:8F04`, `07:8F2F`, `05:9ECC` |
| Parent | +$34 | 1 | Retirement control byte, distinct from child request cache. | `07:8F31` |
| Parent | +$36 | 1 | Bit 0 inhibits submission during sync. | `07:8F1F` |
| Low RAM | $0D08 | 3 | Script requests in order for parts 0, 2, 4. | `07:8EA4`, `07:8EBE`, `07:8ED2`, `05:9BF0`, `05:9BF5`, `05:9BFA` |
| Low RAM | $0D0B | 3 | One status byte per part in the same order. | `07:8EB4`, `07:8ECE`, `07:8EFE`, `05:9BE9` |
| Child | +$00 | 1 | Allocation increments the free slot activity byte. | `05:9EAF` |
| Child | +$0A | 1 | Type 3 dispatch ID $44. | `05:9EB4`, `80:DD20` |
| Child | +$16 | 1 | Parent selector copied on allocation. | `05:9EB9` |
| Child | +$18 | 1 | Zeroed once on allocation. | `05:9EBC` |
| Parent | +$02 | 1 | Initialization offset 4 advances to 6 after allocation attempts. | `05:9937`, `05:9A39` |
| Parent | +$3B | 1 | Predecessor phase $0E converts $5E to $5F. | `05:9726`, `05:97F1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAB7` | `5B FC` | `80` | `80:FC5B` | `80:DD24` | Type 3 ID $44. |
| `80:FC5C` | `07 8E 07` | encoded | `07:8E07` | `80:FC5B` | Linked child. |
| `07:8E0C` | `33 8E` | `07` | `07:8E33` | `07:8E09` | State 0 initialization. |
| `07:8E0E` | `8A 8E` | `07` | `07:8E8A` | `07:8E09` | State 2 active. |
| `07:8E10` | `2D 8F` | `07` | `07:8F2D` | `07:8E09` | State 4 retirement. |
| `07:8E12` | `18 8E` | `07` | `07:8E18` | `07:8E09` | State 6 countdown. |
| `07:8E14` | `26 8E` | `07` | `07:8E26` | `07:8E09` | State 8 resume. |
| `07:8E16` | `2C 8E` | `07` | `07:8E2C` | `07:8E09` | State $0A response. |
| `07:8E38` | `3E 8E` | `07` | `07:8E3E` | `07:8E35` | Part 0 initialization. |
| `07:8E3A` | `4F 8E` | `07` | `07:8E4F` | `07:8E35` | Part 2 initialization. |
| `07:8E3C` | `60 8E` | `07` | `07:8E60` | `07:8E35` | Part 4 initialization. |
| `07:8E9E` | `A4 8E` | `07` | `07:8EA4` | `07:8E8F` | Part 0 update. |
| `07:8EA0` | `B8 8E` | `07` | `07:8EB8` | `07:8E8F` | Part 2 update. |
| `07:8EA2` | `D2 8E` | `07` | `07:8ED2` | `07:8E8F` | Part 4 update. |
| `06:EA35` | `41 EA` | `06` | `06:EA41` | `07:8EEB` | Default descriptor. High byte read at $078EF0. |
| `06:EA37` | `45 EA` | `06` | `06:EA45` | `07:8EEB` | Descriptor for commands 2 to 4. |
| `80:FAED` | `E2 FC` | `80` | `80:FCE2` | `80:DD24` | Type 3 parent $5F. |
| `80:FCE3` | `04 99 05` | encoded | `05:9904` | `80:FCE2` | Parent entry. |
| `05:9909` | `37 99` | `05` | `05:9937` | `05:9906` | Parent state zero. |
| `05:9940` | `C6 99` | `05` | `05:99C6` | `05:9939` | Parent setup stage 4. |
| `05:9A29` | `78 9E` | `05` | `05:9E78` | `05:9A28` | Request part 4. |
| `05:9A2C` | `8A 9E` | `05` | `05:9E8A` | `05:9A2B` | Request part 0. |
| `05:9A2F` | `9A 9E` | `05` | `05:9E9A` | `05:9A2E` | Request part 2. |
| `05:9E81` | `AD 9E` | `05` | `05:9EAD` | `05:9E80` | Shared constructor. |
| `05:93A7` | `26 97` | `05` | `05:9726` | `05:93A0` | Sigma state 4. |
| `05:9739` | `EF 97` | `05` | `05:97EF` | `05:9728` | Phase $0E. |
| `05:9BC3` | `E9 9B` | `05` | `05:9BE9` | `05:9BBE` | Feedback gate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Select a type 3 word with 8-bit X.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read actor ID.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX               ; $44 maps to byte offset $88.
80:DD24   8   8   JMP ($FA2F,X)     ; Use the bank $80 table.
```

### 80:FC5B

Bridge to the linked actor.

```asm
; Source    M   X   Instruction       Interpretation
80:FC5B   8   8   JSL $078E07       ; Call with M8 X8.
80:FC5F   8   8   RTS               ; Return to the pool loop.
```

### 07:8E07

State dispatch by unscaled byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:8E07   8   8   LDX $01           ; Read +$01.
07:8E09   8   8   JMP ($8E0C,X)     ; Six known words with no local bounds check.
```

### 07:8E18

State 6 checks a timed condition.

```asm
; Source    M   X   Instruction       Interpretation
07:8E18   8   8   LDA $33
07:8E1A   8   8   BMI $07:8E20      ; Negative +$33 bypasses the countdown.
07:8E1C   8   8   DEC $30           ; Zero wraps to $FF.
07:8E1E   8   8   BNE $07:8E30      ; Nonzero skips the service.
07:8E20   8   8   JSL $02DB3F       ; Call on expiry or sign set.
07:8E24   8   8   BRA $07:8E30      ; Continue to active processing.
```

### 07:8E26

Resume.

```asm
; Source    M   X   Instruction       Interpretation
07:8E26   8   8   LDA #$02
07:8E28   8   8   STA $01           ; Restore state 2.
07:8E2A   8   8   BRA $07:8E30      ; Process it now.
```

### 07:8E2C

State $0A and common continuation.

```asm
; Source    M   X   Instruction       Interpretation
07:8E2C   8   8   JSL $02DDFE       ; Call shared response.
07:8E30   8   8   JMP $8E8A         ; Run active logic.
```

### 07:8E33

Choose an initializer.

```asm
; Source    M   X   Instruction       Interpretation
07:8E33   8   8   LDX $0B           ; Read even offset +$0B.
07:8E35   8   8   JMP ($8E38,X)     ; Three words.
```

### 07:8E3E

Part 0.

```asm
; Source    M   X   Instruction       Interpretation
07:8E3E   8   8   LDA #$39
07:8E40   8   8   STA $20           ; Set pointer low byte.
07:8E42   8   8   LDA #$EA
07:8E44   8   8   STA $21           ; Complete $EA39.
07:8E46   8   8   LDA #$06
07:8E48   8   8   STA $0D08         ; Seed command 6.
07:8E4B   8   8   STA $34           ; Match its cache.
07:8E4D   8   8   BRA $07:8E70      ; Join common setup.
```

### 07:8E4F

Part 2.

```asm
; Source    M   X   Instruction       Interpretation
07:8E4F   8   8   LDA #$3D
07:8E51   8   8   STA $20           ; Set pointer low byte.
07:8E53   8   8   LDA #$EA
07:8E55   8   8   STA $21           ; Complete $EA3D.
07:8E57   8   8   LDA #$09
07:8E59   8   8   STA $0D09         ; Seed command 9.
07:8E5C   8   8   STA $34           ; Match its cache.
07:8E5E   8   8   BRA $07:8E70      ; Join common setup.
```

### 07:8E60

Part 4 and common setup.

```asm
; Source    M   X   Instruction       Interpretation
07:8E60   8   8   REP #$20          ; Widen A for $EA41.
07:8E62  16   8   LDA #$EA41
07:8E65  16   8   STA $20           ; Store the descriptor word.
07:8E67  16   8   SEP #$20          ; Restore byte A.
07:8E69   8   8   LDA #$00
07:8E6B   8   8   STA $0D0A         ; Seed command 0.
07:8E6E   8   8   STA $34           ; Copy to cache.
07:8E70   8   8   LDA #$7F
07:8E72   8   8   STA $27           ; Start at $7F health.
07:8E74   8   8   LDA #$0D
07:8E76   8   8   STA $28           ; Select receiver class $0D.
07:8E78   8   8   LDA #$08
07:8E7A   8   8   STA $26           ; Set damage 8.
07:8E7C   8   8   LDA #$06
07:8E7E   8   8   STA $12           ; Set selector 6.
07:8E80   8   8   LDA #$02
07:8E82   8   8   STA $01           ; Activate state 2.
07:8E84   8   8   LDA $34
07:8E86   8   8   JML $04B967       ; Tail-select cached script.
```

### 07:8E8A

Active processing.

```asm
; Source    M   X   Instruction       Interpretation
07:8E8A   8   8   JSR $8F02         ; Follow parent first.
07:8E8D   8   8   LDX $0B
07:8E8F   8   8   JSR ($8E9E,X)     ; Call the part update even when sync changed state.
07:8E92   8   8   JSL $04CB74       ; Check weapon interaction.
07:8E96   8   8   JSL $04CB31       ; Check player contact.
07:8E9A   8   8   JML $04B94A       ; Advance animation.
```

### 07:8EA4

Part 0 command.

```asm
; Source    M   X   Instruction       Interpretation
07:8EA4   8   8   LDA $0D08         ; Read request.
07:8EA7   8   8   CMP $34
07:8EA9   8   8   BEQ $07:8EB2      ; Unchanged publishes feedback.
07:8EAB   8   8   STA $34           ; Cache new request.
07:8EAD   8   8   JSL $04B967       ; Restart script.
07:8EB1   8   8   RTS
```

### 07:8EB2

Part 0 feedback.

```asm
; Source    M   X   Instruction       Interpretation
07:8EB2   8   8   LDA $0F
07:8EB4   8   8   STA $0D0B         ; Publish +$0F.
07:8EB7   8   8   RTS
```

### 07:8EB8

Part 2 command.

```asm
; Source    M   X   Instruction       Interpretation
07:8EB8   8   8   LDA $11
07:8EBA   8   8   AND #$EF
07:8EBC   8   8   STA $11           ; Clear bit 4 after sync.
07:8EBE   8   8   LDA $0D09         ; Read request.
07:8EC1   8   8   CMP $34
07:8EC3   8   8   BEQ $07:8ECC      ; Unchanged publishes feedback.
07:8EC5   8   8   STA $34           ; Cache new request.
07:8EC7   8   8   JSL $04B967       ; Restart script.
07:8ECB   8   8   RTS
```

### 07:8ECC

Part 2 feedback.

```asm
; Source    M   X   Instruction       Interpretation
07:8ECC   8   8   LDA $0F
07:8ECE   8   8   STA $0D0C         ; Publish +$0F.
07:8ED1   8   8   RTS
```

### 07:8ED2

Part 4 command and collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
07:8ED2   8   8   LDA $0D0A         ; Read request.
07:8ED5   8   8   CMP $34
07:8ED7   8   8   BEQ $07:8EFC      ; Unchanged publishes feedback.
07:8ED9   8   8   STA $34           ; Cache new request.
07:8EDB   8   8   LDX #$00          ; Default to first word.
07:8EDD   8   8   CMP #$02
07:8EDF   8   8   BEQ $07:8EE9      ; Requests 2 and 3 select the second.
07:8EE1   8   8   CMP #$03
07:8EE3   8   8   BEQ $07:8EE9
07:8EE5   8   8   CMP #$04
07:8EE7   8   8   BNE $07:8EEB      ; Only 4 also uses the second.
07:8EE9   8   8   LDX #$02          ; Offset 2.
07:8EEB   8   8   LDA $EA35,X       ; Read low byte from DBR-relative table.
07:8EEE   8   8   STA $20           ; Replace pointer low.
07:8EF0   8   8   LDA $EA36,X       ; Read adjacent high byte.
07:8EF3   8   8   STA $21           ; Complete replacement.
07:8EF5   8   8   LDA $34
07:8EF7   8   8   JSL $04B967       ; Restart script.
07:8EFB   8   8   RTS
```

### 07:8EFC

Part 4 feedback.

```asm
; Source    M   X   Instruction       Interpretation
07:8EFC   8   8   LDA $0F
07:8EFE   8   8   STA $0D0D         ; Publish +$0F.
07:8F01   8   8   RTS
```

### 07:8F02

Synchronize with parent.

```asm
; Source    M   X   Instruction       Interpretation
07:8F02   8   8   REP #$30          ; Widen A and indexes.
07:8F04  16  16   LDX $3E           ; Read parent base.
07:8F06  16  16   LDA $0005,X
07:8F09  16  16   STA $05           ; Copy X integer.
07:8F0B  16  16   LDA $0008,X
07:8F0E  16  16   STA $08           ; Copy Y integer.
07:8F10  16  16   SEP #$20          ; Byte A with word X.
07:8F12   8  16   LDA $0001,X
07:8F15   8  16   CMP #$04
07:8F17   8  16   BNE $07:8F1B      ; Only state 4 propagates.
07:8F19   8  16   STA $01           ; Mark this child for next dispatch.
07:8F1B   8  16   LDA #$39
07:8F1D   8  16   STA $11           ; Reset flags to $39.
07:8F1F   8  16   LDA $0036,X       ; Read parent phase.
07:8F22   8  16   BIT #$01
07:8F24   8  16   SEP #$10          ; Narrow X without changing Z.
07:8F26   8   8   BNE $07:8F2C      ; Odd phase suppresses submission.
07:8F28   8   8   JSL $02D636       ; Submit on even phase.
07:8F2C   8   8   RTS
```

### 07:8F2D

Retirement follows parent +$34.

```asm
; Source    M   X   Instruction       Interpretation
07:8F2D   8   8   REP #$10          ; Widen indexes.
07:8F2F   8  16   LDX $3E
07:8F31   8  16   LDA $0034,X       ; Read signed parent byte.
07:8F34   8  16   REP #$10          ; Repeated REP preserves the test flags.
07:8F36   8  16   BEQ $07:8F3B      ; Zero submits again.
07:8F38   8  16   BMI $07:8F3F      ; Negative clears the slot.
07:8F3A   8  16   RTL               ; Positive waits.
```

### 07:8F3B

Zero phase.

```asm
; Source    M   X   Instruction       Interpretation
07:8F3B   8  16   JML $02D636       ; Tail-submit.
```

### 07:8F3F

Negative phase.

```asm
; Source    M   X   Instruction       Interpretation
07:8F3F   8  16   JML $02D928       ; Tail-clear the slot.
```

### 05:97EF

Convert the existing slot to ID $5F.

```asm
; Source    M   X   Instruction       Interpretation
05:97EF   8   8   LDA #$5F
05:97F1   8   8   STA $0A           ; Replace its actor ID.
05:97F3   8   8   STZ $01           ; Reset routine.
05:97F5   8   8   STZ $02           ; Reset substate.
05:97F7   8   8   STZ $03           ; Reset step.
05:97F9   8   8   STZ $0E           ; Clear submission status.
05:97FB   8   8   RTL
```

### 80:FCE2

Parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCE2   8   8   JSL $059904       ; Dispatch $5F.
80:FCE6   8   8   RTS
```

### 05:9904

Parent outer state.

```asm
; Source    M   X   Instruction       Interpretation
05:9904   8   8   LDX $01
05:9906   8   8   JMP ($9909,X)     ; Zero selects initialization.
```

### 05:9937

Parent initialization substates.

```asm
; Source    M   X   Instruction       Interpretation
05:9937   8   8   LDX $02
05:9939   8   8   JMP ($993C,X)     ; Offset 4 selects the creation path.
```

### 05:9A24

Parent requests all three parts.

```asm
; Source    M   X   Instruction       Interpretation
05:9A24   8   8   LDA #$01
05:9A26   8   8   TSB $36           ; Set submission inhibit.
05:9A28   8   8   JSR $9E78         ; Request part 4.
05:9A2B   8   8   JSR $9E8A         ; Request part 0 independently.
05:9A2E   8   8   JSR $9E9A         ; Request part 2 independently.
05:9A31   8   8   JSR $9F62         ; Additional setup.
05:9A34   8   8   JSR $9ED2         ; Additional setup.
05:9A37   8   8   LDA #$06
05:9A39   8   8   STA $02           ; Advance even after partial failure.
05:9A3B   8   8   STA $1F55         ; Mirror substate 6.
05:9A3E   8   8   RTL
```

### 05:9E78

Allocate part 4.

```asm
; Source    M   X   Instruction       Interpretation
05:9E78   8   8   REP #$10
05:9E7A   8  16   JSL $02D8A7       ; Search 15 slots at $0D18 in $40-byte steps.
05:9E7E   8  16   BNE $05:9EAA      ; Nonzero returns without a child.
05:9E80   8  16   JSR $9EAD         ; Initialize with X16.
05:9E83   8  16   LDA #$04
05:9E85   8  16   STA $000B,X       ; Mark part 4.
05:9E88   8  16   BRA $05:9EAA      ; Restore byte registers.
```

### 05:9E8A

Allocate part 0.

```asm
; Source    M   X   Instruction       Interpretation
05:9E8A   8   8   REP #$10
05:9E8C   8  16   JSL $02D8A7       ; Search same pool.
05:9E90   8  16   BNE $05:9EAA      ; Skip if full.
05:9E92   8  16   JSR $9EAD         ; Set common fields.
05:9E95   8  16   STZ $000B,X       ; Mark part 0.
05:9E98   8  16   BRA $05:9EAA      ; Restore byte registers.
```

### 05:9E9A

Allocate part 2 and common exit.

```asm
; Source    M   X   Instruction       Interpretation
05:9E9A   8   8   REP #$10
05:9E9C   8  16   JSL $02D8A7       ; Search same pool.
05:9EA0   8  16   BNE $05:9EAA      ; Skip if full.
05:9EA2   8  16   JSR $9EAD         ; Set common fields.
05:9EA5   8  16   LDA #$02
05:9EA7   8  16   STA $000B,X       ; Mark part 2.
05:9EAA   8  16   SEP #$30          ; Always return M8 X8.
05:9EAC   8   8   RTS
```

### 05:9EAD

Common child constructor.

```asm
; Source    M   X   Instruction       Interpretation
05:9EAD   8  16   REP #$10
05:9EAF   8  16   INC $0000,X       ; Increment free slot activity.
05:9EB2   8  16   LDA #$44
05:9EB4   8  16   STA $000A,X       ; Install $44.
05:9EB7   8  16   LDA $16
05:9EB9   8  16   STA $0016,X       ; Inherit parent selector.
05:9EBC   8  16   STZ $0018,X       ; Clear byte $18.
05:9EBF   8  16   REP #$20          ; Use word A for coordinates and parent base.
05:9EC1  16  16   LDA $05
05:9EC3  16  16   STA $0005,X       ; Copy X.
05:9EC6  16  16   LDA $08
05:9EC8  16  16   STA $0008,X       ; Copy Y.
05:9ECB  16  16   TDC               ; Capture parent direct page.
05:9ECC  16  16   STA $003E,X       ; Store child link.
05:9ECF  16  16   SEP #$20          ; Return M8 X16.
05:9ED1   8  16   RTS
```

### 05:939E

Sigma stage actor $5E.

```asm
; Source    M   X   Instruction       Interpretation
05:939E   8   8   LDX $01
05:93A0   8   8   JMP ($93A3,X)     ; State 4 goes to a phase table.
```

### 05:9726

Transition phase.

```asm
; Source    M   X   Instruction       Interpretation
05:9726   8   8   LDX $3B
05:9728   8   8   JMP ($972B,X)     ; Phase $0E replaces the actor in place.
```

### 05:99C6

Parent setup before allocations.

```asm
; Source    M   X   Instruction       Interpretation
05:99C6   8   8   LDA #$08
05:99C8   8   8   STA $26
05:99CA   8   8   LDA #$20
05:99CC   8   8   STA $28           ; Select parent receiver.
05:99CE   8   8   STA $1F57
05:99D1   8   8   STZ $18
05:99D3   8   8   STZ $27
05:99D5   8   8   STZ $30
05:99D7   8   8   STZ $1F54
05:99DA   8   8   STZ $1F55
05:99DD   8   8   STZ $1F56
05:99E0   8   8   STZ $0D0E
05:99E3   8   8   JSL $04BE35
05:99E7   8   8   AND #$03
05:99E9   8   8   STA $35           ; Cache two low bits.
05:99EB   8   8   LDA #$0C
05:99ED   8   8   STA $12
05:99EF   8   8   LDA #$B3
05:99F1   8   8   STA $16           ; Selector $B3 will be inherited.
05:99F3   8   8   LDA #$39
05:99F5   8   8   STA $11
05:99F7   8   8   STA $38
05:99F9   8   8   REP #$21          ; Word math.
05:99FB  16   8   LDA #$00B4
05:99FE  16   8   ADC $1E5D
05:9A01  16   8   STA $05           ; X is camera plus $B4.
05:9A03  16   8   LDA #$0080
05:9A06  16   8   CLC
05:9A07  16   8   ADC $1E60
05:9A0A  16   8   STA $08           ; Y is camera plus $80.
05:9A0C  16   8   LDA #$EDA8
05:9A0F  16   8   STA $20
05:9A11  16   8   STZ $1E
05:9A13  16   8   STZ $1C
05:9A15  16   8   STZ $1A
05:9A17  16   8   TDC
05:9A18  16   8   STA $1F1F         ; Publish parent direct page.
05:9A1B  16   8   LDA #$0740
05:9A1E  16   8   JSL $04D24B       ; Call with M16 X8.
05:9A22  16   8   SEP #$20          ; Narrow A.
```

### 05:9BBC

Parent action sequence.

```asm
; Source    M   X   Instruction       Interpretation
05:9BBC   8   8   LDX $03
05:9BBE   8   8   JMP ($9BC1,X)     ; Offset 2 polls part 4.
```

### 05:9BE9

Part 4 gate.

```asm
; Source    M   X   Instruction       Interpretation
05:9BE9   8   8   LDA $0D0D
05:9BEC   8   8   BPL $05:9C07      ; Wait until feedback bit 7 is set.
05:9BEE   8   8   LDA #$02
05:9BF0   8   8   STA $0D0A         ; Command 2 switches the descriptor.
05:9BF3   8   8   LDA #$06
05:9BF5   8   8   STA $0D08         ; Reset part 0 to 6.
05:9BF8   8   8   LDA #$09
05:9BFA   8   8   STA $0D09         ; Reset part 2 to 9.
05:9BFD   8   8   LDA #$04
05:9BFF   8   8   STA $03           ; Advance action.
05:9C01   8   8   LDA #$17
05:9C03   8   8   JSL $04B967       ; Select parent script $17.
05:9C07   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/X3.md`

## Open questions

- Static placement counts exclude runtime creation. The scene and exact frame of allocation, effects of partial success, stale parent references and full caller coverage remain unverified.
