# X1 — Gun Volt missiles, sparks and smoke requests

X1 USA 1.0 resolves hostile projectile $0E through $80:F7AF and $80:F83A. Its producer is type 3 actor $29, Gun Volt, with 14 placements across stages 0, 5, 6 and 9. The two attacks share a projectile ID but take different setup and update paths. Missiles accelerate left before integration and request smoke on every fourth eligible counter increment. Sparks start four pixels left and four down per update and stop vertical motion at terrain bit 2. On the ordinary pass, actor launches follow the projectile scan, while missile smoke can reach the later effect pass. X1GunVoltControl reproduces the reverse port order with the default two shots. GunVoltMissile.cs passes the missile origin directly to the smoke constructor. The ROM writes the integer position plus (8,1). GunVoltSpark.cs takes base gravity before landing, whereas this native path uses the unaccelerated integrator.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Gun Volt projectile at D | +$00 | 1 | Activity byte tested by the scanner. The allocator tests the first word. Normal activation increments a free header byte to one. | `80:D4AB`, `80:D4C8`, `82:835D`, `82:DB2A`, `82:DB52`, `82:83A5` |
| Gun Volt projectile at D | +$01 | 1 | Main state as an even byte offset. Zero initializes, 2 moves a missile and 4 moves a spark. | `82:9028`, `82:827F`, `82:9049` |
| Gun Volt projectile at D | +$02 | 1 | Spark landing latch. Nonzero bypasses further terrain checks. Release clears it. | `82:90B9`, `82:90CB`, `82:83A7` |
| Gun Volt projectile at D | +$04 | 3 | Fraction followed by integer X. The producer writes the word at +$05. Motion adds signed X velocity with carry into +$06. | `82:DB3D`, `82:DB67`, `82:820D`, `82:8211`, `82:821E` |
| Gun Volt projectile at D | +$07 | 3 | Fraction followed by integer Y. Motion subtracts stored Y velocity and propagates borrow to +$09. | `82:DB46`, `82:DB70`, `82:8223`, `82:8227`, `82:823A` |
| Gun Volt projectile at D | +$0A | 1 | Projectile selector $0E temporarily replaced with $29 for the common defaults lookup. | `80:D4F9`, `82:9035`, `82:8285`, `82:903D`, `82:DB2F`, `82:DB57` |
| Gun Volt projectile at D | +$0B | 1 | Subtype. The verified producer writes zero for missiles or one for sparks. Any nonzero value takes spark setup. | `82:9043`, `82:DB32`, `82:DB5C` |
| Gun Volt projectile at D | +$0E | 1 | Display status. The full scan clears bit 7 and submission writes $81 before checking capacity. | `80:D4F7`, `82:80D6`, `82:80DD`, `82:83A9` |
| Gun Volt projectile at D | +$11 | 1 | Default flags from $7F8300 plus index $30. | `82:8299`, `82:829D` |
| Gun Volt projectile at D | +$12 | 1 | Display queue byte offset 2. | `82:9041`, `82:80E1` |
| Gun Volt projectile at D | +$16 | 1 | Sequence family $32 from the temporary actor lookup. | `82:828A`, `82:828D` |
| Gun Volt projectile at D | +$18 | 1 | Byte read from $7F8200 plus index $30 during setup. | `82:8293`, `82:8297` |
| Gun Volt projectile at D | +$1A | 2 | Signed 8.8 horizontal velocity. Missile starts at -512 subpixels and changes by -12 per eligible call. Spark starts at -1024. | `82:905B`, `82:9073`, `82:8191`, `82:820F` |
| Gun Volt projectile at D | +$1C | 2 | Signed 8.8 vertical velocity subtracted from Y. Starts at zero for the missile and -1024 for the spark. Both bytes clear on first landing. | `82:82A5`, `82:9056`, `82:8225`, `82:90C7`, `82:90C9` |
| Gun Volt projectile at D | +$1E | 1 | Vertical acceleration magnitude cleared by setup. | `82:82A7`, `82:8178` |
| Gun Volt projectile at D | +$1F | 1 | Unsigned horizontal acceleration magnitude set to 12 for missiles. | `82:906C`, `82:8186` |
| Gun Volt projectile at D | +$20 | 2 | Descriptor offset $C15F for missiles or $C163 for sparks, interpreted in bank $86. | `82:9060`, `82:9078`, `82:90BD` |
| Gun Volt projectile at D | +$22 | 4 | Previous X and Y integer words saved on the ordinary path. | `80:D4ED`, `80:D4F1` |
| Gun Volt projectile at D | +$26 | 1 | Contact damage 2 on both paths. | `82:9082` |
| Gun Volt projectile at D | +$27 | 1 | Health initialized to one. | `82:907E` |
| Gun Volt projectile at D | +$28 | 1 | Default class 3 overwritten with zero. | `82:8283`, `82:9084` |
| Gun Volt projectile at D | +$2B | 1 | Terrain result. Bit 2 stops the spark vertically. | `82:90C1`, `82:90C3` |
| Gun Volt projectile at D | +$30 | 1 | Reaction counter cleared by the common initializer. | `82:829F` |
| Gun Volt projectile at D | +$37 | 1 | Smoke phase incremented on surviving in-range missile calls. A multiple of four requests allocation even after wrap. | `82:90DB`, `82:90DD`, `82:90DF` |
| Gun Volt actor at D | +$01 | 1 | Actor state offset. 0 initializes, 2 waits, 4 tries missiles, 6 tries paired sparks. | `82:D9EC`, `82:DA8C`, `82:DACB`, `82:DB0C` |
| Gun Volt actor at D | +$0F | 1 | Low seven bits request launch on a fresh marker. Bit 7 separately advances or ends the attack. | `84:8F44`, `82:DAB2`, `82:DAC1`, `82:DAE4`, `82:DB06` |
| Gun Volt actor at D | +$17 | 1 | Bit 7 signals a fresh sequence step, consumed once by the attack code. | `84:8F4D`, `82:DAAA`, `82:DAB0`, `82:DADC`, `82:DAE2` |
| Gun Volt actor at D | +$34 | 1 | Idle counter initialized or reloaded to 60 and decremented before testing. | `82:DA4D`, `82:DA71`, `82:DAA3`, `82:DAD5`, `82:DB16` |
| Gun Volt actor at D | +$35 | 1 | Missile index initially one. The two launches read the selected pair in reverse order. | `82:DA90`, `82:DAC5`, `82:DB1D` |
| Gun Volt actor at D | +$36 | 1 | Pattern index masked to 0 through 7. | `82:DA96`, `82:DA98`, `82:DB19` |
| Gun Volt actor at D | +$37 | 1 | Decision history. Sign selects attack versus wait. Low bits count consecutive equal decisions. | `82:DA31`, `82:DA75`, `82:DA7D`, `84:AC5F` |
| Low WRAM | $0000 | 2 | Scratch X offset for spark creation, first $FFEF and then zero. Reused independently by other services. | `82:DAF2`, `82:DAF7`, `82:DAFD`, `82:DB00`, `82:DB61` |
| Low WRAM | $00E9 | 1 | Count of queued addresses in the 32-entry list beginning at $09A0. | `82:8120`, `82:812C`, `82:8131` |
| Effect slot at D | +$0A | 1 | Smoke uses effect selector $10 in the independent 32-byte record pool. | `82:90EE`, `80:D36B` |
| Effect slot at D | +$0B | 1 | Effect subtype 2 selects byte offset eight in the four-byte parameter table. | `82:90F3`, `82:EDA4`, `82:EDA9` |
| Effect slot at D | +$05 | 2 | Smoke integer X equals missile X plus eight. | `82:90FB`, `82:90FE` |
| Effect slot at D | +$08 | 2 | Smoke integer Y equals missile Y plus one. | `82:9103`, `82:9104` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Nonzero selects the alternate loop. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Zero runs the ordinary eight-slot scan. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Nonzero selects the alternate actor loop. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary actors execute after projectiles, delaying new shots until a later pass. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Nonzero selects the alternate effect pass. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | The ordinary pass can process smoke allocated earlier in this update. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Run active records with a position snapshot. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Negative records skip snapshot creation and enter the dispatch tail. |
| `80:D4D8` | `B4 80 82` | encoded | `82:80B4` | `80:D4D7` | Refresh display status only. |
| `80:F7AF` | `3A F8` | `80` | `80:F83A` | `80:D4FD` | Hostile projectile directory word $F793 + 2 * $0E. This pool has no direct stage placement family. |
| `80:F83B` | `28 90 82` | encoded | `82:9028` | `80:F83A` | Long call with byte registers and D at the current projectile. The local RTS returns to the scan. |
| `82:902D` | `33 90` | `82` | `82:9033` | `82:902A` | Initialize using the producer subtype. |
| `82:902F` | `8A 90` | `82` | `82:908A` | `82:902A` | Accelerating missile. |
| `82:9031` | `AD 90` | `82` | `82:90AD` | `82:902A` | Moving or grounded spark. |
| `82:9038` | `7D 82 82` | encoded | `82:827D` | `82:9037` | Load actor defaults and set main state 2. |
| `82:904E` | `07 8F 84` | encoded | `84:8F07` | `82:904D` | Select spark sequence 6. |
| `82:9067` | `07 8F 84` | encoded | `84:8F07` | `82:9066` | Select missile sequence 5. |
| `82:9087` | `B4 80 82` | encoded | `82:80B4` | `82:9086` | Submit for display without integrating motion on this call. |
| `82:905E` | `63 C1` | `86` | `86:C163` | `82:905D` | Spark descriptor offset in assumed bank $86. Center (0,0) with extents 4,4. |
| `82:9076` | `5F C1` | `86` | `86:C15F` | `82:9075` | Missile descriptor offset in assumed bank $86. Center (0,0) with extents 7,4. |
| `82:908B` | `74 81 82` | encoded | `82:8174` | `82:908A` | Update velocity before integrating position. |
| `82:908F` | `43 9B 84` | encoded | `84:9B43` | `82:908E` | Scan player weapon slots. The next call replaces the result flags. |
| `82:9093` | `03 9B 84` | encoded | `84:9B03` | `82:9092` | Check body contact. Its zero result takes the distance path. |
| `82:9099` | `AB A4 84` | encoded | `84:A4AB` | `82:9098` | Request the impact effect on a nonzero contact result. |
| `82:909D` | `A3 83 82` | encoded | `82:83A3` | `82:909C` | Release on contact or excessive distance. |
| `82:90A1` | `6E 80 82` | encoded | `82:806E` | `82:90A0` | Check the wide camera rectangle. |
| `82:90A7` | `DB 90` | `82` | `82:90DB` | `82:90A6` | Advance the smoke counter only for a surviving in-range missile. |
| `82:90AA` | `B4 80 82` | encoded | `82:80B4` | `82:90A9` | Apply the narrower display test last. |
| `82:90AE` | `EA 8E 84` | encoded | `84:8EEA` | `82:90AD` | Advance the sequence before movement. |
| `82:90B2` | `0A 82 82` | encoded | `82:820A` | `82:90B1` | Integrate both axes without applying acceleration. |
| `82:90B6` | `03 9B 84` | encoded | `84:9B03` | `82:90B5` | Check body contact without branching on its return value. |
| `82:90BE` | `BE 91 84` | encoded | `84:91BE` | `82:90BD` | Refresh terrain flags. |
| `82:90CE` | `6E 80 82` | encoded | `82:806E` | `82:90CD` | Check wide camera bounds. |
| `82:90D4` | `B4 80 82` | encoded | `82:80B4` | `82:90D3` | Run the display check. |
| `82:90D8` | `A3 83 82` | encoded | `82:83A3` | `82:90D7` | Release without the missile impact request. |
| `82:90E4` | `D3 82 82` | encoded | `82:82D3` | `82:90E3` | Search the separate effect pool. |
| `82:828B` | `E4 A5` | `86` | `86:A5E4` | `82:828A` | First byte of each two-byte defaults entry in assumed DBR $86. |
| `82:8290` | `E5 A5` | `86` | `86:A5E5` | `82:828F` | Second byte of each defaults entry indexes the long WRAM arrays. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Selector 2 reads $82:80EA plus two. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Dispatch active records through the snapshot path. |
| `80:F945` | `94 FA` | `80` | `80:FA94` | `80:D55A` | Actor $29 at bank $80 directory $F8F3 plus $52. |
| `80:FA95` | `E8 D9 82` | encoded | `82:D9E8` | `80:FA94` | Enter the type 3 producer identified in BaseEngine.cs and the proximity review. |
| `82:D9F2` | `03 9B 84` | encoded | `84:9B03` | `82:D9F1` | Run body contact after state work. |
| `82:D9F6` | `43 9B 84` | encoded | `84:9B43` | `82:D9F5` | Test player weapons. |
| `82:DA02` | `AB A4 84` | encoded | `84:A4AB` | `82:DA01` | Request the destruction effect. |
| `82:DA08` | `7F A3 84` | encoded | `84:A37F` | `82:DA07` | Request the item path. |
| `82:DA0C` | `98 83 82` | encoded | `82:8398` | `82:DA0B` | Release the actor on defeat. |
| `82:DA18` | `6E 80 82` | encoded | `82:806E` | `82:DA17` | Test camera distance. |
| `82:DA1E` | `B4 80 82` | encoded | `82:80B4` | `82:DA1D` | Submit for display. |
| `82:DA22` | `87 83 82` | encoded | `82:8387` | `82:DA21` | Reopen the source event on distance retirement. |
| `82:DA25` | `2D DA` | `82` | `82:DA2D` | `82:D9EE` | Initialize. |
| `82:DA27` | `6D DA` | `82` | `82:DA6D` | `82:D9EE` | Idle or recovery. |
| `82:DA29` | `A6 DA` | `82` | `82:DAA6` | `82:D9EE` | Missile volley. |
| `82:DA2B` | `D8 DA` | `82` | `82:DAD8` | `82:D9EE` | Paired sparks. |
| `82:DA2E` | `7D 82 82` | encoded | `82:827D` | `82:DA2D` | Load the same $29 defaults used during projectile setup. |
| `82:DA48` | `07 8F 84` | encoded | `84:8F07` | `82:DA47` | Select the initial sequence. |
| `82:DA6A` | `87 83 82` | encoded | `82:8387` | `82:DA69` | Reopen the event and retire the actor. |
| `82:DA6E` | `EA 8E 84` | encoded | `84:8EEA` | `82:DA6D` | Advance the sequence even during recovery. |
| `82:DA7A` | `2B AC 84` | encoded | `84:AC2B` | `82:DA79` | Use history with random mask one. |
| `82:DA82` | `86 90 84` | encoded | `84:9086` | `82:DA81` | Draw the attack choice. |
| `82:DA93` | `86 90 84` | encoded | `84:9086` | `82:DA92` | Draw the pattern even for the spark attack. |
| `82:DA9D` | `07 8F 84` | encoded | `84:8F07` | `82:DA9C` | Select sequence one. |
| `84:AC39` | `86 90 84` | encoded | `84:9086` | `84:AC38` | Otherwise draw once. |
| `82:DAA7` | `EA 8E 84` | encoded | `84:8EEA` | `82:DAA6` | Advance the attack sequence. |
| `82:DAB9` | `19 DB` | `82` | `82:DB19` | `82:DAB8` | Try a single missile. |
| `82:DABE` | `A2 88 80` | encoded | `80:88A2` | `82:DABD` | Issue the control request even when allocation failed. |
| `82:DAD0` | `07 8F 84` | encoded | `84:8F07` | `82:DACF` | Select the recovery sequence after the second decrement. |
| `82:DAD9` | `EA 8E 84` | encoded | `84:8EEA` | `82:DAD8` | Advance before testing the fresh marker. |
| `82:DAED` | `A2 88 80` | encoded | `80:88A2` | `82:DAEC` | Issue the control request before allocating. |
| `82:DAFB` | `4C DB` | `82` | `82:DB4C` | `82:DAFA` | Try the first spark. |
| `82:DB04` | `4C DB` | `82` | `82:DB4C` | `82:DB03` | Try a second spark independently at X offset zero. |
| `82:DB11` | `07 8F 84` | encoded | `84:8F07` | `82:DB10` | Select sequence 7. |
| `82:DB25` | `58 83 82` | encoded | `82:8358` | `82:DB24` | Request one projectile. The scan preserves the port in Y. |
| `82:DB21` | `F6 CD` | `86` | `86:CDF6` | `82:DB20` | Eight two-byte patterns. Values 0, 2, 4 and 6 index the next two word tables. |
| `82:DB38` | `06 CE` | `86` | `86:CE06` | `82:DB37` | Four signed X words addressed by port byte. |
| `82:DB41` | `0E CE` | `86` | `86:CE0E` | `82:DB40` | Four signed Y words addressed by the same port byte. |
| `82:DB4D` | `58 83 82` | encoded | `82:8358` | `82:DB4C` | Try one projectile slot for this offset. |
| `80:F3EF` | `A7 F4` | `80` | `80:F4A7` | `80:D36F` | Effect ID $10 reads $F3CF + $20 in bank $80. |
| `80:F4A8` | `9E ED 82` | encoded | `82:ED9E` | `80:F4A7` | Process the allocated effect record separately from the missile. |
| `82:EDCF` | `07 8F 84` | encoded | `84:8F07` | `82:EDCE` | Select the sequence and return. |
| `82:EDAA` | `21 DD` | `86` | `86:DD21` | `82:EDA9` | Effect parameter rows use a four-byte stride in assumed DBR $86. |
| `82:EDD7` | `DF ED` | `82` | `82:EDDF` | `82:EDD4` | Smoke with cleared +$02 takes offset zero. Other generic effects use other offsets. |
| `82:EDE4` | `98 83 82` | encoded | `82:8398` | `82:EDE3` | Release when the preceding step left the high bit set. |
| `82:EDE8` | `EA 8E 84` | encoded | `84:8EEA` | `82:EDE7` | Advance the sequence. |
| `82:EDF2` | `B4 80 82` | encoded | `82:80B4` | `82:EDF1` | Check the smoke display bounds. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Choose the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Check the projectile pass flag.
80:D250   8   8   BEQ $80:D257
80:D252   8   8   JSR $D4C0         ; Nonzero selects the alternate loop.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Choose the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Zero runs the ordinary eight-slot scan.
```

### 80:D267

The actor scan follows the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271
80:D26C   8   8   JSR $D51D         ; Nonzero selects the alternate actor loop.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

The actor scan follows the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Ordinary actors execute after projectiles, delaying new shots until a later pass.
```

### 80:D293

Check the later effect scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D
80:D298   8   8   JSR $D380         ; Nonzero selects the alternate effect pass.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Check the later effect scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; The ordinary pass can process smoke allocated earlier in this update.
```

### 80:D4A3

Process hostile projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Start at $1428.
80:D4A8  16   8   TCD               ; Install the slot in D.
80:D4A9  16   8   SEP #$30          ; Restore byte widths at each slot.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Run active records with a position snapshot.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Step by $40.
80:D4B8  16   8   CMP #$1628        ; $1628 is exclusive.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Process the alternate combined scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This scan starts earlier at $1228.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB
80:D4CC   8   8   BPL $80:D4D3      ; Nonnegative active records bypass the controller.
80:D4CE   8   8   JSR $D4F3         ; Negative records skip snapshot creation and enter the dispatch tail.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Process the alternate combined scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Require prior display bit 7 for the display-only path.
80:D4D7   8   8   JSL $8280B4       ; Refresh display status only.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628        ; Keep the same limit.
80:D4E4  16   8   BCC $80:D4C5
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Take ordinary pre-update snapshots.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save integer Y.
```

### 80:D4F3

Dispatch by the projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3  16   8   SEP #$20          ; Enter with M16 after the two copies or M8 from the alternate pass.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear display bit 7 before processing.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double +$0A for a two-byte word.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Read from program bank $80.
```

### 80:F83A

Enter the projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F83A   8   8   JSL $829028       ; Long call with byte registers and D at the current projectile. The local RTS returns to the scan.
80:F83E   8   8   RTS
```

### 82:9028

Select one of three projectile states.

```asm
; Source    M   X   Instruction       Interpretation
82:9028   8   8   LDX $01           ; Use the raw even offset.
82:902A   8   8   JMP ($902D,X)     ; Read a program-bank word. No bounds check is visible here.
```

### 82:9033

Initialize the shared fields or specialize a spark.

```asm
; Source    M   X   Instruction       Interpretation
82:9033   8   8   LDA #$29
82:9035   8   8   STA $0A           ; Substitute the Gun Volt actor ID for the common lookup.
82:9037   8   8   JSL $82827D       ; Load actor defaults and set main state 2.
82:903B   8   8   LDA #$0E
82:903D   8   8   STA $0A           ; Restore the projectile ID.
82:903F   8   8   LDA #$02
82:9041   8   8   STA $12           ; Set display queue selector 2.
82:9043   8   8   LDA $0B
82:9045   8   8   BEQ $82:9064      ; Subtype zero goes to missile setup with byte registers.
82:9047   8   8   LDA #$04
82:9049   8   8   STA $01           ; Nonzero selects main state 4.
82:904B   8   8   LDA #$06
82:904D   8   8   JSL $848F07       ; Select spark sequence 6.
82:9051   8   8   REP #$20          ; Use word stores for velocity and descriptor.
82:9053  16   8   LDA #$FC00
82:9056  16   8   STA $1C           ; Subtracting -$0400 from Y moves down by four.
82:9058  16   8   LDA #$FC00
82:905B  16   8   STA $1A           ; Add -$0400 to X for leftward motion.
82:905D  16   8   LDA #$C163
82:9060  16   8   STA $20           ; Store the spark descriptor.
82:9062  16   8   BRA $82:907A      ; Skip missile setup with A16.
```

### 82:9064

Specialize the missile.

```asm
; Source    M   X   Instruction       Interpretation
82:9064   8   8   LDA #$05
82:9066   8   8   JSL $848F07       ; Select missile sequence 5.
82:906A   8   8   LDA #$0C
82:906C   8   8   STA $1F           ; Set horizontal acceleration magnitude to 12 subpixels per update squared.
82:906E   8   8   REP #$20
82:9070  16   8   LDA #$FE00
82:9073  16   8   STA $1A           ; Seed initial horizontal velocity to -2 pixels per update.
82:9075  16   8   LDA #$C15F
82:9078  16   8   STA $20           ; Store the missile descriptor.
```

### 82:907A

Finish both setups.

```asm
; Source    M   X   Instruction       Interpretation
82:907A  16   8   SEP #$20          ; Both paths arrive with word A and byte indexes.
82:907C   8   8   LDA #$01
82:907E   8   8   STA $27           ; Set health to one.
82:9080   8   8   LDA #$02
82:9082   8   8   STA $26           ; Set contact damage to two.
82:9084   8   8   STZ $28           ; Replace the initial class byte with zero.
82:9086   8   8   JML $8280B4       ; Submit for display without integrating motion on this call.
```

### 82:908A

Advance an accelerating missile.

```asm
; Source    M   X   Instruction       Interpretation
82:908A   8   8   JSL $828174       ; Update velocity before integrating position.
82:908E   8   8   JSL $849B43       ; Scan player weapon slots. The next call replaces the result flags.
82:9092   8   8   JSL $849B03       ; Check body contact. Its zero result takes the distance path.
82:9096   8   8   BEQ $82:90A0
82:9098   8   8   JSL $84A4AB       ; Request the impact effect on a nonzero contact result.
82:909C   8   8   JML $8283A3       ; Release on contact or excessive distance.
```

### 82:90A0

Advance an accelerating missile.

```asm
; Source    M   X   Instruction       Interpretation
82:90A0   8   8   JSL $82806E       ; Check the wide camera rectangle.
82:90A4   8   8   BCS $82:909C      ; Carry set skips both impact and smoke.
82:90A6   8   8   JSR $90DB         ; Advance the smoke counter only for a surviving in-range missile.
82:90A9   8   8   JML $8280B4       ; Apply the narrower display test last.
```

### 82:90AD

Advance a spark, retaining horizontal movement after landing.

```asm
; Source    M   X   Instruction       Interpretation
82:90AD   8   8   JSL $848EEA       ; Advance the sequence before movement.
82:90B1   8   8   JSL $82820A       ; Integrate both axes without applying acceleration.
82:90B5   8   8   JSL $849B03       ; Check body contact without branching on its return value.
82:90B9   8   8   LDA $02
82:90BB   8   8   BNE $82:90CD      ; A nonzero latch skips further terrain tests.
82:90BD   8   8   JSL $8491BE       ; Refresh terrain flags.
82:90C1   8   8   LDA $2B
82:90C3   8   8   AND #$04          ; Check bit 2 only.
82:90C5   8   8   BEQ $82:90CD
82:90C7   8   8   STZ $1C           ; Clear both vertical velocity bytes on first contact.
82:90C9   8   8   STZ $1D
82:90CB   8   8   INC $02           ; Latch the contact. X velocity is untouched.
82:90CD   8   8   JSL $82806E       ; Check wide camera bounds.
82:90D1   8   8   BCS $82:90D7      ; Carry set skips display.
82:90D3   8   8   JML $8280B4       ; Run the display check.
```

### 82:90D7

Advance a spark, retaining horizontal movement after landing.

```asm
; Source    M   X   Instruction       Interpretation
82:90D7   8   8   JML $8283A3       ; Release without the missile impact request.
```

### 82:90DB

Schedule a smoke attempt.

```asm
; Source    M   X   Instruction       Interpretation
82:90DB   8   8   INC $37           ; Increment the existing byte before testing.
82:90DD   8   8   LDA $37
82:90DF   8   8   AND #$03
82:90E1   8   8   BNE $82:9109      ; Return immediately unless the new low two bits are zero.
82:90E3   8   8   JSL $8282D3       ; Search the separate effect pool.
```

### 82:90E7

Write smoke fields only after allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:90E7   8  16   BNE $82:9107      ; A nonzero result skips all writes and consumes this opportunity.
82:90E9   8  16   INC $0000,X       ; Activate the free slot.
82:90EC   8  16   LDA #$10
82:90EE   8  16   STA $000A,X       ; Set effect ID $10.
82:90F1   8  16   LDA #$02
82:90F3   8  16   STA $000B,X       ; Set subtype 2.
82:90F6   8  16   REP #$20          ; Widen A for position writes.
82:90F8  16  16   LDA $05
82:90FA  16  16   CLC
82:90FB  16  16   ADC #$0008        ; Offset integer X by +8.
82:90FE  16  16   STA $0005,X
82:9101  16  16   LDA $08
82:9103  16  16   INC A             ; Offset integer Y by +1.
82:9104  16  16   STA $0008,X
82:9107  16  16   SEP #$30          ; Restore byte widths even on failure.
82:9109   8   8   RTS
```

### 80:801B

Identify the data-bank assumption.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load bank $86 in the reset path.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install it in DBR. Program-bank jump tables use their own banks.
```

### 82:827D

Apply actor defaults while +$0A temporarily contains $29.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set main state 2, retained by missiles.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Seed the class byte.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Double ID minus one. $29 selects byte offset $50.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read $32 at $86:A634.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; Read lookup index $30 at $86:A635.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X     ; Use the index for two long WRAM reads.
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30           ; Reset the reaction countdown.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear both velocity words and both acceleration bytes.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20          ; Restore byte A.
82:82AB   8   8   RTL
```

### 82:8174

Apply the two unsigned acceleration magnitudes.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Preserve status for the shared integrator.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C           ; Compute acceleration minus stored Y velocity.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Negate the difference, yielding old velocity minus acceleration.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A           ; Repeat for X with acceleration byte +$1F.
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Starting from $FE00 the first missile update stores $FDF4.
82:8193  16   8   BRA $82:820B      ; Join after the plain integration entry has saved status.
```

### 82:820A

Enter from the spark.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save status without changing either velocity.
```

### 82:820B

Integrate 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Enter from the missile with A16 or the spark with A8. Widen A and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the signed 8.8 velocity to fraction and low X.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate sign and carry to high X.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the stored Y velocity from fraction and low Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate sign and borrow into high Y.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the entry flags, including width.
```

### 82:823D

Return from both integration paths.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Both projectile entries saved byte widths.
```

### 82:806E

Compute the wide retirement gate.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject when unsigned relative X plus 64 reaches 384.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; For accepted X return carry set when relative Y plus 64 reaches 352.
82:808C  16   8   SEP #$20          ; Keep carry across the width restore. The normal signed ranges are X -64 through 319 and Y -64 through 287.
82:808E   8   8   RTL
```

### 82:80B4

Check the narrower display range.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject X outside -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept Y from -16 through 239.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear display status on rejection without releasing the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Select the display queue.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set status $81 before checking queue capacity.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; The projectile setup writes selector 2.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use a program-bank word indexed by the selector.
```

### 82:8120

Append one pointer if queue space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:8120   8   8   LDA $00E9
82:8123   8   8   CMP #$20          ; A count of 32 or more prevents appending.
82:8125   8   8   BCS $82:8134
82:8127   8   8   ASL A             ; Double the count for a word array.
82:8128   8   8   TAX
82:8129   8   8   REP #$20
82:812B  16   8   TDC
82:812C  16   8   STA $09A0,X       ; Store the current direct page as a queue entry.
82:812F  16   8   SEP #$20
82:8131   8   8   INC $00E9         ; Increment the queue count.
82:8134   8   8   RTL
```

### 82:83A3

Release a projectile.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and state together.
82:83A7  16   8   STZ $02           ; Clear substate and neighbor.
82:83A9  16   8   STZ $0E           ; Clear display and sequence flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. No +$37 reset appears here.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:8358

Find a free hostile projectile record.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Start at the same $1428 as the ordinary scan.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; The first zero word takes the shared success path.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance 64 bytes without changing Y.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Stop before $1628.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Failure returns one with A8 and X16.
82:8371   8  16   RTL
```

### 82:82D3

Search the separate effect pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Test the header word for zero.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Use the smaller 32-byte stride.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; The exclusive $1D08 limit gives 31 slots.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return nonzero with X16 on exhaustion.
82:82EC   8  16   RTL
```

### 82:833B

Return the first free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, preserving X16 and the chosen index.
82:833D   8  16   RTL
```

### 80:D500

Process ordinary type 3 actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start the ordinary actor pool at $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Dispatch active records through the snapshot path.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance $40 bytes.
80:D515  16   8   CMP #$1228        ; $1228 is exclusive.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Capture the actor position.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
```

### 80:D550

Resolve the actor selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Normal entry after the copy uses A16. The alternate path from $80:D52B enters with A8.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the actor ID.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read a word in the separate actor directory.
```

### 80:FA94

Call the Gun Volt actor.

```asm
; Source    M   X   Instruction       Interpretation
80:FA94   8   8   JSL $82D9E8       ; Enter the type 3 producer identified in BaseEngine.cs and the proximity review.
80:FA98   8   8   RTS
```

### 82:D9E8

Run the actor state before combat and distance processing.

```asm
; Source    M   X   Instruction       Interpretation
82:D9E8   8   8   LDA $33
82:D9EA   8   8   TSB $11
82:D9EC   8   8   LDX $01
82:D9EE   8   8   JSR ($DA25,X)     ; Use the even main-state offset.
82:D9F1   8   8   JSL $849B03       ; Run body contact after state work.
82:D9F5   8   8   JSL $849B43       ; Test player weapons.
82:D9F9   8   8   BEQ $82:DA13
82:D9FB   8   8   LDA $27
82:D9FD   8   8   AND #$7F
82:D9FF   8   8   BNE $82:DA0F
82:DA01   8   8   JSL $84A4AB       ; Request the destruction effect.
82:DA05   8   8   LDA #$01
82:DA07   8   8   JSL $84A37F       ; Request the item path.
82:DA0B   8   8   JML $828398       ; Release the actor on defeat.
```

### 82:DA0F

Run the actor state before combat and distance processing.

```asm
; Source    M   X   Instruction       Interpretation
82:DA0F   8   8   LDA #$0E
82:DA11   8   8   TRB $11
82:DA13   8   8   LDA $0B
82:DA15   8   8   BMI $82:DA1D      ; A negative placement parameter bypasses the wide gate.
82:DA17   8   8   JSL $82806E       ; Test camera distance.
82:DA1B   8   8   BCS $82:DA21
82:DA1D   8   8   JML $8280B4       ; Submit for display.
```

### 82:DA21

Run the actor state before combat and distance processing.

```asm
; Source    M   X   Instruction       Interpretation
82:DA21   8   8   JML $828387       ; Reopen the source event on distance retirement.
```

### 82:DA2D

Seed the actor and test approach.

```asm
; Source    M   X   Instruction       Interpretation
82:DA2D   8   8   JSL $82827D       ; Load the same $29 defaults used during projectile setup.
82:DA31   8   8   STZ $37           ; Clear the actor history byte. The projectile counter is in a different slot.
82:DA33   8   8   LDA $11
82:DA35   8   8   AND #$0E
82:DA37   8   8   STA $33
82:DA39   8   8   LDA #$04
82:DA3B   8   8   STA $12
82:DA3D   8   8   LDA #$03
82:DA3F   8   8   STA $26
82:DA41   8   8   LDA #$10
82:DA43   8   8   STA $27
82:DA45   8   8   LDA #$00
82:DA47   8   8   JSL $848F07       ; Select the initial sequence.
82:DA4B   8   8   LDA #$3C
82:DA4D   8   8   STA $34           ; Seed the idle countdown to 60.
82:DA4F   8   8   REP #$20
82:DA51  16   8   LDA #$CDF2
82:DA54  16   8   STA $20
82:DA56  16   8   SEP #$20
82:DA58   8   8   LDA $0B
82:DA5A   8   8   BMI $82:DA67      ; Negative parameters bypass the side check.
82:DA5C   8   8   REP #$20
82:DA5E  16   8   LDA $05
82:DA60  16   8   CMP $0BAD
82:DA63  16   8   BCC $82:DA68      ; Reject if the actor is left of the player.
82:DA65  16   8   SEP #$20
82:DA67   8   8   RTS
```

### 82:DA68

Exit the actor state on rejected approach.

```asm
; Source    M   X   Instruction       Interpretation
82:DA68  16   8   PLA               ; Discard the two-byte subroutine return address with A16.
82:DA69  16   8   JML $828387       ; Reopen the event and retire the actor.
```

### 82:DA6D

Choose an attack when the 60-call idle countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
82:DA6D   8   8   JSL $848EEA       ; Advance the sequence even during recovery.
82:DA71   8   8   DEC $34           ; Decrement before testing.
82:DA73   8   8   BNE $82:DAA0
82:DA75   8   8   LDA $37
82:DA77   8   8   LDY #$01
82:DA79   8   8   JSL $84AC2B       ; Use history with random mask one.
82:DA7D   8   8   STA $37
82:DA7F   8   8   BPL $82:DAA1      ; A nonnegative result reloads 60 without firing.
82:DA81   8   8   JSL $849086       ; Draw the attack choice.
82:DA85   8   8   LDX #$04
82:DA87   8   8   LSR A             ; Low bit zero selects state 4 and one selects state 6.
82:DA88   8   8   BCC $82:DA8C
82:DA8A   8   8   LDX #$06
82:DA8C   8   8   STX $01
82:DA8E   8   8   LDA #$01
82:DA90   8   8   STA $35           ; Start the volley index at one.
82:DA92   8   8   JSL $849086       ; Draw the pattern even for the spark attack.
82:DA96   8   8   AND #$07          ; Keep three bits.
82:DA98   8   8   STA $36
82:DA9A   8   8   LDA #$01
82:DA9C   8   8   JSL $848F07       ; Select sequence one.
82:DAA0   8   8   RTS
```

### 82:DAA1

Choose an attack when the 60-call idle countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
82:DAA1   8   8   LDA #$3C
82:DAA3   8   8   STA $34           ; Start another idle period.
82:DAA5   8   8   RTS
```

### 84:AC2B

Resolve the attack versus wait decision.

```asm
; Source    M   X   Instruction       Interpretation
84:AC2B   8   8   PHD
84:AC2C   8   8   PEA $0000
84:AC2F   8   8   PLD
84:AC30   8   8   STA $00           ; Save history and the mask in scratch space.
84:AC32   8   8   STY $02
84:AC34   8   8   LDA $00
84:AC36   8   8   BEQ $84:AC53      ; Zero history goes directly to the first attack.
84:AC38   8   8   JSL $849086       ; Otherwise draw once.
84:AC3C   8   8   AND $02
84:AC3E   8   8   BEQ $84:AC4F      ; Masked zero selects the negative history run.
84:AC40   8   8   LDA $00
84:AC42   8   8   BPL $84:AC46
84:AC44   8   8   LDA #$00
84:AC46   8   8   INC A
84:AC47   8   8   STA $00
84:AC49   8   8   CMP #$03          ; A third consecutive wait forces an attack.
84:AC4B   8   8   BCC $84:AC5E
84:AC4D   8   8   BRA $84:AC53
```

### 84:AC4F

Resolve the attack versus wait decision.

```asm
; Source    M   X   Instruction       Interpretation
84:AC4F   8   8   LDA $00
84:AC51   8   8   BMI $84:AC55
84:AC53   8   8   LDA #$80          ; Start a negative run at $80 before incrementing.
84:AC55   8   8   INC A
84:AC56   8   8   STA $00
84:AC58   8   8   AND #$7F
84:AC5A   8   8   CMP #$03
84:AC5C   8   8   BCS $84:AC44      ; A third consecutive attack forces a wait.
84:AC5E   8   8   PLD
84:AC5F   8   8   LDA $0000         ; Return the history byte, setting N from its sign.
84:AC62   8   8   RTL
```

### 82:DAA6

Consume missile markers.

```asm
; Source    M   X   Instruction       Interpretation
82:DAA6   8   8   JSL $848EEA       ; Advance the attack sequence.
82:DAAA   8   8   LDA $17
82:DAAC   8   8   BPL $82:DAD7      ; Require a fresh marker at +$17 bit 7.
82:DAAE   8   8   AND #$7F
82:DAB0   8   8   STA $17           ; Consume the high bit once.
82:DAB2   8   8   LDA $0F
82:DAB4   8   8   AND #$7F
82:DAB6   8   8   BEQ $82:DAC1      ; Skip launch if all seven low marker bits are zero.
82:DAB8   8   8   JSR $DB19         ; Try a single missile.
82:DABB   8   8   LDA #$1E
82:DABD   8   8   JSL $8088A2       ; Issue the control request even when allocation failed.
82:DAC1   8   8   LDA $0F
82:DAC3   8   8   BPL $82:DAD7      ; Test the independent high bit of +$0F.
82:DAC5   8   8   DEC $35           ; Decrement the volley index from one to zero and then to $FF on qualifying end markers.
82:DAC7   8   8   BPL $82:DAD7
82:DAC9   8   8   LDA #$02
82:DACB   8   8   STA $01
82:DACD   8   8   LDA #$07
82:DACF   8   8   JSL $848F07       ; Select the recovery sequence after the second decrement.
82:DAD3   8   8   LDA #$3C
82:DAD5   8   8   STA $34           ; Restart the idle timer at 60.
82:DAD7   8   8   RTS
```

### 82:DAD8

Consume spark markers.

```asm
; Source    M   X   Instruction       Interpretation
82:DAD8   8   8   JSL $848EEA       ; Advance before testing the fresh marker.
82:DADC   8   8   LDA $17
82:DADE   8   8   BPL $82:DB18
82:DAE0   8   8   AND #$7F
82:DAE2   8   8   STA $17           ; Clear bit 7 of +$17.
82:DAE4   8   8   LDA $0F
82:DAE6   8   8   AND #$7F
82:DAE8   8   8   BEQ $82:DB06      ; Skip both attempts if the low seven marker bits are zero.
82:DAEA   8   8   LDA #$44
82:DAEC   8   8   JSL $8088A2       ; Issue the control request before allocating.
82:DAF0   8   8   LDA #$FF
82:DAF2   8   8   STA $0001
82:DAF5   8   8   LDA #$EF
82:DAF7   8   8   STA $0000         ; The two scratch bytes now form -17.
82:DAFA   8   8   JSR $DB4C         ; Try the first spark.
82:DAFD   8   8   STZ $0000         ; Clear both scratch bytes.
82:DB00   8   8   STZ $0001
82:DB03   8   8   JSR $DB4C         ; Try a second spark independently at X offset zero.
82:DB06   8   8   LDA $0F
82:DB08   8   8   BPL $82:DB18      ; Only the end flag starts recovery.
82:DB0A   8   8   LDA #$02
82:DB0C   8   8   STA $01
82:DB0E   8   8   LDA #$07
82:DB10   8   8   JSL $848F07       ; Select sequence 7.
82:DB14   8   8   LDA #$3C
82:DB16   8   8   STA $34           ; Reset idle time to 60.
82:DB18   8   8   RTS
```

### 82:DB19

Choose a missile port.

```asm
; Source    M   X   Instruction       Interpretation
82:DB19   8   8   LDA $36
82:DB1B   8   8   ASL A
82:DB1C   8   8   CLC
82:DB1D   8   8   ADC $35           ; Index = 2 * pattern + volley index. Read the second byte before the first.
82:DB1F   8   8   TAY
82:DB20   8   8   LDA $CDF6,Y       ; The port byte is already an even offset into both word tables.
82:DB23   8   8   TAY
82:DB24   8   8   JSL $828358       ; Request one projectile. The scan preserves the port in Y.
```

### 82:DB28

Commit a missile only on success.

```asm
; Source    M   X   Instruction       Interpretation
82:DB28   8  16   BNE $82:DB49      ; Full pool skips the entire write sequence.
82:DB2A   8  16   INC $0000,X
82:DB2D   8  16   LDA #$0E
82:DB2F   8  16   STA $000A,X       ; Write projectile ID $0E.
82:DB32   8  16   STZ $000B,X       ; Zero selects a missile.
82:DB35   8  16   REP #$20
82:DB37  16  16   LDA $CE06,Y       ; X offsets are -25, -8, -6 and -23.
82:DB3A  16  16   CLC
82:DB3B  16  16   ADC $05
82:DB3D  16  16   STA $0005,X
82:DB40  16  16   LDA $CE0E,Y       ; Corresponding Y offsets are 6, 6, -3 and -3.
82:DB43  16  16   CLC
82:DB44  16  16   ADC $08
82:DB46  16  16   STA $0008,X
82:DB49  16  16   SEP #$30          ; Both outcomes restore byte widths.
82:DB4B   8   8   RTS
```

### 82:DB4C

Allocate one spark.

```asm
; Source    M   X   Instruction       Interpretation
82:DB4C   8   8   JSL $828358       ; Try one projectile slot for this offset.
```

### 82:DB50

Commit a spark only on success.

```asm
; Source    M   X   Instruction       Interpretation
82:DB50   8  16   BNE $82:DB73      ; Skip writes if no slot is free.
82:DB52   8  16   INC $0000,X
82:DB55   8  16   LDA #$0E
82:DB57   8  16   STA $000A,X       ; Write the same projectile ID as the missile.
82:DB5A   8  16   LDA #$01
82:DB5C   8  16   STA $000B,X       ; Subtype one selects spark setup.
82:DB5F   8  16   REP #$20
82:DB61  16  16   LDA $0000         ; Read signed X displacement from the two scratch bytes.
82:DB64  16  16   CLC
82:DB65  16  16   ADC $05
82:DB67  16  16   STA $0005,X
82:DB6A  16  16   LDA $08
82:DB6C  16  16   CLC
82:DB6D  16  16   ADC #$0006        ; Both sparks use Y plus six.
82:DB70  16  16   STA $0008,X
82:DB73  16  16   SEP #$30          ; Return with byte widths and no retry loop.
82:DB75   8   8   RTS
```

### 80:D35B

Process the later ordinary effect pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Use the same start as the smoke allocator.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the effect ID.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Use the bank-$80 effect directory.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Move to the next 32-byte slot.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F4A7

Call the generic effect handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A7   8   8   JSL $82ED9E       ; Process the allocated effect record separately from the missile.
80:F4AB   8   8   RTS
```

### 82:ED9E

Resolve smoke subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
82:ED9E   8   8   LDA $01
82:EDA0   8   8   BNE $82:EDD2      ; Nonzero state dispatches the effect phase.
82:EDA2   8   8   INC $01           ; Increment the first-call state.
82:EDA4   8   8   LDA $0B
82:EDA6   8   8   ASL A             ; Multiply subtype by four. Subtype 2 selects row $86:DD29.
82:EDA7   8   8   ASL A
82:EDA8   8   8   TAY
82:EDA9   8   8   LDA $DD21,Y
82:EDAC   8   8   TAX
82:EDAD   8   8   LDA $7F8200,X
82:EDB1   8   8   STA $18
82:EDB3   8   8   LDA $11
82:EDB5   8   8   AND #$70
82:EDB7   8   8   STA $11
82:EDB9   8   8   LDA $7F8300,X
82:EDBD   8   8   AND #$0F
82:EDBF   8   8   TSB $11
82:EDC1   8   8   LDA $DD24,Y       ; Queue selector at row plus three.
82:EDC4   8   8   STA $12
82:EDC6   8   8   LDA $DD22,Y       ; Family byte at row plus one.
82:EDC9   8   8   STA $16
82:EDCB   8   8   LDA $DD23,Y       ; Sequence number at row plus two.
82:EDCE   8   8   JML $848F07       ; Select the sequence and return.
```

### 82:EDD2

Resolve smoke subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
82:EDD2   8   8   LDX $02
82:EDD4   8   8   JMP ($EDD7,X)     ; Use +$02 as an even local byte index.
```

### 82:EDDF

Follow the effect substate-zero branch.

```asm
; Source    M   X   Instruction       Interpretation
82:EDDF   8   8   LDA $0F
82:EDE1   8   8   BPL $82:EDE7      ; Nonnegative +$0F allows another sequence step.
82:EDE3   8   8   JML $828398       ; Release when the preceding step left the high bit set.
```

### 82:EDE7

Follow the effect substate-zero branch.

```asm
; Source    M   X   Instruction       Interpretation
82:EDE7   8   8   JSL $848EEA       ; Advance the sequence.
82:EDEB   8   8   LDA $0B
82:EDED   8   8   CMP #$1D
82:EDEF   8   8   BEQ $82:EDF5      ; The special $1D case does not match smoke subtype 2.
82:EDF1   8   8   JML $8280B4       ; Check the smoke display bounds.
```

### 82:8398

Clear the effect or defeated actor.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the first two words and display status.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

### 84:8F38

Inspect how the shared sequence helper sets marker bytes.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store the pointer with word A. Selection reaches this point with X16, advancement can arrive with X8.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Copy the duration byte.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Copy the raw +$0F flags.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Store the adjacent marker byte.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set bit 7 of +$17 on a fresh step.
84:8F4F   8   8   PLB               ; Restore DBR before status.
84:8F50   8   8   PLP
```

### 84:8F51

Return to a byte-width caller.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; The actor and projectile cases shown saved A8 and X8.
```

## Sources

- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-actor-creeper.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharpShared/Engine/Enemies/X1/X1GunVoltControl.cs`
- `XSharp.Tests/X1GunVoltControlTests.cs`
- `XSharp/Engine/Entities/Enemies/GunVolt/GunVolt.cs`
- `XSharp/Engine/Entities/Enemies/GunVolt/GunVoltMissile.cs`
- `XSharp/Engine/Entities/Enemies/GunVolt/GunVoltMissileSmoke.cs`
- `XSharp/Engine/Entities/Enemies/GunVolt/GunVoltSpark.cs`

## Open questions

- The ROM checks establish controller order and field writes. No runtime trace establishes clock alignment, collision parity, effective spray positions, or pool occupancy. The C# observations compare source paths only.
- The reviewed allocation, release and setup paths do not reset projectile +$37 or the position fractions. The first smoke phase and residual subpixel values depend on slot history and any external clearing.
- Absolute data operands assume DBR $86, consistent with reset and the local tables. Other DBR changes and all alternative callers were not traced. The full downstream collision response and effect queue consumers are outside this review.
