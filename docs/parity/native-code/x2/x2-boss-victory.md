# X2 — Victory admission, player departure and stage routing

Static X2 USA review, SHA-1 637079014421563283cded6aeaa0604597b2e33c. Ordinary play handles zero raw player health before the boss signal. A positive signal selects a 480-call stage timeout and player action $1A. The player independently chooses a 32- or 296-call wait, may play an extra pose, then rises until outside the expanded camera rectangle and writes $FF. A negative signal already present in ordinary gameplay selects the separate reload route instead. After the timed wait the stage-end routine distinguishes a zero clear mask from a full one, gates special scenes and returns to mode zero or starts the ending. Counters are measured in calls to their own handlers. They are not a fixed duration in rendered frames.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shared WRAM | $1F36 | 1 | Zero leaves ordinary play active. A positive value admits victory. The sign bit has distinct meanings before and during the timed phase. The player writes $FF after clearing the camera margin. | `00:9929`, `00:992E`, `00:99F6`, `08:95CB`, `08:95D0`, `08:B23F` |
| Stage manager direct page | $D1 | 1 | Even mode offset. Four enters the stage manager, zero reenters its startup decision and six begins the ending. | `00:96AE`, `00:9AB7`, `00:9B22` |
| Stage manager direct page | $D2 | 1 | Stage phase. Four runs play, six handles death, eight waits for departure, $0A routes stage completion and $0E reloads from an immediate negative signal. | `00:9785`, `00:9915`, `00:9932`, `00:993A`, `00:9A08` |
| Stage manager direct page | $D3 | 1 | Even nested offset. Its table depends on the stage phase. The special sequence shares handlers but only offset $10 chains forward. | `00:9A0A`, `00:9A0D`, `00:9BDA`, `00:9C0B` |
| Stage manager direct page | $D6 | 2 | Word timeout initialized to $01E0. Stage-end initialization uses the low byte for 60 calls. During special scene setup the same word holds target camera Y. | `00:9941`, `00:9945`, `00:99EA`, `00:9A44`, `00:9A47`, `00:A206`, `00:9B61` |
| Shared WRAM | $09FF | 1 | Raw player health. Zero takes priority over the boss signal and is not masked before this test. | `00:990E`, `00:9911`, `08:95D8`, `08:95DA` |
| Shared WRAM | $1F24 | 1 | Nonzero inhibits the shared player call. Either completion route clears this byte in ordinary play. | `00:9934`, `00:993C`, `00:CE9F`, `00:CEA2` |
| Player direct page at $09D8 | +$01 | 1 | Outer state two selects the active player entry. | `08:9479`, `08:947B` |
| Player direct page at $09D8 | +$02 | 1 | Player action. The positive completion branch requests $1A. After departure it changes to $18. | `08:95D2`, `08:962F`, `08:BA9F`, `08:C664`, `08:BA88` |
| Player direct page at $09D8 | +$03 | 1 | Even victory substate, cleared when the common setter changes action. | `08:C666`, `08:B0AD`, `08:B1EA`, `08:B216` |
| Player direct page at $09D8 | +$8B | 2 | A little-endian 32- or 296-call wait. The previous service update selects phase eight without consuming any count. | `08:B17E`, `08:B180`, `08:B186`, `08:B18A`, `08:B1C2` |
| Player direct page at $09D8 | +$0F | 1 | Script bit seven ends the current pose. Bit zero invokes the optional marker helpers in substate $0A. | `08:B1F2`, `08:B1F4`, `08:B201`, `08:B210`, `08:B212` |
| Player direct page at $09D8 | +$5E | 1 | Saved union of +$2B and +$2C. Setup reads its bit 2. The waiting substate tests current +$2B alone. | `08:9436`, `08:9438`, `08:943A`, `08:B0EE`, `08:B0F0`, `08:B132`, `08:B134` |
| Player direct page at $09D8 | +$1A | 2 | Signed horizontal speed in subpixels per update. Setup can store plus or minus $0178. Cleared before the upward departure. | `08:B125`, `08:B222`, `00:D9B4` |
| Player direct page at $09D8 | +$1C | 2 | Signed upward speed, set to 2726 subpixels per update and subtracted from the position. | `08:B227`, `00:D9CA` |
| Player direct page at $09D8 | +$07 | 3 | Fractional Y followed by integer Y at +$08. The high byte includes the subtraction borrow. | `00:D9C8`, `00:D9CC`, `00:D9DF`, `00:D825` |
| Shared WRAM | $1F39 | 1 | Nonzero is necessary for the long wait, service and optional pose. All three decisions reread the value independently. | `08:B15F`, `08:B19C`, `08:B1C8` |
| Shared WRAM | $1FD4 | 1 | Below stage nine a nonzero value suppresses the longer pose path. It also skips the intermediate sequence in the stage-end routine. | `08:B177`, `08:B1B4`, `08:B1E3`, `00:9A5C` |
| Shared WRAM | $1FAE | 1 | Variant five suppresses the long player pose and selects the ending. Zero is required for the all-eight route. | `08:B165`, `08:B1A2`, `08:B1CE`, `00:9A67`, `00:9A92` |
| Shared WRAM | $1FAD | 1 | Stage ID consulted in the player decisions. Special sequences can install stage five or three. | `08:B16C`, `08:B1A9`, `08:B1D5`, `00:9ABE`, `00:A21B` |
| Shared WRAM | $1FB4 | 1 | Checkpoint selector. Stage five setup installs five, and stage three setup installs four. | `00:9AD8`, `00:A220` |
| Shared WRAM | $1E5D | 2 | Integer camera X for the midpoint and departure checks. | `08:B10F`, `00:D818` |
| Shared WRAM | $1E60 | 2 | Integer camera Y for the requested limits, departure bounds and special scene scroll. | `08:B0C4`, `00:D827`, `00:A203`, `00:9B5E` |
| Stage manager direct page | $00 | 1 | Progress mask. Bit zero corresponds to $1FBB bit 6 and bit seven to $1FC9 bit 6. | `00:A110`, `00:A116`, `00:A11F`, `00:A127` |
| Stage manager direct page | $01 | 1 | Count of progress flags. Exactly two enables the extra all-zero test. | `00:A112`, `00:A121`, `00:9A7C`, `00:9A7E` |
| Shared WRAM | $1FBB | 16 | Eight records spaced two bytes apart. The mask only consumes bit 6 of the first byte in each record. | `00:A114`, `00:A118`, `00:A11B`, `00:A123`, `00:A124` |
| Shared WRAM | $1FAF | 1 | Bit 6 gates the zero-mask route. Bit 7 gates the all-eight route. Special paths set $40 or $E0. | `00:9A77`, `00:9A97`, `00:9AC3`, `00:9AF8`, `00:9B18` |
| Shared WRAM | $1FD6 | 3 | OR tests whether any bits are present or bit 6 occurs anywhere. AND tests whether all three bytes have bit 7 set. | `00:9A82`, `00:9A85`, `00:9A88`, `00:9A9C`, `00:9A9F`, `00:9AA2`, `00:9AB0` |
| Shared WRAM | $1FD2 | 1 | A nonzero value after mode-zero setup selects stage selection. Zero starts mode two. | `00:96D1`, `00:96D4`, `00:96DE` |
| Intermediate record at $0D18 | +$01 | 1 | Even phase index. When the current offset is neither zero nor $0E, a nonzero mask result at $00A9 can force $0E. | `00:A7B3`, `00:A7BE`, `00:A7C4`, `00:A7C8` |
| Intermediate record at $0D18 | +$33 | 1 | The terminal handler writes one. Nonzero releases the intermediate loop. | `00:ABC9`, `00:A7CF`, `00:A7D1` |
| Long WRAM | $7FBE00 | 1 | Temporary save of raw health across immediate reload. | `00:9C34`, `00:9C60`, `00:9C64` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:96B3` | `BF 96` | `00` | `00:96BF` | `00:96B0` | Mode zero enters the initial selection decision. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Mode four selects the stage manager. |
| `00:96B9` | `16 9D` | `00` | `00:9D16` | `00:96B0` | Mode six selects the ending entry. |
| `00:978E` | `D6 98` | `00` | `00:98D6` | `00:9787` | Phase four runs normal gameplay. |
| `00:9792` | `E8 99` | `00` | `00:99E8` | `00:9787` | Phase eight polls the bounded wait. |
| `00:9794` | `0D 9A` | `00` | `00:9A0D` | `00:9787` | Phase $0A selects post-victory handling. |
| `00:9798` | `0B 9C` | `00` | `00:9C0B` | `00:9787` | Phase $0E is the immediate negative route. |
| `08:94C8` | `CB 95` | `08` | `08:95CB` | `08:947B` | Outer state two enters the active player path. |
| `08:964E` | `AD B0` | `08` | `08:B0AD` | `08:9631` | Action $1A dispatches the victory substates. |
| `00:9A12` | `36 9A` | `00` | `00:9A36` | `00:9A0F` | Offset zero initializes the delay. |
| `00:9A14` | `47 9A` | `00` | `00:9A47` | `00:9A0F` | Offset two chooses the route upon expiry. |
| `00:A255` | `5B A2` | `00` | `00:A25B` | `00:A252` | The reset byte selects the initial ending handler. |
| `00:A7F3` | `03 A8` | `00` | `00:A803` | `00:A7C8` | Initial intermediate handler. |
| `00:A801` | `A6 AB` | `00` | `00:ABA6` | `00:A7C8` | Terminal offset $0E. |
| `00:9C10` | `16 9C` | `00` | `00:9C16` | `00:9C0D` | Offset zero saves health and reloads. |
| `00:9C12` | `82 9C` | `00` | `00:9C82` | `00:9C0D` | Offset two scrolls the camera. |
| `00:9C14` | `EF 9C` | `00` | `00:9CEF` | `00:9C0D` | Offset four waits for full brightness. |
| `08:B0B2` | `C2 B0` | `08` | `08:B0C2` | `08:B0AF` | Player offset $00 selects initial contact setup. |
| `08:B0B4` | `32 B1` | `08` | `08:B132` | `08:B0AF` | Player offset $02 selects contact polling. |
| `08:B0B6` | `40 B1` | `08` | `08:B140` | `08:B0AF` | Player offset $04 selects the wait decision. |
| `08:B0B8` | `98 B1` | `08` | `08:B198` | `08:B0AF` | Player offset $06 selects the service check. |
| `08:B0BA` | `C0 B1` | `08` | `08:B1C0` | `08:B0AF` | Player offset $08 selects the countdown. |
| `08:B0BC` | `F2 B1` | `08` | `08:B1F2` | `08:B0AF` | Player offset $0A selects the optional pose. |
| `08:B0BE` | `10 B2` | `08` | `08:B210` | `08:B0AF` | Player offset $0C selects departure setup. |
| `08:B0C0` | `34 B2` | `08` | `08:B234` | `08:B0AF` | Player offset $0E selects upward movement. |
| `00:9A16` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Camera movement at nested offset $04. This handler is shared by multiple routes. |
| `00:9A18` | `9A 9B` | `00` | `00:9B9A` | `00:9A0F` | Brightness wait at nested offset $06. This handler is shared by multiple routes. |
| `00:9A1A` | `B4 9B` | `00` | `00:9BB4` | `00:9A0F` | Negative signal wait at nested offset $08. This handler is shared by multiple routes. |
| `00:9A1E` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Camera movement at nested offset $0C. This handler is shared by multiple routes. |
| `00:9A20` | `9A 9B` | `00` | `00:9B9A` | `00:9A0F` | Brightness wait at nested offset $0E. This handler is shared by multiple routes. |
| `00:9A22` | `B4 9B` | `00` | `00:9BB4` | `00:9A0F` | Negative signal wait at nested offset $10. This handler is shared by multiple routes. |
| `00:9A24` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Camera movement at nested offset $12. This handler is shared by multiple routes. |
| `00:9A26` | `9A 9B` | `00` | `00:9B9A` | `00:9A0F` | Brightness wait at nested offset $14. This handler is shared by multiple routes. |
| `00:9A28` | `B4 9B` | `00` | `00:9BB4` | `00:9A0F` | Negative signal wait at nested offset $16. This handler is shared by multiple routes. |
| `00:9A2A` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Camera movement at nested offset $18. This handler is shared by multiple routes. |
| `00:9A2C` | `9A 9B` | `00` | `00:9B9A` | `00:9A0F` | Brightness wait at nested offset $1A. This handler is shared by multiple routes. |
| `00:9A2E` | `B4 9B` | `00` | `00:9BB4` | `00:9A0F` | Negative signal wait at nested offset $1C. This handler is shared by multiple routes. |
| `00:9A30` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Camera movement at nested offset $1E. This handler is shared by multiple routes. |
| `00:9A32` | `9A 9B` | `00` | `00:9B9A` | `00:9A0F` | Brightness wait at nested offset $20. This handler is shared by multiple routes. |
| `00:9A34` | `B4 9B` | `00` | `00:9BB4` | `00:9A0F` | Negative signal wait at nested offset $22. This handler is shared by multiple routes. |
| `00:99F1` | `73 CE` | `00` | `00:CE73` | `00:99F0` | Common scene update before polling. |
| `00:CEA5` | `28 94 08` | encoded | `08:9428` | `00:CEA4` | Player wrapper under the inhibit gate. |
| `08:95DD` | `9D BA` | `08` | `08:BA9D` | `08:95DC` | Victory action selection. |
| `08:BAA2` | `64 C6` | `08` | `08:C664` | `08:BAA1` | Common action setter. |
| `08:B0FB` | `74 BE` | `08` | `08:BE74` | `08:B0FA` | Motion setup returning A8. |
| `08:B13E` | `1A C6` | `08` | `08:C61A` | `08:B13D` | Movement while awaiting contact. |
| `08:C61B` | `19 D9 00` | encoded | `00:D919` | `08:C61A` | Accelerated integration. |
| `08:B235` | `1F C6` | `08` | `08:C61F` | `08:B234` | Movement without acceleration. |
| `08:C620` | `AF D9 00` | encoded | `00:D9AF` | `08:C61F` | Current-velocity integration. |
| `08:B238` | `13 D8 00` | encoded | `00:D813` | `08:B237` | Camera margin test. |
| `08:B243` | `86 BA` | `08` | `08:BA86` | `08:B242` | Action change after departure. |
| `00:9A6F` | `20 9B` | `00` | `00:9B20` | `00:9A6E` | Variant-five mode switch. |
| `00:9A72` | `10 A1` | `00` | `00:A110` | `00:9A71` | First mask test via Y. |
| `00:9A8E` | `10 A1` | `00` | `00:A110` | `00:9A8D` | Second mask test against $FF. |
| `00:9AE7` | `BC 9A` | `00` | `00:9ABC` | `00:9AE6` | Return to the offset $0C assignment. |
| `00:9ADF` | `F0 A1` | `00` | `00:A1F0` | `00:9ADE` | Camera setup from stage five. |
| `00:9AF4` | `19 A2` | `00` | `00:A219` | `00:9AF3` | Auxiliary stage-three setup. |
| `00:9B14` | `19 A2` | `00` | `00:A219` | `00:9B13` | All-eight stage-three setup. |
| `00:A22F` | `F0 A1` | `00` | `00:A1F0` | `00:A22E` | Camera setup from stage three. |
| `00:9C08` | `F0 A1` | `00` | `00:A1F0` | `00:9C07` | Camera setup on the chained route. |
| `00:96F3` | `69 BC` | `00` | `00:BC69` | `00:96F2` | Selection after the mode-zero gate. |
| `00:9D17` | `50 A2` | `00` | `00:A250` | `00:9D16` | Ending phase dispatcher. |
| `00:9A62` | `AC A7` | `00` | `00:A7AC` | `00:9A61` | Intermediate record loop. |
| `00:9CC7` | `5B E6 00` | encoded | `00:E65B` | `00:9CC6` | Checkpoint placement with direct page $09D8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:96AE

Dispatch the top-level game mode.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1           ; The mode is an even byte offset.
00:96B0   8   8   JMP ($96B3,X)     ; Use the program-bank words at $96B3.
```

### 00:9785

Dispatch the stage manager phase.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2           ; Read the stage phase.
00:9787   8   8   JMP ($978A,X)     ; Eight bank-zero words precede the first handler at $979A.
```

### 00:98D6

Apply the optional update mask before normal gameplay.

```asm
; Source    M   X   Instruction       Interpretation
00:98D6   8   8   LDA $1F32
00:98D9   8   8   BPL $00:98EE      ; Bit 7 clear skips this gate.
00:98DB   8   8   INC $1F32         ; Increment the counter.
00:98DE   8   8   LDA #$80
00:98E0   8   8   TSB $1F32         ; Keep its high bit set across wraparound.
00:98E3   8   8   LDA $1F32
00:98E6   8   8   AND $1F33
00:98E9   8   8   BEQ $00:98EE      ; Continue if the incremented value and mask have no common bit.
00:98EB   8   8   JMP $9947         ; Otherwise skip the entire normal poll.
```

### 00:98EE

Update ordinary play and prioritize player death over a simultaneous completion signal.

```asm
; Source    M   X   Instruction       Interpretation
00:98EE   8   8   LDA $1F24
00:98F1   8   8   BNE $00:98F6      ; A nonzero inhibit byte skips this service.
00:98F3   8   8   JSR $E52E         ; Run the conditional stage helper.
00:98F6   8   8   LDA $1F37
00:98F9   8   8   BNE $00:9948      ; A nonzero pause byte takes the alternate handler at $9948.
00:98FB   8   8   JSL $08CB42       ; Update the shared random state.
00:98FF   8   8   JSR $CE73         ; Run the scene update, including the conditional player call.
00:9902   8   8   JSR $DC50         ; Run the following stage service.
00:9905   8   8   JSR $9F3E         ; Run the next local helper.
00:9908   8   8   JSR $D25A         ; Complete the update group.
00:990B   8   8   STZ $1F71         ; Clear the transient byte.
00:990E   8   8   LDA $09FF
00:9911   8   8   BNE $00:9929      ; Only nonzero raw player health reaches the completion test.
00:9913   8   8   LDA #$06
00:9915   8   8   STA $D2           ; Raw zero selects phase six instead.
00:9917   8   8   LDA #$F0
00:9919   8   8   STA $D6           ; Load just the low timer byte on this path.
00:991B   8   8   REP #$20
00:991D  16   8   STZ $0A0E         ; Clear the first player word.
00:9920  16   8   STZ $0A10         ; Clear its neighbor.
00:9923  16   8   STZ $0A12         ; Clear the third player word.
00:9926  16   8   SEP #$20          ; Restore byte mode.
00:9928   8   8   RTS
```

### 00:9929

Classify the signal during normal play.

```asm
; Source    M   X   Instruction       Interpretation
00:9929   8   8   LDA $1F36         ; Read the shared byte after the health test.
00:992C   8   8   BEQ $00:9947      ; Zero returns through $9947.
00:992E   8   8   BPL $00:9938      ; A positive value starts the timed victory phase.
00:9930   8   8   LDA #$0E
00:9932   8   8   STA $D2           ; A sign bit already present selects stage phase $0E instead.
00:9934   8   8   STZ $1F24         ; Clear the player inhibit byte.
00:9937   8   8   RTS
```

### 00:9938

Install the stage timeout on positive completion.

```asm
; Source    M   X   Instruction       Interpretation
00:9938   8   8   LDA #$08
00:993A   8   8   STA $D2           ; Select phase eight.
00:993C   8   8   STZ $1F24         ; Allow the player update.
00:993F   8   8   LDA #$E0
00:9941   8   8   STA $D6           ; Write $E0 to the low byte.
00:9943   8   8   LDA #$01
00:9945   8   8   STA $D7           ; Write one to the high byte, giving $01E0 or 480.
00:9947   8   8   RTS
```

### 00:99E8

Wait for a sign change or timeout.

```asm
; Source    M   X   Instruction       Interpretation
00:99E8   8   8   REP #$20          ; Widen A so the decrement spans both timer bytes.
00:99EA  16   8   DEC $D6
00:99EC  16   8   SEP #$20
00:99EE   8   8   BEQ $00:99FB      ; Expiry skips both update calls and the signal poll. A starting value of 480 permits at most 479 of these update pairs.
00:99F0   8   8   JSR $CE73         ; Run the common scene update first.
00:99F3   8   8   JSR $D25A         ; Run the next service before polling.
00:99F6   8   8   LDA $1F36
00:99F9   8   8   BPL $00:9A0C      ; A nonnegative signal keeps this phase active while time remains.
00:99FB   8   8   LDA $213F
00:99FE   8   8   BIT #$10          ; Both timeout and a negative signal test hardware status bit four.
00:9A00   8   8   BEQ $00:9A06      ; A clear bit admits post-victory handling.
00:9A02   8   8   JML $008036       ; The alternate status path exits through a long jump.
```

### 00:9A06

Enter the stage-end dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:9A06   8   8   LDA #$0A
00:9A08   8   8   STA $D2           ; Write stage phase $0A.
00:9A0A   8   8   STZ $D3           ; Reset its nested state to zero.
00:9A0C   8   8   RTS
```

### 00:CE9F

Gate player work in the shared scene update.

```asm
; Source    M   X   Instruction       Interpretation
00:CE9F   8   8   LDX $1F24         ; Read the stage inhibit byte.
00:CEA2   8   8   BNE $00:CEA8      ; Skip the player wrapper if inhibited.
00:CEA4   8   8   JSL $089428       ; Call the player wrapper with byte widths.
```

### 08:9428

Select the player record and save the union of contact bits.

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP               ; Save incoming status.
08:9429   8   8   PHD               ; Save the previous direct page.
08:942A   8   8   SEP #$30          ; Select byte registers.
08:942C   8   8   PEA $09D8
08:942F   8   8   PLD               ; Install player direct page $09D8. Its health at +$27 is absolute $09FF.
08:9430   8   8   JSL $08D71C       ; Invoke the preparation service.
08:9434   8   8   STA $65           ; Save its result.
08:9436   8   8   LDA $2B
08:9438   8   8   ORA $2C           ; Combine current contact bytes +$2B and +$2C.
08:943A   8   8   STA $5E           ; Victory initialization tests bit 2 of this union.
08:943C   8   8   LDA $1F1D
08:943F   8   8   ORA $30
08:9441   8   8   ORA $88
08:9443   8   8   STA $8A           ; Combine shared and local inhibit bytes for subsequent work.
```

### 08:9479

Select the outer player handler.

```asm
; Source    M   X   Instruction       Interpretation
08:9479   8   8   LDX $01           ; Read the outer state at player +$01.
08:947B   8   8   JSR ($94C6,X)     ; Offset two selects the active branch at $95CB.
```

### 08:95CB

Request victory only from active play with a positive signal.

```asm
; Source    M   X   Instruction       Interpretation
08:95CB   8   8   LDA $1F36
08:95CE   8   8   BEQ $08:95DF      ; Zero resumes normal player processing.
08:95D0   8   8   BMI $08:95DF      ; A negative signal also bypasses the request.
08:95D2   8   8   LDA $02
08:95D4   8   8   CMP #$1A
08:95D6   8   8   BEQ $08:95DF      ; An existing action $1A is not restarted.
08:95D8   8   8   LDA $27
08:95DA   8   8   BEQ $08:95DF      ; Raw zero health bypasses the request.
08:95DC   8   8   JMP $BA9D         ; Tail-jump to the action setter instead of dispatching substate zero on this call.
```

### 08:BA9D

Select the victory action.

```asm
; Source    M   X   Instruction       Interpretation
08:BA9D   8   8   SEP #$30          ; Reassert byte widths.
08:BA9F   8   8   LDA #$1A          ; Supply action $1A.
08:BAA1   8   8   JMP $C664         ; Tail-jump to the common setter.
```

### 08:C664

Restart an action at substate zero.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store the main action byte.
08:C666   8   8   STZ $03           ; Clear its local substate before returning.
08:C668   8   8   RTS
```

### 08:962F

Dispatch the currently stored player action.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Read player +$02 after any pending action processing.
08:9631   8   8   JMP ($9634,X)     ; Offset $1A reads the word at $08:964E.
```

### 08:B0AD

Dispatch all eight victory player substates.

```asm
; Source    M   X   Instruction       Interpretation
08:B0AD   8   8   LDX $03           ; Use player +$03 directly as an even offset.
08:B0AF   8   8   JMP ($B0B2,X)     ; Read one of eight program-bank words starting at $08:B0B2.
```

### 08:B0C2

Initialize camera limits and test the saved player contacts.

```asm
; Source    M   X   Instruction       Interpretation
08:B0C2   8   8   REP #$20          ; Widen A for the camera words.
08:B0C4  16   8   LDA $1E60
08:B0C7  16   8   STA $1E78         ; Copy camera Y to the requested minimum.
08:B0CA  16   8   STA $1E7E         ; Set the requested maximum to the same position.
08:B0CD  16   8   LDA #$FFE0
08:B0D0  16   8   STA $1E80         ; Set the first lower value to signed -32.
08:B0D3  16   8   STA $1E84         ; Repeat the lower value in the second pair.
08:B0D6  16   8   LDA #$0120
08:B0D9  16   8   STA $1E82         ; Set the first upper value to 288.
08:B0DC  16   8   STA $1E86         ; Repeat that upper value.
08:B0DF  16   8   SEP #$20          ; Resume byte operations.
08:B0E1   8   8   INC $30           ; Increment the player contact inhibit byte.
08:B0E3   8   8   JSR $C400         ; Run the player setup service.
08:B0E6   8   8   LDA #$03
08:B0E8   8   8   JSL $008549       ; Request the shared service.
08:B0EC   8   8   STZ $5B           ; Clear player +$5B.
08:B0EE   8   8   LDA $5E
08:B0F0   8   8   BIT #$04
08:B0F2   8   8   BNE $08:B104      ; Saved bit 2 set enters pose setup. Clear enters the contact wait.
08:B0F4   8   8   LDA #$02
08:B0F6   8   8   STA $03           ; Select substate two.
08:B0F8   8   8   REP #$20
08:B0FA  16   8   JSR $BE74         ; Call with A16. The motion helper returns after narrowing A.
```

### 08:B0FD

Request the waiting selector.

```asm
; Source    M   X   Instruction       Interpretation
08:B0FD   8   8   SEP #$20          ; Reassert the byte accumulator after the helper.
08:B0FF   8   8   LDA #$4F
08:B101   8   8   JMP $C65A         ; Tail-call the selector update with $4F.
```

### 08:BE74

Load motion for the contact wait.

```asm
; Source    M   X   Instruction       Interpretation
08:BE74  16   8   LDA $02           ; Read a word spanning action $1A and substate two.
08:BE76  16   8   STA $0000         ; Save the word in absolute scratch.
08:BE79  16   8   ASL A
08:BE7A  16   8   CLC
08:BE7B  16   8   ADC $0000
08:BE7E  16   8   TAX               ; X remains eight bits. Tripling the word and truncating gives index $4E here.
08:BE7F  16   8   REP #$20
08:BE81  16   8   LDA $AE5D,X       ; Read the horizontal word at DBR:$AE5D plus X.
08:BE84  16   8   BIT $68           ; A word BIT sources V from bit 6 of +$69.
08:BE86  16   8   BVS $08:BE8C      ; Keep the word when V is set, otherwise negate it.
08:BE88  16   8   EOR #$FFFF
08:BE8B  16   8   INC A
08:BE8C  16   8   STA $1A           ; Store horizontal velocity.
08:BE8E  16   8   LDA $AE5F,X
08:BE91  16   8   STA $1C           ; Store upward velocity from the next word.
08:BE93  16   8   SEP #$20          ; Narrow A for the last byte and return.
08:BE95   8   8   LDA $AE61,X
08:BE98   8   8   STA $1E           ; Under DBR $06 the record at $AEAB gives zero velocities and acceleration $40.
08:BE9A   8   8   RTS
```

### 08:B104

Choose orientation relative to camera center.

```asm
; Source    M   X   Instruction       Interpretation
08:B104   8   8   LDA #$04
08:B106   8   8   STA $03           ; Select substate four.
08:B108   8   8   REP #$20
08:B10A  16   8   LDX #$00          ; Default to orientation bit clear.
08:B10C  16   8   LDA $05
08:B10E  16   8   SEC
08:B10F  16   8   SBC $1E5D         ; Subtract camera X from integer player X.
08:B112  16   8   CMP #$0080        ; Compare relative X with 128 pixels.
08:B115  16   8   BPL $08:B119      ; Test the subtraction sign bit. For ordinary visible positions at or past center keep zero.
08:B117  16   8   LDX #$40
08:B119  16   8   STX $69           ; Store zero or $40 in the high byte of the word at +$68.
08:B11B  16   8   LDA #$0178
08:B11E  16   8   BIT $68           ; BIT takes V from bit 6 of +$69.
08:B120  16   8   BVS $08:B125      ; Keep +$0178 on the left side, otherwise load -$0178.
08:B122  16   8   LDA #$FE88
08:B125  16   8   STA $1A           ; Store the signed speed. A write alone does not establish a movement step.
08:B127  16   8   LDA #$9609
08:B12A  16   8   STA $31           ; Store $9609 at +$31.
08:B12C  16   8   SEP #$20
08:B12E   8   8   JSR $B97C         ; Call the setup helper with byte registers.
08:B131   8   8   RTS
```

### 08:B132

Wait for current contact.

```asm
; Source    M   X   Instruction       Interpretation
08:B132   8   8   LDA $2B
08:B134   8   8   BIT #$04          ; Inspect current +$2B bit 2 instead of the saved union.
08:B136   8   8   BEQ $08:B13D      ; Clear selects the movement helper.
08:B138   8   8   STZ $03           ; Set restarts substate zero on the next dispatch.
08:B13A   8   8   STZ $2F           ; Clear the probe byte.
08:B13C   8   8   RTS
```

### 08:B13D

Move while contact is absent.

```asm
; Source    M   X   Instruction       Interpretation
08:B13D   8   8   JMP $C61A         ; Tail-call the accelerated motion wrapper.
```

### 08:B140

Bypass the intervening code in substate four.

```asm
; Source    M   X   Instruction       Interpretation
08:B140   8   8   BRA $08:B15B      ; Branch directly to the wait decision at $B15B.
```

### 08:B15B

Select the short wait or branch to the long wait.

```asm
; Source    M   X   Instruction       Interpretation
08:B15B   8   8   LDA #$06
08:B15D   8   8   STA $03           ; Both choices schedule substate six.
08:B15F   8   8   LDA $001F39
08:B163   8   8   BEQ $08:B17C      ; Global flag zero selects the short wait.
08:B165   8   8   LDA $1FAE
08:B168   8   8   CMP #$05
08:B16A   8   8   BEQ $08:B17C      ; Variant five selects the short wait.
08:B16C   8   8   LDA $1FAD
08:B16F   8   8   CMP #$0C
08:B171   8   8   BEQ $08:B17C      ; Stage $0C selects the short wait.
08:B173   8   8   CMP #$09
08:B175   8   8   BCS $08:B184      ; Other stages at least nine take the long wait.
08:B177   8   8   LDA $1FD4
08:B17A   8   8   BEQ $08:B184      ; Below nine, only a zero $1FD4 takes the long wait.
08:B17C   8   8   LDA #$20
08:B17E   8   8   STA $8B           ; Store 32 in the low byte.
08:B180   8   8   STZ $8C           ; Clear the high byte.
08:B182   8   8   BRA $08:B18C      ; Join the common pose request.
```

### 08:B184

Load the long wait and set the common pose.

```asm
; Source    M   X   Instruction       Interpretation
08:B184   8   8   LDA #$28
08:B186   8   8   STA $8B           ; Write low byte $28.
08:B188   8   8   LDA #$01
08:B18A   8   8   STA $8C           ; Write high byte one for $0128 or 296.
08:B18C   8   8   LDA #$49
08:B18E   8   8   JSR $C65A         ; Both timer choices request selector $49.
08:B191   8   8   RTS
```

### 08:B198

Reevaluate service eligibility before starting the countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:B198   8   8   LDA #$08
08:B19A   8   8   STA $03           ; Select substate eight without decrementing the timer.
08:B19C   8   8   LDA $001F39
08:B1A0   8   8   BEQ $08:B1BF      ; Skip the service if the global flag is zero.
08:B1A2   8   8   LDA $1FAE
08:B1A5   8   8   CMP #$05
08:B1A7   8   8   BEQ $08:B1BF      ; Skip for variant five.
08:B1A9   8   8   LDA $1FAD
08:B1AC   8   8   CMP #$0C
08:B1AE   8   8   BEQ $08:B1BF      ; Skip for stage $0C.
08:B1B0   8   8   CMP #$09
08:B1B2   8   8   BCS $08:B1B9      ; Other stages at least nine reach the request.
08:B1B4   8   8   LDA $1FD4
08:B1B7   8   8   BNE $08:B1BF      ; A nonzero $1FD4 below nine suppresses it.
08:B1B9   8   8   LDA #$24
08:B1BB   8   8   JSL $008457       ; Call the optional shared service after these fresh tests.
08:B1BF   8   8   RTS
```

### 08:B1C0

Count down and decide separately whether the optional pose should run.

```asm
; Source    M   X   Instruction       Interpretation
08:B1C0   8   8   REP #$20
08:B1C2  16   8   DEC $8B           ; Decrement the timer as a single word.
08:B1C4  16   8   SEP #$20
08:B1C6   8   8   BNE $08:B1F1      ; Until zero, return immediately.
08:B1C8   8   8   LDA $001F39
08:B1CC   8   8   BEQ $08:B1F6      ; A zero global byte skips the optional pose.
08:B1CE   8   8   LDA $1FAE
08:B1D1   8   8   CMP #$05
08:B1D3   8   8   BEQ $08:B1F6      ; Variant five skips it.
08:B1D5   8   8   LDA $1FAD
08:B1D8   8   8   CMP #$0C
08:B1DA   8   8   BEQ $08:B1F6      ; Stage $0C skips it.
08:B1DC   8   8   LDA $1FAD
08:B1DF   8   8   CMP #$09
08:B1E1   8   8   BCS $08:B1E8      ; Other stages at least nine admit the pose.
08:B1E3   8   8   LDA $1FD4
08:B1E6   8   8   BNE $08:B1F6      ; Below nine skip it on nonzero $1FD4.
08:B1E8   8   8   LDA #$0A
08:B1EA   8   8   STA $03           ; Choose substate $0A.
08:B1EC   8   8   LDA #$76
08:B1EE   8   8   JSR $C65A         ; Start selector $76.
08:B1F1   8   8   RTS
```

### 08:B1F2

Start departure on the optional pose end or a short route.

```asm
; Source    M   X   Instruction       Interpretation
08:B1F2   8   8   LDA $0F
08:B1F4   8   8   BPL $08:B201      ; While bit 7 is clear inspect bit zero and advance the script.
08:B1F6   8   8   LDA #$0C
08:B1F8   8   8   STA $03           ; On the end flag or a direct branch set substate $0C.
08:B1FA   8   8   STA $64           ; Copy the same byte to +$64.
08:B1FC   8   8   LDA #$71
08:B1FE   8   8   JMP $C65A         ; Request selector $71.
```

### 08:B201

Process the optional pose marker.

```asm
; Source    M   X   Instruction       Interpretation
08:B201   8   8   LSR A             ; Shift bit zero into carry.
08:B202   8   8   BCC $08:B20D      ; A clear marker skips both calls.
08:B204   8   8   LDA #$1D
08:B206   8   8   JSL $008549       ; Call the shared service for this marker.
08:B20A   8   8   JSR $BFD0         ; Run the extra helper.
08:B20D   8   8   JMP $C65F         ; Advance the script on either path.
```

### 08:B210

Start upward departure on the next script end.

```asm
; Source    M   X   Instruction       Interpretation
08:B210   8   8   LDA $0F
08:B212   8   8   BPL $08:B230      ; While bit 7 remains clear advance only the script.
08:B214   8   8   LDA #$0E
08:B216   8   8   STA $03           ; Select final movement phase $0E.
08:B218   8   8   INC $64           ; Increment the byte set to $0C at departure setup.
08:B21A   8   8   LDA #$11
08:B21C   8   8   JSL $008549       ; Submit the shared request.
08:B220   8   8   REP #$20
08:B222  16   8   STZ $1A           ; Clear horizontal velocity.
08:B224  16   8   LDA #$0AA6
08:B227  16   8   STA $1C           ; Set upward speed to $0AA6 or 2726 subpixels per update.
08:B229  16   8   SEP #$20
08:B22B   8   8   LDA #$6F
08:B22D   8   8   JSR $C65A         ; Select $6F.
08:B230   8   8   JSR $C65F         ; Advance the script even on the transition call.
08:B233   8   8   RTS
```

### 08:B234

Move before checking the camera margin.

```asm
; Source    M   X   Instruction       Interpretation
08:B234   8   8   JSR $C61F         ; Integrate without acceleration.
08:B237   8   8   JSL $00D813       ; Test the resulting integer position.
08:B23B   8   8   BCC $08:B233      ; Carry clear returns without publishing completion.
08:B23D   8   8   LDA #$FF
08:B23F   8   8   STA $1F36         ; Outside the margin write $FF to the shared signal.
08:B242   8   8   JMP $BA86         ; Tail-jump to the action $18 setter.
```

### 08:BA86

Select the post-departure action.

```asm
; Source    M   X   Instruction       Interpretation
08:BA86   8   8   SEP #$30          ; Reassert byte widths.
08:BA88   8   8   LDA #$18
08:BA8A   8   8   JSR $C664         ; Store action $18 and reset its substate through the common setter.
08:BA8D   8   8   RTS
```

### 08:C61A

Forward the waiting motion.

```asm
; Source    M   X   Instruction       Interpretation
08:C61A   8   8   JSL $00D919       ; Long call to the acceleration step.
08:C61E   8   8   RTS
```

### 08:C61F

Forward the departure motion.

```asm
; Source    M   X   Instruction       Interpretation
08:C61F   8   8   JSL $00D9AF       ; Long call straight to integration, leaving acceleration out.
08:C623   8   8   RTS
```

### 00:D919

Apply acceleration before the shared integration step.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Save flags restored at the end of the shared step.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Mask vertical acceleration to a byte.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Subtract the magnitude from upward speed by negating the reversed difference.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Mask the second acceleration to a byte.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Subtract this second magnitude from horizontal speed.
00:D938  16   8   BRA $00:D9B0      ; Join after PHP because flags are already saved.
```

### 00:D9AF

Apply signed speed to fractional and integer position bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save caller flags on direct entry.
00:D9B0   8   8   REP #$21          ; Widen A and clear carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add the X velocity to the fractional and low integer X bytes.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Sign-extend the speed into the high correction.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Include the preceding carry to finish X.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward speed, so positive values decrease Y.
00:D9CC  16   8   STA $07           ; Store the new fractional and low integer Y bytes.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Initialize the high correction to zero.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; A nonnegative speed keeps this correction zero.
00:D9D7   8   8   DEC $0000         ; A negative speed needs $FF for sign extension.
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Include the previous borrow in the high Y byte.
00:D9E1   8   8   PLP               ; Restore caller flags.
```

### 00:D9E2

Return to the motion wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Both reviewed wrappers entered with byte registers.
```

### 00:D813

Test the expanded camera rectangle using unsigned biased words.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X from integer player X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias by 64 pixels.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Return carry set outside horizontal offsets -64 through 319.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y from integer player Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Apply the same bias to Y.
00:D82E  16   8   CMP #$0160        ; Carry is clear for vertical offsets -64 through 287. Exactly -64 remains inside.
00:D831  16   8   SEP #$20          ; Restore A8 without changing carry.
00:D833   8   8   RTL
```

### 00:9A0D

Dispatch post-victory handling.

```asm
; Source    M   X   Instruction       Interpretation
00:9A0D   8   8   LDX $D3           ; Read the nested phase from manager direct page $D3.
00:9A0F   8   8   JMP ($9A12,X)     ; Use the program-bank word at $9A12 plus this offset.
```

### 00:9A36

Initialize the post-victory delay.

```asm
; Source    M   X   Instruction       Interpretation
00:9A36   8   8   STZ $1FB5         ; Clear the byte next to the checkpoint selector.
00:9A39   8   8   LDA #$02
00:9A3B   8   8   STA $D3           ; Choose nested phase two.
00:9A3D   8   8   LDY #$02
00:9A3F   8   8   JSR $84EF         ; Invoke the command helper.
00:9A42   8   8   LDA #$3C
00:9A44   8   8   STA $D6           ; Load 60 into the low timer byte. This delay is byte-sized.
00:9A46   8   8   RTS
```

### 00:9A47

Wait 60 calls and test the ending variant before progress routing.

```asm
; Source    M   X   Instruction       Interpretation
00:9A47   8   8   DEC $D6           ; Decrement the low timer byte only.
00:9A49   8   8   BNE $00:9A46      ; Return immediately until zero.
00:9A4B   8   8   LDA #$04
00:9A4D   8   8   STA $D3           ; Set nested phase four.
00:9A4F   8   8   LDA #$3C
00:9A51   8   8   STA $D6           ; Reload the low byte before the following services.
00:9A53   8   8   JSR $8619         ; Call the brightness ramp.
00:9A56   8   8   STZ $09D1         ; Clear the shared byte at $09D1.
00:9A59   8   8   JSR $A1CC         ; Run the reset group.
00:9A5C   8   8   LDA $1FD4
00:9A5F   8   8   BNE $00:9A64      ; Skip the intermediate sequence on nonzero $1FD4.
00:9A61   8   8   JSR $A7AC         ; Run the sequence on its own record.
00:9A64   8   8   JSR $A1CC         ; Repeat the reset group on either route.
00:9A67   8   8   LDA $1FAE
00:9A6A   8   8   CMP #$05
00:9A6C   8   8   BNE $00:9A71      ; Other variants use the progress decision.
00:9A6E   8   8   JMP $9B20         ; Variant five bypasses that decision.
```

### 00:9A71

Distinguish no clears, exactly two, all eight and auxiliary conditions.

```asm
; Source    M   X   Instruction       Interpretation
00:9A71   8   8   JSR $A110         ; Build the progress mask in A and the count at $01.
00:9A74   8   8   TAY               ; TAY replaces the comparison flags with N and Z for the returned mask.
00:9A75   8   8   BNE $00:9A7C      ; Any nonzero mask bypasses the first $1FAF test.
00:9A77   8   8   BIT $1FAF
00:9A7A   8   8   BVC $00:9ABC      ; With no clears, bit 6 clear in $1FAF selects the stage-five setup.
00:9A7C   8   8   LDA $01
00:9A7E   8   8   CMP #$02
00:9A80   8   8   BNE $00:9A8D      ; Only exactly two clears get the next auxiliary test.
00:9A82   8   8   LDA $1FD6
00:9A85   8   8   ORA $1FD7
00:9A88   8   8   ORA $1FD8
00:9A8B   8   8   BEQ $00:9AE1      ; All three auxiliary bytes zero selects the special stage-five route.
00:9A8D   8   8   JSR $A110         ; Recompute the mask. This branch observes the comparison against $FF directly.
00:9A90   8   8   BNE $00:9A9C      ; An incomplete set skips the all-eight path.
00:9A92   8   8   LDA $1FAE
00:9A95   8   8   BNE $00:9A9C      ; A nonzero variant also skips it.
00:9A97   8   8   LDA $1FAF
00:9A9A   8   8   BPL $00:9B00      ; With eight clears and variant zero, bit 7 clear in $1FAF selects $9B00.
00:9A9C   8   8   LDA $1FD6
00:9A9F   8   8   AND $1FD7
00:9AA2   8   8   AND $1FD8
00:9AA5   8   8   BPL $00:9AB4      ; If any auxiliary byte lacks bit 7 take the ordinary return.
00:9AA7   8   8   LDA $1FD6
00:9AAA   8   8   ORA $1FD7
00:9AAD   8   8   ORA $1FD8
00:9AB0   8   8   BIT #$40
00:9AB2   8   8   BNE $00:9AEE      ; If all three high bits are set, any bit 6 among them selects an extra sequence.
00:9AB4   8   8   JSR $EF41         ; Invoke the completion helper on ordinary return.
00:9AB7   8   8   STZ $D1           ; Set the main mode to zero.
00:9AB9   8   8   STZ $D2           ; Reset its substate. Mode zero decides what follows.
00:9ABB   8   8   RTS
```

### 00:A110

Pack the eight progress flags and count them.

```asm
; Source    M   X   Instruction       Interpretation
00:A110   8   8   STZ $00           ; Clear the mask.
00:A112   8   8   STZ $01           ; Clear the count.
00:A114   8   8   LDX #$0E          ; Start at offset fourteen, the last of eight records with stride two.
00:A116   8   8   ASL $00           ; Shift the mask before each record.
00:A118   8   8   BIT $1FBB,X       ; BIT transfers bit 6 of $1FBB plus X into V.
00:A11B   8   8   BVC $00:A123      ; A clear bit leaves zero in the new low bit.
00:A11D   8   8   LDA #$01
00:A11F   8   8   TSB $00           ; Otherwise set the mask low bit.
00:A121   8   8   INC $01           ; Increment the count only on this path.
00:A123   8   8   DEX
00:A124   8   8   DEX
00:A125   8   8   BPL $00:A116      ; Step backward by two until X becomes negative. Result bit i corresponds to $1FBB plus 2i.
00:A127   8   8   LDA $00           ; Return the mask in A.
00:A129   8   8   CMP #$FF          ; Set Z only for all eight flags. A later transfer can replace Z.
00:A12B   8   8   RTS
```

### 00:9ABC

Install stage five and checkpoint five.

```asm
; Source    M   X   Instruction       Interpretation
00:9ABC   8   8   LDA #$05
00:9ABE   8   8   STA $1FAD         ; Set stage five.
00:9AC1   8   8   LDA #$40
00:9AC3   8   8   TSB $1FAF         ; Set progress bit 6, keeping other bits.
00:9AC6   8   8   STZ $1F18         ; Clear the transition byte.
00:9AC9   8   8   LDA #$2C
00:9ACB   8   8   JSR $8465         ; Submit the request.
00:9ACE   8   8   JSR $A1CC         ; Reinitialize stage services.
00:9AD1   8   8   LDY #$0E
00:9AD3   8   8   JSR $AFB6         ; Run the helper with Y equal to $0E.
00:9AD6   8   8   LDA #$05
00:9AD8   8   8   STA $1FB4         ; Install checkpoint five.
00:9ADB   8   8   JSR $815F         ; Invoke the scheduling helper.
00:9ADE   8   8   JMP $A1F0         ; Tail-jump to camera setup. The direct zero-mask entry retains nested offset four.
```

### 00:9AE1

Use the same stage-five setup as a subroutine on the two-clear path.

```asm
; Source    M   X   Instruction       Interpretation
00:9AE1   8   8   LDA #$2C
00:9AE3   8   8   JSR $8465         ; Submit the initial request.
00:9AE6   8   8   JSR $9ABC         ; Call $9ABC so the camera initializer returns here.
00:9AE9   8   8   LDA #$0C
00:9AEB   8   8   STA $D3           ; Override the nested offset with $0C.
00:9AED   8   8   RTS
```

### 00:9AEE

Choose the auxiliary route.

```asm
; Source    M   X   Instruction       Interpretation
00:9AEE   8   8   LDA #$31
00:9AF0   8   8   JSR $8465         ; Submit the request.
00:9AF3   8   8   JSR $A219         ; Prepare stage three and checkpoint four.
00:9AF6   8   8   LDA #$40
00:9AF8   8   8   TSB $1FAF         ; Set progress bit 6.
00:9AFB   8   8   LDA #$1E
00:9AFD   8   8   STA $D3           ; Choose camera phase $1E.
00:9AFF   8   8   RTS
```

### 00:9B00

Choose the all-eight route with progress bit 7 clear.

```asm
; Source    M   X   Instruction       Interpretation
00:9B00   8   8   LDX #$31
00:9B02   8   8   LDA $1FD6
00:9B05   8   8   AND $1FD7
00:9B08   8   8   AND $1FD8
00:9B0B   8   8   BMI $00:9B0F      ; Keep the first request selection when all three auxiliary high bits are set.
00:9B0D   8   8   LDX #$2C
00:9B0F   8   8   TXA               ; Transfer the selected byte from X.
00:9B10   8   8   JSR $8465         ; Submit the request.
00:9B13   8   8   JSR $A219         ; Prepare stage three and checkpoint four.
00:9B16   8   8   LDA #$E0
00:9B18   8   8   TSB $1FAF         ; Set the top three progress bits together.
00:9B1B   8   8   LDA #$18
00:9B1D   8   8   STA $D3           ; Select nested offset $18.
00:9B1F   8   8   RTS
```

### 00:9B20

Hand variant five to ending mode.

```asm
; Source    M   X   Instruction       Interpretation
00:9B20   8   8   LDA #$06
00:9B22   8   8   STA $D1           ; Set mode six.
00:9B24   8   8   STZ $D2           ; Reset its first phase.
00:9B26   8   8   STZ $D3           ; Clear the previous nested state.
00:9B28   8   8   STZ $D4           ; Reset the next phase byte.
00:9B2A   8   8   STZ $D5           ; Reset the last phase byte.
00:9B2C   8   8   LDA #$01
00:9B2E   8   8   STA $1FB2         ; Set $1FB2 to one before returning.
00:9B31   8   8   RTS
```

### 00:9D16

Enter the ending phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:9D16   8   8   JMP $A250         ; Top-level mode six uses this near jump.
```

### 00:A250

Dispatch the initial ending phase.

```asm
; Source    M   X   Instruction       Interpretation
00:A250   8   8   LDX $D2           ; The stage-end handler has reset $D2.
00:A252   8   8   JMP ($A255,X)     ; Offset zero enters the handler at $A25B.
```

### 00:A219

Prepare stage three and checkpoint four.

```asm
; Source    M   X   Instruction       Interpretation
00:A219   8   8   LDA #$03
00:A21B   8   8   STA $1FAD         ; Set the stage byte.
00:A21E   8   8   LDA #$04
00:A220   8   8   STA $1FB4         ; Set the checkpoint selector.
00:A223   8   8   JSR $A1CC         ; Run the reset group.
00:A226   8   8   LDY #$0A
00:A228   8   8   JSR $AFB6         ; Call the helper with Y equal to $0A.
00:A22B   8   8   JSR $815F         ; Invoke the scheduler helper.
00:A22E   8   8   JMP $A1F0         ; Tail-jump to shared camera initialization.
```

### 00:A1F0

Prepare the vertical camera transition.

```asm
; Source    M   X   Instruction       Interpretation
00:A1F0   8   8   JSR $DB74         ; Run the first setup helper.
00:A1F3   8   8   JSR $9D67         ; Initialize the stage.
00:A1F6   8   8   LDA #$04
00:A1F8   8   8   STA $1F23         ; Set the first control byte to four.
00:A1FB   8   8   STA $1F22         ; Set the neighbor to four.
00:A1FE   8   8   JSR $815F         ; Invoke the scheduler helper.
00:A201   8   8   REP #$20
00:A203  16   8   LDA $1E60
00:A206  16   8   STA $D6           ; Reuse the timer word as target camera Y.
00:A208  16   8   SEC
00:A209  16   8   SBC #$0100
00:A20C  16   8   STA $1E60         ; Begin 256 pixels above the target.
00:A20F  16   8   SEC
00:A210  16   8   SBC #$0020
00:A213  16   8   STA $1E7C         ; Set a bound another 32 pixels above the new camera position.
00:A216  16   8   SEP #$20          ; Restore byte mode.
00:A218   8   8   RTS
```

### 00:9B56

Move the camera down by 32 pixels.

```asm
; Source    M   X   Instruction       Interpretation
00:9B56   8   8   REP #$21          ; Widen A and clear carry.
00:9B58  16   8   LDA $1E60
00:9B5B  16   8   ADC #$0020
00:9B5E  16   8   STA $1E60         ; Store the new camera Y before testing the target.
00:9B61  16   8   CMP $D6
00:9B63  16   8   BEQ $00:9B67      ; An exact match still runs the camera service.
00:9B65  16   8   BPL $00:9B6C      ; A nonzero result with the sign bit clear takes the clamp.
00:9B67  16   8   SEP #$20
00:9B69   8   8   JMP $DC50         ; Continue regular camera work on equality or a negative difference.
```

### 00:9B6C

Clamp on overshoot and advance the nested offset.

```asm
; Source    M   X   Instruction       Interpretation
00:9B6C  16   8   LDA $D6           ; A16 on this branch. With the initialized camera and no external correction, call eight reaches equality and call nine clamps.
00:9B6E  16   8   STA $1E60         ; Restore the exact target Y.
00:9B71  16   8   STA $1E7C         ; Set the paired camera word.
00:9B74  16   8   SEP #$20
00:9B76   8   8   PHD               ; Preserve the manager direct page.
00:9B77   8   8   PEA $09D8
00:9B7A   8   8   PLD               ; Install player direct page $09D8.
00:9B7B   8   8   JSL $00E65B       ; Apply checkpoint coordinates to the player.
00:9B7F   8   8   PLD               ; Restore the manager direct page.
00:9B80   8   8   REP #$20
00:9B82  16   8   STZ $1E80         ; Clear the first lower limit.
00:9B85  16   8   LDA #$00E0
00:9B88  16   8   STA $1E82         ; Set its upper limit to 224.
00:9B8B  16   8   STZ $1E84         ; Clear the second lower limit.
00:9B8E  16   8   STA $1E86         ; Set its upper limit to 224.
00:9B91  16   8   SEP #$20
00:9B93   8   8   INC $D3           ; Increment the nested offset twice.
00:9B95   8   8   INC $D3           ; Complete the two-byte advance.
00:9B97   8   8   JMP $8641         ; Enter the brightness helper.
```

### 00:9B9A

Wait for the full low brightness nibble.

```asm
; Source    M   X   Instruction       Interpretation
00:9B9A   8   8   LDA $B4
00:9B9C   8   8   AND #$0F
00:9B9E   8   8   CMP #$0F
00:9BA0   8   8   BNE $00:9BA6      ; Keep the offset until the low nibble is fifteen.
00:9BA2   8   8   INC $D3           ; Begin a two-byte advance.
00:9BA4   8   8   INC $D3           ; Complete the advance.
00:9BA6   8   8   LDA #$01
00:9BA8   8   8   STA $1F45         ; Set the first shared gate.
00:9BAB   8   8   STA $1F4F         ; Set the second shared gate.
00:9BAE   8   8   JSR $CE73         ; Run the scene update even on the transition call.
00:9BB1   8   8   JMP $D25A         ; Finish through the common service.
```

### 00:9BB4

Wait for another negative signal in the special sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9BB4   8   8   INC $09CC         ; Advance the clock.
00:9BB7   8   8   JSR $E52E         ; Run the stage helper.
00:9BBA   8   8   LDA #$01
00:9BBC   8   8   STA $1F45         ; Set the first shared gate.
00:9BBF   8   8   STA $1F4F         ; Set the second shared gate.
00:9BC2   8   8   JSR $CE73         ; Update the scene.
00:9BC5   8   8   JSR $D25A         ; Run the final service.
00:9BC8   8   8   LDA $1F36
00:9BCB   8   8   BPL $00:9C0A      ; Nonnegative returns at $9C0A. This poll has no local 480-call timeout.
00:9BCD   8   8   LDY #$02
00:9BCF   8   8   JSR $84EF         ; Submit the end request.
00:9BD2   8   8   JSR $8619         ; Run the brightness ramp.
00:9BD5   8   8   STZ $09D1         ; Clear $09D1.
00:9BD8   8   8   LDA $D3
00:9BDA   8   8   CMP #$10
00:9BDC   8   8   BEQ $00:9BE9      ; Only offset $10 chains to another camera sequence.
00:9BDE   8   8   JSR $A1CC         ; Other offsets run the reset group.
00:9BE1   8   8   JSR $EF41         ; Run the completion helper.
00:9BE4   8   8   STZ $D1           ; Return to mode zero.
00:9BE6   8   8   STZ $D2           ; Restart its initial phase.
00:9BE8   8   8   RTS
```

### 00:9BE9

Chain the two-clear route to stage three and checkpoint four.

```asm
; Source    M   X   Instruction       Interpretation
00:9BE9   8   8   LDA #$12
00:9BEB   8   8   STA $D3           ; Set nested offset $12 for another pass through the camera group.
00:9BED   8   8   LDA #$31
00:9BEF   8   8   JSR $8465         ; Submit the next request.
00:9BF2   8   8   LDA #$03
00:9BF4   8   8   STA $1FAD         ; Select stage three.
00:9BF7   8   8   LDA #$04
00:9BF9   8   8   STA $1FB4         ; Select checkpoint four.
00:9BFC   8   8   JSR $A1CC         ; Run the reset group.
00:9BFF   8   8   LDY #$0A
00:9C01   8   8   JSR $AFB6         ; Run the helper with Y equal to $0A.
00:9C04   8   8   JSR $815F         ; Invoke the scheduler helper.
00:9C07   8   8   JMP $A1F0         ; Tail-jump to camera initialization.
```

### 00:9C0A

Leave the auxiliary wait active.

```asm
; Source    M   X   Instruction       Interpretation
00:9C0A   8   8   RTS               ; Return without changing the nested offset.
```

### 00:96BF

Decide the mode-zero continuation after a stage return.

```asm
; Source    M   X   Instruction       Interpretation
00:96BF   8   8   LDX $D2
00:96C1   8   8   BNE $00:96F2      ; Nonzero substate jumps to selection immediately.
00:96C3   8   8   INC $D2           ; Mark the first pass.
00:96C5   8   8   JSR $859D         ; Run the first initialization helper.
00:96C8   8   8   JSR $DA55         ; Run the second helper.
00:96CB   8   8   JSR $87FC         ; Run the third helper.
00:96CE   8   8   JSR $86CD         ; Run the final helper before the gate.
00:96D1   8   8   LDA $1FD2
00:96D4   8   8   BNE $00:96F2      ; A nonzero $1FD2 selects stage selection.
00:96D6   8   8   STZ $1FAD         ; Otherwise reset the stage ID.
00:96D9   8   8   STZ $1FD0         ; Clear the byte at $1FD0.
00:96DC   8   8   LDA #$02
00:96DE   8   8   STA $D1           ; Select mode two instead of entering selection immediately.
00:96E0   8   8   STZ $D2           ; Reset the stage phase.
00:96E2   8   8   STZ $D3           ; Clear nested state.
00:96E4   8   8   STZ $D4           ; Reset the next phase byte.
00:96E6   8   8   STZ $D5           ; Reset the last phase byte.
00:96E8   8   8   STZ $1E59         ; Reset the first auxiliary byte.
00:96EB   8   8   STZ $1E5A         ; Clear its neighbor.
00:96EE   8   8   STZ $1E5B         ; Clear the last auxiliary byte.
00:96F1   8   8   RTS
```

### 00:96F2

Enter stage selection.

```asm
; Source    M   X   Instruction       Interpretation
00:96F2   8   8   JMP $BC69         ; Tail-jump after the mode-zero gate.
```

### 00:A7AC

Run the optional sequence using a separate record.

```asm
; Source    M   X   Instruction       Interpretation
00:A7AC   8   8   INC $09CC         ; Advance the clock each pass.
00:A7AF   8   8   PEA $0D18
00:A7B2   8   8   PLD               ; Install direct page $0D18.
00:A7B3   8   8   LDX $01
00:A7B5   8   8   BEQ $00:A7C6      ; Offset zero dispatches without the input check.
00:A7B7   8   8   CPX #$0E
00:A7B9   8   8   BEQ $00:A7C6      ; Offset $0E also bypasses it.
00:A7BB   8   8   LDA $00A9
00:A7BE   8   8   BIT #$D0
00:A7C0   8   8   BEQ $00:A7C6      ; Other offsets retain their handler when the masked byte is zero.
00:A7C2   8   8   LDX #$0E
00:A7C4   8   8   STX $01           ; Otherwise select terminal offset $0E.
00:A7C6   8   8   LDX $01
00:A7C8   8   8   JSR ($A7F3,X)     ; Dispatch using the record byte at +$01.
00:A7CB   8   8   JSL $00D859       ; Run the shared record service.
00:A7CF   8   8   LDA $33
00:A7D1   8   8   BNE $00:A7EE      ; Nonzero +$33 returns through the direct-page reset.
00:A7D3   8   8   JSR $D0A0         ; Run the first update helper.
00:A7D6   8   8   JSR $D008         ; Advance small slots.
00:A7D9   8   8   JSR $CF80         ; Run the next helper.
00:A7DC   8   8   JSR $D107         ; Finish the slot update group.
00:A7DF   8   8   STZ $1F1E         ; Clear the shared byte.
00:A7E2   8   8   PEA $0000
00:A7E5   8   8   PLD               ; Restore direct page zero.
00:A7E6   8   8   JSR $D25A         ; Run the scene service.
00:A7E9   8   8   JSR $ABCC         ; Run the sequence helper.
00:A7EC   8   8   BRA $00:A7AC      ; Repeat until the completion field is nonzero.
```

### 00:A7EE

Restore the stage direct page on exit.

```asm
; Source    M   X   Instruction       Interpretation
00:A7EE   8   8   PEA $0000
00:A7F1   8   8   PLD               ; Reset direct page to zero before returning.
00:A7F2   8   8   RTS
```

### 00:ABA6

Exit the optional sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:ABA6   8   8   LDY #$02
00:ABA8   8   8   JSR $84EF         ; Submit the final request.
00:ABAB   8   8   PEA $0000
00:ABAE   8   8   PLD               ; Reset direct page before the ramp.
00:ABAF   8   8   JSR $8619         ; Invoke the brightness service.
00:ABB2   8   8   PEA $0000
00:ABB5   8   8   PLD               ; Reassert page zero.
00:ABB6   8   8   LDA #$08
00:ABB8   8   8   JSR $81BD         ; Run the task helper.
00:ABBB   8   8   PEA $0D18
00:ABBE   8   8   PLD               ; Restore the intermediate record direct page.
00:ABBF   8   8   LDA $36
00:ABC1   8   8   STA $1FAD         ; Copy saved +$36 into the stage ID.
00:ABC4   8   8   STZ $0A54         ; Clear the absolute player byte.
00:ABC7   8   8   LDA #$01
00:ABC9   8   8   STA $33           ; Set +$33 to one so the caller leaves the loop.
00:ABCB   8   8   RTS
```

### 00:9C0B

Dispatch a negative signal already present in ordinary play.

```asm
; Source    M   X   Instruction       Interpretation
00:9C0B   8   8   LDX $D3           ; Use the existing nested offset. The negative branch at $9932 does not explicitly clear it.
00:9C0D   8   8   JMP ($9C10,X)     ; Three program-bank pointers precede the first handler at $9C16.
```

### 00:9C16

Preserve raw health across the immediate reload.

```asm
; Source    M   X   Instruction       Interpretation
00:9C16   8   8   LDA #$02
00:9C18   8   8   STA $D3           ; Select phase two.
00:9C1A   8   8   JSR $8619         ; Run the brightness service.
00:9C1D   8   8   LDA #$F1
00:9C1F   8   8   JSR $8507         ; Submit the command.
00:9C22   8   8   LDA #$20
00:9C24   8   8   JSR $81BD         ; Call the task helper.
00:9C27   8   8   LDX #$00
00:9C29   8   8   JSR $87AF         ; Run indexed reset zero.
00:9C2C   8   8   LDX #$01
00:9C2E   8   8   JSR $87AF         ; Run indexed reset one.
00:9C31   8   8   LDA $09FF
00:9C34   8   8   STA $7FBE00       ; Save unmasked player health to long WRAM.
00:9C38   8   8   JSR $859D         ; Run the first setup helper.
00:9C3B   8   8   JSR $DA55         ; Run the second setup helper.
00:9C3E   8   8   JSR $87FC         ; Run the third setup helper.
00:9C41   8   8   LDY #$20
00:9C43   8   8   JSR $AFB6         ; Request setup with Y equal to $20.
00:9C46   8   8   JSR $86CD         ; Run the last setup helper.
00:9C49   8   8   JSR $815F         ; Invoke the scheduler helper.
00:9C4C   8   8   LDA #$00
00:9C4E   8   8   STA $7F8400       ; Clear the long scratch byte.
00:9C52   8   8   REP #$20
00:9C54  16   8   LDA $09D6
00:9C57  16   8   STA $7F8406       ; Copy the word at $09D6 to long scratch.
00:9C5B  16   8   SEP #$20
00:9C5D   8   8   JSR $9D6E         ; Enter stage setup after its normal health initialization.
00:9C60   8   8   LDA $7FBE00
00:9C64   8   8   STA $09FF         ; Restore the prior health byte.
00:9C67   8   8   JSR $D25A         ; Run the common scene service.
00:9C6A   8   8   REP #$20
00:9C6C  16   8   LDA $1E60
00:9C6F  16   8   STA $D6           ; Store the target camera Y.
00:9C71  16   8   SEC
00:9C72  16   8   SBC #$0100
00:9C75  16   8   STA $1E60         ; Start the camera 256 pixels above the target.
00:9C78  16   8   SEC
00:9C79  16   8   SBC #$0020
00:9C7C  16   8   STA $1E7C         ; Place the paired bound another 32 pixels above that.
00:9C7F  16   8   SEP #$20
00:9C81   8   8   RTS
```

### 00:9C82

Scroll on the immediate reload route.

```asm
; Source    M   X   Instruction       Interpretation
00:9C82   8   8   REP #$21          ; Widen A and clear carry.
00:9C84  16   8   LDA $1E60
00:9C87  16   8   ADC #$0020
00:9C8A  16   8   STA $1E60         ; Add 32 pixels to camera Y.
00:9C8D  16   8   CMP $D6
00:9C8F  16   8   BEQ $00:9C93      ; An exact match still runs the camera helper.
00:9C91  16   8   BPL $00:9C98      ; Clamp on the following overshoot.
00:9C93  16   8   SEP #$20
00:9C95   8   8   JMP $DC50         ; Continue the camera update.
```

### 00:9C98

Place the player and check stage twelve checkpoint nine.

```asm
; Source    M   X   Instruction       Interpretation
00:9C98  16   8   LDA $D6
00:9C9A  16   8   STA $1E60         ; Clamp camera Y to the target.
00:9C9D  16   8   STA $1E7C         ; Copy it to the paired word.
00:9CA0  16   8   LDA $09D6
00:9CA3  16   8   STA $700006       ; Write the $09D6 word to the explicit long address.
00:9CA7  16   8   LDA #$0060
00:9CAA  16   8   STA $1E80         ; Set the first limit to 96.
00:9CAD  16   8   LDA #$0080
00:9CB0  16   8   STA $1E82         ; Set the second to 128.
00:9CB3  16   8   LDA #$0080
00:9CB6  16   8   STA $1E84         ; Set the third to 128.
00:9CB9  16   8   LDA #$0080
00:9CBC  16   8   STA $1E86         ; Set the fourth to 128.
00:9CBF  16   8   SEP #$20
00:9CC1   8   8   PHD               ; Preserve the manager direct page.
00:9CC2   8   8   PEA $09D8
00:9CC5   8   8   PLD               ; Install player direct page.
00:9CC6   8   8   JSL $00E65B       ; Apply checkpoint placement.
00:9CCA   8   8   PLD               ; Restore the manager direct page.
00:9CCB   8   8   LDA #$04
00:9CCD   8   8   STA $D3           ; Select nested phase four.
00:9CCF   8   8   LDA $1FAD
00:9CD2   8   8   CMP #$0C
00:9CD4   8   8   BNE $00:9CEC      ; Only stage $0C tests the checkpoint here.
00:9CD6   8   8   LDA $1FB4
00:9CD9   8   8   CMP #$09
00:9CDB   8   8   BNE $00:9CEC      ; Only checkpoint nine uses the extra calls.
00:9CDD   8   8   LDA #$93
00:9CDF   8   8   XBA               ; Preserve the high address byte.
00:9CE0   8   8   LDA #$71
00:9CE2   8   8   LDX #$50          ; Select task index $50 with accumulator contents $9371.
00:9CE4   8   8   JSL $0081AC       ; Submit the task.
00:9CE8   8   8   JSL $01E31D       ; Invoke the additional service.
00:9CEC   8   8   JMP $8641         ; All cases join the brightness helper.
```

### 00:9CEF

Advance the transition with saved status.

```asm
; Source    M   X   Instruction       Interpretation
00:9CEF   8   8   PHP               ; Save caller flags.
00:9CF0   8   8   PHD               ; Save manager direct page.
00:9CF1   8   8   JSR $D008         ; Advance small slots.
00:9CF4   8   8   JSR $DDDC         ; Run the first transition helper.
00:9CF7   8   8   JSR $DEDC         ; Run the next helper.
00:9CFA   8   8   PLD               ; Restore direct page.
00:9CFB   8   8   PLP               ; Restore the saved byte widths.
```

### 00:9CFC

Resume ordinary play at full brightness.

```asm
; Source    M   X   Instruction       Interpretation
00:9CFC   8   8   JSR $D25A         ; Update the scene.
00:9CFF   8   8   LDA $B4
00:9D01   8   8   AND #$0F
00:9D03   8   8   CMP #$0F
00:9D05   8   8   BNE $00:9D15      ; Remain here until the low nibble is fifteen.
00:9D07   8   8   LDA #$04
00:9D09   8   8   STA $D2           ; Resume the normal stage phase four.
00:9D0B   8   8   STZ $D3           ; Clear nested state.
00:9D0D   8   8   INC $1F39         ; Increment the same gate tested by the victory poses.
00:9D10   8   8   LDX #$40
00:9D12   8   8   JMP $81B6         ; Tail-jump to the task helper with X equal to $40.
```

### 00:9D15

Retain the current reload state.

```asm
; Source    M   X   Instruction       Interpretation
00:9D15   8   8   RTS               ; No stage offsets change.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `docs/bosses/review/X2-OverdriveOstrich.md`

## Open questions

- Static CPU flow only. No emulator, scene playback, scheduler timing or whole-game equivalence was tested. The mode switches and player state transitions are verified at the instruction level. Frame counts depend on scheduling and on animation and terrain state.
- The boss-side signal producers and the full pause path are covered separately. The player admission branch is specific to the active outer state. Other pending player actions, contacts, the script engine and global pauses can affect the interval before ejection.
- The stage manager assumes direct page zero and the low WRAM mirror. Player routines use direct page $09D8. The fallback motion record at $06:AEAB assumes DBR $06, which the velocity routine itself does not establish. Arithmetic assumes native binary mode.
- The intermediate scene loop, progress-bit branches and reload are documented at their control boundaries. Auxiliary task internals, the hardware-status branch to $00:8036, effects of individual services and the ending after its initial dispatch remain outside this review. No specific host timing mismatch is claimed.
