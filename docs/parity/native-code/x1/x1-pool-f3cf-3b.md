# X1 — Rangda Bangda nose attachment and slot lifetime

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. All 1147 placement tuples matched the 13 stage streams. The 62 type 1 entries include no ID $3B. There is a direct dynamic path from the single Rangda Bangda room enemy $5D, stage $0A index 76 at $85:A2B3 (5344,128), to enemy $5F and from its first bounce update to small effect $3B. The stage package agrees. Verified the room, child allocation, nose, bounce and retraction code hashes in the project receipt. The attachment follows the current integer position through a raw WRAM link. The effect advances its sequence even during initialization, retires on a negative marker before reading the link and otherwise refreshes visibility without a distance test. Failure to reserve an effect neither retries during that bounce nor cancels the parent motion.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Attachment D = $1928 + $20*n | +$00 | 1 | Occupied byte. The parent increments the low byte of a free first word. A normal sweep dispatches it immediately if reached. | `82:82D8`, `88:B3E9`, `80:D363`, `82:839A` |
| Attachment D = $1928 + $20*n | +$01 | 1 | Zero selects initialization. The handler stores 2 and treats every nonzero value as a continuing sequence. | `82:FAEA`, `82:FAF0` |
| Attachment D = $1928 + $20*n | +$05 | 2 | Integer X initially copied at allocation, then replaced from owner +$05 after each surviving advance. | `88:B401`, `82:FB22` |
| Attachment D = $1928 + $20*n | +$08 | 2 | Integer Y copied from owner +$08. The fraction at +$07 is untouched by these writes. | `88:B406`, `82:FB27` |
| Attachment D = $1928 + $20*n | +$0A | 1 | Selector $3B within the $F3CF family. It is unrelated to a full enemy bearing that number. | `88:B3EE`, `80:D36B`, `80:D392` |
| Attachment D = $1928 + $20*n | +$0B | 1 | Parent random bit plus 2. Selector adds five more. Values 2 and 3 yield selectors 7 and 8. | `88:B3F6`, `82:FB06`, `82:FB09` |
| Attachment D = $1928 + $20*n | +$0C | 2 | Owner address in low WRAM, written from the nose direct page. The follow operation tests neither occupancy nor slot generation. | `88:B3FC`, `82:FB1D` |
| Attachment D = $1928 + $20*n | +$0E | 1 | Visibility marker. A zero result alone does not expire the child. | `80:D369`, `80:D390`, `82:80D6`, `82:80DD` |
| Attachment D = $1928 + $20*n | +$0F | 1 | Sequence marker examined after the advance on every dispatch. Bit 7 retires the attachment before it samples the owner. | `82:FB0F`, `82:FB13`, `82:FB15` |
| Attachment D = $1928 + $20*n | +$11 | 1 | Attribute byte sampled once from $7F838F at initialization. | `82:FAF6`, `82:FAFA` |
| Attachment D = $1928 + $20*n | +$12 | 1 | Queue selector 4. | `82:FAF4` |
| Attachment D = $1928 + $20*n | +$16 | 1 | Set number $9B for selectors 7 and 8. | `82:FB04` |
| Attachment D = $1928 + $20*n | +$18 | 1 | Cached metadata from $7F828F. It is not fetched again by the follow path. | `82:FAFC`, `82:FB00` |
| Nose D, enemy $5F | +$01 | 1 | Phases 0,2,4 select setup, action and retirement. Lethal damage schedules phase 4. | `88:B216`, `88:B261` |
| Nose D, enemy $5F | +$02 | 1 | Offsets 0,2,4,6 select idle, lowering, bounce and retraction. The controller in the room writes the opening request through its nose pointer. | `88:ABA9`, `88:B248`, `88:B2FB`, `88:B389`, `88:B3D1` |
| Nose D, enemy $5F | +$03 | 1 | Local step. In bounce, zero means the one-time vector and attachment setup is pending. A failed request does not reset it. | `88:ABAC`, `88:B2FD`, `88:B302`, `88:B306`, `88:B38B` |
| Nose D, enemy $5F | +$05 | 2 | Absolute integer X. Home is $1480 (camera target +128). The small effect reads this word each time it follows. | `88:AD2F`, `88:B35E`, `88:B37E`, `88:B3FF`, `82:FB1F` |
| Nose D, enemy $5F | +$08 | 2 | Integer Y starts at $88. After passing $90 it clamps to $90 before setting the bounce action. | `88:AD35`, `88:B2F1`, `88:B2F5`, `88:B383`, `82:FB24` |
| Nose D, enemy $5F | +$0A | 1 | Enemy selector $5F written by the room. The nose lives in the 64-byte pool. | `88:AD25`, `80:D556` |
| Nose D, enemy $5F | +$0F | 1 | Negative markers on the opening and closing paths are tested before calling the sequence advance service. | `88:B2D3`, `88:B3CD` |
| Nose D, enemy $5F | +$11 | 1 | Attributes restored at the beginning of each action call. Death fragments toggle bit 6 between requests. | `88:B23F`, `88:B246`, `88:B42E` |
| Nose D, enemy $5F | +$1A | 2 | Signed horizontal 8.8 speed. Initially +$0180 or -$0180. Horizontal contact reverses the word. | `88:B31C`, `88:B338`, `88:B33E` |
| Nose D, enemy $5F | +$1C | 2 | Positive is upward. Lowering uses -$0100, launch +$0180, and retraction +$0080. | `88:B2DD`, `88:B2E1`, `88:B321`, `88:B354`, `88:B3AA`, `88:B3AE` |
| Nose D, enemy $5F | +$20 | 2 | Collision pointer $D55B in DBR $86, assembled by separate low and high byte writes. Centered shape with radii 12,12. | `88:B237`, `88:B23B` |
| Nose D, enemy $5F | +$26 | 1 | Contact amount 6 before defenses. | `88:B233` |
| Nose D, enemy $5F | +$27 | 1 | Initial HP 12. Room health includes only the low seven bits. | `88:B22F`, `88:AD7E`, `88:AD81` |
| Nose D, enemy $5F | +$28 | 1 | Resistance class 7 changes to 5 after a hit and returns to 7 at countdown expiry. | `88:B22B`, `88:B276`, `88:B28A` |
| Nose D, enemy $5F | +$2B | 1 | Terrain response. Bits 0..1 trigger X reversal, bits 2..3 trigger Y reversal. Both can apply. | `88:B32C`, `88:B342` |
| Nose D, enemy $5F | +$30 | 1 | The action tail writes 1 before the hidden-state gate and clears it when exposed. | `88:B24F`, `88:B255` |
| Nose D, enemy $5F | +$33 | 1 | Bit 6 excludes weapon and contact tests. Bit 7 remembers terrain contact and enables the return-square test. | `88:B251`, `88:B2AB`, `88:B30A`, `88:B327`, `88:B334`, `88:B358`, `88:B38F` |
| Nose D, enemy $5F | +$34 | 1 | Hit countdown. The write of $3C precedes the same-call decrement. | `88:B27A`, `88:B280`, `88:B284` |
| Nose D, enemy $5F | +$35 | 1 | One random low bit selects both launch VX and the attachment parameter. It is not redrawn by the effect allocator. | `88:B312`, `88:B3F1` |
| Nose D, enemy $5F | +$36 | 1 | Base attributes saved on initialization and restored on each action call. | `88:B241`, `88:B244` |
| Room D, enemy $5D | +$01 | 1 | Setup, combat and defeat phase offsets. The health release installs combat phase 2. | `88:A985`, `88:AA48` |
| Room D, enemy $5D | +$02 | 1 | Phase-specific selector. Setup step 4 requests the children, combat action 2 requests walls and the nose cycle. | `88:A990`, `88:A9D1`, `88:AA80`, `88:AB6D` |
| Room D, enemy $5D | +$03 | 1 | Combat step selector. The wall response advances step 2 to 4 and sends an opening request through +$37. | `88:AB77`, `88:AB90`, `88:ABA1` |
| Room D, enemy $5D | +$33 | 2 | Left eye slot address from the second successful eye reservation. | `88:ACFA`, `88:AD68` |
| Room D, enemy $5D | +$35 | 2 | Right eye slot address from the first successful eye reservation. | `88:ACF6`, `88:AD72` |
| Room D, enemy $5D | +$37 | 2 | Nose slot address, written only on success. Used to issue action 2 and to read health. | `88:AD28`, `88:ABA5`, `88:AD7C` |
| Room D, enemy $5D | +$39 | 1 | Eye-round count. Decremented only after the lower seven status bits of both eyes are clear. | `88:AADA`, `88:AB67` |
| Room D, enemy $5D | +$3B | 1 | Setup timer with eight-count reveal intervals and a two-count HP pacing interval. | `88:A9F2`, `88:A9FB`, `88:AA01`, `88:AA22`, `88:AA2B` |
| Low WRAM | $1F41 | 1 | Nose status shared with the room. Zero means idle, one marks an active cycle, $80 is published on death. | `88:B2A6`, `88:B2C9`, `88:B3DC`, `88:AB84`, `88:ABB2` |
| Low WRAM | $1F42 | 1 | Room clears this flag before requesting closure. A nonzero wall response permits the nose command. | `88:AB92`, `88:AB9A`, `88:B5A2` |
| WRAM cache | $7F838F | 1 | The attachment samples this shared byte at initialization. A dying nose writes its own attributes OR $20 here before its fragment loop. | `82:FAF6`, `88:B412` |
| ROM, DBR $86 | $86:D565 | 4 | Two velocity records, stride four. X speed is +384 or -384 and upward speed +384 in both. | `88:B316`, `88:B319`, `88:B31E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9AD` | `98 FB` | `80` | `80:FB98` | `80:D55A` | Room selector $5D at $F8F3 + $BA. |
| `80:F9B1` | `A2 FB` | `80` | `80:FBA2` | `80:D55A` | Nose selector $5F at $F8F3 + $BE. |
| `80:FB99` | `85 A9 88` | encoded | `88:A985` | `80:FB98` | Long bridge to the room. |
| `80:FBA3` | `16 B2 88` | encoded | `88:B216` | `80:FBA2` | Long bridge to the nose. |
| `80:F445` | `72 F5` | `80` | `80:F572` | `80:D36F` | Ordinary small slot $3B at $F3CF + $76. |
| `80:F445` | `72 F5` | `80` | `80:F572` | `80:D396` | Restricted dispatch shares the same small-effect word. |
| `80:F573` | `EA FA 82` | encoded | `82:FAEA` | `80:F572` | Full long operand for this small effect. |
| `82:FB0C` | `07 8F 84` | encoded | `84:8F07` | `82:FB0B` | Select one of two sequences for this producer. |
| `82:FB10` | `EA 8E 84` | encoded | `84:8EEA` | `82:FB0F` | Advance the active sequence. |
| `82:FB18` | `98 83 82` | encoded | `82:8398` | `82:FB17` | Clear the effect header, preserving stale position and link data. |
| `82:FB2C` | `B4 80 82` | encoded | `82:80B4` | `82:FB2B` | Refresh visibility after copying integer position. |
| `88:A98A` | `90 A9` | `88` | `88:A990` | `88:A987` | Room phase 0. Set up the component actors. |
| `88:A98C` | `57 AA` | `88` | `88:AA57` | `88:A987` | Room phase 2. Manage combat and choice of component. |
| `88:A995` | `A1 A9` | `88` | `88:A9A1` | `88:A992` | Room setup step 0. Initialize. |
| `88:A997` | `C5 A9` | `88` | `88:A9C5` | `88:A992` | Room setup step 2. Wait for the player. |
| `88:A999` | `E0 A9` | `88` | `88:A9E0` | `88:A992` | Room setup step 4. Wait for camera alignment and request the parts. |
| `88:A99B` | `FB A9` | `88` | `88:A9FB` | `88:A992` | Room setup step 6. Advance the reveal counter. |
| `88:A99D` | `1C AA` | `88` | `88:AA1C` | `88:A992` | Room setup step 8. Publish the room link. |
| `88:A99F` | `2B AA` | `88` | `88:AA2B` | `88:A992` | Room setup step 10. Fill the health counter. |
| `88:A9F5` | `DD AC` | `88` | `88:ACDD` | `88:A9F4` | Reserve the eyes before the nose. |
| `88:A9F8` | `1A AD` | `88` | `88:AD1A` | `88:A9F7` | Attempt to reserve the nose once. |
| `88:ACE3` | `21 83 82` | encoded | `82:8321` | `88:ACE2` | Search the ordinary enemy pool for each eye. |
| `88:AD1B` | `21 83 82` | encoded | `82:8321` | `88:AD1A` | Search the same pool for the nose. |
| `88:AA89` | `C1 AA` | `88` | `88:AAC1` | `88:AA82` | Combat action 0. Choose the next attack. |
| `88:AA8B` | `77 AB` | `88` | `88:AB77` | `88:AA82` | Combat action 2. Close the walls and activate the nose. |
| `88:AB7C` | `84 AB` | `88` | `88:AB84` | `88:AB79` | Wall step 0. Check nose availability. |
| `88:AB7E` | `9A AB` | `88` | `88:AB9A` | `88:AB79` | Wall step 2. Wait for the wall response and start the nose. |
| `88:AB80` | `B2 AB` | `88` | `88:ABB2` | `88:AB79` | Wall step 4. Wait for the nose to finish. |
| `88:AB82` | `D6 AB` | `88` | `88:ABD6` | `88:AB79` | Wall step 6. Wait for the second wall response. |
| `88:AB98` | `3B AD` | `88` | `88:AD3B` | `88:AB97` | Create the closing pair. |
| `88:ABCD` | `3B AD` | `88` | `88:AD3B` | `88:ABCC` | Create the opening pair. |
| `88:AD44` | `21 83 82` | encoded | `82:8321` | `88:AD43` | Walls compete with the other enemies. |
| `88:AAC6` | `CC AA` | `88` | `88:AACC` | `88:AAC3` | Step 0 chooses an initial eye-attack count. |
| `88:AAC8` | `DD AA` | `88` | `88:AADD` | `88:AAC3` | Step 2 commits a round of eye actions. |
| `88:AACA` | `5D AB` | `88` | `88:AB5D` | `88:AAC3` | Step 4 waits and tests the remaining count. |
| `88:AA86` | `66 AD` | `88` | `88:AD66` | `88:AA85` | Read component HP after the current action. |
| `88:B21B` | `21 B2` | `88` | `88:B221` | `88:B218` | Nose phase 0. Prepare the nose. |
| `88:B21D` | `44 B2` | `88` | `88:B244` | `88:B218` | Nose phase 2. Run the nose controller. |
| `88:B21F` | `DA B3` | `88` | `88:B3DA` | `88:B218` | Nose phase 4. Mark the nose destroyed. |
| `88:B294` | `9C B2` | `88` | `88:B29C` | `88:B24A` | Nose action 0. Reset the room handshake. |
| `88:B296` | `B4 B2` | `88` | `88:B2B4` | `88:B24A` | Nose action 2. Open and descend. |
| `88:B298` | `02 B3` | `88` | `88:B302` | `88:B24A` | Nose action 4. Launch and bounce. |
| `88:B29A` | `99 B3` | `88` | `88:B399` | `88:B24A` | Nose action 6. Rise and close. |
| `88:B222` | `7D 82 82` | encoded | `82:827D` | `88:B221` | Use the shared enemy initializer. |
| `88:B258` | `43 9B 84` | encoded | `84:9B43` | `88:B257` | Check player weapons only when exposed. |
| `88:B264` | `0C B4` | `88` | `88:B40C` | `88:B263` | Emit fragments following a lethal result. |
| `88:B28D` | `BE 91 84` | encoded | `84:91BE` | `88:B28C` | Refresh terrain information after the action. |
| `88:B2B9` | `BF B2` | `88` | `88:B2BF` | `88:B2B6` | Opening step 0. Setup. |
| `88:B2BB` | `D3 B2` | `88` | `88:B2D3` | `88:B2B6` | Opening step 2. Wait for the opening marker. |
| `88:B2BD` | `E8 B2` | `88` | `88:B2E8` | `88:B2B6` | Opening step 4. Descend to the bounce center. |
| `88:B30D` | `86 90 84` | encoded | `84:9086` | `88:B30C` | Draw once for the horizontal sign and the attachment parameter. |
| `88:B32A` | `E3 B3` | `88` | `88:B3E3` | `88:B329` | Transfer to the one-shot small-effect request. |
| `88:B39E` | `A4 B3` | `88` | `88:B3A4` | `88:B39B` | Retraction step 0. Set the return velocity. |
| `88:B3A0` | `B7 B3` | `88` | `88:B3B7` | `88:B39B` | Retraction step 2. Clamp at home. |
| `88:B3A2` | `CD B3` | `88` | `88:B3CD` | `88:B39B` | Retraction step 4. Wait for the end marker. |
| `88:B3E4` | `D3 82 82` | encoded | `82:82D3` | `88:B3E3` | Use the 31-record effect pool. |
| `88:B41A` | `D3 82 82` | encoded | `82:82D3` | `88:B419` | Death fragments compete with attachments for the same slots. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; DBR $86 supplies indexed motion data and low WRAM mirrors. Indexed handler words use the current program bank.
80:801D   8   8   PHA
80:801E   8   8   PLB
```

### 80:D267

Select an enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; The enemy gate is sampled before the independent small-effect gate.
80:D26A   8   8   BEQ $80:D271      ; Zero permits the normal sweep.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Run the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The room and nose share this pass. A newly acquired lower slot has already been visited.
```

### 80:D293

Select the small-effect pass after enemies.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Check the separate small-record gate.
80:D296   8   8   BEQ $80:D29D      ; A zero gate permits a positive newly allocated effect to initialize in this same overall update.
80:D298   8   8   JSR $D380
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Visit ordinary small slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; This pass is later than the one which allocates $3B.
```

### 80:D500

Scan 15 enemy records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Force byte registers on each iteration.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Dispatch occupied records with D pointing at their base.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D515  16   8   CMP #$1228        ; Stop before $1228.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Dispatch the room and nose.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Cache pre-update integer position.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the queue marker.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the local enemy ID.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read a code word from the $F8F3 directory in PBR $80.
```

### 80:FB98

Call the room controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB98   8   8   JSL $88A985       ; Type 3 ID $5D reaches the room entry in bank $88.
80:FB9C   8   8   RTS
```

### 80:FBA2

Call the separate nose controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FBA2   8   8   JSL $88B216       ; Enemy ID $5F uses the same family as $5D.
80:FBA6   8   8   RTS
```

### 80:D35B

Dispatch the ordinary small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First record at $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Byte indices on every pass.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip only zero active bytes.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the high status bit.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double ID $3B to byte index $76.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; JSR through a word in PBR $80.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance $20 bytes.
80:D378  16   8   CMP #$1D08        ; Stop before $1D08, giving 31 records.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Dispatch only negative active records in restricted mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00           ; Read the active byte.
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; A newly incremented positive record skips its handler in this mode.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; The same table word supplies the same bridge on permitted calls.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Handle restricted positive records.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; The prior negative visibility marker can allow a refresh.
80:D39F   8   8   JSL $8280B4       ; This path does not run the attachment update.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; The stride remains 32 bytes.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F572

Call small effect $3B.

```asm
; Source    M   X   Instruction       Interpretation
80:F572   8   8   JSL $82FAEA       ; JSL enters bank $82 with the current small record in D.
80:F576   8   8   RTS               ; Return to the selected scheduler.
```

### 82:FAEA

Initialize the attachment only for phase zero.

```asm
; Source    M   X   Instruction       Interpretation
82:FAEA   8   8   LDX $01           ; Load the phase as a byte.
82:FAEC   8   8   BNE $82:FB0F      ; Any nonzero phase advances immediately, bypassing initialization.
82:FAEE   8   8   LDA #$02
82:FAF0   8   8   STA $01           ; Store phase 2.
82:FAF2   8   8   LDA #$04
82:FAF4   8   8   STA $12           ; Set queue selector 4.
82:FAF6   8   8   LDA $7F838F
82:FAFA   8   8   STA $11           ; Read the shared attribute cache once at initialization.
82:FAFC   8   8   LDA $7F828F
82:FB00   8   8   STA $18           ; Copy the other cached value at the same index.
82:FB02   8   8   LDA #$9B
82:FB04   8   8   STA $16           ; Use set number $9B.
82:FB06   8   8   LDA $0B           ; Read the incoming parameter, 2 or 3 on the traced path.
82:FB08   8   8   CLC
82:FB09   8   8   ADC #$05          ; Add five without a mask. The resulting selector is 7 or 8.
82:FB0B   8   8   JSL $848F07       ; The selection helper returns to the common advance path in the same call.
```

### 82:FB0F

Advance and test expiry before reading the owner.

```asm
; Source    M   X   Instruction       Interpretation
82:FB0F   8   8   JSL $848EEA       ; The initialization call advances too.
82:FB13   8   8   LDA $0F
82:FB15   8   8   BPL $82:FB1B      ; Zero and positive markers continue following the link.
82:FB17   8   8   JML $828398       ; A negative marker clears the small slot, skipping coordinate reads and visibility.
```

### 82:FB1B

Follow the current owner position, then refresh visibility.

```asm
; Source    M   X   Instruction       Interpretation
82:FB1B   8   8   REP #$30          ; Select word A and indices.
82:FB1D  16  16   LDX $0C           ; Read an unchecked low-WRAM slot address from +$0C.
82:FB1F  16  16   LDA $0005,X       ; Fetch the owner integer X word. No active, HP or ID test precedes this load.
82:FB22  16  16   STA $05           ; Copy X without changing the effect fraction.
82:FB24  16  16   LDA $0008,X
82:FB27  16  16   STA $08           ; Copy integer Y from owner +$08.
82:FB29  16  16   SEP #$30
82:FB2B   8   8   JML $8280B4       ; Tail-call the visibility helper. A failed visibility test alone does not retire this effect.
```

### 82:8398

Clear the short-lived slot header.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the first two words and the visibility/marker word. +$0C is not followed during release.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20          ; Return in byte accumulator mode.
82:83A2   8   8   RTL
```

### 82:80B4

Compare integer position with the visible rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Relative X interval is -32 through 287 with 16-bit wrap.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Relative Y interval is -16 through 239.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Both coordinates inside reach the queue path.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; An outside position clears visibility but leaves the active header intact.
82:80D8   8   8   RTL
```

### 82:80D9

Mark an in-range record.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before selecting the queue.
82:80DF   8   8   SEP #$30
```

### 82:82D3

Search for a free small record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; The allocator starts at the same $1928 base as the dispatcher.
82:82D8  16  16   LDA $0000,X       ; Require the first word, including phase, to be zero.
82:82DB  16  16   BEQ $82:833B      ; Z set returns a usable address in X.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; The final candidate is $1CE8.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Signal exhaustion with A=1 and word X at the exclusive end.
82:82EC   8  16   RTL
```

### 82:8321

Search for a free full-size enemy.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68        ; The room needs this distinct pool for the nose.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Free first words share the success return with the small allocator.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Each record is $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Stop before $1228.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01
82:833A   8  16   RTL
```

### 82:833B

Return with byte A, word X and Z set.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; The first-word search left X at the selected record.
82:833D   8  16   RTL
```

### 88:A985

Route the placed enemy $5D.

```asm
; Source    M   X   Instruction       Interpretation
88:A985   8   8   LDX $01           ; Select setup, active combat or defeat by the room phase.
88:A987   8   8   JMP ($A98A,X)     ; Read a word in bank $88.
```

### 88:A990

Dispatch room setup.

```asm
; Source    M   X   Instruction       Interpretation
88:A990   8   8   LDX $02           ; Read the setup substate.
88:A992   8   8   JMP ($A995,X)     ; The setup table has six sequentially selected words.
```

### 88:A9A1

Initialize the room counters.

```asm
; Source    M   X   Instruction       Interpretation
88:A9A1   8   8   LDA #$02
88:A9A3   8   8   STA $02           ; Move to the player X test.
88:A9A5   8   8   STA $30
88:A9A7   8   8   STZ $27           ; Start the health fill at zero.
88:A9A9   8   8   STZ $3E           ; Clear the progression counter.
88:A9AB   8   8   REP #$10
88:A9AD   8  16   LDY #$0112
88:A9B0   8  16   JSL $828011
88:A9B4   8  16   SEP #$10
88:A9B6   8   8   LDA #$08
88:A9B8   8   8   STA $1F08
88:A9BB   8   8   JSL $849FE6
88:A9BF   8   8   LDA #$23
88:A9C1   8   8   JML $8087A2
```

### 88:A9C5

Wait for player X to reach $1400.

```asm
; Source    M   X   Instruction       Interpretation
88:A9C5   8   8   REP #$20
88:A9C7  16   8   LDA $0BAD
88:A9CA  16   8   CMP #$1400        ; Compare integer words.
88:A9CD  16   8   BCC $88:A9DF      ; Lower X values keep waiting.
88:A9CF  16   8   LDX #$04
88:A9D1  16   8   STX $02           ; Advance to step 4.
88:A9D3  16   8   LDA #$1400
88:A9D6  16   8   STA $1E5E         ; Set the horizontal room target.
88:A9D9  16   8   STA $1E60
88:A9DC  16   8   STZ $1E6E
88:A9DF  16   8   RTL
```

### 88:A9E0

Commit the next phase before component allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:A9E0   8   8   REP #$20
88:A9E2  16   8   LDA $1E56
88:A9E5  16   8   CMP #$1400        ; The camera word must equal $1400.
88:A9E8  16   8   SEP #$20
88:A9EA   8   8   BNE $88:A9FA
88:A9EC   8   8   LDA #$06
88:A9EE   8   8   STA $02           ; Advance the room to step 6 even if a later component fails to allocate.
88:A9F0   8   8   LDA #$08
88:A9F2   8   8   STA $3B           ; Start an eight-count delay.
88:A9F4   8   8   JSR $ACDD         ; First request two eye slots.
88:A9F7   8   8   JSR $AD1A         ; Try the nose after the eye helper returns. There is no success check around this JSR.
88:A9FA   8   8   RTL
```

### 88:A9FB

Progress through four eight-count intervals.

```asm
; Source    M   X   Instruction       Interpretation
88:A9FB   8   8   DEC $3B           ; One decrement per visit.
88:A9FD   8   8   BNE $88:AA1B
88:A9FF   8   8   LDA #$08
88:AA01   8   8   STA $3B           ; Reload eight after expiry.
88:AA03   8   8   LDA $3E
88:AA05   8   8   CLC
88:AA06   8   8   ADC #$B8
88:AA08   8   8   TAY
88:AA09   8   8   JSL $828011
88:AA0D   8   8   INC $3E           ; Two increments advance the index by two.
88:AA0F   8   8   INC $3E
88:AA11   8   8   LDA $3E
88:AA13   8   8   CMP #$08
88:AA15   8   8   BCC $88:AA1B      ; Continue until the fourth interval.
88:AA17   8   8   LDA #$08
88:AA19   8   8   STA $02           ; Select step 8.
88:AA1B   8   8   RTL
```

### 88:AA1C

Select the health fill.

```asm
; Source    M   X   Instruction       Interpretation
88:AA1C   8   8   LDA #$0A
88:AA1E   8   8   STA $02           ; Set step 10.
88:AA20   8   8   LDA #$02
88:AA22   8   8   STA $3B           ; Initialize the two-count pacing byte.
88:AA24   8   8   REP #$20
88:AA26  16   8   TDC
88:AA27  16   8   STA $1F0E         ; Publish the room direct-page word.
88:AA2A  16   8   RTL
```

### 88:AA2B

Increment the room health every other dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:AA2B   8   8   DEC $3B
88:AA2D   8   8   BNE $88:AA56      ; Wait for expiry.
88:AA2F   8   8   LDA #$02
88:AA31   8   8   STA $3B           ; Reload two.
88:AA33   8   8   LDA $27
88:AA35   8   8   AND #$7F
88:AA37   8   8   CMP #$20
88:AA39   8   8   BEQ $88:AA46      ; Release the room only on a later comparison that already sees 32.
88:AA3B   8   8   INC A
88:AA3C   8   8   ORA #$80
88:AA3E   8   8   STA $27           ; Store the new value with bit 7 set.
88:AA40   8   8   LDA #$0C
88:AA42   8   8   JML $8088CD
```

### 88:AA46

Release into combat.

```asm
; Source    M   X   Instruction       Interpretation
88:AA46   8   8   LDA #$02
88:AA48   8   8   STA $01           ; Select phase 2.
88:AA4A   8   8   STZ $02           ; Start combat action zero.
88:AA4C   8   8   JSL $849FFE
88:AA50   8   8   LDA #$24
88:AA52   8   8   JML $8087A2
```

### 88:AA56

End a waiting call.

```asm
; Source    M   X   Instruction       Interpretation
88:AA56   8   8   RTL               ; The two-count delay has not expired.
```

### 88:ACDD

Try the right eye, then the left.

```asm
; Source    M   X   Instruction       Interpretation
88:ACDD   8   8   REP #$10
88:ACDF   8  16   LDY #$0001        ; Begin with word index 1.
88:ACE2   8  16   JSL $828321       ; A second attempt reuses the same enemy allocator.
88:ACE6   8  16   BNE $88:AD17      ; Exhaustion returns to the nose call.
88:ACE8   8  16   INC $0000,X
88:ACEB   8  16   LDA #$5E
88:ACED   8  16   STA $000A,X       ; Publish enemy ID $5E for the eyes.
88:ACF0   8  16   TYA
88:ACF1   8  16   STA $000B,X
88:ACF4   8  16   BEQ $88:ACFA
88:ACF6   8  16   STX $35           ; Save the first eye link as a word.
88:ACF8   8  16   BRA $88:ACFC
```

### 88:ACFA

Set eye origins and continue the two-slot loop.

```asm
; Source    M   X   Instruction       Interpretation
88:ACFA   8  16   STX $33           ; Record the second eye link.
88:ACFC   8  16   PHY
88:ACFD   8  16   REP #$20
88:ACFF  16  16   AND #$00FF
88:AD02  16  16   ASL A
88:AD03  16  16   ASL A
88:AD04  16  16   TAY               ; The index selects two signed position words.
88:AD05  16  16   LDA $D4EC,Y
88:AD08  16  16   STA $0005,X
88:AD0B  16  16   LDA $D4EE,Y
88:AD0E  16  16   STA $0008,X
88:AD11  16  16   SEP #$20
88:AD13   8  16   PLY
88:AD14   8  16   DEY
88:AD15   8  16   BPL $88:ACE2      ; Finish when the ordinal wraps negative.
88:AD17   8  16   SEP #$10          ; Both outcomes return with byte indices.
88:AD19   8   8   RTS
```

### 88:AD1A

Attempt the nose allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:AD1A   8   8   JSL $828321       ; The common service returns M8, X16 on both outcomes.
```

### 88:AD1E

Publish the parent of the $3B attachment.

```asm
; Source    M   X   Instruction       Interpretation
88:AD1E   8  16   BNE $88:AD38      ; Failure restores byte registers without writing a new link.
88:AD20   8  16   INC $0000,X
88:AD23   8  16   LDA #$5F
88:AD25   8  16   STA $000A,X       ; The nose is full-size enemy $5F.
88:AD28   8  16   STX $37           ; Keep its word address at room +$37.
88:AD2A   8  16   REP #$20
88:AD2C  16  16   LDA #$1480
88:AD2F  16  16   STA $0005,X       ; Absolute X $1480 equals camera target plus 128.
88:AD32  16  16   LDA #$0088
88:AD35  16  16   STA $0008,X       ; Initial Y is $88, eight pixels above the later bounce center.
88:AD38  16  16   SEP #$30
88:AD3A   8   8   RTS
```

### 88:AA57

Check for defeat before choosing an action.

```asm
; Source    M   X   Instruction       Interpretation
88:AA57   8   8   LDA $02
88:AA59   8   8   CMP #$04
88:AA5B   8   8   BEQ $88:AA80      ; A room already in action 4 skips the repeated defeat check.
88:AA5D   8   8   LDA $1F3F
88:AA60   8   8   AND $1F40
88:AA63   8   8   AND $1F41         ; Combine eye and nose status bytes.
88:AA66   8   8   CMP #$80          ; Require the combined value $80.
88:AA68   8   8   BNE $88:AA80
88:AA6A   8   8   LDA $0BCF
88:AA6D   8   8   AND #$7F
88:AA6F   8   8   BEQ $88:AA80      ; The player must still have low-seven health.
88:AA71   8   8   LDA #$04
88:AA73   8   8   STA $02           ; Select action 4 on the lethal room path. Nonlethal checks branch to the normal action dispatch at $AA80.
88:AA75   8   8   STZ $03
88:AA77   8   8   STA $0BD8
88:AA7A   8   8   LDA #$02
88:AA7C   8   8   JML $848000
```

### 88:AA80

Dispatch combat and update shared health.

```asm
; Source    M   X   Instruction       Interpretation
88:AA80   8   8   LDX $02           ; Action 2 selects the wall and nose path.
88:AA82   8   8   JSR ($AA89,X)
88:AA85   8   8   JSR $AD66         ; The shared health refresh follows the selected action.
88:AA88   8   8   RTL
```

### 88:AB77

Dispatch the wall and nose handshake.

```asm
; Source    M   X   Instruction       Interpretation
88:AB77   8   8   LDX $03           ; The room uses its own step counter here, separate from the component step.
88:AB79   8   8   JMP ($AB7C,X)
```

### 88:AB84

Skip the attack if the nose has retired.

```asm
; Source    M   X   Instruction       Interpretation
88:AB84   8   8   LDA $1F41
88:AB87   8   8   BPL $88:AB8E      ; A negative status clears the action and step. A nonnegative status can begin wall closure.
88:AB89   8   8   STZ $02
88:AB8B   8   8   STZ $03
88:AB8D   8   8   RTS
```

### 88:AB8E

Request the closing walls.

```asm
; Source    M   X   Instruction       Interpretation
88:AB8E   8   8   LDA #$02
88:AB90   8   8   STA $03           ; Commit to the wait state before requesting wall records.
88:AB92   8   8   STZ $1F42         ; Clear the shared wall response.
88:AB95   8   8   LDA #$02
88:AB97   8   8   JMP $AD3B         ; Pass wall action 2 to the allocator.
```

### 88:AB9A

Use the saved nose pointer when the wall response arrives.

```asm
; Source    M   X   Instruction       Interpretation
88:AB9A   8   8   LDA $1F42
88:AB9D   8   8   BEQ $88:ABB1      ; A zero flag means wait.
88:AB9F   8   8   LDA #$04
88:ABA1   8   8   STA $03           ; Select the monitor step.
88:ABA3   8   8   REP #$10
88:ABA5   8  16   LDX $37           ; Reload the word link stored by $88:AD28.
88:ABA7   8  16   LDA #$02
88:ABA9   8  16   STA $0002,X       ; Set nose action 2.
88:ABAC   8  16   STZ $0003,X       ; Clear the component step. This writer does not validate occupancy or ID.
88:ABAF   8  16   SEP #$10
88:ABB1   8   8   RTS
```

### 88:ABB2

Monitor the nose and eye status.

```asm
; Source    M   X   Instruction       Interpretation
88:ABB2   8   8   LDA $1F41
88:ABB5   8   8   BNE $88:ABCF      ; Any nonzero status takes the active or retired branch.
88:ABB7   8   8   LDA $1F3F
88:ABBA   8   8   AND $1F40
88:ABBD   8   8   CMP #$80          ; Two retired eyes allow a repeat from the wait step.
88:ABBF   8   8   BNE $88:ABC6
88:ABC1   8   8   LDA #$02
88:ABC3   8   8   STA $03           ; Set the next step to 2.
88:ABC5   8   8   RTS
```

### 88:ABC6

Request reopening.

```asm
; Source    M   X   Instruction       Interpretation
88:ABC6   8   8   LDA #$06
88:ABC8   8   8   STA $03           ; Wait in step 6.
88:ABCA   8   8   LDA #$04
88:ABCC   8   8   JMP $AD3B         ; Pass wall action 4 to the same allocator.
```

### 88:ABCF

Distinguish active from destroyed.

```asm
; Source    M   X   Instruction       Interpretation
88:ABCF   8   8   BPL $88:ABD5      ; Positive status waits. A negative value resets both room selectors.
88:ABD1   8   8   STZ $02
88:ABD3   8   8   STZ $03
88:ABD5   8   8   RTS
```

### 88:ABD6

Wait for the wall response.

```asm
; Source    M   X   Instruction       Interpretation
88:ABD6   8   8   LDA $1F42
88:ABD9   8   8   BEQ $88:ABDF      ; Stay until nonzero. Then clear the action and step together.
88:ABDB   8   8   STZ $02
88:ABDD   8   8   STZ $03
88:ABDF   8   8   RTS
```

### 88:AD3B

Request up to two wall records.

```asm
; Source    M   X   Instruction       Interpretation
88:AD3B   8   8   REP #$10
88:AD3D   8  16   STA $0000         ; Save the requested action.
88:AD40   8  16   LDY #$0001        ; Begin at ordinal one.
88:AD43   8  16   JSL $828321
88:AD47   8  16   BNE $88:AD63      ; A full enemy pool ends the loop immediately.
88:AD49   8  16   INC $0000,X
88:AD4C   8  16   LDA #$60
88:AD4E   8  16   STA $000A,X       ; These are wall actors $60 in the full-size pool.
88:AD51   8  16   TYA
88:AD52   8  16   STA $000B,X
88:AD55   8  16   LDA $0000
88:AD58   8  16   STA $0002,X       ; Forward the requested action to each child.
88:AD5B   8  16   LDA $3A
88:AD5D   8  16   STA $0034,X
88:AD60   8  16   DEY
88:AD61   8  16   BPL $88:AD43      ; Two successes finish the pair.
88:AD63   8  16   SEP #$20
88:AD65   8  16   RTS
```

### 88:AAC1

Dispatch the attack-count steps.

```asm
; Source    M   X   Instruction       Interpretation
88:AAC1   8   8   LDX $03           ; The selection step eventually switches the room to the nose and wall path.
88:AAC3   8   8   JMP ($AAC6,X)
```

### 88:AACC

Choose the eye-action count.

```asm
; Source    M   X   Instruction       Interpretation
88:AACC   8   8   LDA #$02
88:AACE   8   8   STA $03           ; Enter step 2.
88:AAD0   8   8   JSL $849086
88:AAD4   8   8   AND #$0F          ; The low nibble supplies an index in 0..15.
88:AAD6   8   8   TAX
88:AAD7   8   8   LDA $D4F4,X
88:AADA   8   8   STA $39           ; Retain the count until the eye-status gate allows a decrement.
88:AADC   8   8   RTS
```

### 88:AADD

Enter the eye-monitoring step.

```asm
; Source    M   X   Instruction       Interpretation
88:AADD   8   8   LDA #$04
88:AADF   8   8   STA $03           ; Step 4 is set before the selected eye requests.
88:AAE1   8   8   LDA $1F3F
88:AAE4   8   8   ORA $1F40
88:AAE7   8   8   BMI $88:AB25      ; Eye status determines which attack assignment path follows. These are separate from the tracked attachment.
```

### 88:AB5D

Choose the wall and nose path when the counter expires.

```asm
; Source    M   X   Instruction       Interpretation
88:AB5D   8   8   LDA $1F3F
88:AB60   8   8   ORA $1F40
88:AB63   8   8   AND #$7F          ; Ignore the retirement bit when testing for busy eyes.
88:AB65   8   8   BNE $88:AB76      ; Any set lower bit delays the count.
88:AB67   8   8   DEC $39
88:AB69   8   8   BNE $88:AB72      ; A positive remainder repeats eye selection.
88:AB6B   8   8   LDA #$02
88:AB6D   8   8   STA $02           ; Activate room action 2 and reset its step.
88:AB6F   8   8   STZ $03
88:AB71   8   8   RTS
```

### 88:AB72

Repeat eye selection.

```asm
; Source    M   X   Instruction       Interpretation
88:AB72   8   8   LDA #$02
88:AB74   8   8   STA $03           ; Return to eye step 2 until the remaining count expires.
88:AB76   8   8   RTS
```

### 88:AD66

Read all three HP fields through stored component pointers.

```asm
; Source    M   X   Instruction       Interpretation
88:AD66   8   8   REP #$10
88:AD68   8  16   LDX $33           ; Left eye slot address.
88:AD6A   8  16   LDA $0027,X
88:AD6D   8  16   AND #$7F
88:AD6F   8  16   STA $0000
88:AD72   8  16   LDX $35           ; Right eye slot address.
88:AD74   8  16   LDA $0027,X
88:AD77   8  16   AND #$7F
88:AD79   8  16   STA $0001
88:AD7C   8  16   LDX $37           ; Load the same raw nose address later used by wall step 2.
88:AD7E   8  16   LDA $0027,X
88:AD81   8  16   AND #$7F          ; Mask off the status bit.
88:AD83   8  16   CLC
88:AD84   8  16   ADC $0000
88:AD87   8  16   CLC
88:AD88   8  16   ADC $0001
88:AD8B   8  16   ORA #$80
88:AD8D   8  16   STA $27           ; Store the combined component health with bit 7 set. There is no local revalidation of these links.
88:AD8F   8  16   SEP #$10
88:AD91   8   8   RTS
```

### 88:B5A0

Publish wall completion before slot release.

```asm
; Source    M   X   Instruction       Interpretation
88:B5A0   8   8   LDA #$80
88:B5A2   8   8   STA $1F42         ; Set $1F42 to $80. The room tests the shared flag, not separate completion bytes for each wall.
88:B5A5   8   8   JML $828398
```

### 88:B216

Dispatch an enemy $5F slot.

```asm
; Source    M   X   Instruction       Interpretation
88:B216   8   8   LDX $01           ; Phase zero initializes. Phase 2 runs the action. Phase 4 retires.
88:B218   8   8   JMP ($B21B,X)
```

### 88:B221

Initialize the nose independently of its later attachment.

```asm
; Source    M   X   Instruction       Interpretation
88:B221   8   8   JSL $82827D       ; Common enemy initialization advances +$01 to phase 2.
88:B225   8   8   LDA #$06
88:B227   8   8   STA $12
88:B229   8   8   LDA #$07
88:B22B   8   8   STA $28           ; Resistance selector 7.
88:B22D   8   8   LDA #$0C
88:B22F   8   8   STA $27           ; Twelve HP.
88:B231   8   8   LDA #$06
88:B233   8   8   STA $26           ; Contact amount six.
88:B235   8   8   LDA #$5B
88:B237   8   8   STA $20           ; Low byte of $D55B. Separate byte stores form the collision word.
88:B239   8   8   LDA #$D5
88:B23B   8   8   STA $21           ; High byte. DBR $86 shape offsets are 0,0 and radii 12,12.
88:B23D   8   8   STZ $33           ; Clear the action flags.
88:B23F   8   8   LDA $11
88:B241   8   8   STA $36           ; Save the base attribute byte.
88:B243   8   8   RTL
```

### 88:B244

Run the nose action before the hit and terrain gates.

```asm
; Source    M   X   Instruction       Interpretation
88:B244   8   8   LDA $36
88:B246   8   8   STA $11           ; Restore attributes.
88:B248   8   8   LDX $02
88:B24A   8   8   JSR ($B294,X)     ; An attachment attempt can occur during this call before the weapon scan.
88:B24D   8   8   LDA #$01
88:B24F   8   8   STA $30
88:B251   8   8   BIT $33
88:B253   8   8   BVS $88:B280      ; Bit 6 suppresses both weapon and body tests.
88:B255   8   8   STZ $30
88:B257   8   8   JSL $849B43       ; Test incoming player weapons.
88:B25B   8   8   BEQ $88:B27C
88:B25D   8   8   BPL $88:B26A      ; A negative result additionally triggers the death path.
88:B25F   8   8   LDA #$04
88:B261   8   8   STA $01           ; Schedule phase 4.
88:B263   8   8   JSR $B40C         ; The fragment allocator is separate from the tracked attachment.
88:B266   8   8   JSL $84A4AB
88:B26A   8   8   LDA #$0E
88:B26C   8   8   TRB $11
88:B26E   8   8   LDA #$13
88:B270   8   8   JSL $8088A2
88:B274   8   8   LDA #$05
88:B276   8   8   STA $28           ; Use resistance selector 5 during the transient interval.
88:B278   8   8   LDA #$3C
88:B27A   8   8   STA $34           ; Seed sixty counts. The same dispatch also reaches the decrement below.
88:B27C   8   8   JSL $849B03       ; A weapon miss reaches body contact directly.
88:B280   8   8   LDA $34
88:B282   8   8   BEQ $88:B28C
88:B284   8   8   DEC $34           ; Count even on the hit update.
88:B286   8   8   BNE $88:B28C
88:B288   8   8   LDA #$07
88:B28A   8   8   STA $28           ; Restore resistance selector 7 at expiry.
88:B28C   8   8   JSL $8491BE       ; Terrain resolution follows the action. Bounce reversal examines the stored result on a later call.
88:B290   8   8   JML $8280B4       ; Refresh visibility.
```

### 88:B29C

Reset the handshake once per idle entry.

```asm
; Source    M   X   Instruction       Interpretation
88:B29C   8   8   LDX $03
88:B29E   8   8   BNE $88:B2B3      ; A nonzero step skips setup.
88:B2A0   8   8   INC $03
88:B2A2   8   8   LDA #$06
88:B2A4   8   8   STA $12
88:B2A6   8   8   STZ $1F41         ; Publish zero to the room.
88:B2A9   8   8   LDA #$40
88:B2AB   8   8   TSB $33           ; Set bit 6 to skip contact while idle.
88:B2AD   8   8   LDA #$02
88:B2AF   8   8   JSL $848F07
88:B2B3   8   8   RTS
```

### 88:B2B4

Dispatch the opening and lowering sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:B2B4   8   8   LDX $03           ; The room wrote action 2 and zero step via its link.
88:B2B6   8   8   JMP ($B2B9,X)
```

### 88:B2BF

Publish the active state.

```asm
; Source    M   X   Instruction       Interpretation
88:B2BF   8   8   LDA #$02
88:B2C1   8   8   STA $03           ; Select step 2.
88:B2C3   8   8   LDA #$04
88:B2C5   8   8   STA $12
88:B2C7   8   8   LDA #$01
88:B2C9   8   8   STA $1F41         ; Set $1F41 to one while this nose cycle is active.
88:B2CC   8   8   LDA #$03
88:B2CE   8   8   JSL $848F07       ; Select sequence 3.
88:B2D2   8   8   RTS
```

### 88:B2D3

Wait for a negative marker before descent.

```asm
; Source    M   X   Instruction       Interpretation
88:B2D3   8   8   LDA $0F
88:B2D5   8   8   BPL $88:B2E3      ; Test the existing marker before the advance.
88:B2D7   8   8   LDA #$04
88:B2D9   8   8   STA $03           ; A negative value schedules step 4.
88:B2DB   8   8   LDA #$00
88:B2DD   8   8   STA $1C
88:B2DF   8   8   LDA #$FF
88:B2E1   8   8   STA $1D           ; The two byte stores construct upward velocity $FF00, one pixel downward.
88:B2E3   8   8   JSL $848EEA       ; Advance on both branches.
88:B2E7   8   8   RTS
```

### 88:B2E8

Pass Y=144 before clamping.

```asm
; Source    M   X   Instruction       Interpretation
88:B2E8   8   8   JSL $82825D       ; Move by subtracting the signed upward velocity.
88:B2EC   8   8   REP #$20
88:B2EE  16   8   LDA #$0090
88:B2F1  16   8   CMP $08
88:B2F3  16   8   BCS $88:B2FF      ; If $0090 is at least current Y, including equality, remain in the descent.
88:B2F5  16   8   STA $08           ; Clamp only after overshoot.
88:B2F7  16   8   SEP #$20
88:B2F9   8   8   LDA #$04
88:B2FB   8   8   STA $02           ; Select action 4.
88:B2FD   8   8   STZ $03           ; The following call will see a zero step.
88:B2FF   8   8   SEP #$20
88:B301   8   8   RTS
```

### 88:B302

Choose a bounce direction and commit to one attachment attempt.

```asm
; Source    M   X   Instruction       Interpretation
88:B302   8   8   LDX $03
88:B304   8   8   BNE $88:B32C      ; A nonzero step skips the only attempt in this bounce cycle.
88:B306   8   8   INC $03           ; Commit the step before requesting a slot.
88:B308   8   8   LDA #$40
88:B30A   8   8   TRB $33           ; Clear bit 6 to expose the nose.
88:B30C   8   8   JSL $849086
88:B310   8   8   AND #$01          ; Mask one random draw to 0 or 1.
88:B312   8   8   STA $35           ; Store the same bit later forwarded to the child.
88:B314   8   8   ASL A
88:B315   8   8   ASL A
88:B316   8   8   TAX               ; Scale the index by four.
88:B317   8   8   REP #$20
88:B319  16   8   LDA $D565,X
88:B31C  16   8   STA $1A           ; VX is $0180 or $FE80, giving positive or negative 1.5 pixels per movement call.
88:B31E  16   8   LDA $D567,X
88:B321  16   8   STA $1C           ; Upward velocity is $0180 in both cases.
88:B323  16   8   SEP #$20
88:B325   8   8   LDA #$80
88:B327   8   8   TRB $33           ; Clear bit 7 until a later terrain response.
88:B329   8   8   JMP $B3E3         ; Jump directly to the child allocator. No center displacement occurs in this branch.
```

### 88:B32C

Handle subsequent bounce calls and test the return square.

```asm
; Source    M   X   Instruction       Interpretation
88:B32C   8   8   LDA $2B
88:B32E   8   8   BIT #$03          ; Horizontal contact bits 0 and 1 can reverse X.
88:B330   8   8   BEQ $88:B342
88:B332   8   8   LDA #$80
88:B334   8   8   TSB $33           ; Remember that some terrain contact occurred.
88:B336   8   8   REP #$20
88:B338  16   8   LDA $1A
88:B33A  16   8   EOR #$FFFF
88:B33D  16   8   INC A
88:B33E  16   8   STA $1A           ; Negate VX.
88:B340  16   8   SEP #$20
88:B342   8   8   LDA $2B
88:B344   8   8   BIT #$0C          ; Vertical contact bits 2 and 3 independently reverse Y.
88:B346   8   8   BEQ $88:B358
88:B348   8   8   LDA #$80
88:B34A   8   8   TSB $33
88:B34C   8   8   REP #$20
88:B34E  16   8   LDA $1C
88:B350  16   8   EOR #$FFFF
88:B353  16   8   INC A
88:B354  16   8   STA $1C           ; Negate upward speed.
88:B356  16   8   SEP #$20
88:B358   8   8   BIT $33
88:B35A   8   8   BPL $88:B394      ; Bit 7 is required to attempt retraction.
88:B35C   8   8   REP #$21
88:B35E  16   8   LDA $05
88:B360  16   8   ADC #$EB80        ; Subtract $1480 by adding the negated word.
88:B363  16   8   CLC
88:B364  16   8   ADC #$0008
88:B367  16   8   CMP #$0010
88:B36A  16   8   BCS $88:B392      ; Reject X displacements outside -8 through +7.
88:B36C  16   8   LDA $08
88:B36E  16   8   CLC
88:B36F  16   8   ADC #$FF70
88:B372  16   8   CLC
88:B373  16   8   ADC #$0008
88:B376  16   8   CMP #$0010
88:B379  16   8   BCS $88:B392      ; Reject the same displacements outside the Y interval relative to $0090.
88:B37B  16   8   LDA #$1480
88:B37E  16   8   STA $05           ; Snap the integer position to the return center.
88:B380  16   8   LDA #$0090
88:B383  16   8   STA $08
88:B385  16   8   SEP #$20
88:B387   8   8   LDA #$06
88:B389   8   8   STA $02           ; Select action 6 and reset the step.
88:B38B   8   8   STZ $03
88:B38D   8   8   LDA #$40
88:B38F   8   8   TSB $33           ; Set bit 6 before the hit tests.
88:B391   8   8   RTS
```

### 88:B392

Move normally after a rejected return.

```asm
; Source    M   X   Instruction       Interpretation
88:B392  16   8   SEP #$20          ; Coordinate failures arrive in word A. The no-bounce case enters directly at $B394 in byte A.
88:B394   8   8   JSL $82820A       ; Integrate the selected velocity without allocating another attachment.
88:B398   8   8   RTS
```

### 88:B399

Dispatch retraction.

```asm
; Source    M   X   Instruction       Interpretation
88:B399   8   8   LDX $03
88:B39B   8   8   JMP ($B39E,X)     ; Three word entries in bank $88 select rising setup, movement or closure.
```

### 88:B3A4

Raise at half a pixel per movement update.

```asm
; Source    M   X   Instruction       Interpretation
88:B3A4   8   8   LDA #$02
88:B3A6   8   8   STA $03
88:B3A8   8   8   LDA #$80
88:B3AA   8   8   STA $1C           ; Install low byte $80.
88:B3AC   8   8   LDA #$00
88:B3AE   8   8   STA $1D           ; Install high byte zero for +$0080 upward.
88:B3B0   8   8   LDA #$04
88:B3B2   8   8   JSL $848F07       ; Select sequence 4.
88:B3B6   8   8   RTS
```

### 88:B3B7

Stop at Y=136.

```asm
; Source    M   X   Instruction       Interpretation
88:B3B7   8   8   JSL $82825D
88:B3BB   8   8   REP #$20
88:B3BD  16   8   LDA #$0088
88:B3C0  16   8   CMP $08
88:B3C2  16   8   BCC $88:B3CA      ; Continue while Y is greater than $88.
88:B3C4  16   8   STA $08           ; Clamp at or above the home position.
88:B3C6  16   8   LDX #$04
88:B3C8  16   8   STX $03           ; Enter step 4.
88:B3CA  16   8   SEP #$20
88:B3CC   8   8   RTS
```

### 88:B3CD

Finish a surviving cycle.

```asm
; Source    M   X   Instruction       Interpretation
88:B3CD   8   8   LDA $0F
88:B3CF   8   8   BPL $88:B3D5      ; Only a negative marker clears action and step.
88:B3D1   8   8   STZ $02
88:B3D3   8   8   STZ $03
88:B3D5   8   8   JSL $848EEA       ; Advance even on that transition. The next idle setup clears $1F41.
88:B3D9   8   8   RTS
```

### 88:B3DA

Retire a destroyed nose.

```asm
; Source    M   X   Instruction       Interpretation
88:B3DA   8   8   LDA #$80
88:B3DC   8   8   STA $1F41         ; Set the room status byte to $80.
88:B3DF   8   8   JML $828398       ; Clear this slot without visiting the small-effect pool.
```

### 88:B3E3

Attempt a $3B attachment.

```asm
; Source    M   X   Instruction       Interpretation
88:B3E3   8   8   JSL $8282D3       ; Return with Z indicating availability and word X naming the candidate.
```

### 88:B3E7

Create a one-way link and seed the integer position.

```asm
; Source    M   X   Instruction       Interpretation
88:B3E7   8  16   BNE $88:B409      ; On failure skip every store and return. The already committed bounce step prevents another request this cycle.
88:B3E9   8  16   INC $0000,X       ; Activate the zero first word. The initial phase stays zero.
88:B3EC   8  16   LDA #$3B
88:B3EE   8  16   STA $000A,X       ; ID $3B belongs to the 32-byte family.
88:B3F1   8  16   LDA $35
88:B3F3   8  16   CLC
88:B3F4   8  16   ADC #$02          ; Add two to the chosen direction bit.
88:B3F6   8  16   STA $000B,X       ; The resulting child parameter is 2 or 3.
88:B3F9   8  16   REP #$20
88:B3FB  16  16   TDC               ; Transfer the caller direct page, the nose slot address.
88:B3FC  16  16   STA $000C,X       ; Save a raw word pointer in the child. No reciprocal link is stored.
88:B3FF  16  16   LDA $05
88:B401  16  16   STA $0005,X       ; Seed the integer X word.
88:B404  16  16   LDA $08
88:B406  16  16   STA $0008,X       ; Seed Y without initializing the adjacent fractional byte.
88:B409  16  16   SEP #$30          ; Restore byte registers on either outcome.
88:B40B   8   8   RTS
```

### 88:B40C

Separate death fragments from the following attachment.

```asm
; Source    M   X   Instruction       Interpretation
88:B40C   8   8   REP #$10
88:B40E   8  16   LDA $11
88:B410   8  16   ORA #$20
88:B412   8  16   STA $7F838F       ; Rewrite the same global attribute-cache entry used by $3B initialization.
88:B416   8  16   LDY #$000F        ; Begin a descending loop of at most 16 successful fragment requests.
88:B419   8  16   JSL $8282D3
88:B41D   8  16   BNE $88:B44F      ; Stop on the first failed allocation.
88:B41F   8  16   INC $0000,X
88:B422   8  16   LDA #$2B
88:B424   8  16   STA $000A,X       ; The separate fragment ID is $2B.
88:B427   8  16   LDA $11
88:B429   8  16   STA $0011,X
88:B42C   8  16   EOR #$40
88:B42E   8  16   STA $11           ; Alternate the owner attribute bit on each success.
88:B430   8  16   JSL $849086       ; Only a successful request reaches this random draw.
88:B434   8  16   AND #$03
88:B436   8  16   CLC
88:B437   8  16   ADC #$5D
88:B439   8  16   ORA #$80
88:B43B   8  16   STA $000B,X       ; Store a fragment parameter with bit 7 set.
88:B43E   8  16   REP #$20
88:B440  16  16   LDA $05
88:B442  16  16   STA $0005,X
88:B445  16  16   LDA $08
88:B447  16  16   STA $0008,X
88:B44A  16  16   SEP #$20
88:B44C   8  16   DEY
88:B44D   8  16   BPL $88:B419      ; Continue while Y remains nonnegative.
88:B44F   8  16   SEP #$10
88:B451   8   8   RTS
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`
- `docs/bosses/X1.md`
- `XSharp.Bosses.X1/RangdaPart.cs`
- `XSharp.Bosses.X1/RangdaRoom.cs`
- `MegaEDXCore/Research/mmx1-rangda-bangda.json`
- `XSharp.Tests/X1RangdaTests.cs`

## Open questions

- RangdaRoom.Admit reserves room, eyes and nose in order and guards transition on successful admission. The ROM commits the next setup state before requesting the children. Failure to reserve $5F returns without replacing room +$37. The later raw pointer reads make a full pool an important comparison case. Unusual occupancy and its consequences have not been observed.
- RangdaPart.AdvanceNose chooses horizontal sign and exposes the part when it clamps the descent. The ROM schedules action 4 on that update. The next dispatch draws the bit, opens the hit gate and attempts the effect. Only subsequent calls reach the bounce movement helper. This is a local control-flow difference. No live timing comparison or test execution was performed.
- The managed nose method has no corresponding $1928-pool launch at this point. A failed allocation skips the effect entirely. A negative first marker can instead retire an allocated effect before its first follow operation. The attachment does not check the owner before copying integer position. Whether the source slot can be recycled before expiry requires an occupancy trace.
- The managed return-window tests include -8 and +7 and reject +8 and -9. These bounds match the integer comparisons on both axes. Exact subpixel wall response, opening duration, appearance, and the number of active $3B calls depend on state or sequence data outside this review.
