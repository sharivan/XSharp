# X2 — Long movement bridge for projectile $2C and conversion timing

Entry `$2A:D9DF` at file offset `$1559DF` in the unheadered image. The call at $29:CF38 is a cross-bank bridge into the near movement routine already decoded in x2-shared-2ada71. D points to the projectile in $1318..14D8, DBR=$06 and M8/X8. The caller publishes its angle word at $7F80 and $0300 at $7F83, advances animation, then calls the bridge. The near routine issues command $10 through relocated $7E:2683 and independently adds two little-endian 24-bit device results to the 16.8 coordinates. The bridge preserves the resulting flags, including carry from the last Y byte. RTS unwinds the local call and RTL returns to the bounds test. The post-add clamps, 50-visit travel cap and 15-visit conversion delay are detailed in x2-actor-fishern.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile D | +$02 | 1 | Action offset zero for travel, two for the conversion delay. | `29:CF49`, `29:CF4B` |
| Projectile D | +$04 | 3 | 16.8 X, added first. Integer clamps preserve +$04. | `29:CF38`, `29:CF3C` |
| Projectile D | +$07 | 3 | 16.8 Y, starts with carry clear regardless of X overflow. | `29:CF38`, `29:CF3C` |
| Projectile D | +$33 | 2 | Angle word previously masked to nine bits by the creator. | `29:CF27`, `29:CF29` |
| Projectile D | +$35 | 1 | Travel timer, reused by the delay. | `29:CF41`, `29:CF47` |
| Cx4 registers | $7F80 | 2 | Angle input. | `29:CF29` |
| Cx4 registers | $7F83 | 2 | Magnitude input. | `29:CF2F` |
| Cx4 registers | $7F86 | 6 | Two 24-bit results consumed by the near movement helper. | `2A:D9DF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:CF35` | `73 C6 08` | encoded | `08:C673` | `29:CF34` | Advance animation first. |
| `29:CF39` | `DF D9 2A` | encoded | `2A:D9DF` | `29:CF38` | Use the cross-bank wrapper. |
| `29:CF3D` | `A9 CF` | `29` | `29:CFA9` | `29:CF3C` | Clamp integer coordinates only. TXA gives a zero, one or two count. |
| `2A:D9E0` | `E3 D9` | `2A` | `2A:D9E3` | `2A:D9DF` | The JSR returns after the final Y byte update at $2A:DA15. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:CF25

Travel caller, extending the earlier Fishern trace across its movement call.

```asm
; Source    M   X   Instruction       Interpretation
29:CF25   8   8   REP #$20          ; Widen A to read angle and magnitude.
29:CF27  16   8   LDA $33
29:CF29  16   8   STA $7F80         ; Publish the angle word.
29:CF2C  16   8   LDA #$0300
29:CF2F  16   8   STA $7F83         ; Set magnitude $0300.
29:CF32  16   8   SEP #$20
29:CF34   8   8   JSL $08C673       ; Advance animation first.
29:CF38   8   8   JSL $2AD9DF       ; Use the cross-bank wrapper.
29:CF3C   8   8   JSR $CFA9         ; Clamp integer coordinates only. TXA gives a zero, one or two count.
29:CF3F   8   8   BNE $29:CF45      ; A clamp skips the decrement.
29:CF41   8   8   DEC $35           ; Otherwise count down from 50.
29:CF43   8   8   BNE $29:CF4D
29:CF45   8   8   LDA #$0F
29:CF47   8   8   STA $35           ; Start the separate 15-visit delay.
29:CF49   8   8   INC $02           ; Two increments move the action to offset two.
29:CF4B   8   8   INC $02
29:CF4D   8   8   RTS
```

### 2A:D9DF

Bridge to the existing near movement entry.

```asm
; Source    M   X   Instruction       Interpretation
2A:D9DF   8   8   JSR $D9E3         ; The JSR returns after the final Y byte update at $2A:DA15.
2A:D9E2   8   8   RTL               ; Preserve the last ADC flags across the long return.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-fishern.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-actor-4c.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/bosses/X2.md`
- `XSharp.Enemies.X2/Enemies/Functional/FishernMotion.cs`
- `XSharp.Tests/X2FishernReviewTests.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `tools/parity/test_x2_bank2a_services.py`

## Open questions

- Regression executes the real $00:CE41 loader and the relocated readiness checks with $7F5E=0. It records command and interrupt-port writes. Synthetic $7F86 and $7F89 include both signs, carry across all three bytes and independent carry restart. Equality counts as a clamp at lower bounds ($0E20,$0D20). At upper bounds ($0EE0,$0DB8) equality continues. Integer corrections leave the fraction bytes intact.
- With angle $0157 and synthetic results (+1,-1) subpixel, start at ($0E80,$0D80). After 50 movement visits, 15 waiting visits and RNG seed two, the next conversion creates body $19 with timer 378 and integer position ($0E80,$0D7F). The child retains its previous fractions. At a lower clamp the same conversion occurs after one travel and fifteen wait visits. Masked player health zero and a full body pool suppress creation. The projectile clears in either case. The test stops before $00:DB73 because the native path has already pulled two JSR return addresses.
- FishernMotion and X2FishernReviewTests cover the swimming actor. Its stage-placement tests cannot establish the predecessor projectile timing, independent body-slot reservation or inherited fractions. Capture the actual command results, occlusion and player interaction before assigning any in-game trajectory to these vectors.
