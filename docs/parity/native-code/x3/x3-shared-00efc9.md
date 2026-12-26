# X3 — Stage-end display inputs, work clear and two sixteen-byte presentation lists

$00:EFC9 (headerless file offset $006FC9). The existing screen dispatcher enters step zero at $00:EF27 with D=$1E58, DBR=$06, binary M8/X8. The work clear resets the local fields and preserves the persistent inventory above $1F75. One call to the shared random routine and five byte scans precede sixteen iterations in descending cell order. The short display call writes local choices for $00:F322 and a second list at $7E:FFCB..FFDA. This review concerns the normal presentation path and CPU traffic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FD1 | 1 | Ordinary parts in the low nibble and sub-tanks in the high nibble. | `00:EFC9`, `00:EFCC` |
| Low WRAM | $1FD4 | 1 | Heart Tank ownership flags. | `00:EFCE`, `00:EFD1` |
| Low WRAM | $1FBC + 2*i | 1 | Ownership bit six, i from seven to zero. | `00:EFD5`, `00:EFD7`, `00:EFDC`, `00:EFE0` |
| Low WRAM | $1FD3 | 1 | Nonzero progression latch. | `00:EFE8`, `00:EFEB`, `00:EFEF` |
| Low WRAM | $1FB2 | 1 | Two high progression bits read separately. | `00:EFF9`, `00:F002`, `00:F005` |
| Low WRAM | $1FD7 | 1 | Ride models and enhancement chips. | `00:F011`, `00:F014` |
| Low WRAM | $1FD8 | 1 | Six encounter-outcome flags. | `00:F00A`, `00:F00D`, `00:F00F` |
| Screen D=$1E58 | +$0C | 16 | Local choices consumed by the normal grid updater. | `00:F103`, `00:F389` |
| Screen D=$1E58 | +$1C | 6 | Presentation scratch. The last two bytes depend on the preceding clear. | `00:EFCC`, `00:EFD1`, `00:EFE6`, `00:EFF7`, `00:F014`, `00:F00F` |
| Screen D=$1E58 | +$3C | 1 | Temporary variant, then one local choice at a time. | `00:F08D`, `00:F095`, `00:F0B7`, `00:F101` |
| WRAM bank $7E | $FFCB | 16 | Separate retained display indices, ending at $FFDA. | `00:F110`, `00:EDF5`, `00:EDF9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EF28` | `41 88` | `00` | `00:8841` | `00:EF27` | Work clear. |
| `00:EF3F` | `C9 EF` | `00` | `00:EFC9` | `00:EF3E` | Presentation setup. |
| `00:EFF2` | `35 BE 04` | encoded | `04:BE35` | `00:EFF1` | Advance shared random state once. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B6A9` | `0336A9` | `00:F0B9` | 16 | 1 | 1 | 16 | One conditional field per cell for all sixteen cells. |
| `06:B6B9` | `0336B9` | `00:F0C5` | 16 | 1 | 1 | 16 | One conditional field per cell for all sixteen cells. |
| `06:B6C9` | `0336C9` | `00:F0D1` | 16 | 1 | 1 | 16 | One conditional field per cell for all sixteen cells. |
| `06:B6D9` | `0336D9` | `00:F0DD` | 16 | 1 | 1 | 16 | One conditional field per cell for all sixteen cells. |
| `06:B6E9` | `0336E9` | `00:F0E9` | 16 | 1 | 1 | 16 | One conditional field per cell for all sixteen cells. |
| `06:B6F9` | `0336F9` | `00:F0F5` | 16 | 1 | 1 | 16 | One conditional field per cell for all sixteen cells. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EF27

Existing step-zero handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:EF27   8   8   JSR $8841         ; Clear $09D8 through $1F75, including this screen record. Current D remains $1E58.
00:EF2A   8   8   INC $00           ; Activate the screen.
00:EF2C   8   8   LDA #$04
00:EF2E   8   8   STA $07
00:EF30   8   8   STA $04
00:EF32   8   8   LDA #$02
00:EF34   8   8   STA $01           ; Schedule step two before preparing the presentation.
00:EF36   8   8   LDA #$04
00:EF38   8   8   STA $1F23
00:EF3B   8   8   STA $1F22
00:EF3E   8   8   JSR $EFC9         ; The return is followed by a fresh immediate load. No output flag controls the next operation.
```

### 00:EFC9

Read live inventory and initialize presentation scratch.

```asm
; Source    M   X   Instruction       Interpretation
00:EFC9   8   8   LDA $1FD1         ; Use the parts and tank byte independently of current health capacity.
00:EFCC   8   8   STA $1C
00:EFCE   8   8   LDA $1FD4         ; Read heart ownership.
00:EFD1   8   8   STA $1D
00:EFD3   8   8   STZ $1E
00:EFD5   8   8   LDX #$0E          ; Start on the eighth weapon high byte.
00:EFD7   8   8   LDA $1FBC,X
00:EFDA   8   8   ASL A
00:EFDB   8   8   ASL A
00:EFDC   8   8   ROL $1E           ; Consume the ownership bit of each high byte.
00:EFDE   8   8   DEX
00:EFDF   8   8   DEX
00:EFE0   8   8   BPL $00:EFD7      ; Stride two, including index zero.
00:EFE2   8   8   LDA $1E
00:EFE4   8   8   EOR #$FF
00:EFE6   8   8   STA $1E           ; Keep the complemented ownership byte.
00:EFE8   8   8   LDA $1FD3
00:EFEB   8   8   BEQ $00:EFF1
00:EFED   8   8   LDA #$40
00:EFEF   8   8   TSB $21           ; A nonzero progress latch modifies the previously cleared scratch.
00:EFF1   8   8   JSL $04BE35       ; One shared random-state advance per display initialization.
00:EFF5   8   8   AND #$03
00:EFF7   8   8   STA $1F
00:EFF9   8   8   BIT $1FB2         ; BIT reads the sign of the progression byte.
00:EFFC   8   8   BPL $00:F002
00:EFFE   8   8   LDA #$04
00:F000   8   8   TSB $1F
00:F002   8   8   LDA $1FB2
00:F005   8   8   AND #$40
00:F007   8   8   ASL A
00:F008   8   8   TSB $21           ; Another status flag from that byte.
00:F00A   8   8   LDA $1FD8
00:F00D   8   8   AND #$3F          ; Only the low six outcome bits contribute here.
00:F00F   8   8   TSB $21
00:F011   8   8   LDA $1FD7
00:F014   8   8   TSB $20           ; The ride and chip flags are merged with the cleared byte. The caller’s reset matters for both TSB destinations.
```

### 00:F016

Byte scan for parts and tanks.

```asm
; Source    M   X   Instruction       Interpretation
00:F016   8   8   LDX #$08          ; Eight iterations regardless of the number of set bits.
00:F018   8   8   LDY #$00
00:F01A   8   8   LDA $1C           ; Read one working byte.
00:F01C   8   8   LSR A             ; Shift one bit into carry. Increment Y only for a set bit.
00:F01D   8   8   BCC $00:F020
00:F01F   8   8   INY
00:F020   8   8   DEX
00:F021   8   8   BNE $00:F01C
00:F023   8   8   TYA
00:F024   8   8   AND #$01
00:F026   8   8   ASL A
00:F027   8   8   ASL A
00:F028   8   8   ASL A
00:F029   8   8   TSB $1F           ; Merge the single parity bit into the presentation status.
```

### 00:F02B

Byte scan for hearts.

```asm
; Source    M   X   Instruction       Interpretation
00:F02B   8   8   LDX #$08          ; Eight iterations regardless of the number of set bits.
00:F02D   8   8   LDY #$00
00:F02F   8   8   LDA $1D           ; Read one working byte.
00:F031   8   8   LSR A             ; Shift one bit into carry. Increment Y only for a set bit.
00:F032   8   8   BCC $00:F035
00:F034   8   8   INY
00:F035   8   8   DEX
00:F036   8   8   BNE $00:F031
00:F038   8   8   TYA
00:F039   8   8   AND #$01
00:F03B   8   8   ASL A
00:F03C   8   8   ASL A
00:F03D   8   8   ASL A
00:F03E   8   8   ASL A
00:F03F   8   8   TSB $1F           ; Merge the single parity bit into the presentation status.
```

### 00:F041

Byte scan for weapons.

```asm
; Source    M   X   Instruction       Interpretation
00:F041   8   8   LDX #$08          ; Eight iterations regardless of the number of set bits.
00:F043   8   8   LDY #$00
00:F045   8   8   LDA $1E           ; Read one working byte.
00:F047   8   8   LSR A             ; Shift one bit into carry. Increment Y only for a set bit.
00:F048   8   8   BCC $00:F04B
00:F04A   8   8   INY
00:F04B   8   8   DEX
00:F04C   8   8   BNE $00:F047
00:F04E   8   8   TYA
00:F04F   8   8   AND #$01
00:F051   8   8   ASL A
00:F052   8   8   ASL A
00:F053   8   8   ASL A
00:F054   8   8   ASL A
00:F055   8   8   ASL A
00:F056   8   8   TSB $1F           ; Merge the single parity bit into the presentation status.
```

### 00:F058

Byte scan for outcomes.

```asm
; Source    M   X   Instruction       Interpretation
00:F058   8   8   LDX #$08          ; Eight iterations regardless of the number of set bits.
00:F05A   8   8   LDY #$00
00:F05C   8   8   LDA $21           ; Read one working byte.
00:F05E   8   8   LSR A             ; Shift one bit into carry. Increment Y only for a set bit.
00:F05F   8   8   BCC $00:F062
00:F061   8   8   INY
00:F062   8   8   DEX
00:F063   8   8   BNE $00:F05E
00:F065   8   8   TYA
00:F066   8   8   AND #$01
00:F068   8   8   ASL A
00:F069   8   8   ASL A
00:F06A   8   8   ASL A
00:F06B   8   8   ASL A
00:F06C   8   8   ASL A
00:F06D   8   8   ASL A
00:F06E   8   8   TSB $1F           ; Merge the single parity bit into the presentation status.
```

### 00:F070

Byte scan for ride and chip flags.

```asm
; Source    M   X   Instruction       Interpretation
00:F070   8   8   LDX #$08          ; Eight iterations regardless of the number of set bits.
00:F072   8   8   LDY #$00
00:F074   8   8   LDA $20           ; Read one working byte.
00:F076   8   8   LSR A             ; Shift one bit into carry. Increment Y only for a set bit.
00:F077   8   8   BCC $00:F07A
00:F079   8   8   INY
00:F07A   8   8   DEX
00:F07B   8   8   BNE $00:F076
00:F07D   8   8   TYA
00:F07E   8   8   AND #$01
00:F080   8   8   ASL A
00:F081   8   8   ASL A
00:F082   8   8   ASL A
00:F083   8   8   ASL A
00:F084   8   8   ASL A
00:F085   8   8   ASL A
00:F086   8   8   ASL A
00:F087   8   8   TSB $1F           ; Merge the single parity bit into the presentation status.
```

### 00:F089

Prepare the five working bytes for cell lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:F089   8   8   LDA $1F
00:F08B   8   8   AND #$03
00:F08D   8   8   STA $3C           ; Use the shared variant for this one display.
00:F08F   8   8   ASL A
00:F090   8   8   ASL A
00:F091   8   8   ASL A
00:F092   8   8   ASL A
00:F093   8   8   ORA $3C
00:F095   8   8   STA $3C           ; The following five byte operations update only local scratch.
00:F097   8   8   LDA $1C
00:F099   8   8   EOR $3C
00:F09B   8   8   STA $1C
00:F09D   8   8   LDA $1D
00:F09F   8   8   EOR $3C
00:F0A1   8   8   STA $1D
00:F0A3   8   8   LDA $1E
00:F0A5   8   8   EOR $3C
00:F0A7   8   8   STA $1E
00:F0A9   8   8   LDA $21
00:F0AB   8   8   EOR $3C
00:F0AD   8   8   STA $21
00:F0AF   8   8   LDA $20
00:F0B1   8   8   EOR $3C
00:F0B3   8   8   STA $20           ; The original inventory bytes remain intact.
```

### 00:F0B5

Six conditional readers per cell and two output arrays.

```asm
; Source    M   X   Instruction       Interpretation
00:F0B5   8   8   LDX #$0F          ; Begin at cell fifteen.
00:F0B7   8   8   STZ $3C           ; Reset the local index at the beginning of each iteration.
00:F0B9   8   8   LDA $B6A9,X       ; Each of the six short reads uses DBR=$06 and the current cell number.
00:F0BC   8   8   BEQ $00:F0C5      ; A zero mask skips this field, including the rotation.
00:F0BE   8   8   AND $1C
00:F0C0   8   8   CMP $B6A9,X
00:F0C3   8   8   ROL $3C           ; For an active field the compare supplies carry to the local byte.
00:F0C5   8   8   LDA $B6B9,X       ; Second field.
00:F0C8   8   8   BEQ $00:F0D1
00:F0CA   8   8   AND $1D
00:F0CC   8   8   CMP $B6B9,X
00:F0CF   8   8   ROL $3C
00:F0D1   8   8   LDA $B6C9,X       ; Third field.
00:F0D4   8   8   BEQ $00:F0DD
00:F0D6   8   8   AND $1E
00:F0D8   8   8   CMP $B6C9,X
00:F0DB   8   8   ROL $3C
00:F0DD   8   8   LDA $B6D9,X       ; Fourth field.
00:F0E0   8   8   BEQ $00:F0E9
00:F0E2   8   8   AND $1F
00:F0E4   8   8   CMP $B6D9,X
00:F0E7   8   8   ROL $3C
00:F0E9   8   8   LDA $B6E9,X       ; Fifth field.
00:F0EC   8   8   BEQ $00:F0F5
00:F0EE   8   8   AND $20
00:F0F0   8   8   CMP $B6E9,X
00:F0F3   8   8   ROL $3C
00:F0F5   8   8   LDA $B6F9,X       ; Sixth field.
00:F0F8   8   8   BEQ $00:F101
00:F0FA   8   8   AND $21
00:F0FC   8   8   CMP $B6F9,X
00:F0FF   8   8   ROL $3C
00:F101   8   8   LDA $3C
00:F103   8   8   STA $0C,X         ; Store the local choice at $1E64+X.
00:F105   8   8   TXA
00:F106   8   8   ASL A
00:F107   8   8   ASL A
00:F108   8   8   ASL A
00:F109   8   8   CLC
00:F10A   8   8   ADC $3C
00:F10C   8   8   TAY
00:F10D   8   8   LDA $B719,Y       ; The sixteen groups each contain eight label alternatives. The active screen repeats this lookup.
00:F110   8   8   STA $7EFFCB,X     ; Store the selected display index in the long WRAM array.
00:F114   8   8   DEX
00:F115   8   8   BPL $00:F0B7      ; Include cell zero.
00:F117   8   8   RTS               ; RTS with X=$FF, N set and Z clear. Y is the final table offset and A low the corresponding label. C/V reflect the final offset addition. D, DBR and widths unchanged.
```

### 00:F387

Active grid consumer.

```asm
; Source    M   X   Instruction       Interpretation
00:F387   8   8   LDX $0B
00:F389   8   8   LDA $1E64,X       ; The grid reads the local choice, not the long WRAM byte.
00:F38C   8   8   STA $0000
00:F38F   8   8   LDA $0B
00:F391   8   8   ASL A
00:F392   8   8   ASL A
00:F393   8   8   ASL A
00:F394   8   8   CLC
00:F395   8   8   ADC $0000
00:F398   8   8   TAX
00:F399   8   8   LDA $B719,X       ; Resolve it again using the cell index.
00:F39C   8   8   TAX
```

### 00:EDF3

Separate screen initialization.

```asm
; Source    M   X   Instruction       Interpretation
00:EDF3   8   8   LDX #$0F
00:EDF5   8   8   LDA $7EFFCB,X     ; This other screen copies the long array into its own sixteen-byte work list.
00:EDF9   8   8   STA $1C,X
00:EDFB   8   8   DEX
00:EDFC   8   8   BPL $00:EDF5      ; Again the order is descending.
```

## Sources

- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-shared-008824.md`
- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-actor-46.md`
- `docs/parity/native-code/x3/x3-actor-47.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x2/x2-shared-00f013.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Demos/BizHawkImport.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`

## Open questions

- Regression. Run step zero from a dirty screen record with representative progression flags. Check one random call, eight weapon reads, five fixed-length byte scans, both descending write spans and unchanged source inventory. Pass the result to the real grid reader and compare its animation selections in memory. The test exports no display strings.
- BizHawkStart and BizHawkImport read X3 armor and ride flags at $1FD1 and $1FD7. The display additionally reads heart ownership, eligible weapon bits and several encounter outcomes. Compare screen inputs against the original WRAM snapshot before reducing these to a managed inventory model.
- X2 $00:F013 also constructs sixteen cells using one random advance. Its extra hunter-record call and different inventory addresses do not occur here. The X1PasswordScreen model uses twelve cells. This review makes no claim about restoration, acceptance of entered data or the final rendered screen.
