# X3 — Acquisition setup, skip timing and two ignored armor checks

$00:A646 (headerless file offset $002646). In X3 USA a completion visit with $1FD5 zero and stage nonzero reaches $00:9DD2 after the first reset. The JSR to $A5C5 runs the acquisition task to its own return before $9DD5 resets again. The caller has byte A and indices, DBR=$06 and D zero. At $A5C8 the task installs D=$0D18. Its indexed JSR at $A5E1 uses even +01 as a byte offset into $00:A60A, with no bounds guard. The zero path $A61C clears state using page zero, queues $20 then $34 and resumes here from $A643. Tested with the eight stage indices and with full scheduler histories for two of them. The $1FD1 tests at $A706 and $A877 do not change any surviving field in this part of the script.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FAE | 1 | Stage before substitution. The adjacent progress byte is discarded. | `00:A67B` |
| Script D=$0D18 | +$01 | 2 | Even primary byte and adjacent substate, each stored separately. | `00:A732`, `00:A7AB`, `00:A7B4`, `00:A862`, `00:A886` |
| Script D=$0D18 | +$35 | 1 | Mask doubled to $10, later replaced by 30. | `00:A702`, `00:A709`, `00:A70F`, `00:A712`, `00:A85E` |
| Script D=$0D18 | +$36 | 1 | Discarded count, brightness index, then descending five-bit counter with negative sentinel. | `00:A704`, `00:A70D`, `00:A718`, `00:A735`, `00:A73F`, `00:A7A7`, `00:A7B0`, `00:A84A`, `00:A858` |
| Script D=$0D18 | +$37 | 1 | Original stage preserved through the worker. | `00:A743` |
| Low WRAM | $1FD1 | 1 | Armor bits. Neither check here affects the phase choice or countdown. | `00:A706`, `00:A877` |
| Low WRAM | $00CB | 3 | Three control bytes, first selected separately and later overwritten together. | `00:A77B`, `00:A781`, `00:A787`, `00:A84E`, `00:A851`, `00:A854` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A64E` | `7A B4` | `00` | `00:B47A` | `00:A64D` | Submit the auxiliary group in Y before yielding. |
| `00:A656` | `7A B4` | `00` | `00:B47A` | `00:A655` | Submit the auxiliary group in Y before yielding. |
| `00:A651` | `62 81` | `00` | `00:8162` | `00:A650` | Suspend this task until its next grant. |
| `00:A659` | `62 81` | `00` | `00:8162` | `00:A658` | Suspend this task until its next grant. |
| `00:A661` | `5B 80 01` | encoded | `01:805B` | `00:A660` | Setup request using word indices. |
| `00:A66B` | `4A 80 01` | encoded | `01:804A` | `00:A66A` | Setup request using word indices. |
| `00:A675` | `4A 80 01` | encoded | `01:804A` | `00:A674` | Setup request using word indices. |
| `00:A6BF` | `A6 26 7E` | encoded | `7E:26A6` | `00:A6BE` | Copied command entry at $7E:26A6 after task retirement. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9C6E` | `031C6E` | `00:A682` | 8 | 1 | 2 | 9 | Operand `06:9C6D`, first byte index 1. Stage IDs 1..8 index overlapping word loads. Discard the high byte on every load, including the last. |
| `06:8952` | `030952` | `00:A74A` | 8 | 2 | 2 | 16 | Eight record offsets indexed by twice the saved stage minus two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A646

Finish the auxiliary requests and move 32 bytes from one stage-selected source.

```asm
; Source    M   X   Instruction       Interpretation
00:A646   8   8   LDA #$52          ; Resume M8/X8 with D zero. The previous auxiliary passes used the same scheduler.
00:A648   8   8   STA $2107         ; Set BG1SC directly through bank six.
00:A64B   8   8   LDY #$30
00:A64D   8   8   JSR $B47A         ; Submit the group at byte offset $30.
00:A650   8   8   JSR $8162         ; Suspend the main task.
00:A653   8   8   LDY #$58
00:A655   8   8   JSR $B47A         ; Submit $58 and suspend again.
00:A658   8   8   JSR $8162
00:A65B   8   8   REP #$10          ; Widen indices before all three long calls. A remains byte-sized.
00:A65D   8  16   LDY #$000E
00:A660   8  16   JSL $01805B       ; Use the default destination path with Y=$000E.
00:A664   8  16   LDX #$0010
00:A667   8  16   LDY #$00AA
00:A66A   8  16   JSL $01804A       ; Use X=$0010 with Y=$00AA.
00:A66E   8  16   LDX #$0020
00:A671   8  16   LDY #$001C
00:A674   8  16   JSL $01804A       ; Use X=$0020 with Y=$001C.
00:A678   8  16   PHB               ; Preserve DBR across MVN.
00:A679   8  16   REP #$20
00:A67B  16  16   LDA $1FAE         ; The adjacent byte is progress. Mask it out before indexing.
00:A67E  16  16   AND #$00FF
00:A681  16  16   TAX
00:A682  16  16   LDA $9C6D,X       ; This word load touches one extra byte. Retain only $06:9C6D[stage].
00:A685  16  16   AND #$00FF
00:A688  16  16   INC A             ; Add two to the even displacement. The result is twice the one-based weapon slot.
00:A689  16  16   INC A
00:A68A  16  16   ASL A             ; Four shifts give 32 times the slot.
00:A68B  16  16   ASL A
00:A68C  16  16   ASL A
00:A68D  16  16   ASL A
00:A68E  16  16   CLC               ; Do not carry into the addition of $AA20.
00:A68F  16  16   ADC #$AA20
00:A692  16  16   TAX
00:A693  16  16   LDY #$0320        ; Destination $00:0320.
00:A696  16  16   LDA #$001F
00:A699  16  16   MVN $0C,$00       ; The count is A+1. DBR becomes $00, both indexes advance by 32 and A ends at $FFFF.
00:A69C  16  16   PLB               ; Restore DBR=$06 before $A69D saves the stage to $0D4F, installs $10 and starts the job.
```

### 00:A6B8

Continue only after $A6B3 reads status zero, with Z set, page zero and byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:A6B8   8   8   LDA #$02          ; Command selector. X and Y both become zero.
00:A6BA   8   8   LDX #$00
00:A6BC   8   8   LDY #$00
00:A6BE   8   8   JSL $7E26A6       ; Call the copied WRAM entry. Requires the loader and a ready device.
00:A6C2   8   8   LDA #$01
00:A6C4   8   8   STA $7F4C         ; A separate byte request at $06:7F4C precedes $A6C7. That path restores D=$0D18 and installs word coordinates and offsets.
```

### 00:A6EA

Set the script fields and execute four iterations for every low armor nibble.

```asm
; Source    M   X   Instruction       Interpretation
00:A6EA   8   8   LDA $7F83A1       ; Copy the byte at $7F:83A1 to +11.
00:A6EE   8   8   STA $11
00:A6F0   8   8   LDA $7F82A1       ; Copy a second byte to +18.
00:A6F4   8   8   STA $18
00:A6F6   8   8   LDA #$06
00:A6F8   8   8   STA $12
00:A6FA   8   8   LDA #$9D
00:A6FC   8   8   STA $16
00:A6FE   8   8   LDA #$00          ; Dead immediate. The next LDA replaces A and its N/Z.
00:A700   8   8   LDA #$01
00:A702   8   8   STA $35           ; Start mask $01.
00:A704   8   8   STZ $36
00:A706   8   8   LDA $1FD1
00:A709   8   8   BIT $35           ; BIT updates N/V from the mask and Z from the AND.
00:A70B   8   8   BEQ $00:A70D      ; Zero branch displacement. Both outcomes increment +36.
00:A70D   8   8   INC $36
00:A70F   8   8   LDA $35
00:A711   8   8   ASL A             ; Use masks $01, $02, $04 and $08.
00:A712   8   8   STA $35
00:A714   8   8   CMP #$10          ; Unsigned stop at shifted mask $10, with C set.
00:A716   8   8   BCC $00:A706
00:A718   8   8   STZ $36           ; Discard the four increments and start a new counter.
00:A71A   8   8   LDA #$10
00:A71C   8   8   STA $1E
00:A71E   8   8   STZ $1C
00:A720   8   8   LDA #$08
00:A722   8   8   STA $1D
00:A724   8   8   LDA #$14
00:A726   8   8   STA $00C1         ; Update TM shadow and clear TS. These are absolute accesses despite D.
00:A729   8   8   STZ $00C2
00:A72C   8   8   STZ $3B           ; Clear the adjacent script flags.
00:A72E   8   8   STZ $3C
00:A730   8   8   LDA #$02
00:A732   8   8   STA $01           ; Select phase 2. RTS with M8/X8, C set, N/Z clear and D still on the record.
00:A734   8   8   RTS
```

### 00:A735

Phase 02. Sixteen calls before the carry branch.

```asm
; Source    M   X   Instruction       Interpretation
00:A735   8   8   LDA $36           ; Entry values $00 through $0F take the short path.
00:A737   8   8   CMP #$10
00:A739   8   8   BCS $00:A743
00:A73B   8   8   STA $00B4         ; Publish brightness before increment. The initial visit writes zero.
00:A73E   8   8   INC A
00:A73F   8   8   STA $36
00:A741   8   8   BRA $00:A7AD      ; Return without changing phase.
```

### 00:A743

Seventeenth phase-02 call. Use the saved stage, independent of the substituted global stage.

```asm
; Source    M   X   Instruction       Interpretation
00:A743   8   8   LDA $37           ; Read $0D4F and form twice (stage minus one) in byte X.
00:A745   8   8   DEC A
00:A746   8   8   ASL A
00:A747   8   8   TAX
00:A748   8   8   REP #$30          ; Widen for both the table word and the indexed long load.
00:A74A  16  16   LDA $8952,X       ; DBR=$06. These are eight word displacements.
00:A74D  16  16   CLC
00:A74E  16  16   ADC #$000C        ; Advance twelve bytes within the selected record.
00:A751  16  16   TAX
00:A752  16  16   LDA $0CA400,X     ; Read one word via a bank-explicit operand.
00:A756  16  16   PHA
00:A757  16  16   AND #$001F        ; Isolate the low five bits.
00:A75A  16  16   STA $0000         ; Word scratch at absolute zero. The direct page remains on the script.
00:A75D  16  16   PLA
00:A75E  16  16   LSR A
00:A75F  16  16   LSR A
00:A760  16  16   LSR A
00:A761  16  16   LSR A
00:A762  16  16   LSR A
00:A763  16  16   PHA
00:A764  16  16   AND #$001F        ; Isolate the middle five bits after five shifts.
00:A767  16  16   STA $0002
00:A76A  16  16   PLA
00:A76B  16  16   LSR A
00:A76C  16  16   LSR A
00:A76D  16  16   LSR A
00:A76E  16  16   LSR A
00:A76F  16  16   LSR A
00:A770  16  16   AND #$001F        ; Isolate bits ten through fourteen after five more shifts.
00:A773  16  16   STA $0004
00:A776  16  16   SEP #$30          ; Return to byte widths. X loses its high byte.
00:A778   8   8   LDA $0000         ; Copy the low bytes of the three scratch words to the fixed-color shadows.
00:A77B   8   8   STA $00CB
00:A77E   8   8   LDA $0002
00:A781   8   8   STA $00CC
00:A784   8   8   LDA $0004
00:A787   8   8   STA $00CD
00:A78A   8   8   STZ $00C5
00:A78D   8   8   STZ $00C6
00:A790   8   8   LDA #$30          ; Set the control shadows at $C8..CA.
00:A792   8   8   STA $00C8
00:A795   8   8   LDA #$10
00:A797   8   8   STA $00C9
00:A79A   8   8   LDA #$30
00:A79C   8   8   STA $00CA
00:A79F   8   8   STZ $2126         ; Set WH0 and WH1 directly.
00:A7A2   8   8   LDA #$FF
00:A7A4   8   8   STA $2127
00:A7A7   8   8   STZ $36
00:A7A9   8   8   LDA #$04
00:A7AB   8   8   STA $01           ; Set phase 4, with the counter reset.
00:A7AD   8   8   RTS
```

### 00:A7AE

Phase 04. One call, immediately selecting phase 06.

```asm
; Source    M   X   Instruction       Interpretation
00:A7AE   8   8   LDA #$1F
00:A7B0   8   8   STA $36           ; Set +36 to 31.
00:A7B2   8   8   LDA #$06
00:A7B4   8   8   STA $01           ; Store phase 6.
00:A7B6   8   8   RTS               ; Return. The next indexed call reads $A610 and reaches $A84A. There is no fall-through to $A7B7.
```

### 00:A84A

Phase 06. Thirty-two writes, including zero, before the next sign test.

```asm
; Source    M   X   Instruction       Interpretation
00:A84A   8   8   LDA $36
00:A84C   8   8   BMI $00:A85C      ; Use N on entry. An initial negative byte bypasses the stores.
00:A84E   8   8   STA $00CB         ; All three shadows receive the same old counter.
00:A851   8   8   STA $00CC
00:A854   8   8   STA $00CD
00:A857   8   8   DEC A             ; The final decrement wraps to $FF and leaves N set on return.
00:A858   8   8   STA $36
00:A85A   8   8   BRA $00:A864
```

### 00:A85C

The next call sees $FF and prepares phase 08.

```asm
; Source    M   X   Instruction       Interpretation
00:A85C   8   8   LDA #$1E
00:A85E   8   8   STA $35           ; Seed the byte count at +35. Phase $08 does not consume it.
00:A860   8   8   LDA #$08
00:A862   8   8   STA $01           ; Advance. $A865 next writes $0A and clears +02.
00:A864   8   8   RTS
```

### 00:A877

Phase 0A, substate zero. Test bit one of the armor byte.

```asm
; Source    M   X   Instruction       Interpretation
00:A877   8   8   LDA $1FD1
00:A87A   8   8   BIT #$02
00:A87C   8   8   BNE $00:A882      ; Branch on the BIT result.
00:A87E   8   8   LDA #$32          ; This value has no consumer before $A884.
00:A880   8   8   BRA $00:A884
```

### 00:A882

Both armor paths select the same next substate.

```asm
; Source    M   X   Instruction       Interpretation
00:A882   8   8   LDA #$33          ; The set-bit value also has no consumer.
00:A884   8   8   LDA #$02          ; Overwrite A and N/Z on either path.
00:A886   8   8   STA $02           ; Set substate 2. Its handler $A889 reloads 30 and selects substate 4 for the decrement loop.
00:A888   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-shared-008824.md`
- `docs/parity/native-code/x3/x3-shared-80aa6b.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/StageProgress.cs`

## Open questions

- Regression. test_x3_stage_resumption.py supplies stage and ownership, $D0..D3=02/04/0A/00, brightness 15, main descriptor, device status and one scheduler grant per drain. Stage 08 reaches the JSR on grant 95 and first samples $A9 on 116. A $D0 pulse at 95 and $20 at 116 do not skip. A $40 pulse at 117 reaches $AA42 and returns to $9DD5 on 118, preserving the seeded weapon byte $5C. Separate tests isolate both sides of the worker for all eight stages with low armor nibbles 0 and 15. They include the ignored branch displacement and the signed boundary of +36.
- With --complete, stage 06 reaches the same reset on grant 1262. The $A958 path yields 64 times with M16/X8 at 664..727, then $A96E and $A974 yield with byte widths at 728 and 729. A grant-673 pulse is never sampled. The outer loop resumes on 731. The $0E state similarly ignores a pulse at 1167. The $00:AABA byte write on 729 and two $04:A593 word stores on 812 and 959 take $1FC1 from $5C00 to $FF00, $FE00 and $FD00. This endpoint precedes the next reset and does not establish retained energy on stage entry.
- CampaignGameManager.RecordMaverickDefeat and CompleteStage remember identities. StageProgress and NativeStageExitRules supply stage ownership logic consistent with the eight slots. Those APIs alone provide no equivalent for these skip windows, two ignored armor checks or temporary resource writes. No managed presentation or equality of timing across titles was tested.
- Scheduler grants are not PPU frames. As in test_x3_gauntlet_rooms the copied list consumers run but the remaining output queues are assumed drained, device storage is supplied and no interrupted expansion is modeled. No call to $A7B7 was found in this path. Its use elsewhere remains open.
