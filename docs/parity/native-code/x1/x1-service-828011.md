# X1 — Palette program loader, destination displacement and status restoration

X1 USA static review identifies $82:8011 as the ordinary palette loader. It borrows direct page zero, clears a two-byte displacement and writes a WRAM palette buffer. The alternate entry at $82:8000 adds a displacement based on the low seven bits of X. Both follow four-byte rows through an inherited data-bank pointer and read color words using an explicit bank $85. The capsule caller demonstrates byte and wide Y selectors. Status restoration also preserves the incoming carry, which is relevant to the second end-beam selector. Startup sets DBR $86 and the sampled program pointers match the X1 extractor profile.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Remaining word count. The loader writes the low count byte and holds the high byte at zero for a 16-bit decrement. | `82:802F`, `82:8039`, `82:8061` |
| Low WRAM | $0002 | 2 | Destination displacement in bytes. Always zero for the standard entry. The alternate entry uses twice the low seven bits of X. | `82:8006`, `82:8009`, `82:800C`, `82:8017`, `82:801A`, `82:804B` |
| Low WRAM | $0010 | 2 | Current descriptor address in DBR. A nonempty row advances the low word by 4 before the copy. | `82:8024`, `82:8029`, `82:8035`, `82:803E`, `82:8044`, `82:8053` |
| Low WRAM | $0014 | 3 | Little-endian long source pointer. The bank byte at $16 is $85, independent of the program data bank. | `82:802D`, `82:8040`, `82:8058` |
| Low WRAM | $00A1 | 1 | Set to 1 on reading a zero terminator. The consuming service is outside this review. | `82:8069` |
| Low WRAM | $0300 | 512 | Palette shadow with 256 word positions in the documented layout. The native loop itself does not check the destination range. | `82:804B`, `82:805A`, `82:805F` |
| Program table in DBR $86 | $8133 + Y | 2 | Little-endian descriptor pointer accessed by a byte offset, normally even. The loader neither scales nor bounds Y. | `82:8021`, `82:8026` |
| Program row in DBR $86 | +$00 | 1 | Unsigned number of 16-bit color words. A single zero byte ends the list. A nonzero row occupies four bytes. | `82:8035`, `82:8037`, `82:8050` |
| Program row in DBR $86 | +$01 | 2 | Source word address within bank $85, little endian. | `82:803E`, `82:8040` |
| Program row in DBR $86 | +$03 | 1 | Unsigned destination color index before displacement. The CPU reads a word and masks off its upper byte. | `82:8044`, `82:8046`, `82:8049` |
| Capsule direct page | +$35 | 1 | Interval counter in the helper called before restoration. The nonzero path returns without changing carry. | `87:CE56`, `87:CE58` |
| Low WRAM | $0BDB | 1 | Current weapon byte. The capsule caller masks a 16-bit load and uses an addition with the incoming carry. | `87:CD85`, `87:CD88`, `87:CD8B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:F540` | `11 80 82` | encoded | `82:8011` | `83:F53F` | Byte selector from the capsule opening. |
| `87:CD04` | `00 80 82` | encoded | `82:8000` | `87:CD03` | Displaced entry with X equal to $30. |
| `87:CD0D` | `11 80 82` | encoded | `82:8011` | `87:CD0C` | Ordinary entry with a wide selector and byte accumulator. |
| `81:9A51` | `00 80 82` | encoded | `82:8000` | `81:9A50` | Weapon-dependent displacement call. |
| `81:9A60` | `11 80 82` | encoded | `82:8011` | `81:9A5F` | Weapon-dependent ordinary call after explicitly clearing carry. |
| `87:CD82` | `11 80 82` | encoded | `82:8011` | `87:CD81` | First end-beam request. |
| `87:CD90` | `11 80 82` | encoded | `82:8011` | `87:CD8F` | Second end-beam request. |
| `87:CD6E` | `53 CE` | `87` | `87:CE53` | `87:CD6D` | Near call before the restoration timer test. |
| `86:8145` | `6A 83` | `86` | `86:836A` | `82:8021` | Table word for byte offset $0012, read in two byte loads through DBR $86. |
| `86:836B` | `40 D1` | `85` | `85:D140` | `82:803E` | Row 1 of program $0012. The read at $82:803E provides the low word and $82:802D supplies bank $85. Copy 32 words at nominal index $00. |
| `86:8173` | `D8 83` | `86` | `86:83D8` | `82:8021` | Table word for byte offset $0040, read in two byte loads through DBR $86. |
| `86:83D9` | `60 B8` | `85` | `85:B860` | `82:803E` | Row 1 of program $0040. The read at $82:803E provides the low word and $82:802D supplies bank $85. Copy 16 words at nominal index $80. |
| `86:8233` | `BB 85` | `86` | `86:85BB` | `82:8021` | Table word for byte offset $0100, read in two byte loads through DBR $86. |
| `86:85BC` | `00 B7` | `85` | `85:B700` | `82:803E` | Row 1 of program $0100. The read at $82:803E provides the low word and $82:802D supplies bank $85. Copy 16 words at nominal index $90. |
| `86:8293` | `B3 86` | `86` | `86:86B3` | `82:8021` | Table word for byte offset $0160, read in two byte loads through DBR $86. |
| `86:86B4` | `80 B8` | `85` | `85:B880` | `82:803E` | Row 1 of program $0160. The read at $82:803E provides the low word and $82:802D supplies bank $85. Copy 16 words at nominal index $C0. |
| `86:86B8` | `00 B7` | `85` | `85:B700` | `82:803E` | Row 2 of program $0160. The read at $82:803E provides the low word and $82:802D supplies bank $85. Copy 16 words at nominal index $90. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the initial data bank in the startup code.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load a single bank byte in the startup byte mode.
80:801D   8   8   PHA               ; Push it for the data bank register.
80:801E   8   8   PLB               ; Set DBR to $86. The palette loader inherits DBR and never writes it.
```

### 82:8000

Alternate entry with an X-supplied destination displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:8000   8   8   PHP               ; Save the caller status. The illustrated caller at $87:CD03 enters with byte registers.
82:8001   8   8   PHD               ; Save the current direct page before borrowing shared scratch.
82:8002   8   8   SEP #$20          ; Force byte memory operations.
82:8004   8   8   REP #$10          ; Make both index registers 16-bit.
82:8006   8  16   STX $0002         ; Store X as a word using an absolute operand, independent of the original direct page.
82:8009   8  16   STZ $0003         ; Discard the high byte of X.
82:800C   8  16   ASL $0002         ; Double only the low byte. The effective byte displacement is twice (X AND $7F), including for wide callers.
82:800F   8  16   BRA $82:801D      ; Join the ordinary loader after its two displacement clears.
```

### 82:8011

Normal entry with an unshifted destination.

```asm
; Source    M   X   Instruction       Interpretation
82:8011  16  16   PHP               ; Preserve status, including carry and the caller widths. Shown with the wide call from $87:CD81.
82:8012  16  16   PHD               ; Preserve the previous direct page, which may point at an actor.
82:8013  16  16   SEP #$20          ; Make A eight bits regardless of entry width.
82:8015   8  16   REP #$10          ; Retain a wide selector or widen an existing byte index before the lookup.
82:8017   8  16   STZ $0002         ; Clear the low displacement byte using absolute addressing.
82:801A   8  16   STZ $0003         ; Clear the high displacement byte. No actor slot is reset.
```

### 82:801D

Borrow direct page zero and resolve a palette program.

```asm
; Source    M   X   Instruction       Interpretation
82:801D   8  16   PEA $0000         ; Push zero as a word.
82:8020   8  16   PLD               ; Set D to zero. The saved caller D remains on the stack.
82:8021   8  16   LDA $8133,Y       ; Read the low pointer byte at DBR:$8133 plus Y. Y is already a byte offset.
82:8024   8  16   STA $10           ; Save the low program address.
82:8026   8  16   LDA $8134,Y       ; Read the adjacent high byte. With DBR $86 these are words from $86:8133.
82:8029   8  16   STA $11           ; Complete the 16-bit indirect pointer. Its data reads also use DBR.
82:802B   8  16   LDA #$85
82:802D   8  16   STA $16           ; Set the separate long source pointer bank to $85.
82:802F   8  16   STZ $01           ; Zero the high count byte once. Each successful row counts down to zero.
```

### 82:8031

Read the next row count or terminate.

```asm
; Source    M   X   Instruction       Interpretation
82:8031   8  16   SEP #$30          ; Reset A and both index registers to byte mode on every row.
82:8033   8   8   LDY #$00          ; Use offset zero into the current descriptor.
82:8035   8   8   LDA ($10),Y       ; Read a count of 16-bit color words through the program pointer.
82:8037   8   8   BEQ $82:8067      ; A zero byte is a complete terminator. No source or destination is consumed on this path.
```

### 82:8039

Resolve source and destination, then advance the descriptor pointer.

```asm
; Source    M   X   Instruction       Interpretation
82:8039   8   8   STA $00           ; Save the count with a zero high byte.
82:803B   8   8   INY               ; Advance to offset 1, the source address.
82:803C   8   8   REP #$31          ; Widen A, X and Y and clear carry.
82:803E  16  16   LDA ($10),Y       ; Read the little-endian source word at offsets 1 and 2.
82:8040  16  16   STA $14           ; Set the low word of the long pointer, retaining the constant bank at $16.
82:8042  16  16   INY
82:8043  16  16   INY
82:8044  16  16   LDA ($10),Y       ; Read a word starting at offset 3. Its upper byte belongs to the next row or terminator.
82:8046  16  16   AND #$00FF        ; Keep only the destination color index.
82:8049  16  16   ASL A             ; Convert a color index to a byte offset.
82:804A  16  16   CLC
82:804B  16  16   ADC $02           ; Add the optional byte displacement. At most $01FE plus $00FE, so carry into the next ADC is clear.
82:804D  16  16   TAX               ; Hold the destination byte offset in X.
82:804E  16  16   LDA $10
82:8050  16  16   ADC #$0004        ; Advance the current program by exactly four bytes in 16-bit binary arithmetic.
82:8053  16  16   STA $10           ; Save the next row pointer before copying.
82:8055  16  16   LDY #$0000        ; Reset Y for byte indexing of this row source.
```

### 82:8058

Copy complete words into the WRAM palette buffer.

```asm
; Source    M   X   Instruction       Interpretation
82:8058  16  16   LDA [$14],Y       ; Read a 16-bit word through the full $85:xxxx source plus byte offset Y.
82:805A  16  16   STA $0300,X       ; Write the word at $0300 plus X. This is a memory buffer write, with no hardware palette port access.
82:805D  16  16   INY               ; Advance Y twice for the next source word.
82:805E  16  16   INY
82:805F  16  16   INX               ; Advance X twice for the next destination word.
82:8060  16  16   INX
82:8061  16  16   DEC $00           ; Decrement the word-sized counter.
82:8063  16  16   BNE $82:8058      ; Repeat until the exact nonzero count has been copied.
82:8065  16  16   BRA $82:8031      ; Return to the byte-sized count check with the next descriptor already selected.
```

### 82:8067

Flag completion and restore direct page and status.

```asm
; Source    M   X   Instruction       Interpretation
82:8067   8   8   LDA #$01
82:8069   8   8   STA $A1           ; Write 1 to low RAM $00A1 even for an initially empty program.
82:806B   8   8   PLD               ; Restore the original direct page. Scratch contents in low RAM are not rolled back.
82:806C   8   8   PLP               ; Restore the incoming processor status, including carry. No A, X or Y register snapshot was taken.
```

### 82:806D

Return to the long-call site.

```asm
; Source    M   X   Instruction       Interpretation
82:806D  16  16   RTL               ; RTL is independent of M and X. Shown with the wide widths restored for $87:CD85.
```

### 83:F536

Byte-index example from the capsule opening.

```asm
; Source    M   X   Instruction       Interpretation
83:F536   8   8   LDA $1F7A         ; Read the current stage.
83:F539   8   8   CMP #$05
83:F53B   8   8   BEQ $83:F543      ; Stage 5 skips this load.
83:F53D   8   8   LDY #$12          ; Pass byte offset $12.
83:F53F   8   8   JSL $828011       ; On the other path load 32 words beginning at buffer address $0300.
```

### 87:CCFF

Compare displaced and ordinary entries in consecutive capsule calls.

```asm
; Source    M   X   Instruction       Interpretation
87:CCFF   8   8   LDX #$30          ; Use $30 color slots of displacement, encoded internally as $60 bytes.
87:CD01   8   8   LDY #$40          ; Select byte offset $40, whose descriptor specifies destination color $80.
87:CD03   8   8   JSL $828000       ; The displaced entry writes 16 words beginning at $0460, color index $B0.
87:CD07   8   8   REP #$10          ; After the restored byte-mode call widen the index registers for a selector above $FF.
87:CD09   8  16   LDY #$0100        ; Select the player program at byte offset $0100.
87:CD0C   8  16   JSL $828011       ; The ordinary entry clears the displacement, so destination color $90 starts at $0420.
87:CD10   8  16   SEP #$10          ; Restore byte indices.
```

### 81:9A48

Apply the same pair of entries with a weapon-dependent selector.

```asm
; Source    M   X   Instruction       Interpretation
81:9A48   8   8   LDX #$30          ; Apply a $30-color shift only to the first request.
81:9A4A   8   8   LDA $33
81:9A4C   8   8   CLC               ; Clear carry before adding to the byte selector.
81:9A4D   8   8   ADC #$40          ; Build the first selector modulo 256.
81:9A4F   8   8   TAY
81:9A50   8   8   JSL $828000       ; Load via the displaced entry in byte mode.
81:9A54   8   8   REP #$31          ; Force wide A and index registers and clear carry for the ordinary request.
81:9A56  16  16   LDA $33
81:9A58  16  16   AND #$00FF        ; Zero-extend the weapon byte.
81:9A5B  16  16   ADC #$0100        ; Add $0100 with a known clear carry.
81:9A5E  16  16   TAY
81:9A5F  16  16   JSL $828011       ; Call the zero-displacement entry with both widths 16.
81:9A63  16  16   SEP #$30          ; Return to byte mode.
81:9A65   8   8   RTS
```

### 87:CD6B

Trace the incoming carry at the capsule beam restoration requests.

```asm
; Source    M   X   Instruction       Interpretation
87:CD6B   8   8   LDA #$01
87:CD6D   8   8   JSR $CE53         ; The preceding helper returns flags that may matter to the later ADC.
87:CD70   8   8   DEC $33           ; Decrement the phase timer. DEC leaves carry unchanged.
87:CD72   8   8   BNE $87:CD96      ; Only timer expiration reaches the restoration sequence.
87:CD74   8   8   LDA #$08
87:CD76   8   8   STA $03           ; Set the next capsule phase.
87:CD78   8   8   LDA #$1E
87:CD7A   8   8   STA $33           ; Set its 30-update timer.
87:CD7C   8   8   REP #$30          ; REP #$30 widens registers without clearing carry.
87:CD7E  16  16   LDY #$0160        ; Select the two-row program for the beam and player.
87:CD81  16  16   JSL $828011       ; The first request writes colors beginning at $C0 and $90. Its PLP restores the incoming carry.
87:CD85  16  16   LDA $0BDB         ; Read the current weapon and the adjacent byte.
87:CD88  16  16   AND #$00FF        ; Discard the adjacent byte. AND preserves carry.
87:CD8B  16  16   ADC #$0100        ; In binary mode the exact result is $0100 plus the weapon byte plus C. This path has no explicit CLC.
87:CD8E  16  16   TAY
87:CD8F  16  16   JSL $828011       ; The second request uses that result directly as a byte offset. A clear carry and weapon zero select $0100.
87:CD93  16  16   SEP #$30          ; Restore byte-mode A, X and Y.
87:CD95   8   8   RTS
```

### 87:CE53

Identify one carry-preserving return from the preceding helper.

```asm
; Source    M   X   Instruction       Interpretation
87:CE53   8   8   STA $0000         ; Store its argument in absolute scratch, leaving carry unchanged.
87:CE56   8   8   DEC $35           ; Decrement the local interval counter, again preserving carry.
87:CE58   8   8   BNE $87:CEB2      ; A nonzero result returns immediately. The expired path continues through code outside this slice.
```

### 87:CEB2

Short return to the capsule caller.

```asm
; Source    M   X   Instruction       Interpretation
87:CEB2   8   8   RTS               ; RTS returns the carry unchanged on the interval-not-expired path.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/X1CapsulePaletteExporter.cs`
- `docs/parity/x1-capsule-acquisition.md`
- `XSharp/Engine/Players/X1CapsulePalettes.cs`
- `docs/parity/x1-charge-admission.md`

## Open questions

- The original loop has no explicit row count, selector alignment or destination bounds checks. The capsule exporter limits selectors to even offsets through $01FE, checks spans and caps its loop at 64 iterations. These are extractor safeguards, not proven native limits.
- The capsule documentation and RestorePlayerPalette describe a return to the current weapon profile. At $87:CD8B the effective selector also depends on carry. The reviewed short path preserves incoming C and does not establish whether C can actually be set at expiration. Other paths and incoming caller flags require a further trace before inferring a discrepancy.
- The selected pointers use DBR $86 as supported by startup, the local profile and the descriptor layouts. This review does not prove DBR preservation on every intervening call path. No emulator trace, palette-port upload timing or rendered output was checked.
