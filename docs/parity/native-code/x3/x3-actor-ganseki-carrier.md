# X3 — Ganseki Carrier links, mine release and hidden replacement movement

Static X3 USA review, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The enemy dispatcher connects IDs $35 and $1B to separate carrier and mine controllers. A dive requests the mine, mount and exhaust in that order. The held mine checks the low byte of the owner link before owner death or release. A placed drop ($02) follows a different lifecycle from the carried drop ($82). The hidden $0C wait continues native acceleration and movement before decrementing the 120-update timer. Its replacement uses the saved integer anchor and takes one allocation attempt while the old slot remains occupied. On expiry the old substate becomes $04, so the post-dispatch $0C exemption no longer applies. The local reviews associate stage 00 with the dive and stage 10 with placed drops. These are source and regression leads, without new gameplay measurements.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot direct page | +$00 | 1 | Slot status. Allocation increments an empty status. The mine needs a nonzero owner status before it can observe release. | `3C:AF55`, `3C:AF7D`, `07:CA0B`, `07:CB14` |
| Enemy slot direct page | +$01 | 1 | Main mode as a byte offset. The pair use zero for initialization, two for active behavior and four for removal. | `3C:AB43`, `3C:AB5F`, `3C:ACAA`, `07:C777`, `07:C7A3`, `07:CA15`, `07:CA5B` |
| Enemy slot direct page | +$04 | 3 | 16.8 position X with a fraction followed by a little-endian integer. The carrier and replacement writers update the integer only. | `02:D795`, `02:D7A2`, `3C:AF8D`, `3C:B17E`, `07:CB34` |
| Enemy slot direct page | +$07 | 3 | 16.8 position Y with a leading fraction. Movement subtracts native Y velocity, including in the mine hidden phase. | `02:D7AB`, `02:D7BE`, `3C:AF96`, `3C:B187`, `07:CB39` |
| Enemy slot direct page | +$0A | 1 | Enemy ID and dispatch index. $35 is the carrier and $1B is the mine. | `00:DD20`, `3C:AF5A`, `3C:AF82`, `07:CB19` |
| Enemy slot direct page | +$0B | 1 | Carrier placement four selects a dive. Mine placements 0, 1 and 2 are direct deployments. $80, $81 and $82 set the held flag. Only exactly $02 can replace itself here. | `3C:AB73`, `3C:AF5F`, `3C:AF86`, `07:C7BA`, `07:C889`, `07:C893`, `07:CA20`, `07:CB28` |
| Enemy slot direct page | +$11 | 1 | Flags include bit 6 for horizontal facing. Carrier follow replaces bits 6 and 7 with zero and the owner high bit, respectively. Right release toggles bit 6. | `3C:AB67`, `3C:ABF9`, `3C:B18E`, `3C:B19D`, `07:CA3A`, `07:CA3E` |
| Enemy slot direct page | +$1A | 2 | Signed X velocity in 1/256 pixel units per update. Complement on a wall is -v - 1 modulo 65536. | `3C:B0A7`, `07:C7DE`, `07:C7F7`, `07:C94A`, `02:D7EF`, `02:D793` |
| Enemy slot direct page | +$1C | 2 | Signed upward velocity in 1/256 pixel units per update. Dive complement converts -768 to +767. | `3C:AC22`, `3C:AEDC`, `07:C818`, `07:C9C3`, `02:D7D9`, `02:D7A9` |
| Carrier direct page | +$02 | 1 | Active state table byte offset. Dive $0E also bypasses the usual visibility gate. In removal, zero requests destructive handling and nonzero is silent. | `3C:AC3D`, `3C:AC78`, `3C:AC82`, `3C:ACAC`, `3C:ACC7`, `3C:AF16` |
| Carrier direct page | +$03 | 1 | Dive phase byte offset. Zero covers setup and descent, two release, four retraction, six ascent and eight successor allocation. | `3C:AB61`, `3C:AE6E`, `3C:AEB4`, `3C:AEE2`, `3C:AEF1`, `3C:AF0C` |
| Carrier direct page | +$1E | 2 | Original dive X word. The dive integrates stored velocity directly without reading this word as acceleration. Other placements clear it. | `3C:AB80`, `3C:AB82`, `3C:AC03`, `3C:AC12`, `3C:AF64` |
| Carrier direct page | +$35 | 2 | Original Y row for a dive, reused as the descent threshold, ascent reference and successor coordinate. Other placements store X here. | `3C:AB88`, `3C:AC26`, `3C:AEAC`, `3C:AEFE`, `3C:AF69` |
| Carrier direct page | +$39 | 2 | Mine slot address. Read for integer position updates and release. | `3C:AF9D`, `3C:B17A`, `3C:AEC2` |
| Carrier direct page | +$3C | 2 | Mount slot address in the separate $1318 projectile pool. | `3C:B01E`, `3C:AEC9` |
| Carrier direct page | +$3E | 2 | Exhaust slot address. Only its low byte is tested as a live-link signal by the mine and dive. Removal clears both bytes. | `3C:AC2E`, `3C:B060`, `3C:AE7E`, `3C:AEB7`, `3C:ACC3`, `3C:ACC5`, `07:CA10` |
| Mine direct page | +$02 | 1 | Active phase word-table offset. $00 flight, $02 rolling, $04 drop, $06 start roll, $08 held, $0A rest and $0C replacement. Mode four instead uses this field as a removal reason. | `07:C7C0`, `07:C843`, `07:C85B`, `07:C860`, `07:C8A7`, `07:C8B8`, `07:CA5D` |
| Mine direct page | +$1E | 1 | Signed vertical acceleration subtracted from velocity per update. Zero distinguishes the first fixed-speed drop landing. $40 means 64/256 downward acceleration. | `07:C807`, `07:CA2C`, `07:C9B1`, `07:C9C9`, `07:C9D1`, `02:D7C6` |
| Mine direct page | +$1F | 1 | Signed horizontal acceleration subtracted from velocity. A wall complements this byte only if nonzero. | `07:C93B`, `07:C941`, `07:C9F3`, `07:CB09`, `02:D7DC` |
| Mine direct page | +$29 | 2 | Signed X and Y terrain sample offsets in pixels. The first pair is (-11,18) and the second is (17,18). | `07:CACB`, `07:CACF`, `07:CADF` |
| Mine direct page | +$2B | 1 | Terrain contact bits. Mask $03 selects side contact and $04 selects a floor. The dropping path tests only the floor bit. | `07:C8CE`, `07:C961`, `07:C9AA` |
| Mine direct page | +$35 | 1 | Initially the deployment without bit 7, later used for spin. Zero selects left and one selects right. | `07:C79B`, `07:C955`, `07:C9EF`, `07:CAF7`, `07:CB05` |
| Mine direct page | +$36 | 1 | Shared byte counter. Set to two on wall contact or 120 on a placed replacement. Hidden updates normally use just the phase decrement. Expiry may also reach the active-tail decrement. | `07:C939`, `07:C87A`, `07:C8A3`, `07:CA52` |
| Mine direct page | +$37 | 2 | Saved placed-drop integer X, independent of movement in the hidden phase. | `07:C80D`, `07:CB32` |
| Mine direct page | +$39 | 2 | Saved placed-drop integer Y. Unlike carrier +$39 this is a coordinate. | `07:C811`, `07:CB37` |
| Mine direct page | +$3B | 1 | Release signal. Cleared by mine initialization and set through the carrier pointer. Ignored if the owner status or low link byte is zero. | `07:C7A7`, `3C:AEC6`, `07:CA1C` |
| Mine direct page | +$3E | 2 | Owner address written from the carrier direct-page register. No enemy ID or reciprocal cargo-pointer comparison occurs in the held-state gate. | `3C:AF9A`, `07:CA09` |
| WRAM | $7F:CD90 | 1 | Shared impact flag. A wall writes one. Mine initialization or an active-tail countdown reaching zero writes zero. Other users and consumers are outside this review. | `07:C78F`, `07:C933`, `07:C880` |
| Low WRAM mirror | $0016 | 1 | Absolute scratch target of the replacement helper. The opcode lacks the X index used by the surrounding new-slot stores. | `07:CB23` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA65` | `8E FB` | `00` | `00:FB8E` | `00:DD24` | Mine ID $1B indexes the word at $FA2F + $36. |
| `00:FA99` | `10 FC` | `00` | `00:FC10` | `00:DD24` | Carrier ID $35 indexes the word at $FA2F + $6A. |
| `3C:AB49` | `55 AB` | `3C` | `3C:AB55` | `3C:AB45` | Carrier initialization. |
| `3C:AB4B` | `70 AC` | `3C` | `3C:AC70` | `3C:AB45` | Carrier active update. |
| `3C:AB4D` | `BF AC` | `3C` | `3C:ACBF` | `3C:AB45` | Carrier removal. |
| `3C:AB94` | `9E AB` | `3C` | `3C:AB9E` | `3C:AB77` | Deployment zero starts the mine patrol. |
| `3C:AB9C` | `F9 AB` | `3C` | `3C:ABF9` | `3C:AB77` | Deployment four indexes the fifth word for the dive. |
| `3C:ACBD` | `6E AE` | `3C` | `3C:AE6E` | `3C:AC84` | Active state $0E selects the dive subtable. |
| `3C:AE74` | `7E AE` | `3C` | `3C:AE7E` | `3C:AE70` | Loading or descent. |
| `3C:AE76` | `C0 AE` | `3C` | `3C:AEC0` | `3C:AE70` | Payload release. |
| `3C:AE78` | `E5 AE` | `3C` | `3C:AEE5` | `3C:AE70` | Retraction. |
| `3C:AE7A` | `F8 AE` | `3C` | `3C:AEF8` | `3C:AE70` | Ascent. |
| `3C:AE7C` | `0F AF` | `3C` | `3C:AF0F` | `3C:AE70` | Replacement. |
| `07:C77D` | `89 C7` | `07` | `07:C789` | `07:C779` | Mine initialization. |
| `07:C77F` | `3F C8` | `07` | `07:C83F` | `07:C779` | Mine active update. |
| `07:C781` | `B8 C8` | `07` | `07:C8B8` | `07:C779` | Mine removal. |
| `07:C7CF` | `D5 C7` | `07` | `07:C7D5` | `07:C7CB` | Direct left throw. |
| `07:C7D1` | `EE C7` | `07` | `07:C7EE` | `07:C7CB` | Direct right throw. |
| `07:C7D3` | `07 C8` | `07` | `07:C807` | `07:C7CB` | Vertical placement with a saved anchor. |
| `07:C8AA` | `CA C8` | `07` | `07:C8CA` | `07:C85D` | Flight. |
| `07:C8AC` | `5D C9` | `07` | `07:C95D` | `07:C85D` | Rolling. |
| `07:C8AE` | `A6 C9` | `07` | `07:C9A6` | `07:C85D` | Drop. |
| `07:C8B0` | `EF C9` | `07` | `07:C9EF` | `07:C85D` | Begin rolling. |
| `07:C8B2` | `07 CA` | `07` | `07:CA07` | `07:C85D` | Held by a carrier. |
| `07:C8B4` | `51 CA` | `07` | `07:CA51` | `07:C85D` | Rest. |
| `07:C8B6` | `52 CA` | `07` | `07:CA52` | `07:C85D` | Hidden countdown. |
| `00:FB8F` | `77 C7 07` | encoded | `07:C777` | `00:FB8E` | Mine long entry. |
| `00:FC11` | `43 AB 3C` | encoded | `3C:AB43` | `00:FC10` | Carrier long entry. |
| `3C:AB56` | `5C E1 02` | encoded | `02:E15C` | `3C:AB55` | Initialize from the five-byte enemy record. |
| `3C:AB64` | `3F E1 02` | encoded | `02:E13F` | `3C:AB63` | Select initial facing. |
| `3C:ABA1` | `75 AF` | `3C` | `3C:AF75` | `3C:ABA0` | Patrol deployment $82. |
| `3C:ABA6` | `27 B0` | `3C` | `3C:B027` | `3C:ABA5` | Patrol exhaust request. |
| `3C:ABAB` | `E6 AF` | `3C` | `3C:AFE6` | `3C:ABAA` | Patrol mount request. |
| `3C:AC33` | `97 B0` | `3C` | `3C:B097` | `3C:AC32` | Replace the provisional dive X velocity. |
| `3C:AE8F` | `75 AF` | `3C` | `3C:AF75` | `3C:AE8E` | Request the attached mine. |
| `3C:AE96` | `E6 AF` | `3C` | `3C:AFE6` | `3C:AE95` | Request a mount before exhaust. |
| `3C:AE9B` | `27 B0` | `3C` | `3C:B027` | `3C:AE9A` | Request exhaust for the dive. |
| `3C:AEA2` | `8E D7 02` | encoded | `02:D78E` | `3C:AEA1` | Carrier position-only motion. |
| `3C:AEA6` | `78 B1` | `3C` | `3C:B178` | `3C:AEA5` | Follow the carrier after motion. |
| `3C:AED3` | `36 B1` | `3C` | `3C:B136` | `3C:AED2` | Select the release animation. |
| `3C:AEF9` | `8E D7 02` | encoded | `02:D78E` | `3C:AEF8` | Apply ascent speed. |
| `3C:AF10` | `4D AF` | `3C` | `3C:AF4D` | `3C:AF0F` | Try the next carrier. |
| `3C:AF50` | `A7 D8 02` | encoded | `02:D8A7` | `3C:AF4F` | Enemy pool request for successor. |
| `3C:AF78` | `A7 D8 02` | encoded | `02:D8A7` | `3C:AF77` | Enemy pool request for mine. |
| `3C:AFE9` | `DE D8 02` | encoded | `02:D8DE` | `3C:AFE8` | Eight-slot projectile allocator. |
| `3C:B02A` | `59 D8 02` | encoded | `02:D859` | `3C:B029` | Small effect allocator. |
| `3C:AD16` | `28 D9 02` | encoded | `02:D928` | `3C:AD15` | Direct slot release. |
| `07:C78A` | `5C E1 02` | encoded | `02:E15C` | `07:C789` | Initialize mine. |
| `07:C84E` | `8A D5 02` | encoded | `02:D58A` | `07:C84D` | Live-area test. |
| `07:C858` | `C2 D7 02` | encoded | `02:D7C2` | `07:C857` | Accelerate and move, including while hidden. |
| `07:C867` | `74 CB 04` | encoded | `04:CB74` | `07:C866` | Weapon pass. |
| `07:C877` | `31 CB 04` | encoded | `04:CB31` | `07:C876` | Contact pass. |
| `07:C89F` | `3F CB` | `07` | `07:CB3F` | `07:C89E` | Shatter before waiting. |
| `07:C8C6` | `28 D9 02` | encoded | `02:D928` | `07:C8C5` | Release the old mine. |
| `07:CA36` | `D5 C7` | `07` | `07:C7D5` | `07:CA35` | Release left. |
| `07:CA41` | `EE C7` | `07` | `07:C7EE` | `07:CA40` | Release right. |
| `07:CA57` | `0C CB` | `07` | `07:CB0C` | `07:CA56` | One attempt after 120 decrements. |
| `07:CB0F` | `A7 D8 02` | encoded | `02:D8A7` | `07:CB0E` | Request a free enemy record before retiring the current one. |
| `07:C9D8` | `C9 CA` | `07` | `07:CAC9` | `07:C9D7` | Probe slope classes in priority order. |
| `07:C92E` | `77 D5 04` | encoded | `04:D577` | `07:C92D` | Wall shake. |
| `07:C94F` | `60 CA` | `07` | `07:CA60` | `07:C94E` | Request smoke. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD1A

Common bank-$00 enemy dispatch. The slot is the direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:DD1A   8   8   SEP #$20          ; Byte A and X are selected on the $00:DCE8 pass before $00:DCF0 calls here. This entry forces byte A again.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 of the prior display status.
00:DD20   8   8   LDA $0A           ; Fetch the ID.
00:DD22   8   8   ASL A             ; Double the ID into a word-table byte offset, $36 for the mine and $6A for the carrier.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Indexed jump uses program-bank words. The two wrappers return to the caller of this shared entry.
```

### 00:FB8E

Mine wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:FB8E   8   8   JSL $07C777       ; Long call into bank $07.
00:FB92   8   8   RTS               ; Return to the common enemy scan.
```

### 00:FC10

Carrier wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:FC10   8   8   JSL $3CAB43       ; Long call into bank $3C.
00:FC14   8   8   RTS               ; Return to the common enemy scan.
```

### 3C:AB43

Carrier main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB43   8   8   LDX $01           ; Load the byte mode, already scaled by two.
3C:AB45   8   8   JSR ($AB49,X)     ; Call a bank-$3C handler through $AB49. Initialization, active and removal occupy offsets 0, 2 and 4.
3C:AB48   8   8   RTL               ; Return long after the selected handler returns short.
```

### 3C:AB55

Select carrier deployment, preserving special dive anchors.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB55   8   8   JSL $02E15C       ; The common initializer uses 5 * (ID - 1) into DBR:$E28E. With DBR $06 the carrier record starts at $06:E392. It returns M8/X8.
3C:AB59   8   8   LDA #$04
3C:AB5B   8   8   STA $12           ; Set +$12 to four.
3C:AB5D   8   8   LDA #$02
3C:AB5F   8   8   STA $01           ; Set active mode.
3C:AB61   8   8   STZ $03           ; Reset the inner phase.
3C:AB63   8   8   JSL $02E13F       ; Face the player using the sign of player X minus actor X.
3C:AB67   8   8   LDA $11
3C:AB69   8   8   STA $10           ; Save the resulting flags.
3C:AB6B   8   8   LDA #$01
3C:AB6D   8   8   STA $2F           ; Set +$2F to one.
3C:AB6F   8   8   LDA #$80
3C:AB71   8   8   STA $37           ; Set +$37 to $80.
3C:AB73   8   8   LDA $0B
3C:AB75   8   8   ASL A             ; Double the placement byte. Five observed entries precede the first routine. There is no local range guard.
3C:AB76   8   8   TAX
3C:AB77   8   8   JSR ($AB94,X)     ; Call the deployment initializer.
3C:AB7A   8   8   LDA $0B
3C:AB7C   8   8   CMP #$04
3C:AB7E   8   8   BEQ $3C:AB8A      ; Placement four retains both anchors established in the dive routine.
3C:AB80   8   8   STZ $1F
3C:AB82   8   8   STZ $1E           ; Other placements clear +$1E..1F.
3C:AB84   8   8   REP #$20
3C:AB86  16   8   LDA $05
3C:AB88  16   8   STA $35           ; Their +$35 word holds the original X.
3C:AB8A  16   8   REP #$20
3C:AB8C  16   8   LDA #$C5B4
3C:AB8F  16   8   STA $20           ; Install the local descriptor word $C5B4.
3C:AB91  16   8   SEP #$20
3C:AB93   8   8   RTS
```

### 3C:AB9E

Mine patrol differs from the dive in allocation order and failure policy.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB9E   8   8   LDY #$82          ; Request the held vertical variant $82.
3C:ABA0   8   8   JSR $AF75         ; Try to create the mine.
3C:ABA3   8   8   BNE $3C:ABE8      ; Failure enters the empty patrol initializer.
3C:ABA5   8   8   JSR $B027         ; Request exhaust before the mount. This path does not test the return code.
3C:ABA8   8   8   LDY #$08
3C:ABAA   8   8   JSR $AFE6         ; Request mount selector $08 without the dive failure test.
3C:ABAD   8   8   JSR $B082         ; Initialize patrol motion.
3C:ABB0   8   8   LDA #$00
3C:ABB2   8   8   JSL $04B967       ; Set selector zero.
3C:ABB6   8   8   STZ $02           ; Use patrol state zero.
3C:ABB8   8   8   RTS
```

### 3C:ABE8

Empty patrol fallback.

```asm
; Source    M   X   Instruction       Interpretation
3C:ABE8   8   8   JSR $B082         ; Initialize movement without a payload.
3C:ABEB   8   8   JSR $B027         ; Request exhaust.
3C:ABEE   8   8   LDA #$04
3C:ABF0   8   8   JSL $04B967       ; Set selector four.
3C:ABF4   8   8   LDA #$02
3C:ABF6   8   8   STA $02           ; Select state two.
3C:ABF8   8   8   RTS
```

### 3C:ABF9

Dive with facing bit $40 set.

```asm
; Source    M   X   Instruction       Interpretation
3C:ABF9   8   8   LDA $11
3C:ABFB   8   8   BIT #$40          ; Test facing before widening A.
3C:ABFD   8   8   REP #$20
3C:ABFF  16   8   BEQ $3C:AC10      ; Clear bit selects the mirrored start.
3C:AC01  16   8   LDA $05
3C:AC03  16   8   STA $1E           ; Save the original integer X in +$1E.
3C:AC05  16   8   SEC
3C:AC06  16   8   SBC #$0032
3C:AC09  16   8   STA $05           ; Start 50 pixels to its left.
3C:AC0B  16   8   LDA #$0100
3C:AC0E  16   8   BRA $3C:AC1D      ; The provisional positive unit speed is overwritten before movement.
```

### 3C:AC10

Mirrored dive start and shared setup.

```asm
; Source    M   X   Instruction       Interpretation
3C:AC10  16   8   LDA $05
3C:AC12  16   8   STA $1E           ; Preserve the original X on this branch too.
3C:AC14  16   8   CLC
3C:AC15  16   8   ADC #$0032
3C:AC18  16   8   STA $05           ; Start 50 pixels to the right.
3C:AC1A  16   8   LDA #$FF00
3C:AC1D  16   8   STA $1A           ; Store provisional X velocity for either side.
3C:AC1F  16   8   LDA #$FD00
3C:AC22  16   8   STA $1C           ; Native Y velocity $FD00 moves down three pixels per update.
3C:AC24  16   8   LDA $08
3C:AC26  16   8   STA $35           ; Save the target row in +$35.
3C:AC28  16   8   SEC
3C:AC29  16   8   SBC #$0090
3C:AC2C  16   8   STA $08           ; Start 144 pixels above it.
3C:AC2E  16   8   STZ $3E           ; Clear the entire two-byte exhaust link.
3C:AC30  16   8   SEP #$20
3C:AC32   8   8   JSR $B097         ; Recompute X velocity at half speed.
3C:AC35   8   8   LDA #$00
3C:AC37   8   8   JSL $04B967       ; Set selector zero.
3C:AC3B   8   8   LDA #$0E
3C:AC3D   8   8   STA $02           ; Select dive state $0E.
3C:AC3F   8   8   RTS
```

### 3C:B097

Final rightward dive velocity.

```asm
; Source    M   X   Instruction       Interpretation
3C:B097   8   8   LDA $11
3C:B099   8   8   BIT #$40          ; Test the same facing bit.
3C:B09B   8   8   REP #$20
3C:B09D  16   8   BEQ $3C:B0A4      ; Clear selects -128 subpixels.
3C:B09F  16   8   LDA #$0080
3C:B0A2  16   8   BRA $3C:B0A7      ; Join with +128 subpixels.
```

### 3C:B0A4

Commit one signed half-pixel step.

```asm
; Source    M   X   Instruction       Interpretation
3C:B0A4  16   8   LDA #$FF80
3C:B0A7  16   8   STA $1A           ; Write $0080 or $FF80 in signed 8.8 units.
3C:B0A9  16   8   SEP #$20          ; Return in byte mode.
3C:B0AB   8   8   RTS
```

### 3C:AC70

Active carrier update draws before movement, then handles state, damage and links.

```asm
; Source    M   X   Instruction       Interpretation
3C:AC70   8   8   LDA $10
3C:AC72   8   8   TSB $11           ; Merge saved flags into +$11.
3C:AC74   8   8   JSL $02D636       ; Attempt display before state movement.
3C:AC78   8   8   LDA $02
3C:AC7A   8   8   CMP #$0E
3C:AC7C   8   8   BEQ $3C:AC82      ; Dive $0E bypasses the ordinary zero-display exit.
3C:AC7E   8   8   LDA $0E
3C:AC80   8   8   BEQ $3C:ACA1      ; Other states with +$0E zero take the silent exit.
3C:AC82   8   8   LDX $02
3C:AC84   8   8   JSR ($ACAF,X)     ; Dispatch through $ACAF using the even offset in +$02.
3C:AC87   8   8   LDA $01
3C:AC89   8   8   CMP #$04
3C:AC8B   8   8   BEQ $3C:ACA0      ; Skip collision and attachment updates if the state set mode four.
3C:AC8D   8   8   JSL $04CB74       ; Run the damage check.
3C:AC91   8   8   BMI $3C:ACA8      ; Negative return selects destructive removal.
3C:AC93   8   8   BEQ $3C:AC99      ; Zero skips clearing bits $0E.
3C:AC95   8   8   LDA #$0E
3C:AC97   8   8   TRB $11           ; Clear the indicated flag bits on a positive response.
3C:AC99   8   8   JSR $B160         ; Update the mount after the body moves.
3C:AC9C   8   8   JSL $04CB31       ; Run the contact pass.
3C:ACA0   8   8   RTS
```

### 3C:ACA1

Silent removal request.

```asm
; Source    M   X   Instruction       Interpretation
3C:ACA1   8   8   LDA #$04
3C:ACA3   8   8   STA $01           ; Set mode four.
3C:ACA5   8   8   STA $02           ; Set a nonzero substate, suppressing the destruction path.
3C:ACA7   8   8   RTS
```

### 3C:ACA8

Destructive removal request.

```asm
; Source    M   X   Instruction       Interpretation
3C:ACA8   8   8   LDA #$04
3C:ACAA   8   8   STA $01           ; Set mode four before the next body dispatch.
3C:ACAC   8   8   STZ $02           ; Substate zero requests the destruction path.
3C:ACAE   8   8   RTS
```

### 3C:ACBF

Removal entry clears the link before branching on the reason.

```asm
; Source    M   X   Instruction       Interpretation
3C:ACBF   8   8   LDA $10
3C:ACC1   8   8   TSB $11           ; Merge flags.
3C:ACC3   8   8   STZ $3E           ; Clear the low byte that a held mine tests.
3C:ACC5   8   8   STZ $3F           ; Also clear the high byte.
3C:ACC7   8   8   LDA $02
3C:ACC9   8   8   BNE $3C:AD0A      ; Nonzero substate skips the destructive effects and goes to $3C:AD0A.
```

### 3C:AD0A

Distinguish a map actor from a recurring dive on removal.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD0A   8   8   LDA $0B
3C:AD0C   8   8   CMP #$04
3C:AD0E   8   8   BEQ $3C:AD15      ; Placement four bypasses source rearming.
3C:AD10   8   8   JSL $02D917       ; Other placements enter the source-aware cleaner.
3C:AD14   8   8   RTS
```

### 3C:AD15

Dive cleanup.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD15   8   8   JSL $02D928       ; Use the direct cleaner, skipping the source-marker store at $02:D924.
3C:AD19   8   8   RTS
```

### 3C:AE6E

The dive has five phase entries.

```asm
; Source    M   X   Instruction       Interpretation
3C:AE6E   8   8   LDX $03           ; Read the already scaled substate.
3C:AE70   8   8   JSR ($AE74,X)     ; Dispatch offsets $00, $02, $04, $06 and $08 through bank $3C.
3C:AE73   8   8   RTS
```

### 3C:AE7E

Select the mine variant or descend with a loaded carrier.

```asm
; Source    M   X   Instruction       Interpretation
3C:AE7E   8   8   LDA $3E           ; This reads only the low byte of the exhaust link.
3C:AE80   8   8   BNE $3C:AEA1      ; Nonzero skips allocation and moves the loaded body.
3C:AE82   8   8   LDA $11
3C:AE84   8   8   BIT #$40
3C:AE86   8   8   BEQ $3C:AE8C      ; A clear facing bit selects the left throw.
3C:AE88   8   8   LDY #$81          ; A set bit selects held right $81.
3C:AE8A   8   8   BRA $3C:AE8E      ; Join at the mine allocation.
```

### 3C:AE8C

Complete loading without moving on the same dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:AE8C   8   8   LDY #$80          ; Choose held left $80.
3C:AE8E   8   8   JSR $AF75         ; Request the enemy slot before either accessory.
3C:AE91   8   8   BNE $3C:AEB7      ; Abort on mine exhaustion.
3C:AE93   8   8   LDY #$08
3C:AE95   8   8   JSR $AFE6         ; Request a projectile mount with Y=$08.
3C:AE98   8   8   BNE $3C:AEB7      ; Abort on mount exhaustion.
3C:AE9A   8   8   JSR $B027         ; Request exhaust last.
3C:AE9D   8   8   BNE $3C:AEB7      ; Failure here also aborts.
3C:AE9F   8   8   BRA $3C:AEB6      ; A successful load immediately returns. No descent was integrated.
```

### 3C:AEA1

Descend first, position the payload, then test the release row.

```asm
; Source    M   X   Instruction       Interpretation
3C:AEA1   8   8   JSL $02D78E       ; Integrate using stored velocity without subtracting acceleration.
3C:AEA5   8   8   JSR $B178         ; Copy integer coordinates into the mine.
3C:AEA8   8   8   REP #$20
3C:AEAA  16   8   LDA $08
3C:AEAC  16   8   CMP $35           ; Compare the resulting row against the original anchor.
3C:AEAE  16   8   SEP #$20
3C:AEB0   8   8   BMI $3C:AEB6      ; The sign of current Y minus the anchor keeps the dive moving while the current row is numerically smaller.
3C:AEB2   8   8   LDA #$02
3C:AEB4   8   8   STA $03           ; Equality or a nonnegative difference schedules the throw on the next dispatch.
3C:AEB6   8   8   RTS
```

### 3C:AEB7

Allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
3C:AEB7   8   8   STZ $3E           ; Clear only the low link byte here.
3C:AEB9   8   8   LDA #$04
3C:AEBB   8   8   STA $01           ; Schedule mode four.
3C:AEBD   8   8   STA $02           ; Select silent removal. Already allocated records are not directly freed here.
3C:AEBF   8   8   RTS
```

### 3C:AEC0

Signal both links and reverse vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
3C:AEC0   8   8   REP #$10
3C:AEC2   8  16   LDX $39           ; Use the two-byte mine slot address.
3C:AEC4   8  16   LDA #$01
3C:AEC6   8  16   STA $003B,X       ; Write release byte one at mine +$3B.
3C:AEC9   8  16   LDX $3C           ; Switch X to the mount address.
3C:AECB   8  16   LDA #$01
3C:AECD   8  16   STA $0035,X       ; Trigger mount retraction at +$35.
3C:AED0   8  16   SEP #$10
3C:AED2   8   8   JSR $B136         ; Run the carrier selector helper. Placement four selects two.
3C:AED5   8   8   REP #$20
3C:AED7  16   8   LDA $1C
3C:AED9  16   8   EOR #$FFFF        ; Complement $FD00 to $02FF, with no increment.
3C:AEDC  16   8   STA $1C           ; Store upward speed 767/256. This phase does not move the body.
3C:AEDE  16   8   SEP #$20
3C:AEE0   8   8   LDA #$04
3C:AEE2   8   8   STA $03           ; Enter the retraction phase.
3C:AEE4   8   8   RTS
```

### 3C:AEE5

Wait for a marker before ascent.

```asm
; Source    M   X   Instruction       Interpretation
3C:AEE5   8   8   LDA $0F
3C:AEE7   8   8   BPL $3C:AEF3      ; Positive or zero animation byte only advances the existing sequence.
3C:AEE9   8   8   LDA #$04
3C:AEEB   8   8   JSL $04B967       ; On the sign marker start selector four.
3C:AEEF   8   8   LDA #$06
3C:AEF1   8   8   STA $03           ; Schedule phase six.
3C:AEF3   8   8   JSL $04B94A       ; Advance animation on both paths.
3C:AEF7   8   8   RTS
```

### 3C:AEF8

Climb using the complemented velocity.

```asm
; Source    M   X   Instruction       Interpretation
3C:AEF8   8   8   JSL $02D78E       ; Integrate before testing distance.
3C:AEFC   8   8   REP #$20
3C:AEFE  16   8   LDA $35
3C:AF00  16   8   SEC
3C:AF01  16   8   SBC $08           ; Subtract current Y from the saved row.
3C:AF03  16   8   CMP #$0100
3C:AF06  16   8   SEP #$20
3C:AF08   8   8   BMI $3C:AF0E      ; Branch on the sign after comparing the word with $0100. Ordinary distances under 256 keep ascending.
3C:AF0A   8   8   LDA #$08
3C:AF0C   8   8   STA $03           ; Select replacement phase eight.
3C:AF0E   8   8   RTS
```

### 3C:AF0F

Request the successor before retiring this slot.

```asm
; Source    M   X   Instruction       Interpretation
3C:AF0F   8   8   JSR $AF4D         ; The caller ignores allocation failure.
3C:AF12   8   8   LDA #$04
3C:AF14   8   8   STA $01           ; Enter mode four.
3C:AF16   8   8   STA $02           ; A nonzero substate selects silent removal.
3C:AF18   8   8   STZ $3E           ; Invalidate the low link byte.
3C:AF1A   8   8   RTS
```

### 3C:AF4D

Try a new dive at the saved integer anchor.

```asm
; Source    M   X   Instruction       Interpretation
3C:AF4D   8   8   REP #$10
3C:AF4F   8  16   JSL $02D8A7       ; Search the enemy pool. The allocator returns M8/X16.
3C:AF53   8  16   BNE $3C:AF72      ; Skip all writes on failure.
3C:AF55   8  16   INC $0000,X       ; Claim the free record.
3C:AF58   8  16   LDA #$35
3C:AF5A   8  16   STA $000A,X       ; Write carrier ID $35.
3C:AF5D   8  16   LDA #$04
3C:AF5F   8  16   STA $000B,X       ; Write dive placement four.
3C:AF62   8  16   REP #$20
3C:AF64  16  16   LDA $1E
3C:AF66  16  16   STA $0005,X       ; Copy saved integer X only.
3C:AF69  16  16   LDA $35
3C:AF6B  16  16   STA $0008,X       ; Copy saved integer Y only.
3C:AF6E  16  16   SEP #$30
3C:AF70   8   8   LDA #$00          ; Explicitly return zero on success.
3C:AF72   8   8   SEP #$10          ; Restore byte indexes on both paths.
3C:AF74   8   8   RTS
```

### 3C:AF75

Create the held mine and establish both owner references.

```asm
; Source    M   X   Instruction       Interpretation
3C:AF75   8   8   REP #$10
3C:AF77   8  16   JSL $02D8A7       ; The enemy allocator preserves Y and returns M8/X16.
3C:AF7B   8  16   BNE $3C:AFA3      ; Failure leaves the two references unset.
3C:AF7D   8  16   INC $0000,X       ; Increment the free status byte.
3C:AF80   8  16   LDA #$1B
3C:AF82   8  16   STA $000A,X       ; Store ID $1B.
3C:AF85   8  16   TYA
3C:AF86   8  16   STA $000B,X       ; Store the caller-selected low byte of Y as deployment.
3C:AF89   8  16   REP #$20
3C:AF8B  16  16   LDA $05
3C:AF8D  16  16   STA $0005,X       ; Copy integer X.
3C:AF90  16  16   LDA $08
3C:AF92  16  16   CLC
3C:AF93  16  16   ADC #$0010
3C:AF96  16  16   STA $0008,X       ; Place integer Y 16 pixels below the carrier.
3C:AF99  16  16   TDC
3C:AF9A  16  16   STA $003E,X       ; Copy the carrier direct-page address into the mine owner word.
3C:AF9D  16  16   STX $39           ; Store the mine slot address in the carrier.
3C:AF9F  16  16   SEP #$30
3C:AFA1   8   8   LDA #$00          ; Return zero on success.
3C:AFA3   8   8   SEP #$10          ; Reset X/Y width without changing the zero flag.
3C:AFA5   8   8   RTS
```

### 3C:B178

Loaded descent updates only the integer coordinates and selected flags.

```asm
; Source    M   X   Instruction       Interpretation
3C:B178   8   8   REP #$30
3C:B17A  16  16   LDX $39           ; Read the full mine slot pointer.
3C:B17C  16  16   LDA $05
3C:B17E  16  16   STA $0005,X       ; Store integer X, leaving the mine fraction at +$04 intact.
3C:B181  16  16   LDA $08
3C:B183  16  16   CLC
3C:B184  16  16   ADC #$0010
3C:B187  16  16   STA $0008,X       ; Store Y plus 16, preserving +$07.
3C:B18A  16  16   SEP #$20
3C:B18C   8  16   STZ $38           ; Reset scratch for the flag merge.
3C:B18E   8  16   LDA $0011,X
3C:B191   8  16   AND #$3F          ; Keep mine bits 0 through 5.
3C:B193   8  16   TSB $38
3C:B195   8  16   LDA $11
3C:B197   8  16   AND #$80          ; Only the owner high bit is merged.
3C:B199   8  16   TSB $38
3C:B19B   8  16   LDA $38
3C:B19D   8  16   STA $0011,X       ; Write back the flags with bit 6 cleared. Right release later toggles that bit.
3C:B1A0   8  16   SEP #$10          ; Restore byte indexes.
3C:B1A2   8   8   RTS
```

### 3C:AFE6

Allocate the mount in a separate projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
3C:AFE6   8   8   REP #$10
3C:AFE8   8  16   JSL $02D8DE       ; $02:D8DE scans eight records of $40 bytes from $1318. Success stores three at +$28 and sets Z at $02:D8FF, returning M8/X16.
3C:AFEC   8  16   BNE $3C:B024      ; Failure skips the writes.
3C:AFEE   8  16   INC $0000,X       ; Claim the slot.
3C:AFF1   8  16   LDA #$18
3C:AFF3   8  16   STA $000A,X       ; Set type $18.
3C:AFF6   8  16   LDA $18
3C:AFF8   8  16   STA $0018,X       ; Copy +$18.
3C:AFFB   8  16   LDA $11
3C:AFFD   8  16   STA $0011,X       ; Copy render flags.
3C:B000   8  16   LDA $16
3C:B002   8  16   STA $0016,X       ; Copy +$16 into the indexed record.
3C:B005   8  16   LDA #$01
3C:B007   8  16   STA $000B,X       ; Set variant one.
3C:B00A   8  16   TYA
3C:B00B   8  16   STA $0034,X       ; Copy the caller selector at +$34.
3C:B00E   8  16   REP #$20
3C:B010  16  16   LDA $05
3C:B012  16  16   STA $0005,X       ; Set integer X.
3C:B015  16  16   LDA $08
3C:B017  16  16   STA $0008,X       ; Set integer Y.
3C:B01A  16  16   TDC
3C:B01B  16  16   STA $003E,X       ; Store the two-byte owner at mount +$3E.
3C:B01E  16  16   STX $3C           ; Store the mount address at carrier +$3C.
3C:B020  16  16   SEP #$30
3C:B022   8   8   LDA #$00          ; Signal success with zero.
3C:B024   8   8   SEP #$10          ; Restore byte indexes.
3C:B026   8   8   RTS
```

### 3C:B027

Allocate the exhaust last on a dive.

```asm
; Source    M   X   Instruction       Interpretation
3C:B027   8   8   REP #$10
3C:B029   8  16   JSL $02D859       ; $02:D859 scans $20-byte slots at $1818 through $1CF8 and returns M8/X16. Every possible low address byte ends in $8, so zero can signal no exhaust.
3C:B02D   8  16   BNE $3C:B066      ; Skip on exhaustion.
3C:B02F   8  16   INC $0000,X       ; Claim the effect slot.
3C:B032   8  16   LDA #$1E
3C:B034   8  16   STA $000A,X       ; Write type $1E.
3C:B037   8  16   LDA $18
3C:B039   8  16   STA $0018,X       ; Copy +$18.
3C:B03C   8  16   LDA $11
3C:B03E   8  16   STA $0011,X       ; Copy flags.
3C:B041   8  16   LDA $16
3C:B043   8  16   STA $0016,X       ; Copy +$16.
3C:B046   8  16   LDA #$06
3C:B048   8  16   STA $0012,X       ; Set +$12 to six.
3C:B04B   8  16   LDA #$0D
3C:B04D   8  16   STA $001E,X       ; Write selector $0D.
3C:B050   8  16   REP #$20
3C:B052  16  16   LDA $05
3C:B054  16  16   STA $0005,X       ; Copy integer X.
3C:B057  16  16   LDA $08
3C:B059  16  16   STA $0008,X       ; Copy integer Y.
3C:B05C  16  16   TDC
3C:B05D  16  16   STA $001B,X       ; Store the owner word at effect +$1B.
3C:B060  16  16   STX $3E           ; Save the exhaust address at carrier +$3E.
3C:B062  16  16   SEP #$30
3C:B064   8   8   LDA #$00          ; Signal success with zero.
3C:B066   8   8   SEP #$10          ; Restore byte indexes on either path.
3C:B068   8   8   RTS
```

### 07:C777

Mine main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C777   8   8   LDX $01           ; Load the already scaled mode byte.
07:C779   8   8   JSR ($C77D,X)     ; Select the bank-$07 routine by word offset.
07:C77C   8   8   RTL               ; Return to the mine wrapper.
```

### 07:C789

Initialize a mine and separate carried variants.

```asm
; Source    M   X   Instruction       Interpretation
07:C789   8   8   JSL $02E15C       ; With DBR $06, $02:E15C reads the ID $1B record at $06:E310 and selects damage 2, HP 5 and receiver $0C. It returns M8/X8.
07:C78D   8   8   LDA #$00
07:C78F   8   8   STA $7FCD90       ; Clear the shared impact byte at initialization, without checking ownership.
07:C793   8   8   LDA #$06
07:C795   8   8   STA $12           ; Set +$12 to six.
07:C797   8   8   LDA $0B
07:C799   8   8   AND #$7F
07:C79B   8   8   STA $35           ; Save the low seven placement bits.
07:C79D   8   8   LDA $11
07:C79F   8   8   STA $10           ; Save the initial flags.
07:C7A1   8   8   LDA #$02
07:C7A3   8   8   STA $01           ; Select active mode.
07:C7A5   8   8   STZ $02           ; Clear substate.
07:C7A7   8   8   STZ $3B           ; Clear the release signal.
07:C7A9   8   8   STZ $1E           ; Clear both acceleration bytes.
07:C7AB   8   8   STZ $1F
07:C7AD   8   8   REP #$20
07:C7AF  16   8   STZ $1C           ; Clear the vertical speed word.
07:C7B1  16   8   STZ $1A           ; Clear the horizontal speed word.
07:C7B3  16   8   LDA #$C0CB
07:C7B6  16   8   STA $20           ; Install the descriptor word $C0CB.
07:C7B8  16   8   SEP #$20
07:C7BA   8   8   LDA $0B
07:C7BC   8   8   BPL $07:C7C9      ; A clear placement high bit takes the direct deployment table.
07:C7BE   8   8   LDA #$08
07:C7C0   8   8   STA $02           ; Held variants enter state eight.
07:C7C2   8   8   LDA #$00
07:C7C4   8   8   JSL $04B967       ; Start selector zero while stationary.
07:C7C8   8   8   RTS
```

### 07:C7C9

Direct placement uses three entries before the first routine.

```asm
; Source    M   X   Instruction       Interpretation
07:C7C9   8   8   ASL A             ; Double the nonnegative deployment byte.
07:C7CA   8   8   TAX
07:C7CB   8   8   JSR ($C7CF,X)     ; The observed indices are zero, two and four. The code has no range test.
07:C7CE   8   8   RTS
```

### 07:C7D5

Left throw used by placement zero and held release $80.

```asm
; Source    M   X   Instruction       Interpretation
07:C7D5   8   8   LDA #$40
07:C7D7   8   8   STA $1E           ; Set vertical acceleration to $40.
07:C7D9   8   8   REP #$20
07:C7DB  16   8   LDA #$FD80
07:C7DE  16   8   STA $1A           ; Horizontal speed is -640/256.
07:C7E0  16   8   LDA #$0080
07:C7E3  16   8   STA $1C           ; Positive native Y speed gives an initial upward 128/256.
07:C7E5  16   8   SEP #$20
07:C7E7   8   8   LDA #$01
07:C7E9   8   8   JSL $04B967       ; Select the left throw. X8 is shown for direct deployment, while held release arrives X16. This block has no index-sized operands and the selector preserves status.
07:C7ED   8   8   RTS
```

### 07:C7EE

Right throw used by placement one and held release $81.

```asm
; Source    M   X   Instruction       Interpretation
07:C7EE   8   8   LDA #$40
07:C7F0   8   8   STA $1E           ; Set vertical acceleration to $40.
07:C7F2   8   8   REP #$20
07:C7F4  16   8   LDA #$0280
07:C7F7  16   8   STA $1A           ; Horizontal speed is +640/256.
07:C7F9  16   8   LDA #$0080
07:C7FC  16   8   STA $1C           ; The same positive Y speed is used for both throws.
07:C7FE  16   8   SEP #$20
07:C800   8   8   LDA #$02
07:C802   8   8   JSL $04B967       ; Select the right throw. Direct deployment has byte indexes and held release has word indexes, with no width-dependent index operand here.
07:C806   8   8   RTS
```

### 07:C807

Only placement $02 saves a replacement anchor here.

```asm
; Source    M   X   Instruction       Interpretation
07:C807   8   8   STZ $1E           ; No initial gravity increment.
07:C809   8   8   REP #$20
07:C80B  16   8   LDA $05
07:C80D  16   8   STA $37           ; Save integer X separately from active coordinates.
07:C80F  16   8   LDA $08
07:C811  16   8   STA $39           ; Save integer Y.
07:C813  16   8   STZ $1A           ; Clear horizontal speed.
07:C815  16   8   LDA #$FC00
07:C818  16   8   STA $1C           ; Set native Y to $FC00, moving down four pixels per update.
07:C81A  16   8   SEP #$20
07:C81C   8   8   LDA #$04
07:C81E   8   8   STA $02           ; Select the drop state.
07:C820   8   8   LDA #$00
07:C822   8   8   JSL $04B967       ; Start selector zero.
07:C826   8   8   RTS
```

### 07:C83F

The hidden replacement phase bypasses culling and display but still integrates before its handler.

```asm
; Source    M   X   Instruction       Interpretation
07:C83F   8   8   LDA $10
07:C841   8   8   TSB $11           ; Restore saved flag bits.
07:C843   8   8   LDA $02
07:C845   8   8   CMP #$0C
07:C847   8   8   BEQ $07:C857      ; Hidden state $0C jumps directly to motion.
07:C849   8   8   CMP #$08
07:C84B   8   8   BEQ $07:C853      ; Held state $08 bypasses the live-area test but still submits for display.
07:C84D   8   8   JSL $02D58A       ; $02:D58A tests relative X + 64 against 384 and Y + 64 against 352 as unsigned words.
07:C851   8   8   BCS $07:C889      ; Out-of-range mines go to the placement-dependent exit.
07:C853   8   8   JSL $02D636       ; Submit before movement.
07:C857   8   8   JSL $02D7C2       ; $02:D7C2 subtracts signed byte accelerations from the speed words and integrates the 16.8 position. It runs on every hidden countdown update, including expiry.
07:C85B   8   8   LDX $02
07:C85D   8   8   JSR ($C8AA,X)     ; Dispatch state offsets $00..$0C through the seven bank-$07 words at $C8AA. X is a byte offset, not an ordinal.
07:C860   8   8   LDA $02           ; Re-read the substate after the handler.
07:C862   8   8   CMP #$0C
07:C864   8   8   BEQ $07:C884      ; Only a still-hidden mine skips the entire tail. Expiry has already set +$02 to four.
07:C866   8   8   JSL $04CB74       ; Run the weapon check.
07:C86A   8   8   BEQ $07:C872      ; Zero goes directly to the animation call.
07:C86C   8   8   BMI $07:C885      ; Negative selects destructive removal.
07:C86E   8   8   LDA #$0E
07:C870   8   8   TRB $11           ; Clear bits $0E on a positive result.
07:C872   8   8   JSL $04B94A       ; Advance the animation.
07:C876   8   8   JSL $04CB31       ; Run the contact pass.
07:C87A   8   8   DEC $36           ; This second use of +$36 can wrap zero to $FF after expiry if the tail is reached.
07:C87C   8   8   BNE $07:C884      ; Only a decrement to zero clears the shared byte.
07:C87E   8   8   LDA #$00
07:C880   8   8   STA $7FCD90       ; Clear the global impact byte without a per-mine ownership test.
07:C884   8   8   RTS
```

### 07:C885

Lethal result from the active mine handler.

```asm
; Source    M   X   Instruction       Interpretation
07:C885   8   8   STZ $02           ; Zero substate marks explosive removal for a non-replacing mine.
07:C887   8   8   BRA $07:C893      ; Jump to the full placement test.
```

### 07:C889

Select silent removal or placed replacement from the complete placement byte.

```asm
; Source    M   X   Instruction       Interpretation
07:C889   8   8   LDA $0B
07:C88B   8   8   CMP #$02
07:C88D   8   8   BEQ $07:C8A1      ; Exactly $02 skips the shatter helper when leaving the live area. A carried drop $82 does not qualify.
07:C88F   8   8   LDA #$02
07:C891   8   8   STA $02           ; Other out-of-bounds mines mark silent removal.
07:C893   8   8   LDA $0B
07:C895   8   8   CMP #$02
07:C897   8   8   BEQ $07:C89E      ; A lethal placed $02 goes through the shatter call before waiting.
07:C899   8   8   LDA #$04
07:C89B   8   8   STA $01           ; Other placements switch to removal mode.
07:C89D   8   8   RTS
```

### 07:C89E

Start the hidden wait.

```asm
; Source    M   X   Instruction       Interpretation
07:C89E   8   8   JSR $CB3F         ; Request destruction effects for a lethal placed drop. Live-area exit enters below this call.
07:C8A1   8   8   LDA #$78
07:C8A3   8   8   STA $36           ; Store 120 in the byte otherwise used for impact countdown.
07:C8A5   8   8   LDA #$0C
07:C8A7   8   8   STA $02           ; Select state $0C without resetting speeds, accelerations, fractions or the saved anchor.
07:C8A9   8   8   RTS
```

### 07:C8B8

Main mode four cleans up on its own dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C8B8   8   8   LDA $02
07:C8BA   8   8   BNE $07:C8C5      ; Nonzero substate bypasses both shatter and pickup.
07:C8BC   8   8   JSR $CB3F         ; Request shatter for destructive removal.
07:C8BF   8   8   LDA #$06
07:C8C1   8   8   JSL $04D5E5       ; Request drop row six.
07:C8C5   8   8   JSL $02D928       ; Release the old slot directly, clearing words +$00, +$02 and +$0E.
07:C8C9   8   8   RTS
```

### 07:CA07

Held mine tests the owner before deciding whether it can release.

```asm
; Source    M   X   Instruction       Interpretation
07:CA07   8   8   REP #$10
07:CA09   8  16   LDX $3E           ; Read the two-byte owner address.
07:CA0B   8  16   LDA $0000,X
07:CA0E   8  16   BEQ $07:CA48      ; A zero owner status selects silent cleanup.
07:CA10   8  16   LDA $003E,X       ; Only the low byte of the owner exhaust link is read.
07:CA13   8  16   BEQ $07:CA48      ; A missing link takes precedence over mode four and over the release byte.
07:CA15   8  16   LDA $0001,X
07:CA18   8  16   CMP #$04
07:CA1A   8  16   BEQ $07:CA20      ; A live, linked owner in mode four also releases a mine.
07:CA1C   8  16   LDA $3B
07:CA1E   8  16   BEQ $07:CA32      ; With no signal stay held.
07:CA20   8  16   LDA $0B
07:CA22   8  16   AND #$7F          ; Mask off the carried bit only for choosing the launch style.
07:CA24   8  16   BEQ $07:CA35      ; Low seven bits zero take the left throw.
07:CA26   8  16   CMP #$01
07:CA28   8  16   BEQ $07:CA3A      ; One selects the right throw.
07:CA2A   8  16   LDA #$40
07:CA2C   8  16   STA $1E           ; Other carried variants enable vertical acceleration without loading an initial throw speed.
07:CA2E   8  16   LDA #$04
07:CA30   8  16   STA $02           ; Choose the drop phase. Position integration on this update has already happened.
07:CA32   8  16   SEP #$10          ; Restore byte indexes.
07:CA34   8   8   RTS
```

### 07:CA35

Release to the left.

```asm
; Source    M   X   Instruction       Interpretation
07:CA35   8  16   JSR $C7D5         ; Enter the common left throw with word indexes.
07:CA38   8  16   BRA $07:CA43      ; Join the state reset.
```

### 07:CA3A

Release to the right or finish a throw.

```asm
; Source    M   X   Instruction       Interpretation
07:CA3A   8  16   LDA $11
07:CA3C   8  16   EOR #$40          ; Toggle bit 6 rather than forcing it on. The carrier follow step cleared it beforehand.
07:CA3E   8  16   STA $11           ; Store the new facing.
07:CA40   8  16   JSR $C7EE         ; Enter the right throw with word indexes.
07:CA43   8  16   STZ $02           ; Both throws use substate zero on the next dispatch.
07:CA45   8  16   SEP #$10          ; Restore byte indexes.
07:CA47   8   8   RTS
```

### 07:CA48

Orphaned mine.

```asm
; Source    M   X   Instruction       Interpretation
07:CA48   8  16   SEP #$10          ; Return to byte indexes.
07:CA4A   8   8   LDA #$04
07:CA4C   8   8   STA $01           ; Schedule mode four.
07:CA4E   8   8   STA $02           ; The nonzero substate suppresses shatter and drop.
07:CA50   8   8   RTS
```

### 07:CA51

Rest state.

```asm
; Source    M   X   Instruction       Interpretation
07:CA51   8   8   RTS               ; Return without changing velocity or state in this subroutine.
```

### 07:CA52

One allocation attempt when the hidden timer expires.

```asm
; Source    M   X   Instruction       Interpretation
07:CA52   8   8   DEC $36           ; Decrement after the common motion pass.
07:CA54   8   8   BNE $07:CA5F      ; A nonzero result stays hidden and skips the tail in the caller.
07:CA56   8   8   JSR $CB0C         ; Try to create a replacement before this record has been released.
07:CA59   8   8   LDA #$04
07:CA5B   8   8   STA $01           ; Schedule removal unconditionally, even if the pool was full.
07:CA5D   8   8   STA $02           ; Substate four suppresses effects at the removal dispatch but no longer meets the hidden-state check in the current caller.
07:CA5F   8   8   RTS
```

### 07:CB0C

Recreate from the saved anchor without copying the old fractional position.

```asm
; Source    M   X   Instruction       Interpretation
07:CB0C   8   8   REP #$10
07:CB0E   8  16   JSL $02D8A7       ; $02:D8A7 checks 15 enemy records at $0D18..$10D7 in steps of $40. Both outcomes return M8/X16.
07:CB12   8  16   BNE $07:CB3C      ; If no record is free, restore byte widths without writing a replacement.
07:CB14   8  16   INC $0000,X       ; Increment the new slot status.
07:CB17   8  16   LDA #$1B
07:CB19   8  16   STA $000A,X       ; Assign ID $1B.
07:CB1C   8  16   LDA $18
07:CB1E   8  16   STA $0018,X       ; Copy +$18 into the new slot.
07:CB21   8  16   LDA $16
07:CB23   8  16   STA $0016         ; This is absolute STA $0016, with no X index. It writes scratch, not the new actor field. Normal initialization later establishes +$16 at $02:E191.
07:CB26   8  16   LDA $0B
07:CB28   8  16   STA $000B,X       ; Copy the original deployment byte.
07:CB2B   8  16   LDA $10
07:CB2D   8  16   STA $0011,X       ; Copy saved flags to the new +$11.
07:CB30   8  16   REP #$20
07:CB32  16  16   LDA $37
07:CB34  16  16   STA $0005,X       ; Write the saved X word only, leaving +$04 untouched.
07:CB37  16  16   LDA $39
07:CB39  16  16   STA $0008,X       ; Write the saved Y word only, leaving +$07 untouched.
07:CB3C  16  16   SEP #$30          ; Return with byte registers. No spawn-marker pointer transfer appears here.
07:CB3E   8   8   RTS
```

### 07:C8CA

Flying collision test, up to the wall and ground branch.

```asm
; Source    M   X   Instruction       Interpretation
07:C8CA   8   8   JSL $04C0F7       ; Resolve terrain before testing flags.
07:C8CE   8   8   LDA $2B
07:C8D0   8   8   BIT #$03
07:C8D2   8   8   BNE $07:C92B      ; A side hit wins over the floor event.
07:C8D4   8   8   BIT #$04
07:C8D6   8   8   BNE $07:C8F7      ; If there was no side hit, bit 2 selects the landing path.
```

### 07:C95D

Rolling collision test, up to the support branch.

```asm
; Source    M   X   Instruction       Interpretation
07:C95D   8   8   JSL $04C0F7       ; Resolve terrain for rolling.
07:C961   8   8   LDA $2B
07:C963   8   8   BIT #$03
07:C965   8   8   BNE $07:C92B      ; Either wall bit selects the same impact routine.
07:C967   8   8   BIT #$04
07:C969   8   8   BEQ $07:C994      ; Missing support takes the fall path.
```

### 07:C92B

Wall impact uses the same timer as the replacement wait.

```asm
; Source    M   X   Instruction       Interpretation
07:C92B   8   8   LDA #$20
07:C92D   8   8   JSL $04D577       ; Trigger horizontal shake with argument $20.
07:C931   8   8   LDA #$01
07:C933   8   8   STA $7FCD90       ; Set the shared byte to one.
07:C937   8   8   LDA #$02
07:C939   8   8   STA $36           ; Load two. If the ordinary active tail completes this dispatch it decrements to one immediately.
07:C93B   8   8   LDA $1F
07:C93D   8   8   BEQ $07:C943      ; Leave zero horizontal acceleration unchanged.
07:C93F   8   8   EOR #$FF
07:C941   8   8   STA $1F           ; Store the byte complement for a nonzero acceleration.
07:C943   8   8   REP #$20
07:C945  16   8   LDA $1A
07:C947  16   8   EOR #$FFFF
07:C94A  16   8   STA $1A           ; Complement the horizontal velocity word without adding one.
07:C94C  16   8   SEP #$20
07:C94E   8   8   JSR $CA60         ; Request impact smoke before changing spin.
07:C951   8   8   LDA $35
07:C953   8   8   EOR #$01
07:C955   8   8   STA $35           ; Toggle the low spin bit.
07:C957   8   8   INC A
07:C958   8   8   JSL $04B967       ; Select the new spin animation.
07:C95C   8   8   RTS
```

### 07:C9A6

Drop collision test.

```asm
; Source    M   X   Instruction       Interpretation
07:C9A6   8   8   JSL $04C0F7       ; Resolve terrain for vertical motion.
07:C9AA   8   8   LDA $2B
07:C9AC   8   8   BIT #$04
07:C9AE   8   8   BNE $07:C9B1      ; Only the floor bit selects landing. This branch does not route through the side-hit handler.
07:C9B0   8   8   RTS
```

### 07:C9EF

Delayed start of a left roll.

```asm
; Source    M   X   Instruction       Interpretation
07:C9EF   8   8   STZ $35           ; Clear the spin choice.
07:C9F1   8   8   LDA #$40
07:C9F3   8   8   STA $1F           ; Set horizontal acceleration $40, subtracted on the next integrated update.
07:C9F5   8   8   REP #$20
07:C9F7  16   8   STZ $1A           ; Clear the horizontal speed word.
07:C9F9  16   8   SEP #$20
07:C9FB   8   8   LDA #$02
07:C9FD   8   8   STA $02           ; Select rolling state two.
07:C9FF   8   8   LDA $35
07:CA01   8   8   INC A
07:CA02   8   8   JSL $04B967       ; Set the selector from spin plus one.
07:CA06   8   8   RTS
```

### 07:C8D8

Airborne clamps after the terrain test.

```asm
; Source    M   X   Instruction       Interpretation
07:C8D8   8   8   REP #$20
07:C8DA  16   8   LDA $1C
07:C8DC  16   8   SEC
07:C8DD  16   8   SBC #$FC00
07:C8E0  16   8   BPL $07:C8E7      ; Keep Y when subtracting $FC00 gives a nonnegative word.
07:C8E2  16   8   LDA #$FC00
07:C8E5  16   8   STA $1C           ; Otherwise clamp the fall to four pixels.
07:C8E7  16   8   LDA $1A
07:C8E9  16   8   SEC
07:C8EA  16   8   SBC #$0280
07:C8ED  16   8   BMI $07:C8F4      ; Only the positive X limit is checked in this phase.
07:C8EF  16   8   LDA #$0280
07:C8F2  16   8   STA $1A           ; Store the positive cap.
07:C8F4  16   8   SEP #$20
07:C8F6   8   8   RTS
```

### 07:C8F7

Flying landing uses an arithmetic shift for strong rebounds.

```asm
; Source    M   X   Instruction       Interpretation
07:C8F7   8   8   LDA #$20
07:C8F9   8   8   JSL $04D599       ; Request vertical shake.
07:C8FD   8   8   REP #$20
07:C8FF  16   8   LDA $1C
07:C901  16   8   BPL $07:C907      ; Positive Y is already a magnitude.
07:C903  16   8   DEC A
07:C904  16   8   EOR #$FFFF        ; For negative Y decrement then complement to obtain the magnitude.
07:C907  16   8   CMP #$0080
07:C90A  16   8   BCC $07:C91E      ; Below $80 enter rolling instead of rebounding.
07:C90C  16   8   LDA $1C
07:C90E  16   8   CLC
07:C90F  16   8   EOR #$FFFF        ; Complement the original velocity without an increment.
07:C912  16   8   BPL $07:C915      ; Prepare the carry to copy the sign through ROR.
07:C914  16   8   SEC
07:C915  16   8   ROR A
07:C916  16   8   STA $1C           ; Store the arithmetic half of the complement.
07:C918  16   8   SEP #$20
07:C91A   8   8   JSR $CAAC         ; Request impact debris.
07:C91D   8   8   RTS
```

### 07:C91E

Weak landing.

```asm
; Source    M   X   Instruction       Interpretation
07:C91E  16   8   SEP #$20
07:C920   8   8   STZ $1E           ; Stop accelerating vertically.
07:C922   8   8   STZ $1C
07:C924   8   8   STZ $1D           ; Clear the high speed byte after the low byte.
07:C926   8   8   LDA #$02
07:C928   8   8   STA $02           ; Enter rolling state two.
07:C92A   8   8   RTS
```

### 07:C96B

Rolling speed cap, positive side.

```asm
; Source    M   X   Instruction       Interpretation
07:C96B   8   8   REP #$20
07:C96D  16   8   LDA $1A
07:C96F  16   8   BMI $07:C982      ; Negative speed takes the signed opposite test.
07:C971  16   8   SEC
07:C972  16   8   SBC #$0280
07:C975  16   8   BMI $07:C991      ; Keep smaller positive values.
07:C977  16   8   LDA #$0280
07:C97A  16   8   STA $1A           ; At equality or above store +640.
07:C97C  16   8   SEP #$20
07:C97E   8   8   STZ $1F           ; Stop horizontal acceleration.
07:C980   8   8   BRA $07:C991      ; Join the byte return.
```

### 07:C982

Rolling speed cap, negative side.

```asm
; Source    M   X   Instruction       Interpretation
07:C982  16   8   CLC
07:C983  16   8   ADC #$0280
07:C986  16   8   BPL $07:C991      ; A result of zero bypasses the clamp, unlike the positive equality case.
07:C988  16   8   LDA #$FD80
07:C98B  16   8   STA $1A           ; Clamp only below -640.
07:C98D  16   8   SEP #$20
07:C98F   8   8   STZ $1F           ; Stop horizontal acceleration on clamp.
07:C991   8   8   SEP #$20          ; The join handles either accumulator width.
07:C993   8   8   RTS
```

### 07:C994

Leaving support.

```asm
; Source    M   X   Instruction       Interpretation
07:C994   8   8   LDA #$40
07:C996   8   8   STA $1E           ; Start vertical acceleration.
07:C998   8   8   STZ $1F           ; Clear horizontal acceleration.
07:C99A   8   8   REP #$20
07:C99C  16   8   LDA #$FF80
07:C99F  16   8   STA $1C           ; Give the mine a downward half-pixel speed.
07:C9A1  16   8   SEP #$20
07:C9A3   8   8   STZ $02           ; Enter flight.
07:C9A5   8   8   RTS
```

### 07:C9B1

First placed-drop landing.

```asm
; Source    M   X   Instruction       Interpretation
07:C9B1   8   8   LDA $1E
07:C9B3   8   8   BNE $07:C9CF      ; Any nonzero vertical acceleration skips this rebound. This includes the held vertical release.
07:C9B5   8   8   LDA #$20
07:C9B7   8   8   JSL $04D599       ; Request vertical shake.
07:C9BB   8   8   REP #$20
07:C9BD  16   8   LDA $1C
07:C9BF  16   8   EOR #$FFFF
07:C9C2  16   8   LSR A             ; Halve the complemented word with logical LSR. For $FC00 the result is $01FF.
07:C9C3  16   8   STA $1C           ; Store the new upward speed.
07:C9C5  16   8   SEP #$20
07:C9C7   8   8   LDA #$40
07:C9C9   8   8   STA $1E           ; Enable acceleration for subsequent updates.
07:C9CB   8   8   JSR $CAAC         ; Request landing debris.
07:C9CE   8   8   RTS
```

### 07:C9CF

Second placed landing or first carried landing.

```asm
; Source    M   X   Instruction       Interpretation
07:C9CF   8   8   SEP #$20
07:C9D1   8   8   STZ $1E           ; Clear vertical acceleration.
07:C9D3   8   8   STZ $1C
07:C9D5   8   8   STZ $1D           ; Complete the two-byte vertical speed clear.
07:C9D7   8   8   JSR $CAC9         ; Probe the left sample before the right.
07:C9DA   8   8   BNE $07:C9EA      ; A nonzero returned acceleration selects rolling.
07:C9DC   8   8   LDA $0B
07:C9DE   8   8   BPL $07:C9E5      ; On flat ground a clear deployment high bit takes the placed branch.
07:C9E0   8   8   LDA #$0A
07:C9E2   8   8   STA $02           ; A carried drop instead rests at offset $0A.
07:C9E4   8   8   RTS
```

### 07:C9E5

Flat placed deployment.

```asm
; Source    M   X   Instruction       Interpretation
07:C9E5   8   8   LDA #$06
07:C9E7   8   8   STA $02           ; Select the delayed roll initialization at offset six.
07:C9E9   8   8   RTS
```

### 07:C9EA

Recognized slope.

```asm
; Source    M   X   Instruction       Interpretation
07:C9EA   8   8   LDA #$02
07:C9EC   8   8   STA $02           ; Go directly to rolling state two with acceleration and spin set by the probe.
07:C9EE   8   8   RTS
```

### 07:CAC9

Slope sample order and offsets.

```asm
; Source    M   X   Instruction       Interpretation
07:CAC9   8   8   LDA #$12
07:CACB   8   8   STA $2A           ; Set vertical sample offset +18.
07:CACD   8   8   LDA #$F5
07:CACF   8   8   STA $29           ; Horizontal offset $F5 is -11.
07:CAD1   8   8   JSL $04BE4F       ; Sample the first point.
07:CAD5   8   8   CMP #$01
07:CAD7   8   8   BEQ $07:CAF1      ; Type one selects left roll.
07:CAD9   8   8   CMP #$02
07:CADB   8   8   BEQ $07:CAF1      ; Type two also selects left roll without testing the other point.
07:CADD   8   8   LDA #$11
07:CADF   8   8   STA $29           ; Change horizontal offset to +17.
07:CAE1   8   8   JSL $04BE4F       ; Sample the second point.
07:CAE5   8   8   CMP #$03
07:CAE7   8   8   BEQ $07:CAFD      ; Type three selects right roll.
07:CAE9   8   8   CMP #$04
07:CAEB   8   8   BEQ $07:CAFD      ; Type four also selects right roll.
07:CAED   8   8   LDA #$00
07:CAEF   8   8   BRA $07:CB09      ; With neither class return zero and clear horizontal acceleration.
```

### 07:CAF1

Left slope choice.

```asm
; Source    M   X   Instruction       Interpretation
07:CAF1   8   8   LDA #$01
07:CAF3   8   8   JSL $04B967       ; Set selector one.
07:CAF7   8   8   STZ $35           ; Set spin zero.
07:CAF9   8   8   LDA #$40
07:CAFB   8   8   BRA $07:CB09      ; Return $40 for acceleration to the left.
```

### 07:CAFD

Right slope choice and shared horizontal acceleration store.

```asm
; Source    M   X   Instruction       Interpretation
07:CAFD   8   8   LDA #$02
07:CAFF   8   8   JSL $04B967       ; Set selector two.
07:CB03   8   8   LDA #$01
07:CB05   8   8   STA $35           ; Set spin one.
07:CB07   8   8   LDA #$C0          ; $C0 sign-extends to -64. The motion helper subtracts it, so X accelerates to the right.
07:CB09   8   8   STA $1F           ; Store the selected byte without changing the zero flag used by the caller.
07:CB0B   8   8   RTS
```

### 02:D7C2

Velocity update reached even for a hidden replacement.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP               ; Save incoming widths.
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; Positive or zero vertical acceleration needs no sign extension.
02:D7D0  16   8   ORA #$FF00        ; Sign-extend a negative byte.
02:D7D3  16   8   SBC $1C           ; Compute acceleration minus old vertical velocity.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Complement plus increment gives old velocity minus acceleration.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Repeat the sign test on the horizontal acceleration byte.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Store old X velocity minus signed horizontal acceleration.
02:D7F1  16   8   BRA $02:D78F      ; Enter the position update after its status push because this path saved status itself.
```

### 02:D78E

Carrier motion enters one byte before the shared integration path.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save the caller status without updating either velocity.
```

### 02:D78F

Integrate a 16.8 position using signed 8.8 velocities.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Enter from the mine with word A or the carrier with byte A. Force word A and clear carry.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Write the X fraction and low integer byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Nonnegative X needs a zero extension byte.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Propagate carry and sign to high X.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Native Y subtracts velocity from position.
02:D7AB  16   8   STA $07           ; Write the Y fraction and low integer byte.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Initialize sign scratch to zero.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Negative Y velocity needs an extension byte of $FF.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Apply borrow and sign to high Y.
02:D7C0   8   8   PLP               ; Restore caller status before RTL at $02:D7C1.
```

## Sources

- `docs/enemies/native/review/X3-GansekiCarrier.md`
- `docs/enemies/native/review/X3-GansekiMine.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrier.cs`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiMine.cs`
- `XSharp.Tests/X3GansekiCarrierReviewTests.cs`
- `XSharp.Tests/X3GansekiMineReviewTests.cs`

## Open questions

- GansekiMine.BeginReplacement zeros exposed velocity. UpdateController then counts down and returns before motion. The native phase calls $02:D7C2 first. For example, entering with native Y speed $FC00 and zero vertical acceleration would advance hidden Y by 480 pixels in 120 calls if no other state changed. This arithmetic example is not a capture. The successor still uses the saved anchor.
- The managed Replace method calls Kill on expiry. The native routine writes mode and substate four and leaves the actual $02:D928 cleanup to a later mode dispatch. The existing placed-death regression checks creation after 120 updates and the restored placement, not the hidden trajectory, transient collision tail or full-pool failure.
- GansekiCarrier.ReleasePayload calls the mine directly, including on lethal damage. The ROM held handler checks owner status and the low exhaust byte before reading death mode or the release latch. If its owner has already cleared the link, the mine requests silent removal. Slot execution order and reuse determine whether this distinction occurs in play.
- This review follows the mine-related carrier routes, motion and replacement. Rocks, stationary gun timing, alternate damage states, final visual alignment and other consumers of $7F:CD90 are outside the traced paths. Candidate deployment indices assume normal game inputs. No movie, build or emulator run was performed.
