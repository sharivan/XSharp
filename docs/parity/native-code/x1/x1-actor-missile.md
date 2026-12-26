# X1 — Missile receiver hit ordering and strip destruction

X1 USA v1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 ID $46 is a stationary receiver. Its first eligible weapon overlap ends the eight-slot search even when the row gives zero damage. For decimal column 17 the receiver keeps its low HP, the weapon enters state $08 and later candidates wait for another scan. A lethal overlap sets the weapon state to $06 and returns $FF. That same receiver dispatch executes the phase-$02 preparation and leaves phase $04 with countdown six. On the next scan, the transient HP value $80 becomes zero, preventing another preparation. Every sixth countdown tick attempts two independent effects and performs one map command. The five ROM records in stage 05 at $85:925C, $85:926A, $85:9271, $85:932C and $85:93AA select 2, 1, 0, 4 and 5 respectively. Selector 3 has table data but no matching placement in the thirteen checked streams.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Missile direct page | +$01 | 1 | Zero enters initialization. The first dispatch increments this byte. Slot release clears it with status. | `87:BC8B`, `87:BC8F`, `82:839A` |
| Missile direct page | +$02 | 1 | Even byte offset into the phase directory. Zero idles, two prepares immediately, four counts destruction updates. | `87:BCC3`, `87:BCC7`, `87:BCD4`, `82:839C` |
| Missile direct page | +$05 | 2 | Integer X, initially the fixed damage center, then the X from each attempted effect. | `87:BCAD`, `87:BD4D`, `84:9EBA` |
| Missile direct page | +$08 | 2 | Integer Y, initially the fixed center. During destruction the last attempted position survives even if allocation fails. | `87:BCB2`, `87:BD5D` |
| Missile direct page | +$0A | 1 | Actor ID $46 selects the Missile trampoline. | `80:D556` |
| Missile direct page | +$0B | 1 | Selector 0 through 5 indexes four parallel tables. The count table uses a byte stride, while the descriptor and position tables use four. | `87:BC9D`, `87:BCF1`, `87:BD16`, `87:BD29` |
| Missile direct page | +$0E | 1 | Temporary nonzero weapon-scan gate. Cleared before any phase runs. | `87:BCB7`, `84:9B51`, `87:BCC5` |
| Missile direct page | +$10 | 1 | Remaining countdown. Initialized to six and decremented before the strip test. | `87:BCD8`, `87:BCDD`, `87:BCE3` |
| Missile direct page | +$20 | 2 | Descriptor pointer in the data bank, constructed from $D234 + 4 * selector. | `87:BCA5`, `87:BCA8`, `84:9B64` |
| Missile direct page | +$27 | 1 | Low seven bits are HP. A resolved ordinary overlap sets bit 7 until the next scan. Zero low HP then prevents a second lethal preparation. | `87:BC93`, `84:9B49`, `84:9E75`, `84:9E94`, `84:9EA2` |
| Missile direct page | +$28 | 1 | Receiver damage row three. The lookup doubles this byte to read a relative word. | `87:BC97`, `84:9E1E`, `84:9E25` |
| Missile direct page | +$30 | 1 | Nonzero excludes this receiver from weapon scanning. Cleared on initialization. | `87:BC99`, `84:9B4D` |
| Missile direct page | +$33 | 1 | Completed strips. Used as the zero-based next strip index and parity before the map call. | `87:BCDA`, `87:BCF9`, `87:BD1C`, `87:BD27`, `87:BD2E` |
| Weapon slot at $1228 + 64 * i | +$00 | 1 | Nonzero admits the weapon to the second gate. Eight slots are visited in ascending address order. | `84:9B5A`, `84:9B70`, `84:9B77` |
| Weapon slot at $1228 + 64 * i | +$01 | 1 | State $08 on an ordinary surviving hit, including zero damage. State $06 on lethal damage. | `84:9E7F`, `84:9E9D` |
| Weapon slot at $1228 + 64 * i | +$02 | 2 | Two independent weapon substate bytes cleared on the surviving path. | `84:9E82`, `84:9E85` |
| Weapon slot at $1228 + 64 * i | +$0A | 1 | Unscaled damage column. $1D bypasses the weapon exclusion increment. | `84:9E15`, `84:9E88`, `84:9E8B` |
| Weapon slot at $1228 + 64 * i | +$1A | 2 | Signed horizontal velocity word for the side decision. Zero selects an unsigned X comparison. | `84:9EA9`, `84:9EAC`, `84:9EBA` |
| Weapon slot at $1228 + 64 * i | +$30 | 1 | Nonzero skips this weapon. Incremented for surviving hits except column $1D. | `84:9B5F`, `84:9E8F` |
| Weapon slot at $1228 + 64 * i | +$33 | 4 | Two consecutive impact words copied from scratch after the selected collision. Separate from the Missile strip counter. | `84:9ED3`, `84:9ED9` |
| Low WRAM | $0004 | 2 | During hit resolution byte zero is the result and byte one a secondary flag. Later the pair helper reuses this word as $0508 for each strip. | `84:9E2F`, `84:9E3A`, `84:9E55`, `84:9E98`, `84:9EC0`, `87:BD3A` |
| Low WRAM | $002C | 4 | Two consecutive words for the strip X and Y. The attempt offsets are added to copies. The map call keeps these coordinates. | `87:BD06`, `87:BD0C`, `87:BD47`, `87:BD57`, `87:BD23` |
| Low WRAM | $1F1B | 1 | Side indicator zero or $40. With zero velocity the weapon at or to the right of the receiver selects $40. | `84:9EA6`, `84:9EB2`, `84:9EBA` |
| Low WRAM | $1F1D | 1 | Column of the first resolved weapon. | `84:9E35`, `84:9E58` |
| Low WRAM | $1F1E | 2 | Address of the selected weapon slot. | `84:9E12` |
| Effect slot at $1928 + 32 * i | +$00 | 2 | Allocator requires a zero word. Activation increments just its first byte. | `82:82D8`, `84:A484` |
| Effect slot at $1928 + 32 * i | +$05 | 2 | Copy of the attempted X coordinate. | `87:BD4A`, `84:A4A0` |
| Effect slot at $1928 + 32 * i | +$08 | 2 | Copy of the attempted Y coordinate. | `87:BD5A`, `84:A4A6` |
| Effect slot at $1928 + 32 * i | +$0A | 2 | Type byte $02 followed by parameter $05. | `84:A489`, `84:A495` |
| Effect slot at $1928 + 32 * i | +$16 | 1 | Receives $08 from the word prepared by the Missile. | `87:BD3A`, `84:A48F` |
| Data bank $86 | $D234 | 24 | Six collision rows. Each has two zero offset bytes and two extent bytes. Selector 3 uses 12 by 32 and selector 5 uses 52 by 24. | `87:BCA5`, `87:BCA8` |
| Data bank $86 | $D24C | 24 | Six little-endian pairs of initial strip X and Y, indexed by selector times four. | `87:BD03`, `87:BD09` |
| Data bank $86 | $D264 | 6 | Unsigned strip counts in selector order are 6, 6, 7, 1, 22 and 4. | `87:BD2B` |
| Data bank $86 | $D26A | 24 | Six center coordinates in the same X then Y word layout. | `87:BCAA`, `87:BCAF` |
| Data bank $86 | $EF3D | 2 | Little-endian offset $00A0 from $EF37 to row three. The weapon byte is added after reading this word. | `84:9E25`, `84:9E29` |
| Data bank $86 | $EFD7 | 30 | Thirty reviewed ordinary damage bytes. Decimal columns 4, 17, 27 and 28 give 32, 0, 127 and 16 respectively. | `84:9E40`, `84:9E6E` |
| Stage map directory in bank $84 | $B8A7 | 1 | Stage 05 contributes byte offset $7D before the command word lookup. | `84:8025`, `84:8028` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Ordinary enemy dispatch for active slots. |
| `80:F97F` | `25 FB` | `80` | `80:FB25` | `80:D55A` | Directory word at $F8F3 plus twice $46. |
| `80:FB26` | `8B BC 87` | encoded | `87:BC8B` | `80:FB25` | Enemy ID $46 long-call target. |
| `87:BCBA` | `43 9B 84` | encoded | `84:9B43` | `87:BCB9` | Scan the eight player weapon records. |
| `87:BCCC` | `36 BD` | `87` | `87:BD36` | `87:BCC9` | Phase zero returns immediately. |
| `87:BCCE` | `D2 BC` | `87` | `87:BCD2` | `87:BCC9` | Phase two arms the timer. |
| `87:BCD0` | `DD BC` | `87` | `87:BCDD` | `87:BCC9` | Phase four counts and executes a strip. |
| `87:BCEC` | `1A A3 84` | encoded | `84:A31A` | `87:BCEB` | Global horizontal tremor request before the two position samples. |
| `87:BD10` | `37 BD` | `87` | `87:BD37` | `87:BD0F` | Same-bank paired effect helper. M = 16 and X = 8. |
| `87:BD24` | `11 80 84` | encoded | `84:8011` | `87:BD23` | Map interpreter entry preserving the supplied strip coordinates. |
| `87:BD33` | `98 83 82` | encoded | `82:8398` | `87:BD32` | Final-strip receiver retirement. |
| `87:BD40` | `86 90 84` | encoded | `84:9086` | `87:BD3F` | First RNG call of each attempt, supplying the X mask. |
| `87:BD50` | `86 90 84` | encoded | `84:9086` | `87:BD4F` | Second RNG call of each attempt, supplying the Y mask. |
| `87:BD63` | `A2 88 80` | encoded | `80:88A2` | `87:BD62` | Positional CPU request for each attempted effect, including both failures when the effect pool is full. |
| `87:BD68` | `62 A4 84` | encoded | `84:A462` | `87:BD67` | Try to allocate one effect after both draws. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Contact box test returns overlap in carry. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | First overlap tail-jumps to the row resolver. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Impact helper runs while the result is preserved on the stack. |
| `84:A468` | `D3 82 82` | encoded | `82:82D3` | `84:A467` | Search the $20-byte effect records. |
| `84:B92D` | `39 BD` | `84` | `84:BD39` | `84:802C` | Stage 05 command 7 for even strips. The high byte is read at $84:8031. |
| `84:B92F` | `4A BD` | `84` | `84:BD4A` | `84:802C` | Stage 05 command 8 for odd strips. |
| `84:B931` | `5B BD` | `84` | `84:BD5B` | `84:802C` | Stage 05 command 9 for every strip of selector 5. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Ordinary type 3 scan selects the direct page for each receiver.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First enemy slot is $0E68.
80:D505  16   8   TCD               ; Use this slot as the actor direct page.
80:D506  16   8   SEP #$30          ; Normalize accumulator and indices to byte width.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; A zero status skips dispatch.
80:D50C   8   8   JSR $D546         ; Call the type directory through the position-saving entry.
80:D50F   8   8   REP #$21          ; Normalize to word A and clear carry. An initial Missile dispatch can also reach this instruction with A already wide.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Repeat below $1228, for fifteen possible slots.
80:D51A  16   8   SEP #$30          ; Leave byte widths for the caller.
80:D51C   8   8   RTS
```

### 80:D546

Use the enemy type as a doubled directory index.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear flag bit 7 at +$0E.
80:D556   8   8   LDA $0A           ; Type $46 selects this receiver.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use byte offset $8C into program-bank word table $80:F8F3.
```

### 80:FB25

Type $46 trampoline.

```asm
; Source    M   X   Instruction       Interpretation
80:FB25   8   8   JSL $87BC8B       ; Call the stationary Missile receiver.
80:FB29   8   8   RTS               ; RTS is independent of the accumulator width left by the handler.
```

### 87:BC8B

Initialize receiver HP, contact descriptor and position once.

```asm
; Source    M   X   Instruction       Interpretation
87:BC8B   8   8   LDX $01           ; Read the initialization flag, separate from the destruction phase.
87:BC8D   8   8   BNE $87:BCB5      ; A nonzero byte enters the weapon scan.
87:BC8F   8   8   INC $01           ; Mark this slot initialized.
87:BC91   8   8   LDA #$20
87:BC93   8   8   STA $27           ; Set initial HP to 32.
87:BC95   8   8   LDA #$03
87:BC97   8   8   STA $28           ; Select damage row 3.
87:BC99   8   8   STZ $30           ; Clear the receiver scan exclusion byte.
87:BC9B   8   8   REP #$21          ; Widen only A and clear carry. X remains an 8-bit table index.
87:BC9D  16   8   LDA $0B
87:BC9F  16   8   AND #$00FF        ; Retain only the selector at +$0B from the word read.
87:BCA2  16   8   ASL A
87:BCA3  16   8   ASL A
87:BCA4  16   8   TAX               ; Multiply by four to index the descriptor and center tables.
87:BCA5  16   8   ADC #$D234        ; The shifts of a zero-extended byte leave carry clear. Form the descriptor address $D234 + 4 * selector.
87:BCA8  16   8   STA $20           ; Store the descriptor word in the actor.
87:BCAA  16   8   LDA $D26A,X       ; Read the fixed X center.
87:BCAD  16   8   STA $05           ; Replace the placement X.
87:BCAF  16   8   LDA $D26C,X       ; Read the paired Y center.
87:BCB2  16   8   STA $08           ; Replace the placement Y. Selector 5 changes (3744,640) to (3792,552).
87:BCB4  16   8   RTL               ; Return with 16-bit A before attempting any hit.
```

### 87:BCB5

Temporary scan gate and immediate phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:BCB5   8   8   LDA #$01
87:BCB7   8   8   STA $0E           ; Set +$0E to one only around the weapon scan.
87:BCB9   8   8   JSL $849B43       ; Ordinary path returns A = 0 for a miss or an immune column, 1 for positive nonlethal damage or $FF for a lethal hit.
87:BCBD   8   8   BEQ $87:BCC5      ; Zero leaves the current phase unchanged.
87:BCBF   8   8   BPL $87:BCC5      ; Positive results also leave it unchanged.
87:BCC1   8   8   LDA #$02
87:BCC3   8   8   STA $02           ; Only a negative result selects phase $02.
87:BCC5   8   8   STZ $0E           ; Clear the temporary gate before running any phase.
87:BCC7   8   8   LDX $02           ; Load the current phase in the very same invocation.
87:BCC9   8   8   JMP ($BCCC,X)     ; Use even byte offsets 0, 2 and 4 directly in the program bank.
```

### 87:BCD2

A lethal result prepares the strip timer immediately.

```asm
; Source    M   X   Instruction       Interpretation
87:BCD2   8   8   LDA #$04
87:BCD4   8   8   STA $02           ; Replace phase $02 with phase $04.
87:BCD6   8   8   LDA #$06
87:BCD8   8   8   STA $10           ; Load six without decrementing yet.
87:BCDA   8   8   STZ $33           ; Rewind the strip index exactly once for this destruction.
87:BCDC   8   8   RTL               ; No effect or map operation occurs on this preparation path.
```

### 87:BCDD

One strip per six countdown updates.

```asm
; Source    M   X   Instruction       Interpretation
87:BCDD   8   8   DEC $10           ; Decrement the timer on phase-$04 dispatches.
87:BCDF   8   8   BNE $87:BD36      ; A nonzero timer shares the idle return.
87:BCE1   8   8   LDA #$06
87:BCE3   8   8   STA $10           ; Reload six before computing any strip coordinates.
87:BCE5   8   8   LDX #$05
87:BCE7   8   8   LDY #$02
87:BCE9   8   8   LDA #$06
87:BCEB   8   8   JSL $84A31A       ; Request horizontal tremor with A = 6, X = 5 and Y = 2. The helper restores P.
87:BCEF   8   8   REP #$20          ; Widen A for world coordinates, keeping byte indices.
87:BCF1  16   8   LDA $0B
87:BCF3  16   8   AND #$00FF
87:BCF6  16   8   ASL A
87:BCF7  16   8   ASL A
87:BCF8  16   8   TAX               ; X = selector times four, indexing the strip-start pairs.
87:BCF9  16   8   LDA $33
87:BCFB  16   8   AND #$00FF        ; Zero-extend the strip index.
87:BCFE  16   8   ASL A
87:BCFF  16   8   ASL A
87:BD00  16   8   ASL A
87:BD01  16   8   ASL A             ; Four shifts convert the index to a 16-pixel displacement.
87:BD02  16   8   CLC
87:BD03  16   8   ADC $D24C,X       ; Add the selector-specific initial X.
87:BD06  16   8   STA $002C         ; Keep strip X in absolute scratch, separate from the receiver origin.
87:BD09  16   8   LDA $D24E,X       ; Read the constant strip Y.
87:BD0C  16   8   STA $002E         ; Keep it in the next scratch word.
87:BD0F  16   8   JSR $BD37         ; The two attempts run with M = 16 and X = 8. Their random offsets do not alter the map base.
87:BD12  16   8   SEP #$20          ; Return to byte A before selecting a map command.
87:BD14   8   8   LDA #$09
87:BD16   8   8   LDX $0B
87:BD18   8   8   CPX #$05
87:BD1A   8   8   BEQ $87:BD23      ; Selector 5 keeps command 9 for all four strips.
87:BD1C   8   8   LDA $33
87:BD1E   8   8   AND #$01          ; Other selectors use the current index parity before increment.
87:BD20   8   8   CLC
87:BD21   8   8   ADC #$07          ; Even selects command 7 and odd selects 8.
87:BD23   8   8   JSL $848011       ; Call the position-preserving map entry with $002C and $002E still set.
87:BD27   8   8   INC $33           ; Increment the completed-strip count after the map call.
87:BD29   8   8   LDX $0B
87:BD2B   8   8   LDA $D264,X       ; Fetch the count from a separate byte table using the unscaled selector.
87:BD2E   8   8   CMP $33
87:BD30   8   8   BNE $87:BD36      ; Keep the receiver until exact equality.
87:BD32   8   8   JML $828398       ; On equality tail-jump to slot release after the last map command.
```

### 87:BD36

Shared idle and pending-timer return.

```asm
; Source    M   X   Instruction       Interpretation
87:BD36   8   8   RTL               ; Phase zero arrives here through the first directory word. Phase four also branches here between strip writes.
```

### 87:BD37

Sample the effect position and move the receiver before allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:BD37  16   8   LDA #$0508        ; Word A is essential. $0508 supplies two distinct effect fields.
87:BD3A  16   8   STA $0004         ; Store $08 at absolute $0004 and $05 at $0005.
87:BD3D  16   8   LDY #$01          ; Start Y at one for two descending loop passes.
87:BD3F  16   8   JSL $849086       ; First RNG call of this attempt.
87:BD43  16   8   AND #$000F        ; Keep an X offset from 0 to 15.
87:BD46  16   8   CLC
87:BD47  16   8   ADC $002C         ; Add the unmodified strip base X.
87:BD4A  16   8   STA $0000         ; Set the prospective child X.
87:BD4D  16   8   STA $05           ; Also overwrite receiver X before the allocator runs.
87:BD4F  16   8   JSL $849086       ; Always draw a second RNG value.
87:BD53  16   8   AND #$003F        ; The Y mask remains 63 even for the shorter selector-5 descriptor.
87:BD56  16   8   CLC
87:BD57  16   8   ADC $002E         ; Add strip base Y.
87:BD5A  16   8   STA $0002         ; Set prospective child Y.
87:BD5D  16   8   STA $08           ; Rewrite receiver Y before publishing the attempt, even when no effect slot will be available.
87:BD5F  16   8   LDA #$0023        ; Read a full word. The CPU ring writer will keep its low byte.
87:BD62  16   8   JSL $8088A2       ; Compute the signed positional parameter from the new +$05, append the pair and restore M16/X8. The allocation still lies ahead.
```

### 87:BD66

Attempt the allocation twice independently.

```asm
; Source    M   X   Instruction       Interpretation
87:BD66  16   8   PHY               ; Preserve the byte loop index.
87:BD67  16   8   JSL $84A462       ; Attempt to create a common effect, with no test of the outcome by this caller.
87:BD6B  16   8   PLY               ; Restore Y after the allocator restores its original widths.
87:BD6C  16   8   DEY
87:BD6D  16   8   BPL $87:BD3F      ; Y = 0 repeats, Y = $FF exits. Four draws occur for every completed strip even when the pool is full.
87:BD6F  16   8   RTS               ; Receiver coordinates now describe the second attempt.
```

### 82:8398

Retire the receiver after its final strip.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear status and initialization together.
82:839C  16   8   STZ $02           ; Clear phase and its neighboring byte.
82:839E  16   8   STZ $0E           ; Clear the word at +$0E. The strip count at +$33 lies outside all three clears.
82:83A0  16   8   SEP #$20          ; Restore an 8-bit accumulator.
82:83A2   8   8   RTL
```

### 84:9B43

Stop at the first eligible overlapping player weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Use word X and Y for weapon addresses.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F          ; Strip the transient high HP bit.
84:9B49   8  16   STA $27           ; Store the masked HP on every scan.
84:9B4B   8  16   BEQ $84:9B79      ; After a lethal hit $80 becomes zero. This bypasses all weapons on subsequent destruction updates.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A nonzero receiver exclusion byte skips the scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require the temporary +$0E gate.
84:9B55   8  16   LDX #$1228        ; Begin with the lowest weapon slot.
84:9B58   8  16   SEP #$20          ; The loop back-edge arrives with M = 16. Restore byte A for status checks.
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip inactive weapon slots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip a nonzero weapon +$30 as well.
84:9B64   8  16   JSL $849C0E       ; Check the paired descriptors with the weapon address in X.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear advances to the next candidate.
84:9B6A   8  16   JMP $9E10         ; The first overlap jumps to resolution. No loop continuation is saved for an immune result.
```

### 84:9B6D

Advance a 64-byte weapon slot, or report a miss.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21          ; Set word A and clear carry.
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance the weapon address by $40.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Continue below $1428. There are eight candidate bases, $1228 through $13E8.
84:9B79  16  16   SEP #$30          ; Early gate exits and scan exhaustion converge on byte A, X and Y.
84:9B7B   8   8   LDA #$00          ; Return zero with Z set.
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve the weapon column against receiver row $03.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Record the selected weapon slot as a word.
84:9E15  16  16   LDA $000A,X       ; The weapon column is the low byte of the word at +$0A.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Save its zero-extended value.
84:9E1E  16  16   LDA $28           ; Read the receiver row from +$28.
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the row byte for a relative word offset.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; For Missile, DBR:$EF3D contains $00A0 relative to $EF37.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the unscaled weapon column.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005         ; Start the secondary return flag at zero.
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Save the selected column in low WRAM.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Default the result to positive one.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; For row 3 this reads $86:EFD7 + column as a byte.
84:9E43   8  16   BPL $84:9E53      ; All thirty checked entries are below $80, including $7F at decimal column 27. The alternate high-bit handler is outside this row.
```

### 84:9E53

Immunity changes the return status before subtraction.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58      ; A nonzero row byte keeps the default result.
84:9E55   8  16   STZ $0004         ; The zero byte at decimal column 17 clears the result but continues through the weapon response.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63      ; Columns $19 and $1A use an intervening command path that rejoins the HP calculation.
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; All other columns branch directly to the HP debit.
```

### 84:9E69

Distinguish surviving and lethal ordinary hits.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Use only the low seven HP bits.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the same selected byte with carry set.
84:9E71   8  16   BMI $84:9E94      ; A negative byte goes to the lethal branch.
84:9E73   8  16   BEQ $84:9E94      ; So does exact zero.
84:9E75   8  16   STA $27           ; For a surviving hit store the remainder, unchanged for an immune column. After a separate command call the weapon response starts at $84:9E7D.
```

### 84:9E7D

A surviving receiver changes the weapon even on zero damage.

```asm
; Source    M   X   Instruction       Interpretation
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set the weapon state to $08.
84:9E82   8  16   STZ $0002,X       ; Clear the first weapon substate.
84:9E85   8  16   STZ $0003,X       ; Clear the next substate.
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Column $1D bypasses the weapon exclusion increment.
84:9E8F   8  16   INC $0030,X       ; All other ordinary surviving hits increment weapon +$30, including decimal column 17.
84:9E92   8  16   BRA $84:9EA0      ; Join the high-bit HP mark.
```

### 84:9E94

Lethal response and the shared transient HP mark.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Zero receiver HP.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set the negative result $FF on the lethal path.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Mark the weapon with state $06. This path skips the surviving-hit substate clears.
84:9EA0   8  16   LDA #$80          ; Both ordinary responses reach this instruction.
84:9EA2   8  16   TSB $27           ; Set bit 7 on the receiver HP, giving exactly $80 for a lethal hit.
```

### 84:9EA4

Select an impact side from the weapon velocity.

```asm
; Source    M   X   Instruction       Interpretation
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B         ; Initialize the side byte to zero.
84:9EA9   8  16   LDY $001A,X       ; Load the horizontal velocity as a signed word.
84:9EAC   8  16   BEQ $84:9EB7      ; Use the coordinate fallback if velocity is zero.
84:9EAE   8  16   BPL $84:9EC0      ; A positive velocity keeps zero.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; A negative velocity writes $40.
84:9EB5   8  16   BRA $84:9EC0      ; Join result preservation.
```

### 84:9EB7

Coordinate tie-break for stationary weapons.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Compare unsigned weapon X with receiver X.
84:9EBC   8  16   BCC $84:9EC0      ; A smaller weapon X keeps the zero side byte.
84:9EBE   8  16   BRA $84:9EB0      ; Equality or a greater weapon X selects $40.
```

### 84:9EC0

Preserve the return byte across impact calculations.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA               ; Save the immune, surviving or lethal result on the stack.
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA               ; Save the secondary flag separately.
84:9EC8   8  16   PHX               ; Push the weapon address as a word.
84:9EC9   8  16   JSL $84A544       ; The impact helper borrows scratch and restores P at $84:A64D.
84:9ECD   8  16   PLX               ; Recover the weapon address.
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Copy the first output word to weapon +$33.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Copy the second output word to weapon +$35.
84:9EDC  16  16   SEP #$30          ; Use byte registers for the final two pulls.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; The ordinary row leaves the secondary flag zero.
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; Last pull sets N and Z from the original result byte, feeding $87:BCBD and $87:BCBF.
84:9EE4   8   8   RTL
```

### 84:A462

Ask the separate small-effect pool for a slot.

```asm
; Source    M   X   Instruction       Interpretation
84:A462  16   8   PHP               ; Save processor status, including the incoming 16-bit accumulator mode and 8-bit index mode.
84:A463  16   8   REP #$10          ; Widen the indices before obtaining a slot address.
84:A465  16  16   SEP #$20
84:A467   8  16   JSL $8282D3       ; Search for a zero status word.
84:A46B   8  16   BNE $84:A4A9      ; On failure, branch straight to the width restore. On success, bookkeeping precedes the initialization at $84:A484.
```

### 82:82D3

First free small-effect record wins.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Use word registers for both the address and occupancy test.
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X       ; The status and neighboring byte are tested together.
82:82DB  16  16   BEQ $82:833B      ; A zero word branches to the return that explicitly sets Z.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by $20 bytes per candidate.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Repeat below $1D08. These are 31 candidate slots, ending at $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; No slot returns byte one with Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Successful allocation result.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together, leaving X as the 16-bit free address.
82:833D   8  16   RTL
```

### 84:A484

Initialize a separate effect using copied coordinates.

```asm
; Source    M   X   Instruction       Interpretation
84:A484   8  16   INC $0000,X       ; Activate the selected slot.
84:A487   8  16   LDA #$02
84:A489   8  16   STA $000A,X       ; Write type $02.
84:A48C   8  16   LDA $0004
84:A48F   8  16   STA $0016,X       ; Copy the low byte of the prepared word into effect +$16.
84:A492   8  16   LDA $0005
84:A495   8  16   STA $000B,X       ; Copy its high byte into effect +$0B.
84:A498   8  16   STZ $0018,X       ; Clear effect +$18.
84:A49B   8  16   REP #$20
84:A49D  16  16   LDA $0000
84:A4A0  16  16   STA $0005,X       ; Copy X from absolute scratch.
84:A4A3  16  16   LDA $0002
84:A4A6  16  16   STA $0008,X       ; Copy Y. No parent slot reference is written on this initialization path.
```

### 84:A4A9

Restore the allocator caller status.

```asm
; Source    M   X   Instruction       Interpretation
84:A4A9  16  16   PLP               ; Success arrives with M = 16 and failure with M = 8. PLP restores M = 16 and 8-bit indices for the Missile caller.
```

### 84:A4AA

Return after allocation or exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AA  16   8   RTL               ; The caller next restores its saved loop index.
```

### 84:8011

Resolve Missile commands against the stage 05 directory.

```asm
; Source    M   X   Instruction       Interpretation
84:8011   8   8   PHP               ; This entry keeps $002C and $002E.
84:8012   8   8   SEP #$30
84:8014   8   8   XBA
84:8015   8   8   LDA #$00
84:8017   8   8   XBA
84:8018   8   8   ASL A             ; Double command 7, 8 or 9. Their shifts leave carry clear.
84:8019   8   8   TAY
84:801A   8   8   PHD
84:801B   8   8   PHB
84:801C   8   8   LDA #$84
84:801E   8   8   PHA
84:801F   8   8   PLB               ; Select data bank $84.
84:8020   8   8   PEA $0000
84:8023   8   8   PLD               ; Set direct page to zero for command scratch.
84:8024   8   8   TYA
84:8025   8   8   LDX $1F7A         ; For the verified placements the stage byte is five.
84:8028   8   8   ADC $B8A2,X       ; Add the stage offset $7D from $84:B8A7 to the doubled command.
84:802B   8   8   TAX
84:802C   8   8   LDA $B8A2,X       ; Read the low byte of the selected script pointer.
84:802F   8   8   STA $20           ; Write the low address byte to scratch.
84:8031   8   8   LDA $B8A3,X       ; Read the adjacent high byte.
84:8034   8   8   STA $21           ; Complete the pointer in bank $84. The command service restores DBR, direct page and status at $84:80E9..80EB.
```

## Sources

- `docs/enemies/native/review/X1-Missile.md`
- `docs/enemies/native/missile-controller.md`
- `docs/enemies/native/missile-controller-source.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `XSharp.Enemies.X1/Enemies/Functional/Missile.cs`
- `XSharpShared/Engine/Enemies/X1/X1MissileControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1MissileData.g.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp.Tests/MissileNativeTests.cs`
- `XSharp.Tests/X1MissileReviewTests.cs`
- `tools/parity/test_x1_strip_flash.py`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp/Engine/NativeSounds.cs`

## Open questions

- Missile.OnBreak calls RequestDestruction, which exposes phase 2 until Advance sets 4. The ROM sets both phases in one handler invocation. Comparing their frame numbers requires aligning the managed contact pass and controller update. The tests exercise direct Hurt calls, including repeated attacks before a StepMissile. They do not establish simultaneous projectile priority. Test a lower-address zero-damage weapon and a higher-address lethal weapon together, then swap them.
- The six selectors and thirty damage columns are the reviewed table ranges. The native loads do not enforce those bounds. The C# placement and weapon adapters have explicit fallback behavior. Ordinary reads assume the usual $86 data bank, consistent with the checked tables. The map command selects bank $84 explicitly.
- The command at $87:BD5F (file $03BD5F) gives an additional M16/X8 call to $80:88A2 outside the earlier 109-site review. Current X minus player X is halved as a signed displacement rounded down, clamped to ±127, and queued with the low command byte. The writer at $80:88E5 publishes the cursor before the allocator at $87:BD67 runs. The returned accumulator is volatile. Y survives the call, and DEY later replaces N and Z for the loop.
- Regression case in test_x1_strip_flash.py. Start $87:BD37 at D=$0E68, DBR=$86, M16/X8 with $0BA6=$1357, strip ($051D,$0126), player X=$0522, write cursor $1E and all 31 effect occupancy words $0100. Attempt positions ($051E,$0126) and ($052A,$015A) publish signed offsets -2 and +4, wrapping the cursor to 0 and then 2. Both searches fail after 62 total slot reads. The last attempted coordinates remain at +$05/+$08 and the RNG is $2774. RTS leaves A=$1D01, X=$08, Y=$FF and N set. With just $1CE8 free, stop at $84:A46D after the first request, before device access. No inference about that continuation is needed.
- Missile.Explode calls PlayNativeSound with command $23 and deduplication disabled before SpawnExplosion. This preserves an independent request per attempt. The inspected NativeSounds.cs overload builds its request without the receiver X or the calculated positional parameter. Delivery beyond that interface, effect lifetime, resource accounting, map display timing and live collision order remain open.
