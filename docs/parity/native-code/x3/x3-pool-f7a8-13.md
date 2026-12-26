# X3 — Charged Spinning Blade, link states and release acceleration

USA X3 player weapon $13 comes from the charged row for selection eight. The player launches the disc in a nine-record pool, independently requesting a hub then a cable from that same pool. Each record has a separate clock and retirement debit. Ordinary positive records pause during the restricted pass. Only the disc initializes $06:BA82 here. After initialization the extent reaches ten on update 19 and the next odd update starts a 120-call wait. Timeout is tested before steering. Orbit steps the angle before sampling the player socket. The last turn still uses orbit logic even after setting the next action to retract. During rotation the cable writes a pending selector on every call. At $01:B70C a comparison outside the slot cannot suppress the update because ORA #$80 replaces Z before the branch. The free action applies acceleration before integration, then tests the older visibility byte.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player weapon direct page | +$00 | 1 | Positive activity one on the disc and successfully allocated links. A restricted scan only runs negative records. | `04:A476`, `01:B502`, `80:DBA7`, `80:DBCD` |
| Player weapon direct page | +$01 | 1 | Even main-state offset. Two runs the action table. $0A performs the actual counter decrements and header clears. | `01:B423`, `01:B436`, `01:B531`, `01:B53C`, `01:B680`, `01:B69F`, `01:B74E` |
| Player weapon direct page | +$02 | 1 | Even action offset zero through $12. Only the disc uses actions zero through eight, the hub uses $0A and the cable advances from $0C to $12. | `01:B543`, `01:B4BC`, `01:B4D6`, `01:B56E`, `01:B637`, `01:B6D7`, `01:B71E` |
| Player weapon direct page | +$04 | 3 | Fraction and X word. Attachment replaces integer pixels only. Free integration updates all three bytes. | `01:8C76`, `01:B5AA`, `01:B650`, `02:D795`, `02:D7A2` |
| Player weapon direct page | +$07 | 3 | Fraction and Y word. Attached motion adds signed orbit displacement. Free integration subtracts the velocity. | `01:8C58`, `01:B663`, `02:D7AB`, `02:D7BE` |
| Player weapon direct page | +$0A | 1 | Weapon type $13 copied to each component. | `04:A547`, `01:B505`, `01:B507`, `80:DBFF` |
| Player weapon direct page | +$0B | 1 | Zero disc, one hub, two cable. Every nonzero subtype other than one follows the cable branch. | `04:A48F`, `01:B45E`, `01:B512`, `01:B521` |
| Player weapon direct page | +$0C | 2 | Parent direct-page address copied to each link. The child checks parent state and +$30, with no owner-type or generation test here. | `01:B518`, `01:B52C`, `01:B6B0`, `01:B722` |
| Player weapon direct page | +$0E | 1 | Visibility. Free flight tests the previous low bits after motion and before a fresh bounds check. | `80:DBFD`, `01:B699`, `02:D658`, `02:D65F` |
| Player weapon direct page | +$10 | 1 | Resource index $FF. A word BIT here takes V from the next byte. | `01:B43A`, `01:B59F`, `01:8CA7` |
| Player weapon direct page | +$11 | 1 | Facing in bit 6. Copied from the player on disc initialization, masked on the rotating cable, restored for retraction. | `01:B46F`, `01:B50C`, `01:B5D2`, `01:B703`, `01:B72E` |
| Player weapon direct page | +$16 | 1 | Sequence group $0C for all three records. | `01:B449`, `01:B484`, `01:B4C8`, `01:B4E2` |
| Player weapon direct page | +$17 | 1 | Selector with pending bit 7. The rotating cable reissues it even on an unchanged angle. | `01:B6C5`, `01:B6CB`, `01:B712`, `01:B73C` |
| Player weapon direct page | +$1A | 2 | Signed Q8 horizontal velocity. A straight miss stores signed eight pixels per call. Orbit loss doubles a table word. | `01:B4A1`, `01:B589`, `01:B62B`, `01:B76B`, `02:D715` |
| Player weapon direct page | +$1C | 2 | Signed Q8 vertical speed, positive upward. Cleared on straight release and initially $0800 on the reaction path. | `01:B4A3`, `01:B58B`, `01:B631`, `01:B765`, `02:D707` |
| Player weapon direct page | +$1E | 2 | Unsigned acceleration bytes Y then X, subtracted separately before motion. The disc starts with word $E000. Only the straight miss replaces that pair with $0040 in the reviewed controller. | `01:B48E`, `01:B490`, `01:B590`, `02:D6FC`, `02:D70A` |
| Player weapon direct page | +$20 | 2 | Centered contact descriptor $06:BA82 with half extents 13 by 10. Only the disc initializes this pointer in the shown branches. | `01:B4A5`, `01:B4A8` |
| Player weapon direct page | +$30 | 1 | Zero on the disc, one on the links after setup. A nonzero parent byte retires the link. | `01:B442`, `01:B4BE`, `01:B4D8`, `01:B535`, `01:B753` |
| Player weapon direct page | +$31 | 2 | Constructed as two one-byte stores for $05:E0E4. The shared $04:BCA2 service resolves a relative word. No contiguous pointer operand exists at these stores. | `01:B44D`, `01:B451`, `01:B488` |
| Player weapon direct page | +$33 | 4 | Saved integer X and Y words copied to an optional reaction effect. Their producer is outside this branch. | `01:B79D`, `01:B7A2` |
| Player weapon direct page | +$38 | 1 | Extent in eight-pixel steps or remaining turns. Rotation begins at 32 and restores extent ten on the final odd turn. | `01:B453`, `01:B572`, `01:B597`, `01:B5C8`, `01:B607`, `01:B611`, `01:B684` |
| Player weapon direct page | +$39 | 1 | Even orbit byte index modulo 64. Initial $10 for right and $30 for left. Doubled for launch velocity words. | `01:B477`, `01:B47D`, `01:B61A`, `01:B621`, `01:B63B` |
| Player weapon direct page | +$3A | 1 | Signed angular step +2 or -2 selected by facing and directional input. | `01:B457`, `01:B5DC`, `01:B5EC`, `01:B616` |
| Player weapon direct page | +$3B | 1 | Age incremented before dispatch. Extension, rotation and retraction change their counters only on odd calls. | `01:B455`, `01:B541`, `01:B55C`, `01:B601`, `01:B674` |
| Player weapon direct page | +$3C | 1 | Hold countdown overwritten with 120 on entry. Zero on decrement prevents steering that call. | `01:B56A`, `01:B5BB`, `01:B5BD` |
| Low RAM mirror | $09EF | 1 | Player attachment selector masked to seven bits. A zero directory result means no socket. | `01:8C31`, `01:8C34`, `01:8C38` |
| Low RAM mirror | $0A0D | 1 | Primary player count. The launcher credits the disc, each extra record credits itself and all debit on main $0A. | `04:A474`, `01:B4C0`, `01:B4DA`, `01:B7A9` |
| Low RAM mirror | $0A0F | 1 | Held directions with vertical bits $08 and $04. Up wins on a simultaneous pair. | `01:B5BF`, `01:B5C2`, `01:B5CA` |
| Low RAM mirror | $0A28 | 1 | Player pose timer incremented on attached action calls including timeout and transition updates. | `01:B574`, `01:B5B8`, `01:B5FE`, `01:B671` |
| Low RAM mirror | $0A55 | 1 | Second player count, credited separately by every successful record initialization. | `01:B47F`, `01:B4C3`, `01:B4DD`, `01:B7AC` |
| Low RAM mirror | $1F35 | 1 | Global record count. Every component increments at setup and decrements on its own retirement. | `01:B444`, `01:B7AF` |
| Low RAM mirror | $1F25 | 1 | Pass gate sampled after each slot. A change switches scan policy starting at the next slot. | `80:DBAE`, `80:DBDC` |
| ROM bank $06 | $BA86 | 64 | 32 signed displacement pairs indexed directly by the even angle. Independent of the launch rounding. | `01:B63F`, `01:B652` |
| ROM bank $06 | $E18E | 128 | 32 signed Q8 velocity pairs. Double the angle to obtain the word-pair byte offset, then double both values. | `01:B623`, `01:B627`, `01:B62D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7CE` | `53 F8` | `80` | `80:F853` | `80:DC03` | Weapon ID $13 selects the word at $F7A8 + $26. |
| `01:B428` | `34 B4` | `01` | `01:B434` | `01:B425` | Initialize. |
| `01:B42A` | `21 B5` | `01` | `01:B521` | `01:B425` | Check attachments and dispatch actions. |
| `01:B42C` | `5C B7` | `01` | `01:B75C` | `01:B425` | Reaction entry four. |
| `01:B42E` | `53 B7` | `01` | `01:B753` | `01:B425` | Clear the marker and resume action dispatch. |
| `01:B430` | `5C B7` | `01` | `01:B75C` | `01:B425` | Reaction entry eight aliases entry four. |
| `01:B432` | `A9 B7` | `01` | `01:B7A9` | `01:B425` | Retire one slot. |
| `01:B548` | `5C B5` | `01` | `01:B55C` | `01:B545` | Disc extension. |
| `01:B54A` | `B8 B5` | `01` | `01:B5B8` | `01:B545` | Disc wait. |
| `01:B54C` | `FE B5` | `01` | `01:B5FE` | `01:B545` | Disc rotation. |
| `01:B54E` | `71 B6` | `01` | `01:B671` | `01:B545` | Disc retraction. |
| `01:B550` | `89 B6` | `01` | `01:B689` | `01:B545` | Free flight. |
| `01:B552` | `A6 B6` | `01` | `01:B6A6` | `01:B545` | Hub. |
| `01:B554` | `AE B6` | `01` | `01:B6AE` | `01:B545` | Cable extension. |
| `01:B556` | `E3 B6` | `01` | `01:B6E3` | `01:B545` | Waiting cable. |
| `01:B558` | `F6 B6` | `01` | `01:B6F6` | `01:B545` | Rotating cable. |
| `01:B55A` | `20 B7` | `01` | `01:B720` | `01:B545` | Retracting cable. |
| `01:B4A6` | `82 BA` | `06` | `06:BA82` | `01:B4A5` | Disc contact descriptor, DBR $06. |
| `01:8C39` | `00 90 39` | encoded | `39:9000` | `01:8C38` | Attachment index directory. |
| `01:8C46` | `64 90 39` | encoded | `39:9064` | `01:8C45` | Signed attachment pair table. |
| `01:B628` | `8E E1` | `06` | `06:E18E` | `01:B627` | X speed base with four-byte pair stride in DBR $06. |
| `01:B62E` | `90 E1` | `06` | `06:E190` | `01:B62D` | Y speed base with the same stride. |
| `01:B640` | `86 BA` | `06` | `06:BA86` | `01:B63F` | X displacement base with two-byte pair stride. |
| `01:B653` | `87 BA` | `06` | `06:BA87` | `01:B652` | Y displacement base with the same stride. |
| `04:A543` | `8B B3` | `06` | `06:B38B` | `04:A542` | Remap directory in DBR $06, two rows of eleven bytes. |
| `04:A56C` | `52 B3` | `06` | `06:B352` | `04:A56B` | Base energy costs indexed by even selection. |
| `04:A5A5` | `68 B3` | `06` | `06:B368` | `04:A5A4` | Additional costs indexed by even selection. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Enter through the snapshot path. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | The restricted dispatch bypasses the position snapshots. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Refresh without executing a weapon state. |
| `80:F854` | `23 B4 01` | encoded | `01:B423` | `80:F853` | Enter the charged Spinning Blade controller with D on the weapon. |
| `01:B45C` | `2F 8C` | `01` | `01:8C2F` | `01:B45B` | Try to place at the current firing attachment. Carry is ignored during this first dispatch. |
| `01:B485` | `67 B9 04` | encoded | `04:B967` | `01:B484` | Initialize sequence four. |
| `01:B489` | `A2 BC 04` | encoded | `04:BCA2` | `01:B488` | Service the initial change. |
| `01:B495` | `2B 80 01` | encoded | `01:802B` | `01:B494` | Issue the disc request once. |
| `01:B49E` | `A4 8C 01` | encoded | `01:8CA4` | `01:B49D` | Turn signed $F800 according to facing. |
| `01:B4AF` | `F2 B4` | `01` | `01:B4F2` | `01:B4AE` | Request hub subtype one and ignore the returned carry. |
| `01:B4B4` | `F2 B4` | `01` | `01:B4F2` | `01:B4B3` | Independently request cable subtype two. |
| `01:B4B7` | `36 D6 02` | encoded | `02:D636` | `01:B4B6` | Reach the queue even if either allocation failed. |
| `01:B4C9` | `67 B9 04` | encoded | `04:B967` | `01:B4C8` | Initialize sequence seven. |
| `01:B4CD` | `A2 BC 04` | encoded | `04:BCA2` | `01:B4CC` | Consume the initial update. |
| `01:B4D1` | `36 D6 02` | encoded | `02:D636` | `01:B4D0` | Request visibility. |
| `01:B4E3` | `67 B9 04` | encoded | `04:B967` | `01:B4E2` | Initialize sequence five. |
| `01:B4E7` | `A2 BC 04` | encoded | `04:BCA2` | `01:B4E6` | Consume the initial update. |
| `01:B4EF` | `36 D6 02` | encoded | `02:D636` | `01:B4EE` | Request visibility. |
| `01:B4FB` | `C4 D8 02` | encoded | `02:D8C4` | `01:B4FA` | Seek a zero occupancy word. |
| `01:B526` | `2F 8C` | `01` | `01:8C2F` | `01:B525` | A link recomputes its own coordinates from the current player pose. |
| `01:B578` | `2F 8C` | `01` | `01:8C2F` | `01:B577` | Recompute the current firing socket without changing the coordinates on a miss. |
| `01:B586` | `A4 8C 01` | encoded | `01:8CA4` | `01:B585` | Direct the straight release along the stored facing. |
| `01:B593` | `97 B6` | `01` | `01:B697` | `01:B592` | Test the old visibility without taking a motion step on the release call. |
| `01:B5AD` | `4A B9 04` | encoded | `04:B94A` | `01:B5AC` | Advance the control sequence. |
| `01:B5B1` | `A2 BC 04` | encoded | `04:BCA2` | `01:B5B0` | Service the updated selector. |
| `01:B5B5` | `36 D6 02` | encoded | `02:D636` | `01:B5B4` | Refresh visibility after placement. |
| `01:B5DF` | `36 D6 02` | encoded | `02:D636` | `01:B5DE` | Only refresh on this transition, with no socket sample. |
| `01:B5EF` | `36 D6 02` | encoded | `02:D636` | `01:B5EE` | Leave the last coordinates in place this call. |
| `01:B61D` | `2F 8C` | `01` | `01:8C2F` | `01:B61C` | Try to refresh the player's firing point. |
| `01:B666` | `4A B9 04` | encoded | `04:B94A` | `01:B665` | The attached path has M16. The detached branch has M8. Both services preserve caller widths. |
| `01:B66A` | `A2 BC 04` | encoded | `04:BCA2` | `01:B669` | Service a pending selector change. |
| `01:B66E` | `36 D6 02` | encoded | `02:D636` | `01:B66D` | Refresh the current position. |
| `01:B687` | `77 B5` | `01` | `01:B577` | `01:B686` | Resume the shared socket check. |
| `01:B68A` | `F8 D6 02` | encoded | `02:D6F8` | `01:B689` | Subtract both stored accelerations from the velocities before integrating. |
| `01:B68E` | `4A B9 04` | encoded | `04:B94A` | `01:B68D` | Advance the sequence. |
| `01:B692` | `A2 BC 04` | encoded | `04:BCA2` | `01:B691` | Service the selected change. |
| `01:B6A3` | `36 D6 02` | encoded | `02:D636` | `01:B6A2` | The current coordinates can clear +$0E for a later call. |
| `01:B6A7` | `4A B9 04` | encoded | `04:B94A` | `01:B6A6` | Advance while the link checks hold. |
| `01:B6AB` | `36 D6 02` | encoded | `02:D636` | `01:B6AA` | Refresh at this link's own socket. |
| `01:B6CE` | `A2 BC 04` | encoded | `04:BCA2` | `01:B6CD` | Service the selector with wide indices. |
| `01:B6D2` | `36 D6 02` | encoded | `02:D636` | `01:B6D1` | Submit the cable. |
| `01:B6DC` | `67 B9 04` | encoded | `04:B967` | `01:B6DB` | Set sequence six. |
| `01:B6E0` | `A2 BC 04` | encoded | `04:BCA2` | `01:B6DF` | Continue straight into the wait test. |
| `01:B6EF` | `36 D6 02` | encoded | `02:D636` | `01:B6EE` | Return through the queue service. |
| `01:B715` | `A2 BC 04` | encoded | `04:BCA2` | `01:B714` | Service it on every such cable update. |
| `01:B745` | `A2 BC 04` | encoded | `04:BCA2` | `01:B744` | Consume a new selector only on change. |
| `01:B75A` | `21 B5` | `01` | `01:B521` | `01:B759` | Re-enter the action dispatcher in this call. |
| `01:B768` | `A4 8C 01` | encoded | `01:8CA4` | `01:B767` | Choose the opposite horizontal direction from straight release. |
| `01:B770` | `75 B7` | `01` | `01:B775` | `01:B76F` | Attempt a secondary effect before motion. |
| `01:B773` | `21 B5` | `01` | `01:B521` | `01:B772` | Re-enter action dispatch without changing main state here. |
| `01:B77B` | `59 D8 02` | encoded | `02:D859` | `01:B77A` | Allocate from the independent forty-slot pool. |
| `01:B7B3` | `33 D9 02` | encoded | `02:D933` | `01:B7B2` | Clear the slot with the larger record cleanup service. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | The same allocator later serves both link requests. It returns 16-bit indices. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Invoke the shared shot builder. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | The ordinary route calls the energy helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Normal player-weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Start at $10D8.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30          ; Restore byte widths before testing the next activity byte.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE
80:DBAB   8   8   JSR $DBEF         ; Enter through the snapshot path.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; If $1F25 changed during the call, switch immediately to restricted progression.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Use stride $40 through nine slots.
80:DBB9  16   8   CMP #$1318        ; End at exclusive $1318.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted player-weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; A positive low byte receives no controller call on this pass.
80:DBCF   8   8   JSR $DBF9         ; The restricted dispatch bypasses the position snapshots.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Restricted refresh and scan tail.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Refresh positive records only when their visibility bit was set.
80:DBD8   8   8   JSL $02D636       ; Refresh without executing a weapon state.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Rejoin ordinary progression if the gate clears.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Snapshot and dispatch by weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save the integer X word.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save the integer Y word.
80:DBF9  16   8   SEP #$20          ; Restricted calls join here.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear only bit 7. Visibility $81 thus becomes $01 until refreshed.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A             ; Double the local ID as a byte.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Bank $80 supplies both the indexed word and its target.
```

### 80:F853

Bridge for player weapon $13.

```asm
; Source    M   X   Instruction       Interpretation
80:F853   8   8   JSL $01B423       ; Enter the charged Spinning Blade controller with D on the weapon.
80:F857   8   8   RTS               ; Return to either scanner after the long return.
```

### 01:B423

Dispatch the primary state directly.

```asm
; Source    M   X   Instruction       Interpretation
01:B423   8   8   LDX $01           ; Load an even byte offset without an extra shift.
01:B425   8   8   JMP ($B428,X)     ; States four and eight share the same reaction handler.
```

### 01:B434

Initialize all three record types.

```asm
; Source    M   X   Instruction       Interpretation
01:B434   8   8   LDA #$02
01:B436   8   8   STA $01           ; Set main state two.
01:B438   8   8   LDA #$FF
01:B43A   8   8   STA $10
01:B43C   8   8   STA $27           ; Copy $FF to the marker byte as well as +$10.
01:B43E   8   8   STZ $18
01:B440   8   8   STZ $12
01:B442   8   8   STZ $30
01:B444   8   8   INC $1F35         ; Increment the global count even for the hub and cable.
01:B447   8   8   LDA #$0C
01:B449   8   8   STA $16           ; Select group $0C.
01:B44B   8   8   LDA #$E4
01:B44D   8   8   STA $31           ; Store the low byte of $E0E4.
01:B44F   8   8   LDA #$E0
01:B451   8   8   STA $32           ; Complete the short pointer with a separate high byte. The downstream service supplies bank $05.
01:B453   8   8   STZ $38
01:B455   8   8   STZ $3B           ; Reset parity, angle and step as well as the extent counter.
01:B457   8   8   STZ $3A
01:B459   8   8   STZ $39
01:B45B   8   8   JSR $8C2F         ; Try to place at the current firing attachment. Carry is ignored during this first dispatch.
01:B45E   8   8   LDA $0B
01:B460   8   8   BEQ $01:B468      ; Zero indicates the disc.
01:B462   8   8   CMP #$01
01:B464   8   8   BEQ $01:B4BA      ; One indicates the hub. All other nonzero values select cable setup.
01:B466   8   8   BRA $01:B4D4
```

### 01:B468

Set the disc facing and first angular offset.

```asm
; Source    M   X   Instruction       Interpretation
01:B468   8   8   LDA $09E9
01:B46B   8   8   AND #$70          ; Retain bits 4 to 6 from the player.
01:B46D   8   8   ORA #$06
01:B46F   8   8   STA $11           ; Force six into the low flags.
01:B471   8   8   BIT $11
01:B473   8   8   BVC $01:B47B      ; Bit 6 clear selects $30 instead of $10.
01:B475   8   8   LDA #$10
01:B477   8   8   STA $39           ; Rightward initial offset is sixteen bytes.
01:B479   8   8   BRA $01:B47F
```

### 01:B47B

Establish the active disc and try two independent allocations.

```asm
; Source    M   X   Instruction       Interpretation
01:B47B   8   8   LDA #$30
01:B47D   8   8   STA $39           ; Leftward initial offset is 48 bytes.
01:B47F   8   8   INC $0A55         ; Credit the player's secondary count for this record.
01:B482   8   8   LDA #$04
01:B484   8   8   JSL $04B967       ; Initialize sequence four.
01:B488   8   8   JSL $04BCA2       ; Service the initial change.
01:B48C   8   8   LDA #$E0
01:B48E   8   8   STA $1F           ; Set the high acceleration byte to $E0.
01:B490   8   8   STZ $1E           ; Clear only the low byte at this width.
01:B492   8   8   LDA #$3F
01:B494   8   8   JSL $01802B       ; Issue the disc request once.
01:B498   8   8   REP #$20
01:B49A  16   8   LDA #$F800
01:B49D  16   8   JSL $018CA4       ; Turn signed $F800 according to facing.
01:B4A1  16   8   STA $1A           ; Store the initial horizontal Q8 speed.
01:B4A3  16   8   STZ $1C           ; Vertical velocity starts at zero.
01:B4A5  16   8   LDA #$BA82
01:B4A8  16   8   STA $20           ; Use the centered disc descriptor.
01:B4AA  16   8   SEP #$20
01:B4AC   8   8   LDA #$01
01:B4AE   8   8   JSR $B4F2         ; Request hub subtype one and ignore the returned carry.
01:B4B1   8   8   LDA #$02
01:B4B3   8   8   JSR $B4F2         ; Independently request cable subtype two.
01:B4B6   8   8   JML $02D636       ; Reach the queue even if either allocation failed.
```

### 01:B4BA

Initialize the hub.

```asm
; Source    M   X   Instruction       Interpretation
01:B4BA   8   8   LDA #$0A
01:B4BC   8   8   STA $02           ; Start action $0A.
01:B4BE   8   8   INC $30           ; Mark this record as a link.
01:B4C0   8   8   INC $0A0D         ; Increase the player's primary shot count for this extra record.
01:B4C3   8   8   INC $0A55         ; Increase the secondary count too.
01:B4C6   8   8   LDA #$07
01:B4C8   8   8   JSL $04B967       ; Initialize sequence seven.
01:B4CC   8   8   JSL $04BCA2       ; Consume the initial update.
01:B4D0   8   8   JML $02D636       ; Request visibility.
```

### 01:B4D4

Initialize the cable.

```asm
; Source    M   X   Instruction       Interpretation
01:B4D4   8   8   LDA #$0C
01:B4D6   8   8   STA $02           ; Start action $0C.
01:B4D8   8   8   INC $30
01:B4DA   8   8   INC $0A0D         ; Increase both player counts for the cable.
01:B4DD   8   8   INC $0A55
01:B4E0   8   8   LDA #$05
01:B4E2   8   8   JSL $04B967       ; Initialize sequence five.
01:B4E6   8   8   JSL $04BCA2       ; Consume the initial update.
01:B4EA   8   8   LDA #$02
01:B4EC   8   8   STA $38           ; Seed the cable's own extent with two.
01:B4EE   8   8   JML $02D636       ; Request visibility.
```

### 01:B4F2

Allocate another record from the same nine-slot pool.

```asm
; Source    M   X   Instruction       Interpretation
01:B4F2   8   8   PHP
01:B4F3   8   8   SEP #$20
01:B4F5   8   8   REP #$10
01:B4F7   8  16   STA $0001         ; Save the desired link subtype outside the slot.
01:B4FA   8  16   JSL $02D8C4       ; Seek a zero occupancy word.
01:B4FE   8  16   BNE $01:B51E      ; A miss skips publication.
01:B500   8  16   LDA #$01
01:B502   8  16   STA $0000,X       ; Write positive activity one.
01:B505   8  16   LDA $0A
01:B507   8  16   STA $000A,X       ; Copy the disc weapon ID.
01:B50A   8  16   LDA $11
01:B50C   8  16   STA $0011,X       ; Copy its direction and attributes.
01:B50F   8  16   LDA $0001
01:B512   8  16   STA $000B,X       ; Recover and store the requested subtype.
01:B515   8  16   REP #$20
01:B517  16  16   TDC
01:B518  16  16   STA $000C,X       ; Link to the parent's 16-bit direct page without a generation counter.
01:B51B  16  16   PLP               ; Recover byte widths on the success path.
```

### 01:B51C

Return link success.

```asm
; Source    M   X   Instruction       Interpretation
01:B51C   8   8   CLC               ; The caller ignores this carry.
01:B51D   8   8   RTS
```

### 01:B51E

Restore status on allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
01:B51E   8  16   PLP               ; The allocator left 16-bit indices on failure too.
```

### 01:B51F

Return link failure.

```asm
; Source    M   X   Instruction       Interpretation
01:B51F   8   8   SEC               ; No owner rollback occurs.
01:B520   8   8   RTS
```

### 01:B521

Route the disc directly, but revalidate each link against the player.

```asm
; Source    M   X   Instruction       Interpretation
01:B521   8   8   LDA $0B
01:B523   8   8   BEQ $01:B541      ; The owner takes the substate path without this first socket test.
01:B525   8   8   JSR $8C2F         ; A link recomputes its own coordinates from the current player pose.
01:B528   8   8   BCS $01:B53A      ; An unavailable socket marks the link for retirement before reading its parent pointer.
01:B52A   8   8   REP #$10
```

### 01:B52C

Test parent state and link status before using it.

```asm
; Source    M   X   Instruction       Interpretation
01:B52C   8  16   LDX $0C           ; Dereference the parent address without checking ID or a generation.
01:B52E   8  16   LDA $0001,X
01:B531   8  16   CMP #$02          ; Require main state two.
01:B533   8  16   BNE $01:B53A
01:B535   8  16   LDA $0030,X       ; The parent marker must be zero.
01:B538   8  16   BEQ $01:B53F
01:B53A   8  16   LDA #$0A          ; Missing attachment can also arrive with X8. This path uses no indices.
01:B53C   8  16   STA $01           ; Set main $0A and return without performing cleanup yet.
01:B53E   8  16   RTL
```

### 01:B53F

Normalize link indices and dispatch by action.

```asm
; Source    M   X   Instruction       Interpretation
01:B53F   8  16   SEP #$10          ; Successful link checks restore byte indices.
01:B541   8   8   INC $3B           ; Increment the local age before the indexed jump. The disc joins here with X8.
01:B543   8   8   LDX $02
01:B545   8   8   JMP ($B548,X)     ; Use +$02 as the byte offset in the ten-word action table.
```

### 01:B55C

Extend on odd ages.

```asm
; Source    M   X   Instruction       Interpretation
01:B55C   8   8   LDA $3B
01:B55E   8   8   BIT #$01
01:B560   8   8   BEQ $01:B574      ; Even ages bypass the extent change.
01:B562   8   8   LDA $38
01:B564   8   8   CMP #$0A
01:B566   8   8   BMI $01:B572      ; Values below ten in the normal range increment at $01:B572.
01:B568   8   8   LDA #$78
01:B56A   8   8   STA $3C           ; On the next odd check after ten, seed a 120-call wait.
01:B56C   8   8   INC $02
01:B56E   8   8   INC $02           ; Move to action two.
01:B570   8   8   BRA $01:B574      ; Still recompute the straight position in the transition call.
```

### 01:B572

Increase the extent and use the shared straight attachment test.

```asm
; Source    M   X   Instruction       Interpretation
01:B572   8   8   INC $38           ; Each unit adds eight pixels.
01:B574   8   8   INC $0A28         ; Count a held pose update in the player record.
01:B577   8   8   JSR $8C2F         ; Recompute the current firing socket without changing the coordinates on a miss.
01:B57A   8   8   BCC $01:B595      ; Carry clear uses the attached path.
01:B57C   8   8   LDA #$08
01:B57E   8   8   STA $02           ; A miss requests free flight.
01:B580   8   8   REP #$20
01:B582  16   8   LDA #$F800
01:B585  16   8   JSL $018CA4       ; Direct the straight release along the stored facing.
01:B589  16   8   STA $1A
01:B58B  16   8   STZ $1C
01:B58D  16   8   LDA #$0040
01:B590  16   8   STA $1E           ; Set acceleration pair $0040, replacing both initial bytes.
01:B592  16   8   JMP $B697         ; Test the old visibility without taking a motion step on the release call.
```

### 01:B595

Compute the straight attached position.

```asm
; Source    M   X   Instruction       Interpretation
01:B595   8   8   REP #$20
01:B597  16   8   LDA $38
01:B599  16   8   AND #$00FF        ; Mask out the neighboring angle.
01:B59C  16   8   ASL A
01:B59D  16   8   ASL A
01:B59E  16   8   ASL A             ; Three shifts multiply the extent by eight.
01:B59F  16   8   BIT $10           ; Word BIT at +$10 samples bit 6 of +$11 for V.
01:B5A1  16   8   BVS $01:B5A7
01:B5A3  16   8   EOR #$FFFF        ; Negate the offset for a leftward shot.
01:B5A6  16   8   INC A
01:B5A7  16   8   CLC
01:B5A8  16   8   ADC $05           ; Add to the freshly sampled socket.
01:B5AA  16   8   STA $05
01:B5AC  16   8   JSL $04B94A       ; Advance the control sequence.
01:B5B0  16   8   JSL $04BCA2       ; Service the updated selector.
01:B5B4  16   8   JML $02D636       ; Refresh visibility after placement.
```

### 01:B5B8

Wait for steering or a timeout.

```asm
; Source    M   X   Instruction       Interpretation
01:B5B8   8   8   INC $0A28
01:B5BB   8   8   DEC $3C           ; Decrement before reading input.
01:B5BD   8   8   BEQ $01:B5F2      ; Zero wins over every steering request on this call.
01:B5BF   8   8   LDA $0A0F         ; Sample the held directional byte.
01:B5C2   8   8   BIT #$0C
01:B5C4   8   8   BEQ $01:B5D0      ; Neither vertical bit resumes the ordinary socket test.
01:B5C6   8   8   LDX #$20
01:B5C8   8   8   STX $38           ; Set the turn count to 32.
01:B5CA   8   8   BIT #$08
01:B5CC   8   8   BNE $01:B5D2      ; Bit 3 wins if both vertical bits are set.
01:B5CE   8   8   BRA $01:B5E2
```

### 01:B5D0

Continue the undirected wait.

```asm
; Source    M   X   Instruction       Interpretation
01:B5D0   8   8   BRA $01:B577      ; Resume the straight path after the pose count increment.
```

### 01:B5D2

Select the up-input direction.

```asm
; Source    M   X   Instruction       Interpretation
01:B5D2   8   8   BIT $11
01:B5D4   8   8   BVS $01:B5E6      ; Right facing selects the negative step.
01:B5D6   8   8   LDA #$04
01:B5D8   8   8   STA $02
01:B5DA   8   8   LDA #$02
01:B5DC   8   8   STA $3A           ; Otherwise store +2.
01:B5DE   8   8   JML $02D636       ; Only refresh on this transition, with no socket sample.
```

### 01:B5E2

Select the down-input direction or opposite up turn.

```asm
; Source    M   X   Instruction       Interpretation
01:B5E2   8   8   BIT $11
01:B5E4   8   8   BVS $01:B5D6      ; Right facing selects +2 for down.
01:B5E6   8   8   LDA #$04
01:B5E8   8   8   STA $02
01:B5EA   8   8   LDA #$FE
01:B5EC   8   8   STA $3A           ; Store -2 in the wrapped angle step.
01:B5EE   8   8   JML $02D636       ; Leave the last coordinates in place this call.
```

### 01:B5F2

Time out the hold.

```asm
; Source    M   X   Instruction       Interpretation
01:B5F2   8   8   LDA #$0A
01:B5F4   8   8   STA $38           ; Reset extent to ten.
01:B5F6   8   8   LDA #$06
01:B5F8   8   8   STA $02           ; Start retraction without moving on the expiry call.
01:B5FA   8   8   JML $02D636
```

### 01:B5FE

Step the orbit before resolving the player socket.

```asm
; Source    M   X   Instruction       Interpretation
01:B5FE   8   8   INC $0A28
01:B601   8   8   LDA $3B
01:B603   8   8   BIT #$01
01:B605   8   8   BEQ $01:B61C      ; Even ages skip the angle and turn count changes.
01:B607   8   8   DEC $38           ; Consume one of 32 turns on odd ages.
01:B609   8   8   BNE $01:B613
01:B60B   8   8   INC $02
01:B60D   8   8   INC $02           ; Enter retraction when the count expires.
01:B60F   8   8   LDA #$0A
01:B611   8   8   STA $38           ; Restore the ten-step extent but still finish this orbit update.
01:B613   8   8   LDA $39
01:B615   8   8   CLC
01:B616   8   8   ADC $3A           ; Add the signed byte step.
01:B618   8   8   AND #$3F          ; Wrap into even offsets zero through $3E.
01:B61A   8   8   STA $39
01:B61C   8   8   JSR $8C2F         ; Try to refresh the player's firing point.
01:B61F   8   8   BCC $01:B63B      ; Success takes the attached branch.
01:B621   8   8   LDA $39
01:B623   8   8   ASL A             ; Double the byte offset to address velocity pairs with a four-byte stride.
01:B624   8   8   TAX
01:B625   8   8   REP #$20
01:B627  16   8   LDA $E18E,X       ; Read signed X from bank $06.
01:B62A  16   8   ASL A             ; Double the Q8 launch component.
01:B62B  16   8   STA $1A
01:B62D  16   8   LDA $E190,X       ; Load the matching Y word.
01:B630  16   8   ASL A
01:B631  16   8   STA $1C           ; The integrator subtracts this signed velocity from world Y.
01:B633  16   8   SEP #$20
01:B635   8   8   LDA #$08
01:B637   8   8   STA $02           ; Enter free flight without replacing the acceleration bytes here.
01:B639   8   8   BRA $01:B665      ; Join the sequence update with byte A.
```

### 01:B63B

Apply the signed offset pair for the attached orbit.

```asm
; Source    M   X   Instruction       Interpretation
01:B63B   8   8   LDY $39           ; Use the even angle without doubling.
01:B63D   8   8   REP #$20
01:B63F  16   8   LDA $BA86,Y       ; Read signed X from $06:BA86 plus angle.
01:B642  16   8   AND #$00FF
01:B645  16   8   BIT #$0080
01:B648  16   8   BEQ $01:B64D
01:B64A  16   8   ORA #$FF00        ; Extend the negative byte through the word.
01:B64D  16   8   CLC
01:B64E  16   8   ADC $05
01:B650  16   8   STA $05           ; Store the new world X.
01:B652  16   8   LDA $BA87,Y       ; Read the signed Y neighbor.
01:B655  16   8   AND #$00FF
01:B658  16   8   BIT #$0080
01:B65B  16   8   BEQ $01:B660
01:B65D  16   8   ORA #$FF00
01:B660  16   8   CLC
01:B661  16   8   ADC $08
01:B663  16   8   STA $08           ; Store the new Y.
01:B665  16   8   JSL $04B94A       ; The attached path has M16. The detached branch has M8. Both services preserve caller widths.
01:B669  16   8   JSL $04BCA2       ; Service a pending selector change.
01:B66D  16   8   JML $02D636       ; Refresh the current position.
```

### 01:B671

Test the remaining straight length on odd updates.

```asm
; Source    M   X   Instruction       Interpretation
01:B671   8   8   INC $0A28
01:B674   8   8   LDA $3B
01:B676   8   8   BIT #$01
01:B678   8   8   BEQ $01:B686      ; Even updates still resample the attachment.
01:B67A   8   8   LDA $38
01:B67C   8   8   BNE $01:B684      ; A nonzero extent decrements at $01:B684.
01:B67E   8   8   LDA #$0A
01:B680   8   8   STA $01           ; Zero schedules retirement on the following main dispatch.
01:B682   8   8   BRA $01:B686      ; Even this branch still revisits the attachment code.
```

### 01:B684

Finish the retraction update.

```asm
; Source    M   X   Instruction       Interpretation
01:B684   8   8   DEC $38           ; Remove one eight-pixel step.
01:B686   8   8   JMP $B577         ; Resume the shared socket check.
```

### 01:B689

Integrate free flight before reading visibility.

```asm
; Source    M   X   Instruction       Interpretation
01:B689   8   8   JSL $02D6F8       ; Subtract both stored accelerations from the velocities before integrating.
01:B68D   8   8   JSL $04B94A       ; Advance the sequence.
01:B691   8   8   JSL $04BCA2       ; Service the selected change.
01:B695   8   8   BRA $01:B697      ; Join the straight-release visibility test.
```

### 01:B697

Check the previous visibility state.

```asm
; Source    M   X   Instruction       Interpretation
01:B697   8   8   SEP #$20          ; The straight miss path enters with M16. Both paths normalize to M8 here.
01:B699   8   8   LDA $0E           ; This byte was masked by the scanner, but no new bounds check has run on the free step.
01:B69B   8   8   BNE $01:B6A2
01:B69D   8   8   LDA #$0A
01:B69F   8   8   STA $01           ; A zero result schedules main $0A without refreshing visibility.
01:B6A1   8   8   RTL
```

### 01:B6A2

Refresh after an accepted old state.

```asm
; Source    M   X   Instruction       Interpretation
01:B6A2   8   8   JML $02D636       ; The current coordinates can clear +$0E for a later call.
```

### 01:B6A6

Hub action.

```asm
; Source    M   X   Instruction       Interpretation
01:B6A6   8   8   JSL $04B94A       ; Advance while the link checks hold.
01:B6AA   8   8   JML $02D636       ; Refresh at this link's own socket.
```

### 01:B6AE

Cable extension.

```asm
; Source    M   X   Instruction       Interpretation
01:B6AE   8   8   REP #$10
01:B6B0   8  16   LDX $0C
01:B6B2   8  16   LDA $0002,X       ; Read the parent's action.
01:B6B5   8  16   CMP #$00
01:B6B7   8  16   BNE $01:B6D5      ; A changed action enters the next link phase immediately.
01:B6B9   8  16   LDA $0038,X
01:B6BC   8  16   SEC
01:B6BD   8  16   SBC #$02          ; Subtract two from the parent extent.
01:B6BF   8  16   BPL $01:B6C2
01:B6C1   8  16   RTL               ; Skip submission for an extent below two.
```

### 01:B6C2

Translate an extended length to a cable selector.

```asm
; Source    M   X   Instruction       Interpretation
01:B6C2   8  16   CLC
01:B6C3   8  16   ADC #$1E          ; Add $1E to extent minus two.
01:B6C5   8  16   CMP $17
01:B6C7   8  16   BEQ $01:B6D1      ; Skip the change if the selector matches.
01:B6C9   8  16   ORA #$80
01:B6CB   8  16   STA $17           ; Set bit 7 when requesting a change.
01:B6CD   8  16   JSL $04BCA2       ; Service the selector with wide indices.
01:B6D1   8  16   JML $02D636       ; Submit the cable.
```

### 01:B6D5

Switch to the waiting cable.

```asm
; Source    M   X   Instruction       Interpretation
01:B6D5   8  16   INC $02
01:B6D7   8  16   INC $02           ; Advance the action to $0E.
01:B6D9   8  16   LDA #$06
01:B6DB   8  16   JSL $04B967       ; Set sequence six.
01:B6DF   8  16   JSL $04BCA2       ; Continue straight into the wait test.
```

### 01:B6E3

Test whether the owner still waits.

```asm
; Source    M   X   Instruction       Interpretation
01:B6E3   8  16   REP #$10
01:B6E5   8  16   LDX $0C
01:B6E7   8  16   LDA $0002,X
01:B6EA   8  16   CMP #$02          ; Action two keeps this selector.
01:B6EC   8  16   BNE $01:B6F2      ; A mismatch immediately advances to the rotation test.
01:B6EE   8  16   JML $02D636       ; Return through the queue service.
```

### 01:B6F2

Enter the cable rotation test.

```asm
; Source    M   X   Instruction       Interpretation
01:B6F2   8  16   INC $02
01:B6F4   8  16   INC $02           ; Increment twice to action $10 and fall through.
```

### 01:B6F6

Follow the owner's angle while it rotates.

```asm
; Source    M   X   Instruction       Interpretation
01:B6F6   8  16   REP #$10
01:B6F8   8  16   LDX $0C
01:B6FA   8  16   LDA $0002,X
01:B6FD   8  16   CMP #$04          ; Require parent action four.
01:B6FF   8  16   BNE $01:B71C      ; A mismatch continues to the retraction check this call.
01:B701   8  16   LDA #$40
01:B703   8  16   TRB $11           ; Force horizontal flip clear.
01:B705   8  16   LDA $0039,X
01:B708   8  16   LSR A             ; Halve the even angle.
01:B709   8  16   CLC
01:B70A   8  16   ADC #$2A          ; Add $2A to obtain the absolute cable selector.
01:B70C   8  16   CMP $A2           ; Compare against direct page +$A2, outside this slot. ORA immediately supersedes the Z result.
01:B70E   8  16   ORA #$80          ; Setting bit 7 guarantees a nonzero byte.
01:B710   8  16   BEQ $01:B718      ; This branch cannot be taken with eight-bit A.
01:B712   8  16   STA $17           ; Publish a pending selector even if the angle was unchanged.
01:B714   8  16   JSL $04BCA2       ; Service it on every such cable update.
01:B718   8  16   JML $02D636
```

### 01:B71C

Advance to cable retraction.

```asm
; Source    M   X   Instruction       Interpretation
01:B71C   8  16   INC $02
01:B71E   8  16   INC $02           ; Fall through to action $12.
```

### 01:B720

Test owner retraction.

```asm
; Source    M   X   Instruction       Interpretation
01:B720   8  16   REP #$10
01:B722   8  16   LDX $0C
01:B724   8  16   LDA $0002,X
01:B727   8  16   CMP #$06
01:B729   8  16   BNE $01:B74C      ; Unexpected owner actions retire the cable.
01:B72B   8  16   LDA $0011,X
01:B72E   8  16   STA $11           ; Copy orientation back from the owner.
01:B730   8  16   LDA $0038,X
01:B733   8  16   SEC
01:B734   8  16   SBC #$02          ; Subtract two from the current extent.
01:B736   8  16   BPL $01:B739
01:B738   8  16   RTL               ; Skip submission when the cable is too short.
```

### 01:B739

Reuse the straight cable expression.

```asm
; Source    M   X   Instruction       Interpretation
01:B739   8  16   CLC
01:B73A   8  16   ADC #$1E          ; Selector is $1C plus extent.
01:B73C   8  16   CMP $17
01:B73E   8  16   BEQ $01:B748      ; Unchanged selectors bypass the update.
01:B740   8  16   ORA #$80
01:B742   8  16   STA $17
01:B744   8  16   JSL $04BCA2       ; Consume a new selector only on change.
01:B748   8  16   JML $02D636
```

### 01:B74C

Stop following the parent.

```asm
; Source    M   X   Instruction       Interpretation
01:B74C   8  16   LDA #$0A
01:B74E   8  16   STA $01           ; Request retirement.
01:B750   8  16   STZ $02           ; Clear the link action.
01:B752   8  16   RTL
```

### 01:B753

Main state six resumes the ordinary check.

```asm
; Source    M   X   Instruction       Interpretation
01:B753   8   8   STZ $30           ; Clear the link marker.
01:B755   8   8   LDA #$02
01:B757   8   8   STA $01           ; Set main two.
01:B759   8   8   JMP $B521         ; Re-enter the action dispatcher in this call.
```

### 01:B75C

Main states four and eight share a reaction.

```asm
; Source    M   X   Instruction       Interpretation
01:B75C   8   8   LDA #$08
01:B75E   8   8   STA $02           ; Select free flight.
01:B760   8   8   REP #$20
01:B762  16   8   LDA #$0800
01:B765  16   8   STA $1C           ; Set positive vertical Q8 speed $0800.
01:B767  16   8   JSL $018CA4       ; Choose the opposite horizontal direction from straight release.
01:B76B  16   8   STA $1A           ; Keep the prior acceleration pair.
01:B76D  16   8   SEP #$20
01:B76F   8   8   JSR $B775         ; Attempt a secondary effect before motion.
01:B772   8   8   JMP $B521         ; Re-enter action dispatch without changing main state here.
```

### 01:B775

Try a small-pool effect on reaction.

```asm
; Source    M   X   Instruction       Interpretation
01:B775   8   8   PHP
01:B776   8   8   SEP #$20
01:B778   8   8   REP #$10
01:B77A   8  16   JSL $02D859       ; Allocate from the independent forty-slot pool.
01:B77E   8  16   BNE $01:B7A7      ; A miss goes straight to status restoration with byte A.
01:B780   8  16   LDA #$88
01:B782   8  16   STA $0000,X       ; Set activity $88.
01:B785   8  16   LDA #$10
01:B787   8  16   STA $000A,X       ; Use family one ID $10.
01:B78A   8  16   LDA #$2D
01:B78C   8  16   STA $000B,X       ; Use subtype $2D.
01:B78F   8  16   LDA $11
01:B791   8  16   EOR #$40          ; Toggle horizontal orientation.
01:B793   8  16   STA $0011,X
01:B796   8  16   LDA $18
01:B798   8  16   STA $0018,X
01:B79B   8  16   REP #$20
01:B79D  16  16   LDA $33           ; Use saved X rather than the current integer origin.
01:B79F  16  16   STA $0005,X
01:B7A2  16  16   LDA $35           ; Use saved Y.
01:B7A4  16  16   STA $0008,X
01:B7A7  16  16   PLP               ; Restore caller status even on a failed allocation.
```

### 01:B7A8

Return to the reaction.

```asm
; Source    M   X   Instruction       Interpretation
01:B7A8   8   8   RTS               ; Caller uses byte registers.
```

### 01:B7A9

Retire one record.

```asm
; Source    M   X   Instruction       Interpretation
01:B7A9   8   8   DEC $0A0D         ; Debit the player's primary count.
01:B7AC   8   8   DEC $0A55         ; Debit the player's secondary count.
01:B7AF   8   8   DEC $1F35         ; Debit the global count.
01:B7B2   8   8   JML $02D933       ; Clear the slot with the larger record cleanup service.
```

### 02:D933

Clear a weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activity and main state.
02:D937  16   8   STZ $02           ; Clear both action bytes.
02:D939  16   8   STZ $0E           ; Clear visibility and marker.
02:D93B  16   8   STZ $2C           ; Also clear the +$2C word. Neither the pointer at +$20 nor velocity is cleared here.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D8C4

Find a free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Start each search from $10D8.
02:D8C9  16  16   LDA $0000,X       ; Both header bytes must be zero.
02:D8CC  16  16   BEQ $02:D8C1      ; Return Z set on the first match.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance by $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Stop before $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Return one with Z clear and 16-bit indices.
02:D8DD   8  16   RTL
```

### 02:D8C1

Return a free weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and byte A while retaining 16-bit X.
02:D8C3   8  16   RTL
```

### 01:8C2F

Resolve the current player attachment.

```asm
; Source    M   X   Instruction       Interpretation
01:8C2F   8   8   REP #$30
01:8C31  16  16   LDA $09EF
01:8C34  16  16   AND #$007F        ; Mask the player's selector to seven bits.
01:8C37  16  16   TAX
01:8C38  16  16   LDA $399000,X     ; Read a byte offset from the long-indexed table.
01:8C3C  16  16   AND #$00FF
01:8C3F  16  16   TAX
01:8C40  16  16   BNE $01:8C45      ; A nonzero entry identifies the coordinate pair.
01:8C42  16  16   SEC               ; Return carry set with the previous coordinates untouched.
01:8C43  16  16   BRA $01:8C79
```

### 01:8C45

Place an attached record using signed offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:8C45  16  16   LDA $399064,X     ; Read the signed vertical offset.
01:8C49  16  16   AND #$00FF
01:8C4C  16  16   BIT #$0080
01:8C4F  16  16   BEQ $01:8C54
01:8C51  16  16   ORA #$FF00
01:8C54  16  16   CLC
01:8C55  16  16   ADC $09E0         ; Add to player Y.
01:8C58  16  16   STA $08           ; Preserve the fraction.
01:8C5A  16  16   LDA $399065,X     ; Read the signed horizontal offset.
01:8C5E  16  16   AND #$00FF
01:8C61  16  16   BIT #$0080
01:8C64  16  16   BEQ $01:8C69
01:8C66  16  16   ORA #$FF00
01:8C69  16  16   BIT $09E8         ; Player +$11 bit 6 negates it independently of the disc's original facing.
01:8C6C  16  16   BVC $01:8C72
01:8C6E  16  16   EOR #$FFFF
01:8C71  16  16   INC A
01:8C72  16  16   CLC
01:8C73  16  16   ADC $09DD         ; Add to player X.
01:8C76  16  16   STA $05
01:8C78  16  16   CLC               ; Signal success.
01:8C79  16  16   SEP #$30          ; Always return byte widths.
01:8C7B   8   8   RTS
```

### 01:8CA4

Apply the record's horizontal orientation.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP
01:8CA5  16   8   REP #$20
01:8CA7  16   8   BIT $10           ; Read bit 6 of +$11 through word BIT.
01:8CA9  16   8   BVC $01:8CB1      ; Clear leaves the signed input intact.
01:8CAB  16   8   EOR #$FFFF        ; Negate the word for set bit 6.
01:8CAE  16   8   INC A
01:8CAF  16   8   PLP
```

### 01:8CB0

Return the negated speed.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; Restore M16 from the disc caller.
```

### 01:8CB1

Preserve the unmodified speed.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Restore the caller's status.
```

### 01:8CB2

Return the unmodified speed.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; These disc callers use 16-bit A.
```

### 02:D6F8

Apply both acceleration bytes before free movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Isolate the unsigned low byte at +$1E.
02:D701  16   8   SBC $1C           ; Form acceleration minus vertical velocity.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Negation produces old vertical velocity minus acceleration.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Isolate the high acceleration byte at +$1F.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Save old horizontal velocity minus that byte.
02:D717  16   8   BRA $02:D78F      ; Continue with signed Q8 integration.
```

### 02:D78F

Integrate the updated velocities.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add X speed into the fraction and low pixel byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate signed carry.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract Y speed from the fraction and low pixel byte.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate signed borrow.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore the status saved by the acceleration helper.
```

### 02:D7C1

Finish free integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Return with the action's byte widths.
```

### 04:A44A

Locate a candidate for the original disc.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; The same allocator later serves both link requests. It returns 16-bit indices.
```

### 04:A44E

Test the builder before activating the original record.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; Failure bypasses the debit.
04:A450   8  16   JSR $A4CA         ; Invoke the shared shot builder.
04:A453   8  16   BEQ $04:A4C5      ; Reject a zero result flag.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Save the type plus one before the late player gate.
04:A459   8  16   JSR $B829
04:A45C   8  16   BIT $87
04:A45E   8  16   BVC $04:A470
04:A460   8  16   LDA #$40
04:A462   8  16   TRB $87
04:A464   8  16   LDA $33
04:A466   8  16   CMP #$12
04:A468   8  16   BEQ $04:A470
04:A46A   8  16   LDA #$03
04:A46C   8  16   JSL $01802B
04:A470   8  16   LDA $3D           ; The activation check is later than the builder.
04:A472   8  16   BNE $04:A4C5
04:A474   8  16   INC $35           ; Count the disc once in the player header.
04:A476   8  16   INC $0000,X       ; Increment the slot activity.
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000        ; Start with a zero subtype.
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E      ; The nonzero blade selection preserves zero.
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; Store disc subtype zero.
04:A492   8  16   LDA $1F1E
04:A495   8  16   AND #$FF
04:A497   8  16   TAY
04:A498   8  16   LDA $B3DB,Y       ; Consult the post-launch policy by type plus one.
```

### 04:A4CA

Check request and existing occupancy before remapping.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; A zero request bypasses the extra restrictions.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7
04:A4D2   8  16   LDA $33           ; Read the selection.
04:A4D4   8  16   BEQ $04:A4F7
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0      ; The charged blade path requires no outstanding primary count.
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; Both auxiliary restrictions must be clear.
04:A4F0   8  16   LDA #$00          ; A denied request returns with Z set.
04:A4F2   8  16   RTS
```

### 04:A4F3

Select the charged weapon ID in the builder.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0
04:A4F7   8  16   TXY               ; Preserve the candidate slot in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X       ; Read the provisional type.
04:A50A   8  16   STA $000A,Y       ; Write it before testing the special-weapon selection.
04:A50D   8  16   BNE $04:A51C
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y
04:A521   8  16   LDA $33           ; Selection zero bypasses the special remap.
04:A523   8  16   BEQ $04:A54A
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; A set bit 3 bypasses the usual debit routine.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; The ordinary route calls the energy helper.
04:A532   8  16   BCS $04:A553      ; Carry set rejects the launch.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A             ; Selection eight gives column four.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add the row displacement from the debit routine.
04:A541   8  16   TAX               ; TAX is wide and requires a zero hidden high byte for this row.
04:A542   8  16   LDA $B38B,X       ; Column four plus $0B selects $06:B39A, value $13.
04:A545   8  16   BMI $04:A553
04:A547   8  16   STA $000A,Y       ; Replace the provisional type.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; Restore the candidate X and return its nonzero flag.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:A55A

Debit the selected weapon and choose the charged row.

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8  16   PHY
04:A55B   8  16   PHP
04:A55C   8  16   REP #$20
04:A55E  16  16   SEP #$10
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006         ; Keep the low request byte.
04:A566  16   8   LDX $0A0B         ; Load the player's even selection.
04:A569  16   8   BEQ $04:A5D0
04:A56B  16   8   LDA $B352,X       ; Selection eight reads a base cost of $0100.
04:A56E  16   8   STA $0002
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F
04:A57C  16   8   LSR $0002         ; Halve the initial cost only on the tested two-bit match.
04:A57F  16   8   LDA $1FB9,X
04:A582  16   8   AND #$3FFF
04:A585  16   8   BEQ $04:A5D4      ; A zero low fourteen-bit reserve goes to failure.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002
04:A58B  16   8   BPL $04:A590      ; An insufficient nonzero reserve saturates at zero.
04:A58D  16   8   LDA #$0000
04:A590  16   8   ORA #$C000
04:A593  16   8   STA $1FB9,X
04:A596  16   8   STZ $0004         ; Default to the ordinary row.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004        ; Request four takes the extra debit.
04:A5A2  16   8   BNE $04:A5D0
04:A5A4  16   8   LDA $B368,X       ; Selection eight reads $0200 here.
04:A5A7  16   8   STA $0002
04:A5AA  16   8   LDA $1FD1
04:A5AD  16   8   BIT #$0001
04:A5B0  16   8   BEQ $04:A5B5
04:A5B2  16   8   LSR $0002         ; Bit zero alone halves the extra cost.
04:A5B5  16   8   LDA $1FB9,X
04:A5B8  16   8   AND #$3FFF
04:A5BB  16   8   SEC
04:A5BC  16   8   SBC $0002
04:A5BF  16   8   BPL $04:A5C4
04:A5C1  16   8   LDA #$0000
04:A5C4  16   8   ORA #$C000
04:A5C7  16   8   STA $1FB9,X       ; Store the saturated balance with both high flags set.
04:A5CA  16   8   LDA #$000B
04:A5CD  16   8   STA $0004         ; Select row $0B even if the balance reached zero.
04:A5D0  16   8   PLP               ; Restore wide indices before pulling Y.
```

### 04:A5D1

Return builder debit success.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8  16   PLY
04:A5D2   8  16   CLC               ; Clear carry after restoring flags.
04:A5D3   8  16   RTS
```

### 04:A5D4

Restore the saved widths after a rejected debit.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; No reserve was available.
```

### 04:A5D5

Return failure.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8  16   PLY
04:A5D6   8  16   SEP #$03          ; Return both C and Z set.
04:A5D8   8  16   RTS
```

### 02:D636

Refresh the slot using the new integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Horizontal acceptance is -32 through 287 relative to camera X.
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Vertical acceptance is -32 through 255.
02:D654  16   8   BCC $02:D65B
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Rejection clears visibility without touching the main state.
02:D65A   8   8   RTL
```

### 02:D65B

Publish the new visibility flags.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; The next scan masks $81 down to one.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Submit by the record's queue index.
```

## Sources

- `docs/parity/x3-spinning-blade/README.md`
- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/enemies/native/x3-weapon-scan.md`
- `MegaEDXCore/Research/mmx3-weapon-scan.json`
- `XSharp/Engine/Players/X3ChargedBladeControl.cs`
- `XSharp/Engine/Entities/Weapons/X3SpinningBladeWeapon.Charged.cs`
- `XSharp/Engine/Entities/Weapons/X3SpinningBladeWeapon.cs`
- `XSharp.Tests/SpinningBladeTests.cs`

## Open questions

- Static arithmetic exposes a candidate divergence. X3ChargedBladeControl.Step adds constant velocity in Free. The straight miss at $01:B590 writes word $0040. On the next free step native Y speed falls from zero to -64 and world Y increases by 64 subpixels. Rotation loss leaves $E000 on the reviewed path. A launch at angle two gives X speed 248. The next native step subtracts 224 and moves by 24 subpixels in X. ChargedBladeTurnsBothWaysThenRetractsOrReleasesFromTheCurrentAngle expects a full 248 there. Both managed motion tables matched the 64 displacement bytes and 128 launch bytes. Confirm acceleration retention, external calls and pool scheduling with a trace.
- Managed links retire on a missing or detached leader. Native links inspect the current player socket and parent main state and marker, with separate cable phase tests. Check stale links, hub lifetime, visibility loss, action transitions and slot reuse. Main states four and eight can re-enter free action without setting main two here. Their trigger and duration are external.
- Indexed ROM words assume normal DBR $06. The launcher row calculation assumes zero hidden high accumulator byte on transfer to X. The contact catalog also registered in HunterBaseStudio covers receiver scans. It does not prove whole-weapon parity. No run, asset extraction or emulator result is claimed.
