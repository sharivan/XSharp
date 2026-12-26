# X3 — Intro fixed actor, linked flight and release to the player

$03:A85C (headerless file offset $01A85C). Stage 00 CP0, D=$0CC8, DBR $06, M8/X8. Outer action zero indexes $03:A844 by raw +$02. Player step $14 increments this slot after its pass. On the next pass initialize relative to the new camera position. Integrate a jump, follow the same owner at a different offset from the player, detach at camera X=2512, then take the previously decoded saber swing. A separate floor contact opens a 60-visit delay. A window job, delayed departure and one more dispatch after visibility clears all precede the player release.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed actor D=$0CC8 | +$00 | 1 | Active header. Cleared separately after step $14 advances to $16. | `03:A9FF` |
| Fixed actor D=$0CC8 | +$02 | 1 | Even substep for outer action zero. No extra scaling or bound check in $A841. | `03:A85C`, `03:A8C4`, `03:A902`, `03:A984`, `03:A99D` |
| Fixed actor D=$0CC8 | +$05 | 2 | Integer X. First set from the camera, then read from the linked slot with a 24-pixel offset. | `03:A894`, `03:A8E2` |
| Fixed actor D=$0CC8 | +$08 | 2 | Integer Y compared to $0178 during descent, then taken directly from the linked actor. | `03:A89D`, `03:A8BB`, `03:A8E7` |
| Fixed actor D=$0CC8 | +$11 | 1 | Initial attributes $3C. Later masked during the saber effect request. | `03:A873` |
| Fixed actor D=$0CC8 | +$18 | 1 | Initial byte set to $30. | `03:A862` |
| Fixed actor D=$0CC8 | +$1A | 2 | Signed 8.8 X speed, starting at -1 then reset to +6 on detachment. | `03:A8A7`, `03:A8F9` |
| Fixed actor D=$0CC8 | +$1C | 2 | Signed 8.8 Y speed with positive upward. Test bit 7 of the high byte after applying gravity. | `03:A8A2`, `03:A8B5`, `03:A8FE` |
| Fixed actor D=$0CC8 | +$1E | 2 | Vertical then horizontal acceleration bytes $40 and zero. | `03:A8AC` |
| Fixed actor D=$0CC8 | +$2B | 1 | Bit 2 from floor probe gates the first delay. | `03:A97B`, `03:A97D` |
| Fixed actor D=$0CC8 | +$3C | 1 | Byte countdown to the window, then a second 60 visits deferred until after the window. | `03:A98A`, `03:A991`, `03:A9A3` |
| Fixed actor D=$0CC8 | +$43 | 1 | Pose used when the window releases the actor. | `03:A9AD` |
| Low WRAM | +$1E5D | 2 | Current camera X, used at initialization and before the $09D0 split. | `03:A88D`, `03:A8E9` |
| Low WRAM | +$1E60 | 2 | Current camera Y at activation. | `03:A896` |
| Low WRAM | +$1F57 | 2 | Low address of the slot created by the player. The two indexed loads use DBR $06. | `03:A8D8`, `03:A8DB`, `03:A8E4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A844` | `5C A8` | `03` | `03:A85C` | `03:A841` | Initialize after the exact player trigger. |
| `03:A846` | `B1 A8` | `03` | `03:A8B1` | `03:A841` | Integrate until descending at or below Y=376. |
| `03:A848` | `D6 A8` | `03` | `03:A8D6` | `03:A841` | Read the linked owner and test camera X. |
| `03:A850` | `91 A9` | `03` | `03:A991` | `03:A841` | First post-landing delay. |
| `03:A85A` | `FF A9` | `03` | `03:A9FF` | `03:A841` | Release the fixed slot. |
| `03:A865` | `37 BB` | `03` | `03:BB37` | `03:A864` | Set up the opening owner. |
| `03:A86A` | `67 B9 04` | encoded | `04:B967` | `03:A869` | Select pose $52. |
| `03:A86E` | `A2 BC 04` | encoded | `04:BCA2` | `03:A86D` | Refresh animation state. |
| `03:A87E` | `4A 80 01` | encoded | `01:804A` | `03:A87D` | First palette request. |
| `03:A888` | `4A 80 01` | encoded | `01:804A` | `03:A887` | Second palette request. |
| `03:A8B2` | `F8 D6 02` | encoded | `02:D6F8` | `03:A8B1` | Advance and integrate. |
| `03:A8CB` | `67 B9 04` | encoded | `04:B967` | `03:A8CA` | Select pose $6F. |
| `03:A8CF` | `A2 BC 04` | encoded | `04:BCA2` | `03:A8CE` | Refresh animation state. |
| `03:A8D3` | `36 D6 02` | encoded | `02:D636` | `03:A8D2` | Post owner. |
| `03:A8F4` | `11 BB` | `03` | `03:BB11` | `03:A8F3` | Advance the existing pose. |
| `03:A909` | `04 BB` | `03` | `03:BB04` | `03:A908` | New motion pose. |
| `03:A971` | `F6 BA` | `03` | `03:BAF6` | `03:A970` | Clamp before this integration. |
| `03:A974` | `F8 D6 02` | encoded | `02:D6F8` | `03:A973` | Apply motion. |
| `03:A978` | `F7 C0 04` | encoded | `04:C0F7` | `03:A977` | Refresh terrain contact. |
| `03:A982` | `11 BB` | `03` | `03:BB11` | `03:A981` | Advance the airborne pose. |
| `03:A98F` | `04 BB` | `03` | `03:BB04` | `03:A98E` | Set landing pose. |
| `03:A996` | `4A B9 04` | encoded | `04:B94A` | `03:A995` | Advance pose during the first countdown. |
| `03:A99A` | `36 D6 02` | encoded | `02:D636` | `03:A999` | Post owner. |
| `03:A9A8` | `B1 FC 02` | encoded | `02:FCB1` | `03:A9A7` | Post window request $30. |
| `03:A9B2` | `04 BB` | `03` | `03:BB04` | `03:A9B1` | Select pose while waiting. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A841

Reuse the substep dispatch in x3-shared-03bb11.

```asm
; Source    M   X   Instruction       Interpretation
03:A841   8   8   JMP ($A844,X)     ; X already contains an even +$02. Prior notes document the swing, drop, window wait and exit motion.
```

### 03:A85C

Step zero. Choose the owner pose and palette requests, then place the actor beyond the camera.

```asm
; Source    M   X   Instruction       Interpretation
03:A85C   8   8   INC $02           ; Advance by two before any calls.
03:A85E   8   8   INC $02
03:A860   8   8   LDA #$30
03:A862   8   8   STA $18           ; Set +$18=$30.
03:A864   8   8   JSR $BB37         ; Set up the fixed owner used for the opening poses.
03:A867   8   8   LDA #$52
03:A869   8   8   JSL $04B967       ; Select $52, then refresh the animation data.
03:A86D   8   8   JSL $04BCA2
03:A871   8   8   LDA #$3C
03:A873   8   8   STA $11           ; Set +$11=$3C. The later saber allocation uses its high palette bits.
03:A875   8   8   REP #$10          ; X16 while A remains a byte. Load X and Y separately for each request.
03:A877   8  16   LDX #$0050
03:A87A   8  16   LDY #$00D0
03:A87D   8  16   JSL $01804A       ; Call the palette service with X=$0050, Y=$00D0.
03:A881   8  16   LDX #$0070
03:A884   8  16   LDY #$00D2
03:A887   8  16   JSL $01804A       ; Second pair $0070, $00D2. These two calls precede position setup.
03:A88B   8  16   REP #$20
03:A88D  16  16   LDA $1E5D
03:A890  16  16   CLC
03:A891  16  16   ADC #$0100
03:A894  16  16   STA $05           ; Integer X = current camera X + 256. This is one camera update after the $0920 equality.
03:A896  16  16   LDA $1E60
03:A899  16  16   CLC
03:A89A  16  16   ADC #$00E0
03:A89D  16  16   STA $08           ; Integer Y = camera Y + 224. Both sums use explicit CLC.
03:A89F  16  16   LDA #$0700
03:A8A2  16  16   STA $1C           ; Initial upward speed $0700.
03:A8A4  16  16   LDA #$FF00
03:A8A7  16  16   STA $1A           ; Move left one pixel per pass.
03:A8A9  16  16   LDA #$0040
03:A8AC  16  16   STA $1E           ; Vertical acceleration $40 and zero horizontal acceleration. Return in byte widths.
03:A8AE  16  16   SEP #$30
03:A8B0   8   8   RTL
```

### 03:A8B1

Step $02. Test downward motion and then the new integer Y.

```asm
; Source    M   X   Instruction       Interpretation
03:A8B1   8   8   JSL $02D6F8       ; Integrate the actor before both tests.
03:A8B5   8   8   BIT $1D           ; The new speed must be negative. Do not accept the initial Y on ascent.
03:A8B7   8   8   BPL $03:A8D2
03:A8B9   8   8   REP #$20
03:A8BB  16   8   LDA $08
03:A8BD  16   8   CMP #$0178        ; M16 CMP threshold 376. After SEP, BMI still uses the sign of the word difference.
03:A8C0  16   8   SEP #$20
03:A8C2   8   8   BMI $03:A8D2
03:A8C4   8   8   INC $02           ; Advance to step four. In the stage trace the new Y is already 385.
03:A8C6   8   8   INC $02
03:A8C8   8   8   LDA #$6F
03:A8CA   8   8   JSL $04B967       ; Select pose $6F. Following the owner starts on the next pass.
03:A8CE   8   8   JSL $04BCA2
03:A8D2   8   8   JML $02D636       ; Tail to sprite processing on either path.
```

### 03:A8D6

Step $04. Follow the linked coordinates before deciding whether to separate.

```asm
; Source    M   X   Instruction       Interpretation
03:A8D6   8   8   REP #$30
03:A8D8  16  16   LDX $1F57         ; X16 loads the $1F57 address recorded by player script $04:9641. No local header test.
03:A8DB  16  16   LDA $0005,X
03:A8DE  16  16   CLC
03:A8DF  16  16   ADC #$0018        ; Use owner X + 24 modulo 65536. The player instead uses owner X - 32.
03:A8E2  16  16   STA $05
03:A8E4  16  16   LDA $0008,X
03:A8E7  16  16   STA $08           ; Exact owner Y here, versus Y - 16 for the player.
03:A8E9  16  16   LDA $1E5D
03:A8EC  16  16   CMP #$09D0
03:A8EF  16  16   BPL $03:A8F6      ; Detach for nonnegative (camera X - 2512) in M16. No unsigned BCS.
03:A8F1  16  16   SEP #$30
03:A8F3   8   8   JMP $BB11         ; Otherwise advance the old pose and post it.
```

### 03:A8F6

First qualifying follow sets velocities but does not move a second time.

```asm
; Source    M   X   Instruction       Interpretation
03:A8F6  16  16   LDA #$0600
03:A8F9  16  16   STA $1A           ; Horizontal speed +6 pixels per pass.
03:A8FB  16  16   LDA #$0380
03:A8FE  16  16   STA $1C           ; Initial upward speed +3.5. The next step uses $02:D6F8.
03:A900  16  16   SEP #$30
03:A902   8   8   INC $02           ; Advance to $06 in M8.
03:A904   8   8   INC $02
03:A906   8   8   LDA #$72
03:A908   8   8   JMP $BB04         ; Pose $72 through the common entry. Step $06 and the swing are in x3-shared-03bb11.
```

### 03:A970

Step $0A. Clamp, integrate, then test the fixed actor against the map.

```asm
; Source    M   X   Instruction       Interpretation
03:A970   8   8   JSR $BAF6         ; Apply the existing $FA80 velocity test before movement.
03:A973   8   8   JSL $02D6F8       ; Subtract acceleration as part of this step, even just after a clamp.
03:A977   8   8   JSL $04C0F7       ; Refresh the contact result here. The player has a different location and contact byte.
03:A97B   8   8   LDA $2B
03:A97D   8   8   BIT #$04          ; Bit 2 at +$2B indicates the actor reached the floor.
03:A97F   8   8   BNE $03:A984
03:A981   8   8   JMP $BB11         ; No floor yet. Advance the pose and post.
```

### 03:A984

First floor contact starts a separate timer.

```asm
; Source    M   X   Instruction       Interpretation
03:A984   8   8   INC $02           ; Advance to $0C.
03:A986   8   8   INC $02
03:A988   8   8   LDA #$3C
03:A98A   8   8   STA $3C           ; Install 60. First decrement is on the following visit.
03:A98C   8   8   LDA #$50
03:A98E   8   8   JMP $BB04         ; Select pose $50 and post. The player lands twelve visits later in this run.
```

### 03:A991

Step $0C. Tick the old pose during the 59 nonzero remainders.

```asm
; Source    M   X   Instruction       Interpretation
03:A991   8   8   DEC $3C           ; Predecrement in byte mode. A zero seed would wrap to $FF.
03:A993   8   8   BEQ $03:A99D
03:A995   8   8   JSL $04B94A       ; This advance is bypassed on expiration.
03:A999   8   8   JML $02D636       ; Post without returning to the caller in this bank.
```

### 03:A99D

Expiration. Post the request and hold the next delay across the window.

```asm
; Source    M   X   Instruction       Interpretation
03:A99D   8   8   INC $02           ; Advance to $0E. Its $03:BAD1 wait observes $1F3F before the window updates.
03:A99F   8   8   INC $02
03:A9A1   8   8   LDA #$3C
03:A9A3   8   8   STA $3C           ; Reload 60, consumed later by step $10 at $03:A9B4.
03:A9A5   8   8   LDA #$30
03:A9A7   8   8   JSL $02FCB1       ; A=$30 requests the stage window. There is no inline wait or result branch here.
03:A9AB   8   8   LDA #$50
03:A9AD   8   8   STA $43           ; Save pose $50 for the transition out of the window wait.
03:A9AF   8   8   LDA #$87
03:A9B1   8   8   JMP $BB04         ; Select $87 immediately through $03:BB04.
```

### 03:A9FF

Step $16, one visit after the visibility check at $03:A9F2 stopped posting.

```asm
; Source    M   X   Instruction       Interpretation
03:A9FF   8   8   STZ $00           ; Only clear the fixed header. The player tests this same byte at $04:974D later on this pass.
03:AA01   8   8   RTL               ; Return long. The old +$02 remains $16.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f49b-09.md`
- `docs/parity/native-code/x3/x3-event-0b.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-actor-17.md`
- `docs/parity/native-code/x3/x3-pool-f527-13.md`
- `docs/parity/native-code/x3/x3-pool-f527-12.md`
- `docs/parity/native-code/x3/x3-pool-f527-0a.md`
- `docs/parity/native-code/x3/x3-service-04b645.md`
- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-shared-07fd20.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Logical/CameraIntro.cs`
- `tests/XSharp.LevelSmoke/LevelAnimationSmoke.cs`
- `docs/parity/native-code/x3/x3-shared-03aef9.md`
- `docs/parity/native-code/x3/x3-shared-03b23b.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-02.md`

## Open questions

- Regression. In test_x3_intro_flight the stage 00 CP0 player activates the slot at t878 after the fixed pass. Initialize at t879 from camera (2338,256). Advance at t908, detach at t966, start the swing at t971, leave it at t1015, and contact ground at t1135 at (2694,1191). These are dispatch counts starting at t0=$00:9C40 after READY. Direct controls include negative wrapped comparisons, a coordinate wrap and a linked record with inactive header.
- The t1195 request sets $1F3F=$80. Slot $1818 runs #$2A. The $00:E624 task runs on t1287..1443 with held bit 7 supplied only to that job. The latch clears on t1493. Resume from $03:BAEE on t1494, leave the second delay on t1554, start departure on t1562, finish visibility on t1582. At t1583 $03:A9FF runs before $04:9752. The player then has delays of 20 and 220 before its last step.
- Timing control. Start just request $30 through $00:E97B and grant each scheduler scan. A held bit available from the first admission gives 157 admissions to retirement. Delaying availability by 160 or 300 admissions gives 277 or 411, respectively. The no-hold run stops at $00:E7A9 on admission 177 with slot $60 still active. Do not generalize these isolated tests to an exact gameplay or video duration.
- XSharp. CameraIntro and RunBackgroundCrossing model a pre-READY pan with no player. A handoff at the target camera position misses this post-contact dialogue, the visibility-dependent release, and a live player waiting for the fixed slot. The comparison is against source. START, effects under allocation pressure and visual equivalence are untested here.
