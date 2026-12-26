# X1 — Crusher chain links and staged release

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Family 1 ID $11 has no stage placements. The Crusher head allocates seven small effects dynamically and retains their 16-bit slot addresses. Each link initializes script 5, then submits a stationary pose while its trigger byte remains zero. Only the parent can start the transition in the path reviewed. The link then selects script 6 once and advances while its terminal bit is clear. Once the bit is set the link returns without a draw or a self-release. Its owner is responsible for freeing it.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Link at $1928 + 32*n | +$00 | 1 | Activity. New links are positive, so the restricted pass can redraw them without running AI. | `82:88DA`, `80:D38C`, `82:8923`, `82:89A3` |
| Link at $1928 + 32*n | +$01 | 1 | First visit flag for the intact script. Cleared with activity by normal owner teardown. | `81:F3F2`, `81:F3F4`, `82:89A3` |
| Link at $1928 + 32*n | +$02 | 1 | A nonzero byte requests breakup. The head increments the selected link in either direction. | `81:F408`, `82:86C0`, `82:8878`, `82:89A6` |
| Link at $1928 + 32*n | +$03 | 1 | One-time selector latch. Each parent trigger also clears the corresponding byte. | `81:F410`, `81:F412`, `82:86C3`, `82:887B` |
| Link at $1928 + 32*n | +$05 | 2 | Integer X copied at allocation. The midpoint walk only revises Y. | `82:8902` |
| Link at $1928 + 32*n | +$08 | 2 | Integer Y begins at the head endpoint before the midpoint pass. | `82:8907`, `82:8935`, `82:894D` |
| Link at $1928 + 32*n | +$0A | 1 | ID $11 indexes the $F3CF effect table. | `82:88DF`, `80:D36D`, `80:D36F` |
| Link at $1928 + 32*n | +$0E | 1 | Bit 7 authorizes redraw of positive activity in the restricted pass. | `80:D369`, `80:D39D` |
| Link at $1928 + 32*n | +$0F | 1 | A set bit 7 suppresses further advances and presentation in the breakup handler. | `81:F41C`, `81:F41E` |
| Link at $1928 + 32*n | +$11 | 1 | Composite flags derived from head facing, shared RAM and stage byte table. | `82:88EC`, `82:88F2`, `82:88F5` |
| Link at $1928 + 32*n | +$16 | 1 | Script family $20, with intact selector 5 and breakup selector 6. | `81:F3FE`, `81:F402`, `81:F416` |
| Link at $1928 + 32*n | +$18 | 1 | Shared byte loaded from $7F:821E during initialization. | `81:F3FA` |
| Crusher head | +$02 | 1 | Secondary state offset selecting the linked or detached action. Cleared on reservation failure. | `82:85DD`, `82:876E` |
| Crusher head | +$03 | 1 | Substep offset in the current action. Reset on failure. | `82:871F`, `82:874F`, `82:8770`, `82:8688` |
| Crusher head | +$0B | 1 | Countdown for reservation, two-visit trigger cadence and post-trigger delay. | `82:8740`, `82:86B8`, `82:8870`, `82:889D` |
| Crusher head | +$0C | 2 | Body slot address for the second endpoint and for coordinated reset. | `82:96E2`, `82:8766`, `82:892D` |
| Crusher head | +$10 | 1 | Even byte offset for the next trigger, moving in steps of two. | `82:86AF`, `82:86CA`, `82:8867`, `82:8882` |
| Crusher head | +$2C | 1 | Reverse-breakup phase. Changes 0 to 2 to 4. | `82:8755`, `82:8850`, `82:885B`, `82:8899` |
| Crusher head | +$31 | 14 | Seven word pointers, allocated from offset 12 down to 0. Index 6 is nearest the head, index 0 nearest the body. | `82:890C`, `82:86BE`, `82:8876`, `82:89A1` |
| Crusher head | +$3F | 1 | Low byte of the final reservation offset. Full success writes $FE. A partial attempt stores the failed offset. | `82:8913`, `82:86A5`, `82:899C`, `82:89AF` |
| Crusher body | +$34 | 2 | Forward pointer to the allocated head. | `82:96DD` |
| Low RAM | $003F | 1 | Absolute clear on a failed chain request. This instruction does not address head +$3F. | `82:8917` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3F1` | `AC F4` | `80` | `80:F4AC` | `80:D36F` | Word at $F3CF + 2*$11, also used by $80:D396. |
| `80:F4AD` | `F0 F3 81` | encoded | `81:F3F0` | `80:F4AC` | Long-call operand of the small-effect bridge. |
| `81:F403` | `07 8F 84` | encoded | `84:8F07` | `81:F402` | Intact script initialization. |
| `81:F40B` | `B4 80 82` | encoded | `82:80B4` | `81:F40A` | Intact presentation. |
| `81:F417` | `07 8F 84` | encoded | `84:8F07` | `81:F416` | Breakup script initialization. |
| `81:F420` | `EA 8E 84` | encoded | `84:8EEA` | `81:F41F` | Advance breakup. |
| `81:F424` | `B4 80 82` | encoded | `82:80B4` | `81:F423` | Breakup presentation. |
| `80:F7A5` | `21 F8` | `80` | `80:F821` | `80:D4FD` | Controller ID $09 indexes the head through a different table from the small link effect. |
| `80:F822` | `9B 85 82` | encoded | `82:859B` | `80:F821` | Head controller entry. |
| `82:85A9` | `DB 85` | `82` | `82:85DB` | `82:85A1` | Primary phase 2 reaches the head's active states. |
| `82:8762` | `D1 88` | `82` | `82:88D1` | `82:8761` | Head reservation call with word indexes. |
| `82:88D5` | `D3 82 82` | encoded | `82:82D3` | `82:88D4` | Allocate from the small effect pool. |
| `82:96D2` | `58 83 82` | encoded | `82:8358` | `82:96D1` | Reserve a head in the separate projectile pool. |
| `82:865B` | `86 86` | `82` | `82:8686` | `82:85DD` | Detached action at secondary offset 8. |
| `82:8657` | `1D 87` | `82` | `82:871D` | `82:85DD` | Linked action at secondary offset 4. |
| `82:8722` | `32 87` | `82` | `82:8732` | `82:871F` | Preparation substep. |
| `82:8724` | `49 87` | `82` | `82:8749` | `82:871F` | Count down and allocate. |
| `82:872C` | `22 88` | `82` | `82:8822` | `82:871F` | Return toward the carrier. |
| `82:8730` | `4E 88` | `82` | `82:884E` | `82:871F` | Reverse breakup. |
| `82:868B` | `91 86` | `82` | `82:8691` | `82:8688` | Set up detached sequence. |
| `82:868D` | `B2 86` | `82` | `82:86B2` | `82:8688` | Signal body end first. |
| `82:8853` | `59 88` | `82` | `82:8859` | `82:8850` | Prepare reverse breakup. |
| `82:8855` | `6A 88` | `82` | `82:886A` | `82:8850` | Signal head end first. |
| `82:8857` | `A0 88` | `82` | `82:88A0` | `82:8850` | Countdown after the last signal. |
| `82:85AB` | `A9 88` | `82` | `82:88A9` | `82:85A1` | Final head dispatch. |
| `82:88AE` | `95 89` | `82` | `82:8995` | `82:88AD` | Head-release link teardown. |
| `82:883A` | `95 89` | `82` | `82:8995` | `82:8839` | Retracted link teardown. |
| `82:883F` | `29 89` | `82` | `82:8929` | `82:883E` | Reposition links while returning. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Normal family 1 slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928, the same base as the allocator.
80:D360  16   8   TCD               ; D addresses the current effect.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip zero occupancy.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the old presentation high bit before the effect runs.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double its byte ID.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Use the program-bank word at $F3CF + 2*ID.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop before $1D08 after 31 records.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted pass over the same slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Set D to the candidate effect.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip vacant slots.
80:D38C   8   8   BPL $80:D39B      ; An ordinary positive activity byte skips AI and may only redraw.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; A negative activity byte clears the old presentation flag.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same ID table as the normal pass.
80:D399   8   8   BRA $80:D3A3      ; Continue with the next record.
```

### 80:D39B

Redraw path for positive activity during the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip submission unless the previous +$0E had bit 7 set.
80:D39F   8   8   JSL $8280B4       ; Submit the prior state without running the script.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance one slot.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Use the same exclusive end as the normal pass.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F4AC

Link effect bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4AC   8   8   JSL $81F3F0       ; Enter bank $81. The script and presentation tail jumps return here.
80:F4B0   8   8   RTS               ; Return from the table call.
```

### 81:F3F0

First visit selects the intact link.

```asm
; Source    M   X   Instruction       Interpretation
81:F3F0   8   8   LDA $01
81:F3F2   8   8   BNE $81:F406      ; Any nonzero initialization byte goes to the trigger check.
81:F3F4   8   8   INC $01           ; Mark the link initialized.
81:F3F6   8   8   LDA $7F821E
81:F3FA   8   8   STA $18           ; Load +$18 from shared byte $7F:821E.
81:F3FC   8   8   LDA #$20
81:F3FE   8   8   STA $16           ; Choose script family $20.
81:F400   8   8   LDA #$05
81:F402   8   8   JML $848F07       ; Tail-call script selector 5 without presenting the link on this visit.
```

### 81:F406

Untriggered link remains on its initial pose.

```asm
; Source    M   X   Instruction       Interpretation
81:F406   8   8   LDX $02
81:F408   8   8   BNE $81:F40E      ; Any nonzero trigger selects the breakup path.
81:F40A   8   8   JML $8280B4       ; Request presentation without advancing a script.
```

### 81:F40E

Select the breakup script once.

```asm
; Source    M   X   Instruction       Interpretation
81:F40E   8   8   LDX $03
81:F410   8   8   BNE $81:F41A      ; After initialization test the terminal bit instead.
81:F412   8   8   INC $03           ; Latch script selection.
81:F414   8   8   LDA #$06
81:F416   8   8   JML $848F07       ; Tail-call selector 6. There is no presentation call on the selection visit.
```

### 81:F41A

Check for a terminal marker before advancing.

```asm
; Source    M   X   Instruction       Interpretation
81:F41A   8   8   LDA $0F
81:F41C   8   8   BPL $81:F41F      ; A clear bit 7 permits the next update.
81:F41E   8   8   RTL               ; Return silently when terminal. No slot or parent pointer is cleared.
```

### 81:F41F

Advance and submit a nonterminal link.

```asm
; Source    M   X   Instruction       Interpretation
81:F41F   8   8   JSL $848EEA       ; Advance the current script once.
81:F423   8   8   JML $8280B4       ; Tail-call presentation even if this advance set the terminal bit.
```

### 80:D4F9

Separate controller pool containing the link owner.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double the head's ID $09.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Jump through $F793 + $12 in bank $80.
```

### 80:F821

Crusher head bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F821   8   8   JSL $82859B       ; Enter the head controller. This is separate from the small-effect link table.
80:F825   8   8   RTS
```

### 82:859B

Head dispatch around the current primary handler.

```asm
; Source    M   X   Instruction       Interpretation
82:859B   8   8   LDA #$01
82:859D   8   8   STA $28           ; Set the transient +$28 flag.
82:859F   8   8   LDX $01
82:85A1   8   8   JSR ($85A7,X)     ; Use +1 as a word-table offset.
82:85A4   8   8   STZ $28           ; Clear the transient flag on normal return.
82:85A6   8   8   RTL
```

### 82:875F

Request an entire chain and branch on the returned sign.

```asm
; Source    M   X   Instruction       Interpretation
82:875F   8   8   REP #$10          ; Widen indexes before using the address array.
82:8761   8  16   JSR $88D1         ; Reserve seven links in descending array order.
82:8764   8  16   BMI $82:8772      ; Negative means all seven were obtained. Skip the failure reset.
82:8766   8  16   LDX $0C           ; On failure read the linked body slot.
82:8768   8  16   STZ $0002,X       ; Reset body secondary state.
82:876B   8  16   STZ $0003,X       ; Reset body substep.
82:876E   8  16   STZ $02           ; Reset head secondary state.
82:8770   8  16   STZ $03           ; Reset head substep.
82:8772   8  16   SEP #$10          ; Return to byte indexes after either path.
82:8774   8   8   JSL $848EEA       ; Advance the head script. There is no midpoint call in this tail.
82:8778   8   8   RTS
```

### 82:88D1

Reserve a link using the $1928 effect pool.

```asm
; Source    M   X   Instruction       Interpretation
82:88D1   8  16   LDY #$000C        ; Start with byte offset 12, the seventh pointer.
82:88D4   8  16   JSL $8282D3       ; The allocator checks a zero word in each of 31 records, low addresses first. Z set returns the free base in word X.
```

### 82:88D8

Initialize a link at the head position and save its address.

```asm
; Source    M   X   Instruction       Interpretation
82:88D8   8  16   BNE $82:8912      ; Failure goes to rollback with Y still indicating the failed offset.
82:88DA   8  16   INC $0000,X       ; Activate a link with activity 1. The restricted pass will not run it as a negative slot.
82:88DD   8  16   LDA #$11
82:88DF   8  16   STA $000A,X       ; Assign family 1 effect ID $11.
82:88E2   8  16   PHY               ; Save the pointer-array offset while using Y for the stage.
82:88E3   8  16   LDA #$00
82:88E5   8  16   XBA
82:88E6   8  16   LDA $1F7A
82:88E9   8  16   TAY               ; Use the zero-extended stage byte as the new index.
82:88EA   8  16   LDA $11
82:88EC   8  16   AND #$40          ; Keep only the head facing bit.
82:88EE   8  16   ORA $7F831E
82:88F2   8  16   ORA $BAC2,Y       ; Combine it with $7F:831E and the byte at DB:$BAC2 + stage.
82:88F5   8  16   STA $0011,X       ; Store the composed flags in the link.
82:88F8   8  16   PLY               ; Recover the link pointer offset.
82:88F9   8  16   LDA $12
82:88FB   8  16   STA $0012,X       ; Copy the head's presentation selector.
82:88FE   8  16   REP #$20
82:8900  16  16   LDA $05
82:8902  16  16   STA $0005,X       ; Set integer X to head X.
82:8905  16  16   LDA $08
82:8907  16  16   STA $0008,X       ; All seven begin at the head's integer Y.
82:890A  16  16   SEP #$20
82:890C   8  16   STX $31,Y         ; Save the 16-bit link address at head +$31 + Y.
82:890E   8  16   DEY
82:890F   8  16   DEY
82:8910   8  16   BPL $82:88D4      ; Subtract two per success and loop through offset zero. A full chain exits with Y = $FFFE.
```

### 82:8912

Distinguish completion from partial allocation and undo only the acquired slots.

```asm
; Source    M   X   Instruction       Interpretation
82:8912   8  16   TYA               ; Copy only Y's low byte into A.
82:8913   8  16   STA $3F           ; Store $FE on success, or the even failed offset on exhaustion, at head +$3F.
82:8915   8  16   BMI $82:8928      ; The sign from TYA survives STA. A successful call goes straight to RTS.
82:8917   8  16   STZ $003F         ; Absolute STZ $003F clears low RAM, distinct from the direct-page write to head +$3F above.
82:891A   8  16   CPY #$000C
82:891D   8  16   BEQ $82:8928      ; Exit when Y reaches 12. An immediate failure thus clears no link slots.
82:891F   8  16   INY
82:8920   8  16   INY
82:8921   8  16   LDX $31,Y         ; After incrementing by two, load an address written earlier in the same call.
82:8923   8  16   STZ $0000,X       ; Clear only the activity byte. These freshly reserved slots have not initialized yet.
82:8926   8  16   BRA $82:891A      ; Return through another CPY. The final equal comparison leaves N clear for the caller.
```

### 82:8928

Return allocation status in N.

```asm
; Source    M   X   Instruction       Interpretation
82:8928   8  16   RTS               ; Neither return path needs a separate boolean load.
```

### 82:8929

Recompute link heights through a tree of word midpoints.

```asm
; Source    M   X   Instruction       Interpretation
82:8929   8   8   REP #$31          ; Widen registers and clear carry for the first addition.
82:892B  16  16   LDX $37
82:892D  16  16   LDY $0C           ; Get the body endpoint from head +$0C.
82:892F  16  16   LDA $08
82:8931  16  16   ADC $0008,Y
82:8934  16  16   LSR A
82:8935  16  16   STA $0008,X       ; Link 3 is the midpoint between head and body. Each right shift floors its own wrapped word sum.
82:8938  16  16   LDY $3B
82:893A  16  16   LDA $08
82:893C  16  16   CLC
82:893D  16  16   ADC $0008,X
82:8940  16  16   LSR A
82:8941  16  16   STA $0008,Y       ; Link 5 lies between the head and link 3.
82:8944  16  16   LDX $3D
82:8946  16  16   LDA $08
82:8948  16  16   CLC
82:8949  16  16   ADC $0008,Y
82:894C  16  16   LSR A
82:894D  16  16   STA $0008,X       ; Link 6 lies between the head and link 5.
82:8950  16  16   LDX $37
82:8952  16  16   LDY $3B
82:8954  16  16   LDA $0008,X
82:8957  16  16   CLC
82:8958  16  16   ADC $0008,Y
82:895B  16  16   LSR A
82:895C  16  16   LDX $39
82:895E  16  16   STA $0008,X       ; Link 4 lies between links 3 and 5.
82:8961  16  16   LDX $37
82:8963  16  16   LDY $0C
82:8965  16  16   LDA $0008,X
82:8968  16  16   CLC
82:8969  16  16   ADC $0008,Y
82:896C  16  16   LSR A
82:896D  16  16   LDX $33
82:896F  16  16   STA $0008,X       ; Link 1 lies between link 3 and the body.
82:8972  16  16   LDX $33           ; Use link 1 as the next endpoint. The remaining positions fill links 0 and 2.
82:8974  16  16   LDA $0008,X
82:8977  16  16   CLC
82:8978  16  16   ADC $0008,Y
82:897B  16  16   LSR A
82:897C  16  16   LDX $31
82:897E  16  16   STA $0008,X       ; Link 0 lies between link 1 and the body.
82:8981  16  16   LDX $33
82:8983  16  16   LDY $37
82:8985  16  16   LDA $0008,X
82:8988  16  16   CLC
82:8989  16  16   ADC $0008,Y
82:898C  16  16   LSR A
82:898D  16  16   LDX $35
82:898F  16  16   STA $0008,X       ; Link 2 lies between links 1 and 3.
82:8992  16  16   SEP #$30          ; Narrow the registers for return.
82:8994   8   8   RTS
```

### 82:8995

Head-owned teardown frees the retained effect slots.

```asm
; Source    M   X   Instruction       Interpretation
82:8995   8   8   REP #$30          ; Force word A and indexes. A direct jump can also arrive already widened.
82:8997  16  16   LDA $3F
82:8999  16  16   AND #$00FF
82:899C  16  16   BEQ $82:89AD      ; Skip pointer traversal only if the low byte of +$3F is zero.
82:899E  16  16   LDY #$000C        ; Start at pointer offset 12.
82:89A1  16  16   LDX $31,Y         ; Read one 16-bit link base.
82:89A3  16  16   STZ $0000,X       ; Clear activity and initialization together.
82:89A6  16  16   STZ $0002,X       ; Clear the trigger and script-selection latch.
82:89A9  16  16   DEY
82:89AA  16  16   DEY
82:89AB  16  16   BPL $82:89A1      ; Repeat at successively smaller offsets until underflow.
82:89AD  16  16   SEP #$30
82:89AF   8   8   STZ $3F           ; Clear the head's own +$3F as a byte.
82:89B1   8   8   RTS
```

### 82:86B2

Ascending breakup sequence, from the body end toward the head.

```asm
; Source    M   X   Instruction       Interpretation
82:86B2   8   8   DEC $0B
82:86B4   8   8   BNE $82:86D4      ; Only a timer decrement reaching zero chooses another link.
82:86B6   8   8   LDA #$02
82:86B8   8   8   STA $0B           ; Reload two visits.
82:86BA   8   8   LDY $10
82:86BC   8   8   REP #$10
82:86BE   8  16   LDX $31,Y         ; Load one link pointer after widening indexes.
82:86C0   8  16   INC $0002,X       ; Increment its trigger byte.
82:86C3   8  16   STZ $0003,X       ; Clear its one-time script latch.
82:86C6   8  16   SEP #$10
82:86C8   8   8   INY
82:86C9   8   8   INY
82:86CA   8   8   STY $10           ; Save the next offset after advancing two.
82:86CC   8   8   CPY #$0E
82:86CE   8   8   BNE $82:86D4      ; Continue through offset 12.
82:86D0   8   8   LDA #$04
82:86D2   8   8   STA $03           ; After seven triggers select head substep 4.
82:86D4   8   8   RTS
```

### 82:886A

Descending breakup sequence, from the head end toward the body.

```asm
; Source    M   X   Instruction       Interpretation
82:886A   8   8   DEC $0B
82:886C   8   8   BNE $82:889F      ; Wait for the two-visit countdown.
82:886E   8   8   LDA #$02
82:8870   8   8   STA $0B           ; Reload the timer.
82:8872   8   8   LDY $10
82:8874   8   8   REP #$10
82:8876   8  16   LDX $31,Y         ; Fetch the link pointed to by the descending offset.
82:8878   8  16   INC $0002,X       ; Signal that link.
82:887B   8  16   STZ $0003,X       ; Clear its breakup initialization latch.
82:887E   8  16   SEP #$10
82:8880   8   8   DEY
82:8881   8   8   DEY
82:8882   8   8   STY $10           ; Store the next byte offset after subtracting two.
82:8884   8   8   BPL $82:889F      ; Return until the offset underflows to $FE.
82:8886   8   8   LDA $2A
82:8888   8   8   CMP #$7F
82:888A   8   8   BEQ $82:8897      ; Marker $7F skips the body notification.
82:888C   8   8   REP #$10
82:888E   8  16   LDX $0C
82:8890   8  16   LDA #$06
82:8892   8  16   STA $0002,X       ; Otherwise write state 6 to the linked body.
82:8895   8  16   SEP #$10
82:8897   8   8   LDA #$04
82:8899   8   8   STA $2C           ; Select cleanup phase 4.
82:889B   8   8   LDA #$1E
82:889D   8   8   STA $0B           ; Set a 30-visit post-trigger delay.
82:889F   8   8   RTS
```

### 82:96CD

The Crusher carrier requests a head slot.

```asm
; Source    M   X   Instruction       Interpretation
82:96CD   8   8   LDA #$40
82:96CF   8   8   STA $1E           ; Set the body's acceleration byte.
82:96D1   8   8   JSL $828358       ; Reserve from the projectile pool. The following code has no local failure branch.
```

### 82:96D5

Establish the body-head ownership pair.

```asm
; Source    M   X   Instruction       Interpretation
82:96D5   8  16   INC $0000,X       ; Activate the returned record.
82:96D8   8  16   LDA #$09
82:96DA   8  16   STA $000A,X       ; Assign controller $09.
82:96DD   8  16   STX $34           ; Store the word pointer to the head in body +$34.
82:96DF   8  16   REP #$21
82:96E1  16  16   TDC
82:96E2  16  16   STA $000C,X       ; Copy body D to head +$0C as a back-reference.
82:96E5  16  16   LDA $05
82:96E7  16  16   STA $0005,X       ; Copy integer X.
82:96EA  16  16   LDA $08
82:96EC  16  16   STA $0008,X       ; Copy integer Y.
82:96EF  16  16   LDA $12
82:96F1  16  16   ADC #$0002
82:96F4  16  16   STA $0012,X       ; Write the adjusted presentation word to the head.
82:96F7  16  16   SEP #$10          ; Narrow indexes again.
```

### 82:85DB

Active head state dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
82:85DB   8   8   LDX $02
82:85DD   8   8   JSR ($8653,X)     ; Offsets 4 and 8 select the linked action and detached sequence.
```

### 82:871D

Linked action substeps.

```asm
; Source    M   X   Instruction       Interpretation
82:871D   8   8   LDX $03
82:871F   8   8   JMP ($8722,X)     ; Byte offset 2 enters the allocation countdown. Offset $0E handles reverse breakup.
```

### 82:8732

Prepare for release of the head.

```asm
; Source    M   X   Instruction       Interpretation
82:8732   8   8   LDA #$02
82:8734   8   8   STA $03           ; Select substep 2.
82:8736   8   8   STZ $1A           ; Begin clearing the two velocity words.
82:8738   8   8   STZ $1B
82:873A   8   8   STZ $1C
82:873C   8   8   STZ $1D
82:873E   8   8   LDA #$1E
82:8740   8   8   STA $0B           ; Set the 30-visit delay.
82:8742   8   8   LDA #$04
82:8744   8   8   JSL $848F07       ; Choose head script 4.
82:8748   8   8   RTS
```

### 82:8749

Count down before reservation.

```asm
; Source    M   X   Instruction       Interpretation
82:8749   8   8   DEC $0B
82:874B   8   8   BNE $82:8774      ; While nonzero advance the script without allocating.
82:874D   8   8   LDA #$04
82:874F   8   8   STA $03           ; Select moving substep 4 before trying the pool.
82:8751   8   8   LDA #$18
82:8753   8   8   STA $2F           ; Set a 24-count motion timer.
82:8755   8   8   STZ $2C           ; Clear the cleanup phase.
82:8757   8   8   STZ $10           ; Clear the local counter.
82:8759   8   8   LDA #$04
82:875B   8   8   JSL $848F07       ; Restart head script 4.
```

### 82:8822

Returning head can release all links together.

```asm
; Source    M   X   Instruction       Interpretation
82:8822   8   8   JSL $82825D       ; Step the returning head.
82:8826   8   8   REP #$30
82:8828  16  16   LDX $0C
82:882A  16  16   LDA $08
82:882C  16  16   CMP $0008,X       ; Compare head Y with the body's integer Y as unsigned words.
82:882F  16  16   BCS $82:883C      ; Keep positioning links while head Y is at least body Y.
82:8831  16  16   DEC $0037,X       ; Once above the body decrement the body's +$37 word.
82:8834  16  16   LDA #$000C
82:8837  16  16   STA $03           ; Write $000C to +$03, also clearing the next byte.
82:8839  16  16   JMP $8995         ; Jump to the shared release with word registers.
```

### 82:883C

While returning, keep the chain connected.

```asm
; Source    M   X   Instruction       Interpretation
82:883C  16  16   SEP #$30          ; Return to byte registers.
82:883E   8   8   JMP $8929         ; Tail jump to midpoint placement.
```

### 82:8686

Detached action substeps.

```asm
; Source    M   X   Instruction       Interpretation
82:8686   8   8   LDX $03
82:8688   8   8   JMP ($868B,X)     ; Offset zero initializes and 2 signals the links in ascending order.
```

### 82:8691

Prepare the ascending sequence only when the link marker is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
82:8691   8   8   STZ $1A           ; Clear the stored motion bytes.
82:8693   8   8   STZ $1B
82:8695   8   8   STZ $1C
82:8697   8   8   STZ $1D
82:8699   8   8   LDA #$04
82:869B   8   8   JSL $848F07       ; Select head script 4.
82:869F   8   8   LDA #$04
82:86A1   8   8   STA $03           ; Default directly to substep 4.
82:86A3   8   8   LDA $3F
82:86A5   8   8   BEQ $82:86B1      ; Zero marker skips all link signals.
82:86A7   8   8   LDA #$02
82:86A9   8   8   STA $03           ; Otherwise enter substep 2.
82:86AB   8   8   LDA #$02
82:86AD   8   8   STA $0B           ; Load the two-visit countdown.
82:86AF   8   8   STZ $10           ; Begin at link array offset zero.
82:86B1   8   8   RTS
```

### 82:884E

Reverse breakup uses head byte +$2C as a separate phase.

```asm
; Source    M   X   Instruction       Interpretation
82:884E   8   8   LDX $2C
82:8850   8   8   JMP ($8853,X)     ; Three even offsets dispatch setup, link signals and delayed release.
```

### 82:8859

Initialize the descending breakup.

```asm
; Source    M   X   Instruction       Interpretation
82:8859   8   8   LDA #$02
82:885B   8   8   STA $2C           ; Select reverse signaling phase 2.
82:885D   8   8   JSL $84A4AB       ; Invoke the head destruction service.
82:8861   8   8   LDA #$02
82:8863   8   8   STA $0B           ; Wait two updates between signals.
82:8865   8   8   LDA #$0C
82:8867   8   8   STA $10           ; Begin at array byte offset 12.
82:8869   8   8   RTS
```

### 82:88A0

Wait before freeing the head.

```asm
; Source    M   X   Instruction       Interpretation
82:88A0   8   8   DEC $0B
82:88A2   8   8   BNE $82:88A8      ; Delay until the remaining count is zero.
82:88A4   8   8   LDA #$04
82:88A6   8   8   STA $01           ; Select primary phase 4. The cleanup dispatch comes later.
82:88A8   8   8   RTS
```

### 82:88A9

Release the head and its chain.

```asm
; Source    M   X   Instruction       Interpretation
82:88A9   8   8   JSL $8283A3       ; Clear the transient head's header and control words. The link list remains addressable through D.
82:88AD   8   8   JMP $8995         ; Release the links through the common pointer walk.
```

## Sources

- `XSharp.Tests/CrusherSourceTests.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Crusher.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherParts.cs`

## Open questions

- CrusherParts.cs assigns the first free slot to part 6 and counts down. Its native-pool capacity check can reject the request before allocating. The ROM reserves incrementally and clears the occupied bytes on failure. The head can retain a nonzero failed offset at +$3F. Whether subsequent teardown can use that offset before the next reservation remains unproved.
- CrusherMotion.cs positions the seven links immediately after a successful request. The native allocation pass copies head Y to all links and returns after the head script update. The later midpoint path uses separately truncated word sums. No visible difference has been established. CrusherChain in CrusherParts.cs also separates script selection, active presentation and owner removal.
- The carrier proceeds directly after the head allocator at $82:96D1. Exhaustion of that separate pool, script duration, draw order relative to the first midpoint pass and engine timing have not been exercised. This is static inspection only.
