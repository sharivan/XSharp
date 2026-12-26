# X2 — Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss

Entry `$07:B5E8` at file offset `$03B5E8` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. On return from the action, a 16-bit BIT at +$39 selects the shell by bit six of +$3A, independently of facing. Attached armor gets row zero first. Separation skips it and shelter suppresses the exposed pass. The normal exposed shape then selects row seven or five. A pending two-point wall impact consumes that entire second opportunity. Terminal responses and the ordinary terrain tail remain in x2-crystal-snail and x2-shared-07bd72.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$02 | 1 | Even combat byte offset used without scaling. | `07:B5E5` |
| Type 3 ID $1D at D | +$03 | 1 | Idle and recoil use one-byte latches. | `07:B6C0`, `07:B6C4`, `07:B7A2`, `07:B7A6` |
| Type 3 ID $1D at D | +$1A | 2 | Horizontal recoil velocity in 8.8 units. | `07:B7B7` |
| Type 3 ID $1D at D | +$1C | 2 | Upward recoil velocity in the same units. | `07:B7BC` |
| Type 3 ID $1D at D | +$20 | 2 | Descriptor in data bank $06, replaced before the exposed pass. | `07:B5F4`, `07:B615` |
| Type 3 ID $1D at D | +$27 | 1 | Raw HP during forced wall damage. | `07:C011`, `07:C016`, `07:C01C` |
| Type 3 ID $1D at D | +$28 | 1 | Response row. Zero for the armor, seven or five for the body. | `07:B5FC`, `07:B621` |
| Type 3 ID $1D at D | +$33 | 1 | Idle countdown loaded on first visit. | `07:B6C8` |
| Type 3 ID $1D at D | +$38 | 1 | Hurt timer used by the receiver and idle policy. | `07:B61B`, `07:B6DE` |
| Type 3 ID $1D at D | +$39 | 1 | Pending facing. Word BIT $38 reads this bit six. | `07:B7A8`, `07:B7B0` |
| Type 3 ID $1D at D | +$3A | 1 | Bit seven detached, bit six sheltered, bit one pending wall damage. | `07:B5ED`, `07:B5F8`, `07:C009`, `07:C00F`, `07:B6CC`, `07:B6D7`, `07:B7C2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B6A6` | `C0 B6` | `07` | `07:B6C0` | `07:B5E5` | Combat idle offset $00. |
| `07:B6AA` | `A2 B7` | `07` | `07:B7A2` | `07:B5E5` | Combat offset four selects recoil. |
| `07:B5EB` | `28 C6` | `06` | `06:C628` | `07:B5EA` | Attached armor while open. |
| `07:B5F2` | `14 C6` | `06` | `06:C614` | `07:B5F1` | Sheltered armor. |
| `07:B613` | `1E C6` | `06` | `06:C61E` | `07:B612` | Exposed body. |
| `07:B5FF` | `52 D7 08` | encoded | `08:D752` | `07:B5FE` | Resolve shell contact with the player first. |
| `07:B603` | `9A D7 08` | encoded | `08:D79A` | `07:B602` | Scan eligible weapons from the beginning. Reflection returns V set to $07:B606 for the push latch. |
| `07:B624` | `07 C0` | `07` | `07:C007` | `07:B623` | Consume a pending ejection wall loss. |
| `07:B6D3` | `90 C6 08` | encoded | `08:C690` | `07:B6D2` | Initialize the chosen program. |
| `07:B6DC` | `AA BE` | `07` | `07:BEAA` | `07:B6DB` | Choose jumping or running from shell terrain and frame parity. |
| `07:B7A9` | `B4 BD` | `07` | `07:BDB4` | `07:B7A8` | Compare the unsigned player and body X and publish pending facing. |
| `07:B7C9` | `90 C6 08` | encoded | `08:C690` | `07:B7C8` | Begin the selected recoil without integrating yet. |
| `07:B7D5` | `73 C6 08` | encoded | `08:C673` | `07:B7D4` | The marker test at $07:B7CF passed. Advance the program. |
| `07:B7D9` | `19 D9 00` | encoded | `00:D919` | `07:B7D8` | Subtract gravity and integrate. |
| `07:B7DD` | `8E BD` | `07` | `07:BD8E` | `07:B7DC` | Apply the entry limiter to the vertical high byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B5E5

Link idle and recoil words to the existing dispatcher and choose the armor receiver.

```asm
; Source    M   X   Instruction       Interpretation
07:B5E5   8   8   JSR ($B6A6,X)     ; Use the even action index selected before the call. Flags and action fields can change before contact.
07:B5E8   8   8   REP #$20          ; Widen A on return so BIT reaches into the next byte.
07:B5EA  16   8   LDA #$C628        ; Attached open-shell descriptor.
07:B5ED  16   8   BIT $39           ; V comes from bit six of +$3A. Bit six of +$39 would indicate pending facing.
07:B5EF  16   8   BVC $07:B5F4      ; An open shell retains $C628.
07:B5F1  16   8   LDA #$C614        ; Select the sheltered descriptor.
07:B5F4  16   8   STA $20           ; Install the selected word before testing separation.
07:B5F6  16   8   SEP #$20          ; Restore byte A.
07:B5F8   8   8   BIT $3A           ; N now comes directly from +$3A.
07:B5FA   8   8   BMI $07:B60C      ; Detached skips both shell contact calls.
07:B5FC   8   8   STZ $28           ; Set row zero.
07:B5FE   8   8   JSL $08D752       ; Resolve shell contact with the player first.
07:B602   8   8   JSL $08D79A       ; Scan eligible weapons from the beginning. Reflection returns V set to $07:B606 for the push latch.
```

### 07:B610

Unless sheltered, expose the body and give the pending wall impact priority.

```asm
; Source    M   X   Instruction       Interpretation
07:B610   8   8   REP #$20          ; Entry from V clear at $07:B60E. Widen A.
07:B612  16   8   LDA #$C61E        ; Exposed receiver and final terrain descriptor.
07:B615  16   8   STA $20           ; Replace the shell pointer.
07:B617  16   8   SEP #$20          ; Return to byte A.
07:B619   8   8   LDA #$07          ; Default response row seven.
07:B61B   8   8   LDX $38           ; Test the remaining hurt countdown before its later decrement.
07:B61D   8   8   BEQ $07:B621      ; Zero keeps the ordinary row.
07:B61F   8   8   LDA #$05          ; Select the restricted row five.
07:B621   8   8   STA $28           ; Publish the row before the impact check.
07:B623   8   8   JSR $C007         ; Consume a pending ejection wall loss.
07:B626   8   8   BEQ $07:B62C      ; Z set reaches ordinary player and weapon contact.
07:B628   8   8   BPL $07:B666      ; A positive remainder joins the shared recoil path.
07:B62A   8   8   BRA $07:B638      ; A negative result goes directly to defeat.
```

### 07:C007

Consume a pending wall impact exactly once.

```asm
; Source    M   X   Instruction       Interpretation
07:C007   8   8   LDA $3A           ; Read the current separation and shell flags.
07:C009   8   8   BIT #$02          ; Immediate BIT changes Z only.
07:C00B   8   8   BEQ $07:C020      ; A clear bit returns with Z set even when A contains other bits.
07:C00D   8   8   LDA #$02          ; Load the one-shot bit mask.
07:C00F   8   8   TRB $3A           ; Clear the trigger without disturbing separation.
07:C011   8   8   LDA $27           ; Read the raw HP byte without clearing bit seven.
07:C013   8   8   SEC
07:C014   8   8   SBC #$02          ; Subtract exactly two with carry set.
07:C016   8   8   STA $27           ; Publish the result before testing zero and sign.
07:C018   8   8   BEQ $07:C01E      ; Exact zero returns the negative sentinel.
07:C01A   8   8   BPL $07:C020      ; A positive remainder returns directly with result flags intact.
07:C01C   8   8   STZ $27           ; Clear a negative byte before returning the sentinel.
07:C01E   8   8   LDA #$FF          ; Negative combat result $FF.
```

### 07:C020

Return the impact decision in flags.

```asm
; Source    M   X   Instruction       Interpretation
07:C020   8   8   RTS               ; Neither a new load nor a width change occurs here.
```

### 07:B6C0

First idle call selects an animation before either decision.

```asm
; Source    M   X   Instruction       Interpretation
07:B6C0   8   8   LDX $03           ; Read the local phase.
07:B6C2   8   8   BNE $07:B6D7      ; Nonzero phase goes to the decision on a later turn.
07:B6C4   8   8   INC $03           ; Set the one-time flag.
07:B6C6   8   8   LDA #$1E
07:B6C8   8   8   STA $33           ; Load a 30-visit idle countdown.
07:B6CA   8   8   LDA #$00
07:B6CC   8   8   BIT $3A           ; N tests separation.
07:B6CE   8   8   BPL $07:B6D2      ; Keep animation zero for the attached body.
07:B6D0   8   8   LDA #$0C          ; Select twelve if detached.
07:B6D2   8   8   JSL $08C690       ; Initialize the chosen program.
07:B6D6   8   8   RTS
```

### 07:B6D7

Prefer recovery when detached.

```asm
; Source    M   X   Instruction       Interpretation
07:B6D7   8   8   BIT $3A           ; Sample sign of the separation flags.
07:B6D9   8   8   BPL $07:B6DE      ; Attached continues with the hurt condition.
07:B6DB   8   8   JMP $BEAA         ; Choose jumping or running from shell terrain and frame parity.
```

### 07:B6DE

Test the hurt byte before the ordinary idle decisions.

```asm
; Source    M   X   Instruction       Interpretation
07:B6DE   8   8   LDA $38           ; Read the remaining count.
07:B6E0   8   8   BNE $07:B713      ; While hurt, bypass the pulse and timer and consult the volley budget in x2-pool-fa37-0b.
```

### 07:B7A2

Set the recoil vector on the first recoil turn.

```asm
; Source    M   X   Instruction       Interpretation
07:B7A2   8   8   LDX $03           ; Inspect the phase.
07:B7A4   8   8   BNE $07:B7CD      ; Later turns use the marker gate at $07:B7CD.
07:B7A6   8   8   INC $03           ; Set phase one.
07:B7A8   8   8   JSR $BDB4         ; Compare the unsigned player and body X and publish pending facing.
07:B7AB   8   8   REP #$20
07:B7AD  16   8   LDA #$0100        ; Start with rightward +1.
07:B7B0  16   8   BIT $38           ; Word BIT sees facing in the high byte +$39.
07:B7B2  16   8   BVC $07:B7B7      ; Player left retains +1.
07:B7B4  16   8   LDA #$FF00        ; Otherwise recoil left.
07:B7B7  16   8   STA $1A           ; Store the signed horizontal velocity.
07:B7B9  16   8   LDA #$0221
07:B7BC  16   8   STA $1C           ; Store upward speed 545 before the first movement.
07:B7BE  16   8   SEP #$20
07:B7C0   8   8   LDA #$05
07:B7C2   8   8   BIT $3A           ; Byte BIT reads the separation flag.
07:B7C4   8   8   BPL $07:B7C8      ; Attached keeps animation five.
07:B7C6   8   8   LDA #$10          ; Detached selects sixteen.
07:B7C8   8   8   JSL $08C690       ; Begin the selected recoil without integrating yet.
07:B7CC   8   8   RTS
```

### 07:B7D4

Run the nonterminal recoil turn.

```asm
; Source    M   X   Instruction       Interpretation
07:B7D4   8   8   JSL $08C673       ; The marker test at $07:B7CF passed. Advance the program.
07:B7D8   8   8   JSL $00D919       ; Subtract gravity and integrate.
07:B7DC   8   8   JMP $BD8E         ; Apply the entry limiter to the vertical high byte.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0d.md`
- `docs/parity/native-code/x2/x2-pool-f90d-04.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-0b.md`
- `XSharp/Engine/Entities/Weapons/X2GigaCrushWeapon.cs`
- `XSharp/Engine/Entities/Weapons/X2ShoryukenWeapon.cs`
- `tools/parity/test_x2_bank07_snail_contact.py`

## Open questions

- Seed the stage six exposed body at (5584,681+76/256), HP 32. arm_mine supplies an admitted slot at $10D8 and pose two. The weapon code places a $06:B7A6 mine 25 pixels right and six up. With Y=681 and the body facing left, integer differences −19..−10 hit the exposed strip. At −9..21 armor wins first. −20 and 22 miss both. The tested extrema mirror when +$11 bit six is reversed, even with the pending +$39 set to the opposite orientation. The new facing is only merged at $07:B69E. These are launch controls and do not assert live player access at each edge.
- At (5547,687), the player launches to (5572,681). Mine column $0D causes HP 32→29, queues $20 then $21 and selects action $12. The hurt clock is already 119 after the same scan. The next turn sets the separation bit. A mine explosion can overlap again under row five with zero effective damage. The first ejection marker starts a 90-visit countdown on turn ten. Small effect $10/$0F and shot $0D come from different pools, and failure of either allocator does not undo the corresponding phase change.
- At the same integer origin, directed ID zero reflects on armor, sets the shot eligibility byte and cannot reach the second receiver. IDs $04 and $0F retain eligibility through reflection. Each enters the shared response twice and queues $2A,$20,$21 in order. HP becomes 16 or 31 respectively. The final shot gates are 1 and 0. Two admitted slots instead allow one ordinary reflection and a different exposed mine hit. This is a CPU ordering check with selected descriptors, independent of simultaneous availability in play.
- With separation set, the tested impact takes HP 29 to 27 and leaves the overlapping row-five column $04 untouched. Without a side flag, that column takes eight. At 3 HP the impact leaves one and selects recoil. At 2 it hits zero and at 1 the underflow path clears the byte. The direct 157 control shows $07:C011 uses raw HP, unlike the weapon helper. A dirty bit persisting to this wall check in ordinary play remains unproved.
- CrystalSnail.ResolveContacts and CrystalSnailControl.Fight agree on armor priority and skipping ordinary contacts during impact. The controller deliberately requests SpawnShell when an early follow-up interrupts the hold. On the CPU an admitted column four two turns after the mine selects recoil with 21 HP while $1F56 and the shell header remain zero. The tested pool-exhaustion path instead retains an old pointer. A managed virtual shell is an explicit recovery policy. The unattached landing and seek continuations below were tested by direct phase entry because the ordinary wall turn already selected recoil or defeat.
