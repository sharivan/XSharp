# X3 — Intro fade, transfer waits and background tracking

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Both directory words for $0F and $10 resolve to $80:F757. Only $10 is placed, at stage 00 native index 94, parameter zero, (6784,384). The transition starts at player X 6672 after duplicate suppression. From that threshold, 124 fade updates, eight blackout ticks, one initial request, three pairs of service waits and one restoration call give an earliest first descending update 140 calls later. Busy flags can extend the sequence. Phase $14 immediately performs the first of 127 descending updates, followed by 30 tracked ticks before publishing readiness. BG3 follows the half-camera target using independent 16-bit corrections. An actor state of four freezes tracking on that call. A second equality restores BG2 and requests retirement on the following dispatch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$01 | 1 | Primary state. Byte offsets 0, 2 and 4 select admission, active phases and cleanup in a three-word table. | `39:BC7D`, `39:BCAD`, `39:BDDF` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$02 | 1 | Even byte offset in the fourteen-word active phase table. Two increments move to the next entry. The final value $1A waits for two independent state bytes. | `39:BCAF`, `39:BCBD`, `39:BCEB`, `39:BD58`, `39:BD6B`, `39:BD90`, `39:BDBC` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$03 | 1 | Phase counter. Starts at zero and rises to 124, then counts down from eight. A temporary $50 is replaced by $7F before the descending fade. The last delay counts down from 30. | `39:BCB1`, `39:BCF0`, `39:BD09`, `39:BD15`, `39:BD26`, `39:BD4C`, `39:BD97`, `39:BDAE`, `39:BDB8` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$04 | 1 | Cleared before seeding the adjacent Y history word. The tracker uses only the integer word. | `39:BE2A` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$05 | 2 | Previous corrected Y, in integer pixels, little-endian. Reuses the event record after activation. | `39:BE3C`, `39:BEA9`, `39:BEC4`, `39:BEE9`, `39:BEF9` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$07 | 1 | Cleared before seeding the adjacent X history word. | `39:BE28` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$08 | 2 | Previous corrected X in integer pixels. The initial value is the old BG3 X shadow plus $00C0, modulo 65536. | `39:BE37`, `39:BE5D`, `39:BE78`, `39:BE9D`, `39:BEF4` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$0A | 1 | Event ID. The called duplicate scan compares IDs, so sharing the veneer does not make $0F and $10 duplicates of each other. | `39:BC88` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$0C | 2 | Optional bank $7E offset used by $02:D917. A zero offset skips the external byte clear. | `39:BCB9` |
| Type 2 event direct page ($1D18..$1E08, stride $10) | +$0E | 1 | Saved object selector. Captured before setting $1F18 to $10 and restored in phase $14. Retirement clears the surrounding word. | `39:BD35`, `39:BD83` |
| Low WRAM | $0040 | 1 | Object service busy byte. Each object request sets it through the called service. Any nonzero value holds the next object wait. | `39:BD2D`, `39:BD41`, `39:BD53`, `39:BD79` |
| Low WRAM | $0058 | 1 | Second restoration gate. Equals four on the accepted path. Tested only while the first actor state is also four. | `39:BDD3` |
| Low WRAM | $00B9 | 4 | Pair of BG2 scroll shadow words, both cleared on the blackout switch. | `39:BDE5`, `39:BDE8` |
| Low WRAM | $00BD | 2 | BG3 horizontal scroll word. Target is floor(camera X / 2) minus 2560 before correcting the signed 16-bit delta. | `39:BE2E`, `39:BE34`, `39:BE4B`, `39:BE72`, `39:BE7D`, `39:BE97`, `39:BEA2`, `39:BEF1` |
| Low WRAM | $00BF | 2 | BG3 vertical scroll word. Target is floor(camera Y / 2) minus 128 before independent correction. | `39:BE39`, `39:BE56`, `39:BEBE`, `39:BEC9`, `39:BEE3`, `39:BEEE`, `39:BEF6` |
| Low WRAM | $00C1 | 1 | Main-screen layer mask shadow. The transition writes $13, then $17 to restore bit 2. The exit repeats $17. | `39:BD11`, `39:BD8D`, `39:BE04` |
| Low WRAM | $00C9 | 1 | Color-window configuration shadow, written as zero alongside $2130 on admission. | `39:BC99`, `39:BC9C` |
| Low WRAM | $00CA | 1 | Color-math shadow set to $A6 with a matching write to $2131. | `39:BCA5`, `39:BCA8` |
| Low WRAM | $00CB | 3 | Three consecutive fade shadow bytes. Only the first is initialized to $E0 with the $2132 write. The ramps write equal five-bit intensity values to all three. | `39:BC91`, `39:BC94`, `39:BCFB`, `39:BCFE`, `39:BD01`, `39:BDA0`, `39:BDA3`, `39:BDA6` |
| Low WRAM | $00CE | 1 | BG3 screen map shadow set to $09 alongside the $2109 write. | `39:BD1E`, `39:BD21` |
| Low WRAM | $09DD | 2 | Player integer X. The unsigned threshold is $1A10 and is checked only in active phase zero. | `39:BCE1`, `39:BCE4` |
| Low WRAM | $0D19 | 1 | First actor state. Equality with four suppresses BG3 tracking for that update and enables the second restoration test. | `39:BDC7`, `39:BDCA` |
| Low WRAM | $1E5D | 2 | Camera integer X. The logical shift discards the low bit. | `39:BE43`, `39:BE46` |
| Low WRAM | $1E60 | 2 | Camera integer Y. The logical shift discards the low bit. | `39:BE4E`, `39:BE51` |
| Low WRAM | $1E9D | 2 | BG2 integer X, cleared at the switch. | `39:BDEB` |
| Low WRAM | $1EA0 | 2 | BG2 integer Y, cleared at the switch. | `39:BDEE` |
| Low WRAM | $1EA2 | 2 | BG2 horizontal target offset, first 256 and later 128 pixels. | `39:BDF4`, `39:BE0C` |
| Low WRAM | $1EA4 | 2 | BG2 vertical target offset, first 1008 and later 384 pixels. Other actors may modify it between these writes. | `39:BDFA`, `39:BE12` |
| Low WRAM | $1F18 | 1 | Object selector. Starts at $10, advances before each tile call and reaches $13 before the saved selector is restored. | `39:BD32`, `39:BD39`, `39:BD5C`, `39:BD85` |
| Low WRAM | $1F19 | 1 | Tile selector. Requests use 2, 3 and 4. The final increment produces five and the restoration phase clears it to zero. | `39:BD3E`, `39:BD6F`, `39:BD72`, `39:BD88` |
| Low WRAM | $1F5D | 1 | Bit 2 indicates a pending tile service. The handler waits for this bit to clear before advancing the selector. | `39:BD5F`, `39:BD64`, `39:BD67` |
| Low WRAM | $1F60 | 1 | Additional selector used during pause restoration. Set to $4C after queuing the first object request and cleared on retirement. | `39:BD47`, `39:BCB6` |
| WRAM bank $7F | $CDA0 | 1 | Scene readiness. Cleared at initialization and set after the descending fade and 30 tracked updates. The boss tests it separately at $02:E92D. | `39:BC9F`, `39:BDC2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F758` | `7B BC 39` | encoded | `39:BC7B` | `80:F757` | Single long call shared by both event selectors. Both $80:F6ED and $80:F6EF hold the same $F757 word. |
| `39:BC82` | `88 BC` | `39` | `39:BC88` | `39:BC7F` | Primary offset $00 checks for another slot of the same ID. |
| `39:BC84` | `BD BC` | `39` | `39:BCBD` | `39:BC7F` | Primary offset $02 dispatches the transition phases. |
| `39:BC86` | `B4 BC` | `39` | `39:BCB4` | `39:BC7F` | Primary offset $04 clears the extra selector and retires the slot. |
| `39:BC89` | `E8 D3 04` | encoded | `04:D3E8` | `39:BC88` | Duplicate scan over sixteen event slots. |
| `39:BCBA` | `17 D9 02` | encoded | `02:D917` | `39:BCB9` | Long tail transfer to release the current event slot. |
| `39:BCC3` | `DF BC` | `39` | `39:BCDF` | `39:BCBF` | Phase $00 selects the player X threshold. |
| `39:BCC5` | `F0 BC` | `39` | `39:BCF0` | `39:BCBF` | Phase $02 selects the ascending fade. |
| `39:BCC7` | `15 BD` | `39` | `39:BD15` | `39:BCBF` | Phase $04 selects the eight-update blackout wait and BG2 reset. |
| `39:BCC9` | `2D BD` | `39` | `39:BD2D` | `39:BCBF` | Phase $06 selects the initial object request. |
| `39:BCCB` | `53 BD` | `39` | `39:BD53` | `39:BCBF` | Phase $08 selects the first object wait and tile 2 request. |
| `39:BCCD` | `64 BD` | `39` | `39:BD64` | `39:BCBF` | Phase $0A selects the tile 2 wait and object $11 request. |
| `39:BCCF` | `53 BD` | `39` | `39:BD53` | `39:BCBF` | Phase $0C selects the second object wait and tile 3 request. |
| `39:BCD1` | `64 BD` | `39` | `39:BD64` | `39:BCBF` | Phase $0E selects the tile 3 wait and object $12 request. |
| `39:BCD3` | `53 BD` | `39` | `39:BD53` | `39:BCBF` | Phase $10 selects the third object wait and tile 4 request. |
| `39:BCD5` | `64 BD` | `39` | `39:BD64` | `39:BCBF` | Phase $12 selects the tile 4 wait and selector termination. |
| `39:BCD7` | `80 BD` | `39` | `39:BD80` | `39:BCBF` | Phase $14 selects the selector restoration and first descending update. |
| `39:BCD9` | `94 BD` | `39` | `39:BD94` | `39:BCBF` | Phase $16 selects the remaining descending updates. |
| `39:BCDB` | `B5 BD` | `39` | `39:BDB5` | `39:BCBF` | Phase $18 selects the post-fade delay. |
| `39:BCDD` | `C7 BD` | `39` | `39:BDC7` | `39:BCBF` | Phase $1A selects the ongoing tracking and restoration gates. |
| `39:BD1A` | `E2 BD` | `39` | `39:BDE2` | `39:BD19` | BG2 reset and offset replacement. |
| `39:BD42` | `DC B1 00` | encoded | `00:B1DC` | `39:BD41` | First asynchronous object request. |
| `39:BD60` | `A5 B5 00` | encoded | `00:B5A5` | `39:BD5F` | Tile transfer request common to three phases. |
| `39:BD7A` | `DC B1 00` | encoded | `00:B1DC` | `39:BD79` | Subsequent object requests while the incremented tile selector stays below five. |
| `39:BD81` | `17 BE` | `39` | `39:BE17` | `39:BD80` | Scroll seed wrapper before the first descending update. |
| `39:BD95` | `40 BE` | `39` | `39:BE40` | `39:BD94` | Track both axes during the descending fade. |
| `39:BDB6` | `40 BE` | `39` | `39:BE40` | `39:BDB5` | Track both axes during the ready delay. |
| `39:BDCF` | `40 BE` | `39` | `39:BE40` | `39:BDCE` | Track both axes while the first actor state differs from four. |
| `39:BDDB` | `FF BD` | `39` | `39:BDFF` | `39:BDDA` | Restore BG2 only after both gates pass. |
| `39:BE21` | `25 BE` | `39` | `39:BE25` | `39:BE20` | Initialize local history after restoring the event direct page. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F757

Bridge the two aliases to the same long-call entry.

```asm
; Source    M   X   Instruction       Interpretation
80:F757   8   8   JSL $39BC7B       ; The two little-endian words at $80:F6ED and $80:F6EF both point here. The slot scan doubles +$0A after SEP #$30 and calls through $F6CF in its program bank. The handler forces byte widths again.
80:F75B   8   8   RTS               ; After the long return, return to the short-call dispatcher.
```

### 39:BC7B

Choose admission, active processing or retirement.

```asm
; Source    M   X   Instruction       Interpretation
39:BC7B   8   8   SEP #$30          ; Force 8-bit A and indices on every invocation.
39:BC7D   8   8   LDX $01           ; Primary state is an even byte offset, already scaled for a word table.
39:BC7F   8   8   JMP ($BC82,X)     ; Three local words use program bank $39. The routine does not clamp malformed state values.
```

### 39:BC88

Reject a duplicate selector or initialize the scene transition.

```asm
; Source    M   X   Instruction       Interpretation
39:BC88   8   8   JSL $04D3E8       ; $04:D3E8 scans slots $1D18 through $1E08 at stride $10 for occupied records with matching +$0A, excluding this direct page. It returns byte widths and two per other match in Y.
39:BC8C   8   8   TYA
39:BC8D   8   8   BNE $39:BCB4      ; Nonzero Y skips scene setup and takes the same retirement path as state $04. The alias IDs are distinct for this comparison.
39:BC8F   8   8   LDA #$E0
39:BC91   8   8   STA $00CB         ; Set the fixed-color shadow to $E0.
39:BC94   8   8   STA $2132         ; Also write the fixed-color port immediately.
39:BC97   8   8   LDA #$00
39:BC99   8   8   STA $00C9         ; Zero the color-window shadow and its port.
39:BC9C   8   8   STA $2130
39:BC9F   8   8   STA $7FCDA0       ; Clear the shared scene-ready flag.
39:BCA3   8   8   LDA #$A6
39:BCA5   8   8   STA $00CA         ; Set the color-math shadow to $A6.
39:BCA8   8   8   STA $2131         ; Apply that value to the hardware port.
39:BCAB   8   8   LDA #$02
39:BCAD   8   8   STA $01           ; Enter the active handler on the next dispatch.
39:BCAF   8   8   STZ $02           ; Start at phase zero and clear the phase counter.
39:BCB1   8   8   STZ $03
39:BCB3   8   8   RTL
```

### 39:BCB4

Release the event through the standard slot cleanup.

```asm
; Source    M   X   Instruction       Interpretation
39:BCB4   8   8   SEP #$20
39:BCB6   8   8   STZ $1F60         ; Clear the shared pause restoration selector even on duplicate rejection.
39:BCB9   8   8   JML $02D917       ; Tail-call $02:D917. A nonzero +$0C pointer clears its byte in bank $7E. The helper clears local words +$00, +$02 and +$0E, returning with 8-bit A and 16-bit indices.
```

### 39:BCBD

Call one active phase and return to the veneer.

```asm
; Source    M   X   Instruction       Interpretation
39:BCBD   8   8   LDX $02           ; Read the secondary byte offset from the event record.
39:BCBF   8   8   JSR ($BCC3,X)     ; The fourteen words at $39:BCC3 cover even offsets $00 through $1A. Repeated entries schedule three transfer pairs.
39:BCC2   8   8   RTL               ; A phase normally returns here through RTS. Phase $14 falls through into $16 inside its own call.
```

### 39:BCDF

Wait for the player to reach the scene threshold.

```asm
; Source    M   X   Instruction       Interpretation
39:BCDF   8   8   REP #$20
39:BCE1  16   8   LDA $09DD         ; Read the player integer X coordinate as a word.
39:BCE4  16   8   CMP #$1A10        ; Compare to $1A10 (6672 pixels), distinct from the placement X coordinate of 6784.
39:BCE7  16   8   SEP #$20
39:BCE9   8   8   BCC $39:BCEF      ; Carry clear waits. SEP only narrowed A and preserved carry.
39:BCEB   8   8   INC $02           ; Advance the phase by two without incrementing the fade counter on this call.
39:BCED   8   8   INC $02
39:BCEF   8   8   RTS
```

### 39:BCF0

Increase the three fade shadows before checking completion.

```asm
; Source    M   X   Instruction       Interpretation
39:BCF0   8   8   INC $03           ; Increment the local byte counter before deriving intensity.
39:BCF2   8   8   LDA $03
39:BCF4   8   8   LSR A
39:BCF5   8   8   LSR A
39:BCF6   8   8   AND #$1F          ; Use bits 2 through 6 as a five-bit value.
39:BCF8   8   8   CMP #$1F          ; The first maximum is counter 124 decimal.
39:BCFA   8   8   PHP               ; Preserve the comparison across the three writes.
39:BCFB   8   8   STA $00CB         ; Set the same value in $00CB, $00CC and $00CD.
39:BCFE   8   8   STA $00CC
39:BD01   8   8   STA $00CD
39:BD04   8   8   PLP               ; Restore the status saved in byte mode.
```

### 39:BD05

Switch the mask and start the blackout wait.

```asm
; Source    M   X   Instruction       Interpretation
39:BD05   8   8   BCC $39:BD14      ; Carry clear keeps fading on the next call.
39:BD07   8   8   LDA #$08
39:BD09   8   8   STA $03           ; After reaching intensity 31, replace the counter with eight.
39:BD0B   8   8   INC $02           ; Select phase $04.
39:BD0D   8   8   INC $02
39:BD0F   8   8   LDA #$13
39:BD11   8   8   STA $00C1         ; Write $13 to the main-screen mask shadow, clearing the BG3 bit relative to $17.
39:BD14   8   8   RTS
```

### 39:BD15

Reset BG2 and change the BG3 map configuration.

```asm
; Source    M   X   Instruction       Interpretation
39:BD15   8   8   DEC $03           ; Wait exactly eight calls by decrementing before the zero test.
39:BD17   8   8   BNE $39:BD2C
39:BD19   8   8   JSR $BDE2         ; Reset BG2 scroll, position and target offsets.
39:BD1C   8   8   LDA #$09
39:BD1E   8   8   STA $00CE         ; Set the BG3 map shadow to $09.
39:BD21   8   8   STA $2109         ; Apply it to BG3SC.
39:BD24   8   8   LDA #$50
39:BD26   8   8   STA $03           ; Store $50 locally. Phase $06 waits on $0040 and overwrites this byte with $7F, so this store does not impose an 80-call wait.
39:BD28   8   8   INC $02           ; Select phase $06.
39:BD2A   8   8   INC $02
39:BD2C   8   8   RTS
```

### 39:BD2D

Start the first object request when the service is idle.

```asm
; Source    M   X   Instruction       Interpretation
39:BD2D   8   8   LDA $0040
39:BD30   8   8   BNE $39:BD52      ; Do not touch the saved selector or counter while $0040 is nonzero.
39:BD32   8   8   LDA $1F18
39:BD35   8   8   STA $0E           ; Preserve the previous object selector in the slot.
39:BD37   8   8   LDA #$10
39:BD39   8   8   STA $1F18         ; Install object selector $10.
39:BD3C   8   8   LDA #$02
39:BD3E   8   8   STA $1F19         ; Start the tile selector at two.
39:BD41   8   8   JSL $00B1DC       ; $00:B1DC schedules the object service through $00:B1E0, which writes $10 to $0040 before scheduling.
39:BD45   8   8   LDA #$4C
39:BD47   8   8   STA $1F60         ; Set the additional pause restoration selector to $4C.
39:BD4A   8   8   LDA #$7F
39:BD4C   8   8   STA $03           ; Set 127 ticks for the later descending fade. This value survives all three transfer pairs.
39:BD4E   8   8   INC $02           ; Advance to the first object completion wait.
39:BD50   8   8   INC $02
39:BD52   8   8   RTS
```

### 39:BD53

Wait for an object transfer and request the corresponding tile transfer.

```asm
; Source    M   X   Instruction       Interpretation
39:BD53   8   8   LDA $0040
39:BD56   8   8   BNE $39:BD63      ; Phases $08, $0C and $10 remain here until $0040 is zero.
39:BD58   8   8   INC $02           ; Select the following tile completion phase.
39:BD5A   8   8   INC $02
39:BD5C   8   8   INC $1F18         ; Increment $1F18 before the tile call. The successive values are $11, $12 and $13.
39:BD5F   8   8   JSL $00B5A5       ; $00:B5A5 enters $00:B5A9, which sets $1F5D bit 2. The tile selectors here are 2, 3 and 4.
39:BD63   8   8   RTS
```

### 39:BD64

Wait for the tile service and optionally queue another object selector.

```asm
; Source    M   X   Instruction       Interpretation
39:BD64   8   8   LDA $1F5D
39:BD67   8   8   BIT #$04
39:BD69   8   8   BNE $39:BD7F      ; Phases $0A, $0E and $12 wait while bit 2 is set.
39:BD6B   8   8   INC $02           ; Advance by one word before deciding whether to request another object.
39:BD6D   8   8   INC $02
39:BD6F   8   8   INC $1F19         ; Increment the tile selector after completion.
39:BD72   8   8   LDA $1F19
39:BD75   8   8   CMP #$05
39:BD77   8   8   BCS $39:BD7F      ; Values at least five end the chain. In the normal sequence this leaves $1F18 = $13 without requesting that object.
39:BD79   8   8   JSL $00B1DC       ; For tile selectors three and four, request object selectors $11 and $12 respectively.
39:BD7D   8   8   BRA $39:BD7F      ; Branch to the immediately following shared return.
```

### 39:BD7F

Return from the tile wait.

```asm
; Source    M   X   Instruction       Interpretation
39:BD7F   8   8   RTS               ; Return to the active dispatcher on wait, reschedule or completion.
```

### 39:BD80

Initialize BG3 tracking and restore the object selector.

```asm
; Source    M   X   Instruction       Interpretation
39:BD80   8   8   JSR $BE17         ; Seed slot history from the existing BG3 shadows, adding 192 pixels to horizontal scroll.
39:BD83   8   8   LDA $0E
39:BD85   8   8   STA $1F18         ; Restore the exact pre-transition object selector.
39:BD88   8   8   STZ $1F19         ; Clear the tile selector instead of restoring its prior value. No transfer is requested here.
39:BD8B   8   8   LDA #$17
39:BD8D   8   8   STA $00C1         ; Restore mask $17 with BG3 enabled.
39:BD90   8   8   INC $02           ; Set phase $16 and fall through into the first tracking and fade update without another dispatch.
39:BD92   8   8   INC $02
```

### 39:BD94

Track BG3 and count the descending fade.

```asm
; Source    M   X   Instruction       Interpretation
39:BD94   8   8   JSR $BE40         ; Update both axes before the fade counter is decremented.
39:BD97   8   8   DEC $03           ; The first call reduces $7F to $7E.
39:BD99   8   8   PHP               ; Save the zero flag from DEC, independent of the subsequent shifted intensity.
39:BD9A   8   8   LDA $03
39:BD9C   8   8   LSR A
39:BD9D   8   8   LSR A
39:BD9E   8   8   AND #$1F          ; Extract the same five intensity bits as the rising fade.
39:BDA0   8   8   STA $00CB         ; Update all three fade shadows.
39:BDA3   8   8   STA $00CC
39:BDA6   8   8   STA $00CD
39:BDA9   8   8   PLP               ; Restore the decrement result and byte widths.
```

### 39:BDAA

Start the post-fade delay only at counter zero.

```asm
; Source    M   X   Instruction       Interpretation
39:BDAA   8   8   BNE $39:BDB4      ; An intensity of zero by itself is insufficient. The counter must have reached zero.
39:BDAC   8   8   LDA #$1E
39:BDAE   8   8   STA $03           ; After 127 descending updates, wait another 30.
39:BDB0   8   8   INC $02           ; Advance to phase $18.
39:BDB2   8   8   INC $02
39:BDB4   8   8   RTS
```

### 39:BDB5

Publish scene readiness after the delay.

```asm
; Source    M   X   Instruction       Interpretation
39:BDB5   8   8   JSR $BE40         ; Tracking continues throughout the delay.
39:BDB8   8   8   DEC $03
39:BDBA   8   8   BNE $39:BDC6      ; Wait until the thirtieth decrement.
39:BDBC   8   8   INC $02           ; Select phase $1A.
39:BDBE   8   8   INC $02
39:BDC0   8   8   LDA #$01
39:BDC2   8   8   STA $7FCDA0       ; Publish one to the shared scene-ready byte. This handler does not move the boss.
39:BDC6   8   8   RTS
```

### 39:BDC7

Freeze BG3 on the first actor state test.

```asm
; Source    M   X   Instruction       Interpretation
39:BDC7   8   8   LDA $0D19
39:BDCA   8   8   CMP #$04          ; Test the state byte of the first ordinary actor record. No actor ID comparison is made.
39:BDCC   8   8   BEQ $39:BDD3      ; Exactly four skips tracking, even before the second gate succeeds.
39:BDCE   8   8   JSR $BE40         ; Otherwise continue tracking and do not test $0058.
39:BDD1   8   8   BRA $39:BDE1      ; Return without changing the primary state.
```

### 39:BDD3

Require a second state before restoring BG2.

```asm
; Source    M   X   Instruction       Interpretation
39:BDD3   8   8   LDA $0058
39:BDD6   8   8   CMP #$04
39:BDD8   8   8   BNE $39:BDE1      ; If $0058 differs from four, return without tracking or restoring. Both bytes are tested anew on each call.
39:BDDA   8   8   JSR $BDFF         ; Restore the regular BG2 target offsets.
39:BDDD   8   8   LDA #$04
39:BDDF   8   8   STA $01           ; Set primary state four. The next event dispatch runs cleanup.
39:BDE1   8   8   RTS
```

### 39:BDE2

Reset BG2 coordinates and install the transition offsets.

```asm
; Source    M   X   Instruction       Interpretation
39:BDE2   8   8   PHP
39:BDE3   8   8   REP #$20          ; Widen A for all six coordinate words.
39:BDE5  16   8   STZ $00BB         ; Clear both BG2 scroll shadow words.
39:BDE8  16   8   STZ $00B9
39:BDEB  16   8   STZ $1E9D         ; Clear the two BG2 integer coordinates.
39:BDEE  16   8   STZ $1EA0
39:BDF1  16   8   LDA #$0100
39:BDF4  16   8   STA $1EA2         ; Set the horizontal offset to 256 pixels.
39:BDF7  16   8   LDA #$03F0
39:BDFA  16   8   STA $1EA4         ; Set the vertical offset to 1008 pixels.
39:BDFD  16   8   PLP               ; Restore the calling phase status.
```

### 39:BDFE

Return from BG2 reset.

```asm
; Source    M   X   Instruction       Interpretation
39:BDFE   8   8   RTS               ; Resume the map-configuration phase with byte widths.
```

### 39:BDFF

Restore the ordinary BG2 targets after both tests pass.

```asm
; Source    M   X   Instruction       Interpretation
39:BDFF   8   8   PHP
39:BE00   8   8   SEP #$20
39:BE02   8   8   LDA #$17
39:BE04   8   8   STA $00C1         ; Write mask $17 again.
39:BE07   8   8   REP #$20
39:BE09  16   8   LDA #$0080
39:BE0C  16   8   STA $1EA2         ; Restore horizontal offset 128.
39:BE0F  16   8   LDA #$0180
39:BE12  16   8   STA $1EA4         ; Restore vertical offset 384 without clearing the current scroll.
39:BE15  16   8   PLP               ; Restore caller status.
```

### 39:BE16

Return from target restoration.

```asm
; Source    M   X   Instruction       Interpretation
39:BE16   8   8   RTS               ; The caller now selects primary state four.
```

### 39:BE17

Preserve the event direct page for scroll seeding.

```asm
; Source    M   X   Instruction       Interpretation
39:BE17   8   8   PHP
39:BE18   8   8   SEP #$30
39:BE1A   8   8   PHD               ; Push the event direct page before pushing zero.
39:BE1B   8   8   PEA $0000
39:BE1E   8   8   PLD               ; Temporarily load direct page zero.
39:BE1F   8   8   PLD               ; Immediately recover the event direct page. No direct-page access intervenes.
39:BE20   8   8   JSR $BE25         ; The seed helper therefore writes to the current event slot.
39:BE23   8   8   PLP               ; Restore the caller widths.
```

### 39:BE24

Return after initializing history.

```asm
; Source    M   X   Instruction       Interpretation
39:BE24   8   8   RTS               ; Resume phase $14 with 8-bit A and indices.
```

### 39:BE25

Seed tracking from the existing BG3 state.

```asm
; Source    M   X   Instruction       Interpretation
39:BE25   8   8   PHP
39:BE26   8   8   SEP #$20
39:BE28   8   8   STZ $07           ; Clear bytes +$07 and +$04 immediately before the two history words.
39:BE2A   8   8   STZ $04
39:BE2C   8   8   REP #$21          ; Switch to 16-bit A and clear carry for the addition.
39:BE2E  16   8   LDA $00BD
39:BE31  16   8   ADC #$00C0        ; Add $00C0 to the existing X shadow, modulo 65536.
39:BE34  16   8   STA $00BD         ; Publish the adjusted X value and seed the horizontal slot history.
39:BE37  16   8   STA $08
39:BE39  16   8   LDA $00BF
39:BE3C  16   8   STA $05           ; Seed vertical history from the current Y shadow without adding a bias.
39:BE3E  16   8   PLP               ; Restore caller flags.
```

### 39:BE3F

Return after seeding both axes.

```asm
; Source    M   X   Instruction       Interpretation
39:BE3F   8   8   RTS               ; Resume the direct-page wrapper.
```

### 39:BE40

Compute both half-camera targets and handle nonnegative horizontal deltas.

```asm
; Source    M   X   Instruction       Interpretation
39:BE40   8   8   PHP               ; The phase calls with 8-bit registers. Save flags before widening A.
39:BE41   8   8   REP #$20
39:BE43  16   8   LDA $1E5D
39:BE46  16   8   LSR A             ; Logical right shift floors the unsigned 16-bit camera X divided by two.
39:BE47  16   8   SEC
39:BE48  16   8   SBC #$0A00        ; Subtract $0A00 and store the provisional X target.
39:BE4B  16   8   STA $00BD
39:BE4E  16   8   LDA $1E60
39:BE51  16   8   LSR A
39:BE52  16   8   SEC
39:BE53  16   8   SBC #$0080        ; Likewise subtract $0080 from floor(camera Y / 2).
39:BE56  16   8   STA $00BF
39:BE59  16   8   SEC
39:BE5A  16   8   LDA $00BD
39:BE5D  16   8   SBC $08           ; Subtract previous X in the event slot from the provisional target.
39:BE5F  16   8   BMI $39:BE82      ; Bit 15 of the word difference chooses the negative direction.
39:BE61  16   8   CMP #$0010
39:BE64  16   8   BMI $39:BEA5      ; A nonnegative difference below 16 accepts the target unchanged.
39:BE66  16   8   CMP #$0108
39:BE69  16   8   BMI $39:BE77      ; A difference from 16 through 263 moves by one positive step.
39:BE6B  16   8   SEC
39:BE6C  16   8   LDA $00BD
39:BE6F  16   8   SBC #$0100        ; At least 264 subtracts exactly one 256-pixel page from the target, even if the remaining difference exceeds 16.
39:BE72  16   8   STA $00BD
39:BE75  16   8   BRA $39:BEA5      ; Process vertical movement next.
```

### 39:BE77

Limit a positive horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
39:BE77  16   8   CLC
39:BE78  16   8   LDA $08
39:BE7A  16   8   ADC #$0010        ; Advance 16 pixels from the previous X instead of adjusting the target.
39:BE7D  16   8   STA $00BD
39:BE80  16   8   BRA $39:BEA5      ; Continue to the vertical correction.
```

### 39:BE82

Handle a negative horizontal delta.

```asm
; Source    M   X   Instruction       Interpretation
39:BE82  16   8   EOR #$FFFF        ; Form the 16-bit magnitude by complementing the delta and adding one.
39:BE85  16   8   INC A
39:BE86  16   8   CMP #$0010
39:BE89  16   8   BMI $39:BEA5      ; A magnitude below 16 keeps the provisional target.
39:BE8B  16   8   CMP #$0108
39:BE8E  16   8   BMI $39:BE9C      ; Magnitudes 16 through 263 use the negative step.
39:BE90  16   8   CLC
39:BE91  16   8   LDA $00BD
39:BE94  16   8   ADC #$0100        ; At magnitude 264 or above add one page to the target.
39:BE97  16   8   STA $00BD
39:BE9A  16   8   BRA $39:BEA5      ; Pass the corrected X to the vertical stage.
```

### 39:BE9C

Limit a negative horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
39:BE9C  16   8   SEC
39:BE9D  16   8   LDA $08
39:BE9F  16   8   SBC #$0010        ; Subtract 16 pixels from the prior X.
39:BEA2  16   8   STA $00BD         ; Publish X and fall through to the Y comparison.
```

### 39:BEA5

Correct nonnegative vertical motion independently of X.

```asm
; Source    M   X   Instruction       Interpretation
39:BEA5  16   8   SEC
39:BEA6  16   8   LDA $00BF
39:BEA9  16   8   SBC $05           ; Subtract the slot Y history from the camera-derived target.
39:BEAB  16   8   BMI $39:BECE      ; The sign bit selects the negative path.
39:BEAD  16   8   CMP #$0010
39:BEB0  16   8   BMI $39:BEF1      ; Below 16 accept the target.
39:BEB2  16   8   CMP #$0108
39:BEB5  16   8   BMI $39:BEC3      ; Below 264 use a positive 16-pixel step.
39:BEB7  16   8   SEC
39:BEB8  16   8   LDA $00BF
39:BEBB  16   8   SBC #$0100        ; Otherwise subtract one page from target Y.
39:BEBE  16   8   STA $00BF
39:BEC1  16   8   BRA $39:BEF1      ; Join the history writes.
```

### 39:BEC3

Limit a positive vertical step.

```asm
; Source    M   X   Instruction       Interpretation
39:BEC3  16   8   CLC
39:BEC4  16   8   LDA $05
39:BEC6  16   8   ADC #$0010        ; Advance 16 pixels from the previous slot Y.
39:BEC9  16   8   STA $00BF
39:BECC  16   8   BRA $39:BEF1      ; Join the history writes.
```

### 39:BECE

Correct a negative vertical delta.

```asm
; Source    M   X   Instruction       Interpretation
39:BECE  16   8   EOR #$FFFF        ; Form the word magnitude.
39:BED1  16   8   INC A
39:BED2  16   8   CMP #$0010
39:BED5  16   8   BMI $39:BEF1      ; Below 16 keep the target.
39:BED7  16   8   CMP #$0108
39:BEDA  16   8   BMI $39:BEE8      ; Magnitudes 16 through 263 take the negative step.
39:BEDC  16   8   CLC
39:BEDD  16   8   LDA $00BF
39:BEE0  16   8   ADC #$0100        ; At 264 or above add one page to the target.
39:BEE3  16   8   STA $00BF
39:BEE6  16   8   BRA $39:BEF1      ; Join the history writes.
```

### 39:BEE8

Limit a negative vertical step.

```asm
; Source    M   X   Instruction       Interpretation
39:BEE8  16   8   SEC
39:BEE9  16   8   LDA $05
39:BEEB  16   8   SBC #$0010        ; Subtract 16 pixels from the previous Y.
39:BEEE  16   8   STA $00BF         ; Store the adjusted target before updating history.
```

### 39:BEF1

Retain the corrected words for the next call.

```asm
; Source    M   X   Instruction       Interpretation
39:BEF1  16   8   LDA $00BD
39:BEF4  16   8   STA $08           ; Store horizontal history in the event record.
39:BEF6  16   8   LDA $00BF
39:BEF9  16   8   STA $05           ; Store vertical history independently.
39:BEFB  16   8   PLP               ; Restore the caller status including byte widths.
```

### 39:BEFC

Return to the current phase.

```asm
; Source    M   X   Instruction       Interpretation
39:BEFC   8   8   RTS               ; Return to the descending fade, post-fade delay or ongoing tracking phase.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-open-event-audit.md`
- `docs/levels/native-level-animation.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `XSharp/Engine/Entities/Logical/ParallaxPlane.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`

## Open questions

- The stage package uses one persistent env_parallax_plane. It fixes StartDelay at 140 with BackgroundSwitchFrame 132, FadeFrames 127 and BackgroundRiseDelay 30. The ROM waits for the service flags. Actual busy durations and scene scheduling require runtime traces.
- The package seeds scroll at (192,0). Native code adds 192 to the existing X shadow and retains Y. They agree when both initial shadows are zero. BackgroundFollow.Track uses integer subtraction, while the ROM uses 16-bit differences. No out-of-range camera case is asserted here.
- ParallaxPlane.RestoreBackground sets a single restored flag, stopping tracking and selecting the restored BG2 target together. Native code can freeze earlier whenever $0D19 equals four but $0058 does not. Automatic defeat signaling and the exact actor scheduling were not verified.
- The inventory has no $0F placement. Dynamic creation, live slot admission timing, transfer results and rendered output were not measured. No selector parameter branch was found in this routine.
