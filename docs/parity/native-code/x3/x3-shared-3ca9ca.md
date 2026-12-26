# X3 — Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte

$3C:A9CA (headerless file offset $1E29CA). The shared defeat worker can return with +$03=4. Each such return clears mask 2 of $00C1, writes fixed offsets and fills 33 command bytes. Inclusive iteration reaches $7F:CDC0, also used as the horizontal projectile pointer low byte. On the next visit the attribute merger reads the altered pointer before inspecting +$3B. D stays on the body and DBR=$06 provides the low WRAM mirror.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body | +$3B | 1 | Local defeat state independent of shared offsets +$02/+03. | `3C:A5C8`, `3C:A5EC`, `3C:A62B` |
| Body | +$34 | 1 | Worker result. Bit 7 selects final cleanup. | `3C:A624`, `3C:A626` |
| Body | +$35 | 1 | Final delay after observing a negative task status. | `3F:E25F` |
| Low WRAM | $00C1 | 1 | Mask 2 disabled while hidden, enabled on exit. | `3C:A613`, `3C:A66C` |
| Low WRAM | $1EA2 | 4 | Overwritten offset pair $FA00,$FF80. | `3C:A9CF`, `3C:A9D5` |
| WRAM | $7F:CDA0 | 33 | Release commands. Last address aliases the low byte of the first pointer. | `3C:A619`, `3C:A61D`, `3C:A622` |
| WRAM | $7F:CD92 | 4 | Original horizontal scroll limits copied back to $1E6E/$1E70. | `3C:A641`, `3C:A645`, `3C:A648`, `3C:A64C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:A5CE` | `D4 A5` | `3C` | `3C:A5D4` | `3C:A5CA` | Setup. |
| `3C:A5D0` | `FF A5` | `3C` | `3C:A5FF` | `3C:A5CA` | Delay and worker. |
| `3C:A5D2` | `6F A6` | `3C` | `3C:A66F` | `3C:A5CA` | Release directly. |
| `3C:A5BE` | `DB A9` | `3C` | `3C:A9DB` | `3C:A5BD` | Attribute merge. |
| `3C:A608` | `C9 E1 3F` | encoded | `3F:E1C9` | `3C:A607` | Shared defeat worker. |
| `3C:A617` | `CA A9` | `3C` | `3C:A9CA` | `3C:A616` | Offset reset. |
| `3C:A630` | `E5 D5 04` | encoded | `04:D5E5` | `3C:A62F` | Weighted group. |
| `3C:A636` | `BC 84 00` | encoded | `00:84BC` | `3C:A635` | CPU request. |
| `3C:A63A` | `EF D1 04` | encoded | `04:D1EF` | `3C:A639` | Release player. |
| `3C:A65D` | `4A 80 01` | encoded | `01:804A` | `3C:A65C` | Palette request. |
| `3C:A670` | `28 D9 02` | encoded | `02:D928` | `3C:A66F` | Release ordinary slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:A217

Lethal transition from active body.

```asm
; Source    M   X   Instruction       Interpretation
3C:A217   8   8   LDA #$7F
3C:A219   8   8   STA $1F45
3C:A21C   8   8   STA $1F4F
3C:A21F   8   8   LDA #$04
3C:A221   8   8   STA $01           ; Select defeat for the next enemy visit.
3C:A223   8   8   STZ $02
3C:A225   8   8   STZ $03
3C:A227   8   8   STZ $35
3C:A229   8   8   STZ $3B           ; Clear the local state and shared worker fields.
3C:A22B   8   8   STZ $34
3C:A22D   8   8   RTS
```

### 3C:AA15

Attribute merge return with no vertical pointer.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA15  16  16   SEP #$30          ; The zero-pointer branch reaches SEP with both widths still 16, unlike the successful vertical copy which reaches it in M8/X16.
3C:AA17   8   8   RTS
```

### 3C:A5BD

Defeat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
3C:A5BD   8   8   JSR $A9DB         ; Merge the two drill attributes before the state check.
3C:A5C0   8   8   STZ $1E70         ; Reassert the right camera limit of $1000 by byte writes.
3C:A5C3   8   8   LDA #$10
3C:A5C5   8   8   STA $1E71
3C:A5C8   8   8   LDX $3B
3C:A5CA   8   8   JSR ($A5CE,X)     ; Even offsets 0/2/4 to start, advance or release.
3C:A5CD   8   8   RTS
```

### 3C:A5D4

Begin local defeat.

```asm
; Source    M   X   Instruction       Interpretation
3C:A5D4   8   8   LDA #$01
3C:A5D6   8   8   STA $0A08
3C:A5D9   8   8   STZ $00CB
3C:A5DC   8   8   STZ $00CC
3C:A5DF   8   8   STZ $00CD
3C:A5E2   8   8   LDA $3C
3C:A5E4   8   8   BEQ $3C:A5EA
3C:A5E6   8   8   JSL $04D1EF       ; Release a pending impact restraint only when the owner latch is set.
3C:A5EA   8   8   LDA #$02
3C:A5EC   8   8   STA $3B
3C:A5EE   8   8   LDA #$01
3C:A5F0   8   8   STA $0B
3C:A5F2   8   8   LDA #$1E
3C:A5F4   8   8   STA $39           ; Thirty decrement visits precede the shared worker.
3C:A5F6   8   8   LDA $38
3C:A5F8   8   8   TSB $11           ; Merge saved attributes into the owner.
3C:A5FA   8   8   JSL $02D636
3C:A5FE   8   8   RTS
```

### 3C:A5FF

Local delay.

```asm
; Source    M   X   Instruction       Interpretation
3C:A5FF   8   8   LDA $39
3C:A601   8   8   BEQ $3C:A607      ; The test precedes the decrement so zero is consumed on the next visit.
3C:A603   8   8   DEC $39
3C:A605   8   8   BRA $3C:A5FA
```

### 3C:A607

After the shared worker.

```asm
; Source    M   X   Instruction       Interpretation
3C:A607   8   8   JSL $3FE1C9
3C:A60B   8   8   LDA $03
3C:A60D   8   8   CMP #$04          ; Compare the post-call step against 4 each time.
3C:A60F   8   8   BNE $3C:A624
3C:A611   8   8   LDA #$02
3C:A613   8   8   TRB $00C1         ; Clear bit 1 even if the worker skipped its conditional clear.
3C:A616   8   8   JSR $A9CA         ; Reset offsets on every hidden visit.
3C:A619   8   8   LDX #$20
3C:A61B   8   8   LDA #$01
3C:A61D   8   8   STA $7FCDA0,X     ; Descending byte stores from $7F:CDC0 through $7F:CDA0 inclusive.
3C:A621   8   8   DEX
3C:A622   8   8   BPL $3C:A61B
3C:A624   8   8   LDA $34
3C:A626   8   8   BMI $3C:A629      ; N from the result flag starts local teardown.
3C:A628   8   8   RTS
```

### 3C:A629

Local completion.

```asm
; Source    M   X   Instruction       Interpretation
3C:A629   8   8   LDA #$04
3C:A62B   8   8   STA $3B           ; Select the release entry before issuing requests.
3C:A62D   8   8   LDA #$01
3C:A62F   8   8   JSL $04D5E5       ; Weighted selector group 1.
3C:A633   8   8   LDA #$1F
3C:A635   8   8   JSL $0084BC       ; Request $1F at the CPU boundary.
3C:A639   8   8   JSL $04D1EF       ; Release player control.
3C:A63D   8   8   STZ $0B
3C:A63F   8   8   REP #$20
3C:A641  16   8   LDA $7FCD92       ; Restore both saved limits after the dispatcher rewrote the upper bound.
3C:A645  16   8   STA $1E6E
3C:A648  16   8   LDA $7FCD94
3C:A64C  16   8   STA $1E70
3C:A64F  16   8   SEP #$20
3C:A651   8   8   STZ $0A08
3C:A654   8   8   REP #$10
3C:A656   8  16   LDX #$00A0
3C:A659   8  16   LDY #$001C
3C:A65C   8  16   JSL $01804A       ; X=$00A0 and Y=$001C for the palette request.
3C:A660   8  16   SEP #$10
3C:A662   8   8   LDA #$81
3C:A664   8   8   TRB $1F5F
3C:A667   8   8   STZ $1F2C
3C:A66A   8   8   LDA #$02
3C:A66C   8   8   TSB $00C1         ; Re-enable the previously cleared bit before releasing the slot.
3C:A66F   8   8   JSL $02D928
3C:A673   8   8   RTS
```

### 3C:A9CA

Hidden offsets.

```asm
; Source    M   X   Instruction       Interpretation
3C:A9CA   8   8   REP #$20
3C:A9CC  16   8   LDA #$FA00
3C:A9CF  16   8   STA $1EA2         ; Overwrite horizontal offset regardless of track motion.
3C:A9D2  16   8   LDA #$FF80
3C:A9D5  16   8   STA $1EA4         ; Vertical $FF80 is $0100 above the initial $FE80 word modulo 65536.
3C:A9D8  16   8   SEP #$20          ; Return with A=$FF80 and N set, Z clear, C and V unchanged. X, Y, D and DBR are untouched.
3C:A9DA   8   8   RTS
```

### 3F:E258

Shared exit from the hidden phase.

```asm
; Source    M   X   Instruction       Interpretation
3F:E258   8   8   LDA $0058
3F:E25B   8   8   BPL $3F:E267      ; A nonnegative task status keeps the offset reset and command fill active.
3F:E25D   8   8   LDA #$3C
3F:E25F   8   8   STA $35           ; Negative status arms sixty visits.
3F:E261   8   8   LDA #$04
3F:E263   8   8   STA $02
3F:E265   8   8   STZ $03           ; Clear the hidden step before the local branch can test it again.
3F:E267   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-3fe34a.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `docs/parity/native-code/x3/x3-shared-07afba.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3RoomDefeat.cs`

## Open questions

- Regression. test_x3_hell_crusher.py supplies status 5 followed by $FF to the actual local worker. The 33 descending writes turn $0000 into $0001 or $1318 into $1301. A subsequent hidden visit with owner attribute $27 therefore writes mask value 6 at $0012 or $1312 respectively. This establishes the addressing effect in controlled memory, without establishing the lifetime or meaning of any overwritten value in play.
- The status change stops the fill immediately. After sixty more local visits the two sentinel camera limits return, the slot is freed and mask 2 is set. Only the final $00:84BC request is intercepted for this run. The separately tested task schedule is in test_x3_banks3c_3f.py.
- XSharp. HellCrusher.AdvanceDefeat hides and kills its two referenced drills on the hide signal. OnDeath restores the camera constraints. The CPU repeats the writes and its pointer alias has no direct equivalent in those references. Check scene composition and whether the scratch bytes survive until any later consumer.
