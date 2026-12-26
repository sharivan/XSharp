# X3 — Drill Waying range, shared draw queues and contact on a full queue

$02:D5DA (headerless file offset $0155DA). All six reviewed JSL sites pass B:A=$0140 with byte A and indexes and D on the current projectile. DBR=$06 supplies the low WRAM mirror. Only the low margin m survives. In binary arithmetic, each unsigned word (position − camera + m) modulo 65536 must be below 256 + 2m. Both axes use $0004, even though $0002 holds a shorter limit. For m=64 the ordinary signed interval is [−64,320) on each axis. Rejection clears +$0E and returns C=1. Acceptance stores $81 before the queue capacity test. Thus $81 can enable the later hub contact checks even if the pointer was dropped. No lifetime or screen-pixel conclusion follows from that byte.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Zero-extended low margin. | `02:D5DF`, `02:D5F8`, `02:D607` |
| Low WRAM | $0002 | 2 | 224 + twice the margin, computed but unused on this route. | `02:D5E7` |
| Low WRAM | $0004 | 2 | 256 + twice the margin. Both axes use this threshold. | `02:D5EE`, `02:D5FB`, `02:D60A` |
| Low WRAM | $1E5D | 2 | Camera X integer. | `02:D5F4` |
| Low WRAM | $1E60 | 2 | Camera Y integer. | `02:D603` |
| Part at D | +$05 | 2 | World X integer before the part’s next movement. | `02:D5F2` |
| Part at D | +$08 | 2 | World Y integer. | `02:D601` |
| Part at D | +$0E | 1 | Range marker. Either $00 or $81 at this exit, independently of a full queue. | `02:D633`, `02:D65F`, `04:CB3A`, `04:CB82` |
| Part at D | +$12 | 1 | Priority. The hub uses six, the bit and shaft eight. | `08:C2AD`, `08:C2D5`, `08:C2FE`, `02:D663` |
| Part at D | +$3C | 2 | Base pointer used for the redraw gate. | `08:C74B`, `08:C74D` |
| Low WRAM | $00EC | 2 | Two independent byte counts, hub then bit/shaft. Each saturates at 32 on ordinary appends. | `02:D6CE`, `02:D6DF`, `02:D6E3`, `02:D6F4` |
| Low WRAM | $0800 | 64 | Up to 32 hub-priority addresses, little-endian. | `02:D6DA` |
| Low WRAM | $0840 | 64 | Up to 32 bit/shaft-priority addresses, little-endian. | `02:D6EF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Offset zero, queue $0740. |
| `02:D66E` | `A4 D6` | `02` | `02:D6A4` | `02:D669` | Offset two, queue $0780. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Offset four, queue $07C0. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Offset six, hub queue. |
| `02:D674` | `E3 D6` | `02` | `02:D6E3` | `02:D669` | Offset eight, bit and shaft queue. |
| `02:D676` | `7A D6` | `02` | `02:D67A` | `02:D669` | Offset $0A, including negative priorities, queue $0700. |
| `02:D678` | `8E D6` | `02` | `02:D68E` | `02:D669` | Offset $0C, return only. |
| `08:C562` | `6A C5` | `08` | `08:C56A` | `08:C53E` | Initial shaft. |
| `08:C564` | `95 C5` | `08` | `08:C595` | `08:C53E` | Held shaft. |
| `08:C566` | `9F C5` | `08` | `08:C59F` | `08:C53E` | Extending shaft. |
| `08:C568` | `D9 C5` | `08` | `08:C5D9` | `08:C53E` | Broken shaft, submit conditionally after the burst. |
| `08:C36D` | `DA D5 02` | encoded | `02:D5DA` | `08:C36C` | Hub passes margin $40. |
| `08:C436` | `DA D5 02` | encoded | `02:D5DA` | `08:C435` | Bit passes margin $40. |
| `08:C570` | `DA D5 02` | encoded | `02:D5DA` | `08:C56F` | Shaft at rest passes margin $40. |
| `08:C59B` | `DA D5 02` | encoded | `02:D5DA` | `08:C59A` | Shaft holding passes margin $40. |
| `08:C5A5` | `DA D5 02` | encoded | `02:D5DA` | `08:C5A4` | Shaft extension passes margin $40. |
| `08:C75D` | `DA D5 02` | encoded | `02:D5DA` | `08:C75C` | Signal-one redraw passes margin $40. |
| `08:C608` | `49 C7` | `08` | `08:C749` | `08:C607` | Conditional redraw helper. |
| `08:C376` | `31 CB 04` | encoded | `04:CB31` | `08:C375` | Player contact after movement. |
| `08:C386` | `74 CB 04` | encoded | `04:CB74` | `08:C385` | Weapon contact after movement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D5DA

Normalize the input, store two limits and use the longer one twice.

```asm
; Source    M   X   Instruction       Interpretation
02:D5DA   8   8   REP #$20          ; Widen A. B is initially one at these six sites.
02:D5DC  16   8   AND #$00FF        ; Discard B. Incoming carry is not used.
02:D5DF  16   8   STA $0000         ; m in scratch word zero.
02:D5E2  16   8   ASL A
02:D5E3  16   8   CLC
02:D5E4  16   8   ADC #$00E0        ; Add 224 to twice the low byte.
02:D5E7  16   8   STA $0002         ; For $40 this produces $0160. Neither compare below reads this word.
02:D5EA  16   8   CLC
02:D5EB  16   8   ADC #$0020        ; Add another 32.
02:D5EE  16   8   STA $0004         ; For $40 the shared threshold is $0180.
02:D5F1  16   8   SEC
02:D5F2  16   8   LDA $05           ; Use only the integer position, not +$04.
02:D5F4  16   8   SBC $1E5D         ; Subtract camera X.
02:D5F7  16   8   CLC               ; Do not include the subtraction carry in the bias.
02:D5F8  16   8   ADC $0000
02:D5FB  16   8   CMP $0004         ; Unsigned comparison of the wrapped sum.
02:D5FE  16   8   BCS $02:D631      ; Reject X at or above the threshold. Y is not examined.
02:D600  16   8   SEC
02:D601  16   8   LDA $08           ; The second integer coordinate is at +$08.
02:D603  16   8   SBC $1E60         ; Subtract camera Y.
02:D606  16   8   CLC
02:D607  16   8   ADC $0000
02:D60A  16   8   CMP $0004         ; Use $0004 again, allowing the extra 32 lines.
02:D60D  16   8   BCC $02:D65B      ; Strictly below the limit enters the common submission route.
02:D60F  16   8   BRA $02:D631      ; Otherwise take the same exit as an X rejection.
```

### 02:D631

Rejected coordinate.

```asm
; Source    M   X   Instruction       Interpretation
02:D631  16   8   SEP #$20          ; Narrow A without changing the comparison flags.
02:D633   8   8   STZ $0E           ; Clear only the submission byte, retaining +$0F.
02:D635   8   8   RTL               ; Return with C set, N/Z from the rejecting CMP and A low from the rejected sum. X and Y are unchanged.
```

### 02:D65B

Accepted coordinates enter the shared queue selector.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set the visibility marker before checking capacity.
02:D661   8   8   SEP #$30          ; Force byte registers for the priority table.
02:D663   8   8   LDX $12           ; Priority is a byte displacement, not an ordinal.
02:D665   8   8   BPL $02:D669      ; Use any nonnegative displacement as supplied.
02:D667   8   8   LDX #$0A          ; Replace a negative priority with offset $0A.
02:D669   8   8   JMP ($D66C,X)     ; Tail-dispatch through PBR. No local bound or evenness test exists.
```

### 02:D68E

The $0C priority has a separate no-append exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D68E   8   8   RTL               ; Return directly with +$0E still set.
```

### 02:D6CE

Queue for the hub.

```asm
; Source    M   X   Instruction       Interpretation
02:D6CE   8   8   LDA $00EC         ; Read the count at $00EC.
02:D6D1   8   8   CMP #$20
02:D6D3   8   8   BCS $02:D6E2      ; On count >=32 keep +$0E=$81. RTL returns C set and N/Z from CMP.
02:D6D5   8   8   ASL A             ; Double an index below 32. This always clears C.
02:D6D6   8   8   TAX
02:D6D7   8   8   REP #$20
02:D6D9  16   8   TDC               ; Read the current 16-bit D, not the object’s X coordinate.
02:D6DA  16   8   STA $0800,X       ; Write the slot address at $0800 + old count × 2.
02:D6DD  16   8   SEP #$20
02:D6DF   8   8   INC $00EC         ; Increase the count after the store. N and Z are both clear for results 1 through 32.
02:D6E2   8   8   RTL               ; On success B:A holds D, X is the doubled old count and C is clear. Y is preserved.
```

### 02:D6E3

Queue for the bit and shaft.

```asm
; Source    M   X   Instruction       Interpretation
02:D6E3   8   8   LDA $00ED         ; Read the count at $00ED.
02:D6E6   8   8   CMP #$20
02:D6E8   8   8   BCS $02:D6F7      ; On count >=32 keep +$0E=$81. RTL returns C set and N/Z from CMP.
02:D6EA   8   8   ASL A             ; Double an index below 32. This always clears C.
02:D6EB   8   8   TAX
02:D6EC   8   8   REP #$20
02:D6EE  16   8   TDC               ; Read the current 16-bit D, not the object’s X coordinate.
02:D6EF  16   8   STA $0840,X       ; Write the slot address at $0840 + old count × 2.
02:D6F2  16   8   SEP #$20
02:D6F4   8   8   INC $00ED         ; Increase the count after the store. N and Z are both clear for results 1 through 32.
02:D6F7   8   8   RTL               ; On success B:A holds D, X is the doubled old count and C is clear. Y is preserved.
```

### 08:C2AB

Hub priority at initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:C2AB   8   8   LDA #$06
08:C2AD   8   8   STA $12           ; Store byte displacement $06 in this part’s +$12.
```

### 08:C2D3

Bit priority at initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:C2D3   8   8   LDA #$08
08:C2D5   8   8   STA $12           ; Store byte displacement $08 in this part’s +$12.
```

### 08:C2FC

Shaft priority at initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:C2FC   8   8   LDA #$08
08:C2FE   8   8   STA $12           ; Store byte displacement $08 in this part’s +$12.
```

### 08:C367

The hub stores its marker before the state-specific movement.

```asm
; Source    M   X   Instruction       Interpretation
08:C367   8   8   LDA #$01
08:C369   8   8   XBA               ; Transfer one into B.
08:C36A   8   8   LDA #$40          ; Set low margin 64.
08:C36C   8   8   JSL $02D5DA       ; The return carry is not used to decide whether movement runs.
08:C370   8   8   LDX $03
08:C372   8   8   JSR ($C39D,X)     ; Dispatch the phase before the player test.
08:C375   8   8   JSL $04CB31       ; Player contact reads +$0E.
08:C379   8   8   LDA $10
08:C37B   8   8   TSB $11
08:C37D   8   8   JSL $02E13F
08:C381   8   8   LDA $11
08:C383   8   8   STA $10
08:C385   8   8   JSL $04CB74       ; Weapon scanning also checks +$0E after its other gates.
```

### 04:CB3A

Player contact after the HP check.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Reject when the byte is zero. There is no queue count read here.
```

### 04:CB82

Weapon contact after HP and immunity.

```asm
; Source    M   X   Instruction       Interpretation
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; If zero bypass the entire scan.
04:CB86   8  16   LDX #$10D8
```

### 08:C430

Bit handling.

```asm
; Source    M   X   Instruction       Interpretation
08:C430   8   8   LDA #$01
08:C432   8   8   XBA
08:C433   8   8   LDA #$40
08:C435   8   8   JSL $02D5DA       ; Use $0140 before the phase read.
08:C439   8   8   LDA $03
08:C43B   8   8   CMP #$06
08:C43D   8   8   BEQ $08:C443      ; Phase six skips the animation call, independently of the submission result.
08:C43F   8   8   JSL $04B94A
08:C443   8   8   LDX $03
08:C445   8   8   JSR ($C464,X)
```

### 08:C53C

Shaft substeps.

```asm
; Source    M   X   Instruction       Interpretation
08:C53C   8   8   LDX $03           ; Load the existing even byte offset.
08:C53E   8   8   JSR ($C562,X)
```

### 08:C56A

Shaft step zero.

```asm
; Source    M   X   Instruction       Interpretation
08:C56A   8   8   LDA #$01
08:C56C   8   8   XBA
08:C56D   8   8   LDA #$40
08:C56F   8   8   JSL $02D5DA       ; Use $0140 while still at the initial extension.
08:C573   8   8   REP #$30
08:C575  16  16   LDX $3E
08:C577  16  16   LDA $0008,X
08:C57A  16  16   SEC
08:C57B  16  16   SBC #$003B        ; Test the linked hub Y minus 59 only after the range request.
08:C57E  16  16   CMP $08
08:C580  16  16   BEQ $08:C592
```

### 08:C595

Shaft step two.

```asm
; Source    M   X   Instruction       Interpretation
08:C595   8   8   LDA #$01
08:C597   8   8   XBA
08:C598   8   8   LDA #$40
08:C59A   8   8   JSL $02D5DA       ; This step requests submission and immediately returns.
08:C59E   8   8   RTS
```

### 08:C59F

Shaft step four.

```asm
; Source    M   X   Instruction       Interpretation
08:C59F   8   8   LDA #$01
08:C5A1   8   8   XBA
08:C5A2   8   8   LDA #$40
08:C5A4   8   8   JSL $02D5DA       ; Use the same bounds during extension.
08:C5A8   8   8   JSL $04B94A
08:C5AC   8   8   DEC $35           ; The animation and counter are independent of capacity.
08:C5AE   8   8   BNE $08:C5C5
```

### 08:C607

Shaft step six reaches this point after its burst request.

```asm
; Source    M   X   Instruction       Interpretation
08:C607   8   8   JSR $C749         ; The conditional redraw reads the base signal.
08:C60A   8   8   REP #$10
08:C60C   8  16   LDX $3C
08:C60E   8  16   LDA $003B,X
08:C611   8  16   SEP #$10
08:C613   8   8   CMP #$02          ; Check for terminal signal two separately.
08:C615   8   8   BNE $08:C61D
08:C617   8   8   LDA #$04
08:C619   8   8   STA $01           ; Queue mode four only on the terminal signal.
08:C61B   8   8   STA $02
08:C61D   8   8   RTS
```

### 08:C749

Redraw is conditional on the base, not the hub.

```asm
; Source    M   X   Instruction       Interpretation
08:C749   8   8   REP #$10
08:C74B   8  16   LDX $3C           ; Use the base slot pointer at +$3C.
08:C74D   8  16   LDA $003B,X       ; Read its signal byte.
08:C750   8  16   SEP #$10
08:C752   8   8   CMP #$01
08:C754   8   8   BEQ $08:C757      ; Only signal one takes the last submission site.
08:C756   8   8   RTS
```

### 08:C757

Redraw with the same margin.

```asm
; Source    M   X   Instruction       Interpretation
08:C757   8   8   LDA #$01
08:C759   8   8   XBA
08:C75A   8   8   LDA #$40
08:C75C   8   8   JSL $02D5DA       ; A permitted redraw still has both coordinate and capacity checks.
08:C760   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-drill-waying.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-1c.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/enemies/native/review/X3-DrillWaying.md`
- `XSharp.Enemies.X3/Enemies/Functional/DrillWaying.cs`
- `XSharp/Engine/Entities/Weapons/X3WeaponArea.cs`
- `XSharp.Tests/X3DrillWayingReviewTests.cs`

## Open questions

- Regression. Use margin $40 and test −65, −64, 319 and 320 on each axis with the other centered. Repeat an accepted Y=319 with queue counts 31 and 32. Only the first call appends D. Both leave +$0E=$81. Vary B independently of the margin.
- DrillWayingHubTestsItsOwnSubmissionBeforeMotion already checks the ordinary contact boundaries. DrillWayingPart.InHubWindow uses the configured dimensions plus 32 lines vertically, so the constants agree for a 256 by 224 camera. UpdateController starts the bit and shaft visible without the same explicit range test there. Check queue saturation, slot scheduling, camera extensions and renderer culling independently before asserting a visual mismatch.
