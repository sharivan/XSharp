# X3 — Doppler II alternate checkpoint selection and reload

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The fortress entry proposes stage $0B when progression is one. A clear $1FD8 bit 4 replaces it with event and checkpoint stage $0E. Layout directory $10 is a separate index. At stage admission the $06:892B byte for $0E is zero, so the stage-control path sets $D2 to four and enters the checkpoint reset. It retains point zero when $1FB3 is zero. Type 2 markers $0B at source indices 44 and 79 can then write points one and two on the first eligible update with integer X at least 3201 and 4225 respectively. Retry preserves the selector at the $0C-specific rewrite. The three records at $06:AFAC, $06:AFCC and $06:AFEC are present in events/vile-alive.json inside X3/11.xlevel. All six packaged nativeRecord fields match their respective physical rows. The only difference between corresponding records is the palette selector at point two, one on the default route and zero on the alternate route. The event streams contain 92 and 91 records respectively. LevelPackage.ForStageVariant installs the alternate checkpoints, events, entities and resources together for VileAlive, or for Automatic when the restored stage is fourteen or progress selects it without a recognized restored stage. Byte immediates, explicit SEP instructions and adjacent state fields support byte A and indexes in the controller. Word arithmetic and 16-bit coordinate indexes are marked locally. Absolute directory reads use DB=$06 as established by startup, while the event builder explicitly installs $3C.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | +$1FAE | 1 | Current event and checkpoint stage. The temporary $0B alias used by the secondary lookup never replaces stored $0E. | `00:C4E2`, `00:C4F2`, `00:9A4E`, `00:9ABC`, `00:E60D`, `00:DD84` |
| Low WRAM | +$1FAF | 1 | Fortress progression byte. Value one gives $0B before the outcome check. | `00:C4D4`, `00:C4E0` |
| Low WRAM | +$1FD8 | 1 | Vile destruction is bit 4. Clear enables substitution. | `00:C4E9`, `00:C4EC` |
| Low WRAM | +$1FB3 | 1 | Checkpoint override flag initially cleared by the outer initializer. A nonzero value causes a write of four. | `00:99A4`, `00:9A78`, `00:9A7B`, `00:9A7F` |
| Low WRAM | +$1FB5 | 1 | Point index. Default zero, then eligible type 2 marker writes. The retry rewrite only applies to stage $0C. | `00:9A75`, `00:9A7F`, `00:9D34`, `00:9D3D`, `3D:FF27`, `3D:FF59`, `00:E603` |
| Low WRAM | +$00D2 | 1 | Even offset into a table selected by the outer phase. Value four in the admission phase runs the checkpoint reset. Value zero in the loading phase runs entry setup. | `00:9A40`, `00:9A5A`, `00:9AD1`, `00:9AD6`, `00:9D28` |
| Low WRAM | +$00D6 | 2 | Saved camera Y target before the temporary subtraction during entry. | `00:9B49`, `00:9B67`, `00:9B72` |
| Low WRAM | +$1F18 | 4 | Byte selectors for object, background, palette and extra setup. The alternate row gives (0,0,0,3), (4,0,0,3) and (6,0,0,3). | `00:A1EA`, `00:A1F0`, `00:A1F6`, `00:A1FC` |
| Bank $06 stage table | +$892B | 1 | Stage $0E reads zero here at $891D + $0E. This bypasses presentation and selects the direct checkpoint path. | `00:9A5D`, `00:9A60` |
| Bank $06 choice table | +$9C4B | 1 | Selection $3F at base $9C0C contains $FF, the fortress entry. | `00:C4AF`, `00:C4BE` |
| Directory at $06:A8E4 | +$001C | 2 | The last of fifteen little-endian row offsets is $0082 at $06:A900. The comparison stage $0B uses $0068. | `00:E615` |
| Directory at $06:A8E4 | +$0082 | 6 | Three two-byte displacements at $06:A966..A96B. The first physical record begins at base +$0088, bounding this final row. Each target spans 32 bytes. | `00:E619`, `00:E61D` |
| Alternate checkpoint record | +$04 | 4 | Little-endian integer spawn pairs are (384,1536), (3200,1792) and (4224,256). Marker origins are distinct from these positions. | `00:E5E0`, `00:E5E3`, `00:E5E5`, `00:E5E8` |
| Alternate checkpoint record | +$08 | 4 | Integer camera pairs are (256,1536), (3072,1792) and (4096,256). Stored top equals the initial camera Y at each point. | `00:E562`, `00:E565`, `00:E56E`, `00:E571`, `00:E57A` |
| Alternate checkpoint record | +$1D | 2 | Player delay $0C and player +$69 initializer $40 at all three points. | `00:E5D4`, `00:E5D7`, `00:E5D9`, `00:E5DC` |
| Bank $3C event stream | +$FD1C | 7 | Column 100, alternate index 44. Type 2 ID $0B parameter one at (3200,1920). The default counterpart is index 47 at $3C:F722. | `00:DD8B`, `00:DD8E`, `3D:FF25`, `3D:FF40`, `3D:FF59` |
| Bank $3C event stream | +$FE22 | 7 | Column 132, alternate index 79. Type 2 ID $0B parameter two at (4224,384). The default counterpart is index 81 at $3C:F823. The point test permits zero to two directly if this marker is dispatched. | `00:DD8B`, `00:DD8E`, `3D:FF25`, `3D:FF40`, `3D:FF59` |
| Type 2 direct page | +$00 | 1 | Status in the sixteen slots at $1D18..$1E17 with stride $10. One pass accepts nonzero values and another requires bit 7. | `80:DB65`, `80:DB67`, `80:DB86`, `80:DB88` |
| Type 2 direct page | +$01 | 1 | Zero requests initial progression validation. Nonzero goes straight to coordinate testing. | `3D:FF1D`, `3D:FF21` |
| Type 2 direct page | +$02 | 1 | Cached axis bit. Zero means X and $40 means Y. | `3D:FF36`, `3D:FF3A` |
| Type 2 direct page | +$05 | 2 | Unsigned integer marker X in pixels. The comparison uses the player word at $09DD. | `3D:FF3E`, `3D:FF40` |
| Type 2 direct page | +$08 | 2 | Unsigned integer marker Y. Both alternate markers use X for the side check and Y only for retention. | `3D:FF45`, `3D:FF47`, `02:D59C` |
| Type 2 direct page | +$0A | 1 | Event ID. Both slot passes double this byte to address the word table. | `80:DB69`, `80:DB6B`, `80:DB8A`, `80:DB8C` |
| Type 2 direct page | +$0B | 1 | Bits 0..5 select the point. Bit 6 selects Y. Bit 7 clear requires player coordinate greater than the marker, set requires less than or equal. | `3D:FF23`, `3D:FF25`, `3D:FF32`, `3D:FF4F`, `3D:FF55` |
| Type 2 direct page | +$0C | 2 | Optional offset of the linked work RAM byte in bank $7E. Zero suppresses the external clear. | `02:D91B`, `02:D91D`, `02:D924` |
| Stage menu D=$1E58 | +$29 | 1 | Selection byte. The special fortress slot is $3F. On a changed selection below the +$2C threshold the code redirects it by nine in one direction or the other. | `00:C450`, `00:C45C`, `00:C46E`, `00:C4AD` |
| Stage menu D=$1E58 | +$2C | 1 | A value below eight redirects a newly selected $3F to a neighboring entry. Exactly eight requires the separate $1EBF confirmation gate. The producer of this count is not established here. | `00:C456`, `00:C458`, `00:C48E`, `00:C490` |
| Low WRAM | +$1EBF | 1 | Existing choice flag. At +$2C equal to eight and $1EBF zero, the first pass sets $FF for slot $3F and returns through the cursor update. | `00:C494`, `00:C497`, `00:C4A5`, `00:C4D1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9A00` | `40 9A` | `00` | `00:9A40` | `00:99FB` | Offset two selects stage admission. |
| `00:9A02` | `D6 9A` | `00` | `00:9AD6` | `00:99FB` | Offset four selects the stage loader. |
| `00:9A3E` | `03 C2` | `00` | `00:C203` | `00:9A3D` | Same-bank jump to the menu dispatcher. |
| `00:9A45` | `4B 9A` | `00` | `00:9A4B` | `00:9A42` | Offset zero tests the proposed event stage. |
| `00:9A49` | `75 9A` | `00` | `00:9A75` | `00:9A42` | Offset four starts the checkpoint initialization path. |
| `00:9ADB` | `ED 9A` | `00` | `00:9AED` | `00:9AD8` | The first loading phase handles both setup and the entry scroll. |
| `00:9B3D` | `C9 A1` | `00` | `00:A1C9` | `00:9B3C` | Full loader call after the conditional event-cache clear. |
| `00:9B86` | `CC E5 00` | encoded | `00:E5CC` | `00:9B85` | Long call with D=$09D8 into the player reader. |
| `00:A1E5` | `01 E6` | `00` | `00:E601` | `00:A1E4` | Resource reader uses the common record resolver. |
| `00:A283` | `52 E5` | `00` | `00:E552` | `00:A282` | Same-bank camera initializer. |
| `00:A2F0` | `75 DD` | `00` | `00:DD75` | `00:A2EF` | Build rows from the bank-$3C stage stream. |
| `00:C232` | `34 C4` | `00` | `00:C434` | `00:C20A` | Phase $0A runs the selection and confirmation checks. |
| `00:C234` | `10 C5` | `00` | `00:C510` | `00:C20A` | Phase $0C selects the post-selection sequence. |
| `00:C525` | `2D C5` | `00` | `00:C52D` | `00:C522` | Offset zero initializes the menu exit counters. |
| `00:C527` | `4F C5` | `00` | `00:C54F` | `00:C522` | Offset two selects the intermediate step. |
| `00:C529` | `5F C5` | `00` | `00:C55F` | `00:C522` | Offset four checks its counter. |
| `00:C52B` | `8E C5` | `00` | `00:C58E` | `00:C522` | A byte displacement of six selects the last of four nested states. |
| `00:E558` | `01 E6` | `00` | `00:E601` | `00:E557` | Camera lookup into the common directory. |
| `00:E5D2` | `01 E6` | `00` | `00:E601` | `00:E5D1` | Player setup resolves the same directory entry. |
| `00:E616` | `E4 A8` | `06` | `06:A8E4` | `00:E615` | Absolute indexed operand in DB=$06. Stage times two selects the row displacement. |
| `00:E61E` | `E4 A8` | `06` | `06:A8E4` | `00:E61D` | The same base now takes the row offset plus twice the checkpoint number. |
| `3C:CE61` | `BE F5` | `3C` | `3C:F5BE` | `00:DD8B` | The default event stream contains 92 source records. |
| `3C:CE67` | `D2 FB` | `3C` | `3C:FBD2` | `00:DD8B` | The alternate event stream contains 91 source records. |
| `3D:FF5D` | `17 D9 02` | encoded | `02:D917` | `3D:FF5C` | Tail transfer to the small-slot cleanup routine. |
| `3D:FF61` | `8A D5 02` | encoded | `02:D58A` | `3D:FF60` | Camera check for an untriggered point. |
| `80:F6E5` | `43 F7` | `80` | `80:F743` | `80:DB6D` | Type 2 ID $0B at $F6CF + $16. The restricted pass also uses this word. |
| `80:F744` | `1D FF 3D` | encoded | `3D:FF1D` | `80:F743` | Checkpoint marker handler in bank $3D. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the normal data bank at startup.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; The copy loop entered word mode at $00:801E. Restore byte widths before the bank switch.
00:8038   8   8   LDA #$06          ; Select bank six.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install the data bank for the following initialization.
```

### 00:9995

Initialize the stage-control bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:9995   8   8   STZ $1FAE         ; Clear the event stage.
00:9998   8   8   STZ $1FAF         ; Reset fortress progression.
00:999B   8   8   STZ $1FB0
00:999E   8   8   STZ $1FB1
00:99A1   8   8   STZ $1FB2
00:99A4   8   8   STZ $1FB3         ; Clear the checkpoint override initially. Its later value still matters.
```

### 00:99F9

Choose the outer stage-control phase.

```asm
; Source    M   X   Instruction       Interpretation
00:99F9   8   8   LDX $D1           ; Load the raw phase byte.
00:99FB   8   8   JMP ($99FE,X)     ; Offsets two and four select admission and stage loading.
```

### 00:9A3D

Enter the stage-selection actor from the outer controller.

```asm
; Source    M   X   Instruction       Interpretation
00:9A3D   8   8   JMP $C203         ; Transfer to the menu dispatcher with its own direct page.
```

### 00:9A40

Dispatch the stage-admission phase.

```asm
; Source    M   X   Instruction       Interpretation
00:9A40   8   8   LDX $D2           ; Load the nested offset.
00:9A42   8   8   JMP ($9A45,X)     ; Three words select the initial check, presentation or checkpoint initialization.
```

### 00:9A4B

Install the direct admission path.

```asm
; Source    M   X   Instruction       Interpretation
00:9A4B   8   8   STZ $1FD5         ; Initialize the presentation flag.
00:9A4E   8   8   LDX $1FAE
00:9A51   8   8   BNE $00:9A5D      ; Nonzero stages, including $0E, first test the table at $891D.
00:9A53   8   8   LDA #$01
00:9A55   8   8   STA $1FD5         ; The zero table result returns here and sets the flag.
00:9A58   8   8   LDA #$04
00:9A5A   8   8   STA $D2           ; Write four for the next admission dispatch.
00:9A5C   8   8   RTS
```

### 00:9A5D

Check whether this stage needs the presentation path.

```asm
; Source    M   X   Instruction       Interpretation
00:9A5D   8   8   LDA $891D,X       ; Stage $0E reads zero at $06:892B. Stage $0B also reads zero at $06:8928.
00:9A60   8   8   BEQ $00:9A53      ; Branch to $9A53 and bypass both later tests.
00:9A62   8   8   JSR $A49D         ; Other stages may call the shared progress lookup.
00:9A65   8   8   LDX $1FAE
00:9A68   8   8   AND $892C,X
00:9A6B   8   8   BNE $00:9A53      ; A set mask also chooses the direct path.
00:9A6D   8   8   LDA #$02
00:9A6F   8   8   STA $D2           ; The remaining cases select presentation offset two.
00:9A71   8   8   RTS
```

### 00:9A75

Initialize the checkpoint before stage entry.

```asm
; Source    M   X   Instruction       Interpretation
00:9A75   8   8   STZ $1FB5         ; Clear $1FB5 before any override.
00:9A78   8   8   LDA $1FB3
00:9A7B   8   8   BEQ $00:9A82      ; A zero $1FB3 leaves the initial point at zero.
00:9A7D   8   8   LDA #$04
00:9A7F   8   8   STA $1FB5         ; A nonzero flag would write four, beyond the final stage row.
00:9A82   8   8   JSR $A3BC         ; Continue setup after the selector store.
```

### 00:9ABC

Use a local alias for a secondary lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:9ABC   8   8   LDA $1FAE         ; Read the actual stage.
00:9ABF   8   8   CMP #$0E
00:9AC1   8   8   BNE $00:9AC5      ; Only $0E uses the alias.
00:9AC3   8   8   LDA #$0B          ; Put $0B into A without writing it to $1FAE.
00:9AC5   8   8   ASL A
00:9AC6   8   8   CLC
00:9AC7   8   8   ADC #$04          ; Double the alias and add four, giving $1A.
00:9AC9   8   8   TAY
00:9ACA   8   8   JSR $B47A         ; Pass that offset in Y.
00:9ACD   8   8   LDA #$04
00:9ACF   8   8   STA $D1           ; Select phase four.
00:9AD1   8   8   STZ $D2           ; Clear the nested phase and the subordinate step.
00:9AD3   8   8   STZ $D3
00:9AD5   8   8   RTS
```

### 00:9AD6

Dispatch the stage-loading phase.

```asm
; Source    M   X   Instruction       Interpretation
00:9AD6   8   8   LDX $D2           ; Load the nested phase cleared by stage entry or retry.
00:9AD8   8   8   JMP ($9ADB,X)     ; Offset zero selects the first loader step.
```

### 00:9AED

Separate initial loading from the scroll updates.

```asm
; Source    M   X   Instruction       Interpretation
00:9AED   8   8   LDX $D3
00:9AEF   8   8   BNE $00:9B5C      ; Nonzero $D3 skips directly to $9B5C.
00:9AF1   8   8   LDA #$02
00:9AF3   8   8   LDX #$00
00:9AF5   8   8   JSL $7E26A6       ; Invoke the service in work RAM at $7E:26A6. The target is not a ROM bus address.
00:9AF9   8   8   LDA #$01
00:9AFB   8   8   STA $7F4C
00:9AFE   8   8   INC $D3           ; Advance the step so the next update uses the scrolling path.
00:9B00   8   8   LDX #$00
00:9B02   8   8   JSR $87D7
00:9B05   8   8   LDX #$01
00:9B07   8   8   JSR $87D7
00:9B0A   8   8   LDY #$20
00:9B0C   8   8   JSR $B47A
00:9B0F   8   8   JSR $86F5
00:9B12   8   8   JSR $8162
00:9B15   8   8   LDA #$00
00:9B17   8   8   STA $7F8400
00:9B1B   8   8   REP #$20          ; Widen A for a two-byte state copy.
00:9B1D  16   8   LDA $09D6
00:9B20  16   8   STA $7F8406       ; Save the work word.
00:9B24  16   8   SEP #$20          ; Return to byte A.
00:9B26   8   8   LDY #$2A
00:9B28   8   8   JSR $B47A
00:9B2B   8   8   JSR $8162         ; Continue to the event-cache flag.
```

### 00:9B2E

Use the full loader on both sides of the cache test.

```asm
; Source    M   X   Instruction       Interpretation
00:9B2E   8   8   LDA $1FB6
00:9B31   8   8   BNE $00:9B3C      ; Skip clearing the event cache if it was already initialized.
00:9B33   8   8   STZ $1FE0
00:9B36   8   8   STZ $1FE1
00:9B39   8   8   JSR $DD5E         ; Clear runtime rows on the first path.
00:9B3C   8   8   JSR $A1C9         ; Both paths call the full loader.
00:9B3F   8   8   LDA #$01
00:9B41   8   8   STA $1FB6         ; Mark the cache initialized after return.
```

### 00:9B44

Set up camera entry motion relative to the selected checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:9B44   8   8   REP #$20          ; Use word coordinates.
00:9B46  16   8   LDA $1E60
00:9B49  16   8   STA $D6           ; Save the loaded camera Y in $D6.
00:9B4B  16   8   SEC
00:9B4C  16   8   SBC #$0100        ; Subtract 256 pixels.
00:9B4F  16   8   STA $1E60         ; Initial temporary Y is 1280, 1536 or zero for alternate points zero through two.
00:9B52  16   8   SEC
00:9B53  16   8   SBC #$0020        ; Subtract a further 32 pixels for the paired position.
00:9B56  16   8   STA $1E7C         ; At the last point the paired word wraps to $FFE0.
00:9B59  16   8   SEP #$20          ; Restore byte A.
00:9B5B   8   8   RTS
```

### 00:9B5C

Advance the camera by 32 pixels per invocation.

```asm
; Source    M   X   Instruction       Interpretation
00:9B5C   8   8   REP #$21          ; Widen A and clear carry.
00:9B5E  16   8   LDA $1E60
00:9B61  16   8   ADC #$0020
00:9B64  16   8   STA $1E60         ; Store the new camera Y before comparing.
00:9B67  16   8   CMP $D6
00:9B69  16   8   BEQ $00:9B6D      ; Equality still takes the scrolling tail.
00:9B6B  16   8   BPL $00:9B72      ; Only a positive, nonzero difference proceeds to final placement on this path.
00:9B6D  16   8   SEP #$20
00:9B6F   8   8   JMP $DE3A         ; The first eight additions from target minus 256 include the equality update and use this tail.
```

### 00:9B72

Clamp the overshoot and initialize the player.

```asm
; Source    M   X   Instruction       Interpretation
00:9B72  16   8   LDA $D6           ; Read the target after the ninth unperturbed addition.
00:9B74  16   8   STA $1E60         ; Restore camera Y to the target.
00:9B77  16   8   STA $1E7C         ; Restore the paired Y too.
00:9B7A  16   8   SEP #$20          ; Switch back to byte A.
00:9B7C   8   8   JSL $04DBA6
00:9B80   8   8   PHD
00:9B81   8   8   PEA $09D8
00:9B84   8   8   PLD               ; Install player D=$09D8.
00:9B85   8   8   JSL $00E5CC       ; Reload the selected player record.
00:9B89   8   8   PLD               ; Restore the previous direct page.
00:9B8A   8   8   LDA #$01
00:9B8C   8   8   STA $1F45
00:9B8F   8   8   STA $1F4F
00:9B92   8   8   LDA #$02
00:9B94   8   8   STA $D2           ; Advance the stage-loader phase.
00:9B96   8   8   STZ $D3           ; Reset the subordinate step.
```

### 00:9D1C

Inspect the checkpoint rewrite during retry.

```asm
; Source    M   X   Instruction       Interpretation
00:9D1C   8   8   LDA $1FB4
00:9D1F   8   8   BEQ $00:9D56      ; A zero counter diverts before the restart setup.
00:9D21   8   8   DEC $1FB4         ; Consume one remaining unit.
00:9D24   8   8   LDA #$04
00:9D26   8   8   STA $D1           ; Select phase four with zero nested states.
00:9D28   8   8   STZ $D2
00:9D2A   8   8   STZ $D3
00:9D2C   8   8   JSR $8641         ; Run the shared reset.
00:9D2F   8   8   LDA $1FAE
00:9D32   8   8   CMP #$0C
00:9D34   8   8   BNE $00:9D40      ; Stage fourteen skips the rewrite because only $0C passes this comparison.
00:9D36   8   8   LDA $1FB5
00:9D39   8   8   BEQ $00:9D40      ; Stage $0C also preserves zero.
00:9D3B   8   8   LDA #$01
00:9D3D   8   8   STA $1FB5         ; The write of one is specific to a nonzero $0C checkpoint.
```

### 00:A1C9

Resolve the checkpoint and load the resource selectors.

```asm
; Source    M   X   Instruction       Interpretation
00:A1C9   8   8   REP #$10          ; Use word indexes while retaining a byte accumulator.
00:A1CB   8  16   LDA #$A0
00:A1CD   8  16   STA $09FF
00:A1D0   8  16   REP #$10          ; This shared entry also forces wide indexes.
00:A1D2   8  16   LDA #$09
00:A1D4   8  16   STA $00CF
00:A1D7   8  16   LDA #$51
00:A1D9   8  16   STA $2107
00:A1DC   8  16   LDA #$59
00:A1DE   8  16   STA $2108
00:A1E1   8  16   STZ $09D1
00:A1E4   8  16   JSR $E601         ; Resolve a displacement from the current stage and point.
00:A1E7   8  16   LDA $A8E4,X
00:A1EA   8  16   STA $1F18         ; Alternate object selectors are 0, 4 and 6.
00:A1ED   8  16   LDA $A8E5,X
00:A1F0   8  16   STA $1F19         ; Every alternate background selector is zero.
00:A1F3   8  16   LDA $A8E6,X       ; Read the sole byte that differs between the paired records.
00:A1F6   8  16   STA $1F1A         ; For point two, stage $0E writes zero while $0B writes one.
00:A1F9   8  16   LDA $A8E7,X
00:A1FC   8  16   STA $1F1B         ; All alternate records supply three here.
00:A1FF   8  16   SEP #$10          ; Restore byte indexes.
```

### 00:A282

Call the camera initializer from stage setup.

```asm
; Source    M   X   Instruction       Interpretation
00:A282   8   8   JSR $E552         ; Read the same stage and checkpoint pair for camera placement.
```

### 00:A2EF

Build the event directory.

```asm
; Source    M   X   Instruction       Interpretation
00:A2EF   8   8   JSR $DD75         ; The builder indexes by the stored event stage.
```

### 00:C203

Dispatch the stage-selection actor.

```asm
; Source    M   X   Instruction       Interpretation
00:C203   8   8   PHD
00:C204   8   8   PEA $1E58
00:C207   8   8   PLD               ; Install D=$1E58.
00:C208   8   8   LDX $01           ; Load the current menu phase.
00:C20A   8   8   JSR ($C228,X)     ; Offset $0C in the word table reaches $00:C510.
00:C20D   8   8   PLD
```

### 00:C434

Check whether this update can process a menu selection.

```asm
; Source    M   X   Instruction       Interpretation
00:C434   8   8   SEP #$20          ; Keep A byte sized for the menu helpers.
00:C436   8   8   JSL $0380C8
00:C43A   8   8   JSL $03810B
00:C43E   8   8   JSL $03815A
00:C442   8   8   JSL $03822D
00:C446   8   8   JSL $0384B1
00:C44A   8   8   JSL $038000       ; The next branch consumes the zero flag from the shared helper.
00:C44E   8   8   BNE $00:C48E      ; Zero clear reaches the confirmation gate. The other path updates the cursor.
```

### 00:C450

Redirect a changed selection away from $3F below the threshold.

```asm
; Source    M   X   Instruction       Interpretation
00:C450   8   8   LDA $29
00:C452   8   8   CMP $2A
00:C454   8   8   BEQ $00:C487      ; An unchanged selection skips the adjustment.
00:C456   8   8   LDA $2C
00:C458   8   8   CMP #$08
00:C45A   8   8   BCS $00:C472      ; At or above eight, the changed selection can remain $3F.
00:C45C   8   8   LDA $29
00:C45E   8   8   CMP #$3F
00:C460   8   8   BNE $00:C481      ; Other selections require no adjustment.
00:C462   8   8   CMP $2A
00:C464   8   8   BCS $00:C46B      ; Use the previous selection to choose the direction.
00:C466   8   8   SEC
00:C467   8   8   SBC #$09          ; Below the threshold, one direction subtracts nine.
00:C469   8   8   BRA $00:C46E      ; Join the corrected selection store.
```

### 00:C46B

Apply the opposite cursor correction.

```asm
; Source    M   X   Instruction       Interpretation
00:C46B   8   8   CLC
00:C46C   8   8   ADC #$09          ; The other direction adds nine.
00:C46E   8   8   STA $29           ; Store the corrected selection.
00:C470   8   8   BRA $00:C481      ; Join the cursor update.
```

### 00:C472

Accept the changed cursor at or above eight.

```asm
; Source    M   X   Instruction       Interpretation
00:C472   8   8   LDA $29
00:C474   8   8   CMP #$3F
00:C476   8   8   BNE $00:C47C      ; Differentiate $3F from the other entries.
00:C478   8   8   LDA #$02
00:C47A   8   8   BRA $00:C47E      ; Keep the selection and store mode two.
```

### 00:C47C

Publish the selected menu entry.

```asm
; Source    M   X   Instruction       Interpretation
00:C47C   8   8   LDA #$04
00:C47E   8   8   STA $1E99         ; Store the mode.
00:C481   8   8   STZ $26
00:C483   8   8   LDA $29
00:C485   8   8   STA $2A           ; Remember the current selection for comparison next time.
00:C487   8   8   STA $0DCC         ; Copy it to the two menu objects.
00:C48A   8   8   STA $0E0E
00:C48D   8   8   RTS
```

### 00:C48E

Check whether a confirmation first needs to set the choice flag.

```asm
; Source    M   X   Instruction       Interpretation
00:C48E   8   8   LDA $2C
00:C490   8   8   CMP #$08
00:C492   8   8   BNE $00:C4AD      ; Values other than eight proceed directly to the lookup.
00:C494   8   8   LDA $1EBF
00:C497   8   8   BNE $00:C4AD      ; At exactly eight an existing choice flag also permits lookup.
00:C499   8   8   LDA $29
00:C49B   8   8   CMP #$3F
00:C49D   8   8   BEQ $00:C4A3      ; With a clear flag, entry $3F selects $FF for the first pass.
00:C49F   8   8   LDA #$01
00:C4A1   8   8   BRA $00:C4A5      ; Other entries write one.
```

### 00:C4A3

Latch the first pass without selecting a stage yet.

```asm
; Source    M   X   Instruction       Interpretation
00:C4A3   8   8   LDA #$FF
00:C4A5   8   8   STA $1EBF         ; Save the flag rather than changing the event stage.
00:C4A8   8   8   STZ $1EC1         ; Reset the companion byte.
00:C4AB   8   8   BRA $00:C481      ; Return through the cursor update and defer the table lookup.
```

### 00:C4AD

Separate direct choices from the special entries.

```asm
; Source    M   X   Instruction       Interpretation
00:C4AD   8   8   LDX $29           ; Read the selection byte from the menu direct page.
00:C4AF   8   8   LDA $9C0C,X       ; Entry $3F reads $FF from $06:9C4B.
00:C4B2   8   8   BMI $00:C4BE      ; Only negative entries reach the special test.
00:C4B4   8   8   STA $1FAE         ; A regular selection writes a stage directly.
00:C4B7   8   8   LDA #$01
00:C4B9   8   8   STA $1EBF
00:C4BC   8   8   BRA $00:C4F5      ; Skip the fortress substitution.
```

### 00:C4BE

Identify the fortress entry.

```asm
; Source    M   X   Instruction       Interpretation
00:C4BE   8   8   CMP #$FF
00:C4C0   8   8   BEQ $00:C4CF      ; Only $FF enters the progression mapping.
```

### 00:C4CF

Map fortress progression to a stage proposal.

```asm
; Source    M   X   Instruction       Interpretation
00:C4CF   8   8   LDA #$FF
00:C4D1   8   8   STA $1EBF         ; Record the special choice.
00:C4D4   8   8   LDA $1FAF         ; Read fortress progression.
00:C4D7   8   8   CMP #$04
00:C4D9   8   8   BCC $00:C4DF      ; Values below four select the additive path.
00:C4DB   8   8   LDA #$05
00:C4DD   8   8   BRA $00:C4E2      ; Other values use $05 and skip the addition.
```

### 00:C4DF

Substitute the Vile-alive stage before loading.

```asm
; Source    M   X   Instruction       Interpretation
00:C4DF   8   8   CLC
00:C4E0   8   8   ADC #$0A          ; Progression one plus ten gives stage eleven.
00:C4E2   8   8   STA $1FAE         ; Write the ordinary stage first.
00:C4E5   8   8   CMP #$0B
00:C4E7   8   8   BNE $00:C4F5      ; Only $0B reaches the Vile bit check.
00:C4E9   8   8   LDA $1FD8
00:C4EC   8   8   BIT #$10          ; Test bit $10 independently of completion bit $20.
00:C4EE   8   8   BNE $00:C4F5      ; A set destruction bit keeps stage $0B.
00:C4F0   8   8   LDA #$0E
00:C4F2   8   8   STA $1FAE         ; A clear bit writes $0E. This is the event and checkpoint index.
```

### 00:C4F5

Advance the menu state.

```asm
; Source    M   X   Instruction       Interpretation
00:C4F5   8   8   LDA #$0C
00:C4F7   8   8   STA $01           ; Select phase $0C.
00:C4F9   8   8   STZ $02           ; Clear both nested phase bytes.
00:C4FB   8   8   STZ $03
00:C4FD   8   8   LDA $29
00:C4FF   8   8   STA $1FD6         ; Save the selected menu entry separately from the stage.
```

### 00:C510

Run the post-selection helpers.

```asm
; Source    M   X   Instruction       Interpretation
00:C510   8   8   JSL $0380C8
00:C514   8   8   JSL $03810B
00:C518   8   8   JSL $03815A
00:C51C   8   8   JSL $03822D       ; The nested phase dispatch at $C520 follows these calls.
```

### 00:C520

Dispatch the nested phase of the accepted menu choice.

```asm
; Source    M   X   Instruction       Interpretation
00:C520   8   8   LDX $02           ; Load the byte displacement.
00:C522   8   8   JMP ($C525,X)     ; Entry six runs the final countdown.
```

### 00:C52D

Seed the transition counters.

```asm
; Source    M   X   Instruction       Interpretation
00:C52D   8   8   SEP #$30          ; Force byte registers.
00:C52F   8   8   LDA #$02
00:C531   8   8   STA $26           ; Initialize the two-tick divider.
00:C533   8   8   LDA #$0E
00:C535   8   8   STA $28           ; Seed the final countdown at fourteen.
00:C537   8   8   LDA #$08
00:C539   8   8   STA $27           ; Set the intermediate count to eight.
00:C53B   8   8   LDA #$17
00:C53D   8   8   STA $00C1
00:C540   8   8   STZ $00C9
00:C543   8   8   LDA #$3F
00:C545   8   8   STA $00CA
00:C548   8   8   LDA #$02
00:C54A   8   8   STA $02           ; Select the first alternating step.
00:C54C   8   8   STZ $03           ; Clear its subordinate byte.
00:C54E   8   8   RTS
```

### 00:C54F

Advance the alternating step.

```asm
; Source    M   X   Instruction       Interpretation
00:C54F   8   8   LDA #$1F
00:C551   8   8   STA $00CB
00:C554   8   8   STA $00CC
00:C557   8   8   STA $00CD
00:C55A   8   8   LDA #$04
00:C55C   8   8   STA $02           ; Select nested state four.
00:C55E   8   8   RTS
```

### 00:C55F

Repeat the intermediate step until its counter expires.

```asm
; Source    M   X   Instruction       Interpretation
00:C55F   8   8   STZ $00CB
00:C562   8   8   STZ $00CC
00:C565   8   8   STZ $00CD
00:C568   8   8   DEC $27           ; Decrement the count initialized to eight.
00:C56A   8   8   BEQ $00:C571      ; On zero proceed to the final transition.
00:C56C   8   8   LDA #$02
00:C56E   8   8   STA $02           ; Otherwise repeat state two.
00:C570   8   8   RTS
```

### 00:C571

Enter the final transition substate.

```asm
; Source    M   X   Instruction       Interpretation
00:C571   8   8   STZ $00C9
00:C574   8   8   STZ $00CA
00:C577   8   8   PEA $0000
00:C57A   8   8   PLD               ; Use D=0 for the setup call.
00:C57B   8   8   LDA #$08
00:C57D   8   8   JSR $81C0
00:C580   8   8   PEA $1E58
00:C583   8   8   PLD               ; Restore the menu page $1E58.
00:C584   8   8   LDY #$04
00:C586   8   8   JSR $8561
00:C589   8   8   LDA #$06
00:C58B   8   8   STA $02           ; Store six, selecting $C58E.
00:C58D   8   8   RTS
```

### 00:C58E

Wait for the countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:C58E   8   8   DEC $26           ; Decrement the short counter.
00:C590   8   8   BEQ $00:C593      ; Only zero allows the second decrement.
00:C592   8   8   RTS
```

### 00:C593

Finish a countdown step.

```asm
; Source    M   X   Instruction       Interpretation
00:C593   8   8   LDA #$02
00:C595   8   8   STA $26           ; Reload the short counter with two.
00:C597   8   8   LDA $28
00:C599   8   8   STA $00B4
00:C59C   8   8   DEC A
00:C59D   8   8   STA $28           ; Store the decremented second counter.
00:C59F   8   8   BMI $00:C5A2      ; The negative result leaves the menu.
00:C5A1   8   8   RTS
```

### 00:C5A2

Advance the outer controller to stage admission.

```asm
; Source    M   X   Instruction       Interpretation
00:C5A2   8   8   SEP #$30          ; Force byte A and byte indexes.
00:C5A4   8   8   INC $00D1         ; Increment the outer phase twice, moving zero to two.
00:C5A7   8   8   INC $00D1
00:C5AA   8   8   STZ $00D2         ; Clear the nested phase at $D2 and its subordinate bytes.
00:C5AD   8   8   STZ $00D3
00:C5B0   8   8   STZ $00D4
00:C5B3   8   8   STZ $00D5
00:C5B6   8   8   LDA #$51
00:C5B8   8   8   STA $2107         ; Restore the register before returning.
00:C5BB   8   8   RTS
```

### 00:DD75

Select the source event stream independently of layout.

```asm
; Source    M   X   Instruction       Interpretation
00:DD75   8   8   PHB
00:DD76   8   8   PHD
00:DD77   8   8   PHP               ; Save caller status.
00:DD78   8   8   REP #$20
00:DD7A  16   8   LDA #$0000
00:DD7D  16   8   TCD               ; Set D to zero for scratch.
00:DD7E  16   8   SEP #$30          ; Set byte widths.
00:DD80   8   8   LDA #$3C
00:DD82   8   8   PHA
00:DD83   8   8   PLB               ; Install DB=$3C explicitly.
00:DD84   8   8   LDA $1FAE
00:DD87   8   8   ASL A             ; Double the stage to obtain the byte displacement.
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20          ; Widen only A.
00:DD8B  16   8   LDA $CE4B,X       ; Read $FBD2 at $3C:CE67 for row fourteen, or $F5BE at $3C:CE61 for row eleven.
00:DD8E  16   8   STA $10           ; Store the stream cursor.
```

### 00:E552

Load camera X and Y and initialize the top bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:E552   8   8   PHP
00:E553   8   8   SEP #$20          ; Use a byte accumulator.
00:E555   8   8   REP #$10          ; Use word indexes.
00:E557   8  16   JSR $E601         ; Resolve the record again.
00:E55A   8  16   LDA $A903,X
00:E55D   8  16   STA $1E99         ; All three records select secondary camera mode two.
00:E560   8  16   REP #$20          ; Use 16-bit coordinates.
00:E562  16  16   LDA $A8EC,X
00:E565  16  16   STA $1E5D         ; Write camera X.
00:E568  16  16   STA $1E7A
00:E56B  16  16   STA $00B5
00:E56E  16  16   LDA $A8EE,X
00:E571  16  16   STA $1E60         ; Write camera Y.
00:E574  16  16   STA $1E7C
00:E577  16  16   STA $00B7
00:E57A  16  16   STA $1E6A         ; Initialize the first top bound from Y.
00:E57D  16  16   STA $1E78         ; Set the second top bound to that same value.
```

### 00:E5CC

Read the checkpoint for player placement.

```asm
; Source    M   X   Instruction       Interpretation
00:E5CC   8   8   PHP               ; Preserve caller status.
00:E5CD   8   8   SEP #$20          ; Force byte A.
00:E5CF   8   8   REP #$10          ; Force word indexes.
00:E5D1   8  16   JSR $E601         ; Resolve the current point independently of the camera read.
00:E5D4   8  16   LDA $A901,X
00:E5D7   8  16   STA $64           ; Initialize the delay to twelve.
00:E5D9   8  16   LDA $A902,X
00:E5DC   8  16   STA $69           ; Copy $40 to player +$69.
00:E5DE   8  16   REP #$20          ; Read positions as words.
00:E5E0  16  16   LDA $A8E8,X
00:E5E3  16  16   STA $05           ; Write integer X without changing the preceding fraction.
00:E5E5  16  16   LDA $A8EA,X
00:E5E8  16  16   STA $08           ; Write integer Y.
00:E5EA  16  16   PLP               ; Restore entry widths.
```

### 00:E5EB

Return to stage setup.

```asm
; Source    M   X   Instruction       Interpretation
00:E5EB   8   8   RTL               ; The caller shown at $9B85 supplies byte registers.
```

### 00:E601

Resolve two little-endian byte offsets relative to $06:A8E4.

```asm
; Source    M   X   Instruction       Interpretation
00:E601   8  16   REP #$20          ; Widen A. The caller has already widened indexes.
00:E603  16  16   LDA $1FB5
00:E606  16  16   AND #$00FF        ; Discard the high byte of the checkpoint load.
00:E609  16  16   ASL A
00:E60A  16  16   STA $0000         ; Save twice the checkpoint in absolute scratch.
00:E60D  16  16   LDA $1FAE
00:E610  16  16   AND #$00FF        ; Keep only the event stage byte.
00:E613  16  16   ASL A             ; Stage $0E yields byte offset $1C.
00:E614  16  16   TAX
00:E615  16  16   LDA $A8E4,X       ; Read $0082 at $06:A900 for this row.
00:E618  16  16   CLC
00:E619  16  16   ADC $0000         ; Add zero, two or four to obtain the word index for the point.
00:E61C  16  16   TAX
00:E61D  16  16   LDA $A8E4,X       ; Read $06C8, $06E8 or $0708 at $06:A966, A968 or A96A.
00:E620  16  16   TAX               ; Return the displacement in X without checking bounds.
00:E621  16  16   SEP #$20          ; Restore byte A while retaining word indexes.
00:E623   8  16   RTS
```

### 02:D58A

Retain the marker inside an extended camera rectangle.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20          ; Use 16-bit coordinate differences.
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract camera X.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040        ; Bias by 64 pixels.
02:D596  16   8   CMP #$0180
02:D599  16   8   BCS $02:D5A8      ; Unsigned values at least 384 return carry set without checking Y.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract camera Y.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040        ; Add the 64-pixel bias.
02:D5A5  16   8   CMP #$0160        ; Carry clears for biased Y below 352. The combined window is [-64,320) by [-64,288) relative to the camera.
02:D5A8  16   8   SEP #$20          ; Restore byte A while preserving carry.
02:D5AA   8   8   RTL
```

### 02:D917

Release the linked event row and slot status.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Widen indexes.
02:D91B   8  16   LDX $0C           ; Read the marker offset.
02:D91D   8  16   BEQ $02:D928      ; Zero skips the external clear.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Install data bank $7E.
02:D924   8  16   STZ $0000,X       ; Clear the single linked byte.
02:D927   8  16   PLB               ; Restore the prior bank.
02:D928   8  16   REP #$20          ; Widen A.
02:D92A  16  16   STZ $00           ; Clear the status and initialization pair.
02:D92C  16  16   STZ $02           ; Clear the next word, including the axis flag.
02:D92E  16  16   STZ $0E           ; Clear the final status word.
02:D930  16  16   SEP #$20          ; Return with byte A and word indexes.
02:D932   8  16   RTL
```

### 3D:FF1D

Reject equal and older points at initialization.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF1D   8   8   LDA $01
3D:FF1F   8   8   BNE $3D:FF38      ; An initialized slot skips the progression test.
3D:FF21   8   8   INC $01           ; Mark the slot initialized.
3D:FF23   8   8   LDA $0B
3D:FF25   8   8   AND #$3F          ; Keep the low six parameter bits.
3D:FF27   8   8   CMP $1FB5
3D:FF2A   8   8   BEQ $3D:FF2E      ; An equal point retires.
3D:FF2C   8   8   BCS $3D:FF32      ; Carry after excluding equality means a greater point.
3D:FF2E   8   8   JML $02D917       ; Retire lower or equal points.
```

### 3D:FF32

Cache the axis and compare integer X.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF32   8   8   LDA $0B
3D:FF34   8   8   AND #$40          ; Extract bit 6. It is clear in both alternate markers.
3D:FF36   8   8   STA $02           ; Save the axis choice.
3D:FF38   8   8   REP #$20          ; Widen A, leaving indexes byte sized.
3D:FF3A  16   8   LDX $02
3D:FF3C  16   8   BNE $3D:FF45      ; Nonzero selects Y.
3D:FF3E  16   8   LDA $05
3D:FF40  16   8   CMP $09DD         ; Compare marker X with player X. Equality sets carry.
3D:FF43  16   8   BRA $3D:FF4A      ; Join the common carry test.
```

### 3D:FF45

Write the checkpoint only on the selected side.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF45  16   8   LDA $08
3D:FF47  16   8   CMP $09E0         ; Compare marker Y to player Y on the other axis.
3D:FF4A  16   8   SEP #$20          ; Restore byte A without disturbing carry.
3D:FF4C   8   8   LDA #$00
3D:FF4E   8   8   ROR A             ; Rotate the comparison carry into bit 7.
3D:FF4F   8   8   EOR $0B           ; XOR with the event parameter to select the permitted side.
3D:FF51   8   8   AND #$80
3D:FF53   8   8   BNE $3D:FF60      ; A mismatch reaches the retention test.
3D:FF55   8   8   LDA $0B
3D:FF57   8   8   AND #$3F          ; Remove the axis and side bits.
3D:FF59   8   8   STA $1FB5         ; Write the point directly without a second progression test or immediate resource reload.
3D:FF5C   8   8   JML $02D917       ; Retire after the write.
```

### 3D:FF60

Test camera retention only on the waiting side.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF60   8   8   JSL $02D58A       ; Query the extended camera bounds.
3D:FF64   8   8   BCC $3D:FF6A      ; Carry clear retains the marker.
3D:FF66   8   8   JML $02D917       ; Carry set retires the marker.
```

### 3D:FF6A

Keep the waiting marker active.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF6A   8   8   RTL               ; Return without modifying the checkpoint.
```

### 80:DB5D

Dispatch nonempty type 2 event slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DB5D   8   8   REP #$20
80:DB5F  16   8   LDA #$1D18        ; Start at $1D18.
80:DB62  16   8   TCD               ; Install the current slot as D.
80:DB63  16   8   SEP #$30          ; Restore byte widths on each iteration.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; Skip empty slots.
80:DB69   8   8   LDA $0A
80:DB6B   8   8   ASL A             ; Double ID $0B to obtain byte displacement $16.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; The word at $80:F6E5 selects $80:F743.
```

### 80:DB70

Advance the small-slot scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB70   8   8   REP #$21          ; Clear carry and widen A. The incoming index width is immaterial until the next SEP.
80:DB72  16   8   TDC
80:DB73  16   8   ADC #$0010        ; Advance sixteen bytes.
80:DB76  16   8   CMP #$1E18
80:DB79  16   8   BCC $80:DB62      ; Stop at $1E18 exclusive.
80:DB7B  16   8   SEP #$30          ; Restore byte widths.
80:DB7D   8   8   RTS
```

### 80:DB7E

Recognize the restricted pass over the same slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DB7E   8   8   REP #$20
80:DB80  16   8   LDA #$1D18        ; Start at the same address.
80:DB83  16   8   TCD
80:DB84  16   8   SEP #$30          ; Restore byte sizes.
80:DB86   8   8   LDA $00
80:DB88   8   8   BPL $80:DB91      ; This pass requires status bit 7.
80:DB8A   8   8   LDA $0A
80:DB8C   8   8   ASL A             ; Double the ID.
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; The same table supplies the checkpoint stub.
```

### 80:F743

Call the checkpoint handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F743   8   8   JSL $3DFF1D       ; Use the direct page of the event slot.
80:F747   8   8   RTS               ; Return to the near dispatcher after the long call.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-checkpoints/README.md`
- `docs/levels/native-stage-variants.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/native-event-handlers-source.json`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`
- `XSharp/Engine/IO/LevelPackage.cs`
- `XSharp/Engine/IO/JsonLevelLoader.cs`
- `tools/parity/extract_native_event_handlers.py`

## Open questions

- These are static paths in the supplied revision. No controller route, event-slot availability, actual camera trajectory, or successful death and restart was measured. The camera arithmetic assumes no intervening corrections.
- A nonzero $1FB3 would replace the initial zero with index four, outside the three-record row. No evidence here establishes this flag on the alternate route. Incoming DB=$06 is supported by reset and matching table contents, not a runtime trace.
- The native marker tests progression at initialization. The documented XSharp safeguard rechecks progression when the marker is delivered. Whether a waiting marker can become stale on this route is unverified.
- The exact user input and producer of the menu count at +$2C were not traced. The changed-cursor check and the confirmation check have distinct predicates.
