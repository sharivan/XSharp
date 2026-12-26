# X1 — Bee Blader wreck scatter, downward crush and landing order

X1 USA v1.0, $82:BCA9 at headerless file offset $013CA9. The crash sequence $82:BD3B calls $82:BCA9 before motion and $82:BCCD (file $013CCD) after terrain and platform processing. The first tests one timing mask and submits a scattered effect. The second temporarily installs a wide collision rectangle and requests 31 damage on a descending grounded overlap. The return condition for the wreck's own landing is a separate bit test after both calls.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$05 | 2 | Wreck integer X before motion. | `84:A4EA` |
| Actor direct page | +$08 | 2 | Wreck integer Y before motion. | `84:A501` |
| Actor direct page | +$1C | 2 | Signed upward velocity in 8.8 units. | `82:BBC2`, `82:BBCC`, `82:BCD9` |
| Actor direct page | +$20 | 2 | Saved and restored collision pointer. | `82:BCDD`, `82:BCE3`, `82:BCF1` |
| Actor direct page | +$2B | 1 | Wreck floor contact bit two, returned after the crush check. | `82:BD4C` |
| Low WRAM | $0000 | 4 | Signed bases replaced by integer effect X and Y. | `82:BCB1`, `82:BCB7`, `84:A4F4`, `84:A50B` |
| Low WRAM | $0004 | 4 | Axis masks replaced by displacements. The first word finally becomes $0508. | `82:BCBD`, `82:BCC3`, `84:A4E7`, `84:A4FE`, `84:A511` |
| Low WRAM | $0008 | 1 | Timing mask three or seven. | `82:BCA9`, `84:A4CC` |
| Low WRAM | $0B9C | 1 | Global timing byte. | `84:A4C9` |
| Low WRAM | $0BD3 | 2 | Player floor bit in either contact byte. | `82:BCCD`, `82:BCD0` |
| Low WRAM | $0BCE | 1 | Raw damage 31. | `82:BD00`, `84:9F3D` |
| Low WRAM | $0BCF | 1 | Low seven bits HP and high bit HUD refresh. | `82:BCF7`, `84:9F54`, `84:9F5D`, `84:9F64`, `84:9F74` |
| Low WRAM | $1F99 | 1 | Body upgrade mask four. | `84:9F45` |
| Low WRAM | $0BAA | 2 | Player action and substate. | `84:9F37`, `84:9F3A`, `84:9F69`, `84:9F6F` |
| DBR $86 | $CC2C | 4 | Offsets (0, 10), extents (40, 8). The test player box at $A552 has offsets (0, -1), extents (6, 14). | `82:BCE0`, `82:BCEA`, `81:9E06` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:BAC6` | `3B BD` | `82` | `82:BD3B` | `82:BAC5` | First approach. |
| `82:BB27` | `3B BD` | `82` | `82:BD3B` | `82:BB26` | Next landing. |
| `82:BB4D` | `3B BD` | `82` | `82:BD3B` | `82:BB4C` | Settlement. |
| `82:BD3C` | `A9 BC` | `82` | `82:BCA9` | `82:BD3B` | Scatter. |
| `82:BD3F` | `BC BB` | `82` | `82:BBBC` | `82:BD3E` | Movement. |
| `82:BD42` | `BE 91 84` | encoded | `84:91BE` | `82:BD41` | Terrain. |
| `82:BD46` | `77 AB 84` | encoded | `84:AB77` | `82:BD45` | Interactions. |
| `82:BD4A` | `CD BC` | `82` | `82:BCCD` | `82:BD49` | Crush. |
| `82:BCC9` | `C6 A4 84` | encoded | `84:A4C6` | `82:BCC8` | Scattered variant. |
| `84:A4D2` | `86 90 84` | encoded | `84:9086` | `84:A4D1` | Random draw. |
| `84:A4DB` | `A2 88 80` | encoded | `80:88A2` | `84:A4DA` | CPU command. |
| `84:A515` | `62 A4 84` | encoded | `84:A462` | `84:A514` | Effect allocation. |
| `82:BBBD` | `E8 81 82` | encoded | `82:81E8` | `82:BBBC` | Integrate. |
| `82:BCEB` | `0E 9C 84` | encoded | `84:9C0E` | `82:BCEA` | Overlap. |
| `82:BD04` | `2A 9F 84` | encoded | `84:9F2A` | `82:BD03` | Damage. |
| `82:BCE1` | `2C CC` | `86` | `86:CC2C` | `82:BCE0` | Temporary wreck descriptor. |
| `81:9E07` | `52 A5` | `86` | `86:A552` | `81:9E06` | Example player descriptor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:BAC3

Crash stage in x1-event-1b. M8/X8, D on the $22 enemy, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:BAC3   8   8   LDA #$03          ; Use mask three for the deck approach.
82:BAC5   8   8   JSR $BD3B
82:BAC8   8   8   BEQ $82:BB20      ; Branch on the wreck's floor bit after the shared sequence.
```

### 82:BB24

Crash stage in x1-event-1b. M8/X8, D on the $22 enemy, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:BB24   8   8   LDA #$07          ; Use mask seven after the first impact.
82:BB26   8   8   JSR $BD3B
82:BB29   8   8   BEQ $82:BB46      ; Branch on the wreck's floor bit after the shared sequence.
```

### 82:BB4A

Crash stage in x1-event-1b. M8/X8, D on the $22 enemy, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:BB4A   8   8   LDA #$07          ; Use mask seven after the first impact.
82:BB4C   8   8   JSR $BD3B
82:BB4F   8   8   BEQ $82:BBB4      ; Branch on the wreck's floor bit after the shared sequence.
```

### 82:BD3B

Common ordering for all three calls.

```asm
; Source    M   X   Instruction       Interpretation
82:BD3B   8   8   JSR $BCA9         ; Use the pre-motion coordinates and the incoming mask.
82:BD3E   8   8   JSR $BBBC         ; Integrate before saturating stored velocity.
82:BD41   8   8   JSL $8491BE       ; Refresh terrain contact.
82:BD45   8   8   JSL $84AB77       ; Apply platform and player interactions before the crush check.
82:BD49   8   8   JSR $BCCD         ; Test the resulting player position and contact bits.
82:BD4C   8   8   LDA $2B
82:BD4E   8   8   AND #$04          ; Return A low zero or four and set Z on no wreck floor contact.
82:BD50   8   8   RTS
```

### 82:BCA9

Scatter parameters. Existing scattered allocator in x1-service-84a4ab.

```asm
; Source    M   X   Instruction       Interpretation
82:BCA9   8   8   STA $0008         ; Save the low mask before widening A. The byte at $0009 is untouched here.
82:BCAC   8   8   REP #$20
82:BCAE  16   8   LDA #$FFE0
82:BCB1  16   8   STA $0000         ; X base minus 32.
82:BCB4  16   8   LDA #$FFF0
82:BCB7  16   8   STA $0002         ; Y base minus 16.
82:BCBA  16   8   LDA #$003F
82:BCBD  16   8   STA $0004         ; X mask 63.
82:BCC0  16   8   LDA #$001F
82:BCC3  16   8   STA $0006         ; Y mask 31.
82:BCC6  16   8   SEP #$20
82:BCC8   8   8   JSL $84A4C6       ; Invoke the gated variant after narrowing A. Callee saves and restores P, including N/Z clear from the last word literal.
82:BCCC   8   8   RTS               ; No result register is used by the caller. The allocator may clobber indexes.
```

### 84:A4C6

Concrete use of these staged words.

```asm
; Source    M   X   Instruction       Interpretation
84:A4C6   8   8   PHP
84:A4C7   8   8   SEP #$30
84:A4C9   8   8   LDA $0B9C
84:A4CC   8   8   AND $0008         ; Admit only when the tick byte AND mask is zero.
84:A4CF   8   8   BNE $84:A518      ; Skip every draw and submission on a rejected tick.
84:A4D1   8   8   JSL $849086       ; First draw selects a command from $93 through $96.
84:A4D5   8   8   AND #$03
84:A4D7   8   8   CLC
84:A4D8   8   8   ADC #$93
84:A4DA   8   8   JSL $8088A2       ; Publish to the CPU command queue before any allocation attempt.
84:A4DE   8   8   REP #$20
84:A4E0  16   8   JSL $849086       ; Second draw gives X displacement in 0..63.
84:A4E4  16   8   AND $0004
84:A4E7  16   8   STA $0004
84:A4EA  16   8   LDA $05
84:A4EC  16   8   CLC
84:A4ED  16   8   ADC $0000
84:A4F0  16   8   CLC
84:A4F1  16   8   ADC $0004
84:A4F4  16   8   STA $0000         ; Final X lies from actor X minus 32 through X plus 31 modulo 65536.
84:A4F7  16   8   JSL $849086       ; Third draw gives Y displacement in 0..31.
84:A4FB  16   8   AND $0006
84:A4FE  16   8   STA $0006
84:A501  16   8   LDA $08
84:A503  16   8   CLC
84:A504  16   8   ADC $0002
84:A507  16   8   CLC
84:A508  16   8   ADC $0006
84:A50B  16   8   STA $0002         ; Final Y lies from actor Y minus 16 through Y plus 15 modulo 65536.
84:A50E  16   8   LDA #$0508
84:A511  16   8   STA $0004         ; Replace X displacement with assembly eight and subtype five.
84:A514  16   8   JSL $84A462       ; Attempt the shared type-two effect even if all 31 slots are occupied.
84:A518  16   8   PLP
```

### 84:A519

Scatter return.

```asm
; Source    M   X   Instruction       Interpretation
84:A519   8   8   RTL               ; Return with the caller's P.
```

### 82:BBBC

Displacement precedes the stored-speed clamp.

```asm
; Source    M   X   Instruction       Interpretation
82:BBBC   8   8   JSL $8281E8       ; Subtract byte gravity from upward speed and move by the resulting signed amount.
82:BBC0   8   8   REP #$20
82:BBC2  16   8   LDA $1C
82:BBC4  16   8   CMP #$FB00
82:BBC7  16   8   BPL $82:BBCE      ; Signed-difference branch using N. In the ordinary speed range it skips the clamp at or above minus $0500.
82:BBC9  16   8   LDA #$FB00
82:BBCC  16   8   STA $1C           ; Write the floor of minus five pixels per update after movement.
82:BBCE  16   8   SEP #$20
82:BBD0   8   8   RTS
```

### 82:BCCD

Crush gates and temporary rectangle, M8/X8 on entry.

```asm
; Source    M   X   Instruction       Interpretation
82:BCCD   8   8   LDA $0BD3
82:BCD0   8   8   ORA $0BD4         ; Accept player bit two from either contact byte.
82:BCD3   8   8   AND #$04
82:BCD5   8   8   BEQ $82:BD07      ; No contact returns without modifying the descriptor.
82:BCD7   8   8   REP #$30
82:BCD9  16  16   LDA $1C
82:BCDB  16  16   BPL $82:BD07      ; The upward-positive velocity word must be negative. Zero fails.
82:BCDD  16  16   LDA $20
82:BCDF  16  16   PHA               ; Save both bytes of the original descriptor.
82:BCE0  16  16   LDA #$CC2C
82:BCE3  16  16   STA $20           ; Install the $86:CC2C rectangle.
82:BCE5  16  16   SEP #$20
82:BCE7   8  16   LDX #$0BA8        ; Player record is the other participant.
```

### 82:BCEA

The overlap routine returns M8/X16 at this site.

```asm
; Source    M   X   Instruction       Interpretation
82:BCEA   8  16   JSL $849C0E       ; Shared descriptor test. Carry set for overlap.
82:BCEE   8  16   REP #$20
82:BCF0  16  16   PLA
82:BCF1  16  16   STA $20           ; Restore the original pointer before testing carry on both paths.
82:BCF3  16  16   BCC $82:BD07      ; REP and PLA leave the overlap carry intact.
82:BCF5  16  16   SEP #$20
82:BCF7   8  16   LDA $0BCF
82:BCFA   8  16   AND #$7F          ; Remove the pending HUD bit from current health.
82:BCFC   8  16   BEQ $82:BD07      ; Skip damage for zero health.
82:BCFE   8  16   LDA #$1F
82:BD00   8  16   STA $0BCE         ; Pass raw damage 31.
82:BD03   8  16   JSL $849F2A       ; Damage, armor and death transitions belong to the common player handler.
82:BD07   8  16   SEP #$30          ; Join paths with different incoming widths and force M8/X8. No common flag result is needed.
82:BD09   8   8   RTS
```

### 84:9F2A

Damage route from x1-life-cycle. On this call the requested amount is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
84:9F2A   8  16   PHP
84:9F2B   8  16   SEP #$30
84:9F2D   8   8   INC $0BD8         ; Increment the player damage latch.
84:9F30   8   8   LDA #$08
84:9F32   8   8   STA $0BD7
84:9F35   8   8   LDA #$0E
84:9F37   8   8   STA $0BAA         ; Choose hurt action $0E.
84:9F3A   8   8   STZ $0BAB
84:9F3D   8   8   LDA $0BCE
84:9F40   8   8   BEQ $84:9F72
84:9F42   8   8   STA $0000
84:9F45   8   8   LDA $1F99
84:9F48   8   8   BIT #$04          ; Body upgrade bit two halves the request, rounded upward.
84:9F4A   8   8   BEQ $84:9F54
84:9F4C   8   8   LSR $0000
84:9F4F   8   8   BCC $84:9F54
84:9F51   8   8   INC $0000         ; An odd request of 31 becomes 16.
84:9F54   8   8   LDA $0BCF
84:9F57   8   8   AND #$7F
84:9F59   8   8   SEC
84:9F5A   8   8   SBC $0000         ; Subtract from health without its pending bit.
84:9F5D   8   8   STA $0BCF
84:9F60   8   8   BEQ $84:9F64
84:9F62   8   8   BPL $84:9F72      ; A positive remainder keeps the hurt action.
84:9F64   8   8   STZ $0BCF
84:9F67   8   8   LDA #$0C
84:9F69   8   8   STA $0BAA         ; Zero or negative remainder selects death action $0C.
84:9F6C   8   8   STA $0C12
84:9F6F   8   8   STZ $0BAB
84:9F72   8   8   LDA #$80
84:9F74   8   8   TSB $0BCF         ; Mark the new health byte pending even if HP reached zero.
84:9F77   8   8   PLP
```

### 84:9F78

Damage return.

```asm
; Source    M   X   Instruction       Interpretation
84:9F78   8  16   RTL               ; Caller status restored.
```

### 81:9E04

Known player descriptor writer in x1-service-849a24. Other poses can select other boxes.

```asm
; Source    M   X   Instruction       Interpretation
81:9E04   8   8   REP #$20
81:9E06  16   8   LDA #$A552
81:9E09  16   8   STA $20           ; The probes use this real descriptor to test inclusive edges.
81:9E0B  16   8   SEP #$20
81:9E0D   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-1b.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-25.md`
- `docs/parity/native-code/x1/x1-shared-82bbd1.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/native-code/x1/x1-service-849a24.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp.Bosses.X1/BeeBladerMotion.cs`
- `XSharp.Tests/IntroBeeBladerTests.cs`
- `tools/parity/test_x1_control_transfers.py`

## Open questions

- Regression case. On tick four only mask three admits. With a full small pool all three draws and the command still occur. For a player using $86:A552 check inclusive X distance 46 and relative Y from minus 11 through 33. At 31 HP the unarmored path kills. At 32 HP it leaves one and action $0E. Body protection shifts that boundary to 16 and 17.
- BeeBladerMotion.WreckExplosion matches the two periods and displacement masks, although its comment cites Rev 1. BeeBlader.OnThink calls player.Die on the matching managed crash condition. This skips the native raw-damage and armor calculation. The 32-HP and armor fixtures expose a policy difference under synthetic conditions. Check whether the introductory stage can supply those conditions without nonstandard inventory.
- The tests isolate terrain and platform calls when checking ordering. Record the two actual contact bytes, pre-bounce velocity, sampled HP and presentation timing during both introductory encounters. No corresponding X2 or X3 encounter is assumed.
