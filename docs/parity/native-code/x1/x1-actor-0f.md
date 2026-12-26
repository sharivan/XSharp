# X1 — Crusher patrol direction, drill probes and head linkage

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Main ID $0F dispatches to $82:9682 and creates an independent hostile-pool $09 head. The source receipt, packaged rows and Crusher classes agree on this pairing. The 16-bit BIT at $82:9783 selects patrol direction from bit 6 of +$33, cleared on creation and later changed by reversals. The host instead reuses its constructor's initialRight. This predicts different patrol restarts after a rightward turn. Also, reattachment writes a word at head +$03, clearing the horizontal fraction. All 15 packaged type 3 rows are in stage $00 with subtype zero. Their decimal (stream index, X, Y) tuples are (12,1116,304), (13,1096,304), (14,1120,296), (15,1168,288), (16,1184,280), (17,1216,272), (18,1232,304), (20,1408,288), (22,1488,282), (23,1568,344), (25,1664,288), (27,1840,304), (28,1904,288), (30,1968,280), (31,2064,296). Their presence does not imply simultaneous admission.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carrier direct page ($0E68 + $40 * i) | +$01 | 1 | Main lifetime offsets 0,2,4 select creation, active dispatch and retirement. | `82:9682`, `82:9711`, `82:9923` |
| Carrier direct page ($0E68 + $40 * i) | +$02 | 1 | Even action offsets 0 patrol, 2 prepare, 4 extended, 6 destruction. | `82:9721`, `82:97F8`, `82:9829`, `82:9742` |
| Carrier direct page ($0E68 + $40 * i) | +$03 | 1 | Entry latch in patrol and preparation. Even byte offsets 0 through 10 in the extended state. | `82:976C`, `82:980C`, `82:9847`, `82:98C9` |
| Carrier direct page ($0E68 + $40 * i) | +$12 | 1 | Default queue order 4, changed to 0 if exactly one peer already uses an order of at least 4. | `82:96B7`, `82:96C2`, `82:96C9` |
| Carrier direct page ($0E68 + $40 * i) | +$1A | 2 | Signed horizontal 8.8 speed. $00C0 is +0.75 pixel, $FF40 is -0.75. | `82:978A`, `82:97BD`, `82:97D9` |
| Carrier direct page ($0E68 + $40 * i) | +$1C | 2 | Signed vertical 8.8 velocity. Positive moves up. Negative recovery starts at -2 with +0.25 per visit. The increment is stored separately at +$1E. | `82:96CF`, `82:98D2`, `82:98E1`, `82:990C` |
| Carrier direct page ($0E68 + $40 * i) | +$20 | 2 | Collider offset $C8CB in bank $86. Two five-byte records use offset (0,-8), radii (15,13). | `82:9700`, `82:97C7` |
| Carrier direct page ($0E68 + $40 * i) | +$29 | 2 | Signed X and Y probe bytes. X is -8 then +8, Y zero. The vertical scan moves integer body Y temporarily. | `82:9935`, `82:9939`, `82:9942`, `82:9977` |
| Carrier direct page ($0E68 + $40 * i) | +$33 | 1 | Facing bit $40. The word BIT at +$32 tests this high byte, not a subtype bit at +$0B. | `82:96FB`, `82:9783`, `82:97BF`, `82:97E1`, `82:968B` |
| Carrier direct page ($0E68 + $40 * i) | +$34 | 2 | Little-endian hostile slot address. Eight candidates from $1428 to $15E8 at stride $40. | `82:96DD`, `82:9715`, `82:9746`, `82:9990` |
| Carrier direct page ($0E68 + $40 * i) | +$36 | 1 | Shared patrol delay, scan budget and shake timer. Delays 32 and 30, scan budget 16, shake 8. | `82:9790`, `82:97FF`, `82:994A`, `82:9866` |
| Carrier direct page ($0E68 + $40 * i) | +$37 | 2 | Aliases saved integer scan Y and signed shake amount. During recovery, the signal reader treats only the low byte as signed. | `82:9950`, `82:9980`, `82:983C`, `82:98AC`, `82:98C1`, `82:87FE`, `82:8831` |
| Carrier direct page ($0E68 + $40 * i) | +$39 | 2 | Integer Y captured before shake and compared after each ascent step. | `82:985E`, `82:9862`, `82:98EE` |
| Carrier direct page ($0E68 + $40 * i) | +$3B | 2 | Initial integer X used for the unsigned magnitude check against 64 pixels. | `82:9704`, `82:979E` |
| Head direct page ($1428 + $40 * j) | +$01 | 1 | Independent lifetime offset 0,2,4 into a table of words. | `82:859F`, `82:85AF`, `82:9719` |
| Head direct page ($1428 + $40 * j) | +$02 | 1 | Action 0 held, 2 preparing, 4 attached drill, 6 early destruction, 8 detached. | `82:85DB`, `82:9814`, `82:9833`, `82:9756` |
| Head direct page ($1428 + $40 * j) | +$03 | 1 | Substep. The wide reattachment store also clears +$04, the horizontal position fraction. | `82:871D`, `82:8837`, `82:8636` |
| Head direct page ($1428 + $40 * j) | +$0B | 1 | Reused countdown. The initial 30 ticks precede chain allocation. Retraction also waits 30. | `82:8740`, `82:8749`, `82:87F4`, `82:8806` |
| Head direct page ($1428 + $40 * j) | +$0C | 2 | Backlink to the main record. Raw low-WRAM address from the carrier's direct page. | `82:96E2`, `82:85E5`, `82:8766`, `82:8828` |
| Head direct page ($1428 + $40 * j) | +$20 | 2 | Independent collider offset $C0E0 in bank $86. | `82:85D2`, `82:86DD` |
| Head direct page ($1428 + $40 * j) | +$27 | 1 | Independent health with hit marker in bit 7. Starts at four. A lethal hit while detached writes $B0. | `82:85B5`, `82:860B`, `82:862D`, `82:974D` |
| Head direct page ($1428 + $40 * j) | +$2A | 1 | The carrier writes $7F when killed. Reverse breakup checks this before requesting carrier death. | `82:974A`, `82:8886` |
| Head direct page ($1428 + $40 * j) | +$2C | 1 | Landing count doubles as cleanup substate after extended destruction. | `82:87D5`, `82:87D8`, `82:8638`, `82:884E` |
| Head direct page ($1428 + $40 * j) | +$31 | 14 | Seven little-endian small-pool pointers at even offsets 0 through 12. The allocator fills them from the end. | `82:890C`, `82:8921`, `82:86BE`, `82:8876`, `82:89A1` |
| Head direct page ($1428 + $40 * j) | +$3F | 1 | Chain status. Success stores $FE. The failure path writes the failed offset before clearing absolute $003F. | `82:85B9`, `82:8913`, `82:8917`, `82:8630`, `82:89AF` |
| ROM $86 | $C10B | 2 | Thresholds 6 and 14 read via $C10A plus landing counts 1 and 2. The third landing takes the unconditional branch. | `82:87DC`, `82:87E4` |
| Low WRAM | $0B9C | 1 | Global clock. Only odd samples displace and reverse the two-pixel shake. | `82:98A2`, `82:98A5` |
| Scratch | $0000 | 2 | First matching peer address in the main-pool query. Later reused for signed patrol distance. | `84:A1E9`, `82:96BF`, `82:97A0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F911` | `12 FA` | `80` | `80:FA12` | `80:D55A` | Main $0F, $F8F3 + $1E. |
| `80:FA13` | `82 96 82` | encoded | `82:9682` | `80:FA12` | Main $0F bridge. |
| `80:F7A5` | `21 F8` | `80` | `80:F821` | `80:D4FD` | Hostile $09, $F793 + $12. |
| `80:F822` | `9B 85 82` | encoded | `82:859B` | `80:F821` | Head bridge. |
| `82:96A9` | `D0 A1 84` | encoded | `84:A1D0` | `82:96A8` | Count matching main records. |
| `82:97F2` | `35 99` | `82` | `82:9935` | `82:97F1` | Begin the two-column dig test. |
| `82:993C` | `48 99` | `82` | `82:9948` | `82:993B` | Left column. |
| `82:9945` | `48 99` | `82` | `82:9948` | `82:9944` | Right column. |
| `82:9806` | `8E 99` | `82` | `82:998E` | `82:9805` | Tail-call head follow. |
| `82:8762` | `D1 88` | `82` | `82:88D1` | `82:8761` | Link allocator. |
| `82:883A` | `95 89` | `82` | `82:8995` | `82:8839` | Release at reattachment. |
| `82:88AE` | `95 89` | `82` | `82:8995` | `82:88AD` | Release after hostile cleanup. |
| `82:9690` | `96 96` | `82` | `82:9696` | `82:9684` | Create |
| `82:9692` | `09 97` | `82` | `82:9709` | `82:9684` | Active |
| `82:9694` | `30 99` | `82` | `82:9930` | `82:9684` | Release |
| `82:9764` | `6C 97` | `82` | `82:976C` | `82:9723` | Patrol |
| `82:9766` | `08 98` | `82` | `82:9808` | `82:9723` | Prepare |
| `82:9768` | `47 98` | `82` | `82:9847` | `82:9723` | Extended drill |
| `82:976A` | `21 99` | `82` | `82:9921` | `82:9723` | Carrier death |
| `82:984C` | `58 98` | `82` | `82:9858` | `82:9849` | Save height |
| `82:984E` | `6F 98` | `82` | `82:986F` | `82:9849` | Shake |
| `82:9850` | `C1 98` | `82` | `82:98C1` | `82:9849` | Read signal |
| `82:9852` | `E8 98` | `82` | `82:98E8` | `82:9849` | Ascend |
| `82:9854` | `FF 98` | `82` | `82:98FF` | `82:9849` | Wait for attachment |
| `82:9856` | `0C 99` | `82` | `82:990C` | `82:9849` | Recover |
| `82:85A7` | `AD 85` | `82` | `82:85AD` | `82:85A1` | Create head |
| `82:85A9` | `DB 85` | `82` | `82:85DB` | `82:85A1` | Active head |
| `82:85AB` | `A9 88` | `82` | `82:88A9` | `82:85A1` | Release head |
| `82:8653` | `5D 86` | `82` | `82:865D` | `82:85DD` | Held |
| `82:8655` | `6A 86` | `82` | `82:866A` | `82:85DD` | Preparing |
| `82:8657` | `1D 87` | `82` | `82:871D` | `82:85DD` | Attached |
| `82:8659` | `7B 86` | `82` | `82:867B` | `82:85DD` | Early death |
| `82:865B` | `86 86` | `82` | `82:8686` | `82:85DD` | Detached |
| `82:868B` | `91 86` | `82` | `82:8691` | `82:8688` | Detach |
| `82:868D` | `B2 86` | `82` | `82:86B2` | `82:8688` | Forward breakup |
| `82:868F` | `D5 86` | `82` | `82:86D5` | `82:8688` | Fall |
| `82:8722` | `32 87` | `82` | `82:8732` | `82:871F` | Arm drill |
| `82:8724` | `49 87` | `82` | `82:8749` | `82:871F` | Chain wait |
| `82:8726` | `79 87` | `82` | `82:8779` | `82:871F` | Descend |
| `82:8728` | `B0 87` | `82` | `82:87B0` | `82:871F` | Landing check |
| `82:872A` | `06 88` | `82` | `82:8806` | `82:871F` | Retract wait |
| `82:872C` | `22 88` | `82` | `82:8822` | `82:871F` | Retract |
| `82:872E` | `41 88` | `82` | `82:8841` | `82:871F` | Hold above body |
| `82:8730` | `4E 88` | `82` | `82:884E` | `82:871F` | Reverse breakup |
| `82:8853` | `59 88` | `82` | `82:8859` | `82:8850` | Explosion |
| `82:8855` | `6A 88` | `82` | `82:886A` | `82:8850` | Break links |
| `82:8857` | `A0 88` | `82` | `82:88A0` | `82:8850` | Final delay |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D546

Resolve a main enemy by identity.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Store previous integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Store previous integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear display bit 7.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $0F for the $1E byte offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read a program-bank word at $80:F911.
```

### 80:FA12

Bridge main ID $0F to Crusher.

```asm
; Source    M   X   Instruction       Interpretation
80:FA12   8   8   JSL $829682       ; Call the root in bank $82 with A and indexes byte-sized.
80:FA16   8   8   RTS               ; Return to the scheduler. The release exit can leave X wide. RTS is width independent.
```

### 82:9682

Dispatch lifetime state and recombine facing.

```asm
; Source    M   X   Instruction       Interpretation
82:9682   8   8   LDX $01           ; Use +$01 as a byte offset. Main dispatch forces byte widths at $80:D506.
82:9684   8   8   JSR ($9690,X)     ; Dispatch one of three local handlers before updating attributes.
82:9687   8   8   LDA $11
82:9689   8   8   AND #$3F          ; Keep the low six bits from the current attributes.
82:968B   8   8   ORA $33           ; Reapply +$33, including the patrol direction bit.
82:968D   8   8   STA $11           ; Commit after the handler. No indexed load follows the wide-index release path.
82:968F   8   8   RTL
```

### 82:9696

Initialize health and enforce the two-carrier limit.

```asm
; Source    M   X   Instruction       Interpretation
82:9696   8   8   JSL $82827D       ; Common enemy initialization sets +$01 to 2. ID $0F uses the pair at $86:A600 for assembly $20 and style index $1E.
82:969A   8   8   LDA #$01
82:969C   8   8   STA $28           ; Choose damage row one.
82:969E   8   8   LDA #$30
82:96A0   8   8   TSB $11           ; Set attribute bits $30.
82:96A2   8   8   LDA #$04
82:96A4   8   8   STA $26           ; Set contact damage four.
82:96A6   8   8   STA $27           ; Set health four.
82:96A8   8   8   JSL $84A1D0       ; Collect matching main-pool addresses, excluding self from the count.
82:96AC   8   8   CPY #$04
82:96AE   8   8   BCC $82:96B5      ; Y is a byte count. Values below 4 mean fewer than two other carriers.
82:96B0   8   8   JSL $828387       ; Release this record on excess occupancy. The helper leaves X wide.
```

### 82:96B4

Return from a rejected birth.

```asm
; Source    M   X   Instruction       Interpretation
82:96B4   8  16   RTS               ; No head allocation occurs on this path.
```

### 84:A1D0

Count same-ID records without counting the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30          ; Use word headers and addresses.
84:A1D2  16  16   LDY #$0000
84:A1D5  16  16   LDX #$0E68        ; Begin at $0E68.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Only a fully zero header is skipped.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare the candidate identity with the caller's +$0A.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; A different ID contributes nothing.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write a tentative word at scratch +Y.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Keep the current direct page for comparison.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Self does not advance the output index.
84:A1F5  16  16   INY               ; Each other match adds two bytes.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Step one $40-byte main record.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Exclude $1228. This scans 15 main records.
84:A202  16  16   SEP #$30          ; Return byte widths.
84:A204   8   8   RTL
```

### 82:96B5

Choose ordering and request the head slot.

```asm
; Source    M   X   Instruction       Interpretation
82:96B5   8   8   LDA #$04
82:96B7   8   8   STA $12           ; Use order 4 unless displaced by another carrier.
82:96B9   8   8   CPY #$02
82:96BB   8   8   BNE $82:96CD      ; Only one other match supplies a peer address.
82:96BD   8   8   REP #$10
82:96BF   8  16   LDX $0000         ; Fetch its 16-bit base from absolute scratch.
82:96C2   8  16   LDA $0012,X
82:96C5   8  16   CMP #$04
82:96C7   8  16   BCC $82:96CB      ; A peer below order 4 leaves this body at order 4.
82:96C9   8  16   STZ $12           ; Otherwise choose order zero.
82:96CB   8  16   SEP #$10
82:96CD   8   8   LDA #$40
82:96CF   8   8   STA $1E           ; Set the acceleration term to $40.
82:96D1   8   8   JSL $828358       ; Search eight $40-byte hostile records from $1428 through $15E8. The caller does not branch on allocation failure.
```

### 82:96D5

Link the two records and freeze the patrol anchor.

```asm
; Source    M   X   Instruction       Interpretation
82:96D5   8  16   INC $0000,X       ; On a vacancy X points to the selected hostile record. Activate its low header byte.
82:96D8   8  16   LDA #$09
82:96DA   8  16   STA $000A,X       ; Assign hostile ID $09.
82:96DD   8  16   STX $34           ; Store the full child address at body +$34.
82:96DF   8  16   REP #$21          ; Widen A and clear carry.
82:96E1  16  16   TDC
82:96E2  16  16   STA $000C,X       ; Store the body's direct page as the child's +$0C backlink.
82:96E5  16  16   LDA $05
82:96E7  16  16   STA $0005,X       ; Copy integer X, preserving the head slot's fraction.
82:96EA  16  16   LDA $08
82:96EC  16  16   STA $0008,X       ; Copy integer Y the same way.
82:96EF  16  16   LDA $12
82:96F1  16  16   ADC #$0002        ; Add two to the word starting at body +$12. The preceding TDC and loads preserve cleared carry.
82:96F4  16  16   STA $0012,X       ; Write both head +$12 and +$13, including the adjacent high byte.
82:96F7  16  16   SEP #$10          ; Narrow indexes only.
82:96F9  16   8   LDX #$00
82:96FB  16   8   STX $33           ; Clear the byte at +$33 without disturbing +$34.
82:96FD  16   8   LDA #$C8CB
82:9700  16   8   STA $20           ; Store collider offset $C8CB.
82:9702  16   8   LDA $05
82:9704  16   8   STA $3B           ; Save the spawn integer X as patrol center.
82:9706  16   8   SEP #$20          ; Return to byte A.
82:9708   8   8   RTS
```

### 82:9709

Schedule joint retirement outside the wider viewport.

```asm
; Source    M   X   Instruction       Interpretation
82:9709   8   8   JSL $82806E       ; $82:806E returns carry clear for relative X in [-64,320) and Y in [-64,288).
82:970D   8   8   BCC $82:971F      ; Only an in-range body dispatches an action.
82:970F   8   8   LDA #$04
82:9711   8   8   STA $01           ; Schedule body lifetime offset 4.
82:9713   8   8   REP #$10
82:9715   8  16   LDX $34           ; Load the linked hostile address as a word.
82:9717   8  16   LDA #$04
82:9719   8  16   STA $0001,X       ; Schedule the same lifetime offset on the head. Neither record is released here.
82:971C   8  16   SEP #$10
82:971E   8   8   RTS
```

### 82:971F

Update the body, then evaluate weapon damage.

```asm
; Source    M   X   Instruction       Interpretation
82:971F   8   8   SEP #$20
82:9721   8   8   LDX $02
82:9723   8   8   JSR ($9764,X)     ; Select patrol, wind-up, extended control or destruction from the second word table.
82:9726   8   8   LDA $7F831E       ; Reload the live style attributes.
82:972A   8   8   STA $11
82:972C   8   8   JSL $8280B4       ; Submit the body before damage detection.
82:9730   8   8   JSL $849B43       ; Test player weapons.
82:9734   8   8   BEQ $82:975F      ; No hit continues to player contact.
82:9736   8   8   LDA #$0E
82:9738   8   8   TRB $11           ; Clear attribute bits 1 through 3 on a hit.
82:973A   8   8   LDA $27
82:973C   8   8   AND #$7F
82:973E   8   8   BNE $82:975F      ; Nonzero low health still permits player contact.
82:9740   8   8   LDA #$06
82:9742   8   8   STA $02           ; Select body destruction for a subsequent action dispatch.
82:9744   8   8   REP #$10
82:9746   8  16   LDX $34
82:9748   8  16   LDA #$7F
82:974A   8  16   STA $002A,X       ; Mark the head's +$2A with $7F to suppress a later redundant carrier-death request.
82:974D   8  16   LDA $0027,X
82:9750   8  16   AND #$7F
82:9752   8  16   BEQ $82:975C      ; A head with no remaining health keeps its own cleanup state.
82:9754   8  16   LDA #$08
82:9756   8  16   STA $0002,X       ; Otherwise choose detached head action 8.
82:9759   8  16   STZ $0003,X       ; Start that action at step zero.
82:975C   8  16   SEP #$10
82:975E   8   8   RTS
```

### 82:975F

Run body contact.

```asm
; Source    M   X   Instruction       Interpretation
82:975F   8   8   JSL $849B03       ; Call the shared player contact service.
82:9763   8   8   RTS
```

### 82:976C

Start or resume patrol from the current facing latch.

```asm
; Source    M   X   Instruction       Interpretation
82:976C   8   8   LDX $03
82:976E   8   8   BNE $82:9799      ; A nonzero substep selects a moving visit.
82:9770   8   8   REP #$10
82:9772   8  16   INC $03           ; Latch entry so this visit has no patrol displacement.
82:9774   8  16   LDX $34
82:9776   8  16   STZ $0002,X       ; Force linked head action zero.
82:9779   8  16   STZ $0003,X       ; Reset its substep.
82:977C   8  16   SEP #$10
82:977E   8   8   REP #$20          ; The following BIT uses a word operand.
82:9780  16   8   LDA #$00C0
82:9783  16   8   BIT $32           ; V receives bit 14 of +$32..33, which is bit 6 of +$33.
82:9785  16   8   BVS $82:978A      ; Set means retain +192 in signed 8.8 units.
82:9787  16   8   LDA #$FF40        ; Clear chooses -192. Creation clears +$33 and patrol restarts retain it.
82:978A  16   8   STA $1A           ; Store three quarters of a pixel per visit with that sign.
82:978C  16   8   SEP #$20
82:978E   8   8   LDA #$20
82:9790   8   8   STA $36           ; Delay probing for 32 moving visits.
82:9792   8   8   LDA #$01
82:9794   8   8   JSL $848F07       ; Start patrol selector one.
82:9798   8   8   RTS
```

### 82:9799

Turn on integer bounds or side contacts.

```asm
; Source    M   X   Instruction       Interpretation
82:9799   8   8   REP #$20
82:979B  16   8   LDA $05
82:979D  16   8   SEC
82:979E  16   8   SBC $3B           ; Subtract the stored patrol center from integer X.
82:97A0  16   8   STA $0000         ; Keep the signed difference in scratch.
82:97A3  16   8   BPL $82:97A9      ; Negate only a negative difference.
82:97A5  16   8   EOR #$FFFF
82:97A8  16   8   INC A
82:97A9  16   8   CMP #$0040
82:97AC  16   8   BCC $82:97C1      ; Distances below 64 preserve the existing direction.
82:97AE  16   8   LDA #$FF40
82:97B1  16   8   LDX #$00
82:97B3  16   8   BIT $0000         ; Test the original sign, not the magnitude.
82:97B6  16   8   BPL $82:97BD      ; At the right bound keep negative speed and facing zero.
82:97B8  16   8   LDA #$00C0
82:97BB  16   8   LDX #$40
82:97BD  16   8   STA $1A           ; At either bound install inward velocity.
82:97BF  16   8   STX $33           ; X remains byte-sized. Store just the facing byte.
82:97C1  16   8   SEP #$20
82:97C3   8   8   JSL $82823E       ; Perform one horizontal integration.
82:97C7   8   8   JSL $8491BE       ; Resolve the terrain contacts using the body descriptor.
82:97CB   8   8   LDA $2B
82:97CD   8   8   BIT #$03
82:97CF   8   8   BEQ $82:97E3      ; Neither low side bit means no reversal.
82:97D1   8   8   REP #$20
82:97D3  16   8   LDA $1A
82:97D5  16   8   EOR #$FFFF
82:97D8  16   8   INC A
82:97D9  16   8   STA $1A           ; Reverse stored velocity after movement.
82:97DB  16   8   SEP #$20
82:97DD   8   8   LDA $33
82:97DF   8   8   EOR #$40
82:97E1   8   8   STA $33           ; Toggle facing for future movement and reentry.
82:97E3   8   8   LDA $36
82:97E5   8   8   BEQ $82:97EB      ; Zero at entry admits an alignment check.
82:97E7   8   8   DEC $36           ; A decrement to zero still skips this visit's check.
82:97E9   8   8   BRA $82:9801      ; Continue to animation and head follow.
```

### 82:97EB

Request preparation only after both probes pass.

```asm
; Source    M   X   Instruction       Interpretation
82:97EB   8   8   LDA $05
82:97ED   8   8   AND #$0F          ; Test low four bits of integer X, ignoring its fraction.
82:97EF   8   8   BNE $82:9801      ; An unaligned X keeps the gate open for later visits.
82:97F1   8   8   JSR $9935         ; Probe the two columns in order.
82:97F4   8   8   BNE $82:97FD      ; Z clear reloads the retry delay.
82:97F6   8   8   LDA #$02
82:97F8   8   8   STA $02           ; Change body action to 2.
82:97FA   8   8   STZ $03           ; Clear its entry latch. The success return skips animation and the ordinary head copy.
82:97FC   8   8   RTS
```

### 82:97FD

Delay a failed probe and continue patrol.

```asm
; Source    M   X   Instruction       Interpretation
82:97FD   8   8   LDA #$1E
82:97FF   8   8   STA $36           ; Reload 30 visits on scan failure.
82:9801   8   8   JSL $848EEA       ; Advance the current animation.
82:9805   8   8   JMP $998E         ; Copy body integer coordinates into the head.
```

### 82:9808

Begin preparation on the next body visit.

```asm
; Source    M   X   Instruction       Interpretation
82:9808   8   8   LDX $03
82:980A   8   8   BNE $82:9823      ; An already initialized preparation checks the marker instead.
82:980C   8   8   INC $03           ; Enter this step once.
82:980E   8   8   REP #$10
82:9810   8  16   LDX $34
82:9812   8  16   LDA #$02
82:9814   8  16   STA $0002,X       ; Request action 2 on the head.
82:9817   8  16   STZ $0003,X       ; Reset the head substep.
82:981A   8  16   SEP #$10
82:981C   8   8   LDA #$02
82:981E   8   8   JSL $848F07       ; Load body selector 2. This entry has no coordinate-copy tail.
82:9822   8   8   RTS
```

### 82:9823

Release the head when the current animation is terminal.

```asm
; Source    M   X   Instruction       Interpretation
82:9823   8   8   LDA $0F
82:9825   8   8   BPL $82:9840      ; If bit 7 is clear, advance and follow without release.
82:9827   8   8   LDA #$04
82:9829   8   8   STA $02           ; Select extended control on the body.
82:982B   8   8   STZ $03           ; Start its six-way step dispatch at zero.
82:982D   8   8   REP #$10
82:982F   8  16   LDX $34
82:9831   8  16   LDA #$04
82:9833   8  16   STA $0002,X       ; Select attached drilling on the head.
82:9836   8  16   STZ $0003,X       ; Reset head step.
82:9839   8  16   LDX #$0002
82:983C   8  16   STX $37           ; Wide X writes a signed two-pixel shake increment to +$37..38.
82:983E   8  16   SEP #$10
82:9840   8   8   JSL $848EEA       ; Animation advances even on transition.
82:9844   8   8   JMP $998E         ; Refresh the head's integer coordinates.
```

### 82:9847

Select one of six extended-control steps.

```asm
; Source    M   X   Instruction       Interpretation
82:9847   8   8   LDX $03
82:9849   8   8   JMP ($984C,X)     ; Use even offsets 0 through $0A. Stop before the six inline words.
```

### 82:9858

Store launch height and start shake timing.

```asm
; Source    M   X   Instruction       Interpretation
82:9858   8   8   LDA #$02
82:985A   8   8   STA $03           ; Select step 2.
82:985C   8   8   LDA $08
82:985E   8   8   STA $39           ; Save integer Y low byte.
82:9860   8   8   LDA $09
82:9862   8   8   STA $3A           ; Save integer Y high byte.
82:9864   8   8   LDA #$08
82:9866   8   8   STA $36           ; Set an eight-visit countdown.
82:9868   8   8   LDA #$0C
82:986A   8   8   JSL $848F07       ; Load selector 12.
82:986E   8   8   RTS
```

### 82:986F

End shaking and request one burst.

```asm
; Source    M   X   Instruction       Interpretation
82:986F   8   8   DEC $36
82:9871   8   8   BNE $82:98A2      ; A nonzero remainder branches to the parity check.
82:9873   8   8   LDA #$04
82:9875   8   8   STA $03           ; Set the signal-wait step before allocation.
82:9877   8   8   STZ $37           ; Clear both shake bytes for signal reuse.
82:9879   8   8   STZ $38
82:987B   8   8   JSL $8282D3       ; Search the 31-record small pool. Return with byte A and wide indexes.
```

### 82:987F

Initialize the optional small $10 burst.

```asm
; Source    M   X   Instruction       Interpretation
82:987F   8  16   BNE $82:989F      ; On exhaustion leave the body in its new step.
82:9881   8  16   INC $0000,X       ; Activate a successful allocation.
82:9884   8  16   LDA #$10
82:9886   8  16   STA $000A,X       ; Assign small ID $10.
82:9889   8  16   STZ $000B,X       ; Select variant zero.
82:988C   8  16   LDA $11
82:988E   8  16   STA $0011,X       ; Copy the body attributes.
82:9891   8  16   REP #$20
82:9893  16  16   LDA $05
82:9895  16  16   STA $0005,X       ; Copy integer X.
82:9898  16  16   LDA $08
82:989A  16  16   STA $0008,X       ; Copy integer Y.
82:989D  16  16   SEP #$20
82:989F   8  16   SEP #$10          ; Return indexes to byte mode.
82:98A1   8   8   RTS
```

### 82:98A2

Shake only on odd stage-clock samples.

```asm
; Source    M   X   Instruction       Interpretation
82:98A2   8   8   LDA $0B9C
82:98A5   8   8   LSR A             ; Move stage clock bit zero into carry.
82:98A6   8   8   BCC $82:98BA      ; Even skips both the displacement and the sign flip.
82:98A8   8   8   REP #$21
82:98AA  16   8   LDA $05
82:98AC  16   8   ADC $37           ; Add the signed shake amount to integer X.
82:98AE  16   8   STA $05
82:98B0  16   8   LDA $37
82:98B2  16   8   EOR #$FFFF
82:98B5  16   8   INC A
82:98B6  16   8   STA $37           ; Negate the shake amount for the next odd visit.
82:98B8  16   8   SEP #$20
82:98BA   8   8   JSL $848EEA       ; Always advance the script on this branch.
82:98BE   8   8   JMP $998E         ; Maintain integer head alignment.
```

### 82:98C1

Read the signed low signal byte.

```asm
; Source    M   X   Instruction       Interpretation
82:98C1   8   8   LDA $37
82:98C3   8   8   BEQ $82:98E3      ; Zero only advances the script.
82:98C5   8   8   BPL $82:98D7      ; Positive requests upward movement.
82:98C7   8   8   LDA #$0A
82:98C9   8   8   STA $03           ; Negative selects recovery step $0A.
82:98CB   8   8   REP #$20
82:98CD  16   8   STZ $1A           ; Zero horizontal speed.
82:98CF  16   8   LDA #$FE00
82:98D2  16   8   STA $1C           ; Set upward velocity to -2 pixels per update. This path returns before animation.
82:98D4  16   8   SEP #$20
82:98D6   8   8   RTS
```

### 82:98D7

Begin ascent or continue waiting.

```asm
; Source    M   X   Instruction       Interpretation
82:98D7   8   8   LDA #$06
82:98D9   8   8   STA $03           ; Select step 6.
82:98DB   8   8   LDA #$00
82:98DD   8   8   STA $1C           ; Clear the velocity fraction.
82:98DF   8   8   LDA #$01
82:98E1   8   8   STA $1D           ; Set upward speed to one pixel.
82:98E3   8   8   JSL $848EEA       ; Both positive and zero signals advance animation.
82:98E7   8   8   RTS
```

### 82:98E8

Compare the new height with launch Y.

```asm
; Source    M   X   Instruction       Interpretation
82:98E8   8   8   JSL $82825D       ; Integrate vertical speed before comparison.
82:98EC   8   8   REP #$20
82:98EE  16   8   LDA $39
82:98F0  16   8   CMP $08           ; Compare saved launch Y against current integer Y.
82:98F2  16   8   SEP #$20
82:98F4   8   8   BCC $82:98FA      ; If launch Y is lower numerically, continue ascending.
82:98F6   8   8   LDA #$08
82:98F8   8   8   STA $03           ; At or above launch height wait for reattachment.
82:98FA   8   8   JSL $848EEA       ; Advance the script.
82:98FE   8   8   RTS
```

### 82:98FF

Wait for the return signal to clear.

```asm
; Source    M   X   Instruction       Interpretation
82:98FF   8   8   LDA $37
82:9901   8   8   BNE $82:9907      ; A nonzero low byte keeps waiting.
82:9903   8   8   STZ $02           ; Zero resets body action and substep, retaining +$33.
82:9905   8   8   STZ $03
82:9907   8   8   JSL $848EEA       ; Advance before returning.
82:990B   8   8   RTS
```

### 82:990C

Recover from a negative head signal.

```asm
; Source    M   X   Instruction       Interpretation
82:990C   8   8   JSL $8281B2       ; Accelerate and integrate using the +$40 vertical increment.
82:9910   8   8   LDA $1D
82:9912   8   8   CMP #$02
82:9914   8   8   BMI $82:991C      ; Continue while the high velocity byte minus 2 has bit 7 set.
82:9916   8   8   LDA #$04
82:9918   8   8   STA $03           ; Return to the signal wait on reaching +2 pixels per visit.
82:991A   8   8   STZ $37           ; Clear the low signal byte only.
82:991C   8   8   JSL $848EEA       ; Advance animation.
82:9920   8   8   RTS
```

### 82:9921

Run deferred carrier destruction.

```asm
; Source    M   X   Instruction       Interpretation
82:9921   8   8   LDA #$04
82:9923   8   8   STA $01           ; Choose lifetime retirement on the next outer dispatch.
82:9925   8   8   JSL $84A4AB       ; Request the shared explosion.
82:9929   8   8   LDA #$03
82:992B   8   8   JSL $84A37F       ; Then use drop row 3.
82:992F   8   8   RTS
```

### 82:9930

Release the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:9930   8   8   JSL $828387       ; The common release service clears a nonzero placement backlink in bank $7E and then clears the actor header. X returns wide.
```

### 82:9934

Return to the attribute merge.

```asm
; Source    M   X   Instruction       Interpretation
82:9934   8  16   RTS               ; RTS after the release helper.
```

### 82:9935

Check left before right.

```asm
; Source    M   X   Instruction       Interpretation
82:9935   8   8   STZ $2A           ; Use zero vertical probe offset.
82:9937   8   8   LDA #$F8
82:9939   8   8   STA $29           ; Select signed horizontal offset -8.
82:993B   8   8   JSR $9948         ; Start the first scan.
82:993E   8   8   BNE $82:9947      ; Skip the second column on a clear Z result.
82:9940   8   8   LDA #$08
82:9942   8   8   STA $29           ; Select +8 from the same restored Y.
82:9944   8   8   JSR $9948         ; Use the same scan and return its flags.
82:9947   8   8   RTS
```

### 82:9948

Sample a column from the original carrier Y.

```asm
; Source    M   X   Instruction       Interpretation
82:9948   8   8   LDA #$10
82:994A   8   8   STA $36           ; Set a 16-sample budget.
82:994C   8   8   REP #$20
82:994E  16   8   LDA $08
82:9950  16   8   STA $37           ; Save the starting integer Y word.
82:9952  16   8   JSL $8490A0       ; $84:90A0 returns a zero-extended terrain code and preserves M16/X8.
82:9956  16   8   CMP #$000D
82:9959  16   8   BCS $82:9962      ; Codes at least $0D take the upper classifier.
82:995B  16   8   CMP #$0000
82:995E  16   8   BEQ $82:9971      ; Zero permits the next row.
82:9960  16   8   BRA $82:9980      ; Codes 1 through 12 terminate this scan.
```

### 82:9962

Classify the upper codes and restore Y on exhaustion or rejection.

```asm
; Source    M   X   Instruction       Interpretation
82:9962  16   8   CMP #$0034
82:9965  16   8   BEQ $82:9980      ; $34 terminates the scan.
82:9967  16   8   CMP #$0035
82:996A  16   8   BEQ $82:9987      ; $35 accepts the column.
82:996C  16   8   CMP #$003B
82:996F  16   8   BEQ $82:9987      ; $3B also accepts. Other upper codes allow scanning deeper.
82:9971  16   8   LDA $08
82:9973  16   8   CLC
82:9974  16   8   ADC #$0010        ; Advance by 16 integer pixels.
82:9977  16   8   STA $08
82:9979  16   8   LDX $36
82:997B  16   8   DEX
82:997C  16   8   STX $36           ; The row budget remains byte-sized.
82:997E  16   8   BNE $82:9952      ; Stop after offsets 0 through 240 inclusive.
82:9980  16   8   LDA $37           ; LDA of saved Y sets the returned Z on this path.
82:9982  16   8   STA $08           ; Restore Y without changing Z.
82:9984  16   8   SEP #$20          ; SEP #$20 narrows A and preserves Z. A saved Y of zero therefore mimics success on the nominal failure path.
82:9986   8   8   RTS
```

### 82:9987

Restore Y and explicitly indicate success.

```asm
; Source    M   X   Instruction       Interpretation
82:9987  16   8   LDA $37
82:9989  16   8   STA $08           ; Write back the original height.
82:998B  16   8   SEP #$22          ; Set both M and Z, unlike the ordinary rejection exit.
82:998D   8   8   RTS
```

### 82:998E

Copy integer coordinates through the child pointer.

```asm
; Source    M   X   Instruction       Interpretation
82:998E   8   8   REP #$30          ; Switch to word positions and 16-bit absolute slot indexing.
82:9990  16  16   LDX $34           ; Load the full slot address.
82:9992  16  16   LDA $05
82:9994  16  16   STA $0005,X       ; Copy X without the head's fraction at +$04.
82:9997  16  16   LDA $08
82:9999  16  16   STA $0008,X       ; Copy Y without the fraction at +$07.
82:999C  16  16   SEP #$30          ; Restore both byte widths.
82:999E   8   8   RTS
```

### 80:D4F9

Resolve hostile IDs separately.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Use the hostile identity times two.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; ID $09 selects the word at $80:F7A5.
```

### 80:F821

Bridge the hostile head.

```asm
; Source    M   X   Instruction       Interpretation
80:F821   8   8   JSL $82859B       ; Call $82:859B with direct page set to the allocated head.
80:F825   8   8   RTS
```

### 82:859B

Dispatch the head lifetime.

```asm
; Source    M   X   Instruction       Interpretation
82:859B   8   8   LDA #$01
82:859D   8   8   STA $28           ; Set damage selector one for the duration of dispatch.
82:859F   8   8   LDX $01           ; Hostile dispatch forces byte widths at $80:D4A9 before indexing the lifetime table.
82:85A1   8   8   JSR ($85A7,X)     ; Use the separate head lifetime table.
82:85A4   8   8   STZ $28           ; Clear the selector before returning.
82:85A6   8   8   RTL
```

### 82:85AD

Initialize head health and collision independently.

```asm
; Source    M   X   Instruction       Interpretation
82:85AD   8   8   LDA #$02
82:85AF   8   8   STA $01           ; Select active lifetime 2.
82:85B1   8   8   LDA #$04
82:85B3   8   8   STA $26           ; Set contact damage four.
82:85B5   8   8   STA $27           ; Set health four.
82:85B7   8   8   STA $2F
82:85B9   8   8   STZ $3F           ; Reset chain status.
82:85BB   8   8   STZ $2A           ; Clear the carrier-death marker.
82:85BD   8   8   LDA $7F821E
82:85C1   8   8   STA $18
82:85C3   8   8   STA $2F           ; Replace the earlier +$2F value with the staged resource byte.
82:85C5   8   8   STZ $30
82:85C7   8   8   LDA #$40
82:85C9   8   8   STA $1E           ; Set vertical increment $40.
82:85CB   8   8   STZ $1F           ; Zero horizontal increment. Neither velocity word is initialized here.
82:85CD   8   8   REP #$10
82:85CF   8  16   LDX #$C0E0
82:85D2   8  16   STX $20           ; Use the independent $C0E0 collider.
82:85D4   8  16   SEP #$10
82:85D6   8   8   LDA #$20
82:85D8   8   8   STA $16           ; Select assembly $20.
82:85DA   8   8   RTS
```

### 82:85DB

Execute a head action before checking damage.

```asm
; Source    M   X   Instruction       Interpretation
82:85DB   8   8   LDX $02
82:85DD   8   8   JSR ($8653,X)     ; Dispatch through five local words.
82:85E0   8   8   LDY $1F7A
82:85E3   8   8   REP #$10
82:85E5   8  16   LDX $0C           ; Read the carrier backlink.
82:85E7   8  16   LDA $0011,X
82:85EA   8  16   AND #$40          ; Take only facing bit 6 from its attributes.
82:85EC   8  16   ORA $7F831E
82:85F0   8  16   ORA $BAC2,Y       ; Merge stage-specific attributes from the data bank.
82:85F3   8  16   STA $11
82:85F5   8  16   SEP #$10
82:85F7   8   8   LDA $27
82:85F9   8   8   AND #$7F
82:85FB   8   8   BEQ $82:8601      ; Zero low health skips presentation.
82:85FD   8   8   JSL $8280B4
82:8601   8   8   JSL $849B43       ; Test weapons.
82:8605   8   8   BEQ $82:864E      ; No hit joins player contact.
82:8607   8   8   LDA #$0E
82:8609   8   8   TRB $11
82:860B   8   8   LDA $27
82:860D   8   8   AND #$7F
82:860F   8   8   BNE $82:864E      ; A surviving hit also joins contact.
82:8611   8   8   LDA $02
82:8613   8   8   CMP #$04
82:8615   8   8   BEQ $82:8630      ; For attached drilling inspect chain state.
82:8617   8   8   CMP #$08
82:8619   8   8   BEQ $82:862B      ; Detached lethal hits take a different branch.
82:861B   8   8   LDA #$06
82:861D   8   8   STA $02           ; Otherwise select early head destruction.
82:861F   8   8   REP #$10
82:8621   8  16   LDX $0C
82:8623   8  16   LDA #$06
82:8625   8  16   STA $0002,X       ; Also select carrier destruction through the backlink.
82:8628   8  16   SEP #$10
82:862A   8   8   RTS
```

### 82:862B

Keep detached movement after a lethal result.

```asm
; Source    M   X   Instruction       Interpretation
82:862B   8   8   LDA #$B0
82:862D   8   8   STA $27           ; Write $B0, including low health $30.
82:862F   8   8   RTS
```

### 82:8630

Coordinate an extended head death.

```asm
; Source    M   X   Instruction       Interpretation
82:8630   8   8   LDA $3F
82:8632   8   8   BEQ $82:861B      ; A zero link marker takes the ordinary destruction route.
82:8634   8   8   LDA #$0E
82:8636   8   8   STA $03           ; A nonzero marker selects extended cleanup step $0E.
82:8638   8   8   STZ $2C           ; Reset its internal cleanup state.
82:863A   8   8   REP #$10
82:863C   8  16   LDX $0C
82:863E   8  16   LDA #$04
82:8640   8  16   STA $0002,X       ; Keep the carrier in action 4.
82:8643   8  16   LDA #$08
82:8645   8  16   STA $0003,X       ; Force body step 8.
82:8648   8  16   STA $0037,X       ; Hold the body with low signal byte 8.
82:864B   8  16   SEP #$10
82:864D   8   8   RTS
```

### 82:864E

Finish contact processing.

```asm
; Source    M   X   Instruction       Interpretation
82:864E   8   8   JSL $849B03       ; Run player contact through the shared service.
82:8652   8   8   RTS
```

### 82:865D

Hold the head during patrol.

```asm
; Source    M   X   Instruction       Interpretation
82:865D   8   8   LDX $03
82:865F   8   8   BNE $82:8669      ; Do not restart the script every visit.
82:8661   8   8   INC $03
82:8663   8   8   LDA #$0B
82:8665   8   8   JSL $848F07       ; Select script 11 once.
82:8669   8   8   RTS
```

### 82:866A

Animate the head during wind-up.

```asm
; Source    M   X   Instruction       Interpretation
82:866A   8   8   LDX $03
82:866C   8   8   BNE $82:8676      ; Skip reinitialization on subsequent visits.
82:866E   8   8   INC $03
82:8670   8   8   LDA #$0B
82:8672   8   8   JSL $848F07       ; Start selector 11.
82:8676   8   8   JSL $848EEA       ; Advance even on entry.
82:867A   8   8   RTS
```

### 82:867B

Handle early head destruction.

```asm
; Source    M   X   Instruction       Interpretation
82:867B   8   8   JSL $84A4AB       ; Request the explosion.
82:867F   8   8   STZ $3F           ; Clear chain state.
82:8681   8   8   LDA #$04
82:8683   8   8   STA $01           ; Schedule release.
82:8685   8   8   RTS
```

### 82:8686

Select detached behavior.

```asm
; Source    M   X   Instruction       Interpretation
82:8686   8   8   LDX $03
82:8688   8   8   JMP ($868B,X)     ; A separate three-entry table controls the detached fall.
```

### 82:8691

Start detached motion.

```asm
; Source    M   X   Instruction       Interpretation
82:8691   8   8   STZ $1A           ; Zero both signed velocity words.
82:8693   8   8   STZ $1B
82:8695   8   8   STZ $1C
82:8697   8   8   STZ $1D
82:8699   8   8   LDA #$04
82:869B   8   8   JSL $848F07       ; Select script 4.
82:869F   8   8   LDA #$04
82:86A1   8   8   STA $03           ; Default to the falling step.
82:86A3   8   8   LDA $3F
82:86A5   8   8   BEQ $82:86B1      ; Skip chain release if none are marked.
82:86A7   8   8   LDA #$02
82:86A9   8   8   STA $03           ; Otherwise use the forward chain-break step.
82:86AB   8   8   LDA #$02
82:86AD   8   8   STA $0B           ; Break one link every two visits.
82:86AF   8   8   STZ $10           ; Begin with pointer offset zero.
82:86B1   8   8   RTS
```

### 82:86B2

Break seven links in ascending pointer order.

```asm
; Source    M   X   Instruction       Interpretation
82:86B2   8   8   DEC $0B
82:86B4   8   8   BNE $82:86D4      ; Wait for the two-visit timer.
82:86B6   8   8   LDA #$02
82:86B8   8   8   STA $0B
82:86BA   8   8   LDY $10
82:86BC   8   8   REP #$10
82:86BE   8  16   LDX $31,Y         ; Fetch one word from +$31 plus the byte cursor.
82:86C0   8  16   INC $0002,X       ; Signal the link and reset its subordinate step.
82:86C3   8  16   STZ $0003,X
82:86C6   8  16   SEP #$10
82:86C8   8   8   INY
82:86C9   8   8   INY
82:86CA   8   8   STY $10           ; Move to the next word.
82:86CC   8   8   CPY #$0E
82:86CE   8   8   BNE $82:86D4      ; Offsets zero through 12 cover seven records.
82:86D0   8   8   LDA #$04
82:86D2   8   8   STA $03           ; Proceed to falling.
82:86D4   8   8   RTS
```

### 82:86D5

Terminate the detached fall on lost visibility or ground.

```asm
; Source    M   X   Instruction       Interpretation
82:86D5   8   8   LDA $0E
82:86D7   8   8   BEQ $82:8718      ; Check prior visibility before motion.
82:86D9   8   8   JSL $828174       ; Accelerate and integrate the head.
82:86DD   8   8   JSL $8491BE       ; Resolve terrain.
82:86E1   8   8   LDA $2B
82:86E3   8   8   BIT #$04
82:86E5   8   8   BEQ $82:871C      ; Without floor contact keep falling.
82:86E7   8   8   JSL $84A4AB       ; Request an explosion on contact.
82:86EB   8   8   STZ $27
82:86ED   8   8   LDA #$20
82:86EF   8   8   STA $2A           ; Probe 32 pixels below.
82:86F1   8   8   LDA #$F8
82:86F3   8   8   STA $29
82:86F5   8   8   JSL $8490A0       ; Probe the left side first.
82:86F9   8   8   BEQ $82:8707      ; Zero goes directly to the next probe without changing +$29.
82:86FB   8   8   CMP #$0D
82:86FD   8   8   BCC $82:8718      ; Low nonzero codes suppress the break request.
82:86FF   8   8   CMP #$34
82:8701   8   8   BEQ $82:8718      ; So does $34.
82:8703   8   8   LDA #$08
82:8705   8   8   STA $29           ; For other upper codes switch to +8.
82:8707   8   8   JSL $8490A0
82:870B   8   8   BEQ $82:8715      ; A zero second result takes the break path.
82:870D   8   8   CMP #$0D
82:870F   8   8   BCC $82:8718      ; Codes 1..12 reject.
82:8711   8   8   CMP #$34
82:8713   8   8   BEQ $82:8718      ; $34 rejects.
82:8715   8   8   JSR $89B2         ; Call the terrain-breaking helper.
82:8718   8   8   LDA #$04
82:871A   8   8   STA $01           ; Schedule head release.
82:871C   8   8   RTS
```

### 82:871D

Select one of eight attached steps.

```asm
; Source    M   X   Instruction       Interpretation
82:871D   8   8   LDX $03
82:871F   8   8   JMP ($8722,X)     ; Use +$03 as an even byte offset into the table at $82:8722.
```

### 82:8732

Arm the drill.

```asm
; Source    M   X   Instruction       Interpretation
82:8732   8   8   LDA #$02
82:8734   8   8   STA $03           ; Next step is the pre-drill wait.
82:8736   8   8   STZ $1A           ; Reset both velocity words.
82:8738   8   8   STZ $1B
82:873A   8   8   STZ $1C
82:873C   8   8   STZ $1D
82:873E   8   8   LDA #$1E
82:8740   8   8   STA $0B           ; Wait 30 visits.
82:8742   8   8   LDA #$04
82:8744   8   8   JSL $848F07       ; Load selector 4.
82:8748   8   8   RTS
```

### 82:8749

Allocate the chain after the delay.

```asm
; Source    M   X   Instruction       Interpretation
82:8749   8   8   DEC $0B
82:874B   8   8   BNE $82:8774      ; A nonzero timer takes only an animation tick.
82:874D   8   8   LDA #$04
82:874F   8   8   STA $03           ; Select descent.
82:8751   8   8   LDA #$18
82:8753   8   8   STA $2F           ; Seed the flight timer to 24.
82:8755   8   8   STZ $2C           ; Clear landing count and the long-flight indicator.
82:8757   8   8   STZ $10
82:8759   8   8   LDA #$04
82:875B   8   8   JSL $848F07       ; Restart selector 4.
82:875F   8   8   REP #$10
82:8761   8  16   JSR $88D1         ; Request seven links using 16-bit indexes.
82:8764   8  16   BMI $82:8772      ; Negative result indicates a complete set.
82:8766   8  16   LDX $0C
82:8768   8  16   STZ $0002,X       ; Failure resets carrier action and substep.
82:876B   8  16   STZ $0003,X
82:876E   8  16   STZ $02           ; Reset head action and substep too.
82:8770   8  16   STZ $03
82:8772   8  16   SEP #$10
82:8774   8   8   JSL $848EEA       ; Both outcomes finish with an animation advance.
82:8778   8   8   RTS
```

### 82:88D1

Reserve links in descending pointer order and undo partial reservations.

```asm
; Source    M   X   Instruction       Interpretation
82:88D1   8  16   LDY #$000C        ; Start with byte offset 12.
82:88D4   8  16   JSL $8282D3       ; Request a small record. The scan preserves wide Y.
82:88D8   8  16   BNE $82:8912      ; On failure leave the index at the failed offset.
82:88DA   8  16   INC $0000,X
82:88DD   8  16   LDA #$11
82:88DF   8  16   STA $000A,X       ; Assign small ID $11.
82:88E2   8  16   PHY               ; Preserve the pointer cursor while indexing by stage.
82:88E3   8  16   LDA #$00
82:88E5   8  16   XBA               ; Clear the hidden accumulator byte before the wide TAY.
82:88E6   8  16   LDA $1F7A
82:88E9   8  16   TAY
82:88EA   8  16   LDA $11
82:88EC   8  16   AND #$40
82:88EE   8  16   ORA $7F831E
82:88F2   8  16   ORA $BAC2,Y
82:88F5   8  16   STA $0011,X       ; Merge facing, staged attributes and the stage entry.
82:88F8   8  16   PLY
82:88F9   8  16   LDA $12
82:88FB   8  16   STA $0012,X       ; Copy the head order.
82:88FE   8  16   REP #$20
82:8900  16  16   LDA $05
82:8902  16  16   STA $0005,X       ; Copy integer head X.
82:8905  16  16   LDA $08
82:8907  16  16   STA $0008,X       ; Copy integer head Y.
82:890A  16  16   SEP #$20
82:890C   8  16   STX $31,Y         ; Store the address at +$31 plus Y.
82:890E   8  16   DEY
82:890F   8  16   DEY
82:8910   8  16   BPL $82:88D4      ; Repeat for offsets 12,10,8,6,4,2,0.
82:8912   8  16   TYA
82:8913   8  16   STA $3F           ; Store Y low byte at head +$3F. Success gives $FE. Failure gives the unallocated even offset.
82:8915   8  16   BMI $82:8928      ; A complete set returns with N set.
82:8917   8  16   STZ $003F         ; This is absolute $003F, not direct-page +$3F. Partial failure can leave the failed offset in the head.
82:891A   8  16   CPY #$000C
82:891D   8  16   BEQ $82:8928      ; When Y reaches 12 no earlier reservations remain.
82:891F   8  16   INY
82:8920   8  16   INY
82:8921   8  16   LDX $31,Y         ; Reload a previously assigned pointer.
82:8923   8  16   STZ $0000,X       ; Clear that small slot's low activity byte only.
82:8926   8  16   BRA $82:891A      ; Continue rollback until CPY reports equality.
```

### 82:8928

Return the link result in N.

```asm
; Source    M   X   Instruction       Interpretation
82:8928   8  16   RTS               ; Negative on complete allocation. Final CPY sets N clear on failure.
```

### 82:8779

Descend with the drill.

```asm
; Source    M   X   Instruction       Interpretation
82:8779   8   8   JSL $828174       ; Apply acceleration before checking flight duration.
82:877D   8   8   LDA $2F
82:877F   8   8   BPL $82:8786      ; A nonnegative timer takes the countdown path.
82:8781   8   8   JSR $88B0         ; After expiry pull the carrier down too.
82:8784   8   8   BRA $82:8792      ; Join terrain resolution.
```

### 82:8786

Clamp the first long descent and respond to a landing.

```asm
; Source    M   X   Instruction       Interpretation
82:8786   8   8   DEC $2F
82:8788   8   8   BNE $82:8792      ; A remaining flight count skips the transition.
82:878A   8   8   DEC $2F           ; Move zero to $FF.
82:878C   8   8   INC $10           ; Remember long flight.
82:878E   8   8   STZ $1C           ; Clear vertical speed on the transition.
82:8790   8   8   STZ $1D
82:8792   8   8   JSL $8491BE       ; Resolve head terrain.
82:8796   8   8   LDA $2B
82:8798   8   8   BIT #$04
82:879A   8   8   BEQ $82:87AD      ; No support jumps to chain positioning.
82:879C   8   8   LDA #$06
82:879E   8   8   STA $03           ; Select repeated landing step 6.
82:87A0   8   8   LDA #$1E
82:87A2   8   8   JSL $84A333       ; Request the shared impact response.
82:87A6   8   8   LDA #$10
82:87A8   8   8   STA $0B           ; Set a 16-visit window.
82:87AA   8   8   JSR $89B2         ; Call the terrain change routine.
82:87AD   8   8   JMP $8929         ; Refresh chain positions.
```

### 82:87B0

Limit repeated landing checks.

```asm
; Source    M   X   Instruction       Interpretation
82:87B0   8   8   DEC $0B
82:87B2   8   8   BEQ $82:87EE      ; Window expiry ends this cycle.
82:87B4   8   8   JSL $828174
82:87B8   8   8   LDA $2F
82:87BA   8   8   BPL $82:87BF      ; A negative flight timer enables carrier displacement.
82:87BC   8   8   JSR $88B0
82:87BF   8   8   DEC $2F
82:87C1   8   8   BNE $82:87CB      ; If countdown reaches zero, mark long flight and reset vertical speed.
82:87C3   8   8   DEC $2F
82:87C5   8   8   INC $10
82:87C7   8   8   STZ $1C
82:87C9   8   8   STZ $1D
82:87CB   8   8   JSL $8491BE
82:87CF   8   8   LDA $2B
82:87D1   8   8   BIT #$04
82:87D3   8   8   BEQ $82:8803      ; No contact continues chain positioning.
82:87D5   8   8   LDX $2C
82:87D7   8   8   INX
82:87D8   8   8   STX $2C           ; Increment the landing counter.
82:87DA   8   8   CPX #$03
82:87DC   8   8   BCS $82:87EE      ; The third observed landing in this step ends the cycle without sampling.
82:87DE   8   8   JSL $849086       ; For counts 1 or 2 sample a low nibble.
82:87E2   8   8   AND #$0F
82:87E4   8   8   CMP $C10A,X       ; Use thresholds 6 and 14 at $86:C10B..C10C.
82:87E7   8   8   BCC $82:87EE      ; Below threshold ends the cycle.
82:87E9   8   8   LDA #$04
82:87EB   8   8   STA $03           ; Otherwise return to descent.
82:87ED   8   8   RTS
```

### 82:87EE

Send the optional negative carrier signal.

```asm
; Source    M   X   Instruction       Interpretation
82:87EE   8   8   LDA #$08
82:87F0   8   8   STA $03           ; Begin the retraction wait.
82:87F2   8   8   LDA #$1E
82:87F4   8   8   STA $0B           ; Reload 30 visits.
82:87F6   8   8   LDA $10
82:87F8   8   8   BEQ $82:8803      ; No long flight skips the carrier write.
82:87FA   8   8   REP #$10
82:87FC   8  16   LDX $0C
82:87FE   8  16   DEC $0037,X       ; With byte A, decrement only carrier +$37. Zero becomes $FF.
82:8801   8  16   SEP #$10
82:8803   8   8   JMP $8929         ; Position the links.
```

### 82:8806

Request carrier ascent after the wait.

```asm
; Source    M   X   Instruction       Interpretation
82:8806   8   8   DEC $0B
82:8808   8   8   BNE $82:8821      ; A nonzero counter defers ascent.
82:880A   8   8   LDA #$0A
82:880C   8   8   STA $03           ; Select retraction.
82:880E   8   8   LDA #$00
82:8810   8   8   STA $1C
82:8812   8   8   LDA #$02
82:8814   8   8   STA $1D           ; Set upward velocity to two pixels per visit.
82:8816   8   8   REP #$10
82:8818   8  16   LDX $0C
82:881A   8  16   LDA #$01
82:881C   8  16   STA $0037,X       ; Send byte one to carrier +$37.
82:881F   8  16   SEP #$10
82:8821   8   8   RTS
```

### 82:8822

Detect crossing above the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:8822   8   8   JSL $82825D       ; Integrate upward motion.
82:8826   8   8   REP #$30          ; Widen A and indexes for the comparison and both following writes.
82:8828  16  16   LDX $0C
82:882A  16  16   LDA $08
82:882C  16  16   CMP $0008,X
82:882F  16  16   BCS $82:883C      ; Head Y at or below carrier height keeps the chain.
82:8831  16  16   DEC $0037,X       ; This decrement spans body +$37..38, unlike the earlier byte decrement.
82:8834  16  16   LDA #$000C
82:8837  16  16   STA $03           ; STA writes word $000C across head +$03 and +$04, clearing the horizontal fraction.
82:8839  16  16   JMP $8995         ; Release the links.
```

### 82:883C

Keep the chain during retraction.

```asm
; Source    M   X   Instruction       Interpretation
82:883C  16  16   SEP #$30
82:883E   8   8   JMP $8929         ; Continue to link interpolation with byte widths.
```

### 82:8841

Hold the reattached head.

```asm
; Source    M   X   Instruction       Interpretation
82:8841   8   8   REP #$30
82:8843  16  16   LDX $0C
82:8845  16  16   LDA $0008,X       ; Read carrier integer Y through the backlink.
82:8848  16  16   DEC A
82:8849  16  16   STA $08           ; Store one pixel above it. The Y fraction is untouched.
82:884B  16  16   SEP #$30
82:884D   8   8   RTS
```

### 82:884E

Select extended death cleanup.

```asm
; Source    M   X   Instruction       Interpretation
82:884E   8   8   LDX $2C
82:8850   8   8   JMP ($8853,X)     ; Three local words indexed by +$2C.
```

### 82:8859

Begin reverse breakup.

```asm
; Source    M   X   Instruction       Interpretation
82:8859   8   8   LDA #$02
82:885B   8   8   STA $2C
82:885D   8   8   JSL $84A4AB       ; Request one explosion.
82:8861   8   8   LDA #$02
82:8863   8   8   STA $0B           ; Set the two-visit interval.
82:8865   8   8   LDA #$0C
82:8867   8   8   STA $10           ; Start at pointer offset 12.
82:8869   8   8   RTS
```

### 82:886A

Break links in reverse order and conditionally request carrier death.

```asm
; Source    M   X   Instruction       Interpretation
82:886A   8   8   DEC $0B
82:886C   8   8   BNE $82:889F      ; Wait for the interval.
82:886E   8   8   LDA #$02
82:8870   8   8   STA $0B
82:8872   8   8   LDY $10
82:8874   8   8   REP #$10
82:8876   8  16   LDX $31,Y         ; Use the descending word cursor.
82:8878   8  16   INC $0002,X       ; Increment the small link's step and reset its subordinate step.
82:887B   8  16   STZ $0003,X
82:887E   8  16   SEP #$10
82:8880   8   8   DEY
82:8881   8   8   DEY
82:8882   8   8   STY $10
82:8884   8   8   BPL $82:889F      ; Repeat until the cursor goes negative.
82:8886   8   8   LDA $2A
82:8888   8   8   CMP #$7F
82:888A   8   8   BEQ $82:8897      ; Skip the carrier request if the carrier already marked the head $7F.
82:888C   8   8   REP #$10
82:888E   8  16   LDX $0C
82:8890   8  16   LDA #$06
82:8892   8  16   STA $0002,X       ; Otherwise request carrier destruction.
82:8895   8  16   SEP #$10
82:8897   8   8   LDA #$04
82:8899   8   8   STA $2C           ; Advance the cleanup state.
82:889B   8   8   LDA #$1E
82:889D   8   8   STA $0B           ; Delay final release by 30 visits.
82:889F   8   8   RTS
```

### 82:88A0

Finish extended head death.

```asm
; Source    M   X   Instruction       Interpretation
82:88A0   8   8   DEC $0B
82:88A2   8   8   BNE $82:88A8      ; Remain until delay expiry.
82:88A4   8   8   LDA #$04
82:88A6   8   8   STA $01           ; Schedule release on the next lifetime dispatch.
82:88A8   8   8   RTS
```

### 82:88A9

Release the head and remaining links.

```asm
; Source    M   X   Instruction       Interpretation
82:88A9   8   8   JSL $8283A3       ; Clear the hostile slot header.
82:88AD   8   8   JMP $8995         ; Tail-call chain release.
```

### 82:8995

Clear linked records when the chain flag is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
82:8995   8   8   REP #$30          ; Shown after hostile cleanup with byte registers. Retraction enters M16/X16. REP makes the remainder identical.
82:8997  16  16   LDA $3F
82:8999  16  16   AND #$00FF
82:899C  16  16   BEQ $82:89AD      ; A zero marker skips all slot writes.
82:899E  16  16   LDY #$000C        ; Traverse the seven words from offset 12 down to zero.
82:89A1  16  16   LDX $31,Y
82:89A3  16  16   STZ $0000,X       ; Clear the two-byte header.
82:89A6  16  16   STZ $0002,X       ; Also clear the two-byte step word.
82:89A9  16  16   DEY
82:89AA  16  16   DEY
82:89AB  16  16   BPL $82:89A1      ; Continue until the cursor is negative.
82:89AD  16  16   SEP #$30
82:89AF   8   8   STZ $3F           ; Reset head +$3F in byte mode.
82:89B1   8   8   RTS
```

## Sources

- `docs/enemies/native/crusher-source.json`
- `docs/enemies/common-enemy-roster.md`
- `docs/parity/x1-intro/README.md`
- `docs/parity/x1-intro/object-palettes.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel`
- `XSharp.Enemies.X1/Enemies/Functional/Crusher.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherParts.cs`
- `XSharp.Tests/CrusherMotionTests.cs`
- `XSharp.Tests/CrusherIntegrationTests.cs`

## Open questions

- Static review of the pinned USA 1.0 image, independent of Rev 1 captures. No emulator, managed suite, stage timing or rendering validation. The two-carrier admission check counts other matching records before any head is created. The original head-allocation call has no explicit failure guard here. XSharp tests pool capacity separately.
- Subtype bit $40 is clear for every packaged row. Crusher.cs supplies that bit to CrusherMotion, which reuses initialRight on patrol reentry. A restart with +$33 bit 6 set is a conditional divergence, not an observed movie mismatch.
- CrusherMotion.FindDiggable returns false for rejected or exhausted scans. The native failure exit inherits Z from the saved Y word. The exceptional Y=0 case is unproven in these placements. Runtime consequences of a partial chain allocation and the reattachment fraction write also need slot traces.
- The cited source receipt covers terrain replacement and chain interpolation separately. This note follows the producer, dispatch and lifecycle, without claiming dynamic proof of every terrain write, pickup, child presentation or external service.
