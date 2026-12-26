# X3 — Dr. Doppler projectile $1E uses separate aimed and linked updates

X3 USA. Dr. Doppler actor $48 with parameter zero reaches both emitters from $13:D58A. The stage extract has stage $0C records 53 and 56 for this actor, with parameters one and zero respectively. The first takes a different branch. Projectile $1E has no direct placement family. Directory $80:F8D8 resolves its slot $80:F914 to $80:F9CF and then $05:B1DB. Moving shots aim from an offset center. The linked form tracks the owner, skips presentation on even ticks during ordinary tracking, then changes only the low X byte during extension. Both forms schedule removal on lifecycle four. XSharp and HunterBaseStudio share the verified $02:D8DE allocator receipt in their Neon Tiger research. The same eight-slot pool applies here.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X3 hostile projectile direct page | +$00 | 1 | Activation starts at one. The linked form sets bit 6. Only bit 7 allows a restricted-pass callback. | `13:DC09`, `05:B259`, `80:DC83`, `80:DC87`, `02:D935` |
| X3 hostile projectile direct page | +$01 | 1 | Lifecycle offsets $00..$0A in steps of two select six words. State four releases the slot on a later dispatch. | `05:B1DB`, `05:B238`, `05:B26F`, `05:B289`, `05:B2A9`, `02:D935` |
| X3 hostile projectile direct page | +$02 | 1 | Linked phase offsets zero, two and four select control wait, owner tracking and X-only extension. | `05:B1FA`, `05:B2AC`, `05:B2CD`, `05:B2FB`, `02:D937` |
| X3 hostile projectile direct page | +$04 | 3 | X coordinate in 16.8 units. Integer word begins at +$05. Final linked alignment replaces only its low integer byte. | `13:DC2E`, `05:B225`, `02:D795`, `02:D7A2`, `05:B2DF`, `05:B325` |
| X3 hostile projectile direct page | +$07 | 3 | Y coordinate in 16.8 units. The moving setup subtracts five only at +$08. Tracking copies the integer word and the last phase leaves Y intact. | `13:DC33`, `05:B22E`, `02:D7AB`, `02:D7BE`, `05:B2E4` |
| X3 hostile projectile direct page | +$0A | 1 | Hostile projectile ID $1E. The scheduler doubles it for the $F8D8 table. | `13:DC0E`, `80:DCB9`, `80:DCBB` |
| X3 hostile projectile direct page | +$0B | 1 | Raw variant offset, zero for the aimed projectile or two for the linked one. | `13:DBEF`, `13:DC01`, `05:B205`, `05:B277` |
| X3 hostile projectile direct page | +$0E | 1 | Visibility flags. The scan clears bit 7, the camera helper writes $81 or zero. Linked even ticks can retain only the low bit after a previous success. | `80:DCB7`, `02:D658`, `02:D65F`, `05:B298`, `04:CB82` |
| X3 hostile projectile direct page | +$0F | 1 | Script control. The linked prerequisite tests bit 7 before the tick. | `05:B2C7`, `04:B95D`, `04:B9A4` |
| X3 hostile projectile direct page | +$11 | 1 | Parent attributes OR parent +$38, incremented twice. Bit 6 chooses the sign of both horizontal offsets. | `13:DC27`, `05:B210`, `05:B311` |
| X3 hostile projectile direct page | +$12 | 1 | Presentation jump offset. A negative value substitutes $0A. | `02:D663`, `02:D667` |
| X3 hostile projectile direct page | +$13 | 1 | Byte delay. A tick decrements before checking zero. Initial setup does not tick, while linked transitions do. | `04:B94E`, `04:B99E` |
| X3 hostile projectile direct page | +$14 | 2 | Cursor initialized from the group-relative index. Ordinary advancement uses bank $3F. | `04:B958`, `04:B980`, `04:B998` |
| X3 hostile projectile direct page | +$16 | 1 | Parent group plus one, indexing the three-byte group directory. | `13:DC19`, `04:B96E` |
| X3 hostile projectile direct page | +$17 | 1 | Pose byte loaded with bit 7 set. | `04:B9A9`, `04:B9AD` |
| X3 hostile projectile direct page | +$18 | 1 | Copied from the parent. The specific effect of this byte is unresolved. | `13:DC1E` |
| X3 hostile projectile direct page | +$1A | 2 | Signed 8.8 horizontal speed. Double the first angle-table word, then add during movement. | `05:B247`, `02:D793` |
| X3 hostile projectile direct page | +$1C | 2 | Signed 8.8 vertical speed. Double the second word, then subtract in screen coordinates. | `05:B24D`, `02:D7A9` |
| X3 hostile projectile direct page | +$20 | 2 | Descriptor word $EE31 for variant zero or $EE35 for variant two. The linked form assembles it from two byte immediates. | `05:B21D`, `05:B25D`, `05:B261` |
| X3 hostile projectile direct page | +$22 | 4 | Previous integer X and Y snapshots taken before normal dispatch. Restricted callbacks bypass these stores. | `80:DCAD`, `80:DCB1` |
| X3 hostile projectile direct page | +$26 | 1 | Contact damage byte initialized to six or eight. | `05:B234`, `05:B26B` |
| X3 hostile projectile direct page | +$27 | 1 | Current health and status byte initialized to six or eight. Incoming scan masks off bit 7 before the eligibility check. | `05:B232`, `05:B269`, `04:CB33`, `04:CB7A` |
| X3 hostile projectile direct page | +$28 | 1 | Receiver selector. Three on reservation, then two from the emitter. Linked setup overrides it with $0D. | `02:D8FC`, `13:DC13`, `05:B265` |
| X3 hostile projectile direct page | +$2C | 2 | Word cleared on release alongside the three state words. Its use here remains unconfirmed. | `02:D93B` |
| X3 hostile projectile direct page | +$2F | 1 | Additional ID $12 candidate filter in the incoming scan. | `04:CB9C` |
| X3 hostile projectile direct page | +$30 | 1 | Countdown decremented in lifecycle six when +$33 is nonnegative. A nonzero value also inhibits incoming contacts. | `05:B1F0`, `04:CB7E` |
| X3 hostile projectile direct page | +$33 | 1 | A negative status selects the shared reaction handler immediately in lifecycle six. | `05:B1EC`, `05:B1EE` |
| X3 hostile projectile direct page | +$3C | 2 | Owner direct-page address. The linked variant follows this address without checking the owner ID. | `13:DC37`, `05:B2DA`, `05:B30F` |
| Low WRAM | $1F54 | 3 | Mirrors of parent lifecycle, action and substate. Both variants check the first byte. Only linked phases two and four check the third. | `13:D7BB`, `13:D7C0`, `13:D7C5`, `05:B280`, `05:B2A0`, `05:B2E8`, `05:B306` |
| Low WRAM | $09CB | 1 | Parity source. Even skips presentation only during ordinary tracking. | `05:B2EF`, `05:B2F2`, `05:B2F4` |
| Low WRAM | $1F26 | 1 | Selects the full or restricted projectile scan. The scheduler checks for changes after each slot. | `80:DC68`, `80:DC96` |
| Dr. Doppler direct page | +$36 | 1 | Latched before attempting a moving allocation, preventing another attempt through the same gate on failure. | `13:D8A9`, `13:D8B3` |
| Dr. Doppler direct page | +$39 | 1 | Parent timer loaded to 60 after the linked request. A later substate uses a sign test on this field. | `13:D908`, `13:D9DF` |
| Dr. Doppler direct page | +$03 | 1 | Action-specific substate mirrored into $1F56. Tracking watches $0C and the extension watches $10. | `13:D88B`, `13:D8DB`, `13:D98E`, `13:D9E5`, `13:D7C3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F914` | `CF F9` | `80` | `80:F9CF` | `80:DCBD` | Program-bank word at $F8D8 + $3C. Only this directory identifies projectile $1E. |
| `80:F9D0` | `DB B1 05` | encoded | `05:B1DB` | `80:F9CF` | Three-byte target of the projectile $1E bridge. |
| `05:B1E0` | `05 B2` | `05` | `05:B205` | `05:B1DD` | Offset $00 selects variant setup in the 6-word program-bank table. |
| `05:B1E2` | `77 B2` | `05` | `05:B277` | `05:B1DD` | Offset $02 selects active variant update in the 6-word program-bank table. |
| `05:B1E4` | `2F B3` | `05` | `05:B32F` | `05:B1DD` | Offset $04 selects release in the 6-word program-bank table. |
| `05:B1E6` | `EC B1` | `05` | `05:B1EC` | `05:B1DD` | Offset $06 selects timed reaction in the 6-word program-bank table. |
| `05:B1E8` | `F8 B1` | `05` | `05:B1F8` | `05:B1DD` | Offset $08 selects phase-two restart in the 6-word program-bank table. |
| `05:B1EA` | `FE B1` | `05` | `05:B1FE` | `05:B1DD` | Offset $0A selects linked service and active update in the 6-word program-bank table. |
| `05:B1F5` | `3F DB 02` | encoded | `02:DB3F` | `05:B1F4` | Shared reaction dispatch. |
| `05:B1FF` | `F6 DD 02` | encoded | `02:DDF6` | `05:B1FE` | Long linked-service operand. |
| `05:B20A` | `0E B2` | `05` | `05:B20E` | `05:B207` | Offset $00 selects moving setup in the 2-word program-bank table. |
| `05:B20C` | `57 B2` | `05` | `05:B257` | `05:B207` | Offset $02 selects linked setup in the 2-word program-bank table. |
| `05:B23B` | `08 D3 04` | encoded | `04:D308` | `05:B23A` | Direction calculation from shot and player coordinates. |
| `05:B254` | `67 B9 04` | encoded | `04:B967` | `05:B253` | Moving script setup. |
| `05:B274` | `67 B9 04` | encoded | `04:B967` | `05:B273` | Linked script setup. |
| `05:B27C` | `80 B2` | `05` | `05:B280` | `05:B279` | Offset $00 selects moving update in the 2-word program-bank table. |
| `05:B27E` | `A0 B2` | `05` | `05:B2A0` | `05:B279` | Offset $02 selects linked update in the 2-word program-bank table. |
| `05:B28D` | `8E D7 02` | encoded | `02:D78E` | `05:B28C` | Fixed-point motion for the moving variant. |
| `05:B291` | `36 D6 02` | encoded | `02:D636` | `05:B290` | Camera-relative submission of the moving variant. |
| `05:B295` | `31 CB 04` | encoded | `04:CB31` | `05:B294` | Shared contact check. |
| `05:B29D` | `4A B9 04` | encoded | `04:B94A` | `05:B29C` | Moving variant script tick. |
| `05:B2C1` | `C7 B2` | `05` | `05:B2C7` | `05:B2AE` | Offset $00 selects script gate in the 3-word program-bank table. |
| `05:B2C3` | `D8 B2` | `05` | `05:B2D8` | `05:B2AE` | Offset $02 selects owner tracking in the 3-word program-bank table. |
| `05:B2C5` | `06 B3` | `05` | `05:B306` | `05:B2AE` | Offset $04 selects horizontal extension in the 3-word program-bank table. |
| `05:B2B2` | `36 D6 02` | encoded | `02:D636` | `05:B2B1` | Linked presentation. |
| `05:B2B6` | `74 CB 04` | encoded | `04:CB74` | `05:B2B5` | Linked incoming-contact scan. |
| `05:B2BA` | `31 CB 04` | encoded | `04:CB31` | `05:B2B9` | Linked additional contact check. |
| `05:B2BE` | `4A B9 04` | encoded | `04:B94A` | `05:B2BD` | Linked script tick after both contact calls. |
| `05:B2D2` | `67 B9 04` | encoded | `04:B967` | `05:B2D1` | Script four upon reaching linked tracking. |
| `05:B330` | `33 D9 02` | encoded | `02:D933` | `05:B32F` | Common slot release. |
| `05:B300` | `67 B9 04` | encoded | `04:B967` | `05:B2FF` | Set script six on entering the last linked phase. |
| `13:DBE7` | `DE D8 02` | encoded | `02:D8DE` | `13:DBE6` | Moving projectile allocation. |
| `13:DBF7` | `DE D8 02` | encoded | `02:D8DE` | `13:DBF6` | Linked projectile allocation. |
| `13:DBED` | `07 DC` | `13` | `13:DC07` | `13:DBEC` | Shared emitter with a moving variant write following. |
| `13:DBFD` | `07 DC` | `13` | `13:DC07` | `13:DBFC` | Shared emitter with a linked variant write following. |
| `05:B223` | `3D EE` | `06` | `06:EE3D` | `05:B222` | DBR $06 holds two signed words, -19 at offset zero and +19 at offset two. |
| `05:B244` | `8E E1` | `06` | `06:E18E` | `05:B243` | First velocity word of a four-byte pair, indexed by four times the selected angle in DBR $06. |
| `05:B24A` | `90 E1` | `06` | `06:E190` | `05:B249` | Second velocity word of the same pair in DBR $06. |
| `04:D390` | `2C B4` | `06` | `06:B42C` | `04:D38F` | DBR $06 octant table. Each eight-byte row is indexed by a bucket from zero through four. |
| `05:B21B` | `31 EE` | `06` | `06:EE31` | `05:B21A` | Moving descriptor immediate stored as a 16-bit word, resolved under DBR $06. |
| `80:FABF` | `6F FC` | `80` | `80:FC6F` | `80:DD24` | Actor $48 through $FA2F + $90, distinct from the projectile directory. |
| `80:FC70` | `8A D5 13` | encoded | `13:D58A` | `80:FC6F` | Entry identified as Dr. Doppler in the XSharp X3 boss inventory. |
| `13:D595` | `62 D7` | `13` | `13:D762` | `13:D590` | Parent lifecycle two reaches its combat update. |
| `13:D7D2` | `89 D8` | `13` | `13:D889` | `13:D76C` | Parent action two dispatches the aimed attack. |
| `13:D7D4` | `DB D8` | `13` | `13:D8DB` | `13:D76C` | Parent action four dispatches the linked attack. |
| `13:D890` | `A9 D8` | `13` | `13:D8A9` | `13:D88B` | Aimed body substate two. |
| `13:D8B6` | `E4 DB` | `13` | `13:DBE4` | `13:D8B5` | Aimed attack allocation. |
| `13:D8E2` | `FF D8` | `13` | `13:D8FF` | `13:D8DD` | Linked body substate two. |
| `13:D8EE` | `DF D9` | `13` | `13:D9DF` | `13:D8DD` | Linked body substate $0E leads to the release marker. |
| `13:D904` | `F4 DB` | `13` | `13:DBF4` | `13:D903` | Linked attack allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F9CF

Hostile projectile $1E long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9CF   8   8   JSL $05B1DB       ; Invoke $05:B1DB using the long operand.
80:F9D3   8   8   RTS               ; Return to the scheduler that called the short dispatch routine.
```

### 05:B1DB

Lifecycle dispatch. No doubling or local bounds check.

```asm
; Source    M   X   Instruction       Interpretation
05:B1DB   8   8   LDX $01           ; Use +$01 as a byte offset in program bank $05.
05:B1DD   8   8   JMP ($B1E0,X)     ; Six words occupy $B1E0 through $B1EB.
```

### 05:B1EC

Lifecycle six delegates to the reaction service on a negative status or an expired counter.

```asm
; Source    M   X   Instruction       Interpretation
05:B1EC   8   8   LDA $33
05:B1EE   8   8   BMI $05:B1F4      ; Negative +$33 bypasses the countdown.
05:B1F0   8   8   DEC $30           ; Decrement a byte, wrapping an initial zero to $FF.
05:B1F2   8   8   BNE $05:B202      ; Nonzero remaining uses the active handler without changing +$01.
05:B1F4   8   8   JML $02DB3F       ; The zero or negative-status case tail-calls the common reaction routine.
```

### 05:B1F8

Lifecycle eight resumes at phase two.

```asm
; Source    M   X   Instruction       Interpretation
05:B1F8   8   8   LDA #$02
05:B1FA   8   8   STA $02           ; Write the linked substate, leaving lifecycle untouched here.
05:B1FC   8   8   BRA $05:B202      ; Reach active dispatch directly.
```

### 05:B1FE

Lifecycle ten runs the common linked service. The other alternate paths join at $B202.

```asm
; Source    M   X   Instruction       Interpretation
05:B1FE   8   8   JSL $02DDF6       ; Call the linked service before executing the variant update.
05:B202   8   8   JMP $B277         ; Re-enter the active branch without returning to the lifecycle table.
```

### 05:B205

Setup variant dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:B205   8   8   LDX $0B           ; Use the incoming +$0B byte as an unscaled offset.
05:B207   8   8   JMP ($B20A,X)     ; Only offsets zero and two precede executable setup.
```

### 05:B20E

Moving setup offsets the origin, computes velocity and installs script two. No motion tick yet.

```asm
; Source    M   X   Instruction       Interpretation
05:B20E   8   8   LDY #$00
05:B210   8   8   LDA $11
05:B212   8   8   BIT #$40          ; Bit 6 controls a two-word horizontal offset lookup.
05:B214   8   8   BEQ $05:B218
05:B216   8   8   LDY #$02
05:B218   8   8   REP #$20
05:B21A  16   8   LDA #$EE31
05:B21D  16   8   STA $20           ; Store local descriptor word $EE31.
05:B21F  16   8   LDA $05
05:B221  16   8   CLC
05:B222  16   8   ADC $EE3D,Y       ; DBR $06 gives -19 for bit 6 clear and +19 for bit 6 set.
05:B225  16   8   STA $05           ; Add to the entire integer X word.
05:B227  16   8   SEP #$20
05:B229   8   8   LDA $08
05:B22B   8   8   SEC
05:B22C   8   8   SBC #$05          ; The subtraction is byte-wide. Borrow does not propagate to +$09.
05:B22E   8   8   STA $08
05:B230   8   8   LDA #$06
05:B232   8   8   STA $27           ; Set current counter six.
05:B234   8   8   STA $26           ; Initialize the adjacent byte to the same value.
05:B236   8   8   LDA #$02
05:B238   8   8   STA $01           ; Move lifecycle to two.
05:B23A   8   8   JSL $04D308       ; Calculate the direction from the adjusted position toward the player.
05:B23E   8   8   ASL A
05:B23F   8   8   ASL A
05:B240   8   8   TAX               ; Two byte shifts yield a four-byte stride.
05:B241   8   8   REP #$20
05:B243  16   8   LDA $E18E,X       ; Read the first component word.
05:B246  16   8   ASL A             ; Double this component before storage.
05:B247  16   8   STA $1A
05:B249  16   8   LDA $E190,X       ; The second word is two bytes later.
05:B24C  16   8   ASL A
05:B24D  16   8   STA $1C           ; Store its doubled value.
05:B24F  16   8   SEP #$20
05:B251   8   8   LDA #$02
05:B253   8   8   JML $04B967       ; Use script selector two and return directly to the bridge.
```

### 05:B257

Linked setup sets an extra activation flag, initializes the receiver and selects script three.

```asm
; Source    M   X   Instruction       Interpretation
05:B257   8   8   LDA #$40
05:B259   8   8   TSB $00           ; OR $40 into the active byte.
05:B25B   8   8   LDA #$35
05:B25D   8   8   STA $20           ; Descriptor low byte.
05:B25F   8   8   LDA #$EE
05:B261   8   8   STA $21           ; Descriptor high byte yields $EE35.
05:B263   8   8   LDA #$0D
05:B265   8   8   STA $28           ; Write $0D to the extra receiver field.
05:B267   8   8   LDA #$08
05:B269   8   8   STA $27           ; Initialize both adjacent counters to eight.
05:B26B   8   8   STA $26
05:B26D   8   8   LDA #$02
05:B26F   8   8   STA $01           ; Set lifecycle to two. The initial linked phase is inherited.
05:B271   8   8   LDA #$03
05:B273   8   8   JML $04B967       ; Install script three and return without a presentation update.
```

### 05:B277

Active update dispatch by variant.

```asm
; Source    M   X   Instruction       Interpretation
05:B277   8   8   LDX $0B           ; The variant remains a raw word-table offset.
05:B279   8   8   JMP ($B27C,X)     ; Each variant checks shared lifecycle before any other action.
```

### 05:B280

Moving owner-lifecycle check and common delayed release.

```asm
; Source    M   X   Instruction       Interpretation
05:B280   8   8   LDA $1F54
05:B283   8   8   CMP #$04
05:B285   8   8   BNE $05:B28C      ; Continue only if the shared lifecycle differs from four.
05:B287   8   8   LDA #$04          ; Zero visibility also jumps here after motion.
05:B289   8   8   STA $01           ; Schedule removal on a later dispatch.
05:B28B   8   8   RTL               ; No further movement or script advance on this exit.
```

### 05:B28C

Moving callback order is motion, presentation, contact, then clock if still visible.

```asm
; Source    M   X   Instruction       Interpretation
05:B28C   8   8   JSL $02D78E       ; Advance position with the velocity words.
05:B290   8   8   JSL $02D636       ; Refresh the camera test and presentation byte.
05:B294   8   8   JSL $04CB31       ; Run the shared contact path before reading visibility.
05:B298   8   8   LDA $0E
05:B29A   8   8   BEQ $05:B287      ; Zero visibility selects lifecycle four.
05:B29C   8   8   JML $04B94A       ; Advance the current script only on the nonzero path.
```

### 05:B2A0

Linked owner-lifecycle check and delayed release.

```asm
; Source    M   X   Instruction       Interpretation
05:B2A0   8   8   LDA $1F54
05:B2A3   8   8   CMP #$04
05:B2A5   8   8   BNE $05:B2AC      ; Only exact equality with four skips the phase table.
05:B2A7   8   8   LDA #$04          ; Phase four can also request release here.
05:B2A9   8   8   STA $01           ; Write lifecycle four and return.
05:B2AB   8   8   RTL
```

### 05:B2AC

Linked phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:B2AC   8   8   LDX $02           ; Load the raw offset from +$02.
05:B2AE   8   8   JMP ($B2C1,X)     ; The three valid entries are at offsets zero, two and four.
```

### 05:B2B1

Linked common tail. A phase-two parity branch can skip its first call.

```asm
; Source    M   X   Instruction       Interpretation
05:B2B1   8   8   JSL $02D636       ; Refresh presentation unless the branch joins at $B2B5.
05:B2B5   8   8   JSL $04CB74       ; Run the receiver scan even when the presentation call is skipped.
05:B2B9   8   8   JSL $04CB31       ; Run the other contact check next.
05:B2BD   8   8   JML $04B94A       ; No explicit visibility-based retirement here.
```

### 05:B2C7

Linked phase zero tests the existing control sign before the common tail ticks.

```asm
; Source    M   X   Instruction       Interpretation
05:B2C7   8   8   LDA $0F
05:B2C9   8   8   BPL $05:B2D5      ; Nonnegative control leaves the phase unchanged.
05:B2CB   8   8   LDA #$02
05:B2CD   8   8   STA $02           ; Negative control selects tracking on the next dispatch.
05:B2CF   8   8   LDA #$04
05:B2D1   8   8   JSL $04B967       ; Install script four before this same update reaches the common tick.
05:B2D5   8   8   JMP $B2B1         ; Neither branch copies owner position here.
```

### 05:B2D8

Linked phase two copies both owner integer words before testing the shared substate.

```asm
; Source    M   X   Instruction       Interpretation
05:B2D8   8   8   REP #$30
05:B2DA  16  16   LDX $3C           ; Read the 16-bit reference in +$3C.
05:B2DC  16  16   LDA $0005,X
05:B2DF  16  16   STA $05           ; Copy only integer X, leaving +$04 alone.
05:B2E1  16  16   LDA $0008,X
05:B2E4  16  16   STA $08           ; Copy only integer Y.
05:B2E6  16  16   SEP #$30
05:B2E8   8   8   LDA $1F56
05:B2EB   8   8   CMP #$0C
05:B2ED   8   8   BEQ $05:B2F9      ; Substate $0C requests the final phase regardless of parity.
05:B2EF   8   8   LDA $09CB
05:B2F2   8   8   AND #$01          ; Otherwise inspect only bit zero of $09CB.
05:B2F4   8   8   BEQ $05:B2B5      ; Even values skip the presentation refresh but keep both contact calls and the tick.
05:B2F6   8   8   JMP $B2B1         ; Odd values refresh presentation first.
```

### 05:B306

Linked phase four checks the shared substate before modifying the horizontal position.

```asm
; Source    M   X   Instruction       Interpretation
05:B306   8   8   LDA $1F56
05:B309   8   8   CMP #$10
05:B30B   8   8   BEQ $05:B32C      ; Substate $10 exits through the delayed-release store.
05:B30D   8   8   REP #$10          ; Only the index registers widen.
05:B30F   8  16   LDX $3C           ; Load the owner pointer again.
05:B311   8  16   LDA $11
05:B313   8  16   BIT #$40
05:B315   8  16   BEQ $05:B31F      ; Bit 6 clear selects subtraction.
05:B317   8  16   LDA $0005,X       ; Read only the low byte of owner integer X.
05:B31A   8  16   CLC
05:B31B   8  16   ADC #$12          ; Add 18 modulo 256.
05:B31D   8  16   BRA $05:B325      ; Join the low-byte write.
```

### 05:B32F

Lifecycle four exits via the common release routine.

```asm
; Source    M   X   Instruction       Interpretation
05:B32F   8   8   JML $02D933       ; The active handlers schedule this tail for a later pass.
```

### 80:DC59

Normal pass over eight $40-byte entries. Rechecks the mode byte after each slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; First direct page $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30          ; Dispatch with M and X narrow.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Inactive slots skip the handler.
80:DC65   8   8   JSR $DCA9         ; Call the coordinate-snapshot entry.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A changed mode can switch into the restricted loop mid-pass.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance by $40.
80:DC73  16   8   CMP #$1518        ; Exclusive end $1518.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC8E

A positive active byte under restriction can repeat presentation alone.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Skip if the previous presentation sign was clear.
80:DC92   8   8   JSL $02D636       ; No actor invocation on this path.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; A cleared restriction transfers to the ordinary stride.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518        ; Same eight-slot bound.
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Normal dispatch snapshots both integer coordinates. Restricted negative records enter at $DCB3.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save X before the update.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save Y before the update.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear the prior visibility sign.
80:DCB9   8   8   LDA $0A           ; Read the projectile directory selector.
80:DCBB   8   8   ASL A             ; Convert ID $1E to byte offset $3C.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Jump through a program-bank word, retaining the scheduler return address.
```

### 05:B2F9

Owner substate $0C switches the linked phase from two to four.

```asm
; Source    M   X   Instruction       Interpretation
05:B2F9   8   8   LDA #$04
05:B2FB   8   8   STA $02           ; Write phase four without executing its offset logic yet.
05:B2FD   8   8   LDA #$06
05:B2FF   8   8   JSL $04B967       ; Set script six before the shared tick.
05:B303   8   8   JMP $B2B1         ; Refresh presentation even on even parity at the transition.
```

### 05:B31F

Negative horizontal offset for the bit-clear side.

```asm
; Source    M   X   Instruction       Interpretation
05:B31F   8  16   LDA $0005,X       ; Read only owner X low.
05:B322   8  16   SEC
05:B323   8  16   SBC #$12          ; Subtract 18 modulo 256.
```

### 05:B325

Common write from either alignment branch.

```asm
; Source    M   X   Instruction       Interpretation
05:B325   8  16   STA $05           ; Only +$05 is replaced. The high X byte and both integer Y bytes retain their last values.
05:B327   8  16   SEP #$10          ; Restore narrow indexes.
05:B329   8   8   JMP $B2B1         ; Run the full linked tail.
```

### 05:B32C

Linked phase four terminates at shared substate $10.

```asm
; Source    M   X   Instruction       Interpretation
05:B32C   8   8   JMP $B2A7         ; Skip position, presentation, contacts and tick this pass.
```

### 02:D933

Shared release wipes four specific words.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear active and lifecycle.
02:D937  16   8   STZ $02           ; Clear both phase bytes.
02:D939  16   8   STZ $0E           ; Clear visibility and control.
02:D93B  16   8   STZ $2C           ; Clear +$2C and +$2D. This helper does not wipe the remaining $40-byte record.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D636

Camera checks for both forms use biased 16-bit coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Accept relative X in [-32,288).
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Accept relative Y in [-32,256).
02:D654  16   8   BCC $02:D65B
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Reject by clearing only visibility here.
02:D65A   8   8   RTL
```

### 02:D65B

On acceptance set the visibility sign and dispatch presentation.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Publish $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; Use the record-specific offset.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A          ; A negative offset maps to $0A.
02:D669   8   8   JMP ($D66C,X)     ; The downstream presentation targets are outside this note.
```

### 02:D78E

Add horizontal speed and subtract vertical speed in 16.8 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add the signed 8.8 word to the low two X bytes.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B           ; Sign-extend the horizontal word while retaining carry.
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Propagate to the upper X byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the vertical word from the low two Y bytes.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D           ; Use vertical sign to select the extension byte.
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Propagate borrow through the upper Y byte.
02:D7C0   8   8   PLP               ; Restore status.
```

### 02:D7C1

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The moving callback uses M8/X8.
```

### 04:D308

Direction helper copies emitter and player coordinates before switching direct page.

```asm
; Source    M   X   Instruction       Interpretation
04:D308   8   8   PHP
04:D309   8   8   REP #$20
04:D30B  16   8   LDA $05
04:D30D  16   8   STA $0000         ; Copy adjusted X.
04:D310  16   8   LDA $08
04:D312  16   8   STA $0002         ; Copy adjusted Y.
04:D315  16   8   LDA $09DD         ; Read player X.
04:D318  16   8   STA $0004
04:D31B  16   8   LDA $09E0         ; Read player Y.
04:D31E  16   8   STA $0006
04:D321  16   8   BRA $04:D326      ; Skip the alternate entry.
```

### 04:D326

Build an octant index plus a slope bucket, then look up an angle byte.

```asm
; Source    M   X   Instruction       Interpretation
04:D326  16   8   SEP #$10
04:D328  16   8   PHD
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Use base zero for scratch.
04:D32D  16   8   LDX #$00
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Player X minus projectile X.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; A negative X difference adds $20 to the lookup offset.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Projectile Y minus player Y.
04:D349  16   8   STA $0A
04:D34B  16   8   BPL $04:D359
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; A negative Y difference contributes $10.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D      ; Sort absolute differences by magnitude.
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A
04:D364  16   8   PLA
04:D365  16   8   STA $08
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; Swapping contributes eight.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08           ; Scale the minor component by eight.
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A
04:D377  16   8   STA $0C           ; Double the major component to obtain the threshold increment.
04:D379  16   8   LDY #$04          ; At most four increments through odd multiples of the major component.
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C      ; Stop when the threshold reaches the scaled minor component.
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C
04:D386  16   8   STA $0A
04:D388  16   8   INX
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B
04:D38C  16   8   PLD               ; Restore the projectile direct page.
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Return the angle from a data-bank byte table.
04:D392   8   8   PLP               ; Restore the caller widths.
```

### 04:D393

Direction helper return.

```asm
; Source    M   X   Instruction       Interpretation
04:D393   8   8   RTL               ; The caller converts the angle byte into a four-byte offset.
```

### 04:B94A

Script timer advance, separate from initial setup.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Predecrement the delay.
04:B950   8   8   BNE $04:B9AF      ; Nonzero retains the cursor and control.
04:B952   8   8   LDA #$3F          ; Use bank $3F on advancing ticks.
04:B954   8   8   PHA
04:B955   8   8   PLB
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Each script entry occupies three bytes.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; Skip the indirect displacement for a nonnegative prior control.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)
04:B965  16   8   BRA $04:B998      ; Reload from the resulting cursor.
```

### 04:B967

Script initialization and common reload from a group-relative index.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF        ; Read the group as a single byte.
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Triple the group to locate a banked pointer.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Read its low word.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Read the bank.
04:B988   8  16   PHA
04:B989   8  16   PLB
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A             ; Scale the masked script selector by two.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Read the relative word.
04:B996  16  16   ADC $14
04:B998  16  16   STA $14           ; Save the resulting cursor.
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Install the new timer.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Install control, tested by the linked phase on its next update.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set the pose flag.
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP               ; Restore caller status.
```

### 04:B9B1

Script helper return.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; The projectile setup returns to its bridge. Linked transitions return to the local common tail.
```

### 80:DC7B

Restricted pass uses the sign of the active byte.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip vacant slots.
80:DC87   8   8   BPL $80:DC8E      ; Positive active bytes take only the visibility test. Setting $40 in linked setup still leaves a positive ordinary allocation.
80:DC89   8   8   JSR $DCB3         ; Negative active records get a full callback but skip the coordinate snapshot.
80:DC8C   8   8   BRA $80:DC96
```

### 13:DC07

Shared parent-side writer after a successful reservation. The caller supplies +$0B afterward.

```asm
; Source    M   X   Instruction       Interpretation
13:DC07   8  16   REP #$10
13:DC09   8  16   INC $0000,X       ; Claim the slot by incrementing the zero active byte.
13:DC0C   8  16   LDA #$1E
13:DC0E   8  16   STA $000A,X       ; Store the local projectile directory ID $1E.
13:DC11   8  16   LDA #$02
13:DC13   8  16   STA $0028,X       ; Replace the allocator default with $02.
13:DC16   8  16   LDA $16
13:DC18   8  16   INC A
13:DC19   8  16   STA $0016,X       ; Set the script group to parent group plus one.
13:DC1C   8  16   LDA $18
13:DC1E   8  16   STA $0018,X       ; Preserve the parent auxiliary byte.
13:DC21   8  16   LDA $11
13:DC23   8  16   ORA $38
13:DC25   8  16   INC A
13:DC26   8  16   INC A
13:DC27   8  16   STA $0011,X       ; Use the low byte of (parent attributes OR parent +$38) plus two.
13:DC2A   8  16   REP #$20
13:DC2C  16  16   LDA $05
13:DC2E  16  16   STA $0005,X       ; Copy the parent integer X.
13:DC31  16  16   LDA $08
13:DC33  16  16   STA $0008,X       ; Copy the parent integer Y.
13:DC36  16  16   TDC
13:DC37  16  16   STA $003C,X       ; Publish the parent direct-page address at child +$3C.
13:DC3A  16  16   SEP #$20          ; Return M8/X16 to the variant writer.
13:DC3C   8  16   RTS
```

### 02:D8DE

First-fit projectile pool reservation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Start at slot zero.
02:D8E3  16  16   LDA $0000,X       ; Test the full active and lifecycle word.
02:D8E6  16  16   BEQ $02:D8F8      ; A zero word selects this slot.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by $40.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Stop at $1518, after eight attempts.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Failure returns Z clear with accumulator one.
02:D8F7   8  16   RTL
```

### 04:CB31

Contact eligibility starts with the current counter.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; Zero exits before any geometry test.
04:CB37   8  16   JMP $CBBF
```

### 04:CB3A

Visibility and global flags gate player contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Skip invisible records.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; Skip on the global inhibit flag.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8        ; Use the player base $09D8 when both selectors are clear.
04:CB50   8  16   JSL $04CC5C       ; Call the shared overlap service.
04:CB54   8  16   BCC $04:CB6F
04:CB56   8  16   JMP $CD6A         ; Pass accepted contact to its handler.
```

### 04:CB59

Alternate player-contact target.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require an active record.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F
04:CB63   8  16   LDX #$0CC8        ; Use $0CC8.
04:CB66   8  16   JSL $04CC5C
04:CB6A   8  16   BCC $04:CB6F
04:CB6C   8  16   JMP $CE8F         ; Transfer on overlap.
```

### 04:CB6F

No-contact return.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore narrow indexes.
04:CB71   8   8   LDA #$00
04:CB73   8   8   RTL
```

### 04:CB74

Linked variant scans the upstream projectile pool when eligible.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Clear the high bit of the current counter.
04:CB7C   8  16   BEQ $04:CBBF      ; Skip a zero count.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; Skip during the reaction countdown.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; Skip if the visibility byte is zero.
04:CB86   8  16   LDX #$10D8        ; Begin at $10D8.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip candidates with a nonzero timer.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; ID $12 additionally tests receiver +$2F.
04:CBA0   8  16   BRA $04:CBAA
```

### 04:CBA2

Candidate exclusions and contact call.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; ID $0C exits the entire scan.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; ID $15 also terminates the scan.
04:CBAA   8  16   JSL $04CC5C       ; Check overlap.
04:CBAE   8  16   BCC $04:CBB3
04:CBB0   8  16   JMP $CEDC         ; An accepted collision transfers to its response handler.
```

### 04:CBB3

Step through the candidate pool before returning zero.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Each candidate is $40 bytes.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318        ; The end is the first hostile projectile slot at $1318.
04:CBBD  16  16   BCC $04:CB89
04:CBBF  16  16   SEP #$30          ; Normalize the widths.
04:CBC1   8   8   LDA #$00
04:CBC3   8   8   RTL
```

### 13:DBE4

Moving shot request.

```asm
; Source    M   X   Instruction       Interpretation
13:DBE4   8   8   REP #$10
13:DBE6   8  16   JSL $02D8DE       ; Reserve one hostile projectile.
13:DBEA   8  16   BNE $13:DC04      ; Skip the writer on failure.
13:DBEC   8  16   JSR $DC07         ; Initialize common fields.
13:DBEF   8  16   STZ $000B,X       ; Publish variant zero.
13:DBF2   8  16   BRA $13:DC04
```

### 13:DBF4

Linked shot request.

```asm
; Source    M   X   Instruction       Interpretation
13:DBF4   8   8   REP #$10
13:DBF6   8  16   JSL $02D8DE       ; Use the same pool and failure exit.
13:DBFA   8  16   BNE $13:DC04      ; A full pool skips every new child write.
13:DBFC   8  16   JSR $DC07         ; Initialize common fields.
13:DBFF   8  16   LDA #$02
13:DC01   8  16   STA $000B,X       ; Publish variant two.
```

### 13:DC04

Return to the parent after either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
13:DC04   8  16   SEP #$30          ; Restore byte widths.
13:DC06   8   8   RTS
```

### 02:D8F8

Allocator success returns M8/X16 and Z set.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed receiver field three before the owner overrides it.
02:D8FF   8  16   SEP #$22          ; Report success with the selected slot address in X.
02:D901   8  16   RTL
```

### 13:D7B9

Dr. Doppler publishes the post-action state before his script ticks.

```asm
; Source    M   X   Instruction       Interpretation
13:D7B9   8   8   LDA $01
13:D7BB   8   8   STA $1F54         ; Mirror lifecycle for both variants.
13:D7BE   8   8   LDA $02
13:D7C0   8   8   STA $1F55         ; Mirror action.
13:D7C3   8   8   LDA $03
13:D7C5   8   8   STA $1F56         ; Mirror the substate observed by the linked variant.
13:D7C8   8   8   JSL $04B94A       ; Advance the parent script after publication.
13:D7CC   8   8   JML $04BCA2
```

### 80:8038

Data-bank setup supporting the absolute data reads.

```asm
; Source    M   X   Instruction       Interpretation
80:8038   8   8   LDA #$06
80:803A   8   8   PHA
80:803B   8   8   PLB               ; Install DBR $06. Indexed program-bank jumps still use their own code bank.
```

### 80:D9B1

Scheduler mode selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; Zero selects ordinary processing.
80:D9B6   8   8   JSR $DC7B         ; Nonzero selects the restricted scan.
80:D9B9   8   8   BRA $80:D9BE
```

### 80:D9BB

Ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Snapshot coordinates before full processing.
```

### 80:DD20

Separate actor directory used to identify the emitter.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Actor $48 uses byte offset $90.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The actor word lies in program bank $80.
```

### 80:FC6F

Actor bridge for Dr. Doppler.

```asm
; Source    M   X   Instruction       Interpretation
80:FC6F   8   8   JSL $13D58A       ; The zero-parameter body reaches both projectile emitters.
80:FC73   8   8   RTS
```

### 13:D58A

Doppler actor lifecycle selection.

```asm
; Source    M   X   Instruction       Interpretation
13:D58A   8   8   LDA $0B
13:D58C   8   8   BNE $13:D59F      ; A nonzero parameter takes a separate route.
13:D58E   8   8   LDX $01
13:D590   8   8   JMP ($D593,X)     ; The active body uses offset two.
```

### 13:D762

Parent action selection precedes contact and publication.

```asm
; Source    M   X   Instruction       Interpretation
13:D762   8   8   JSL $04D8D5
13:D766   8   8   JSL $02DF64
13:D76A   8   8   LDX $02
13:D76C   8   8   JSR ($D7D0,X)     ; Actions two and four lead to the two verified emitters.
13:D76F   8   8   JSL $02D636
13:D773   8   8   JSL $04CB74
13:D777   8   8   BMI $13:D799      ; A negative response goes to the retirement path.
13:D779   8   8   BNE $13:D785
13:D77B   8   8   LDA $27
13:D77D   8   8   BEQ $13:D799      ; Zero health also leads to retirement.
13:D77F   8   8   JSL $04CB31
13:D783   8   8   BRA $13:D7B9      ; Rejoin state publication.
```

### 13:D799

Owner retirement selects the lifecycle watched by both projectiles.

```asm
; Source    M   X   Instruction       Interpretation
13:D799   8   8   LDA #$04
13:D79B   8   8   STA $01           ; Set four.
13:D79D   8   8   STZ $02
13:D79F   8   8   STZ $03           ; Clear the mirrored substate before publication.
13:D7A1   8   8   STZ $3A
13:D7A3   8   8   STZ $1A
13:D7A5   8   8   STZ $1B
13:D7A7   8   8   STZ $1C
13:D7A9   8   8   STZ $1D
13:D7AB   8   8   LDA #$40
13:D7AD   8   8   STA $1E
13:D7AF   8   8   JSL $04D1CA
13:D7B3   8   8   LDA #$1B
13:D7B5   8   8   JSL $04B967
```

### 13:D889

Aimed attack substate table.

```asm
; Source    M   X   Instruction       Interpretation
13:D889   8   8   LDX $03
13:D88B   8   8   JMP ($D88E,X)     ; Substate two can publish variant zero.
```

### 13:D8A9

The aimed allocation opportunity is spent before the pool check.

```asm
; Source    M   X   Instruction       Interpretation
13:D8A9   8   8   LDA $36
13:D8AB   8   8   BNE $13:D8B8      ; A nonzero latch blocks a duplicate shot.
13:D8AD   8   8   LDA $0F
13:D8AF   8   8   BIT #$40
13:D8B1   8   8   BEQ $13:D8C6      ; Require control bit 6.
13:D8B3   8   8   INC $36           ; Increment the latch before requesting the slot.
13:D8B5   8   8   JMP $DBE4         ; A full pool therefore also consumes this opportunity.
```

### 13:D8DB

Linked attack substate table.

```asm
; Source    M   X   Instruction       Interpretation
13:D8DB   8   8   LDX $03
13:D8DD   8   8   JMP ($D8E0,X)     ; Substate two attempts the linked allocation.
```

### 13:D8FF

Parent linked attack advances regardless of reservation success.

```asm
; Source    M   X   Instruction       Interpretation
13:D8FF   8   8   LDA $0F
13:D901   8   8   BPL $13:D914      ; Wait for negative control.
13:D903   8   8   JSR $DBF4         ; Attempt variant two.
13:D906   8   8   LDA #$3C
13:D908   8   8   STA $39           ; Write 60 even on a miss.
13:D90A   8   8   LDA #$04
13:D90C   8   8   STA $03           ; Advance the parent to four without testing allocation success.
13:D90E   8   8   LDA #$12
13:D910   8   8   JSL $04B967
13:D914   8   8   RTS
```

### 13:D98C

Owner transition watched by child tracking.

```asm
; Source    M   X   Instruction       Interpretation
13:D98C   8   8   LDA #$0C
13:D98E   8   8   STA $03           ; Select substate $0C. Publication occurs after parent contact handling.
13:D990   8   8   LDA #$18
13:D992   8   8   JSL $04B967
13:D996   8   8   RTS
```

### 13:D9DF

Owner sign-based expiry in substate $0E.

```asm
; Source    M   X   Instruction       Interpretation
13:D9DF   8   8   DEC $39
13:D9E1   8   8   BPL $13:D9F9      ; Zero still waits. Decrementing zero to $FF reaches the transition.
13:D9E3   8   8   LDA #$10
13:D9E5   8   8   STA $03           ; Select $10, the linked release marker.
13:D9E7   8   8   REP #$20
13:D9E9  16   8   STZ $1A
13:D9EB  16   8   STZ $1C
13:D9ED  16   8   SEP #$20
13:D9EF   8   8   LDA #$40
13:D9F1   8   8   STA $1E
13:D9F3   8   8   LDA #$06
13:D9F5   8   8   JSL $04B967
13:D9F9   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-gravity-beetle.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `XSharp.Bosses.X3/X3BossProjectiles.cs`
- `docs/bosses/X3.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `XSharp.Enemies.X3/Enemies/Functional/MetaCapsuleShot.cs`
- `MegaEDXCore/Research/mmx3-neon-tiger.json`
- `XSharp.Bosses.X3/Module.cs`

## Open questions

- DBR $06 follows the boot setup and agrees with the tables. The full preservation path and dispatch order were not observed live. No direct owner-generation check appears at the $3C dereferences.
- The nonzero Doppler actor parameter, full encounter routing, details of shared reaction and linked services and downstream contact outcomes remain outside the traced path. The 6/8 damage and health labels follow the shared layout.
- The XSharp boss module check found no specific Doppler projectile registration. The related MetaCapsuleShot code supports the direction interpretation only. Check full-pool losses, page-boundary wrap in linked X and initial Y, and even tracking versus $0C transition timing before claiming behavioral parity.
