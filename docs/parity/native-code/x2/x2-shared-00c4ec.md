# X2 — Pause workspace, recovered parts and armor mask order

The X2 pause service borrows seven $20-byte records during opening and active input. It visits up to three armor overlays and always selects a base variant. All three recovered parts remain visible regardless of weapons. A partial set disappears only when the eight stage weapons are owned. The active caller tests input after this pass. XSharp reproduces the recovered-part gate, but its session view reverses the four X2 armor bits relative to the original mask used in the capture and fixture pipeline.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FD0 | 1 | In native X2 order, helmet $01, arms $02, body $04 and legs $08. The pause path examines one bit at a time and ignores the upper nibble. | `00:C4F6`, `00:C4F9`, `00:C50B`, `00:C51D`, `00:C52D`, `08:B981`, `08:BCB6`, `08:D984`, `08:BB68` |
| Low WRAM | $1FD6 | 1 | Recovered head flag in bit seven, corresponding to campaign mask one. Submitted last, using selector two. | `00:C53A`, `00:C56A`, `00:C575` |
| Low WRAM | $1FD7 | 1 | Recovered body flag in bit seven, campaign mask two. Submitted first among the recovered parts, using selector zero. | `00:C534`, `00:C54A`, `00:C555` |
| Low WRAM | $1FD8 | 1 | Recovered legs flag in bit seven, campaign mask four. Submitted second among the recovered parts, using selector one. | `00:C537`, `00:C55A`, `00:C565` |
| Low WRAM | $1FBB + 2*i | 1 | Stage weapon ownership is bit six for i from zero through seven. The test excludes the two later special weapon slots. | `00:A114`, `00:A118`, `00:A123`, `00:A124` |
| Scratch D=0 | +$00 | 1 | Weapon mask, assembled from high row to low row. Exact equality with $FF suppresses incomplete sets. This helper does not run for a complete recovered set. | `00:A110`, `00:A116`, `00:A11F`, `00:A127`, `00:C543`, `00:C546` |
| Scratch D=0 | +$01 | 1 | Number of acquired stage weapons from zero to eight. This caller reads the adjacent mask instead. | `00:A112`, `00:A121`, `00:C543` |
| Menu D=$1ED8 | +$01 | 1 | Even phase offset. Opening uses zero, active uses two, close uses four. The closing handler restores the borrowed records. | `00:C0B8`, `00:C17A`, `00:C1B1`, `00:C399` |
| Menu D=$1ED8 | +$02 | 1 | Opening step followed by active section. The two opening steps tail-call maintenance and active calls it before reading this byte. | `00:C0C8`, `00:C166`, `00:C17C`, `00:C191`, `00:C1B4` |
| Menu D=$1ED8 | +$05 | 2 | Saved stage camera X. The live origin is zero while evaluating the pause records. | `00:C0E6`, `00:C0ED`, `00:C357`, `00:C359` |
| Menu D=$1ED8 | +$08 | 2 | Saved stage camera Y, restored with X on close. | `00:C0EB`, `00:C0F0`, `00:C35F`, `00:C361` |
| Menu D=$1ED8 | +$34 | 1 | Nonzero busy state bypasses Start handling after maintenance has already run. | `00:C121`, `00:C186`, `00:C188` |
| Low WRAM | $1818 + $20*i | 32 | Seven temporary records. The first four are leg, body, arm and base. The last three are recovered body, legs and head. Slots are visited directly without a search. | `00:C13A`, `00:C4F0`, `00:C502`, `00:C514`, `00:C526`, `00:C54F`, `00:C55F`, `00:C56F`, `00:C3B3` |
| High WRAM | $7F:C840 | 224 | Backup of the original $1818 through $18F7 range. Both MVN instructions use length minus one. | `00:C13D`, `00:C140`, `00:C143`, `00:C3B0`, `00:C3B6`, `00:C3B9` |
| Temporary record D | +$01 | 1 | Initialization latch. Opening clears all seven. First eligible visit increments to one. Later visits skip setup and resubmit. | `00:C14F`, `00:C161`, `00:C57D`, `00:C59E`, `00:C5AB`, `00:C5CD` |
| Temporary record D | +$05 | 2 | Integer horizontal position. Zero-extended from a shared constant or from the part-specific X array. | `00:C581`, `00:C587`, `00:C5BD`, `00:C5C6`, `00:D85C` |
| Temporary record D | +$08 | 2 | Integer vertical position. Zero-extended from the corresponding constant or Y array. | `00:C583`, `00:C58B`, `00:C5BF`, `00:C5CB`, `00:D86B` |
| Temporary record D | +$0B | 1 | Unscaled ordinal. Armor and base use zero through four. The recovered group reuses zero through two in its own helper. Rewritten on every eligible visit. | `00:C4FD`, `00:C50F`, `00:C521`, `00:C52F`, `00:C555`, `00:C565`, `00:C575`, `00:C58D`, `00:C5C1` |
| Temporary record D | +$0E | 1 | Visibility result from the shared helper. $81 is written before capacity is tested. A skipped record is not cleared by the selector. | `00:D87B`, `00:D882`, `00:D8B5` |
| Temporary record D | +$11 | 1 | Group attribute initialized to $33 for armor and $35 for recovered parts. | `00:C596`, `00:C5B5` |
| Temporary record D | +$12 | 1 | Queue table byte offset. Both initializers choose zero. | `00:C598`, `00:C5B7`, `00:D886` |
| Temporary record D | +$14 | 2 | Cached near selector pointer constructed by the setup service after selecting its temporary bank. | `08:C6A9`, `08:C6BD`, `08:C6C1` |
| Temporary record D | +$16 | 1 | Family byte from the five-entry armor table or a constant shared by the recovered group. | `00:C58F`, `00:C592`, `00:C5B1`, `08:C697` |
| Temporary record D | +$18 | 1 | Separate per-group control byte initialized once. Its downstream interpretation is outside this service. | `00:C59C`, `00:C5BB` |
| Low WRAM | $00E9 | 1 | Queue-zero count. At 32 or more the helper declines to append. | `00:D8B0`, `00:D8B5`, `00:D8C1` |
| Low WRAM | $0740 + 2*i | 2 | Address of the submitted temporary record. The count is doubled to select one of 32 words. | `00:D8B7`, `00:D8BB`, `00:D8BC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C500` | `7D C5` | `00` | `00:C57D` | `00:C4FF` | Select the armor records and the base variant. |
| `00:C512` | `7D C5` | `00` | `00:C57D` | `00:C511` | Select the armor records and the base variant. |
| `00:C524` | `7D C5` | `00` | `00:C57D` | `00:C523` | Select the armor records and the base variant. |
| `00:C532` | `7D C5` | `00` | `00:C57D` | `00:C531` | There is no conditional skip when the helmet is absent. |
| `00:C540` | `06 A1 00` | encoded | `00:A106` | `00:C53F` | Incomplete set. Save the current D and build an eight-bit weapon mask using D=0. |
| `00:C558` | `AB C5` | `00` | `00:C5AB` | `00:C557` | Submit the first recovered-part record after the armor group. Skipped records do not consume a queue entry. |
| `00:C568` | `AB C5` | `00` | `00:C5AB` | `00:C567` | Queue each recovered part in native record order. |
| `00:C578` | `AB C5` | `00` | `00:C5AB` | `00:C577` | At most seven attempts in the full pass. A capacity limit can decline later attempts independently of the eligibility flags. |
| `00:C5A3` | `90 C6 08` | encoded | `08:C690` | `00:C5A2` | Pass a fixed selector to the shared setup service. It saves and restores DB and the M8/X8 flags. |
| `00:C5A7` | `59 D8 00` | encoded | `00:D859` | `00:C5A6` | Also reached on every later eligible visit. Camera rejection and queue exhaustion do not clear +$01. |
| `00:C5D2` | `90 C6 08` | encoded | `08:C690` | `00:C5D1` | Use the ordinal as the selector within the common family. |
| `00:C5D6` | `59 D8 00` | encoded | `00:D859` | `00:C5D5` | There is no per-visit selector advance. Submit the current record using the shared camera bounds. |
| `00:A10C` | `10 A1` | `00` | `00:A110` | `00:A10B` | A direct call to $00:A110 would instead place the two scratch outputs at the current D. |
| `00:9984` | `B0 C0` | `00` | `00:C0B0` | `00:9983` | A near jump keeps the current program bank. The $00 listing and the $80 mirror share the same underlying code. |
| `00:C0C0` | `5A D2` | `00` | `00:D25A` | `00:C0BF` | This branch follows the outer PLP. The three maintenance calls have already returned by this point. |
| `00:C105` | `C0 C6` | `00` | `00:C6C0` | `00:C104` | Prepare the active page before borrowing its object workspace. |
| `00:C108` | `18 C7` | `00` | `00:C718` | `00:C107` | Prepare the active page before borrowing its object workspace. |
| `00:C118` | `C0 C3` | `00` | `00:C3C0` | `00:C117` | The page setup helper saves and restores status, D and DB. |
| `00:C126` | `4B C6` | `00` | `00:C64B` | `00:C125` | Prepare the active page before borrowing its object workspace. |
| `00:C129` | `5C C6` | `00` | `00:C65C` | `00:C128` | Publish the initial buffer before the workspace save. |
| `00:C14C` | `07 87 00` | encoded | `00:8707` | `00:C14B` | Save seven records and enter maintenance for the first time. |
| `00:C169` | `EC C4` | `00` | `00:C4EC` | `00:C168` | Near JMP to $C4EC. The final RTS consumes the phase dispatch return. |
| `00:C175` | `FD 85` | `00` | `00:85FD` | `00:C174` | The fade service forces M8/X8. |
| `00:C181` | `EC C4` | `00` | `00:C4EC` | `00:C180` | The second near JMP also returns through $00:C0BD. |
| `00:C184` | `EC C4` | `00` | `00:C4EC` | `00:C183` | The near JSR enters the same service as the two opening jumps. The RTS resumes at $00:C186. This update can therefore queue records even on acceptance of Start. |
| `00:C198` | `22 C6` | `00` | `00:C622` | `00:C197` | Submit before testing active input. |
| `00:C1A1` | `49 85 00` | encoded | `00:8549` | `00:C1A0` | Submit before testing active input. |
| `00:C1AC` | `6B 81` | `00` | `00:816B` | `00:C1AB` | Wait on the accepted Exit path with D=0. |
| `00:C645` | `49 85 00` | encoded | `00:8549` | `00:C644` | Return a denied Exit result. |
| `00:C336` | `FB 84 00` | encoded | `00:84FB` | `00:C335` | Enter close without running the maintenance service. |
| `00:C343` | `19 86` | `00` | `00:8619` | `00:C342` | Exit uses its own fade entry before both paths merge. |
| `00:C352` | `1F 86` | `00` | `00:861F` | `00:C351` | Ordinary close selects the other fade entry. |
| `00:C383` | `5A D2` | `00` | `00:D25A` | `00:C382` | Use D=0 for the shared processing call. Its M8/X8 return permits the subsequent byte stores. |
| `00:C390` | `6E C4` | `00` | `00:C46E` | `00:C38F` | Restore stage state and release the temporary workspace. |
| `00:C3A0` | `F9 C6` | `00` | `00:C6F9` | `00:C39F` | Restore stage state and release the temporary workspace. |
| `00:C3A3` | `CA C7` | `00` | `00:C7CA` | `00:C3A2` | Restore stage state and release the temporary workspace. |
| `00:C3A6` | `7E CB` | `00` | `00:CB7E` | `00:C3A5` | Restore stage state and release the temporary workspace. |
| `00:8614` | `6B 81` | `00` | `00:816B` | `00:8613` | Wait with the requested delay before testing again. |
| `00:C0C2` | `C8 C0` | `00` | `00:C0C8` | `00:C0BA` | Phase zero selects an opening step. |
| `00:C0C4` | `83 C1` | `00` | `00:C183` | `00:C0BA` | Phase two submits the records before handling input. |
| `00:C0C6` | `31 C3` | `00` | `00:C331` | `00:C0BA` | Phase four restores the saved workspace. |
| `00:C0CD` | `D1 C0` | `00` | `00:C0D1` | `00:C0CA` | Step zero saves the workspace and clears the latches. |
| `00:C0CF` | `6B C1` | `00` | `00:C16B` | `00:C0CA` | Step two finishes the fade and submits the records again. |
| `00:C1B9` | `BF C1` | `00` | `00:C1BF` | `00:C1B6` | Weapon section. |
| `00:C1BB` | `3A C2` | `00` | `00:C23A` | `00:C1B6` | Reserve section. |
| `00:C1BD` | `01 C3` | `00` | `00:C301` | `00:C1B6` | Exit section. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Queue zero chosen by all initialized records in this service. |
| `00:C590` | `97 9B` | `06` | `06:9B97` | `00:C58F` | DB=$06. Five byte entries indexed by base variant zero or one and overlay selectors two, three and four. |
| `00:C5C4` | `9C 9B` | `06` | `06:9B9C` | `00:C5C3` | First of three X values indexed directly by recovered-part ordinal. |
| `00:C5C9` | `9F 9B` | `06` | `06:9B9F` | `00:C5C8` | First of three Y values in the same ordinal order. |
| `00:C637` | `A2 9B` | `06` | `06:9BA2` | `00:C636` | The next table is a separate stage-to-weapon offset array, indexed by eligible stage one through eight. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C4EC

Select the armor records and the base variant.

```asm
; Source    M   X   Instruction       Interpretation
00:C4EC   8   8   PHP               ; All three callers enter M8/X8 with D=$1ED8. Save status and D. A, X and Y are scratch. Absolute indexed tables below rely on DB=$06.
00:C4ED   8   8   PHD
00:C4EE   8   8   SEP #$30          ; Force both widths to eight bits. Each PEA and PLD pair still installs a full 16-bit direct page.
00:C4F0   8   8   PEA $1818         ; First of seven borrowed records spaced $20 bytes apart. No pool allocation or active-byte test is used.
00:C4F3   8   8   PLD
00:C4F4   8   8   LDX #$04
00:C4F6   8   8   LDA $1FD0
00:C4F9   8   8   AND #$08          ; Mask $08 is the X2 leg upgrade. When absent skip this record, including its draw request.
00:C4FB   8   8   BEQ $00:C502
00:C4FD   8   8   STX $0B           ; Write selector four for D=$1818.
00:C4FF   8   8   JSR $C57D
00:C502   8   8   PEA $1838         ; Switch D even if the previous record was skipped.
00:C505   8   8   PLD
00:C506   8   8   LDX #$03
00:C508   8   8   LDA $1FD0
00:C50B   8   8   AND #$04          ; Mask $04 selects the body record at $1838.
00:C50D   8   8   BEQ $00:C514
00:C50F   8   8   STX $0B           ; Set selector three.
00:C511   8   8   JSR $C57D
00:C514   8   8   PEA $1858
00:C517   8   8   PLD
00:C518   8   8   LDX #$02
00:C51A   8   8   LDA $1FD0
00:C51D   8   8   AND #$02          ; Mask $02 selects the arm record at $1858.
00:C51F   8   8   BEQ $00:C526
00:C521   8   8   STX $0B           ; Set selector two.
00:C523   8   8   JSR $C57D
00:C526   8   8   PEA $1878         ; The base record at $1878 is always visited.
00:C529   8   8   PLD
00:C52A   8   8   LDA $1FD0
00:C52D   8   8   AND #$01          ; Helmet bit zero chooses between selectors zero and one. The high nibble of $1FD0 has no role here.
00:C52F   8   8   STA $0B
00:C531   8   8   JSR $C57D         ; There is no conditional skip when the helmet is absent.
```

### 00:C534

Hide incomplete sets after the eight stage weapons are owned.

```asm
; Source    M   X   Instruction       Interpretation
00:C534   8   8   LDA $1FD7         ; AND the three progression bytes. BMI uses only the shared high bit.
00:C537   8   8   AND $1FD8
00:C53A   8   8   AND $1FD6
00:C53D   8   8   BMI $00:C54A      ; All three high bits set bypass the inventory test and its scratch writes, even with all weapons owned.
00:C53F   8   8   JSL $00A106       ; Incomplete set. Save the current D and build an eight-bit weapon mask using D=0.
00:C543   8   8   LDA $0000         ; Read absolute scratch $0000 even though D was restored to $1878. The caller recomputes Z with CMP.
00:C546   8   8   CMP #$FF
00:C548   8   8   BEQ $00:C57A      ; Only an all-ones weapon mask suppresses the entire incomplete set. No recovery byte is modified.
```

### 00:C54A

Queue each recovered part in native record order.

```asm
; Source    M   X   Instruction       Interpretation
00:C54A   8   8   LDA $1FD7
00:C54D   8   8   BPL $00:C55A      ; Skip the body when $1FD7 bit seven is clear.
00:C54F   8   8   PEA $1898         ; Body uses $1898 and selector zero.
00:C552   8   8   PLD
00:C553   8   8   LDA #$00
00:C555   8   8   STA $0B
00:C557   8   8   JSR $C5AB         ; Submit the first recovered-part record after the armor group. Skipped records do not consume a queue entry.
00:C55A   8   8   LDA $1FD8
00:C55D   8   8   BPL $00:C56A      ; Skip the legs when $1FD8 bit seven is clear.
00:C55F   8   8   PEA $18B8         ; Legs use $18B8 and selector one.
00:C562   8   8   PLD
00:C563   8   8   LDA #$01
00:C565   8   8   STA $0B
00:C567   8   8   JSR $C5AB
00:C56A   8   8   LDA $1FD6
00:C56D   8   8   BPL $00:C57A      ; Skip the head when $1FD6 bit seven is clear.
00:C56F   8   8   PEA $18D8         ; Head uses $18D8 and selector two. Record order differs from the increasing inventory-address order.
00:C572   8   8   PLD
00:C573   8   8   LDA #$02
00:C575   8   8   STA $0B
00:C577   8   8   JSR $C5AB         ; At most seven attempts in the full pass. A capacity limit can decline later attempts independently of the eligibility flags.
00:C57A   8   8   PLD               ; All paths restore the incoming menu D exactly once.
00:C57B   8   8   PLP               ; PLP restores status, including carry and widths. No register or Boolean result is required by any caller.
```

### 00:C57C

Return to the active handler or outer phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:C57C   8   8   RTS               ; After a tail JMP this RTS returns to $00:C0BD. After the active JSR it returns to $00:C186.
```

### 00:C57D

Initialize the current armor or base record only once.

```asm
; Source    M   X   Instruction       Interpretation
00:C57D   8   8   LDA $01
00:C57F   8   8   BNE $00:C5A6      ; Any nonzero +$01 skips reinitialization. Changing +$0B alone does not refresh an already initialized record.
00:C581   8   8   STZ $06           ; Clear the high bytes of both integer coordinates. All four records share one position.
00:C583   8   8   STZ $09
00:C585   8   8   LDA #$D0
00:C587   8   8   STA $05
00:C589   8   8   LDA #$21
00:C58B   8   8   STA $08
00:C58D   8   8   LDX $0B           ; Use the byte selector as an unscaled index in the current data bank.
00:C58F   8   8   LDA $9B97,X       ; The five byte entries at $06:9B97 supply the base, helmet base, arms, body and legs in index order. The submission order runs the overlays in reverse before the base.
00:C592   8   8   STA $16
00:C594   8   8   LDA #$33
00:C596   8   8   STA $11           ; Store the common attribute byte. The part records use a different value.
00:C598   8   8   STZ $12           ; Queue offset zero selects the first word of the shared directory.
00:C59A   8   8   LDA #$E0
00:C59C   8   8   STA $18
00:C59E   8   8   INC $01           ; Change the initialization byte from zero to one. No activation byte is needed.
00:C5A0   8   8   LDA #$49
00:C5A2   8   8   JSL $08C690       ; Pass a fixed selector to the shared setup service. It saves and restores DB and the M8/X8 flags.
00:C5A6   8   8   JSL $00D859       ; Also reached on every later eligible visit. Camera rejection and queue exhaustion do not clear +$01.
00:C5AA   8   8   RTS
```

### 00:C5AB

Initialize and resubmit one recovered-part record.

```asm
; Source    M   X   Instruction       Interpretation
00:C5AB   8   8   LDA $01
00:C5AD   8   8   BNE $00:C5D5      ; An initialized record jumps straight to the camera and queue helper.
00:C5AF   8   8   LDA #$9C
00:C5B1   8   8   STA $16           ; All three part records use the same family.
00:C5B3   8   8   LDA #$35
00:C5B5   8   8   STA $11           ; This attribute distinguishes the recovered records from the armor group.
00:C5B7   8   8   STZ $12           ; Select the same queue as the armor records.
00:C5B9   8   8   LDA #$80
00:C5BB   8   8   STA $18
00:C5BD   8   8   STZ $06           ; Zero-extend both coordinate bytes into integer words.
00:C5BF   8   8   STZ $09
00:C5C1   8   8   LDX $0B           ; Use the body, legs, head ordinal directly. It is independent of the campaign mask value.
00:C5C3   8   8   LDA $9B9C,X       ; Read one X byte from the first three-byte array in DB=$06.
00:C5C6   8   8   STA $05
00:C5C8   8   8   LDA $9B9F,X       ; Read the corresponding Y byte from the following array.
00:C5CB   8   8   STA $08
00:C5CD   8   8   INC $01           ; Mark initialized before the setup call.
00:C5CF   8   8   LDA $0B
00:C5D1   8   8   JSL $08C690       ; Use the ordinal as the selector within the common family.
00:C5D5   8   8   JSL $00D859       ; There is no per-visit selector advance. Submit the current record using the shared camera bounds.
00:C5D9   8   8   RTS
```

### 00:A106

Wrap the weapon ownership scan with a direct-page switch.

```asm
; Source    M   X   Instruction       Interpretation
00:A106   8   8   PHD               ; Save the current temporary record page, not the outer pause page.
00:A107   8   8   PEA $0000
00:A10A   8   8   PLD               ; Use D=0 for the mask and count. This entry relies on M8/X8 from the caller.
00:A10B   8   8   JSR $A110         ; A direct call to $00:A110 would instead place the two scratch outputs at the current D.
00:A10E   8   8   PLD               ; PLD restores $1878 and clears N and Z for this caller. Carry from CMP survives. The caller reads and compares the absolute scratch mask again.
00:A10F   8   8   RTL
```

### 00:A110

Build the ownership mask and count.

```asm
; Source    M   X   Instruction       Interpretation
00:A110   8   8   STZ $00           ; Clear the mask and count independently.
00:A112   8   8   STZ $01
00:A114   8   8   LDX #$0E          ; Start at byte offset fourteen. Read $1FC9, $1FC7 and so on down to $1FBB.
00:A116   8   8   ASL $00           ; Shift the accumulated bits left before inserting the next tested bit at position zero.
00:A118   8   8   BIT $1FBB,X       ; BIT copies ownership bit six to V. Energy and bit seven do not count.
00:A11B   8   8   BVC $00:A123      ; Unowned entries still contribute a zero bit to the mask.
00:A11D   8   8   LDA #$01
00:A11F   8   8   TSB $00           ; Set bit zero and count the owned entry.
00:A121   8   8   INC $01
00:A123   8   8   DEX
00:A124   8   8   DEX
00:A125   8   8   BPL $00:A116      ; Two byte decrements terminate at X=$FE after eight iterations. Final bit i describes $1FBB + 2*i.
00:A127   8   8   LDA $00
00:A129   8   8   CMP #$FF          ; A contains the mask. C and Z are both set only for $FF at this inner return. The wrapper subsequently overwrites Z.
00:A12B   8   8   RTS
```

### 00:9983

Enter the pause dispatcher from stage processing.

```asm
; Source    M   X   Instruction       Interpretation
00:9983   8   8   JMP $C0B0         ; A near jump keeps the current program bank. The $00 listing and the $80 mirror share the same underlying code.
```

### 00:C0B0

Call one pause phase and then restore the stage context.

```asm
; Source    M   X   Instruction       Interpretation
00:C0B0   8   8   PHP
00:C0B1   8   8   PHD
00:C0B2   8   8   SEP #$30          ; Force M8/X8 before reading the phase as a byte.
00:C0B4   8   8   PEA $1ED8
00:C0B7   8   8   PLD               ; Install D=$1ED8. This page is distinct from the seven temporary object records.
00:C0B8   8   8   LDX $01
00:C0BA   8   8   JSR ($C0C2,X)     ; JSR via a near table indexed by an even byte offset. The return address resumes at $00:C0BD.
00:C0BD   8   8   PLD               ; Recover the stage direct page after the selected phase returns.
00:C0BE   8   8   PLP
```

### 00:C0BF

Continue into the shared processing pass.

```asm
; Source    M   X   Instruction       Interpretation
00:C0BF   8   8   JMP $D25A         ; This branch follows the outer PLP. The three maintenance calls have already returned by this point.
```

### 00:C0C8

Select the two opening steps.

```asm
; Source    M   X   Instruction       Interpretation
00:C0C8   8   8   LDX $02           ; The opening step is an even byte offset. The indirect JMP does not add another return address.
00:C0CA   8   8   JMP ($C0CD,X)
```

### 00:C0D1

Save the stage camera and reset the menu origin.

```asm
; Source    M   X   Instruction       Interpretation
00:C0D1   8   8   REP #$30          ; Use word accumulator and indices for the block move and camera words.
00:C0D3  16  16   PHB
00:C0D4  16  16   LDX #$0300
00:C0D7  16  16   LDY #$BC00
00:C0DA  16  16   LDA #$01FF
00:C0DD  16  16   MVN $00,$7F
00:C0E0  16  16   PLB               ; Restore the data bank after the first block move.
00:C0E1  16  16   STZ $27
00:C0E3  16  16   LDA $1E5D
00:C0E6  16  16   STA $05           ; Store integer camera X on the menu page.
00:C0E8  16  16   LDA $1E60
00:C0EB  16  16   STA $08           ; Store integer camera Y on the same page.
00:C0ED  16  16   STZ $1E5D         ; Make both camera origins zero before submitting any temporary record.
00:C0F0  16  16   STZ $1E60
00:C0F3  16  16   STZ $00B5
00:C0F6  16  16   STZ $00B9
00:C0F9  16  16   LDA #$0006
00:C0FC  16  16   STA $00B7
00:C0FF  16  16   STA $00BB
00:C102  16  16   SEP #$30          ; Return to byte widths for the menu setup calls.
```

### 00:C104

Prepare the active page before borrowing its object workspace.

```asm
; Source    M   X   Instruction       Interpretation
00:C104   8   8   JSR $C6C0
00:C107   8   8   JSR $C718
00:C10A   8   8   LDA #$04
00:C10C   8   8   STA $1F22
00:C10F   8   8   STA $1F23
00:C112   8   8   LDA #$06
00:C114   8   8   STA $1F21
00:C117   8   8   JSR $C3C0         ; The page setup helper saves and restores status, D and DB.
00:C11A   8   8   LDA $0A0B
00:C11D   8   8   STA $0A           ; Seed the cursor from the equipped weapon. This offset is not used by the armor selector.
00:C11F   8   8   STA $35
00:C121   8   8   STZ $34           ; Initialize the busy byte inspected after the active maintenance call.
00:C123   8   8   STZ $2E
00:C125   8   8   JSR $C64B
00:C128   8   8   JSR $C65C         ; Publish the initial buffer before the workspace save.
```

### 00:C12B

Save seven records and enter maintenance for the first time.

```asm
; Source    M   X   Instruction       Interpretation
00:C12B   8   8   REP #$30          ; Word accumulator and indices. PHB protects the original DB across two block moves.
00:C12D  16  16   PHB
00:C12E  16  16   LDX #$9BCB
00:C131  16  16   LDY #$08D1
00:C134  16  16   LDA #$0006
00:C137  16  16   MVN $06,$00
00:C13A  16  16   LDX #$1818        ; Source $00:1818, destination $7F:C840.
00:C13D  16  16   LDY #$C840
00:C140  16  16   LDA #$00DF        ; MVN uses A plus one bytes. $00DF gives $E0, exactly seven records of $20 bytes.
00:C143  16  16   MVN $00,$7F       ; Save through $00:18F7 inclusive. The destination ends at $7F:C91F.
00:C146  16  16   PLB               ; Restore the normal data bank before the absolute writes.
00:C147  16  16   SEP #$30          ; Force M8/X8. The setup call returns with byte widths via $00:8771.
00:C149   8   8   LDY #$14
00:C14B   8   8   JSL $008707
00:C14F   8   8   STZ $1819         ; Clear +$01 on each record at stride $20. The other fields are preserved until overwritten by initialization.
00:C152   8   8   STZ $1839
00:C155   8   8   STZ $1859
00:C158   8   8   STZ $1879
00:C15B   8   8   STZ $1899
00:C15E   8   8   STZ $18B9
00:C161   8   8   STZ $18D9         ; Seventh and last initialization latch.
00:C164   8   8   LDA #$02
00:C166   8   8   STA $02           ; Select the next opening step without changing the outer phase.
00:C168   8   8   JMP $C4EC         ; Near JMP to $C4EC. The final RTS consumes the phase dispatch return.
```

### 00:C16B

Enter the same service after the opening fade.

```asm
; Source    M   X   Instruction       Interpretation
00:C16B   8   8   PHD
00:C16C   8   8   PEA $0000
00:C16F   8   8   PLD               ; Temporarily use D=0 while changing brightness.
00:C170   8   8   LDX #$01
00:C172   8   8   LDY #$02
00:C174   8   8   JSR $85FD         ; The fade service forces M8/X8.
00:C177   8   8   PLD               ; Restore the menu direct page before updating local fields.
00:C178   8   8   LDA #$02
00:C17A   8   8   STA $01           ; Select active phase two, clear section and nested state, and submit without polling input.
00:C17C   8   8   STZ $02
00:C17E   8   8   STZ $03
00:C180   8   8   JMP $C4EC         ; The second near JMP also returns through $00:C0BD.
```

### 00:C183

Submit before testing active input.

```asm
; Source    M   X   Instruction       Interpretation
00:C183   8   8   JSR $C4EC         ; The near JSR enters the same service as the two opening jumps. The RTS resumes at $00:C186. This update can therefore queue records even on acceptance of Start.
00:C186   8   8   LDA $34           ; Use the restored menu D and overwrite N and Z. The service flags do not choose a menu action.
00:C188   8   8   BNE $00:C1B4      ; Busy skips Start but still dispatches the current section.
00:C18A   8   8   LDA $0A13
00:C18D   8   8   BIT #$10
00:C18F   8   8   BEQ $00:C1B4      ; No Start edge selects ordinary section processing.
00:C191   8   8   LDA $02
00:C193   8   8   CMP #$04
00:C195   8   8   BNE $00:C1AF      ; Weapon and reserve sections can request closure directly.
00:C197   8   8   JSR $C622
00:C19A   8   8   BEQ $00:C1B3      ; Exit denial returns immediately. The records were already submitted.
00:C19C   8   8   INC $27           ; Only accepted Exit increments the marker.
00:C19E   8   8   LDA #$1D
00:C1A0   8   8   JSL $008549
00:C1A4   8   8   PHD
00:C1A5   8   8   PEA $0000
00:C1A8   8   8   PLD
00:C1A9   8   8   LDA #$3C
00:C1AB   8   8   JSR $816B         ; Wait on the accepted Exit path with D=0.
00:C1AE   8   8   PLD
00:C1AF   8   8   LDA #$04
00:C1B1   8   8   STA $01           ; Schedule closing for a later phase dispatch.
00:C1B3   8   8   RTS
```

### 00:C1B4

Continue current section processing.

```asm
; Source    M   X   Instruction       Interpretation
00:C1B4   8   8   LDX $02           ; After maintenance, the section selects a near word using its unscaled byte offset.
00:C1B6   8   8   JMP ($C1B9,X)
```

### 00:C622

Check the separate Exit gate.

```asm
; Source    M   X   Instruction       Interpretation
00:C622   8   8   LDX $1FAD
00:C625   8   8   BEQ $00:C642      ; Disallow stage zero.
00:C627   8   8   CPX #$09
00:C629   8   8   BCS $00:C642      ; Also reject stage nine or later.
00:C62B   8   8   CPX #$05
00:C62D   8   8   BNE $00:C636
00:C62F   8   8   LDA $1FAE
00:C632   8   8   CMP #$04
00:C634   8   8   BEQ $00:C642      ; Stage five checkpoint four is excluded.
00:C636   8   8   LDA $9BA2,X       ; Index the stage-to-weapon byte-offset table. This separate test checks only one stage weapon.
00:C639   8   8   TAX
00:C63A   8   8   LDA $1FBB,X
00:C63D   8   8   AND #$40          ; Check its ownership bit. Unlike the recovered set test this returns Z to the immediate caller.
00:C63F   8   8   BEQ $00:C642
00:C641   8   8   RTS
```

### 00:C642

Return a denied Exit result.

```asm
; Source    M   X   Instruction       Interpretation
00:C642   8   8   LDA #$5A          ; Issue the denial command, then load zero to set Z.
00:C644   8   8   JSL $008549
00:C648   8   8   LDA #$00
00:C64A   8   8   RTS
```

### 00:C331

Enter close without running the maintenance service.

```asm
; Source    M   X   Instruction       Interpretation
00:C331   8   8   LDY #$FF
00:C333   8   8   LDA #$FE
00:C335   8   8   JSL $0084FB
00:C339   8   8   LDA $27
00:C33B   8   8   BEQ $00:C348      ; The marker distinguishes ordinary closure from an accepted Exit.
00:C33D   8   8   PHD
00:C33E   8   8   PEA $0000
00:C341   8   8   PLD
00:C342   8   8   JSR $8619         ; Exit uses its own fade entry before both paths merge.
00:C345   8   8   PLD
00:C346   8   8   BRA $00:C355
```

### 00:C348

Restore stage state and release the temporary workspace.

```asm
; Source    M   X   Instruction       Interpretation
00:C348   8   8   PHD
00:C349   8   8   PEA $0000
00:C34C   8   8   PLD
00:C34D   8   8   LDX #$01
00:C34F   8   8   LDY #$02
00:C351   8   8   JSR $861F         ; Ordinary close selects the other fade entry.
00:C354   8   8   PLD
00:C355   8   8   REP #$20          ; Resume with the pause page and word A.
00:C357  16   8   LDA $05
00:C359  16   8   STA $1E5D         ; Restore the camera X saved at opening.
00:C35C  16   8   STA $00B5
00:C35F  16   8   LDA $08
00:C361  16   8   STA $1E60         ; Restore camera Y before leaving the pause display.
00:C364  16   8   STA $00B7
00:C367  16   8   LDA $1E9D
00:C36A  16   8   STA $00B9
00:C36D  16   8   LDA $1EA0
00:C370  16   8   STA $00BB
00:C373  16   8   SEP #$20
00:C375   8   8   LDA #$04
00:C377   8   8   STA $1F22
00:C37A   8   8   STA $1F23
00:C37D   8   8   PHD
00:C37E   8   8   PEA $0000
00:C381   8   8   PLD
00:C382   8   8   JSR $D25A         ; Use D=0 for the shared processing call. Its M8/X8 return permits the subsequent byte stores.
00:C385   8   8   PLD
00:C386   8   8   STZ $1F22
00:C389   8   8   STZ $1F23
00:C38C   8   8   STZ $1F21
00:C38F   8   8   JSR $C46E
00:C392   8   8   LDA $27
00:C394   8   8   ORA #$80
00:C396   8   8   STA $1F37         ; Publish bit seven combined with the exit marker.
00:C399   8   8   STZ $01           ; Reset the three phase bytes.
00:C39B   8   8   STZ $02
00:C39D   8   8   STZ $03
00:C39F   8   8   JSR $C6F9
00:C3A2   8   8   JSR $C7CA
00:C3A5   8   8   JSR $CB7E
00:C3A8   8   8   LDA #$01
00:C3AA   8   8   TSB $00A1
00:C3AD   8   8   PHB               ; Protect DB around the final block move.
00:C3AE   8   8   REP #$30
00:C3B0  16  16   LDX #$C840
00:C3B3  16  16   LDY #$1818
00:C3B6  16  16   LDA #$00DF
00:C3B9  16  16   MVN $7F,$00       ; Copy $E0 bytes back from $7F:C840 to $00:1818. This overwrites all temporary initialization bytes regardless of eligibility.
00:C3BC  16  16   SEP #$30
00:C3BE   8   8   PLB               ; Restore DB before returning to the outer dispatcher.
00:C3BF   8   8   RTS
```

### 00:8038

Establish the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; Install DB=$06. The pause save and restore paths protect DB around block moves.
00:803A   8   8   PHA
00:803B   8   8   PLB
```

### 00:85FD

Normalize widths on the opening fade path.

```asm
; Source    M   X   Instruction       Interpretation
00:85FD   8   8   SEP #$30          ; Each loop starts in M8/X8.
00:85FF   8   8   LDA $B4
00:8601   8   8   CMP #$0F
00:8603   8   8   BEQ $00:8618      ; Only brightness $0F exits directly.
00:8605   8   8   TYA
00:8606   8   8   ADC $B4
00:8608   8   8   AND #$7F
00:860A   8   8   CMP #$0F
00:860C   8   8   BCC $00:8610      ; Clamp to the target before storing.
00:860E   8   8   LDA #$0F
00:8610   8   8   STA $B4
00:8612   8   8   TXA
00:8613   8   8   JSR $816B         ; Wait with the requested delay before testing again.
00:8616   8   8   BRA $00:85FD
```

### 00:8618

Return from the opening fade.

```asm
; Source    M   X   Instruction       Interpretation
00:8618   8   8   RTS               ; The jump to the maintenance service therefore sees M8/X8.
```

### 08:C690

Install selector state while preserving the menu bank and flags.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; PHP and PHB preserve the caller status and data bank. The helper may change the working registers.
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Scratch holds the incoming selector. Only its low byte is consumed below.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Use the current record family as a byte index into a directory of three-byte pointers.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Temporarily select the directory bank for the indirect lookup.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF        ; Use the low selector byte, doubled for the relative word.
08:C6BB  16  16   ASL A
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y
08:C6BF  16  16   ADC $14
08:C6C1  16  16   STA $14           ; Cache the resulting near pointer on the temporary record.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB               ; Return to the pause data bank before restoring status.
08:C6D9   8   8   PLP
```

### 08:C6DA

Return to the record helper.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; The calling armor or part branch resumes with M8/X8.
```

### 00:D859

Test the temporary record against the inner camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Unsigned (integer X minus origin plus 32) modulo 65536 must be below 320.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Unsigned (integer Y minus origin plus 16) modulo 65536 must be below 256.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Rejection clears visibility without resetting the initialization latch.
00:D87D   8   8   RTL
```

### 00:D87E

Mark visibility before the queue capacity check.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; A successful camera test writes $81 even if the later append fails.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Both record initializers select offset zero.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch the near word in the current program bank.
```

### 00:D8B0

Append the record address when capacity permits.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Count 32 or higher returns without adding an address. No caller retries during this visit.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Store D as a word at $0740 plus twice the count.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Increment the byte count only after a successful append.
00:D8C4   8   8   RTL
```

### 08:B97C

Corroborate the normal helmet selector.

```asm
; Source    M   X   Instruction       Interpretation
08:B97C   8   8   LDX #$00
08:B97E   8   8   LDA $1FD0
08:B981   8   8   BIT #$01          ; The gameplay refresh checks exactly bit zero of the same equipment byte.
08:B983   8   8   BEQ $08:B987
08:B985   8   8   LDX #$18
08:B987   8   8   STX $16           ; Its two selector values agree with entries zero and one at $06:9B97.
08:B989   8   8   LDA #$5D          ; The three overlay slots share the first overlay base. Their own setup is distinct from the pause path.
08:B98B   8   8   STA $0AF8
08:B98E   8   8   STA $0B18
08:B991   8   8   STA $0B38
08:B994   8   8   STZ $0AE9         ; Reset only initialization bytes here. These actor slots are separate from $1818 through $18F7.
08:B997   8   8   STZ $0B09
08:B99A   8   8   STZ $0B29
08:B99D   8   8   RTS
```

### 08:BB65

Cross-check the leg upgrade bit against the air dash gate.

```asm
; Source    M   X   Instruction       Interpretation
08:BB65   8   8   LDA $1FD0         ; This gameplay check consumes mask $08 of the same low byte.
08:BB68   8   8   BIT #$08
```

### 08:BCB3

Cross-check the arm upgrade bit against the buster gate.

```asm
; Source    M   X   Instruction       Interpretation
08:BCB3   8   8   LDA $1FD0         ; The buster reads mask $02 from $1FD0.
08:BCB6   8   8   BIT #$02
```

### 08:D981

Cross-check the body bit against the contact service.

```asm
; Source    M   X   Instruction       Interpretation
08:D981   8  16   LDA $1FD0         ; In this service the indices are wide and A is a byte. The equipment mask remains $04.
08:D984   8  16   BIT #$04
```

## Sources

- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/native-pause-menus.md`
- `docs/parity/native-code/x2/x2-service-08b97c.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-body-giga-crush.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/PlayerArmor.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuRaster.cs`
- `XSharpShared/Graphics/Snes/SnesMenuPackage.cs`
- `XSharp.Tests/X2PauseMenuTests.cs`
- `tools/parity/build_pause_menu_fixtures.py`
- `tools/parity/capture_pause_menu.py`
- `tools/PauseMenuExtractor/Program.cs`
- `docs/parity/native-code/x2/x2-service-00d25a.md`

## Open questions

- X2PauseMenuRaster.Complete tests nonnegative energy for exactly the first eight weapon slots. With the fixture convention of -1 for absent and zero or more for owned, the resulting visible ZeroPartsMask agrees with the decoded predicate in all 2048 combinations of eight ownership bits and three recovered flags. This compares predicates, without running the renderer.
- GetNativePauseView assigns Helmet $08, Arms $04, Body $02 and Legs $01. Native X2 assigns those named parts $01, $02, $04 and $08. The capture loop writes the native nibble, the extractor and SnesMenuPackage keep its numeric index, and X2PauseMenuRaster selects that index directly. This reverses all four bits for named session equipment. Only native masks $0, $6, $9 and $F retain the same index. The other twelve differ. This is a static index discrepancy. Visual differences were not measured.
- The X2 display fixture test supplies an existing view to the raster. The fixture builder derives ArmorMask directly from $1FD0, bypassing the session conversion. A focused comparison should construct session gear one named upgrade at a time and inspect the resulting X2 view before rasterization.
- No dynamic test of queue saturation, mid-menu equipment changes, timing or transfer contents was performed. For example, changing the helmet bit while the menu remains open rewrites the base ordinal, but a nonzero latch bypasses family setup until reinitialization. Normal accessibility of this state is unknown.
