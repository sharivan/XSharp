# X3 — Isolated effect $10/$11 constructor and eight-dispatch lifetime

$04:B66B (headerless file offset $02366B). This is a cross-title candidate from the existing X1 test, with a synthetic call at D=$09D8, DBR=$06, binary arithmetic and M8/X8. No literal $B66B word was found in X3 program bank $04, including the operands of direct JSR and JMP instructions. The preceding function ends in RTS. The isolated entry selects a zero-header slot and makes its status $FF. A clean record at (128,128) survives through dispatch seven and is cleared on dispatch eight in both the ordinary and restricted passes. Invocation by an X3 gameplay state remains unproven.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot | +$00 | 2 | Status and phase must be zero on allocation. $00FF becomes $01FF on first dispatch. | `02:D85E`, `04:B671`, `02:F267`, `02:D92A` |
| Effect slot | +$02 | 1 | Action inherited from prior contents. The standard retirement clears it. | `02:F2A7`, `02:D92C` |
| Effect slot | +$05 | 2 | Integer X of source record. | `04:B684`, `04:B686` |
| Effect slot | +$08 | 2 | Integer Y of source record. | `04:B689`, `04:B68B` |
| Effect slot | +$0A | 2 | ID $10 and argument $11. Argument cleared during initialization. | `04:B676`, `04:B67A`, `02:F26B` |
| Effect slot | +$0F | 1 | Previous marker controls retirement, regardless of remaining duration. | `02:F2CE`, `02:F2D0` |
| Effect slot | +$11 | 1 | Original attribute survives argument $11. | `04:B67D`, `04:B67F`, `02:F275` |
| Effect slot | +$16 | 1 | Assembly $0B. | `02:F29E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B66C` | `59 D8 02` | encoded | `02:D859` | `04:B66B` | Allocator. |
| `00:F600` | `63 F2 02` | encoded | `02:F263` | `00:F5FF` | Effect controller. |
| `02:F2A4` | `67 B9 04` | encoded | `04:B967` | `02:F2A3` | Animation selection. |
| `02:F2D3` | `28 D9 02` | encoded | `02:D928` | `02:F2D2` | Slot release. |
| `02:F2D7` | `4A B9 04` | encoded | `04:B94A` | `02:F2D6` | Duration step. |
| `02:F2DB` | `36 D6 02` | encoded | `02:D636` | `02:F2DA` | Submission. |
| `00:F547` | `FF F5` | `00` | `00:F5FF` | `00:DB1B` | Ordinary ID $10. Restricted dispatch uses the same entry. |
| `02:F2AC` | `CE F2` | `02` | `02:F2CE` | `02:F2A9` | Action zero on a clean slot. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D922` | `035922` | `02:F270`, `02:F29B`, `02:F2A0`, `02:F296` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:D8DE`, first byte index 68. Argument $11. Skip remapping, choose assembly $0B and selector nine, set +$12 zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B668

Boundary of the preceding contact selector.

```asm
; Source    M   X   Instruction       Interpretation
04:B668  16   8   SEP #$20
04:B66A   8   8   RTS               ; No fallthrough into the constructor.
```

### 04:B66B

Synthetic entry.

```asm
; Source    M   X   Instruction       Interpretation
04:B66B   8   8   JSL $02D859       ; Ask for a free small slot. The allocator leaves A narrow and X wide.
```

### 04:B66F

Constructor after allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:B66F   8  16   BNE $04:B68E      ; On exhaustion A low is one, Z clear. The common SEP also accepts that M8 path.
04:B671   8  16   DEC $0000,X       ; Decrement only the low zero byte, making the new slot eligible for restricted dispatch.
04:B674   8  16   LDA #$10
04:B676   8  16   STA $000A,X
04:B679   8  16   INC A
04:B67A   8  16   STA $000B,X       ; Write argument $11 after ID $10.
04:B67D   8  16   LDA $11
04:B67F   8  16   STA $0011,X       ; Copy every attribute bit.
04:B682   8  16   REP #$20
04:B684  16  16   LDA $05
04:B686  16  16   STA $0005,X       ; Copy integer positions only. Both fraction bytes survive.
04:B689  16  16   LDA $08
04:B68B  16  16   STA $0008,X
04:B68E  16  16   SEP #$30
04:B690   8   8   RTS               ; M8/X8. Success leaves B:A equal to the Y word and N/Z from that load. X holds the slot low byte or $18 on failure. Y low, D and DBR survive.
```

### 02:D859

Allocator, forty 32-byte records.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X       ; Require both status and phase zero.
02:D861  16  16   BEQ $02:D8C1
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop at the exclusive bound $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Failure returns A low one.
02:D872   8  16   RTL
```

### 02:D8C1

Free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Return Z set, M8/X16.
02:D8C3   8  16   RTL
```

### 00:DB0D

Ordinary admission after setting D to the slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB0D  16   8   SEP #$30
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; All nonzero status values can dispatch.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Double $10 to index the $F527 directory at offset $20.
```

### 00:DB32

Restricted admission.

```asm
; Source    M   X   Instruction       Interpretation
00:DB32  16   8   SEP #$30
00:DB34   8   8   LDA $00
00:DB36   8   8   BEQ $00:DB4F
00:DB38   8   8   BPL $00:DB47      ; Negative status takes the active path. A positive one skips this controller.
00:DB3A   8   8   LDA #$80
00:DB3C   8   8   TRB $0E
00:DB3E   8   8   LDA $0A
00:DB40   8   8   ASL A
00:DB41   8   8   TAX
00:DB42   8   8   JSR ($F527,X)     ; Same table and veneer as the ordinary pass.
00:DB45   8   8   BRA $00:DB4F
```

### 00:F5FF

ID $10 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F5FF   8   8   JSL $02F263       ; D remains the selected slot.
00:F603   8   8   RTS
```

### 02:F263

First visit to the shared controller.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7      ; Further visits use the slot action at +$02.
02:F267   8   8   INC $01
02:F269   8   8   LDA $0B
02:F26B   8   8   STZ $0B           ; Clear the argument immediately after reading it.
02:F26D   8   8   ASL A
02:F26E   8   8   ASL A
02:F26F   8   8   TAY               ; Argument $11 produces Y=$44.
02:F270   8   8   LDA $D8DE,Y
02:F273   8   8   CMP #$FF
02:F275   8   8   BEQ $02:F296      ; The first byte at $06:D922 is $FF. Skip the slot attribute remap and leave +$18 unchanged.
```

### 02:F296

Descriptor suffix and selector.

```asm
; Source    M   X   Instruction       Interpretation
02:F296   8   8   LDA $D8E1,Y
02:F299   8   8   STA $12           ; Zero priority byte.
02:F29B   8   8   LDA $D8DF,Y
02:F29E   8   8   STA $16           ; Assembly $0B.
02:F2A0   8   8   LDA $D8E0,Y
02:F2A3   8   8   JML $04B967       ; Selector nine reaches $3F:87D0. Initialize the first duration and pending image. This path does not submit.
```

### 02:F2A7

Active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; The constructor leaves this byte unchanged. Use zero only for a clean record.
02:F2A9   8   8   JMP ($F2AC,X)
```

### 02:F2CE

Test the previous animation marker.

```asm
; Source    M   X   Instruction       Interpretation
02:F2CE   8   8   LDA $0F
02:F2D0   8   8   BPL $02:F2D6
02:F2D2   8   8   JML $02D928       ; A negative marker at entry goes directly to retirement. The last record still has two remaining ticks.
```

### 02:F2D6

Visits two through seven for the fixture.

```asm
; Source    M   X   Instruction       Interpretation
02:F2D6   8   8   JSL $04B94A       ; Load new records on visits three, five and seven.
02:F2DA   8   8   JML $02D636       ; Submit even after loading marker $80 on visit seven.
```

### 02:D928

Visit eight for the fixture.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Zero status and phase together.
02:D92C  16   8   STZ $02
02:D92E  16   8   STZ $0E           ; Clear visibility and marker. The duration and animation pointer remain.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-0e.md`
- `docs/parity/native-code/x3/x3-actor-20.md`
- `docs/parity/native-code/x3/x3-service-04b645.md`
- `docs/parity/native-code/x1/x1-shared-819e0e.md`
- `docs/parity/native-code/x2/x2-shared-08c375.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `tools/parity/test_x1_control_transfers.py`
- `XSharp/Engine/Demos/X3SmallEffectImport.cs`
- `XSharp/Engine/Entities/Effects/X3SmallExplosionEffect.cs`

## Open questions

- Regression. Place a phase-only occupied record before a free one. Check all eight stores and preserved fractions and action without running that inherited action. On a separate clean slot, count the ordinary and restricted visits and require six submission calls before removal. The existing X1 test already checks the last free slot and exhaustion.
- The X1 $81:9E0E trace reaches removal on restricted visit six. Starting X2 $08:C3C9 with a clean record, $00:D008 and $00:D02D both select assembly $32, first marker $80 and duration 16. On visit two, $03:EB2C transfers to $00:DB5C without a single submission or duration step. The X3 marker becomes negative only on visit seven.
- RestoreX3SmallEffects scans the matching pool. X3SmallExplosionEffect.TryRead requires status one and ID two. It cannot restore this negative-status $10/$11 record as that explosion. Find a real creator or runtime trace before adding an X3 gameplay effect on the strength of the isolated comparison.
