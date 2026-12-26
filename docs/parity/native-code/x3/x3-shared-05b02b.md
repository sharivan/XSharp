# X3 — Vile Mk-II ram trail, global phase and movement veto

$05:B02B (headerless file offset $02B02B). Wind-up and moving contact each call this routine with byte A and indexes, DBR=$06 and D on Vile’s armor. The movement veto returns from $05:B087 but does not skip the subsequent trail call. A request is eligible whenever the low two bits of $09CB are zero. The test is independent of distance, script progress and +$3C. The shared $02:DF8A factory is covered in x3-service-03cde0. Vile supplies different offsets and a different clock from Buffalo.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09CB | 1 | Scheduler pass byte. A masked zero, including wrap to zero, admits a request. | `00:8108`, `05:B02B`, `05:B02E` |
| Low WRAM | $0000 | 8 | Signed word inputs in order 32, 40, 0, 192. Only the first is direction-adjusted. | `05:B037`, `05:B03D`, `05:B040`, `05:B046` |
| Armor at D | +$03 | 1 | Two for wind-up, four for moving contact and six for impact. | `05:AD7D`, `05:AD9E`, `05:ADC2` |
| Armor at D | +$11 | 1 | Bit six selects the negative trail displacement. | `02:DFB9`, `02:DFBB` |
| Armor at D | +$3C | 1 | Bit zero vetoes motion but not the request. | `05:AD79`, `05:B087` |
| Small effect at X | +$05 | 2 | Integer X plus or minus 32. | `02:DFCE`, `02:DFD0` |
| Small effect at X | +$08 | 2 | Integer Y plus 40. | `02:DFD7`, `02:DFD9` |
| Small effect at X | +$12 | 1 | Priority offset two, independent of the armor and previous slot user. | `02:DFB3` |
| Small effect at X | +$1A | 4 | Signed horizontal and upward speeds. This factory leaves +$1E and +$1F alone. | `02:DFDF`, `02:DFE5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:AD93` | `87 B0` | `05` | `05:B087` | `05:AD92` | Wind-up movement. |
| `05:AD96` | `2B B0` | `05` | `05:B02B` | `05:AD95` | Wind-up trail. |
| `05:ADA5` | `87 B0` | `05` | `05:B087` | `05:ADA4` | Contact movement. |
| `05:ADA8` | `2B B0` | `05` | `05:B02B` | `05:ADA7` | Contact trail. |
| `05:ADAB` | `4F BE 04` | encoded | `04:BE4F` | `05:ADAA` | Subsequent forward probe. |
| `05:B04C` | `8A DF 02` | encoded | `02:DF8A` | `05:B04B` | Shared rising trail factory. |
| `02:DF8D` | `59 D8 02` | encoded | `02:D859` | `02:DF8C` | Small-effects header scan. |
| `02:DFF0` | `67 B9 04` | encoded | `04:B967` | `02:DFEF` | Install timing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:B02B

Conditional factory invocation.

```asm
; Source    M   X   Instruction       Interpretation
05:B02B   8   8   LDA $09CB         ; Read the global scheduler pass byte.
05:B02E   8   8   AND #$03          ; Keep bits zero and one.
05:B030   8   8   BNE $05:B04F      ; For 1, 2 or 3 return A equal to that residue, N=Z=0. C, V, B, X, Y and scratch are unchanged.
05:B032   8   8   REP #$20          ; Use word stores for all four parameters.
05:B034  16   8   LDA #$0020
05:B037  16   8   STA $0000         ; Horizontal distance 32, negated by the factory if facing right.
05:B03A  16   8   LDA #$0028
05:B03D  16   8   STA $0002         ; Downward offset 40.
05:B040  16   8   STZ $0004         ; No horizontal velocity.
05:B043  16   8   LDA #$00C0
05:B046  16   8   STA $0006         ; Upward speed 192/256 pixel per integration.
05:B049  16   8   SEP #$20          ; Pass M8/X8 here, unlike Buffalo’s M16 call.
05:B04B   8   8   JSL $02DF8A       ; Attempt a single small-effect allocation. The prepared words remain even on failure.
05:B04F   8   8   RTS               ; No local counter, retry or check of the product.
```

### 00:8103

Admitted scheduler pass, from the existing main loop analysis.

```asm
; Source    M   X   Instruction       Interpretation
00:8103   8   8   LDA $09CE
00:8106   8   8   BEQ $00:8103      ; While the gate is zero the counter does not progress.
00:8108   8   8   INC $09CB         ; One increment on admission. This need not coincide with every display refresh.
```

### 05:AD6F

Armor ram setup and step two.

```asm
; Source    M   X   Instruction       Interpretation
05:AD6F   8   8   JSL $04BE4F
05:AD73   8   8   BIT #$03          ; Either low terrain bit sets a movement veto.
05:AD75   8   8   BEQ $05:AD7B
05:AD77   8   8   LDA #$01
05:AD79   8   8   TSB $3C           ; Store bit zero independently of timing.
05:AD7B   8   8   LDA #$02
05:AD7D   8   8   STA $03           ; Step two starts with a zero velocity word.
05:AD7F   8   8   STZ $1A
05:AD81   8   8   STZ $1B
05:AD83   8   8   LDA #$03
05:AD85   8   8   STA $1F58
05:AD88   8   8   JSL $04B967
05:AD8C   8   8   LDA #$31
05:AD8E   8   8   JSL $01802B
05:AD92   8   8   JSR $B087         ; Movement can return early.
05:AD95   8   8   JSR $B02B         ; Still test the trail clock on this first visit and subsequent wind-up visits.
05:AD98   8   8   LDA $0F           ; Only now read the script marker.
05:AD9A   8   8   BPL $05:ADA3
05:AD9C   8   8   LDA #$04
05:AD9E   8   8   STA $03           ; A negative marker enters contact step four.
05:ADA0   8   8   JSR $B115
05:ADA3   8   8   RTS
```

### 05:ADA4

Armor ram step four.

```asm
; Source    M   X   Instruction       Interpretation
05:ADA4   8   8   JSR $B087
05:ADA7   8   8   JSR $B02B         ; Test the clock after the movement service.
05:ADAA   8   8   JSL $04BE4F       ; The new forward test follows the trail request.
05:ADAE   8   8   BIT #$03
05:ADB0   8   8   BEQ $05:ADCA      ; No obstruction leaves the phase unchanged.
05:ADB2   8   8   LDA #$32
05:ADB4   8   8   LDX #$02
05:ADB6   8   8   LDY #$01
05:ADB8   8   8   JSL $04D577
05:ADBC   8   8   LDA #$32
05:ADBE   8   8   STA $39           ; Store 50 on the impact path.
05:ADC0   8   8   LDA #$06
05:ADC2   8   8   STA $03           ; Enter step six after the request.
05:ADC4   8   8   LDA #$49
05:ADC6   8   8   JSL $018000
05:ADCA   8   8   RTS
```

### 05:B087

Movement veto.

```asm
; Source    M   X   Instruction       Interpretation
05:B087   8   8   LDA $3C
05:B089   8   8   LSR A             ; Shift bit zero into C.
05:B08A   8   8   BCC $05:B08D
05:B08C   8   8   RTS               ; Skip movement only. Both callers immediately request a trail.
```

### 02:DF8A

Shared allocation and direction test for these inputs.

```asm
; Source    M   X   Instruction       Interpretation
02:DF8A   8   8   REP #$10
02:DF8C   8  16   JSL $02D859       ; First zero activity word among 40 slots at $1818 + 32i.
02:DF90   8  16   BNE $02:DFF4      ; Failure returns via $02:DFF4 with low A=1, X=$18 after truncation, C=1 and Z=0.
02:DF92   8  16   INC $0000,X
02:DF95   8  16   LDA #$10
02:DF97   8  16   STA $000A,X
02:DF9A   8  16   LDA #$01
02:DF9C   8  16   STA $0001,X
02:DF9F   8  16   LDA #$10
02:DFA1   8  16   STA $0002,X       ; Substate $10 advances at $02:F35B.
02:DFA4   8  16   STZ $0003,X
02:DFA7   8  16   LDA #$24
02:DFA9   8  16   STA $0011,X
02:DFAC   8  16   LDA #$17
02:DFAE   8  16   STA $0016,X       ; Group $17.
02:DFB1   8  16   LDA #$02
02:DFB3   8  16   STA $0012,X       ; Explicit priority two. This store is absent from the stationary request at $02:E572.
02:DFB6   8  16   STZ $0018,X
02:DFB9   8  16   LDA $11
02:DFBB   8  16   BIT #$40          ; Use the armor’s bit six, independently of the child’s +$11.
02:DFBD   8  16   REP #$20
02:DFBF  16  16   BEQ $02:DFCA      ; REP preserved Z from BIT.
02:DFC1  16  16   LDA $0000
02:DFC4  16  16   EOR #$FFFF
02:DFC7  16  16   INC A             ; Two’s-complement displacement −32.
02:DFC8  16  16   BRA $02:DFCD
```

### 02:DFCA

Place the trail using the armor position sampled after $05:B087.

```asm
; Source    M   X   Instruction       Interpretation
02:DFCA  16  16   LDA $0000         ; Bit six clear selects +32.
02:DFCD  16  16   CLC
02:DFCE  16  16   ADC $05
02:DFD0  16  16   STA $0005,X       ; Write the integer coordinate, retaining the slot fraction.
02:DFD3  16  16   LDA $0002
02:DFD6  16  16   CLC
02:DFD7  16  16   ADC $08
02:DFD9  16  16   STA $0008,X       ; Integer Y plus 40. C and V from this sum survive the timing installer.
02:DFDC  16  16   LDA $0004
02:DFDF  16  16   STA $001A,X       ; Zero horizontal speed.
02:DFE2  16  16   LDA $0006
02:DFE5  16  16   STA $001C,X       ; Positive $00C0 is subtracted from Y by $02:D78E.
02:DFE8  16  16   PHD
02:DFE9  16  16   TXA
02:DFEA  16  16   TCD               ; Switch D to the allocated effect.
02:DFEB  16  16   SEP #$30
02:DFED   8   8   LDA #$00
02:DFEF   8   8   JSL $04B967       ; Initialize selector zero. Return low A=$80, X=$45 and Y=2.
02:DFF3   8   8   PLD               ; Restore the armor D and set N/Z from that word.
02:DFF4   8   8   SEP #$10          ; Failure enters here with X still wide. Return with both widths eight in either case.
02:DFF6   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-actor-63.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `docs/parity/native-code/x3/x3-shared-0086f5.md`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp.Tests/VileMkIITests.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3MovementTrail.cs`

## Open questions

- Regression. Set the movement veto and test both armor calls on pass $FC with each facing. Try a full pool and then a free slot at $FD. Failure leaves the four argument words and the next call does not retry. A free slot on pass zero uses the next admitted request.
- VileMkIIControl’s Ram step accelerates and checks fixed room limits. Neither that step nor the reviewed VileMkII adapter emits this pass-gated rising effect. The managed flame trail is a separate effect. Track native $09CB, +$3C, actual coordinates and small-slot pressure across wind-up and obstruction before deciding how the engine should schedule this request.
