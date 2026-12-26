# X1 — Player lock via projectile $2F and family 1 overlay $3F

No static family 1 placement selects $3F. The source at $88:84B0 first checks three veto bytes and player contact, then requests a slot through $82:82D3. Only successful allocation sets player state and latch to $1E and retires the source directly. The child keeps sampling player coordinates and tests the shared latch only after its phase runs. Starting at 300, the first negative timer occurs on active update 301 if $0BE3 stays zero, or 28 if it stays nonzero. At either boundary $0C32 can defer release. The countdown continues while deferred. The upstream emitter uses the eight-slot projectile pool and a bit-zero marker to request $2F. That projectile tests the player against its zero-offset descriptor with half-extents (8,8). Touching edges pass the inclusive comparisons. It can survive a failed $3F request if still visible. The X1 stage $09 event review identifies the dynamic family 3 actor $69. Its phase four, substate two selects this emitter. The player-state helper names agree with the shared lock and unlock entries in XSharp research.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F17 | 1 | Main scheduler filter byte. Nonzero sends family 1 to the restricted pass. | `80:D293` |
| Child direct page | +$00 | 1 | Occupancy starts at one. The child never sets the high bit locally, so the filtered pass can skip its countdown. | `88:84DE`, `80:D363`, `80:D388`, `82:839A` |
| Child direct page | +$01 | 1 | Offset into the two-word phase table. Zero initializes and two follows the player. | `88:E364`, `88:E389`, `82:839A` |
| Child direct page | +$05 | 2 | Integer X loaded from $0BAD by both the spawner and child. | `88:84FA`, `88:E390`, `88:E3A4`, `82:80B7` |
| Child direct page | +$08 | 2 | Integer Y loaded from $0BB0 by both the spawner and child. | `88:8500`, `88:E395`, `88:E3A9`, `82:80C6` |
| Child direct page | +$0A | 1 | ID $3F selects the bridge through table $80:F3CF. | `88:84E3`, `80:D36B`, `80:D392` |
| Child direct page | +$0E | 1 | Position visibility flags. Bit 7 can permit a restricted camera check without dispatching the child. | `80:D369`, `80:D39B`, `82:80D6`, `82:80DD`, `82:839E` |
| Child direct page | +$11 | 1 | Attributes inherited from the source record. | `88:84EB`, `88:84ED` |
| Child direct page | +$16 | 1 | Selector inherited from the source record, used with sequence $0D. | `88:84E6`, `88:84E8`, `88:E383` |
| Child direct page | +$18 | 1 | Copied verbatim from source +$18. | `88:84F0`, `88:84F2` |
| Child direct page | +$1A | 2 | Countdown initialized to $012C. The code tests bit 15 after each subtraction. Expiry is strictly below zero for ordinary starting values. | `88:E39A`, `88:E3B4`, `88:E3BA`, `88:E3C0`, `88:E3C2` |
| Low WRAM | $0BAD | 2 | Player X word. | `88:84F7`, `88:E38D`, `88:E3A1` |
| Low WRAM | $0BB0 | 2 | Player Y word. | `88:84FD`, `88:E392`, `88:E3A6` |
| Low WRAM | $0BCF | 1 | Player health. Only the low seven bits gate survival. | `88:E369`, `88:E36C` |
| Low WRAM | $0BE3 | 1 | Any nonzero value triggers the additional subtraction of ten. Its magnitude does not scale the subtraction. | `88:E3AD`, `88:E3B0` |
| Low WRAM | $0C32 | 1 | Nonzero prevents a new allocation and also defers the expiry helper while the old timer is negative. | `88:84C1`, `88:E3CB` |
| Low WRAM | $1F0C | 1 | Nonzero bypasses the source contact test. | `88:84BC` |
| Low WRAM | $0BAA | 1 | Player state set to $1E after successful allocation. The expiry helper resets it to zero. | `84:9FE8`, `84:9FFE` |
| Low WRAM | $0BAB | 1 | Player substate cleared on both transitions. | `84:9FEB`, `84:A001` |
| Low WRAM | $0C16 | 1 | A nonzero value prevents a new source contact. Successful contact writes $1E. Any nonzero value can keep the overlay alive. The expiry helper clears it. | `88:84B7`, `84:9FEE`, `88:E370`, `84:A004` |
| Source direct page | +$01 | 1 | Source phase offset. Zero initializes and two integrates motion. | `88:84B0`, `88:852B` |
| Source direct page | +$20 | 2 | Source contact descriptor word $C3FF, required to be nonzero. | `88:8532`, `84:9C0F` |
| Player base $0BA8 | +$20 | 2 | Player contact descriptor word at $0BC8, required to be nonzero. | `84:9C16` |
| Emitter direct page | +$03 | 1 | Attack byte offset. The request at offset four advances to six only on successful allocation. | `88:DEAD`, `88:DF60` |
| Source direct page | +$0A | 1 | Projectile ID $2F in the $F793 table. | `88:DF11`, `80:D4F9` |
| Source direct page | +$1A | 2 | Horizontal velocity copied from the emitter. This same offset holds the timer in the separate family 1 child. | `88:DF41`, `88:DF43` |
| Source direct page | +$1C | 2 | Vertical velocity copied from the emitter. | `88:DF46`, `88:DF48` |
| ROM bank $86 | $C3FF | 4 | Stationary contact descriptor offsets (0,0) and extents (8,8). The helper reads via X using DBR $86. | `88:8532`, `84:9C47`, `84:9C4E`, `84:9C59`, `84:9C80`, `84:9CCE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F44D` | `86 F5` | `80` | `80:F586` | `80:D36F` | Normal pass, indexed by twice ID $3F. |
| `80:F44D` | `86 F5` | `80` | `80:F586` | `80:D396` | Restricted pass uses the same dispatch word. |
| `80:F587` | `64 E3 88` | encoded | `88:E364` | `80:F586` | Long operand of the family 1 bridge. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Filtered family 1 pass. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary family 1 pass. |
| `88:E37D` | `81 E3` | `88` | `88:E381` | `88:E366` | Initialization at offset zero. |
| `88:E37F` | `9F E3` | `88` | `88:E39F` | `88:E366` | Active step at offset two. |
| `88:E376` | `98 83 82` | encoded | `82:8398` | `88:E375` | Lifetime gate failed. |
| `88:E37A` | `B4 80 82` | encoded | `82:80B4` | `88:E379` | Lifetime gates passed. |
| `88:E384` | `07 8F 84` | encoded | `84:8F07` | `88:E383` | Select sequence $0D. |
| `88:E3C7` | `D7 E3` | `88` | `88:E3D7` | `88:E3C6` | Nonnegative timer path. |
| `88:84D9` | `D3 82 82` | encoded | `82:82D3` | `88:84D8` | Common family 1 allocator. |
| `88:E3D1` | `FE 9F 84` | encoded | `84:9FFE` | `88:E3D0` | Player-state release helper. |
| `88:E3D5` | `DD E3` | `88` | `88:E3DD` | `88:E3D4` | Bypass the timing advance. |
| `88:E3DA` | `EA 8E 84` | encoded | `84:8EEA` | `88:E3D9` | Advance timing. |
| `88:851F` | `23 85` | `88` | `88:8523` | `88:84B2` | Source actor initial phase. |
| `88:8521` | `39 85` | `88` | `88:8539` | `88:84B2` | Source actor active phase. |
| `88:84CA` | `0E 9C 84` | encoded | `84:9C0E` | `88:84C9` | Player contact test. |
| `88:84D0` | `D8 84` | `88` | `88:84D8` | `88:84CF` | Allocate after successful contact. |
| `88:8506` | `E6 9F 84` | encoded | `84:9FE6` | `88:8505` | Apply the player state. |
| `88:850A` | `D2 84` | `88` | `88:84D2` | `88:8509` | Release source actor. |
| `88:851B` | `A3 83 82` | encoded | `82:83A3` | `88:851A` | Release if outside. |
| `88:8526` | `07 8F 84` | encoded | `84:8F07` | `88:8525` | Source sequence selection. |
| `88:853A` | `0A 82 82` | encoded | `82:820A` | `88:8539` | Source motion. |
| `88:84D5` | `A3 83 82` | encoded | `82:83A3` | `88:84D4` | Release source record after player-state change. |
| `80:F8E0` | `B0 84 88` | encoded | `88:84B0` | `80:F8DF` | Long operand selecting the source actor. |
| `81:82BF` | `4D 8B` | `81` | `81:8B4D` | `81:829E` | Player state $1E vector. |
| `81:8B52` | `58 8B` | `81` | `81:8B58` | `81:8B4F` | Initial substate after the player state is set. |
| `88:DEB3` | `BB DE` | `88` | `88:DEBB` | `88:DEAF` | Attack preparation. |
| `88:DEB5` | `F3 DE` | `88` | `88:DEF3` | `88:DEAF` | Pre-request wait. |
| `88:DEB7` | `01 DF` | `88` | `88:DF01` | `88:DEAF` | Projectile request. |
| `88:DEB9` | `67 DF` | `88` | `88:DF67` | `88:DEAF` | After successful allocation. |
| `88:DF0A` | `58 83 82` | encoded | `82:8358` | `88:DF09` | Projectile search. |
| `88:DF27` | `2F DF` | `88` | `88:DF2F` | `88:DF26` | Common position setup. |
| `88:DF63` | `EA 8E 84` | encoded | `84:8EEA` | `88:DF62` | Common sequence advance. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Projectile dispatch routine. |
| `80:F7F1` | `DF F8` | `80` | `80:F8DF` | `80:D4FD` | Projectile $2F maps to the source bridge in bank $80. |
| `80:F9C5` | `D4 FB` | `80` | `80:FBD4` | `80:D55A` | Emitter ID $69 in family 3. |
| `80:FBD5` | `D3 DA 88` | encoded | `88:DAD3` | `80:FBD4` | Emitter long call. |
| `88:DADC` | `8E DC` | `88` | `88:DC8E` | `88:DAD5` | Emitter phase four. |
| `88:DD09` | `AD DE` | `88` | `88:DEAD` | `88:DC90` | Emitter attack substate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Install the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Prepare bank $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB establishes the normal data bank. The indirect calls use program bank $80.
```

### 80:D35B

Walk family 1 slots from $1928 up to $1D08 exclusive.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Set D to the current record.
80:D361  16   8   SEP #$30          ; Select narrow registers before dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Reset bit 7 of +$0E before the handler.
80:D36B   8   8   LDA $0A           ; Read +$0A and double the byte for the $F3CF table.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Call the bank $80 bridge through the indexed word.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance D by $20 for each of the 31 slots.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternative pass with a high-bit activity filter.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30          ; Force M8 and X8.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Empty slots skip both actions.
80:D38C   8   8   BPL $80:D39B      ; Nonzero slots with bit 7 clear skip the actor call.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit 7 of +$0E before the call.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same word as the normal pass for this ID.
80:D399   8   8   BRA $80:D3A3      ; Continue at the common slot increment.
```

### 80:D39B

Conditional position check and slot increment.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip the position check unless +$0E bit 7 was set.
80:D39F   8   8   JSL $8280B4       ; Call the common camera-relative check.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance to the next $20-byte slot.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Re-enter while below the end address.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F586

Bridge for family 1 ID $3F.

```asm
; Source    M   X   Instruction       Interpretation
80:F586   8   8   JSL $88E364       ; Long call with the selected slot in D.
80:F58A   8   8   RTS               ; Return to the calling slot loop.
```

### 80:D293

Choose the pass in the main scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the family 1 filter byte.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary pass.
80:D298   8   8   JSR $D380         ; Otherwise update high-bit slots only.
80:D29B   8   8   BRA $80:D2A0      ; Skip the other call.
```

### 80:D29D

Unfiltered path.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Run the ordinary pass.
```

### 82:82D3

Find the first unused family 1 slot.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at the first direct page.
82:82D8  16  16   LDA $0000,X       ; Read occupancy and phase as one word.
82:82DB  16  16   BEQ $82:833B      ; Both bytes must be zero.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop before the next pool.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; No slot returns A8 = 1 and Z clear, with indexes still wide.
82:82EC   8  16   RTL
```

### 82:833B

Return the slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, leaving both indexes wide.
82:833D   8  16   RTL
```

### 88:E364

Run a phase before applying the two lifetime gates.

```asm
; Source    M   X   Instruction       Interpretation
88:E364   8   8   LDX $01           ; Read a byte offset from +$01.
88:E366   8   8   JSR ($E37D,X)     ; Use a bank $88 word table. Both routines return with an eight-bit accumulator.
88:E369   8   8   LDA $0BCF
88:E36C   8   8   AND #$7F
88:E36E   8   8   BEQ $88:E375      ; Zero low-seven-bit player health forces release even when bit 7 is set.
88:E370   8   8   LDA $0C16
88:E373   8   8   BNE $88:E379      ; Survival additionally requires nonzero $0C16.
88:E375   8   8   JML $828398       ; Tail-call the common release routine.
```

### 88:E379

Surviving slot.

```asm
; Source    M   X   Instruction       Interpretation
88:E379   8   8   JML $8280B4       ; Tail-call the common camera position check.
```

### 88:E381

Initialize once, attach to the player and seed a timer.

```asm
; Source    M   X   Instruction       Interpretation
88:E381   8   8   LDA #$0D
88:E383   8   8   JSL $848F07       ; Choose sequence $0D using the selector inherited from the spawner.
88:E387   8   8   LDA #$02
88:E389   8   8   STA $01           ; Advance to the active offset $02.
88:E38B   8   8   REP #$20
88:E38D  16   8   LDA $0BAD
88:E390  16   8   STA $05           ; Copy the integer player X word.
88:E392  16   8   LDA $0BB0
88:E395  16   8   STA $08           ; Copy the integer player Y word.
88:E397  16   8   LDA #$012C
88:E39A  16   8   STA $1A           ; Seed the countdown with 300. No decrement on this update.
88:E39C  16   8   SEP #$20          ; Narrow A before returning to the common checks.
88:E39E   8   8   RTS
```

### 88:E39F

Follow the player and conditionally subtract ten.

```asm
; Source    M   X   Instruction       Interpretation
88:E39F   8   8   REP #$20
88:E3A1  16   8   LDA $0BAD
88:E3A4  16   8   STA $05           ; Refresh X every active call.
88:E3A6  16   8   LDA $0BB0
88:E3A9  16   8   STA $08           ; Refresh Y every active call.
88:E3AB  16   8   SEP #$20
88:E3AD   8   8   LDA $0BE3
88:E3B0   8   8   BEQ $88:E3BE      ; Zero $0BE3 skips the optional subtraction.
88:E3B2   8   8   REP #$20
88:E3B4  16   8   LDA $1A
88:E3B6  16   8   SEC               ; Set carry for an exact word subtraction.
88:E3B7  16   8   SBC #$000A
88:E3BA  16   8   STA $1A
88:E3BC  16   8   BMI $88:E3C9      ; A negative result goes straight to expiry. A nonnegative result still incurs the ordinary decrement.
```

### 88:E3BE

Always decrement unless the preceding subtraction already went negative.

```asm
; Source    M   X   Instruction       Interpretation
88:E3BE   8   8   REP #$20          ; Normalize M16. The direct branch arrives with M8 and the subtraction path arrives with M16.
88:E3C0  16   8   DEC $1A           ; Subtract one more.
88:E3C2  16   8   LDA $1A
88:E3C4  16   8   BMI $88:E3C9      ; Only a negative result triggers expiry. Zero survives.
88:E3C6  16   8   JMP $E3D7         ; Jump to the common continuation with A still wide.
```

### 88:84D8

Dynamic family 1 allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:84D8   8  16   JSL $8282D3       ; Request a $20-byte slot in the $1928 pool. The allocator returns with X16 and M8.
```

### 82:8398

Retire the slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear both occupancy and phase.
82:839C  16   8   STZ $02           ; Clear +$02 and +$03.
82:839E  16   8   STZ $0E           ; Clear position and sequence flags. The timer is left in memory until the next initialization.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:80B4

Check a surviving record against camera coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject an X offset outside [-32,287].
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; An in-range Y offset is [-16,239].
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Out of bounds clears +$0E without freeing the effect.
82:80D8   8   8   RTL
```

### 82:80D9

In-range path.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Continue through a bank $82 word indexed by +$12 or offset ten.
```

### 88:E3C9

Recheck the global guard on a negative timer.

```asm
; Source    M   X   Instruction       Interpretation
88:E3C9  16   8   SEP #$20
88:E3CB   8   8   LDA $0C32         ; Read the same guard that blocked the original allocation.
88:E3CE   8   8   BNE $88:E3D7      ; Nonzero continues to the animation step without resetting the timer.
88:E3D0   8   8   JSL $849FFE       ; On zero call the player-state helper.
88:E3D4   8   8   JMP $E3DD         ; Skip the animation advance and return to the two lifetime checks.
```

### 88:E3D7

Advance on ordinary updates and on blocked expiry.

```asm
; Source    M   X   Instruction       Interpretation
88:E3D7  16   8   SEP #$20          ; Normalize M8. The negative guarded path already has M8 and the nonnegative path has M16.
88:E3D9   8   8   JSL $848EEA       ; Advance the timing sequence without examining its terminal marker here.
```

### 88:E3DD

Return to the lifetime checks.

```asm
; Source    M   X   Instruction       Interpretation
88:E3DD   8   8   RTS               ; The phase call returns to $88:E369.
```

### 88:84B0

A separate actor checks three gates and player contact before allocating.

```asm
; Source    M   X   Instruction       Interpretation
88:84B0   8   8   LDX $01           ; Run the source actor phase first.
88:84B2   8   8   JSR ($851F,X)
88:84B5   8   8   REP #$10          ; Select wide indexes for the player pointer.
88:84B7   8  16   LDA $0C16         ; An existing nonzero $0C16 bypasses allocation.
88:84BA   8  16   BNE $88:850C
88:84BC   8  16   LDA $1F0C         ; The second veto is $1F0C.
88:84BF   8  16   BNE $88:850C
88:84C1   8  16   LDA $0C32         ; The third is $0C32.
88:84C4   8  16   BNE $88:850C
88:84C6   8  16   LDX #$0BA8        ; Pass player base $0BA8 in X.
88:84C9   8  16   JSL $849C0E
88:84CD   8  16   BCC $88:850C      ; Carry clear continues with the source actor alone.
88:84CF   8  16   JMP $84D8         ; Carry set reaches the family 1 allocator.
```

### 88:84DC

On success copy metadata and player position, then call the state helper.

```asm
; Source    M   X   Instruction       Interpretation
88:84DC   8  16   BNE $88:850C      ; Allocation failure bypasses the slot writes and the player-state call.
88:84DE   8  16   INC $0000,X       ; Set occupancy to one.
88:84E1   8  16   LDA #$3F
88:84E3   8  16   STA $000A,X       ; Set family 1 ID $3F.
88:84E6   8  16   LDA $16
88:84E8   8  16   STA $0016,X       ; Forward the caller sequence selector.
88:84EB   8  16   LDA $11
88:84ED   8  16   STA $0011,X       ; Forward its attributes.
88:84F0   8  16   LDA $18
88:84F2   8  16   STA $0018,X       ; Copy the caller +$18.
88:84F5   8  16   REP #$20
88:84F7  16  16   LDA $0BAD
88:84FA  16  16   STA $0005,X       ; Sample the player integer X word.
88:84FD  16  16   LDA $0BB0
88:8500  16  16   STA $0008,X       ; Sample the player integer Y word.
88:8503  16  16   SEP #$20
88:8505   8  16   JSL $849FE6       ; Call the helper only after successful allocation.
88:8509   8  16   JMP $84D2         ; Jump to the source actor release path.
```

### 88:850C

Handle a veto, missed contact or full pool.

```asm
; Source    M   X   Instruction       Interpretation
88:850C   8  16   SEP #$10          ; Restore narrow indexes.
88:850E   8   8   JSL $848EEA       ; Keep advancing the source actor.
88:8512   8   8   JSL $8280B4
88:8516   8   8   LDA $0E
88:8518   8   8   BNE $88:851E      ; If still in view, return without freeing it.
88:851A   8   8   JSL $8283A3       ; Otherwise clear its record.
88:851E   8   8   RTL
```

### 82:83A3

Release the larger source actor.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear occupancy and phase.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C           ; Also clear the word at +$2C, unlike the small-slot release.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 88:8523

Initialize the source actor.

```asm
; Source    M   X   Instruction       Interpretation
88:8523   8   8   LDA #$0E
88:8525   8   8   JSL $848F07       ; Select sequence $0E on the source.
88:8529   8   8   LDA #$02
88:852B   8   8   STA $01           ; Set active phase $02.
88:852D   8   8   REP #$20
88:852F  16   8   LDA #$C3FF
88:8532  16   8   STA $20           ; Store $C3FF in +$20.
88:8534  16   8   SEP #$20
88:8536   8   8   STZ $28
88:8538   8   8   RTS
```

### 88:8539

Active source step.

```asm
; Source    M   X   Instruction       Interpretation
88:8539   8   8   JSL $82820A       ; Call the common movement helper before the contact gate.
88:853D   8   8   RTS
```

### 88:84D2

Retire the source actor after applying the player state.

```asm
; Source    M   X   Instruction       Interpretation
88:84D2   8  16   SEP #$10          ; Restore eight-bit indexes.
88:84D4   8   8   JML $8283A3       ; Release the larger record and return through the source bridge.
```

### 84:9FE6

Enter the shared player state on successful contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8  16   LDA #$1E
84:9FE8   8  16   STA $0BAA         ; Set the main player state to $1E.
84:9FEB   8  16   STZ $0BAB         ; Reset the player substate.
84:9FEE   8  16   STA $0C16         ; Store the same $1E at the lifetime latch checked by the child.
84:9FF1   8  16   RTL
```

### 84:9FFE

Release the player state when expiry is allowed.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Reset the player state.
84:A001   8   8   STZ $0BAB         ; Reset the player substate.
84:A004   8   8   STZ $0C16         ; Clear the latch, forcing the outer guard to retire the child this update.
84:A007   8   8   RTL
```

### 84:9C0E

Validate the source collision record.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read a full word from source +$20.
84:9C11   8  16   BNE $84:9C16      ; A nonzero pointer continues.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; A missing pointer fails with carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Validate the other collision record.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read a word from +$20 of the record addressed by X, here $0BA8.
84:9C19   8  16   BNE $84:9C1E
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; A missing player pointer also returns carry clear.
84:9C1D   8  16   RTL
```

### 84:9C1E

Prepare the two positions for the contact test.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X       ; Load player X then Y from the indexed record.
84:9C24  16  16   STA $0004
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05           ; Load X and Y from the source direct page.
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20          ; Return to byte operations for attributes.
```

### 80:F8DF

Long-call bridge of the source actor.

```asm
; Source    M   X   Instruction       Interpretation
80:F8DF   8   8   JSL $8884B0       ; Execute the candidate source actor with D on its own record.
80:F8E3   8   8   RTS               ; Complete the source dispatch call.
```

### 84:9C39

Resolve contact descriptor pointers and combine their extents.

```asm
; Source    M   X   Instruction       Interpretation
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X       ; Use the player pointer in Y.
84:9C47   8  16   LDX $20           ; Load the source descriptor in X.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Temporarily use D zero for scratch.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add byte two of the descriptors for the X span.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add byte three for the Y span.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign-extend the player horizontal offset.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; The attribute direction bit controls negation.
```

### 84:9C78

Adjust horizontal offsets for facing.

```asm
; Source    M   X   Instruction       Interpretation
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A             ; Finish negating the player displacement.
84:9C7C  16  16   STA $0A
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X       ; Read the source descriptor in the normal data bank.
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; Use the corresponding source direction flag.
84:9C90  16  16   BVC $84:9C96
```

### 81:829C

Select the player state independently from its effect.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Player +$02 is a byte offset.
81:829E   8   8   JMP ($82A1,X)     ; Use the same-bank table at $81:82A1.
```

### 81:8B4D

Player state $1E.

```asm
; Source    M   X   Instruction       Interpretation
81:8B4D   8   8   LDX $03           ; The state helper cleared the substate at $0BAB.
81:8B4F   8   8   JMP ($8B52,X)     ; Dispatch by this substate into the table at $81:8B52.
```

### 88:DEAD

Resolve the upstream attack substate.

```asm
; Source    M   X   Instruction       Interpretation
88:DEAD   8   8   LDX $03           ; Select a substate using +$03.
88:DEAF   8   8   JSR ($DEB3,X)     ; Use a bank $88 word, including offset four for the projectile request.
88:DEB2   8   8   RTS
```

### 88:DF01

Attempt to create the source projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:DF01   8   8   LDA $0F
88:DF03   8   8   AND #$01
88:DF05   8   8   BEQ $88:DF62      ; An unset low marker bit skips the allocation.
88:DF07   8   8   REP #$10
88:DF09   8  16   JSL $828358       ; Request a distinct $40-byte slot in the enemy projectile pool.
```

### 88:DF0D

Initialize projectile $2F and select the left displacement.

```asm
; Source    M   X   Instruction       Interpretation
88:DF0D   8  16   BNE $88:DF62      ; Exhaustion leaves the emitter substate unchanged.
88:DF0F   8  16   LDA #$2F
88:DF11   8  16   STA $000A,X       ; ID $2F belongs to table $80:F793.
88:DF14   8  16   INC $0000,X       ; Mark the projectile occupied.
88:DF17   8  16   REP #$20
88:DF19  16  16   LDA $11
88:DF1B  16  16   AND #$0040
88:DF1E  16  16   BNE $88:DF29      ; Bit 6 set selects the positive X displacement.
88:DF20  16  16   LDA #$FFE8
88:DF23  16  16   STA $0000         ; Otherwise use -24.
88:DF26  16  16   JMP $DF2F
```

### 88:DF29

Select the other horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
88:DF29  16  16   LDA #$0018
88:DF2C  16  16   STA $0000         ; Use +24.
```

### 88:DF2F

Populate the projectile without linking back to the emitter.

```asm
; Source    M   X   Instruction       Interpretation
88:DF2F  16  16   LDA $05
88:DF31  16  16   CLC
88:DF32  16  16   ADC $0000
88:DF35  16  16   STA $0005,X       ; Start at emitter X plus the signed displacement.
88:DF38  16  16   LDA $08
88:DF3A  16  16   SEC
88:DF3B  16  16   SBC #$0007
88:DF3E  16  16   STA $0008,X       ; Start seven units above emitter Y.
88:DF41  16  16   LDA $3C
88:DF43  16  16   STA $001A,X       ; Copy the word at +$3C to projectile horizontal velocity.
88:DF46  16  16   LDA $3E
88:DF48  16  16   STA $001C,X       ; Copy +$3E to vertical velocity.
88:DF4B  16  16   SEP #$20
88:DF4D   8  16   LDA $16
88:DF4F   8  16   STA $0016,X       ; Pass through the sequence selector.
88:DF52   8  16   LDA $11
88:DF54   8  16   ORA $34
88:DF56   8  16   STA $0011,X       ; Use the OR of emitter +$11 and +$34.
88:DF59   8  16   LDA $18
88:DF5B   8  16   STA $0018,X       ; Forward +$18, later copied into the $3F record.
88:DF5E   8  16   LDA #$06
88:DF60   8  16   STA $03           ; Only success advances the emitter to substate six.
```

### 88:DF62

Continue the emitter on all paths.

```asm
; Source    M   X   Instruction       Interpretation
88:DF62   8  16   JSL $848EEA       ; Advance the emitter sequence. A skipped request still has X8. Success and allocation failure have X16.
88:DF66   8  16   RTS
```

### 82:8358

Find a free projectile record.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Return X16 with Z set if the first word is zero.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX               ; There are eight $40-byte slots before $1628.
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; On exhaustion clear Z with A = 1.
82:8371   8  16   RTL
```

### 80:D4A3

Walk projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD               ; Select the current direct page.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Dispatch only occupied slots.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040
80:D4B8  16   8   CMP #$1628        ; Use the same exclusive bound as the allocator.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Dispatch by projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Preserve old X and Y.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E
80:D4F9   8   8   LDA $0A           ; Read and double projectile ID $2F.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; The word at $80:F793 + $5E selects the source bridge.
```

### 84:9C92

Compare facing-adjusted X coordinates.

```asm
; Source    M   X   Instruction       Interpretation
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A             ; Finish negating the source offset.
84:9C96  16  16   ADC $0C
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Obtain source center minus player center.
84:9C9E  16  16   BPL $84:9CA6
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A             ; Complete absolute value on the negative path.
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Subtract the absolute separation from the combined span.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; Borrow rejects the pair. Equality passes.
```

### 84:9CBC

Compute the corresponding absolute Y distance.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA
84:9CC7  16  16   ORA #$FF00        ; Sign-extend the player vertical offset.
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC
84:9CD9  16  16   ORA #$FF00        ; Sign-extend the source vertical offset.
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Subtract the player vertical offset after taking the Y difference.
84:9CE5  16  16   BPL $84:9CED
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A             ; Finish taking absolute value.
```

### 81:8B58

Select a player wait substate.

```asm
; Source    M   X   Instruction       Interpretation
81:8B58   8   8   LDA #$22
81:8B5A   8   8   STA $6F           ; Set +$6F to $22.
81:8B5C   8   8   LDA $5E
81:8B5E   8   8   BIT #$04
81:8B60   8   8   BNE $81:8B6F      ; Prior player bit 2 at +$5E takes the alternate path.
81:8B62   8   8   LDA #$02
81:8B64   8   8   STA $03           ; Otherwise select substate two.
81:8B66   8   8   LDA #$28
81:8B68   8   8   JSL $848F07       ; Select sequence $28 before the common continuation.
81:8B6C   8   8   JMP $992A
```

### 84:9CED

Resolve the inclusive Y comparison and restore the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; No borrow means absolute separation no greater than the combined Y extents.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02
84:9D01  16  16   SEP #$20          ; Both axes converge here with the result in carry.
84:9D03   8  16   PLD
84:9D04   8  16   PLX               ; Restore X16, followed by Y16.
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

### 81:8B6F

Alternate player substate.

```asm
; Source    M   X   Instruction       Interpretation
81:8B6F   8   8   LDA #$04
81:8B71   8   8   STA $03           ; Enter substate four.
81:8B73   8   8   STZ $2F
81:8B75   8   8   LDA #$22
81:8B77   8   8   JSL $848F07       ; Select sequence $22.
81:8B7B   8   8   RTS
```

### 88:DEF3

Advance from the wait to the request substate.

```asm
; Source    M   X   Instruction       Interpretation
88:DEF3   8   8   LDA $0C
88:DEF5   8   8   BNE $88:DEFE      ; A nonzero timer only decrements.
88:DEF7   8   8   LDA #$04
88:DEF9   8   8   STA $03           ; On a later zero test advance to four.
88:DEFB   8   8   JMP $DF00         ; Return before testing the request marker.
```

### 88:DEFE

Wait decrement and common return.

```asm
; Source    M   X   Instruction       Interpretation
88:DEFE   8   8   DEC $0C           ; The decrement does not trigger the request immediately.
88:DF00   8   8   RTS
```

### 88:DF67

After a successful projectile request.

```asm
; Source    M   X   Instruction       Interpretation
88:DF67   8   8   LDA $0F
88:DF69   8   8   BPL $88:DF7E      ; A nonterminal sequence still advances.
88:DF6B   8   8   LDA #$04
88:DF6D   8   8   STA $02           ; On terminal set +$02 to four.
88:DF6F   8   8   STZ $03
88:DF71   8   8   LDA #$1E
88:DF73   8   8   STA $0C           ; Set a 30-update countdown.
88:DF75   8   8   LDA #$00
88:DF77   8   8   JSL $848F07
88:DF7B   8   8   JMP $DF82
```

### 80:D556

Dispatch the family 3 emitter.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $69 doubles to $D2 for a word in the $F8F3 table.
```

### 80:FBD4

Emitter bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD4   8   8   JSL $88DAD3       ; Enter the bank $88 emitter logic.
80:FBD8   8   8   RTS
```

### 88:DAD3

Resolve the emitter phase.

```asm
; Source    M   X   Instruction       Interpretation
88:DAD3   8   8   LDX $01
88:DAD5   8   8   JMP ($DAD8,X)     ; Select a phase by byte offset. Offset four enters $88:DC8E.
```

### 88:DF7E

Common post-request return.

```asm
; Source    M   X   Instruction       Interpretation
88:DF7E   8   8   JSL $848EEA       ; Continue the emitter sequence.
88:DF82   8   8   RTS
```

### 88:DC8E

Active emitter substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:DC8E   8   8   LDX $02
88:DC90   8   8   JSR ($DD07,X)     ; Offset two reaches the projectile attack through the bank $88 table.
```

## Sources

- `tools/parity/native_dispatch.py`
- `MegaEDXCore/Research/mmx1-boomer-kuwanger.json`
- `docs/parity/x1-capsule-acquisition.md`
- `docs/parity/x1-capsule-player-source.json`
- `tools/parity/extract_x1_capsule_player.py`
- `docs/levels/x1-09-event-writer.md`

## Open questions

- The durations count executed active updates after initialization. They are conditional on the player surviving, an uninterrupted ordinary pass, and no external changes to the timer or latch. The live source of every $0BE3 or $0C32 change is outside this trace.
- Other actors also use the player-state helpers. The child checks only whether $0C16 is nonzero. It does not check for exactly $1E or track an owning actor, so interaction with other writers needs a runtime test.
- The numeric dispatch roots and lock helpers are corroborated by local XSharp metadata. No controller, emulator, or visual equivalence run was performed.
- A separate ID $3F store at $82:FF02 follows the $82:8321 large actor search at $82:FE97. It is outside this family 1 chain. Only the verified dynamic route is described here.
