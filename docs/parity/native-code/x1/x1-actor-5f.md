# X1 — Rangda Bangda nose, room commands and linked follower

No direct family 3 placement for $5F in the 13 stage lists. Stage $0A event 76 at $85:A2B3 is room $5D, parameter 0, (5344,128). It requests eyes and nose only after $1E56 reaches $1400. Unlike the short-circuit Add chain in RangdaRoom.Admit, the native room attempts the nose even after eye allocation failure. The $88:B216 span of $23C bytes matches the X1RangdaTests checksum and the HunterBaseStudio Rangda.Nose entry. The common M8/X8 dispatch uses DBR $86 as established at $80:801B. Native lowering schedules setup on overshoot. Exposure, RNG and follower creation occur on the next update. RangdaPart.AdvanceNose draws and exposes on the crossing itself. Native reflection consumes prior terrain bits before an integer socket test and preserves fractions on snap. Managed NearSocket compares vector deltas and restores the whole center. Capture also precedes a separate setup update before the first rising step. In the contiguous room probe, $88:B216 (file $043216) first runs on t2. The closing signal reaches the nose on t235 and the first exposed scan is t314.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Room DP | +$37 | 2 | Nose slot address used to send an attack and include health. No null check at the reads. | `88:AD28`, `88:ABA5`, `88:AD7C` |
| Room DP | +$03 | 1 | Even command phase. Values 0, 2, 4 and 6 handle entry, acknowledgement, motion and return. | `88:AB77`, `88:AB90`, `88:ABA1`, `88:ABC3`, `88:ABC8` |
| Low WRAM | $1F42 | 1 | Room handshake. A nonzero value allows attack or return completion. | `88:AB92`, `88:AB9A`, `88:ABD6` |
| Nose DP | +$01 | 1 | Main selector 0 initialize, 2 active, 4 release. | `88:B216`, `88:B261` |
| Nose DP | +$02 | 1 | Motion 0 socket, 2 open, 4 bounce, 6 retract. Also commanded through room link. | `88:ABA9`, `88:B248`, `88:B2FB`, `88:B389`, `88:B3D1` |
| Nose DP | +$03 | 1 | Phase reset by room or motion transitions. Idle and bounce use 1 for setup done. Other motions use even table offsets. | `88:ABAC`, `88:B29C`, `88:B2B4`, `88:B306`, `88:B39B`, `88:B3C8` |
| Nose DP | +$04 | 3 | X fraction then little-endian integer. Capture writes only +$05/06. | `88:B35E`, `88:B37E`, `88:B3FF` |
| Nose DP | +$07 | 3 | Y fraction then little-endian integer. Vertical clamping preserves the fraction. | `88:B2F1`, `88:B2F5`, `88:B383`, `88:B3C4` |
| Nose DP | +$0F | 1 | Sequence status with completion in bit 7. | `88:B2D3`, `88:B3CD` |
| Nose DP | +$11 | 1 | Working attributes restored from +$36, masked on hit and toggled for debris. | `88:B246`, `88:B26C`, `88:B42E` |
| Nose DP | +$12 | 1 | Value 6 during idle and 4 during opening. | `88:B227`, `88:B2A4`, `88:B2C5` |
| Nose DP | +$1A | 2 | Signed X velocity, added in 8.8 units. | `88:B31C`, `88:B33E` |
| Nose DP | +$1C | 2 | Signed Y velocity, subtracted in 8.8 units. | `88:B2DD`, `88:B2E1`, `88:B321`, `88:B354`, `88:B3AA`, `88:B3AE` |
| Nose DP | +$20 | 2 | Base $D55B for the radius-12 box. The separate terrain record follows at $D560 (16,16,4). | `88:B237`, `88:B23B`, `88:B28C` |
| Nose DP | +$26 | 1 | Contact value initialized to six. | `88:B233` |
| Nose DP | +$27 | 1 | Health initialized to 12, low seven bits included in room total. | `88:B22F`, `88:AD7E` |
| Nose DP | +$28 | 1 | Response row 7, temporarily 5 after accepted hit. | `88:B22B`, `88:B276`, `88:B28A` |
| Nose DP | +$2B | 1 | Prior terrain contacts. Mask $03 acts on X and $0C on Y. | `88:B32C`, `88:B342` |
| Nose DP | +$30 | 1 | Collision gate set to 1 unless exposed. | `88:B24F`, `88:B255` |
| Nose DP | +$33 | 1 | Bit 6 suppresses hit and contact checks. Bit 7 records a reflection until the next bounce setup. | `88:B23D`, `88:B251`, `88:B2AB`, `88:B30A`, `88:B327`, `88:B334`, `88:B34A`, `88:B358`, `88:B38F` |
| Nose DP | +$34 | 1 | Response countdown in active updates, including the triggering update. No explicit initialization in the nose initializer. | `88:B27A`, `88:B280`, `88:B284` |
| Nose DP | +$35 | 1 | Direction bit controls velocity and follower parameter. | `88:B312`, `88:B3F1` |
| Nose DP | +$36 | 1 | Copy of starting attributes. | `88:B241`, `88:B244` |
| Low WRAM | $1F41 | 1 | Nose status 0 idle, 1 busy, $80 removed. Room reads this separately from health. | `88:AB84`, `88:ABB2`, `88:B2A6`, `88:B2C9`, `88:B3DC` |
| Data bank $86 | $D565 | 8 | Two four-byte velocity pairs indexed by four times the direction bit. | `88:B319`, `88:B31E` |
| Small object $3B DP | +$0B | 1 | Direction plus two. | `88:B3F6`, `82:FB06` |
| Small object $3B DP | +$0C | 2 | Owner address in low WRAM. No generation test here. | `88:B3FC`, `82:FB1D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9AD` | `98 FB` | `80` | `80:FB98` | `80:D55A` | Family 3 ID $5D at $F8F3 plus twice the ID. |
| `80:FB99` | `85 A9 88` | encoded | `88:A985` | `80:FB98` | Long entry address for actor $5D. |
| `80:F9B1` | `A2 FB` | `80` | `80:FBA2` | `80:D55A` | Family 3 ID $5F at $F8F3 plus twice the ID. |
| `80:FBA3` | `16 B2 88` | encoded | `88:B216` | `80:FBA2` | Long entry address for actor $5F. |
| `88:A98A` | `90 A9` | `88` | `88:A990` | `88:A987` | Room state zero. |
| `88:A98C` | `57 AA` | `88` | `88:AA57` | `88:A987` | Running room. |
| `88:A999` | `E0 A9` | `88` | `88:A9E0` | `88:A992` | Room setup substate $04. |
| `88:A9F5` | `DD AC` | `88` | `88:ACDD` | `88:A9F4` | Eye creation loop. |
| `88:A9F8` | `1A AD` | `88` | `88:AD1A` | `88:A9F7` | Nose creation. |
| `88:AD1B` | `21 83 82` | encoded | `82:8321` | `88:AD1A` | Search $0E68 up to $1228 exclusive in steps of $40. |
| `88:AA8B` | `77 AB` | `88` | `88:AB77` | `88:AA82` | Attack offset $02. |
| `88:AA86` | `66 AD` | `88` | `88:AD66` | `88:AA85` | Total the three parts. |
| `88:AB7C` | `84 AB` | `88` | `88:AB84` | `88:AB79` | Room phase 0. |
| `88:AB7E` | `9A AB` | `88` | `88:AB9A` | `88:AB79` | Room phase 2. |
| `88:AB80` | `B2 AB` | `88` | `88:ABB2` | `88:AB79` | Room phase 4. |
| `88:AB82` | `D6 AB` | `88` | `88:ABD6` | `88:AB79` | Room phase 6. |
| `88:B21B` | `21 B2` | `88` | `88:B221` | `88:B218` | Main byte offset 0. |
| `88:B21D` | `44 B2` | `88` | `88:B244` | `88:B218` | Main byte offset 2. |
| `88:B21F` | `DA B3` | `88` | `88:B3DA` | `88:B218` | Main byte offset 4. |
| `88:B294` | `9C B2` | `88` | `88:B29C` | `88:B24A` | Motion byte offset 0. |
| `88:B296` | `B4 B2` | `88` | `88:B2B4` | `88:B24A` | Motion byte offset 2. |
| `88:B298` | `02 B3` | `88` | `88:B302` | `88:B24A` | Motion byte offset 4. |
| `88:B29A` | `99 B3` | `88` | `88:B399` | `88:B24A` | Motion byte offset 6. |
| `88:B2B9` | `BF B2` | `88` | `88:B2BF` | `88:B2B6` | Opening phase byte offset 0. |
| `88:B2BB` | `D3 B2` | `88` | `88:B2D3` | `88:B2B6` | Opening phase byte offset 2. |
| `88:B2BD` | `E8 B2` | `88` | `88:B2E8` | `88:B2B6` | Opening phase byte offset 4. |
| `88:B39E` | `A4 B3` | `88` | `88:B3A4` | `88:B39B` | Return phase byte offset 0. |
| `88:B3A0` | `B7 B3` | `88` | `88:B3B7` | `88:B39B` | Return phase byte offset 2. |
| `88:B3A2` | `CD B3` | `88` | `88:B3CD` | `88:B39B` | Return phase byte offset 4. |
| `88:B222` | `7D 82 82` | encoded | `82:827D` | `88:B221` | Actor initialization. |
| `88:B258` | `43 9B 84` | encoded | `84:9B43` | `88:B257` | Incoming hit scan. |
| `88:B264` | `0C B4` | `88` | `88:B40C` | `88:B263` | Debris burst. |
| `88:B27D` | `03 9B 84` | encoded | `84:9B03` | `88:B27C` | Contact service. |
| `88:B28D` | `BE 91 84` | encoded | `84:91BE` | `88:B28C` | Terrain update. |
| `88:B2E9` | `5D 82 82` | encoded | `82:825D` | `88:B2E8` | Y movement. |
| `88:B30D` | `86 90 84` | encoded | `84:9086` | `88:B30C` | Direction draw. |
| `88:B32A` | `E3 B3` | `88` | `88:B3E3` | `88:B329` | Create follower. |
| `88:B395` | `0A 82 82` | encoded | `82:820A` | `88:B394` | XY movement. |
| `88:B3E0` | `98 83 82` | encoded | `82:8398` | `88:B3DF` | Slot release. |
| `88:B3E4` | `D3 82 82` | encoded | `82:82D3` | `88:B3E3` | Small allocation. |
| `88:B41A` | `D3 82 82` | encoded | `82:82D3` | `88:B419` | Debris allocation. |
| `80:F445` | `72 F5` | `80` | `80:F572` | `80:D36F` | Small ID $3B. |
| `80:F573` | `EA FA 82` | encoded | `82:FAEA` | `80:F572` | Long entry for $3B. |
| `80:F425` | `22 F5` | `80` | `80:F522` | `80:D36F` | Small ID $2B. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Long entry for $2B. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Dispatch a family 3 actor with M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Double the ID in +$0A for the bank $80 word table.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Room $5D and nose $5F share this dispatcher.
```

### 80:FB98

Actor $5D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB98   8   8   JSL $88A985       ; The long call returns via RTL to the local RTS.
80:FB9C   8   8   RTS
```

### 80:FBA2

Actor $5F bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBA2   8   8   JSL $88B216       ; The long call returns via RTL to the local RTS.
80:FBA6   8   8   RTS
```

### 88:A985

Enter room controller $5D.

```asm
; Source    M   X   Instruction       Interpretation
88:A985   8   8   LDX $01
88:A987   8   8   JMP ($A98A,X)     ; Even room states index program-bank words.
```

### 88:A990

Room initialization dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
88:A990   8   8   LDX $02
88:A992   8   8   JMP ($A995,X)     ; Substate $04 leads to the position test.
```

### 88:A9E0

Create the parts when the room coordinate matches.

```asm
; Source    M   X   Instruction       Interpretation
88:A9E0   8   8   REP #$20
88:A9E2  16   8   LDA $1E56
88:A9E5  16   8   CMP #$1400
88:A9E8  16   8   SEP #$20
88:A9EA   8   8   BNE $88:A9FA      ; Proceed only at word $1E56 = $1400.
88:A9EC   8   8   LDA #$06
88:A9EE   8   8   STA $02           ; Advance before any allocation. No rollback here.
88:A9F0   8   8   LDA #$08
88:A9F2   8   8   STA $3B
88:A9F4   8   8   JSR $ACDD         ; Attempt the two eyes first.
88:A9F7   8   8   JSR $AD1A         ; Try the nose independently of eye allocation.
88:A9FA   8   8   RTL
```

### 88:AD1A

Request a large slot.

```asm
; Source    M   X   Instruction       Interpretation
88:AD1A   8   8   JSL $828321       ; The allocator checks 15 slot headers, returning X16 with Z set on a free word.
```

### 88:AD1E

Initialize nose and retain a near link.

```asm
; Source    M   X   Instruction       Interpretation
88:AD1E   8  16   BNE $88:AD38      ; Failure skips the active flag, ID and room link.
88:AD20   8  16   INC $0000,X
88:AD23   8  16   LDA #$5F
88:AD25   8  16   STA $000A,X       ; Install ID $5F at +$0A of the new actor.
88:AD28   8  16   STX $37           ; Save the actor address in the room.
88:AD2A   8  16   REP #$20
88:AD2C  16  16   LDA #$1480
88:AD2F  16  16   STA $0005,X       ; Write integer coordinates ($1480,$0088).
88:AD32  16  16   LDA #$0088
88:AD35  16  16   STA $0008,X
```

### 88:AD38

Restore byte widths.

```asm
; Source    M   X   Instruction       Interpretation
88:AD38   8  16   SEP #$30          ; Failed M8 and successful M16 paths both execute SEP before RTS.
88:AD3A   8   8   RTS
```

### 88:AA80

Room attack and health service.

```asm
; Source    M   X   Instruction       Interpretation
88:AA80   8   8   LDX $02
88:AA82   8   8   JSR ($AA89,X)     ; Use even attack offset +$02.
88:AA85   8   8   JSR $AD66         ; Refresh aggregate HP after the attack handler.
88:AA88   8   8   RTL
```

### 88:AB77

Room command sequence for the nose.

```asm
; Source    M   X   Instruction       Interpretation
88:AB77   8   8   LDX $03
88:AB79   8   8   JMP ($AB7C,X)     ; Dispatch by room phase +$03.
```

### 88:AB84

Check availability.

```asm
; Source    M   X   Instruction       Interpretation
88:AB84   8   8   LDA $1F41
88:AB87   8   8   BPL $88:AB8E      ; A negative nose status cancels the attack.
88:AB89   8   8   STZ $02
88:AB8B   8   8   STZ $03
88:AB8D   8   8   RTS
```

### 88:AB8E

Request wall motion.

```asm
; Source    M   X   Instruction       Interpretation
88:AB8E   8   8   LDA #$02
88:AB90   8   8   STA $03
88:AB92   8   8   STZ $1F42         ; Clear acknowledgement before issuing command 2.
88:AB95   8   8   LDA #$02
88:AB97   8   8   JMP $AD3B
```

### 88:AB9A

Release the nose when walls acknowledge.

```asm
; Source    M   X   Instruction       Interpretation
88:AB9A   8   8   LDA $1F42
88:AB9D   8   8   BEQ $88:ABB1      ; Wait for nonzero $1F42.
88:AB9F   8   8   LDA #$04
88:ABA1   8   8   STA $03
88:ABA3   8   8   REP #$10
88:ABA5   8  16   LDX $37           ; Fetch the 16-bit nose address without a null test.
88:ABA7   8  16   LDA #$02
88:ABA9   8  16   STA $0002,X       ; Select nose motion 2 and clear its phase.
88:ABAC   8  16   STZ $0003,X
88:ABAF   8  16   SEP #$10
88:ABB1   8   8   RTS
```

### 88:ABB2

Check completed motion.

```asm
; Source    M   X   Instruction       Interpretation
88:ABB2   8   8   LDA $1F41
88:ABB5   8   8   BNE $88:ABCF      ; Nonzero nose status still busy or destroyed.
88:ABB7   8   8   LDA $1F3F
88:ABBA   8   8   AND $1F40
88:ABBD   8   8   CMP #$80          ; When the two eye bytes AND to $80, repeat from command phase 2.
88:ABBF   8   8   BNE $88:ABC6
88:ABC1   8   8   LDA #$02
88:ABC3   8   8   STA $03
88:ABC5   8   8   RTS
```

### 88:ABC6

Request wall return.

```asm
; Source    M   X   Instruction       Interpretation
88:ABC6   8   8   LDA #$06
88:ABC8   8   8   STA $03
88:ABCA   8   8   LDA #$04
88:ABCC   8   8   JMP $AD3B         ; Command 4, with room phase already at 6.
```

### 88:ABCF

Wait or cancel.

```asm
; Source    M   X   Instruction       Interpretation
88:ABCF   8   8   BPL $88:ABD5      ; Positive status waits. Negative resets both room selectors.
88:ABD1   8   8   STZ $02
88:ABD3   8   8   STZ $03
88:ABD5   8   8   RTS
```

### 88:ABD6

Complete wall cycle.

```asm
; Source    M   X   Instruction       Interpretation
88:ABD6   8   8   LDA $1F42
88:ABD9   8   8   BEQ $88:ABDF      ; Reset only after acknowledgement.
88:ABDB   8   8   STZ $02
88:ABDD   8   8   STZ $03
88:ABDF   8   8   RTS
```

### 88:AD66

Combine health from the three links.

```asm
; Source    M   X   Instruction       Interpretation
88:AD66   8   8   REP #$10
88:AD68   8  16   LDX $33           ; Load eye links +$33 and +$35 in order.
88:AD6A   8  16   LDA $0027,X
88:AD6D   8  16   AND #$7F
88:AD6F   8  16   STA $0000
88:AD72   8  16   LDX $35
88:AD74   8  16   LDA $0027,X
88:AD77   8  16   AND #$7F
88:AD79   8  16   STA $0001
88:AD7C   8  16   LDX $37           ; Read nose +$27 through the room pointer.
88:AD7E   8  16   LDA $0027,X
88:AD81   8  16   AND #$7F          ; Sum seven-bit values and force bit 7 in room health.
88:AD83   8  16   CLC
88:AD84   8  16   ADC $0000
88:AD87   8  16   CLC
88:AD88   8  16   ADC $0001
88:AD8B   8  16   ORA #$80
88:AD8D   8  16   STA $27
88:AD8F   8  16   SEP #$10
88:AD91   8   8   RTS
```

### 88:AA57

Room gate before command dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:AA57   8   8   LDA $02
88:AA59   8   8   CMP #$04
88:AA5B   8   8   BEQ $88:AA80
88:AA5D   8   8   LDA $1F3F
88:AA60   8   8   AND $1F40
88:AA63   8   8   AND $1F41         ; Include nose status in the AND of all three parts.
88:AA66   8   8   CMP #$80
88:AA68   8   8   BNE $88:AA80      ; Continue normal dispatch unless the common byte equals $80.
88:AA6A   8   8   LDA $0BCF
88:AA6D   8   8   AND #$7F
88:AA6F   8   8   BEQ $88:AA80
88:AA71   8   8   LDA #$04
88:AA73   8   8   STA $02           ; With nonzero low seven bits at $0BCF select room state 4.
88:AA75   8   8   STZ $03
88:AA77   8   8   STA $0BD8
88:AA7A   8   8   LDA #$02
88:AA7C   8   8   JML $848000
```

### 88:B216

Nose $5F main selector.

```asm
; Source    M   X   Instruction       Interpretation
88:B216   8   8   LDX $01
88:B218   8   8   JMP ($B21B,X)     ; Use +$01 as an even byte offset without a range check.
```

### 88:B221

Initialize once, returning before active update.

```asm
; Source    M   X   Instruction       Interpretation
88:B221   8   8   JSL $82827D       ; Common actor init sets +$01=2 and clears velocities.
88:B225   8   8   LDA #$06
88:B227   8   8   STA $12
88:B229   8   8   LDA #$07
88:B22B   8   8   STA $28           ; Start with response row 7, HP 12 and contact value 6.
88:B22D   8   8   LDA #$0C
88:B22F   8   8   STA $27
88:B231   8   8   LDA #$06
88:B233   8   8   STA $26
88:B235   8   8   LDA #$5B
88:B237   8   8   STA $20           ; Build near pointer $D55B in +$20/21.
88:B239   8   8   LDA #$D5
88:B23B   8   8   STA $21
88:B23D   8   8   STZ $33
88:B23F   8   8   LDA $11
88:B241   8   8   STA $36           ; Cache the attribute byte for restoration.
88:B243   8   8   RTL
```

### 88:B244

Run motion, hit and contact checks, cooldown, terrain and finalization in order.

```asm
; Source    M   X   Instruction       Interpretation
88:B244   8   8   LDA $36
88:B246   8   8   STA $11           ; Restore +$11 before motion.
88:B248   8   8   LDX $02
88:B24A   8   8   JSR ($B294,X)     ; Call motion through the +$02 selector.
88:B24D   8   8   LDA #$01
88:B24F   8   8   STA $30
88:B251   8   8   BIT $33
88:B253   8   8   BVS $88:B280      ; Bit 6 set keeps +$30=1 and skips both checks.
88:B255   8   8   STZ $30
88:B257   8   8   JSL $849B43       ; Exposed path clears +$30 and scans for incoming hits.
88:B25B   8   8   BEQ $88:B27C      ; Zero bypasses hit feedback but still reaches contact.
88:B25D   8   8   BPL $88:B26A      ; Positive skips the lethal path. Negative selects main state 4.
88:B25F   8   8   LDA #$04          ; A centered pellet at the occupied prior position (5248,144) on t315 defeats HP one.
88:B261   8   8   STA $01
88:B263   8   8   JSR $B40C         ; Attempt debris immediately. Disposal waits for state 4.
88:B266   8   8   JSL $84A4AB
88:B26A   8   8   LDA #$0E
88:B26C   8   8   TRB $11           ; Clear bits 1 through 3 of the restored attributes.
88:B26E   8   8   LDA #$13
88:B270   8   8   JSL $8088A2       ; Issue feedback request $13.
88:B274   8   8   LDA #$05
88:B276   8   8   STA $28           ; Select row 5 before starting countdown.
88:B278   8   8   LDA #$3C
88:B27A   8   8   STA $34
88:B27C   8   8   JSL $849B03       ; Run the contact service even on a nonzero hit.
88:B280   8   8   LDA $34
88:B282   8   8   BEQ $88:B28C
88:B284   8   8   DEC $34           ; Decrement on the hit update too, leaving $3B from $3C.
88:B286   8   8   BNE $88:B28C
88:B288   8   8   LDA #$07
88:B28A   8   8   STA $28           ; Restore row 7 when the decrement reaches zero, after the scan.
88:B28C   8   8   JSL $8491BE       ; Terrain refreshes the contact byte consumed by later motion.
88:B290   8   8   JML $8280B4       ; Tail return through the common service.
```

### 88:B29C

Latch idle setup once.

```asm
; Source    M   X   Instruction       Interpretation
88:B29C   8   8   LDX $03
88:B29E   8   8   BNE $88:B2B3
88:B2A0   8   8   INC $03           ; Set phase 1 as a local initialized marker.
88:B2A2   8   8   LDA #$06
88:B2A4   8   8   STA $12
88:B2A6   8   8   STZ $1F41         ; Publish idle, then set bit 6 and start sequence 2.
88:B2A9   8   8   LDA #$40
88:B2AB   8   8   TSB $33
88:B2AD   8   8   LDA #$02
88:B2AF   8   8   JSL $848F07
88:B2B3   8   8   RTS
```

### 88:B2B4

Lowering phase table.

```asm
; Source    M   X   Instruction       Interpretation
88:B2B4   8   8   LDX $03
88:B2B6   8   8   JMP ($B2B9,X)     ; Even +$03 indexes bank $88 words.
```

### 88:B2BF

Open.

```asm
; Source    M   X   Instruction       Interpretation
88:B2BF   8   8   LDA #$02
88:B2C1   8   8   STA $03
88:B2C3   8   8   LDA #$04
88:B2C5   8   8   STA $12
88:B2C7   8   8   LDA #$01
88:B2C9   8   8   STA $1F41         ; Mark busy and start sequence 3. The room writes this command on t235 while the second wall is still occupied.
88:B2CC   8   8   LDA #$03
88:B2CE   8   8   JSL $848F07
88:B2D2   8   8   RTS
```

### 88:B2D3

Wait for opening completion.

```asm
; Source    M   X   Instruction       Interpretation
88:B2D3   8   8   LDA $0F
88:B2D5   8   8   BPL $88:B2E3      ; Negative +$0F selects phase 4 and vertical speed $FF00.
88:B2D7   8   8   LDA #$04
88:B2D9   8   8   STA $03
88:B2DB   8   8   LDA #$00
88:B2DD   8   8   STA $1C
88:B2DF   8   8   LDA #$FF
88:B2E1   8   8   STA $1D
88:B2E3   8   8   JSL $848EEA       ; Tick the sequence after checking completion.
88:B2E7   8   8   RTS
```

### 88:B2E8

Lower by one pixel per update.

```asm
; Source    M   X   Instruction       Interpretation
88:B2E8   8   8   JSL $82825D       ; The Y service subtracts signed 8.8 velocity.
88:B2EC   8   8   REP #$20
88:B2EE  16   8   LDA #$0090
88:B2F1  16   8   CMP $08
88:B2F3  16   8   BCS $88:B2FF      ; Stay while integer Y <= $0090. On overshoot clamp only its integer part.
88:B2F5  16   8   STA $08           ; Y=144 on t312. One later overshoot clamps Y back to 144 and selects command four without a draw.
88:B2F7  16   8   SEP #$20
88:B2F9   8   8   LDA #$04
88:B2FB   8   8   STA $02           ; Schedule bounce setup for next update. Bit 6 remains set.
88:B2FD   8   8   STZ $03
88:B2FF   8   8   SEP #$20          ; Both incoming accumulator widths normalize here.
88:B301   8   8   RTS
```

### 88:B302

Select the first bounce direction.

```asm
; Source    M   X   Instruction       Interpretation
88:B302   8   8   LDX $03
88:B304   8   8   BNE $88:B32C      ; Any nonzero local phase runs the bounce instead.
88:B306   8   8   INC $03
88:B308   8   8   LDA #$40
88:B30A   8   8   TRB $33           ; Clear bit 6 before this update reaches the hit service. On t314 weapon exclusion clears and this draw leaves RNG $08A6 in the seed $1239 room trace.
88:B30C   8   8   JSL $849086
88:B310   8   8   AND #$01          ; One random bit gives index 0 or 4 after shifting twice.
88:B312   8   8   STA $35
88:B314   8   8   ASL A
88:B315   8   8   ASL A
88:B316   8   8   TAX
88:B317   8   8   REP #$20
88:B319  16   8   LDA $D565,X       ; DBR $86 gives (+$0180,+$0180) or (-$0180,+$0180) in signed 8.8 units.
88:B31C  16   8   STA $1A
88:B31E  16   8   LDA $D567,X
88:B321  16   8   STA $1C
88:B323  16   8   SEP #$20
88:B325   8   8   LDA #$80
88:B327   8   8   TRB $33           ; Clear the prior reflection latch.
88:B329   8   8   JMP $B3E3         ; Attempt follower allocation and return directly to the active loop without moving.
```

### 88:B32C

Reflect from saved contacts and test the integer socket before moving.

```asm
; Source    M   X   Instruction       Interpretation
88:B32C   8   8   LDA $2B
88:B32E   8   8   BIT #$03          ; Either low bit negates X once.
88:B330   8   8   BEQ $88:B342
88:B332   8   8   LDA #$80
88:B334   8   8   TSB $33           ; Latch a bounce for this excursion.
88:B336   8   8   REP #$20
88:B338  16   8   LDA $1A
88:B33A  16   8   EOR #$FFFF
88:B33D  16   8   INC A
88:B33E  16   8   STA $1A
88:B340  16   8   SEP #$20
88:B342   8   8   LDA $2B
88:B344   8   8   BIT #$0C          ; Bits 2 or 3 independently negate Y. Corners can flip both.
88:B346   8   8   BEQ $88:B358
88:B348   8   8   LDA #$80
88:B34A   8   8   TSB $33
88:B34C   8   8   REP #$20
88:B34E  16   8   LDA $1C
88:B350  16   8   EOR #$FFFF
88:B353  16   8   INC A
88:B354  16   8   STA $1C
88:B356  16   8   SEP #$20
88:B358   8   8   BIT $33
88:B35A   8   8   BPL $88:B394      ; Until bit 7 is set, skip capture.
88:B35C   8   8   REP #$21          ; Clear carry and switch to 16-bit arithmetic.
88:B35E  16   8   LDA $05
88:B360  16   8   ADC #$EB80
88:B363  16   8   CLC
88:B364  16   8   ADC #$0008
88:B367  16   8   CMP #$0010
88:B36A  16   8   BCS $88:B392      ; Reject unless X is in [$1478,$1488).
88:B36C  16   8   LDA $08
88:B36E  16   8   CLC
88:B36F  16   8   ADC #$FF70
88:B372  16   8   CLC
88:B373  16   8   ADC #$0008
88:B376  16   8   CMP #$0010
88:B379  16   8   BCS $88:B392      ; Reject unless Y is in [$0088,$0098).
88:B37B  16   8   LDA #$1480
88:B37E  16   8   STA $05           ; Restore integer X and Y without touching either fraction.
88:B380  16   8   LDA #$0090
88:B383  16   8   STA $08
88:B385  16   8   SEP #$20
88:B387   8   8   LDA #$06
88:B389   8   8   STA $02           ; Schedule return motion with phase zero.
88:B38B   8   8   STZ $03
88:B38D   8   8   LDA #$40
88:B38F   8   8   TSB $33           ; Set bit 6 now, skipping damage checks and integration on capture.
88:B391   8   8   RTS
```

### 88:B392

Integrate a free bounce.

```asm
; Source    M   X   Instruction       Interpretation
88:B392  16   8   SEP #$20          ; Normalize A16 on rejected capture. The unreflected path enters at $B394 with A8.
88:B394   8   8   JSL $82820A       ; Add X speed and subtract Y speed before later terrain checks.
88:B398   8   8   RTS
```

### 88:B399

Return phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
88:B399   8   8   LDX $03
88:B39B   8   8   JMP ($B39E,X)     ; Even phase offsets select setup, rise or finish.
```

### 88:B3A4

Set up retraction.

```asm
; Source    M   X   Instruction       Interpretation
88:B3A4   8   8   LDA #$02
88:B3A6   8   8   STA $03
88:B3A8   8   8   LDA #$80
88:B3AA   8   8   STA $1C           ; Write $0080, half a pixel upward per later update.
88:B3AC   8   8   LDA #$00
88:B3AE   8   8   STA $1D
88:B3B0   8   8   LDA #$04
88:B3B2   8   8   JSL $848F07       ; Start sequence 4 before the first rising step.
88:B3B6   8   8   RTS
```

### 88:B3B7

Retract.

```asm
; Source    M   X   Instruction       Interpretation
88:B3B7   8   8   JSL $82825D
88:B3BB   8   8   REP #$20
88:B3BD  16   8   LDA #$0088
88:B3C0  16   8   CMP $08
88:B3C2  16   8   BCC $88:B3CA      ; If integer Y exceeds $0088 keep rising. Otherwise clamp and choose phase 4.
88:B3C4  16   8   STA $08
88:B3C6  16   8   LDX #$04
88:B3C8  16   8   STX $03
88:B3CA  16   8   SEP #$20
88:B3CC   8   8   RTS
```

### 88:B3CD

Finish retraction.

```asm
; Source    M   X   Instruction       Interpretation
88:B3CD   8   8   LDA $0F
88:B3CF   8   8   BPL $88:B3D5      ; Negative completion clears both selectors. Idle publishes zero next update.
88:B3D1   8   8   STZ $02
88:B3D3   8   8   STZ $03
88:B3D5   8   8   JSL $848EEA       ; Tick after sampling the old flags.
88:B3D9   8   8   RTS
```

### 88:B3DA

Retire a defeated nose.

```asm
; Source    M   X   Instruction       Interpretation
88:B3DA   8   8   LDA #$80
88:B3DC   8   8   STA $1F41         ; Publish $80 to the room. At t316 the earlier owner has already recomputed zero masked HP. It sees all three retired flags on t317.
88:B3DF   8   8   JML $828398       ; Clear slot words +$00, +$02 and +$0E via shared tail.
```

### 88:B3E3

Try a small follower slot.

```asm
; Source    M   X   Instruction       Interpretation
88:B3E3   8   8   JSL $8282D3       ; Search $1928 up to $1D08 exclusive in $20 steps. Return X16.
```

### 88:B3E7

Set up type $3B follower.

```asm
; Source    M   X   Instruction       Interpretation
88:B3E7   8  16   BNE $88:B409      ; Nonzero result skips the entire setup. No retry on this bounce.
88:B3E9   8  16   INC $0000,X
88:B3EC   8  16   LDA #$3B
88:B3EE   8  16   STA $000A,X
88:B3F1   8  16   LDA $35
88:B3F3   8  16   CLC
88:B3F4   8  16   ADC #$02
88:B3F6   8  16   STA $000B,X       ; Pass direction plus two as parameter.
88:B3F9   8  16   REP #$20
88:B3FB  16  16   TDC
88:B3FC  16  16   STA $000C,X       ; TDC gives the 16-bit parent DP. Copy its integer coordinates as well.
88:B3FF  16  16   LDA $05
88:B401  16  16   STA $0005,X
88:B404  16  16   LDA $08
88:B406  16  16   STA $0008,X
```

### 88:B409

Converge allocation outcomes.

```asm
; Source    M   X   Instruction       Interpretation
88:B409   8  16   SEP #$30          ; Both failure with A8 and success with A16 return at byte widths.
88:B40B   8   8   RTS
```

### 88:B40C

Lethal hit burst.

```asm
; Source    M   X   Instruction       Interpretation
88:B40C   8   8   REP #$10
88:B40E   8  16   LDA $11
88:B410   8  16   ORA #$20
88:B412   8  16   STA $7F838F       ; Write the current attributes OR $20 to the shared byte.
88:B416   8  16   LDY #$000F        ; Y counts down from 15 for at most 16 attempts.
88:B419   8  16   JSL $8282D3
88:B41D   8  16   BNE $88:B44F      ; First failed allocation terminates the burst.
88:B41F   8  16   INC $0000,X
88:B422   8  16   LDA #$2B
88:B424   8  16   STA $000A,X       ; Install small-slot ID $2B.
88:B427   8  16   LDA $11
88:B429   8  16   STA $0011,X
88:B42C   8  16   EOR #$40
88:B42E   8  16   STA $11           ; Alternate bit 6 between successful children.
88:B430   8  16   JSL $849086
88:B434   8  16   AND #$03
88:B436   8  16   CLC
88:B437   8  16   ADC #$5D
88:B439   8  16   ORA #$80
88:B43B   8  16   STA $000B,X       ; Draw one parameter $DD through $E0 per success.
88:B43E   8  16   REP #$20
88:B440  16  16   LDA $05
88:B442  16  16   STA $0005,X
88:B445  16  16   LDA $08
88:B447  16  16   STA $0008,X
88:B44A  16  16   SEP #$20
88:B44C   8  16   DEY
88:B44D   8  16   BPL $88:B419      ; Repeat after copying integer coordinates.
88:B44F   8  16   SEP #$10
88:B451   8   8   RTS
```

### 80:D36B

Dispatch small-slot effects.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Use the small-slot ID in the independent $F3CF table.
```

### 80:F572

Small object $3B.

```asm
; Source    M   X   Instruction       Interpretation
80:F572   8   8   JSL $82FAEA       ; Forward to the small-object handler.
80:F576   8   8   RTS
```

### 80:F522

Small object $2B.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; Forward to the small-object handler.
80:F526   8   8   RTS
```

### 82:FAEA

Follower setup and lifetime.

```asm
; Source    M   X   Instruction       Interpretation
82:FAEA   8   8   LDX $01
82:FAEC   8   8   BNE $82:FB0F      ; After setup skip directly to the tick.
82:FAEE   8   8   LDA #$02
82:FAF0   8   8   STA $01
82:FAF2   8   8   LDA #$04
82:FAF4   8   8   STA $12
82:FAF6   8   8   LDA $7F838F
82:FAFA   8   8   STA $11
82:FAFC   8   8   LDA $7F828F
82:FB00   8   8   STA $18
82:FB02   8   8   LDA #$9B
82:FB04   8   8   STA $16
82:FB06   8   8   LDA $0B           ; Parameter plus 5 gives sequence 7 or 8.
82:FB08   8   8   CLC
82:FB09   8   8   ADC #$05
82:FB0B   8   8   JSL $848F07
82:FB0F   8   8   JSL $848EEA       ; Advance even on the initial update.
82:FB13   8   8   LDA $0F
82:FB15   8   8   BPL $82:FB1B
82:FB17   8   8   JML $828398       ; Negative sequence status retires the slot before reading the link.
```

### 82:FB1B

Follow the nose.

```asm
; Source    M   X   Instruction       Interpretation
82:FB1B   8   8   REP #$30
82:FB1D  16  16   LDX $0C           ; Load the saved DP address as X16 and copy parent integer X,Y without a type check.
82:FB1F  16  16   LDA $0005,X
82:FB22  16  16   STA $05
82:FB24  16  16   LDA $0008,X
82:FB27  16  16   STA $08
82:FB29  16  16   SEP #$30
82:FB2B   8   8   JML $8280B4
```

## Sources

- `XSharp.Bosses.X1/RangdaPart.cs`
- `XSharp.Bosses.X1/Controllers/RangdaPattern.cs`
- `XSharp.Bosses.X1/RangdaRoom.cs`
- `XSharp.Tests/X1RangdaTests.cs`
- `docs/bosses/encounters/X1-Rangda.md`
- `tools/parity/test_x1_fortress_victory.py`
- `docs/parity/native-code/x1/x1-actor-5d.md`
- `docs/parity/native-code/x1/x1-rangda-bangda.md`

## Open questions

- Measure the managed thought and hit passes across the lowering boundary. The ROM control has a centered hit after exposure, a miss, and a surviving target. Fractional placement, other bounce trajectories and natural timing still need comparison.
- No guarantee of live slot exhaustion or stale links. The linked $3B effect reads its owner unchecked. Debris $2B behavior beyond the bridge and the common damage services are outside this review.
