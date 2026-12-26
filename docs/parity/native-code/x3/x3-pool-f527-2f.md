# X3 — Press Disposer water effects and the projectile owner link

For X3 USA, $80:F527 selector $2F is a short record created dynamically from Press Disposer projectile $1B. No direct family-one placement was found. Two callers pass zero for a falling cargo effect and one for the rising flood effect. The child snapshots X and the parent slot address. Mode zero waits for sequence bit seven. Mode one tracks the camera-relative surface using the shared scroll word, then retires on the flood-complete byte. A missing owner exits before the common tick, but a mode-local retirement still reaches the tick and submission calls on that dispatch. The native logic separates the forty-slot effect pool from the eight-slot projectile pool. XSharp's PressDisposerShot computes the same 200-to-176 surface progression on its flood object and kills cargo on the Flooded check. Its inspected switch has no equivalent $2F request at the cargo height gate.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Short effect $2F direct page, stride $20 | +$00 | 1 | Activation byte and alternate-pass sign. | `08:D2FF`, `80:DB0F`, `80:DB34`, `02:D92A` |
| Short effect $2F direct page, stride $20 | +$01 | 1 | Outer state offsets zero initialize, two active, four release. No transition to four occurs in the two mode handlers. | `02:FDF3`, `02:FE0B`, `02:D92A` |
| Short effect $2F direct page, stride $20 | +$02 | 1 | Mode dispatch offset, twice the subtype. | `02:FE10`, `02:FE25`, `02:D92C` |
| Short effect $2F direct page, stride $20 | +$05 | 2 | Integer X at allocation. Parent X for zero, parent X minus four for one. | `08:D32E`, `02:D639` |
| Short effect $2F direct page, stride $20 | +$08 | 2 | Y initially camera top plus 176. Only subtype one recomputes it during motion. | `08:D339`, `02:FE5D`, `02:D648` |
| Short effect $2F direct page, stride $20 | +$0A | 1 | Effect pool ID $2F. | `08:D304`, `80:DB17`, `80:DB3E` |
| Short effect $2F direct page, stride $20 | +$0B | 1 | Raw subtype zero or one from the caller's Y register. | `08:D317`, `02:FE0D` |
| Short effect $2F direct page, stride $20 | +$0E | 1 | Per-pass marker. Visible local retirement can reach the $81 write after the release clear. | `80:DB15`, `80:DB47`, `02:D92E`, `02:D65F` |
| Short effect $2F direct page, stride $20 | +$0F | 1 | Bit seven triggers local retirement in cargo mode. | `02:FE3C`, `02:D92E` |
| Short effect $2F direct page, stride $20 | +$11 | 1 | Fixed flags $3B. | `08:D313` |
| Short effect $2F direct page, stride $20 | +$12 | 1 | Submission selector two. | `02:FE01`, `02:D663` |
| Short effect $2F direct page, stride $20 | +$13 | 1 | Sequence timer decremented in the common tick. | `04:B94E`, `02:FE2A` |
| Short effect $2F direct page, stride $20 | +$16 | 1 | Copied parent group byte. | `08:D30E` |
| Short effect $2F direct page, stride $20 | +$18 | 1 | Copied parent key. | `08:D309` |
| Short effect $2F direct page, stride $20 | +$1C | 2 | Parent direct-page address used with X16. No owner ID comparison precedes the active mode call. | `08:D33D`, `02:FE15`, `02:FE17`, `02:FE1C` |
| Short effect $2F direct page, stride $20 | +$1F | 1 | Sequence parameter from the two-entry byte table. | `08:D31D`, `02:FE03` |
| Ordinary data bank $06 | $D4C1 | 2 | Two sequence selectors indexed by raw subtype, $12 and $13. | `08:D31A` |
| Ordinary data bank $06 | $D4C3 | 4 | Two unsigned X offsets, zero and four, read at twice the subtype. | `08:D326`, `08:D32B` |
| Press Disposer projectile $1B direct page, stride $40 | +$01 | 1 | Parent state. Four causes the linked effect to retire. | `08:CEFD`, `08:CF11`, `08:D053`, `08:D108`, `02:FE1C` |
| Press Disposer projectile $1B direct page, stride $40 | +$02 | 1 | Active cargo offset two or flood offset four. | `08:CF77`, `08:CFB4`, `08:D049` |
| Press Disposer projectile $1B direct page, stride $40 | +$03 | 1 | Inner substate. Flood visits zero, two, four and six. | `08:CF13`, `08:D0EC`, `08:D1C0`, `08:D1EE`, `08:D212`, `08:D244` |
| Press Disposer projectile $1B direct page, stride $40 | +$05 | 2 | Parent X captured by the child at creation. | `08:D328`, `08:D22C` |
| Press Disposer projectile $1B direct page, stride $40 | +$08 | 2 | Cargo tests its low byte before collision while flood later replaces the word. | `08:D44A`, `08:D235` |
| Press Disposer projectile $1B direct page, stride $40 | +$0B | 1 | Initial raw parameter from the encounter, two for cargo or four for flood. | `13:CD82`, `13:CE36`, `08:CF1F` |
| Press Disposer projectile $1B direct page, stride $40 | +$0F | 1 | Parent sequence flag, distinct from the child's own flag. | `08:D1D6`, `08:D215` |
| Press Disposer projectile $1B direct page, stride $40 | +$34 | 1 | Pour timer initialized to 96 independently of short-effect availability. | `08:D1E2`, `08:D206` |
| Press Disposer projectile $1B direct page, stride $40 | +$3E | 2 | Spawner address written by the encounter. The effect links to the projectile, not this original caller. | `13:CD92`, `13:CE48` |
| Shared encounter and camera state | $7FCD97 | 1 | Flood-complete latch. Zero allows subtype one to continue and suppresses the cargo effect. One reverses both conditions. | `13:C710`, `08:D21B`, `08:D442`, `02:FE61`, `13:C967` |
| Shared encounter and camera state | $7FCD98 | 2 | Encounter owner address checked by the parent projectile. | `08:D030` |
| Shared encounter and camera state | $7FCD9A | 2 | Scroll word. The child computes its rise as the current value minus $0138. | `08:CF9B`, `08:D42E`, `08:D438`, `02:FE47` |
| Shared encounter and camera state | $1E60 | 2 | Camera top. The spawn uses plus 176. Subtype one updates to plus 200 minus the scroll change. | `08:D331`, `02:FE52`, `02:D64A` |
| Shared encounter and camera state | $1F29 | 1 | Mode flag selecting the short-record scan. | `80:DA16` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F585` | `90 F6` | `80` | `80:F690` | `80:DB1B` | Short effect $2F at byte offset 5E hex, one word in the program bank. |
| `02:FDF9` | `FF FD` | `02` | `02:FDFF` | `02:FDF5` | Effect lifecycle at byte offset 00 hex, one word in the program bank. |
| `02:FDFB` | `13 FE` | `02` | `02:FE13` | `02:FDF5` | Effect lifecycle at byte offset 02 hex, one word in the program bank. |
| `02:FDFD` | `37 FE` | `02` | `02:FE37` | `02:FDF5` | Effect lifecycle at byte offset 04 hex, one word in the program bank. |
| `02:FE33` | `3C FE` | `02` | `02:FE3C` | `02:FE27` | Cargo or flood effect at byte offset 00 hex, one word in the program bank. |
| `02:FE35` | `45 FE` | `02` | `02:FE45` | `02:FE27` | Cargo or flood effect at byte offset 02 hex, one word in the program bank. |
| `02:D66E` | `A4 D6` | `02` | `02:D6A4` | `02:D669` | Submission list at byte offset 02 hex, one word in the program bank. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Ordinary projectile pass. |
| `80:DA1C` | `2C DB` | `80` | `80:DB2C` | `80:DA1B` | Alternate effect pass. |
| `80:DA21` | `07 DB` | `80` | `80:DB07` | `80:DA20` | Ordinary effect pass. |
| `80:F691` | `F3 FD 02` | encoded | `02:FDF3` | `80:F690` | Short effect $2F bridge. |
| `02:FE06` | `67 B9 04` | encoded | `04:B967` | `02:FE05` | Initialize from the producer-supplied sequence byte. |
| `02:FE2B` | `4A B9 04` | encoded | `04:B94A` | `02:FE2A` | Common sequence tick. |
| `02:FE2F` | `36 D6 02` | encoded | `02:D636` | `02:FE2E` | Common submission gate. |
| `02:FE38` | `28 D9 02` | encoded | `02:D928` | `02:FE37` | Direct retirement. |
| `02:FE41` | `28 D9 02` | encoded | `02:D928` | `02:FE40` | Cargo mode retirement, returning through the common tick. |
| `02:FE68` | `28 D9 02` | encoded | `02:D928` | `02:FE67` | Flood mode retirement, returning through the common tick. |
| `08:D2FA` | `59 D8 02` | encoded | `02:D859` | `08:D2F9` | Allocate a short record. |
| `80:F90E` | `C0 F9` | `80` | `80:F9C0` | `80:DCBD` | Press Disposer projectile $1B at byte offset 36 hex, one word in the program bank. |
| `08:CF03` | `0F CF` | `08` | `08:CF0F` | `08:CEFF` | Projectile state at byte offset 00 hex, one word in the program bank. |
| `08:CF05` | `2A D0` | `08` | `08:D02A` | `08:CEFF` | Projectile state at byte offset 02 hex, one word in the program bank. |
| `08:CF27` | `50 CF` | `08` | `08:CF50` | `08:CF21` | Projectile initialization subtype at byte offset 02 hex, one word in the program bank. |
| `08:CF29` | `7A CF` | `08` | `08:CF7A` | `08:CF21` | Projectile initialization subtype at byte offset 04 hex, one word in the program bank. |
| `08:D05A` | `E0 D0` | `08` | `08:D0E0` | `08:D04B` | Active projectile phase at byte offset 02 hex, one word in the program bank. |
| `08:D05C` | `C0 D1` | `08` | `08:D1C0` | `08:D04B` | Active projectile phase at byte offset 04 hex, one word in the program bank. |
| `08:D111` | `17 D1` | `08` | `08:D117` | `08:D0EE` | Airborne cargo at byte offset 00 hex, one word in the program bank. |
| `08:D1CE` | `D6 D1` | `08` | `08:D1D6` | `08:D1C2` | Flood controller at byte offset 00 hex, one word in the program bank. |
| `08:D1D0` | `FD D1` | `08` | `08:D1FD` | `08:D1C2` | Flood controller at byte offset 02 hex, one word in the program bank. |
| `08:D1D2` | `15 D2` | `08` | `08:D215` | `08:D1C2` | Flood controller at byte offset 04 hex, one word in the program bank. |
| `08:D1D4` | `47 D2` | `08` | `08:D247` | `08:D1C2` | Flood controller at byte offset 06 hex, one word in the program bank. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Projectile dispatcher. |
| `80:F9C1` | `FD CE 08` | encoded | `08:CEFD` | `80:F9C0` | Parent projectile. |
| `08:D11B` | `42 D4` | `08` | `08:D442` | `08:D11A` | Cargo placement gate. |
| `08:D464` | `F7 D2` | `08` | `08:D2F7` | `08:D463` | Cargo request, subtype zero. |
| `08:D1FA` | `F7 D2` | `08` | `08:D2F7` | `08:D1F9` | Flood request, subtype one. |
| `08:D1FE` | `2C D4` | `08` | `08:D42C` | `08:D1FD` | Scroll advance. |
| `13:CD5E` | `DE D8 02` | encoded | `02:D8DE` | `13:CD5D` | Allocate cargo projectile. |
| `13:CE12` | `DE D8 02` | encoded | `02:D8DE` | `13:CE11` | Allocate flood projectile. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Ordinary data-bank setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Normalize both registers.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. The child parameter table at $D4C1 is data in this bank.
```

### 80:D9B1

Projectile pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26         ; Read the projectile mode flag.
80:D9B4   8   8   BEQ $80:D9BB
80:D9B6   8   8   JSR $DC7B         ; Alternate scan.
80:D9B9   8   8   BRA $80:D9BE
```

### 80:D9BB

Ordinary projectile pass before the short effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; A spawned child can initialize later during this same scheduler pass.
```

### 80:DA16

Short-record pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:DA16   8   8   LDX $1F29         ; A nonzero $1F29 requests the alternate scan.
80:DA19   8   8   BEQ $80:DA20
80:DA1B   8   8   JSR $DB2C         ; Alternate scan.
80:DA1E   8   8   BRA $80:DA23
```

### 80:DA20

Ordinary effect scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DA20   8   8   JSR $DB07         ; Visit all active short records.
```

### 80:DB07

Forty $20-byte records at $1818 through $1D17.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818
80:DB0C  16   8   TCD               ; Install the record as direct page.
80:DB0D  16   8   SEP #$30          ; Enter byte mode for the activity test.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip empty slots.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:DB17   8   8   LDA $0A           ; Read selector $2F.
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; The byte offset $5E selects $80:F585.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Advance one stride.
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; Stop before $1D18.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Alternate scan of the same records.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Skip empty slots.
80:DB38   8   8   BPL $80:DB47      ; Positive records do not dispatch. This includes an ordinary newly allocated activity byte of one.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear the marker before dispatching a negative record.
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Same word table and bridge as the ordinary scan.
80:DB45   8   8   BRA $80:DB4F
```

### 80:DB47

Positive activity in the alternate pass can resubmit without running the child.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; No submission without the previous marker bit.
80:DB4B   8   8   JSL $02D636       ; Call the submission service only.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Advance $20 bytes.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Continue below the same limit.
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 80:F690

Effect $2F bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F690   8   8   JSL $02FDF3       ; Long-call bank $02 with M8 and X8 on both dispatch paths.
80:F694   8   8   RTS               ; Return to the short-record pass.
```

### 02:FDF3

Effect lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
02:FDF3   8   8   LDX $01
02:FDF5   8   8   JSR ($FDF9,X)     ; Three words indexed by the raw even state at +$01. State four shares the cleanup target used on parent failure.
02:FDF8   8   8   RTL
```

### 02:FDFF

Initialize without a first-tick submission.

```asm
; Source    M   X   Instruction       Interpretation
02:FDFF   8   8   LDA #$02
02:FE01   8   8   STA $12           ; Set submission index two.
02:FE03   8   8   LDA $1F           ; Use the sequence byte stored by the producer.
02:FE05   8   8   JSL $04B967       ; Initialize the sequence. The helper saves status and restores it before returning.
02:FE09   8   8   LDA #$02
02:FE0B   8   8   STA $01           ; Arm state two for the next dispatch.
02:FE0D   8   8   LDA $0B
02:FE0F   8   8   ASL A             ; Double the subtype to form a byte offset.
02:FE10   8   8   STA $02           ; Save offset zero or two. No local bounds check.
02:FE12   8   8   RTS               ; No owner test or common tick on this initial call.
```

### 02:FE13

Validate the parent first, then update a mode and run the common tail.

```asm
; Source    M   X   Instruction       Interpretation
02:FE13   8   8   REP #$10          ; Use word indexes for the parent pointer.
02:FE15   8  16   LDX $1C           ; Load the saved slot address.
02:FE17   8  16   LDA $0000,X
02:FE1A   8  16   BEQ $02:FE37      ; An inactive parent takes immediate cleanup.
02:FE1C   8  16   LDA $0001,X
02:FE1F   8  16   CMP #$04
02:FE21   8  16   BEQ $02:FE37      ; Parent state four also retires the child. Other nonzero states are not rejected here.
02:FE23   8  16   SEP #$10          ; Restore byte indexes.
02:FE25   8   8   LDX $02
02:FE27   8   8   JSR ($FE33,X)     ; Dispatch by the doubled subtype.
02:FE2A   8   8   JSL $04B94A       ; Both mode handlers return here, even if they already cleared the child slot.
02:FE2E   8   8   JSL $02D636       ; The submission service follows the sequence tick.
02:FE32   8   8   RTS
```

### 02:FE37

Direct retirement path avoids both common calls.

```asm
; Source    M   X   Instruction       Interpretation
02:FE37   8  16   JSL $02D928       ; Parent failure arrives with X16. State four reaches the same encoding with X8. Release leaves index width unchanged.
02:FE3B   8  16   RTS
```

### 02:FE3C

Cargo effect, subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
02:FE3C   8   8   LDA $0F
02:FE3E   8   8   BPL $02:FE44      ; Continue while bit seven of +$0F is clear.
02:FE40   8   8   JSL $02D928       ; Release on the existing terminal flag, before the common sequence tick.
02:FE44   8   8   RTS               ; Return to $02:FE2A even after release.
```

### 02:FE45

Flood effect, subtype one.

```asm
; Source    M   X   Instruction       Interpretation
02:FE45   8   8   REP #$20
02:FE47  16   8   LDA $7FCD9A       ; Read the shared vertical scroll word.
02:FE4B  16   8   SEC
02:FE4C  16   8   SBC #$0138        ; Subtract the baseline $0138.
02:FE4F  16   8   STA $0000         ; Save the difference in absolute scratch, not the child direct page.
02:FE52  16   8   LDA $1E60         ; Use camera top as the world-space origin.
02:FE55  16   8   CLC
02:FE56  16   8   ADC #$00C8        ; Add 200 pixels.
02:FE59  16   8   SEC
02:FE5A  16   8   SBC $0000         ; Subtract the rise accumulated by the parent.
02:FE5D  16   8   STA $08           ; Replace Y every active dispatch. The valid progression is camera top plus 200 down to plus 176.
02:FE5F  16   8   SEP #$20
02:FE61   8   8   LDA $7FCD97       ; Read the flood-complete byte after placing Y.
02:FE65   8   8   BEQ $02:FE6B      ; A zero byte keeps this effect active.
02:FE67   8   8   JSL $02D928       ; A nonzero byte clears the slot, then RTS rejoins the common tail.
02:FE6B   8   8   RTS
```

### 02:D928

Release only clears three words.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear activity and outer state.
02:D92C  16  16   STZ $02           ; Clear the two inner state bytes.
02:D92E  16  16   STZ $0E           ; Clear +$0E and +$0F. The owner word, position and sequence timer are not reset by these stores.
02:D930  16  16   SEP #$20          ; Return with M8. Local mode calls may enter with X8.
02:D932   8  16   RTL
```

### 02:D636

Camera-relative submission test, also reached after local retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Require X relative to camera left in [-32,288).
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Require Y relative to camera top in [-32,256).
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Rejection clears the marker.
02:D65A   8   8   RTL
```

### 02:D65B

Submission test acceptance.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 to +$0E without another live test.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; The child sets this index to two.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; The second program-bank word selects the next routine.
```

### 02:D6A4

Submission index two stores record addresses.

```asm
; Source    M   X   Instruction       Interpretation
02:D6A4   8   8   LDA $00EA
02:D6A7   8   8   CMP #$20
02:D6A9   8   8   BCS $02:D6B8      ; Skip if the list already contains 32 entries.
02:D6AB   8   8   ASL A
02:D6AC   8   8   TAX               ; Double the list index.
02:D6AD   8   8   REP #$20
02:D6AF  16   8   TDC               ; Capture the current direct page.
02:D6B0  16   8   STA $0780,X       ; Append the word address at $0780 plus the offset.
02:D6B3  16   8   SEP #$20
02:D6B5   8   8   INC $00EA         ; Advance the list count.
02:D6B8   8   8   RTL
```

### 04:B94A

Sequence tick entry only.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement the byte timer regardless of the live flag.
04:B950   8   8   BNE $04:B9AF      ; Nonzero goes to the shared restore. The caller did not recheck activity after returning from either mode.
```

### 08:D2F7

Common producer with Y equal to zero or one.

```asm
; Source    M   X   Instruction       Interpretation
08:D2F7   8   8   REP #$10          ; Widen indexes before allocation.
08:D2F9   8  16   JSL $02D859       ; Returns X16, A8, Z set on success. Y is unchanged.
```

### 08:D2FD

Fill the short slot and link to the calling projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:D2FD   8  16   BNE $08:D348      ; Exhaustion skips all child writes and the success-only command.
08:D2FF   8  16   INC $0000,X       ; Activate the slot.
08:D302   8  16   LDA #$2F
08:D304   8  16   STA $000A,X       ; ID $2F belongs to the $F527 pool.
08:D307   8  16   LDA $18
08:D309   8  16   STA $0018,X       ; Copy the parent's +$18 byte.
08:D30C   8  16   LDA $16
08:D30E   8  16   STA $0016,X       ; Copy its +$16 byte.
08:D311   8  16   LDA #$3B
08:D313   8  16   STA $0011,X       ; Set flags $3B.
08:D316   8  16   TYA
08:D317   8  16   STA $000B,X       ; Store Y as the raw subtype.
08:D31A   8  16   LDA $D4C1,Y       ; Select $12 for cargo and $13 for flood in ordinary DBR $06.
08:D31D   8  16   STA $001F,X       ; Store the sequence argument.
08:D320   8  16   REP #$20
08:D322  16  16   TYA
08:D323  16  16   AND #$00FF
08:D326  16  16   ASL A             ; Double the original subtype for a separate word table.
08:D327  16  16   TAY
08:D328  16  16   LDA $05
08:D32A  16  16   SEC
08:D32B  16  16   SBC $D4C3,Y       ; Subtract zero or four from the parent's integer X.
08:D32E  16  16   STA $0005,X       ; Snapshot X. The child never follows later parent X changes.
08:D331  16  16   LDA $001E60
08:D335  16  16   CLC
08:D336  16  16   ADC #$00B0
08:D339  16  16   STA $0008,X       ; Seed Y at camera top plus 176 in either mode.
08:D33C  16  16   TDC               ; Read the caller's direct-page address.
08:D33D  16  16   STA $001C,X       ; Save it in the child at +$1C.
08:D340  16  16   SEP #$30          ; Restore both byte widths.
08:D342   8   8   LDA #$42
08:D344   8   8   JSL $01802B       ; Submit the command for a successful request.
08:D348   8   8   SEP #$10          ; Failure joins here with X16 and restores X8.
08:D34A   8   8   RTS
```

### 02:D859

First-free scan for short effects.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X       ; Test the first word of the record.
02:D861  16  16   BEQ $02:D8C1      ; Branch to the common zero-result exit.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Stride $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; End is exclusive.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; No free slot returns one.
02:D872   8  16   RTL
```

### 02:D8C1

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and M8, retaining a word-sized slot pointer in X.
02:D8C3   8  16   RTL
```

### 80:DC59

Ordinary projectile pool uses eight $40-byte records, separate from the effect pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318
80:DC5E  16   8   TCD               ; Install the projectile record.
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip empty slots.
80:DC65   8   8   JSR $DCA9         ; Use the projectile dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance one stride.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Continue below $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DCA9

Projectile table dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Snapshot X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Snapshot Y.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E
80:DCB9   8   8   LDA $0A           ; Read projectile ID.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; ID $1B doubles to $36, selecting $80:F90E.
```

### 80:F9C0

Press Disposer projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9C0   8   8   JSL $08CEFD       ; Call the parent of the $2F effect.
80:F9C4   8   8   RTS
```

### 08:CEFD

Projectile $1B outer state.

```asm
; Source    M   X   Instruction       Interpretation
08:CEFD   8   8   LDX $01
08:CEFF   8   8   JSR ($CF03,X)     ; Word offsets zero and two select setup and active handling.
08:CF02   8   8   RTL
```

### 08:CF0F

Initialize projectile state and dispatch its parameter.

```asm
; Source    M   X   Instruction       Interpretation
08:CF0F   8   8   LDA #$02
08:CF11   8   8   STA $01           ; Enter the active state on the next update.
08:CF13   8   8   STZ $03           ; Clear the inner state.
08:CF15   8   8   LDA #$06
08:CF17   8   8   STA $12
08:CF19   8   8   LDA $11
08:CF1B   8   8   STA $10
08:CF1D   8   8   STZ $3B
08:CF1F   8   8   LDX $0B           ; Use the raw, already even subtype.
08:CF21   8   8   JSR ($CF25,X)     ; Parameter two chooses cargo and four chooses flood.
08:CF24   8   8   RTS
```

### 08:CF50

Cargo setup.

```asm
; Source    M   X   Instruction       Interpretation
08:CF50   8   8   LDA #$04
08:CF52   8   8   STA $26
08:CF54   8   8   LDA #$10
08:CF56   8   8   STA $27           ; Set HP to 16.
08:CF58   8   8   STZ $30
08:CF5A   8   8   LDA #$40
08:CF5C   8   8   TSB $00
08:CF5E   8   8   LDA #$03
08:CF60   8   8   STA $28
08:CF62   8   8   REP #$20
08:CF64  16   8   STZ $1C           ; Clear the velocity words.
08:CF66  16   8   STZ $1A
08:CF68  16   8   SEP #$20
08:CF6A   8   8   LDA #$40
08:CF6C   8   8   STA $1E           ; Set the gravity step to $40.
08:CF6E   8   8   STZ $1F
08:CF70   8   8   STZ $37           ; Clear the alternate path flag.
08:CF72   8   8   JSR $D3C1
08:CF75   8   8   LDA #$02
08:CF77   8   8   STA $02           ; Select cargo handling.
08:CF79   8   8   RTS
```

### 08:CF7A

Flood setup.

```asm
; Source    M   X   Instruction       Interpretation
08:CF7A   8   8   LDA #$03
08:CF7C   8   8   STA $26
08:CF7E   8   8   STA $27           ; Set initial HP and contact strength to three.
08:CF80   8   8   LDA #$04
08:CF82   8   8   STA $12
08:CF84   8   8   LDA #$40
08:CF86   8   8   TSB $00
08:CF88   8   8   LDA #$01
08:CF8A   8   8   STA $28
08:CF8C   8   8   LDA #$17
08:CF8E   8   8   STA $00C1
08:CF91   8   8   LDA #$13
08:CF93   8   8   STA $00C2
08:CF96   8   8   REP #$20
08:CF98  16   8   LDA #$0138
08:CF9B  16   8   STA $7FCD9A       ; Start the shared scroll at $0138.
08:CF9F  16   8   STA $00BF         ; Mirror the same value to the active scroll register buffer.
08:CFA2  16   8   LDA #$D47D
08:CFA5  16   8   STA $20
08:CFA7  16   8   SEP #$20
08:CFA9   8   8   LDA #$0F
08:CFAB   8   8   JSL $04B967       ; Select sequence $0F.
08:CFAF   8   8   JSR $D467
08:CFB2   8   8   LDA #$04
08:CFB4   8   8   STA $02           ; Select flood handling.
08:CFB6   8   8   RTS
```

### 08:D02A

Before either path, the parent checks the encounter owner through a different link.

```asm
; Source    M   X   Instruction       Interpretation
08:D02A   8   8   LDA $10
08:D02C   8   8   TSB $11
08:D02E   8   8   REP #$30
08:D030  16  16   LDA $7FCD98       ; Read the shared owner pointer, independent of the effect's +$1C.
08:D034  16  16   TAX
08:D035  16  16   SEP #$20
08:D037   8  16   LDA $0000,X
08:D03A   8  16   BEQ $08:D04F      ; Inactive encounter owner forces projectile retirement.
08:D03C   8  16   LDA $0001,X
08:D03F   8  16   CMP #$04
08:D041   8  16   BEQ $08:D04F      ; Owner state four does too.
08:D043   8  16   SEP #$10
08:D045   8   8   JSL $02D636       ; Call the submission gate before the phase logic.
08:D049   8   8   LDX $02
08:D04B   8   8   JSR ($D058,X)     ; Dispatch active behavior via +$02.
08:D04E   8   8   RTS
```

### 08:D04F

Propagate owner loss.

```asm
; Source    M   X   Instruction       Interpretation
08:D04F   8  16   SEP #$10
08:D051   8   8   LDA #$04
08:D053   8   8   STA $01           ; Set projectile state four. That value invalidates its linked $2F during the next effect check.
08:D055   8   8   STZ $02           ; Clear active phase.
08:D057   8   8   RTS
```

### 08:D0E0

Cargo must reach the falling substate to request subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D0E0   8   8   LDA $10
08:D0E2   8   8   TSB $11
08:D0E4   8   8   LDA $0E
08:D0E6   8   8   BEQ $08:D106      ; A zero submission marker retires cargo.
08:D0E8   8   8   LDA $37
08:D0EA   8   8   BNE $08:D102      ; A nonzero local flag diverts to another handler.
08:D0EC   8   8   LDX $03
08:D0EE   8   8   JSR ($D111,X)     ; Substate zero enters $08:D117.
08:D0F1   8   8   JSL $02D7C2       ; Motion follows this substate call.
08:D0F5   8   8   JSL $04CB74       ; Then test the incoming response.
08:D0F9   8   8   BMI $08:D102
08:D0FB   8   8   BEQ $08:D101
08:D0FD   8   8   LDA #$0E
08:D0FF   8   8   TRB $11
08:D101   8   8   RTS
```

### 08:D106

Cargo rejection.

```asm
; Source    M   X   Instruction       Interpretation
08:D106   8   8   LDA #$04
08:D108   8   8   STA $01           ; Select outer state four.
08:D10A   8   8   STA $02
08:D10C   8   8   LDA #$02
08:D10E   8   8   STA $3B           ; Set the local response marker to two.
08:D110   8   8   RTS
```

### 08:D117

Check for a water effect before the ground branch.

```asm
; Source    M   X   Instruction       Interpretation
08:D117   8   8   JSR $D284         ; Adjust falling velocity if required.
08:D11A   8   8   JSR $D442         ; Check the flood-complete byte and cargo height.
08:D11D   8   8   JSL $04C0F7       ; Terrain call after the effect request.
08:D121   8   8   LDA $2B
08:D123   8   8   BIT #$04
08:D125   8   8   BEQ $08:D13F      ; Continue falling if no ground bit.
08:D127   8   8   REP #$20
08:D129  16   8   STZ $1C
08:D12B  16   8   SEP #$20
08:D12D   8   8   STZ $1E
08:D12F   8   8   LDA #$02
08:D131   8   8   STA $03           ; Otherwise leave the falling substate.
08:D133   8   8   LDA $36
08:D135   8   8   BPL $08:D13F
08:D137   8   8   LDA #$3C
08:D139   8   8   STA $34
08:D13B   8   8   LDA #$04
08:D13D   8   8   STA $03           ; A negative +$36 selects an alternate grounded path.
08:D13F   8   8   JSL $04CB31
08:D143   8   8   RTS
```

### 08:D442

The zero-subtype request depends only on the completion byte and low Y at this site.

```asm
; Source    M   X   Instruction       Interpretation
08:D442   8   8   LDA $7FCD97
08:D446   8   8   BEQ $08:D466      ; No effect before flooding.
08:D448   8   8   REP #$20
08:D44A  16   8   LDA $08
08:D44C  16   8   AND #$00FF        ; Isolate Y modulo 256. This is not a general camera-relative subtraction.
08:D44F  16   8   CLC
08:D450  16   8   ADC #$0008        ; Add eight in word mode.
08:D453  16   8   CMP #$00B0
08:D456  16   8   SEP #$20
08:D458   8   8   BMI $08:D466      ; Below $B0 exit. This accepts an original low Y byte of $A8 through $FF.
08:D45A   8   8   REP #$10
08:D45C   8  16   LDY #$0000
08:D45F   8  16   SEP #$10
08:D461   8   8   LDY #$00          ; Select raw subtype zero.
08:D463   8   8   JSR $D2F7         ; Call without a persistent local allocation latch.
08:D466   8   8   RTS
```

### 08:D1C0

Flood phase uses four word targets.

```asm
; Source    M   X   Instruction       Interpretation
08:D1C0   8   8   LDX $03
08:D1C2   8   8   JSR ($D1CE,X)     ; Dispatch +$03 before the parent tick.
08:D1C5   8   8   JSL $04CB31       ; Perform the shared interaction check.
08:D1C9   8   8   JSL $04B94A       ; Advance the parent sequence after the substate.
08:D1CD   8   8   RTS
```

### 08:D1D6

One attempt for subtype one when sequence $0F signals completion.

```asm
; Source    M   X   Instruction       Interpretation
08:D1D6   8   8   LDA $0F
08:D1D8   8   8   BPL $08:D1FC      ; Wait while bit seven is clear.
08:D1DA   8   8   LDA #$10
08:D1DC   8   8   JSL $04B967       ; Start sequence $10.
08:D1E0   8   8   LDA #$60
08:D1E2   8   8   STA $34           ; Seed a 96-visit pour timer.
08:D1E4   8   8   LDA #$01
08:D1E6   8   8   STA $08ED
08:D1E9   8   8   STA $08F4
08:D1EC   8   8   LDA #$02
08:D1EE   8   8   STA $03           ; Advance to two before allocating. Slot failure does not roll this back.
08:D1F0   8   8   REP #$10
08:D1F2   8  16   LDY #$0001
08:D1F5   8  16   SEP #$10
08:D1F7   8   8   LDY #$01          ; Pass one in Y.
08:D1F9   8   8   JSR $D2F7         ; Request a short record.
08:D1FC   8   8   RTS
```

### 08:D1FD

Pour update.

```asm
; Source    M   X   Instruction       Interpretation
08:D1FD   8   8   JSR $D42C         ; Increment shared scroll up to its cap.
08:D200   8   8   LDA #$42
08:D202   8   8   JSL $01802B
08:D206   8   8   DEC $34           ; Decrement once per visit.
08:D208   8   8   BNE $08:D214      ; Continue until zero.
08:D20A   8   8   LDA #$11
08:D20C   8   8   JSL $04B967       ; Select sequence $11.
08:D210   8   8   LDA #$04
08:D212   8   8   STA $03           ; Enter substate four.
08:D214   8   8   RTS
```

### 08:D42C

Increment the vertical scroll once per pour visit.

```asm
; Source    M   X   Instruction       Interpretation
08:D42C   8   8   REP #$20
08:D42E  16   8   LDA $7FCD9A
08:D432  16   8   CMP #$0150
08:D435  16   8   BPL $08:D43F      ; Stop on reaching $0150 for the normal nonnegative range.
08:D437  16   8   INC A
08:D438  16   8   STA $7FCD9A       ; This advances for 24 visits, then holds through the remaining 72.
08:D43C  16   8   STA $00BF         ; Mirror each change.
08:D43F  16   8   SEP #$20
08:D441   8   8   RTS
```

### 08:D215

Commit flood completion on the next terminal status.

```asm
; Source    M   X   Instruction       Interpretation
08:D215   8   8   LDA $0F
08:D217   8   8   BPL $08:D246      ; Wait for the sequence flag.
08:D219   8   8   LDA #$01
08:D21B   8   8   STA $7FCD97       ; Set the byte that retires subtype one and permits subtype zero.
08:D21F   8   8   LDA #$0C
08:D221   8   8   STA $12
08:D223   8   8   REP #$20
08:D225  16   8   LDA $1E5D
08:D228  16   8   CLC
08:D229  16   8   ADC #$0080
08:D22C  16   8   STA $05           ; Position the projectile at camera left plus 128.
08:D22E  16   8   LDA $1E60
08:D231  16   8   CLC
08:D232  16   8   ADC #$00B8
08:D235  16   8   STA $08           ; Camera top plus 184 is the projectile center. The linked surface has reached plus 176.
08:D237  16   8   LDA #$D49B
08:D23A  16   8   STA $20           ; Replace the parent descriptor.
08:D23C  16   8   SEP #$20
08:D23E   8   8   LDA #$02
08:D240   8   8   STA $3B
08:D242   8   8   LDA #$06
08:D244   8   8   STA $03           ; Enter the final substate.
08:D246   8   8   RTS
```

### 08:D247

Flood parent remains in its final substate.

```asm
; Source    M   X   Instruction       Interpretation
08:D247   8   8   RTS               ; Return to the interaction and tick calls.
```

### 13:C70A

Encounter setup clears both flood bytes.

```asm
; Source    M   X   Instruction       Interpretation
13:C70A   8   8   LDA #$00
13:C70C   8   8   STA $7FCD96       ; Initialize the first flag.
13:C710   8   8   STA $7FCD97       ; Clear the byte later tested by $2F.
```

### 13:C967

Press waits for flood completion independently of the short effect.

```asm
; Source    M   X   Instruction       Interpretation
13:C967   8   8   LDA $7FCD97
13:C96B   8   8   BEQ $13:C97A      ; While zero, do not advance.
13:C96D   8   8   LDA #$32
13:C96F   8   8   STA $39           ; Seed a 50-visit delay.
13:C971   8   8   LDY #$0D
13:C973   8   8   JSR $CF6B
13:C976   8   8   LDA #$06
13:C978   8   8   STA $03           ; Select the press's next phase.
13:C97A   8   8   RTS
```

### 13:CD51

Encounter cargo request.

```asm
; Source    M   X   Instruction       Interpretation
13:CD51   8   8   LDA $7FCD96
13:CD55   8   8   BEQ $13:CD5D      ; If the first flag is zero, try allocation.
13:CD57   8   8   LDA $7FCD97
13:CD5B   8   8   BEQ $13:CDCF      ; Otherwise a zero completion flag prevents the attempt.
13:CD5D   8   8   JSL $02D8DE       ; Allocate in the projectile pool. The return uses X16.
```

### 13:CD61

Set cargo projectile subtype two and its links.

```asm
; Source    M   X   Instruction       Interpretation
13:CD61   8  16   BNE $13:CDCF      ; Failure skips child writes.
13:CD63   8  16   REP #$10
13:CD65   8  16   INC $0000,X
13:CD68   8  16   LDA #$1B
13:CD6A   8  16   STA $000A,X       ; Projectile ID $1B.
13:CD6D   8  16   LDA $18
13:CD6F   8  16   STA $0018,X
13:CD72   8  16   LDA $16
13:CD74   8  16   STA $0016,X
13:CD77   8  16   LDA $11
13:CD79   8  16   ORA $38
13:CD7B   8  16   AND #$EF
13:CD7D   8  16   STA $0011,X
13:CD80   8  16   LDA #$02
13:CD82   8  16   STA $000B,X       ; Parameter two.
13:CD85   8  16   REP #$20
13:CD87  16  16   LDA $05
13:CD89  16  16   STA $0005,X
13:CD8C  16  16   LDA $08
13:CD8E  16  16   STA $0008,X
13:CD91  16  16   TDC
13:CD92  16  16   STA $003E,X       ; Save the spawning record address at +$3E.
13:CD95  16  16   PHX
13:CD96  16  16   SEP #$30
13:CD98   8   8   LDA $7FCD91
13:CD9C   8   8   ORA #$01
13:CD9E   8   8   STA $7FCD91
13:CDA2   8   8   REP #$10
13:CDA4   8  16   PLX
13:CDA5   8  16   LDA #$01
13:CDA7   8  16   STA $0035,X
13:CDAA   8  16   REP #$20
13:CDAC  16  16   TXA
13:CDAD  16  16   STA $7FCD92       ; Publish the cargo slot separately in shared RAM.
13:CDB1  16  16   SEP #$30
13:CDB3   8   8   RTS
```

### 13:CE11

Encounter flood request.

```asm
; Source    M   X   Instruction       Interpretation
13:CE11   8   8   JSL $02D8DE       ; Allocate a projectile with a different service from the short effect.
```

### 13:CE15

Flood projectile allocation can fail independently of the later $2F request.

```asm
; Source    M   X   Instruction       Interpretation
13:CE15   8  16   BNE $13:CE4D      ; A nonzero result takes the return path.
13:CE17   8  16   REP #$10
13:CE19   8  16   INC $0000,X
13:CE1C   8  16   LDA #$1B
13:CE1E   8  16   STA $000A,X       ; Set ID $1B.
13:CE21   8  16   LDA $18
13:CE23   8  16   STA $0018,X
13:CE26   8  16   LDA $16
13:CE28   8  16   STA $0016,X
13:CE2B   8  16   LDA $38
13:CE2D   8  16   INC A
13:CE2E   8  16   INC A
13:CE2F   8  16   ORA #$30
13:CE31   8  16   STA $0011,X
13:CE34   8  16   LDA #$04
13:CE36   8  16   STA $000B,X       ; Parameter four.
13:CE39   8  16   REP #$20
13:CE3B  16  16   LDA #$16B5
13:CE3E  16  16   STA $0005,X       ; X 5813, or room left plus 181.
13:CE41  16  16   LDA #$0694
13:CE44  16  16   STA $0008,X       ; Y 1684, or room top plus 148.
13:CE47  16  16   TDC
13:CE48  16  16   STA $003E,X       ; Save the caller address in the new projectile.
13:CE4B  16  16   SEP #$30          ; Normalize both widths on success.
```

### 13:CE4D

Flood allocation return.

```asm
; Source    M   X   Instruction       Interpretation
13:CE4D   8   8   RTS               ; Also reachable with X16 on failure.
```

## Sources

- `docs/bosses/encounters/X3-PressDisposer.md`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Bosses.X3/PressDisposerShot.cs`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`
- `XSharp.Tests/PressDisposerTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- These are static CPU paths. Actual falling cargo at the height threshold after flooding, free slot counts and whether multiple requests occur on consecutive visits need a trace. The request site itself has no one-shot latch.
- An owner slot can be reused. The child checks activity and state without an ID or generation. No observed stale-reference failure is claimed.
- Compare the native final mode-local update with a live capture, including whether a submission after clearing the slot becomes observable. No presentation data or audio were examined.
