# X3 — Terrain receivers, effect lists and the delayed cross-slot fragment test

$07:BAAA (headerless file offset $03BAAA). The destruction path for $12, $13 and $1A masks +$38 to select one of four lists of signed offsets. Four updates after a fresh burst, $07:BAF7 (file $03BAF7) tests the unmasked byte against memory at D+$80. All five parameters are even. A zero or one header there skips the fragment calls. The last two enemy records read weapon memory. D=$0D18+$40*n for n=0..14, DBR=$06. Binary arithmetic and native mode. The original group review covers placement, contact and cleanup.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D | +$34 | 2 | Pointer to the receiver record in bank $06. | `07:BA7B`, `07:BAC7` |
| Enemy D | +$36 | 1 | Fresh countdown or retained byte after a latched return. | `07:BA89`, `07:BA9B` |
| Enemy D | +$38 | 1 | Row byte eleven. Low seven bits index the list. The later test uses all eight. | `07:BA16`, `07:BA19`, `07:BAAD`, `07:BAAF`, `07:BAF9` |
| Enemy D | +$80 | 1 | Header two enemy strides ahead. For D=$1058 and $1098 this is $10D8 and $1118 respectively, the first two weapon headers. | `07:BAFB`, `07:BAFD` |
| Enemy D | +$12 | 1 | Temporary priority sent to admitted fragments. | `07:BB01`, `02:D98C`, `07:BB27` |
| Low WRAM | $1FE0 | 2 | Persistent stage bits. Apply the selected row again when the timer reaches zero. | `07:BA80`, `07:BAC9`, `07:BACC` |
| Low WRAM | $002C | 4 | Integer X and Y passed into the foreground request. | `07:BAD7`, `07:BAE0`, `07:BAF0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B9CC` | `D8 B9` | `07` | `07:B9D8` | `07:B9C9` | Initialize. |
| `07:B9CE` | `27 BA` | `07` | `07:BA27` | `07:B9C9` | Contact. |
| `07:B9D0` | `73 BA` | `07` | `07:BA73` | `07:B9C9` | Destruction. |
| `07:BA1C` | `C5 BA` | `07` | `07:BAC5` | `07:BA1B` | Latched admission. |
| `07:BA92` | `A2 D5 04` | encoded | `04:D5A2` | `07:BA91` | Shake. |
| `07:BA96` | `AA BA` | `07` | `07:BAAA` | `07:BA95` | List walker. |
| `07:BABB` | `D5 DE 02` | encoded | `02:DED5` | `07:BABA` | One pair. |
| `07:BAA0` | `C5 BA` | `07` | `07:BAC5` | `07:BA9F` | Delayed patch. |
| `07:BAA3` | `F7 BA` | `07` | `07:BAF7` | `07:BAA2` | Cross-slot gate. |
| `07:BAA6` | `28 D9 02` | encoded | `02:D928` | `07:BAA5` | Clear receiver. |
| `07:BAF1` | `11 C4 02` | encoded | `02:C411` | `07:BAF0` | Foreground update. |
| `02:D992` | `35 BE 04` | encoded | `04:BE35` | `02:D991` | Orientation draw. |
| `02:DF09` | `AE D6 04` | encoded | `04:D6AE` | `02:DF08` | One small effect. |
| `02:DF11` | `00 80 01` | encoded | `01:8000` | `02:DF10` | Command request. |
| `07:BB10` | `6D D9 02` | encoded | `02:D96D` | `07:BB0F` | Fragment column 0. |
| `07:BB16` | `6D D9 02` | encoded | `02:D96D` | `07:BB15` | Fragment column 1. |
| `07:BB1C` | `6D D9 02` | encoded | `02:D96D` | `07:BB1B` | Fragment column 2. |
| `07:BB22` | `6D D9 02` | encoded | `02:D96D` | `07:BB21` | Fragment column 3. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:BE09` | `033E09` | `07:BAB4` | 36 | 2 | 2 | 72 | All four effect lists and their four zero sentinels. |
| `06:A6E7` | `0326E7` | `02:D99A` | 8 | 1 | 1 | 8 | Operand `06:A69F`, first byte index 72. The two consecutive enabled rows for IDs $12 and $13. |
| `06:A707` | `032707` | `02:D99A` | 4 | 1 | 1 | 4 | Operand `06:A69F`, first byte index 104. The four disabled columns for ID $1A. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B9C5

Receiver dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:B9C5   8   8   SEP #$30
07:B9C7   8   8   LDX $01
07:B9C9   8   8   JMP ($B9CC,X)     ; The low phase byte indexes near words in bank $07. The setup path establishes the row and checks the latch.
```

### 07:BA10

Tail of setup after loading the actor row.

```asm
; Source    M   X   Instruction       Interpretation
07:BA10  16  16   SEP #$20
07:BA12   8  16   LDA $28
07:BA14   8  16   STA $37
07:BA16   8  16   LDA $000B,X       ; X=$BE51+16*row. Parameters $00, $80, $8A, $9C and $BA occur in the 24 rows.
07:BA19   8  16   STA $38
07:BA1B   8  16   JSR $BAC5         ; A latched bit requests the patch immediately and skips the fresh effect phase. +$36 is untouched.
07:BA1E   8  16   RTL
```

### 07:BA49

Lethal contact.

```asm
; Source    M   X   Instruction       Interpretation
07:BA49   8   8   LDA #$04
07:BA4B   8   8   STA $01
07:BA4D   8   8   STZ $02           ; Arm the fresh path for the next visit.
07:BA4F   8   8   RTL
```

### 07:BA73

First destruction update.

```asm
; Source    M   X   Instruction       Interpretation
07:BA73   8   8   SEP #$20
07:BA75   8   8   LDA $02           ; A nonzero substate bypasses the flag, shake, timer load and burst.
07:BA77   8   8   BNE $07:BA99
07:BA79   8   8   REP #$30
07:BA7B  16  16   LDX $34
07:BA7D  16  16   LDA $000C,X
07:BA80  16  16   TSB $1FE0         ; OR the row mask into the stage word without branching on the old bit. The unplaced row 16 has mask zero.
07:BA83  16  16   SEP #$30
07:BA85   8   8   INC $02
07:BA87   8   8   LDA #$04
07:BA89   8   8   STA $36           ; Load four now. First decrement is on the next visit.
07:BA8B   8   8   LDA #$1E
07:BA8D   8   8   LDX #$01
07:BA8F   8   8   LDY #$01
07:BA91   8   8   JSL $04D5A2       ; Vertical shake with A=$1E and both indexes one.
07:BA95   8   8   JSR $BAAA         ; Now M8/X8. The list walker restores P before this RTL.
07:BA98   8   8   RTL
```

### 07:BAAA

Variable-length signed coordinate list.

```asm
; Source    M   X   Instruction       Interpretation
07:BAAA   8   8   PHP
07:BAAB   8   8   SEP #$30
07:BAAD   8   8   LDA $38
07:BAAF   8   8   AND #$7F          ; $00 and $80 both select offset zero. Decimal byte starts 0, 10, 28 and 58 give 4, 8, 14 and 6 pairs before their terminator.
07:BAB1   8   8   TAX
07:BAB2   8   8   REP #$20
07:BAB4  16   8   LDA $BE09,X       ; M16/X8. The sentinel is a zero word. An individual zero coordinate is legal.
07:BAB7  16   8   BEQ $07:BAC3
07:BAB9  16   8   PHX
07:BABA  16   8   JSL $02DED5       ; This callee attempts an effect and requests command $23 even if no slot was free.
07:BABE  16   8   PLX
07:BABF  16   8   INX               ; Advance by two bytes, modulo 256. The four observed lists occupy exactly 72 bytes including terminators.
07:BAC0  16   8   INX
07:BAC1  16   8   BRA $07:BAB4
```

### 07:BAC3

List done.

```asm
; Source    M   X   Instruction       Interpretation
07:BAC3  16   8   PLP               ; Restore the caller status. X holds the terminator index, A is zero and Y is scratch.
```

### 07:BAC4

List return.

```asm
; Source    M   X   Instruction       Interpretation
07:BAC4   8   8   RTS               ; Return to the first update with D and DBR unchanged.
```

### 07:BA99

Later destruction updates.

```asm
; Source    M   X   Instruction       Interpretation
07:BA99   8   8   SEP #$20
07:BA9B   8   8   DEC $36           ; Countdown zero on entry wraps to $FF. A returning latched receiver can therefore take 256 visits.
07:BA9D   8   8   BNE $07:BAA9
07:BA9F   8   8   JSR $BAC5         ; Recheck the stage word and request the patch again on a hit. The callee leaves wide indexes.
```

### 07:BAA2

After the patch request.

```asm
; Source    M   X   Instruction       Interpretation
07:BAA2   8  16   JSR $BAF7         ; The fragment test also runs on a missed patch. No branch on the result.
```

### 07:BAA5

Delayed release.

```asm
; Source    M   X   Instruction       Interpretation
07:BAA5   8  16   JML $02D928       ; $02:D928 clears the header, action and marker words, retaining the slot tail.
```

### 07:BAA9

Countdown still active.

```asm
; Source    M   X   Instruction       Interpretation
07:BAA9   8   8   RTL               ; Return with byte indexes before reaching the patch routine.
```

### 07:BAC5

Patch arguments and inherited width.

```asm
; Source    M   X   Instruction       Interpretation
07:BAC5   8   8   REP #$30
07:BAC7  16  16   LDX $34
07:BAC9  16  16   LDA $1FE0
07:BACC  16  16   AND $000C,X       ; Only the row mask contributes to Z.
07:BACF  16  16   BEQ $07:BAF4
07:BAD1  16  16   LDA $05
07:BAD3  16  16   CLC
07:BAD4  16  16   ADC $0006,X
07:BAD7  16  16   STA $002C         ; Integer X plus the signed word displacement modulo 65536.
07:BADA  16  16   LDA $08
07:BADC  16  16   CLC
07:BADD  16  16   ADC $0008,X
07:BAE0  16  16   STA $002E         ; The corresponding Y argument goes to $002E.
07:BAE3  16  16   SEP #$20
07:BAE5   8  16   LDA #$04
07:BAE7   8  16   STA $01
07:BAE9   8  16   LDA #$01
07:BAEB   8  16   STA $02           ; Phase four and substate one bypass the burst on reentry.
07:BAED   8  16   LDA $000A,X
07:BAF0   8  16   JSL $02C411       ; Foreground selector in A. Tests intercept this service and compare both argument words.
07:BAF4   8  16   SEP #$20          ; M8/X16 on both routes.
07:BAF6   8  16   RTS
```

### 07:BAF7

Fragment test at the moment of retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:BAF7   8  16   SEP #$20
07:BAF9   8  16   LDA $38
07:BAFB   8  16   BIT $80           ; Opcode $24 is direct-page BIT. Z tests (+$38 AND [D+$80]) == 0. N and V copy bits 7 and 6 from that second byte. Carry survives.
07:BAFD   8  16   BEQ $07:BB29      ; Adjacent occupancy at D+$40 has no bearing. A header of one at D+$80 also skips all four calls, even when the parameter has bit seven set.
07:BAFF   8  16   LDA #$06
07:BB01   8  16   STA $12           ; On a hit temporarily change priority to six.
07:BB03   8  16   LDA #$02
07:BB05   8  16   STA $0000
07:BB08   8  16   LDA #$2B
07:BB0A   8  16   STA $0001         ; The next helper overwrites the two scratch bytes from priority and random orientation.
07:BB0D   8  16   LDA #$00
07:BB0F   8  16   JSL $02D96D       ; Pass columns zero through three. Every attempt draws before the table sign check or pool search.
07:BB13   8  16   LDA #$01
07:BB15   8  16   JSL $02D96D
07:BB19   8  16   LDA #$02
07:BB1B   8  16   JSL $02D96D
07:BB1F   8  16   LDA #$03
07:BB21   8  16   JSL $02D96D
07:BB25   8  16   LDA #$0C
07:BB27   8  16   STA $12           ; Always restore twelve, including when all four attempts failed.
07:BB29   8  16   RTS               ; M8/X16. Skip preserves carry and BIT flags. After the calls carry describes the last attempt and N/Z reflect $0C.
```

### 02:D96D

Receiver-specific fragment rows.

```asm
; Source    M   X   Instruction       Interpretation
02:D96D   8  16   PHP
02:D96E   8  16   REP #$30
02:D970  16  16   TAX
02:D971  16  16   AND #$0080
02:D974  16  16   STA $0004
02:D977  16  16   TXA
02:D978  16  16   AND #$0003
02:D97B  16  16   STA $0002
02:D97E  16  16   LDA $0A
02:D980  16  16   AND #$00FF
02:D983  16  16   ASL A
02:D984  16  16   ASL A
02:D985  16  16   CLC
02:D986  16  16   ADC $0002
02:D989  16  16   TAX
02:D98A  16  16   SEP #$20
02:D98C   8  16   LDA $12
02:D98E   8  16   STA $0000         ; Use the temporary priority in the child.
02:D991   8  16   JSL $04BE35       ; One orientation draw even for four negative entries on row $1A.
02:D995   8  16   AND #$C0
02:D997   8  16   STA $0001
02:D99A   8  16   LDA $06A69F,X     ; $12 selects 0..3. $13 selects 1..4. $1A reads four $FF bytes and takes the short failure exit.
02:D99E   8  16   BPL $02:D9A3
02:D9A0   8  16   PLP
```

### 02:DED5

Offset expansion and emission.

```asm
; Source    M   X   Instruction       Interpretation
02:DED5  16   8   PHP
02:DED6  16   8   REP #$20
02:DED8  16   8   STA $0004
02:DEDB  16   8   AND #$00FF
02:DEDE  16   8   BIT #$0080
02:DEE1  16   8   BEQ $02:DEE6
02:DEE3  16   8   ORA #$FF00        ; Sign-extend low byte for X.
02:DEE6  16   8   CLC
02:DEE7  16   8   ADC $05
02:DEE9  16   8   STA $0000
02:DEEC  16   8   LDA $0004
02:DEEF  16   8   XBA
02:DEF0  16   8   AND #$00FF
02:DEF3  16   8   BIT #$0080
02:DEF6  16   8   BEQ $02:DEFB
02:DEF8  16   8   ORA #$FF00        ; Sign-extend high byte for Y.
02:DEFB  16   8   CLC
02:DEFC  16   8   CLC
02:DEFD  16   8   ADC $08
02:DEFF  16   8   STA $0002
02:DF02  16   8   LDA #$0508
02:DF05  16   8   STA $0004
02:DF08  16   8   JSL $04D6AE       ; Reserve an actor $02 with subtype five and parameter eight at the two scratch coordinates.
02:DF0C  16   8   SEP #$20
02:DF0E   8   8   LDA #$23
02:DF10   8   8   JSL $018000       ; Unconditional CPU command site. The allocator result never gates this call.
02:DF14   8   8   PLP
```

## Sources

- `docs/parity/native-code/x3/x3-event-0c.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`
- `docs/parity/native-code/x3/x3-actor-earth-commander.md`
- `docs/parity/native-code/x3/x3-pool-f527-02.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.Breakables.cs`
- `XSharp/Engine/Entities/Objects/Breakable.cs`
- `XSharp/Engine/Demos/X3TerrainStart.cs`
- `tools/parity/test_native_event_handlers.py`

## Open questions

- Regression. Drive all 24 receiver rows with only two free effect slots and compare every command coordinate. Reenter a latched row with retained counts 0, 1 and 3. The patch is requested both immediately and at expiry. Seed headers 0, 1, 2, 4 and $80 at the ordinary and weapon boundaries and verify the four draws, table rejection and priority writes.
- TerrainExplosions and Breakable.PlayBreakEffects implement the offset mask and the command path. ExportTerrainBlock connects the patch at four sixtieths and an immediate restoration output. Check whether the host must submit the patch twice after a latched admission. The probe checks requests, not the resulting tile state.
- No D+$80 fragment condition is apparent in Breakable. All enabled cases here use injected nonstandard occupancy bytes. Record the actual two-stride header at retirement in full stages before treating the missing branch as an observable gameplay difference.
