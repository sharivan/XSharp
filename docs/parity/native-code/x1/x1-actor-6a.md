# X1 — Actor $6A and the shared three-child limit of creator $68

X1 USA 1.0, revision byte zero, profile 449A00631208FBCC8D58209E66D0D488674B7FB1. No type 3 ID $6A placements occur in the 13 stage streams. The creator $68 does have two, both in stage $0C. Decimal (stage,index,type,id,parameter,x,y) tuples are (12,0,3,104,64,94,1064) at $85:A56E and (12,4,3,104,0,162,1384) at $85:A58C. Both also appear in 12.xlevel. At $88:D8DC each creator attempts a spawn every 100 active phase-two updates, counting every occupied $6A in the shared 15-slot pool. The three-child limit and a failed allocation each cost a full interval. The child takes its initial attributes, metadata and integer origin directly from its creator. It waits for a program flag, descends vertically, then gains lateral motion and tests for ground before switching to a wall-reversing phase. An implementation must retain slot order and residual fractions. CameraEventSpawner.cs already models the pool geometry and fraction reuse. BaseEngine.cs falls through to null after the $67 case in the reviewed factory.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $6A at $0E68 + $40 * slot | +$00 | 1 | Activity. The dispatcher tests a byte while counting and allocation test the word including phase. | `80:D508`, `88:D8E8`, `88:D911` |
| Actor $6A at $0E68 + $40 * slot | +$01 | 1 | Even phase byte indexes five program-bank words. | `88:D93B`, `88:D9D9`, `88:DA13`, `88:DA51`, `88:DA97` |
| Actor $6A at $0E68 + $40 * slot | +$02 | 1 | Auxiliary byte controlling the fatal shift magnitude. No local assignment before this comparison. | `88:D956`, `88:D972` |
| Actor $6A at $0E68 + $40 * slot | +$04 | 3 | 16.8 X. Integer part starts at +$05. Publication leaves the low fraction in the reused slot. | `88:D92C`, `88:D9F9`, `88:DA03`, `88:DAA0` |
| Actor $6A at $0E68 + $40 * slot | +$07 | 3 | 16.8 Y. Integer part starts at +$08. Publication preserves its fraction. | `88:D931`, `88:D9CC`, `88:DA1C`, `88:DA68` |
| Actor $6A at $0E68 + $40 * slot | +$0A | 1 | Table-local actor ID $6A written by $68. | `80:D556`, `88:D8EF`, `88:D916` |
| Actor $6A at $0E68 + $40 * slot | +$0E | 1 | Visibility from the last submission. Bit 7 clears at dispatch. Bit 0 survives until the next submission. | `80:D554`, `88:D944`, `88:D9A6` |
| Actor $6A at $0E68 + $40 * slot | +$0F | 1 | Program flags. Bit 7 releases the wait after a program step. | `88:D9E6`, `88:D9E8` |
| Actor $6A at $0E68 + $40 * slot | +$11 | 1 | Inherited attributes. Bit 6 selects positive motion and displacement. Bits 1 to 3 can be cleared for one hit response. | `88:D925`, `88:D942`, `88:D99A`, `88:DAB9`, `88:DAC7` |
| Actor $6A at $0E68 + $40 * slot | +$12 | 1 | Visibility queue byte offset four. | `88:D9C6`, `88:D9A6` |
| Actor $6A at $0E68 + $40 * slot | +$16 | 1 | Program group copied from $68. The nominal $6A profile row is bypassed. | `88:D920`, `88:D9DD` |
| Actor $6A at $0E68 + $40 * slot | +$18 | 1 | Inherited lookup result from the creator. | `88:D919`, `88:D91B` |
| Actor $6A at $0E68 + $40 * slot | +$1A | 2 | Signed 8.8 horizontal velocity. | `88:DA42`, `88:DA85`, `88:DA8C`, `88:DAC0`, `88:DACE` |
| Actor $6A at $0E68 + $40 * slot | +$1C | 2 | Signed 8.8 vertical velocity subtracted from Y. | `88:DA08`, `88:DA1C`, `88:DA5A` |
| Actor $6A at $0E68 + $40 * slot | +$1E | 2 | Separate unsigned decrements, vertical then horizontal. Only the first is explicitly set by the child. | `88:DA4D`, `88:DA5A` |
| Actor $6A at $0E68 + $40 * slot | +$20 | 2 | Descriptor address in assumed DBR $86. Records at $D802, $D80C, $D816 are ten bytes apart. Horizontal and vertical terrain extents at record offsets seven and eight are (6,6), (5,9), (7,6) respectively. | `88:D9D3`, `88:DA0D`, `88:DA47`, `88:DA91`, `88:DAA4` |
| Actor $6A at $0E68 + $40 * slot | +$22 | 4 | Saved integer X and Y used by the terrain resolver. | `80:D54A`, `80:D54E`, `88:DA5E` |
| Actor $6A at $0E68 + $40 * slot | +$26 | 1 | Contact damage parameter two. | `88:D9BE`, `88:D99C` |
| Actor $6A at $0E68 + $40 * slot | +$27 | 1 | Initial HP two, subject to the weapon scan mask. | `88:D9BC`, `88:D944` |
| Actor $6A at $0E68 + $40 * slot | +$28 | 1 | Weapon response selector three. | `88:D9C2`, `88:D944` |
| Actor $6A at $0E68 + $40 * slot | +$2B | 1 | Resolved contacts. Masks $01 right, $02 left, $04 ground. | `88:DA74`, `88:DA76`, `88:DAAC`, `88:DAAE`, `88:DAB2` |
| Actor $6A at $0E68 + $40 * slot | +$30 | 1 | Attack inhibit cleared at initialization. | `88:D9C8`, `88:D944` |
| Actor $6A at $0E68 + $40 * slot | +$34 | 1 | Cache of attribute mask $0E. Restored with TSB after every phase. | `88:D9B8`, `88:D940`, `88:D942` |
| Actor $6A at $0E68 + $40 * slot | +$35 | 2 | Starting integer Y for the two unsigned displacement gates. | `88:D9CE`, `88:DA29`, `88:DA6B` |
| Creator $68 | +$01 | 1 | Creator selector zero or two. | `88:D8A2`, `88:D8CF` |
| Creator $68 | +$0B | 1 | Placement parameter ORed into the inherited attributes. | `88:D8C9`, `88:D8CB` |
| Creator $68 | +$0C | 2 | Optional placement link cleared through the linked release entry. | `88:D8AD` |
| Creator $68 | +$33 | 1 | Countdown reloaded to $64 after every attempt. | `88:D8D3`, `88:D8DC`, `88:D938` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Occupied actor dispatcher. |
| `80:F9C7` | `D9 FB` | `80` | `80:FBD9` | `80:D55A` | ID $6A uses $80:F8F3 + $D4. |
| `80:FBDA` | `3B D9 88` | encoded | `88:D93B` | `80:FBD9` | Long operand for actor $6A. |
| `80:F9C3` | `CF FB` | `80` | `80:FBCF` | `80:D55A` | ID $68 uses $80:F8F3 + $D0. |
| `80:FBD0` | `A2 D8 88` | encoded | `88:D8A2` | `80:FBCF` | Long operand for actor $68. |
| `88:D8B5` | `B9 D8` | `88` | `88:D8B9` | `88:D8A4` | Creator initialization. |
| `88:D8B7` | `DC D8` | `88` | `88:D8DC` | `88:D8A4` | Creator countdown and publication. |
| `88:D8A8` | `6E 80 82` | encoded | `82:806E` | `88:D8A7` | Camera envelope. |
| `88:D8AE` | `87 83 82` | encoded | `82:8387` | `88:D8AD` | Linked removal. |
| `88:D8B2` | `B4 80 82` | encoded | `82:80B4` | `88:D8B1` | Visibility submission. |
| `88:D8BA` | `7D 82 82` | encoded | `82:827D` | `88:D8B9` | Shared creator initializer. |
| `88:D8D8` | `07 8F 84` | encoded | `84:8F07` | `88:D8D7` | Program selection. |
| `88:D90C` | `21 83 82` | encoded | `82:8321` | `88:D90B` | First free actor search. |
| `88:D9AA` | `B4 D9` | `88` | `88:D9B4` | `88:D93D` | Phase 0. Initialize. |
| `88:D9AC` | `E2 D9` | `88` | `88:D9E2` | `88:D93D` | Phase 2. Wait for program flag. |
| `88:D9AE` | `1C DA` | `88` | `88:DA1C` | `88:D93D` | Phase 4. Descend vertically. |
| `88:D9B0` | `5A DA` | `88` | `88:DA5A` | `88:D93D` | Phase 6. Move with acceleration and check ground. |
| `88:D9B2` | `A0 DA` | `88` | `88:DAA0` | `88:D93D` | Phase 8. Move sideways and reverse. |
| `88:D945` | `43 9B 84` | encoded | `84:9B43` | `88:D944` | Weapon status. |
| `88:D94D` | `AB A4 84` | encoded | `84:A4AB` | `88:D94C` | Centered effect. |
| `88:D991` | `7F A3 84` | encoded | `84:A37F` | `88:D990` | Drop selector. |
| `88:D995` | `98 83 82` | encoded | `82:8398` | `88:D994` | Unlinked removal. |
| `88:D99D` | `03 9B 84` | encoded | `84:9B03` | `88:D99C` | Body contact. |
| `88:D9A1` | `6E 80 82` | encoded | `82:806E` | `88:D9A0` | Camera envelope. |
| `88:D9A7` | `B4 80 82` | encoded | `82:80B4` | `88:D9A6` | Visibility tail. |
| `88:D9DE` | `07 8F 84` | encoded | `84:8F07` | `88:D9DD` | Start program. |
| `88:DA18` | `07 8F 84` | encoded | `84:8F07` | `88:DA17` | Start program. |
| `88:DA56` | `07 8F 84` | encoded | `84:8F07` | `88:DA55` | Start program. |
| `88:DA9C` | `07 8F 84` | encoded | `84:8F07` | `88:DA9B` | Start program. |
| `88:D9E3` | `EA 8E 84` | encoded | `84:8EEA` | `88:D9E2` | Advance program. |
| `88:DA21` | `EA 8E 84` | encoded | `84:8EEA` | `88:DA20` | Advance program. |
| `88:DA63` | `EA 8E 84` | encoded | `84:8EEA` | `88:DA62` | Advance program. |
| `88:DAA9` | `EA 8E 84` | encoded | `84:8EEA` | `88:DAA8` | Advance program. |
| `88:DA1D` | `5D 82 82` | encoded | `82:825D` | `88:DA1C` | Vertical integration. |
| `88:DA5B` | `74 81 82` | encoded | `82:8174` | `88:DA5A` | Accelerated integration. |
| `88:DA5F` | `BE 91 84` | encoded | `84:91BE` | `88:DA5E` | Terrain resolution. |
| `88:DAA5` | `BE 91 84` | encoded | `84:91BE` | `88:DAA4` | Terrain resolution. |
| `88:DAA1` | `3E 82 82` | encoded | `82:823E` | `88:DAA0` | Horizontal integration. |
| `88:D9D1` | `02 D8` | `86` | `86:D802` | `88:D9D0` | Immediate word for the initial descriptor. Assumes DBR $86. |
| `88:DA0B` | `0C D8` | `86` | `86:D80C` | `88:DA0A` | Immediate word for the vertical descriptor. Assumes DBR $86. |
| `88:DA45` | `02 D8` | `86` | `86:D802` | `88:DA44` | Immediate word for the accelerated descriptor. Assumes DBR $86. |
| `88:DA8F` | `16 D8` | `86` | `86:D816` | `88:DA8E` | Immediate word for the horizontal descriptor. Assumes DBR $86. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Ordinary actor pass. REP selects 16-bit A for each direct page change. SEP selects M8/X8 for the dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at the first of 15 direct pages.
80:D505  16   8   TCD               ; Assign D to this actor.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip a zero activity byte.
80:D50C   8   8   JSR $D546         ; Call the dispatcher.
80:D50F   8   8   REP #$21          ; Widen A and clear carry.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance $40 bytes from the processed D.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Repeat below $1228. A child placed above its creator can run in this pass, a lower slot has already been visited.
80:D51A  16   8   SEP #$30          ; Leave A and indexes narrow.
80:D51C   8   8   RTS
```

### 80:D546

Snapshot integer coordinates and dispatch by actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Remove only bit 7 so low visibility bits survive for hit checks.
80:D556   8   8   LDA $0A           ; Read the table-local ID.
80:D558   8   8   ASL A             ; Double it in byte mode.
80:D559   8   8   TAX               ; Transfer the byte displacement.
80:D55A   8   8   JMP ($F8F3,X)     ; Fetch a 16-bit target from bank $80 without a local bounds check.
```

### 80:FBD9

Actor $6A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD9   8   8   JSL $88D93B       ; Call bank $88.
80:FBDD   8   8   RTS               ; Return to the actor loop.
```

### 80:FBCF

Actor $68 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCF   8   8   JSL $88D8A2       ; Call bank $88.
80:FBD3   8   8   RTS               ; Return to the actor loop.
```

### 88:D8A2

Placed creator $68 runs its phase before testing the camera envelope.

```asm
; Source    M   X   Instruction       Interpretation
88:D8A2   8   8   LDX $01           ; Use the even phase as a byte offset.
88:D8A4   8   8   JSR ($D8B5,X)     ; Select one of two bank $88 words.
88:D8A7   8   8   JSL $82806E       ; Check the origin after any creation attempt.
88:D8AB   8   8   BCC $88:D8B1      ; Carry clear keeps the creator.
88:D8AD   8   8   JML $828387       ; Outside, release through the placement-aware path. A nonzero +$0C names the byte to clear in bank $7E.
```

### 88:D8B1

Creator visibility tail.

```asm
; Source    M   X   Instruction       Interpretation
88:D8B1   8   8   JML $8280B4       ; Update visibility and attempt queue admission.
```

### 88:D8B9

Initialize the creator and seed the 100-update delay.

```asm
; Source    M   X   Instruction       Interpretation
88:D8B9   8   8   JSL $82827D       ; Initialize the creator. With DBR $86, ($68-1)*2 selects $86:A6B2, giving +$16=$2C and index $2A into the runtime +$18 and +$11 lookup arrays.
88:D8BD   8   8   LDA #$01
88:D8BF   8   8   STA $27           ; Set HP to one.
88:D8C1   8   8   STA $30           ; Set attack inhibit.
88:D8C3   8   8   LDA #$06
88:D8C5   8   8   STA $12           ; Queue offset six.
88:D8C7   8   8   STZ $28           ; Clear the response row.
88:D8C9   8   8   LDA $0B           ; Fetch the placement parameter.
88:D8CB   8   8   TSB $11           ; OR $40 or zero into the existing attributes.
88:D8CD   8   8   LDA #$02
88:D8CF   8   8   STA $01           ; Arm phase two.
88:D8D1   8   8   LDA #$64
88:D8D3   8   8   STA $33           ; Write decimal 100.
88:D8D5   8   8   LDA #$06
88:D8D7   8   8   JSL $848F07       ; Start program six.
88:D8DB   8   8   RTS
```

### 88:D8DC

Only a transition to zero triggers the scan.

```asm
; Source    M   X   Instruction       Interpretation
88:D8DC   8   8   DEC $33           ; Decrement one byte. Unexpected zero underflows to $FF.
88:D8DE   8   8   BNE $88:D93A      ; Nonzero returns directly.
```

### 88:D8E0

Scan all actor slots. D stays on the creator.

```asm
; Source    M   X   Instruction       Interpretation
88:D8E0   8   8   REP #$30
88:D8E2  16  16   LDY #$0000        ; Y counts $6A across creators.
88:D8E5  16  16   LDX #$0E68        ; Start at the first actor.
88:D8E8  16  16   LDA $0000,X       ; Test activity and phase together.
88:D8EB  16  16   BEQ $88:D8F9      ; Skip an all-zero word.
```

### 88:D8ED

Compare the ID byte in a nonempty slot.

```asm
; Source    M   X   Instruction       Interpretation
88:D8ED  16  16   SEP #$20
88:D8EF   8  16   LDA $000A,X       ; Read the ID at X.
88:D8F2   8  16   CMP #$6A          ; Look for $6A.
88:D8F4   8  16   REP #$20          ; Restore wide A without disturbing Z.
88:D8F6  16  16   BNE $88:D8F9      ; Skip nonmatches.
88:D8F8  16  16   INY               ; Count one more child.
```

### 88:D8F9

Request a free slot only below the cap.

```asm
; Source    M   X   Instruction       Interpretation
88:D8F9  16  16   TXA
88:D8FA  16  16   CLC
88:D8FB  16  16   ADC #$0040        ; Advance one $40-byte actor.
88:D8FE  16  16   TAX
88:D8FF  16  16   CMP #$1228
88:D902  16  16   BCC $88:D8E8      ; Continue through $11E8.
88:D904  16  16   SEP #$20
88:D906   8  16   CPY #$0003        ; Compare the 16-bit count with three.
88:D909   8  16   BCS $88:D934      ; At or above the cap, reload the full delay.
88:D90B   8  16   JSL $828321       ; Search from $0E68 in strides of $40 for the first zero word below $1228. Returns M8/X16, Z set on success.
88:D90F   8  16   BNE $88:D934      ; Exhaustion also consumes the attempt.
```

### 88:D911

Publish a new child into slot X.

```asm
; Source    M   X   Instruction       Interpretation
88:D911   8  16   INC $0000,X       ; Increment activity to one. Phase stays zero.
88:D914   8  16   LDA #$6A
88:D916   8  16   STA $000A,X       ; Set ID $6A.
88:D919   8  16   LDA $18
88:D91B   8  16   STA $0018,X       ; Copy +$18.
88:D91E   8  16   LDA $16
88:D920   8  16   STA $0016,X       ; Copy +$16.
88:D923   8  16   LDA $11
88:D925   8  16   STA $0011,X       ; Inherit all attributes, including direction.
88:D928   8  16   REP #$20
88:D92A  16  16   LDA $05
88:D92C  16  16   STA $0005,X       ; Copy integer X only.
88:D92F  16  16   LDA $08
88:D931  16  16   STA $0008,X       ; Copy integer Y only. No fractions, owner pointer or event link are written.
```

### 88:D934

Normalize widths. Successful publication reaches SEP with M16. Both failure branches enter with M8.

```asm
; Source    M   X   Instruction       Interpretation
88:D934  16  16   SEP #$30          ; Force A and indexes back to eight bits.
```

### 88:D936

Reload on success, cap or exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
88:D936   8   8   LDA #$64
88:D938   8   8   STA $33           ; Schedule the next attempt in 100 active updates.
88:D93A   8   8   RTS               ; Return to the creator's camera check.
```

### 88:D93B

Child $6A. Dispatch by an unscaled even offset under M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
88:D93B   8   8   LDX $01           ; Read phase directly.
88:D93D   8   8   JSR ($D9AA,X)     ; Call one of five bank $88 words without bounds checking.
```

### 88:D940

Run this common tail after every phase. The negative hit path stages an effect before adjusting X.

```asm
; Source    M   X   Instruction       Interpretation
88:D940   8   8   LDA $34
88:D942   8   8   TSB $11           ; OR back cached bits $0E.
88:D944   8   8   JSL $849B43       ; Weapon scan masks HP with $7F and requires HP, clear +$30 and prior visibility.
88:D948   8   8   BEQ $88:D99C      ; Zero goes straight to body contact.
88:D94A   8   8   BPL $88:D998      ; Positive result clears attribute bits for this update.
88:D94C   8   8   JSL $84A4AB       ; Request centered effect $02 at the current origin. Allocation failure still allows the next step.
88:D950   8   8   LDA $11
88:D952   8   8   AND #$40
88:D954   8   8   BNE $88:D972      ; Set direction bit takes the additive path.
88:D956   8   8   LDA $02
88:D958   8   8   CMP #$02          ; Compare +$02 as a byte before widening A.
88:D95A   8   8   REP #$20
88:D95C  16   8   BCS $88:D968      ; At least two reduces the shift to six.
88:D95E  16   8   LDA $05
88:D960  16   8   SEC
88:D961  16   8   SBC #$000A
88:D964  16   8   STA $05           ; Subtract ten from integer X.
88:D966  16   8   BRA $88:D98C      ; Join the row-five selector.
```

### 88:D968

Smaller negative displacement.

```asm
; Source    M   X   Instruction       Interpretation
88:D968  16   8   LDA $05
88:D96A  16   8   SEC
88:D96B  16   8   SBC #$0006
88:D96E  16   8   STA $05           ; Subtract six from integer X.
88:D970  16   8   BRA $88:D98C      ; Join selection.
```

### 88:D972

Positive displacement. This branch begins with A8.

```asm
; Source    M   X   Instruction       Interpretation
88:D972   8   8   LDA $02
88:D974   8   8   CMP #$02          ; Use the same auxiliary byte threshold.
88:D976   8   8   REP #$20
88:D978  16   8   BCS $88:D984      ; At least two selects six.
88:D97A  16   8   LDA $05
88:D97C  16   8   CLC
88:D97D  16   8   ADC #$000A
88:D980  16   8   STA $05           ; Add ten to integer X.
88:D982  16   8   BRA $88:D98C      ; Join selection.
```

### 88:D984

Smaller positive displacement.

```asm
; Source    M   X   Instruction       Interpretation
88:D984  16   8   LDA $05
88:D986  16   8   CLC
88:D987  16   8   ADC #$0006
88:D98A  16   8   STA $05           ; Add six to integer X.
```

### 88:D98C

Run the random selector at the displaced origin.

```asm
; Source    M   X   Instruction       Interpretation
88:D98C  16   8   SEP #$20
88:D98E   8   8   LDA #$05
88:D990   8   8   JSL $84A37F       ; A=5 starts the cumulative subtraction at DBR:$BBC7. The row weights are 0,60,60,60,60,16,0,0.
```

### 88:D994

Remove on a negative result or outside the envelope.

```asm
; Source    M   X   Instruction       Interpretation
88:D994   8   8   JML $828398       ; Direct release clears words +$00, +$02 and +$0E, bypassing the creator's placement rearm.
```

### 88:D998

Survival path handles body contact, camera culling and visibility in that order.

```asm
; Source    M   X   Instruction       Interpretation
88:D998   8   8   LDA #$0E
88:D99A   8   8   TRB $11           ; Clear bits 1 to 3 on positive weapon status.
88:D99C   8   8   JSL $849B03       ; Test body contact through the shared player or Ride Armor selector.
88:D9A0   8   8   JSL $82806E       ; Carry set outside relative X [-64,320) or Y [-64,288), with 16-bit wrap.
88:D9A4   8   8   BCS $88:D994      ; Cull directly without a death effect or drop request.
88:D9A6   8   8   JML $8280B4       ; Queue only inside the tighter X [-32,288) and Y [-16,240) window, writing visibility $81 inside or zero outside.
```

### 88:D9B4

Phase zero uses the inherited metadata. No call to $82:827D here.

```asm
; Source    M   X   Instruction       Interpretation
88:D9B4   8   8   LDA $11
88:D9B6   8   8   AND #$0E
88:D9B8   8   8   STA $34           ; Cache attribute bits 1 through 3.
88:D9BA   8   8   LDA #$02
88:D9BC   8   8   STA $27           ; Set HP to two.
88:D9BE   8   8   STA $26           ; Contact damage two.
88:D9C0   8   8   LDA #$03
88:D9C2   8   8   STA $28           ; Response row three.
88:D9C4   8   8   LDA #$04
88:D9C6   8   8   STA $12           ; Queue offset four.
88:D9C8   8   8   STZ $30           ; Clear attack inhibit.
88:D9CA   8   8   REP #$20
88:D9CC  16   8   LDA $08
88:D9CE  16   8   STA $35           ; Capture starting integer Y.
88:D9D0  16   8   LDA #$D802
88:D9D3  16   8   STA $20           ; Install descriptor $D802.
88:D9D5  16   8   SEP #$20
88:D9D7   8   8   LDA #$02
88:D9D9   8   8   STA $01           ; Advance to offset two.
88:D9DB   8   8   LDA #$07
88:D9DD   8   8   JSL $848F07       ; Start program seven.
88:D9E1   8   8   RTS
```

### 88:D9E2

Phase two waits for the sign bit after advancing the program.

```asm
; Source    M   X   Instruction       Interpretation
88:D9E2   8   8   JSL $848EEA       ; Advance the program timer and flags.
88:D9E6   8   8   LDA $0F
88:D9E8   8   8   BPL $88:DA1B      ; A clear bit 7 returns without displacement.
88:D9EA   8   8   LDA $11
88:D9EC   8   8   REP #$20
88:D9EE  16   8   AND #$0040
88:D9F1  16   8   BNE $88:D9FD      ; Bit 6 set selects right.
88:D9F3  16   8   LDA $05
88:D9F5  16   8   SEC
88:D9F6  16   8   SBC #$0004
88:D9F9  16   8   STA $05           ; Shift four pixels left.
88:D9FB  16   8   BRA $88:DA05      ; Join the rate setup.
```

### 88:D9FD

Right-facing start.

```asm
; Source    M   X   Instruction       Interpretation
88:D9FD  16   8   LDA $05
88:D9FF  16   8   CLC
88:DA00  16   8   ADC #$0004
88:DA03  16   8   STA $05           ; Shift four pixels right.
```

### 88:DA05

Configure fixed-rate descent.

```asm
; Source    M   X   Instruction       Interpretation
88:DA05  16   8   LDA #$FF40
88:DA08  16   8   STA $1C           ; Store -$00C0. Subtracting this value advances Y by 0.75 pixel.
88:DA0A  16   8   LDA #$D80C
88:DA0D  16   8   STA $20           ; Use descriptor $D80C.
88:DA0F  16   8   SEP #$20
88:DA11   8   8   LDA #$04
88:DA13   8   8   STA $01           ; Enter phase four.
88:DA15   8   8   LDA #$05
88:DA17   8   8   JSL $848F07       ; Start program five.
88:DA1B   8   8   RTS               ; Return to the common hit test.
```

### 88:DA1C

Phase four moves vertically before comparing the unsigned integer displacement.

```asm
; Source    M   X   Instruction       Interpretation
88:DA1C   8   8   JSL $82825D       ; Subtract signed +$1C from 16.8 Y.
88:DA20   8   8   JSL $848EEA       ; Advance the program.
88:DA24   8   8   REP #$20
88:DA26  16   8   LDA $08
88:DA28  16   8   SEC
88:DA29  16   8   SBC $35           ; Subtract the starting integer Y.
88:DA2B  16   8   CMP #$0080
88:DA2E  16   8   SEP #$20
88:DA30   8   8   BCC $88:DA59      ; Below 128 returns. For unperturbed motion, a starting fraction below $80 takes 171 calls, otherwise 170.
88:DA32   8   8   LDA $11
88:DA34   8   8   BIT #$40
88:DA36   8   8   REP #$20
88:DA38  16   8   BNE $88:DA3F      ; Bit 6 set selects positive X velocity.
88:DA3A  16   8   LDA #$FF00
88:DA3D  16   8   BRA $88:DA42      ; Use minus one pixel per update.
```

### 88:DA3F

Rightward rate.

```asm
; Source    M   X   Instruction       Interpretation
88:DA3F  16   8   LDA #$0100        ; Use plus one pixel per update.
```

### 88:DA42

Finish the transition to accelerated motion.

```asm
; Source    M   X   Instruction       Interpretation
88:DA42  16   8   STA $1A           ; Set X velocity.
88:DA44  16   8   LDA #$D802
88:DA47  16   8   STA $20           ; Restore $D802.
88:DA49  16   8   SEP #$20
88:DA4B   8   8   LDA #$40
88:DA4D   8   8   STA $1E           ; Vertical rate decreases by $40 each call. The horizontal decrement +$1F is left untouched.
88:DA4F   8   8   LDA #$06
88:DA51   8   8   STA $01           ; Set phase six.
88:DA53   8   8   LDA #$03
88:DA55   8   8   JSL $848F07       ; Start program three.
88:DA59   8   8   RTS               ; Return to the shared tail.
```

### 88:DA5A

Phase six integrates, resolves terrain, advances the program and tests both landing conditions.

```asm
; Source    M   X   Instruction       Interpretation
88:DA5A   8   8   JSL $828174       ; Subtract zero-extended +$1E from +$1C and +$1F from +$1A. Apply X plus horizontal rate and Y minus vertical rate.
88:DA5E   8   8   JSL $8491BE       ; Clear the low contact byte and perform horizontal then vertical probes with the current descriptor.
88:DA62   8   8   JSL $848EEA       ; Advance the program.
88:DA66   8   8   REP #$20
88:DA68  16   8   LDA $08
88:DA6A  16   8   SEC
88:DA6B  16   8   SBC $35           ; Subtract initial Y after terrain correction.
88:DA6D  16   8   CMP #$00C0
88:DA70  16   8   SEP #$20
88:DA72   8   8   BCC $88:DA9F      ; Delta below 192 waits even on solid ground.
88:DA74   8   8   LDA $2B
88:DA76   8   8   BIT #$04
88:DA78   8   8   BEQ $88:DA9F      ; A missing ground bit also waits.
88:DA7A   8   8   LDA $11
88:DA7C   8   8   AND #$40
88:DA7E   8   8   REP #$20
88:DA80  16   8   BNE $88:DA89      ; Direction set selects right.
88:DA82  16   8   LDA #$FF40
88:DA85  16   8   STA $1A           ; Set horizontal velocity to -0.75.
88:DA87  16   8   BRA $88:DA8E      ; Join the last transition.
```

### 88:DA89

Set positive travel.

```asm
; Source    M   X   Instruction       Interpretation
88:DA89  16   8   LDA #$00C0
88:DA8C  16   8   STA $1A           ; Set horizontal velocity to +0.75.
```

### 88:DA8E

Enter the final phase.

```asm
; Source    M   X   Instruction       Interpretation
88:DA8E  16   8   LDA #$D816
88:DA91  16   8   STA $20           ; Select descriptor $D816.
88:DA93  16   8   SEP #$20
88:DA95   8   8   LDA #$08
88:DA97   8   8   STA $01           ; Set phase eight.
88:DA99   8   8   LDA #$04
88:DA9B   8   8   JSL $848F07       ; Start program four.
88:DA9F   8   8   RTS               ; Return to the shared tail.
```

### 88:DAA0

Phase eight moves only in X before resolving terrain and inspecting the new side contacts.

```asm
; Source    M   X   Instruction       Interpretation
88:DAA0   8   8   JSL $82823E       ; Add signed +$1A to 16.8 X.
88:DAA4   8   8   JSL $8491BE       ; Resolve terrain.
88:DAA8   8   8   JSL $848EEA       ; Advance the program.
88:DAAC   8   8   LDA $2B
88:DAAE   8   8   BIT #$02
88:DAB0   8   8   BNE $88:DAB7      ; Left probe bit $02 takes priority even if both bits are present.
88:DAB2   8   8   BIT #$01
88:DAB4   8   8   BNE $88:DAC5      ; Right probe bit $01 alone selects leftward travel.
88:DAB6   8   8   RTS               ; No side bit retains direction and speed.
```

### 88:DAB7

Turn right for subsequent updates.

```asm
; Source    M   X   Instruction       Interpretation
88:DAB7   8   8   LDA #$40
88:DAB9   8   8   TSB $11           ; Set direction bit 6.
88:DABB   8   8   REP #$20
88:DABD  16   8   LDA #$00C0
88:DAC0  16   8   STA $1A           ; Write +0.75 pixel per update.
88:DAC2  16   8   SEP #$20
88:DAC4   8   8   RTS
```

### 88:DAC5

Turn left for subsequent updates.

```asm
; Source    M   X   Instruction       Interpretation
88:DAC5   8   8   LDA #$40
88:DAC7   8   8   TRB $11           ; Clear direction bit 6.
88:DAC9   8   8   REP #$20
88:DACB  16   8   LDA #$FF40
88:DACE  16   8   STA $1A           ; Write -0.75 pixel per update.
88:DAD0  16   8   SEP #$20
88:DAD2   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/12.xlevel`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/BaseEngine.cs`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-terrain-motion.md`

## Open questions

- Static analysis establishes a creator and two placements. Camera activation, simultaneous occupancy, update scheduling under restricted passes and observed lifetimes remain untested. No unique gameplay name is assigned.
- DBR $86 follows the normal setup at $80:801B. No path-specific bank trace or runtime value for the attribute arrays was captured. The creator ORs its parameter, so zero alone cannot guarantee a clear direction bit.
- The creator and child do not initialize all reused bytes. In particular the source of +$02 values at least two and any residual +$1F horizontal decrement remain unresolved. Exact program durations, effect allocation outcomes and terrain-dependent landing times are outside this review.
