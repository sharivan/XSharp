# X3 — Stage 0D actor $64, fixed mode $12 and the ordinary departure

$03:B6C8 (headerless file offset $01B6C8). After the ordinary landing at $03:B6B9, the window-zero request clears $1F53 bit zero. The fixed owner saves animation $50 and waits for the body to set this bit again. Two counts of 30 have separate effects. The first delays motion. The second delays the player request while the owner is already moving. This also records the shared entrance at $03:B570, file $01B570, and the approach to the checkpoint routine.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed D=$0CC8 | +$02 | 1 | Even offset within mode $12. | `03:B53D`, `03:B570`, `03:B595`, `03:B6B9`, `03:B6D8`, `03:B6F3`, `03:B732` |
| Fixed D=$0CC8 | +$03 | 1 | Secondary substate starts at zero. | `03:B574` |
| Fixed D=$0CC8 | +$05 | 2 | Integer X. The clamp does not replace +4. | `03:B5A9`, `03:B722`, `03:B729` |
| Fixed D=$0CC8 | +$08 | 2 | Integer Y begins at the camera top. | `03:B5AE` |
| Fixed D=$0CC8 | +$1A | 2 | Horizontal velocity, signed 8.8. | `03:B5B0`, `03:B6E5` |
| Fixed D=$0CC8 | +$1C | 2 | Vertical velocity. Positive values reduce Y. | `03:B5B2`, `03:B72E` |
| Fixed D=$0CC8 | +$1E | 2 | Acceleration, 64/256. | `03:B5B7` |
| Fixed D=$0CC8 | +$2B | 1 | Terrain bit two marks the second landing. | `03:B6B0` |
| Fixed D=$0CC8 | +$3C | 1 | 60 on entrance, later 30 twice with different motion policies. | `03:B578`, `03:B590`, `03:B6DE`, `03:B6EC`, `03:B6F9`, `03:B70C` |
| Fixed D=$0CC8 | +$43 | 1 | Next animation for the ordinary text handler. | `03:B6CA` |
| WRAM | +$0000 | 10 | Five work words shared across a burst. They are mutable during the loop. | `03:B5B9`, `03:B5BF`, `03:B5C5`, `03:B5CB`, `03:B5CE` |
| WRAM | +$09DA | 2 | Player action $66 and step eight are both required. | `03:B755`, `03:B75C` |
| WRAM | +$0A41 | 1 | Set $30 on entry and clear $40 on the run and departure. | `03:B57C`, `03:B702`, `03:B74F` |
| WRAM | +$1F53 | 1 | Bit zero becomes the release signal from actor $64. | `03:B6D1` |
| WRAM | +$1F5F | 1 | Bit five set only on an accepted player state in this continuation. | `03:B765` |
| WRAM | +$1FB2 | 1 | Bit six controls the route. Command suppression uses the separate low bits. | `03:B5E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:B542` | `70 B5` | `03` | `03:B570` | `03:B53F` | Entry. |
| `03:B544` | `90 B5` | `03` | `03:B590` | `03:B53F` | Shared wait. |
| `03:B546` | `DB B5` | `03` | `03:B5DB` | `03:B53F` | Second burst and route selection. |
| `03:B54E` | `D1 BA` | `03` | `03:BAD1` | `03:B53F` | Ordinary window. |
| `03:B550` | `D1 B6` | `03` | `03:B6D1` | `03:B53F` | Bit zero set. |
| `03:B552` | `EC B6` | `03` | `03:B6EC` | `03:B53F` | First 30. |
| `03:B554` | `00 B7` | `03` | `03:B700` | `03:B53F` | Second 30 with motion. |
| `03:B556` | `CF A9` | `03` | `03:A9CF` | `03:B53F` | Marker wait. |
| `03:B558` | `41 B7` | `03` | `03:B741` | `03:B53F` | Upward departure. |
| `03:B55A` | `47 B7` | `03` | `03:B747` | `03:B53F` | Checkpoint handoff. |
| `03:B59C` | `00 C4 02` | encoded | `02:C400` | `03:B59B` | Stage program. |
| `03:B5D4` | `FB D6 04` | encoded | `04:D6FB` | `03:B5D3` | Effect attempt. |
| `03:B5DE` | `B9 B5 03` | encoded | `03:B5B9` | `03:B5DD` | Second burst. |
| `03:B5EB` | `37 BB` | `03` | `03:BB37` | `03:B5EA` | Assembly family. |
| `03:B5EE` | `9D BA` | `03` | `03:BA9D` | `03:B5ED` | Descriptor setup. |
| `03:B5F7` | `04 BB` | `03` | `03:BB04` | `03:B5F6` | Initial drop. |
| `03:B6A6` | `F8 D6 02` | encoded | `02:D6F8` | `03:B6A5` | Motion. |
| `03:B6AA` | `F6 BA` | `03` | `03:BAF6` | `03:B6A9` | Downward limit. |
| `03:B6AD` | `F7 C0 04` | encoded | `04:C0F7` | `03:B6AC` | Floor contact. |
| `03:B6B7` | `11 BB` | `03` | `03:BB11` | `03:B6B6` | Presentation. |
| `03:B6CF` | `04 BB` | `03` | `03:BB04` | `03:B6CE` | Window pose. |
| `03:B6EA` | `11 BB` | `03` | `03:BB11` | `03:B6E9` | Presentation. |
| `03:B6F1` | `11 BB` | `03` | `03:BB11` | `03:B6F0` | Presentation. |
| `03:B6FE` | `04 BB` | `03` | `03:BB04` | `03:B6FD` | Run pose. |
| `03:B716` | `4B D2 04` | encoded | `04:D24B` | `03:B715` | Player target. |
| `03:B71C` | `F3 D7 02` | encoded | `02:D7F3` | `03:B71B` | Horizontal step. |
| `03:B727` | `11 BB` | `03` | `03:BB11` | `03:B726` | Continue. |
| `03:B739` | `2B 80 01` | encoded | `01:802B` | `03:B738` | CPU request. |
| `03:B73F` | `04 BB` | `03` | `03:BB04` | `03:B73E` | Departure pose. |
| `03:B742` | `4D B7` | `03` | `03:B74D` | `03:B741` | First guard site. |
| `03:B745` | `EE A9` | `03` | `03:A9EE` | `03:B744` | Upward step. |
| `03:B748` | `4D B7` | `03` | `03:B74D` | `03:B747` | Second guard site. |
| `03:B74B` | `67 B8` | `03` | `03:B867` | `03:B74A` | Checkpoint dispatcher. |
| `03:B769` | `D6 D2 04` | encoded | `04:D2D6` | `03:B768` | Player request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B53D

Reuse the fixed-owner dispatch to resolve the entrance and ordinary exit words.

```asm
; Source    M   X   Instruction       Interpretation
03:B53D   8   8   LDX $02           ; D=$0CC8 and DBR=$06, M8/X8. Mode $12 arrived via $3F:EE05 after stage 0D type-one $30 parameter four.
03:B53F   8   8   JMP ($B542,X)     ; PB=$03. Existing x3-shared-03bb11 covers offsets $06 and $08 and the selection of $0A.
```

### 03:B570

Offset zero, the first fixed pass after publication by the body.

```asm
; Source    M   X   Instruction       Interpretation
03:B570   8   8   INC $02           ; Advance two. The body stored its address at $0CD4, now +$0C.
03:B572   8   8   INC $02
03:B574   8   8   STZ $03           ; Clear the secondary substate used later at $B867.
03:B576   8   8   LDA #$3C
03:B578   8   8   STA $3C           ; 60 visits before opening the approach.
03:B57A   8   8   LDA #$30
03:B57C   8   8   TSB $0A41         ; OR in $30, preserving unrelated bits. The existing $B57F branch delivers command $31 or $22 for $1FB2 bit 6 clear or set.
```

### 03:B590

Offset two waits on DEC/Z.

```asm
; Source    M   X   Instruction       Interpretation
03:B590   8   8   DEC $3C           ; Zero on entry would wrap to 255.
03:B592   8   8   BEQ $03:B595      ; The transition occurs on decrement to zero.
03:B594   8   8   RTL
```

### 03:B595

On expiration apply program one before the first group of effects.

```asm
; Source    M   X   Instruction       Interpretation
03:B595   8   8   INC $02
03:B597   8   8   INC $02
03:B599   8   8   LDA #$01
03:B59B   8   8   JSL $02C400       ; Use the zero-origin stage map program entry.
03:B59F   8   8   LDA #$01
03:B5A1   8   8   TSB $1F5D         ; Set bit zero without clearing other requests.
03:B5A4   8   8   REP #$20
03:B5A6  16   8   LDA #$0A70
03:B5A9  16   8   STA $05           ; Fixed integer X=2672, independent of body X.
03:B5AB  16   8   LDA $1E60
03:B5AE  16   8   STA $08           ; Integer Y starts at the foreground top.
03:B5B0  16   8   STZ $1A           ; Clear both 8.8 velocities.
03:B5B2  16   8   STZ $1C
03:B5B4  16   8   LDA #$0040
03:B5B7  16   8   STA $1E           ; Set acceleration to $0040 and fall through into the first burst.
```

### 03:B5B9

Set up five work words once, then call the effect helper 16 times.

```asm
; Source    M   X   Instruction       Interpretation
03:B5B9  16   8   STZ $0000         ; M16/X8 both on fall-through and on the long call from offset four.
03:B5BC  16   8   LDA #$FFF0
03:B5BF  16   8   STA $0002         ; First two words are zero and -16.
03:B5C2  16   8   LDA #$001F
03:B5C5  16   8   STA $0004
03:B5C8  16   8   LDA #$003F
03:B5CB  16   8   STA $0006         ; Next two are 31 and 63. The callee can overwrite work values between calls.
03:B5CE  16   8   STZ $0008         ; Zero mask. Each call reaches the effect request in the isolated scene.
03:B5D1  16   8   LDY #$10          ; Eight-bit count, no loop counter in WRAM.
03:B5D3  16   8   JSL $04D6FB
03:B5D7  16   8   DEY
03:B5D8  16   8   BNE $03:B5D3      ; DEY controls the back edge. Count calls separately from allocations.
03:B5DA  16   8   RTL               ; Return directly on the first burst and back to $B5E1 on the second.
```

### 03:B5DB

Offset four repeats the burst and tests the current branch bit.

```asm
; Source    M   X   Instruction       Interpretation
03:B5DB   8   8   REP #$20
03:B5DD  16   8   JSL $03B5B9       ; A second 16 calls on a later visit.
03:B5E1  16   8   SEP #$20
03:B5E3   8   8   LDA $1FB2
03:B5E6   8   8   BIT #$40          ; The fixed actor rereads bit 6 independently of $3F:EE12 and the command selection.
03:B5E8   8   8   BNE $03:B5F9
03:B5EA   8   8   JSR $BB37         ; Ordinary path installs family $4A.
03:B5ED   8   8   JSR $BA9D         ; Install the shared player-shaped descriptor and advance +2 to six.
03:B5F0   8   8   LDA #$40
03:B5F2   8   8   TSB $11           ; Set facing bit 6.
03:B5F4   8   8   LDA #$57
03:B5F6   8   8   JMP $BB04         ; Select $57. The subsequent floor and marker path through $B625 and $B645 is in x3-shared-03bb11.
```

### 03:B6A5

Offset $0A. The return from the ordinary swing tests the floor after moving.

```asm
; Source    M   X   Instruction       Interpretation
03:B6A5   8   8   JSL $02D6F8       ; Apply the accelerated step before limiting the downward speed this time.
03:B6A9   8   8   JSR $BAF6         ; Clamp near the native value $FA80. The first drop at $B625 calls the clamp before moving.
03:B6AC   8   8   JSL $04C0F7       ; Update terrain contact.
03:B6B0   8   8   LDA $2B
03:B6B2   8   8   BIT #$04
03:B6B4   8   8   BNE $03:B6B9      ; Test Z from BIT #4. Without a floor hit, tick and submit the existing animation.
03:B6B6   8   8   JMP $BB11
```

### 03:B6B9

Select offset $0C before posting the dialogue.

```asm
; Source    M   X   Instruction       Interpretation
03:B6B9   8   8   INC $02           ; Continue through $B6BD..$B6C5 in x3-shared-03afba. Message zero and a clear of bit zero at $1F53 precede $B6C8.
03:B6BB   8   8   INC $02
```

### 03:B6C8

Remember the pose that follows this window.

```asm
; Source    M   X   Instruction       Interpretation
03:B6C8   8   8   LDA #$50
03:B6CA   8   8   STA $43           ; $03:BAEE consumes the saved $50 once the window sign latch clears.
03:B6CC   8   8   LDA #$87
03:B6CE   8   8   JMP $BB04         ; Start $87 now. A window factory failure does not roll the state back.
```

### 03:B6D1

Offset $0E polls the body signal.

```asm
; Source    M   X   Instruction       Interpretation
03:B6D1   8   8   LDA $1F53
03:B6D4   8   8   BIT #$01          ; A zero bit holds. The other branch at $B83B has the opposite polarity.
03:B6D6   8   8   BEQ $03:B6E9
03:B6D8   8   8   INC $02           ; Advance to $10 when bit zero is set by the body.
03:B6DA   8   8   INC $02
03:B6DC   8   8   LDA #$1E
03:B6DE   8   8   STA $3C           ; First wait of 30.
03:B6E0   8   8   REP #$20
03:B6E2  16   8   LDA #$0178
03:B6E5  16   8   STA $1A           ; Velocity +376/256. No integration here.
03:B6E7  16   8   SEP #$20
03:B6E9   8   8   JMP $BB11         ; Presentation continues on both paths.
```

### 03:B6EC

Offset $10 delays horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
03:B6EC   8   8   DEC $3C           ; Only the timer and presentation advance.
03:B6EE   8   8   BEQ $03:B6F3
03:B6F0   8   8   JMP $BB11
```

### 03:B6F3

On expiry select move state $12 and delay the player request.

```asm
; Source    M   X   Instruction       Interpretation
03:B6F3   8   8   INC $02
03:B6F5   8   8   INC $02
03:B6F7   8   8   LDA #$1E
03:B6F9   8   8   STA $3C           ; Second wait of 30.
03:B6FB   8   8   LDA #$5C
03:B6FD   8   8   JMP $BB04         ; Select $5C before the first horizontal step.
```

### 03:B700

Offset $12 checks the second wait and integrates X on the same visit.

```asm
; Source    M   X   Instruction       Interpretation
03:B700   8   8   LDA #$40
03:B702   8   8   TRB $0A41         ; Clear bit 6 from both player bytes on every visit.
03:B705   8   8   TRB $09E9
03:B708   8   8   LDA $3C
03:B70A   8   8   BEQ $03:B719      ; A previously exhausted timer bypasses DEC, so the call cannot repeat.
03:B70C   8   8   DEC $3C
03:B70E   8   8   BNE $03:B719      ; Issue the request only on the one-to-zero transition.
03:B710   8   8   REP #$20
03:B712  16   8   LDA #$0A70
03:B715  16   8   JSL $04D24B       ; Request player X=2672 if permitted. Do not await acceptance.
03:B719  16   8   REP #$20
03:B71B  16   8   JSL $02D7F3       ; Add signed 8.8 speed to the 16.8 position.
03:B71F  16   8   LDA #$0A70
03:B722  16   8   CMP $05           ; 16-bit comparison against the new integer X.
03:B724  16   8   BMI $03:B729      ; N of 2672 minus X modulo 65536. Equality still takes the presentation path.
03:B726  16   8   JMP $BB11         ; The callee normalizes widths. Entry here is M16/X8.
```

### 03:B729

Clamp only the integer coordinate and select departure.

```asm
; Source    M   X   Instruction       Interpretation
03:B729  16   8   STA $05           ; The fractional byte at +4 survives.
03:B72B  16   8   LDA #$0AA6
03:B72E  16   8   STA $1C           ; Store native upward speed $0AA6.
03:B730  16   8   SEP #$20
03:B732   8   8   INC $02
03:B734   8   8   INC $02
03:B736   8   8   LDA #$11
03:B738   8   8   JSL $01802B       ; Send CPU request $11 before the animation selection.
03:B73C   8   8   LDA #$7F
03:B73E   8   8   JMP $BB04         ; Select $7F. Offset $14 then shares the $A9CF marker handler.
```

### 03:B741

Offset $16 checks the player before an upward step.

```asm
; Source    M   X   Instruction       Interpretation
03:B741   8   8   JSR $B74D         ; Conditional player request on every such visit.
03:B744   8   8   JMP $A9EE         ; Shared $A9EE moves first and tests the previous visibility byte before asking for a new one.
```

### 03:B747

Offset $18 checks the player once more then enters the checkpoint dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:B747   8   8   JSR $B74D         ; Reuse the local guard.
03:B74A   8   8   JMP $B867         ; Unlike offset $2C of the alternate route, this jumps directly into $B867.
```

### 03:B74D

Guard the last player request by both action bytes.

```asm
; Source    M   X   Instruction       Interpretation
03:B74D   8   8   LDA #$40
03:B74F   8   8   TRB $0A41         ; Clear the same two bit-six flags as in $B700, even on rejection.
03:B752   8   8   TRB $09E9
03:B755   8   8   LDA $09DA
03:B758   8   8   CMP #$66          ; First require action $66.
03:B75A   8   8   BNE $03:B76C
03:B75C   8   8   LDA $09DB
03:B75F   8   8   CMP #$08          ; Then require substate eight. A player still approaching the target does not qualify.
03:B761   8   8   BNE $03:B76C
03:B763   8   8   LDA #$20
03:B765   8   8   TSB $1F5F         ; Preserve all bits except for setting bit five.
03:B768   8   8   JSL $04D2D6       ; Request $B4 through $04:D2D6. No local one-shot guard besides the player state.
03:B76C   8   8   RTS               ; Short return to either departure path.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-30.md`
- `docs/parity/native-code/x3/x3-actor-64.md`
- `docs/parity/native-code/x3/x3-shared-0084bc.md`
- `docs/parity/native-code/x3/x3-shared-03ba9d.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-03afba.md`
- `docs/parity/native-code/x3/x3-shared-03aef9.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Players/X3SaberMeleeControl.cs`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- Regression. test_x3_final_intervention checks the no-retry branch with all 15 body slots occupied. The short scene admits trigger 19, then supplies the last visit of the actor countdown. Relative to the $3F:EE05 pass, the first and second bursts are 61 and 62, first landing 99, blade 106, six writes clearing bit one 115 through 120, second jump 143 and window-zero request 184 at (2611,1687). The first clear is seen by the body in that same pass.
- In the isolated motion check, initial X is 2611 + 200/256. Starting from first motion, the player target posts at 30 and the clamp at 42 retains fraction 120. Holding $66/$08 without ticking the player gives repeated $B4 requests. The full actor pass below has different player state at the guard.
- Optional --complete measures the longer approach from X=2032 and Y=1695 with horizontal camera limits 1904 and 2560. Bit zero of $1FB2 suppresses command port work. The two text tasks receive mapped bit seven during their grants. The player stops at X=2778 for a target of 2779. Both branches share the same CPU history through 1343. The ordinary route sets the fixed owner on 1344 and posts window zero at 1528. The 599 text grants end at 2226. The body enters its two timers on 2261 and 2441, sets bit zero on 2682 and the earlier fixed pass first sees it on 2683.
- In this longer control the second player request is written and consumed at 2743. The hold guard never sends $B4 before reaching $B867 on 2783 because the player is still walking at $66/$06. The last position before checkpoint work is X=2722. These are CPU visits with supplied task readiness and trigger admission, not measured screen frames.
- XSharp. The stage 13 archive check in test_x3_bank03_successors preserves trigger 19 at (1920,1728) without an entity at the same position. The native type-one branch waits for X=2032 and posts a player request even if the body search fails. The reviewed LevelEntityLoader and enemy roster alone do not reproduce this dependency. Verify the fixed-slot timing separately from the player saber implementation.
