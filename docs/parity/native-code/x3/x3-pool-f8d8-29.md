# X3 — Straight and steering projectiles from family three ID $51

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The $1318 projectile pool has no direct placement family. Family three actor $51, present once in the stage $0A placement tuples, allocates projectile $29 on two paths. Its +3A byte selects straight leftward motion with an immediate first step, or steering toward the player starting on a later callback. A separate ID $29 allocation uses a different pool. The steering projectile tracks for sixty target samples. After the last sample, its next running callback reinstates ordinary bounds checks. Construction, contact, clipping and parent-exit paths use different release timing.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$00 | 1 | Activity. Negative values admit restricted updates. | `80:DC61`, `80:DC87`, `3C:CE15` |
| Actor at D | +$01 | 1 | Even routine byte with variant-dependent targets. | `08:B5FB`, `08:B690`, `08:B62D`, `08:B679` |
| Actor at D | +$04 | 3 | X position, 16.8. Initialization writes only the integer word at +05. | `08:B640`, `08:B6CB`, `02:D795` |
| Actor at D | +$07 | 3 | Y position, 16.8, integer word at +08. | `08:B649`, `08:B6D4`, `02:D7AB` |
| Actor at D | +$0A | 1 | Projectile ID $29. | `3C:CE1A`, `80:DCB9` |
| Actor at D | +$0B | 1 | Parameter used as a fallback code-table offset, distinct from +3A. | `3C:CDF4`, `08:B622` |
| Actor at D | +$0E | 1 | Eligibility and submission. Prior status checked before refresh. | `04:CB3A`, `04:CB82`, `02:D658`, `02:D65F` |
| Actor at D | +$11 | 1 | Inherited parent +38. | `3C:CE1F` |
| Actor at D | +$12 | 1 | Submission selector four. | `08:B65B`, `08:B6A7`, `02:D663` |
| Actor at D | +$16 | 1 | Inherited +16 control selector. | `3C:CE29` |
| Actor at D | +$18 | 1 | Inherited +18 auxiliary byte. | `3C:CE24` |
| Actor at D | +$1A | 2 | Signed horizontal speed in 8.8 units. | `08:B653`, `08:B6B9`, `08:B767`, `02:D793` |
| Actor at D | +$1C | 2 | Signed positive-up speed in 8.8 units. | `08:B655`, `08:B6BE`, `08:B76C`, `02:D7A9` |
| Actor at D | +$20 | 2 | DB $06 collision-box offset. Centered half-extents are 3 by 3 or 8 by 8. | `08:B64E`, `08:B6D9` |
| Actor at D | +$22 | 4 | Previous integer X then Y in the normal pass. | `80:DCAD`, `80:DCB1` |
| Actor at D | +$26 | 1 | Contact parameter two or four. | `08:B631`, `08:B6E7` |
| Actor at D | +$27 | 1 | Initial two. The weapon scanner masks off the high bit and rejects zero. | `08:B633`, `08:B6EB`, `04:CB7A` |
| Actor at D | +$28 | 1 | Allocator default three, both initializers replace it with two. | `02:D8FC`, `08:B65F`, `08:B6AB` |
| Actor at D | +$30 | 1 | Contact inhibitor and routine-six countdown. | `08:B610`, `08:B6ED`, `04:CB80` |
| Actor at D | +$33 | 1 | Sign bypasses countdown. Low bits select reaction handlers. | `08:B60C`, `02:DB3F` |
| Actor at D | +$36 | 2 | Parent slot address in low WRAM. Used for position on construction. | `3C:CE2F`, `08:B637`, `08:B6C2` |
| Actor at D | +$38 | 1 | Steering interval, first 30 then 4 or 16. | `08:B6DF`, `08:B739`, `08:B741`, `08:B74D` |
| Actor at D | +$39 | 1 | Remaining steering samples. At zero retain velocity and resume clipping. | `08:B6E3`, `08:B735`, `08:B73D` |
| Actor at D | +$3A | 1 | Raw variant offset zero or two. | `08:B5F2`, `3C:CDFB`, `3C:CE0E` |
| Actor at D | +$3B | 1 | Heading 0 through 31. Four bytes per velocity pair and one script per two headings. | `08:B6AF`, `08:B747`, `08:B75D`, `08:B770` |
| Parent actor at D | +$02 | 1 | Movement or attack phase. | `3C:CB42`, `3C:CBF9` |
| Parent actor at D | +$03 | 1 | Attack subphase. | `3C:CC08`, `3C:CC43` |
| Parent actor at D | +$0B | 1 | Source parameter copied before masking. | `3C:CDF2`, `3C:CDF9` |
| Parent actor at D | +$39 | 1 | 120-visit window or four repeated cycles. | `3C:CC4E`, `3C:CC3F`, `3C:CCE3` |
| Parent actor at D | +$3C | 1 | Attempt latch, independent of success. | `3C:CC2C`, `3C:CC78`, `3C:CCDB` |
| Low WRAM | $1F54 | 1 | Published parent mode, four terminates steering. | `3C:CB84`, `08:B686` |
| Low WRAM | $09CC | 1 | Low three bits gate the periodic effect. | `08:B705` |
| Low WRAM scratch | $0000 | 4 | Signed X and Y offsets for periodic effects. Later reused for desired and current heading bytes at zero and two. | `08:B71A`, `08:B727`, `08:B751`, `08:B756` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F92A` | `06 FA` | `80` | `80:FA06` | `80:DCBD` | Projectile ID $29. |
| `80:FAD1` | `9C FC` | `80` | `80:FC9C` | `80:DD24` | Parent family three ID $51. |
| `08:B5F7` | `FB B5` | `08` | `08:B5FB` | `08:B5F4` | Offset $00. Straight. |
| `08:B5F9` | `86 B6` | `08` | `08:B686` | `08:B5F4` | Offset $02. Steering. |
| `08:B600` | `2B B6` | `08` | `08:B62B` | `08:B5FD` | Offset $00. Launch straight. |
| `08:B602` | `67 B6` | `08` | `08:B667` | `08:B5FD` | Offset $02. Run straight. |
| `08:B604` | `7F B6` | `08` | `08:B67F` | `08:B5FD` | Offset $04. Release. |
| `08:B606` | `0C B6` | `08` | `08:B60C` | `08:B5FD` | Offset $06. Reaction timer. |
| `08:B608` | `18 B6` | `08` | `08:B618` | `08:B5FD` | Offset $08. Resume. |
| `08:B60A` | `1E B6` | `08` | `08:B61E` | `08:B5FD` | Offset $0A. Alternate reaction. |
| `08:B695` | `A1 B6` | `08` | `08:B6A1` | `08:B692` | Offset $00. Launch steering. |
| `08:B697` | `01 B7` | `08` | `08:B701` | `08:B692` | Offset $02. Run steering. |
| `08:B699` | `AC B7` | `08` | `08:B7AC` | `08:B692` | Offset $04. Release. |
| `08:B69B` | `0C B6` | `08` | `08:B60C` | `08:B692` | Offset $06. Reaction timer. |
| `08:B69D` | `18 B6` | `08` | `08:B618` | `08:B692` | Offset $08. Resume. |
| `08:B69F` | `1E B6` | `08` | `08:B61E` | `08:B692` | Offset $0A. Alternate reaction. |
| `08:B627` | `67 B6` | `08` | `08:B667` | `08:B624` | Offset $00. Resume straight. |
| `08:B629` | `01 B7` | `08` | `08:B701` | `08:B624` | Offset $02. Resume steering. |
| `3C:CA2A` | `36 CA` | `3C` | `3C:CA36` | `3C:CA27` | Offset $00. Parent initialization. |
| `3C:CA2C` | `21 CB` | `3C` | `3C:CB21` | `3C:CA27` | Offset $02. Parent active. |
| `3C:CA2E` | `EC CC` | `3C` | `3C:CCEC` | `3C:CA27` | Offset $04. Parent exit. |
| `3C:CA30` | `00 CB` | `3C` | `3C:CB00` | `3C:CA27` | Offset $06. Reaction. |
| `3C:CA32` | `0E CB` | `3C` | `3C:CB0E` | `3C:CA27` | Offset $08. Resume. |
| `3C:CA34` | `14 CB` | `3C` | `3C:CB14` | `3C:CA27` | Offset $0A. Other reaction. |
| `3C:CBA1` | `A5 CB` | `3C` | `3C:CBA5` | `3C:CB44` | Offset $00. Move. |
| `3C:CBA3` | `08 CC` | `3C` | `3C:CC08` | `3C:CB44` | Offset $02. Attack. |
| `3C:CBAA` | `AE CB` | `3C` | `3C:CBAE` | `3C:CBA7` | Offset $00. Set up. |
| `3C:CBAC` | `D0 CB` | `3C` | `3C:CBD0` | `3C:CBA7` | Offset $02. Test limits. |
| `3C:CC0D` | `19 CC` | `3C` | `3C:CC19` | `3C:CC0A` | Offset $00. Opening launch. |
| `3C:CC0F` | `59 CC` | `3C` | `3C:CC59` | `3C:CC0A` | Offset $02. Wait. |
| `3C:CC11` | `6A CC` | `3C` | `3C:CC6A` | `3C:CC0A` | Offset $04. Straight window. |
| `3C:CC13` | `97 CC` | `3C` | `3C:CC97` | `3C:CC0A` | Offset $06. Wait. |
| `3C:CC15` | `A8 CC` | `3C` | `3C:CCA8` | `3C:CC0A` | Offset $08. Last launch. |
| `3C:CC17` | `C8 CC` | `3C` | `3C:CCC8` | `3C:CC0A` | Offset $0A. Repeated launches. |
| `02:DB6C` | `76 DB` | `02` | `02:DB76` | `02:DB50` | Offset $00. Shared reaction case 1. |
| `02:DB6E` | `83 DC` | `02` | `02:DC83` | `02:DB50` | Offset $02. Shared reaction case 2. |
| `02:DB70` | `0A DD` | `02` | `02:DD0A` | `02:DB50` | Offset $04. Shared reaction case 3. |
| `02:DB72` | `20 DD` | `02` | `02:DD20` | `02:DB50` | Offset $06. Shared reaction case 4. |
| `02:DB74` | `4F DD` | `02` | `02:DD4F` | `02:DB50` | Offset $08. Shared reaction case 5. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Ordinary projectile pass. JSR to $80DCA9. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Restricted pass. JSR to $80DCB3. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Camera check. |
| `80:FA07` | `F2 B5 08` | encoded | `08:B5F2` | `80:FA06` | Projectile bridge long operand. |
| `08:B615` | `3F DB 02` | encoded | `02:DB3F` | `08:B614` | Shared routine six. JML to $02DB3F. |
| `08:B61F` | `F6 DD 02` | encoded | `02:DDF6` | `08:B61E` | Shared routine ten. JML to $02DDF6. |
| `08:B664` | `67 B9 04` | encoded | `04:B967` | `08:B663` | Control selection. |
| `08:B668` | `8E D7 02` | encoded | `02:D78E` | `08:B667` | Apply velocity. |
| `08:B66C` | `31 CB 04` | encoded | `04:CB31` | `08:B66B` | Player contact. |
| `08:B670` | `36 D6 02` | encoded | `02:D636` | `08:B66F` | Camera check. |
| `08:B67C` | `4A B9 04` | encoded | `04:B94A` | `08:B67B` | Control tick. |
| `08:B682` | `33 D9 02` | encoded | `02:D933` | `08:B681` | Reset slot. |
| `08:B68E` | `A8 B7` | `08` | `08:B7A8` | `08:B68D` | Steering parent-exit gate. JMP to $08B7A8. |
| `08:B6F6` | `67 B9 04` | encoded | `04:B967` | `08:B6F5` | Control selection. |
| `08:B6FA` | `5B D6 02` | encoded | `02:D65B` | `08:B6F9` | Submit directly. |
| `08:B6FE` | `4A B9 04` | encoded | `04:B94A` | `08:B6FD` | Control tick. |
| `08:B702` | `8E D7 02` | encoded | `02:D78E` | `08:B701` | Apply velocity. |
| `08:B732` | `B6 E1 02` | encoded | `02:E1B6` | `08:B731` | Move, attempt a small effect and sample the target. JSL to $02E1B6. |
| `08:B744` | `08 D3 04` | encoded | `04:D308` | `08:B743` | Target the player. |
| `08:B75A` | `1F E1 02` | encoded | `02:E11F` | `08:B759` | Step heading. |
| `08:B777` | `67 B9 04` | encoded | `04:B967` | `08:B776` | Control selection. |
| `08:B77D` | `31 CB 04` | encoded | `04:CB31` | `08:B77C` | Player contact. |
| `08:B783` | `74 CB 04` | encoded | `04:CB74` | `08:B782` | Weapon contact. |
| `08:B789` | `36 D6 02` | encoded | `02:D636` | `08:B788` | Camera check. |
| `08:B791` | `4A B9 04` | encoded | `04:B94A` | `08:B790` | Control tick. |
| `08:B795` | `31 CB 04` | encoded | `04:CB31` | `08:B794` | Player contact. |
| `08:B79B` | `74 CB 04` | encoded | `04:CB74` | `08:B79A` | Weapon contact. |
| `08:B7A1` | `5B D6 02` | encoded | `02:D65B` | `08:B7A0` | Submit directly. |
| `08:B7A5` | `4A B9 04` | encoded | `04:B94A` | `08:B7A4` | Control tick. |
| `08:B7A9` | `E0 D6 04` | encoded | `04:D6E0` | `08:B7A8` | Immediate retirement. JSL to $04D6E0. |
| `08:B7AD` | `33 D9 02` | encoded | `02:D933` | `08:B7AC` | Reset slot. |
| `80:FC9D` | `25 CA 3C` | encoded | `3C:CA25` | `80:FC9C` | Parent bridge long operand. |
| `3C:CB22` | `D5 D8 04` | encoded | `04:D8D5` | `3C:CB21` | Active parent. JSL to $04D8D5. |
| `3C:CB26` | `64 DF 02` | encoded | `02:DF64` | `3C:CB25` | Active parent. JSL to $02DF64. |
| `3C:CB38` | `AE BF 04` | encoded | `04:BFAE` | `3C:CB37` | Active parent. JSL to $04BFAE. |
| `3C:CB48` | `74 CB 04` | encoded | `04:CB74` | `3C:CB47` | Weapon contact. |
| `3C:CB5B` | `31 CB 04` | encoded | `04:CB31` | `3C:CB5A` | Player contact. |
| `3C:CB63` | `00 80 01` | encoded | `01:8000` | `3C:CB62` | Event request. |
| `3C:CB7F` | `CA D1 04` | encoded | `04:D1CA` | `3C:CB7E` | Publish the parent state. JSL to $04D1CA. |
| `3C:CB92` | `36 D6 02` | encoded | `02:D636` | `3C:CB91` | Camera check. |
| `3C:CB9D` | `4A B9 04` | encoded | `04:B94A` | `3C:CB9C` | Control tick. |
| `3C:CBC1` | `67 B9 04` | encoded | `04:B967` | `3C:CBC0` | Control selection. |
| `3C:CBCC` | `67 B9 04` | encoded | `04:B967` | `3C:CBCB` | Control selection. |
| `3C:CBD1` | `F3 D7 02` | encoded | `02:D7F3` | `3C:CBD0` | Parent movement test. JSL to $02D7F3. |
| `3C:CBD5` | `75 CD` | `3C` | `3C:CD75` | `3C:CBD4` | Parent movement test. JSR to $3CCD75. |
| `3C:CC02` | `67 B9 04` | encoded | `04:B967` | `3C:CC01` | Control selection. |
| `3C:CC26` | `2B 80 01` | encoded | `01:802B` | `3C:CC25` | Event request. |
| `3C:CC2A` | `01 CE` | `3C` | `3C:CE01` | `3C:CC29` | First steering launch opportunity. JSR to $3CCE01. |
| `3C:CC55` | `67 B9 04` | encoded | `04:B967` | `3C:CC54` | Control selection. |
| `3C:CC66` | `67 B9 04` | encoded | `04:B967` | `3C:CC65` | Control selection. |
| `3C:CC7D` | `2B 80 01` | encoded | `01:802B` | `3C:CC7C` | Event request. |
| `3C:CC81` | `E4 CD` | `3C` | `3C:CDE4` | `3C:CC80` | Straight launch gate. JMP to $3CCDE4. |
| `3C:CC93` | `67 B9 04` | encoded | `04:B967` | `3C:CC92` | Control selection. |
| `3C:CCA4` | `67 B9 04` | encoded | `04:B967` | `3C:CCA3` | Control selection. |
| `3C:CCB5` | `2B 80 01` | encoded | `01:802B` | `3C:CCB4` | Event request. |
| `3C:CCB9` | `01 CE` | `3C` | `3C:CE01` | `3C:CCB8` | Final steering opportunity. JSR to $3CCE01. |
| `3C:CCD5` | `2B 80 01` | encoded | `01:802B` | `3C:CCD4` | Event request. |
| `3C:CCD9` | `01 CE` | `3C` | `3C:CE01` | `3C:CCD8` | Repeated steering sequence. JSR to $3CCE01. |
| `3C:CDBE` | `8A DF 02` | encoded | `02:DF8A` | `3C:CDBD` | Auxiliary effect before the straight shot. JSL to $02DF8A. |
| `3C:CDE5` | `A7 CD` | `3C` | `3C:CDA7` | `3C:CDE4` | Straight producer. JSR to $3CCDA7. |
| `3C:CDEA` | `DE D8 02` | encoded | `02:D8DE` | `3C:CDE9` | Request projectile slot. |
| `3C:CDF0` | `13 CE` | `3C` | `3C:CE13` | `3C:CDEF` | Initialize projectile. |
| `3C:CE04` | `DE D8 02` | encoded | `02:D8DE` | `3C:CE03` | Request projectile slot. |
| `3C:CE0A` | `13 CE` | `3C` | `3C:CE13` | `3C:CE09` | Initialize projectile. |
| `3C:CD99` | `59 D8 02` | encoded | `02:D859` | `3C:CD98` | Disambiguate the other ID $29. JSL to $02D859. |
| `3C:CD9F` | `C2 CD` | `3C` | `3C:CDC2` | `3C:CD9E` | Disambiguate the other ID $29. JSR to $3CCDC2. |
| `02:E1B9` | `59 D8 02` | encoded | `02:D859` | `02:E1B8` | Periodic effect allocation. JSL to $02D859. |
| `02:E1F6` | `67 B9 04` | encoded | `04:B967` | `02:E1F5` | Control selection. |
| `04:D6E4` | `00 80 01` | encoded | `01:8000` | `04:D6E3` | Event request. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Terminal effect attempt. JSL to $02D859. |
| `04:CB38` | `BF CB` | `04` | `04:CBBF` | `04:CB37` | Check contact eligibility. JMP to $04CBBF. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Player contact. JSL to $04CC5C. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Player contact. JMP to $04CD6A. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Alternate record. JSL to $04CC5C. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Alternate record. JMP to $04CE8F. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Weapon filtering. JSL to $04CC5C. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Weapon filtering. JMP to $04CEDC. |
| `02:DB5A` | `36 D6 02` | encoded | `02:D636` | `02:DB59` | Camera check. |
| `02:DB5E` | `8A D5 02` | encoded | `02:D58A` | `02:DB5D` | Shared reaction range check. JSL to $02D58A. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 80:DC5B

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC5B  16   8   LDA #$1318        ; First slot at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30          ; Select byte A and byte indices before the active test.
```

### 80:DC61

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip inactive slots.
80:DC65   8   8   JSR $DCA9         ; Call the path that snapshots coordinates.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A nonzero flag routes to the restricted continuation.
80:DC6D   8   8   REP #$21
```

### 80:DC6F

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Use $40-byte records.
80:DC73  16   8   CMP #$1518        ; End before $1518 after eight slots.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
```

### 80:DC7A

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7A   8   8   RTS               ; Ordinary projectile pass.
```

### 80:DC7B

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 80:DC7D

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30          ; Select 8-bit accumulator and 8-bit indices.
```

### 80:DC83

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip zero activity.
80:DC87   8   8   BPL $80:DC8E      ; Nonnegative activity takes the fallback.
80:DC89   8   8   JSR $DCB3         ; Negative records dispatch without snapshotting.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Restricted continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Only an existing submission flag requests the camera service.
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Zero flag rejoins ordinary continuation.
80:DC9B   8   8   REP #$21
```

### 80:DC9D

Restricted continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040        ; Advance one projectile slot.
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
```

### 80:DCA8

Restricted continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA8   8   8   RTS               ; Restricted continuation.
```

### 80:DCA9

Snapshot and ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 80:DCAB

Snapshot and ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save Y.
80:DCB3  16   8   SEP #$20          ; Restricted dispatch enters here with byte indices.
```

### 80:DCB5

Snapshot and ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit seven of +0E.
80:DCB9   8   8   LDA $0A           ; Double the ID.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; ID $29 reads $80:F92A.
```

### 80:FA06

Projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA06   8   8   JSL $08B5F2       ; Long call to bank $08 with M8 X8.
80:FA0A   8   8   RTS               ; Return to the pool caller.
```

### 08:B5F2

Select the projectile variant.

```asm
; Source    M   X   Instruction       Interpretation
08:B5F2   8   8   LDX $3A           ; Read +3A as a byte displacement.
08:B5F4   8   8   JMP ($B5F7,X)     ; Two program-bank words indexed by zero and two.
```

### 08:B5FB

Straight variant.

```asm
; Source    M   X   Instruction       Interpretation
08:B5FB   8   8   LDX $01
08:B5FD   8   8   JMP ($B600,X)     ; Use +01 unscaled to select one of six entries.
```

### 08:B60C

Shared routine six.

```asm
; Source    M   X   Instruction       Interpretation
08:B60C   8   8   LDA $33
08:B60E   8   8   BMI $08:B614      ; A negative +33 delegates immediately.
08:B610   8   8   DEC $30           ; Otherwise decrement the byte timer. Zero on entry wraps to $FF.
08:B612   8   8   BNE $08:B622      ; While nonzero resume through +0B, without changing +01.
08:B614   8   8   JML $02DB3F       ; Expiry or the sign bit invokes the shared reaction selector.
```

### 08:B618

Shared routine eight.

```asm
; Source    M   X   Instruction       Interpretation
08:B618   8   8   LDA #$02
08:B61A   8   8   STA $01           ; Restore running mode.
08:B61C   8   8   BRA $08:B622      ; Continue immediately through the parameter table.
```

### 08:B61E

Shared routine ten.

```asm
; Source    M   X   Instruction       Interpretation
08:B61E   8   8   JML $02DDF6       ; Tail-call a separate reaction service.
```

### 08:B622

Resume by parameter.

```asm
; Source    M   X   Instruction       Interpretation
08:B622   8   8   LDX $0B
08:B624   8   8   JMP ($B627,X)     ; Use +0B directly. This does not reload +3A.
```

### 08:B62B

Initialize the straight projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:B62B   8   8   LDA #$02
08:B62D   8   8   STA $01           ; Set routine two.
08:B62F   8   8   LDA #$02
08:B631   8   8   STA $26           ; Initialize +26 and +27 to two.
08:B633   8   8   STA $27
08:B635   8   8   REP #$30
```

### 08:B637

Initialize the straight projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:B637  16  16   LDX $36           ; Dereference the 16-bit parent slot address in +36.
08:B639  16  16   LDA $0005,X
08:B63C  16  16   SEC
08:B63D  16  16   SBC #$0010
08:B640  16  16   STA $05           ; Integer X becomes parent X minus sixteen, independent of the inherited facing bits.
08:B642  16  16   LDA $0008,X
08:B645  16  16   CLC
08:B646  16  16   ADC #$0006
08:B649  16  16   STA $08           ; Integer Y becomes parent Y plus six.
08:B64B  16  16   LDA #$F098
08:B64E  16  16   STA $20           ; Use box offset $F098.
08:B650  16  16   LDA #$F800
08:B653  16  16   STA $1A           ; Velocity is fixed at minus eight pixels per step.
08:B655  16  16   STZ $1C           ; No vertical movement.
08:B657  16  16   SEP #$30
```

### 08:B659

Initialize the straight projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:B659   8   8   LDA #$04
08:B65B   8   8   STA $12           ; Set submission selector four.
08:B65D   8   8   LDA #$02
08:B65F   8   8   STA $28           ; Replace the allocator's +28 default with two.
08:B661   8   8   LDA #$04
08:B663   8   8   JSL $04B967       ; Select control script four and fall into the moving state.
```

### 08:B667

Move straight immediately.

```asm
; Source    M   X   Instruction       Interpretation
08:B667   8   8   JSL $02D78E       ; On initialization the first integration already puts integer X at parent X minus 24.
08:B66B   8   8   JSL $04CB31       ; Call the player-contact service. There is no result branch and no ordinary weapon scan here.
08:B66F   8   8   JSL $02D636       ; Refresh camera status after contact.
08:B673   8   8   LDA $0E
08:B675   8   8   BNE $08:B67B      ; A nonzero status leaves the current routine in place.
08:B677   8   8   LDA #$04
08:B679   8   8   STA $01           ; Outside bounds choose routine four for a later dispatch.
08:B67B   8   8   JML $04B94A       ; Tick even when cleanup was just selected.
```

### 08:B67F

Straight cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:B67F   8   8   SEP #$20
08:B681   8   8   JML $02D933       ; Clear the slot through the common reset.
```

### 08:B686

Steering parent-exit gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B686   8   8   LDA $1F54
08:B689   8   8   CMP #$04
08:B68B   8   8   BNE $08:B690      ; Unless $1F54 is four, dispatch normally.
08:B68D   8   8   JMP $B7A8         ; Four bypasses even initialization and goes straight to the effect and release.
```

### 08:B690

Steering routine dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:B690   8   8   LDX $01
08:B692   8   8   JMP ($B695,X)     ; Same even routine offsets but different initialization, running and cleanup entries.
```

### 08:B6A1

Initialize steering without integrating position.

```asm
; Source    M   X   Instruction       Interpretation
08:B6A1   8   8   LDA #$02
08:B6A3   8   8   STA $01           ; Set routine two.
08:B6A5   8   8   LDA #$04
08:B6A7   8   8   STA $12           ; Set submission selector four.
08:B6A9   8   8   LDA #$02
08:B6AB   8   8   STA $28           ; Replace the allocator default with two.
08:B6AD   8   8   LDA #$04
08:B6AF   8   8   STA $3B           ; Start at direction four. Two shifts give index $10.
08:B6B1   8   8   ASL A
08:B6B2   8   8   ASL A
08:B6B3   8   8   TAX
08:B6B4   8   8   REP #$20
```

### 08:B6B6

Initialize steering without integrating position.

```asm
; Source    M   X   Instruction       Interpretation
08:B6B6  16   8   LDA $E18E,X       ; Word read with X8. Row four at $06:E19E gives $0169 for both components.
08:B6B9  16   8   STA $1A
08:B6BB  16   8   LDA $E190,X
08:B6BE  16   8   STA $1C           ; Positive vertical velocity moves upward.
08:B6C0  16   8   REP #$10
```

### 08:B6C2

Initialize steering without integrating position.

```asm
; Source    M   X   Instruction       Interpretation
08:B6C2  16  16   LDX $36           ; Use the parent's slot address.
08:B6C4  16  16   LDA $0005,X
08:B6C7  16  16   CLC
08:B6C8  16  16   ADC #$0020
08:B6CB  16  16   STA $05           ; Integer X is parent X plus 32.
08:B6CD  16  16   LDA $0008,X
08:B6D0  16  16   SEC
08:B6D1  16  16   SBC #$0028
08:B6D4  16  16   STA $08           ; Integer Y is parent Y minus 40.
08:B6D6  16  16   LDA #$F09C
08:B6D9  16  16   STA $20           ; Use the larger box at $06:F09C.
08:B6DB  16  16   SEP #$30
```

### 08:B6DD

Initialize steering without integrating position.

```asm
; Source    M   X   Instruction       Interpretation
08:B6DD   8   8   LDA #$1E
08:B6DF   8   8   STA $38           ; The first target sample occurs on the thirtieth running visit.
08:B6E1   8   8   LDA #$3C
08:B6E3   8   8   STA $39           ; Start with sixty samples, not sixty updates.
08:B6E5   8   8   LDA #$04
08:B6E7   8   8   STA $26           ; Set +26 to four.
08:B6E9   8   8   LDA #$02
08:B6EB   8   8   STA $27           ; Set +27 to two.
08:B6ED   8   8   STZ $30           ; Allow the weapon scan.
08:B6EF   8   8   LDA $3B
08:B6F1   8   8   LSR A
08:B6F2   8   8   CLC
08:B6F3   8   8   ADC #$06
08:B6F5   8   8   JSL $04B967       ; Script selector equals six plus half the direction, initially eight.
08:B6F9   8   8   JSL $02D65B       ; Bypass the camera test and submit directly.
08:B6FD   8   8   JML $04B94A       ; Tick the script and return without motion or contact.
```

### 08:B701

Move, attempt a small effect and sample the target.

```asm
; Source    M   X   Instruction       Interpretation
08:B701   8   8   JSL $02D78E       ; Integrate the previous velocity first. A new heading affects a later step.
08:B705   8   8   LDA $09CC
08:B708   8   8   BIT #$07
08:B70A   8   8   BNE $08:B735      ; Only a low three-bit zero in $09CC admits the effect attempt.
08:B70C   8   8   LDA $3B
08:B70E   8   8   AND #$1E          ; Round the heading down to an even offset in a 16-pair signed byte table.
08:B710   8   8   TAX
08:B711   8   8   STZ $0001         ; Zero the scratch high bytes before sign extension.
08:B714   8   8   STZ $0003
08:B717   8   8   LDA $F0A9,X       ; Read signed X offset from $06:F0A9 plus the even offset.
08:B71A   8   8   STA $0000
08:B71D   8   8   BPL $08:B724
08:B71F   8   8   LDA #$FF
08:B721   8   8   STA $0001         ; Extend negative X.
08:B724   8   8   LDA $F0AA,X       ; Read signed Y.
08:B727   8   8   STA $0002
08:B72A   8   8   BPL $08:B731
08:B72C   8   8   LDA #$FF
08:B72E   8   8   STA $0003         ; Extend negative Y.
08:B731   8   8   JSL $02E1B6       ; Try a small effect at the moved position. No result check follows.
08:B735   8   8   LDA $39
08:B737   8   8   BEQ $08:B77C      ; Zero remaining samples enters ordinary clipping without decrementing the interval.
08:B739   8   8   DEC $38           ; Pre-decrement the steering delay.
08:B73B   8   8   BNE $08:B794      ; Between samples, go straight to the two contact checks.
08:B73D   8   8   DEC $39           ; Consume one sample even when aligned.
08:B73F   8   8   LDA #$04
08:B741   8   8   STA $38           ; Default next interval is four.
08:B743   8   8   JSL $04D308       ; Compute a heading from this slot toward the player.
08:B747   8   8   CMP $3B
08:B749   8   8   BNE $08:B751      ; Different headings select the turn path.
08:B74B   8   8   LDA #$10
08:B74D   8   8   STA $38           ; An exact match lengthens the next interval to sixteen without restarting the script.
08:B74F   8   8   BRA $08:B794      ; Even the final sample takes the unclipped branch.
```

### 08:B751

Turn by one of 32 sectors.

```asm
; Source    M   X   Instruction       Interpretation
08:B751   8   8   STA $0000         ; Desired sector to absolute scratch zero.
08:B754   8   8   LDA $3B
08:B756   8   8   STA $0002         ; Current sector to scratch two.
08:B759   8   8   JSL $02E11F       ; Return one wrapped step toward the target. An opposite target increments.
08:B75D   8   8   STA $3B           ; Store the new heading.
08:B75F   8   8   ASL A
08:B760   8   8   ASL A
08:B761   8   8   TAX               ; Multiply by four to index signed word pairs.
08:B762   8   8   REP #$20
```

### 08:B764

Turn by one of 32 sectors.

```asm
; Source    M   X   Instruction       Interpretation
08:B764  16   8   LDA $E18E,X
08:B767  16   8   STA $1A           ; Set horizontal speed.
08:B769  16   8   LDA $E190,X
08:B76C  16   8   STA $1C           ; Set positive-up vertical speed.
08:B76E  16   8   SEP #$20
```

### 08:B770

Turn by one of 32 sectors.

```asm
; Source    M   X   Instruction       Interpretation
08:B770   8   8   LDA $3B
08:B772   8   8   LSR A
08:B773   8   8   CLC
08:B774   8   8   ADC #$06
08:B776   8   8   JSL $04B967       ; Reload script six plus floor(new heading / 2), even if the pair index did not change.
08:B77A   8   8   BRA $08:B794      ; Return to the unclipped contact path.
```

### 08:B77C

Coast after all samples.

```asm
; Source    M   X   Instruction       Interpretation
08:B77C   8   8   JSL $04CB31
08:B780   8   8   BNE $08:B7A8      ; Nonzero player-contact result goes to the effect and release.
08:B782   8   8   JSL $04CB74
08:B786   8   8   BNE $08:B7A8      ; A nonzero weapon result does likewise.
08:B788   8   8   JSL $02D636       ; Use ordinary bounds now.
08:B78C   8   8   LDA $0E
08:B78E   8   8   BEQ $08:B7AC      ; Offscreen goes directly to release without requesting the extra effect.
08:B790   8   8   JML $04B94A       ; Still eligible, tick normally.
```

### 08:B794

Steering contact and submission.

```asm
; Source    M   X   Instruction       Interpretation
08:B794   8   8   JSL $04CB31
08:B798   8   8   BNE $08:B7A8      ; Nonzero player-contact return terminates.
08:B79A   8   8   JSL $04CB74
08:B79E   8   8   BNE $08:B7A8      ; Nonzero weapon return terminates.
08:B7A0   8   8   JSL $02D65B       ; Submit without the bounds test. Under uninterrupted running, the final sample is on visit 30 + 59*4 through 30 + 59*16.
08:B7A4   8   8   JML $04B94A       ; Advance control records.
```

### 08:B7A8

Immediate retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:B7A8   8   8   JSL $04D6E0       ; Parent exit and the nonzero contact paths request an effect first.
08:B7AC   8   8   JML $02D933       ; Routine four and the clipped coast exit enter here directly. Clear the slot in this call.
```

### 80:DD20

Parent dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Family three ID $51 selects $80:FAD1.
```

### 80:FC9C

Parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC9C   8   8   JSL $3CCA25       ; Long call into bank $3C.
80:FCA0   8   8   RTS
```

### 3C:CA25

Parent modes.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA25   8   8   LDX $01
3C:CA27   8   8   JMP ($CA2A,X)     ; Offset two selects the active state.
```

### 3C:CB21

Active parent.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB21   8   8   JSL $04D8D5
3C:CB25   8   8   JSL $02DF64
3C:CB29   8   8   LDA #$60
3C:CB2B   8   8   STA $1E70
3C:CB2E   8   8   LDA #$0A
3C:CB30   8   8   STA $1E71
3C:CB33   8   8   LDA #$80
3C:CB35   8   8   STA $2C
3C:CB37   8   8   JSL $04BFAE
3C:CB3B   8   8   LDA $1F58
3C:CB3E   8   8   CMP #$04
3C:CB40   8   8   BCC $3C:CB47      ; Below four in $1F58 skip movement and attack dispatch.
3C:CB42   8   8   LDX $02
3C:CB44   8   8   JSR ($CBA1,X)     ; Parent +02 selects movement or attack.
3C:CB47   8   8   JSL $04CB74
3C:CB4B   8   8   BMI $3C:CB74      ; Negative result enters mode four.
3C:CB4D   8   8   BNE $3C:CB60
3C:CB4F   8   8   LDA $1F58
3C:CB52   8   8   CMP #$02
3C:CB54   8   8   BEQ $3C:CB74      ; A secondary exit also leads to four.
3C:CB56   8   8   LDA $27
3C:CB58   8   8   BEQ $3C:CB74      ; Zero remaining +27 likewise.
3C:CB5A   8   8   JSL $04CB31
3C:CB5E   8   8   BRA $3C:CB82
```

### 3C:CB60

Other nonzero parent result.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB60   8   8   LDA #$21
3C:CB62   8   8   JSL $018000
3C:CB66   8   8   LDA #$3C
3C:CB68   8   8   STA $37
3C:CB6A   8   8   LDA #$01
3C:CB6C   8   8   STA $28
3C:CB6E   8   8   LDA #$0E
3C:CB70   8   8   TRB $11
3C:CB72   8   8   BRA $3C:CB82      ; Return to the publishing path.
```

### 3C:CB74

Publish the parent state.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB74   8   8   LDA #$04
3C:CB76   8   8   STA $01           ; Set exit routine four.
3C:CB78   8   8   STZ $02
3C:CB7A   8   8   STZ $03
3C:CB7C   8   8   STZ $3B
3C:CB7E   8   8   JSL $04D1CA
3C:CB82   8   8   LDA $01
3C:CB84   8   8   STA $1F54         ; Publish current mode to $1F54. The steering projectile tests this exact byte.
3C:CB87   8   8   LDA $02
3C:CB89   8   8   STA $1F55         ; Publish phase.
3C:CB8C   8   8   LDA $03
3C:CB8E   8   8   STA $1F56         ; Publish subphase.
3C:CB91   8   8   JSL $02D636
3C:CB95   8   8   LDA $1F58
3C:CB98   8   8   CMP #$04
3C:CB9A   8   8   BCC $3C:CBA0      ; Below four suppress the control tick.
3C:CB9C   8   8   JML $04B94A
```

### 3C:CBA0

Parent return without tick.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBA0   8   8   RTL               ; Parent return without tick.
```

### 3C:CBA5

Parent movement dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBA5   8   8   LDX $03
3C:CBA7   8   8   JMP ($CBAA,X)     ; Select movement setup or integration.
```

### 3C:CBAE

Parent movement setup.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBAE   8   8   LDA #$02
3C:CBB0   8   8   STA $03           ; Advance to integration.
3C:CBB2   8   8   LDA #$10
3C:CBB4   8   8   STA $36
3C:CBB6   8   8   LDA $3B
3C:CBB8   8   8   BEQ $3C:CBC5      ; Choose velocity high byte by the local direction.
3C:CBBA   8   8   LDA #$FF
3C:CBBC   8   8   STA $1B
3C:CBBE   8   8   LDA #$00
3C:CBC0   8   8   JSL $04B967
3C:CBC4   8   8   RTS
```

### 3C:CBC5

Other movement direction.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBC5   8   8   LDA #$00
3C:CBC7   8   8   STA $1B           ; Clear velocity high byte.
3C:CBC9   8   8   LDA #$17
3C:CBCB   8   8   JSL $04B967
3C:CBCF   8   8   RTS
```

### 3C:CBD0

Parent movement test.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBD0   8   8   JSL $02D7F3
3C:CBD4   8   8   JSR $CD75
3C:CBD7   8   8   LDA $3B
3C:CBD9   8   8   BEQ $3C:CBE6
3C:CBDB   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 3C:CBDD

Parent movement test.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBDD  16   8   LDA $05
3C:CBDF  16   8   CMP #$0A80
3C:CBE2  16   8   BCS $3C:CC05      ; With +3B nonzero enter the firing phase once X is below $0A80.
3C:CBE4  16   8   BRA $3C:CBEF
```

### 3C:CBE6

Enter the firing phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBE6   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 3C:CBE8

Enter the firing phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBE8  16   8   LDA $05
3C:CBEA  16   8   CMP #$0B20
3C:CBED  16   8   BCC $3C:CC05      ; With +3B zero wait for X at least $0B20.
3C:CBEF  16   8   SEP #$20
```

### 3C:CBF1

Enter the firing phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:CBF1   8   8   LDA $3B
3C:CBF3   8   8   EOR #$01
3C:CBF5   8   8   STA $3B
3C:CBF7   8   8   LDA #$02
3C:CBF9   8   8   STA $02           ; Set phase two.
3C:CBFB   8   8   STZ $03           ; Reset subphase.
3C:CBFD   8   8   STZ $3C           ; Clear the emission latch.
3C:CBFF   8   8   LDA #$03
3C:CC01   8   8   JSL $04B967
3C:CC05   8   8   SEP #$20          ; This SEP also receives M16 from boundary branches.
3C:CC07   8   8   RTS
```

### 3C:CC08

Parent attack dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC08   8   8   LDX $03
3C:CC0A   8   8   JMP ($CC0D,X)     ; Six words indexed directly by +03.
```

### 3C:CC19

First steering launch opportunity.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC19   8   8   LDA $3C
3C:CC1B   8   8   BNE $3C:CC2E      ; Already attempted, advance to the marker test.
3C:CC1D   8   8   LDA $0F
3C:CC1F   8   8   BIT #$40
3C:CC21   8   8   BEQ $3C:CC58      ; Require +0F bit six.
3C:CC23   8   8   LDA #$51
3C:CC25   8   8   JSL $01802B
3C:CC29   8   8   JSR $CE01         ; Request the steering variant.
3C:CC2C   8   8   INC $3C           ; Latch on either success or failure.
3C:CC2E   8   8   LDA $0F
3C:CC30   8   8   BPL $3C:CC58      ; Wait for bit seven.
3C:CC32   8   8   REP #$20
```

### 3C:CC34

First steering launch opportunity.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC34  16   8   LDA $09DD
3C:CC37  16   8   CMP $05
3C:CC39  16   8   SEP #$20          ; Select 8-bit accumulator and 8-bit indices.
```

### 3C:CC3B

First steering launch opportunity.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC3B   8   8   BCC $3C:CC48      ; A player to the left selects the straight sequence.
3C:CC3D   8   8   LDA #$04
3C:CC3F   8   8   STA $39           ; Otherwise set four cycles.
3C:CC41   8   8   LDA #$0A
3C:CC43   8   8   STA $03           ; Select the repeated steering attack.
3C:CC45   8   8   STZ $3C
3C:CC47   8   8   RTS
```

### 3C:CC48

Straight sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC48   8   8   LDA #$02
3C:CC4A   8   8   STA $03
3C:CC4C   8   8   LDA #$78
3C:CC4E   8   8   STA $39           ; Initialize a 120-visit countdown.
3C:CC50   8   8   STZ $3C
3C:CC52   8   8   LDA #$01
3C:CC54   8   8   JSL $04B967
3C:CC58   8   8   RTS
```

### 3C:CC59

Start straight launch window.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC59   8   8   LDA $0F
3C:CC5B   8   8   BPL $3C:CC69
3C:CC5D   8   8   LDA #$04
3C:CC5F   8   8   STA $03           ; Negative marker selects subphase four.
3C:CC61   8   8   STZ $3C
3C:CC63   8   8   LDA #$02
3C:CC65   8   8   JSL $04B967
3C:CC69   8   8   RTS
```

### 3C:CC6A

Straight launch gate.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC6A   8   8   DEC $39
3C:CC6C   8   8   BEQ $3C:CC8A      ; Decrement first. On zero skip launch.
3C:CC6E   8   8   LDA $3C
3C:CC70   8   8   BNE $3C:CC83      ; After an attempt wait for the marker reset.
3C:CC72   8   8   LDA $0F
3C:CC74   8   8   BIT #$40
3C:CC76   8   8   BEQ $3C:CC89      ; Require bit six.
3C:CC78   8   8   INC $3C           ; Latch before allocation.
3C:CC7A   8   8   LDA #$70
3C:CC7C   8   8   JSL $01802B
3C:CC80   8   8   JMP $CDE4         ; Tail-jump to the straight producer.
```

### 3C:CC83

Rearm the straight launch.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC83   8   8   LDA $0F
3C:CC85   8   8   BPL $3C:CC89
3C:CC87   8   8   STZ $3C           ; A negative marker permits another attempt on a later visit.
3C:CC89   8   8   RTS
```

### 3C:CC8A

End straight window.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC8A   8   8   STZ $3C
3C:CC8C   8   8   LDA #$06
3C:CC8E   8   8   STA $03           ; Advance to subphase six.
3C:CC90   8   8   LDA #$18
3C:CC92   8   8   JSL $04B967
3C:CC96   8   8   RTS
```

### 3C:CC97

Wait for next marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:CC97   8   8   LDA $0F
3C:CC99   8   8   BPL $3C:CCA7
3C:CC9B   8   8   LDA #$08
3C:CC9D   8   8   STA $03           ; A negative marker leads to subphase eight.
3C:CC9F   8   8   STZ $3C
3C:CCA1   8   8   LDA #$03
3C:CCA3   8   8   JSL $04B967
3C:CCA7   8   8   RTS
```

### 3C:CCA8

Final steering opportunity.

```asm
; Source    M   X   Instruction       Interpretation
3C:CCA8   8   8   LDA $3C
3C:CCAA   8   8   BNE $3C:CCBD
3C:CCAC   8   8   LDA $0F
3C:CCAE   8   8   BIT #$40
3C:CCB0   8   8   BEQ $3C:CCC7      ; Require bit six while unlatched.
3C:CCB2   8   8   LDA #$51
3C:CCB4   8   8   JSL $01802B
3C:CCB8   8   8   JSR $CE01         ; Use the same steering producer.
3C:CCBB   8   8   INC $3C           ; Latch regardless of success.
3C:CCBD   8   8   LDA $0F
3C:CCBF   8   8   BPL $3C:CCC7
3C:CCC1   8   8   STZ $02           ; Negative marker returns to movement.
3C:CCC3   8   8   STZ $03
3C:CCC5   8   8   STZ $3C
3C:CCC7   8   8   RTS
```

### 3C:CCC8

Repeated steering sequence.

```asm
; Source    M   X   Instruction       Interpretation
3C:CCC8   8   8   LDA $3C
3C:CCCA   8   8   BNE $3C:CCDD
3C:CCCC   8   8   LDA $0F
3C:CCCE   8   8   BIT #$40
3C:CCD0   8   8   BEQ $3C:CCEB      ; Require bit six.
3C:CCD2   8   8   LDA #$51
3C:CCD4   8   8   JSL $01802B
3C:CCD8   8   8   JSR $CE01         ; Attempt one steering projectile.
3C:CCDB   8   8   INC $3C           ; Latch regardless of success.
3C:CCDD   8   8   LDA $0F
3C:CCDF   8   8   BPL $3C:CCEB
3C:CCE1   8   8   STZ $3C
3C:CCE3   8   8   DEC $39           ; Negative marker consumes a cycle and rearms.
3C:CCE5   8   8   BNE $3C:CCEB
3C:CCE7   8   8   STZ $02           ; Resume movement after four completed cycles.
3C:CCE9   8   8   STZ $03
3C:CCEB   8   8   RTS
```

### 3C:CDA7

Auxiliary effect before the straight shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDA7   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 3C:CDA9

Auxiliary effect before the straight shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDA9  16   8   LDA #$FFF0
3C:CDAC  16   8   STA $0000         ; Supply offsets minus sixteen and plus six.
3C:CDAF  16   8   LDA #$0006
3C:CDB2  16   8   STA $0002
3C:CDB5  16   8   STZ $0004         ; Zero both velocity words.
3C:CDB8  16   8   STZ $0006
3C:CDBB  16   8   SEP #$20
```

### 3C:CDBD

Auxiliary effect before the straight shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDBD   8   8   JSL $02DF8A       ; Request a small effect independently of projectile availability.
3C:CDC1   8   8   RTS
```

### 3C:CDE4

Straight producer.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDE4   8   8   JSR $CDA7         ; Request the auxiliary effect first.
3C:CDE7   8   8   REP #$10
```

### 3C:CDE9

Straight producer.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDE9   8  16   JSL $02D8DE       ; Request a projectile slot.
3C:CDED   8  16   BNE $3C:CDFE      ; Failure bypasses initialization and parameter writes.
3C:CDEF   8  16   JSR $CE13         ; Common initializer.
3C:CDF2   8  16   LDA $0B
3C:CDF4   8  16   STA $000B,X       ; Copy the full parent parameter.
3C:CDF7   8  16   AND #$3F
3C:CDF9   8  16   STA $0B           ; Only the parent is masked to six bits.
3C:CDFB   8  16   STZ $003A,X       ; Choose variant zero.
3C:CDFE   8  16   SEP #$10          ; Shared return with byte indices.
```

### 3C:CE00

Straight producer.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE00   8   8   RTS               ; Straight producer.
```

### 3C:CE01

Steering producer.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE01   8   8   REP #$10          ; Select 8-bit accumulator and 16-bit indices.
```

### 3C:CE03

Steering producer.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE03   8  16   JSL $02D8DE       ; Request a projectile slot.
3C:CE07   8  16   BNE $3C:CDFE      ; No slot exits via the shared SEP.
3C:CE09   8  16   JSR $CE13         ; Use identical activity, ID and parent writes.
3C:CE0C   8  16   LDA #$02
3C:CE0E   8  16   STA $003A,X       ; Choose variant two. No parameter store on this path.
3C:CE11   8  16   BRA $3C:CDFE
```

### 3C:CE13

Shared child initialization.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE13   8  16   REP #$10
3C:CE15   8  16   INC $0000,X       ; Mark the new slot active.
3C:CE18   8  16   LDA #$29
3C:CE1A   8  16   STA $000A,X       ; Write projectile ID $29.
3C:CE1D   8  16   LDA $38
3C:CE1F   8  16   STA $0011,X       ; Copy parent +38 into child +11.
3C:CE22   8  16   LDA $18
3C:CE24   8  16   STA $0018,X       ; Copy +18.
3C:CE27   8  16   LDA $16
3C:CE29   8  16   STA $0016,X       ; Copy +16.
3C:CE2C   8  16   REP #$20
```

### 3C:CE2E

Shared child initialization.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE2E  16  16   TDC
3C:CE2F  16  16   STA $0036,X       ; Store the 16-bit direct page of the parent in child +36.
3C:CE32  16  16   SEP #$20
```

### 3C:CE34

Shared child initialization.

```asm
; Source    M   X   Instruction       Interpretation
3C:CE34   8  16   RTS               ; Shared child initialization.
```

### 02:D8DE

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Select 16-bit accumulator and 16-bit indices.
```

### 02:D8E0

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8E0  16  16   LDX #$1318        ; First candidate $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; Zero leading word means free.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Step by $40.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Exclusive end $1518.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
```

### 02:D8F5

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F5   8  16   LDA #$01          ; Return M8 X16 and Z clear on failure.
02:D8F7   8  16   RTL
```

### 02:D8F8

Free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Select 8-bit accumulator and 16-bit indices.
```

### 02:D8FA

Free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize +28 to three.
02:D8FF   8  16   SEP #$22          ; Force Z set with wide X still pointing to the slot.
02:D901   8  16   RTL
```

### 3C:CD96

Disambiguate the other ID $29.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD96   8   8   REP #$10          ; Select 8-bit accumulator and 16-bit indices.
```

### 3C:CD98

Disambiguate the other ID $29.

```asm
; Source    M   X   Instruction       Interpretation
3C:CD98   8  16   JSL $02D859       ; This allocator searches $1818 instead of $1318.
3C:CD9C   8  16   BNE $3C:CDA4
3C:CD9E   8  16   JSR $CDC2         ; Populate the smaller record only on success.
3C:CDA1   8  16   STZ $000B,X
3C:CDA4   8  16   SEP #$30
```

### 3C:CDA6

Disambiguate the other ID $29.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDA6   8   8   RTS               ; Disambiguate the other ID $29.
```

### 3C:CDC2

Separate small record.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDC2   8  16   REP #$10
3C:CDC4   8  16   INC $0000,X
3C:CDC7   8  16   LDA #$29
3C:CDC9   8  16   STA $000A,X       ; Same numeric ID in the smaller pool.
3C:CDCC   8  16   LDA $16
3C:CDCE   8  16   STA $0016,X
3C:CDD1   8  16   LDA $18
3C:CDD3   8  16   STA $0018,X
3C:CDD6   8  16   LDA #$06
3C:CDD8   8  16   STA $0012,X
3C:CDDB   8  16   REP #$20
```

### 3C:CDDD

Separate small record.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDDD  16  16   TDC
3C:CDDE  16  16   STA $001E,X       ; Local parent reference is at +1E here.
3C:CDE1  16  16   SEP #$20
```

### 3C:CDE3

Separate small record.

```asm
; Source    M   X   Instruction       Interpretation
3C:CDE3   8  16   RTS               ; Separate small record.
```

### 02:D859

Small-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Select 16-bit accumulator and 16-bit indices.
```

### 02:D85B

Small-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D85B  16  16   LDX #$1818        ; Search from $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Free leading word.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Stride $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Exclusive end $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
```

### 02:D870

Small-slot allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D870   8  16   LDA #$01          ; Return one if full.
02:D872   8  16   RTL
```

### 02:D8C1

Small-slot success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z with M8 X16.
```

### 02:D8C3

Small-slot success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C3   8  16   RTL               ; Small-slot success.
```

### 02:D78E

Move in fixed point.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D791

Move in fixed point.

```asm
; Source    M   X   Instruction       Interpretation
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add horizontal velocity to fraction and low integer byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
```

### 02:D799

Move in fixed point.

```asm
; Source    M   X   Instruction       Interpretation
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Extend sign while retaining carry.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Finish X.
02:D7A4   8   8   REP #$20
```

### 02:D7A6

Move in fixed point.

```asm
; Source    M   X   Instruction       Interpretation
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract positive-up Y velocity.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
```

### 02:D7AF

Move in fixed point.

```asm
; Source    M   X   Instruction       Interpretation
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate borrow with sign extension.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore entry status.
```

### 02:D7C1

Movement return.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Movement return.
```

### 04:D308

Prepare the targeting vector.

```asm
; Source    M   X   Instruction       Interpretation
04:D308   8   8   PHP
04:D309   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 04:D30B

Prepare the targeting vector.

```asm
; Source    M   X   Instruction       Interpretation
04:D30B  16   8   LDA $05
04:D30D  16   8   STA $0000         ; Integer actor X and Y go to absolute scratch zero and two.
04:D310  16   8   LDA $08
04:D312  16   8   STA $0002
04:D315  16   8   LDA $09DD
04:D318  16   8   STA $0004         ; Player X and Y go to four and six.
04:D31B  16   8   LDA $09E0
04:D31E  16   8   STA $0006
04:D321  16   8   BRA $04:D326
```

### 04:D326

Quantize a heading to 32 sectors.

```asm
; Source    M   X   Instruction       Interpretation
04:D326  16   8   SEP #$10
04:D328  16   8   PHD
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Set D to zero for scratch access.
04:D32D  16   8   LDX #$00
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Delta X is player minus actor.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; A negative X adds $20 to the table index.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Delta Y is actor minus player so up is positive.
04:D349  16   8   STA $0A
04:D34B  16   8   BPL $04:D359
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; Negative Y adds $10.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D      ; If magnitude Y is at least X keep the axes.
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A
04:D364  16   8   PLA
04:D365  16   8   STA $08
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; Otherwise swap and add eight.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08           ; Store eight times the smaller magnitude using word arithmetic.
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A
04:D377  16   8   STA $0C           ; Use twice the major magnitude as a step.
04:D379  16   8   LDY #$04
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C      ; Stop when the running odd multiple of the major magnitude reaches the scaled minor.
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C
04:D386  16   8   STA $0A
04:D388  16   8   INX               ; At most four additional indices.
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B
04:D38C  16   8   PLD               ; Restore the caller's direct page.
04:D38D  16   8   SEP #$20
```

### 04:D38F

Quantize a heading to 32 sectors.

```asm
; Source    M   X   Instruction       Interpretation
04:D38F   8   8   LDA $B42C,X       ; Read one byte at $06:B42C plus the octant and step. Identical coordinates yield direction zero.
04:D392   8   8   PLP               ; Restore status. The caller compares the returned A explicitly.
```

### 04:D393

Targeting return.

```asm
; Source    M   X   Instruction       Interpretation
04:D393   8   8   RTL               ; Targeting return.
```

### 02:E11F

Turn from the current sector.

```asm
; Source    M   X   Instruction       Interpretation
02:E11F   8   8   PHP
02:E120   8   8   SEP #$20
02:E122   8   8   LDA $0000
02:E125   8   8   SEC
02:E126   8   8   SBC $0002         ; Compute desired minus current.
02:E129   8   8   BIT #$0F
02:E12B   8   8   BEQ $02:E137      ; A low nibble of zero increments, including a difference of sixteen. The caller filtered equal headings.
02:E12D   8   8   BIT #$10
02:E12F   8   8   BEQ $02:E137      ; Differences one through fifteen modulo 32 increment.
02:E131   8   8   LDA $0002
02:E134   8   8   DEC A             ; Differences seventeen through thirty-one decrement.
02:E135   8   8   BRA $02:E13B
```

### 02:E137

Wrap the new direction.

```asm
; Source    M   X   Instruction       Interpretation
02:E137   8   8   LDA $0002
02:E13A   8   8   INC A             ; Increment current.
02:E13B   8   8   AND #$1F          ; Keep five bits.
02:E13D   8   8   PLP               ; Restore original flags.
```

### 02:E13E

Turn return.

```asm
; Source    M   X   Instruction       Interpretation
02:E13E   8   8   RTL               ; Turn return.
```

### 02:E1B6

Periodic effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:E1B6   8   8   REP #$10          ; Select 8-bit accumulator and 16-bit indices.
```

### 02:E1B8

Periodic effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:E1B8   8  16   JSL $02D859
02:E1BC   8  16   BNE $02:E1FA      ; If full skip all writes.
02:E1BE   8  16   INC $0000,X
02:E1C1   8  16   LDA #$10
02:E1C3   8  16   STA $000A,X       ; Small ID $10.
02:E1C6   8  16   LDA #$02
02:E1C8   8  16   STA $0001,X       ; Set routine and submission selector two.
02:E1CB   8  16   STA $0012,X
02:E1CE   8  16   LDA #$17
02:E1D0   8  16   STA $0016,X
02:E1D3   8  16   LDA #$34
02:E1D5   8  16   STA $0011,X
02:E1D8   8  16   STZ $0018,X
02:E1DB   8  16   REP #$21
```

### 02:E1DD

Periodic effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:E1DD  16  16   LDA $05
02:E1DF  16  16   ADC $0000
02:E1E2  16  16   STA $0005,X       ; Moved X plus signed offset.
02:E1E5  16  16   LDA $08
02:E1E7  16  16   CLC
02:E1E8  16  16   ADC $0002
02:E1EB  16  16   STA $0008,X       ; Moved Y plus signed offset.
02:E1EE  16  16   PHD
02:E1EF  16  16   TXA
02:E1F0  16  16   TCD               ; Use child D for the control call.
02:E1F1  16  16   SEP #$20
```

### 02:E1F3

Periodic effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:E1F3   8  16   LDA #$00
02:E1F5   8  16   JSL $04B967
02:E1F9   8  16   PLD               ; Restore parent D.
02:E1FA   8  16   SEP #$30          ; Return byte registers.
```

### 02:E1FC

Periodic effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:E1FC   8   8   RTL               ; Periodic effect allocation.
```

### 04:D6E0

Terminal effect request.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Signal an event.
04:D6E7   8   8   REP #$20
```

### 04:D6E9

Terminal effect request.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Stage X and Y.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Stage selectors $08 and $05.
04:D6F9  16   8   BRA $04:D6AF
```

### 04:D6AF

Terminal effect attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10          ; Select 16-bit accumulator and 16-bit indices.
```

### 04:D6B1

Terminal effect attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:D6B1  16  16   SEP #$20          ; Select 8-bit accumulator and 16-bit indices.
```

### 04:D6B3

Terminal effect attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:D6B3   8  16   JSL $02D859
04:D6B7   8  16   BNE $04:D6DE      ; No free slot skips writes. Restore status on both paths.
04:D6B9   8  16   INC $0000,X
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Small ID two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Set parameter five.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
```

### 04:D6D2

Terminal effect attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Copy Y.
04:D6DE  16  16   PLP
```

### 04:D6DF

Terminal effect return.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; Terminal effect return.
```

### 04:CB31

Check contact eligibility.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Select 8-bit accumulator and 16-bit indices.
```

### 04:CB33

Check contact eligibility.

```asm
; Source    M   X   Instruction       Interpretation
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; Nonzero +27 continues.
04:CB37   8  16   JMP $CBBF         ; Otherwise return zero.
```

### 04:CB3A

Player contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Require +0E before this visit's submission.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; Global veto.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; Either alternate flag selects the other record.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8        ; Player slot.
04:CB50   8  16   JSL $04CC5C
04:CB54   8  16   BCC $04:CB6F      ; Carry clear means no overlap.
04:CB56   8  16   JMP $CD6A         ; Delegate the result on overlap.
```

### 04:CB59

Alternate record.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F
04:CB63   8  16   LDX #$0CC8        ; Check $0CC8 when active and uninhibited.
04:CB66   8  16   JSL $04CC5C
04:CB6A   8  16   BCC $04:CB6F
04:CB6C   8  16   JMP $CE8F         ; Handle alternate contact.
```

### 04:CB6F

No player contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Select 8-bit accumulator and 8-bit indices.
```

### 04:CB71

No player contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CB71   8   8   LDA #$00          ; Return zero with byte indices.
04:CB73   8   8   RTL
```

### 04:CB74

Weapon contact scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Select 8-bit accumulator and 16-bit indices.
```

### 04:CB76

Weapon contact scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Strip bit seven from +27.
04:CB7C   8  16   BEQ $04:CBBF
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; Skip if inhibited.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; Require prior +0E.
04:CB86   8  16   LDX #$10D8        ; First weapon slot.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip inhibited weapons.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; Extra gate for ID $12.
04:CBA0   8  16   BRA $04:CBAA
```

### 04:CBA2

Weapon filtering.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; IDs $0C and $15 end the search here.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF
04:CBAA   8  16   JSL $04CC5C
04:CBAE   8  16   BCC $04:CBB3      ; No overlap advances.
04:CBB0   8  16   JMP $CEDC         ; Delegate damage on overlap.
```

### 04:CBB3

Advance the weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Select 16-bit accumulator and 16-bit indices.
```

### 04:CBB5

Advance the weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Step $40.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318
04:CBBD  16  16   BCC $04:CB89      ; Stop before $1318.
04:CBBF  16  16   SEP #$30          ; Other early exits also arrive with byte A.
```

### 04:CBC1

Advance the weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CBC1   8   8   LDA #$00          ; No match returns zero.
04:CBC3   8   8   RTL
```

### 02:D636

Clip around the camera.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D638

Clip around the camera.

```asm
; Source    M   X   Instruction       Interpretation
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject unsigned X minus camera X plus 32 at or above 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept analogous Y below 288.
02:D656  16   8   SEP #$20
```

### 02:D658

Clip around the camera.

```asm
; Source    M   X   Instruction       Interpretation
02:D658   8   8   STZ $0E           ; Clear eligibility outside either bound.
02:D65A   8   8   RTL
```

### 02:D65B

Shared submission.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Ordinary clipping arrives with word A. Steering can enter directly with byte A.
```

### 02:D65D

Shared submission.

```asm
; Source    M   X   Instruction       Interpretation
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Select by +12.
```

### 02:D933

Reset the slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Select 16-bit accumulator and 8-bit indices.
```

### 02:D935

Reset the slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D935  16   8   STZ $00           ; Clear +00 and +01.
02:D937  16   8   STZ $02           ; Clear +02 and +03.
02:D939  16   8   STZ $0E           ; Clear +0E and +0F.
02:D93B  16   8   STZ $2C           ; Clear +2C and +2D only. No global count update here.
02:D93D  16   8   SEP #$20
```

### 02:D93F

Reset the slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D93F   8   8   RTL               ; Reset the slot.
```

### 02:DB3F

Shared exceptional reaction.

```asm
; Source    M   X   Instruction       Interpretation
02:DB3F   8   8   LDA $33
02:DB41   8   8   AND #$07          ; Low three bits minus one, doubled, select a word.
02:DB43   8   8   DEC A
02:DB44   8   8   ASL A
02:DB45   8   8   TAX
02:DB46   8   8   LDA $33
02:DB48   8   8   AND #$18          ; Bits three and four select a subcase.
02:DB4A   8   8   LSR A
02:DB4B   8   8   LSR A
02:DB4C   8   8   STA $0000
02:DB4F   8   8   PHP
02:DB50   8   8   JSR ($DB6C,X)     ; No local range check. Five words precede the first target.
02:DB53   8   8   BCS $02:DB58      ; Carry set requests camera processing.
02:DB55   8   8   PLP
```

### 02:DB56

Skip submission when carry was clear.

```asm
; Source    M   X   Instruction       Interpretation
02:DB56   8   8   BRA $02:DB5D      ; Skip submission when carry was clear.
```

### 02:DB58

Restore status before submission.

```asm
; Source    M   X   Instruction       Interpretation
02:DB58   8   8   PLP               ; Restore status before submission.
```

### 02:DB59

Shared reaction range check.

```asm
; Source    M   X   Instruction       Interpretation
02:DB59   8   8   JSL $02D636
02:DB5D   8   8   JSL $02D58A
02:DB61   8   8   BCC $02:DB6B      ; Carry clear keeps the current routine.
02:DB63   8   8   LDA #$04
02:DB65   8   8   STA $01           ; Otherwise choose cleanup.
02:DB67   8   8   LDA #$40
02:DB69   8   8   TRB $33           ; Clear bit six of +33.
02:DB6B   8   8   RTL
```

### 02:DDF6

Alternate shared reaction entry.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Clear a long-addressed flag.
02:DDFC   8   8   BRA $02:DE04      ; Continue in the shared service.
```

## Sources

- `tools/parity/native_dispatch.py`
- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-code/x3/x3-actor-snow-rider.md`
- `docs/parity/x3-gravity-well/README.md`
- `tools/parity/native_placements.py`

## Open questions

- The only supplied family three $51 tuple is stage $0A index 45 with parameter zero at ($0A80,$02A0). This anchors the parent, not a direct projectile placement. No actor name, first firing time or actual stage execution is inferred.
- Data tables assume DB $06, consistent with the shared targeting and collision services. Short program pointers stay in their caller's bank. The straight producer copies the full +0B before masking its own field. The steering producer leaves child +0B untouched. Only offsets zero and two are supported by the visible fallback table. The values entering exceptional states and the behavior of reused fractions or stale flags are unresolved.
- Timer ranges count uninterrupted controller visits. Contact logic, parent termination or the restricted pass can shorten or suspend the sequence. The full set of external writers to $1F54, the damage-specific handlers beyond the shared selectors and other parents have not been exhaustively checked. Managed integration and runtime equivalence were not tested.
