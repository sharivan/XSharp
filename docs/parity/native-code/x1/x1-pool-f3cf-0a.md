# X1 — READY reservation, hold and release at the end of the short-slot pool

X1 USA 1.0. None of 62 type 1 placements uses $0A, yet $80:9A43 assigns the last short slot directly. The stage-opening review identifies this object as READY. The enclosing controller waits for this exact slot to clear. With $1F7F zero and a clean record, initialization snapshots camera center and then skips sequence and list updates for 32 visits. A set status bit 7 on entry to the later status test frees the slot. XSharp and HunterBaseStudio should distinguish this runtime claim from the native stage event stream.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 $0A | +$00 | 1 | Live flags. Zero skips both passes. A negative byte also qualifies for the restricted update. | `80:D363`, `80:D388` |
| Type 1 $0A | +$0A | 1 | Local selector $0A times two indexes the word dispatch. Keep this table separate from the type 3 actor directory. | `80:D36B`, `80:D392`, `80:9A43` |
| Type 1 $0A | +$0E | 1 | Bit 7 is cleared before an ordinary update. A positive live flag in the restricted pass can request the camera check through this bit. | `80:D369`, `80:D390`, `80:D39B`, `82:80D6`, `82:80DD` |
| WRAM mirror | $1F17 | 1 | Selects restricted scanning when nonzero on this path. | `80:D293` |
| Type 1 $0A | +$01 | 1 | Zero initializes. Any nonzero value selects the hold or status path. Common cleanup resets this byte. | `81:F081`, `81:F085`, `82:839A` |
| Type 1 $0A | +$05 | 2 | Integer X sampled once as camera X plus $80. | `81:F095`, `82:80B7` |
| Type 1 $0A | +$08 | 2 | Integer Y sampled once as camera Y plus $70. | `81:F09E`, `82:80C6` |
| Type 1 $0A | +$0C | 1 | Hold countdown, initially $20. Zero at the start of a visit admits the next step. | `81:F0A4`, `81:F0B0`, `81:F0B4` |
| Type 1 $0A | +$0F | 1 | Sequence status. A set bit 7 releases the object on the next post-hold visit. | `84:8F44`, `81:F0B7`, `82:839E` |
| Type 1 $0A | +$11 | 1 | Attributes set once to $32. | `81:F08B` |
| Type 1 $0A | +$12 | 1 | List selection byte consumed by the camera routine. This handler leaves it untouched. | `82:80E1` |
| Type 1 $0A | +$13 | 1 | Sequence tick countdown frozen while the separate hold is nonzero. | `84:8F3E`, `84:8EEE` |
| Type 1 $0A | +$14 | 2 | In-bank cursor. Initially a directory base plus a relative word, then a three-byte stride on the ordinary tick. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8` |
| Type 1 $0A | +$16 | 1 | Directory index $19. Three-byte entries give an offset of $4B from $AF:A000. | `81:F0A8`, `84:8F0E` |
| Type 1 $0A | +$17 | 1 | Third control byte with bit 7 set by the sequence loader. | `84:8F49`, `84:8F4D` |
| Type 1 $0A | +$18 | 1 | Cleared on first dispatch. Consumer beyond this routine unconfirmed. | `81:F087` |
| WRAM mirror | $1E4D | 2 | Camera X sampled during setup, then read afresh by the list test. | `81:F08F`, `82:80B9` |
| WRAM mirror | $1E50 | 2 | Camera Y used by the same two paths. | `81:F097`, `82:80C8` |
| WRAM mirror | $1CE8 | 1 | Slot 30 live byte. Incremented directly, conditionally canceled, then polled after the normal scanner. | `80:9A3E`, `80:9A4B`, `80:9A5B` |
| WRAM mirror | $1CF2 | 1 | Short slot 30 selector written unconditionally even when creation is canceled. | `80:9A43` |
| WRAM mirror | $1F7F | 1 | Any nonzero value cancels the fixed slot. Meaning outside this path unconfirmed. | `80:9A46` |
| WRAM mirror | $1F26 | 1 | Incremented when the caller sees the fixed slot free. | `80:9A66` |
| Caller direct page | +$D4 | 1 | One-time setup flag for this phase, cleared when the live byte drops. | `80:9A30`, `80:9A34`, `80:9A64` |
| Caller direct page | +$D3 | 1 | Even state byte. The camera path writes 2 and the fixed-slot waiter writes 4. | `80:9976`, `80:9A03`, `80:9A62` |
| Caller direct page | +$D7 | 2 | Camera Y target. The state transition restores the saved value after the step passes it. | `80:99E2`, `80:99ED` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3E3` | `89 F4` | `80` | `80:F489` | `80:D36F` | Normal pass. Read the little-endian bridge word for type 1 $0A. |
| `80:F3E3` | `89 F4` | `80` | `80:F489` | `80:D396` | Restricted pass. Read the same bridge word for this selector. |
| `80:F48A` | `81 F0 81` | encoded | `81:F081` | `80:F489` | Long call to the object routine. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted scan of the short slots. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal scan of the short slots. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Recheck the camera without running the handler. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | List zero dispatch word. |
| `81:F0AD` | `07 8F 84` | encoded | `84:8F07` | `81:F0AC` | Select the initial sequence. |
| `81:F0BC` | `98 83 82` | encoded | `82:8398` | `81:F0BB` | Release on the previously stored end bit. |
| `81:F0C0` | `EA 8E 84` | encoded | `84:8EEA` | `81:F0BF` | Advance one eligible visit. |
| `81:F0C4` | `B4 80 82` | encoded | `82:80B4` | `81:F0C3` | Tail-call camera-list processing. |
| `80:9A3C` | `85 D5` | `80` | `80:D585` | `80:9A3B` | Process lists before the initial claim. |
| `80:9A4F` | `BD 89` | `80` | `80:89BD` | `80:9A4E` | Common first-pass exit. |
| `80:9A54` | `5B D3` | `80` | `80:D35B` | `80:9A53` | Dedicated caller uses the normal scanner directly. |
| `80:9A59` | `85 D5` | `80` | `80:D585` | `80:9A58` | Process lists after the polling scan. |
| `81:DC73` | `58 83 82` | encoded | `82:8358` | `81:DC72` | Separate allocator used by this immediate selector match. |
| `82:B707` | `B9 82 82` | encoded | `82:82B9` | `82:B706` | Type 0 search. An unchecked failed allocation would address the first short slot. |
| `80:997B` | `89 99` | `80` | `80:9989` | `80:9978` | State 0 adjusts the camera before READY. |
| `80:997D` | `30 9A` | `80` | `80:9A30` | `80:9978` | State 2 reserves and polls the READY slot. |
| `80:997F` | `6A 9A` | `80` | `80:9A6A` | `80:9978` | State 4 follows release. |
| `80:99FD` | `89 E6 80` | encoded | `80:E689` | `80:99FC` | Call with the player direct page. The same bank still uses a three-byte JSL operand. |
| `AF:A04B` | `74 AF AF` | encoded | `AF:AF74` | `84:8F1C` | Index $19 times three. LDA reads the low word and $84:8F24 supplies the bank separately. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Scan the normal short-object pool in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Set the direct page to this slot. SEP #$30 makes both accumulator and index registers eight bits.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Zero skips dispatch. A newly populated later slot can be seen during this pass.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 in +$0E before the update.
80:D36B   8   8   LDA $0A           ; Read the local selector and double it in eight bits.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; JSR through words in program bank $80. Selector $0A uses $80:F3E3.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by $20 in [$1928,$1D08), 31 records.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Scan the same pool in the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Set D to the record and restore both short widths.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip free slots.
80:D38C   8   8   BPL $80:D39B      ; Positive live flags bypass object code. Only bit 7 set in +$00 admits this dispatch.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Same program-bank table as the normal pass.
80:D399   8   8   BRA $80:D3A3      ; Rejoin the common stride after a dispatched return.
```

### 80:D39B

Check the non-dispatched record and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E           ; Test +$0E on the positive-flag path.
80:D39D   8   8   BPL $80:D3A3
80:D39F   8   8   JSL $8280B4       ; If bit 7 is set run the common camera helper without executing the object handler.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Repeat below $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F489

Bridge the bank $80 subroutine to the long entry.

```asm
; Source    M   X   Instruction       Interpretation
80:F489   8   8   JSL $81F081       ; The three operand bytes supply the entire target. RTL returns here for RTS to either scanner.
80:F48D   8   8   RTS
```

### 80:D293

Choose the pass from the short-object control byte.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero takes the normal call. Otherwise the restricted pass handles the same records.
80:D298   8   8   JSR $D380
80:D29B   8   8   BRA $80:D2A0      ; Skip the normal call after the restricted pass.
```

### 80:D29D

Run the normal scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; The shared event update selected the unrestricted scanner.
```

### 84:8F07

Resolve a sequence through a long directory and relative words.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the caller selection in absolute scratch. The subsequent mask keeps the low byte.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C         ; Use the low byte of +$16 to form index i. ASL and ADC compute 3*i.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; For index $19 the long pointer at $AF:A04B resolves to $AF:AF74. Only the control path is reviewed here.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; The third byte supplies the temporary data bank.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; The first relative word at $AF:AF74 is 2. Adding this to the base yields a cursor of $AF76.
84:8F36  16  16   ADC $14           ; Add the directory base. The masked ASL left carry clear.
84:8F38  16  16   STA $14           ; Save the cursor. The advance path arrives here with X8, selection with X16. STA is independent of index size and the next SEP normalizes both.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Install the remaining ticks.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Install status including the end bit.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Store the third byte then set its high bit.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore the caller data bank and status.
84:8F50   8   8   PLP
```

### 84:8F51

Return after restoring the caller widths.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; RTL serves both the initial selection and the advance paths.
```

### 84:8EEA

Advance one tick when the caller allows it.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero count restores DBR and P without replacing the record.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use bank $AF for this path.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Nonnegative status chooses the next record directly.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; The alternate path adds an indirect displacement before joining $84:8F38.
84:8F05  16   8   BRA $84:8F38
```

### 82:8398

Release only selected words of the short slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear +$00 and +$01 together.
82:839C  16   8   STZ $02           ; Clear +$02 and +$03.
82:839E  16   8   STZ $0E           ; Clear +$0E and +$0F. The rest of the record can survive reuse.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:80B4

Check the stored position against the current camera.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject an unsigned (X - cameraX + 32) of 320 or more.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept when unsigned (Y - cameraY + 16) is below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside the rectangle clear only +$0E. This does not release the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Mark the slot eligible and select a list.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before the capacity check.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use +$12 as a byte offset. Negative values are forced to $0A.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; The destination words are in program bank $82.
```

### 82:810B

Inspect list zero when the stored offset is zero.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Reject a count of 32 or more. The eligibility byte was already set.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Store the direct-page slot address at $0960 plus twice the previous count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Advance the byte count.
82:811F   8   8   RTL
```

### 81:F081

Initialize the short object on its first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:F081   8   8   LDA $01
81:F083   8   8   BNE $81:F0B0      ; Any nonzero +$01 bypasses initialization.
81:F085   8   8   INC $01           ; Increment zero to one. There are no additional lifecycle offsets in this handler.
81:F087   8   8   STZ $18           ; Clear +$18.
81:F089   8   8   LDA #$32
81:F08B   8   8   STA $11           ; Write attributes $32.
81:F08D   8   8   REP #$21          ; REP #$21 widens A and clears carry for the first addition.
81:F08F  16   8   LDA $1E4D
81:F092  16   8   ADC #$0080
81:F095  16   8   STA $05           ; Snapshot camera X plus 128 in the integer X word.
81:F097  16   8   LDA $1E50
81:F09A  16   8   CLC
81:F09B  16   8   ADC #$0070
81:F09E  16   8   STA $08           ; Snapshot camera Y plus 112. Neither word is tracked again in this handler.
81:F0A0  16   8   SEP #$20
81:F0A2   8   8   LDA #$20
81:F0A4   8   8   STA $0C           ; Install a 32-visit hold.
81:F0A6   8   8   LDA #$19
81:F0A8   8   8   STA $16           ; Select directory index $19.
81:F0AA   8   8   LDA #$00
81:F0AC   8   8   JML $848F07       ; Tail-call sequence 0. The first visit does not decrement the hold or call the camera-list routine.
```

### 81:F0B0

Hold without ticking either the sequence or the camera list.

```asm
; Source    M   X   Instruction       Interpretation
81:F0B0   8   8   LDA $0C
81:F0B2   8   8   BEQ $81:F0B7      ; Only zero on entry proceeds to the status check.
81:F0B4   8   8   DEC $0C           ; Every nonzero entry decrements and immediately returns, including 1 to 0.
81:F0B6   8   8   RTL
```

### 81:F0B7

Read the stored end bit before advancing.

```asm
; Source    M   X   Instruction       Interpretation
81:F0B7   8   8   LDA $0F
81:F0B9   8   8   BPL $81:F0BF      ; Nonnegative status proceeds to the tick. This test first runs on visit 34 counting initialization as visit 1.
81:F0BB   8   8   JML $828398       ; Negative status releases the slot immediately without a final camera call.
```

### 81:F0BF

Advance before checking visibility.

```asm
; Source    M   X   Instruction       Interpretation
81:F0BF   8   8   JSL $848EEA       ; A newly installed negative status is only observed by this handler next visit.
81:F0C3   8   8   JML $8280B4       ; Run the camera and list test even on a tick that just installed negative status.
```

### 80:9A30

Reserve the final short slot directly on the first pass.

```asm
; Source    M   X   Instruction       Interpretation
80:9A30   8   8   LDX $D4
80:9A32   8   8   BNE $80:9A51      ; A nonzero local phase jumps to the dedicated scanner path at $80:9A51.
80:9A34   8   8   INC $D4           ; Increment the phase before attempting to arm the object.
80:9A36   8   8   LDA #$04
80:9A38   8   8   STA $1F12
80:9A3B   8   8   JSR $D585         ; Run the common list processing pass before setting the live byte.
80:9A3E   8   8   INC $1CE8         ; Increment $1CE8 directly. It equals $1928 + 30*$20. No search, free-slot test or failure branch occurs here.
80:9A41   8   8   LDA #$0A
80:9A43   8   8   STA $1CF2         ; Store selector $0A at $1CE8 + $0A.
80:9A46   8   8   LDA $1F7F
80:9A49   8   8   BEQ $80:9A4E      ; Zero keeps the live flag.
80:9A4B   8   8   STZ $1CE8         ; Nonzero $1F7F immediately clears the live byte but leaves the selector.
80:9A4E   8   8   JMP $89BD         ; Both branches leave by the same local jump.
```

### 80:9A51

Poll the object through the ordinary scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:9A51   8   8   PHP               ; Preserve P and the outer direct page.
80:9A52   8   8   PHD
80:9A53   8   8   JSR $D35B         ; Always scan all short objects on this path, bypassing the usual $1F17 choice.
80:9A56   8   8   PLD
80:9A57   8   8   PLP               ; Restore P after PLD restores the outer page.
```

### 80:9A58

Advance the outer controller only once the fixed slot is free.

```asm
; Source    M   X   Instruction       Interpretation
80:9A58   8   8   JSR $D585         ; Process lists after the scan.
80:9A5B   8   8   LDA $1CE8
80:9A5E   8   8   BNE $80:9A69      ; Still live returns to poll again later.
80:9A60   8   8   LDA #$04
80:9A62   8   8   STA $D3           ; Set the outer state to 4.
80:9A64   8   8   STZ $D4           ; Reset the phase byte.
80:9A66   8   8   INC $1F26         ; Increment $1F26. The release or skipped creation can be detected on the very same scan.
80:9A69   8   8   RTS
```

### 81:DC6E

Disambiguate another immediate $0A assignment.

```asm
; Source    M   X   Instruction       Interpretation
81:DC6E   8   8   DEC $36
81:DC70   8   8   BNE $81:DCBF      ; A nonzero remaining count skips the attempt.
81:DC72   8   8   JSL $828358       ; This call uses a different pool. The allocator starts with REP #$30 and returns X16.
```

### 81:DC76

Exclude the $81:DC7B selector match.

```asm
; Source    M   X   Instruction       Interpretation
81:DC76   8  16   BNE $81:DCBB      ; Failure skips the claim.
81:DC78   8  16   INC $0000,X
81:DC7B   8  16   LDA #$0A
81:DC7D   8  16   STA $000A,X       ; The destination belongs to [$1428,$1628), outside the short slots.
```

### 82:8358

Identify the separate $40-byte pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Stride $40.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Exclusive limit $1628.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01
82:8371   8  16   RTL
```

### 82:B706

Check the other immediate indexed selector match.

```asm
; Source    M   X   Instruction       Interpretation
82:B706   8   8   JSL $8282B9       ; This returns X16 for $30-byte records.
```

### 82:B70A

Exclude the $82:B70D producer on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:B70A   8  16   INC $0000,X       ; No return-status test before writing.
82:B70D   8  16   LDA #$0A
82:B70F   8  16   STA $000A,X       ; On success this is a type 0 selector, outside the $1928 pool.
```

### 82:82B9

Identify the separate $30-byte pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30
82:82BB  16  16   LDX #$1628        ; Start at $1628.
82:82BE  16  16   LDA $0000,X
82:82C1  16  16   BEQ $82:833B
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Stride $30.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928        ; The exclusive end is $1928. The failure return leaves X at that boundary.
82:82CC  16  16   BCC $82:82BE
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01
82:82D2   8  16   RTL
```

### 80:9976

Use the outer state byte as a program-bank table offset.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3
80:9978   8   8   JMP ($997B,X)     ; No doubling here. The controller writes even offsets into +$D3.
```

### 80:99ED

Restore target camera values and prepare READY.

```asm
; Source    M   X   Instruction       Interpretation
80:99ED  16   8   LDA $D7
80:99EF  16   8   STA $1E50         ; Write back the target camera Y.
80:99F2  16   8   STA $1E6C
80:99F5  16   8   SEP #$20
80:99F7   8   8   PHD
80:99F8   8   8   PEA $0BA8
80:99FB   8   8   PLD               ; Install the player direct page $0BA8 for a long call within the same bank.
80:99FC   8   8   JSL $80E689
80:9A00   8   8   PLD               ; Restore the caller page before changing state.
80:9A01   8   8   LDA #$02
80:9A03   8   8   STA $D3           ; Choose state 2 for the next outer dispatch.
80:9A05   8   8   STZ $D4           ; Clear the phase flag to enter the fixed-slot reservation path.
```

### 80:9A6A

Locate the successor of the READY wait.

```asm
; Source    M   X   Instruction       Interpretation
80:9A6A   8   8   INC $0B9C         ; State 4 increments the counter at $0B9C.
80:9A6D   8   8   LDA $1F7F
80:9A70   8   8   BNE $80:9A75      ; The same $1F7F switch can bypass the next local call.
80:9A72   8   8   JSR $E559
80:9A75   8   8   LDA $1F9F
```

### 80:9989

Select the continuing camera phase.

```asm
; Source    M   X   Instruction       Interpretation
80:9989   8   8   LDX $D4
80:998B   8   8   BNE $80:99D7      ; A nonzero flag skips initial load work and visits the camera step.
80:998D   8   8   INC $D4
```

### 80:99D7

Wait through equality before advancing.

```asm
; Source    M   X   Instruction       Interpretation
80:99D7   8   8   REP #$21
80:99D9  16   8   LDA $1E50
80:99DC  16   8   ADC #$0020        ; Add 32 to the current camera Y.
80:99DF  16   8   STA $1E50
80:99E2  16   8   CMP $D7
80:99E4  16   8   BEQ $80:99E8      ; Equality goes to the continuation path for another visit.
80:99E6  16   8   BPL $80:99ED      ; Only a nonzero subtraction result with sign clear takes the restoring path at $80:99ED.
80:99E8  16   8   SEP #$20
80:99EA   8   8   JMP $DC4C
```

## Sources

- `docs/parity/x1-intro/stage-opening.md`
- `docs/parity/x1-intro/highway-lifetime.md`
- `docs/parity/x1-intro/checkpoint-restart.md`
- `docs/parity/x1-capsule-particle-source.json`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `docs/parity/x1-snes9x-start/README.md`

## Open questions

- The XSharp stage-opening reference uses USA Rev 1. It supplies the READY label and an independent comparison for ordering. Its video sample numbers and timing are not runtime evidence for the USA 1.0 image examined here. Actual duration depends on task visits and sequence status.
- The two immediate indexed $0A matches use other pools. The unchecked failure at $82:B706 could write the first short slot if all type 0 records were busy. Whether that failure state is reachable is unverified. Computed writes elsewhere remain possible.
- The fixed producer does not initialize +$01 or +$12. It relies on earlier slot state. The ordinary cleanup clears +$01 but leaves +$12 unchanged.
