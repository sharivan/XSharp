# X1 — Bosspider preparation, script clock and unsnapped return

X1 USA v1.0, $82:DE86 at headerless file offset $015E86. Battle offset eight has two ways to advance the same script clock. A Y step below the threshold keeps the preparation countdown intact. A nonlaunch visit at the threshold consumes it. Selecting a launch or entering bridge generation skips the clock entirely. This joins the launch path in x1-bosspider to the route in x1-service-82e0ef and follows its return through offsets $10 and $0C. Stage $09 event 116 selects the opening animation at t348 without changing the interaction byte. The next 24 calls accept damage. Without a hit, retreat starts at t373, crosses Y=224 and preserves the new Y=223 through the next lane selection.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 3 | Primary offset, secondary offset, resume offset. | `82:DB76`, `82:DBE8`, `82:DC65`, `82:DE49` |
| Actor direct page | +$07 | 3 | Fraction followed by integer Y. Only the integer is tested. | `82:DC56`, `82:DE1F`, `82:DF34`, `82:DF44` |
| Actor direct page | +$0D | 1 | Skip the next eligible threshold draw. | `82:DBDD`, `82:DE37`, `82:DE53`, `82:DE61` |
| Actor direct page | +$0F | 1 | Script marker. Bit seven on the final row. | `82:DF4F` |
| Actor direct page | +$12 | 1 | Presentation offset four. | `82:DBB9` |
| Actor direct page | +$13 | 3 | Script countdown then cursor in bank $AF. | `82:DC21`, `82:DE88`, `82:DF4A`, `82:DF7A` |
| Actor direct page | +$16 | 1 | Type $63 selects group $9F. | `82:DBAB`, `82:DC21` |
| Actor direct page | +$1C | 2 | Upward-positive 8.8 vertical velocity. | `82:DBC9`, `82:DE5A`, `82:DDEE` |
| Actor direct page | +$1E | 2 | Low byte gates the launch, high byte latches the decision. | `82:DD2E`, `82:DE2F`, `82:DE33`, `82:DE51`, `82:DE65` |
| Actor direct page | +$27 | 1 | Health plus update flag. | `82:DC09`, `82:DC14` |
| Actor direct page | +$28 | 1 | Interaction selector. | `82:DBAF`, `82:DF65`, `82:DF72` |
| Actor direct page | +$35 | 1 | Shared counter. Entry 60, intro movement 16, preparation 48, launch 32, exposure 24. | `82:DB99`, `82:DC2F`, `82:DC4F`, `82:DE4D`, `82:DDE7` |
| Actor direct page | +$3F | 1 | Nonzero suppresses the $0A interaction selector. | `82:DBD9`, `82:DF5F` |
| Low WRAM | $0B9C | 1 | Fill uses bit zero. | `82:DC03` |
| Low WRAM | $1F0E | 2 | Boss slot address. | `82:DBF7` |
| Low WRAM | $1F26 | 1 | Gate for two command requests and the initial submission. | `82:DB9B`, `82:DC31` |
| Group $9F at $AF:E52D | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:E545. Initial duration 4, marker $00 and image $00. | `82:DC21`, `82:DF55`, `82:DDE1` |
| Group $9F at $AF:E52D | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:E553. Initial duration 10, marker $00 and image $11. | `82:DC21`, `82:DF55`, `82:DDE1` |
| Group $9F at $AF:E52D | +$0012 | 2 | Selector $09. Add the word to the group base for $AF:E5B1. Initial duration 8, marker $00 and image $15. | `82:DC21`, `82:DF55`, `82:DDE1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:DB7B` | `83 DB` | `82` | `82:DB83` | `82:DB78` | Offset $00. Setup. |
| `82:DB7D` | `E8 DB` | `82` | `82:DBE8` | `82:DB78` | Offset $02. Introduction. |
| `82:DB7F` | `63 DC` | `82` | `82:DC63` | `82:DB78` | Offset $04. Battle. |
| `82:DB81` | `7F DF` | `82` | `82:DF7F` | `82:DB78` | Offset $06. Defeat. |
| `82:DBEE` | `F4 DB` | `82` | `82:DBF4` | `82:DBEA` | Offset $00. Register. |
| `82:DBF0` | `03 DC` | `82` | `82:DC03` | `82:DBEA` | Offset $02. Fill. |
| `82:DBF2` | `41 DC` | `82` | `82:DC41` | `82:DBEA` | Offset $04. Entry movement. |
| `82:DCD8` | `EA DC` | `82` | `82:DCEA` | `82:DC65` | Offset $00. Lane setup. |
| `82:DCDA` | `31 DD` | `82` | `82:DD31` | `82:DC65` | Offset $02. Bridge generation. |
| `82:DCDC` | `B8 DD` | `82` | `82:DDB8` | `82:DC65` | Offset $04. Descent. |
| `82:DCDE` | `FE DD` | `82` | `82:DDFE` | `82:DC65` | Offset $06. Traverse. |
| `82:DCE0` | `1D DE` | `82` | `82:DE1D` | `82:DC65` | Offset $08. Threshold and wait. |
| `82:DCE2` | `8D DE` | `82` | `82:DE8D` | `82:DC65` | Offset $0A. Launch. |
| `82:DCE4` | `32 DF` | `82` | `82:DF32` | `82:DC65` | Offset $0C. Retreat. |
| `82:DCE6` | `AA DD` | `82` | `82:DDAA` | `82:DC65` | Offset $0E. Preview. |
| `82:DCE8` | `4F DF` | `82` | `82:DF4F` | `82:DC65` | Offset $10. Exposure. |
| `82:DB88` | `D3 AA 84` | encoded | `84:AAD3` | `82:DB87` | Gate. |
| `82:DB8E` | `98 83 82` | encoded | `82:8398` | `82:DB8D` | Retire. |
| `82:DB92` | `E6 9F 84` | encoded | `84:9FE6` | `82:DB91` | Player hold. |
| `82:DBA3` | `A2 87 80` | encoded | `80:87A2` | `82:DBA2` | CPU request. |
| `82:DBAC` | `7D 82 82` | encoded | `82:827D` | `82:DBAB` | Common setup. |
| `82:DC19` | `CD 88 80` | encoded | `80:88CD` | `82:DC18` | Fill request. |
| `82:DC22` | `07 8F 84` | encoded | `84:8F07` | `82:DC21` | Closed script. |
| `82:DC26` | `FE 9F 84` | encoded | `84:9FFE` | `82:DC25` | Release. |
| `82:DC39` | `A2 87 80` | encoded | `80:87A2` | `82:DC38` | CPU request. |
| `82:DC3D` | `B4 80 82` | encoded | `82:80B4` | `82:DC3C` | Submit. |
| `82:DC57` | `5D 82 82` | encoded | `82:825D` | `82:DC56` | Move. |
| `82:DC5B` | `EA 8E 84` | encoded | `84:8EEA` | `82:DC5A` | Advance. |
| `82:DC5F` | `B4 80 82` | encoded | `82:80B4` | `82:DC5E` | Submit. |
| `82:DE27` | `5D 82 82` | encoded | `82:825D` | `82:DE26` | Move. |
| `82:DE2B` | `86 DE` | `82` | `82:DE86` | `82:DE2A` | Common tick. |
| `82:DE3C` | `86 90 84` | encoded | `84:9086` | `82:DE3B` | Random draw. |
| `82:DE70` | `07 8F 84` | encoded | `84:8F07` | `82:DE6F` | Reset. |
| `82:DE89` | `EA 8E 84` | encoded | `84:8EEA` | `82:DE88` | Advance. |
| `82:DF45` | `5D 82 82` | encoded | `82:825D` | `82:DF44` | Move. |
| `82:DF4B` | `EA 8E 84` | encoded | `84:8EEA` | `82:DF4A` | Advance. |
| `82:DDE2` | `07 8F 84` | encoded | `84:8F07` | `82:DDE1` | Opening script. |
| `82:DF56` | `07 8F 84` | encoded | `84:8F07` | `82:DF55` | Exposed script. |
| `82:DF77` | `07 8F 84` | encoded | `84:8F07` | `82:DF76` | Closed script. |
| `82:DF7B` | `EA 8E 84` | encoded | `84:8EEA` | `82:DF7A` | Advance. |
| `82:DBC2` | `52 D6` | `86` | `86:D652` | `82:DBC1` | Boss collision descriptor. |
| `AF:A1DD` | `2D E5 AF` | encoded | `AF:E52D` | `82:DC21` | Group $9F. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:DB76

Primary dispatch from x1-bosspider. D on the $63 slot, DBR $86, binary arithmetic, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
82:DB76   8   8   LDX $01
82:DB78   8   8   JMP ($DB7B,X)     ; Offsets are byte positions in the bank-$82 table.
```

### 82:DB83

First visit only.

```asm
; Source    M   X   Instruction       Interpretation
82:DB83   8   8   LDA $02
82:DB85   8   8   BNE $82:DBA6      ; Once +$02 is nonzero, resume the countdown.
82:DB87   8   8   JSL $84AAD3       ; The zero result admits initialization.
82:DB8B   8   8   BEQ $82:DB91
82:DB8D   8   8   JML $828398       ; On rejection free the actor.
```

### 82:DB91

The entry visit consumes one of the 60 counts.

```asm
; Source    M   X   Instruction       Interpretation
82:DB91   8   8   JSL $849FE6       ; Place the player in action $1E.
82:DB95   8   8   INC $02
82:DB97   8   8   LDA #$3C          ; Initialize the gate.
82:DB99   8   8   STA $35
82:DB9B   8   8   LDA $1F26
82:DB9E   8   8   BEQ $82:DBA6      ; The mode byte controls a CPU command only.
82:DBA0   8   8   LDA #$23
82:DBA2   8   8   JSL $8087A2
82:DBA6   8   8   DEC $35           ; Enter ordinary actor setup on decrement to zero.
82:DBA8   8   8   BEQ $82:DBAB
82:DBAA   8   8   RTL
```

### 82:DBAB

Boss overrides after common setup. See x1-bosspider for the type $63 directory lookup.

```asm
; Source    M   X   Instruction       Interpretation
82:DBAB   8   8   JSL $82827D       ; Resolve group $9F and resource index $97. The shared service also zeroes both bytes at +$1E.
82:DBAF   8   8   STZ $28
82:DBB1   8   8   LDA $11
82:DBB3   8   8   AND #$0E
82:DBB5   8   8   STA $34           ; Preserve flag bits one through three.
82:DBB7   8   8   LDA #$04
82:DBB9   8   8   STA $12           ; Queue selector four.
82:DBBB   8   8   LDA #$08
82:DBBD   8   8   STA $26
82:DBBF   8   8   REP #$20
82:DBC1  16   8   LDA #$D652
82:DBC4  16   8   STA $20           ; Collision pointer. This same $D652 pointer remains in the checked actor through its first vulnerable interval.
82:DBC6  16   8   LDA #$FD80
82:DBC9  16   8   STA $1C           ; Upward-positive signed 8.8 velocity of minus 2.5.
82:DBCB  16   8   STZ $1A
82:DBCD  16   8   SEP #$20
82:DBCF   8   8   LDA #$02
82:DBD1   8   8   STA $01           ; Introduction.
82:DBD3   8   8   STZ $02
82:DBD5   8   8   STZ $3D
82:DBD7   8   8   STZ $3E
82:DBD9   8   8   STZ $3F
82:DBDB   8   8   STZ $1F           ; Reset the draw latch and skip flag.
82:DBDD   8   8   STZ $0D
82:DBDF   8   8   LDA #$04
82:DBE1   8   8   STA $2F           ; Movement command interval.
82:DBE3   8   8   LDA #$10
82:DBE5   8   8   STA $36
82:DBE7   8   8   RTL
```

### 82:DBE8

Introduction.

```asm
; Source    M   X   Instruction       Interpretation
82:DBE8   8   8   LDX $02
82:DBEA   8   8   JSR ($DBEE,X)     ; Use a short return within the long-call handler.
82:DBED   8   8   RTL
```

### 82:DBF4

Register the slot.

```asm
; Source    M   X   Instruction       Interpretation
82:DBF4   8   8   REP #$20
82:DBF6  16   8   TDC
82:DBF7  16   8   STA $1F0E         ; Publish D for the boss health display.
82:DBFA  16   8   SEP #$20
82:DBFC   8   8   STZ $27           ; Reset displayed HP.
82:DBFE   8   8   LDA #$02
82:DC00   8   8   STA $02           ; Advance to filling.
82:DC02   8   8   RTS
```

### 82:DC03

Health fill.

```asm
; Source    M   X   Instruction       Interpretation
82:DC03   8   8   LDA $0B9C
82:DC06   8   8   LSR A             ; Only odd ticks qualify.
82:DC07   8   8   BCC $82:DC40
82:DC09   8   8   LDA $27
82:DC0B   8   8   AND #$7F
82:DC0D   8   8   CMP #$20
82:DC0F   8   8   BEQ $82:DC1F      ; An old value of 32 completes the fill on the following qualified visit.
82:DC11   8   8   INC A
82:DC12   8   8   ORA #$80
82:DC14   8   8   STA $27           ; Store the increment with a pending high bit.
82:DC16   8   8   LDA #$0C
82:DC18   8   8   JSL $8088CD       ; CPU request after each increment.
82:DC1C   8   8   JMP $DC40
```

### 82:DC1F

Start the closed script.

```asm
; Source    M   X   Instruction       Interpretation
82:DC1F   8   8   LDA #$00
82:DC21   8   8   JSL $848F07       ; Group $9F, selector zero.
82:DC25   8   8   JSL $849FFE       ; Release player control bytes.
82:DC29   8   8   LDA #$04
82:DC2B   8   8   STA $02           ; Introduction offset four.
82:DC2D   8   8   LDA #$10
82:DC2F   8   8   STA $35           ; 16 vertical steps.
82:DC31   8   8   LDA $1F26
82:DC34   8   8   BEQ $82:DC40      ; If the mode byte is zero the script is installed without submitting here.
82:DC36   8   8   LDA #$24
82:DC38   8   8   JSL $8087A2
82:DC3C   8   8   JSL $8280B4
82:DC40   8   8   RTS
```

### 82:DC41

Pretest means a seventeenth visit.

```asm
; Source    M   X   Instruction       Interpretation
82:DC41   8   8   LDA $35
82:DC43   8   8   BNE $82:DC54      ; Any nonzero count goes to motion.
82:DC45   8   8   LDA #$04
82:DC47   8   8   STA $01           ; Switch primary state to battle.
82:DC49   8   8   LDA #$08
82:DC4B   8   8   STA $02           ; Start at offset eight, before the first lane selection.
82:DC4D   8   8   LDA #$30
82:DC4F   8   8   STA $35           ; 48 opportunities to decrement after reaching the threshold.
82:DC51   8   8   JMP $DC62         ; No movement, script advance or submission on this transition.
```

### 82:DC54

Move and submit.

```asm
; Source    M   X   Instruction       Interpretation
82:DC54   8   8   DEC $35           ; Decrement, including one to zero.
82:DC56   8   8   JSL $82825D       ; Subtract vertical velocity from three-byte Y.
82:DC5A   8   8   JSL $848EEA       ; Tick even if the last move crossed Y 256.
82:DC5E   8   8   JSL $8280B4       ; Submit after movement.
82:DC62   8   8   RTS
```

### 82:DC63

Battle dispatch from x1-bosspider.

```asm
; Source    M   X   Instruction       Interpretation
82:DC63   8   8   LDX $02
82:DC65   8   8   JSR ($DCD8,X)     ; The selected routine returns with RTS.
82:DC68   8   8   LDA $27           ; The caller immediately replaces low A and N/Z.
```

### 82:DD22

Subsequent entries from lane setup in x1-service-82e0ef.

```asm
; Source    M   X   Instruction       Interpretation
82:DD22   8   8   LDA #$30
82:DD24   8   8   STA $35           ; Same 48-count preparation.
82:DD26   8   8   LDA #$20
82:DD28   8   8   STA $36
82:DD2A   8   8   LDA #$08
82:DD2C   8   8   STA $02           ; Enter offset eight with a newly selected speed.
82:DD2E   8   8   STZ $1F           ; Reopen the draw gate. The separate +$0D is untouched.
82:DD30   8   8   RTS
```

### 82:DE1D

First path into $DE86.

```asm
; Source    M   X   Instruction       Interpretation
82:DE1D   8   8   REP #$20
82:DE1F  16   8   LDA $08
82:DE21  16   8   CMP #$0100        ; Compare integer Y against 256.
82:DE24  16   8   BPL $82:DE2D      ; BPL uses N alone. At ordinary coordinates branch at or beyond 256.
82:DE26  16   8   JSL $82825D       ; Below threshold subtract the signed velocity without a clamp. The callee saves P.
82:DE2A  16   8   JMP $DE86         ; Arrive with M16/X8, N set from CMP and the original countdown.
```

### 82:DE2D

Launch decision already traced in x1-bosspider.

```asm
; Source    M   X   Instruction       Interpretation
82:DE2D   8   8   SEP #$20
82:DE2F   8   8   LDA $1F
82:DE31   8   8   BNE $82:DE63      ; Either of the first two latches bypasses even the skip-flag clear.
82:DE33   8   8   LDA $1E
82:DE35   8   8   BNE $82:DE63
82:DE37   8   8   LDA $0D
82:DE39   8   8   BNE $82:DE61      ; A pending skip suppresses this draw.
82:DE3B   8   8   JSL $849086
82:DE3F   8   8   AND #$03
82:DE41   8   8   BNE $82:DE63      ; Only a zero low pair launches.
82:DE43   8   8   LDA #$0A
82:DE45   8   8   STA $02
82:DE47   8   8   LDA #$0C
82:DE49   8   8   STA $03           ; After the 32-count launch, restore retreat offset $0C.
82:DE4B   8   8   LDA #$20
82:DE4D   8   8   STA $35
82:DE4F   8   8   LDA #$01
82:DE51   8   8   STA $1E
82:DE53   8   8   STA $0D           ; Skip the next otherwise eligible draw.
82:DE55   8   8   REP #$20
82:DE57  16   8   LDA #$0300
82:DE5A  16   8   STA $1C           ; Install speed plus three, moving upward.
82:DE5C  16   8   SEP #$20
82:DE5E   8   8   JMP $DE8C         ; Go straight to RTS. There is no script tick.
```

### 82:DE61

Second path into $DE86.

```asm
; Source    M   X   Instruction       Interpretation
82:DE61   8   8   STZ $0D           ; Consume the skip only after testing +$1F and +$1E.
82:DE63   8   8   LDA #$01
82:DE65   8   8   STA $1F           ; Latch all nonlaunch outcomes until lane setup.
82:DE67   8   8   DEC $35           ; Zero on entry wraps to 255.
82:DE69   8   8   LDA $35
82:DE6B   8   8   BNE $82:DE86      ; Arrive with M8/X8 and N/Z from the remaining count.
```

### 82:DE6D

Transition to the generator documented in x1-service-82e0ef.

```asm
; Source    M   X   Instruction       Interpretation
82:DE6D   8   8   LDA #$00
82:DE6F   8   8   JSL $848F07       ; Reset the closed script.
82:DE73   8   8   LDA #$02
82:DE75   8   8   STA $02           ; Prepare bridges on the next battle visit.
82:DE77   8   8   STZ $1E
82:DE79   8   8   LDA #$80
82:DE7B   8   8   STA $3A
82:DE7D   8   8   STA $3C
82:DE7F   8   8   LDA #$08
82:DE81   8   8   STA $3B           ; Start the row cursor at eight.
82:DE83   8   8   JMP $DE8C         ; Bypass the script clock.
```

### 82:DE86

Common tick. SEP is also legal on the M16 arrival. X is eight bits on both paths.

```asm
; Source    M   X   Instruction       Interpretation
82:DE86   8   8   SEP #$20          ; Force M8 without changing C, V, N or Z.
82:DE88   8   8   JSL $848EEA       ; Save status and DBR, decrement the delay, follow the next three-byte row or terminal relative link when due, restore DBR and P. Registers A and Y may change.
82:DE8C   8   8   RTS               ; RTS to $DC68 with unchanged D and DBR. Direct callers of the bypasses arrive here too.
```

### 82:DF32

Return after the threshold launch or the lower vulnerability window.

```asm
; Source    M   X   Instruction       Interpretation
82:DF32   8   8   REP #$20
82:DF34  16   8   LDA $08
82:DF36  16   8   CMP #$00E0        ; Use integer Y again.
82:DF39  16   8   BPL $82:DF42      ; At Y 224 itself the movement still runs.
82:DF3B  16   8   LDX #$00
82:DF3D  16   8   STX $02           ; Below 224 select lane setup without writing Y. In the stage $09 case, t444 selects lane setup at Y=223.
82:DF3F  16   8   JMP $DF48         ; Skip motion, preserve script timing.
```

### 82:DF42

Motion and shared retreat exit.

```asm
; Source    M   X   Instruction       Interpretation
82:DF42   8   8   SEP #$20
82:DF44   8   8   JSL $82825D       ; Move upward by three with the speed set earlier.
82:DF48   8   8   SEP #$20          ; Also accepts M16 from $DF3F.
82:DF4A   8   8   JSL $848EEA       ; Always advance one tick, even on the transition to offset zero.
82:DF4E   8   8   RTS
```

### 82:DDD2

Bottom transition after the descent step and its script tick.

```asm
; Source    M   X   Instruction       Interpretation
82:DDD2  16   8   LDA $08
82:DDD4  16   8   CMP #$01B0        ; Y 432 is the boundary for ordinary coordinates.
82:DDD7  16   8   BMI $82:DDF5
82:DDD9  16   8   SEP #$20
82:DDDB   8   8   LDA #$10
82:DDDD   8   8   STA $02           ; Use offset $10.
82:DDDF   8   8   LDA #$09
82:DDE1   8   8   JSL $848F07       ; Select script nine.
82:DDE5   8   8   LDA #$18
82:DDE7   8   8   STA $35           ; 24-count vulnerability. t348 sets the countdown but does not yet enable damage.
82:DDE9   8   8   REP #$20
82:DDEB  16   8   LDA #$0300
82:DDEE  16   8   STA $1C           ; Prepare upward motion early.
82:DDF0  16   8   SEP #$20
82:DDF2   8   8   JMP $DDFA         ; Still reaches the travel launch check in x1-bosspider.
```

### 82:DF4F

Vulnerability countdown.

```asm
; Source    M   X   Instruction       Interpretation
82:DF4F   8   8   LDA $0F
82:DF51   8   8   BPL $82:DF59      ; A negative script marker selects pose one before the timer test.
82:DF53   8   8   LDA #$01
82:DF55   8   8   JSL $848F07
82:DF59   8   8   LDA $35
82:DF5B   8   8   BEQ $82:DF6A      ; A previous decrement to zero needs one more visit.
82:DF5D   8   8   DEC $35
82:DF5F   8   8   LDA $3F
82:DF61   8   8   BNE $82:DF7A      ; A nonzero hit timer prevents the interaction change.
82:DF63   8   8   LDA #$0A
82:DF65   8   8   STA $28           ; Use selector ten. The undamaged control selects this value on 24 consecutive visits. The first and last both accept lethal pellets.
82:DF67   8   8   JMP $DF7A         ; Join a script tick on every branch.
```

### 82:DF6A

Close and retreat.

```asm
; Source    M   X   Instruction       Interpretation
82:DF6A   8   8   LDA #$01
82:DF6C   8   8   STA $35           ; Leave one in the timer until another state replaces it.
82:DF6E   8   8   LDA #$0C
82:DF70   8   8   STA $02           ; Retreat on the next battle visit.
82:DF72   8   8   STZ $28           ; Clear the interaction selector. The t373 shot is reflected again. The ordinary unhit path also allows the bridge reversal.
82:DF74   8   8   LDA #$00
82:DF76   8   8   JSL $848F07       ; Reset to the closed script.
82:DF7A   8   8   JSL $848EEA       ; Consume the first duration unit immediately.
82:DF7E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-bosspider.md`
- `docs/parity/native-code/x1/x1-service-82e0ef.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-8088cd.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `XSharp.Bosses.X1/Bosspider/Bosspider.cs`
- `XSharp.Tests/BosspiderRomTests.cs`
- `tools/parity/test_x1_control_transfers.py`
- `tools/parity/test_x1_bosspider.py`
- `docs/parity/native-code/x1/x1-shared-82dfc0.md`

## Open questions

- Regression case. The 16 entry moves add 40 pixels. Begin battle preparation at Y 255.5 and a remaining count of 48. One step ends at Y 258 without a draw or decrement. Force a successful draw on the next visit and verify offset $0A with resume $0C. A failed draw instead leaves 47 and advances the script once. At Y 224 retreat moves to 221 and switches offset on the next visit.
- Bosspider.OnWaiting holds velocity at zero, waits for frame 48 and checks HasChildren before attempting a launch. The native threshold can draw before any of the 48 decrements. The subsequent launch counts occupants independently. OnRetreating snaps to arena-relative Y 224 and changes state on equality. Native motion still runs at equality.
- For the controlled start at (5832, 224), initial setup ends on t59. The gauge is registered at t60. Odd visits t61 through t123 add HP, and t125 ends that phase. The intro ends after the last move and a transition on t142. With a full first bridge set the unhit retreat reaches Y=226 on t442, Y=223 on t443 and selects lane setup on t444. At t445 the next initialization keeps Y=223 and selects X=5784. Compare matched engine coordinates across this second pass.
- The first opening uses a synthetic clock origin, fixed camera and selected seed, with one scheduler call per t. Actor mode changes precede weapon tests. The actor keeps $D652 in +$20 even while the signaled vulnerability changes. See x1-shared-82dfc0 for the two-axis contact controls. No X2 or X3 boss was assumed to share this route.
