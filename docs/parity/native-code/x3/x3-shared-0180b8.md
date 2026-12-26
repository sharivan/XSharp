# X3 — Symmetric main-screen mask runs during optional entry

$01:80B8 (headerless file offset $0080B8). The stage-entry controller prepares 96 channel-7 tables on the uninterrupted path. Build n, counted from one, emits $17 for 111−n lines, $16 for 2n lines and $17 for 111−n lines. That describes 222 lines on every build. The calculation starting at 224 only controls a split test. The last stored length comes from a fresh load of the first counter. D=$0D18, DBR=$06, binary M8/X8. This is X3 optional scene state, independent of the nine actor requests timed in the companion note.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller $0D18 | +$29 | 1 | Outer count reused on both sides. | `80:BFC0`, `01:80BA`, `01:80F3`, `01:8104` |
| Controller $0D18 | +$2A | 1 | Center count before any split. | `80:BFC2`, `01:80D4`, `01:80D6`, `01:80F6` |
| Controller $0D18 | +$35 | 1 | Independent phase countdown. | `80:C009`, `80:C011`, `80:C029` |
| Low WRAM | $08D1 | 7 | First channel descriptor. $7E:2156 processes this slot as channel 7. | `80:BFF7`, `80:BFFD` |
| Low WRAM | $0000 | 1 | Split mask. This is absolute scratch even while D is nonzero. | `01:80C4`, `01:80E0`, `01:80FE`, `01:811A` |
| Low WRAM | $0952 | 80 | Staging area. $7E:2314 can copy 80 bytes to $0902. Only 7 or 9 bytes including the terminator are rebuilt on the normal path. | `01:80CA`, `01:80CF`, `01:80E6`, `01:80EB`, `01:8106`, `01:810B`, `01:8110`, `01:8117`, `01:811D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:C004` | `B8 80 01` | encoded | `01:80B8` | `80:C003` | First build. |
| `80:C016` | `B8 80 01` | encoded | `01:80B8` | `80:C015` | Repeat. |
| `80:C02C` | `9A 81 01` | encoded | `01:819A` | `80:C02B` | Transition helper. |
| `80:C030` | `A6 81 01` | encoded | `01:81A6` | `80:C02F` | Second transition helper. |
| `80:C038` | `24 88` | `80` | `80:8824` | `80:C037` | Descriptor reset. |
| `01:80C8` | `14 81` | `01` | `01:8114` | `01:80C7` | First split. |
| `01:80E4` | `14 81` | `01` | `01:8114` | `01:80E3` | Middle split. |
| `01:8102` | `14 81` | `01` | `01:8114` | `01:8101` | Final split. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9B6A` | `031B6A` | `80:BFFD` | 7 | 1 | 1 | 7 | Nonzero descriptor tag, mode zero, B-bus port $2C, direct source $00:0902 and zero indirect bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:BFBA

Earlier controller phase initializes both byte counters.

```asm
; Source    M   X   Instruction       Interpretation
80:BFBA   8   8   LDA #$18          ; Independent group wait.
80:BFBC   8   8   STA $35
80:BFBE   8   8   LDA #$6F          ; Seed both outer spans from a single byte.
80:BFC0   8   8   STA $29
80:BFC2   8   8   STZ $2A           ; Middle starts empty.
```

### 80:BFF1

Install the descriptor and publish the first table before starting the countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:BFF1   8   8   PHB               ; Save the calling data bank.
80:BFF2   8   8   REP #$30
80:BFF4  16  16   LDX #$9B6A
80:BFF7  16  16   LDY #$08D1
80:BFFA  16  16   LDA #$0006
80:BFFD  16  16   MVN $06,$00       ; Move seven bytes from $06:9B6A to $00:08D1. The direct-mode source is $00:0902, distinct from the staging area.
80:C000  16  16   SEP #$30
80:C002   8   8   PLB               ; Restore DBR before the first long call.
80:C003   8   8   JSL $0180B8       ; Build one. No decrement of the new timer yet.
80:C007   8   8   LDA #$60
80:C009   8   8   STA $35           ; Set the next phase to count down from 96.
80:C00B   8   8   LDA #$06
80:C00D   8   8   STA $00D3         ; Even phase offset six.
80:C010   8   8   RTS
```

### 80:C011

Repeat on nonterminal ticks only.

```asm
; Source    M   X   Instruction       Interpretation
80:C011   8   8   DEC $35           ; The last build runs when this becomes one.
80:C013   8   8   BEQ $80:C01A      ; Skip the builder on zero.
80:C015   8   8   JSL $0180B8       ; 95 further calls when uninterrupted.
80:C019   8   8   RTS
```

### 80:C01A

Transition after the last build.

```asm
; Source    M   X   Instruction       Interpretation
80:C01A   8   8   LDA #$17
80:C01C   8   8   STA $00C1         ; Restore the ordinary main-screen shadow.
80:C01F   8   8   STZ $00C9         ; Clear the color-window control shadow.
80:C022   8   8   LDA #$3F
80:C024   8   8   STA $00CA         ; Enable the six color-math sources in the shadow.
80:C027   8   8   LDA #$1F
80:C029   8   8   STA $35
80:C02B   8   8   JSL $01819A
80:C02F   8   8   JSL $0181A6
80:C033   8   8   PEA $0000         ; Switch to D zero before channel cleanup.
80:C036   8   8   PLD
80:C037   8   8   JSR $8824         ; Remove the old descriptor through the existing reset service.
```

### 01:80B8

Emit the active prefix at $0952. Each split is a single conditional call.

```asm
; Source    M   X   Instruction       Interpretation
01:80B8   8   8   LDX #$00          ; X walks bytes, independent of the old terminator.
01:80BA   8   8   DEC $29           ; Leading count wraps as a byte. No clamp or explicit handling of zero.
01:80BC   8   8   LDA $29
01:80BE   8   8   CMP #$80
01:80C0   8   8   BCC $01:80CA      ; Always taken under this caller’s initial conditions.
01:80C2   8   8   LDY #$17
01:80C4   8   8   STY $0000
01:80C7   8   8   JSR $8114         ; A synthetic large first span emits an extra pair before the remainder.
01:80CA   8   8   STA $0952,X       ; Count for the first $17 run.
01:80CD   8   8   LDA #$17
01:80CF   8   8   STA $0953,X
01:80D2   8   8   INX
01:80D3   8   8   INX
01:80D4   8   8   INC $2A           ; Two increments expand the center by two each visit.
01:80D6   8   8   INC $2A
01:80D8   8   8   LDA $2A
01:80DA   8   8   CMP #$80
01:80DC   8   8   BCC $01:80E6      ; Middle first needs a split on build 64.
01:80DE   8   8   LDY #$16
01:80E0   8   8   STY $0000
01:80E3   8   8   JSR $8114         ; Preserve the mask in scratch while the helper handles the prefix.
01:80E6   8   8   STA $0952,X       ; Middle count, possibly reduced by 127.
01:80E9   8   8   LDA #$16
01:80EB   8   8   STA $0953,X       ; $16 clears BG1 relative to $17, keeping BG2, BG3 and OBJ.
01:80EE   8   8   INX
01:80EF   8   8   INX
01:80F0   8   8   LDA #$E0
01:80F2   8   8   SEC
01:80F3   8   8   SBC $29
01:80F5   8   8   SEC               ; Subtract the unsplit center count with a fresh SEC.
01:80F6   8   8   SBC $2A
01:80F8   8   8   CMP #$80
01:80FA   8   8   BCC $01:8104      ; The tested remainder is 113−n on the uninterrupted path. This branch is always taken there.
01:80FC   8   8   LDY #$17
01:80FE   8   8   STY $0000
01:8101   8   8   JSR $8114         ; Outside that range this can emit a prefix whose reduced length is discarded.
01:8104   8   8   LDA $29           ; Reload the leading count unchanged. This is two less than the tested remainder on normal visits.
01:8106   8   8   STA $0952,X
01:8109   8   8   LDA #$17
01:810B   8   8   STA $0953,X
01:810E   8   8   INX
01:810F   8   8   INX
01:8110   8   8   STZ $0952,X       ; Zero terminator. Stale bytes beyond it are untouched.
01:8113   8   8   RTL               ; A=$17 with B preserved. N/Z from the last INX, X=6 or 8 normally. C from the last compare or helper subtraction and V from the last SBC. Y and $0000 retain the last split mask if any. D, DBR and widths unchanged.
```

### 01:8114

Emit a 127-line prefix and return the excess in A.

```asm
; Source    M   X   Instruction       Interpretation
01:8114   8   8   PHA               ; Preserve the input count.
01:8115   8   8   LDA #$7F
01:8117   8   8   STA $0952,X       ; Maximum positive seven-bit count.
01:811A   8   8   LDA $0000
01:811D   8   8   STA $0953,X       ; Mask supplied by the caller.
01:8120   8   8   INX
01:8121   8   8   INX
01:8122   8   8   PLA
01:8123   8   8   SEC
01:8124   8   8   SBC #$7F          ; One subtraction only. An input of $FF returns $80.
01:8126   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-69.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-shared-008824.md`
- `docs/parity/native-code/x3/x3-shared-01819a.md`
- `XSharp/Engine/Demos/X3StageOpening.cs`
- `XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs`

## Open questions

- Regression. Run all 96 builds and the terminal decrement. Check both sides at every visit and the split at 64. Execute the relocated descriptor scanner and staging copy to verify $4370..74, $4377, $420C and the actual $0902 table. Force both normally unreachable split sites with synthetic counters.
- X3StageOpening documents the checked Catfish READY path. SnesWindowColorFrame exposes one MainScreen mask on the frame. Compare a capture of the optional entry with per-line BG1 visibility, including the last two scanlines and the early-input shortcut, before treating a frame-wide mask as equivalent.
- The CPU probes record channel setup and copied lengths. They do not run the PPU or infer the scanline of the first visible change.
