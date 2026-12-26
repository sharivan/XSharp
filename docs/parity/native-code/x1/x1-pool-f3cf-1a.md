# X1 — Small $1A from enemy $23, temporary terrain probe and periodic $0C allocation

Neither the 62 family 1 placements nor the enemy placements directly instantiate the relevant small $1A or its $23 producer. The stage 1 type 2 event $14 occurs twice, with decimal tuples [1,46,2,20,1,6032,1168] and [1,52,2,20,0,6400,608]. Its $23 actor attempts to create this object at the start of its terminal sequence. The small object moves before sampling the material 16 units below it. A strict vertical cutoff or any material other than $0D triggers two requests and retirement. Retention permits a periodic child attempt at counter multiples of 32 and submission on odd values. The parent and the periodic child use distinct allocation failure policies.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small record | +$00 | 1 | Occupancy. Negative and positive values take different routes in the selective scan. | `80:D363`, `80:D388`, `82:C32E`, `82:839A` |
| Small $1A | +$01 | 1 | Zero enters setup, then any nonzero byte selects the single active path. | `82:F10F`, `82:F113` |
| Small $1A | +$04 | 3 | X with an eight-bit fraction. Producer writes only the two integer bytes. | `82:C34F`, `82:820D`, `82:8211`, `82:821E` |
| Small $1A | +$07 | 3 | Y with an eight-bit fraction. Motion precedes the unsigned cutoff test. | `82:C354`, `82:8223`, `82:8227`, `82:823A`, `82:F143` |
| Small record | +$0A | 1 | Selector doubled by either updater. Child IDs use this pool directory. | `82:C333`, `80:D36B`, `80:D392`, `82:C50B`, `84:A489` |
| Small $1A | +$0E | 1 | Service flag tested in the selective scan and rewritten by the visibility helper. | `80:D369`, `80:D39B`, `82:80D6`, `82:80DD` |
| Small $1A | +$12 | 1 | Submission queue selector inherited by this path. | `82:80E1` |
| Small $1A | +$16 | 1 | Sequence group $30. | `82:F117`, `84:8F0E` |
| Small $1A | +$17 | 1 | Initial sequence is the low seven bits of producer +$0F. The common initializer replaces the byte. | `82:C348`, `82:F127`, `84:8F49`, `84:8F4D` |
| Small $1A | +$1A | 2 | Horizontal speed initially zero with zero horizontal acceleration. | `82:F121`, `82:818B`, `82:8191`, `82:820F` |
| Small $1A | +$1C | 2 | Vertical speed decreases by eight before movement. The lower limit test follows movement. | `82:F123`, `82:817D`, `82:8183`, `82:8225`, `82:F136`, `82:F13A` |
| Small $1A | +$1E | 1 | Unsigned vertical acceleration magnitude. | `82:F11D`, `82:8178`, `82:817A` |
| Small $1A | +$1F | 1 | Last byte of this record, independently masked even though read with a word load. | `82:F119`, `82:8186`, `82:8188` |
| Address relative to D | +$29 | 2 | Borrowed offsets beyond the $20-byte stride. Temporarily write signed X = 0, Y = 16 over the next page offsets +$09 and +$0A. Both exits restore them. | `82:F147`, `82:F14C`, `82:F150`, `84:90BC`, `84:90CF`, `82:F15D`, `82:F172` |
| WRAM | $1E5C | 2 | Base for unsigned cutoff with a $0140 margin. | `82:F13C`, `82:F140` |
| WRAM | $0B9C | 1 | Low five bits gate the small-child request. Bit zero selects odd-only submission. | `82:F176`, `82:F180` |
| WRAM | $0B92 | 3 | Indirect material table base used with the map word as Y. | `84:90FE`, `84:9103`, `84:9108` |
| WRAM | $1F17 | 1 | Ordinary or selective small-slot service in this main loop. | `80:D293` |
| Type 2 event $14 | +$0B | 1 | Stage parameter supplied to the regular enemy. | `82:FE5F`, `82:FE61` |
| Enemy $23 | +$01 | 1 | Phase four dispatches the defeat sequence. | `82:BD64`, `82:BE7F` |
| Enemy $23 | +$02 | 1 | Active action, then terminal step. Advanced before the small allocation. | `82:BE13`, `82:BE81`, `82:C1DE`, `82:C1EB` |
| Small $0C | +$0B | 1 | Subtype three selects initial vertical velocity $0140 and immediate movement. | `82:C510`, `81:F13B`, `81:F145`, `81:F15D` |
| Small $02 | +$0B | 1 | Subtype five selects its initial sequence. | `84:A495`, `81:EE98` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Selective small sweep. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary small sweep. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Event sweep. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Selective service for a positive slot with bit seven of +$0E set. |
| `80:F3D3` | `61 F4` | `80` | `80:F461` | `80:D36F` | Small $02 dispatch word at $F3CF plus four. |
| `80:F3E7` | `93 F4` | `80` | `80:F493` | `80:D36F` | Small $0C dispatch word at $F3CF plus $18. |
| `80:F403` | `D1 F4` | `80` | `80:F4D1` | `80:D36F` | Selector $1A indexes the bank-$80 table at $F3CF + 2 * $1A. |
| `80:F462` | `87 EE 81` | encoded | `81:EE87` | `80:F461` | Removal child controller. |
| `80:F494` | `1D F1 81` | encoded | `81:F11D` | `80:F493` | Periodic child controller. |
| `80:F4D2` | `0F F1 82` | encoded | `82:F10F` | `80:F4D1` | Long call to the assigned controller. |
| `80:F5D8` | `5A F6` | `80` | `80:F65A` | `80:D3C1` | Type 2 ID $14 at $F5B0 + $28. |
| `80:F65B` | `49 FE 82` | encoded | `82:FE49` | `80:F65A` | First-stage producer. |
| `80:F939` | `76 FA` | `80` | `80:FA76` | `80:D55A` | Enemy $23 from $F8F3 plus $46. |
| `80:FA77` | `64 BD 82` | encoded | `82:BD64` | `80:FA76` | Long target of the producer. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Submission queue offset $00 selects the word in bank $82. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Submission queue offset $02 selects the word in bank $82. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Submission queue offset $04 selects the word in bank $82. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Submission queue offset $06 selects the word in bank $82. |
| `82:80F2` | `5F 81` | `82` | `82:815F` | `82:80E7` | Submission queue offset $08 selects the word in bank $82. |
| `82:80F4` | `F6 80` | `82` | `82:80F6` | `82:80E7` | Submission queue offset $0A selects the word in bank $82. |
| `82:BD69` | `6F BD` | `82` | `82:BD6F` | `82:BD66` | Enemy $23 phase offset $00 selects the word in bank $82. |
| `82:BD6B` | `13 BE` | `82` | `82:BE13` | `82:BD66` | Enemy $23 phase offset $02 selects the word in bank $82. |
| `82:BD6D` | `DE C1` | `82` | `82:C1DE` | `82:BD66` | Enemy $23 phase offset $04 selects the word in bank $82. |
| `82:BE9F` | `CB BF` | `82` | `82:BFCB` | `82:BE15` | Enemy $23 active action offset $00 selects the word in bank $82. |
| `82:BEA1` | `04 C0` | `82` | `82:C004` | `82:BE15` | Enemy $23 active action offset $02 selects the word in bank $82. |
| `82:BEA3` | `25 C1` | `82` | `82:C125` | `82:BE15` | Enemy $23 active action offset $04 selects the word in bank $82. |
| `82:BEA5` | `A9 BE` | `82` | `82:BEA9` | `82:BE15` | Enemy $23 active action offset $06 selects the word in bank $82. |
| `82:BEA7` | `1F BF` | `82` | `82:BF1F` | `82:BE15` | Enemy $23 active action offset $08 selects the word in bank $82. |
| `82:C1E3` | `E9 C1` | `82` | `82:C1E9` | `82:C1E0` | Producer terminal action offset $00 selects the word in bank $82. |
| `82:C1E5` | `FF C1` | `82` | `82:C1FF` | `82:C1E0` | Producer terminal action offset $02 selects the word in bank $82. |
| `82:C1E7` | `23 C2` | `82` | `82:C223` | `82:C1E0` | Producer terminal action offset $04 selects the word in bank $82. |
| `82:C1EE` | `2A C3` | `82` | `82:C32A` | `82:C1ED` | Call the unguarded producer. |
| `82:C1F1` | `AB A4 84` | encoded | `84:A4AB` | `82:C1F0` | Separate destruction request. |
| `82:C32B` | `D3 82 82` | encoded | `82:82D3` | `82:C32A` | Search the $20-byte pool. |
| `82:C501` | `D3 82 82` | encoded | `82:82D3` | `82:C500` | Reserve a small child slot. |
| `82:C51E` | `86 90 84` | encoded | `84:9086` | `82:C51D` | Source of the horizontal displacement. |
| `82:F12A` | `07 8F 84` | encoded | `84:8F07` | `82:F129` | Common sequence initialization. |
| `82:F12E` | `74 81 82` | encoded | `82:8174` | `82:F12D` | Velocity and position helper. |
| `82:F153` | `A0 90 84` | encoded | `84:90A0` | `82:F152` | Test temporary horizontal and vertical offsets. |
| `82:F162` | `AB A4 84` | encoded | `84:A4AB` | `82:F161` | Common destruction request. |
| `82:F168` | `33 A3 84` | encoded | `84:A333` | `82:F167` | Additional service on removal. |
| `82:F16C` | `98 83 82` | encoded | `82:8398` | `82:F16B` | Ordinary slot cleanup. |
| `82:F17E` | `00 C5` | `82` | `82:C500` | `82:F17D` | Periodic service on the retained path. |
| `82:F187` | `B4 80 82` | encoded | `82:80B4` | `82:F186` | Test visibility and submit this direct page. |
| `82:FE54` | `21 83 82` | encoded | `82:8321` | `82:FE53` | Request a regular enemy slot. |
| `84:90A1` | `A4 90` | `84` | `84:90A4` | `84:90A0` | Read terrain at signed offsets. |
| `84:90F7` | `6A 91` | `84` | `84:916A` | `84:90F6` | Compute the word displacement. |
| `84:A468` | `D3 82 82` | encoded | `82:82D3` | `84:A467` | Small-pool allocation for the destruction request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Main gameplay scan selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Nonzero $1F17 selects the restricted small sweep.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary one.
80:D298   8   8   JSR $D380
80:D29B   8   8   BRA $80:D2A0      ; Both lead to the independent event gate.
```

### 80:D29D

Ordinary small sweep and event gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Process all occupied small slots.
80:D2A0   8   8   LDX $1F18         ; Read the event mode after the small pass.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects the ordinary event sweep.
80:D2A5   8   8   JSR $D3D2         ; Otherwise use the restricted event sweep.
80:D2A8   8   8   BRA $80:D2AD
```

### 80:D2AA

Ordinary event call.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Run the event sweep after small objects.
```

### 80:D35B

Ordinary $20-byte pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD               ; Set D to this record.
80:D361  16   8   SEP #$30          ; Both accumulator and index registers become bytes at each visit.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Empty records bypass the ID read.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit seven of the service flags before dispatch.
```

### 80:D36B

Byte-indexed dispatcher for this pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Read the slot-local selector.
80:D36D   8   8   ASL A             ; Double the byte ID for a two-byte program-bank table.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Dispatch using a word in bank $80 at $F3CF plus this displacement.
```

### 80:D372

Ordinary scan continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D372   8   8   REP #$21          ; Widen A and clear carry before adding the stride.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; A candidate at $1D08 is already outside the pool.
80:D37B  16   8   BCC $80:D360      ; Visit all 31 direct pages through $1CE8.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Selective update scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Select the same records by direct page.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip an empty record.
80:D38C   8   8   BPL $80:D39B      ; A positive status bypasses the controller. Only negative occupied records reach this dispatch.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit seven of +$0E before running the controller.
```

### 80:D392

Byte-indexed dispatcher for this pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D392   8   8   LDA $0A           ; Read the slot-local selector.
80:D394   8   8   ASL A             ; Double the byte ID for a two-byte program-bank table.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Dispatch using a word in bank $80 at $F3CF plus this displacement.
```

### 80:D399

Selective return.

```asm
; Source    M   X   Instruction       Interpretation
80:D399   8   8   BRA $80:D3A3      ; Rejoin the stride calculation without the positive-status service.
```

### 80:D39B

Positive status and common scan continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip the service unless +$0E is negative.
80:D39F   8   8   JSL $8280B4       ; Call the common submission without advancing the controller.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Step $20.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Repeat below $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:D3B1

Stage event dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; This pool follows the small pool in memory.
80:D3B6  16   8   TCD
80:D3B7  16   8   SEP #$30
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip empty events.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Index the event table with twice its ID.
80:D3C4   8   8   REP #$21
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance by $10.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D556

Enemy dispatch, separate from the small table.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read enemy ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Index by twice that byte.
```

### 80:F461

Removal child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F461   8   8   JSL $81EE87       ; Call small $02.
80:F465   8   8   RTS               ; Return to the small scan.
```

### 80:F493

Periodic child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F493   8   8   JSL $81F11D       ; Call the separate small $0C controller.
80:F497   8   8   RTS               ; Unwind the local return.
```

### 80:F4D1

Program-bank bridge for the assigned selector.

```asm
; Source    M   X   Instruction       Interpretation
80:F4D1   8   8   JSL $82F10F       ; Call the long handler with the corresponding slot selected by D.
80:F4D5   8   8   RTS               ; Return through the original short frame.
```

### 80:F65A

Type 2 event $14 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F65A   8   8   JSL $82FE49       ; Call the actor producer.
80:F65E   8   8   RTS               ; Unwind the short dispatch frame.
```

### 80:FA76

Producer bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA76   8   8   JSL $82BD64       ; Enter enemy $23.
80:FA7A   8   8   RTS               ; Return through the short frame.
```

### 81:EE87

Small $02 setup.

```asm
; Source    M   X   Instruction       Interpretation
81:EE87   8   8   LDA $01
81:EE89   8   8   BNE $81:EEA2      ; Any existing phase skips setup.
81:EE8B   8   8   INC $01
81:EE8D   8   8   LDA $0BB9
81:EE90   8   8   AND #$30
81:EE92   8   8   ORA #$04
81:EE94   8   8   STA $11           ; Initialize the attribute byte.
81:EE96   8   8   STZ $12
81:EE98   8   8   LDA $0B           ; Use the producer subtype as the sequence selector.
81:EE9A   8   8   JSL $848F07
81:EE9E   8   8   JML $8280B4       ; Submit immediately.
```

### 81:EEA2

Removal child active service.

```asm
; Source    M   X   Instruction       Interpretation
81:EEA2   8   8   JSL $8280B4
81:EEA6   8   8   LDA $0E
81:EEA8   8   8   BEQ $81:EEB3      ; A rejected submission ends it.
81:EEAA   8   8   JSL $848EEA
81:EEAE   8   8   LDA $0F
81:EEB0   8   8   BMI $81:EEB3      ; A negative sequence marker also ends it.
81:EEB2   8   8   RTL
```

### 81:EEB3

Removal child exit.

```asm
; Source    M   X   Instruction       Interpretation
81:EEB3   8   8   JML $828398       ; Free the slot.
```

### 81:F11D

Child setup with subtype three.

```asm
; Source    M   X   Instruction       Interpretation
81:F11D   8   8   LDA $01
81:F11F   8   8   BNE $81:F165      ; Skip setup after the first call.
81:F121   8   8   INC $01
81:F123   8   8   LDA $7F8218
81:F127   8   8   STA $18
81:F129   8   8   LDA #$25
81:F12B   8   8   STA $11
81:F12D   8   8   LDA #$1A
81:F12F   8   8   STA $16           ; Here $1A is a group number, not the slot ID.
81:F131   8   8   LDA $0B
81:F133   8   8   AND #$7F          ; Use low seven bits of the subtype.
81:F135   8   8   JSL $848F07
81:F139   8   8   STZ $12
81:F13B   8   8   LDA $0B
81:F13D   8   8   BIT #$02
81:F13F   8   8   BEQ $81:F165      ; Bit one is set for three.
81:F141   8   8   STZ $1E
81:F143   8   8   STZ $1F
81:F145   8   8   LDA $0B
81:F147   8   8   BMI $81:F158      ; The sign bit is clear.
81:F149   8   8   LSR A             ; Shift bit zero into carry.
81:F14A   8   8   REP #$20
81:F14C  16   8   BCC $81:F153      ; Subtype three therefore takes the positive $0140 branch.
81:F14E  16   8   LDA #$0140
81:F151  16   8   BRA $81:F15D
```

### 81:F153

Alternate subtype.

```asm
; Source    M   X   Instruction       Interpretation
81:F153  16   8   LDA #$0200        ; Even low bit selects $0200.
81:F156  16   8   BRA $81:F15D
```

### 81:F158

Negative subtype.

```asm
; Source    M   X   Instruction       Interpretation
81:F158   8   8   REP #$20
81:F15A  16   8   LDA #$00C0        ; Set the smaller $00C0 initial value.
```

### 81:F15D

Set child velocities.

```asm
; Source    M   X   Instruction       Interpretation
81:F15D  16   8   STA $1C           ; For subtype three this is $0140.
81:F15F  16   8   STZ $1A           ; Clear X velocity.
81:F161  16   8   SEP #$20
81:F163   8   8   BRA $81:F17E      ; Continue directly into integration.
```

### 81:F165

Existing child.

```asm
; Source    M   X   Instruction       Interpretation
81:F165   8   8   JSL $848EEA       ; Advance the sequence.
81:F169   8   8   LDA $0B
81:F16B   8   8   BIT #$02
81:F16D   8   8   BNE $81:F17E      ; Bit one selects motion again.
81:F16F   8   8   LDA $1F2D
81:F172   8   8   STA $19
81:F174   8   8   LDA $0F
81:F176   8   8   BPL $81:F191      ; Other subtypes can remain on a nonnegative sequence byte.
81:F178   8   8   STZ $19
81:F17A   8   8   JML $828398       ; Ended sequence retires those subtypes.
```

### 81:F17E

Moving child material gate.

```asm
; Source    M   X   Instruction       Interpretation
81:F17E   8   8   JSL $82820A       ; Integrate its two velocity words.
81:F182   8   8   JSR $F19A         ; Run a separate local probe.
81:F185   8   8   CMP #$0D
81:F187   8   8   BEQ $81:F191      ; Keep it for material $0D.
81:F189   8   8   CMP #$0E
81:F18B   8   8   BEQ $81:F191      ; Also keep it for $0E.
81:F18D   8   8   JML $828398       ; Otherwise release.
```

### 82:80B4

Visibility test on odd updates.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Require unsigned (X - $1E4D + 32) below 320.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Require unsigned (Y - $1E50 + 16) below 256.
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear +$0E on rejection and retain the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Visible slot.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 to the service flags.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use the existing queue selector.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A          ; A negative selector maps to offset ten.
82:80E7   8   8   JMP ($80EA,X)     ; Choose the queue routine with the byte offset.
```

### 82:80F6

Negative queue selector fallback.

```asm
; Source    M   X   Instruction       Interpretation
82:80F6   8   8   LDA $00E7
82:80F9   8   8   CMP #$20
82:80FB   8   8   BCS $82:810A      ; Reject a full 32-entry list.
82:80FD   8   8   ASL A
82:80FE   8   8   TAX
82:80FF   8   8   REP #$20
82:8101  16   8   TDC
82:8102  16   8   STA $0920,X       ; Store this direct page at the next two-byte position.
82:8105  16   8   SEP #$20
82:8107   8   8   INC $00E7         ; Advance the count.
82:810A   8   8   RTL
```

### 82:810B

Queue selector zero.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Reject count at least 32.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Store this direct page in the next queue.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment its byte count.
82:811F   8   8   RTL
```

### 82:8174

Velocity update with two independent byte magnitudes.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Preserve incoming status.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Mask away the adjacent horizontal byte.
82:817D  16   8   SBC $1C           ; Compute the vertical magnitude minus old velocity.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store its two-complement negation, giving old velocity minus acceleration.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F           ; Read from +$1F with a word load across the record boundary.
82:8188  16   8   AND #$00FF        ; Discard the next byte before use.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Repeat subtraction for the X velocity.
82:8193  16   8   BRA $82:820B      ; Enter the position update after its separate PHP.
```

### 82:820B

Integrate two signed 8.8 velocities into three-byte coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Clear carry for the X update.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Store the fractional and low integer bytes of X.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A             ; Supply $FF for a negative velocity, preserving carry.
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Update the high X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract vertical velocity so a negative value increases Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Prepare sign extension without altering carry.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow into the high Y byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the status saved by the caller of this shared body.
```

### 82:823D

Position helper return.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; This caller saved byte widths.
```

### 82:82D3

Small-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at the same base used by both scans.
82:82D8  16  16   LDA $0000,X       ; Test the combined status and phase word.
82:82DB  16  16   BEQ $82:833B      ; Return a free slot via the common zero path.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; The first excluded address is $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return A = 1 with X still at that endpoint on exhaustion.
82:82EC   8  16   RTL
```

### 82:8307

Next pool boundary.

```asm
; Source    M   X   Instruction       Interpretation
82:8307   8   8   REP #$30
82:8309  16  16   LDX #$1D08        ; The failure endpoint $1D08 is also the first record address in this different allocator.
82:830C  16  16   LDA $0000,X
82:830F  16  16   BEQ $82:833B
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Records here are $10 bytes apart.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08        ; Stop at $1E08.
82:831A  16  16   BCC $82:830C
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01
82:8320   8  16   RTL
```

### 82:833B

Shared allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Return A8 and X16 with Z set.
82:833D   8  16   RTL
```

### 82:8398

Free the record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear status and phase.
82:839C  16   8   STZ $02           ; Clear the next two bytes.
82:839E  16   8   STZ $0E           ; Clear both service and sequence-status bytes. Position, selector and velocities are not erased here.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:BD64

Producer phase selector.

```asm
; Source    M   X   Instruction       Interpretation
82:BD64   8   8   LDX $01
82:BD66   8   8   JMP ($BD69,X)     ; Phase four selects the defeat switch.
```

### 82:BE13

Parent active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:BE13   8   8   LDX $02
82:BE15   8   8   JSR ($BE9F,X)     ; Run the current action.
82:BE18   8   8   LDA $39
82:BE1A   8   8   BNE $82:BE46      ; Skip the read when +$39 is set.
82:BE1C   8   8   JSL $8491BE
82:BE20   8   8   LDA $2B
82:BE22   8   8   BIT #$04
82:BE24   8   8   BEQ $82:BE46      ; Bit two gates the next decision.
82:BE26   8   8   LDA $0B
82:BE28   8   8   BNE $82:BE30
82:BE2A   8   8   LDA $27
82:BE2C   8   8   CMP #$24
82:BE2E   8   8   BCS $82:BE3E      ; Reach the change to action six when the zero parameter and health checks allow it.
82:BE30   8   8   REP #$20
82:BE32  16   8   LDA $1C
82:BE34  16   8   EOR #$FFFF
82:BE37  16   8   INC A
82:BE38  16   8   STA $1C           ; Invert vertical velocity on the alternate path.
82:BE3A  16   8   SEP #$20
82:BE3C   8   8   BRA $82:BE46
```

### 82:BE3E

Parent hit transition.

```asm
; Source    M   X   Instruction       Interpretation
82:BE3E   8   8   INC $39
82:BE40   8   8   LDA #$06
82:BE42   8   8   STA $02           ; Select action six on the alternate branch.
82:BE44   8   8   STZ $03
82:BE46   8   8   JSR $C27D
82:BE49   8   8   LDA $2E
82:BE4B   8   8   CMP #$0E
82:BE4D   8   8   BNE $82:BE5B      ; Material $0E triggers another inversion.
82:BE4F   8   8   REP #$20
82:BE51  16   8   LDA $1C
82:BE53  16   8   EOR #$FFFF
82:BE56  16   8   INC A
82:BE57  16   8   STA $1C
82:BE59  16   8   SEP #$20
82:BE5B   8   8   LDA $7F832E
82:BE5F   8   8   STA $11
82:BE61   8   8   JSL $849B43
82:BE65   8   8   BEQ $82:BE87      ; A zero hit result bypasses propagation.
82:BE67   8   8   INC $3C
82:BE69   8   8   REP #$10
82:BE6B   8  16   LDX $3A
82:BE6D   8  16   STA $003C,X       ; Copy the hit value through the retained slot address.
82:BE70   8  16   LDA $27
82:BE72   8  16   STA $0027,X       ; Copy the health byte.
82:BE75   8  16   SEP #$10
82:BE77   8   8   LDA $27
82:BE79   8   8   AND #$7F
82:BE7B   8   8   BNE $82:BE87      ; Nonzero masked health retains normal service.
82:BE7D   8   8   LDA #$04
82:BE7F   8   8   STA $01           ; Zero health selects phase four.
82:BE81   8   8   STZ $02           ; Reset action and substep for $C1DE.
82:BE83   8   8   STZ $03
82:BE85   8   8   BRA $82:BE93
```

### 82:BE87

Finish the active parent update.

```asm
; Source    M   X   Instruction       Interpretation
82:BE87   8   8   LDA $3C
82:BE89   8   8   BEQ $82:BE8F      ; Skip clearing the attribute mask when pending status is zero.
82:BE8B   8   8   LDA #$0E
82:BE8D   8   8   TRB $11
82:BE8F   8   8   JSL $849B03
82:BE93   8   8   LDA $11           ; Both paths combine +$11 with the saved mask.
82:BE95   8   8   AND #$3F
82:BE97   8   8   ORA $33
82:BE99   8   8   STA $11
82:BE9B   8   8   JML $8280B4       ; Finish by submitting the parent.
```

### 82:C1DE

Enemy $23 terminal action selector.

```asm
; Source    M   X   Instruction       Interpretation
82:C1DE   8   8   LDX $02
82:C1E0   8   8   JMP ($C1E3,X)     ; Dispatch through three consecutive words.
```

### 82:C1E9

Enemy $23 produces the small object.

```asm
; Source    M   X   Instruction       Interpretation
82:C1E9   8   8   LDA #$02
82:C1EB   8   8   STA $02           ; Advance before the creation attempt.
82:C1ED   8   8   JSR $C32A         ; Create small $1A first.
82:C1F0   8   8   JSL $84A4AB       ; Request the independent destruction effect second.
82:C1F4   8   8   STZ $29
82:C1F6   8   8   LDA #$F0
82:C1F8   8   8   STA $2A           ; The parent retains its own probe at Y minus 16.
82:C1FA   8   8   LDA #$78
82:C1FC   8   8   STA $36           ; Load a 120-tick countdown.
82:C1FE   8   8   RTL
```

### 82:C1FF

Parent motion continues independently.

```asm
; Source    M   X   Instruction       Interpretation
82:C1FF   8   8   JSL $8490A0
82:C203   8   8   CMP #$0E
82:C205   8   8   BNE $82:C213      ; Material $0E selects inversion of the parent vertical velocity.
82:C207   8   8   REP #$20
82:C209  16   8   LDA $1C
82:C20B  16   8   EOR #$FFFF
82:C20E  16   8   INC A
82:C20F  16   8   STA $1C
82:C211  16   8   SEP #$20
82:C213   8   8   JSL $82820A       ; Integrate the parent coordinates.
82:C217   8   8   JSR $C27D
82:C21A   8   8   DEC $36           ; Count down after movement.
82:C21C   8   8   BNE $82:C222
82:C21E   8   8   LDA #$04
82:C220   8   8   STA $02           ; Choose action four on expiry.
82:C222   8   8   RTL
```

### 82:C223

Parent completion gate.

```asm
; Source    M   X   Instruction       Interpretation
82:C223   8   8   LDA #$25
82:C225   8   8   STA $0A           ; Temporarily select enemy $25 for the query.
82:C227   8   8   JSL $84A1D0
82:C22B   8   8   LDA #$23
82:C22D   8   8   STA $0A           ; Restore the producer ID $23.
82:C22F   8   8   TYA
82:C230   8   8   BNE $82:C254      ; A nonzero result delays cleanup.
82:C232   8   8   REP #$20
82:C234  16   8   LDA $7FD700
82:C238  16   8   STA $1E5E         ; Restore saved global words.
82:C23B  16   8   LDA $7FD702
82:C23F  16   8   STA $1E60
82:C242  16   8   LDA $7FD704
82:C246  16   8   STA $1E68
82:C249  16   8   LDA $7FD706
82:C24D  16   8   STA $1E6E
82:C250  16   8   JSL $828398       ; Release the parent.
82:C254  16   8   RTL
```

### 82:C32A

Producer requests a small slot.

```asm
; Source    M   X   Instruction       Interpretation
82:C32A   8   8   JSL $8282D3       ; No status branch follows the allocator here.
```

### 82:C32E

Producer writes the child unconditionally.

```asm
; Source    M   X   Instruction       Interpretation
82:C32E   8  16   INC $0000,X       ; Increment the low byte even if the allocator returned the excluded address.
82:C331   8  16   LDA #$1A
82:C333   8  16   STA $000A,X       ; Set the small-pool selector to $1A.
82:C336   8  16   LDA $7F832E
82:C33A   8  16   ORA $33
82:C33C   8  16   STA $0011,X       ; Combine the long attribute byte with producer +$33.
82:C33F   8  16   LDA $18
82:C341   8  16   STA $0018,X       ; Copy producer +$18.
82:C344   8  16   LDA $0F
82:C346   8  16   AND #$7F
82:C348   8  16   STA $0017,X       ; Save low seven bits of producer +$0F as the initial sequence selector.
82:C34B   8  16   REP #$20
82:C34D  16  16   LDA $05
82:C34F  16  16   STA $0005,X       ; Copy integer X.
82:C352  16  16   LDA $08
82:C354  16  16   STA $0008,X       ; Copy integer Y. Neither fractional byte is set here.
82:C357  16  16   SEP #$20
82:C359   8  16   SEP #$10          ; Restore byte indices.
82:C35B   8   8   RTS
```

### 82:C500

Periodic small object request.

```asm
; Source    M   X   Instruction       Interpretation
82:C500   8   8   JSL $8282D3       ; Try the same bounded pool during the retained path.
```

### 82:C504

Spawn small $0C subtype three.

```asm
; Source    M   X   Instruction       Interpretation
82:C504   8  16   BNE $82:C530      ; Failure cleanly skips every child write.
82:C506   8  16   INC $0000,X
82:C509   8  16   LDA #$0C
82:C50B   8  16   STA $000A,X       ; Store selector $0C.
82:C50E   8  16   LDA #$03
82:C510   8  16   STA $000B,X       ; Set parameter three.
82:C513   8  16   REP #$21
82:C515  16  16   LDA $08
82:C517  16  16   ADC #$0010
82:C51A  16  16   STA $0008,X       ; Place 16 below current integer Y.
82:C51D  16  16   JSL $849086
82:C521  16  16   AND #$001F        ; Keep five bits from the generator.
82:C524  16  16   CLC
82:C525  16  16   ADC $05
82:C527  16  16   SEC
82:C528  16  16   SBC #$0010        ; Combined with adding X this gives a displacement from -16 through +15.
82:C52B  16  16   STA $0005,X
82:C52E  16  16   SEP #$20
82:C530   8  16   SEP #$10          ; Restore byte indices on both outcomes.
82:C532   8   8   RTS
```

### 82:F10F

First visit.

```asm
; Source    M   X   Instruction       Interpretation
82:F10F   8   8   LDX $01           ; Read phase as a byte.
82:F111   8   8   BNE $82:F12D      ; Every nonzero phase skips setup.
82:F113   8   8   INC $01           ; Increment zero to one.
82:F115   8   8   LDA #$30
82:F117   8   8   STA $16           ; Set group $30.
82:F119   8   8   STZ $1F           ; Clear the horizontal acceleration byte.
82:F11B   8   8   LDA #$08
82:F11D   8   8   STA $1E           ; Set vertical acceleration to eight.
82:F11F   8   8   REP #$20
82:F121  16   8   STZ $1A           ; Clear both velocity words.
82:F123  16   8   STZ $1C
82:F125  16   8   SEP #$20
82:F127   8   8   LDA $17           ; Use the incoming +$17 as the argument.
82:F129   8   8   JML $848F07       ; Return through the long sequence initializer, with no integration yet.
```

### 82:F12D

Active motion, cutoff and probe.

```asm
; Source    M   X   Instruction       Interpretation
82:F12D   8   8   JSL $828174       ; Apply acceleration before moving.
82:F131   8   8   REP #$20
82:F133  16   8   LDA #$FE00
82:F136  16   8   CMP $1C           ; Subtract the updated velocity from $FE00 for the comparison.
82:F138  16   8   BMI $82:F13C      ; A set N flag leaves it unchanged.
82:F13A  16   8   STA $1C           ; Otherwise write $FE00 after this movement.
82:F13C  16   8   LDA $1E5C
82:F13F  16   8   CLC
82:F140  16   8   ADC #$0140        ; Form a 16-bit cutoff $1E5C + $0140.
82:F143  16   8   CMP $08
82:F145  16   8   BCC $82:F15F      ; Only Y strictly above that unsigned word bypasses the probe.
82:F147  16   8   LDA $29           ; Read a word beyond this record, at the following slot base plus nine.
82:F149  16   8   PHA               ; Save both bytes on the stack.
82:F14A  16   8   SEP #$20
82:F14C   8   8   STZ $29           ; Overwrite the low byte with zero.
82:F14E   8   8   LDA #$10
82:F150   8   8   STA $2A           ; Install $10 as the high byte.
82:F152   8   8   JSL $8490A0       ; Query with temporary offsets.
82:F156   8   8   CMP #$0D
82:F158   8   8   BEQ $82:F16F      ; Exact result $0D takes the alternate restoration path.
82:F15A   8   8   REP #$20
82:F15C  16   8   PLA
82:F15D  16   8   STA $29           ; Restore the saved word on other results.
```

### 82:F15F

Cutoff or material mismatch.

```asm
; Source    M   X   Instruction       Interpretation
82:F15F   8   8   SEP #$20          ; The cutoff path never pushed the word. The mismatch path already restored it.
82:F161   8   8   JSL $84A4AB       ; Request the common destruction effect at the current integer coordinates.
82:F165   8   8   LDA #$3C
82:F167   8   8   JSL $84A333       ; Submit an additional request with parameter 60.
82:F16B   8   8   JML $828398       ; Clear the current slot after both requests.
```

### 82:F16F

Material $0D keeps the record alive.

```asm
; Source    M   X   Instruction       Interpretation
82:F16F   8   8   REP #$20
82:F171  16   8   PLA               ; Recover the full word by widening A before PLA.
82:F172  16   8   STA $29           ; Undo the temporary overwrite even on success.
82:F174  16   8   SEP #$20
82:F176   8   8   LDA $0B9C
82:F179   8   8   BIT #$1F
82:F17B   8   8   BNE $82:F180      ; Skip the local service unless the low five global counter bits are zero.
82:F17D   8   8   JSR $C500         ; Run only at multiples of 32.
82:F180   8   8   LDA $0B9C
82:F183   8   8   LSR A
82:F184   8   8   BCC $82:F18A      ; Even ticks return directly, including the periodic service tick.
82:F186   8   8   JML $8280B4       ; Odd ticks enter the visibility and submission test.
```

### 82:F18A

Retained even tick.

```asm
; Source    M   X   Instruction       Interpretation
82:F18A   8   8   RTL               ; Return to the RTS bridge without a submission.
```

### 82:FE49

Event setup.

```asm
; Source    M   X   Instruction       Interpretation
82:FE49   8   8   LDX $01
82:FE4B   8   8   BNE $82:FE53      ; Any nonzero phase enters the next stage.
82:FE4D   8   8   INC $01           ; Latch the phase before invoking the setup service.
82:FE4F   8   8   JML $84A187
```

### 82:FE53

Event enemy request.

```asm
; Source    M   X   Instruction       Interpretation
82:FE53   8   8   JSL $828321       ; The caller goes directly to writes without a failure branch.
```

### 82:FE57

Event writes the enemy.

```asm
; Source    M   X   Instruction       Interpretation
82:FE57   8  16   INC $0000,X
82:FE5A   8  16   LDA #$23
82:FE5C   8  16   STA $000A,X       ; Set enemy $23.
82:FE5F   8  16   LDA $0B
82:FE61   8  16   STA $000B,X       ; Copy the staged parameter.
82:FE64   8  16   BEQ $82:FE6E      ; Zero skips the height override.
82:FE66   8  16   REP #$20
82:FE68  16  16   LDA #$04A0
82:FE6B  16  16   STA $0008,X       ; Nonzero sets Y = $04A0.
82:FE6E  16  16   SEP #$30
82:FE70   8   8   JML $828398       ; Retire the event.
```

### 84:8F07

Initialize a sequence, following only control metadata.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the original argument.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Form three times the low group byte.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X
84:8F20  16  16   STA $14           ; Set the base address.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Select the bank for indirect reads.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the low argument byte for a relative word.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Install the cursor.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Initialize the delay.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Store the status byte.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Overwrite the original +$17 input.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore caller DB.
84:8F50   8   8   PLP               ; Restore caller status.
```

### 84:8F51

Setup return.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; The initial long tail has no local return frame.
```

### 84:9086

Generator for the periodic child.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP
84:9087   8   8   REP #$20
84:9089  16   8   LDA $0BA6
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Add the original word to its doubled value.
84:9091  16   8   XBA
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Store the high result byte in the high state byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6
84:909B   8   8   STA $0BA6         ; Add it to the old low byte with wrapping.
84:909E   8   8   PLP               ; Restore the word accumulator used by the caller.
```

### 84:909F

Generator return.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16  16   RTL               ; The caller masks the result before computing the displacement.
```

### 84:90A0

Long terrain query entry.

```asm
; Source    M   X   Instruction       Interpretation
84:90A0   8   8   JSR $90A4         ; Invoke the local material reader and unwind the long return.
84:90A3   8   8   RTL
```

### 84:90A4

Save the caller and rebase D to zero.

```asm
; Source    M   X   Instruction       Interpretation
84:90A4   8   8   PHD               ; Preserve the current direct page.
84:90A5   8   8   PHX
84:90A6   8   8   PHP
84:90A7   8   8   REP #$30
84:90A9  16  16   TDC
84:90AA  16  16   TAX               ; Retain its address in X.
84:90AB  16  16   LDA #$0000
84:90AE  16  16   TCD               ; Set D to zero.
84:90AF  16  16   SEP #$20
84:90B1   8  16   BRA $84:90BA      ; Bypass the alternate entry.
```

### 84:90BA

Sample the material at integer (X, Y + 16).

```asm
; Source    M   X   Instruction       Interpretation
84:90BA   8  16   STZ $01
84:90BC   8  16   LDA $29,X         ; Read horizontal offset through the saved slot base.
84:90BE   8  16   BPL $84:90C2
84:90C0   8  16   DEC $01
84:90C2   8  16   CLC
84:90C3   8  16   ADC $05,X         ; Add it to integer X with sign extension.
84:90C5   8  16   STA $00
84:90C7   8  16   LDA $06,X
84:90C9   8  16   ADC $01
84:90CB   8  16   STA $01
84:90CD   8  16   STZ $03
84:90CF   8  16   LDA $2A,X         ; Read vertical offset.
84:90D1   8  16   BPL $84:90D5
84:90D3   8  16   DEC $03
84:90D5   8  16   CLC
84:90D6   8  16   ADC $08,X         ; Add it to integer Y.
84:90D8   8  16   STA $02
84:90DA   8  16   AND #$F0
84:90DC   8  16   STA $0A           ; Save the row aligned to 16.
84:90DE   8  16   LDA $09,X
84:90E0   8  16   ADC $03
84:90E2   8  16   STA $03
84:90E4   8  16   STA $0B
84:90E6   8  16   LDA $00
84:90E8   8  16   AND #$0F
84:90EA   8  16   INC A
84:90EB   8  16   STA $0C           ; Keep the low X nibble plus one.
84:90ED   8  16   LDA $02
84:90EF   8  16   AND #$0F
84:90F1   8  16   INC A
84:90F2   8  16   STA $0E           ; Keep the low Y nibble plus one.
84:90F4   8  16   REP #$20
84:90F6  16  16   JSR $916A         ; Compute the map displacement.
84:90F9  16  16   LDA $7E2000,X     ; Read a map word and transfer that value to Y.
84:90FD  16  16   TAY
84:90FE  16  16   LDA $0B92
84:9101  16  16   STA $10           ; Assemble a long pointer from $0B92 onwards.
84:9103  16  16   LDA $0B94
84:9106  16  16   STA $12
84:9108  16  16   LDA [$10],Y       ; Read the indexed material entry.
84:910A  16  16   AND #$00FF        ; Keep the low byte only.
84:910D  16  16   PLP               ; Restore the inner saved status.
```

### 84:910E

Return material to the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:910E   8   8   PLX               ; Recover the saved byte index.
84:910F   8   8   PLD               ; Restore the original slot direct page.
84:9110   8   8   RTS
```

### 84:916A

Map lookup for the signed-offset sample.

```asm
; Source    M   X   Instruction       Interpretation
84:916A  16  16   LDA #$E800
84:916D  16  16   STA $10           ; Point scratch at $7E:E800.
84:916F  16  16   LDA #$007E
84:9172  16  16   STA $12
84:9174  16  16   LDA $02
84:9176  16  16   AND #$00F0
84:9179  16  16   ASL A
84:917A  16  16   STA $04           ; Row displacement is twice the low Y byte masked to $F0.
84:917C  16  16   LDA $00
84:917E  16  16   AND #$00FF
84:9181  16  16   LSR A
84:9182  16  16   LSR A
84:9183  16  16   LSR A
84:9184  16  16   AND #$FFFE        ; Align the shifted low X byte to a word.
84:9187  16  16   CLC
84:9188  16  16   ADC $04
84:918A  16  16   STA $06           ; Save this local word displacement.
84:918C  16  16   LDA $00
84:918E  16  16   XBA
84:918F  16  16   AND #$001F        ; Keep five bits of the X page.
84:9192  16  16   STA $04
84:9194  16  16   LDA $02
84:9196  16  16   AND #$1F00
84:9199  16  16   LSR A
84:919A  16  16   LSR A
84:919B  16  16   LSR A
84:919C  16  16   CLC
84:919D  16  16   ADC $04           ; Add the Y page times 32.
84:919F  16  16   TAY
84:91A0  16  16   LDA [$10],Y       ; Read the page selector.
84:91A2  16  16   AND #$00FF
84:91A5  16  16   TAY
84:91A6  16  16   XBA
84:91A7  16  16   ASL A             ; Scale its low byte by $200.
84:91A8  16  16   CLC
84:91A9  16  16   ADC $06
84:91AB  16  16   TAX               ; Return map displacement in X.
84:91AC  16  16   RTS
```

### 84:A333

Removal request arguments.

```asm
; Source    M   X   Instruction       Interpretation
84:A333   8   8   PHP
84:A334   8   8   SEP #$30
84:A336   8   8   LDX #$03          ; Choose three for X and one for Y.
84:A338   8   8   LDY #$01
84:A33A   8   8   BRA $84:A33F      ; Skip over the alternative entry.
```

### 84:A33F

Publish the request.

```asm
; Source    M   X   Instruction       Interpretation
84:A33F   8   8   STA $1E7A         ; Write the supplied 60.
84:A342   8   8   STX $1E83         ; Store X and the two copies of Y.
84:A345   8   8   STY $1E7F
84:A348   8   8   STY $1E81
84:A34B   8   8   STZ $1E85
84:A34E   8   8   LDA #$02
84:A350   8   8   TSB $1E78         ; Set bit one of $1E78.
84:A353   8   8   PLP               ; Restore caller status.
```

### 84:A354

Service return.

```asm
; Source    M   X   Instruction       Interpretation
84:A354   8   8   RTL               ; Return for the cleanup transfer.
```

### 84:A463

Conditional destruction producer.

```asm
; Source    M   X   Instruction       Interpretation
84:A463   8   8   REP #$10
84:A465   8  16   SEP #$20
84:A467   8  16   JSL $8282D3       ; Request another small slot before freeing the current one.
84:A46B   8  16   BNE $84:A4A9      ; Skip all initialization on exhaustion.
84:A46D   8  16   STA $701000
84:A471   8  16   CMP $701000
84:A475   8  16   BEQ $84:A481      ; The read-back result selects the counter path.
84:A477   8  16   DEC $1F9D
84:A47A   8  16   BPL $84:A484
84:A47C   8  16   STZ $1F9D         ; Clear on the negative decrement path.
84:A47F   8  16   BRA $84:A484      ; Join the successful claim.
```

### 84:A481

Initialize small $02.

```asm
; Source    M   X   Instruction       Interpretation
84:A481   8  16   INC $1F9D         ; Increment the counter on equality.
84:A484   8  16   INC $0000,X       ; Mark occupied.
84:A487   8  16   LDA #$02
84:A489   8  16   STA $000A,X       ; Select $02.
84:A48C   8  16   LDA $0004
84:A48F   8  16   STA $0016,X       ; Copy parameter eight from scratch.
84:A492   8  16   LDA $0005
84:A495   8  16   STA $000B,X       ; Set subtype five.
84:A498   8  16   STZ $0018,X
84:A49B   8  16   REP #$20
84:A49D  16  16   LDA $0000
84:A4A0  16  16   STA $0005,X       ; Copy integer X and Y.
84:A4A3  16  16   LDA $0002
84:A4A6  16  16   STA $0008,X
84:A4A9  16  16   PLP               ; Failure joins here with A8, success with A16. PLP restores both.
```

### 84:A4AA

Return to caller.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AA   8   8   RTL               ; Resume with byte widths for the path under review.
```

### 84:A4AB

Removal request.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AB   8   8   PHP
84:A4AC   8   8   LDA #$23
84:A4AE   8   8   JSL $8088A2
84:A4B2   8   8   REP #$20
84:A4B4  16   8   LDA $05
84:A4B6  16   8   STA $0000         ; Store X in scratch.
84:A4B9  16   8   LDA $08
84:A4BB  16   8   STA $0002         ; Store Y in scratch.
84:A4BE  16   8   LDA #$0508
84:A4C1  16   8   STA $0004         ; Supply the two request parameters as one word.
84:A4C4  16   8   BRA $84:A463      ; Branch to the shared producer.
```

## Sources

- `docs/parity/native-code/x1/x1-event-14.md`
- `docs/parity/native-code/x1/x1-actor-planty.md`
- `docs/parity/native-code/x1/x1-actor-ray-trap.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-actor-missile.md`

## Open questions

- The leading-word search returns X = $1D08 when the small pool is full. The $23 producer still writes through X. The overlapping pool addresses follow statically from the two scans. Whether this condition occurs in a real encounter is unknown.
- The borrowed terrain word is outside this record and is restored synchronously. In the last slot its address is $1D11. No interrupt interleaving, normal queue selection or inherited fractional byte values were measured.
- Material numbers are recorded as compared. No inference about the displayed effect, exhaustive producers, event reachability, timing in seconds or runtime parity.
