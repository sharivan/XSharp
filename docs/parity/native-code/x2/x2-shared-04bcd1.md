# X2 — Three X-Hunter attribute clocks and expiry values

Entry `$04:BCD1` at file offset `$023CD1` in the unheadered image. Agile, Serges and Violen supply Y=0, 1 and 2 at their respective body calls. D is the active body. DBR=$06 supplies the two three-byte tables, A and indexes are bytes. A zero +$35 returns immediately. Otherwise the service restores the matching attribute from bank $7F, clears bits one to three when frame bit one is set and decrements +$35. Expiry restores the unmasked attribute on the same visit and updates +$28. Stage nine uses $1F for all three. Other stages select seven, nine and fourteen in caller order.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hunter at D | +$35 | 1 | Remaining attribute clock, zero inactive. | `04:BCD1`, `04:BCE9` |
| Hunter at D | +$11 | 1 | Working attribute restored on every active visit and again on expiry. | `04:BCDC`, `04:BCE7`, `04:BCF1` |
| Hunter at D | +$28 | 1 | Expiry byte chosen by stage and body. | `04:BCFC`, `04:BD02` |
| Low WRAM | $09CC | 1 | Frame bit one controls the mask. | `04:BCDE` |
| Low WRAM | $1FAD | 1 | Stage nine forces the shared expiry value. | `04:BCF3` |
| Long WRAM | $7F:8300 + X | 1 | Runtime attribute addressed through the resource key. | `04:BCD8`, `04:BCED` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B918` | `D1 BC 04` | encoded | `04:BCD1` | `04:B917` | Apply the shared attribute and expiry update. |
| `29:9BFB` | `D1 BC 04` | encoded | `04:BCD1` | `29:9BFA` | Apply the shared attribute and expiry update. |
| `29:A3C5` | `D1 BC 04` | encoded | `04:BCD1` | `29:A3C4` | Apply the shared attribute and expiry update. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D019` | `035019` | `04:BCD5` | 3 | 1 | 1 | 3 | Attribute resource keys $49, $7E and $4E, selected by byte Y. |
| `06:D01C` | `03501C` | `04:BCFF` | 3 | 1 | 1 | 3 | Ordinary expiry values 7, 9 and 14. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B915

Agile body call.

```asm
; Source    M   X   Instruction       Interpretation
04:B915   8   8   LDY #$00          ; Select row 0.
04:B917   8   8   JSL $04BCD1       ; Apply the shared attribute and expiry update.
```

### 29:9BF8

Serges body call.

```asm
; Source    M   X   Instruction       Interpretation
29:9BF8   8   8   LDY #$01          ; Select row 1.
29:9BFA   8   8   JSL $04BCD1       ; Apply the shared attribute and expiry update.
```

### 29:A3C2

Violen body call.

```asm
; Source    M   X   Instruction       Interpretation
29:A3C2   8   8   LDY #$02          ; Select row 2.
29:A3C4   8   8   JSL $04BCD1       ; Apply the shared attribute and expiry update.
```

### 04:BCD1

Shared timer, phase mask and stage-nine expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:BCD1   8   8   LDA $35
04:BCD3   8   8   BEQ $04:BD04      ; A zero clock suppresses all writes.
04:BCD5   8   8   LDX $D019,Y       ; Read the resource key for this body.
04:BCD8   8   8   LDA $7F8300,X     ; Fetch the dynamic attribute from the keyed WRAM table.
04:BCDC   8   8   STA $11
04:BCDE   8   8   LDA $09CC
04:BCE1   8   8   LSR A
04:BCE2   8   8   LSR A             ; Carry receives original frame bit one.
04:BCE3   8   8   BCC $04:BCE9
04:BCE5   8   8   LDA #$0E
04:BCE7   8   8   TRB $11           ; Clear mask $0E only on the selected phase.
04:BCE9   8   8   DEC $35           ; Consume one active call.
04:BCEB   8   8   BNE $04:BD04      ; A nonzero clock preserves the just-computed attribute.
04:BCED   8   8   LDA $7F8300,X     ; Read the full attribute a second time on expiry.
04:BCF1   8   8   STA $11
04:BCF3   8   8   LDA $1FAD
04:BCF6   8   8   CMP #$09
04:BCF8   8   8   BNE $04:BCFF      ; All stages except nine select the body row.
04:BCFA   8   8   LDA #$1F
04:BCFC   8   8   STA $28           ; Stage nine overrides the row with $1F.
04:BCFE   8   8   RTL
```

### 04:BCFF

Normal expiry and common return.

```asm
; Source    M   X   Instruction       Interpretation
04:BCFF   8   8   LDA $D01C,Y       ; Load the selected body value.
04:BD02   8   8   STA $28           ; Write +$28 only at expiry.
04:BD04   8   8   RTL               ; Return long to the selected Hunter.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-pool-fa37-25.md`
- `docs/parity/native-code/x2/x2-pool-fa37-27.md`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- X2BossesModule has none of the three Hunter body IDs. Reusing a generic flash duration requires checking the final visit separately. A masked write can be undone immediately, even on a frame whose bit one is set.
- Test every caller with four low frame values and clocks zero, one, two and $FF in stages eight, nine and ten. Check individual attribute writes, the restored value, the table-selected X register and the expiry-only update. The observed state is the body record before later combat and display services.
- No local check bounds Y. The three immediate caller values establish the verified table extent. The initiating damage logic and the meaning of +$28 in later consumers need a separate combat trace.
