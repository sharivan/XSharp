# X2 — Ordinary Silk Shot, material-dependent dispatch and fragment lifetimes

The ordinary shot for selection 6 enters as ID $09 with parameter zero. Materials 0..4 rewrite it to $09, $18, $1B, $1C or $1E. All five words point to the same bridge. Materials 5 and 6 instead take the energy restoration and cleanup branch. A split reserves up to four independent weapon slots in subtype order 4, 3, 2, 1. Partial allocations survive. A child reads the current material again for the ID but uses the inherited material for motion. Material 3 fragments skip ordinary admission loss, integrate on all 60 countdown ticks and submit only on odd global ticks. The type 2 marker at stage 6 row 103 (4230,944) writes material 4 on the forward crossing and 6 backward. This gives a specific boundary case when spawning and child initialization straddle separate visits. DebrisMaterial.cs implements the selector input. The level research still distinguishes this from full weapon behavior.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current slot direct page | +$00 | 1 | Slot occupancy. Restricted dispatch requires bit 7 to run the handler. | `80:D0A8`, `80:D0CE`, `01:92DC` |
| Current slot direct page | +$01 | 1 | Even phase byte, 0 setup, 2 active, 4/6/8 response and 10 cleanup. Parent and children differ on response. | `01:9188`, `01:91C2`, `01:93CD`, `01:93E0`, `01:950C` |
| Current slot direct page | +$02 | 1 | Parent action offset 0 bounce, 2 split, 4 timed launch, 6 height rule. Child offset is twice inherited material. | `01:9232`, `01:9257`, `01:9274`, `01:940E` |
| Current slot direct page | +$03 | 1 | Even substep for material 3 parent, one-time latch for fragments. | `01:9314`, `01:9349`, `01:9458`, `01:9499` |
| Current slot direct page | +$04 | 3 | Fixed-point X with integer at +$05. The split copies only the integer component. | `01:92F4`, `01:92F6`, `01:94B9`, `01:9490` |
| Current slot direct page | +$07 | 3 | Fixed-point Y with integer at +$08. Positive upward velocity reduces Y. | `01:92F9`, `01:92FB`, `01:9388`, `01:9501` |
| Current slot direct page | +$0A | 1 | Current weapon ID rewritten on parent and child setup. All five primary aliases use the same bridge. | `80:D100`, `01:91E8`, `01:92E1`, `01:93F5` |
| Current slot direct page | +$0B | 1 | Zero selects the main shot, 1..4 distinguish children. Its parity also indexes the initial child sequence. | `01:9181`, `01:92E5`, `01:9406`, `01:9472` |
| Current slot direct page | +$0E | 1 | Prior camera flags after the dispatcher clears bit 7. A zero result has different effects on parent, ordinary child and material 3 child. | `80:D0FE`, `01:926B`, `01:9428` |
| Current slot direct page | +$11 | 1 | Direction bit 6 inherited from the player. The 16-bit BIT at +$10 reads it as V. | `01:91F7`, `01:9202`, `01:92EF`, `01:9359` |
| Current slot direct page | +$1A | 2 | Signed VX in 1/256 pixel units. Primary starts at +/-512. Fragments can negate it independently. | `01:9209`, `01:9333`, `01:9469`, `01:951A` |
| Current slot direct page | +$1C | 2 | Signed upward VY. Primary starts at 768. Timed fragments start between -511 and -256. | `01:920E`, `01:92BC`, `01:946E`, `01:94E2` |
| Current slot direct page | +$1E | 2 | Vertical then horizontal acceleration magnitudes. Material 3 installs 32 and 64, later clears the horizontal byte. | `01:924A`, `01:924C`, `01:933A`, `01:9356` |
| Current slot direct page | +$20 | 2 | Contact descriptor pointer under DB $06. Zero offsets with half extents eight on the primary or five on the child. | `01:9213`, `01:93FC`, `08:CD62` |
| Current slot direct page | +$2B | 1 | Prior contact mask. Bit 3 cancels VY, bit 2 spends the bounce count. Both low bits can request a split. Refreshed after the action. | `01:9289`, `01:9293`, `01:92C0`, `08:CD73` |
| Current slot direct page | +$30 | 1 | Clear on parent setup and ordinary fragment velocity setup. Child initialization first writes $FF. | `01:91C8`, `01:93E6`, `01:945A` |
| Current slot direct page | +$31 | 2 | Additional near base $9FEF resolved under DB $05 on the lookup path. | `01:9218`, `08:C9C6`, `08:C9DF` |
| Current slot direct page | +$33 | 4 | Two contact coordinate words copied by the independent response service to its effect record. | `08:E181`, `08:E186` |
| Current slot direct page | +$37 | 1 | Material-specific bounce budget, 20-update launch timer or 60-update child lifetime depending on path. | `01:91E1`, `01:9297`, `01:9325`, `01:94E8` |
| Current slot direct page | +$38 | 1 | Snapshot of the original debris selector, copied to every reserved child. Child movement can therefore differ from the material used for its ID. | `01:91D3`, `01:92EA`, `01:940B`, `01:945E` |
| Low WRAM mirror | $0A0D | 1 | Player +$35 active count. Parent increments on firing. Each fragment increments only on initialization. Cleanup decrements separately. | `08:B735`, `01:93EC`, `01:93C6`, `01:919E` |
| Low WRAM mirror | $1F1B | 1 | Checkpoint byte 3 or directed material crossing value. The primary records a snapshot. Child setup reads the live value for remapping only. | `00:9D90`, `01:FE01`, `01:91D0`, `01:93EF` |
| Low WRAM mirror | $1FBE | 2 | Selection-6 energy word. On rejection add the equipment-adjusted amount and set bits 14 and 15. | `08:B8A0`, `01:91AD`, `01:91B7` |
| Low WRAM mirror | $09CC | 1 | Modulo-four auxiliary requests and alternating submission of timed fragments. | `01:943B`, `01:952C` |
| Low WRAM mirror | $1F25 | 1 | Player-weapon pass restriction. A change during visitation can redirect the loop tail. | `80:D0AF`, `80:D0DD` |
| Type 1 auxiliary effect | +$1A | 2 | Owner slot address captured from D by the response service. The four weapon children do not receive this pointer. | `08:E18B`, `08:E18C` |
| ROM bank $06 | $AF61 | 22 | Two rows of eleven byte IDs. Selection 6 uses column 3, yielding $09 or $12. | `08:B90C` |
| ROM bank $06 | $B6DB | 14 | Two initial sequence choices per material, selected by one random bit. | `01:923D` |
| ROM bank $06 | $B6E9 | 7 | Primary decrement bytes for materials 0..4 are 96,64,64,32,64. | `01:9247` |
| ROM bank $06 | $B6F0 | 7 | Setup selectors by material. | `01:9259` |
| ROM bank $06 | $B6F7 | 14 | Two child sequence choices per material indexed by subtype parity. | `01:9417` |
| ROM bank $06 | $B705 | 28 | Seven VX,VY word pairs. The ordinary paths for 0..2 use 1024 on both axes. Material 4 uses 1280. The subtype supplies signs. | `01:9466`, `01:946B` |
| ROM bank $06 | $B721 | 20 | Signed offsets by subtype. Pairs 1..4 are (8,4), (-8,8), (4,-8), (-5,0), plus independent jitter 0..7. | `01:94AF`, `01:94C5` |
| ROM bank $06 | $B735 | 7 | Initial counts 2,3,1,1,127 for materials 0..4. Material 3 normally replaces its value with 20. | `01:91DE` |
| ROM bank $06 | $B73C | 14 | Rebound losses as words. Values for 0..4 are 384,256,512,1280,16. | `01:92B2`, `01:93A9` |
| ROM bank $06 | $B74A | 4 | One of four sequence selectors for the material 3 child. | `01:94F1` |
| ROM bank $06 | $B74E | 5 | Five regular remaps $09,$18,$1B,$1C,$1E. The child indexes with the live material and can read beyond this five-byte set. | `01:91E5`, `01:93F2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F91F` | `86 F9` | `80` | `80:F986` | `80:D104` | Local ID $09 selects this bridge word through the $F90D table. The $80 bank mirrors $00. |
| `80:F987` | `81 91 01` | encoded | `01:9181` | `80:F986` | Call the handler in bank $01 with the active slot as direct page. |
| `80:F93D` | `86 F9` | `80` | `80:F986` | `80:D104` | Local ID $18 selects this bridge word through the $F90D table. The $80 bank mirrors $00. |
| `80:F943` | `86 F9` | `80` | `80:F986` | `80:D104` | Local ID $1B selects this bridge word through the $F90D table. The $80 bank mirrors $00. |
| `80:F945` | `86 F9` | `80` | `80:F986` | `80:D104` | Local ID $1C selects this bridge word through the $F90D table. The $80 bank mirrors $00. |
| `80:F949` | `86 F9` | `80` | `80:F986` | `80:D104` | Local ID $1E selects this bridge word through the $F90D table. The $80 bank mirrors $00. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Dispatch nonempty slots with an integer position snapshot. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Dispatch without replacing +$22 and +$24. |
| `80:D0DA` | `59 D8 00` | encoded | `00:D859` | `80:D0D9` | Use the narrow admission service. |
| `01:9186` | `CD 93` | `01` | `01:93CD` | `01:9185` | Any nonzero value enters the alternate handler in bank $01. |
| `01:918D` | `99 91` | `01` | `01:9199` | `01:918A` | Bank $01 word at byte offset $00. Initialize. |
| `01:918F` | `6B 92` | `01` | `01:926B` | `01:918A` | Bank $01 word at byte offset $02. Advance primary action. |
| `01:9191` | `BC 93` | `01` | `01:93BC` | `01:918A` | Bank $01 word at byte offset $04. Schedule split. |
| `01:9193` | `BC 93` | `01` | `01:93BC` | `01:918A` | Bank $01 word at byte offset $06. Schedule split. |
| `01:9195` | `BC 93` | `01` | `01:93BC` | `01:918A` | Bank $01 word at byte offset $08. Schedule split. |
| `01:9197` | `C6 93` | `01` | `01:93C6` | `01:918A` | Bank $01 word at byte offset $0A. Release weapon count and slot. |
| `01:91AA` | `BA E2 08` | encoded | `08:E2BA` | `01:91A9` | Adjust the temporary value through the shared service. |
| `01:91BD` | `67 DB 00` | encoded | `00:DB67` | `01:91BC` | Tail-clear this slot including +$2C. |
| `01:91CD` | `49 85 00` | encoded | `00:8549` | `01:91CC` | Submit control request $48 before checking materials. |
| `01:91FA` | `2B 89 01` | encoded | `01:892B` | `01:91F9` | Call the shared launch positioning service. |
| `01:9221` | `42 CB 08` | encoded | `08:CB42` | `01:9220` | Draw one random value for the selector low bit. |
| `01:9241` | `90 C6 08` | encoded | `08:C690` | `01:9240` | Initialize family $48. |
| `01:9260` | `00 80 01` | encoded | `01:8000` | `01:925F` | Use X=$30 and Y from the setup table. |
| `01:9264` | `B8 C9 08` | encoded | `08:C9B8` | `01:9263` | Run the shared post-initialization call. |
| `01:9268` | `59 D8 00` | encoded | `00:D859` | `01:9267` | Check the narrow camera bounds. |
| `01:9211` | `CD B6` | `06` | `06:B6CD` | `01:9210` | Primary descriptor under DB $06. Offsets zero and half extents eight. |
| `01:9216` | `EF 9F` | `05` | `05:9FEF` | `01:9215` | Near base consumed at $08:C9DF after installing DB $05. |
| `01:927A` | `5E CD 08` | encoded | `08:CD5E` | `01:9279` | Call the contact service after the selected action. |
| `01:927E` | `59 D8 00` | encoded | `00:D859` | `01:927D` | Refresh narrow camera admission. |
| `01:9281` | `89 92` | `01` | `01:9289` | `01:9276` | Bank $01 word at byte offset $00. Ordinary bounce. |
| `01:9283` | `D1 92` | `01` | `01:92D1` | `01:9276` | Bank $01 word at byte offset $02. Attempt fragments. |
| `01:9285` | `14 93` | `01` | `01:9314` | `01:9276` | Bank $01 word at byte offset $04. Material 3 substeps. |
| `01:9287` | `83 93` | `01` | `01:9383` | `01:9276` | Bank $01 word at byte offset $06. Stage $0E height rule. |
| `01:92C5` | `19 D9 00` | encoded | `00:D919` | `01:92C4` | Otherwise apply acceleration and integrate first. |
| `01:92D7` | `02 DB 00` | encoded | `00:DB02` | `01:92D6` | First free of nine player-weapon slots. Z set means success with X16. |
| `01:930C` | `F0 E0 08` | encoded | `08:E0F0` | `01:930B` | Request the separate effect irrespective of the number allocated. |
| `01:9319` | `1F 93` | `01` | `01:931F` | `01:9316` | Bank $01 word at byte offset $00. Install high horizontal speed. |
| `01:931B` | `3F 93` | `01` | `01:933F` | `01:9316` | Bank $01 word at byte offset $02. Timed movement. |
| `01:931D` | `72 93` | `01` | `01:9372` | `01:9316` | Bank $01 word at byte offset $04. Vertical tail. |
| `01:935E` | `57 D9 00` | encoded | `00:D957` | `01:935D` | Increase VY by 32 and decrease VX by 64. |
| `01:9364` | `74 D9 00` | encoded | `00:D974` | `01:9363` | Increase VY by 32 and VX by 64. |
| `01:9370` | `2C 95` | `01` | `01:952C` | `01:936F` | Continue into the local effect request. |
| `01:9377` | `19 D9 00` | encoded | `00:D919` | `01:9376` | Otherwise continue subtracting 32 per step. |
| `01:93B8` | `19 D9 00` | encoded | `00:D919` | `01:93B7` | Integrate with acceleration. No low-bit test is made in this path. |
| `01:93C3` | `67 E1 08` | encoded | `08:E167` | `01:93C2` | Dispatch through the shared response service. Split is selected for a later update. |
| `01:93CA` | `67 DB 00` | encoded | `00:DB67` | `01:93C9` | Clear the slot via the weapon-specific release. |
| `01:93D2` | `DE 93` | `01` | `01:93DE` | `01:93CF` | Bank $01 word at byte offset $00. Initialize a child. |
| `01:93D4` | `22 94` | `01` | `01:9422` | `01:93CF` | Bank $01 word at byte offset $02. Advance fragment action. |
| `01:93D6` | `0A 95` | `01` | `01:950A` | `01:93CF` | Bank $01 word at byte offset $04. Schedule retirement. |
| `01:93D8` | `0A 95` | `01` | `01:950A` | `01:93CF` | Bank $01 word at byte offset $06. Schedule retirement. |
| `01:93DA` | `0A 95` | `01` | `01:950A` | `01:93CF` | Bank $01 word at byte offset $08. Schedule retirement. |
| `01:93DC` | `C6 93` | `01` | `01:93C6` | `01:93CF` | Bank $01 word at byte offset $0A. Release the same global count. |
| `01:941B` | `90 C6 08` | encoded | `08:C690` | `01:941A` | Initialize the chosen sequence. |
| `01:941F` | `59 D8 00` | encoded | `00:D859` | `01:941E` | Admit the child before its first motion step. |
| `01:93FA` | `D7 B6` | `06` | `06:B6D7` | `01:93F9` | Fragment contact descriptor in DB $06. The parent uses a distinct pointer. |
| `01:9442` | `59 D8 00` | encoded | `00:D859` | `01:9441` | Tail-call the narrow camera service. |
| `01:9446` | `54 94` | `01` | `01:9454` | `01:9432` | Bank $01 word at byte offset $00. Constant velocity, material 0. |
| `01:9448` | `54 94` | `01` | `01:9454` | `01:9432` | Bank $01 word at byte offset $02. Constant velocity, material 1. |
| `01:944A` | `54 94` | `01` | `01:9454` | `01:9432` | Bank $01 word at byte offset $04. Constant velocity, material 2. |
| `01:944C` | `95 94` | `01` | `01:9495` | `01:9432` | Bank $01 word at byte offset $06. Timed downward motion, material 3. |
| `01:944E` | `54 94` | `01` | `01:9454` | `01:9432` | Bank $01 word at byte offset $08. Constant velocity, material 4. |
| `01:9450` | `54 94` | `01` | `01:9454` | `01:9432` | Bank $01 word at byte offset $0A. Shared path at offset ten. |
| `01:9452` | `54 94` | `01` | `01:9454` | `01:9432` | Bank $01 word at byte offset $0C. Shared path at offset twelve. |
| `01:9479` | `83 94` | `01` | `01:9483` | `01:9476` | Bank $01 word at byte offset $00. No sign change. Parent supplies nonzero parameters. |
| `01:947B` | `83 94` | `01` | `01:9483` | `01:9476` | Bank $01 word at byte offset $02. Keep both positive. |
| `01:947D` | `84 94` | `01` | `01:9484` | `01:9476` | Bank $01 word at byte offset $04. Negate VX. |
| `01:947F` | `87 94` | `01` | `01:9487` | `01:9476` | Bank $01 word at byte offset $06. Negate upward VY. |
| `01:9481` | `8A 94` | `01` | `01:948A` | `01:9476` | Bank $01 word at byte offset $08. Negate both. |
| `01:9485` | `12 95` | `01` | `01:9512` | `01:9484` | Negate VX and return to the action caller. |
| `01:9488` | `1F 95` | `01` | `01:951F` | `01:9487` | Negate upward VY. |
| `01:948B` | `12 95` | `01` | `01:9512` | `01:948A` | Negate VX first. |
| `01:948E` | `1F 95` | `01` | `01:951F` | `01:948D` | Then negate VY. |
| `01:9491` | `AF D9 00` | encoded | `00:D9AF` | `01:9490` | Integrate constant velocities without acceleration. |
| `01:949E` | `42 CB 08` | encoded | `08:CB42` | `01:949D` | First draw supplies X jitter 0..7. |
| `01:94BC` | `42 CB 08` | encoded | `08:CB42` | `01:94BB` | Independently draw Y jitter. |
| `01:94D4` | `42 CB 08` | encoded | `08:CB42` | `01:94D3` | Third draw supplies 0..255. |
| `01:94EB` | `42 CB 08` | encoded | `08:CB42` | `01:94EA` | Fourth draw selects one of four sequence IDs. |
| `01:94F5` | `90 C6 08` | encoded | `08:C690` | `01:94F4` | Replace the original sequence. Motion begins on the next call. |
| `01:9502` | `AF D9 00` | encoded | `00:D9AF` | `01:9501` | Subtract the negative VY from the position, moving downward. |
| `01:9506` | `73 C6 08` | encoded | `08:C673` | `01:9505` | Advance the sequence before returning to parity-based admission. |
| `01:950F` | `67 E1 08` | encoded | `08:E167` | `01:950E` | Request the shared auxiliary effect. |
| `01:9534` | `B1 DA 00` | encoded | `00:DAB1` | `01:9533` | Try the independent lower pool. Both outcomes return X16. |
| `01:9549` | `42 CB 08` | encoded | `08:CB42` | `01:9548` | First jitter draw. |
| `01:9556` | `42 CB 08` | encoded | `08:CB42` | `01:9555` | Second jitter draw. |
| `08:E16D` | `97 DA 00` | encoded | `00:DA97` | `08:E16C` | Try a type 1 allocation. X returns wide. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | Call the first contact routine. |
| `08:CD79` | `8D CD` | `08` | `08:CD8D` | `08:CD78` | Call its companion. |
| `01:FDF7` | `88 FD` | `01` | `01:FD88` | `01:FDF6` | Extract the parameter high nibble. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F986

Bank-local bridge to the common controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F986   8   8   JSL $019181       ; Call the handler in bank $01 with the active slot as direct page.
80:F98A   8   8   RTS               ; Return from the local bridge after the long call.
```

### 80:D0A0

Ordinary player-weapon pass over nine records.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Begin at $10D8.
80:D0A5  16   8   TCD               ; The slot becomes D.
80:D0A6  16   8   SEP #$30          ; Byte sizes on entry to dispatch.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; Dispatch nonempty slots with an integer position snapshot.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A change to $1F25 selects the restricted continuation.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Stop before $1318.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted pass dispatches only negative headers.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Positive slots skip physics.
80:D0D0   8   8   JSR $D0FA         ; Dispatch without replacing +$22 and +$24.
80:D0D3   8   8   BRA $80:D0DD      ; Join the restricted tail.
```

### 80:D0D5

Conditional camera resubmission and pass switch.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; A previously admitted positive slot can still be resubmitted.
80:D0D9   8   8   JSL $00D859       ; Use the narrow admission service.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; A clear gate returns to the ordinary continuation.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Re-read the local ID every eligible visit. Five directory words share the same bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Store integer X before movement.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Store integer Y before movement.
80:D0FA  16   8   SEP #$20          ; Restricted entry starts here.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear the previous admission sign bit.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A             ; Double the local ID in byte mode.
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Program-bank word table at $F90D. Each alias routes through $80:F986.
```

### 01:9181

Select the controller from the current parameter before reading the phase.

```asm
; Source    M   X   Instruction       Interpretation
01:9181   8   8   LDA $0B           ; ID aliases share this test.
01:9183   8   8   BEQ $01:9188      ; Zero uses the primary path.
01:9185   8   8   JMP $93CD         ; Any nonzero value enters the alternate handler in bank $01.
```

### 01:9188

Primary phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:9188   8   8   LDX $01           ; Read an even offset in bytes.
01:918A   8   8   JMP ($918D,X)     ; The six-word table follows the instruction.
```

### 01:9199

Reject on player state or excluded material.

```asm
; Source    M   X   Instruction       Interpretation
01:9199   8   8   LDA $0A61
01:919C   8   8   BEQ $01:91C0      ; Zero enters normal initialization.
01:919E   8   8   DEC $0A0D         ; Decrement the active count even when a later material comparison redirected here.
01:91A1   8   8   REP #$20
01:91A3  16   8   LDA $AF2E         ; Read the $0100 word in DB $06.
01:91A6  16   8   STA $0000
01:91A9  16   8   JSL $08E2BA       ; Adjust the temporary value through the shared service.
01:91AD  16   8   LDA $1FBE
01:91B0  16   8   CLC
01:91B1  16   8   ADC $0000
01:91B4  16   8   ORA #$C000
01:91B7  16   8   STA $1FBE         ; Update the energy word after setting bits 14 and 15.
01:91BA  16   8   SEP #$20
01:91BC   8   8   JML $00DB67       ; Tail-clear this slot including +$2C.
```

### 01:91C0

Initialize normal Silk Shot for the current debris material.

```asm
; Source    M   X   Instruction       Interpretation
01:91C0   8   8   LDA #$02
01:91C2   8   8   STA $01           ; Set phase 2. No immediate motion update.
01:91C4   8   8   LDA #$FF
01:91C6   8   8   STA $10
01:91C8   8   8   STZ $30           ; Clear +$30.
01:91CA   8   8   LDA #$48
01:91CC   8   8   JSL $008549       ; Submit control request $48 before checking materials.
01:91D0   8   8   LDA $1F1B
01:91D3   8   8   STA $38           ; Snapshot the live selector in +$38.
01:91D5   8   8   CMP #$05
01:91D7   8   8   BEQ $01:919E      ; Materials 5 and 6 return through the rejection path.
01:91D9   8   8   CMP #$06
01:91DB   8   8   BEQ $01:919E
01:91DD   8   8   TAX
01:91DE   8   8   LDA $B735,X       ; Read a material-local count.
01:91E1   8   8   STA $37
01:91E3   8   8   LDX $38
01:91E5   8   8   LDA $B74E,X       ; Index the ID remap by the saved material.
01:91E8   8   8   STA $0A           ; Future dispatch uses the new ID. Five valid records all point back to this handler.
01:91EA   8   8   STZ $18
01:91EC   8   8   STZ $12
01:91EE   8   8   STZ $2B           ; First contact byte starts clear.
01:91F0   8   8   LDA $09E9
01:91F3   8   8   AND #$70
01:91F5   8   8   ORA #$06
01:91F7   8   8   STA $11           ; Copy player bits 4..6 with low bits $06.
01:91F9   8   8   JSL $01892B       ; Call the shared launch positioning service.
01:91FD   8   8   REP #$20
01:91FF  16   8   LDA #$0200
01:9202  16   8   BIT $10           ; Word BIT sees bit 6 of +$11 as V.
01:9204  16   8   BVS $01:9209
01:9206  16   8   LDA #$FE00
01:9209  16   8   STA $1A           ; Initial VX is +512 or -512.
01:920B  16   8   LDA #$0300
01:920E  16   8   STA $1C           ; Initial upward velocity is 768.
01:9210  16   8   LDA #$B6CD
01:9213  16   8   STA $20           ; Set the primary contact descriptor pointer.
01:9215  16   8   LDA #$9FEF
01:9218  16   8   STA $31           ; Store a separate near base at +$31. Its consumer selects DB $05.
01:921A  16   8   SEP #$20
01:921C   8   8   LDA #$48
01:921E   8   8   STA $16
01:9220   8   8   JSL $08CB42       ; Draw one random value for the selector low bit.
01:9224   8   8   AND #$01
01:9226   8   8   STA $0000
01:9229   8   8   LDA $1F1B
01:922C   8   8   CMP #$03
01:922E   8   8   BNE $01:9234
01:9230   8   8   LDA #$04
01:9232   8   8   STA $02           ; Material 3 selects action 4.
01:9234   8   8   LDA $1F1B
01:9237   8   8   ASL A
01:9238   8   8   CLC
01:9239   8   8   ADC $0000
01:923C   8   8   TAX
01:923D   8   8   LDA $B6DB,X       ; Read the sequence selector at twice current material plus the random bit.
01:9240   8   8   JSL $08C690       ; Initialize family $48.
01:9244   8   8   LDX $1F1B
01:9247   8   8   LDA $B6E9,X       ; Read vertical decrement indexed by the live material.
01:924A   8   8   STA $1E
01:924C   8   8   STZ $1F           ; Zero the horizontal acceleration byte.
01:924E   8   8   LDA $1FAD
01:9251   8   8   CMP #$0E
01:9253   8   8   BNE $01:9259
01:9255   8   8   LDA #$06
01:9257   8   8   STA $02           ; Stage $0E overrides action with 6, including the earlier material-3 choice.
01:9259   8   8   LDA $B6F0,X       ; Read the material setup selector.
01:925C   8   8   TAY
01:925D   8   8   LDX #$30
01:925F   8   8   JSL $018000       ; Use X=$30 and Y from the setup table.
01:9263   8   8   JSL $08C9B8       ; Run the shared post-initialization call.
01:9267   8   8   JML $00D859       ; Check the narrow camera bounds.
```

### 01:926B

Primary admission loss skips this update.

```asm
; Source    M   X   Instruction       Interpretation
01:926B   8   8   LDA $0E
01:926D   8   8   BNE $01:9274      ; Continue if any low admission bit survives the pre-dispatch clear.
01:926F   8   8   LDA #$0A
01:9271   8   8   STA $01           ; Otherwise select phase $0A and return. No action or split is run now.
01:9273   8   8   RTL
```

### 01:9274

Run the action before the common post-motion checks.

```asm
; Source    M   X   Instruction       Interpretation
01:9274   8   8   LDX $02
01:9276   8   8   JSR ($9281,X)     ; Call through four near words indexed by +$02.
01:9279   8   8   JSL $08CD5E       ; Call the contact service after the selected action.
01:927D   8   8   JML $00D859       ; Refresh narrow camera admission.
```

### 01:9289

Consume the contact flags present at action entry.

```asm
; Source    M   X   Instruction       Interpretation
01:9289   8   8   LDA $2B
01:928B   8   8   BIT #$08
01:928D   8   8   BEQ $01:9293      ; Bit 3 clears both vertical speed bytes without replacing A.
01:928F   8   8   STZ $1C
01:9291   8   8   STZ $1D
01:9293   8   8   BIT #$04
01:9295   8   8   BEQ $01:92C0      ; Without bit 2, test low contact bits directly.
01:9297   8   8   DEC $37           ; With bit 2, decrement the material budget.
01:9299   8   8   BNE $01:92A2
01:929B   8   8   LDA #$02
01:929D   8   8   STA $02           ; Zero budget selects split action 2 and clears the substep.
01:929F   8   8   STZ $03
01:92A1   8   8   RTS
```

### 01:92A2

Apply rebound loss, then test the live accumulator.

```asm
; Source    M   X   Instruction       Interpretation
01:92A2   8   8   REP #$20
01:92A4  16   8   LDA $38
01:92A6  16   8   AND #$00FF
01:92A9  16   8   ASL A             ; Double the saved material for a word lookup.
01:92AA  16   8   TAX
01:92AB  16   8   LDA $1C
01:92AD  16   8   EOR #$FFFF
01:92B0  16   8   INC A             ; Negate upward velocity.
01:92B1  16   8   SEC
01:92B2  16   8   SBC $B73C,X       ; Subtract the unsigned material loss from the negation.
01:92B5  16   8   BEQ $01:92B9
01:92B7  16   8   BPL $01:92BC
01:92B9  16   8   LDA #$0100        ; Nonpositive results become $0100.
01:92BC  16   8   STA $1C           ; Keep the result in A when writing VY.
01:92BE  16   8   SEP #$20
01:92C0   8   8   BIT #$03          ; BIT tests the low byte of the rebound on this path. Only the direct branch from $9295 still tests contact flags.
01:92C2   8   8   BNE $01:929B      ; Either low bit selects splitting, with no gravity step on that branch.
01:92C4   8   8   JSL $00D919       ; Otherwise apply acceleration and integrate first.
01:92C8   8   8   LDA #$F8
01:92CA   8   8   CMP $1D
01:92CC   8   8   BMI $01:92D0
01:92CE   8   8   STA $1D           ; Clamp the high byte to $F8 when the preceding CMP result is nonnegative. Preserve the low byte.
01:92D0   8   8   RTS
```

### 01:92D1

Reserve up to four additional slots with no rollback.

```asm
; Source    M   X   Instruction       Interpretation
01:92D1   8   8   REP #$10
01:92D3   8  16   LDY #$0004        ; Start with subtype 4 and count down to 1.
01:92D6   8  16   JSL $00DB02       ; First free of nine player-weapon slots. Z set means success with X16.
01:92DA   8  16   BNE $01:9303      ; Stop on the first failed allocation. Retain earlier children.
01:92DC   8  16   INC $0000,X       ; Activate the chosen record.
01:92DF   8  16   LDA #$09
01:92E1   8  16   STA $000A,X       ; Every child starts with local ID 9.
01:92E4   8  16   TYA
01:92E5   8  16   STA $000B,X       ; A nonzero subtype distinguishes the child at $9181.
01:92E8   8  16   LDA $38
01:92EA   8  16   STA $0038,X       ; Copy the original material, not the current global.
01:92ED   8  16   LDA $11
01:92EF   8  16   STA $0011,X       ; Copy attributes from this shot.
01:92F2   8  16   REP #$20
01:92F4  16  16   LDA $05
01:92F6  16  16   STA $0005,X       ; Copy only the integer X word.
01:92F9  16  16   LDA $08
01:92FB  16  16   STA $0008,X       ; Copy integer Y. There is no owner pointer here.
01:92FE  16  16   SEP #$20
01:9300   8  16   DEY
01:9301   8  16   BNE $01:92D6      ; Loop through subtype 1.
01:9303   8  16   SEP #$10          ; Both exits narrow X and Y.
01:9305   8   8   LDA $38
01:9307   8   8   CMP #$03
01:9309   8   8   BEQ $01:930F      ; Original material 3 skips the extra service.
01:930B   8   8   JSL $08E0F0       ; Request the separate effect irrespective of the number allocated.
01:930F   8   8   LDA #$0A
01:9311   8   8   STA $01           ; Select parent cleanup even after complete allocation failure.
01:9313   8   8   RTS
```

### 01:9314

Material 3 uses three substeps.

```asm
; Source    M   X   Instruction       Interpretation
01:9314   8   8   LDX $03
01:9316   8   8   JMP ($9319,X)     ; Jump through byte offsets 0, 2 and 4.
```

### 01:931F

Configure the material 3 launch without moving yet.

```asm
; Source    M   X   Instruction       Interpretation
01:931F   8   8   LDA #$02
01:9321   8   8   STA $03           ; Select substep 2.
01:9323   8   8   LDA #$14
01:9325   8   8   STA $37           ; Seed 20.
01:9327   8   8   REP #$20
01:9329  16   8   LDA #$0500
01:932C  16   8   BIT $10
01:932E  16   8   BVS $01:9333
01:9330  16   8   LDA #$FB00
01:9333  16   8   STA $1A           ; Set VX to plus or minus 1280.
01:9335  16   8   STZ $1C           ; Zero VY.
01:9337  16   8   LDA #$4020
01:933A  16   8   STA $1E           ; Set vertical byte $20 and horizontal byte $40.
01:933C  16   8   SEP #$20
01:933E   8   8   RTS
```

### 01:933F

Contact or expiry stops horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
01:933F   8   8   LDA $2B
01:9341   8   8   BNE $01:9347      ; Any nonzero entry contact bypasses the decrement.
01:9343   8   8   DEC $37
01:9345   8   8   BNE $01:9359      ; With no contact, only remainders 19 through 1 take the timed motion path.
01:9347   8   8   LDA #$04
01:9349   8   8   STA $03           ; Enter substep 4.
01:934B   8   8   REP #$20
01:934D  16   8   STZ $1A           ; Stop X.
01:934F  16   8   LDA #$0100
01:9352  16   8   STA $1C           ; Set VY to +256.
01:9354  16   8   SEP #$20
01:9356   8   8   STZ $1F           ; Remove horizontal acceleration.
01:9358   8   8   RTS
```

### 01:9359

Positive-facing timed movement.

```asm
; Source    M   X   Instruction       Interpretation
01:9359   8   8   BIT $11
01:935B   8   8   BVC $01:9363      ; Use attribute bit 6.
01:935D   8   8   JSL $00D957       ; Increase VY by 32 and decrease VX by 64.
01:9361   8   8   BRA $01:9367      ; Join the speed test.
```

### 01:9363

Opposite-facing movement and common continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:9363   8   8   JSL $00D974       ; Increase VY by 32 and VX by 64.
01:9367   8   8   LDA #$03
01:9369   8   8   CMP $1D
01:936B   8   8   BPL $01:936F
01:936D   8   8   STA $1D           ; Cap only VY high at 3 for the ordinary positive range.
01:936F   8   8   JMP $952C         ; Continue into the local effect request.
```

### 01:9372

Finish the material 3 vertical tail.

```asm
; Source    M   X   Instruction       Interpretation
01:9372   8   8   LDA $2B
01:9374   8   8   BNE $01:937E      ; Any contact selects split.
01:9376   8   8   JSL $00D919       ; Otherwise continue subtracting 32 per step.
01:937A   8   8   LDA $1D
01:937C   8   8   BPL $01:9382      ; A zero vertical velocity still returns. The first negative step selects split.
01:937E   8   8   LDA #$02
01:9380   8   8   STA $02
01:9382   8   8   RTS
```

### 01:9383

Stage $0E uses Y rather than contact bits.

```asm
; Source    M   X   Instruction       Interpretation
01:9383   8   8   REP #$20
01:9385  16   8   LDA #$00A8
01:9388  16   8   CMP $08
01:938A  16   8   SEP #$20
01:938C   8   8   BCS $01:93B7      ; Y at most 168 skips the rebound test.
01:938E   8   8   DEC $37           ; Above that integer Y value spend one count each visit.
01:9390   8   8   BNE $01:9399
01:9392   8   8   LDA #$02
01:9394   8   8   STA $02           ; Select split when the count expires.
01:9396   8   8   STZ $03
01:9398   8   8   RTS
```

### 01:9399

Stage-specific rebound with the same loss table.

```asm
; Source    M   X   Instruction       Interpretation
01:9399   8   8   REP #$20
01:939B  16   8   LDA $38
01:939D  16   8   AND #$00FF
01:93A0  16   8   ASL A
01:93A1  16   8   TAX
01:93A2  16   8   LDA $1C
01:93A4  16   8   EOR #$FFFF
01:93A7  16   8   INC A
01:93A8  16   8   SEC
01:93A9  16   8   SBC $B73C,X       ; Use the original material to reduce negated VY.
01:93AC  16   8   BEQ $01:93B0
01:93AE  16   8   BPL $01:93B3
01:93B0  16   8   LDA #$0100        ; Clamp nonpositive rebound to +256.
01:93B3  16   8   STA $1C
01:93B5  16   8   SEP #$20
01:93B7   8   8   JSL $00D919       ; Integrate with acceleration. No low-bit test is made in this path.
01:93BB   8   8   RTS
```

### 01:93BC

Primary phases 4, 6 and 8 converge.

```asm
; Source    M   X   Instruction       Interpretation
01:93BC   8   8   LDA #$02
01:93BE   8   8   STA $01           ; Set both phase and action to 2.
01:93C0   8   8   STA $02
01:93C2   8   8   JML $08E167       ; Dispatch through the shared response service. Split is selected for a later update.
```

### 01:93C6

Primary and child cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:93C6   8   8   DEC $0A0D         ; Decrement the shared count.
01:93C9   8   8   JML $00DB67       ; Clear the slot via the weapon-specific release.
```

### 01:93CD

Nonzero parameter uses a second phase table.

```asm
; Source    M   X   Instruction       Interpretation
01:93CD   8   8   LDX $01
01:93CF   8   8   JMP ($93D2,X)     ; The phase offsets match the parent, with different response handling.
```

### 01:93DE

Initialize a child. Current and inherited materials serve different purposes.

```asm
; Source    M   X   Instruction       Interpretation
01:93DE   8   8   LDA #$02
01:93E0   8   8   STA $01           ; Set phase 2.
01:93E2   8   8   LDA #$FF
01:93E4   8   8   STA $10
01:93E6   8   8   STA $30           ; Start with +$30 equal to $FF.
01:93E8   8   8   STZ $18
01:93EA   8   8   STZ $12
01:93EC   8   8   INC $0A0D         ; Only now increment the active count for this child.
01:93EF   8   8   LDX $1F1B         ; Read the live material. This value is not copied over +$38.
01:93F2   8   8   LDA $B74E,X       ; Remap the local ID through the live table without the parent's 5/6 veto.
01:93F5   8   8   STA $0A
01:93F7   8   8   REP #$20
01:93F9  16   8   LDA #$B6D7
01:93FC  16   8   STA $20           ; Use the smaller descriptor with half extents 5.
01:93FE  16   8   SEP #$20
01:9400   8   8   LDA #$48
01:9402   8   8   STA $16
01:9404   8   8   LDA $0B
01:9406   8   8   AND #$01          ; Keep subtype parity.
01:9408   8   8   STA $0000
01:940B   8   8   LDA $38           ; Read the parent's material.
01:940D   8   8   ASL A
01:940E   8   8   STA $02           ; Double the inherited selector to form the action offset.
01:9410   8   8   STZ $03
01:9412   8   8   CLC
01:9413   8   8   ADC $0000
01:9416   8   8   TAX
01:9417   8   8   LDA $B6F7,X       ; Index by twice inherited material plus subtype parity.
01:941A   8   8   JSL $08C690       ; Initialize the chosen sequence.
01:941E   8   8   JML $00D859       ; Admit the child before its first motion step.
```

### 01:9422

Check child admission without bypassing its action.

```asm
; Source    M   X   Instruction       Interpretation
01:9422   8   8   LDA $02
01:9424   8   8   CMP #$06
01:9426   8   8   BEQ $01:9430      ; Action 6 ignores a previous camera miss.
01:9428   8   8   LDA $0E
01:942A   8   8   BNE $01:9430
01:942C   8   8   LDA #$0A
01:942E   8   8   STA $01           ; Other children select cleanup on a miss. This call still runs their action.
01:9430   8   8   LDX $02
01:9432   8   8   JSR ($9446,X)     ; Seven near table entries. Only action 6 takes a distinct branch.
01:9435   8   8   LDA $02
01:9437   8   8   CMP #$06
01:9439   8   8   BNE $01:9441      ; Ordinary fragments call the camera service each update.
01:943B   8   8   LDA $09CC
01:943E   8   8   LSR A             ; For action 6 send the global counter's low bit to carry.
01:943F   8   8   BCC $01:9445      ; Even ticks skip admission.
01:9441   8   8   JML $00D859       ; Tail-call the narrow camera service.
```

### 01:9445

Skip queue submission.

```asm
; Source    M   X   Instruction       Interpretation
01:9445   8   8   RTL               ; The action has already executed on this tick.
```

### 01:9454

Install a two-axis velocity and choose its signs.

```asm
; Source    M   X   Instruction       Interpretation
01:9454   8   8   LDX $03
01:9456   8   8   BNE $01:9490      ; Established children proceed directly to integration.
01:9458   8   8   INC $03
01:945A   8   8   STZ $30           ; Clear +$30 only in the ordinary motion branch.
01:945C   8   8   REP #$20
01:945E  16   8   LDA $38
01:9460  16   8   AND #$00FF
01:9463  16   8   ASL A
01:9464  16   8   ASL A             ; Use four times the inherited material for the pair.
01:9465  16   8   TAX
01:9466  16   8   LDA $B705,X       ; Read the X component.
01:9469  16   8   STA $1A
01:946B  16   8   LDA $B707,X       ; Read the upward component.
01:946E  16   8   STA $1C
01:9470  16   8   SEP #$20
01:9472   8   8   LDA $0B
01:9474   8   8   ASL A             ; Double the full subtype with byte precision.
01:9475   8   8   TAX
01:9476   8   8   JMP ($9479,X)     ; The five words implement the four sign combinations plus a zero entry.
```

### 01:9483

Keep both signs.

```asm
; Source    M   X   Instruction       Interpretation
01:9483   8   8   RTS               ; No integration on the setup call.
```

### 01:9484

Reverse X only.

```asm
; Source    M   X   Instruction       Interpretation
01:9484   8   8   JMP $9512         ; Negate VX and return to the action caller.
```

### 01:9487

Reverse Y only.

```asm
; Source    M   X   Instruction       Interpretation
01:9487   8   8   JMP $951F         ; Negate upward VY.
```

### 01:948A

Reverse both axes.

```asm
; Source    M   X   Instruction       Interpretation
01:948A   8   8   JSR $9512         ; Negate VX first.
01:948D   8   8   JMP $951F         ; Then negate VY.
```

### 01:9490

Established ordinary fragment motion.

```asm
; Source    M   X   Instruction       Interpretation
01:9490   8   8   JSL $00D9AF       ; Integrate constant velocities without acceleration.
01:9494   8   8   RTS
```

### 01:9495

Material 3 fragments randomize the origin and downward speed.

```asm
; Source    M   X   Instruction       Interpretation
01:9495   8   8   LDX $03
01:9497   8   8   BNE $01:94F9      ; Only the setup call consumes the four random draws.
01:9499   8   8   INC $03
01:949B   8   8   REP #$20
01:949D  16   8   JSL $08CB42       ; First draw supplies X jitter 0..7.
01:94A1  16   8   AND #$0007
01:94A4  16   8   STA $0000
01:94A7  16   8   LDA $0B
01:94A9  16   8   AND #$00FF
01:94AC  16   8   ASL A
01:94AD  16   8   ASL A
01:94AE  16   8   TAX
01:94AF  16   8   LDA $B721,X       ; Use subtype times four as a signed offset pair index.
01:94B2  16   8   CLC
01:94B3  16   8   ADC $05
01:94B5  16   8   CLC
01:94B6  16   8   ADC $0000
01:94B9  16   8   STA $05           ; Adjust integer X.
01:94BB  16   8   JSL $08CB42       ; Independently draw Y jitter.
01:94BF  16   8   AND #$0007
01:94C2  16   8   STA $0000
01:94C5  16   8   LDA $B723,X
01:94C8  16   8   CLC
01:94C9  16   8   ADC $08
01:94CB  16   8   CLC
01:94CC  16   8   ADC $0000
01:94CF  16   8   STA $08           ; Adjust integer Y.
01:94D1  16   8   STZ $1A           ; No horizontal motion.
01:94D3  16   8   JSL $08CB42       ; Third draw supplies 0..255.
01:94D7  16   8   AND #$00FF
01:94DA  16   8   CLC
01:94DB  16   8   ADC #$0100
01:94DE  16   8   EOR #$FFFF
01:94E1  16   8   INC A
01:94E2  16   8   STA $1C           ; Store negative (256 plus the draw) in the upward velocity word.
01:94E4  16   8   SEP #$20
01:94E6   8   8   LDA #$3C
01:94E8   8   8   STA $37           ; Seed a 60-update countdown.
01:94EA   8   8   JSL $08CB42       ; Fourth draw selects one of four sequence IDs.
01:94EE   8   8   AND #$03
01:94F0   8   8   TAX
01:94F1   8   8   LDA $B74A,X
01:94F4   8   8   JSL $08C690       ; Replace the original sequence. Motion begins on the next call.
01:94F8   8   8   RTS
```

### 01:94F9

Integrate all sixty updates, including the one that schedules retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:94F9   8   8   DEC $37
01:94FB   8   8   BNE $01:9501      ; A nonzero remainder holds phase 2.
01:94FD   8   8   LDA #$0A
01:94FF   8   8   STA $01           ; Zero selects $0A for the next visit.
01:9501   8   8   JSL $00D9AF       ; Subtract the negative VY from the position, moving downward.
01:9505   8   8   JSL $08C673       ; Advance the sequence before returning to parity-based admission.
01:9509   8   8   RTS
```

### 01:950A

Child response goes to retirement instead of splitting.

```asm
; Source    M   X   Instruction       Interpretation
01:950A   8   8   LDA #$0A
01:950C   8   8   STA $01           ; Schedule cleanup.
01:950E   8   8   JML $08E167       ; Request the shared auxiliary effect.
```

### 01:9512

Reverse the horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:9512   8   8   REP #$20
01:9514  16   8   LDA $1A
01:9516  16   8   EOR #$FFFF        ; Complement the 16-bit word.
01:9519  16   8   INC A             ; Increment to finish negation.
01:951A  16   8   STA $1A
01:951C  16   8   SEP #$20
01:951E   8   8   RTS
```

### 01:951F

Reverse the upward velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:951F   8   8   REP #$20
01:9521  16   8   LDA $1C
01:9523  16   8   EOR #$FFFF        ; Complement the 16-bit word.
01:9526  16   8   INC A             ; Increment to finish negation.
01:9527  16   8   STA $1C
01:9529  16   8   SEP #$20
01:952B   8   8   RTS
```

### 01:952C

Request one small effect every fourth eligible global tick.

```asm
; Source    M   X   Instruction       Interpretation
01:952C   8   8   LDA $09CC
01:952F   8   8   AND #$03          ; Use the global counter modulo four.
01:9531   8   8   BNE $01:9564      ; Three of four values skip allocation.
01:9533   8   8   JSL $00DAB1       ; Try the independent lower pool. Both outcomes return X16.
```

### 01:9537

Only a successful request consumes two jitter draws.

```asm
; Source    M   X   Instruction       Interpretation
01:9537   8  16   BNE $01:9562      ; Failure jumps directly to the width restore.
01:9539   8  16   INC $0000,X       ; Activate the auxiliary slot.
01:953C   8  16   LDA #$04
01:953E   8  16   STA $000A,X       ; Local ID 4 belongs to this separate pool.
01:9541   8  16   LDA $11
01:9543   8  16   STA $0011,X       ; Copy the material 3 parent attributes.
01:9546   8  16   REP #$20
01:9548  16  16   JSL $08CB42       ; First jitter draw.
01:954C  16  16   AND #$0007
01:954F  16  16   CLC
01:9550  16  16   ADC $05
01:9552  16  16   STA $0005,X       ; Store integer X plus 0..7.
01:9555  16  16   JSL $08CB42       ; Second jitter draw.
01:9559  16  16   AND #$0007
01:955C  16  16   CLC
01:955D  16  16   ADC $08
01:955F  16  16   STA $0008,X       ; Store integer Y plus 0..7.
01:9562  16  16   SEP #$30          ; Both outcomes restore byte A and byte indexes.
```

### 01:9564

Return to the primary action caller.

```asm
; Source    M   X   Instruction       Interpretation
01:9564   8   8   RTS               ; Also used when no request is due.
```

### 08:E2BA

Apply the same equipment discount to the refund.

```asm
; Source    M   X   Instruction       Interpretation
08:E2BA  16   8   LDA $1FD0
08:E2BD  16   8   AND #$0005        ; Mask the equipment word to bits 0 and 2.
08:E2C0  16   8   CMP #$0005
08:E2C3  16   8   BNE $08:E2C8      ; Require both bits.
08:E2C5  16   8   LSR $0000         ; Halve the $0100 scratch amount to $0080.
08:E2C8  16   8   RTL
```

### 08:E167

Create a response effect outside the player-weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
08:E167   8   8   PHP
08:E168   8   8   SEP #$20
08:E16A   8   8   REP #$10
08:E16C   8  16   JSL $00DA97       ; Try a type 1 allocation. X returns wide.
08:E170   8  16   BNE $08:E18F      ; Failure skips all writes, including the owner pointer.
08:E172   8  16   INC $0000,X
08:E175   8  16   LDA #$09
08:E177   8  16   STA $000A,X       ; Set type 1 ID $09. The local ID matches the parent numerically in some cases.
08:E17A   8  16   LDA #$01
08:E17C   8  16   STA $000B,X       ; Pass parameter 1.
08:E17F   8  16   REP #$20
08:E181  16  16   LDA $33
08:E183  16  16   STA $0005,X       ; Copy contact X from source +$33.
08:E186  16  16   LDA $35
08:E188  16  16   STA $0008,X       ; Copy contact Y from source +$35.
08:E18B  16  16   TDC
08:E18C  16  16   STA $001A,X       ; Store the source slot direct page at effect +$1A.
08:E18F  16  16   PLP               ; Restore the saved caller widths on either path.
```

### 08:E190

Return from the tail service.

```asm
; Source    M   X   Instruction       Interpretation
08:E190   8   8   RTL               ; The original weapon bridge receives control.
```

### 08:CD5E

Refresh contact after the primary action.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; A missing contact descriptor skips the refresh.
08:CD66  16  16   TDC
08:CD67  16  16   TAX               ; Preserve the old slot address in X before D becomes zero.
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00        ; Mask out only the low byte.
08:CD73  16  16   STA $2B,X         ; Clear +$2B after the action has read its prior value.
08:CD75  16  16   JSR $CE4C         ; Call the first contact routine.
08:CD78  16  16   JSR $CD8D         ; Call its companion.
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP               ; Restore both widths.
```

### 08:CD7D

Finish the contact refresh.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; The caller then checks camera bounds.
```

### 00:DB02

Find an unused player-weapon slot for each fragment.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8  16   REP #$30
00:DB04  16  16   LDX #$10D8        ; Scan from $10D8 on each attempt.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; A completely zero header word exits through $00:DAFF with Z set.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Advance by $40 up to but excluding $1318.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; All nine records are occupied. Clear Z and return M8/X16.
00:DB1B   8  16   RTL
```

### 00:DAFF

Allocator success return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while preserving the word X slot address.
00:DB01   8  16   RTL
```

### 00:DB67

Release a player-weapon record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activity and phase.
00:DB6B  16   8   STZ $02           ; Clear action and substep.
00:DB6D  16   8   STZ $0E           ; Clear the admission word.
00:DB6F  16   8   STZ $2C           ; Clear the response word. Position and fractions remain.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D957

Material 3 with bit 6 set.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP
00:D958   8   8   REP #$20
00:D95A  16   8   CLC
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF
00:D960  16   8   ADC $1C
00:D962  16   8   STA $1C           ; Increase upward speed by 32.
00:D964  16   8   SEC
00:D965  16   8   LDA $1F
00:D967  16   8   AND #$00FF
00:D96A  16   8   SBC $1A
00:D96C  16   8   EOR #$FFFF
00:D96F  16   8   INC A
00:D970  16   8   STA $1A           ; Decrease VX by 64.
00:D972  16   8   BRA $00:D9B0      ; Integrate the updated pair through the common tail.
```

### 00:D974

Material 3 with bit 6 clear.

```asm
; Source    M   X   Instruction       Interpretation
00:D974   8   8   PHP
00:D975   8   8   REP #$20
00:D977  16   8   CLC
00:D978  16   8   LDA $1E
00:D97A  16   8   AND #$00FF
00:D97D  16   8   ADC $1C
00:D97F  16   8   STA $1C           ; Increase upward speed by 32.
00:D981  16   8   CLC
00:D982  16   8   LDA $1F
00:D984  16   8   AND #$00FF
00:D987  16   8   ADC $1A
00:D989  16   8   STA $1A           ; Increase VX by 64.
00:D98B  16   8   BRA $00:D9B0      ; Use the same fixed-point integrator.
```

### 00:9D8D

Checkpoint source of the material byte.

```asm
; Source    M   X   Instruction       Interpretation
00:9D8D   8  16   LDA $A4C8,X       ; Read byte 3 of the selected checkpoint from DB $06.
00:9D90   8  16   STA $1F1B         ; Seed the same material selector later read by the shot.
```

### 01:FD88

Extract the backward crossing value.

```asm
; Source    M   X   Instruction       Interpretation
01:FD88   8   8   LDA $0B
01:FD8A   8   8   AND #$F0          ; Mask to the high nibble.
01:FD8C   8   8   LSR A
01:FD8D   8   8   LSR A
01:FD8E   8   8   LSR A
01:FD8F   8   8   LSR A             ; Fourth shift returns the unscaled material.
01:FD90   8   8   RTS
```

### 01:FDF6

Backward crossing of a debris boundary.

```asm
; Source    M   X   Instruction       Interpretation
01:FDF6   8   8   JSR $FD88         ; Extract the parameter high nibble.
01:FDF9   8   8   BRA $01:FE01      ; Join the common store.
```

### 01:FDFD

Forward crossing including equality.

```asm
; Source    M   X   Instruction       Interpretation
01:FDFD   8   8   LDA $0B
01:FDFF   8   8   AND #$0F          ; Use the low nibble.
01:FE01   8   8   STA $1F1B         ; Update only the material selector.
01:FE04   8   8   RTS
```

### 08:B735

Player-side activation after the ID selection.

```asm
; Source    M   X   Instruction       Interpretation
08:B735   8  16   INC $35           ; Increment player +$35 at $0A0D.
08:B737   8  16   INC $0000,X       ; Activate the slot in X.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000        ; Start with parameter zero.
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Selection 6 skips the selection-$0C override.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; The ordinary shot therefore uses the primary parameter.
```

### 08:B88A

Compute the ordinary cost before firing.

```asm
; Source    M   X   Instruction       Interpretation
08:B88A  16  16   LDX $33           ; Word index reads the selection and its upper neighbor. The regular case uses $0006.
08:B88C  16  16   LDA $AF28,X       ; Selection 6 reads the same $0100 word at $06:AF2E as the rejection path.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0
08:B89D  16  16   LSR $0002         ; Both masked flags set halve the cost.
08:B8A0  16  16   LDA $1FB8,X       ; Energy for this selection resides at $1FBE.
```

### 08:B904

Resolve the local ID for selection 6.

```asm
; Source    M   X   Instruction       Interpretation
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Divide by two to obtain index three.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Ordinary row base is zero, charged row base eleven.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; Ordinary ID $09 comes from $06:AF64. Charged ID $12 comes from $06:AF6F.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; ID $09 follows the ordinary write.
```

### 08:B923

Commit the selected actor ID.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; The candidate record is indexed by Y.
08:B926   8  16   STZ $0012,X       ; The adjacent clear uses X, still a table index here.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Restore the candidate base into X.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS
```

### 08:C9C3

Resolve the secondary near base with a different data bank.

```asm
; Source    M   X   Instruction       Interpretation
08:C9C3   8   8   PEA $0605         ; Push bytes $06 and $05, with $05 on top.
08:C9C6   8   8   PLB               ; Install DB $05.
08:C9C7   8   8   REP #$30
08:C9C9  16  16   LDA $10
08:C9CB  16  16   AND #$00FF
08:C9CE  16  16   ASL A
08:C9CF  16  16   TAX
08:C9D0  16  16   LDA $7F8000,X
08:C9D4  16  16   STA $0000
08:C9D7  16  16   LDA $17
08:C9D9  16  16   AND #$00FF
08:C9DC  16  16   ASL A
08:C9DD  16  16   TAY               ; Use word Y for the current entry displacement.
08:C9DE  16  16   CLC
08:C9DF  16  16   LDA ($31),Y       ; Read relative to +$31 under DB $05, not the ordinary $06.
08:C9E1  16  16   ADC $31           ; Add the local base to that displacement.
08:C9E3  16  16   TAX
```

## Sources

- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-event-15.md`
- `docs/parity/native-code/x2/x2-service-01892b.md`
- `XSharp/Engine/Entities/Logical/DebrisMaterial.cs`

## Open questions

- This is static controller evidence. A live trace must establish slot ordering, the exact boundary timing and whether a material transition actually occurs before a fragment initializes.
- The child ID lookup has no 5/6 rejection. Index 5 reads $09 and index 6 reads $00 at $06:B754. The latter would route away from this handler on a subsequent dispatch. No reachable transition to this case was established.
- The standard bounce tests the low two bits of the current accumulator at $01:92C0. After rebound those are speed bits. Verify actual contact histories and speed residues before inferring a collision outcome.
- Material indices are unchecked locally. Only values in the reviewed table ranges are described. The stage $0E override is a code branch without proof of ordinary in-stage firing.
- Charged ID $12 follows a separate controller. No stage marker directly creates this weapon. Equipment, exact collision behavior and host parity were not tested.
