# X3 — Shared boss and projectile reaction at $02:DDFE

X3 USA revision 00, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. All ten supplied direct calls use byte A and indexes, entering from actor mode $0A. Thirty direct long-call sites were checked in the local image. The service sets $7F:CFE0 to skip the visibility handling used by $02:DDF6. It restores flags, reads the current weapon selector and updates the caller record. D below $1318 uses a wrapped eight-bit statistic index. Higher D copies +$10 to +$11. Selector $10 reaches the shared weapon scan only when the countdown is still nonzero, so the scan can mask HP but always takes its early zero return. Selector four can copy full coordinates, copy just low bytes or select mode four without zeroing HP. Most assigned callers branch on the stored mode. Volt Kurageil additionally checks parameter and HP. Projectile and attachment continuations show why callers must be treated separately.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Affected actor or projectile, direct page D | +$01 | 1 | Outer mode. Qualifying responses can select two or four, or leave the old mode unchanged. Actor mode ten is the dispatch source at the ten assigned sites. Projectile $2B also uses the entry at mode eight. | `04:CF95`, `04:D022`, `02:DE37`, `02:DE45`, `02:DE5D`, `02:DE9E`, `39:AE43`, `13:E4BA` |
| Affected actor or projectile, direct page D | +$02 | 1 | Local action. Linked status can overwrite it even when HP stays unchanged. The ordinary defeat path clears it. | `02:DE7A`, `02:DE5F` |
| Affected actor or projectile, direct page D | +$05 | 2 | Integer X. With link bit six clear and nonzero linked status, the high byte stays unchanged. | `02:DE81` |
| Affected actor or projectile, direct page D | +$08 | 2 | Integer Y, subject to the same conditional width. | `02:DE86` |
| Affected actor or projectile, direct page D | +$0A | 1 | Actor ID for D below $1318. Multiply ID minus one by five using byte arithmetic. | `02:DEBA`, `02:DEC3` |
| Affected actor or projectile, direct page D | +$10 | 1 | Source for the entire flags byte at D at least $1318. | `02:DEB2` |
| Affected actor or projectile, direct page D | +$11 | 1 | Display flags. Overwritten or merged according to D. A surviving subtraction clears bits one to three. | `02:DEB4`, `02:DED1`, `02:DE55` |
| Affected actor or projectile, direct page D | +$27 | 1 | HP and marker bits. Ordinary subtraction uses bit six as its trigger, masks to six bits first and tests zero and result bit seven. The scan strips bit seven even on early return. | `02:DE12`, `02:DE1C`, `02:DE23`, `02:DE31`, `02:DE3F`, `02:DE59`, `04:CB7A` |
| Affected actor or projectile, direct page D | +$30 | 1 | Countdown. From 16, uninterrupted ordinary decrements resume on visit 17 and selector $10 expires on visit 16. Starting at zero selects immediate ordinary release or a wrap to $FF for selector $10. Values $81 through $FF already yield a negative first result on the ordinary path. | `04:CF85`, `04:CF91`, `02:DE16`, `02:DE2B`, `02:DE33`, `02:DE3B`, `04:CB7E` |
| Affected actor or projectile, direct page D | +$33 | 2 | Overlaid storage. Some contacts write a subtraction byte and leave the adjacent byte alone. Reciprocal linking writes a whole weapon slot address. The selected service branch determines the interpretation. | `04:CF81`, `04:D028`, `02:DE21`, `02:DE63`, `02:DE69` |
| Weapon record addressed by X | +$00 | 1 | Bit six selects a full position copy independent of status. The linked path does not test the whole activity byte for zero. | `02:DE6B`, `02:DE6E` |
| Weapon record addressed by X | +$05 | 2 | Integer X source read as a word or low byte. | `02:DE7E` |
| Weapon record addressed by X | +$08 | 2 | Integer Y source read as a word or low byte. | `02:DE83` |
| Weapon record addressed by X | +$0A | 1 | Incoming weapon ID controlling response setup, distinct from the later live selector. | `04:CF6A` |
| Weapon record addressed by X | +$0E | 1 | Full linked status copied into actor +$02 only on the bit-six-clear branch. A zero byte exits through $02:DE9C. | `02:DE77`, `02:DE7A` |
| Weapon record addressed by X | +$38 | 2 | Address of the affected actor stored by both preparation paths. | `04:CF9A`, `04:D02B` |
| Shared low WRAM | $0A0B | 1 | Player +$33. Current selector $04 follows a link, $10 tests the timer for zero, other values use the HP marker or sign test. | `02:DE07`, `02:DE0C`, `02:DE10` |
| Shared long WRAM | $7FCFE0 | 1 | The long WRAM byte controls visibility handling across callers. $02:DDFE sets it to one to bypass that handling, and $02:DDF6 clears it. | `02:DDF8`, `02:DE00`, `02:DE8A` |
| Scratch in low WRAM | $0000 | 1 | Byte temporary for ID minus one in the flag helper. | `02:DEBD`, `02:DEC3` |
| ROM, normal DB $06 | $E28F | 256 | Second byte of nominal five-byte records, accessed with an eight-bit offset. The reachable byte window ends at $E38E. ID $48 uses $E2F2 here and $E3F2 in the ordinary initializer. | `02:DEC7` |
| Long WRAM | $7F8300 | 256 | Flag lookup indexed by the byte loaded from the wrapped ROM window. Only bits one through three are merged. | `02:DECB`, `02:DECF`, `02:DED1` |
| Shared low WRAM | $1F54 | 1 | Some dependents consult the published owner mode after this service. | `08:ABCF`, `08:AFC3`, `32:F3DC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:DE05` | `A7 DE` | `02` | `02:DEA7` | `02:DE04` | Program-bank flag restoration service. |
| `02:DE4A` | `74 CB 04` | encoded | `04:CB74` | `02:DE49` | Weapon scan, gated by the same +$30 countdown. |
| `02:DE91` | `36 D6 02` | encoded | `02:D636` | `02:DE90` | Submit for the $DDF6 entry. |
| `02:DE95` | `8A D5 02` | encoded | `02:D58A` | `02:DE94` | Range service returns carry set outside the admission window. |
| `02:DEA4` | `A7 DE` | `02` | `02:DEA7` | `02:DEA3` | Program-bank word for the same flag helper. |
| `13:E4A2` | `B6 E4` | `13` | `13:E4B6` | `13:E495` | Toxic Seahorse mode $0A word in the program bank. |
| `07:8F54` | `68 8F` | `07` | `07:8F68` | `07:8F47` | Bit mode $0A word in the program bank. |
| `3C:C455` | `69 C4` | `3C` | `3C:C469` | `3C:C448` | Byte mode $0A word in the program bank. |
| `13:D59D` | `F7 D5` | `13` | `13:D5F7` | `13:D590` | Dr. Doppler mode $0A word in the program bank. |
| `3C:B60D` | `BE B8` | `3C` | `3C:B8BE` | `3C:B5FF` | Volt Kurageil mode $0A word in the program bank. |
| `3C:CA34` | `14 CB` | `3C` | `3C:CB14` | `3C:CA27` | REX-2000 mode $0A word in the program bank. |
| `03:D04C` | `66 D0` | `03` | `03:D066` | `03:D03F` | Crush Crawfish mode $0A word in the program bank. |
| `3F:E5F3` | `07 E6` | `3F` | `3F:E607` | `3F:E5E6` | Tunnel Rhino mode $0A word in the program bank. |
| `13:EA76` | `8A EA` | `13` | `13:EA8A` | `13:EA69` | Volt Catfish mode $0A word in the program bank. |
| `13:F24A` | `5E F2` | `13` | `13:F25E` | `13:F23D` | Gravity Beetle mode $0A word in the program bank. |
| `13:C60D` | `9E C7` | `13` | `13:C79E` | `13:C5FF` | Press Disposer mode $0A word in the program bank. |
| `13:E4B7` | `FE DD 02` | encoded | `02:DDFE` | `13:E4B6` | Toxic Seahorse reaction service. |
| `13:E4C1` | `99 E6` | `13` | `13:E699` | `13:E4C0` | Mode-four target. |
| `13:E4C4` | `41 E6` | `13` | `13:E641` | `13:E4C3` | Active target. |
| `07:8F69` | `FE DD 02` | encoded | `02:DDFE` | `07:8F68` | Bit reaction service. |
| `07:8F73` | `4D 91` | `07` | `07:914D` | `07:8F72` | Mode-four target. |
| `07:8F76` | `16 91` | `07` | `07:9116` | `07:8F75` | Active target. |
| `3C:C46A` | `FE DD 02` | encoded | `02:DDFE` | `3C:C469` | Byte reaction service. |
| `3C:C474` | `6F C6` | `3C` | `3C:C66F` | `3C:C473` | Mode-four target. |
| `3C:C477` | `36 C6` | `3C` | `3C:C636` | `3C:C476` | Active target. |
| `13:D5F8` | `FE DD 02` | encoded | `02:DDFE` | `13:D5F7` | Dr. Doppler reaction service. |
| `13:D602` | `99 D7` | `13` | `13:D799` | `13:D601` | Mode-four target. |
| `13:D605` | `62 D7` | `13` | `13:D762` | `13:D604` | Active target. |
| `03:D067` | `FE DD 02` | encoded | `02:DDFE` | `03:D066` | Crush Crawfish reaction service. |
| `03:D071` | `44 D2` | `03` | `03:D244` | `03:D070` | Mode-four target. |
| `03:D074` | `E2 D1 03` | encoded | `03:D1E2` | `03:D073` | Active target. |
| `3F:E608` | `FE DD 02` | encoded | `02:DDFE` | `3F:E607` | Tunnel Rhino reaction service. |
| `3F:E612` | `C8 E7` | `3F` | `3F:E7C8` | `3F:E611` | Mode-four target. |
| `3F:E615` | `93 E7` | `3F` | `3F:E793` | `3F:E614` | Active target. |
| `13:EA8B` | `FE DD 02` | encoded | `02:DDFE` | `13:EA8A` | Volt Catfish reaction service. |
| `13:EA95` | `4C EC` | `13` | `13:EC4C` | `13:EA94` | Mode-four target. |
| `13:EA98` | `EC EB` | `13` | `13:EBEC` | `13:EA97` | Active target. |
| `13:F25F` | `FE DD 02` | encoded | `02:DDFE` | `13:F25E` | Gravity Beetle reaction service. |
| `13:F269` | `57 F4` | `13` | `13:F457` | `13:F268` | Mode-four target. |
| `13:F26C` | `EA F3` | `13` | `13:F3EA` | `13:F26B` | Active target. |
| `03:C887` | `FE DD 02` | encoded | `02:DDFE` | `03:C886` | Actor $52 reaction service. |
| `03:C891` | `34 CA` | `03` | `03:CA34` | `03:C890` | Mode-four target. |
| `03:C894` | `F7 C9` | `03` | `03:C9F7` | `03:C893` | Active target. |
| `05:8E38` | `FE DD 02` | encoded | `02:DDFE` | `05:8E37` | Actor $5D reaction service. |
| `05:8E42` | `C5 8F` | `05` | `05:8FC5` | `05:8E41` | Mode-four target. |
| `05:8E45` | `8E 8F` | `05` | `05:8F8E` | `05:8E44` | Active target. |
| `05:93C2` | `FE DD 02` | encoded | `02:DDFE` | `05:93C1` | Actor $5E reaction service. |
| `05:93CC` | `4F 95` | `05` | `05:954F` | `05:93CB` | Mode-four target. |
| `05:93CF` | `18 95` | `05` | `05:9518` | `05:93CE` | Active target. |
| `05:9928` | `FE DD 02` | encoded | `02:DDFE` | `05:9927` | Actor $5F reaction service. |
| `05:9932` | `83 9B` | `05` | `05:9B83` | `05:9931` | Mode-four target. |
| `05:9935` | `4D 9B` | `05` | `05:9B4D` | `05:9934` | Active target. |
| `05:AB54` | `FE DD 02` | encoded | `02:DDFE` | `05:AB53` | Actor $63 reaction service. |
| `05:AB5E` | `9D AC` | `05` | `05:AC9D` | `05:AB5D` | Mode-four target. |
| `05:AB61` | `66 AC` | `05` | `05:AC66` | `05:AB60` | Active target. |
| `07:9498` | `FE DD 02` | encoded | `02:DDFE` | `07:9497` | Actor $49 reaction service. |
| `07:94A2` | `EA 95` | `07` | `07:95EA` | `07:94A1` | Mode-four target. |
| `07:94A5` | `B7 95` | `07` | `07:95B7` | `07:94A4` | Active target. |
| `08:9216` | `FE DD 02` | encoded | `02:DDFE` | `08:9215` | Actor $5B reaction service. |
| `08:9220` | `29 93` | `08` | `08:9329` | `08:921F` | Mode-four target. |
| `08:9223` | `F6 92 08` | encoded | `08:92F6` | `08:9222` | Active target. |
| `13:DCC6` | `FE DD 02` | encoded | `02:DDFE` | `13:DCC5` | Actor $56 reaction service. |
| `13:DCD0` | `95 DE` | `13` | `13:DE95` | `13:DCCF` | Mode-four target. |
| `13:DCD3` | `40 DE` | `13` | `13:DE40` | `13:DCD2` | Active target. |
| `39:9C65` | `FE DD 02` | encoded | `02:DDFE` | `39:9C64` | Actor $53 reaction service. |
| `39:9C6F` | `4D 9E` | `39` | `39:9E4D` | `39:9C6E` | Mode-four target. |
| `39:9C72` | `F6 9D` | `39` | `39:9DF6` | `39:9C71` | Active target. |
| `3C:BEF2` | `FE DD 02` | encoded | `02:DDFE` | `3C:BEF1` | Actor $4F reaction service. |
| `3C:BEFC` | `ED BF` | `3C` | `3C:BFED` | `3C:BEFB` | Mode-four target. |
| `3C:BEFF` | `CB BF` | `3C` | `3C:BFCB` | `3C:BEFE` | Active target. |
| `3C:CB15` | `FE DD 02` | encoded | `02:DDFE` | `3C:CB14` | REX-2000 reaction service. |
| `3C:CB1F` | `74 CB` | `3C` | `3C:CB74` | `3C:CB1E` | REX-2000 mode-four path. |
| `3C:CB22` | `D5 D8 04` | encoded | `04:D8D5` | `3C:CB21` | Player health check. |
| `3C:CB26` | `64 DF 02` | encoded | `02:DF64` | `3C:CB25` | Separate boss flash service. |
| `3C:B8BF` | `FE DD 02` | encoded | `02:DDFE` | `3C:B8BE` | Volt Kurageil reaction service. |
| `13:C79F` | `FE DD 02` | encoded | `02:DDFE` | `13:C79E` | Press Disposer reaction service. |
| `05:A301` | `FE DD 02` | encoded | `02:DDFE` | `05:A300` | Owner-linked part reaction service. |
| `05:A305` | `36 A3 05` | encoded | `05:A336` | `05:A304` | Unconditional continuation. |
| `05:A46E` | `FE DD 02` | encoded | `02:DDFE` | `05:A46D` | Stage-dependent part reaction service. |
| `05:A472` | `12 A5` | `05` | `05:A512` | `05:A471` | Unconditional continuation. |
| `05:B547` | `FE DD 02` | encoded | `02:DDFE` | `05:B546` | Parameter-driven part reaction service. |
| `05:B54B` | `DA B5` | `05` | `05:B5DA` | `05:B54A` | Unconditional continuation. |
| `07:8E2D` | `FE DD 02` | encoded | `02:DDFE` | `07:8E2C` | Actor $44 reaction service. |
| `07:8E31` | `8A 8E` | `07` | `07:8E8A` | `07:8E30` | Unconditional continuation. |
| `39:A57D` | `FE DD 02` | encoded | `02:DDFE` | `39:A57C` | Dependent part reaction service. |
| `39:A581` | `1C A6` | `39` | `39:A61C` | `39:A580` | Unconditional continuation. |
| `08:ABCC` | `FE DD 02` | encoded | `02:DDFE` | `08:ABCB` | Shared-mode-dependent response. |
| `08:ABDD` | `15 AE` | `08` | `08:AE15` | `08:ABDC` | Owner exit. |
| `08:AFC0` | `FE DD 02` | encoded | `02:DDFE` | `08:AFBF` | Global action and parameter-dependent response. |
| `32:F3D9` | `FE DD 02` | encoded | `02:DDFE` | `32:F3D8` | Actor $43 reaction service. |
| `80:F92E` | `10 FA` | `80` | `80:FA10` | `80:DCBD` | Projectile selector $2B in the bank $80 mirror. |
| `80:FA11` | `36 AE 39` | encoded | `39:AE36` | `80:FA10` | Projectile controller. |
| `39:AE3B` | `43 AE` | `39` | `39:AE43` | `39:AE38` | First projectile parameter entry. |
| `39:AE50` | `6C AE` | `39` | `39:AE6C` | `39:AE45` | Projectile mode eight, unlike the actor mode-ten callers. |
| `39:AE6D` | `FE DD 02` | encoded | `02:DDFE` | `39:AE6C` | Projectile $2B reaction service. |
| `39:AE72` | `97 AE` | `39` | `39:AE97` | `39:AE69` | Active parameter zero. |
| `39:AE74` | `5C AF` | `39` | `39:AF5C` | `39:AE69` | Active parameter two. |
| `39:AE76` | `FE B0` | `39` | `39:B0FE` | `39:AE69` | Active parameter four. |
| `39:AE78` | `75 B1` | `39` | `39:B175` | `39:AE69` | Active parameter six. |
| `07:DC4E` | `F6 DD 02` | encoded | `02:DDF6` | `07:DC4D` | Ordinary variant with visibility handling. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:DDF6

Contrast the nearby entry that performs visibility handling.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Clear the shared bypass byte.
02:DDFC   8   8   BRA $02:DE04      ; Join immediately before restoring the actor flags.
```

### 02:DDFE

Set the visibility bypass and select a response from the current player weapon.

```asm
; Source    M   X   Instruction       Interpretation
02:DDFE   8   8   LDA #$01          ; Entry requires byte A for this immediate. The supplied callers also use byte indexes. D points at the affected record.
02:DE00   8   8   STA $7FCFE0       ; Store one so the common tail skips submission and the range check.
02:DE04   8   8   JSR $DEA7         ; Refresh display flags and restore the input processor flags.
02:DE07   8   8   LDA $0A0B         ; Read player +$33 at each visit, independent of the attacking weapon record.
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Selector $10 uses a zero-expiry timer.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Selector four interprets +$33 as a possible slot address.
02:DE12   8   8   BIT $27           ; Memory BIT puts HP bit six in V.
02:DE14   8   8   BVS $02:DE1C      ; With that bit set, apply the pending subtraction.
02:DE16   8   8   DEC $30           ; Otherwise decrement the local timer as a byte.
02:DE18   8   8   BMI $02:DE2F      ; BMI tests the wrapped result bit seven. Zero is still held.
02:DE1A   8   8   BRA $02:DE88      ; A nonnegative decrement returns through the bypass test.
```

### 02:DE1C

Resolve a marked HP byte.

```asm
; Source    M   X   Instruction       Interpretation
02:DE1C   8   8   LDA $27
02:DE1E   8   8   AND #$3F          ; Keep only the bottom six bits of HP.
02:DE20   8   8   SEC
02:DE21   8   8   SBC $33           ; Subtract the byte at +$33 with the initial carry set.
02:DE23   8   8   STA $27           ; Write the wrapped byte before testing its flags.
02:DE25   8   8   BEQ $02:DE59      ; Zero goes to defeat.
02:DE27   8   8   BMI $02:DE59      ; A set result bit seven also goes to defeat. Carry is ignored.
02:DE29   8   8   LDA #$20
02:DE2B   8   8   STA $30           ; For a surviving result seed 32. With the ordinary timer path, 33 further decrements reach $FF.
02:DE2D   8   8   BRA $02:DE53      ; Clear display mask $0E via the shared continuation.
```

### 02:DE2F

Resume normal activity.

```asm
; Source    M   X   Instruction       Interpretation
02:DE2F   8   8   LDA #$40
02:DE31   8   8   TRB $27           ; Clear only bit six of the HP byte.
02:DE33   8   8   STZ $30           ; Reset the timer.
02:DE35   8   8   LDA #$02
02:DE37   8   8   STA $01           ; Set mode two. Leave +$02 intact.
02:DE39   8   8   BRA $02:DE88      ; Join the common tail.
```

### 02:DE3B

Handle selector $10.

```asm
; Source    M   X   Instruction       Interpretation
02:DE3B   8   8   DEC $30           ; Decrement before testing. Input one expires now. Input zero wraps to $FF.
02:DE3D   8   8   BNE $02:DE49      ; Only a nonzero result calls the weapon scan.
02:DE3F   8   8   LDA $27
02:DE41   8   8   BEQ $02:DE59      ; At expiry, test the entire current HP byte. Zero takes the defeat path.
02:DE43   8   8   LDA #$02
02:DE45   8   8   STA $01           ; Otherwise return to mode two without clearing HP bit six here.
02:DE47   8   8   BRA $02:DE88      ; Join the common tail.
```

### 02:DE49

Distinguish the coded result branches from the admitted scan path.

```asm
; Source    M   X   Instruction       Interpretation
02:DE49   8   8   JSL $04CB74       ; The timer is still nonzero. The scan masks off HP bit seven and returns zero before iterating over weapons.
02:DE4D   8   8   BEQ $02:DE61      ; Z set therefore skips the other checks on the reviewed path.
02:DE4F   8   8   BVS $02:DE61      ; If a nonzero result were returned, V set would skip the sign test.
02:DE51   8   8   BMI $02:DE59      ; Otherwise a negative result would enter defeat.
02:DE53   8   8   LDA #$0E
02:DE55   8   8   TRB $11           ; Clear bits one to three of +$11. The marked-HP survivor branch above directly reaches this operation.
02:DE57   8   8   BRA $02:DE61      ; Join the return path.
```

### 02:DE59

Record defeat and join the tail.

```asm
; Source    M   X   Instruction       Interpretation
02:DE59   8   8   STZ $27           ; Clear HP.
02:DE5B   8   8   LDA #$04
02:DE5D   8   8   STA $01           ; Write mode four.
02:DE5F   8   8   STZ $02           ; Clear action only. +$03 remains untouched.
02:DE61   8   8   BRA $02:DE88      ; This two-byte branch occupies $DE61 and $DE62. The linked path starts at $DE63.
```

### 02:DE63

Test a linked weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33           ; Read only the low byte of the possible link.
02:DE65   8   8   BEQ $02:DE2F      ; A zero low byte takes the normal resume path.
02:DE67   8   8   REP #$30          ; Widen A and indexes.
02:DE69  16  16   LDX $33           ; Read the entire little-endian address from +$33.
02:DE6B  16  16   LDA $0000,X       ; Load the first word at that address.
02:DE6E  16  16   AND #$0040        ; Keep activity bit six only.
02:DE71  16  16   BNE $02:DE7E      ; A set bit branches to the position copies with word A and bypasses the linked status test.
```

### 02:DE73

Handle a clear link activity bit six.

```asm
; Source    M   X   Instruction       Interpretation
02:DE73  16  16   SEP #$20          ; Narrow only A, preserving word X.
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X       ; XOR with zero reads the linked status byte unchanged.
02:DE7A   8  16   STA $02           ; Copy the whole byte into actor action +$02.
02:DE7C   8  16   BEQ $02:DE9C      ; Zero selects mode four directly. HP stays intact and the submission tail is skipped. Nonzero falls into byte coordinate copies.
```

### 02:DE7E

Copy the linked position using the inherited accumulator width.

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; The listing shows the word branch from $DE71. The fallthrough from $DE7C executes the same operand lengths with byte A.
02:DE81  16  16   STA $05           ; Copy integer X or its low byte only.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Copy integer Y with the same width. Fractional position bytes are never copied.
```

### 02:DE88

Skip or perform the common submission and lifetime check.

```asm
; Source    M   X   Instruction       Interpretation
02:DE88   8   8   SEP #$30          ; Restore both byte widths. Also reached with word A or word indexes from the coordinate copies.
02:DE8A   8   8   LDA $7FCFE0       ; Reload the shared bypass byte.
02:DE8E   8   8   BNE $02:DEA0      ; The $DDFE entry normally branches straight to $DEA0.
02:DE90   8   8   JSL $02D636       ; Only a clear bypass byte reaches this submission.
02:DE94   8   8   JSL $02D58A       ; Check camera-relative X in [-64,320) and Y in [-64,288).
02:DE98   8   8   BCC $02:DEA0      ; Clear carry retains the result.
02:DE9A   8   8   INC $01           ; The following mode-four store overwrites this increment.
```

### 02:DE9C

Select direct removal or return with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
02:DE9C   8  16   LDA #$04          ; The linked zero-status branch arrives with byte A and word X. The range exit has byte indexes.
02:DE9E   8  16   STA $01           ; Write mode four without clearing HP.
02:DEA0   8  16   SEP #$10          ; Force byte indexes on all exits. No fixed carry or accumulator result is established.
02:DEA2   8   8   RTL               ; Callers inspect record state after this long return.
```

### 02:DEA3

Independent flag-only wrapper.

```asm
; Source    M   X   Instruction       Interpretation
02:DEA3   8   8   JSR $DEA7         ; Enter the local flag helper without writing the bypass byte.
02:DEA6   8   8   RTL
```

### 02:DEA7

Separate lower direct pages from projectile records.

```asm
; Source    M   X   Instruction       Interpretation
02:DEA7   8   8   PHP               ; Preserve status across the helper.
02:DEA8   8   8   REP #$20
02:DEAA  16   8   TDC               ; Move the 16-bit direct-page base into A.
02:DEAB  16   8   CMP #$1318
02:DEAE  16   8   BCC $02:DEB8      ; Unsigned D below $1318 uses an actor-table lookup.
02:DEB0  16   8   SEP #$20
02:DEB2   8   8   LDA $10           ; Otherwise read the saved byte at +$10.
02:DEB4   8   8   STA $11           ; Replace +$11 in full.
02:DEB6   8   8   BRA $02:DED3      ; Finish through PLP.
```

### 02:DEB8

Recover low display flags with a byte-sized table index.

```asm
; Source    M   X   Instruction       Interpretation
02:DEB8  16   8   SEP #$30          ; Force byte A and byte indexes.
02:DEBA   8   8   LDA $0A
02:DEBC   8   8   DEC A             ; Subtract one from the slot ID.
02:DEBD   8   8   STA $0000         ; Use absolute scratch $0000 for the zero-based ID.
02:DEC0   8   8   ASL A
02:DEC1   8   8   ASL A
02:DEC2   8   8   CLC
02:DEC3   8   8   ADC $0000         ; Two shifts and this ADC compute five times the index modulo 256.
02:DEC6   8   8   TAX
02:DEC7   8   8   LDA $E28F,X       ; Under DB $06 read $E28F + the wrapped offset. For ID $48, X=$63 and $06:E2F2 supplies $1E.
02:DECA   8   8   TAX
02:DECB   8   8   LDA $7F8300,X     ; Use the result as a byte index into long WRAM.
02:DECF   8   8   AND #$0E          ; Keep mask $0E.
02:DED1   8   8   TSB $11           ; OR the selected bits into existing flags.
02:DED3   8   8   PLP               ; Restore saved status, also reached from the upper direct-page branch.
```

### 02:DED4

Return to the shared caller.

```asm
; Source    M   X   Instruction       Interpretation
02:DED4   8   8   RTS               ; Both direct callers reviewed here use byte widths.
```

### 04:CB74

Prove the selector-$10 scan cannot reach weapon iteration with its nonzero timer.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear V and widen indexes, retaining byte A.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F          ; Mask HP to seven bits.
04:CB7A   8  16   STA $27           ; Commit that masking before either early exit.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero HP goes directly to the zero result.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; The nonzero +$30 from $02:DE3D takes the same exit.
```

### 04:CBBF

Return zero on either early exit.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF   8  16   SEP #$30          ; Both reviewed incoming branches have byte A and word indexes.
04:CBC1   8   8   LDA #$00          ; Return A=0 with Z set, N and V clear.
04:CBC3   8   8   RTL               ; Carry has no documented meaning for this caller.
```

### 04:CF6A

Identify two timer-producing weapon response paths.

```asm
; Source    M   X   Instruction       Interpretation
04:CF6A   8  16   LDA $000A,X       ; Use the colliding weapon ID at X + $0A. The later service instead reads the live player selector.
04:CF6D   8  16   CMP #$04
04:CF6F   8  16   BEQ $04:CF7B      ; ID four selects the next response-table byte.
04:CF71   8  16   CMP #$17
04:CF73   8  16   BEQ $04:CF89      ; ID $17 selects a timed hold.
04:CF75   8  16   CMP #$0E
04:CF77   8  16   BNE $04:CF9F      ; Only $0E also selects the timed hold here.
04:CF79   8  16   BRA $04:CF89      ; Enter the common timer path.
```

### 04:CF7B

Set up a byte-valued pending subtraction.

```asm
; Source    M   X   Instruction       Interpretation
04:CF7B   8  16   SEP #$20
04:CF7D   8  16   INY               ; Advance the response-table offset.
04:CF7E   8  16   LDA $E4A5,Y
04:CF81   8  16   STA $33           ; Save just one byte at actor +$33.
04:CF83   8  16   LDA #$44
04:CF85   8  16   STA $30           ; Set the initial hold to $44.
04:CF87   8  16   BRA $04:CF93      ; Join mode setup.
```

### 04:CF89

Start a timed response and link back to its target.

```asm
; Source    M   X   Instruction       Interpretation
04:CF89   8  16   SEP #$20
04:CF8B   8  16   LDA $30
04:CF8D   8  16   BNE $04:CF93      ; Retain an existing nonzero timer.
04:CF8F   8  16   LDA #$10
04:CF91   8  16   STA $30           ; Otherwise seed 16.
04:CF93   8  16   LDA #$0A
04:CF95   8  16   STA $01           ; Set actor mode $0A.
04:CF97   8  16   REP #$20
04:CF99  16  16   TDC
04:CF9A  16  16   STA $0038,X       ; Save the actor direct-page base at weapon +$38.
04:CF9D  16  16   SEP #$20
04:CF9F   8  16   LDA #$80
04:CFA1   8  16   TSB $27           ; Set HP bit seven without resetting the other bits.
```

### 04:D00E

Construct the reciprocal link for a separate weapon response.

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY
04:D00F   8  16   LDX $0000         ; Reload the weapon address from absolute scratch.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Assign weapon mode six.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Write $FF to its action byte.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Put the target in mode ten.
04:D024   8  16   REP #$20
04:D026  16  16   STA $33           ; The next word write immediately overwrites this value.
04:D028  16  16   STX $33           ; Store the weapon slot address at actor +$33.
04:D02A  16  16   TDC
04:D02B  16  16   STA $0038,X       ; Store the actor address at weapon +$38.
04:D02E  16  16   SEP #$20
04:D030   8  16   STZ $0004         ; Clear the result scratch byte.
04:D033   8  16   RTS
```

### 13:E493

Toxic Seahorse mode selection.

```asm
; Source    M   X   Instruction       Interpretation
13:E493   8   8   LDX $01
13:E495   8   8   JMP ($E498,X)     ; Actor $57 uses mode $0A at $13E4A2. For this ID the byte flag lookup at $02:DEC7 reads $06:E33D = $43.
```

### 07:8F43

Bit mode selection.

```asm
; Source    M   X   Instruction       Interpretation
07:8F43   8   8   SEP #$30          ; Narrow A and indexes before loading the mode.
07:8F45   8   8   LDX $01
07:8F47   8   8   JMP ($8F4A,X)     ; Actor $46 uses mode $0A at $078F54. For this ID the byte flag lookup at $02:DEC7 reads $06:E2E8 = $2C.
```

### 3C:C444

Byte mode selection.

```asm
; Source    M   X   Instruction       Interpretation
3C:C444   8   8   SEP #$30          ; Narrow A and indexes before loading the mode.
3C:C446   8   8   LDX $01
3C:C448   8   8   JMP ($C44B,X)     ; Actor $47 uses mode $0A at $3CC455. For this ID the byte flag lookup at $02:DEC7 reads $06:E2ED = $26.
```

### 13:D58A

Dr. Doppler mode selection.

```asm
; Source    M   X   Instruction       Interpretation
13:D58A   8   8   LDA $0B
13:D58C   8   8   BNE $13:D59F      ; Only parameter zero reaches this mode dispatch.
13:D58E   8   8   LDX $01
13:D590   8   8   JMP ($D593,X)     ; Actor $48 uses mode $0A at $13D59D. For this ID the byte flag lookup at $02:DEC7 reads $06:E2F2 = $1E.
```

### 3C:B5FD

Volt Kurageil mode selection.

```asm
; Source    M   X   Instruction       Interpretation
3C:B5FD   8   8   LDX $01
3C:B5FF   8   8   JSR ($B603,X)     ; Actor $4A uses mode $0A at $3CB60D. For this ID the byte flag lookup at $02:DEC7 reads $06:E2FC = $27.
3C:B602   8   8   RTL
```

### 3C:CA25

REX-2000 mode selection.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA25   8   8   LDX $01
3C:CA27   8   8   JMP ($CA2A,X)     ; Actor $51 uses mode $0A at $3CCA34. For this ID the byte flag lookup at $02:DEC7 reads $06:E31F = $28.
```

### 03:D03D

Crush Crawfish mode selection.

```asm
; Source    M   X   Instruction       Interpretation
03:D03D   8   8   LDX $01
03:D03F   8   8   JMP ($D042,X)     ; Actor $54 uses mode $0A at $03D04C. For this ID the byte flag lookup at $02:DEC7 reads $06:E32E = $44.
```

### 3F:E5E4

Tunnel Rhino mode selection.

```asm
; Source    M   X   Instruction       Interpretation
3F:E5E4   8   8   LDX $01
3F:E5E6   8   8   JMP ($E5E9,X)     ; Actor $55 uses mode $0A at $3FE5F3. For this ID the byte flag lookup at $02:DEC7 reads $06:E333 = $48.
```

### 13:EA67

Volt Catfish mode selection.

```asm
; Source    M   X   Instruction       Interpretation
13:EA67   8   8   LDX $01
13:EA69   8   8   JMP ($EA6C,X)     ; Actor $58 uses mode $0A at $13EA76. For this ID the byte flag lookup at $02:DEC7 reads $06:E342 = $40.
```

### 13:F239

Gravity Beetle mode selection.

```asm
; Source    M   X   Instruction       Interpretation
13:F239   8   8   SEP #$30          ; Narrow A and indexes before loading the mode.
13:F23B   8   8   LDX $01
13:F23D   8   8   JMP ($F240,X)     ; Actor $59 uses mode $0A at $13F24A. For this ID the byte flag lookup at $02:DEC7 reads $06:E347 = $41.
```

### 13:C5FD

Press Disposer mode selection.

```asm
; Source    M   X   Instruction       Interpretation
13:C5FD   8   8   LDX $01
13:C5FF   8   8   JSR ($C603,X)     ; Actor $5A uses mode $0A at $13C60D. For this ID the byte flag lookup at $02:DEC7 reads $06:E34C = $49.
13:C602   8   8   RTL
```

### 13:E4B6

Toxic Seahorse reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:E4B6   8   8   JSL $02DDFE       ; Call the shared bypass entry.
13:E4BA   8   8   LDA $01
13:E4BC   8   8   CMP #$04
13:E4BE   8   8   BNE $13:E4C3      ; Reloaded mode other than four selects the active branch.
13:E4C0   8   8   JMP $E699         ; Mode four transfers to $13E699.
```

### 13:E4C3

Toxic Seahorse continuation.

```asm
; Source    M   X   Instruction       Interpretation
13:E4C3   8   8   JMP $E641         ; Resume at $13E641 without testing carry or the returned accumulator.
```

### 07:8F68

Bit reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:8F68   8   8   JSL $02DDFE       ; Call the shared bypass entry.
07:8F6C   8   8   LDA $01
07:8F6E   8   8   CMP #$04
07:8F70   8   8   BNE $07:8F75      ; Reloaded mode other than four selects the active branch.
07:8F72   8   8   JMP $914D         ; Mode four transfers to $07914D.
```

### 07:8F75

Bit continuation.

```asm
; Source    M   X   Instruction       Interpretation
07:8F75   8   8   JMP $9116         ; Resume at $079116 without testing carry or the returned accumulator.
```

### 3C:C469

Byte reaction.

```asm
; Source    M   X   Instruction       Interpretation
3C:C469   8   8   JSL $02DDFE       ; Call the shared bypass entry.
3C:C46D   8   8   LDA $01
3C:C46F   8   8   CMP #$04
3C:C471   8   8   BNE $3C:C476      ; Reloaded mode other than four selects the active branch.
3C:C473   8   8   JMP $C66F         ; Mode four transfers to $3CC66F.
```

### 3C:C476

Byte continuation.

```asm
; Source    M   X   Instruction       Interpretation
3C:C476   8   8   JMP $C636         ; Resume at $3CC636 without testing carry or the returned accumulator.
```

### 13:D5F7

Dr. Doppler reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:D5F7   8   8   JSL $02DDFE       ; Call the shared bypass entry.
13:D5FB   8   8   LDA $01
13:D5FD   8   8   CMP #$04
13:D5FF   8   8   BNE $13:D604      ; Reloaded mode other than four selects the active branch.
13:D601   8   8   JMP $D799         ; Mode four transfers to $13D799.
```

### 13:D604

Dr. Doppler continuation.

```asm
; Source    M   X   Instruction       Interpretation
13:D604   8   8   JMP $D762         ; Resume at $13D762 without testing carry or the returned accumulator.
```

### 03:D066

Crush Crawfish reaction.

```asm
; Source    M   X   Instruction       Interpretation
03:D066   8   8   JSL $02DDFE       ; Call the shared bypass entry.
03:D06A   8   8   LDA $01
03:D06C   8   8   CMP #$04
03:D06E   8   8   BNE $03:D073      ; Reloaded mode other than four selects the active branch.
03:D070   8   8   JMP $D244         ; Mode four transfers to $03D244.
```

### 03:D073

Crush Crawfish continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:D073   8   8   JML $03D1E2       ; Resume at $03D1E2 without testing carry or the returned accumulator.
```

### 3F:E607

Tunnel Rhino reaction.

```asm
; Source    M   X   Instruction       Interpretation
3F:E607   8   8   JSL $02DDFE       ; Call the shared bypass entry.
3F:E60B   8   8   LDA $01
3F:E60D   8   8   CMP #$04
3F:E60F   8   8   BNE $3F:E614      ; Reloaded mode other than four selects the active branch.
3F:E611   8   8   JMP $E7C8         ; Mode four transfers to $3FE7C8.
```

### 3F:E614

Tunnel Rhino continuation.

```asm
; Source    M   X   Instruction       Interpretation
3F:E614   8   8   JMP $E793         ; Resume at $3FE793 without testing carry or the returned accumulator.
```

### 13:EA8A

Volt Catfish reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:EA8A   8   8   JSL $02DDFE       ; Call the shared bypass entry.
13:EA8E   8   8   LDA $01
13:EA90   8   8   CMP #$04
13:EA92   8   8   BNE $13:EA97      ; Reloaded mode other than four selects the active branch.
13:EA94   8   8   JMP $EC4C         ; Mode four transfers to $13EC4C.
```

### 13:EA97

Volt Catfish continuation.

```asm
; Source    M   X   Instruction       Interpretation
13:EA97   8   8   JMP $EBEC         ; Resume at $13EBEC without testing carry or the returned accumulator.
```

### 13:F25E

Gravity Beetle reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:F25E   8   8   JSL $02DDFE       ; Call the shared bypass entry.
13:F262   8   8   LDA $01
13:F264   8   8   CMP #$04
13:F266   8   8   BNE $13:F26B      ; Reloaded mode other than four selects the active branch.
13:F268   8   8   JMP $F457         ; Mode four transfers to $13F457.
```

### 13:F26B

Gravity Beetle continuation.

```asm
; Source    M   X   Instruction       Interpretation
13:F26B   8   8   JMP $F3EA         ; Resume at $13F3EA without testing carry or the returned accumulator.
```

### 03:C886

Actor $52 reaction.

```asm
; Source    M   X   Instruction       Interpretation
03:C886   8   8   JSL $02DDFE       ; Call the shared bypass entry.
03:C88A   8   8   LDA $01
03:C88C   8   8   CMP #$04
03:C88E   8   8   BNE $03:C893      ; Reloaded mode other than four selects the active branch.
03:C890   8   8   JMP $CA34         ; Mode four transfers to $03CA34.
```

### 03:C893

Actor $52 continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:C893   8   8   JMP $C9F7         ; Resume at $03C9F7 without testing carry or the returned accumulator.
```

### 05:8E37

Actor $5D reaction.

```asm
; Source    M   X   Instruction       Interpretation
05:8E37   8   8   JSL $02DDFE       ; Call the shared bypass entry.
05:8E3B   8   8   LDA $01
05:8E3D   8   8   CMP #$04
05:8E3F   8   8   BNE $05:8E44      ; Reloaded mode other than four selects the active branch.
05:8E41   8   8   JMP $8FC5         ; Mode four transfers to $058FC5.
```

### 05:8E44

Actor $5D continuation.

```asm
; Source    M   X   Instruction       Interpretation
05:8E44   8   8   JMP $8F8E         ; Resume at $058F8E without testing carry or the returned accumulator.
```

### 05:93C1

Actor $5E reaction.

```asm
; Source    M   X   Instruction       Interpretation
05:93C1   8   8   JSL $02DDFE       ; Call the shared bypass entry.
05:93C5   8   8   LDA $01
05:93C7   8   8   CMP #$04
05:93C9   8   8   BNE $05:93CE      ; Reloaded mode other than four selects the active branch.
05:93CB   8   8   JMP $954F         ; Mode four transfers to $05954F.
```

### 05:93CE

Actor $5E continuation.

```asm
; Source    M   X   Instruction       Interpretation
05:93CE   8   8   JMP $9518         ; Resume at $059518 without testing carry or the returned accumulator.
```

### 05:9927

Actor $5F reaction.

```asm
; Source    M   X   Instruction       Interpretation
05:9927   8   8   JSL $02DDFE       ; Call the shared bypass entry.
05:992B   8   8   LDA $01
05:992D   8   8   CMP #$04
05:992F   8   8   BNE $05:9934      ; Reloaded mode other than four selects the active branch.
05:9931   8   8   JMP $9B83         ; Mode four transfers to $059B83.
```

### 05:9934

Actor $5F continuation.

```asm
; Source    M   X   Instruction       Interpretation
05:9934   8   8   JMP $9B4D         ; Resume at $059B4D without testing carry or the returned accumulator.
```

### 05:AB53

Actor $63 reaction.

```asm
; Source    M   X   Instruction       Interpretation
05:AB53   8   8   JSL $02DDFE       ; Call the shared bypass entry.
05:AB57   8   8   LDA $01
05:AB59   8   8   CMP #$04
05:AB5B   8   8   BNE $05:AB60      ; Reloaded mode other than four selects the active branch.
05:AB5D   8   8   JMP $AC9D         ; Mode four transfers to $05AC9D.
```

### 05:AB60

Actor $63 continuation.

```asm
; Source    M   X   Instruction       Interpretation
05:AB60   8   8   JMP $AC66         ; Resume at $05AC66 without testing carry or the returned accumulator.
```

### 07:9497

Actor $49 reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:9497   8   8   JSL $02DDFE       ; Call the shared bypass entry.
07:949B   8   8   LDA $01
07:949D   8   8   CMP #$04
07:949F   8   8   BNE $07:94A4      ; Reloaded mode other than four selects the active branch.
07:94A1   8   8   JMP $95EA         ; Mode four transfers to $0795EA.
```

### 07:94A4

Actor $49 continuation.

```asm
; Source    M   X   Instruction       Interpretation
07:94A4   8   8   JMP $95B7         ; Resume at $0795B7 without testing carry or the returned accumulator.
```

### 08:9215

Actor $5B reaction.

```asm
; Source    M   X   Instruction       Interpretation
08:9215   8   8   JSL $02DDFE       ; Call the shared bypass entry.
08:9219   8   8   LDA $01
08:921B   8   8   CMP #$04
08:921D   8   8   BNE $08:9222      ; Reloaded mode other than four selects the active branch.
08:921F   8   8   JMP $9329         ; Mode four transfers to $089329.
```

### 08:9222

Actor $5B continuation.

```asm
; Source    M   X   Instruction       Interpretation
08:9222   8   8   JML $0892F6       ; Resume at $0892F6 without testing carry or the returned accumulator.
```

### 13:DCC5

Actor $56 reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:DCC5   8   8   JSL $02DDFE       ; Call the shared bypass entry.
13:DCC9   8   8   LDA $01
13:DCCB   8   8   CMP #$04
13:DCCD   8   8   BNE $13:DCD2      ; Reloaded mode other than four selects the active branch.
13:DCCF   8   8   JMP $DE95         ; Mode four transfers to $13DE95.
```

### 13:DCD2

Actor $56 continuation.

```asm
; Source    M   X   Instruction       Interpretation
13:DCD2   8   8   JMP $DE40         ; Resume at $13DE40 without testing carry or the returned accumulator.
```

### 39:9C64

Actor $53 reaction.

```asm
; Source    M   X   Instruction       Interpretation
39:9C64   8   8   JSL $02DDFE       ; Call the shared bypass entry.
39:9C68   8   8   LDA $01
39:9C6A   8   8   CMP #$04
39:9C6C   8   8   BNE $39:9C71      ; Reloaded mode other than four selects the active branch.
39:9C6E   8   8   JMP $9E4D         ; Mode four transfers to $399E4D.
```

### 39:9C71

Actor $53 continuation.

```asm
; Source    M   X   Instruction       Interpretation
39:9C71   8   8   JMP $9DF6         ; Resume at $399DF6 without testing carry or the returned accumulator.
```

### 3C:BEF1

Actor $4F reaction.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEF1   8   8   JSL $02DDFE       ; Call the shared bypass entry.
3C:BEF5   8   8   LDA $01
3C:BEF7   8   8   CMP #$04
3C:BEF9   8   8   BNE $3C:BEFE      ; Reloaded mode other than four selects the active branch.
3C:BEFB   8   8   JMP $BFED         ; Mode four transfers to $3CBFED.
```

### 3C:BEFE

Actor $4F continuation.

```asm
; Source    M   X   Instruction       Interpretation
3C:BEFE   8   8   JMP $BFCB         ; Resume at $3CBFCB without testing carry or the returned accumulator.
```

### 3C:CB14

REX-2000 mode test.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB14   8   8   JSL $02DDFE       ; Run the shared response.
3C:CB18   8   8   LDA $01
3C:CB1A   8   8   CMP #$04
3C:CB1C   8   8   BNE $3C:CB21      ; A mode other than four continues inline.
3C:CB1E   8   8   JMP $CB74         ; Use the local mode-four path.
```

### 3C:CB21

REX-2000 active continuation.

```asm
; Source    M   X   Instruction       Interpretation
3C:CB21   8   8   JSL $04D8D5       ; Check player health.
3C:CB25   8   8   JSL $02DF64       ; Advance the separate flash timer.
```

### 3C:B8BE

Volt Kurageil checks mode, parameter and HP.

```asm
; Source    M   X   Instruction       Interpretation
3C:B8BE   8   8   JSL $02DDFE       ; Call the shared response.
3C:B8C2   8   8   LDA $01
3C:B8C4   8   8   CMP #$04
3C:B8C6   8   8   BEQ $3C:B8D4      ; Mode four immediately enters defeat setup.
3C:B8C8   8   8   LDA $0B
3C:B8CA   8   8   BNE $3C:B8D2      ; Nonzero parameter bypasses the local HP test.
3C:B8CC   8   8   LDA $27
3C:B8CE   8   8   BEQ $3C:B8D4      ; For parameter zero, zero HP also enters setup.
3C:B8D0   8   8   BMI $3C:B8D4      ; A set sign bit in raw HP has the same effect.
3C:B8D2   8   8   BRA $3C:B8E7      ; Otherwise resume the parameter handler.
```

### 3C:B8D4

Prepare Volt Kurageil defeat.

```asm
; Source    M   X   Instruction       Interpretation
3C:B8D4   8   8   LDA #$7F
3C:B8D6   8   8   STA $1F45         ; Store $7F in both shared bytes.
3C:B8D9   8   8   STA $1F4F
3C:B8DC   8   8   LDA #$04
3C:B8DE   8   8   STA $01           ; Select mode four.
3C:B8E0   8   8   STZ $02           ; Reset action, substate and +$3B.
3C:B8E2   8   8   STZ $03
3C:B8E4   8   8   STZ $3B
3C:B8E6   8   8   RTS
```

### 13:C79E

Press Disposer treats attachments separately.

```asm
; Source    M   X   Instruction       Interpretation
13:C79E   8   8   JSL $02DDFE       ; Run the same response for owner and attachments.
13:C7A2   8   8   LDA $0B
13:C7A4   8   8   BEQ $13:C7BB      ; Only parameter zero checks the returned actor mode.
13:C7A6   8   8   LDA $27
13:C7A8   8   8   BEQ $13:C7AE      ; An attachment with zero or negative HP enters its local delay.
13:C7AA   8   8   BMI $13:C7AE
13:C7AC   8   8   BRA $13:C7C5      ; Positive HP resumes the part action.
```

### 13:C7AE

Start the attachment delay.

```asm
; Source    M   X   Instruction       Interpretation
13:C7AE   8   8   LDA #$02
13:C7B0   8   8   STA $01           ; Restore mode two.
13:C7B2   8   8   LDA #$20
13:C7B4   8   8   STA $39           ; Load 32.
13:C7B6   8   8   LDA #$0A
13:C7B8   8   8   STA $03           ; Set phase ten.
13:C7BA   8   8   RTS
```

### 13:C7BB

Interpret the owner mode.

```asm
; Source    M   X   Instruction       Interpretation
13:C7BB   8   8   LDA $01
13:C7BD   8   8   CMP #$04
13:C7BF   8   8   BNE $13:C7C5      ; An owner outside mode four resumes normal processing.
13:C7C1   8   8   STZ $27           ; Otherwise force HP to zero.
13:C7C3   8   8   BRA $13:C81A      ; Enter the owner exit path.
```

### 05:A300

Owner-linked part reaction.

```asm
; Source    M   X   Instruction       Interpretation
05:A300   8   8   JSL $02DDFE       ; Call the shared response.
05:A304   8   8   JML $05A336       ; Copy the owner position and test owner mode at $05:A353.
```

### 05:A46D

Stage-dependent part reaction.

```asm
; Source    M   X   Instruction       Interpretation
05:A46D   8   8   JSL $02DDFE       ; Call the shared response.
05:A471   8   8   JMP $A512         ; Resume player health, flash and stage checks.
```

### 05:B546

Parameter-driven part reaction.

```asm
; Source    M   X   Instruction       Interpretation
05:B546   8   8   JSL $02DDFE       ; Call the shared response.
05:B54A   8   8   JMP $B5DA         ; Resume dispatch by +$0B.
```

### 07:8E2C

Actor $44 reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:8E2C   8   8   JSL $02DDFE       ; Call the shared response.
07:8E30   8   8   JMP $8E8A         ; Resume parameter processing and ordinary contact checks.
```

### 39:A57C

Dependent part reaction.

```asm
; Source    M   X   Instruction       Interpretation
39:A57C   8   8   JSL $02DDFE       ; Call the shared response.
39:A580   8   8   JMP $A61C         ; Check the shared mode at $1F54.
```

### 08:ABCB

Apply a shared owner mode after the reaction.

```asm
; Source    M   X   Instruction       Interpretation
08:ABCB   8   8   JSL $02DDFE       ; Call the common response.
08:ABCF   8   8   LDA $1F54         ; Read $1F54 instead of local +$01.
08:ABD2   8   8   CMP #$04
08:ABD4   8   8   BNE $08:ABDF      ; If it is not four, dispatch by +$3C.
08:ABD6   8   8   STA $01           ; Otherwise copy four to the local mode.
08:ABD8   8   8   LDA #$06
08:ABDA   8   8   STA $3C           ; Select local action six.
08:ABDC   8   8   JMP $AE15         ; Continue at the local owner-exit path.
```

### 08:AFBF

Check global mode and action after the reaction.

```asm
; Source    M   X   Instruction       Interpretation
08:AFBF   8   8   JSL $02DDFE       ; Run the common response.
08:AFC3   8   8   LDA $1F54
08:AFC6   8   8   CMP #$04
08:AFC8   8   8   BEQ $08:AFDD      ; Owner mode four schedules local mode four.
08:AFCA   8   8   LDA $1F55
08:AFCD   8   8   CMP #$0A
08:AFCF   8   8   BNE $08:AFE2      ; Otherwise only global action ten enters the parameter tests.
08:AFD1   8   8   LDA $0B
08:AFD3   8   8   BEQ $08:AFE2      ; Parameter zero keeps updating.
08:AFD5   8   8   CMP #$02
08:AFD7   8   8   BNE $08:AFDD      ; Other nonzero parameters except two skip the extra helper.
08:AFD9   8   8   JSL $04D6E0
08:AFDD   8   8   LDA #$04
08:AFDF   8   8   STA $01           ; Copy the exit mode.
08:AFE1   8   8   RTL
```

### 32:F3D8

Actor $43 follows the shared owner mode.

```asm
; Source    M   X   Instruction       Interpretation
32:F3D8   8   8   JSL $02DDFE       ; Run the common response.
32:F3DC   8   8   LDA $1F54
32:F3DF   8   8   CMP #$04
32:F3E1   8   8   BNE $32:F3E6      ; Unless $1F54 is four, resume parameter dispatch.
32:F3E3   8   8   STA $01           ; Otherwise store four into local mode.
32:F3E5   8   8   RTL
```

### 80:DCB9

Identify a caller from the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double the projectile selector $2B.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Read the word at $F8D8 + $56.
```

### 80:FA10

Bridge projectile $2B into bank $39.

```asm
; Source    M   X   Instruction       Interpretation
80:FA10   8   8   JSL $39AE36       ; Use the projectile parameter dispatcher.
80:FA14   8   8   RTS
```

### 39:AE36

Distinguish projectile mode routing from the actor tables.

```asm
; Source    M   X   Instruction       Interpretation
39:AE36   8   8   LDX $0B
39:AE38   8   8   JMP ($AE3B,X)     ; Parameter zero selects the mode table at $39:AE43.
```

### 39:AE43

Dispatch the projectile mode.

```asm
; Source    M   X   Instruction       Interpretation
39:AE43   8   8   LDX $01
39:AE45   8   8   JMP ($AE48,X)     ; Mode eight reaches this service through the fifth word.
```

### 39:AE6C

Resume projectile processing directly.

```asm
; Source    M   X   Instruction       Interpretation
39:AE6C   8   8   JSL $02DDFE       ; Call the reaction service with D in the projectile pool.
39:AE70   8   8   BRA $39:AE67      ; Go straight to parameter dispatch without reloading the local mode.
```

### 39:AE67

Re-enter the active projectile handler.

```asm
; Source    M   X   Instruction       Interpretation
39:AE67   8   8   LDX $0B
39:AE69   8   8   JMP ($AE72,X)     ; Index a four-word table by the parameter byte.
```

### 07:DC4D

Compare an ordinary actor using the other service entry.

```asm
; Source    M   X   Instruction       Interpretation
07:DC4D   8   8   JSL $02DDF6       ; Atareeter selects the entry that clears the bypass byte.
07:DC51   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/X3.md`
- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `docs/parity/native-code/x3/x3-actor-atareeter.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/enemies/native/x3-weapon-scan.md`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`

## Open questions

- This is a static call and data-flow review. No live selector changes or eligibility of every receiver were observed. Counts are admitted controller visits. The scan covers the direct JSL encoding and does not bound indirect or mirrored entry paths.
- The two coordinate-copy widths share instruction addresses. The listing records the word variant at $02:DE7E, with the byte variant identified at the branch. The common tail normalizes widths. There is no single carry contract.
- XSharp models Parasitic Bomb links with entity references. Its source comment cites $02:DE62, the operand of the previous branch. The opcode at $02:DE63 starts the link test. No managed behavior or parity tests were changed.
