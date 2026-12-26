# X3 — Stage 01 carrier and its timed actor $4F release

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Across the 15 original event streams, type 3 ID $2C appears only at stage $01 index 41, subtype zero, (2720,1408). The little-endian word at $3CCE4D selects $3CD15C. Its seven-byte record at $3CD293 has the block terminator in the X word. The controller replaces that position with camera offsets (+160,-32), descends and makes one allocation attempt for $4F before ascending. No direct $4F placement was found. The catalog calls $2C Genjibo. The traceable relationship is a placed carrier and a separate active encounter, without a verified name for the latter. The common five-byte row supplies $05 at +$27 on the carrier. The spawned actor explicitly sets its own +$27 to $12 after its entry gate. The bridge and dispatcher use the bank $80 LoROM mirror of $00. The low-RAM slot loop sets both widths to eight bits. Absolute ROM data examples assume DBR $06 as established at $008038..$00803B.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $0D18 through $10D7 | 960 | Fifteen actor records, stride $40. Processing tests the activity byte. Allocation requires zero activity and phase as one word. | `80:DCC2`, `80:DCC8`, `80:DCD7`, `80:DCDA`, `02:D8A9`, `02:D8AC`, `02:D8B3`, `02:D8B7` |
| Type 3 slot | +$0A | 1 | ID multiplied by two in byte A at dispatch. The carrier writes $4F to the new slot. | `80:DD20`, `05:BAF2`, `02:E160` |
| Carrier direct page | +$01 | 1 | Phase offsets zero, two and four for setup, active logic and retirement. | `05:B9CA`, `05:BA03`, `05:BADE` |
| Carrier direct page | +$02 | 1 | Active step offsets zero through ten in increments of two. Six selects the release sequence. | `05:BA05`, `05:BA19`, `05:BA38`, `05:BA4F`, `05:BA6C`, `05:BAB1`, `05:BACB` |
| Carrier direct page | +$05 | 2 | Integer X in pixels. Replaced by camera X plus 160 and copied directly to the spawned slot. | `05:B9EF`, `05:BAF7`, `05:BAF9` |
| Carrier direct page | +$08 | 2 | Integer Y in pixels. Starts at camera Y minus 32. Release copies this word plus 32 to the child. Fractional position is not copied. | `05:B9F8`, `05:BA47`, `05:BAFC`, `05:BB02` |
| Carrier direct page | +$0E | 1 | Range flag refreshed after movement. The dispatcher first clears bit seven. An accepted $81 still reads as nonzero on the following visit. | `80:DD1E`, `05:BAD8`, `02:D658`, `02:D65F` |
| Carrier direct page | +$0F | 1 | Previous marker byte. Bit seven is required after the 60-count hold, before entering the 120-count release stage. | `05:BA86`, `05:BA88`, `05:BA22` |
| Carrier direct page | +$12 | 1 | Queue class four. Even offsets address words in bank $02. | `05:B9E4`, `02:D663` |
| Carrier direct page | +$1C | 2 | Signed word in 1/256 pixel per movement visit. The service at $02D812 subtracts it from Y. Starts at -512 and steps toward +512 in increments of 32 separated by a hold at zero. | `05:B9FD`, `05:BA62`, `05:BA64`, `05:BABE`, `05:BAC0` |
| Carrier direct page | +$34 | 1 | Sixty initial visits, then sixty before the marker check. The next 120-count interval triggers allocation exactly when decrement leaves 90. | `05:BA0B`, `05:BA32`, `05:BA72`, `05:BA7F`, `05:BA83`, `05:BA94`, `05:BA9C`, `05:BA9E` |
| Carrier direct page | +$35 | 1 | Zero before the marker, one during the 120-count delay, two when exiting that step. The counter advances independently of spawn success. | `05:BA6E`, `05:BA7B`, `05:BA90`, `05:BAAD` |
| ROM assuming DBR $06 | $E365 | 5 | Row $E28E + 5 * ($2C - 1). Selectors $67 and $5E precede contact one, HP five and response $0E. | `02:E16C`, `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Carrier direct page | +$26 | 3 | Consecutive contact, HP and response bytes populated from the common row. The reviewed carrier active wrapper has no incoming hit call equivalent to the child check. | `02:E182`, `02:E187`, `02:E18C` |
| Low RAM | $1E5D | 2 | Camera integer X used during initialization and the subsequent range checks. | `05:B9EC`, `02:D63B` |
| Low RAM | $1E60 | 2 | Camera integer Y used during entry, descent threshold and range checks. In ordinary relative pixels, accepted Y runs from -32 through 255. | `05:B9F5`, `05:BA44`, `02:D64A` |
| Low RAM | $00EB | 1 | Class-four queue count, bounded by 32. | `02:D6B9`, `02:D6BC`, `02:D6CA` |
| Low RAM | $07C0 | 64 | Up to 32 low-RAM slot base addresses with a two-byte stride. | `02:D6C0`, `02:D6C5` |
| Low RAM | $1F5F | 1 | Bit zero is raised by the carrier and cleared by the spawned actor on its delayed ending path. Other bits are preserved. | `05:B9DB`, `3C:C38D` |
| Low RAM | $1F60 | 1 | Child entry sets $FF, delayed cleanup restores zero. | `3C:BF79`, `3C:C390` |
| Extended WRAM | $7FCD90 | 1 | Cleared by the carrier at initialization. Later use is not established here. | `05:BA0F` |
| Low RAM | $0A03 | 1 | Child initialization waits for bit two. No timeout is visible in that step. | `3C:BF23`, `3C:BF26` |
| Actor $4F direct page | +$01 | 1 | Child phase byte. Zero handles setup, two combat and four the ending delay. | `3C:BECE`, `3C:BFC4`, `3C:BFEF` |
| Actor $4F direct page | +$02 | 1 | Setup offsets 0, 2, 4 and 6. Reused for the combat table after reset. | `3C:BF04`, `3C:BF20`, `3C:BFAD`, `3C:BFBC`, `3C:BFC6`, `3C:BFCB` |
| Actor $4F direct page | +$20 | 2 | The entry path writes the low and high descriptor bytes separately to form $CDE3. | `3C:BF2C`, `3C:BF30` |
| Actor $4F direct page | +$26 | 3 | Explicit contact value three, HP eighteen and response $18. A positive hit result later writes response one. | `3C:BF50`, `3C:BF5B`, `3C:BF5F`, `3C:BFD6`, `3C:BFE4` |
| Actor $4F direct page | +$3A | 1 | Child-specific 60-visit setup countdown. | `3C:BFA9`, `3C:BFB0` |
| Low RAM | $0880 | 40 | Twenty words zeroed at child step zero, including the later shared counters and coordinate bytes. | `3C:BF13`, `3C:BF15`, `3C:BF1A` |
| Low RAM | $08A1 | 3 | Initial HP copy and the low integer X and adjusted Y bytes, in that order. | `3C:BF52`, `3C:BF34`, `3C:BF3E` |
| Low RAM | $0890 | 1 | Countdown loaded with 240 at the transition to phase four. Final cleanup follows decrement to zero. | `3C:BFF3`, `3C:C37B`, `3C:C37E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA87` | `E3 FB` | `80` | `80:FBE3` | `80:DD24` | ID $2C bridge. Program-bank table offset $58. |
| `80:FACD` | `92 FC` | `80` | `80:FC92` | `80:DD24` | ID $4F bridge. Program-bank table offset $9E. |
| `05:B9CF` | `D5 B9` | `05` | `05:B9D5` | `05:B9CC` | Initialize the carrier independently of the placement coordinates. Program-bank table offset $00. |
| `05:B9D1` | `19 BA` | `05` | `05:BA19` | `05:B9CC` | Active carrier dispatcher. Program-bank table offset $02. |
| `05:B9D3` | `E1 BA` | `05` | `05:BAE1` | `05:B9CC` | Carrier retirement. Program-bank table offset $04. |
| `05:BA26` | `32 BA` | `05` | `05:BA32` | `05:BA1B` | Initial wait. Program-bank table offset $00. |
| `05:BA28` | `3B BA` | `05` | `05:BA3B` | `05:BA1B` | Descend at fixed speed. Program-bank table offset $02. |
| `05:BA2A` | `58 BA` | `05` | `05:BA58` | `05:BA1B` | Brake to zero. Program-bank table offset $04. |
| `05:BA2C` | `7B BA` | `05` | `05:BA7B` | `05:BA1B` | Wait before release. Program-bank table offset $06. |
| `05:BA2E` | `B4 BA` | `05` | `05:BAB4` | `05:BA1B` | Accelerate upward. Program-bank table offset $08. |
| `05:BA30` | `D4 BA` | `05` | `05:BAD4` | `05:BA1B` | Leave the active range. Program-bank table offset $0A. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Queue an in-range class-four slot. Program-bank table offset $04. |
| `3C:BED3` | `04 BF` | `3C` | `3C:BF04` | `3C:BED0` | Child setup step table. Program-bank table offset $00. |
| `3C:BED5` | `CB BF` | `3C` | `3C:BFCB` | `3C:BED0` | Check for the end of child combat. Program-bank table offset $02. |
| `3C:BED7` | `44 C3` | `3C` | `3C:C344` | `3C:BED0` | Release room state when the child ending countdown expires. Program-bank table offset $04. |
| `3C:BF09` | `11 BF` | `3C` | `3C:BF11` | `3C:BF06` | Start with setup step zero. Program-bank table offset $00. |
| `3C:BF0B` | `23 BF` | `3C` | `3C:BF23` | `3C:BF06` | Wait for the child entry condition and initialize dedicated combat fields. Program-bank table offset $02. |
| `3C:BF0D` | `B0 BF` | `3C` | `3C:BFB0` | `3C:BF06` | Delay before entry. Program-bank table offset $04. |
| `3C:BF0F` | `BF BF` | `3C` | `3C:BFBF` | `3C:BF06` | Switch to child combat. Program-bank table offset $06. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Type 3 dispatch. |
| `80:FBE4` | `CA B9 05` | encoded | `05:B9CA` | `80:FBE3` | Carrier phase table. |
| `05:B9DF` | `5C E1 02` | encoded | `02:E15C` | `05:B9DE` | Compute the ID-based record used by the carrier. |
| `05:BA1F` | `36 D6 02` | encoded | `02:D636` | `05:BA1E` | Refresh camera-relative range after a carrier step. |
| `05:BAA5` | `E5 BA` | `05` | `05:BAE5` | `05:BAA4` | Attempt to allocate actor $4F. |
| `05:BAE2` | `28 D9 02` | encoded | `02:D928` | `05:BAE1` | Common retirement. |
| `05:BAE8` | `A7 D8 02` | encoded | `02:D8A7` | `05:BAE7` | Find a type 3 slot. |
| `80:FC93` | `CE BE 3C` | encoded | `3C:BECE` | `80:FC92` | Independent actor $4F phase dispatch. |
| `3C:C394` | `28 D9 02` | encoded | `02:D928` | `3C:C393` | Common retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Ordinary type 3 processing loop.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start at the same low-RAM address as the allocator.
80:DCC5  16   8   TCD               ; Set D to the current slot.
80:DCC6  16   8   SEP #$30          ; Normalize accumulator and index widths before reading a slot.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip an inactive slot.
80:DCCC   8   8   JSR $DD10         ; Process the actor selected by D.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A nonzero global changes the subsequent processing path.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance by $40 bytes.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Repeat below $10D8 exclusive.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Type 3 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Snapshot the integer X and Y words.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit seven in the prior +$0E value.
80:DD20   8   8   LDA $0A           ; Read ID.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Index the word table at $FA2F by twice the ID.
```

### 80:FBE3

ID $2C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBE3   8   8   JSL $05B9CA       ; Long call to the carrier in bank $05, then return to the slot loop.
80:FBE7   8   8   RTS
```

### 05:B9CA

Carrier phase table.

```asm
; Source    M   X   Instruction       Interpretation
05:B9CA   8   8   LDX $01
05:B9CC   8   8   JMP ($B9CF,X)     ; Use the even phase directly as a byte offset into three bank $05 words.
```

### 05:B9D5

Initialize the carrier independently of the placement coordinates.

```asm
; Source    M   X   Instruction       Interpretation
05:B9D5   8   8   JSL $04D1CA       ; Run player setup. Its internal zero-HP check returns to this caller.
05:B9D9   8   8   LDA #$01
05:B9DB   8   8   TSB $1F5F         ; Set bit zero of the shared room byte while retaining other bits.
05:B9DE   8   8   JSL $02E15C       ; Apply the type 3 five-byte defaults. The helper returns with both widths eight.
05:B9E2   8   8   LDA #$04
05:B9E4   8   8   STA $12           ; Select processing class four.
05:B9E6   8   8   REP #$20
05:B9E8  16   8   LDA #$00A0
05:B9EB  16   8   CLC
05:B9EC  16   8   ADC $1E5D
05:B9EF  16   8   STA $05           ; Set integer X to camera X plus 160.
05:B9F1  16   8   LDA #$FFE0
05:B9F4  16   8   CLC
05:B9F5  16   8   ADC $1E60
05:B9F8  16   8   STA $08           ; Set integer Y to camera Y minus 32.
05:B9FA  16   8   LDA #$FE00
05:B9FD  16   8   STA $1C           ; Initial signed native vertical speed is -512 in 1/256 pixel units.
05:B9FF  16   8   SEP #$20
05:BA01   8   8   LDA #$02
05:BA03   8   8   STA $01           ; Set active phase two.
05:BA05   8   8   STZ $02           ; Reset both step bytes.
05:BA07   8   8   STZ $03
05:BA09   8   8   LDA #$3C
05:BA0B   8   8   STA $34           ; Wait sixty handler visits.
05:BA0D   8   8   LDA #$00
05:BA0F   8   8   STA $7FCD90       ; Clear the explicit long-addressed byte.
05:BA13   8   8   LDA #$00
05:BA15   8   8   JML $04B967       ; Start script zero and return through the shared service.
```

### 05:BA19

Active carrier dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
05:BA19   8   8   LDX $02
05:BA1B   8   8   JSR ($BA26,X)     ; Call one of six bank $05 states selected by the byte offset.
05:BA1E   8   8   JSL $02D636       ; Refresh the range and processing flag after the state returns.
05:BA22   8   8   JML $04B94A       ; Advance the current script last. State logic sees the earlier marker.
```

### 05:BA32

Initial wait.

```asm
; Source    M   X   Instruction       Interpretation
05:BA32   8   8   DEC $34           ; Decrement before testing.
05:BA34   8   8   BNE $05:BA3A      ; Wait while nonzero.
05:BA36   8   8   LDA #$02
05:BA38   8   8   STA $02           ; Set offset two. Movement begins on the next dispatch.
05:BA3A   8   8   RTS
```

### 05:BA3B

Descend at fixed speed.

```asm
; Source    M   X   Instruction       Interpretation
05:BA3B   8   8   JSL $02D812       ; Subtract the signed speed from Y, moving down two pixels.
05:BA3F   8   8   REP #$21          ; Widen A and clear carry.
05:BA41  16   8   LDA #$006C
05:BA44  16   8   ADC $1E60         ; Form camera Y plus 108.
05:BA47  16   8   CMP $08           ; Compare that threshold against the moved integer Y.
05:BA49  16   8   SEP #$20
05:BA4B   8   8   BPL $05:BA57      ; Stay while bit 15 of threshold minus Y is clear, including equality.
05:BA4D   8   8   LDA #$04
05:BA4F   8   8   STA $02           ; On crossing set step four.
05:BA51   8   8   LDA #$01
05:BA53   8   8   JSL $04B967       ; Start script one.
05:BA57   8   8   RTS
```

### 05:BA58

Brake to zero.

```asm
; Source    M   X   Instruction       Interpretation
05:BA58   8   8   JSL $02D812       ; Move using the old speed.
05:BA5C   8   8   REP #$20
05:BA5E  16   8   LDA #$0020
05:BA61  16   8   CLC
05:BA62  16   8   ADC $1C           ; Increase the native speed by 32 subpixels.
05:BA64  16   8   STA $1C           ; Store the new signed speed.
05:BA66  16   8   SEP #$20
05:BA68   8   8   BNE $05:BA7A      ; Stay until the 16-bit sum is exactly zero. SEP preserves Z.
05:BA6A   8   8   LDA #$06
05:BA6C   8   8   STA $02           ; Enter the release sequence.
05:BA6E   8   8   STZ $35           ; Reset the release stage.
05:BA70   8   8   LDA #$3C
05:BA72   8   8   STA $34           ; Set a sixty-visit wait.
05:BA74   8   8   LDA #$02
05:BA76   8   8   JSL $04B967       ; Start script two.
05:BA7A   8   8   RTS
```

### 05:BA7B

Wait before release.

```asm
; Source    M   X   Instruction       Interpretation
05:BA7B   8   8   LDA $35
05:BA7D   8   8   BNE $05:BA98      ; A nonzero release stage runs the longer countdown.
05:BA7F   8   8   LDA $34
05:BA81   8   8   BEQ $05:BA86      ; Only an already-zero timer samples the marker.
05:BA83   8   8   DEC $34           ; Decrement and return even if the result is zero.
05:BA85   8   8   RTS
```

### 05:BA86

Check the previous script marker.

```asm
; Source    M   X   Instruction       Interpretation
05:BA86   8   8   LDA $0F
05:BA88   8   8   BPL $05:BAB3      ; Bit seven clear leaves the timer at zero and retries this check.
05:BA8A   8   8   LDA #$03
05:BA8C   8   8   JSL $04B967       ; Start script three.
05:BA90   8   8   INC $35           ; Set the release stage to one.
05:BA92   8   8   LDA #$78
05:BA94   8   8   STA $34           ; Load a fresh 120-count delay.
05:BA96   8   8   BRA $05:BAB3      ; Return without spending a count yet.
```

### 05:BA98

Single allocation opportunity.

```asm
; Source    M   X   Instruction       Interpretation
05:BA98   8   8   LDA $34
05:BA9A   8   8   BEQ $05:BAA7      ; An already-zero timer ends this stage.
05:BA9C   8   8   DEC $34           ; Decrement once.
05:BA9E   8   8   LDA $34
05:BAA0   8   8   CMP #$5A          ; Compare the reduced value with 90.
05:BAA2   8   8   BNE $05:BAB3      ; All other values skip allocation.
05:BAA4   8   8   JMP $BAE5         ; Tail-jump into the spawn helper on visit 30. Its RTS returns to the active dispatcher.
```

### 05:BAA7

Finish the release hold.

```asm
; Source    M   X   Instruction       Interpretation
05:BAA7   8   8   LDA #$02
05:BAA9   8   8   JSL $04B967       ; Return to script two.
05:BAAD   8   8   INC $35           ; Advance the release stage.
05:BAAF   8   8   LDA #$08
05:BAB1   8   8   STA $02           ; Enter acceleration step eight on the visit after reaching zero.
05:BAB3   8   8   RTS
```

### 05:BAB4

Accelerate upward.

```asm
; Source    M   X   Instruction       Interpretation
05:BAB4   8   8   JSL $02D812       ; Integrate first, starting with zero speed.
05:BAB8   8   8   REP #$20
05:BABA  16   8   LDA #$0020
05:BABD  16   8   CLC
05:BABE  16   8   ADC $1C           ; Increase speed by 32 subpixels.
05:BAC0  16   8   STA $1C           ; Save the new velocity.
05:BAC2  16   8   CMP #$0200
05:BAC5  16   8   SEP #$20
05:BAC7   8   8   BNE $05:BAD3      ; Continue until the word is exactly +512.
05:BAC9   8   8   LDA #$0A
05:BACB   8   8   STA $02           ; Enter fixed-speed exit.
05:BACD   8   8   LDA #$04
05:BACF   8   8   JSL $04B967       ; Start script four.
05:BAD3   8   8   RTS
```

### 05:BAD4

Leave the active range.

```asm
; Source    M   X   Instruction       Interpretation
05:BAD4   8   8   JSL $02D812       ; Move up two pixels.
05:BAD8   8   8   LDA $0E
05:BADA   8   8   BNE $05:BAE0      ; Nonzero +$0E permits another update. This flag is read before the wrapper refreshes it.
05:BADC   8   8   LDA #$04
05:BADE   8   8   STA $01           ; Zero selects retirement phase four.
05:BAE0   8   8   RTS
```

### 05:BAE1

Carrier retirement.

```asm
; Source    M   X   Instruction       Interpretation
05:BAE1   8   8   JML $02D928       ; Clear the slot through the shared service, independently of the spawned actor.
```

### 05:BAE5

Attempt to allocate actor $4F.

```asm
; Source    M   X   Instruction       Interpretation
05:BAE5   8   8   REP #$10          ; Use wide indexes for the slot address.
05:BAE7   8  16   JSL $02D8A7       ; Scan the type 3 pool. Both exits give byte A and wide X.
05:BAEB   8  16   BNE $05:BB05      ; Failure skips all child writes. The timer has already passed its sole trigger.
05:BAED   8  16   INC $0000,X       ; Activate the free leading byte.
05:BAF0   8  16   LDA #$4F
05:BAF2   8  16   STA $000A,X       ; Assign ID $4F. No subtype or owner pointer is initialized here.
05:BAF5   8  16   REP #$20
05:BAF7  16  16   LDA $05
05:BAF9  16  16   STA $0005,X       ; Copy the parent integer X only.
05:BAFC  16  16   LDA $08
05:BAFE  16  16   CLC
05:BAFF  16  16   ADC #$0020        ; Add 32 to the parent integer Y.
05:BB02  16  16   STA $0008,X       ; Store the child Y word.
05:BB05  16  16   SEP #$30          ; Normalize both widths on either path. Failure arrives with byte A, success with word A.
05:BB07   8   8   RTS
```

### 02:E15C

Compute the ID-based record used by the carrier.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Widen both widths.
02:E15E  16  16   STZ $30           ; Clear the pair at +$30.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Keep just the ID byte.
02:E165  16  16   DEC A
02:E166  16  16   STA $0000         ; Save ID minus one.
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Form five times ID minus one in parentheses, $00D7 for $2C.
02:E16F  16  16   STA $0000         ; Save the offset and transfer it to X.
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear three motion words through +$1F.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Set phase two.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Copy table byte two to +$26, one here.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Byte three supplies HP five.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Byte four gives response $0E.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Store the first selector $67.
02:E193   8  16   LDA $E28F,X       ; Read selector $5E and zero extend with XBA.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Store the first indexed lookup result.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Store the second result as flags.
02:E1A7   8  16   STZ $10           ; Clear +$10.
02:E1A9   8  16   SEP #$30          ; Return to both byte widths.
02:E1AB   8   8   RTL
```

### 02:D8A7

Find a type 3 slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30          ; Widen A and indexes.
02:D8A9  16  16   LDX #$0D18        ; First candidate $0D18.
02:D8AC  16  16   LDA $0000,X       ; Test the complete first word including phase.
02:D8AF  16  16   BEQ $02:D8C1      ; Zero preserves the address in X.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Scan fifteen slots ending before $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
02:D8C0   8  16   RTL
```

### 02:D8C1

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z, retain wide X and the free address.
02:D8C3   8  16   RTL
```

### 02:D928

Common retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear two bytes starting at activity.
02:D92C  16   8   STZ $02           ; Clear both state bytes.
02:D92E  16   8   STZ $0E           ; Clear the flag and marker pair. This helper does not reset the global room bit.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 02:D636

Refresh camera-relative range after a carrier step.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract the camera X origin.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020        ; Add 32 modulo 65536.
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; An unsigned result of at least 320 fails.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y from the actor integer Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020        ; Bias by 32.
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; An unsigned result below 288 passes.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the whole range byte on failure.
02:D65A   8   8   RTL
```

### 02:D65B

Accept the actor and select its processing class.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Restore byte A without changing branch flags.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +$0E to $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; Use class four for the carrier.
02:D665   8   8   BPL $02:D669      ; Nonnegative class values index the dispatch unchanged.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Use the class as a bank $02 byte offset.
```

### 02:D6B9

Queue an in-range class-four slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB
02:D6BC   8   8   CMP #$20
02:D6BE   8   8   BCS $02:D6CD      ; At 32 entries return without queuing. The parent flag was already set.
02:D6C0   8   8   ASL A             ; Double the byte count for word storage.
02:D6C1   8   8   TAX
02:D6C2   8   8   REP #$20
02:D6C4  16   8   TDC               ; Read the actor direct-page address.
02:D6C5  16   8   STA $07C0,X       ; Write the two-byte slot address.
02:D6C8  16   8   SEP #$20
02:D6CA   8   8   INC $00EB         ; Advance the queue count.
02:D6CD   8   8   RTL
```

### 80:FC92

ID $4F bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC92   8   8   JSL $3CBECE       ; The allocated actor goes to bank $3C, not the routine following the carrier helper.
80:FC96   8   8   RTS
```

### 3C:BECE

Independent actor $4F phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:BECE   8   8   LDX $01
3C:BED0   8   8   JMP ($BED3,X)     ; Index the bank $3C phase table. This review follows phases zero, two and four.
```

### 3C:BF04

Child setup step table.

```asm
; Source    M   X   Instruction       Interpretation
3C:BF04   8   8   LDX $02
3C:BF06   8   8   JMP ($BF09,X)     ; Four byte offsets select clear, gate, delay and entry. The parent does not explicitly zero this step.
```

### 3C:BF11

Start with setup step zero.

```asm
; Source    M   X   Instruction       Interpretation
3C:BF11   8   8   REP #$20
3C:BF13  16   8   LDX #$26          ; Start at offset $26 for a descending word loop.
3C:BF15  16   8   STZ $0880,X       ; Clear bytes $0880 through $08A7.
3C:BF18  16   8   DEX
3C:BF19  16   8   DEX
3C:BF1A  16   8   BPL $3C:BF15      ; Continue through offset zero for twenty writes.
3C:BF1C  16   8   SEP #$20
3C:BF1E   8   8   LDA #$02
3C:BF20   8   8   STA $02           ; Select the gate step.
3C:BF22   8   8   RTL
```

### 3C:BF23

Wait for the child entry condition and initialize dedicated combat fields.

```asm
; Source    M   X   Instruction       Interpretation
3C:BF23   8   8   LDA $0A03
3C:BF26   8   8   BIT #$04
3C:BF28   8   8   BEQ $3C:BF22      ; A clear bit two of $0A03 returns without advancing.
3C:BF2A   8   8   LDA #$E3
3C:BF2C   8   8   STA $20           ; Set the low byte of the descriptor address.
3C:BF2E   8   8   LDA #$CD
3C:BF30   8   8   STA $21           ; Complete the $CDE3 descriptor word.
3C:BF32   8   8   LDA $05
3C:BF34   8   8   STA $08A2         ; Copy the low integer X byte.
3C:BF37   8   8   LDA $08
3C:BF39   8   8   SEC
3C:BF3A   8   8   SBC #$08          ; Subtract eight from the low integer Y byte only.
3C:BF3C   8   8   STA $08           ; Commit the byte without propagation to the next one.
3C:BF3E   8   8   STA $08A3         ; Copy that result to the shared state.
3C:BF41   8   8   LDA #$13
3C:BF43   8   8   STA $00C1         ; Set a global control byte.
3C:BF46   8   8   LDA #$01
3C:BF48   8   8   STA $0E           ; Set the activity flag for contact.
3C:BF4A   8   8   STZ $11           ; Clear local flags and the +$30 timer.
3C:BF4C   8   8   STZ $30
3C:BF4E   8   8   LDA #$12
3C:BF50   8   8   STA $27           ; Set HP to eighteen without calling the common $2C initializer.
3C:BF52   8   8   STA $08A1         ; Duplicate the starting value.
3C:BF55   8   8   LSR A
3C:BF56   8   8   STA $0884         ; Store half that amount, nine.
3C:BF59   8   8   LDA #$03
3C:BF5B   8   8   STA $26           ; Set contact value three.
3C:BF5D   8   8   LDA #$18
3C:BF5F   8   8   STA $28           ; Set response byte $18.
3C:BF61   8   8   REP #$20
3C:BF63  16   8   LDA $CDF5
3C:BF66  16   8   STA $0302         ; Copy three setup words through $0306.
3C:BF69  16   8   LDA $CDF7
3C:BF6C  16   8   STA $0304
3C:BF6F  16   8   LDA $CDF9
3C:BF72  16   8   STA $0306
3C:BF75  16   8   SEP #$20
3C:BF77   8   8   LDA #$FF
3C:BF79   8   8   STA $1F60         ; Set the adjacent shared byte to $FF.
3C:BF7C   8   8   LDA $08E00A
3C:BF80   8   8   STA $0882         ; Seed two shared bytes from one long read.
3C:BF83   8   8   STA $0883
3C:BF86   8   8   LDY #$A2
3C:BF88   8   8   JSL $00872F       ; Run the common request helper. It returns in byte modes via $008799.
3C:BF8C   8   8   LDA #$09
3C:BF8E   8   8   STA $00CF         ; Set the paired control bytes at $00CF and $00CE to nine.
3C:BF91   8   8   LDA #$09
3C:BF93   8   8   STA $00CE
3C:BF96   8   8   LDA #$13
3C:BF98   8   8   STA $00C1         ; Set the global control byte again.
3C:BF9B   8   8   STZ $3D           ; Clear the three end-of-slot bytes through +$3F.
3C:BF9D   8   8   STZ $3E
3C:BF9F   8   8   STZ $3F
3C:BFA1   8   8   STZ $12           ; Reset the class byte.
3C:BFA3   8   8   LDA #$01
3C:BFA5   8   8   STA $3C           ; Set +$3C to one.
3C:BFA7   8   8   LDA #$3C
3C:BFA9   8   8   STA $3A           ; Arm a 60-count delay.
3C:BFAB   8   8   LDA #$04
3C:BFAD   8   8   STA $02           ; Enter child step four.
3C:BFAF   8   8   RTL
```

### 3C:BFB0

Delay before entry.

```asm
; Source    M   X   Instruction       Interpretation
3C:BFB0   8   8   DEC $3A
3C:BFB2   8   8   BNE $3C:BFBE      ; Wait until the decremented byte reaches zero.
3C:BFB4   8   8   LDY #$A4
3C:BFB6   8   8   JSL $00872F       ; Submit a second request.
3C:BFBA   8   8   LDA #$06
3C:BFBC   8   8   STA $02           ; Enter step six.
3C:BFBE   8   8   RTL
```

### 3C:BFBF

Switch to child combat.

```asm
; Source    M   X   Instruction       Interpretation
3C:BFBF   8   8   JSR $C3C9         ; Call the local setup helper.
3C:BFC2   8   8   LDA #$02
3C:BFC4   8   8   STA $01           ; Set phase two.
3C:BFC6   8   8   STZ $02           ; Reset both attack state bytes.
3C:BFC8   8   8   STZ $03
3C:BFCA   8   8   RTL
```

### 3C:BFCB

Check for the end of child combat.

```asm
; Source    M   X   Instruction       Interpretation
3C:BFCB   8   8   LDX $02
3C:BFCD   8   8   JSR ($C007,X)     ; Run a child-specific state before checking counters or HP.
3C:BFD0   8   8   LDA $30
3C:BFD2   8   8   BEQ $3C:BFD6      ; A zero timer skips decrement.
3C:BFD4   8   8   DEC $30           ; Decrease a running timer.
3C:BFD6   8   8   LDA $27
3C:BFD8   8   8   BEQ $3C:BFED      ; Zero HP enters the ending path.
3C:BFDA   8   8   JSL $04CB74       ; Query the shared hit service.
3C:BFDE   8   8   BMI $3C:BFED      ; A negative result also enters the ending path.
3C:BFE0   8   8   BEQ $3C:BFF6      ; Zero skips the positive-response writes.
3C:BFE2   8   8   LDA #$01
3C:BFE4   8   8   STA $28           ; Set response one on a positive result.
3C:BFE6   8   8   LDA #$3C
3C:BFE8   8   8   STA $088F         ; Load sixty in the shared timer.
3C:BFEB   8   8   BRA $3C:BFF6      ; Join the common post-update calls.
```

### 3C:BFED

Select the child ending phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:BFED   8   8   LDA #$04
3C:BFEF   8   8   STA $01           ; Set phase four.
3C:BFF1   8   8   LDA #$F0
3C:BFF3   8   8   STA $0890         ; Load $F0 into the ending countdown.
3C:BFF6   8   8   JSL $04CB31       ; Even on the transition the common contact service still runs.
3C:BFFA   8   8   JSR $C404         ; Begin the local post-update sequence.
3C:BFFD   8   8   JSR $C398         ; Run the second local helper.
3C:C000   8   8   JSR $C3C9         ; Repeat the helper used when combat began.
3C:C003   8   8   JSR $C435         ; Run the last local helper.
3C:C006   8   8   RTL
```

### 3C:C344

Release room state when the child ending countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
3C:C344   8   8   JSL $02DAE7       ; Call the shared service before the final timer test.
3C:C348   8   8   LDA $00C1
3C:C34B   8   8   AND #$04
3C:C34D   8   8   BEQ $3C:C35B      ; Bit two clear skips the conditional control write.
3C:C34F   8   8   LDA $09CB
3C:C352   8   8   AND #$02
3C:C354   8   8   BEQ $3C:C35B      ; The second bit of $09CB must also be set.
3C:C356   8   8   LDA #$13
3C:C358   8   8   STA $00C1         ; Write $13 to the control byte.
3C:C35B   8   8   REP #$20
3C:C35D  16   8   LDA #$FFF0
3C:C360  16   8   STA $0000         ; Seed two signed scratch words with -16.
3C:C363  16   8   STA $0002
3C:C366  16   8   LDA #$0020
3C:C369  16   8   STA $0004         ; Write two dimensions of 32.
3C:C36C  16   8   STA $0006
3C:C36F  16   8   LDA #$0007
3C:C372  16   8   STA $0008         ; Pass the final scratch word seven.
3C:C375  16   8   SEP #$20
3C:C377   8   8   JSL $04D6FB       ; Run the helper with those scratch arguments.
3C:C37B   8   8   DEC $0890         ; Count down from $F0.
3C:C37E   8   8   BNE $3C:C397      ; Return while nonzero.
3C:C380   8   8   LDA #$13
3C:C382   8   8   STA $00C1         ; Restore the control byte.
3C:C385   8   8   LDA #$01
3C:C387   8   8   JSL $04D5E5       ; Run the final service with argument one.
3C:C38B   8   8   LDA #$01
3C:C38D   8   8   TRB $1F5F         ; Clear precisely the bit set by the $2C carrier.
3C:C390   8   8   STZ $1F60         ; Clear the byte set to $FF by this child.
3C:C393   8   8   JML $02D928       ; Tail-call slot retirement.
```

### 3C:C397

Keep the ending phase active.

```asm
; Source    M   X   Instruction       Interpretation
3C:C397   8   8   RTL               ; Return for another countdown visit.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `EnemyExtractor/Data/catalog.json`
- `docs/bosses/X3.md`
- `docs/enemies/common-enemy-roster.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- No runtime capture. The event establishes a placement, not activation or an observed room transition. The roster and boss module show no named Genjibo or Shurikein binding. The ID link alone does not resolve the Shurikein label in the inventory.
- With fixed camera and zero Y fraction, the descent exceeds +108 on move 71 at +110. Braking adds 17 pixels over sixteen visits, placing the carrier at +127 and the successful release at +159 before the child adjusts itself. These are arithmetic predictions. The actual wait for marker bit seven varies with script timing.
- Only the child entry, handoff and exit are covered here. The child attack table, the source of the $0A03 gate and the wider effects of the shared room bytes need separate review. No parent backpointer is written by the spawn helper. The normal child exit clears the room bit. No equivalent clear on a failed allocation appears in this carrier path. Other cleanup mechanisms remain possible.
