# X1 — Thunder Slimer defeat cadence, competing effect requests and one-shot bounce

X1 USA 1.0. Four bank $84 JSR instructions target $B791 with byte registers and the defeated owner at D. The normal state-zero path seeds one and immediately decrements it to zero, bypassing $B32A. The other callers use the service for 28 or 29 updates while counting odd clock values, eight double-decrement updates and all 239 nonzero final countdowns. It returns A8/X8 via RTS. Caller flags are ignored and carry is not a success signal. On low clock bits 000 the first branch consumes three random draws before attempting effect $02, including with a full pool. When both low bits are zero the second branch attempts effect $2B and consumes two draws only after allocation. A single vacant slot goes to $02 on a coincident tick. On remainder four modulo eight only $2B is attempted. Cleanup issues three separate fixed $02 requests at X 3320 and Y 912, 928, 944. The XSharp room patch agrees on those positions. With consecutive clocks, native and managed cleanup both occur on call 276 from an odd starting clock or 277 from an even one. The request schedules differ. Across the eight starting residues, native code attempts 34 or 35 scattered effects and 68 or 69 secondary children. ThunderSlimer.OnThink instead makes nine or ten random-position requests while Exploding is true. That predicate excludes the last 239 updates.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Thunder Slimer at D | +$01 | 1 | Primary mode. A negative weapon result selects four for defeat. | `84:AE3D`, `84:AF30` |
| Thunder Slimer at D | +$02 | 1 | Even defeat offset. Combat clears it when arming defeat. | `84:AF32`, `84:B301`, `84:B314`, `84:B330`, `84:B363`, `84:B37A` |
| Thunder Slimer at D | +$05 | 2 | Owner integer X supplies the centers for both requests. | `84:A4EA`, `84:B7E8` |
| Thunder Slimer at D | +$08 | 2 | Owner integer Y supplies both centers and the preceding auxiliary index. | `84:A501`, `84:B7F0`, `84:B832` |
| Thunder Slimer at D | +$11 | 1 | Flags copied into the $2B child after OR with $32. | `84:B7C8` |
| Thunder Slimer at D | +$18 | 2 | The early and final countdowns use the low byte. The odd-tick phase initializes both bytes and the indexed phase explicitly clears the high byte. | `84:B324`, `84:B326`, `84:B348`, `84:B352`, `84:B367`, `84:B369`, `84:B36D`, `84:B37E`, `84:B380`, `84:B881` |
| Thunder Slimer at D | +$27 | 1 | HP sentinel $FF throughout the wait. Cleanup publishes zero. | `84:B318`, `84:B38D` |
| Thunder Slimer at D | +$30 | 1 | Contact suppression increments on defeat entry. | `84:B31A` |
| Small effect at $1928 + $20 times slot | +$00 | 2 | Vacancy is a zero word. Success increments only status, leaving the first-update latch clear. | `82:82D8`, `84:A484`, `84:B7C0`, `83:F945`, `83:F949`, `82:839A` |
| Small effect at $1928 + $20 times slot | +$04 | 1 | Fractional X enters the 16.8 position adder without a producer reset. | `82:820D`, `82:8211` |
| Small effect at $1928 + $20 times slot | +$05 | 2 | Integer X, scattered for $02 or group-relative for $2B. | `84:A4A0`, `84:B7EA`, `82:8071`, `82:821E` |
| Small effect at $1928 + $20 times slot | +$07 | 1 | Fractional Y remains separate from the integer bounce clamp. | `82:8223`, `82:8227`, `83:F9BF` |
| Small effect at $1928 + $20 times slot | +$08 | 2 | Integer Y checked against the one-shot threshold before culling. | `84:A4A6`, `84:B7F3`, `83:F9BB`, `83:F9BF`, `82:8080` |
| Small effect at $1928 + $20 times slot | +$0A | 1 | Directory selector two for the first request, $2B for the second. | `84:A489`, `84:B7C5`, `80:D36B` |
| Small effect at $1928 + $20 times slot | +$0B | 1 | First child receives five. The second starts at $23 and replaces this byte with slot parity after descriptor lookup. | `84:A495`, `84:B7D1`, `83:F94D`, `83:F980`, `83:F9AC`, `83:F9E5` |
| Small effect at $1928 + $20 times slot | +$0C | 2 | Secondary Y threshold $03B8, or 952 pixels. Zero disables further bounces. | `84:B7D9`, `83:F9B7`, `83:F9C1` |
| Small effect at $1928 + $20 times slot | +$10 | 1 | Local update counter used to alternate submission between neighboring slots. | `83:F97C`, `83:F9CE`, `83:F9E2` |
| Small effect at $1928 + $20 times slot | +$11 | 1 | Owner flags OR $32 at spawn. Child setup then preserves bits four through six. | `84:B7CC`, `83:F964`, `83:F968`, `83:F970` |
| Small effect at $1928 + $20 times slot | +$12 | 1 | Child submission class from the selected control record. | `83:F975` |
| Small effect at $1928 + $20 times slot | +$16 | 1 | First child receives eight from the low packed byte. Second child installs its own family from the descriptor. | `84:A48F`, `83:F97A` |
| Small effect at $1928 + $20 times slot | +$18 | 1 | The first child clears this field. The second assigns a lookup byte in its first update. | `84:A498`, `83:F962` |
| Small effect at $1928 + $20 times slot | +$1A | 2 | Horizontal velocity in signed 8.8 units. The parameter avoids random replacement on the first update. | `84:B81F`, `83:F982`, `82:818B`, `82:8191`, `82:820F` |
| Small effect at $1928 + $20 times slot | +$1C | 2 | Upward velocity begins at 757. The single bounce applies a modular negation and logical halving before gravity. | `84:B825`, `83:F9C3`, `83:F9CA`, `82:817D`, `82:8183`, `82:8225` |
| Small effect at $1928 + $20 times slot | +$1E | 1 | Vertical acceleration 64 is subtracted before each movement. | `84:B7F9`, `82:8178`, `82:817A` |
| Small effect at $1928 + $20 times slot | +$1F | 1 | The high byte of the $0040 initialization store clears horizontal acceleration. | `84:B7F9`, `82:8186`, `82:8188` |
| Low WRAM | +$00 | 2 | Absolute scratch X starts at -32, becomes the scatter coordinate, then holds signed speed jitter on second-child success. | `84:B796`, `84:A4ED`, `84:A4F4`, `84:A49D`, `84:B806`, `84:B815`, `84:B818` |
| Low WRAM | +$02 | 2 | Absolute scratch Y starts at -32 and becomes the scatter coordinate. | `84:B79C`, `84:A504`, `84:A50B`, `84:A4A3` |
| Low WRAM | +$04 | 2 | X mask $003F, replaced with the chosen offset and then descriptor $0508. | `84:B7A2`, `84:A4E4`, `84:A4E7`, `84:A511`, `84:A48C`, `84:A492` |
| Low WRAM | +$06 | 2 | Y mask $003F and then the sampled offset. | `84:B7A5`, `84:A4FB`, `84:A4FE` |
| Low WRAM | +$08 | 1 | Scatter cadence mask seven, not the owner direct-page Y word. | `84:B7AC`, `84:A4CC` |
| Low WRAM | +$AA1 | 1 | Room control byte raised on entry and cleared at completion. | `84:B332`, `84:B38F` |
| Low WRAM | +$B9C | 1 | One global byte controls the odd phase timer and both cadence gates. | `84:B34C`, `84:B7B3`, `84:A4C9` |
| Low WRAM | +$BA6 | 2 | Shared generator state. The returned low byte equals the new low seed byte. | `84:9089`, `84:908E`, `84:9094`, `84:9098`, `84:909B` |
| Low WRAM | +$1E4D | 2 | Camera X for pre-motion culling. | `82:8073` |
| Low WRAM | +$1E50 | 2 | Camera Y for pre-motion culling. | `82:8082` |
| Low WRAM | +$1E89 | 1 | Room state receives two at cleanup. | `84:B38A` |
| Low WRAM | +$1F9D | 1 | Bookkeeping changed only after a successful first-child allocation in the reviewed path. | `84:A477`, `84:A47C`, `84:A481` |
| Offset pair at $86:C537 + four times group | +$00 | 2 | Signed X offsets are -20, -29, +29, +20 in group order. | `84:B7E4`, `84:B7EA` |
| Offset pair at $86:C537 + four times group | +$02 | 2 | Signed Y offsets are -20, -23, -23, -20 in the same order. | `84:B7ED`, `84:B7F3` |
| Velocity word at $86:C311 + two times group | +$00 | 2 | Signed bases are -512, -256, +256, +512. Each receives 0 through 255 extra units of magnitude from the next draw. | `84:B809`, `84:B81C`, `84:B81F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8F9` | `D6 F9` | `80` | `80:F9D6` | `80:D55A` | Thunder Slimer regular actor bridge. |
| `80:F9D7` | `3D AE 84` | encoded | `84:AE3D` | `80:F9D6` | Program bank $84 owner entry. |
| `84:AE44` | `12 AF` | `84` | `84:AF12` | `84:AE3F` | Combat state with the damage probe. |
| `84:AE46` | `01 B3` | `84` | `84:B301` | `84:AE3F` | Defeat state containing all four callers. |
| `84:AF27` | `43 9B 84` | encoded | `84:9B43` | `84:AF26` | Weapon hit probe. |
| `84:AF4E` | `BE 91 84` | encoded | `84:91BE` | `84:AF4D` | Conditional terrain update on a surviving path. |
| `84:AF52` | `03 9B 84` | encoded | `84:9B03` | `84:AF51` | Body-contact tail transfer. |
| `84:B306` | `12 B3` | `84` | `84:B312` | `84:B303` | Publish the defeat sentinel. |
| `84:B308` | `26 B3` | `84` | `84:B326` | `84:B303` | Decrement an initial wait. |
| `84:B30A` | `4C B3` | `84` | `84:B34C` | `84:B303` | Count odd ticks. |
| `84:B30C` | `6B B3` | `84` | `84:B36B` | `84:B303` | Decrement twice per admitted update. |
| `84:B30E` | `80 B3` | `84` | `84:B380` | `84:B303` | Count down the final wait. |
| `84:B310` | `88 B3` | `84` | `84:B388` | `84:B303` | Immediate cleanup entry. |
| `84:B31F` | `A2 88 80` | encoded | `80:88A2` | `84:B31E` | One-time defeat request. |
| `84:B32B` | `91 B7` | `84` | `84:B791` | `84:B32A` | Initial-wait caller. |
| `84:B35B` | `2B B8` | `84` | `84:B82B` | `84:B35A` | Odd-tick auxiliary update. |
| `84:B35E` | `91 B7` | `84` | `84:B791` | `84:B35D` | Odd-count phase caller. |
| `84:B372` | `7F B8` | `84` | `84:B87F` | `84:B371` | Even-indexed auxiliary update. |
| `84:B375` | `91 B7` | `84` | `84:B791` | `84:B374` | Double-decrement caller. |
| `84:B385` | `91 B7` | `84` | `84:B791` | `84:B384` | Final-wait caller. |
| `84:B39E` | `00 80 84` | encoded | `84:8000` | `84:B39D` | Room event control. |
| `84:B3A4` | `7F A3 84` | encoded | `84:A37F` | `84:B3A3` | Owner-side completion request. |
| `84:B3BC` | `62 A4 84` | encoded | `84:A462` | `84:B3BB` | First fixed position. |
| `84:B3C6` | `62 A4 84` | encoded | `84:A462` | `84:B3C5` | Second fixed position. |
| `84:B3D0` | `62 A4 84` | encoded | `84:A462` | `84:B3CF` | Third fixed position. |
| `84:B3F0` | `98 83 82` | encoded | `82:8398` | `84:B3EF` | Release the actor. |
| `84:B339` | `E3 C4` | `86` | `86:C4E3` | `84:B341` | Ten-byte source address. The move instruction encodes source bank $86. |
| `84:B33C` | `22 0B` | `7E` | `7E:0B22` | `84:B341` | Low WRAM destination, represented by the canonical $7E mirror. MVN encodes bank zero. |
| `84:B7B0` | `C6 A4 84` | encoded | `84:A4C6` | `84:B7AF` | Parameter-driven shared request, ahead of the frame gate. |
| `84:B7BB` | `D3 82 82` | encoded | `82:82D3` | `84:B7BA` | First-free small-effect slot. |
| `84:B7DD` | `86 90 84` | encoded | `84:9086` | `84:B7DC` | Draw the shared group index. |
| `84:B800` | `86 90 84` | encoded | `84:9086` | `84:B7FF` | Draw the speed perturbation from the next state. |
| `84:B7E5` | `37 C5` | `86` | `86:C537` | `84:B7E4` | Signed X offsets, stride four. |
| `84:B7EE` | `39 C5` | `86` | `86:C539` | `84:B7ED` | Signed Y offsets in the second word of each pair. |
| `84:B80A` | `11 C3` | `86` | `86:C311` | `84:B809` | Base speed sign test, stride two. |
| `84:B81D` | `11 C3` | `86` | `86:C311` | `84:B81C` | Use the same base to complete the speed. |
| `84:A4D2` | `86 90 84` | encoded | `84:9086` | `84:A4D1` | Control selector draw. |
| `84:A4DB` | `A2 88 80` | encoded | `80:88A2` | `84:A4DA` | Control request before positioning. |
| `84:A4E1` | `86 90 84` | encoded | `84:9086` | `84:A4E0` | Scatter X draw. |
| `84:A4F8` | `86 90 84` | encoded | `84:9086` | `84:A4F7` | Scatter Y draw. |
| `84:A515` | `62 A4 84` | encoded | `84:A462` | `84:A514` | Create the scattered $02 effect. |
| `84:A468` | `D3 82 82` | encoded | `82:82D3` | `84:A467` | First search for an effect slot. |
| `80:F425` | `22 F5` | `80` | `80:F522` | `80:D36F` | Bank $80 word at $F3CF plus twice $2B. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Secondary child entry in bank $83. |
| `83:F98A` | `86 90 84` | encoded | `84:9086` | `83:F989` | Optional replacement draw. |
| `83:F997` | `86 90 84` | encoded | `84:9086` | `83:F996` | Second optional draw. |
| `83:F9B2` | `07 8F 84` | encoded | `84:8F07` | `83:F9B1` | Select the sequence. |
| `83:F9D1` | `6E 80 82` | encoded | `82:806E` | `83:F9D0` | Pre-motion bounds check. |
| `83:F9D7` | `98 83 82` | encoded | `82:8398` | `83:F9D6` | Release outside the bounds. |
| `83:F9DB` | `74 81 82` | encoded | `82:8174` | `83:F9DA` | Signed movement service. |
| `83:F9DF` | `EA 8E 84` | encoded | `84:8EEA` | `83:F9DE` | Sequence advance. |
| `83:F9F0` | `B4 80 82` | encoded | `82:80B4` | `83:F9EF` | Submit on the chosen slot parity. |
| `83:F95B` | `25 E0` | `86` | `86:E025` | `83:F95A` | One field of the child control directory indexed with a four-byte stride. |
| `83:F973` | `28 E0` | `86` | `86:E028` | `83:F972` | One field of the child control directory indexed with a four-byte stride. |
| `83:F978` | `26 E0` | `86` | `86:E026` | `83:F977` | One field of the child control directory indexed with a four-byte stride. |
| `83:F9AF` | `27 E0` | `86` | `86:E027` | `83:F9AE` | One field of the child control directory indexed with a four-byte stride. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Regular actor directory

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Actor type three uses the regular 64-byte pool.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double the ID to select a word at $80:F8F9 for actor $03.
```

### 80:F9D6

Regular actor $03 bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F9D6   8   8   JSL $84AE3D       ; Enter the owner with byte registers.
80:F9DA   8   8   RTS
```

### 84:AE3D

The actor mode selects combat or defeat

```asm
; Source    M   X   Instruction       Interpretation
84:AE3D   8   8   LDX $01           ; Read the byte offset at +$01.
84:AE3F   8   8   JMP ($AE42,X)     ; Offset four enters the defeat phase table.
```

### 84:AF12

A negative weapon probe schedules phase zero for the next actor call

```asm
; Source    M   X   Instruction       Interpretation
84:AF12   8   8   LDX $02
84:AF14   8   8   JSR ($AF55,X)     ; The current action runs before the probe.
84:AF17   8   8   JSR $B629
84:AF1A   8   8   JSR $B3F3
84:AF1D   8   8   JSR $B43C
84:AF20   8   8   LDA $33
84:AF22   8   8   EOR #$40
84:AF24   8   8   STA $33
84:AF26   8   8   JSL $849B43       ; Test the player weapon pool.
84:AF2A   8   8   BEQ $84:AF3D      ; Zero bypasses both damage transitions.
84:AF2C   8   8   BPL $84:AF35      ; A positive response selects a temporary hit state.
84:AF2E   8   8   LDA #$04
84:AF30   8   8   STA $01           ; A negative response selects mode four.
84:AF32   8   8   STZ $02           ; Clear the phase before returning. The initial wait therefore runs from the value seeded at $B324.
84:AF34   8   8   RTL
```

### 84:AF35

The two surviving response paths retain the combat mode

```asm
; Source    M   X   Instruction       Interpretation
84:AF35   8   8   LDA #$08
84:AF37   8   8   STA $38           ; Set the temporary hit count.
84:AF39   8   8   LDA #$05
84:AF3B   8   8   STA $28
84:AF3D   8   8   LDA $38
84:AF3F   8   8   BEQ $84:AF49
84:AF41   8   8   DEC $38           ; A positive countdown decreases even on the hit update.
84:AF43   8   8   BNE $84:AF49
84:AF45   8   8   LDA #$03
84:AF47   8   8   STA $28           ; Restore the normal response row at zero.
84:AF49   8   8   LDA $33
84:AF4B   8   8   BMI $84:AF51      ; Skip the terrain call when the sign bit is set.
84:AF4D   8   8   JSL $8491BE
84:AF51   8   8   JML $849B03       ; Finish via the body-contact service.
```

### 84:B82B

Odd-tick predecessor leaves both register widths narrow

```asm
; Source    M   X   Instruction       Interpretation
84:B82B   8   8   REP #$30
84:B82D  16  16   LDA $18           ; Load the current interval word.
84:B82F  16  16   STA $0000
84:B832  16  16   LDA $08
84:B834  16  16   SEC
84:B835  16  16   SBC #$0300
84:B838  16  16   ASL A             ; Double the integer Y displacement from $0300.
84:B839  16  16   TAX
84:B83A  16  16   STA $0002         ; Save the ascending-loop origin.
84:B83D  16  16   LDA $1E90
84:B840  16  16   STA $7FD1C0
84:B844  16  16   INC A
84:B845  16  16   STA $7FD000,X
84:B849  16  16   DEC $0000
84:B84C  16  16   BNE $84:B854      ; Only a zero counter reloads the interval.
84:B84E  16  16   LDY $18
84:B850  16  16   STY $0000
84:B853  16  16   INC A
84:B854  16  16   DEX
84:B855  16  16   DEX
84:B856  16  16   BPL $84:B844      ; Iterate backwards in two-byte steps.
84:B858  16  16   LDA $18
84:B85A  16  16   STA $0000
84:B85D  16  16   LDX $0002         ; Restart on the other side of the origin.
84:B860  16  16   INX
84:B861  16  16   INX
84:B862  16  16   LDA $1E90
84:B865  16  16   DEC A
84:B866  16  16   STA $7FD000,X
84:B86A  16  16   DEC $0000
84:B86D  16  16   BNE $84:B875      ; The other direction has its own interval countdown.
84:B86F  16  16   LDY $18
84:B871  16  16   STY $0000
84:B874  16  16   DEC A
84:B875  16  16   INX
84:B876  16  16   INX
84:B877  16  16   CPX #$01C0
84:B87A  16  16   BNE $84:B865      ; Stop at the exclusive byte offset $01C0.
84:B87C  16  16   SEP #$30          ; Return in byte mode before the JSR at $B35D.
84:B87E   8   8   RTS
```

### 84:B87F

The double-decrement predecessor also restores byte mode

```asm
; Source    M   X   Instruction       Interpretation
84:B87F   8   8   REP #$30
84:B881  16  16   LDX $18           ; Take one of the eight even start offsets from the owner timer.
84:B883  16  16   TXA
84:B884  16  16   LSR A
84:B885  16  16   EOR #$FFFF
84:B888  16  16   INC A
84:B889  16  16   STA $7FD000,X
84:B88D  16  16   TXA
84:B88E  16  16   CLC
84:B88F  16  16   ADC #$0010        ; The auxiliary loop advances in steps of sixteen bytes.
84:B892  16  16   TAX
84:B893  16  16   CMP #$01C0
84:B896  16  16   BCC $84:B883      ; Stop at or above offset $01C0.
84:B898  16  16   SEP #$30          ; Caller three thus also enters $B791 in byte mode.
84:B89A   8   8   RTS
```

### 84:B301

Thunder Slimer defeat entry uses an even phase byte

```asm
; Source    M   X   Instruction       Interpretation
84:B301   8   8   LDX $02           ; The local +$02 state is a byte offset into this bank.
84:B303   8   8   JMP ($B306,X)     ; Dispatch six words. Only four of those paths contain a short call to $B791.
```

### 84:B312

Publish the sentinel and seed the first timer

```asm
; Source    M   X   Instruction       Interpretation
84:B312   8   8   LDA #$02
84:B314   8   8   STA $02           ; Select offset two, then fall directly into that phase.
84:B316   8   8   LDA #$FF
84:B318   8   8   STA $27           ; The linked effect sees HP $FF while the owner is dying.
84:B31A   8   8   INC $30           ; Raise the contact gate.
84:B31C   8   8   LDA #$21
84:B31E   8   8   JSL $8088A2       ; Emit a control request.
84:B322   8   8   LDA #$01
84:B324   8   8   STA $18           ; The byte starts at one. The very next instruction decrements it on this update.
```

### 84:B326

Call site one is bypassed on the ordinary zero-state path

```asm
; Source    M   X   Instruction       Interpretation
84:B326   8   8   DEC $18           ; A one-byte input of one becomes zero.
84:B328   8   8   BEQ $84:B32E      ; A zero result bypasses the first JSR.
84:B32A   8   8   JSR $B791         ; Reachable if this phase is entered with another countdown.
84:B32D   8   8   RTL               ; Return to the actor bridge without inspecting service flags.
```

### 84:B32E

Set up the odd-tick phase and enter it in the same update

```asm
; Source    M   X   Instruction       Interpretation
84:B32E   8   8   LDA #$04
84:B330   8   8   STA $02           ; Select offset four.
84:B332   8   8   INC $0AA1         ; Raise the room control byte.
84:B335   8   8   REP #$30
84:B337  16  16   PHB               ; Preserve the normal data bank across a block move.
84:B338  16  16   LDX #$C4E3
84:B33B  16  16   LDY #$0B22
84:B33E  16  16   LDA #$0009        ; MVN transfers count plus one bytes, ten here.
84:B341  16  16   MVN $86,$00       ; Copy from $86:C4E3 to $00:0B22. Only the control transfer is relevant.
84:B344  16  16   PLB               ; Restore the prior data bank.
84:B345  16  16   LDA #$0001
84:B348  16  16   STA $18           ; Reset the word at +$18 to one before testing parity.
84:B34A  16  16   SEP #$30
```

### 84:B34C

Even ticks and the first fourteen odd ticks use caller two

```asm
; Source    M   X   Instruction       Interpretation
84:B34C   8   8   LDA $0B9C
84:B34F   8   8   LSR A
84:B350   8   8   BCC $84:B35D      ; Even ticks proceed straight to the shared helper.
84:B352   8   8   INC $18           ; Increment on odd ticks only.
84:B354   8   8   LDA $18
84:B356   8   8   CMP #$10
84:B358   8   8   BEQ $84:B361      ; The fifteenth odd tick reaches sixteen and falls into phase six through $B361.
84:B35A   8   8   JSR $B82B         ; Update the auxiliary table before the shared request.
84:B35D   8   8   JSR $B791         ; The request runs on both parities unless transitioning.
84:B360   8   8   RTL               ; Ignore all register results.
```

### 84:B361

Start the double decrement without a separate wait

```asm
; Source    M   X   Instruction       Interpretation
84:B361   8   8   LDA #$06
84:B363   8   8   STA $02           ; Select offset six.
84:B365   8   8   LDA #$10
84:B367   8   8   STA $18           ; Seed the low byte with sixteen.
84:B369   8   8   STZ $19           ; Keep the high byte zero for the word-index helper.
```

### 84:B36B

Caller three runs for eight nonnegative decrements

```asm
; Source    M   X   Instruction       Interpretation
84:B36B   8   8   DEC $18
84:B36D   8   8   DEC $18           ; Paired decrement yields fourteen down to zero, then $FE.
84:B36F   8   8   BMI $84:B378      ; The negative result starts phase eight immediately.
84:B371   8   8   JSR $B87F         ; Use the even +$18 value as a word index.
84:B374   8   8   JSR $B791         ; Request the same service after the auxiliary update.
84:B377   8   8   RTL               ; Return without a result check.
```

### 84:B378

Final wait starts on the transition update

```asm
; Source    M   X   Instruction       Interpretation
84:B378   8   8   LDA #$08
84:B37A   8   8   STA $02           ; Select offset eight.
84:B37C   8   8   LDA #$F0
84:B37E   8   8   STA $18           ; Start at 240 and fall directly through to the decrement.
```

### 84:B380

Caller four runs for countdown values 239 through one

```asm
; Source    M   X   Instruction       Interpretation
84:B380   8   8   DEC $18
84:B382   8   8   BEQ $84:B388      ; The zero update takes the separate cleanup path.
84:B384   8   8   JSR $B791         ; The last 239 nonzero decrements request the shared service.
84:B387   8   8   RTL               ; This fourth caller also ignores all flags.
```

### 84:B388

Final zero bypasses all four service calls

```asm
; Source    M   X   Instruction       Interpretation
84:B388   8   8   LDA #$02
84:B38A   8   8   STA $1E89         ; Publish room state two.
84:B38D   8   8   STZ $27           ; A zero HP byte signals the linked effect to release.
84:B38F   8   8   STZ $0AA1         ; Clear room control bytes.
84:B392   8   8   STZ $0AA8
84:B395   8   8   STZ $1E9A
84:B398   8   8   INC $1E88         ; Advance the room state.
84:B39B   8   8   LDA #$03
84:B39D   8   8   JSL $848000       ; Apply the room event request.
84:B3A1   8   8   LDA #$05
84:B3A3   8   8   JSL $84A37F       ; Complete another owner-side service before the fixed-position requests.
```

### 84:B3A7

Cleanup issues three fixed requests without going through $B791

```asm
; Source    M   X   Instruction       Interpretation
84:B3A7   8   8   REP #$20
84:B3A9  16   8   LDA #$0CF8
84:B3AC  16   8   STA $0000         ; Set integer X to $0CF8.
84:B3AF  16   8   LDA #$0508
84:B3B2  16   8   STA $0004         ; Use the same $0508 descriptor as the scattered request.
84:B3B5  16   8   LDA #$0390
84:B3B8  16   8   STA $0002
84:B3BB  16   8   JSL $84A462       ; First attempt at Y=$0390.
84:B3BF  16   8   LDA #$03A0
84:B3C2  16   8   STA $0002
84:B3C5  16   8   JSL $84A462       ; Second at $03A0 independently of earlier success.
84:B3C9  16   8   LDA #$03B0
84:B3CC  16   8   STA $0002
84:B3CF  16   8   JSL $84A462       ; Third at $03B0. No random offset or cadence test here.
```

### 84:B3D3

Restore four room words before releasing the owner

```asm
; Source    M   X   Instruction       Interpretation
84:B3D3  16   8   LDA $7FD384       ; Read four saved words from the extended WRAM bank.
84:B3D7  16   8   STA $1E5E
84:B3DA  16   8   LDA $7FD386
84:B3DE  16   8   STA $1E60
84:B3E1  16   8   LDA $7FD388
84:B3E5  16   8   STA $1E68
84:B3E8  16   8   LDA $7FD38A
84:B3EC  16   8   STA $1E6E         ; Finish the last restoration.
84:B3EF  16   8   JML $828398       ; Tail transfer into the common release.
```

### 84:B791

Build a four-word parameter rectangle in absolute scratch RAM

```asm
; Source    M   X   Instruction       Interpretation
84:B791   8   8   REP #$20          ; The supplied callers enter in byte mode. Only the accumulator widens here.
84:B793  16   8   LDA #$FFE0
84:B796  16   8   STA $0000         ; Horizontal origin displacement is -32.
84:B799  16   8   LDA #$FFE0
84:B79C  16   8   STA $0002         ; Vertical origin displacement is also -32.
84:B79F  16   8   LDA #$003F
84:B7A2  16   8   STA $0004         ; Both range words are $003F.
84:B7A5  16   8   STA $0006         ; These are absolute low RAM words, separate from the owner state at D.
```

### 84:B7A8

Run the shared request before testing the four-step cadence

```asm
; Source    M   X   Instruction       Interpretation
84:B7A8  16   8   SEP #$20
84:B7AA   8   8   LDA #$07
84:B7AC   8   8   STA $0008         ; The final parameter is one byte at $0008.
84:B7AF   8   8   JSL $84A4C6       ; Run the upstream helper even when no extra child will be requested.
84:B7B3   8   8   LDA $0B9C
84:B7B6   8   8   AND #$03          ; Test both low bits of the frame byte.
84:B7B8   8   8   BNE $84:B828      ; Any nonzero remainder goes directly to the common width reset.
```

### 84:B7BA

Attempt the extra small object only on remainder zero

```asm
; Source    M   X   Instruction       Interpretation
84:B7BA   8   8   JSL $8282D3       ; The allocator scans for a free word and returns A8 with 16-bit indexes.
```

### 84:B7BE

Claim a successful slot and install controller parameters

```asm
; Source    M   X   Instruction       Interpretation
84:B7BE   8  16   BNE $84:B828      ; No slot means no child stores and no random calls on this branch.
84:B7C0   8  16   INC $0000,X       ; Increment the low status byte only.
84:B7C3   8  16   LDA #$2B
84:B7C5   8  16   STA $000A,X       ; Use selector $2B in the small-effect directory.
84:B7C8   8  16   LDA $11
84:B7CA   8  16   ORA #$32
84:B7CC   8  16   STA $0011,X       ; Inherit all owner flags at +$11 and set mask $32.
84:B7CF   8  16   LDA #$23
84:B7D1   8  16   STA $000B,X       ; Set child parameter $23.
```

### 84:B7D4

A single random draw couples position to the horizontal speed group

```asm
; Source    M   X   Instruction       Interpretation
84:B7D4   8  16   REP #$20
84:B7D6  16  16   LDA #$03B8
84:B7D9  16  16   STA $000C,X       ; Store $03B8 at +$0C.
84:B7DC  16  16   JSL $849086       ; First draw after successful allocation.
84:B7E0  16  16   AND #$000C        ; Mask by $000C, yielding byte offsets 0, 4, 8 or 12.
84:B7E3  16  16   TAY
84:B7E4  16  16   LDA $C537,Y       ; Read the signed X word from the selected pair.
84:B7E7  16  16   CLC
84:B7E8  16  16   ADC $05
84:B7EA  16  16   STA $0005,X       ; Add it to the owner integer X modulo 65536.
84:B7ED  16  16   LDA $C539,Y       ; Read the paired Y word.
84:B7F0  16  16   CLC
84:B7F1  16  16   ADC $08
84:B7F3  16  16   STA $0008,X       ; Apply it independently to integer Y.
84:B7F6  16  16   LDA #$0040
84:B7F9  16  16   STA $001E,X       ; Store $0040 as a word, also clearing +$1F.
84:B7FC  16  16   TYA
84:B7FD  16  16   LSR A             ; Halve the byte offset so the same group selects one velocity word.
84:B7FE  16  16   TAY
```

### 84:B7FF

The second draw adds magnitude with the sign of the table word

```asm
; Source    M   X   Instruction       Interpretation
84:B7FF  16  16   JSL $849086       ; Draw once more. The shared helper leaves the selected index in Y.
84:B803  16  16   AND #$00FF        ; Keep a value from 0 to 255.
84:B806  16  16   STA $0000         ; Reuse absolute $0000 as a signed perturbation word.
84:B809  16  16   LDA $C311,Y       ; Inspect the sign of the selected base velocity.
84:B80C  16  16   BPL $84:B818      ; Nonnegative bases leave the perturbation positive.
84:B80E  16  16   LDA $0000
84:B811  16  16   EOR #$FFFF
84:B814  16  16   INC A             ; Complete the word negation on negative bases.
84:B815  16  16   STA $0000         ; Save the adjusted signed perturbation.
```

### 84:B818

Store the final horizontal and upward components

```asm
; Source    M   X   Instruction       Interpretation
84:B818  16  16   LDA $0000
84:B81B  16  16   CLC               ; Clear carry before adding the two signed words.
84:B81C  16  16   ADC $C311,Y       ; Use the same base that supplied the sign.
84:B81F  16  16   STA $001A,X       ; Commit the sum at +$1A.
84:B822  16  16   LDA #$02F5
84:B825  16  16   STA $001C,X       ; The initial upward component is always $02F5.
```

### 84:B828

One exit resets registers to byte mode

```asm
; Source    M   X   Instruction       Interpretation
84:B828  16  16   SEP #$30          ; A successful branch reaches this with word registers. Early exits may already have A8. Both modes leave M8/X8.
84:B82A   8   8   RTS               ; No caller interprets carry as a success flag.
```

### 84:A4C6

The first branch uses the stricter low-three-bit test

```asm
; Source    M   X   Instruction       Interpretation
84:A4C6   8   8   PHP               ; Save caller flags and widths.
84:A4C7   8   8   SEP #$30
84:A4C9   8   8   LDA $0B9C
84:A4CC   8   8   AND $0008         ; The passed byte is seven, so only remainder zero modulo eight qualifies.
84:A4CF   8   8   BNE $84:A518      ; The nonzero path returns before any draw or pool search.
84:A4D1   8   8   JSL $849086       ; The first draw selects a control request ahead of both position draws.
84:A4D5   8   8   AND #$03
84:A4D7   8   8   CLC
84:A4D8   8   8   ADC #$93
84:A4DA   8   8   JSL $8088A2       ; Send the request. No allocation has been attempted yet.
```

### 84:A4DE

Two successive random words place the first effect even when the pool is full

```asm
; Source    M   X   Instruction       Interpretation
84:A4DE   8   8   REP #$20
84:A4E0  16   8   JSL $849086       ; Second draw of the scatter path.
84:A4E4  16   8   AND $0004         ; Low six bits provide an offset 0 through 63.
84:A4E7  16   8   STA $0004
84:A4EA  16   8   LDA $05
84:A4EC  16   8   CLC
84:A4ED  16   8   ADC $0000         ; Add the stored -32 to owner X.
84:A4F0  16   8   CLC
84:A4F1  16   8   ADC $0004
84:A4F4  16   8   STA $0000         ; Save the resulting integer X at absolute $0000.
84:A4F7  16   8   JSL $849086       ; Third draw provides the next step in the same generator stream.
84:A4FB  16   8   AND $0006
84:A4FE  16   8   STA $0006
84:A501  16   8   LDA $08
84:A503  16   8   CLC
84:A504  16   8   ADC $0002         ; Apply the other -32 displacement to the owner integer Y.
84:A507  16   8   CLC
84:A508  16   8   ADC $0006
84:A50B  16   8   STA $0002         ; Store the resulting Y before requesting a slot.
84:A50E  16   8   LDA #$0508
84:A511  16   8   STA $0004         ; Replace the X mask with packed parameters $0508.
84:A514  16   8   JSL $84A462       ; Attempt effect $02 first. A sole free slot is consumed here.
84:A518  16   8   PLP               ; Restore the incoming flags, including carry and widths. The early exit also arrives here.
```

### 84:A519

Return to the four-step request

```asm
; Source    M   X   Instruction       Interpretation
84:A519   8   8   RTL               ; The outer service reads the frame byte again. No success flag is returned.
```

### 84:A462

Packed scatter allocator also serves the three cleanup attempts

```asm
; Source    M   X   Instruction       Interpretation
84:A462  16   8   PHP               ; This is the long-call entry, including its own status save.
84:A463  16   8   REP #$10
84:A465  16  16   SEP #$20
84:A467   8  16   JSL $8282D3       ; Use the same first-free search as the later $2B request.
84:A46B   8  16   BNE $84:A4A9      ; On exhaustion discard the request and restore status.
84:A46D   8  16   STA $701000
84:A471   8  16   CMP $701000
84:A475   8  16   BEQ $84:A481      ; The bookkeeping comparison changes a global counter. Either path claims the slot.
84:A477   8  16   DEC $1F9D
84:A47A   8  16   BPL $84:A484      ; A nonnegative result rejoins allocation.
84:A47C   8  16   STZ $1F9D         ; Clamp a negative decrement before rejoining.
84:A47F   8  16   BRA $84:A484
```

### 84:A481

Initialize the first child without changing the caller scratch words

```asm
; Source    M   X   Instruction       Interpretation
84:A481   8  16   INC $1F9D         ; Alternate bookkeeping increment.
84:A484   8  16   INC $0000,X       ; Claim the slot by incrementing its zero status byte.
84:A487   8  16   LDA #$02
84:A489   8  16   STA $000A,X       ; The first child has pool ID two.
84:A48C   8  16   LDA $0004
84:A48F   8  16   STA $0016,X       ; The packed low byte gives family eight.
84:A492   8  16   LDA $0005
84:A495   8  16   STA $000B,X       ; The high byte gives parameter five.
84:A498   8  16   STZ $0018,X       ; Reset the local byte at +$18.
```

### 84:A49B

Copy the integer scatter origin

```asm
; Source    M   X   Instruction       Interpretation
84:A49B   8  16   REP #$20
84:A49D  16  16   LDA $0000
84:A4A0  16  16   STA $0005,X       ; Copy absolute scratch X.
84:A4A3  16  16   LDA $0002
84:A4A6  16  16   STA $0008,X       ; Copy absolute scratch Y.
84:A4A9  16  16   PLP               ; Restore the status saved by $A462. The exhaustion path can reach this with A8.
```

### 84:A4AA

Return after the first child attempt

```asm
; Source    M   X   Instruction       Interpretation
84:A4AA  16   8   RTL               ; These callers resume with a word accumulator and byte indexes.
```

### 82:82D3

Shared first-free search over 31 small-object slots

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Normalize A and both indexes to words. The caller at $84:A467 already has X16.
82:82D5  16  16   LDX #$1928        ; First candidate is $1928.
82:82D8  16  16   LDA $0000,X       ; Both status and the phase byte must be zero.
82:82DB  16  16   BEQ $82:833B      ; Success enters the short shared exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop before $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; On exhaustion return one in A8 with Z clear and X16.
82:82EC   8  16   RTL
```

### 82:833B

Return the vacant short address in X

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Select A8 and force Z set. X and Y remain wide.
82:833D   8  16   RTL
```

### 84:9086

One shared seed step for either request

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16  16   PHP               ; Preserve caller flags and widths. No instruction here modifies X or Y.
84:9087  16  16   REP #$20
84:9089  16  16   LDA $0BA6
84:908C  16  16   ASL A
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Triple the old seed modulo 65536.
84:9091  16  16   XBA               ; Save the low product byte in B.
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; Commit the upper product byte as the new seed high byte.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6         ; Add the old low byte with carry clear.
84:909B   8  16   STA $0BA6         ; The returned low byte is the new seed low byte, which supplies every mask here.
84:909E   8  16   PLP               ; Restore status without changing the low result.
```

### 84:909F

Return the current random accumulator

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16  16   RTL               ; The two additional draws at $B7DC and $B7FF resume with word registers.
```

### 80:D35B

The normal small-object pass runs occupied records in ascending order

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at the same address used by the allocator.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Ignore inactive records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the pool-specific selector.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The second child uses the $2B directory word.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; One record occupies $20 bytes.
80:D378  16   8   CMP #$1D08        ; The exclusive limit is $1D08.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F522

Small effect $2B relay

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; Enter the secondary child controller.
80:F526   8   8   RTS
```

### 83:F945

Only the first child update reads parameter $23 as a descriptor number

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5      ; An initialized record skips setup.
83:F949   8   8   INC $01           ; Set the latch immediately.
83:F94B   8   8   REP #$30
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F        ; Mask to seven bits.
83:F952  16  16   ASL A
83:F953  16  16   ASL A             ; Multiply by four. This parent selects displacement $8C.
83:F954  16  16   TAY
```

### 83:F955

Initialize controller metadata without changing either velocity

```asm
; Source    M   X   Instruction       Interpretation
83:F955  16  16   SEP #$20
83:F957   8  16   LDA #$00
83:F959   8  16   XBA               ; Clear the hidden high byte before transferring a byte selector to wide X.
83:F95A   8  16   LDA $E025,Y       ; Read the first byte of the four-byte record.
83:F95D   8  16   TAX
83:F95E   8  16   LDA $7F8200,X
83:F962   8  16   STA $18
83:F964   8  16   LDA $11
83:F966   8  16   AND #$70          ; Only inherited bits four through six remain after this mask.
83:F968   8  16   STA $11
83:F96A   8  16   LDA $7F8300,X
83:F96E   8  16   AND #$0F
83:F970   8  16   TSB $11
83:F972   8  16   LDA $E028,Y
83:F975   8  16   STA $12           ; Install the queue choice.
83:F977   8  16   LDA $E026,Y
83:F97A   8  16   STA $16
83:F97C   8  16   STZ $10           ; Clear the per-child update counter.
```

### 83:F97E

The special high-parameter motion override is skipped here

```asm
; Source    M   X   Instruction       Interpretation
83:F97E   8  16   REP #$20
83:F980  16  16   BIT $0A           ; A word BIT at +$0A tests bit seven of +$0B through N.
83:F982  16  16   BPL $83:F9A3      ; Parameter $23 has a clear sign. Preserve the velocities supplied by $B791.
```

### 83:F984

Other producers can opt into replacement velocities

```asm
; Source    M   X   Instruction       Interpretation
83:F984  16  16   LDA #$0030
83:F987  16  16   STA $1E           ; High-bit parameters instead set acceleration $30.
83:F989  16  16   JSL $849086       ; First alternate draw selects horizontal speed.
83:F98D  16  16   AND #$000E
83:F990  16  16   TAX
83:F991  16  16   LDA $E1D5,X
83:F994  16  16   STA $1A
83:F996  16  16   JSL $849086       ; Second alternate draw selects vertical speed.
83:F99A  16  16   AND #$000E
83:F99D  16  16   TAX
83:F99E  16  16   LDA $E1E5,X
83:F9A1  16  16   STA $1C
```

### 83:F9A3

The allocation index determines alternating submission

```asm
; Source    M   X   Instruction       Interpretation
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928        ; Subtract the pool origin from the direct page.
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20          ; Bit five distinguishes adjacent 32-byte slots.
83:F9AC   8  16   STA $0B           ; Overwrite the original parameter with zero or $20.
83:F9AE   8  16   LDA $E027,Y
83:F9B1   8  16   JML $848F07       ; Tail-start the sequence. No movement occurs on this initialization update.
```

### 83:F9B5

A strict crossing is tested before culling and integration

```asm
; Source    M   X   Instruction       Interpretation
83:F9B5   8   8   REP #$20
83:F9B7  16   8   LDA $0C
83:F9B9  16   8   BEQ $83:F9CC      ; A cleared threshold prevents repeat bounces.
83:F9BB  16   8   CMP $08
83:F9BD  16   8   BCS $83:F9CC      ; When Y is at or above the threshold in screen space, do nothing. Equality does not bounce.
83:F9BF  16   8   STA $08           ; When unsigned Y exceeds $03B8, reset the integer word to that line.
83:F9C1  16   8   STZ $0C           ; Consume the one-time threshold.
83:F9C3  16   8   LDA $1C
83:F9C5  16   8   EOR #$FFFF
83:F9C8  16   8   INC A
83:F9C9  16   8   LSR A             ; Logically shift the modular negation of the old upward speed right by one.
83:F9CA  16   8   STA $1C
83:F9CC  16   8   SEP #$20
83:F9CE   8   8   INC $10           ; Increment the local counter before testing bounds.
83:F9D0   8   8   JSL $82806E
83:F9D4   8   8   BCC $83:F9DA      ; Carry clear keeps the child.
83:F9D6   8   8   JML $828398       ; Out-of-range children leave before integration.
```

### 83:F9DA

Move before choosing the submission parity

```asm
; Source    M   X   Instruction       Interpretation
83:F9DA   8   8   JSL $828174       ; Subtract both acceleration bytes and integrate.
83:F9DE   8   8   JSL $848EEA       ; Advance the child sequence.
83:F9E2   8   8   LDA $10
83:F9E4   8   8   LSR A             ; Carry becomes local frame parity.
83:F9E5   8   8   LDX $0B
83:F9E7   8   8   BEQ $83:F9ED      ; Even slot numbers use the opposite carry test.
83:F9E9   8   8   BCS $83:F9F3      ; Odd slots skip odd updates.
83:F9EB   8   8   BRA $83:F9EF
```

### 83:F9ED

An even slot submits on odd updates

```asm
; Source    M   X   Instruction       Interpretation
83:F9ED   8   8   BCC $83:F9F3      ; Even updates skip submission for an even slot.
83:F9EF   8   8   JML $8280B4       ; Submit only on the selected parity.
```

### 83:F9F3

Unselected parity

```asm
; Source    M   X   Instruction       Interpretation
83:F9F3   8   8   RTL               ; Return after motion without a visibility request.
```

### 82:806E

Secondary child camera check returns carry set outside

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Use integer X relative to camera X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Unsigned X distance plus 64 must be below 384.
82:807D  16   8   BCS $82:808C      ; Failing X returns carry immediately.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Unsigned Y distance plus 64 must be below 352.
82:808C  16   8   SEP #$20          ; Return A8 without disturbing carry.
82:808E   8   8   RTL
```

### 82:8174

Apply both unsigned acceleration bytes before movement

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Isolate vertical acceleration $40.
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Subtract 64 from the upward word before the first integration.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Use the horizontal acceleration at +$1F, zero here.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; The original signed horizontal speed therefore remains constant.
82:8193  16   8   BRA $82:820B      ; Continue through the shared 16.8 position adder.
```

### 82:820B

Horizontal speed adds to X and upward speed subtracts from Y

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04           ; Read X fraction and integer low byte.
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Save the updated low pair.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate carry with sign extension to the remaining X byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the updated vertical speed from the low Y pair.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; A negative speed supplies a high extension of $FF.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow to the high Y byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore status saved by the movement entry.
```

### 82:823D

Return from integration

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The child continues to its sequence and parity test.
```

### 82:8398

Common slot release clears three words

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear both status and first-update latch.
82:839C  16   8   STZ $02           ; Clear local action bytes.
82:839E  16   8   STZ $0E           ; Clear the visibility pair. Fractional positions and velocities survive.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

## Sources

- `docs/bosses/encounters/X1-ThunderSlimer.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Tests/ThunderSlimerTests.cs`

## Open questions

- The timing comparison starts at the first defeat update and assumes one clock increment per admitted update. X1LogicCounter includes a phase offset. Active slot occupancy, held clocks, the exact engine-to-ROM phase and actual visible results remain unmeasured.
- The two direct request paths use 238, 240 or 243 generator calls over a full uninterrupted defeat if every secondary request succeeds. The reviewed managed call site explicitly consumes 18 or 20 draws. These counts exclude unrelated callers, child updates and any downstream engine work.
- A reproducible arithmetic case starts with seed $0D37, clock remainder zero and at least two free slots. The next low bytes are 94, 212, 56, 100, 233. The native scatter offset is (-12, +24), followed by a child at (-29, -23) with horizontal speed -489. The two managed coordinate draws alone yield (-2, -12). A static enumeration over 65536 seeds for each admitting residue found all 1024 combinations of group and speed perturbation, with 64 seeds per combination. This is a property of the arithmetic, not observed gameplay frequency.
- Child $2B initializes without movement. Before subsequent integrations it bounces only when integer Y exceeds 952, clears the threshold and halves the modular velocity negation. Out-of-bounds culling precedes gravity and movement. Residual fractions and the number of successful allocations are unknown. The ordinary $86 data bank follows the supplied X1 mapping.
