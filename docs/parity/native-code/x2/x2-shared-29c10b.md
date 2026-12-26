# X2 — Complete parts, three scene effects and a bounded eight-fragment burst

Entry `$29:C10B` at file offset `$14C10B` in the unheadered image. At stage $05 event 47, ID $68 mode six starts when the three inventory high bits are all set after selector $31 is requested. D is the actor, DBR=$06, A and indices enter in byte mode. The mode-six table at $29:C0DE waits for the first window to close, sets action two and installs pose $0C. $29:C10B issues command $63 before the previously reviewed $3F/$04 effect and the left-wall change. The next two countdowns request the same type with different step pairs. A fourth action consumes 48 visits, tries one effect then eight fragment records, relocates the actor and arms a 60-visit pause.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Successive complete-parts actions four through ten. | `29:C151`, `29:C17A`, `29:C1A3`, `29:C1FC` |
| Actor at D | +$05 | 2 | Integer X replaced after the effects. | `29:C1E5` |
| Actor at D | +$08 | 2 | Integer Y replaced after the effects. | `29:C1EA` |
| Actor at D | +$11 | 1 | Attributes supplied before the later appearance change. | `29:C15A`, `29:C183`, `29:C1FE`, `29:C206` |
| Actor at D | +$1A | 2 | Positive horizontal rate. | `29:C1EF` |
| Actor at D | +$1C | 2 | Zero vertical rate. | `29:C1F1` |
| Actor at D | +$33 | 1 | Post-window countdown chain. | `29:C14B`, `29:C171`, `29:C174`, `29:C19A`, `29:C19D`, `29:C1DE`, `29:C1F6` |
| Low WRAM | $002C | 4 | Relative map program origin. | `29:C132`, `29:C138` |
| Low WRAM | $1F39 | 1 | Command gate after attachment. | `29:C217` |
| Returned X | +$02 | 2 | Step pair written unconditionally, including when X reaches the pool end. | `29:C165`, `29:C16A`, `29:C18E`, `29:C193` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:C10E` | `9D 84 00` | encoded | `00:849D` | `29:C10D` | Issue the command before the existing attachment setup. |
| `29:C140` | `11 A8 2A` | encoded | `2A:A811` | `29:C13F` | Apply the relative map change before loading 20. |
| `29:C160` | `0D C6 29` | encoded | `29:C60D` | `29:C15F` | Attempt a $3F allocation. |
| `29:C189` | `0D C6 29` | encoded | `29:C60D` | `29:C188` | Attempt another $3F allocation. |
| `29:C1A6` | `F0 E0 08` | encoded | `08:E0F0` | `29:C1A5` | Request the initial effect at the old coordinates. |
| `29:C1AF` | `34 D0 2A` | encoded | `2A:D034` | `29:C1AE` | Attempt the first fragment. |
| `29:C1B5` | `34 D0 2A` | encoded | `2A:D034` | `29:C1B4` | Attempt the second fragment. |
| `29:C1BB` | `34 D0 2A` | encoded | `2A:D034` | `29:C1BA` | Attempt the third fragment. |
| `29:C1C1` | `34 D0 2A` | encoded | `2A:D034` | `29:C1C0` | Attempt the fourth fragment. |
| `29:C1C7` | `34 D0 2A` | encoded | `2A:D034` | `29:C1C6` | Attempt the fifth fragment. |
| `29:C1CD` | `34 D0 2A` | encoded | `2A:D034` | `29:C1CC` | Attempt the sixth fragment. |
| `29:C1D3` | `34 D0 2A` | encoded | `2A:D034` | `29:C1D2` | Attempt the seventh fragment. |
| `29:C1D9` | `34 D0 2A` | encoded | `2A:D034` | `29:C1D8` | Attempt the eighth fragment. |
| `29:C20B` | `90 C6 08` | encoded | `08:C690` | `29:C20A` | Install it before the two attachments. |
| `29:C220` | `57 84 00` | encoded | `00:8457` | `29:C21F` | Issue it. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:C10B

Issue the scene command before allocating the first effect

```asm
; Source    M   X   Instruction       Interpretation
29:C10B   8   8   LDA #$63          ; Load command $63.
29:C10D   8   8   JSL $00849D       ; Issue the command before the existing attachment setup.
```

### 29:C12D

Write the left wall origin and execute the relative program

```asm
; Source    M   X   Instruction       Interpretation
29:C12D   8   8   REP #$20          ; Widen A for origin words.
29:C12F  16   8   LDA #$0E00        ; Load 3584.
29:C132  16   8   STA $002C         ; Store the X origin.
29:C135  16   8   LDA #$01A0        ; Load 416.
29:C138  16   8   STA $002E         ; Store the Y origin.
29:C13B  16   8   SEP #$20          ; Restore byte A.
29:C13D   8   8   LDA #$0D          ; Select program thirteen.
29:C13F   8   8   JSL $2AA811       ; Apply the relative map change before loading 20.
```

### 29:C14B

Second effect after 20 visits

```asm
; Source    M   X   Instruction       Interpretation
29:C14B   8   8   DEC $33           ; Decrement the timer.
29:C14D   8   8   BNE $29:C173      ; Wait until zero.
29:C14F   8   8   LDA #$04          ; Select action four.
29:C151   8   8   STA $02           ; Publish it.
29:C153   8   8   REP #$10          ; Widen X and Y.
29:C155   8  16   LDA #$04          ; Load argument four.
29:C157   8  16   STA $0000         ; Pass it to the effect allocator.
29:C15A   8  16   LDA $11           ; Read the current attributes.
29:C15C   8  16   STA $0006         ; Pass them in scratch.
29:C15F   8  16   JSL $29C60D       ; Attempt a $3F allocation.
29:C163   8  16   LDA #$10          ; Load step $10.
29:C165   8  16   STA $0002,X       ; Write through X without checking allocation.
29:C168   8  16   LDA #$05          ; Load substep five.
29:C16A   8  16   STA $0003,X       ; Write the adjacent byte as well.
29:C16D   8  16   SEP #$10          ; Return to byte indices.
29:C16F   8   8   LDA #$14          ; Load 20.
29:C171   8   8   STA $33           ; Arm the second delay.
29:C173   8   8   RTS               ; Return.
```

### 29:C174

Third effect after a second 20 visits

```asm
; Source    M   X   Instruction       Interpretation
29:C174   8   8   DEC $33           ; Consume the second timer.
29:C176   8   8   BNE $29:C19C      ; Wait for zero.
29:C178   8   8   LDA #$06          ; Select action six.
29:C17A   8   8   STA $02           ; Publish it.
29:C17C   8   8   REP #$10          ; Widen indices.
29:C17E   8  16   LDA #$04          ; Load argument four again.
29:C180   8  16   STA $0000         ; Store the argument.
29:C183   8  16   LDA $11           ; Read the attributes.
29:C185   8  16   STA $0006         ; Store the attributes.
29:C188   8  16   JSL $29C60D       ; Attempt another $3F allocation.
29:C18C   8  16   LDA #$11          ; Load step $11.
29:C18E   8  16   STA $0002,X       ; Store without checking X.
29:C191   8  16   LDA #$06          ; Load substep six.
29:C193   8  16   STA $0003,X       ; Store the adjacent byte.
29:C196   8  16   SEP #$10          ; Restore byte indices.
29:C198   8   8   LDA #$30          ; Load 48.
29:C19A   8   8   STA $33           ; Arm the longer delay.
29:C19C   8   8   RTS               ; Return.
```

### 29:C19D

Attempt the burst at the old location before relocation

```asm
; Source    M   X   Instruction       Interpretation
29:C19D   8   8   DEC $33           ; Decrement the 48-visit delay.
29:C19F   8   8   BNE $29:C1F5      ; Wait until zero.
29:C1A1   8   8   LDA #$08          ; Load action eight.
29:C1A3   8   8   STA $02           ; Commit the change.
29:C1A5   8   8   JSL $08E0F0       ; Request the initial effect at the old coordinates.
29:C1A9   8   8   STZ $0000         ; Clear the attribute adjustment for the fragment calls.
29:C1AC   8   8   LDY #$37          ; Load argument $37.
29:C1AE   8   8   JSL $2AD034       ; Attempt the first fragment.
29:C1B2   8   8   LDY #$38          ; Load $38.
29:C1B4   8   8   JSL $2AD034       ; Attempt the second fragment.
29:C1B8   8   8   LDY #$39          ; Load $39.
29:C1BA   8   8   JSL $2AD034       ; Attempt the third fragment.
29:C1BE   8   8   LDY #$3A          ; Load $3A.
29:C1C0   8   8   JSL $2AD034       ; Attempt the fourth fragment.
29:C1C4   8   8   LDY #$3B          ; Load $3B.
29:C1C6   8   8   JSL $2AD034       ; Attempt the fifth fragment.
29:C1CA   8   8   LDY #$3C          ; Load $3C.
29:C1CC   8   8   JSL $2AD034       ; Attempt the sixth fragment.
29:C1D0   8   8   LDY #$3D          ; Load $3D.
29:C1D2   8   8   JSL $2AD034       ; Attempt the seventh fragment.
29:C1D6   8   8   LDY #$3E          ; Load $3E.
29:C1D8   8   8   JSL $2AD034       ; Attempt the eighth fragment.
29:C1DC   8   8   LDA #$3C          ; Select 60 visits.
29:C1DE   8   8   STA $33           ; Store the pause.
29:C1E0   8   8   REP #$20          ; Widen A.
29:C1E2  16   8   LDA #$0DC0        ; Load X=3520.
29:C1E5  16   8   STA $05           ; Relocate horizontally.
29:C1E7  16   8   LDA #$01BA        ; Load Y=442.
29:C1EA  16   8   STA $08           ; Relocate vertically.
29:C1EC  16   8   LDA #$0380        ; Load +896 subpixels per visit.
29:C1EF  16   8   STA $1A           ; Install horizontal velocity.
29:C1F1  16   8   STZ $1C           ; Clear vertical velocity.
29:C1F3  16   8   SEP #$20          ; Restore byte A.
29:C1F5   8   8   RTS               ; Return.
```

### 29:C1F6

Pause expiry, palette and facing update

```asm
; Source    M   X   Instruction       Interpretation
29:C1F6   8   8   DEC $33           ; Consume the 60-visit pause.
29:C1F8   8   8   BNE $29:C223      ; Return before changing pose while nonzero.
29:C1FA   8   8   LDA #$0A          ; Select action ten.
29:C1FC   8   8   STA $02           ; Commit the change.
29:C1FE   8   8   LDA $11           ; Read attributes.
29:C200   8   8   AND #$F1          ; Clear palette bits.
29:C202   8   8   ORA #$0A          ; Install $0A.
29:C204   8   8   EOR #$40          ; Invert facing.
29:C206   8   8   STA $11           ; Save the attributes.
29:C208   8   8   LDA #$06          ; Load pose six.
29:C20A   8   8   JSL $08C690       ; Install it before the two attachments.
```

### 29:C217

Conditional command after the attachment setup

```asm
; Source    M   X   Instruction       Interpretation
29:C217   8   8   LDA $001F39       ; Read the scene gate after the active latch has been set.
29:C21B   8   8   BEQ $29:C223      ; A zero skips this command.
29:C21D   8   8   LDA #$21          ; Load command $21.
29:C21F   8   8   JSL $008457       ; Issue it.
29:C223   8   8   RTS               ; Return.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-shared-29c740.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `tools/parity/native_map_programs.py`
- `tools/parity/test_x2_bank29_reunion.py`

## Open questions

- The integrated test extends the stage 05 fixture at $29:BAD6. From visit four it executes the actual $08:9428 player pass before enemies and small effects with an active player, standing descriptor $A153 and transfer pointer $9609. It holds Start only in a separate text worker and feeds status back after small scans. The first request is on visit 384, worker registration on 475 and lock release on 695. The three effects are requested on 696, 716 and 736. The initial relative foreground program is selector $0D at $04:E4A3 with origin (3584,416). Its three words match the independent map decoder.
- The allocation caller stores step words $0510, $0510 and $0611 at returned X plus two even on failure. In an artificially full pool X reaches $1D18 and these words reach $1D1A. The first call at $29:C11D and the shared $29:C60D allocator were already listed. In contrast, each $2A:D034 fragment attempt checks failure. Empty, one-, four- and nine-slot controls see the prefix of one ID $02 argument $05 then ID $37 arguments $B7..$BE at (3760,441) before relocation. Full-pool behavior is a boundary test, not a frequency measurement.
- On visit 784 the body reappears at (3520,442) with positive X velocity $0380. On 844 it selects pose six, starts two attached effects and checks $1F39 before issuing command $21. With the small pool full both attachment pointer writes inside $29:C631 reach $1D36. This checkout has no $68 scene controller. Preserve ordering and finite capacity in comparison fixtures. The tests do not infer a rendered appearance, command content or cartridge load duration.
