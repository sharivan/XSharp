# X3 — Cap Sigma ground volley and projectile capacity

$05:95EC (headerless file offset $0295EC). Ground action two. Actor $5E, DBR=$06, D on Cap ($0D18 here), M/X=8. The feedback step runs after each allocator attempt even when the pool is full. The count goes negative on the sixth successful reservation. A miss therefore costs another marker period. The camera and stage geometry do not move the body through the apparent step after the terrain call.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cap (D) | +$02..03 | 2 | Action and byte offset into its inner table. | `05:9520`, `05:95C2`, `05:95E4`, `05:9609` |
| Cap (D) | +$0F | 1 | Marker flags. Bit 6 requests a launch. Bit 7 selects the next step. | `05:95DC`, `05:95F3` |
| Cap (D) | +$29..2A | 2 | Point-probe offsets. X is signed 16 pixels, Y is zero. | `05:9848`, `05:984A` |
| Cap (D) | +$36 | 1 | Pending action consumed after the next idle interval. | `05:95FD`, `05:9607` |
| Cap (D) | +$3A | 1 | Last pattern to offer. Spent only on allocation success. | `05:95CF`, `05:95F7`, `05:988F`, `05:9894` |
| Projectile (X) | +$37 | 1 | Child launch pattern, written before the parent decrement. | `05:9891` |
| Long WRAM | $7F:CD91 | 1 | Linked-path marker. Zero selects the jump after the last launch. | `05:95FF` |
| Cap Sigma D | +$05 | 1 | Low byte only in the excluded fallthrough. Neither selected direction changes this field at $05:983A. | `05:9858`, `05:985A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:958C` | `94 95` | `05` | `05:9594` | `05:9522` | Idle. The first visit sets 60, then consumes one immediately. |
| `05:958E` | `C2 95` | `05` | `05:95C2` | `05:9522` | Six successful subtype two reservations. |
| `05:9590` | `19 96` | `05` | `05:9619` | `05:9522` | Jump with a distance-gated airborne attack. |
| `05:9592` | `FF 96` | `05` | `05:96FF` | `05:9522` | Low-HP marker for the linked part. |
| `05:95C7` | `CD 95` | `05` | `05:95CD` | `05:95C4` | Initialize the pattern counter and script. |
| `05:95C9` | `DC 95` | `05` | `05:95DC` | `05:95C4` | Wait for flag $40. |
| `05:95CB` | `F3 95` | `05` | `05:95F3` | `05:95C4` | Wait for a negative marker. |
| `05:95D8` | `67 B9 04` | encoded | `04:B967` | `05:95D7` | Load script 6. |
| `05:95E7` | `3A 98` | `05` | `05:983A` | `05:95E6` | Sample terrain. |
| `05:95EA` | `7F 98` | `05` | `05:987F` | `05:95E9` | Try the ground launch. |
| `05:95EF` | `00 80 01` | encoded | `01:8000` | `05:95EE` | Feedback even on failure. |
| `05:9610` | `67 B9 04` | encoded | `04:B967` | `05:960F` | Restore script zero. |
| `05:984E` | `4F BE 04` | encoded | `04:BE4F` | `05:984D` | Point collision at the offset. |
| `05:9882` | `DE D8 02` | encoded | `02:D8DE` | `05:9881` | Request one projectile slot. |
| `05:9888` | `99 98` | `05` | `05:9899` | `05:9887` | Copy owner, position and common fields. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:9520

Select an even action offset after the common flash tick.

```asm
; Source    M   X   Instruction       Interpretation
05:9520   8   8   LDX $02
05:9522   8   8   JSR ($958C,X)     ; The selected action returns to $05:9525 before the weapon scan. Script advance comes last.
```

### 05:95C2

Jump by ground substate.

```asm
; Source    M   X   Instruction       Interpretation
05:95C2   8   8   LDX $03
05:95C4   8   8   JMP ($95C7,X)     ; A short jump uses the action caller's return address. Indexes 0, 2 and 4 are byte positions.
```

### 05:95CD

Start script six.

```asm
; Source    M   X   Instruction       Interpretation
05:95CD   8   8   LDA #$05          ; Initial pattern 5. Zero is also a valid launch pattern.
05:95CF   8   8   STA $3A
05:95D1   8   8   LDA #$02
05:95D3   8   8   STA $03           ; The next actor pass waits on flag $40.
05:95D5   8   8   LDA #$06
05:95D7   8   8   JSL $04B967       ; Use script group $B1. The observed cursor after the first visit is $C94C.
05:95DB   8   8   RTS
```

### 05:95DC

Latch the marker before the allocation.

```asm
; Source    M   X   Instruction       Interpretation
05:95DC   8   8   LDA $0F
05:95DE   8   8   BIT #$40          ; Wait on the marker from the preceding script step.
05:95E0   8   8   BEQ $05:95F2
05:95E2   8   8   LDA #$04
05:95E4   8   8   STA $03           ; Enter step four for both outcomes. Releasing a slot immediately does not cause an immediate retry.
05:95E6   8   8   JSR $983A         ; Sample terrain. The pull instruction in the helper controls the branch after BIT.
05:95E9   8   8   JSR $987F         ; Subtype two, owner in D. See x3-pool-f8d8-2c for common initialization.
05:95EC   8   8   LDA #$01          ; Always issue command $01 after this attempt. No sound data is needed.
05:95EE   8   8   JSL $018000
05:95F2   8   8   RTS               ; Return to the queue call in byte widths.
```

### 05:95F3

Wait for bit 7. When the counter is negative, choose the next action.

```asm
; Source    M   X   Instruction       Interpretation
05:95F3   8   8   LDA $0F
05:95F5   8   8   BPL $05:9613      ; No change during a nonnegative marker.
05:95F7   8   8   LDA $3A
05:95F9   8   8   BPL $05:9614      ; A nonnegative counter selects another marker wait, including after an allocation failure.
05:95FB   8   8   LDA #$02
05:95FD   8   8   STA $36
05:95FF   8   8   LDA $7FCD91       ; Read the long shield-path byte. The opening zeroes it at $05:94A0.
05:9603   8   8   BNE $05:9609      ; If the path is still active, preserve action 2 as the next request.
05:9605   8   8   LDA #$04
05:9607   8   8   STA $36           ; Otherwise request the jump.
05:9609   8   8   STZ $02           ; Both outcomes return to idle instead of entering the requested action immediately.
05:960B   8   8   STZ $03
05:960D   8   8   LDA #$00
05:960F   8   8   JSL $04B967
05:9613   8   8   RTS
```

### 05:9614

Return to the marker wait without restarting script six.

```asm
; Source    M   X   Instruction       Interpretation
05:9614   8   8   LDA #$02
05:9616   8   8   STA $03           ; Restore step two only. The script pointer and opportunity counter are independent.
05:9618   8   8   RTS
```

### 05:983A

The signed two-pixel candidate cannot be zero on the observed call path.

```asm
; Source    M   X   Instruction       Interpretation
05:983A   8   8   LDX #$FE          ; Default X=$FE and probe offset Y=$F0.
05:983C   8   8   LDY #$F0
05:983E   8   8   LDA $11
05:9840   8   8   BIT #$40
05:9842   8   8   BEQ $05:9848
05:9844   8   8   LDX #$02          ; Facing bit 6 instead selects +2 and +16.
05:9846   8   8   LDY #$10
05:9848   8   8   STY $29           ; Write the horizontal point offset. STZ +$2A sets vertical offset zero.
05:984A   8   8   STZ $2A
05:984C   8   8   PHX               ; Preserve the proposed two-pixel step across the query.
05:984D   8   8   JSL $04BE4F
05:9851   8   8   BIT #$03          ; BIT tests the two low bits returned by the terrain helper.
05:9853   8   8   PLX               ; PLX replaces N and Z. Neither saved byte is zero.
05:9854   8   8   BNE $05:985C      ; BNE returns on both normal paths. Only the artificial X=0 control below reaches the intervening bytes.
```

### 05:9856

Static fallthrough $05:9856 (headerless file $029856), excluded by both known choices at $983A. M8/X8 and D at the boss. Only the optional zero-X control reaches this path.

```asm
; Source    M   X   Instruction       Interpretation
05:9856   8   8   TXA               ; Z must still be set from PLX. With the reviewed widths, X and the low byte of A after TXA are zero.
05:9857   8   8   CLC               ; Clear carry before reading the low X coordinate byte.
05:9858   8   8   ADC $05           ; Binary addition leaves the old low coordinate in A and sets N and Z from that byte.
05:985A   8   8   STZ $05           ; STZ clears only the coordinate low byte. It does not store the sum or change flags. The high byte survives.
```

### 05:985C

Return with X equal to the saved candidate.

```asm
; Source    M   X   Instruction       Interpretation
05:985C   8   8   RTS               ; On the real path A retains the terrain result. The artificial fallthrough retains the previous low coordinate in A.
```

### 05:987F

Read the pattern before decrementing only on success.

```asm
; Source    M   X   Instruction       Interpretation
05:987F   8   8   REP #$10
05:9881   8  16   JSL $02D8DE       ; X is 16-bit for the eight-slot word scan at $1318..14D8.
05:9885   8  16   BNE $05:9896      ; On failure A=1, Z clear. Go straight to SEP without updating +$3A.
05:9887   8  16   JSR $9899
05:988A   8  16   LDA #$02
05:988C   8  16   STA $000B,X       ; ID $2C subtype 2 for the grounded volley.
05:988F   8  16   LDA $3A
05:9891   8  16   STA $0037,X       ; Copy values 5..0 to child +$37 before DEC.
05:9894   8  16   DEC $3A           ; Only the successful allocation can underflow the counter.
05:9896   8  16   SEP #$30
05:9898   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0593d1.md`
- `docs/parity/native-code/x3/x3-shared-05979c.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-2c.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/CapSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`

## Open questions

- Regression. test_x3_cap_attacks.py keeps the shield allocated by the existing opening until the first combat walk. Action 2 begins on visit 60. Step zero runs on 61. Markers produce attempts at 72, 101, 130, 159, 188 and 217, then return to idle on 229 with +$36=4. The same actor calls the next volley on the visit after 548.
- Capacity controls start the actor directly at action 2. An empty pool gives attempts at 12 through 157, 29 visits apart, and exits on 169. Reserve all eight words through visit 12 and free them on 13. The first success is 41, the sixth 186 and exit 198. With no release, all seven opportunities through 198 fail and +$3A stays 5. No projectile walker runs in these synthetic reservations.
- The active-path branch uses a supplied $7F:CD91=1. The shield trajectories tested here both end earlier than the next ground volley ends. A normal route reaching this branch remains open.
- XSharp. The reviewed CapSigma derives from Boss without an attack selector. A future controller needs a successful-reservation counter, distinct from a fire marker and from the independent projectile pass. The inherited damage policy does not establish either clock. No live engine boss, audio or PPU timing was measured.
- test_x3_cap_step_control.py finds only $05:95E6 as a candidate direct JSR/JMP to $05:983A..985B in the local ROM bank. No JSL/JML signature targets this interval in either $05 or $85. The sole matching short or long relative branch in the bank is $05:9842 to $9848. These byte checks cannot exclude computed transfers, copied code or external entries.
- Every possible +$11 byte gives X=$FE or $02 before PHX. At $05:9853 in the $95DC marker path, S=$01FC with the saved byte above it and $95E8 at $01FE. Clear and $3B terrain results differ in Z at BIT. After PLX the zero flag is always clear, S returns to $01FF at the $95E9 allocator boundary and neither coordinate byte has been written.
- The optional --counterfactual control supplies X=0 immediately before the real PHX at $05:984C. For X coordinate $07D1 it reaches $9856 and leaves $0700 in memory and $D1 in A. No known entry from $05:983A produces this state. The fallthrough is excluded from the ordinary test ledger and gives no basis for a movement correction in XSharp.
