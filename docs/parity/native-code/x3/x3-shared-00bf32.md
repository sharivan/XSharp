# X3 — Optional stage entry, temporary object directory and return to play

$00:BF32 (headerless file offset $003F32). Continue step zero of the optional presentation at $00:BF17. $00:BECE sets D=$0D18 and dispatches by the even step $D3. The common reset then runs with D=0. The missing part of setup saves three shadow bytes, invokes four resource programs and temporarily uses stage $0F for a two-record object load. Step two begins only after slot $10 retires and three palette requests return. The selector, ownership and early skip tests use the X3 USA revision. See x3-stage-route and x3-actor-69 for the outer decisions and the later actor requests.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00CB | 3 | Three display shadows read just after the common reset. | `00:BF34` |
| WRAM bank $7F | $CD90 | 3 | Descending copy of the display shadows. The experiment checks equality at exit, without assigning a later restoration site. | `00:BF37` |
| Low WRAM | $0040 | 1 | Scheduler slot $10 activity. A nonzero byte keeps the caller yielding. | `00:BF73`, `00:BF76` |
| Low WRAM | $00C1 | 1 | Shadow written with $17 after the last auxiliary request. | `00:BF93` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:BF41` | `7A B4` | `00` | `00:B47A` | `00:BF40` | Run the shared stage resource reader with byte index $38. |
| `00:BF44` | `62 81` | `00` | `00:8162` | `00:BF43` | Yield the main task after the group. |
| `00:BF49` | `7A B4` | `00` | `00:B47A` | `00:BF48` | Run the shared stage resource reader with byte index $36. |
| `00:BF4C` | `62 81` | `00` | `00:8162` | `00:BF4B` | Yield the main task after the group. |
| `00:BF51` | `7A B4` | `00` | `00:B47A` | `00:BF50` | Run the shared stage resource reader with byte index $DE. |
| `00:BF54` | `62 81` | `00` | `00:8162` | `00:BF53` | Yield the main task after the group. |
| `00:BF59` | `7A B4` | `00` | `00:B47A` | `00:BF58` | Run the shared stage resource reader with byte index $20. |
| `00:BF5C` | `62 81` | `00` | `00:8162` | `00:BF5B` | Yield the main task after the group. |
| `00:BF6E` | `E0 B1` | `00` | `00:B1E0` | `00:BF6D` | Register $00:B1FC for deferred object setup. |
| `00:BF71` | `62 81` | `00` | `00:8162` | `00:BF70` | Yield the main task before polling the activity byte. |
| `00:BF7E` | `5B 80 01` | encoded | `01:805B` | `00:BF7D` | Request auxiliary palette key $007E. |
| `00:BF85` | `5B 80 01` | encoded | `01:805B` | `00:BF84` | Request auxiliary palette key $000E. |
| `00:BF8C` | `5B 80 01` | encoded | `01:805B` | `00:BF8B` | Request auxiliary palette key $01F6. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:BF32

Preserve display state and submit four groups while direct page is zero.

```asm
; Source    M   X   Instruction       Interpretation
00:BF32   8   8   LDX #$02          ; Byte indices. Entered after the four writes of 4 at the end of the $00:BF17 setup.
00:BF34   8   8   LDA $00CB,X       ; Read from DBR=$06, which mirrors low WRAM.
00:BF37   8   8   STA $7FCD90,X     ; Copy the three bytes to long WRAM in descending order. The source and destination indices agree.
00:BF3B   8   8   DEX
00:BF3C   8   8   BPL $00:BF34      ; DEX leaves N clear at 1 and 0. Exit at $FF.
00:BF3E   8   8   LDY #$38          ; Y is a byte displacement into the $06:F3C3 directory, not a resource ID.
00:BF40   8   8   JSR $B47A         ; $06:F3FB selects $06:F54D. Its resource is $60.
00:BF43   8   8   JSR $8162         ; Give up this grant after the group helper returns. That helper can already have yielded.
00:BF46   8   8   LDY #$36
00:BF48   8   8   JSR $B47A         ; $06:F3F9 selects $06:F547 and resource $53.
00:BF4B   8   8   JSR $8162
00:BF4E   8   8   LDY #$DE
00:BF50   8   8   JSR $B47A         ; $06:F4A1 selects $06:F726 and resource $B4.
00:BF53   8   8   JSR $8162
00:BF56   8   8   LDY #$20
00:BF58   8   8   JSR $B47A         ; $06:F3E3 selects $06:F505 and resource $0F, also visited during the earlier reset.
00:BF5B   8   8   JSR $8162         ; Resume at $00:BF5E. That block saves the original stage in $0D3E, decrements A into $1F18 and writes $0F to $1FAE.
```

### 00:BF6D

Register directly, wait for slot $10 and issue three auxiliary palette requests.

```asm
; Source    M   X   Instruction       Interpretation
00:BF6D   8   8   JSR $B1E0         ; JSR enters the inner registration helper. Unlike $00:B1DC from a long caller, there is no intervening RTL.
00:BF70   8   8   JSR $8162         ; The caller yields at least once even if the worker finishes early.
00:BF73   8   8   LDA $0040         ; M=8. Read just the low activity byte at $0040, independently of $0041.
00:BF76   8   8   BNE $00:BF70      ; Z clear yields again. Retirement lets the main task continue on a later grant.
00:BF78   8   8   REP #$10          ; Widen X and Y only. D=0 and DBR=$06, with the earlier saved D still on this task stack.
00:BF7A   8  16   LDY #$007E        ; Y=$007E, $06:81FE to $06:84B8 through the $01:806B reader.
00:BF7D   8  16   JSL $01805B
00:BF81   8  16   LDY #$000E        ; Y=$000E, $06:818E to $06:83A9.
00:BF84   8  16   JSL $01805B
00:BF88   8  16   LDY #$01F6        ; Y=$01F6, $06:8376 to $06:87DB. This repeats the key used by the second object record.
00:BF8B   8  16   JSL $01805B
00:BF8F   8  16   SEP #$10          ; Narrow X and Y before the byte writes that follow.
00:BF91   8   8   LDA #$17
00:BF93   8   8   STA $00C1         ; Publish the $17 display shadow.
00:BF96   8   8   PLD               ; Balance the PHD at $00:BF1C. In the scheduler fixture this restores $0D18 and S=$0139.
00:BF97   8   8   PEA $0000         ; Immediately replace D with zero. The next PEA/PLD pair at $00:BF9B restores the record page.
00:BF9A   8   8   PLD               ; Fall through to $00:BF9B with Z set. The later $00:BFA5 clears record +$35 before step two.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-actor-69.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-shared-0084bc.md`
- `docs/parity/native-code/x3/x3-shared-0180b8.md`
- `docs/parity/native-code/x3/x3-pool-f527-1d.md`
- `docs/parity/native-object-programs/x3.md`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/Games/GameManager.cs`

## Open questions

- Regression. test_x3_stage_preview.py checks $00:9A40 on stages 0..14 with empty, one-bit and full ownership masks. Only stages 1..8 test the mask from bit 6 of $1FBC,$1FBE,...,$1FCA. Their required bits, from $06:892C indexed by stage, are $02,$40,$20,$01,$04,$08,$80,$10. The matching bit bypasses presentation with $1FD5=1 and $D2=4. An absent bit leaves $1FD5=0 and selects $D2=2. The remaining stages bypass it regardless of ownership. The test sets every other inventory bit and every odd byte to isolate the decision.
- Count scheduler grants g with $09CE supplied as ready, no interrupted worker, the two copied transfer consumers run between grants and commands intercepted at $00:83D5 and $00:84CA. With stage 6, no prior weapon and main task $00:9987 in mode 2/submode 2, g1 selects presentation. The reset requests $0F at g3. The four groups here request $60,$53,$B4,$0F at g5,7,9,11. All four start at staging offset zero. At g13 the main task saves stage 6 and selects $0F/$05. The $08:91A2 job starts $5F during that grant. $D2 starts at g20. The $0040 word is $0102 on g14..25 and zero on g26, when all three palette calls execute.
- The two tagged initial WRAM windows are synthetic. At g19 the last $5F transfer starts at $7F:1400 for $0120 bytes to VRAM word $7E00 and still uses the $40 tagged bytes. Only at g20 does $D2 overwrite those bytes. Its last transfer at g24 starts at $7F:20E0 for $0220 bytes to word $6600 and uses the other $0200 tagged bytes. This establishes the temporal relationship in the actual caller after selection. See x3-service-00b1dc for the isolated queue controls.
- Skip is tested after the step handler and both pool passes. The gate at $00:BEE0 accepts bits $80,$40,$10 of $00A9 only for steps 4..$10. Inject $D0 while leaving step 2 at g58 and $10 after the transition to 4 at g59. Only the latter succeeds. The horizontal pair has already been requested. The skip selects $12 with timer 1. $00:C1D6 takes the zero path at g60, restores stage 6 at g91 from $0D3E and selects $D2=4 with $D3..$D5 zero. $1F18 is still 5. A one-count request therefore does not imply a one-grant transition.
- NativeStageExitRules.RequiredWeaponSlot maps the eight X3 stages to the same permutation. The variant test in CanExit is a pause decision, separate from this stage presentation. CampaignGameManager.NativeExitGame and SourceGame select exit or defeat policies. Neither method establishes the timing of this presentation or serializes its two staged resources. No managed presentation trace or visible output is inferred from those policies.
- Optional test_all_eight_presentations_finish_without_input under --complete repeats the scheduler sample with no skip. For stages 1..8 the first resources are $23,$5A,$59,$99,$CD,$5F,$1D,$26. Each is followed by $D2. Let r denote the first grant reading $0040 as zero at $00:BF73. In that order r is 27,27,28,27,26,26,26,26. $01:8129 receives ranges [3,5), [5,9) and [0,3) at r+33, r+53 and r+419. The $00:B47A request at r+153 uses Y=$C8. These are checked requests, without a claim that every allocation succeeds under contention.
- At r+477 the $00:C0C7 substate selects $06:9BCB plus twice the zero-based stage into +$31, $06:9BDB plus that stage into +$16 and $06:9BE3 plus twice that stage into +$0C. Stages 1,3,7 leave the first word zero. The other five provide a nonzero auxiliary pointer. $00:C0F7 reads the first control byte indirectly. The signed completion test at $00:C14C advances the pointer by one. The $00:C156 read of the terminal control follows the first by 123,104,122,70,82,108,110,130 grants. Only stage 4 reads a nonterminal successor, at +62. The end test is bit 7, separate from the earlier low six-bit command mask.
- From this terminal grant the final groups run on a common schedule. The $36 request is at +20. At +22 step $10 is live, at +55 step $12 with counter 90, and at +176 the stage ID is restored with $D2=4. The resulting return grants for stages 1..8 are 803,784,803,750,761,787,789,809. Each return is to the threshold of stage setup. The fixture deliberately stops there. No captured device timing, controller repeat, title progression or per-frame equivalence follows from the numbers.
