# X1 — Jamminger pursuit, contact latch and escape

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The enemy $36 word at $80:F95F resolves to the $80:FAD5 bridge and $83:DD67, matching the Jamminger source receipt. All 31 type 3 tuples agree across the ROM and packaged events. Every subtype is zero. Stage counts in hexadecimal stage order are $00 (5), $02 (3), $07 (6), $08 (6) and $09 (11). After its phase call the actor records successful contact at +$35, including the vehicle damage branch. A later phase $04 or $08 reads this latch after moving. Contact can override a just-expired slowdown timer. If the actor survives both combat and camera checks, a horizontal displacement of 160 pixels or more from home can still replace that reaction with escape.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot at D, stride $40 | +$01 | 1 | Even byte offset into the seven phase words from $00 to $0C. The phase can be replaced twice in one update. | `83:DD6B`, `83:DD6D`, `83:DE53`, `83:DE85`, `83:DEA1`, `83:DEAC`, `83:DEF0`, `83:DF12`, `83:DF7A` |
| Enemy slot at D, stride $40 | +$02 | 1 | Reaction and escape entry latch. The moving part of $0A increments it to one, then the pause clears it. Escape clears it on selection and increments it on entry. | `83:DEA3`, `83:DEF3`, `83:DEFF`, `83:DF14`, `83:DF17`, `83:DF2A`, `83:DF7C` |
| Enemy slot at D, stride $40 | +$04 | 3 | X position in 16.8 pixels. The integer word starts at +$05. Near and home comparisons omit the fractional byte. | `83:DDD8`, `83:DDF3`, `83:DF66`, `83:DDE9` |
| Enemy slot at D, stride $40 | +$07 | 3 | Y position in 16.8 pixels. +$08 is the integer word. Positive upward velocity decreases Y. | `83:DE04`, `83:DEF7`, `83:DF30` |
| Enemy slot at D, stride $40 | +$0A | 1 | Enemy ID $36 selects directory byte offset $6C. The controller has no local read of subtype +$0B. | `80:D556`, `80:D558`, `80:D55A` |
| Enemy slot at D, stride $40 | +$0E | 1 | The shared contact gate checks the slot byte before the root reaches its final presentation service. | `80:D554`, `84:9B09`, `84:9B0B`, `83:DDA1` |
| Enemy slot at D, stride $40 | +$11 | 1 | Actor flags. The root merges saved mask bits on entry. A surviving incoming hit clears mask $0E. | `83:DD69`, `83:DDB7`, `83:DD96` |
| Enemy slot at D, stride $40 | +$1A | 2 | Signed horizontal speed in units of 1/256 pixel per update. The vertical-only reaction and escape calls leave this stored component unused. | `83:DF47`, `83:DEC3`, `83:DEF7`, `83:DF30` |
| Enemy slot at D, stride $40 | +$1C | 2 | Signed upward speed in units of 1/256 pixel per update. Fast aim, slow aim, contact and escape each overwrite it. | `83:DF59`, `83:DED1`, `83:DE97`, `83:DE99`, `83:DEE6`, `83:DEE8`, `83:DF26` |
| Enemy slot at D, stride $40 | +$1E | 1 | Unsigned upward adjustment per slowdown update. It is the magnitude of the signed component shifted right four places for the actual vector range. | `83:DE32`, `83:DE39`, `83:DE43`, `83:DE69`, `83:DE6F`, `83:DE75`, `83:DE7B` |
| Enemy slot at D, stride $40 | +$1F | 1 | Unsigned horizontal adjustment. The byte store through Y prevents any overwrite of the descriptor pointer at +$20. | `83:DE1F`, `83:DE26`, `83:DE30`, `83:DE69`, `83:DE6F`, `83:DE75`, `83:DE7B` |
| Enemy slot at D, stride $40 | +$20 | 2 | Collision record offset $D0C2 under DB $86. The first four bytes give signed center offsets (1, 4) and half-extents (11, 9). | `83:DDD3`, `83:DDD6`, `84:9B1F`, `84:9B35` |
| Enemy slot at D, stride $40 | +$26 | 1 | Contact damage one. This positive value reaches the vehicle health subtraction when the fixed slot accepts a hit. | `83:DDC3`, `84:9D7E`, `84:9DB1` |
| Enemy slot at D, stride $40 | +$27 | 1 | Initial health two. Zero bypasses the shared contact attempt. | `83:DDBF`, `84:9B05`, `84:9B07` |
| Enemy slot at D, stride $40 | +$33 | 1 | Saved subset of +$11 selected by mask $0E. The controller restores these bits before dispatch. | `83:DD67`, `83:DDB9`, `83:DDBB` |
| Enemy slot at D, stride $40 | +$34 | 1 | Countdown measured in controller calls. Slowdown uses 32, stationary aim delay 30, contact rise 12 and post-rise pause 60. | `83:DE57`, `83:DE7F`, `83:DE89`, `83:DE9D`, `83:DEA6`, `83:DEEC`, `83:DEFB`, `83:DF03`, `83:DF06` |
| Enemy slot at D, stride $40 | +$35 | 1 | Previous contact passed to the state dispatch. The root clears it after the phase and sets it to one if the shared contact return is nonzero. | `83:DE8B`, `83:DEDA`, `83:DD74`, `83:DD76`, `83:DD7A`, `83:DD7C`, `84:9DC2` |
| Enemy slot at D, stride $40 | +$36 | 1 | Quadrant table byte offset (sector >> 2) AND 6. All four legal values address words in the current program bank. | `83:DE4D`, `83:DE4F`, `83:DE5C`, `83:DE5E` |
| Enemy slot at D, stride $40 | +$37 | 2 | Home X stored once as an unsigned integer. No corresponding home Y distance is tested in this controller. | `83:DDDA`, `83:DF69`, `83:DF71` |
| Low WRAM | $0BAD | 2 | Player integer X used by the first proximity comparison. | `83:DDEF`, `83:DDF3` |
| Low WRAM | $0BB0 | 2 | Player integer Y tested only after the X interval passes. | `83:DE00`, `83:DE04` |
| Low WRAM | $0E3F | 1 | Fixed ride-armor health at vehicle +$27. Low seven bits supply health and the response sets bit 7. | `84:9DAB`, `84:9DB3`, `84:9DBD` |
| Low WRAM | $0E48 | 1 | Fixed vehicle +$30 blocks further vehicle tests while nonzero. The accepted hit increments it. | `84:9B2D`, `84:9B30`, `84:9D82` |
| ROM data bank $86 | $BB5A | 64 | Eight octants of stride 8. Only the first five bytes in each are selected by the bounded ratio loop. Observed sectors lie in 0..31. | `84:A0ED`, `84:A0FC`, `84:A103` |
| ROM data bank $86 | $EE37 | 128 | 32 signed 8.8 vector pairs, stride four, X then upward. Sector zero gives (0, 512) and sector eight gives (512, 0). The last upward word begins at $EEB5. | `83:DE1F`, `83:DE32`, `83:DEB7`, `83:DEC5`, `83:DF37`, `83:DF49` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F95F` | `D5 FA` | `80` | `80:FAD5` | `80:D55A` | Directory in bank $80 at $F8F3 + 2 * $36. The word points at the five-byte bridge. |
| `83:DDA5` | `B3 DD` | `83` | `83:DDB3` | `83:DD6D` | Program-bank word at offset $00 for initialization. |
| `83:DDA7` | `DF DD` | `83` | `83:DDDF` | `83:DD6D` | Program-bank word at offset $02 for pursuit. |
| `83:DDA9` | `5C DE` | `83` | `83:DE5C` | `83:DD6D` | Program-bank word at offset $04 for slowdown. |
| `83:DDAB` | `A6 DE` | `83` | `83:DEA6` | `83:DD6D` | Program-bank word at offset $06 for wait. |
| `83:DDAD` | `D6 DE` | `83` | `83:DED6` | `83:DD6D` | Program-bank word at offset $08 for slow flight. |
| `83:DDAF` | `F3 DE` | `83` | `83:DEF3` | `83:DD6D` | Program-bank word at offset $0A for contact. |
| `83:DDB1` | `17 DF` | `83` | `83:DF17` | `83:DD6D` | Program-bank word at offset $0C for escape. |
| `83:DE61` | `69 DE` | `83` | `83:DE69` | `83:DE5E` | Program-bank word at offset $00 for subtract both. |
| `83:DE63` | `6F DE` | `83` | `83:DE6F` | `83:DE5E` | Program-bank word at offset $02 for add upward. |
| `83:DE65` | `75 DE` | `83` | `83:DE75` | `83:DE5E` | Program-bank word at offset $04 for add both. |
| `83:DE67` | `7B DE` | `83` | `83:DE7B` | `83:DE5E` | Program-bank word at offset $06 for add horizontal. |
| `83:DDD4` | `C2 D0` | `86` | `86:D0C2` | `83:DDD3` | Immediate word stored to +$20. The descriptor is resolved in the ordinary data bank, with the shared overlap routine reading the actor pointer. |
| `80:FAD6` | `67 DD 83` | encoded | `83:DD67` | `80:FAD5` | Required long operand in the $36 JSL and RTS bridge. |
| `83:DD77` | `03 9B 84` | encoded | `84:9B03` | `83:DD76` | The contact service runs after the phase reads the previous result. |
| `83:DD9F` | `5E DF` | `83` | `83:DF5E` | `83:DD9E` | Home-distance check after survival and retention. |
| `83:DDE7` | `35 DF` | `83` | `83:DF35` | `83:DDE6` | Fast vector from the first sample. |
| `83:DE46` | `35 DF` | `83` | `83:DF35` | `83:DE45` | Fast vector from the post-move sample. The helper forces byte A on return. |
| `83:DDE0` | `7C A0 84` | encoded | `84:A07C` | `83:DDDF` | Compute pursuit sector from current integer actor and player positions. |
| `83:DE14` | `7C A0 84` | encoded | `84:A07C` | `83:DE13` | Recompute the sector after motion for the slowdown. |
| `83:DEAF` | `7C A0 84` | encoded | `84:A07C` | `83:DEAE` | Recompute once at stationary timer expiry. |
| `83:DE6A` | `74 81 82` | encoded | `82:8174` | `83:DE69` | Adjust both components downward before moving. |
| `83:DE70` | `B2 81 82` | encoded | `82:81B2` | `83:DE6F` | Decrease horizontal and increase upward speed. |
| `83:DE76` | `CF 81 82` | encoded | `82:81CF` | `83:DE75` | Increase both signed components. |
| `83:DE7C` | `95 81 82` | encoded | `82:8195` | `83:DE7B` | Increase horizontal and decrease upward speed. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Program-bank jump from a successful vehicle overlap into its damage handler. |
| `83:DD8D` | `7F A3 84` | encoded | `84:A37F` | `83:DD8C` | Call the drop service with row 1 after lethal damage. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Startup data-bank evidence. The ordinary game path inherits DB $86. Absolute data-bank loads in the controller are interpreted under that convention.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Select $86 in byte A.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB installs the bank. JSL changes the program bank independently.
```

### 80:D550

Enemy directory lookup excerpt. The ordinary $80:D500 pass installs D on one of fifteen records from $0E68, stride $40, and sets byte indexes at $80:D506.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Return to byte A after the coordinate snapshot.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the previous high visibility bit.
80:D556   8   8   LDA $0A           ; Read slot +$0A.
80:D558   8   8   ASL A             ; Double $36 to byte offset $6C.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the word at $80:F8F3 + X in the program bank.
```

### 80:FAD5

The five-byte bridge is code in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:FAD5   8   8   JSL $83DD67       ; Call the actor in bank $83. The table word and this long operand use different widths.
80:FAD9   8   8   RTS               ; Return to the loop. RTS length is independent of the index width left by the final service.
```

### 83:DD67

Root update. The previous contact remains available throughout the phase dispatch. The two combat services return byte-sized results.

```asm
; Source    M   X   Instruction       Interpretation
83:DD67   8   8   LDA $33           ; Load the flags saved at initialization.
83:DD69   8   8   TSB $11           ; Restore their bits in +$11.
83:DD6B   8   8   LDX $01           ; Read the phase as a byte offset.
83:DD6D   8   8   JSR ($DDA5,X)     ; Call one of seven program-bank words at $83:DDA5 + X.
83:DD70   8   8   JSL $848EEA       ; Advance the sequence on every phase, including setup and escape.
83:DD74   8   8   STZ $35           ; Only now discard the previous contact latch.
83:DD76   8   8   JSL $849B03       ; Check contact against the player or the fixed vehicle.
83:DD7A   8   8   BEQ $83:DD7E      ; A zero result leaves +$35 clear.
83:DD7C   8   8   INC $35           ; Record success as one for the next dispatch.
83:DD7E   8   8   JSL $849B43       ; Test incoming projectile damage after contact.
83:DD82   8   8   BEQ $83:DD98      ; Zero skips the hit response.
83:DD84   8   8   BPL $83:DD94      ; A positive nonzero result clears the saved flag group below.
83:DD86   8   8   JSL $84A4AB       ; Negative result requests an explosion.
83:DD8A   8   8   LDA #$01          ; Select drop row 1.
83:DD8C   8   8   JSL $84A37F       ; Pass that selector to the drop helper.
83:DD90   8   8   JML $828387       ; Release the slot and any linked reservation. Camera rejection also arrives here without the two death requests.
```

### 83:DD94

Surviving actor tail. Retention precedes the home-distance test, which precedes presentation.

```asm
; Source    M   X   Instruction       Interpretation
83:DD94   8   8   LDA #$0E
83:DD96   8   8   TRB $11           ; Remove mask $0E from +$11 for a surviving hit.
83:DD98   8   8   JSL $82806E       ; Test camera margins with $82:806E. In the standard viewport the accepted relative intervals are [-64,320) and [-64,288).
83:DD9C   8   8   BCS $83:DD90      ; A miss releases immediately.
83:DD9E   8   8   JSR $DF5E         ; The retained actor may switch to escape even after selecting another phase above.
83:DDA1   8   8   JML $8280B4       ; Tail-call $82:80B4 for presentation. Its visibility test is separate from retirement.
```

### 83:DDB3

Phase $00. The shared initializer at $82:827D sets phase $02, sets the initial receiver field and returns with byte A.

```asm
; Source    M   X   Instruction       Interpretation
83:DDB3   8   8   JSL $82827D       ; Initialize the enemy record before local writes.
83:DDB7   8   8   LDA $11
83:DDB9   8   8   AND #$0E          ; Isolate bits 1 through 3 from the initialized flags.
83:DDBB   8   8   STA $33           ; Retain those bits for the next root update.
83:DDBD   8   8   LDA #$02
83:DDBF   8   8   STA $27           ; Set health 2.
83:DDC1   8   8   LDA #$01
83:DDC3   8   8   STA $26           ; Set contact damage 1.
83:DDC5   8   8   LDA #$04
83:DDC7   8   8   STA $12           ; Select presentation offset 4.
83:DDC9   8   8   STZ $34           ; Clear the phase timer.
83:DDCB   8   8   LDA #$00
83:DDCD   8   8   JSL $848F07       ; Select sequence zero. The root advances it on this visit.
83:DDD1   8   8   REP #$20
83:DDD3  16   8   LDA #$D0C2        ; Load the data-bank-relative collision pointer.
83:DDD6  16   8   STA $20           ; Store $D0C2 at +$20.
83:DDD8  16   8   LDA $05           ; Read only the integer part of X.
83:DDDA  16   8   STA $37           ; Save it at +$37 as the horizontal home coordinate.
83:DDDC  16   8   SEP #$20          ; Restore byte A.
83:DDDE   8   8   RTS
```

### 83:DDDF

Phase $02. Aim once before movement. If both post-move integer differences are below 64, sample again and prepare slowdown. The index registers stay at eight bits during the component calculations.

```asm
; Source    M   X   Instruction       Interpretation
83:DDDF   8   8   JSL $84A07C       ; $84:A07C returns a sector byte in A and restores the saved status.
83:DDE3   8   8   ASL A
83:DDE4   8   8   ASL A
83:DDE5   8   8   TAX               ; Two shifts convert the sector to a four-byte vector offset.
83:DDE6   8   8   JSR $DF35         ; Load both fast components.
83:DDE9   8   8   JSL $82820A       ; Integrate once before testing proximity.
83:DDED   8   8   REP #$20
83:DDEF  16   8   LDA $0BAD
83:DDF2  16   8   SEC
83:DDF3  16   8   SBC $05           ; Subtract actor integer X from player X.
83:DDF5  16   8   BCS $83:DDFB      ; No borrow skips word negation.
83:DDF7  16   8   EOR #$FFFF
83:DDFA  16   8   INC A
83:DDFB  16   8   CMP #$0040
83:DDFE  16   8   BCS $83:DE59      ; An unsigned magnitude of 64 or more rejects proximity.
83:DE00  16   8   LDA $0BB0
83:DE03  16   8   SEC
83:DE04  16   8   SBC $08           ; Repeat with integer Y.
83:DE06  16   8   BCS $83:DE0C      ; No borrow skips negation.
83:DE08  16   8   EOR #$FFFF
83:DE0B  16   8   INC A
83:DE0C  16   8   CMP #$0040
83:DE0F  16   8   BCS $83:DE59      ; Both axes must be strictly below 64.
83:DE11  16   8   SEP #$20
83:DE13   8   8   JSL $84A07C       ; Take a new aim sample from the updated coordinates.
83:DE17   8   8   STA $0000         ; Save the sector at absolute scratch $0000.
83:DE1A   8   8   ASL A
83:DE1B   8   8   ASL A
83:DE1C   8   8   TAX               ; Multiply the new sector by four for the data reads.
83:DE1D   8   8   REP #$20
83:DE1F  16   8   LDA $EE37,X       ; Load signed horizontal component from DB:$EE37 + X.
83:DE22  16   8   LSR A
83:DE23  16   8   LSR A
83:DE24  16   8   LSR A
83:DE25  16   8   LSR A
83:DE26  16   8   BIT #$0080        ; After four logical shifts, inspect bit 7 of the low byte.
83:DE29  16   8   BEQ $83:DE2F      ; Clear sign bit keeps the low byte. Otherwise negate the shifted word before truncation.
83:DE2B  16   8   EOR #$FFFF
83:DE2E  16   8   INC A
83:DE2F  16   8   TAY
83:DE30  16   8   STY $1F           ; Byte Y writes only the horizontal magnitude to +$1F.
83:DE32  16   8   LDA $EE39,X       ; Load the upward component at record offset two.
83:DE35  16   8   LSR A
83:DE36  16   8   LSR A
83:DE37  16   8   LSR A
83:DE38  16   8   LSR A
83:DE39  16   8   BIT #$0080
83:DE3C  16   8   BEQ $83:DE42      ; Apply the same conditional negation.
83:DE3E  16   8   EOR #$FFFF
83:DE41  16   8   INC A
83:DE42  16   8   TAY
83:DE43  16   8   STY $1E           ; Store the upward magnitude at +$1E without overwriting +$1F.
83:DE45  16   8   JSR $DF35         ; Rebuild fast velocities from the second sector. The helper returns A8 even though this call starts with A16.
```

### 83:DE48

Near transition after the helper narrows A. The rejected path joins at $83:DE59 with word A and simply restores byte widths.

```asm
; Source    M   X   Instruction       Interpretation
83:DE48   8   8   LDA $0000         ; Reload only the saved sector byte.
83:DE4B   8   8   LSR A
83:DE4C   8   8   LSR A
83:DE4D   8   8   AND #$06          ; Use (sector >> 2) AND 6 for offsets 0, 2, 4 or 6.
83:DE4F   8   8   STA $36           ; Cache the motion dispatch offset without touching the adjacent home word.
83:DE51   8   8   LDA #$04
83:DE53   8   8   STA $01           ; Enter phase $04.
83:DE55   8   8   LDA #$20
83:DE57   8   8   STA $34           ; Seed exactly 32 movement updates.
83:DE59   8   8   SEP #$30          ; Normalize both widths before returning.
83:DE5B   8   8   RTS
```

### 83:DE5C

Phase $04 dispatches through the cached byte offset. The helpers preserve status and update velocity before integrating position.

```asm
; Source    M   X   Instruction       Interpretation
83:DE5C   8   8   LDX $36           ; Read the quadrant offset unchanged.
83:DE5E   8   8   JMP ($DE61,X)     ; Select a two-byte word at $83:DE61 + X. There is no local range check.
```

### 83:DE69

Sector indices 0 through 7.

```asm
; Source    M   X   Instruction       Interpretation
83:DE69   8   8   JSL $828174       ; Subtract both horizontal and upward magnitudes via $82:8174.
83:DE6D   8   8   BRA $83:DE7F      ; Join the common post-move countdown.
```

### 83:DE6F

Sector indices 8 through 15.

```asm
; Source    M   X   Instruction       Interpretation
83:DE6F   8   8   JSL $8281B2       ; Subtract horizontal, add upward via $82:81B2.
83:DE73   8   8   BRA $83:DE7F      ; Join the countdown.
```

### 83:DE75

Sector indices 16 through 23.

```asm
; Source    M   X   Instruction       Interpretation
83:DE75   8   8   JSL $8281CF       ; Add both magnitudes via $82:81CF.
83:DE79   8   8   BRA $83:DE7F      ; Join the countdown.
```

### 83:DE7B

Sector indices 24 through 31 use the fourth movement service. All quadrants converge at $83:DE7F.

```asm
; Source    M   X   Instruction       Interpretation
83:DE7B   8   8   JSL $828195       ; Add horizontal, subtract upward via $82:8195.
83:DE7F   8   8   DEC $34           ; Decrement the counter after displacement.
83:DE81   8   8   BNE $83:DE8B      ; Nonzero skips the stationary transition but still reads contact.
83:DE83   8   8   LDA #$06
83:DE85   8   8   STA $01           ; On expiry tentatively enter phase $06.
83:DE87   8   8   LDA #$1E
83:DE89   8   8   STA $34           ; Set its wait to 30 updates.
83:DE8B   8   8   LDA $35           ; Read the previous contact even on the expiry update.
83:DE8D   8   8   BEQ $83:DEA5      ; No contact retains the chosen phase.
83:DE8F   8   8   LDA #$01
83:DE91   8   8   JSL $848F07       ; Request sequence 1.
83:DE95   8   8   LDA #$04
83:DE97   8   8   STA $1D           ; Write the high byte of upward velocity.
83:DE99   8   8   STZ $1C           ; Zero the low byte to form $0400.
83:DE9B   8   8   LDA #$0C
83:DE9D   8   8   STA $34           ; Replace any current timer with 12.
83:DE9F   8   8   LDA #$0A
83:DEA1   8   8   STA $01           ; Enter reaction phase $0A even if $06 was just selected.
83:DEA3   8   8   STZ $02           ; Clear the reaction subphase explicitly.
83:DEA5   8   8   RTS
```

### 83:DEA6

Phase $06 holds position. On the thirtieth countdown update it selects slow pursuit without moving.

```asm
; Source    M   X   Instruction       Interpretation
83:DEA6   8   8   DEC $34           ; Count down once per invocation.
83:DEA8   8   8   BNE $83:DED5      ; Return immediately while the timer remains nonzero.
83:DEAA   8   8   LDA #$08
83:DEAC   8   8   STA $01           ; Enter $08 on expiry.
83:DEAE   8   8   JSL $84A07C       ; Sample a single sector for the next phase.
83:DEB2   8   8   ASL A
83:DEB3   8   8   ASL A
83:DEB4   8   8   TAX               ; Multiply by four.
83:DEB5   8   8   REP #$20
83:DEB7  16   8   LDA $EE37,X       ; Read signed horizontal speed.
83:DEBA  16   8   LSR A
83:DEBB  16   8   BIT #$4000
83:DEBE  16   8   BEQ $83:DEC3      ; If the original sign was clear, skip the sign extension after LSR.
83:DEC0  16   8   ORA #$8000
83:DEC3  16   8   STA $1A           ; Store arithmetic half-speed. Odd negative words round toward minus infinity.
83:DEC5  16   8   LDA $EE39,X       ; Load upward speed.
83:DEC8  16   8   LSR A
83:DEC9  16   8   BIT #$4000
83:DECC  16   8   BEQ $83:DED1      ; Apply the same sign reconstruction.
83:DECE  16   8   ORA #$8000
83:DED1  16   8   STA $1C           ; Store the resulting upward velocity.
83:DED3  16   8   SEP #$20
83:DED5   8   8   RTS               ; Return without integrating or examining the contact latch.
```

### 83:DED6

Phase $08 moves using the stored vector. It does not sample aim again.

```asm
; Source    M   X   Instruction       Interpretation
83:DED6   8   8   JSL $82820A       ; Apply both stored components.
83:DEDA   8   8   LDA $35           ; Read the previous contact.
83:DEDC   8   8   BEQ $83:DEF2      ; A clear latch leaves this phase unchanged.
83:DEDE   8   8   LDA #$01
83:DEE0   8   8   JSL $848F07       ; Select sequence 1.
83:DEE4   8   8   LDA #$04
83:DEE6   8   8   STA $1D
83:DEE8   8   8   STZ $1C           ; Finish writing upward speed $0400 while retaining horizontal speed.
83:DEEA   8   8   LDA #$0C
83:DEEC   8   8   STA $34           ; Seed 12 updates.
83:DEEE   8   8   LDA #$0A
83:DEF0   8   8   STA $01           ; Enter $0A. This arm leaves +$02 untouched, unlike $83:DEA3.
83:DEF2   8   8   RTS
```

### 83:DEF3

Phase $0A begins with vertical movement for 12 visits.

```asm
; Source    M   X   Instruction       Interpretation
83:DEF3   8   8   LDA $02
83:DEF5   8   8   BNE $83:DF06      ; Any nonzero subphase selects the stationary countdown.
83:DEF7   8   8   JSL $82825D       ; Move vertically by subtracting the upward velocity. Horizontal speed remains stored.
83:DEFB   8   8   DEC $34           ; Count after moving.
83:DEFD   8   8   BNE $83:DF05      ; Return unless this was the final moving visit.
83:DEFF   8   8   INC $02           ; Increment the subphase to one.
83:DF01   8   8   LDA #$3C
83:DF03   8   8   STA $34           ; Start a 60-update pause after the twelfth rise.
83:DF05   8   8   RTS
```

### 83:DF06

Second part of phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
83:DF06   8   8   DEC $34           ; Decrement the pause without moving.
83:DF08   8   8   BNE $83:DF16      ; Continue waiting for zero.
83:DF0A   8   8   LDA #$00
83:DF0C   8   8   JSL $848F07       ; Re-select sequence zero.
83:DF10   8   8   LDA #$02
83:DF12   8   8   STA $01           ; Return to phase $02. The next dispatch will aim.
83:DF14   8   8   STZ $02           ; Clear the subphase for later encounters.
83:DF16   8   8   RTS
```

### 83:DF17

Phase $0C escape is vertical only and has an extra sequence advancement inside the phase.

```asm
; Source    M   X   Instruction       Interpretation
83:DF17   8   8   LDA $02
83:DF19   8   8   BNE $83:DF2C      ; Nonzero subphase skips setup.
83:DF1B   8   8   LDA #$00
83:DF1D   8   8   JSL $848F07       ; Select sequence zero once.
83:DF21   8   8   REP #$20
83:DF23  16   8   LDA #$0300
83:DF26  16   8   STA $1C           ; Set upward velocity $0300 with a word store.
83:DF28  16   8   SEP #$20
83:DF2A   8   8   INC $02           ; Record completed entry.
83:DF2C   8   8   JSL $848EEA       ; First advancement of this update. $83:DD70 performs another after returning.
83:DF30   8   8   JSL $82825D       ; Apply vertical motion while preserving horizontal position and velocity.
83:DF34   8   8   RTS
```

### 83:DF35

Shared fast-vector helper for both aim samples. The first call enters with byte A and the second with word A. REP makes all following component reads 16-bit.

```asm
; Source    M   X   Instruction       Interpretation
83:DF35   8   8   REP #$20
83:DF37  16   8   LDA $EE37,X       ; Read X from $86:EE37 + 4 * sector under DB $86.
83:DF3A  16   8   LSR A
83:DF3B  16   8   BIT #$4000        ; After LSR bit 14 contains the original sign.
83:DF3E  16   8   BEQ $83:DF43      ; Skip sign reconstruction for a nonnegative component.
83:DF40  16   8   ORA #$8000
83:DF43  16   8   CLC               ; Discard the shift carry before adding.
83:DF44  16   8   ADC $EE37,X       ; Add the original value to its arithmetic half.
83:DF47  16   8   STA $1A           ; Write signed horizontal speed in 1/256 pixel units.
83:DF49  16   8   LDA $EE39,X       ; Read the upward component at offset two.
83:DF4C  16   8   LSR A
83:DF4D  16   8   BIT #$4000
83:DF50  16   8   BEQ $83:DF55      ; Skip sign extension if positive or zero.
83:DF52  16   8   ORA #$8000
83:DF55  16   8   CLC               ; Clear carry again.
83:DF56  16   8   ADC $EE39,X       ; Add the original upward component.
83:DF59  16   8   STA $1C           ; Store upward speed.
83:DF5B  16   8   SEP #$20          ; Force byte A for both callers.
83:DF5D   8   8   RTS
```

### 83:DF5E

Home-distance test. Its unsigned subtraction and conditional word negation compare the two integer X words without using Y.

```asm
; Source    M   X   Instruction       Interpretation
83:DF5E   8   8   LDA $01
83:DF60   8   8   CMP #$0C
83:DF62   8   8   BEQ $83:DF7E      ; An existing $0C phase bypasses the check, preserving its entry latch.
83:DF64   8   8   REP #$20
83:DF66  16   8   LDA $05
83:DF68  16   8   SEC
83:DF69  16   8   SBC $37           ; Subtract the saved home X from current integer X.
83:DF6B  16   8   BCS $83:DF71      ; No borrow keeps the result. Borrow requires word negation.
83:DF6D  16   8   EOR #$FFFF
83:DF70  16   8   INC A
83:DF71  16   8   CMP #$00A0        ; Compare unsigned magnitude with 160.
83:DF74  16   8   SEP #$20
83:DF76   8   8   BCC $83:DF7E      ; Values through 159 leave the phase untouched.
83:DF78   8   8   LDA #$0C
83:DF7A   8   8   STA $01           ; Select escape even if contact previously selected $0A.
83:DF7C   8   8   STZ $02           ; Clear +$02. Escape initialization runs on the next dispatch.
83:DF7E   8   8   RTS
```

### 84:9B03

Contact service excerpt for $83:DD76. REP widens indexes before checking actor and player gates.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; A zero health byte bypasses contact.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; A clear +$0E also returns zero. The current presentation call is still pending.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; Nonzero $1F0C blocks this test.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Nonzero $0C32 branches to the vehicle gate.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; Nonzero $0C30 also selects the vehicle gate.
84:9B1C   8  16   LDX #$0BA8        ; Otherwise use the player record.
84:9B1F   8  16   JSL $849C0E       ; Test overlap against the selected record.
84:9B23   8  16   BCC $84:9B3E      ; A player miss returns zero directly.
84:9B25   8  16   JMP $9D07         ; A player hit continues at the player-specific response.
```

### 84:9B28

The alternate target is the fixed ride-armor slot. It is reached through a player gate, independently of the result of a player overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Inactive $0E18 returns zero.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Nonzero vehicle +$30 also blocks the test.
84:9B32   8  16   LDX #$0E18        ; Select the vehicle address in word X.
84:9B35   8  16   JSL $849C0E       ; Test the vehicle box against this attacker.
84:9B39   8  16   BCC $84:9B3E      ; A miss returns zero.
84:9B3B   8  16   JMP $9D7E         ; A hit tail-jumps to the vehicle response.
```

### 84:9B3E

Common no-contact return.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore byte indexes on a rejected test.
84:9B40   8   8   LDA #$00          ; A = 0 leaves the Jamminger latch clear.
84:9B42   8   8   RTL
```

### 84:9D7E

Vehicle response entry. Jamminger sets the positive damage value one at $83:DDC3.

```asm
; Source    M   X   Instruction       Interpretation
84:9D7E   8  16   LDA $26           ; Read the attacking actor contact byte.
84:9D80   8  16   BMI $84:9DC5      ; Bit 7 takes an alternate return outside this excerpt. Value one continues.
84:9D82   8  16   INC $0E48         ; Increment the vehicle hit gate.
84:9D85   8  16   LDA #$79
84:9D87   8  16   STA $0E3E         ; Seed vehicle +$26 with $79 before the knockback calculations.
```

### 84:9DAB

Vehicle response after the direction and recoil writes. This tail explains why the original latch can be set without hurting the player record.

```asm
; Source    M   X   Instruction       Interpretation
84:9DAB   8  16   LDA $0E3F         ; Load the vehicle health byte.
84:9DAE   8  16   AND #$7F          ; Keep the low seven bits.
84:9DB0   8  16   SEC
84:9DB1   8  16   SBC $26           ; Subtract the enemy contact byte with carry set.
84:9DB3   8  16   STA $0E3F         ; Write the difference.
84:9DB6   8  16   BPL $84:9DBB      ; A nonnegative result bypasses clamping.
84:9DB8   8  16   STZ $0E3F         ; Clamp the negative result to zero.
84:9DBB   8  16   LDA #$80
84:9DBD   8  16   TSB $0E3F         ; Set the health high bit.
84:9DC0   8  16   SEP #$10          ; Restore byte indexes.
84:9DC2   8   8   LDA #$01          ; A = 1 returns with Z clear, so $83:DD7C records the contact.
84:9DC4   8   8   RTL               ; Return directly after the original long call to $84:9B03.
```

### 84:A0ED

Tail of the aim service at $84:A07C. Before this loop, word deltas determine three index bits and the two magnitudes are ordered. X and Y remain byte-sized.

```asm
; Source    M   X   Instruction       Interpretation
84:A0ED  16   8   LDY #$04          ; Permit at most four increments of the octant index.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08           ; Compare the running major value with eight times the minor, using 16-bit words.
84:A0F3  16   8   BCS $84:A100      ; Equality exits before the next increment.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C           ; Add twice the original major to the running word.
84:A0FA  16   8   STA $0A
84:A0FC  16   8   INX               ; Advance the subindex by one.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF      ; Stop after four increments even if still below threshold.
84:A100  16   8   PLD               ; Restore the actor direct page.
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; Read the sector at DB:$BB5A + X. The sign and axis bits give an eight-byte stride. Only offsets 0 through 4 within each octant are addressed.
84:A106   8   8   PLP               ; Restore the original caller flags before RTL.
```

### 84:A107

Return width shown for the three calls in this controller.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; Return the low accumulator byte to the actor.
```

## Sources

- `docs/enemies/native/jamminger-controller.md`
- `docs/enemies/native/jamminger-source.json`
- `XSharpShared/Engine/Enemies/X1/X1JammingerControl.cs`
- `XSharp/Engine/Entities/Enemies/Jamminger.cs`
- `XSharp.Tests/X1JammingerControlTests.cs`
- `EnemyExtractor/RomImage.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp.Objects.X1/RideArmor.cs`
- `tools/parity/extract_x1_jamminger_source.py`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x1/x1-ride-armor.md`

## Open questions

- An accepted vehicle hit at $84:9DC2 returns one, feeding the same +$35 latch as player contact. In XSharp, RideArmor calls enemy.Hurt(this, damage), Sprite.ApplyHurt forwards that victim to OnHurt and Jamminger.OnHurt sets pendingContact only for Player. A vehicle-only hit therefore does not set that flag through this callback. Whether this changes a specific scene requires a mounted collision trace.
- The ROM performs contact and incoming damage before testing camera retirement. Jamminger.OnOriginalThink calls UpdateViewport before its optional CheckOriginalWeapons path. The engine-wide collision schedule and ordering at the edge of the viewport were not measured here.
- On a restored phase $08 record with +$02 already nonzero, $83:DEF0 preserves that byte while X1JammingerControl.BeginLaughing resets Subphase. This is a conditional state difference. A regular sequence begins with a clear latch, and no natural visit with that stale value was demonstrated.
- The signed shift matters in both speed and slowdown. At sector 4, a component of +361 gives fast speed +541 and adjustment -22. At sector 20, -361 gives -542 and +23. With all 32 steps uninterrupted, the changes in position along each signed component are +5696 and -5200 subpixels respectively. These are computed motion examples, not frame observations.
- The 13 ROM streams and packaged tuples establish static placements. They do not establish slot availability or a player route through them. The body has no direct child spawner. Its death path delegates explosion, drop and slot-release behavior to shared services.
