# X1 — Death setup, negative small-effect status and the subtype $11 lifetime

X1 USA v1.0, $81:9E0E at headerless file offset $009E0E. The first death substate requests one family-one effect with ID $10 and subtype $11. Decrementing a free status byte produces $FF, which admits the child to the restricted pass selected during this same death interval. The subtype supplies group $1D and selector two. With a clean record in view, the sixth restricted pass clears it. This effect precedes the later $0E bursts.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0BA8 | +$05 | 2 | Integer X. | `81:9E27` |
| D = $0BA8 | +$08 | 2 | Integer Y. | `81:9E2C` |
| D = $0BA8 | +$11 | 1 | Attributes before the death countdown's later mask. | `81:9E20` |
| Low WRAM | $1F17 | 1 | Restricted small-effect gate. | `81:8A61`, `80:D293` |
| Child at $1928 + $20 times slot | +$00 | 2 | Activity and initialization. Must both be zero to allocate. First status becomes $FF. | `81:9E14`, `80:D388`, `82:ED9E`, `82:EDA2`, `82:839A` |
| Child at $1928 + $20 times slot | +$02 | 2 | Modes expected clear after normal retirement. | `82:EDD2`, `82:839C` |
| Child at $1928 + $20 times slot | +$05 | 2 | Integer X copy. | `81:9E29` |
| Child at $1928 + $20 times slot | +$08 | 2 | Integer Y copy. | `81:9E2E` |
| Child at $1928 + $20 times slot | +$0A | 2 | ID $10, subtype $11. | `81:9E19`, `81:9E1D`, `80:D392`, `82:EDA4` |
| Child at $1928 + $20 times slot | +$0F | 1 | Marker. $80 signals retirement on the next visit. | `82:EDDF`, `84:8F44`, `82:839E` |
| Child at $1928 + $20 times slot | +$11 | 1 | Bits $70 inherited, low nibble supplied by the runtime lookup. | `81:9E22`, `82:EDB7`, `82:EDBF` |
| Child at $1928 + $20 times slot | +$12 | 1 | Presentation offset zero. | `82:EDC4` |
| Child at $1928 + $20 times slot | +$13 | 1 | Duration. | `84:8F3E` |
| Child at $1928 + $20 times slot | +$14 | 2 | Script cursor. | `84:8F20`, `84:8F38` |
| Child at $1928 + $20 times slot | +$16 | 1 | Animation group $1D. | `82:EDC9` |
| Child at $1928 + $20 times slot | +$18 | 1 | Runtime value selected with $FF. | `82:EDB1` |
| DBR $86 | $DD65 | 4 | Subtype record. Runtime index $FF, animation group $1D, selector two and presentation offset zero. | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` |
| Group $1D at $AF:B0F0 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:B10A. Initial duration 2, marker $00 and image $06. | `84:8F34` |
| Script $AF | $B10A | 9 | Three duration-two records. The first two markers are zero. The third is $80 and causes retirement before another advancement. | `84:8F3C`, `84:8F42`, `82:EDE7`, `82:EDDF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:8A4A` | `52 8A` | `81` | `81:8A52` | `81:8A47` | Initialization. |
| `80:F3EF` | `A7 F4` | `80` | `80:F4A7` | `80:D396` | ID $10 bridge. |
| `82:EDD7` | `DF ED` | `82` | `82:EDDF` | `82:EDD4` | Mode zero. |
| `82:EDAA` | `21 DD` | `86` | `86:DD21` | `82:EDA9` | Subtype record table indexed by four times the subtype. |
| `AF:A057` | `F0 B0 AF` | encoded | `AF:B0F0` | `84:8F1C` | Group $1D. Each selector addresses a relative word from this base. |
| `81:8A7C` | `0E 9E` | `81` | `81:9E0E` | `81:8A7B` | Effect request. |
| `81:8A7F` | `88 95` | `81` | `81:9588` | `81:8A7E` | Setup after the attempt. |
| `81:9E0F` | `D3 82 82` | encoded | `82:82D3` | `81:9E0E` | Find the first free small record. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted pass. |
| `80:F4A8` | `9E ED 82` | encoded | `82:ED9E` | `80:F4A7` | Controller. |
| `82:EDCF` | `07 8F 84` | encoded | `84:8F07` | `82:EDCE` | Pose initialization. |
| `82:EDE4` | `98 83 82` | encoded | `82:8398` | `82:EDE3` | Clear. |
| `82:EDE8` | `EA 8E 84` | encoded | `84:8EEA` | `82:EDE7` | Advance. |
| `82:EDF2` | `B4 80 82` | encoded | `82:80B4` | `82:EDF1` | Present. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8A45

Death substate table. D = $0BA8, DBR $86, binary mode and M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
81:8A45   8   8   LDX $03
81:8A47   8   8   JMP ($8A4A,X)     ; Offset zero selects initialization.
```

### 81:8A52

First interval in x1-life-cycle. Identify the relative timing of the child and the player pose.

```asm
; Source    M   X   Instruction       Interpretation
81:8A52   8   8   LDA #$02
81:8A54   8   8   STA $03           ; Advance to offset two before the allocation.
81:8A56   8   8   REP #$20
81:8A58  16   8   LDA #$0101
81:8A5B  16   8   STA $1F13
81:8A5E  16   8   STA $1F15
81:8A61  16   8   STA $1F17         ; This word sets both $1F17 and $1F18 to one.
81:8A64  16   8   LDA #$A597
81:8A67  16   8   STA $31
81:8A69  16   8   SEP #$20
81:8A6B   8   8   STA $1F19
81:8A6E   8   8   JSR $9E85         ; Restore the equipped palette.
81:8A71   8   8   STZ $6B
81:8A73   8   8   STZ $58
81:8A75   8   8   LDA #$1E
81:8A77   8   8   STA $8B           ; Set the first interval to 30.
81:8A79   8   8   STA $64
81:8A7B   8   8   JSR $9E0E         ; The new child receives the current player attributes.
81:8A7E   8   8   JSR $9588         ; Separate player and overlay setup regardless of allocation result.
81:8A81   8   8   LDA #$44
81:8A83   8   8   JSL $848F07       ; Select player pose $44.
81:8A87   8   8   RTS
```

### 81:9E0E

Single attempt. No register arguments.

```asm
; Source    M   X   Instruction       Interpretation
81:9E0E   8   8   JSL $8282D3       ; The existing $82:82D3 scan widens both registers. Its two returns supply M8/X16.
```

### 81:9E12

First zero header word wins. The allocator searches 31 records from $1928 through $1CE8.

```asm
; Source    M   X   Instruction       Interpretation
81:9E12   8  16   BNE $81:9E31      ; Failure returns A low one, X = $1D08, C set and Z clear. Branch to the width reset without any slot write.
81:9E14   8  16   DEC $0000,X       ; On success decrement only the low activity byte from zero to $FF.
81:9E17   8  16   LDA #$10
81:9E19   8  16   STA $000A,X       ; Family-one ID $10.
81:9E1C   8  16   INC A
81:9E1D   8  16   STA $000B,X       ; Subtype $11.
81:9E20   8  16   LDA $11
81:9E22   8  16   STA $0011,X       ; Copy attributes before the child's own mask.
81:9E25   8  16   REP #$20
81:9E27  16  16   LDA $05
81:9E29  16  16   STA $0005,X       ; Copy the integer X word only.
81:9E2C  16  16   LDA $08
81:9E2E  16  16   STA $0008,X       ; Copy the integer Y word. The two fractional bytes survive.
81:9E31  16  16   SEP #$30          ; This join accepts either M16 after success or M8 after failure. X was word-sized in both cases.
81:9E33   8   8   RTS               ; Return M8/X8. X is the low byte of the slot or $08 on failure. Success keeps the copied Y coordinate in B:A and N/Z from that word. C/V follow the allocator. Y, DBR and D survive.
```

### 80:D293

Later in the same actor update.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero would use ordinary dispatch.
80:D298   8   8   JSR $D380         ; Nonzero selects the restricted small-effect pass.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D380

Restricted pass in x1-pool-f3cf-0e.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Use the current record as D.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; A positive activity can be redrawn but skips the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Negative activity clears visibility bit seven and reaches the bridge.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Selector $10 gives byte offset $20.
80:D399   8   8   BRA $80:D3A3
```

### 80:F4A7

Family-one $10 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A7   8   8   JSL $82ED9E       ; Long call with D on the child.
80:F4AB   8   8   RTS
```

### 82:ED9E

Subtype-specific inputs to the existing controller in x1-actor-64 and x1-actor-batton-bone.

```asm
; Source    M   X   Instruction       Interpretation
82:ED9E   8   8   LDA $01
82:EDA0   8   8   BNE $82:EDD2      ; Nonzero +$01 skips setup.
82:EDA2   8   8   INC $01           ; First visit changes +$01 from zero to one.
82:EDA4   8   8   LDA $0B
82:EDA6   8   8   ASL A
82:EDA7   8   8   ASL A
82:EDA8   8   8   TAY               ; Y = $44 for subtype $11.
82:EDA9   8   8   LDA $DD21,Y       ; $86:DD65 yields $FF. This acts as an index, with no terminator test here.
82:EDAC   8   8   TAX
82:EDAD   8   8   LDA $7F8200,X     ; Read $7F:82FF.
82:EDB1   8   8   STA $18
82:EDB3   8   8   LDA $11
82:EDB5   8   8   AND #$70          ; Keep only bits four through six of the copied byte.
82:EDB7   8   8   STA $11
82:EDB9   8   8   LDA $7F8300,X     ; Insert the low nibble from $7F:83FF.
82:EDBD   8   8   AND #$0F
82:EDBF   8   8   TSB $11
82:EDC1   8   8   LDA $DD24,Y       ; $86:DD68 supplies zero.
82:EDC4   8   8   STA $12
82:EDC6   8   8   LDA $DD22,Y       ; $86:DD66 supplies group $1D.
82:EDC9   8   8   STA $16
82:EDCB   8   8   LDA $DD23,Y       ; $86:DD67 supplies selector two.
82:EDCE   8   8   JML $848F07       ; Initialize the script and return through the bridge.
```

### 82:EDD2

Later phase.

```asm
; Source    M   X   Instruction       Interpretation
82:EDD2   8   8   LDX $02
82:EDD4   8   8   JMP ($EDD7,X)     ; Index using child +$02. A free leading word alone does not prove this byte was zero.
```

### 82:EDDF

Clean slot path.

```asm
; Source    M   X   Instruction       Interpretation
82:EDDF   8   8   LDA $0F
82:EDE1   8   8   BPL $82:EDE7      ; Check the old marker before advancing.
82:EDE3   8   8   JML $828398       ; A negative marker enters the clear routine.
```

### 82:EDE7

Nonnegative marker.

```asm
; Source    M   X   Instruction       Interpretation
82:EDE7   8   8   JSL $848EEA       ; Advance duration or load the next three-byte record.
82:EDEB   8   8   LDA $0B
82:EDED   8   8   CMP #$1D
82:EDEF   8   8   BEQ $82:EDF5      ; Subtype $11 never takes the special $1D branch.
82:EDF1   8   8   JML $8280B4       ; Reach the ordinary presentation service even on the visit that loaded a negative marker.
```

### 82:8398

Retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and initialization together.
82:839C  16   8   STZ $02           ; Clear both mode bytes.
82:839E  16   8   STZ $0E           ; Clear visibility and marker. Other fields can survive reuse.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 84:8F1C

Animation directory evidence from the shared initializer. Entry $1D has offset $57.

```asm
; Source    M   X   Instruction       Interpretation
84:8F1C  16  16   LDA $AFA000,X     ; Low word of the group pointer.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; High bank.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
```

### 84:8F34

Script address and initial metadata.

```asm
; Source    M   X   Instruction       Interpretation
84:8F34  16  16   LDA ($14),Y       ; Word offset four selects the third relative word.
84:8F36  16  16   ADC $14           ; Add the group base.
84:8F38  16  16   STA $14
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)         ; First duration.
84:8F3E   8   8   STA $13
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y       ; First marker.
84:8F44   8   8   STA $0F
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y       ; First image index.
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set bit seven in the image latch.
84:8F4F   8   8   PLB
```

## Sources

- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0e.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-actor-batton-bone.md`
- `docs/parity/native-code/x1/x1-shared-83cd41.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/HUD/XDieExplosion.cs`
- `tools/parity/test_x1_control_transfers.py`

## Open questions

- Regression case. Occupy only the first record's +$01 and check that the search skips it. Poison the next record's fractions and mode before allocation. Only the documented eight bytes change. On a clean in-view record run six real restricted passes and verify the first negative marker on pass five and retirement on pass six.
- Player.cs starts BaseEngine.StartDyingEffect on animation completion. BaseEngine then creates XDieExplosion groups on its own clock. The native single $10/$11 allocation occurs before pose $44 is selected, independently of the subsequent $0E group launches. Verify whether the player animation already incorporates an equivalent visual before introducing an additional effect.
- The X2 $08:C3C9 and X3 $04:B66B counterparts use the same status, selector, subtype and coordinate stores but search 40 records starting at $1818 through their own allocators. No claim about their child lifetimes.
- Measure live values at $7F:82FF and $7F:83FF, the record supply and visible overlap with the parent. The six-pass result assumes zero mode after normal cleanup and one admitted pass per visit.
