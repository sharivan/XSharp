# X2 — Magnet Mine steering, attachment and chain reaction

X2 USA ordinary selection $0E resolves to player weapon $0D through $06:AF68. The corresponding charged row selects a different actor, $16. The normal shot enters at $02:AC08. Flight stops on the first overlap with another occupied weapon or on terrain. A completed attachment releases the player's shot count before the mine expires, permitting a later request while this slot remains occupied. At the terminal marker a second pass redirects every overlapping peer outside lifetimes 0, 8 and $0A. Neither local scan filters by weapon ID. This pool is independent of type-numbered stage placements. Counting the flight collision update as 0 and assuming no interruptions, setup occurs at 1, count release at 12, the end of the armed wait at 72, detonation setup at 73, the full scan at 96 and slot release at 97.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Object direct page | +$00 | 1 | A nonzero header allows ordinary dispatch. The restricted traversal tests bit 7. | `80:D0A8`, `80:D0CA`, `80:D0CE` |
| Object direct page | +$0A | 1 | Pool-local ID, doubled for the word table. | `80:D100` |
| Object direct page | +$01 | 1 | Lifetime index. 0 sets up the weapon, 2 runs normal behavior and 4, 6 and 8 share a transition. $0A retires the slot. | `02:AC08`, `02:AC1B`, `02:AC64`, `02:ACD9`, `02:ACDE`, `02:AD2A` |
| Object direct page | +$02 | 1 | Normal action 0 flight or 2 attaching. Terminal actions reuse the byte through +$3A. | `02:AC67`, `02:AC98`, `02:ACE2`, `02:ACE9` |
| Object direct page | +$03 | 1 | Attachment substate 0 starts, 2 waits, 4 counts down. | `02:AC9F`, `02:ACAC`, `02:ACC1` |
| Object direct page | +$05 | 2 | Integer X initialized from the player and the signed direction of the launch offset. | `01:8955`, `80:D0F2` |
| Object direct page | +$08 | 2 | Integer Y initialized from player Y and the sign-extended offset. | `01:895E`, `80:D0F6` |
| Object direct page | +$0E | 1 | Prior presentation byte after clearing bit 7. Zero during lifetime 2 requests direct release. | `80:D0FE`, `02:AC5E`, `02:AC64` |
| Object direct page | +$0F | 1 | Bit 7 is sampled before advancement for both attachment and detonation. | `02:ACBB`, `02:AD24` |
| Object direct page | +$11 | 1 | Flags copied from the player. Bit 6 controls initial X speed and displacement. | `02:AC33`, `02:AC3E`, `01:8949`, `02:AD17` |
| Object direct page | +$16 | 1 | Group $0F during flight and attachment, then 8 for the terminal action. | `02:AC52`, `02:AD1B` |
| Object direct page | +$1A | 2 | Signed X speed in 1/256 pixel units, initially plus or minus two pixels per update. | `02:AC45`, `02:AC85` |
| Object direct page | +$1C | 2 | Signed upward speed, initially zero. Each held direction changes magnitude by half a pixel per call within the plus or minus four limit. | `02:AC47`, `08:E6DA`, `08:E6F4` |
| Object direct page | +$20 | 2 | Bank-$06 descriptor. Initial center offset (0,0) and radii (4,4) change to (0,-8) and (17,18). | `02:AC4C`, `02:AD0D`, `08:D866` |
| Object direct page | +$2B | 1 | Terrain result. Any nonzero byte reaches the same attachment state as a weapon overlap. | `02:AC92`, `02:AC94` |
| Object direct page | +$30 | 1 | Eligibility byte for receiver scans. The detonation wrapper stores frame parity after either terminal action. | `02:AC21`, `02:ACF2`, `02:AD06`, `02:AD2C`, `08:D7B6` |
| Object direct page | +$37 | 1 | Predecrement countdown loaded with 60 at the attachment marker. | `02:ACC5`, `02:ACD3` |
| Object direct page | +$38 | 1 | Bit 6 records the early count release. BIT tests V when A is byte-wide. | `02:AC25`, `02:ACCC`, `02:AD39`, `02:AD3B` |
| Object direct page | +$3A | 1 | Persistent detonation substate. Zero at initialization, then 2 after the first terminal action. | `02:AC23`, `02:ACE0`, `02:ACEB` |
| Object direct page | +$3C | 1 | Launch offset byte index consumed without scaling by the position helper. | `08:B78A`, `01:892B`, `01:892D`, `01:8939` |
| Low RAM | $1F45 | 1 | Incremented at first initialization and decremented only on cleanup, including the direct retirement path. Its separate player-side test can remain nonzero after +$35 is released. | `02:AC29`, `02:AD36`, `08:BEE5` |
| Low RAM | $0A0D | 1 | Player +$35. Count decremented either at the attachment marker or on retirement, with +$38 preventing a double release on that path. | `08:B735`, `02:ACC7`, `02:AD3D` |
| Low RAM | $0A0F | 1 | Player +$37. Direction bits 3 and 2 are independent and checked in that order. | `08:E6C4`, `08:E6DE` |
| Low RAM | $09CC | 1 | Global low nibble gates the periodic command. Low bit also determines terminal eligibility. | `02:AC74`, `02:ACED` |
| Low RAM | $0000 | 2 | Each overlap pass republishes the caller's direct page here before comparing the candidate address. | `02:AD4A`, `02:AD4D`, `02:AD8C`, `02:AD8F` |
| Object direct page | +$13 | 1 | Per-record countdown. Both attachment and detonation read the preceding update's marker before advancing. | `08:C6C7`, `08:C677`, `02:ACBB`, `02:AD24` |
| Object direct page | +$14 | 2 | Timeline pointer in bank $2F, resolved from group and script relative word. | `08:C6A9`, `08:C6C1`, `08:C681`, `08:C68A` |
| Player direct page | +$33 | 1 | Even selection. Seven after the shift selects the Magnet Mine column. | `08:B904`, `08:B906` |
| Player direct page | +$35 | 1 | Active shot count. The physical allocator separately scans nine headers. | `08:B6EA`, `08:B735` |
| Low RAM | $0004 | 2 | Actor row offset of zero or eleven. The selector calculation consumes its low byte. | `08:B8C9`, `08:B8FF`, `08:B908` |
| Player direct page | +$67 | 1 | Maximum active count. Selection $0E has a count limit of one, independent of free physical weapon records. | `08:BF84`, `08:B6EC` |
| Player direct page | +$59 | 1 | Queued request. Value 4 selects the charged row, so it bypasses this controller. | `08:B837`, `08:B8CC`, `08:B8D1` |
| Low RAM | $1F1E | 1 | Read as an admission gate, then set to the accepted actor plus one before normal activation. | `08:B6F0`, `08:B71D`, `08:B75E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F927` | `9A F9` | `80` | `80:F99A` | `80:D104` | Word at $F90D plus twice ID $0D. |
| `80:F99B` | `08 AC 02` | encoded | `02:AC08` | `80:F99A` | Full 24-bit weapon entry. |
| `02:AC0D` | `19 AC` | `02` | `02:AC19` | `02:AC0A` | Offset $00. Initialize. |
| `02:AC0F` | `5E AC` | `02` | `02:AC5E` | `02:AC0A` | Offset $02. Active. |
| `02:AC11` | `DC AC` | `02` | `02:ACDC` | `02:AC0A` | Offset $04. Shared transition. |
| `02:AC13` | `DC AC` | `02` | `02:ACDC` | `02:AC0A` | Offset $06. Shared transition. |
| `02:AC15` | `DC AC` | `02` | `02:ACDC` | `02:AC0A` | Offset $08. Shared transition. |
| `02:AC17` | `36 AD` | `02` | `02:AD36` | `02:AC0A` | Offset $0A. Release. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Regular dispatch saves old coordinates. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Restricted dispatch bypasses that save. |
| `02:AC70` | `74 AC` | `02` | `02:AC74` | `02:AC69` | Offset $00. Flight. |
| `02:AC72` | `9F AC` | `02` | `02:AC9F` | `02:AC69` | Offset $02. Attachment. |
| `02:ACA4` | `AA AC` | `02` | `02:ACAA` | `02:ACA1` | Offset $00. Start attaching. |
| `02:ACA6` | `BB AC` | `02` | `02:ACBB` | `02:ACA1` | Offset $02. Wait for marker. |
| `02:ACA8` | `D3 AC` | `02` | `02:ACD3` | `02:ACA1` | Offset $04. Armed countdown. |
| `02:ACF8` | `FC AC` | `02` | `02:ACFC` | `02:ACE6` | Offset $00. Detonation entry. |
| `02:ACFA` | `24 AD` | `02` | `02:AD24` | `02:ACE6` | Offset $02. Terminal check. |
| `02:AC36` | `2B 89 01` | encoded | `01:892B` | `02:AC35` | Common launch offset routine. |
| `02:AC82` | `C4 E6 08` | encoded | `08:E6C4` | `02:AC81` | Steering routine. |
| `02:AC86` | `AF D9 00` | encoded | `00:D9AF` | `02:AC85` | Fixed-point movement. |
| `02:AC8A` | `86 AD` | `02` | `02:AD86` | `02:AC89` | First overlap probe. |
| `02:AD2F` | `44 AD` | `02` | `02:AD44` | `02:AD2E` | Full terminal overlap scan. |
| `02:AD41` | `67 DB 00` | encoded | `00:DB67` | `02:AD40` | Weapon slot cleanup. |
| `02:AD5A` | `65 D8 08` | encoded | `08:D865` | `02:AD59` | Terminal geometry test. |
| `02:AD9C` | `65 D8 08` | encoded | `08:D865` | `02:AD9B` | Flight geometry test. |
| `02:AC4A` | `A6 B7` | `06` | `06:B7A6` | `02:AC49` | Initial contact geometry in the ordinary data bank. |
| `02:AD0B` | `B0 B7` | `06` | `06:B7B0` | `02:AD0A` | Detonation geometry. |
| `01:892E` | `F6 B5` | `06` | `06:B5F6` | `01:892D` | Horizontal launch offset column. |
| `01:893A` | `F7 B5` | `06` | `06:B5F7` | `01:8939` | Vertical launch offset column. |
| `2F:A02D` | `AC BA 2F` | encoded | `2F:BAAC` | `08:C6A5` | Group $0F directory entry. Script 2 uses the relative word at $2F:BAB0. |
| `2F:A018` | `5A A9 2F` | encoded | `2F:A95A` | `08:C6A5` | Group 8 directory entry. Script 5 uses the relative word at $2F:A964. |
| `02:ACB7` | `90 C6 08` | encoded | `08:C690` | `02:ACB6` | Start attachment. |
| `02:AD20` | `90 C6 08` | encoded | `08:C690` | `02:AD1F` | Start detonation. |
| `08:B90D` | `61 AF` | `06` | `06:AF61` | `08:B90C` | Two eleven-byte actor rows. Column 7 maps ordinary $0E to $0D. |
| `08:B88D` | `28 AF` | `06` | `06:AF28` | `08:B88C` | Base energy words indexed by the even selection. |
| `08:BF82` | `56 AF` | `06` | `06:AF56` | `08:BF81` | Eleven per-selection limits. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | First-free physical weapon record. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Actor selector and energy admission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary weapon traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start direct page at $10D8.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30          ; Set both widths to eight before testing occupancy.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; Run occupied weapon slots.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318        ; Exclusive upper limit $1318 allows nine slots of $40 bytes.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Skip full dispatch for a positive occupied slot.
80:D0D0   8   8   JSR $D0FA         ; A negative header calls inside the shared dispatcher.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Presentation fallback and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD
80:D0D9   8   8   JSL $00D859       ; Call presentation only when the flag permits it.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Weapon dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05           ; Save previous integral X and Y.
80:D0F4  16   8   STA $22
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24
80:D0FA  16   8   SEP #$20
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E
80:D100   8   8   LDA $0A           ; Doubling ID $0D selects byte displacement $1A.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Program bank $80 supplies the indexed word.
```

### 80:F99A

Long call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F99A   8   8   JSL $02AC08       ; Encoded bank $02 leads to the controller. RTL resumes at RTS.
80:F99E   8   8   RTS
```

### 02:AC08

Weapon lifetime dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:AC08   8   8   LDX $01
02:AC0A   8   8   JMP ($AC0D,X)     ; Six words, including aliases for offsets 4, 6 and 8.
```

### 02:AC19

Initial setup.

```asm
; Source    M   X   Instruction       Interpretation
02:AC19   8   8   LDA #$02
02:AC1B   8   8   STA $01           ; Enter lifetime 2.
02:AC1D   8   8   STA $2F
02:AC1F   8   8   STZ $18
02:AC21   8   8   STZ $30
02:AC23   8   8   STZ $3A           ; Clear the separate detonation substate and count-release flag.
02:AC25   8   8   STZ $38
02:AC27   8   8   STZ $12
02:AC29   8   8   INC $1F45         ; Increment $1F45 once.
02:AC2C   8   8   LDA $09E9
02:AC2F   8   8   AND #$70
02:AC31   8   8   ORA #$06
02:AC33   8   8   STA $11           ; Copy player bits 4 through 6, adding low bits $06.
02:AC35   8   8   JSL $01892B       ; Use the caller-supplied launch offset index.
02:AC39   8   8   REP #$20
02:AC3B  16   8   LDA #$0200
02:AC3E  16   8   BIT $10           ; With word A, BIT at +$10 takes V from bit 6 of +$11.
02:AC40  16   8   BVS $02:AC45
02:AC42  16   8   LDA #$FE00
02:AC45  16   8   STA $1A           ; Horizontal velocity is +$0200 when set or -$0200 when clear.
02:AC47  16   8   STZ $1C
02:AC49  16   8   LDA #$B7A6
02:AC4C  16   8   STA $20           ; Start with contact descriptor $B7A6.
02:AC4E  16   8   SEP #$20
02:AC50   8   8   LDA #$0F
02:AC52   8   8   STA $16
02:AC54   8   8   LDA #$01
02:AC56   8   8   JSL $08C690       ; Request group $0F script 1 before the presentation tail. There is no movement on this update.
02:AC5A   8   8   JML $00D859
```

### 02:AC5E

Prior presentation gate.

```asm
; Source    M   X   Instruction       Interpretation
02:AC5E   8   8   LDA $0E
02:AC60   8   8   BNE $02:AC67      ; Nonzero proceeds to the active action.
02:AC62   8   8   LDA #$0A
02:AC64   8   8   STA $01           ; Zero queues lifetime $0A without running the terminal action.
02:AC66   8   8   RTL
```

### 02:AC67

Active subdispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:AC67   8   8   LDX $02
02:AC69   8   8   JSR ($AC70,X)     ; Even +$02 indexes flight or attachment. Both return to the common presentation call.
02:AC6C   8   8   JML $00D859
```

### 02:AC74

Flight update.

```asm
; Source    M   X   Instruction       Interpretation
02:AC74   8   8   LDA $09CC
02:AC77   8   8   AND #$0F          ; Global phase zero modulo sixteen issues command $52.
02:AC79   8   8   BNE $02:AC81
02:AC7B   8   8   LDA #$52
02:AC7D   8   8   JSL $00851E
02:AC81   8   8   JSL $08E6C4       ; Adjust vertical speed before movement.
02:AC85   8   8   JSL $00D9AF       ; Integrate the new speed.
02:AC89   8   8   JSR $AD86         ; Probe the other weapon slots first.
02:AC8C   8   8   BNE $02:AC96      ; A positive probe skips terrain processing.
02:AC8E   8   8   JSL $08CD5E
02:AC92   8   8   LDA $2B
02:AC94   8   8   BEQ $02:AC9A      ; Any nonzero terrain result in +$2B also enters attachment.
02:AC96   8   8   LDA #$02
02:AC98   8   8   STA $02           ; Set action 2 for the following dispatch.
02:AC9A   8   8   JSL $08C673       ; Advance the flight script even on the transition.
02:AC9E   8   8   RTS
```

### 02:AC9F

Attachment phases.

```asm
; Source    M   X   Instruction       Interpretation
02:AC9F   8   8   LDX $03
02:ACA1   8   8   JMP ($ACA4,X)     ; Use +$03 as an even byte displacement.
```

### 02:ACAA

Begin attachment.

```asm
; Source    M   X   Instruction       Interpretation
02:ACAA   8   8   LDA #$02
02:ACAC   8   8   STA $03           ; Set substate 2.
02:ACAE   8   8   LDA #$53
02:ACB0   8   8   JSL $00851E
02:ACB4   8   8   LDA #$02
02:ACB6   8   8   JSL $08C690       ; Start script 2 and return without advancing.
02:ACBA   8   8   RTS
```

### 02:ACBB

Read the current marker before advancing.

```asm
; Source    M   X   Instruction       Interpretation
02:ACBB   8   8   LDA $0F
02:ACBD   8   8   BPL $02:ACCE      ; The terminal bit first appears after ten advances. This test sees it one dispatch later.
02:ACBF   8   8   LDA #$04
02:ACC1   8   8   STA $03           ; Enter substate 4.
02:ACC3   8   8   LDA #$3C
02:ACC5   8   8   STA $37           ; Load 60 for subsequent calls.
02:ACC7   8   8   DEC $0A0D         ; Release one count before terminal cleanup.
02:ACCA   8   8   LDA #$40
02:ACCC   8   8   TSB $38           ; Latch bit 6 so cleanup leaves that count alone.
02:ACCE   8   8   JSL $08C673       ; Advance even after seeing the marker.
02:ACD2   8   8   RTS
```

### 02:ACD3

Armed delay.

```asm
; Source    M   X   Instruction       Interpretation
02:ACD3   8   8   DEC $37           ; Predecrement once per retained attachment update.
02:ACD5   8   8   BNE $02:ACDB
02:ACD7   8   8   LDA #$08
02:ACD9   8   8   STA $01           ; On zero choose lifetime 8. The detonation action starts on its next scheduled call.
02:ACDB   8   8   RTS
```

### 02:ACDC

Common detonation wrapper.

```asm
; Source    M   X   Instruction       Interpretation
02:ACDC   8   8   LDA #$08
02:ACDE   8   8   STA $01           ; Normalize lifetime to 8.
02:ACE0   8   8   LDA $3A
02:ACE2   8   8   STA $02           ; Replace +$02 with the saved terminal action.
02:ACE4   8   8   LDX $02
02:ACE6   8   8   JSR ($ACF8,X)     ; Two indexed calls select initialization and animation.
02:ACE9   8   8   LDA $02
02:ACEB   8   8   STA $3A           ; Save the new action back to +$3A.
02:ACED   8   8   LDA $09CC
02:ACF0   8   8   AND #$01
02:ACF2   8   8   STA $30           ; Overwrite +$30 with global frame parity, even after a terminal action wrote $0A there.
02:ACF4   8   8   JML $00D859
```

### 02:ACFC

Initialize detonation.

```asm
; Source    M   X   Instruction       Interpretation
02:ACFC   8   8   LDA #$02
02:ACFE   8   8   STA $02           ; Select the second terminal action.
02:AD00   8   8   LDA #$23
02:AD02   8   8   JSL $00851E
02:AD06   8   8   STZ $30
02:AD08   8   8   REP #$20
02:AD0A  16   8   LDA #$B7B0
02:AD0D  16   8   STA $20           ; Change the contact pointer to $B7B0.
02:AD0F  16   8   SEP #$20
02:AD11   8   8   LDA $11
02:AD13   8   8   AND #$F0
02:AD15   8   8   ORA #$04
02:AD17   8   8   STA $11           ; Retain the high nibble of the flags.
02:AD19   8   8   LDA #$08
02:AD1B   8   8   STA $16
02:AD1D   8   8   LDA #$05
02:AD1F   8   8   JSL $08C690       ; Select group 8 script 5.
02:AD23   8   8   RTS
```

### 02:AD24

Terminal action.

```asm
; Source    M   X   Instruction       Interpretation
02:AD24   8   8   LDA $0F
02:AD26   8   8   BPL $02:AD31      ; Group 8 script 5 reaches the marker after twenty-two advances. This test sees it on the next action call.
02:AD28   8   8   LDA #$0A
02:AD2A   8   8   STA $01           ; Select slot release for the following dispatch.
02:AD2C   8   8   STA $30
02:AD2E   8   8   JSR $AD44         ; Only the terminal marker invokes the full overlap pass.
02:AD31   8   8   JSL $08C673       ; Always advance afterward.
02:AD35   8   8   RTS
```

### 02:AD36

Count-aware cleanup.

```asm
; Source    M   X   Instruction       Interpretation
02:AD36   8   8   DEC $1F45         ; Decrement $1F45 on release.
02:AD39   8   8   BIT $38
02:AD3B   8   8   BVS $02:AD40      ; Bit 6 skips the second $0A0D decrement if attachment already released it.
02:AD3D   8   8   DEC $0A0D
02:AD40   8   8   JML $00DB67       ; Clear the slot header through the weapon cleanup service.
```

### 02:AD44

Full overlap pass.

```asm
; Source    M   X   Instruction       Interpretation
02:AD44   8   8   REP #$30
02:AD46  16  16   LDX #$10D8        ; Start at $10D8 with word X.
02:AD49  16  16   TDC
02:AD4A  16  16   STA $0000
02:AD4D  16  16   CPX $0000
02:AD50  16  16   BEQ $02:AD77      ; Skip this slot.
02:AD52  16  16   SEP #$20
02:AD54   8  16   LDA $0000,X
02:AD57   8  16   BEQ $02:AD77      ; Skip empty headers.
02:AD59   8  16   JSL $08D865       ; The geometry helper returns carry on overlap.
02:AD5D   8  16   BCC $02:AD77
02:AD5F   8  16   LDA $0001,X
02:AD62   8  16   BEQ $02:AD77      ; Skip other slots still in state 0.
02:AD64   8  16   CMP #$08
02:AD66   8  16   BEQ $02:AD77      ; Skip lifetime 8.
02:AD68   8  16   CMP #$0A
02:AD6A   8  16   BEQ $02:AD77      ; Skip lifetime $0A.
02:AD6C   8  16   LDA #$08
02:AD6E   8  16   STA $0001,X       ; Write lifetime 8 to every eligible slot without an ID comparison. The target controller determines what lifetime 8 means there.
02:AD71   8  16   STZ $0002,X       ; Clear its action and substate bytes. Its +$3A and +$38 survive this write.
02:AD74   8  16   STZ $0003,X
02:AD77   8  16   REP #$21
02:AD79  16  16   TXA
02:AD7A  16  16   ADC #$0040
02:AD7D  16  16   TAX
02:AD7E  16  16   CMP #$1318
02:AD81  16  16   BCC $02:AD49      ; Continue through all nine slots.
02:AD83  16  16   SEP #$32
02:AD85   8   8   RTS
```

### 02:AD86

Flight probe.

```asm
; Source    M   X   Instruction       Interpretation
02:AD86   8   8   REP #$30
02:AD88  16  16   LDX #$10D8
02:AD8B  16  16   TDC
02:AD8C  16  16   STA $0000
02:AD8F  16  16   CPX $0000
02:AD92  16  16   BEQ $02:ADA6      ; Skip the caller.
02:AD94  16  16   SEP #$20
02:AD96   8  16   LDA $0000,X
02:AD99   8  16   BEQ $02:ADA6      ; Skip empty headers.
02:AD9B   8  16   JSL $08D865       ; Request geometry without an ID or lifetime filter.
02:AD9F   8  16   BCC $02:ADA6
02:ADA1   8  16   SEP #$30
02:ADA3   8   8   LDA #$01          ; On the first overlap return 1 with byte indexes and Z clear.
02:ADA5   8   8   RTS
```

### 02:ADA6

Probe continuation.

```asm
; Source    M   X   Instruction       Interpretation
02:ADA6   8  16   REP #$21          ; REP normalizes A to word and clears carry, also accepting the word-A self branch.
02:ADA8  16  16   TXA
02:ADA9  16  16   ADC #$0040
02:ADAC  16  16   TAX
02:ADAD  16  16   CMP #$1318        ; Stop at exclusive $1318.
02:ADB0  16  16   BCC $02:AD8B
02:ADB2  16  16   SEP #$32          ; Return Z set after the last miss, without requiring a zero accumulator value.
02:ADB4   8   8   RTS
```

### 08:E6C4

Two ordered direction tests.

```asm
; Source    M   X   Instruction       Interpretation
08:E6C4   8   8   LDA $0A0F
08:E6C7   8   8   BIT #$08          ; Bit 3 adds $0080 toward a limit of $0400.
08:E6C9   8   8   BEQ $08:E6DE
08:E6CB   8   8   REP #$21
08:E6CD  16   8   LDA $1C
08:E6CF  16   8   ADC #$0080
08:E6D2  16   8   CMP #$0400
08:E6D5  16   8   BMI $08:E6DA
08:E6D7  16   8   LDA #$0400
08:E6DA  16   8   STA $1C
08:E6DC  16   8   SEP #$20
08:E6DE   8   8   LDA $0A0F
08:E6E1   8   8   BIT #$04          ; Bit 2 independently subtracts $0080 toward $FC00.
08:E6E3   8   8   BEQ $08:E6F8
08:E6E5   8   8   REP #$21
08:E6E7  16   8   LDA $1C
08:E6E9  16   8   ADC #$FF80
08:E6EC  16   8   CMP #$FC00
08:E6EF  16   8   BPL $08:E6F4
08:E6F1  16   8   LDA #$FC00
08:E6F4  16   8   STA $1C           ; Both inputs at +$0400 yield +$0380 after the two clamps. With neither set, speed persists.
08:E6F6  16   8   SEP #$20
08:E6F8   8   8   RTL
```

### 01:892B

Offset relative to player.

```asm
; Source    M   X   Instruction       Interpretation
01:892B   8   8   LDX $3C           ; Read a byte index from +$3C.
01:892D   8   8   LDA $B5F6,X       ; Horizontal magnitude is unsigned.
01:8930   8   8   STA $0000
01:8933   8   8   STZ $0001
01:8936   8   8   STZ $0003
01:8939   8   8   LDA $B5F7,X
01:893C   8   8   STA $0002
01:893F   8   8   BPL $01:8944
01:8941   8   8   DEC $0003         ; Sign-extend the vertical byte.
01:8944   8   8   REP #$20
01:8946  16   8   LDA $0000
01:8949  16   8   BIT $10           ; Direction affects X only.
01:894B  16   8   BVS $01:8951
01:894D  16   8   EOR #$FFFF
01:8950  16   8   INC A
01:8951  16   8   CLC
01:8952  16   8   ADC $09DD         ; Add to player X.
01:8955  16   8   STA $05
01:8957  16   8   LDA $09E0
01:895A  16   8   CLC
01:895B  16   8   ADC $0002         ; Add the signed vertical displacement to player Y.
01:895E  16   8   STA $08
01:8960  16   8   SEP #$20
01:8962   8   8   RTL
```

### 00:DB67

Generic release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear four words beginning at +$00, +$02, +$0E and +$2C.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:D865

First geometry guard.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; A zero caller descriptor returns carry clear.
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC
08:D86C   8  16   RTL
```

### 08:D86D

Second geometry guard.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; A zero candidate descriptor likewise returns carry clear.
08:D870   8  16   BNE $08:D875
08:D872   8  16   PLY
08:D873   8  16   CLC
08:D874   8  16   RTL
```

### 08:C690

Resolve the two timing programs.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16           ; Multiply the group index by three.
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Read a directory word, followed by its bank byte at $08:C6AD.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Use a relative word at twice the script index. Group $0F script 2 starts at $2F:BAD6. Group 8 script 5 starts at $2F:A982.
08:C6BF  16  16   ADC $14
08:C6C1  16  16   STA $14
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Publish the record's flags before returning.
```

### 08:C673

Animation timing for the state transitions.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Predecrement the record timer.
08:C679   8   8   BNE $08:C6D8
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Move by three bytes only at zero. Group $0F script 2 has five two-update intervals before its marker. Group 8 script 5 has nine intervals totaling 22 updates.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; The terminal case redirects by a relative word after the timer expires.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)
08:C68E  16   8   BRA $08:C6C1
```

### 00:DB02

Physical weapon slot search.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8
00:DB07  16  16   LDA $0000,X       ; Test a word spanning occupancy and lifetime.
00:DB0A  16  16   BEQ $00:DAFF      ; A free slot reaches the shared success exit.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; The ninth miss leaves X at $1318.
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01
00:DB1B   8  16   RTL
```

### 00:DAFF

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force Z set with A narrow and preserve the candidate index in word X.
00:DB01   8  16   RTL
```

### 08:B837

Second admission gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E          ; Selection $0E bypasses the secondary occupancy restriction here. The earlier active-count limit still applies.
08:B849   8  16   BEQ $08:B856
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856
08:B853   8  16   LDA #$00
08:B855   8  16   RTS
```

### 08:B88A

Base resource check.

```asm
; Source    M   X   Instruction       Interpretation
08:B88A  16  16   LDX $33
08:B88C  16  16   LDA $AF28,X       ; Selection $0E addresses $06:AF36. Its base cost is $0100 before equipment discounts.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0
08:B89D  16  16   LSR $0002
08:B8A0  16  16   LDA $1FB8,X
08:B8A3  16  16   BIT #$3F00
08:B8A6  16  16   BEQ $08:B8B8      ; Reject when the whole energy field is zero.
08:B8A8  16  16   AND #$3FFF
08:B8AB  16  16   CPX #$0012
08:B8AE  16  16   BNE $08:B8BA
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D
```

### 08:B902

Ordinary and charged actor resolution.

```asm
; Source    M   X   Instruction       Interpretation
08:B902  16  16   SEP #$20
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Divide the even selection by two.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Add zero for ordinary or eleven for charged.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; The ordinary index 7 resolves to $0D and the charged index 18 resolves to $16.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; The selected mine takes the ordinary store branch.
08:B915   8  16   TSB $87
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D
```

### 08:B923

Commit selected actor.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Y is the candidate weapon address. Store the actor byte at +$0A.
08:B926   8  16   STZ $0012,X
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Restore the slot in X before returning.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS
```

### 08:D7AC

Comparison with receiver-side filtering.

```asm
; Source    M   X   Instruction       Interpretation
08:D7AC   8  16   LDX #$10D8
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X       ; The ordinary receiver scan checks candidate +$30. The two local mine scans bypass that check.
08:D7B9   8  16   BNE $08:D7C4
08:D7BB   8  16   JSL $08D865
08:D7BF   8  16   BCC $08:D7C4
```

### 08:BF7D

Load the per-selection limit.

```asm
; Source    M   X   Instruction       Interpretation
08:BF7D   8   8   LDA $33
08:BF7F   8   8   LSR A
08:BF80   8   8   TAX
08:BF81   8   8   LDA $AF56,X       ; Ordinary selection $0E indexes $06:AF5D, value 1.
08:BF84   8   8   STA $67
```

### 08:B6EA

First admission test.

```asm
; Source    M   X   Instruction       Interpretation
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67           ; Compare the active count against the selected limit before scanning physical slots.
08:B6EE   8   8   BCS $08:B6E2
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; The outstanding request byte is also checked.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711
08:B70D   8   8   LDA $7D
08:B70F   8   8   BNE $08:B6E2
08:B711   8   8   JSL $00DB02       ; The allocator returns byte A and word X.
```

### 08:B715

Admission and activation.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; Failure skips the descriptor and debit.
08:B717   8  16   JSR $B837         ; Ask the selection routine for an actor.
08:B71A   8  16   BEQ $08:B795
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Store the actor plus one.
08:B720   8  16   JSR $C4E9
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; A separate gate can bypass activation.
08:B735   8  16   INC $35           ; Count the newly admitted shot.
08:B737   8  16   INC $0000,X       ; Set the low header byte on the previously free record.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
```

### 08:B746

Store the firing pose.

```asm
; Source    M   X   Instruction       Interpretation
08:B746   8  16   LDY #$0000
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Selection $0E keeps parameter 0.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y       ; Actor plus one indexes another gate before the pose write.
08:B767   8  16   BEQ $08:B795
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50
08:B76D   8  16   STZ $6F
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001
08:B774   8  16   PHX
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A
08:B780   8  16   PLX
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A             ; Double the derived pose to select a two-byte record.
08:B78A   8  16   STA $003C,X       ; Cache this byte for the subsequent launch helper.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
08:B795   8  16   SEP #$10          ; Restore byte indexes on both ordinary completion and failure.
08:B797   8   8   STZ $59
08:B799   8   8   RTS
```

### 08:B856

Prepare candidate for the actor lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Move the slot to Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X
08:B86A   8  16   STA $000A,Y       ; This is a provisional actor before the energy check.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; A nonzero weapon selection takes the resource path.
08:B885   8  16   JMP $B926
```

### 08:B8BA

Prepare the row offset after base debit.

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002
08:B8BE  16  16   BPL $08:B8C3
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X
08:B8C9  16  16   STZ $0004         ; Start on the ordinary actor row.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only request 4 takes the surcharge and charged-row path.
```

### 08:B8FC

Charged row offset.

```asm
; Source    M   X   Instruction       Interpretation
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; Write eleven to scratch for a charged shot.
```

### 08:BEE5

Independent player gate.

```asm
; Source    M   X   Instruction       Interpretation
08:BEE5   8   8   LDA $1F45
08:BEE8   8   8   BNE $08:BECB      ; This test can still branch after the mine releases the active-shot count.
```

## Sources

- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/x2-crystal-hunter/README.md`
- `EnemyExtractor/PlayerWeaponExtractor.CrystalHunter.cs`

## Open questions

- Static ROM and code review only. No live shot count, controller input stream or timing trace was measured.
- The timeline assumes uninterrupted normal dispatch, a live presentation flag during lifetime 2, and no intervening receiver or peer writes. The full scan can redirect an earlier slot for the next pass or a later slot during the same pass. The actual mix of simultaneously live weapon IDs remains unverified.
- Identification follows the local weapon inventory and the ordinary and charged actor table. The charged actor is outside this trace. The same numeric ID in another pool does not imply a mine.
