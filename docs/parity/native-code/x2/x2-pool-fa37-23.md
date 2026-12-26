# X2 — Morph Moth scatter $23, pre-move dust, collision and the two camera windows

X2 USA 637079014421563283cded6aeaa0604597b2e33c. $FA37 is the hostile projectile pool with no direct placement family. Adult $4B requests projectile $23 after updating its dive action. The ordinary projectile scan precedes the body scan, so a new request misses that scan. Small effect $10 with preset $23 is a separate allocation during projectile movement, before the later small-slot pass. The wider camera test runs before movement. Contact runs after movement but before the narrower submission check, so it sees the previous visibility marker with bit 7 removed. A slot whose marker starts at zero cannot hit on its first movement visit. The seven relevant XSharp and HunterBaseStudio mmx2-morph-moth.json span hashes matched the supplied image, including the bank $00 mirrors for the $80 word and bridge.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile direct page | +$00 | 1 | Active header byte in an eight-slot pool of 64-byte records. The allocator tests the full first word. | `29:8DEF`, `00:DB21`, `80:D162`, `80:D188`, `00:DB69` |
| Projectile direct page | +$01 | 1 | Phase byte offset zero initializes and two runs the live logic. No separate dying state in this handler. | `29:8DFA`, `29:C8B0`, `29:C8F7` |
| Projectile direct page | +$02 | 2 | Nested bytes initialized to $02 and $00. They are not the selector at $29:C8B0. | `29:8DFF`, `29:C8F9`, `29:C8FB` |
| Projectile direct page | +$04 | 3 | X in 16.8 format. Only integer bytes +$05 and +$06 are replaced at spawn. No drift. | `29:8E04`, `29:C93A`, `00:D9B2`, `00:D9C3` |
| Projectile direct page | +$07 | 3 | Y in 16.8 format. Copy integer body Y, retain destination fraction. Each active visit adds two pixels. | `29:8E09`, `29:C93F`, `00:D9C8`, `00:D9DF` |
| Projectile direct page | +$0A | 1 | Hostile selector $23 in $FA37. The same byte indexes the equipment meter table after doubling. | `29:8DF4`, `80:D1BA`, `08:D99E` |
| Projectile direct page | +$0B | 1 | Hostile parameter explicitly zero, independent of the dust preset. | `29:8DF7` |
| Projectile direct page | +$0E | 1 | Eligibility and submission marker. $81 becomes 1 on dispatch, still nonzero for contact. A zero suppresses both victims. | `80:D1B8`, `08:D758`, `00:D87B`, `00:D882`, `00:DB6D` |
| Projectile direct page | +$11 | 1 | Flags copied from indexed WRAM, inherited under mask $F1 by dust. | `29:C8C3`, `29:C926`, `29:C92A` |
| Projectile direct page | +$12 | 1 | Queue byte offset four. | `29:C8C9`, `00:D886` |
| Projectile direct page | +$16 | 1 | Script group $69, selector 0. The main action has no ordinary clock advance. | `29:C8EB`, `29:C8EF` |
| Projectile direct page | +$18 | 1 | Value loaded from $7F:8273. | `29:C8BD` |
| Projectile direct page | +$1A | 2 | Horizontal Q8 velocity zero. | `29:C8E0`, `00:D9B4` |
| Projectile direct page | +$1C | 2 | Signed upward Q8 velocity $FE00 equals minus two pixels per movement tick. | `29:C8E5`, `00:D9CA` |
| Projectile direct page | +$20 | 2 | Short descriptor address $E16D in DB $06. | `29:C8DE`, `08:D866`, `08:D89E` |
| Projectile direct page | +$22 | 2 | Previous X integer saved only in the normal pass. | `80:D1AE` |
| Projectile direct page | +$24 | 2 | Previous Y integer saved only in the normal pass. | `80:D1B2` |
| Projectile direct page | +$26 | 1 | Unadjusted contact value 2. Player contact can reduce it to 1. | `29:C8D1`, `08:D963`, `08:DA5B`, `08:DA84` |
| Projectile direct page | +$27 | 1 | Health byte $FF passes the nonzero gate. | `29:C8D5`, `08:D754` |
| Projectile direct page | +$28 | 1 | Receiver index 3. No normal outgoing weapon scan in this actor. | `29:C8CD` |
| Projectile direct page | +$2C | 2 | Extended retirement clears this extra word. | `00:DB6F` |
| Projectile direct page | +$30 | 1 | Initialized $FF. Distinct from the marker and unused by the local player check. | `29:C8D7` |
| Projectile direct page | +$37 | 1 | Backup of the initial +$11 value. | `29:C8C5` |
| Projectile direct page | +$3A | 1 | Local trail timer starting at zero, incremented modulo 256 only inside the lifetime rectangle. Low nibble zero attempts an allocation. | `29:C8F3`, `29:C908`, `29:C90B`, `29:C90D` |
| Dust direct page | +$01 | 1 | First call consumes the preset and increments this byte. | `29:C92D`, `03:EAC3`, `03:EAC7` |
| Dust direct page | +$02 | 1 | Service displacement $10 into the local table. | `29:C932`, `03:EB03` |
| Dust direct page | +$03 | 1 | Cleared on creation. | `29:C935` |
| Dust direct page | +$05 | 2 | Integer X copied before projectile integration, retaining the dust fraction. | `29:C93C` |
| Dust direct page | +$08 | 2 | Integer Y copied before projectile integration. | `29:C941` |
| Dust direct page | +$0A | 1 | Small-slot ID $10, independent of service and projectile. | `29:C91E`, `80:D018` |
| Dust direct page | +$0B | 1 | One-use preset $23 indexing four-byte descriptors. | `29:C923`, `03:EAC9`, `03:EACB` |
| Dust direct page | +$0F | 1 | High bit immediately ends the next visit. | `03:EBC3`, `08:C6CD` |
| Dust direct page | +$13 | 1 | Delay byte decremented on live ticks only. | `08:C677`, `08:C6C7` |
| Dust direct page | +$14 | 2 | Record address updated under temporary bank $2F. | `08:C681`, `08:C6C1` |
| Dust direct page | +$1A | 2 | Zero horizontal speed. | `29:C94A` |
| Dust direct page | +$1C | 2 | Signed Q8 upward velocity $FF00 moves down one pixel per call. | `29:C947` |
| WRAM | $09CC | 1 | Global cadence sampled after adult AI. Distinct from the shot counter. | `29:8A16`, `29:8A19` |
| WRAM | $1F26 | 1 | Hostile pool pass selector rechecked between records. | `80:CECA`, `80:D169`, `80:D197` |
| WRAM | $1F29 | 1 | Small-slot pass selector. | `80:CF2F` |
| WRAM | $1E5D | 2 | Horizontal camera origin for both rectangles. | `00:D818`, `00:D85E` |
| WRAM | $1E60 | 2 | Vertical camera origin for both rectangles. | `00:D827`, `00:D86D` |
| WRAM | $00EB | 1 | Queue count for offset four, maximum 32 accepted entries. | `00:D8DA`, `00:D8EB` |
| WRAM | $07C0 | 64 | Array of 32 direct-page words for the queue. | `00:D8E6` |
| WRAM | $1F1D | 1 | Nonzero blocks both contact paths. | `08:D75C` |
| WRAM | $0A62 | 1 | Nonzero redirects contact to the alternate slot. Player contact increments it. | `08:D761`, `08:D96C` |
| WRAM | $0A60 | 1 | Also redirects the contact check. | `08:D766` |
| WRAM | $0CC8 | 1 | Alternate victim must be active. | `08:D777`, `08:D781` |
| WRAM | $0CF8 | 1 | Alternate contact lock. | `08:D77C`, `08:DA2C`, `08:DA76` |
| WRAM | $1FD0 | 1 | Equipment mask $04 enables contact adjustment. | `08:D981`, `08:D984` |
| WRAM | $1FCA | 2 | Masked equipment meter, capped at $1C00 in the reviewed branch. | `08:D990`, `08:D9A5`, `08:D9C7` |
| WRAM | $09FF | 1 | Player HP in low seven bits, high marker set following contact. | `08:D9E0`, `08:D9E9`, `08:D9FF` |
| ROM under DB $06 | $E16D | 10 | Centered contact record with horizontal and vertical half-extents 5. The adjacent five-byte record is separate. | `29:C8DB`, `08:D8A5`, `08:D8B0`, `08:D8D7`, `08:D925` |
| ROM under DB $06 | $E87B | 4 | Preset $23 at $E7EF plus $8C. Lookup index $73, group $69, script 1 and queue offset 4. | `03:EAD0`, `03:EAF2`, `03:EAF7`, `03:EAFC` |
| ROM under DB $06 | $B12C | 2 | Meter increment $0080 at $B0E6 plus twice $23. | `08:D9A3`, `08:D9AC` |
| ROM under temporary DB $2F | $F2A5 | 4 | Relative script offsets 4 and 9. Selector one reaches the terminal marker after three delays of four ticks. | `08:C6BD`, `08:C6BF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC24` | `D1 FD` | `80` | `80:FDD1` | `80:D225` | Adult actor $4B word. |
| `29:8827` | `F8 88` | `29` | `29:88F8` | `29:8822` | Adult combat offset two in $8825. |
| `29:8958` | `11 8A` | `29` | `29:8A11` | `29:8905` | Scatter action offset two in $8956. |
| `29:8A21` | `2B 8A` | `29` | `29:8A2B` | `29:8A13` | Scatter substate byte index $00 in program bank. |
| `29:8A23` | `61 8A` | `29` | `29:8A61` | `29:8A13` | Scatter substate byte index $02 in program bank. |
| `29:8A25` | `7D 8A` | `29` | `29:8A7D` | `29:8A13` | Scatter substate byte index $04 in program bank. |
| `29:8A27` | `90 8A` | `29` | `29:8A90` | `29:8A13` | Scatter substate byte index $06 in program bank. |
| `29:8A29` | `ED 8A` | `29` | `29:8AED` | `29:8A13` | Scatter substate byte index $08 in program bank. |
| `29:C8B5` | `B9 C8` | `29` | `29:C8B9` | `29:C8B2` | Scatter phase byte index $00 in program bank. |
| `29:C8B7` | `FE C8` | `29` | `29:C8FE` | `29:C8B2` | Scatter phase byte index $02 in program bank. |
| `29:C8DC` | `6D E1` | `06` | `06:E16D` | `29:C8DB` | Immediate contact pointer copied to +$20. The overlap routine dereferences it under DB $06. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Priority byte 4 selects the third program-bank queue routine. |
| `80:F673` | `2B F7` | `80` | `80:F72B` | `80:D01C` | Small ID $10 in table $F653. |
| `03:EB18` | `C3 EB` | `03` | `03:EBC3` | `03:EB05` | Offset $10 in the $EB08 small-service table. |
| `2F:A13B` | `A5 F2 2F` | encoded | `2F:F2A5` | `08:C6A5` | Group $69 entry reconstructed from separate word and bank reads. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Restricted projectile pass. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Ordinary projectile pass. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Ordinary body pass. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Ordinary small pass. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Restricted small pass. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Weapon-independent hostile dispatch with coordinate saves. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Alternate dispatch without coordinate saves. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Actor dispatch with coordinate saves. |
| `29:8A1E` | `E5 8D` | `29` | `29:8DE5` | `29:8A1D` | Request after substate return. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Player response. |
| `08:D790` | `72 DA` | `08` | `08:DA72` | `08:D78F` | Alternate target with nonzero type. |
| `08:D793` | `28 DA` | `08` | `08:DA28` | `08:D792` | Alternate target with type zero. |
| `08:D9CD` | `15 DA` | `08` | `08:DA15` | `08:D9CC` | Contact adjustment. |
| `80:FA7D` | `47 FB` | `80` | `80:FB47` | `80:D1BE` | Indexed $FA37 dispatch word for local ID $23. |
| `80:FB48` | `B0 C8 29` | encoded | `29:C8B0` | `80:FB47` | Complete 24-bit JSL operand of the bank $80 bridge. |
| `80:CF1B` | `14 C3 08` | encoded | `08:C314` | `80:CF1A` | End of intervening services / JSL operand. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Restricted resubmission and iteration / JSL operand. |
| `80:FDD2` | `20 88 29` | encoded | `29:8820` | `80:FDD1` | Adult trampoline / JSL operand. |
| `29:88F9` | `E5 E2 08` | encoded | `08:E2E5` | `29:88F8` | Combat action selector / JSL operand. |
| `29:8DEA` | `1C DB 00` | encoded | `00:DB1C` | `29:8DE9` | Allocate the projectile / JSL operand. |
| `29:C8F0` | `90 C6 08` | encoded | `08:C690` | `29:C8EF` | Initialize on its own slot visit / JSL operand. |
| `29:C8FF` | `13 D8 00` | encoded | `00:D813` | `29:C8FE` | Retire before moving / JSL operand. |
| `29:C905` | `67 DB 00` | encoded | `00:DB67` | `29:C904` | Retire before moving / JML operand. |
| `29:C914` | `97 DA 00` | encoded | `00:DA97` | `29:C913` | Increment and conditionally allocate dust / JSL operand. |
| `29:C950` | `AF D9 00` | encoded | `00:D9AF` | `29:C94F` | Movement and contact tail / JSL operand. |
| `29:C954` | `52 D7 08` | encoded | `08:D752` | `29:C953` | Movement and contact tail / JSL operand. |
| `29:C958` | `59 D8 00` | encoded | `00:D859` | `29:C957` | Movement and contact tail / JML operand. |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | Restricted small-slot stride / JSL operand. |
| `80:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `80:F72B` | Small effect bridge / JSL operand. |
| `03:EB00` | `90 C6 08` | encoded | `08:C690` | `03:EAFF` | First dust visit / JML operand. |
| `03:EBC8` | `5C DB 00` | encoded | `00:DB5C` | `03:EBC7` | Dust removal / JML operand. |
| `03:EBCC` | `73 C6 08` | encoded | `08:C673` | `03:EBCB` | Dust live order / JSL operand. |
| `03:EBD0` | `AF D9 00` | encoded | `00:D9AF` | `03:EBCF` | Dust live order / JSL operand. |
| `03:EBD4` | `59 D8 00` | encoded | `00:D859` | `03:EBD3` | Dust live order / JML operand. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Contact eligibility / JSL operand. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Alternate victim / JSL operand. |
| `08:D9BE` | `49 85 00` | encoded | `00:8549` | `08:D9BD` | Player contact and equipment / JSL operand. |
| `08:D9DD` | `49 85 00` | encoded | `00:8549` | `08:D9DC` | Apply player damage / JSL operand. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CECA

Projectile pass selection

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26         ; Test $1F26 before the actor pass.
80:CECD   8   8   BEQ $80:CED4      ; Zero selects ordinary processing.
80:CECF   8   8   JSR $D17C         ; Nonzero selects restricted processing.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Ordinary projectile scan then next pool

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Service the eight shots first.
80:CED7   8   8   LDX $1F28         ; A separate pool intervenes before actors.
80:CEDA   8   8   BEQ $80:CEE1
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Actor pass selection

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27         ; $1F27 selects which actor pass runs.
80:CEE7   8   8   BEQ $80:CEEE      ; Zero selects the normal scan including the adult.
80:CEE9   8   8   JSR $D1E3
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Actor scan

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; Process adult after the projectile pool.
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; Skip optional passes when $1F35 is clear.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00
80:CEFB   8   8   JSR $D0C2
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Optional intervening pools

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0
80:CF03   8   8   LDA $1F25         ; Test the alternate mode for the next pass.
80:CF06   8   8   BEQ $80:CF0D
80:CF08   8   8   JSR $D124
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

End of intervening services

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107
80:CF10   8   8   LDA #$80          ; Common path after optional passes.
80:CF12   8   8   STA $1F2E
80:CF15   8   8   LDX $1F2B
80:CF18   8   8   BNE $80:CF1E
80:CF1A   8   8   JSL $08C314
80:CF1E   8   8   STZ $1F2E
80:CF21   8   8   LDX $1F2B
80:CF24   8   8   BNE $80:CF2F      ; Nonzero bypasses three services.
80:CF26   8   8   JSR $DDDC
80:CF29   8   8   JSR $D228
80:CF2C   8   8   JSR $DEDC
80:CF2F   8   8   LDX $1F29         ; $1F29 selects small pass.
80:CF32   8   8   BEQ $80:CF39      ; Ordinary scan can initialize newly emitted dust.
80:CF34   8   8   JSR $D02D         ; Restricted scan skips fresh positive headers.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Ordinary small effects

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; This scan follows projectile and actor service.
```

### 80:D15A

Ordinary projectile pass

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Start at $1318.
80:D15F  16   8   TCD               ; Set D to the current slot.
80:D160  16   8   SEP #$30          ; Byte widths before each actor.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Empty records skip work.
80:D166   8   8   JSR $D1AA         ; Call preparation with M8/X8.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Recheck the pass mode after this record.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Add 64.
80:D174  16   8   CMP #$1518        ; Stop before $1518, giving eight slots.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted projectile pass

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318        ; Same base as the ordinary pass.
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; Reassert M8/X8.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; A positive header including a fresh $01 bypasses logic.
80:D18A   8   8   JSR $D1B4         ; Negative enters $D1B4 directly with byte A, skipping coordinate saves.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Restricted resubmission and iteration

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Require a negative presentation marker to resubmit.
80:D193   8   8   JSL $00D859       ; No motion or contact on this branch.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Return to ordinary stride if mode clears.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518        ; Same end bound.
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Projectile coordinate snapshot and indexed jump

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20          ; Widen A for integer coordinate saves.
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save old X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save old Y.
80:D1B4  16   8   SEP #$20          ; M16/X8 here by fallthrough, M8/X8 from restricted entry. Both leave M8/X8.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear only bit 7. A prior $81 leaves 1.
80:D1BA   8   8   LDA $0A           ; Load and double local ID $23.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Read $80:FA7D at offset $46 into the program-bank table.
```

### 80:D1C1

Body pool distinct from hostile projectiles

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Base $0D18.
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Call for an active actor.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8        ; Stop before $10D8.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Body dispatcher

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Ordinary path narrows A after saving integer words.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Double body ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; ID $4B uses the $FB8E table.
```

### 80:FDD1

Adult trampoline

```asm
; Source    M   X   Instruction       Interpretation
80:FDD1   8   8   JSL $298820       ; Call the adult entry in bank $29.
80:FDD5   8   8   RTS
```

### 29:8820

Adult phase selector

```asm
; Source    M   X   Instruction       Interpretation
29:8820   8   8   LDX $01
29:8822   8   8   JMP ($8825,X)     ; Phase 2 selects combat.
```

### 29:88F8

Combat action selector

```asm
; Source    M   X   Instruction       Interpretation
29:88F8   8   8   JSL $08E2E5
29:88FC   8   8   LDA #$01
29:88FE   8   8   STA $2F
29:8900   8   8   JSR $8D96         ; Process recovery first.
29:8903   8   8   LDX $02           ; Read +$02.
29:8905   8   8   JSR ($8956,X)     ; Action 2 calls the scatter wrapper.
```

### 29:8A11

Request clock in adult context

```asm
; Source    M   X   Instruction       Interpretation
29:8A11   8   8   LDX $03
29:8A13   8   8   JSR ($8A21,X)     ; Invoke one of five cursors before testing the clock.
29:8A16   8   8   LDA $09CC         ; Use global $09CC, not the projectile timer.
29:8A19   8   8   AND #$07
29:8A1B   8   8   BNE $29:8A20      ; Skip when any of the low three bits is set.
29:8A1D   8   8   JSR $8DE5         ; An aligned update still requests a shot if the subroutine just changed action.
29:8A20   8   8   RTS
```

### 29:8AED

Example terminal cursor

```asm
; Source    M   X   Instruction       Interpretation
29:8AED   8   8   LDA $0F
29:8AEF   8   8   BPL $29:8AF5      ; Wait for a negative script marker.
29:8AF1   8   8   STZ $02           ; Reset action and cursor.
29:8AF3   8   8   STZ $03
29:8AF5   8   8   RTS               ; Return to the common tick test even on the transition.
```

### 29:8DE5

Allocate the projectile

```asm
; Source    M   X   Instruction       Interpretation
29:8DE5   8   8   SEP #$20
29:8DE7   8   8   REP #$10          ; Widen X for record addresses.
29:8DE9   8  16   JSL $00DB1C       ; Request one projectile slot.
29:8DED   8  16   BNE $29:8E0C      ; Z clear skips the request with no retry here.
29:8DEF   8  16   INC $0000,X       ; Increment the active byte of a zero header.
29:8DF2   8  16   LDA #$23
29:8DF4   8  16   STA $000A,X       ; Store hostile ID $23.
29:8DF7   8  16   STZ $000B,X       ; Clear the projectile parameter and phase.
29:8DFA   8  16   STZ $0001,X
29:8DFD   8  16   REP #$20
29:8DFF  16  16   STZ $0002,X       ; Clear both nested bytes with one word store.
29:8E02  16  16   LDA $05
29:8E04  16  16   STA $0005,X       ; Copy the two integer coordinates only, with no owner pointer.
29:8E07  16  16   LDA $08
29:8E09  16  16   STA $0008,X
29:8E0C  16  16   SEP #$30          ; Success reaches SEP with M16/X16, failure with M8/X16.
29:8E0E   8   8   RTS
```

### 00:DB1C

Projectile allocator

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318        ; Inspect $1318 first.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Zero header word selects success.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Add $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; X reaches $1518 on failure.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return A=1, Z clear, M8/X16.
00:DB35   8  16   RTL
```

### 00:DAFF

Shared allocation success

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and M8, keeping X16.
00:DB01   8  16   RTL
```

### 29:C8B0

Projectile entry

```asm
; Source    M   X   Instruction       Interpretation
29:C8B0   8   8   LDX $01           ; X receives phase +$01 as a byte displacement.
29:C8B2   8   8   JMP ($C8B5,X)     ; Jump via two bank-$29 words without scaling.
```

### 29:C8B9

Initialize on its own slot visit

```asm
; Source    M   X   Instruction       Interpretation
29:C8B9   8   8   LDA $7F8273
29:C8BD   8   8   STA $18           ; Install lookup value from $7F:8273.
29:C8BF   8   8   LDA $7F8373
29:C8C3   8   8   STA $11
29:C8C5   8   8   STA $37           ; Preserve flags from $7F:8373 in +$11 and +$37.
29:C8C7   8   8   LDA #$04
29:C8C9   8   8   STA $12           ; Queue offset four.
29:C8CB   8   8   LDA #$03
29:C8CD   8   8   STA $28           ; Write receiver row three.
29:C8CF   8   8   LDA #$02
29:C8D1   8   8   STA $26           ; Contact value two.
29:C8D3   8   8   LDA #$FF
29:C8D5   8   8   STA $27
29:C8D7   8   8   STA $30           ; Set +$27 and +$30 to $FF. This handler never calls the weapon scan.
29:C8D9   8   8   REP #$20
29:C8DB  16   8   LDA #$E16D
29:C8DE  16   8   STA $20           ; Save the short shape address under DB $06.
29:C8E0  16   8   STZ $1A           ; No horizontal speed.
29:C8E2  16   8   LDA #$FE00
29:C8E5  16   8   STA $1C           ; Signed upward speed -512 in Q8 moves down two pixels.
29:C8E7  16   8   SEP #$20
29:C8E9   8   8   LDA #$69
29:C8EB   8   8   STA $16
29:C8ED   8   8   LDA #$00
29:C8EF   8   8   JSL $08C690       ; Group $69, selector zero. No later script tick on the main projectile.
29:C8F3   8   8   STZ $3A           ; Clear trail timer.
29:C8F5   8   8   LDA #$02
29:C8F7   8   8   STA $01           ; Set phase and +$02 to two.
29:C8F9   8   8   STA $02
29:C8FB   8   8   STZ $03
29:C8FD   8   8   RTL               ; No motion, contact, or presentation on this invocation.
```

### 29:C8FE

Retire before moving

```asm
; Source    M   X   Instruction       Interpretation
29:C8FE   8   8   JSL $00D813       ; Wider camera test on current integers.
29:C902   8   8   BCC $29:C908      ; Carry clear admits movement.
29:C904   8   8   JML $00DB67       ; Outside releases immediately without timer increment, child or contact.
```

### 29:C908

Increment and conditionally allocate dust

```asm
; Source    M   X   Instruction       Interpretation
29:C908   8   8   LDA $3A
29:C90A   8   8   INC A
29:C90B   8   8   STA $3A           ; Write incremented byte even when capacity is exhausted.
29:C90D   8   8   AND #$0F
29:C90F   8   8   BNE $29:C94D      ; Request at multiples of sixteen, including byte wrap to zero.
29:C911   8   8   REP #$10          ; Use X16 for allocation.
29:C913   8  16   JSL $00DA97       ; Search separate small slots.
29:C917   8  16   BNE $29:C94D      ; A failed request drops only this emission.
29:C919   8  16   INC $0000,X       ; Activate the free record.
29:C91C   8  16   LDA #$10
29:C91E   8  16   STA $000A,X       ; Child ID $10.
29:C921   8  16   LDA #$23
29:C923   8  16   STA $000B,X       ; Child preset $23, unrelated to the hostile ID despite the same value.
29:C926   8  16   LDA $11
29:C928   8  16   AND #$F1
29:C92A   8  16   STA $0011,X       ; Copy flags masked by $F1.
29:C92D   8  16   STZ $0001,X       ; Clear child phase.
29:C930   8  16   LDA #$10
29:C932   8  16   STA $0002,X       ; Child service byte offset $10.
29:C935   8  16   STZ $0003,X       ; Clear child +$03.
29:C938   8  16   REP #$20
29:C93A  16  16   LDA $05
29:C93C  16  16   STA $0005,X       ; Copy pre-integration X and Y integers only.
29:C93F  16  16   LDA $08
29:C941  16  16   STA $0008,X
29:C944  16  16   LDA #$FF00
29:C947  16  16   STA $001C,X       ; Upward speed $FF00 moves dust down one pixel.
29:C94A  16  16   STZ $001A,X       ; Zero horizontal word.
```

### 29:C94D

Movement and contact tail

```asm
; Source    M   X   Instruction       Interpretation
29:C94D  16  16   SEP #$30          ; SEP enters M16/X16 after success, M8/X16 on exhaustion, M8/X8 on other ticks. All become M8/X8.
29:C94F   8   8   JSL $00D9AF       ; Integrate the main shot by two pixels.
29:C953   8   8   JSL $08D752       ; Contact checks the preexisting marker. The return value is ignored.
29:C957   8   8   JML $00D859       ; Tail to the narrower window and queue the current position.
```

### 00:DB67

Projectile release

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear header and nested state words.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Clear presentation and script flags.
00:DB6F  16   8   STZ $2C           ; Also clear +$2C. Position fractions are untouched.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Lifetime rectangle

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Unsigned X minus camera X plus 64 must be below 384.
00:D822  16   8   BCS $00:D831      ; Carry set bypasses the Y calculation.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Unsigned Y minus camera Y plus 64 must be below 352.
00:D831  16   8   SEP #$20          ; SEP sets M8, preserving the comparison carry.
00:D833   8   8   RTL
```

### 00:D9AF

Shared velocity integration

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save status.
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add signed horizontal velocity to the low position word.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Include carry and sign in high X.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract signed upward velocity from Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate borrow and sign to high Y.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore caller widths.
```

### 00:D9E2

Velocity return

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Both scatter and dust callers here use M8/X8.
```

### 00:D859

Submission rectangle

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Require unsigned X minus camera plus 32 below 320.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Require unsigned Y minus camera plus 16 below 256.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Zero marker suppresses a later hit without retiring the slot.
00:D87D   8   8   RTL
```

### 00:D87E

Accept visible position

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set $81 before queue capacity is tested.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Load queue offset 4 for both projectile and dust.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Same-bank table lookup.
```

### 00:D8DA

Queue insertion

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; Full at 32. A rejected insertion leaves the earlier $81 marker.
00:D8E1   8   8   ASL A             ; Double count for the array of words.
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Append the current DP address.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Increment only on successful insertion.
00:D8EE   8   8   RTL
```

### 00:DA97

Trail allocator

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Same success contract as the shot allocator.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Forty records before $1D18.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return A=1 and X16 on failure.
00:DAB0   8  16   RTL
```

### 80:D008

Ordinary small-slot loop

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Same base as $00:DA97.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30          ; Set byte widths after TCD.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip zero headers.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Remove prior marker bit 7.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Indexed JSR via the small-slot directory.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Advance by $20.
80:D025  16   8   CMP #$1D18        ; End exclusive $1D18.
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted small-slot loop

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050
80:D039   8   8   BPL $80:D048      ; Positive headers such as this dust skip the handler.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Only a negative active byte permits logic.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Restricted small-slot stride

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Marker negative permits another submission without advancement.
80:D04C   8   8   JSL $00D859
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18        ; Same exclusive bound.
80:D059  16   8   BCC $80:D032
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F72B

Small effect bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F72B   8   8   JSL $03EAC3       ; Common preset-driven controller in bank $03.
80:F72F   8   8   RTS
```

### 03:EAC3

First dust visit

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; Nonzero phase skips this step.
03:EAC7   8   8   INC $01           ; Mark initialized.
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Consume +$0B.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A             ; Preset $23 times four gives byte offset $8C.
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; Under DB $06 the record is $E87B, index $73.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; The inherited mask cleared bits $0E, so the ordinary child merges lookup flags.
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12           ; Queue offset 4.
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16           ; Set group $69.
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Select script 1, no movement or submission yet.
```

### 03:EB03

Dust service selector

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; Dispatch on the byte offset at +$02 independent of the consumed preset.
```

### 03:EBC3

Dust removal

```asm
; Source    M   X   Instruction       Interpretation
03:EBC3   8   8   LDA $0F
03:EBC5   8   8   BPL $03:EBCB      ; Nonnegative marker permits a tick.
03:EBC7   8   8   JML $00DB5C       ; Negative marker releases on the visit after reaching the terminal record.
```

### 03:EBCB

Dust live order

```asm
; Source    M   X   Instruction       Interpretation
03:EBCB   8   8   JSL $08C673       ; Advance first. Four ticks on each of the first three records reach the terminal marker on tick 12.
03:EBCF   8   8   JSL $00D9AF       ; Move down one pixel even on tick 12.
03:EBD3   8   8   JML $00D859       ; Attempt submission. No owner, weapon or player test.
```

### 00:DB5C

Dust release

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear both header words.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E           ; Clear visibility and flags but leave coordinates.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 08:C690

Script address setup

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Preserve caller status and data bank.
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Store the masked group in scratch.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Three bytes per group, $69 gives offset $013B.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Fetch base word.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Fetch bank separately.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Temporarily set DB.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double selector.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read group-relative word.
08:C6BF  16  16   ADC $14           ; Add group base.
```

### 08:C673

Dust clock

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement before testing.
08:C679   8   8   BNE $08:C6D8      ; Nonzero delay skips pointer advancement.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Use temporary DB $2F.
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Three bytes per record.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; Nonnegative goes straight to the next record. Dust eliminates the negative route before calling.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)
08:C68E  16   8   BRA $08:C6C1
```

### 08:C6C1

Script record load

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Word A on both paths, X16 on setup or X8 on advance.
08:C6C3  16  16   SEP #$30          ; Restore byte accesses.
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Set delay.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Save marker byte.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB               ; Restore DB.
08:C6D9   8   8   PLP               ; Restore caller widths.
```

### 08:C6DA

Script return

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; M8/X8 for this shot and dust.
```

### 08:D752

Contact eligibility

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Widen X only.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Reject zero +$27. The initialized shot has $FF.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; A zero marker skips both victims.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; Global $1F1D also blocks both.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; A nonzero $0A62 selects the alternative target check.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777      ; $0A60 does the same.
08:D76B   8  16   LDX #$09D8        ; Ordinary player base $09D8.
08:D76E   8  16   JSL $08D865       ; Test contact using X16.
08:D772   8  16   BCC $08:D795      ; Reject carry clear.
08:D774   8  16   JMP $D963         ; Transfer to player damage.
```

### 08:D777

Alternate victim

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; Require active $0CC8.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795      ; Reject nonzero $0CF8.
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865       ; Same overlap helper at alternate base.
08:D788   8  16   BCC $08:D795
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Zero target type chooses $DA28.
08:D78F   8  16   JMP $DA72         ; Otherwise use $DA72.
```

### 08:D792

Alternate type zero

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Jump to the path with direction and impulse.
```

### 08:D795

Contact miss

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore X8.
08:D797   8   8   LDA #$00          ; Return A=0.
08:D799   8   8   RTL
```

### 08:D7D0

No health

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Restore M8/X8 for the early health rejection.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D865

Overlap input

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Source shape word. Here $E16D.
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; Null returns carry clear.
08:D86C   8  16   RTL
```

### 08:D86D

Target shape

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Check target shape via the victim slot.
08:D870   8  16   BNE $08:D875
08:D872   8  16   PLY
08:D873   8  16   CLC               ; Reject null.
08:D874   8  16   RTL
```

### 08:D875

Inclusive integer overlap

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004         ; Stage target coordinates in scratch.
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C         ; Stage current projectile coordinates.
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X
08:D89E   8  16   LDX $20           ; Source descriptor word in X16.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Temporarily set D to zero for low scratch addresses.
08:D8A5   8  16   LDA $0002,X       ; Read source radius 5 from $06:E16F.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add target horizontal radius.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Add vertical radii.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X       ; Projectile center X is zero, so mirroring cannot change it.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A
08:D8F5  16  16   BPL $08:D8FD
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04           ; Save absolute X separation.
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Subtract separation from summed radii.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Borrow rejects, equality passes.
08:D913  16  16   LDA $0001,Y
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X       ; Source center Y is also zero.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E
08:D936  16  16   SEC
08:D937  16  16   SBC $06
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A
08:D93C  16  16   BPL $08:D944
08:D93E  16  16   DEC $10
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Carry from the Y comparison records inclusive success.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Preserve carry while restoring byte A and saved registers.
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL
```

### 08:D95E

Nonpositive contact type

```asm
; Source    M   X   Instruction       Interpretation
08:D95E   8  16   SEP #$10          ; Return X8 without ordinary subtraction. This branch is not taken for value 2.
08:D960   8   8   LDA #$01
08:D962   8   8   RTL
```

### 08:D963

Player contact and equipment

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26           ; Read contact value 2.
08:D965   8  16   BEQ $08:D95E
08:D967   8  16   BMI $08:D95E
08:D969   8  16   INC $0A08         ; Mark player reaction.
08:D96C   8  16   INC $0A62         ; Increment the future contact gate.
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000         ; Save base damage.
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04
08:D986   8  16   BEQ $08:D9CF      ; No equipment bit $04 means no adjustment.
08:D988   8  16   REP #$20
08:D98A  16  16   TDC
08:D98B  16  16   CMP #$1318        ; A scatter slot is at or above $1318.
08:D98E  16  16   BCC $08:D9CA
08:D990  16  16   LDA $1FCA
08:D993  16  16   AND #$3FFF
08:D996  16  16   CMP #$1C00
08:D999  16  16   BCS $08:D9CA      ; At cap skip accumulation but still call the reducer.
08:D99B  16  16   INC $0001
08:D99E  16  16   LDA $0A
08:D9A0  16  16   AND #$00FF
08:D9A3  16  16   ASL A             ; Double projectile ID to $46.
08:D9A4  16  16   TAY
08:D9A5  16  16   LDA $1FCA
08:D9A8  16  16   AND #$3FFF
08:D9AB  16  16   CLC
08:D9AC  16  16   ADC $B0E6,Y       ; Add $0080 from $06:B12C.
08:D9AF  16  16   CMP #$1C00
08:D9B2  16  16   BCC $08:D9C4      ; Cap the masked meter at $1C00.
08:D9B4  16  16   DEC $0001
08:D9B7  16  16   DEC $0001
08:D9BA  16  16   LDA #$0018
08:D9BD  16  16   JSL $008549
08:D9C1  16  16   LDA #$1C00
08:D9C4  16  16   ORA #$C000
08:D9C7  16  16   STA $1FCA         ; Write meter with high bits set.
08:D9CA  16  16   SEP #$20
08:D9CC   8  16   JSR $DA15         ; Reduce damage when equipment bit $04 was present.
08:D9CF   8  16   LDA $0001
08:D9D2   8  16   BMI $08:D9E0      ; The capped path can suppress a further command.
08:D9D4   8  16   BEQ $08:D9DA
08:D9D6   8  16   LDA #$0E
08:D9D8   8  16   BRA $08:D9DC
```

### 08:D9DA

Apply player damage

```asm
; Source    M   X   Instruction       Interpretation
08:D9DA   8  16   LDA #$0D
08:D9DC   8  16   JSL $008549
08:D9E0   8  16   LDA $09FF
08:D9E3   8  16   AND #$7F          ; Mask player HP to seven bits.
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000         ; Subtract the adjusted contact byte.
08:D9E9   8  16   STA $09FF
08:D9EC   8  16   BEQ $08:D9F0
08:D9EE   8  16   BPL $08:D9FD
08:D9F0   8  16   STZ $09FF         ; Clamp depleted HP at zero.
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; Set high marker bit.
08:DA02   8  16   LDA #$00
08:DA04   8  16   LDY $05
08:DA06   8  16   CPY $09DD         ; Compare contact X for response direction.
08:DA09   8  16   BCC $08:DA0D
08:DA0B   8  16   LDA #$40
08:DA0D   8  16   STA $0A41
08:DA10   8  16   SEP #$10          ; Restore X8 before returning.
08:DA12   8   8   LDA #$01
08:DA14   8   8   RTL
```

### 08:DA15

Damage adjustment

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8  16   LDA $0000
08:DA18   8  16   DEC A             ; Subtract one. For the scatter value 2 this gives 1.
08:DA19   8  16   CMP #$01
08:DA1B   8  16   BCS $08:DA1F
08:DA1D   8  16   LDA #$01          ; Minimum one.
08:DA1F   8  16   CMP #$05
08:DA21   8  16   BCC $08:DA24
08:DA23   8  16   DEC A             ; Decrease again for larger inputs only.
08:DA24   8  16   STA $0000
08:DA27   8  16   RTS
```

### 08:DA28

Alternate target with impulse

```asm
; Source    M   X   Instruction       Interpretation
08:DA28   8  16   LDA $26
08:DA2A   8  16   BMI $08:DA6F      ; Negative source bypasses response.
08:DA2C   8  16   INC $0CF8         ; Raise alternate contact gate.
08:DA2F   8  16   LDA #$79
08:DA31   8  16   STA $0CEE
08:DA34   8  16   LDA #$00
08:DA36   8  16   LDY $05
08:DA38   8  16   CPY $0CCD         ; Compare X for facing.
08:DA3B   8  16   BCC $08:DA3F
08:DA3D   8  16   LDA #$40
08:DA3F   8  16   STA $0CFB
08:DA42   8  16   LDA $26
08:DA44   8  16   CMP #$08
08:DA46   8  16   BCC $08:DA4A
08:DA48   8  16   LDA #$07
08:DA4A   8  16   BIT $0CFB
08:DA4D   8  16   BVC $08:DA52
08:DA4F   8  16   EOR #$FF
08:DA51   8  16   INC A
08:DA52   8  16   STA $0D07         ; Store signed impulse.
08:DA55   8  16   LDA $0CEF
08:DA58   8  16   AND #$7F
08:DA5A   8  16   SEC
08:DA5B   8  16   SBC $26           ; Subtract +$26 directly from the low-seven health.
08:DA5D   8  16   STA $0CEF
08:DA60   8  16   BPL $08:DA65
08:DA62   8  16   STZ $0CEF
08:DA65   8  16   LDA #$80
08:DA67   8  16   TSB $0CEF
08:DA6A   8  16   SEP #$10          ; Restore byte X.
08:DA6C   8   8   LDA #$01
08:DA6E   8   8   RTL
```

### 08:DA6F

Alternate negative exit

```asm
; Source    M   X   Instruction       Interpretation
08:DA6F   8  16   SEP #$90          ; Return with X8 and N set.
08:DA71   8   8   RTL
```

### 08:DA72

Alternate target without impulse

```asm
; Source    M   X   Instruction       Interpretation
08:DA72   8  16   LDA $26
08:DA74   8  16   BMI $08:DA98      ; Negative bypasses response.
08:DA76   8  16   INC $0CF8         ; Set contact gate.
08:DA79   8  16   LDA #$79
08:DA7B   8  16   STA $0CEE
08:DA7E   8  16   LDA $0CEF
08:DA81   8  16   AND #$7F
08:DA83   8  16   SEC
08:DA84   8  16   SBC $26           ; Subtract contact damage directly.
08:DA86   8  16   STA $0CEF
08:DA89   8  16   BPL $08:DA8E
08:DA8B   8  16   STZ $0CEF
08:DA8E   8  16   LDA #$80
08:DA90   8  16   TSB $0CEF
08:DA93   8  16   SEP #$10          ; Restore byte X.
08:DA95   8   8   LDA #$01
08:DA97   8   8   RTL
```

### 08:DA98

Second negative exit

```asm
; Source    M   X   Instruction       Interpretation
08:DA98   8  16   SEP #$90          ; Return with X8 and N set.
08:DA9A   8   8   RTL
```

### 80:FB47

Bank $80 trampoline

```asm
; Source    M   X   Instruction       Interpretation
80:FB47   8   8   JSL $29C8B0       ; Long call into bank $29.
80:FB4B   8   8   RTS               ; Return to the pool caller.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/Research/mmx2-morph-moth.json`
- `docs/bosses/encounters/X2-MorphMoth.md`
- `docs/bosses/review/morph-moth/Projectiles.md`
- `docs/bosses/review/morph-moth/Contact.md`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothProjectile.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothAnimation.cs`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Bosses.X2/MorphMothShot.cs`
- `XSharp.Tests/X2MorphMothProjectileTests.cs`
- `XSharp.Tests/X2MorphMothControlTests.cs`

## Open questions

- The ordinary schedule puts the adult after the projectile pass. Measure fresh slot initialization and dust initialization with the restricted-pass flags, queue saturation and competing slot users. A successful request consumes an eight-tick opportunity even when other actors later change the global pass mode.
- MorphMothProjectile.Advance matches the two-pixel movement, sixteenth-tick pre-move dust origin, and dust removal after twelve moving ticks. Its scatter branch sets Visible true and ContactDamage 2 on every accepted move. MorphMothShot.OnThink attempts overlap there. The native +$0E test uses the preceding presentation result, so check the first moving tick, entry into view and departure from view independently. A zeroed slot and static camera admit relative Y 239 for submission and 287 for lifetime, but reject 240 and 288 respectively.
- MorphMothShot requires a live owner and MorphMoth can kill owned shots. The local native shot and dust handlers have no corresponding owner check. External cleanup, shield effects and complete victim arbitration remain outside this static result. Host creation rounds fractions to zero, while the native integer copies leave existing destination fractions unchanged.
- No gameplay or emulator run. Tests were read as references only. A current queue length of 32 prevents insertion but still sets the native marker. The renderer and equipment meter effects were not exercised.
