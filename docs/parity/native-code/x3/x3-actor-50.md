# X3 — Maoh the Giant, type 3 actor $50 and its linked parts

USA X3. The boss catalog matches both ID $50 and entry $02:E7DE. Stage $00 native event 93 is the only extracted placement. Walking the stream at $3C:CE6B finds group $D1 and its record at $3C:D127, type 3, ID $50, subtype 0, Y $0170, packed X $9A20 (flags 4, X $1A20). The package stores an original_object at (6688,368). The controller waits for resource selector 6, relocates the body to (6912,472), and can allocate two leaders and six followers with the same ID in the ordinary slot pool. The parent owns HP fill, a choice between oscillation and a directed or random attack, and the final transition. Parts relay motion through parent bytes and a slot address. The analysis uses mirrored bank $80 for the ordinary dispatcher, program bank $02 for its controller tables and the scheduler's normal DBR $06 for actor data. This is static evidence.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$01 | 1 | Primary byte displacement, 0 setup, 2 active, 4 exit. Parts inspect this byte through their link. | `02:E7E0`, `02:E869`, `02:E902`, `02:EBBC`, `02:ED2E` |
| Actor D | +$02 | 1 | Second setup visit at 2. In active mode the body and both classes of parts share an even action offset. | `02:E7EB`, `02:E811`, `02:E86B`, `02:EF6B`, `02:EF82` |
| Actor D | +$05 | 2 | Integer X, adjusted on active return. Setup replaces the event coordinate. | `80:DD12`, `02:E842` |
| Actor D | +$08 | 2 | Integer Y. The body starts at $01D8. | `80:DD16`, `02:E849` |
| Actor D | +$0A | 1 | Dispatch ID. Allocation writes $50 to each part. | `80:DD20`, `02:EF99` |
| Actor D | +$20 | 2 | Descriptor offset, $CE05 for the body and $CE0F for a part. Bank $06 inferred from the actor tables. | `02:E84E`, `02:EFCA` |
| Low WRAM | $1F18 | 1 | Resource selector tested against 6 independently of event subtype. | `00:A1EA`, `02:E7F4` |
| Actor D | +$3C | 2 | Unadjusted integer X. Stored after each action and refreshed when the part reattaches. | `02:E844`, `02:E878`, `02:E89E`, `02:EFBF`, `02:EFE8` |
| Part D | +$3E | 2 | Parent direct-page address. Absolute indexed reads use the low WRAM mirror without a local ID check. | `02:EFCE`, `02:E8F6`, `02:EFD6`, `02:EBBA`, `02:ED2C` |
| Actor D | +$11 | 1 | Live attributes mirrored from the body on the linked return path. | `02:E826`, `02:E8F8`, `02:E8FB` |
| Actor D | +$28 | 1 | Live receiver. Body hit selects 1. Leader initialization substitutes $0D and followers clear it. | `02:E81F`, `02:E8DC`, `02:EBEC`, `02:ED5D` |
| Body D | +$37 | 1 | Flash counter set to 60 by positive weapon result and consumed by $02:DF64. | `02:E834`, `02:E8CA`, `02:E8D8` |
| Low WRAM | $1F57 | 1 | Saved receiver, initially $10 for ID $50. Restored on entry to action 6 and later by the common flash handler. | `02:E821`, `02:E9A2` |
| Long WRAM | $7FCDA2 | 2 | Low nine camera X bits added to body and part X. | `02:E885`, `02:E8A0` |
| Long WRAM | $7FCDA4 | 2 | Low eight background X bits subtracted from X. | `02:E88F`, `02:E8A5` |
| Body D | +$0B | 1 | Zero when idle. Attack sets bit 7. Parts with index parity different from bit 0 move. The returning leader clears the command. | `02:E9F7`, `02:EA64`, `02:EA68`, `02:EC0F`, `02:ED20` |
| Actor D | +$1A | 2 | Signed horizontal velocity. The body provides a template and parts apply scaled versions. | `02:E83B`, `02:EA3F`, `02:EC2E`, `02:EC51` |
| Actor D | +$1C | 2 | Vertical velocity. The leader negates the template and reverses it again for return. | `02:E83D`, `02:EA4B`, `02:EA97`, `02:EC63`, `02:ED0A` |
| Body D | +$1E | 1 | Signed oscillation increment. The toggle operates on a word and preserves its high byte. | `02:E9CE`, `02:EA82`, `02:EA89` |
| Body D | +$27 | 1 | HP starts at zero and increments to $20 at action 4. | `02:E832`, `02:E982`, `02:E989` |
| Body D | +$39 | 1 | Allocation counter, HP divider, oscillation delay and later exit countdown. | `02:E85B`, `02:EF6E`, `02:EF85`, `02:E97A`, `02:E9C6`, `02:EB05` |
| Low WRAM | $1F1F | 2 | Body slot address registered at entry and cleared one byte at a time during exit. | `02:E937`, `02:EAEA`, `02:EAED` |
| Low WRAM | $1F56 | 1 | Consecutive oscillation count. Reset during setup and attack selection. | `02:E836`, `02:E9BA`, `02:E9C1`, `02:E9D5` |
| Long WRAM | $7FCDA0 | 1 | Nonzero entry gate tested independently of player X. | `02:E92D` |
| Body D | +$03 | 1 | Leader-to-follower handshake. Zero permits outbound movement, 1 stops, 2 reverses, zero resumes idle. | `02:E9F9`, `02:ECBE`, `02:ECF3`, `02:ED1D`, `02:ED78`, `02:ED88`, `02:EDB0` |
| Part D | +$03 | 1 | Dispatch byte, 0 initialize, 2 attached, 4 moving out, 6 held, 8 returning. | `02:EFA9`, `02:EBCC`, `02:ED3E`, `02:EC2A`, `02:ECC3`, `02:ECF8` |
| Part D | +$0B | 1 | Part number 0 through 7. Low bit selects side, bits 1 and 2 select motion scale. | `02:EFA1`, `02:EFDA`, `02:EC1B`, `02:EFF6` |
| Leader D | +$39 | 1 | Outbound step count used in reverse to bound return. | `02:EBEE`, `02:EC6A`, `02:ED13` |
| Part D | +$3A | 1 | Leader hold delay, later reused for staggered part exit. | `02:ECB6`, `02:ECE9`, `02:EB7C` |
| Actor D | +$3B | 1 | Work gate during active dispatch. In primary state 4, even byte offset into the exit table. | `02:E86D`, `02:E8AD`, `02:EBD1`, `02:EC16`, `02:EACA` |
| Long WRAM | $7FCDA6 | 2 | Temporary raw X while the traveling leader performs tests with adjusted X. | `02:EC74`, `02:ECC7`, `02:ECCD` |
| Body D | +$34 | 1 | Defeat progress. Parts react to any nonzero value. The body waits for a negative byte. | `02:E90A`, `02:EB2A`, `02:EAF9`, `02:EAFB` |
| Low WRAM | $1FD3 | 1 | Completion latch. A nonzero byte at setup skips construction. The body writes 1 after the delay. | `02:E7FB`, `02:EB0E` |
| Low WRAM | $0CC8 | 1 | External slot byte decremented just before body retirement. State writes follow at +$0A, +1 and +2. | `02:EB11`, `02:EB16`, `02:EB1B`, `02:EB1E` |
| Data bank $06 | $CE45 | 16 | Delay and sequence pairs. Delays by subtype are 120, 10, 40, 60, 100, 70, 80, 140 visits. | `02:EB79`, `02:EB7E` |
| Actor D | +$24 | 2 | Y at the start of the update. Its low byte feeds oscillation compensation. | `80:DD18`, `02:EA9F` |
| Actor D | +$12 | 1 | Visibility helper selector, 6 on body, 4 on both kinds of parts. | `02:E82C`, `02:EBE4`, `02:ED53` |
| Actor D | +$38 | 1 | Saved attribute mask. Parts OR this into their live attributes during separation. | `02:E828`, `02:EBFD`, `02:ED59`, `02:EB6F`, `02:EB71` |
| Leader D | +$2B | 1 | Contact flags. Nonzero stops outbound motion on the tested path. Bit 2 gates the first hold visit's extra handling. | `02:EC9B`, `02:ECE0`, `02:ECE2` |
| Follower D | +$30 | 1 | Set to 1 on follower setup. Weapon search at $04:CB74 rejects nonzero +$30. | `02:ED61` |
| Low WRAM | $1EA4 | 2 | Background parameter incremented as a word during the rise and adjusted as a byte during oscillation. | `02:E965`, `02:EAA5`, `02:EAA8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FACF` | `97 FC` | `80` | `80:FC97` | `80:DD24` | ID $50, word at $FA2F + 2 * $50. |
| `80:FC98` | `DE E7 02` | encoded | `02:E7DE` | `80:FC97` | Type 3 ID $50 long controller entry. |
| `02:E7E5` | `EB E7` | `02` | `02:E7EB` | `02:E7E2` | $00 Setup. |
| `02:E7E7` | `76 E8` | `02` | `02:E876` | `02:E7E2` | $02 Active body or part. |
| `02:E7E9` | `C5 EA` | `02` | `02:EAC5` | `02:E7E2` | $04 Exit. |
| `02:E7F0` | `F4 E7` | `02` | `02:E7F4` | `02:E7ED` | $00 Check selector and completion. |
| `02:E7F2` | `1B E8` | `02` | `02:E81B` | `02:E7ED` | $02 Construct encounter. |
| `02:E818` | `28 D9 02` | encoded | `02:D928` | `02:E817` | Skip completed encounter. |
| `02:E81C` | `5C E1 02` | encoded | `02:E15C` | `02:E81B` | Read the ID-based row. |
| `02:E854` | `4B D2 04` | encoded | `04:D24B` | `02:E853` | Positioning request. |
| `02:E85E` | `5C EF` | `02` | `02:EF5C` | `02:E85D` | First allocation loop. |
| `02:E865` | `75 EF` | `02` | `02:EF75` | `02:E864` | Second allocation loop. |
| `00:A1E8` | `E4 A8` | `06` | `06:A8E4` | `00:A1E7` | Data-bank base, X is a record displacement. |
| `02:EF61` | `A7 D8 02` | encoded | `02:D8A7` | `02:EF60` | Find a free ordinary slot. |
| `02:EF67` | `92 EF` | `02` | `02:EF92` | `02:EF66` | Initialize a leader. |
| `02:EF7E` | `92 EF` | `02` | `02:EF92` | `02:EF7D` | Initialize a follower. |
| `02:EFBA` | `19 CE` | `06` | `06:CE19` | `02:EFB9` | DBR $06, signed X offsets, stride two, parity index 0 or 1. |
| `02:E90D` | `23 E9` | `02` | `02:E923` | `02:E897` | $00 Wait for player and gate. |
| `02:E90F` | `4B E9` | `02` | `02:E94B` | `02:E897` | $02 Rise. |
| `02:E911` | `7A E9` | `02` | `02:E97A` | `02:E897` | $04 Fill HP. |
| `02:E913` | `B2 E9` | `02` | `02:E9B2` | `02:E897` | $06 Select action. |
| `02:E915` | `68 EA` | `02` | `02:EA68` | `02:E897` | $08 Wait for random-side attack. |
| `02:E917` | `68 EA` | `02` | `02:EA68` | `02:E897` | $0A Wait for aimed attack. |
| `02:E919` | `71 EA` | `02` | `02:EA71` | `02:E897` | $0C Oscillate. |
| `02:E91B` | `C4 EA` | `02` | `02:EAC4` | `02:E897` | $0E Empty return. |
| `02:E91D` | `C4 EA` | `02` | `02:EAC4` | `02:E897` | $10 Same return. |
| `02:E91F` | `B8 EB` | `02` | `02:EBB8` | `02:E897` | $12 Leader. |
| `02:E921` | `2A ED` | `02` | `02:ED2A` | `02:E897` | $14 Follower. |
| `02:E8CB` | `64 DF 02` | encoded | `02:DF64` | `02:E8CA` | Flash tick. |
| `02:E8CF` | `74 CB 04` | encoded | `04:CB74` | `02:E8CE` | Weapon collision result. |
| `02:E8ED` | `31 CB 04` | encoded | `04:CB31` | `02:E8EC` | Part contact. |
| `02:E9B3` | `35 BE 04` | encoded | `04:BE35` | `02:E9B2` | Sample the shared generator. |
| `02:EA01` | `50 EA` | `02` | `02:EA50` | `02:EA00` | Choose command parity. |
| `02:EA30` | `23 D3 04` | encoded | `04:D323` | `02:EA2F` | Direction from the coordinate pairs. |
| `02:EA9C` | `12 D8 02` | encoded | `02:D812` | `02:EA9B` | Apply signed Y speed. |
| `02:EBD4` | `DE EB` | `02` | `02:EBDE` | `02:EBCE` | $00 Leader setup. |
| `02:EBD6` | `09 EC` | `02` | `02:EC09` | `02:EBCE` | $02 Shared launch test. |
| `02:EBD8` | `68 EC` | `02` | `02:EC68` | `02:EBCE` | $04 Count outbound steps. |
| `02:EBDA` | `D4 EC` | `02` | `02:ECD4` | `02:EBCE` | $06 Hold and reverse. |
| `02:EBDC` | `0F ED` | `02` | `02:ED0F` | `02:EBCE` | $08 Count return steps. |
| `02:ED43` | `4D ED` | `02` | `02:ED4D` | `02:ED40` | $00 Follower setup. |
| `02:ED45` | `09 EC` | `02` | `02:EC09` | `02:ED40` | $02 Shared launch test. |
| `02:ED47` | `70 ED` | `02` | `02:ED70` | `02:ED40` | $04 Move outbound. |
| `02:ED49` | `84 ED` | `02` | `02:ED84` | `02:ED40` | $06 Await reversal. |
| `02:ED4B` | `A8 ED` | `02` | `02:EDA8` | `02:ED40` | $08 Await release. |
| `02:EC19` | `D4 EF` | `02` | `02:EFD4` | `02:EC18` | Reattach idle part. |
| `02:EC3B` | `F2 EF` | `02` | `02:EFF2` | `02:EC3A` | Scale horizontal magnitude. |
| `02:EC6D` | `8E D7 02` | encoded | `02:D78E` | `02:EC6C` | Move leader. |
| `02:ECE7` | `BC ED` | `02` | `02:EDBC` | `02:ECE6` | Conditional endpoint handling. |
| `02:F000` | `2A F0` | `02` | `02:F02A` | `02:EFFD` | $00 Leaders 0 and 1, full speed. |
| `02:F002` | `08 F0` | `02` | `02:F008` | `02:EFFD` | $02 Parts 2 and 3, half plus quarter. |
| `02:F004` | `19 F0` | `02` | `02:F019` | `02:EFFD` | $04 Parts 4 and 5, half. |
| `02:F006` | `22 F0` | `02` | `02:F022` | `02:EFFD` | $06 Parts 6 and 7, quarter. |
| `02:EACF` | `DB EA` | `02` | `02:EADB` | `02:EACC` | $00 Unregister. |
| `02:EAD1` | `F5 EA` | `02` | `02:EAF5` | `02:EACC` | $02 Shared defeat. |
| `02:EAD3` | `08 EB` | `02` | `02:EB08` | `02:EACC` | $04 Body delay and retirement. |
| `02:EAD5` | `26 EB` | `02` | `02:EB26` | `02:EACC` | $06 Part release. |
| `02:EAD7` | `85 EB` | `02` | `02:EB85` | `02:EACC` | $08 Staggered fall. |
| `02:EAD9` | `B4 EB` | `02` | `02:EBB4` | `02:EACC` | $0A Part retirement. |
| `02:EAF6` | `C9 E1 3F` | encoded | `3F:E1C9` | `02:EAF5` | Shared defeat state machine. |
| `02:EB22` | `28 D9 02` | encoded | `02:D928` | `02:EB21` | Body retirement. |
| `02:EB7A` | `45 CE` | `06` | `06:CE45` | `02:EB79` | Part delays, DBR $06, stride 2. |
| `02:EBB5` | `28 D9 02` | encoded | `02:D928` | `02:EBB4` | Part retirement. |
| `3C:CE4B` | `6B CE` | `3C` | `3C:CE6B` | `80:DD8B` | Stage 00 event stream, word at directory index zero in DBR $3C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Dispatch with D at an active $40-byte slot and byte indices.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save previous integer X and Y.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the high bit of +$0E.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; ID $50 becomes byte offset $A0.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read a program-bank word at $80:FACF.
```

### 80:FC97

Long call through the type 3 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC97   8   8   JSL $02E7DE       ; Retain the caller's D. The controller returns with RTL.
80:FC9B   8   8   RTS               ; Return to the slot scan at $80:DCCF. RTS is width independent.
```

### 02:E7DE

Dispatch by primary state.

```asm
; Source    M   X   Instruction       Interpretation
02:E7DE   8   8   SEP #$30          ; Set both widths to eight bits.
02:E7E0   8   8   LDX $01
02:E7E2   8   8   JMP ($E7E5,X)     ; Three observed even offsets index bank-$02 words. No local bounds check.
```

### 02:E7EB

Split the two initialization visits.

```asm
; Source    M   X   Instruction       Interpretation
02:E7EB   8   8   LDX $02
02:E7ED   8   8   JMP ($E7F0,X)     ; Use +$02 directly as a byte offset.
```

### 02:E7F4

Wait for resources and check completion.

```asm
; Source    M   X   Instruction       Interpretation
02:E7F4   8   8   LDA $1F18
02:E7F7   8   8   CMP #$06
02:E7F9   8   8   BNE $02:E813      ; Other selectors return with setup still pending.
02:E7FB   8   8   LDA $1FD3
02:E7FE   8   8   BNE $02:E814      ; A nonzero latch skips construction.
02:E800   8   8   JSL $04D1CA       ; Call the shared player-state helper.
02:E804   8   8   LDA $1F39
02:E807   8   8   BEQ $02:E80F      ; Only a nonzero $1F39 requests the optional command.
02:E809   8   8   LDA #$27
02:E80B   8   8   JSL $0084BC
02:E80F   8   8   LDA #$02
02:E811   8   8   STA $02           ; Defer assembly to the next visit.
02:E813   8   8   RTL
```

### 02:E814

Bypass a completed encounter.

```asm
; Source    M   X   Instruction       Interpretation
02:E814   8   8   INC $1F36         ; Increment $1F36 before retirement.
02:E817   8   8   JML $02D928       ; The tail clears slot words +$00, +$02 and +$0E.
```

### 02:E81B

Construct the body and try both part batches.

```asm
; Source    M   X   Instruction       Interpretation
02:E81B   8   8   JSL $02E15C       ; With DBR $06, $E28E + 5 * ($50 - 1) = $E419. The row selects assembly $45, key $48, contact 1, HP $20 and receiver $10. The helper ends in byte mode.
02:E81F   8   8   LDA $28
02:E821   8   8   STA $1F57         ; Keep the receiver for entry and flash recovery.
02:E824   8   8   LDA #$29
02:E826   8   8   STA $11
02:E828   8   8   STA $38
02:E82A   8   8   LDA #$06
02:E82C   8   8   STA $12
02:E82E   8   8   STZ $18
02:E830   8   8   STZ $39
02:E832   8   8   STZ $27           ; Start HP at zero.
02:E834   8   8   STZ $37
02:E836   8   8   STZ $1F56
02:E839   8   8   REP #$20
02:E83B  16   8   STZ $1A
02:E83D  16   8   STZ $1C
02:E83F  16   8   LDA #$1B00
02:E842  16   8   STA $05           ; Replace the placement X and retain the unadjusted copy.
02:E844  16   8   STA $3C
02:E846  16   8   LDA #$01D8
02:E849  16   8   STA $08
02:E84B  16   8   LDA #$CE05
02:E84E  16   8   STA $20           ; Select the body descriptor.
02:E850  16   8   LDA #$1B00
02:E853  16   8   JSL $04D24B       ; Pass $1B00 in word A. This PHP/PLP helper can set $0A88 and $1F1D.
02:E857  16   8   SEP #$20
02:E859   8   8   LDA #$01
02:E85B   8   8   STA $39
02:E85D   8   8   JSR $EF5C         ; Attempt indices 1 then 0.
02:E860   8   8   LDA #$02
02:E862   8   8   STA $39
02:E864   8   8   JSR $EF75         ; Attempt indices 2 through 7 even if the first batch stopped early.
02:E867   8   8   LDA #$02
02:E869   8   8   STA $01           ; Activate and clear action and exit selector.
02:E86B   8   8   STZ $02
02:E86D   8   8   STZ $3B
02:E86F   8   8   LDA #$02
02:E871   8   8   JSL $04B967       ; Select sequence 2.
02:E875   8   8   RTL
```

### 00:A1E7

Cross-check the setup gate against the checkpoint loader.

```asm
; Source    M   X   Instruction       Interpretation
00:A1E7   8  16   LDA $A8E4,X       ; DBR $06. Stage 00 row $001E, index 6 gives displacement $0148 and record $06:AA2C. Its first byte is 6.
00:A1EA   8  16   STA $1F18         ; Stage 00 selectors 0 through 6 are 0, 0, 5, $0E, 0, $0A, 6. Later writers may replace this value.
```

### 02:EF5C

Construct up to two leaders.

```asm
; Source    M   X   Instruction       Interpretation
02:EF5C   8   8   SEP #$20
02:EF5E   8   8   REP #$10
02:EF60   8  16   JSL $02D8A7       ; $02:D8A7 scans word +$00 for zero from $0D18 to below $10D8, stride $40. Returns A8 and X16, Z set on success.
02:EF64   8  16   BNE $02:EF72      ; A full pool ends this batch without rolling back earlier slots.
02:EF66   8  16   JSR $EF92
02:EF69   8  16   LDA #$12
02:EF6B   8  16   STA $0002,X       ; Action $12 selects the independent leader path.
02:EF6E   8  16   DEC $39
02:EF70   8  16   BPL $02:EF5C      ; Counter 1, 0, then stop at $FF.
02:EF72   8  16   SEP #$30
02:EF74   8   8   RTS
```

### 02:EF75

Construct six possible followers.

```asm
; Source    M   X   Instruction       Interpretation
02:EF75   8   8   REP #$10
02:EF77   8  16   JSL $02D8A7
02:EF7B   8  16   BNE $02:EF8F      ; Failure preserves the current counter until the body writes it again.
02:EF7D   8  16   JSR $EF92
02:EF80   8  16   LDA #$14
02:EF82   8  16   STA $0002,X       ; Action $14 selects the follower path.
02:EF85   8  16   INC $39
02:EF87   8  16   LDA $39
02:EF89   8  16   CMP #$08
02:EF8B   8  16   BNE $02:EF75      ; Counter values 2 through 7. Complete success clears the counter.
02:EF8D   8  16   STZ $39
02:EF8F   8  16   SEP #$30
02:EF91   8   8   RTS
```

### 02:EF92

Write the shared slot header and backlink.

```asm
; Source    M   X   Instruction       Interpretation
02:EF92   8  16   REP #$10
02:EF94   8  16   INC $0000,X       ; Mark the slot active while D still addresses the body.
02:EF97   8  16   LDA #$50
02:EF99   8  16   STA $000A,X
02:EF9C   8  16   STZ $0018,X
02:EF9F   8  16   LDA $39
02:EFA1   8  16   STA $000B,X       ; Copy the part number into its subtype.
02:EFA4   8  16   LDA #$02
02:EFA6   8  16   STA $0001,X       ; Start at primary state 2 to bypass body setup.
02:EFA9   8  16   STZ $0003,X
02:EFAC   8  16   REP #$20
02:EFAE  16  16   LDA $39
02:EFB0  16  16   AND #$0001        ; Parity selects one of two signed word offsets.
02:EFB3  16  16   ASL A
02:EFB4  16  16   TAY
02:EFB5  16  16   LDA #$1B00
02:EFB8  16  16   CLC
02:EFB9  16  16   ADC $CE19,Y       ; DBR $06. $FFB0 and $0050 yield $1AB0 for even and $1B50 for odd indices.
02:EFBC  16  16   STA $0005,X
02:EFBF  16  16   STA $003C,X
02:EFC2  16  16   LDA $08
02:EFC4  16  16   STA $0008,X       ; Copy body Y.
02:EFC7  16  16   LDA #$CE0F
02:EFCA  16  16   STA $0020,X
02:EFCD  16  16   TDC               ; Read the body's direct page register as a word.
02:EFCE  16  16   STA $003E,X       ; Child +$3E gets the parent's low WRAM address.
02:EFD1  16  16   SEP #$20
02:EFD3   8  16   RTS
```

### 02:EFD4

Reset a part to its side and match current body height.

```asm
; Source    M   X   Instruction       Interpretation
02:EFD4   8  16   REP #$30
02:EFD6  16  16   LDX $3E
02:EFD8  16  16   LDA $0B
02:EFDA  16  16   AND #$0001        ; Reuse the parity mapping from construction.
02:EFDD  16  16   ASL A
02:EFDE  16  16   TAY
02:EFDF  16  16   LDA #$1B00
02:EFE2  16  16   CLC
02:EFE3  16  16   ADC $CE19,Y
02:EFE6  16  16   STA $05
02:EFE8  16  16   STA $3C           ; Refresh raw X too.
02:EFEA  16  16   LDA $0008,X       ; Read the linked body's Y.
02:EFED  16  16   STA $08
02:EFEF  16  16   SEP #$30
02:EFF1   8   8   RTS
```

### 02:E876

Prepare the common action call.

```asm
; Source    M   X   Instruction       Interpretation
02:E876   8   8   REP #$20
02:E878  16   8   LDA $3C
02:E87A  16   8   STA $05           ; Restore raw X so the previous scroll adjustment cannot accumulate.
02:E87C  16   8   LDA $1E5D
02:E87F  16   8   STA $1E7A
02:E882  16   8   AND #$01FF
02:E885  16   8   STA $7FCDA2       ; Keep only nine bits of foreground camera X.
02:E889  16   8   LDA $1E9D
02:E88C  16   8   AND #$00FF
02:E88F  16   8   STA $7FCDA4       ; Keep only eight bits of background X.
02:E893  16   8   SEP #$20
02:E895   8   8   LDX $02
02:E897   8   8   JSR ($E90D,X)     ; JSR through 11 program-bank words. +$02 is already doubled.
```

### 02:E89A

Transform X, refresh visibility and sequence, then handle body hits.

```asm
; Source    M   X   Instruction       Interpretation
02:E89A   8   8   REP #$21          ; Shown at byte A/X. Actions 0 and 2 can also return word A. A departing part may retain word indices through the early return. REP forces word A and clears carry.
02:E89C  16   8   LDA $05
02:E89E  16   8   STA $3C           ; Save post-action raw X.
02:E8A0  16   8   ADC $7FCDA2
02:E8A4  16   8   SEC
02:E8A5  16   8   SBC $7FCDA4
02:E8A9  16   8   STA $05           ; Effective X = raw X + ($1E5D & $1FF) - ($1E9D & $FF) modulo 65536.
02:E8AB  16   8   SEP #$20
02:E8AD   8   8   LDA $3B
02:E8AF   8   8   BNE $02:E8FF      ; A nonzero +$3B skips the remaining active work.
02:E8B1   8   8   JSL $02D636       ; Test the effective coordinates against the camera.
02:E8B5   8   8   JSL $04B94A
02:E8B9   8   8   LDA $02
02:E8BB   8   8   CMP #$08
02:E8BD   8   8   BMI $02:E8FF      ; Use the updated action. Values below 8 skip hit processing.
02:E8BF   8   8   LDA $02
02:E8C1   8   8   CMP #$10
02:E8C3   8   8   BPL $02:E8E0      ; Actions at least $10 take the linked path.
02:E8C5   8   8   LDA #$80
02:E8C7   8   8   STA $1E6E
02:E8CA   8   8   JSL $02DF64       ; Advance the flash count and restore $1F57 on expiry.
02:E8CE   8   8   JSL $04CB74
02:E8D2   8   8   BEQ $02:E8FF      ; Zero from the weapon test leaves the body unchanged.
02:E8D4   8   8   BMI $02:E900      ; A negative result starts exit.
02:E8D6   8   8   LDA #$3C
02:E8D8   8   8   STA $37
02:E8DA   8   8   LDA #$01
02:E8DC   8   8   STA $28           ; A positive result sets receiver 1 for the $3C-count flash.
02:E8DE   8   8   BRA $02:E8FF
```

### 02:E8E0

Handle linked part interaction and mirror the body.

```asm
; Source    M   X   Instruction       Interpretation
02:E8E0   8   8   LDA $03
02:E8E2   8   8   CMP #$04
02:E8E4   8   8   BMI $02:E8F4      ; Substate below 4 skips interaction.
02:E8E6   8   8   LDA $02
02:E8E8   8   8   CMP #$14          ; The observed moving parts are leaders ($12) and followers ($14).
02:E8EA   8   8   BEQ $02:E8F4      ; Action $14 skips both collision calls even in motion.
02:E8EC   8   8   JSL $04CB31       ; Check player contact before weapon contact.
02:E8F0   8   8   JSL $04CB74
02:E8F4   8   8   REP #$10
02:E8F6   8  16   LDX $3E
02:E8F8   8  16   LDA $0011,X       ; Copy the linked actor's current attributes.
02:E8FB   8  16   STA $11
02:E8FD   8  16   SEP #$10
02:E8FF   8   8   RTL
```

### 02:E900

Enter the primary exit dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
02:E900   8   8   LDA #$04
02:E902   8   8   STA $01           ; Switch the body to primary 4.
02:E904   8   8   STZ $02
02:E906   8   8   STZ $03
02:E908   8   8   STZ $3B
02:E90A   8   8   STZ $34           ; Clear the progress byte observed by separating parts.
02:E90C   8   8   RTL
```

### 02:E923

Register the body only after both entry gates pass.

```asm
; Source    M   X   Instruction       Interpretation
02:E923   8   8   REP #$20
02:E925  16   8   LDA $09DD
02:E928  16   8   CMP #$1AFE
02:E92B  16   8   BMI $02:E94A      ; Wait while the player X comparison against $1AFE is negative.
02:E92D  16   8   LDA $7FCDA0
02:E931  16   8   AND #$00FF
02:E934  16   8   BEQ $02:E94A      ; Also require the low byte at $7F:CDA0.
02:E936  16   8   TDC
02:E937  16   8   STA $1F1F         ; Write D to the two-byte boss slot reference.
02:E93A  16   8   SEP #$30
02:E93C   8   8   LDA #$02
02:E93E   8   8   STA $02           ; Begin the rise. The earlier branches can return with A16.
02:E940   8   8   LDA #$80
02:E942   8   8   LDX #$02
02:E944   8   8   LDY #$01
02:E946   8   8   JSL $04D5A2
02:E94A   8   8   RTS
```

### 02:E94B

Raise the body by one pixel per visit.

```asm
; Source    M   X   Instruction       Interpretation
02:E94B   8   8   REP #$20
02:E94D  16   8   LDA $09CC
02:E950  16   8   AND #$001F
02:E953  16   8   BNE $02:E95C      ; An extra request runs when the low five counter bits vanish.
02:E955  16   8   LDA #$0048
02:E958  16   8   JSL $01802B       ; This call site resumes with a word comparison against $013C.
02:E95C  16   8   LDA $08
02:E95E  16   8   CMP #$013C
02:E961  16   8   BMI $02:E969      ; Transition on Y below $013C, first $013B from the setup position.
02:E963  16   8   DEC $08
02:E965  16   8   INC $1EA4         ; Increment the background parameter as Y falls numerically.
02:E968  16   8   RTS
```

### 02:E969

Arm the fill after 157 one-pixel steps.

```asm
; Source    M   X   Instruction       Interpretation
02:E969  16   8   SEP #$20
02:E96B   8   8   LDA #$02
02:E96D   8   8   STA $39           ; Restart at count 2.
02:E96F   8   8   LDA #$04
02:E971   8   8   STA $02           ; Select action 4 and sequence 3.
02:E973   8   8   LDA #$03
02:E975   8   8   JSL $04B967
02:E979   8   8   RTS
```

### 02:E97A

Increment HP on alternate visits.

```asm
; Source    M   X   Instruction       Interpretation
02:E97A   8   8   DEC $39
02:E97C   8   8   BNE $02:E9B1      ; Return until the divider reaches zero.
02:E97E   8   8   LDA #$02
02:E980   8   8   STA $39
02:E982   8   8   LDA $27
02:E984   8   8   CMP #$20
02:E986   8   8   BEQ $02:E992      ; Test before adding. HP 32 takes 64 visits and the transition follows on visit 66.
02:E988   8   8   INC A
02:E989   8   8   STA $27
02:E98B   8   8   LDA #$15
02:E98D   8   8   JSL $01802B
02:E991   8   8   RTS
```

### 02:E992

Complete entry and release the player-state gate.

```asm
; Source    M   X   Instruction       Interpretation
02:E992   8   8   LDA #$1A
02:E994   8   8   JSL $0084BC
02:E998   8   8   LDA #$00
02:E99A   8   8   JSL $04B967
02:E99E   8   8   LDA #$06
02:E9A0   8   8   STA $02           ; Action 6 selects the next behavior.
02:E9A2   8   8   LDA $1F57
02:E9A5   8   8   STA $28           ; Restore the initial receiver.
02:E9A7   8   8   JSL $04D169       ; On the ordinary $0CD3 bit-6-clear path this helper clears $1F1D.
02:E9AB   8   8   LDA #$04
02:E9AD   8   8   JSL $04B967
02:E9B1   8   8   RTS
```

### 02:E9B2

Try an oscillation, at most twice in succession.

```asm
; Source    M   X   Instruction       Interpretation
02:E9B2   8   8   JSL $04BE35       ; The PHP/PLP helper advances $09D6..$09D7 and returns a sample.
02:E9B6   8   8   AND #$01
02:E9B8   8   8   BNE $02:E9D5      ; An odd sample chooses an attack.
02:E9BA   8   8   LDA $1F56
02:E9BD   8   8   CMP #$02
02:E9BF   8   8   BEQ $02:E9D5      ; At two repetitions force an attack even after an even sample.
02:E9C1   8   8   INC $1F56
02:E9C4   8   8   LDA #$60
02:E9C6   8   8   STA $39           ; Seed a 96-visit minimum, zero vertical speed and set increment $10.
02:E9C8   8   8   STZ $1C
02:E9CA   8   8   STZ $1D
02:E9CC   8   8   LDA #$10
02:E9CE   8   8   STA $1E
02:E9D0   8   8   LDA #$0C
02:E9D2   8   8   STA $02           ; Select action $0C.
02:E9D4   8   8   RTS
```

### 02:E9D5

Reset the repetition count and choose an attack.

```asm
; Source    M   X   Instruction       Interpretation
02:E9D5   8   8   STZ $1F56
02:E9D8   8   8   JSL $04BE35
02:E9DC   8   8   AND #$01
02:E9DE   8   8   BEQ $02:E9FC      ; A fresh even sample selects the aimed path.
02:E9E0   8   8   REP #$20
02:E9E2  16   8   STZ $1A
02:E9E4  16   8   LDA #$0400
02:E9E7  16   8   STA $1C           ; The other path gives the body vector (0,$0400).
02:E9E9  16   8   SEP #$20
02:E9EB   8   8   LDA #$08
02:E9ED   8   8   STA $02
02:E9EF   8   8   JSL $04BE35
02:E9F3   8   8   AND #$01
02:E9F5   8   8   ORA #$80
02:E9F7   8   8   STA $0B           ; Set bit 7 and a random side bit, then clear the body phase.
02:E9F9   8   8   STZ $03
02:E9FB   8   8   RTS
```

### 02:E9FC

Build the aimed vector.

```asm
; Source    M   X   Instruction       Interpretation
02:E9FC   8   8   LDA #$0A
02:E9FE   8   8   STA $02
02:EA00   8   8   JSR $EA50         ; Choose a side by player X.
02:EA03   8   8   LDA $0B
02:EA05   8   8   AND #$01
02:EA07   8   8   ASL A
02:EA08   8   8   TAY
02:EA09   8   8   REP #$20
02:EA0B  16   8   LDA $05
02:EA0D  16   8   SEC
02:EA0E  16   8   SBC $CE19,Y       ; Subtract the signed side offset since the opposite parity moves.
02:EA11  16   8   CLC
02:EA12  16   8   ADC $7FCDA2
02:EA16  16   8   SEC
02:EA17  16   8   SBC $7FCDA4
02:EA1B  16   8   STA $0000         ; Save the camera-adjusted origin X, followed by body Y and player X/Y in four words.
02:EA1E  16   8   LDA $08
02:EA20  16   8   STA $0002
02:EA23  16   8   LDA $09DD
02:EA26  16   8   STA $0004
02:EA29  16   8   LDA $09E0
02:EA2C  16   8   STA $0006
02:EA2F  16   8   JSL $04D323       ; Direction helper uses the two coordinate pairs.
02:EA33  16   8   REP #$20
02:EA35  16   8   AND #$00FF
02:EA38  16   8   ASL A
02:EA39  16   8   ASL A
02:EA3A  16   8   TAX               ; Byte index into four-byte vector rows under DBR $06.
02:EA3B  16   8   LDA $E18E,X
02:EA3E  16   8   ASL A
02:EA3F  16   8   STA $1A           ; Double X speed.
02:EA41  16   8   LDA $E190,X
02:EA44  16   8   ASL A
02:EA45  16   8   BPL $02:EA4B
02:EA47  16   8   EOR #$FFFF
02:EA4A  16   8   INC A
02:EA4B  16   8   STA $1C           ; Store the magnitude of twice the vertical component.
02:EA4D  16   8   SEP #$20
02:EA4F   8   8   RTS
```

### 02:EA50

Choose the command side by player position.

```asm
; Source    M   X   Instruction       Interpretation
02:EA50   8   8   REP #$20
02:EA52  16   8   LDA $09DD
02:EA55  16   8   CMP #$1B80
02:EA58  16   8   SEP #$20
02:EA5A   8   8   BPL $02:EA60      ; X below $1B80 selects bit 0 set.
02:EA5C   8   8   LDA #$01
02:EA5E   8   8   BRA $02:EA62
```

### 02:EA60

Publish the attack command.

```asm
; Source    M   X   Instruction       Interpretation
02:EA60   8   8   LDA #$00
02:EA62   8   8   ORA #$80          ; Both paths set the busy bit.
02:EA64   8   8   STA $0B
02:EA66   8   8   RTS
```

### 02:EA68

Wait for the leader to release the command.

```asm
; Source    M   X   Instruction       Interpretation
02:EA68   8   8   LDA $0B
02:EA6A   8   8   BNE $02:EA70      ; Stay in action 8 or $0A until +$0B becomes zero.
02:EA6C   8   8   LDA #$06
02:EA6E   8   8   STA $02
02:EA70   8   8   RTS
```

### 02:EA71

Reverse vertical acceleration near unit speed.

```asm
; Source    M   X   Instruction       Interpretation
02:EA71   8   8   REP #$20
02:EA73  16   8   LDA $1C
02:EA75  16   8   BPL $02:EA7B
02:EA77  16   8   EOR #$FFFF
02:EA7A  16   8   INC A
02:EA7B  16   8   CMP #$0100
02:EA7E  16   8   BCC $02:EA87      ; Compare absolute speed with $0100.
02:EA80  16   8   LDA $1E
02:EA82  16   8   EOR #$00E0        ; Toggle the low increment between $10 and $F0.
02:EA85  16   8   STA $1E
02:EA87  16   8   LDA $1E
02:EA89  16   8   AND #$00FF
02:EA8C  16   8   BIT #$0080
02:EA8F  16   8   BEQ $02:EA94
02:EA91  16   8   ORA #$FF00        ; Sign-extend the increment.
02:EA94  16   8   CLC
02:EA95  16   8   ADC $1C
02:EA97  16   8   STA $1C
02:EA99  16   8   SEP #$20
02:EA9B   8   8   JSL $02D812       ; Apply vertical velocity by subtraction.
02:EA9F   8   8   LDA $24
02:EAA1   8   8   SEC
02:EAA2   8   8   SBC $08
02:EAA4   8   8   CLC
02:EAA5   8   8   ADC $1EA4
02:EAA8   8   8   STA $1EA4         ; Adjust the low background byte by previous Y minus current Y.
02:EAAB   8   8   LDA $39
02:EAAD   8   8   BEQ $02:EAB2      ; Only test the return height on visits that begin at count zero.
02:EAAF   8   8   DEC $39
02:EAB1   8   8   RTS
```

### 02:EAB2

Finish oscillation at the entry height.

```asm
; Source    M   X   Instruction       Interpretation
02:EAB2   8   8   LDA #$3B
02:EAB4   8   8   CMP $08           ; Compare only the low byte with $3B.
02:EAB6   8   8   BNE $02:EAC3
02:EAB8   8   8   STA $08
02:EABA   8   8   LDA #$8D
02:EABC   8   8   STA $1EA4         ; Set the low background byte to $8D and return to selection.
02:EABF   8   8   LDA #$06
02:EAC1   8   8   STA $02
02:EAC3   8   8   RTS
```

### 02:EAC4

Shared empty action.

```asm
; Source    M   X   Instruction       Interpretation
02:EAC4   8   8   RTS               ; Two slots immediately return to the common post-action work.
```

### 02:EBB8

Give body defeat priority over leader motion.

```asm
; Source    M   X   Instruction       Interpretation
02:EBB8   8   8   REP #$10
02:EBBA   8  16   LDX $3E
02:EBBC   8  16   LDA $0001,X
02:EBBF   8  16   CMP #$04          ; Read the primary state through +$3E.
02:EBC1   8  16   BNE $02:EBCA
02:EBC3   8  16   STA $01
02:EBC5   8  16   LDA #$06
02:EBC7   8  16   STA $3B           ; On body state 4 choose exit offset 6. The early RTS leaves X16.
02:EBC9   8  16   RTS
```

### 02:EBCA

Call a leader phase, then clear the work gate.

```asm
; Source    M   X   Instruction       Interpretation
02:EBCA   8  16   SEP #$10
02:EBCC   8   8   LDX $03
02:EBCE   8   8   JSR ($EBD4,X)     ; The five phase words are indexed by +$03.
02:EBD1   8   8   STZ $3B           ; A leader clears +$3B even after the shared idle path set it.
02:EBD3   8   8   RTS
```

### 02:EBDE

Configure a leader, then immediately enter shared idle.

```asm
; Source    M   X   Instruction       Interpretation
02:EBDE   8   8   JSL $02E15C
02:EBE2   8   8   LDA #$04
02:EBE4   8   8   STA $12
02:EBE6   8   8   LDA #$01
02:EBE8   8   8   STA $26
02:EBEA   8   8   LDA #$0D
02:EBEC   8   8   STA $28           ; Set receiver $0D.
02:EBEE   8   8   STZ $39
02:EBF0   8   8   STZ $18
02:EBF2   8   8   LDA $0B
02:EBF4   8   8   AND #$01
02:EBF6   8   8   ROR A
02:EBF7   8   8   ROR A
02:EBF8   8   8   ROR A             ; Three rotations move subtype bit 0 to attribute bit 6.
02:EBF9   8   8   ORA #$29
02:EBFB   8   8   STA $11
02:EBFD   8   8   STA $38
02:EBFF   8   8   LDA #$00
02:EC01   8   8   JSL $04B967
02:EC05   8   8   LDA #$02
02:EC07   8   8   STA $03           ; Phase 2 can respond to a command on the same visit.
```

### 02:EC09

Read the body command through the backlink.

```asm
; Source    M   X   Instruction       Interpretation
02:EC09   8   8   REP #$10
02:EC0B   8  16   STZ $3B
02:EC0D   8  16   LDX $3E
02:EC0F   8  16   LDA $000B,X
02:EC12   8  16   BNE $02:EC1B      ; No command sets the gate and reattaches the part.
02:EC14   8  16   LDA #$01
02:EC16   8  16   STA $3B
02:EC18   8  16   JMP $EFD4         ; Tail call. The leader wrapper clears the gate, while a follower retains it.
```

### 02:EC1B

Compare the command side against subtype parity.

```asm
; Source    M   X   Instruction       Interpretation
02:EC1B   8  16   EOR $0B
02:EC1D   8  16   AND #$01
02:EC1F   8  16   BNE $02:EC28      ; Only opposite parity proceeds to motion.
02:EC21   8  16   LDA #$01
02:EC23   8  16   STA $3B
02:EC25   8  16   JMP $EFD4
```

### 02:EC28

Begin travel and scale a negative horizontal component.

```asm
; Source    M   X   Instruction       Interpretation
02:EC28   8  16   LDA #$04
02:EC2A   8  16   STA $03           ; Phase 4 is outbound.
02:EC2C   8  16   REP #$20
02:EC2E  16  16   LDA $001A,X
02:EC31  16  16   BPL $02:EC48
02:EC33  16  16   EOR #$FFFF
02:EC36  16  16   INC A
02:EC37  16  16   STA $0000
02:EC3A  16  16   JSR $EFF2         ; Scale magnitude by pair, then restore sign.
02:EC3D  16  16   LDA $0000
02:EC40  16  16   EOR #$FFFF
02:EC43  16  16   INC A
02:EC44  16  16   STA $1A
02:EC46  16  16   BRA $02:EC53
```

### 02:EC48

Scale a nonnegative horizontal component.

```asm
; Source    M   X   Instruction       Interpretation
02:EC48  16  16   STA $0000
02:EC4B  16  16   JSR $EFF2         ; The scaler restores the parent slot in X.
02:EC4E  16  16   LDA $0000
02:EC51  16  16   STA $1A
```

### 02:EC53

Scale and negate vertical speed before reattaching for launch.

```asm
; Source    M   X   Instruction       Interpretation
02:EC53  16  16   LDA $001C,X
02:EC56  16  16   STA $0000         ; The shared scaler operates on word $0000.
02:EC59  16  16   JSR $EFF2
02:EC5C  16  16   LDA $0000
02:EC5F  16  16   EOR #$FFFF
02:EC62  16  16   INC A
02:EC63  16  16   STA $1C
02:EC65  16  16   JMP $EFD4         ; This entry to $EFD4 has A16 and X16. Its first REP makes both word-sized.
```

### 02:EC68

Advance a leader and test its effective coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:EC68   8   8   SEP #$30
02:EC6A   8   8   INC $39           ; Count each outbound step.
02:EC6C   8   8   JSL $02D78E
02:EC70   8   8   REP #$20
02:EC72  16   8   LDA $05
02:EC74  16   8   STA $7FCDA6       ; Preserve local X while applying the camera difference.
02:EC78  16   8   CLC
02:EC79  16   8   ADC $7FCDA2
02:EC7D  16   8   SEC
02:EC7E  16   8   SBC $7FCDA4
02:EC82  16   8   STA $05
02:EC84  16   8   CMP #$1C00
02:EC87  16   8   BPL $02:ECB2      ; At X >= $1C00 begin the wait directly.
02:EC89  16   8   LDA $08
02:EC8B  16   8   CMP #$0100
02:EC8E  16   8   BMI $02:ECB2      ; Likewise below Y $0100.
02:EC90  16   8   CMP #$0184
02:EC93  16   8   SEP #$20
02:EC95   8   8   BPL $02:EC9F      ; Y >= $0184 takes the impact path.
02:EC97   8   8   JSL $04C0F7
02:EC9B   8   8   LDA $2B
02:EC9D   8   8   BEQ $02:ECC7      ; No contact returns to restore local X.
02:EC9F   8   8   LDA #$49
02:ECA1   8   8   JSL $01802B
02:ECA5   8   8   LDA #$1E
02:ECA7   8   8   LDX #$02
02:ECA9   8   8   LDY #$01
02:ECAB   8   8   JSL $04D5A2
02:ECAF   8   8   JSR $F02D         ; Issue the additional impact requests.
```

### 02:ECB2

Signal the outbound stop and restore local X.

```asm
; Source    M   X   Instruction       Interpretation
02:ECB2   8   8   SEP #$20          ; Bounds branches can arrive with word A. SEP normalizes it.
02:ECB4   8   8   LDA #$3C
02:ECB6   8   8   STA $3A           ; Set a 60-visit hold.
02:ECB8   8   8   REP #$10
02:ECBA   8  16   LDX $3E
02:ECBC   8  16   LDA #$01
02:ECBE   8  16   STA $0003,X       ; Tell the body phase 1 so followers stop.
02:ECC1   8  16   LDA #$06
02:ECC3   8  16   STA $03           ; Enter phase 6.
02:ECC5   8  16   SEP #$10
02:ECC7   8   8   LDA $7FCDA6       ; Both moving and stopped routes undo the temporary X adjustment.
02:ECCB   8   8   STA $05
02:ECCD   8   8   LDA $7FCDA7
02:ECD1   8   8   STA $06
02:ECD3   8   8   RTS
```

### 02:ECD4

Hold at the endpoint and start the return.

```asm
; Source    M   X   Instruction       Interpretation
02:ECD4   8   8   LDA $3A
02:ECD6   8   8   CMP #$3C
02:ECD8   8   8   BNE $02:ECE9      ; Only the first hold visit tests Y low byte < $82 and contact bit 2.
02:ECDA   8   8   LDA $08
02:ECDC   8   8   CMP #$82
02:ECDE   8   8   BCS $02:ECE9
02:ECE0   8   8   LDA $2B
02:ECE2   8   8   BIT #$04
02:ECE4   8   8   BEQ $02:ECE9
02:ECE6   8   8   JSR $EDBC         ; Call the local position-sampling helper.
02:ECE9   8   8   DEC $3A
02:ECEB   8   8   BNE $02:ED0E      ; Wait for the full countdown.
02:ECED   8   8   REP #$10
02:ECEF   8  16   LDX $3E
02:ECF1   8  16   LDA #$02
02:ECF3   8  16   STA $0003,X       ; Signal body phase 2.
02:ECF6   8  16   LDA #$08
02:ECF8   8  16   STA $03           ; Phase 8 reverses both velocity words.
02:ECFA   8  16   REP #$20
02:ECFC  16  16   LDA $1A
02:ECFE  16  16   EOR #$FFFF
02:ED01  16  16   INC A
02:ED02  16  16   STA $1A
02:ED04  16  16   LDA $1C
02:ED06  16  16   EOR #$FFFF
02:ED09  16  16   INC A
02:ED0A  16  16   STA $1C
02:ED0C  16  16   SEP #$30
02:ED0E   8   8   RTS
```

### 02:ED0F

Retrace the counted leader steps.

```asm
; Source    M   X   Instruction       Interpretation
02:ED0F   8   8   JSL $02D78E
02:ED13   8   8   DEC $39
02:ED15   8   8   BNE $02:ED29      ; Return until the outbound count expires.
02:ED17   8   8   REP #$10
02:ED19   8  16   LDX $3E
02:ED1B   8  16   LDA #$00
02:ED1D   8  16   STA $0003,X       ; Tell followers to reattach.
02:ED20   8  16   STZ $000B,X       ; Release the body from its attack wait.
02:ED23   8  16   LDA #$02
02:ED25   8  16   STA $03
02:ED27   8  16   SEP #$10
02:ED29   8   8   RTS
```

### 02:ED2A

Check body exit for each follower.

```asm
; Source    M   X   Instruction       Interpretation
02:ED2A   8   8   REP #$10
02:ED2C   8  16   LDX $3E
02:ED2E   8  16   LDA $0001,X
02:ED31   8  16   CMP #$04
02:ED33   8  16   BNE $02:ED3C      ; Follow normal phases unless body state is 4.
02:ED35   8  16   STA $01
02:ED37   8  16   LDA #$06
02:ED39   8  16   STA $3B           ; Select the same part exit as a leader.
02:ED3B   8  16   RTS
```

### 02:ED3C

Tail-dispatch the follower phase.

```asm
; Source    M   X   Instruction       Interpretation
02:ED3C   8  16   SEP #$10
02:ED3E   8   8   LDX $03
02:ED40   8   8   JMP ($ED43,X)     ; The direct jump preserves the work gate set by shared idle.
```

### 02:ED4D

Configure a follower.

```asm
; Source    M   X   Instruction       Interpretation
02:ED4D   8   8   JSL $02E15C
02:ED51   8   8   LDA #$04
02:ED53   8   8   STA $12
02:ED55   8   8   LDA #$29
02:ED57   8   8   STA $11
02:ED59   8   8   STA $38
02:ED5B   8   8   STZ $18
02:ED5D   8   8   STZ $28           ; Clear receiver and set +$30 to 1.
02:ED5F   8   8   LDA #$01
02:ED61   8   8   STA $30
02:ED63   8   8   LDA #$01
02:ED65   8   8   JSL $04B967
02:ED69   8   8   LDA #$02
02:ED6B   8   8   STA $03
02:ED6D   8   8   JMP $EC09         ; Join the same parity and launch test as the leaders.
```

### 02:ED70

Advance a follower.

```asm
; Source    M   X   Instruction       Interpretation
02:ED70   8   8   JSL $02D78E
02:ED74   8   8   REP #$10
02:ED76   8  16   LDX $3E
02:ED78   8  16   LDA $0003,X
02:ED7B   8  16   BEQ $02:ED81      ; A nonzero body phase stops the follower after this step.
02:ED7D   8  16   LDA #$06
02:ED7F   8  16   STA $03
02:ED81   8  16   SEP #$10
02:ED83   8   8   RTS
```

### 02:ED84

Hold a follower until the leader signals return.

```asm
; Source    M   X   Instruction       Interpretation
02:ED84   8   8   REP #$10
02:ED86   8  16   LDX $3E
02:ED88   8  16   LDA $0003,X
02:ED8B   8  16   CMP #$02
02:ED8D   8  16   BNE $02:EDA5      ; Wait specifically for body phase 2 before negating both speeds.
02:ED8F   8  16   LDA #$08
02:ED91   8  16   STA $03
02:ED93   8  16   REP #$20
02:ED95  16  16   LDA $1A
02:ED97  16  16   EOR #$FFFF
02:ED9A  16  16   INC A
02:ED9B  16  16   STA $1A
02:ED9D  16  16   LDA $1C
02:ED9F  16  16   EOR #$FFFF
02:EDA2  16  16   INC A
02:EDA3  16  16   STA $1C
02:EDA5  16  16   SEP #$30
02:EDA7   8   8   RTS
```

### 02:EDA8

Return a follower.

```asm
; Source    M   X   Instruction       Interpretation
02:EDA8   8   8   JSL $02D78E
02:EDAC   8   8   REP #$10
02:EDAE   8  16   LDX $3E
02:EDB0   8  16   LDA $0003,X
02:EDB3   8  16   BNE $02:EDB9      ; Follow body phase zero back to shared idle.
02:EDB5   8  16   LDA #$02
02:EDB7   8  16   STA $03
02:EDB9   8  16   SEP #$10
02:EDBB   8   8   RTS
```

### 02:EFF2

Scale a component in $0000 by part pair.

```asm
; Source    M   X   Instruction       Interpretation
02:EFF2  16  16   PHX               ; Save the full parent slot index.
02:EFF3  16  16   PHP
02:EFF4  16  16   SEP #$30
02:EFF6   8   8   LDA $0B
02:EFF8   8   8   AND #$0E          ; Constructed indices 0 to 7 give offsets 0, 2, 4 or 6.
02:EFFA   8   8   TAX
02:EFFB   8   8   REP #$20
02:EFFD  16   8   JMP ($F000,X)     ; Jump through four bank-$02 words.
```

### 02:F008

Three-quarter pair.

```asm
; Source    M   X   Instruction       Interpretation
02:F008  16   8   LDA $0000
02:F00B  16   8   LSR A
02:F00C  16   8   STA $0000
02:F00F  16   8   LSR A
02:F010  16   8   CLC
02:F011  16   8   ADC $0000         ; Sum separately truncated halves and quarters.
02:F014  16   8   STA $0000
02:F017  16   8   BRA $02:F02A
```

### 02:F019

Half-speed pair.

```asm
; Source    M   X   Instruction       Interpretation
02:F019  16   8   LDA $0000
02:F01C  16   8   LSR A
02:F01D  16   8   STA $0000         ; Keep floor of magnitude divided by two.
02:F020  16   8   BRA $02:F02A
```

### 02:F022

Quarter-speed pair.

```asm
; Source    M   X   Instruction       Interpretation
02:F022  16   8   LDA $0000
02:F025  16   8   LSR A
02:F026  16   8   LSR A
02:F027  16   8   STA $0000         ; Keep floor of magnitude divided by four.
```

### 02:F02A

Recover incoming M and X.

```asm
; Source    M   X   Instruction       Interpretation
02:F02A  16   8   PLP               ; Leader pair bypasses scaling. All paths restore the word index flag here.
```

### 02:F02B

Restore the linked slot.

```asm
; Source    M   X   Instruction       Interpretation
02:F02B  16  16   PLX               ; Pop the original two-byte X.
02:F02C  16  16   RTS
```

### 02:EAC5

Dispatch six exit states.

```asm
; Source    M   X   Instruction       Interpretation
02:EAC5   8   8   LDA #$80
02:EAC7   8   8   STA $1E6E         ; Repeat the $80 write while exiting.
02:EACA   8   8   LDX $3B
02:EACC   8   8   JMP ($EACF,X)     ; First three destinations serve the body, final three the parts.
```

### 02:EADB

Unregister the body and prepare the shared defeat controller.

```asm
; Source    M   X   Instruction       Interpretation
02:EADB   8   8   STZ $00CB
02:EADE   8   8   STZ $00CC
02:EAE1   8   8   STZ $00CD
02:EAE4   8   8   STZ $0B           ; Clear the attack command.
02:EAE6   8   8   LDA #$02
02:EAE8   8   8   STA $3B
02:EAEA   8   8   STZ $1F1F         ; Clear both bytes of the boss slot address.
02:EAED   8   8   STZ $1F20
02:EAF0   8   8   JSL $02D636
02:EAF4   8   8   RTL
```

### 02:EAF5

Poll the common defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:EAF5   8   8   JSL $3FE1C9       ; The common service dispatches by +$02 after setting $1F4F.
02:EAF9   8   8   LDA $34
02:EAFB   8   8   BMI $02:EAFF      ; Body exit waits specifically for bit 7 of +$34.
02:EAFD   8   8   RTL
```

### 02:EAFF

Start the final delay.

```asm
; Source    M   X   Instruction       Interpretation
02:EAFF   8   8   LDA #$04
02:EB01   8   8   STA $3B
02:EB03   8   8   LDA #$FA
02:EB05   8   8   STA $39           ; Count down from $FA (250).
02:EB07   8   8   RTL
```

### 02:EB08

Complete the encounter and hand off.

```asm
; Source    M   X   Instruction       Interpretation
02:EB08   8   8   DEC $39
02:EB0A   8   8   BNE $02:EB25      ; Early visits return at $EB25.
02:EB0C   8   8   LDA #$01
02:EB0E   8   8   STA $1FD3         ; Set the latch tested on the next setup.
02:EB11   8   8   DEC $0CC8         ; Decrement $0CC8 and set offsets +$0A, +1 and +2 to 1, 6 and 0.
02:EB14   8   8   LDA #$01
02:EB16   8   8   STA $0CD2
02:EB19   8   8   LDA #$06
02:EB1B   8   8   STA $0CC9
02:EB1E   8   8   STZ $0CCA
02:EB21   8   8   JML $02D928       ; Retire the body.
```

### 02:EB25

Countdown return.

```asm
; Source    M   X   Instruction       Interpretation
02:EB25   8   8   RTL               ; Leave the body allocated.
```

### 02:EB26

Wait for part separation.

```asm
; Source    M   X   Instruction       Interpretation
02:EB26   8   8   REP #$10
02:EB28   8  16   LDX $3E
02:EB2A   8  16   LDA $0034,X
02:EB2D   8  16   SEP #$10
02:EB2F   8   8   BNE $02:EB43      ; Any nonzero progress in the body releases the parts. The sign bit is unnecessary here.
02:EB31   8   8   LDA $02
02:EB33   8   8   CMP #$14
02:EB35   8   8   BNE $02:EB3E
02:EB37   8   8   LDA $03
02:EB39   8   8   CMP #$02
02:EB3B   8   8   BNE $02:EB3E      ; Only an attached follower skips the visibility call.
02:EB3D   8   8   RTL
```

### 02:EB3E

Refresh a waiting part.

```asm
; Source    M   X   Instruction       Interpretation
02:EB3E   8   8   JSL $02D636       ; Recheck camera bounds.
02:EB42   8   8   RTL
```

### 02:EB43

Separate a part above the viewport.

```asm
; Source    M   X   Instruction       Interpretation
02:EB43   8   8   REP #$20
02:EB45  16   8   LDA #$FB00
02:EB48  16   8   STA $1C           ; Set vertical speed to -5 pixels per motion update and zero horizontal speed.
02:EB4A  16   8   STZ $1A
02:EB4C  16   8   LDA $1E60
02:EB4F  16   8   SEC
02:EB50  16   8   SBC #$0030
02:EB53  16   8   STA $08           ; Start $30 above camera Y.
02:EB55  16   8   JSL $04BE35
02:EB59  16   8   AND #$003F
02:EB5C  16   8   ASL A
02:EB5D  16   8   CLC
02:EB5E  16   8   ADC $1E5D
02:EB61  16   8   CLC
02:EB62  16   8   ADC #$0040
02:EB65  16   8   STA $05           ; Camera X plus $40 plus twice a six-bit sample.
02:EB67  16   8   SEP #$20
02:EB69   8   8   LDA #$08
02:EB6B   8   8   STA $3B
02:EB6D   8   8   STZ $39
02:EB6F   8   8   LDA $38
02:EB71   8   8   TSB $11
02:EB73   8   8   LDA $0B
02:EB75   8   8   AND #$0F
02:EB77   8   8   ASL A
02:EB78   8   8   TAX
02:EB79   8   8   LDA $CE45,X       ; DBR $06. Eight delay and sequence pairs indexed by subtype * 2.
02:EB7C   8   8   STA $3A
02:EB7E   8   8   LDA $CE46,X
02:EB81   8   8   JML $04B967       ; Tail-call the sequence setter.
```

### 02:EB85

Delay each part independently.

```asm
; Source    M   X   Instruction       Interpretation
02:EB85   8   8   LDA $3A
02:EB87   8   8   BEQ $02:EB8C      ; Motion starts on a visit that sees zero.
02:EB89   8   8   DEC $3A
02:EB8B   8   8   RTL
```

### 02:EB8C

Move downward and check retirement on alternate visits.

```asm
; Source    M   X   Instruction       Interpretation
02:EB8C   8   8   JSL $02D78E
02:EB90   8   8   DEC $39
02:EB92   8   8   LDA $39
02:EB94   8   8   AND #$01
02:EB96   8   8   BEQ $02:EBB3      ; Only odd counts run visibility, sequence and threshold checks.
02:EB98   8   8   JSL $02D636
02:EB9C   8   8   JSL $04B94A
02:EBA0   8   8   REP #$20
02:EBA2  16   8   LDA $1E60
02:EBA5  16   8   CLC
02:EBA6  16   8   ADC #$0100
02:EBA9  16   8   CMP $08
02:EBAB  16   8   SEP #$20
02:EBAD   8   8   BCS $02:EBB3      ; Advance twice to exit offset $0A when Y exceeds camera Y + $100.
02:EBAF   8   8   INC $3B
02:EBB1   8   8   INC $3B
02:EBB3   8   8   RTL
```

### 02:EBB4

Retire the separated part.

```asm
; Source    M   X   Instruction       Interpretation
02:EBB4   8   8   JML $02D928       ; Same slot-clear tail as the body.
```

### 80:DD7E

Verify the stage event directory entry.

```asm
; Source    M   X   Instruction       Interpretation
80:DD7E   8   8   SEP #$30
80:DD80   8   8   LDA #$3C
80:DD82   8   8   PHA
80:DD83   8   8   PLB               ; Use data bank $3C.
80:DD84   8   8   LDA $1FAE
80:DD87   8   8   ASL A             ; Stage 00 selects the first word.
80:DD88   8   8   TAX
80:DD89   8   8   REP #$20
80:DD8B  16   8   LDA $CE4B,X       ; $3C:CE6B begins the stream containing event 93 at $3C:D127.
80:DD8E  16   8   STA $10
```

### 80:DF4D

Map the selected seven-byte event into the allocated slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DF4D   8  16   LDY #$0001
80:DF50   8  16   LDA ($18),Y       ; With DBR $3C and source offset $D127, read Y $0170.
80:DF52   8  16   INY
80:DF53   8  16   STA $0008,X
80:DF56   8  16   LDA ($18),Y
80:DF58   8  16   INY
80:DF59   8  16   STA $0009,X
80:DF5C   8  16   LDA ($18),Y
80:DF5E   8  16   INY
80:DF5F   8  16   STA $000A,X       ; Event +3 gives actor ID $50.
80:DF62   8  16   LDA ($18),Y
80:DF64   8  16   INY
80:DF65   8  16   STA $000B,X       ; Event +4 is subtype 0.
80:DF68   8  16   LDA ($18),Y
80:DF6A   8  16   INY
80:DF6B   8  16   STA $0005,X
80:DF6E   8  16   LDA ($18),Y
80:DF70   8  16   AND #$1F          ; Strip flags to recover the high byte of X $1A20.
80:DF72   8  16   STA $0006,X
80:DF75   8  16   INC $0000,X       ; Mark active after copying the event fields.
```

## Sources

- `docs/bosses/X3.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-actor-blady.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`

## Open questions

- The event and checkpoint bytes do not establish the live route, activation time, camera values or the writer that satisfies $7F:CDA0 during this encounter.
- Slot order, exhaustion, resulting part counts, collision outcomes and the next scene need runtime verification. An unallocated leader could leave an attack waiting on its completion signal.
- The review follows control and coordinates. It leaves downstream environment changes, animation contents and the script at $0CC8 outside scope.
- The two empty action slots at $0E and $10 have no demonstrated writers in this controller. The common post-action path would treat $10 as linked.
