# X3 — Press Disposer tether links and reversal timing

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. None of 559 supplied type 3 placements has ID $67. Stage $0A event index 128 places type 3 ID $5A, parameter zero at (5856,1600). The Press Disposer controller constructs a tether actor, which attempts four independent allocations of ID $67. The links receive a pointer to the tether and private velocity and position fields. On extension they move before polling their parent. When the parent leaves phase four they reverse both saved words. In the return phase they poll first, then still move once on the dispatch that schedules removal. This ordering distinguishes native link motion from direct position interpolation.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Link $67 direct page, type 3 slot stride $40 | +$00 | 1 | Active byte. The allocator selects a clear header word. Construction increments the low byte and initialization merges $40. | `13:D09C`, `05:B173` |
| Link $67 direct page, type 3 slot stride $40 | +$01 | 1 | Outer mode offset zero initializes, two dispatches movement and four clears the record on its next turn. | `05:B159`, `05:B167`, `05:B1D2`, `05:B194` |
| Link $67 direct page, type 3 slot stride $40 | +$02 | 1 | Unscaled movement phase zero for extension or two for return. The other two table entries just return. | `13:D0B3`, `05:B184`, `05:B1AC` |
| Link $67 direct page, type 3 slot stride $40 | +$04 | 3 | Horizontal Q8 position. Constructor writes only integer bytes +$05 and +$06. $02:D78E adds signed horizontal speed. | `13:D0BD`, `05:B199`, `05:B1D4` |
| Link $67 direct page, type 3 slot stride $40 | +$07 | 3 | Vertical Q8 position. Constructor writes integer bytes +$08 and +$09. The mover subtracts the positive-up vertical speed. | `13:D0C2`, `05:B199`, `05:B1D4` |
| Link $67 direct page, type 3 slot stride $40 | +$0A | 1 | Type 3 identifier supplied by the tether, used by the type 3 table. | `13:D0A1`, `80:DD20` |
| Link $67 direct page, type 3 slot stride $40 | +$12 | 1 | Queue byte six. The pre-movement visibility path selects $02:D6CE when inside its bounds. | `05:B16B`, `05:B180` |
| Link $67 direct page, type 3 slot stride $40 | +$1A | 2 | Signed Q8 horizontal velocity. Selector three clears it. Other selectors use forced carry rotations. Parent-phase change negates this word after the outgoing movement. | `13:D0E0`, `13:D0EF`, `13:D107`, `13:D121`, `05:B1B0`, `05:B1B6` |
| Link $67 direct page, type 3 slot stride $40 | +$1C | 2 | Signed Q8 vertical velocity, right-shifted with the original sign. The return negation is exact modulo 65536. | `13:D0E3`, `13:D0FE`, `13:D111`, `13:D135`, `05:B1B8`, `05:B1BE` |
| Link $67 direct page, type 3 slot stride $40 | +$3E | 2 | Little-endian tether slot base in low RAM. Loaded with wide X for the two parent-phase reads. | `13:D0C6`, `05:B19F`, `05:B1C5` |
| Press Disposer tether, type 3 $5A role $04 | +$02 | 1 | Tether initial role eight becomes active offset four after initialization. | `13:CD45`, `13:C739`, `13:C7C5` |
| Press Disposer tether, type 3 $5A role $04 | +$03 | 1 | Tether phases zero hidden, two opening, four extending, six returning, eight closing. Each link polls the pointed-to byte at different moments in its own two phases. | `13:CAD1`, `13:CB09`, `13:CB5A`, `13:CB90`, `13:CBB4`, `05:B1A1`, `05:B1C7` |
| Press Disposer tether, type 3 $5A role $04 | +$1A | 4 | Two consecutive signed Q8 words copied from doubled sector components. On contact each is bitwise complemented without adding one. | `13:D037`, `13:D03D`, `13:D022`, `13:D029` |
| Press Disposer tether, type 3 $5A role $04 | +$34 | 2 | Temporary half-component during creation of selector two. This word spans +$35, which the tether clears after the requests. | `13:D11A`, `13:D11F`, `13:D12B`, `13:D133`, `13:CB5C` |
| Press Disposer tether, type 3 $5A role $04 | +$3E | 2 | Pointer from the tether to the placed boss core. This is one ownership level above the pointer stored in the links. | `13:CD4B`, `13:CAC1`, `13:D167` |
| Shared WRAM | $7FCD90 | 1 | Command one opens a hidden tether. Six cancels before the launch branch. | `13:CAF6`, `13:CB1A`, `13:CB1F`, `13:CB6C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAFD` | `0A FD` | `80` | `80:FD0A` | `80:DD24` | Type 3 ID $67 at $FA2F plus $CE. |
| `80:FD0B` | `59 B1 05` | encoded | `05:B159` | `80:FD0A` | Long bridge operand for the link. |
| `05:B15F` | `65 B1` | `05` | `05:B165` | `05:B15B` | Initialize. |
| `05:B161` | `80 B1` | `05` | `05:B180` | `05:B15B` | Update. |
| `05:B163` | `92 B1` | `05` | `05:B192` | `05:B15B` | Retire. |
| `05:B18A` | `99 B1` | `05` | `05:B199` | `05:B186` | Extend and poll. |
| `05:B18C` | `C3 B1` | `05` | `05:B1C3` | `05:B186` | Poll then return. |
| `05:B18E` | `D9 B1` | `05` | `05:B1D9` | `05:B186` | Empty phase four. |
| `05:B190` | `DA B1` | `05` | `05:B1DA` | `05:B186` | Empty phase six. |
| `05:B19A` | `8E D7 02` | encoded | `02:D78E` | `05:B199` | First movement service. |
| `05:B1D5` | `8E D7 02` | encoded | `02:D78E` | `05:B1D4` | Return movement service. |
| `05:B195` | `28 D9 02` | encoded | `02:D928` | `05:B194` | Clear selected slot words. |
| `80:FAE3` | `C9 FC` | `80` | `80:FCC9` | `80:DD24` | Type 3 parent ID $5A. |
| `80:FCCA` | `FD C5 13` | encoded | `13:C5FD` | `80:FCC9` | Long bridge to the Press Disposer family. |
| `13:C603` | `0F C6` | `13` | `13:C60F` | `13:C5FF` | Initial roles. |
| `13:C605` | `C5 C7` | `13` | `13:C7C5` | `13:C5FF` | Active roles. |
| `13:C61D` | `15 C7` | `13` | `13:C715` | `13:C611` | Initialize the ordinal-two tether. |
| `13:C64E` | `2D CD` | `13` | `13:CD2D` | `13:C64D` | Create the tether from the placed core. |
| `13:C7CF` | `BF CA` | `13` | `13:CABF` | `13:C7C7` | Active tether. |
| `13:CAEC` | `F6 CA` | `13` | `13:CAF6` | `13:CAD3` | Hidden state. |
| `13:CAEE` | `1F CB` | `13` | `13:CB1F` | `13:CAD3` | Opening and launch. |
| `13:CAF0` | `71 CB` | `13` | `13:CB71` | `13:CAD3` | Extension. |
| `13:CAF2` | `93 CB` | `13` | `13:CB93` | `13:CAD3` | Retraction. |
| `13:CAF4` | `B7 CB` | `13` | `13:CBB7` | `13:CAD3` | Closing, beyond the link lifetime. |
| `13:CB3C` | `2E D0` | `13` | `13:D02E` | `13:CB3B` | Read the aim components. |
| `13:CB41` | `94 D0` | `13` | `13:D094` | `13:CB40` | Request stationary anchor. |
| `13:CB46` | `94 D0` | `13` | `13:D094` | `13:CB45` | Request quarter link. |
| `13:CB4B` | `94 D0` | `13` | `13:D094` | `13:CB4A` | Request half link. |
| `13:CB50` | `94 D0` | `13` | `13:D094` | `13:CB4F` | Request half-plus-quarter link. |
| `13:D097` | `A7 D8 02` | encoded | `02:D8A7` | `13:D096` | Find a free type 3 record. |
| `13:D0B7` | `CE D0` | `13` | `13:D0CE` | `13:D0B6` | Assign private velocity words while the ordinal is still in Y. |
| `13:CB8C` | `1B D0` | `13` | `13:D01B` | `13:CB8B` | Reverse the tether by complement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Route type 3 objects by the byte at +$0A.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; The normal $80:DCC0 loop gives each $40-byte slot a direct page and selects byte registers by the time this instruction runs.
80:DD22   8   8   ASL A             ; Double the local ID for a word lookup.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The table in program bank $80 routes $5A to $FCC9 and $67 to $FD0A.
```

### 80:FD0A

Enter the link controller through the type 3 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD0A   8   8   JSL $05B159       ; Call $05:B159 using the full 24-bit operand.
80:FD0E   8   8   RTS               ; Resume the slot loop after the long return.
```

### 05:B159

Select initialization, update or retirement.

```asm
; Source    M   X   Instruction       Interpretation
05:B159   8   8   LDX $01           ; Read the unscaled outer mode.
05:B15B   8   8   JSR ($B15F,X)     ; Call one of three bank-$05 word pointers with offsets zero, two and four.
05:B15E   8   8   RTL               ; Return to the bank-$80 bridge.
```

### 05:B165

Initialize an independently allocated link.

```asm
; Source    M   X   Instruction       Interpretation
05:B165   8   8   LDA #$02
05:B167   8   8   STA $01           ; Set active mode two. The caller already cleared +$02.
05:B169   8   8   LDA #$06
05:B16B   8   8   STA $12           ; Select object queue offset six.
05:B16D   8   8   LDA #$01
05:B16F   8   8   STA $30           ; Set +$30 to one.
05:B171   8   8   LDA #$40
05:B173   8   8   TSB $00           ; Merge bit six into the activity flags.
05:B175   8   8   LDA #$02
05:B177   8   8   STA $28           ; Write two to +$28.
05:B179   8   8   LDA #$0C
05:B17B   8   8   JSL $04B967       ; Select pose $0C without integrating position on this dispatch.
05:B17F   8   8   RTS
```

### 05:B180

Run the common visibility service before link motion.

```asm
; Source    M   X   Instruction       Interpretation
05:B180   8   8   JSL $02D636       ; The visibility call tests the current integer coordinates before any local movement and restores byte widths for queue offset six.
05:B184   8   8   LDX $02           ; Read the current link phase.
05:B186   8   8   JSR ($B18A,X)     ; Offsets zero and two select actual motion, four and six are separate empty returns.
05:B189   8   8   RTS
```

### 05:B192

Retire on a separate outer pass.

```asm
; Source    M   X   Instruction       Interpretation
05:B192   8   8   SEP #$10          ; Ensure 8-bit indexes.
05:B194   8   8   JSL $02D928       ; The shared cleanup clears the words at +$00, +$02 and +$0E. It does not clear every data byte.
05:B198   8   8   RTS
```

### 05:B199

Integrate before deciding whether to reverse.

```asm
; Source    M   X   Instruction       Interpretation
05:B199   8   8   JSL $02D78E       ; Add signed +$1A to 24-bit X and subtract +$1C from 24-bit Y. The helper preserves status.
05:B19D   8   8   REP #$10          ; Use 16-bit X for the owner pointer.
05:B19F   8  16   LDX $3E           ; Load the tether slot base.
05:B1A1   8  16   LDA $0003,X       ; Read its byte +$03 without testing its ID or active flag here.
05:B1A4   8  16   SEP #$10
05:B1A6   8   8   CMP #$04
05:B1A8   8   8   BEQ $05:B1C0      ; While the tether is in phase four, retain outgoing motion.
05:B1AA   8   8   LDA #$02
05:B1AC   8   8   STA $02           ; Any other value selects return phase two.
05:B1AE   8   8   REP #$20          ; Widen A for exact word negation.
05:B1B0  16   8   LDA $1A
05:B1B2  16   8   EOR #$FFFF
05:B1B5  16   8   INC A
05:B1B6  16   8   STA $1A           ; Store the two's complement horizontal speed after this movement.
05:B1B8  16   8   LDA $1C
05:B1BA  16   8   EOR #$FFFF
05:B1BD  16   8   INC A
05:B1BE  16   8   STA $1C           ; Do the same to vertical speed.
05:B1C0  16   8   SEP #$20          ; Normalize A on both exits.
05:B1C2   8   8   RTS
```

### 05:B1C3

Poll before moving on the return path.

```asm
; Source    M   X   Instruction       Interpretation
05:B1C3   8   8   REP #$10
05:B1C5   8  16   LDX $3E           ; Resolve the same owner pointer.
05:B1C7   8  16   LDA $0003,X       ; Read tether phase again.
05:B1CA   8  16   SEP #$10
05:B1CC   8   8   CMP #$06
05:B1CE   8   8   BEQ $05:B1D4      ; Phase six keeps the link active.
05:B1D0   8   8   LDA #$04
05:B1D2   8   8   STA $01           ; Any other phase schedules mode four without returning early.
05:B1D4   8   8   JSL $02D78E       ; The last return motion still occurs on the retirement decision.
05:B1D8   8   8   RTS
```

### 05:B1D9

Reserved active phase four.

```asm
; Source    M   X   Instruction       Interpretation
05:B1D9   8   8   RTS               ; No additional local motion after the common service.
```

### 05:B1DA

Reserved active phase six.

```asm
; Source    M   X   Instruction       Interpretation
05:B1DA   8   8   RTS               ; A second empty exit. No local transition to this phase was found.
```

### 80:FCC9

Resolve the placed parent through the same enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
80:FCC9   8   8   JSL $13C5FD       ; Type 3 ID $5A reaches Press Disposer in bank $13.
80:FCCD   8   8   RTS               ; Return to the same slot loop.
```

### 13:C5FD

Choose the parent or part lifetime mode.

```asm
; Source    M   X   Instruction       Interpretation
13:C5FD   8   8   LDX $01           ; Both the core and its tether carry ID $5A.
13:C5FF   8   8   JSR ($C603,X)     ; Mode zero initializes parts. Mode two dispatches their active role.
13:C602   8   8   RTL
```

### 13:C60F

Select the initial role.

```asm
; Source    M   X   Instruction       Interpretation
13:C60F   8   8   LDX $02           ; The role byte is an even offset.
13:C611   8   8   JSR ($C615,X)     ; Offset zero creates the core and offset eight initializes the tether.
13:C614   8   8   RTS
```

### 13:C646

Request the four first-level parts.

```asm
; Source    M   X   Instruction       Interpretation
13:C646   8   8   LDY #$01
13:C648   8   8   JSR $CD2D         ; Request ordinal one.
13:C64B   8   8   LDY #$02
13:C64D   8   8   JSR $CD2D         ; Ordinal two becomes the tether.
13:C650   8   8   LDY #$03
13:C652   8   8   JSR $CD2D         ; Request ordinal three.
13:C655   8   8   LDY #$04
13:C657   8   8   JSR $CD2D         ; Request ordinal four. No retry loop surrounds these calls.
13:C65A   8   8   RTS
```

### 13:CD2D

Look for a first-level part slot.

```asm
; Source    M   X   Instruction       Interpretation
13:CD2D   8   8   JSL $02D8A7       ; $02:D8A7 scans 15 records from $0D18 to $10D8 exclusive by $40. Return with byte A and wide X and Y. Z set denotes a zero header word.
```

### 13:CD31

Create a part of the same ID with a different role.

```asm
; Source    M   X   Instruction       Interpretation
13:CD31   8  16   BNE $13:CD50      ; Failure branches directly to the short return, bypassing the local SEP.
13:CD33   8  16   REP #$10
13:CD35   8  16   INC $0000,X       ; Set the free header byte.
13:CD38   8  16   LDA #$5A
13:CD3A   8  16   STA $000A,X       ; Use the boss ID $5A.
13:CD3D   8  16   TYA
13:CD3E   8  16   STA $000B,X       ; Store the supplied ordinal.
13:CD41   8  16   CLC
13:CD42   8  16   ADC #$02
13:CD44   8  16   ASL A
13:CD45   8  16   STA $0002,X       ; Twice (ordinal plus two) gives initial role eight for the tether.
13:CD48   8  16   REP #$20
13:CD4A  16  16   TDC
13:CD4B  16  16   STA $003E,X       ; Store the core direct page as the tether owner.
13:CD4E  16  16   SEP #$30          ; The success path narrows registers before return.
13:CD50   8   8   RTS
```

### 13:C715

Convert the initial tether role to the active role.

```asm
; Source    M   X   Instruction       Interpretation
13:C715   8   8   JSL $02E15C       ; $02:E15C installs outer mode two and returns with byte widths.
13:C719   8   8   LDA #$15
13:C71B   8   8   JSL $04B967
13:C71F   8   8   LDA #$01
13:C721   8   8   STA $30           ; Write one to +$30 before the first request.
13:C723   8   8   JSR $CE4E         ; Run the part setup service.
13:C726   8   8   LDA #$0D
13:C728   8   8   STA $28           ; Seed the tether damage field.
13:C72A   8   8   LDA #$06
13:C72C   8   8   STA $12           ; Select queue offset six.
13:C72E   8   8   REP #$20
13:C730  16   8   LDA #$CE6B
13:C733  16   8   STA $20           ; Install the tether descriptor offset.
13:C735  16   8   SEP #$20
13:C737   8   8   LDA #$04
13:C739   8   8   STA $02           ; Set role four for the active dispatcher.
13:C73B   8   8   RTS
```

### 13:C7C5

Select the active boss part.

```asm
; Source    M   X   Instruction       Interpretation
13:C7C5   8   8   LDX $02           ; The tether now uses role offset four.
13:C7C7   8   8   JSR ($C7CB,X)     ; The word at $C7CF routes this role to $CABF.
13:C7CA   8   8   RTS
```

### 13:CABF

Validate the core before tether phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:CABF   8   8   REP #$10
13:CAC1   8  16   LDX $3E           ; Tether +$3E refers to the core. This differs from a link +$3E, which refers to the tether.
13:CAC3   8  16   LDA $0000,X
13:CAC6   8  16   BEQ $13:CAE6      ; An inactive core takes the cleanup route.
13:CAC8   8  16   LDA $0001,X
13:CACB   8  16   CMP #$04
13:CACD   8  16   BEQ $13:CAE6      ; Core mode four also skips phase dispatch.
13:CACF   8  16   SEP #$10          ; Narrow indexes before reading the phase.
13:CAD1   8   8   LDX $03
13:CAD3   8   8   JSR ($CAEC,X)     ; Use a bank-$13 table of five phase words.
```

### 13:CAD6

Apply the core vertical delta after the phase handler.

```asm
; Source    M   X   Instruction       Interpretation
13:CAD6   8   8   JSR $D165         ; The active tether adds its core displacement after any link allocations in this phase.
13:CAD9   8   8   JSL $04CB74       ; Run the shared contact service.
13:CADD   8   8   LDA $03
13:CADF   8   8   BEQ $13:CAE5      ; Skip the visibility queue in hidden phase zero.
13:CAE1   8   8   JSL $02D636       ; Queue an active tether.
13:CAE5   8   8   RTS
```

### 13:CAE6

Leave when the core cannot continue.

```asm
; Source    M   X   Instruction       Interpretation
13:CAE6   8  16   SEP #$10          ; Restore 8-bit indexes after the early owner test.
13:CAE8   8   8   JSR $CEB7         ; Call the shared part cleanup.
13:CAEB   8   8   RTS
```

### 13:CAF6

Open the tether on command one.

```asm
; Source    M   X   Instruction       Interpretation
13:CAF6   8   8   LDA $7FCD90
13:CAFA   8   8   CMP #$06
13:CAFC   8   8   BEQ $13:CB18      ; Command six instead clears the pending command.
13:CAFE   8   8   CMP #$01
13:CB00   8   8   BNE $13:CB17      ; Ignore other values while hidden.
13:CB02   8   8   LDY #$01
13:CB04   8   8   JSR $CFE6         ; Prepare the opening state.
13:CB07   8   8   LDA #$02
13:CB09   8   8   STA $03           ; Set opening phase two.
13:CB0B   8   8   STZ $30           ; Clear the prior +$30 marker.
13:CB0D   8   8   LDA #$01
13:CB0F   8   8   STA $3B           ; Seed the closing cycle count.
13:CB11   8   8   LDA #$02
13:CB13   8   8   JSL $04B967       ; Select the opening pose.
13:CB17   8   8   RTS
```

### 13:CB18

Consume cancellation while hidden.

```asm
; Source    M   X   Instruction       Interpretation
13:CB18   8   8   LDA #$00
13:CB1A   8   8   STA $7FCD90       ; Clear the shared request byte.
13:CB1E   8   8   RTS
```

### 13:CB1F

Issue four independent link requests in order.

```asm
; Source    M   X   Instruction       Interpretation
13:CB1F   8   8   LDA $7FCD90
13:CB23   8   8   CMP #$06
13:CB25   8   8   BEQ $13:CB63      ; Command six cancels opening.
13:CB27   8   8   LDA $0F
13:CB29   8   8   BPL $13:CB5E      ; A clear bit seven in +$0F skips creation and continues the pose update.
13:CB2B   8   8   LDA #$03
13:CB2D   8   8   JSL $04B967
13:CB31   8   8   JSL $04D308       ; Obtain the aim sector relative to the player.
13:CB35   8   8   CMP #$11
13:CB37   8   8   BPL $13:CB3B      ; Branch by the sign of the byte comparison with $11. Ordinary sectors below $11 are raised to $11.
13:CB39   8   8   LDA #$11
13:CB3B   8   8   JSR $D02E         ; Read and double the chosen component pair.
13:CB3E   8   8   LDY #$03
13:CB40   8   8   JSR $D094         ; Selector three requests the stationary link first.
13:CB43   8   8   LDY #$00
13:CB45   8   8   JSR $D094         ; Selector zero requests the quarter-speed link.
13:CB48   8   8   LDY #$01
13:CB4A   8   8   JSR $D094         ; Selector one requests the half-speed link.
13:CB4D   8   8   LDY #$02
13:CB4F   8   8   JSR $D094         ; Selector two requests the last moving link.
13:CB52   8   8   LDA #$30
13:CB54   8   8   JSL $01802B       ; Issue the shared command after all four attempts.
13:CB58   8   8   LDA #$04
13:CB5A   8   8   STA $03           ; Enter extension phase four irrespective of allocation outcomes.
13:CB5C   8   8   STZ $35           ; Reset the held-player flag.
13:CB5E   8   8   JSL $04B94A       ; Advance the current pose.
13:CB62   8   8   RTS
```

### 13:CB63

Cancel the opening phase.

```asm
; Source    M   X   Instruction       Interpretation
13:CB63   8   8   STZ $03           ; Return to phase zero without requesting links.
13:CB65   8   8   LDY #$00
13:CB67   8   8   JSR $CFE6         ; Reverse the opening setup.
13:CB6A   8   8   LDA #$00
13:CB6C   8   8   STA $7FCD90       ; Consume the cancellation.
13:CB70   8   8   RTS
```

### 13:CB71

Extend and turn the tether around after contact.

```asm
; Source    M   X   Instruction       Interpretation
13:CB71   8   8   JSL $02D78E       ; Move the tether using its own velocity.
13:CB75   8   8   JSL $04C0F7       ; Run the map resolution service.
13:CB79   8   8   LDA $2B
13:CB7B   8   8   BNE $13:CB8B      ; Any nonzero +$2B takes the reversal path.
13:CB7D   8   8   JSL $04CB31       ; Otherwise check player contact.
13:CB81   8   8   BEQ $13:CB92      ; A miss returns without changing phase.
13:CB83   8   8   LDA #$01
13:CB85   8   8   STA $35           ; Mark a held player on this path.
13:CB87   8   8   JSL $04D034       ; Request player capture.
13:CB8B   8   8   JSR $D01B         ; Complement both tether speed words.
13:CB8E   8   8   LDA #$06
13:CB90   8   8   STA $03           ; Enter phase six. The child tests this byte on its own scheduled update.
13:CB92   8   8   RTS
```

### 13:CB93

Return the tether and leave the state recognized by the links.

```asm
; Source    M   X   Instruction       Interpretation
13:CB93   8   8   JSL $02D78E       ; Move before testing the held player.
13:CB97   8   8   LDA $35
13:CB99   8   8   BEQ $13:CBA3      ; Without a held player continue to the endpoint test.
13:CB9B   8   8   JSR $D042         ; Check release at player X low byte $C8.
13:CB9E   8   8   BNE $13:CBA3      ; A release skips the held-position copy.
13:CBA0   8   8   JSR $D05D         ; Copy integer tether coordinates to the held player.
13:CBA3   8   8   JSR $D06C         ; Test the low byte of tether X against $D8.
13:CBA6   8   8   BNE $13:CBB6      ; An unfinished return keeps phase six.
13:CBA8   8   8   LDA #$16
13:CBAA   8   8   JSL $04B967
13:CBAE   8   8   LDA #$3C
13:CBB0   8   8   STA $39           ; Start the 60-count closing timer.
13:CBB2   8   8   LDA #$08
13:CBB4   8   8   STA $03           ; Phase eight causes returning links to schedule removal.
13:CBB6   8   8   RTS
```

### 13:D01B

Distinguish tether reversal from link reversal.

```asm
; Source    M   X   Instruction       Interpretation
13:D01B   8   8   REP #$20
13:D01D  16   8   LDA $1C
13:D01F  16   8   EOR #$FFFF        ; Complement the vertical word with no increment.
13:D022  16   8   STA $1C           ; This yields -v-1 in wrapping word arithmetic.
13:D024  16   8   LDA $1A
13:D026  16   8   EOR #$FFFF        ; The horizontal component uses the same one's complement.
13:D029  16   8   STA $1A           ; A link instead adds one after each complement.
13:D02B  16   8   SEP #$20
13:D02D   8   8   RTS
```

### 13:D02E

Read four-byte aim records.

```asm
; Source    M   X   Instruction       Interpretation
13:D02E   8   8   ASL A
13:D02F   8   8   ASL A             ; Two byte shifts give the row offset for the sector.
13:D030   8   8   TAX
13:D031   8   8   REP #$20
13:D033  16   8   LDA $E18E,X       ; Read the horizontal word from DBR:$E18E+X, ordinarily bank $06.
13:D036  16   8   ASL A
13:D037  16   8   STA $1A           ; Store twice the horizontal component in signed native Q8.
13:D039  16   8   LDA $E190,X       ; Read the paired vertical word two bytes later.
13:D03C  16   8   ASL A
13:D03D  16   8   STA $1C           ; Store twice its value for the tether.
13:D03F  16   8   SEP #$20
13:D041   8   8   RTS
```

### 13:D094

Request one link slot.

```asm
; Source    M   X   Instruction       Interpretation
13:D094   8   8   REP #$10          ; Widen X and Y while retaining byte A. The ordinal was loaded into byte Y before the call.
13:D096   8  16   JSL $02D8A7       ; Search the same $40-byte type 3 pool. The allocator preserves Y and returns wide indexes.
```

### 13:D09A

Populate a link without copying the parent fractions.

```asm
; Source    M   X   Instruction       Interpretation
13:D09A   8  16   BNE $13:D0CB      ; A nonzero allocation result jumps to SEP #$10. No link is written and the next attempt can run.
13:D09C   8  16   INC $0000,X       ; Mark the free header active.
13:D09F   8  16   LDA #$67
13:D0A1   8  16   STA $000A,X       ; Assign type 3 ID $67.
13:D0A4   8  16   LDA $18
13:D0A6   8  16   STA $0018,X       ; Copy +$18, +$16 and +$11 from the tether.
13:D0A9   8  16   LDA $16
13:D0AB   8  16   STA $0016,X
13:D0AE   8  16   LDA $11
13:D0B0   8  16   STA $0011,X
13:D0B3   8  16   STZ $0002,X       ; Start local phase zero.
13:D0B6   8  16   JSR $D0CE         ; Seed the new slot velocity directly using the ordinal in Y. It is not stored as a subtype here.
13:D0B9   8  16   REP #$20          ; Widen A for the coordinates and parent pointer.
13:D0BB  16  16   LDA $05
13:D0BD  16  16   STA $0005,X       ; Copy just integer X.
13:D0C0  16  16   LDA $08
13:D0C2  16  16   STA $0008,X       ; Copy just integer Y.
13:D0C5  16  16   TDC               ; Read the tether direct page itself.
13:D0C6  16  16   STA $003E,X       ; Store that low-memory base at child +$3E.
13:D0C9  16  16   SEP #$20
13:D0CB   8  16   SEP #$10          ; Return with byte indexes on success and failure.
13:D0CD   8   8   RTS
```

### 13:D0CE

Separate the stationary and moving links.

```asm
; Source    M   X   Instruction       Interpretation
13:D0CE   8  16   REP #$30
13:D0D0  16  16   TYA
13:D0D1  16  16   AND #$00FF        ; Mask the caller ordinal to eight bits.
13:D0D4  16  16   BEQ $13:D0E9      ; Zero selects two right shifts.
13:D0D6  16  16   CMP #$0001
13:D0D9  16  16   BEQ $13:D103      ; One selects a single right shift.
13:D0DB  16  16   CMP #$0002
13:D0DE  16  16   BEQ $13:D116      ; Two selects a sum of shifted terms.
13:D0E0  16  16   STZ $001A,X       ; Three, the first request, clears both speed words.
13:D0E3  16  16   STZ $001C,X
13:D0E6  16  16   SEP #$20          ; Return with A narrow and indexes wide.
13:D0E8   8  16   RTS
```

### 13:D0E9

Compute the quarter-speed link.

```asm
; Source    M   X   Instruction       Interpretation
13:D0E9  16  16   LDA $1A
13:D0EB  16  16   SEC               ; Horizontal ROR always injects one. This is an arithmetic shift for a negative horizontal speed.
13:D0EC  16  16   ROR A
13:D0ED  16  16   SEC
13:D0EE  16  16   ROR A             ; Repeat the forced sign bit for the second shift.
13:D0EF  16  16   STA $001A,X       ; Store the twice-rotated horizontal word.
13:D0F2  16  16   LDA $1C
13:D0F4  16  16   CLC
13:D0F5  16  16   BPL $13:D0F8      ; For vertical speed, inject the actual sign.
13:D0F7  16  16   SEC
13:D0F8  16  16   ROR A
13:D0F9  16  16   CLC
13:D0FA  16  16   BPL $13:D0FD      ; Choose carry again from the sign after the first rotation.
13:D0FC  16  16   SEC
13:D0FD  16  16   ROR A
13:D0FE  16  16   STA $001C,X       ; Store the signed vertical quarter rounded down.
13:D101  16  16   BRA $13:D138      ; Join the narrow-A return.
```

### 13:D103

Compute the half-speed link.

```asm
; Source    M   X   Instruction       Interpretation
13:D103  16  16   LDA $1A
13:D105  16  16   SEC               ; Set the incoming high bit for the horizontal rotation.
13:D106  16  16   ROR A
13:D107  16  16   STA $001A,X       ; Store the horizontal half for negative speeds.
13:D10A  16  16   LDA $1C
13:D10C  16  16   CLC
13:D10D  16  16   BPL $13:D110      ; Only a negative vertical word sets carry before ROR.
13:D10F  16  16   SEC
13:D110  16  16   ROR A
13:D111  16  16   STA $001C,X       ; Store the arithmetic vertical half.
13:D114  16  16   BRA $13:D138      ; Join the common return.
```

### 13:D116

Compute the last moving link from two separately rounded terms.

```asm
; Source    M   X   Instruction       Interpretation
13:D116  16  16   LDA $1A
13:D118  16  16   SEC
13:D119  16  16   ROR A             ; Inject one above the horizontal word.
13:D11A  16  16   STA $34           ; Save the half in tether scratch +$34.
13:D11C  16  16   SEC
13:D11D  16  16   ROR A             ; Derive a quarter from that half.
13:D11E  16  16   CLC
13:D11F  16  16   ADC $34           ; Add half plus quarter with carry clear.
13:D121  16  16   STA $001A,X       ; Store the horizontal sum.
13:D124  16  16   LDA $1C
13:D126  16  16   CLC
13:D127  16  16   BPL $13:D12A      ; Use the true vertical sign before rotating.
13:D129  16  16   SEC
13:D12A  16  16   ROR A
13:D12B  16  16   STA $34           ; Reuse scratch for the vertical half.
13:D12D  16  16   CLC
13:D12E  16  16   BPL $13:D131      ; Recheck the sign before the second vertical rotation.
13:D130  16  16   SEC
13:D131  16  16   ROR A
13:D132  16  16   CLC
13:D133  16  16   ADC $34           ; Add the separately rounded vertical terms.
13:D135  16  16   STA $001C,X       ; Store the vertical sum.
13:D138  16  16   SEP #$20          ; All moving choices restore byte A with X and Y wide.
13:D13A   8  16   RTS
```

### 13:D165

Move the tether with the core after local phase work.

```asm
; Source    M   X   Instruction       Interpretation
13:D165   8   8   REP #$30
13:D167  16  16   LDX $3E           ; Fetch the core base from the tether, rather than from a link.
13:D169  16  16   LDA $0008,X
13:D16C  16  16   SEC
13:D16D  16  16   SBC $0024,X       ; Subtract the core previous integer Y from its current Y.
13:D170  16  16   STA $0000         ; Keep the signed difference in absolute scratch.
13:D173  16  16   LDA $08
13:D175  16  16   CLC
13:D176  16  16   ADC $0000
13:D179  16  16   STA $08           ; Apply the difference only to the tether here.
13:D17B  16  16   SEP #$30          ; Return both widths to eight bits.
13:D17D   8   8   RTS
```

## Sources

- `docs/bosses/encounters/X3-PressDisposer.md`
- `docs/levels/native-stage-variants.md`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`
- `XSharp.Bosses.X3/PressDisposerPart.cs`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Tests/PressDisposerTests.cs`
- `tools/parity/managed_research_ranges.py`

## Open questions

- The stage $0A boss route is conditional in XSharp. One placed boss and a verified allocation path do not guarantee that any specific attempt executes in a played room. The parent-side creation chain here follows successful part allocation. The earlier helper at $13:CD31 can branch around its own width normalization on failure. Recovery in that case is outside the trace.
- PressDisposerPart computes the four positions by interpolation from a fixed anchor to the tip. The native link records integrate independently, receive only the initial integer coordinates and use separately rounded speed terms. Slot order, retained fractions, missing allocations and exact per-frame deltas were not replayed.
- PressDisposerControl negates the tip velocity. The native tether complements each word, giving minus the original component minus one subpixel. The child links themselves use two's complement. No claim of visible drift follows without a trace.
- The $67 path reads only its owner phase. It does not validate slot reuse. The lifetime of a missing or repurposed tether and the actual sequence of contact flags require runtime evidence. No game, test or media generation was run.
