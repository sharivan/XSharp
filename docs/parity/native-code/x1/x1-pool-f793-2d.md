# X1 — First-form Sigma firing sequence and parent-linked projectile

The $80F793 projectile directory maps ID $2D to $88833C. This pool has no placement family. The creator is the $88C84F attack of type 3 ID $65, first-form Sigma, whose parameter-zero row is stage 12 index 1 at (128,176). The parent copies each positive sequence status into a projectile and stores its own direct-page base. The child tests the parent's masked health before every update, waits for its own status sign, then integrates signed fixed-point steps before checking contact and display bounds. Set $A1 sequence nine requests five shots on uninterrupted producer visits 32, 44, 56, 68 and 80, with status $80 on visit 101. The child's sequence twelve changes sign on update three, so its first displacement is update four. These counts include the initialization visit. The normal projectile pass precedes the parent pass, so a newly created shot first runs on a later sweep. XSharp already declares the offsets, hitbox, base damage and first marker timing. The shooting callbacks are empty and JediSigmaShot.OnSpawn only calls its base method.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile slot | +$00 | 1 | Activity byte. Success increments it from zero. | `80:D4AB`, `88:C874`, `82:83A5` |
| Projectile slot | +$01 | 1 | One-time initialization latch, zero then one. | `88:8348`, `88:834C`, `82:83A5` |
| Projectile slot | +$04 | 3 | X fraction then integer word at +$05. Motion adds the sign-extended step. | `88:C88C`, `82:8211`, `82:821E` |
| Projectile slot | +$07 | 3 | Y fraction then integer word at +$08. Motion subtracts the sign-extended step. | `88:C895`, `82:8227`, `82:823A` |
| Projectile slot | +$0A | 1 | ID $2D local to the $F793 table. | `88:C879`, `80:D4F9` |
| Projectile slot | +$0B | 1 | Angle parameter copied from the parent's positive status byte. | `88:C87E`, `88:836F`, `88:8379` |
| Projectile slot | +$0C | 2 | Address of the parent direct page in low WRAM. Indexed indirect read through this link tests owner health. | `88:C899`, `88:833E` |
| Projectile slot | +$0E | 1 | Display flags tested before and after the in-flight refresh. | `80:D4F7`, `84:9B09`, `82:80D6`, `82:80DD`, `88:83B5` |
| Parent or child | +$0F | 1 | Timing record status. Positive requests fire on the parent. Negative starts child motion or exits the parent action. | `84:8F44`, `88:C865`, `88:839B` |
| Projectile slot | +$11 | 1 | Bit six inherited from the parent and preserved by mask $29. It selects the velocity mirror. | `88:C885`, `88:8356`, `88:836A` |
| Parent or child | +$13 | 1 | Countdown decremented before loading a new timing record. | `84:8EEE`, `84:8F3E` |
| Parent or child | +$14 | 2 | Current offset into the timing records, initially selected through a relative word and later advanced by three. | `84:8EF8`, `84:8F34`, `84:8F38` |
| Parent or child | +$16 | 1 | Set number used to index the three-byte sequence directory. | `82:828D`, `88:8350`, `84:8F0E` |
| Projectile slot | +$18 | 1 | Cleared at initialization. | `88:8352` |
| Projectile slot | +$1A | 2 | Signed X speed in 8.8 units. For parameters one through five the rightward magnitudes are $04CC, $05A4, $0664, $0724 and $07C0. Leftward values are their negatives. | `88:8385`, `82:820F` |
| Projectile slot | +$1C | 2 | Upward-positive Y step. The five parameters yield $F99C, $FA5C, $FB34, $FC70 and $FE10 in either direction, all moving toward larger Y. | `88:838C`, `82:8225` |
| Projectile slot | +$20 | 2 | Short overlap descriptor $C3EB, read under DBR $86. The first four bytes give zero center offsets and half-extents four. | `88:8391` |
| Projectile slot | +$22 | 4 | Previous integer X and Y words in the ordinary sweep. | `80:D4ED`, `80:D4F1` |
| Projectile slot | +$26 | 1 | Base contact amount eight before the player-side reduction. | `88:8362`, `84:9D37`, `84:9DB1` |
| Projectile slot | +$27 | 1 | Local health or enable value initialized to eight, distinct from the linked health test. | `88:8360`, `84:9B05` |
| Projectile slot | +$28 | 1 | Contact control field cleared on setup. | `88:8368` |
| Projectile slot | +$30 | 1 | Set to one on the child's first update. | `88:8366` |
| Parent | +$01 | 1 | Main byte offset $0A selects the combat controller. | `88:C3B2`, `88:C6A0` |
| Parent | +$02 | 1 | Action byte offset. Four is the firing action, eight and fourteen are its alternate follow-ups. | `88:C6C6`, `88:CEEF`, `88:CF45` |
| Parent | +$03 | 1 | Latch for direction and sequence selection, cleared at action transition. | `88:C84F`, `88:C853`, `88:CEF1`, `88:CF47` |
| Parent | +$11 | 1 | Bit six set when player X is at or to the right of the parent. | `84:ACA0`, `84:ACB0`, `88:C881` |
| Parent | +$27 | 1 | Low seven bits control child survival. The high bit is ignored. | `88:C678`, `88:C688`, `88:833C`, `88:833E` |
| Parent | +$33 | 1 | Countdown used in setup and in the two timed follow-ups. | `88:C684`, `88:C68E`, `88:C8FA`, `88:CA24` |
| Parent | +$36 | 1 | Short descriptor offset cleared by the firing action. | `88:C85F`, `88:C6D7` |
| Parent | +$3D | 1 | Two predicate bits select a three-byte action weight row. | `88:CEF4`, `88:CF1A`, `88:CF26` |
| Bank $86 | $EE37 + 4*i | 4 | Two little-endian signed base words per direction. Both are doubled twice before use. | `88:8380`, `88:8387` |
| Bank $86 | $D7A9 + 3*i | 3 | Four rows. Read the final weight first, then the middle weight while retaining the remainder. | `88:CF2E`, `88:CF3A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7ED` | `D5 F8` | `80` | `80:F8D5` | `80:D4FD` | Projectile ID $2D. |
| `80:F9BD` | `C0 FB` | `80` | `80:FBC0` | `80:D55A` | Type 3 parent $65. |
| `88:C3B7` | `CB C3` | `88` | `88:C3CB` | `88:C3B4` | Entry. |
| `88:C3B9` | `F7 C3` | `88` | `88:C3F7` | `88:C3B4` | Preliminary sequence. |
| `88:C3BB` | `8B C4` | `88` | `88:C48B` | `88:C3B4` | Main offset four. |
| `88:C3BD` | `70 C5` | `88` | `88:C570` | `88:C3B4` | Main offset six. |
| `88:C3BF` | `8C C5` | `88` | `88:C58C` | `88:C3B4` | Preparatory states. |
| `88:C3C1` | `C0 C6` | `88` | `88:C6C0` | `88:C3B4` | Combat. |
| `88:C3C3` | `36 CA` | `88` | `88:CA36` | `88:C3B4` | Transition. |
| `88:C3C5` | `D1 CA` | `88` | `88:CAD1` | `88:C3B4` | Main offset fourteen. |
| `88:C3C7` | `C6 CB` | `88` | `88:CBC6` | `88:C3B4` | Second combat table. |
| `88:C3C9` | `30 CD` | `88` | `88:CD30` | `88:C3B4` | Main offset eighteen. |
| `88:C59B` | `67 C6` | `88` | `88:C667` | `88:C58E` | Restore health. |
| `88:C59D` | `8E C6` | `88` | `88:C68E` | `88:C58E` | Enter combat. |
| `88:C73D` | `4D C7` | `88` | `88:C74D` | `88:C6C8` | Action zero. |
| `88:C73F` | `E0 C7` | `88` | `88:C7E0` | `88:C6C8` | Action two. |
| `88:C741` | `4F C8` | `88` | `88:C84F` | `88:C6C8` | Fire $2D shots. |
| `88:C743` | `9F C8` | `88` | `88:C89F` | `88:C6C8` | Other projectile path. |
| `88:C745` | `EA C8` | `88` | `88:C8EA` | `88:C6C8` | Sixty-visit follow-up. |
| `88:C747` | `1F C9` | `88` | `88:C91F` | `88:C6C8` | Action ten. |
| `88:C749` | `AE C9` | `88` | `88:C9AE` | `88:C6C8` | Action twelve. |
| `88:C74B` | `14 CA` | `88` | `88:CA14` | `88:C6C8` | Forty-visit follow-up. |
| `80:F8D6` | `3C 83 88` | encoded | `88:833C` | `80:F8D5` | Assigned bridge operand. |
| `80:FBC1` | `B2 C3 88` | encoded | `88:C3B2` | `80:FBC0` | Parent bridge operand. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary sweep. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Restricted sweep. |
| `88:C46E` | `7D 82 82` | encoded | `82:827D` | `88:C46D` | Parent setup. |
| `88:C856` | `9B AC 84` | encoded | `84:AC9B` | `88:C855` | Choose direction. |
| `88:C85C` | `07 8F 84` | encoded | `84:8F07` | `88:C85B` | Start sequence nine. |
| `88:C862` | `EA 8E 84` | encoded | `84:8EEA` | `88:C861` | Advance before status test. |
| `88:C86F` | `58 83 82` | encoded | `82:8358` | `88:C86E` | Allocate a projectile. |
| `88:C86C` | `E1 CE` | `88` | `88:CEE1` | `88:C86B` | Select next action. |
| `88:8345` | `A3 83 82` | encoded | `82:83A3` | `88:8344` | Owner ended. |
| `88:835B` | `07 8F 84` | encoded | `84:8F07` | `88:835A` | Start sequence twelve. |
| `88:83A0` | `EA 8E 84` | encoded | `84:8EEA` | `88:839F` | Advance after status test. |
| `88:83A8` | `0A 82 82` | encoded | `82:820A` | `88:83A7` | Motion. |
| `88:83AC` | `03 9B 84` | encoded | `84:9B03` | `88:83AB` | Body contact. |
| `88:83B2` | `B4 80 82` | encoded | `82:80B4` | `88:83B1` | Display bounds. |
| `88:83BA` | `A3 83 82` | encoded | `82:83A3` | `88:83B9` | Release after motion. |
| `84:9B26` | `07 9D` | `84` | `84:9D07` | `84:9B25` | Player response. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Vehicle response. |
| `88:8381` | `37 EE` | `86` | `86:EE37` | `88:8380` | Absolute X-component base. X8 is four times the angular index. |
| `88:8388` | `39 EE` | `86` | `86:EE39` | `88:8387` | Absolute Y-component base at a two-byte displacement. |
| `88:838F` | `EB C3` | `86` | `86:C3EB` | `88:838E` | Short overlap descriptor installed in +$20. |
| `82:828B` | `E4 A5` | `86` | `86:A5E4` | `82:828A` | Base of two-byte actor set records. |
| `88:CF3B` | `A9 D7` | `86` | `86:D7A9` | `88:CF3A` | Absolute weight table base indexed by X. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Parent pass after projectiles. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Parent snapshot. |
| `88:9751` | `D3 82 82` | encoded | `82:82D3` | `88:9750` | Different pool using the same ID. |
| `88:C905` | `F4 CE` | `88` | `88:CEF4` | `88:C904` | Follow-up selector. |
| `88:CA33` | `F4 CE` | `88` | `88:CEF4` | `88:CA32` | Other follow-up selector. |
| `AF:A1E3` | `5B E6 AF` | encoded | `AF:E65B` | `84:8F1C` | Set $A1 directory entry. The low word and separate bank byte are read by $848F1C and $848F24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Set the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Boot selects DBR $86. The controller's absolute velocity reads depend on that bank.
```

### 80:D24D

Choose the projectile sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; The global mode selects one of two different starting addresses.
80:D250   8   8   BEQ $80:D257
80:D252   8   8   JSR $D4C0         ; Nonzero uses the wider restricted sweep.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Enter the ordinary sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; The normal pass begins at the same address as the allocator.
```

### 80:D4A3

Scan the eight projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD               ; Set D to each $40-byte record starting at $1428.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Nonzero activity dispatches through the position snapshot.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040
80:D4B8  16   8   CMP #$1628        ; The exclusive boundary is $1628.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Apply the restricted activity test.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This pass also visits the preceding eight records at $1228.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB
80:D4CC   8   8   BPL $80:D4D3      ; Only negative activity runs the controller, bypassing the previous-position copy.
80:D4CE   8   8   JSR $D4F3
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Handle display-only cases and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB
80:D4D7   8   8   JSL $8280B4       ; A positive active record with negative display flags can still reach this helper.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628        ; Use the same exclusive boundary.
80:D4E4  16   8   BCC $80:D4C5
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Preserve the two integer position words.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save X and Y for the ordinary update.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
```

### 80:D4F3

Index the hostile projectile table.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3  16   8   SEP #$20          ; Ordinary fallthrough arrives with A16 and restricted entry with A8. Both continue with A8.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear display bit seven before checking current state.
80:D4F9   8   8   LDA $0A           ; Double the ID in eight bits.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; $F793 plus $5A reads a bank $80 word at $F7ED.
```

### 80:F8D5

Enter the child through the assigned bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8D5   8   8   JSL $88833C       ; JSL uses all three address bytes.
80:F8D9   8   8   RTS               ; Return to the sweep's JSR.
```

### 80:D550

Index the independent type 3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The parent ID $65 gives $F8F3 plus $CA.
```

### 80:FBC0

Call the stage-placed parent.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $88C3B2       ; The stage row enters the parent here.
80:FBC4   8   8   RTS
```

### 88:C3B2

Use the parent's main byte offset.

```asm
; Source    M   X   Instruction       Interpretation
88:C3B2   8   8   LDX $01
88:C3B4   8   8   JMP ($C3B7,X)     ; At offset $0A the table supplies the combat controller.
```

### 88:C6C0

Run a parent action before computing the active descriptor.

```asm
; Source    M   X   Instruction       Interpretation
88:C6C0   8   8   LDA $34
88:C6C2   8   8   TSB $11
88:C6C4   8   8   STZ $30
88:C6C6   8   8   LDX $02
88:C6C8   8   8   JSR ($C73D,X)     ; Offset four selects the producer at $C84F.
88:C6CB   8   8   LDA #$12
88:C6CD   8   8   LDX $35
88:C6CF   8   8   BEQ $88:C6D3
88:C6D1   8   8   LDA #$05
88:C6D3   8   8   STA $28
88:C6D5   8   8   REP #$20
88:C6D7  16   8   LDA $36
88:C6D9  16   8   AND #$00FF
88:C6DC  16   8   CLC
88:C6DD  16   8   ADC #$D787        ; The updated low byte of +$36 offsets $D787 for this same update.
88:C6E0  16   8   STA $20
88:C6E2  16   8   SEP #$20
```

### 88:C84F

Begin or continue the firing action.

```asm
; Source    M   X   Instruction       Interpretation
88:C84F   8   8   LDA $03
88:C851   8   8   BNE $88:C861      ; A nonzero latch skips initialization.
88:C853   8   8   INC $03
88:C855   8   8   JSL $84AC9B       ; Choose direction once at the start.
88:C859   8   8   LDA #$09
88:C85B   8   8   JSL $848F07       ; Selector nine uses the displacement at $AFE66D to reach $AFE6DE. Positive statuses one through five each last a single visit.
88:C85F   8   8   STZ $36
88:C861   8   8   JSL $848EEA       ; Advance before testing, including on the setup call. The negative end marker first appears after 101 such advances.
88:C865   8   8   LDA $0F
88:C867   8   8   BEQ $88:C89E      ; Zero returns without attempting allocation.
88:C869   8   8   BPL $88:C86E      ; Positive triggers a shot. Negative jumps to a different action selector.
88:C86B   8   8   JMP $CEE1
```

### 88:C86E

Try to allocate and publish one projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:C86E   8   8   JSL $828358
88:C872   8   8   BNE $88:C89C      ; Failure skips every store and rejoins SEP at $C89C. No local retry or marker reset.
88:C874   8   8   INC $0000,X       ; The allocator returned X16. Increment the low activity byte.
88:C877   8   8   LDA #$2D
88:C879   8   8   STA $000A,X       ; This publication belongs to $1428. Another pool's ID $2D has a separate meaning.
88:C87C   8   8   LDA $0F
88:C87E   8   8   STA $000B,X       ; Copy the positive status as the child's angle parameter.
88:C881   8   8   LDA $11
88:C883   8   8   AND #$40
88:C885   8   8   STA $0011,X       ; Inherit only bit six.
```

### 88:C888

Supply coordinates and the owner address.

```asm
; Source    M   X   Instruction       Interpretation
88:C888   8  16   REP #$20
88:C88A  16  16   LDA $05
88:C88C  16  16   STA $0005,X       ; Copy the parent's integer X.
88:C88F  16  16   LDA $08
88:C891  16  16   SEC
88:C892  16  16   SBC #$0014
88:C895  16  16   STA $0008,X       ; Set integer Y twenty pixels above the parent. No fractional position write appears here.
88:C898  16  16   TDC
88:C899  16  16   STA $000C,X       ; TDC supplies the parent's base while X16 addresses the child.
88:C89C  16  16   SEP #$30          ; Restore both widths on success and exhaustion.
88:C89E   8   8   RTS
```

### 88:CEE1

End the firing action on a negative status.

```asm
; Source    M   X   Instruction       Interpretation
88:CEE1   8   8   JSL $849086
88:CEE5   8   8   AND #$0F
88:CEE7   8   8   CMP #$06          ; Compare the low nibble with six. The next LDA preserves carry.
88:CEE9   8   8   LDA #$0E
88:CEEB   8   8   BCC $88:CEEF      ; Below six selects offset $0E, otherwise eight.
88:CEED   8   8   LDA #$08
88:CEEF   8   8   STA $02
88:CEF1   8   8   STZ $03           ; Clear the one-time initialization latch.
88:CEF3   8   8   RTS
```

### 82:8358

Find the first free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428
82:835D  16  16   LDA $0000,X       ; Both leading bytes must be zero. The sweep itself tests only activity.
82:8360  16  16   BEQ $82:833B
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Search $1428 through $15E8 inclusive.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; On exhaustion A8 is one and X16 points to $1628.
82:8371   8  16   RTL
```

### 82:833B

Return a free address.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while leaving X wide.
82:833D   8  16   RTL
```

### 88:833C

Check the owner's health before every other operation.

```asm
; Source    M   X   Instruction       Interpretation
88:833C   8   8   LDY #$27
88:833E   8   8   LDA ($0C),Y       ; Indirect indexed read at the stored parent address plus $27.
88:8340   8   8   AND #$7F          ; Mask off the high bit. Remaining zero takes the immediate release tail.
88:8342   8   8   BNE $88:8348
88:8344   8   8   JML $8283A3
```

### 88:8348

Use the routine byte as a one-time latch.

```asm
; Source    M   X   Instruction       Interpretation
88:8348   8   8   LDA $01
88:834A   8   8   BNE $88:839B      ; Any nonzero value skips initialization.
88:834C   8   8   INC $01           ; A fresh record advances from zero to one, without a word table.
88:834E   8   8   LDA #$A1
88:8350   8   8   STA $16
88:8352   8   8   STZ $18
88:8354   8   8   LDA #$29
88:8356   8   8   TSB $11           ; Set bits $29 but retain the inherited direction bit.
88:8358   8   8   LDA #$0C
88:835A   8   8   JSL $848F07       ; Selector twelve uses $AFE673 to reach $AFE71D. Durations two and one precede the $80 status.
88:835E   8   8   LDA #$08
88:8360   8   8   STA $27           ; Local health and contact value start at eight.
88:8362   8   8   STA $26
88:8364   8   8   LDA #$01
88:8366   8   8   STA $30
88:8368   8   8   STZ $28
88:836A   8   8   LDA $11
88:836C   8   8   ASL A
88:836D   8   8   BMI $88:8376      ; ASL moves original direction bit six into the sign flag.
88:836F   8   8   LDA $0B
88:8371   8   8   CLC
88:8372   8   8   ADC #$12          ; Clear direction selects parameter plus eighteen.
88:8374   8   8   BRA $88:837B
```

### 88:8376

Mirror the direction index.

```asm
; Source    M   X   Instruction       Interpretation
88:8376   8   8   LDA #$0E
88:8378   8   8   SEC
88:8379   8   8   SBC $0B           ; Set direction selects fourteen minus parameter.
```

### 88:837B

Convert the index to two signed motion words.

```asm
; Source    M   X   Instruction       Interpretation
88:837B   8   8   ASL A
88:837C   8   8   ASL A
88:837D   8   8   TAX               ; Two byte shifts yield a four-byte stride with eight-bit wrap. There is no bounds clamp.
88:837E   8   8   REP #$20
88:8380  16   8   LDA $EE37,X       ; Horizontal base word at DBR $86, scaled by four in A16.
88:8383  16   8   ASL A
88:8384  16   8   ASL A
88:8385  16   8   STA $1A
88:8387  16   8   LDA $EE39,X       ; Second word is upward-positive vertical speed, also quadrupled.
88:838A  16   8   ASL A
88:838B  16   8   ASL A
88:838C  16   8   STA $1C
88:838E  16   8   LDA #$C3EB
88:8391  16   8   STA $20           ; Set the short descriptor to $C3EB.
88:8393  16   8   SEP #$20
88:8395   8   8   LDA #$33
88:8397   8   8   JSL $8088A2       ; Issue one control request with A equal to $33.
```

### 88:839B

Keep the projectile still while the status is nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
88:839B   8   8   LDA $0F
88:839D   8   8   BMI $88:83A7      ; Test the current sign before advancing the sequence. A newly negative status therefore waits until the next update.
88:839F   8   8   JSL $848EEA
88:83A3   8   8   JML $8280B4       ; This path transfers to display without checking its result.
```

### 88:83A7

Run the moving phase without further sequence advancement.

```asm
; Source    M   X   Instruction       Interpretation
88:83A7   8   8   JSL $82820A       ; Integrate both coordinates first.
88:83AB   8   8   JSL $849B03
88:83AF   8   8   BNE $88:83B9      ; Any nonzero contact result releases immediately and skips display.
88:83B1   8   8   JSL $8280B4       ; On zero contact update the display flags.
88:83B5   8   8   LDA $0E
88:83B7   8   8   BNE $88:83BD      ; Only a nonzero refreshed byte survives.
88:83B9   8   8   JML $8283A3       ; Common release tail for contact and failed display.
```

### 88:83BD

Retain the live projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:83BD   8   8   RTL               ; The next update starts with the owner check again.
```

### 82:83A3

Release by clearing four words.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Zero activity and latch in one store.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C           ; Clear the auxiliary word. No blanket reset of the link or fractional coordinates occurs here.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:AC9B

Choose the horizontal sign from player X.

```asm
; Source    M   X   Instruction       Interpretation
84:AC9B   8   8   PHP
84:AC9C   8   8   SEP #$20
84:AC9E   8   8   LDA #$40
84:ACA0   8   8   TRB $11           ; Clear direction before comparing.
84:ACA2   8   8   REP #$20
84:ACA4  16   8   LDA $0BAD
84:ACA7  16   8   SEC
84:ACA8  16   8   SBC $05           ; Player X minus actor X leaves carry set at equality and to the right.
84:ACAA  16   8   SEP #$20
84:ACAC   8   8   LDA #$00
84:ACAE   8   8   ROR A             ; Transfer carry through bit seven then shift it into bit six.
84:ACAF   8   8   LSR A
84:ACB0   8   8   TSB $11           ; The firing action samples facing once.
84:ACB2   8   8   PLP
```

### 84:8F07

Locate the first timing record of a requested sequence.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Retain the selector across lookup of the set directory.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the low word at $AFA000 plus three times the set number.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; The third byte supplies DBR for the relative table.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read a two-byte displacement at twice the selector.
84:8F36  16  16   ADC $14           ; Add the set base. Entry $AFA1E3 gives $AFE65B. Relative words $0083 and $00C2 select the records used here.
```

### 84:8EEA

Advance one timing counter.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement before testing for expiration.
84:8EF0   8   8   BNE $84:8F4F      ; With time remaining, leave the status unchanged.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Next control record is three bytes later.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonnegative status loads that record. The producer exits when a negative marker first appears.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)
84:8F05  16   8   BRA $84:8F38
```

### 84:8F38

Load the timing and status of a control record.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store the new table offset.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Length byte supplies the next predecrement timer.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; The second byte is the caller-visible status tested by both controllers.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Recover incoming width and condition flags.
```

### 82:820A

Apply both signed 8.8 steps to three-byte positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the horizontal word and propagate the carry through the high byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the vertical word. A negative value therefore increases screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Apply sign extension and the low-word borrow.
82:823A   8   8   STA $09
82:823C   8   8   PLP
```

### 84:9B03

Test the player route after motion.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero projectile health exits with a zero result.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; An empty display byte blocks contact before the current display refresh.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; Global inhibit skips both target paths.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Either player gate redirects to the vehicle branch.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8
84:9B1F   8  16   JSL $849C0E
84:9B23   8  16   BCC $84:9B3E      ; No overlap returns zero. The other branch transfers to the player response.
84:9B25   8  16   JMP $9D07
```

### 84:9B28

Handle the redirected Ride Armor attempt.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Require an active vehicle and clear +$30.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Test the vehicle without retrying the player on failure.
84:9B39   8  16   BCC $84:9B3E
84:9B3B   8  16   JMP $9D7E
```

### 84:9B3E

Return no contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; A zero outcome allows the projectile to refresh display and test survival.
84:9B42   8   8   RTL
```

### 84:9B79

Report no contact from the health gate.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Set Z with a zero accumulator.
84:9B7D   8   8   RTL
```

### 82:80B4

Evaluate the display window.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; X minus camera X plus $20 must be below $140 unsigned.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Y minus camera Y plus $10 must be below $100 unsigned.
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear display flags outside either bound. Only the moving phase checks this immediately.
82:80D8   8   8   RTL
```

### 82:80D9

Mark the in-window path.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set $81 before selecting the display list.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use the slot's display selector. This review stops at the indirect transfer.
```

### 88:C667

Increase the parent's masked health during setup.

```asm
; Source    M   X   Instruction       Interpretation
88:C667   8   8   LDA $0B9C
88:C66A   8   8   LSR A
88:C66B   8   8   BCC $88:C686      ; Only odd $0B9C advances the masked health.
88:C66D   8   8   LDA #$0C
88:C66F   8   8   JSL $8088CD
88:C673   8   8   LDA $27
88:C675   8   8   AND #$7F          ; Discard the high bit before incrementing.
88:C677   8   8   INC A
88:C678   8   8   STA $27
88:C67A   8   8   CMP #$20          ; At $20 move to offset $0C and start a thirty-visit delay.
88:C67C   8   8   BCC $88:C686
88:C67E   8   8   LDA #$0C
88:C680   8   8   STA $02
88:C682   8   8   LDA #$1E
88:C684   8   8   STA $33
88:C686   8   8   LDA #$80
88:C688   8   8   TSB $27           ; Set bit seven again. The projectile explicitly ignores it.
88:C68A   8   8   JML $8280B4
```

### 88:C68E

Enter the combat dispatcher after the delay.

```asm
; Source    M   X   Instruction       Interpretation
88:C68E   8   8   DEC $33
88:C690   8   8   BNE $88:C6BC      ; Only the zero countdown takes the transition.
88:C692   8   8   LDA #$2A
88:C694   8   8   JSL $8087A2
88:C698   8   8   LDA #$03
88:C69A   8   8   JSL $848F07
88:C69E   8   8   LDA #$0A
88:C6A0   8   8   STA $01           ; Set main offset $0A and clear the action and subordinate latch.
88:C6A2   8   8   STZ $02
88:C6A4   8   8   STZ $03
88:C6A6   8   8   STZ $2F
88:C6A8   8   8   STZ $35
88:C6AA   8   8   STZ $36
88:C6AC   8   8   STZ $30
88:C6AE   8   8   LDA $11
88:C6B0   8   8   AND #$0E
88:C6B2   8   8   STA $34
88:C6B4   8   8   LDA #$0A
88:C6B6   8   8   STA $26
88:C6B8   8   8   JSL $849FFE
88:C6BC   8   8   JML $8280B4
```

### 88:C8EA

Wait before choosing another attack.

```asm
; Source    M   X   Instruction       Interpretation
88:C8EA   8   8   LDA $03
88:C8EC   8   8   BNE $88:C8FC
88:C8EE   8   8   INC $03
88:C8F0   8   8   LDA #$08
88:C8F2   8   8   JSL $848F07       ; Offset eight initializes a sequence once.
88:C8F6   8   8   STZ $36
88:C8F8   8   8   LDA #$3C
88:C8FA   8   8   STA $33           ; The countdown starts at sixty.
88:C8FC   8   8   JSL $84AC9B
88:C900   8   8   DEC $33
88:C902   8   8   BNE $88:C907
88:C904   8   8   JMP $CEF4         ; Expiration transfers to the common selector.
```

### 88:CA14

Use the other post-shot delay.

```asm
; Source    M   X   Instruction       Interpretation
88:CA14   8   8   LDA $03
88:CA16   8   8   BNE $88:CA26
88:CA18   8   8   INC $03
88:CA1A   8   8   LDA #$03
88:CA1C   8   8   JSL $848F07
88:CA20   8   8   STZ $36
88:CA22   8   8   LDA #$28
88:CA24   8   8   STA $33           ; Offset fourteen starts at forty.
88:CA26   8   8   JSL $84AC9B
88:CA2A   8   8   JSL $848EEA
88:CA2E   8   8   DEC $33
88:CA30   8   8   BNE $88:CA35
88:CA32   8   8   JMP $CEF4         ; Expiration reaches the same action selector.
```

### 88:CA35

Continue waiting.

```asm
; Source    M   X   Instruction       Interpretation
88:CA35   8   8   RTS               ; A nonzero delay returns to parent processing.
```

### 88:CEF4

Check the left boundary before the weighted choice.

```asm
; Source    M   X   Instruction       Interpretation
88:CEF4   8   8   STZ $3D           ; Clear the two-bit situation index.
88:CEF6   8   8   REP #$20
88:CEF8  16   8   LDA $0BAD
88:CEFB  16   8   CMP #$0040
88:CEFE  16   8   BCS $88:CF09      ; Player X below $40 forces action two and bypasses firing.
88:CF00  16   8   SEP #$20
88:CF02   8   8   LDA #$02
88:CF04   8   8   STA $02
88:CF06   8   8   STZ $03           ; Reset the substate latch.
88:CF08   8   8   RTS
```

### 88:C447

Prepare the parent and its separate companion.

```asm
; Source    M   X   Instruction       Interpretation
88:C447   8   8   DEC $33
88:C449   8   8   BNE $88:C487
88:C44B   8   8   JSL $8282D3
88:C44F   8   8   BNE $88:C488      ; A failed companion search reaches the delay retry.
88:C451   8   8   INC $0000,X
88:C454   8   8   LDA #$3E
88:C456   8   8   STA $000A,X
88:C459   8   8   STX $0C           ; Save the companion pointer in the parent's own +$0C.
88:C45B   8   8   REP #$20
88:C45D  16   8   TDC
88:C45E  16   8   STA $000C,X
88:C461  16   8   LDA #$FFE0
88:C464  16   8   STA $08
88:C466  16   8   LDA #$00D0
88:C469  16   8   STA $05
88:C46B  16   8   SEP #$30
88:C46D   8   8   JSL $82827D       ; The parent is initialized through the actor directory. Its companion link is independent of the projectile link.
88:C471   8   8   LDA #$04
88:C473   8   8   STA $12
88:C475   8   8   LDA #$00
88:C477   8   8   JSL $848F07
88:C47B   8   8   LDA #$04
88:C47D   8   8   STA $01
88:C47F   8   8   STZ $02
88:C481   8   8   LDA #$2E
88:C483   8   8   JSL $8087A2
88:C487   8   8   RTL
```

### 88:C488

Defer parent setup when no companion slot exists.

```asm
; Source    M   X   Instruction       Interpretation
88:C488   8  16   INC $33           ; Increment the just-expired delay for a subsequent retry.
88:C48A   8  16   RTL
```

### 82:827D

Read the parent sequence set from the actor directory.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Subtract one from ID $65 then double, obtaining byte offset $C8.
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Under DBR $86, $86A6AC holds set $A1.
82:828D   8   8   STA $16           ; Store the result as the set selector for subsequent calls.
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 88:C58C

Use the parent preparatory substate.

```asm
; Source    M   X   Instruction       Interpretation
88:C58C   8   8   LDX $02
88:C58E   8   8   JMP ($C591,X)     ; The final two entries lead to the health fill and its concluding delay.
```

### 88:CF09

Select the action using distance, height and a random nibble.

```asm
; Source    M   X   Instruction       Interpretation
88:CF09  16   8   LDA $0BAD
88:CF0C  16   8   SEC
88:CF0D  16   8   SBC $05
88:CF0F  16   8   BCS $88:CF15
88:CF11  16   8   EOR #$FFFF
88:CF14  16   8   INC A
88:CF15  16   8   CMP #$0050        ; First flag is absolute horizontal separation at least $50.
88:CF18  16   8   SEP #$20
88:CF1A   8   8   ROL $3D
88:CF1C   8   8   REP #$20
88:CF1E  16   8   LDA #$00A8
88:CF21  16   8   CMP $0BB0
88:CF24  16   8   SEP #$20
88:CF26   8   8   ROL $3D           ; Append one if player Y is at most $A8. The row index ranges from zero to three.
88:CF28   8   8   LDA $3D
88:CF2A   8   8   ASL A
88:CF2B   8   8   ADC $3D
88:CF2D   8   8   CLC
88:CF2E   8   8   ADC #$02          ; Start at the last byte of the selected three-byte row.
88:CF30   8   8   TAX
88:CF31   8   8   LDY #$02
88:CF33   8   8   JSL $849086
88:CF37   8   8   AND #$0F
88:CF39   8   8   SEC
88:CF3A   8   8   SBC $D7A9,X       ; The first subtraction borrows for firing. At $86D7AB, $D7AE, $D7B1 and $D7B4 the thresholds are 8, 0, 9 and 2.
88:CF3D   8   8   BCC $88:CF43
88:CF3F   8   8   DEX
88:CF40   8   8   DEY
88:CF41   8   8   BNE $88:CF39
88:CF43   8   8   TYA               ; The remaining Y values two, one and zero select action four, two and zero after doubling.
88:CF44   8   8   ASL A
88:CF45   8   8   STA $02
88:CF47   8   8   STZ $03           ; Clear the one-time latch even when an action repeats.
88:CF49   8   8   RTS
```

### 84:9D23

Handle positive player damage after an accepted overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9D23   8  16   LDA $26
84:9D25   8  16   BEQ $84:9D79
84:9D27   8  16   BMI $84:9D79
84:9D29   8  16   INC $0BD8
84:9D2C   8  16   INC $0C32
84:9D2F   8  16   LDA #$0E
84:9D31   8  16   STA $0BAA
84:9D34   8  16   STZ $0BAB
84:9D37   8  16   LDA $26           ; The projectile supplies eight as the base amount.
84:9D39   8  16   STA $0000
84:9D3C   8  16   LDA $1F99
84:9D3F   8  16   BIT #$04
84:9D41   8  16   BEQ $84:9D4B
84:9D43   8  16   LSR $0000         ; When $1F99 bit two is set, halve with upward rounding, giving four here.
84:9D46   8  16   BCC $84:9D4B
84:9D48   8  16   INC $0000
84:9D4B   8  16   LDA $0BCF
84:9D4E   8  16   AND #$7F
84:9D50   8  16   SEC
84:9D51   8  16   SBC $0000         ; Subtract from the low seven health bits and clamp nonpositive results to zero.
84:9D54   8  16   STA $0BCF
84:9D57   8  16   BEQ $84:9D5B
84:9D59   8  16   BPL $84:9D66
84:9D5B   8  16   STZ $0BCF
84:9D5E   8  16   LDA #$0C
84:9D60   8  16   STA $0BAA
84:9D63   8  16   STZ $0BAB
84:9D66   8  16   LDA #$80
84:9D68   8  16   TSB $0BCF
84:9D6B   8  16   LDA #$00
84:9D6D   8  16   LDY $05
84:9D6F   8  16   CPY $0BAD
84:9D72   8  16   BCC $84:9D76
84:9D74   8  16   LDA #$40
84:9D76   8  16   STA $0C11
84:9D79   8  16   SEP #$10
84:9D7B   8   8   LDA #$01          ; Return one, causing the caller to release the shot.
84:9D7D   8   8   RTL
```

### 84:9D7E

Handle a Ride Armor hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9D7E   8  16   LDA $26
84:9D80   8  16   BMI $84:9DC5
84:9D82   8  16   INC $0E48         ; The accepted hit increments the vehicle gate.
84:9D85   8  16   LDA #$79
84:9D87   8  16   STA $0E3E
84:9D8A   8  16   LDA #$00
84:9D8C   8  16   LDY $05
84:9D8E   8  16   CPY $0E1D
84:9D91   8  16   BCC $84:9D95
84:9D93   8  16   LDA #$40
84:9D95   8  16   STA $0E4B
84:9D98   8  16   LDA $26
84:9D9A   8  16   CMP #$08
84:9D9C   8  16   BCC $84:9DA0
84:9D9E   8  16   LDA #$07          ; The cap at seven applies to the response value.
84:9DA0   8  16   BIT $0E4B
84:9DA3   8  16   BVC $84:9DA8
84:9DA5   8  16   EOR #$FF
84:9DA7   8  16   INC A
84:9DA8   8  16   STA $0E57
84:9DAB   8  16   LDA $0E3F
84:9DAE   8  16   AND #$7F
84:9DB0   8  16   SEC
84:9DB1   8  16   SBC $26           ; Subtract the original contact amount from masked vehicle health.
84:9DB3   8  16   STA $0E3F
84:9DB6   8  16   BPL $84:9DBB
84:9DB8   8  16   STZ $0E3F
84:9DBB   8  16   LDA #$80
84:9DBD   8  16   TSB $0E3F
84:9DC0   8  16   SEP #$10
84:9DC2   8   8   LDA #$01          ; A one result takes the same early release.
84:9DC4   8   8   RTL
```

### 80:D25A

Select the intervening type 0 sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264
80:D25F   8   8   JSR $D316         ; A separate pool runs between the projectile and enemy passes.
80:D262   8   8   BRA $80:D267
```

### 80:D264

Choose the type 3 parent sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4
80:D267   8   8   LDX $1F15         ; The parent's pass follows the projectile pass. A fresh child cannot update in that earlier pass.
80:D26A   8   8   BEQ $80:D271
80:D26C   8   8   JSR $D51D         ; Nonzero mode selects the restricted path.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Call the ordinary parent sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Type 3 handling includes the Sigma body.
```

### 80:D500

Scan ordinary type 3 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Dispatch active records after setting D.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; The fifteen $40-byte records end just before $1228.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save the parent position first.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Both integer words precede enemy directory lookup.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
```

### 88:C6E4

Process the parent response after its action.

```asm
; Source    M   X   Instruction       Interpretation
88:C6E4   8   8   LDA $0BCF
88:C6E7   8   8   AND #$7F
88:C6E9   8   8   BEQ $88:C722
88:C6EB   8   8   JSL $849B43       ; Parent weapon test runs after the shot attempt if player masked health is nonzero.
88:C6EF   8   8   BEQ $88:C722
88:C6F1   8   8   BPL $88:C718
88:C6F3   8   8   LDA #$0C
88:C6F5   8   8   STA $01           ; A negative response selects main offset twelve and clears both nested states.
88:C6F7   8   8   STZ $02
88:C6F9   8   8   STZ $03
88:C6FB   8   8   INC $0BD8
88:C6FE   8   8   INC $1F0C
88:C701   8   8   LDA #$0A
88:C703   8   8   JSL $848F07
88:C707   8   8   REP #$10
88:C709   8  16   LDY #$01E8
88:C70C   8  16   JSL $828011
88:C710   8  16   SEP #$10
88:C712   8   8   STZ $3D
88:C714   8   8   JML $8280B4
```

### 88:C718

Continue parent contact and display.

```asm
; Source    M   X   Instruction       Interpretation
88:C718   8   8   LDA #$3C
88:C71A   8   8   STA $35           ; A positive response loads sixty into the mask timer.
88:C71C   8   8   LDA #$13
88:C71E   8   8   JSL $8088A2
88:C722   8   8   LDA $35
88:C724   8   8   BEQ $88:C731
88:C726   8   8   DEC A
88:C727   8   8   STA $35
88:C729   8   8   AND #$03
88:C72B   8   8   BNE $88:C731
88:C72D   8   8   LDA #$0E
88:C72F   8   8   TRB $11
88:C731   8   8   JSL $849B03       ; Process parent contact independently of the projectile.
88:C735   8   8   LDA #$01
88:C737   8   8   STA $30
88:C739   8   8   JML $8280B4
```

### 88:9750

Disambiguate another ID $2D publication.

```asm
; Source    M   X   Instruction       Interpretation
88:9750   8   8   JSL $8282D3       ; This caller uses $8282D3, a different allocator from the firing action.
88:9754   8   8   BNE $88:9770
88:9756   8   8   INC $0000,X
88:9759   8   8   LDA #$2D
88:975B   8   8   STA $000A,X       ; The matching number is local to the other pool.
88:975E   8   8   STX $0000
88:9761   8   8   REP #$21
88:9763  16   8   LDA $08
88:9765  16   8   ADC #$FFE0
88:9768  16   8   STA $0008,X
88:976B  16   8   LDA $05
88:976D  16   8   STA $0005,X
88:9770  16   8   SEP #$30
88:9772   8   8   RTS
```

### 82:82D3

Verify the other pool's incompatible layout.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Its base is $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; The stride is $20 instead of the projectile stride $40.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

## Sources

- `docs/bosses/X1.md`
- `docs/parity/native-code/x1/x1-actor-slide-cannon.md`
- `docs/parity/native-code/x1/x1-actor-ray-trap.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigmaShot.cs`

## Open questions

- The placement row and decoded producer establish a static path. Exact attack selection, available slots, interruptions and child lifetimes in a live fight remain unmeasured.
- The parent link is an address without a generation check. The observed health test does not establish behavior after reassignment. Descriptor geometry and all external contact response paths remain separate from this review.
