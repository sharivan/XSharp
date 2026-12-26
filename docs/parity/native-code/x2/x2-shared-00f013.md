# X2 — Stage-end display inputs and sixteen presentation cells

Entry `$00:F013` at file offset `$007013` in the unheadered image. The phase-zero controller at $00:EF7A sets phase two before its local call at $00:EF91. D=$1E58, DBR=$06, byte A and indexes, and binary arithmetic apply throughout. Stage, item and hunter progress feed six temporary bytes. One call to $08:CB42 advances the random state. Five eight-iteration loops precede a descending pass over sixteen cells. Each cell receives a local index below eight and a corresponding entry in a separate long WRAM buffer. The active screen later reads the local indices through $00:F418. This review tracks the display call, memory traffic and size constraints only.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FB1 | 1 | Special capsule flag in bit seven. | `00:F04B` |
| Low WRAM | $1FBB + 2*i | 1 | Bit six of weapon slot i, from seven down to zero. | `00:F021`, `00:F025` |
| Low WRAM | $1FD0 | 1 | Armor and tank ownership. | `00:F013` |
| Low WRAM | $1FD2 | 1 | First-pass route byte tested for zero. | `00:F03A` |
| Low WRAM | $1FD3 | 1 | Heart ownership. | `00:F018` |
| Low WRAM | $1FD6 | 3 | Hunter records. Each contains a stage nibble and a recovered marker. | `00:F342`, `00:F34F`, `00:F360`, `00:F36C`, `00:F37D`, `00:F38C` |
| Scene at $1E58 | +$0C | 16 | Local cell indices, populated in descending order. | `00:F14E` |
| Scene at $1E58 | +$1C | 6 | Temporary presentation fields read by the six conditional paths. | `00:F016`, `00:F01B`, `00:F030`, `00:F038`, `00:F034`, `00:F049`, `00:F145` |
| Scene at $1E58 | +$3C | 1 | Shared variant scratch, then the current local index. | `00:F0E0`, `00:F102`, `00:F14A`, `00:F155` |
| Long WRAM | $7E:FFCB | 16 | Second array populated by the indexed lookup, last address $7E:FFDA. | `00:F15B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F044` | `42 CB 08` | encoded | `08:CB42` | `00:F043` | Advance the shared random state exactly once. |
| `00:F055` | `42 F3` | `00` | `00:F342` | `00:F054` | Visit three hunter records in descending order. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B47D` | `03347D` | `00:F104` | 16 | 1 | 1 | 16 | Source row 1 of six, one byte per logical cell. |
| `06:B48D` | `03348D` | `00:F110` | 16 | 1 | 1 | 16 | Source row 2 of six, one byte per logical cell. |
| `06:B49D` | `03349D` | `00:F11C` | 16 | 1 | 1 | 16 | Source row 3 of six, one byte per logical cell. |
| `06:B4AD` | `0334AD` | `00:F128` | 16 | 1 | 1 | 16 | Source row 4 of six, one byte per logical cell. |
| `06:B4BD` | `0334BD` | `00:F134` | 16 | 1 | 1 | 16 | Source row 5 of six, one byte per logical cell. |
| `06:B4CD` | `0334CD` | `00:F140` | 16 | 1 | 1 | 16 | Source row 6 of six, one byte per logical cell. |
| `06:B4ED` | `0334ED` | `00:F158` | 128 | 1 | 1 | 128 | Sixteen groups of eight choices. The tests bound the row index and verify each group has eight distinct entries. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:F013

Capture progress in scene-local storage.

```asm
; Source    M   X   Instruction       Interpretation
00:F013   8   8   LDA $1FD0         ; Read the armor and tank flags through the low WRAM mirror.
00:F016   8   8   STA $1C
00:F018   8   8   LDA $1FD3         ; Read heart ownership separately.
00:F01B   8   8   STA $1D
00:F01D   8   8   STZ $1E
00:F01F   8   8   LDX #$0E          ; Start at weapon slot seven.
00:F021   8   8   LDA $1FBB,X
00:F024   8   8   ASL A
00:F025   8   8   ASL A             ; The second shift puts ownership bit six into carry.
00:F026   8   8   ROL $1E           ; Shift that carry into the local byte.
00:F028   8   8   DEX
00:F029   8   8   DEX
00:F02A   8   8   BPL $00:F021      ; Visit eight word-spaced source records.
00:F02C   8   8   LDA $1E
00:F02E   8   8   EOR #$FF          ; Complement the accumulated ownership byte.
00:F030   8   8   STA $1E
00:F032   8   8   LDA #$03
00:F034   8   8   STA $20
00:F036   8   8   LDA #$80
00:F038   8   8   STA $1F
00:F03A   8   8   LDA $1FD2         ; This first-pass test distinguishes zero from any nonzero route value.
00:F03D   8   8   BEQ $00:F043
00:F03F   8   8   LDA #$40
00:F041   8   8   TSB $1F
00:F043   8   8   JSL $08CB42       ; Advance the shared random state exactly once.
00:F047   8   8   AND #$03
00:F049   8   8   STA $21
00:F04B   8   8   BIT $1FB1         ; BIT takes N from the special capsule flag.
00:F04E   8   8   BPL $00:F054
00:F050   8   8   LDA #$04
00:F052   8   8   TSB $21
00:F054   8   8   JSR $F342         ; Visit three hunter records in descending order.
00:F057   8   8   LDA $1E
00:F059   8   8   BNE $00:F061      ; Skip the local high-nibble clear if any weapon is missing.
00:F05B   8   8   LDA $20
00:F05D   8   8   AND #$0F
00:F05F   8   8   STA $20           ; Write the temporary byte without changing the hunter records.
```

### 00:F061

Five bounded bit-count loops.

```asm
; Source    M   X   Instruction       Interpretation
00:F061   8   8   LDX #$08          ; Start each group with X=8 and Y=0.
00:F063   8   8   LDY #$00
00:F065   8   8   LDA $1C
00:F067   8   8   LSR A             ; Consume one low bit per pass.
00:F068   8   8   BCC $00:F06B      ; A clear carry skips the Y increment.
00:F06A   8   8   INY
00:F06B   8   8   DEX
00:F06C   8   8   BNE $00:F067      ; DEX supplies the loop condition.
00:F06E   8   8   TYA
00:F06F   8   8   AND #$01
00:F071   8   8   ASL A
00:F072   8   8   ASL A
00:F073   8   8   ASL A
00:F074   8   8   TSB $21           ; Accumulate the first result into local scratch.
00:F076   8   8   LDX #$08
00:F078   8   8   LDY #$00
00:F07A   8   8   LDA $1D           ; Repeat on the second temporary byte.
00:F07C   8   8   LSR A
00:F07D   8   8   BCC $00:F080
00:F07F   8   8   INY
00:F080   8   8   DEX
00:F081   8   8   BNE $00:F07C
00:F083   8   8   TYA
00:F084   8   8   AND #$01
00:F086   8   8   ASL A
00:F087   8   8   ASL A
00:F088   8   8   ASL A
00:F089   8   8   ASL A
00:F08A   8   8   TSB $21
00:F08C   8   8   LDX #$08
00:F08E   8   8   LDY #$00
00:F090   8   8   LDA $1E           ; The third loop reads complemented ownership.
00:F092   8   8   LSR A
00:F093   8   8   BCC $00:F096
00:F095   8   8   INY
00:F096   8   8   DEX
00:F097   8   8   BNE $00:F092
00:F099   8   8   TYA
00:F09A   8   8   AND #$01
00:F09C   8   8   ASL A
00:F09D   8   8   ASL A
00:F09E   8   8   ASL A
00:F09F   8   8   ASL A
00:F0A0   8   8   ASL A
00:F0A1   8   8   TSB $21
00:F0A3   8   8   LDX #$08
00:F0A5   8   8   LDY #$00
00:F0A7   8   8   LDA $1F           ; The fourth loop includes route and hunter state.
00:F0A9   8   8   LSR A
00:F0AA   8   8   BCC $00:F0AD
00:F0AC   8   8   INY
00:F0AD   8   8   DEX
00:F0AE   8   8   BNE $00:F0A9
00:F0B0   8   8   TYA
00:F0B1   8   8   AND #$01
00:F0B3   8   8   ASL A
00:F0B4   8   8   ASL A
00:F0B5   8   8   ASL A
00:F0B6   8   8   ASL A
00:F0B7   8   8   ASL A
00:F0B8   8   8   ASL A
00:F0B9   8   8   TSB $21
00:F0BB   8   8   LDX #$08
00:F0BD   8   8   LDY #$00
00:F0BF   8   8   LDA $20           ; The last iteration group uses the potentially reduced byte.
00:F0C1   8   8   LSR A
00:F0C2   8   8   BCC $00:F0C5
00:F0C4   8   8   INY
00:F0C5   8   8   DEX
00:F0C6   8   8   BNE $00:F0C1
00:F0C8   8   8   TYA
00:F0C9   8   8   AND #$01
00:F0CB   8   8   ASL A
00:F0CC   8   8   ASL A
00:F0CD   8   8   ASL A
00:F0CE   8   8   ASL A
00:F0CF   8   8   ASL A
00:F0D0   8   8   ASL A
00:F0D1   8   8   ASL A
00:F0D2   8   8   TSB $21           ; Complete the sixth byte. No progress flags are written.
```

### 00:F0D4

Apply the shared presentation variant to local scratch.

```asm
; Source    M   X   Instruction       Interpretation
00:F0D4   8   8   LDA $21           ; Use the variant selected before the five passes.
00:F0D6   8   8   AND #$03
00:F0D8   8   8   STA $3C
00:F0DA   8   8   ASL A
00:F0DB   8   8   ASL A
00:F0DC   8   8   ASL A
00:F0DD   8   8   ASL A
00:F0DE   8   8   ORA $3C
00:F0E0   8   8   STA $3C           ; Temporary +$3C will be reused as a cell accumulator.
00:F0E2   8   8   LDA $1C
00:F0E4   8   8   EOR $3C
00:F0E6   8   8   STA $1C           ; The first five bytes are updated in place.
00:F0E8   8   8   LDA $1D
00:F0EA   8   8   EOR $3C
00:F0EC   8   8   STA $1D
00:F0EE   8   8   LDA $1E
00:F0F0   8   8   EOR $3C
00:F0F2   8   8   STA $1E
00:F0F4   8   8   LDA $1F
00:F0F6   8   8   EOR $3C
00:F0F8   8   8   STA $1F
00:F0FA   8   8   LDA $20
00:F0FC   8   8   EOR $3C
00:F0FE   8   8   STA $20           ; The sixth remains unchanged during these writes.
```

### 00:F100

Map the sixteen cells in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
00:F100   8   8   LDX #$0F          ; X is the cell number and starts at fifteen.
00:F102   8   8   STZ $3C           ; Clear the cell accumulator on every pass.
00:F104   8   8   LDA $B47D,X       ; Each of six indexed sources has sixteen elements. Zero skips a rotation.
00:F107   8   8   BEQ $00:F110
00:F109   8   8   AND $1C
00:F10B   8   8   CMP $B47D,X
00:F10E   8   8   ROL $3C           ; Carry from the comparison enters the low bit.
00:F110   8   8   LDA $B48D,X
00:F113   8   8   BEQ $00:F11C
00:F115   8   8   AND $1D
00:F117   8   8   CMP $B48D,X
00:F11A   8   8   ROL $3C
00:F11C   8   8   LDA $B49D,X       ; The same X selects the third row.
00:F11F   8   8   BEQ $00:F128
00:F121   8   8   AND $1E
00:F123   8   8   CMP $B49D,X
00:F126   8   8   ROL $3C
00:F128   8   8   LDA $B4AD,X
00:F12B   8   8   BEQ $00:F134
00:F12D   8   8   AND $1F
00:F12F   8   8   CMP $B4AD,X
00:F132   8   8   ROL $3C
00:F134   8   8   LDA $B4BD,X
00:F137   8   8   BEQ $00:F140
00:F139   8   8   AND $20
00:F13B   8   8   CMP $B4BD,X
00:F13E   8   8   ROL $3C
00:F140   8   8   LDA $B4CD,X       ; The last source uses the sixth temporary byte.
00:F143   8   8   BEQ $00:F14C
00:F145   8   8   AND $21
00:F147   8   8   CMP $B4CD,X
00:F14A   8   8   ROL $3C
00:F14C   8   8   LDA $3C           ; Exactly three nonzero sources exist in each column of this revision.
00:F14E   8   8   STA $0C,X         ; The later cell update reads this local value.
00:F150   8   8   TXA
00:F151   8   8   ASL A
00:F152   8   8   ASL A
00:F153   8   8   ASL A
00:F154   8   8   CLC
00:F155   8   8   ADC $3C
00:F157   8   8   TAY               ; Y addresses one of eight entries for the current cell.
00:F158   8   8   LDA $B4ED,Y
00:F15B   8   8   STA $7EFFCB,X     ; This long destination is distinct from the local surface.
00:F15F   8   8   DEX
00:F160   8   8   BPL $00:F102      ; After cell zero, X=$FF sets N and clears Z.
00:F162   8   8   RTS               ; Return locally with byte A and indexes. D and DBR still identify the scene and bank six.
```

### 00:F342

First hunter record, zero or positive.

```asm
; Source    M   X   Instruction       Interpretation
00:F342   8   8   LDA $1FD8         ; Extract a possible stage nibble even on a recovered record.
00:F345   8   8   AND #$0F
00:F347   8   8   BEQ $00:F34F      ; A zero nibble skips only the stage calculation.
00:F349   8   8   DEC A
00:F34A   8   8   ASL A
00:F34B   8   8   ASL A
00:F34C   8   8   ASL A
00:F34D   8   8   TSB $1F
00:F34F   8   8   LDA $1FD8
00:F352   8   8   BMI $00:F35C      ; Read the sign of the full byte separately.
00:F354   8   8   BEQ $00:F360      ; A literal zero leaves the presence flag alone.
00:F356   8   8   LDA #$01
00:F358   8   8   TSB $1F
00:F35A   8   8   BRA $00:F360      ; Join the second record.
```

### 00:F35C

First hunter, recovered part.

```asm
; Source    M   X   Instruction       Interpretation
00:F35C   8   8   LDA #$80
00:F35E   8   8   TRB $1F           ; Clear one temporary bit and leave the source intact.
```

### 00:F360

Second hunter, zero or positive.

```asm
; Source    M   X   Instruction       Interpretation
00:F360   8   8   LDA $1FD7         ; Read the next lower address.
00:F363   8   8   AND #$0F
00:F365   8   8   BEQ $00:F36C
00:F367   8   8   DEC A
00:F368   8   8   ASL A
00:F369   8   8   ASL A
00:F36A   8   8   TSB $20
00:F36C   8   8   LDA $1FD7
00:F36F   8   8   BMI $00:F379      ; Recovered status again depends on the full byte.
00:F371   8   8   BEQ $00:F37D
00:F373   8   8   LDA #$02
00:F375   8   8   TSB $1F
00:F377   8   8   BRA $00:F37D      ; Continue to the final record.
```

### 00:F379

Second hunter, recovered part.

```asm
; Source    M   X   Instruction       Interpretation
00:F379   8   8   LDA #$01
00:F37B   8   8   TRB $20           ; Update the second hunter scratch byte.
```

### 00:F37D

Last hunter, zero or positive.

```asm
; Source    M   X   Instruction       Interpretation
00:F37D   8   8   LDA $1FD6         ; Use the lowest-addressed record last.
00:F380   8   8   AND #$0F
00:F382   8   8   BEQ $00:F38C
00:F384   8   8   DEC A
00:F385   8   8   ASL A
00:F386   8   8   ASL A
00:F387   8   8   ASL A
00:F388   8   8   ASL A
00:F389   8   8   ASL A
00:F38A   8   8   TSB $20
00:F38C   8   8   LDA $1FD6
00:F38F   8   8   BMI $00:F399      ; Separate negative, zero and positive records.
00:F391   8   8   BEQ $00:F39D
00:F393   8   8   LDA #$04
00:F395   8   8   TSB $1F
00:F397   8   8   BRA $00:F39D      ; Join the local finalization.
```

### 00:F399

Last recovered part and local return.

```asm
; Source    M   X   Instruction       Interpretation
00:F399   8   8   LDA #$02
00:F39B   8   8   TRB $20           ; Change the temporary byte only.
00:F39D   8   8   LDA $1F
00:F39F   8   8   EOR #$07          ; Invert three low flags.
00:F3A1   8   8   STA $1F
00:F3A3   8   8   RTS               ; Return to the all-weapons test.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-actor-4d.md`
- `docs/parity/native-code/x2/x2-hunter-rotation.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- X1PasswordScreen.Count is twelve and its first draw consumes a separate random value per slot. X2 prepares sixteen cells with one draw in this call. CampaignContext.ZeroParts stores recovered parts without the three hunter stage nibbles consumed here. Reusing either representation alone would miss native inputs.
- Probe the ordinary, full weapon and negative hunter flags. Assert one random call, eight ownership visits, five groups of eight shifts, sixteen descending writes to each region, indices below eight and unchanged progress. These checks neither publish the resulting screen contents nor run the separate input path.
- The purpose and lifetime of the second array at $7E:FFCB still need consumer traces. The all-weapons path changes a temporary byte. Its reachability with each possible hunter assignment and the ordering against an actual frame capture remain open.
