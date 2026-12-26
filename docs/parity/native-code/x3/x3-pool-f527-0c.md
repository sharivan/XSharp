# X3 — Water effects, launch flags and surface checks

X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC. Family 1 ID $0C has no static event rows. The two secondary passes dispatch it to $01:F62B. Its byte parameter combines a low-nibble selector with a motion test on bit 1. Bit 6 preserves producer-supplied launch data and takes precedence over bit 7. Otherwise rising variants start at 512, 320 or 192 subpixels per visit. Nonmoving selectors advance immediately and use a nonzero $1F40 as integer Y. Rising effects integrate immediately without that initial selector advance. After moving, materials $0D and $0E bypass the optional surface test. Other materials survive only when $1F40 is nonzero and strictly below the integer Y in an unsigned comparison. Every surviving case still requires a nonzero display status.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Secondary 32-byte slot at $1818 + 32 times index | +$00 | 1 | Occupancy controls ordinary dispatch. The alternate pass advances negative bytes only. | `80:DB0F`, `80:DB34`, `80:DB38`, `04:B348` |
| Secondary 32-byte slot at $1818 + 32 times index | +$01 | 1 | Zero initializes. Any nonzero byte selects the ongoing update. | `01:F62B`, `01:F62F` |
| Secondary 32-byte slot at $1818 + 32 times index | +$05 | 2 | Integer X in pixels used by the material probe. | `01:F6DF`, `04:B364`, `04:B3B2` |
| Secondary 32-byte slot at $1818 + 32 times index | +$08 | 2 | Integer Y in pixels. The fallback uses this raw coordinate. The material sample uses Y minus three. | `01:F688`, `01:F6C8`, `01:F6E4`, `04:B375`, `04:B3BA` |
| Secondary 32-byte slot at $1818 + 32 times index | +$0A | 1 | Secondary ID $0C. Its directory word lies 24 bytes after the table start. | `80:DB17`, `80:DB3E`, `04:B34D` |
| Secondary 32-byte slot at $1818 + 32 times index | +$0B | 1 | Low four bits select the animation. A clear bit 1 follows the splash path. Otherwise bit 6 keeps inherited motion, bit 7 selects 192 and bit 0 distinguishes 320 from 512 when neither high bit is set. | `01:F641`, `01:F643`, `01:F64D`, `01:F651`, `01:F657`, `01:F67B` |
| Secondary 32-byte slot at $1818 + 32 times index | +$0E | 1 | Display status. Zero after submission retires the effect. | `01:F6D8`, `01:F6DA` |
| Secondary 32-byte slot at $1818 + 32 times index | +$0F | 1 | Bit 7 ends a splash. Moving bubbles use terrain and view checks independently. | `01:F68C`, `01:F68E` |
| Secondary 32-byte slot at $1818 + 32 times index | +$11 | 1 | Attribute byte replaced from $7F:8318 at initialization. | `01:F637`, `01:F63B`, `01:A97E` |
| Secondary 32-byte slot at $1818 + 32 times index | +$1A | 2 | Signed 8.8 X speed. The post-step stop test accepts only raw 0 through 15. | `01:F66D`, `01:F6A8`, `01:F6AC`, `01:F6B0`, `01:F6B2`, `01:A9BF` |
| Secondary 32-byte slot at $1818 + 32 times index | +$1C | 2 | Signed 8.8 upward speed, subtracted from Y. A high byte of 2 stops acceleration without clearing the low byte. | `01:F66B`, `01:F69C`, `01:F6A2`, `01:F6A4`, `01:A9C6` |
| Secondary 32-byte slot at $1818 + 32 times index | +$1E | 1 | Vertical acceleration byte, sign extended and subtracted before movement. | `01:F673`, `01:F6A6`, `01:A98C` |
| Secondary 32-byte slot at $1818 + 32 times index | +$1F | 1 | Horizontal acceleration byte, cleared along with a small nonnegative speed. | `01:F671`, `01:F6B4`, `01:A987` |
| Player direct page at $09D8 | +$24 | 2 | Previous integer Y used for the crossing and direction decisions. | `04:B18B`, `04:B19A`, `04:B1E1` |
| Player direct page at $09D8 | +$69 | 1 | Bit 6 is read by the word BIT based at +$68. It selects the sign of the breath X displacement. | `04:B3A8`, `04:B3AA` |
| Player direct page at $09D8 | +$70 | 1 | Nonzero enables the breath check. | `04:B380` |
| Player direct page at $09D8 | +$71 | 1 | Breath timer. At 60 it resets after an allocation attempt including a failed one. | `04:B388`, `04:B38A`, `04:B38C`, `04:B3BF` |
| Player direct page at $09D8 | +$72 | 1 | Two low bits track current and previous matches for material $0E. | `04:B1A8`, `04:B1BD`, `04:B1C1` |
| Player direct page at $09D8 | +$74 | 1 | Burst countdown. A 32 seed gives trigger values 28, 24, 20, 16, 12, 8, 4 and 0. | `04:B193`, `04:B1EB`, `04:B334`, `04:B339`, `04:B33B` |
| Low WRAM | $1F40 | 2 | Optional dynamic surface Y. Zero disables the fallback. Splash selectors track a nonzero value. | `01:F683`, `01:F6C3`, `04:B182`, `04:B329` |
| Low WRAM | $09C2 | 3 | Material table low word and bank byte. The controller copies it to D = 0 scratch and uses a single-byte stride by map ID. | `01:F6FB`, `01:F703`, `01:F706`, `01:F708` |
| Scratch at D = 0 | +$10 | 3 | Long pointer to the material array. The high byte of the second word store is outside the pointer. | `01:F6FE`, `01:F706`, `01:F708` |
| WRAM bank $7E | $2800 | 2 | First foreground map word. The cell resolver returns the byte offset in X. | `01:F6F2`, `01:F6F6` |
| Program data in bank $06 | $E18E | 2 | X component at offset 4 times selected index. Indices 7..10 give doubled values 992, 1024, 992 and 914. Indices 23..26 negate them. | `01:A9B7`, `01:A9BA`, `01:A9BE` |
| Program data in bank $06 | $E110 | 2 | Y component at offset 4 times index. Indices 7..10 give 93, 0, -93 and -171. Indices 23..26 negate them. | `01:A9B7`, `01:A9C2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F53F` | `EB F5` | `80` | `80:F5EB` | `80:DB1B` | Ordinary pass, $F527 + 2 times $0C. |
| `80:F53F` | `EB F5` | `80` | `80:F5EB` | `80:DB42` | The alternate pass uses the same word for negative occupancy. |
| `80:DB4C` | `36 D6 02` | encoded | `02:D636` | `80:DB4B` | Attempt display without updating the effect. |
| `80:F5EC` | `2B F6 01` | encoded | `01:F62B` | `80:F5EB` | Call the bank-$01 routine and return to the indexed caller. |
| `01:F646` | `67 B9 04` | encoded | `04:B967` | `01:F645` | Initialize the selector through the status-preserving service. |
| `01:F678` | `4A B9 04` | encoded | `04:B94A` | `01:F677` | Advance on later visits and on splash initialization. |
| `01:F693` | `28 D9 02` | encoded | `02:D928` | `01:F692` | Tail-call slot-only cleanup. |
| `01:F697` | `C2 D7 02` | encoded | `02:D7C2` | `01:F696` | The integrator saves P, subtracts sign-extended acceleration bytes from speeds, then adds X speed and subtracts Y speed. |
| `01:F6B7` | `DD F6` | `01` | `01:F6DD` | `01:F6B6` | Read the material at post-movement integer X, Y minus three. |
| `01:F6D1` | `28 D9 02` | encoded | `02:D928` | `01:F6D0` | Release without resetting an event claim. |
| `01:F6D5` | `36 D6 02` | encoded | `02:D636` | `01:F6D4` | The normal camera test uses unsigned offsets plus 32, bounded by 320 horizontally and 288 vertically. |
| `01:F6F3` | `1B BF 04` | encoded | `04:BF1B` | `01:F6F2` | Use the foreground cell lookup. It returns the byte offset in X16. |
| `04:801E` | `62 B1` | `04` | `04:B162` | `04:801D` | The entry at $04:8002 selects byte widths with D = $09D8. Run the opening surface check. |
| `04:8021` | `A8 B1` | `04` | `04:B1A8` | `04:8020` | Probe for a material transition. |
| `04:8024` | `09 B2` | `04` | `04:B209` | `04:8023` | Continue through the other player environment tests. |
| `04:8027` | `64 B2` | `04` | `04:B264` | `04:8026` | Process the next environment gate. |
| `04:802A` | `32 B3` | `04` | `04:B332` | `04:8029` | Consume one burst-count visit after those tests. |
| `04:805A` | `80 B1` | `04` | `04:B180` | `04:8059` | Call the coordinate crossing helper. |
| `04:8089` | `80 B3` | `04` | `04:B380` | `04:8088` | Call the counter-driven breath path. |
| `04:B198` | `05 B3` | `04` | `04:B305` | `04:B197` | Forward parameter 0 to the shared constructor. |
| `04:B1A3` | `05 B3` | `04` | `04:B305` | `04:B1A2` | Forward the exit request. |
| `04:B1B1` | `AD B5` | `04` | `04:B5AD` | `04:B1B0` | Resolve the player material probe. |
| `04:B1C6` | `59 D8 02` | encoded | `02:D859` | `04:B1C5` | Find a free slot in the forty-record pool. Return A8, X16 with Z set on success. |
| `04:B1CE` | `2B 80 01` | encoded | `01:802B` | `04:B1CD` | Issue the CPU-side request after allocation. The subsequent word Y immediate uses wide indices. |
| `04:B309` | `59 D8 02` | encoded | `02:D859` | `04:B308` | Request a free secondary slot. No marker link is assigned. |
| `04:B311` | `2B 80 01` | encoded | `01:802B` | `04:B310` | Issue a CPU-side request only on success. |
| `04:B343` | `59 D8 02` | encoded | `02:D859` | `04:B342` | The allocator preserves Y. |
| `04:B358` | `35 BE 04` | encoded | `04:BE35` | `04:B357` | Request one random word with carry cleared by REP. The random service restores P. |
| `04:B368` | `35 BE 04` | encoded | `04:BE35` | `04:B367` | Request another random word. |
| `04:B391` | `59 D8 02` | encoded | `02:D859` | `04:B390` | Request a secondary slot, returning A8 and X16. |
| `01:A7BD` | `62 A9` | `01` | `01:A962` | `01:A7BC` | Call the parameter $42 constructor. |
| `01:A968` | `59 D8 02` | encoded | `02:D859` | `01:A967` | Allocate one secondary record. |
| `01:A984` | `A4 8C 01` | encoded | `01:8CA4` | `01:A983` | Apply the sign from owner +$11 bit 6. The helper saves P and uses word BIT at +$10. |
| `01:A995` | `A4 8C 01` | encoded | `01:8CA4` | `01:A994` | Choose a signed 12-pixel offset using the same sign source. |
| `01:A9A5` | `35 BE 04` | encoded | `04:BE35` | `01:A9A4` | Choose a two-bit random index. |
| `01:F97E` | `A2 F9` | `01` | `01:F9A2` | `01:F97D` | Call the slow-rise producer. |
| `01:F9A3` | `59 D8 02` | encoded | `02:D859` | `01:F9A2` | Return A8, X16 with the free record address on success. |
| `01:F9C0` | `35 BE 04` | encoded | `04:BE35` | `01:F9BF` | Choose four random bits for horizontal placement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB07

Dispatch ordinary secondary objects.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; Begin at $1818.
80:DB0C  16   8   TCD               ; Select the current 32-byte record as D.
80:DB0D  16   8   SEP #$30          ; Set A and indices to bytes.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip unused records.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear draw bit 7.
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double ID $0C to obtain $18.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Read the word at $80:F53F.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Advance 32 bytes with carry cleared by REP.
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; Stop at $1D18, after forty slots.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Alternate secondary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD               ; Install the current record in D.
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Skip empty slots.
80:DB38   8   8   BPL $80:DB47      ; A nonnegative occupancy byte selects display-only handling.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear draw bit 7 on an active negative record.
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Use the same program-bank word table.
80:DB45   8   8   BRA $80:DB4F      ; Continue at the next-slot calculation.
```

### 80:DB47

Reuse the prior draw flag for an unadvanced record.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Skip display if bit 7 of +$0E was clear.
80:DB4B   8   8   JSL $02D636       ; Attempt display without updating the effect.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Advance one 32-byte record.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Continue below the exclusive end.
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 80:F5EB

Enter the shared water-effect controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F5EB   8   8   JSL $01F62B       ; Call the bank-$01 routine and return to the indexed caller.
80:F5EF   8   8   RTS
```

### 01:F62B

Separate initialization from later updates.

```asm
; Source    M   X   Instruction       Interpretation
01:F62B   8   8   LDA $01
01:F62D   8   8   BNE $01:F677      ; Any nonzero state enters the common selector advance.
01:F62F   8   8   INC $01           ; Initialize once by incrementing byte +1.
01:F631   8   8   LDA $7F8218
01:F635   8   8   STA $18           ; Copy the globally loaded resource binding.
01:F637   8   8   LDA $7F8318
01:F63B   8   8   STA $11           ; Overwrite the incoming attribute byte before selecting the animation.
01:F63D   8   8   LDA #$1A
01:F63F   8   8   STA $16           ; Set family $1A.
01:F641   8   8   LDA $0B
01:F643   8   8   AND #$0F          ; Only the low nibble is passed as selector.
01:F645   8   8   JSL $04B967       ; Initialize the selector through the status-preserving service.
01:F649   8   8   STZ $12           ; Clear the draw mode.
01:F64B   8   8   LDA $0B
01:F64D   8   8   BIT #$02
01:F64F   8   8   BEQ $01:F677      ; Bit 1 clear jumps to immediate advancement and surface following.
01:F651   8   8   BIT $0B           ; Memory BIT copies parameter bits 6 and 7 to V and N.
01:F653   8   8   BVS $01:F696      ; Bit 6 selects the motion already supplied by the producer, even if bit 7 is set.
01:F655   8   8   BMI $01:F666      ; Otherwise bit 7 chooses $00C0.
01:F657   8   8   LSR A             ; Copy bit zero into carry. REP widens A without changing carry.
01:F658   8   8   REP #$20
01:F65A  16   8   BCC $01:F661      ; Even parameters take the $0200 path.
01:F65C  16   8   LDA #$0140
01:F65F  16   8   BRA $01:F66B      ; Odd parameters reach the shared store with $0140.
```

### 01:F661

Launch an ordinary burst.

```asm
; Source    M   X   Instruction       Interpretation
01:F661  16   8   LDA #$0200        ; Set $0200 for two pixels upward.
01:F664  16   8   BRA $01:F66B      ; Use the shared initialization stores.
```

### 01:F666

Set the slow upward speed for a high-bit parameter.

```asm
; Source    M   X   Instruction       Interpretation
01:F666   8   8   REP #$20
01:F668  16   8   LDA #$00C0        ; Load 192 subpixels, or three quarters of a pixel.
```

### 01:F66B

Clear the other motion components for a fixed-speed launch.

```asm
; Source    M   X   Instruction       Interpretation
01:F66B  16   8   STA $1C           ; Store the selected 8.8 upward speed.
01:F66D  16   8   STZ $1A           ; Clear horizontal speed.
01:F66F  16   8   SEP #$20
01:F671   8   8   STZ $1F           ; Clear horizontal acceleration.
01:F673   8   8   STZ $1E           ; Clear vertical acceleration.
01:F675   8   8   BRA $01:F696      ; Integrate immediately, bypassing the selector advance on this first visit.
```

### 01:F677

Advance the selector and follow the surface on the splash path.

```asm
; Source    M   X   Instruction       Interpretation
01:F677   8   8   JSL $04B94A       ; Advance on later visits and on splash initialization.
01:F67B   8   8   LDA $0B
01:F67D   8   8   BIT #$02
01:F67F   8   8   BNE $01:F696      ; Bit 1 returns moving variants to integration.
01:F681   8   8   REP #$20
01:F683  16   8   LDA $1F40
01:F686  16   8   BEQ $01:F68A      ; A zero surface preserves the existing integer Y.
01:F688  16   8   STA $08           ; Copy a nonzero surface to +8 without touching the fractional byte.
01:F68A  16   8   SEP #$20
01:F68C   8   8   LDA $0F
01:F68E   8   8   BPL $01:F6D4      ; A clear terminal bit permits the draw attempt.
01:F690   8   8   STZ $19           ; Clear +$19 on selector expiry.
01:F692   8   8   JML $02D928       ; Tail-call slot-only cleanup.
```

### 01:F696

Integrate before speed limits, sampling and the dynamic fallback.

```asm
; Source    M   X   Instruction       Interpretation
01:F696   8   8   JSL $02D7C2       ; The integrator saves P, subtracts sign-extended acceleration bytes from speeds, then adds X speed and subtracts Y speed.
01:F69A   8   8   LDA #$02
01:F69C   8   8   CMP $1D           ; Compare 2 against the high byte of the updated vertical speed.
01:F69E   8   8   BEQ $01:F6A6      ; High byte 2 clears acceleration but preserves the fractional speed.
01:F6A0   8   8   BPL $01:F6A8      ; Otherwise branch on the sign of the byte difference 2 minus high byte. This is not a general unsigned comparison.
01:F6A2   8   8   STA $1D           ; On a negative difference replace the high byte with 2.
01:F6A4   8   8   STZ $1C           ; Clear the low speed byte only on this clamp path.
01:F6A6   8   8   STZ $1E           ; Clear vertical acceleration. This does not reverse displacement already integrated.
01:F6A8   8   8   LDA $1A
01:F6AA   8   8   AND #$F0          ; Discard the bottom four bits for the horizontal stop test.
01:F6AC   8   8   ORA $1B
01:F6AE   8   8   BNE $01:F6B6      ; Any remaining speed bit bypasses the stop. The accepted range is $0000..$000F, excluding small negative values.
01:F6B0   8   8   STZ $1A           ; Zero horizontal speed, low byte first.
01:F6B2   8   8   STZ $1B
01:F6B4   8   8   STZ $1F           ; Clear horizontal acceleration as well.
01:F6B6   8   8   JSR $F6DD         ; Read the material at post-movement integer X, Y minus three.
01:F6B9   8   8   CMP #$0D
01:F6BB   8   8   BEQ $01:F6D4      ; Exact material $0D bypasses the surface fallback.
01:F6BD   8   8   CMP #$0E
01:F6BF   8   8   BEQ $01:F6D4      ; Material $0E does the same. The full returned byte is used.
01:F6C1   8   8   REP #$20
01:F6C3  16   8   LDA $1F40
01:F6C6  16   8   BEQ $01:F6CA      ; When the line is zero, leave Z set for the retirement test.
01:F6C8  16   8   CMP $08           ; Otherwise compare line against integer Y, without subtracting three.
01:F6CA  16   8   SEP #$20          ; Restore byte A without changing comparison flags.
01:F6CC   8   8   BEQ $01:F6D0      ; A zero line or equality retires the record.
01:F6CE   8   8   BCC $01:F6D4      ; Only line strictly less than current integer Y permits the draw.
01:F6D0   8   8   JML $02D928       ; Release without resetting an event claim.
```

### 01:F6D4

Require draw eligibility after either path.

```asm
; Source    M   X   Instruction       Interpretation
01:F6D4   8   8   JSL $02D636       ; The normal camera test uses unsigned offsets plus 32, bounded by 320 horizontally and 288 vertically.
01:F6D8   8   8   LDA $0E
01:F6DA   8   8   BEQ $01:F6D0      ; Zero draw status releases the slot immediately.
01:F6DC   8   8   RTL
```

### 01:F6DD

Sample the unmasked material at a three-pixel offset.

```asm
; Source    M   X   Instruction       Interpretation
01:F6DD   8   8   REP #$30          ; Widen A and indices before copying integer coordinates.
01:F6DF  16  16   LDA $05
01:F6E1  16  16   STA $0000         ; Stage X in absolute scratch.
01:F6E4  16  16   LDA $08
01:F6E6  16  16   SEC
01:F6E7  16  16   SBC #$0003        ; Subtract three from Y with word wraparound.
01:F6EA  16  16   STA $0002         ; Stage Y separately.
01:F6ED  16  16   PHD               ; Preserve the effect direct page.
01:F6EE  16  16   LDA #$0000
01:F6F1  16  16   TCD               ; Install D = 0.
01:F6F2  16  16   JSL $04BF1B       ; Use the foreground cell lookup. It returns the byte offset in X16.
01:F6F6  16  16   LDA $7E2800,X     ; Fetch the map ID word from $7E:2800 + X.
01:F6FA  16  16   TAY               ; Use the word directly as a byte index.
01:F6FB  16  16   LDA $09C2
01:F6FE  16  16   STA $10           ; Install the low 16 address bits read at $09C2.
01:F700  16  16   LDA $09C4
01:F703  16  16   LDA $09C4         ; The repeated load at $09C4 supplies the bank in its low byte.
01:F706  16  16   STA $12           ; The word store puts this bank at +$12. Its high byte lies outside the indirect long pointer.
01:F708  16  16   LDA [$10],Y       ; Read the indexed material through the 24-bit pointer.
01:F70A  16  16   AND #$00FF        ; Discard only the overlapping high byte.
01:F70D  16  16   SEP #$30          ; Return byte A and indices.
01:F70F   8   8   PLD               ; Restore the effect slot in D.
01:F710   8   8   RTS
```

### 04:801D

Player entry orders water checks before the burst countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:801D   8   8   JSR $B162         ; The entry at $04:8002 selects byte widths with D = $09D8. Run the opening surface check.
04:8020   8   8   JSR $B1A8         ; Probe for a material transition.
04:8023   8   8   JSR $B209         ; Continue through the other player environment tests.
04:8026   8   8   JSR $B264         ; Process the next environment gate.
04:8029   8   8   JSR $B332         ; Consume one burst-count visit after those tests.
```

### 04:8059

Separate player call for the dynamic surface.

```asm
; Source    M   X   Instruction       Interpretation
04:8059   8   8   JSR $B180         ; Call the coordinate crossing helper.
```

### 04:8088

Player call for the slower breath producer.

```asm
; Source    M   X   Instruction       Interpretation
04:8088   8   8   JSR $B380         ; Call the counter-driven breath path.
```

### 04:B180

Detect crossing into a nonzero dynamic waterline.

```asm
; Source    M   X   Instruction       Interpretation
04:B180   8   8   REP #$20
04:B182  16   8   LDA $1F40
04:B185  16   8   BEQ $04:B1A5      ; Zero disables this branch.
04:B187  16   8   CMP $08
04:B189  16   8   BCS $04:B19A      ; If line Y is at least the current unsigned integer Y, test for an exit.
04:B18B  16   8   CMP $24
04:B18D  16   8   BCC $04:B1A5      ; If the prior Y also exceeds the line, skip the request.
04:B18F  16   8   SEP #$20
04:B191   8   8   LDA #$20
04:B193   8   8   STA $74           ; A transition from prior Y at most line to current Y greater than line starts a 32-count burst timer.
04:B195   8   8   LDA #$00
04:B197   8   8   JMP $B305         ; Forward parameter 0 to the shared constructor.
```

### 04:B19A

Detect crossing back to Y at most the line.

```asm
; Source    M   X   Instruction       Interpretation
04:B19A  16   8   CMP $24
04:B19C  16   8   BCS $04:B1A5      ; No transition if the previous Y was also at most the line.
04:B19E  16   8   SEP #$20
04:B1A0   8   8   LDA #$01          ; Choose parameter 1.
04:B1A2   8   8   JMP $B305         ; Forward the exit request.
```

### 04:B1A5

Return from an inactive surface branch.

```asm
; Source    M   X   Instruction       Interpretation
04:B1A5  16   8   SEP #$20          ; Restore byte A.
04:B1A7   8   8   RTS
```

### 04:B1A8

Gate a splash on material $0E and an edge in the player history.

```asm
; Source    M   X   Instruction       Interpretation
04:B1A8   8   8   ASL $72           ; Shift the prior low bit into bit 1.
04:B1AA   8   8   STZ $29           ; Use zero X offset.
04:B1AC   8   8   LDA #$08
04:B1AE   8   8   STA $2A           ; Use positive Y offset eight.
04:B1B0   8   8   JSR $B5AD         ; Resolve the player material probe.
04:B1B3   8   8   CMP #$0E
04:B1B5   8   8   BNE $04:B206      ; The returned byte must equal $0E.
04:B1B7   8   8   LDA $27
04:B1B9   8   8   BEQ $04:B206      ; A zero player HP byte rejects the request.
04:B1BB   8   8   LDA #$01
04:B1BD   8   8   TSB $72           ; Latch the new hit in bit 0.
04:B1BF   8   8   LDA #$02
04:B1C1   8   8   BIT $72
04:B1C3   8   8   BNE $04:B206      ; Bit 1 already set means a sustained hit. Skip allocation.
04:B1C5   8   8   JSL $02D859       ; Find a free slot in the forty-record pool. Return A8, X16 with Z set on success.
```

### 04:B1C9

Claim a record before selecting the splash mode.

```asm
; Source    M   X   Instruction       Interpretation
04:B1C9   8  16   BNE $04:B206      ; A full pool skips the remaining setup.
04:B1CB   8  16   LDA #$14
04:B1CD   8  16   JSL $01802B       ; Issue the CPU-side request after allocation. The subsequent word Y immediate uses wide indices.
04:B1D1   8  16   INC $0000,X       ; Claim the slot.
04:B1D4   8  16   LDA #$0C
04:B1D6   8  16   STA $000A,X       ; Choose secondary ID $0C.
04:B1D9   8  16   LDY #$0001        ; Default to exit parameter 1.
```

### 04:B1DC

Choose the subtype using the sign of the integer Y delta.

```asm
; Source    M   X   Instruction       Interpretation
04:B1DC   8  16   REP #$20
04:B1DE  16  16   LDA $08
04:B1E0  16  16   SEC
04:B1E1  16  16   SBC $24           ; Compute current minus saved Y.
04:B1E3  16  16   SEP #$20
04:B1E5   8  16   BEQ $04:B1E9      ; Zero delta joins the entry branch.
04:B1E7   8  16   BMI $04:B1EE      ; Negative delta retains parameter 1.
04:B1E9   8  16   LDA #$20
04:B1EB   8  16   STA $74           ; Nonnegative motion reloads the 32-visit burst timer.
04:B1ED   8  16   DEY               ; Change parameter to zero.
04:B1EE   8  16   TYA
04:B1EF   8  16   STA $000B,X       ; Store the chosen parameter.
04:B1F2   8  16   REP #$21
04:B1F4  16  16   LDA $05
04:B1F6  16  16   STA $0005,X       ; Copy integer player X.
04:B1F9  16  16   LDA $2A
04:B1FB  16  16   AND #$00FF
04:B1FE  16  16   ADC $08           ; Add the zero-extended probe offset to Y.
04:B200  16  16   AND #$FFF0        ; Align down to a 16-pixel cell edge.
04:B203  16  16   STA $0008,X       ; Write integer Y.
```

### 04:B206

Restore player register widths.

```asm
; Source    M   X   Instruction       Interpretation
04:B206  16  16   SEP #$30          ; Force byte A and indices on success or failure.
04:B208   8   8   RTS
```

### 04:B305

Allocate the crossing splash.

```asm
; Source    M   X   Instruction       Interpretation
04:B305   8   8   STA $0000         ; Store parameter zero or one in absolute scratch.
04:B308   8   8   JSL $02D859       ; Request a free secondary slot. No marker link is assigned.
```

### 04:B30C

Use the dynamic surface as the initial splash Y.

```asm
; Source    M   X   Instruction       Interpretation
04:B30C   8  16   BNE $04:B32F      ; Z clear skips all construction.
04:B30E   8  16   LDA #$14
04:B310   8  16   JSL $01802B       ; Issue a CPU-side request only on success.
04:B314   8  16   INC $0000,X       ; Activate the slot.
04:B317   8  16   LDA #$0C
04:B319   8  16   STA $000A,X       ; Set the water effect ID.
04:B31C   8  16   LDA $0000
04:B31F   8  16   STA $000B,X       ; Copy the staged selector.
04:B322   8  16   REP #$21
04:B324  16  16   LDA $05
04:B326  16  16   STA $0005,X       ; Use player integer X.
04:B329  16  16   LDA $1F40
04:B32C  16  16   STA $0008,X       ; Use the line itself for Y.
04:B32F  16  16   SEP #$30          ; Restore byte widths.
04:B331   8   8   RTS
```

### 04:B332

Attempt three bubbles on each fourth countdown step.

```asm
; Source    M   X   Instruction       Interpretation
04:B332   8   8   REP #$10
04:B334   8  16   LDA $74
04:B336   8  16   BEQ $04:B37D      ; A zero timer disables the burst.
04:B338   8  16   DEC A
04:B339   8  16   STA $74           ; Store the decremented byte before testing low bits.
04:B33B   8  16   AND #$03
04:B33D   8  16   BNE $04:B37D      ; Only multiples of four proceed, including zero. From 32 there are eight opportunities and at most 24 records.
04:B33F   8  16   LDY #$0003        ; Use a word counter of three attempts.
04:B342   8  16   JSL $02D859       ; The allocator preserves Y.
04:B346   8  16   BNE $04:B37D      ; A full pool ends the entire batch before consuming another random pair.
04:B348   8  16   INC $0000,X       ; Claim the selected slot.
04:B34B   8  16   LDA #$0C
04:B34D   8  16   STA $000A,X       ; Store the water effect ID.
04:B350   8  16   LDA #$02
04:B352   8  16   STA $000B,X       ; Parameter 2 selects upward speed $0200.
04:B355   8  16   REP #$21
04:B357  16  16   JSL $04BE35       ; Request one random word with carry cleared by REP. The random service restores P.
04:B35B  16  16   AND #$000F
04:B35E  16  16   ADC $05
04:B360  16  16   SEC
04:B361  16  16   SBC #$0008
04:B364  16  16   STA $0005,X       ; Store player X plus a displacement from -8 through +7.
04:B367  16  16   JSL $04BE35       ; Request another random word.
04:B36B  16  16   AND #$0007
04:B36E  16  16   CLC
04:B36F  16  16   ADC $08
04:B371  16  16   CLC
04:B372  16  16   ADC #$0008
04:B375  16  16   STA $0008,X       ; Store player Y plus 8 through 15 pixels.
04:B378  16  16   SEP #$20
04:B37A   8  16   DEY
04:B37B   8  16   BNE $04:B342      ; Continue until three successful claims or the first failure.
04:B37D   8  16   SEP #$30          ; Return to byte widths.
04:B37F   8   8   RTS
```

### 04:B380

Trigger a breath bubble from the player counters.

```asm
; Source    M   X   Instruction       Interpretation
04:B380   8   8   LDA $70
04:B382   8   8   BEQ $04:B3C1      ; Require nonzero +$70.
04:B384   8   8   LDA $27
04:B386   8   8   BEQ $04:B3C1      ; Require nonzero player HP.
04:B388   8   8   INC $71           ; Increment +$71 only when both gates pass.
04:B38A   8   8   LDA $71
04:B38C   8   8   CMP #$3C
04:B38E   8   8   BCC $04:B3C1      ; Wait until the unsigned counter reaches 60.
04:B390   8   8   JSL $02D859       ; Request a secondary slot, returning A8 and X16.
```

### 04:B394

Use the facing-dependent mouth offset.

```asm
; Source    M   X   Instruction       Interpretation
04:B394   8  16   BNE $04:B3BD      ; Failure skips placement but still resets the timer.
04:B396   8  16   INC $0000,X       ; Activate the free record.
04:B399   8  16   LDA #$0C
04:B39B   8  16   STA $000A,X       ; Store the water effect ID.
04:B39E   8  16   LDA #$03
04:B3A0   8  16   STA $000B,X       ; Parameter 3 selects upward speed $0140.
04:B3A3   8  16   REP #$21
04:B3A5  16  16   LDA #$0007
04:B3A8  16  16   BIT $68
04:B3AA  16  16   BVS $04:B3AF      ; Word BIT at +$68 sees bit 6 of +$69. Set selects +7, clear selects -7.
04:B3AC  16  16   LDA #$FFF9
04:B3AF  16  16   CLC
04:B3B0  16  16   ADC $05
04:B3B2  16  16   STA $0005,X       ; Write the integer X sum.
04:B3B5  16  16   LDA $08
04:B3B7  16  16   ADC #$FFFA        ; Add -6 to Y with the carry left by the X addition. At ordinary coordinates the -7 X branch often carries, giving -5 Y instead.
04:B3BA  16  16   STA $0008,X       ; Store Y after the carry-dependent adjustment.
04:B3BD  16  16   SEP #$20
04:B3BF   8  16   STZ $71           ; Clear the counter on either result.
04:B3C1   8  16   SEP #$30          ; Restore byte widths.
04:B3C3   8   8   RTS
```

### 01:A7B1

Gate a producer-supplied trajectory.

```asm
; Source    M   X   Instruction       Interpretation
01:A7B1   8   8   LDA $39
01:A7B3   8   8   BEQ $01:A7BF      ; Require its +$39 byte.
01:A7B5   8   8   LDA $09CC
01:A7B8   8   8   AND #$07
01:A7BA   8   8   BNE $01:A7BF      ; Only when the counter at $09CC is divisible by eight.
01:A7BC   8   8   JSR $A962         ; Call the parameter $42 constructor.
```

### 01:A962

Supply launch velocity and acceleration for parameter $42.

```asm
; Source    M   X   Instruction       Interpretation
01:A962   8   8   PHP               ; Save incoming widths before selecting A8 and X16.
01:A963   8   8   SEP #$20
01:A965   8   8   REP #$10
01:A967   8  16   JSL $02D859       ; Allocate one secondary record.
01:A96B   8  16   BNE $01:A9C9      ; On failure skip motion setup and RNG.
01:A96D   8  16   INC $0000,X       ; Activate the slot.
01:A970   8  16   LDA #$0C
01:A972   8  16   STA $000A,X       ; Set ID $0C.
01:A975   8  16   LDA #$42
01:A977   8  16   STA $000B,X       ; Set bit 6 to retain the supplied motion. Bit 1 still selects bubble movement.
01:A97A   8  16   LDA $11
01:A97C   8  16   AND #$F1
01:A97E   8  16   STA $0011,X       ; The water initializer later replaces this attribute byte.
01:A981   8  16   LDA #$10
01:A983   8  16   JSL $018CA4       ; Apply the sign from owner +$11 bit 6. The helper saves P and uses word BIT at +$10.
01:A987   8  16   STA $001F,X       ; Store signed horizontal drag of magnitude 16.
01:A98A   8  16   LDA #$F0
01:A98C   8  16   STA $001E,X       ; Set signed vertical acceleration to -16. The integrator subtracts it from stored Y speed.
01:A98F   8  16   REP #$20
01:A991  16  16   LDA #$000C
01:A994  16  16   JSL $018CA4       ; Choose a signed 12-pixel offset using the same sign source.
01:A998  16  16   CLC
01:A999  16  16   ADC $05
01:A99B  16  16   STA $0005,X       ; Store integer X.
01:A99E  16  16   LDA $08
01:A9A0  16  16   STA $0008,X       ; Copy integer Y.
01:A9A3  16  16   TXY               ; Retain the child slot in Y.
01:A9A4  16  16   JSL $04BE35       ; Choose a two-bit random index.
01:A9A8  16  16   AND #$0003
01:A9AB  16  16   CLC
01:A9AC  16  16   ADC #$0007
01:A9AF  16  16   BIT $10
01:A9B1  16  16   BVC $01:A9B7      ; Use indices 7..10 by default or add 16 when the facing bit is set.
01:A9B3  16  16   CLC
01:A9B4  16  16   ADC #$0010
01:A9B7  16  16   ASL A             ; Multiply the selected index by four.
01:A9B8  16  16   ASL A
01:A9B9  16  16   TAX
01:A9BA  16  16   LDA $06E18E,X     ; Fetch the X word using long bank $06 addressing.
01:A9BE  16  16   ASL A
01:A9BF  16  16   STA $001A,Y       ; Store double that word as signed X speed.
01:A9C2  16  16   LDA $06E110,X     ; Fetch an independent vertical word at the same stride.
01:A9C6  16  16   STA $001C,Y       ; Store the undoubled signed Y speed.
01:A9C9  16  16   PLP               ; Restore the original caller status.
```

### 01:A9CA

Return to the producer.

```asm
; Source    M   X   Instruction       Interpretation
01:A9CA   8   8   RTS               ; RTS has no width-dependent operand.
```

### 01:F976

Gate a high-bit launch every fourth counter value.

```asm
; Source    M   X   Instruction       Interpretation
01:F976   8   8   LDA $09CC
01:F979   8   8   BIT #$03
01:F97B   8   8   BNE $01:F980      ; Skip the allocation unless the two low bits are zero.
01:F97D   8   8   JSR $F9A2         ; Call the slow-rise producer.
```

### 01:F9A2

Obtain a slot for a slow-rise effect.

```asm
; Source    M   X   Instruction       Interpretation
01:F9A2   8   8   JSL $02D859       ; Return A8, X16 with the free record address on success.
```

### 01:F9A6

Parameter $83 demonstrates the speed override.

```asm
; Source    M   X   Instruction       Interpretation
01:F9A6   8  16   BNE $01:F9D8      ; Failure skips construction.
01:F9A8   8  16   INC $0000,X       ; Claim the record.
01:F9AB   8  16   LDA #$0C
01:F9AD   8  16   STA $000A,X       ; Store ID $0C.
01:F9B0   8  16   LDA #$83
01:F9B2   8  16   STA $000B,X       ; Parameter $83 shares selector 3 with breath but uses rise speed $00C0.
01:F9B5   8  16   REP #$21
01:F9B7  16  16   LDA $08
01:F9B9  16  16   ADC #$0010
01:F9BC  16  16   STA $0008,X       ; Store producer Y plus 16.
01:F9BF  16  16   JSL $04BE35       ; Choose four random bits for horizontal placement.
01:F9C3  16  16   AND #$000F
01:F9C6  16  16   STA $0000         ; Save the nibble as a word.
01:F9C9  16  16   LDA $05
01:F9CB  16  16   SEC
01:F9CC  16  16   SBC #$0008
01:F9CF  16  16   CLC
01:F9D0  16  16   ADC $0000
01:F9D3  16  16   STA $0005,X       ; Store producer X plus -8 through +7.
01:F9D6  16  16   SEP #$20
01:F9D8   8  16   SEP #$10          ; Restore byte indices.
01:F9DA   8   8   RTS
```

## Sources

- `docs/parity/x3-presentation-checks.md`
- `docs/enemies/native/review/X3-MineTortoise.md`
- `XSharp/Engine/Entities/Effects/X3FrostBubble.cs`
- `XSharp/Engine/Entities/Effects/X3WaterSplash.cs`
- `XSharp/Engine/X3Water.cs`
- `XSharp.Tests/X3WaterEffectTests.cs`
- `docs/levels/entity-proximity-activation.md`

## Open questions

- This is static CPU-side evidence. The stage-specific writer or replacement of $1F40 and actual material values in a live room were not established. The separate stage surface helper must not be treated as a proven writer of this word.
- X3Water.CanSubmitBubble checks the sampled material and viewport without a $1F40 fallback. X3WaterSplash.AdvanceSplash has a dynamic-water alternative. The native low-byte and high-byte speed tests are reproduced here as instructions rather than generalized beyond the observed range. No difference in a specific movie is claimed.
- The ordinary player burst and breath producers, one parameter $42 launch and one $83 launch are representative. Other callers and the full animation command stream are outside the review. The source of inherited slot fractions and presentation timing require runtime verification.
