# X1 — Airport collapse controller and Gun Volt link

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Enemy $41 has two shootable ends and a central Gun Volt controller. Among 13 stage streams, the only placements are in stage $05. Index 39 at $85:92CF is $00 (1416,608), index 44 at $85:92F5 is $80 (1664,632), and index 46 at $85:9305 is $01 (1912,608). The $80 parent requests enemy $29/$80 at (1664,626). On observing the child loss condition it starts two independent tracks. Taking that invocation as update zero, the first effect request occurs at zero, seven pairs follow at 6 through 42 in steps of six and endpoint requests run at 48. The center map change occurs at 7, then eight pairs at 13 through 55 in steps of six. The last pair retires the controller. The two endpoints can be triggered separately by weapon contact. Their shared effect helper overwrites the side argument with the caller's X before choosing the effect position.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller direct page | +$01 | 1 | Initialization state. The two endpoints set it to two. The linked parent increments it from zero to one before allocation. | `87:B546`, `87:B54C`, `87:B5A2`, `87:B5A6` |
| Controller direct page | +$02 | 1 | Effect-track byte offset. Zero waits, two starts the center attempt, four runs the timed steps. | `87:B5C6`, `87:B5DE`, `87:B5FC`, `87:B7E5` |
| Controller direct page | +$03 | 1 | Map-track byte offset. Zero waits, two counts down to the center, four counts between pairs. | `87:B5CB`, `87:B605`, `87:B7E7` |
| Controller direct page | +$05 | 2 | Integer X in pixels. Used as the child X and saved temporarily at $0000 during effect requests. | `87:B694`, `87:B6DA`, `87:B745`, `87:B7C4` |
| Controller direct page | +$08 | 2 | Integer Y in pixels. The linked child starts six pixels above this point. | `87:B68C`, `87:B691`, `87:B7C9` |
| Controller direct page | +$0B | 1 | Sign bit selects the linked parent. Clear-sign values zero and one index the end flags and the first two map programs. No local range check covers other subtypes. | `87:B542`, `87:B56A`, `87:B57C`, `87:B58E` |
| Controller direct page | +$10 | 1 | Map countdown. Starts at eight, decrements immediately on activation and reloads six for the eight pairs. | `87:B5FF`, `87:B609`, `87:B62A`, `87:B630`, `87:B7EB` |
| Controller direct page | +$20 | 2 | Near pointer $D1D0 in DB $86. The first four bytes give a centered weapon target with 8 and 48 pixel half-extents. | `87:B55D`, `87:B571` |
| Controller direct page | +$27 | 1 | Endpoint HP starts at two. The controller branches on the shared result without testing remaining HP again. Response row three gives one damage in column zero. | `87:B54E`, `87:B571`, `87:B575` |
| Controller direct page | +$33 | 2 | Regular child slot pointer. The camera gate tests both bytes. Loss detection checks the child HP marker and ID, then clears this link. | `87:B5B0`, `87:B5B2`, `87:B688`, `87:B7D1`, `87:B7ED`, `87:B7EF`, `87:B7F6` |
| Controller direct page | +$35 | 1 | Map step, zero through seven. Scaling in A16 followed by TAX into X8 discards the adjacent effect timer. | `87:B60B`, `87:B634`, `87:B637`, `87:B644`, `87:B668` |
| Controller direct page | +$36 | 1 | Effect interval in controller updates, reloaded with six before each outward step. | `87:B5E4`, `87:B5E9`, `87:B5EF` |
| Controller direct page | +$37 | 1 | Effect step. Zero through six are pairs, seven handles the endpoint flags independently of the map step. | `87:B5E0`, `87:B5F4`, `87:B6EA`, `87:B75E`, `87:B76A` |
| Controller direct page | +$38 | 2 | Alternation word for the positional request. Both bytes begin at zero and only the low byte toggles after each pair. | `87:B5A8`, `87:B5AA`, `87:B737`, `87:B757` |
| Linked regular enemy | +$0A | 2 | ID $29 and subtype $80, stored as two bytes in an allocated regular slot. The parent later checks the ID only. | `87:B680`, `87:B685`, `87:B7DC` |
| Linked regular enemy | +$27 | 1 | Full HP marker. The parent tests equality with $80, not simply zero HP or a set high bit. | `87:B7D5`, `87:B7D8` |
| Shared WRAM | $1F3F | 2 | Independent one-byte completion flags for left and right. Either the relevant endpoint or final effect step can claim them. The paired map loop always writes both sides. | `87:B56C`, `87:B59B`, `87:B6F0`, `87:B6F5`, `87:B6FD`, `87:B702` |
| Absolute scratch | $0000 | 2 | Side argument initially, then saved caller X. The first use selects attributes, while the second selects the coordinate base using the overwritten value. | `87:B69F`, `87:B6A2`, `87:B6BA`, `87:B7C6`, `87:B6CC`, `87:B7B9` |
| Absolute scratch | $002C | 4 | Two little-endian anchor words X and Y for the stage map service. Every program used here begins at Y=560. | `87:B583`, `87:B589`, `87:B612`, `87:B618`, `87:B63B`, `87:B641`, `87:B654`, `87:B65A` |
| ROM in DB $86 | $D1D4 | 17 | Eight left program bytes 4,3,4,3,4,3,2,0 then the center program 3 and eight right bytes 4,3,4,3,4,5,6,1. Word loads use only the low byte in the service. | `87:B61D`, `87:B646`, `87:B65F`, `84:8012` |
| ROM in DB $86 | $D1E5 | 32 | Eight left X words then eight right X words from $D1F5, stride two. The two inner anchors start at 1616 and 1680. Each advances outward by 32 through index six. The last anchors are 1408 and 1904. The center and paired runs together address 32 contiguous 16-pixel columns. | `87:B638`, `87:B651`, `87:B765`, `87:B771`, `87:B579`, `87:B580` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F975` | `0C FB` | `80` | `80:FB0C` | `80:D55A` | The two-byte slot at $80:F8F3 + 2 * $41 selects the local bridge. |
| `80:FB0D` | `42 B5 87` | encoded | `87:B542` | `80:FB0C` | Three-byte long operand for the common type 3 controller. |
| `87:B5D0` | `FE B5` | `87` | `87:B5FE` | `87:B5C8` | Offset 0 in a three-word program-bank table selects idle effects return. |
| `87:B5D2` | `DC B5` | `87` | `87:B5DC` | `87:B5C8` | Offset 2 in a three-word program-bank table selects center effect setup. |
| `87:B5D4` | `E9 B5` | `87` | `87:B5E9` | `87:B5C8` | Offset 4 in a three-word program-bank table selects outward effect countdown. |
| `87:B5D6` | `74 B6` | `87` | `87:B674` | `87:B5CD` | Offset 0 in a three-word program-bank table selects idle map return. |
| `87:B5D8` | `FF B5` | `87` | `87:B5FF` | `87:B5CD` | Offset 2 in a three-word program-bank table selects center map delay. |
| `87:B5DA` | `2A B6` | `87` | `87:B62A` | `87:B5CD` | Offset 4 in a three-word program-bank table selects paired map countdown. |
| `87:B572` | `43 9B 84` | encoded | `84:9B43` | `87:B571` | Shared endpoint weapon overlap and response pass. |
| `87:B591` | `11 80 84` | encoded | `84:8011` | `87:B590` | Apply the independent endpoint map change. |
| `87:B597` | `9F B6` | `87` | `87:B69F` | `87:B596` | Endpoint effect with the subtype in A. |
| `87:B5AD` | `75 B6` | `87` | `87:B675` | `87:B5AC` | Attempt the linked enemy once. |
| `87:B5BD` | `F4 B7` | `87` | `87:B7F4` | `87:B5BC` | Clear the referenced child outside the camera margin. |
| `87:B5C4` | `CF B7` | `87` | `87:B7CF` | `87:B5C3` | Check the stored child before either state dispatch. |
| `87:B5E7` | `7F B7` | `87` | `87:B77F` | `87:B5E6` | Center effect attempt on setup. |
| `87:B5F2` | `EA B6` | `87` | `87:B6EA` | `87:B5F1` | Effect index dispatch. |
| `87:B621` | `11 80 84` | encoded | `84:8011` | `87:B620` | Apply center program three. |
| `87:B627` | `11 A3 84` | encoded | `84:A311` | `87:B626` | Horizontal shake setup and long return. |
| `87:B64A` | `11 80 84` | encoded | `84:8011` | `87:B649` | Apply left program while M16. |
| `87:B663` | `11 80 84` | encoded | `84:8011` | `87:B662` | Apply right program while M16. |
| `87:B676` | `21 83 82` | encoded | `82:8321` | `87:B675` | Regular enemy allocation, X16 returned. |
| `87:B6A6` | `D3 82 82` | encoded | `82:82D3` | `87:B6A5` | Small-effect slot allocation, X16 returned. |
| `87:B6C7` | `C4 B7` | `87` | `87:B7C4` | `87:B6C6` | The helper overwrites scratch containing the side. |
| `87:B72D` | `5A B7` | `87` | `87:B75A` | `87:B72C` | Choose a pair coordinate and restore Y. |
| `87:B7AD` | `B2 B7` | `87` | `87:B7B2` | `87:B7AC` | Positional request and origin restoration. |
| `84:B91F` | `5F BC` | `84` | `84:BC5F` | `84:802C` | Stage $05 program 0. The high byte is read at $84:8031. One vertical run of six entries. |
| `84:B921` | `74 BC` | `84` | `84:BC74` | `84:802C` | Stage $05 program 1. The high byte is read at $84:8031. One vertical run of six entries. |
| `84:B923` | `89 BC` | `84` | `84:BC89` | `84:802C` | Stage $05 program 2. The high byte is read at $84:8031. Two six-entry vertical runs offset by 16 pixels in X. |
| `84:B925` | `B1 BC` | `84` | `84:BCB1` | `84:802C` | Stage $05 program 3. The high byte is read at $84:8031. Two six-entry vertical runs offset by 16 pixels in X. |
| `84:B927` | `D9 BC` | `84` | `84:BCD9` | `84:802C` | Stage $05 program 4. The high byte is read at $84:8031. Two six-entry vertical runs offset by 16 pixels in X. |
| `84:B929` | `F5 BC` | `84` | `84:BCF5` | `84:802C` | Stage $05 program 5. The high byte is read at $84:8031. Two six-entry vertical runs offset by 16 pixels in X. |
| `84:B92B` | `11 BD` | `84` | `84:BD11` | `84:802C` | Stage $05 program 6. The high byte is read at $84:8031. Two six-entry vertical runs offset by 16 pixels in X. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

Slot dispatch has byte-wide indices. Select an enemy by its ID byte.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Select byte-wide A for the ordinary enemy pass.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the previous visibility byte.
80:D556   8   8   LDA $0A           ; Read the ID before inspecting a subtype.
80:D558   8   8   ASL A             ; Scale by two for the word table.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $41 indexes offset $82 from $80:F8F3.
```

### 80:FB0C

Bridge from the ordinary enemy table to the stage controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB0C   8   8   JSL $87B542       ; Long call with the slot in D and byte-width registers.
80:FB10   8   8   RTS               ; Near return to the slot loop. Some paths restore byte widths only in that loop.
```

### 87:B542

Split by subtype sign. Initialize the two clear-sign endpoint receivers.

```asm
; Source    M   X   Instruction       Interpretation
87:B542   8   8   LDA $0B
87:B544   8   8   BMI $87:B5A2      ; A set bit 7 selects the linked controller. Only $80 is placed with this bit.
87:B546   8   8   LDX $01
87:B548   8   8   BNE $87:B560      ; Any initialized endpoint goes directly to its camera gate.
87:B54A   8   8   LDA #$02
87:B54C   8   8   STA $01           ; Store state two.
87:B54E   8   8   STA $27           ; Use the same literal for starting HP.
87:B550   8   8   STA $0E           ; Keep a nonzero low visibility bit for weapon contacts.
87:B552   8   8   LDA #$03
87:B554   8   8   STA $28           ; Select response row three.
87:B556   8   8   STZ $30           ; Clear the contact-disable byte.
87:B558   8   8   REP #$20
87:B55A  16   8   LDA #$D1D0
87:B55D  16   8   STA $20           ; Set bounds pointer $D1D0 in DB $86. Center offsets are zero with half-extents 8 and 48.
87:B55F  16   8   RTL               ; Initialization returns with M16. A later no-hit branch reaches this same RTL with M8.
```

### 87:B560

Endpoint eligibility starts with the camera test.

```asm
; Source    M   X   Instruction       Interpretation
87:B560   8   8   JSL $82806E       ; Use the standard 64-pixel camera margin around the 256 by 224 viewport.
87:B564   8   8   BCC $87:B56A      ; Carry clear retains the marker for its weapon test.
87:B566   8   8   JML $828387       ; Outside the margin clear the placement byte and slot through the rearm helper.
```

### 87:B56A

A nonzero weapon result commits an end. There is no second HP comparison.

```asm
; Source    M   X   Instruction       Interpretation
87:B56A   8   8   LDX $0B           ; Use the full clear-sign subtype as the index. Only zero and one were found.
87:B56C   8   8   LDA $1F3F,X       ; Read $1F3F for the left end or $1F40 for the right.
87:B56F   8   8   BNE $87:B59E      ; An already completed end retires locally without another map request.
87:B571   8   8   JSL $849B43       ; The common weapon helper returns byte registers and Z from the ordinary contact result.
87:B575   8   8   BEQ $87:B55F      ; A zero result returns without committing this end.
87:B577   8   8   REP #$20
87:B579  16   8   LDA $D1F3         ; Start with the leftmost map anchor word at $86:D1F3.
87:B57C  16   8   LDX $0B
87:B57E  16   8   BEQ $87:B583      ; Zero keeps the left anchor.
87:B580  16   8   LDA $D203         ; The right anchor is the last word of the other table.
87:B583  16   8   STA $002C         ; Publish map X at absolute $002C.
87:B586  16   8   LDA #$0230
87:B589  16   8   STA $002E         ; Publish map Y=560.
87:B58C  16   8   SEP #$20
87:B58E   8   8   LDA $0B
87:B590   8   8   JSL $848011       ; Use subtype zero or one directly as the stage map program.
87:B594   8   8   LDA $0B
87:B596   8   8   JSR $B69F         ; Try an endpoint effect only after the map service returns.
87:B599   8   8   LDX $0B
87:B59B   8   8   INC $1F3F,X       ; Increment the side flag even if no effect slot was available.
87:B59E   8   8   JML $828398       ; Clear local state without rearming the placement.
```

### 87:B5A2

Initialize the controller at the middle placement exactly once.

```asm
; Source    M   X   Instruction       Interpretation
87:B5A2   8   8   LDX $01
87:B5A4   8   8   BNE $87:B5B0      ; Nonzero +$01 skips the spawn attempt.
87:B5A6   8   8   INC $01           ; Set the initialized flag before allocating the linked child.
87:B5A8   8   8   STZ $38           ; Clear the alternating side byte.
87:B5AA   8   8   STZ $39           ; Clear the adjacent byte for the later word comparison.
87:B5AC   8   8   JSR $B675         ; Request one child and return even if allocation failed.
87:B5AF   8   8   RTL
```

### 87:B5B0

Only a nonzero link enables the parent's camera gate.

```asm
; Source    M   X   Instruction       Interpretation
87:B5B0   8   8   LDA $33
87:B5B2   8   8   ORA $34           ; Test both bytes of the child slot address.
87:B5B4   8   8   BEQ $87:B5C3      ; A null link bypasses camera retirement, including during the collapse.
87:B5B6   8   8   JSL $82806E       ; Check the parent position before validating the linked ID.
87:B5BA   8   8   BCC $87:B5C3      ; Carry clear allows normal processing.
87:B5BC   8   8   JSR $B7F4         ; Outside the margin, clear the linked slot first.
87:B5BF   8   8   JML $828387       ; Release and rearm this placement.
```

### 87:B5C3

Check for child loss before running the two tracks in fixed order.

```asm
; Source    M   X   Instruction       Interpretation
87:B5C3   8   8   JSR $B7CF         ; Both phase offsets can change immediately in this call.
87:B5C6   8   8   LDX $02           ; Read the effects offset as an unscaled byte.
87:B5C8   8   8   JSR ($B5D0,X)     ; Call the effect track through three local words.
87:B5CB   8   8   LDX $03           ; Then read the independent map offset.
87:B5CD   8   8   JMP ($B5D6,X)     ; Tail jump through the other three words. These handlers return long.
```

### 87:B5DC

Effect setup runs on the same update that sees the child disappear.

```asm
; Source    M   X   Instruction       Interpretation
87:B5DC   8   8   LDA #$04
87:B5DE   8   8   STA $02           ; Advance effect track to offset four.
87:B5E0   8   8   STZ $37           ; Clear the outward step.
87:B5E2   8   8   LDA #$06
87:B5E4   8   8   STA $36           ; Set a six-update countdown.
87:B5E6   8   8   JMP $B77F         ; Tail jump to one center effect attempt. Its RTS resumes the map dispatch.
```

### 87:B5E9

Process the eight outward effect steps.

```asm
; Source    M   X   Instruction       Interpretation
87:B5E9   8   8   DEC $36
87:B5EB   8   8   BNE $87:B5FE      ; Stay idle for the remainder of each six-update interval.
87:B5ED   8   8   LDA #$06
87:B5EF   8   8   STA $36           ; Reload before allocation.
87:B5F1   8   8   JSR $B6EA         ; Steps zero through six request pairs. Seven handles any uncleared endpoints.
87:B5F4   8   8   INC $37           ; Advance regardless of successful allocation.
87:B5F6   8   8   LDA $37
87:B5F8   8   8   CMP #$08
87:B5FA   8   8   BNE $87:B5FE      ; Continue until the incremented index reaches eight.
87:B5FC   8   8   STZ $02           ; Disable only the effect track.
87:B5FE   8   8   RTS               ; Offset zero also points to this RTS.
```

### 87:B5FF

Wait eight calls including the trigger update, then apply the center map change.

```asm
; Source    M   X   Instruction       Interpretation
87:B5FF   8   8   DEC $10           ; The first decrement follows the center effect attempt on update zero.
87:B601   8   8   BNE $87:B674      ; While pending return through the shared RTL.
87:B603   8   8   LDA #$04
87:B605   8   8   STA $03           ; Advance the map track to offset four.
87:B607   8   8   LDA #$06
87:B609   8   8   STA $10           ; Reload a six-update interval.
87:B60B   8   8   STZ $35           ; Start the map index at zero.
87:B60D   8   8   REP #$20
87:B60F  16   8   LDA #$0670
87:B612  16   8   STA $002C         ; Set center X=$0670, sixteen pixels left of the middle placement.
87:B615  16   8   LDA #$0230
87:B618  16   8   STA $002E         ; Use Y=$0230 on every map change.
87:B61B  16   8   SEP #$20
87:B61D   8   8   LDA $D1DC         ; Read center program $03 from DB $86.
87:B620   8   8   JSL $848011       ; Apply the center program before starting camera movement.
87:B624   8   8   LDA #$14
87:B626   8   8   JML $84A311       ; Tail-transfer to the horizontal shake service with A=$14.
```

### 87:B62A

Apply paired map changes from the center outward, left first.

```asm
; Source    M   X   Instruction       Interpretation
87:B62A   8   8   DEC $10
87:B62C   8   8   BNE $87:B674      ; Update only when the map timer expires.
87:B62E   8   8   LDA #$06
87:B630   8   8   STA $10           ; Reload six even for the terminal pair.
87:B632   8   8   REP #$20
87:B634  16   8   LDA $35           ; The word includes +$36. After doubling, X8 keeps only twice the low index.
87:B636  16   8   ASL A
87:B637  16   8   TAX
87:B638  16   8   LDA $D1E5,X       ; Read the left X coordinate from eight little-endian words.
87:B63B  16   8   STA $002C         ; Set the left anchor X.
87:B63E  16   8   LDA #$0230
87:B641  16   8   STA $002E         ; Reset Y to 560.
87:B644  16   8   LDX $35           ; Read the undoubled index as one byte.
87:B646  16   8   LDA $D1D4,X       ; The word read spans two selectors. The service uses only the low byte.
87:B649  16   8   JSL $848011       ; The program loader restores M16/X8, needed for the second side.
87:B64D  16   8   LDA $35
87:B64F  16   8   ASL A
87:B650  16   8   TAX               ; Again retain only twice +$35.
87:B651  16   8   LDA $D1F5,X       ; Read the paired right X coordinate.
87:B654  16   8   STA $002C         ; Set the right anchor X.
87:B657  16   8   LDA #$0230
87:B65A  16   8   STA $002E         ; Reset Y for the right program.
87:B65D  16   8   LDX $35
87:B65F  16   8   LDA $D1DD,X       ; Read the right program byte with the same overlapping word access.
87:B662  16   8   JSL $848011       ; Apply the right program without consulting either endpoint flag.
87:B666  16   8   SEP #$20
87:B668   8   8   INC $35           ; Increment once after both calls.
87:B66A   8   8   LDA $35
87:B66C   8   8   CMP #$08
87:B66E   8   8   BNE $87:B674      ; Return unless all eight pairs have completed.
87:B670   8   8   JML $828398       ; Retire locally after pair seven.
```

### 87:B674

Idle map state and early exits share a long return.

```asm
; Source    M   X   Instruction       Interpretation
87:B674   8   8   RTL               ; Map offset zero is a no-op. It still terminates this controller update.
```

### 87:B675

Attempt one regular child in the 15-slot pool.

```asm
; Source    M   X   Instruction       Interpretation
87:B675   8   8   JSL $828321       ; Scan $0E68 through $1227 at stride $40. Both outcomes return with M8 and X16.
```

### 87:B679

Set up a linked guard with a 16-bit slot index.

```asm
; Source    M   X   Instruction       Interpretation
87:B679   8  16   BNE $87:B69C      ; No slot skips all writes including the link store.
87:B67B   8  16   INC $0000,X       ; Activate the allocated child.
87:B67E   8  16   LDA #$29
87:B680   8  16   STA $000A,X       ; Assign ID $29, mapped by XSharp to GunVolt.
87:B683   8  16   LDA #$80
87:B685   8  16   STA $000B,X       ; Set child subtype $80 regardless of the parent's other bits.
87:B688   8  16   STX $33           ; Save X16 as a near WRAM pointer at parent +$33.
87:B68A   8  16   REP #$21          ; Clear carry for the signed Y offset.
87:B68C  16  16   LDA $08
87:B68E  16  16   ADC #$FFFA
87:B691  16  16   STA $0008,X       ; Set child Y to parent Y minus six.
87:B694  16  16   LDA $05
87:B696  16  16   STA $0005,X       ; Copy the parent X integer word.
87:B699  16  16   STZ $000C,X       ; Clear child +$0C as a word. This path stores the link on the parent only.
87:B69C  16  16   SEP #$30          ; Restore byte registers. The allocation failure enters with M8 and X16. Success enters with M16 and X16.
87:B69E   8   8   RTS
```

### 87:B69F

Request a small record for one endpoint.

```asm
; Source    M   X   Instruction       Interpretation
87:B69F   8   8   STA $0000         ; Write the requested side into the low scratch byte.
87:B6A2   8   8   STZ $0001         ; Zero the high scratch byte.
87:B6A5   8   8   JSL $8282D3       ; Request a small effect. Both results return M8/X16.
```

### 87:B6A9

On success use the full 16-bit slot index. The second side test reads the saved origin.

```asm
; Source    M   X   Instruction       Interpretation
87:B6A9   8  16   BNE $87:B6E7      ; On failure skip effect creation without undoing the event.
87:B6AB   8  16   INC $0000,X       ; Activate the allocated record.
87:B6AE   8  16   LDA #$10
87:B6B0   8  16   STA $000A,X       ; Use effect class $10.
87:B6B3   8  16   LDA #$13
87:B6B5   8  16   STA $000B,X       ; Select variant $13.
87:B6B8   8  16   LDA #$30
87:B6BA   8  16   LDY $0000         ; Y16 reads the original side argument here.
87:B6BD   8  16   BEQ $87:B6C1      ; Zero selects attributes $30.
87:B6BF   8  16   LDA #$70
87:B6C1   8  16   STA $0011,X       ; Nonzero selected $70. This bit difference survives the scratch reuse.
87:B6C4   8  16   REP #$21          ; Widen A and clear carry for the later +8.
87:B6C6  16  16   JSR $B7C4         ; Save the caller's X and Y into $0000 and $0002, overwriting the side word.
87:B6C9  16  16   LDA $D1F3
87:B6CC  16  16   LDY $0000         ; Y16 now reads the caller's integer X.
87:B6CF  16  16   BEQ $87:B6D4      ; Only an origin at X=0 retains the left base. All three placed origins are nonzero.
87:B6D1  16  16   LDA $D203         ; Load right base $0770.
87:B6D4  16  16   ADC #$0008        ; Add eight to the base. Carry stayed clear across the save, loads and branches.
87:B6D7  16  16   STA $0005,X       ; Write effect X=$0778 for these callers.
87:B6DA  16  16   STA $05           ; Temporarily mirror the effect coordinate on the caller.
87:B6DC  16  16   LDA #$025C
87:B6DF  16  16   STA $0008,X       ; Write effect Y=$025C.
87:B6E2  16  16   STA $08           ; Temporarily change the caller Y too.
87:B6E4  16  16   JSR $B7B2         ; Submit the positional request and restore the origin.
87:B6E7  16  16   SEP #$30          ; Restore byte registers. The allocation failure enters with M8 and X16. Success enters with M16 and X16.
87:B6E9   8   8   RTS               ; The step-seven path can also branch directly to this RTS.
```

### 87:B6EA

Final effect step claims the endpoints still available.

```asm
; Source    M   X   Instruction       Interpretation
87:B6EA   8   8   LDA $37
87:B6EC   8   8   CMP #$07
87:B6EE   8   8   BNE $87:B70A      ; Earlier indices use the regular pair loop.
87:B6F0   8   8   LDA $1F3F
87:B6F3   8   8   BNE $87:B6FD      ; A nonzero left flag suppresses this request.
87:B6F5   8   8   INC $1F3F         ; Claim the left end before requesting its effect.
87:B6F8   8   8   LDA #$00
87:B6FA   8   8   JSR $B69F         ; Pass side zero to the endpoint helper.
87:B6FD   8   8   LDA $1F40
87:B700   8   8   BNE $87:B6E9      ; A nonzero right flag returns through the nearby RTS.
87:B702   8   8   INC $1F40         ; Claim the right end independently.
87:B705   8   8   LDA #$01
87:B707   8   8   JMP $B69F         ; Tail jump with side one. The original caller counts this step regardless of allocation.
```

### 87:B70A

For the first seven steps attempt two ordinary effects in right-to-left order.

```asm
; Source    M   X   Instruction       Interpretation
87:B70A   8   8   REP #$10
87:B70C   8  16   LDY #$0001        ; Y16 counts down from one to zero.
87:B70F   8  16   JSL $8282D3       ; Allocate a $20-byte effect record in $1928 through $1D07.
87:B713   8  16   BNE $87:B751      ; A failed request ends the remaining attempts for this step.
87:B715   8  16   INC $0000,X       ; Mark the slot active.
87:B718   8  16   LDA #$10
87:B71A   8  16   STA $000A,X       ; Write effect class $10.
87:B71D   8  16   LDA #$12
87:B71F   8  16   STA $000B,X       ; Select variant $12.
87:B722   8  16   LDA #$30
87:B724   8  16   STA $0011,X       ; Assign attributes $30.
87:B727   8  16   REP #$20
87:B729  16  16   JSR $B7C4         ; Preserve the controller origin in two scratch words.
87:B72C  16  16   JSR $B75A         ; Set both effect and temporary caller X to the selected table value plus 16.
87:B72F  16  16   LDA #$0260
87:B732  16  16   STA $0008,X       ; Place the effect at Y=$0260.
87:B735  16  16   STA $08           ; Temporarily publish this Y on the caller.
87:B737  16  16   CPY $38           ; Compare the entire Y register against +$38 and the cleared +$39.
87:B739  16  16   BNE $87:B742      ; Only the alternating side submits the positional request.
87:B73B  16  16   LDA #$001B
87:B73E  16  16   JSL $8088A2       ; The helper saves and restores the M16/X16 caller context.
87:B742  16  16   LDA $0000
87:B745  16  16   STA $05           ; Restore parent X.
87:B747  16  16   LDA $0002
87:B74A  16  16   STA $08           ; Restore parent Y.
87:B74C  16  16   SEP #$20
87:B74E   8  16   DEY
87:B74F   8  16   BPL $87:B70F      ; Repeat for the left side, stopping after the 16-bit decrement to $FFFF.
87:B751   8  16   SEP #$10          ; Return index registers to byte mode even when allocation failed.
87:B753   8   8   LDA $38
87:B755   8   8   EOR #$01
87:B757   8   8   STA $38           ; Toggle the side for the next step, including failed pairs.
87:B759   8   8   RTS
```

### 87:B75A

Resolve a regular effect's horizontal position on the left.

```asm
; Source    M   X   Instruction       Interpretation
87:B75A  16  16   PHY               ; Save the side counter for the caller.
87:B75B  16  16   TYA
87:B75C  16  16   BNE $87:B76A      ; Index one takes the right branch.
87:B75E  16  16   LDA $37
87:B760  16  16   AND #$00FF        ; Keep the effect step only, excluding adjacent +$38.
87:B763  16  16   ASL A             ; Double the index for word coordinates.
87:B764  16  16   TAY
87:B765  16  16   LDA $D1E5,Y       ; Read the left coordinate.
87:B768  16  16   BRA $87:B774      ; Both sides share the center adjustment.
```

### 87:B76A

Resolve the right coordinate and join the common adjustment.

```asm
; Source    M   X   Instruction       Interpretation
87:B76A  16  16   LDA $37
87:B76C  16  16   AND #$00FF        ; Discard the adjacent alternation byte.
87:B76F  16  16   ASL A             ; Use a two-byte stride.
87:B770  16  16   TAY
87:B771  16  16   LDA $D1F5,Y       ; Read the right coordinate for this step.
87:B774  16  16   CLC
87:B775  16  16   ADC #$0010        ; Move 16 pixels from the map anchor to the center of a two-column region.
87:B778  16  16   STA $0005,X       ; Set the effect integer X.
87:B77B  16  16   STA $05           ; Use the same temporary X for the controller.
87:B77D  16  16   PLY               ; Restore the side counter.
87:B77E  16  16   RTS
```

### 87:B77F

Request the center effect. $82:82D3 returns with 16-bit indices on both paths.

```asm
; Source    M   X   Instruction       Interpretation
87:B77F   8   8   JSL $8282D3       ; Acquire one small effect slot.
```

### 87:B783

The center effect has a fixed position and is optional under pool pressure.

```asm
; Source    M   X   Instruction       Interpretation
87:B783   8  16   BNE $87:B7AF      ; Failure leaves the previously initialized timers intact.
87:B785   8  16   INC $0000,X       ; Activate the effect.
87:B788   8  16   LDA #$10
87:B78A   8  16   STA $000A,X       ; Assign class $10.
87:B78D   8  16   LDA #$12
87:B78F   8  16   STA $000B,X       ; Assign variant $12.
87:B792   8  16   LDA #$30
87:B794   8  16   STA $0011,X       ; Write attributes $30.
87:B797   8  16   REP #$20
87:B799  16  16   JSR $B7C4         ; Save the parent origin.
87:B79C  16  16   LDA #$0680
87:B79F  16  16   STA $0005,X       ; Use effect X=$0680.
87:B7A2  16  16   STA $05           ; Publish this X temporarily.
87:B7A4  16  16   LDA #$0260
87:B7A7  16  16   STA $0008,X       ; Use Y=$0260, 24 pixels above the parent marker.
87:B7AA  16  16   STA $08           ; Set the matching temporary Y.
87:B7AC  16  16   JSR $B7B2         ; Submit and restore the saved position.
87:B7AF  16  16   SEP #$30          ; Reset both widths. Success enters M16/X16 after restoring the parent. Allocation failure branches here in M8/X16.
87:B7B1   8   8   RTS
```

### 87:B7B2

Submit the positional request with the temporary origin, then restore the parent.

```asm
; Source    M   X   Instruction       Interpretation
87:B7B2  16  16   LDA #$001B
87:B7B5  16  16   JSL $8088A2       ; The shared helper preserves both index registers and restores caller widths.
87:B7B9  16  16   LDA $0000         ; Recover the saved X word.
87:B7BC  16  16   STA $05           ; Restore the caller X.
87:B7BE  16  16   LDA $0002
87:B7C1  16  16   STA $08           ; Restore the caller Y.
87:B7C3  16  16   RTS
```

### 87:B7C4

Preserve the current integer coordinates without altering carry.

```asm
; Source    M   X   Instruction       Interpretation
87:B7C4  16  16   LDA $05
87:B7C6  16  16   STA $0000         ; Save X to absolute scratch $0000. The endpoint caller previously stored its side at this address.
87:B7C9  16  16   LDA $08
87:B7CB  16  16   STA $0002         ; Save Y to $0002.
87:B7CE  16  16   RTS               ; No instruction in this helper changes carry.
```

### 87:B7CF

Treat the linked slot's exact HP marker or a change of ID as loss.

```asm
; Source    M   X   Instruction       Interpretation
87:B7CF   8   8   REP #$10
87:B7D1   8  16   LDX $33           ; Load the full parent-held slot address.
87:B7D3   8  16   BEQ $87:B7F1      ; A missing link leaves both states unchanged.
87:B7D5   8  16   LDA $0027,X       ; Read the complete child HP byte, including the marker bit.
87:B7D8   8  16   CMP #$80
87:B7DA   8  16   BEQ $87:B7E3      ; Exactly $80 starts the sequence even before checking identity.
87:B7DC   8  16   LDA $000A,X       ; Otherwise examine the linked slot ID. No active-byte test is made.
87:B7DF   8  16   CMP #$29
87:B7E1   8  16   BEQ $87:B7F1      ; If ID $29 remains, both tracks stay unchanged.
87:B7E3   8  16   LDA #$02
87:B7E5   8  16   STA $02           ; Arm effect setup at offset two.
87:B7E7   8  16   STA $03           ; Arm map delay at offset two.
87:B7E9   8  16   LDA #$08
87:B7EB   8  16   STA $10           ; Set the eight-update initial map countdown.
87:B7ED   8  16   STZ $33           ; Clear the low link byte.
87:B7EF   8  16   STZ $34           ; Clear its high byte. Further camera checks in this parent are now bypassed.
87:B7F1   8  16   SEP #$10          ; Restore byte indices before dispatch.
87:B7F3   8   8   RTS
```

### 87:B7F4

Off-camera cleanup clears the linked slot without repeating the ID check.

```asm
; Source    M   X   Instruction       Interpretation
87:B7F4   8   8   REP #$30
87:B7F6  16  16   LDX $33           ; Use the existing child pointer in 16-bit X.
87:B7F8  16  16   BEQ $87:B805      ; Skip clearing if null.
87:B7FA  16  16   STZ $0000,X       ; Clear child active and primary state bytes.
87:B7FD  16  16   STZ $0002,X       ; Clear two child substates.
87:B800  16  16   STZ $000E,X       ; Clear the child visibility and control bytes.
87:B803  16  16   STZ $33           ; Remove the link as a word.
87:B805  16  16   SEP #$30          ; Restore byte registers before returning to parent retirement.
87:B807   8   8   RTS
```

### 82:DA13

The child uses a different camera policy for the linked subtype.

```asm
; Source    M   X   Instruction       Interpretation
82:DA13   8   8   LDA $0B
82:DA15   8   8   BMI $82:DA1D      ; A set subtype sign bit skips the child's own placement retirement check.
82:DA17   8   8   JSL $82806E       ; Other forms query the camera margin.
82:DA1B   8   8   BCS $82:DA21      ; Carry set on that path rearms the child placement.
82:DA1D   8   8   JML $8280B4       ; A linked child proceeds directly to the visibility service.
```

### 82:DA21

Ordinary child off-camera exit.

```asm
; Source    M   X   Instruction       Interpretation
82:DA21   8   8   JML $828387       ; Normal off-camera retirement.
```

### 82:DA58

The child subtype also affects admission during its own initialization.

```asm
; Source    M   X   Instruction       Interpretation
82:DA58   8   8   LDA $0B
82:DA5A   8   8   BMI $82:DA67      ; Bit 7 bypasses the comparison with player X.
82:DA5C   8   8   REP #$20
82:DA5E  16   8   LDA $05
82:DA60  16   8   CMP $0BAD         ; For ordinary child placements compare integer X against the player.
82:DA63  16   8   BCC $82:DA68      ; A smaller X diverts the ordinary form to early removal.
82:DA65  16   8   SEP #$20
82:DA67   8   8   RTS               ; The linked form returns normally regardless of its initial relative X.
```

### 84:8011

The stage map service saves widths and uses only the low program byte.

```asm
; Source    M   X   Instruction       Interpretation
84:8011  16   8   PHP               ; Save status. The two paired map calls enter M16/X8 and the direct endpoints enter M8/X8.
84:8012  16   8   SEP #$30          ; Choose byte widths for directory setup.
84:8014   8   8   XBA
84:8015   8   8   LDA #$00
84:8017   8   8   XBA               ; The two swaps around a zero load clear the hidden high byte while preserving the program number.
84:8018   8   8   ASL A             ; Double the program number to index a word entry. Selectors zero through six leave carry clear.
84:8019   8   8   TAY
84:801A   8   8   PHD               ; Save the caller's direct page.
84:801B   8   8   PHB               ; Save DB before selecting bank $84.
84:801C   8   8   LDA #$84
84:801E   8   8   PHA
84:801F   8   8   PLB
84:8020   8   8   PEA $0000
84:8023   8   8   PLD               ; Use direct page zero so +$2C and +$2E refer to the caller's absolute scratch coordinates.
```

### 84:8024

Resolve the seven stage $05 map program addresses used by this controller.

```asm
; Source    M   X   Instruction       Interpretation
84:8024   8   8   TYA
84:8025   8   8   LDX $1F7A         ; Read stage $05.
84:8028   8   8   ADC $B8A2,X       ; The byte at $84:B8A7 is $7D. Add it to twice the selector.
84:802B   8   8   TAX
84:802C   8   8   LDA $B8A2,X       ; Low pointer byte comes from $84:B91F + 2 * program.
84:802F   8   8   STA $20           ; Save the low byte in scratch.
84:8031   8   8   LDA $B8A3,X       ; Read the corresponding high byte in the same bank.
84:8034   8   8   STA $21           ; Complete the bank-local program pointer.
```

### 84:8073

Decode the count and direction fields for a map run.

```asm
; Source    M   X   Instruction       Interpretation
84:8073  16  16   LDA ($20),Y
84:8075  16  16   AND #$007F        ; Mask off the top command bit. Every run in this subset uses command $8D.
84:8078  16  16   BEQ $84:80E9      ; Zero in the low seven bits terminates the program.
84:807A  16  16   LSR A             ; Divide the remaining value by two, placing the low direction bit in carry.
84:807B  16  16   BCC $84:8086      ; These runs have carry set and therefore select the vertical axis.
84:807D  16  16   LDX #$0001
84:8080  16  16   INC $1FA9
84:8083  16  16   INC $1FA9         ; Two increments select coordinate offset two, the Y word.
84:8086  16  16   STX $08
84:8088  16  16   STA $0A           ; For command $8D the run count is six.
```

### 84:80CD

Step through the selected coordinate by sixteen pixels per map entry.

```asm
; Source    M   X   Instruction       Interpretation
84:80CD  16  16   PHX
84:80CE  16  16   LDX $1FA9         ; Use the axis offset from command decoding.
84:80D1  16  16   LDA $00,X
84:80D3  16  16   CLC
84:80D4  16  16   ADC #$0010        ; Apply the 16-pixel stride.
84:80D7  16  16   STA $00,X         ; Store the updated coordinate.
84:80D9  16  16   PLX
84:80DA  16  16   DEC $0A           ; Consume one run entry.
84:80DC  16  16   BNE $84:80AE      ; Continue until all six positions have been visited.
```

### 84:80E9

Restore the caller's context on program exit.

```asm
; Source    M   X   Instruction       Interpretation
84:80E9  16  16   PLB               ; Restore the previous data bank.
84:80EA  16  16   PLD               ; Recover the actor direct page.
84:80EB  16  16   PLP               ; Recover the caller's status, including M16 for the paired writes.
```

### 84:80EC

Return to the controller after program execution.

```asm
; Source    M   X   Instruction       Interpretation
84:80EC  16   8   RTL               ; The paired calls resume with M16/X8. The direct endpoint and center calls resume with M8/X8.
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `tools/parity/extract_x1_sea_attacker_source.py`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/GunVolt/GunVolt.cs`
- `XSharp.Enemies.X1/Module.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `docs/levels/x1-chameleon-arena.md`
- `docs/bosses/review/X1-StingChameleon.md`
- `tools/parity/test_x1_airport_glass.py`

## Open questions

- The stage package has three original_object rows matching the source positions, IDs and subtypes. LevelEntityLoader routes these to AddObjectEvent. The listed research checkout roster, module and BaseEngine fallback show no dedicated $41 implementation. BaseEngine does expose $29 as GunVolt and honors its subtype bit 7 in placement. A Gun Volt factory alone does not implement the parent, per-end flags, damage gate or two timed tracks. Revision 999a448e642383ac27becbd99b747a622864db12 has a separate XSharp.Objects.X1/X1AirportGlass.cs implementation.
- The A15 checks run selected visits with real slot allocation, projectile contact, guard defeat and map changes. Both allocators return with X16 even on failure. The timing counts controller calls. Complete stage scheduling, visible effects and reset policy across checkpoints and reloads remain open.
- The allocation failure path never retries or clears the parent pointer. A clean zero link leaves the controller idle and bypasses its camera check. Whether any stale +$33 word can survive actual slot reuse is unverified. The parent tests ID and HP marker rather than a generation number.
- The endpoint effect's second side test reads saved X. All three placed callers have nonzero X, so successful endpoint requests calculate (1912,604) even for side zero. This concerns the temporary effect coordinate. The left map change still targets X=1408. Confirm the on-screen result and any later child adjustment separately.
