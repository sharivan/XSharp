# X1 — Mole Borer, walking cue and the idle drill-only lethal transition

X1 USA v1.0, $83:BFBA at headerless file offset $01BFBA. The stage 03 actor can issue a walking command at $83:C047 before moving, then a distinct one-shot breakup command at $83:BFBA after both receivers. A lethal body strike wakes an idle actor before adding four to its phase. A lethal drill-only strike can leave it idle until that addition, selecting ordinary falling with an armed but unspent breakup timer. The effect is reproducible with an artificial cart placement. The reachability of this alignment in the stage remains open.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = regular actor, $0E68 in the probe | +$01 | 1 | Primary phase. | `83:BF4A`, `83:BF73`, `83:BF79`, `83:BFB3`, `83:BFB8` |
| D = regular actor, $0E68 in the probe | +$02 | 1 | Waiting initialization latch. | `83:BF7B` |
| D = regular actor, $0E68 in the probe | +$0F | 1 | Script control. | `83:C0DA` |
| D = regular actor, $0E68 in the probe | +$11 | 1 | Attributes. | `83:BF48` |
| D = regular actor, $0E68 in the probe | +$17 | 1 | Image number with high marker bit. | `83:C036`, `83:C03C`, `83:C041` |
| D = regular actor, $0E68 in the probe | +$20 | 2 | Contact descriptor. | `83:BFC9` |
| D = regular actor, $0E68 in the probe | +$26 | 1 | Restored contact damage. | `83:BFA5` |
| D = regular actor, $0E68 in the probe | +$27 | 1 | HP and high pending bit. | `83:BFAB` |
| D = regular actor, $0E68 in the probe | +$28 | 1 | Response row. | `83:BF9A` |
| D = regular actor, $0E68 in the probe | +$2C | 1 | Body recovery. | `83:BF71`, `83:BF7D`, `83:BF81` |
| D = regular actor, $0E68 in the probe | +$33 | 1 | Breakup countdown. | `83:BFC2` |
| D = regular actor, $0E68 in the probe | +$35 | 1 | Signed cut X base. | `83:C0E3` |
| D = regular actor, $0E68 in the probe | +$36 | 1 | Signed cut Y base. | `83:C0E8` |
| D = regular actor, $0E68 in the probe | +$3E | 1 | Breakup already armed. | `83:BFA7`, `83:BFB1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:C02F` | `EA 8E 84` | encoded | `84:8EEA` | `83:C02E` | Advance once. |
| `83:C033` | `8F 80 82` | encoded | `82:808F` | `83:C032` | Submit using the pre-move position. |
| `83:C03F` | `D7 C0` | `83` | `83:C0D7` | `83:C03E` | Apply the six-cell cut, shake decision and edge updates from x1-actor-mole-borer. |
| `83:C04A` | `A2 88 80` | encoded | `80:88A2` | `83:C049` | Queue lateral command $42 before position changes. |
| `83:C04E` | `3E 82 82` | encoded | `82:823E` | `83:C04D` | Integrate only X, even with a nonzero stored vertical rate. |
| `83:C052` | `BE 91 84` | encoded | `84:91BE` | `83:C051` | Refresh terrain before selecting falling. |
| `83:C0EB` | `32 C1` | `83` | `83:C132` | `83:C0EA` | Run the six core tests. Shake once if any succeed. |
| `83:BF9D` | `03 9B 84` | encoded | `84:9B03` | `83:BF9C` | Run contact with the rotating drill descriptor. |
| `83:BFA1` | `43 9B 84` | encoded | `84:9B43` | `83:BFA0` | Scan player weapons again using the drill. |
| `83:BFBD` | `A2 88 80` | encoded | `80:88A2` | `83:BFBC` | Queue lateral command $21. |
| `80:F769` | `51 A7 81` | encoded | `81:A751` | `80:F768` | Use the real cart-linked mirror handler in x1-pool-f6a5-1b, with D at $1228. |
| `83:BFCC` | `D6 BF` | `83` | `83:BFD6` | `83:BF4C` | Offset $00. Waiting. |
| `83:BFCE` | `2E C0` | `83` | `83:C02E` | `83:BF4C` | Offset $02. Walking. |
| `83:BFD0` | `6A C0` | `83` | `83:C06A` | `83:BF4C` | Offset $04. Falling. |
| `83:BFD2` | `A4 C0` | `83` | `83:C0A4` | `83:BF4C` | Offset $06. Breaking. |
| `83:BFD4` | `92 C0` | `83` | `83:C092` | `83:BF4C` | Offset $08. Breaking in air. |
| `83:BFC7` | `79 CE` | `86` | `86:CE79` | `83:BFC6` | Body descriptor restored on every exit. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CE93` | `034E93` | `83:C0E0`, `83:C0E5` | 4 | 2 | 1 + 1 | 8 | Four signed cut-base pairs indexed by the walking pose. The walk fixture reaches all four. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:BF44

The stage 03 records at $85:8A32 and $85:8B7D use selector $2C. $80:D546 snapshots position before entering via $80:F94B and $80:FAA3. D selects the actor, M8/X8 and DBR $86, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
83:BF44   8   8   LDA $7F8348       ; Use attributes for resource $48.
83:BF48   8   8   TSB $11
83:BF4A   8   8   LDX $01           ; Read the even state.
83:BF4C   8   8   JSR ($BFCC,X)     ; Return to the body receiver at $83:BF4F, even after a phase transition.
```

### 83:C02E

Walking path through the missing cue, between animation advance and horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
83:C02E   8   8   JSL $848EEA       ; Advance once.
83:C032   8   8   JSL $82808F       ; Submit using the pre-move position.
83:C036   8   8   LDA $17
83:C038   8   8   BPL $83:C04D      ; No fresh image skips cutting and the command.
83:C03A   8   8   AND #$7F          ; Strip the pending bit.
83:C03C   8   8   STA $17
83:C03E   8   8   JSR $C0D7         ; Apply the six-cell cut, shake decision and edge updates from x1-actor-mole-borer.
83:C041   8   8   LDA $17
83:C043   8   8   CMP #$03          ; Only image three.
83:C045   8   8   BNE $83:C04D      ; A different image goes straight to motion.
83:C047   8   8   LDA #$42
83:C049   8   8   JSL $8088A2       ; Queue lateral command $42 before position changes.
83:C04D   8   8   JSL $82823E       ; Integrate only X, even with a nonzero stored vertical rate.
83:C051   8   8   JSL $8491BE       ; Refresh terrain before selecting falling.
```

### 83:C0DA

Reused cut-index calculation. The control nibble in the tested poses can differ from the image-entry flag.

```asm
; Source    M   X   Instruction       Interpretation
83:C0DA   8   8   LDA $0F
83:C0DC   8   8   AND #$7F          ; Strip the script sign bit.
83:C0DE   8   8   ASL A             ; Index pairs by twice the pose.
83:C0DF   8   8   TAX
83:C0E0   8   8   LDA $CE93,X       ; Horizontal cut base.
83:C0E3   8   8   STA $35
83:C0E5   8   8   LDA $CE94,X       ; Vertical cut base.
83:C0E8   8   8   STA $36
83:C0EA   8   8   JSR $C132         ; Run the six core tests. Shake once if any succeed.
```

### 83:BF6F

Body-only wake path from x1-actor-mole-borer. The drill scan comes later at $83:BFA0.

```asm
; Source    M   X   Instruction       Interpretation
83:BF6F   8   8   LDA #$06
83:BF71   8   8   STA $2C           ; Load six after an accepted body hit.
83:BF73   8   8   LDA $01
83:BF75   8   8   BNE $83:BF7D      ; Only idle is promoted.
83:BF77   8   8   LDA #$02
83:BF79   8   8   STA $01           ; Change idle zero to walking two.
83:BF7B   8   8   STZ $02           ; Clear the initial latch.
83:BF7D   8   8   LDA $2C
83:BF7F   8   8   BEQ $83:BF83
83:BF81   8   8   DEC $2C           ; Spend the first immunity tick immediately.
```

### 83:BF9A

Drill receiver and common exit after saving the contact damage byte on the stack.

```asm
; Source    M   X   Instruction       Interpretation
83:BF9A   8   8   STZ $28           ; Use protected response row zero.
83:BF9C   8   8   JSL $849B03       ; Run contact with the rotating drill descriptor.
83:BFA0   8   8   JSL $849B43       ; Scan player weapons again using the drill.
83:BFA4   8   8   PLA               ; Recover original contact damage.
83:BFA5   8   8   STA $26
83:BFA7   8   8   LDA $3E
83:BFA9   8   8   BNE $83:BFC4      ; Already armed skips transition, command and timer reset.
83:BFAB   8   8   LDA $27
83:BFAD   8   8   AND #$7F          ; Test low seven HP bits.
83:BFAF   8   8   BNE $83:BFC4
83:BFB1   8   8   INC $3E           ; Set the irreversible latch for this actor lifetime.
83:BFB3   8   8   LDA $01
83:BFB5   8   8   CLC
83:BFB6   8   8   ADC #$04          ; Add four to the current phase, including zero.
83:BFB8   8   8   STA $01           ; Publish the result before the command.
83:BFBA   8   8   LDA #$21
83:BFBC   8   8   JSL $8088A2       ; Queue lateral command $21.
83:BFC0   8   8   LDA #$B4
83:BFC2   8   8   STA $33           ; Seed the breakup count at 180.
83:BFC4   8   8   REP #$20
83:BFC6  16   8   LDA #$CE79        ; Restore the normal body descriptor in DBR $86.
83:BFC9  16   8   STA $20
83:BFCB  16   8   RTL               ; Return M16/X8 to the short bridge.
```

### 80:F768

Separate $1B weapon used in the conditional collision fixture.

```asm
; Source    M   X   Instruction       Interpretation
80:F768   8   8   JSL $81A751       ; Use the real cart-linked mirror handler in x1-pool-f6a5-1b, with D at $1228.
80:F76C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-mole-borer.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-1b.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Enemies.X1/Enemies/Functional/MoleBorer.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MoleBorerTerrain.cs`
- `XSharp.Tests/MoleBorerSoundTests.cs`
- `XSharp.Tests/X1MoleBorerReviewTests.cs`
- `tools/parity/native_placements.py`
- `tools/parity/native_layouts.py`
- `tools/parity/test_x1_mole_borer.py`

## Open questions

- Regression case. A player 32 pixels below the first placement leaves it idle. A synthetic live cart owner at (+56,+12) supplies weapon $1B and descriptor $C036 through $80:D439. Only the drill receives lethal contact. Phase zero becomes four, HP reads $80, and the count is 180. On the next visit the original floor selects walking with HP zero. After five visits the count is still 180. Center the cart on the body instead and the wake path selects two before the lethal addition, yielding six and retirement on visit 181.
- MoleBorer.OnBreak maps all live phases except Falling to Breaking. Recheck idle drill-only contacts before applying the native phase addition globally. No original cart route, player position or effect update order is implied. Repeated synthetic body hits with column one reduce HP on visits one and seven. The first exit exposes five remaining recovery ticks. The managed clock is decremented at the beginning of ThinkOriginalControl, so compare the host weapon schedule as well.
- With matching player Y, the two placements request $42 on visits 16 and 46 versus 22 and 52. The second pauses animation through six falling updates and lands at Y 876.25. Its cuts on visits 17, 22, 27 and 32 break 3, 4, 1 and 2 core cells, write 6, 7, 3 and 4 foreground words and issue one vertical shake each, including with all effect slots occupied. MoleBorer.CutTerrain has no corresponding shake request at this call site.
- The ground breakup with a full pool still issues 45 burst requests and spends three random draws per request. The free-pool airborne case stops before the device access at $84:A46D. The full-pool airborne case lands on visit eight with 174 ticks remaining. These tests inspect CPU state and queue metadata only.
