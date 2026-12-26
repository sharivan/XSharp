# X3 — Byte magnet and player carriers in the X3 projectile pool

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The eight type 3 placements of Byte ($47) span stages 01 through 08. His runtime-only projectile $1F uses a separate eight-slot pool. The magnet, lift and slam share one controller. All three consume their parent marker on allocation failure. The magnet sees mirrored parent states, while each carrier checks player admission once. Counts refer to calls entering the relevant phase.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Byte in D | +$3D | 1 | One-attempt latch. Magnet increments before the allocator. Both carriers increment after it. | `3C:C6F1`, `3C:C704`, `3C:C7F6`, `3C:C831`, `3C:C856` |
| Byte in D | +$38 | 1 | OR mask for the child flags. It is absent from the initial X offset test. | `3C:C9EA`, `3C:CA02` |
| Byte in D | +$0F | 1 | Sequence markers. Bit six triggers attempts, bit seven permits completion. | `3C:C6FE`, `3C:C709`, `3C:C7ED`, `3C:C849` |
| $F8D8 projectile in D | +$00 | 1 | Active value. The constructor increments zero. Both admitted carriers set bit six. The restricted pass calls only records with bit seven. | `3C:C9DB`, `05:B396`, `05:B3CD`, `80:DC87`, `02:D935` |
| $F8D8 projectile in D | +$01 | 1 | Even main-state displacement. The vacancy test also requires this byte to be zero. | `02:D8E3`, `05:B333`, `05:B36A`, `05:B46F`, `02:D935` |
| $F8D8 projectile in D | +$02 | 1 | Magnet travel 00 or hold 02. The lift treats any nonzero byte as hold. | `05:B352`, `05:B414`, `05:B42D`, `05:B475`, `05:B48D` |
| $F8D8 projectile in D | +$04 | 3 | Fraction then little-endian X integer. Parent and player copies update only the integer. | `3C:CA12`, `05:B3B3`, `02:D795`, `02:D7FA`, `05:B4CF` |
| $F8D8 projectile in D | +$07 | 3 | Fraction then Y integer. The lift subtracts its speed after adjusting it. | `3C:CA1B`, `05:B3B8`, `02:D7AB`, `05:B497`, `05:B4D4` |
| $F8D8 projectile in D | +$0A | 1 | Local ID $1F in the table at $80:F8D8. | `3C:C9E0`, `80:DCB9` |
| $F8D8 projectile in D | +$0B | 1 | Unscaled variant 00 magnet, 02 lift or 04 slam. Both tables have two-byte entries. | `3C:C9D3`, `3C:C9B1`, `3C:C9C3`, `05:B35D`, `05:B3FF` |
| $F8D8 projectile in D | +$11 | 1 | Merged flags. Set bit six selects positive horizontal travel. | `3C:C9EC`, `05:B36C`, `05:B3D9` |
| $F8D8 projectile in D | +$1A | 2 | Signed horizontal speed in 1/256 pixel units per motion call. | `05:B378`, `05:B37A`, `05:B3A9`, `05:B3E5`, `02:D7F8` |
| $F8D8 projectile in D | +$1C | 2 | Signed upward speed, initially $0800 on the lift. | `05:B3A7`, `05:B3EB`, `02:D707`, `02:D7A9` |
| $F8D8 projectile in D | +$1E | 2 | Unsigned adjustments in order Y then X. The lift sets the first to sixteen. | `05:B3BE`, `02:D6FC`, `02:D70A` |
| $F8D8 projectile in D | +$20 | 2 | Collision reference $EE4B for the magnet or $EE41 for a carrier. $04:C1F2 loads Y from it for data-bank reads. | `05:B37E`, `05:B382`, `05:B3AE`, `05:B3F0`, `04:C0FB`, `04:C1F2` |
| $F8D8 projectile in D | +$22 | 4 | Saved X and Y integers at +$22 and +$24 in normal traversal. The lift decrements both low bytes. The slam decrements only the first. | `80:DCAD`, `80:DCB1`, `05:B479`, `05:B47B`, `05:B4B5` |
| $F8D8 projectile in D | +$26 | 2 | Paired values set to two on both carriers. | `05:B39E`, `05:B3A0`, `05:B3D5`, `05:B3D7` |
| $F8D8 projectile in D | +$28 | 1 | Allocator default three is replaced with $1B by the common constructor. | `02:D8FC`, `3C:C9F1` |
| $F8D8 projectile in D | +$2B | 1 | Post-query flags. Mask $03 for the magnet and slam, $0B for the lift. | `05:B425`, `05:B485`, `05:B4BF` |
| $F8D8 projectile in D | +$38 | 2 | Parent direct-page base copied by TDC. The reviewed local child code never dereferences this saved word. | `3C:CA1E`, `3C:CA1F` |
| $F8D8 projectile in D | +$3A | 2 | Variant-specific timer storage. Magnet decrements a word from $01E0. Lift uses the low byte from $14. | `05:B431`, `05:B435`, `05:B447`, `05:B491`, `05:B4AC` |
| Low WRAM | $09DD | 2 | Player X integer. The magnet displaces only the low byte. The slam can replace the word. | `05:B3B0`, `05:B4D1`, `05:B4EC`, `05:B50F` |
| Low WRAM | $09E0 | 2 | Player Y integer, also copied on the last lift hold call. | `05:B3B5`, `05:B499`, `05:B4A4`, `05:B4D6` |
| Low WRAM | $09FF | 1 | Player admission byte, tested once by each carrier. | `05:B38A`, `05:B3C1` |
| Low WRAM | $09CC | 1 | Low bits gate distance bands two and three. | `05:B513`, `05:B51B` |
| Low WRAM | $0A03 | 1 | Either low bit suppresses the magnet step. | `05:B45B` |
| Low WRAM | $1F54 | 3 | Mirrors of Byte +$01/02/03. Main four bypasses both magnet phases. Action and substate both four end the countdown with an extra effect. | `05:B40A`, `05:B44D`, `05:B454`, `3C:C692`, `3C:C697`, `3C:C69C` |
| Low WRAM | $1F26 | 1 | Projectile pass selector resampled while traversing the pool. | `80:DC68`, `80:DC96` |
| Projectile record via X with D zero | +$29 | 2 | Signed probe offsets X and Y. The collision reference supplies base offsets, extents and inset. | `04:C139`, `04:C145`, `04:C19D`, `04:C1A9`, `04:C20C`, `04:C225`, `04:C239` |
| Projectile record via X with D zero | +$2F | 1 | Nonzero overrides the initial lower-edge probe mode before its midpoint flag is applied. | `04:C188` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F916` | `D4 F9` | `80` | `80:F9D4` | `80:DCBD` | The word for local ID $1F occupies $F8D8 + $3E in bank $80. |
| `80:F9D5` | `33 B3 05` | encoded | `05:B333` | `80:F9D4` | Long call from the bridge to the outer selector. |
| `05:B338` | `5D B3` | `05` | `05:B35D` | `05:B335` | 00 selects initialization. |
| `05:B33A` | `FF B3` | `05` | `05:B3FF` | `05:B335` | 02 selects active work. |
| `05:B33C` | `DC B4` | `05` | `05:B4DC` | `05:B335` | 04 enters the release service. |
| `05:B33E` | `44 B3` | `05` | `05:B344` | `05:B335` | 06 checks two control bytes. |
| `05:B340` | `50 B3` | `05` | `05:B350` | `05:B335` | 08 forces substate two. |
| `05:B342` | `56 B3` | `05` | `05:B356` | `05:B335` | 0A delegates to a separate service. |
| `05:B34D` | `3F DB 02` | encoded | `02:DB3F` | `05:B34C` | Negative +$33 or an expiring +$30 takes this common tail. |
| `05:B357` | `F6 DD 02` | encoded | `02:DDF6` | `05:B356` | Separate outer-state service. |
| `05:B35B` | `FF B3` | `05` | `05:B3FF` | `05:B35A` | Rejoin active dispatch without reinitializing. |
| `05:B362` | `68 B3` | `05` | `05:B368` | `05:B35F` | 00 initializes horizontal travel. |
| `05:B364` | `8A B3` | `05` | `05:B38A` | `05:B35F` | 02 initializes vertical travel. |
| `05:B366` | `C1 B3` | `05` | `05:B3C1` | `05:B35F` | 04 initializes faster horizontal travel. |
| `05:B387` | `67 B9 04` | encoded | `04:B967` | `05:B386` | Start sequence $0B and return through the long bridge. |
| `05:B404` | `0A B4` | `05` | `05:B40A` | `05:B401` | 00 checks a global condition then the inner phase. |
| `05:B406` | `75 B4` | `05` | `05:B475` | `05:B401` | 02 copies Y or counts down. |
| `05:B408` | `B5 B4` | `05` | `05:B4B5` | `05:B401` | 04 copies both coordinates until contact. |
| `05:B419` | `1D B4` | `05` | `05:B41D` | `05:B416` | 00 moves until masked contact. |
| `05:B41B` | `45 B4` | `05` | `05:B445` | `05:B416` | 02 runs the expiration and displacement tests. |
| `05:B41E` | `F3 D7 02` | encoded | `02:D7F3` | `05:B41D` | Horizontal motion used in variant zero. |
| `05:B422` | `F7 C0 04` | encoded | `04:C0F7` | `05:B421` | Prepare contact flags before testing +$2B. |
| `05:B43A` | `67 B9 04` | encoded | `04:B967` | `05:B439` | Select sequence $0C for the new phase. |
| `05:B43E` | `36 D6 02` | encoded | `02:D636` | `05:B43D` | Perform the shared position-dependent update. |
| `05:B442` | `4A B9 04` | encoded | `04:B94A` | `05:B441` | Finish via the common sequence service. |
| `05:B463` | `E0 B4` | `05` | `05:B4E0` | `05:B462` | Conditionally modify only the low player X byte. |
| `05:B466` | `36 D6 02` | encoded | `02:D636` | `05:B465` | Shared position-dependent update during countdown. |
| `05:B46A` | `4A B9 04` | encoded | `04:B94A` | `05:B469` | Common sequence tail while the countdown survives. |
| `05:B472` | `E0 D6 04` | encoded | `04:D6E0` | `05:B471` | Used on timer expiration or the paired global test. |
| `05:B47E` | `F8 D6 02` | encoded | `02:D6F8` | `05:B47D` | Run the vertical update before the contact test. |
| `05:B482` | `F7 C0 04` | encoded | `04:C0F7` | `05:B481` | Refresh contact for variant two. |
| `05:B494` | `6A CD 04` | encoded | `04:CD6A` | `05:B493` | Tail taken with the newly installed $14 hold count. |
| `05:B4B8` | `F3 D7 02` | encoded | `02:D7F3` | `05:B4B7` | Horizontal movement of variant four. |
| `05:B4BC` | `F7 C0 04` | encoded | `04:C0F7` | `05:B4BB` | Refresh contact for variant four. |
| `05:B4CA` | `6A CD 04` | encoded | `04:CD6A` | `05:B4C9` | Same helper as variant two, entered with a different state. |
| `05:B4DD` | `33 D9 02` | encoded | `02:D933` | `05:B4DC` | Common release path for all three variants. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal pass with saved coordinates. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Restricted pass without new snapshots. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Shared visibility handling for an otherwise skipped record. |
| `80:FABD` | `6A FC` | `80` | `80:FC6A` | `80:DD24` | Regular actor $47 word in bank $80. |
| `80:FC6B` | `44 C4 3C` | encoded | `3C:C444` | `80:FC6A` | Byte actor entry. |
| `3C:C44D` | `36 C6` | `3C` | `3C:C636` | `3C:C448` | Active Byte state $02. |
| `3C:C6CB` | `D3 C6` | `3C` | `3C:C6D3` | `3C:C640` | 00 waits for the countdown. |
| `3C:C6CD` | `E2 C6` | `3C` | `3C:C6E2` | `3C:C640` | 02 throws a magnet. |
| `3C:C6CF` | `2D C7` | `3C` | `3C:C72D` | `3C:C640` | 04 is outside this child review. |
| `3C:C6D1` | `DC C7` | `3C` | `3C:C7DC` | `3C:C640` | 06 can request both carriers. |
| `3C:C6E7` | `ED C6` | `3C` | `3C:C6ED` | `3C:C6E4` | 00 clears the latch. |
| `3C:C6E9` | `FA C6` | `3C` | `3C:C6FA` | `3C:C6E4` | 02 tests the throw marker. |
| `3C:C6EB` | `18 C7` | `3C` | `3C:C718` | `3C:C6E4` | 04 waits for the follow-up sequence. |
| `3C:C707` | `C8 C9` | `3C` | `3C:C9C8` | `3C:C706` | Request variant zero. |
| `3C:C7E1` | `E9 C7` | `3C` | `3C:C7E9` | `3C:C7DE` | 00 requests the vertical carrier. |
| `3C:C7E3` | `0C C8` | `3C` | `3C:C80C` | `3C:C7DE` | 02 consumes the delay. |
| `3C:C7E5` | `19 C8` | `3C` | `3C:C819` | `3C:C7DE` | 04 checks the range. |
| `3C:C7E7` | `45 C8` | `3C` | `3C:C845` | `3C:C7DE` | 06 requests the horizontal carrier. |
| `3C:C7F4` | `A4 C9` | `3C` | `3C:C9A4` | `3C:C7F3` | Request variant two. |
| `3C:C854` | `B6 C9` | `3C` | `3C:C9B6` | `3C:C853` | Request variant four. |
| `3C:C850` | `6A CD 04` | encoded | `04:CD6A` | `3C:C84F` | Parent invokes the same service as both child contact exits. |
| `3C:C9A7` | `DE D8 02` | encoded | `02:D8DE` | `3C:C9A6` | Try the eight-slot pool for variant $02. |
| `3C:C9AD` | `D9 C9` | `3C` | `3C:C9D9` | `3C:C9AC` | Common child constructor. |
| `3C:C9B9` | `DE D8 02` | encoded | `02:D8DE` | `3C:C9B8` | Try the eight-slot pool for variant $04. |
| `3C:C9BF` | `D9 C9` | `3C` | `3C:C9D9` | `3C:C9BE` | Common child constructor. |
| `3C:C9CB` | `DE D8 02` | encoded | `02:D8DE` | `3C:C9CA` | Try the eight-slot pool for variant $00. |
| `3C:C9D1` | `D9 C9` | `3C` | `3C:C9D9` | `3C:C9D0` | Common child constructor. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Request a small record, distinct from the $1318 allocator. |
| `3C:C732` | `38 C7` | `3C` | `3C:C738` | `3C:C72F` | Prepare. |
| `3C:C734` | `55 C7` | `3C` | `3C:C755` | `3C:C72F` | Travel. |
| `3C:C736` | `A0 C7` | `3C` | `3C:C7A0` | `3C:C72F` | Impact. |
| `3C:C784` | `F7 C0 04` | encoded | `04:C0F7` | `3C:C783` | Same contact entry used by the children. |
| `3C:C637` | `D5 D8 04` | encoded | `04:D8D5` | `3C:C636` | Parent precheck. |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | Begin horizontal checks. |
| `3C:C820` | `99 DA 02` | encoded | `02:DA99` | `3C:C81F` | X bounds. |
| `3C:C828` | `B8 DA 02` | encoded | `02:DAB8` | `3C:C827` | Y bounds. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Classify vertical motion after horizontal processing. |
| `04:C148` | `B3 C3` | `04` | `04:C3B3` | `04:C147` | Upper edge trial 1. |
| `04:C15F` | `B3 C3` | `04` | `04:C3B3` | `04:C15E` | Upper edge trial 2. |
| `04:C176` | `B3 C3` | `04` | `04:C3B3` | `04:C175` | Upper edge trial 3. |
| `04:C1AC` | `F7 C4` | `04` | `04:C4F7` | `04:C1AB` | Lower edge trial 1. |
| `04:C1C9` | `F7 C4` | `04` | `04:C4F7` | `04:C1C8` | Lower edge trial 2. |
| `04:C1E0` | `F7 C4` | `04` | `04:C4F7` | `04:C1DF` | Lower edge trial 3. |
| `04:C214` | `4E C2` | `04` | `04:C24E` | `04:C213` | Side edge trial 1. |
| `04:C228` | `4E C2` | `04` | `04:C24E` | `04:C227` | Side edge trial 2. |
| `04:C23C` | `4E C2` | `04` | `04:C24E` | `04:C23B` | Side edge trial 3. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D6F8

Update both velocity words before moving the lift.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Mask to one unsigned byte. Negating A minus V computes V minus A modulo 65536.
02:D701  16   8   SBC $1C
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; With +$1E equal to $10 the first vertical speed is $07F0.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; The same calculation consumes +$1F for X. No zero store to that byte occurs in the constructor or variant initializer.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A
02:D717  16   8   BRA $02:D78F      ; Rejoin the signed, fractional position step.
```

### 02:D78F

Add X velocity and subtract Y velocity across three-byte positions.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; The low word combines a fractional byte and the integer low byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A             ; Extend a negative speed with $FF into the top coordinate byte.
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Positive speed moves upward.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract the sign extension with the low-word borrow.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP
```

### 02:D7C1

Return to the lift contact call.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The path from $B47D restores narrow widths.
```

### 02:D7F3

Add signed horizontal velocity to the fractional position.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add the speed and retain carry for the top byte.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; Negative velocities require a $FF extension.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Nonnegative velocities add only the carry.
02:D806   8   8   STA $06
02:D808   8   8   PLP
```

### 02:D809

Return after nonnegative movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; The two projectile callers both entered with narrow widths.
```

### 02:D80A

Propagate the negative extension.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Carry is still the low-word carry.
02:D80E   8   8   STA $06
02:D810   8   8   PLP
```

### 02:D811

Return after negative movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; The caller next queries contact.
```

### 02:D859

Scan forty small records for the optional effect.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; This first slot is outside the $1318 projectile pool.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; The success tail forces the zero flag.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; The stride here is only $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Failure returns one.
02:D872   8  16   RTL
```

### 02:D8C1

Report a free small slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Keep X wide, return with byte A and Z set.
02:D8C3   8  16   RTL
```

### 02:D8DE

Reserve from the same eight-slot range.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Read a full word. Status zero with nonzero main state still fails.
02:D8E6  16  16   BEQ $02:D8F8
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; The stride is $40, not the small effect stride.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; The final candidate is $14D8.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
```

### 02:D8F5

Report exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F5   8  16   LDA #$01          ; A equals one and Z is clear. No slot was claimed.
02:D8F7   8  16   RTL
```

### 02:D8F8

Provide a default byte on a vacant word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Byte later replaces this value of three with $1B.
02:D8FF   8  16   SEP #$22          ; Explicitly set Z while retaining the word index.
02:D901   8  16   RTL
```

### 02:D933

Clear four pairs of bytes on release.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Reset status and main state together.
02:D937  16   8   STZ $02           ; Reset both inner selectors.
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C           ; This final clear leaves fractions, accelerations, owner and timers alone.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:DA99

Check X against a half-open interval.

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP
02:DA9A   8   8   REP #$20
02:DA9C  16   8   TYA
02:DA9D  16   8   AND #$00FF
02:DAA0  16   8   STA $0000
02:DAA3  16   8   ASL A
02:DAA4  16   8   STA $0002
02:DAA7  16   8   LDA $09DD
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Player minus parent.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000
02:DAB1  16   8   CMP $0002
02:DAB4  16   8   BCS $02:DAD8      ; With Y = $38 accept signed deltas from -56 through +55.
02:DAB6  16   8   BRA $02:DAD5
```

### 02:DAB8

Apply the same rule to Y.

```asm
; Source    M   X   Instruction       Interpretation
02:DAB8   8   8   PHP
02:DAB9   8   8   REP #$20
02:DABB  16   8   TYA
02:DABC  16   8   AND #$00FF
02:DABF  16   8   STA $0000
02:DAC2  16   8   ASL A
02:DAC3  16   8   STA $0002
02:DAC6  16   8   LDA $09E0
02:DAC9  16   8   SEC
02:DACA  16   8   SBC $08
02:DACC  16   8   CLC
02:DACD  16   8   ADC $0000
02:DAD0  16   8   CMP $0002
02:DAD3  16   8   BCS $02:DAD8      ; Y = $40 accepts -64 through +63.
02:DAD5  16   8   PLP
```

### 02:DAD6

Report inside.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Clear carry after restoring status.
02:DAD7   8   8   RTL
```

### 02:DAD8

Restore status outside.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Both tests converge here.
```

### 02:DAD9

Report outside.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Carry set.
02:DADA   8   8   RTL
```

### 04:C0F7

Rebuild contact from the record and saved position.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20
04:C0FD  16  16   BEQ $04:C114      ; Skip if collision reference is zero.
04:C0FF  16  16   TDC
04:C100  16  16   TAX
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; D is now zero and X points at the record.
04:C105  16  16   STZ $14
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00
04:C10C  16  16   STA $2B,X         ; Clear the low contact byte while keeping its neighbor.
04:C10E  16  16   JSR $C1E5
04:C111  16  16   JSR $C126         ; The second axis follows the horizontal test.
04:C114  16  16   PLD
04:C115  16  16   PLP
```

### 04:C116

Resume variant logic.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; Status has been restored.
```

### 04:C117

Handle stationary Y and zero vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:C117  16  16   LDA $14
04:C119  16  16   BEQ $04:C17B      ; Zero scratch word still allows lower probes.
04:C11B  16  16   SEP #$30          ; Otherwise return with both widths narrow.
04:C11D   8   8   RTS
```

### 04:C11E

Break a Y coordinate tie using vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:C11E  16  16   LDA $1C,X
04:C120  16  16   BEQ $04:C117
04:C122  16  16   BPL $04:C12E      ; A positive velocity selects the upper edge.
04:C124  16  16   BRA $04:C17B      ; Negative selects the lower edge.
```

### 04:C126

Select the second axis by signed coordinate change.

```asm
; Source    M   X   Instruction       Interpretation
04:C126  16  16   LDA $08,X
04:C128  16  16   CMP $24,X         ; Compare current and saved integer Y.
04:C12A  16  16   BEQ $04:C11E      ; Only a tie consults speed.
04:C12C  16  16   BPL $04:C17B      ; An increase chooses the lower edge.
04:C12E  16  16   SEP #$20
```

### 04:C130

Compute the upper midpoint probe.

```asm
; Source    M   X   Instruction       Interpretation
04:C130   8  16   LDY $20,X
04:C132   8  16   LDA $0006,Y
04:C135   8  16   SEC
04:C136   8  16   SBC $0008,Y       ; Subtract the vertical extent at offset eight from the base offset six.
04:C139   8  16   STA $2A,X
04:C13B   8  16   LDA $0005,Y
04:C13E   8  16   BIT $11,X
04:C140   8  16   BVC $04:C145      ; Direction bit six can negate the horizontal reference.
04:C142   8  16   EOR #$FF
04:C144   8  16   INC A
04:C145   8  16   STA $29,X
04:C147   8  16   JSR $C3B3
04:C14A   8  16   BNE $04:C178      ; An accepted probe skips the two corners.
```

### 04:C14C

Try upper corners in order.

```asm
; Source    M   X   Instruction       Interpretation
04:C14C   8  16   LDY $20,X
04:C14E   8  16   LDA $0005,Y
04:C151   8  16   BIT $11,X
04:C153   8  16   BVC $04:C158
04:C155   8  16   EOR #$FF
04:C157   8  16   INC A
04:C158   8  16   SEC
04:C159   8  16   SBC $0007,Y       ; Subtract the horizontal extent.
04:C15C   8  16   STA $29,X
04:C15E   8  16   JSR $C3B3
04:C161   8  16   BNE $04:C178      ; Skip the final corner on a nonzero return.
04:C163   8  16   LDY $20,X
04:C165   8  16   LDA $0005,Y
04:C168   8  16   BIT $11,X
04:C16A   8  16   BVC $04:C16F
04:C16C   8  16   EOR #$FF
04:C16E   8  16   INC A
04:C16F   8  16   CLC
04:C170   8  16   ADC $0007,Y       ; Add the same extent for the opposite corner.
04:C173   8  16   STA $29,X
04:C175   8  16   JSR $C3B3
04:C178   8  16   REP #$30
04:C17A  16  16   RTS
```

### 04:C17B

Stage the lower probe mode.

```asm
; Source    M   X   Instruction       Interpretation
04:C17B  16  16   SEP #$20
04:C17D   8  16   LDY #$0004
04:C180   8  16   LDA $1F2E
04:C183   8  16   BEQ $04:C188
04:C185   8  16   LDY #$0006        ; A nonzero global changes four to six.
04:C188   8  16   LDA $2F,X
04:C18A   8  16   BEQ $04:C18F
04:C18C   8  16   LDY #$0000        ; A nonzero local byte overrides both with zero.
04:C18F   8  16   TYA
04:C190   8  16   ORA #$80          ; Set the high bit for the first probe.
04:C192   8  16   STA $08
04:C194   8  16   LDY $20,X
```

### 04:C196

Try the lower midpoint.

```asm
; Source    M   X   Instruction       Interpretation
04:C196   8  16   LDA $0006,Y
04:C199   8  16   CLC
04:C19A   8  16   ADC $0008,Y       ; Add the vertical extent in place of subtraction.
04:C19D   8  16   STA $2A,X
04:C19F   8  16   LDA $0005,Y
04:C1A2   8  16   BIT $11,X
04:C1A4   8  16   BVC $04:C1A9
04:C1A6   8  16   EOR #$FF
04:C1A8   8  16   INC A
04:C1A9   8  16   STA $29,X
04:C1AB   8  16   JSR $C4F7
04:C1AE   8  16   BNE $04:C1E2      ; Stop on the first nonzero return.
```

### 04:C1B0

Try lower corners.

```asm
; Source    M   X   Instruction       Interpretation
04:C1B0   8  16   LDA $08
04:C1B2   8  16   AND #$7F          ; Clear the midpoint flag.
04:C1B4   8  16   STA $08
04:C1B6   8  16   LDY $20,X
04:C1B8   8  16   LDA $0005,Y
04:C1BB   8  16   BIT $11,X
04:C1BD   8  16   BVC $04:C1C2
04:C1BF   8  16   EOR #$FF
04:C1C1   8  16   INC A
04:C1C2   8  16   SEC
04:C1C3   8  16   SBC $0007,Y
04:C1C6   8  16   STA $29,X
04:C1C8   8  16   JSR $C4F7
04:C1CB   8  16   BNE $04:C1E2      ; A nonzero first corner skips the second.
04:C1CD   8  16   LDY $20,X
04:C1CF   8  16   LDA $0005,Y
04:C1D2   8  16   BIT $11,X
04:C1D4   8  16   BVC $04:C1D9
04:C1D6   8  16   EOR #$FF
04:C1D8   8  16   INC A
04:C1D9   8  16   CLC
04:C1DA   8  16   ADC $0007,Y       ; Use the positive horizontal extent last.
04:C1DD   8  16   STA $29,X
04:C1DF   8  16   JSR $C4F7
04:C1E2   8  16   REP #$30
04:C1E4  16  16   RTS
```

### 04:C1E5

Read displacement and collision parameters.

```asm
; Source    M   X   Instruction       Interpretation
04:C1E5  16  16   REP #$30
04:C1E7  16  16   LDA $05,X
04:C1E9  16  16   SEC
04:C1EA  16  16   SBC $22,X         ; Subtract saved X before applying offsets.
04:C1EC  16  16   STA $00
04:C1EE  16  16   SEP #$20
04:C1F0   8  16   BEQ $04:C23E      ; No horizontal change takes the alternate path.
04:C1F2   8  16   LDY $20,X
04:C1F4   8  16   LDA $0005,Y       ; Indexed data uses the current data bank.
04:C1F7   8  16   BIT $11,X
```

### 04:C1F9

Apply facing and displacement to the horizontal probe.

```asm
; Source    M   X   Instruction       Interpretation
04:C1F9   8  16   BVC $04:C1FE      ; BIT copied child flag six into V.
04:C1FB   8  16   EOR #$FF
04:C1FD   8  16   INC A
04:C1FE   8  16   BIT $00
04:C200   8  16   BPL $04:C208      ; Test the low displacement byte for its sign.
04:C202   8  16   SEC
04:C203   8  16   SBC $0007,Y       ; Negative movement subtracts the horizontal extent.
04:C206   8  16   BRA $04:C20C
```

### 04:C208

Probe the side midpoint, then the other two heights if needed.

```asm
; Source    M   X   Instruction       Interpretation
04:C208   8  16   CLC
04:C209   8  16   ADC $0007,Y       ; Positive movement adds the horizontal extent.
04:C20C   8  16   STA $29,X
04:C20E   8  16   LDA $0006,Y
04:C211   8  16   STA $2A,X
04:C213   8  16   JSR $C24E
04:C216   8  16   BNE $04:C23E      ; Stop after a nonzero midpoint return.
04:C218   8  16   LDY $20,X
04:C21A   8  16   LDA $0006,Y
04:C21D   8  16   SEC
04:C21E   8  16   SBC $0008,Y
04:C221   8  16   CLC
04:C222   8  16   ADC $0009,Y       ; The upper trial adds the inset after subtracting the extent.
04:C225   8  16   STA $2A,X
04:C227   8  16   JSR $C24E
04:C22A   8  16   BNE $04:C23E
04:C22C   8  16   LDY $20,X
04:C22E   8  16   LDA $0006,Y
04:C231   8  16   CLC
04:C232   8  16   ADC $0008,Y
04:C235   8  16   SEC
04:C236   8  16   SBC $0009,Y       ; The lower trial subtracts the inset after adding the extent.
04:C239   8  16   STA $2A,X
04:C23B   8  16   JSR $C24E
04:C23E   8  16   REP #$30
```

### 04:C240

Return from the first axis with words enabled.

```asm
; Source    M   X   Instruction       Interpretation
04:C240  16  16   RTS               ; The vertical classifier follows.
```

### 04:D6AF

Allocate an independent small effect.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859
04:D6B7   8  16   BNE $04:D6DE      ; Exhaustion skips every child write.
04:D6B9   8  16   INC $0000,X
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; This separate pool receives ID $02.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; The high staged byte becomes variant five.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X
04:D6DE  16  16   PLP               ; Both outcomes restore the saved status.
```

### 04:D6DF

Exit to the projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; The magnet had already selected state four.
```

### 04:D6E0

Magnet expiration requests an auxiliary record.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Forward control value $23. No driver data is needed.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Stage integer coordinates in absolute scratch.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Provide two bytes $08 and $05 for the auxiliary constructor.
04:D6F9  16   8   BRA $04:D6AF
```

### 04:D8D5

Parent precheck masks the high bit.

```asm
; Source    M   X   Instruction       Interpretation
04:D8D5   8   8   LDA $09FF
04:D8D8   8   8   AND #$7F          ; Unlike the carrier initializer, only the low seven bits count here.
04:D8DA   8   8   BNE $04:D8E0
04:D8DC   8   8   LDA #$01
04:D8DE   8   8   STA $30           ; Write one if they are zero.
04:D8E0   8   8   RTL
```

### 05:B333

Dispatch six even main states.

```asm
; Source    M   X   Instruction       Interpretation
05:B333   8   8   LDX $01           ; The byte at +$01 already indexes words. This code does not test the range.
05:B335   8   8   JMP ($B338,X)
```

### 05:B344

State six tests sign first and then decrements a byte.

```asm
; Source    M   X   Instruction       Interpretation
05:B344   8   8   LDA $33
05:B346   8   8   BMI $05:B34C      ; Negative skips the counter entirely.
05:B348   8   8   DEC $30           ; An initial zero wraps to $FF and continues active work.
05:B34A   8   8   BNE $05:B35A      ; A nonzero result resumes the variant without rewriting +$01.
05:B34C   8   8   JML $02DB3F
```

### 05:B350

State eight alters only the inner selector before the active path.

```asm
; Source    M   X   Instruction       Interpretation
05:B350   8   8   LDA #$02
05:B352   8   8   STA $02           ; For variant zero this selects the countdown without seeding its timer.
05:B354   8   8   BRA $05:B35A
```

### 05:B356

State ten delegates immediately.

```asm
; Source    M   X   Instruction       Interpretation
05:B356   8   8   JML $02DDF6       ; The far destination inherits the bridge return.
```

### 05:B35A

Shared resumption of the active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:B35A   8   8   JMP $B3FF         ; Outer states six and eight can reach this jump.
```

### 05:B35D

Select a variant initializer.

```asm
; Source    M   X   Instruction       Interpretation
05:B35D   8   8   LDX $0B           ; There is no shift. Offsets 00, 02 and 04 select word entries.
05:B35F   8   8   JMP ($B362,X)
```

### 05:B368

Variant zero chooses horizontal speed from bit six.

```asm
; Source    M   X   Instruction       Interpretation
05:B368   8   8   LDA #$02
05:B36A   8   8   STA $01           ; Set state two before handing off to the shared service.
05:B36C   8   8   LDA $11
05:B36E   8   8   BIT #$40
05:B370   8   8   BEQ $05:B376      ; Clear selects the negative sign.
05:B372   8   8   LDA #$04
05:B374   8   8   BRA $05:B378
```

### 05:B376

Complete the signed horizontal velocity and install a word reference.

```asm
; Source    M   X   Instruction       Interpretation
05:B376   8   8   LDA #$FC
05:B378   8   8   STA $1B           ; The high byte is $04 or $FC.
05:B37A   8   8   STZ $1A           ; Clear the fractional byte for an exact signed speed of four.
05:B37C   8   8   LDA #$4B
05:B37E   8   8   STA $20
05:B380   8   8   LDA #$EE
05:B382   8   8   STA $21
05:B384   8   8   LDA #$0B          ; Select $0B before the tail call.
05:B386   8   8   JML $04B967
```

### 05:B38A

Variant two rejects a zero player byte.

```asm
; Source    M   X   Instruction       Interpretation
05:B38A   8   8   LDA $09FF
05:B38D   8   8   BNE $05:B394      ; Only the nonzero branch initializes travel.
05:B38F   8   8   LDA #$04
05:B391   8   8   STA $01           ; State four is scheduled. The release service is not called on this return.
05:B393   8   8   RTL
```

### 05:B394

Set bit six and two paired bytes for accepted vertical travel.

```asm
; Source    M   X   Instruction       Interpretation
05:B394   8   8   LDA #$40
05:B396   8   8   TSB $00           ; TSB preserves the other status bits.
05:B398   8   8   LDA #$02
05:B39A   8   8   STA $01
05:B39C   8   8   LDA #$02
05:B39E   8   8   STA $26
05:B3A0   8   8   STA $27           ; Both +$26 and +$27 receive two.
05:B3A2   8   8   REP #$20
```

### 05:B3A4

Set vertical motion and copy both player coordinates as words.

```asm
; Source    M   X   Instruction       Interpretation
05:B3A4  16   8   LDA #$0800
05:B3A7  16   8   STA $1C           ; Positive $0800 precedes the shared vertical update.
05:B3A9  16   8   STZ $1A           ; Disable horizontal velocity.
05:B3AB  16   8   LDA #$EE41
05:B3AE  16   8   STA $20
05:B3B0  16   8   LDA $09DD         ; No fractional player coordinate is read.
05:B3B3  16   8   STA $05
05:B3B5  16   8   LDA $09E0
05:B3B8  16   8   STA $08
05:B3BA  16   8   SEP #$20
```

### 05:B3BC

Set the vertical adjustment byte and return.

```asm
; Source    M   X   Instruction       Interpretation
05:B3BC   8   8   LDA #$10
05:B3BE   8   8   STA $1E           ; The byte write is separate from the preceding word stores.
05:B3C0   8   8   RTL
```

### 05:B3C1

Variant four uses the same admission test.

```asm
; Source    M   X   Instruction       Interpretation
05:B3C1   8   8   LDA $09FF
05:B3C4   8   8   BNE $05:B3CB      ; A later active update does not repeat this test.
05:B3C6   8   8   LDA #$04
05:B3C8   8   8   STA $01           ; Zero arranges release at the next main dispatch.
05:B3CA   8   8   RTL
```

### 05:B3CB

Set up the faster horizontal branch.

```asm
; Source    M   X   Instruction       Interpretation
05:B3CB   8   8   LDA #$40
05:B3CD   8   8   TSB $00
05:B3CF   8   8   LDA #$02
05:B3D1   8   8   STA $01
05:B3D3   8   8   LDA #$02
05:B3D5   8   8   STA $26
05:B3D7   8   8   STA $27           ; Copy two into both paired bytes.
05:B3D9   8   8   LDA $11
05:B3DB   8   8   BIT #$40
05:B3DD   8   8   BEQ $05:B3E3      ; A set direction bit selects positive six.
05:B3DF   8   8   LDA #$06
05:B3E1   8   8   BRA $05:B3E5
```

### 05:B3E3

Finish the speed word and change accumulator width.

```asm
; Source    M   X   Instruction       Interpretation
05:B3E3   8   8   LDA #$FA
05:B3E5   8   8   STA $1B           ; The negative alternative uses $FA00 after the following zero store.
05:B3E7   8   8   STZ $1A
05:B3E9   8   8   REP #$20
```

### 05:B3EB

Clear vertical speed and take both player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
05:B3EB  16   8   STZ $1C           ; The slam uses a horizontal-only helper.
05:B3ED  16   8   LDA #$EE41
05:B3F0  16   8   STA $20
05:B3F2  16   8   LDA $09DD         ; This reads the player location only on initialization.
05:B3F5  16   8   STA $05
05:B3F7  16   8   LDA $09E0
05:B3FA  16   8   STA $08
05:B3FC  16   8   SEP #$20
```

### 05:B3FE

Return without a first movement step.

```asm
; Source    M   X   Instruction       Interpretation
05:B3FE   8   8   RTL               ; Active work needs another dispatch.
```

### 05:B3FF

Choose the variant for active work.

```asm
; Source    M   X   Instruction       Interpretation
05:B3FF   8   8   LDX $0B           ; Reuse the same unscaled selector as initialization.
05:B401   8   8   JMP ($B404,X)
```

### 05:B40A

Allow an immediate exit in variant zero.

```asm
; Source    M   X   Instruction       Interpretation
05:B40A   8   8   LDA $1F54
05:B40D   8   8   CMP #$04          ; An exact $04 bypasses both phases.
05:B40F   8   8   BNE $05:B414
05:B411   8   8   STA $01           ; This schedules state four and skips the extra service at $B471.
05:B413   8   8   RTL
```

### 05:B414

Choose travel or countdown.

```asm
; Source    M   X   Instruction       Interpretation
05:B414   8   8   LDX $02
05:B416   8   8   JMP ($B419,X)     ; Read the phase as an even displacement.
```

### 05:B41D

Travel, test horizontal contact and choose the next update.

```asm
; Source    M   X   Instruction       Interpretation
05:B41D   8   8   JSL $02D7F3       ; Motion precedes the contact query.
05:B421   8   8   JSL $04C0F7
05:B425   8   8   LDA $2B
05:B427   8   8   BIT #$03          ; Only the low two bits enter this branch.
05:B429   8   8   BEQ $05:B43D
05:B42B   8   8   LDA #$02
05:B42D   8   8   STA $02
05:B42F   8   8   LDA #$E0          ; Two byte stores install $01E0 in little-endian order.
05:B431   8   8   STA $3A
05:B433   8   8   LDA #$01
05:B435   8   8   STA $3B
05:B437   8   8   LDA #$0C
05:B439   8   8   JSL $04B967       ; Change sequence only on contact.
05:B43D   8   8   JSL $02D636       ; Both paths still reach the shared update. The timer is untouched on this call.
05:B441   8   8   JML $04B94A
```

### 05:B445

Predecrement the word timer.

```asm
; Source    M   X   Instruction       Interpretation
05:B445   8   8   REP #$20
05:B447  16   8   DEC $3A           ; The full word counts from $01E0 to zero. An unset zero would wrap to $FFFF.
05:B449  16   8   SEP #$20
```

### 05:B44B

Expire or consult three conditions before displacing the player.

```asm
; Source    M   X   Instruction       Interpretation
05:B44B   8   8   BEQ $05:B46D      ; The decrement zero flag survives SEP. Normal expiration is on countdown update 480.
05:B44D   8   8   LDA $1F55
05:B450   8   8   CMP #$04
05:B452   8   8   BNE $05:B45B      ; Both consecutive globals must be four to force this early exit.
05:B454   8   8   LDA $1F56
05:B457   8   8   CMP #$04
05:B459   8   8   BEQ $05:B46D
05:B45B   8   8   LDA $0A03
05:B45E   8   8   BIT #$03          ; Any low bit set bypasses the local displacement only.
05:B460   8   8   BNE $05:B465
05:B462   8   8   JSR $B4E0
05:B465   8   8   JSL $02D636       ; Even a skipped displacement runs the common update.
05:B469   8   8   JML $04B94A
```

### 05:B46D

End the countdown through a separate service.

```asm
; Source    M   X   Instruction       Interpretation
05:B46D   8   8   LDA #$04
05:B46F   8   8   STA $01           ; Write main state four before the tail call.
05:B471   8   8   JML $04D6E0
```

### 05:B475

Variant two moves vertically only while its phase is zero.

```asm
; Source    M   X   Instruction       Interpretation
05:B475   8   8   LDA $02
05:B477   8   8   BNE $05:B4A2      ; Any nonzero phase selects the hold path.
05:B479   8   8   DEC $22           ; Adjust each saved coordinate low byte separately.
05:B47B   8   8   DEC $24
05:B47D   8   8   JSL $02D6F8
05:B481   8   8   JSL $04C0F7
05:B485   8   8   LDA $2B
05:B487   8   8   BIT #$0B          ; This variant additionally accepts bit three.
05:B489   8   8   BEQ $05:B497
05:B48B   8   8   LDA #$04
05:B48D   8   8   STA $02           ; A contact sets phase four before setting its byte timer.
05:B48F   8   8   LDA #$14
05:B491   8   8   STA $3A
05:B493   8   8   JML $04CD6A       ; Contact returns through another service before the Y stores at $B497.
```

### 05:B497

Continue vertical movement by copying Y only.

```asm
; Source    M   X   Instruction       Interpretation
05:B497   8   8   LDA $08
05:B499   8   8   STA $09E0         ; Copy low then high as independent byte stores. Player X is untouched.
05:B49C   8   8   LDA $09
05:B49E   8   8   STA $09E1
05:B4A1   8   8   RTL
```

### 05:B4A2

Hold player Y and then decrement the low timer byte.

```asm
; Source    M   X   Instruction       Interpretation
05:B4A2   8   8   LDA $08
05:B4A4   8   8   STA $09E0         ; Copy even on the last hold call.
05:B4A7   8   8   LDA $09
05:B4A9   8   8   STA $09E1
05:B4AC   8   8   DEC $3A           ; The high byte at +$3B is irrelevant here.
05:B4AE   8   8   BNE $05:B4B4
05:B4B0   8   8   LDA #$04
05:B4B2   8   8   STA $01           ; The twentieth ordinary hold update schedules state four.
05:B4B4   8   8   RTL
```

### 05:B4B5

Variant four moves horizontally then tests two contact bits.

```asm
; Source    M   X   Instruction       Interpretation
05:B4B5   8   8   DEC $22           ; Only the saved X low byte is adjusted.
05:B4B7   8   8   JSL $02D7F3
05:B4BB   8   8   JSL $04C0F7
05:B4BF   8   8   LDA $2B
05:B4C1   8   8   BIT #$03
05:B4C3   8   8   BEQ $05:B4CD      ; No contact lets both coordinates propagate.
05:B4C5   8   8   LDA #$04
05:B4C7   8   8   STA $01           ; Contact schedules release without a hold interval.
05:B4C9   8   8   JML $04CD6A
```

### 05:B4CD

Copy both player coordinates on the no-contact path.

```asm
; Source    M   X   Instruction       Interpretation
05:B4CD   8   8   REP #$20
05:B4CF  16   8   LDA $05
05:B4D1  16   8   STA $09DD         ; A word store replaces both bytes of player X.
05:B4D4  16   8   LDA $08
05:B4D6  16   8   STA $09E0         ; Y is replaced despite horizontal travel. Its fraction stays unchanged.
05:B4D9  16   8   SEP #$20
```

### 05:B4DB

End the no-contact path.

```asm
; Source    M   X   Instruction       Interpretation
05:B4DB   8   8   RTL               ; Accumulator and indices are narrow here.
```

### 05:B4DC

Execute main state four.

```asm
; Source    M   X   Instruction       Interpretation
05:B4DC   8   8   JML $02D933       ; No variant-specific cleanup precedes this tail.
```

### 05:B4E0

Object X low byte at least $80 selects a negative step.

```asm
; Source    M   X   Instruction       Interpretation
05:B4E0   8   8   LDA $05
05:B4E2   8   8   BPL $05:B4F1      ; Test bit seven of the low byte only.
05:B4E4   8   8   LDA #$FF
05:B4E6   8   8   STA $0000         ; The step is minus one in absolute scratch.
05:B4E9   8   8   LDA #$F0
05:B4EB   8   8   SEC
05:B4EC   8   8   SBC $09DD         ; Form ($F0 minus player X low) modulo 256.
05:B4EF   8   8   BRA $05:B4FC
```

### 05:B4F1

Use a positive step on the other side, then apply unsigned thresholds.

```asm
; Source    M   X   Instruction       Interpretation
05:B4F1   8   8   LDA #$01
05:B4F3   8   8   STA $0000         ; Choose plus one when the object low byte is below $80.
05:B4F6   8   8   LDA $09DD
05:B4F9   8   8   SEC
05:B4FA   8   8   SBC #$10          ; Form (player X low minus $10) modulo 256.
05:B4FC   8   8   CMP #$48
05:B4FE   8   8   BCS $05:B522      ; A result at least $48 blocks the step, including wrapped values.
05:B500   8   8   CMP #$32
05:B502   8   8   BCS $05:B51B
05:B504   8   8   CMP #$1E
05:B506   8   8   BCS $05:B513      ; Distances zero through 29 skip the clock test.
05:B508   8   8   LDA $0000
05:B50B   8   8   CLC
05:B50C   8   8   ADC $09DD
05:B50F   8   8   STA $09DD         ; Only the low byte changes. There is no carry to the neighboring byte.
05:B512   8   8   RTS
```

### 05:B513

For distances 30 through 49, gate on the low counter bit.

```asm
; Source    M   X   Instruction       Interpretation
05:B513   8   8   LDA $09CC
05:B516   8   8   AND #$01
05:B518   8   8   BEQ $05:B508      ; Even $09CC rejoins the common addition.
05:B51A   8   8   RTS
```

### 05:B51B

For distances 50 through 71, gate on two counter bits.

```asm
; Source    M   X   Instruction       Interpretation
05:B51B   8   8   LDA $09CC
05:B51E   8   8   AND #$03
05:B520   8   8   BEQ $05:B508      ; Only $09CC divisible by four takes the step.
05:B522   8   8   RTS
```

### 3C:C444

Dispatch the regular parent.

```asm
; Source    M   X   Instruction       Interpretation
3C:C444   8   8   SEP #$30
3C:C446   8   8   LDX $01           ; The second word reaches the active controller.
3C:C448   8   8   JMP ($C44B,X)
```

### 3C:C636

Call the active parent action.

```asm
; Source    M   X   Instruction       Interpretation
3C:C636   8   8   JSL $04D8D5
3C:C63A   8   8   JSL $02DF64
3C:C63E   8   8   LDX $02
3C:C640   8   8   JSR ($C6CB,X)     ; Four pointers cover wait, throw, intermediate action and carrier action.
```

### 3C:C643

Resolve parent status before publishing the state.

```asm
; Source    M   X   Instruction       Interpretation
3C:C643   8   8   JSL $04CB74
3C:C647   8   8   BMI $3C:C66F      ; Negative takes the exit path.
3C:C649   8   8   BNE $3C:C65B
3C:C64B   8   8   LDA $27
3C:C64D   8   8   BEQ $3C:C66F      ; Zero health also exits.
3C:C64F   8   8   STZ $36
3C:C651   8   8   JSL $04CB31
3C:C655   8   8   BEQ $3C:C690
3C:C657   8   8   INC $36           ; Record a contact result for later rush logic.
3C:C659   8   8   BRA $3C:C690
```

### 3C:C65B

Alternate result rejoins state publication.

```asm
; Source    M   X   Instruction       Interpretation
3C:C65B   8   8   LDA #$21
3C:C65D   8   8   JSL $018000
3C:C661   8   8   LDA #$3C
3C:C663   8   8   STA $37
3C:C665   8   8   LDA #$01
3C:C667   8   8   STA $28
3C:C669   8   8   LDA #$0E
3C:C66B   8   8   TRB $11
3C:C66D   8   8   BRA $3C:C690      ; Publish after updating status.
```

### 3C:C66F

Parent exit writes main state four.

```asm
; Source    M   X   Instruction       Interpretation
3C:C66F   8   8   JSR $C6AB
3C:C672   8   8   LDA #$04
3C:C674   8   8   STA $01           ; The next mirror update exposes this to the magnet.
3C:C676   8   8   STZ $02
3C:C678   8   8   STZ $03           ; Clear both lower selectors.
3C:C67A   8   8   STZ $3A
3C:C67C   8   8   STZ $34
3C:C67E   8   8   LDY #$01
3C:C680   8   8   LDA #$F6
3C:C682   8   8   JSL $00856D
3C:C686   8   8   LDA #$00
3C:C688   8   8   JSL $04B967
3C:C68C   8   8   JSL $04D1CA
```

### 3C:C690

Publish all three Byte selectors.

```asm
; Source    M   X   Instruction       Interpretation
3C:C690   8   8   LDA $01
3C:C692   8   8   STA $1F54         ; Read by the magnet before its phase table.
3C:C695   8   8   LDA $02
3C:C697   8   8   STA $1F55         ; Action four is rush.
3C:C69A   8   8   LDA $03
3C:C69C   8   8   STA $1F56         ; Rush substate four signals impact.
3C:C69F   8   8   JSL $02D636
3C:C6A3   8   8   JSL $04B94A
3C:C6A7   8   8   JML $04BCA2
```

### 3C:C6E2

Choose the throw phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6E2   8   8   LDX $03           ; Third selector is an even byte offset.
3C:C6E4   8   8   JMP ($C6E7,X)
```

### 3C:C6ED

Prepare the magnet request.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6ED   8   8   LDA #$02
3C:C6EF   8   8   STA $03
3C:C6F1   8   8   STZ $3D           ; Clear the request latch before starting sequence $0E.
3C:C6F3   8   8   LDA #$0E
3C:C6F5   8   8   JSL $04B967
3C:C6F9   8   8   RTS
```

### 3C:C6FA

Consume a throw marker at most once.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6FA   8   8   LDA $3D
3C:C6FC   8   8   BNE $3C:C709
3C:C6FE   8   8   LDA $0F
3C:C700   8   8   BIT #$40
3C:C702   8   8   BEQ $3C:C717      ; Wait for bit six.
3C:C704   8   8   INC $3D           ; Increment before allocation. A failed attempt is still consumed.
3C:C706   8   8   JSR $C9C8
3C:C709   8   8   LDA $0F
3C:C70B   8   8   BPL $3C:C717      ; The same call can observe bit seven and advance.
3C:C70D   8   8   LDA #$04
3C:C70F   8   8   STA $03
3C:C711   8   8   LDA #$0F
3C:C713   8   8   JSL $04B967
3C:C717   8   8   RTS
```

### 3C:C72D

Dispatch rush.

```asm
; Source    M   X   Instruction       Interpretation
3C:C72D   8   8   LDX $03
3C:C72F   8   8   JMP ($C732,X)     ; The second word checks contact.
```

### 3C:C755

Separate player contact from wall impact.

```asm
; Source    M   X   Instruction       Interpretation
3C:C755   8   8   LDA $3D
3C:C757   8   8   BNE $3C:C765
3C:C759   8   8   LDA $0F
3C:C75B   8   8   BPL $3C:C79F      ; Wait until the sequence reaches its high-bit marker.
3C:C75D   8   8   INC $3D
3C:C75F   8   8   LDA #$02
3C:C761   8   8   JSL $04B967
3C:C765   8   8   JSL $02D7F3
3C:C769   8   8   JSR $C97F
3C:C76C   8   8   LDA $36
3C:C76E   8   8   BEQ $3C:C783      ; Without the stored contact, test the terrain.
3C:C770   8   8   JSL $02E13F
3C:C774   8   8   LDA #$06
3C:C776   8   8   STA $02           ; Action six enters the carrier sequence.
3C:C778   8   8   STZ $03
3C:C77A   8   8   STZ $3D           ; Reset the latch.
3C:C77C   8   8   LDA #$03
3C:C77E   8   8   JSL $04B967
3C:C782   8   8   RTS
```

### 3C:C783

Publishable impact condition.

```asm
; Source    M   X   Instruction       Interpretation
3C:C783   8   8   JSL $04C0F7
3C:C787   8   8   LDA $2B
3C:C789   8   8   BIT #$03          ; Either low bit qualifies.
3C:C78B   8   8   BEQ $3C:C79F
3C:C78D   8   8   STZ $3D
3C:C78F   8   8   LDA #$3C
3C:C791   8   8   STA $39
3C:C793   8   8   LDX #$02
3C:C795   8   8   LDY #$01
3C:C797   8   8   JSL $04D577
3C:C79B   8   8   LDA #$04
3C:C79D   8   8   STA $03           ; Substate four within action four ends a held magnet.
3C:C79F   8   8   RTS
```

### 3C:C7DC

Choose the carrier action phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7DC   8   8   LDX $03
3C:C7DE   8   8   JMP ($C7E1,X)     ; The first and fourth words lead to the two producers.
```

### 3C:C7E9

Consume the vertical marker and wait for completion.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7E9   8   8   LDA $3D
3C:C7EB   8   8   BNE $3C:C7F9
3C:C7ED   8   8   LDA $0F
3C:C7EF   8   8   BIT #$40
3C:C7F1   8   8   BEQ $3C:C80B      ; Without bit six there is no attempt.
3C:C7F3   8   8   JSR $C9A4
3C:C7F6   8   8   INC $3D           ; Increment after the call regardless of capacity.
3C:C7F8   8   8   RTS
```

### 3C:C7F9

Wait for completion after the lift attempt.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7F9   8   8   LDA $0F
3C:C7FB   8   8   BPL $3C:C80B
3C:C7FD   8   8   LDA #$02
3C:C7FF   8   8   STA $03
3C:C801   8   8   LDA #$0A
3C:C803   8   8   STA $39           ; Set a ten-update delay once the completion bit is observed.
3C:C805   8   8   LDA #$05
3C:C807   8   8   JSL $04B967
3C:C80B   8   8   RTS
```

### 3C:C80C

Count down to the range phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:C80C   8   8   JSL $02E13F
3C:C810   8   8   DEC $39
3C:C812   8   8   BNE $3C:C80B      ; A nonzero count returns at $C80B.
3C:C814   8   8   LDA #$04
3C:C816   8   8   STA $03
3C:C818   8   8   RTS
```

### 3C:C819

Check two ranges before enabling the second marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:C819   8   8   JSL $02E13F
3C:C81D   8   8   LDY #$38
3C:C81F   8   8   JSL $02DA99
3C:C823   8   8   BCS $3C:C83A      ; Carry set on the first test abandons the action.
3C:C825   8   8   LDY #$40
3C:C827   8   8   JSL $02DAB8
3C:C82B   8   8   BCS $3C:C839      ; Carry set on the second leaves the phase unchanged.
3C:C82D   8   8   LDA #$06
3C:C82F   8   8   STA $03
3C:C831   8   8   STZ $3D           ; Clear the latch again only for a successful transition.
3C:C833   8   8   LDA #$06
3C:C835   8   8   JSL $04B967
3C:C839   8   8   RTS
```

### 3C:C83A

Fall back to waiting.

```asm
; Source    M   X   Instruction       Interpretation
3C:C83A   8   8   LDA #$78
3C:C83C   8   8   STA $39           ; Set the parent timer to $78 before returning to state zero of the action selector.
3C:C83E   8   8   LDA #$04
3C:C840   8   8   STA $03
3C:C842   8   8   STZ $02
3C:C844   8   8   RTS
```

### 3C:C845

Apply the parent contact call before the horizontal request.

```asm
; Source    M   X   Instruction       Interpretation
3C:C845   8   8   LDA $3D
3C:C847   8   8   BNE $3C:C859
3C:C849   8   8   LDA $0F
3C:C84B   8   8   BIT #$40
3C:C84D   8   8   BEQ $3C:C86D      ; Wait for bit six if no attempt yet.
3C:C84F   8   8   JSL $04CD6A       ; This call is independent of availability in the projectile pool.
3C:C853   8   8   JSR $C9B6
3C:C856   8   8   INC $3D           ; Even exhaustion consumes this marker.
3C:C858   8   8   RTS
```

### 3C:C859

Wait for completion after the slam attempt.

```asm
; Source    M   X   Instruction       Interpretation
3C:C859   8   8   LDA $0F
3C:C85B   8   8   BPL $3C:C86D
3C:C85D   8   8   LDA #$3C
3C:C85F   8   8   STA $39
3C:C861   8   8   LDA #$04
3C:C863   8   8   STA $03
3C:C865   8   8   STZ $02           ; Completion returns to the wait action.
3C:C867   8   8   LDA #$00
3C:C869   8   8   JSL $04B967
3C:C86D   8   8   RTS
```

### 3C:C9A4

Build variant $02 only with a vacant word.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9A4   8   8   REP #$10
3C:C9A6   8  16   JSL $02D8DE
3C:C9AA   8  16   BNE $3C:C9D6      ; On exhaustion return without touching any child fields.
3C:C9AC   8  16   JSR $C9D9
3C:C9AF   8  16   LDA #$02
3C:C9B1   8  16   STA $000B,X       ; Install the unscaled +$0B selector $02.
3C:C9B4   8  16   BRA $3C:C9D6
```

### 3C:C9B6

Build variant $04 only with a vacant word.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9B6   8   8   REP #$10
3C:C9B8   8  16   JSL $02D8DE
3C:C9BC   8  16   BNE $3C:C9D6      ; On exhaustion return without touching any child fields.
3C:C9BE   8  16   JSR $C9D9
3C:C9C1   8  16   LDA #$04
3C:C9C3   8  16   STA $000B,X       ; Install the unscaled +$0B selector $04.
3C:C9C6   8  16   BRA $3C:C9D6
```

### 3C:C9C8

Build variant $00 only with a vacant word.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9C8   8   8   REP #$10
3C:C9CA   8  16   JSL $02D8DE
3C:C9CE   8  16   BNE $3C:C9D6      ; On exhaustion return without touching any child fields.
3C:C9D0   8  16   JSR $C9D9
3C:C9D3   8  16   STZ $000B,X       ; Install the unscaled +$0B selector $00.
```

### 3C:C9D6

Normalize widths on all six outcomes.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9D6   8  16   SEP #$30          ; Both failed and accepted attempts reach this return.
3C:C9D8   8   8   RTS
```

### 3C:C9D9

Construct the common projectile record in X.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9D9   8  16   REP #$10
3C:C9DB   8  16   INC $0000,X       ; Claim the vacant record by incrementing its first byte.
3C:C9DE   8  16   LDA #$1F
3C:C9E0   8  16   STA $000A,X       ; The local ID is always $1F.
3C:C9E3   8  16   LDA $16
3C:C9E5   8  16   STA $0016,X
3C:C9E8   8  16   LDA $11
3C:C9EA   8  16   ORA $38           ; Child flags combine parent +$11 and +$38.
3C:C9EC   8  16   STA $0011,X
3C:C9EF   8  16   LDA #$1B
3C:C9F1   8  16   STA $0028,X       ; Replace the allocator default with $1B.
3C:C9F4   8  16   LDA $18
3C:C9F6   8  16   STA $0018,X
3C:C9F9   8  16   LDA #$08
3C:C9FB   8  16   STA $0012,X
3C:C9FE   8  16   REP #$20
```

### 3C:CA00

Select the launch offset from the original facing byte.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA00  16  16   LDA $11
3C:CA02  16  16   BIT #$0040        ; Test parent +$11 alone. The merged child byte may differ.
3C:CA05  16  16   BEQ $3C:CA0C
3C:CA07  16  16   LDA #$001C        ; Set a positive offset of 28.
3C:CA0A  16  16   BRA $3C:CA0F
```

### 3C:CA0C

Offset the origin and remember the producing record.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA0C  16  16   LDA #$FFE4
3C:CA0F  16  16   CLC
3C:CA10  16  16   ADC $05
3C:CA12  16  16   STA $0005,X       ; Store parent integer X plus or minus 28.
3C:CA15  16  16   LDA $08
3C:CA17  16  16   SEC
3C:CA18  16  16   SBC #$0002
3C:CA1B  16  16   STA $0008,X       ; Store integer Y minus two. Both carriers will replace these coordinates.
3C:CA1E  16  16   TDC
3C:CA1F  16  16   STA $0038,X       ; Store D in child +$38, separate from the parent byte read at $C9EA.
3C:CA22  16  16   SEP #$20
```

### 3C:CA24

Return with X still a word.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA24   8  16   RTS               ; The caller still needs the child offset for +$0B.
```

### 80:DC59

Visit active records from $1318, preserving previous coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00           ; Test the first byte of the slot.
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; The normal helper snapshots both axes.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A changed pass selector redirects traversal.
80:DC6D   8   8   REP #$21
```

### 80:DC6F

Advance through eight records at $40 stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; D still identifies the current projectile.
80:DC73  16   8   CMP #$1518        ; The exclusive bound is $1518.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Restricted pass only dispatches records with negative status.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; Positive active records skip the controller.
80:DC89   8   8   JSR $DCB3         ; This skips the coordinate snapshot.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Consider display only on skipped positive records.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96
80:DC92   8   8   JSL $02D636       ; A visible skipped record can still take the display path.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; A change back to zero resumes the other advance path.
80:DC9B   8   8   REP #$21
```

### 80:DC9D

Increment D under the restricted selector.

```asm
; Source    M   X   Instruction       Interpretation
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Continue at the transfer to D while within the same range.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Snapshot integer coordinates for normal updates.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Copy integer X to +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Copy integer Y to +$24. The next step clears a flag.
```

### 80:DCB3

Select a bridge with twice the local byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3   8   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit seven of the per-record flags before dispatch.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Only the ID is doubled. Later phase selectors are already byte offsets.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; A local jump uses the program bank $80 for both the table and its destination.
```

### 80:DD20

Select a regular actor using its own table.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; ID $47 indexes $FA2F with $8E.
```

### 80:F9D4

Enter the bank $05 controller and return to the calling pass.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D4   8   8   JSL $05B333       ; The handler or its final long jump returns here with RTL.
80:F9D8   8   8   RTS               ; RTS consumes the short return supplied by the pass.
```

### 80:FC6A

Reach Byte in bank $3C.

```asm
; Source    M   X   Instruction       Interpretation
80:FC6A   8   8   JSL $3CC444       ; The actor bridge uses a separate ID from its projectile.
80:FC6E   8   8   RTS
```

## Sources

- `docs/bosses/X3.md`
- `docs/bosses/encounters/X3-Byte.md`
- `docs/parity/x3-tornado-fang/README.md`
- `XSharp.Bosses.X3/ByteAttack.cs`
- `XSharp.Bosses.X3/ByteOfficer.cs`

## Open questions

- ByteAttack.UpdateMagnet clamps to room-relative X 8 or 248. Native attachment uses contact flags. Native repulsion then uses the magnet low X byte for side selection. Off-grid walls and rooms with a nonzero low origin distinguish the tests. No such live encounter was observed.
- ByteAttack.UpdateCarrier adds 16 subpixels per lift update. Native first subtracts $10 from $0800 before subtracting the speed from Y, giving -7.9375 pixels on the first free step. Horizontal adjustment +$1F and position fractions are not cleared by the reviewed constructor or release. A reused slot with nonzero values merits comparison.
- Managed capture and owner lifetime checks can end a carrier early. Local native logic checks the full $09FF once, so $80 passes even though the parent precheck masks it to zero. The occurrence of that value, global passes and exact player damage remain unverified.
- The parent uses half-open X and Y ranges. Failing X aborts, failing Y waits. Stage placements establish potential parents only. No emulation, sequence data or peripheral contents were used.
- The three edge services and map attributes remain outside this review. A lift or slam decrements the saved low X byte before the query. At saved low X zero it wraps to $FF without decrementing the high byte. The classifier tests the sign of the low displacement byte after a word subtraction. A center-point collision check alone does not establish equivalent behavior.
