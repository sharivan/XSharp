# X1 — Factory spawner for regular actor $2A

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 2 event $1C is a timed spawner in the 16-byte event pool. All nine verified placements are in stage 04. Six at Y=523 use parameter $03 and reload 143 eligible updates, three at Y=265 use $00 and reload 240. Both absolute player separations must reach 40 pixels and fewer than four active regular $2A actors may exist for the countdown to advance. A full regular pool costs the complete interval but consumes no random draw. Success copies integer coordinates and selects a child parameter from random bit one. The camera check follows both phases, so an eligible spawn can precede retirement on the same dispatch. Variant zero initializes eight HP and variant one initializes twelve HP.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page, $1D08 + $10 times slot | +$01 | 1 | Phase byte. Offset zero initializes. Offset two waits and attempts further spawns. Cleared together with the activity byte on retirement. | `83:FEA0`, `83:FEAE`, `82:839A` |
| Type 2 direct page, $1D08 + $10 times slot | +$02 | 2 | Little-endian countdown of eligible updates. Initialization changes only its low byte. Reload occurs before checking for a vacancy. | `83:FEB2`, `83:FED1`, `83:FEDF`, `83:FEF1`, `83:FEF9`, `83:FF01`, `82:839C` |
| Type 2 direct page, $1D08 + $10 times slot | +$05 | 2 | Integer event X in pixels. Used for both player separation and camera retirement and copied to the child. | `83:FF10`, `83:FF38`, `82:8071` |
| Type 2 direct page, $1D08 + $10 times slot | +$08 | 2 | Integer event Y in pixels. Used for the second independent player separation and camera test. | `83:FF15`, `83:FF49`, `82:8080` |
| Type 2 direct page, $1D08 + $10 times slot | +$0A | 1 | Event ID $1C. Temporarily becomes $2A during the regular-pool count. Restored before the cap can skip the timer. | `80:D3BD`, `83:FEB6`, `83:FEC0`, `84:A1E2`, `83:FEC8` |
| Type 2 direct page, $1D08 + $10 times slot | +$0B | 1 | Placement parameter, copied by the source scanner at $80:DD90. Values 0, 1, 2 and all others select 240, 192, 184 and 143 respectively. | `83:FED5`, `83:FED7`, `83:FEE4`, `83:FEE9` |
| Type 2 direct page, $1D08 + $10 times slot | +$0C | 2 | Optional offset of a five-byte placement record in bank $7E, installed at $80:DDA7. A nonzero link permits retirement to reset the record state. | `82:838B`, `82:8394` |
| Regular child, $0E68 + $40 times slot | +$00 | 2 | Combined low activity and high phase bytes. Count and allocation inspect the word. Activation increments the low byte only. | `84:A1D8`, `82:8326`, `83:FF21` |
| Regular child, $0E68 + $40 times slot | +$05 | 2 | Integer X copied without copying a subpixel byte. | `83:FF12` |
| Regular child, $0E68 + $40 times slot | +$08 | 2 | Integer Y copied without copying a subpixel byte. | `83:FF17` |
| Regular child, $0E68 + $40 times slot | +$0A | 1 | Regular object ID $2A. All matching nonempty regular slots contribute regardless of their origin. | `84:A1DF`, `83:FF1E` |
| Regular child, $0E68 + $40 times slot | +$0B | 1 | Fresh variant zero or one selected by bit one of the shared draw. This is separate from the source event parameter. Zero selects eight HP and descriptor $CE16. One selects twelve HP and descriptor $CE2A. | `83:FF29`, `83:FF30`, `87:9BED`, `87:9C0B`, `87:9C3C` |
| Low WRAM | $0000 + Y | 2 | Scratch list of matched regular-slot addresses. Y counts bytes with a two-byte stride. The spawner uses only its length. | `84:A1E9`, `84:A1F5`, `84:A1F6`, `83:FECA` |
| Low WRAM | $0BAD | 2 | Player integer X in pixels. The separation uses unsigned subtraction followed by negation on borrow. | `83:FF3B` |
| Low WRAM | $0BB0 | 2 | Player integer Y in pixels, tested only when the horizontal difference is at least 40. | `83:FF4C` |
| Low WRAM | $1E4D | 2 | Camera left used by the extended retention rectangle. | `82:8073` |
| Low WRAM | $1E50 | 2 | Camera top used by the extended retention rectangle. | `82:8082` |
| Stage 04 bank $85 source event, seven bytes | +$04 | 1 | Stage 04 event stream starts here via the directory at $85:82CA. Seven-byte event headers for parameter $03 are at $8EC7, $8ECF, $8EDF, $8EE7, $8EEF and $8EFF. Parameter $00 uses $906E, $907E and $9096. The local timer reads the parameter copied from offset four. | `80:DD8D`, `80:DD90`, `83:FED5` |
| Regular child, $0E68 + $40 times slot | +$27 | 1 | Initial child health, eight or twelve by parameter. | `87:9C11`, `87:9C18` |
| Regular child, $0E68 + $40 times slot | +$20 | 2 | Contact descriptor offset selected by the variant stored at child +$0B. | `87:9C49`, `87:9C53` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5E8` | `82 F6` | `80` | `80:F682` | `80:D3C1` | Type 2 ID $1C. Offset $38 in the 35-word directory at $80:F5B0. |
| `80:F683` | `A0 FE 83` | encoded | `83:FEA0` | `80:F682` | Long target of the X1 $1C veneer. |
| `83:FEA8` | `AC FE` | `83` | `83:FEAC` | `83:FEA2` | Offset zero initializes the event. |
| `83:FEAA` | `B9 FE` | `83` | `83:FEB9` | `83:FEA2` | Offset two waits and attempts a spawn. |
| `83:FEA6` | `64 FF` | `83` | `83:FF64` | `83:FEA5` | Camera and retirement tail shared by both phases. |
| `83:FF09` | `21 83 82` | encoded | `82:8321` | `83:FF08` | Allocate from the regular pool, independent of the event pool. |
| `83:FF26` | `86 90 84` | encoded | `84:9086` | `83:FF25` | Shared byte draw only on successful allocation. |
| `83:FEBA` | `36 FF` | `83` | `83:FF36` | `83:FEB9` | Local separation blocker. |
| `83:FF65` | `6E 80 82` | encoded | `82:806E` | `83:FF64` | Extended camera rectangle test. |
| `83:FF6B` | `87 83 82` | encoded | `82:8387` | `83:FF6A` | Rearm a linked source row and clear the event slot. |
| `83:FEC3` | `D0 A1 84` | encoded | `84:A1D0` | `83:FEC2` | Count matching regular actors using the temporary ID. |
| `80:F947` | `99 FA` | `80` | `80:FA99` | `80:D55A` | Regular object $2A uses the table at $80:F8F3. |
| `80:FA9A` | `70 9B 87` | encoded | `87:9B70` | `80:FA99` | The regular child has its own bank $87 controller. |
| `87:9BDF` | `EB 9B` | `87` | `87:9BEB` | `87:9B72` | Initial phase for a vacant regular slot freshly marked active. |
| `87:9BF2` | `AA 9F` | `87` | `87:9FAA` | `87:9BF1` | Local initialization for the nonzero child parameter. |
| `87:9BF8` | `7D 82 82` | encoded | `82:827D` | `87:9BF7` | Common initialization for child parameter zero. |
| `87:9C41` | `D4 9E 87` | encoded | `87:9ED4` | `87:9C40` | Face the player during variant zero initialization. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3BD

Active type 2 record after SEP #$30 at $80:D3B7.

```asm
; Source    M   X   Instruction       Interpretation
80:D3BD   8   8   LDA $0A           ; Read the byte ID of the 16-byte event record selected as direct page.
80:D3BF   8   8   ASL A             ; Double $1C to $38 for the word directory.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Call the veneer at the program-bank word $F5B0 + $38. The alternate scan at $80:D3E2 shares this table.
```

### 80:F682

Entry from the event directory in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
80:F682   8   8   JSL $83FEA0       ; Enter the spawner in bank $83 using the current event direct page.
```

### 80:F686

Return to the event scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:F686   8   8   RTS               ; On a retained event indices are bytes. The retirement helper leaves them at 16 bits. RTS uses neither width.
```

### 83:FEA0

Two local phases followed by one unconditional camera check.

```asm
; Source    M   X   Instruction       Interpretation
83:FEA0   8   8   LDX $01           ; Load the event phase as a byte offset.
83:FEA2   8   8   JSR ($FEA8,X)     ; Call one of two bank $83 words, with no local bounds check.
83:FEA5   8   8   JMP $FF64         ; Both phase returns reach the same retirement path.
```

### 83:FEAC

Initialization consumes an update without running the proximity test.

```asm
; Source    M   X   Instruction       Interpretation
83:FEAC   8   8   LDA #$02
83:FEAE   8   8   STA $01           ; Set the next phase to two.
83:FEB0   8   8   LDA #$01
83:FEB2   8   8   STA $02           ; Write one to the low timer byte only. The following phase decrements a word.
83:FEB4   8   8   LDA #$1C
83:FEB6   8   8   STA $0A           ; Store the event ID $1C.
83:FEB8   8   8   RTS               ; Continue to the shared camera test, without attempting allocation.
```

### 83:FEB9

Gate countdown on both player separations and the active regular-actor count.

```asm
; Source    M   X   Instruction       Interpretation
83:FEB9   8   8   JSR $FF36         ; Get a byte blocker from the local distance helper.
83:FEBC   8   8   BNE $83:FF33      ; Nonzero skips the count and leaves the timer unchanged.
83:FEBE   8   8   LDA #$2A
83:FEC0   8   8   STA $0A           ; Temporarily place the child ID in the event ID byte for the generic counter.
83:FEC2   8   8   JSL $84A1D0       ; The helper returns twice the match count in byte Y.
83:FEC6   8   8   LDA #$1C
83:FEC8   8   8   STA $0A           ; Restore the event ID before any count-based exit.
83:FECA   8   8   TYA               ; Move the count in bytes into byte A.
83:FECB   8   8   CMP #$08
83:FECD   8   8   BPL $83:FF33      ; For possible Y values 0..30 the nonnegative result means Y is at least eight, thus four or more matches. Freeze the timer.
83:FECF   8   8   REP #$20          ; Switch to word A for the timer and interval selections.
83:FED1  16   8   DEC $02           ; Spend one eligible update. This operation spans offsets two and three.
83:FED3  16   8   BNE $83:FF33      ; A nonzero remainder skips allocation.
83:FED5  16   8   LDA $0B
83:FED7  16   8   AND #$00FF        ; Keep only the source parameter and mask off the adjacent link byte.
83:FEDA  16   8   BNE $83:FEE4      ; Nonzero parameters take the remaining interval branches.
83:FEDC  16   8   LDA #$00F0
83:FEDF  16   8   STA $02           ; Parameter zero reloads $00F0 or 240 eligible updates.
83:FEE1  16   8   JMP $FF06         ; Call the allocator after reloading.
```

### 83:FEE4

Select the nonzero interval by exact parameter value.

```asm
; Source    M   X   Instruction       Interpretation
83:FEE4  16   8   CMP #$0001
83:FEE7  16   8   BEQ $83:FEF6      ; Parameter one goes to the 192-update interval.
83:FEE9  16   8   CMP #$0002
83:FEEC  16   8   BEQ $83:FEFE      ; Parameter two goes to the 184-update interval.
83:FEEE  16   8   LDA #$008F
83:FEF1  16   8   STA $02           ; All other nonzero bytes, including the six $03 rows, reload $008F or 143.
83:FEF3  16   8   JMP $FF06         ; Join the allocation path.
```

### 83:FEF6

Parameter one interval.

```asm
; Source    M   X   Instruction       Interpretation
83:FEF6  16   8   LDA #$00C0
83:FEF9  16   8   STA $02           ; Reload $00C0.
83:FEFB  16   8   JMP $FF06         ; Proceed to allocation.
```

### 83:FEFE

Parameter two interval.

```asm
; Source    M   X   Instruction       Interpretation
83:FEFE  16   8   LDA #$00B8
83:FF01  16   8   STA $02           ; Reload $00B8.
83:FF03  16   8   JMP $FF06         ; Proceed to allocation.
```

### 83:FF06

Request a regular actor after committing the new interval.

```asm
; Source    M   X   Instruction       Interpretation
83:FF06  16   8   SEP #$20          ; Use byte A on entry to the allocator.
83:FF08   8   8   JSL $828321       ; Search for a free regular actor. It returns byte A and word X/Y.
```

### 83:FF0C

Populate only a successful allocation and draw one parameter byte.

```asm
; Source    M   X   Instruction       Interpretation
83:FF0C   8  16   BNE $83:FF33      ; No slot leaves the full interval in place and skips all child writes and randomness.
83:FF0E   8  16   REP #$20
83:FF10  16  16   LDA $05
83:FF12  16  16   STA $0005,X       ; Copy the event integer X word without the fractional byte.
83:FF15  16  16   LDA $08
83:FF17  16  16   STA $0008,X       ; Copy the event integer Y word.
83:FF1A  16  16   SEP #$20
83:FF1C   8  16   LDA #$2A
83:FF1E   8  16   STA $000A,X       ; Store the regular actor ID $2A.
83:FF21   8  16   INC $0000,X       ; Increment the zero activity byte to one. Phase remains zero.
83:FF24   8  16   PHX               ; Save the child address as a 16-bit index.
83:FF25   8  16   JSL $849086       ; Draw one shared random byte after activation.
83:FF29   8  16   AND #$02          ; Isolate bit one.
83:FF2B   8  16   BEQ $83:FF2F      ; Clear bit produces zero.
83:FF2D   8  16   LDA #$01          ; Map the set bit to one.
83:FF2F   8  16   PLX               ; Recover the child address.
83:FF30   8  16   STA $000B,X       ; Set the child parameter, independent of the placement interval byte.
```

### 83:FF33

Common phase return normalizes multiple incoming widths.

```asm
; Source    M   X   Instruction       Interpretation
83:FF33   8  16   SEP #$30          ; Set M and X flags. The distance and cap gates arrive as 8/8, countdown as 16/8, and allocation routes as 8/16.
83:FF35   8   8   RTS               ; Return to $83:FEA5 for the camera test.
```

### 83:FF36

Reject if either integer axis has a separation strictly below 40.

```asm
; Source    M   X   Instruction       Interpretation
83:FF36   8   8   REP #$20          ; Use 16-bit arithmetic for both absolute differences.
83:FF38  16   8   LDA $05
83:FF3A  16   8   SEC
83:FF3B  16   8   SBC $0BAD         ; Subtract player X from the event X word.
83:FF3E  16   8   BCS $83:FF44      ; Carry set means no borrow and no negation needed.
83:FF40  16   8   EOR #$FFFF
83:FF43  16   8   INC A             ; Finish the unsigned magnitude after a borrow.
83:FF44  16   8   CMP #$0028
83:FF47  16   8   BCC $83:FF5F      ; A horizontal difference below 40 blocks even when vertically distant.
83:FF49  16   8   LDA $08
83:FF4B  16   8   SEC
83:FF4C  16   8   SBC $0BB0         ; Subtract player Y from the event Y word.
83:FF4F  16   8   BCS $83:FF55      ; Keep a difference without borrow.
83:FF51  16   8   EOR #$FFFF
83:FF54  16   8   INC A             ; Otherwise negate the difference.
83:FF55  16   8   CMP #$0028
83:FF58  16   8   BCC $83:FF5F      ; A vertical difference below 40 blocks independently.
83:FF5A  16   8   SEP #$20
83:FF5C   8   8   LDA #$00          ; Return zero for both differences at least 40, including equality.
83:FF5E   8   8   RTS
```

### 83:FF5F

Distance blocker return.

```asm
; Source    M   X   Instruction       Interpretation
83:FF5F  16   8   SEP #$20          ; Restore byte A.
83:FF61   8   8   LDA #$01          ; Return one with Z clear to hold the countdown.
83:FF63   8   8   RTS
```

### 83:FF64

The post-phase test can retire a newly initialized or just-firing event.

```asm
; Source    M   X   Instruction       Interpretation
83:FF64   8   8   JSL $82806E       ; Use event coordinates and camera origin, independent of the player-distance check.
83:FF68   8   8   BCC $83:FF6E      ; Carry clear retains the event.
83:FF6A   8   8   JML $828387       ; Tail-call linked placement release and local slot clearing.
```

### 83:FF6E

Keep the active event.

```asm
; Source    M   X   Instruction       Interpretation
83:FF6E   8   8   RTL               ; Return through the bank $80 veneer.
```

### 84:A1D0

Shared regular-actor count produces a list of slot addresses and returns its byte size.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30          ; Use word indices for the pool and result list.
84:A1D2  16  16   LDY #$0000
84:A1D5  16  16   LDX #$0E68        ; Begin at the first of fifteen regular slots.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; An empty activity and phase word does not count.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare the candidate ID to the temporary $2A in the caller direct page.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Skip a different type. REP preserves the comparison zero flag.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write the matching slot address into absolute low WRAM scratch.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Save caller direct page for the self comparison.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Skip counting the caller itself. This event lives outside the regular pool.
84:A1F5  16  16   INY               ; Each accepted address advances Y twice.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Regular stride is $40.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Search through $11E8 and stop before $1228.
84:A202  16  16   SEP #$30          ; Return with byte indices. The maximum result is 30, twice fifteen.
84:A204   8   8   RTL
```

### 82:8321

The free-slot scan uses the same fifteen regular records.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Enter word mode for A and both indices.
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero first word is required, including the phase byte.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Repeat while below $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return one with Z clear if full. X remains 16 bits.
82:833A   8  16   RTL
```

### 82:833B

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and narrow A while X retains the free address.
82:833D   8  16   RTL
```

### 82:806E

Extended camera test returns carry from the first failing comparison or the final Y comparison.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera left from integer X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias by 64 with word wrap.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; An unsigned biased value at least 384 rejects X, permitting relative positions -64 through 319.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera top from integer Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; The biased Y must be below 352, permitting -64 through 287.
82:808C  16   8   SEP #$20          ; Narrow A while retaining carry.
82:808E   8   8   RTL
```

### 82:8387

Retirement clears a linked WRAM state byte and three local words.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use a word index for the optional link.
82:838B   8  16   LDX $0C
82:838D   8  16   BEQ $82:8398      ; Zero link skips the bank switch.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Set DB to $7E for the placement state.
82:8394   8  16   STZ $0000,X       ; Clear one state byte, allowing a future placement scan.
82:8397   8  16   PLB               ; Restore DB.
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear activity and phase together.
82:839C  16  16   STZ $02           ; Clear both timer bytes.
82:839E  16  16   STZ $0E           ; Clear offsets $0E and $0F. Other fields including the link are not cleared here.
82:83A0  16  16   SEP #$20          ; Return with byte A and word X/Y.
82:83A2   8  16   RTL
```

### 80:DD78

Successful source scan copies a seven-byte event into a free slot. DB=$85, direct page zero and word X/Y.

```asm
; Source    M   X   Instruction       Interpretation
80:DD78   8  16   LDY #$0001        ; Y starts at source byte one. The allocated slot is in X.
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy integer Y low byte.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Copy integer Y high byte.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Byte three becomes event ID $1C.
80:DD8D   8  16   LDA ($18),Y       ; Read the interval parameter at offset four.
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Install it at event +$0B.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Write integer X low byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Keep five bits of the high X byte, discarding column flags.
80:DD9D   8  16   STA $0006,X       ; Write integer X high byte.
80:DDA0   8  16   INC $0000,X       ; Mark the slot active without modifying its zero phase.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Install the placement state address for the later release at $82:8387.
```

### 80:D556

The child belongs to the regular directory. This path runs when its own slot is dispatched.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the regular ID with the child as direct page.
80:D558   8   8   ASL A             ; Double $2A to $54.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use the word at $80:F8F3 + $54, distinct from the event and small-effect tables.
```

### 80:FA99

Regular object $2A veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FA99   8   8   JSL $879B70       ; Run the newly allocated regular controller.
80:FA9D   8   8   RTS               ; Return to the regular scan.
```

### 87:9B70

The reserved child starts with phase zero.

```asm
; Source    M   X   Instruction       Interpretation
87:9B70   8   8   LDX $01           ; Read the current child phase.
87:9B72   8   8   JSR ($9BDF,X)     ; The first word of the state table selects initialization.
```

### 87:9BEB

Child parameter one takes a separate setup helper.

```asm
; Source    M   X   Instruction       Interpretation
87:9BEB   8   8   STZ $3B           ; Reset this child status.
87:9BED   8   8   LDA $0B
87:9BEF   8   8   BEQ $87:9BF7      ; Zero goes to the shared initializer.
87:9BF1   8   8   JSR $9FAA         ; Nonzero uses the local initializer.
87:9BF4   8   8   JMP $9BFB         ; Both paths rejoin at the ID store.
```

### 87:9BF7

The child parameter also selects the initial health.

```asm
; Source    M   X   Instruction       Interpretation
87:9BF7   8   8   JSL $82827D       ; Variant zero calls the ordinary actor initializer.
87:9BFB   8   8   LDA #$2A
87:9BFD   8   8   STA $0A           ; Write $2A to the regular actor ID.
87:9BFF   8   8   LDA $11
87:9C01   8   8   AND #$F1
87:9C03   8   8   ORA #$08
87:9C05   8   8   STA $11           ; Replace bits one through three with $08.
87:9C07   8   8   AND #$0E
87:9C09   8   8   STA $34           ; Retain the selected bits in local scratch.
87:9C0B   8   8   LDA $0B
87:9C0D   8   8   BNE $87:9C16      ; The nonzero child takes the 12 HP branch.
87:9C0F   8   8   LDA #$08
87:9C11   8   8   STA $27           ; Variant zero receives eight HP.
87:9C13   8   8   JMP $9C1A         ; Continue to common body setup.
```

### 87:9C16

Set contact parameters, local state and distinct body descriptors.

```asm
; Source    M   X   Instruction       Interpretation
87:9C16   8   8   LDA #$0C
87:9C18   8   8   STA $27           ; Variant one receives twelve HP.
87:9C1A   8   8   LDA #$01
87:9C1C   8   8   STA $28           ; Store the response index.
87:9C1E   8   8   LDA #$03
87:9C20   8   8   STA $26           ; Both variants set contact damage to three.
87:9C22   8   8   LDA #$06
87:9C24   8   8   STA $12           ; Set the local mode to six.
87:9C26   8   8   LDA #$01
87:9C28   8   8   STA $33           ; Seed the local state at one.
87:9C2A   8   8   STZ $35           ; Clear local counters and flags through the following stores.
87:9C2C   8   8   STZ $36
87:9C2E   8   8   STZ $2F
87:9C30   8   8   STZ $37
87:9C32   8   8   STZ $2C
87:9C34   8   8   STZ $39
87:9C36   8   8   STZ $38
87:9C38   8   8   LDA #$04
87:9C3A   8   8   STA $3A           ; Initialize this parameter to four.
87:9C3C   8   8   LDA $0B
87:9C3E   8   8   BNE $87:9C4E      ; Skip the facing helper for variant one.
87:9C40   8   8   JSL $879ED4       ; Variant zero faces the player before choosing its descriptor.
87:9C44   8   8   REP #$20
87:9C46  16   8   LDA #$CE16
87:9C49  16   8   STA $20           ; Install descriptor offset $CE16.
87:9C4B  16   8   JMP $9C55         ; Join with word A.
```

### 87:9C4E

Finish child initialization with the shared downward velocity and selector.

```asm
; Source    M   X   Instruction       Interpretation
87:9C4E   8   8   REP #$20
87:9C50  16   8   LDA #$CE2A
87:9C53  16   8   STA $20           ; Variant one uses descriptor offset $CE2A.
87:9C55  16   8   LDA #$FE80
87:9C58  16   8   STA $1C           ; Both paths write signed vertical speed $FE80, or -384 in 1/256 pixel units.
87:9C5A  16   8   SEP #$20
87:9C5C   8   8   LDA #$30
87:9C5E   8   8   STA $1E           ; Initialize acceleration to $30.
87:9C60   8   8   LDA #$00
87:9C62   8   8   JSL $848F07       ; Start selector zero.
87:9C66   8   8   RTS               ; Return to the regular actor controller.
```

### 87:9ED4

Variant zero chooses right when the player is at or beyond child X.

```asm
; Source    M   X   Instruction       Interpretation
87:9ED4   8   8   REP #$20
87:9ED6  16   8   LDA $0BAD
87:9ED9  16   8   SEC
87:9EDA  16   8   SBC $05           ; Compare the two integer positions by subtraction.
87:9EDC  16   8   BCC $87:9EE9      ; Borrow selects left.
87:9EDE  16   8   SEP #$20
87:9EE0   8   8   LDA #$40
87:9EE2   8   8   ORA $11
87:9EE4   8   8   STA $11           ; Set bit six on the right-facing path.
87:9EE6   8   8   JMP $9EF1         ; Return through the shared exit.
```

### 87:9EE9

Variant zero left-facing branch.

```asm
; Source    M   X   Instruction       Interpretation
87:9EE9  16   8   SEP #$20          ; Restore byte mode.
87:9EEB   8   8   LDA #$BF
87:9EED   8   8   AND $11
87:9EEF   8   8   STA $11           ; Clear facing bit six.
87:9EF1   8   8   RTL               ; Return to descriptor selection.
```

### 87:9FAA

Nonzero child parameter initializes a distinct assembly.

```asm
; Source    M   X   Instruction       Interpretation
87:9FAA   8   8   LDA #$02
87:9FAC   8   8   STA $01           ; Select child phase two.
87:9FAE   8   8   LDA #$45
87:9FB0   8   8   STA $16           ; Use assembly $45.
87:9FB2   8   8   LDA $7F8247
87:9FB6   8   8   STA $18           ; Store the resource-specific tile offset.
87:9FB8   8   8   LDA $7F8347
87:9FBC   8   8   STA $11           ; Set the initial flags.
87:9FBE   8   8   STZ $30           ; Clear the local status.
87:9FC0   8   8   REP #$20
87:9FC2  16   8   STZ $1A           ; Clear horizontal speed.
87:9FC4  16   8   STZ $1C           ; Clear vertical speed before common initialization.
87:9FC6  16   8   STZ $1E           ; Clear both acceleration bytes.
87:9FC8  16   8   SEP #$20
87:9FCA   8   8   RTS               ; Return to the child initializer.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/x1-capsule-acquisition.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`

## Open questions

- The checked stage 04 package preserves all nine rows in events/native.json. Its entities/entities.json contains no entity at those origins. The inspected type 2 exporter switch has no $1C binding and the runtime inventory marks this X1 route open. This static analysis does not add a runtime controller.
- The initializer writes one byte of the two-byte timer. A first eligible attempt one update after initialization assumes a zero high byte. The reviewed retirement path clears both bytes, but admission does not explicitly initialize that high byte.
- No emulator execution, frame counts in a live room, contention between spawners or full child behavior verified. Parameters $01 and $02 have decoded branches but no matching placements here. The game-specific name of regular $2A is not established by these records.
- This note distinguishes the regular pool actor at $87:9B70 from the separate small-pool dialogue object $2A. It follows the two child initialization paths only. The spawner copies no placement link or parent pointer into the regular slot.
