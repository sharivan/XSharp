# X1 — Bosspider launch order and Petitpider state dispatch

X1 USA. Bosspider enters at $82:DB76 (file $015B76). Petitpider enters at $88:8162 (file $040162). Bosspider uses two paths to arm a 32-count pause. On countdown 16 the boss consumes launch records in descending order and stops at four type-$2B occupants or the first failed allocation. In the checked stage $09 case, arming a pause at t253 results in a partial or complete launch at t269. The new child slots get their first update at t270. The normal pool loop establishes 8-bit accumulator and indices before type dispatch. The child checks the owner's state only after its own state handler. Assuming the standard $86 data bank, inherited selector $9F selects landing sequence 3 at $AF:E566. The first five unmarked durations sum to 32 advances. With uninterrupted dispatch the marker triggers walking on landing invocation 33. XSharp consumes the marker on the following visit and selects the walking period from the launch variant. These counts describe routine calls, not display timing.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bosspider direct page | +$01 | 1 | Primary byte offset. Battle uses $04 and the reviewed defeat path writes $06. Children observe it via their owner pointer. | `82:DB76`, `82:DC93`, `88:816B` |
| Bosspider direct page | +$02 | 1 | Even byte offset into the battle word table when +$01 is $04. $0A is the child launch pause. | `82:DC63`, `82:E0E6`, `82:DE45`, `82:DE95` |
| Bosspider direct page | +$03 | 1 | Substate resumed after the pause. Travel saves its current value and the alternate entry supplies $0C. | `82:E0E2`, `82:DE49`, `82:DE93` |
| Bosspider direct page | +$0A | 1 | Type $63 temporarily becomes $2B for both scans. The scan compares types without an owner filter. | `82:E0B4`, `82:E0BB`, `82:DEB6`, `82:DEBD`, `82:E18F` |
| Bosspider direct page | +$0D | 1 | Nonzero bypasses the random call on the alternate launch path and is consumed at $82:DE61. | `82:DE37`, `82:DE53`, `82:DE61` |
| Bosspider direct page | +$1E | 1 | Alternate entry latch. Nonzero skips a random check. The end of the launch countdown clears this byte. | `82:DE33`, `82:DE51`, `82:DE91` |
| Bosspider direct page | +$1F | 1 | Another gate ahead of the alternate random check. The nonlaunch tail stores one. | `82:DE2F`, `82:DE65` |
| Bosspider direct page | +$34 | 1 | Saved boss flags masked with $0E and ORed into the flags passed to children. | `82:DBB5`, `82:DEDA` |
| Bosspider direct page | +$35 | 1 | In battle substate $0A the countdown starts at $20. Test after decrement, launch at $10 and resume at zero. | `82:E0EA`, `82:DE4D`, `82:DE8D`, `82:DEA0` |
| Bosspider direct page | +$37 | 2 | Descending byte cursor into the four ten-byte launch tuples. Start at $0026 and terminate at $FFFE. | `82:DEAE`, `82:DEE6`, `82:DF10`, `82:DF2A` |
| Data bank $86 | $D664 | 40 | Four records, stride 10 bytes. Little-endian words at +0 and +2 are upward VY and signed VX in 8.8 units. +4 and +6 are signed integer Y and X displacements. +8 holds the variant. With vacancies the order is 3, 2, 1, 0. | `82:DEE8`, `82:DEF0`, `82:DEF8`, `82:DF00`, `82:DF08` |
| Shared actor pool | $1428 | 512 | Eight $40-byte slots up to the exclusive bound $1628. Allocation checks the first word and the update pass tests its low byte. | `82:E182`, `82:E1A6`, `82:E1AA`, `82:835D`, `80:D4AB` |
| Absolute low RAM | $0000 | 16 | The scan builds a temporary two-byte list of matching slot addresses. Launch setup later overwrites its first two entries with the X and Y deltas. | `82:E196`, `82:DEF3`, `82:DEFB`, `82:DF15`, `82:DF1E` |
| Petitpider direct page | +$00 | 1 | Active byte. Incremented on a successful allocation and cleared together with primary state during release. | `82:DECB`, `80:D4AB`, `82:83A5` |
| Petitpider direct page | +$01 | 1 | Even dispatch offset. Zero initializes, 2 flies, 4 waits for the landing marker, 6 walks and 8 climbs. | `88:8162`, `88:81A1`, `88:81EC`, `88:8202`, `88:82B2` |
| Petitpider direct page | +$04 | 3 | X as a fractional low byte followed by a 16-bit integer. Launch writes the integer portion. Movement carries into the high byte. | `82:DF18`, `82:8211`, `82:821E`, `82:8245` |
| Petitpider direct page | +$07 | 3 | Y as a fractional low byte followed by a 16-bit integer. Subtraction of positive VY moves up. | `82:DF21`, `82:8227`, `82:823A`, `82:8265` |
| Petitpider direct page | +$0A | 1 | Type $2B selects the $80:F8CB stub through byte offset $56 in the type table. | `82:DED0`, `80:D4F9`, `80:D4FD` |
| Petitpider direct page | +$0B | 1 | The low byte of the variant word survives the overlapping owner write. Zero chooses speed 1 and sequences 4 and 5. Nonzero chooses speed 3 and sequences $0A and $0B. | `82:DEEB`, `88:820E`, `88:8242`, `88:8281`, `88:8290` |
| Petitpider direct page | +$0C | 2 | Boss direct-page base copied with TDC. Read this 16-bit address into X before inspecting owner +$01. | `82:DF24`, `82:DF25`, `88:8169`, `88:816B` |
| Petitpider direct page | +$0F | 1 | Second byte of the active sequence record. Bit 7 permits the transition from landing to walking before another sequence tick. | `84:8F44`, `88:81FC`, `88:81FE`, `84:8EFD` |
| Petitpider direct page | +$11 | 1 | Facing uses bit $40. Set chooses positive X, including exact player ties. The wall transition toggles that bit. | `82:DEDC`, `87:9EE4`, `87:9EEF`, `88:820A`, `88:827F` |
| Petitpider direct page | +$13 | 1 | Remaining calls to the advance routine before a record change. Initialized from the current record's first byte. | `84:8F3E`, `84:8EEE` |
| Petitpider direct page | +$14 | 2 | Low word of the selected record pointer. The inherited selector resolves a bank-$AF stream. Normal records advance by three bytes. | `84:8F20`, `84:8F38`, `84:8EF8`, `84:8F01` |
| Petitpider direct page | +$16 | 1 | Inherited sequence-set index. The boss type table supplies $9F, giving the pointer at $AF:A1DD. | `82:DEDF`, `82:DEE1`, `84:8F0E` |
| Petitpider direct page | +$1A | 2 | Signed horizontal 8.8 velocity. Flight side contact clears it. Walking sets it to plus or minus one or three pixels per update. | `82:DF03`, `88:81F3`, `88:8217`, `88:8221`, `88:822F`, `88:8239` |
| Petitpider direct page | +$1C | 2 | Signed vertical 8.8 velocity. Flight subtracts gravity. Walking clears it. Climbing stores $0100 or $0300. | `82:DF0B`, `82:81F7`, `88:823E`, `88:8299`, `88:82A5` |
| Petitpider direct page | +$1E | 1 | Unsigned gravity byte $40, subtracted from the 8.8 vertical velocity during flight. | `88:81B3`, `82:81EC`, `82:81EE` |
| Petitpider direct page | +$20 | 2 | Hitbox word reference changes from $C3D7 to $C3E1 on wall contact, interpreted relative to the expected $86 data bank. | `88:81BC`, `88:82AC` |
| Petitpider direct page | +$26 | 1 | Contact damage initialized to four, matching the value used in Petitpider.cs. | `88:81AB` |
| Petitpider direct page | +$27 | 1 | Health initialized to two. The post-interaction test masks out bit 7. | `88:81A3`, `88:817C`, `88:817E` |
| Petitpider direct page | +$29 | 1 | Signed horizontal probe displacement in pixels from the updated position, either -8 or +8. | `88:8265`, `88:826C`, `88:8270` |
| Petitpider direct page | +$2A | 1 | Vertical probe displacement, zero on the walking path. | `88:826E`, `88:8270` |
| Petitpider direct page | +$2B | 1 | Contact flags after flight movement. Test $04 first for landing, then $01 and $02 for horizontal interruption. | `88:81CF`, `88:81D1`, `88:81D7`, `88:81DD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9B9` | `B6 FB` | `80` | `80:FBB6` | `80:D55A` | Regular type $63, byte offset $C6. |
| `80:FBB7` | `76 DB 82` | encoded | `82:DB76` | `80:FBB6` | Bosspider primary dispatch. |
| `82:DB7F` | `63 DC` | `82` | `82:DC63` | `82:DB78` | Battle entry at primary offset $04 in the program-bank word table at $82:DB7B. |
| `82:DB81` | `7F DF` | `82` | `82:DF7F` | `82:DB78` | Primary offset $06 enters a separate substate dispatcher, also the parent state that ends the child. |
| `82:DCE2` | `8D DE` | `82` | `82:DE8D` | `82:DC65` | Battle substate $0A at $82:DCD8 + $0A, one word per even byte offset. |
| `82:DEB9` | `7D E1` | `82` | `82:E17D` | `82:DEB8` | Count and list matching slots in program bank $82. |
| `82:DEC6` | `58 83 82` | encoded | `82:8358` | `82:DEC5` | Allocate from the same $1428-based slot pool. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Per-slot dispatch called by this pool pass. |
| `80:F7E9` | `CB F8` | `80` | `80:F8CB` | `80:D4FD` | Type $2B indexes $80:F793 by twice the type. The selected little-endian word stays in program bank $80. |
| `80:F8CC` | `62 81 88` | encoded | `88:8162` | `80:F8CB` | Long call to the Petitpider update. |
| `88:8195` | `9F 81` | `88` | `88:819F` | `88:8164` | Initialize at byte offset $00 in the bank-$88 word table. |
| `88:8197` | `C7 81` | `88` | `88:81C7` | `88:8164` | Fly and resolve contact at byte offset $02 in the bank-$88 word table. |
| `88:8199` | `FC 81` | `88` | `88:81FC` | `88:8164` | Wait for the landing marker at byte offset $04 in the bank-$88 word table. |
| `88:819B` | `59 82` | `88` | `88:8259` | `88:8164` | Walk and probe the wall at byte offset $06 in the bank-$88 word table. |
| `88:819D` | `BB 82` | `88` | `88:82BB` | `88:8164` | Climb at byte offset $08 in the bank-$88 word table. |
| `88:8187` | `A3 83 82` | encoded | `82:83A3` | `88:8186` | Tail call to the shared slot cleanup routine. |
| `88:8205` | `D4 9E 87` | encoded | `87:9ED4` | `88:8204` | Compare child and player X for walking direction. |
| `88:81C8` | `E8 81 82` | encoded | `82:81E8` | `88:81C7` | Flight updates velocity before moving. |
| `88:81CC` | `BE 91 84` | encoded | `84:91BE` | `88:81CB` | Map collision helper that refreshes the flight flags. |
| `88:825A` | `3E 82 82` | encoded | `82:823E` | `88:8259` | Horizontal-only position update. |
| `88:8271` | `A0 90 84` | encoded | `84:90A0` | `88:8270` | Point collision query after walking. |
| `88:82BC` | `5D 82 82` | encoded | `82:825D` | `88:82BB` | Vertical-only position update. |
| `82:DDFB` | `B2 E0` | `82` | `82:E0B2` | `82:DDFA` | Descent tail invokes the proximity decision. |
| `82:DE1A` | `B2 E0` | `82` | `82:E0B2` | `82:DE19` | Horizontal movement invokes the same proximity decision. |
| `82:E0B7` | `7D E1` | `82` | `82:E17D` | `82:E0B6` | Count before arming a travel launch. The spawn loop checks again later. |
| `82:DCE0` | `1D DE` | `82` | `82:DE1D` | `82:DC65` | Offset $08 in the boss battle word table contains a separate route to the same launch timer. |
| `82:DBAC` | `7D 82 82` | encoded | `82:827D` | `82:DBAB` | Set up the boss slot before it can launch children. |
| `88:81E7` | `07 8F 84` | encoded | `84:8F07` | `88:81E6` | The landing branch requests sequence 3. |
| `88:8255` | `EA 8E 84` | encoded | `84:8EEA` | `88:8254` | Tick while waiting for the landing marker. |
| `AF:A1DD` | `2D E5 AF` | encoded | `AF:E52D` | `84:8F1C` | Sequence-set pointer $AF:A000 + 3 times $9F. The word load at $84:8F1C and bank load at $84:8F24 consume this single entry. |
| `88:818F` | `6E 80 82` | encoded | `82:806E` | `88:818E` | Outside the wider rectangle, the child branches to direct release. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D68A` | `03568A` | `82:DEE8` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 38. Launch record 3, variant. The word index decreases by two at each field. |
| `86:D688` | `035688` | `82:DEF0` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 36. Launch record 3, integer X offset. The word index decreases by two at each field. |
| `86:D686` | `035686` | `82:DEF8` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 34. Launch record 3, integer Y offset. The word index decreases by two at each field. |
| `86:D684` | `035684` | `82:DF00` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 32. Launch record 3, horizontal speed. The word index decreases by two at each field. |
| `86:D682` | `035682` | `82:DF08` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 30. Launch record 3, upward speed. The word index decreases by two at each field. |
| `86:D680` | `035680` | `82:DEE8` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 28. Launch record 2, variant. The word index decreases by two at each field. |
| `86:D67E` | `03567E` | `82:DEF0` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 26. Launch record 2, integer X offset. The word index decreases by two at each field. |
| `86:D67C` | `03567C` | `82:DEF8` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 24. Launch record 2, integer Y offset. The word index decreases by two at each field. |
| `86:D67A` | `03567A` | `82:DF00` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 22. Launch record 2, horizontal speed. The word index decreases by two at each field. |
| `86:D678` | `035678` | `82:DF08` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 20. Launch record 2, upward speed. The word index decreases by two at each field. |
| `86:D676` | `035676` | `82:DEE8` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 18. Launch record 1, variant. The word index decreases by two at each field. |
| `86:D674` | `035674` | `82:DEF0` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 16. Launch record 1, integer X offset. The word index decreases by two at each field. |
| `86:D672` | `035672` | `82:DEF8` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 14. Launch record 1, integer Y offset. The word index decreases by two at each field. |
| `86:D670` | `035670` | `82:DF00` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 12. Launch record 1, horizontal speed. The word index decreases by two at each field. |
| `86:D66E` | `03566E` | `82:DF08` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 10. Launch record 1, upward speed. The word index decreases by two at each field. |
| `86:D66C` | `03566C` | `82:DEE8` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 8. Launch record 0, variant. The word index decreases by two at each field. |
| `86:D66A` | `03566A` | `82:DEF0` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 6. Launch record 0, integer X offset. The word index decreases by two at each field. |
| `86:D668` | `035668` | `82:DEF8` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 4. Launch record 0, integer Y offset. The word index decreases by two at each field. |
| `86:D666` | `035666` | `82:DF00` | 1 | 2 | 2 | 2 | Operand `86:D664`, first byte index 2. Launch record 0, horizontal speed. The word index decreases by two at each field. |
| `86:D664` | `035664` | `82:DF08` | 1 | 2 | 2 | 2 | Launch record 0, upward speed. The word index decreases by two at each field. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Tail of the regular dispatcher from x1-service-80d2c1. D=$0E68 in the controlled case, DBR=$86.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Use the actor type from the direct page.
80:D558   8   8   ASL A             ; Double $63 to $C6. Carry is clear.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the program-bank word at $80:F9B9. The child pool uses a different table.
```

### 80:FBB6

Bank-$80 veneer for type $63. File offset $007BB6.

```asm
; Source    M   X   Instruction       Interpretation
80:FBB6   8   8   JSL $82DB76       ; Dispatch the stage $09 boss without changing D or DBR.
80:FBBA   8   8   RTS               ; After the long return, use the short return address of the original slot walker.
```

### 82:DB76

Dispatch Bosspider primary state.

```asm
; Source    M   X   Instruction       Interpretation
82:DB76   8   8   LDX $01           ; Load the byte offset from boss +$01.
82:DB78   8   8   JMP ($DB7B,X)     ; Offset $04 enters the battle dispatcher. Offset $06 reaches the sequence that Petitpider checks after its own update.
```

### 82:DC63

Select the boss battle substate.

```asm
; Source    M   X   Instruction       Interpretation
82:DC63   8   8   LDX $02           ; Boss +$02 already holds a byte offset.
82:DC65   8   8   JSR ($DCD8,X)     ; Offset $0A selects the child launch countdown. The caller resumes at $82:DC68 after its RTS.
```

### 82:DE8D

Countdown and resume path.

```asm
; Source    M   X   Instruction       Interpretation
82:DE8D   8   8   DEC $35           ; Decrement first. A timer originally set to $20 reaches $10 on the sixteenth invocation.
82:DE8F   8   8   BNE $82:DEA0      ; A nonzero timer goes to the single spawn comparison.
82:DE91   8   8   STZ $1E           ; On expiration clear boss +$1E.
82:DE93   8   8   LDA $03
82:DE95   8   8   STA $02           ; Restore the substate held in +$03.
82:DE97   8   8   LDA #$00
82:DE99   8   8   JSL $848F07       ; Select sequence zero.
82:DE9D   8   8   JMP $DF2F         ; Return through the shared 8-bit index epilogue.
```

### 82:DEA0

Recognize one launch opportunity.

```asm
; Source    M   X   Instruction       Interpretation
82:DEA0   8   8   LDA $35
82:DEA2   8   8   CMP #$10          ; Compare the decremented timer with $10.
82:DEA4   8   8   BEQ $82:DEA9      ; Equality selects the launch loop. No subsequent countdown value retries a failed allocation.
82:DEA6   8   8   JMP $DF2F         ; All other nonzero values return without a launch.
```

### 82:DEA9

Rescan existing Petitpiders for each requested child.

```asm
; Source    M   X   Instruction       Interpretation
82:DEA9   8   8   REP #$10
82:DEAB   8  16   LDY #$0026        ; Start at decimal byte offset 38, the last word of record 3 in a four-record table.
82:DEAE   8  16   STY $37           ; The cursor is a 16-bit word even though the next helper returns 8-bit indices.
82:DEB0   8  16   SEP #$10
82:DEB2   8   8   SEP #$10          ; Loop reentry restores 8-bit indices after CPY #$FFFE.
82:DEB4   8   8   LDA #$2B
82:DEB6   8   8   STA $0A           ; Temporarily replace the boss type with the Petitpider type $2B used as scan key.
82:DEB8   8   8   JSR $E17D         ; Count matching non-self slots with bases $1428 through $15E8 in steps of $40. Y is twice the count.
82:DEBB   8   8   LDA #$63
82:DEBD   8   8   STA $0A           ; Restore Bosspider type $63 before testing the count.
82:DEBF   8   8   CPY #$08          ; Y = $08 means four occupied matching slots. The pool has only eight slots, so BPL is unambiguous here.
82:DEC1   8   8   BPL $82:DF2F      ; At or above four matching slots, end the batch immediately.
```

### 82:DEC3

Acquire and initialize the next available slot.

```asm
; Source    M   X   Instruction       Interpretation
82:DEC3   8   8   REP #$10          ; Switch to 16-bit slot indices.
82:DEC5   8  16   JSL $828358       ; Find the first slot whose initial word is zero. On success X is its base and Z is set.
82:DEC9   8  16   BNE $82:DF2F      ; A full pool stops the batch without undoing earlier launches.
82:DECB   8  16   INC $0000,X       ; Activate the free slot by incrementing its low byte. Its +$01 remains zero for initialization. For t269 in the controlled launch the child pass has already finished.
82:DECE   8  16   LDA #$2B
82:DED0   8  16   STA $000A,X       ; Install type $2B, the index of the bank-$80 dispatch stub.
82:DED3   8  16   LDA $18
82:DED5   8  16   STA $0018,X       ; Inherit the byte at boss +$18.
82:DED8   8  16   LDA $11
82:DEDA   8  16   ORA $34
82:DEDC   8  16   STA $0011,X       ; Inherit the boss flags ORed with the saved mask at +$34.
82:DEDF   8  16   LDA $16
82:DEE1   8  16   STA $0016,X       ; Reuse the boss sequence set at +$16.
```

### 82:DEE4

Read a launch tuple backwards and publish child position and owner.

```asm
; Source    M   X   Instruction       Interpretation
82:DEE4   8  16   REP #$20
82:DEE6  16  16   LDY $37           ; Reload the word cursor after both helpers. The absolute indexed loads assume DBR $86.
82:DEE8  16  16   LDA $D664,Y       ; $86:D664 + Y reads record +8, the variant word. The first record read is index 3.
82:DEEB  16  16   STA $000B,X       ; Write both bytes at +$0B. The parent pointer below deliberately replaces the high byte at +$0C.
82:DEEE  16  16   DEY
82:DEEF  16  16   DEY
82:DEF0  16  16   LDA $D664,Y       ; Read signed spawn delta X at record +6.
82:DEF3  16  16   STA $0000         ; Reuse absolute scratch $0000 after the scan.
82:DEF6  16  16   DEY
82:DEF7  16  16   DEY
82:DEF8  16  16   LDA $D664,Y       ; Read signed spawn delta Y at record +4.
82:DEFB  16  16   STA $0002         ; Stage delta Y in absolute scratch $0002.
82:DEFE  16  16   DEY
82:DEFF  16  16   DEY
82:DF00  16  16   LDA $D664,Y
82:DF03  16  16   STA $001A,X       ; Store record +2 as signed horizontal 8.8 velocity.
82:DF06  16  16   DEY
82:DF07  16  16   DEY
82:DF08  16  16   LDA $D664,Y
82:DF0B  16  16   STA $001C,X       ; Store record +0 as upward-positive vertical 8.8 velocity.
82:DF0E  16  16   DEY
82:DF0F  16  16   DEY
82:DF10  16  16   STY $37           ; Ten decrements per child leave offsets $1C, $12, $08 and finally $FFFE. The cursor stops at the first missing slot. Zero free slots leave 38 and one free leaves 28.
82:DF12  16  16   LDA $05
82:DF14  16  16   CLC
82:DF15  16  16   ADC $0000
82:DF18  16  16   STA $0005,X       ; Child X integer word = boss X plus signed delta X. The fractional byte is outside this write.
82:DF1B  16  16   LDA $08
82:DF1D  16  16   CLC
82:DF1E  16  16   ADC $0002
82:DF21  16  16   STA $0008,X       ; Child Y integer word = boss Y plus signed delta Y.
82:DF24  16  16   TDC               ; TDC obtains the current boss direct-page base.
82:DF25  16  16   STA $000C,X       ; Publish that 16-bit base as the parent reference at child +$0C.
82:DF28  16  16   SEP #$20
82:DF2A   8  16   CPY #$FFFE        ; Underflow to $FFFE means all four records were consumed.
82:DF2D   8  16   BNE $82:DEB2      ; Otherwise count again, including all previously activated slots.
82:DF2F   8  16   SEP #$10          ; Restore 8-bit indices for every return path.
82:DF31   8   8   RTS
```

### 82:E17D

Collect matching slot bases and return the list size in bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:E17D   8   8   REP #$30          ; Use 16-bit accumulator and indices for slot and scratch addresses.
82:E17F  16  16   LDY #$0000        ; Y starts at zero and advances in two-byte units.
82:E182  16  16   LDX #$1428        ; Begin with slot base $1428.
82:E185  16  16   LDA $0000,X
82:E188  16  16   BEQ $82:E1A4      ; An all-zero leading word is free.
82:E18A  16  16   SEP #$20
82:E18C   8  16   LDA $000A,X
82:E18F   8  16   CMP $0A           ; Compare the candidate's type byte with the caller's temporary +$0A.
82:E191   8  16   REP #$20
82:E193  16  16   BNE $82:E1A4      ; Skip every other type. There is no owner comparison.
82:E195  16  16   TXA
82:E196  16  16   STA $0000,Y       ; Store the matching slot base at absolute $0000 + Y.
82:E199  16  16   TDC
82:E19A  16  16   STA $002C         ; Temporarily save the direct-page base for self exclusion.
82:E19D  16  16   CPX $002C
82:E1A0  16  16   BEQ $82:E1A4      ; A self match does not increase the byte count.
82:E1A2  16  16   INY               ; Two INY instructions advance over one word.
82:E1A3  16  16   INY
82:E1A4  16  16   TXA
82:E1A5  16  16   CLC
82:E1A6  16  16   ADC #$0040        ; Each candidate occupies $40 bytes.
82:E1A9  16  16   TAX
82:E1AA  16  16   CMP #$1628
82:E1AD  16  16   BCC $82:E185      ; Stop at the exclusive bound $1628 after eight slots.
82:E1AF  16  16   SEP #$30          ; Return both register widths to 8 bits.
82:E1B1   8   8   RTS
```

### 82:8358

First-free search through the same eight slots.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30          ; Use 16-bit comparisons for both slot occupancy and address.
82:835A  16  16   LDX #$1428
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; The first zero word branches to the shared success return at $82:833B.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by the same $40-byte stride as the count routine.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop when X reaches $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; No free slot leaves A = 1 and Z clear.
82:8371   8  16   RTL
```

### 82:833B

Successful allocation returns the index and a condition flag.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets M and Z together. The caller tests Z and uses 16-bit X as the slot base.
82:833D   8  16   RTL
```

### 80:D4A3

One normal ascending pass through the shared actor pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Use $1428 as the initial direct page.
80:D4A8  16   8   TCD               ; Each loop iteration makes one slot the active direct page.
80:D4A9  16   8   SEP #$30          ; Establish an 8-bit accumulator and indices before dispatch.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip inactive slots. This pass reads the low byte only, while the allocator checks a word.
80:D4AF   8   8   JSR $D4E9         ; Dispatch the live slot through its type.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance D by $40 for the next candidate.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Process up to and including $15E8, then leave the loop.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Save the previous position and dispatch the actor type.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save the current X integer word at +$22.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save the current Y integer word at +$24.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 of the per-slot +$0E flags.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double type $2B to obtain byte offset $56.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use the program bank to read $80:F793 + $56. The table entry leads to the Petitpider stub.
```

### 80:F8CB

Type $2B trampoline.

```asm
; Source    M   X   Instruction       Interpretation
80:F8CB   8   8   JSL $888162       ; JSL enters the bank-$88 child controller with both widths still 8 bits.
80:F8CF   8   8   RTS               ; The stub returns to the original JSR in the pool loop.
```

### 88:8162

Dispatch Petitpider once before testing the owner.

```asm
; Source    M   X   Instruction       Interpretation
88:8162   8   8   LDX $01           ; Read +$01 as a byte offset. The five reviewed entries use $00, $02, $04, $06 and $08.
88:8164   8   8   JSR ($8195,X)     ; JSR reads a program-bank word at $88:8195 + X without doubling the offset or checking a bound.
```

### 88:8167

Check the owning boss after the selected child state returns.

```asm
; Source    M   X   Instruction       Interpretation
88:8167   8   8   REP #$10          ; Use a 16-bit index for the owner's slot address.
88:8169   8  16   LDX $0C           ; Load the pointer installed from the boss direct page at $82:DF25.
88:816B   8  16   LDA $0001,X       ; Read the owner's primary state at offset +$01, without checking its type.
88:816E   8  16   CMP #$06
88:8170   8  16   BEQ $88:8182      ; Boss state $06 forces the effect and cleanup path. This test occurs after child movement. Following a lethal pellet at t381 the positive active bytes next reach this branch at t423.
88:8172   8  16   JSL $849B03       ; Enter the first interaction routine. Its normal exits narrow X again.
```

### 88:8176

Handle interaction result and remaining health.

```asm
; Source    M   X   Instruction       Interpretation
88:8176   8   8   JSL $849B43       ; The second helper scans candidate slots beginning at $1228. It sets its own index width and returns to 8-bit widths.
88:817A   8   8   BEQ $88:818A      ; A zero result skips the health branch and reaches the visibility work.
88:817C   8   8   LDA $27
88:817E   8   8   AND #$7F          ; Only the low seven health bits count.
88:8180   8   8   BNE $88:818A      ; A nonzero remainder also skips destruction. A nonzero interaction result and zero remainder fall through.
```

### 88:8182

Effect and slot release.

```asm
; Source    M   X   Instruction       Interpretation
88:8182   8   8   JSL $84A4AB       ; Call the shared effect routine using the child's position. Owner state $06 branches here with 16-bit X. The interaction path can arrive with 8-bit X. A saturated small pool produces four failed child effect requests after their final horizontal movement.
88:8186   8   8   JML $8283A3       ; Tail jump to clear the slot. The bounds path can enter here directly and bypass the effect. The index width can differ across these paths without affecting the clearing stores.
```

### 88:818A

Common visibility processing and wider bounds check.

```asm
; Source    M   X   Instruction       Interpretation
88:818A   8   8   JSL $8280B4       ; Update the visibility flags and service the slot using its +$12 selector.
88:818E   8   8   JSL $82806E       ; Compare integer position relative to the camera against a larger rectangle.
88:8192   8   8   BCS $88:8186      ; Carry set branches directly to the release jump, skipping the effect.
88:8194   8   8   RTL               ; Return through the bank-$80 stub.
```

### 82:83A3

Release the slot by clearing selected words.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear +$00 and +$01 together. Clearing this word makes the slot eligible for the first-free scan.
82:83A7  16   8   STZ $02           ; Clear the next pair, +$02 and +$03.
82:83A9  16   8   STZ $0E           ; Clear flags at +$0E and +$0F.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. This routine does not zero the complete slot.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 88:819F

Initialize the child without replacing its launch velocity.

```asm
; Source    M   X   Instruction       Interpretation
88:819F   8   8   LDA #$02
88:81A1   8   8   STA $01           ; Write flight offset $02. Flight does not run until a later dispatch.
88:81A3   8   8   STA $27           ; Initial health is 2.
88:81A5   8   8   LDA #$03
88:81A7   8   8   STA $28           ; Set +$28 to 3 for interaction lookup.
88:81A9   8   8   LDA #$04
88:81AB   8   8   STA $26           ; Set the contact damage byte to 4.
88:81AD   8   8   LDA #$06
88:81AF   8   8   STA $12           ; Set the +$12 selector to $06.
88:81B1   8   8   LDA #$40
88:81B3   8   8   STA $1E           ; Install gravity $40, one quarter of a pixel per update squared in the 8.8 velocity convention.
88:81B5   8   8   STZ $30           ; Clear the interaction gate at +$30.
88:81B7   8   8   REP #$20
88:81B9  16   8   LDA #$C3D7
88:81BC  16   8   STA $20           ; Install the initial two-byte hitbox reference $C3D7. The standard data bank is $86.
88:81BE  16   8   SEP #$20
88:81C0   8   8   LDA #$02
88:81C2   8   8   JSL $848F07       ; Select sequence 2 without running the regular advance helper.
88:81C6   8   8   RTS
```

### 88:81C7

Integrate flight before deciding contact priority.

```asm
; Source    M   X   Instruction       Interpretation
88:81C7   8   8   JSL $8281E8       ; Apply gravity and move both axes.
88:81CB   8   8   JSL $8491BE       ; Refresh contact flags through the slot collision helper.
88:81CF   8   8   LDA $2B
88:81D1   8   8   AND #$04
88:81D3   8   8   BNE $88:81E4      ; Mask $04 wins over both side bits and goes directly to the landing transition.
88:81D5   8   8   LDA $2B
88:81D7   8   8   AND #$01
88:81D9   8   8   BNE $88:81F1      ; Mask $01 selects the horizontal stop.
88:81DB   8   8   LDA $2B
88:81DD   8   8   AND #$02
88:81DF   8   8   BNE $88:81F1      ; Mask $02 selects the same stop.
88:81E1   8   8   JMP $81F7         ; No contact reaches the ordinary advance helper.
```

### 88:81E4

Landing takes priority and skips ordinary advancement.

```asm
; Source    M   X   Instruction       Interpretation
88:81E4   8   8   LDA #$03
88:81E6   8   8   JSL $848F07       ; Select landing sequence 3.
88:81EA   8   8   LDA #$04
88:81EC   8   8   STA $01           ; Set state offset $04. No explicit velocity clear occurs in this branch. Slow pair at t317 and fast pair at t322 in the stage $09 sequence.
88:81EE   8   8   JMP $81FB         ; Jump to RTS without ticking the new sequence.
```

### 88:81F1

Side contact and ordinary flight tail.

```asm
; Source    M   X   Instruction       Interpretation
88:81F1   8   8   REP #$20
88:81F3  16   8   STZ $1A           ; A side contact zeroes both horizontal velocity bytes only.
88:81F5  16   8   SEP #$20
88:81F7   8   8   JSL $848EEA       ; Advance the current sequence after ordinary flight or a side stop.
88:81FB   8   8   RTS               ; Also the target of the landing return jump.
```

### 88:81FC

Read the landing marker before advancing it.

```asm
; Source    M   X   Instruction       Interpretation
88:81FC   8   8   LDA $0F
88:81FE   8   8   BPL $88:8254      ; While +$0F bit 7 is clear, advance the sequence and return. A marker loaded by that call is seen on a later invocation.
88:8200   8   8   LDA #$06
88:8202   8   8   STA $01           ; A negative marker selects walking offset $06. These transitions occur on t350 and t355.
88:8204   8   8   JSL $879ED4       ; Compare against player X to update the facing bit.
88:8208   8   8   LDA $11
88:820A   8   8   AND #$40
88:820C   8   8   BNE $88:8226      ; Set bit $40 selects positive X.
88:820E   8   8   LDA $0B
88:8210   8   8   BNE $88:821C      ; For negative X, a nonzero variant selects the fast path.
88:8212   8   8   REP #$10
88:8214   8  16   LDX #$FF00
88:8217   8  16   STX $1A           ; Slow left velocity is $FF00, or -1 pixel per update.
88:8219   8  16   JMP $823B         ; Join the common walk setup with 16-bit X.
```

### 88:821C

Fast walk to the left.

```asm
; Source    M   X   Instruction       Interpretation
88:821C   8   8   REP #$10
88:821E   8  16   LDX #$FD00
88:8221   8  16   STX $1A           ; Store $FD00, or -3 pixels per update.
88:8223   8  16   JMP $823B         ; Join the common setup.
```

### 88:8226

Positive walking direction.

```asm
; Source    M   X   Instruction       Interpretation
88:8226   8   8   LDA $0B
88:8228   8   8   BNE $88:8234      ; A nonzero variant branches to the faster positive speed.
88:822A   8   8   REP #$10
88:822C   8  16   LDX #$0100
88:822F   8  16   STX $1A           ; Slow right velocity is $0100, or +1 pixel per update.
88:8231   8  16   JMP $823B         ; Join the common setup.
```

### 88:8234

Fast walk to the right.

```asm
; Source    M   X   Instruction       Interpretation
88:8234   8   8   REP #$10
88:8236   8  16   LDX #$0300
88:8239   8  16   STX $1A           ; Store $0300, or +3 pixels per update, and fall through with 16-bit X.
```

### 88:823B

Complete walking setup.

```asm
; Source    M   X   Instruction       Interpretation
88:823B   8  16   LDX #$0000
88:823E   8  16   STX $1C           ; Clear vertical speed on the transition to walking.
88:8240   8  16   SEP #$10          ; Restore 8-bit indices before selecting the sequence.
88:8242   8   8   LDA $0B
88:8244   8   8   BEQ $88:824B      ; A zero variant selects sequence 4.
88:8246   8   8   LDA #$0A
88:8248   8   8   JMP $824D         ; Otherwise carry sequence $0A to the common selector.
```

### 88:824B

Select the walking sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:824B   8   8   LDA #$04          ; Load sequence 4 only for the slow variant.
88:824D   8   8   JSL $848F07       ; Select sequence 4 or $0A.
88:8251   8   8   JMP $8258         ; Skip ordinary advancement on the entry update.
```

### 88:8254

Landing wait tail.

```asm
; Source    M   X   Instruction       Interpretation
88:8254   8   8   JSL $848EEA       ; Advance the landing sequence only while +$0F bit 7 was clear.
88:8258   8   8   RTS               ; The transition path also uses this return.
```

### 88:8259

Walk first, then choose the signed horizontal probe.

```asm
; Source    M   X   Instruction       Interpretation
88:8259   8   8   JSL $82823E       ; Integrate horizontal speed before checking the wall.
88:825D   8   8   LDA $11
88:825F   8   8   AND #$40
88:8261   8   8   BNE $88:826A      ; Facing bit $40 selects the positive probe.
88:8263   8   8   LDA #$F8
88:8265   8   8   STA $29           ; Otherwise use signed -8 relative to the updated X coordinate.
88:8267   8   8   JMP $826E         ; Skip the positive alternative.
```

### 88:826A

Probe the map at the updated center plus the chosen offset.

```asm
; Source    M   X   Instruction       Interpretation
88:826A   8   8   LDA #$08
88:826C   8   8   STA $29           ; The right-facing branch writes +8.
88:826E   8   8   STZ $2A           ; Both directions sample at zero vertical offset.
88:8270   8   8   JSL $8490A0       ; Resolve the collision code at the signed probe position.
88:8274   8   8   CMP #$3B          ; Only exact equality with $3B selects climbing.
88:8276   8   8   BEQ $88:827B      ; Enter the wall transition if the code matches.
88:8278   8   8   JMP $82B4         ; All other results skip the transition and reach the ordinary tick.
```

### 88:827B

Turn before starting the climb.

```asm
; Source    M   X   Instruction       Interpretation
88:827B   8   8   LDA $11
88:827D   8   8   EOR #$40          ; Toggle bit $40 and preserve every other flag.
88:827F   8   8   STA $11           ; Commit the reversed facing direction.
88:8281   8   8   LDA $0B
88:8283   8   8   BEQ $88:828A      ; A zero variant selects sequence 5.
88:8285   8   8   LDA #$0B
88:8287   8   8   JMP $828C         ; The fast variant passes $0B to the sequence selector.
```

### 88:828A

Select climb sequence and slow velocity.

```asm
; Source    M   X   Instruction       Interpretation
88:828A   8   8   LDA #$05          ; Slow path loads sequence 5.
88:828C   8   8   JSL $848F07       ; Select sequence 5 or $0B. Both paths still tick the new sequence this update. The initial countdown drops from 4 to 3 or from 2 to 1 respectively.
88:8290   8   8   LDA $0B
88:8292   8   8   BNE $88:82A0      ; A nonzero variant takes the fast vertical path.
88:8294   8   8   REP #$20
88:8296  16   8   LDA #$0100
88:8299  16   8   STA $1C           ; The slow path stores positive $0100 in vertical speed, meaning upward travel.
88:829B  16   8   STZ $1A           ; Clear the horizontal velocity word.
88:829D  16   8   JMP $82A9         ; Join common climb setup while the accumulator is 16 bits.
```

### 88:82A0

Fast climbing velocity.

```asm
; Source    M   X   Instruction       Interpretation
88:82A0   8   8   REP #$20
88:82A2  16   8   LDA #$0300
88:82A5  16   8   STA $1C           ; The fast path stores upward $0300.
88:82A7  16   8   STZ $1A           ; Clear the horizontal velocity word.
```

### 88:82A9

Install the climbing hitbox and next state.

```asm
; Source    M   X   Instruction       Interpretation
88:82A9  16   8   LDA #$C3E1
88:82AC  16   8   STA $20           ; Replace $C3D7 with $C3E1. With data bank $86, the half extents change from (8,7) to (7,11).
88:82AE  16   8   SEP #$20          ; Return to byte fields.
88:82B0   8   8   LDA #$08
88:82B2   8   8   STA $01           ; Select offset $08. The first vertical move waits for that dispatch.
```

### 88:82B4

Common walking and wall-turn tail.

```asm
; Source    M   X   Instruction       Interpretation
88:82B4   8   8   SEP #$20
88:82B6   8   8   JSL $848EEA       ; Advance on the wall turn itself, unlike entering landing or walking.
88:82BA   8   8   RTS
```

### 88:82BB

Climb until the shared post-state logic intervenes.

```asm
; Source    M   X   Instruction       Interpretation
88:82BB   8   8   JSL $82825D       ; Subtract vertical speed from Y. No additional wall check occurs in this handler.
88:82BF   8   8   JSL $848EEA       ; Advance the climbing sequence.
88:82C3   8   8   RTS               ; Return for the owner, interaction and bounds checks.
```

### 87:9ED4

Determine walking direction from the player's integer X.

```asm
; Source    M   X   Instruction       Interpretation
87:9ED4   8   8   REP #$20
87:9ED6  16   8   LDA $0BAD         ; Read player X as a word.
87:9ED9  16   8   SEC
87:9EDA  16   8   SBC $05           ; Subtract child X with carry initially set.
87:9EDC  16   8   BCC $87:9EE9      ; Borrow means the player is left of the child.
87:9EDE  16   8   SEP #$20
87:9EE0   8   8   LDA #$40
87:9EE2   8   8   ORA $11
87:9EE4   8   8   STA $11           ; Otherwise set bit $40. An exact X tie therefore chooses right.
87:9EE6   8   8   JMP $9EF1         ; Return with an 8-bit accumulator.
```

### 87:9EE9

Player to the left.

```asm
; Source    M   X   Instruction       Interpretation
87:9EE9  16   8   SEP #$20
87:9EEB   8   8   LDA #$BF
87:9EED   8   8   AND $11           ; Mask only the facing bit.
87:9EEF   8   8   STA $11           ; Store the left-facing flags.
87:9EF1   8   8   RTL
```

### 82:81E8

Apply the unsigned gravity byte to a signed 8.8 velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Discard the byte above gravity.
82:81F1  16   8   SBC $1C           ; Compute gravity minus the previous vertical speed.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Complement and increment reverse the subtraction, giving VY minus gravity modulo 65536.
82:81F9  16   8   BRA $82:820B      ; Continue into the common two-axis integration routine.
```

### 82:820B

Integrate fractional position and carry into the high coordinate bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add horizontal speed to the low position word starting at the fractional X byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; If VX is negative, sign extend with $FF before adding the carry.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Commit the high X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward-positive vertical speed from the low Y word.
82:8227  16   8   STA $07           ; Commit fractional and low-integer Y together.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Extend negative VY into the high byte.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Commit high Y including borrow.
82:823C   8   8   PLP               ; Restore the caller's widths.
```

### 82:823D

Return after restoring the flight caller's flags.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to Petitpider for the contact probe.
```

### 82:823E

Walking horizontal integration.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A
82:8245  16   8   STA $04           ; Add signed speed at +$1A to the low position word.
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; The negative-speed branch uses the alternate high-byte adjustment.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00
82:8251   8   8   STA $06           ; Commit high X following the nonnegative addition.
82:8253   8   8   PLP               ; Restore the caller's flags.
```

### 82:825D

Climbing vertical integration.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract the upward-positive vertical speed.
82:8265  16   8   STA $07           ; Write the shifted Y position, including its fractional byte.
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275      ; The reviewed climbing variants are both positive, bypassing the negative-speed branch.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00
82:8271   8   8   STA $09           ; Propagate borrow into the high Y byte.
82:8273   8   8   PLP               ; Restore the caller's flags.
```

### 82:DDF5

Descent reaches a proximity test after the route probe.

```asm
; Source    M   X   Instruction       Interpretation
82:DDF5  16   8   SEP #$20
82:DDF7   8   8   JSR $E0EF         ; Probe for route changes before the launch decision.
82:DDFA   8   8   JSR $E0B2         ; Test for a nearby player. Another branch can jump directly to this call.
82:DDFD   8   8   RTS
```

### 82:DE0E

Traversal also tests proximity.

```asm
; Source    M   X   Instruction       Interpretation
82:DE0E   8   8   JSL $82823E       ; Move horizontally.
82:DE12   8   8   JSL $848EEA       ; Advance the current sequence.
82:DE16   8   8   JSR $E0EF         ; Probe for route changes.
82:DE19   8   8   JSR $E0B2         ; Apply the same proximity test as the descent tail.
82:DE1C   8   8   RTS
```

### 82:E0B2

Consider a new batch during travel.

```asm
; Source    M   X   Instruction       Interpretation
82:E0B2   8   8   LDA #$2B
82:E0B4   8   8   STA $0A           ; Identify matching slots using child type $2B.
82:E0B6   8   8   JSR $E17D         ; Count matching slots in units of two bytes.
82:E0B9   8   8   LDA #$63
82:E0BB   8   8   STA $0A           ; Restore type $63 before any exit.
82:E0BD   8   8   CPY #$08
82:E0BF   8   8   BPL $82:E0EC      ; Reject four or more, allowing one through three existing children at this gate.
82:E0C1   8   8   REP #$20
82:E0C3  16   8   LDA $08
82:E0C5  16   8   CMP #$017A
82:E0C8  16   8   BPL $82:E0EC      ; Reject if the 16-bit subtraction boss Y minus $017A has bit 15 clear. In the room this means Y at least 378.
82:E0CA  16   8   LDA $0BB0
82:E0CD  16   8   SEC
82:E0CE  16   8   SBC $08           ; Compute player Y minus boss Y using integer words.
82:E0D0  16   8   BCS $82:E0D6      ; On borrow, complement and increment to obtain the magnitude.
82:E0D2  16   8   EOR #$FFFF
82:E0D5  16   8   INC A
82:E0D6  16   8   CMP #$0020
82:E0D9  16   8   BCS $82:E0EC      ; A vertical separation of 32 pixels or greater fails. No horizontal distance check appears here.
82:E0DB  16   8   SEP #$20
82:E0DD   8   8   JMP $E0E0         ; Proceed to save and suspend the current movement substate.
```

### 82:E0E0

Save movement for resumption after a 32-count pause.

```asm
; Source    M   X   Instruction       Interpretation
82:E0E0   8   8   LDA $02
82:E0E2   8   8   STA $03           ; Copy the current substate to boss +$03.
82:E0E4   8   8   LDA #$0A
82:E0E6   8   8   STA $02           ; Set launch substate $0A.
82:E0E8   8   8   LDA #$20
82:E0EA   8   8   STA $35           ; Initialize the countdown to $20.
82:E0EC   8   8   SEP #$20          ; The rejection paths also return here with the accumulator forced to eight bits.
82:E0EE   8   8   RTS
```

### 82:DE1D

A second launch opportunity at the boss Y threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:DE1D   8   8   REP #$20
82:DE1F  16   8   LDA $08
82:DE21  16   8   CMP #$0100
82:DE24  16   8   BPL $82:DE2D      ; A nonnegative result from Y minus $0100 reaches the one-shot checks.
82:DE26  16   8   JSL $82825D       ; Otherwise update the vertical coordinate.
82:DE2A  16   8   JMP $DE86         ; Bypass the launch checks on this branch.
```

### 82:DE2D

Check flags and a random value before a launch with fixed resume offset.

```asm
; Source    M   X   Instruction       Interpretation
82:DE2D  16   8   SEP #$20
82:DE2F   8   8   LDA $1F
82:DE31   8   8   BNE $82:DE63      ; A nonzero +$1F skips the random call.
82:DE33   8   8   LDA $1E
82:DE35   8   8   BNE $82:DE63      ; A nonzero +$1E also skips the call.
82:DE37   8   8   LDA $0D
82:DE39   8   8   BNE $82:DE61      ; A nonzero +$0D branches to its clear path.
82:DE3B   8   8   JSL $849086       ; Call the generator only after all three zero checks.
82:DE3F   8   8   AND #$03
82:DE41   8   8   BNE $82:DE63      ; Only a result with both low bits clear selects this launch.
82:DE43   8   8   LDA #$0A
82:DE45   8   8   STA $02           ; Select battle substate $0A.
82:DE47   8   8   LDA #$0C
82:DE49   8   8   STA $03           ; Use a fixed resume offset of $0C instead of saving the current substate.
82:DE4B   8   8   LDA #$20
82:DE4D   8   8   STA $35           ; Arm the same $20 countdown as the proximity path.
82:DE4F   8   8   LDA #$01
82:DE51   8   8   STA $1E           ; Set +$1E until the end of the pause.
82:DE53   8   8   STA $0D           ; Set +$0D to bypass a later random opportunity.
82:DE55   8   8   REP #$20
82:DE57  16   8   LDA #$0300
82:DE5A  16   8   STA $1C           ; Set upward vertical speed to $0300.
82:DE5C  16   8   SEP #$20
82:DE5E   8   8   JMP $DE8C         ; Return without decrementing the new timer.
```

### 82:DE61

Nonlaunch path through the one-shot flags.

```asm
; Source    M   X   Instruction       Interpretation
82:DE61   8   8   STZ $0D           ; Only the +$0D branch consumes the prior skip flag.
82:DE63   8   8   LDA #$01
82:DE65   8   8   STA $1F           ; All paths reaching this point set +$1F.
82:DE67   8   8   DEC $35           ; Decrement the existing countdown.
82:DE69   8   8   LDA $35
82:DE6B   8   8   BNE $82:DE86      ; Nonzero branches to the animation tail.
```

### 82:DC78

Establish the boss status that forces child cleanup.

```asm
; Source    M   X   Instruction       Interpretation
82:DC78   8   8   JSL $849B43       ; Check the interaction result after the selected battle substate runs.
82:DC7C   8   8   BEQ $82:DCCC      ; Zero result bypasses the defeat checks.
82:DC7E   8   8   LDA $27
82:DC80   8   8   AND #$7F
82:DC82   8   8   BNE $82:DCB7      ; Remaining boss health in the low seven bits avoids the defeat path.
82:DC84   8   8   LDA $0BCF
82:DC87   8   8   AND #$7F
82:DC89   8   8   BEQ $82:DCBB      ; The corresponding player field must still be nonzero for this branch.
82:DC8B   8   8   LDA #$13
82:DC8D   8   8   JSL $8088A2       ; Call the shared event routine.
82:DC91   8   8   LDA #$06
82:DC93   8   8   STA $01           ; Set boss primary state $06, the exact value recognized by each child.
82:DC95   8   8   STZ $02           ; Clear the prior battle substate.
82:DC97   8   8   STZ $03           ; Clear its saved continuation.
```

### 82:DBAB

Establish the inherited sequence selector and saved flags.

```asm
; Source    M   X   Instruction       Interpretation
82:DBAB   8   8   JSL $82827D       ; The common setup reads the type-dependent selector. Bosspider has type $63.
82:DBAF   8   8   STZ $28           ; Clear the boss interaction lookup selector.
82:DBB1   8   8   LDA $11
82:DBB3   8   8   AND #$0E
82:DBB5   8   8   STA $34           ; Save the low flag bits selected by $0E for the later OR into each child.
```

### 82:827D

Resolve the type-dependent sequence set.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Initialize primary state $02 in this shared setup.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Initialize the interaction selector.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Convert the one-based type to a zero-based entry.
82:8288   8   8   ASL A             ; Double the entry for a two-byte stride.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; With DBR $86, boss type $63 reads $86:A5E4 + $C4 = $86:A6A8, which contains $9F.
82:828D   8   8   STA $16           ; Boss +$16 is later copied unchanged into the child at $82:DEE1.
```

### 84:8F07

Resolve the sequence referenced by the child's inherited selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the requested sequence. Only the low byte is used later.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C         ; Retain the low selector byte from +$16.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Compute three times the selector for a 24-bit pointer table.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Set $9F selects the word at $AF:A1DD.
84:8F20  16  16   STA $14           ; Save its low word as the temporary record base.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; The next byte supplies the bank. Here the complete pointer is $AF:E52D.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Set DBR for the offset lookup.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; The requested sequence indexes a little-endian relative word by twice its number.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Sequence 3 reads $0039 from $AF:E533.
84:8F36  16  16   ADC $14           ; Add the base to obtain $AF:E566 for landing. ASL at $84:8F32 shifts the masked sequence number and therefore leaves carry clear.
```

### 84:8EEA

Advance a sequence only after its current duration expires.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the current record timer before advancing.
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero timer returns without changing the marker.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use data bank $AF for the active record stream.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Step over one three-byte record.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; For an unmarked record, load the next record directly.
84:8F01  16   8   STA $14           ; A marked record uses the following relative word.
84:8F03  16   8   ADC ($14)
84:8F05  16   8   BRA $84:8F38      ; Both paths reach the common record reader.
```

### 84:8F38

Load the current duration and state marker.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Selection reaches this instruction with X16 and ordinary advancement with X8. The word store is independent of X, and SEP immediately forces both widths to 8 bits.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Copy byte 0 to the countdown. The five unmarked landing records last 16, 2, 2, 10 and 2 advances. The next record sets bit 7 of byte 1.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Copy record byte 1 to +$0F. Landing tests its sign before calling the advance routine.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Copy record byte 2 into +$17.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set the high bit at +$17.
84:8F4F   8   8   PLB               ; Restore the caller's data bank.
84:8F50   8   8   PLP               ; Restore status, including the original widths.
```

### 84:8F51

Return to the caller after restoring its mode.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; These child call sites use M8 and X8.
```

### 82:806E

Wider cleanup bounds in integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract the camera X word.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Unsigned (X - camera X + 64) at least 384 exits with carry set.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera Y only for an in-range X.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Unsigned (Y - camera Y + 64) at least 352 also sets carry.
82:808C  16   8   SEP #$20          ; Narrow A while preserving carry for the child branch.
82:808E   8   8   RTL
```

### 82:8254

Return after the nonnegative walking update.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Return with the flags restored by the preceding PLP.
```

### 82:8255

Propagate a negative horizontal speed into the high position byte.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add $FF with the carry from the low word. The resulting high byte decreases only on a borrow.
82:8259   8   8   STA $06           ; Store high X after a negative walking step.
82:825B   8   8   PLP               ; Restore the original status.
```

### 82:825C

Return after the negative walking update.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Return to the direction test before the wall probe.
```

### 82:8274

Return after positive upward movement.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; Return to the climbing sequence update.
```

## Sources

- `XSharp.Tests/BosspiderParity.md`
- `XSharp.Tests/BosspiderRomTests.cs`
- `XSharp.Bosses.X1/Bosspider/Bosspider.cs`
- `XSharp.Bosses.X1/Bosspider/Petitpider.cs`
- `tools/parity/test_x1_bosspider.py`
- `docs/parity/native-code/x1/x1-shared-82dfc0.md`
- `docs/parity/native-code/x1/x1-service-82e0ef.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`

## Open questions

- The test uses the stage $09 event and foreground, DBR $86, RNG seed $1234 and a camera fixed at (5632, 256). The first scheduled visit is t0. A controlled player Y=296 for t253 alone triggers the launch. Clock $0B9C advances once per call. No inference about video frame duration, natural room occupancy or controller timing follows.
- The normal $1428 scan runs before the owner. With zero through four free child slots the launched records form prefixes of 3, 2, 1, 0. Only the first failed allocation is attempted. The first two land on t317 and walk on t350. The next pair lands on t322 and walks on t355. All four use Y=440 on this floor. Compare the observed 33-visit delay with the managed landing animation.
- Absolute table reads use the expected $86 data bank, consistent with startup and the revision-pinned local tests. Dynamic bank restoration across every call path was not traced.
- The post-state effect entry can inherit 16-bit X from the owner branch or 8-bit X from interaction handling. Its two decoded instructions are width independent. The sequence reader similarly accepts different X widths before SEP.
- Against a real pellet the owner enters defeat at t381. The combined restricted scan starts earlier than the owner, so even the selector release on t422 still leaves these children stationary. At t423 a saturated small pool allows all four to move once and retire. Their X values change from 5753, 5832, 5740, 5785 to 5752, 5831, 5743, 5782. Bosspider.OnDying calls Kill on its children immediately. Check the managed visibility and exact cleanup order across this interval.
- The controlled split between the two types of descendant matters. On t422 the regular owner has already cleared $1F17 by the time the $3C bridges run. The $2B pass must wait for another sweep. A separate run stops before the first unmodeled cartridge access when effects have space. Further behavior of that path requires a separate device trace.
