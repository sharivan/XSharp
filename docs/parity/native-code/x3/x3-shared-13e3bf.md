# X3 — Neon Tiger charge and recoil update two palette ranges

Static X3 USA, SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. All three supplied short calls and a fourth at $13:E106 invoke $13:E3BF with the boss direct page. Charge buildup calls at levels 1, 2 and 3, then skips level 4. Recovery writes levels 3 through 0. Moving recoil refreshes on each ten-step expiry and on every update already at zero. Each call reads two selectors and makes two biased loader requests. Level zero writes 32 words at $0480 and 16 at $04C0. Levels 1 through 3 reverse the lengths. Row selection via +$11 runs separately. NeonTigerControl tracks the charge and recovery boundaries, while NeonTigerPalette.Body chooses a display name from the action, level and tick. The host test checks the visible pulse at levels 1 through 3. It does not verify these writes or repeated zero-level requests.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss direct page | +$01 | 1 | Primary phase byte. Offset 2 selects combat. | `13:DCA2`, `13:DE97`, `13:DEA5` |
| Boss direct page | +$02 | 1 | Even action offset. $0C is charge, $0E recoil, and recoil landing selects 4. | `13:DE48`, `13:DE77`, `13:E278`, `13:E388` |
| Boss direct page | +$03 | 1 | Charge substep offset into the word table. Recoil instead distinguishes zero setup from a nonzero moving step. | `13:E0BB`, `13:E0E6`, `13:E251`, `13:E32A`, `13:E358`, `13:E38A` |
| Boss direct page | +$0F | 1 | Terminal high bit gates the start of cooldown. | `13:E24B`, `13:E24D` |
| Boss direct page | +$11 | 1 | Active attributes. The charge pulse replaces bits 1 through 3 with $0C or $08 without changing bit 6, used for facing. | `13:DD58`, `13:DE91`, `13:E113`, `13:E33A`, `13:E3F5`, `13:E3FE` |
| Boss direct page | +$28 | 1 | Receiver. Charge setup selects 1. Final cooldown selects $19. | `13:E0EA`, `13:E27E`, `02:DF87` |
| Boss direct page | +$2B | 1 | Terrain result bits 0 and 1 stop horizontal motion in recoil. Bit 2 marks floor contact. | `13:E235`, `13:E374`, `13:E376`, `13:E37E` |
| Boss direct page | +$36 | 1 | Charge level. Setup clears it and buildup increments to four. Both recovery paths decrement before invoking the service. The service indexes modulo four. | `13:E0E2`, `13:E0FA`, `13:E262`, `13:E367`, `13:E3C1`, `13:E3C3`, `13:E3D3` |
| Boss direct page | +$37 | 1 | Flash counter. It shares the word read by the updater but both masks discard it. It changes independently of +$39. | `13:DE89`, `02:DF7C`, `13:E330`, `13:E384`, `13:E3C1`, `13:E3D5` |
| Boss direct page | +$38 | 1 | Saved attributes merged by the pre-action flash service. Separate from the charge pulse. | `13:DD5A`, `02:DF68`, `02:DF78`, `02:DF80` |
| Boss direct page | +$39 | 1 | Reused interval. Positive charge uses ten body calls per step. Charge recovery leaves zero at completion. Recoil reloads ten even on the decrement to level zero and skips later countdowns at zero. | `13:DE73`, `13:E0E0`, `13:E0F6`, `13:E255`, `13:E25E`, `13:E268`, `13:E338`, `13:E35F`, `13:E365` |
| Low RAM | $1F57 | 1 | Saved receiver. Flash expiry reads the copy published by setup and final cooldown. | `02:DF84`, `13:E0EC`, `13:E280` |
| Low RAM | $09CB | 1 | Bit 1 selects the pulse branch. The independent flash service samples the following counter byte. | `13:E3E8`, `13:E3EB`, `02:DF71` |
| Data bank $06 | $EC91 | 8 | First selector array. Little-endian word at twice the masked charge, then an unscaled offset into the pointer directory. | `13:E3C6`, `13:E3CB`, `13:E3CE`, `01:806B` |
| Data bank $06 | $EC99 | 8 | Second selector array. Level zero uses $0124, the other levels all use $0122. | `13:E3D8`, `13:E3DD`, `13:E3E0`, `01:806B` |
| Data bank $06 | $82A2 | 8 | Four command pointers at $8180 plus offsets $0122 through $0128 in steps of two. | `01:806B`, `01:8070` |
| Loader scratch D = $0000 | +$00 | 2 | Remaining transfer count in words. High byte starts zero. A zero header byte ends the list. | `01:8079`, `01:807F`, `01:8083`, `01:80AB` |
| Low RAM | $0002 | 2 | Byte displacement. The loader doubles the original X low byte modulo 256 after zeroing the high byte. | `01:8050`, `01:8053`, `01:8056`, `01:8095` |
| Loader scratch D = $0000 | +$10 | 2 | Command pointer in DB $06. Nonzero records advance the word by four before the copy. | `01:806E`, `01:8073`, `01:807F`, `01:809D` |
| Loader scratch D = $0000 | +$14 | 3 | The command supplies a low word and the loader supplies the bank. The long indirect read advances by two via Y. | `01:8077`, `01:808A`, `01:80A2` |
| Command record in DB $06 | +$00 | 1 | Word count, followed by a source word and a destination index. Zero terminates without reading further fields. | `01:807F`, `01:8081`, `01:8083` |
| Command record in DB $06 | +$03 | 1 | Destination index $80 in all four cases. Hardware word load also fetches the next byte, which AND removes before doubling. | `01:808E`, `01:8090`, `01:8093` |
| Low RAM | $0480 | 64 | First possible write span. Level zero covers the full span. Positive levels 1 to 3 write only through $049F and leave $04A0..$04BF untouched. | `13:E3C8`, `13:E3CF`, `01:8095`, `01:80A4` |
| Low RAM | $04C0 | 64 | Second possible span. Level zero writes through $04DF and leaves $04E0..$04FF untouched. Levels 1 to 3 fill it. | `13:E3DA`, `13:E3E1`, `01:8095`, `01:80A4` |
| Low RAM | $00A1 | 1 | Pending transfer flag. Every descriptor terminator assigns 1. The later consumer clears it. | `01:80B3`, `08:8079`, `08:8096` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:E3D0` | `4A 80 01` | encoded | `01:804A` | `13:E3CF` | Full long call for the first destination bias. |
| `13:E3E2` | `4A 80 01` | encoded | `01:804A` | `13:E3E1` | Full long call for the second destination bias. |
| `06:82A2` | `FF 85` | `06` | `06:85FF` | `01:806B` | DB $06 command pointer for selector $0122. Count 32 words, destination index $80 and a terminating zero. |
| `06:82A4` | `04 86` | `06` | `06:8604` | `01:806B` | Selector $0124. Count 16 words at the same base index. |
| `06:82A6` | `09 86` | `06` | `06:8609` | `01:806B` | Selector $0126. Count 16 words at the same base index. |
| `06:82A8` | `0E 86` | `06` | `06:860E` | `01:806B` | Selector $0128. Count 16 words at the same base index. |
| `13:DCA9` | `40 DE` | `13` | `13:DE40` | `13:DCA4` | Primary phase 2 in bank $13. |
| `13:DECC` | `BB E0` | `13` | `13:E0BB` | `13:DE4A` | Charge action, byte offset $0C. |
| `13:DECE` | `2A E3` | `13` | `13:E32A` | `13:DE4A` | Recoil action, byte offset $0E. |
| `13:E0C0` | `DA E0` | `13` | `13:E0DA` | `13:E0BD` | Charge setup at offset zero. |
| `13:E0C2` | `F6 E0` | `13` | `13:E0F6` | `13:E0BD` | Buildup at offset two. |
| `13:E0D4` | `2D E2` | `13` | `13:E22D` | `13:E0BD` | Floor search at offset $14. |
| `13:E0D6` | `4B E2` | `13` | `13:E24B` | `13:E0BD` | Landing script gate at offset $16. |
| `13:E0D8` | `5E E2` | `13` | `13:E25E` | `13:E0BD` | Recovery at offset $18. |
| `13:DE45` | `64 DF 02` | encoded | `02:DF64` | `13:DE44` | Apply flash logic before dispatch. |
| `13:DE4E` | `74 CB 04` | encoded | `04:CB74` | `13:DE4D` | Resolve after the chosen action. |
| `13:E107` | `BF E3` | `13` | `13:E3BF` | `13:E106` | Buildup after increment to 1, 2 or 3. |
| `13:E10A` | `E8 E3` | `13` | `13:E3E8` | `13:E109` | Attribute pulse on unexpired buildup and nonterminal increments. |
| `13:E26B` | `BF E3` | `13` | `13:E3BF` | `13:E26A` | Nonfinal ten-step recovery refresh. |
| `13:E270` | `BF E3` | `13` | `13:E3BF` | `13:E26F` | Final refresh at level zero. |
| `13:E275` | `67 B9 04` | encoded | `04:B967` | `13:E274` | Reset the script only after the final refresh. |
| `13:E36A` | `BF E3` | `13` | `13:E3BF` | `13:E369` | Recoil refresh on expiry or already-zero charge. |
| `13:E36D` | `F8 D6 02` | encoded | `02:D6F8` | `13:E36C` | Continue accelerated motion independently of the refresh. |
| `13:E371` | `F7 C0 04` | encoded | `04:C0F7` | `13:E370` | Resolve terrain before testing the contact bits. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:E3BF

Paired update. All four JSR sites enter at M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
13:E3BF   8   8   REP #$30          ; Force both widths to 16 before either table lookup.
13:E3C1  16  16   LDA $36           ; Read a word containing charge +$36 and the flash count +$37.
13:E3C3  16  16   AND #$0003        ; Keep only the two low charge bits. The flash count has no effect here.
13:E3C6  16  16   ASL A             ; Doubling gives offsets 0, 2, 4, 6 and clears carry.
13:E3C7  16  16   TAY
13:E3C8  16  16   LDX #$00C0
13:E3CB  16  16   LDA $EC91,Y       ; DB $06 table yields $0122, $0124, $0126, $0128 respectively. These are byte offsets into $8180.
13:E3CE  16  16   TAY
13:E3CF  16  16   JSL $01804A       ; First long call with X = $00C0. The effective byte bias is $80.
13:E3D3  16  16   LDA $36           ; Re-read the boss word after the loader restores D and the wide status.
13:E3D5  16  16   AND #$0003
13:E3D8  16  16   ASL A
13:E3D9  16  16   TAY
13:E3DA  16  16   LDX #$00E0
13:E3DD  16  16   LDA $EC99,Y       ; Second table yields $0124, $0122, $0122, $0122.
13:E3E0  16  16   TAY
13:E3E1  16  16   JSL $01804A       ; Second long call with X = $00E0 and byte bias $C0. The saved carry from ASL is zero.
13:E3E5  16  16   SEP #$30          ; Return with M8/X8, low A = 1 and Y = 0. X truncates to $E0 for level zero or $00 for the other three levels.
13:E3E7   8   8   RTS               ; RTS returns with C clear on these inputs. No caller branches on the returned flags.
```

### 01:804A

Biased loader entry used twice.

```asm
; Source    M   X   Instruction       Interpretation
01:804A  16  16   PHP               ; Save P before forcing M8/X16. The entry also saves the actor's D.
01:804B  16  16   PHD
01:804C  16  16   SEP #$20
01:804E   8  16   REP #$10
01:8050   8  16   STX $0002         ; Save X as a word at absolute $0002.
01:8053   8  16   STZ $0003         ; Erase its high byte.
01:8056   8  16   ASL $0002         ; Double the low byte alone, losing the overflow bit. This produces $80 and $C0 from $C0 and $E0.
01:8059   8  16   BRA $01:8067      ; Bypass the adjacent zero-bias setup.
```

### 01:805B

Adjacent zero-bias entry.

```asm
; Source    M   X   Instruction       Interpretation
01:805B   8  16   PHP               ; Alternative call convention shown with A8 and X16. Both entries preserve caller status.
01:805C   8  16   PHD
01:805D   8  16   SEP #$20
01:805F   8  16   REP #$10
01:8061   8  16   STZ $0002         ; Clear both bias bytes. Neither of the paired requests enters here.
01:8064   8  16   STZ $0003
```

### 01:8067

Resolve the command pointer.

```asm
; Source    M   X   Instruction       Interpretation
01:8067   8  16   PEA $0000
01:806A   8  16   PLD               ; Temporarily install D = zero.
01:806B   8  16   LDA $8180,Y       ; Read the low byte of the word at DB:$8180 + Y.
01:806E   8  16   STA $10
01:8070   8  16   LDA $8181,Y       ; Read its high byte. Y is already an even byte offset.
01:8073   8  16   STA $11
01:8075   8  16   LDA #$0C
01:8077   8  16   STA $16           ; Fix the long source bank at $0C.
01:8079   8  16   STZ $01           ; Zero the high count byte before record processing.
```

### 01:807B

Process four-byte commands.

```asm
; Source    M   X   Instruction       Interpretation
01:807B   8  16   SEP #$30          ; Normalize to byte widths on every pass. The loop-back arrives with M16/X16.
01:807D   8   8   LDY #$00
01:807F   8   8   LDA ($10),Y       ; A zero count terminates the list. The four reviewed lists each have one nonzero record.
01:8081   8   8   BEQ $01:80B1
01:8083   8   8   STA $00
01:8085   8   8   INY
01:8086   8   8   REP #$31          ; Widen both registers and clear carry.
01:8088  16  16   LDA ($10),Y       ; Copy the source word to the low half of the long pointer.
01:808A  16  16   STA $14
01:808C  16  16   INY
01:808D  16  16   INY
01:808E  16  16   LDA ($10),Y       ; Select only the low byte of the word beginning at command offset 3.
01:8090  16  16   AND #$00FF
01:8093  16  16   ASL A             ; Double the destination index $80 to $0100.
01:8094  16  16   CLC
01:8095  16  16   ADC $02           ; Add the zero-extended bias. This cannot overflow a word for byte inputs.
01:8097  16  16   TAX
01:8098  16  16   LDA $10
01:809A  16  16   ADC #$0004        ; Advance by four. Carry is still clear from the destination calculation.
01:809D  16  16   STA $10
01:809F  16  16   LDY #$0000
01:80A2  16  16   LDA [$14],Y
01:80A4  16  16   STA $0300,X       ; Write to the low RAM mirror at $0300 + X. X and Y advance by two per word.
01:80A7  16  16   INY
01:80A8  16  16   INY
01:80A9  16  16   INX
01:80AA  16  16   INX
01:80AB  16  16   DEC $00           ; Decrement the word count until zero and fetch the next header.
01:80AD  16  16   BNE $01:80A2
01:80AF  16  16   BRA $01:807B
```

### 01:80B1

End marker.

```asm
; Source    M   X   Instruction       Interpretation
01:80B1   8   8   LDA #$01
01:80B3   8   8   STA $A1           ; Set the transfer request byte to 1 even if already set.
01:80B5   8   8   PLD               ; Restore the boss direct page.
01:80B6   8   8   PLP               ; Restore caller status, including M, X and carry. A, X and Y themselves are not saved.
```

### 01:80B7

Long return to the paired updater.

```asm
; Source    M   X   Instruction       Interpretation
01:80B7  16  16   RTL               ; For these two calls the restored status is M16/X16. Earlier SEP cleared the high bytes of X and Y.
```

### 08:8079

Later request consumption, ROM source executed at $7E:2079.

Executed from `7E:2079` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8079  7E:2079   8  16   LDA $A1
08:807B  7E:207B   8  16   BEQ $08:809A      ; Skip the request when the byte is zero.
08:807D  7E:207D   8  16   STZ $2121
08:8080  7E:2080   8  16   LDA #$22
08:8082  7E:2082   8  16   STA $4301
08:8085  7E:2085   8  16   LDY #$0300        ; Use the $0300 staging block.
08:8088  7E:2088   8  16   STY $4302
08:808B  7E:208B   8  16   LDY #$0200        ; The scheduled transfer covers $0200 bytes, encompassing both updated ranges.
08:808E  7E:208E   8  16   STY $4305
08:8091  7E:2091   8  16   LDA #$01
08:8093  7E:2093   8  16   STA $420B
08:8096  7E:2096   8  16   STZ $A1           ; Clear the request after starting channel zero. Two writes to $A1 do not themselves encode a count.
08:8098  7E:2098   8  16   STZ $A2
```

### 00:8038

Data bank convention.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Boot installs DB $06, separate from the program banks of the paired updater and the loader.
```

### 13:DCA0

Boss lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:DCA0   8   8   SEP #$30          ; Normalize to bytes before the first table.
13:DCA2   8   8   LDX $01
13:DCA4   8   8   JMP ($DCA7,X)     ; Program bank $13 provides the phase words.
```

### 13:DD48

Initialize relevant boss bytes.

```asm
; Source    M   X   Instruction       Interpretation
13:DD48   8   8   STZ $3B
13:DD4A   8   8   STZ $37           ; Clear flash time and charge separately.
13:DD4C   8   8   STZ $36
13:DD4E   8   8   LDA #$03
13:DD50   8   8   STA $26
13:DD52   8   8   LDA #$04
13:DD54   8   8   STA $12
13:DD56   8   8   LDA #$29
13:DD58   8   8   STA $11           ; Store $29 as the initial attribute and its saved copy.
13:DD5A   8   8   STA $38
```

### 13:DE40

Combat ordering.

```asm
; Source    M   X   Instruction       Interpretation
13:DE40   8   8   JSL $04D8D5
13:DE44   8   8   JSL $02DF64       ; Process the old flash counter first.
13:DE48   8   8   LDX $02
13:DE4A   8   8   JSR ($DEC0,X)     ; Call a combat action using the even offset. The step dispatchers can return directly to $DE4D.
13:DE4D   8   8   JSL $04CB74       ; Check the hit result after the action.
13:DE51   8   8   BMI $13:DE95      ; A negative result bypasses the surviving-hit path.
13:DE53   8   8   BNE $13:DE66      ; A positive result reaches the weapon selector check.
13:DE55   8   8   LDA $27
13:DE57   8   8   BEQ $13:DE95
13:DE59   8   8   LDA $09DA
13:DE5C   8   8   CMP #$74
13:DE5E   8   8   BEQ $13:DEA5
13:DE60   8   8   JSL $04CB31
13:DE64   8   8   BRA $13:DEA5
```

### 13:DE66

Prepare recoil after a surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
13:DE66   8   8   LDA $1F2F
13:DE69   8   8   CMP #$0A
13:DE6B   8   8   BEQ $13:DE71      ; Attack $0A or $13 selects recoil.
13:DE6D   8   8   CMP #$13
13:DE6F   8   8   BNE $13:DE81
13:DE71   8   8   LDA #$1E
13:DE73   8   8   STA $39           ; Preset the shared interval to 30.
13:DE75   8   8   LDA #$0E
13:DE77   8   8   STA $02           ; Action offset $0E and substep zero select recoil setup.
13:DE79   8   8   STZ $03
13:DE7B   8   8   LDA #$12
13:DE7D   8   8   JSL $04B967
13:DE81   8   8   LDA #$21
13:DE83   8   8   JSL $018000
13:DE87   8   8   LDA #$3C
13:DE89   8   8   STA $37           ; Seed 60 before the next combat update.
13:DE8B   8   8   LDA #$01
13:DE8D   8   8   STA $28
13:DE8F   8   8   LDA #$0E
13:DE91   8   8   TRB $11           ; Clear attribute bits 1 through 3.
13:DE93   8   8   BRA $13:DEA5
```

### 13:DE95

Phase change and common combat tail.

```asm
; Source    M   X   Instruction       Interpretation
13:DE95   8   8   LDA #$04
13:DE97   8   8   STA $01           ; Select phase four on the terminal path.
13:DE99   8   8   STZ $02
13:DE9B   8   8   STZ $03
13:DE9D   8   8   STZ $3A
13:DE9F   8   8   LDA #$12
13:DEA1   8   8   JSL $04B967
13:DEA5   8   8   LDA $01           ; Publish the phase, action and step after the hit logic.
13:DEA7   8   8   STA $1F54
13:DEAA   8   8   LDA $02
13:DEAC   8   8   STA $1F55
13:DEAF   8   8   LDA $03
13:DEB1   8   8   STA $1F56
13:DEB4   8   8   JSL $02D636
13:DEB8   8   8   JSL $04B94A
13:DEBC   8   8   JML $04BCA2       ; Continue to the common transfer helper.
```

### 02:DF64

No flash remaining.

```asm
; Source    M   X   Instruction       Interpretation
02:DF64   8   8   LDA $37
02:DF66   8   8   BNE $02:DF6D
02:DF68   8   8   LDA $38
02:DF6A   8   8   TSB $11           ; Merge the saved attributes into the active byte.
02:DF6C   8   8   RTL
```

### 02:DF6D

Flash before combat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:DF6D   8   8   LDA #$0E
02:DF6F   8   8   TRB $11           ; Clear bits 1 through 3.
02:DF71   8   8   LDA $09CC
02:DF74   8   8   LSR A
02:DF75   8   8   LSR A
02:DF76   8   8   BCC $02:DF7C      ; Test the former bit 1 of $09CC, distinct from $09CB used by the charge pulse.
02:DF78   8   8   LDA $38
02:DF7A   8   8   TSB $11
02:DF7C   8   8   DEC $37           ; Decrement the independent counter.
02:DF7E   8   8   BNE $02:DF89
02:DF80   8   8   LDA $38
02:DF82   8   8   TSB $11
02:DF84   8   8   LDA $1F57
02:DF87   8   8   STA $28           ; At expiry restore the saved receiver.
02:DF89   8   8   RTL
```

### 13:E0BB

Charge step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:E0BB   8   8   LDX $03
13:E0BD   8   8   JMP ($E0C0,X)     ; Use +$03 as a raw byte offset in the $13:E0C0 table.
```

### 13:E0DA

Charge setup.

```asm
; Source    M   X   Instruction       Interpretation
13:E0DA   8   8   JSL $02E13F
13:E0DE   8   8   LDA #$0A
13:E0E0   8   8   STA $39           ; Start ten updates at level zero.
13:E0E2   8   8   STZ $36
13:E0E4   8   8   LDA #$02
13:E0E6   8   8   STA $03           ; Select step two.
13:E0E8   8   8   LDA #$01
13:E0EA   8   8   STA $28           ; Set receiver and its saved copy to 1.
13:E0EC   8   8   STA $1F57
13:E0EF   8   8   LDA #$13
13:E0F1   8   8   JSL $04B967
13:E0F5   8   8   RTS
```

### 13:E0F6

Charge buildup and fourth direct caller.

```asm
; Source    M   X   Instruction       Interpretation
13:E0F6   8   8   DEC $39
13:E0F8   8   8   BNE $13:E109      ; On unexpired steps continue to the pulse without updating the stored rows.
13:E0FA   8   8   INC $36           ; Increase the level before choosing the paired selectors.
13:E0FC   8   8   LDA $36
13:E0FE   8   8   CMP #$04
13:E100   8   8   BEQ $13:E10D      ; Level 4 skips both the loader and the pulse.
13:E102   8   8   LDA #$0A
13:E104   8   8   STA $39
13:E106   8   8   JSR $E3BF         ; Additional bank-local call at levels 1, 2 and 3, on updates 10, 20 and 30 of step two.
13:E109   8   8   JMP $E3E8         ; Tail jump changes the attribute independently of the paired updates.
```

### 13:E10D

Fortieth charge update.

```asm
; Source    M   X   Instruction       Interpretation
13:E10D   8   8   LDA $11
13:E10F   8   8   AND #$F1
13:E111   8   8   ORA #$08
13:E113   8   8   STA $11           ; Select attribute bits $08 unconditionally.
13:E115   8   8   JSL $02E13F
13:E119   8   8   LDA $11
13:E11B   8   8   BIT #$40
13:E11D   8   8   BEQ $13:E123      ; Test facing for the launch.
13:E11F   8   8   LDA #$04
13:E121   8   8   BRA $13:E125
```

### 13:E123

Continue from full charge.

```asm
; Source    M   X   Instruction       Interpretation
13:E123   8   8   LDA #$FC
13:E125   8   8   STA $1B           ; Store signed horizontal speed of plus or minus four in the high byte.
13:E127   8   8   STZ $1A
13:E129   8   8   LDA $09DD
13:E12C   8   8   STA $7FCDB0
13:E130   8   8   LDA #$04
13:E132   8   8   STA $03           ; Leave step two without an additional paired update.
13:E134   8   8   LDA #$03
13:E136   8   8   JSL $04B967
13:E13A   8   8   RTS
```

### 13:E3E8

Pulse on, reachable even before the first level increment.

```asm
; Source    M   X   Instruction       Interpretation
13:E3E8   8   8   LDA $09CB
13:E3EB   8   8   AND #$02          ; Test counter bit 1.
13:E3ED   8   8   BEQ $13:E3F8
13:E3EF   8   8   LDA $11
13:E3F1   8   8   AND #$F1          ; Preserve all but bits 1 through 3.
13:E3F3   8   8   ORA #$0C          ; Select $0C, slot 6.
13:E3F5   8   8   STA $11
13:E3F7   8   8   RTS               ; Return to combat hit processing.
```

### 13:E3F8

Pulse off.

```asm
; Source    M   X   Instruction       Interpretation
13:E3F8   8   8   LDA $11
13:E3FA   8   8   AND #$F1
13:E3FC   8   8   ORA #$08          ; Select $08, slot 4.
13:E3FE   8   8   STA $11
13:E400   8   8   RTS               ; Both pulse exits return directly to the combat caller.
```

### 13:E22C

Shared return before landing.

```asm
; Source    M   X   Instruction       Interpretation
13:E22C   8   8   RTS               ; A missed floor check returns here.
```

### 13:E22D

Landing gate.

```asm
; Source    M   X   Instruction       Interpretation
13:E22D   8   8   JSL $02D6F8
13:E231   8   8   JSL $04C0F7
13:E235   8   8   LDA $2B
13:E237   8   8   BIT #$04
13:E239   8   8   BEQ $13:E22C      ; No floor bit means no step change.
13:E23B   8   8   LDA #$16
13:E23D   8   8   STA $03           ; Set step $16 before starting the landing script.
13:E23F   8   8   LDA #$70
13:E241   8   8   JSL $01802B
13:E245   8   8   LDA #$0C
13:E247   8   8   JSL $04B967
```

### 13:E24B

Wait for the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
13:E24B   8   8   LDA $0F
13:E24D   8   8   BPL $13:E25D      ; A clear high bit delays the recovery timer setup.
13:E24F   8   8   LDA #$18
13:E251   8   8   STA $03           ; Set step $18.
13:E253   8   8   LDA #$0A
13:E255   8   8   STA $39           ; Seed ten updates, without decrementing on this call.
13:E257   8   8   LDA #$00
13:E259   8   8   JSL $04B967
13:E25D   8   8   RTS
```

### 13:E25E

Recovery, nonfinal path.

```asm
; Source    M   X   Instruction       Interpretation
13:E25E   8   8   DEC $39
13:E260   8   8   BNE $13:E283      ; Only the decrement to zero spends a level.
13:E262   8   8   DEC $36
13:E264   8   8   BEQ $13:E26F      ; The new charge value decides which JSR path runs.
13:E266   8   8   LDA #$0A
13:E268   8   8   STA $39           ; Reload ten before selecting the next pair.
13:E26A   8   8   JSR $E3BF         ; With an initial level of four, this site refreshes levels 3, 2 and 1 on updates 10, 20 and 30.
13:E26D   8   8   BRA $13:E283      ; Branch straight to the shared RTS.
```

### 13:E26F

Recovery, final path.

```asm
; Source    M   X   Instruction       Interpretation
13:E26F   8   8   JSR $E3BF         ; Refresh level zero on update 40. The final call does not reload +$39.
13:E272   8   8   LDA #$00
13:E274   8   8   JSL $04B967       ; Select script zero after the paired writes.
13:E278   8   8   STZ $02           ; Reset action and step.
13:E27A   8   8   STZ $03
13:E27C   8   8   LDA #$19
13:E27E   8   8   STA $28           ; Restore receiver $19 and its global copy.
13:E280   8   8   STA $1F57
13:E283   8   8   RTS               ; Return through the combat action stack frame.
```

### 13:E32A

Recoil setup and early exits.

```asm
; Source    M   X   Instruction       Interpretation
13:E32A   8   8   LDA $03
13:E32C   8   8   BNE $13:E35B      ; Any nonzero step goes to the moving path.
13:E32E   8   8   LDA #$F0
13:E330   8   8   STA $37           ; Replace the already-decremented flash counter with 240.
13:E332   8   8   LDA $36
13:E334   8   8   BEQ $13:E33A      ; Leave the previous timer alone for zero charge.
13:E336   8   8   LDA #$0A
13:E338   8   8   STA $39           ; With positive charge replace 30 by ten.
13:E33A   8   8   LDA $11
13:E33C   8   8   BIT #$40
13:E33E   8   8   BEQ $13:E344
13:E340   8   8   LDA #$FF
13:E342   8   8   BRA $13:E346      ; Facing bit set chooses negative horizontal speed.
```

### 13:E344

Complete setup.

```asm
; Source    M   X   Instruction       Interpretation
13:E344   8   8   LDA #$01
13:E346   8   8   STA $1B           ; Both directions join here. Clear the fraction and set initial upward speed to two.
13:E348   8   8   STZ $1A
13:E34A   8   8   STZ $1C
13:E34C   8   8   LDA #$02
13:E34E   8   8   STA $1D
13:E350   8   8   LDA #$40
13:E352   8   8   STA $1E
13:E354   8   8   STZ $1F
13:E356   8   8   LDA #$04
13:E358   8   8   STA $03           ; Enter step 4 and return without movement or palette request.
13:E35A   8   8   RTS
```

### 13:E35B

Recoil update, including the third supplied caller.

```asm
; Source    M   X   Instruction       Interpretation
13:E35B   8   8   LDA $36
13:E35D   8   8   BEQ $13:E369      ; Already at zero, skip both decrements but still invoke the pair every moving update.
13:E35F   8   8   DEC $39
13:E361   8   8   BNE $13:E36C      ; With charge remaining, a nonexpired timer skips the loader only.
13:E363   8   8   LDA #$0A
13:E365   8   8   STA $39           ; Reload ten before consuming a level, including the transition to zero.
13:E367   8   8   DEC $36
13:E369   8   8   JSR $E3BF         ; Refresh using the current level, then continue unconditionally.
13:E36C   8   8   JSL $02D6F8       ; Motion and terrain resolution run whether or not the loader ran.
13:E370   8   8   JSL $04C0F7
13:E374   8   8   LDA $2B
13:E376   8   8   BIT #$03
13:E378   8   8   BEQ $13:E37E      ; Side bits stop X speed.
13:E37A   8   8   STZ $1A
13:E37C   8   8   STZ $1B
13:E37E   8   8   BIT #$04
13:E380   8   8   BEQ $13:E38C      ; A floor can end recoil before all charge is spent.
13:E382   8   8   LDA #$5A
13:E384   8   8   STA $37           ; On landing set flash time 90, action 4 and step zero.
13:E386   8   8   LDA #$04
13:E388   8   8   STA $02
13:E38A   8   8   STZ $03
13:E38C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `XSharp.Bosses.X3/Controllers/NeonTigerControl.cs`
- `XSharp.Bosses.X3/NeonTigerPalette.cs`
- `XSharp.Bosses.X3/NeonTiger.cs`
- `XSharp.Tests/X3NeonTigerControlTests.cs`

## Open questions

- The paired requests are established from command headers, pointer words and CPU control flow using the ordinary data bank $06. No palette payload is included. Prior buffer contents and the ordering of other writers can affect what appears.
- The ROM's pulse selector also runs during the initial level-zero interval. The host's positive-level test excludes that case. A visible difference would require checking the two slots in use then and aligning the host tick with $09CB. No runtime comparison was performed.
