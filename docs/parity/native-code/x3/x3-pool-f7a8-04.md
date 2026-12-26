# X3 — Saber wave $04 and linked follow-up $05

The X3 Saber blade can request a wave on a changed control byte with bit 6 set and $1FD1 bit 1 enabled. A failed attempt still consumes the change. The weapon pool has no stage-placement family. Its $04 and $05 bridges share one controller. For a surviving ordinary hit, the receiver sets weapon state $08, binds the target, and caches column $05 damage. State $08 increments ID $04 to $05 in place. From the first subsequent call, a 14-call wait precedes target checks. For directory $4F selector $10, the control pointer resolves through $3F:D432 to $3F:D4A1. Stepping only its duration and flag fields yields negative markers with bit 6 on calls 28, 43, 58 and 73 if the link survives. The fourth writes the request bit but clears the stored amount before the usual receiver update. This supports three damaging pulses on that path and a final submission before release.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile direct page, stride $40 | +$00 | 1 | A successful allocation writes one. Positive header values run in the ordinary pass. | `01:8E0D`, `80:DBA7`, `80:DBC9`, `02:D935` |
| Projectile direct page, stride $40 | +$01 | 1 | Even primary displacement. Offset $0A releases on the following dispatch. | `01:8E3A`, `01:8E4D`, `01:8EA1`, `01:8ED8`, `01:8F1F`, `01:8F48`, `01:8F60`, `04:CF4E`, `04:CF60`, `04:CFF1` |
| Projectile direct page, stride $40 | +$02 | 1 | Secondary displacement. Zero moves, two delays and four follows a target. | `01:8E90`, `01:8EA3`, `01:8EBA`, `01:8EBC`, `01:8F4A`, `01:8F62` |
| Projectile direct page, stride $40 | +$04 | 3 | X fraction then integer word. Only free motion integrates the fraction. Creation and following replace just the integer. | `01:8E2F`, `02:D7F6`, `02:D7FA`, `02:D806`, `02:D80E`, `01:8F0C` |
| Projectile direct page, stride $40 | +$07 | 3 | Y fraction then integer word. Parent and target supply only the integer. | `01:8E34`, `01:8F11` |
| Projectile direct page, stride $40 | +$0A | 1 | Weapon ID $04, incremented to $05 on the attachment path. Both IDs select the same handler. | `01:8E12`, `80:DBFF`, `01:8F44` |
| Projectile direct page, stride $40 | +$0E | 1 | Previous submission. The weapon pass removes bit 7 before the free-flight check. Linked motion checks the target separately. | `80:DBFD`, `01:8E9B`, `02:D939` |
| Projectile direct page, stride $40 | +$0F | 1 | Control flags. In linked mode bit 6 gates a target write. Bit 7 advances the four-event terminal countdown. | `01:8EE9`, `01:8F15` |
| Projectile direct page, stride $40 | +$11 | 1 | Inherited attributes. Bit 6 controls the initial sign. Linked terminal calls toggle it, setting bit 7 when two remain. | `01:8E17`, `01:8CA7`, `01:8F31`, `01:8F3E` |
| Projectile direct page, stride $40 | +$12 | 1 | Inherited submission selector. | `01:8E1C` |
| Projectile direct page, stride $40 | +$16 | 1 | Control directory $4F for setup. | `01:8E7E` |
| Projectile direct page, stride $40 | +$1A | 2 | Signed 8.8 horizontal velocity, magnitude $0800. | `01:8E6F`, `02:D7F8`, `02:D7FE` |
| Projectile direct page, stride $40 | +$20 | 2 | Hitbox word initialized to $B85F. The release tail leaves it intact. | `01:8E78` |
| Projectile direct page, stride $40 | +$22 | 4 | Previous integer X and Y saved before ordinary dispatch. | `80:DBF3`, `80:DBF7` |
| Projectile direct page, stride $40 | +$30 | 1 | Local contact state reset on setup and state six, incremented on attachment. | `01:8E4F`, `01:8E8E`, `01:8F50`, `04:CF57` |
| Projectile direct page, stride $40 | +$31 | 2 | Literal $E5EE placed during setup. | `01:8E66` |
| Projectile direct page, stride $40 | +$33 | 4 | Two words supplying optional child-effect coordinates. Distinct from target +$33. | `01:8F83`, `01:8F88`, `04:CFD2`, `04:CFD8` |
| Projectile direct page, stride $40 | +$37 | 1 | Delay from fourteen to zero, then remaining negative-marker count initialized to four. | `01:8E5D`, `01:8EB6`, `01:8EC0`, `01:8F19`, `01:8F4E` |
| Projectile direct page, stride $40 | +$38 | 2 | Address of the linked target. Reloaded around calls before indexed access. | `01:8EC5`, `01:8EE7`, `01:8EF1`, `04:CF9A` |
| Projectile direct page, stride $40 | +$3A | 1 | Wave-local byte reset even when a reused slot retained an old value. | `01:8E5F` |
| Saber blade | +$3A | 1 | Attempt count, incremented even on allocation failure. | `01:8D6A` |
| Saber blade | +$3B | 1 | Previous control byte compared and then replaced before checking the arm bit. | `01:8D56`, `01:8D58` |
| Low WRAM | $1FD1 | 1 | Arm upgrade gate, mask $02. | `01:8D60`, `01:8D63` |
| Low WRAM | $0A0D | 1 | Shared count incremented once by initialization and decremented on release. | `01:8E51`, `01:8F98` |
| Low WRAM | $0A55 | 1 | Second shared count, with the same lifetime. | `01:8E54`, `01:8F9B` |
| Linked target | +$00 | 1 | Require an occupied target. Recheck before the optional bit-6 write. | `01:8EC7`, `01:8EF3` |
| Linked target | +$0E | 1 | Last submitted state. Failure ends the attack before following or marking damage. | `01:8ED1` |
| Linked target | +$27 | 1 | Require a nonzero value. Set bit 6 for a pulse only while the target state is $0A. | `01:8ECC`, `01:8EFF`, `01:8F04`, `04:CF44`, `02:DE12`, `02:DE23` |
| Linked target | +$33 | 1 | Clear the stored amount when the terminal count reaches zero. The earlier link failure omits this write. | `01:8F23`, `04:CF81`, `02:DE21` |
| Linked target | +$28 | 1 | Receiver damage-row index. A word offset into DB:$E4A5 precedes column selection. | `04:CEEC`, `04:CEF1`, `04:CEF3` |
| Linked target | +$30 | 1 | Hurt countdown loaded with $44 on binding and reset to $20 after a surviving pulse. | `04:CF85`, `02:DE16`, `02:DE2B` |
| Linked target | +$01 | 1 | Hurt state $0A gates the bit-6 write. The receiver may instead enter state four on death. | `04:CF95`, `01:8EF8`, `02:DE5D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Normal entry with snapshot. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted entry without snapshot. |
| `80:F7B0` | `08 F8` | `80` | `80:F808` | `80:DC03` | Even byte index $08 selects ID $04. |
| `80:F7B2` | `0D F8` | `80` | `80:F80D` | `80:DC03` | Even byte index $0A selects ID $05. |
| `80:F809` | `3A 8E 01` | encoded | `01:8E3A` | `80:F808` | Long bridge for $04. |
| `80:F80E` | `3A 8E 01` | encoded | `01:8E3A` | `80:F80D` | Long bridge for $05. |
| `01:8E3F` | `4B 8E` | `01` | `01:8E4B` | `01:8E3C` | Primary offset $00 selects setup. |
| `01:8E41` | `90 8E` | `01` | `01:8E90` | `01:8E3C` | Primary offset $02 selects secondary dispatch. |
| `01:8E43` | `5E 8F` | `01` | `01:8F5E` | `01:8E3C` | Primary offset $04 selects retirement with effect. |
| `01:8E45` | `8E 8E` | `01` | `01:8E8E` | `01:8E3C` | Primary offset $06 selects reset and secondary dispatch. |
| `01:8E47` | `44 8F` | `01` | `01:8F44` | `01:8E3C` | Primary offset $08 selects ID increment and delay. |
| `01:8E49` | `98 8F` | `01` | `01:8F98` | `01:8E3C` | Primary offset $0A selects counter release. |
| `01:8E95` | `9B 8E` | `01` | `01:8E9B` | `01:8E92` | Secondary offset 0 selects free motion. |
| `01:8E97` | `B6 8E` | `01` | `01:8EB6` | `01:8E92` | Secondary offset 2 selects delay. |
| `01:8E99` | `C3 8E` | `01` | `01:8EC3` | `01:8E92` | Secondary offset 4 selects linked updates. |
| `01:8E6C` | `A4 8C 01` | encoded | `01:8CA4` | `01:8E6B` | Conditionally negate the step. |
| `01:8E83` | `67 B9 04` | encoded | `04:B967` | `01:8E82` | Initialize selector $0E. |
| `01:8E87` | `A2 BC 04` | encoded | `04:BCA2` | `01:8E86` | Process any pending change. |
| `01:8E8B` | `36 D6 02` | encoded | `02:D636` | `01:8E8A` | Initial refresh. |
| `01:8EA7` | `F3 D7 02` | encoded | `02:D7F3` | `01:8EA6` | Horizontal fixed-point step. |
| `01:8EAB` | `4A B9 04` | encoded | `04:B94A` | `01:8EAA` | Step before refresh. |
| `01:8EAF` | `A2 BC 04` | encoded | `04:BCA2` | `01:8EAE` | Apply changes. |
| `01:8EB3` | `36 D6 02` | encoded | `02:D636` | `01:8EB2` | Refresh after free motion. |
| `01:8EDE` | `4A B9 04` | encoded | `04:B94A` | `01:8EDD` | Advance in linked mode. |
| `01:8EE2` | `A2 BC 04` | encoded | `04:BCA2` | `01:8EE1` | Apply changes before checking the link flags. |
| `01:8F41` | `36 D6 02` | encoded | `02:D636` | `01:8F40` | Refresh while linked. |
| `01:8F55` | `67 B9 04` | encoded | `04:B967` | `01:8F54` | Initialize selector $10. |
| `01:8F59` | `A2 BC 04` | encoded | `04:BCA2` | `01:8F58` | Apply change before allocation. |
| `01:8F65` | `59 D8 02` | encoded | `02:D859` | `01:8F64` | Different pool for the optional effect. |
| `01:8F92` | `2F 87 00` | encoded | `00:872F` | `01:8F91` | Request on successful allocation. |
| `01:8F9F` | `33 D9 02` | encoded | `02:D933` | `01:8F9E` | Long release tail. |
| `01:8D68` | `07 8E` | `01` | `01:8E07` | `01:8D67` | Attempt the wave on a qualifying control change. |
| `01:8E08` | `C4 D8 02` | encoded | `02:D8C4` | `01:8E07` | Allocate a second weapon record. |
| `80:F7AC` | `FE F7` | `80` | `80:F7FE` | `80:DC03` | Blade ID $02, the wave producer. |
| `80:F7FF` | `C2 8C 01` | encoded | `01:8CC2` | `80:F7FE` | Blade entry through the same dispatch mechanism. |
| `01:8CC9` | `30 8D` | `01` | `01:8D30` | `01:8CC4` | Primary blade state two. |
| `04:CFE4` | `EC CF` | `04` | `04:CFEC` | `04:CF19` | Special response $80 masks to offset zero. |
| `04:CF20` | `A3 CF` | `04` | `04:CFA3` | `04:CF1F` | Special handler rejoin in the contact path. |
| `04:CFC9` | `81 D7 04` | encoded | `04:D781` | `04:CFC8` | Compute the contact coordinates. |
| `02:DE91` | `36 D6 02` | encoded | `02:D636` | `02:DE90` | Receiver submission refresh. |
| `04:CFE6` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Masked special response $82. No wave-specific assignment is assumed. |
| `04:CFE8` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Special response $84 uses the same alternate handler. |
| `04:CFEA` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Special response $86 also shares the alternate handler. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Normal pool traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20          ; Widen A before installing D.
```

### 80:DBA1

First or subsequent projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DBA1  16   8   LDA #$10D8        ; First direct page is $10D8.
80:DBA4  16   8   TCD               ; Both accumulator and indexes become bytes after setting D.
80:DBA5  16   8   SEP #$30
```

### 80:DBA7

Call on a nonzero header.

```asm
; Source    M   X   Instruction       Interpretation
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip an empty slot.
80:DBAB   8   8   JSR $DBEF         ; Use the entry that snapshots integer coordinates.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A nonzero $1F25 routes through the restricted loop control.
80:DBB3   8   8   REP #$21
```

### 80:DBB5

Advance the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; The record stride is $40.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Stop before $1318, yielding nine slots.
80:DBBE  16   8   SEP #$30
```

### 80:DBC0

Exit the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC0   8   8   RTS               ; Return with byte widths.
```

### 80:DBC1

Restricted pool traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20          ; Start from the same address.
```

### 80:DBC3

Select a record in the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD               ; Return here for each slot.
80:DBC7  16   8   SEP #$30
```

### 80:DBC9

Restrict updates by header sign.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip empty slots.
80:DBCD   8   8   BPL $80:DBD4      ; Positive headers may refresh without running the controller.
80:DBCF   8   8   JSR $DBF9         ; Negative headers skip the snapshot at $DBEF.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Positive-header refresh and pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Only refresh if +$0E still has bit 7 set.
80:DBD8   8   8   JSL $02D636
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Zero $1F25 selects the ordinary advance path.
80:DBE1   8   8   REP #$21
```

### 80:DBE3

Advance the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Same stride and exclusive bound.
80:DBEC  16   8   SEP #$30
```

### 80:DBEE

Return from the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEE   8   8   RTS               ; Both passes have the same pool extent.
```

### 80:DBEF

Save position on ordinary updates.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20          ; The restricted pass bypasses this REP.
```

### 80:DBF1

Snapshot integer X and Y.

```asm
; Source    M   X   Instruction       Interpretation
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Write the pre-update position into +$22 and +$24.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24
80:DBF9  16   8   SEP #$20          ; Restricted calls can arrive here with A already a byte.
```

### 80:DBFB

Common ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 without clearing the low seven visibility bits.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Double the ID for a program-bank word. This pool is independent of placement families.
```

### 80:F808

ID $04 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F808   8   8   JSL $018E3A       ; The first of two consecutive calls to the same handler.
80:F80C   8   8   RTS
```

### 80:F80D

ID $05 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F80D   8   8   JSL $018E3A       ; The distinct table word resolves to this second copy.
80:F811   8   8   RTS
```

### 01:8E3A

Primary state table.

```asm
; Source    M   X   Instruction       Interpretation
01:8E3A   8   8   LDX $01
01:8E3C   8   8   JMP ($8E3F,X)     ; Use the even byte displacement at +$01 directly. Six words follow.
```

### 01:8E4B

Initialize the record.

```asm
; Source    M   X   Instruction       Interpretation
01:8E4B   8   8   LDA #$02
01:8E4D   8   8   STA $01           ; Install primary state $02 without clearing +$02 here. The ordinary release path had cleared it.
01:8E4F   8   8   STZ $30
01:8E51   8   8   INC $0A0D         ; Increment the two shared byte counters once.
01:8E54   8   8   INC $0A55
01:8E57   8   8   LDA #$FF
01:8E59   8   8   STA $10           ; Only the low byte of +$10 is overwritten. Direction still comes from +$11 bit 6.
01:8E5B   8   8   STZ $18
01:8E5D   8   8   STZ $37
01:8E5F   8   8   STZ $3A
01:8E61   8   8   REP #$20
```

### 01:8E63

Set the horizontal step and constants.

```asm
; Source    M   X   Instruction       Interpretation
01:8E63  16   8   LDA #$E5EE
01:8E66  16   8   STA $31           ; Place $E5EE at +$31.
01:8E68  16   8   LDA #$F800
01:8E6B  16   8   JSL $018CA4       ; The sign helper returns $F800 or $0800, a signed 8.8 step of minus or plus eight.
01:8E6F  16   8   STA $1A
01:8E71  16   8   STZ $1C
01:8E73  16   8   STZ $1E
01:8E75  16   8   LDA #$B85F
01:8E78  16   8   STA $20           ; X3SaberSlotTests checks this hitbox word, retained through the release tail.
01:8E7A  16   8   SEP #$20
```

### 01:8E7C

Initialize control state and refresh.

```asm
; Source    M   X   Instruction       Interpretation
01:8E7C   8   8   LDA #$4F
01:8E7E   8   8   STA $16
01:8E80   8   8   LDA #$0E
01:8E82   8   8   JSL $04B967       ; Use selector $0E and directory $4F.
01:8E86   8   8   JSL $04BCA2       ; Consume any pending change before the position service.
01:8E8A   8   8   JML $02D636
```

### 01:8E8E

State $06 falls into the ordinary secondary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8E8E   8   8   STZ $30           ; This alternate entry clears +$30 first.
01:8E90   8   8   LDX $02
01:8E92   8   8   JMP ($8E95,X)     ; Both primary entries index three words by +$02. Values outside 0, 2 and 4 are unchecked.
```

### 01:8E9B

Unlinked update, visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
01:8E9B   8   8   LDA $0E
01:8E9D   8   8   BNE $01:8EA6      ; Surviving low bits permit motion. Otherwise set primary state $0A, reset +$02 and return.
01:8E9F   8   8   LDA #$0A
01:8EA1   8   8   STA $01
01:8EA3   8   8   STZ $02
01:8EA5   8   8   RTL
```

### 01:8EA6

Advance the free projectile.

```asm
; Source    M   X   Instruction       Interpretation
01:8EA6   8   8   JSL $02D7F3       ; Update fixed-point X only.
01:8EAA   8   8   JSL $04B94A       ; Step the control cursor, then process changes.
01:8EAE   8   8   JSL $04BCA2
01:8EB2   8   8   JML $02D636       ; Refresh visibility after movement.
```

### 01:8EB6

Delay before following the linked record.

```asm
; Source    M   X   Instruction       Interpretation
01:8EB6   8   8   DEC $37           ; Predecrement. From $0E the 14th admitted call changes +$02 from two to four.
01:8EB8   8   8   BNE $01:8EC2
01:8EBA   8   8   INC $02
01:8EBC   8   8   INC $02
01:8EBE   8   8   LDA #$04
01:8EC0   8   8   STA $37           ; Set +$37 to four but defer the first link check to the next call.
01:8EC2   8   8   RTL
```

### 01:8EC3

Widen the link index.

```asm
; Source    M   X   Instruction       Interpretation
01:8EC3   8   8   REP #$10          ; The linked address occupies two bytes.
```

### 01:8EC5

Require three live link fields.

```asm
; Source    M   X   Instruction       Interpretation
01:8EC5   8  16   LDX $38
01:8EC7   8  16   LDA $0000,X
01:8ECA   8  16   BEQ $01:8ED6      ; A zero header fails.
01:8ECC   8  16   LDA $0027,X
01:8ECF   8  16   BEQ $01:8ED6      ; A zero +$27 fails even when the header is active.
01:8ED1   8  16   LDA $000E,X
01:8ED4   8  16   BNE $01:8EDD      ; Require nonzero linked +$0E too.
```

### 01:8ED6

Schedule cleanup on a failed link.

```asm
; Source    M   X   Instruction       Interpretation
01:8ED6   8  16   LDA #$0A
01:8ED8   8  16   STA $01           ; Install state $0A without clearing the linked +$33. X remains wide on this return.
01:8EDA   8  16   STZ $02
01:8EDC   8  16   RTL
```

### 01:8EDD

Check the current control flags after the update.

```asm
; Source    M   X   Instruction       Interpretation
01:8EDD   8  16   JSL $04B94A       ; PHP and PLP in the two helpers preserve the incoming word index width while advancing the control cursor.
01:8EE1   8  16   JSL $04BCA2
01:8EE5   8  16   REP #$10
01:8EE7   8  16   LDX $38           ; Reload the 16-bit linked pointer.
01:8EE9   8  16   LDA $0F
01:8EEB   8  16   BIT #$40
01:8EED   8  16   BEQ $01:8F07      ; Skip the conditional link write when bit 6 is clear.
01:8EEF   8  16   REP #$10
```

### 01:8EF1

Optional write through the link.

```asm
; Source    M   X   Instruction       Interpretation
01:8EF1   8  16   LDX $38
01:8EF3   8  16   LDA $0000,X
01:8EF6   8  16   BEQ $01:8ED6      ; An empty linked header redirects to the failed-link exit.
01:8EF8   8  16   LDA $0001,X
01:8EFB   8  16   CMP #$0A
01:8EFD   8  16   BNE $01:8F07      ; Only a linked state of $0A receives the bit.
01:8EFF   8  16   LDA $0027,X
01:8F02   8  16   ORA #$40
01:8F04   8  16   STA $0027,X       ; OR bit 6 into linked +$27 without disturbing other bits.
01:8F07   8  16   REP #$20
```

### 01:8F09

Follow the linked position.

```asm
; Source    M   X   Instruction       Interpretation
01:8F09  16  16   LDA $0005,X
01:8F0C  16  16   STA $05           ; Copy integer X only.
01:8F0E  16  16   LDA $0008,X
01:8F11  16  16   STA $08           ; Copy integer Y only.
01:8F13  16  16   SEP #$20
```

### 01:8F15

Count negative control bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:8F15   8  16   LDA $0F
01:8F17   8  16   BPL $01:8F40      ; A clear sign bit skips the countdown and refreshes directly.
01:8F19   8  16   DEC $37
01:8F1B   8  16   BNE $01:8F28      ; Continue the attribute changes while the counter remains nonzero.
01:8F1D   8  16   LDA #$0A
01:8F1F   8  16   STA $01
01:8F21   8  16   STZ $02
01:8F23   8  16   STZ $0033,X       ; The last negative marker may already have set target +$27 bit 6. Clear target +$33 before the next ordinary receiver call, then still refresh.
01:8F26   8  16   BRA $01:8F40
```

### 01:8F28

Compare the remaining count with one.

```asm
; Source    M   X   Instruction       Interpretation
01:8F28   8  16   LDA $37
01:8F2A   8  16   DEC A
01:8F2B   8  16   BNE $01:8F35      ; A value of one takes the plain bit-6 toggle. Other values take a second comparison.
01:8F2D   8  16   LDA $11
01:8F2F   8  16   EOR #$40          ; Toggle local +$11 bit 6.
01:8F31   8  16   STA $11
01:8F33   8  16   BRA $01:8F40
```

### 01:8F35

Special case for two and shared refresh.

```asm
; Source    M   X   Instruction       Interpretation
01:8F35   8  16   DEC A
01:8F36   8  16   BNE $01:8F2D      ; Values other than two rejoin the plain toggle.
01:8F38   8  16   LDA $11
01:8F3A   8  16   EOR #$40
01:8F3C   8  16   ORA #$80          ; For two also force bit 7.
01:8F3E   8  16   STA $11
01:8F40   8  16   JML $02D636       ; The linked path enters the common service with a word index.
```

### 01:8F44

Primary state $08 changes the dispatch ID.

```asm
; Source    M   X   Instruction       Interpretation
01:8F44   8   8   INC $0A           ; ID $04 becomes $05. The code increments unconditionally without checking the incoming ID.
01:8F46   8   8   LDA #$02
01:8F48   8   8   STA $01
01:8F4A   8   8   STA $02           ; Return to primary state 2 and delayed substate 2.
01:8F4C   8   8   LDA #$0E
01:8F4E   8   8   STA $37           ; Arm fourteen calls.
01:8F50   8   8   INC $30
01:8F52   8   8   LDA #$10
01:8F54   8   8   JSL $04B967       ; Use selector $10 with the current directory $4F. The shared helper reads the packed pointer at $3F:80ED then a relative word at $3F:D452.
01:8F58   8   8   JSL $04BCA2
01:8F5C   8   8   BRA $01:8F64
```

### 01:8F5E

Primary state $04 also attempts an effect.

```asm
; Source    M   X   Instruction       Interpretation
01:8F5E   8   8   LDA #$0A
01:8F60   8   8   STA $01           ; Unlike the increment path this installs primary state $0A before allocation.
01:8F62   8   8   STZ $02
```

### 01:8F64

Allocate in the separate small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
01:8F64   8   8   JSL $02D859       ; The service returns with byte A and word X on either outcome.
```

### 01:8F68

Only a successful allocation creates a small effect.

```asm
; Source    M   X   Instruction       Interpretation
01:8F68   8  16   BNE $01:8F95      ; Failure skips all child writes and the later request. Prior state changes survive.
01:8F6A   8  16   LDA #$88
01:8F6C   8  16   STA $0000,X       ; Write a negative header $88.
01:8F6F   8  16   LDA #$10
01:8F71   8  16   STA $000A,X       ; ID $10 is local to the $1818 pool.
01:8F74   8  16   LDA #$02
01:8F76   8  16   STA $000B,X       ; Set child parameter two.
01:8F79   8  16   LDA $11
01:8F7B   8  16   STA $0011,X
01:8F7E   8  16   STZ $0018,X
01:8F81   8  16   REP #$20
```

### 01:8F83

Initialize child coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:8F83  16  16   LDA $33
01:8F85  16  16   STA $0005,X       ; Use +$33 and +$35 as word sources, independently of the current projectile coordinates.
01:8F88  16  16   LDA $35
01:8F8A  16  16   STA $0008,X
01:8F8D  16  16   SEP #$10
```

### 01:8F8F

Issue an additional request only after success.

```asm
; Source    M   X   Instruction       Interpretation
01:8F8F  16   8   LDY #$24
01:8F91  16   8   JSL $00872F       ; Y = $24. This callee restores byte widths.
```

### 01:8F95

Return after the optional effect.

```asm
; Source    M   X   Instruction       Interpretation
01:8F95   8   8   SEP #$20          ; On allocation failure X remains wide. On success the request path returns with byte indexes.
01:8F97   8   8   RTL
```

### 01:8F98

Primary state $0A balances the counters and frees the record.

```asm
; Source    M   X   Instruction       Interpretation
01:8F98   8   8   DEC $0A0D         ; Decrement each counter once on this state.
01:8F9B   8   8   DEC $0A55
01:8F9E   8   8   JML $02D933       ; Clear the local header and additional words via the long tail.
```

### 01:8D54

Saber producer tests an edge before allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:8D54   8   8   LDA $0F
01:8D56   8   8   CMP $3B
01:8D58   8   8   STA $3B           ; Save the current control byte without changing the CMP result.
01:8D5A   8   8   BEQ $01:8D6C      ; Identical bytes do not trigger an attempt.
01:8D5C   8   8   BIT #$40
01:8D5E   8   8   BEQ $01:8D6C      ; Require bit 6 of the new byte. A change to any bit can satisfy the earlier comparison.
01:8D60   8   8   LDA $1FD1
01:8D63   8   8   BIT #$02
01:8D65   8   8   BEQ $01:8D6C      ; Also require bit 1 in $1FD1.
01:8D67   8   8   JSR $8E07
01:8D6A   8   8   INC $3A           ; Increment the parent attempt count even after a failed allocation.
01:8D6C   8   8   LDA $0B
```

### 01:8E07

Allocate from the same projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
01:8E07   8   8   JSL $02D8C4       ; The allocator forces word registers internally and returns byte A with word X.
```

### 01:8E0B

Initialize a child only when Z is set.

```asm
; Source    M   X   Instruction       Interpretation
01:8E0B   8  16   BNE $01:8E37      ; Failure skips every child write.
01:8E0D   8  16   INC $0000,X       ; A successful zero header becomes one.
01:8E10   8  16   LDA #$04
01:8E12   8  16   STA $000A,X       ; Child ID $04 selects $80:F808.
01:8E15   8  16   LDA $11
01:8E17   8  16   STA $0011,X       ; Inherit attributes and the list selector.
01:8E1A   8  16   LDA $12
01:8E1C   8  16   STA $0012,X
01:8E1F   8  16   REP #$20
```

### 01:8E21

Offset the parent position before returning.

```asm
; Source    M   X   Instruction       Interpretation
01:8E21  16  16   LDA #$FFE0
01:8E24  16  16   BIT $10
01:8E26  16  16   BVC $01:8E2C      ; BIT on the +$10 word tests bit 6 of +$11 via V. If clear keep -32, else negate it to +32.
01:8E28  16  16   EOR #$FFFF
01:8E2B  16  16   INC A
01:8E2C  16  16   CLC
01:8E2D  16  16   ADC $05           ; Use the existing parent integer X, before the later position copy.
01:8E2F  16  16   STA $0005,X
01:8E32  16  16   LDA $08
01:8E34  16  16   STA $0008,X       ; Integer Y is inherited without a displacement.
01:8E37  16  16   SEP #$30          ; Failure also arrives here with byte A. Both paths restore byte widths.
```

### 01:8E39

Return to the producer.

```asm
; Source    M   X   Instruction       Interpretation
01:8E39   8   8   RTS               ; The producer increments +$3A regardless of Z.
```

### 02:D8C4

Allocate a weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30          ; Force both widths to words.
```

### 02:D8C6

Scan the nine records in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C6  16  16   LDX #$10D8
02:D8C9  16  16   LDA $0000,X       ; Read a header word, including +$01.
02:D8CC  16  16   BEQ $02:D8C1      ; The first zero word succeeds, leaving X on this slot.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318
02:D8D7  16  16   BCC $02:D8C9      ; Stride $40, stop before $1318.
02:D8D9  16  16   SEP #$20
```

### 02:D8DB

No weapon slot available.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DB   8  16   LDA #$01          ; Set A to one and clear Z.
02:D8DD   8  16   RTL
```

### 02:D8C1

Shared success return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set byte A and Z together. Neither allocator claims the record itself.
```

### 02:D8C3

Return a word address.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C3   8  16   RTL               ; X is still 16 bits.
```

### 02:D859

Allocate the separate effect.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30          ; Called from +$01 states 4 and 8.
```

### 02:D85B

Search forty small records.

```asm
; Source    M   X   Instruction       Interpretation
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A free header jumps to the same Z-set return.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; This pool starts at $1818 with stride $20 and ends before $1D18.
02:D86E  16  16   SEP #$20
```

### 02:D870

No small slot available.

```asm
; Source    M   X   Instruction       Interpretation
02:D870   8  16   LDA #$01          ; A = 1, Z clear. The projectile state has already changed.
02:D872   8  16   RTL
```

### 01:8CA4

Preserve caller status for the sign adjustment.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP
01:8CA5  16   8   REP #$20          ; Use word A even if called with different widths.
```

### 01:8CA7

Select a signed horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA7  16   8   BIT $10
01:8CA9  16   8   BVC $01:8CB1      ; When +$11 bit 6 is clear, retain the input word. Otherwise use two’s complement.
01:8CAB  16   8   EOR #$FFFF
01:8CAE  16   8   INC A
01:8CAF  16   8   PLP               ; Restore widths before RTL.
```

### 01:8CB0

Negated return.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; The wave caller receives $0800.
```

### 01:8CB1

Unchanged return path.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Preserve the original $F800.
```

### 01:8CB2

Unchanged long return.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; Return to the word store.
```

### 02:D7F3

Preserve status for sign-extended fixed-point motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21          ; Clear carry and widen A.
```

### 02:D7F6

Add the low 16 bits of position and step.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; The low word begins with the fraction at +$04. Keep carry into the high byte.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
```

### 02:D7FE

Nonnegative extension.

```asm
; Source    M   X   Instruction       Interpretation
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; Test the high step byte without clobbering carry.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Add only the carry to the high position byte.
02:D806   8   8   STA $06
02:D808   8   8   PLP
```

### 02:D809

Return after adding a nonnegative step.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; The entry status has been restored.
```

### 02:D80A

Negative extension.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add $FF plus carry to the high position byte.
02:D80E   8   8   STA $06
02:D810   8   8   PLP
```

### 02:D811

Return after adding a negative step.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; No Y displacement is applied by this helper.
```

### 02:D933

Release the weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Widen A for word clears.
```

### 02:D935

Clear the header and three additional words.

```asm
; Source    M   X   Instruction       Interpretation
02:D935  16   8   STZ $00           ; Clear +$00 and +$01.
02:D937  16   8   STZ $02           ; Reset the secondary state with +$03.
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C           ; Also clear +$2C and +$2D before returning.
02:D93D  16   8   SEP #$20
```

### 02:D93F

Return through the bridge.

```asm
; Source    M   X   Instruction       Interpretation
02:D93F   8   8   RTL               ; The long return resumes at the bridge RTS.
```

### 80:F7FE

Blade bridge preceding the wave IDs.

```asm
; Source    M   X   Instruction       Interpretation
80:F7FE   8   8   JSL $018CC2       ; ID $02 reaches the producing blade, separate from the two wave bridges.
80:F802   8   8   RTS
```

### 01:8CC2

Blade primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8CC2   8   8   LDX $01
01:8CC4   8   8   JMP ($8CC7,X)     ; Active state two enters the gate for the wave request.
```

### 01:8D30

Check the blade owner and old terminal before attempting the wave.

```asm
; Source    M   X   Instruction       Interpretation
01:8D30   8   8   LDA $0B
01:8D32   8   8   BMI $01:8D4A      ; Negative +$0B bypasses the player action check.
01:8D34   8   8   LDA $09DA
01:8D37   8   8   CMP #$5C
01:8D39   8   8   BEQ $01:8D4A
01:8D3B   8   8   CMP #$5E
01:8D3D   8   8   BNE $01:8DAD      ; Otherwise require $5C or $5E. The $5E path then refreshes facing.
01:8D3F   8   8   LDA #$40
01:8D41   8   8   TRB $11
01:8D43   8   8   LDA $09E9
01:8D46   8   8   AND #$40
01:8D48   8   8   TSB $11
01:8D4A   8   8   LDA $0F
01:8D4C   8   8   BPL $01:8D54
01:8D4E   8   8   LDA $13
01:8D50   8   8   CMP #$01
01:8D52   8   8   BEQ $01:8DAD      ; A negative control with only one tick left retires the blade before the wave test.
```

### 01:8D6E

Advance the blade after the attempt.

```asm
; Source    M   X   Instruction       Interpretation
01:8D6E   8   8   BMI $01:8D84      ; Negative parameter bypasses the selector comparison.
01:8D70   8   8   LDA $1F44
01:8D73   8   8   CMP $3C
01:8D75   8   8   BEQ $01:8D84      ; No change jumps straight to the cursor update.
01:8D77   8   8   STA $3C
01:8D79   8   8   LDA $0F
01:8D7B   8   8   AND #$0F
01:8D7D   8   8   CLC
01:8D7E   8   8   ADC $3C
01:8D80   8   8   JSL $04B967
01:8D84   8   8   JSL $04B94A
01:8D88   8   8   JSL $04BCA2
01:8D8C   8   8   JSR $8DC2         ; Update the parent contact state after advancing.
01:8D8F   8   8   REP #$30
```

### 01:8D91

Select the first owner.

```asm
; Source    M   X   Instruction       Interpretation
01:8D91  16  16   LDA $0A
01:8D93  16  16   BMI $01:8D9A      ; Word sign is the high bit of +$0B. This selects the alternate owner when set.
01:8D95  16  16   LDX #$09D8
01:8D98  16  16   BRA $01:8D9D
```

### 01:8D9A

Refresh the parent position after wave allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:8D9A  16  16   LDX #$0CC8
01:8D9D  16  16   LDA $0005,X       ; Both owners converge on the integer position copy.
01:8DA0  16  16   STA $05           ; The wave already used the previous X.
01:8DA2  16  16   LDA $0008,X
01:8DA5  16  16   STA $08           ; Only the integer Y word is replaced.
01:8DA7  16  16   SEP #$30
```

### 01:8DA9

Refresh the blade.

```asm
; Source    M   X   Instruction       Interpretation
01:8DA9   8   8   JML $02D636       ; The new parent position becomes available after this call.
```

### 01:8DAD

Reject an expired blade.

```asm
; Source    M   X   Instruction       Interpretation
01:8DAD   8   8   LDA #$0A
01:8DAF   8   8   STA $01           ; Select cleanup, skipping the wave gate.
01:8DB1   8   8   STA $30
01:8DB3   8   8   RTL
```

### 04:CEDC

Common receiver path with D on the target and X on the weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Clear target +$33 before interpreting resistance.
04:CEDE   8  16   REP #$20
```

### 04:CEE0

Use a row offset plus the weapon column.

```asm
; Source    M   X   Instruction       Interpretation
04:CEE0  16  16   STX $1F30
04:CEE3  16  16   LDA $000A,X       ; Mask the weapon index to one byte.
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A             ; Double the target +$28 row index.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Read a relative word at DB:$E4A5 and add the weapon column to obtain Y.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
```

### 04:CEFD

Handle high-bit response codes separately.

```asm
; Source    M   X   Instruction       Interpretation
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; The response byte is read at DB:$E4A5 plus Y.
04:CF11   8  16   BPL $04:CF22      ; A nonnegative entry goes to ordinary subtraction.
04:CF13   8  16   STX $0000
04:CF16   8  16   AND #$7F
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Mask off bit 7 and index words directly. $80 selects the first handler.
04:CF1C   8  16   LDX $0000
04:CF1F   8  16   JMP $CFA3         ; Rejoin the position path without subtracting ordinary damage.
```

### 04:CF22

Ordinary response prelude.

```asm
; Source    M   X   Instruction       Interpretation
04:CF22   8  16   BNE $04:CF27
04:CF24   8  16   STZ $0004         ; A zero response clears the scratch result before continuing.
04:CF27   8  16   LDA $1F2F
04:CF2A   8  16   CMP #$19
04:CF2C   8  16   BEQ $04:CF32
04:CF2E   8  16   CMP #$1A
04:CF30   8  16   BNE $04:CF38      ; Wave $04 bypasses the request reserved for $19 and $1A.
04:CF32   8  16   LDA #$34
04:CF34   8  16   JSL $018000
```

### 04:CF38

Ordinary hit on a surviving target.

```asm
; Source    M   X   Instruction       Interpretation
04:CF38   8  16   LDA $27
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y
04:CF40   8  16   BMI $04:CF5C      ; Negative or zero remaining HP branches to the lethal path.
04:CF42   8  16   BEQ $04:CF5C
04:CF44   8  16   STA $27
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; Assign weapon state eight, then reset both substate bytes.
04:CF51   8  16   STZ $0002,X
04:CF54   8  16   STZ $0003,X
04:CF57   8  16   INC $0030,X       ; Increment the weapon contact byte here, before the wave state also increments it.
04:CF5A   8  16   BRA $04:CF6A
```

### 04:CF5C

Lethal response.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Weapon state six returns to secondary dispatch after clearing its local contact byte. This branch skips target binding.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004
04:CF68   8  16   BRA $04:CF9F
```

### 04:CF6A

Check the current weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
04:CF6A   8  16   LDA $000A,X
04:CF6D   8  16   CMP #$04
04:CF6F   8  16   BEQ $04:CF7B      ; A surviving hit by $04 has a dedicated continuation.
04:CF71   8  16   CMP #$17
04:CF73   8  16   BEQ $04:CF89
04:CF75   8  16   CMP #$0E
04:CF77   8  16   BNE $04:CF9F      ; Other columns outside $17 and $0E bypass these links.
04:CF79   8  16   BRA $04:CF89
```

### 04:CF7B

Initialize the stored damage for the attachment.

```asm
; Source    M   X   Instruction       Interpretation
04:CF7B   8  16   SEP #$20
04:CF7D   8  16   INY               ; From column four move to the adjoining column five in the same row.
04:CF7E   8  16   LDA $E4A5,Y
04:CF81   8  16   STA $33           ; Store its byte on the receiver, separate from the weapon contact point.
04:CF83   8  16   LDA #$44
04:CF85   8  16   STA $30           ; Set the receiver timer to $44.
04:CF87   8  16   BRA $04:CF93
```

### 04:CF89

Join the receiver-state transition.

```asm
; Source    M   X   Instruction       Interpretation
04:CF89   8  16   SEP #$20
04:CF8B   8  16   LDA $30
04:CF8D   8  16   BNE $04:CF93      ; The $17 and $0E paths default a zero timer to $10. The wave jumps straight to $CF93.
04:CF8F   8  16   LDA #$10
04:CF91   8  16   STA $30
04:CF93   8  16   LDA #$0A
04:CF95   8  16   STA $01           ; Set the target state to $0A.
04:CF97   8  16   REP #$20
```

### 04:CF99

Bind the target.

```asm
; Source    M   X   Instruction       Interpretation
04:CF99  16  16   TDC
04:CF9A  16  16   STA $0038,X       ; D is the receiver address. Store that word in weapon +$38 for the later linked update.
04:CF9D  16  16   SEP #$20
```

### 04:CF9F

Mark the receiver and choose an orientation.

```asm
; Source    M   X   Instruction       Interpretation
04:CF9F   8  16   LDA #$80
04:CFA1   8  16   TSB $27           ; Set bit 7 of receiver +$27.
04:CFA3   8  16   LDA #$00
04:CFA5   8  16   STA $1F2D
04:CFA8   8  16   LDY $001A,X
04:CFAB   8  16   BEQ $04:CFB6      ; Zero weapon velocity uses a position comparison.
04:CFAD   8  16   BPL $04:CFBF      ; A positive velocity retains zero, a negative velocity selects $40.
04:CFAF   8  16   LDA #$40
04:CFB1   8  16   STA $1F2D
04:CFB4   8  16   BRA $04:CFBF
```

### 04:CFB6

Position fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:CFB6   8  16   LDY $0005,X
04:CFB9   8  16   CPY $05
04:CFBB   8  16   BCC $04:CFBF      ; An unsigned weapon X below receiver X keeps zero. Otherwise set $40.
04:CFBD   8  16   BRA $04:CFAF
```

### 04:CFBF

Compute a contact point while protecting X.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; The contact helper returns its words in scratch $0000 and $0002.
04:CFCC   8  16   PLX               ; Restore the weapon address before storing through it.
04:CFCD   8  16   REP #$20
```

### 04:CFCF

Copy the coordinates later used by the optional effect.

```asm
; Source    M   X   Instruction       Interpretation
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Write weapon +$33.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Write weapon +$35.
04:CFDB  16  16   SEP #$30
```

### 04:CFDD

Return the contact result.

```asm
; Source    M   X   Instruction       Interpretation
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; A nonzero stacked flag sets overflow before returning.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA
04:CFE3   8   8   RTL
```

### 04:CFEC

Response $80 selects the reflection path.

```asm
; Source    M   X   Instruction       Interpretation
04:CFEC   8  16   LDX $0000
04:CFEF   8  16   LDA #$04
04:CFF1   8  16   STA $0001,X       ; Set weapon state $04, which requests an effect and cleanup.
04:CFF4   8  16   STZ $0002,X
04:CFF7   8  16   LDA $000A,X
04:CFFA   8  16   CMP #$12
04:CFFC   8  16   BEQ $04:D007      ; ID $12 skips the increment and request. The $04 wave takes both.
04:CFFE   8  16   INC $0030,X
04:D001   8  16   LDA #$2A
04:D003   8  16   JSL $018000
04:D007   8  16   STZ $0004
04:D00A   8  16   INC $0005         ; Increment the scratch flag later returned via overflow.
04:D00D   8  16   RTS
```

### 02:DE04

Common hurt path, with D on the linked receiver.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7
02:DE07   8   8   LDA $0A0B
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Separate $0A0B modes $10 and $04 bypass this pulse test.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63
02:DE12   8   8   BIT $27
02:DE14   8   8   BVS $02:DE1C      ; Bit 6 of +$27 goes directly to subtraction without first decrementing the hurt timer.
02:DE16   8   8   DEC $30
02:DE18   8   8   BMI $02:DE2F      ; With no pulse, an underflow leaves hurt state.
02:DE1A   8   8   BRA $02:DE88
```

### 02:DE1C

Consume one stored pulse.

```asm
; Source    M   X   Instruction       Interpretation
02:DE1C   8   8   LDA $27
02:DE1E   8   8   AND #$3F          ; Mask to six HP bits, dropping the request and upper flags.
02:DE20   8   8   SEC
02:DE21   8   8   SBC $33           ; Subtract receiver +$33. A cleared amount causes no further damage.
02:DE23   8   8   STA $27
02:DE25   8   8   BEQ $02:DE59      ; A zero or negative result selects death.
02:DE27   8   8   BMI $02:DE59
02:DE29   8   8   LDA #$20
02:DE2B   8   8   STA $30           ; Otherwise reset the timer to $20.
02:DE2D   8   8   BRA $02:DE53
```

### 02:DE2F

Return to ordinary receiver state.

```asm
; Source    M   X   Instruction       Interpretation
02:DE2F   8   8   LDA #$40
02:DE31   8   8   TRB $27           ; Clear the pulse bit and zero the timer.
02:DE33   8   8   STZ $30
02:DE35   8   8   LDA #$02
02:DE37   8   8   STA $01           ; Set state two.
02:DE39   8   8   BRA $02:DE88
```

### 02:DE3B

Separate mode $10 countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:DE3B   8   8   DEC $30
02:DE3D   8   8   BNE $02:DE49      ; The alternate mode checks the timer before making another contact call.
02:DE3F   8   8   LDA $27
02:DE41   8   8   BEQ $02:DE59      ; At expiry choose death if HP is zero.
02:DE43   8   8   LDA #$02
02:DE45   8   8   STA $01
02:DE47   8   8   BRA $02:DE88
```

### 02:DE49

Mode-specific contact and common survivor exit.

```asm
; Source    M   X   Instruction       Interpretation
02:DE49   8   8   JSL $04CB74
02:DE4D   8   8   BEQ $02:DE61
02:DE4F   8   8   BVS $02:DE61
02:DE51   8   8   BMI $02:DE59      ; Negative results enter death.
02:DE53   8   8   LDA #$0E
02:DE55   8   8   TRB $11           ; Ordinary pulse survivors arrive through $DE53 and clear the attribute mask $0E.
02:DE57   8   8   BRA $02:DE61
```

### 02:DE59

Receiver death and common exit.

```asm
; Source    M   X   Instruction       Interpretation
02:DE59   8   8   STZ $27
02:DE5B   8   8   LDA #$04
02:DE5D   8   8   STA $01           ; Install primary state four and reset the substate.
02:DE5F   8   8   STZ $02
02:DE61   8   8   BRA $02:DE88
```

### 02:DE63

Alternate mode $04 is separate from the wave ID.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33
02:DE65   8   8   BEQ $02:DE2F      ; Zero goes to the ordinary release of hurt state. A nonzero value begins a separate pointer path outside this review.
02:DE67   8   8   REP #$30
```

### 02:DE88

Receiver refresh and lifetime gate.

```asm
; Source    M   X   Instruction       Interpretation
02:DE88   8   8   SEP #$30
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; The bank $7F flag can skip both calls.
02:DE90   8   8   JSL $02D636       ; Refresh the receiver submission used by the following linked check.
02:DE94   8   8   JSL $02D58A
02:DE98   8   8   BCC $02:DEA0      ; Carry clear avoids the transition to state four.
02:DE9A   8   8   INC $01
02:DE9C   8   8   LDA #$04
02:DE9E   8   8   STA $01
02:DEA0   8   8   SEP #$10
02:DEA2   8   8   RTL
```

## Sources

- `docs/parity/native-dispatch/x3.md`
- `docs/parity/secret-techniques.md`
- `XSharp/Engine/Players/X3SaberMeleeControl.cs`
- `XSharp/Engine/Entities/Weapons/X3SaberWeapon.cs`
- `XSharp.Tests/X3SaberSlotTests.cs`
- `tools/parity/extract_secret_techniques.py`
- `XSharp/Engine/Players/X3SaberBeamControl.cs`

## Open questions

- The common receiver path explains the attachment, lethal hit and $80 response. Other special responses, specific damage rows, receiver overrides and the exact contact-point calculation are outside this trace.
- The two roots alias one handler. A direct ID $05 spawn, the complete list of dynamic producers and the visible identity of either path have not been established. No elapsed-frame timing or gameplay parity is claimed.
- Timing counts admitted weapon calls starting after state $08. It assumes continued visibility of the target, unmodified control state, and the ordinary receiver path. The XSharp sources and tests were inspected as references without running a game or test process.
