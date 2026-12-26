# X3 — Stage 13 actor $5F and projectile $2D window hazard

The $F8D8 pool has no direct placement family. Stage 13 places actor $5E once. Its in-place change to $5F leads to one attempt at $05:9A31 to create a $41-header projectile with ID $2D in the $1318 pool. The child uses a global request and acknowledgement instead of a parent pointer. The parent samples the low byte of player Y. Under $60 selects $09 after the delay, otherwise $0F. The child grows a window by 48 even ticks, holds for 120 visits, then shrinks by one per visit. Every eighth tick, or every sixteenth with armor bit $04, it tests the previous row bounds before updating them. The drain masks health to six bits and delegates the last unit to the damage handler. Global mode four forces closing and eventual release. This is a static X3 USA analysis.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent actor at D | +$03 | 1 | Request substep with even values zero, two and four. | `05:9D4C`, `05:9D76`, `05:9D9C`, `05:9DAA` |
| Parent actor at D | +$39 | 1 | Delay counts through zero from $3C. The acknowledgement wait does not decrement the later $78 here. | `05:9D69`, `05:9D79`, `05:9D98` |
| Projectile record at D | +$00 | 1 | Activity $41. The ordinary visitor accepts it. Its sign prevents updates in the restricted pass. | `05:9F6C`, `80:DC61`, `80:DC83`, `80:DC87`, `02:D935` |
| Projectile record at D | +$01 | 1 | Primary even offset. Zero sets up, two runs normally and four runs shutdown. Six through ten alias two in this table. | `05:8B2E`, `05:8BAA`, `05:8BB8` |
| Projectile record at D | +$02 | 1 | Even substate. Initial setup uses 0 then 2. After setup the six substate words select request wait through cleanup. | `05:8B3F`, `05:8B81`, `05:8BBE`, `05:8CE4`, `05:8CA8` |
| Projectile record at D | +$0A | 1 | Local selector $2D in the $1318 pool. | `05:9F71`, `80:DCB9` |
| Projectile record at D | +$0E | 1 | Status with bit seven cleared at dispatch. | `80:DCB7`, `80:DC8E`, `02:D939` |
| Projectile record at D | +$1F | 1 | Delayed mask latch. Cleared as part of word $1E, incremented on first publication and cleared at cleanup. | `05:8B7B`, `05:8CF5`, `05:8CF9`, `05:8C87` |
| Projectile record at D | +$26 | 1 | Damage parameter set to four for the shared handler reached on the final masked health unit. | `05:8BA6`, `05:8DAE` |
| Projectile record at D | +$28 | 1 | Allocator default three on success. | `02:D8FC` |
| Projectile record at D | +$2D | 2 | Relative Y offset $64 or $74. Selector nine uses the low byte for the reversed output length. | `05:8C04`, `05:8C27`, `01:E7F4`, `01:E836` |
| Projectile record at D | +$34 | 1 | Base boundary parameter $C0. | `05:8BE9`, `05:8C0C`, `05:8D1D`, `05:8D2B` |
| Projectile record at D | +$35 | 1 | Half-width from zero through $30. Grows on even ticks and closes every visit. | `05:8C39`, `05:8C66`, `05:8D23`, `05:8D31` |
| Projectile record at D | +$36 | 2 | Origin X set once per activation from camera X plus $84. | `05:8BF6`, `05:8C19`, `05:8D4F` |
| Projectile record at D | +$38 | 2 | Origin Y at activation, from camera Y and the selector-specific offset. | `05:8BFF`, `05:8C22`, `05:8D54` |
| Projectile record at D | +$3A | 1 | Hold countdown initialized to $78 on the visit reaching maximum width. | `05:8C49`, `05:8C51` |
| Projectile record at D | +$3C | 2 | Saved main and sub screen window masks in consecutive bytes. | `05:8B99`, `05:8B9E`, `05:8C77`, `05:8C7F` |
| Shared low memory | $08ED | 14 | Two seven-byte descriptors. Bytes zero and seven act as enables. The templates target window registers $26 and $27. | `05:8B52`, `05:8B84`, `05:8B87`, `05:8CD8`, `05:8CDB` |
| Shared low memory | $095C | 14 | Control rows selected by parity. The odd reversed path overwrites only the first eight bytes. | `01:E7A6`, `01:E7CC`, `01:E7EF`, `01:E81B` |
| Shared low memory | $09CC | 1 | Tick low byte gates growth, drain cadence and output pair parity. | `05:8C32`, `05:8D75`, `05:8D7E`, `01:E77D`, `01:E7DE` |
| Shared low memory | $09DD | 1 | Only the low byte of integer player X is compared, with no camera subtraction at this site. | `05:8D8C`, `05:8D95` |
| Shared low memory | $09E0 | 1 | Only the low byte of integer player Y selects a row. | `05:8D85` |
| Shared low memory | $09FF | 1 | Player health. This specialized drain masks to six bits, unlike the usual seven-bit health checks. | `05:8D9A`, `05:8D9D`, `05:8DA4` |
| Shared low memory | $0D09 | 1 | Live selector. Activation requires $09 or $0F. Later publications test only for $09. | `05:8BDB`, `05:8CC5`, `05:9D64`, `05:9D88` |
| Shared low memory | $1E5D | 2 | Camera X sampled at activation and again for each argument submission. | `05:8BEF`, `05:8C12`, `05:8D43` |
| Shared low memory | $1E60 | 2 | Camera Y sampled independently of the stored origin. | `05:8BF8`, `05:8C1B`, `05:8D49` |
| Shared low memory | $1F26 | 1 | Pass control. A change during traversal can switch between the two stride paths. | `80:DC68`, `80:DC96` |
| Shared low memory | $1F54 | 1 | Exact value four requests closure, then decides whether cleanup should release the record. | `05:8BAF`, `05:8CAF` |
| Shared low memory | $1F58 | 1 | Parent clears the request, then sets it to one. Cleanup acknowledges by ORing $80. The parent waits for a negative result. | `05:9D6B`, `05:9D8D`, `05:8BCF`, `05:8CAC`, `05:9D9F` |
| Shared low memory | $1FA9 | 2 | Main and sub screen mask mirrors. Normal cleanup restores them. Shutdown then writes defaults $17 and $13. | `05:8B96`, `05:8B9B`, `05:8C79`, `05:8C81`, `01:E764`, `01:E76C` |
| Shared low memory | $1FD1 | 1 | Bit two doubles the drain interval from eight to sixteen global ticks. | `05:8D6E`, `05:8D71` |
| Argument area | $7F80 | 21 | Seven three-byte slots with zero high bytes for camera X/Y, origin X/Y, wrapped boundary pair and zero. | `05:8D46`, `05:8D4C`, `05:8D51`, `05:8D56`, `05:8D28`, `05:8D36`, `05:8D39`, `05:8D5D` |
| Bank $7F | $E000 | 1024 | Four 256-byte pages. Even output writes the first two and odd output writes the other two. The periodic check reads the first pair before output. | `05:8B5C`, `05:8B60`, `05:8B65`, `05:8B69`, `05:8D88`, `05:8D91`, `01:E78E`, `01:E7B4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAED` | `E2 FC` | `80` | `80:FCE2` | `80:DD24` | Actor ID $5F selects this bridge through the table at $80:FA2F. |
| `05:9909` | `37 99` | `05` | `05:9937` | `05:9906` | Actor primary zero enters the setup substate table. |
| `05:9940` | `C6 99` | `05` | `05:99C6` | `05:9939` | Action four in setup selects the path containing $05:9A31. |
| `05:9D51` | `57 9D` | `05` | `05:9D57` | `05:9D4E` | Actor request substeps use offsets zero, two and four. |
| `05:9D53` | `79 9D` | `05` | `05:9D79` | `05:9D4E` | Actor request substeps use offsets zero, two and four. |
| `05:9D55` | `9F 9D` | `05` | `05:9D9F` | `05:9D4E` | Actor request substeps use offsets zero, two and four. |
| `80:F932` | `1A FA` | `80` | `80:FA1A` | `80:DCBD` | Pool-local $2D selects the word at byte offset $5A in the bank $80 directory. |
| `05:8B33` | `3F 8B` | `05` | `05:8B3F` | `05:8B30` | Primary offset $00 selects setup. |
| `05:8B35` | `AF 8B` | `05` | `05:8BAF` | `05:8B30` | Primary offset $02 selects normal dispatch. |
| `05:8B37` | `E4 8C` | `05` | `05:8CE4` | `05:8B30` | Primary offset $04 selects shutdown dispatch. |
| `05:8B39` | `AF 8B` | `05` | `05:8BAF` | `05:8B30` | Primary offset $06 selects normal dispatch alias. |
| `05:8B3B` | `AF 8B` | `05` | `05:8BAF` | `05:8B30` | Primary offset $08 selects normal dispatch alias. |
| `05:8B3D` | `AF 8B` | `05` | `05:8BAF` | `05:8B30` | Primary offset $0A selects normal dispatch alias. |
| `05:8BC3` | `CF 8B` | `05` | `05:8BCF` | `05:8BC0` | Substate $00 selects request wait. |
| `05:8BC5` | `DB 8B` | `05` | `05:8BDB` | `05:8BC0` | Substate $02 selects selector wait. |
| `05:8BC7` | `32 8C` | `05` | `05:8C32` | `05:8BC0` | Substate $04 selects growth. |
| `05:8BC9` | `51 8C` | `05` | `05:8C51` | `05:8BC0` | Substate $06 selects hold. |
| `05:8BCB` | `5F 8C` | `05` | `05:8C5F` | `05:8BC0` | Substate $08 selects closure. |
| `05:8BCD` | `71 8C` | `05` | `05:8C71` | `05:8BC0` | Substate $0A selects cleanup. |
| `05:8CE9` | `CF 8B` | `05` | `05:8BCF` | `05:8CE6` | Substate $00 selects request wait. |
| `05:8CEB` | `DB 8B` | `05` | `05:8BDB` | `05:8CE6` | Substate $02 selects selector wait. |
| `05:8CED` | `32 8C` | `05` | `05:8C32` | `05:8CE6` | Substate $04 selects growth. |
| `05:8CEF` | `51 8C` | `05` | `05:8C51` | `05:8CE6` | Substate $06 selects hold. |
| `05:8CF1` | `5F 8C` | `05` | `05:8C5F` | `05:8CE6` | Substate $08 selects closure. |
| `05:8CF3` | `71 8C` | `05` | `05:8C71` | `05:8CE6` | Substate $0A selects cleanup. |
| `05:8B4A` | `FB D7` | `06` | `06:D7FB` | `05:8B52` | Source of two consecutive seven-byte descriptors transferred to $00:08ED with MVN. |
| `01:E79E` | `09 D8` | `06` | `06:D809` | `01:E7A6` | Block-move source in bank $06, copied to $00:095C. Fourteen bytes. |
| `01:E7C4` | `17 D8` | `06` | `06:D817` | `01:E7CC` | Block-move source in bank $06, copied to $00:095C. Fourteen bytes. |
| `01:E7E7` | `09 D8` | `06` | `06:D809` | `01:E7EF` | Block-move source in bank $06, copied to $00:095C. Fourteen bytes. |
| `01:E813` | `17 D8` | `06` | `06:D817` | `01:E81B` | Block-move source in bank $06, copied to $00:095C. Eight bytes on the odd selector-nine path. |
| `80:FCE3` | `04 99 05` | encoded | `05:9904` | `80:FCE2` | Enter the producer. |
| `05:9A2F` | `9A 9E` | `05` | `05:9E9A` | `05:9A2E` | Request a separate actor-related record. |
| `05:9A32` | `62 9F` | `05` | `05:9F62` | `05:9A31` | Attempt to create the $2D window controller. |
| `05:9A35` | `D2 9E` | `05` | `05:9ED2` | `05:9A34` | Continue with another pool independently of success. |
| `05:9D71` | `2B 80 01` | encoded | `01:802B` | `05:9D70` | Issue a driver request. |
| `05:9D93` | `2B 80 01` | encoded | `01:802B` | `05:9D92` | Issue the next driver request. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Negative activity dispatches without the coordinate snapshot. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Run shared presentation for a positive active record. |
| `80:FA1B` | `2E 8B 05` | encoded | `05:8B2E` | `80:FA1A` | Enter the controller in bank $05. |
| `05:8B44` | `84 8B` | `05` | `05:8B84` | `05:8B43` | A nonzero substate finishes setup. |
| `05:8C30` | `BF 8C` | `05` | `05:8CBF` | `05:8C2F` | Publish immediately at zero width. |
| `05:8C4C` | `6E 8D` | `05` | `05:8D6E` | `05:8C4B` | Evaluate the timed screen-position check. |
| `05:8C4F` | `BF 8C` | `05` | `05:8CBF` | `05:8C4E` | Publish the current width. |
| `05:8C5A` | `6E 8D` | `05` | `05:8D6E` | `05:8C59` | Run the periodic check including on expiration. |
| `05:8C5D` | `BF 8C` | `05` | `05:8CBF` | `05:8C5C` | Publish the unchanged width. |
| `05:8C64` | `6E 8D` | `05` | `05:8D6E` | `05:8C63` | Check against the previous output before shrinking. |
| `05:8C6F` | `BF 8C` | `05` | `05:8CBF` | `05:8C6E` | Publish even on the zero-width transition. |
| `05:8CB8` | `3F E7 01` | encoded | `01:E73F` | `05:8CB7` | Finish the shared window setup on shutdown. |
| `05:8CBC` | `33 D9 02` | encoded | `02:D933` | `05:8CBB` | Tail-call the shared release helper. |
| `05:8CC0` | `F5 8C` | `05` | `05:8CF5` | `05:8CBF` | Apply the one-visit mask delay. |
| `05:8CC3` | `1A 8D` | `05` | `05:8D1A` | `05:8CC2` | Prepare and submit the current boundaries. |
| `05:8CCD` | `75 E7 01` | encoded | `01:E775` | `05:8CCC` | Publish for all other selector values. |
| `05:8CD3` | `D4 E7 01` | encoded | `01:E7D4` | `05:8CD2` | Publish for selector nine. |
| `05:8D3D` | `41 8D` | `05` | `05:8D41` | `05:8D3C` | Supply camera and origin arguments. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Enter the shared dispatcher via the coordinate snapshot path. |
| `05:9F65` | `DE D8 02` | encoded | `02:D8DE` | `05:9F64` | Search the eight-slot projectile pool. |
| `05:8D6A` | `A3 26 7E` | encoded | `7E:26A3` | `05:8D69` | Call the WRAM entry with the arguments prepared. |
| `05:8DAA` | `2B 80 01` | encoded | `01:802B` | `05:8DA9` | Issue a driver request after a non-final drain. |
| `05:8DAF` | `6A CD 04` | encoded | `04:CD6A` | `05:8DAE` | Transfer final-unit handling to bank $04. |
| `01:E740` | `43 E7` | `01` | `01:E743` | `01:E73F` | Apply the default window settings. |
| `01:E776` | `79 E7` | `01` | `01:E779` | `01:E775` | Copy the forward range to one of two output pairs. |
| `01:E7D5` | `D8 E7` | `01` | `01:E7D8` | `01:E7D4` | Copy a reversed section using the relative Y offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:97EF

In-place change from the placed actor to the producer.

```asm
; Source    M   X   Instruction       Interpretation
05:97EF   8   8   LDA #$5F
05:97F1   8   8   STA $0A           ; Set the current actor ID to $5F.
05:97F3   8   8   STZ $01           ; Clear primary, secondary and tertiary state bytes.
05:97F5   8   8   STZ $02
05:97F7   8   8   STZ $03
05:97F9   8   8   STZ $0E           ; Clear status before returning.
05:97FB   8   8   RTL
```

### 80:DD20

Separate type-three actor dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read the current actor selector.
80:DD22   8   8   ASL A             ; Double the byte for the actor table.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Use the distinct $FA2F table in bank $80.
```

### 80:FCE2

Actor $5F bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCE2   8   8   JSL $059904       ; Enter the producer.
80:FCE6   8   8   RTS               ; Resume actor traversal.
```

### 05:9904

Producer primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:9904   8   8   LDX $01           ; Use an even state offset.
05:9906   8   8   JMP ($9909,X)     ; Primary zero selects the setup dispatcher.
```

### 05:9937

Setup substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:9937   8   8   LDX $02           ; Fetch the action byte.
05:9939   8   8   JMP ($993C,X)     ; Offset four leads to the setup sequence containing the child request.
```

### 05:9A2E

Producer continues through the allocation call regardless of success.

```asm
; Source    M   X   Instruction       Interpretation
05:9A2E   8   8   JSR $9E9A         ; Request a separate actor-related record.
05:9A31   8   8   JSR $9F62         ; Attempt to create the $2D window controller.
05:9A34   8   8   JSR $9ED2         ; Continue with another pool independently of success.
05:9A37   8   8   LDA #$06
05:9A39   8   8   STA $02           ; Advance to action six.
05:9A3B   8   8   STA $1F55         ; Publish that action.
05:9A3E   8   8   RTL
```

### 05:9D4C

Request sequence within actor $5F.

```asm
; Source    M   X   Instruction       Interpretation
05:9D4C   8   8   LDX $03           ; Read the parent substep.
05:9D4E   8   8   JMP ($9D51,X)     ; Dispatch through three word offsets.
```

### 05:9D57

Choose the pending selector from the low byte of player Y.

```asm
; Source    M   X   Instruction       Interpretation
05:9D57   8   8   LDA $09E0
05:9D5A   8   8   CMP #$60          ; Compare to 96 as an unsigned byte.
05:9D5C   8   8   BCC $05:9D62      ; Lower byte values select $0A.
05:9D5E   8   8   LDA #$0E          ; At least 96 selects $0E.
05:9D60   8   8   BRA $05:9D64      ; Join the shared preparation.
```

### 05:9D62

Prepare a delayed request.

```asm
; Source    M   X   Instruction       Interpretation
05:9D62   8   8   LDA #$0A          ; Start the lower-value route at $0A.
05:9D64   8   8   STA $0D09         ; Store the provisional selector.
05:9D67   8   8   LDA #$3C
05:9D69   8   8   STA $39           ; Seed 60 before the sign-tested countdown.
05:9D6B   8   8   STZ $1F58         ; Clear any previous acknowledgement.
05:9D6E   8   8   LDA #$73
05:9D70   8   8   JSL $01802B       ; Issue a driver request.
05:9D74   8   8   LDA #$02
05:9D76   8   8   STA $03           ; Advance to the countdown substep.
05:9D78   8   8   RTS
```

### 05:9D79

Wait through zero before issuing the final selector.

```asm
; Source    M   X   Instruction       Interpretation
05:9D79   8   8   DEC $39           ; Decrement once per visit.
05:9D7B   8   8   BPL $05:9D9E      ; Starting at $3C, the 61st decrement makes $FF and exits this wait.
05:9D7D   8   8   LDA $0D09
05:9D80   8   8   CMP #$0A
05:9D82   8   8   BEQ $05:9D87      ; Exact $0A becomes $09.
05:9D84   8   8   INC A             ; The normal $0E becomes $0F.
05:9D85   8   8   BRA $05:9D88      ; Join the common selector store.
```

### 05:9D87

Publish the request and change to the acknowledgement wait.

```asm
; Source    M   X   Instruction       Interpretation
05:9D87   8   8   DEC A             ; Convert $0A to $09.
05:9D88   8   8   STA $0D09         ; Store the final selector.
05:9D8B   8   8   LDA #$01
05:9D8D   8   8   STA $1F58         ; Signal one to the child.
05:9D90   8   8   LDA #$72
05:9D92   8   8   JSL $01802B       ; Issue the next driver request.
05:9D96   8   8   LDA #$78
05:9D98   8   8   STA $39           ; Store $78 locally. The next substep checks the shared byte directly.
05:9D9A   8   8   LDA #$04
05:9D9C   8   8   STA $03           ; Set parent substep four.
05:9D9E   8   8   RTS
```

### 05:9D9F

Wait for the acknowledgement bit.

```asm
; Source    M   X   Instruction       Interpretation
05:9D9F   8   8   LDA $1F58         ; Read the shared request byte.
05:9DA2   8   8   BPL $05:9DAC      ; While nonnegative return immediately.
05:9DA4   8   8   LDA #$3C
05:9DA6   8   8   STA $39           ; Seed a new parent timer.
05:9DA8   8   8   STZ $02           ; Clear the parent action and substep after acknowledgement.
05:9DAA   8   8   STZ $03
05:9DAC   8   8   RTS
```

### 80:DC7B

Restricted pass over eight records of size $40.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318        ; Start at $1318.
80:DC80  16   8   TCD               ; Make the record the direct page.
80:DC81  16   8   SEP #$30          ; Restore byte registers per slot.
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip inactive headers.
80:DC87   8   8   BPL $80:DC8E      ; A positive header can only take the status path here.
80:DC89   8   8   JSR $DCB3         ; Negative activity dispatches without the coordinate snapshot.
80:DC8C   8   8   BRA $80:DC96      ; Rejoin the pass after controller return.
```

### 80:DC8E

Conditional presentation and pass control.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Skip presentation if status lacks bit seven.
80:DC92   8   8   JSL $02D636       ; Run shared presentation for a positive active record.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; A clear global gate rejoins the ordinary scan.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040        ; Advance by $40.
80:DCA1  16   8   CMP #$1518        ; Stop before $1518.
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Ordinary coordinate snapshot and shared dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save prior X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save prior Y.
80:DCB3  16   8   SEP #$20          ; The alternate path enters here.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear status bit seven.
80:DCB9   8   8   LDA $0A           ; Fetch the pool-local ID.
80:DCBB   8   8   ASL A             ; Double it as a byte.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Jump through a bank $80 word table.
```

### 80:FA1A

Bridge for slot $2D.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1A   8   8   JSL $058B2E       ; Enter the controller in bank $05.
80:FA1E   8   8   RTS               ; Return to the original visitor.
```

### 05:8B2E

Primary controller states.

```asm
; Source    M   X   Instruction       Interpretation
05:8B2E   8   8   LDX $01           ; Read the byte offset without doubling it.
05:8B30   8   8   JMP ($8B33,X)     ; Dispatch through one of six words in bank $05.
```

### 05:8B3F

Split setup across two visits.

```asm
; Source    M   X   Instruction       Interpretation
05:8B3F   8   8   LDA $02
05:8B41   8   8   BEQ $05:8B46      ; Zero starts the transfer.
05:8B43   8   8   JMP $8B84         ; A nonzero substate finishes setup.
```

### 05:8B46

Install a pair of descriptors, clear four pages and defer activation.

```asm
; Source    M   X   Instruction       Interpretation
05:8B46   8   8   REP #$30          ; Select word registers.
05:8B48  16  16   PHB               ; Save the incoming data bank across the transfer.
05:8B49  16  16   LDX #$D7FB
05:8B4C  16  16   LDY #$08ED
05:8B4F  16  16   LDA #$000D        ; Count minus one for a fourteen-byte copy.
05:8B52  16  16   MVN $06,$00       ; Copy $06:D7FB..D808 to $00:08ED..08FA.
05:8B55  16  16   PLB               ; Restore the data bank.
05:8B56  16  16   LDX #$00FE        ; Start at byte offset $FE.
05:8B59  16  16   LDA #$FFFF
05:8B5C  16  16   STA $7FE000,X     ; Fill pages $E0 and $E2 with $FFFF words.
05:8B60  16  16   STA $7FE200,X
05:8B64  16  16   INC A             ; Wrap $FFFF to zero.
05:8B65  16  16   STA $7FE100,X     ; Fill pages $E1 and $E3 with zero words.
05:8B69  16  16   STA $7FE300,X
05:8B6D  16  16   DEX
05:8B6E  16  16   DEX
05:8B6F  16  16   BPL $05:8B59      ; Process all 128 even offsets including zero.
05:8B71  16  16   STZ $36           ; Clear the horizontal origin.
05:8B73  16  16   STZ $38           ; Clear the vertical origin.
05:8B75  16  16   LDA #$7210
05:8B78  16  16   STA $0300         ; Store the word $7210.
05:8B7B  16  16   STZ $1E           ; Clear the pair including the delayed-enable latch.
05:8B7D  16  16   SEP #$30
05:8B7F   8   8   LDA #$02
05:8B81   8   8   STA $02           ; Set substate two but leave the primary state zero.
05:8B83   8   8   RTL
```

### 05:8B84

Finish setup and snapshot both window masks.

```asm
; Source    M   X   Instruction       Interpretation
05:8B84   8   8   STZ $08ED         ; Disable the first descriptor.
05:8B87   8   8   STZ $08F4         ; Disable the second descriptor.
05:8B8A   8   8   STZ $00C5
05:8B8D   8   8   STZ $212A         ; Clear window logic registers.
05:8B90   8   8   STZ $212B
05:8B93   8   8   STZ $1FAC
05:8B96   8   8   LDA $1FA9
05:8B99   8   8   STA $3C           ; Save the first mask.
05:8B9B   8   8   LDA $1FAA
05:8B9E   8   8   STA $3D           ; Save the second mask.
05:8BA0   8   8   STZ $34           ; Clear the central parameter.
05:8BA2   8   8   STZ $35           ; Clear the half-width.
05:8BA4   8   8   LDA #$04
05:8BA6   8   8   STA $26           ; Set the local byte to four.
05:8BA8   8   8   LDA #$02
05:8BAA   8   8   STA $01           ; Choose primary state two.
05:8BAC   8   8   STZ $02           ; Start with substate zero.
05:8BAE   8   8   RTL
```

### 05:8BAF

Normal substate dispatch with an explicit shutdown override.

```asm
; Source    M   X   Instruction       Interpretation
05:8BAF   8   8   LDA $1F54
05:8BB2   8   8   CMP #$04          ; Only exact global value four requests shutdown.
05:8BB4   8   8   BNE $05:8BBE
05:8BB6   8   8   LDA #$04
05:8BB8   8   8   STA $01           ; Switch to primary four to bypass subsequent overrides.
05:8BBA   8   8   LDA #$08
05:8BBC   8   8   STA $02           ; Force closing in this same visit.
05:8BBE   8   8   LDX $02
05:8BC0   8   8   JMP ($8BC3,X)     ; Dispatch using the current even byte offset.
```

### 05:8BCF

Wait for a start request.

```asm
; Source    M   X   Instruction       Interpretation
05:8BCF   8   8   LDA $1F58
05:8BD2   8   8   CMP #$01          ; Require exactly one, excluding acknowledged requests.
05:8BD4   8   8   BNE $05:8BDA
05:8BD6   8   8   LDA #$02
05:8BD8   8   8   STA $02           ; Enter substate two on the next visit.
05:8BDA   8   8   RTL
```

### 05:8BDB

Wait for a supported selector.

```asm
; Source    M   X   Instruction       Interpretation
05:8BDB   8   8   LDA $0D09
05:8BDE   8   8   CMP #$09
05:8BE0   8   8   BEQ $05:8C0A      ; Value nine chooses the smaller Y offset.
05:8BE2   8   8   CMP #$0F
05:8BE4   8   8   BEQ $05:8BE7      ; Value fifteen chooses the larger Y offset.
05:8BE6   8   8   RTL               ; Any other value keeps waiting.
```

### 05:8BE7

Selector $0F initialization.

```asm
; Source    M   X   Instruction       Interpretation
05:8BE7   8   8   LDA #$C0
05:8BE9   8   8   STA $34           ; Set the central parameter $C0.
05:8BEB   8   8   STZ $35           ; Start at zero half-width.
05:8BED   8   8   REP #$20
05:8BEF  16   8   LDA $1E5D
05:8BF2  16   8   CLC
05:8BF3  16   8   ADC #$0084
05:8BF6  16   8   STA $36           ; Origin X is camera X plus $84.
05:8BF8  16   8   LDA $1E60
05:8BFB  16   8   CLC
05:8BFC  16   8   ADC #$0074
05:8BFF  16   8   STA $38           ; Origin Y is camera Y plus $74.
05:8C01  16   8   LDA #$0074
05:8C04  16   8   STA $2D           ; Keep the relative Y offset as a word.
05:8C06  16   8   SEP #$20
05:8C08   8   8   BRA $05:8C2B      ; Join common activation.
```

### 05:8C0A

Selector $09 initialization and shared activation.

```asm
; Source    M   X   Instruction       Interpretation
05:8C0A   8   8   LDA #$C0
05:8C0C   8   8   STA $34           ; Set center angle $C0.
05:8C0E   8   8   STZ $35           ; Start at zero half-width.
05:8C10   8   8   REP #$20
05:8C12  16   8   LDA $1E5D
05:8C15  16   8   CLC
05:8C16  16   8   ADC #$0084
05:8C19  16   8   STA $36           ; Origin X is camera X plus $84.
05:8C1B  16   8   LDA $1E60
05:8C1E  16   8   CLC
05:8C1F  16   8   ADC #$0064
05:8C22  16   8   STA $38           ; Origin Y is camera Y plus $64.
05:8C24  16   8   LDA #$0064
05:8C27  16   8   STA $2D           ; Keep the relative Y offset as a word.
05:8C29  16   8   SEP #$20
05:8C2B   8   8   LDA #$04
05:8C2D   8   8   STA $02           ; Both supported selectors enter substate four.
05:8C2F   8   8   JMP $8CBF         ; Publish immediately at zero width.
```

### 05:8C32

Grow on even ticks and evaluate the periodic check each visit.

```asm
; Source    M   X   Instruction       Interpretation
05:8C32   8   8   LDA $09CC
05:8C35   8   8   AND #$01
05:8C37   8   8   BNE $05:8C4B      ; Odd ticks skip growth but still reach the common helper.
05:8C39   8   8   INC $35           ; Increase the half-width once.
05:8C3B   8   8   LDA #$30
05:8C3D   8   8   CMP $35
05:8C3F   8   8   BNE $05:8C4B      ; Only equality with $30 starts the hold.
05:8C41   8   8   STA $35
05:8C43   8   8   LDA #$06
05:8C45   8   8   STA $02           ; Choose substate six.
05:8C47   8   8   LDA #$78
05:8C49   8   8   STA $3A           ; Seed the hold with 120, with no decrement on this visit.
05:8C4B   8   8   JSR $8D6E         ; Evaluate the timed screen-position check.
05:8C4E   8   8   JMP $8CBF         ; Publish the current width.
```

### 05:8C51

Hold for 120 visits independent of tick parity.

```asm
; Source    M   X   Instruction       Interpretation
05:8C51   8   8   DEC $3A           ; Decrement before testing.
05:8C53   8   8   BNE $05:8C59
05:8C55   8   8   LDA #$08
05:8C57   8   8   STA $02           ; Enter closing on zero, leaving width unchanged this visit.
05:8C59   8   8   JSR $8D6E         ; Run the periodic check including on expiration.
05:8C5C   8   8   JMP $8CBF         ; Publish the unchanged width.
```

### 05:8C5F

Close one unit every visit, with a fast path for an empty effect.

```asm
; Source    M   X   Instruction       Interpretation
05:8C5F   8   8   LDA $35
05:8C61   8   8   BEQ $05:8C6A      ; An already-zero width skips the check and decrement.
05:8C63   8   8   JSR $8D6E         ; Check against the previous output before shrinking.
05:8C66   8   8   DEC $35           ; Decrement once.
05:8C68   8   8   BNE $05:8C6E
05:8C6A   8   8   LDA #$0A
05:8C6C   8   8   STA $02           ; Schedule cleanup when the width reaches zero.
05:8C6E   8   8   JMP $8CBF         ; Publish even on the zero-width transition.
```

### 05:8C71

Restore masks, reset buffers and acknowledge completion.

```asm
; Source    M   X   Instruction       Interpretation
05:8C71   8   8   STZ $08ED         ; Disable the descriptor pair.
05:8C74   8   8   STZ $08F4
05:8C77   8   8   LDA $3C
05:8C79   8   8   STA $1FA9         ; Restore the first mask mirror.
05:8C7C   8   8   STA $212E         ; Restore the main screen mask register.
05:8C7F   8   8   LDA $3D
05:8C81   8   8   STA $1FAA         ; Restore the second mask mirror.
05:8C84   8   8   STA $212F         ; Restore the sub screen mask register.
05:8C87   8   8   STZ $1F           ; Clear the delayed-enable latch.
05:8C89   8   8   REP #$30
05:8C8B  16  16   LDX #$00FE
05:8C8E  16  16   LDA #$FFFF
05:8C91  16  16   STA $7FE000,X     ; Refill pages $E0 and $E2 with $FFFF.
05:8C95  16  16   STA $7FE200,X
05:8C99  16  16   INC A
05:8C9A  16  16   STA $7FE100,X     ; Refill pages $E1 and $E3 with zero.
05:8C9E  16  16   STA $7FE300,X
05:8CA2  16  16   DEX
05:8CA3  16  16   DEX
05:8CA4  16  16   BPL $05:8C8E      ; Include offset zero.
05:8CA6  16  16   SEP #$20          ; Restore byte A only, leaving word indexes.
05:8CA8   8  16   STZ $02           ; Reset the substate.
05:8CAA   8  16   LDA #$80
05:8CAC   8  16   TSB $1F58         ; Set bit seven in the request byte while retaining its other bits.
05:8CAF   8  16   LDA $1F54
05:8CB2   8  16   CMP #$04
05:8CB4   8  16   BEQ $05:8CB7      ; Global four also releases the record.
05:8CB6   8  16   RTL               ; Otherwise return with the current primary state retained.
```

### 05:8CB7

Final shutdown path.

```asm
; Source    M   X   Instruction       Interpretation
05:8CB7   8  16   JSL $01E73F       ; Finish the shared window setup on shutdown.
05:8CBB   8  16   JML $02D933       ; Tail-call the shared release helper.
```

### 05:8CBF

Publish new geometry and select the output helper.

```asm
; Source    M   X   Instruction       Interpretation
05:8CBF   8   8   JSR $8CF5         ; Apply the one-visit mask delay.
05:8CC2   8   8   JSR $8D1A         ; Prepare and submit the current boundaries.
05:8CC5   8   8   LDA $0D09
05:8CC8   8   8   CMP #$09          ; Re-read the live selector.
05:8CCA   8   8   BEQ $05:8CD2      ; Exact nine uses the alternate output path.
05:8CCC   8   8   JSL $01E775       ; Publish for all other selector values.
05:8CD0   8   8   BRA $05:8CD6      ; Rejoin the descriptor enables.
```

### 05:8CD2

Alternate output and shared enable path.

```asm
; Source    M   X   Instruction       Interpretation
05:8CD2   8   8   JSL $01E7D4       ; Publish for selector nine.
05:8CD6   8   8   LDA #$01
05:8CD8   8   8   STA $08ED         ; Enable the first descriptor.
05:8CDB   8   8   STA $08F4         ; Enable the second descriptor.
05:8CDE   8   8   LDA #$80
05:8CE0   8   8   STA $1F3F         ; Store $80 in the global control byte.
05:8CE3   8   8   RTL
```

### 05:8CE4

Shutdown substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:8CE4   8   8   LDX $02           ; Read the substate without the global override.
05:8CE6   8   8   JMP ($8CE9,X)     ; A separate six-word table permits closing to reach cleanup.
```

### 05:8CF5

Delay mask setup for one publication.

```asm
; Source    M   X   Instruction       Interpretation
05:8CF5   8   8   LDA $1F
05:8CF7   8   8   BNE $05:8CFC      ; Nonzero latch applies masks now.
05:8CF9   8   8   INC $1F           ; First publication only increments the latch.
05:8CFB   8   8   RTS
```

### 05:8CFC

Apply mask controls after the initial publication.

```asm
; Source    M   X   Instruction       Interpretation
05:8CFC   8   8   LDA #$22
05:8CFE   8   8   STA $00C5         ; Write $22 to the first control byte.
05:8D01   8   8   STZ $00C6
05:8D04   8   8   STZ $00C8
05:8D07   8   8   LDA #$17
05:8D09   8   8   STA $212E         ; Apply main mask $17.
05:8D0C   8   8   STA $1FA9         ; Mirror the same value.
05:8D0F   8   8   LDA $00C9
05:8D12   8   8   AND #$03          ; Keep only the prior two low bits.
05:8D14   8   8   ORA #$82          ; Force bits seven and one.
05:8D16   8   8   STA $00C9
05:8D19   8   8   RTS
```

### 05:8D1A

Prepare two byte-wrapped boundary values.

```asm
; Source    M   X   Instruction       Interpretation
05:8D1A   8   8   PHP               ; Preserve caller flags.
05:8D1B   8   8   REP #$20
05:8D1D  16   8   LDA $34
05:8D1F  16   8   AND #$00FF
05:8D22  16   8   SEC
05:8D23  16   8   SBC $35           ; Subtract the half-width. The following mask discards overlapping high bytes.
05:8D25  16   8   AND #$00FF
05:8D28  16   8   STA $7F8C         ; Write the low boundary as a zero-extended word.
05:8D2B  16   8   LDA $34
05:8D2D  16   8   AND #$00FF
05:8D30  16   8   CLC
05:8D31  16   8   ADC $35           ; Add the half-width.
05:8D33  16   8   AND #$00FF
05:8D36  16   8   STA $7F8F         ; Write the high boundary as a zero-extended word.
05:8D39  16   8   STZ $7F92         ; Clear the last argument word.
05:8D3C  16   8   JSR $8D41         ; Supply camera and origin arguments.
05:8D3F  16   8   PLP               ; Restore the incoming byte mode.
```

### 05:8D40

Return after argument submission.

```asm
; Source    M   X   Instruction       Interpretation
05:8D40   8   8   RTS               ; Resume the publishing code.
```

### 80:DC59

Ordinary visitor scans all eight records regardless of header sign.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; First record is $1318.
80:DC5E  16   8   TCD               ; Install the record as D.
80:DC5F  16   8   SEP #$30          ; Reassert byte registers on every visit.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip zero headers.
80:DC65   8   8   JSR $DCA9         ; Enter the shared dispatcher via the coordinate snapshot path.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A nonzero gate switches to the restricted pass at the stride step.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance $40 bytes.
80:DC73  16   8   CMP #$1518        ; Stop at the exclusive end $1518.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 05:9F62

Dynamic producer in bank $05.

```asm
; Source    M   X   Instruction       Interpretation
05:9F62   8   8   REP #$10          ; Request word indexes.
05:9F64   8  16   JSL $02D8DE       ; Search the eight-slot projectile pool.
05:9F68   8  16   BNE $05:9F74      ; Failure skips all child writes.
05:9F6A   8  16   LDA #$41
05:9F6C   8  16   STA $0000,X       ; Mark active with positive header $41.
05:9F6F   8  16   LDA #$2D
05:9F71   8  16   STA $000A,X       ; Write pool selector $2D. No parent link is assigned here.
05:9F74   8  16   SEP #$30          ; Restore byte widths on either outcome.
05:9F76   8   8   RTS
```

### 02:D8DE

Search by a zero header word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Use word transfers during the scan.
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; Return the first zero header pair.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Move forward one $40-byte record.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; End at $1518 exclusive.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; A full pool returns one with Z clear and word X.
02:D8F7   8  16   RTL
```

### 02:D8F8

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize child byte $28 to three.
02:D8FF   8  16   SEP #$22          ; Force Z set and M8, leaving a word index.
02:D901   8  16   RTL
```

### 02:D933

Free the controller without clearing its entire storage.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8  16   REP #$20
02:D935  16  16   STZ $00           ; Clear header and primary state as one word.
02:D937  16  16   STZ $02           ; Clear the two substate bytes.
02:D939  16  16   STZ $0E           ; Clear status and its neighbor.
02:D93B  16  16   STZ $2C           ; Clear the word at $2C.
02:D93D  16  16   SEP #$20
02:D93F   8  16   RTL
```

### 05:8D41

Fill seven three-byte arguments and invoke a WRAM routine.

```asm
; Source    M   X   Instruction       Interpretation
05:8D41  16   8   REP #$20
05:8D43  16   8   LDA $1E5D
05:8D46  16   8   STA $7F80         ; Store camera X.
05:8D49  16   8   LDA $1E60
05:8D4C  16   8   STA $7F83         ; Store camera Y.
05:8D4F  16   8   LDA $36
05:8D51  16   8   STA $7F86         ; Store the previously captured origin X.
05:8D54  16   8   LDA $38
05:8D56  16   8   STA $7F89         ; Store the previously captured origin Y.
05:8D59  16   8   SEP #$20          ; Restore byte A while retaining byte indexes.
05:8D5B   8   8   LDX #$12
05:8D5D   8   8   STZ $7F82,X       ; Clear the third byte of each argument at offsets $12 down to zero in steps of three.
05:8D60   8   8   DEX
05:8D61   8   8   DEX
05:8D62   8   8   DEX
05:8D63   8   8   BPL $05:8D5D      ; Exit after clearing $7F82.
05:8D65   8   8   LDA #$02          ; Select A=$02.
05:8D67   8   8   LDY #$22          ; Select Y=$22.
05:8D69   8   8   JSL $7E26A3       ; Call the WRAM entry with the arguments prepared.
05:8D6D   8   8   RTS
```

### 05:8D6E

Check timing before sampling the previously published bounds.

```asm
; Source    M   X   Instruction       Interpretation
05:8D6E   8   8   LDA $1FD1
05:8D71   8   8   BIT #$04          ; Select cadence using equipment bit two.
05:8D73   8   8   BNE $05:8D7E      ; Set bit uses the slower path.
05:8D75   8   8   LDA $09CC
05:8D78   8   8   AND #$07          ; Clear bit tests once per eight global ticks.
05:8D7A   8   8   BNE $05:8DB2      ; A nonzero residue skips the test.
05:8D7C   8   8   BRA $05:8D85      ; Join the screen-coordinate check.
```

### 05:8D7E

Test the player against the even-page interval, then drain one unit.

```asm
; Source    M   X   Instruction       Interpretation
05:8D7E   8   8   LDA $09CC
05:8D81   8   8   AND #$0F          ; With bit two set require a multiple of sixteen.
05:8D83   8   8   BNE $05:8DB2
05:8D85   8   8   LDX $09E0         ; Index with the low byte of integer player Y.
05:8D88   8   8   LDA $7FE000,X     ; Read the first bound from $7F:E000 even if the other buffer is current.
05:8D8C   8   8   CMP $09DD
05:8D8F   8   8   BCS $05:8DB2      ; Skip when the first bound is at least the low player X byte.
05:8D91   8   8   LDA $7FE100,X     ; Read the second bound from $7F:E100.
05:8D95   8   8   CMP $09DD
05:8D98   8   8   BCC $05:8DB2      ; Skip when the second bound is below player X. Accepted interval is left < X <= right.
05:8D9A   8   8   LDA $09FF
05:8D9D   8   8   AND #$3F          ; Keep the lower six health bits.
05:8D9F   8   8   BEQ $05:8DB2      ; Zero skips the decrement.
05:8DA1   8   8   DEC A
05:8DA2   8   8   BEQ $05:8DAE      ; A masked value of one takes a separate path before any direct store.
05:8DA4   8   8   STA $09FF         ; Write back the decremented masked byte, discarding the original high bits.
05:8DA7   8   8   LDA #$0D
05:8DA9   8   8   JSL $01802B       ; Issue a driver request after a non-final drain.
05:8DAD   8   8   RTS
```

### 05:8DAE

Final unit and shared return.

```asm
; Source    M   X   Instruction       Interpretation
05:8DAE   8   8   JSL $04CD6A       ; Transfer final-unit handling to bank $04.
05:8DB2   8   8   RTS               ; Skipped checks also return here.
```

### 01:E73F

Shared shutdown wrapper.

```asm
; Source    M   X   Instruction       Interpretation
01:E73F   8  16   JSR $E743         ; Apply the default window settings.
01:E742   8  16   RTL               ; Return to the release tail.
```

### 01:E743

Replace the saved settings with shutdown defaults.

```asm
; Source    M   X   Instruction       Interpretation
01:E743   8  16   STZ $08ED         ; Clear both descriptor enables.
01:E746   8  16   STZ $08F4
01:E749   8  16   STZ $00C5         ; Clear the window controls.
01:E74C   8  16   STZ $00C6
01:E74F   8  16   STZ $00C8
01:E752   8  16   LDA #$F0
01:E754   8  16   TRB $00C9         ; Clear the high nibble of $00C9.
01:E757   8  16   STZ $2127         ; Set the right edge to zero.
01:E75A   8  16   LDA #$FF
01:E75C   8  16   STA $2126         ; Set the left edge to $FF.
01:E75F   8  16   LDA #$17
01:E761   8  16   STA $212E         ; Main mask becomes $17.
01:E764   8  16   STA $1FA9
01:E767   8  16   LDA #$13
01:E769   8  16   STA $212F         ; Sub mask becomes $13.
01:E76C   8  16   STA $1FAA
01:E76F   8  16   LDA #$80
01:E771   8  16   TRB $1F3F         ; Clear only bit seven in $1F3F.
01:E774   8  16   RTS
```

### 01:E775

Output wrapper for selectors other than nine.

```asm
; Source    M   X   Instruction       Interpretation
01:E775   8   8   JSR $E779         ; Copy the forward range to one of two output pairs.
01:E778   8   8   RTL               ; Return to descriptor activation.
```

### 01:E779

Even tick copies the forward result to pages $E0 and $E1.

```asm
; Source    M   X   Instruction       Interpretation
01:E779   8   8   PHP               ; Preserve mode.
01:E77A   8   8   PHB               ; Preserve the data bank before block moves.
01:E77B   8   8   REP #$30
01:E77D  16  16   LDA $09CC
01:E780  16  16   BIT #$0001
01:E783  16  16   BNE $01:E7AB      ; An odd tick chooses the other pair.
01:E785  16  16   LDX #$6800
01:E788  16  16   LDY #$E000
01:E78B  16  16   LDA #$00E1
01:E78E  16  16   MVN $00,$7F       ; Copy 226 bytes from $00:6800 to $7F:E000.
01:E791  16  16   LDX #$6900
01:E794  16  16   LDY #$E100
01:E797  16  16   LDA #$00E1
01:E79A  16  16   MVN $00,$7F       ; Copy 226 bytes from $00:6900 to $7F:E100.
01:E79D  16  16   LDX #$D809
01:E7A0  16  16   LDY #$095C
01:E7A3  16  16   LDA #$000D
01:E7A6  16  16   MVN $06,$00       ; Copy fourteen bytes from $06:D809 to $00:095C.
01:E7A9  16  16   BRA $01:E7CF      ; Join mode and bank restoration.
```

### 01:E7AB

Odd tick copies the forward result to pages $E2 and $E3.

```asm
; Source    M   X   Instruction       Interpretation
01:E7AB  16  16   LDX #$6800
01:E7AE  16  16   LDY #$E200
01:E7B1  16  16   LDA #$00E1
01:E7B4  16  16   MVN $00,$7F       ; Copy 226 bytes from $00:6800 to $7F:E200.
01:E7B7  16  16   LDX #$6900
01:E7BA  16  16   LDY #$E300
01:E7BD  16  16   LDA #$00E1
01:E7C0  16  16   MVN $00,$7F       ; Copy 226 bytes from $00:6900 to $7F:E300.
01:E7C3  16  16   LDX #$D817
01:E7C6  16  16   LDY #$095C
01:E7C9  16  16   LDA #$000D
01:E7CC  16  16   MVN $06,$00       ; Copy fourteen bytes from $06:D817 to $00:095C.
01:E7CF  16  16   SEP #$30
01:E7D1   8   8   PLB               ; Restore the data bank.
01:E7D2   8   8   PLP               ; Restore the incoming flags.
```

### 01:E7D3

End forward copy.

```asm
; Source    M   X   Instruction       Interpretation
01:E7D3   8   8   RTS               ; Return with the original widths.
```

### 01:E7D4

Output wrapper for selector nine.

```asm
; Source    M   X   Instruction       Interpretation
01:E7D4   8   8   JSR $E7D8         ; Copy a reversed section using the relative Y offset.
01:E7D7   8   8   RTL               ; Return to descriptor activation.
```

### 01:E7D8

Selector nine on even ticks.

```asm
; Source    M   X   Instruction       Interpretation
01:E7D8   8   8   PHP               ; Preserve caller mode.
01:E7D9   8   8   PHB
01:E7DA   8   8   LDA #$00
01:E7DC   8   8   REP #$30
01:E7DE  16  16   LDA $09CC
01:E7E1  16  16   BIT #$0001
01:E7E4  16  16   BNE $01:E810      ; Odd ticks select the other pair.
01:E7E6  16  16   LDX #$D809
01:E7E9  16  16   LDY #$095C
01:E7EC  16  16   LDA #$000D
01:E7EF  16  16   MVN $06,$00       ; Copy fourteen control bytes from $06:D809 to $00:095C.
01:E7F2  16  16   SEP #$30
01:E7F4   8   8   LDA $2D
01:E7F6   8   8   ASL A             ; Set Y to twice $2D, normally $C8.
01:E7F7   8   8   TAY
01:E7F8   8   8   LDX #$00
01:E7FA   8   8   LDA $6800,Y       ; Read from the first result page in descending order.
01:E7FD   8   8   STA $7FE000,X     ; Write to page $E0 in ascending order.
01:E801   8   8   LDA $6900,Y
01:E804   8   8   STA $7FE100,X     ; Write to the matching position on page $E1.
01:E808   8   8   DEY
01:E809   8   8   INX
01:E80A   8   8   CPX $2D
01:E80C   8   8   BNE $01:E7FA      ; Stop after $2D bytes, normally 100.
01:E80E   8   8   BRA $01:E83A      ; Join the common return.
```

### 01:E810

Selector nine on odd ticks.

```asm
; Source    M   X   Instruction       Interpretation
01:E810  16  16   REP #$30
01:E812  16  16   LDX #$D817
01:E815  16  16   LDY #$095C
01:E818  16  16   LDA #$0007        ; The count is seven, so only eight control bytes are copied.
01:E81B  16  16   MVN $06,$00       ; Copy $06:D817..D81E to $00:095C..0963.
01:E81E  16  16   SEP #$30
01:E820   8   8   LDA $2D
01:E822   8   8   ASL A             ; Form the same descending source index as the even path.
01:E823   8   8   TAY
01:E824   8   8   LDX #$00
01:E826   8   8   LDA $6800,Y       ; Fetch the first boundary in reverse order.
01:E829   8   8   STA $7FE200,X     ; Write to page $E2.
01:E82D   8   8   LDA $6900,Y
01:E830   8   8   STA $7FE300,X     ; Write the other boundary to page $E3.
01:E834   8   8   DEY
01:E835   8   8   INX
01:E836   8   8   CPX $2D
01:E838   8   8   BNE $01:E826      ; Stop at the low byte of the relative Y offset.
01:E83A   8   8   PLB               ; Restore the incoming data bank.
01:E83B   8   8   PLP               ; Restore the incoming flags.
```

### 01:E83C

Return after the reverse copy.

```asm
; Source    M   X   Instruction       Interpretation
01:E83C   8   8   RTS               ; Continue to descriptor activation.
```

## Sources

- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/enemies/native/review/X3-SnowRiderPilot.md`
- `tools/parity/armor_body_probe.py`
- `XSharp.Enemies.X3/Enemies/Functional/SnowRiderPilot.cs`
- `tools/parity/native_cx4_windows.py`
- `tools/parity/test_x3_cx4_windows.py`
- `docs/parity/native-cx4-windows/README.md`

## Open questions

- The WRAM entry $7E:26A3 receives A=$02 and Y=$22 after seven zero-extended argument slots are written. The command study checks both generated pages and the previous even pair used for damage. The controlled window and player probes do not measure device latency or final colors.
- Failure of $02:D8DE skips the two setup writes. The producer continues without a local retry. The parent later waits for bit seven of $1F58, so a shortage merits a targeted replay. Other writers and encounter-level recovery have not been ruled out.
- The damage path for a masked health of one calls $04:CD6A with local +$26 set to four. Its mitigation and final outcome depend on shared player state. No forced death or exact frame count is assumed.
- The ordinary and restricted visitors reset widths at each slot. The effect itself uses M8/X8 at entry, word registers for block moves, and M8/X16 on the cleanup exit. Behavior of unrelated parent actions and full managed parity remain unverified.
