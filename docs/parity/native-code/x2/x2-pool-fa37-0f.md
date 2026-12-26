# X2 — Projectile $0F from the stage 04 paired actor chain

Static X2 USA code, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The $FA37 directory is a projectile pool with no direct stage family. Stage 04 type 3 ID $2E at record 21, (800,2416), can create the subtype-zero ID $31 emitter. Its lift and upper wait attempt projectile $0F on even clock values. The projectile draws three times at setup. All eight Y candidates collapse to $0100 yet the second draw still affects the next selection. The active path integrates before limiting stored speed. It tries a separate type 1 ID $2B every 32 ticks before testing weapons. A nonzero weapon response normally retires the projectile. Weapon seven keeps it alive in the controller even when the shared response exhausts its health.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller direct page | +$00 | 1 | Projectile status. The traced source activates with one so the restricted traversal only retests prior admission. | `80:D162`, `80:D184`, `80:D188`, `07:E4EE`, `00:DB69` |
| Controller direct page | +$01 | 1 | Unscaled byte offset into four words at $02:DDA4. Initialization sets two. No local store selects four or six. | `02:DD9F`, `02:DDA1`, `02:DDAE`, `00:DB69` |
| Controller direct page | +$04 | 3 | Fractional X followed by integer X at +$05. The source copies only the integer word and the normal traversal snapshots that word. | `08:E2D6`, `80:D1AC`, `80:D1AE`, `02:DE1A` |
| Controller direct page | +$07 | 3 | Fractional Y followed by integer Y at +$08. State two compares the integer word before integration. A position that first crosses $0680 during movement can reach contact that same visit. | `08:E2DB`, `80:D1B0`, `02:DE09`, `02:DE0B`, `02:DE1A` |
| Controller direct page | +$0A | 1 | Projectile ID $0F, distinct from identically numbered stage, item and weapon records. | `07:E4F3`, `80:D1BA`, `80:D1BC`, `80:D1BE` |
| Controller direct page | +$0E | 1 | The scheduler clears bit seven. The active weapon scan requires some remaining nonzero marker. On an even active tick display is skipped without explicitly zeroing this byte here. | `80:D18F`, `80:D1B8`, `08:D7A8`, `08:D7AA`, `02:DE45` |
| Controller direct page | +$11 | 1 | Attribute byte inherited from the source and passed to the periodic child. | `07:E4F6`, `07:E4F8`, `02:DE65`, `02:DE67` |
| Controller direct page | +$12 | 1 | Queue selector two for display requests. | `02:DDB0`, `02:DE03`, `02:DE47` |
| Controller direct page | +$16 | 1 | Group $37 used by selector one or two. | `02:DDF6`, `02:DDFE`, `02:DDFF` |
| Controller direct page | +$18 | 1 | Resource byte copied from the spawning type 3 source. | `07:E4FB`, `07:E4FD` |
| Controller direct page | +$1A | 2 | Signed 8.8 horizontal velocity. After the positive cap the eight entries are -512, -256, 128, 256, -640, -384, 256 and 256 subpixels per call. Negative candidates are not magnitude-clamped. | `02:DDCB`, `02:DDD1`, `02:DDD6`, `00:D930`, `00:D936` |
| Controller direct page | +$1C | 2 | Signed upward speed. Starts at +256. The active step subtracts 64 and displaces before imposing a stored lower limit of -512. Once saturated the displacement can remain 576 subpixels down per call. | `02:DDE0`, `02:DDE8`, `02:DDEB`, `00:D928`, `02:DE1A`, `02:DE23`, `02:DE27` |
| Controller direct page | +$1E | 2 | The word $0040 stores unsigned vertical acceleration 64 and horizontal acceleration zero in adjacent bytes. | `02:DDF0`, `00:D91D`, `00:D91F`, `00:D92B`, `00:D92D` |
| Controller direct page | +$20 | 2 | Contact offset $DF2A for common bank $06. Signed center offsets are zero and half sizes are four pixels. | `02:DDBE`, `02:DDC1`, `08:D7BB` |
| Controller direct page | +$22 | 4 | Integer X and Y copied before normal dispatch. Restricted negative records bypass this snapshot. | `80:D1AE`, `80:D1B2`, `80:D18A` |
| Controller direct page | +$26 | 1 | Contact property initialized to one. The local weapon branch reads the separate health and response fields. | `02:DDBA` |
| Controller direct page | +$27 | 1 | Low seven bits hold two initial health units. The common weapon handler clears the prior hit bit on entry and can set it again after resolution. | `02:DDB2`, `08:D79C`, `08:D7A0`, `08:DB09`, `08:DB28`, `08:DB36` |
| Controller direct page | +$28 | 1 | Response row one is doubled for the bank $06 directory at $F3A4. | `02:DDB6`, `08:DAB2`, `08:DAB7`, `08:DAB9` |
| Controller direct page | +$30 | 1 | A nonzero receiver byte bypasses the common weapon scan. This initializer does not explicitly clear it. | `08:D7A4`, `08:D7A6` |
| Absolute low WRAM | $09CC | 1 | Global clock. The source tries to emit on even values. Active projectiles attempt a secondary slot on multiples of 32 and ask for display on odd values. | `07:E4E1`, `07:E4E4`, `02:DE50`, `02:DE53`, `02:DE41`, `02:DE44` |
| Absolute low WRAM | $09D6 | 2 | Shared random state updated for the two speed selections and the script choice. The periodic effect consumes one draw only on success. | `08:CB45`, `08:CB50`, `08:CB57`, `02:DDC3`, `02:DDD8`, `02:DDF8`, `02:DE6A` |
| Absolute low WRAM | $1F26 | 1 | Selects a held or normal projectile traversal after each processed slot. | `80:D169`, `80:D16C`, `80:D197`, `80:D19A` |
| Data bank $06 | $EE38 | 16 | Eight signed horizontal speed words indexed by random bits one through three. | `02:DDC7`, `02:DDCB` |
| Data bank $06 | $EE48 | 16 | Eight initial upward-speed words, all greater than $0100. The draw still mutates shared state despite identical capped results. | `02:DDD8`, `02:DDDC`, `02:DDE0`, `02:DDE3` |
| Type 3 ID $31 | +$0C | 2 | Word pointer to the type 3 ID $2E source. The projectile itself is not given this pointer. | `07:E278`, `07:E279`, `07:E4C4`, `07:E4D0` |
| Type 3 ID $31 | +$33 | 1 | Emitter timer for initial 20 visits, nine preparation visits and the 180-visit upper wait. The upper wait calls the even-clock gate even at expiration. | `07:E319`, `07:E376`, `07:E380`, `07:E3D1`, `07:E3DB`, `07:E3E9` |
| Allocated slot at X | +$0B | 1 | On the periodic type 1 ID $2B child, bit seven selects the speed setup and low bits select records $60..$63. | `02:DE71`, `02:DE73`, `02:DE75` |
| Absolute low WRAM | $1F2F | 1 | Weapon column on resolved contact. Seven writes the receiver pointer into weapon +$38 and bypasses this projectile removal branch, including after a lethal result. | `08:DAA9`, `08:DAAF`, `08:DAC9`, `02:DE34`, `02:DE39` |
| Data bank $06 | $F3A6 | 2 | Relative row-one displacement $0066. Adding it to $F3A4 gives $F40A. Unsigned column seven indexes $F411, value one. This displacement is not an absolute pointer. | `08:DAB9`, `08:DABD`, `08:DAD4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA55` | `E3 FA` | `80` | `80:FAE3` | `80:D1BE` | Bank $80 word table $FA37 plus $1E from twice ID $0F selects the bridge. |
| `80:FAE4` | `9F DD 02` | encoded | `02:DD9F` | `80:FAE3` | Three operand bytes supply the complete controller address, low byte through program bank. |
| `02:DDA4` | `AC DD` | `02` | `02:DDAC` | `02:DDA1` | Even offset $00 selects initialization. |
| `02:DDA6` | `07 DE` | `02` | `02:DE07` | `02:DDA1` | Even offset $02 selects movement and contact. |
| `02:DDA8` | `4C DE` | `02` | `02:DE4C` | `02:DDA1` | Even offset $04 selects display only. |
| `02:DDAA` | `4C DE` | `02` | `02:DE4C` | `02:DDA1` | Even offset $06 selects the same display-only entry. |
| `02:DDBF` | `2A DF` | `06` | `06:DF2A` | `02:DDBE` | Immediate offset $DF2A installed in +$20. The normal data bank $06 supplies centered half extents four and four to the common contact service. |
| `80:FBEA` | `40 FD` | `80` | `80:FD40` | `80:D225` | Type 3 ID $2E from the stage 04 record. |
| `80:FBF0` | `4F FD` | `80` | `80:FD4F` | `80:D225` | Type 3 ID $31 is the intermediate actor. |
| `07:E0A6` | `AC E0` | `07` | `07:E0AC` | `07:E0A3` | Even offset $00 selects source setup. |
| `07:E0A8` | `43 E1` | `07` | `07:E143` | `07:E0A3` | Even offset $02 selects active source. |
| `07:E0AA` | `BE E1` | `07` | `07:E1BE` | `07:E0A3` | Even offset $04 selects source retirement. |
| `07:E166` | `6A E1` | `07` | `07:E16A` | `07:E15C` | Even offset $00 selects moving threshold and child request. |
| `07:E168` | `AA E1` | `07` | `07:E1AA` | `07:E15C` | Even offset $02 selects post-request wait. |
| `07:E303` | `09 E3` | `07` | `07:E309` | `07:E300` | Even offset $00 selects emitter initialization. |
| `07:E305` | `3A E3` | `07` | `07:E33A` | `07:E300` | Even offset $02 selects active emitter. |
| `07:E307` | `1B E4` | `07` | `07:E41B` | `07:E300` | Even offset $04 selects emitter removal. |
| `07:E357` | `61 E3` | `07` | `07:E361` | `07:E346` | Even offset $00 selects lift and emit. |
| `07:E359` | `80 E3` | `07` | `07:E380` | `07:E346` | Even offset $02 selects wait and emit. |
| `07:E35B` | `A8 E3` | `07` | `07:E3A8` | `07:E346` | Even offset $04 selects descent. |
| `07:E35D` | `D1 E3` | `07` | `07:E3D1` | `07:E346` | Even offset $06 selects lower wait. |
| `07:E35F` | `E9 E3` | `07` | `07:E3E9` | `07:E346` | Even offset $08 selects short lift preparation. |
| `80:F6A9` | `AE F7` | `80` | `80:F7AE` | `80:D01C` | Type 1 ID $2B uses $F653 plus $56. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Save integer positions before dispatch. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Negative records execute their controller without a snapshot. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Recheck the admission gate on a previously marked record. |
| `02:DDC4` | `42 CB 08` | encoded | `08:CB42` | `02:DDC3` | First random update retains word A through saved processor status. |
| `02:DDD9` | `42 CB 08` | encoded | `08:CB42` | `02:DDD8` | Make a second independent call to the same generator. |
| `02:DDF9` | `42 CB 08` | encoded | `08:CB42` | `02:DDF8` | Third random update, now with byte A. |
| `02:DE00` | `90 C6 08` | encoded | `08:C690` | `02:DDFF` | Install the selected script. |
| `02:DE04` | `59 D8 00` | encoded | `00:D859` | `02:DE03` | Request display immediately, before any movement. |
| `02:DE13` | `67 DB 00` | encoded | `00:DB67` | `02:DE12` | Common retirement clears the leading words, flags and +$2C pair. |
| `02:DE17` | `73 C6 08` | encoded | `08:C673` | `02:DE16` | Tick the script countdown. |
| `02:DE1B` | `19 D9 00` | encoded | `00:D919` | `02:DE1A` | Subtract both acceleration bytes and integrate before the local limit. |
| `02:DE2C` | `50 DE` | `02` | `02:DE50` | `02:DE2B` | Attempt the periodic type 1 spawn even if a later hit will retire this slot. |
| `02:DE2F` | `9A D7 08` | encoded | `08:D79A` | `02:DE2E` | Test weapon records and apply the common response. |
| `02:DE3C` | `F0 E0 08` | encoded | `08:E0F0` | `02:DE3B` | Request the common impact effect. |
| `02:DE48` | `59 D8 00` | encoded | `00:D859` | `02:DE47` | Odd values request display. |
| `02:DE4D` | `59 D8 00` | encoded | `00:D859` | `02:DE4C` | Display directly without the cutoff, motion, contact or parity tests. |
| `02:DE58` | `97 DA 00` | encoded | `00:DA97` | `02:DE57` | Search the separate type 1 pool, returning byte A and word indices. |
| `02:DE6B` | `42 CB 08` | encoded | `08:CB42` | `02:DE6A` | Step the random state only after finding a slot. |
| `02:DE7B` | `D4 E2 08` | encoded | `08:E2D4` | `02:DE7A` | Write integer X and Y only. The fractions are not initialized here. |
| `80:FD41` | `A1 E0 07` | encoded | `07:E0A1` | `80:FD40` | Invoke type 3 ID $2E. |
| `80:FD50` | `F7 E2 07` | encoded | `07:E2F7` | `80:FD4F` | Invoke type 3 ID $31. |
| `07:E140` | `6D E2 00` | encoded | `00:E26D` | `07:E13F` | Continue through the shared source service. |
| `07:E160` | `2A E2` | `07` | `07:E22A` | `07:E15F` | Check the source player interaction. |
| `07:E163` | `6D E2 00` | encoded | `00:E26D` | `07:E162` | Enter the shared source service. |
| `07:E174` | `1E 85 00` | encoded | `00:851E` | `07:E173` | Issue the first control request. |
| `07:E17E` | `B2 DF 08` | encoded | `08:DFB2` | `07:E17D` | Invoke the source effect helper. |
| `07:E182` | `57 D9 00` | encoded | `00:D957` | `07:E181` | Apply the source movement routine. |
| `07:E1A0` | `65 E2` | `07` | `07:E265` | `07:E19F` | Tail-call the subtype-zero constructor with the indexed JSR return still on stack. |
| `07:E1A5` | `9E E2` | `07` | `07:E29E` | `07:E1A4` | Check the other periodic effect. |
| `07:E1A8` | `F1 E1` | `07` | `07:E1F1` | `07:E1A7` | Continue the earlier movement path. |
| `07:E266` | `E5 DA 00` | encoded | `00:DAE5` | `07:E265` | The allocator returns byte A, word X and Z set on success. |
| `07:E2FC` | `1F E4` | `07` | `07:E41F` | `07:E2FB` | Nonzero selects an independent companion path. |
| `07:E30A` | `22 DA 00` | encoded | `00:DA22` | `07:E309` | Install main-actor defaults. |
| `07:E337` | `90 C6 08` | encoded | `08:C690` | `07:E336` | Tail-call script setup with selector eight. |
| `07:E33B` | `C2 E4` | `07` | `07:E4C2` | `07:E33A` | Read the source through the saved pointer. |
| `07:E34C` | `52 D7 08` | encoded | `08:D752` | `07:E34B` | Process contact. |
| `07:E350` | `73 C6 08` | encoded | `08:C673` | `07:E34F` | Tick animation. |
| `07:E354` | `59 D8 00` | encoded | `00:D859` | `07:E353` | Submit to the display gate. |
| `07:E362` | `02 DA 00` | encoded | `00:DA02` | `07:E361` | Integrate vertical position. |
| `07:E37B` | `E1 E4` | `07` | `07:E4E1` | `07:E37A` | Try the projectile even on the transition visit. |
| `07:E37E` | `67 E4` | `07` | `07:E467` | `07:E37D` | Continue the emitter service. |
| `07:E38B` | `90 C6 08` | encoded | `08:C690` | `07:E38A` | Install selector zero. |
| `07:E3A6` | `E1 E4` | `07` | `07:E4E1` | `07:E3A5` | Jump to the same projectile request as the moving path. |
| `07:E3F2` | `90 C6 08` | encoded | `08:C690` | `07:E3F1` | Install selector eight. |
| `07:E400` | `00 A8 2A` | encoded | `2A:A800` | `07:E3FF` | Request a source effect. |
| `07:E406` | `1E 85 00` | encoded | `00:851E` | `07:E405` | Issue the control request. |
| `07:E417` | `02 DA 00` | encoded | `00:DA02` | `07:E416` | Integrate Y before returning. |
| `07:E41C` | `5C DB 00` | encoded | `00:DB5C` | `07:E41B` | Tail-call standard cleanup. |
| `07:E4E9` | `1C DB 00` | encoded | `00:DB1C` | `07:E4E8` | Ask the eight-slot projectile allocator for a free record. |
| `07:E503` | `D4 E2 08` | encoded | `08:E2D4` | `07:E502` | Copy only integer coordinates to the selected projectile. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Test inclusive overlap using both contact offsets. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | The first overlap enters response lookup immediately. |
| `08:DAFA` | `1E 85 00` | encoded | `00:851E` | `08:DAF9` | A separate request is specific to columns $19 and $1A. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | Issue the ordinary contact request. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Compute the contact position. |
| `08:E0F4` | `1E 85 00` | encoded | `00:851E` | `08:E0F3` | Issue a control request. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Try the type 1 pool. |
| `80:F7AF` | `68 F0 01` | encoded | `01:F068` | `80:F7AE` | Call the shared type 1 effect routine. |
| `01:F06D` | `F1 F0` | `01` | `01:F0F1` | `01:F06C` | Active records follow the separate movement path. |
| `01:F0C6` | `42 CB 08` | encoded | `08:CB42` | `01:F0C5` | Draw for the first table. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Draw for the second table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Normal traversal of eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Start at $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; Use byte registers for the occupancy test.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip inactive records.
80:D166   8   8   JSR $D1AA         ; Save integer positions before dispatch.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Switch traversal at the current D when the shared hold byte becomes nonzero.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by $40 with carry clear.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Stop below $1518.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted projectile traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318        ; Start at the same pool.
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; Force byte registers.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip inactive records.
80:D188   8   8   BPL $80:D18F      ; Positive records use the display-only check.
80:D18A   8   8   JSR $D1B4         ; Negative records execute their controller without a snapshot.
80:D18D   8   8   BRA $80:D197      ; Join the held stride.
```

### 80:D18F

Held display gate and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip held display when bit seven is clear.
80:D193   8   8   JSL $00D859       ; Recheck the admission gate on a previously marked record.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Resume normal iteration when the hold ends.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Advance by the same slot size.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Stop before $1518.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Snapshot and dispatch by local projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save integer Y.
80:D1B4  16   8   SEP #$20          ; The restricted negative branch enters here.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear only bit seven of +$0E, preserving other bits for the later weapon test.
80:D1BA   8   8   LDA $0A           ; Read the class in this pool.
80:D1BC   8   8   ASL A             ; Double the byte for a word offset.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Jump through the bank $80 table while retaining the traversal return address.
```

### 80:FAE3

Long call with a local return to the pool traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE3   8   8   JSL $02DD9F       ; The 24-bit target includes bank $02 and receives D at the current record.
80:FAE7   8   8   RTS               ; After RTL, unwind the bank-local caller with RTS.
```

### 02:DD9F

Four-state dispatch by raw even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
02:DD9F   8   8   LDX $01           ; Read current state with the caller byte X.
02:DDA1   8   8   JMP ($DDA4,X)     ; Skip four local words, including the duplicate entries for offsets four and six.
```

### 02:DDAC

Initialize receiver properties and sample motion before initial display.

```asm
; Source    M   X   Instruction       Interpretation
02:DDAC   8   8   LDA #$02
02:DDAE   8   8   STA $01           ; Enter state two.
02:DDB0   8   8   STA $12           ; Queue selector two.
02:DDB2   8   8   STA $27           ; Two low health units.
02:DDB4   8   8   LDA #$01
02:DDB6   8   8   STA $28           ; Response row one.
02:DDB8   8   8   LDA #$01
02:DDBA   8   8   STA $26           ; Set contact property one.
02:DDBC   8   8   REP #$20
02:DDBE  16   8   LDA #$DF2A
02:DDC1  16   8   STA $20           ; Store the bank-relative four-byte hitbox offset.
02:DDC3  16   8   JSL $08CB42       ; First random update retains word A through saved processor status.
02:DDC7  16   8   AND #$000E        ; Select an even byte offset from zero to fourteen.
02:DDCA  16   8   TAX
02:DDCB  16   8   LDA $EE38,X       ; Load signed horizontal speed using the normal data bank.
02:DDCE  16   8   CMP #$0100
02:DDD1  16   8   BMI $02:DDD6      ; A negative word difference keeps the candidate.
02:DDD3  16   8   LDA #$0100        ; Other values become positive $0100.
02:DDD6  16   8   STA $1A           ; Save the horizontal speed.
02:DDD8  16   8   JSL $08CB42       ; Make a second independent call to the same generator.
02:DDDC  16   8   AND #$000E
02:DDDF  16   8   TAX
02:DDE0  16   8   LDA $EE48,X       ; All eight candidates in this second table exceed the positive cap.
02:DDE3  16   8   CMP #$0100
02:DDE6  16   8   BMI $02:DDEB
02:DDE8  16   8   LDA #$0100        ; Every indexed result therefore becomes $0100.
02:DDEB  16   8   STA $1C           ; Save upward speed.
02:DDED  16   8   LDA #$0040
02:DDF0  16   8   STA $1E           ; The word write sets downward acceleration $40 and horizontal acceleration zero.
02:DDF2  16   8   SEP #$20
02:DDF4   8   8   LDA #$37
02:DDF6   8   8   STA $16           ; Use group $37.
02:DDF8   8   8   JSL $08CB42       ; Third random update, now with byte A.
02:DDFC   8   8   AND #$01
02:DDFE   8   8   INC A             ; Add one to the low bit for selector one or two.
02:DDFF   8   8   JSL $08C690       ; Install the selected script.
02:DE03   8   8   JML $00D859       ; Request display immediately, before any movement.
```

### 02:DE07

Check unsigned integer Y before active processing.

```asm
; Source    M   X   Instruction       Interpretation
02:DE07   8   8   REP #$20
02:DE09  16   8   LDA $08
02:DE0B  16   8   CMP #$0680        ; The lower cutoff is $0680, or 1664 pixels.
02:DE0E  16   8   SEP #$20
02:DE10   8   8   BCC $02:DE16      ; Only values strictly below it proceed.
02:DE12   8   8   JML $00DB67       ; Common retirement clears the leading words, flags and +$2C pair.
```

### 02:DE16

Move before limiting future velocity, then request a secondary effect and resolve hits.

```asm
; Source    M   X   Instruction       Interpretation
02:DE16   8   8   JSL $08C673       ; Tick the script countdown.
02:DE1A   8   8   JSL $00D919       ; Subtract both acceleration bytes and integrate before the local limit.
02:DE1E   8   8   REP #$20
02:DE20  16   8   LDA #$FE00
02:DE23  16   8   CMP $1C           ; Compare $FE00 minus the resulting upward velocity.
02:DE25  16   8   BMI $02:DE29      ; A negative difference skips the store.
02:DE27  16   8   STA $1C           ; At or below minus two pixels per call, store minus two after displacement.
02:DE29  16   8   SEP #$20
02:DE2B   8   8   JSR $DE50         ; Attempt the periodic type 1 spawn even if a later hit will retire this slot.
02:DE2E   8   8   JSL $08D79A       ; Test weapon records and apply the common response.
02:DE32   8   8   BEQ $02:DE41      ; Zero result keeps the projectile.
02:DE34   8   8   LDA $1F2F
02:DE37   8   8   CMP #$07          ; Compare the published weapon ID to seven.
02:DE39   8   8   BEQ $02:DE41      ; ID seven bypasses the removal path even after a nonzero result.
02:DE3B   8   8   JSL $08E0F0       ; Request the common impact effect.
02:DE3F   8   8   BRA $02:DE12      ; Reuse the Y-cutoff retirement path regardless of allocation success.
```

### 02:DE41

Display on odd clock values only during state two.

```asm
; Source    M   X   Instruction       Interpretation
02:DE41   8   8   LDA $09CC         ; Read the global clock, unrelated to the time since creation.
02:DE44   8   8   LSR A             ; Shift bit zero into carry.
02:DE45   8   8   BCC $02:DE4B      ; Even values skip the queue call.
02:DE47   8   8   JML $00D859       ; Odd values request display.
```

### 02:DE4B

Even active visit.

```asm
; Source    M   X   Instruction       Interpretation
02:DE4B   8   8   RTL               ; Return without a display call. Motion and contact already ran.
```

### 02:DE4C

Two other states alias this entry.

```asm
; Source    M   X   Instruction       Interpretation
02:DE4C   8   8   JML $00D859       ; Display directly without the cutoff, motion, contact or parity tests.
```

### 02:DE50

Use a global 32-tick phase for a secondary request.

```asm
; Source    M   X   Instruction       Interpretation
02:DE50   8   8   LDA $09CC
02:DE53   8   8   AND #$1F          ; Mask the low five clock bits.
02:DE55   8   8   BNE $02:DE80      ; Any nonzero result bypasses allocation.
02:DE57   8   8   JSL $00DA97       ; Search the separate type 1 pool, returning byte A and word indices.
```

### 02:DE5B

Create a type 1 ID $2B child only on allocator success.

```asm
; Source    M   X   Instruction       Interpretation
02:DE5B   8  16   BNE $02:DE7E      ; Exhaustion skips activation and the random draw.
02:DE5D   8  16   INC $0000,X       ; Activate an empty slot.
02:DE60   8  16   LDA #$2B
02:DE62   8  16   STA $000A,X       ; Select the separate type 1 ID $2B.
02:DE65   8  16   LDA $11
02:DE67   8  16   STA $0011,X       ; Copy the attribute byte.
02:DE6A   8  16   JSL $08CB42       ; Step the random state only after finding a slot.
02:DE6E   8  16   AND #$03
02:DE70   8  16   CLC
02:DE71   8  16   ADC #$60          ; Add $60 to the low two bits.
02:DE73   8  16   ORA #$80          ; Set the high flag.
02:DE75   8  16   STA $000B,X       ; Write a parameter in $E0..$E3.
```

### 02:DE78

Copy integer coordinates and restore widths.

```asm
; Source    M   X   Instruction       Interpretation
02:DE78   8  16   REP #$20          ; Switch A to word width for the copy.
02:DE7A  16  16   JSL $08E2D4       ; Write integer X and Y only. The fractions are not initialized here.
02:DE7E  16  16   SEP #$30          ; Both success and failure normalize register widths.
```

### 02:DE80

Return to the same contact check regardless of allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
02:DE80   8   8   RTS               ; The clock bypass reaches this RTS with byte registers.
```

### 08:E2D4

Shared integer position transfer with destination in X.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Write the source integer X to the allocated record.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Write the source integer Y. No fraction or parent link is copied.
08:E2DE  16  16   RTL
```

### 00:DB67

Retire the projectile without wiping velocities.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear status and state.
00:DB6B  16   8   STZ $02           ; Clear two subordinate state bytes.
00:DB6D  16   8   STZ $0E           ; Clear the marker and script flags.
00:DB6F  16   8   STZ $2C           ; Also clear the +$2C pair.
00:DB71  16   8   SEP #$20          ; Restore byte A.
00:DB73   8   8   RTL
```

### 00:D919

Subtract vertical and horizontal acceleration before the shared integrator.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Save caller status for the common tail.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Use only the unsigned byte at +$1E.
00:D922  16   8   SBC $1C           ; Compute acceleration minus upward speed.
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store the negated difference as upward speed.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Isolate the horizontal acceleration byte.
00:D930  16   8   SBC $1A           ; Subtract the old speed before negating.
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Write the new horizontal speed.
00:D938  16   8   BRA $00:D9B0      ; The shared $00:D9B0 tail adds signed horizontal velocity and subtracts signed upward velocity from the 24-bit positions. It restores the saved flags.
```

### 08:CB42

Advance the random state while preserving caller widths.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16   8   PHP               ; Save the incoming flags. This listing shows the word-A calls.
08:CB43  16   8   REP #$20
08:CB45  16   8   LDA $09D6         ; Read the current 16-bit state.
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6         ; Add the original to its double modulo 65536.
08:CB4D  16   8   XBA               ; Exchange the two bytes.
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Publish the high byte of the product.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6         ; Add the old low byte with carry clear.
08:CB57   8   8   STA $09D6         ; Store the next low byte.
08:CB5A   8   8   PLP               ; Restore the incoming widths. The byte-A selector call uses the same body.
```

### 08:CB5B

Return with the saved flags.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B  16   8   RTL               ; Shown after a word-A random draw.
```

### 80:D221

Resolve the upstream main-actor chain.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; Read the type 3 ID in byte mode.
80:D223   8   8   ASL A             ; Scale by the two-byte word size.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; ID $2E and ID $31 use different entries in this main table.
```

### 80:FD40

Placed actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD40   8   8   JSL $07E0A1       ; Invoke type 3 ID $2E.
80:FD44   8   8   RTS               ; Return to the main pass.
```

### 80:FD4F

Intermediate actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD4F   8   8   JSL $07E2F7       ; Invoke type 3 ID $31.
80:FD53   8   8   RTS               ; Return locally.
```

### 07:E0A1

Main ID $2E root.

```asm
; Source    M   X   Instruction       Interpretation
07:E0A1   8   8   LDX $01           ; Read primary offset.
07:E0A3   8   8   JMP ($E0A6,X)     ; Select setup, activity or retirement.
```

### 07:E12D

Producer threshold after its initial wait.

```asm
; Source    M   X   Instruction       Interpretation
07:E12D   8   8   REP #$20
07:E12F  16   8   LDA $09DD
07:E132  16   8   CMP #$0320        ; Compare player X against $0320.
07:E135  16   8   SEP #$20
07:E137   8   8   BCC $07:E13F      ; Below it, remain in setup.
07:E139   8   8   LDA #$02
07:E13B   8   8   STA $01           ; Request active mode.
07:E13D   8   8   STZ $02           ; Reset substate.
07:E13F   8   8   JML $00E26D       ; Continue through the shared source service.
```

### 07:E143

Source activity depends on player X.

```asm
; Source    M   X   Instruction       Interpretation
07:E143   8   8   REP #$20
07:E145  16   8   LDA $09DD
07:E148  16   8   CMP #$0490        ; Compare with $0490.
07:E14B  16   8   SEP #$20
07:E14D   8   8   BCC $07:E15A      ; Only the lower interval reaches the moving branch.
07:E14F   8   8   LDA #$04
07:E151   8   8   STA $01           ; Switch to retirement.
07:E153   8   8   STZ $02
07:E155   8   8   LDA #$40
07:E157   8   8   TRB $35           ; Clear bit six of the source flags.
07:E159   8   8   RTL
```

### 07:E15A

Call the active substate.

```asm
; Source    M   X   Instruction       Interpretation
07:E15A   8   8   LDX $02
07:E15C   8   8   JSR ($E166,X)     ; Use a two-word table.
07:E15F   8   8   JSR $E22A         ; Check the source player interaction.
07:E162   8   8   JML $00E26D       ; Enter the shared source service.
```

### 07:E16A

One attempt to construct a subtype-zero intermediate actor.

```asm
; Source    M   X   Instruction       Interpretation
07:E16A   8   8   LDA $09CC
07:E16D   8   8   AND #$3F
07:E16F   8   8   BNE $07:E181      ; Skip the optional control requests on most clock values.
07:E171   8   8   LDA #$71
07:E173   8   8   JSL $00851E       ; Issue the first control request.
07:E177   8   8   LDX #$01
07:E179   8   8   LDY #$02
07:E17B   8   8   LDA #$20
07:E17D   8   8   JSL $08DFB2       ; Invoke the source effect helper.
07:E181   8   8   JSL $00D957       ; Apply the source movement routine.
07:E185   8   8   REP #$20
07:E187  16   8   LDA #$0140
07:E18A  16   8   CMP $1C
07:E18C  16   8   BCS $07:E190      ; Skip the velocity write when current speed is at most $0140 unsigned.
07:E18E  16   8   STA $1C
07:E190  16   8   LDA #$0660
07:E193  16   8   CMP $08           ; Compare source integer Y with $0660.
07:E195  16   8   BCC $07:E1A2      ; Above that coordinate numerically the threshold has not been reached.
07:E197  16   8   STA $08           ; Snap to $0660.
07:E199  16   8   SEP #$20
07:E19B   8   8   LDA #$02
07:E19D   8   8   STA $02           ; Advance before the allocation attempt.
07:E19F   8   8   JMP $E265         ; Tail-call the subtype-zero constructor with the indexed JSR return still on stack.
```

### 07:E1A2

Source has not reached the threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:E1A2   8   8   SEP #$20
07:E1A4   8   8   JSR $E29E         ; Check the other periodic effect.
07:E1A7   8   8   JMP $E1F1         ; Continue the earlier movement path.
```

### 07:E265

Allocate from the main-actor pool.

```asm
; Source    M   X   Instruction       Interpretation
07:E265   8   8   JSL $00DAE5       ; The allocator returns byte A, word X and Z set on success.
```

### 07:E269

Establish the ID $31 back reference.

```asm
; Source    M   X   Instruction       Interpretation
07:E269   8  16   BNE $07:E27C      ; Failure skips all initialization with the source already advanced.
07:E26B   8  16   INC $0000,X       ; Activate the free slot.
07:E26E   8  16   LDA #$31
07:E270   8  16   STA $000A,X       ; Install ID $31.
07:E273   8  16   STZ $000B,X       ; Use parameter zero for the projectile emitter.
07:E276   8  16   REP #$20
07:E278  16  16   TDC               ; Capture source D.
07:E279  16  16   STA $000C,X       ; Store the source pointer in child +$0C.
07:E27C  16  16   SEP #$30          ; Restore byte widths.
07:E27E   8   8   RTS
```

### 07:E2F7

Choose the ID $31 variant.

```asm
; Source    M   X   Instruction       Interpretation
07:E2F7   8   8   LDA $0B
07:E2F9   8   8   BEQ $07:E2FE      ; Only parameter zero enters the emitter.
07:E2FB   8   8   JMP $E41F         ; Nonzero selects an independent companion path.
```

### 07:E2FE

Emitter primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:E2FE   8   8   LDX $01           ; Read primary offset.
07:E300   8   8   JMP ($E303,X)     ; Three local words, separate from the companion table.
```

### 07:E309

Initialize the intermediate emitter.

```asm
; Source    M   X   Instruction       Interpretation
07:E309   8   8   JSL $00DA22       ; Install main-actor defaults.
07:E30D   8   8   LDA #$02
07:E30F   8   8   STA $12
07:E311   8   8   STA $27
07:E313   8   8   LDA #$06
07:E315   8   8   STA $02           ; Start in substate six.
07:E317   8   8   LDA #$14
07:E319   8   8   STA $33           ; Seed twenty visits.
07:E31B   8   8   REP #$20
07:E31D  16   8   STZ $34
07:E31F  16   8   LDA #$0398
07:E322  16   8   STA $05           ; Integer X starts at $0398.
07:E324  16   8   LDA #$0670
07:E327  16   8   STA $08           ; Integer Y starts at $0670.
07:E329  16   8   LDA #$CDE2
07:E32C  16   8   STA $20           ; Set a separate emitter contact record.
07:E32E  16   8   SEP #$20
07:E330   8   8   LDA #$08
07:E332   8   8   STA $26
07:E334   8   8   LDA #$08
07:E336   8   8   JML $08C690       ; Tail-call script setup with selector eight.
```

### 07:E33A

Validate the source before every active emitter visit.

```asm
; Source    M   X   Instruction       Interpretation
07:E33A   8   8   JSR $E4C2         ; Read the source through the saved pointer.
07:E33D   8   8   BNE $07:E344      ; Nonzero admits the substate.
07:E33F   8   8   LDA #$04
07:E341   8   8   STA $01           ; Otherwise enter retirement.
07:E343   8   8   RTL
```

### 07:E344

Emitter substate dispatch and common tail.

```asm
; Source    M   X   Instruction       Interpretation
07:E344   8   8   LDX $02
07:E346   8   8   JSR ($E357,X)     ; Use one of five local words.
07:E349   8   8   INC $0E
07:E34B   8   8   JSL $08D752       ; Process contact.
07:E34F   8   8   JSL $08C673       ; Tick animation.
07:E353   8   8   JML $00D859       ; Submit to the display gate.
```

### 07:E361

Emitter attempts on the rising path.

```asm
; Source    M   X   Instruction       Interpretation
07:E361   8   8   JSL $00DA02       ; Integrate vertical position.
07:E365   8   8   REP #$20
07:E367  16   8   LDA #$0560
07:E36A  16   8   CMP $08
07:E36C  16   8   BCC $07:E378      ; If Y exceeds $0560 skip the transition.
07:E36E  16   8   STA $08           ; Clamp to the upper position.
07:E370  16   8   LDX #$02
07:E372  16   8   STX $02           ; Switch to the waiting substate.
07:E374  16   8   LDX #$B4
07:E376  16   8   STX $33           ; Seed 180 visits.
07:E378  16   8   SEP #$20
07:E37A   8   8   JSR $E4E1         ; Try the projectile even on the transition visit.
07:E37D   8   8   JMP $E467         ; Continue the emitter service.
```

### 07:E380

The upper wait continues to emit through the transition visit.

```asm
; Source    M   X   Instruction       Interpretation
07:E380   8   8   DEC $33           ; Decrement the wait once.
07:E382   8   8   BNE $07:E3A5      ; A nonzero result jumps straight to the emission tail.
07:E384   8   8   LDA #$04
07:E386   8   8   STA $02           ; Request descent.
07:E388   8   8   LDA #$00
07:E38A   8   8   JSL $08C690       ; Install selector zero.
07:E38E   8   8   REP #$20
07:E390  16   8   LDA #$FC00
07:E393  16   8   STA $1C           ; Set downward speed four.
07:E395  16   8   STZ $34
07:E397  16   8   SEP #$20
07:E399   8   8   REP #$10
07:E39B   8  16   LDX $1F53         ; Load the companion pointer.
07:E39E   8  16   LDA #$80
07:E3A0   8  16   STA $0033,X       ; Signal its +$33 byte.
07:E3A3   8  16   SEP #$10
07:E3A5   8   8   JMP $E4E1         ; Jump to the same projectile request as the moving path.
```

### 07:E3D1

Lower wait leads to preparation.

```asm
; Source    M   X   Instruction       Interpretation
07:E3D1   8   8   DEC $33
07:E3D3   8   8   BNE $07:E3E8      ; Keep waiting until the byte reaches zero.
07:E3D5   8   8   LDA #$08
07:E3D7   8   8   STA $02           ; Select substate eight.
07:E3D9   8   8   LDA #$09
07:E3DB   8   8   STA $33           ; Start a nine-visit countdown.
07:E3DD   8   8   REP #$20
07:E3DF  16   8   LDA #$0100
07:E3E2  16   8   STA $1C           ; Start upward speed one.
07:E3E4  16   8   STZ $34
07:E3E6  16   8   SEP #$20
07:E3E8   8   8   RTS
```

### 07:E3E9

Preparation returns to the emitting state.

```asm
; Source    M   X   Instruction       Interpretation
07:E3E9   8   8   DEC $33
07:E3EB   8   8   BNE $07:E416      ; While the timer remains nonzero, only integrate Y.
07:E3ED   8   8   STZ $02           ; Request substate zero for the next visit.
07:E3EF   8   8   LDA #$08
07:E3F1   8   8   JSL $08C690       ; Install selector eight.
07:E3F5   8   8   LDA #$08
07:E3F7   8   8   STA $1D           ; Set the high velocity byte to eight.
07:E3F9   8   8   LDA #$10
07:E3FB   8   8   TSB $11
07:E3FD   8   8   LDA #$03
07:E3FF   8   8   JSL $2AA800       ; Request a source effect.
07:E403   8   8   LDA #$72
07:E405   8   8   JSL $00851E       ; Issue the control request.
07:E409   8   8   REP #$10
07:E40B   8  16   LDX $1F53         ; Load the separate companion pointer.
07:E40E   8  16   LDA #$81
07:E410   8  16   STA $0033,X       ; Signal the companion.
07:E413   8  16   SEP #$10
07:E415   8   8   RTS
```

### 07:E416

Preparation movement without emission.

```asm
; Source    M   X   Instruction       Interpretation
07:E416   8   8   JSL $00DA02       ; Integrate Y before returning.
07:E41A   8   8   RTS
```

### 07:E41B

Retire the intermediate record.

```asm
; Source    M   X   Instruction       Interpretation
07:E41B   8   8   JML $00DB5C       ; Tail-call standard cleanup.
```

### 07:E4C2

Check the saved source pointer.

```asm
; Source    M   X   Instruction       Interpretation
07:E4C2   8   8   REP #$10
07:E4C4   8  16   LDX $0C           ; Read the word pointer from +$0C.
07:E4C6   8  16   LDA $0000,X
07:E4C9   8  16   BEQ $07:E4DE      ; Require a nonzero source status.
07:E4CB   8  16   LDA $000A,X
07:E4CE   8  16   CMP #$2E
07:E4D0   8  16   BNE $07:E4DE      ; Require type 3 ID $2E.
07:E4D2   8  16   LDA $0001,X
07:E4D5   8  16   CMP #$04
07:E4D7   8  16   BEQ $07:E4DE      ; State four invalidates the link.
07:E4D9   8  16   SEP #$10
07:E4DB   8   8   LDA #$01          ; Return nonzero on success.
07:E4DD   8   8   RTS
```

### 07:E4DE

Reject a missing, replaced or retiring source.

```asm
; Source    M   X   Instruction       Interpretation
07:E4DE   8  16   SEP #$12          ; Restore byte indices and set Z explicitly.
07:E4E0   8   8   RTS
```

### 07:E4E1

Gate projectile requests to even clock values.

```asm
; Source    M   X   Instruction       Interpretation
07:E4E1   8   8   LDA $09CC
07:E4E4   8   8   AND #$01          ; Mask the low bit.
07:E4E6   8   8   BNE $07:E508      ; Odd values return.
07:E4E8   8   8   JSL $00DB1C       ; Ask the eight-slot projectile allocator for a free record.
```

### 07:E4EC

Populate ID $0F without a persistent parent pointer.

```asm
; Source    M   X   Instruction       Interpretation
07:E4EC   8  16   BNE $07:E506      ; No slot skips all writes.
07:E4EE   8  16   INC $0000,X       ; Activate the selected slot.
07:E4F1   8  16   LDA #$0F
07:E4F3   8  16   STA $000A,X       ; Install projectile ID $0F.
07:E4F6   8  16   LDA $11
07:E4F8   8  16   STA $0011,X       ; Copy the emitter attribute byte.
07:E4FB   8  16   LDA $18
07:E4FD   8  16   STA $0018,X       ; Copy the other resource byte.
07:E500   8  16   REP #$20
07:E502  16  16   JSL $08E2D4       ; Copy only integer coordinates to the selected projectile.
07:E506  16  16   SEP #$30          ; Normalize widths after success or failure.
07:E508   8   8   RTS
```

### 00:DB1C

Allocate one of eight projectile records.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X       ; Test status and state as one word.
00:DB24  16  16   BEQ $00:DAFF      ; Zero returns through the common success stub.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop below $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns one with byte A and word X.
00:DB35   8  16   RTL
```

### 00:DAFF

Common free-slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z without changing the selected word index.
00:DB01   8  16   RTL
```

### 08:D79A

Inspect up to nine player weapons before returning the first overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Clear overflow and widen indices.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Clear the prior hit bit, retaining health.
08:D7A2   8  16   BEQ $08:D7D0      ; Zero health skips this scan.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Also skip when the receiver is inhibited.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require a nonzero marker.
08:D7AC   8  16   LDX #$10D8        ; Start at $10D8.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip unused weapon slots.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip inhibited weapons.
08:D7BB   8  16   JSL $08D865       ; Test inclusive overlap using both contact offsets.
08:D7BF   8  16   BCC $08:D7C4      ; No overlap advances to the next slot.
08:D7C1   8  16   JMP $DA9B         ; The first overlap enters response lookup immediately.
```

### 08:D7C4

Advance through weapons or return zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Add the $40 stride with cleared carry.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Stop before the first projectile slot at $1318.
08:D7D0  16  16   SEP #$30          ; Restore byte registers.
08:D7D2   8   8   LDA #$00          ; A zero result bypasses retirement.
08:D7D4   8   8   RTL
```

### 08:DA9B

Resolve the receiver row and publish the weapon column.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Save the intersecting weapon slot.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; Keep the low weapon ID byte.
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Column seven has an extra link operation.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X       ; For column seven store the receiver D into weapon +$38 before resolving damage.
08:DAB2  16  16   LDA $28           ; Read the receiver response row.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A             ; Double the row number.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Load a relative displacement. Row one reads $0066 at $06:F3A6.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the unscaled weapon column.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Publish it before processing the response.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default response one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Normal data bank $06 gives $F40A plus column. Column seven reads one.
08:DAD7   8  16   BPL $08:DAE7      ; The reviewed column-seven cell uses the numeric path.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Control bytes use a separate word directory.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38      ; Rejoin the common result tail.
```

### 08:DAE7

Apply a numeric response.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004         ; A zero cell clears the result.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E       ; A separate request is specific to columns $19 and $1A.
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the response from the receiver low health bits.
08:DB05   8  16   BMI $08:DB28      ; A negative or zero result is lethal.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27           ; Write surviving health.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; Issue the ordinary contact request.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Set weapon state eight.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Column $0F skips the weapon inhibit increment.
08:DB23   8  16   INC $0030,X       ; Increment weapon inhibition for other columns.
08:DB26   8  16   BRA $08:DB34      ; Join the common hit-bit write.
```

### 08:DB28

Publish lethal state and mark the receiver hit.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear health.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Lethal contact returns $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon state six.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Mark the receiver hit even on a surviving numeric response.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D
08:DB3D   8  16   LDY $001A,X       ; Read the weapon horizontal velocity to determine the direction bit.
08:DB40   8  16   BEQ $08:DB4B
08:DB42   8  16   BPL $08:DB54
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D
08:DB49   8  16   BRA $08:DB54      ; Continue to the common contact point.
```

### 08:DB4B

Zero horizontal velocity uses relative X.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05           ; Compare the weapon and receiver X words.
08:DB50   8  16   BCC $08:DB54
08:DB52   8  16   BRA $08:DB44      ; A weapon at or to the right sets the direction bit.
```

### 08:DB54

Restore the staged result after calculating contact coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004         ; Preserve the primary result on the stack.
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Compute the contact position.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Store contact X in the weapon.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Store contact Y.
08:DB70  16  16   SEP #$30          ; Restore byte registers.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40          ; A secondary flag can set overflow.
08:DB77   8   8   PLA               ; Pop the primary result last, defining the zero flag for $02:DE32.
08:DB78   8   8   RTL
```

### 08:E0F0

Request an impact before projectile removal.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP               ; Save processor status.
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Issue a control request.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Save projectile integer X.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Save integer Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Supply group eight and parameter five as a word.
08:E109  16   8   BRA $08:E0BF      ; Join the common effect allocation.
```

### 08:E0BF

Impact allocation does not gate retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Try the type 1 pool.
08:E0C7   8  16   BNE $08:E0EE      ; Failure skips all writes.
08:E0C9   8  16   INC $0000,X
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Write ID two.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Write group eight.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Write parameter five.
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy Y.
08:E0EE  16  16   PLP               ; Restore caller status on both outcomes.
```

### 08:E0EF

Return from the impact request.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; Caller still branches to cleanup.
```

### 80:D018

Separate type 1 dispatch for the periodic effect.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A           ; The small pool uses a separate ID.
80:D01A   8   8   ASL A             ; Double it for the word slot.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Select the type 1 bridge.
```

### 80:F7AE

Periodic child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7AE   8   8   JSL $01F068       ; Call the shared type 1 effect routine.
80:F7B2   8   8   RTS               ; Return to its traversal.
```

### 01:F068

Periodic child state check.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; Zero selects setup.
01:F06C   8   8   JMP $F0F1         ; Active records follow the separate movement path.
```

### 01:F06F

Compute the child record index.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Advance the child state.
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38        ; Start with the $EB38 base.
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F      ; ID $2B keeps that base.
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E           ; Save the offset.
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Keep only the low seven parameter bits.
01:F088  16  16   ASL A             ; Two shifts scale by the four-byte record size.
01:F089  16  16   ASL A
01:F08A  16  16   TAY               ; Use Y for the byte offset.
01:F08B  16  16   SEP #$20
```

### 01:F0BC

The same speed tables have different semantics in the child.

```asm
; Source    M   X   Instruction       Interpretation
01:F0BC  16  16   BIT $0A           ; Word BIT uses the parameter high bit at +$0B.
01:F0BE  16  16   BPL $01:F0DF      ; Clear skips velocity setup. This constructor always supplies a set bit.
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Set acceleration $30.
01:F0C5  16  16   JSL $08CB42       ; Draw for the first table.
01:F0C9  16  16   AND #$000E
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X
01:F0D0  16  16   STA $1A           ; Write horizontal speed without the projectile cap.
01:F0D2  16  16   JSL $08CB42       ; Draw for the second table.
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X
01:F0DD  16  16   STA $1C           ; Write uncapped upward speed.
01:F0DF  16  16   TDC               ; Continue the shared child setup.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/x2-event-review.md`
- `docs/parity/native-code/x2/x2-actor-hanged-reploid.md`
- `docs/parity/native-code/x2/x2-actor-scrambler.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`

## Open questions

- Static producer links do not demonstrate an observed spawn. Allocation failures, earlier slot contents, sibling lifetime, stage admission and exact clock alignment were not replayed. The states at offsets four and six are valid display-only entries but no writer for them was established here.
- The overlap service, contact-point calculation, auxiliary actor and alternative weapon effects are only followed where they affect the reviewed branch. A weapon can act on a retained receiver pointer outside this controller. No live duration or gameplay parity is implied.
