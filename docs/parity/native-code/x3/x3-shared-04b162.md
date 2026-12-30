# X3 — Player gravity latch and post-movement wall dust use the same water comparison

$04:B162 (headerless file offset $023162). The player prepass changes +$1E only on a nonzero water line unequal to integer player Y. The wall effect at $04:B3C4 (file $0233C4) rechecks the line after movement. Here line zero or equality permits the effect. Dust needs a free small slot before a single random draw. D=$09D8, DBR=$06, M8/X8 and binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F40 | 2 | Unsigned dynamic line, zero disables comparison. | `04:B176`, `04:B179` |
| Player $09D8 | +$08 | 2 | Y before and after integration. | `04:B17B`, `04:B406` |
| Player $09D8 | +$1E | 1 | Conditional gravity byte. | `04:B16F` |
| Player $09D8 | +$77 | 1 | Remaining hold after movement preparation. | `04:8A19`, `04:8A1D`, `04:B3D6` |
| Player $09D8 | +$4D | 2 | Retained side. High byte bit six chooses positive X offset. | `04:B41B` |
| Player $09D8 | +$AF | 1 | Current $31 terrain sample bit. | `04:B3D0`, `04:B3D2` |
| Low WRAM | $09CC | 1 | Global logic counter, divisible by four for allocation. | `04:B3DA`, `04:B3DD` |
| Low WRAM | $09D6 | 2 | Random state changes after allocation. | `04:BE38`, `04:BE43`, `04:BE4A` |
| Small slot | +$05 | 2 | Integer X after side offset and jitter. | `04:B427`, `04:B429` |
| Small slot | +$08 | 2 | Integer Y plus 12. | `04:B40B` |
| Small slot | +$0A | 2 | ID $10 and argument $0D. | `04:B3F3`, `04:B3F8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:801E` | `62 B1` | `04` | `04:B162` | `04:801D` | Gravity selection. |
| `04:8021` | `A8 B1` | `04` | `04:B1A8` | `04:8020` | Next terrain test. |
| `04:B167` | `74 B1` | `04` | `04:B174` | `04:B166` | Line comparison. |
| `04:8A24` | `71 B8` | `04` | `04:B871` | `04:8A23` | Movement. |
| `04:8A27` | `C4 B3` | `04` | `04:B3C4` | `04:8A26` | Dust tail. |
| `04:B3E2` | `74 B1` | `04` | `04:B174` | `04:B3E1` | Repeat line comparison. |
| `04:B3E9` | `59 D8 02` | encoded | `02:D859` | `04:B3E8` | Small slot. |
| `04:B40F` | `35 BE 04` | encoded | `04:BE35` | `04:B40E` | Random jitter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:801B

Before local terrain and input work.

```asm
; Source    M   X   Instruction       Interpretation
04:801B   8   8   STA $8A
04:801D   8   8   JSR $B162         ; Gravity selection precedes the separate terrain marker probe.
04:8020   8   8   JSR $B1A8
```

### 04:B162

Default to dry gravity.

```asm
; Source    M   X   Instruction       Interpretation
04:B162   8   8   REP #$20
04:B164  16   8   LDX #$40          ; X remains a byte, initialized to 64.
04:B166  16   8   JSR $B174         ; Call with M16. The service returns M8.
```

### 04:B169

Conditional update.

```asm
; Source    M   X   Instruction       Interpretation
04:B169   8   8   BEQ $04:B171      ; Zero line and equality both leave the old byte intact.
04:B16B   8   8   BCS $04:B16F      ; Unsigned line greater than Y selects 64.
04:B16D   8   8   LDX #$20          ; Line strictly below the Y value selects 32.
04:B16F   8   8   STX $1E
04:B171   8   8   SEP #$20
04:B173   8   8   RTS               ; M8/X8. B:A is the line word. X is the selected candidate, including 64 on a skipped write. Loading 32 replaces N/Z on that path.
```

### 04:B174

Shared comparison.

```asm
; Source    M   X   Instruction       Interpretation
04:B174   8   8   REP #$20          ; The gravity caller already has M16. Dust arrives with M8.
04:B176  16   8   LDA $1F40
04:B179  16   8   BEQ $04:B17D      ; For line zero return Z=1 without changing carry.
04:B17B  16   8   CMP $08           ; Otherwise compare unsigned words, preserving C and Z through SEP.
04:B17D  16   8   SEP #$20
04:B17F   8   8   RTS
```

### 04:8A11

The caller restores speed before testing the hold.

```asm
; Source    M   X   Instruction       Interpretation
04:8A11   8   8   LDA $61
04:8A13   8   8   STA $1C
04:8A15   8   8   LDA $62
04:8A17   8   8   STA $1D
04:8A19   8   8   LDA $77
04:8A1B   8   8   BEQ $04:8A23
04:8A1D   8   8   DEC $77           ; An old value one still suppresses vertical motion but becomes zero for the dust gate.
04:8A1F   8   8   STZ $1C
04:8A21   8   8   STZ $1D
04:8A23   8   8   JSR $B871         ; Integrate the pair before sampling either coordinate for the effect.
04:8A26   8   8   JMP $B3C4         ; The worker returns via RTS to the enclosing slide call.
```

### 04:B3C4

Gate dust before allocating.

```asm
; Source    M   X   Instruction       Interpretation
04:B3C4   8   8   LDA $70
04:B3C6   8   8   BIT #$01
04:B3C8   8   8   BNE $04:B42C      ; Reject +$70 bit zero.
04:B3CA   8   8   LDA $AC
04:B3CC   8   8   BIT #$08
04:B3CE   8   8   BNE $04:B42C      ; Reject +$AC bit three.
04:B3D0   8   8   LDA $AF
04:B3D2   8   8   BIT #$01
04:B3D4   8   8   BNE $04:B42C      ; Reject the current +$AF bit from terrain $31.
04:B3D6   8   8   LDA $77
04:B3D8   8   8   BNE $04:B42C      ; Any remaining hold suppresses the request.
04:B3DA   8   8   LDA $09CC
04:B3DD   8   8   BIT #$03
04:B3DF   8   8   BNE $04:B42C      ; Only the low two global clock bits matter.
04:B3E1   8   8   JSR $B174
04:B3E4   8   8   BEQ $04:B3E8      ; Zero and equal lines allow the request.
04:B3E6   8   8   BCC $04:B42C      ; Only a nonzero line strictly less than Y rejects.
04:B3E8   8   8   JSL $02D859       ; Allocation widens X. Exhaustion skips the draw.
```

### 04:B3EC

Publish a single $10/$0D record.

```asm
; Source    M   X   Instruction       Interpretation
04:B3EC   8  16   BNE $04:B42C
04:B3EE   8  16   INC $0000,X
04:B3F1   8  16   LDA #$10
04:B3F3   8  16   STA $000A,X
04:B3F6   8  16   LDA #$0D
04:B3F8   8  16   STA $000B,X       ; Argument $0D.
04:B3FB   8  16   LDA $11
04:B3FD   8  16   AND #$F1
04:B3FF   8  16   ORA #$04
04:B401   8  16   STA $0011,X       ; Replace attribute bits one to three with $04.
04:B404   8  16   REP #$21
04:B406  16  16   LDA $08
04:B408  16  16   ADC #$000C
04:B40B  16  16   STA $0008,X       ; Y equals integrated Y plus twelve, modulo 65536.
04:B40E  16  16   JSL $04BE35       ; Consume one random draw only after reservation.
04:B412  16  16   AND #$0003        ; Use the returned low two bits as unsigned jitter.
04:B415  16  16   STA $0000
04:B418  16  16   LDA #$000C
04:B41B  16  16   BIT $4D           ; Word BIT reads bit six of +$4E into V.
04:B41D  16  16   BVS $04:B422      ; Set gives +12, clear gives minus 12.
04:B41F  16  16   LDA #$FFF4
04:B422  16  16   CLC
04:B423  16  16   ADC $0000
04:B426  16  16   CLC
04:B427  16  16   ADC $05
04:B429  16  16   STA $0005,X       ; Store integrated X plus signed side offset plus jitter.
04:B42C  16  16   SEP #$30          ; All exits restore M8/X8. A, X and arithmetic flags are path dependent. D and DBR survive.
04:B42E   8   8   RTS
```

### 04:BE35

Random state change for the successful request.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35  16  16   PHP
04:BE36  16  16   REP #$20
04:BE38  16  16   LDA $09D6
04:BE3B  16  16   ASL A
04:BE3C  16  16   CLC
04:BE3D  16  16   ADC $09D6         ; Compute the low word of three times the old state.
04:BE40  16  16   XBA
04:BE41  16  16   SEP #$20
04:BE43   8  16   STA $09D7         ; Replace the high seed byte by the high product byte.
04:BE46   8  16   CLC
04:BE47   8  16   ADC $09D6
04:BE4A   8  16   STA $09D6         ; Replace the low seed byte by old low plus new high, modulo 256.
04:BE4D   8  16   PLP               ; Restore the M16/X16 caller status.
```

### 04:BE4E

Random return.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4E  16  16   RTL               ; The caller masks off every bit except the low two.
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04b871.md`
- `docs/parity/native-code/x3/x3-pool-f527-31.md`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x3_wall_effect_dispatch.py`
- `tools/parity/test_x3_catfish_wall_effects.py`
- `docs/parity/native-x3-catfish-wall-effects/README.md`

## Open questions

- Regression. Seed an unusual gravity byte and compare a missing line, equal line and both sides. Gate wall dust by each bit, hold, clock and water. Test both sides and seed progression, a full pool and the visit reducing hold one to zero.
- Player.EmitX1WallDust accounts for global clock, a first eligible hold boundary and a random draw. The other wall branch uses wallSlideFrameCounter at least 11 and a relative period of four. An X3 host taking that second path can miss the native post-decrement opportunity. Check the active physics profile and side latch in a synchronized wall trace.
- The gravity latch is one prepass. Additional motion writers and the host Underwater flag may override or mask any equality difference.
- P04. Heart Tank and Tornado Fang have 55 wall dust admissions with 1,375 occupied states. The X3WallSlideDust path in 999a448e accepts the eighth visit. The camera margin has a separate lifetime difference. At X offset minus 33, $02:D658 clears +$0E without freeing the record. The managed dust requests removal. The 55 observed lifetimes do not cross this margin.
