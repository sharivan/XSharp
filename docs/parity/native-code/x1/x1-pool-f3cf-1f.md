# X1 — Bee Blader rotor allocation, following and upward launch

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Small ID $1F has no direct type 1 placement in 1,147 stage records. Stage 00 instead places regular $22 twice. Its initializer reserves a small record before establishing the camera lock. Exhaustion resets the parent state for another admission attempt. The rotor then follows integer owner coordinates until low HP vanishes. Its launch update still uses the attached return path. A later update first integrates the new velocity and can retire the child. The two viewport tests sample different positions and serve different purposes. The separate regular-child population test compares a byte length, so two matching records already block another deployment. Stage 00 rows 40 and 48 at $85:841A and $85:8459 (file $02841A and $028459) put the two $22 bodies at (2804,320) and (3444,320). The camera walker at $80:DC4C reserves an actor before the first visit. With D at that slot, DBR $86 and M8/X8 on entry, the actor dispatcher reaches $82:B8E9 (file $0138E9) with M16. The unsigned CMP ignores the retained X fraction. The caller restores M8 before testing carry. Equality allows a request. A player one pixel past the body clears the actor and placement flag, including after a failed rotor attempt. In the controlled run both exhaustion and rejection return M8/X16, while a successful first visit returns M8/X8. The ordinary pass reaches the new $1F through $80:D367 later on that same update.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1928 | 992 | 31 small records with stride $20. End $1D08 is exclusive. The same range is used for the sweep and allocation. | `80:D35D`, `80:D375`, `80:D378`, `82:82D5`, `82:82E3` |
| Small $1F direct page | +$00 | 1 | Claimed with one. The restricted pass skips this controller unless the high activity bit is set. | `82:B8FA`, `80:D38C` |
| Small $1F direct page | +$01 | 1 | Even byte offset zero, two or four. The attached branch writes four before returning through its original drawing path. | `82:F474`, `82:F481`, `82:F4B2` |
| Small $1F direct page | +$04 | 3 | Fraction and two integer X bytes. Parent initialization and attachment replace only the upper two. | `82:B90A`, `82:F4A0`, `82:820D`, `82:821E` |
| Small $1F direct page | +$07 | 3 | Fraction and two integer Y bytes. Parent Y is copied only before launch. | `82:B90D`, `82:F4A5`, `82:8223`, `82:823A` |
| Small $1F direct page | +$0A | 1 | Small pool selector $1F. It is independent of the parent selector $22 in the regular table. | `82:B8FF`, `80:D36B`, `80:D392` |
| Small $1F direct page | +$0B | 1 | Callback counter. Each in-window preamble increments the byte, then compares it with six. Initialization resets this field later in the same call. | `82:F464`, `82:F468`, `82:F46C`, `82:F483` |
| Small $1F direct page | +$0C | 2 | Parent low WRAM address, populated by TDC. No active-byte or ID validation in the follow branch. | `82:B905`, `82:F49B` |
| Small $1F direct page | +$0E | 1 | Window status. Draw admission writes $81. Only the detached branch releases a slot for zero. | `80:D369`, `82:F4D7`, `82:80B1`, `82:80DD` |
| Small $1F direct page | +$11 | 1 | Flags from $7F:832D with bit zero removed on initialization. | `82:F487`, `82:F48B`, `82:F48D` |
| Small $1F direct page | +$1A | 2 | Detached horizontal speed is zero. Neither retained velocity word is integrated while attached. | `82:F4BD`, `82:F4BF`, `82:820F` |
| Small $1F direct page | +$1C | 2 | Signed upward speed. The release writes $0200 using X16. Subsequent motion adds 32 each time. | `82:F4B7`, `82:8204`, `82:8206`, `82:8225` |
| Small $1F direct page | +$1E | 1 | Unsigned increase in upward speed on the detached path. | `82:F4BB`, `82:81FF` |
| Bee Blader direct page | +$27 | 1 | The rotor tests the low seven parent HP bits. A living actor with a high hit bit remains attached. | `82:B91E`, `82:BC5D`, `82:BC79`, `82:F4A9`, `82:F4AC` |
| Bee Blader direct page | +$39 | 2 | Reciprocal small-slot address. The distant cleanup path clears both leading words in that record. | `82:B908`, `82:B8B5`, `82:B8B7`, `82:B8BA` |
| Bee Blader direct page | +$3B | 2 | Saved first horizontal camera bound. The other bound is saved at +$31. | `82:B93C`, `82:B941`, `82:B8BD`, `82:B8C2` |
| ROM bank $85 | $841A | 7 | Stage 00 record 40 is regular ID $22, parameter zero at (2804,320). Record 48 at $85:8459 uses parameter one at (3444,320). Neither is a direct small $1F tuple. | `80:D556`, `80:D55A`, `80:FA71` |
| Bee Blader direct page | +$0A | 1 | Parent ID $22 is temporarily replaced by $27 for each ordinary deployment scan. The rotor checks health rather than this byte. | `82:BA54`, `82:BA5C`, `82:BA6B`, `82:BA73` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F40D` | `E6 F4` | `80` | `80:F4E6` | `80:D36F` | Normal sweep, ID $1F. |
| `80:F40D` | `E6 F4` | `80` | `80:F4E6` | `80:D396` | Restricted sweep, same word when the activity byte is negative. |
| `80:F4E7` | `5E F4 82` | encoded | `82:F45E` | `80:F4E6` | Enter the small rotor. |
| `82:F479` | `7F F4` | `82` | `82:F47F` | `82:F476` | Initialize. |
| `82:F47B` | `99 F4` | `82` | `82:F499` | `82:F476` | Attached update. |
| `82:F47D` | `CB F4` | `82` | `82:F4CB` | `82:F476` | Detached update. |
| `80:F937` | `71 FA` | `80` | `80:FA71` | `80:D55A` | Regular parent ID $22. |
| `80:FA72` | `8F B8 82` | encoded | `82:B88F` | `80:FA71` | Call the regular parent. |
| `82:B8CC` | `DF B8` | `82` | `82:B8DF` | `82:B89B` | Body admission. |
| `82:B8CE` | `5D B9` | `82` | `82:B95D` | `82:B89B` | Wait for player. |
| `82:B8D0` | `72 B9` | `82` | `82:B972` | `82:B89B` | Descent. |
| `82:B8D2` | `A5 B9` | `82` | `82:B9A5` | `82:B89B` | Hover. |
| `82:B8DA` | `90 BA` | `82` | `82:BA90` | `82:B89B` | Wreck dispatch, byte offset fourteen. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal small sweep. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted small sweep. |
| `82:B9BF` | `4A BC` | `82` | `82:BC4A` | `82:B9BE` | Common damage branch. |
| `82:B8F5` | `D3 82 82` | encoded | `82:82D3` | `82:B8F4` | Reserve a small record. |
| `82:B894` | `6E 80 82` | encoded | `82:806E` | `82:B893` | Parent window gate. |
| `82:F45F` | `6E 80 82` | encoded | `82:806E` | `82:F45E` | Previous-position timer gate. |
| `82:F496` | `07 8F 84` | encoded | `84:8F07` | `82:F495` | Start the independent script. |
| `82:F4C8` | `8F 80 82` | encoded | `82:808F` | `82:F4C7` | Attached draw only. |
| `82:F4D0` | `FB 81 82` | encoded | `82:81FB` | `82:F4CF` | Detached motion. |
| `82:F4D4` | `8F 80 82` | encoded | `82:808F` | `82:F4D3` | Detached draw and cull status. |
| `82:F4DC` | `98 83 82` | encoded | `82:8398` | `82:F4DB` | Release the detached slot. |
| `82:BC56` | `43 9B 84` | encoded | `84:9B43` | `82:BC55` | Parent weapon scan. |
| `82:B8D8` | `48 BA` | `82` | `82:BA48` | `82:B89B` | Parent deployment substate on the same damage path. |
| `82:BA57` | `D0 A1 84` | encoded | `84:A1D0` | `82:BA56` | Get byte length of matching regular child addresses. |
| `82:BA63` | `22 BC` | `82` | `82:BC22` | `82:BA62` | Attempt a regular child before the damage scan. |
| `82:BC23` | `21 83 82` | encoded | `82:8321` | `82:BC22` | Regular pool allocation, distinct from small effects. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D267

Choose the regular enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; A zero selector chooses the normal pass at $D271.
80:D26C   8   8   JSR $D51D         ; The alternate pass may suppress ordinary enemy behavior.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Process the parent before the later small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; A regular parent can reserve a small slot before this update reaches its sweep.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282
80:D27E   8   8   JSL $819D5D       ; The camera update path can intervene.
80:D282   8   8   STZ $1F1C
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293
80:D28A   8   8   JSR $DDF1
80:D28D   8   8   JSR $D55D
80:D290   8   8   JSR $DEF1
80:D293   8   8   LDX $1F17         ; An independent selector controls the small records.
80:D296   8   8   BEQ $80:D29D
80:D298   8   8   JSR $D380         ; Nonzero selects the restricted sweep.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Run all active small actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; This is the normal route to a newly allocated rotor.
```

### 80:D35B

Iterate the normal small pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First direct page $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Use A8 X8 for the active byte.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the prior high presentation bit before dispatch.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Double the local ID to access a bank $80 word. ID $1F indexes $80:F40D.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Records are $20 bytes. There are 31 before $1D08.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Process negative activity bytes in the restricted sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Inactive records skip all work.
80:D38C   8   8   BPL $80:D39B      ; Nonnegative active bytes bypass the controller. A normal new rotor starts at one.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Negative records use the same small table.
80:D399   8   8   BRA $80:D3A3      ; Rejoin the increment path.
```

### 80:D39B

Handle retained visibility when a controller is skipped.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A nonnegative status needs no further action.
80:D39F   8   8   JSL $8280B4       ; This route uses the narrower display service without advancing the rotor.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08        ; Same exclusive end as the ordinary sweep.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:D546

Identify the owner through its separate regular table.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; The ordinary slot stores its previous integer coordinates.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Regular $22 is a separate selector from small $1F.
```

### 80:F4E6

Call the rotor in bank $82.

```asm
; Source    M   X   Instruction       Interpretation
80:F4E6   8   8   JSL $82F45E       ; Both small-pool dispatch sites select this veneer for ID $1F.
80:F4EA   8   8   RTS
```

### 80:FA71

Call the regular Bee Blader parent.

```asm
; Source    M   X   Instruction       Interpretation
80:FA71   8   8   JSL $82B88F       ; Stage 00 indices 40 and 48 select this entry.
80:FA75   8   8   RTS
```

### 82:806E

Apply the periodic-command window.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; In an ordinary camera-relative range, X from -64 through 319 is inside.
82:807D  16   8   BCS $82:808C      ; Horizontal failure returns carry set early.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Y from -64 through 287 is inside. Arithmetic wraps at 16 bits.
82:808C  16   8   SEP #$20          ; Narrow A without modifying the comparison carry.
82:808E   8   8   RTL
```

### 82:808F

Apply the post-movement draw window.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0        ; Allow X from -96 through 351 in the ordinary signed range.
82:809E  16   8   BCS $82:80AF
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180        ; Allow Y from -80 through 303.
82:80AD  16   8   BCC $82:80D9      ; A pass writes nonzero presentation status.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Failure clears +$0E.
82:80B3   8   8   RTL
```

### 82:80D9

Set visibility before queue dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Store $81 before testing submission capacity. The detached path tests this status, not queue success.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Leave the queue choice to the current ordering byte.
```

### 82:81FB

Apply upward acceleration with the stored byte.

```asm
; Source    M   X   Instruction       Interpretation
82:81FB   8   8   PHP
82:81FC   8   8   REP #$20
82:81FE  16   8   CLC
82:81FF  16   8   LDA $1E
82:8201  16   8   AND #$00FF        ; Zero-extend the byte at +$1E.
82:8204  16   8   ADC $1C
82:8206  16   8   STA $1C           ; Store the updated velocity before the common motion step.
82:8208  16   8   BRA $82:820B
```

### 82:820B

Add X speed and subtract upward speed from 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; The low word includes the fraction and low integer byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Add the horizontal sign extension and carry to the high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the complete updated upward velocity.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate sign and borrow into the high byte of Y.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore status saved by the caller.
```

### 82:823D

Return to the small controller.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The normal rotor enters with A8 X8.
```

### 82:82D3

Allocate the first free small record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Both the activity and phase bytes must be zero.
82:82DB  16  16   BEQ $82:833B      ; Use the shared success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride $20 through the same 31 records as the sweep.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Exhaustion returns one with Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Return a small slot address.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set the Z flag and A8. Keep X16 for child initialization.
82:833D   8  16   RTL
```

### 82:8398

Free the detached record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear both leading words and the display status word.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E           ; Other data, including the timer and fractional coordinates, is not cleared by these stores.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:B88F

Gate the regular actor on the camera window.

```asm
; Source    M   X   Instruction       Interpretation
82:B88F   8   8   LDA $33
82:B891   8   8   TSB $11
82:B893   8   8   JSL $82806E       ; A carry-set result takes the out-of-window branch.
82:B897   8   8   BCS $82:B89E
82:B899   8   8   LDX $01
82:B89B   8   8   JMP ($B8CC,X)     ; Follow the initialization, wait, hover and wreck entries relevant to the rotor.
```

### 82:B89E

Protect wreck updates and clean up a distant parent.

```asm
; Source    M   X   Instruction       Interpretation
82:B89E   8   8   LDA $01
82:B8A0   8   8   CMP #$0E
82:B8A2   8   8   BEQ $82:B899      ; State $0E can still dispatch outside the window.
82:B8A4   8   8   REP #$20
82:B8A6  16   8   LDA $0BAD
82:B8A9  16   8   SEC
82:B8AA  16   8   SBC $05
82:B8AC  16   8   BCC $82:B8CB      ; If the player is left of the body, return without cleanup.
82:B8AE  16   8   CMP #$0200
82:B8B1  16   8   BCC $82:B8CB      ; Separation below 512 also defers cleanup.
82:B8B3  16   8   REP #$30
82:B8B5  16  16   LDX $39           ; Load the saved child address. No local ownership recheck is visible.
82:B8B7  16  16   STZ $0000,X       ; Clear the first four bytes of that record.
82:B8BA  16  16   STZ $0002,X
82:B8BD  16  16   LDA $3B
82:B8BF  16  16   STA $1E5E         ; Restore the two saved camera limits.
82:B8C2  16  16   LDA $31
82:B8C4  16  16   STA $1E60
82:B8C7  16  16   JML $828387       ; Release the ordinary enemy placement.
```

### 82:B8CB

Return for a retained off-window parent.

```asm
; Source    M   X   Instruction       Interpretation
82:B8CB  16   8   RTL               ; The normal sweep restores byte widths at its next iteration.
```

### 82:B8DC

Retry admission following a full small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:B8DC   8  16   STZ $01           ; A8 clears only the parent state byte. The active byte survives for a later dispatch.
82:B8DE   8  16   RTL
```

### 82:B8DF

Test ordinary parent admission.

```asm
; Source    M   X   Instruction       Interpretation
82:B8DF   8   8   JSL $82827D       ; Common setup initially selects phase two.
82:B8E3   8   8   STZ $3E
82:B8E5   8   8   REP #$20
82:B8E7  16   8   LDA $05
82:B8E9  16   8   CMP $0BAD         ; Compare only integer X on this actor visit. A failed attempt can reach this point again with a new player X.
82:B8EC  16   8   SEP #$20
82:B8EE   8   8   BCS $82:B8F4      ; Allow equality with player X. A body already behind the player releases its claim.
82:B8F0   8   8   JML $828387       ; No rotor has been allocated by the failing path.
```

### 82:B8F4

Request a small record before installing the lock.

```asm
; Source    M   X   Instruction       Interpretation
82:B8F4   8   8   JSL $8282D3       ; First free slot search returns A8 X16 and Z set on success.
```

### 82:B8F8

Install reciprocal addresses and initialize the admitted body.

```asm
; Source    M   X   Instruction       Interpretation
82:B8F8   8  16   BNE $82:B8DC      ; A full pool branches back to the state reset.
82:B8FA   8  16   INC $0000,X       ; Claim the child by incrementing its zero activity byte.
82:B8FD   8  16   LDA #$1F
82:B8FF   8  16   STA $000A,X       ; Assign small ID $1F without writing +$0B.
82:B902   8  16   REP #$20
82:B904  16  16   TDC
82:B905  16  16   STA $000C,X       ; TDC supplies the parent address for the rotor.
82:B908  16  16   STX $39           ; Write the 16-bit rotor address to the body. The reciprocal pointer at child+$0C was written first.
82:B90A  16  16   STZ $0005,X       ; Clear the child integer coordinates, leaving both fractions and velocity words untouched.
82:B90D  16  16   STZ $0008,X
82:B910  16  16   SEP #$30          ; Narrow both widths before completing the parent.
82:B912   8   8   LDA $11
82:B914   8   8   AND #$0E
82:B916   8   8   STA $33
82:B918   8   8   LDA #$04
82:B91A   8   8   STA $12
82:B91C   8   8   LDA #$20
82:B91E   8   8   STA $27           ; Initial body health is 32.
82:B920   8   8   LDA #$04
82:B922   8   8   STA $26
82:B924   8   8   LDA #$FF
82:B926   8   8   STA $2F
82:B928   8   8   REP #$20
82:B92A  16   8   LDA #$CC18
82:B92D  16   8   STA $20
82:B92F  16   8   LDA #$FA00
82:B932  16   8   STA $1C           ; Initial upward velocity is -1536, hence motion is downward.
82:B934  16   8   LDA #$00F0
82:B937  16   8   STA $08           ; Replace the parent Y with 240.
82:B939  16   8   LDA $1E5E
82:B93C  16   8   STA $3B           ; Save both camera limits in the parent.
82:B93E  16   8   LDA $1E60
82:B941  16   8   STA $31
82:B943  16   8   LDA $05
82:B945  16   8   SEC
82:B946  16   8   SBC #$00F0        ; Lock both bounds to body X minus 240.
82:B949  16   8   STA $1E5E
82:B94C  16   8   STA $1E60
82:B94F  16   8   SEP #$20
82:B951   8   8   STZ $07           ; Clear only the parent vertical fraction.
82:B953   8   8   LDA #$18
82:B955   8   8   STA $1E           ; Descent adds 24 to the upward velocity each step.
82:B957   8   8   LDA #$00
82:B959   8   8   JML $848F07
```

### 82:B95D

Wait while the rotor can already update.

```asm
; Source    M   X   Instruction       Interpretation
82:B95D   8   8   REP #$20
82:B95F  16   8   LDA $05
82:B961  16   8   SEC
82:B962  16   8   SBC #$0080        ; Subtract 128 from integer body X.
82:B965  16   8   SEC
82:B966  16   8   SBC $0BAD
82:B969  16   8   SEP #$20
82:B96B   8   8   BCS $82:B971      ; Equality remains waiting. Player X must strictly exceed the threshold.
82:B96D   8   8   LDA #$04
82:B96F   8   8   STA $01           ; The descent begins on a later body call.
82:B971   8   8   RTL
```

### 82:B972

Begin descent and enter hover after floor contact.

```asm
; Source    M   X   Instruction       Interpretation
82:B972   8   8   JSL $8281FB       ; Use the same additive vertical integrator as the launched rotor, with the body parameters.
82:B976   8   8   JSL $8491BE
82:B97A   8   8   LDA $2B
82:B97C   8   8   AND #$04
82:B97E   8   8   BEQ $82:B99B      ; Without a floor, retain descent.
82:B980   8   8   REP #$20
82:B982  16   8   LDA $08
82:B984  16   8   SEC
82:B985  16   8   SBC #$000C
82:B988  16   8   STA $35           ; Save hover center 12 pixels above contact Y.
82:B98A  16   8   LDA #$0040
82:B98D  16   8   STA $1C
82:B98F  16   8   DEC $08
82:B991  16   8   SEP #$20
82:B993   8   8   LDA #$06
82:B995   8   8   STA $01           ; Enter state six.
82:B997   8   8   LDA #$01
82:B999   8   8   STA $34
82:B99B   8   8   SEP #$20
82:B99D   8   8   JSL $848EEA
82:B9A1   8   8   JML $82808F       ; Use the larger display window for the regular body.
```

### 82:B9A5

Connect the active parent to the damage pass.

```asm
; Source    M   X   Instruction       Interpretation
82:B9A5   8   8   DEC $34
82:B9A7   8   8   BNE $82:B9B7      ; A live interval bypasses action selection.
82:B9A9   8   8   JSL $849086
82:B9AD   8   8   AND #$1F
82:B9AF   8   8   TAX
82:B9B0   8   8   LDA $CBF8,X
82:B9B3   8   8   STA $01           ; Store the sampled next state.
82:B9B5   8   8   STZ $02
82:B9B7   8   8   JSR $BBD1
82:B9BA   8   8   JSL $848EEA
82:B9BE   8   8   JMP $BC4A         ; Follow the common damage branch even on the selection update.
```

### 82:BA48

Separate ordinary enemy deployment from the small rotor pool.

```asm
; Source    M   X   Instruction       Interpretation
82:BA48   8   8   LDA $02
82:BA4A   8   8   BNE $82:BA65      ; First entry initializes the deployment countdown.
82:BA4C   8   8   INC $02
82:BA4E   8   8   LDA #$78
82:BA50   8   8   STA $34
82:BA52   8   8   LDA #$27
82:BA54   8   8   STA $0A           ; Temporarily present the parent as $27 in the ordinary pool.
82:BA56   8   8   JSL $84A1D0
82:BA5A   8   8   LDA #$22
82:BA5C   8   8   STA $0A           ; Restore its real $22 selector.
82:BA5E   8   8   CPY #$03
82:BA60   8   8   BCS $82:BA65      ; The scan returns two bytes per other match. A threshold of three therefore rejects two existing children.
82:BA62   8   8   JSR $BC22         ; A successful population check only requests a regular slot.
```

### 82:BA65

Recheck the ordinary population on expiry.

```asm
; Source    M   X   Instruction       Interpretation
82:BA65   8   8   DEC $34           ; The initiating call can return X16. No index immediate is consumed before the next scan or the common tail.
82:BA67   8   8   BNE $82:BA86
82:BA69   8   8   LDA #$27
82:BA6B   8   8   STA $0A
82:BA6D   8   8   JSL $84A1D0       ; The scanner forces both registers narrow before CPY.
82:BA71   8   8   LDA #$22
82:BA73   8   8   STA $0A
82:BA75   8   8   CPY #$03
82:BA77   8   8   BCS $82:BA7C      ; Apply the same byte-count limit on the last dispatch.
82:BA79   8   8   JSR $BC22
```

### 82:BA7C

Return through the same body damage pass.

```asm
; Source    M   X   Instruction       Interpretation
82:BA7C   8   8   LDA #$06
82:BA7E   8   8   STA $01           ; Restore hover after the second deployment opportunity.
82:BA80   8   8   STZ $02
82:BA82   8   8   LDA #$3C
82:BA84   8   8   STA $34
82:BA86   8   8   JSR $BBD1
82:BA89   8   8   JSL $848EEA
82:BA8D   8   8   JMP $BC4A         ; This can bring low HP to zero before the rotor sweep.
```

### 82:BA90

Enter the separate wreck controller.

```asm
; Source    M   X   Instruction       Interpretation
82:BA90   8   8   JSR $BD51
82:BA93   8   8   LDX $02
82:BA95   8   8   JMP ($BA98,X)     ; The regular actor can remain active while its child is already detached.
```

### 82:BC22

Request a regular child.

```asm
; Source    M   X   Instruction       Interpretation
82:BC22   8   8   JSL $828321       ; This allocator is independent of the small record needed for the rotor.
```

### 82:BC26

Set up the separate child or accept a failed allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:BC26   8  16   BNE $82:BC47      ; No slot skips creation.
82:BC28   8  16   INC $0000,X
82:BC2B   8  16   LDA #$27
82:BC2D   8  16   STA $000A,X       ; The new selector is $27.
82:BC30   8  16   STZ $000B,X
82:BC33   8  16   REP #$20
82:BC35  16  16   LDA $05
82:BC37  16  16   CLC
82:BC38  16  16   ADC #$001D
82:BC3B  16  16   STA $0005,X       ; Copy X plus 29.
82:BC3E  16  16   LDA $08
82:BC40  16  16   CLC
82:BC41  16  16   ADC #$001B
82:BC44  16  16   STA $0008,X       ; Copy Y plus 27.
82:BC47  16  16   SEP #$20          ; The index registers remain wide on return.
82:BC49   8  16   RTS
```

### 82:BC4A

Observe parent HP before and after weapons.

```asm
; Source    M   X   Instruction       Interpretation
82:BC4A   8   8   JSR $BD51
82:BC4D   8   8   LDA $27
82:BC4F   8   8   STA $3D           ; Save the pre-scan byte.
82:BC51   8   8   JSL $849B03
82:BC55   8   8   JSL $849B43       ; Run weapons after player contact.
82:BC59   8   8   BEQ $82:BC83      ; A miss bypasses the hit branch.
82:BC5B   8   8   LDA #$80
82:BC5D   8   8   TRB $27           ; Clear the high hit bit before interpreting HP.
82:BC5F   8   8   LDA #$01
82:BC61   8   8   STA $1F30
82:BC64   8   8   LDA $3D
82:BC66   8   8   SEC
82:BC67   8   8   SBC $27
82:BC69   8   8   STA $0000
82:BC6C   8   8   ASL A
82:BC6D   8   8   ADC $0000
82:BC70   8   8   CLC
82:BC71   8   8   ADC $3E
82:BC73   8   8   STA $3E           ; Accumulate recoil based on the health lost.
82:BC75   8   8   LDA #$0E
82:BC77   8   8   TRB $11
82:BC79   8   8   LDA $27
82:BC7B   8   8   BNE $82:BC83      ; Any remaining low HP bypasses wreck setup.
82:BC7D   8   8   LDA #$0E
82:BC7F   8   8   STA $01           ; Zero HP selects phase $0E before the later small sweep can read it.
82:BC81   8   8   STZ $02
82:BC83   8   8   JSL $82808F       ; Submit the body separately from the rotor.
```

### 82:F45E

Count qualifying updates before movement or owner synchronization.

```asm
; Source    M   X   Instruction       Interpretation
82:F45E   8   8   JSL $82806E       ; Run the smaller window test on the previous integer position.
82:F462   8   8   BCS $82:F474      ; Outside the window the timer pauses. State processing continues.
82:F464   8   8   INC $0B           ; Increment the existing byte before checking the state, even on an initialization dispatch.
82:F466   8   8   LDA $0B
82:F468   8   8   CMP #$06
82:F46A   8   8   BNE $82:F474      ; Only exact equality with six issues a command and resets the counter.
82:F46C   8   8   STZ $0B
82:F46E   8   8   LDA #$1C
82:F470   8   8   JSL $8088A2       ; Issue the periodic command. No driver data is interpreted here.
82:F474   8   8   LDX $01
82:F476   8   8   JMP ($F479,X)     ; Dispatch by the byte offset in +$01. The three words at $F479 are data.
```

### 82:F47F

Initialize the small actor without reading the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:F47F   8   8   LDA #$02
82:F481   8   8   STA $01           ; Select attached state two for a subsequent update.
82:F483   8   8   STZ $0B           ; Reset the timer after the common preamble.
82:F485   8   8   STZ $18           ; Clear +$18.
82:F487   8   8   LDA $7F832D
82:F48B   8   8   AND #$FE          ; Keep the other attribute bits from $7F:832D.
82:F48D   8   8   STA $11
82:F48F   8   8   LDA #$36
82:F491   8   8   STA $16           ; Install the independent assembly index.
82:F493   8   8   LDA #$00
82:F495   8   8   JML $848F07       ; Set script zero. This path neither copies parent coordinates nor calls the draw-window helper.
```

### 82:F499

Follow the owner and latch detachment.

```asm
; Source    M   X   Instruction       Interpretation
82:F499   8   8   REP #$30
82:F49B  16  16   LDX $0C           ; Use the original regular record address as a wide index.
82:F49D  16  16   LDA $0005,X
82:F4A0  16  16   STA $05           ; Replace only integer X. Retain the small slot X fraction.
82:F4A2  16  16   LDA $0008,X
82:F4A5  16  16   STA $08           ; Replace only integer Y. Retain its fraction as well.
82:F4A7  16  16   SEP #$20
82:F4A9   8  16   LDA $0027,X       ; Read owner HP at +$27 with no ID or activity check.
82:F4AC   8  16   AND #$7F          ; Ignore the transient high hit bit. Both $80 and zero request launch.
82:F4AE   8  16   BNE $82:F4C1
82:F4B0   8  16   LDA #$04
82:F4B2   8  16   STA $01           ; Select state four. The current invocation remains on the attached path.
82:F4B4   8  16   LDX #$0200
82:F4B7   8  16   STX $1C           ; X16 stores +512 subpixels per update as the initial upward velocity.
82:F4B9   8  16   LDA #$20
82:F4BB   8  16   STA $1E           ; Use a positive increment of 32.
82:F4BD   8  16   STZ $1A
82:F4BF   8  16   STZ $1B           ; Clear both horizontal velocity bytes.
82:F4C1   8  16   SEP #$10
82:F4C3   8   8   JSL $848EEA
82:F4C7   8   8   JML $82808F       ; The attached return does not retire the rotor on a failed draw-window test, even when the phase just changed.
```

### 82:F4CB

Accelerate and cull the detached rotor.

```asm
; Source    M   X   Instruction       Interpretation
82:F4CB   8   8   JSL $848EEA       ; Advance the independent script before motion.
82:F4CF   8   8   JSL $8281FB       ; Add 32 to the upward speed before subtracting it from Y. On the first detached update the displacement is -544 subpixels.
82:F4D3   8   8   JSL $82808F       ; Apply the larger window to the newly integrated position.
82:F4D7   8   8   LDA $0E
82:F4D9   8   8   BNE $82:F4DF      ; Retain the rotor with nonzero status.
82:F4DB   8   8   JML $828398       ; Zero status releases only the small record.
```

### 82:F4DF

End a surviving detached update.

```asm
; Source    M   X   Instruction       Interpretation
82:F4DF   8   8   RTL               ; No further parent dereference.
```

### 84:A1D0

Interpret the parent population threshold.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000
84:A1D5  16  16   LDX #$0E68        ; Scan the fifteen ordinary records.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Skip records whose occupancy word is zero.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare ID only.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Exclude the caller itself.
84:A1F5  16  16   INY               ; Two increments accumulate a byte length for each counted address.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8
84:A202  16  16   SEP #$30          ; Return A8 X8 with Y equal to twice the peer count.
84:A204   8   8   RTL
```

## Sources

- `docs/parity/x1-intro/README.md`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp.Bosses.X1/BeeBladerMotion.cs`
- `XSharp.Bosses.X1/BeeBladerRotor.cs`
- `XSharp.Tests/IntroBeeBladerTests.cs`
- `docs/parity/x1-intro/bee-blader.csv`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `tools/parity/test_x1_bee_admission.py`
- `tools/parity/native_bee_admission.py`

## Open questions

- test_x1_bee_admission.py covers the first and last slots, both full pools, delayed releases, the visible range and second X check. The two observed approaches supplied by the USA Rev 1 CSV match the USA 1.0 body phase, X, Y and horizontal limits for the opening samples. In native_bee_admission.py the historical managed callbacks also match the sampled positions, phases, free counts and links for these approaches. Phase 4 begins on visits 14 and 15. Y first changes from 240 on visits 15 and 16.
- In the controlled historical .NET comparison, BeeBlader.OnThink calls the void BeeBladerRotor.Emit at frame zero and continues with motion even when all 31 effects are occupied. The body reaches Y=240 without a child. Releasing $1CE8 before visit 2 or 3 produces a rotor on that visit only in the native run. If only the high byte of the last effect header is nonzero, the native 16-bit allocator still rejects it.
- For a controlled upward scan from camera Y=353 to 352, moving from equality at reservation to one pixel past at dispatch releases the native slot on visit 1. The managed actor stays and reserves a rotor. Crossing the other way loses the managed reservation at scan time. The managed first motion check can also select phase 4 on visit 1. With horizontal admission at camera Y=305 instead of 304, the native body at Y=240 falls outside the next update window. The historical managed body continues. These saturation and position controls have no verified ordinary input route.
- The managed rotor requires an alive owner that is not marked for removal until launch. The native attached routine reads the raw saved location and low HP without testing the activity byte or ID. The parent also explicitly clears that saved child record on its distant retirement branch. Reuse of either slot was not observed.
- The existing Intro notes include Rev 1 addresses. This review uses the pinned USA 1.0 bridges and tables. It covers the rotor and the parent branches relevant to ownership. It does not reproduce peripheral contents or validate timing through a live game.
- The rotor can enter its first preamble with a retained +$0B. The parent clears integer coordinates but does not explicitly initialize the counter. A retained five and an in-window zero origin would meet the six test before $F483. The managed motion starts at two with a fresh timer. No default stage trace demonstrates this combination.
- Until a signed speed or coordinate wrap, n detached integrations give a net vertical change of minus (2n + n(n+1)/16) pixels. This agrees with BeeBladerRotorMotion.Advance from initial speed -2 and downward coordinate increments of -32/256. The initial launch call is n=0.
- BeeBladerMotion.Attack allows another deployment when its managed count is below three. The native Y comparison at $82:BA5E uses the byte length produced by $84:A1D0. Two counted peers produce four and already block the request. Slot occupancy and the managed live-content filter can differ. This separate regular child never supplies the rotor pointer.
