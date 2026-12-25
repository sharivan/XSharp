# X1 — Small effect 02 from allocation through retirement

X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The centered wrapper stages the current actor coordinates and the packed assembly/subtype word before branching past the second status save. The separate scattered variant gates on the global tick and consumes three random draws before trying the same allocation. The allocator reads a full word at each of 31 slots. Successful allocation sets only the active byte, type, subtype, assembly, a zero byte and two integer position words. A newly activated type $02 starts in phase zero because the selected word was zero. The normal small-object pass reaches the controller through the word at $80:F3D3. First presentation can fail without retiring the record. Later presentation failure bypasses animation and releases it. Blocks use native mode and the low WRAM mirror. M and X are shown in bits for the selected caller. REP and SEP, indexed byte dispatch and immediate lengths establish the changes.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Emitter direct page | +$05 | 2 | Integer X coordinate in pixels. The centered wrapper copies it directly. The gated wrapper adds both the signed base offset and the masked draw. | `84:A4B4`, `84:A4EA` |
| Emitter direct page | +$08 | 2 | Integer Y coordinate in pixels, combined with the Y offset and draw only in the scattered path. | `84:A4B9`, `84:A501` |
| Mole Borer direct page | +$33 | 1 | Remaining breakup updates. The zero result of the decrement bypasses the emitter. This local parity test is distinct from the global emission gate. | `83:C0A4`, `83:C0A6`, `83:C0A8`, `83:C0AB` |
| Low WRAM mirror | $0000 | 2 | Absolute scratch X word. For scattered emission it starts as a signed pixel offset and becomes the final coordinate. Absolute addressing keeps this separate from the emitter direct page. | `84:A4B6`, `83:C0B6`, `84:A4ED`, `84:A4F4`, `84:A49D` |
| Low WRAM mirror | $0002 | 2 | Absolute scratch Y word with the same offset-to-coordinate transition. | `84:A4BB`, `83:C0B9`, `84:A504`, `84:A50B`, `84:A4A3` |
| Low WRAM mirror | $0004 | 2 | Packed little-endian pair at allocation. The low byte is assembly, the high byte subtype. The scattered helper first consumes the word as an X mask and then as a displacement. | `84:A4C1`, `83:C0BF`, `84:A4E4`, `84:A4E7`, `84:A511`, `84:A48C`, `84:A492` |
| Low WRAM mirror | $0006 | 2 | Scattered Y mask, replaced with the masked draw. In the reviewed breakup both axis masks are $003F. | `83:C0C2`, `84:A4FB`, `84:A4FE`, `84:A508` |
| Low WRAM mirror | $0008 | 1 | Bit mask on the low global tick byte. The breakup caller stages a word here but only the low byte participates in this gate. | `83:C0C8`, `84:A4CC` |
| Low WRAM mirror | $0B9C | 1 | Global low tick byte. With mask three the emitter proceeds only on multiples of four. | `84:A4C9`, `84:A4CC`, `84:A4CF` |
| Low WRAM mirror | $1F9D | 1 | A shared byte updated after a successful search and before activation. Equality on the preceding comparison increments it, otherwise the decremented result is cleared if its high bit is set. | `84:A475`, `84:A477`, `84:A47A`, `84:A47C`, `84:A481` |
| Low WRAM mirror | $1928 | 992 | 31 consecutive 32-byte records with final base $1CE8 and exclusive limit $1D08. Allocation scans the first word, whereas the normal update pass checks the first byte. | `82:82D5`, `82:82D8`, `82:82DF`, `82:82E3`, `80:D35D`, `80:D363`, `80:D375`, `80:D378` |
| Small-effect record at $1928 + n * $20 | +$00 | 1 | Active byte. Allocation increments the zero low byte only. The release routine clears it and the phase together. | `84:A484`, `80:D363`, `82:839A` |
| Small-effect record at $1928 + n * $20 | +$01 | 1 | Controller phase. The allocator only selects records whose first two bytes are zero. First dispatch increments phase before presentation, even if the result is hidden. | `82:82D8`, `81:EE87`, `81:EE89`, `81:EE8B`, `82:839A` |
| Small-effect record at $1928 + n * $20 | +$05 | 2 | Integer X word. The constructor leaves the preceding fraction byte untouched. | `84:A4A0` |
| Small-effect record at $1928 + n * $20 | +$08 | 2 | Integer Y word. The constructor leaves the preceding fraction byte untouched. | `84:A4A6` |
| Small-effect record at $1928 + n * $20 | +$0A | 1 | Small-object type $02. The byte dispatcher doubles it to select a two-byte program-bank table entry. | `84:A489`, `80:D36B`, `80:D36D`, `80:D36F` |
| Small-effect record at $1928 + n * $20 | +$0B | 1 | Subtype $05 for these wrappers. The controller passes it to the animation initializer. | `84:A495`, `81:EE98`, `81:EE9A` |
| Small-effect record at $1928 + n * $20 | +$0E | 1 | Presentation status. Normal dispatch clears bit seven. The later controller tests the entire result byte for zero before advancing animation. | `80:D369`, `81:EEA6`, `81:EEA8`, `82:839E` |
| Small-effect record at $1928 + n * $20 | +$0F | 1 | Animation flags. A set high bit after the animation update reaches retirement. | `81:EEAE`, `81:EEB0`, `82:839E` |
| Small-effect record at $1928 + n * $20 | +$11 | 1 | First-update attributes contain ($0BB9 AND $30) OR $04. | `81:EE8D`, `81:EE90`, `81:EE92`, `81:EE94` |
| Small-effect record at $1928 + n * $20 | +$12 | 1 | Draw selector cleared on initial dispatch. | `81:EE96` |
| Small-effect record at $1928 + n * $20 | +$16 | 1 | Assembly selector drawn from the low byte of the staged pair. Both wrappers supply $08. | `84:A48C`, `84:A48F`, `81:EE9A` |
| Small-effect record at $1928 + n * $20 | +$18 | 1 | One cleared byte in the constructor. Its later purpose is outside this review. | `84:A498` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3D3` | `61 F4` | `80` | `80:F461` | `80:D36F` | Small-object table in program bank $80. The type $02 index is $04 from base $F3CF. The selected veneer makes a long call to $81:EE87. |
| `83:941D` | `AB A4 84` | encoded | `84:A4AB` | `83:941C` | Centered helper requested before weapon retirement. |
| `84:A468` | `D3 82 82` | encoded | `82:82D3` | `84:A467` | First-free search returning Z and a 16-bit slot address. |
| `83:C0CC` | `C6 A4 84` | encoded | `84:A4C6` | `83:C0CB` | Scattered helper with signed offsets and six-bit masks. |
| `84:A4D2` | `86 90 84` | encoded | `84:9086` | `84:A4D1` | First draw is made only after the tick gate passes. |
| `84:A4E1` | `86 90 84` | encoded | `84:9086` | `84:A4E0` | Second draw contributes to X. |
| `84:A4F8` | `86 90 84` | encoded | `84:9086` | `84:A4F7` | Third draw contributes to Y. |
| `84:A515` | `62 A4 84` | encoded | `84:A462` | `84:A514` | Direct long-call entry with precomputed coordinates. |
| `80:F462` | `87 EE 81` | encoded | `81:EE87` | `80:F461` | Small $02 update controller. |
| `81:EE9B` | `07 8F 84` | encoded | `84:8F07` | `81:EE9A` | Initialize the selected script. |
| `81:EE9F` | `B4 80 82` | encoded | `82:80B4` | `81:EE9E` | Initial presentation tail call. |
| `81:EEA3` | `B4 80 82` | encoded | `82:80B4` | `81:EEA2` | Later presentation with an explicit result check. |
| `81:EEAB` | `EA 8E 84` | encoded | `84:8EEA` | `81:EEAA` | Advance the active script. |
| `81:EEB4` | `98 83 82` | encoded | `82:8398` | `81:EEB3` | Release the slot through the common clearing routine. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:941C

Rolling Shield retirement provides a byte-mode caller.

```asm
; Source    M   X   Instruction       Interpretation
83:941C   8   8   JSL $84A4AB       ; Request the centered effect first, while the caller still owns its position.
83:9420   8   8   INC $30           ; A separate exit can enter here and bypass emission. The caller does not branch on the effect allocation result.
83:9422   8   8   DEC $0BDD         ; Decrement the shared count.
83:9425   8   8   JSL $8283A3       ; Release the original weapon slot.
83:9429   8   8   RTS
```

### 84:A4AB

Stage a centered burst at the actor coordinates.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AB   8   8   PHP               ; Save P once. The immediate load at the next instruction requires byte A. The illustrated caller uses byte indexes.
84:A4AC   8   8   LDA #$23
84:A4AE   8   8   JSL $8088A2       ; Issue the CPU command before the allocator can reject the visual. This wrapper makes no random draws.
84:A4B2   8   8   REP #$20          ; Use word loads for integer coordinates and the packed pair.
84:A4B4  16   8   LDA $05           ; Read the actor X word from its direct page.
84:A4B6  16   8   STA $0000         ; Store X at absolute scratch offset zero.
84:A4B9  16   8   LDA $08           ; Read the actor Y word.
84:A4BB  16   8   STA $0002         ; Store Y at scratch offset two.
84:A4BE  16   8   LDA #$0508        ; Little-endian $0508 supplies assembly $08 and subtype $05.
84:A4C1  16   8   STA $0004         ; Stage the pair as adjacent bytes.
84:A4C4  16   8   BRA $84:A463      ; Branch to $84:A463 after the other entry point saves P. This path must not push another status byte.
```

### 84:A462

Entry point for callers supplying prepared absolute scratch words.

```asm
; Source    M   X   Instruction       Interpretation
84:A462  16   8   PHP               ; Save the caller status for the separate long-call API. $84:A514 enters with 16-bit A and 8-bit indexes.
```

### 84:A463

Shared allocation path. A successful search has Z set and the slot address in X.

```asm
; Source    M   X   Instruction       Interpretation
84:A463  16   8   REP #$10          ; Normalize X and Y to 16 bits regardless of the incoming index width.
84:A465  16  16   SEP #$20          ; Normalize A to eight bits.
84:A467   8  16   JSL $8282D3       ; Request a free 32-byte record. The allocator returns with 8-bit A and 16-bit X.
84:A46B   8  16   BNE $84:A4A9      ; On failure jump directly to PLP. None of the record writes or counter changes follows.
84:A46D   8  16   STA $701000       ; Store the successful search result byte at the absolute long address.
84:A471   8  16   CMP $701000       ; Compare the byte read back with A.
84:A475   8  16   BEQ $84:A481      ; Equality takes the increment path.
84:A477   8  16   DEC $1F9D         ; Other readings decrement the shared byte.
84:A47A   8  16   BPL $84:A484      ; A result with bit 7 clear rejoins activation.
84:A47C   8  16   STZ $1F9D         ; Clear the byte if the decremented result had bit 7 set.
84:A47F   8  16   BRA $84:A484      ; Both cases activate the record.
```

### 84:A481

The readback-equal branch joins activation after updating the counter.

```asm
; Source    M   X   Instruction       Interpretation
84:A481   8  16   INC $1F9D         ; Increment the global byte, then fall through. The branch does not select a different record.
```

### 84:A484

Materialize only the fields needed by small effect $02.

```asm
; Source    M   X   Instruction       Interpretation
84:A484   8  16   INC $0000,X       ; Increment the low byte of the vacant word from zero to one. Phase at +$01 remains zero.
84:A487   8  16   LDA #$02
84:A489   8  16   STA $000A,X       ; Store the small-object type used for the dispatch index.
84:A48C   8  16   LDA $0004         ; Read the low staged byte.
84:A48F   8  16   STA $0016,X       ; Write the assembly selector to +$16.
84:A492   8  16   LDA $0005         ; Read the high staged byte.
84:A495   8  16   STA $000B,X       ; Store the animation subtype at +$0B.
84:A498   8  16   STZ $0018,X       ; Clear one byte at +$18.
84:A49B   8  16   REP #$20          ; Widen A for coordinates.
84:A49D  16  16   LDA $0000
84:A4A0  16  16   STA $0005,X       ; Copy the X word to +$05. The fraction at +$04 is untouched.
84:A4A3  16  16   LDA $0002
84:A4A6  16  16   STA $0008,X       ; Copy the Y word to +$08. The fraction at +$07 is untouched.
```

### 84:A4A9

Shared saved-status exit for both allocation outcomes.

```asm
; Source    M   X   Instruction       Interpretation
84:A4A9  16  16   PLP               ; PLP restores the original flags, including Z and widths. Success reaches this instruction with 16-bit A and failure with 8-bit A. The caller cannot use the allocator Z flag here.
```

### 84:A4AA

Long return after either status save.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AA   8   8   RTL               ; Widths shown for the centered Rolling Shield call. A direct call from $84:A514 instead restores 16-bit A. The return opcode is identical.
```

### 82:82D3

First-free search reached from the common effect constructor.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; The effect caller entered with byte A and word indexes. Make both widths 16 bits.
82:82D5  16  16   LDX #$1928        ; Start at the first small-effect record.
82:82D8  16  16   LDA $0000,X       ; Read activation and phase together. A zero active byte alone does not guarantee vacancy.
82:82DB  16  16   BEQ $82:833B      ; Zero selects the current record without marking it active.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by the 32-byte record size using cleared carry.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Compare against the exclusive upper bound.
82:82E6  16  16   BCC $82:82D8      ; Continue while unsigned X is below $1D08. Last candidate is $1CE8.
82:82E8  16  16   SEP #$20          ; Restore byte A but retain 16-bit X.
82:82EA   8  16   LDA #$01          ; A value of one clears Z to signal exhaustion.
82:82EC   8  16   RTL
```

### 82:833B

Allocator success returns the selected address without writing the slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP sets M and Z together. X still points to the vacant record and A contains the low byte of the zero occupancy word.
82:833D   8  16   RTL
```

### 83:C0A4

Mole Borer breakup sets explicit timing and signed offsets for the scattered emitter.

```asm
; Source    M   X   Instruction       Interpretation
83:C0A4   8   8   DEC $33           ; Decrement the local breakup countdown.
83:C0A6   8   8   BEQ $83:C0D2      ; Zero skips the emission site and reaches removal.
83:C0A8   8   8   LDA $33
83:C0AA   8   8   LSR A
83:C0AB   8   8   BCC $83:C0B1      ; On an even remaining count skip the optional actor service, then continue to the same setup.
83:C0AD   8   8   JSL $82808F       ; Odd counts invoke the separate service before effect setup.
83:C0B1   8   8   REP #$20          ; Widen A to prepare five absolute scratch words.
83:C0B3  16   8   LDA #$FFE0
83:C0B6  16   8   STA $0000         ; X base offset is signed -32.
83:C0B9  16   8   STA $0002         ; Use the same offset for Y.
83:C0BC  16   8   LDA #$003F
83:C0BF  16   8   STA $0004         ; Mask the X draw to six low bits.
83:C0C2  16   8   STA $0006         ; Likewise for Y. Each final offset lies from -32 through +31 pixels.
83:C0C5  16   8   LDA #$0003
83:C0C8  16   8   STA $0008         ; Mask three restricts draws to global ticks with both low bits clear. The helper reads only the low byte.
83:C0CB  16   8   JSL $84A4C6       ; Long call with 16-bit A and byte indexes. The routine saves these flags before forcing byte operations.
83:C0CF  16   8   SEP #$20          ; Restore the local byte convention after the helper returns.
83:C0D1   8   8   RTS
```

### 84:A4C6

Gate scattered bursts, compute both coordinates and then request the same common record.

```asm
; Source    M   X   Instruction       Interpretation
84:A4C6  16   8   PHP               ; Save caller P. This entry also accepts other incoming widths.
84:A4C7  16   8   SEP #$30          ; Force both widths to eight bits.
84:A4C9   8   8   LDA $0B9C         ; Read the low byte of the global clock.
84:A4CC   8   8   AND $0008         ; Mask this byte with the caller timing mask.
84:A4CF   8   8   BNE $84:A518      ; Any selected set bit skips all draws, command handling and allocation.
84:A4D1   8   8   JSL $849086       ; Draw one contributes only two low bits to the CPU command selector.
84:A4D5   8   8   AND #$03
84:A4D7   8   8   CLC
84:A4D8   8   8   ADC #$93
84:A4DA   8   8   JSL $8088A2       ; Dispatch the CPU request before position draws or pool access.
84:A4DE   8   8   REP #$20          ; Use 16-bit arithmetic for both axes.
84:A4E0  16   8   JSL $849086       ; Draw two. The RNG restores the caller width. The example caller masks away the high accumulator byte.
84:A4E4  16   8   AND $0004         ; Apply the staged X mask.
84:A4E7  16   8   STA $0004         ; Replace that mask with the masked random displacement.
84:A4EA  16   8   LDA $05           ; Begin with the actor integer X coordinate.
84:A4EC  16   8   CLC
84:A4ED  16   8   ADC $0000         ; Add the signed base offset modulo 65536.
84:A4F0  16   8   CLC
84:A4F1  16   8   ADC $0004         ; Add the masked X displacement using fresh carry.
84:A4F4  16   8   STA $0000         ; Overwrite the X offset with the final X coordinate.
84:A4F7  16   8   JSL $849086       ; Draw three independently for Y. All three draws precede the allocation trial.
84:A4FB  16   8   AND $0006         ; Apply the staged Y mask.
84:A4FE  16   8   STA $0006         ; Replace that mask with the Y displacement.
84:A501  16   8   LDA $08           ; Begin with the actor integer Y coordinate.
84:A503  16   8   CLC
84:A504  16   8   ADC $0002         ; Add the Y base offset.
84:A507  16   8   CLC
84:A508  16   8   ADC $0006         ; Add the masked Y displacement with carry cleared again.
84:A50B  16   8   STA $0002         ; Overwrite the Y offset with the final Y coordinate.
84:A50E  16   8   LDA #$0508
84:A511  16   8   STA $0004         ; Repurpose the X displacement word as assembly $08 and subtype $05.
84:A514  16   8   JSL $84A462       ; Call the prepared-coordinate entry. A failed allocation does not reverse the three draws.
```

### 84:A518

Restore the scattered emitter caller status.

```asm
; Source    M   X   Instruction       Interpretation
84:A518  16   8   PLP               ; On the taken gate branch M is 8. After the allocation call M is 16. Both paths restore the same outer P.
```

### 84:A519

Return to the breakup controller.

```asm
; Source    M   X   Instruction       Interpretation
84:A519  16   8   RTL               ; Widths correspond to $83:C0CB after the outer PLP.
```

### 80:D35B

Normal small-effect pass scans direct pages in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20          ; Widen A for a record base address. The loop sets both widths explicitly before dispatch.
80:D35D  16   8   LDA #$1928        ; First record is at $1928.
80:D360  16   8   TCD               ; Set D to the current slot address.
80:D361  16   8   SEP #$30          ; Normalize both widths to bytes.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Ignore an inactive record. Here only the low byte is tested, unlike the allocation probe.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the old submission bit in +$0E before calling the record controller.
80:D36B   8   8   LDA $0A           ; Read the small-effect type.
80:D36D   8   8   ASL A             ; Multiply the type by two to index bank-local words. Type $02 gives offset four.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; JSR via bank $80. The selected word at $80:F3D3 points to $80:F461. No type range test here.
80:D372   8   8   REP #$21          ; Widen A and clear carry after the controller returns.
80:D374  16   8   TDC               ; Recover the current base from D.
80:D375  16   8   ADC #$0020        ; Advance 32 bytes.
80:D378  16   8   CMP #$1D08        ; Stop before $1D08.
80:D37B  16   8   BCC $80:D360      ; Use the next address as D while still in range.
80:D37D  16   8   SEP #$30          ; Restore byte widths.
80:D37F   8   8   RTS
```

### 80:F461

Bank-local dispatch veneer for type $02.

```asm
; Source    M   X   Instruction       Interpretation
80:F461   8   8   JSL $81EE87       ; Call the shared controller in program bank $81 with D identifying the current record.
80:F465   8   8   RTS               ; Return to the scanner in bank $80.
```

### 81:EE87

First effect update initializes the script and tail-calls presentation.

```asm
; Source    M   X   Instruction       Interpretation
81:EE87   8   8   LDA $01           ; Phase zero follows directly from the allocator requiring a free word.
81:EE89   8   8   BNE $81:EEA2      ; An initialized effect branches to the later-update path.
81:EE8B   8   8   INC $01           ; Increment the phase once.
81:EE8D   8   8   LDA $0BB9         ; Read a shared attribute byte.
81:EE90   8   8   AND #$30          ; Retain only bits four and five.
81:EE92   8   8   ORA #$04
81:EE94   8   8   STA $11           ; Store the selected bits with bit two set.
81:EE96   8   8   STZ $12           ; Clear the draw selector byte. $81:EE97 is this instruction operand.
81:EE98   8   8   LDA $0B           ; Load the subtype previously staged at scratch +5.
81:EE9A   8   8   JSL $848F07       ; Initialize the animation using the subtype and the previously assigned assembly.
81:EE9E   8   8   JML $8280B4       ; Present the newly initialized effect by a tail jump. This pass does not test the returned visibility or advance the animation.
```

### 81:EEA2

Later updates resolve visibility before animation.

```asm
; Source    M   X   Instruction       Interpretation
81:EEA2   8   8   JSL $8280B4       ; Call the presentation service for the current camera position.
81:EEA6   8   8   LDA $0E           ; Read the resulting submission byte.
81:EEA8   8   8   BEQ $81:EEB3      ; Zero reaches release immediately without advancing the script.
81:EEAA   8   8   JSL $848EEA       ; Advance the animation only after the visibility check succeeds.
81:EEAE   8   8   LDA $0F           ; Read the current animation flags.
81:EEB0   8   8   BMI $81:EEB3      ; If bit seven is set, release the slot.
81:EEB2   8   8   RTL               ; Otherwise return with the slot still active. This is a return instruction, not the camera check.
```

### 81:EEB3

Unify terminal-marker and hidden retirement.

```asm
; Source    M   X   Instruction       Interpretation
81:EEB3   8   8   JML $828398       ; Tail-jump to the common slot release routine with D still identifying the small effect.
```

### 82:8398

Clear the word tested by the allocator on reuse.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Use 16-bit stores.
82:839A  16   8   STZ $00           ; Clear both activation and phase so the full-word vacancy test can pass.
82:839C  16   8   STZ $02           ; Clear two more control bytes.
82:839E  16   8   STZ $0E           ; Clear the submission and animation flag pair. Other bytes, including both position fractions, are outside these stores.
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

## Sources

- `docs/enemies/native/x1-small-explosion-slots.md`
- `docs/enemies/native/sky-claw-controller-source.json`
- `docs/enemies/native/review/X1-MoleBorer.md`
- `docs/parity/x1-intro/explosion-import.md`
- `XSharp/Engine/Entities/Effects/X1SmallExplosionEffect.cs`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-rolling-shield.md`
- `docs/parity/native-code/x1/x1-bosspider.md`

## Open questions

- The current X1SmallExplosionEffect.cs comments and docs/parity/x1-intro/explosion-import.md label the two viewport checks $81:EE97 and $81:EEB2. On this revision $81:EE97 is the operand of STZ at $81:EE96 and $81:EEB2 is RTL. The calls are at $81:EE9E and $81:EEA2. The documented split between initial visibility and later retirement still agrees with the control flow.
- The native 31-record limit is unqualified in this allocator. The XSharp slot notes document a configurable original-slot mode and incomplete coverage of all pool users. Which prior contents survive in the untouched bytes under real slot pressure needs a trace.
- The conditional update of $1F9D was decoded only for local control flow. Its later significance and the runtime readback value are unresolved. The code here cannot establish whether a submitted object produces visible pixels.
- Static review only. No live movie, rendering, timing or slot-contention test was performed. The alternate small-object pass and downstream presentation and command services are outside this review.
