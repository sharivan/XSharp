# X1 — Mechanical breakup, ten fragments and the optional two halves

X1 USA v1.0, $83:CC52 at headerless file offset $01CC52. The shared $2B producer queues positional command $21 before any allocation. A ten-piece run starts at subtype $08. The neighboring $83:CC46 enters the same loop with subtype $12 and two attempts, without another command. The armored soldier then requests eight chips for a maximum of 20 pieces and 40 random draws. The fixed vehicle skips the halves, allowing 18 pieces and 36 draws. Each loop stops on its first failed allocation. Earlier children remain and a later group still tries the allocator.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Soldier defeat latch. | `83:CAAB`, `83:CAAF` |
| Actor direct page | +$10 | 1 | Soldier occupied bit 6. | `83:CAB5` |
| Actor direct page | +$34 | 1 | Soldier defeat countdown, one or 30. | `83:CAB3`, `83:CABB` |
| Vehicle D = $0E18 | +$2C | 1 | Vehicle countdown 30. | `83:887A` |
| Actor direct page | +$33 | 1 | Source direction mask for every fragment or half. | `83:CC79` |
| Low WRAM | $0000 | 1 | Next subtype. Full ten-piece run leaves $12. Both halves leave $14. | `83:CC4A`, `83:CC5C`, `83:CC70`, `83:CC76` |
| Small effect $1928 + $20*n | +$00 | 2 | Status and initialization latch. Search requires both zero. | `82:82D8`, `83:CC68` |
| Small effect $1928 + $20*n | +$05 | 2 | Integer X copied from owner. | `83:CC8D`, `83:CC8F` |
| Small effect $1928 + $20*n | +$08 | 2 | Integer Y copied from owner. | `83:CC92`, `83:CC94` |
| Small effect $1928 + $20*n | +$0A | 1 | Small effect ID $2B. | `83:CC6D` |
| Small effect $1928 + $20*n | +$0B | 1 | Ascending subtype. Later replaced with slot offset bit 5. | `83:CC73`, `83:F94D`, `83:F9AC` |
| Small effect $1928 + $20*n | +$0C | 2 | Bounce disabled by this producer. | `83:CC8A` |
| Small effect $1928 + $20*n | +$11 | 1 | Owner direction OR $30. | `83:CC7D` |
| Small effect $1928 + $20*n | +$1A | 2 | Signed horizontal velocity. | `83:CCA3` |
| Small effect $1928 + $20*n | +$1C | 2 | Upward velocity, positive at creation. | `83:CCB1` |
| Small effect $1928 + $20*n | +$1E | 2 | Gravity and horizontal acceleration, $30 and zero. | `83:CC80`, `83:CC85` |
| DBR $86 | $CF51 | 8 | Four signed VX words in subpixels, 192, 256, -96, -32. | `83:CCA0` |
| DBR $86 | $CF59 | 8 | Four upward VY words, 512, 448, 384, 704. | `83:CCAE` |
| DBR $86 | $E045 | 48 | Twelve descriptor rows. Resource key, assembly group, selector, flags. | `83:F95A`, `83:F977`, `83:F9AE`, `83:F972` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:CABE` | `52 CC` | `83` | `83:CC52` | `83:CABD` | Soldier fragments. |
| `83:CAC1` | `46 CC` | `83` | `83:CC46` | `83:CAC0` | Soldier halves. |
| `83:CAC4` | `BD CC` | `83` | `83:CCBD` | `83:CAC3` | Soldier chips. |
| `83:887D` | `52 CC` | `83` | `83:CC52` | `83:887C` | Vehicle fragments. |
| `83:8880` | `BD CC` | `83` | `83:CCBD` | `83:887F` | Vehicle chips. |
| `83:CC57` | `A2 88 80` | encoded | `80:88A2` | `83:CC56` | Positional command. |
| `83:CC63` | `D3 82 82` | encoded | `82:82D3` | `83:CC62` | First vacant word. |
| `83:CC99` | `86 90 84` | encoded | `84:9086` | `83:CC98` | VX draw. |
| `83:CCA7` | `86 90 84` | encoded | `84:9086` | `83:CCA6` | VY draw. |
| `83:F9B2` | `07 8F 84` | encoded | `84:8F07` | `83:F9B1` | Initialize the child animation. |
| `83:CCA1` | `51 CF` | `86` | `86:CF51` | `83:CCA0` | VX words. |
| `83:CCAF` | `59 CF` | `86` | `86:CF59` | `83:CCAE` | VY words. |
| `83:F95B` | `25 E0` | `86` | `86:E025` | `83:F95A` | Descriptor base. |
| `83:F9AF` | `27 E0` | `86` | `86:E027` | `83:F9AE` | Selector column before adding Y. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:CAAB

Armor Soldier defeat entry, M8/X8, D on the enemy and normal DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
83:CAAB   8   8   LDX $02
83:CAAD   8   8   BNE $83:CAC7      ; Only the first visit reaches the breakup calls.
83:CAAF   8   8   INC $02           ; Claim the death latch before testing occupied armor.
83:CAB1   8   8   LDA #$01
83:CAB3   8   8   STA $34           ; Unarmored defeat retains one and bypasses every group.
83:CAB5   8   8   BIT $10
83:CAB7   8   8   BVC $83:CAC6      ; Only +$10 bit 6 admits this burst.
83:CAB9   8   8   LDA #$1E
83:CABB   8   8   STA $34           ; Set the armored delay to 30 before the first request.
83:CABD   8   8   JSR $CC52         ; Command and up to ten fragments.
83:CAC0   8   8   JSR $CC46         ; Up to two halves even if the first run ended early.
83:CAC3   8   8   JSR $CCBD         ; Eight chip attempts use different flags, subtype order and speed tables.
83:CAC6   8   8   RTL
```

### 83:8872

Ride Armor destruction offset two, D = $0E18. The optional rider launch has already run.

```asm
; Source    M   X   Instruction       Interpretation
83:8872   8   8   STA $10
83:8874   8   8   LDA #$04
83:8876   8   8   TSB $0A           ; Set the destruction bit.
83:8878   8   8   LDA #$1E
83:887A   8   8   STA $2C           ; Set the vehicle's delay to 30.
83:887C   8   8   JSR $CC52         ; Use the same ten-fragment entry.
83:887F   8   8   JMP $CCBD         ; Skip $CC46 and tail-call the chips. Their RTS returns to the vehicle's caller.
```

### 83:CC46

Additional entry at file offset $01CC46 for the soldier's two halves.

```asm
; Source    M   X   Instruction       Interpretation
83:CC46   8   8   REP #$10          ; Use word indices. A must be a byte for the immediate load.
83:CC48   8  16   LDA #$12
83:CC4A   8  16   STA $0000         ; Initialize the subtype counter to $12.
83:CC4D   8  16   LDY #$0001        ; Y counts two iterations as 1 then 0.
83:CC50   8  16   BRA $83:CC62      ; Skip the command and ten-fragment setup.
```

### 83:CC52

Shared entry and allocation loop. D remains the source actor. Incoming carry and register contents are immaterial.

```asm
; Source    M   X   Instruction       Interpretation
83:CC52   8   8   REP #$10          ; Widen both indices before calling the positional producer.
83:CC54   8  16   LDA #$21
83:CC56   8  16   JSL $8088A2       ; Issue command $21 at the owner position even if no effect slot is free.
83:CC5A   8  16   LDA #$08
83:CC5C   8  16   STA $0000         ; Absolute scratch holds the next subtype, initially eight.
83:CC5F   8  16   LDY #$0009        ; Y starts at nine for ten attempts.
83:CC62   8  16   JSL $8282D3       ; Get a free slot in word X. Y survives the search.
83:CC66   8  16   BNE $83:CCBA      ; Z clear stops the group before incrementing subtype or advancing the RNG.
83:CC68   8  16   INC $0000,X       ; Increment only the status byte of the previously zero word.
83:CC6B   8  16   LDA #$2B
83:CC6D   8  16   STA $000A,X       ; Choose the shared $2B child controller.
83:CC70   8  16   LDA $0000
83:CC73   8  16   STA $000B,X       ; Write the current subtype.
83:CC76   8  16   INC $0000         ; Advance only after a successful claim.
83:CC79   8  16   LDA $33
83:CC7B   8  16   ORA #$30
83:CC7D   8  16   STA $0011,X       ; Copy +$33 OR $30, independent of owner +$11.
83:CC80   8  16   STZ $001F,X       ; No horizontal acceleration.
83:CC83   8  16   LDA #$30
83:CC85   8  16   STA $001E,X       ; Gravity $30, or 48 subpixels per update.
83:CC88   8  16   REP #$20
83:CC8A  16  16   STZ $000C,X       ; Disable the optional one-shot bounce by clearing its whole word.
83:CC8D  16  16   LDA $05
83:CC8F  16  16   STA $0005,X       ; Copy integer X. Leave the prior slot's fraction at +$04.
83:CC92  16  16   LDA $08
83:CC94  16  16   STA $0008,X       ; Copy integer Y. Leave the prior fraction at +$07.
83:CC97  16  16   PHY               ; Save the loop counter before using Y as a velocity table displacement.
83:CC98  16  16   JSL $849086
83:CC9C  16  16   AND #$0006        ; Mask the first random value to byte offset 0, 2, 4 or 6.
83:CC9F  16  16   TAY
83:CCA0  16  16   LDA $CF51,Y       ; Read signed VX from DBR $86. No sign adjustment for facing.
83:CCA3  16  16   STA $001A,X
83:CCA6  16  16   JSL $849086       ; Take a fresh draw for upward VY.
83:CCAA  16  16   AND #$0006
83:CCAD  16  16   TAY
83:CCAE  16  16   LDA $CF59,Y       ; Read the independent vertical table with the same offset mask.
83:CCB1  16  16   STA $001C,X
83:CCB4  16  16   PLY               ; Restore the word loop counter.
83:CCB5  16  16   SEP #$20
83:CCB7   8  16   DEY
83:CCB8   8  16   BPL $83:CC62      ; Y = $FFFF terminates after the final success. N set, Z clear, C/V clear from the last multi-slot scan.
83:CCBA   8  16   SEP #$10          ; Return M8/X8. Full success leaves Y = $FF, X low from the last slot and B:A equal to the last upward speed.
83:CCBC   8   8   RTS               ; On failure X = $08, A low = 1, Y the remaining count minus one, C set and N/Z/V clear. D and DBR preserved.
```

### 82:82D3

Shared small-effect allocator in the M8/X16 caller context.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; First record at $1928.
82:82D8  16  16   LDA $0000,X       ; Require the entire status and substate word to be zero.
82:82DB  16  16   BEQ $82:833B      ; Vacancy leaves A zero. The search does not reserve it.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance 32 bytes on each occupied record.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Exclusive end $1D08, giving 31 candidates through $1CE8.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Fail with Z clear, C set and word X = $1D08.
82:82EC   8  16   RTL
```

### 82:833B

Vacant slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force M8 and Z. Leave X wide and carry unmodified.
82:833D   8  16   RTL
```

### 83:F94D

Child initialization context in x1-shared-84b791. The low seven subtype bits select a four-byte row.

```asm
; Source    M   X   Instruction       Interpretation
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F        ; Mask away the following byte and the random-speed bit.
83:F952  16  16   ASL A
83:F953  16  16   ASL A
83:F954  16  16   TAY               ; Subtypes $08..$13 index rows at $86:E045..$86:E074.
83:F955  16  16   SEP #$20
83:F957   8  16   LDA #$00
83:F959   8  16   XBA
83:F95A   8  16   LDA $E025,Y       ; All twelve rows begin with key $49.
83:F95D   8  16   TAX
```

### 83:F972

These rows use the producer's speed pair.

```asm
; Source    M   X   Instruction       Interpretation
83:F972   8  16   LDA $E028,Y       ; Fourth byte $02.
83:F975   8  16   STA $12
83:F977   8  16   LDA $E026,Y       ; Assembly group $4F.
83:F97A   8  16   STA $16
83:F97C   8  16   STZ $10
83:F97E   8  16   REP #$20
83:F980  16  16   BIT $0A
83:F982  16  16   BPL $83:F9A3      ; All twelve subtypes have bit 7 clear and bypass the alternate RNG branch.
```

### 83:F9A3

Child replaces subtype with slot parity after resolving the descriptor.

```asm
; Source    M   X   Instruction       Interpretation
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928        ; Subtract pool base from child D.
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20
83:F9AC   8  16   STA $0B           ; Keep bit 5, distinguishing neighboring slots.
83:F9AE   8  16   LDA $E027,Y       ; Third byte gives selectors $0E..$17 for the ten pieces and $1C,$1D for the halves.
83:F9B1   8  16   JML $848F07       ; Tail-call selection. The motion pass follows on a later visit.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-armor-soldier.md`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/native-code/x1/x1-shared-84b791.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-actor-62.md`
- `docs/native-audio-name-corrections.md`
- `XSharp.Objects.X1/Assets/Objects/RideArmor.control.json`
- `XSharp.Objects.X1/NativeRideArmorData.cs`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `XSharp.Objects.X1/RideArmor.cs`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldier.cs`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldierDebris.cs`
- `XSharp.Tests/ArmorSoldierCombatRegressionTests.cs`
- `tools/parity/test_x1_shared_queue.py`

## Open questions

- Regression case. A full pool still receives command $21 with zero random draws. One free slot in the soldier path receives subtype $08, resets its old threshold, keeps both fractions and consumes two draws. Both later groups fail separately. Compare full runs of 20 and 18 children.
- ArmorSoldier.SpawnDestructionDebris matches the three nominal groups and uses NativeRideArmorData with the pinned table values. Its admission guard uses the global entity count with a reserve of eight. Compare actual small-slot pressure. ArmorSoldierDebris uses (age >> 1) and entity index for visibility, whereas $83:F9E2 tests the counter low bit against slot parity.
- RideArmorControl starts a 30-visit destruction timer and the reviewed RideArmor update spawns an explosion on expiry. No equivalent 18-child burst at timer start was found there. Measure the effect pool, random sequence and producer cursor on that update before claiming parity. The command name follows the existing X1 audio correction.
