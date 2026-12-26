# X2 — Charged selection $0A and the five-way shot in pool $F90D

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Player request $04 with selection $0A reads ID $14 from $06AF71. The first occupied weapon slot starts with parameter zero. Its tenth ordinary waiting advance publishes the split marker, observed on visit eleven. Up to four new slots take parameters 4, 3, 2, 1 in that order. A shortage leaves the successful prefix intact and consumes the split. With uninterrupted flight, the central and outer shots change course on motion update 29 and the inner pair on update 30. These are per-slot update counts. The player stores a primary-shot count separately from the count of initialized members. This distinction matters if the primary retires before the children.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon DP | +$00 | 1 | Occupied byte checked by the scan. Allocation tests the combined status and mode word. | `80:D0A8`, `00:DB07`, `01:A5EB`, `00:DB69` |
| Weapon DP | +$01 | 1 | Even mode offset. Zero initializes, two runs flight, four and six enter eight, eight handles the end sequence and ten frees the slot. | `01:A540`, `01:A553`, `01:A644`, `01:A656`, `01:A68D` |
| Weapon DP | +$02 | 1 | Flight offset zero waits for the split, two rises and four falls. Cleared in the release helper. | `01:A5A7`, `01:A5C3`, `01:A5D8`, `01:A622`, `00:DB6B` |
| Weapon DP | +$04 | 3 | X coordinate with low fractional byte and integer at +$05. Integer words alone are copied on split. | `01:8955`, `01:A5FE`, `01:A600`, `00:D9B6`, `00:D9C3` |
| Weapon DP | +$07 | 3 | Y coordinate with low fractional byte and integer at +$08. Positive upward rate decreases Y. | `01:895E`, `01:A603`, `01:A605`, `00:D9CC`, `00:D9DF` |
| Weapon DP | +$0A | 1 | ID $14 shared by all members in the local $F90D table. | `08:B923`, `80:D100`, `01:A5F0` |
| Weapon DP | +$0B | 1 | Primary zero or children 4 through 1. Indexes both motion tables without range checks. | `08:B75B`, `01:A572`, `01:A5F4`, `01:A696` |
| Weapon DP | +$0E | 1 | Visibility byte. $81 becomes one after the wrapper mask. Falling consults it before the new visibility test. | `80:D0FE`, `01:A63E`, `00:D87B`, `00:D882` |
| Weapon DP | +$0F | 1 | Bit seven marks a control transition. The shot tests before calling the advance routine. | `01:A5D2`, `01:A687`, `08:C6CD` |
| Weapon DP | +$11 | 1 | Attribute copied on split. Bit six supplies facing for the primary anchor only. | `01:A56E`, `01:A5F7`, `01:A5F9`, `01:8949` |
| Weapon DP | +$12 | 1 | Queue offset zero on initialization. | `01:A561`, `00:D886` |
| Weapon DP | +$13 | 1 | Control dwell in actual advances. Selector zero reaches the first marked record after ten advances. Selector three takes sixteen. | `08:C6C7`, `08:C677` |
| Weapon DP | +$14 | 2 | Bank-local cursor in bank $2F. Family base $D54D. Selectors zero to three start at $D555, $D569, $D57D and $D582. | `08:C6A9`, `08:C6BD`, `08:C6C1` |
| Weapon DP | +$16 | 1 | Control family $87. | `01:A59A`, `08:C697` |
| Weapon DP | +$1A | 2 | Signed horizontal velocity in 8.8 units. Initial subpixels per update by parameter 0 to 4 are 0, 400, -400, 787, -787. Final offsets before zeroing are 0, 12000, -12000, 22823 and -22823 subpixels. | `01:A57D`, `00:D936`, `01:A628`, `01:A62A` |
| Weapon DP | +$1C | 2 | Signed upward velocity in 8.8 units. Center, inner pair, outer pair start at 2304, 2269, 2165 subpixels per update. The first negative rates are -16, -71, -10. Net rises at that point are 32016, 31800, 30160 subpixels respectively. | `01:A582`, `00:D928`, `01:A61C`, `01:A651` |
| Weapon DP | +$1E | 2 | Two unsigned decrements, upward then horizontal. Initial vertical values are 80, 78, 78, 75, 75. Horizontal is zero. Falling replaces just the first byte with 96. | `01:A58A`, `01:A626`, `00:D91D`, `00:D92B` |
| Weapon DP | +$20 | 2 | Local descriptor word $B9F1 during flight and $B9F5 during the end sequence. Its downstream interpretation is outside this review. | `01:A58F`, `01:A67C` |
| Weapon DP | +$30 | 1 | End sequence toggles bit zero, then first case clears the byte or final marker sets it to $0A. | `01:A559`, `01:A65C`, `01:A66F`, `01:A68F` |
| Weapon DP | +$31 | 2 | Local base $9FBE. $08C9DF reads a relative word in DBR $05 using twice the masked +$17. | `01:A594` |
| Weapon DP | +$37 | 1 | Independent end-sequence offset zero or two. | `01:A55B`, `01:A65E`, `01:A66D` |
| Weapon DP | +$3C | 1 | Even pose offset for the integer launch anchor. | `08:B78A`, `01:892B` |
| Player DP $09D8 | +$33 | 1 | Even selection byte $0A gives ordinal five. +$34 must be zero for the word index used on this route. | `08:B749`, `08:B88A`, `08:B904` |
| Player DP $09D8 | +$59 | 1 | Pending request. Four selects charged row after a positive base-energy test. | `08:97CC`, `08:B8CC`, `08:B797` |
| WRAM | $0A0D | 1 | Player +$35. One primary purchase adds one. Only the primary release subtracts one. | `08:B6EA`, `08:B735`, `08:B84B`, `01:A69A` |
| WRAM | $0A55 | 1 | Player +$7D. Every initialized member adds one. A surviving child can still veto a later selection $0A after the primary count returns to zero. | `08:B70D`, `08:B84F`, `01:A59C`, `01:A69D`, `08:BBD7` |
| ROM bank $06 | $B9F9 | 20 | Five four-byte pairs of signed 8.8 velocities in parameter order. | `01:A57A`, `01:A57F` |
| ROM bank $06 | $BA0D | 10 | Five two-byte acceleration records in the same order. | `01:A587` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F935` | `BD F9` | `80` | `80:F9BD` | `80:D104` | Bank 80 local table $F90D plus twice ID $14. This scan reads the two-byte word at offset $28. |
| `80:F9BE` | `40 A5 01` | encoded | `01:A540` | `80:F9BD` | Long address encoded in the assigned bridge. |
| `01:A545` | `51 A5` | `01` | `01:A551` | `01:A542` | Initialize. Bank 01 word selected at byte offset $00. |
| `01:A547` | `C3 A5` | `01` | `01:A5C3` | `01:A542` | Flight. Bank 01 word selected at byte offset $02. |
| `01:A549` | `54 A6` | `01` | `01:A654` | `01:A542` | End alias four. Bank 01 word selected at byte offset $04. |
| `01:A54B` | `54 A6` | `01` | `01:A654` | `01:A542` | End alias six. Bank 01 word selected at byte offset $06. |
| `01:A54D` | `58 A6` | `01` | `01:A658` | `01:A542` | End sequence. Bank 01 word selected at byte offset $08. |
| `01:A54F` | `96 A6` | `01` | `01:A696` | `01:A542` | Retire. Bank 01 word selected at byte offset $0A. |
| `01:A5CC` | `D2 A5` | `01` | `01:A5D2` | `01:A5C5` | Split wait. Bank 01 word selected at byte offset $00. |
| `01:A5CE` | `14 A6` | `01` | `01:A614` | `01:A5C5` | Rising. Bank 01 word selected at byte offset $02. |
| `01:A5D0` | `33 A6` | `01` | `01:A633` | `01:A5C5` | Falling. Bank 01 word selected at byte offset $04. |
| `01:A667` | `6B A6` | `01` | `01:A66B` | `01:A660` | Start end sequence. Bank 01 word selected at byte offset $00. |
| `01:A669` | `87 A6` | `01` | `01:A687` | `01:A660` | Wait for final marker. Bank 01 word selected at byte offset $02. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | First local queue word selected by +$12 equal to zero. |
| `2F:A195` | `4D D5 2F` | encoded | `2F:D54D` | `08:C6A5` | Family $87 with three-byte stride. Bank is fetched separately at $08C6AD. |
| `80:CEA5` | `28 94 08` | encoded | `08:9428` | `80:CEA4` | Player update. |
| `80:CEB6` | `C2 D0` | `80` | `80:D0C2` | `80:CEB5` | Restricted weapon pass. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | Ordinary weapon pass. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Snapshot and dispatch. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Dispatch without snapshot. |
| `08:97D9` | `E7 B6` | `08` | `08:B6E7` | `08:97D8` | Example launch caller. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Player candidate search. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Common admission and code selection. |
| `01:A5B2` | `2B 89 01` | encoded | `01:892B` | `01:A5B1` | Pose anchor. |
| `01:A5BC` | `B8 C9 08` | encoded | `08:C9B8` | `01:A5BB` | Consume pending control. |
| `01:A5E6` | `02 DB 00` | encoded | `00:DB02` | `01:A5E5` | Child search. |
| `01:A6A1` | `67 DB 00` | encoded | `00:DB67` | `01:A6A0` | Release. |
| `01:A5AC` | `90 C6 08` | encoded | `08:C690` | `01:A5AB` | Install a control selector. |
| `01:A5B8` | `90 C6 08` | encoded | `08:C690` | `01:A5B7` | Install a control selector. |
| `01:A5DD` | `90 C6 08` | encoded | `08:C690` | `01:A5DC` | Install a control selector. |
| `01:A62F` | `90 C6 08` | encoded | `08:C690` | `01:A62E` | Install a control selector. |
| `01:A683` | `90 C6 08` | encoded | `08:C690` | `01:A682` | Install a control selector. |
| `01:A610` | `73 C6 08` | encoded | `08:C673` | `01:A60F` | Advance one dwell. |
| `01:A615` | `73 C6 08` | encoded | `08:C673` | `01:A614` | Advance one dwell. |
| `01:A692` | `73 C6 08` | encoded | `08:C673` | `01:A691` | Advance one dwell. |
| `01:A619` | `19 D9 00` | encoded | `00:D919` | `01:A618` | Update rates and integrate. |
| `01:A648` | `19 D9 00` | encoded | `00:D919` | `01:A647` | Update rates and integrate. |
| `01:A5C0` | `59 D8 00` | encoded | `00:D859` | `01:A5BF` | Visibility tail and long return. |
| `01:A5C9` | `59 D8 00` | encoded | `00:D859` | `01:A5C8` | Visibility tail and long return. |
| `01:A664` | `59 D8 00` | encoded | `00:D859` | `01:A663` | Visibility tail and long return. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Data bank at startup.

```asm
; Source    M   X   Instruction       Interpretation
00:8036   8   8   SEP #$30          ; Force both widths to eight before pushing the bank byte.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Set DBR to $06 for ordinary absolute reads.
```

### 80:CEA4

One schedule of the player and weapon passes.

```asm
; Source    M   X   Instruction       Interpretation
80:CEA4   8   8   JSL $089428       ; Player update precedes this weapon scan.
80:CEA8   8   8   STZ $0A04
80:CEAB   8   8   LDA $1F35
80:CEAE   8   8   BNE $80:CECA      ; Skip this group when $1F35 is set. A later scan is also present at $80CEF6.
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; Zero selects ordinary simulation.
80:CEB5   8   8   JSR $D0C2         ; Nonzero selects the restricted scan.
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Ordinary scan request.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; Call within program bank $80.
```

### 80:D0A0

Visit nine weapon records in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8
80:D0A5  16   8   TCD               ; Direct page is the current record. Both widths become byte on each visit.
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; An occupied slot gets the position snapshot and controller.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; Read $1F25 again after each call. A change can alter the remainder of the scan.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; A child allocated above its parent can be reached later in this same ordinary pass. Earlier slots wait.
80:D0BA  16   8   CMP #$1318        ; Exclusive limit $1318, final slot $12D8.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Only a negative status still dispatches the controller.
80:D0D0   8   8   JSR $D0FA         ; Skip position snapshot on this path.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Refresh a previously submitted slot while restricted.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; A positive-status shot with a clear display sign receives no refresh here.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Resume ordinary stepping if restriction clears.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Snapshot coordinates and dispatch the table-local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Keep old integer X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Keep old integer Y.
80:D0FA  16   8   SEP #$20
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear only bit 7, preserving the low visibility bit tested by the falling shot.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; A8 and X8. Twice $14 selects $80F935 in the program bank.
```

### 80:F9BD

ID $14 long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9BD   8   8   JSL $01A540       ; Call the controller with the selected record in direct page.
80:F9C1   8   8   RTS               ; Return to the bank 80 caller after the long return.
```

### 08:9428

Player direct page binding.

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP
08:9429   8   8   PHD
08:942A   8   8   SEP #$30          ; Force A8 and X8 before player logic.
08:942C   8   8   PEA $09D8
08:942F   8   8   PLD               ; Load DP = $09D8. Thus player +$35 and +$7D alias $0A0D and $0A55.
```

### 08:97CC

A player-state call to the launch gate.

```asm
; Source    M   X   Instruction       Interpretation
08:97CC   8   8   LDA $59
08:97CE   8   8   BNE $08:97D6      ; A pending request bypasses the edge test.
08:97D0   8   8   LDA $3B
08:97D2   8   8   BIT #$40          ; Otherwise require the shot edge.
08:97D4   8   8   BEQ $08:97DB
08:97D6   8   8   LDA #$09
08:97D8   8   8   JSR $B6E7         ; The immediate $09 is a pose input. The weapon selector is +$33.
```

### 08:B6E2

Early rejection.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E2   8   8   SEP #$10
08:B6E4   8   8   STZ $59           ; Consume pending shot request and return with 8-bit indexes.
08:B6E6   8   8   RTS
```

### 08:B6E7

Admission before the candidate has been chosen.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Reject at or above the simultaneous limit.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; A pending publication blocks this launch.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711
08:B70D   8   8   LDA $7D           ; Selection $0A reaches this extra veto even when +$35 is zero.
08:B70F   8   8   BNE $08:B6E2
08:B711   8   8   JSL $00DB02       ; The allocator returns A8 and X16. Both failure and success keep X wide.
```

### 08:B715

Check the request, publish a primary, and cache its pose.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; Allocation failure jumps straight to the cleanup SEP.
08:B717   8  16   JSR $B837         ; Y becomes the candidate while X indexes the actor rows. TYX restores the candidate on the selected path.
08:B71A   8  16   BEQ $08:B795      ; Zero rejects.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; For actor $14 this records $15.
08:B720   8  16   JSR $C4E9         ; The helper preserves the selected word X by PHX, SEP #$10 and REP #$10 before PLX at $08C51E.
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; A nonzero +$3D skips occupation even here.
08:B735   8  16   INC $35           ; Count one primary in player +$35.
08:B737   8  16   INC $0000,X       ; Claim the candidate.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Selection $0A skips the exceptional $0C parameter override.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; The new primary receives parameter zero.
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y       ; For $15 the byte at $06AFF0 equals one, allowing the pose path.
08:B767   8  16   BEQ $08:B795
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50
08:B76D   8  16   STZ $6F
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001
08:B774   8  16   PHX
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A         ; The bank-local veneer calls the status-preserving setter. X is saved around the call.
08:B780   8  16   PLX
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A
08:B78A   8  16   STA $003C,X       ; Cache an even pose offset on the weapon.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
08:B795   8  16   SEP #$10          ; Restore byte indexes and clear the request.
08:B797   8   8   STZ $59
08:B799   8   8   RTS
```

### 08:B837

Charged admission with a free record.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856
08:B84B   8  16   LDA $35           ; Selection $0A with request $04 requires zero primary count.
08:B84D   8  16   BNE $08:B853
08:B84F   8  16   LDA $7D           ; Also require zero at the player alias for $0A55.
08:B851   8  16   BEQ $08:B856
08:B853   8  16   LDA #$00          ; Return zero with X16.
08:B855   8  16   RTS
```

### 08:B856

Prepare the candidate before any special-energy check.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Retain candidate in Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X
08:B86A   8  16   STA $000A,Y       ; Write provisional code before the charged-row lookup.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Clear candidate +$12 using Y.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Special selections go to the cost path.
08:B885   8  16   JMP $B926
```

### 08:B888

Check base energy.

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20
08:B88A  16  16   LDX $33           ; Word index includes +$34, assumed zero for selection $0A.
08:B88C  16  16   LDA $AF28,X       ; Bank $06 at $AF32 gives base $0080 before any discount.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0
08:B89D  16  16   LSR $0002
08:B8A0  16  16   LDA $1FB8,X
08:B8A3  16  16   BIT #$3F00
08:B8A6  16  16   BEQ $08:B8B8      ; No usable whole energy unit returns zero.
08:B8A8  16  16   AND #$3FFF
08:B8AB  16  16   CPX #$0012
08:B8AE  16  16   BNE $08:B8BA      ; $0A bypasses the separate $12 test.
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D
```

### 08:B8BA

Follow the charged row through the two debits.

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002
08:B8BE  16  16   BPL $08:B8C3
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X       ; Commit clamped base debit.
08:B8C9  16  16   STZ $0004
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Request four takes the additional debit.
08:B8D6  16  16   LDA $AF3E,X       ; Extra $0180 at $06AF48, halved if $1FD0 bit zero is set.
08:B8D9  16  16   STA $0002
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001
08:B8E2  16  16   BEQ $08:B8E7
08:B8E4  16  16   LSR $0002
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002
08:B8F1  16  16   BPL $08:B8F6
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000
08:B8F9  16  16   STA $1FB8,X
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; Use row displacement eleven.
08:B902  16  16   SEP #$20
08:B904   8  16   LDA $33
08:B906   8  16   LSR A
08:B907   8  16   CLC
08:B908   8  16   ADC $0004
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; Bank $06, $AF61 + ($0A / 2) + $0B = $AF71. The normal entry at $AF66 is $0B, the charged entry is $14.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; The mapped ID reaches the ordinary publication path.
08:B915   8  16   TSB $87
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D
```

### 08:B923

Publish the selected shot ID.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Store $14 in candidate +$0A.
08:B926   8  16   STZ $0012,X       ; X still indexes the charged row at $10. This store therefore clears $0022 on this path.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Restore X from the candidate Y only after reloading the ID.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS               ; A8 X16 at return.
```

### 01:A540

Main mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:A540   8   8   LDX $01           ; The bridge inherits A8 X8. Use the mode byte directly, without another shift.
01:A542   8   8   JMP ($A545,X)     ; Six local words. Modes four and six alias exactly.
```

### 01:A551

Initialize a primary or a new member.

```asm
; Source    M   X   Instruction       Interpretation
01:A551   8   8   LDA #$02
01:A553   8   8   STA $01           ; Set main mode two. The initial zero substate is inherited from the free record.
01:A555   8   8   LDA #$FF
01:A557   8   8   STA $10
01:A559   8   8   STZ $30
01:A55B   8   8   STZ $37           ; Reset the secondary end sequence.
01:A55D   8   8   LDA #$02
01:A55F   8   8   STA $18
01:A561   8   8   STZ $12           ; Choose queue zero.
01:A563   8   8   LDA $0B
01:A565   8   8   BNE $01:A570      ; Nonzero parameter keeps the attribute copied by the parent.
01:A567   8   8   LDA $09E9
01:A56A   8   8   AND #$70
01:A56C   8   8   ORA #$06
01:A56E   8   8   STA $11           ; Primary inherits player bits 4 to 6, plus six.
01:A570   8   8   REP #$20
01:A572  16   8   LDA $0B
01:A574  16   8   AND #$00FF        ; Mask the high byte before forming the velocity offset.
01:A577  16   8   ASL A
01:A578  16   8   ASL A
01:A579  16   8   TAX
01:A57A  16   8   LDA $B9F9,X       ; DBR $06. Two signed 8.8 words per member. The X rate is not mirrored by player facing.
01:A57D  16   8   STA $1A
01:A57F  16   8   LDA $B9FB,X
01:A582  16   8   STA $1C
01:A584  16   8   TXA
01:A585  16   8   LSR A
01:A586  16   8   TAX
01:A587  16   8   LDA $BA0D,X       ; Halve that byte offset for the two acceleration bytes.
01:A58A  16   8   STA $1E
01:A58C  16   8   LDA #$B9F1
01:A58F  16   8   STA $20           ; Install initial descriptor.
01:A591  16   8   LDA #$9FBE
01:A594  16   8   STA $31           ; Store a bank-local word. The later $08C9B8 call selects DBR $05 for this indirection.
01:A596  16   8   SEP #$20
01:A598   8   8   LDA #$87
01:A59A   8   8   STA $16
01:A59C   8   8   INC $0A55         ; Count each initialized member, including the primary. Allocation alone does not increment this.
01:A59F   8   8   LDA $0B
01:A5A1   8   8   BEQ $01:A5B1
01:A5A3   8   8   LDA #$02
01:A5A5   8   8   STA $01
01:A5A7   8   8   STA $02           ; Children skip the split wait and enter rising motion on their next visit.
01:A5A9   8   8   LDA #$01
01:A5AB   8   8   JSL $08C690       ; Install selector one. The setter saves P and DBR and returns with A8 X8.
01:A5AF   8   8   BRA $01:A5BF      ; Go directly to the shared display tail without a motion update.
```

### 01:A5B1

Anchor the primary and install its waiting control record.

```asm
; Source    M   X   Instruction       Interpretation
01:A5B1   8   8   JSL $01892B       ; Use the cached pose and current player coordinates. The helper returns A8 X8.
01:A5B5   8   8   LDA #$00
01:A5B7   8   8   JSL $08C690       ; Start selector zero. There is no advance on initialization.
01:A5BB   8   8   JSL $08C9B8       ; Consume pending resource control. $08C9B6 or $08CA59 restores saved status, with bank $06 restored after the working path.
```

### 01:A5BF

Shared initialization exit.

```asm
; Source    M   X   Instruction       Interpretation
01:A5BF   8   8   JML $00D859       ; Tail return via the visibility test to the bridge RTS.
```

### 01:A5C3

Main mode two.

```asm
; Source    M   X   Instruction       Interpretation
01:A5C3   8   8   LDX $02
01:A5C5   8   8   JSR ($A5CC,X)     ; Local subroutine table indexed by even +$02. Each case returns A8 X8 by RTS.
01:A5C8   8   8   JML $00D859       ; Refresh display after the subroutine, even on a newly requested retirement.
```

### 01:A5D2

Wait and split once.

```asm
; Source    M   X   Instruction       Interpretation
01:A5D2   8   8   LDA $0F
01:A5D4   8   8   BPL $01:A60F      ; Test the old sign before advancing. Selector zero first publishes a negative marker after ten advances.
01:A5D6   8   8   LDA #$02
01:A5D8   8   8   STA $02           ; Commit the rising substate before requesting any free record.
01:A5DA   8   8   LDA #$01
01:A5DC   8   8   JSL $08C690       ; Replace the waiting record with selector one.
01:A5E0   8   8   REP #$10          ; Keep both indexes wide for the allocation loop.
01:A5E2   8  16   LDY #$0004
01:A5E5   8  16   JSL $00DB02       ; Each request restarts at the lowest address. The allocator preserves Y.
01:A5E9   8  16   BNE $01:A60D      ; On first failure break immediately. There is no rollback, retry or reservation for the remaining members.
01:A5EB   8  16   INC $0000,X       ; Occupy one record.
01:A5EE   8  16   LDA #$14
01:A5F0   8  16   STA $000A,X       ; Use the same table-local ID.
01:A5F3   8  16   TYA
01:A5F4   8  16   STA $000B,X       ; Y supplies 4, 3, 2, 1 in order. One available slot therefore emits only the negative outer X rate.
01:A5F7   8  16   LDA $11
01:A5F9   8  16   STA $0011,X       ; Copy attributes.
01:A5FC   8  16   REP #$20
01:A5FE  16  16   LDA $05
01:A600  16  16   STA $0005,X       ; Copy integer X only.
01:A603  16  16   LDA $08
01:A605  16  16   STA $0008,X       ; Copy integer Y only.
01:A608  16  16   SEP #$20
01:A60A   8  16   DEY
01:A60B   8  16   BNE $01:A5E5
01:A60D   8  16   SEP #$10          ; Restore X8 after exhaustion or failure.
01:A60F   8   8   JSL $08C673       ; Advance once, including on the split visit. No motion yet.
01:A613   8   8   RTS
```

### 01:A614

Rising integration and change of course.

```asm
; Source    M   X   Instruction       Interpretation
01:A614   8   8   JSL $08C673
01:A618   8   8   JSL $00D919       ; Acceleration precedes position integration. The helper restores P.
01:A61C   8   8   LDA $1D
01:A61E   8   8   BPL $01:A632      ; Take the transition only after the updated upward word becomes negative. Zero would continue.
01:A620   8   8   LDA #$04
01:A622   8   8   STA $02           ; Commit falling after the final horizontal step.
01:A624   8   8   LDA #$60
01:A626   8   8   STA $1E           ; Vertical decrement becomes 96 subpixels per motion update squared.
01:A628   8   8   STZ $1A
01:A62A   8   8   STZ $1B           ; Both horizontal rate bytes are now zero.
01:A62C   8   8   LDA #$02
01:A62E   8   8   JSL $08C690       ; Start selector two. The falling handler has no control advance.
01:A632   8   8   RTS
```

### 01:A633

Camera and previous visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
01:A633   8   8   REP #$20
01:A635  16   8   LDA $1E60
01:A638  16   8   CMP $08           ; Compare camera Y minus integer shot Y. SEP preserves the N flag.
01:A63A  16   8   SEP #$20
01:A63C   8   8   BPL $01:A647      ; N clear keeps moving, including equality.
01:A63E   8   8   LDA $0E
01:A640   8   8   BNE $01:A647      ; N set still moves if any display bits survived the wrapper clear.
01:A642   8   8   LDA #$0A
01:A644   8   8   STA $01           ; Otherwise request retirement without integrating. The caller still performs its display tail.
01:A646   8   8   RTS
```

### 01:A647

Falling integration and partial speed limit.

```asm
; Source    M   X   Instruction       Interpretation
01:A647   8   8   JSL $00D919       ; Integrate the full new velocity first.
01:A64B   8   8   LDA #$F8
01:A64D   8   8   CMP $1D
01:A64F   8   8   BMI $01:A653      ; Skip the write if the byte subtraction $F8 minus +$1D has its sign set.
01:A651   8   8   STA $1D           ; Only the high byte is limited. The low fraction is retained.
01:A653   8   8   RTS
```

### 01:A654

Normalize modes four and six.

```asm
; Source    M   X   Instruction       Interpretation
01:A654   8   8   LDA #$08
01:A656   8   8   STA $01           ; Set mode eight and fall through in the same invocation.
```

### 01:A658

End sequence dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:A658   8   8   LDA $30
01:A65A   8   8   EOR #$01
01:A65C   8   8   STA $30           ; Toggle bit zero before the subroutine. Its first case clears the byte again.
01:A65E   8   8   LDX $37
01:A660   8   8   JSR ($A667,X)     ; Even +$37 selects the start or wait routine.
01:A663   8   8   JML $00D859       ; Return through the same visibility service.
```

### 01:A66B

Start the end sequence once.

```asm
; Source    M   X   Instruction       Interpretation
01:A66B   8   8   LDA #$02
01:A66D   8   8   STA $37           ; Select wait for later visits.
01:A66F   8   8   STZ $30
01:A671   8   8   LDA #$3E
01:A673   8   8   JSL $00851E       ; Issue one command. Status is restored at $008564 before PLY, PLX and RTL.
01:A677   8   8   REP #$20
01:A679  16   8   LDA #$B9F5
01:A67C  16   8   STA $20           ; Switch to the second descriptor.
01:A67E  16   8   SEP #$20
01:A680   8   8   LDA #$03
01:A682   8   8   JSL $08C690       ; Install selector three. Its first marked record is reached after 16 advances.
01:A686   8   8   RTS
```

### 01:A687

Observe the previous end marker.

```asm
; Source    M   X   Instruction       Interpretation
01:A687   8   8   LDA $0F
01:A689   8   8   BPL $01:A691      ; The seventeenth ordinary wait visit sees the sign already set.
01:A68B   8   8   LDA #$0A
01:A68D   8   8   STA $01
01:A68F   8   8   STA $30           ; Write $0A both to mode and to the toggled byte.
01:A691   8   8   JSL $08C673       ; Advance even on this terminal visit. Release occurs on the following dispatch.
01:A695   8   8   RTS
```

### 01:A696

Release one member.

```asm
; Source    M   X   Instruction       Interpretation
01:A696   8   8   LDA $0B
01:A698   8   8   BNE $01:A69D      ; Skip the primary counter for children.
01:A69A   8   8   DEC $0A0D         ; Only parameter zero undoes the player launch increment.
01:A69D   8   8   DEC $0A55         ; Every member decrements the separate initialization count.
01:A6A0   8   8   JML $00DB67       ; Tail call the slot clear routine, bypassing display.
```

### 00:DB02

First-free weapon allocator shown from the split call.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8  16   REP #$30          ; Force both widths to word, also when entered from the player with byte indexes.
00:DB04  16  16   LDX #$10D8
00:DB07  16  16   LDA $0000,X       ; Read status and mode as one word. Both must be clear.
00:DB0A  16  16   BEQ $00:DAFF      ; A free slot branches to the shared success return.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; Scan nine slots with stride $40.
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Failure returns A8 equal to one, Z clear and X16.
00:DB1B   8  16   RTL
```

### 00:DAFF

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and narrows A, leaving X16 pointing to the slot.
00:DB01   8  16   RTL
```

### 00:DB67

Release for reuse.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear status and mode together.
00:DB6B  16   8   STZ $02           ; Reset the two substate bytes.
00:DB6D  16   8   STZ $0E           ; Clear display and marker. Coordinate fractions remain untouched.
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Return A8 X8 to the bridge.
00:DB73   8   8   RTL
```

### 01:892B

Primary launch coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:892B   8   8   LDX $3C
01:892D   8   8   LDA $B5F6,X       ; Cached even pose offset selects a byte pair in bank $06.
01:8930   8   8   STA $0000
01:8933   8   8   STZ $0001
01:8936   8   8   STZ $0003
01:8939   8   8   LDA $B5F7,X
01:893C   8   8   STA $0002
01:893F   8   8   BPL $01:8944
01:8941   8   8   DEC $0003         ; Sign extend the vertical offset.
01:8944   8   8   REP #$20
01:8946  16   8   LDA $0000
01:8949  16   8   BIT $10           ; Word BIT takes V from attribute byte +$11 bit six.
01:894B  16   8   BVS $01:8951
01:894D  16   8   EOR #$FFFF
01:8950  16   8   INC A
01:8951  16   8   CLC
01:8952  16   8   ADC $09DD
01:8955  16   8   STA $05           ; Add the facing-adjusted offset to player X.
01:8957  16   8   LDA $09E0
01:895A  16   8   CLC
01:895B  16   8   ADC $0002
01:895E  16   8   STA $08           ; Write player Y plus the signed adjustment.
01:8960  16   8   SEP #$20          ; A returns to byte. X stays byte throughout.
01:8962   8   8   RTL
```

### 08:C673

Advance the current control record.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13
08:C679   8   8   BNE $08:C6D8      ; Unexpired duration takes the common restore path.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Visit the next three-byte record.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; An unmarked old record enters the shared store with A16 X8. The setter reaches that store with A16 X16.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; A marked record instead resolves a relative displacement.
08:C68E  16   8   BRA $08:C6C1
```

### 08:C690

Control setter and shared restore, showing widths along the setter route.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Three-byte directory stride. Family $87 selects $2FA195.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Fetch bank separately.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Offset word indexed by twice the selector, relative to the family base.
08:C6BF  16  16   ADC $14
08:C6C1  16  16   STA $14
08:C6C3  16  16   SEP #$30          ; Both routes now use byte widths.
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Publish dwell count.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Publish the byte whose sign the shot tests.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore saved P after restoring DBR. Shot calls return A8 X8.
```

### 08:C6DA

Control return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Both the advance and setter return at the original widths.
```

### 00:D919

Update both rates.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Mask the vertical decrement to a byte.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store previous upward rate minus the decrement.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Subtract the horizontal decrement, zero for all five entries.
00:D938  16   8   BRA $00:D9B0      ; Carry the saved status into the shared integrator.
```

### 00:D9B0

Integrate in subpixels.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add horizontal rate to the fraction and low position byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Include sign and carry in the high byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; Subtract upward rate from the low Y pair.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Apply signed borrow to the high Y byte.
00:D9E1   8   8   PLP               ; Restore widths saved at $00D919.
```

### 00:D9E2

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; A8 X8 on both calls from this controller.
```

### 00:D859

Visibility rejection.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Ordinary relative X in [-32,288) passes.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Ordinary relative Y in [-16,240) passes.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Set display byte to zero without freeing the record.
00:D87D   8   8   RTL
```

### 00:D87E

Visibility success.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81. The next ordinary wrapper clears only its high bit.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; This controller initialized +$12 to zero.
```

### 00:D8B0

Queue zero return.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Queue capacity 32. The visibility mark was set before this limit.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Append the slot address.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9
00:D8C4   8   8   RTL               ; Both outcomes return with A8 X8.
```

### 08:BBD0

Early exit of the player charge gate.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD0   8   8   RTS               ; A nonzero +$7D reaches this RTS.
```

### 08:BBD7

Charge veto.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD7   8   8   LDA $7D
08:BBD9   8   8   BNE $08:BBD0      ; The player reads the same byte as the shot initialization count. A nonzero value skips the charge dispatch.
```

### 08:DB11

Shared contact path writing mode eight.

```asm
; Source    M   X   Instruction       Interpretation
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; X is a word shot address. This writer requests mode eight directly.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; ID $14 would take this increment.
08:DB26   8  16   BRA $08:DB34
```

### 08:DB2F

Shared contact path writing mode six.

```asm
; Source    M   X   Instruction       Interpretation
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; This request would enter the alias at $01A654.
```

### 08:DB80

Shared contact path writing mode four.

```asm
; Source    M   X   Instruction       Interpretation
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; This writer also clears the flight substate.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; Neither exclusion names ID $14.
```

## Sources

- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Tests/X2WeaponLaunchTests.cs`

## Open questions

- Static controller review. The assignment has no stage-event type. Its ID is specific to the weapon table. No live timing, contact rates, visual identity, or host parity is inferred. Only a sample of player launch callers is shown.
- The common contact writers show how modes $04, $06 and $08 can be requested. Which encounters select each writer for this ID is unresolved. Flight estimates exclude contacts, forced cleanup and skipped visits. They describe displacement relative to each slot and assume ordinary binary arithmetic. The spawn path copies integer coordinates only.
- The data-bank assumption for absolute table reads is $06, established at $008036 and consistent with the helper returns. The relative resource list uses $05 instead. No resource contents were analyzed. The two counters can have other users, so the local increments and decrements do not establish exclusive ownership.
