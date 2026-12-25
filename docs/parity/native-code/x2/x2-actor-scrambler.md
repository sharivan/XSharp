# X2 — Scrambler admission, rotor release and Crystal Hunter reflection

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The 13 packed event streams contain eight type 3 ID $0A records, five in stage 00, two in 05 and one in 09. All eight have parameter zero. Admission uses a shared byte capped at three for ordinary placements. The body reserves object $08 in a separate pool before rising. The original initializer leaves the weapon response row at three. The immediate at $02:B1C4 writes contact damage through $02:B1C6. A qualifying ordinary Crystal Hunter hit therefore reads $80 at $06:F4CF, schedules reversal and returns zero damage. The XSharp opt-in for this actor cites that immediate as evidence for row one. The static path contradicts that annotation and the receiver flags. Ordinary removal signals release explicitly. The rotor's owner-ID mismatch path schedules retirement instead. The parent also decrements a positive shared count on the bypass removal path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scrambler body at D | +$01 | 1 | Main phase as an even offset into four bank-$02 words. Initialization, active, teardown and presentation use $00, $02, $04 and $06. | `02:B192`, `02:B1DE`, `02:B229` |
| Scrambler body at D | +$02 | 1 | Active action offset, then teardown reason. Allocation is zero, rise two, attack four, spin six and close eight. | `02:B1E0`, `02:B1EC`, `02:B278`, `02:B225` |
| Scrambler body at D | +$03 | 1 | Action-specific substep. Reset each time rotor allocation succeeds. | `02:B1E2`, `02:B27A` |
| Scrambler body at D | +$0B | 1 | Nonzero skips ordinary admission counting. In the packed stage streams the zero-based placement indices are 1, 32, 37, 41 and 43 in stage 00, 60 and 62 in 05, and 14 in 09. Each parameter is zero. | `02:B19F`, `02:B1A1` |
| Scrambler body at D | +$0E | 1 | Previous submission flag for the action phase, refreshed before weapon collision checks. | `00:D21F`, `02:B1F5`, `08:D7A8` |
| Scrambler body at D | +$20 | 2 | Bank-$06 collision descriptor address, independent of the weapon response row. Compact and extended records are spaced ten bytes apart at $C175, $C17F and $C189. | `02:B4D4`, `02:B4DC`, `02:B4E6`, `02:B4F1` |
| Scrambler body at D | +$26 | 1 | Contact damage to the player. The immediate one at $02:B1C4 is consumed by this field. | `02:B1C4`, `02:B1C6` |
| Scrambler body at D | +$27 | 1 | HP starts at one. The weapon scanner masks bit 7 before testing for zero. | `02:B1C2`, `08:D79C`, `08:D7A0` |
| Scrambler body at D | +$28 | 1 | Weapon response row three inherited from common setup. The actor's own direct-page stores in the reviewed lifecycle do not select row one. | `00:DA28`, `08:DAB2`, `08:DAB4` |
| Scrambler body at D | +$30 | 1 | Receiver disable byte. Cleared by common initialization and tested before overlap. | `00:DA44`, `08:D7A4` |
| Scrambler body at D | +$31 | 2 | Integer X origin for comparing distance from the placement. | `02:B1D2` |
| Scrambler body at D | +$33 | 1 | Saved attributes ORed into the active actor before each behavior dispatch. | `02:B1BA`, `02:B1E8`, `02:B4C3` |
| Scrambler body at D | +$37 | 1 | Sticky player contact flag. The actor samples the result after its movement action completes. | `02:B1D8`, `02:B219` |
| Scrambler body at D | +$39 | 1 | Descriptor selection flag. Nonzero enables the two sequential weapon checks. | `02:B1DA`, `02:B4CD`, `02:B4D2`, `02:B331`, `02:B3E2` |
| Scrambler body at D | +$3D | 2 | Low-WRAM link to the rotor. Zero until the independent small-object allocation succeeds. | `02:B1D4`, `02:B245` |
| Rotor slot | +$1A | 2 | Owner direct page copied by the body. The rotor reuses this word after release. | `02:B248`, `07:F681`, `07:F6A6`, `00:D970` |
| Low WRAM | $1F61 | 1 | Shared unsigned count. The ordinary gate rejects three and above. Accepted placements increment before rotor allocation. | `02:B1A3`, `02:B1A6`, `02:B1AF`, `02:B4AE`, `02:B4B4`, `04:DB3B`, `07:F2B6`, `02:B5F4`, `02:B80F` |
| Low WRAM | $0004 | 1 | Weapon result staged across contact-coordinate calculation. Reflection clears it, so the caller sees Z set. | `08:DACE`, `08:DB96`, `08:DB54`, `08:DB77` |
| Low WRAM | $0005 | 1 | Special reaction indicator. The nonzero case sets overflow independently of the damage result. | `08:DAC3`, `08:DB99`, `08:DB58`, `08:DB75` |
| Player weapon record | +$01 | 1 | Phase four requests reflection. That phase negates X velocity and restores flight phase two. | `08:DB82`, `01:8D1C`, `01:8D9C` |
| Player weapon record | +$30 | 1 | Collision disable counter. Reaction increments it from zero, then the reversal routine loads 30 and immediately decrements once. | `08:D7B6`, `08:DB93`, `01:8DA0`, `01:8DA6` |
| Player weapon record | +$38 | 2 | Body pointer assigned before the column-seven lookup, including on a reflected hit. | `08:DAAF` |
| Response directory, data bank $06 | $F3A4 + 2*row | 2 | Unsigned offset relative to $F3A4. Row three points $0124 bytes ahead. The weapon ID indexes individual response bytes within that row. | `08:DAB9`, `08:DABD`, `08:DAD4` |
| Response data, bank $06 | $F4C8 + column | 1 | Column $07 reads $80, with the high bit indicating a handler and the lower seven bits selecting an even offset in the reaction table. | `08:DAD4`, `08:DAD7`, `08:DADC`, `08:DADF` |
| Scrambler body at D | +$05 | 2 | Integer X copied into the ballistic calculation and compared to the original anchor. | `02:B30A`, `02:B3EF`, `02:B3FD`, `02:B5AA` |
| Scrambler body at D | +$08 | 2 | Integer Y increases downward. Equal to the saved rise target still causes one more upward step. | `02:B2BB`, `02:B30F`, `02:B36B`, `02:B568` |
| Scrambler body at D | +$0F | 1 | Bit 7 marks the opening, spin and closing transitions before the later animation advance. | `02:B2F7`, `02:B3A1`, `02:B3DD` |
| Scrambler body at D | +$1A | 2 | Signed 8.8 horizontal velocity. The tether permits offset -384 and constrains +384. Side contacts cancel the entire word. | `02:B321`, `02:B34D`, `02:B34F`, `02:B411`, `02:B5CB` |
| Scrambler body at D | +$1C | 2 | Signed vertical 8.8 velocity with upward positive. The ballistic output is negated before the dive. | `02:B296`, `02:B32A`, `02:B363`, `02:B56F`, `02:B5A1` |
| Scrambler body at D | +$1E | 1 | Unsigned upward acceleration in subpixels per squared update. Its dive value is 64. | `02:B2A0`, `02:B335`, `02:B3C8` |
| Scrambler body at D | +$2B | 1 | Terrain bits 0 and 1 report side hits, bit 2 floor and bit 3 ceiling. Hover uses the preceding probe flags before the next probe. | `02:B2CA`, `02:B347`, `02:B353`, `02:B57A` |
| Scrambler body at D | +$34 | 1 | Drift countdown. Low seven bits of the random state plus 16 yield 16 to 143 updates. | `02:B423`, `02:B430` |
| Scrambler body at D | +$35 | 2 | Snapshot of player Y minus 64. The comparison is unsigned and does not resample player Y while rising. | `02:B291`, `02:B2BD` |
| Scrambler body at D | +$38 | 1 | Two-marker spin countdown, reused as the ordinal for debris creation after a fatal response. | `02:B38E`, `02:B3A6`, `02:B208`, `02:B444`, `02:B458` |
| Scrambler body at D | +$3A | 2 | Integer hover center initialized from body Y, displaced by one pixel according to previous terrain contacts. | `02:B56A`, `02:B581`, `02:B58A`, `02:B58C` |
| Scrambler body at D | +$3C | 1 | Even offset zero initializes hover and two integrates it. Reset for opening, spin and closing. | `02:B2ED`, `02:B392`, `02:B3D0`, `02:B55D`, `02:B577` |
| Debris lookup, DBR $06 | $C193 + piece | 1 | Only indices 5 through 1 are used. Their masks in allocation order are $40, $00, $80, $00, $40. Each mask is ORed with the body before clearing bits 1 through 3. | `02:B444`, `02:B47B`, `02:B47E`, `02:B480`, `02:B483` |
| Debris object at X | +$0B | 1 | The five requested selectors are $82, $82, $81, $81 and $80. The high bit is forced independently of the attribute mask. | `02:B458`, `02:B45A`, `02:B45B`, `02:B45D` |
| Rotor slot | +$01 | 1 | Main phase zero initializes, two follows or accelerates, four retires. A mismatch selects four without a release impulse. | `07:F647`, `07:F662`, `07:F69D`, `07:F6C2` |
| Rotor slot | +$02 | 1 | Zero selects follow and two selects explicit release. The parent writes two only while retiring with a nonzero rotor address. | `07:F664`, `07:F66C`, `02:B4A6` |
| Rotor slot | +$03 | 1 | Zero enters release preparation before the first acceleration. The parent clears it when signaling release. | `02:B4A9`, `07:F6A0`, `07:F6B0` |
| Rotor slot | +$05 | 2 | Integer body X while attached. Fractional X at +$04 does not come from the parent. | `02:B24D`, `07:F68F` |
| Rotor slot | +$08 | 2 | Integer body Y while attached. Fractional Y at +$07 belongs to the small-object slot. | `02:B252`, `07:F694` |
| Rotor slot | +$1C | 2 | Upward-positive 8.8 speed after release. Starts at zero, then increases by 16 per movement update. | `07:F6A8`, `00:D962`, `00:D9CA` |
| Rotor slot | +$1E | 1 | Unsigned vertical acceleration. Initialized with a single-byte write during release. | `07:F6AE`, `00:D95B`, `00:D95D` |
| Rotor slot | +$1F | 1 | Unsigned horizontal decrement read by $00:D957. Neither the reviewed parent allocation nor rotor release explicitly initializes it. | `00:D965`, `00:D967`, `00:D970` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBA2` | `94 FC` | `00` | `00:FC94` | `00:D225` | Type 3 ID $0A in the $FB8E directory. |
| `00:FC95` | `92 B1 02` | encoded | `02:B192` | `00:FC94` | Scrambler body entry. |
| `02:B197` | `9F B1` | `02` | `02:B19F` | `02:B194` | Initialize and check population. |
| `02:B199` | `E8 B1` | `02` | `02:B1E8` | `02:B194` | Dispatch active behavior. |
| `02:B19B` | `3C B4` | `02` | `02:B43C` | `02:B194` | Handle removal. |
| `02:B19D` | `C3 B4` | `02` | `02:B4C3` | `02:B194` | Restore attributes and present. |
| `02:B22C` | `36 B2` | `02` | `02:B236` | `02:B1EE` | Rotor allocation. |
| `02:B22E` | `7D B2` | `02` | `02:B27D` | `02:B1EE` | Rise sequence. |
| `02:B230` | `DA B2` | `02` | `02:B2DA` | `02:B1EE` | Attack sequence. |
| `02:B232` | `88 B3` | `02` | `02:B388` | `02:B1EE` | Additional spin. |
| `02:B234` | `B2 B3` | `02` | `02:B3B2` | `02:B1EE` | Closing and drift. |
| `02:B1B3` | `22 DA 00` | encoded | `00:DA22` | `02:B1B2` | Common receiver setup. |
| `02:B23B` | `97 DA 00` | encoded | `00:DA97` | `02:B23A` | Small-object allocation. |
| `02:B200` | `CB B4` | `02` | `02:B4CB` | `02:B1FF` | Select a weapon descriptor. |
| `02:B4F6` | `9A D7 08` | encoded | `08:D79A` | `02:B4F5` | Scan weapon slots with the selected descriptor. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Resolve the first eligible overlap. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Response $80 selects the first special reaction. |
| `00:F91B` | `7C F9` | `00` | `00:F97C` | `00:D104` | Weapon $07 in the $F90D directory. |
| `00:F97D` | `1C 8D 01` | encoded | `01:8D1C` | `00:F97C` | Enter the ordinary Crystal Hunter handler. |
| `01:8D25` | `8E 8D` | `01` | `01:8D8E` | `01:8D1E` | Phase four reverses the ordinary shot. |
| `02:B282` | `88 B2` | `02` | `02:B288` | `02:B27F` | Rise preparation. |
| `02:B284` | `AD B2` | `02` | `02:B2AD` | `02:B27F` | Wait for draw. |
| `02:B286` | `B9 B2` | `02` | `02:B2B9` | `02:B27F` | Climb. |
| `02:B2DF` | `E5 B2` | `02` | `02:B2E5` | `02:B2DC` | Opening preparation. |
| `02:B2E1` | `F4 B2` | `02` | `02:B2F4` | `02:B2DC` | Opening marker and launch. |
| `02:B2E3` | `3E B3` | `02` | `02:B33E` | `02:B2DC` | Acceleration and recovery test. |
| `02:B3B7` | `BD B3` | `02` | `02:B3BD` | `02:B3B4` | Closing preparation. |
| `02:B3B9` | `D7 B3` | `02` | `02:B3D7` | `02:B3B4` | Closing marker and drift. |
| `02:B3BB` | `2A B4` | `02` | `02:B42A` | `02:B3B4` | Drift countdown. |
| `02:B564` | `68 B5` | `02` | `02:B568` | `02:B55F` | Hover setup. |
| `02:B566` | `7A B5` | `02` | `02:B57A` | `02:B55F` | Hover integration. |
| `02:B31B` | `C1 81 04` | encoded | `04:81C1` | `02:B31A` | Ballistic solver with four pixel words and the launch magnitude. |
| `02:B32F` | `A8 B5` | `02` | `02:B5A8` | `02:B32E` | Correct an outward aim beyond the anchor boundaries. |
| `02:B341` | `A0 D9 00` | encoded | `00:D9A0` | `02:B340` | Apply upward acceleration before integrating position. |
| `02:B449` | `97 DA 00` | encoded | `00:DA97` | `02:B448` | Departs from the rotor retry rule by consuming a piece even on a failed attempt. |
| `02:B527` | `52 D7 08` | encoded | `08:D752` | `02:B526` | Player-contact service for the currently selected shape. |
| `02:B553` | `5E CD 08` | encoded | `08:CD5E` | `02:B552` | Terrain service for the selected descriptor. |
| `02:B4BC` | `4B DB 00` | encoded | `00:DB4B` | `02:B4BB` | Normal placement retirement with row rearming. |
| `02:B4C0` | `5C DB 00` | encoded | `00:DB5C` | `02:B4BF` | Bypass retirement without rearming the placement. |
| `00:F663` | `03 F7` | `00` | `00:F703` | `00:D01C` | Object $08 in the small-object pool directory. |
| `00:F704` | `47 F6 07` | encoded | `07:F647` | `00:F703` | Long rotor entry. |
| `07:F64C` | `52 F6` | `07` | `07:F652` | `07:F649` | Rotor initialization. |
| `07:F64E` | `6A F6` | `07` | `07:F66A` | `07:F649` | Active rotor. |
| `07:F650` | `C5 F6` | `07` | `07:F6C5` | `07:F649` | Local removal. |
| `07:F679` | `7D F6` | `07` | `07:F67D` | `07:F66E` | Follow the owner's pixel coordinates. |
| `07:F67B` | `A0 F6` | `07` | `07:F6A0` | `07:F66E` | Process explicit release. |
| `07:F6B6` | `57 D9 00` | encoded | `00:D957` | `07:F6B5` | Apply both acceleration bytes before movement. |
| `07:F6BA` | `13 D8 00` | encoded | `00:D813` | `07:F6B9` | Check camera bounds after the rotor displacement. |
| `00:FBB4` | `BD FC` | `00` | `00:FCBD` | `00:D225` | ID $13 uses the same actor directory but a different stub. |
| `00:FCBE` | `D0 B5 02` | encoded | `02:B5D0` | `00:FCBD` | The separate actor that also updates $1F61. |
| `02:B5D5` | `DB B5` | `02` | `02:B5DB` | `02:B5D2` | ID $13 increments the global on entry. |
| `02:B5D9` | `AF B7` | `02` | `02:B7AF` | `02:B5D2` | ID $13 reaches a guarded decrement through its exit phase. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Identify the normal actor data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Set byte widths before the bank push.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. The assembly, resistance and debris tables below use this bank. Indexed control transfers use the program bank.
```

### 00:D1C1

Enter the ordinary actor pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; First of fifteen $40-byte records at $0D18 through $1098.
00:D1C6  16   8   TCD               ; Make the actor record the direct page.
00:D1C7  16   8   SEP #$30          ; Select byte registers before testing activity.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip inactive records.
00:D1CD   8   8   JSR $D211         ; Call the shared dispatcher with D selecting the body.
```

### 00:D21B

Select the ID-specific body entry.

```asm
; Source    M   X   Instruction       Interpretation
00:D21B  16   8   SEP #$20          ; Narrow A again after the previous-position saves. X remains byte-sized.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear visibility bit 7.
00:D221   8   8   LDA $0A           ; ID $0A selects byte offset $14 after doubling.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Use the program-bank word at $00:FBA2. The corresponding high-bank alias is $80:FBA2.
```

### 00:FC94

Enter the Scrambler body in bank $02.

```asm
; Source    M   X   Instruction       Interpretation
00:FC94   8   8   JSL $02B192       ; The stub calls the four-way body dispatcher.
00:FC98   8   8   RTS               ; Return after the body's RTL or a tail-called service.
```

### 00:DA22

Verify exactly which common defaults Scrambler inherits.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set the common phase.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Set the default receiver row to $03.
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Offset is twice ID minus two, $12 for Scrambler.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Read $06:A35F, the first byte of the two-byte pair for ID $0A.
00:DA32   8   8   STA $16           ; Store assembly selector $06.
00:DA34   8   8   LDA $A34E,X       ; The graphics index is $04.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18           ; Copy the current tile-index byte.
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Copy the attribute byte indexed by the same key.
00:DA44   8   8   STZ $30           ; Enable weapon reception by clearing +$30.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Reset the full X velocity.
00:DA4A  16   8   STZ $1C           ; Reset the full Y velocity.
00:DA4C  16   8   STZ $1E           ; Clear both acceleration bytes.
00:DA4E  16   8   SEP #$20          ; Restore byte A. X remained byte-sized.
00:DA50   8   8   RTL
```

### 02:B192

Dispatch the body using its phase byte.

```asm
; Source    M   X   Instruction       Interpretation
02:B192   8   8   LDX $01           ; Read one byte only. The following action field is independent.
02:B194   8   8   JMP ($B197,X)     ; Offsets $00, $02, $04 and $06 select initialization, active behavior, teardown and a presentation-only path.
```

### 02:B19F

Admit ordinary placements through the shared count.

```asm
; Source    M   X   Instruction       Interpretation
02:B19F   8   8   LDA $0B
02:B1A1   8   8   BNE $02:B1B2      ; Nonzero +$0B skips both the cap and the increment.
02:B1A3   8   8   LDA $1F61         ; Read the shared byte, not a census of the current type 3 pool.
02:B1A6   8   8   CMP #$03
02:B1A8   8   8   BCC $02:B1AE      ; Unsigned values zero through two proceed.
02:B1AA   8   8   JML $00DB4B       ; At three or above, rearm the linked row and release the slot immediately.
```

### 02:B1AE

Initialize the accepted body before its first rotor attempt.

```asm
; Source    M   X   Instruction       Interpretation
02:B1AE   8   8   INC A
02:B1AF   8   8   STA $1F61         ; Count the ordinary placement before the allocation phase. Repeated attempts do not repeat this increment.
02:B1B2   8   8   JSL $00DA22       ; Common setup sets receiver row three and returns in byte mode.
02:B1B6   8   8   STZ $01           ; Temporarily clear the main phase.
02:B1B8   8   8   LDA $11
02:B1BA   8   8   STA $33           ; Save the initialized attributes for later restoration.
02:B1BC   8   8   LDA #$04
02:B1BE   8   8   STA $12           ; Select presentation offset four.
02:B1C0   8   8   LDA #$01
02:B1C2   8   8   STA $27           ; Initialize HP to one.
02:B1C4   8   8   LDA #$01          ; This immediate one feeds the next store to +$26.
02:B1C6   8   8   STA $26           ; Set contact damage to one. The receiver byte at +$28 is still three.
02:B1C8   8   8   LDA #$00
02:B1CA   8   8   JSL $08C690       ; Initialize animation zero.
02:B1CE   8   8   REP #$20
02:B1D0  16   8   LDA $05
02:B1D2  16   8   STA $31           ; Save the original integer X as a tether anchor.
02:B1D4  16   8   STZ $3D           ; Clear both bytes of the rotor link.
02:B1D6  16   8   SEP #$20
02:B1D8   8   8   STZ $37           ; Clear the contact latch.
02:B1DA   8   8   STZ $39           ; Start with the compact damage box.
02:B1DC   8   8   LDA #$02
02:B1DE   8   8   STA $01           ; Use phase two on subsequent dispatches.
02:B1E0   8   8   STZ $02           ; Start action zero, allocation.
02:B1E2   8   8   STZ $03           ; Start substep zero.
02:B1E4   8   8   JML $00D859       ; Submit visibility before the first active call.
```

### 02:B1E8

Update behavior and visibility before checking the camera and weapons.

```asm
; Source    M   X   Instruction       Interpretation
02:B1E8   8   8   LDA $33
02:B1EA   8   8   TSB $11           ; OR the saved attribute bits back into the body.
02:B1EC   8   8   LDX $02
02:B1EE   8   8   JSR ($B22C,X)     ; Five word entries cover action offsets zero through eight.
02:B1F1   8   8   JSL $08C673       ; Advance animation after the chosen action checks its markers.
02:B1F5   8   8   JSL $00D859       ; Refresh the draw flags before receiver checks.
02:B1F9   8   8   JSL $00D813       ; Check the wider camera-retention rectangle.
02:B1FD   8   8   BCS $02:B223      ; Outside the rectangle, select teardown action two without trying debris.
02:B1FF   8   8   JSR $B4CB         ; Scan the weapon pool using the current shape.
02:B202   8   8   BEQ $02:B212      ; A zero result, including the reflected Crystal Hunter path, skips the damage reaction.
02:B204   8   8   BPL $02:B20E      ; Positive results clear attribute bits. A negative result schedules destruction.
02:B206   8   8   LDA #$06
02:B208   8   8   STA $38           ; Seed the pre-decrement debris loop at six.
02:B20A   8   8   LDA #$00
02:B20C   8   8   BRA $02:B225      ; Schedule teardown action zero.
```

### 02:B20E

Latch a nonzero player contact after the behavior step.

```asm
; Source    M   X   Instruction       Interpretation
02:B20E   8   8   LDA #$0E
02:B210   8   8   TRB $11           ; Clear attribute bits 1 through 3 on a positive weapon result.
02:B212   8   8   JSR $B4FC         ; Run the body or extended contact tests.
02:B215   8   8   BEQ $02:B21B      ; Return without changing the latch on a zero result.
02:B217   8   8   LDA #$01
02:B219   8   8   STA $37           ; A nonzero result sets +$37. The earlier movement decision on this update has already run.
02:B21B   8   8   RTL
```

### 02:B223

Distinguish camera removal from fatal damage.

```asm
; Source    M   X   Instruction       Interpretation
02:B223   8   8   LDA #$02          ; Camera removal starts with action two. Fatal damage jumps to the following store with zero.
02:B225   8   8   STA $02           ; Install the teardown action.
02:B227   8   8   LDA #$04
02:B229   8   8   STA $01           ; Use main phase four on the next body dispatch.
02:B22B   8   8   RTL
```

### 02:B236

Wait for a free small-object slot.

```asm
; Source    M   X   Instruction       Interpretation
02:B236   8   8   SEP #$20
02:B238   8   8   REP #$10          ; Widen indexes for the low-WRAM address.
02:B23A   8  16   JSL $00DA97       ; Search the separate forty-record pool.
02:B23E   8  16   BEQ $02:B243      ; Success selects the link setup with X still wide.
02:B240   8  16   SEP #$10          ; Failure restores byte indexes without advancing action zero.
02:B242   8   8   RTS               ; The caller still performs animation, visibility and collision checks.
```

### 02:B243

Link the rotor and copy the integer body origin.

```asm
; Source    M   X   Instruction       Interpretation
02:B243   8  16   REP #$30
02:B245  16  16   STX $3D           ; Save the rotor's 16-bit slot address on the parent.
02:B247  16  16   TDC
02:B248  16  16   STA $001A,X       ; Store the parent's direct page at rotor +$1A.
02:B24B  16  16   LDA $05
02:B24D  16  16   STA $0005,X       ; Copy the X pixel word, leaving rotor +$04 untouched.
02:B250  16  16   LDA $08
02:B252  16  16   STA $0008,X       ; Copy Y without changing rotor +$07.
02:B255  16  16   SEP #$20
02:B257   8  16   LDA #$08
02:B259   8  16   STA $000A,X       ; Select small-object ID $08.
02:B25C   8  16   LDA #$01
02:B25E   8  16   STA $0000,X       ; Mark the child active.
02:B261   8  16   STZ $0001,X       ; Select rotor initialization.
02:B264   8  16   STZ $0002,X       ; Clear the follow or release action.
02:B267   8  16   STZ $0003,X       ; Clear its substep.
02:B26A   8  16   LDA $11
02:B26C   8  16   STA $0011,X       ; Inherit body attributes.
02:B26F   8  16   LDA $18
02:B271   8  16   STA $0018,X       ; Inherit the tile index.
02:B274   8  16   SEP #$10          ; Restore byte indexes before changing the parent action.
02:B276   8   8   LDA #$02
02:B278   8   8   STA $02           ; Choose the rise action for the next body dispatch.
02:B27A   8   8   STZ $03           ; Clear the rise substep.
02:B27C   8   8   RTS
```

### 02:B27D

Dispatch rise, draw wait and ascent.

```asm
; Source    M   X   Instruction       Interpretation
02:B27D   8   8   LDX $03
02:B27F   8   8   JMP ($B282,X)     ; Substeps zero, two and four index three words in bank $02.
```

### 02:B288

Capture the rise target once.

```asm
; Source    M   X   Instruction       Interpretation
02:B288   8   8   REP #$20
02:B28A  16   8   LDA $09E0         ; Read player Y in integer pixels.
02:B28D  16   8   SEC
02:B28E  16   8   SBC #$0040
02:B291  16   8   STA $35           ; Retain player Y minus 64 modulo 65536. No clamp prevents underflow.
02:B293  16   8   LDA #$0100
02:B296  16   8   STA $1C           ; Initialize upward velocity to one pixel per update.
02:B298  16   8   STZ $1A           ; Set X velocity to zero.
02:B29A  16   8   SEP #$20
02:B29C   8   8   STZ $39           ; Select the compact receiver.
02:B29E   8   8   STZ $1F           ; Clear horizontal acceleration.
02:B2A0   8   8   STZ $1E           ; Clear vertical acceleration.
02:B2A2   8   8   LDA #$00
02:B2A4   8   8   JSL $08C690       ; Select animation zero.
02:B2A8   8   8   LDA #$02
02:B2AA   8   8   STA $03           ; Wait for a previous visibility result.
02:B2AC   8   8   RTS
```

### 02:B2AD

Hold until the previous draw check permits rising.

```asm
; Source    M   X   Instruction       Interpretation
02:B2AD   8   8   LDA $0E
02:B2AF   8   8   BNE $02:B2B2      ; A nonzero flag advances the substep before this update's new draw check.
02:B2B1   8   8   RTS
```

### 02:B2B2

Arm ascent without displacing the body.

```asm
; Source    M   X   Instruction       Interpretation
02:B2B2   8   8   STZ $3C           ; Reset the hover state.
02:B2B4   8   8   LDA #$04
02:B2B6   8   8   STA $03           ; Select substep four for the next call.
02:B2B8   8   8   RTS
```

### 02:B2B9

Check the saved Y first, then handle a ceiling.

```asm
; Source    M   X   Instruction       Interpretation
02:B2B9   8   8   REP #$20
02:B2BB  16   8   LDA $08
02:B2BD  16   8   CMP $35
02:B2BF  16   8   BCC $02:B2D1      ; Unsigned Y strictly below the target enters attack. Equality still moves.
02:B2C1  16   8   JSL $00DA02       ; Subtract the signed vertical velocity from the position.
02:B2C5  16   8   SEP #$20
02:B2C7   8   8   JSR $B52D         ; Run the compact terrain probe.
02:B2CA   8   8   LDA $2B
02:B2CC   8   8   BIT #$08
02:B2CE   8   8   BNE $02:B2D1      ; Bit 3 reports a ceiling and also ends ascent.
02:B2D0   8   8   RTS
```

### 02:B2D1

Finish the rise.

```asm
; Source    M   X   Instruction       Interpretation
02:B2D1  16   8   SEP #$20          ; The early target branch has word A. A ceiling arrives with byte A. Both converge here.
02:B2D3   8   8   LDA #$04
02:B2D5   8   8   STA $02           ; Select attack action four.
02:B2D7   8   8   STZ $03           ; Reset the local substep.
02:B2D9   8   8   RTS
```

### 02:B2DA

Dispatch the attack substeps.

```asm
; Source    M   X   Instruction       Interpretation
02:B2DA   8   8   LDX $03
02:B2DC   8   8   JMP ($B2DF,X)     ; Three little-endian program-bank words select opening setup, launch wait and accelerating movement.
```

### 02:B2E5

Begin the opening with a fresh contact latch.

```asm
; Source    M   X   Instruction       Interpretation
02:B2E5   8   8   STZ $37           ; Clear contacts accumulated before this cycle.
02:B2E7   8   8   LDA #$01
02:B2E9   8   8   JSL $08C690       ; Select animation one.
02:B2ED   8   8   STZ $3C           ; Reset the hover controller.
02:B2EF   8   8   LDA #$02
02:B2F1   8   8   STA $03           ; Advance to substep two.
02:B2F3   8   8   RTS
```

### 02:B2F4

Look for the opening marker before the normal animation advance.

```asm
; Source    M   X   Instruction       Interpretation
02:B2F4   8   8   JSR $B558         ; Execute hover first.
02:B2F7   8   8   LDA $0F
02:B2F9   8   8   BMI $02:B2FC      ; Bit 7 of +$0F launches the dive without waiting for a fresh timer expiration.
02:B2FB   8   8   RTS
```

### 02:B2FC

Sample both positions, launch and expand the receiver.

```asm
; Source    M   X   Instruction       Interpretation
02:B2FC   8   8   REP #$20
02:B2FE  16   8   LDA $09DD
02:B301  16   8   STA $0000         ; Target integer X in global scratch.
02:B304  16   8   LDA $09E0
02:B307  16   8   STA $0002         ; Target integer Y.
02:B30A  16   8   LDA $05
02:B30C  16   8   STA $0004         ; Actor X sampled after hover.
02:B30F  16   8   LDA $08
02:B311  16   8   STA $0006         ; Actor Y sampled after hover.
02:B314  16   8   LDA #$0680
02:B317  16   8   STA $0008         ; Launch magnitude $0680 in 8.8 units.
02:B31A  16   8   JSL $0481C1       ; Use the ballistic solver. Its saved status restores the caller's word A.
02:B31E  16   8   LDA $0000
02:B321  16   8   STA $1A           ; Install the horizontal velocity.
02:B323  16   8   LDA $0002
02:B326  16   8   EOR #$FFFF
02:B329  16   8   INC A
02:B32A  16   8   STA $1C           ; Store the negated downward component in the native positive-up convention.
02:B32C  16   8   SEP #$20
02:B32E   8   8   JSR $B5A8         ; Apply the asymmetric horizontal tether.
02:B331   8   8   INC $39           ; Enable the extended receiver before the active loop checks weapons.
02:B333   8   8   LDA #$40
02:B335   8   8   STA $1E           ; Set vertical acceleration to 64 subpixels per update squared.
02:B337   8   8   STZ $1F           ; Clear the adjacent acceleration byte.
02:B339   8   8   LDA #$04
02:B33B   8   8   STA $03           ; Enter movement for the next update. This substep does not integrate the new launch speed.
02:B33D   8   8   RTS
```

### 02:B33E

Accelerate before moving and test for recovery.

```asm
; Source    M   X   Instruction       Interpretation
02:B33E   8   8   SEP #$20
02:B340   8   8   JSL $00D9A0       ; The helper adds unsigned +$1E to upward velocity before integrating both axes.
02:B344   8   8   JSR $B52D         ; Run terrain correction with the extended terrain descriptor.
02:B347   8   8   LDA $2B
02:B349   8   8   BIT #$03
02:B34B   8   8   BEQ $02:B351      ; Skip horizontal cancellation when neither side bit is set.
02:B34D   8   8   STZ $1A
02:B34F   8   8   STZ $1B           ; Finish clearing both X velocity bytes on a side hit.
02:B351   8   8   SEP #$20
02:B353   8   8   LDA $2B
02:B355   8   8   BIT #$08
02:B357   8   8   BNE $02:B377      ; Ceiling bit 3 immediately selects recovery.
02:B359   8   8   BIT #$04
02:B35B   8   8   BEQ $02:B361      ; Floor bit 2 causes a vertical stop before the height test.
02:B35D   8   8   STZ $1C
02:B35F   8   8   STZ $1D           ; Complete the Y velocity clear.
02:B361   8   8   REP #$20
02:B363  16   8   LDA $1C
02:B365  16   8   BMI $02:B374      ; A negative upward velocity is still descending. Skip the ordinary exit criterion.
02:B367  16   8   LDA $09E0
02:B36A  16   8   CLC               ; CLC deliberately introduces one extra unit of borrow into SBC.
02:B36B  16   8   SBC $08
02:B36D  16   8   BMI $02:B374      ; Reject negative player Y minus body Y minus one.
02:B36F  16   8   CMP #$0040
02:B372  16   8   BCS $02:B377      ; For ordinary stage coordinates a gap of 65 qualifies, while 64 does not.
02:B374  16   8   SEP #$20
02:B376   8   8   RTS
```

### 02:B377

Select the recovery path before the next contact test.

```asm
; Source    M   X   Instruction       Interpretation
02:B377   8   8   SEP #$20          ; The ceiling path arrives with byte A, the height path with word A.
02:B379   8   8   LDA #$06
02:B37B   8   8   STA $02           ; Tentatively select extra spin.
02:B37D   8   8   LDA $37
02:B37F   8   8   BNE $02:B385      ; A previous nonzero contact latch keeps action six.
02:B381   8   8   LDA #$08
02:B383   8   8   STA $02           ; Otherwise go directly to action eight.
02:B385   8   8   STZ $03           ; Prepare substep zero in either case.
02:B387   8   8   RTS
```

### 02:B388

Start the optional spin.

```asm
; Source    M   X   Instruction       Interpretation
02:B388   8   8   LDX $03
02:B38A   8   8   BNE $02:B39B      ; Nonzero substep selects the marker wait.
02:B38C   8   8   LDA #$02
02:B38E   8   8   STA $38           ; Count two completed animation markers.
02:B390   8   8   INC $03           ; Use substep one here. This is a nonzero test, not a word-table dispatch.
02:B392   8   8   STZ $3C           ; Reset hover.
02:B394   8   8   LDA #$03
02:B396   8   8   JSL $08C690       ; Select the spin animation.
02:B39A   8   8   RTS
```

### 02:B39B

Advance hover and terrain before observing the spin marker.

```asm
; Source    M   X   Instruction       Interpretation
02:B39B   8   8   JSR $B558         ; Hover now.
02:B39E   8   8   JSR $B52D         ; Resolve terrain before checking the marker.
02:B3A1   8   8   LDA $0F
02:B3A3   8   8   BMI $02:B3A6      ; Wait unless bit 7 is set.
02:B3A5   8   8   RTS
```

### 02:B3A6

Consume one completed spin marker.

```asm
; Source    M   X   Instruction       Interpretation
02:B3A6   8   8   DEC $38
02:B3A8   8   8   BEQ $02:B3AB      ; Only the second decrement reaches zero.
02:B3AA   8   8   RTS
```

### 02:B3AB

Leave spin and begin closing.

```asm
; Source    M   X   Instruction       Interpretation
02:B3AB   8   8   LDA #$08
02:B3AD   8   8   STA $02           ; Select action eight.
02:B3AF   8   8   STZ $03           ; Clear the substep for closing.
02:B3B1   8   8   RTS
```

### 02:B3B2

Dispatch closing, drift selection and the wait.

```asm
; Source    M   X   Instruction       Interpretation
02:B3B2   8   8   LDX $03
02:B3B4   8   8   JMP ($B3B7,X)     ; Use offsets zero, two and four in the bank-$02 table.
```

### 02:B3BD

Begin closing without immediately shrinking the damage zone.

```asm
; Source    M   X   Instruction       Interpretation
02:B3BD   8   8   REP #$20
02:B3BF  16   8   LDA #$C175
02:B3C2  16   8   STA $20           ; Set the current descriptor to $C175. The +$39 flag is still nonzero and the later weapon check replaces this pointer.
02:B3C4  16   8   SEP #$20
02:B3C6   8   8   STZ $1F           ; Reset horizontal acceleration.
02:B3C8   8   8   STZ $1E           ; Reset vertical acceleration.
02:B3CA   8   8   LDA #$02
02:B3CC   8   8   JSL $08C690       ; Select animation two.
02:B3D0   8   8   STZ $3C           ; Prepare a new hover center.
02:B3D2   8   8   LDA #$02
02:B3D4   8   8   STA $03           ; Select the closing wait.
02:B3D6   8   8   RTS
```

### 02:B3D7

Keep using the extended flag until the closing marker.

```asm
; Source    M   X   Instruction       Interpretation
02:B3D7   8   8   JSR $B558         ; Hover before the marker check.
02:B3DA   8   8   JSR $B52D         ; Apply terrain correction.
02:B3DD   8   8   LDA $0F
02:B3DF   8   8   BMI $02:B3E2      ; Only the sign bit of the animation flag enters drift selection.
02:B3E1   8   8   RTS
```

### 02:B3E2

Collapse the extended shape and choose positive drift from the random state.

```asm
; Source    M   X   Instruction       Interpretation
02:B3E2   8   8   STZ $39           ; Restore compact weapon and contact checks this update.
02:B3E4   8   8   REP #$20
02:B3E6  16   8   JSL $08CB42       ; Advance the shared random state once.
02:B3EA  16   8   AND #$0010
02:B3ED  16   8   BEQ $02:B3FD      ; A clear bit 4 chooses the negative-drift candidate.
02:B3EF  16   8   LDA $05
02:B3F1  16   8   SEC
02:B3F2  16   8   SBC $31
02:B3F4  16   8   BMI $02:B409      ; Left of the anchor, positive drift is always allowed.
02:B3F6  16   8   CMP #$0180
02:B3F9  16   8   BCC $02:B409      ; Right of the anchor, positive drift is allowed below 384 pixels.
02:B3FB  16   8   BRA $02:B40E      ; At 384 or more, force drift back toward the left.
```

### 02:B3FD

Apply the lower bound to the negative candidate.

```asm
; Source    M   X   Instruction       Interpretation
02:B3FD  16   8   LDA $05
02:B3FF  16   8   SEC
02:B400  16   8   SBC $31
02:B402  16   8   BPL $02:B40E      ; At or right of the anchor keep negative drift.
02:B404  16   8   CMP #$FE80
02:B407  16   8   BCS $02:B40E      ; At exactly minus 384 pixels the comparison still allows negative drift. Further left forces positive drift.
```

### 02:B409

Use positive quarter-pixel drift.

```asm
; Source    M   X   Instruction       Interpretation
02:B409  16   8   LDA #$0040        ; Load +64 subpixels per update.
02:B40C  16   8   BRA $02:B411
```

### 02:B40E

Commit drift and set the linked wait.

```asm
; Source    M   X   Instruction       Interpretation
02:B40E  16   8   LDA #$FFC0        ; Negative drift is minus 64 subpixels. The opposite path joins at the store.
02:B411  16   8   STA $1A           ; Commit the selected X velocity.
02:B413  16   8   SEP #$20
02:B415   8   8   LDA #$00
02:B417   8   8   JSL $08C690       ; Resume animation zero.
02:B41B   8   8   LDA $09D6         ; Read the current random-state byte after the animation call without a second draw.
02:B41E   8   8   AND #$7F
02:B420   8   8   CLC
02:B421   8   8   ADC #$10
02:B423   8   8   STA $34           ; The low seven bits plus sixteen give 16 through 143 updates.
02:B425   8   8   LDA #$04
02:B427   8   8   STA $03           ; Select the countdown substep.
02:B429   8   8   RTS
```

### 02:B42A

Continue drifting and decrement once per update.

```asm
; Source    M   X   Instruction       Interpretation
02:B42A   8   8   JSR $B558         ; Run hover with the current drift velocity.
02:B42D   8   8   JSR $B52D         ; Apply terrain correction.
02:B430   8   8   DEC $34
02:B432   8   8   BEQ $02:B435      ; Restart attack at zero.
02:B434   8   8   RTS
```

### 02:B435

Return to the attack cycle.

```asm
; Source    M   X   Instruction       Interpretation
02:B435   8   8   LDA #$04
02:B437   8   8   STA $02           ; Reopen through action four.
02:B439   8   8   STZ $03           ; Reset the opening substep.
02:B43B   8   8   RTS
```

### 02:B43C

Attempt five debris allocations on the destruction path.

```asm
; Source    M   X   Instruction       Interpretation
02:B43C   8   8   LDX $02
02:B43E   8   8   BNE $02:B49C      ; Any nonzero action skips the debris loop and goes to release.
02:B440   8   8   SEP #$20
02:B442   8   8   REP #$10
02:B444   8  16   DEC $38           ; Pre-decrement the byte seeded with six. Retries and successes both advance to the next piece.
02:B446   8  16   BEQ $02:B488      ; Stop at zero after considering pieces five through one.
02:B448   8  16   JSL $00DA97       ; Try a small-object slot before each piece.
02:B44C   8  16   BNE $02:B444      ; A miss still returns to the decrement. Scrambler.OnExplode breaks on its first failed request.
02:B44E   8  16   SEP #$20
02:B450   8  16   INC $0000,X       ; Activate the free record.
02:B453   8  16   LDA #$2B
02:B455   8  16   STA $000A,X       ; Choose object $2B.
02:B458   8  16   LDA $38
02:B45A   8  16   LSR A
02:B45B   8  16   ORA #$80
02:B45D   8  16   STA $000B,X       ; The child selector is $80 OR (piece >> 1).
02:B460   8  16   REP #$20
02:B462  16  16   LDA #$0000
02:B465  16  16   STZ $000C,X       ; Clear the child's link word.
02:B468  16  16   LDA $05
02:B46A  16  16   STA $0005,X       ; Copy integer X.
02:B46D  16  16   LDA $08
02:B46F  16  16   STA $0008,X       ; Copy integer Y.
02:B472  16  16   LDA $38
02:B474  16  16   AND #$00FF        ; Use just the low byte of the piece counter.
02:B477  16  16   TXY               ; Preserve the allocated address in Y.
02:B478  16  16   TAX
02:B479  16  16   SEP #$20
02:B47B   8  16   LDA $C193,X       ; DBR $06 selects the five bytes at $C194 through $C198. Piece three contributes bit 7, pieces one and five bit 6.
02:B47E   8  16   ORA $11
02:B480   8  16   AND #$F1          ; Combine with body attributes before clearing bits 1 through 3.
02:B482   8  16   TYX
02:B483   8  16   STA $0011,X       ; Store the resulting child attributes.
02:B486   8  16   BRA $02:B444      ; Continue with the next piece.
```

### 02:B488

Run the post-debris actions before releasing the rotor.

```asm
; Source    M   X   Instruction       Interpretation
02:B488   8  16   SEP #$30          ; Return both widths to bytes.
02:B48A   8   8   INC $02           ; Increment action zero to one, deferring release until another body dispatch.
02:B48C   8   8   LDA #$02
02:B48E   8   8   JSL $08DFF5       ; Request the group-two drop service.
02:B492   8   8   JSL $08E0F0       ; Run the common destruction effect.
02:B496   8   8   LDA #$23
02:B498   8   8   JML $00851E       ; Tail-call the common request service.
```

### 02:B49C

Signal the rotor and decrement the shared count before testing the placement byte.

```asm
; Source    M   X   Instruction       Interpretation
02:B49C   8   8   SEP #$20
02:B49E   8   8   REP #$10
02:B4A0   8  16   LDX $3D           ; Read the saved small-object address.
02:B4A2   8  16   BEQ $02:B4AC      ; Skip signaling when no rotor was allocated.
02:B4A4   8  16   LDA #$02
02:B4A6   8  16   STA $0002,X       ; Set the linked record's action to two without checking its ID again.
02:B4A9   8  16   STZ $0003,X       ; Clear its release substep.
02:B4AC   8  16   SEP #$10          ; Return indexes to byte mode.
02:B4AE   8   8   LDA $1F61
02:B4B1   8   8   BEQ $02:B4B7      ; Leave an already-zero global count alone.
02:B4B3   8   8   DEC A
02:B4B4   8   8   STA $1F61         ; Subtract one even for a nonzero placement that skipped the increment at admission.
02:B4B7   8   8   LDA $0B
02:B4B9   8   8   BNE $02:B4BF      ; Nonzero parameter chooses local retirement only.
02:B4BB   8   8   JML $00DB4B       ; An ordinary marker releases its event row as well.
```

### 02:B4BF

Retire a bypassed body without rearming a source row.

```asm
; Source    M   X   Instruction       Interpretation
02:B4BF   8   8   JML $00DB5C       ; Tail-call the local header clear.
```

### 02:B4C3

Handle the separate presentation-only body phase.

```asm
; Source    M   X   Instruction       Interpretation
02:B4C3   8   8   LDA $33
02:B4C5   8   8   STA $11           ; Restore the saved attribute byte directly.
02:B4C7   8   8   JML $00D859       ; Tail-call the visibility service without advancing the attack.
```

### 02:B4CB

Use the compact weapon receiver when the extended flag is clear.

```asm
; Source    M   X   Instruction       Interpretation
02:B4CB   8   8   REP #$20
02:B4CD  16   8   LDA $39
02:B4CF  16   8   AND #$00FF        ; Isolate +$39 despite the word load.
02:B4D2  16   8   BNE $02:B4DC      ; Nonzero selects the two-part receiver.
02:B4D4  16   8   LDA #$C175
02:B4D7  16   8   JSR $B4EF         ; Submit the compact descriptor at $06:C175.
02:B4DA  16   8   BRA $02:B4EC      ; Return using the response flags.
```

### 02:B4DC

Try the crossbar before the stem.

```asm
; Source    M   X   Instruction       Interpretation
02:B4DC  16   8   LDA #$C17F
02:B4DF  16   8   JSR $B4EF         ; Scan with $06:C17F.
02:B4E2  16   8   BNE $02:B4EC      ; Any nonzero return suppresses the second scan. A reflection returns zero.
02:B4E4  16   8   REP #$20
02:B4E6  16   8   LDA #$C189
02:B4E9  16   8   JSR $B4EF         ; Scan with $06:C189 if needed.
02:B4EC  16   8   SEP #$20          ; Narrow A without changing N or Z.
02:B4EE   8   8   RTS
```

### 02:B4EF

Install the current descriptor and preserve receiver flags.

```asm
; Source    M   X   Instruction       Interpretation
02:B4EF  16   8   REP #$20
02:B4F1  16   8   STA $20           ; The descriptor word goes to +$20. This does not change the row at +$28.
02:B4F3  16   8   SEP #$20
02:B4F5   8   8   JSL $08D79A       ; Scan the weapon pool with A in byte mode.
02:B4F9   8   8   REP #$20          ; Return word A to the descriptor caller without disturbing the response flags.
02:B4FB  16   8   RTS
```

### 02:B4FC

Select the compact player-contact descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:B4FC   8   8   REP #$20
02:B4FE  16   8   LDA $39
02:B500  16   8   AND #$00FF        ; Mask the flag to one byte.
02:B503  16   8   BNE $02:B50D      ; Nonzero selects the extended checks.
02:B505  16   8   LDA #$C175
02:B508  16   8   JSR $B520         ; Submit $C175 to the contact wrapper.
02:B50B  16   8   BRA $02:B51D      ; Join the shared narrowing return.
```

### 02:B50D

Check the extended player-contact shape in order.

```asm
; Source    M   X   Instruction       Interpretation
02:B50D  16   8   LDA #$C17F
02:B510  16   8   JSR $B520         ; Submit the crossbar first.
02:B513  16   8   BNE $02:B51D      ; Nonzero suppresses a second call.
02:B515  16   8   REP #$20
02:B517  16   8   LDA #$C189
02:B51A  16   8   JSR $B520         ; Try the stem after a zero crossbar result.
02:B51D  16   8   SEP #$20          ; Restore byte A without changing Z.
02:B51F   8   8   RTS
```

### 02:B520

Use the player-contact service independently of the weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
02:B520  16   8   REP #$20
02:B522  16   8   STA $20           ; Store the selected record address.
02:B524  16   8   SEP #$20
02:B526   8   8   JSL $08D752       ; Call with byte A.
02:B52A   8   8   REP #$20          ; Restore word A for the shape selection caller.
02:B52C  16   8   RTS
```

### 02:B52D

Choose a single terrain descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:B52D   8   8   REP #$20
02:B52F  16   8   LDA $39
02:B531  16   8   AND #$00FF
02:B534  16   8   BNE $02:B53E      ; An extended shape skips the crossbar entirely for terrain.
02:B536  16   8   LDA #$C175
02:B539  16   8   JSR $B547         ; Use the compact descriptor.
02:B53C  16   8   BRA $02:B544      ; Skip the extended path.
```

### 02:B53E

Select the stem for extended terrain checks.

```asm
; Source    M   X   Instruction       Interpretation
02:B53E  16   8   LDA #$C189
02:B541  16   8   JSR $B547         ; Pass $C189 to terrain correction.
02:B544  16   8   SEP #$20          ; Narrow A before returning to motion.
02:B546   8   8   RTS
```

### 02:B547

Prepare the terrain helper.

```asm
; Source    M   X   Instruction       Interpretation
02:B547  16   8   PHP
02:B548  16   8   REP #$20
02:B54A  16   8   STA $20           ; Write the selected descriptor address.
02:B54C  16   8   SEP #$20
02:B54E   8   8   LDA #$01
02:B550   8   8   STA $2F           ; Set the probe byte to one.
02:B552   8   8   JSL $08CD5E       ; Call common terrain handling.
02:B556   8   8   PLP               ; Restore the word accumulator requested by the caller.
```

### 02:B557

Finish the terrain wrapper.

```asm
; Source    M   X   Instruction       Interpretation
02:B557  16   8   RTS               ; Return with the saved widths.
```

### 02:B558

Dispatch the two hover modes.

```asm
; Source    M   X   Instruction       Interpretation
02:B558   8   8   PHP               ; Save the calling motion routine's byte widths.
02:B559   8   8   REP #$20
02:B55B  16   8   SEP #$10
02:B55D  16   8   LDX $3C           ; Read a byte index with word A already selected.
02:B55F  16   8   JSR ($B564,X)     ; Use offsets zero and two for initialization and movement.
```

### 02:B562

Restore the hover caller's flags.

```asm
; Source    M   X   Instruction       Interpretation
02:B562   8   8   PLP               ; Initialization returns byte A, movement word A. PLP restores the saved caller widths on either route.
```

### 02:B563

Finish hover.

```asm
; Source    M   X   Instruction       Interpretation
02:B563   8   8   RTS               ; Return with byte registers.
```

### 02:B568

Establish the hover center without moving this update.

```asm
; Source    M   X   Instruction       Interpretation
02:B568  16   8   LDA $08
02:B56A  16   8   STA $3A           ; Save the integer Y.
02:B56C  16   8   LDA #$0180
02:B56F  16   8   STA $1C           ; Start at +384 upward subpixels per update.
02:B571  16   8   STZ $1A           ; Clear horizontal velocity only on entry.
02:B573  16   8   SEP #$20
02:B575   8   8   LDA #$02
02:B577   8   8   STA $3C           ; Enable movement on subsequent calls.
02:B579   8   8   RTS
```

### 02:B57A

Adjust the hover center from prior terrain flags.

```asm
; Source    M   X   Instruction       Interpretation
02:B57A  16   8   LDA $2B
02:B57C  16   8   BIT #$0008
02:B57F  16   8   BEQ $02:B585      ; No ceiling bit selects the floor check.
02:B581  16   8   INC $3A           ; A ceiling moves the center one pixel down.
02:B583  16   8   BRA $02:B58C      ; Skip the floor test if both flags were set.
```

### 02:B585

Bias upward speed according to the resulting center.

```asm
; Source    M   X   Instruction       Interpretation
02:B585  16   8   BIT #$0004
02:B588  16   8   BEQ $02:B58C      ; Without floor contact retain the center.
02:B58A  16   8   DEC $3A           ; A floor moves the center up one pixel.
02:B58C  16   8   LDA $3A
02:B58E  16   8   SEC
02:B58F  16   8   SBC $08
02:B591  16   8   BMI $02:B59B      ; Below the center choose upward acceleration.
02:B593  16   8   LDA $1C
02:B595  16   8   SEC
02:B596  16   8   SBC #$0020        ; At or above it subtract 32 subpixels from upward velocity.
02:B599  16   8   BRA $02:B5A1      ; Commit the result.
```

### 02:B59B

Integrate the adjusted hover speed.

```asm
; Source    M   X   Instruction       Interpretation
02:B59B  16   8   LDA $1C
02:B59D  16   8   CLC
02:B59E  16   8   ADC #$0020        ; Add 32 subpixels to upward speed when below the center.
02:B5A1  16   8   STA $1C           ; Commit either branch's velocity.
02:B5A3  16   8   JSL $00D9AF       ; Advance both axes using the new value.
02:B5A7  16   8   RTS
```

### 02:B5A8

Check the launch tether to the left.

```asm
; Source    M   X   Instruction       Interpretation
02:B5A8   8   8   REP #$20
02:B5AA  16   8   LDA $05
02:B5AC  16   8   SEC
02:B5AD  16   8   SBC $31
02:B5AF  16   8   BPL $02:B5BC      ; Nonnegative displacement takes the right-hand comparison.
02:B5B1  16   8   CMP #$FE80
02:B5B4  16   8   BCS $02:B5CD      ; Offsets down to and including minus 384 need no correction.
02:B5B6  16   8   LDA $1A
02:B5B8  16   8   BMI $02:B5C5      ; Further left, reverse only a negative launch speed.
02:B5BA  16   8   BRA $02:B5CD      ; An inward speed is already allowed.
```

### 02:B5BC

Check the launch tether to the right.

```asm
; Source    M   X   Instruction       Interpretation
02:B5BC  16   8   CMP #$0180
02:B5BF  16   8   BCC $02:B5CD      ; The right boundary is strict. Offset 384 is already constrained.
02:B5C1  16   8   LDA $1A
02:B5C3  16   8   BMI $02:B5CD      ; Preserve negative velocity when it points inward.
02:B5C5  16   8   LDA $1A
02:B5C7  16   8   EOR #$FFFF
02:B5CA  16   8   INC A
02:B5CB  16   8   STA $1A           ; Negate the full signed X velocity using complement plus one.
02:B5CD  16   8   SEP #$20          ; Return byte A.
02:B5CF   8   8   RTS
```

### 08:D79A

Identify an eligible weapon before indexing the resistance table.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Widen indexes and clear overflow for the response.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Keep only the low seven HP bits.
08:D7A2   8  16   BEQ $08:D7D0      ; Zero HP skips the scan.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; A disabled receiver also skips it.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; An absent draw flag rejects reception.
08:D7AC   8  16   LDX #$10D8        ; First weapon at $10D8.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip inactive weapons.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip weapons with nonzero +$30, including one just reflected by the first shape.
08:D7BB   8  16   JSL $08D865       ; Check the actor and weapon descriptors for contact.
08:D7BF   8  16   BCC $08:D7C4      ; Carry clear means continue the search.
08:D7C1   8  16   JMP $DA9B         ; Jump to the response lookup with X still the weapon slot.
```

### 08:D7C4

Finish the nine-slot weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Move ahead by $40 bytes.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Continue while the next base is below $1318.
08:D7D0  16  16   SEP #$30          ; Return byte registers on a miss.
08:D7D2   8   8   LDA #$00          ; A miss returns zero.
08:D7D4   8   8   RTL
```

### 08:DA9B

Resolve Scrambler row three against the ordinary Crystal Hunter column.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Preserve the full weapon slot address.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; Keep one weapon ID byte as the column.
08:DAA6  16  16   STA $0000         ; Stage the column in scratch.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only weapon $07 receives the next pointer write.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X       ; Record the body address on the weapon before checking resistance. This alone does not imply capture.
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF        ; Use the body row byte at +$28.
08:DAB7  16  16   ASL A             ; Double it to obtain the relative word index.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; With DBR $06, row three reads $0124 at $06:F3AA.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add column $07 to get $012B.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005         ; Start with a clear special-response indicator.
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Keep the weapon ID separately.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Start the ordinary response at one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read $06:F4CF, which contains $80. Row one would read $01 at $06:F411.
08:DAD7   8  16   BPL $08:DAE7      ; Only a value below $80 uses the direct damage path.
08:DAD9   8  16   STX $0000         ; Reuse scratch for the weapon slot.
08:DADC   8  16   AND #$7F          ; Mask bit 7. Response $80 selects offset zero.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Call the first bank-$08 response word.
08:DAE2   8  16   LDX $0000         ; Recover the weapon address after the reaction.
08:DAE5   8  16   BRA $08:DB38      ; Skip the normal HP subtraction and enter common finalization.
```

### 08:DB38

Derive impact direction after the response.

```asm
; Source    M   X   Instruction       Interpretation
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D         ; Start with a clear direction bit.
08:DB3D   8  16   LDY $001A,X
08:DB40   8  16   BEQ $08:DB4B      ; A stationary shot uses relative position.
08:DB42   8  16   BPL $08:DB54      ; Positive X velocity keeps the clear bit.
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D         ; Negative X velocity selects bit 6.
08:DB49   8  16   BRA $08:DB54      ; Continue to response finalization.
```

### 08:DB4B

Fall back to the impact X positions.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05
08:DB50   8  16   BCC $08:DB54      ; A shot left of the body keeps the direction bit clear.
08:DB52   8  16   BRA $08:DB44      ; Equality and positions to the right select bit 6.
```

### 08:DB54

Restore the receiver result and overflow indicator.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Push the zero damage result after reflection.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA               ; Push the reaction indicator separately.
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Calculate contact coordinates.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Store the horizontal result on the weapon.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Store the vertical result on the weapon.
08:DB70  16  16   SEP #$30          ; Restore both byte widths.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77      ; A zero reaction indicator skips setting overflow.
08:DB75   8   8   SEP #$40          ; The special response sets V.
08:DB77   8   8   PLA               ; Pull the result last. Reflection returns A zero and Z set.
08:DB78   8   8   RTL
```

### 08:DB7D

Schedule projectile reversal without reducing body HP.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Recover the weapon address, still using word X.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Select weapon phase four.
08:DB85   8  16   STZ $0002,X       ; Reset the weapon substep.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96      ; Only IDs $04 and $0F bypass the increment.
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; ID $07 falls through.
08:DB93   8  16   INC $0030,X       ; Increment the weapon's disable byte, preventing a second immediate collision.
08:DB96   8  16   STZ $0004         ; Set the receiver result to zero.
08:DB99   8  16   INC $0005         ; Set the special-reaction indicator.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; Submit the response command after updating state.
08:DBA2   8  16   RTS
```

### 00:D100

Identify the weapon entry from its own ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D100   8   8   LDA $0A           ; Read the current weapon ID in byte mode.
00:D102   8   8   ASL A
00:D103   8   8   TAX
00:D104   8   8   JMP ($F90D,X)     ; For ID $07 use the word at $00:F91B.
```

### 00:F97C

Enter the ordinary Crystal Hunter controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F97C   8   8   JSL $018D1C       ; Use the bank-$01 controller for weapon $07.
00:F980   8   8   RTS
```

### 01:8D1C

Dispatch the weapon after the special response.

```asm
; Source    M   X   Instruction       Interpretation
01:8D1C   8   8   LDX $01
01:8D1E   8   8   JMP ($8D21,X)     ; Phase four selects the word at $01:8D25.
```

### 01:8D8E

Confirm what phase four actually does to the shot.

```asm
; Source    M   X   Instruction       Interpretation
01:8D8E   8   8   REP #$20
01:8D90  16   8   LDA $1A
01:8D92  16   8   EOR #$FFFF
01:8D95  16   8   INC A
01:8D96  16   8   STA $1A           ; Complement and increment the full signed horizontal velocity to reverse it.
01:8D98  16   8   SEP #$20
01:8D9A   8   8   LDA #$02
01:8D9C   8   8   STA $01           ; Return the shot to phase two.
01:8D9E   8   8   LDA #$1E
01:8DA0   8   8   STA $30           ; Load the disable counter with 30.
01:8DA2   8   8   LDA $30
01:8DA4   8   8   BEQ $01:8DA8      ; The flight logic is entered immediately after the store.
01:8DA6   8   8   DEC $30           ; This same invocation decrements the counter to 29.
01:8DA8   8   8   LDA $0E
01:8DAA   8   8   BEQ $01:8DB2      ; Loss of visibility can still retire the shot.
01:8DAC   8   8   BRA $01:8DBC      ; Otherwise continue normal flight.
```

### 00:D018

Select a small-object controller in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
00:D018   8   8   LDA $0A           ; Read the small object's ID. Object $08 contributes byte offset $10.
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Use the program-bank directory at $F653. The small-object pass forces byte widths at $00:D00E.
```

### 00:DA97

Establish the shared capacity for rotor and debris requests.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Normalize both registers to words before the search.
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X       ; Read activity and phase as a single word.
00:DA9F  16  16   BEQ $00:DAFF      ; Only an all-zero header is free.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop below $1D18 after forty possible records.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Exhaustion returns one with Z clear, leaving X wide.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return a free slot without clearing its payload.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and byte A together. X still contains the 16-bit address.
00:DB01   8  16   RTL
```

### 00:F703

Bridge the object $08 entry.

```asm
; Source    M   X   Instruction       Interpretation
00:F703   8   8   JSL $07F647       ; The same ID in another pool would use a different table. This one reaches the rotor.
00:F707   8   8   RTS
```

### 07:F647

Dispatch the rotor's main phase.

```asm
; Source    M   X   Instruction       Interpretation
07:F647   8   8   LDX $01
07:F649   8   8   JMP ($F64C,X)     ; Three bank-$07 words cover setup, active behavior and retirement.
```

### 07:F652

Initialize the rotor independently of body motion.

```asm
; Source    M   X   Instruction       Interpretation
07:F652   8   8   LDA #$02
07:F654   8   8   STA $12           ; Select presentation offset two.
07:F656   8   8   LDA #$06
07:F658   8   8   STA $16           ; Set the assembly selector to six.
07:F65A   8   8   LDA #$04
07:F65C   8   8   JSL $08C690       ; Request animation four.
07:F660   8   8   LDA #$02
07:F662   8   8   STA $01           ; Set the active phase.
07:F664   8   8   STZ $02           ; Start the follow action.
07:F666   8   8   JML $00D859       ; Submit the child without integrating motion.
```

### 07:F66A

Select attachment or release.

```asm
; Source    M   X   Instruction       Interpretation
07:F66A   8   8   SEP #$30          ; Normalize both widths to bytes.
07:F66C   8   8   LDX $02
07:F66E   8   8   JSR ($F679,X)     ; Action zero follows the body and two runs release.
```

### 07:F671

Present the rotor after either action.

```asm
; Source    M   X   Instruction       Interpretation
07:F671   8  16   JSL $08C673       ; A successful follow returns word indexes. Release and mismatch paths return byte indexes. The animation service saves and restores status.
07:F675   8  16   JML $00D859       ; Still submit this update even if the action just scheduled retirement.
```

### 07:F67D

Check the owner ID and copy only whole pixels.

```asm
; Source    M   X   Instruction       Interpretation
07:F67D   8   8   SEP #$20
07:F67F   8   8   REP #$10
07:F681   8  16   LDX $1A           ; Load the owner's full address from +$1A.
07:F683   8  16   LDA $000A,X       ; Read the slot's ID. There is no activity or generation check in this follow branch.
07:F686   8  16   CMP #$0A
07:F688   8  16   BNE $07:F699      ; A different ID takes the retirement route.
07:F68A   8  16   REP #$20
07:F68C  16  16   LDA $0005,X
07:F68F  16  16   STA $05           ; Overwrite X pixels while preserving the rotor's own fraction.
07:F691  16  16   LDA $0008,X
07:F694  16  16   STA $08           ; Overwrite Y pixels under the same rule.
07:F696  16  16   SEP #$20          ; Restore byte A only. The linked-owner path leaves word indexes.
07:F698   8  16   RTS
```

### 07:F699

Schedule removal after owner mismatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F699   8  16   SEP #$30
07:F69B   8   8   LDA #$04
07:F69D   8   8   STA $01           ; Set main phase four. A mismatched owner does not enter the accelerating release path.
07:F69F   8   8   RTS
```

### 07:F6A0

Convert the owner word into X speed on the explicit release signal.

```asm
; Source    M   X   Instruction       Interpretation
07:F6A0   8   8   LDX $03
07:F6A2   8   8   BNE $07:F6B3      ; A nonzero release substep advances motion.
07:F6A4   8   8   REP #$20
07:F6A6  16   8   STZ $1A           ; Discard the owner address and initialize signed X velocity to zero.
07:F6A8  16   8   STZ $1C           ; Initialize Y velocity to zero as well.
07:F6AA  16   8   SEP #$30
07:F6AC   8   8   LDA #$10
07:F6AE   8   8   STA $1E           ; The store is one byte. +$1E receives $10 and +$1F is unchanged.
07:F6B0   8   8   INC $03           ; Set the release step to one. There is no acceleration or camera check on this first release call.
07:F6B2   8   8   RTS
```

### 07:F6B3

Advance the released rotor and evaluate its position.

```asm
; Source    M   X   Instruction       Interpretation
07:F6B3   8   8   SEP #$20
07:F6B5   8   8   JSL $00D957       ; Use the acceleration routine that also subtracts the byte at +$1F from horizontal velocity.
07:F6B9   8   8   JSL $00D813       ; Check the updated coordinates against the outer camera rectangle.
07:F6BD   8   8   BCS $07:F6C0      ; Carry set schedules retirement.
07:F6BF   8   8   RTS
```

### 07:F6C0

Retire on the next rotor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F6C0   8   8   LDA #$04
07:F6C2   8   8   STA $01           ; The caller still advances the animation and submits the object on this call.
07:F6C4   8   8   RTS
```

### 07:F6C5

Free the small-object slot.

```asm
; Source    M   X   Instruction       Interpretation
07:F6C5   8   8   JML $00DB5C       ; Use the local header clear without touching a placement row.
```

### 00:D813

Compare the outer camera rectangle used by the body and released rotor.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X from the integer origin.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; With a 64-pixel bias, unsigned values at least 384 fail. The normal accepted relative X interval is [-64,320).
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; The biased Y threshold is 352, giving [-64,288).
00:D831  16   8   SEP #$20          ; Narrowing A leaves carry available to the caller.
00:D833   8   8   RTL
```

### 00:D957

Resolve the two acceleration bytes on released rotors.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP               ; Save the caller status for the common position integrator.
00:D958   8   8   REP #$20
00:D95A  16   8   CLC
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF        ; Use only the zero-extended +$1E byte for upward acceleration.
00:D960  16   8   ADC $1C
00:D962  16   8   STA $1C           ; Store Vy plus 16 in the normal release path.
00:D964  16   8   SEC
00:D965  16   8   LDA $1F
00:D967  16   8   AND #$00FF        ; Separately zero-extend +$1F as the X decrement.
00:D96A  16   8   SBC $1A           ; Form decrement minus Vx, then negate it.
00:D96C  16   8   EOR #$FFFF
00:D96F  16   8   INC A
00:D970  16   8   STA $1A           ; The stored word equals Vx minus unsigned +$1F modulo 65536.
00:D972  16   8   BRA $00:D9B0      ; Integrate X by addition and Y by subtraction in the common continuation.
```

### 00:D9A0

Distinguish the diving body's vertical-only acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A0   8   8   PHP               ; Preserve the caller flags.
00:D9A1   8   8   REP #$20
00:D9A3  16   8   CLC
00:D9A4  16   8   LDA $1E
00:D9A6  16   8   AND #$00FF        ; Mask to one byte of acceleration.
00:D9A9  16   8   ADC $1C
00:D9AB  16   8   STA $1C           ; For the body this adds 64 subpixels to upward velocity.
00:D9AD  16   8   BRA $00:D9B0      ; Join movement without the rotor's X adjustment.
```

### 00:D9B0

Integrate fixed-point motion for both actors.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21          ; Start a word addition with carry clear.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Write fractional X and its low integer byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Choose a zero or minus-one high extension for horizontal speed.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Finish the X update with carry.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; Subtract upward speed from fractional Y and its low integer byte.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Start with zero in the temporary sign byte.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Use $FF for a negative upward speed.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Finish the Y update with the preceding borrow.
00:D9E1   8   8   PLP               ; Restore the status saved by the acceleration entry or the hover caller's $00:D9AF entry.
```

### 00:D9E2

Return after position integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The acceleration callers resume with byte A. The hover caller restores word A. RTL is width-independent.
```

### 00:FCBD

Confirm the type 3 ID $13 target.

```asm
; Source    M   X   Instruction       Interpretation
00:FCBD   8   8   JSL $02B5D0       ; This stub is distinct from the Scrambler stub.
00:FCC1   8   8   RTS
```

### 02:B5D0

Follow only ID $13's population accounting.

```asm
; Source    M   X   Instruction       Interpretation
02:B5D0   8   8   LDX $01
02:B5D2   8   8   JMP ($B5D5,X)     ; The first word selects initialization and the third retirement.
```

### 02:B5DB

Confirm the second actor's increment.

```asm
; Source    M   X   Instruction       Interpretation
02:B5DB   8   8   JSL $00DA22       ; Apply common type 3 setup to this separate slot.
02:B5DF   8   8   REP #$20
02:B5E1  16   8   LDA #$C393
02:B5E4  16   8   STA $20           ; Set its descriptor address.
02:B5E6  16   8   SEP #$20
02:B5E8   8   8   LDA $11
02:B5EA   8   8   STA $35           ; Save the actor's own attributes.
02:B5EC   8   8   LDX $36
02:B5EE   8   8   LDA #$02
02:B5F0   8   8   STA $7FCD70,X     ; Update state indexed by the transferred local index.
02:B5F4   8   8   INC $1F61         ; Increment the same global byte tested by Scrambler.
```

### 02:B7AF

Check the other actor's removal route.

```asm
; Source    M   X   Instruction       Interpretation
02:B7AF   8   8   LDX $02
02:B7B1   8   8   BNE $02:B809      ; A nonzero removal action branches to the shared-count decrement.
```

### 02:B809

Confirm the matching decrement in the other actor.

```asm
; Source    M   X   Instruction       Interpretation
02:B809   8   8   LDA $1F61
02:B80C   8   8   BEQ $02:B812      ; Skip subtraction if the count is already zero.
02:B80E   8   8   DEC A
02:B80F   8   8   STA $1F61         ; Write back one less to $1F61.
02:B812   8   8   JML $00DB5C       ; Release this slot locally.
```

### 04:DB31

Identify a separate opening-stage initializer that can clear the same count.

```asm
; Source    M   X   Instruction       Interpretation
04:DB31   8   8   LDX $01
04:DB33   8   8   BNE $04:DB4B      ; Only the zero phase of type 2 controller $06 takes this path.
04:DB35   8   8   LDA #$00
04:DB37   8   8   STA $0B           ; Clear local state with A zero.
04:DB39   8   8   STA $03           ; Clear the next local byte.
04:DB3B   8   8   STA $1F61         ; Reset $1F61 independently of the current Scrambler population.
```

### 07:F2B0

Observe the shared admission gate in the opening-stage actor chain.

```asm
; Source    M   X   Instruction       Interpretation
07:F2B0   8   8   LDA $0B
07:F2B2   8   8   CMP #$02
07:F2B4   8   8   BNE $07:F321      ; Only selector two in this controller reaches the request.
07:F2B6   8   8   LDA $1F61
07:F2B9   8   8   CMP #$03
07:F2BB   8   8   BCS $07:F321      ; The same unsigned limit three can suppress an ID $13 request.
07:F2BD   8   8   REP #$10
07:F2BF   8  16   JSL $00DAE5       ; Attempt a type 3 slot.
07:F2C3   8  16   BEQ $07:F2C6      ; A free slot selects the next block.
07:F2C5   8  16   RTS
```

### 07:F2C6

Identify which actor competes with Scrambler for the count.

```asm
; Source    M   X   Instruction       Interpretation
07:F2C6   8  16   REP #$30
07:F2C8  16  16   TDC
07:F2C9  16  16   STA $0033,X       ; Link the new type 3 record back to the requester.
07:F2CC  16  16   LDA $05
07:F2CE  16  16   STA $0005,X       ; Copy integer X.
07:F2D1  16  16   LDA $08
07:F2D3  16  16   STA $0008,X       ; Copy integer Y.
07:F2D6  16  16   SEP #$20
07:F2D8   8  16   LDA #$01
07:F2DA   8  16   STA $0000,X       ; Activate the new record.
07:F2DD   8  16   LDA #$13
07:F2DF   8  16   STA $000A,X       ; Set ID $13, which has its own initializer.
07:F2E2   8  16   STZ $000B,X       ; Zero the new parameter.
07:F2E5   8  16   STZ $0001,X       ; Enter phase zero.
07:F2E8   8  16   STZ $0002,X       ; Clear the action.
07:F2EB   8  16   STZ $0003,X       ; Clear the substep.
07:F2EE   8  16   LDA $2C
07:F2F0   8  16   STA $0036,X       ; Forward the requester's local index before the separate small-object request.
```

## Sources

- `docs/enemies/native/review/X2-Scrambler.md`
- `XSharp.Enemies.X2/Enemies/Functional/Scrambler.cs`
- `XSharp.Enemies.X2/Enemies/Functional/ScramblerMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/ScramblerPart.cs`
- `XSharp.Tests/X2ScramblerReviewTests.cs`
- `XSharp.Tests/X2CrystalHunterTests.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/Entities/Weapons/X2CrystalHunterWeapon.cs`
- `EnemyExtractor/PlayerWeaponExtractor.CrystalHunter.cs`
- `EnemyExtractor/RomImage.cs`
- `docs/levels/x2-event-review.md`

## Open questions

- Scrambler.cs declares CanBeCrystallized true and inherits ReflectCrystalHunter false. Enemy.OnTakeDamage therefore skips its Crystal Hunter reflection guard in the ordinary case. The weapon's one-point base hit and the body's single HP matter separately. Capture requires HP strictly above damage, so the discrepancy alone does not establish an actual freeze. The reviewed receiver theory does not list Scrambler.
- These are static paths. No live hit or frame comparison was run. Slot reuse, interference from other actors, terrain behavior and the timing of the host's collision callbacks remain unmeasured. The nonzero placement branch exists, but the eight direct placements do not exercise it.
- The body attempts each of the five debris allocations even after a miss, while Scrambler.OnExplode breaks after its first miss. Identical piece counts are possible when the pool stays full throughout this loop. The third mask contributes bit 7. The later fragment renderer's interpretation is outside this CPU review.
- ScramblerRotorMotion treats a missing owner as release. Native follow checks only the ID byte at the saved address and schedules local retirement if the ID changed. Explicit release is a separate parent write. The host models vertical acceleration only. A residual +$1F would affect horizontal acceleration in the original, but no nonzero residual has been observed here.
- The ordinary cap depends on the shared $1F61 byte. Scrambler.OnSpawn instead counts admitted ordinary Scrambler instances. A type 2 ID $06 initialization can reset the byte and a type 3 ID $13 can increment it. Whether the relevant records actually coexist on a given frame remains untested.
- No incoming branch was established for the seven bytes at $02:B21C through $02:B222, so this review leaves them unclassified. The ballistic solver, animation data, detailed terrain implementation and downstream item behavior were not re-reviewed.
