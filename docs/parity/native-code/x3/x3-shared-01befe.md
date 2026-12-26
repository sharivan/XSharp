# X3 — Charged Tornado Fang graphics clock, reflection and slot release

$01:BEFE (headerless file offset $00BEFE). Player weapon $17. The sustain gate through $01:BEFB is retained in x3-tornado-fang. Its continuation produces an upload on each even age. A separate entry $01:BF1B implements routine four, reached here through actual receiver response $80. That path changes the animation and sends the drill back against its facing while retaining the last collision rectangle. D points to the drill, DBR $06 and both widths are eight on dispatcher entry.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Drill D | +$01 | 2 | Main mode four and local initialization latch zero or one. A zero visibility result leads to mode $0A. | `01:BF1B`, `01:BF1F`, `01:BF41`, `01:BF43` |
| Drill D | +$0E | 1 | Previous camera result on entry to the flight check. | `01:BF3B`, `01:BF4E` |
| Drill D | +$1A | 4 | Horizontal and upward velocities in signed 8.8. | `01:BF26`, `01:BF2C`, `01:BF4A` |
| Drill D | +$1E | 2 | Vertical and horizontal accelerations in subpixels. | `01:BF31`, `01:BF4A` |
| Drill D | +$37 | 1 | Sustain age. The low bit gates graphics and every 64th age can incur a debit before entry. | `01:BF00`, `01:BF04` |
| Drill D | +$3A | 1 | Post-incremented on even sustain visits. The old low two bits choose the phase. | `01:BF06`, `01:BF08`, `01:BF0A` |
| Low WRAM | $0A0D | 1 | Occupied player weapon count. | `01:BF52` |
| Low WRAM | $0A55 | 1 | Charged drill count installed at initialization. | `01:BF55` |
| Low WRAM | $0A9C | 1 | Player reservation count at player +$C4. | `01:BF58` |
| Low WRAM | $1F35 | 1 | Nonzero requests a late weapon traversal. | `01:BF5B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:BF12` | `2F 87 00` | encoded | `00:872F` | `01:BF11` | Queue one phase. |
| `01:BF18` | `36 D6 02` | encoded | `02:D636` | `01:BF17` | Attached camera test. |
| `01:BF29` | `A4 8C 01` | encoded | `01:8CA4` | `01:BF28` | Horizontal orientation. |
| `01:BF38` | `67 B9 04` | encoded | `04:B967` | `01:BF37` | Set detached animation. |
| `01:BF47` | `4A B9 04` | encoded | `04:B94A` | `01:BF46` | Advance animation. |
| `01:BF4B` | `F8 D6 02` | encoded | `02:D6F8` | `01:BF4A` | Gravity then movement. |
| `01:BF4F` | `36 D6 02` | encoded | `02:D636` | `01:BF4E` | Detached camera test. |
| `01:BF5F` | `33 D9 02` | encoded | `02:D933` | `01:BF5E` | Weapon reset. |
| `06:97FF` | `61 9A` | `06` | `06:9A61` | `01:BF11` | $00:872F resolves Y=$52 for phase 0. |
| `06:9801` | `70 9A` | `06` | `06:9A70` | `01:BF11` | $00:872F resolves Y=$54 for phase 1. |
| `06:9803` | `7F 9A` | `06` | `06:9A7F` | `01:BF11` | $00:872F resolves Y=$56 for phase 2. |
| `06:9805` | `8E 9A` | `06` | `06:9A8E` | `01:BF11` | $00:872F resolves Y=$58 for phase 3. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:BEFE

Attached upload phase and area tail

```asm
; Source    M   X   Instruction       Interpretation
01:BEFE   8   8   SEP #$10          ; After the $C030 shape update, force byte indices.
01:BF00   8   8   LDA $37
01:BF02   8   8   AND #$01
01:BF04   8   8   BNE $01:BF15      ; Odd age retains the previous request phase.
01:BF06   8   8   LDA $3A
01:BF08   8   8   INC $3A           ; Increment the byte clock but keep its old value in A.
01:BF0A   8   8   AND #$03
01:BF0C   8   8   CLC
01:BF0D   8   8   ADC #$29          ; Add $29 after masking two bits, then double for a byte displacement $52,$54,$56 or $58.
01:BF0F   8   8   ASL A
01:BF10   8   8   TAY
01:BF11   8   8   JSL $00872F       ; The bank-$06 directory supplies two transfer commands per selected row.
01:BF15   8   8   SEP #$20
01:BF17   8   8   JML $02D636       ; The shared camera tail publishes visibility after handling any request.
```

### 01:BF1B

Initialize the reflected arc

```asm
; Source    M   X   Instruction       Interpretation
01:BF1B   8   8   LDA $02           ; The common $04:CFEF response set main mode four and cleared +$02. Later visits bypass this initialization.
01:BF1D   8   8   BNE $01:BF3B
01:BF1F   8   8   INC $02
01:BF21   8   8   REP #$20
01:BF23  16   8   LDA #$0300        ; Store upward speed +768 before applying gravity.
01:BF26  16   8   STA $1C
01:BF28  16   8   JSL $018CA4       ; $018CA4 negates the same word on bit six. The horizontal velocity is +768 facing left and −768 facing right.
01:BF2C  16   8   STA $1A
01:BF2E  16   8   LDA #$0040
01:BF31  16   8   STA $1E           ; Store $0040 across +$1E and +$1F. This subtracts 64 from upward speed and zero from horizontal speed.
01:BF33  16   8   SEP #$20
01:BF35   8   8   LDA #$0E
01:BF37   8   8   JSL $04B967       ; Set selector $0E on sheet $13. There is no new call to $C030 and +$20 stays unchanged.
```

### 01:BF3B

Prior visibility gates detached motion

```asm
; Source    M   X   Instruction       Interpretation
01:BF3B   8   8   LDA $0E           ; A zero from the previous area check terminates before further animation or displacement.
01:BF3D   8   8   BNE $01:BF46
01:BF3F   8   8   LDA #$0A
01:BF41   8   8   STA $01
01:BF43   8   8   STZ $02           ; Reset the local latch and return with main routine $0A.
01:BF45   8   8   RTL
```

### 01:BF46

Advance the detached projectile

```asm
; Source    M   X   Instruction       Interpretation
01:BF46   8   8   JSL $04B94A       ; Advance the animation even on the initialization visit.
01:BF4A   8   8   JSL $02D6F8       ; Subtract gravity before moving. Upward speed is 704 on step one, zero on 12 and −64 on 13.
01:BF4E   8   8   JML $02D636       ; No further input, energy, attachment or phase checks while in mode four.
```

### 01:BF52

Release four independent counters

```asm
; Source    M   X   Instruction       Interpretation
01:BF52   8   8   DEC $0A0D         ; Decrement once per cleanup dispatch. The caller must have reserved a slot.
01:BF55   8   8   DEC $0A55         ; The initialization path at $BE96 incremented this count.
01:BF58   8   8   DEC $0A9C         ; Balance the charged reservation at $04:B814.
01:BF5B   8   8   DEC $1F35         ; Remove the ordering request installed at $BE99.
01:BF5E   8   8   JML $02D933       ; The shared reset clears the active header. It leaves some stale fields including the descriptor word.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-tornado-fang.md`
- `docs/parity/native-code/x3/x3-shared-04b7c5.md`
- `docs/parity/native-code/x3/x3-shared-01af4a.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `docs/parity/native-code/x3/x3-service-018000.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-actor-hanging-rock.md`
- `docs/parity/native-code/x3/x3-actor-3c.md`
- `XSharp/Engine/Entities/Weapons/X3TornadoFangWeapon.cs`
- `XSharp/Engine/Players/X3TornadoFangControl.cs`
- `XSharp/Engine/NativeTornadoFang.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HangingRock.cs`
- `XSharp.Tests/X3TornadoFangTests.cs`

## Open questions

- Regression. test_x3_bank01_successors uses the stage $01 floor, selection $10, equipment $02, one idle update and a continuous Shot press from visit 1 through 206. The initial ordinary shot leaves $1FC9=$DB00. Charge stage eight appears at 141. On 142 the prepass admits $17 and both weapon passes run. $09EF=$31, $0A09=$CE45 and the second pass reaches age one. On 143,145,147,149 the four phases request two 96-byte blocks apiece at VRAM words $6520 and $6620. Phase two ends exactly at source bank end. At 205 age 64 leaves $D800. A forced bad header still debits there. A missing held bit prevents the debit. Release at 207 leaves counters until 208.
- A separate shortened setup supplies charged stock and places the gun beside original subtype-zero receivers. The real $3C:AA18 and $01:CDF5 initializers give row eight, five HP and shapes $C59E and $C624. Their scans call $04:CB74. $04:CFF1 writes mode four through horizontal center distances 27 and 28 respectively. One pixel farther stays attached. Both directions retain $BAEE in the tested pose. With a centered camera, initial distance 25 and no further actor passes, facing left loses visibility at detached step 45 and facing right at 46. Cleanup follows two visits later. No controller route to these exact placements is inferred.
- Historical XSharp 62966228. The spawn Step accounts for age one. HangingRock.OnTakeDamage calls Reflect for ID $17. X3TornadoFangWeapon.Reflect sets a deadline on a charged drill, while X3ChargedTornadoFangControl.Detach sets horizontal speed along the facing direction. Compare both paths independently with the observed reversal. See native_fang_ricochet. The test omits rendering, the art transfer consumer and additional hits during detached flight.
