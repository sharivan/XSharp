# X1 — Stage 09 capsule trigger, fragment burst and map change

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 selector $64 reaches $87:ED8D. The stage 09 package contains two matching placements and BaseEngine names the X1 fallback PrisionCapsule. On entry $1F7D at least two goes straight to map action two and removal. Lower values request a small $10 child and wait for nonzero $1F40. A 32-update delay precedes removal of the saved child. The next dispatch attempts up to twenty small $2B fragments, stopping at the first failed search. Both paths use the same fixed stage map edit independent of the capsule coordinates. The normal actor and small-object loops enter with byte A and indexes. Absolute data tables use the normal data bank $86 until the map service temporarily selects $84. The $87:ED8D entry is at file $03ED8D. The displacement, velocity and subtype arrays occupy $86:D6B9..D76C (file $0356B9..03576C). test_x1_capsule_release verifies the producer, descriptor reads, capacity limits and terrain samples on both sides of the write. When both waiting placements receive a single shared pulse, they commit the same map patch twice. With an empty small pool the lower regular address receives twenty fragments and the higher address eleven.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular $64 direct page | +$01 | 1 | Even state offsets zero, two, four and six. The countdown expires into state six without falling through into the fragment loop. | `87:ED8D`, `87:EDB9`, `87:EDF2`, `87:EDFF` |
| Regular $64 direct page | +$05 | 2 | Integer world X copied to the persistent child and used as the signed offset origin for fragments. No owner coordinate enters the map operation. | `87:EDDE`, `87:EDE0`, `87:EE48`, `87:EE4B`, `87:EE4E` |
| Regular $64 direct page | +$08 | 2 | Integer world Y copied to the persistent child and used as the fragment Y origin. | `87:EDE3`, `87:EDE5`, `87:EE51`, `87:EE54`, `87:EE57` |
| Regular $64 direct page | +$0B | 1 | Both placed parameters are zero. Each completion path overwrites this byte with two while also passing two in A to the map operation. | `87:EDA3`, `87:EDA5`, `87:EE78`, `87:EE7A` |
| Regular $64 direct page | +$11 | 1 | Attributes copied into the first child. Odd fragment indices force bit six while even indices retain the incoming bit. | `87:EDD2`, `87:EDD4`, `87:EE2C`, `87:EE30`, `87:EE32` |
| Regular $64 direct page | +$34 | 1 | Countdown loaded with 32 on a nonzero trigger. First decremented on the following state-four visit. | `87:EDF6`, `87:EDF9`, `87:EDFB` |
| Regular $64 direct page | +$35 | 2 | Low WRAM address of the small $10 record, saved on successful allocation only. Expiry reloads it unconditionally. | `87:EDC1`, `87:EDC3`, `87:EE09`, `87:EE0B` |
| Low WRAM mirror | $1F7D | 1 | Unsigned encounter state at initialization. Two or higher bypasses waiting and the fragment burst. Actor $69 can write two. | `87:ED9A`, `87:ED9D`, `87:ED9F`, `88:DBE4` |
| Low WRAM mirror | $1F40 | 1 | Shared trigger. The $67 countdown writes $10 while the $64 wait accepts any nonzero value. | `83:EE3F`, `87:EDEB`, `87:EDEE` |
| Low WRAM mirror | $1928 | 992 | 31 slots of 32 bytes through base $1CE8. Allocation requires a zero first word and scans in ascending order. Both small IDs compete for the same pool. | `82:82D5`, `82:82D8`, `82:82DF`, `82:82E3`, `87:EDBD`, `87:EE1C` |
| Small-object record | +$02 | 1 | Mode four on small ID $10 selects the update that animates and presents until cleared externally. | `87:EDD9`, `82:EDD2`, `82:EDD4`, `87:EE11` |
| Small-object record | +$0A | 1 | Small controller ID $10 for the persistent object or $2B for each fragment. | `87:EDCA`, `87:EE27`, `80:D36B`, `80:D36F` |
| Small-object record | +$0B | 1 | Subtype $2E on the initial child. Fragment subtype bit seven is clear in all twenty entries. Once initialized, a fragment replaces this byte with its slot offset masked by $20. | `87:EDCF`, `87:EE40`, `83:F94F`, `83:F980`, `83:F982`, `83:F9AC` |
| Small-object record | +$0C | 2 | Optional Y threshold. Cleared by the fragment producer so the normal update skips the one-time vertical adjustment. | `87:EE66`, `83:F9B7`, `83:F9B9` |
| Small-object record | +$10 | 1 | Counter incremented before alternating presentation. Zero-based even slots submit on odd counter values and odd slots submit on even values. | `83:F97C`, `83:F9CE`, `83:F9E2`, `83:F9E4`, `83:F9E9`, `83:F9ED` |
| Small-object record | +$1A | 2 | Horizontal 8.8 velocity from the signed table. It remains unchanged by the zero horizontal acceleration on this path. | `87:EE5A`, `87:EE5D`, `82:818B`, `82:8191` |
| Small-object record | +$1C | 2 | Upward 8.8 velocity. The movement helper subtracts $40 before position integration. | `87:EE60`, `87:EE63`, `82:817D`, `82:8183` |
| Small-object record | +$1E | 2 | Two separate acceleration bytes. The low byte is the vertical decrement $40 and the high byte the horizontal decrement zero. | `87:EE35`, `87:EE3A`, `82:8178`, `82:8186` |
| Normal data bank $86 | $D6B9 | 40 | Signed X displacement in pixels, -13 to +14. Twenty little-endian words indexed by twice the fragment ordinal. | `87:EE4B`, `87:EE4E`, `87:EE46`, `87:EE6F` |
| Normal data bank $86 | $D6E1 | 40 | Signed Y displacement in pixels, -41 to +33. Twenty little-endian words indexed by twice the fragment ordinal. | `87:EE54`, `87:EE57`, `87:EE46`, `87:EE6F` |
| Normal data bank $86 | $D709 | 40 | Signed horizontal velocity in 8.8 units, -800 to +864 raw. Twenty little-endian words indexed by twice the fragment ordinal. | `87:EE5A`, `87:EE5D`, `87:EE46`, `87:EE6F` |
| Normal data bank $86 | $D731 | 40 | Initial upward velocity in 8.8 units, +384 through +1472 raw. Twenty little-endian words indexed by twice the fragment ordinal. | `87:EE60`, `87:EE63`, `87:EE46`, `87:EE6F` |
| Normal data bank $86 | $D759 | 20 | Twenty byte-indexed subtypes between $67 and $6B, selected before doubling the ordinal. All bypass the random-speed alternative. | `87:EE3D`, `87:EE40`, `83:F982` |
| Stage map data bank $84 | $BA22 | 30 | Header one, four seven-byte descriptors and a zero terminator. Each descriptor has control, X, Y and a relative word-data pointer. Starts are X 2904 at Y 1384, 1400, 1432 and 1448. Each second sample is at X 2920. Both capsule positions request these same eight map writes. | `84:8047`, `84:8073`, `84:8093`, `84:809C`, `84:80A5`, `84:80C2`, `84:80D4` |
| Stage 09 source bank $85 | $9E63 and $9E89 | 7 | Two seven-byte placement records at indices 49 and 54, both type three, ID $64, parameter zero and flags four. Integer positions are (2911,1419) and (3215,1419). Both appear in the native and original_object arrays. | `80:D556`, `80:D558`, `80:D55A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9BB` | `BB FB` | `80` | `80:FBBB` | `80:D55A` | Actor $64 word at $F8F3 plus $C8. |
| `80:F9C1` | `CA FB` | `80` | `80:FBCA` | `80:D55A` | Actor $67 word for the neighboring trigger writer. |
| `87:ED92` | `9A ED` | `87` | `87:ED9A` | `87:ED8F` | State zero initialization. |
| `87:ED94` | `EB ED` | `87` | `87:EDEB` | `87:ED8F` | State two waits for the trigger. |
| `87:ED96` | `F9 ED` | `87` | `87:EDF9` | `87:ED8F` | State four counts down and clears the saved slot. |
| `87:ED98` | `17 EE` | `87` | `87:EE17` | `87:ED8F` | State six creates fragments. |
| `80:F3EF` | `A7 F4` | `80` | `80:F4A7` | `80:D36F` | Small $10 table word at $F3CF plus $20. |
| `80:F425` | `22 F5` | `80` | `80:F522` | `80:D36F` | Small $2B table word at $F3CF plus $56. |
| `82:EDDB` | `05 EE` | `82` | `82:EE05` | `82:EDD4` | Mode four of the persistent small object. |
| `83:E7E8` | `5E E8` | `83` | `83:E85E` | `83:E7E3` | Actor $67 main state two. |
| `83:E8DC` | `91 EC` | `83` | `83:EC91` | `83:E868` | Actor $67 action $16. |
| `83:ECA2` | `F6 ED` | `83` | `83:EDF6` | `83:EC93` | Substate $0C aligns the neighboring actor. |
| `83:ECA4` | `37 EE` | `83` | `83:EE37` | `83:EC93` | Substate $0E publishes the trigger at expiry. |
| `84:B951` | `22 BA` | `84` | `84:BA22` | `84:802C` | Stage 09 action two. DB $84, base $B8A2 plus $AB plus twice two. The high byte is read separately at $84:8031. |
| `80:FBBC` | `8D ED 87` | encoded | `87:ED8D` | `80:FBBB` | Required actor $64 bridge. |
| `87:EDA6` | `00 80 84` | encoded | `84:8000` | `87:EDA5` | Direct map action for advanced encounter state. |
| `87:EDAA` | `98 83 82` | encoded | `82:8398` | `87:EDA9` | Plain release after direct action. |
| `87:EDAE` | `7D 82 82` | encoded | `82:827D` | `87:EDAD` | Common actor initialization. |
| `87:EDBE` | `D3 82 82` | encoded | `82:82D3` | `87:EDBD` | Initial small allocation. |
| `87:EE1D` | `D3 82 82` | encoded | `82:82D3` | `87:EE1C` | Repeated small allocation for the burst. |
| `87:EE7B` | `00 80 84` | encoded | `84:8000` | `87:EE7A` | Map operation even after partial allocation. |
| `87:EE7F` | `98 83 82` | encoded | `82:8398` | `87:EE7E` | Plain release after burst. |
| `80:F4A8` | `9E ED 82` | encoded | `82:ED9E` | `80:F4A7` | Persistent child bridge. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Fragment bridge. |
| `83:F9DB` | `74 81 82` | encoded | `82:8174` | `83:F9DA` | Velocity and position integrator. |
| `80:FBCB` | `E1 E7 83` | encoded | `83:E7E1` | `80:FBCA` | Nearby trigger-writer bridge. |
| `84:80B4` | `6A 91` | `84` | `84:916A` | `84:80B3` | Normal layer map index helper. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D6B9` | `0356B9` | `87:EE4B` | 20 | 2 | 2 | 40 | X displacement. Signed word added to actor X. |
| `86:D6E1` | `0356E1` | `87:EE54` | 20 | 2 | 2 | 40 | Y displacement. Signed word added to actor Y. |
| `86:D709` | `035709` | `87:EE5A` | 20 | 2 | 2 | 40 | Horizontal speed in 1/256 pixel per visit. |
| `86:D731` | `035731` | `87:EE60` | 20 | 2 | 2 | 40 | Initial upward speed, before acceleration. |
| `86:D759` | `035759` | `87:EE3D` | 20 | 1 | 1 | 20 | Descriptor selector read with byte A before Y doubles. |
| `86:E1C1` | `0361C1` | `83:F95A`, `83:F977`, `83:F9AE`, `83:F972` | 5 | 4 | 1 + 1 + 1 + 1 | 20 | Operand `86:E025`, first byte index 412. Only indices $67..6B. Byte fields are the object metadata key, group, sequence and presentation field. The execution order is +0, +3, +1, +2. |
| `86:DDD9` | `035DD9` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:DD21`, first byte index 184. Small $10 mode four. Both linked children read subtype $2E at $86:DDD9..DDDC. The four byte loads occur at offsets 0, 3, 1 and 2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

Regular actor directory lookup with byte indexes from the normal pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Return to byte A after saving the prior position.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the previous submission bit.
80:D556   8   8   LDA $0A           ; Read actor ID $64.
80:D558   8   8   ASL A             ; Double the ID to byte offset $C8.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program-bank word at $80:F9BB selects the bridge. Actor $67 uses the same table at $80:F9C1.
```

### 80:FBBB

Type 3 selector $64 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBBB   8   8   JSL $87ED8D       ; Long call into bank $87 with D on the current regular record.
80:FBBF   8   8   RTS               ; Return to the pool scanner. Index width can differ on the expiry path.
```

### 87:ED8D

Dispatch four lifecycle states by byte displacement.

```asm
; Source    M   X   Instruction       Interpretation
87:ED8D   8   8   LDX $01           ; Read the already scaled state from the actor.
87:ED8F   8   8   JMP ($ED92,X)     ; Select one of four words in program bank $87. The local code writes only offsets two, four and six after initial zero.
```

### 87:ED9A

Check encounter progression at initialization only.

```asm
; Source    M   X   Instruction       Interpretation
87:ED9A   8   8   LDA $1F7D         ; Read the shared stage state.
87:ED9D   8   8   CMP #$02
87:ED9F   8   8   BCC $87:EDAD      ; Unsigned values zero and one enter ordinary setup. Values two and higher take the immediate path.
87:EDA1   8   8   LDA #$02
87:EDA3   8   8   STA $0B           ; Replace the capsule parameter with two, leaving A equal to two.
87:EDA5   8   8   JSL $848000       ; Apply stage map action two without creating children.
87:EDA9   8   8   JML $828398       ; Release this regular actor without rearming its event.
```

### 87:EDAD

Initialize the ordinary capsule and attempt one persistent small child.

```asm
; Source    M   X   Instruction       Interpretation
87:EDAD   8   8   JSL $82827D       ; Common actor initialization sets up the regular record.
87:EDB1   8   8   LDA #$00
87:EDB3   8   8   JSL $848F07       ; Select script zero for the actor.
87:EDB7   8   8   LDA #$02
87:EDB9   8   8   STA $01           ; Commit waiting state two before trying the child.
87:EDBB   8   8   REP #$10          ; Use 16-bit X for the slot address.
87:EDBD   8  16   JSL $8282D3       ; Search the small-object pool. Z set identifies a vacant record.
87:EDC1   8  16   BNE $87:EDE8      ; Failure goes directly to the return epilogue and leaves the saved pointer untouched.
87:EDC3   8  16   STX $35           ; Save the full small-slot address in owner +$35.
87:EDC5   8  16   INC $0000,X       ; Mark the child active.
87:EDC8   8  16   LDA #$10
87:EDCA   8  16   STA $000A,X       ; Assign small-object ID $10.
87:EDCD   8  16   LDA #$2E
87:EDCF   8  16   STA $000B,X       ; Set subtype $2E.
87:EDD2   8  16   LDA $11
87:EDD4   8  16   STA $0011,X       ; Copy owner attributes to the child.
87:EDD7   8  16   LDA #$04
87:EDD9   8  16   STA $0002,X       ; Set mode four for the persistent update path.
87:EDDC   8  16   REP #$20          ; Use word A to copy integer coordinates.
87:EDDE  16  16   LDA $05
87:EDE0  16  16   STA $0005,X       ; Copy owner X.
87:EDE3  16  16   LDA $08
87:EDE5  16  16   STA $0008,X       ; Copy owner Y.
87:EDE8  16  16   SEP #$30          ; Reset both widths for either search outcome.
87:EDEA   8   8   RTL
```

### 87:EDEB

Wait for a shared nonzero trigger.

```asm
; Source    M   X   Instruction       Interpretation
87:EDEB   8   8   LDA $1F40         ; Read $1F40 on each waiting dispatch.
87:EDEE   8   8   BEQ $87:EDF8      ; Zero returns without changing state. No mask or equality check restricts a nonzero signal.
87:EDF0   8   8   LDA #$04
87:EDF2   8   8   STA $01           ; Move to countdown state four.
87:EDF4   8   8   LDA #$20
87:EDF6   8   8   STA $34           ; Load 32. This update does not decrement the timer.
87:EDF8   8   8   RTL
```

### 87:EDF9

Delay expiry clears the saved small record before the fragment state.

```asm
; Source    M   X   Instruction       Interpretation
87:EDF9   8   8   DEC $34           ; Decrement once per state-four dispatch.
87:EDFB   8   8   BNE $87:EE16      ; Return until the result reaches zero.
87:EDFD   8   8   LDA #$06
87:EDFF   8   8   STA $01           ; Commit state six for the next dispatch.
87:EE01   8   8   LDA #$1B
87:EE03   8   8   JSL $8088A2       ; Issue the CPU command before retiring the child.
87:EE07   8   8   REP #$30          ; Use word A and word indexes for three clearing stores.
87:EE09  16  16   LDX $35           ; Load the saved child address. There is no local success latch or ownership retest.
87:EE0B  16  16   STZ $0000,X       ; Clear activation and phase.
87:EE0E  16  16   STZ $000E,X       ; Clear submission and script flags.
87:EE11  16  16   STZ $0002,X       ; Clear mode and the adjacent byte.
87:EE14  16  16   SEP #$20          ; Only M is reset here. The expiry return leaves X at 16 bits, unlike the waiting return.
87:EE16   8  16   RTL
```

### 87:EE17

Request one small fragment per index in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
87:EE17   8   8   REP #$10          ; Establish 16-bit indexes on the next state-six invocation.
87:EE19   8  16   LDY #$0000        ; Start the fragment ordinal at zero.
87:EE1C   8  16   JSL $8282D3       ; The small allocator preserves this word-sized Y. It returns byte A with Z indicating success.
87:EE20   8  16   BNE $87:EE74      ; Stop on first failure and still perform the map action.
87:EE22   8  16   INC $0000,X       ; Activate the returned slot.
87:EE25   8  16   LDA #$2B
87:EE27   8  16   STA $000A,X       ; Select small ID $2B.
87:EE2A   8  16   TYA
87:EE2B   8  16   LSR A             ; Shift the low ordinal byte to put parity in carry.
87:EE2C   8  16   LDA $11           ; Loading the owner attributes leaves carry intact.
87:EE2E   8  16   BCC $87:EE32      ; Even ordinals copy the original byte unchanged.
87:EE30   8  16   ORA #$40          ; Odd ordinals set bit six. The even path never explicitly clears it.
87:EE32   8  16   STA $0011,X       ; Write the selected child attributes.
87:EE35   8  16   STZ $001F,X       ; Clear the horizontal acceleration byte.
87:EE38   8  16   LDA #$40
87:EE3A   8  16   STA $001E,X       ; Set the vertical decrement to $40 per movement update.
87:EE3D   8  16   LDA $D759,Y       ; Read subtype by byte ordinal from the normal data bank.
87:EE40   8  16   STA $000B,X       ; Save the subtype prior to child initialization.
```

### 87:EE43

Use four parallel signed-word tables and then recover the byte ordinal.

```asm
; Source    M   X   Instruction       Interpretation
87:EE43   8  16   REP #$20          ; Widen A without changing the 16-bit indexes.
87:EE45  16  16   TYA
87:EE46  16  16   ASL A             ; Double the ordinal to a word displacement.
87:EE47  16  16   TAY
87:EE48  16  16   LDA $05
87:EE4A  16  16   CLC
87:EE4B  16  16   ADC $D6B9,Y       ; Add signed X offset to integer owner X modulo 65536.
87:EE4E  16  16   STA $0005,X       ; Store the initial fragment X.
87:EE51  16  16   LDA $08
87:EE53  16  16   CLC
87:EE54  16  16   ADC $D6E1,Y       ; Add the independently signed Y offset.
87:EE57  16  16   STA $0008,X       ; Store the initial fragment Y.
87:EE5A  16  16   LDA $D709,Y       ; Read signed horizontal 8.8 velocity.
87:EE5D  16  16   STA $001A,X       ; Store horizontal speed.
87:EE60  16  16   LDA $D731,Y       ; Read initial upward 8.8 velocity.
87:EE63  16  16   STA $001C,X       ; Store upward speed.
87:EE66  16  16   STZ $000C,X       ; Zero both bytes of the optional Y threshold.
87:EE69  16  16   TYA
87:EE6A  16  16   LSR A             ; Divide the even displacement by two before incrementing the ordinal.
87:EE6B  16  16   TAY
87:EE6C  16  16   SEP #$20          ; Restore byte A while keeping indexes wide.
87:EE6E   8  16   INY
87:EE6F   8  16   CPY #$0014        ; Compare the word ordinal to 20.
87:EE72   8  16   BNE $87:EE1C      ; Loop only for indices zero through nineteen.
```

### 87:EE74

Common burst completion for zero through twenty accepted children.

```asm
; Source    M   X   Instruction       Interpretation
87:EE74   8  16   SEP #$10          ; Restore byte indexes after either exhaustion or success.
87:EE76   8   8   LDA #$02
87:EE78   8   8   STA $0B           ; Set the local parameter to two and keep A equal to two.
87:EE7A   8   8   JSL $848000       ; Apply the same stage operation as the immediate path.
87:EE7E   8   8   JML $828398       ; Release the actor. No retry or per-child cleanup occurs here.
```

### 82:82D3

Pool contract used by both small-object requests.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Widen A while preserving an already word-sized Y.
82:82D5  16  16   LDX #$1928        ; Begin at $1928.
82:82D8  16  16   LDA $0000,X       ; Test active and phase bytes together.
82:82DB  16  16   BEQ $82:833B      ; A zero word selects the vacant exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance one 32-byte slot.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Continue below exclusive $1D08 for 31 possible records.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return one with Z clear on failure.
82:82EC   8  16   RTL
```

### 82:833B

Vacancy return.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together while retaining 16-bit X and Y. The caller marks the selected record active.
82:833D   8  16   RTL
```

### 82:8398

Plain actor release.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Use 16-bit stores.
82:839A  16   8   STZ $00           ; Clear activation and state.
82:839C  16   8   STZ $02           ; Clear the next control pair.
82:839E  16   8   STZ $0E           ; Clear flags without resetting owner +$35 or the placement state.
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

### 80:D361

Normal small-object scan for both child types.

```asm
; Source    M   X   Instruction       Interpretation
80:D361  16   8   SEP #$30          ; Set both widths to eight each dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the prior submission flag.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the small ID for a word offset.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Small $10 selects offset $20 and $2B selects $56 in the small table.
```

### 80:F4A7

Small $10 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A7   8   8   JSL $82ED9E       ; Call the child controller.
80:F4AB   8   8   RTS               ; Return to the small scan.
```

### 82:ED9E

Set up the persistent child from subtype $2E.

```asm
; Source    M   X   Instruction       Interpretation
82:ED9E   8   8   LDA $01           ; Inspect the first-update phase.
82:EDA0   8   8   BNE $82:EDD2      ; Subsequent dispatches use the mode table.
82:EDA2   8   8   INC $01           ; Advance the phase once.
82:EDA4   8   8   LDA $0B
82:EDA6   8   8   ASL A
82:EDA7   8   8   ASL A             ; Two shifts scale subtype $2E by four to offset $B8.
82:EDA8   8   8   TAY
82:EDA9   8   8   LDA $DD21,Y       ; Index the four-byte descriptor in bank $86.
82:EDAC   8   8   TAX
82:EDAD   8   8   LDA $7F8200,X
82:EDB1   8   8   STA $18           ; Set the runtime mapping byte.
82:EDB3   8   8   LDA $11
82:EDB5   8   8   AND #$70
82:EDB7   8   8   STA $11           ; Keep attribute bits four through six.
82:EDB9   8   8   LDA $7F8300,X
82:EDBD   8   8   AND #$0F
82:EDBF   8   8   TSB $11           ; Merge the runtime low nibble.
82:EDC1   8   8   LDA $DD24,Y
82:EDC4   8   8   STA $12           ; Save the presentation selector.
82:EDC6   8   8   LDA $DD22,Y
82:EDC9   8   8   STA $16           ; Save the assembly selector.
82:EDCB   8   8   LDA $DD23,Y
82:EDCE   8   8   JML $848F07       ; Initialize its script and return through the shared service.
```

### 82:EDD2

Persistent child mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:EDD2   8   8   LDX $02           ; Mode four is already a byte offset.
82:EDD4   8   8   JMP ($EDD7,X)     ; Third bank-local word points at $82:EE05.
```

### 82:EE05

The linked child has no local timeout in mode four.

```asm
; Source    M   X   Instruction       Interpretation
82:EE05   8   8   JSL $848EEA       ; Advance the current script.
82:EE09   8   8   JML $8280B4       ; Tail-submit the small actor. This branch never reads an owner address or frees itself on a terminal flag.
```

### 80:F522

Small $2B fragment bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; Call the fragment controller.
80:F526   8   8   RTS               ; Return to the scanner.
```

### 83:F945

Capsule subtypes keep their table velocities on first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5      ; Existing fragments skip initialization.
83:F949   8   8   INC $01           ; Advance the phase.
83:F94B   8   8   REP #$30          ; Use 16-bit A and indexes for the descriptor displacement.
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F        ; Mask the subtype to seven bits.
83:F952  16  16   ASL A
83:F953  16  16   ASL A             ; Scale the descriptor by four.
83:F954  16  16   TAY
83:F955  16  16   SEP #$20          ; Restore byte A while retaining a word Y.
83:F957   8  16   LDA #$00
83:F959   8  16   XBA
83:F95A   8  16   LDA $E025,Y       ; Read the mapping index.
83:F95D   8  16   TAX
83:F95E   8  16   LDA $7F8200,X
83:F962   8  16   STA $18           ; Save the runtime mapping.
83:F964   8  16   LDA $11
83:F966   8  16   AND #$70
83:F968   8  16   STA $11           ; Preserve the inherited high attributes including bit six.
83:F96A   8  16   LDA $7F8300,X
83:F96E   8  16   AND #$0F
83:F970   8  16   TSB $11           ; Merge the mapped low nibble.
83:F972   8  16   LDA $E028,Y
83:F975   8  16   STA $12           ; Write the presentation selector.
83:F977   8  16   LDA $E026,Y
83:F97A   8  16   STA $16           ; Write the assembly selector.
83:F97C   8  16   STZ $10           ; Reset the per-child update counter.
83:F97E   8  16   REP #$20          ; Widen A so BIT at +$0A tests the sign of +$0B.
83:F980  16  16   BIT $0A
83:F982  16  16   BPL $83:F9A3      ; All twenty subtypes have bit seven clear. They skip the alternate random-velocity initialization.
```

### 83:F9A3

Original subtype becomes a slot-based display parity after descriptor selection.

```asm
; Source    M   X   Instruction       Interpretation
83:F9A3  16  16   TDC               ; Read the child direct page.
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928        ; Subtract the first small-slot address.
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20          ; Bit five distinguishes alternating 32-byte records.
83:F9AC   8  16   STA $0B           ; Repurpose subtype as zero or $20, independent of the burst ordinal.
83:F9AE   8  16   LDA $E027,Y
83:F9B1   8  16   JML $848F07       ; Initialize the selected script.
```

### 83:F9B5

Active fragment tests the optional threshold and camera before movement.

```asm
; Source    M   X   Instruction       Interpretation
83:F9B5   8   8   REP #$20
83:F9B7  16   8   LDA $0C
83:F9B9  16   8   BEQ $83:F9CC      ; The zero threshold set by the capsule bypasses the adjustment block.
83:F9BB  16   8   CMP $08
83:F9BD  16   8   BCS $83:F9CC      ; Other callers also bypass it when the threshold is at or above current integer Y.
83:F9BF  16   8   STA $08           ; Snap Y only if a nonzero smaller threshold is reached.
83:F9C1  16   8   STZ $0C           ; Consume that threshold.
83:F9C3  16   8   LDA $1C
83:F9C5  16   8   EOR #$FFFF
83:F9C8  16   8   INC A
83:F9C9  16   8   LSR A
83:F9CA  16   8   STA $1C           ; Update the vertical speed in that separate path.
83:F9CC  16   8   SEP #$20          ; Return to byte operations.
83:F9CE   8   8   INC $10           ; Increment the update counter before visibility parity.
83:F9D0   8   8   JSL $82806E       ; Test the current position against the extended camera window.
83:F9D4   8   8   BCC $83:F9DA      ; In range, continue to movement.
83:F9D6   8   8   JML $828398       ; Out of range, release the fragment.
```

### 83:F9DA

Advance every surviving fragment, alternate only submission.

```asm
; Source    M   X   Instruction       Interpretation
83:F9DA   8   8   JSL $828174       ; Subtract the two acceleration bytes from their velocity words and then integrate.
83:F9DE   8   8   JSL $848EEA       ; Advance the script regardless of presentation parity.
83:F9E2   8   8   LDA $10
83:F9E4   8   8   LSR A             ; Move the update counter low bit into carry.
83:F9E5   8   8   LDX $0B           ; Load the slot parity without changing carry.
83:F9E7   8   8   BEQ $83:F9ED      ; Even slot numbers use the complementary branch.
83:F9E9   8   8   BCS $83:F9F3      ; Odd slots skip presentation on odd updates.
83:F9EB   8   8   BRA $83:F9EF      ; Present odd slots on even updates.
```

### 83:F9ED

Complementary submission for even slots.

```asm
; Source    M   X   Instruction       Interpretation
83:F9ED   8   8   BCC $83:F9F3      ; Even slots skip even updates.
83:F9EF   8   8   JML $8280B4       ; Submit the actor on the selected parity.
```

### 83:F9F3

Skip only the current presentation.

```asm
; Source    M   X   Instruction       Interpretation
83:F9F3   8   8   RTL               ; Return with the record active.
```

### 82:8174

Acceleration convention for the capsule fragments.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Preserve caller status.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Mask vertical acceleration to the low unsigned byte.
82:817D  16   8   SBC $1C           ; Subtract upward speed from acceleration, then negate the result.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Save upward speed minus $40 for these fragments.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Isolate the horizontal acceleration byte.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Save horizontal velocity minus zero for this producer.
82:8193  16   8   BRA $82:820B      ; Join the common position integrator with the updated velocities.
```

### 80:FBCA

Nearby regular $67 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $83E7E1       ; Enter the actor that can supply the capsule trigger.
80:FBCE   8   8   RTS               ; Return to the regular scan.
```

### 83:E7E1

Select the active controller of actor $67.

```asm
; Source    M   X   Instruction       Interpretation
83:E7E1   8   8   LDX $01           ; Fetch the main byte offset.
83:E7E3   8   8   JMP ($E7E6,X)     ; Offset two selects the active branch in bank $83.
```

### 83:E85E

Actor $67 action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:E85E   8   8   LDA $7F8349
83:E862   8   8   ORA $33
83:E864   8   8   STA $11           ; Update the current attribute byte.
83:E866   8   8   LDX $02           ; Read the active action.
83:E868   8   8   JSR ($E8C6,X)     ; Offset $16 reaches the substate table used by the trigger writer.
```

### 83:EC91

Select trigger preparation or countdown.

```asm
; Source    M   X   Instruction       Interpretation
83:EC91   8   8   LDX $03           ; Read the active substate.
83:EC93   8   8   JMP ($EC96,X)     ; Offsets $0C and $0E select alignment and the trigger countdown respectively.
```

### 83:EDF6

Start the trigger countdown when the neighboring actor is near X = 2864.

```asm
; Source    M   X   Instruction       Interpretation
83:EDF6   8   8   REP #$20          ; Use 16-bit coordinates.
83:EDF8  16   8   LDA $05
83:EDFA  16   8   SEC
83:EDFB  16   8   SBC #$0B30        ; Subtract world X $0B30.
83:EDFE  16   8   BPL $83:EE04      ; A negative result is negated to obtain its magnitude.
83:EE00  16   8   EOR #$FFFF
83:EE03  16   8   INC A
83:EE04  16   8   CMP #$0002
83:EE07  16   8   BCS $83:EE20      ; Distances of at least two bypass timer installation.
83:EE09  16   8   LDA #$0B30
83:EE0C  16   8   STA $05           ; Snap the integer X coordinate.
83:EE0E  16   8   SEP #$20          ; Return to byte A.
83:EE10   8   8   LDA #$3C
83:EE12   8   8   STA $34           ; Seed 60 updates.
83:EE14   8   8   STZ $33           ; Clear the local attribute overlay.
83:EE16   8   8   LDA #$0E
83:EE18   8   8   STA $03           ; Select countdown substate $0E.
```

### 83:EE37

A concrete nonzero writer to the capsule trigger.

```asm
; Source    M   X   Instruction       Interpretation
83:EE37   8   8   DEC $34           ; Decrement the timer in the other regular actor.
83:EE39   8   8   BNE $83:EE42      ; Continue animating if time remains.
83:EE3B   8   8   LDA #$10
83:EE3D   8   8   STA $03           ; Set that actor substate to $10.
83:EE3F   8   8   STA $1F40         ; Publish the same value $10 to $1F40. The capsule only observes zero versus nonzero.
83:EE42   8   8   JSL $848EEA       ; Advance the script.
83:EE46   8   8   RTS
```

### 88:DBD9

A separate encounter progression write changes later capsule initialization.

```asm
; Source    M   X   Instruction       Interpretation
88:DBD9   8   8   LDA $1F2C         ; Read the encounter window status on the reviewed actor $69 path.
88:DBDC   8   8   BMI $88:DBE9      ; A set sign bit bypasses the write.
88:DBDE   8   8   LDA #$08
88:DBE0   8   8   STA $02           ; Select action eight.
88:DBE2   8   8   LDA #$02
88:DBE4   8   8   STA $1F7D         ; Publish state two to $1F7D. An already waiting capsule does not repeat this comparison.
88:DBE7   8   8   STZ $0C           ; Clear the local link byte.
```

### 84:8000

Both capsule paths call the zero-offset map operation with A equal to two.

```asm
; Source    M   X   Instruction       Interpretation
84:8000   8   8   PHP               ; Preserve caller flags.
84:8001   8   8   SEP #$30          ; Force byte widths.
84:8003   8   8   STZ $002C         ; Clear the low X adjustment byte.
84:8006   8   8   STZ $002D         ; Clear high X adjustment.
84:8009   8   8   STZ $002E         ; Clear low Y adjustment.
84:800C   8   8   STZ $002F         ; Clear high Y adjustment.
84:800F   8   8   BRA $84:8014      ; Continue with the action selector still in A.
```

### 84:8014

Resolve the per-stage map operation and establish its bank.

```asm
; Source    M   X   Instruction       Interpretation
84:8014   8   8   XBA               ; Temporarily exchange accumulator bytes to clear the hidden high byte.
84:8015   8   8   LDA #$00
84:8017   8   8   XBA
84:8018   8   8   ASL A             ; Double selector two to four, leaving carry clear.
84:8019   8   8   TAY
84:801A   8   8   PHD
84:801B   8   8   PHB
84:801C   8   8   LDA #$84
84:801E   8   8   PHA
84:801F   8   8   PLB               ; Install DB $84.
84:8020   8   8   PEA $0000
84:8023   8   8   PLD               ; Set D to zero for the map scratch words.
84:8024   8   8   TYA
84:8025   8   8   LDX $1F7A         ; Stage 09 indexes the directory byte at $84:B8AB.
84:8028   8   8   ADC $B8A2,X       ; Add $AB to four. The resulting byte index is $AF.
84:802B   8   8   TAX
84:802C   8   8   LDA $B8A2,X       ; Read the low address at $84:B951.
84:802F   8   8   STA $20           ; Save the low byte.
84:8031   8   8   LDA $B8A3,X       ; Read the high address byte separately.
84:8034   8   8   STA $21           ; Complete the $BA22 pointer.
84:8036   8   8   REP #$10          ; Use word indexes for the map traversal.
84:8038   8  16   LDX #$5000
84:803B   8  16   STX $1FA1         ; Set the default output base.
84:803E   8  16   LDX $0B95
84:8041   8  16   STX $1FAD         ; Save the default map context.
84:8044   8  16   LDX #$0000        ; Start with no additional layer offset.
84:8047   8  16   LDA ($20)
84:8049   8  16   BNE $84:804E      ; A nonzero header continues to layer selection.
84:804B   8  16   JMP $80E9         ; An empty operation would instead restore the caller.
```

### 84:804E

Decode stage 09 selector two as four horizontal two-cell runs.

```asm
; Source    M   X   Instruction       Interpretation
84:804E   8  16   LSR A             ; Shift header one into carry.
84:804F   8  16   BCS $84:8060      ; Carry set preserves the zero layer offset and skips the alternate layer setup.
84:8051   8  16   LDX #$5800
84:8054   8  16   STX $1FA1         ; Other headers can replace the output base.
84:8057   8  16   LDX $0B98
84:805A   8  16   STX $1FAD         ; Other headers can replace the map context.
84:805D   8  16   LDX #$8600
84:8060   8  16   STX $28           ; Save the selected layer offset.
84:8062   8  16   LDY #$0001        ; Skip the one-byte header.
84:8065   8  16   REP #$20          ; Use word A for run decoding.
84:8067  16  16   STZ $1FA5         ; Reset the pending update count.
84:806A  16  16   STZ $1FA3         ; Reset per-run state.
84:806D  16  16   LDX #$0020        ; Start with a horizontal stride.
84:8070  16  16   STZ $1FA9         ; Set coordinate index zero for X.
84:8073  16  16   LDA ($20),Y
84:8075  16  16   AND #$007F        ; Mask the run control low seven bits.
84:8078  16  16   BEQ $84:80E9      ; Zero terminates the command list at $84:BA3F.
84:807A  16  16   LSR A             ; Each actual control is $84. Shifting four yields two cells and clear carry.
84:807B  16  16   BCC $84:8086      ; Clear carry keeps X as the coordinate to advance.
84:807D  16  16   LDX #$0001
84:8080  16  16   INC $1FA9         ; The other branch moves to the Y scratch word by two increments.
84:8083  16  16   INC $1FA9
84:8086  16  16   STX $08           ; Save the update stride.
84:8088  16  16   STA $0A           ; Store the cell count.
84:808A  16  16   LDA ($20),Y
84:808C  16  16   AND #$0081
84:808F  16  16   STA $1FA7         ; Preserve control bits seven and zero separately.
84:8092  16  16   INY
84:8093  16  16   LDA ($20),Y
84:8095  16  16   CLC
84:8096  16  16   ADC $2C           ; Add the zero X adjustment.
84:8098  16  16   STA $00           ; Store the absolute start X.
84:809A  16  16   INY
84:809B  16  16   INY
84:809C  16  16   LDA ($20),Y
84:809E  16  16   CLC
84:809F  16  16   ADC $2E           ; Add the zero Y adjustment.
84:80A1  16  16   STA $02           ; Store the absolute start Y.
84:80A3  16  16   INY
84:80A4  16  16   INY
84:80A5  16  16   LDA ($20),Y
84:80A7  16  16   CLC
84:80A8  16  16   ADC $20           ; Add the relative data offset to the operation base.
84:80AA  16  16   STA $24           ; Save the resulting source word address.
84:80AC  16  16   INY
```

### 84:80AE

Header one chooses the normal map index calculation.

```asm
; Source    M   X   Instruction       Interpretation
84:80AE  16  16   PHY               ; Preserve the next run offset.
84:80AF  16  16   LDA $28
84:80B1  16  16   BNE $84:80B8      ; A nonzero layer offset would enter the alternate path.
84:80B3  16  16   JSR $916A         ; Compute the default map index from the absolute coordinates.
84:80B6  16  16   BRA $84:80BB      ; Continue to the map write.
```

### 84:80BB

Apply cell words in WRAM and advance the selected coordinate.

```asm
; Source    M   X   Instruction       Interpretation
84:80BB  16  16   PLY               ; Restore the run cursor.
84:80BC  16  16   CLC
84:80BD  16  16   ADC $28           ; Add the layer bias, zero for this operation.
84:80BF  16  16   TAX
84:80C0  16  16   LDA ($24)         ; Read a word from the resolved data pointer.
84:80C2  16  16   STA $7E2000,X     ; Write the logical map word at $7E:2000 plus the calculated byte offset.
84:80C6  16  16   JSR $80ED         ; Perform the follow-up update check.
84:80C9  16  16   INC $24           ; Two increments advance one source word.
84:80CB  16  16   INC $24
84:80CD  16  16   PHX
84:80CE  16  16   LDX $1FA9         ; Choose the scratch coordinate. These runs use X.
84:80D1  16  16   LDA $00,X
84:80D3  16  16   CLC
84:80D4  16  16   ADC #$0010        ; Advance sixteen pixels.
84:80D7  16  16   STA $00,X         ; Store the next coordinate.
84:80D9  16  16   PLX
84:80DA  16  16   DEC $0A           ; Consume one cell.
84:80DC  16  16   BNE $84:80AE      ; Repeat until the run ends.
84:80DE  16  16   LDA $1FA3
84:80E1  16  16   BEQ $84:80E6      ; Skip the deferred service if no update was marked.
84:80E3  16  16   JSR $8158         ; Submit the pending update.
84:80E6  16  16   JMP $8067         ; Read the next seven-byte descriptor.
```

### 84:80E9

Restore the map operation caller.

```asm
; Source    M   X   Instruction       Interpretation
84:80E9  16  16   PLB               ; Restore the data bank.
84:80EA  16  16   PLD               ; Restore D to the capsule slot.
84:80EB  16  16   PLP               ; Restore the caller flags and widths.
```

### 84:80EC

Return to the capsule after PLP.

```asm
; Source    M   X   Instruction       Interpretation
84:80EC   8   8   RTL               ; Both capsule callers entered with byte A and byte indexes.
```

## Sources

- `docs/levels/x1-09-event-writer.md`
- `tools/parity/test_x1_09_event_writer.py`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Objects/PrisionCapsule.cs`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/enemies/native/x1-small-explosion-slots.md`
- `tools/parity/test_x1_capsule_release.py`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/test_x1_armor_handoff.py`
- `tools/parity/native_object_programs.py`
- `docs/parity/native-code/x1/x1-actor-66.md`
- `docs/parity/native-code/x1/x1-shared-83d0da.md`
- `tools/parity/test_x1_capsule_pair.py`
- `tools/parity/native_camera_preload.py`

## Open questions

- LevelEntityLoader handles both original_object rows. BaseEngine.AddObjectEvent consults content modules before the X1 fallback. AddPrisionCapsule forwards only Origin and places a Sprite subclass with an empty constructor. That class implements none of the reviewed encounter gates, linked cleanup, fragment requests or map edits. Static routing does not establish the runtime effect of every optional module.
- test_x1_capsule_release enters the two horizontal markers at $85:9E5B and $85:9E63 separately, then fixes the camera at (2688,1280). The ordinary actor order is $67 at $0E68, $64 at $0EA8 and the dynamic $66/08 at $0EE8. Supply encounter byte $1F7D=1, object metadata set 4, a player at (2768,1423) with six HP and no body contact. The default test sets $67 to action $16 step $0E and a two-visit timer after setup at t0. On t2 the writer at $83:EE3F runs before $87:EDEB and $88:D418, so both consumers see $10. The owner clears the linked child on t34 and requests the fragments on t35.
- Run python -B tools/parity/test_x1_capsule_release.py --complete for the longer CPU path. The accepted stun request at $84:A04D after t2 is an input. No subsequent actor or player actions are supplied. The player sets the readiness bit at $81:8ED9 on t33. The dispatch at $83:EECA selects $16 on t77 and the writer publishes $10 on t392. The child is released on t424 and its slot becomes the first fragment on t425. Player, actor, terrain and small effects are exercised in that order after the request. Camera, object mapping, queue clearing and the clock are supplied. The actor command at $80:87A2 is intercepted. No continuous input route, original hit, other actor pools, frame timing or rendering is established.
- The probe records all 180 array bytes in the order subtype, X, Y, horizontal speed, upward speed for each fragment. At (2911,1419) the first has (2898,1390) and speeds (−448,1280), the last (2911,1444) and (−512,576). Setup in that same small-object pass uses the five descriptors at $86:E1C1..E1D4 (file $0361C1..0361D4). They share object key $96 and group $9D. No integration occurs until the next pass. After k=1 or 2 moves the Y change is −k times the initial upward speed plus 32k(k+1) in 1/256 pixel units. Ten slots reach submission on each of these passes.
- With 0, 1, 2, 18, 19, 20, 21 or 31 vacancies after cleanup, only the first min(vacancies,20) descriptors are read. The initializer preserves fraction bytes +$04 and +$07. A different, artificial case fills all 31 slots before initialization and supplies an old +$35 pointing at $1968. The failed allocation leaves it intact. Even a signal value of one starts the wait, after which the actor clears three words of the occupied record despite its unrelated ID. This now free record takes fragment zero, and the next search fails. Actual pressure or a naturally stale pointer remains unverified.
- Markers 49 and 54 individually enter the waiting path at $1F7D=0 or 1, and bypass it at 2 or $FF. The direct path and every capacity case issue the same eight word writes in $7E:46CA..474D from $84:BA22. With zero offsets, $84:90A0 returns zero for the 24 samples at X=2888,2904,2920,2936 and Y=1368..1448 in steps of 16, then $3B at all four points on Y=1464, both before and after. This says nothing about later refreshes or other terrain queries.
- test_x1_capsule_pair admits rows 49 and 54 in controlled crossings, with no intervening encounters. After initialization at t0, supply $1F40=1 on t1 only. Both owners count down even after the pulse clears, release $1928 and $1948 on t33, then exhaust the 31 small slots on t34. The second owner fails on its twelfth request. Reversing admission order reverses which origin gets all twenty slots. In either order both map operations write all eight words. Setting $1F7D=2 before admission also produces two full patches, with no child allocations.
- With row 49 first and the camera held at (2944,1280), each initialized fragment checks its old integer X in [2880,3264) and Y in [1216,1568) before moving. The first rejection is slot index ten on update nine, at X=2879. Its counter increments but its position stays unchanged. The last retirement is on update 69. Both immediate removal and the completed delayed case leave both event claims set and reject repeated horizontal crossings. These are isolated admissions, actor passes and small-object passes. They do not establish a route that would retain both owners during uninterrupted play.
- Type 3 IDs $64,$66,$67 occur 2,1,1 times respectively in X1, all on stage 09. In X2 the counts are 17,14,1 with none on stage 09. The X3 event directory has none. Neither later revision repeats the 180 bytes or the tested instruction sequences exactly. This does not identify the actors by number alone.
