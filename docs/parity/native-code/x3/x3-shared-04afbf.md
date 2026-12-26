# X3 — Shoulder eligibility, post-selection updates and the pause cleanup bridge

$04:AFBF (headerless file offset $022FBF). The player prepass runs at D=$09D8 before phase dispatch. An edge with both shoulders held goes directly to the Buster. Otherwise the indexed resource scan from the Hyper Charge review runs first. A found special weapon and a return to the Buster have distinct charge and queue effects. The pause caller at $00:D657 uses $04:B097 (file $023097) with D=$1ED8. It borrows player D only for outgoing Hyper cleanup, then assigns the new selection on return. Both callers use DBR=$06 and byte A and indexes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player $09D8 | +$AB | 1 | Count of rejected visits, decremented before any other veto. | `04:AFBF`, `04:AFC3` |
| Player $09D8 | +$33 | 1 | Raw selection. Menu commit at $0A0B aliases this byte. | `04:B012`, `04:B024`, `04:B03A`, `04:B03C`, `04:B05B`, `04:B071`, `00:D65D` |
| Player $09D8 | +$36 | 1 | Held shoulder masks $30. | `04:AFF5` |
| Player $09D8 | +$3A | 1 | Shoulder edges, $20 descending and $10 ascending. | `04:AFEF`, `04:AFFD`, `04:AFFF`, `04:B02D` |
| Player $09D8 | +$8E | 2 | First stock gates the intermediate clearing of the second. | `04:B049`, `04:B054` |
| Player $09D8 | +$67 | 1 | Setting from $06:B380 indexed by the ordinal. | `04:B075`, `04:B078` |
| Resource words $1FB9 | +$01,X | 1 | Availability is V after BIT on the high byte. A zero amount can still be selected. | `04:B014`, `04:B040` |
| WRAM | $1F23 | 1 | Four on Buster selection and zero on an accepted special. | `04:B028`, `04:B058` |
| WRAM | $1F38 | 1 | Only the special list route adds $20. | `04:B065`, `04:B06B` |
| WRAM | $00A2 | 1 | Final mark after the ordinary palette pass. Charge cancellation can supply extra marks. | `04:B088`, `04:B090` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:804C` | `BF AF` | `04` | `04:AFBF` | `04:804B` | Shoulder selection. |
| `04:B022` | `A5 B0` | `04` | `04:B0A5` | `04:B021` | Clear outgoing Hyper state on Buster entry. |
| `04:B032` | `A5 B0` | `04` | `04:B0A5` | `04:B031` | Clear outgoing Hyper state before the upward scan. |
| `04:B04E` | `76 AD` | `04` | `04:AD76` | `04:B04D` | Optional extra palette pass. |
| `04:B062` | `2F 87 00` | encoded | `00:872F` | `04:B061` | Special selection list. |
| `04:B06F` | `C5 B0` | `04` | `04:B0C5` | `04:B06E` | Selection reconciliation. |
| `04:B083` | `4A 80 01` | encoded | `01:804A` | `04:B082` | Indexed palette load. |
| `04:B089` | `D6 B6` | `04` | `04:B6D6` | `04:B088` | Common player palette pass. |
| `00:D658` | `97 B0 04` | encoded | `04:B097` | `00:D657` | Menu entry. |
| `04:B0A1` | `A5 B0` | `04` | `04:B0A5` | `04:B0A0` | Shared outgoing Hyper cleanup. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B380` | `033380` | `04:B075` | 11 | 1 | 1 | 11 | Selection setting at +$67. Ordinals zero through ten are readable. The last requires the normally unavailable resource flag. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8049

Player preparation.

```asm
; Source    M   X   Instruction       Interpretation
04:8049   8   8   SEP #$20
04:804B   8   8   JSR $AFBF         ; Resolve selection before the next two charge checks. The later LDX replaces any returned N/Z.
04:804E   8   8   JSR $B753
04:8051   8   8   JSR $B7C5
04:8054   8   8   LDX $01
```

### 04:AFBE

Common rejection.

```asm
; Source    M   X   Instruction       Interpretation
04:AFBE   8   8   RTS               ; No writes on this path. Flags belong to the failing load, comparison or shift.
```

### 04:AFBF

Lockout.

```asm
; Source    M   X   Instruction       Interpretation
04:AFBF   8   8   LDA $AB           ; Check the timer before the character or global latches.
04:AFC1   8   8   BEQ $04:AFC6
04:AFC3   8   8   DEC $AB           ; A low retains the old count. DEC sets N/Z. Even a one to zero transition defers switching.
04:AFC5   8   8   RTS
```

### 04:AFC6

Switch gates and the two-button chord.

```asm
; Source    M   X   Instruction       Interpretation
04:AFC6   8   8   LDA $B6           ; Only the X character path reaches selection.
04:AFC8   8   8   BNE $04:AFBE
04:AFCA   8   8   LDA $1F36
04:AFCD   8   8   BNE $04:AFBE
04:AFCF   8   8   LDA $6E
04:AFD1   8   8   BNE $04:AFBE
04:AFD3   8   8   LDA $35           ; Any nonzero blocking projectile count rejects the input.
04:AFD5   8   8   BNE $04:AFBE
04:AFD7   8   8   LDA $AA
04:AFD9   8   8   BNE $04:AFBE
04:AFDB   8   8   LDA $7E
04:AFDD   8   8   LSR A             ; Move only bit zero into carry.
04:AFDE   8   8   BCS $04:AFBE
04:AFE0   8   8   LDA $1F45
04:AFE3   8   8   BNE $04:AFBE
04:AFE5   8   8   LDA $02
04:AFE7   8   8   CMP #$18          ; Actions $18 and $42 reject before reading the edges.
04:AFE9   8   8   BEQ $04:AFBE
04:AFEB   8   8   CMP #$42
04:AFED   8   8   BEQ $04:AFBE
04:AFEF   8   8   LDA $3A
04:AFF1   8   8   BIT #$30          ; Require at least one edge to test both held shoulders. A held chord alone reaches the no-edge return.
04:AFF3   8   8   BEQ $04:AFFD
04:AFF5   8   8   LDA $36
04:AFF7   8   8   AND #$30
04:AFF9   8   8   CMP #$30
04:AFFB   8   8   BEQ $04:B021      ; Direct to the Buster, with one cleanup pass.
```

### 04:AFFD

Descending priority.

```asm
; Source    M   X   Instruction       Interpretation
04:AFFD   8   8   LDA $3A
04:AFFF   8   8   BIT #$20          ; Edge $20 wins when both edges are set without the held chord. Continue at $B003 in x3-hyper-charge. Descend by two, wrapping zero to $14 and stopping at $02 before crossing the Buster.
04:B001   8   8   BEQ $04:B02D
```

### 04:B012

Descending match.

```asm
; Source    M   X   Instruction       Interpretation
04:B012   8   8   LDX $33
04:B014   8   8   BIT $1FBA,X       ; V receives the selectable flag independently of the amount. Missing entries loop to $B006.
04:B017   8   8   BVS $04:B045
04:B019   8   8   BRA $04:B006
```

### 04:B021

Buster commit.

```asm
; Source    M   X   Instruction       Interpretation
04:B021   8   8   JSR $B0A5         ; A failed scan can arrive after an earlier cleanup pass. This second test sees the terminal candidate.
04:B024   8   8   STZ $33
04:B026   8   8   LDA #$04
04:B028   8   8   STA $1F23         ; Skip the special list load and $1F38 increment. Join at $B06E.
04:B02B   8   8   BRA $04:B06E
```

### 04:B02D

Ascending scan and no-edge return.

```asm
; Source    M   X   Instruction       Interpretation
04:B02D   8   8   BIT #$10
04:B02F   8   8   BEQ $04:B096      ; Neither edge means no cleanup.
04:B031   8   8   JSR $B0A5
04:B034   8   8   LDA $33
04:B036   8   8   CMP #$14
04:B038   8   8   BEQ $04:B021      ; Stop at $14 before stepping over the Buster.
04:B03A   8   8   INC $33
04:B03C   8   8   INC $33
04:B03E   8   8   LDX $33
04:B040   8   8   BIT $1FBA,X       ; The same high-byte bit 6 controls acceptance. The caller supplies an even, in-range selection.
04:B043   8   8   BVC $04:B034
```

### 04:B045

Found candidate and common confirmation.

```asm
; Source    M   X   Instruction       Interpretation
04:B045   8   8   LDA #$02
04:B047   8   8   STA $11           ; A nonzero match writes two. The Buster path skips this store.
04:B049   8   8   LDA $8E
04:B04B   8   8   BNE $04:B058      ; With first stock present, skip this particular reset. The later selection-specific reconciliation still runs.
04:B04D   8   8   JSR $AD76         ; Charge cancellation may issue command three and run the palette writer, depending on +$AC bit seven.
04:B050   8   8   STZ $5B
04:B052   8   8   STZ $5A           ; Clear both blink bytes, the second stock and the additional stock. Leave +$57 and +$58 to the later selection logic.
04:B054   8   8   STZ $8F
04:B056   8   8   STZ $B7
04:B058   8   8   STZ $1F23
04:B05B   8   8   LDA $33
04:B05D   8   8   CLC
04:B05E   8   8   ADC #$3E
04:B060   8   8   TAY
04:B061   8   8   JSL $00872F       ; Load list Y=selection+$3E with carry cleared before addition.
04:B065   8   8   LDA $1F38
04:B068   8   8   CLC
04:B069   8   8   ADC #$20
04:B06B   8   8   STA $1F38         ; Advance this independent byte by 32 modulo 256.
04:B06E   8   8   JSR $B0C5         ; Both routes reconcile the blink pair, Buster clamp and selection-dependent stocks here.
04:B071   8   8   LDA $33
04:B073   8   8   LSR A             ; Convert the raw even offset to an ordinal. The other consumers use the raw value.
04:B074   8   8   TAX
04:B075   8   8   LDA $B380,X
04:B078   8   8   STA $67
04:B07A   8   8   LDX #$30
04:B07C   8   8   LDA $33
04:B07E   8   8   CLC
04:B07F   8   8   ADC #$40
04:B081   8   8   TAY
04:B082   8   8   JSL $01804A       ; Palette program Y=selection+$40, destination X=$30.
04:B086   8   8   REP #$31          ; Clear C and widen A and indexes. The next helper immediately narrows A and returns with both widths narrow.
04:B088  16  16   JSR $B6D6
```

### 04:B08B

Finish or return with no edge.

```asm
; Source    M   X   Instruction       Interpretation
04:B08B   8   8   SEP #$30
04:B08D   8   8   STZ $00A1
04:B090   8   8   INC $00A2         ; Second mark after $B6D6. Final N/Z reflect the increment, while C and V depend on helper arithmetic.
04:B093   8   8   STZ $1F64
04:B096   8   8   RTS               ; D and DBR preserved. A, X and Y are scratch. A no-edge return retains Z from BIT #$10.
```

### 00:D651

Equipment confirmation at D=$1ED8.

```asm
; Source    M   X   Instruction       Interpretation
00:D651   8   8   LDA $0A
00:D653   8   8   CMP #$16
00:D655   8   8   BCS $00:D6CC      ; Reject the non-weapon cursors at or above $16.
00:D657   8   8   JSL $04B097       ; Clean the old selection. The caller installs the new even offset only after D is restored.
00:D65B   8   8   LDA $0A
00:D65D   8   8   STA $0A0B
```

### 04:B097

Long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
04:B097   8   8   REP #$20
04:B099  16   8   PHD               ; Stack the menu direct page.
04:B09A  16   8   LDA #$09D8
04:B09D  16   8   TCD               ; Install player D. The shared $B0A5 path in x3-hyper-charge tests the outgoing selection for $12.
04:B09E  16   8   SEP #$30
04:B0A0   8   8   JSR $B0A5
04:B0A3   8   8   PLD               ; N/Z follow restored D. M8/X8 on return. C and V are path-dependent.
04:B0A4   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-service-04ad76.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `XSharp/Engine/Entities/PlayerSaber.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp/Engine/Entities/PlayerWeaponChargeSwitch.cs`

## Open questions

- Regression. Check every early veto, both edges, sparse flags, the synthetic final slot, all eleven +$67 values, retained first stock and a wrap of $1F38. The isolated pause confirmation records the outgoing selection at command three before the cursor is committed.
- Player.ReadWeaponSwitchInput implements the held chord with one edge and the left-edge priority. CycleSpecialWeapon enumerates unlocked definitions and ChangeWeaponSelection has explicit transfer rules. Compare their order and stock persistence with the raw resource flags and +$8E branch under matching native settings.
- The scan assumes valid even offsets and the probe forces the last resource available in one scenario. The pause review documents its usual unavailability. The post-selection purpose of +$67 still needs a consumer trace.
