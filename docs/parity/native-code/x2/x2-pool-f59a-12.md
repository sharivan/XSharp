# X2 — Stage 04 type 0 selector $12 platform, rider transfer and timed descent

X2 USA. The 16-slot type 0 pass indexes bank $80 at $F59A. Selector $12 reaches $02:DF75. All eight placed instances are in stage $04 with parameter zero. Decimal record and integer X,Y pairs are 40 (1440,1584), 41 (1536,1616), 46 (1664,1552), 53 (2080,1600), 55 (2184,1568), 59 (2304,1544), 64 (2432,1600), and 67 (2544,1544). Initialization moves Y down 88 pixels. A low-seven-bit contact result starts a ten-count delay, followed on the next dispatch by arming a downward run. The first step comes on a later dispatch. For all eight placements the computed step count takes the platform to Y=1808 if the player stays within the active range. While descending, odd global ticks try to allocate a separate type 1 object. The rider can receive the platform displacement after the step. Distance expiry and completed runs both schedule release of the placement on a subsequent pass. The map, type, selector and parameter must remain separate in an editor. The event table for type 2 and the enemy table for type 3 do not describe this actor. In the normal schedule the type 0 pass at $80:CEE1 precedes the type 1 pass at $80:CF39. A newly claimed child can therefore initialize later in the same update. The child uses +$02=$10 to select $03:EBC3 via $03:EB18 after initialization. If bit 7 of its +$0F is set, it retires through $00:DB5C. Otherwise it advances its program, integrates motion and uses the type 1 camera path. The type 0 event tuples match events/native.json across the thirteen revision-checked X2 level packages. In record order, the eight travel counts are 136, 104, 168, 120, 152, 176, 120 and 176.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current slot direct page | +$00 | 1 | Occupancy flag. The normal loop accepts any nonzero value, the restricted loop only runs a controller with bit 7 set. | `80:CFA9`, `80:CFCB` |
| Current slot direct page | +$01 | 1 | Even main offsets 0 for initialization, 2 for active and 4 for release. | `02:DF75`, `02:DFB4`, `02:DFF9`, `02:E057` |
| Current slot direct page | +$02 | 1 | Active byte offsets 0 for contact wait, 2 for hold and 4 for descent. | `02:DFB6`, `02:DFE4`, `02:E00F`, `02:E03A` |
| Current slot direct page | +$03 | 1 | Cleared during initialization. No local read of this adjacent state byte. | `02:DFB8` |
| Current slot direct page | +$05 | 2 | Whole X word. Used for player distance, camera checks and child position. The fractional byte precedes this word. | `80:CFF3`, `02:E0C2`, `02:E0A6`, `00:D837` |
| Current slot direct page | +$08 | 2 | Whole Y word, initialized to placement Y plus 88. Descent adds one pixel per eligible step. | `02:DF98`, `02:E027`, `02:E0D3` |
| Current slot direct page | +$0A | 1 | Type 0 selector $12. The adjacent placement parameter at +$0B is zero for these records and is not consumed locally. | `80:D001` |
| Current slot direct page | +$0C | 2 | Optional event marker address in bank $7E. The release service clears the pointed byte before clearing the slot. | `02:E05A` |
| Current slot direct page | +$0E | 1 | Camera flags. Prior bit 7 is removed before dispatch. The camera test writes zero or $81. | `80:CFFF`, `00:D856`, `00:D882` |
| Current slot direct page | +$11 | 1 | Attribute byte copied from the shared mapping at $7F:8358. | `02:DF86`, `02:DF8A` |
| Current slot direct page | +$12 | 1 | Submission priority as a byte offset into a word table. Initialized to four. | `02:DF8E`, `00:D886` |
| Current slot direct page | +$16 | 1 | Sequence group $52 passed to the program initializer. | `02:DFA7`, `02:DFAB` |
| Current slot direct page | +$18 | 1 | Resource mapping byte read at $7F:8258. | `02:DF80`, `02:DF84` |
| Current slot direct page | +$1A | 2 | Signed 8.8 horizontal speed. Zero for this run. | `02:DF9F`, `02:E01C` |
| Current slot direct page | +$1C | 2 | Signed 8.8 upward speed. Zero on initialization and -256 raw during descent. | `02:DFA1`, `02:E021`, `02:E04E` |
| Current slot direct page | +$20 | 2 | Contact descriptor word $E6BA. The probe indexes its offsets and extents through the data bank. | `02:DF9D`, `02:DFDA` |
| Current slot direct page | +$22 | 2 | Saved whole X before a normal dispatch. | `80:CFF5`, `08:CD34` |
| Current slot direct page | +$24 | 2 | Saved whole Y before a normal dispatch. | `80:CFF9`, `08:CD40` |
| Current slot direct page | +$2C | 1 | Set to $80 before resolution. Low seven bits select the hold and rider transfer. | `02:DFCF`, `02:DFE2`, `02:DFE9`, `02:E002` |
| Current slot direct page | +$2D | 1 | Remaining steps computed modulo 256. Zero at entry ends descent without another step. | `02:E032`, `02:E03D`, `02:E042` |
| Current slot direct page | +$2E | 1 | Hold counter checked before decrement. Ten nonzero passes follow first contact before a separate arming pass. | `02:E00B`, `02:E012`, `02:E017` |
| Current slot direct page | +$2F | 1 | Independent 64 to 191 countdown. The transition to zero requests a cue and draws a new value. | `02:DFC0`, `02:DFCA`, `02:E0BD` |
| Shared low WRAM | $09CC | 1 | Global tick low bit. Only odd ticks attempt an allocation after movement. | `02:E062` |
| Shared low WRAM | $09D6 | 2 | Shared random state. An extra draw occurs only on successful child allocation. | `02:E097`, `02:E09B`, `02:E0B4` |
| Shared low WRAM | $09DD | 2 | Player integer X used for distance and rider transfer. | `02:E0C5`, `08:CD37`, `08:CD3A` |
| Shared low WRAM | $09E0 | 2 | Player integer Y used for distance and rider transfer. | `02:E0D6`, `08:CD43`, `08:CD46` |
| Shared low WRAM | $1F28 | 1 | Normal versus restricted type 0 pool selector, checked again inside the loop. | `80:CFB0`, `80:CFDE` |
| Shared low WRAM | $00EB | 1 | Number of records already submitted at this priority. The capacity check precedes the append. | `00:D8DA`, `00:D8EB` |
| Shared low WRAM | $07C0 | 64 | Thirty-two little-endian direct-page words addressed by twice the current count. | `00:D8E6` |
| Allocated type 1 child at X | +$00 | 1 | Set status to one on allocation. | `02:E06F` |
| Allocated type 1 child at X | +$01 | 3 | Initialize child main state zero, behavior offset $10 and adjacent byte zero. | `02:E07C`, `02:E081`, `02:E084` |
| Allocated type 1 child at X | +$05 | 2 | Randomized integer X. Fractional byte +$04 is not initialized here. | `02:E0A8` |
| Allocated type 1 child at X | +$08 | 2 | Fixed integer Y $06B0. Fractional byte +$07 is not initialized here. | `02:E0AE` |
| Allocated type 1 child at X | +$0A | 1 | Selector $10 in the separate type 1 pool. | `02:E074` |
| Allocated type 1 child at X | +$0B | 1 | Parameter $14 consumed on the first child dispatch. | `02:E079` |
| Allocated type 1 child at X | +$11 | 1 | Seed attributes $34. | `02:E089` |
| Allocated type 1 child at X | +$1A | 2 | Child horizontal speed zero. | `02:E094` |
| Allocated type 1 child at X | +$1C | 2 | Initial signed upward speed $0100 in 8.8 format. | `02:E091` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:DF7A` | `80 DF` | `02` | `02:DF80` | `02:DF77` | Main offset zero initializes a new platform. |
| `02:DF7C` | `BB DF` | `02` | `02:DFBB` | `02:DF77` | Main offset two runs contact and motion. |
| `02:DF7E` | `5A E0` | `02` | `02:E05A` | `02:DF77` | Main offset four releases the event and record. |
| `02:DFFC` | `02 E0` | `02` | `02:E002` | `02:DFE6` | Substate zero waits for contact. |
| `02:DFFE` | `12 E0` | `02` | `02:E012` | `02:DFE6` | Substate two waits out the delay and arms descent. |
| `02:E000` | `3D E0` | `02` | `02:E03D` | `02:DFE6` | Substate four steps or schedules end. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Priority four uses the third word in the shared program-bank table. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Snapshot and select the type 0 controller. |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | Select without a position snapshot. |
| `80:CFDB` | `34 D8 00` | encoded | `00:D834` | `80:CFDA` | Allow camera processing during the restricted pass. |
| `02:DFAC` | `90 C6 08` | encoded | `08:C690` | `02:DFAB` | Initialize the program with selector zero. |
| `02:DFB0` | `B4 E0` | `02` | `02:E0B4` | `02:DFAF` | First periodic countdown. |
| `02:DFBC` | `C0 E0` | `02` | `02:E0C0` | `02:DFBB` | Check both player distances. |
| `02:DFC7` | `1E 85 00` | encoded | `00:851E` | `02:DFC6` | Post a periodic request. |
| `02:DFCB` | `B4 E0` | `02` | `02:E0B4` | `02:DFCA` | Reload the expired counter. |
| `02:DFD2` | `7F CC 08` | encoded | `08:CC7F` | `02:DFD1` | Resolve player contact with the platform. |
| `02:DFDB` | `65 D8 08` | encoded | `08:D865` | `02:DFDA` | Repeat the overlap query after resolution. |
| `02:DFF0` | `2E CD 08` | encoded | `08:CD2E` | `02:DFEF` | Apply platform displacement to player coordinates. |
| `02:DFF4` | `34 D8 00` | encoded | `00:D834` | `02:DFF3` | Tail-call the camera service. |
| `02:E035` | `87 DF 08` | encoded | `08:DF87` | `02:E034` | Post the transition with the step count in A. |
| `02:E04B` | `1E 85 00` | encoded | `00:851E` | `02:E04A` | Post the multiple-of-64 request. |
| `02:E04F` | `AF D9 00` | encoded | `00:D9AF` | `02:E04E` | Integrate signed motion without gravity. |
| `02:E053` | `5E E0` | `02` | `02:E05E` | `02:E052` | Attempt a child in the same moving update. |
| `02:E05B` | `4B DB 00` | encoded | `00:DB4B` | `02:E05A` | Release the event marker and clear the slot. |
| `02:E06A` | `97 DA 00` | encoded | `00:DA97` | `02:E069` | Allocate a type 1 slot. |
| `02:E098` | `42 CB 08` | encoded | `08:CB42` | `02:E097` | Consume one random draw for child location. |
| `02:E0B5` | `42 CB 08` | encoded | `08:CB42` | `02:E0B4` | Consume one random draw for the periodic countdown. |
| `02:DF9B` | `BA E6` | `06` | `06:E6BA` | `02:DF9A` | The immediate word goes to +$20. Under the normal data-bank assumption of $06, the two offsets are 0 and -6, with half extents 16 and 90. The probe consumes these through DB-relative loads at $08:D8A5 onward. |
| `80:F5BE` | `26 F6` | `80` | `80:F626` | `80:D005` | Two-byte entry for selector $12 at $F59A plus twice the ID. The target is in program bank $80. |
| `80:F627` | `75 DF 02` | encoded | `02:DF75` | `80:F626` | The bridge uses a 24-bit program address. The local RTS consumes the caller return after the handler returns long. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CFA1

Visit allocated type 0 slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20          ; Set word A regardless of the incoming width.
80:CFA3  16   8   LDA #$1518
80:CFA6  16   8   TCD               ; Install the slot address in direct page. The back edge enters with word A.
80:CFA7  16   8   SEP #$30          ; Force byte A and indexes for occupancy and dispatch.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip free slots.
80:CFAD   8   8   JSR $CFF1         ; Call the position snapshot and table jump. Retirement can return with word X.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A nonzero global selector switches to the alternate stride test.
80:CFB5   8   8   REP #$21          ; Clear carry and widen A. This calculation uses no index register.
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Advance one $30-byte slot.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Stop before $1818, yielding sixteen records.
80:CFC0  16   8   SEP #$30          ; Restore byte widths on loop exit.
80:CFC2   8   8   RTS
```

### 80:CFC3

Restricted pass for the same type 0 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518        ; Start from the same first slot.
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30          ; Reassert M8/X8 even after retirement.
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE      ; Skip unallocated records.
80:CFCF   8   8   BPL $80:CFD6      ; Positive status permits only the conditional camera service.
80:CFD1   8   8   JSR $CFFB         ; Negative status takes the same dispatch without updating +$22 and +$24.
80:CFD4   8   8   BRA $80:CFDE      ; Join the alternate stride path.
```

### 80:CFD6

Decide whether a non-running object needs camera processing.

```asm
; Source    M   X   Instruction       Interpretation
80:CFD6   8   8   LDA $0E           ; Test bit 7 of the preceding camera result.
80:CFD8   8   8   BPL $80:CFDE
80:CFDA   8   8   JSL $00D834       ; Run only the shared camera path.
80:CFDE   8   8   LDA $1F28
80:CFE1   8   8   BEQ $80:CFB0      ; A cleared selector hands control back to the normal path.
80:CFE3   8   8   REP #$21
80:CFE5  16   8   TDC
80:CFE6  16   8   ADC #$0030        ; Use the same stride and exclusive end as the normal pass.
80:CFE9  16   8   CMP #$1818
80:CFEC  16   8   BCC $80:CFC8
80:CFEE  16   8   SEP #$30          ; Return with byte A and indexes.
80:CFF0   8   8   RTS
```

### 80:CFF1

Snapshot whole coordinates before a normal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20          ; Widen A while leaving X in byte mode.
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save integer X before this update.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Save integer Y for rider displacement.
```

### 80:CFFB

Select an actor by its local type 0 ID.

```asm
; Source    M   X   Instruction       Interpretation
80:CFFB  16   8   SEP #$20          ; Normal entry has word A, restricted entry has byte A. Both continue in byte mode.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear the previous high camera flag.
80:D001   8   8   LDA $0A           ; Take the slot selector.
80:D003   8   8   ASL A             ; Double the byte to select a word in bank $80.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; The indirect jump reuses the JSR return address. ID $12 selects $80:F5BE.
```

### 80:F626

Enter the bank 02 controller and return to the pool loop.

```asm
; Source    M   X   Instruction       Interpretation
80:F626   8   8   JSL $02DF75       ; Direct page addresses a type 0 record. M8/X8 on entry.
80:F62A   8   8   RTS               ; The release path has M8/X16. RTS is width independent.
```

### 02:DF75

Select the main state.

```asm
; Source    M   X   Instruction       Interpretation
02:DF75   8   8   LDX $01           ; The stored value is an even byte offset.
02:DF77   8   8   JMP ($DF7A,X)     ; Three program-bank words begin at $02:DF7A. The selected routine returns long.
```

### 02:DF80

Initialize attributes and priority.

```asm
; Source    M   X   Instruction       Interpretation
02:DF80   8   8   LDA $7F8258       ; Read the shared resource mapping for index $58.
02:DF84   8   8   STA $18           ; Copy the first mapping byte.
02:DF86   8   8   LDA $7F8358
02:DF8A   8   8   STA $11           ; Copy the paired attribute byte.
02:DF8C   8   8   LDA #$04
02:DF8E   8   8   STA $12           ; Select byte offset four in the camera submission table.
02:DF90   8   8   REP #$20          ; Use 16-bit A for positions and motion.
```

### 02:DF92

Offset Y and install contact and motion words.

```asm
; Source    M   X   Instruction       Interpretation
02:DF92  16   8   LDA $08
02:DF94  16   8   CLC
02:DF95  16   8   ADC #$0058        ; Add 88 to the placed whole Y. Leave the fractional byte unchanged.
02:DF98  16   8   STA $08
02:DF9A  16   8   LDA #$E6BA
02:DF9D  16   8   STA $20           ; Store the 16-bit contact descriptor address $E6BA.
02:DF9F  16   8   STZ $1A           ; Clear horizontal velocity.
02:DFA1  16   8   STZ $1C           ; Clear vertical velocity.
02:DFA3  16   8   SEP #$20          ; Restore byte A.
```

### 02:DFA5

Start sequence zero and initialize the active state.

```asm
; Source    M   X   Instruction       Interpretation
02:DFA5   8   8   LDA #$52
02:DFA7   8   8   STA $16           ; Select program group $52.
02:DFA9   8   8   LDA #$00
02:DFAB   8   8   JSL $08C690       ; The service saves flags and DB, restoring both at $08:C6D8..C6DA.
02:DFAF   8   8   JSR $E0B4         ; Initialize the independent random countdown.
02:DFB2   8   8   LDA #$02
02:DFB4   8   8   STA $01           ; Start the active state on the next pass.
02:DFB6   8   8   STZ $02           ; Initialize the contact-wait substate.
02:DFB8   8   8   STZ $03           ; Clear the adjacent state byte.
02:DFBA   8   8   RTL
```

### 02:DFBB

Apply range and periodic gates before contact.

```asm
; Source    M   X   Instruction       Interpretation
02:DFBB   8   8   JSR $E0C0         ; Return with byte A. Carry set reports an out-of-range axis.
02:DFBE   8   8   BCS $02:DFF7      ; Schedule retirement without counting down, moving or submitting to the camera.
02:DFC0   8   8   DEC $2F           ; This decrement runs during waiting, delay and descent alike.
02:DFC2   8   8   BNE $02:DFCD
02:DFC4   8   8   LDA #$70
02:DFC6   8   8   JSL $00851E       ; Request the periodic cue only on transition to zero.
02:DFCA   8   8   JSR $E0B4         ; Reload independently of the movement state.
02:DFCD   8   8   LDA #$80
02:DFCF   8   8   STA $2C           ; Reset contact to $80 before the two contact services.
02:DFD1   8   8   JSL $08CC7F       ; Shared response may move the player and set bit zero of +$2C at $08:CCE7. Its PLP restores M8/X8.
02:DFD5   8   8   REP #$10          ; Use a full player address in X.
```

### 02:DFD7

Probe contact again after shared resolution.

```asm
; Source    M   X   Instruction       Interpretation
02:DFD7   8  16   LDX #$09D8        ; Supply the player base as the second contact record.
02:DFDA   8  16   JSL $08D865       ; A missing descriptor clears carry. The probe tests the two extents on both axes.
02:DFDE   8  16   SEP #$10          ; Return X to byte width without changing carry.
```

### 02:DFE0

Fold the second contact into the substate selection.

```asm
; Source    M   X   Instruction       Interpretation
02:DFE0   8   8   BCC $02:DFE4      ; Carry clear leaves any earlier bit-zero result intact.
02:DFE2   8   8   INC $2C           ; Increment the entire byte. Two positive tests can leave $82.
02:DFE4   8   8   LDX $02           ; Load the substate offset directly.
02:DFE6   8   8   JSR ($DFFC,X)     ; A local indexed call lets all three substates share the post-motion carry path.
```

### 02:DFE9

Carry a rider after the substate has run.

```asm
; Source    M   X   Instruction       Interpretation
02:DFE9   8   8   LDA $2C
02:DFEB   8   8   AND #$7F          ; Ignore bit 7. Either low contact contribution enables transfer.
02:DFED   8   8   BEQ $02:DFF3      ; Skip transfer if all seven low bits are clear.
02:DFEF   8   8   JSL $08CD2E       ; Add the platform change in whole X and Y to player words $09DD and $09E0.
02:DFF3   8   8   JML $00D834       ; Tail-call the common camera test. Even a substate scheduling release reaches this point.
```

### 02:DFF7

Defer release on distance failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DFF7   8   8   LDA #$04
02:DFF9   8   8   STA $01           ; Write main offset four and leave the slot allocated until its next call.
02:DFFB   8   8   RTL
```

### 02:E002

Wait for a low contact contribution.

```asm
; Source    M   X   Instruction       Interpretation
02:E002   8   8   LDA $2C
02:E004   8   8   AND #$7F          ; Mask away the high flag.
02:E006   8   8   BNE $02:E009      ; A nonzero result takes the one-time delay setup.
02:E008   8   8   RTS               ; No contact leaves the state unchanged.
```

### 02:E009

Start the hold.

```asm
; Source    M   X   Instruction       Interpretation
02:E009   8   8   LDA #$0A
02:E00B   8   8   STA $2E           ; Set the delay to ten eligible decrements.
02:E00D   8   8   LDA #$02
02:E00F   8   8   STA $02           ; Select the delay handler for the next active call.
02:E011   8   8   RTS
```

### 02:E012

Check the hold before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
02:E012   8   8   LDA $2E
02:E014   8   8   BEQ $02:E01A      ; Zero at entry arms descent immediately. Contact is not retested here.
02:E016   8   8   DEC A
02:E017   8   8   STA $2E           ; The transition from one to zero still returns without arming.
02:E019   8   8   RTS
```

### 02:E01A

Calculate the bounded travel count.

```asm
; Source    M   X   Instruction       Interpretation
02:E01A   8   8   REP #$20
02:E01C  16   8   STZ $1A           ; Keep X stationary.
02:E01E  16   8   LDA #$FF00
02:E021  16   8   STA $1C           ; Store signed -$0100. The step service subtracts this word from Y.
02:E023  16   8   LDA #$06B0
02:E026  16   8   SEC
02:E027  16   8   SBC $08           ; Subtract current whole Y from $06B0.
02:E029  16   8   CLC
02:E02A  16   8   ADC #$0060        ; Add $60. The expression is $0710 minus current Y.
02:E02D  16   8   AND #$00FF        ; Keep the low eight bits, including wrap outside the placed range.
02:E030  16   8   SEP #$20          ; Narrow A before storing the count.
```

### 02:E032

Post the transition request and select descent.

```asm
; Source    M   X   Instruction       Interpretation
02:E032   8   8   STA $2D           ; Store the low-byte step count.
02:E034   8   8   JSL $08DF87       ; The service receives this count in A, supplies X=3 and Y=1, writes $1E89 and sets bit 0 of $1E88. It restores status at $08:DFA7.
02:E038   8   8   LDA #$04
02:E03A   8   8   STA $02           ; Set descent offset four without performing a step yet.
02:E03C   8   8   RTS
```

### 02:E03D

Count a descending step, process periodic requests and move.

```asm
; Source    M   X   Instruction       Interpretation
02:E03D   8   8   LDA $2D
02:E03F   8   8   BEQ $02:E055      ; A zero count on entry schedules end instead of movement.
02:E041   8   8   DEC A
02:E042   8   8   STA $2D           ; Commit one decrement before testing periodicity.
02:E044   8   8   AND #$3F          ; The low six bits select every multiple of 64, including the final zero.
02:E046   8   8   BNE $02:E04E
02:E048   8   8   LDA #$71
02:E04A   8   8   JSL $00851E       ; Request the step cue. The service saves status and both indexes.
02:E04E   8   8   JSL $00D9AF       ; The fixed-point integrator adds signed X speed and subtracts signed Y speed. PHP and PLP preserve widths.
02:E052   8   8   JMP $E05E         ; Continue with the child attempt using the current local return address.
```

### 02:E055

Schedule release when travel is exhausted.

```asm
; Source    M   X   Instruction       Interpretation
02:E055   8   8   LDA #$04
02:E057   8   8   STA $01           ; Change the main state. The caller still processes the rider and camera once.
02:E059   8   8   RTS
```

### 02:E05A

Release the event and slot.

```asm
; Source    M   X   Instruction       Interpretation
02:E05A   8   8   JML $00DB4B       ; $00:DB4B clears the bank $7E marker if +$0C is nonzero, then clears words +$00, +$02 and +$0E. Its RTL leaves M8/X16.
```

### 02:E05E

Attempt at most one effect after a step.

```asm
; Source    M   X   Instruction       Interpretation
02:E05E   8   8   SEP #$20          ; Use byte A and word indexes for the allocation.
02:E060   8   8   REP #$10
02:E062   8  16   LDA $09CC
02:E065   8  16   BIT #$01
02:E067   8  16   BEQ $02:E0B1      ; Skip even ticks entirely.
02:E069   8  16   JSL $00DA97       ; Search the first free word in forty $20-byte records between $1818 and $1D18. Both outcomes have M8/X16.
02:E06D   8  16   BNE $02:E0B1      ; Nonzero reports exhaustion. Leave the movement and count change in place, with no random draw here.
```

### 02:E06F

Initialize the child in pool $F653.

```asm
; Source    M   X   Instruction       Interpretation
02:E06F   8  16   INC $0000,X       ; The allocator found a zero word. Increment just the status byte.
02:E072   8  16   LDA #$10
02:E074   8  16   STA $000A,X       ; Use type 1 ID $10. Its $80:F673 word gives bridge $80:F72B to $03:EAC3.
02:E077   8  16   LDA #$14
02:E079   8  16   STA $000B,X       ; Set parameter $14. The receiver consumes it at $03:EAC9 and clears it immediately.
02:E07C   8  16   STZ $0001,X       ; Start the child in its initialization branch.
02:E07F   8  16   LDA #$10
02:E081   8  16   STA $0002,X       ; Set the secondary selector to $10 for dispatch at $03:EB05.
02:E084   8  16   STZ $0003,X       ; Clear the next byte.
02:E087   8  16   LDA #$34
02:E089   8  16   STA $0011,X       ; Seed child attributes before the receiver merges its resource attributes.
02:E08C   8  16   REP #$20          ; Use word stores for speeds and whole coordinates.
```

### 02:E08E

Set effect speed and choose a horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
02:E08E  16  16   LDA #$0100
02:E091  16  16   STA $001C,X       ; Set upward speed to $0100.
02:E094  16  16   STZ $001A,X       ; Clear horizontal speed.
02:E097  16  16   JSL $08CB42       ; Update the shared random state. PHP and PLP at $08:CB42 and $08:CB5A preserve M16/X16 and X still addresses the child.
02:E09B  16  16   LDA $09D6
02:E09E  16  16   AND #$001F        ; Keep only the five low bits of the updated state.
02:E0A1  16  16   SEC
02:E0A2  16  16   SBC #$0010        ; Subtract sixteen for a signed offset from -16 through 15.
02:E0A5  16  16   CLC
02:E0A6  16  16   ADC $05
02:E0A8  16  16   STA $0005,X       ; Use whole platform X plus the offset.
02:E0AB  16  16   LDA #$06B0
02:E0AE  16  16   STA $0008,X       ; Use fixed Y=1712 regardless of the platform height. There is no parent pointer store.
```

### 02:E0B1

Return from the child attempt.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B1  16  16   SEP #$30          ; Failed and skipped attempts have M8, successful attempts M16. X is 16 bits on all three paths. Normalize both to byte width.
02:E0B3   8   8   RTS               ; Return directly to $02:DFE9.
```

### 02:E0B4

Reload the periodic countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B4   8   8   JSL $08CB42       ; Read the byte result of the same shared generator used by the child.
02:E0B8   8   8   AND #$7F          ; Keep seven low bits.
02:E0BA   8   8   CLC
02:E0BB   8   8   ADC #$40          ; Add 64 after clearing carry.
02:E0BD   8   8   STA $2F           ; Store a count between 64 and 191 inclusive.
02:E0BF   8   8   RTS
```

### 02:E0C0

Measure independent absolute player deltas.

```asm
; Source    M   X   Instruction       Interpretation
02:E0C0   8   8   REP #$20          ; Widen A, leaving byte indexes.
02:E0C2  16   8   LDA $05
02:E0C4  16   8   SEC
02:E0C5  16   8   SBC $09DD         ; Subtract player X from the platform X word.
02:E0C8  16   8   BPL $02:E0CE
02:E0CA  16   8   EOR #$FFFF        ; Negate negative deltas by complement and increment.
02:E0CD  16   8   INC A
02:E0CE  16   8   CMP #$0180
02:E0D1  16   8   BCS $02:E0E2      ; A horizontal separation of at least 384 skips Y with carry set.
02:E0D3  16   8   LDA $08
02:E0D5  16   8   SEC
02:E0D6  16   8   SBC $09E0         ; Compare whole Y coordinates only when horizontal separation passed.
02:E0D9  16   8   BPL $02:E0DF
02:E0DB  16   8   EOR #$FFFF
02:E0DE  16   8   INC A
02:E0DF  16   8   CMP #$0180        ; The same threshold applies to vertical separation. Equality is out of range.
02:E0E2  16   8   SEP #$20          ; Restore byte A without changing carry.
02:E0E4   8   8   RTS
```

### 08:CD2E

Apply the difference between current and saved platform coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2E   8   8   PHP
08:CD2F   8   8   REP #$20          ; Preserve the caller status around word arithmetic.
08:CD31  16   8   LDA $05
08:CD33  16   8   SEC
08:CD34  16   8   SBC $22           ; Take current X minus the saved X.
08:CD36  16   8   CLC
08:CD37  16   8   ADC $09DD
08:CD3A  16   8   STA $09DD         ; Add to player whole X.
08:CD3D  16   8   LDA $08
08:CD3F  16   8   SEC
08:CD40  16   8   SBC $24           ; Take current Y minus saved Y.
08:CD42  16   8   CLC
08:CD43  16   8   ADC $09E0
08:CD46  16   8   STA $09E0         ; Add to player whole Y. Neither operation touches the fractional byte.
08:CD49  16   8   SEP #$20
08:CD4B   8   8   PLP               ; Restore M8/X8 on this route.
```

### 08:CD4C

Return to the common camera tail.

```asm
; Source    M   X   Instruction       Interpretation
08:CD4C   8   8   RTL               ; Long return after applying both displacements.
```

### 00:D834

Test the camera rectangle without releasing the event.

```asm
; Source    M   X   Instruction       Interpretation
00:D834   8   8   REP #$20
00:D836  16   8   SEC
00:D837  16   8   LDA $05
00:D839  16   8   SBC $1E5D         ; Compute whole X relative to camera left.
00:D83C  16   8   CLC
00:D83D  16   8   ADC #$0060
00:D840  16   8   CMP #$01C0
00:D843  16   8   BCS $00:D854      ; Accept -96 through 351 in ordinary signed relative coordinates.
00:D845  16   8   SEC
00:D846  16   8   LDA $08
00:D848  16   8   SBC $1E60         ; Compute whole Y relative to camera top.
00:D84B  16   8   CLC
00:D84C  16   8   ADC #$0050
00:D84F  16   8   CMP #$0180
00:D852  16   8   BCC $00:D87E      ; Accept -80 through 303. Take the shared target with M16/X8.
00:D854  16   8   SEP #$20
00:D856   8   8   STZ $0E           ; Clear the camera byte on rejection. This path does not free a slot.
00:D858   8   8   RTL
```

### 00:D87E

Mark the accepted object and dispatch its priority.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20          ; Restore byte A at the shared accepted target.
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81 only for accepted objects.
00:D884   8   8   SEP #$30          ; Select with byte indexes.
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; A negative priority instead selects the fallback offset $0A.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Here +$12 was initialized to four, giving the word at $00:D893.
```

### 00:D8DA

Enqueue the accepted platform if space remains.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB         ; Read the count for this priority.
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; Capacity is 32. A full queue leaves the earlier $81 marker intact.
00:D8E1   8   8   ASL A             ; Convert the slot count to a word offset.
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Store the direct-page address, not a copied object.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Increment the count only after a successful append.
00:D8EE   8   8   RTL               ; Both outcomes restore byte A and use byte X.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/entity-proximity-activation.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.Enemies.X2/X2EventScanner.cs`
- `XSharp.Enemies.X2/X2ActorMotion.cs`
- `docs/bosses/X2.md`
- `docs/physics-small-object-phase.md`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `tools/parity/extract_native_event_handlers.py`

## Open questions

- Static control and slot review only. Camera admission, ordering under exceptional global modes and full-stage timing have no playback confirmation. The stage identifies the Flame Stag level. Platform is a functional description based on player transfer, not an asserted canonical name.
- The shared player resolver, random service, camera queue and effect interpreter are referenced by their call contracts. Exact collision outcomes depend on the two descriptor words and current player state. No animation, image or audio content was decoded.
- Bank $06 is inferred from the data-bank load at $00:8038..803B and the descriptor layout. No local bank byte accompanies $E6BA. With this bank the contact top lies eight pixels above placed Y, since 88 minus 6 minus 90 is -8. Alternate inherited bank contexts were not traced.
