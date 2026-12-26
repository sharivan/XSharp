# X2 — Dash Buster admission, reflected motion and two impact states

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. ID $06 in the $F90D player weapon table is a Dash Buster. It comes from a shot request in the player controller, without a direct stage event. The active dash count at player +$63 also gates selection of a second such shot. The weapon starts six pixels per visit horizontally and remains at its launch point on initialization. Receiver code can reflect it, retire it with an impact, or leave the normal flight path in control. Reflection reverses X and starts an accelerated arc. Off-camera removal skips the spark. Both retirement paths decrement the total and dash-specific counts.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$00 | 1 | Active byte. The allocator checks it together with the adjacent phase. | `80:D0A8`, `80:D0CA`, `00:DB69` |
| Weapon D | +$01 | 1 | Even lifecycle offset. Different receiver paths assign four, six or eight. | `01:884B`, `01:88CF`, `01:88B9`, `08:DB82`, `08:DB13`, `08:DB31` |
| Weapon D | +$04 | 3 | Fraction followed by the two integer X bytes. | `01:8917`, `00:D9B2`, `00:D9C3` |
| Weapon D | +$07 | 3 | Fraction followed by integer Y. | `01:8926`, `00:D9C8`, `00:D9DF` |
| Weapon D | +$0A | 1 | Player weapon ID. No stage family maps directly to this pool. | `80:D100`, `08:B879` |
| Weapon D | +$0E | 1 | Status. Zero after movement removes the shot even if no contact occurred. | `80:D0FE`, `01:8893`, `00:D882` |
| Weapon D | +$11 | 1 | Attribute high byte. Bit six chooses both positive launch X and positive speed. | `01:88E9`, `01:8866`, `01:890B` |
| Weapon D | +$12 | 1 | Presentation selector zero. | `08:B87E`, `00:D886` |
| Weapon D | +$16 | 1 | Sequence family eight. | `01:8882`, `08:C697` |
| Weapon D | +$1A | 2 | Signed X speed in 1/256 pixel units. | `01:886D`, `01:88A4`, `00:D936` |
| Weapon D | +$1C | 2 | Positive upward speed. Initially zero, then $0300 on reflection. | `01:886F`, `01:88A9`, `00:D928` |
| Weapon D | +$1E | 1 | Gravity subtracted before integration. | `01:887A`, `01:88AF`, `00:D91D` |
| Weapon D | +$1F | 1 | Horizontal acceleration magnitude, zero here. | `01:8878`, `00:D92B` |
| Weapon D | +$20 | 2 | Data-bank pointer $06:B5DA. Center offsets zero and half extents four. | `01:8871`, `01:8874` |
| Weapon D | +$30 | 1 | Contact suppression. Multiple increments can occur on one response. | `01:88EB`, `08:D7B6`, `08:DB93`, `01:88B5`, `01:88BC` |
| Weapon D | +$33 | 2 | Contact X, copied to the impact. | `08:DB67`, `08:E181` |
| Weapon D | +$35 | 2 | Contact Y, separate from the player shot count. | `08:DB6D`, `08:E186` |
| Weapon D | +$3C | 1 | Already doubled pose offset into $06:B5F6. | `08:B78A`, `08:B826`, `01:88ED` |
| Player $09D8 | +$33 | 1 | Selection zero keeps the provisional Buster ID. | `08:B6F5`, `08:B7A8`, `08:B881` |
| Player $09D8 | +$35 | 1 | Total active count at $0A0D. | `08:B6EA`, `08:B735`, `08:B7E8`, `01:88C2` |
| Player $09D8 | +$55 | 1 | Dash substitution requires this byte nonzero. | `08:B86F` |
| Player $09D8 | +$59 | 1 | Queued request mapped through the base ID table and then consumed. | `08:B863`, `08:B797`, `08:B834` |
| Player $09D8 | +$63 | 1 | Outstanding dash count at $0A3B. Incremented during initialization and decremented during release. | `08:B873`, `01:885E`, `01:88C5` |
| Player $09D8 | +$67 | 1 | Logical shot limit checked before physical allocation. | `08:B6EC`, `08:B79F` |
| Shared | $1F1E | 1 | ID plus one, seven for this shot. | `08:B6F0`, `08:B71D`, `08:B7D0` |
| Shared | $1F44 | 1 | Cached pose table offset. | `08:B78D`, `08:B829` |
| Small X | +$1A | 2 | Impact stores the weapon slot address. The positive subtype clock path does not dereference it. | `08:E18C` |
| Target D | +$28 | 1 | Damage row number, doubled for a displacement. | `08:DAB2` |
| Data bank $06 | $AF22 | 1 | Base IDs indexed by the halved request byte. | `08:B867` |
| Data bank $06 | $B5F6 | 2 | One horizontal magnitude and one signed Y delta per pose. | `01:88EF`, `01:88FB` |
| Data bank $06 | $F3A4 | 2 | Row-relative offset table and base of the byte damage lookup. | `08:DAB9`, `08:DAD4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F919` | `77 F9` | `80` | `80:F977` | `80:D104` | Player weapon $06. Indexed word at byte offset $0C. |
| `01:8851` | `5B 88` | `01` | `01:885B` | `01:884D` | Initialize. Indexed word at byte offset $00. |
| `01:8853` | `8B 88` | `01` | `01:888B` | `01:884D` | Motion. Indexed word at byte offset $02. |
| `01:8855` | `9C 88` | `01` | `01:889C` | `01:884D` | Reflection. Indexed word at byte offset $04. |
| `01:8857` | `BC 88` | `01` | `01:88BC` | `01:884D` | Lethal impact. Indexed word at byte offset $06. |
| `01:8859` | `BC 88` | `01` | `01:88BC` | `01:884D` | Nonlethal impact. Indexed word at byte offset $08. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Player weapon list. Indexed word at byte offset $00. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Reflection. Indexed word at byte offset $00. |
| `08:DB7B` | `A3 DB` | `08` | `08:DBA3` | `08:DADF` | Other alternate callback. Indexed word at byte offset $02. |
| `80:F665` | `08 F7` | `80` | `80:F708` | `80:D01C` | Small $09 impact. Indexed word at byte offset $12. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Save integer position and dispatch the ID. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Negative status calls the same dispatcher after the position snapshot instructions. |
| `80:D0DA` | `59 D8 00` | encoded | `00:D859` | `80:D0D9` | Refresh visible records without a weapon update. |
| `80:F978` | `4B 88 01` | encoded | `01:884B` | `80:F977` | Enter the Dash Buster controller with the weapon slot as D. |
| `01:885C` | `CD 88` | `01` | `01:88CD` | `01:885B` | Install mode two, facing and integer origin. |
| `01:887D` | `59 D8 00` | encoded | `00:D859` | `01:887C` | Submit the initial location without checking visibility for deletion. |
| `01:8887` | `90 C6 08` | encoded | `08:C690` | `01:8886` | Start selector four. There is no immediate clock decrement. |
| `01:888C` | `19 D9 00` | encoded | `00:D919` | `01:888B` | Subtract accelerations and then integrate. |
| `01:8890` | `59 D8 00` | encoded | `00:D859` | `01:888F` | Test the moved center. |
| `01:8898` | `73 C6 08` | encoded | `08:C673` | `01:8897` | Advance the clock only if the moved slot is visible. |
| `01:88B2` | `59 D8 00` | encoded | `00:D859` | `01:88B1` | Submit unchanged position. |
| `01:88BF` | `67 E1 08` | encoded | `08:E167` | `01:88BE` | Request a small impact effect using the saved contact coordinates. |
| `01:88C9` | `67 DB 00` | encoded | `00:DB67` | `01:88C8` | Clear this player weapon record. |
| `08:9773` | `9A B7` | `08` | `08:B79A` | `08:9772` | Use the fixed pose service. |
| `08:9854` | `E7 B6` | `08` | `08:B6E7` | `08:9853` | Use the phase-dependent service. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Ask for the first free physical slot. Return A8 and X16. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Resolve the provisional ID. |
| `08:B721` | `E9 C4` | `08` | `08:C4E9` | `08:B720` | Process the request while retaining the wide slot index. |
| `08:B77E` | `5A C6` | `08` | `08:C65A` | `08:B77D` | Install the sequence selected by the previous low flag nibble plus the pose base. |
| `08:B7C5` | `02 DB 00` | encoded | `00:DB02` | `08:B7C4` | Try a free record. A8 and X16 on return. |
| `08:B7CB` | `37 B8` | `08` | `08:B837` | `08:B7CA` | Resolve the ID and restore the slot index. |
| `08:B7D4` | `E9 C4` | `08` | `08:C4E9` | `08:B7D3` | Process the request with X restored wide. |
| `08:B830` | `5A C6` | `08` | `08:C65A` | `08:B82F` | Use the original undoubled argument for the sequence. |
| `08:B886` | `26 B9` | `08` | `08:B926` | `08:B885` | Selection zero goes to the shared descriptor return. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Check overlap of the two descriptors. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Enter the receiver with the weapon address in X. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Calculate overlap coordinates. |
| `08:E16D` | `97 DA 00` | encoded | `00:DA97` | `08:E16C` | Allocate a 32-byte small record. |
| `80:F709` | `2F EA 01` | encoded | `01:EA2F` | `80:F708` | Call the small-object controller. |
| `01:EA51` | `90 C6 08` | encoded | `08:C690` | `01:EA50` | Apply selector one. |
| `01:EA7A` | `73 C6 08` | encoded | `08:C673` | `01:EA79` | Tick immediately on this route. |
| `01:EA92` | `5C DB 00` | encoded | `00:DB5C` | `01:EA91` | Return its slot to the small pool. |
| `01:EA96` | `59 D8 00` | encoded | `00:D859` | `01:EA95` | Tail-call normal presentation. |
| `2F:A018` | `5A A9 2F` | encoded | `2F:A95A` | `08:C6A5` | Family eight long pointer read as a word and a bank byte at $08:C6AD. |
| `01:8872` | `DA B5` | `06` | `06:B5DA` | `01:8871` | Bank-$06 collision descriptor from the immediate operand installed in weapon +$20. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary player weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; First record $10D8.
80:D0A5  16   8   TCD               ; Make it the direct page.
80:D0A6  16   8   SEP #$30          ; Narrow A and indexes.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip inactive low headers.
80:D0AC   8   8   JSR $D0F0         ; Save integer position and dispatch the ID.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A nonzero restriction flag changes the scheduler.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Step $40.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; End before $1318 after nine records.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; Skip inactive slots.
80:D0CE   8   8   BPL $80:D0D5      ; Positive active bytes bypass updates.
80:D0D0   8   8   JSR $D0FA         ; Negative status calls the same dispatcher after the position snapshot instructions.
80:D0D3   8   8   BRA $80:D0DD      ; Continue at restriction test.
```

### 80:D0D5

Retained visibility and next slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Bit seven clear suppresses presentation.
80:D0D9   8   8   JSL $00D859       ; Refresh visible records without a weapon update.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Exit restriction by rejoining the ordinary loop.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Continue with the same boundaries.
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

ID dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Snapshot X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Snapshot Y.
80:D0FA  16   8   SEP #$20          ; Restricted dispatch enters here.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear bit seven of the old status.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Use twice the ID as a byte index in bank $80.
```

### 80:F977

ID $06 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F977   8   8   JSL $01884B       ; Enter the Dash Buster controller with the weapon slot as D.
80:F97B   8   8   RTS               ; Resume the slot pass.
```

### 01:884B

Five lifecycle offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:884B   8   8   LDX $01           ; Read the phase without additional scaling.
01:884D   8   8   JSR ($8851,X)     ; The last two words point to one impact handler.
01:8850   8   8   RTL               ; Return to the bridge.
```

### 01:885B

Initialize without advancing position.

```asm
; Source    M   X   Instruction       Interpretation
01:885B   8   8   JSR $88CD         ; Install mode two, facing and integer origin.
01:885E   8   8   INC $0A3B         ; Increment the player dash count after the slot has been admitted.
01:8861   8   8   REP #$20
01:8863  16   8   LDA #$0600
01:8866  16   8   BIT $10           ; Word BIT reads bit six of +$11 into V.
01:8868  16   8   BVS $01:886D      ; Set keeps positive $0600.
01:886A  16   8   LDA #$FA00
01:886D  16   8   STA $1A           ; Horizontal velocity is signed six pixels per call.
01:886F  16   8   STZ $1C           ; No initial vertical velocity.
01:8871  16   8   LDA #$B5DA
01:8874  16   8   STA $20           ; Select descriptor $06:B5DA.
01:8876  16   8   SEP #$20
01:8878   8   8   STZ $1F           ; Clear X acceleration.
01:887A   8   8   STZ $1E           ; Clear gravity.
01:887C   8   8   JSL $00D859       ; Submit the initial location without checking visibility for deletion.
01:8880   8   8   LDA #$08
01:8882   8   8   STA $16           ; Animation family eight.
01:8884   8   8   LDA #$04
01:8886   8   8   JSL $08C690       ; Start selector four. There is no immediate clock decrement.
01:888A   8   8   RTS
```

### 01:888B

Normal flight.

```asm
; Source    M   X   Instruction       Interpretation
01:888B   8   8   JSL $00D919       ; Subtract accelerations and then integrate.
01:888F   8   8   JSL $00D859       ; Test the moved center.
01:8893   8   8   LDA $0E
01:8895   8   8   BEQ $01:88C2      ; Zero status goes straight to count release, skipping the impact request.
01:8897   8   8   JSL $08C673       ; Advance the clock only if the moved slot is visible.
01:889B   8   8   RTS
```

### 01:889C

Reflect without motion this visit.

```asm
; Source    M   X   Instruction       Interpretation
01:889C   8   8   REP #$20
01:889E  16   8   LDA $1A
01:88A0  16   8   EOR #$FFFF
01:88A3  16   8   INC A
01:88A4  16   8   STA $1A           ; Reverse horizontal velocity.
01:88A6  16   8   LDA #$0300
01:88A9  16   8   STA $1C           ; Set upward speed $0300.
01:88AB  16   8   SEP #$20
01:88AD   8   8   LDA #$40
01:88AF   8   8   STA $1E           ; Gravity $40 will be subtracted before each later displacement.
01:88B1   8   8   JSL $00D859       ; Submit unchanged position.
01:88B5   8   8   INC $30           ; Increment the contact suppression byte again.
01:88B7   8   8   LDA #$02
01:88B9   8   8   STA $01           ; Return to mode two without another animation tick here.
01:88BB   8   8   RTS
```

### 01:88BC

Impact from mode six or eight.

```asm
; Source    M   X   Instruction       Interpretation
01:88BC   8   8   INC $30           ; Increment the suppression byte.
01:88BE   8   8   JSL $08E167       ; Request a small impact effect using the saved contact coordinates.
```

### 01:88C2

Shared retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:88C2   8   8   DEC $0A0D         ; Decrement player +$35, including on off-camera removal.
01:88C5   8   8   DEC $0A3B         ; Decrement player +$63. Neither decrement clamps.
01:88C8   8   8   JSL $00DB67       ; Clear this player weapon record.
01:88CC   8   8   RTS
```

### 01:88CD

Place the shot using a pair of gun offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:88CD   8   8   LDA #$02
01:88CF   8   8   STA $01           ; Set mode two.
01:88D1   8   8   LDY #$04
01:88D3   8   8   LDA $0A
01:88D5   8   8   CMP #$01
01:88D7   8   8   BNE $01:88DB      ; Only ID one changes the low attribute base. ID six keeps four.
01:88D9   8   8   LDY #$06
01:88DB   8   8   STY $0000
01:88DE   8   8   LDX $1FAD         ; Read the stage index. It is overwritten before indexing the offsets.
01:88E1   8   8   LDA $09E9
01:88E4   8   8   AND #$70          ; Preserve player attribute bits four through six.
01:88E6   8   8   ORA $0000
01:88E9   8   8   STA $11           ; Store combined flags.
01:88EB   8   8   STZ $30           ; Enable normal receiver scans.
01:88ED   8   8   LDX $3C           ; Read the already scaled pose byte.
01:88EF   8   8   LDA $B5F6,X       ; Use the bank-$06 horizontal magnitude.
01:88F2   8   8   STA $0000
01:88F5   8   8   STZ $0001         ; Zero extend horizontal magnitude.
01:88F8   8   8   STZ $0003
01:88FB   8   8   LDA $B5F7,X       ; Read signed Y offset from the next byte.
01:88FE   8   8   STA $0002
01:8901   8   8   BPL $01:8906      ; STA left the sign from the Y load intact.
01:8903   8   8   DEC $0003         ; Make a negative offset into a signed word.
01:8906   8   8   REP #$20
01:8908  16   8   LDA $0000
01:890B  16   8   BIT $10           ; Read facing from bit six of the high attribute byte.
01:890D  16   8   BVS $01:8913      ; Set keeps the positive magnitude.
01:890F  16   8   EOR #$FFFF
01:8912  16   8   INC A
01:8913  16   8   CLC
01:8914  16   8   ADC $09DD         ; Add the player integer X.
01:8917  16   8   STA $05           ; Leave the old X fraction intact.
01:8919  16   8   LDX $0A
01:891B  16   8   CPX #$01
01:891D  16   8   BEQ $01:8928      ; ID six takes the Y write.
01:891F  16   8   LDA $09E0
01:8922  16   8   CLC
01:8923  16   8   ADC $0002         ; Add the signed vertical offset.
01:8926  16   8   STA $08           ; Update only integer Y.
01:8928  16   8   SEP #$20
01:892A   8   8   RTS
```

### 00:D919

Per-axis velocity changes.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Preserve caller status.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Isolate the low byte of the acceleration pair.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store old upward velocity minus unsigned gravity.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Read the horizontal byte independently.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Store old X velocity minus that amount.
00:D938  16   8   BRA $00:D9B0      ; Join the shared fixed-point integrator.
```

### 00:D9B0

Integrate without a second status push.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21          ; Clear carry before the horizontal add.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Apply velocity to fraction and low integer byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Include sign and carry in high integer byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Positive upward velocity subtracts from screen Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Apply borrow and sign to upper Y.
00:D9E1   8   8   PLP               ; Restore A8 and X8 for this caller.
```

### 00:D9E2

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return after restoring the original byte widths.
```

### 00:D859

Visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Require unsigned X distance plus 32 below 320.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Require unsigned Y distance plus 16 below 256.
00:D877  16   8   BCC $00:D87E      ; Both tests pass to queue selection.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Otherwise clear +$0E.
00:D87D   8   8   RTL
```

### 00:D87E

Presentation directory.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20          ; Incoming carry branch at $00:D877 preserves word A and byte X. Narrow A here.
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Mark visible before queue capacity testing.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Normal weapon selection supplies zero. A negative selector is remapped to ten.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Select the list by byte offset.
```

### 00:D8B0

Ordinary zero list.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Queue full leaves the visibility byte set.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Store the record pointer.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Increment only on insertion.
00:D8C4   8   8   RTL
```

### 00:DB67

Direct clear.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear active and major state.
00:DB6B  16   8   STZ $02           ; Clear nested state.
00:DB6D  16   8   STZ $0E           ; Clear visibility and clock flags.
00:DB6F  16   8   STZ $2C           ; Also clear +$2C and +$2D. Fractions remain.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:976A

Fixed caller example.

```asm
; Source    M   X   Instruction       Interpretation
08:976A   8   8   LDA $3B
08:976C   8   8   BIT #$40
08:976E   8   8   BEQ $08:9775      ; Skip without a fresh shot edge.
08:9770   8   8   LDA #$1D          ; Supply pose $1D.
08:9772   8   8   JSR $B79A         ; Use the fixed pose service.
```

### 08:984B

Phase-dependent caller example.

```asm
; Source    M   X   Instruction       Interpretation
08:984B   8   8   LDA $3B
08:984D   8   8   BIT #$40
08:984F   8   8   BEQ $08:9856      ; Skip without an edge.
08:9851   8   8   LDA #$01          ; Supply base one.
08:9853   8   8   JSR $B6E7         ; Use the phase-dependent service.
```

### 08:B6E2

Early shot refusal.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E2   8   8   SEP #$10
08:B6E4   8   8   STZ $59           ; Clear the request even without a new record.
08:B6E6   8   8   RTS
```

### 08:B6E7

Phase-based admission.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000         ; Save the pose base in absolute scratch.
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Refuse when the active count is at least its limit.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; A pending request blocks another.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711      ; Selection zero bypasses special locks.
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711
08:B70D   8   8   LDA $7D
08:B70F   8   8   BNE $08:B6E2      ; The last special gate can also refuse.
08:B711   8   8   JSL $00DB02       ; Ask for the first free physical slot. Return A8 and X16.
```

### 08:B715

Phase-based activation and pose.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; No slot skips the activation.
08:B717   8  16   JSR $B837         ; Resolve the provisional ID.
08:B71A   8  16   BEQ $08:B795      ; Z set rejects.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Publish ID plus one before the activation lock.
08:B720   8  16   JSR $C4E9         ; Process the request while retaining the wide slot index.
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; Nonzero +$3D bypasses activation.
08:B735   8  16   INC $35           ; Increase the active count.
08:B737   8  16   INC $0000,X       ; Set the header active.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746      ; A zero request retains a cleared +$18.
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; The $0C selection exception does not apply to Buster.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; Normal subtype zero.
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y       ; Read pose enable using ID plus one.
08:B767   8  16   BEQ $08:B795      ; Skip pose work on a zero entry.
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50
08:B76D   8  16   STZ $6F
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001         ; Save the old player countdown.
08:B774   8  16   PHX
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A         ; Install the sequence selected by the previous low flag nibble plus the pose base.
08:B780   8  16   PLX
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F          ; Read the low nibble again after setup.
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A             ; Double before storing.
08:B78A   8  16   STA $003C,X       ; Weapon pose offset.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13           ; Restore the old player countdown.
```

### 08:B795

Shared exit.

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8  16   SEP #$10          ; Standard return after allocation has wide X. An early refusal from the other service has byte X.
08:B797   8   8   STZ $59           ; Consume the request.
08:B799   8   8   RTS
```

### 08:B79A

Fixed admission.

```asm
; Source    M   X   Instruction       Interpretation
08:B79A   8   8   STA $0000         ; Preserve the fixed pose argument.
08:B79D   8   8   LDA $35
08:B79F   8   8   CMP $67
08:B7A1   8   8   BCS $08:B795      ; Count at or above capacity rejects.
08:B7A3   8   8   LDA $1F1E
08:B7A6   8   8   BNE $08:B795      ; Pending request rejects.
08:B7A8   8   8   LDA $33
08:B7AA   8   8   BEQ $08:B7C4      ; Selection zero goes directly to the allocator.
08:B7AC   8   8   LDA $A5
08:B7AE   8   8   BIT #$04
08:B7B0   8   8   BNE $08:B795
08:B7B2   8   8   LDA $33
08:B7B4   8   8   CMP #$02
08:B7B6   8   8   BEQ $08:B7C4
08:B7B8   8   8   CMP #$06
08:B7BA   8   8   BEQ $08:B7C4
08:B7BC   8   8   CMP #$0C
08:B7BE   8   8   BEQ $08:B7C4
08:B7C0   8   8   LDA $7D
08:B7C2   8   8   BNE $08:B832      ; The remaining selection-specific gate uses +$7D.
08:B7C4   8   8   JSL $00DB02       ; Try a free record. A8 and X16 on return.
```

### 08:B7C8

Fixed activation and pose.

```asm
; Source    M   X   Instruction       Interpretation
08:B7C8   8  16   BNE $08:B832      ; On exhaustion skip all record writes.
08:B7CA   8  16   JSR $B837         ; Resolve the ID and restore the slot index.
08:B7CD   8  16   BEQ $08:B832      ; Reject if Z set.
08:B7CF   8  16   INC A
08:B7D0   8  16   STA $1F1E         ; Publish ID plus one.
08:B7D3   8  16   JSR $C4E9         ; Process the request with X restored wide.
08:B7D6   8  16   BIT $87
08:B7D8   8  16   BVC $08:B7E4
08:B7DA   8  16   LDA #$40
08:B7DC   8  16   TRB $87
08:B7DE   8  16   LDA #$03
08:B7E0   8  16   JSL $008549
08:B7E4   8  16   LDA $3D
08:B7E6   8  16   BNE $08:B832      ; Nonzero +$3D prevents activation.
08:B7E8   8  16   INC $35           ; Count one more player shot.
08:B7EA   8  16   INC $0000,X       ; Activate the candidate.
08:B7ED   8  16   STZ $0018,X
08:B7F0   8  16   LDA $59
08:B7F2   8  16   BEQ $08:B7F9      ; Zero request keeps zero in +$18.
08:B7F4   8  16   LDA $A9
08:B7F6   8  16   STA $0018,X
08:B7F9   8  16   LDY #$0000
08:B7FC   8  16   LDA $33
08:B7FE   8  16   CMP #$0C
08:B800   8  16   BNE $08:B80D      ; Selection zero keeps subtype zero.
08:B802   8  16   LDA $1F35
08:B805   8  16   BEQ $08:B80D
08:B807   8  16   STA $0030,X
08:B80A   8  16   LDY #$0001
08:B80D   8  16   TYA
08:B80E   8  16   STA $000B,X       ; Store the subtype.
08:B811   8  16   LDA $1F1E
08:B814   8  16   AND #$FF
08:B816   8  16   TAY
08:B817   8  16   LDA $AFDB,Y       ; ID six indexes entry seven, which is one.
08:B81A   8  16   BEQ $08:B832      ; Suppression would skip pose storage after activation.
08:B81C   8  16   LDA #$10
08:B81E   8  16   STA $50
08:B820   8  16   STZ $6F
08:B822   8  16   LDA $0000
08:B825   8  16   ASL A             ; Double the unmodified pose argument.
08:B826   8  16   STA $003C,X       ; Save in the weapon.
08:B829   8  16   STA $1F44         ; Also cache the pose globally.
08:B82C   8  16   LDA $0000
08:B82F   8  16   JSR $C65A         ; Use the original undoubled argument for the sequence.
08:B832   8  16   SEP #$10          ; Narrow indexes.
08:B834   8   8   STZ $59           ; Consume pending request.
08:B836   8   8   RTS
```

### 00:DB02

Nine-record allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Begin at $10D8.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; Test both active and phase bytes for zero.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Step 64 bytes.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Stop before $1318.
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Failure leaves X=$1318 and Z clear.
00:DB1B   8  16   RTL
```

### 00:DAFF

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force Z and A8 without narrowing indexes.
00:DB01   8  16   RTL
```

### 08:B837

Initial descriptor gates.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Zero request bypasses special checks.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856      ; So does selection zero.
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853      ; Certain special selections require no active shots.
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856
08:B853   8  16   LDA #$00          ; Zero A also sets Z for the refusal return.
08:B855   8  16   RTS
```

### 08:B856

Conditional substitution of ID six.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Selection zero bypasses the $02-specific restriction.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Preserve the wide slot pointer in Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A             ; Half of the request byte indexes the base ID table.
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X
08:B86A   8  16   STA $000A,Y       ; Store provisional ID at the candidate.
08:B86D   8  16   BNE $08:B87C      ; Only a zero provisional ID can become six.
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C      ; A clear player +$55 leaves ID zero.
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C      ; Nonzero player +$63 also leaves ID zero.
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y       ; Write six when both gates permit.
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Set the weapon list offset to zero.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Nonzero selection instead enters special processing, which may replace the provisional ID.
08:B885   8  16   JMP $B926         ; Selection zero goes to the shared descriptor return.
```

### 08:B926

Successful Buster descriptor return.

```asm
; Source    M   X   Instruction       Interpretation
08:B926   8  16   STZ $0012,X       ; X still holds the base table index here. Y holds the candidate slot.
08:B929   8  16   LDA $000A,Y       ; Read candidate ID.
08:B92C   8  16   TYX               ; TYX leaves Z clear from the nonzero address even for ID zero.
08:B92D   8  16   SEP #$20          ; Keep wide indexes on return to the admission code.
08:B92F   8  16   RTS
```

### 08:C51C

End of request service.

```asm
; Source    M   X   Instruction       Interpretation
08:C51C   8   8   REP #$10          ; Restore wide index mode before pulling saved X.
08:C51E   8  16   PLX               ; Recover the slot pointer.
08:C51F   8  16   RTS
```

### 08:D79A

Target-side weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; No low-seven-bit HP skips the scan.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Nonzero target lock skips.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require a visible target.
08:D7AC   8  16   LDX #$10D8        ; Begin at the first player weapon.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip inactive.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip any suppressed weapon.
08:D7BB   8  16   JSL $08D865       ; Check overlap of the two descriptors.
08:D7BF   8  16   BCC $08:D7C4      ; Carry clear skips.
08:D7C1   8  16   JMP $DA9B         ; Enter the receiver with the weapon address in X.
```

### 08:D7C4

Advance after a rejected weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Step 64 bytes.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Continue until the exclusive end.
```

### 08:D7D0

Receiver early return.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0  16  16   SEP #$30          ; Normalize both widths. Earlier rejection can enter with byte A.
08:D7D2   8   8   LDA #$00          ; Return zero.
08:D7D4   8   8   RTL
```

### 08:DA9B

Select damage or an alternate reaction.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Remember the weapon address.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; Zero extend ID.
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; ID six bypasses the ID seven link.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A             ; Double target row +$28.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Fetch row displacement at $06:F3A4.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add weapon ID six.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read the actual table byte at this combined offset.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative values enter damage handling.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F          ; Mask the high bit to get an even action offset.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; $80 chooses reflection through the first word at $08:DB79.
08:DAE2   8  16   LDX $0000         ; Recover weapon pointer.
08:DAE5   8  16   BRA $08:DB38      ; Continue to contact calculation.
```

### 08:DAE7

Damage and nonlethal return.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004         ; Zero damage clears the result but still continues.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; Six bypasses the extra cue route.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Keep seven HP bits.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the selected damage byte.
08:DB05   8  16   BMI $08:DB28      ; Negative or zero takes the lethal path.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27           ; Save remaining HP.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Set the weapon to mode eight.
08:DB16   8  16   STZ $0002,X       ; Clear the nested state bytes.
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; ID six takes the increment.
08:DB23   8  16   INC $0030,X       ; Suppress new contacts.
08:DB26   8  16   BRA $08:DB34      ; Join the common HP marking path.
```

### 08:DB28

Lethal response and contact direction.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear target HP.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Select mode six without the preceding nonlethal suppression increment.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the receiver high bit.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D
08:DB3D   8  16   LDY $001A,X       ; Direction uses horizontal speed when nonzero.
08:DB40   8  16   BEQ $08:DB4B
08:DB42   8  16   BPL $08:DB54
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D
08:DB49   8  16   BRA $08:DB54      ; Join contact calculation.
```

### 08:DB4B

Stationary fallback.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05           ; Compare integer X against target X.
08:DB50   8  16   BCC $08:DB54
08:DB52   8  16   BRA $08:DB44      ; Join direction assignment.
```

### 08:DB54

Save contact for later impact.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Calculate overlap coordinates.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Weapon +$33 receives contact X.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Weapon +$35 receives contact Y.
08:DB70  16  16   SEP #$30          ; Normalize both widths.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40          ; Report alternate response through V where requested.
08:DB77   8   8   PLA
08:DB78   8   8   RTL
```

### 08:DB7D

Receiver reflection callback.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Set mode four.
08:DB85   8  16   STZ $0002,X       ; Reset the nested state.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; ID six is neither exception.
08:DB93   8  16   INC $0030,X       ; Increment weapon suppression before the mode-four dispatch.
08:DB96   8  16   STZ $0004
08:DB99   8  16   INC $0005         ; Flag alternate response.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E
08:DBA2   8  16   RTS
```

### 08:DBA3

Second alternate callback.

```asm
; Source    M   X   Instruction       Interpretation
08:DBA3   8  16   LDX $0000
08:DBA6   8  16   LDA #$08
08:DBA8   8  16   STA $0001,X       ; Select eight directly. This branch requires a matching negative table byte.
08:DBAB   8  16   RTS
```

### 08:E167

Spawn impact if a small record is free.

```asm
; Source    M   X   Instruction       Interpretation
08:E167   8   8   PHP
08:E168   8   8   SEP #$20
08:E16A   8   8   REP #$10
08:E16C   8  16   JSL $00DA97       ; Allocate a 32-byte small record.
08:E170   8  16   BNE $08:E18F      ; Failure skips all writes but the weapon still retires.
08:E172   8  16   INC $0000,X
08:E175   8  16   LDA #$09
08:E177   8  16   STA $000A,X       ; Local small ID nine.
08:E17A   8  16   LDA #$01
08:E17C   8  16   STA $000B,X       ; Subtype one.
08:E17F   8  16   REP #$20
08:E181  16  16   LDA $33
08:E183  16  16   STA $0005,X       ; Copy contact X.
08:E186  16  16   LDA $35
08:E188  16  16   STA $0008,X       ; Copy contact Y.
08:E18B  16  16   TDC               ; Use the weapon direct page as a value.
08:E18C  16  16   STA $001A,X       ; Store the slot address in the small record at +$1A.
08:E18F  16  16   PLP               ; Restore A8 and X8 on success or failure.
```

### 08:E190

Impact helper return.

```asm
; Source    M   X   Instruction       Interpretation
08:E190   8   8   RTL               ; Caller retires the weapon next.
```

### 00:DA97

Small allocator for impacts.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Empty header returns via $00:DAFF.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Step $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Forty possible records below $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Nonzero means exhaustion.
00:DAB0   8  16   RTL
```

### 80:D018

Independent small-object dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A           ; Load the local ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Use $F653 for the impact.
```

### 80:F708

Impact bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F708   8   8   JSL $01EA2F       ; Call the small-object controller.
80:F70C   8   8   RTS
```

### 01:EA2F

Impact initialization through subtype check.

```asm
; Source    M   X   Instruction       Interpretation
01:EA2F   8   8   LDA $01
01:EA31   8   8   BNE $01:EA79      ; Initialized records advance directly.
01:EA33   8   8   INC $01           ; Mark the new record initialized.
01:EA35   8   8   STZ $18
01:EA37   8   8   LDA $09E9
01:EA3A   8   8   AND #$30
01:EA3C   8   8   ORA #$04
01:EA3E   8   8   STA $11
01:EA40   8   8   LDA #$17
01:EA42   8   8   STA $16           ; Set family $17.
01:EA44   8   8   LDA #$FF
01:EA46   8   8   STA $12           ; Request the alternate presentation list via $FF.
01:EA48   8   8   LDA #$78
01:EA4A   8   8   STA $1E
01:EA4C   8   8   LDA $0B
01:EA4E   8   8   AND #$7F
01:EA50   8   8   JSL $08C690       ; Apply selector one.
01:EA54   8   8   LDA $0B
01:EA56   8   8   BPL $01:EA79      ; Positive subtype one takes the clock path rather than the moving negative variant.
```

### 01:EA79

Impact clock path.

```asm
; Source    M   X   Instruction       Interpretation
01:EA79   8   8   JSL $08C673       ; Tick immediately on this route.
01:EA7D   8   8   LDA $0B
01:EA7F   8   8   BMI $01:EA99      ; Positive subtype one skips the signed movement case.
01:EA81   8   8   LDA $0F
01:EA83   8   8   BPL $01:EA95      ; Nonterminal flags continue.
01:EA85   8   8   LDA $13
01:EA87   8   8   CMP #$01
01:EA89   8   8   BEQ $01:EA91      ; Negative flag and countdown one retire.
01:EA8B   8   8   BRA $01:EA95      ; Other counts still submit.
```

### 01:EA91

Clear the impact.

```asm
; Source    M   X   Instruction       Interpretation
01:EA91   8   8   JML $00DB5C       ; Return its slot to the small pool.
```

### 01:EA95

Submit the impact.

```asm
; Source    M   X   Instruction       Interpretation
01:EA95   8   8   JML $00D859       ; Tail-call normal presentation.
```

### 00:DB5C

Small cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear active and phase together.
00:DB60  16   8   STZ $02           ; Clear nested states.
00:DB62  16   8   STZ $0E           ; Clear visibility and control byte.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 08:C690

Install sequence by family and selector.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Triple the family byte.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; For ID six, family eight uses $2F:A018.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Load the bank separately.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the selector.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read the relative word for selector four at $2F:A962.
08:C6BF  16  16   ADC $14           ; Add the family base.
08:C6C1  16  16   STA $14           ; Install the record. X16 on setup and X8 on the tick path.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Set the countdown.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Store control flags.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore saved status.
```

### 08:C6DA

Sequence return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; This weapon calls in byte widths.
```

### 08:C673

Clock advancement.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement first.
08:C679   8   8   BNE $08:C6D8      ; Keep the same record if nonzero.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Add the three-byte stride.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; Normal flags install the next record directly.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Negative flags use a relative adjustment.
08:C68E  16   8   BRA $08:C6C1      ; Join clock installation.
```

## Sources

- `docs/parity/native-code/x2/x2-service-08b79a.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `XSharp.Gameplay.X2/Module.cs`
- `XSharp.Gameplay.X2/NativeBuster.cs`
- `XSharp.Gameplay.X2/PlayerWeaponController.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `XSharpShared/Engine/Players/X2/BusterAnimationData.cs`
- `XSharp.Tests/X2BusterControlTests.cs`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The two sampled player call sites illustrate fixed and phase-relative pose construction. They do not establish which shot a specific player state will actually produce. The normal path for selection zero and request zero reads provisional ID zero at $06:AF22. It substitutes six only when +$55 is nonzero and +$63 is zero. The ID-plus-one pose enable for six is $01 at $06:AFE2. A fixed argument $1D yields pair index $3A, horizontal magnitude 14 and Y delta minus three.
- The primary receiver uses relative offsets. For example row zero supplies $00B2, so weapon six reads $80 at $06:F45C and selects reflection. Other rows select direct damage. This static lookup does not establish that a particular enemy is reachable or uses that row on a particular visit. Alternate targets may use their own receiver. The candidate reference in the small effect is an address without a generation check.
- XSharp.Gameplay.X2 registers this path when EnableNativeBuster is enabled. PlayerWeaponController.Create maps a dash lemon to six. NativeBuster initializes through X2BusterControl.GunOrigin, preserves slot fractions and skips movement at frame counter zero. Its impact path also reserves from the forty small slots and passes the weapon address. The reviewed X2BusterControl hitbox, launch speed and camera limits agree with these local constants. All 64 gun offset pairs in BusterAnimationData matched the 128 bytes starting at $06:B5F6.
- There is a controller-level difference after reflection. X2BusterControl.Step handles IDs zero and six together and stores a constant screen Y displacement of minus three. For ID six, $01:88AF writes gravity $40 and $00:D919 subtracts it from upward speed before motion. Starting at Y 100 with no fractional part, the first two movement visits after the stationary turn give native Y 97.25 and 94.75 versus managed 97 and 94, assuming unobstructed on-camera flight. The existing normal reflection test does not establish ID six behavior. No in-game discrepancy was measured.
- Only the recorded X2 USA image was checked. Shared material in HunterBaseStudio describes runtime metadata. Scheduling under pause, simultaneous contact ordering and host presentation were not exercised in either project.
