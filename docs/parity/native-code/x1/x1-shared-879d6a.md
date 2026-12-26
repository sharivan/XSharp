# X1 — Factory actor $2A, surface phases and integer player displacement

X1 USA v1.0, $87:9D6A at headerless file offset $039D6A. The phase-four return is a conditional translation by actor displacement. It can run after motion, a pose transition or a rejected surface. Related translation checks in phases two and ten follow movement and precede return to the damage checks. This follows the factory producer in x1-event-1c, fills the phase gaps around the particle batches in x1-pool-f3cf-28 and shares the phase-six response filter with x1-shared-879e3f.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Phase offsets zero through ten. | `87:9B70`, `87:9D38`, `87:9E66`, `87:9E7B`, `87:9E83`, `87:9F63`, `87:9F91` |
| Actor direct page | +$0B | 1 | Variant zero can enter the walking phase. | `87:9C67`, `87:9D0A`, `87:9E7D` |
| Actor direct page | +$0F | 1 | Tested before ticking on phase four. | `87:9D30`, `87:9D45`, `87:9D66` |
| Actor direct page | +$1A | 2 | Horizontal speed. | `87:9D54`, `87:9D5E`, `87:9F87` |
| Actor direct page | +$1C | 3 | Upward speed then gravity. | `87:9CEC`, `87:9CF2`, `87:9F6A`, `87:9F70`, `87:9F82`, `87:9F8D` |
| Actor direct page | +$22 | 4 | Prior integer X and Y. | `82:C714`, `82:C720` |
| Actor direct page | +$2C | 1 | Platform latch. Bit seven alone does not carry. | `87:9CBA`, `87:9D10`, `87:9D6A`, `87:9EC2` |
| Actor direct page | +$2E | 1 | Terrain response. | `87:9CC8`, `87:9E5A`, `87:9F4F` |
| Actor direct page | +$33 | 1 | Shot and special delay. | `87:9C28`, `87:9E9B`, `87:9E9F`, `87:9F74` |
| Actor direct page | +$37 | 1 | Completed phase-four count. | `87:9C30`, `87:9D40`, `87:9E60` |
| Actor direct page | +$38 | 1 | Special terrain flag. | `87:9C36`, `87:9CE3`, `87:9F78` |
| Actor direct page | +$39 | 1 | Conversion latch. | `87:9C34`, `87:9C6F`, `87:9D29`, `87:9F9D` |
| Actor direct page | +$3A | 1 | Effect attempt counter. | `87:9C3A`, `87:A029`, `87:A07C` |
| Actor direct page | +$3B | 1 | Forced burst. | `87:9B75`, `87:9ED1` |
| Low WRAM | $1F96 | 1 | Stage-eight completion bit six. | `87:9E96` |
| Low WRAM | $0BAD | 2 | Integer player X. | `82:C717`, `82:C71A` |
| Low WRAM | $0BB0 | 2 | Integer player Y. | `87:9C9D`, `87:9CA4`, `82:C723`, `82:C726` |
| Low WRAM | $0002 | 2 | Sign test after support call, also reused for randomized vertical bias. | `87:9C85`, `87:A040`, `87:A064` |
| Low WRAM | $0006 | 2 | Candidate vertical correction. Reused without an explicit success test. | `87:9C7D`, `87:9C98`, `87:9CA1` |
| Group $42 at $AF:C0D5 | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:C0EE. Initial duration 10, marker $00 and image $01. | `87:9E8A`, `87:9D3C` |
| Group $42 at $AF:C0D5 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:C0F9. Initial duration 13, marker $00 and image $01. | `87:9E8A`, `87:9D3C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:9BDF` | `EB 9B` | `87` | `87:9BEB` | `87:9B72` | Offset $00. Setup. |
| `87:9BE1` | `67 9C` | `87` | `87:9C67` | `87:9B72` | Offset $02. Descend. |
| `87:9BE3` | `0A 9D` | `87` | `87:9D0A` | `87:9B72` | Offset $04. Walk. |
| `87:9BE5` | `75 9D` | `87` | `87:9D75` | `87:9B72` | Offset $06. Wait or fire. |
| `87:9BE7` | `4E 9E` | `87` | `87:9E4E` | `87:9B72` | Offset $08. Rebound. |
| `87:9BE9` | `96 9E` | `87` | `87:9E96` | `87:9B72` | Offset $0A. Special. |
| `87:9B7E` | `43 9B 84` | encoded | `84:9B43` | `87:9B7D` | Weapon contact. |
| `87:9BC6` | `D0 9B` | `87` | `87:9BD0` | `87:9BC5` | Skip the body check for the other variant. |
| `87:9BCD` | `03 9B 84` | encoded | `84:9B03` | `87:9BCC` | Test body overlap. |
| `87:9BD1` | `B4 80 82` | encoded | `82:80B4` | `87:9BD0` | Submit before the larger retention test. |
| `87:9BD5` | `6E 80 82` | encoded | `82:806E` | `87:9BD4` | Padded camera comparison. |
| `87:9BDB` | `98 83 82` | encoded | `82:8398` | `87:9BDA` | Release on failure or after a terminal burst. |
| `87:9C78` | `D0 D7 82` | encoded | `82:D7D0` | `87:9C77` | Test a platform contact. There is no success branch before the scratch reads. |
| `87:9CB1` | `03 9B 84` | encoded | `84:9B03` | `87:9CB0` | Check body overlap if the primary floor bit is set. |
| `87:9CB7` | `E8 81 82` | encoded | `82:81E8` | `87:9CB6` | Integrate after gravity. |
| `87:9CC1` | `0E C7 82` | encoded | `82:C70E` | `87:9CC0` | Carry the player on any nonzero low seven bits before the actor terrain call. |
| `87:9CC5` | `BE 91 84` | encoded | `84:91BE` | `87:9CC4` | First terrain result. |
| `87:9CDD` | `07 8F 84` | encoded | `84:8F07` | `87:9CDC` | Pose selection. |
| `87:9CE1` | `49 9F` | `87` | `87:9F49` | `87:9CE0` | Second terrain evaluation can replace it. |
| `87:9CF5` | `86 90 84` | encoded | `84:9086` | `87:9CF4` | Random batch base. |
| `87:9D00` | `F2 9E` | `87` | `87:9EF2` | `87:9CFF` | Up to four type-one effects as in x1-pool-f3cf-28. |
| `87:9D03` | `09 9D` | `87` | `87:9D09` | `87:9D02` | Return without a pose tick. |
| `87:9D06` | `EA 8E 84` | encoded | `84:8EEA` | `87:9D05` | Tick pose. |
| `87:9D1B` | `D0 D7 82` | encoded | `82:D7D0` | `87:9D1A` | Test player support. |
| `87:9D1F` | `49 9F` | `87` | `87:9F49` | `87:9D1E` | Evaluate terrain and branch on returned Z. |
| `87:9D24` | `6A 9D` | `87` | `87:9D6A` | `87:9D23` | No surface. Carry check without a tick. |
| `87:9D27` | `CB 9F` | `87` | `87:9FCB` | `87:9D26` | Test actor $39 phase six via x1-pool-f3cf-28. |
| `87:9D2E` | `6A 9D` | `87` | `87:9D6A` | `87:9D2D` | Conversion suppresses the rest of phase four. |
| `87:9D3D` | `07 8F 84` | encoded | `84:8F07` | `87:9D3C` | Start selector one. |
| `87:9D43` | `6A 9D` | `87` | `87:9D6A` | `87:9D42` | Do not tick the replacement selector. |
| `87:9D57` | `60 9D` | `87` | `87:9D60` | `87:9D56` | Converge on byte A restoration. |
| `87:9D63` | `3E 82 82` | encoded | `82:823E` | `87:9D62` | Step horizontal position. |
| `87:9D67` | `EA 8E 84` | encoded | `84:8EEA` | `87:9D66` | Advance only after testing the previous marker. |
| `87:9D71` | `0E C7 82` | encoded | `82:C70E` | `87:9D70` | Transfer both integer deltas if any low bit is set. |
| `87:9E4F` | `E8 81 82` | encoded | `82:81E8` | `87:9E4E` | Integrate. |
| `87:9E57` | `BE 91 84` | encoded | `84:91BE` | `87:9E56` | Terrain. |
| `87:9E73` | `07 8F 84` | encoded | `84:8F07` | `87:9E72` | Reset selector one only on an unconverted variant zero. |
| `87:9E77` | `95 9E` | `87` | `87:9E95` | `87:9E76` | Return without ticking. |
| `87:9E86` | `8E 9E` | `87` | `87:9E8E` | `87:9E85` | Bypass selection. |
| `87:9E8B` | `07 8F 84` | encoded | `84:8F07` | `87:9E8A` | Start selector two. |
| `87:9E8F` | `95 9E` | `87` | `87:9E95` | `87:9E8E` | Skip the advance. |
| `87:9E92` | `EA 8E 84` | encoded | `84:8EEA` | `87:9E91` | Tick pose. |
| `87:9EB4` | `27 A0` | `87` | `87:A027` | `87:9EB3` | Limited effect loop. |
| `87:9EBB` | `D0 D7 82` | encoded | `82:D7D0` | `87:9EBA` | Always test platform support here. |
| `87:9EBF` | `E8 81 82` | encoded | `82:81E8` | `87:9EBE` | Integrate. |
| `87:9EC9` | `0E C7 82` | encoded | `82:C70E` | `87:9EC8` | Carry only with a nonzero masked latch. |
| `87:9ECD` | `D3 9E` | `87` | `87:9ED3` | `87:9ECC` | Return. |
| `87:9F4C` | `BE 91 84` | encoded | `84:91BE` | `87:9F4B` | Refresh terrain. |
| `87:9FA4` | `07 8F 84` | encoded | `84:8F07` | `87:9FA3` | Otherwise select one. |
| `87:A03A` | `86 90 84` | encoded | `84:9086` | `87:A039` | Random draw before each allocation, including failure. |
| `87:A046` | `D3 82 82` | encoded | `82:82D3` | `87:A045` | Request one small slot. |
| `87:A076` | `27 A0` | `87` | `87:A027` | `87:A075` | Retry with word indices. |
| `AF:A0C6` | `D5 C0 AF` | encoded | `AF:C0D5` | `87:9E8A` | Group $42. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:9B70

Caller in x1-pool-f3cf-28. Actor D, DBR $86, M8/X8, binary math.

```asm
; Source    M   X   Instruction       Interpretation
87:9B70   8   8   LDX $01
87:9B72   8   8   JSR ($9BDF,X)     ; Run an even phase through the bank-local word table.
87:9B75   8   8   LDA $3B
87:9B77   8   8   BNE $87:9B89      ; The forced burst flag set by phase ten precedes health checks.
87:9B79   8   8   LDA $27
87:9B7B   8   8   BEQ $87:9BD0
87:9B7D   8   8   JSL $849B43       ; Weapon contact.
87:9B81   8   8   BEQ $87:9BBB
87:9B83   8   8   LDA $27
87:9B85   8   8   AND #$7F
87:9B87   8   8   BNE $87:9BB3
```

### 87:9BB3

Surviving contact.

```asm
; Source    M   X   Instruction       Interpretation
87:9BB3   8   8   LDA #$F1
87:9BB5   8   8   AND $11           ; Remove attribute bits one through three.
87:9BB7   8   8   STA $11
87:9BB9   8   8   BRA $87:9BC1
```

### 87:9BBB

No weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
87:9BBB   8   8   LDA $34
87:9BBD   8   8   ORA $11           ; Restore saved attributes.
87:9BBF   8   8   STA $11
87:9BC1   8   8   LDA $0B
87:9BC3   8   8   BEQ $87:9BC8      ; Only variant zero tests for an ordinary body hit.
87:9BC5   8   8   JMP $9BD0         ; Skip the body check for the other variant.
```

### 87:9BC8

Common exit.

```asm
; Source    M   X   Instruction       Interpretation
87:9BC8   8   8   LDA $39
87:9BCA   8   8   BNE $87:9BD0      ; The contact latch also suppresses the body check.
87:9BCC   8   8   JSL $849B03       ; Test body overlap.
87:9BD0   8   8   JSL $8280B4       ; Submit before the larger retention test.
87:9BD4   8   8   JSL $82806E       ; Padded camera comparison.
87:9BD8   8   8   BCC $87:9BDE
87:9BDA   8   8   JSL $828398       ; Release on failure or after a terminal burst.
87:9BDE   8   8   RTL
```

### 87:9C26

Initial timers in x1-event-1c.

```asm
; Source    M   X   Instruction       Interpretation
87:9C26   8   8   LDA #$01
87:9C28   8   8   STA $33           ; Initial shot delay one.
87:9C2A   8   8   STZ $35           ; Clear contact gate, shot state and motion flags.
87:9C2C   8   8   STZ $36
87:9C2E   8   8   STZ $2F
87:9C30   8   8   STZ $37
87:9C32   8   8   STZ $2C
87:9C34   8   8   STZ $39
87:9C36   8   8   STZ $38
87:9C38   8   8   LDA #$04
87:9C3A   8   8   STA $3A           ; Initial special-effect count four.
```

### 87:9C67

Descending phase two.

```asm
; Source    M   X   Instruction       Interpretation
87:9C67   8   8   LDA $0B
87:9C69   8   8   BNE $87:9C73
87:9C6B   8   8   LDA #$80
87:9C6D   8   8   STA $2C           ; Start with bit seven only.
87:9C6F   8   8   LDA $39
87:9C71   8   8   BEQ $87:9CB6      ; Variant zero before conversion skips the player collision service.
87:9C73   8   8   LDA #$80
87:9C75   8   8   STA $2C
87:9C77   8   8   JSL $82D7D0       ; Test a platform contact. There is no success branch before the scratch reads.
87:9C7B   8   8   REP #$20
87:9C7D  16   8   LDA $0006
87:9C80  16   8   CMP #$0008
87:9C83  16   8   BCS $87:9CB4      ; Require unsigned word $0006 below eight.
87:9C85  16   8   LDA $0002
87:9C88  16   8   BMI $87:9CB4      ; Require nonnegative $0002.
87:9C8A  16   8   LDA $0006
87:9C8D  16   8   CMP #$0004
87:9C90  16   8   LDA #$CE16        ; This intervening LDA does not alter the CMP carry.
87:9C93  16   8   BCC $87:9C9B
87:9C95  16   8   LDA #$0003
87:9C98  16   8   STA $0006         ; Clamp four through seven to three.
87:9C9B  16   8   REP #$20
87:9C9D  16   8   LDA $0BB0
87:9CA0  16   8   SEC
87:9CA1  16   8   SBC $0006
87:9CA4  16   8   STA $0BB0         ; Subtract the limited result from player Y.
87:9CA7  16   8   SEP #$20
87:9CA9   8   8   LDA $0BD3
87:9CAC   8   8   AND #$04
87:9CAE   8   8   BEQ $87:9CB4
87:9CB0   8   8   JSL $849B03       ; Check body overlap if the primary floor bit is set.
87:9CB4   8   8   SEP #$20
87:9CB6   8   8   JSL $8281E8       ; Integrate after gravity.
87:9CBA   8   8   LDA $2C
87:9CBC   8   8   AND #$7F
87:9CBE   8   8   BEQ $87:9CC4
87:9CC0   8   8   JSL $82C70E       ; Carry the player on any nonzero low seven bits before the actor terrain call.
```

### 87:9CC4

Surface branch in x1-pool-f3cf-28.

```asm
; Source    M   X   Instruction       Interpretation
87:9CC4   8   8   JSL $8491BE       ; First terrain result.
87:9CC8   8   8   LDA $2E
87:9CCA   8   8   CMP #$00
87:9CCC   8   8   BEQ $87:9D05      ; Zero only ticks.
87:9CCE   8   8   LDA #$08
87:9CD0   8   8   STA $01           ; Provisional offset eight.
87:9CD2   8   8   LDA $0B
87:9CD4   8   8   BNE $87:9CE0
87:9CD6   8   8   LDA $39
87:9CD8   8   8   BNE $87:9CE0
87:9CDA   8   8   LDA #$01
87:9CDC   8   8   JSL $848F07
87:9CE0   8   8   JSR $9F49         ; Second terrain evaluation can replace it.
87:9CE3   8   8   LDA $38
87:9CE5   8   8   BNE $87:9D09      ; Special result suppresses ordinary rebound.
87:9CE7   8   8   REP #$20
87:9CE9  16   8   LDA #$0300
87:9CEC  16   8   STA $1C           ; Rebound upward by $0300 before acceleration.
87:9CEE  16   8   SEP #$20
87:9CF0   8   8   LDA #$C0
87:9CF2   8   8   STA $1E           ; Gravity $C0.
87:9CF4   8   8   JSL $849086       ; Random batch base.
87:9CF8   8   8   AND #$07
87:9CFA   8   8   STA $0000
87:9CFD   8   8   LDY #$03
87:9CFF   8   8   JSR $9EF2         ; Up to four type-one effects as in x1-pool-f3cf-28.
87:9D02   8   8   JMP $9D09         ; Return without a pose tick.
```

### 87:9D05

Phase two exit.

```asm
; Source    M   X   Instruction       Interpretation
87:9D05   8   8   JSL $848EEA       ; Tick pose.
87:9D09   8   8   RTS
```

### 87:9D0A

Phase four.

```asm
; Source    M   X   Instruction       Interpretation
87:9D0A   8   8   LDA $0B
87:9D0C   8   8   BNE $87:9D16
87:9D0E   8   8   LDA #$80
87:9D10   8   8   STA $2C           ; Reset the low latch before testing.
87:9D12   8   8   LDA $39
87:9D14   8   8   BEQ $87:9D1E      ; Skip platform test only for ordinary unconverted variant.
87:9D16   8   8   LDA #$80
87:9D18   8   8   STA $2C
87:9D1A   8   8   JSL $82D7D0       ; Test player support.
87:9D1E   8   8   JSR $9F49         ; Evaluate terrain and branch on returned Z.
87:9D21   8   8   BNE $87:9D26
87:9D23   8   8   JMP $9D6A         ; No surface. Carry check without a tick.
```

### 87:9D26

Nonzero terrain.

```asm
; Source    M   X   Instruction       Interpretation
87:9D26   8   8   JSR $9FCB         ; Test actor $39 phase six via x1-pool-f3cf-28.
87:9D29   8   8   LDA $39
87:9D2B   8   8   BEQ $87:9D30
87:9D2D   8   8   JMP $9D6A         ; Conversion suppresses the rest of phase four.
```

### 87:9D30

Test the prior script marker.

```asm
; Source    M   X   Instruction       Interpretation
87:9D30   8   8   LDA $0F
87:9D32   8   8   CMP #$80          ; Exactly $80. Other negative values would take the motion path.
87:9D34   8   8   BNE $87:9D45
87:9D36   8   8   LDA #$06
87:9D38   8   8   STA $01           ; Select phase six even if the earlier terrain filter selected ten.
87:9D3A   8   8   LDA #$01
87:9D3C   8   8   JSL $848F07       ; Start selector one.
87:9D40   8   8   INC $37           ; Record completion for phase eight.
87:9D42   8   8   JMP $9D6A         ; Do not tick the replacement selector.
```

### 87:9D45

Ordinary phase-four marker.

```asm
; Source    M   X   Instruction       Interpretation
87:9D45   8   8   LDA $0F
87:9D47   8   8   BEQ $87:9D66      ; Zero only ticks.
87:9D49   8   8   LDA $11
87:9D4B   8   8   AND #$40          ; Bit six means positive horizontal speed.
87:9D4D   8   8   BEQ $87:9D59
87:9D4F   8   8   REP #$20
87:9D51  16   8   LDA #$0040
87:9D54  16   8   STA $1A           ; One quarter pixel.
87:9D56  16   8   JMP $9D60         ; Converge on byte A restoration.
```

### 87:9D59

Left.

```asm
; Source    M   X   Instruction       Interpretation
87:9D59   8   8   REP #$20
87:9D5B  16   8   LDA #$FFC0
87:9D5E  16   8   STA $1A           ; Minus one quarter pixel.
```

### 87:9D60

Motion, advance and shared exit.

```asm
; Source    M   X   Instruction       Interpretation
87:9D60   8   8   SEP #$20
87:9D62   8   8   JSL $82823E       ; Step horizontal position.
87:9D66   8   8   JSL $848EEA       ; Advance only after testing the previous marker.
87:9D6A   8   8   LDA $2C           ; Alternate entry for transitions and contact paths.
87:9D6C   8   8   AND #$7F          ; Ignore bit seven. The mask determines returned Z and clears N.
87:9D6E   8   8   BEQ $87:9D74
87:9D70   8   8   JSL $82C70E       ; Transfer both integer deltas if any low bit is set.
87:9D74   8   8   RTS               ; RTS preserves D, DBR, X, Y, C and V from entry at $9D6A. A low is zero on a skip or the new player Y low byte on a call.
```

### 82:C70E

Shared transfer from x1-shared-82c533.

```asm
; Source    M   X   Instruction       Interpretation
82:C70E   8   8   PHP               ; Save caller status.
82:C70F   8   8   REP #$20
82:C711  16   8   LDA $05
82:C713  16   8   SEC
82:C714  16   8   SBC $22           ; Current actor X minus previous X.
82:C716  16   8   CLC
82:C717  16   8   ADC $0BAD
82:C71A  16   8   STA $0BAD         ; Add to integer player X, preserving its fraction.
82:C71D  16   8   LDA $08
82:C71F  16   8   SEC
82:C720  16   8   SBC $24           ; Repeat for Y with separate carry.
82:C722  16   8   CLC
82:C723  16   8   ADC $0BB0
82:C726  16   8   STA $0BB0         ; Leave A holding updated Y.
82:C729  16   8   SEP #$20
82:C72B   8   8   PLP               ; Restore flags, including the original mask test.
```

### 82:C72C

Byte caller.

```asm
; Source    M   X   Instruction       Interpretation
82:C72C   8   8   RTL               ; Long return.
```

### 87:9E4E

Rebound phase eight.

```asm
; Source    M   X   Instruction       Interpretation
87:9E4E   8   8   JSL $8281E8       ; Integrate.
87:9E52   8   8   LDA #$FF
87:9E54   8   8   STA $2F           ; Set +$2F before checking terrain.
87:9E56   8   8   JSL $8491BE       ; Terrain.
87:9E5A   8   8   LDA $2E
87:9E5C   8   8   CMP #$00
87:9E5E   8   8   BEQ $87:9E91      ; Zero ticks pose only.
87:9E60   8   8   LDA $37
87:9E62   8   8   BEQ $87:9E79      ; Uncompleted phase four uses the separate first-landing path.
87:9E64   8   8   LDA #$06
87:9E66   8   8   STA $01           ; Return to phase six.
87:9E68   8   8   LDA $0B
87:9E6A   8   8   BNE $87:9E76
87:9E6C   8   8   LDA $39
87:9E6E   8   8   BNE $87:9E76
87:9E70   8   8   LDA #$01
87:9E72   8   8   JSL $848F07       ; Reset selector one only on an unconverted variant zero.
87:9E76   8   8   JMP $9E95         ; Return without ticking.
```

### 87:9E79

First landing.

```asm
; Source    M   X   Instruction       Interpretation
87:9E79   8   8   LDA #$04
87:9E7B   8   8   STA $01           ; Set phase four.
87:9E7D   8   8   LDA $0B
87:9E7F   8   8   BEQ $87:9E88
87:9E81   8   8   LDA #$06
87:9E83   8   8   STA $01           ; Variant one selects phase six instead.
87:9E85   8   8   JMP $9E8E         ; Bypass selection.
```

### 87:9E88

First landing of variant zero.

```asm
; Source    M   X   Instruction       Interpretation
87:9E88   8   8   LDA #$02
87:9E8A   8   8   JSL $848F07       ; Start selector two.
87:9E8E   8   8   JMP $9E95         ; Skip the advance.
```

### 87:9E91

Still in flight.

```asm
; Source    M   X   Instruction       Interpretation
87:9E91   8   8   JSL $848EEA       ; Tick pose.
87:9E95   8   8   RTS
```

### 87:9E96

Special phase ten.

```asm
; Source    M   X   Instruction       Interpretation
87:9E96   8   8   BIT $1F96
87:9E99   8   8   BVS $87:9ECF      ; V receives stage-eight completion bit six. Branch before movement.
87:9E9B   8   8   DEC $33           ; Initial delay seven.
87:9E9D   8   8   BNE $87:9EB6
87:9E9F   8   8   INC $33           ; Expiry keeps delay at one, so this block repeats.
87:9EA1   8   8   LDA $11
87:9EA3   8   8   AND #$F1
87:9EA5   8   8   ORA #$0A
87:9EA7   8   8   STA $11           ; Replace attribute bits one through three with $0A.
87:9EA9   8   8   REP #$20
87:9EAB  16   8   LDA #$FFE8
87:9EAE  16   8   STA $0000         ; Seed X delta minus 24.
87:9EB1  16   8   SEP #$20
87:9EB3   8   8   JSR $A027         ; Limited effect loop.
87:9EB6   8   8   LDA #$80
87:9EB8   8   8   STA $2C
87:9EBA   8   8   JSL $82D7D0       ; Always test platform support here.
87:9EBE   8   8   JSL $8281E8       ; Integrate.
87:9EC2   8   8   LDA $2C
87:9EC4   8   8   AND #$7F
87:9EC6   8   8   BEQ $87:9ED3
87:9EC8   8   8   JSL $82C70E       ; Carry only with a nonzero masked latch.
87:9ECC   8   8   JMP $9ED3         ; Return.
```

### 87:9ECF

Stage-eight completion.

```asm
; Source    M   X   Instruction       Interpretation
87:9ECF   8   8   LDA #$01
87:9ED1   8   8   STA $3B           ; Set forced burst for the immediate outer check.
87:9ED3   8   8   RTS
```

### 87:9F49

Shared terrain filter in x1-pool-f3cf-28.

```asm
; Source    M   X   Instruction       Interpretation
87:9F49   8   8   STZ $2F           ; Clear +$2F before the probe.
87:9F4B   8   8   JSL $8491BE       ; Refresh terrain.
87:9F4F   8   8   LDA $2E
87:9F51   8   8   CMP #$00
87:9F53   8   8   BEQ $87:9F7D      ; Zero returns with Z set after switching to phase two.
87:9F55   8   8   CMP #$3E
87:9F57   8   8   BEQ $87:9F61
87:9F59   8   8   CMP #$33
87:9F5B   8   8   BEQ $87:9F61
87:9F5D   8   8   CMP #$3F
87:9F5F   8   8   BNE $87:9F7A
87:9F61   8   8   LDA #$0A          ; Responses $3E, $33 and $3F select phase ten.
87:9F63   8   8   STA $01
87:9F65   8   8   REP #$20
87:9F67  16   8   LDA #$FFA0
87:9F6A  16   8   STA $1C           ; Upward velocity -96 subpixels.
87:9F6C  16   8   SEP #$20
87:9F6E   8   8   LDA #$10
87:9F70   8   8   STA $1E           ; Gravity 16.
87:9F72   8   8   LDA #$07
87:9F74   8   8   STA $33           ; Reset delay seven.
87:9F76   8   8   LDA #$01
87:9F78   8   8   STA $38           ; Mark the special response.
87:9F7A   8   8   LDA #$01          ; Return one on every nonzero result. Callers may still change the phase or delay.
87:9F7C   8   8   RTS
```

### 87:9F7D

Surface lost.

```asm
; Source    M   X   Instruction       Interpretation
87:9F7D   8   8   REP #$20
87:9F7F  16   8   LDA #$FE80
87:9F82  16   8   STA $1C           ; Set upward speed minus 384.
87:9F84  16   8   LDA #$0000
87:9F87  16   8   STA $1A           ; Zero X speed.
87:9F89  16   8   SEP #$20
87:9F8B   8   8   LDA #$30
87:9F8D   8   8   STA $1E           ; Gravity 48.
87:9F8F   8   8   LDA #$02
87:9F91   8   8   STA $01           ; Phase two.
87:9F93   8   8   LDA $0F
87:9F95   8   8   CMP #$02
87:9F97   8   8   BEQ $87:9FA7      ; Marker two, variant one or conversion preserve the old selector.
87:9F99   8   8   LDA $0B
87:9F9B   8   8   BNE $87:9FA7
87:9F9D   8   8   LDA $39
87:9F9F   8   8   BNE $87:9FA7
87:9FA1   8   8   LDA #$01
87:9FA3   8   8   JSL $848F07       ; Otherwise select one.
87:9FA7   8   8   LDA #$00          ; A zero, Z set.
87:9FA9   8   8   RTS
```

### 87:A027

Special effect burst.

```asm
; Source    M   X   Instruction       Interpretation
87:A027   8   8   REP #$10
87:A029   8  16   DEC $3A           ; Predecrement. Four allows three allocations.
87:A02B   8  16   BEQ $87:A078
87:A02D   8  16   REP #$20
87:A02F  16  16   LDA $0000
87:A032  16  16   CLC
87:A033  16  16   ADC #$000C        ; Accumulate X offsets minus 12, zero, plus 12.
87:A036  16  16   STA $0000
87:A039  16  16   JSL $849086       ; Random draw before each allocation, including failure.
87:A03D  16  16   AND #$0008
87:A040  16  16   STA $0002
87:A043  16  16   SEP #$20
87:A045   8  16   JSL $8282D3       ; Request one small slot.
87:A049   8  16   BNE $87:A078      ; First failure ends all attempts.
87:A04B   8  16   INC $0000,X
87:A04E   8  16   LDA #$31
87:A050   8  16   STA $000A,X       ; Effect $31.
87:A053   8  16   LDA $11
87:A055   8  16   STA $0011,X
87:A058   8  16   STZ $000B,X
87:A05B   8  16   REP #$20
87:A05D  16  16   LDA $08
87:A05F  16  16   CLC
87:A060  16  16   ADC #$0010
87:A063  16  16   SEC
87:A064  16  16   SBC $0002
87:A067  16  16   STA $0008,X       ; Integer Y plus 16 or eight.
87:A06A  16  16   LDA $05
87:A06C  16  16   CLC
87:A06D  16  16   ADC $0000
87:A070  16  16   STA $0005,X       ; Integer X plus accumulated displacement.
87:A073  16  16   SEP #$20
87:A075   8  16   JMP $A027         ; Retry with word indices.
```

### 87:A078

End burst.

```asm
; Source    M   X   Instruction       Interpretation
87:A078   8  16   SEP #$10
87:A07A   8   8   LDA #$01
87:A07C   8   8   STA $3A           ; Force +$3A to one. Subsequent calls predecrement to zero without a draw.
87:A07E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-1c.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-28.md`
- `docs/parity/native-code/x1/x1-shared-82c533.md`
- `docs/parity/native-code/x1/x1-map-animation.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/levels/type2-runtime-coverage.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X1/Module.cs`
- `tools/parity/native_notes/x1-shared-879e3f.json`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Start at selector two with valid terrain and no actor contact. Phase four ticks without walking through visit 39. The next 13 visits move by a quarter pixel each and visit 53 selects six. Compare response $33 with marker zero versus exactly $80. Only the latter overwrites phase ten. With a full effect pool a special burst consumes one random draw and never retries the lost slots.
- The X1 type-two inventory still marks factory event $1C open. XSharp.Enemies.X1/Module.cs registers other timed spawners. The BaseEngine X1 actor switch has no $2A case for this sequence. A future comparison needs the factory and both variants, including the terrain filter and the stage-eight clear flag.
- The probes inject terrain responses. Capture actual descriptor overlap and scratch validity when $82:D7D0 returns early. A nonzero low latch can transfer vertical movement independently of horizontal support. The actor name and X2/X3 equivalent remain unverified.
