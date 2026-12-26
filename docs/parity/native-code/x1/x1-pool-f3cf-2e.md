# X1 — Stage 05 two-channel window controller

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. The type 1 directory at $80:F3CF selects $80:F531 through $80:F42B and reaches $87:F110. Both raw stage $05 records have parameter zero. Event 36 at $85:92B7 is (1264,640), and event 47 at $85:930C is (1904,640). Both have packed flags four. Their five-byte markers begin at $7E:FAB6 and $7E:FAED. The packaged events match. Neither coordinate appears as an explicit entity origin in the package's entity list. Its separate type 3 rows numbered $2E belong to another dispatch table. Both type 1 markers select the same fixed region with top and bottom Y 562 and 651 and X edges 1408 and 1919. Neither marker position controls these edges. A peer with the same ID and parameter causes the currently initializing slot to drop out. Two simultaneous new duplicates can therefore leave the later slot alive in ascending scan order. The first accepted update selects a channel and immediately computes the region. The second publishes layer settings, then the third and subsequent calls require player X in [1232,2080). No local countdown gates these phases. With a negative parameter the controller instead observes Y only while player X is below 1024. Y bands [1008,1200), [1264,1456) and [1520,65536) attempt to allocate child parameters four, six and eight on entry. The intervening bands and Y below 1008 write phase six to the current link. Failed allocation preserves the link and does not retry until a band change. A child at a later slot can run in this sweep. An earlier slot has already passed. The normal absolute tables use DBR $86, consistent with startup at $80:801B. The two MVN instructions restore DBR after their copies. Control dispatch uses M8/X8, while a retained phase-four call can return M16. The next REP normalizes the projection path. $87:F110 maps to file $03F110. In test_x1_eagle_windows, stage $05 rows 36 and 47 both use offset zero. A later copy of that parameter releases its own claim, returning from the bridge with M8/X16. The live region, natural range release and tested supervisor calls return M8/X8. On the third visit, 1231 or 2080 releases the claim and 1232 or 2079 retains it. The ordinary NMI publisher at $80:83D9 uses channels 7 and 6, direct mode zero to $2128/$2129, lists $00:0AD2 and $00:0ADD. A seeded busy bit six selects channels 5 and 4 to $2126/$2127 at $00:0AE8 and $00:0AF3 even when bit seven was set as well. The first pair and the $2F indirect channel can be published together with $420C=$C8. A controlled upward crossing starts with checkpoint 0 and the $80:DDF1 camera. Locks 4 and 18 request top zero and bottom 799. The horizontal scan at (992,736) misses row 36. The upward step from Y=673 to 672 at X=1280 admits it into $1988. With player X=1408 the projected edges are 128 and 255. At camera Y=512 the run lengths are 50 outside, 89 inside and 85 outside. At Y=562 the first count is zero. At Y=435 the 127 split inserts a zero before the requested interior. Y=650 produces one outside line and a zero. At Y=651 the negative top becomes one but the bottom becomes zero. The byte subtraction writes $FF, which requests one value on each of 127 lines in direct mode. That needs more than the allocated 11 bytes. Both the working list and the published copy show these count bytes. No transfer beyond the list is simulated. Data receipts cover $86:E1F5..E262 (file $0361F5..036262) under three distinct conditions. The stage markers consume geometry offset zero. A deliberately seeded negative selector reads five Y thresholds and produces child offsets four, six and eight. The ordinary sweep reaches a later child immediately. Offsets two and ten were tested only by seeding individual regions without a supervisor. All six offsets were observed in word reads of the six arrays.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$00 | 1 | Slot activity. Freshly admitted markers and linked regions become positive and require the ordinary sweep. | `80:DDA0`, `80:D363`, `80:D38C`, `87:F11C`, `87:F37A` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$01 | 1 | Ordinary region uses even offsets 0, 2, 4 and 6. A supervisor uses zero for first entry and one afterwards. | `87:F117`, `87:F16A`, `87:F1C6`, `87:F20F`, `87:F213`, `87:F249` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$04 | 1 | Supervisor's current even Y-band index or the first-call sentinel $FF. | `87:F217`, `87:F219`, `87:F36E` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$05 | 2 | Placement X. A supervisor reuses the low byte for the previous band. A region uses its table for geometry. | `80:DD96`, `80:DD9D`, `87:F21B`, `87:F220` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$08 | 2 | Placement Y, unused in the region's table-based projection. | `80:DD7E`, `80:DD84` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$0A | 1 | ID $2E doubles to $5C in the $F3CF directory. Peer search uses this ID before comparing the parameter. | `80:DD8A`, `80:D36B`, `80:D392`, `84:A24C`, `87:F37F` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$0B | 1 | Bit seven selects the supervisor. Otherwise the full byte is a raw offset into six word arrays. Offsets zero, four, six and eight have verified producers here. | `80:DD90`, `87:F110`, `87:F122`, `87:F15B`, `87:F1DF`, `87:F385` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$0C | 2 | Placed region holds the bank $7E marker offset. Supervisor stores a child slot address only on successful allocation. Phase six bypasses marker release. | `80:DDA7`, `82:838B`, `87:F245`, `87:F388`, `87:F1FD` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$0E | 1 | Sweep clears the high presentation bit on dispatch. Positive records can take a separate presentation path in a restricted sweep. | `80:D369`, `80:D39B` |
| Type 1 slot at $1928 + $20*i, i = 0 through 30 | +$10 | 1 | Channel mask $40 or $80. The word BIT at +$0F inspects bit six of this byte through V. | `87:F19B`, `87:F1AE`, `87:F255`, `87:F39B`, `87:F3BA` |
| WRAM mirror | $0000 | 8 | Four absolute scratch words for top, bottom, left and right. The peer search uses the same address as a variable-size pointer list, and allocation preserves a parameter byte there. | `87:F127`, `87:F12D`, `87:F133`, `87:F139`, `84:A253`, `87:F371` |
| WRAM mirror | $000A | 1 | Current starting or ending row, reduced to a byte after subtracting the 16-bit camera Y. | `87:F298`, `87:F2EF`, `87:F2FC` |
| WRAM mirror | $000C | 4 | Right then left clipped edge, both stored as words. These are absolute addresses, distinct from the record's +$0C. | `87:F271`, `87:F288`, `87:F2FF`, `87:F305` |
| WRAM mirror | $00C0 | 2 | Layer-control shadows set to $13 and $10 and restored to $17 and zero on either release. | `87:F1CA`, `87:F1CF`, `87:F38F`, `87:F392` |
| WRAM mirror | $00C6 | 2 | Window-selection shadows cleared during channel setup. | `87:F1A3`, `87:F1A9` |
| WRAM mirror | $00C8 | 1 | Selection shadow mirrored to $2125. The per-channel OR and clear masks are asymmetric. | `87:F1B4`, `87:F1BA`, `87:F3B1`, `87:F3B7` |
| WRAM mirror | $00C9 | 2 | Control shadows $12 and $41 during phase two, both cleared at release. | `87:F1D4`, `87:F1D9`, `87:F395`, `87:F398` |
| WRAM mirror | $0AA1 | 28 | Two 14-byte control pairs. Each pair is copied together and deactivated by zeroing the start of each seven-byte entry. | `87:F17D`, `87:F193`, `87:F39F`, `87:F3A2`, `87:F3A9`, `87:F3AC` |
| WRAM mirror | $0B22 | 44 | Two pairs of eleven-byte run lists. Each pair advances by two bytes per run, count followed by edge. A zero count ends each list. | `87:F251`, `87:F253`, `87:F259`, `87:F25B`, `87:F2F2`, `87:F302`, `87:F351`, `87:F356` |
| WRAM mirror | $0BAD | 2 | Unsigned player X for the region lifetime and the separate supervisor gate. | `87:F1E1`, `87:F204` |
| WRAM mirror | $0BB0 | 2 | Integer player Y selects one of six supervisor bands. | `87:F35E` |
| WRAM mirror | $1E4D | 2 | Current camera X, subtracted from both horizontal bounds. | `87:F261`, `87:F278` |
| WRAM mirror | $1E50 | 2 | Current camera Y, subtracted from both vertical bounds. | `87:F28F`, `87:F2E1` |
| WRAM mirror | $1F17 | 1 | Nonzero selects the restricted small-record sweep. | `80:D293`, `80:D296` |
| WRAM mirror | $1F2C | 1 | Channel occupancy bits six and seven. Only bit six is tested at acquisition. | `87:F16C`, `87:F19D`, `87:F3BC` |
| Assumed DBR $86 | $E211 | 12 | Top Y in words. Values in increasing offset order are $0232, $0382, $0442, $0542, $0642, $0442. | `87:F124` |
| Assumed DBR $86 | $E21D | 12 | Bottom Y in words. Values in increasing offset order are $028B, $03BB, $047B, $057B, $067B, $047B. | `87:F12A` |
| Assumed DBR $86 | $E229 | 12 | Left X in words. Values in increasing offset order are $0580, $0C94, $0334, $0334, $0334, $0394. | `87:F130` |
| Assumed DBR $86 | $E235 | 12 | Right X in words. Values in increasing offset order are $077F, $0DDE, $037E, $037E, $037E, $03DE. | `87:F136` |
| Assumed DBR $86 | $E241 | 12 | Inclusive player X minimum in words. Values in increasing offset order are $04D0, $0BC0, $0001, $0001, $0001, $0180. | `87:F1E4` |
| Assumed DBR $86 | $E24D | 12 | Exclusive player X maximum in words. Values in increasing offset order are $0820, $0E20, $1F00, $1F00, $1F00, $0410. | `87:F1E9` |
| Assumed DBR $86 | $E259 | 10 | Supervisor Y thresholds in words. Values in increasing offset order are $03F0, $04B0, $04F0, $05B0, $05F0. | `87:F361` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F42B` | `31 F5` | `80` | `80:F531` | `80:D36F` | Selector $2E doubled to $5C chooses this bank $80 word in table $F3CF. |
| `80:F42B` | `31 F5` | `80` | `80:F531` | `80:D396` | Selector $2E doubled to $5C chooses this bank $80 word in table $F3CF. |
| `80:F532` | `10 F1 87` | encoded | `87:F110` | `80:F531` | The three-byte JSL operand contains the controller address, including its program bank. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted small-slot loop. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary small-slot loop. |
| `87:F115` | `02 F2` | `87` | `87:F202` | `87:F114` | Signed parameter selects the supervisor in bank $87. |
| `87:F140` | `48 F1` | `87` | `87:F148` | `87:F119` | Phase 0 checks for duplicates and chooses a channel. |
| `87:F142` | `C4 F1` | `87` | `87:F1C4` | `87:F119` | Phase 2 publishes the display settings. |
| `87:F144` | `DD F1` | `87` | `87:F1DD` | `87:F119` | Phase 4 checks the player's X range. |
| `87:F146` | `FA F1` | `87` | `87:F1FA` | `87:F119` | Phase 6 is the linked release route. |
| `87:F13D` | `4F F2` | `87` | `87:F24F` | `87:F13C` | Construct screen-relative control runs. |
| `87:F149` | `3A A2 84` | encoded | `84:A23A` | `87:F148` | Collect records in this pool with a matching ID. |
| `87:F162` | `87 83 82` | encoded | `82:8387` | `87:F161` | Reject the duplicate and reopen its marker. |
| `87:F1F1` | `8D F3` | `87` | `87:F38D` | `87:F1F0` | Release the channel on an out-of-range update. |
| `87:F1F4` | `87 83 82` | encoded | `82:8387` | `87:F1F3` | Retire with placement release. |
| `87:F1FB` | `8D F3` | `87` | `87:F38D` | `87:F1FA` | Release the channel on an explicit phase-six update. |
| `87:F1FE` | `98 83 82` | encoded | `82:8398` | `87:F1FD` | Retire without touching the marker. |
| `87:F21E` | `5A F3` | `87` | `87:F35A` | `87:F21D` | Find the first greater Y threshold. |
| `87:F228` | `43 F2` | `87` | `87:F243` | `87:F224` | Band 0 requests release. |
| `87:F22A` | `34 F2` | `87` | `87:F234` | `87:F224` | Band 2 requests parameter 4. |
| `87:F22C` | `43 F2` | `87` | `87:F243` | `87:F224` | Band 4 requests release. |
| `87:F22E` | `39 F2` | `87` | `87:F239` | `87:F224` | Band 6 requests parameter 6. |
| `87:F230` | `43 F2` | `87` | `87:F243` | `87:F224` | Band 8 requests release. |
| `87:F232` | `3E F2` | `87` | `87:F23E` | `87:F224` | Band 10 requests parameter 8. |
| `87:F237` | `71 F3` | `87` | `87:F371` | `87:F236` | Attempt to create a region with parameter 4. |
| `87:F23C` | `71 F3` | `87` | `87:F371` | `87:F23B` | Attempt to create a region with parameter 6. |
| `87:F241` | `71 F3` | `87` | `87:F371` | `87:F240` | Attempt to create a region with parameter 8. |
| `87:F26F` | `4F F3` | `87` | `87:F34F` | `87:F26E` | Terminate after horizontal rejection on the right. |
| `87:F27E` | `4F F3` | `87` | `87:F34F` | `87:F27D` | Terminate after horizontal rejection on the left. |
| `87:F375` | `D3 82 82` | encoded | `82:82D3` | `87:F374` | Find a free 32-byte slot, requiring a zero first word. |
| `82:82B3` | `D3 82` | `82` | `82:82D3` | `82:82AE` | Family one uses the same free-slot search as the linked supervisor. |
| `85:82CC` | `A8 91` | `85` | `85:91A8` | `80:DB9D` | Stage $05 begins at $85:91A8. Its 106 records end before stage $06 at $85:94D4. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Type-specific free-slot selection. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:E1F5` | `0361F5` | `87:F17D` | 14 | 1 | 1 | 14 | First channel pair to $0AA1..0AAE from a real marker. |
| `86:E203` | `036203` | `87:F193` | 14 | 1 | 1 | 14 | Second pair to $0AAF..0ABC from a real marker with the first owner bit seeded. |
| `86:E211` | `036211` | `87:F124` | 6 | 2 | 2 | 12 | Top Y. Byte offset zero is placed, four through eight use the artificial supervisor and two and ten are isolated controls. |
| `86:E21D` | `03621D` | `87:F12A` | 6 | 2 | 2 | 12 | Bottom Y. Byte offset zero is placed, four through eight use the artificial supervisor and two and ten are isolated controls. |
| `86:E229` | `036229` | `87:F130` | 6 | 2 | 2 | 12 | Left X. Byte offset zero is placed, four through eight use the artificial supervisor and two and ten are isolated controls. |
| `86:E235` | `036235` | `87:F136` | 6 | 2 | 2 | 12 | Right X. Byte offset zero is placed, four through eight use the artificial supervisor and two and ten are isolated controls. |
| `86:E241` | `036241` | `87:F1E4` | 6 | 2 | 2 | 12 | Inclusive player X minimum. Byte offset zero is placed, four through eight use the artificial supervisor and two and ten are isolated controls. |
| `86:E24D` | `03624D` | `87:F1E9` | 6 | 2 | 2 | 12 | Exclusive player X maximum. Byte offset zero is placed, four through eight use the artificial supervisor and two and ten are isolated controls. |
| `86:E259` | `036259` | `87:F361` | 5 | 2 | 2 | 10 | All five word thresholds consumed by the isolated negative-parameter path with X below 1024. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F531

Call the controller through its bank $80 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F531   8   8   JSL $87F110       ; The long operand selects $87:F110 with D pointing at the selected slot.
80:F535   8   8   RTS               ; Return to the pool sweep.
```

### 80:D293

Choose the small-slot sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Check $1F17. Zero selects the usual loop.
80:D296   8   8   BEQ $80:D29D
80:D298   8   8   JSR $D380         ; Nonzero selects the restricted loop.
80:D29B   8   8   BRA $80:D2A0      ; The ordinary pass is skipped on that route.
```

### 80:D29D

Run the normal sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Visit all active small records in ascending order.
```

### 80:D35B

Dispatch the 31 small records in the regular pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; The first direct page is $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Force both byte widths on each iteration.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip zero activity.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the presentation bit before dispatch.
80:D36B   8   8   LDA $0A           ; Read the family-local selector.
80:D36D   8   8   ASL A             ; Multiply the ID by two in byte mode.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The word at $80:F42B is used for ID $2E.
80:D372   8   8   REP #$21          ; Set M16 and clear carry. A handler can already have returned with M16.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Step $20 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop at $1D08 exclusive.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted pass dispatches negative activity through the same table.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30          ; Start in byte mode even if the previous record returned with wide indexes.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Empty slot.
80:D38C   8   8   BPL $80:D39B      ; Positive activity bypasses the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A             ; Double the same local selector.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; The bridge and long-call target are unchanged.
80:D399   8   8   BRA $80:D3A3      ; Continue with the next slot.
```

### 80:D39B

Restricted positive records can still receive the presentation call.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Nonnegative +$0E bypasses the shared call.
80:D39F   8   8   JSL $8280B4       ; No controller state is dispatched on this path.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Use the same stride and endpoint.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 87:F110

Choose a body from the parameter sign before any state lookup.

```asm
; Source    M   X   Instruction       Interpretation
87:F110   8   8   LDA $0B           ; Load the signed parameter byte.
87:F112   8   8   BPL $87:F117      ; Values below $80 use the region controller.
87:F114   8   8   JMP $F202         ; Bit seven selects a linked supervisor. It has its own state and exits.
```

### 87:F117

Call a region phase and recheck activity before producing any output.

```asm
; Source    M   X   Instruction       Interpretation
87:F117   8   8   LDX $01           ; The phase byte is already an offset.
87:F119   8   8   JSR ($F140,X)     ; Use the bank $87 word at $F140 plus phase. This listing follows an M8 return, including retirement.
87:F11C   8   8   LDA $00           ; The live phase-four path instead returns with M16. This load then reads +$00 and +$01 together and the following branch is still the same length.
87:F11E   8   8   BEQ $87:F13F      ; Retirement clears both bytes. The duplicate-rejection path can leave X16 here and still takes the early exit.
```

### 87:F120

Stage four parameter-indexed world limits in absolute scratch.

```asm
; Source    M   X   Instruction       Interpretation
87:F120   8   8   REP #$20          ; The surviving paths have X8. Force M16 before loading the four words.
87:F122  16   8   LDX $0B           ; Use the parameter directly, without doubling or checking the offset.
87:F124  16   8   LDA $E211,X       ; Top Y word, DBR $86.
87:F127  16   8   STA $0000
87:F12A  16   8   LDA $E21D,X       ; Bottom Y word.
87:F12D  16   8   STA $0002
87:F130  16   8   LDA $E229,X       ; Left X word.
87:F133  16   8   STA $0004
87:F136  16   8   LDA $E235,X       ; Right X word.
87:F139  16   8   STA $0006
87:F13C  16   8   JSR $F24F         ; Compute the camera-relative bounds on the same update as admission or phase advancement.
87:F13F  16   8   RTL               ; Return also serves retired records.
```

### 87:F148

Reject a second region with the same parameter.

```asm
; Source    M   X   Instruction       Interpretation
87:F148   8   8   JSL $84A23A       ; Collect other occupied ID $2E slot addresses as packed words.
87:F14C   8   8   TYA               ; Y is the byte length of the list, excluding this record.
87:F14D   8   8   BEQ $87:F166      ; No peers permits setup.
87:F14F   8   8   REP #$10
87:F151   8  16   DEY               ; Walk back by two bytes per candidate.
87:F152   8  16   DEY
87:F153   8  16   BMI $87:F166      ; After the first word is exhausted continue to initialization.
87:F155   8  16   LDX $0000,Y
87:F158   8  16   LDA $000B,X       ; Read the peer's parameter with M8 and X16.
87:F15B   8  16   CMP $0B
87:F15D   8  16   BNE $87:F151      ; Continue on a parameter mismatch.
87:F15F   8  16   SEP #$10
87:F161   8   8   JSL $828387       ; A match retires this slot and releases its marker. The shared helper leaves X16.
87:F165   8   8   RTS               ; The outer activity test suppresses further work.
```

### 87:F166

Advance to phase 2 and choose the first channel when bit six is free.

```asm
; Source    M   X   Instruction       Interpretation
87:F166   8   8   SEP #$10          ; Normalize index width for either exit from the peer scan.
87:F168   8   8   LDA #$02
87:F16A   8   8   STA $01           ; Advance before setting up the channel.
87:F16C   8   8   BIT $1F2C
87:F16F   8   8   BVS $87:F187      ; BIT tests V, so bit six alone routes to the second channel.
87:F171   8   8   REP #$30          ; The block move uses wide X, Y and A.
87:F173  16  16   PHB
87:F174  16  16   LDX #$E1F5
87:F177  16  16   LDY #$0AA1
87:F17A  16  16   LDA #$000D        ; MVN copies A plus one bytes.
87:F17D  16  16   MVN $86,$00       ; Copy 14 control bytes from $86:E1F5 to $00:0AA1. The instruction's destination byte is $00.
87:F180  16  16   PLB               ; Restore the prior DBR after the move.
87:F181  16  16   SEP #$30
87:F183   8   8   LDA #$40          ; Select occupancy mask $40.
87:F185   8   8   BRA $87:F19B      ; Join common setup.
```

### 87:F187

Initialize the alternative channel and combine the selected masks.

```asm
; Source    M   X   Instruction       Interpretation
87:F187   8   8   REP #$30          ; There is no independent test for an occupied second channel here.
87:F189  16  16   PHB
87:F18A  16  16   LDX #$E203
87:F18D  16  16   LDY #$0AAF
87:F190  16  16   LDA #$000D
87:F193  16  16   MVN $86,$00       ; Copy 14 control bytes from $86:E203 to $00:0AAF.
87:F196  16  16   PLB               ; Restore DBR.
87:F197  16  16   SEP #$30
87:F199   8   8   LDA #$80          ; Select mask $80.
87:F19B   8   8   STA $10           ; Keep the selected bit in the slot.
87:F19D   8   8   TSB $1F2C         ; Set that bit in shared $1F2C without clearing its neighbors.
87:F1A0   8   8   STZ $2123         ; Clear $2123 and $2124 and both corresponding shadows.
87:F1A3   8   8   STZ $00C6
87:F1A6   8   8   STZ $2124
87:F1A9   8   8   STZ $00C7
87:F1AC   8   8   LDA #$80
87:F1AE   8   8   BIT $10           ; Bit six of the channel byte retains A = $80.
87:F1B0   8   8   BVS $87:F1B4
87:F1B2   8   8   LDA #$20          ; Otherwise choose $20.
87:F1B4   8   8   TSB $00C8         ; Merge the mask with existing shadow bits.
87:F1B7   8   8   LDA $00C8
87:F1BA   8   8   STA $2125         ; Publish the combined value.
87:F1BD   8   8   STZ $212A         ; Clear both window logic registers.
87:F1C0   8   8   STZ $212B
87:F1C3   8   8   RTS
```

### 87:F1C4

Publish layer and color-control shadows one eligible call after setup.

```asm
; Source    M   X   Instruction       Interpretation
87:F1C4   8   8   LDA #$04
87:F1C6   8   8   STA $01           ; Change to phase four. This update still builds the region.
87:F1C8   8   8   LDA #$13
87:F1CA   8   8   STA $00C0         ; Write $13, $10, $12 and $41 to $00C0, $00C1, $00C9 and $00CA respectively.
87:F1CD   8   8   LDA #$10
87:F1CF   8   8   STA $00C1
87:F1D2   8   8   LDA #$12
87:F1D4   8   8   STA $00C9
87:F1D7   8   8   LDA #$41
87:F1D9   8   8   STA $00CA         ; The player range check begins on the next eligible call.
87:F1DC   8   8   RTS
```

### 87:F1DD

Keep a phase-four region only inside its half-open player X range.

```asm
; Source    M   X   Instruction       Interpretation
87:F1DD   8   8   REP #$20
87:F1DF  16   8   LDX $0B           ; Use the same raw region offset as for the projection.
87:F1E1  16   8   LDA $0BAD
87:F1E4  16   8   CMP $E241,X       ; Compare unsigned integer player X to the inclusive lower bound.
87:F1E7  16   8   BCC $87:F1EE      ; Below it, release the channel and retire.
87:F1E9  16   8   CMP $E24D,X
87:F1EC  16   8   BCC $87:F1F9      ; Strictly below the upper bound survives. Equality retires. The surviving path returns with M16.
87:F1EE  16   8   SEP #$20
87:F1F0   8   8   JSR $F38D         ; Relinquish this channel.
87:F1F3   8   8   JSL $828387       ; Release the marker if present and clear the record.
87:F1F7   8   8   SEP #$10          ; Restore X8 after the shared retirement helper.
87:F1F9   8   8   RTS
```

### 87:F1FA

Handle a supervisor-requested release.

```asm
; Source    M   X   Instruction       Interpretation
87:F1FA   8   8   JSR $F38D         ; Release the channel.
87:F1FD   8   8   JSL $828398       ; Clear this record without following +$0C as a placement pointer.
87:F201   8   8   RTS
```

### 87:F202

Gate the signed-parameter supervisor by integer player X.

```asm
; Source    M   X   Instruction       Interpretation
87:F202   8   8   REP #$20
87:F204  16   8   LDA $0BAD
87:F207  16   8   CMP #$0400        ; Compare unsigned X with 1024.
87:F20A  16   8   SEP #$20
87:F20C   8   8   BCC $87:F20F      ; Below 1024, proceed to the band comparison.
87:F20E   8   8   RTL               ; At or above 1024, keep all current fields unchanged and return.
```

### 87:F20F

Trigger an action only on an observed band change.

```asm
; Source    M   X   Instruction       Interpretation
87:F20F   8   8   LDX $01
87:F211   8   8   BNE $87:F219      ; A nonzero initialization byte skips the sentinel.
87:F213   8   8   INC $01           ; Increment the supervisor state once.
87:F215   8   8   LDA #$FF
87:F217   8   8   STA $04           ; Write $FF to ensure the first comparison is unequal.
87:F219   8   8   LDA $04
87:F21B   8   8   STA $05           ; Retain the previous band in +$05.
87:F21D   8   8   JSR $F35A         ; Find the current band and commit it to +$04 before any allocation attempt.
87:F220   8   8   CPX $05
87:F222   8   8   BEQ $87:F227      ; Unchanged band suppresses all work, including a retry after allocation failure.
87:F224   8   8   JSR ($F228,X)     ; Use the even offset paired with this Y band.
87:F227   8   8   RTL
```

### 87:F234

Spawn a region for the selected band.

```asm
; Source    M   X   Instruction       Interpretation
87:F234   8   8   LDA #$04          ; Use region parameter 4.
87:F236   8   8   JMP $F371         ; Tail-jump to the common slot search.
```

### 87:F239

Spawn a region for the selected band.

```asm
; Source    M   X   Instruction       Interpretation
87:F239   8   8   LDA #$06          ; Use region parameter 6.
87:F23B   8   8   JMP $F371         ; Tail-jump to the common slot search.
```

### 87:F23E

Spawn a region for the selected band.

```asm
; Source    M   X   Instruction       Interpretation
87:F23E   8   8   LDA #$08          ; Use region parameter 8.
87:F240   8   8   JMP $F371         ; Tail-jump to the common slot search.
```

### 87:F243

Tell the referenced record to enter phase six.

```asm
; Source    M   X   Instruction       Interpretation
87:F243   8   8   REP #$10
87:F245   8  16   LDX $0C           ; Read the raw 16-bit linked slot address.
87:F247   8  16   LDA #$06
87:F249   8  16   STA $0001,X       ; Write phase six to its +$01. No null, type, activity or ownership test occurs here.
87:F24C   8  16   SEP #$10          ; Restore X8.
87:F24E   8   8   RTS
```

### 87:F24F

Select two output cursors and clip the left edge.

```asm
; Source    M   X   Instruction       Interpretation
87:F24F  16   8   REP #$20
87:F251  16   8   LDX #$00          ; The first channel starts at offsets zero and eleven.
87:F253  16   8   LDY #$0B
87:F255  16   8   BIT $0F           ; M16 makes the V flag sample bit six of +$10 via the word starting at +$0F.
87:F257  16   8   BVS $87:F25D
87:F259  16   8   LDX #$16          ; The other channel starts at offsets 22 and 33.
87:F25B  16   8   LDY #$21
87:F25D  16   8   LDA $0004
87:F260  16   8   SEC
87:F261  16   8   SBC $1E4D         ; Subtract camera X from the region's left edge.
87:F264  16   8   BPL $87:F269
87:F266  16   8   LDA #$0000        ; Clamp a negative result to zero.
87:F269  16   8   CMP #$0100
87:F26C  16   8   BCC $87:F271      ; Below 256 the horizontal interval can be visible.
87:F26E  16   8   JMP $F34F         ; Otherwise terminate both lists immediately.
```

### 87:F271

Reject a right edge left of the camera.

```asm
; Source    M   X   Instruction       Interpretation
87:F271  16   8   STA $000E         ; Save the clipped left edge.
87:F274  16   8   LDA $0006
87:F277  16   8   SEC
87:F278  16   8   SBC $1E4D         ; Subtract camera X from the right edge.
87:F27B  16   8   BPL $87:F280
87:F27D  16   8   JMP $F34F         ; Negative means an empty horizontal intersection.
```

### 87:F280

Build the leading, active and trailing control runs.

```asm
; Source    M   X   Instruction       Interpretation
87:F280  16   8   CMP #$0100
87:F283  16   8   BCC $87:F288
87:F285  16   8   LDA #$00FF        ; Clamp the right edge to 255.
87:F288  16   8   STA $000C
87:F28B  16   8   LDA $0000
87:F28E  16   8   SEC
87:F28F  16   8   SBC $1E50         ; Subtract camera Y in word width.
87:F292  16   8   SEP #$20          ; Return to M8. The following branch uses the sign from the preceding 16-bit subtraction.
87:F294   8   8   BPL $87:F298
87:F296   8   8   LDA #$01          ; A negative start becomes one. A start of exactly zero remains zero.
87:F298   8   8   STA $000A         ; Only the low byte is retained for later length comparisons.
87:F29B   8   8   CMP #$7F
87:F29D   8   8   BCC $87:F2C0      ; Below 127 emit the leading run directly.
87:F29F   8   8   CMP #$E0
87:F2A1   8   8   BCC $87:F2A5
87:F2A3   8   8   LDA #$E0          ; Cap the split calculation at 224.
87:F2A5   8   8   SEC
87:F2A6   8   8   SBC #$7F
87:F2A8   8   8   PHA
87:F2A9   8   8   LDA #$7F
87:F2AB   8   8   STA $0B22,X       ; Duplicate the initial count of 127 for the paired lists.
87:F2AE   8   8   STA $0B22,Y
87:F2B1   8   8   LDA #$FF
87:F2B3   8   8   STA $0B23,X       ; The inactive edge pair is 255 and zero.
87:F2B6   8   8   LDA #$00
87:F2B8   8   8   STA $0B23,Y
87:F2BB   8   8   INX
87:F2BC   8   8   INX
87:F2BD   8   8   INY
87:F2BE   8   8   INY
87:F2BF   8   8   PLA
87:F2C0   8   8   STA $0B22,X       ; Use the whole count or the remainder. At exactly 127 the remainder is zero.
87:F2C3   8   8   STA $0B22,Y
87:F2C6   8   8   LDA #$FF
87:F2C8   8   8   STA $0B23,X
87:F2CB   8   8   LDA #$00
87:F2CD   8   8   STA $0B23,Y
87:F2D0   8   8   INX
87:F2D1   8   8   INX
87:F2D2   8   8   INY
87:F2D3   8   8   INY
87:F2D4   8   8   LDA $000A
87:F2D7   8   8   CMP #$E0
87:F2D9   8   8   BCS $87:F34F      ; Stop when the saved starting byte is at least 224.
87:F2DB   8   8   REP #$20
87:F2DD  16   8   LDA $0002
87:F2E0  16   8   SEC
87:F2E1  16   8   SBC $1E50         ; Subtract camera Y from the lower world edge.
87:F2E4  16   8   SEP #$20
87:F2E6   8   8   BMI $87:F34F      ; Negative 16-bit result ends the lists.
87:F2E8   8   8   CMP #$E0
87:F2EA   8   8   BCC $87:F2EE
87:F2EC   8   8   LDA #$E0          ; Clamp the nonnegative low byte to 224.
87:F2EE   8   8   SEC
87:F2EF   8   8   SBC $000A         ; Subtract the start in M8. At camera Y=651 the offset-zero region yields 0 - 1 = $FF.
87:F2F2   8   8   STA $0B22,X
87:F2F5   8   8   STA $0B22,Y       ; Both lists receive the same run count.
87:F2F8   8   8   CLC
87:F2F9   8   8   ADC $000A
87:F2FC   8   8   STA $000A         ; Keep the ending row for the trailing count.
87:F2FF   8   8   LDA $000E
87:F302   8   8   STA $0B23,X       ; The active edge pair uses the clipped horizontal interval.
87:F305   8   8   LDA $000C
87:F308   8   8   STA $0B23,Y
87:F30B   8   8   INX
87:F30C   8   8   INX
87:F30D   8   8   INY
87:F30E   8   8   INY
87:F30F   8   8   LDA $000A
87:F312   8   8   CMP #$E0
87:F314   8   8   BCS $87:F34F      ; If the end reaches 224, no trailing run is needed.
87:F316   8   8   LDA #$E0
87:F318   8   8   SEC
87:F319   8   8   SBC $000A         ; The remaining rows are outside the interval.
87:F31C   8   8   CMP #$7F
87:F31E   8   8   BCC $87:F33B      ; As with the leading run, split counts at 127.
87:F320   8   8   SEC
87:F321   8   8   SBC #$7F
87:F323   8   8   PHA
87:F324   8   8   LDA #$7F
87:F326   8   8   STA $0B22,X
87:F329   8   8   STA $0B22,Y
87:F32C   8   8   LDA #$FF
87:F32E   8   8   STA $0B23,X
87:F331   8   8   LDA #$00
87:F333   8   8   STA $0B23,Y
87:F336   8   8   INX
87:F337   8   8   INX
87:F338   8   8   INY
87:F339   8   8   INY
87:F33A   8   8   PLA
87:F33B   8   8   STA $0B22,X       ; Emit the remaining inactive count.
87:F33E   8   8   STA $0B22,Y
87:F341   8   8   LDA #$FF
87:F343   8   8   STA $0B23,X
87:F346   8   8   LDA #$00
87:F348   8   8   STA $0B23,Y
87:F34B   8   8   INX
87:F34C   8   8   INX
87:F34D   8   8   INY
87:F34E   8   8   INY               ; Advance to the terminator.
```

### 87:F34F

Terminate both lists.

```asm
; Source    M   X   Instruction       Interpretation
87:F34F   8   8   SEP #$20          ; Normalize A. Early horizontal exits arrive with M16, vertical exits with M8.
87:F351   8   8   STZ $0B22,X       ; Write a zero count at each current cursor.
87:F354   8   8   LDA #$00
87:F356   8   8   STA $0B22,Y       ; The two list bases are eleven bytes apart.
87:F359   8   8   RTS
```

### 87:F35A

Select the Y band by five ascending unsigned comparisons.

```asm
; Source    M   X   Instruction       Interpretation
87:F35A   8   8   REP #$20
87:F35C  16   8   LDX #$00
87:F35E  16   8   LDA $0BB0         ; Load integer player Y.
87:F361  16   8   CMP $E259,X       ; The table has five little-endian words in DBR $86.
87:F364  16   8   BCC $87:F36C      ; Stop at the first threshold greater than Y. Equality advances.
87:F366  16   8   INX
87:F367  16   8   INX
87:F368  16   8   CPX #$0A          ; Offset ten is the catch-all band.
87:F36A  16   8   BNE $87:F361
87:F36C  16   8   SEP #$20
87:F36E   8   8   STX $04           ; Commit only the byte index even if the later allocation fails.
87:F370   8   8   RTS
```

### 87:F371

Attempt one allocation and remember its slot address on success.

```asm
; Source    M   X   Instruction       Interpretation
87:F371   8   8   STA $0000         ; Preserve the requested parameter in absolute scratch.
87:F374   8   8   JSL $8282D3       ; The pool allocator returns a wide X and Z set for success.
87:F378   8   8   BNE $87:F38A      ; On failure leave the previous link unchanged.
87:F37A   8   8   INC $0000,X       ; Mark the new record active.
87:F37D   8   8   LDA #$2E
87:F37F   8   8   STA $000A,X       ; The child uses this same table and selector.
87:F382   8   8   LDA $0000
87:F385   8   8   STA $000B,X       ; All three child parameters are nonnegative, so the region body runs next.
87:F388   8   8   STX $0C           ; Store the full slot address in the supervisor.
87:F38A   8   8   SEP #$10          ; Restore byte indexes.
87:F38C   8   8   RTS
```

### 87:F38D

Restore common shadows and disable the first channel when bit six is set.

```asm
; Source    M   X   Instruction       Interpretation
87:F38D   8   8   LDA #$17
87:F38F   8   8   STA $00C0         ; Write $17 to $00C0 and clear $00C1, $00C9 and $00CA regardless of peer occupancy.
87:F392   8   8   STZ $00C1
87:F395   8   8   STZ $00C9
87:F398   8   8   STZ $00CA
87:F39B   8   8   BIT $10
87:F39D   8   8   BVC $87:F3A9      ; V clear chooses the second channel.
87:F39F   8   8   STZ $0AA1         ; Clear the first byte of each seven-byte descriptor in the first pair.
87:F3A2   8   8   STZ $0AA8
87:F3A5   8   8   LDA #$40          ; Use $40 for the subsequent TRB.
87:F3A7   8   8   BRA $87:F3B1      ; Join the common cleanup.
```

### 87:F3A9

Disable the second descriptor pair or finish a first-channel release.

```asm
; Source    M   X   Instruction       Interpretation
87:F3A9   8   8   STZ $0AAF         ; Clear the first bytes at $0AAF and $0AB6.
87:F3AC   8   8   STZ $0AB6
87:F3AF   8   8   LDA #$80          ; Use $80 for the second channel.
87:F3B1   8   8   TRB $00C8         ; Clear the channel bit in $00C8. The masks used here ($40 or $80) differ from the bits originally set ($80 or $20).
87:F3B4   8   8   LDA $00C8
87:F3B7   8   8   STA $2125         ; Publish the result to $2125.
87:F3BA   8   8   LDA $10
87:F3BC   8   8   TRB $1F2C         ; Clear this record's bit in $1F2C without testing for other owners.
87:F3BF   8   8   RTS
```

### 84:A23A

Collect the other small slots carrying the same ID.

```asm
; Source    M   X   Instruction       Interpretation
84:A23A   8   8   REP #$30
84:A23C  16  16   LDY #$0000
84:A23F  16  16   LDX #$1928
84:A242  16  16   LDA $0000,X       ; Unlike dispatch the scan tests the whole first word for occupancy.
84:A245  16  16   BEQ $84:A261
84:A247  16  16   SEP #$20
84:A249   8  16   LDA $000A,X
84:A24C   8  16   CMP $0A           ; Compare just the ID byte, leaving the parameter comparison to the caller.
84:A24E   8  16   REP #$20
84:A250  16  16   BNE $84:A261
84:A252  16  16   TXA
84:A253  16  16   STA $0000,Y       ; Save a candidate address into the list at absolute zero.
84:A256  16  16   TDC
84:A257  16  16   STA $002C
84:A25A  16  16   CPX $002C
84:A25D  16  16   BEQ $84:A261      ; Do not advance the output cursor for the current direct page.
84:A25F  16  16   INY               ; Each other match advances Y twice.
84:A260  16  16   INY
84:A261  16  16   TXA
84:A262  16  16   CLC
84:A263  16  16   ADC #$0020        ; Step $20 bytes.
84:A266  16  16   TAX
84:A267  16  16   CMP #$1D08
84:A26A  16  16   BCC $84:A242
84:A26C  16  16   SEP #$30          ; Return byte widths and Y between zero and 60.
84:A26E   8   8   RTL
```

### 82:82AC

Route family one into the 32-byte pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30
82:82AE  16  16   JMP ($82B1,X)     ; X = 2 chooses $82:82B3 in the allocator directory.
```

### 82:82D3

Allocate the first empty small record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; The first word must be zero.
82:82DB  16  16   BEQ $82:833B      ; Success branches to the common wide-X return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Walk by $20.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; The first excluded address is $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure returns A equal to one and Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Return a free address in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M8 and the zero flag, leaving X16.
82:833D   8  16   RTL
```

### 82:8387

Distinguish marker release from direct retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read the placement pointer as a word.
82:838D   8  16   BEQ $82:8398      ; A zero pointer skips the marker write.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB
82:8394   8  16   STZ $0000,X       ; Clear the marker's first byte in bank $7E.
82:8397   8  16   PLB
82:8398   8  16   REP #$20          ; Direct retirement starts here. This listing assumes the X16 fall-through. The phase-six call enters with X8 and preserves it.
82:839A  16  16   STZ $00           ; Clear activity and phase together.
82:839C  16  16   STZ $02           ; Clear +$02 and +$03.
82:839E  16  16   STZ $0E           ; Clear +$0E and +$0F. Neither +$0C nor +$10 is reset by this routine.
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL
```

### 80:DB90

Find the stage stream and placement pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DB90  16   8   SEP #$30
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Use data bank $85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Double the stage in byte mode.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Stage $05 selects $85:82CC.
80:DBA0  16   8   STA $10
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18           ; The five-byte placement array starts at $7E:FA02.
```

### 80:DD5D

Allocate by family and copy an admitted placement.

```asm
; Source    M   X   Instruction       Interpretation
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Type one uses the low nibble, distinct from a type-three enemy of the same numeric ID.
80:DD64  16  16   ASL A
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; Call the allocator directory with X equal to two.
80:DD6A  16  16   BNE $80:DDAA      ; On failure bypass all publication.
80:DD6C  16  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Mark the five-byte WRAM record occupied.
80:DD77   8  16   PLB
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Write the placed Y low byte.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Publish $2E.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Both stage $05 records pass parameter zero.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Mask the packed X flags.
80:DD9D   8  16   STA $0006,X
80:DDA0   8  16   INC $0000,X       ; Make activity positive.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Retain the marker address for release.
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-actor-amenhopper.md`
- `EnemyExtractor/RomImage.cs`
- `tools/parity/test_x1_eagle_windows.py`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/native_hdma_tables.py`

## Open questions

- No stage producer was established for the signed supervisor or direct offsets two and ten. No unaligned or out-of-range selector was executed. A full pool preserves the seeded +$0C and suppresses retry within the band. The next release band writes phase six to that valid laboratory slot. No uncontrolled pointer was used.
- The follow case uses controlled player coordinates and selected strip scans, with terrain and tile uploads excluded. The route to the short and overlong lists during ordinary play and the visible output remain open. The two release masks were verified separately. Setup sets $80 or $20 in $00C8 while release clears $40 or $80 respectively. Whether two real regions can overlap and affect one another is unresolved.
- The XSharp package and HunterBaseStudio metadata preserve the category distinction. Check admission, window registers, mask handling and per-line behavior in the engine. Neither an emulated PPU nor a managed runtime was used for this comparison.
