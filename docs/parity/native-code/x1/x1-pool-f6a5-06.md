# X1 — Dash Buster admission, reflection and delayed slot release

On X1 USA 1.0 the base Buster can replace selector zero with $06 while the dash marker is set and player +$63 is zero. That byte is exactly the $0C0B count maintained by this controller. Mapping and activation precede the increment, so the special count applies only from initialization through release. The eight-slot pool has no direct placement family. A reflected shot reverses in a stationary setup step. Lethal and surviving contacts share a release routine but differ in eligibility for another receiver before release. XSharp BusterLemon models deferred reflection and impact. Compare its pending impact position against the native contact words, including lethal overlaps, and test the independent allocation failure path.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$0BA8 | +$33 | 1 | Weapon selector. Zero preserves the Buster mapping. Special weapons can replace the provisional ID. | `81:94CE`, `81:951A`, `81:952C` |
| Player D=$0BA8 | +$35 | 1 | Total shot count at $0BDD. Increases at activation and decreases on both release paths. | `81:93AB`, `81:93E6`, `81:9476`, `81:A541` |
| Player D=$0BA8 | +$3D | 1 | Nonzero suppresses activation after the firing marker is set. | `81:93E2`, `81:9472` |
| Player D=$0BA8 | +$55 | 1 | Dash marker $10 set separately from duration. Nonzero permits the ID substitution. | `81:892A`, `81:94C1`, `81:95D9` |
| Player D=$0BA8 | +$59 | 1 | Pending request. Values zero and one index the first mapping byte. Both callers clear it on exit. | `81:8946`, `81:94B5`, `81:9428`, `81:94A2` |
| Player D=$0BA8 | +$63 | 1 | Dash-shot count at $0C0B. While nonzero, a subsequent base request mapping to zero stays at selector zero. Reflection retains this count. | `81:94C5`, `81:A4D5`, `81:A544` |
| Player D=$0BA8 | +$67 | 1 | Quota for the total active count, checked before the physical allocator. | `81:93AD`, `81:943F` |
| Low WRAM | $1F0D | 1 | One-based firing marker. ID six writes seven before activation. | `81:93B1`, `81:93CC`, `81:945E`, `81:9481` |
| Player shot D | +$00 | 1 | Activity set to one after a zero-word search. Restricted passes refresh only. | `82:8343`, `81:93E8`, `81:9478`, `80:D41C`, `82:83A5` |
| Player shot D | +$01 | 1 | Even mode offset. Zero initializes, two moves, four reflects and six or eight releases. | `81:A4C2`, `81:A54E`, `84:9EEE`, `84:9E7F`, `84:9E9D`, `81:A538` |
| Player shot D | +$04 | 3 | Fraction then integer X. Muzzle setup overwrites only the integer. Motion adds sign-extended VX. | `81:A598`, `82:820D`, `82:8211`, `82:821E` |
| Player shot D | +$07 | 3 | Fraction then integer Y. Positive-up VY is subtracted after applying gravity. | `81:A5A7`, `82:8223`, `82:8227`, `82:823A` |
| Player shot D | +$0A | 1 | Selector six for both the weapon dispatch word and receiver response column. | `81:94CB`, `80:D449`, `84:9E15` |
| Player shot D | +$0E | 1 | Display status. Zero after movement immediately selects the release tail. | `80:D447`, `81:A512`, `81:A514` |
| Player shot D | +$11 | 1 | Attributes with bit 6 controlling both muzzle X sign and launch direction through word BIT. | `81:A56A`, `81:A58C`, `81:A4DD` |
| Player shot D | +$16 | 1 | Sequence family eight. Setup passes sequence number four. | `81:A501`, `81:A503`, `81:A505` |
| Player shot D | +$1A | 2 | Signed 8.8 VX initially plus or minus six pixels per update. Reflection negates the full word. | `81:A4E4`, `81:A51D`, `81:A523`, `82:820F` |
| Player shot D | +$1C | 2 | Signed 8.8 VY starts at zero. Reflection installs $0300 before the next update. | `81:A4E6`, `81:A528`, `82:8183`, `82:8225` |
| Player shot D | +$1E | 1 | Gravity, zero until reflection, then 64 subpixels per update. | `81:A4F9`, `81:A52E`, `82:8178`, `82:817A` |
| Player shot D | +$1F | 1 | Independent VX decrement initialized to zero. | `81:A4F7`, `82:8186`, `82:8188` |
| Player shot D | +$20 | 2 | Near collision descriptor in DBR $86, set to $BE1D. | `81:A4EB` |
| Player shot D | +$22 | 2 | Previous integer X saved by ordinary slot dispatch. | `80:D43B`, `80:D43D` |
| Player shot D | +$24 | 2 | Previous integer Y saved by ordinary slot dispatch. | `80:D43F`, `80:D441` |
| Player shot D | +$30 | 1 | Nonzero prevents common receiver scans. Mode 4 increments it again. A lethal response leaves it clear until mode 6 executes. | `81:A56C`, `84:9B5F`, `84:9E8F`, `84:9EFB`, `81:A534`, `81:A53B` |
| Player shot D | +$33 | 2 | Contact X, copied to the child instead of the shot center. | `84:9ED3`, `84:A534`, `84:A536` |
| Player shot D | +$35 | 2 | Contact Y, copied to the child on successful allocation. | `84:9ED9`, `84:A539`, `84:A53B` |
| Player shot D | +$3C | 1 | Gun offset in bytes, twice the selected pose. Recovery uses $2C. | `81:941E`, `81:9496`, `81:A56E` |
| Receiver D | +$28 | 1 | Row number for the relative word table at $86:EF37. Column six depends on this receiver byte. | `84:9E1E`, `84:9E25`, `84:9E40` |
| Small effect X | +$1A | 2 | Source weapon address copied immediately before its release. The source can be reused. | `84:A53E`, `84:A53F`, `81:A547` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Restricted loop. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Ordinary loop. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Snapshot entry. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Restricted entry. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Refresh only. |
| `80:F6B1` | `FF F6` | `80` | `80:F6FF` | `80:D44D` | Selector $06 in the player shot pool, byte offset $0C. |
| `80:F700` | `C2 A4 81` | encoded | `81:A4C2` | `80:F6FF` | Bank-$81 shot controller. |
| `81:A4C8` | `D2 A4` | `81` | `81:A4D2` | `81:A4C4` | Mode 0 initializes. |
| `81:A4CA` | `0A A5` | `81` | `81:A50A` | `81:A4C4` | Mode 2 moves. |
| `81:A4CC` | `1B A5` | `81` | `81:A51B` | `81:A4C4` | Mode 4 sets up reflection. |
| `81:A4CE` | `3B A5` | `81` | `81:A53B` | `81:A4C4` | Mode 6 releases after lethal contact. |
| `81:A4D0` | `3B A5` | `81` | `81:A53B` | `81:A4C4` | Mode 8 releases after surviving contact. |
| `81:A4FC` | `B4 80 82` | encoded | `82:80B4` | `81:A4FB` | Initial camera check. |
| `81:A506` | `07 8F 84` | encoded | `84:8F07` | `81:A505` | Sequence setup. |
| `81:A50B` | `74 81 82` | encoded | `82:8174` | `81:A50A` | Motion helper. |
| `81:A50F` | `B4 80 82` | encoded | `82:80B4` | `81:A50E` | Camera after movement. |
| `81:A517` | `EA 8E 84` | encoded | `84:8EEA` | `81:A516` | Visible shot sequence clock. |
| `81:A531` | `B4 80 82` | encoded | `82:80B4` | `81:A530` | Reflection refresh. |
| `81:A53E` | `1A A5 84` | encoded | `84:A51A` | `81:A53D` | Impact allocation. |
| `81:A548` | `A3 83 82` | encoded | `82:83A3` | `81:A547` | Weapon slot clear. |
| `81:A4D3` | `4C A5` | `81` | `81:A54C` | `81:A4D2` | Muzzle coordinates and attributes. |
| `84:A520` | `D3 82 82` | encoded | `82:82D3` | `84:A51F` | Independent small-effect allocator. |
| `81:8953` | `A8 93` | `81` | `81:93A8` | `81:8952` | Dash firing path. |
| `81:89CE` | `2B 94` | `81` | `81:942B` | `81:89CD` | Recovery firing path. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Dash slot search. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Recovery slot search. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Dash mapper. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Recovery mapper. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Secondary check. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Secondary check. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Overlap predicate. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Receiver response. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Common contact point computation. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Masked offset zero, response $80. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Masked offset two, response $82. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D233

The main update chooses a shot pass using $1F13.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero selects the ordinary scan.
80:D238   8   8   JSR $D410         ; Otherwise use the restricted scan.
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Ordinary player shot scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Call the loop that saves the old position.
```

### 80:D3F3

Scan eight $40-byte records from $1228 to $13E8.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD               ; Set D to the current record.
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip zero activity.
80:D3FF   8   8   JSR $D439         ; Snapshot and dispatch all other records.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040
80:D408  16   8   CMP #$1428        ; Stop before $1428.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

The restricted pass dispatches negative activity only.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip unused slots.
80:D41C   8   8   BPL $80:D423      ; Positive shots take the refresh path.
80:D41E   8   8   JSR $D443         ; Bypass the position snapshot.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

A positive shot can refresh without moving or releasing.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Only refresh if +$0E bit 7 is set.
80:D427   8   8   JSL $8280B4       ; Display without a controller call.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Snapshot the integer position and dispatch in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Previous integer X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Previous integer Y.
80:D443  16   8   SEP #$20          ; Restricted dispatch joins here in M8/X8, ordinary in M16/X8.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Reset the display request bit.
80:D449   8   8   LDA $0A
80:D44B   8   8   ASL A             ; Double the selector in byte mode.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Read $80:F6A5 + 2*ID. The indirect jump keeps the short return already on the stack.
```

### 80:F6FF

Bridge the short return to a long call.

```asm
; Source    M   X   Instruction       Interpretation
80:F6FF   8   8   JSL $81A4C2       ; Full operand $81A4C2 enters the dash Buster.
80:F703   8   8   RTS               ; Return to the selected slot loop.
```

### 81:A4C2

Use +$01 directly as a byte offset into five words in bank $81.

```asm
; Source    M   X   Instruction       Interpretation
81:A4C2   8   8   LDX $01
81:A4C4   8   8   JSR ($A4C8,X)     ; No bounds check or second doubling.
81:A4C7   8   8   RTL
```

### 81:A4D2

Initialize without integrating. The shared setup already requests mode 2.

```asm
; Source    M   X   Instruction       Interpretation
81:A4D2   8   8   JSR $A54C         ; Resolve coordinates, attributes and contact eligibility.
81:A4D5   8   8   INC $0C0B         ; Increment the live dash-shot count at player +$63.
81:A4D8   8   8   REP #$20
81:A4DA  16   8   LDA #$0600
81:A4DD  16   8   BIT $10           ; M16 BIT reads V from +$11 bit 6.
81:A4DF  16   8   BVS $81:A4E4      ; Keep +6 pixels per update if set.
81:A4E1  16   8   LDA #$FA00
81:A4E4  16   8   STA $1A           ; Store +$0600 or -$0600.
81:A4E6  16   8   STZ $1C           ; Zero vertical velocity.
81:A4E8  16   8   LDA #$BE1D
81:A4EB  16   8   STA $20           ; Descriptor $86:BE1D has offsets (0,0) and half sizes (4,4).
81:A4ED  16   8   SEP #$20
81:A4EF   8   8   LDA $1F9D
81:A4F2   8   8   BPL $81:A4F7      ; If $1F9D is negative, also clear $1F9B.
81:A4F4   8   8   STZ $1F9B
81:A4F7   8   8   STZ $1F           ; Clear horizontal decrement.
81:A4F9   8   8   STZ $1E           ; Clear gravity independently.
81:A4FB   8   8   JSL $8280B4       ; Check display at spawn. No retirement check here.
81:A4FF   8   8   LDA #$08
81:A501   8   8   STA $16           ; Select family eight.
81:A503   8   8   LDA #$04
81:A505   8   8   JSL $848F07       ; Load sequence four.
81:A509   8   8   RTS
```

### 81:A50A

Accelerate and integrate before testing the new position.

```asm
; Source    M   X   Instruction       Interpretation
81:A50A   8   8   JSL $828174       ; Apply signed velocities with independent byte decrements.
81:A50E   8   8   JSL $8280B4       ; Recheck the camera.
81:A512   8   8   LDA $0E
81:A514   8   8   BEQ $81:A541      ; Zero jumps directly to both decrements, bypassing the impact allocation.
81:A516   8   8   JSL $848EEA       ; Advance the sequence only while visible.
81:A51A   8   8   RTS
```

### 81:A51B

Reflect without moving, advancing the sequence or releasing ownership.

```asm
; Source    M   X   Instruction       Interpretation
81:A51B   8   8   REP #$20
81:A51D  16   8   LDA $1A
81:A51F  16   8   EOR #$FFFF        ; Two's complement reverses horizontal velocity.
81:A522  16   8   INC A
81:A523  16   8   STA $1A
81:A525  16   8   LDA #$0300
81:A528  16   8   STA $1C           ; Set upward velocity to three pixels per update.
81:A52A  16   8   SEP #$20
81:A52C   8   8   LDA #$40
81:A52E   8   8   STA $1E           ; Gravity becomes $40. The next moving step rises 2.75 pixels.
81:A530   8   8   JSL $8280B4       ; Refresh the old coordinates. Ignore the return flag.
81:A534   8   8   INC $30           ; Increment the scan exclusion again.
81:A536   8   8   LDA #$02
81:A538   8   8   STA $01           ; Return to mode 2 for the next update.
81:A53A   8   8   RTS
```

### 81:A53B

Impact modes try one independent effect before the shared release tail.

```asm
; Source    M   X   Instruction       Interpretation
81:A53B   8   8   INC $30           ; Exclude this shot from further scans.
81:A53D   8   8   JSL $84A51A       ; Try to create the impact. Failure still releases the shot.
81:A541   8   8   DEC $0BDD         ; Offscreen movement enters here. Decrement total ownership.
81:A544   8   8   DEC $0C0B         ; Decrement the dash count.
81:A547   8   8   JSL $8283A3       ; Clear four pairs of slot bytes.
81:A54B   8   8   RTS
```

### 81:A54C

Shared muzzle setup reads two adjacent bytes indexed by an already doubled pose.

```asm
; Source    M   X   Instruction       Interpretation
81:A54C   8   8   LDA #$02
81:A54E   8   8   STA $01           ; Set mode 2.
81:A550   8   8   STZ $18           ; Clear the local +$18 byte.
81:A552   8   8   LDY #$04
81:A554   8   8   LDA $0A
81:A556   8   8   CMP #$01
81:A558   8   8   BNE $81:A55C      ; ID $06 takes the branch, retaining four.
81:A55A   8   8   LDY #$06
81:A55C   8   8   STY $0000
81:A55F   8   8   LDX $1F7A
81:A562   8   8   LDA $0BB9
81:A565   8   8   AND #$70
81:A567   8   8   ORA $0000
81:A56A   8   8   STA $11           ; Set ($0BB9 & $70) | 4.
81:A56C   8   8   STZ $30           ; Enable common receiver scans.
81:A56E   8   8   LDX $3C           ; X8 reads the pose offset directly.
81:A570   8   8   LDA $BE39,X       ; Unsigned X magnitude at $86:BE39 + pose offset.
81:A573   8   8   STA $0000
81:A576   8   8   STZ $0001
81:A579   8   8   STZ $0003
81:A57C   8   8   LDA $BE3A,X       ; Signed Y at the next byte.
81:A57F   8   8   STA $0002
81:A582   8   8   BPL $81:A587
81:A584   8   8   DEC $0003         ; Sign extend negative Y.
81:A587   8   8   REP #$20
81:A589  16   8   LDA $0000
81:A58C  16   8   BIT $10
81:A58E  16   8   BVS $81:A594      ; Keep positive X for bit 6 set, otherwise negate.
81:A590  16   8   EOR #$FFFF
81:A593  16   8   INC A
81:A594  16   8   CLC
81:A595  16   8   ADC $0BAD
81:A598  16   8   STA $05           ; Player integer X plus signed offset.
81:A59A  16   8   LDX $0A
81:A59C  16   8   CPX #$01
81:A59E  16   8   BEQ $81:A5A9      ; Only ID 1 skips Y. ID 6 continues.
81:A5A0  16   8   LDA $0BB0
81:A5A3  16   8   CLC
81:A5A4  16   8   ADC $0002
81:A5A7  16   8   STA $08           ; Player integer Y plus signed offset. Both position fractions survive.
81:A5A9  16   8   SEP #$20
81:A5AB   8   8   RTS
```

### 82:83A3

Clear the weapon header, display pair and +$2C word.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Activity and mode.
82:83A7  16   8   STZ $02           ; Substates.
82:83A9  16   8   STZ $0E           ; Display and flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. The position, pose and velocities are outside these writes.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:A51A

Attempt one small effect in the $1928 pool and copy the contact point.

```asm
; Source    M   X   Instruction       Interpretation
84:A51A   8   8   PHP
84:A51B   8   8   SEP #$20
84:A51D   8   8   REP #$10
84:A51F   8  16   JSL $8282D3       ; Try a separate $20-byte slot.
84:A523   8  16   BNE $84:A542      ; Failure jumps to the status restore in M8/X16.
84:A525   8  16   INC $0000,X
84:A528   8  16   LDA #$09
84:A52A   8  16   STA $000A,X       ; Write small-pool ID 9.
84:A52D   8  16   LDA #$01
84:A52F   8  16   STA $000B,X       ; Subtype one.
84:A532   8  16   REP #$20
84:A534  16  16   LDA $33
84:A536  16  16   STA $0005,X       ; Copy contact X.
84:A539  16  16   LDA $35
84:A53B  16  16   STA $0008,X       ; Copy contact Y.
84:A53E  16  16   TDC
84:A53F  16  16   STA $001A,X       ; Write the outgoing shot address from D.
84:A542  16  16   PLP               ; M16/X16 on success or M8/X16 on failure. Restore the caller status.
```

### 84:A543

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
84:A543   8   8   RTL               ; This caller resumes in M8/X8.
```

### 82:82D3

Search the $1928 pool for a slot with both activity and mode zero.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Read a word at offset zero.
82:82DB  16  16   BEQ $82:833B      ; Return the first free address in X.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance one $20-byte slot.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Report exhaustion with A = 1, Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Return a candidate, leaving allocation to the caller.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force Z set, M8, X16. Y is intact.
82:833D   8  16   RTL
```

### 80:801B

Establish the normal data bank during startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load bank $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Absolute tables use DBR. The indirect dispatch words use their program banks.
```

### 81:8928

Dash entry sets the marker independently of the dash timer, then checks fire.

```asm
; Source    M   X   Instruction       Interpretation
81:8928   8   8   LDA #$10
81:892A   8   8   STA $55           ; Player +$55 becomes $10.
81:892C   8   8   REP #$20
81:892E  16   8   LDA #$0375
81:8931  16   8   STA $5C
81:8933  16   8   LDA #$BB38
81:8936  16   8   STA $20
81:8938  16   8   LDA #$A597
81:893B  16   8   STA $31
81:893D  16   8   SEP #$20
81:893F   8   8   LDA #$20
81:8941   8   8   STA $52           ; The separate duration byte receives $20.
81:8943   8   8   JSR $9C0B
81:8946   8   8   LDA $59
81:8948   8   8   BNE $81:8950      ; A pending request reaches the firing call.
81:894A   8   8   LDA $3B
81:894C   8   8   BIT #$40
81:894E   8   8   BEQ $81:8955      ; Otherwise require a new Shot edge.
81:8950   8   8   LDA #$13
81:8952   8   8   JSR $93A8         ; Pass $13 to the pose-dependent path.
```

### 81:89C1

Recovery checks the same request and input gate.

```asm
; Source    M   X   Instruction       Interpretation
81:89C1   8   8   LDA $59
81:89C3   8   8   BNE $81:89CB      ; A queued request proceeds.
81:89C5   8   8   LDA $3B
81:89C7   8   8   BIT #$40
81:89C9   8   8   BEQ $81:89D0      ; Without one require bit 6 of new presses.
81:89CB   8   8   LDA #$16
81:89CD   8   8   JSR $942B         ; Pass $16 to the fixed-pose path.
```

### 81:95D9

A movement transition clears the dash marker.

```asm
; Source    M   X   Instruction       Interpretation
81:95D9   8   8   STZ $55           ; Later selector-zero requests no longer receive this override through +$55.
81:95DB   8   8   LDA #$04
81:95DD   8   8   STA $02
81:95DF   8   8   STZ $03
81:95E1   8   8   RTS
```

### 81:93A8

Check quota and outstanding marker before reserving a candidate.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject when active count reaches quota.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Reject a nonzero marker.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Base Buster skips the weapon-eight test.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Search the eight weapon slots and return in M8/X16.
```

### 81:93C4

Map the candidate before increasing total ownership.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Z clear means allocation failed.
81:93C6   8  16   JSR $94A5         ; The candidate address is in X16.
81:93C9   8  16   BEQ $81:9426      ; Reject a zero mapper status.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Marker is selector plus one, seven here.
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A nonzero player +$3D suppresses activation even after the marker.
81:93E6   8  16   INC $35           ; Increment total ownership now.
81:93E8   8  16   INC $0000,X       ; Activate by incrementing the zero byte.
81:93EB   8  16   STZ $000B,X
81:93EE   8  16   JSR $9D3D         ; The optional follow-up requires selector two.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; For marker seven the gate at $86:BB26 is one.
81:93FA   8  16   BEQ $81:9426
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07       ; Select the pose.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Use twice the input argument plus twice the post-selection low flag nibble.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
81:9426   8  16   SEP #$10          ; Early quota exits can arrive with X8, allocation and normal exits with X16.
81:9428   8   8   STZ $59           ; Consume the request on either outcome.
81:942A   8   8   RTS
```

### 81:942B

The fixed-pose caller also checks quota and marker before the same search.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Reject when full.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Reject an outstanding marker.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Returns X16 on both paths.
```

### 81:9456

On the fixed-pose path the gun offset uses the doubled input directly.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Branch on allocation failure.
81:9458   8  16   JSR $94A5         ; Use the same mapper.
81:945B   8  16   BEQ $81:94A0      ; Zero means rejection.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Set the one-based marker.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; Reject activation when +$3D is nonzero.
81:9476   8  16   INC $35           ; Increase total ownership.
81:9478   8  16   INC $0000,X       ; Activate the candidate.
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; Zero pose gate skips the offset write.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Recovery gives offset $2C. Bytes $1E and $FD at $86:BE65 give X magnitude 30 and Y offset -3.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10          ; X8 before allocation or X16 afterward.
81:94A2   8   8   STZ $59           ; Consume the request.
81:94A4   8   8   RTS
```

### 82:833E

Find a free weapon header by word, leaving the actual activation to the caller.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start at $1228.
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; Zero word goes to the shared Z-set exit. The high accumulator byte is also zero.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Use $40-byte records.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; On exhaustion return A = 1 and Z clear.
82:8357   8  16   RTL
```

### 81:94A5

Requests zero and one bypass the charged ownership check.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Request one may proceed.
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Higher requests require +$7D zero.
81:94B1   8  16   LDA #$00          ; Return Z set for rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Substitute the dash selector only for a mapped zero with marker set and no active dash shot.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Save the candidate in Y16.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX               ; B is zero from the successful header test. Transfer the halved request.
81:94B9   8  16   LDA $BA76,X       ; $86:BA76 begins 0,1,2,2,3. Requests 0 and 1 read the first byte.
81:94BC   8  16   STA $000A,Y
81:94BF   8  16   BNE $81:94CE      ; A nonzero mapping bypasses the substitution.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE      ; Require the dash marker.
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE      ; Require $0BA8 + $63 = $0C0B to be zero.
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y       ; Write ID $06 before activation.
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Base weapon skips the energy and replacement selector path.
```

### 81:9518

Special weapons replace the provisional selector on their successful energy path.

```asm
; Source    M   X   Instruction       Interpretation
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33           ; Load the even weapon code.
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A
81:9525   8  16   CLC
81:9526   8  16   ADC #$06          ; Halve it and add six.
81:9528   8  16   CLC
81:9529   8  16   ADC $0004         ; Add the separate supplement.
81:952C   8  16   STA $000A,Y       ; Overwrite the candidate ID.
```

### 81:952F

Map acceptance by restoring the candidate address to X.

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; TYX leaves Z clear even for selector zero.
81:9533   8  16   SEP #$20          ; The energy-rejection branch reaches this SEP directly from M16 with Z set. Base mapping arrives M8.
81:9535   8  16   RTS
```

### 81:9D3D

The extra $1D actor requires base weapon and selector two.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58      ; ID $06 skips that extra allocation.
```

### 81:9D58

Return from the optional allocation check.

```asm
; Source    M   X   Instruction       Interpretation
81:9D58   8  16   RTS               ; No additional record is created for ID $06.
```

### 84:9B43

The common receiver scan checks active player shots in address order.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79      ; Require nonzero low health bits.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Receiver exclusion blocks this scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; The receiver must also have a display result.
84:9B55   8  16   LDX #$1228        ; Start at the first player shot.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip a shot with nonzero +$30. There is no shot mode check here.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D      ; Carry clear means no overlap.
84:9B6A   8  16   JMP $9E10         ; The first eligible overlap enters the response logic.
```

### 84:9B6D

Continue the receiver scan or report no response.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance one $40-byte slot.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Stop before $1428.
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Return zero.
84:9B7D   8   8   RTL
```

### 84:9E10

Look up the receiver row displacement and then the weapon column.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Keep the shot address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Save the low selector byte as the column.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the receiver row byte.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read the relative word at $86:EF37 + 2*row.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the column, six here.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Load the byte at $86:EF37 plus the sum. Row 0 reads $80 at $86:EFBF, row 3 reads 2 at $86:EFDD and row $12 reads 1 at $86:F181.
84:9E43   8  16   BPL $84:9E53      ; A nonnegative value is direct damage, including zero.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F          ; High-bit responses supply the low seven bits as a byte offset.
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Use the program bank for the response word.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4      ; Rejoin the common contact output.
```

### 84:9E53

Direct damage with a surviving receiver schedules mode 8 and excludes the shot.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Zero damage clears the ordinary result byte but still reaches the health test.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Selector six skips the $19/$1A branch.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the row value from low-seven-bit health.
84:9E71   8  16   BMI $84:9E94      ; Negative or zero results branch to lethal handling.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Survival requests shot mode eight.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Only $1D skips the exclusion write.
84:9E8F   8  16   INC $0030,X       ; Exclude this $06 from other receiver scans immediately.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Lethal damage schedules mode 6 without immediate shot exclusion.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear receiver health.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Report $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write mode 6. Another receiver can still find this active shot before its update.
```

### 84:9EA0

Record the hit flag and derive the direction from shot velocity.

```asm
; Source    M   X   Instruction       Interpretation
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set bit 7 on the receiver health byte.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7      ; Zero velocity uses a position fallback.
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Negative VX selects $40.
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Fallback direction for zero horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05
84:9EBC   8  16   BCC $84:9EC0      ; A shot left of the receiver keeps zero.
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Capture the contact coordinates on the shot before returning to the receiver.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute contact with the active shot in X.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Store the returned X word.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Store the returned Y word. A later valid overlap can replace both.
84:9EDC  16  16   SEP #$30
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40          ; Set overflow on the reflection flag.
84:9EE3   8   8   PLA               ; Return the response byte in A.
84:9EE4   8   8   RTL
```

### 84:9EE9

The $80 response requests reflection and excludes the shot before its next update.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Write mode four.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE      ; Bypass exclusion only for $1D.
84:9EFB   8  16   INC $0030,X       ; The $06 exclusion byte goes from zero to one.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005         ; Raise the reflection result flag.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

The second response handler requests mode 8.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Set the mode only. No matching $82 byte was found in column six of rows $00 through $13.
84:9F13   8  16   RTS
```

### 82:8174

Subtract two unsigned acceleration bytes separately from signed velocity words.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Use only +$1E.
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store VY minus gravity modulo $10000.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Use only +$1F.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store VX minus +$1F. The dash Buster initializes this byte to zero.
82:8193  16   8   BRA $82:820B      ; Continue to the signed position update.
```

### 82:820B

Integrate 24-bit positions with the low byte representing 1/256 pixel.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the X velocity to the low word.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Negative VX needs sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Include the low-word carry in the high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the positive-up Y velocity from screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use $00 or $FF as the sign-extension byte.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate borrow to the high byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the entry status.
```

### 82:823D

Return to mode 2 after restoring M8 and X8.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The movement helper has completed this update.
```

## Sources

- `XSharp/Engine/Entities/Weapons/BusterLemon.cs`
- `XSharp/Engine/Players/BusterProfile.cs`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-code/x1/x1-actor-missile.md`
- `docs/parity/native-code/x1/x1-armored-armadillo.md`

## Open questions

- Static analysis covers the player firing paths, slot updates and common receiver scan. Other receivers can implement their own filters. A lethal overlap can be reconsidered only if another eligible receiver scans before the next shot update.
- Receiver row examples use the normal $86 data bank. No full enumeration of receivers, malformed indices, global reset paths or frame scheduling outside these calls. The purpose of the $1F9D sign test is unresolved.
- No engine, emulator or visual test. XSharp timing and impact positions need a runtime comparison, including its profile, gun-pose and update-order gates.
