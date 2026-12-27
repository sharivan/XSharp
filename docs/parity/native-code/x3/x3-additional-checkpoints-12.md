# X3 — Doppler III rematch pads and the separate checkpoint 7 route

X3 USA, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. Stage $0C has nine records. The default 12.xlevel exports 0 through 2. Its 84 events agree with the native stream at $3C:F878, including only two type 2 checkpoint markers, both ID $0B. Type 0 ID $0D has eight placements. Their one-based subtypes select (checkpoint, rematch selector) pairs (3,$04), (4,$05), (6,$07), (6,$0B), (5,$08), (6,$06), (8,$0A), (6,$09). Four bosses share checkpoint 6 and a position, making $1FE0 essential to the reload. Checkpoint 7 instead has a direct writer on the progression path when exactly two ownership flags are set, $1FB0 bit 6 is clear and $1FAF is not 5. The rematch completion branches request checkpoint 1 and mark each pad separately. The byte-width assumption follows the immediate actor comparisons, per-byte counters, byte table indexes and explicit width changes at the contact call and loader. Bounded CPU controls now exercise all eight supplied pads at $01:EBB8 (headerless offset $00EBB8) and the reload decision at $00:9C5D (offset $001C5D). With a standing player they choose the new pair at update 50 after initialization at zero. The separate $00:9F96 restore (offset $001F96) reissues both palette and transfer requests for every nonzero tested weapon. Checkpoint 7 remains a separate static route.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $06 rematch checkpoint table | $D86A | 1 | Subtype 1 at $3C:F8E9 (584,1186) selects checkpoint 3 and companion byte $04 at $D876. Its completion mask is $01. Blast Hornet event $53 is placed at $3C:FAE4 (3968,1152). | `01:ECBA`, `01:ECC0`, `39:9CBF`, `39:A159` |
| Bank $06 rematch checkpoint table | $D86B | 1 | Subtype 2 at $3C:F900 (744,1138) selects checkpoint 4 and companion byte $05 at $D877. Its completion mask is $02. Blizzard Buffalo event $52 is placed at $3C:FAAB (3456,1152). | `01:ECBA`, `01:ECC0`, `03:C8E8`, `03:CDAA` |
| Bank $06 rematch checkpoint table | $D86C | 1 | Subtype 3 at $3C:F93C (1032,1138) selects checkpoint 6 and companion byte $07 at $D878. Its completion mask is $04. Toxic Seahorse event $57 is placed at $3C:FA71 (2944,1152). | `01:ECBA`, `01:ECC0`, `13:E4DF`, `13:E51A`, `13:E9D5` |
| Bank $06 rematch checkpoint table | $D86D | 1 | Subtype 4 at $3C:F94C (1192,1186) selects checkpoint 6 and companion byte $0B at $D879. Its completion mask is $08. Neon Tiger event $56 is placed at $3C:FA47 (2944,1152). | `01:ECBA`, `01:ECC0`, `13:DCEE`, `13:DD29`, `13:E3B8` |
| Bank $06 rematch checkpoint table | $D86E | 1 | Subtype 5 at $3C:F8F8 (664,1298) selects checkpoint 5 and companion byte $08 at $D87A. Its completion mask is $10. Volt Catfish event $58 is placed at $3C:FA8E (3200,1152). | `01:ECBA`, `01:ECC0`, `13:EAE3`, `13:F0CC` |
| Bank $06 rematch checkpoint table | $D86F | 1 | Subtype 6 at $3C:F90F (808,1330) selects checkpoint 6 and companion byte $06 at $D87B. Its completion mask is $20. Gravity Beetle event $59 is placed at $3C:FA4E (2944,1152). | `01:ECBA`, `01:ECC0`, `13:F287`, `13:F2CD`, `13:F7CF` |
| Bank $06 rematch checkpoint table | $D870 | 1 | Subtype 7 at $3C:F934 (968,1330) selects checkpoint 8 and companion byte $0A at $D87C. Its completion mask is $40. Tunnel Rhino event $55 is placed at $3C:FAB3 (3968,896). | `01:ECBA`, `01:ECC0`, `3F:E631`, `3F:E66D`, `3F:EB20` |
| Bank $06 rematch checkpoint table | $D871 | 1 | Subtype 8 at $3C:F944 (1112,1298) selects checkpoint 6 and companion byte $09 at $D87D. Its completion mask is $80. Crush Crawfish event $54 is placed at $3C:FA55 (2944,1152). | `01:ECBA`, `01:ECC0`, `03:D090`, `03:D0CC`, `03:D5C1` |
| Type 0 pad direct page | +$01 | 1 | Initialization byte. First entry increments it before testing completion. | `01:EBB8`, `01:EBBC` |
| Type 0 pad direct page | +$02 | 1 | Even phase displacement. Four program-bank words at $01:EC03 select pad behavior. | `01:EBFE`, `01:EC37`, `01:EC60`, `01:EC7C` |
| Type 0 pad direct page | +$0A | 1 | Event ID. The eight pads of stage $0C use $0D. The different $1A handler shares only some phases. | `00:DB00`, `01:EBC7`, `01:EC27`, `01:EC53` |
| Type 0 pad direct page | +$0B | 1 | One-based subtype. The mask lookup uses it directly, while both route tables use subtype minus one. | `01:EBF3`, `01:EC0B`, `01:ECB7`, `01:ECB9` |
| Type 0 pad direct page | +$10 | 1 | Countdown initialized to 24. Decrement before testing zero. | `01:EC80`, `01:ECB3` |
| Type 0 pad direct page | +$20 | 2 | Short pointer $D846 installed before the player collision call. | `01:EBC3`, `01:EC1F` |
| Type 0 pad direct page | +$26 | 1 | Displacement magnitude in whole pixels. Phase 4 increments it and phase 6 reuses the value 24. | `01:EC62`, `01:EC72`, `01:EC8F` |
| Low WRAM | $09DD | 2 | Player integer X. Contact centers it and the motion phases add a signed displacement based on $09CC parity. | `01:EC3D`, `01:ECAD` |
| Low WRAM | $09E0 | 2 | Player integer Y copied from the active pad on contact. | `01:EC42` |
| Low WRAM | $1FAE | 1 | Stage byte. The pad writes no replacement stage. The scripted checkpoint 7 route directly supplies $0C. | `00:A590`, `00:E60D`, `04:D8CF` |
| Low WRAM | $1FB5 | 1 | Checkpoint byte. The pad or scene chooses it, the resolver masks it to eight bits, and rematch completion requests 1. | `01:ECBD`, `00:A595`, `00:E603`, `00:9D3D`, `04:D8EA` |
| Low WRAM | $1FE0 | 1 | Rematch selector. Four bosses at (2944,1152) use this to distinguish checkpoint 6. Tunnel Rhino also tests it at checkpoint 8. The three other pad routes have dedicated positions and go directly to a busy test on rematch. | `01:ECC3`, `00:9B33`, `13:DCEE`, `13:E4DF`, `13:F287`, `03:D090`, `3F:E631` |
| Low WRAM | $1FDA | 1 | One bit for each subtype in ascending order, from $01 for pad 1 to $80 for pad 8. Each rematch completion uses TSB after requesting the hub reload. | `01:EBF8`, `01:EC10`, `39:A159`, `03:CDAA`, `13:E9D5`, `13:E3B8`, `13:F0CC`, `13:F7CF`, `3F:EB20`, `03:D5C1` |
| Low WRAM | $1F36 | 1 | Transition request. In active play zero returns, a positive byte enters the progression timer and $80 requests the pad reload. | `01:ECC8`, `00:9C7B`, `00:9D6D`, `04:D8EF` |
| Low WRAM | $1FB0 | 1 | Bit 6 inhibits the separate checkpoint 7 route. TSB marks it after returning from setup. | `00:9DEC`, `00:9E1C` |
| Low WRAM | $1FAF | 1 | Progress value 5 directly bypasses the ownership test. | `00:9DD8`, `00:9DDB` |
| Low WRAM | $1FBC | 16 | Eight two-byte ownership records. Test bit 6 of the first byte of each record. The resulting count at direct byte $01 must equal 2 for checkpoint 7. | `00:A4A5`, `00:A4AE`, `00:9DE6` |
| Low WRAM | $1F18 | 4 | Initial object, tile, palette and extra byte. Records 3 through 6 and 8 give $02,$00,$00,$03. Record 7 gives $10,$00,$02,$03. Boss admission can replace the object selector. | `00:A1EA`, `00:A1F0`, `00:A1F6`, `00:A1FC` |
| Scheduler direct page | +$D2 | 1 | Main even byte offset into $00:9ADB. $0E performs a reload. $0A instead handles progression. | `00:9AD6`, `00:9C84`, `00:9C8C`, `00:9D74`, `00:A098` |
| Scheduler direct page | +$D3 | 1 | State-local subphase. The normal reload path progresses 0, 2, 4, then resets to 0. Progression uses a separate table. | `00:9C22`, `00:9F1B`, `00:9F28`, `00:A05E`, `00:A09A`, `00:9D79`, `00:9DA7`, `00:9E21` |
| Scheduler direct page | +$D6 | 2 | Two-byte camera target on reload, reused as the positive transition timer and later as a byte delay. | `00:9FED`, `00:A01E`, `00:A029`, `00:9D61`, `00:9DB0` |
| ROM bank $06 | $D84A | 8 | One-hot masks in order $01,$02,$04,$08,$10,$20,$40,$80. Both instructions index from $D849 using the original subtype. | `01:EBF5`, `01:EC0D` |
| ROM bank $06 | $D876 | 8 | First eight bytes of the rematch table, indexed by the same decremented X as the checkpoint table. These are selector values, not checkpoint numbers. | `01:ECC0`, `01:ECC3` |
| ROM bank $06 | $A8FC | 2 | Stage $0C row offset $006E relative to $A8E4. The next row starts at $0080, giving nine word entries. | `00:E615` |
| ROM bank $06 | $A958 | 12 | Six little-endian offsets $05E8,$0608,$0628,$0648,$0668,$0688 select records 3 through 8 at $AECC,$AEEC,$AF0C,$AF2C,$AF4C,$AF6C. Each record spans 32 bytes. | `00:E619`, `00:E61D` |
| ROM bank $06 | $AECC | 192 | Six records in ascending checkpoint order. Player origins are (3888,1024), (3376,1024), (3120,1024), (2864,1024), (2608,1280) and (3888,768). Each camera begins 48 pixels left at the same Y. Only record 4 has distinct horizontal limits, 3328 and 3584. | `00:E61D`, `00:A1E7`, `00:A057` |
| Player snapshot in WRAM | $7F:BE00 | 6 | Saved HP, weapon offset, two stored shot tiers, $0A8F and the nonzero restore gate from $0A96. No seventh byte is included. | `00:9F44`, `00:9F67`, `00:9F96`, `00:9FAB`, `00:9FB1`, `00:9FB8`, `00:9FBF` |
| Player D=$09D8 | +$33 | 1 | Absolute $0A0B. The reload restores the offset before selecting the palette and transfer list. | `00:9F48`, `00:9FA1`, `00:9FCD` |
| Low WRAM | $1F23 | 1 | The fixture supplies 4 after the loader. Zero weapon retains 4 and all nine nonzero offsets clear it. | `00:9FDE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `39:9C80` | `CF D8 04` | encoded | `04:D8CF` | `39:9C7F` | Blast Hornet stage test. |
| `39:9CB8` | `CF D8 04` | encoded | `04:D8CF` | `39:9CB7` | Blast Hornet rematch resource test. |
| `39:9CC3` | `DC B1 00` | encoded | `00:B1DC` | `39:9CC2` | Blast Hornet rematch resource request. |
| `39:A144` | `CF D8 04` | encoded | `04:D8CF` | `39:A143` | Blast Hornet completion stage check. |
| `39:A154` | `E1 D8 04` | encoded | `04:D8E1` | `39:A153` | Blast Hornet requests the hub after a rematch. |
| `03:C8A2` | `CF D8 04` | encoded | `04:D8CF` | `03:C8A1` | Blizzard Buffalo stage test. |
| `03:C8E1` | `CF D8 04` | encoded | `04:D8CF` | `03:C8E0` | Blizzard Buffalo rematch resource test. |
| `03:C8EC` | `DC B1 00` | encoded | `00:B1DC` | `03:C8EB` | Blizzard Buffalo rematch resource request. |
| `03:CD95` | `CF D8 04` | encoded | `04:D8CF` | `03:CD94` | Blizzard Buffalo completion stage check. |
| `03:CDA5` | `E1 D8 04` | encoded | `04:D8E1` | `03:CDA4` | Blizzard Buffalo requests the hub after a rematch. |
| `13:E4D2` | `CF D8 04` | encoded | `04:D8CF` | `13:E4D1` | Toxic Seahorse stage test. |
| `13:E513` | `CF D8 04` | encoded | `04:D8CF` | `13:E512` | Toxic Seahorse rematch resource test. |
| `13:E51E` | `DC B1 00` | encoded | `00:B1DC` | `13:E51D` | Toxic Seahorse rematch resource request. |
| `13:E9C0` | `CF D8 04` | encoded | `04:D8CF` | `13:E9BF` | Toxic Seahorse completion stage check. |
| `13:E9D0` | `E1 D8 04` | encoded | `04:D8E1` | `13:E9CF` | Toxic Seahorse requests the hub after a rematch. |
| `13:DCE1` | `CF D8 04` | encoded | `04:D8CF` | `13:DCE0` | Neon Tiger stage test. |
| `13:DD22` | `CF D8 04` | encoded | `04:D8CF` | `13:DD21` | Neon Tiger rematch resource test. |
| `13:DD2D` | `DC B1 00` | encoded | `00:B1DC` | `13:DD2C` | Neon Tiger rematch resource request. |
| `13:E3A3` | `CF D8 04` | encoded | `04:D8CF` | `13:E3A2` | Neon Tiger completion stage check. |
| `13:E3B3` | `E1 D8 04` | encoded | `04:D8E1` | `13:E3B2` | Neon Tiger requests the hub after a rematch. |
| `13:EAA6` | `CF D8 04` | encoded | `04:D8CF` | `13:EAA5` | Volt Catfish stage test. |
| `13:EADC` | `CF D8 04` | encoded | `04:D8CF` | `13:EADB` | Volt Catfish rematch resource test. |
| `13:EAE7` | `DC B1 00` | encoded | `00:B1DC` | `13:EAE6` | Volt Catfish rematch resource request. |
| `13:F0B7` | `CF D8 04` | encoded | `04:D8CF` | `13:F0B6` | Volt Catfish completion stage check. |
| `13:F0C7` | `E1 D8 04` | encoded | `04:D8E1` | `13:F0C6` | Volt Catfish requests the hub after a rematch. |
| `13:F27A` | `CF D8 04` | encoded | `04:D8CF` | `13:F279` | Gravity Beetle stage test. |
| `13:F2C6` | `CF D8 04` | encoded | `04:D8CF` | `13:F2C5` | Gravity Beetle rematch resource test. |
| `13:F2D1` | `DC B1 00` | encoded | `00:B1DC` | `13:F2D0` | Gravity Beetle rematch resource request. |
| `13:F7BA` | `CF D8 04` | encoded | `04:D8CF` | `13:F7B9` | Gravity Beetle completion stage check. |
| `13:F7CA` | `E1 D8 04` | encoded | `04:D8E1` | `13:F7C9` | Gravity Beetle requests the hub after a rematch. |
| `3F:E671` | `DC B1 00` | encoded | `00:B1DC` | `3F:E670` | Tunnel Rhino rematch resource request. |
| `3F:EB0B` | `CF D8 04` | encoded | `04:D8CF` | `3F:EB0A` | Tunnel Rhino completion stage check. |
| `3F:EB1B` | `E1 D8 04` | encoded | `04:D8E1` | `3F:EB1A` | Tunnel Rhino requests the hub after a rematch. |
| `03:D083` | `CF D8 04` | encoded | `04:D8CF` | `03:D082` | Crush Crawfish stage test. |
| `03:D0D0` | `DC B1 00` | encoded | `00:B1DC` | `03:D0CF` | Crush Crawfish rematch resource request. |
| `03:D5AC` | `CF D8 04` | encoded | `04:D8CF` | `03:D5AB` | Crush Crawfish completion stage check. |
| `03:D5BC` | `E1 D8 04` | encoded | `04:D8E1` | `03:D5BB` | Crush Crawfish requests the hub after a rematch. |
| `00:F4B5` | `04 F5` | `00` | `00:F504` | `00:DB04` | Type 0 ID $0D at byte offset $1A from the program-bank table. |
| `00:F4B3` | `04 F5` | `00` | `00:F504` | `00:DB04` | Type 0 ID $0C shares the veneer. Only $0D occurs in this stage. |
| `00:F505` | `B8 EB 01` | encoded | `01:EBB8` | `00:F504` | Call the pad body with the event direct page. |
| `01:EC03` | `0B EC` | `01` | `01:EC0B` | `01:EC00` | Pad phase 0 checks eligibility and overlap. |
| `01:EC05` | `4C EC` | `01` | `01:EC4C` | `01:EC00` | Pad phase 2 checks player grounding. |
| `01:EC07` | `72 EC` | `01` | `01:EC72` | `01:EC00` | Pad phase 4 increases the offset. |
| `01:EC09` | `B3 EC` | `01` | `01:ECB3` | `01:EC00` | Pad phase 6 counts down to routing. |
| `01:EC20` | `5C CC 04` | encoded | `04:CC5C` | `01:EC1F` | Test the player slot in 16-bit X. |
| `00:9ADF` | `28 9C` | `00` | `00:9C28` | `00:9AD8` | Active update state 4. |
| `00:9AE3` | `5F 9D` | `00` | `00:9D5F` | `00:9AD8` | Positive transition state 8. |
| `00:9AE5` | `79 9D` | `00` | `00:9D79` | `00:9AD8` | Progression state $0A. |
| `00:9AE9` | `1B 9F` | `00` | `00:9F1B` | `00:9AD8` | Reload state $0E for pad travel and hub return. |
| `00:9F20` | `26 9F` | `00` | `00:9F26` | `00:9F1D` | Load the new stage-local checkpoint. |
| `00:9F22` | `13 A0` | `00` | `00:A013` | `00:9F1D` | Move the camera and apply spawn. |
| `00:9F24` | `7E A0` | `00` | `00:A07E` | `00:9F1D` | Return to the active state. |
| `00:9D7E` | `A2 9D` | `00` | `00:9DA2` | `00:9D7B` | Set up the progress delay. |
| `00:9D80` | `B3 9D` | `00` | `00:9DB3` | `00:9D7B` | Wait, then test the ownership flags. |
| `00:9DE3` | `9D A4` | `00` | `00:A49D` | `00:9DE2` | Get the ownership count at direct byte $01. |
| `00:9E10` | `8E A5` | `00` | `00:A58E` | `00:9E0F` | Directly request stage $0C checkpoint 7. |
| `00:A5A4` | `4F A5` | `00` | `00:A54F` | `00:A5A3` | Commit the scripted load. |
| `00:A553` | `C9 A1` | `00` | `00:A1C9` | `00:A552` | Scripted load enters before the HP seed. |
| `00:9B3D` | `C9 A1` | `00` | `00:A1C9` | `00:9B3C` | Ordinary load also seeds HP. |
| `00:9F94` | `D0 A1` | `00` | `00:A1D0` | `00:9F93` | Pad reload bypasses the HP seed. |
| `00:A1E5` | `01 E6` | `00` | `00:E601` | `00:A1E4` | Resolve the byte displacement for the resource reads. |
| `00:A058` | `CC E5 00` | encoded | `00:E5CC` | `00:A057` | Reload subphase 2 applies the selected player record. |
| `00:9FD9` | `4A 80 01` | encoded | `01:804A` | `00:9FD8` | Palette load after a nonzero restored weapon. Sample Y=$52 for Hyper Charge. |
| `00:9FE2` | `D4 DC 04` | encoded | `04:DCD4` | `00:9FE1` | Refresh staged transfers through the changed-weapon branch, separate from the palette selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB00

Dispatch the type 0 actor by its byte ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DB00   8   8   LDA $0A           ; Read actor +$0A in byte mode.
00:DB02   8   8   ASL A             ; Double the ID for a word offset.
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)     ; ID $0D reaches $00:F4B5. ID $0C shares this target but has no placement here.
```

### 00:F504

Enter the ordinary transporter routine.

```asm
; Source    M   X   Instruction       Interpretation
00:F504   8   8   JSL $01EBB8       ; Long-call the actor with its direct page installed.
00:F508   8   8   RTS               ; Return to the slot loop after the actor's RTL.
```

### 01:EBB8

Set up the pad before checking availability.

```asm
; Source    M   X   Instruction       Interpretation
01:EBB8   8   8   LDX $01
01:EBBA   8   8   BNE $01:EBFE      ; An initialized pad goes directly to its phase dispatcher.
01:EBBC   8   8   INC $01           ; Advance +$01 once.
01:EBBE   8   8   REP #$20          ; Widen only A for the contact pointer.
01:EBC0  16   8   LDA #$D846
01:EBC3  16   8   STA $20           ; Save $D846 at +$20 and resume byte mode.
01:EBC5  16   8   SEP #$20
01:EBC7   8   8   LDA $0A
01:EBC9   8   8   CMP #$1A
01:EBCB   8   8   BNE $01:EBF3      ; Event $0D takes this branch, skipping the separate $1A admission logic.
```

### 01:EBE6

Remove a completed pad at initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:EBE6   8   8   JML $02D928       ; A masked completion bit prevents admission.
```

### 01:EBF3

Reject a completed rematch on the first call.

```asm
; Source    M   X   Instruction       Interpretation
01:EBF3   8   8   LDX $0B           ; Use the one-based subtype unchanged.
01:EBF5   8   8   LDA $D849,X       ; For subtype 1 the actual mask is at $06:D84A.
01:EBF8   8   8   BIT $1FDA
01:EBFB   8   8   BNE $01:EBE6      ; A bit already present in $1FDA removes this actor. Otherwise the first update returns.
01:EBFD   8   8   RTL
```

### 01:EBFE

Dispatch four pad phases.

```asm
; Source    M   X   Instruction       Interpretation
01:EBFE   8   8   LDX $02
01:EC00   8   8   JMP ($EC03,X)     ; Even offsets 0 through 6 select contact, landing, outward motion and return countdown.
```

### 01:EC0B

Test the mask and player contact before activating the pad.

```asm
; Source    M   X   Instruction       Interpretation
01:EC0B   8   8   LDX $0B
01:EC0D   8   8   LDA $D849,X
01:EC10   8   8   BIT $1FDA
01:EC13   8   8   BNE $01:EC4B      ; A completed pad now returns without calling removal again.
01:EC15   8   8   LDA $0A60
01:EC18   8   8   BNE $01:EC4B      ; A nonzero $0A60 blocks activation.
01:EC1A   8   8   REP #$10          ; Widen the index to pass the player slot.
01:EC1C   8  16   LDX #$09D8
01:EC1F   8  16   JSL $04CC5C       ; D=$1518, X=$09D8. With pointers $06:D846 and $06:B404 and no flips, carry is set for player minus pad X in -8..8 and Y in -33..35. Subpixel bytes are independent.
01:EC23   8  16   SEP #$10          ; Restore byte indexes without disturbing carry.
01:EC25   8   8   BCC $01:EC4B      ; Clear carry means no activation.
01:EC27   8   8   LDA $0A
01:EC29   8   8   CMP #$1A
01:EC2B   8   8   BNE $01:EC35      ; ID $0D skips the special $1A check and counter increment.
01:EC2D   8   8   LDA $0A8E
01:EC30   8   8   BNE $01:EC4B
01:EC32   8   8   INC $1F4F
01:EC35   8   8   LDA #$02
01:EC37   8   8   STA $02           ; Advance to the landing wait.
01:EC39   8   8   REP #$20
01:EC3B  16   8   LDA $05
01:EC3D  16   8   STA $09DD         ; Center player X on pad X.
01:EC40  16   8   LDA $08
01:EC42  16   8   STA $09E0         ; Copy integer Y as well.
01:EC45  16   8   SEP #$20
01:EC47   8   8   JSL $04D1CA       ; A live player with no conflicting lock receives $0A7B=$9E. A grounded consumption in the fixture enters $1E/04.
01:EC4B   8   8   RTL
```

### 01:EC4C

Wait for grounding and lock horizontal camera limits.

```asm
; Source    M   X   Instruction       Interpretation
01:EC4C   8   8   LDA $0A03
01:EC4F   8   8   BIT #$04
01:EC51   8   8   BEQ $01:EC71      ; Wait until bit 2 of $0A03 is set.
01:EC53   8   8   LDA $0A
01:EC55   8   8   CMP #$1A
01:EC57   8   8   BNE $01:EC5E      ; Skip the $1A-only write to $1F5D.
01:EC59   8   8   LDA #$02
01:EC5B   8   8   TSB $1F5D
01:EC5E   8   8   LDA #$04
01:EC60   8   8   STA $02           ; Select phase 4 and clear the movement counter.
01:EC62   8   8   STZ $26
01:EC64   8   8   REP #$20
01:EC66  16   8   LDA $1E5D
01:EC69  16   8   STA $1E6E         ; Copy current camera X to the left limit.
01:EC6C  16   8   STA $1E70         ; Use the same value for the right limit.
01:EC6F  16   8   SEP #$20
01:EC71   8   8   RTL
```

### 01:EC72

Increase the offset before starting the return countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:EC72   8   8   INC $26           ; Advance the byte from zero.
01:EC74   8   8   LDA $26
01:EC76   8   8   CMP #$18
01:EC78   8   8   BCC $01:EC8D      ; Values 1 through 23 use the signed displacement routine.
01:EC7A   8   8   LDA #$06
01:EC7C   8   8   STA $02           ; Value 24 advances to phase 6.
01:EC7E   8   8   LDA #$18
01:EC80   8   8   STA $10           ; Start a separate 24-dispatch countdown.
01:EC82   8   8   JSL $04D19E       ; At magnitude 24 the previous X stands. The test sees $9C at $0A7B, consumed into player $1C/00.
01:EC86   8   8   INC $0A07         ; Increment $0A07 modulo 256 and clear $09E6. The pad made no further contact check after entering phase 2.
01:EC89   8   8   STZ $09E6
01:EC8C   8   8   RTL
```

### 01:EC8D

Apply the alternating displacement shared by both motion phases.

```asm
; Source    M   X   Instruction       Interpretation
01:EC8D   8   8   REP #$20          ; Widen A for the calculation.
01:EC8F  16   8   LDA $26
01:EC91  16   8   AND #$00FF        ; Retain only actor +$26 from the word load.
01:EC94  16   8   STA $0000
01:EC97  16   8   LDA $09CC
01:EC9A  16   8   LSR A
01:EC9B  16   8   BCC $01:ECA7      ; An even global counter leaves the offset positive.
01:EC9D  16   8   LDA $0000
01:ECA0  16   8   EOR #$FFFF
01:ECA3  16   8   INC A
01:ECA4  16   8   STA $0000         ; For odd parity save its 16-bit two's complement.
01:ECA7  16   8   LDA $0000
01:ECAA  16   8   CLC
01:ECAB  16   8   ADC $05
01:ECAD  16   8   STA $09DD         ; Replace player X with pad X plus this signed offset. Phase 6 keeps the magnitude at 24.
01:ECB0  16   8   SEP #$20
01:ECB2   8   8   RTL
```

### 01:ECB3

Commit the checkpoint and independent boss selector.

```asm
; Source    M   X   Instruction       Interpretation
01:ECB3   8   8   DEC $10
01:ECB5   8   8   BNE $01:EC8D      ; Nonzero time reuses magnitude 24. Zero skips that write and preserves the previous signed excursion.
01:ECB7   8   8   LDX $0B
01:ECB9   8   8   DEX               ; Convert the subtype from one-based to zero-based for both tables.
01:ECBA   8   8   LDA $D86A,X       ; Read the checkpoint number from bank $06.
01:ECBD   8   8   STA $1FB5         ; Store the checkpoint without changing $1FAE.
01:ECC0   8   8   LDA $D876,X       ; Read the second table with the same X.
01:ECC3   8   8   STA $1FE0         ; Save the rematch selector separately.
01:ECC6   8   8   LDA #$80
01:ECC8   8   8   STA $1F36         ; Request the negative transition path with $80.
01:ECCB   8   8   RTL
```

### 00:9AD6

Connect the gameplay states to both routes.

```asm
; Source    M   X   Instruction       Interpretation
00:9AD6   8   8   LDX $D2
00:9AD8   8   8   JMP ($9ADB,X)     ; Byte $D2 indexes bank-zero words. Offsets 4, 8, $0A and $0E matter here.
```

### 00:9C16

Establish the normal active state and its initial subphase.

```asm
; Source    M   X   Instruction       Interpretation
00:9C16   8   8   JSR $DD59
00:9C19   8   8   LDA $1CF8
00:9C1C   8   8   BNE $00:9C27      ; Nonzero $1CF8 delays handoff.
00:9C1E   8   8   LDA #$04
00:9C20   8   8   STA $D2           ; Set active state 4.
00:9C22   8   8   STZ $D3           ; Clear the subphase.
00:9C24   8   8   INC $1F39
00:9C27   8   8   RTS
```

### 00:9C28

Account for the early active-state gate.

```asm
; Source    M   X   Instruction       Interpretation
00:9C28   8   8   LDA $1F32
00:9C2B   8   8   BPL $00:9C40      ; Skip the masked test for nonnegative $1F32.
00:9C2D   8   8   INC $1F32
00:9C30   8   8   LDA #$80
00:9C32   8   8   TSB $1F32         ; Preserve the high bit after incrementing.
00:9C35   8   8   LDA $1F32
00:9C38   8   8   AND $1F33
00:9C3B   8   8   BEQ $00:9C40      ; Continue on a zero masked value.
00:9C3D   8   8   JMP $9C99         ; Otherwise defer the transition check.
```

### 00:9C40

Run the active update before examining transition flags.

```asm
; Source    M   X   Instruction       Interpretation
00:9C40   8   8   LDA $1F24
00:9C43   8   8   BNE $00:9C48      ; Skip $E49E with a nonzero $1F24.
00:9C45   8   8   JSR $E49E
00:9C48   8   8   LDA $1F37
00:9C4B   8   8   BNE $00:9C9A      ; A nonzero $1F37 diverts before the transition check.
00:9C4D   8   8   JSL $04BE35
00:9C51   8   8   JSR $D957         ; Run the shared update before checking the player.
00:9C54   8   8   JSR $DE3A
00:9C57   8   8   JSR $A2FA
00:9C5A   8   8   JSR $DD59
00:9C5D   8   8   STZ $1F71
00:9C60   8   8   LDA $09FF
00:9C63   8   8   BNE $00:9C7B      ; Nonzero HP reaches $1F36.
00:9C65   8   8   LDA #$06
00:9C67   8   8   STA $D2           ; Zero HP selects state 6 first.
00:9C69   8   8   LDA #$F0
00:9C6B   8   8   STA $D6
00:9C6D   8   8   REP #$20
00:9C6F  16   8   STZ $0A0E         ; Clear three consecutive words on that different path.
00:9C72  16   8   STZ $0A10
00:9C75  16   8   STZ $0A12
00:9C78  16   8   SEP #$20
00:9C7A   8   8   RTS
```

### 00:9C7B

Select the reload path by the sign of the transition request.

```asm
; Source    M   X   Instruction       Interpretation
00:9C7B   8   8   LDA $1F36
00:9C7E   8   8   BEQ $00:9C99      ; Zero returns to the active loop.
00:9C80   8   8   BPL $00:9C8A      ; A positive value uses the separate end-of-stage timer.
00:9C82   8   8   LDA #$0E
00:9C84   8   8   STA $D2           ; A pad's $80 selects state $0E, leaving $D3 untouched.
00:9C86   8   8   STZ $1F24         ; Clear $1F24 on handoff.
00:9C89   8   8   RTS
```

### 00:9C8A

Arm the positive transition timer separately.

```asm
; Source    M   X   Instruction       Interpretation
00:9C8A   8   8   LDA #$08
00:9C8C   8   8   STA $D2           ; A positive status selects state 8.
00:9C8E   8   8   STZ $1F24
00:9C91   8   8   LDA #$E0
00:9C93   8   8   STA $D6           ; Seed the low countdown byte.
00:9C95   8   8   LDA #$01
00:9C97   8   8   STA $D7           ; Complete word $01E0.
00:9C99   8   8   RTS               ; Zero status also returns here.
```

### 00:9F1B

Dispatch the reload subphase.

```asm
; Source    M   X   Instruction       Interpretation
00:9F1B   8   8   LDX $D3
00:9F1D   8   8   JMP ($9F20,X)     ; Three word entries use $D3 offsets 0, 2 and 4.
```

### 00:9F26

Keep player state across the shorter reload route.

```asm
; Source    M   X   Instruction       Interpretation
00:9F26   8   8   LDA #$02
00:9F28   8   8   STA $D3           ; Advance the subphase before setup.
00:9F2A   8   8   JSR $8641
00:9F2D   8   8   LDA #$F1
00:9F2F   8   8   JSR $8579
00:9F32   8   8   LDA #$20
00:9F34   8   8   JSR $81C0
00:9F37   8   8   LDX #$00
00:9F39   8   8   JSR $87D7         ; Run both initialization passes with X zero then one.
00:9F3C   8   8   LDX #$01
00:9F3E   8   8   JSR $87D7
00:9F41   8   8   LDA $09FF
00:9F44   8   8   STA $7FBE00       ; Save HP in the first of six bytes at $7F:BE00.
00:9F48   8   8   LDA $0A0B
00:9F4B   8   8   STA $7FBE01       ; Save $0A0B independently.
00:9F4F   8   8   LDA $0A66
00:9F52   8   8   STA $7FBE02
00:9F56   8   8   LDA $0A67
00:9F59   8   8   STA $7FBE03
00:9F5D   8   8   LDA $0A8F
00:9F60   8   8   STA $7FBE04
00:9F64   8   8   LDA $0A96
00:9F67   8   8   STA $7FBE05       ; The last saved byte controls the optional restore.
00:9F6B   8   8   JSR $85C5
00:9F6E   8   8   JSR $8841
00:9F71   8   8   JSR $8824
00:9F74   8   8   LDY #$20
00:9F76   8   8   JSR $B47A
00:9F79   8   8   JSR $86F5
00:9F7C   8   8   JSR $8162
00:9F7F   8   8   LDA #$00
00:9F81   8   8   STA $7F8400
00:9F85   8   8   REP #$20
00:9F87  16   8   LDA $09D6
00:9F8A  16   8   STA $7F8406       ; Preserve the two-byte random state.
00:9F8E  16   8   SEP #$20
00:9F90   8   8   JSR $DD5E         ; Invoke the shared reset.
00:9F93   8   8   JSR $A1D0         ; Enter at $A1D0, skipping the $A1C9 HP seed and the normal $9B33 selector clear.
00:9F96   8   8   LDA $7FBE00
00:9F9A   8   8   STA $09FF         ; Restore the first saved byte as HP even when no weapon was selected.
00:9F9D   8   8   LDA $7FBE01
00:9FA1   8   8   STA $0A0B         ; Restore the saved weapon offset at $0A0B. The tested values are $00, $02, ... $12.
00:9FA4   8   8   LDA $0A0B
00:9FA7   8   8   CMP #$12
00:9FA9   8   8   BNE $00:9FCB      ; Only Hyper Charge ($12) can restore the two stock bytes and $0A8F from this snapshot.
00:9FAB   8   8   LDA $7FBE05
00:9FAF   8   8   BEQ $00:9FCB      ; Zero saved $0A96 skips that restore.
00:9FB1   8   8   LDA $7FBE02
00:9FB5   8   8   STA $0A66
00:9FB8   8   8   LDA $7FBE03
00:9FBC   8   8   STA $0A67
00:9FBF   8   8   LDA $7FBE04
00:9FC3   8   8   STA $0A8F
00:9FC6   8   8   LDA #$06
00:9FC8   8   8   STA $0A96         ; A nonzero saved $0A96 selects 6 here regardless of the original nonzero value.
```

### 00:9FCB

Resume the selected weapon after the shorter checkpoint reload. Headerless offset $001FCB.

```asm
; Source    M   X   Instruction       Interpretation
00:9FCB   8   8   SEP #$30          ; Force byte widths after both restore branches. Use D=0, DBR=$06, binary arithmetic.
00:9FCD   8   8   LDA $0A0B         ; Read the restored even offset. Zero bypasses both requests and leaves $1F23 alone.
00:9FD0   8   8   BEQ $00:9FE5
00:9FD2   8   8   LDX #$30          ; X=$30. The palette service doubles this selector internally.
00:9FD4   8   8   CLC               ; Discard carry from the earlier $12 comparison before forming the byte offset.
00:9FD5   8   8   ADC #$40
00:9FD7   8   8   TAY
00:9FD8   8   8   JSL $01804A       ; Y=$40+weapon. The ten fixtures cover zero and every even offset through Hyper Charge. Nonzero offsets set $A1 in the empty-queue setup.
00:9FDC   8   8   SEP #$30          ; Make byte widths explicit again. X and Y are scratch.
00:9FDE   8   8   STZ $1F23         ; Clear $1F23 only on the nonzero branch. This store leaves P unchanged.
00:9FE1   8   8   JSL $04DCD4       ; The changed-weapon service derives a different Y=$3E+weapon and reaches $00:872F. Control then rejoins the common camera path at $00:9FE5.
```

### 00:9FE5

Offset the camera from the loaded checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:9FE5   8   8   JSR $DD59
00:9FE8   8   8   REP #$20
00:9FEA  16   8   LDA $1E60
00:9FED  16   8   STA $D6           ; Save loaded camera Y for the next phase.
00:9FEF  16   8   SEC
00:9FF0  16   8   SBC #$0100
00:9FF3  16   8   STA $1E60         ; Start 256 pixels above that target.
00:9FF6  16   8   SEC
00:9FF7  16   8   SBC #$0020
00:9FFA  16   8   STA $1E7C         ; Set the second Y value another 32 pixels higher.
00:9FFD  16   8   SEP #$20
```

### 00:A013

Approach saved Y in steps of 32.

```asm
; Source    M   X   Instruction       Interpretation
00:A013   8   8   REP #$21          ; Clear carry and use word A.
00:A015  16   8   LDA $1E60
00:A018  16   8   ADC #$0020
00:A01B  16   8   STA $1E60         ; Store each proposed Y.
00:A01E  16   8   CMP $D6
00:A020  16   8   BEQ $00:A024      ; Equality still takes the update path.
00:A022  16   8   BPL $00:A029      ; A positive nonzero difference finishes the move.
00:A024  16   8   SEP #$20
00:A026   8   8   JMP $DE3A         ; Tail-call the shared update while approaching the target.
```

### 00:A029

Install the selected spawn after camera movement.

```asm
; Source    M   X   Instruction       Interpretation
00:A029  16   8   LDA $D6
00:A02B  16   8   STA $1E60         ; Restore the target after passing it.
00:A02E  16   8   STA $1E7C         ; Reset the companion Y to the same value.
00:A031  16   8   LDA $09D6
00:A034  16   8   STA $7F8406
00:A038  16   8   LDA #$0060
00:A03B  16   8   STA $1E80
00:A03E  16   8   LDA #$0080
00:A041  16   8   STA $1E82
00:A044  16   8   LDA #$0080
00:A047  16   8   STA $1E84
00:A04A  16   8   LDA #$0080
00:A04D  16   8   STA $1E86
00:A050  16   8   SEP #$20
00:A052   8   8   PHD
00:A053   8   8   PEA $09D8
00:A056   8   8   PLD               ; Select the player slot as direct page.
00:A057   8   8   JSL $00E5CC       ; The spawn reader performs a fresh checkpoint lookup and reads integer X and Y.
00:A05B   8   8   PLD               ; Restore the previous direct page.
00:A05C   8   8   LDA #$04
00:A05E   8   8   STA $D3           ; Enter subphase 4.
00:A060   8   8   STA $1F45
00:A063   8   8   STA $1F4F
00:A066   8   8   LDA $1FAE
00:A069   8   8   CMP #$0A
00:A06B   8   8   BCS $00:A07B      ; Stage $0C takes the common transfer at $A07B.
```

### 00:A07B

Leave the completed camera phase.

```asm
; Source    M   X   Instruction       Interpretation
00:A07B   8   8   JMP $8669         ; Tail-transfer to the shared display step.
```

### 00:A07E

Run the final reload passes under saved status.

```asm
; Source    M   X   Instruction       Interpretation
00:A07E   8   8   PHP
00:A07F   8   8   PHD
00:A080   8   8   JSR $DB07         ; Call the shared actor pass.
00:A083   8   8   JSR $DFC6
00:A086   8   8   JSR $E0C6
00:A089   8   8   PLD               ; Restore the scheduler direct page.
00:A08A   8   8   PLP               ; Restore saved flags before examining progress.
```

### 00:A08B

Return to gameplay after the reload gate.

```asm
; Source    M   X   Instruction       Interpretation
00:A08B   8   8   JSR $DD59
00:A08E   8   8   LDA $B4
00:A090   8   8   AND #$0F
00:A092   8   8   CMP #$0F
00:A094   8   8   BNE $00:A0A4      ; Only low nibble $0F advances to active play.
00:A096   8   8   LDA #$04
00:A098   8   8   STA $D2           ; Set active state 4.
00:A09A   8   8   STZ $D3           ; Clear the subphase for future reloads.
00:A09C   8   8   INC $1F39
00:A09F   8   8   LDX #$40
00:A0A1   8   8   JMP $81B9         ; Hand off to the shared tail.
```

### 00:A0A4

Wait in subphase 4.

```asm
; Source    M   X   Instruction       Interpretation
00:A0A4   8   8   RTS               ; The low nibble has not reached $0F.
```

### 00:9B2E

Distinguish a fresh stage from a rematch reload.

```asm
; Source    M   X   Instruction       Interpretation
00:9B2E   8   8   LDA $1FB6
00:9B31   8   8   BNE $00:9B3C      ; Existing initialization skips the clear.
00:9B33   8   8   STZ $1FE0         ; Clear the selector and its neighbor only on this fresh-stage branch.
00:9B36   8   8   STZ $1FE1
00:9B39   8   8   JSR $DD5E
00:9B3C   8   8   JSR $A1C9         ; This caller uses the normal HP-seeding loader entry.
00:9B3F   8   8   LDA #$01
00:9B41   8   8   STA $1FB6         ; Mark initialization complete.
```

### 00:9D1C

Normalize a nonzero checkpoint on the remaining-life branch.

```asm
; Source    M   X   Instruction       Interpretation
00:9D1C   8   8   LDA $1FB4
00:9D1F   8   8   BEQ $00:9D56      ; No remaining lives bypass this block.
00:9D21   8   8   DEC $1FB4         ; Debit one life and reset the main state and subphase.
00:9D24   8   8   LDA #$04
00:9D26   8   8   STA $D1
00:9D28   8   8   STZ $D2
00:9D2A   8   8   STZ $D3
00:9D2C   8   8   JSR $8641
00:9D2F   8   8   LDA $1FAE
00:9D32   8   8   CMP #$0C
00:9D34   8   8   BNE $00:9D40      ; Limit this normalization to stage $0C.
00:9D36   8   8   LDA $1FB5
00:9D39   8   8   BEQ $00:9D40      ; Keep zero unchanged.
00:9D3B   8   8   LDA #$01
00:9D3D   8   8   STA $1FB5         ; Any nonzero checkpoint is replaced by 1 on this route.
```

### 00:9D5F

Advance from the positive transition timer to progression.

```asm
; Source    M   X   Instruction       Interpretation
00:9D5F   8   8   REP #$20
00:9D61  16   8   DEC $D6
00:9D63  16   8   SEP #$20
00:9D65   8   8   BEQ $00:9D72      ; Countdown expiry enters state $0A.
00:9D67   8   8   JSR $D957
00:9D6A   8   8   JSR $DD59
00:9D6D   8   8   LDA $1F36
00:9D70   8   8   BPL $00:9D78      ; If time remains, a negative request can also advance.
00:9D72   8   8   LDA #$0A
00:9D74   8   8   STA $D2           ; Select progression state $0A.
00:9D76   8   8   STZ $D3           ; Reset its subphase.
00:9D78   8   8   RTS
```

### 00:9D79

Dispatch the progression subphase.

```asm
; Source    M   X   Instruction       Interpretation
00:9D79   8   8   LDX $D3
00:9D7B   8   8   JMP ($9D7E,X)     ; Follow offsets zero and two to the ownership check.
```

### 00:9DA2

Set up progression and the delay before testing ownership.

```asm
; Source    M   X   Instruction       Interpretation
00:9DA2   8   8   STZ $1FB6         ; Mark a fresh stage for future initialization.
00:9DA5   8   8   LDA #$02
00:9DA7   8   8   STA $D3           ; Select subphase 2.
00:9DA9   8   8   LDY #$02
00:9DAB   8   8   JSR $8561
00:9DAE   8   8   LDA #$3C
00:9DB0   8   8   STA $D6           ; Load sixty updates.
00:9DB2   8   8   RTS
```

### 00:9DB3

Check progression after the delay.

```asm
; Source    M   X   Instruction       Interpretation
00:9DB3   8   8   DEC $D6
00:9DB5   8   8   BNE $00:9DB2      ; Wait at the prior RTS until the countdown expires.
00:9DB7   8   8   LDA #$04
00:9DB9   8   8   STA $D3           ; Prepare the next subphase.
00:9DBB   8   8   LDA #$3C
00:9DBD   8   8   STA $D6
00:9DBF   8   8   JSR $8641
00:9DC2   8   8   STZ $09D1
00:9DC5   8   8   JSR $A52B
00:9DC8   8   8   LDA $1FD5
00:9DCB   8   8   BNE $00:9DD5      ; Nonzero $1FD5 skips the optional service.
00:9DCD   8   8   LDA $1FAE
00:9DD0   8   8   BEQ $00:9DD5      ; Stage zero also skips that service.
00:9DD2   8   8   JSR $A5C5
00:9DD5   8   8   JSR $A52B
00:9DD8   8   8   LDA $1FAF
00:9DDB   8   8   CMP #$05
00:9DDD   8   8   BNE $00:9DE2      ; All progress values except 5 reach the count test.
00:9DDF   8   8   JMP $9E36         ; Progress value 5 bypasses the checkpoint 7 route.
```

### 00:9DE2

Select the independent checkpoint 7 route.

```asm
; Source    M   X   Instruction       Interpretation
00:9DE2   8   8   JSR $A49D         ; Build the ownership bitmap and count.
00:9DE5   8   8   TAY
00:9DE6   8   8   LDA $01           ; Read the count rather than the bitmap left in A.
00:9DE8   8   8   CMP #$02
00:9DEA   8   8   BNE $00:9DF3      ; Require exactly two set ownership flags.
00:9DEC   8   8   BIT $1FB0
00:9DEF   8   8   BVS $00:9DF3      ; BIT feeds bit 6 of $1FB0 into overflow. An already set bit takes another path.
00:9DF1   8   8   BRA $00:9E0A      ; With the one-shot bit clear, enter the scripted setup.
```

### 00:9E0A

Load the special scene and then latch the one-shot bit.

```asm
; Source    M   X   Instruction       Interpretation
00:9E0A   8   8   LDA #$1B
00:9E0C   8   8   JSR $84CA
00:9E0F   8   8   JSR $A58E         ; Explicitly select stage $0C and checkpoint 7 through $A58E.
00:9E12   8   8   LDY #$1C
00:9E14   8   8   JSR $B47A
00:9E17   8   8   JSR $8162
00:9E1A   8   8   LDA #$40
00:9E1C   8   8   TSB $1FB0         ; Set bit 6 only after the setup calls return.
00:9E1F   8   8   LDA #$0C
00:9E21   8   8   STA $D3           ; Set progression subphase $0C.
00:9E23   8   8   RTS
```

### 00:A49D

Count ownership flags independently of stage markers.

```asm
; Source    M   X   Instruction       Interpretation
00:A49D   8   8   STZ $00           ; Clear the bitmap and count in direct page zero.
00:A49F   8   8   STZ $01
00:A4A1   8   8   LDX #$0E          ; Start at offset 14, descending by two over eight entries.
00:A4A3   8   8   ASL $00
00:A4A5   8   8   BIT $1FBC,X
00:A4A8   8   8   BVC $00:A4B0      ; A clear bit 6 contributes nothing.
00:A4AA   8   8   LDA #$01
00:A4AC   8   8   TSB $00
00:A4AE   8   8   INC $01           ; Each set bit increments the count once.
00:A4B0   8   8   DEX
00:A4B1   8   8   DEX
00:A4B2   8   8   BPL $00:A4A3      ; Repeat through offset zero.
00:A4B4   8   8   LDA $00
00:A4B6   8   8   CMP #$FF          ; Compare the bitmap to $FF. The checkpoint 7 caller reads the separate count.
00:A4B8   8   8   RTS
```

### 00:A58E

Install checkpoint 7 without the rematch pad table.

```asm
; Source    M   X   Instruction       Interpretation
00:A58E   8   8   LDA #$0C
00:A590   8   8   STA $1FAE         ; Set the stage directly to $0C.
00:A593   8   8   LDA #$07
00:A595   8   8   STA $1FB5         ; Set checkpoint 7 explicitly.
00:A598   8   8   JSR $A52B         ; Prepare the shared reset.
00:A59B   8   8   LDY #$0A
00:A59D   8   8   JSR $B47A
00:A5A0   8   8   JSR $8162
00:A5A3   8   8   JMP $A54F         ; Enter the loader wrapper by tail jump.
```

### 00:A54F

Load the selected stage and arrange its initial camera Y.

```asm
; Source    M   X   Instruction       Interpretation
00:A54F   8   8   JSR $DD5E         ; Run the shared reset.
00:A552   8   8   JSR $A1C9         ; Call the normal loader entry.
00:A555   8   8   LDA #$04
00:A557   8   8   STA $1F23
00:A55A   8   8   STA $1F22
00:A55D   8   8   JSR $8162
00:A560   8   8   REP #$20
00:A562  16   8   LDA $1E60
00:A565  16   8   STA $D6           ; Keep the target camera Y.
00:A567  16   8   SEC
00:A568  16   8   SBC #$0100
00:A56B  16   8   STA $1E60         ; Begin one vertical page above the target.
00:A56E  16   8   SEC
00:A56F  16   8   SBC #$0020
00:A572  16   8   STA $1E7C         ; Set the other Y word 32 pixels above that.
00:A575  16   8   SEP #$20
00:A577   8   8   RTS
```

### 00:A1C9

Seed HP on the ordinary entry.

```asm
; Source    M   X   Instruction       Interpretation
00:A1C9   8   8   REP #$10          ; Widen indexes before the common code.
00:A1CB   8  16   LDA #$A0
00:A1CD   8  16   STA $09FF         ; Store $A0. The reload path bypasses this write.
```

### 00:A1D0

Read the four resource bytes for either route.

```asm
; Source    M   X   Instruction       Interpretation
00:A1D0   8   8   REP #$10          ; REP ensures 16-bit indexes on the reload entry. The fall-through from $A1C9 arrives with wide X already.
00:A1D2   8  16   LDA #$09
00:A1D4   8  16   STA $00CF
00:A1D7   8  16   LDA #$51
00:A1D9   8  16   STA $2107
00:A1DC   8  16   LDA #$59
00:A1DE   8  16   STA $2108
00:A1E1   8  16   STZ $09D1
00:A1E4   8  16   JSR $E601         ; Resolve the current stage and checkpoint, returning byte A and word X.
00:A1E7   8  16   LDA $A8E4,X
00:A1EA   8  16   STA $1F18         ; Copy object selector to $1F18.
00:A1ED   8  16   LDA $A8E5,X
00:A1F0   8  16   STA $1F19         ; Copy tile selector.
00:A1F3   8  16   LDA $A8E6,X
00:A1F6   8  16   STA $1F1A         ; Copy palette selector.
00:A1F9   8  16   LDA $A8E7,X
00:A1FC   8  16   STA $1F1B         ; Copy the fourth byte independently.
00:A1FF   8  16   SEP #$10          ; Restore byte indexes.
```

### 00:E601

Resolve a stage and checkpoint to a record displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:E601   8  16   REP #$20          ; Only A widens here. The caller already established 16-bit X.
00:E603  16  16   LDA $1FB5
00:E606  16  16   AND #$00FF
00:E609  16  16   ASL A
00:E60A  16  16   STA $0000         ; Save twice the unsigned checkpoint byte.
00:E60D  16  16   LDA $1FAE
00:E610  16  16   AND #$00FF
00:E613  16  16   ASL A
00:E614  16  16   TAX
00:E615  16  16   LDA $A8E4,X       ; Index the directory with twice the stage. Stage $0C gives row offset $006E.
00:E618  16  16   CLC
00:E619  16  16   ADC $0000         ; Add twice the checkpoint number.
00:E61C  16  16   TAX
00:E61D  16  16   LDA $A8E4,X       ; Read a second relative word from the same table.
00:E620  16  16   TAX               ; X is the displacement from $06:A8E4, without a row-bounds check.
00:E621  16  16   SEP #$20          ; Narrow A only.
00:E623   8  16   RTS
```

### 04:D8CF

Test rematch stage for the boss controllers.

```asm
; Source    M   X   Instruction       Interpretation
04:D8CF   8   8   LDA $1FAE         ; Load the current stage byte.
04:D8D2   8   8   CMP #$0C          ; The equality flag for $0C survives RTL.
04:D8D4   8   8   RTL
```

### 04:D8E1

Request the hub after a successful rematch.

```asm
; Source    M   X   Instruction       Interpretation
04:D8E1   8   8   LDA $8917
04:D8E4   8   8   JSL $0084BC       ; Invoke the shared service before committing the return.
04:D8E8   8   8   LDA #$01
04:D8EA   8   8   STA $1FB5         ; Set checkpoint 1 without consulting either pad table.
04:D8ED   8   8   LDA #$80
04:D8EF   8   8   STA $1F36         ; Set $1F36 to $80 to request the same reload path.
04:D8F2   8   8   RTL
```

### 39:9C7F

Blast Hornet stage gate for pad 1.

```asm
; Source    M   X   Instruction       Interpretation
39:9C7F   8   8   JSL $04D8CF       ; Compare the stage with $0C.
39:9C83   8   8   BEQ $39:9C8D      ; A rematch goes directly to the room wait. There is no intervening selector comparison here.
39:9C85   8   8   BIT $1FBE
39:9C88   8   8   BVC $39:9C92      ; The normal-room clear flag has a separate admission path.
39:9C8A   8   8   JMP $A143         ; An already cleared ordinary room bypasses admission.
```

### 39:9C8D

Blast Hornet waits for the room.

```asm
; Source    M   X   Instruction       Interpretation
39:9C8D   8   8   LDA $09DA         ; The placed event origin is (3968,1152).
39:9C90   8   8   BNE $39:9CC6      ; Nonzero $09DA postpones admission.
```

### 39:9CB7

Blast Hornet switches to the rematch object set.

```asm
; Source    M   X   Instruction       Interpretation
39:9CB7   8   8   JSL $04D8CF       ; Repeat the stage comparison before requesting objects.
39:9CBB   8   8   BNE $39:9CC6      ; Skip the object switch outside $0C.
39:9CBD   8   8   LDA #$04
39:9CBF   8   8   STA $1F18         ; Install $04 into $1F18 after the checkpoint's initial selector.
39:9CC2   8   8   JSL $00B1DC       ; Request the selected object set.
39:9CC6   8   8   RTL
```

### 39:A143

Blast Hornet checks where to report completion.

```asm
; Source    M   X   Instruction       Interpretation
39:A143   8   8   JSL $04D8CF       ; Inspect stage before mutating ordinary progress.
39:A147   8   8   BEQ $39:A153      ; On stage $0C branch to this pad's $01 write.
39:A149   8   8   LDA #$FF
39:A14B   8   8   STA $1FBE         ; Ordinary completion marks the ownership byte instead.
39:A14E   8   8   INC $1F36         ; Increment the ordinary stage-transition request.
39:A151   8   8   BRA $39:A15C
```

### 39:A153

Blast Hornet returns to checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
39:A153   8   8   JSL $04D8E1       ; Schedule the hub reload.
39:A157   8   8   LDA #$01
39:A159   8   8   TSB $1FDA         ; Set only bit 0 of $1FDA. It masks subtype 1 on return.
39:A15C   8   8   JML $02D928       ; Retire the body.
```

### 03:C8A1

Blizzard Buffalo stage gate for pad 2.

```asm
; Source    M   X   Instruction       Interpretation
03:C8A1   8   8   JSL $04D8CF       ; Compare the stage with $0C.
03:C8A5   8   8   BEQ $03:C8AF      ; A rematch goes directly to the room wait. There is no intervening selector comparison here.
03:C8A7   8   8   BIT $1FC8
03:C8AA   8   8   BVC $03:C8B4      ; The normal-room clear flag has a separate admission path.
03:C8AC   8   8   JMP $CD8F         ; An already cleared ordinary room bypasses admission.
```

### 03:C8AF

Blizzard Buffalo waits for the room.

```asm
; Source    M   X   Instruction       Interpretation
03:C8AF   8   8   LDA $09DA         ; The placed event origin is (3456,1152).
03:C8B2   8   8   BNE $03:C8EF      ; Nonzero $09DA postpones admission.
```

### 03:C8E0

Blizzard Buffalo switches to the rematch object set.

```asm
; Source    M   X   Instruction       Interpretation
03:C8E0   8   8   JSL $04D8CF       ; Repeat the stage comparison before requesting objects.
03:C8E4   8   8   BNE $03:C8EF      ; Skip the object switch outside $0C.
03:C8E6   8   8   LDA #$05
03:C8E8   8   8   STA $1F18         ; Install $05 into $1F18 after the checkpoint's initial selector.
03:C8EB   8   8   JSL $00B1DC       ; Request the selected object set.
03:C8EF   8   8   RTL
```

### 03:CD94

Blizzard Buffalo checks where to report completion.

```asm
; Source    M   X   Instruction       Interpretation
03:CD94   8   8   JSL $04D8CF       ; Inspect stage before mutating ordinary progress.
03:CD98   8   8   BEQ $03:CDA4      ; On stage $0C branch to this pad's $02 write.
03:CD9A   8   8   LDA #$FF
03:CD9C   8   8   STA $1FC8         ; Ordinary completion marks the ownership byte instead.
03:CD9F   8   8   INC $1F36         ; Increment the ordinary stage-transition request.
03:CDA2   8   8   BRA $03:CDAD
```

### 03:CDA4

Blizzard Buffalo returns to checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
03:CDA4   8   8   JSL $04D8E1       ; Schedule the hub reload.
03:CDA8   8   8   LDA #$02
03:CDAA   8   8   TSB $1FDA         ; Set only bit 1 of $1FDA. It masks subtype 2 on return.
03:CDAD   8   8   JML $02D928       ; Retire the body.
```

### 13:E4D1

Toxic Seahorse stage gate for pad 3.

```asm
; Source    M   X   Instruction       Interpretation
13:E4D1   8   8   JSL $04D8CF       ; Compare the stage with $0C.
13:E4D5   8   8   BEQ $13:E4DF      ; A rematch enters the $07 selector check.
13:E4D7   8   8   BIT $1FBC
13:E4DA   8   8   BVC $13:E4EF      ; The normal-room clear flag has a separate admission path.
13:E4DC   8   8   JMP $E9BF         ; An already cleared ordinary room bypasses admission.
```

### 13:E4DF

Toxic Seahorse selector for checkpoint 6.

```asm
; Source    M   X   Instruction       Interpretation
13:E4DF   8   8   LDA $1FE0         ; Read the independent selector for event $57.
13:E4E2   8   8   CMP #$07
13:E4E4   8   8   BEQ $13:E4EA      ; Only $07 reaches the busy check.
13:E4E6   8   8   JML $02D928       ; Retire the mismatched body.
```

### 13:E4EA

Toxic Seahorse waits for the room.

```asm
; Source    M   X   Instruction       Interpretation
13:E4EA   8   8   LDA $09DA         ; The placed event origin is (2944,1152).
13:E4ED   8   8   BNE $13:E521      ; Nonzero $09DA postpones admission.
```

### 13:E512

Toxic Seahorse switches to the rematch object set.

```asm
; Source    M   X   Instruction       Interpretation
13:E512   8   8   JSL $04D8CF       ; Repeat the stage comparison before requesting objects.
13:E516   8   8   BNE $13:E521      ; Skip the object switch outside $0C.
13:E518   8   8   LDA #$07
13:E51A   8   8   STA $1F18         ; Install $07 into $1F18 after the checkpoint's initial selector.
13:E51D   8   8   JSL $00B1DC       ; Request the selected object set.
13:E521   8   8   RTL
```

### 13:E9BF

Toxic Seahorse checks where to report completion.

```asm
; Source    M   X   Instruction       Interpretation
13:E9BF   8   8   JSL $04D8CF       ; Inspect stage before mutating ordinary progress.
13:E9C3   8   8   BEQ $13:E9CF      ; On stage $0C branch to this pad's $04 write.
13:E9C5   8   8   LDA #$FF
13:E9C7   8   8   STA $1FBC         ; Ordinary completion marks the ownership byte instead.
13:E9CA   8   8   INC $1F36         ; Increment the ordinary stage-transition request.
13:E9CD   8   8   BRA $13:E9D8
```

### 13:E9CF

Toxic Seahorse returns to checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
13:E9CF   8   8   JSL $04D8E1       ; Schedule the hub reload.
13:E9D3   8   8   LDA #$04
13:E9D5   8   8   TSB $1FDA         ; Set only bit 2 of $1FDA. It masks subtype 3 on return.
13:E9D8   8   8   JML $02D928       ; Retire the body.
```

### 13:DCE0

Neon Tiger stage gate for pad 4.

```asm
; Source    M   X   Instruction       Interpretation
13:DCE0   8   8   JSL $04D8CF       ; Compare the stage with $0C.
13:DCE4   8   8   BEQ $13:DCEE      ; A rematch enters the $0B selector check.
13:DCE6   8   8   BIT $1FC4
13:DCE9   8   8   BVC $13:DCFE      ; The normal-room clear flag has a separate admission path.
13:DCEB   8   8   JMP $E3A2         ; An already cleared ordinary room bypasses admission.
```

### 13:DCEE

Neon Tiger selector for checkpoint 6.

```asm
; Source    M   X   Instruction       Interpretation
13:DCEE   8   8   LDA $1FE0         ; Read the independent selector for event $56.
13:DCF1   8   8   CMP #$0B
13:DCF3   8   8   BEQ $13:DCF9      ; Only $0B reaches the busy check.
13:DCF5   8   8   JML $02D928       ; Retire the mismatched body.
```

### 13:DCF9

Neon Tiger waits for the room.

```asm
; Source    M   X   Instruction       Interpretation
13:DCF9   8   8   LDA $09DA         ; The placed event origin is (2944,1152).
13:DCFC   8   8   BNE $13:DD30      ; Nonzero $09DA postpones admission.
```

### 13:DD21

Neon Tiger switches to the rematch object set.

```asm
; Source    M   X   Instruction       Interpretation
13:DD21   8   8   JSL $04D8CF       ; Repeat the stage comparison before requesting objects.
13:DD25   8   8   BNE $13:DD30      ; Skip the object switch outside $0C.
13:DD27   8   8   LDA #$0B
13:DD29   8   8   STA $1F18         ; Install $0B into $1F18 after the checkpoint's initial selector.
13:DD2C   8   8   JSL $00B1DC       ; Request the selected object set.
13:DD30   8   8   RTL
```

### 13:E3A2

Neon Tiger checks where to report completion.

```asm
; Source    M   X   Instruction       Interpretation
13:E3A2   8   8   JSL $04D8CF       ; Inspect stage before mutating ordinary progress.
13:E3A6   8   8   BEQ $13:E3B2      ; On stage $0C branch to this pad's $08 write.
13:E3A8   8   8   LDA #$FF
13:E3AA   8   8   STA $1FC4         ; Ordinary completion marks the ownership byte instead.
13:E3AD   8   8   INC $1F36         ; Increment the ordinary stage-transition request.
13:E3B0   8   8   BRA $13:E3BB
```

### 13:E3B2

Neon Tiger returns to checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
13:E3B2   8   8   JSL $04D8E1       ; Schedule the hub reload.
13:E3B6   8   8   LDA #$08
13:E3B8   8   8   TSB $1FDA         ; Set only bit 3 of $1FDA. It masks subtype 4 on return.
13:E3BB   8   8   JML $02D928       ; Retire the body.
```

### 13:EAA5

Volt Catfish stage gate for pad 5.

```asm
; Source    M   X   Instruction       Interpretation
13:EAA5   8   8   JSL $04D8CF       ; Compare the stage with $0C.
13:EAA9   8   8   BEQ $13:EAB3      ; A rematch goes directly to the room wait. There is no intervening selector comparison here.
13:EAAB   8   8   BIT $1FC0
13:EAAE   8   8   BVC $13:EAB8      ; The normal-room clear flag has a separate admission path.
13:EAB0   8   8   JMP $F0B6         ; An already cleared ordinary room bypasses admission.
```

### 13:EAB3

Volt Catfish waits for the room.

```asm
; Source    M   X   Instruction       Interpretation
13:EAB3   8   8   LDA $09DA         ; The placed event origin is (3200,1152).
13:EAB6   8   8   BNE $13:EAEA      ; Nonzero $09DA postpones admission.
```

### 13:EADB

Volt Catfish switches to the rematch object set.

```asm
; Source    M   X   Instruction       Interpretation
13:EADB   8   8   JSL $04D8CF       ; Repeat the stage comparison before requesting objects.
13:EADF   8   8   BNE $13:EAEA      ; Skip the object switch outside $0C.
13:EAE1   8   8   LDA #$08
13:EAE3   8   8   STA $1F18         ; Install $08 into $1F18 after the checkpoint's initial selector.
13:EAE6   8   8   JSL $00B1DC       ; Request the selected object set.
13:EAEA   8   8   RTL
```

### 13:F0B6

Volt Catfish checks where to report completion.

```asm
; Source    M   X   Instruction       Interpretation
13:F0B6   8   8   JSL $04D8CF       ; Inspect stage before mutating ordinary progress.
13:F0BA   8   8   BEQ $13:F0C6      ; On stage $0C branch to this pad's $10 write.
13:F0BC   8   8   LDA #$FF
13:F0BE   8   8   STA $1FC0         ; Ordinary completion marks the ownership byte instead.
13:F0C1   8   8   INC $1F36         ; Increment the ordinary stage-transition request.
13:F0C4   8   8   BRA $13:F0CF
```

### 13:F0C6

Volt Catfish returns to checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
13:F0C6   8   8   JSL $04D8E1       ; Schedule the hub reload.
13:F0CA   8   8   LDA #$10
13:F0CC   8   8   TSB $1FDA         ; Set only bit 4 of $1FDA. It masks subtype 5 on return.
13:F0CF   8   8   JML $02D928       ; Retire the body.
```

### 13:F279

Gravity Beetle stage gate for pad 6.

```asm
; Source    M   X   Instruction       Interpretation
13:F279   8   8   JSL $04D8CF       ; Compare the stage with $0C.
13:F27D   8   8   BEQ $13:F287      ; A rematch enters the $06 selector check.
13:F27F   8   8   BIT $1FC6
13:F282   8   8   BVC $13:F297      ; The normal-room clear flag has a separate admission path.
13:F284   8   8   JMP $F7B4         ; An already cleared ordinary room bypasses admission.
```

### 13:F287

Gravity Beetle selector for checkpoint 6.

```asm
; Source    M   X   Instruction       Interpretation
13:F287   8   8   LDA $1FE0         ; Read the independent selector for event $59.
13:F28A   8   8   CMP #$06
13:F28C   8   8   BEQ $13:F292      ; Only $06 reaches the busy check.
13:F28E   8   8   JML $02D928       ; Retire the mismatched body.
```

### 13:F292

Gravity Beetle waits for the room.

```asm
; Source    M   X   Instruction       Interpretation
13:F292   8   8   LDA $09DA         ; The placed event origin is (2944,1152).
13:F295   8   8   BNE $13:F2D4      ; Nonzero $09DA postpones admission.
```

### 13:F2C5

Gravity Beetle switches to the rematch object set.

```asm
; Source    M   X   Instruction       Interpretation
13:F2C5   8   8   JSL $04D8CF       ; Repeat the stage comparison before requesting objects.
13:F2C9   8   8   BNE $13:F2D4      ; Skip the object switch outside $0C.
13:F2CB   8   8   LDA #$06
13:F2CD   8   8   STA $1F18         ; Install $06 into $1F18 after the checkpoint's initial selector.
13:F2D0   8   8   JSL $00B1DC       ; Request the selected object set.
13:F2D4   8   8   RTL
```

### 13:F7B9

Gravity Beetle checks where to report completion.

```asm
; Source    M   X   Instruction       Interpretation
13:F7B9   8   8   JSL $04D8CF       ; Inspect stage before mutating ordinary progress.
13:F7BD   8   8   BEQ $13:F7C9      ; On stage $0C branch to this pad's $20 write.
13:F7BF   8   8   LDA #$FF
13:F7C1   8   8   STA $1FC6         ; Ordinary completion marks the ownership byte instead.
13:F7C4   8   8   INC $1F36         ; Increment the ordinary stage-transition request.
13:F7C7   8   8   BRA $13:F7D2
```

### 13:F7C9

Gravity Beetle returns to checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
13:F7C9   8   8   JSL $04D8E1       ; Schedule the hub reload.
13:F7CD   8   8   LDA #$20
13:F7CF   8   8   TSB $1FDA         ; Set only bit 5 of $1FDA. It masks subtype 6 on return.
13:F7D2   8   8   JML $02D928       ; Retire the body.
```

### 3F:E622

Tunnel Rhino stage gate for pad 7.

```asm
; Source    M   X   Instruction       Interpretation
3F:E622   8   8   LDA $1FAE         ; This controller compares the stage byte locally.
3F:E625   8   8   CMP #$0C
3F:E627   8   8   BEQ $3F:E631      ; A rematch enters the $0A selector check.
3F:E629   8   8   BIT $1FCA
3F:E62C   8   8   BVC $3F:E641      ; The normal-room clear flag has a separate admission path.
3F:E62E   8   8   JMP $EB0A         ; An already cleared ordinary room bypasses admission.
```

### 3F:E631

Tunnel Rhino selector for checkpoint 8.

```asm
; Source    M   X   Instruction       Interpretation
3F:E631   8   8   LDA $1FE0         ; Read the independent selector for event $55.
3F:E634   8   8   CMP #$0A
3F:E636   8   8   BEQ $3F:E63C      ; Only $0A reaches the busy check.
3F:E638   8   8   JML $02D928       ; Retire the mismatched body.
```

### 3F:E63C

Tunnel Rhino waits for the room.

```asm
; Source    M   X   Instruction       Interpretation
3F:E63C   8   8   LDA $09DA         ; The placed event origin is (3968,896).
3F:E63F   8   8   BNE $3F:E674      ; Nonzero $09DA postpones admission.
```

### 3F:E664

Tunnel Rhino switches to the rematch object set.

```asm
; Source    M   X   Instruction       Interpretation
3F:E664   8   8   LDA $1FAE         ; Read the current stage directly.
3F:E667   8   8   CMP #$0C
3F:E669   8   8   BNE $3F:E674      ; Skip the object switch outside $0C.
3F:E66B   8   8   LDA #$0A
3F:E66D   8   8   STA $1F18         ; Install $0A into $1F18 after the checkpoint's initial selector.
3F:E670   8   8   JSL $00B1DC       ; Request the selected object set.
3F:E674   8   8   RTL
```

### 3F:EB0A

Tunnel Rhino checks where to report completion.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB0A   8   8   JSL $04D8CF       ; Inspect stage before mutating ordinary progress.
3F:EB0E   8   8   BEQ $3F:EB1A      ; On stage $0C branch to this pad's $40 write.
3F:EB10   8   8   LDA #$FF
3F:EB12   8   8   STA $1FCA         ; Ordinary completion marks the ownership byte instead.
3F:EB15   8   8   INC $1F36         ; Increment the ordinary stage-transition request.
3F:EB18   8   8   BRA $3F:EB23
```

### 3F:EB1A

Tunnel Rhino returns to checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB1A   8   8   JSL $04D8E1       ; Schedule the hub reload.
3F:EB1E   8   8   LDA #$40
3F:EB20   8   8   TSB $1FDA         ; Set only bit 6 of $1FDA. It masks subtype 7 on return.
3F:EB23   8   8   JML $02D928       ; Retire the body.
```

### 03:D082

Crush Crawfish stage gate for pad 8.

```asm
; Source    M   X   Instruction       Interpretation
03:D082   8   8   JSL $04D8CF       ; Compare the stage with $0C.
03:D086   8   8   BEQ $03:D090      ; A rematch enters the $09 selector check.
03:D088   8   8   BIT $1FC2
03:D08B   8   8   BVC $03:D0A0      ; The normal-room clear flag has a separate admission path.
03:D08D   8   8   JMP $D5AB         ; An already cleared ordinary room bypasses admission.
```

### 03:D090

Crush Crawfish selector for checkpoint 6.

```asm
; Source    M   X   Instruction       Interpretation
03:D090   8   8   LDA $1FE0         ; Read the independent selector for event $54.
03:D093   8   8   CMP #$09
03:D095   8   8   BEQ $03:D09B      ; Only $09 reaches the busy check.
03:D097   8   8   JML $02D928       ; Retire the mismatched body.
```

### 03:D09B

Crush Crawfish waits for the room.

```asm
; Source    M   X   Instruction       Interpretation
03:D09B   8   8   LDA $09DA         ; The placed event origin is (2944,1152).
03:D09E   8   8   BNE $03:D0D3      ; Nonzero $09DA postpones admission.
```

### 03:D0C3

Crush Crawfish switches to the rematch object set.

```asm
; Source    M   X   Instruction       Interpretation
03:D0C3   8   8   LDA $1FAE         ; Read the current stage directly.
03:D0C6   8   8   CMP #$0C
03:D0C8   8   8   BNE $03:D0D3      ; Skip the object switch outside $0C.
03:D0CA   8   8   LDA #$09
03:D0CC   8   8   STA $1F18         ; Install $09 into $1F18 after the checkpoint's initial selector.
03:D0CF   8   8   JML $00B1DC       ; Request the selected object set.
```

### 03:D5AB

Crush Crawfish checks where to report completion.

```asm
; Source    M   X   Instruction       Interpretation
03:D5AB   8   8   JSL $04D8CF       ; Inspect stage before mutating ordinary progress.
03:D5AF   8   8   BEQ $03:D5BB      ; On stage $0C branch to this pad's $80 write.
03:D5B1   8   8   LDA #$FF
03:D5B3   8   8   STA $1FC2         ; Ordinary completion marks the ownership byte instead.
03:D5B6   8   8   INC $1F36         ; Increment the ordinary stage-transition request.
03:D5B9   8   8   BRA $03:D5C4
```

### 03:D5BB

Crush Crawfish returns to checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
03:D5BB   8   8   JSL $04D8E1       ; Schedule the hub reload.
03:D5BF   8   8   LDA #$80
03:D5C1   8   8   TSB $1FDA         ; Set only bit 7 of $1FDA. It masks subtype 8 on return.
03:D5C4   8   8   JML $02D928       ; Retire the body.
```

## Sources

- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/levels/native-stage-variants.md`
- `docs/bosses/X3.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`
- `tools/parity/native_checkpoints.py`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-shared-04dcc5.md`
- `docs/parity/native-code/x3/x3-shared-049c31.md`
- `docs/parity/native-code/x3/x3-shared-0085c5.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/Entities/PlayerX3HyperCharge.cs`
- `XSharp/Engine/PlayerBusterRuntime.cs`
- `XSharp.Bosses.X3/Module.cs`

## Open questions

- MMXCore.LoadCheckpoints counts ordinary type 2 IDs $02 and $0B by low subtype nibble in X3. Its default stage $0C list thus stops at 2. The checked 12.xlevel contains one event stream and one checkpoint list with no alternate checkpoint list. The native pad table and the separate scripted write are outside this counting rule. This alone does not establish XSharp runtime support.
- No emulator run established the player's ability to touch every pad, actual slot availability, stage timing or visible use of checkpoint 7. Other cutscene and reset paths can affect whether the ownership gate is reached.
- The $D2 = $0E route assumes its ordinary initial subphase $D3 = 0. The actor itself sets only $1F36. Zero HP and the $1F37 diversion can preempt this handoff. The reviewed calls establish the selected loader entry. Shared service internals and final screen timing are outside this routing review.
- Record and pad tables are read with the documented data bank $06. Their entries are relative offsets or scalar selectors. The actor does not clamp its subtype before decrementing it. Only the eight placed pad subtypes are modeled here.
- Regression. In test_x3_gauntlet.py the single type 0 record at D=$1518 starts with player minus marker (+2,-1). The pad takes contact on t1 and floor on t2. With D=$1518, DBR=$06 and byte widths outside the checked word operations, t3..25 write signed offsets of magnitude 1..23, t26 issues $9C, t27..49 apply magnitude 24 and t50 commits the pair. Both starting parities are covered. Only the two player command visits run, with the floor supplied. The eight marker values are real and navigation to them is outside the test.
- A bit already set at initialization retires the record. The same bit set after initialization, or nonzero $0A60, keeps the idle record and suppresses the collision call. After contact the landing wait tests floor bit 2 alone. Sign and zero-HP controls start at $00:9C5D and show that even a pending $80 cannot beat zero HP. The negative decision does not clear a stale $D3.
- The independent restore test executes $00:9F41, the actual $00:8841 clear, and $00:9F96 through the call at $00:9FE1 when selected. The intervening jobs are outside this control. For offsets $00..12 by two, $A4 advances by 0, 6, 2, 4, 2, 3, 3, 2, 5 and 2 records of eight bytes in an empty queue. The $12 trials with saved gates 0, 1 and $FF use the same two requests while only the latter two restore stock and mode 6. The experiment supplies the snapshot values and does not infer normal play can reach every combination.
- Engine boundary. PlayerX3HyperCharge.ResumeHyperChargeMenu handles menu return and PlayerBusterRuntime can restore a captured state. Neither entry by itself proves the two-key stock restore during this stage transition. X3BossesModule declines stage 12 for all eight variant-zero bosses. The controller inputs and encounter factory need separate checks from the teleporting pad, the level checkpoint export and the graphics requests.
