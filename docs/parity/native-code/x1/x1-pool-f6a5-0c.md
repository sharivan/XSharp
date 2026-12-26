# X1 — Ordinary Electric Spark and its two secondary shots

On the reviewed X1 image, player weapon ID $0C uses the $80:F6A5 directory. The player selects it with +$33 = $0C and a non-charged request. A primary starts three-pixel horizontal travel, tests the terrain before each step and changes script after the triggering step. A negative +$0F then requests up to two shots of the same ID with subtype 1. The first receives the opposite of the selected velocity pair. Space for only one child therefore changes which trajectory survives. Both child allocations precede release of the primary. The charged selection produces ID $15 through a separate bridge. This pool has no stage-placement family. The direct producer and the recursive split account for uses without any stage tuples.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot at D | +$00 | 1 | Active status. The free search also requires +$01 to be zero. | `80:D3FB`, `82:8343`, `81:93E8`, `83:977C`, `82:83A5` |
| Weapon slot at D | +$01 | 1 | Even phase. The shared response at $84:9EE9 writes four. Shared writes at $84:9E9D and $84:9E7F select six and eight. | `83:965B`, `83:966F`, `83:96A6`, `83:96B2`, `83:96C7`, `83:9725`, `83:975C` |
| Weapon slot at D | +$02 | 1 | Even substate during normal travel. Used as an initialization latch in the terminal phases. | `83:968E`, `83:96A8`, `83:96B6`, `83:96B8`, `83:9703`, `83:9748`, `83:974C` |
| Weapon slot at D | +$03 | 1 | Zero means substate setup is due. Primary and secondary travel increment it. Split setup stores two. | `83:96AA`, `83:96D4`, `83:9705`, `83:9716`, `83:9734` |
| Weapon slot at D | +$04 | 3 | X in 1/256 pixel units. Placement and replication only write the integer word at +$05. | `83:9542`, `83:9707`, `83:973F`, `83:9793`, `83:9795` |
| Weapon slot at D | +$07 | 3 | Y in 1/256 pixel units. Only the integer word at +$08 is copied. | `83:954B`, `83:973F`, `83:9798`, `83:979A` |
| Weapon slot at D | +$0A | 1 | Pool ID $0C for parent and child. | `80:D449`, `81:952C`, `83:9784` |
| Weapon slot at D | +$0B | 1 | Zero primary, one generated child. Any nonzero value takes the secondary route. | `81:93EB`, `83:9677`, `83:9688`, `83:96A0`, `83:978E` |
| Weapon slot at D | +$0E | 1 | Queue byte. Zero after the normal visibility helper requests phase $0A. | `80:D447`, `83:96C1`, `83:96C7` |
| Weapon slot at D | +$0F | 1 | Script marker. Bit seven permits splitting or a terminal exit. | `83:971F`, `83:9756` |
| Weapon slot at D | +$11 | 1 | Attribute byte. Bit six is tested via overflow from BIT on the word at +$10. | `83:9682`, `83:9536`, `83:96DD`, `83:9787`, `83:9789` |
| Weapon slot at D | +$12 | 1 | Cleared during initialization. | `83:9675` |
| Weapon slot at D | +$16 | 1 | Resource selector $47. | `83:969D` |
| Weapon slot at D | +$18 | 1 | Cleared on entry. | `83:9671` |
| Weapon slot at D | +$1A | 2 | Signed X velocity with eight fractional bits. | `83:96E4`, `83:97BA`, `83:97CD`, `83:97E7` |
| Weapon slot at D | +$1C | 2 | Signed upward velocity with eight fractional bits, subtracted from Y. | `83:97C0`, `83:97D7`, `83:97F5`, `83:973F` |
| Weapon slot at D | +$20 | 2 | Short descriptor address $BF34, also the base used for velocity rows. | `83:9695`, `83:97B7` |
| Weapon slot at D | +$22 | 4 | Previous integer X and Y captured during the ordinary pass. | `80:D43D`, `80:D441` |
| Weapon slot at D | +$29 | 2 | Signed X and Y probe bytes. Both start at zero. The second sample changes only the Y byte. | `83:9697`, `83:97FE`, `83:9800` |
| Weapon slot at D | +$2D | 1 | Terrain class retained for the delayed split. The forced primary response explicitly clears it. | `83:96AC`, `83:96FF`, `83:97A8` |
| Weapon slot at D | +$30 | 1 | Interaction gate. Two on setup, zero during travel and one on terminal setup. | `83:9673`, `83:96D6`, `83:9736`, `83:9750`, `83:9767` |
| Weapon slot at D | +$3C | 1 | Pose-dependent byte offset into the two-byte muzzle pairs at $86:BE39. | `81:941E`, `83:9518`, `83:951A`, `83:9526` |
| Player at $0BA8 | +$33 | 1 | Even weapon selection. An energy index is read as a word at the same offset. | `81:94CE`, `81:94D4`, `81:951A` |
| Player at $0BA8 | +$35 | 1 | Active weapon counter $0BDD. Increment once per successful spawn and decrement once per release. | `81:93E6`, `83:977F`, `83:9769` |
| Player at $0BA8 | +$59 | 1 | Pending request. Value four selects the additional debit and +9 adjustment after eligibility checks. | `81:94A5`, `81:94F3`, `81:94F8`, `81:9428` |
| ROM data bank $86 | $BF34 | 52 | Thirteen verified rows of two signed words. Row zero gives (0,2570). Rows 1 and 2 give (1373,686), 3 and 4 give (1373,-686), 5 through 8 give (1490,372), and 9 through 12 give (1490,-372). The first allocation negates both components. | `83:97B7`, `83:97BD`, `83:97CD`, `83:97D7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6BD` | `1D F7` | `80` | `80:F71D` | `80:D44D` | Directory word $F6A5 + 2 * $0C in bank $80. |
| `80:F71E` | `5B 96 83` | encoded | `83:965B` | `80:F71D` | Three-byte operand includes bank $83. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Player allocation call. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Player selection and cost helper. |
| `83:9661` | `6D 96` | `83` | `83:966D` | `83:965D` | Phase $00 initialize. |
| `83:9663` | `B8 96` | `83` | `83:96B8` | `83:965D` | Phase $02 update. |
| `83:9665` | `A0 96` | `83` | `83:96A0` | `83:965D` | Phase $04 external response. |
| `83:9667` | `48 97` | `83` | `83:9748` | `83:965D` | Phase $06 terminal script. |
| `83:9669` | `48 97` | `83` | `83:9748` | `83:965D` | Phase $08 same terminal script. |
| `83:966B` | `67 97` | `83` | `83:9767` | `83:965D` | Phase $0A release. |
| `83:96CA` | `D0 96` | `83` | `83:96D0` | `83:96BA` | Substate $00 primary flight. |
| `83:96CC` | `10 97` | `83` | `83:9710` | `83:96BA` | Substate $02 split delay. |
| `83:96CE` | `30 97` | `83` | `83:9730` | `83:96BA` | Substate $04 secondary flight. |
| `83:9685` | `18 95 83` | encoded | `83:9518` | `83:9684` | Place primary. |
| `83:96BE` | `B4 80 82` | encoded | `82:80B4` | `83:96BD` | Post-substate visibility. |
| `83:96EB` | `07 8F 84` | encoded | `84:8F07` | `83:96EA` | Start primary script. |
| `83:96F0` | `A0 90 84` | encoded | `84:90A0` | `83:96EF` | Initial terrain query. |
| `83:9708` | `3E 82 82` | encoded | `82:823E` | `83:9707` | Horizontal step. |
| `83:970C` | `EA 8E 84` | encoded | `84:8EEA` | `83:970B` | Advance primary script. |
| `83:971B` | `07 8F 84` | encoded | `84:8F07` | `83:971A` | Start split script. |
| `83:9728` | `71 97 83` | encoded | `83:9771` | `83:9727` | Tail jump to secondary producer. |
| `83:972C` | `EA 8E 84` | encoded | `84:8EEA` | `83:972B` | Advance split script. |
| `83:973B` | `07 8F 84` | encoded | `84:8F07` | `83:973A` | Start secondary script. |
| `83:9740` | `0A 82 82` | encoded | `82:820A` | `83:973F` | Two-axis step. |
| `83:9744` | `EA 8E 84` | encoded | `84:8EEA` | `83:9743` | Advance secondary script. |
| `83:9753` | `07 8F 84` | encoded | `84:8F07` | `83:9752` | Start terminal script. |
| `83:975F` | `EA 8E 84` | encoded | `84:8EEA` | `83:975E` | Advance terminal script. |
| `83:9763` | `B4 80 82` | encoded | `82:80B4` | `83:9762` | Terminal visibility. |
| `83:976D` | `A3 83 82` | encoded | `82:83A3` | `83:976C` | Clear the slot. |
| `83:9777` | `3E 83 82` | encoded | `82:833E` | `83:9776` | Search for a secondary slot. |
| `83:9801` | `A0 90 84` | encoded | `84:90A0` | `83:9800` | Second terrain query. |
| `83:97A0` | `A8 97` | `83` | `83:97A8` | `83:979F` | Compute one child velocity pair. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3F3

Normal pass over the eight player weapon slots

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Start at $1228. Each direct page represents one slot.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30          ; Run the slot with 8-bit A and indexes.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip zero status.
80:D3FF   8   8   JSR $D439         ; Save positions and enter the weapon directory.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Add $40 after clearing carry.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Repeat below $1428. A new child later in this pass can be reached before a child in an earlier slot.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Restricted pass and sign gate

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip the empty slot.
80:D41C   8   8   BPL $80:D423      ; Positive status takes the visibility-only path.
80:D41E   8   8   JSR $D443         ; Negative status rejoins after the position saves.
80:D421   8   8   BRA $80:D42B      ; Continue at the common stride.
```

### 80:D423

Restricted visibility check and next slot

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Only negative +$0E invokes the service here.
80:D427   8   8   JSL $8280B4       ; Queue check without actor dispatch.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Visit all eight slots.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Record previous coordinates and dispatch the pool-local ID

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Save the integer X word.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Save integer Y.
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit 7 of the queue flags before the actor runs.
80:D449   8   8   LDA $0A           ; The local ID is shared by primary and secondary shots.
80:D44B   8   8   ASL A             ; Two bytes per word. ID $0C selects byte offset $18.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Fetch a bank $80 target from $F6A5 plus X.
```

### 80:F71D

Bank $80 bridge for slot $0C

```asm
; Source    M   X   Instruction       Interpretation
80:F71D   8   8   JSL $83965B       ; Long call to the ordinary Spark actor. None of the other 29 directory words selects this bridge.
80:F721   8   8   RTS               ; Return to the walker whose JSR preceded the indexed jump.
```

### 82:833B

Allocator success

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and restore 8-bit A while retaining 16-bit X and Y.
82:833D   8  16   RTL
```

### 82:833E

Find a free weapon slot for either firing or splitting

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start the search at the first slot every time.
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; Require the entire status and phase word to be zero.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX               ; Exclude the end address $1428.
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; A = 1 clears Z on exhaustion. No reservation is made by this helper.
82:8357   8  16   RTL
```

### 82:83A3

Clear selected control words on release

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear the status and phase.
82:83A7  16   8   STZ $02           ; Clear both secondary state bytes.
82:83A9  16   8   STZ $0E           ; Clear the queue flags and script marker.
82:83AB  16   8   STZ $2C           ; Clear +$2C and the terrain latch. Coordinates and velocity words survive.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 81:93C0

Request a player shot

```asm
; Source    M   X   Instruction       Interpretation
81:93C0   8   8   JSL $82833E       ; The search leaves 8-bit A and 16-bit indexes on both returns.
```

### 81:93C4

Reject failure or initialize the player shot

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A full pool cancels before the selector runs.
81:93C6   8  16   JSR $94A5         ; Map the pending shot and debit energy.
81:93C9   8  16   BEQ $81:9426      ; The selector can reject the shot by returning Z set.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Record ID plus one, $0D for an ordinary Spark.
81:93CF   8  16   JSR $9FFA         ; Run the player firing helper before activation.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0      ; Skip the auxiliary notification unless bit 6 is set.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD       ; Issue the conditional notification.
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Nonzero player +$3D bypasses activation.
81:93E6   8  16   INC $35           ; Count this shot.
81:93E8   8  16   INC $0000,X       ; Activate the free slot.
81:93EB   8  16   STZ $000B,X       ; Mark a primary.
81:93EE   8  16   JSR $9D3D         ; Continue player firing processing.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y
81:93FA   8  16   BEQ $81:9426      ; Skip pose setup for a zero table entry. $86:BB2C holds 1 for the ordinary Spark index.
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
81:9410   8  16   JSL $848F07       ; Initialize the player firing pose with X saved.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Store the doubled muzzle offset index in the weapon slot.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
81:9426   8  16   SEP #$10
81:9428   8   8   STZ $59           ; Clear the pending request on exit.
81:942A   8   8   RTS
```

### 81:94A5

Request eligibility

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Zero and one bypass the +$7D check.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Other requests proceed only for zero +$7D.
81:94B1   8  16   LDA #$00          ; Reject with Z set.
81:94B3   8  16   RTS
```

### 81:94B4

Convert the even weapon selection to a pool ID

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the free slot in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y       ; Write the initial default weapon value.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE      ; Skip the fallback for zero +$55.
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE      ; A nonzero +$63 also skips it.
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Keep the default for selector zero.
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Word index from +$33 assumes the adjacent high byte is zero for $000C.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; Reject when energy bits $3F00 are all clear.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; For $000C the base cost is $0100 at $86:BA9E.
81:94E5  16  16   BPL $81:94EA      ; Clamp a negative remainder to zero.
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Restore the two high bits and save.
81:94F0  16  16   STZ $0004         ; Start with no charged ID offset.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only pending value 4 incurs a second debit and changes the ID.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; Additional cost $0100 at $86:BAB0 for this selector.
81:9507  16  16   BPL $81:950C      ; Clamp again before setting the high bits.
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Charged shots add nine.
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524      ; Only selector 2 has this extra subtype clear.
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Halve the even selector.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004
81:952C   8  16   STA $000A,Y       ; Store ($0C / 2) + 6 = $0C, or $15 with the extra nine.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; Return the slot in X.
81:9533   8  16   SEP #$20
81:9535   8  16   RTS
```

### 83:965B

Dispatch by phase with 8-bit registers

```asm
; Source    M   X   Instruction       Interpretation
83:965B   8   8   LDX $01           ; Use the even byte offset directly.
83:965D   8   8   JSR ($9661,X)     ; Call through bank $83. Entries $06 and $08 alias.
83:9660   8   8   RTL               ; Return to the $80 bridge.
```

### 83:966D

Initialize primary or secondary

```asm
; Source    M   X   Instruction       Interpretation
83:966D   8   8   LDA #$02
83:966F   8   8   STA $01           ; Next phase $02.
83:9671   8   8   STZ $18
83:9673   8   8   STA $30           ; Set +$30 to two while initializing.
83:9675   8   8   STZ $12
83:9677   8   8   LDA $0B
83:9679   8   8   BNE $83:9688      ; A child keeps the attributes and position supplied by its parent.
83:967B   8   8   LDA $0BB9
83:967E   8   8   AND #$70
83:9680   8   8   ORA #$06
83:9682   8   8   STA $11           ; Keep player bits $70 and add low bits $06.
83:9684   8   8   JSL $839518       ; Place the primary relative to the player.
83:9688   8   8   LDA $0B
83:968A   8   8   BEQ $83:9690      ; The primary retains its cleared secondary state.
83:968C   8   8   LDA #$04
83:968E   8   8   STA $02           ; Substate $04 uses the velocities supplied during splitting.
83:9690   8   8   REP #$20
83:9692  16   8   LDA #$BF34
83:9695  16   8   STA $20           ; Install $BF34 as a short descriptor address.
83:9697  16   8   STZ $29           ; Zero both probe offsets.
83:9699  16   8   SEP #$20
83:969B   8   8   LDA #$47
83:969D   8   8   STA $16           ; Select resource $47.
83:969F   8   8   RTS
```

### 83:9518

Place the shot using the player pose

```asm
; Source    M   X   Instruction       Interpretation
83:9518   8   8   LDX $3C           ; Read the doubled offset without scaling it again.
83:951A   8   8   LDA $BE39,X
83:951D   8   8   STA $0000         ; Zero-extend the horizontal distance in scratch.
83:9520   8   8   STZ $0001
83:9523   8   8   STZ $0003
83:9526   8   8   LDA $BE3A,X
83:9529   8   8   STA $0002
83:952C   8   8   BPL $83:9531      ; Sign-extend the vertical displacement.
83:952E   8   8   DEC $0003
83:9531   8   8   REP #$20
83:9533  16   8   LDA $0000
83:9536  16   8   BIT $10
83:9538  16   8   BVS $83:953E      ; Keep positive X for bit 6 of +$11, otherwise negate it.
83:953A  16   8   EOR #$FFFF
83:953D  16   8   INC A
83:953E  16   8   CLC
83:953F  16   8   ADC $0BAD
83:9542  16   8   STA $05           ; Write player X plus the directed offset.
83:9544  16   8   LDA $0BB0
83:9547  16   8   CLC
83:9548  16   8   ADC $0002
83:954B  16   8   STA $08           ; Write player Y plus signed displacement.
83:954D  16   8   SEP #$20
83:954F   8   8   RTL
```

### 83:96A0

Forced response of a primary

```asm
; Source    M   X   Instruction       Interpretation
83:96A0   8   8   LDA $0B
83:96A2   8   8   BNE $83:96B0      ; Use a different restart for a child.
83:96A4   8   8   LDA #$02
83:96A6   8   8   STA $01           ; Resume phase two.
83:96A8   8   8   STA $02           ; Switch directly to the split setup.
83:96AA   8   8   STZ $03           ; Rearm substate initialization.
83:96AC   8   8   STZ $2D           ; Force row zero even without a terrain trigger.
83:96AE   8   8   BRA $83:96B8      ; Enter the substate immediately.
```

### 83:96B0

Forced response of a secondary

```asm
; Source    M   X   Instruction       Interpretation
83:96B0   8   8   LDA #$02
83:96B2   8   8   STA $01           ; Resume updates.
83:96B4   8   8   LDA #$04
83:96B6   8   8   STA $02           ; Select secondary travel, preserving +$03 and velocity.
```

### 83:96B8

Run one substate then check visibility

```asm
; Source    M   X   Instruction       Interpretation
83:96B8   8   8   LDX $02
83:96BA   8   8   JSR ($96CA,X)     ; Select a word by even byte offset in bank $83.
83:96BD   8   8   JSL $8280B4       ; The split also returns here after the child loop.
83:96C1   8   8   LDA $0E
83:96C3   8   8   BNE $83:96C9      ; Any nonzero queue byte preserves the selected phase.
83:96C5   8   8   LDA #$0A
83:96C7   8   8   STA $01           ; Schedule release on a later dispatch if the byte is zero.
83:96C9   8   8   RTS
```

### 83:96D0

Start horizontal flight without moving yet

```asm
; Source    M   X   Instruction       Interpretation
83:96D0   8   8   LDX $03
83:96D2   8   8   BNE $83:96EF      ; Subsequent calls sample terrain.
83:96D4   8   8   INC $03
83:96D6   8   8   STZ $30           ; Clear the interaction gate.
83:96D8   8   8   REP #$21
83:96DA  16   8   LDA #$0300
83:96DD  16   8   BIT $10
83:96DF  16   8   BVS $83:96E4      ; The word test uses bit 6 of +$11.
83:96E1  16   8   LDA #$FD00
83:96E4  16   8   STA $1A           ; Horizontal velocity is +$0300 for a set bit and -$0300 otherwise.
83:96E6  16   8   SEP #$20
83:96E8   8   8   LDA #$00
83:96EA   8   8   JSL $848F07       ; Set script zero, then return before integration.
83:96EE   8   8   RTS
```

### 83:96EF

Probe at the old position and always finish the step

```asm
; Source    M   X   Instruction       Interpretation
83:96EF   8   8   JSL $8490A0       ; Sample terrain before changing coordinates.
83:96F3   8   8   CMP #$34
83:96F5   8   8   BCS $83:96FF      ; Values $34 and above initiate a split.
83:96F7   8   8   CMP #$0D
83:96F9   8   8   BCS $83:9707      ; Skip $0D through $33.
83:96FB   8   8   CMP #$01
83:96FD   8   8   BCC $83:9707      ; Zero also passes through.
83:96FF   8   8   STA $2D           ; Latch $01 through $0C or $34 and above.
83:9701   8   8   LDA #$02
83:9703   8   8   STA $02           ; Select split delay.
83:9705   8   8   STZ $03           ; Reset its initialization byte.
83:9707   8   8   JSL $82823E       ; Include the triggering step in the eventual spawn position.
83:970B   8   8   JSL $848EEA       ; Advance the active script.
83:970F   8   8   RTS
```

### 83:9710

Start split script

```asm
; Source    M   X   Instruction       Interpretation
83:9710   8   8   LDX $03
83:9712   8   8   BNE $83:971F      ; Once initialized, poll the marker.
83:9714   8   8   LDA #$02
83:9716   8   8   STA $03           ; Latch two.
83:9718   8   8   LDA #$01
83:971A   8   8   JSL $848F07       ; Select script one and return without movement.
83:971E   8   8   RTS
```

### 83:971F

Wait for the split marker

```asm
; Source    M   X   Instruction       Interpretation
83:971F   8   8   LDA $0F
83:9721   8   8   BPL $83:972B      ; A clear sign bit only advances the script.
83:9723   8   8   LDA #$0A
83:9725   8   8   STA $01           ; Queue parent release before attempting allocation.
83:9727   8   8   JML $839771       ; Tail jump. The child loop returns via RTS to $83:96BD.
```

### 83:972B

Hold position

```asm
; Source    M   X   Instruction       Interpretation
83:972B   8   8   JSL $848EEA       ; Advance the script after testing the marker.
83:972F   8   8   RTS
```

### 83:9730

Arm secondary travel

```asm
; Source    M   X   Instruction       Interpretation
83:9730   8   8   LDX $03
83:9732   8   8   BNE $83:973F      ; Skip initialization if already armed.
83:9734   8   8   INC $03
83:9736   8   8   STZ $30           ; Clear the gate without changing either velocity.
83:9738   8   8   LDA #$00
83:973A   8   8   JSL $848F07       ; Select script zero and wait until the next update to move.
83:973E   8   8   RTS
```

### 83:973F

Integrate secondary position

```asm
; Source    M   X   Instruction       Interpretation
83:973F   8   8   JSL $82820A       ; Add horizontal and subtract vertical velocity without a local terrain check.
83:9743   8   8   JSL $848EEA       ; Advance script after movement.
83:9747   8   8   RTS
```

### 83:9748

Shared terminal phases $06 and $08

```asm
; Source    M   X   Instruction       Interpretation
83:9748   8   8   LDX $02
83:974A   8   8   BNE $83:9756      ; Only zero +$02 starts script one.
83:974C   8   8   INC $02
83:974E   8   8   LDA #$01
83:9750   8   8   STA $30           ; Set the interaction gate to one.
83:9752   8   8   JSL $848F07       ; Start script one.
83:9756   8   8   LDA $0F
83:9758   8   8   BPL $83:975E      ; Wait for the sign marker.
83:975A   8   8   LDA #$0A
83:975C   8   8   STA $01           ; Schedule release without spawning.
83:975E   8   8   JSL $848EEA       ; Advance even on the marked update.
83:9762   8   8   JSL $8280B4       ; Perform the visibility check before returning.
83:9766   8   8   RTS
```

### 83:9767

Retire one counted shot

```asm
; Source    M   X   Instruction       Interpretation
83:9767   8   8   INC $30           ; Increment the gate.
83:9769   8   8   DEC $0BDD         ; Remove one from player +$35.
83:976C   8   8   JSL $8283A3       ; Clear slot control words.
83:9770   8   8   RTS
```

### 83:9771

Request two secondary shots in descending Y order

```asm
; Source    M   X   Instruction       Interpretation
83:9771   8   8   REP #$10
83:9773   8  16   LDY #$0001        ; Y = 1 first, then zero. The primary still occupies a slot.
83:9776   8  16   JSL $82833E       ; Find the first free slot from $1228.
83:977A   8  16   BNE $83:97A5      ; Stop on failure without rolling back the first child.
83:977C   8  16   INC $0000,X       ; Mark each success active.
83:977F   8  16   INC $0BDD         ; Count each child separately.
83:9782   8  16   LDA #$0C
83:9784   8  16   STA $000A,X       ; Use the same $0C bridge.
83:9787   8  16   LDA $11
83:9789   8  16   STA $0011,X       ; Copy attributes.
83:978C   8  16   LDA #$01
83:978E   8  16   STA $000B,X       ; Set subtype one to bypass player placement and further splitting.
83:9791   8  16   REP #$20
83:9793  16  16   LDA $05
83:9795  16  16   STA $0005,X       ; Copy integer X only.
83:9798  16  16   LDA $08
83:979A  16  16   STA $0008,X       ; Copy integer Y only.
83:979D  16  16   SEP #$20
83:979F   8  16   JSR $97A8         ; Compute paired velocities with 16-bit indexes.
83:97A2   8  16   DEY
83:97A3   8  16   BPL $83:9776      ; Repeat for Y = 0.
83:97A5   8  16   SEP #$10          ; Restore 8-bit indexes before returning.
83:97A7   8   8   RTS
```

### 83:97A8

Choose a signed velocity pair

```asm
; Source    M   X   Instruction       Interpretation
83:97A8   8  16   LDA $2D
83:97AA   8  16   CMP #$34
83:97AC   8  16   BCS $83:97DD      ; High classes use vertical motion or a second probe.
83:97AE   8  16   PHY               ; Save the allocation index while indexing by terrain.
83:97AF   8  16   REP #$20
83:97B1  16  16   AND #$00FF
83:97B4  16  16   ASL A
83:97B5  16  16   ASL A             ; Multiply the zero-extended class by four.
83:97B6  16  16   TAY
83:97B7  16  16   LDA $BF34,Y       ; Read signed X from the first word.
83:97BA  16  16   STA $001A,X
83:97BD  16  16   LDA $BF36,Y       ; Read upward velocity from the next word.
83:97C0  16  16   STA $001C,X
83:97C3  16  16   PLY
83:97C4  16  16   BEQ $83:97DA      ; The second child keeps the pair.
83:97C6  16  16   LDA $001A,X
83:97C9  16  16   EOR #$FFFF
83:97CC  16  16   INC A
83:97CD  16  16   STA $001A,X       ; The first child negates X.
83:97D0  16  16   LDA $001C,X
83:97D3  16  16   EOR #$FFFF
83:97D6  16  16   INC A
83:97D7  16  16   STA $001C,X       ; Negate its Y component too.
83:97DA  16  16   SEP #$20
83:97DC   8  16   RTS
```

### 83:97DD

Default vertical pair for high classes

```asm
; Source    M   X   Instruction       Interpretation
83:97DD   8  16   CMP #$39
83:97DF   8  16   BEQ $83:97FB      ; Class $39 resamples above the origin.
83:97E1   8  16   CMP #$3A
83:97E3   8  16   BEQ $83:97FB      ; Class $3A does the same.
83:97E5   8  16   REP #$20
83:97E7  16  16   STZ $001A,X       ; Other high classes have zero X velocity.
83:97EA  16  16   LDA #$0600
83:97ED  16  16   CPY #$0000
83:97F0  16  16   BEQ $83:97F5      ; Y = 0 travels upward by six pixels per update.
83:97F2  16  16   LDA #$FA00
83:97F5  16  16   STA $001C,X       ; The first child gets $FA00 and travels down.
83:97F8  16  16   SEP #$20
83:97FA   8  16   RTS
```

### 83:97FB

Resolve a slope base through a second sample

```asm
; Source    M   X   Instruction       Interpretation
83:97FB   8  16   PHY
83:97FC   8  16   LDA #$F0
83:97FE   8  16   STA $2A           ; Write -16 to the parent vertical probe displacement.
83:9800   8  16   JSL $8490A0       ; Sample above the current parent position for this allocation.
83:9804   8  16   PLY
83:9805   8  16   BRA $83:97AE      ; Go directly to indexing. The original class filter does not run again.
```

## Sources

- `docs/development/player-weapons.md`
- `docs/bosses/encounters/X1-ArmoredArmadillo.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`

## Open questions

- The XSharp weapon notes defer Electric Spark. The X1 menu and Armadillo receiver identify it, with receiver damage 3 and 6 for ordinary and charged attacks. The inspected XSharp player and weapon paths and HunterBaseStudio MMX1 sources did not establish a corresponding firing and split controller. Receiver damage alone cannot establish projectile parity.
- Absolute data addresses assume the normal $86 data bank set at $80:801B. The $83 program bank supplies the state tables. The secondary probe after class $39 or $3A bypasses the initial filter. Its reachable class range and any rows above $0C remain unresolved.
- The shared interaction code can request phases $04, $06 and $08. Exact hit eligibility for this weapon, script duration to the sign marker, queue capacity and live update timing remain unverified. The decode covers the ordinary actor and its children. Charged $15 has its own entry at $83:A0DA.
