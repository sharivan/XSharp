# X3 — Charged drill admission, first-free debris and command order

$01:AF4A (headerless file offset $00AF4A). The X3 charged Tornado Fang sustain entry adds two player actions to the cancellation test shared with weapon $11. A cancellation increments a byte once and bypasses aging. A successful test lets the age debit run even if the later pose check fails. Separately, the contact counter controls $01:C046 (file $00C046), which issues a command only after securing a free effect record. D points to the weapon throughout, DBR=$06, M8/X8, decimal clear. This extends the previous attachment and contact analysis without repeating its image and box tables.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player | $09DA | 1 | Action checked before the ordinary sustain guard. | `01:AF4A`, `01:AF4F`, `01:AF53` |
| Player | $0A09 | 2 | Required pose word after payment. | `01:BECA`, `01:BECD` |
| Weapon D | +$3E | 1 | Cancellation count. No double increment when the early guard fires. | `01:AF59`, `01:AF55` |
| Weapon D | +$37 | 1 | Age before the pose test. | `01:BEBA`, `01:BEBE` |
| Weapon D | +$3B | 1 | Contacts modulo 256. Every sixteenth contact attempts debris. | `01:BFEC`, `01:BFF0`, `01:BFF4` |
| Effect X | +$00 | 3 | Activity $88 and two clear state bytes. | `01:C053`, `01:C069`, `01:C06C` |
| Effect X | +$0A | 2 | Selector and subtype. | `01:C058`, `01:C05D` |
| Effect X | +$11 | 1 | Reversed orientation with bits 4 and 5 forced. | `01:C060`, `01:C066` |
| Effect X | +$18 | 1 | Inherited byte. | `01:C06F`, `01:C071` |
| Effect X | +$05 | 2 | Wrapped oriented integer X. | `01:C07E`, `01:C080` |
| Effect X | +$08 | 2 | Wrapped integer Y. | `01:C083`, `01:C089` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:BEB5` | `4A AF 01` | encoded | `01:AF4A` | `01:BEB4` | Long guard. |
| `01:BEC5` | `56 A5 04` | encoded | `04:A556` | `01:BEC4` | Periodic debit. |
| `01:AF56` | `5D AF` | `01` | `01:AF5D` | `01:AF55` | Shared guard. |
| `01:BFF5` | `46 C0` | `01` | `01:C046` | `01:BFF4` | Debris attempt. |
| `01:C04C` | `59 D8 02` | encoded | `02:D859` | `01:C04B` | Word-tested pool. |
| `01:C07A` | `A4 8C 01` | encoded | `01:8CA4` | `01:C079` | Oriented displacement. |
| `01:C090` | `2B 80 01` | encoded | `01:802B` | `01:C08F` | Command ring. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:BEB4

Existing sustain order, including the post-debit word test.

```asm
; Source    M   X   Instruction       Interpretation
01:BEB4   8   8   JSL $01AF4A       ; Check the extended guard.
01:BEB8   8   8   BCS $01:BEEE      ; Set carry discards this visit before age or debit.
01:BEBA   8   8   INC $37
01:BEBC   8   8   LDA $37
01:BEBE   8   8   AND #$3F          ; Incremented ages $40, $80, $C0 and zero request payment.
01:BEC0   8   8   BNE $01:BEC8
01:BEC2   8   8   LDA #$04
01:BEC4   8   8   JSL $04A556       ; Mode four reaches the existing debit path with this selection. No conditional branch on its return carry.
01:BEC8   8   8   REP #$20
01:BECA  16   8   LDA $0A09
01:BECD  16   8   CMP #$CE45
01:BED0  16   8   SEP #$20
01:BED2   8   8   BNE $01:BEEE      ; A mismatched word still calls for cleanup after any payment.
```

### 01:BEEE

Shared rejection.

```asm
; Source    M   X   Instruction       Interpretation
01:BEEE   8   8   LDA #$0A
01:BEF0   8   8   STA $01           ; Write phase $0A. This does not itself free the actor.
01:BEF2   8   8   RTL
```

### 01:AF4A

Two extra action exclusions precede the shared short-call guard.

```asm
; Source    M   X   Instruction       Interpretation
01:AF4A   8   8   LDA $09DA
01:AF4D   8   8   CMP #$68
01:AF4F   8   8   BEQ $01:AF59      ; $68 cancels without touching X.
01:AF51   8   8   CMP #$6A
01:AF53   8   8   BEQ $01:AF59      ; $6A has the same early exit.
01:AF55   8   8   JSR $AF5D         ; Reuse weapon $11’s short-call guard once. It tests ($1FB9,X & $3FFF) != 0 as two bytes, excludes $2C and $1E and requires $0A0F bit 6. X is the raw byte offset at $0A0B.
01:AF58   8   8   RTL               ; Return that carry. On success A is the held byte, N is its sign and Z is clear from BIT immediate. On failure N/Z describe the increment of +$3E. V, B, Y, D and DBR survive both paths.
```

### 01:AF59

Early exclusion has the same side effect as ordinary cancellation.

```asm
; Source    M   X   Instruction       Interpretation
01:AF59   8   8   INC $3E           ; Increment even at $FF. N/Z record the wrapped result.
01:AF5B   8   8   SEC               ; Set carry independently of wrap. A remains the rejected action.
01:AF5C   8   8   RTL
```

### 01:BFE5

Existing positive contact path.

```asm
; Source    M   X   Instruction       Interpretation
01:BFE5   8   8   INC $0A4F         ; Player contact byte and replacement image are updated regardless of capacity.
01:BFE8   8   8   LDA #$8F
01:BFEA   8   8   STA $17
01:BFEC   8   8   INC $3B           ; Count admitted contacts, independent of age.
01:BFEE   8   8   LDA $3B
01:BFF0   8   8   AND #$0F
01:BFF2   8   8   BNE $01:BFF7      ; Only on low-nibble zero.
01:BFF4   8   8   JSR $C046         ; A failed attempt consumes the opportunity.
01:BFF7   8   8   RTS
```

### 01:C046

Fill one effect record and issue the command in order.

```asm
; Source    M   X   Instruction       Interpretation
01:C046   8   8   PHP               ; Save status. Neither A nor X is saved by the wrapper.
01:C047   8   8   SEP #$20
01:C049   8   8   REP #$10
01:C04B   8  16   JSL $02D859       ; Existing allocator inspects a zero word at +$00 in 40 records from $1818 through $1CF8. Returns M8/X16.
01:C04F   8  16   BNE $01:C093      ; Z clear means exhausted. X=$1D18, A low=1, no command.
01:C051   8  16   LDA #$88
01:C053   8  16   STA $0000,X       ; Claim the selected slot.
01:C056   8  16   LDA #$10
01:C058   8  16   STA $000A,X       ; Effect selector $10.
01:C05B   8  16   LDA #$0B
01:C05D   8  16   STA $000B,X       ; Subtype $0B.
01:C060   8  16   LDA $11
01:C062   8  16   EOR #$40          ; Reverse bit 6 while retaining the other caller bits.
01:C064   8  16   ORA #$30          ; Force both priority bits.
01:C066   8  16   STA $0011,X
01:C069   8  16   STZ $0001,X       ; Initialize the two adjacent state bytes independently.
01:C06C   8  16   STZ $0002,X
01:C06F   8  16   LDA $18
01:C071   8  16   STA $0018,X       ; Copy the caller’s +$18.
01:C074   8  16   REP #$20
01:C076  16  16   LDA #$0004
01:C079  16  16   JSL $018CA4       ; The sign helper uses V from BIT of the caller word at +$10. Set bit 6 of +$11 changes +4 to −4.
01:C07D  16  16   CLC
01:C07E  16  16   ADC $05
01:C080  16  16   STA $0005,X       ; Store integer X only. The reused fraction at +$04 survives.
01:C083  16  16   LDA $08
01:C085  16  16   CLC
01:C086  16  16   ADC #$FFFC
01:C089  16  16   STA $0008,X       ; Always four pixels up, also leaving +$07 untouched.
01:C08C  16  16   LDA #$0045
01:C08F  16  16   JSL $01802B       ; Send command $45 with zero argument. The shared writer saves word indices before narrowing and advances $09D3 by two modulo 32.
01:C093  16  16   PLP               ; Recover entry P. Under X8 this truncates X to the slot low byte or $18 on failure. Y, D and DBR survive.
```

### 01:C094

Return to the contact handler.

```asm
; Source    M   X   Instruction       Interpretation
01:C094   8   8   RTS               ; No success carry. The caller returns immediately.
```

## Sources

- `docs/parity/native-code/x3/x3-tornado-fang.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-0e.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-11.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-pool-f527-21.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `XSharp/Engine/Players/X3TornadoFangControl.cs`
- `XSharp/Engine/Entities/Weapons/X3TornadoFangWeapon.cs`
- `XSharp/Engine/Entities/Effects/X3DrillDebris.cs`

## Open questions

- Regression. Vary the action, held bit and low 14 energy bits. Wrap +$3E and confirm the early exclusions preserve X. With selection $10, age 63 and an invalid pose, $D000 becomes $CD00 while $C001 saturates to $C000. Exercise contact 15, contact 16 and wrap with stale fractions, a nonzero high occupancy byte, the last free slot and a full pool.
- X3ChargedTornadoFangControl.Step matches the low-six and low-four timing tests and records debit before missing-pose retirement. X3TornadoFangWeapon emits the same offset and issues $45 after spawn. X3DrillDebris reapplies native fractions. Verify the broader HoldsFiringPose exclusions, the independent entity ceiling, and a frame with both requests. The host calls EmitDebris before DebitTornadoFang whereas the sustained CPU path pays before testing contact.
- The contact probe supplies an admitted map result. Terrain and receiver classification, player-action names and actual simultaneous requests still require a synchronized gameplay trace.
