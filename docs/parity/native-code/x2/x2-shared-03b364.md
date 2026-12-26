# X2 — Morph Moth snapshots angle once and queues six strips together

Entry `$03:B364` at file offset `$01B364` in the unheadered image. The 155-byte MorphMoth.Rotate symbol already records the entry and digest. This review follows the four near calls and the associated output records. With D at the type 3 $3B cocoon, DBR $06 and A/X/Y eight bits wide, +$37 selects one of six strips. Only zero snapshots the swing angle. Each call reloads the current pose and scale, submits program three, copies $C0 bytes and then increments the strip index. Equality with six or nonzero +$0D queues the whole six-row group, clearing both bytes. The separate link projection uses the live angle. Script cadence is selected by each caller.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cocoon D | +$01 | 3 | Lifetime, action and substate. Fill finishes by selecting lifetime two with the other offsets zero. | `03:AA8D`, `03:AA98`, `03:ABA4`, `03:ABA6`, `03:ABA8` |
| Cocoon D | +$0D | 1 | Nonzero forces publication immediately after this copy, even before strip five. | `03:AB2D`, `03:B3EA`, `03:B3EC`, `03:B3FC` |
| Cocoon D | +$17 | 1 | Pose and pending flag consumed by $08:CA5C each visit. | `03:B371` |
| Cocoon D | +$27 | 1 | Gauge HP during the introduction. A fill visit increments unless already $20. | `03:AB83`, `03:AB85`, `03:AB8A` |
| Cocoon D | +$31 | 2 | Near pointer to the relative pose table at $05:A4D9. | `03:AB00`, `03:B371` |
| Cocoon D | +$34 | 1 | Descent countdown initialized to 96, then a two-visit gauge timer. | `03:AB33`, `03:AB7F`, `03:AB8E` |
| Cocoon D | +$37 | 1 | Strip byte. The reset allows the combat script to advance. Several action entries can restart the group. | `03:AB2B`, `03:AC36`, `03:AD24`, `03:AE68`, `03:B547`, `03:B364`, `03:B3E8`, `03:B3FA`, `03:ABE2` |
| Cocoon D | +$3A | 2 | Held angle. Strip zero copies the word from $1F53. The high byte alone controls the submitted angle. | `03:AB16`, `03:AC30`, `03:B0A2`, `03:B36D`, `03:B391` |
| Cocoon D | +$3E | 2 | Live scale word used for both axes. | `03:AB1B`, `03:B3BE` |
| Low WRAM | $1F53 | 2 | Swing angle, also sampled by the separate link projection. | `03:AB13`, `03:AC2D`, `03:B0A2`, `03:B36A`, `03:B401` |
| Low WRAM | $0000 | 2 | Temporary unsigned high angle byte as a word. The queue builder reuses this scratch for the destination. | `03:B396`, `03:B39D`, `08:E314`, `08:E319` |
| Low WRAM | $00A4 | 1 | Cursor in bytes. Six records consume $30 modulo 256 without a local capacity test. | `08:E30F`, `08:E397` |
| Low WRAM | $0500 + Y | 8 | Queue record. $80, destination word $7000+i*$100, size $00C0 and source $7F:C040+i*$C0. Six records add $24 to $1F38 through the common loop. | `03:B3F6`, `08:E319`, `08:E31C`, `08:E38A`, `08:E38F` |
| Bank $06 | $D35A | 6 | Starting rows of the six strips. | `03:B3CF` |
| Bank $06 | $B218 | 48 | Six records of eight bytes. Source word, destination word, size minus one and two unused bytes per record. | `08:E3A5`, `08:E3A9`, `08:E3AC` |
| Bank $06 | $B180 | 8 | Count six, three-byte source, size $C0, source stride $C0. | `08:E303`, `08:E31C`, `08:E322`, `08:E334` |
| Bank $7F | $C040 | 1152 | Six adjacent strips. A forced early queue can reference parts left over from another update. | `08:E3A9`, `08:E3B0`, `08:E322` |
| Cx4 window | $7F80 | 15 | Five zero-extended three-byte parameters. Angle, two pivot coordinates, width and height. | `03:B377`, `03:B385`, `03:B3A3`, `03:B3AA`, `03:B3AF`, `03:B3B4`, `03:B3B9` |
| Cx4 window | $7F8F | 6 | Two zero-extended scale values. | `03:B37A`, `03:B37D`, `03:B3C0`, `03:B3C3` |
| Cx4 window | $7F95 | 3 | Starting row, height eight, zero. | `03:B380`, `03:B3CA`, `03:B3D2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AA92` | `98 AA` | `03` | `03:AA98` | `03:AA8F` | Introduction, including descent and gauge fill. |
| `03:AA94` | `B4 AB` | `03` | `03:ABB4` | `03:AA8F` | Combat, with conditional advancement. |
| `03:AA96` | `2A B0` | `03` | `03:B02A` | `03:AA8F` | Change, with unconditional advancement on the reviewed tail. |
| `03:AA9D` | `A5 AA` | `03` | `03:AAA5` | `03:AA9A` | Opening. |
| `03:AA9F` | `DD AA` | `03` | `03:AADD` | `03:AA9A` | Cocoon setup. |
| `03:AAA1` | `3D AB` | `03` | `03:AB3D` | `03:AA9A` | Descent. |
| `03:AAA3` | `7F AB` | `03` | `03:AB7F` | `03:AA9A` | Gauge fill. |
| `03:AAFE` | `D9 A4` | `05` | `05:A4D9` | `03:AAFD` | Use the ten-pose relative directory in bank $05. |
| `03:B3D0` | `5A D3` | `06` | `06:D35A` | `03:B3CF` | Six strip starts in DBR $06. |
| `08:E3A6` | `A0 B1` | `06` | `06:B1A0` | `08:E3A5` | Output-record directory. Byte displacement $78 reaches $06:B218. |
| `06:B218` | `00 60` | `00` | `00:6000` | `08:E3A5` | Strip 0 source in the Cx4 window. |
| `06:B21A` | `40 C0` | `7F` | `7F:C040` | `08:E3A9` | Strip 0 destination inside the contiguous work buffer. |
| `06:B220` | `C0 60` | `00` | `00:60C0` | `08:E3A5` | Strip 1 source in the Cx4 window. |
| `06:B222` | `00 C1` | `7F` | `7F:C100` | `08:E3A9` | Strip 1 destination inside the contiguous work buffer. |
| `06:B228` | `80 61` | `00` | `00:6180` | `08:E3A5` | Strip 2 source in the Cx4 window. |
| `06:B22A` | `C0 C1` | `7F` | `7F:C1C0` | `08:E3A9` | Strip 2 destination inside the contiguous work buffer. |
| `06:B230` | `40 62` | `00` | `00:6240` | `08:E3A5` | Strip 3 source in the Cx4 window. |
| `06:B232` | `80 C2` | `7F` | `7F:C280` | `08:E3A9` | Strip 3 destination inside the contiguous work buffer. |
| `06:B238` | `00 63` | `00` | `00:6300` | `08:E3A5` | Strip 4 source in the Cx4 window. |
| `06:B23A` | `40 C3` | `7F` | `7F:C340` | `08:E3A9` | Strip 4 destination inside the contiguous work buffer. |
| `06:B240` | `C0 63` | `00` | `00:63C0` | `08:E3A5` | Strip 5 source in the Cx4 window. |
| `06:B242` | `00 C4` | `7F` | `7F:C400` | `08:E3A9` | Strip 5 destination inside the contiguous work buffer. |
| `08:E31D` | `50 B1` | `06` | `06:B150` | `08:E31C` | Template directory in DBR $06. |
| `06:B181` | `40 C0 7F` | encoded | `7F:C040` | `08:E322` | Three-byte initial transfer source for the six-strip group. |
| `03:AB24` | `90 C6 08` | encoded | `08:C690` | `03:AB23` | Select script zero. |
| `03:AB36` | `83 B4` | `03` | `03:B483` | `03:AB35` | Clear the table of linked records. |
| `03:AB76` | `64 B3` | `03` | `03:B364` | `03:AB75` | Render one strip. |
| `03:AB79` | `FF B3` | `03` | `03:B3FF` | `03:AB78` | Project the live angle for the following linked actors. |
| `03:AB7C` | `59 D8 00` | encoded | `00:D859` | `03:AB7B` | Tail-dispatch to display without advancing the script. |
| `03:AB93` | `1E 85 00` | encoded | `00:851E` | `03:AB92` | Submit command $15 on an increment. |
| `03:AB9B` | `57 84 00` | encoded | `00:8457` | `03:AB9A` | Submit request $1A. |
| `03:AB9F` | `02 DD 08` | encoded | `08:DD02` | `03:AB9E` | Issue the player action request. |
| `03:ABAB` | `64 B3` | `03` | `03:B364` | `03:ABAA` | Fourth site beyond the descent, combat and transformation tails. |
| `03:ABAE` | `FF B3` | `03` | `03:B3FF` | `03:ABAD` | Project the live angle. |
| `03:ABB1` | `59 D8 00` | encoded | `00:D859` | `03:ABB0` | Go to display without advancing the script. |
| `03:ABD9` | `64 B3` | `03` | `03:B364` | `03:ABD8` | Process one strip. |
| `03:ABDC` | `FF B3` | `03` | `03:B3FF` | `03:ABDB` | The next service resamples the angle independently. |
| `03:ABDF` | `52 D7 08` | encoded | `08:D752` | `03:ABDE` | Offer player contact before testing the completed group. |
| `03:ABE7` | `73 C6 08` | encoded | `08:C673` | `03:ABE6` | Advance on zero, including a forced early group if zero survives. |
| `03:ABEB` | `59 D8 00` | encoded | `00:D859` | `03:ABEA` | Both branches continue to display. |
| `03:B047` | `64 B3` | `03` | `03:B364` | `03:B046` | Process one strip. |
| `03:B04A` | `73 C6 08` | encoded | `08:C673` | `03:B049` | Advance on every visit that reaches this tail. |
| `03:B04E` | `59 D8 00` | encoded | `00:D859` | `03:B04D` | Tail-dispatch to display. |
| `03:B53E` | `1E 85 00` | encoded | `00:851E` | `03:B53D` | Issue command $5F. |
| `03:B544` | `90 C6 08` | encoded | `08:C690` | `03:B543` | Select script one. |
| `03:B372` | `5C CA 08` | encoded | `08:CA5C` | `03:B371` | Upload the current pose again through the bank-$05 list, even if its pending flag is already clear. |
| `03:B3DC` | `80 26 7E` | encoded | `7E:2680` | `03:B3DB` | Submit program three, X=1, Y=0 to the copied Cx4 entry. |
| `03:B3E5` | `9B E3 08` | encoded | `08:E39B` | `03:B3E4` | Copy one $C0-byte result from bank zero into bank $7F. |
| `03:B3F7` | `03 E3 08` | encoded | `08:E303` | `03:B3F6` | Append all six transfer requests. No immediate VRAM write. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AA8D

The cocoon lifetime table selects three separate callers or caller groups.

```asm
; Source    M   X   Instruction       Interpretation
03:AA8D   8   8   LDX $01           ; The lifetime byte is already a byte offset.
03:AA8F   8   8   JMP ($AA92,X)     ; Select introduction, active combat or change.
```

### 03:AA98

Introduction phase table.

```asm
; Source    M   X   Instruction       Interpretation
03:AA98   8   8   LDX $02
03:AA9A   8   8   JMP ($AA9D,X)     ; The fill phase has a separate call at $03:ABAA.
```

### 03:AAFB

Setup before the first strip, within $03:AADD.

```asm
; Source    M   X   Instruction       Interpretation
03:AAFB   8   8   REP #$20
03:AAFD  16   8   LDA #$A4D9        ; Use the ten-pose relative directory in bank $05.
03:AB00  16   8   STA $31           ; Store the base at +$31.
03:AB02  16   8   LDA #$D300
03:AB05  16   8   STA $20
03:AB07  16   8   STZ $1A
03:AB09  16   8   LDA #$FF00
03:AB0C  16   8   STA $1C           ; Signed speed $FF00 moves down one pixel.
03:AB0E  16   8   STZ $38
03:AB10  16   8   LDA #$8000
03:AB13  16   8   STA $1F53         ; Initialize the live angle to $8000.
03:AB16  16   8   STA $3A           ; Initialize the held angle to match.
03:AB18  16   8   LDA #$1000
03:AB1B  16   8   STA $3E           ; Both scale registers will receive $1000.
03:AB1D  16   8   SEP #$20
03:AB1F   8   8   LDA #$00
03:AB21   8   8   STA $3C
03:AB23   8   8   JSL $08C690       ; Select script zero.
03:AB27   8   8   STZ $35
03:AB29   8   8   STZ $0C
03:AB2B   8   8   STZ $37           ; Start with strip zero.
03:AB2D   8   8   STZ $0D           ; Disable the early queue path.
03:AB2F   8   8   STZ $36
03:AB31   8   8   LDA #$60
03:AB33   8   8   STA $34           ; Prepare 96 movement visits.
03:AB35   8   8   JSR $B483         ; Clear the table of linked records.
03:AB38   8   8   LDA #$04
03:AB3A   8   8   STA $02           ; Offset four descends.
03:AB3C   8   8   RTL
```

### 03:AB75

Descent continuation in x2-pool-f653-2d, also taken on the change to fill.

```asm
; Source    M   X   Instruction       Interpretation
03:AB75   8   8   JSR $B364         ; Render one strip.
03:AB78   8   8   JSR $B3FF         ; Project the live angle for the following linked actors.
03:AB7B   8   8   JML $00D859       ; Tail-dispatch to display without advancing the script.
```

### 03:AB7F

Gauge fill counts the low timer before testing HP.

```asm
; Source    M   X   Instruction       Interpretation
03:AB7F   8   8   DEC $34           ; The handoff to fill at $03:AB4B starts this at two.
03:AB81   8   8   BNE $03:ABAA      ; A wait visit still submits a strip.
03:AB83   8   8   LDA $27
03:AB85   8   8   CMP #$20
03:AB87   8   8   BEQ $03:AB98      ; Exact HP $20 takes the release path on timer expiry.
03:AB89   8   8   INC A
03:AB8A   8   8   STA $27           ; Otherwise add one HP.
03:AB8C   8   8   LDA #$02
03:AB8E   8   8   STA $34           ; Wait two more visits before the next HP test.
03:AB90   8   8   LDA #$15
03:AB92   8   8   JSL $00851E       ; Submit command $15 on an increment.
03:AB96   8   8   BRA $03:ABAA      ; Continue to the shared fill tail.
```

### 03:AB98

The last fill update still takes the same strip path.

```asm
; Source    M   X   Instruction       Interpretation
03:AB98   8   8   LDA #$1A
03:AB9A   8   8   JSL $008457       ; Submit request $1A.
03:AB9E   8   8   JSL $08DD02       ; Issue the player action request.
03:ABA2   8   8   LDA #$02
03:ABA4   8   8   STA $01           ; Select active lifetime two.
03:ABA6   8   8   STZ $02
03:ABA8   8   8   STZ $03           ; Clear both local offsets before continuing.
03:ABAA   8   8   JSR $B364         ; Fourth site beyond the descent, combat and transformation tails.
03:ABAD   8   8   JSR $B3FF         ; Project the live angle.
03:ABB0   8   8   JML $00D859       ; Go to display without advancing the script.
```

### 03:ABD8

Active combat tail after the HP, scale and weapon checks traced in x2-pool-fa37-22.

```asm
; Source    M   X   Instruction       Interpretation
03:ABD8   8   8   JSR $B364         ; Process one strip.
03:ABDB   8   8   JSR $B3FF         ; The next service resamples the angle independently.
03:ABDE   8   8   JSL $08D752       ; Offer player contact before testing the completed group.
03:ABE2   8   8   LDA $37           ; Check the index after all three services.
03:ABE4   8   8   BNE $03:ABEA      ; A nonzero index skips the pose advance.
03:ABE6   8   8   JSL $08C673       ; Advance on zero, including a forced early group if zero survives.
03:ABEA   8   8   JML $00D859       ; Both branches continue to display.
```

### 03:B046

The transform tail in x2-morph-moth has no corresponding test.

```asm
; Source    M   X   Instruction       Interpretation
03:B046   8   8   JSR $B364         ; Process one strip.
03:B049   8   8   JSL $08C673       ; Advance on every visit that reaches this tail.
03:B04D   8   8   JML $00D859       ; Tail-dispatch to display.
```

### 03:AC26

Swing reset.

```asm
; Source    M   X   Instruction       Interpretation
03:AC26   8   8   REP #$20
03:AC28  16   8   STZ $38
03:AC2A  16   8   LDA #$8000
03:AC2D  16   8   STA $1F53         ; Reset the live angle.
03:AC30  16   8   STA $3A           ; Replace the held angle as well.
03:AC32  16   8   SEP #$20
03:AC34   8   8   STZ $3D
03:AC36   8   8   STZ $37           ; Restart at strip zero.
```

### 03:AD24

Alignment reset.

```asm
; Source    M   X   Instruction       Interpretation
03:AD24   8   8   STZ $37           ; Discard the current strip index before requesting a pose.
03:AD26   8   8   STZ $36
```

### 03:AE61

Catch reset.

```asm
; Source    M   X   Instruction       Interpretation
03:AE61   8   8   STZ $1F55
03:AE64   8   8   LDA #$16
03:AE66   8   8   STA $28
03:AE68   8   8   STZ $37           ; Rearm strip zero and clear the local timer.
03:AE6A   8   8   STZ $34
03:AE6C   8   8   LDA #$02
03:AE6E   8   8   STA $03
```

### 03:B53B

Burn setup.

```asm
; Source    M   X   Instruction       Interpretation
03:B53B   8   8   LDA #$5F
03:B53D   8   8   JSL $00851E       ; Issue command $5F.
03:B541   8   8   LDA #$01
03:B543   8   8   JSL $08C690       ; Select script one.
03:B547   8   8   STZ $37           ; Restart at strip zero.
03:B549   8   8   LDA #$02
03:B54B   8   8   STA $0C
03:B54D   8   8   RTS
```

### 03:B09A

Transform setup can replace the held angle independently of the normal strip-zero snapshot.

```asm
; Source    M   X   Instruction       Interpretation
03:B09A   8   8   REP #$20
03:B09C  16   8   LDA #$8000
03:B09F  16   8   STA $1F53         ; Store $8000 as the live angle.
03:B0A2  16   8   STA $3A           ; Store it in the held angle too.
03:B0A4  16   8   STA $38
03:B0A6  16   8   SEP #$20
```

### 03:B364

Strip selection in MorphMoth.Rotate.

```asm
; Source    M   X   Instruction       Interpretation
03:B364   8   8   LDA $37           ; Test the current byte before incrementing it.
03:B366   8   8   BNE $03:B36F      ; A nonzero strip skips the word copy and reaches SEP in byte mode.
03:B368   8   8   REP #$20
03:B36A  16   8   LDA $1F53         ; Read the entire live angle on strip zero only.
03:B36D  16   8   STA $3A           ; Snapshot both bytes. Only +$3B contributes to this command.
```

### 03:B36F

The zero path arrives with word A and the other path with byte A. SEP is the first common instruction.

```asm
; Source    M   X   Instruction       Interpretation
03:B36F  16   8   SEP #$30          ; Normalize all widths.
03:B371   8   8   JSL $08CA5C       ; Upload the current pose again through the bank-$05 list, even if its pending flag is already clear.
03:B375   8   8   SEP #$20
03:B377   8   8   STZ $7F82         ; Zero-extend the angle and the two scale words. Also clear the high strip-control byte.
03:B37A   8   8   STZ $7F91
03:B37D   8   8   STZ $7F94
03:B380   8   8   STZ $7F97
03:B383   8   8   REP #$20
03:B385  16   8   STZ $7F84         ; Zero the upper two bytes of the next four argument slots.
03:B388  16   8   STZ $7F87
03:B38B  16   8   STZ $7F8A
03:B38E  16   8   STZ $7F8D
03:B391  16   8   LDA $3B           ; Read +$3B and the adjacent selector byte.
03:B393  16   8   AND #$00FF        ; Discard the selector.
03:B396  16   8   STA $0000         ; Use absolute low-WRAM scratch, independent of D.
03:B399  16   8   LDA #$0080
03:B39C  16   8   SEC               ; Subtract without a borrow.
03:B39D  16   8   SBC $0000
03:B3A0  16   8   AND #$01FF        ; Wrap 128 minus the held high byte modulo 512.
03:B3A3  16   8   STA $7F80         ; Write the angle low word.
03:B3A6  16   8   SEP #$20
03:B3A8   8   8   LDA #$19
03:B3AA   8   8   STA $7F83         ; Pivot X is 25.
03:B3AD   8   8   LDA #$18
03:B3AF   8   8   STA $7F86         ; Pivot Y is 24.
03:B3B2   8   8   LDA #$30
03:B3B4   8   8   STA $7F89         ; Width 48.
03:B3B7   8   8   LDA #$30
03:B3B9   8   8   STA $7F8C         ; Height 48.
03:B3BC   8   8   REP #$20
03:B3BE  16   8   LDA $3E           ; The current scale is read on every strip.
03:B3C0  16   8   STA $7F8F         ; Both scale registers get the same word.
03:B3C3  16   8   STA $7F92
03:B3C6  16   8   SEP #$20
03:B3C8   8   8   LDA #$08
03:B3CA   8   8   STA $7F96         ; Eight rows per strip.
03:B3CD   8   8   LDX $37           ; Use the old index without a range test.
03:B3CF   8   8   LDA $D35A,X       ; Read offsets 0, 8, 16, 24, 32, 40 under DBR $06.
03:B3D2   8   8   STA $7F95         ; Set the strip start.
03:B3D5   8   8   LDA #$03
03:B3D7   8   8   LDX #$01
03:B3D9   8   8   LDY #$00
03:B3DB   8   8   JSL $7E2680       ; Submit program three, X=1, Y=0 to the copied Cx4 entry.
03:B3DF   8   8   LDA $37
03:B3E1   8   8   CLC
03:B3E2   8   8   ADC #$0F          ; Select an output record from $0F through $14.
03:B3E4   8   8   JSL $08E39B       ; Copy one $C0-byte result from bank zero into bank $7F.
03:B3E8   8   8   INC $37           ; Advance the index only after the copy.
03:B3EA   8   8   LDA $0D
03:B3EC   8   8   BNE $03:B3F4      ; A nonzero override publishes the whole group immediately.
03:B3EE   8   8   LDA $37
03:B3F0   8   8   CMP #$06          ; Equality with six is required without an override.
03:B3F2   8   8   BNE $03:B3FE      ; Return with M/X=8/8, A low equal to the next index and N/Z/C from CMP.
03:B3F4   8   8   LDX #$30          ; Template displacement $30 maps to $06:B180.
03:B3F6   8   8   JSL $08E303       ; Append all six transfer requests. No immediate VRAM write.
03:B3FA   8   8   STZ $37           ; Reset the index after the queue has been written.
03:B3FC   8   8   STZ $0D           ; Clear the override as well.
03:B3FE   8   8   RTS               ; Return by RTS with DBR $06 and D intact. The publish path retains Z from the queue loop.
```

### 03:B3FF

Contrast with the following link calculation in x2-pool-f653-2d.

```asm
; Source    M   X   Instruction       Interpretation
03:B3FF   8   8   REP #$20
03:B401  16   8   LDA $1F53         ; Read the current word, independent of +$3A.
03:B404  16   8   XBA
03:B405  16   8   AND #$00FF        ; Use its high byte directly.
03:B408  16   8   STA $7F80         ; Replace the angle register before the separate projection command.
```

### 08:E39B

Same block mover as x2-service-07bdc6, here using six consecutive $C0-byte records.

```asm
; Source    M   X   Instruction       Interpretation
08:E39B   8   8   PHB               ; Save the template bank $06.
08:E39C   8   8   REP #$30
08:E39E  16  16   AND #$00FF        ; Keep only the selector byte.
08:E3A1  16  16   ASL A
08:E3A2  16  16   ASL A
08:E3A3  16  16   ASL A
08:E3A4  16  16   TAX               ; X becomes eight times the selector.
08:E3A5  16  16   LDA $B1A0,X       ; Source in bank zero, beginning at $6000.
08:E3A8  16  16   PHA
08:E3A9  16  16   LDY $B1A2,X       ; Destination in bank $7F, beginning at $C040.
08:E3AC  16  16   LDA $B1A4,X       ; Length minus one is $00BF for each strip.
08:E3AF  16  16   PLX               ; X now holds the source offset.
08:E3B0  16  16   MVN $00,$7F       ; Copy 192 bytes, changing DBR to $7F.
08:E3B3  16  16   SEP #$30
08:E3B5   8   8   PLB               ; Restore DBR $06 after narrowing A, X and Y.
08:E3B6   8   8   RTL
```

### 08:E303

Queue template reads for X=$30. The full generic loop is in x2-service-07bdc6.

```asm
; Source    M   X   Instruction       Interpretation
08:E303   8   8   LDA $B156,X       ; Read the source stride $00C0, separate from the destination increment.
08:E306   8   8   STA $0006
08:E309   8   8   LDA $B157,X
08:E30C   8   8   STA $0007
08:E30F   8   8   LDY $00A4         ; Start at the low byte of the existing queue cursor.
08:E312   8   8   LDA #$00
08:E314   8   8   STA $0000
08:E317   8   8   LDA #$70
08:E319   8   8   STA $0001         ; First destination is VRAM word $7000.
08:E31C   8   8   LDA $B150,X       ; The entry at $06:B180 requests six rows.
08:E31F   8   8   STA $0002
08:E322   8   8   LDA $B151,X       ; Copy the initial source $7F:C040 to absolute $10..12.
08:E325   8   8   STA $0010
08:E328   8   8   LDA $B152,X
08:E32B   8   8   STA $0011
08:E32E   8   8   LDA $B153,X
08:E331   8   8   STA $0012
08:E334   8   8   LDA $B154,X       ; Each transfer length is $00C0.
08:E337   8   8   STA $0004
08:E33A   8   8   LDA $B155,X
08:E33D   8   8   STA $0005
```

### 08:E38A

Queue cursor and final flags after the source word update.

```asm
; Source    M   X   Instruction       Interpretation
08:E38A   8   8   INC $0001         ; Increment the high destination byte for each record.
08:E38D   8   8   TYA
08:E38E   8   8   CLC
08:E38F   8   8   ADC #$08          ; Advance the queue cursor modulo 256.
08:E391   8   8   TAY
08:E392   8   8   DEC $0002         ; The last decrement leaves Z set. Neither STY nor the two STZs in the caller change it.
08:E395   8   8   BNE $08:E34F
08:E397   8   8   STY $00A4         ; Publish old cursor plus 48.
08:E39A   8   8   RTL
```

## Sources

- `MegaEDXCore/Research/mmx2-morph-moth.json`
- `docs/bosses/review/morph-moth/Art.md`
- `docs/bosses/review/morph-moth/Timing.md`
- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-pool-f653-2d.md`
- `docs/parity/native-code/x2/x2-pool-fa37-22.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/native_notes/x2-shared-08ca5c.json`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- Regression with +$37=0 and $1F53=$8123 yields $01FF at $7F80. Change the live angle and +$3E on the next five calls. The angle stays $01FF while both scale words follow the current input. Only the sixth call appends six records. In a separate fixture set +$0D=1 at index two. One strip is copied before all six records are appended, potentially referencing older bytes. Both the initial clear and the conditional clear are verified. A nonzero producer of +$0D in actual play remains unidentified.
- MorphMothControl.NextSlice wraps every six visits and the ordinary combat branch emits AdvanceScript on zero. MorphMoth.cs applies rotation directly from Control.Angle each update. The reviewed transform uses the high byte of the held angle while $03:B3FF uses the live angle. Check mid-group swing motion and the change of phase before changing the engine. No match of hardware sampling, rendered orientation or queue visibility is inferred.
- The tests read the existing symbol digest, use synthetic Cx4 result bytes and exercise the actual MVN and queue loop. A fresh capture should record $1F53, +$3A, +$37, +$0D, +$3E, $A4 and the timing of queue consumption. The six-record template at $06:B180 advances source by $C0, unlike the $100 stride at $06:B158 in x2-service-07bdc6.
