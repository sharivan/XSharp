# X1 — Rolling Gabyoall patrol and transformation timing

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The thirteen original stage streams at $8582C2 contain seven type 3 ID $4F placements, all in stage 04 with parameter zero. The controller overwrites that parameter with an alternating form latch. A successful choice holds position twice, on selection and on entry. A long choice saves the integer player X and biases that copy by 32 pixels on entry. Only the timer controls the ensuing long phase. Its 128th update changes phase without motion. Phase eight advances the script before movement, unlike the short phases. After contact checks the actor can join a capped queue inside a narrower rectangle and remain allocated outside it until a wider retirement test fails.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$00 | 1 | A nonzero status admits the ordinary pass. The retirement helper clears it together with mode. | `80:D508`, `82:839A` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$01 | 1 | Even primary phase offset. Zero initializes, two patrols, four dispatches a transformation. | `87:D119`, `82:827F`, `87:D2F1`, `87:D26C`, `87:D28B`, `87:D2E1` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$02 | 1 | Even subphase offset. Zero installs the choice, two and four are short, six is timed and eight drains the current script. | `87:D1D9`, `87:D1FB`, `87:D20C`, `87:D232`, `87:D2CA`, `87:D34F` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$04 | 3 | Horizontal position in units of 1/256 pixel. +$05 is the unsigned integer word used for side selection and clamping. | `82:8245`, `82:8251`, `82:8259`, `87:D19A`, `87:D310`, `87:D39A` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$08 | 2 | Integer Y in pixels used by both rectangle tests. Local patrol only changes X. | `82:80C6`, `82:8080` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$0A | 1 | Enemy ID $4F. The controller directory uses twice this byte. Initialization metadata uses twice the decremented ID. | `80:D556`, `82:8285` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$0B | 1 | All seven source placements carry zero. Initialization replaces this with one. The value selects the RNG distribution and changes when a form is installed. | `87:D1BD`, `87:D328`, `87:D2FD`, `87:D304`, `87:D2AA`, `87:D2B1` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$0C | 2 | Optional bank $7E admission link. Cleared at the target on distance retirement. | `82:838B`, `82:8394` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$0E | 1 | Eligibility flags. The caller clears bit 7 before dispatch. Existing lower bits can admit contact before this update writes zero or $81. | `80:D554`, `84:9B09`, `84:9B51`, `82:80D6`, `82:80DD` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$0F | 1 | Script flags. Bit 7 marks a terminal condition, bits 4 and 5 gate contact, and the low nibble distinguishes long-phase replacements. | `87:D11E`, `87:D14E`, `87:D15A`, `87:D258`, `87:D29A`, `87:D29E`, `87:D2CD` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$11 | 1 | Orientation flags. Reaching a patrol edge toggles bit 6. The local speed selection alone does not perform that toggle. | `82:829D`, `87:D3A6`, `87:D3AA` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$12 | 1 | Queue selector expressed as a byte displacement of four. | `87:D189`, `82:80E1` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$1A | 2 | Signed horizontal velocity, +$00C0 or -$00C0 in 1/256 pixel per update. Reversal uses word negation. | `87:D1A1`, `87:D1A9`, `87:D21B`, `87:D225`, `82:8243`, `87:D3A2` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$20 | 2 | Collision record pointer in bank $86. The host reads signed center offsets and unsigned half extents from its first four bytes. | `87:D136`, `87:D140`, `87:D14A`, `87:D194` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$22 | 4 | Previous integer X and Y words copied before the ordinary dispatch. | `80:D54A`, `80:D54E` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$26 | 1 | Contact damage initialized to three. A separate flag decides whether to call the contact routine. | `87:D185`, `87:D15E` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$27 | 1 | Initial health one. The shared weapon gate masks out bit 7 before its zero test. | `87:D17F`, `84:9B45`, `84:9B49` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$28 | 1 | Set to three in common initialization and overwritten with zero locally. Further interpretation remains open. | `82:8283`, `87:D181` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$33 | 1 | Predecremented update counter. Patrol reloads forty and a long transformation starts at 128. | `87:D1B3`, `87:D1C0`, `87:D1CF`, `87:D236`, `87:D296`, `87:D2E7` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$34 | 2 | Integer home X in pixels. The clamp uses home plus or minus 48. | `87:D1AD`, `87:D36D`, `87:D394` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$36 | 1 | Decision bits. The low pair identifies script one or two. Bit 2 indicates right or equal and bit 3 indicates left. | `87:D1C4`, `87:D2FB`, `87:D308`, `87:D31A`, `87:D325`, `87:D1E9`, `87:D20E` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$37 | 2 | Integer player X captured only for a long choice. Add 32 when moving right or subtract 32 when moving left on entry. | `87:D344`, `87:D24D`, `87:D253` |
| Enemy direct page at $0E68 + $40 * i, i = 0 through 14 | +$39 | 1 | Duration flag. Accepted short choices store zero, long choices one. A stale flag on a form-zero skip is ignored in patrol. | `87:D22C`, `87:D33D`, `87:D34B`, `87:D363` |
| Low WRAM | $0BAD | 2 | Player integer X word. The two initial direction tests use unsigned subtraction carry with equality on the positive branch. | `87:D196`, `87:D30C`, `87:D341` |
| Low WRAM | $00EA | 1 | Current count in queue four. Values 32 and above prevent insertion. | `82:8135`, `82:813A`, `82:8146` |
| Low WRAM | $09E0 | 64 | Space addressed as 32 little-endian slot pointers by this queue path. | `82:813C`, `82:8141` |
| Low WRAM | $0BA6 | 2 | Shared gameplay RNG seed. This actor masks the returned low byte with seven and takes one draw per decision. | `84:9089`, `84:9094`, `84:909B`, `87:D330`, `87:D358` |
| Bank $86 collision records | $D3D9 | 15 | Three starts at five-byte intervals. The upper and lower centers use Y offsets -16 and +16 with half sizes 9 by 7. The centered record uses 10 by 8. The fifth byte is not interpreted here. | `87:D133`, `87:D13D`, `87:D147` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Ordinary enemy dispatch for each occupied record. |
| `80:F991` | `52 FB` | `80` | `80:FB52` | `80:D55A` | Bank $80 word at $F8F3 + 2 * $4F. |
| `80:FB53` | `19 D1 87` | encoded | `87:D119` | `80:FB52` | Rolling Gabyoall controller for type 3 ID $4F. |
| `87:D173` | `79 D1` | `87` | `87:D179` | `87:D11B` | Primary phase 0. Initialize. |
| `87:D175` | `C0 D1` | `87` | `87:D1C0` | `87:D11B` | Primary phase 2. Patrol and make timed choices. |
| `87:D177` | `D9 D1` | `87` | `87:D1D9` | `87:D11B` | Primary phase 4. Run a transformation. |
| `87:D1DF` | `E9 D1` | `87` | `87:D1E9` | `87:D1DB` | Subphase 0. Install the latched choice. |
| `87:D1E1` | `58 D2` | `87` | `87:D258` | `87:D1DB` | Subphase 2. Short script two. |
| `87:D1E3` | `77 D2` | `87` | `87:D277` | `87:D1DB` | Subphase 4. Short script one. |
| `87:D1E5` | `96 D2` | `87` | `87:D296` | `87:D1DB` | Subphase 6. Long countdown. |
| `87:D1E7` | `CD D2` | `87` | `87:D2CD` | `87:D1DB` | Subphase 8. Finish the current script. |
| `87:D157` | `43 9B 84` | encoded | `84:9B43` | `87:D156` | Weapon gate and slot check. |
| `87:D161` | `03 9B 84` | encoded | `84:9B03` | `87:D160` | Player contact gate. |
| `87:D165` | `B4 80 82` | encoded | `82:80B4` | `87:D164` | Refresh queue eligibility. |
| `87:D169` | `6E 80 82` | encoded | `82:806E` | `87:D168` | Test retention. |
| `87:D16F` | `87 83 82` | encoded | `82:8387` | `87:D16E` | Release a distant enemy. |
| `87:D17A` | `7D 82 82` | encoded | `82:827D` | `87:D179` | Shared initialization. |
| `87:D1C7` | `EA D2` | `87` | `87:D2EA` | `87:D1C6` | Choose and latch an action. |
| `87:D2EB` | `28 D3` | `87` | `87:D328` | `87:D2EA` | Classify one draw. |
| `87:D1B8` | `07 8F 84` | encoded | `84:8F07` | `87:D1B7` | Select a script using byte A. |
| `87:D1F4` | `07 8F 84` | encoded | `84:8F07` | `87:D1F3` | Select a script using byte A. |
| `87:D203` | `07 8F 84` | encoded | `84:8F07` | `87:D202` | Select a script using byte A. |
| `87:D2A7` | `07 8F 84` | encoded | `84:8F07` | `87:D2A6` | Select a script using byte A. |
| `87:D2B4` | `07 8F 84` | encoded | `84:8F07` | `87:D2B3` | Select a script using byte A. |
| `87:D264` | `EA 8E 84` | encoded | `84:8EEA` | `87:D263` | Advance the current script. |
| `87:D283` | `EA 8E 84` | encoded | `84:8EEA` | `87:D282` | Advance the current script. |
| `87:D2BB` | `EA 8E 84` | encoded | `84:8EEA` | `87:D2BA` | Advance the current script. |
| `87:D2D2` | `EA 8E 84` | encoded | `84:8EEA` | `87:D2D1` | Advance the current script. |
| `87:D1D2` | `3E 82 82` | encoded | `82:823E` | `87:D1D1` | Integrate horizontal fixed-point motion. |
| `87:D25D` | `3E 82 82` | encoded | `82:823E` | `87:D25C` | Integrate horizontal fixed-point motion. |
| `87:D27C` | `3E 82 82` | encoded | `82:823E` | `87:D27B` | Integrate horizontal fixed-point motion. |
| `87:D2BF` | `3E 82 82` | encoded | `82:823E` | `87:D2BE` | Integrate horizontal fixed-point motion. |
| `87:D2D6` | `3E 82 82` | encoded | `82:823E` | `87:D2D5` | Integrate horizontal fixed-point motion. |
| `87:D1D6` | `68 D3` | `87` | `87:D368` | `87:D1D5` | Clamp the just-updated integer X and reverse at the edge. |
| `87:D261` | `68 D3` | `87` | `87:D368` | `87:D260` | Clamp the just-updated integer X and reverse at the edge. |
| `87:D280` | `68 D3` | `87` | `87:D368` | `87:D27F` | Clamp the just-updated integer X and reverse at the edge. |
| `87:D2C3` | `68 D3` | `87` | `87:D368` | `87:D2C2` | Clamp the just-updated integer X and reverse at the edge. |
| `87:D2DA` | `68 D3` | `87` | `87:D368` | `87:D2D9` | Clamp the just-updated integer X and reverse at the edge. |
| `87:D32D` | `86 90 84` | encoded | `84:9086` | `87:D32C` | Consume one RNG draw. |
| `87:D355` | `86 90 84` | encoded | `84:9086` | `87:D354` | Consume one RNG draw. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Queue offset four is the third little-endian word in the program-bank directory. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Select an occupied enemy record during the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; The first enemy direct page is $0E68.
80:D505  16   8   TCD               ; Use that record as D for the entire controller.
80:D506  16   8   SEP #$30          ; Force both widths to eight before reading the status.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Ignore only zero status in the ordinary pass.
80:D50C   8   8   JSR $D546         ; Save integer coordinates and dispatch.
80:D50F   8   8   REP #$21          ; The controller may have returned with word indexes. This step uses only A.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228 after fifteen slots.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Snapshot integer positions and select the enemy veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save current integer X at +$22.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save current integer Y at +$24.
80:D550  16   8   SEP #$20          ; Use byte A and X for the flag and ID.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of +$0E before the handler. Lower bits survive.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; ID $4F becomes the even byte displacement $9E.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The program-bank entry at $80F991 addresses the long-call veneer.
```

### 80:FB52

Enter the ID $4F controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB52   8   8   JSL $87D119       ; The long call leaves D on this enemy record.
80:FB56   8   8   RTS               ; Return to the scheduling loop. This instruction is width independent.
```

### 87:D119

Run the current phase before choosing a collision record.

```asm
; Source    M   X   Instruction       Interpretation
87:D119   8   8   LDX $01           ; Phase is an existing byte offset of zero, two or four.
87:D11B   8   8   JSR ($D173,X)     ; Select a bank $87 word at $D173 plus the phase.
87:D11E   8   8   LDA $0F
87:D120   8   8   AND #$10
87:D122   8   8   CMP #$10
87:D124   8   8   BEQ $87:D131      ; Bit 4 takes priority over the remaining hitbox mask.
87:D126   8   8   LDA $0F
87:D128   8   8   AND #$22
87:D12A   8   8   CMP #$22
87:D12C   8   8   BEQ $87:D13B      ; Without bit 4 require both bits 5 and 1 for the centered box.
87:D12E   8   8   JMP $D145         ; All other combinations use the lower box.
```

### 87:D131

Choose the upper contact box.

```asm
; Source    M   X   Instruction       Interpretation
87:D131   8   8   REP #$20
87:D133  16   8   LDA #$D3D9        ; Load a bank $86 offset as a word.
87:D136  16   8   STA $20           ; Replace the slot contact pointer at +$20.
87:D138  16   8   JMP $D14C
```

### 87:D13B

Choose the centered contact box.

```asm
; Source    M   X   Instruction       Interpretation
87:D13B   8   8   REP #$20
87:D13D  16   8   LDA #$D3E3        ; Load a bank $86 offset as a word.
87:D140  16   8   STA $20           ; Replace the slot contact pointer at +$20.
87:D142  16   8   JMP $D14C
```

### 87:D145

Choose the lower contact box.

```asm
; Source    M   X   Instruction       Interpretation
87:D145   8   8   REP #$20
87:D147  16   8   LDA #$D3DE        ; Load a bank $86 offset as a word.
87:D14A  16   8   STA $20           ; Replace the slot contact pointer at +$20.
```

### 87:D14C

Apply contact masks, update queue eligibility, then test retention.

```asm
; Source    M   X   Instruction       Interpretation
87:D14C  16   8   SEP #$20          ; Return to byte A for the script flags.
87:D14E   8   8   LDA $0F
87:D150   8   8   AND #$30
87:D152   8   8   CMP #$30
87:D154   8   8   BEQ $87:D15A      ; Bypass the weapon helper only when both bits 4 and 5 are set.
87:D156   8   8   JSL $849B43       ; The weapon helper can inspect +$0E before its refresh below.
87:D15A   8   8   LDA $0F           ; Read the flags again after any weapon processing.
87:D15C   8   8   AND #$20
87:D15E   8   8   BNE $87:D164      ; Bit 5 suppresses the player contact call independently.
87:D160   8   8   JSL $849B03       ; Call the player contact routine after weapon handling.
87:D164   8   8   JSL $8280B4       ; Test the smaller rectangle and try the queue selected by +$12.
87:D168   8   8   JSL $82806E       ; Test the wider rectangle even when no queue entry was available.
87:D16C   8   8   BCC $87:D172      ; Retain on clear carry. No extra state reset occurs along this branch.
87:D16E   8   8   JSL $828387       ; Rearm a nonzero placement link and release the slot.
```

### 87:D172

Return to the enemy veneer.

```asm
; Source    M   X   Instruction       Interpretation
87:D172   8   8   RTL               ; Retained path widths shown. The release path leaves 16-bit indexes. RTL has no width-sensitive operand.
```

### 87:D179

Initialize the body and choose initial travel from the integer player side.

```asm
; Source    M   X   Instruction       Interpretation
87:D179   8   8   JSL $82827D       ; The common initializer sets phase two, loads actor metadata and clears velocity.
87:D17D   8   8   LDA #$01
87:D17F   8   8   STA $27           ; Set the health byte to one.
87:D181   8   8   STZ $28           ; Override the initial value of three at +$28 with zero.
87:D183   8   8   LDA #$03
87:D185   8   8   STA $26           ; Set contact damage to three.
87:D187   8   8   LDA #$04
87:D189   8   8   STA $12           ; Choose queue byte offset four.
87:D18B   8   8   STZ $29           ; Clear the first local offset.
87:D18D   8   8   STZ $2A           ; Clear the adjacent offset.
87:D18F   8   8   REP #$20
87:D191  16   8   LDA #$D3D9
87:D194  16   8   STA $20           ; Seed the collision pointer. The common tail will select it again from flags.
87:D196  16   8   LDA $0BAD
87:D199  16   8   SEC
87:D19A  16   8   SBC $05
87:D19C  16   8   BCC $87:D1A6      ; A borrow means the unsigned player X is lower. Equality uses positive motion.
87:D19E  16   8   LDA #$00C0
87:D1A1  16   8   STA $1A           ; Store +192 units of 1/256 pixel per update.
87:D1A3  16   8   JMP $D1AB         ; Join at the home-coordinate save.
```

### 87:D1A6

Set negative travel when needed and finish the common initialization.

```asm
; Source    M   X   Instruction       Interpretation
87:D1A6  16   8   LDA #$FF40
87:D1A9  16   8   STA $1A           ; The left branch stores -192 in the signed speed word.
87:D1AB  16   8   LDA $05
87:D1AD  16   8   STA $34           ; Either side saves the integer home X. The fraction is excluded.
87:D1AF  16   8   SEP #$20
87:D1B1   8   8   LDA #$28
87:D1B3   8   8   STA $33           ; Load a forty-update decision countdown.
87:D1B5   8   8   LDA #$03
87:D1B7   8   8   JSL $848F07       ; Select script three without taking a patrol step.
87:D1BB   8   8   LDA #$01
87:D1BD   8   8   STA $0B           ; Overwrite the original subtype byte with one for the first choice distribution.
87:D1BF   8   8   RTS
```

### 87:D1C0

Count patrol updates and act on a decision only at zero.

```asm
; Source    M   X   Instruction       Interpretation
87:D1C0   8   8   DEC $33           ; Predecrement the one-byte countdown.
87:D1C2   8   8   BNE $87:D1D1      ; Until zero, advance X immediately.
87:D1C4   8   8   STZ $36           ; Clear old script and direction bits before deciding.
87:D1C6   8   8   JSR $D2EA         ; Choose skip, short or long and latch the target side on success.
87:D1C9   8   8   CMP #$FF
87:D1CB   8   8   BNE $87:D1D8      ; An accepted decision returns immediately. The old speed remains stored.
87:D1CD   8   8   LDA #$28
87:D1CF   8   8   STA $33           ; A skipped decision reloads forty, then moves on the same update.
87:D1D1   8   8   JSL $82823E       ; Integrate signed horizontal speed into the fractional position.
87:D1D5   8   8   JSR $D368         ; Clamp and turn only after the step.
87:D1D8   8   8   RTS
```

### 87:D1D9

Dispatch one transformation step.

```asm
; Source    M   X   Instruction       Interpretation
87:D1D9   8   8   LDX $02           ; Load the already doubled phase offset.
87:D1DB   8   8   JSR ($D1DF,X)     ; Five two-byte entries occupy $D1DF through $D1E8. There is no local bounds check.
87:D1DE   8   8   RTS
```

### 87:D1E9

Install script two when the low choice bits differ from one.

```asm
; Source    M   X   Instruction       Interpretation
87:D1E9   8   8   LDA $36
87:D1EB   8   8   AND #$03
87:D1ED   8   8   CMP #$01
87:D1EF   8   8   BEQ $87:D200      ; A low pair equal to one chooses the other script.
87:D1F1   8   8   LDA #$02
87:D1F3   8   8   JSL $848F07       ; Start script two.
87:D1F7   8   8   STZ $0B           ; Record form zero.
87:D1F9   8   8   LDA #$02
87:D1FB   8   8   STA $02           ; Set short phase two until the long override is tested.
87:D1FD   8   8   JMP $D20E         ; Apply the saved side without sampling the player again.
```

### 87:D200

Install script one and decode the shared direction bits.

```asm
; Source    M   X   Instruction       Interpretation
87:D200   8   8   LDA #$01
87:D202   8   8   JSL $848F07       ; Start script one.
87:D206   8   8   LDA #$01
87:D208   8   8   STA $0B           ; Record form one.
87:D20A   8   8   LDA #$04
87:D20C   8   8   STA $02           ; Choose short phase four.
87:D20E   8   8   LDA $36
87:D210   8   8   AND #$0C          ; Use only bits 2 and 3 of the decision byte.
87:D212   8   8   CMP #$04
87:D214   8   8   BEQ $87:D220      ; A latched $04 selects positive speed.
87:D216   8   8   REP #$20
87:D218  16   8   LDA #$FF40
87:D21B  16   8   STA $1A           ; Otherwise install -192/256 pixel per update.
87:D21D  16   8   JMP $D22A         ; Continue without integrating the new speed.
```

### 87:D220

Apply the positive latched velocity.

```asm
; Source    M   X   Instruction       Interpretation
87:D220   8   8   REP #$20
87:D222  16   8   LDA #$00C0
87:D225  16   8   STA $1A           ; Store +192/256 pixel per update. This does not toggle the orientation bit.
87:D227  16   8   JMP $D22A         ; Join the long-choice test.
```

### 87:D22A

Override the short subphase for a long choice.

```asm
; Source    M   X   Instruction       Interpretation
87:D22A  16   8   SEP #$20
87:D22C   8   8   LDA $39
87:D22E   8   8   BEQ $87:D257      ; A zero +$39 returns without touching the saved player coordinate.
87:D230   8   8   LDA #$06
87:D232   8   8   STA $02           ; Use phase six for the alternating countdown.
87:D234   8   8   LDA #$80
87:D236   8   8   STA $33           ; The countdown begins at 128.
87:D238   8   8   REP #$20
87:D23A  16   8   LDA $1A
87:D23C  16   8   BMI $87:D247      ; A negative velocity chooses the negative offset.
87:D23E  16   8   LDA #$0020
87:D241  16   8   STA $0004         ; Prepare +32 pixels for the saved target word.
87:D244  16   8   JMP $D24D         ; Apply the selected offset.
```

### 87:D247

Bias the saved player X by 32 pixels along travel.

```asm
; Source    M   X   Instruction       Interpretation
87:D247  16   8   LDA #$FFE0
87:D24A  16   8   STA $0004         ; Prepare -32 in absolute scratch.
87:D24D  16   8   LDA $37           ; Read the player X saved at decision time.
87:D24F  16   8   CLC
87:D250  16   8   ADC $0004
87:D253  16   8   STA $37           ; Store the sum back at +$37. Later local branches never compare against it.
87:D255  16   8   SEP #$20
```

### 87:D257

End transformation setup.

```asm
; Source    M   X   Instruction       Interpretation
87:D257   8   8   RTS               ; The entry update does not integrate X on either path.
```

### 87:D258

Run short subphase 2.

```asm
; Source    M   X   Instruction       Interpretation
87:D258   8   8   LDA $0F
87:D25A   8   8   BMI $87:D26A      ; If bit 7 is already set, leave without a step.
87:D25C   8   8   JSL $82823E       ; Integrate X before changing animation state.
87:D260   8   8   JSR $D368         ; Apply the integer turn limit.
87:D263   8   8   JSL $848EEA       ; Advance the script only after movement.
87:D267   8   8   JMP $D276         ; Return without restarting the timer.
```

### 87:D26A

Complete short subphase 2.

```asm
; Source    M   X   Instruction       Interpretation
87:D26A   8   8   LDA #$02
87:D26C   8   8   STA $01           ; Resume patrol mode.
87:D26E   8   8   LDA #$00
87:D270   8   8   STA $02           ; Clear the transformation phase.
87:D272   8   8   LDA #$28
87:D274   8   8   STA $33           ; Reset the timer to forty. This update includes no movement.
87:D276   8   8   RTS
```

### 87:D277

Run short subphase 4.

```asm
; Source    M   X   Instruction       Interpretation
87:D277   8   8   LDA $0F
87:D279   8   8   BMI $87:D289      ; If bit 7 is already set, leave without a step.
87:D27B   8   8   JSL $82823E       ; Integrate X before changing animation state.
87:D27F   8   8   JSR $D368         ; Apply the integer turn limit.
87:D282   8   8   JSL $848EEA       ; Advance the script only after movement.
87:D286   8   8   JMP $D295         ; Return without restarting the timer.
```

### 87:D289

Complete short subphase 4.

```asm
; Source    M   X   Instruction       Interpretation
87:D289   8   8   LDA #$02
87:D28B   8   8   STA $01           ; Resume patrol mode.
87:D28D   8   8   LDA #$00
87:D28F   8   8   STA $02           ; Clear the transformation phase.
87:D291   8   8   LDA #$28
87:D293   8   8   STA $33           ; Reset the timer to forty. This update includes no movement.
87:D295   8   8   RTS
```

### 87:D296

Count the long phase and select a replacement at a script boundary.

```asm
; Source    M   X   Instruction       Interpretation
87:D296   8   8   DEC $33           ; Decrement before inspecting script flags.
87:D298   8   8   BEQ $87:D2C8      ; At zero go directly to phase eight. This skips script work and motion.
87:D29A   8   8   LDA $0F
87:D29C   8   8   BPL $87:D2BA      ; With bit 7 clear, advance the current script.
87:D29E   8   8   AND #$0F
87:D2A0   8   8   CMP #$01
87:D2A2   8   8   BNE $87:D2AF      ; At a boundary, only a low nibble of one selects script two.
87:D2A4   8   8   LDA #$02
87:D2A6   8   8   JSL $848F07       ; Select script two before the step.
87:D2AA   8   8   STZ $0B           ; Record form zero.
87:D2AC   8   8   JMP $D2BE         ; Proceed directly to the shared motion tail.
```

### 87:D2AF

Restart script one at other long-phase boundaries.

```asm
; Source    M   X   Instruction       Interpretation
87:D2AF   8   8   LDA #$01
87:D2B1   8   8   STA $0B           ; Record form one before installing the new script.
87:D2B3   8   8   JSL $848F07       ; Use one as the script selector.
87:D2B7   8   8   JMP $D2BE         ; Proceed to the same motion tail.
```

### 87:D2BA

Move on the 127 nonzero long-phase updates.

```asm
; Source    M   X   Instruction       Interpretation
87:D2BA   8   8   JSL $848EEA       ; Advance the script on nonterminal ticks.
87:D2BE   8   8   JSL $82823E       ; The two replacement-script paths join here. Motion follows script processing.
87:D2C2   8   8   JSR $D368         ; Apply the usual home-relative turn.
87:D2C5   8   8   JMP $D2CC         ; Leave the countdown active.
```

### 87:D2C8

Stop alternating on the 128th long-phase update.

```asm
; Source    M   X   Instruction       Interpretation
87:D2C8   8   8   LDA #$08
87:D2CA   8   8   STA $02           ; Select phase eight. The current script survives this transition.
87:D2CC   8   8   RTS
```

### 87:D2CD

Finish the outstanding script in phase eight.

```asm
; Source    M   X   Instruction       Interpretation
87:D2CD   8   8   LDA $0F
87:D2CF   8   8   BMI $87:D2DF      ; An existing terminal bit exits before movement.
87:D2D1   8   8   JSL $848EEA       ; Advance the script first. Short phases do this after the clamp.
87:D2D5   8   8   JSL $82823E       ; Take one step even if the advance just set the terminal flag.
87:D2D9   8   8   JSR $D368         ; Reapply the 48-pixel limit.
87:D2DC   8   8   JMP $D2E9         ; Wait for the next update to observe the terminal flag.
```

### 87:D2DF

Return to patrol after the long sequence.

```asm
; Source    M   X   Instruction       Interpretation
87:D2DF   8   8   LDA #$02
87:D2E1   8   8   STA $01           ; Restore primary mode two.
87:D2E3   8   8   STZ $02           ; Reset the subphase.
87:D2E5   8   8   LDA #$28
87:D2E7   8   8   STA $33           ; Start a fresh forty-update interval. Keep the last form latch.
87:D2E9   8   8   RTS
```

### 87:D2EA

Commit a successful transformation and toggle form one to zero.

```asm
; Source    M   X   Instruction       Interpretation
87:D2EA   8   8   JSR $D328         ; Draw once and classify the duration or skip.
87:D2ED   8   8   BNE $87:D327      ; An $FF return leaves patrol active and bypasses the direction latch.
87:D2EF   8   8   LDA #$04
87:D2F1   8   8   STA $01           ; Enter mode four now. Its first dispatch occurs on the next actor update.
87:D2F3   8   8   LDA $0B
87:D2F5   8   8   BEQ $87:D302      ; Form zero uses the other choice.
87:D2F7   8   8   LDA #$02
87:D2F9   8   8   ORA $36
87:D2FB   8   8   STA $36           ; Set bit 1 for script two.
87:D2FD   8   8   STZ $0B           ; Switch the form latch to zero.
87:D2FF   8   8   JMP $D30A         ; Join the integer player comparison.
```

### 87:D302

Toggle form zero to one and latch the player side.

```asm
; Source    M   X   Instruction       Interpretation
87:D302   8   8   LDA #$01
87:D304   8   8   STA $0B           ; Set form one.
87:D306   8   8   ORA $36
87:D308   8   8   STA $36           ; Set bit 0 for script one.
87:D30A   8   8   REP #$20
87:D30C  16   8   LDA $0BAD         ; Read the current player integer X, independently of the optional long target copy.
87:D30F  16   8   SEC
87:D310  16   8   SBC $05
87:D312  16   8   BCC $87:D31F      ; Borrow selects a target strictly to the left. Equal words take the right branch.
87:D314  16   8   SEP #$20
87:D316   8   8   LDA #$04
87:D318   8   8   ORA $36
87:D31A   8   8   STA $36           ; Store $04 together with the script bits.
87:D31C   8   8   JMP $D327         ; The non-$FF combined byte makes the patrol handler return without movement.
```

### 87:D31F

Latch the left side.

```asm
; Source    M   X   Instruction       Interpretation
87:D31F  16   8   SEP #$20
87:D321   8   8   LDA #$08
87:D323   8   8   ORA $36
87:D325   8   8   STA $36           ; Store $08 combined with the script bits.
```

### 87:D327

Return the choice status.

```asm
; Source    M   X   Instruction       Interpretation
87:D327   8   8   RTS               ; The skip branch retains $FF. Accepted paths return $05, $06, $09 or $0A.
```

### 87:D328

Classify a draw for form zero.

```asm
; Source    M   X   Instruction       Interpretation
87:D328   8   8   LDA $0B
87:D32A   8   8   BNE $87:D354      ; Form one has a different distribution.
87:D32C   8   8   JSL $849086       ; Take one draw.
87:D330   8   8   AND #$07          ; Let r be the low three bits of the returned byte.
87:D332   8   8   LSR A
87:D333   8   8   BEQ $87:D34B      ; After one shift, r = 0 or 1 selects short.
87:D335   8   8   LSR A
87:D336   8   8   BEQ $87:D33B      ; After a second shift, r = 2 or 3 selects long.
87:D338   8   8   LDA #$FF          ; Values 4 through 7 skip. This exit does not clear the old long flag.
87:D33A   8   8   RTS
```

### 87:D33B

Prepare a long choice.

```asm
; Source    M   X   Instruction       Interpretation
87:D33B   8   8   LDA #$01
87:D33D   8   8   STA $39           ; Set the duration flag.
87:D33F   8   8   REP #$20
87:D341  16   8   LDA $0BAD
87:D344  16   8   STA $37           ; Save a word copy of player X for the later signed 32-pixel bias.
87:D346  16   8   SEP #$20
87:D348   8   8   JMP $D34D         ; Reset the phase without clearing the long flag.
```

### 87:D34B

Complete a short or long choice.

```asm
; Source    M   X   Instruction       Interpretation
87:D34B   8   8   STZ $39           ; Only short choices clear the duration flag here.
87:D34D   8   8   LDA #$00
87:D34F   8   8   STA $02           ; Accepted choices begin in subphase zero.
87:D351   8   8   LDA #$00          ; Return zero with Z set so the caller commits the transition.
87:D353   8   8   RTS
```

### 87:D354

Classify a draw for form one, including the initial patrol.

```asm
; Source    M   X   Instruction       Interpretation
87:D354   8   8   JSL $849086       ; Draw once using the same RNG routine.
87:D358   8   8   AND #$07
87:D35A   8   8   BEQ $87:D363      ; Only r = 0 skips here.
87:D35C   8   8   LSR A
87:D35D   8   8   LSR A
87:D35E   8   8   BEQ $87:D34B      ; The two shifts select short for r = 1 through 3.
87:D360   8   8   JMP $D33B         ; Values 4 through 7 are long.
```

### 87:D363

Skip from form one.

```asm
; Source    M   X   Instruction       Interpretation
87:D363   8   8   STZ $39           ; Clear the long flag on this skip path.
87:D365   8   8   LDA #$FF          ; Return $FF to continue moving on the decision tick.
87:D367   8   8   RTS
```

### 87:D368

Limit travel using the integer coordinate after motion.

```asm
; Source    M   X   Instruction       Interpretation
87:D368   8   8   REP #$20
87:D36A  16   8   LDA $05
87:D36C  16   8   SEC
87:D36D  16   8   SBC $34           ; Subtract the saved home word from the current integer X.
87:D36F  16   8   STA $0000         ; Preserve the difference in absolute scratch.
87:D372  16   8   LDA #$0030
87:D375  16   8   STA $0002         ; Default to +48. STA and the preceding LDA preserve subtraction carry.
87:D378  16   8   BCS $87:D38A      ; No borrow retains the positive offset.
87:D37A  16   8   LDA $0000
87:D37D  16   8   EOR #$FFFF
87:D380  16   8   INC A
87:D381  16   8   STA $0000         ; On borrow store the two-complement magnitude.
87:D384  16   8   LDA #$FFD0
87:D387  16   8   STA $0002         ; Select -48 as the clamp displacement.
87:D38A  16   8   LDA $0000
87:D38D  16   8   CMP #$0030
87:D390  16   8   BMI $87:D3AC      ; BMI tests the sign of magnitude minus 48. In ordinary patrol range only magnitudes below 48 bypass reversal.
87:D392  16   8   REP #$20
87:D394  16   8   LDA $34
87:D396  16   8   CLC
87:D397  16   8   ADC $0002
87:D39A  16   8   STA $05           ; Clamp the integer coordinate. Byte +$04 keeps its incoming fraction.
87:D39C  16   8   LDA $1A
87:D39E  16   8   EOR #$FFFF
87:D3A1  16   8   INC A
87:D3A2  16   8   STA $1A           ; Negate the signed speed word for the next step.
87:D3A4  16   8   SEP #$20
87:D3A6   8   8   LDA $11
87:D3A8   8   8   EOR #$40
87:D3AA   8   8   STA $11           ; Toggle only bit 6 of the orientation byte.
87:D3AC   8   8   SEP #$20          ; Force M8 on both paths. The bypass can arrive with M16.
87:D3AE   8   8   RTS
```

### 82:827D

Apply the generic actor initialization before the local overrides.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set phase two. The local initialization returns without explicitly writing +$01 again.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Generic +$28 = 3 is cleared by this actor.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Twice ID minus one in the sense 2 * (ID - 1). ID $4F yields byte index $9C.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Under DBR $86 the first byte is at $86A680.
82:828D   8   8   STA $16           ; Store its metadata selector.
82:828F   8   8   LDA $A5E5,X       ; The second byte indexes two runtime byte tables.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Copy the selected $7F8200 table value.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Initialize the flag byte including the orientation bit from $7F8300.
82:829F   8   8   STZ $30           ; Clear the contact delay byte.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear the horizontal speed before local initialization replaces it.
82:82A5  16   8   STZ $1C           ; Zero the next velocity word.
82:82A7  16   8   STZ $1E           ; Clear the following word as well.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:823E

Integrate the low fixed-point word and propagate positive carry.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; Use a word accumulator with carry clear.
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add the signed speed in units of 1/256 pixel.
82:8245  16   8   STA $04           ; Store the fraction and low integer byte together.
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; The sign of the high velocity byte distinguishes a negative step. BIT preserves carry.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00
82:8251   8   8   STA $06           ; Write back the high integer byte plus propagated carry.
82:8253   8   8   PLP               ; Restore the caller status.
```

### 82:8254

Return from nonnegative movement.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Both widths are restored for this caller.
```

### 82:8255

Propagate negative sign extension.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Adding $FF and the low-word carry implements the high byte of a signed step.
82:8259   8   8   STA $06           ; Commit the high integer byte.
82:825B   8   8   PLP               ; Restore caller status.
```

### 82:825C

Return from negative movement.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Resume at the home limit check.
```

### 84:9086

Produce the decision byte from the shared X1 generator.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP
84:9087   8   8   REP #$20
84:9089  16   8   LDA $0BA6         ; Read the 16-bit game seed.
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Add the original seed to its left shift, retaining the low word.
84:9091  16   8   XBA               ; Bring the high product byte into the low accumulator.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Replace the high seed byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add the previous low seed byte with carry clear.
84:909B   8   8   STA $0BA6         ; Replace the low seed byte and leave that byte in A for the caller mask.
84:909E   8   8   PLP               ; Recover the incoming widths.
```

### 84:909F

Return the decision byte.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8   8   RTL               ; Each of the two form branches calls this routine once.
```

### 84:9B43

Check weapon eligibility before the actor refreshes its visibility byte.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Clear the high health bit and store the remaining seven bits.
84:9B4B   8  16   BEQ $84:9B79      ; Zero skips the search.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A nonzero +$30 also bypasses weapon checks.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; A zero +$0E skips the search before the actor reaches $87D164.
84:9B55   8  16   LDX #$1228        ; Otherwise begin the shared weapon scan at $1228. Damage resolution is outside this note.
```

### 84:9B03

Check player contact eligibility.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero health exits the helper.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; The player path also tests the existing +$0E before visibility refresh.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; A nonzero $1F0C blocks further checks.
```

### 82:80B4

Test the smaller queue rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject unsigned marker X minus scroll X plus 32 at or above 320. The accepted offsets are -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; The Y test uses bias 16 and span 256, accepting -16 through 239.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside this smaller area clear +$0E before returning.
82:80D8   8   8   RTL
```

### 82:80D9

Select the queue while inside the smaller rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 even if the selected queue will be full.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; The actor sets +$12 to four on initialization.
82:80E3   8   8   BPL $82:80E7      ; A nonnegative selector is used unchanged. Negative values fall back to ten.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; The word at program-bank table $80EA plus four points to $8135.
```

### 82:8135

Append the direct-page address to the selected queue when space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; Reject a count of 32 or greater without writing or clearing the marker.
82:813C   8   8   ASL A             ; Double the count for the word index.
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC               ; Copy the current enemy direct page into word A.
82:8141  16   8   STA $09E0,X       ; Store that address at $09E0 plus twice the old count.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment the byte count after the store.
82:8149   8   8   RTL
```

### 82:806E

Apply the wider lifetime test.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Relative X outside -64 through 319 leaves carry set and bypasses Y.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Compare biased Y with 352. Relative Y from -64 through 287 retains the slot.
82:808C  16   8   SEP #$20          ; Return to byte A without changing carry.
82:808E   8   8   RTL
```

### 82:8387

Rearm the placement if linked and release the enemy.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read the 16-bit link from +$0C.
82:838D   8  16   BEQ $82:8398      ; A zero link skips the placement write.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select WRAM bank $7E temporarily.
82:8394   8  16   STZ $0000,X       ; Clear the referenced admission byte.
82:8397   8  16   PLB
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear status and mode.
82:839C  16  16   STZ $02           ; Clear the phase and adjacent byte.
82:839E  16  16   STZ $0E           ; Clear +$0E and the adjoining script flag byte.
82:83A0  16  16   SEP #$20          ; Return in byte A with 16-bit indexes.
82:83A2   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X1-RollingGabyoall.md`
- `XSharp.Enemies.X1/Enemies/Functional/RollingGabyoall.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Enemies/RollingGabyoall.cs`
- `XSharp.Tests/X1RollingGabyoallReviewTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x1/x1-proximity.md`

## Open questions

- Static review only. Placement records establish the seven available instances, without measuring admission, concurrent slot pressure or timing in a live stage. The data-bank interpretation assumes the normal X1 DBR $86.
- The functional C# controller has no equivalent of the biased word at +$37. The complete local state machine never reads that word after adjusting it. No gameplay effect from its omission has been established.
- In phase eight the ROM advances the script before moving. The managed code runs Patrol before AdvanceOriginalAnimation in its shared short and finishing path. Those operations may commute. Their order differs, while an observable result remains unproven.
- The module roster and level loader expose an X1 implementation, with a separate legacy fallback when the module declines the placement. No module selection, managed tests, projectile response, weapon damage or visual output was exercised. No child allocation or projectile launch occurs in these actor-specific branches.
