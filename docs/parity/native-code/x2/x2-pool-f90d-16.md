# X2 — Charged Magnet Mine, projectile attraction and Giga Crush meter conversion

X2 selection $0E with queued request $04 chooses weapon ID $16 through $06:AF73. The ordinary and restricted weapon passes share $80:F939 and $80:F9C7. The charged controller first moves every eligible projectile by a fixed integer step, then checks for a single absorption on alternating visits. A nonabsorbing earlier overlap can veto later candidates. Every success increments a separate growth counter even without body armor. With armor bit 2, it also gives the Giga Crush meter one unit, capped at 28. Growth at 16 and 32 changes the collision descriptor for subsequent visits. Steering and motion happen after both scans. Retirement waits an additional dispatch after detecting a zero output marker.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon at $10D8 + $40*i | +$00 | 1 | Status. The allocator tests a zero first word. The caller increments its low byte. A positive status is output-only while restricted. | `00:DB07`, `08:B7EA`, `80:D0CA`, `80:D0CE` |
| Weapon at $10D8 + $40*i | +$01 | 1 | Even lifecycle offset. Recovery entries 4, 6 and 8 all reset the toggle and rejoin state 2. Offset $0A clears the record. | `08:E57F`, `08:E592`, `08:E5E2`, `08:E5EC`, `00:DB69` |
| Weapon at $10D8 + $40*i | +$04 | 3 | Horizontal coordinate with fractional byte first. Muzzle positioning sets only the integer. Flight adds a signed half-pixel step. | `01:8955`, `08:E691`, `00:D9B4`, `00:D9C1` |
| Weapon at $10D8 + $40*i | +$07 | 3 | Vertical coordinate with fractional byte first. The normal movement helper subtracts upward velocity. | `01:895E`, `08:E6A5`, `00:D9CA`, `00:D9DC` |
| Weapon at $10D8 + $40*i | +$0A | 1 | Provisional ID is replaced by $16 for the selected charged shot. This is the only index used for $F90D dispatch. | `08:B86A`, `08:B923`, `80:D100` |
| Weapon at $10D8 + $40*i | +$0B | 1 | The fixed-pose caller writes zero for selection $0E. The charged controller does not use it as a phase selector. | `08:B7FE`, `08:B80E` |
| Weapon at $10D8 + $40*i | +$0E | 1 | Admission sets $81 and ordinary dispatch removes just the high bit. Zero prevents scanning and schedules cleanup. | `00:D882`, `00:D87B`, `80:D0FE`, `08:E5E6`, `08:D825` |
| Weapon at $10D8 + $40*i | +$10 | 1 | Initialized to $FF. Word BIT at this offset tests the facing bit in the next byte. | `08:E596`, `08:E5B0`, `01:8949` |
| Weapon at $10D8 + $40*i | +$11 | 1 | Player attributes masked with $70 then ORed with $06. Bit 6 controls horizontal muzzle sign and travel direction. | `08:E5A2`, `08:E5A9`, `08:D896` |
| Weapon at $10D8 + $40*i | +$12 | 1 | Output queue offset 4. | `08:E59E`, `00:D886` |
| Weapon at $10D8 + $40*i | +$16 | 1 | Family $13 with initial selector zero, followed by selectors one and two at the growth thresholds. | `08:E5D0`, `08:E5D4`, `08:E642`, `08:E631` |
| Weapon at $10D8 + $40*i | +$18 | 1 | The initializer clears the extra byte even if the caller inherited a charged parameter. | `08:B7F6`, `08:E59A` |
| Weapon at $10D8 + $40*i | +$1A | 2 | Horizontal 8.8 velocity $0080 or $FF80. The charged active body does not rewrite it. | `08:E5B7`, `00:D9B4` |
| Weapon at $10D8 + $40*i | +$1C | 2 | Upward 8.8 velocity initialized to zero. Held Up adds $0080 up to $0400. Down subtracts $0080 down to $FC00. | `08:E5B9`, `08:E6CD`, `08:E6DA`, `08:E6E7`, `08:E6F4` |
| Weapon at $10D8 + $40*i | +$20 | 2 | Bank-local collision descriptor. The initial, intermediate and final words point to $BA2D, $BA31 and $BA35. | `08:E5BE`, `08:E64B`, `08:E63A`, `08:D866` |
| Weapon at $10D8 + $40*i | +$22 | 4 | Saved integer X then Y. Restricted handler dispatch skips this snapshot. | `80:D0F4`, `80:D0F8`, `80:D0D0` |
| Weapon at $10D8 + $40*i | +$30 | 1 | Local toggle initialized and reset to zero. XOR one occurs before the scan. The first active visit pulls only, the second can absorb. | `08:E598`, `08:E5E4`, `08:E5F3`, `08:D821` |
| Weapon at $10D8 + $40*i | +$31 | 2 | The initializer installs $A0B1 for the separate pending update service. This is distinct from the collision word. | `08:E5C3`, `08:E5D8`, `08:E668` |
| Weapon at $10D8 + $40*i | +$37 | 1 | Successful absorptions modulo 256. Exact matches at 16 and 32 trigger growth. No saturation or threshold test based on energy appears here. | `08:E5A0`, `08:E623`, `08:E627`, `08:E62B` |
| Weapon at $10D8 + $40*i | +$3C | 1 | Even muzzle offset supplied by a player pose path, used as a byte index without scaling. | `08:B78A`, `08:B826`, `01:892B` |
| Hostile slot at $1318 + $40*i | +$00 | 1 | Both loops accept either sign when nonzero. The absorption path also clears +$01 through +$03 as words. | `08:E67F`, `08:D82C`, `08:D83E`, `08:D841` |
| Hostile slot at $1318 + $40*i | +$05 | 2 | Integer X changes by +5 if the high bit of candidate minus mine is set, or -5 otherwise. Equality takes -5. | `08:E68E`, `08:E691`, `08:E69C` |
| Hostile slot at $1318 + $40*i | +$08 | 2 | Integer Y has the same comparison with a magnitude of three. There is no overshoot clamp. | `08:E6A2`, `08:E6A5`, `08:E6B0` |
| Hostile slot at $1318 + $40*i | +$0E | 2 | Absorption clears this marker pair directly. Neither hostile scan uses the candidate's range marker as an eligibility test. | `08:D844` |
| Hostile slot at $1318 + $40*i | +$11 | 1 | The overlap service mirrors the candidate horizontal center independently of the mine. | `08:D890`, `08:D893`, `08:D8CB` |
| Hostile slot at $1318 + $40*i | +$20 | 2 | Collision word used for overlap only. With a zero descriptor an eligible slot can still be pulled but never consumed here. | `08:D86D`, `08:D89B`, `04:CF09`, `04:D639` |
| Hostile slot at $1318 + $40*i | +$28 | 1 | Nonzero allows attraction and removal. Zero skips attraction but an overlapping zero-class slot still vetoes the rest of the removal scan. | `08:E684`, `08:D837`, `08:D83A`, `04:CE8E`, `04:D5A1` |
| Hostile slot at $1318 + $40*i | +$2C | 2 | Other payload is left in place when absorption clears this auxiliary word along with header and markers. | `08:D847` |
| Player at $09D8 | +$33 | 1 | Selection $0E. LDX also reads +$34, expected zero. The charged row index is eleven plus seven. | `08:B847`, `08:B88A`, `08:B904` |
| Player at $09D8 | +$35 | 1 | Player $0A0D. Compared with +$67 before allocation. Incremented on occupation and decremented on retirement. | `08:B79D`, `08:B79F`, `08:B7E8`, `08:E670` |
| Player at $09D8 | +$37 | 1 | Held input $0A0F. Shot is bit 6 during charging. Up and Down use masks $08 and $04 during flight. | `08:BCCF`, `08:BD13`, `08:E6C4`, `08:E6DE` |
| Player at $09D8 | +$57 | 1 | Charge counter compared with 140 and 200 in the late phases. | `08:BCAB`, `08:BCAF`, `08:BD00`, `08:BD04` |
| Player at $09D8 | +$58 | 1 | Byte offset into the charge table. Both $08 and $0A permit a selected special release. | `08:BC08`, `08:BCBC`, `08:BD0A`, `08:BD74` |
| Player at $09D8 | +$59 | 1 | Queued request. Code four triggers the second debit and the charged actor row. | `08:BD6E`, `08:96DA`, `08:B8CC`, `08:B8D1`, `08:B834` |
| Player at $09D8 | +$7D | 1 | Player $0A55. Lock incremented at mine setup and decremented at cleanup. Despite the secondary gate exemption, the earlier admission and charging checks still consult it. | `08:BBD7`, `08:B7C0`, `08:E5CB`, `08:E673` |
| Low WRAM | $1F25 | 1 | Weapon restriction. The two loop bodies re-read this byte after each slot. | `80:CEB0`, `80:D0AF`, `80:D0DD` |
| Low WRAM | $1F35 | 1 | Stable zero orders the weapon scan before the hostile pass. Stable nonzero orders it afterward. | `80:CEAB`, `80:CEF1` |
| Low WRAM | $1F1E | 1 | Shot request latch. Actor plus one gives $17 for the charged mine. | `08:B7A3`, `08:B7D0`, `08:B811` |
| Low WRAM | $1FD0 | 1 | Arms bit $02 permits charging, body bit $04 permits conversion. The cost reductions test mask $05 together for the base and bit 0 alone for the surcharge. | `08:BBDE`, `08:B898`, `08:B8DF`, `08:E603` |
| Low WRAM | $1FC6 | 2 | Energy for selection $0E at $1FB8 plus $0E. Require one nonzero integer energy bit. Both subtractions floor at zero, allowing a smaller balance than the full cost. | `08:B8A0`, `08:B8A3`, `08:B8C6`, `08:B8F9` |
| Low WRAM | $1FCA | 2 | Giga Crush meter. On successful absorption with armor, write $C000 OR min($1C00, (old AND $3FFF) + $0100). | `08:E609`, `08:E610`, `08:E613`, `08:E61B`, `08:E61E` |
| Low WRAM | $09CC | 1 | Global low nibble controls a periodic request. The absorption toggle is separate and local. | `08:E64F`, `08:E652` |
| ROM bank $06 | $AF36 | 2 | Base cost $0100 for selection $0E, halved to $0080 with equipment mask $05. | `08:B88C`, `08:B89D` |
| ROM bank $06 | $AF4C | 2 | Additional charged cost $0200, halved to $0100 when bit 0 is set. | `08:B8D6`, `08:B8E4` |
| ROM bank $06 | $AF68 | 1 | Column seven of the ordinary row selects weapon ID $0D. | `08:B90C` |
| ROM bank $06 | $AF73 | 1 | Column seven of the charged row selects $16. The pose enable byte at $AFF2 indexed with $17 is one. | `08:B90C`, `08:B817` |
| ROM bank $06 | $B5F6 | 2 | First muzzle pair is X magnitude 16 and signed Y -3. Offset $12 selects 27 and -5. Pair count is not checked here. | `01:892D`, `01:8939` |
| ROM bank $06 | $BA2D | 12 | Three four-byte descriptors. Both center offsets are zero. Horizontal and vertical extents are each 8, then 16, then 24. The overlap service adds each to the candidate extent modulo 256. | `08:E5BB`, `08:E648`, `08:E637`, `08:D8A5`, `08:D8B0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F939` | `C7 F9` | `80` | `80:F9C7` | `80:D104` | ID $16 is at $F90D plus $2C. |
| `08:E584` | `90 E5` | `08` | `08:E590` | `08:E581` | Offset $00. Initialize. |
| `08:E586` | `E6 E5` | `08` | `08:E5E6` | `08:E581` | Offset $02. Move and interact. |
| `08:E588` | `E0 E5` | `08` | `08:E5E0` | `08:E581` | Offset $04. Reset to active. |
| `08:E58A` | `E0 E5` | `08` | `08:E5E0` | `08:E581` | Offset $06. Same reset path. |
| `08:E58C` | `E0 E5` | `08` | `08:E5E0` | `08:E581` | Offset $08. Same reset path. |
| `08:E58E` | `70 E6` | `08` | `08:E670` | `08:E581` | Offset $0A. Retire. |
| `08:BC0D` | `19 BC` | `08` | `08:BC19` | `08:BC0A` | Offset $00. Arm on held Shot. |
| `08:BC0F` | `26 BC` | `08` | `08:BC26` | `08:BC0A` | Offset $02. Wait for 20 increments. |
| `08:BC11` | `5A BC` | `08` | `08:BC5A` | `08:BC0A` | Offset $04. Wait for 80 increments. |
| `08:BC13` | `8C BC` | `08` | `08:BC8C` | `08:BC0A` | Offset $06. Wait for 140 increments. |
| `08:BC15` | `CF BC` | `08` | `08:BCCF` | `08:BC0A` | Offset $08. Special release or continue to 200. |
| `08:BC17` | `13 BD` | `08` | `08:BD13` | `08:BC0A` | Offset $0A. Final release. |
| `80:FA5F` | `FC FA` | `80` | `80:FAFC` | `80:D1BE` | Hostile ID $14, an example of the +$28 gate. |
| `80:FA67` | `10 FB` | `80` | `80:FB10` | `80:D1BE` | Hostile ID $18, an example of the +$28 gate. |
| `04:CE7E` | `82 CE` | `04` | `04:CE82` | `04:CE7B` | Offset $00. Initialize $14. |
| `04:CE80` | `17 CF` | `04` | `04:CF17` | `04:CE7B` | Offset $02. Process $14. |
| `80:CEB6` | `C2 D0` | `80` | `80:D0C2` | `80:CEB5` | A restriction enters the gated scan. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | Begin with a position snapshot for occupied slots. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Run the restricted projectile scan. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Advance hostile records between the two possible weapon passes. |
| `80:CEFC` | `C2 D0` | `80` | `80:D0C2` | `80:CEFB` | Use the restricted weapon pass. |
| `80:CF01` | `A0 D0` | `80` | `80:D0A0` | `80:CF00` | Visit weapons after hostile projectiles. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Save the integer position before handling this slot. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Negative status enters the shared dispatcher without saving position. |
| `80:D0DA` | `59 D8 00` | encoded | `00:D859` | `80:D0D9` | Retest the position without advancing the actor. |
| `80:F9C8` | `7F E5 08` | encoded | `08:E57F` | `80:F9C7` | Invoke the charged Magnet Mine with byte registers and D set to the slot. |
| `08:E5C8` | `2B 89 01` | encoded | `01:892B` | `08:E5C7` | Compute integer coordinates from player and muzzle pair. |
| `08:E5D5` | `90 C6 08` | encoded | `08:C690` | `08:E5D4` | Start selector zero. |
| `08:E5D9` | `B8 C9 08` | encoded | `08:C9B8` | `08:E5D8` | Forward the pending update, without integrating velocity. |
| `08:E5DD` | `59 D8 00` | encoded | `00:D859` | `08:E5DC` | Range-test the initial position. |
| `08:E5F6` | `7A E6` | `08` | `08:E67A` | `08:E5F5` | Move all marked hostile projectiles, even on visits that skip consumption. |
| `08:E5F9` | `1F D8 08` | encoded | `08:D81F` | `08:E5F8` | Test overlaps only when the toggle is zero. |
| `08:E632` | `90 C6 08` | encoded | `08:C690` | `08:E631` | Set sequence 2. |
| `08:E643` | `90 C6 08` | encoded | `08:C690` | `08:E642` | Set sequence 1. |
| `08:E659` | `1E 85 00` | encoded | `00:851E` | `08:E658` | Issue only the control call. |
| `08:E65D` | `C4 E6 08` | encoded | `08:E6C4` | `08:E65C` | Process both vertical inputs in order. |
| `08:E661` | `AF D9 00` | encoded | `00:D9AF` | `08:E660` | Displace the mine after moving and testing its candidates. |
| `08:E665` | `73 C6 08` | encoded | `08:C673` | `08:E664` | Advance even a freshly selected growth sequence. |
| `08:E669` | `B8 C9 08` | encoded | `08:C9B8` | `08:E668` | Process the pending update. |
| `08:E66D` | `59 D8 00` | encoded | `00:D859` | `08:E66C` | Test the new integer position. |
| `08:E677` | `67 DB 00` | encoded | `00:DB67` | `08:E676` | Clear the weapon header and marker words. |
| `08:D832` | `65 D8 08` | encoded | `08:D865` | `08:D831` | Test the two descriptors after the pull. |
| `08:9603` | `D1 BB` | `08` | `08:BBD1` | `08:9602` | Process charge and special releases before the active state handles the request. |
| `08:BCD9` | `5D BD` | `08` | `08:BD5D` | `08:BCD8` | Test the selected special. |
| `08:BD1D` | `5D BD` | `08` | `08:BD5D` | `08:BD1C` | Use the same selection test. |
| `08:BD68` | `79 BD` | `08` | `08:BD79` | `08:BD67` | Check player action exclusions. |
| `08:96EA` | `9A B7` | `08` | `08:B79A` | `08:96E9` | Attempt to fire from the selected player pose. |
| `08:97D9` | `E7 B6` | `08` | `08:B6E7` | `08:97D8` | Supply base pose 9 for a moving player. |
| `08:B7C5` | `02 DB 00` | encoded | `00:DB02` | `08:B7C4` | Search before spending energy. Successful and failed calls both return X16. |
| `08:B7CB` | `37 B8` | `08` | `08:B837` | `08:B7CA` | Assign an actor and handle the costs. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Search the identical weapon pool. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Use the same table and costs. |
| `08:B77E` | `5A C6` | `08` | `08:C65A` | `08:B77D` | Set the sequence before reading its phase again. |
| `02:AC82` | `C4 E6 08` | encoded | `08:E6C4` | `02:AC81` | The ordinary mine also uses the vertical steering service. |
| `02:AC86` | `AF D9 00` | encoded | `00:D9AF` | `02:AC85` | It likewise moves after steering. |
| `02:AC8A` | `86 AD` | `02` | `02:AD86` | `02:AC89` | Ordinary flight then enters a separate contact path. |
| `80:FAFD` | `79 CE 04` | encoded | `04:CE79` | `80:FAFC` | Enter the separate projectile controller. |
| `80:FB11` | `91 D5 04` | encoded | `04:D591` | `80:FB10` | Enter the separate projectile controller. |
| `04:CF14` | `59 D8 00` | encoded | `00:D859` | `04:CF13` | Range-test after setup. |
| `04:D601` | `2C D6` | `04` | `04:D62C` | `04:D600` | Select a contact descriptor from the current phase. |
| `04:D604` | `9A D7 08` | encoded | `08:D79A` | `04:D603` | Enter the other common contact checks. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CEAB

Choose the early weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEAB   8   8   LDA $1F35
80:CEAE   8   8   BNE $80:CECA      ; A nonzero ordering flag skips the early call.
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA
80:CEB5   8   8   JSR $D0C2         ; A restriction enters the gated scan.
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Ordinary early call.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; Begin with a position snapshot for occupied slots.
```

### 80:CECA

Hostile projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26         ; Another restriction controls the projectile scan.
80:CECD   8   8   BEQ $80:CED4
80:CECF   8   8   JSR $D17C         ; Run the restricted projectile scan.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Ordinary hostile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Advance hostile records between the two possible weapon passes.
```

### 80:CEF1

Choose the late weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; A zero order flag skips this call.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00
80:CEFB   8   8   JSR $D0C2         ; Use the restricted weapon pass.
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Ordinary late call.

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0         ; Visit weapons after hostile projectiles.
```

### 80:D0A0

Nine weapon slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start at $10D8.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; Save the integer position before handling this slot.
80:D0AF   8   8   LDA $1F25         ; Recheck the restriction after each slot.
80:D0B2   8   8   BNE $80:D0DD      ; A new restriction changes the loop used for the next slot.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Add $40 bytes.
80:D0BA  16   8   CMP #$1318        ; End at $1318 exclusive.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Gated weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00           ; Status zero skips both actions.
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Positive status takes the output-only route.
80:D0D0   8   8   JSR $D0FA         ; Negative status enters the shared dispatcher without saving position.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Retained output and restricted stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Skip output without bit 7.
80:D0D9   8   8   JSL $00D859       ; Retest the position without advancing the actor.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Rejoin the ordinary loop when unrestricted.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318        ; Use the same nine-slot end.
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Ordinary position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Copy integer X to +$22.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Save integer Y at +$24.
```

### 80:D0FA

Common weapon dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D0FA  16   8   SEP #$20          ; Ordinary fallthrough arrives with M16. The restricted call can enter this SEP in M8.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Keep the low marker bits.
80:D100   8   8   LDA $0A           ; Read the local weapon ID.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Double the ID to address bank $80 words.
```

### 80:F9C7

Weapon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9C7   8   8   JSL $08E57F       ; Invoke the charged Magnet Mine with byte registers and D set to the slot.
80:F9CB   8   8   RTS               ; Return to the active pass.
```

### 08:E57F

Use a second table local to the weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:E57F   8   8   LDX $01           ; The state is already an even offset.
08:E581   8   8   JMP ($E584,X)     ; No bounds check precedes this program-bank dispatch.
```

### 08:E590

Initialize and position from the firing pose.

```asm
; Source    M   X   Instruction       Interpretation
08:E590   8   8   LDA #$02
08:E592   8   8   STA $01           ; Select state 2.
08:E594   8   8   LDA #$FF
08:E596   8   8   STA $10           ; Set the resource selector to $FF.
08:E598   8   8   STZ $30           ; Start with a zero absorption toggle.
08:E59A   8   8   STZ $18
08:E59C   8   8   LDA #$04
08:E59E   8   8   STA $12           ; Select output offset 4.
08:E5A0   8   8   STZ $37           ; Reset the success count.
08:E5A2   8   8   LDA $09E9         ; Read player attributes from +$11.
08:E5A5   8   8   AND #$70
08:E5A7   8   8   ORA #$06
08:E5A9   8   8   STA $11           ; Preserve mask $70 and force low bits $06.
08:E5AB   8   8   REP #$20
08:E5AD  16   8   LDA #$0080
08:E5B0  16   8   BIT $10           ; BIT reads the attribute byte as the high byte of the word at +$10.
08:E5B2  16   8   BVS $08:E5B7
08:E5B4  16   8   LDA #$FF80
08:E5B7  16   8   STA $1A           ; Use +$0080 for bit 6 set, otherwise -$0080.
08:E5B9  16   8   STZ $1C           ; Start without vertical motion.
08:E5BB  16   8   LDA #$BA2D
08:E5BE  16   8   STA $20           ; Store the smallest contact descriptor.
08:E5C0  16   8   LDA #$A0B1
08:E5C3  16   8   STA $31           ; Install the update table word.
08:E5C5  16   8   SEP #$20
08:E5C7   8   8   JSL $01892B       ; Compute integer coordinates from player and muzzle pair.
08:E5CB   8   8   INC $0A55         ; Acquire a separate player lock.
08:E5CE   8   8   LDA #$13
08:E5D0   8   8   STA $16           ; Select family $13.
08:E5D2   8   8   LDA #$00
08:E5D4   8   8   JSL $08C690       ; Start selector zero.
08:E5D8   8   8   JSL $08C9B8       ; Forward the pending update, without integrating velocity.
08:E5DC   8   8   JML $00D859       ; Range-test the initial position.
```

### 08:E5E0

Recovery offsets and loss of admission.

```asm
; Source    M   X   Instruction       Interpretation
08:E5E0   8   8   LDA #$02
08:E5E2   8   8   STA $01           ; Offsets 4, 6 and 8 all set state 2.
08:E5E4   8   8   STZ $30           ; Reset only the alternating toggle before the ordinary gate.
08:E5E6   8   8   LDA $0E           ; State 2 enters here and uses the preceding range result.
08:E5E8   8   8   BNE $08:E5EF
08:E5EA   8   8   LDA #$0A
08:E5EC   8   8   STA $01           ; Zero schedules retirement, suppressing both scans and motion.
08:E5EE   8   8   RTL               ; Neither player counter is released yet.
```

### 08:E5EF

Pull first, consume at most one overlap, then apply rewards.

```asm
; Source    M   X   Instruction       Interpretation
08:E5EF   8   8   LDA $30
08:E5F1   8   8   EOR #$01          ; Flip the low bit. The initial eligible visit produces one.
08:E5F3   8   8   STA $30
08:E5F5   8   8   JSR $E67A         ; Move all marked hostile projectiles, even on visits that skip consumption.
08:E5F8   8   8   JSL $08D81F       ; Test overlaps only when the toggle is zero.
08:E5FC   8   8   BEQ $08:E64F      ; A miss or a zero-class overlap bypasses rewards.
08:E5FE   8   8   BMI $08:E64F      ; Negative results are excluded as well.
08:E600   8   8   LDA $1FD0
08:E603   8   8   BIT #$04          ; Body equipment gates meter conversion only.
08:E605   8   8   BEQ $08:E623
08:E607   8   8   REP #$20
08:E609  16   8   LDA $1FCA
08:E60C  16   8   AND #$3FFF        ; Discard meter flags before adding.
08:E60F  16   8   CLC
08:E610  16   8   ADC #$0100        ; Add one unit independent of the candidate ID.
08:E613  16   8   CMP #$1C00
08:E616  16   8   BCC $08:E61B
08:E618  16   8   LDA #$1C00        ; Saturate at $1C00.
08:E61B  16   8   ORA #$C000        ; Force both high flags even if already full.
08:E61E  16   8   STA $1FCA         ; Commit the Giga Crush meter.
08:E621  16   8   SEP #$20
08:E623   8   8   INC $37           ; Increment the byte count even without armor.
08:E625   8   8   LDA $37
08:E627   8   8   CMP #$10
08:E629   8   8   BEQ $08:E640      ; The sixteenth success selects intermediate growth.
08:E62B   8   8   CMP #$20
08:E62D   8   8   BNE $08:E64F      ; Only exact equality with 32 selects the largest size.
08:E62F   8   8   LDA #$02
08:E631   8   8   JSL $08C690       ; Set sequence 2.
08:E635   8   8   REP #$20
08:E637  16   8   LDA #$BA35
08:E63A  16   8   STA $20           ; Switch the collision descriptor after this visit's overlap test.
08:E63C  16   8   SEP #$20
08:E63E   8   8   BRA $08:E64F
```

### 08:E640

Intermediate growth.

```asm
; Source    M   X   Instruction       Interpretation
08:E640   8   8   LDA #$01
08:E642   8   8   JSL $08C690       ; Set sequence 1.
08:E646   8   8   REP #$20
08:E648  16   8   LDA #$BA31
08:E64B  16   8   STA $20           ; Use the middle descriptor from the next overlap test onward.
08:E64D  16   8   SEP #$20
```

### 08:E64F

Apply the global cadence and steer after the scans.

```asm
; Source    M   X   Instruction       Interpretation
08:E64F   8   8   LDA $09CC
08:E652   8   8   AND #$0F          ; A zero low nibble enables the periodic control request.
08:E654   8   8   BNE $08:E65C
08:E656   8   8   LDA #$55
08:E658   8   8   JSL $00851E       ; Issue only the control call.
08:E65C   8   8   JSL $08E6C4       ; Process both vertical inputs in order.
08:E660   8   8   JSL $00D9AF       ; Displace the mine after moving and testing its candidates.
08:E664   8   8   JSL $08C673       ; Advance even a freshly selected growth sequence.
08:E668   8   8   JSL $08C9B8       ; Process the pending update.
08:E66C   8   8   JML $00D859       ; Test the new integer position.
```

### 08:E670

Retire on the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:E670   8   8   DEC $0A0D         ; Decrement the player's active count.
08:E673   8   8   DEC $0A55         ; Release the lock acquired on initialization.
08:E676   8   8   JML $00DB67       ; Clear the weapon header and marker words.
```

### 08:E67A

Pull all eligible hostile slots before testing overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:E67A   8   8   REP #$10
08:E67C   8  16   LDX #$1318        ; Begin with the first of eight $40-byte records.
08:E67F   8  16   LDA $0000,X
08:E682   8  16   BEQ $08:E6B3      ; Skip unoccupied slots.
08:E684   8  16   LDA $0028,X
08:E687   8  16   BEQ $08:E6B3      ; A zero +$28 blocks motion.
08:E689   8  16   REP #$20
08:E68B  16  16   LDA #$FFFB        ; Default to an X step of minus five.
08:E68E  16  16   LDY $0005,X
08:E691  16  16   CPY $05           ; Compare hostile integer X with the mine.
08:E693  16  16   BPL $08:E698      ; A nonnegative subtraction, including equality, keeps the negative step.
08:E695  16  16   LDA #$0005
08:E698  16  16   CLC
08:E699  16  16   ADC $0005,X
08:E69C  16  16   STA $0005,X       ; Replace integer X only.
08:E69F  16  16   LDA #$FFFD        ; Default to an upward screen displacement of three.
08:E6A2  16  16   LDY $0008,X
08:E6A5  16  16   CPY $08           ; Compare hostile Y independently.
08:E6A7  16  16   BPL $08:E6AC
08:E6A9  16  16   LDA #$0003        ; A negative difference chooses plus three.
08:E6AC  16  16   CLC
08:E6AD  16  16   ADC $0008,X
08:E6B0  16  16   STA $0008,X       ; Preserve both fractions and all velocity fields.
08:E6B3  16  16   REP #$21
08:E6B5  16  16   TXA
08:E6B6  16  16   ADC #$0040
08:E6B9  16  16   TAX
08:E6BA  16  16   CMP #$1518        ; End before $1518.
08:E6BD  16  16   SEP #$20
08:E6BF   8  16   BCC $08:E67F      ; Continue without an early distance cutoff.
08:E6C1   8  16   SEP #$30          ; Return byte registers.
08:E6C3   8   8   RTS
```

### 08:E6C4

Shared vertical steering, Up before Down.

```asm
; Source    M   X   Instruction       Interpretation
08:E6C4   8   8   LDA $0A0F
08:E6C7   8   8   BIT #$08          ; Test held Up.
08:E6C9   8   8   BEQ $08:E6DE
08:E6CB   8   8   REP #$21
08:E6CD  16   8   LDA $1C
08:E6CF  16   8   ADC #$0080        ; Add half a pixel per move to the signed upward velocity.
08:E6D2  16   8   CMP #$0400
08:E6D5  16   8   BMI $08:E6DA      ; Branch on the sign of the difference from $0400.
08:E6D7  16   8   LDA #$0400
08:E6DA  16   8   STA $1C           ; Store the first result before checking Down.
08:E6DC  16   8   SEP #$20
08:E6DE   8   8   LDA $0A0F
08:E6E1   8   8   BIT #$04          ; Test Down independently, even when Up was held.
08:E6E3   8   8   BEQ $08:E6F8
08:E6E5   8   8   REP #$21
08:E6E7  16   8   LDA $1C
08:E6E9  16   8   ADC #$FF80        ; Subtract half a pixel.
08:E6EC  16   8   CMP #$FC00
08:E6EF  16   8   BPL $08:E6F4      ; Keep results at or above -4 in the normal range.
08:E6F1  16   8   LDA #$FC00
08:E6F4  16   8   STA $1C           ; Store the final velocity.
08:E6F6  16   8   SEP #$20
08:E6F8   8   8   RTL               ; No bits held means no speed change.
```

### 08:D81F

Select the first overlapping hostile record.

```asm
; Source    M   X   Instruction       Interpretation
08:D81F   8   8   REP #$10
08:D821   8  16   LDA $30           ; A nonzero toggle returns zero without scanning.
08:D823   8  16   BNE $08:D860
08:D825   8  16   LDA $0E           ; Also require an admitted receiver.
08:D827   8  16   BEQ $08:D860
08:D829   8  16   LDX #$1318        ; Restart the search at the first slot.
08:D82C   8  16   LDA $0000,X
08:D82F   8  16   BEQ $08:D852      ; Skip only unoccupied records before calling overlap.
08:D831   8  16   JSL $08D865       ; Test the two descriptors after the pull.
08:D835   8  16   BCC $08:D852      ; Clear carry continues the scan.
08:D837   8  16   LDA $0028,X       ; Inspect eligibility only after finding overlap.
08:D83A   8  16   BEQ $08:D84F      ; A zero class terminates the whole scan at the veto return.
08:D83C   8  16   REP #$20
08:D83E  16  16   STZ $0000,X       ; Clear the candidate header words.
08:D841  16  16   STZ $0002,X
08:D844  16  16   STZ $000E,X       ; Clear its marker pair.
08:D847  16  16   STZ $002C,X       ; Clear the additional word at +$2C without invoking its controller.
08:D84A  16  16   SEP #$30
08:D84C   8   8   LDA #$01          ; Return one with N and Z clear.
08:D84E   8   8   RTL
```

### 08:D84F

Veto without removal.

```asm
; Source    M   X   Instruction       Interpretation
08:D84F   8  16   SEP #$B0          ; SEP sets N, M and X while leaving Z set by the zero load. A remains zero.
08:D851   8   8   RTL               ; Nothing later in the pool is tested.
```

### 08:D852

Advance or return a clean miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D852   8  16   REP #$21
08:D854  16  16   TXA
08:D855  16  16   ADC #$0040        ; Add one hostile stride.
08:D858  16  16   TAX
08:D859  16  16   CMP #$1518        ; Compare against the exclusive limit.
08:D85C  16  16   SEP #$20
08:D85E   8  16   BCC $08:D82C      ; Repeat with byte A and word X.
08:D860   8  16   SEP #$30
08:D862   8   8   LDA #$00          ; No overlap returns zero with N clear and Z set.
08:D864   8   8   RTL
```

### 08:D865

Reject missing mine descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Read a word via the 16-bit index register.
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; Missing data returns clear carry.
08:D86C   8  16   RTL
```

### 08:D86D

Reject missing candidate descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; A candidate with no descriptor cannot veto the next candidate.
08:D870   8  16   BNE $08:D875
08:D872   8  16   PLY
08:D873   8  16   CLC               ; Return clear carry.
08:D874   8  16   RTL
```

### 08:D875

Test inclusive two-axis overlap using bank-local descriptors.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX               ; Preserve the candidate slot before repurposing X.
08:D878  16  16   LDA $0005,X       ; Copy both integer positions to absolute scratch.
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X       ; Retain the candidate attributes separately.
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Use Y for the hostile descriptor and X for the mine.
08:D89E   8  16   LDX $20
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Set D to zero for the shared scratch block.
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add horizontal extents in byte arithmetic.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Add vertical extents independently.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00        ; Sign-extend the candidate center offset.
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3      ; Mirror according to the candidate's bit 6.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED      ; Check the receiver's independent facing bit.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C           ; Form receiver center minus candidate center.
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A
08:D8F5  16  16   BPL $08:D8FD
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04           ; Store the absolute wrapped difference.
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Width sum minus distance sets carry for equality as well.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Horizontal rejection exits before vertical work.
08:D913  16  16   LDA $0001,Y
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E           ; Apply signed vertical center offsets without horizontal mirroring.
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
08:D949  16  16   SBC $06           ; The final extent comparison supplies carry to the caller.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Narrow A while preserving carry.
08:D95A   8  16   PLD               ; Restore D, X and Y.
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL
```

### 08:9602

Player requests.

```asm
; Source    M   X   Instruction       Interpretation
08:9602   8   8   JSR $BBD1         ; Process charge and special releases before the active state handles the request.
```

### 08:BBD0

Blocked charge return.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD0   8   8   RTS               ; No new charge phase is advanced.
```

### 08:BBD1

Charge admission in the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD1   8   8   JSR $BDDF
08:BBD4   8   8   JSR $BE18
08:BBD7   8   8   LDA $7D           ; Check the same byte acquired by the mine at $08:E5CB.
08:BBD9   8   8   BNE $08:BBD0
08:BBDB   8   8   LDA $1FD0
08:BBDE   8   8   BIT #$02          ; A selected special needs the arms bit.
08:BBE0   8   8   BNE $08:BBE6
08:BBE2   8   8   LDA $33
08:BBE4   8   8   BNE $08:BBEF
08:BBE6   8   8   LDA $7C
08:BBE8   8   8   BNE $08:BBEF
08:BBEA   8   8   LDA $1F36
08:BBED   8   8   BEQ $08:BC04      ; Only the clear stage condition reaches the phase dispatch.
08:BBEF   8   8   BIT $87
08:BBF1   8   8   BVC $08:BBFD
08:BBF3   8   8   LDA #$40
08:BBF5   8   8   TRB $87
08:BBF7   8   8   LDA #$03
08:BBF9   8   8   JSL $008549
08:BBFD   8   8   STZ $58           ; Disallowed selections can reset the phase.
08:BBFF   8   8   STZ $5B
08:BC01   8   8   STZ $5A
08:BC03   8   8   RTS
```

### 08:BC04

Select the charge phase.

```asm
; Source    M   X   Instruction       Interpretation
08:BC04   8   8   LDA $6E
08:BC06   8   8   BNE $08:BBD0      ; A nonzero player gate blocks advancement.
08:BC08   8   8   LDX $58
08:BC0A   8   8   JMP ($BC0D,X)     ; Use an even phase offset.
```

### 08:BCAB

Charge threshold for request four.

```asm
; Source    M   X   Instruction       Interpretation
08:BCAB   8   8   INC $57
08:BCAD   8   8   LDA $57
08:BCAF   8   8   CMP #$8C          ; Require at least 140 held increments after arming.
08:BCB1   8   8   BCC $08:BCCE
08:BCB3   8   8   LDA $1FD0
08:BCB6   8   8   BIT #$02          ; Check arms bit 1 again.
08:BCB8   8   8   BEQ $08:BCCE
08:BCBA   8   8   LDA #$08
08:BCBC   8   8   STA $58           ; Enter phase 8.
08:BCBE   8   8   LDA #$01
08:BCC0   8   8   STA $5B
08:BCC2   8   8   STA $5A
08:BCC4   8   8   LDA #$04
08:BCC6   8   8   STA $82
08:BCC8   8   8   LDA #$01
08:BCCA   8   8   STA $8E
08:BCCC   8   8   STA $8F
08:BCCE   8   8   RTS
```

### 08:BCCF

Phase 8 release fork.

```asm
; Source    M   X   Instruction       Interpretation
08:BCCF   8   8   LDA $37
08:BCD1   8   8   BIT #$40
08:BCD3   8   8   BNE $08:BD00      ; A held button continues toward 200.
08:BCD5   8   8   JSR $BD44
08:BCD8   8   8   JSR $BD5D         ; Test the selected special.
08:BCDB   8   8   BNE $08:BD12      ; A handled selection skips the buster path.
```

### 08:BD00

Last held threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:BD00   8   8   INC $57
08:BD02   8   8   LDA $57
08:BD04   8   8   CMP #$C8          ; Require 200 increments.
08:BD06   8   8   BCC $08:BD12
08:BD08   8   8   LDA #$0A
08:BD0A   8   8   STA $58           ; Select phase $0A.
08:BD0C   8   8   LDA #$02
08:BD0E   8   8   STA $8E
08:BD10   8   8   STA $8F
08:BD12   8   8   RTS
```

### 08:BD13

Phase $0A release fork.

```asm
; Source    M   X   Instruction       Interpretation
08:BD13   8   8   LDA $37
08:BD15   8   8   BIT #$40
08:BD17   8   8   BNE $08:BD43      ; A held button delays release.
08:BD19   8   8   JSR $BD44
08:BD1C   8   8   JSR $BD5D         ; Use the same selection test.
08:BD1F   8   8   BNE $08:BD43      ; Skip the buster path on a handled selection.
```

### 08:BD5D

Special release with state filter.

```asm
; Source    M   X   Instruction       Interpretation
08:BD5D   8   8   LDA $33           ; Zero selection returns without a special request.
08:BD5F   8   8   BEQ $08:BD78
08:BD61   8   8   STZ $5B
08:BD63   8   8   STZ $5A
08:BD65   8   8   STZ $8F
08:BD67   8   8   JSR $BD79         ; Check player action exclusions.
08:BD6A   8   8   BEQ $08:BD72      ; Even a denied selection resets the phase.
08:BD6C   8   8   LDA #$04
08:BD6E   8   8   STA $59           ; Store queued request 4.
08:BD70   8   8   STZ $A9           ; Clear its inherited parameter.
08:BD72   8   8   STZ $8E
08:BD74   8   8   STZ $58           ; Reset the charge phase.
08:BD76   8   8   LDA #$01
08:BD78   8   8   RTS
```

### 08:BD79

Test the eight player actions excluded from release.

```asm
; Source    M   X   Instruction       Interpretation
08:BD79   8   8   LDA $02
08:BD7B   8   8   CMP #$0E
08:BD7D   8   8   BEQ $08:BD99      ; Return Z set on the first matching comparison.
08:BD7F   8   8   CMP #$16
08:BD81   8   8   BEQ $08:BD99
08:BD83   8   8   CMP #$18
08:BD85   8   8   BEQ $08:BD99
08:BD87   8   8   CMP #$1C
08:BD89   8   8   BEQ $08:BD99
08:BD8B   8   8   CMP #$22
08:BD8D   8   8   BEQ $08:BD99
08:BD8F   8   8   CMP #$2E
08:BD91   8   8   BEQ $08:BD99
08:BD93   8   8   CMP #$36
08:BD95   8   8   BEQ $08:BD99
08:BD97   8   8   CMP #$42          ; The last comparison also supplies flags to RTS.
08:BD99   8   8   RTS
```

### 08:96DA

Example fixed-pose caller.

```asm
; Source    M   X   Instruction       Interpretation
08:96DA   8   8   LDA $59
08:96DC   8   8   BNE $08:96E4      ; A pending request bypasses the fresh edge test.
08:96DE   8   8   LDA $3B
08:96E0   8   8   BIT #$40
08:96E2   8   8   BEQ $08:96EC
08:96E4   8   8   LDA #$00
08:96E6   8   8   CLC
08:96E7   8   8   ADC $73
08:96E9   8   8   JSR $B79A         ; Attempt to fire from the selected player pose.
```

### 08:97CC

Example phase-dependent caller.

```asm
; Source    M   X   Instruction       Interpretation
08:97CC   8   8   LDA $59
08:97CE   8   8   BNE $08:97D6      ; Check the same pending byte.
08:97D0   8   8   LDA $3B
08:97D2   8   8   BIT #$40
08:97D4   8   8   BEQ $08:97DB
08:97D6   8   8   LDA #$09
08:97D8   8   8   JSR $B6E7         ; Supply base pose 9 for a moving player.
```

### 08:B79A

Fixed-pose shot admission.

```asm
; Source    M   X   Instruction       Interpretation
08:B79A   8   8   STA $0000
08:B79D   8   8   LDA $35
08:B79F   8   8   CMP $67           ; Compare current count and cap.
08:B7A1   8   8   BCS $08:B795
08:B7A3   8   8   LDA $1F1E
08:B7A6   8   8   BNE $08:B795      ; Respect an already recorded shot request.
08:B7A8   8   8   LDA $33
08:B7AA   8   8   BEQ $08:B7C4
08:B7AC   8   8   LDA $A5
08:B7AE   8   8   BIT #$04          ; For a nonzero selection, bit 2 blocks admission.
08:B7B0   8   8   BNE $08:B795
08:B7B2   8   8   LDA $33
08:B7B4   8   8   CMP #$02
08:B7B6   8   8   BEQ $08:B7C4
08:B7B8   8   8   CMP #$06
08:B7BA   8   8   BEQ $08:B7C4
08:B7BC   8   8   CMP #$0C
08:B7BE   8   8   BEQ $08:B7C4
08:B7C0   8   8   LDA $7D           ; Selection $0E is subject to this earlier lock test.
08:B7C2   8   8   BNE $08:B832
08:B7C4   8   8   JSL $00DB02       ; Search before spending energy. Successful and failed calls both return X16.
```

### 08:B7C8

Commit to a fixed-pose slot only after the energy path.

```asm
; Source    M   X   Instruction       Interpretation
08:B7C8   8  16   BNE $08:B832      ; No free record skips selection.
08:B7CA   8  16   JSR $B837         ; Assign an actor and handle the costs.
08:B7CD   8  16   BEQ $08:B832      ; A rejected selection still clears the request.
08:B7CF   8  16   INC A
08:B7D0   8  16   STA $1F1E         ; Store actor plus one, $17 for this path.
08:B7D3   8  16   JSR $C4E9
08:B7D6   8  16   BIT $87
08:B7D8   8  16   BVC $08:B7E4
08:B7DA   8  16   LDA #$40
08:B7DC   8  16   TRB $87
08:B7DE   8  16   LDA #$03
08:B7E0   8  16   JSL $008549
08:B7E4   8  16   LDA $3D
08:B7E6   8  16   BNE $08:B832      ; A later player gate can still prevent occupation.
08:B7E8   8  16   INC $35           ; Raise the active count, then claim the header.
08:B7EA   8  16   INC $0000,X
08:B7ED   8  16   STZ $0018,X
08:B7F0   8  16   LDA $59
08:B7F2   8  16   BEQ $08:B7F9
08:B7F4   8  16   LDA $A9
08:B7F6   8  16   STA $0018,X
08:B7F9   8  16   LDY #$0000
08:B7FC   8  16   LDA $33
08:B7FE   8  16   CMP #$0C
08:B800   8  16   BNE $08:B80D      ; Selection $0E leaves the subtype at zero.
08:B802   8  16   LDA $1F35
08:B805   8  16   BEQ $08:B80D
08:B807   8  16   STA $0030,X
08:B80A   8  16   LDY #$0001
08:B80D   8  16   TYA
08:B80E   8  16   STA $000B,X
08:B811   8  16   LDA $1F1E
08:B814   8  16   AND #$FF
08:B816   8  16   TAY
08:B817   8  16   LDA $AFDB,Y       ; The $17 entry permits a firing pose.
08:B81A   8  16   BEQ $08:B832
08:B81C   8  16   LDA #$10
08:B81E   8  16   STA $50
08:B820   8  16   STZ $6F
08:B822   8  16   LDA $0000
08:B825   8  16   ASL A
08:B826   8  16   STA $003C,X       ; Save twice the supplied pose byte.
08:B829   8  16   STA $1F44
08:B82C   8  16   LDA $0000
08:B82F   8  16   JSR $C65A
08:B832   8  16   SEP #$10          ; Restore X8 even on failure.
08:B834   8   8   STZ $59           ; Consume the queued request.
08:B836   8   8   RTS
```

### 08:B6E2

Early phase-pose rejection.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E2   8   8   SEP #$10
08:B6E4   8   8   STZ $59           ; Consume the request without claiming a record.
08:B6E6   8   8   RTS
```

### 08:B6E7

Parallel moving-pose admission.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000
08:B6EA   8   8   LDA $35           ; Check the active limit first.
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2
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
08:B70D   8   8   LDA $7D           ; Selection $0E still respects the lock.
08:B70F   8   8   BNE $08:B6E2
08:B711   8   8   JSL $00DB02       ; Search the identical weapon pool.
```

### 08:B715

Phase-dependent firing offset.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795
08:B717   8  16   JSR $B837         ; Use the same table and costs.
08:B71A   8  16   BEQ $08:B795
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E
08:B720   8  16   JSR $C4E9
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795
08:B735   8  16   INC $35           ; Raise active count immediately before occupation.
08:B737   8  16   INC $0000,X
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y       ; Test the pose flag using actor plus one.
08:B767   8  16   BEQ $08:B795
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50
08:B76D   8  16   STZ $6F
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001
08:B774   8  16   PHX
08:B775   8  16   LDA $0F           ; Combine the current phase nibble with the base pose.
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A         ; Set the sequence before reading its phase again.
08:B780   8  16   PLX
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A
08:B78A   8  16   STA $003C,X       ; Store twice the resulting pose as a byte offset.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
08:B795   8  16   SEP #$10
08:B797   8   8   STZ $59           ; Consume the request.
08:B799   8   8   RTS
```

### 00:DB02

Find the first free header word.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Search nine records, first address $10D8.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; Zero status and phase select this address.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; End before $1318.
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; A full pool returns one with Z clear.
00:DB1B   8  16   RTL
```

### 00:DAFF

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A, retaining X16.
00:DB01   8  16   RTL
```

### 08:B837

Secondary shot restrictions.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856
08:B83B   8  16   CMP #$01          ; High requests with a nonzero selection have a second gate.
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E          ; Selection $0E bypasses this particular gate.
08:B849   8  16   BEQ $08:B856
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856
08:B853   8  16   LDA #$00          ; Other blocked requests return zero.
08:B855   8  16   RTS
```

### 08:B856

Prepare the candidate record.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Preserve the free slot in Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X       ; Use the halved request to obtain a provisional ID.
08:B86A   8  16   STA $000A,Y
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Clear the prospective output selector while Y holds the actual slot.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Nonzero selection requires the energy and actor tables.
08:B885   8  16   JMP $B926
```

### 08:B888

Base cost and minimum energy test.

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20
08:B88A  16  16   LDX $33           ; Word X reads the selection and adjacent byte together.
08:B88C  16  16   LDA $AF28,X       ; Selection $0E indexes the base cost at $AF36.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005        ; Require both low equipment bits in mask $05 to halve this base cost.
08:B89B  16  16   BNE $08:B8A0
08:B89D  16  16   LSR $0002
08:B8A0  16  16   LDA $1FB8,X
08:B8A3  16  16   BIT #$3F00        ; Test the six integer energy bits before debiting.
08:B8A6  16  16   BEQ $08:B8B8
08:B8A8  16  16   AND #$3FFF
08:B8AB  16  16   CPX #$0012        ; Only selection $12 needs a full meter.
08:B8AE  16  16   BNE $08:B8BA
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D      ; No eligible energy skips occupation.
```

### 08:B8BA

Charge the costs and choose one of two actor rows.

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002         ; Subtract the base and clamp a negative result to zero.
08:B8BE  16  16   BPL $08:B8C3
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X       ; Store both high flags along with the balance.
08:B8C9  16  16   STZ $0004
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004        ; Only request four selects the charged row.
08:B8D4  16  16   BNE $08:B902
08:B8D6  16  16   LDA $AF3E,X       ; Read the additional word at $AF4C for selection $0E.
08:B8D9  16  16   STA $0002
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001        ; The surcharge is halved by equipment bit 0 alone.
08:B8E2  16  16   BEQ $08:B8E7
08:B8E4  16  16   LSR $0002
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002         ; No second minimum test precedes this subtraction.
08:B8F1  16  16   BPL $08:B8F6
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000
08:B8F9  16  16   STA $1FB8,X       ; Save the clamped balance.
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; Choose the second eleven-byte row.
08:B902  16  16   SEP #$20
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Selection $0E yields column seven.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; Column seven of row one returns $16.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; Ordinary weapon actors branch to the slot write.
08:B915   8  16   TSB $87
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D
```

### 08:B923

Publish the actual actor and recover the slot.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Write $16 at +$0A of the record held in Y.
08:B926   8  16   STZ $0012,X       ; On the selected route X is still the table index here. Do not confuse this absolute clear with the earlier slot clear through Y.
08:B929   8  16   LDA $000A,Y       ; Read back the local ID.
08:B92C   8  16   TYX               ; Restore the weapon slot into X.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS
```

### 01:892B

Compute the facing-adjusted muzzle position.

```asm
; Source    M   X   Instruction       Interpretation
01:892B   8   8   LDX $3C           ; Use the saved +$3C offset directly.
01:892D   8   8   LDA $B5F6,X       ; Zero-extend the X magnitude.
01:8930   8   8   STA $0000
01:8933   8   8   STZ $0001
01:8936   8   8   STZ $0003
01:8939   8   8   LDA $B5F7,X       ; Sign-extend the Y byte.
01:893C   8   8   STA $0002
01:893F   8   8   BPL $01:8944
01:8941   8   8   DEC $0003
01:8944   8   8   REP #$20
01:8946  16   8   LDA $0000
01:8949  16   8   BIT $10           ; Inspect the facing bit through a word BIT.
01:894B  16   8   BVS $01:8951
01:894D  16   8   EOR #$FFFF        ; Negate the X displacement when clear.
01:8950  16   8   INC A
01:8951  16   8   CLC
01:8952  16   8   ADC $09DD
01:8955  16   8   STA $05           ; Replace only integer X.
01:8957  16   8   LDA $09E0
01:895A  16   8   CLC
01:895B  16   8   ADC $0002
01:895E  16   8   STA $08           ; Replace only integer Y.
01:8960  16   8   SEP #$20
01:8962   8   8   RTL
```

### 00:D9AF

Move after steering.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal speed to the low coordinate word.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Propagate sign and carry.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward speed from Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Include borrow in high Y.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore flags.
```

### 00:D9E2

Movement return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Resume sequence advancement.
```

### 00:D859

Narrow range admission.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Relative integer X must be -32 through 287.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Relative Y must be -16 through 239.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Reject by clearing the whole marker.
00:D87D   8   8   RTL
```

### 00:D87E

Record admission before queuing.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81 before the output dispatch.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Read queue offset 4 for this mine.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)
```

### 00:DB67

Common large-record cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear +$00 through +$03 as two words.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Clear +$0E and +$0F.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D. The position fractions survive.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 02:AC81

Independent ordinary Magnet Mine call site.

```asm
; Source    M   X   Instruction       Interpretation
02:AC81   8   8   JSL $08E6C4       ; The ordinary mine also uses the vertical steering service.
02:AC85   8   8   JSL $00D9AF       ; It likewise moves after steering.
02:AC89   8   8   JSR $AD86         ; Ordinary flight then enters a separate contact path.
```

### 80:D1B4

Hostile dispatch for two contrasting candidates.

```asm
; Source    M   X   Instruction       Interpretation
80:D1B4  16   8   SEP #$20          ; The ordinary pass reaches SEP from M16, the gated one can enter from M8.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E
80:D1BA   8   8   LDA $0A           ; Hostile IDs are local to this table.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Select a word in bank $80.
```

### 80:FAFC

Hostile example bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAFC   8   8   JSL $04CE79       ; Enter the separate projectile controller.
80:FB00   8   8   RTS
```

### 80:FB10

Hostile example bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB10   8   8   JSL $04D591       ; Enter the separate projectile controller.
80:FB14   8   8   RTS
```

### 04:CE79

Hostile $14 state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:CE79   8   8   LDX $01
04:CE7B   8   8   JMP ($CE7E,X)     ; Initialization supplies both a nonzero class and descriptor.
```

### 04:CE82

Marked hostile example.

```asm
; Source    M   X   Instruction       Interpretation
04:CE82   8   8   LDA #$02
04:CE84   8   8   STA $01
04:CE86   8   8   STA $12
04:CE88   8   8   STA $27
04:CE8A   8   8   LDA #$03
04:CE8C   8   8   STA $26
04:CE8E   8   8   STA $28           ; Write three to +$28, allowing the pull and potential absorption.
```

### 04:CF06

Hostile $14 collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:CF06  16   8   LDA #$E049
04:CF09  16   8   STA $20           ; Install $E049 at +$20.
04:CF0B  16   8   SEP #$20
04:CF0D   8   8   LDA #$17
04:CF0F   8   8   JSL $08C690
04:CF13   8   8   JML $00D859       ; Range-test after setup.
```

### 04:D591

Hostile $18 supplies a zero-class example.

```asm
; Source    M   X   Instruction       Interpretation
04:D591   8   8   LDX $01
04:D593   8   8   BNE $04:D5F3      ; Skip setup after the first phase.
04:D595   8   8   LDA #$02
04:D597   8   8   STA $01
04:D599   8   8   LDA #$04
04:D59B   8   8   STA $12
04:D59D   8   8   LDA #$7F
04:D59F   8   8   STA $27
04:D5A1   8   8   STZ $28           ; Zero +$28 prevents the pull.
04:D5A3   8   8   LDA #$01
04:D5A5   8   8   STA $26
```

### 04:D5FB

Active $18 updates its descriptor independently.

```asm
; Source    M   X   Instruction       Interpretation
04:D5FB   8   8   LDX $02
04:D5FD   8   8   JSR ($D616,X)
04:D600   8   8   JSR $D62C         ; Select a contact descriptor from the current phase.
04:D603   8   8   JSL $08D79A       ; Enter the other common contact checks.
04:D607   8   8   JSL $08D752
04:D60B   8   8   LDA $09CC
04:D60E   8   8   LSR A
04:D60F   8   8   BCC $04:D615
04:D611   8   8   JML $00D834
```

### 04:D62C

Hostile $18 obtains a nonzero descriptor pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:D62C   8   8   REP #$20
04:D62E  16   8   LDA $0F
04:D630  16   8   AND #$000F        ; Use only the low nibble.
04:D633  16   8   ASL A
04:D634  16   8   ASL A
04:D635  16   8   CLC
04:D636  16   8   ADC #$E0CC        ; Add four times that index to $E0CC.
04:D639  16   8   STA $20           ; A visible overlap with +$28 zero can still terminate the charged mine's search.
04:D63B  16   8   SEP #$20
04:D63D   8   8   RTS
```

## Sources

- `EnemyExtractor/PlayerWeaponExtractor.CrystalHunter.cs`
- `EnemyExtractor.Tests/PlayerWeaponExtractorTests.cs`
- `docs/parity/x2-crystal-hunter/README.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-08b79a.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-body-giga-crush.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/Entities/Weapons/X2SpecialWeapon.cs`
- `XSharp.Tests/X2SpecialWeaponSlotTests.cs`
- `XSharp.Tests/X2WeaponLaunchTests.cs`
- `XSharp.Bosses.X2/MagnaCentipedeShot.cs`
- `docs/development/goal-status-2026-12-24.md`

## Open questions

- Activation follows selection $0E, charge request 4 and the bank $06 actor table, independent of stage placements. Crystal Hunter uses different actor slots. Existing XSharp notes and the extractor identify Magnet Mine. The reviewed host supports retained fractions and delayed muzzle positioning in X2SpecialWeapon. The inspected controller and test paths do not establish support for this mine's two hostile scans or Giga Crush conversion.
- An arithmetic boundary case uses hostile $14, class three and zero-centered extents four at $06:E049. With the smallest mine, relative (+17,+15) becomes (+12,+12) before overlap and qualifies at equality. Starting at (+18,+15) misses by one. An overlapping earlier class-zero slot with a live descriptor would veto removal, while the later slot would still have moved. These examples test ordering, without asserting simultaneous live spawns.
- Counting only active state-2 visits from a zero toggle, successes can first occur on visits 2, 4 and so on. With an uninterrupted supply the earliest growth visits are 32 and 64. Recovery and missed opportunities postpone them. Holding both directions at +4 yields +3.5 after the separate clamps. Pulling at equality steps by (-5,-3), even with no velocity toward the mine.
- Actual projectile turnover, absorption under restriction, refresh of stale descriptors and the writers that send this weapon to recovery offsets were not established. Earlier versus later hostile updates depend on scheduler order. A fresh trace should record +$28, +$20, both positions and $1FCA before and after dispatch. No runtime parity claim is made.
