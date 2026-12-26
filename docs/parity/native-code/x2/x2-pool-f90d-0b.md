# X2 — Paired bouncing shots and delayed position readers

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The uncharged table row for player selection $0A yields weapon $0B at $06:AF66. This selector belongs to the nine-slot $10D8 pool, outside the four stage event families. Its state table has six entries, with two aliases for the impact transition. A primary shot can request one same-ID subtype-one partner after its first sequence marker. Each successful shot reserves one of four $80-byte position buffers at $7F:B800 and can request two readers from the small pool. The readers lag by four or eight records. A terminal marker propagates to them while the parent advances its cursor for 30 updates before releasing the buffer. This is static controller evidence, not a measurement of update cadence.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon direct page, stride $40 | +$01 | 1 | Lifetime offset. Zero initializes, two is active, four and six merge into eight, ten decimal drains the buffer. | `01:9565`, `01:9578`, `01:9610`, `01:96C1`, `01:96F5`, `01:973A` |
| Weapon direct page, stride $40 | +$02 | 1 | Substep for release marker, motion, transition and final delay. | `01:95EE`, `01:9615`, `01:9628`, `01:96F7`, `01:96FB`, `01:970A`, `01:9743`, `01:9747` |
| Weapon direct page, stride $40 | +$05 | 2 | Integer world X used for sibling creation, contact effects and history. | `01:9651`, `01:968D`, `01:97BB` |
| Weapon direct page, stride $40 | +$08 | 2 | Integer world Y copied alongside X. | `01:9656`, `01:9692`, `01:97C1` |
| Weapon direct page, stride $40 | +$0A | 1 | Weapon selector. Doubled for the pool directory. | `80:D100`, `80:D102` |
| Weapon direct page, stride $40 | +$0B | 1 | Subtype zero is the primary, one the emitted partner. The subtype indexes four-byte motion rows. | `01:95A2`, `01:95B1`, `01:95E6`, `01:9771` |
| Weapon direct page, stride $40 | +$0E | 1 | Previously published submission marker after dispatcher bit clearing. Zero schedules delayed release. | `80:D0FE`, `01:960A` |
| Weapon direct page, stride $40 | +$0F | 1 | Sequence marker. The sign bit triggers partner creation or transition completion before animation advances. | `01:9622`, `01:9734` |
| Weapon direct page, stride $40 | +$11 | 1 | Facing bit 6 controls the sign of horizontal motion. A word BIT at +$10 reads this bit into V. | `01:95AD`, `01:95C1`, `01:964A`, `01:9686`, `01:969D` |
| Weapon direct page, stride $40 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Reversed on a flagged side. | `01:95C9`, `01:96A1`, `01:96A7` |
| Weapon direct page, stride $40 | +$1C | 2 | Signed upward speed. Initialized to -128, reflected and halved for the first two vertical flags. | `01:95CE`, `01:96C8`, `01:96D3`, `01:96DF`, `01:96E9` |
| Weapon direct page, stride $40 | +$1E | 2 | Low byte accelerates upward and high byte is the horizontal decrement. Both observed high bytes are zero. | `01:95B9`, `01:95BC`, `01:96DB` |
| Weapon direct page, stride $40 | +$20 | 2 | Bank-relative hitbox word $B77A. Bank $06 supplies a centered half-size of 12 by 8. | `01:95D3` |
| Weapon direct page, stride $40 | +$2B | 1 | Prior contact bits 0..1 side and 2..3 vertical. The movement pass consumes both independently. | `01:959E`, `01:9667`, `01:96AB`, `01:96EB` |
| Weapon direct page, stride $40 | +$30 | 1 | Weapon scan inhibit, cleared on successful initialization and set during state eight. | `01:958E`, `01:96F9` |
| Weapon direct page, stride $40 | +$37 | 1 | Vertical contact counter until retirement, then countdown from 30. | `01:95A0`, `01:96B7`, `01:974B`, `01:9767` |
| Weapon direct page, stride $40 | +$38 | 1 | One-hot reservation mask owned by this shot. | `01:979D`, `01:9778` |
| Weapon direct page, stride $40 | +$39 | 2 | History base offset, accessed with bank $7F. Copied to each small reader. | `01:97AE`, `01:97BD`, `01:97C3`, `01:97F3`, `01:980C` |
| Weapon direct page, stride $40 | +$3D | 1 | Circular byte cursor of the next X,Y pair. Advances by four and wraps at $80. | `01:959C`, `01:9720`, `01:9732`, `01:9753`, `01:9765`, `01:97B9`, `01:97CE` |
| Small reader direct page, stride $20 | +$0B | 1 | Reader delay selector, distinct from the parent weapon subtype. | `01:845B`, `01:8466` |
| Small reader direct page, stride $20 | +$0C | 2 | Parent slot base giving access to the write cursor. | `01:846D`, `01:846F` |
| Small reader direct page, stride $20 | +$1A | 2 | Copied bank-$7F history base. Reader retires if the first selected word equals $FFFF. | `01:847E`, `01:848E` |
| Low WRAM | $1F64 | 1 | Shared low-four-bit reservation mask. All four low bits set in an otherwise zero byte rejects initialization. | `01:9580`, `01:9788`, `01:979F`, `01:977A` |
| Low WRAM | $0A0D | 1 | Global weapon count. Successful initialization adds one. Delayed release removes one and the primary removes another. | `01:9590`, `01:976B`, `01:9775` |
| Low WRAM | $0A3F | 1 | Second count, incremented once per initialized shot and decremented on final release. | `01:9593`, `01:976E` |
| Data bank $06 | $B784 | 8 | Two verified four-byte rows. Subtype zero has speed magnitude $0300 and upward increment four. Subtype one has $0380 and eight. | `01:95B9`, `01:95BE` |
| Data bank $06 | $B59A | 4 | Signed delay words $FFF0 and $FFE0 indexed by twice the reader subtype. | `01:846B`, `01:8473` |
| WRAM bank $7F | $B800 + $80*i | 128 | One of four buffers indexed by the ordinal of the reserved bit. A buffer contains 32 integer X,Y pairs and uses $FFFF in X to signal retirement. | `01:97AB`, `01:97BD`, `01:97C3`, `01:9725`, `01:9758`, `01:980C`, `01:847E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F923` | `90 F9` | `80` | `80:F990` | `80:D104` | Weapon ID $0B via base $F90D and offset $16. |
| `80:F991` | `65 95 01` | encoded | `01:9565` | `80:F990` | Weapon long-call bridge. |
| `01:956A` | `76 95` | `01` | `01:9576` | `01:9567` | Initialize. |
| `01:956C` | `0A 96` | `01` | `01:960A` | `01:9567` | Active shot. |
| `01:956E` | `F3 96` | `01` | `01:96F3` | `01:9567` | Transition alias for four. |
| `01:9570` | `F3 96` | `01` | `01:96F3` | `01:9567` | Transition alias for six. |
| `01:9572` | `FB 96` | `01` | `01:96FB` | `01:9567` | Transition dispatch. |
| `01:9574` | `43 97` | `01` | `01:9743` | `01:9567` | Delayed retirement. |
| `01:961E` | `22 96` | `01` | `01:9622` | `01:9617` | Wait and request a partner. |
| `01:9620` | `67 96` | `01` | `01:9667` | `01:9617` | Contact and motion. |
| `01:9704` | `08 97` | `01` | `01:9708` | `01:96FD` | Mark the buffer end. |
| `01:9706` | `2B 97` | `01` | `01:972B` | `01:96FD` | Advance past the sentinel. |
| `80:F9EE` | `0A FA` | `80` | `80:FA0A` | `80:D157` | Small reader ID two. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Ordinary weapon pass. |
| `01:9588` | `67 DB 00` | encoded | `00:DB67` | `01:9587` | Reject a full reservation mask. |
| `01:958C` | `81 97` | `01` | `01:9781` | `01:958B` | Choose a buffer. |
| `01:95DD` | `D1 97` | `01` | `01:97D1` | `01:95DC` | Allocate readers. |
| `01:95E4` | `00 98` | `01` | `01:9800` | `01:95E3` | Fill the buffer. |
| `01:95F9` | `2B 89 01` | encoded | `01:892B` | `01:95F8` | Place the primary. |
| `01:9636` | `02 DB 00` | encoded | `00:DB02` | `01:9635` | Allocate the sibling. |
| `01:9674` | `B1 DA 00` | encoded | `00:DAB1` | `01:9673` | Request the optional effect. |
| `01:96DC` | `57 D9 00` | encoded | `00:D957` | `01:96DB` | Accelerate and move. |
| `01:96EC` | `5E CD 08` | encoded | `08:CD5E` | `01:96EB` | Resolve terrain. |
| `01:96F0` | `B3 97` | `01` | `01:97B3` | `01:96EF` | Write one record. |
| `01:977E` | `67 DB 00` | encoded | `00:DB67` | `01:977D` | Release the shot. |
| `01:97D7` | `B1 DA 00` | encoded | `00:DAB1` | `01:97D6` | Allocate a reader. |
| `80:FA0B` | `4B 84 01` | encoded | `01:844B` | `80:FA0A` | Enter the small reader. |
| `01:8487` | `5C DB 00` | encoded | `00:DB5C` | `01:8486` | Retire the reader. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B8C9

Select the ordinary row offset after the energy gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B8C9  16  16   STZ $0004         ; Clear a word of scratch. The preceding energy path has widened A and the allocator supplies word indexes.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004        ; Test the low byte of player +$59 against four.
08:B8D4  16  16   BNE $08:B902      ; A nonmatching value reaches $B902 with offset zero and the high byte of A clear.
```

### 08:B8FC

Resolve the per-weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
08:B8FC  16  16   LDA #$000B        ; The alternate cost path supplies an eleven-byte displacement. The ordinary path skips this load and store.
08:B8FF  16  16   STA $0004
08:B902  16  16   SEP #$20          ; Return to byte A. X and Y remain words.
08:B904   8  16   LDA $33           ; Read player selection +$33.
08:B906   8  16   LSR A             ; Divide the even selection by two.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Add the row displacement. Ordinary selection $0A gives index five.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; With the normal data bank $06, $AF61+5 holds $0B.
08:B90F   8  16   BMI $08:B92D      ; A sign-set selector bypasses the ordinary store.
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; $0B is distinct from the special $20 result. Branch to the slot write.
```

### 08:B923

Write the selected ID through the saved weapon base.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Y holds the candidate from TXY at $08:B862. Write ID $0B for this row.
08:B926   8  16   STZ $0012,X       ; This separate zero store indexes by X, still the table index.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Return the allocated base in X.
08:B92D   8  16   SEP #$20          ; The helper exits with byte A and word indexes.
08:B92F   8  16   RTS
```

### 80:D0A6

Ordinary weapon slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A6  16   8   SEP #$30          ; Narrow both widths after selecting a slot direct page in the $10D8..$1317 range.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Only nonempty slots are dispatched.
80:D0AC   8   8   JSR $D0F0         ; Save the previous coordinates before selecting a handler.
```

### 80:D0F0

Index the weapon directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save previous integer X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Save previous integer Y.
80:D0FA  16   8   SEP #$20          ; Restricted mode can enter here without updating the saved words.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear bit 7 of the previous submission marker.
80:D100   8   8   LDA $0A           ; Read the weapon ID.
80:D102   8   8   ASL A             ; Double $0B to byte offset $16.
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Read the program-bank word at $F90D+$16.
```

### 80:F990

Weapon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F990   8   8   JSL $019565       ; Enter the bank-$01 controller with byte registers and D on the shot.
80:F994   8   8   RTS               ; Return to the pool loop.
```

### 01:9565

Dispatch by lifetime byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:9565   8   8   LDX $01
01:9567   8   8   JMP ($956A,X)     ; Index six words in bank $01. Offsets $04 and $06 share a target.
```

### 01:9576

Guard the four-buffer reservation.

```asm
; Source    M   X   Instruction       Interpretation
01:9576   8   8   LDA #$02
01:9578   8   8   STA $01           ; Choose active lifetime two.
01:957A   8   8   LDA #$FF
01:957C   8   8   STA $10           ; Initialize +$10 to $FF.
01:957E   8   8   STA $3B           ; Initialize the separate +$3B byte to $FF.
01:9580   8   8   LDA $1F64
01:9583   8   8   CMP #$0F          ; Test the complete allocation byte for $0F.
01:9585   8   8   BNE $01:958B      ; Continue to bit selection if the byte differs.
01:9587   8   8   JML $00DB67       ; All four occupied in the normal mask domain. Release the shot without touching the active counters.
```

### 01:958B

Reserve a buffer and initialize motion and readers.

```asm
; Source    M   X   Instruction       Interpretation
01:958B   8   8   JSR $9781         ; Reserve the first free position buffer. The selector returns in byte mode.
01:958E   8   8   STZ $30           ; Clear the hit-scan inhibit byte.
01:9590   8   8   INC $0A0D         ; Increment the shared weapon count.
01:9593   8   8   INC $0A3F         ; Increment the second active count.
01:9596   8   8   LDA #$02
01:9598   8   8   STA $18           ; Set the local resource byte to two.
01:959A   8   8   STZ $12           ; Use queue zero.
01:959C   8   8   STZ $3D           ; Start the circular offset at zero.
01:959E   8   8   STZ $2B           ; Clear the terrain result.
01:95A0   8   8   STZ $37           ; Clear the vertical-contact count.
01:95A2   8   8   LDA $0B
01:95A4   8   8   BNE $01:95AF      ; A nonzero subtype retains inherited attributes.
01:95A6   8   8   LDA $09E9
01:95A9   8   8   AND #$70
01:95AB   8   8   ORA #$06
01:95AD   8   8   STA $11           ; For the primary, combine player bits 4..6 with $06.
01:95AF   8   8   REP #$20
01:95B1  16   8   LDA $0B
01:95B3  16   8   AND #$00FF
01:95B6  16   8   ASL A
01:95B7  16   8   ASL A
01:95B8  16   8   TAX               ; Two shifts produce a four-byte row offset. X is a byte index.
01:95B9  16   8   LDA $B786,X       ; Read the second word of the data-bank row.
01:95BC  16   8   STA $1E           ; Store the low and high acceleration magnitudes at +$1E and +$1F.
01:95BE  16   8   LDA $B784,X       ; Read the horizontal speed magnitude.
01:95C1  16   8   BIT $10           ; A word BIT at +$10 places bit 6 of +$11 in V.
01:95C3  16   8   BVS $01:95C9      ; Keep the positive speed when set. Otherwise negate it.
01:95C5  16   8   EOR #$FFFF
01:95C8  16   8   INC A
01:95C9  16   8   STA $1A           ; Store signed horizontal speed.
01:95CB  16   8   LDA #$FF80
01:95CE  16   8   STA $1C           ; Set upward speed to -128 subpixels per update.
01:95D0  16   8   LDA #$B77A
01:95D3  16   8   STA $20           ; Store the hitbox offset $B77A.
01:95D5  16   8   LDA #$9F83
01:95D8  16   8   STA $31           ; Install a local word $9F83.
01:95DA  16   8   SEP #$20
01:95DC   8   8   JSR $97D1         ; Attempt two small readers. This helper restores byte indexes.
01:95DF   8   8   LDA #$41
01:95E1   8   8   STA $16           ; Set resource selector $41.
01:95E3   8   8   JSR $9800         ; Fill the reserved range with initial marker words. The helper restores byte registers.
01:95E6   8   8   LDA $0B
01:95E8   8   8   BEQ $01:95F8      ; Zero subtype goes through the player-relative placement path.
01:95EA   8   8   LDA #$02
01:95EC   8   8   STA $01
01:95EE   8   8   STA $02           ; The partner goes directly to movement substate two.
01:95F0   8   8   LDA #$01
01:95F2   8   8   JSL $08C690       ; Start sequence one with P preserved.
01:95F6   8   8   BRA $01:9606      ; Skip player-relative placement and submit.
```

### 01:95F8

Place the primary shot.

```asm
; Source    M   X   Instruction       Interpretation
01:95F8   8   8   JSL $01892B       ; $01:892B uses +$3C to index offsets at $06:B5F6 and adds the signed result to player integer X and Y. It returns in byte mode.
01:95FC   8   8   LDA #$00
01:95FE   8   8   JSL $08C690       ; Select the initial sequence.
01:9602   8   8   JSL $08C9B8       ; Perform the primary-only setup call with P preserved.
01:9606   8   8   JML $00D859       ; Both subtype routes reach the camera submission helper.
```

### 01:960A

Retire when the prior submission marker has disappeared.

```asm
; Source    M   X   Instruction       Interpretation
01:960A   8   8   LDA $0E
01:960C   8   8   BNE $01:9615      ; Nonzero retains the active path. The dispatcher has already cleared bit 7.
01:960E   8   8   LDA #$0A
01:9610   8   8   STA $01           ; Select lifetime $0A.
01:9612   8   8   STZ $02           ; Reset the retirement substep and return without integrating.
01:9614   8   8   RTL
```

### 01:9615

Select marker wait or movement.

```asm
; Source    M   X   Instruction       Interpretation
01:9615   8   8   LDX $02
01:9617   8   8   JSR ($961E,X)     ; Use substate +$02 as an even byte offset.
01:961A   8   8   JML $00D859       ; Submit on return, including a step which just selected delayed retirement.
```

### 01:9622

Attempt the partner once at the first sign-set sequence marker.

```asm
; Source    M   X   Instruction       Interpretation
01:9622   8   8   LDA $0F
01:9624   8   8   BPL $01:9662      ; A nonnegative marker skips the attempt and advances the sequence.
01:9626   8   8   LDA #$02
01:9628   8   8   STA $02           ; Switch to movement before allocation. An exhausted pool will not cause a retry.
01:962A   8   8   LDA #$01
01:962C   8   8   JSL $08C690       ; Select sequence one.
01:9630   8   8   REP #$10
01:9632   8  16   LDY #$0001        ; Use one as both the loop count and partner subtype.
01:9635   8  16   JSL $00DB02       ; $00:DB02 scans nine $40-byte slots starting at $10D8. Both returns have M=8 and X=16 and preserve Y.
01:9639   8  16   BNE $01:9660      ; On failure leave the primary alive and skip all child stores.
01:963B   8  16   INC $0000,X       ; Activate the selected free slot.
01:963E   8  16   LDA #$0B
01:9640   8  16   STA $000A,X       ; Reuse the same ID $0B.
01:9643   8  16   STA $0030,X       ; Also write $0B to the partner inhibit byte until its initialization clears it.
01:9646   8  16   TYA
01:9647   8  16   STA $000B,X       ; Store subtype one.
01:964A   8  16   LDA $11
01:964C   8  16   STA $0011,X       ; Inherit the current facing and other attributes.
01:964F   8  16   REP #$20
01:9651  16  16   LDA $05
01:9653  16  16   STA $0005,X       ; Copy integer X only.
01:9656  16  16   LDA $08
01:9658  16  16   STA $0008,X       ; Copy integer Y only. There is no parent pointer in this creation path.
01:965B  16  16   SEP #$20
01:965D   8  16   DEY
01:965E   8  16   BNE $01:9635      ; Y decreases from one to zero, so one successful allocation ends the loop.
01:9660   8  16   SEP #$10          ; Restore byte indexes.
01:9662   8   8   JSL $08C673       ; Advance animation on all three paths.
01:9666   8   8   RTS
```

### 01:9667

React to the previous horizontal terrain flags.

```asm
; Source    M   X   Instruction       Interpretation
01:9667   8   8   LDA $2B
01:9669   8   8   BIT #$03
01:966B   8   8   BEQ $01:96AB      ; No low two bits skips the horizontal response.
01:966D   8   8   LDA #$2A
01:966F   8   8   JSL $00851E       ; Request the contact effect through a status-preserving service.
01:9673   8   8   JSL $00DAB1       ; An optional effect uses the $0B48 small pool. $00:DAB1 returns with word indexes.
```

### 01:9677

Request a side-contact effect without making reversal conditional.

```asm
; Source    M   X   Instruction       Interpretation
01:9677   8  16   BNE $01:9697      ; On failure jump to the same width reset and reversal as on success.
01:9679   8  16   INC $0000,X       ; Mark the small slot active.
01:967C   8  16   LDA #$0A
01:967E   8  16   STA $000A,X       ; Store small-pool ID $0A.
01:9681   8  16   LDA #$0B
01:9683   8  16   STA $000B,X       ; Store its subtype $0B. This is distinct from the weapon ID.
01:9686   8  16   LDA $11
01:9688   8  16   STA $0011,X       ; Copy the attributes before turning.
01:968B   8  16   REP #$20
01:968D  16  16   LDA $05           ; Read the current integer X.
01:968F  16  16   STA $0005,X
01:9692  16  16   LDA $08
01:9694  16  16   STA $0008,X       ; Copy integer Y after X.
```

### 01:9697

Reverse X and count independent floor or ceiling contacts.

```asm
; Source    M   X   Instruction       Interpretation
01:9697  16  16   SEP #$30          ; Normalize both widths. Allocation failure reaches this SEP with M=8 and X=16, success with both wide.
01:9699   8   8   LDA $11
01:969B   8   8   EOR #$40
01:969D   8   8   STA $11           ; Toggle facing bit 6.
01:969F   8   8   REP #$20
01:96A1  16   8   LDA $1A
01:96A3  16   8   EOR #$FFFF
01:96A6  16   8   INC A
01:96A7  16   8   STA $1A           ; Negate the horizontal speed word.
01:96A9  16   8   SEP #$20
01:96AB   8   8   LDA $2B
01:96AD   8   8   BIT #$0C          ; Test bits 2 and 3 separately from the horizontal decision.
01:96AF   8   8   BEQ $01:96D7      ; No vertical flags continues to movement.
01:96B1   8   8   LDA #$2A
01:96B3   8   8   JSL $00851E       ; Request the vertical-contact effect.
01:96B7   8   8   INC $37           ; Increment once even if both vertical flags are set.
01:96B9   8   8   LDA $37
01:96BB   8   8   CMP #$03
01:96BD   8   8   BCC $01:96C6      ; The first two contacts select a reduced rebound.
01:96BF   8   8   LDA #$0A
01:96C1   8   8   STA $01           ; At three or above choose lifetime $0A.
01:96C3   8   8   STZ $02           ; Clear the retirement substep and return before another position sample.
01:96C5   8   8   RTS
```

### 01:96C6

Halve a reflected vertical speed, move, resolve terrain and record.

```asm
; Source    M   X   Instruction       Interpretation
01:96C6   8   8   REP #$20
01:96C8  16   8   LDA $1C
01:96CA  16   8   EOR #$FFFF
01:96CD  16   8   INC A
01:96CE  16   8   CLC               ; CLC preserves the sign set by negation.
01:96CF  16   8   BPL $01:96D2      ; For a negative negated word leave bit 15 set through SEC and ROR. A nonnegative value shifts with zero carry.
01:96D1  16   8   SEC
01:96D2  16   8   ROR A
01:96D3  16   8   STA $1C           ; Store the arithmetic half of the wrapped negation.
01:96D5  16   8   SEP #$20
01:96D7   8   8   JSL $08C673       ; Advance animation before motion.
01:96DB   8   8   JSL $00D957       ; $00:D957 adds +$1E to upward velocity and subtracts +$1F from horizontal velocity, then integrates. PHP and PLP preserve the caller widths.
01:96DF   8   8   LDA $1D
01:96E1   8   8   BMI $01:96EB      ; Do not limit negative upward speed here.
01:96E3   8   8   LDA #$03
01:96E5   8   8   CMP $1D
01:96E7   8   8   BCS $01:96EB      ; A nonnegative high byte at most three is accepted.
01:96E9   8   8   STA $1D           ; Clamp just the high byte after movement. The fractional low byte is retained.
01:96EB   8   8   JSL $08CD5E       ; Resolve terrain and update +$2B for the next pass. D and P are restored.
01:96EF   8   8   JSR $97B3         ; Record the corrected integer coordinates and advance the circular cursor.
01:96F2   8   8   RTS
```

### 01:96F3

Merge states four and six into state eight.

```asm
; Source    M   X   Instruction       Interpretation
01:96F3   8   8   LDA #$08
01:96F5   8   8   STA $01           ; Select state eight.
01:96F7   8   8   STZ $02           ; Reset substate.
01:96F9   8   8   STA $30           ; Inhibit contact scans with value eight.
01:96FB   8   8   LDX $02
01:96FD   8   8   JSR ($9704,X)     ; Call a two-entry transition table using +$02.
01:9700   8   8   JML $00D859       ; Submit after either transition substep.
```

### 01:9708

Send the first end marker.

```asm
; Source    M   X   Instruction       Interpretation
01:9708   8   8   LDA #$02
01:970A   8   8   STA $02           ; Select substep two for later calls.
01:970C   8   8   LDA #$3D
01:970E   8   8   JSL $00851E       ; Issue the transition request with status restored.
01:9712   8   8   LDA #$04
01:9714   8   8   JSL $08C690       ; Select sequence four.
01:9718   8   8   STZ $3B           ; Clear the auxiliary byte.
01:971A   8   8   REP #$20
01:971C  16   8   PEA $067F         ; Push $067F for two byte pulls, $7F first and $06 second.
01:971F  16   8   PLB               ; Switch the data bank to WRAM.
01:9720  16   8   LDY $3D           ; Load the eight-bit cursor while A is wide.
01:9722  16   8   LDA #$FFFF
01:9725  16   8   STA ($39),Y       ; Write the $FFFF X sentinel to the current record.
01:9727  16   8   PLB               ; Select data bank $06 explicitly.
01:9728  16   8   SEP #$20          ; Restore byte A.
01:972A   8   8   RTS
```

### 01:972B

Advance the reader cursor until the transition marker.

```asm
; Source    M   X   Instruction       Interpretation
01:972B   8   8   LDA $3D
01:972D   8   8   CLC
01:972E   8   8   ADC #$04
01:9730   8   8   AND #$7F          ; Advance by four bytes modulo 128.
01:9732   8   8   STA $3D           ; Publish the new cursor without another X or Y write.
01:9734   8   8   LDA $0F
01:9736   8   8   BPL $01:973E      ; Keep state eight while the current marker is nonnegative.
01:9738   8   8   LDA #$0A
01:973A   8   8   STA $01           ; A sign-set marker selects delayed retirement.
01:973C   8   8   STZ $02           ; Reset its substep.
01:973E   8   8   JSL $08C673       ; Advance animation after testing the old marker.
01:9742   8   8   RTS
```

### 01:9743

Start the 30-update release delay.

```asm
; Source    M   X   Instruction       Interpretation
01:9743   8   8   LDX $02
01:9745   8   8   BNE $01:975E      ; A nonzero substep enters the countdown instead.
01:9747   8   8   INC $02           ; Set the initialized flag.
01:9749   8   8   LDA #$1E
01:974B   8   8   STA $37           ; Reuse +$37 for a 30-visit countdown.
01:974D   8   8   REP #$20
01:974F  16   8   PEA $067F
01:9752  16   8   PLB               ; Enter data bank $7F with the first pull.
01:9753  16   8   LDY $3D
01:9755  16   8   LDA #$FFFF
01:9758  16   8   STA ($39),Y       ; Write the sentinel at the current cursor, including on paths which skipped state eight.
01:975A  16   8   PLB               ; Return DBR to $06 before the long return.
01:975B  16   8   SEP #$20
01:975D   8   8   RTL
```

### 01:975E

Drain the readers and free resources.

```asm
; Source    M   X   Instruction       Interpretation
01:975E   8   8   LDA $3D
01:9760   8   8   CLC
01:9761   8   8   ADC #$04
01:9763   8   8   AND #$7F          ; Wrap the next four-byte cursor position.
01:9765   8   8   STA $3D           ; Continue moving the cursor past the terminal marker.
01:9767   8   8   DEC $37           ; Count one visit.
01:9769   8   8   BNE $01:975D      ; Return while any time remains.
01:976B   8   8   DEC $0A0D         ; Decrement the shared weapon count.
01:976E   8   8   DEC $0A3F         ; Decrement the second counter.
01:9771   8   8   LDA $0B
01:9773   8   8   BNE $01:9778      ; A partner skips the additional decrement.
01:9775   8   8   DEC $0A0D         ; The primary removes one additional unit from $0A0D.
01:9778   8   8   LDA $38
01:977A   8   8   TRB $1F64         ; Clear only the reservation bit held in +$38.
01:977D   8   8   JML $00DB67       ; Tail-call the common weapon cleanup.
```

### 01:9781

Search the low four reservation bits.

```asm
; Source    M   X   Instruction       Interpretation
01:9781   8   8   LDA #$01
01:9783   8   8   STA $0000         ; Initialize the candidate mask to bit zero in absolute scratch.
01:9786   8   8   LDY #$00
01:9788   8   8   LDA $1F64         ; Take a local copy of the allocation byte.
01:978B   8   8   LSR A
01:978C   8   8   BCC $01:979A      ; Carry clear selects the first free bit.
01:978E   8   8   ASL $0000         ; Otherwise shift the scratch candidate left.
01:9791   8   8   INY
01:9792   8   8   CPY #$04          ; Four bits define the expected domain.
01:9794   8   8   BCC $01:9798      ; Continue while fewer than four have been tested.
01:9796   8   8   BRA $01:9796      ; Self-branch in the exhausted search. The normal full-mask entry test at $9583 bypasses this case.
```

### 01:9798

Test the next reservation bit.

```asm
; Source    M   X   Instruction       Interpretation
01:9798   8   8   BRA $01:978B      ; Reuse the already shifted accumulator.
```

### 01:979A

Reserve a single 128-byte history buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:979A   8   8   LDA $0000
01:979D   8   8   STA $38           ; Retain the one-hot mask for eventual release.
01:979F   8   8   TSB $1F64         ; Set that bit in the global mask.
01:97A2   8   8   REP #$20
01:97A4  16   8   TYA
01:97A5  16   8   AND #$00FF
01:97A8  16   8   XBA               ; Shift the masked ordinal into the upper byte.
01:97A9  16   8   LSR A             ; Divide by two to obtain $80 times the ordinal.
01:97AA  16   8   CLC
01:97AB  16   8   ADC #$B800
01:97AE  16   8   STA $39           ; Store a bank-relative offset from $B800 through $B980.
01:97B0  16   8   SEP #$20          ; Return with byte A.
01:97B2   8   8   RTS
```

### 01:97B3

Append a pair of integer words.

```asm
; Source    M   X   Instruction       Interpretation
01:97B3   8   8   REP #$20
01:97B5  16   8   PEA $067F
01:97B8  16   8   PLB               ; The first byte from PEA $067F supplies bank $7F.
01:97B9  16   8   LDY $3D           ; Read a byte offset in the range $00..$7C, normally divisible by four.
01:97BB  16   8   LDA $05
01:97BD  16   8   STA ($39),Y       ; Store integer X at the current offset.
01:97BF  16   8   INY
01:97C0  16   8   INY
01:97C1  16   8   LDA $08
01:97C3  16   8   STA ($39),Y       ; Store integer Y two bytes later.
01:97C5  16   8   PLB               ; The remaining stacked byte selects bank $06.
01:97C6  16   8   SEP #$20
01:97C8   8   8   TYA
01:97C9   8   8   CLC
01:97CA   8   8   ADC #$02          ; Y already advanced twice, so adding two advances a total of four.
01:97CC   8   8   AND #$7F          ; Wrap within this shot's 128-byte region.
01:97CE   8   8   STA $3D           ; Publish the next write offset.
01:97D0   8   8   RTS
```

### 01:97D1

Try to allocate two delayed readers.

```asm
; Source    M   X   Instruction       Interpretation
01:97D1   8   8   REP #$10
01:97D3   8  16   LDY #$0001        ; Visit subtype one and then zero.
01:97D6   8  16   JSL $00DAB1       ; $00:DAB1 scans twelve $20-byte slots from $0B48 to below $0CC8. It preserves Y and returns byte A with word indexes.
01:97DA   8  16   BNE $01:97FD      ; Failure abandons all remaining attempts. An earlier reader stays allocated.
01:97DC   8  16   INC $0000,X       ; Activate the small slot.
01:97DF   8  16   LDA #$02
01:97E1   8  16   STA $000A,X       ; Write small-pool ID two.
01:97E4   8  16   LDA $11
01:97E6   8  16   STA $0011,X       ; Copy shot attributes.
01:97E9   8  16   TYA
01:97EA   8  16   STA $000B,X       ; Copy the reader subtype.
01:97ED   8  16   REP #$20
01:97EF  16  16   TDC               ; Transfer the parent direct page to the word accumulator.
01:97F0  16  16   STA $000C,X       ; Write that parent link at reader +$0C.
01:97F3  16  16   LDA $39
01:97F5  16  16   STA $001A,X       ; Copy the history base to reader +$1A.
01:97F8  16  16   SEP #$20
01:97FA   8  16   DEY
01:97FB   8  16   BPL $01:97D6      ; After subtypes one and zero, stop when the index becomes negative.
01:97FD   8  16   SEP #$10          ; Normalize the index width even after failure.
01:97FF   8   8   RTS
```

### 01:9800

Initialize every history word.

```asm
; Source    M   X   Instruction       Interpretation
01:9800   8   8   REP #$30
01:9802  16  16   PEA $067F
01:9805  16  16   PLB               ; Select bank $7F.
01:9806  16  16   LDY #$007E        ; Start at the final aligned word in the buffer.
01:9809  16  16   LDA #$7F00
01:980C  16  16   STA ($39),Y       ; Fill X and Y words with $7F00, a distinct value from the $FFFF termination sentinel.
01:980E  16  16   DEY
01:980F  16  16   DEY
01:9810  16  16   BPL $01:980C      ; Visit all 64 words in steps of minus two.
01:9812  16  16   PLB               ; Select data bank $06.
01:9813  16  16   SEP #$30          ; Restore both byte widths.
01:9815   8   8   RTS
```

### 80:D14D

Resolve the small-pool reader independently of the weapon table.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20          ; The small-pool caller narrows indexes at $80:D10D. Select byte A as well.
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear the high submission bit.
80:D153   8   8   LDA $0A
80:D155   8   8   ASL A             ; Double reader ID two to offset four.
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; The $F9EA table selects the bridge at $FA0A.
```

### 80:FA0A

Small-pool ID two bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA0A   8   8   JSL $01844B       ; Enter the reader with its own direct page.
80:FA0E   8   8   RTS               ; Return to the small-pool loop.
```

### 01:844B

Read one record at a subtype-specific delay.

```asm
; Source    M   X   Instruction       Interpretation
01:844B   8   8   LDX $01
01:844D   8   8   BNE $01:8464      ; An initialized reader skips setup.
01:844F   8   8   INC $01           ; Remember initialization.
01:8451   8   8   LDA #$02
01:8453   8   8   STA $18           ; Set +$18 to two.
01:8455   8   8   STZ $12           ; Use queue zero.
01:8457   8   8   LDA #$41
01:8459   8   8   STA $16           ; Use the same resource selector $41.
01:845B   8   8   LDA $0B
01:845D   8   8   CLC
01:845E   8   8   ADC #$02          ; Subtype zero or one selects sequence two or three.
01:8460   8   8   JSL $08C690       ; Select the sequence, then immediately read the history.
01:8464   8   8   REP #$30
01:8466  16  16   LDA $0B
01:8468  16  16   AND #$00FF
01:846B  16  16   ASL A             ; Double the masked subtype for a word offset.
01:846C  16  16   TAY
01:846D  16  16   LDX $0C           ; Read the parent pointer.
01:846F  16  16   LDA $003D,X       ; Read a word at parent +$3D. The later seven-bit mask discards the neighboring high byte.
01:8472  16  16   CLC
01:8473  16  16   ADC $B59A,Y       ; With DBR=$06 the words at $B59A and $B59C are -16 and -32 bytes.
01:8476  16  16   AND #$007F        ; Mask to a circular offset, four or eight records behind the parent cursor.
01:8479  16  16   TAY
01:847A  16  16   PEA $067F
01:847D  16  16   PLB               ; Switch to bank $7F.
01:847E  16  16   LDA ($1A),Y       ; Load the selected X word through the reader's copy of the base.
01:8480  16  16   CMP #$FFFF
01:8483  16  16   BNE $01:848A      ; Non-sentinel X takes the coordinate path.
01:8485  16  16   PLB               ; Restore data bank $06.
01:8486  16  16   JML $00DB5C       ; Release this reader immediately on $FFFF without consulting parent activity.
```

### 01:848A

Submit a reader with the recovered coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:848A  16  16   STA $05           ; Copy the X word into the reader.
01:848C  16  16   INY
01:848D  16  16   INY
01:848E  16  16   LDA ($1A),Y       ; Use the adjacent Y word from the same record.
01:8490  16  16   STA $08           ; Copy Y without touching fractional bytes.
01:8492  16  16   PLB               ; Return to bank $06.
01:8493  16  16   SEP #$30          ; Narrow A and both indexes.
01:8495   8   8   JSL $08C673       ; Advance the reader sequence.
01:8499   8   8   JML $00D859       ; Tail-call normal camera submission.
```

## Sources

- `docs/parity/x2-spin-wheel/README.md`
- `docs/parity/x2-speed-burner/README.md`
- `docs/parity/x2-bubble-splash/README.md`
- `docs/parity/x2-strike-chain/README.md`
- `XSharpShared/Engine/Collision/CollisionData.cs`

## Open questions

- The player selector calculation assumes the ordinary row displacement zero, valid weapon energy and the standard data bank $06. The separate row with displacement $0B is outside this shot review. No visual name, sprite association or native frame capture is inferred.
- The first-free side-effect and reader allocations can fail independently of the partner. No rescheduling is visible. Reader delays count buffer entries, not guaranteed display frames. Reader and parent ordering, reused slot fractions and interrupted retirement need live evidence.
- Selection $0A is distinct from weapon actor $0A. The XSharp Spin Wheel documentation assigns actor $0A to selection $08. The numerical similarity is insufficient to transfer its implementation or test results here. Assignments of external hit states four and six are not traced in this note.
