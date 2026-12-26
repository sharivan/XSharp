# X2 — Rightod hunting timer, direction words and weather transitions

Entry `$02:C289` at file offset `$014289` in the unheadered image. The pursuit path in x2-actor-rightod calls the current weather step at $02:C25E before testing attachment. A busy attachment byte $1F60, zero player HP after masking, or failed overlap all continue at $02:C289. This routine reuses the stored player position even when HP is zero. The eight-bit countdown triggers a new velocity on the first hunting visit, then every fifteen moving visits. A and indexes are bytes on entry, D selects the type 3 ID $27 slot, DBR=$06 and decimal is clear. Absolute scratch is shared with the direction resolver. Collision descriptors and script choices change at distinct boundaries.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rightod | +$02 | 1 | Free-body action 0 opening, 2 hunting, 4 folding and 6 falling. | `02:C1F6`, `02:C245`, `02:C2E2`, `02:C34D`, `02:C37C` |
| Rightod | +$03 | 1 | Even substep for local word tables, a simple latch during descent. | `02:C203`, `02:C218`, `02:C224`, `02:C25C`, `02:C317`, `02:C354`, `02:C36D` |
| Rightod | +$0F | 1 | Negative animation marker ends opening, form changes and folding. | `02:C22B`, `02:C2F0`, `02:C308`, `02:C331` |
| Rightod | +$1A | 2 | Signed horizontal velocity word. | `02:C2A0`, `02:C358` |
| Rightod | +$1C | 2 | Signed upward velocity word. | `02:C2A8`, `02:C35D` |
| Rightod | +$1E | 2 | Gravity followed by horizontal acceleration. | `02:C361`, `02:C365` |
| Rightod | +$20 | 2 | Collision descriptor in bank $06. Closed $CA2E, active $CA1A, charged $CA24. | `02:C231`, `02:C235`, `02:C337`, `02:C33B`, `02:C5EB`, `02:C5EF`, `02:C5F8`, `02:C5FC` |
| Rightod | +$2B | 1 | Current contact bit two gates folding. | `02:C374` |
| Rightod | +$2F | 1 | Set on opening and cleared when folded. Further interpretation is pending. | `02:C23B`, `02:C33D` |
| Rightod | +$35 | 1 | Aim countdown. Initial one, repeat fifteen. | `02:C239`, `02:C289`, `02:C28F` |
| Rightod | +$36 | 1 | Charged state committed on the script marker. | `02:C214`, `02:C2CA`, `02:C2D3`, `02:C2DC`, `02:C5E7`, `02:C5F4` |
| Low WRAM | $0000 | 2 | Signed input restored for the final subtraction. | `02:C59A`, `02:C5A3`, `02:C5B1` |
| Low WRAM | $0002 | 2 | Original sign bit, then arithmetic quarter. | `02:C5A0`, `02:C5A7`, `02:C5AB`, `02:C5AE`, `02:C5B5` |
| Low WRAM | $1F53 | 1 | Applied weather. Two parks the actor, three charges it, other values request ordinary activity. | `02:C21B`, `02:C2BF`, `02:C344` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:C1FB` | `03 C2` | `02` | `02:C203` | `02:C1F8` | Open from the seed. |
| `02:C1FD` | `4A C2` | `02` | `02:C24A` | `02:C1F8` | Hunt in the corridor. |
| `02:C1FF` | `17 C3` | `02` | `02:C317` | `02:C1F8` | Fold and wait for weather. |
| `02:C201` | `52 C3` | `02` | `02:C352` | `02:C1F8` | Drop back to terrain. |
| `02:C208` | `0E C2` | `02` | `02:C20E` | `02:C205` | Start closed. |
| `02:C20A` | `1B C2` | `02` | `02:C21B` | `02:C205` | Wait for a weather change. |
| `02:C20C` | `27 C2` | `02` | `02:C227` | `02:C205` | Advance through the opening marker. |
| `02:C2B1` | `BB C2` | `02` | `02:C2BB` | `02:C25E` | Poll weather. |
| `02:C2B3` | `E7 C2` | `02` | `02:C2E7` | `02:C25E` | Start charge. |
| `02:C2B5` | `EC C2` | `02` | `02:C2EC` | `02:C25E` | Complete charge on marker. |
| `02:C2B7` | `FF C2` | `02` | `02:C2FF` | `02:C25E` | Start discharge. |
| `02:C2B9` | `04 C3` | `02` | `02:C304` | `02:C25E` | Complete discharge on marker. |
| `02:C31C` | `22 C3` | `02` | `02:C322` | `02:C319` | Start folding. |
| `02:C31E` | `2D C3` | `02` | `02:C32D` | `02:C319` | Commit the closed body. |
| `02:C320` | `44 C3` | `02` | `02:C344` | `02:C319` | Wait until weather changes. |
| `02:C211` | `90 C6 08` | encoded | `08:C690` | `02:C210` | Initialize script $19. |
| `02:C228` | `73 C6 08` | encoded | `08:C673` | `02:C227` | Advance the opening script. |
| `02:C240` | `90 C6 08` | encoded | `08:C690` | `02:C23F` | Initialize the uncharged flying script. |
| `02:C292` | `6A DD 08` | encoded | `08:DD6A` | `02:C291` | Resolve one of 32 directions from the slot to the stored player coordinates. |
| `02:C29E` | `9A C5` | `02` | `02:C59A` | `02:C29D` | Subtract the signed arithmetic quarter while preserving X. |
| `02:C2A6` | `9A C5` | `02` | `02:C59A` | `02:C2A5` | Apply the same asymmetric signed rounding. |
| `02:C2AD` | `AF D9 00` | encoded | `00:D9AF` | `02:C2AC` | Add horizontal and subtract upward velocity in 1/256-pixel units. Both old and fresh vectors move. |
| `02:C2BC` | `73 C6 08` | encoded | `08:C673` | `02:C2BB` | Advance the current flight animation before reading weather. |
| `02:C2EA` | `DA C5` | `02` | `02:C5DA` | `02:C2E9` | Initialize script $16 and advance by two to substep four. |
| `02:C2ED` | `73 C6 08` | encoded | `08:C673` | `02:C2EC` | Advance the charge script. |
| `02:C2F7` | `90 C6 08` | encoded | `08:C690` | `02:C2F6` | Start the charged script $0C. |
| `02:C2FD` | `E3 C5` | `02` | `02:C5E3` | `02:C2FC` | Commit the charged descriptor and substep zero. |
| `02:C302` | `DA C5` | `02` | `02:C5DA` | `02:C301` | Initialize script $1B and advance to substep eight. |
| `02:C305` | `73 C6 08` | encoded | `08:C673` | `02:C304` | Advance the discharge script. |
| `02:C30F` | `90 C6 08` | encoded | `08:C690` | `02:C30E` | Resume script $12. |
| `02:C315` | `F2 C5` | `02` | `02:C5F2` | `02:C314` | Restore the uncharged descriptor and substep zero. |
| `02:C325` | `90 C6 08` | encoded | `08:C690` | `02:C324` | Initialize script $14. |
| `02:C32E` | `73 C6 08` | encoded | `08:C673` | `02:C32D` | Advance script $14. |
| `02:C36A` | `90 C6 08` | encoded | `08:C690` | `02:C369` | Select the uncharged flying script. |
| `02:C371` | `5E CD 08` | encoded | `08:CD5E` | `02:C370` | Resolve live foreground contact. |
| `02:C382` | `8D D9 00` | encoded | `00:D98D` | `02:C381` | Subtract the gravity byte before integrating both position axes. |
| `02:C5DB` | `90 C6 08` | encoded | `08:C690` | `02:C5DA` | Use the caller’s byte script ID. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F324` | `037324` | `02:C29A`, `02:C2A2` | 32 | 4 | 2 + 2 | 128 | Signed horizontal and upward words at offsets 4*code and 4*code+2 for all 32 directions from north clockwise. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:C1F6

Free-body action dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
02:C1F6   8   8   LDX $02           ; Use an even offset into four words.
02:C1F8   8   8   JMP ($C1FB,X)     ; Tail dispatch from the outer controller. Each handler returns to $02:C1CA.
```

### 02:C203

Opening substeps.

```asm
; Source    M   X   Instruction       Interpretation
02:C203   8   8   LDX $03
02:C205   8   8   JMP ($C208,X)     ; Index the three opening words with +$03.
```

### 02:C20E

Start uncharged and closed.

```asm
; Source    M   X   Instruction       Interpretation
02:C20E   8   8   LDA #$19
02:C210   8   8   JSL $08C690       ; Initialize script $19.
02:C214   8   8   STZ $36           ; Clear the charged form latch.
02:C216   8   8   LDA #$02
02:C218   8   8   STA $03           ; Post the weather wait for the next visit.
02:C21A   8   8   RTS
```

### 02:C21B

Hold while weather is two.

```asm
; Source    M   X   Instruction       Interpretation
02:C21B   8   8   LDA $1F53
02:C21E   8   8   CMP #$02
02:C220   8   8   BEQ $02:C226      ; Equality holds the animation without advancing.
02:C222   8   8   LDA #$04
02:C224   8   8   STA $03           ; All other values request advancement starting next visit.
02:C226   8   8   RTS
```

### 02:C227

Opening marker switches to hunting.

```asm
; Source    M   X   Instruction       Interpretation
02:C227   8   8   JSL $08C673       ; Advance the opening script.
02:C22B   8   8   LDA $0F
02:C22D   8   8   BPL $02:C249      ; N clear waits another visit.
02:C22F   8   8   LDA #$1A
02:C231   8   8   STA $20           ; Select the uncharged $06:CA1A descriptor.
02:C233   8   8   LDA #$CA
02:C235   8   8   STA $21
02:C237   8   8   LDA #$01
02:C239   8   8   STA $35           ; One schedules the first aim on the next nonattached visit.
02:C23B   8   8   STA $2F           ; Set the active-form byte.
02:C23D   8   8   LDA #$12
02:C23F   8   8   JSL $08C690       ; Initialize the uncharged flying script.
02:C243   8   8   LDA #$02
02:C245   8   8   STA $02           ; Advance to action two and substep zero.
02:C247   8   8   STZ $03
02:C249   8   8   RTS
```

### 02:C25C

In-corridor dispatch before the previously reviewed latch check.

```asm
; Source    M   X   Instruction       Interpretation
02:C25C   8   8   LDX $03
02:C25E   8   8   JSR ($C2B1,X)     ; Even offset chooses a weather substep. It can change action before returning to the current hunting visit.
```

### 02:C289

Moving visit. Only a successful latch skips this countdown after weather processing.

```asm
; Source    M   X   Instruction       Interpretation
02:C289   8   8   DEC $35           ; Decrement before testing. An uninitialized zero wraps to 255.
02:C28B   8   8   BNE $02:C2AC      ; Reuse both existing velocity words while the new timer is nonzero.
02:C28D   8   8   LDA #$0F
02:C28F   8   8   STA $35           ; Install fifteen on a new aim.
02:C291   8   8   JSL $08DD6A       ; Resolve one of 32 directions from the slot to the stored player coordinates.
02:C295   8   8   ASL A
02:C296   8   8   ASL A             ; Two shifts turn the result into an unsigned byte offset from 0 through 124.
02:C297   8   8   TAX
02:C298   8   8   REP #$20          ; Read two signed words using byte X.
02:C29A  16   8   LDA $F324,X       ; Load horizontal speed.
02:C29D  16   8   JSR $C59A         ; Subtract the signed arithmetic quarter while preserving X.
02:C2A0  16   8   STA $1A
02:C2A2  16   8   LDA $F326,X       ; Load upward speed, positive toward smaller Y.
02:C2A5  16   8   JSR $C59A         ; Apply the same asymmetric signed rounding.
02:C2A8  16   8   STA $1C
02:C2AA  16   8   SEP #$20
02:C2AC   8   8   JSL $00D9AF       ; Add horizontal and subtract upward velocity in 1/256-pixel units. Both old and fresh vectors move.
02:C2B0   8   8   RTS
```

### 02:C2BB

Weather sample and non-rain response.

```asm
; Source    M   X   Instruction       Interpretation
02:C2BB   8   8   JSL $08C673       ; Advance the current flight animation before reading weather.
02:C2BF   8   8   LDA $1F53
02:C2C2   8   8   CMP #$02
02:C2C4   8   8   BEQ $02:C2DC      ; Two requests dormancy or a prior discharge.
02:C2C6   8   8   CMP #$03
02:C2C8   8   8   BEQ $02:C2D3      ; Three requests the charged form.
02:C2CA   8   8   LDA $36
02:C2CC   8   8   BEQ $02:C2E6      ; Other values keep an uncharged body unchanged.
02:C2CE   8   8   LDA #$06
02:C2D0   8   8   STA $03           ; A charged body schedules discharge for the next visit.
02:C2D2   8   8   RTS
```

### 02:C2D3

Rain admission.

```asm
; Source    M   X   Instruction       Interpretation
02:C2D3   8   8   LDA $36
02:C2D5   8   8   BNE $02:C2E6      ; Already charged returns to the ordinary overlap check.
02:C2D7   8   8   LDA #$02
02:C2D9   8   8   STA $03           ; Post substep two to charge.
02:C2DB   8   8   RTS
```

### 02:C2DC

Dormant weather while hunting.

```asm
; Source    M   X   Instruction       Interpretation
02:C2DC   8   8   LDA $36
02:C2DE   8   8   BNE $02:C2CE      ; Discharge a charged body before a later dormant test.
02:C2E0   8   8   LDA #$06
02:C2E2   8   8   STA $02           ; Schedule the drop. The current callback still returns through overlap and possibly motion.
02:C2E4   8   8   STZ $03
02:C2E6   8   8   RTS               ; Shared no-change return for the weather and marker tests.
```

### 02:C2E7

Charge start.

```asm
; Source    M   X   Instruction       Interpretation
02:C2E7   8   8   LDA #$16
02:C2E9   8   8   JMP $C5DA         ; Initialize script $16 and advance by two to substep four.
```

### 02:C2EC

Charge completion.

```asm
; Source    M   X   Instruction       Interpretation
02:C2EC   8   8   JSL $08C673       ; Advance the charge script.
02:C2F0   8   8   LDA $0F
02:C2F2   8   8   BPL $02:C2E6      ; Hold until a negative marker.
02:C2F4   8   8   LDA #$0C
02:C2F6   8   8   JSL $08C690       ; Start the charged script $0C.
02:C2FA   8   8   LDA #$00
02:C2FC   8   8   JMP $C5E3         ; Commit the charged descriptor and substep zero.
```

### 02:C2FF

Discharge start.

```asm
; Source    M   X   Instruction       Interpretation
02:C2FF   8   8   LDA #$1B
02:C301   8   8   JMP $C5DA         ; Initialize script $1B and advance to substep eight.
```

### 02:C304

Discharge completion.

```asm
; Source    M   X   Instruction       Interpretation
02:C304   8   8   JSL $08C673       ; Advance the discharge script.
02:C308   8   8   LDA $0F
02:C30A   8   8   BPL $02:C2E6      ; Wait for a negative marker.
02:C30C   8   8   LDA #$12
02:C30E   8   8   JSL $08C690       ; Resume script $12.
02:C312   8   8   LDA #$00
02:C314   8   8   JMP $C5F2         ; Restore the uncharged descriptor and substep zero.
```

### 02:C317

Grounded fold and rest substeps.

```asm
; Source    M   X   Instruction       Interpretation
02:C317   8   8   LDX $03
02:C319   8   8   JMP ($C31C,X)     ; Dispatch among three local words.
```

### 02:C322

Begin the fold.

```asm
; Source    M   X   Instruction       Interpretation
02:C322   8   8   LDA #$14
02:C324   8   8   JSL $08C690       ; Initialize script $14.
02:C328   8   8   LDA #$02
02:C32A   8   8   STA $03           ; Schedule substep two without advancing the script yet.
02:C32C   8   8   RTS
```

### 02:C32D

Switch to the resting descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:C32D   8   8   JSL $08C673       ; Advance script $14.
02:C331   8   8   LDA $0F
02:C333   8   8   BPL $02:C343      ; N clear continues waiting.
02:C335   8   8   LDA #$2E
02:C337   8   8   STA $20           ; Write the closed $06:CA2E descriptor pointer.
02:C339   8   8   LDA #$CA
02:C33B   8   8   STA $21
02:C33D   8   8   STZ $2F           ; Clear the active-form field.
02:C33F   8   8   LDA #$04
02:C341   8   8   STA $03           ; Switch to the weather wait.
02:C343   8   8   RTS
```

### 02:C344

Wake on any value except two.

```asm
; Source    M   X   Instruction       Interpretation
02:C344   8   8   LDA $1F53
02:C347   8   8   CMP #$02
02:C349   8   8   BEQ $02:C351      ; Remain in the stationary folded pose.
02:C34B   8   8   LDA #$00
02:C34D   8   8   STA $02           ; Restart action zero and clear its substep.
02:C34F   8   8   STZ $03
02:C351   8   8   RTS
```

### 02:C352

Set up the return to ground without moving.

```asm
; Source    M   X   Instruction       Interpretation
02:C352   8   8   LDA $03
02:C354   8   8   BNE $02:C370      ; Substep one and every other nonzero value test terrain.
02:C356   8   8   REP #$20
02:C358  16   8   STZ $1A           ; Zero horizontal speed.
02:C35A  16   8   LDA #$0400
02:C35D  16   8   STA $1C           ; Post upward speed 1024.
02:C35F  16   8   SEP #$20
02:C361   8   8   STZ $1F
02:C363   8   8   LDA #$40
02:C365   8   8   STA $1E           ; Gravity 64 subpixels. Horizontal acceleration is zero.
02:C367   8   8   LDA #$12
02:C369   8   8   JSL $08C690       ; Select the uncharged flying script.
02:C36D   8   8   INC $03           ; Advance to substep one, a simple nonzero latch.
02:C36F   8   8   RTS
```

### 02:C370

Probe current position before a vertical step.

```asm
; Source    M   X   Instruction       Interpretation
02:C370   8   8   JSL $08CD5E       ; Resolve live foreground contact.
02:C374   8   8   LDA $2B
02:C376   8   8   BIT #$04
02:C378   8   8   BEQ $02:C381      ; Only bit two selects the floor response.
02:C37A   8   8   LDA #$04
02:C37C   8   8   STA $02           ; Start fold action four without zeroing the old vertical speed word.
02:C37E   8   8   STZ $03
02:C380   8   8   RTS
```

### 02:C381

Airborne movement.

```asm
; Source    M   X   Instruction       Interpretation
02:C381   8   8   JSL $00D98D       ; Subtract the gravity byte before integrating both position axes.
02:C385   8   8   RTS
```

### 02:C59A

Component reduction with word A and preserved index.

```asm
; Source    M   X   Instruction       Interpretation
02:C59A  16   8   STA $0000         ; Save the signed original in absolute scratch.
02:C59D  16   8   AND #$8000        ; Save just its sign bit at $0002.
02:C5A0  16   8   STA $0002
02:C5A3  16   8   LDA $0000
02:C5A6  16   8   LSR A
02:C5A7  16   8   ORA $0002         ; Reinsert the sign after the first logical shift.
02:C5AA  16   8   LSR A
02:C5AB  16   8   ORA $0002         ; Repeat to obtain the arithmetic quarter, rounded toward negative infinity.
02:C5AE  16   8   STA $0002
02:C5B1  16   8   LDA $0000
02:C5B4  16   8   SEC
02:C5B5  16   8   SBC $0002         ; Subtract the quarter from the original with carry set. Return the signed result in A.
02:C5B8  16   8   RTS
```

### 02:C5DA

Shared start for both form changes.

```asm
; Source    M   X   Instruction       Interpretation
02:C5DA   8   8   JSL $08C690       ; Use the caller’s byte script ID.
02:C5DE   8   8   INC $03           ; Advance the substep by one word-table entry.
02:C5E0   8   8   INC $03
02:C5E2   8   8   RTS
```

### 02:C5E3

Commit charged form.

```asm
; Source    M   X   Instruction       Interpretation
02:C5E3   8   8   STA $03           ; Accept the returned substep from A.
02:C5E5   8   8   LDA #$01
02:C5E7   8   8   STA $36           ; Set the charged flag.
02:C5E9   8   8   LDA #$24
02:C5EB   8   8   STA $20           ; Write $06:CA24 as separate low and high bytes.
02:C5ED   8   8   LDA #$CA
02:C5EF   8   8   STA $21
02:C5F1   8   8   RTS
```

### 02:C5F2

Commit ordinary form.

```asm
; Source    M   X   Instruction       Interpretation
02:C5F2   8   8   STA $03           ; Accept the returned substep from A.
02:C5F4   8   8   STZ $36           ; Clear the charge flag.
02:C5F6   8   8   LDA #$1A
02:C5F8   8   8   STA $20           ; Restore $06:CA1A as two byte writes.
02:C5FA   8   8   LDA #$CA
02:C5FC   8   8   STA $21
02:C5FE   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rightod.md`
- `docs/parity/native-code/x2/x2-actor-sky-farmer.md`
- `docs/parity/native-code/x2/x2-actor-weather-seed.md`
- `docs/parity/native-code/x2/x2-shared-08dd85.md`
- `docs/enemies/native/review/X2-Rightod.md`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Rightod.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RightodMotion.cs`
- `XSharp.Tests/X2RightodReviewTests.cs`
- `tools/parity/test_x2_bank02_actors.py`

## Open questions

- The probe maps stage 2, activates Sky Farmer event 74 ($29:DCFD) at (3384,296) and uses camera (3284,221), player (3424,360), weather three and ordinary enemy dispatches numbered from zero. The $24 capsule releases on 39. On 62 it hits terrain and produces $27 in $0D98. The same pass initializes the body at (3420,419). The 55 opening advances complete on 119. Select (3548,419) before 120 to get eastward 384 subpixels per visit. The next aims occur on 135, 150, 165 and 180 even through the charge and discharge programs.
- Weather three produces $CA24 on 155. Switching to one on 156 restores $CA1A on 191. Switching to two on 192 selects action six but still moves that visit. Visit 193 sets upward speed 1024 without movement. Contact at (3529,404) on 221 starts folding while retaining $FD40 in the upward word. Visit 261 closes the box to $CA2E. Restore weather one on 300 to restart the opening. Terrain and scripts here come from the image. Weather, camera and player samples are inputs.
- rightod_target_samples forks the first hunting visit. With both HP=16 and $1F60=0, a centered player admits attachment with no motion. Either HP=$00 or $80 skips that overlap. The stored centered target then produces northward 384 subpixels, and a target 128 pixels east yields eastward 384. Rightod.UpdateController passes a null target if the player is unavailable or dying. RightodMotion.Step then chooses zero on the aim tick. This is a conditional difference if the enemy pass is admitted in that player state. Death-state scheduling, full scene physics and pixel timing remain open.
- All 32 directions match the folded quarter-wave values in RightodMotion.Aim in the isolated test. The signed reduction subtracts an arithmetic quarter, so -361 becomes -270 and +361 becomes +271. Confirm that the host uses the same stored last position during an unavailable-target transition before changing target lifetime.
