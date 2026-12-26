# X1 — Capsule hologram and portrait ownership

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No family 3 placement has ID $5C. A capsule body ($4D) allocates the world hologram with parameter zero at body X and body Y + 10. The hologram attempts a second enemy allocation for its portrait with parameter one at camera left + 192 and top + 56. Both advance the caller state before attempting allocation. Neither retries on pool exhaustion. Each also runs independently of the smaller $2A window record. The portrait responds to the text visibility byte. The world actor waits for visibility, then checks the printing bit and gates mouth animation on task status. Its terminal animation releases the player and restores camera requests from the body's saved words. Actual removal uses the following dispatch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $5C direct page | +$01 | 1 | Even byte offset. Common initialization sets 2, and both completion paths select 4 for a later dispatch. | `88:A793`, `88:A79E`, `88:A8E9`, `88:A929` |
| Actor $5C direct page | +$02 | 1 | Secondary byte offset into four words. World phases 0, 2 and 4 share the active exit. Portrait uses 6. | `88:A7C9`, `88:A7F8`, `88:A840`, `88:A893` |
| Actor $5C direct page | +$03 | 1 | Phase-local initialization byte. Its preallocation increment prevents repeated portrait attempts. | `88:A842`, `88:A86C`, `88:A87B`, `88:A895`, `88:A914` |
| Actor $5C direct page | +$05 | 2 | Integer X. The world uses the capsule coordinate and portrait uses camera left plus 192. | `87:D00C`, `88:A975` |
| Actor $5C direct page | +$08 | 2 | Integer Y, capsule Y plus 10 or camera top plus 56. | `87:D007`, `88:A97F` |
| Actor $5C direct page | +$0B | 1 | Parameter 0 selects world, any nonzero value selects the portrait branch. This producer uses 1. | `87:CFFD`, `88:A7C3`, `88:A7FD`, `88:A96A` |
| Actor $5C direct page | +$0F | 1 | Script flags. Bit 7 ends materialization or dematerialization. Bit 6 has an independent exit action. | `88:A83A`, `88:A8D9`, `88:A8E3` |
| Actor $5C direct page | +$11 | 1 | Common initialization reloads this attribute byte. Stage 3 substitutes $7F:839E and stage 4 flips bit 6 in world mode. | `88:A79E`, `88:A7B9`, `88:A7DD`, `88:A7DF` |
| Actor $5C direct page | +$31 | 2 | World initialization word $B307, little-endian. No consumer identified here. | `88:A7F2`, `88:A7F5` |
| Actor $5C direct page | +$34 | 1 | World blink visits remaining. Decrement after the presentation decision. | `88:A7CE`, `88:A809`, `88:A817` |
| Actor $5C direct page | +$35 | 1 | World phase 0 enables submission, 1 skips it. This byte is the timer-table index after toggling. | `88:A7D0`, `88:A801`, `88:A811`, `88:A813` |
| Actor $5C direct page | +$36 | 1 | Previous mouth byte. World and portrait keep separate samples. | `88:A886`, `88:A8A0`, `88:A8BD`, `88:A919`, `88:A92F`, `88:A94C` |
| Actor $4D direct page | +$02 | 1 | Body opening uses 4 and changes to 6 before the world allocation attempt. | `87:CB53`, `87:CBDD`, `87:CC78` |
| Actor $4D direct page | +$03 | 1 | Body opening steps 0, 2 and 4. Reset when changing state. | `87:CBDF`, `87:CC2A`, `87:CC5C`, `87:CC64`, `87:CC7A` |
| Bank $86 | $D4E1 | 2 | Two one-byte blink durations, 3 then 1. | `88:A814` |
| Bank $86 | $D4E3 + stage | 1 | Stage-indexed message identifier. The reviewed entries are for stages 2, 3, 4, 5 and 8. No index clamp here. | `88:A85E`, `88:A861` |
| Bank $86 | $D3A1 + 4*stage | 4 | Two camera target words. Stage 2 and 3 targets have X = 0, bypassing the settle check. Stages 4, 5 and 8 supply nonzero X. | `87:CC0F`, `87:CC1A`, `87:CC40` |
| Low WRAM | $0060 | 1 | Task state. Zero holds the world speech animation but still permits sampling the mouth byte. | `80:E83C`, `88:A898` |
| Low WRAM | $1F2C | 1 | Window activity bit 7. Clearing it ends the world dialogue phase after the visibility latch has been set. | `83:F625`, `88:A88C` |
| Low WRAM | $1F3C | 1 | Text visibility byte independently gates portrait construction and retirement. | `80:E98B`, `80:E83F`, `88:A870`, `88:A922` |
| Low WRAM | $1F3D | 1 | Current mouth byte compared against each actor's local previous sample. | `80:E844`, `88:A89D`, `88:A92C` |
| Low WRAM | $0C11 | 1 | Player facing request, opposite to the world's horizontal flag bit. | `88:A7E1`, `88:A7E3`, `88:A7E5` |
| WRAM $7F | $F000 | 8 | Four consecutive words saved by the capsule and read by the world actor. The writeback goes to $1E5E, $1E60, $1E68 and $1E6E. | `87:CBED`, `87:CBF4`, `87:CBFB`, `87:CC02`, `88:A8F1`, `88:A8F8`, `88:A8FF`, `88:A906` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9AB` | `93 FB` | `80` | `80:FB93` | `80:D55A` | Type 3 table $F8F3 + 2*$5C. |
| `80:FB94` | `93 A7 88` | encoded | `88:A793` | `80:FB93` | World and portrait long entry. |
| `80:F98D` | `48 FB` | `80` | `80:FB48` | `80:D55A` | ID $4D body producer. |
| `80:FB49` | `7B CA 87` | encoded | `87:CA7B` | `80:FB48` | Body long entry. |
| `87:CA82` | `16 CB` | `87` | `87:CB16` | `87:CA7D` | Body primary offset 2. |
| `87:CB62` | `BB CB` | `87` | `87:CBBB` | `87:CB55` | Body state 2 detection. |
| `87:CB64` | `2A CC` | `87` | `87:CC2A` | `87:CB55` | Body state 4 opening. |
| `87:CB66` | `84 CC` | `87` | `87:CC84` | `87:CB55` | Body state 6 follows the allocation attempt. |
| `87:CC2F` | `35 CC` | `87` | `87:CC35` | `87:CC2C` | Settle the body opening sequence. |
| `87:CC31` | `62 CC` | `87` | `87:CC62` | `87:CC2C` | Start the body opening sequence. |
| `87:CC33` | `72 CC` | `87` | `87:CC72` | `87:CC2C` | Poll the body opening sequence. |
| `87:CC7D` | `EA CF` | `87` | `87:CFEA` | `87:CC7C` | World reservation transfer. |
| `87:CFEB` | `21 83 82` | encoded | `82:8321` | `87:CFEA` | Enemy allocator shared with the portrait. |
| `88:A798` | `9E A7` | `88` | `88:A79E` | `88:A795` | Primary table, initialize. |
| `88:A79A` | `F8 A7` | `88` | `88:A7F8` | `88:A795` | Primary table, active. |
| `88:A79C` | `4F A9` | `88` | `88:A94F` | `88:A795` | Primary table, retire. |
| `88:A821` | `29 A8` | `88` | `88:A829` | `88:A7FA` | Secondary table, materialize. |
| `88:A823` | `6C A8` | `88` | `88:A86C` | `88:A7FA` | Secondary table, dialogue. |
| `88:A825` | `C0 A8` | `88` | `88:A8C0` | `88:A7FA` | Secondary table, dematerialize. |
| `88:A827` | `10 A9` | `88` | `88:A910` | `88:A7FA` | Secondary table, portrait. |
| `88:A79F` | `7D 82 82` | encoded | `82:827D` | `88:A79E` | Common initialization with per-ID metadata. |
| `88:A81A` | `CA 8F 84` | encoded | `84:8FCA` | `88:A819` | World pending-update exit. |
| `88:A81E` | `B4 80 82` | encoded | `82:80B4` | `88:A81D` | Portrait presentation. |
| `88:A868` | `4A F7 83` | encoded | `83:F74A` | `88:A867` | Window constructor for actor $2A. |
| `88:A889` | `53 A9` | `88` | `88:A953` | `88:A888` | Single portrait allocation attempt. |
| `88:A8EC` | `FE 9F 84` | encoded | `84:9FFE` | `88:A8EB` | Release the player before restoring camera requests. |
| `88:A950` | `98 83 82` | encoded | `82:8398` | `88:A94F` | Direct retirement without rearming. |
| `88:A954` | `21 83 82` | encoded | `82:8321` | `88:A953` | Enemy allocator for portrait mode. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Type 3 dispatch with D at a 64-byte enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the ID to obtain a word-table offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The program-bank word at $80:F9AB selects the $5C bridge.
```

### 80:FB93

World and portrait bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB93   8   8   JSL $88A793       ; Enter bank $88 with byte registers.
80:FB97   8   8   RTS               ; Return to the iterator. World initialization exits with word A, which this RTS does not consume.
```

### 80:FB48

Related capsule body bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB48   8   8   JSL $87CA7B       ; The same enemy table routes ID $4D to the producer.
80:FB4C   8   8   RTS
```

### 87:CA7B

Select the capsule's primary phase.

```asm
; Source    M   X   Instruction       Interpretation
87:CA7B   8   8   LDX $01
87:CA7D   8   8   JMP ($CA80,X)     ; The active offset 2 reaches $CB16.
```

### 87:CB53

Inside the active body path, dispatch its scene state.

```asm
; Source    M   X   Instruction       Interpretation
87:CB53   8   8   LDX $02
87:CB55   8   8   JSR ($CB60,X)     ; State 2 waits for contact. State 4 can open and allocate the hologram.
87:CB58   8   8   JSL $848FCA       ; Process the body's pending update.
87:CB5C   8   8   JML $82808F       ; Exit through the shared presentation service.
```

### 87:CBBB

The capsule captures camera bounds before requesting scene movement.

```asm
; Source    M   X   Instruction       Interpretation
87:CBBB   8   8   LDX $03
87:CBBD   8   8   BNE $87:CBC7      ; Skip the one-time script setup once initialized.
87:CBBF   8   8   INC $03           ; Latch initialization.
87:CBC1   8   8   LDA #$00
87:CBC3   8   8   JSL $848F07       ; Set the waiting script.
87:CBC7   8   8   LDA #$36
87:CBC9   8   8   STA $20           ; Install the low contact pointer byte.
87:CBCB   8   8   LDA #$D3
87:CBCD   8   8   STA $21           ; Complete pointer $D336.
87:CBCF   8   8   JSL $849B03       ; Run shared contact handling.
87:CBD3   8   8   BEQ $87:CC25      ; No result skips the scene and camera changes.
87:CBD5   8   8   LDA #$F1
87:CBD7   8   8   JSL $80887F       ; Issue the entry control request.
87:CBDB   8   8   LDA #$04
87:CBDD   8   8   STA $02           ; Select secondary phase 4.
87:CBDF   8   8   STZ $03           ; Reset the opening step.
87:CBE1   8   8   STA $1F49         ; Set the scene gate.
87:CBE4   8   8   JSL $849FE6       ; Request player scene control.
87:CBE8   8   8   REP #$20
87:CBEA  16   8   LDA $1E56
87:CBED  16   8   STA $7FF000       ; Save $1E56 as camera word 0.
87:CBF1  16   8   LDA $1E58
87:CBF4  16   8   STA $7FF002       ; Save $1E58 as word 1.
87:CBF8  16   8   LDA $1E5A
87:CBFB  16   8   STA $7FF004       ; Save $1E5A as word 2.
87:CBFF  16   8   LDA $1E5C
87:CC02  16   8   STA $7FF006       ; Save $1E5C as word 3.
87:CC06  16   8   LDA $1F7A
87:CC09  16   8   AND #$00FF
87:CC0C  16   8   ASL A
87:CC0D  16   8   ASL A
87:CC0E  16   8   TAX
87:CC0F  16   8   LDA $D3A1,X       ; Stage times four indexes word pairs at $86:D3A1.
87:CC12  16   8   BEQ $87:CC23      ; A zero first word skips all four target writes.
87:CC14  16   8   STA $1E5E         ; Set the first horizontal request.
87:CC17  16   8   STA $1E60         ; Set the other horizontal request to the same value.
87:CC1A  16   8   LDA $D3A3,X
87:CC1D  16   8   STA $1E68         ; Use the second table word for the first vertical request.
87:CC20  16   8   STA $1E6E         ; Duplicate it into the other vertical request.
87:CC23  16   8   SEP #$20
87:CC25   8   8   JSL $848EEA       ; Advance the body script.
87:CC29   8   8   RTS
```

### 87:CC2A

Select one of three body opening steps.

```asm
; Source    M   X   Instruction       Interpretation
87:CC2A   8   8   LDX $03
87:CC2C   8   8   JMP ($CC2F,X)     ; Offsets 0, 2 and 4 dispatch via bank $87.
```

### 87:CC35

Wait for stationary scroll when the stage supplies a camera target.

```asm
; Source    M   X   Instruction       Interpretation
87:CC35   8   8   REP #$20
87:CC37  16   8   LDA $1F7A
87:CC3A  16   8   AND #$00FF
87:CC3D  16   8   ASL A
87:CC3E  16   8   ASL A
87:CC3F  16   8   TAX
87:CC40  16   8   LDA $D3A1,X
87:CC43  16   8   BEQ $87:CC58      ; Zero bypasses the scroll wait.
87:CC45  16   8   LDA $1E4D
87:CC48  16   8   CMP $1E6A
87:CC4B  16   8   BNE $87:CC55      ; A change in camera X defers opening.
87:CC4D  16   8   LDA $1E50
87:CC50  16   8   CMP $1E6C
87:CC53  16   8   BEQ $87:CC58      ; Both current scroll words must equal their prior samples. No comparison against the target is made here.
87:CC55  16   8   SEP #$20          ; Return to byte A for the waiting path.
87:CC57   8   8   RTS
```

### 87:CC58

Admit the opening script on the next pass.

```asm
; Source    M   X   Instruction       Interpretation
87:CC58  16   8   SEP #$20
87:CC5A   8   8   LDA #$02
87:CC5C   8   8   STA $03           ; Set the body opening step to 2.
87:CC5E   8   8   STZ $1F49         ; Clear the scene gate.
87:CC61   8   8   RTS
```

### 87:CC62

Start the opening script and attempt one world actor reservation on its terminal bit.

```asm
; Source    M   X   Instruction       Interpretation
87:CC62   8   8   LDA #$04
87:CC64   8   8   STA $03           ; Use step 4 on later visits.
87:CC66   8   8   LDA #$2A
87:CC68   8   8   JSL $8088A2       ; Send the opening command.
87:CC6C   8   8   LDA #$01
87:CC6E   8   8   JSL $848F07       ; Select script 1 and fall into the first flag test.
87:CC72   8   8   LDA $0F
87:CC74   8   8   BPL $87:CC7F      ; A clear bit 7 advances the script once.
87:CC76   8   8   LDA #$06
87:CC78   8   8   STA $02           ; Set the body state to 6 before allocation.
87:CC7A   8   8   STZ $03           ; Reset its local step.
87:CC7C   8   8   JMP $CFEA         ; Tail-call the allocator. Exhaustion does not restore phase 4.
```

### 87:CC7F

Continue the opening animation.

```asm
; Source    M   X   Instruction       Interpretation
87:CC7F   8   8   JSL $848EEA       ; Advance only on the nonterminal branch.
87:CC83   8   8   RTS
```

### 87:CFEA

Request a world hologram slot.

```asm
; Source    M   X   Instruction       Interpretation
87:CFEA   8   8   JSL $828321       ; The first free word in fifteen $40-byte slots starting at $0E68 returns Z set and word X.
```

### 87:CFEE

Publish the world variant only on success.

```asm
; Source    M   X   Instruction       Interpretation
87:CFEE   8  16   BNE $87:D00F      ; If full skip all child writes.
87:CFF0   8  16   INC $0000,X       ; Activate the selected slot.
87:CFF3   8  16   LDA #$5C
87:CFF5   8  16   STA $000A,X       ; Install ID $5C.
87:CFF8   8  16   LDA $11
87:CFFA   8  16   STA $0011,X       ; Copy parent flags, subject to subsequent shared initialization.
87:CFFD   8  16   STZ $000B,X       ; Clear the parameter for world mode.
87:D000   8  16   REP #$21
87:D002  16  16   LDA $08
87:D004  16  16   ADC #$000A        ; Add 10 to integer body Y.
87:D007  16  16   STA $0008,X       ; Store child integer Y.
87:D00A  16  16   LDA $05
87:D00C  16  16   STA $0005,X       ; Use the body's integer X unchanged.
87:D00F  16  16   SEP #$30          ; Normalize both success and failure paths to byte widths.
87:D011   8   8   RTS
```

### 88:A793

Select the actor's primary phase.

```asm
; Source    M   X   Instruction       Interpretation
88:A793   8   8   LDX $01
88:A795   8   8   JMP ($A798,X)     ; Dispatch through three bank-$88 words using +1 directly.
```

### 88:A79E

Initialize the actor and distinguish the portrait from the world instance.

```asm
; Source    M   X   Instruction       Interpretation
88:A79E   8   8   JSL $82827D       ; Common initialization sets phase 2 and reloads +$11 through the enemy metadata, overriding the flags copied during allocation.
88:A7A2   8   8   LDA #$92
88:A7A4   8   8   STA $10           ; Set the ordinary resource index.
88:A7A6   8   8   LDA $1F7A
88:A7A9   8   8   CMP #$03
88:A7AB   8   8   BNE $88:A7BB      ; Stage 3 alone substitutes three fields.
88:A7AD   8   8   LDA #$9E
88:A7AF   8   8   STA $10           ; Select the alternate resource index.
88:A7B1   8   8   LDA #$AC
88:A7B3   8   8   STA $16           ; Override the script family byte.
88:A7B5   8   8   LDA $7F839E
88:A7B9   8   8   STA $11           ; Replace flags from $7F:839E.
88:A7BB   8   8   LDA #$20
88:A7BD   8   8   STA $18           ; Set the shared byte at +$18.
88:A7BF   8   8   LDA #$04
88:A7C1   8   8   STA $12           ; Select presentation group 4.
88:A7C3   8   8   LDA $0B
88:A7C5   8   8   BEQ $88:A7CC      ; A zero parameter falls through to the world branch.
88:A7C7   8   8   LDA #$06
88:A7C9   8   8   STA $02           ; Nonzero starts directly at portrait offset 6.
88:A7CB   8   8   RTL
```

### 88:A7CC

Only the world variant sets up blink timing and player facing.

```asm
; Source    M   X   Instruction       Interpretation
88:A7CC   8   8   LDA #$03
88:A7CE   8   8   STA $34           ; Set three initial visible visits.
88:A7D0   8   8   STZ $35           ; Start visible.
88:A7D2   8   8   LDA $1F7A
88:A7D5   8   8   CMP #$04
88:A7D7   8   8   BNE $88:A7DF      ; Only stage 4 flips the actor's facing bit.
88:A7D9   8   8   LDA $11
88:A7DB   8   8   EOR #$40
88:A7DD   8   8   STA $11           ; Save the flipped flags.
88:A7DF   8   8   LDA $11
88:A7E1   8   8   AND #$40
88:A7E3   8   8   EOR #$40
88:A7E5   8   8   STA $0C11         ; Set player +$69 to the opposite horizontal bit, 0 or $40.
88:A7E8   8   8   LDY #$02
88:A7EA   8   8   LDA #$F6
88:A7EC   8   8   JSL $80887F       ; Issue the scene entry control command.
88:A7F0   8   8   REP #$20
88:A7F2  16   8   LDA #$B307
88:A7F5  16   8   STA $31           ; Store the word $B307 at +$31. Its consumer is unresolved.
88:A7F7  16   8   RTL
```

### 88:A7F8

Handle a secondary phase and apply the world blink after the action.

```asm
; Source    M   X   Instruction       Interpretation
88:A7F8   8   8   LDX $02
88:A7FA   8   8   JSR ($A821,X)     ; The four secondary offsets are 0, 2, 4 and 6.
88:A7FD   8   8   LDA $0B
88:A7FF   8   8   BNE $88:A81D      ; Nonzero parameter always skips world blinking.
88:A801   8   8   LDA $35
88:A803   8   8   BNE $88:A809      ; Test the old phase before decrementing its timer.
88:A805   8   8   JSL $8280B4       ; Submit this world actor when visible.
88:A809   8   8   DEC $34           ; Count one active world visit.
88:A80B   8   8   BNE $88:A819      ; Keep the phase while time remains.
88:A80D   8   8   LDA $35
88:A80F   8   8   EOR #$01
88:A811   8   8   STA $35           ; Toggle zero and one.
88:A813   8   8   TAX
88:A814   8   8   LDA $D4E1,X       ; DB = $86. Read 3 for visible or 1 for hidden.
88:A817   8   8   STA $34           ; Reload the timer for the newly selected phase.
88:A819   8   8   JML $848FCA       ; World mode runs the common pending-update service even on a hidden visit.
```

### 88:A81D

Portrait presentation exit.

```asm
; Source    M   X   Instruction       Interpretation
88:A81D   8   8   JML $8280B4       ; Submit even on the visit setting primary phase 4. Actual removal comes later.
```

### 88:A829

Begin materialization.

```asm
; Source    M   X   Instruction       Interpretation
88:A829   8   8   LDX $03
88:A82B   8   8   BNE $88:A836      ; After initialization go directly to advancement.
88:A82D   8   8   INC $03           ; Latch this phase's initialization.
88:A82F   8   8   LDA #$00
88:A831   8   8   JSL $848F07       ; Start script zero.
88:A835   8   8   RTS
```

### 88:A836

Complete materialization and request the window once.

```asm
; Source    M   X   Instruction       Interpretation
88:A836   8   8   JSL $848EEA       ; Advance the current script.
88:A83A   8   8   LDA $0F
88:A83C   8   8   BPL $88:A86B      ; A clear bit 7 leaves the materializing state unchanged.
88:A83E   8   8   LDA #$02
88:A840   8   8   STA $02           ; Enter the dialogue phase before requesting a window.
88:A842   8   8   STZ $03           ; Reset its initialization latch.
88:A844   8   8   LDA #$01
88:A846   8   8   JSL $848F07       ; Select waiting script 1.
88:A84A   8   8   LDA #$80
88:A84C   8   8   STA $0000         ; Supply center X = 128.
88:A84F   8   8   LDA #$50
88:A851   8   8   STA $0002         ; Supply center Y = 80.
88:A854   8   8   LDA #$58
88:A856   8   8   STA $0004         ; Set target half-width 88.
88:A859   8   8   LDA #$30
88:A85B   8   8   STA $0006         ; Set target half-height 48.
88:A85E   8   8   LDX $1F7A
88:A861   8   8   LDA $D4E3,X       ; Use a byte index from stage at $86:D4E3.
88:A864   8   8   STA $0008         ; Pass the selected dialogue identifier.
88:A867   8   8   JSL $83F74A       ; Try the 31-slot small-object pool for window $2A. No local retry on failure.
88:A86B   8   8   RTS
```

### 88:A86C

When the window is visible, sample its mouth byte before allocating a portrait.

```asm
; Source    M   X   Instruction       Interpretation
88:A86C   8   8   LDX $03
88:A86E   8   8   BNE $88:A88C      ; A nonzero latch skips the visibility wait and allocation.
88:A870   8   8   LDA $1F3C
88:A873   8   8   BEQ $88:A88B      ; Stay at the wait entry until the visibility byte is nonzero.
88:A875   8   8   LDA #$AE
88:A877   8   8   JSL $8088CD       ; Issue the speech-start request.
88:A87B   8   8   INC $03           ; Set the latch before requesting a second $5C.
88:A87D   8   8   LDA #$02
88:A87F   8   8   JSL $848F07       ; Set initial speech script 2.
88:A883   8   8   LDA $1F3D
88:A886   8   8   STA $36           ; Remember the initial mouth value.
88:A888   8   8   JMP $A953         ; Tail-call portrait allocation exactly once.
```

### 88:A88B

Unopened window return.

```asm
; Source    M   X   Instruction       Interpretation
88:A88B   8   8   RTS               ; The main update still processes world blink.
```

### 88:A88C

World completion is separate from portrait visibility.

```asm
; Source    M   X   Instruction       Interpretation
88:A88C   8   8   LDA $1F2C
88:A88F   8   8   BMI $88:A898      ; Bit 7 set permits the speech path.
88:A891   8   8   LDA #$04
88:A893   8   8   STA $02           ; A clear bit selects dematerialization for the next visit.
88:A895   8   8   STZ $03           ; Clear its initialization latch.
88:A897   8   8   RTS
```

### 88:A898

World mouth updates require a running text task.

```asm
; Source    M   X   Instruction       Interpretation
88:A898   8   8   LDA $0060
88:A89B   8   8   BEQ $88:A8BA      ; A zero task byte skips advancement but still updates the sample at $A8BA.
88:A89D   8   8   LDA $1F3D
88:A8A0   8   8   CMP $36
88:A8A2   8   8   BEQ $88:A8B6      ; An unchanged mouth advances without reselecting.
88:A8A4   8   8   LDA $36
88:A8A6   8   8   BNE $88:A8B0      ; Choose according to the previous value, even for a nonzero-to-nonzero change.
88:A8A8   8   8   LDA #$01
88:A8AA   8   8   JSL $848F07       ; Previous zero selects script 1.
88:A8AE   8   8   BRA $88:A8B6      ; Advance the newly selected script on this visit.
```

### 88:A8B0

World animation and mouth sample.

```asm
; Source    M   X   Instruction       Interpretation
88:A8B0   8   8   LDA #$02
88:A8B2   8   8   JSL $848F07       ; Previous nonzero selects script 2 on a changed sample.
88:A8B6   8   8   JSL $848EEA       ; Advance on enabled visits.
88:A8BA   8   8   LDA $1F3D
88:A8BD   8   8   STA $36           ; Remember the current byte even on a held visit.
88:A8BF   8   8   RTS
```

### 88:A8C0

Begin world dematerialization.

```asm
; Source    M   X   Instruction       Interpretation
88:A8C0   8   8   LDX $03
88:A8C2   8   8   BNE $88:A8D5      ; Initialized visits go to the exit flag checks.
88:A8C4   8   8   INC $03           ; Latch the first visit.
88:A8C6   8   8   LDY #$10
88:A8C8   8   8   LDA #$F5
88:A8CA   8   8   JSL $80887F       ; Issue the exit control request once.
88:A8CE   8   8   LDA #$05
88:A8D0   8   8   JSL $848F07       ; Select script 5.
88:A8D4   8   8   RTS
```

### 88:A8D5

Release the scene and restore four camera requests on the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
88:A8D5   8   8   JSL $848EEA       ; Advance before checking the two independent script flags.
88:A8D9   8   8   BIT $0F
88:A8DB   8   8   BVC $88:A8E3      ; Bit 6 clear skips the control request.
88:A8DD   8   8   LDA #$F1
88:A8DF   8   8   JSL $80887F       ; Send a control command while bit 6 is set.
88:A8E3   8   8   LDA $0F
88:A8E5   8   8   BPL $88:A90F      ; Bit 7 clear keeps the world instance active.
88:A8E7   8   8   LDA #$04
88:A8E9   8   8   STA $01           ; Select retirement before the final presentation pass.
88:A8EB   8   8   JSL $849FFE       ; Clear the three player scene bytes.
88:A8EF   8   8   REP #$20
88:A8F1  16   8   LDA $7FF000
88:A8F5  16   8   STA $1E5E         ; Restore request $1E5E from saved $1E56.
88:A8F8  16   8   LDA $7FF002
88:A8FC  16   8   STA $1E60         ; Restore $1E60 from saved $1E58.
88:A8FF  16   8   LDA $7FF004
88:A903  16   8   STA $1E68         ; Restore $1E68 from saved $1E5A.
88:A906  16   8   LDA $7FF006
88:A90A  16   8   STA $1E6E         ; Restore $1E6E from saved $1E5C. These are request fields, not a write to current scroll.
88:A90D  16   8   SEP #$20          ; Restore byte A.
88:A90F   8   8   RTS
```

### 88:A910

Initialize the portrait's independent mouth latch.

```asm
; Source    M   X   Instruction       Interpretation
88:A910   8   8   LDX $03
88:A912   8   8   BNE $88:A922      ; Skip initialization on later visits.
88:A914   8   8   INC $03           ; Mark initialized.
88:A916   8   8   LDA $1F3D
88:A919   8   8   STA $36           ; Seed the local sample from the current mouth byte.
88:A91B   8   8   LDA #$04
88:A91D   8   8   JSL $848F07       ; Select portrait script 4.
88:A921   8   8   RTS
```

### 88:A922

Portrait lifetime depends only on the visibility signal here.

```asm
; Source    M   X   Instruction       Interpretation
88:A922   8   8   LDA $1F3C
88:A925   8   8   BNE $88:A92C      ; While visible, continue without testing $0060 or $1F2C.
88:A927   8   8   LDA #$04
88:A929   8   8   STA $01           ; Set retirement after visibility clears.
88:A92B   8   8   RTS
```

### 88:A92C

Portrait mouth transitions.

```asm
; Source    M   X   Instruction       Interpretation
88:A92C   8   8   LDA $1F3D
88:A92F   8   8   CMP $36
88:A931   8   8   BEQ $88:A945      ; Equal sample skips selection but advances the script.
88:A933   8   8   LDA $36
88:A935   8   8   BNE $88:A93F      ; A previous nonzero value selects the alternate branch.
88:A937   8   8   LDA #$03
88:A939   8   8   JSL $848F07       ; Previous zero selects script 3.
88:A93D   8   8   BRA $88:A945      ; Join advancement.
```

### 88:A93F

Advance the visible portrait.

```asm
; Source    M   X   Instruction       Interpretation
88:A93F   8   8   LDA #$04
88:A941   8   8   JSL $848F07       ; Previous nonzero selects script 4.
88:A945   8   8   JSL $848EEA       ; Advance even after a new selection.
88:A949   8   8   LDA $1F3D
88:A94C   8   8   STA $36           ; Store the latest sample.
88:A94E   8   8   RTS
```

### 88:A94F

Release either variant.

```asm
; Source    M   X   Instruction       Interpretation
88:A94F   8   8   JML $828398       ; Clear slot words +0, +2 and +$0E through the non-rearming exit.
```

### 88:A953

Request a second enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
88:A953   8   8   JSL $828321       ; Z reports success and the allocator returns X in word mode.
```

### 88:A957

Construct the portrait from the camera origin.

```asm
; Source    M   X   Instruction       Interpretation
88:A957   8  16   BNE $88:A982      ; On allocation failure restore byte widths without writing a child.
88:A959   8  16   INC $0000,X       ; Mark active.
88:A95C   8  16   LDA #$5C
88:A95E   8  16   STA $000A,X       ; Install the same ID $5C.
88:A961   8  16   LDA $11
88:A963   8  16   AND #$3F
88:A965   8  16   STA $0011,X       ; Copy only the low six flag bits before common setup reloads the field.
88:A968   8  16   LDA #$01
88:A96A   8  16   STA $000B,X       ; Parameter 1 selects portrait mode.
88:A96D   8  16   REP #$21
88:A96F  16  16   LDA #$00C0
88:A972  16  16   ADC $1E4D
88:A975  16  16   STA $0005,X       ; Set X to camera left + 192.
88:A978  16  16   LDA #$0038
88:A97B  16  16   CLC
88:A97C  16  16   ADC $1E50
88:A97F  16  16   STA $0008,X       ; Set Y to camera top + 56. No actor pointer is stored.
88:A982  16  16   SEP #$30          ; Restore byte register widths on either path.
88:A984   8   8   RTS
```

### 84:9FFE

Player release at terminal dematerialization.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Clear player +2.
84:A001   8   8   STZ $0BAB         ; Clear player +3.
84:A004   8   8   STZ $0C16         ; Clear player +$6E.
84:A007   8   8   RTL
```

### 80:E98B

Text-task visibility signal.

```asm
; Source    M   X   Instruction       Interpretation
80:E98B   8   8   INC $1F3C         ; Increment the byte observed by world and portrait.
80:E98E   8   8   JSR $8100         ; Yield with the visibility change published.
80:E991   8   8   JMP $E6FF         ; Resume text processing.
```

### 80:E83C

Text-task teardown.

```asm
; Source    M   X   Instruction       Interpretation
80:E83C   8   8   STZ $0060         ; Clear the world speech advancement gate.
80:E83F   8   8   STZ $1F3C         ; Clear the portrait visibility gate.
80:E842   8   8   LDA #$01
80:E844   8   8   STA $1F3D         ; Set the mouth byte to 1.
80:E847   8   8   JMP $80F8         ; Exit the scheduler task.
```

### 83:F615

The window actor clears a different completion bit.

```asm
; Source    M   X   Instruction       Interpretation
83:F615   8   8   LDA $1F25
83:F618   8   8   BNE $83:F669      ; A nonzero budget byte delays this transition.
83:F61A   8   8   LDA #$06
83:F61C   8   8   STA $02           ; Enter the following window phase.
83:F61E   8   8   LDA #$04
83:F620   8   8   TSB $00A2         ; Request the map update.
83:F623   8   8   LDA #$80
83:F625   8   8   TRB $1F2C         ; Clear $1F2C bit 7. This lets the world actor select its exit.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/x1-capsule-acquisition.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `XSharp/Engine/Players/X1ArmorCapsuleHologramControl.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.X1.cs`
- `XSharp/Engine/Entities/HUD/X1CapsuleDialogueHUD.cs`
- `XSharp/Engine/Entities/HUD/X1CapsulePortraitHUD.cs`
- `XSharp.Tests/X1CapsuleHologramTests.cs`

## Open questions

- Native portrait allocation stores world coordinates once. X1CapsulePortraitHUD maintains a camera-relative HUD offset and centers it in a larger viewport. ArmorCapsule.X1 uses separate TryCreate calls. Equal admission under native enemy and small-slot pressure has not been established.
- Window allocation failure leaves the world actor waiting for the global visibility signal. There is no local timeout here. Interactions with another dialogue and actual scheduling or visibility were not tested.
- The stage streams have direct $4D rows in stages $03, $04, $05 and $08. A separate allocator writes $4D at $87:FC2D. Its triggering conditions and all alternate routes are outside this trace. No award or child owner pointer was found in either $5C spawn sequence.
