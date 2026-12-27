# X3 — Doppler III boss admission, eight dispatch words and the first completed load

$00:FCA6 (headerless file offset $007CA6). The dispatch table slice at $00:FAD3 (file $007AD3) selects the existing eight Mavericks on the X3 USA revision. All eight stage $0C pads admit a single enemy in the bounded CPU fixture. Four routes use the same coordinates and checkpoint 6. Their initial scan installs four slots and the first busy visit removes three. The selected slot defers setup until action zero. For the Crush Crawfish rematch a real $00:B1FC job leaves 64 bytes of prior history at the end of the transfer. See the earlier service reviews for the stage predicate, weapon scan and load directory.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy record at D | +$00 | 1 | The first pass admits any nonzero status. Rejected co-located candidates retire at $02:D928 before a matching candidate leaves the wait. | `00:DCC8` |
| Enemy record at D | +$0A | 1 | Enemy ID $52..59 determines the dispatch word. It is independent of pad subtype, checkpoint and setup selector. | `00:DD20`, `00:DD22`, `00:DD24` |
| Enemy record at D | +$22 | 4 | Previous X,Y captured from +$05 and +$08 by the normal scan. | `00:DD12`, `00:DD14`, `00:DD16`, `00:DD18` |
| Enemy record at D | +$0E | 1 | Bit 7 cleared before each dispatched update. | `00:DD1E` |
| Low WRAM | $1F27 | 1 | Zero selects the unrestricted pass. The mode check can redirect the loop after a call. | `00:DCCF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Direct short call to the position-saving dispatcher. |
| `00:FAD3` | `A1 FC` | `00` | `00:FCA1` | `00:DD24` | Blizzard Buffalo short stub, ID $52. |
| `00:FCA2` | `61 C8 03` | encoded | `03:C861` | `00:FCA1` | Call Blizzard Buffalo at $03:C861 (file $01C861). The actor must return long. |
| `00:FAD5` | `A6 FC` | `00` | `00:FCA6` | `00:DD24` | Blast Hornet short stub, ID $53. |
| `00:FCA7` | `A9 9B 39` | encoded | `39:9BA9` | `00:FCA6` | Call Blast Hornet at $39:9BA9 (file $1C9BA9). The actor must return long. |
| `00:FAD7` | `AB FC` | `00` | `00:FCAB` | `00:DD24` | Crush Crawfish short stub, ID $54. |
| `00:FCAC` | `3D D0 03` | encoded | `03:D03D` | `00:FCAB` | Call Crush Crawfish at $03:D03D (file $01D03D). The actor must return long. |
| `00:FAD9` | `B0 FC` | `00` | `00:FCB0` | `00:DD24` | Tunnel Rhino short stub, ID $55. |
| `00:FCB1` | `E4 E5 3F` | encoded | `3F:E5E4` | `00:FCB0` | Call Tunnel Rhino at $3F:E5E4 (file $1FE5E4). The actor must return long. |
| `00:FADB` | `B5 FC` | `00` | `00:FCB5` | `00:DD24` | Neon Tiger short stub, ID $56. |
| `00:FCB6` | `A0 DC 13` | encoded | `13:DCA0` | `00:FCB5` | Call Neon Tiger at $13:DCA0 (file $09DCA0). The actor must return long. |
| `00:FADD` | `BA FC` | `00` | `00:FCBA` | `00:DD24` | Toxic Seahorse short stub, ID $57. |
| `00:FCBB` | `93 E4 13` | encoded | `13:E493` | `00:FCBA` | Call Toxic Seahorse at $13:E493 (file $09E493). The actor must return long. |
| `00:FADF` | `BF FC` | `00` | `00:FCBF` | `00:DD24` | Volt Catfish short stub, ID $58. |
| `00:FCC0` | `67 EA 13` | encoded | `13:EA67` | `00:FCBF` | Call Volt Catfish at $13:EA67 (file $09EA67). The actor must return long. |
| `00:FAE1` | `C4 FC` | `00` | `00:FCC4` | `00:DD24` | Gravity Beetle short stub, ID $59. |
| `00:FCC5` | `39 F2 13` | encoded | `13:F239` | `00:FCC4` | Call Gravity Beetle at $13:F239 (file $09F239). The actor must return long. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC8

Normal enemy scan at $00:DCC0. Recheck the mode after each record.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC8   8   8   LDA $00           ; The caller installs D at successive $40-byte records beginning at $0D18. M8/X8, DBR=$06. A zero low status skips dispatch.
00:DCCA   8   8   BEQ $00:DCCF
00:DCCC   8   8   JSR $DD10         ; Call the short dispatcher in program bank zero. The selected JSL returns to its own RTS before control reaches $DCCF.
00:DCCF   8   8   LDA $1F27         ; A slot can change the scan gate. $1F27 stays clear here. The normal loop continues through $1098.
00:DCD2   8   8   BNE $00:DCFD
```

### 00:DD10

Take a position snapshot before converting the actor ID to a byte index.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20          ; The ordinary pass enters here. REP changes A only.
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save whole-pixel X from +$05 for the actor at D.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save whole-pixel Y from +$08. All four candidates at checkpoint 6 enter at (2944,1152).
00:DD1A  16   8   SEP #$20          ; The alternate pass can enter here directly, omitting that snapshot.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear visible bit 7 before the actor. TRB reports the former bit through Z.
00:DD20   8   8   LDA $0A           ; Load ID, independent of the placement flags and the subtype at +$0B.
00:DD22   8   8   ASL A             ; IDs $52..59 double to $A4..B2, with C clear. TAX sets N and clears Z for all eight.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Indexed indirect jump reads a little-endian word via PBR=$00. D remains the candidate record and DBR stays $06.
```

### 00:FCA1

Blizzard Buffalo, ID $52, placement #75. Headerless offset $007CA1.

```asm
; Source    M   X   Instruction       Interpretation
00:FCA1   8   8   JSL $03C861       ; On the selected route pad 2 uses CP4, selector $05, D=$0D18. Its later setup row $08:904C requests resource $5A ($1A00 bytes produced).
00:FCA5   8   8   RTS               ; Return short to the scanner. The completed load in the scheduled test spans 7 transfers starting at VRAM word $7200. The first owner scan after retirement publishes $13 at $1F57.
```

### 00:FCA6

Blast Hornet, ID $53, placement #83. Headerless offset $007CA6.

```asm
; Source    M   X   Instruction       Interpretation
00:FCA6   8   8   JSL $399BA9       ; On the selected route pad 1 uses CP3, selector $04, D=$0D18. Its later setup row $08:9045 requests resource $23 ($1B80 bytes produced).
00:FCAA   8   8   RTS               ; Return short to the scanner. The completed load in the scheduled test spans 7 transfers starting at VRAM word $7000. The first owner scan after retirement publishes $12 at $1F57.
```

### 00:FCAB

Crush Crawfish, ID $54, placement #63. Headerless offset $007CAB.

```asm
; Source    M   X   Instruction       Interpretation
00:FCAB   8   8   JSL $03D03D       ; On the selected route pad 8 uses CP6, selector $09, D=$0D98. Its later setup row $08:9068 requests resource $5F ($14E0 bytes produced).
00:FCAF   8   8   RTS               ; Return short to the scanner. The completed load in the scheduled test spans 6 transfers starting at VRAM word $7400. The first owner scan after retirement publishes $17 at $1F57.
```

### 00:FCB0

Tunnel Rhino, ID $55, placement #76. Headerless offset $007CB0.

```asm
; Source    M   X   Instruction       Interpretation
00:FCB0   8   8   JSL $3FE5E4       ; On the selected route pad 7 uses CP8, selector $0A, D=$0D18. Its later setup row $08:906F requests resource $1D ($1800 bytes produced).
00:FCB4   8   8   RTS               ; Return short to the scanner. The completed load in the scheduled test spans 6 transfers starting at VRAM word $7000. The first owner scan after retirement publishes $18 at $1F57.
```

### 00:FCB5

Neon Tiger, ID $56, placement #61. Headerless offset $007CB5.

```asm
; Source    M   X   Instruction       Interpretation
00:FCB5   8   8   JSL $13DCA0       ; On the selected route pad 4 uses CP6, selector $0B, D=$0D18. Its later setup row $08:9076 requests resource $26 ($1600 bytes produced).
00:FCB9   8   8   RTS               ; Return short to the scanner. The completed load in the scheduled test spans 6 transfers starting at VRAM word $7400. The first owner scan after retirement publishes $19 at $1F57.
```

### 00:FCBA

Toxic Seahorse, ID $57, placement #67. Headerless offset $007CBA.

```asm
; Source    M   X   Instruction       Interpretation
00:FCBA   8   8   JSL $13E493       ; On the selected route pad 3 uses CP6, selector $07, D=$0DD8. Its later setup row $08:905A requests resource $99 ($1A00 bytes produced).
00:FCBE   8   8   RTS               ; Return short to the scanner. The completed load in the scheduled test spans 7 transfers starting at VRAM word $7200. The first owner scan after retirement publishes $15 at $1F57.
```

### 00:FCBF

Volt Catfish, ID $58, placement #71. Headerless offset $007CBF.

```asm
; Source    M   X   Instruction       Interpretation
00:FCBF   8   8   JSL $13EA67       ; On the selected route pad 5 uses CP5, selector $08, D=$0D18. Its later setup row $08:9061 requests resource $CD ($1600 bytes produced).
00:FCC3   8   8   RTS               ; Return short to the scanner. The completed load in the scheduled test spans 6 transfers starting at VRAM word $7400. The first owner scan after retirement publishes $16 at $1F57.
```

### 00:FCC4

Gravity Beetle, ID $59, placement #62. Headerless offset $007CC4.

```asm
; Source    M   X   Instruction       Interpretation
00:FCC4   8   8   JSL $13F239       ; On the selected route pad 6 uses CP6, selector $06, D=$0D58. Its later setup row $08:9053 requests resource $59 ($1DE0 bytes produced).
00:FCC8   8   8   RTS               ; Return short to the scanner. The completed load in the scheduled test spans 8 transfers starting at VRAM word $7000. The first owner scan after retirement publishes $14 at $1F57.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-shared-00fcb5.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-placements/x3.md`
- `docs/parity/native-object-programs/x3.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Bosses.X3/Controllers/CrushCrawfishControl.cs`
- `docs/bosses/encounters/X3-CrushCrawfish.md`

## Open questions

- Regression. test_x3_gauntlet_rooms.py reuses the eight type 0 placements from test_x3_gauntlet.py. Short controls install the real room candidates, then supply a grounded player and selectors. Actions $22 and $1E hold the surviving actor with no command or job. Zero advances +$02 to 2, posts $9E for the player, writes $1F18 and installs ($0101,$B1FC) at $40..43. All eight ordinary ownership bytes already have bit 6 set. The controls intercept just the two command calls at $00:850F and $00:84BC. They do not time playback.
- CP6 admits placements #61/#62/#63/#67 at $0D18/$0D58/$0D98/$0DD8 in that order. Selectors $0B/$06/$09/$07 retain only the corresponding record. The test writes unrelated selectors $00, $89 and $FF after the placement pass. These remove every candidate at CP6 and CP8. The same injections leave CP3, CP4 and CP5 eligible, with the expected $04, $05 and $08 setup values. This establishes the local admission rule even when the selector does not agree with that room. A player route producing mismatched values has not been shown.
- The scheduled case follows pad 8 by default. Pass --complete to run all eight pads. After the isolated contact sequence it starts slot zero at $00:9987 and grants every scan. Interleaved returns are checked on each task stack. $00:A0A1 cancels slot $40 with pending returns to $00:8678 and $00:863E. The other stacks have no pending calls at the stop. The copied $7E:2239 consumers execute between grants. Remaining outputs are treated as drained, CX4 ports provide storage only, $00:83D5 and $00:84CA are command boundaries and no hardware clocks are modeled.
- Grant 1 enters $00:9F26. $00:A1D0 runs at 35, object selector 2 issues $C6/$50/$19 at 56/59/62 and $00:9F96 restores HP at 67. Nine camera dispatches run at 68..76. Fade polling at 77..105 precedes the first gameplay entry at 106. Player actions after each main visit are $22/00 at 106, $22/02 at 107..129, $22/04 at 130..137, $00/00 with pending $9E at 138 and $1E/04 at 139..148. The grounded Y is 175 below the camera origin. No direct player command is injected after the short reload.
- Each selected actor calls or jumps to $00:B1DC at grant 138, and the worker starts on the same grant. In this schedule the copied channel-zero trigger at $7E:226D consumes one staged descriptor per grant starting with the drain after 139. The parent load retires at 139 plus the descriptor count. One main visit later $1F1F points to the retained slot. The table comments report this visit, not the beginning of combat or completed video output.
- Crush Crawfish, selector $09. The +64 exception already indexed in native-object-programs for resource $5F also occurs in this scheduled room. $00:B7AC writes $7F:14DF at grant 138, but no writes reach the next 64 bytes during the tested reload. The sixth request after 144 uses $7F:1400, length $0120, VRAM word $7E00. The last 64 bytes therefore come from the supplied old contents at $7F:14E0..151F, corresponding to VRAM words $7E70..7E8F. The seven other jobs each replace that span. This establishes dependence on history. Source values before the pad and their appearance on screen require separate evidence.
- Engine boundary. X3BossesModule returns null for these eight variant-zero events when CurrentStage is 12. BaseEngine.CreateBoss immediately selects a current boss. An equivalent route needs the single winning marker after activation, including the three CP6 rejections and the busy-player wait. The short controls exercise the native predicate and registration calls, without launching XSharp or proving the absence of another scene-specific host path.
