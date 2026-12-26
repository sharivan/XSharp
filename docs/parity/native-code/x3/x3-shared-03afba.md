# X3 — Actor $64 dialogue requests with a higher, wider window

$03:AFBA (headerless file offset $01AFBA). With byte A and indexes, $03:AFBA stages the message selector and four geometry bytes, then tail-jumps to the shared $2A factory at $02:FCC8. The target half-extents are 96 by 32 about (128,48), distinct from the capsule defaults 88 by 48 about (128,80). No retry is requested. Even on exhaustion the factory clears $1F3F bit 0. Its final TRB returns Z from the old bit 0, not from allocation. A low returns 1, N=0 and X is the low byte of the selected slot or $18 after exhaustion. Y and the caller’s D and DBR survive. Carry is unsuitable as a result because an immediate vacancy can preserve the caller’s carry. These paths use DBR=$06 for the low WRAM mirror.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000, $0002, $0004, $0006, $0008 | 1 | Five separate byte parameters in the order X, Y, half-width, half-height, message. Odd addresses remain untouched. | `03:AFBF`, `03:AFC4`, `03:AFC9`, `03:AFCE`, `03:AFBA` |
| Actor $64 at D | +$02 | 1 | Action offset advanced by two before requesting either message. | `3F:ED42`, `3F:EDD1` |
| Actor $64 at D | +$34 | 1 | Countdown outside the allocation and opening loops. | `3F:ED60`, `3F:EDCD`, `3F:EDEF` |
| Small pool at $1818 + $20*i | +$00 | 2 | Activity and mode must both be zero. A first-byte-only vacancy does not qualify. | `02:D85E`, `02:FCCE` |
| Allocated slot at X | +$04 | 5 | Bytes $80 $30 selector $60 $20, covering both center coordinates, the message ID and both target extents. | `02:FCED`, `02:FCF3`, `02:FD05`, `02:FCF9`, `02:FCFF` |
| Allocated slot at X | +$0A | 1 | Selector $2A in the small-record table. | `02:FCD3` |
| Low WRAM | $1F4F | 1 | Scene count incremented on admission only. | `02:FCD6` |
| Low WRAM | $1F3F | 1 | Busy bit 7 set on success and preserved on failure. Both paths clear bit zero. | `02:FCE7`, `02:FD0C`, `3F:ED55`, `3F:EDE4` |
| Low WRAM | $00C1 | 1 | Layer mask saved and then stripped of bit 2. | `02:FCD9`, `02:FCE2` |
| WRAM bank $7F | $CD4B | 1 | Shared snapshot of the mask before any local change. | `02:FCDC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AFAB` | `BA AF 03` | encoded | `03:AFBA` | `03:AFAA` | Additional call with selector $3C. |
| `03:B6C0` | `BA AF 03` | encoded | `03:AFBA` | `03:B6BF` | Additional call with selector $00. |
| `03:B806` | `BA AF 03` | encoded | `03:AFBA` | `03:B805` | Additional call with selector $01. |
| `3F:ED51` | `BA AF 03` | encoded | `03:AFBA` | `3F:ED50` | Actor $64 initial window. |
| `3F:EDDD` | `BA AF 03` | encoded | `03:AFBA` | `3F:EDDC` | Actor $64 second window. |
| `03:AFD2` | `C8 FC 02` | encoded | `02:FCC8` | `03:AFD1` | Factory entry after the default geometry. |
| `02:FCC9` | `59 D8 02` | encoded | `02:D859` | `02:FCC8` | Return via Z, with a word X address on success. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AFBA

The actor’s direct page is never used in the wrapper. All five scratch stores are absolute bytes.

```asm
; Source    M   X   Instruction       Interpretation
03:AFBA   8   8   STA $0008         ; Save the selector before A is overwritten.
03:AFBD   8   8   LDA #$80
03:AFBF   8   8   STA $0000         ; Center X is $80.
03:AFC2   8   8   LDA #$30
03:AFC4   8   8   STA $0002         ; Center Y is $30.
03:AFC7   8   8   LDA #$60
03:AFC9   8   8   STA $0004         ; Target half-width is $60.
03:AFCC   8   8   LDA #$20
03:AFCE   8   8   STA $0006         ; Target half-height is $20.
03:AFD1   8   8   JML $02FCC8       ; Reuse the caller’s long return. The capsule geometry setup at $02:FCB1 is skipped.
```

### 3F:ED33

Actor $64, D on the main body. First request gate.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED33   8   8   LDA $09DA
3F:ED36   8   8   CMP #$66
3F:ED38   8   8   BNE $3F:ED41      ; Player action must be $66.
3F:ED3A   8   8   LDA $09DB
3F:ED3D   8   8   CMP #$08
3F:ED3F   8   8   BEQ $3F:ED42      ; Only substep eight enters the first request.
3F:ED41   8   8   RTL
```

### 3F:ED42

The first request advances the body before admission.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED42   8   8   INC $02
3F:ED44   8   8   INC $02           ; The two increments select the waiting state.
3F:ED46   8   8   LDY #$01
3F:ED48   8   8   LDA #$F6
3F:ED4A   8   8   JSL $00856D       ; Shared command with A=$F6 and Y=1.
3F:ED4E   8   8   LDA #$50          ; Message $50.
3F:ED50   8   8   JSL $03AFBA       ; The following RTL never tests a status flag.
3F:ED54   8   8   RTL
```

### 3F:ED55

First wait reads the shared sign.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED55   8   8   LDA $1F3F
3F:ED58   8   8   BMI $3F:ED62      ; A negative global value keeps this state even if the request itself failed.
3F:ED5A   8   8   INC $02
3F:ED5C   8   8   INC $02
3F:ED5E   8   8   LDA #$5A
3F:ED60   8   8   STA $34           ; When the sign clears the next phase starts with a 90-count delay.
3F:ED62   8   8   RTL
```

### 3F:EDCD

Second request at the end of the actor’s later 60-count wait.

```asm
; Source    M   X   Instruction       Interpretation
3F:EDCD   8   8   DEC $34
3F:EDCF   8   8   BNE $3F:EDE0      ; Nonzero after the decrement skips both the advance and the request.
3F:EDD1   8   8   INC $02
3F:EDD3   8   8   INC $02           ; Advance independently of the allocation outcome.
3F:EDD5   8   8   LDA #$40
3F:EDD7   8   8   TRB $0A41         ; Clear the player flag first.
3F:EDDA   8   8   LDA #$18          ; Message $18.
3F:EDDC   8   8   JSL $03AFBA       ; No test of Z or C before the submission tail.
3F:EDE0   8   8   JML $02D636
```

### 3F:EDE4

Second wait also uses bit 7.

```asm
; Source    M   X   Instruction       Interpretation
3F:EDE4   8   8   LDA $1F3F
3F:EDE7   8   8   BMI $3F:EDF1      ; While set, keep submitting without advancing.
3F:EDE9   8   8   INC $02
3F:EDEB   8   8   INC $02
3F:EDED   8   8   LDA #$5A
3F:EDEF   8   8   STA $34           ; Once clear, start another 90-count delay.
3F:EDF1   8   8   JML $02D636
```

### 03:AFA8

Another local request with selector $3C.

```asm
; Source    M   X   Instruction       Interpretation
03:AFA8   8   8   LDA #$3C          ; This literal goes to $0008.
03:AFAA   8   8   JSL $03AFBA       ; Use the same geometry. The next load does not branch on admission.
03:AFAE   8   8   LDA #$87
```

### 03:B6BD

Another local request with selector $00.

```asm
; Source    M   X   Instruction       Interpretation
03:B6BD   8   8   LDA #$00          ; This literal goes to $0008.
03:B6BF   8   8   JSL $03AFBA       ; Use the same geometry. The next load does not branch on admission.
03:B6C3   8   8   LDA #$01
03:B6C5   8   8   TRB $1F53
```

### 03:B803

Another local request with selector $01.

```asm
; Source    M   X   Instruction       Interpretation
03:B803   8   8   LDA #$01          ; This literal goes to $0008.
03:B805   8   8   JSL $03AFBA       ; Use the same geometry. The next load does not branch on admission.
03:B809   8   8   LDA #$01
03:B80B   8   8   TRB $1F53
```

### 02:FCC8

Common factory in bank $02.

```asm
; Source    M   X   Instruction       Interpretation
02:FCC8   8   8   JSL $02D859       ; Search for a free word. X returns wide on both paths.
```

### 02:D859

Forty candidates, in ascending $20-byte steps.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30
02:D85B  16  16   LDX #$1818        ; First small record.
02:D85E  16  16   LDA $0000,X       ; Test +$00 and +$01 together.
02:D861  16  16   BEQ $02:D8C1      ; A zero word is available. This scan does not initialize the rest.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Exclusive upper bound $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Failure returns Z=0 and X=$1D18.
02:D872   8  16   RTL
```

### 02:D8C1

Vacancy return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set byte A and Z while retaining word X.
02:D8C3   8  16   RTL
```

### 02:FCCC

Commit the request only if the allocator returned Z=1.

```asm
; Source    M   X   Instruction       Interpretation
02:FCCC   8  16   BNE $02:FD08      ; Skip the entire creation path on failure.
02:FCCE   8  16   INC $0000,X       ; Activate the free slot without clearing +$02.
02:FCD1   8  16   LDA #$2A
02:FCD3   8  16   STA $000A,X       ; Assign small-object ID $2A.
02:FCD6   8  16   INC $1F4F         ; Acquire the shared scene count.
02:FCD9   8  16   LDA $00C1
02:FCDC   8  16   STA $7FCD4B       ; Back up the original main-screen mask for the later partial window save.
02:FCE0   8  16   LDA #$04
02:FCE2   8  16   TRB $00C1         ; Temporarily hide BG3.
02:FCE5   8  16   LDA #$80
02:FCE7   8  16   TSB $1F3F         ; Set the sign tested by both actor waits.
02:FCEA   8  16   LDA $0000
02:FCED   8  16   STA $0004,X       ; Copy X center into +$04.
02:FCF0   8  16   LDA $0002
02:FCF3   8  16   STA $0005,X       ; Copy Y center into +$05.
02:FCF6   8  16   LDA $0004
02:FCF9   8  16   STA $0007,X       ; Store half-width at +$07.
02:FCFC   8  16   LDA $0006
02:FCFF   8  16   STA $0008,X       ; Store half-height at +$08.
02:FD02   8  16   LDA $0008
02:FD05   8  16   STA $0006,X       ; Insert the message byte between center and extent.
```

### 02:FD08

Both paths end here.

```asm
; Source    M   X   Instruction       Interpretation
02:FD08   8  16   SEP #$10          ; Narrow both indexes.
02:FD0A   8   8   LDA #$01
02:FD0C   8   8   TRB $1F3F         ; Clear bit zero only. Z reports whether it was already clear.
02:FD0F   8   8   RTL               ; Return to the original JSL site.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-64.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-pool-f527-19.md`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`
- `XSharp.Tests/X3CapsuleDialogueNativeTaskTests.cs`

## Open questions

- Regression. At $03:AFBA use A=$50 and prefill the odd scratch bytes. Leave +$00 zero but +$01 nonzero at $1818. The next vacant record receives $80 $30 $50 $60 $20. Fill all forty words and repeat with message $18 and $1F3F=$01. No record, count, layer mask or backup changes, but $1F3F becomes zero.
- The existing $2A controller implies 96 opening increments and a comparison-only 97th visit with fresh zero extents. With no continuation, a fully open window can pass the one-change test on close visit 33 at width 63 and height zero if resources are ready. X3CapsuleDialogueWindowControl fixes the capsule geometry. Reuse its phase logic only after accounting for the different center and extents. Live contention, interruption and display cadence remain unmeasured.
