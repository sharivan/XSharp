# X2 — Charge palette requests, next selector and stored-shot event

Entry `$08:BE18` at file offset `$043E18` in the unheadered image. The JSR at $08:BBD4 runs after the stored-shot check and before the projectile-count gate. With D=$09D8, DBR=$06, M8/X8 and binary mode, a nonzero +$5B enables predecrement of +$5A. On zero, reload two and use the current +$82 as a byte offset into $06:AF88. Nonzero words call $01:8000 with X=$0010. A zero word chooses $01:8011 with Y=$0100 plus the selected weapon byte. Both restore caller width. The subsequent STZ $00A1 and INC $00A2 are word operations. The result is $00A1=0, $00A2=1 and unchanged $00A3. Change +$82 by XOR two only after the copy. Continue into the existing stored-shot event check at $08:BE58 with byte registers.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$33 | 1 | Selected weapon offset for the ordinary palette. | `08:BE3C`, `08:BE3E` |
| Player at $09D8 | +$5A | 1 | Display countdown. Reload two. | `08:BE1C`, `08:BE22` |
| Player at $09D8 | +$5B | 1 | Any nonzero level enables the timer. Only level one can issue the periodic event. | `08:BE18`, `08:BE58` |
| Player at $09D8 | +$82 | 1 | Current table byte offset, then the next after the copy. | `08:BE24`, `08:BE52`, `08:BE56` |
| Player at $09D8 | +$8E | 2 | First and second stock bytes. | `08:BE5E`, `08:BE62` |
| Low WRAM | $00A1 | 3 | Overlapping word stores update the two request bytes without changing $A3. | `08:BE34`, `08:BE37`, `08:BE4A`, `08:BE4D` |
| Low WRAM | $09CC | 1 | Shared modulo-sixteen event gate. | `08:BE66`, `08:BE69` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:BBD5` | `18 BE` | `08` | `08:BE18` | `08:BBD4` | Advance the display and check the periodic event. |
| `08:BE31` | `00 80 01` | encoded | `01:8000` | `08:BE30` | Run the biased descriptor copier. |
| `08:BE47` | `11 80 01` | encoded | `01:8011` | `08:BE46` | Run the unbiased descriptor copier. |
| `08:BE70` | `49 85 00` | encoded | `00:8549` | `08:BE6F` | Request event seven. The event service owns its return flags. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:AF88` | `032F88` | `08:BE28` | 4 | 2 | 2 | 8 | Even offsets 0, 2, 4 and 6 yield $0136, zero, $0138 and zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:BBD4

Buster path before its projectile gate.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD4   8   8   JSR $BE18         ; Advance the display and check the periodic event.
```

### 08:BE18

Level gate, predecrement and lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:BE18   8   8   LDA $5B           ; Skip the timer when the display level is zero.
08:BE1A   8   8   BEQ $08:BE58
08:BE1C   8   8   DEC $5A           ; The initial period can differ from the reload.
08:BE1E   8   8   BNE $08:BE58
08:BE20   8   8   LDA #$02
08:BE22   8   8   STA $5A           ; Reload two only on expiry.
08:BE24   8   8   LDX $82           ; Read the old selector as a byte before widening.
08:BE26   8   8   REP #$30
08:BE28  16  16   LDY $AF88,X       ; Load a little-endian request word from DBR $06.
08:BE2B  16  16   BEQ $08:BE3C      ; A zero request chooses the selected weapon program.
```

### 08:BE2D

Nonzero request.

```asm
; Source    M   X   Instruction       Interpretation
08:BE2D  16  16   LDX #$0010        ; Destination bias is twice $10 in bytes.
08:BE30  16  16   JSL $018000       ; Run the biased descriptor copier.
08:BE34  16  16   STZ $00A1         ; Clear both request bytes.
08:BE37  16  16   INC $00A2         ; Increment a word starting one byte later. Its low byte was just cleared.
08:BE3A  16  16   BRA $08:BE50      ; Join the common selector toggle.
```

### 08:BE3C

Normal weapon request.

```asm
; Source    M   X   Instruction       Interpretation
08:BE3C  16  16   LDA $33
08:BE3E  16  16   AND #$00FF        ; Remove the adjacent player byte.
08:BE41  16  16   CLC
08:BE42  16  16   ADC #$0100        ; Add $0100 to the selected weapon offset.
08:BE45  16  16   TAY
08:BE46  16  16   JSL $018011       ; Run the unbiased descriptor copier.
08:BE4A  16  16   STZ $00A1         ; Clear $A1 and $A2 together.
08:BE4D  16  16   INC $00A2         ; Reassert only $A2.
```

### 08:BE50

Return to the existing stored-shot check.

```asm
; Source    M   X   Instruction       Interpretation
08:BE50  16  16   SEP #$30          ; Restore byte widths.
08:BE52   8   8   LDA $82
08:BE54   8   8   EOR #$02          ; Exchange index 0 with 2 or 4 with 6 for the next request.
08:BE56   8   8   STA $82           ; Fall through to $08:BE58.
```

### 08:BE58

Event gate shared with the buster storage review.

```asm
; Source    M   X   Instruction       Interpretation
08:BE58   8   8   LDA $5B
08:BE5A   8   8   CMP #$01          ; Require level one.
08:BE5C   8   8   BNE $08:BE73
08:BE5E   8   8   LDA $8E           ; First stock must have cleared.
08:BE60   8   8   BNE $08:BE73
08:BE62   8   8   LDA $8F           ; Second stock must remain.
08:BE64   8   8   BEQ $08:BE73
08:BE66   8   8   LDA $09CC
08:BE69   8   8   AND #$0F          ; Admit only a zero low nibble.
08:BE6B   8   8   BNE $08:BE73
08:BE6D   8   8   LDA #$07
08:BE6F   8   8   JSL $008549       ; Request event seven. The event service owns its return flags.
08:BE73   8   8   RTS               ; Return short on all paths.
```

## Sources

- `docs/parity/native-code/x2/x2-buster-storage.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Entities/PlayerBusterCharge.cs`
- `XSharp.Tests/X3BusterChargeTests.cs`
- `tools/parity/test_x2_bank08_player.py`

## Open questions

- The native timer and selector agree with SnesBusterChargeControl.Step for the tested sequence. HighlightPalette reads the post-update index. It indicates the next program, which can be opposite to the program just applied. With +$5A=1, +$5B=1, +$82=4 and weapon $0C the ROM applies $0138 then leaves index 6. Two updates later it restores $010C then leaves index 4. UpdateNativeChargeEffects uses HighlightPalette when choosing the host palette. Compare the actual presentation boundary and interrupt upload, including saves between the requests.
- Probe the four normal indices, the real descriptor copiers and all 32 destination bytes from $0420 through $043F. A normal level-four start initializes timer four and selector zero. Three updates make no palette call. The fourth applies $0136. An artificial initial timer zero wraps to $FF. Disabled levels do not decrement it.
- With level one, +$8E zero and +$8F nonzero, the command hook observes event seven at counters 0, 16 and 32 over 48 visits. The code tests the shared $09CC clock. The host supplies Engine.FrameCounter. Capture both across lag or paused updates to check their relationship. The probe consumes no audio.
