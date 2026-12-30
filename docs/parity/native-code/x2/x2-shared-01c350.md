# X2 — Pararoid S-38 defeat pose, clock parity and terminal queue exclusion

X2 USA, $01:C350 at headerless file offset $00C350. The free body remains active at a fixed position through the explosion sequence. The lethal visit displays unconditionally in range. A nonzero remaining counter then admits only even logic clocks, with a fresh pointer in the ordinary display queue. The terminal clear prevents another body submission.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Body lifecycle. Zero after the final clear. | `01:C31E`, `01:C323`, `01:C352` |
| Actor direct page | +$02 | 1 | Defeat substep. | `01:C981`, `01:C990` |
| Actor direct page | +$2C | 1 | Remaining visits, also the parity gate. | `01:C347`, `01:C98C`, `01:C9B1` |
| Actor direct page | +$12 | 1 | Display group byte. | `00:D886` |
| Low WRAM | $09CC | 1 | Logic clock sampled after decrement. | `01:C34B` |
| Low WRAM | $0740 | 64 | Group-zero slot addresses. | `00:D8BC` |
| Low WRAM | $0800 | 64 | Group-six slot addresses. | `00:D8FB` |
| Low WRAM | $00E9 | 1 | Group-zero count. | `00:D8B0`, `00:D8C1` |
| Low WRAM | $00EC | 1 | Group-six count. | `00:D8EF`, `00:D900` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Group 0. |
| `00:D895` | `EF D8` | `00` | `00:D8EF` | `00:D88C` | Group 6. |
| `01:C357` | `59 D8 00` | encoded | `00:D859` | `01:C356` | Range service. |
| `01:C9AE` | `0B E1 08` | encoded | `08:E10B` | `01:C9AD` | Gated effect. |
| `01:C9D1` | `F5 DF 08` | encoded | `08:DFF5` | `01:C9D0` | Row-one drop. |
| `01:C9D5` | `5C DB 00` | encoded | `00:DB5C` | `01:C9D4` | Body retirement. |
| `01:C35F` | `81 C9` | `01` | `01:C981` | `01:C320` | Defeat. |
| `01:C986` | `8A C9` | `01` | `01:C98A` | `01:C983` | First visit. |
| `01:C988` | `92 C9` | `01` | `01:C992` | `01:C983` | Later visits. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C31A

D=$0D18, DBR=$06. Dispatch the body before deciding whether to scan.

```asm
; Source    M   X   Instruction       Interpretation
01:C31A   8   8   LDA $35
01:C31C   8   8   TSB $11
01:C31E   8   8   LDX $01
01:C320   8   8   JSR ($C35B,X)     ; Defeat offset four selects the $C981 dispatcher.
01:C323   8   8   LDA $01           ; Re-read the mode after the action. The terminal clear produces zero.
01:C325   8   8   CMP #$04
01:C327   8   8   BEQ $01:C347      ; While mode four survives, skip both contact calls.
01:C329   8   8   LDA $33
01:C32B   8   8   BNE $01:C347      ; After clearing, the zero gate permits a final pass through the services.
```

### 01:C347

Visibility depends on the remaining count, clock parity and a live mode.

```asm
; Source    M   X   Instruction       Interpretation
01:C347   8   8   LDA $2C           ; +$2C stays zero on the lethal visit itself.
01:C349   8   8   BEQ $01:C352      ; Zero skips the parity test.
01:C34B   8   8   LDA $09CC
01:C34E   8   8   AND #$01
01:C350   8   8   BNE $01:C35A      ; Odd values exit when the count is nonzero.
01:C352   8   8   LDA $01
01:C354   8   8   BEQ $01:C35A      ; Zero mode exits after retirement.
01:C356   8   8   JML $00D859       ; Otherwise run the normal range and queue service.
```

### 01:C35A

No display request.

```asm
; Source    M   X   Instruction       Interpretation
01:C35A   8   8   RTL               ; Return directly.
```

### 01:C981

Dispatch the defeat step.

```asm
; Source    M   X   Instruction       Interpretation
01:C981   8   8   LDX $02
01:C983   8   8   JMP ($C986,X)     ; Offsets zero and two.
```

### 01:C98A

Initialize once, request gated effects, then decrement.

```asm
; Source    M   X   Instruction       Interpretation
01:C98A   8   8   LDA #$B4
01:C98C   8   8   STA $2C           ; Store 180 on F+1.
01:C98E   8   8   LDA #$02
01:C990   8   8   STA $02           ; Next visit dispatches to $C992.
01:C992   8   8   REP #$20
01:C994  16   8   LDA #$FFFC
01:C997  16   8   STA $0000         ; Horizontal offset minus four.
01:C99A  16   8   STZ $0002
01:C99D  16   8   LDA #$0010
01:C9A0  16   8   STA $0004         ; Both offset masks are $10.
01:C9A3  16   8   STA $0006
01:C9A6  16   8   SEP #$20
01:C9A8   8   8   LDA #$0F
01:C9AA   8   8   STA $0008         ; Use the low nibble as the effect gate.
01:C9AD   8   8   JSL $08E10B       ; The effect request precedes the decrement.
01:C9B1   8   8   DEC $2C           ; The first observed end-of-visit value is 179.
01:C9B3   8   8   BNE $01:C9D8      ; F+180 is the first zero.
01:C9B5   8   8   REP #$20
01:C9B7  16   8   LDA $7FCDB1
01:C9BB  16   8   STA $1E70         ; Restore maximum camera X.
01:C9BE  16   8   LDA $7FCDB3
01:C9C2  16   8   STA $1E78         ; Restore the upper Y bound.
01:C9C5  16   8   LDA $7FCDB5
01:C9C9  16   8   STA $1E7E         ; Restore the lower Y bound.
01:C9CC  16   8   SEP #$20
01:C9CE   8   8   LDA #$01
01:C9D0   8   8   JSL $08DFF5       ; Use row one for the drop.
01:C9D4   8   8   JSL $00DB5C       ; Release the body slot before returning.
01:C9D8   8   8   RTS
```

### 00:D884

Common display group dispatch after range acceptance.

```asm
; Source    M   X   Instruction       Interpretation
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Group six before release, zero for the free body.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Use the byte as a table displacement.
```

### 00:D8B0

Group 0 queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Only the available path occurs for this body.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC               ; TDC with M16, X8.
00:D8BC  16   8   STA $0740,X       ; Store the body address at $0740,X.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Publish the new count.
00:D8C4   8   8   RTL
```

### 00:D8EF

Group 6 queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D8EF   8   8   LDA $00EC
00:D8F2   8   8   CMP #$20
00:D8F4   8   8   BCS $00:D903      ; Only the available path occurs for this body.
00:D8F6   8   8   ASL A
00:D8F7   8   8   TAX
00:D8F8   8   8   REP #$20
00:D8FA  16   8   TDC               ; TDC with M16, X8.
00:D8FB  16   8   STA $0800,X       ; Store the body address at $0800,X.
00:D8FE  16   8   SEP #$20
00:D900   8   8   INC $00EC         ; Publish the new count.
00:D903   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-shared-0489e9.md`
- `docs/parity/native-code/x2/x2-shared-048994.md`
- `docs/parity/native-code/x2/x2-shared-01c666.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-shared-01c9b1.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_pararoid_receivers.py`
- `tools/parity/test_x2_pararoid_release.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38CenterVisual.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `tools/parity/test_x2_pararoid_teardown.py`

## Open questions

- Stage 01 markers 62 and 118 independently, using the aligned single-encounter test_x2_pararoid_tube fixture. Start at visit 2197. Use the test_x2_pararoid_receivers approaches. Keep the pad mapper, $00:CE73 scheduler and camera motion through cleanup. The main runs change only center HP 30 to 3 before launching on 2726 or 2492 and saved body HP 36 to 1 before launching on 3037 or 2806. Both attacks are one-visit held $4000 inputs. Clock and queue setup are supplied every visit. These controls isolate the last hit of each phase. They omit the preceding damage history, other room actors and display hardware.
- T is the center hit on 2743 or 2507. The chassis still has to signal acceptance at G, observed on 2923 or 2690. Body action $0E is requested at G+130. The first free body visit F is G+131, on 3054 or 2821. The second shot is timed to hit on F.
- B98. In both runs the body is in group six through G+130. At F its group is zero and index $B2 is submitted even at #62 where the low clock byte is $BD. At #118 that byte is $D4. From F+1 through F+179 the same index stays at (2999,426) or (4011,1962). HP is $80 and +$30 stays zero. The counter at +$2C runs 179 down to 1. The body ends each even clock with +$0E=$81 and one new queue pointer. On odd clocks +$0E=$01 and there is no pointer. This yields 90 alternate submissions in the first case and 89 in the second, in addition to F.
- At F+180, on visits 3234 and 3001, the header and display word both clear. The two shared contact calls still run with no recorded hit. The display branch skips the retired body, including at the second deployment's even terminal tick $88. Both zero-seed runs produce ID $02 subtype two at $1518 at the body position. Earlier isolated tests exercise additional draw outcomes and pool pressure.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison only. PararoidS38.OnBreak sets Visible to false before BeginDefeat. UpdateController delegates to PararoidS38Arena.AdvanceDefeat while defeating. The reviewed path has a 180-update clock and an explicit item drop but no body visibility alternation. Verify the parity of the logic counter and the lethal update separately in a live engine trace. Queue submission alone cannot establish the final rendered image.
