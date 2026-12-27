# X1 — Turn Cannon mounting, volleys and projectile lifetimes

X1 USA 1.0, header $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. BaseEngine maps type 3 ID $17 to Turn Cannon. The matching bank $87 handler, hitbox and split barrel offsets support that identification. The seven-byte event records were read from the stage directory at $85:82C2 + 2*stage. The first checked ID $17 record is $85:9658, stage $06 index 50. The earlier enemy loop selects byte A and indexes for the controller. Projectile and effect allocation returns byte A and word indexes, with Z set for the first slot whose activity and phase word is zero. All 24 direct placements agree between the bank $85 event streams and the five packages, including 15 inverted and nine normal. No direct entry has bit 7 set. Nine separate type 3 ID $16 records can request a child, six in stage $07 and three in $0A. They write child parameter $80 and parent Y minus 17 using the incoming borrow. A mounted child signals death through the parent. A standalone cannon requests drop row zero. The two firing modes share the shot and smoke allocation order but use different projectile controllers. Both timers start at 96 and permit at most 95 uninterrupted movement calls. Horizontal contact precedes X-only motion and retirement uses presentation bounds. Diagonal motion precedes contact and uses the larger live-area rectangle. Direct placements are listed below by decimal native event index, hexadecimal parameter and decimal pixel coordinates. Stage $06 50/$01@(4127,873), 52/$00@(4239,1062), 53/$01@(4352,1065), 54/$01@(4477,1113), 57/$00@(4602,1188), 59/$01@(4624,1113), 60/$00@(4814,1142), 61/$01@(4854,1001). Stage $07 43/$01@(1408,137). Stage $09 20/$00@(1762,1973), 21/$01@(1798,1897), 25/$01@(1959,1897), 27/$00@(1999,1973), 33/$01@(2162,1897). Stage $0A 42/$01@(3416,634), 45/$01@(3438,554). Stage $0B 0/$01@(96,586), 2/$01@(171,586), 60/$01@(3008,538), 61/$00@(3008,644), 67/$00@(3109,692), 72/$01@(3304,538), 73/$00@(3304,692), 78/$00@(3473,660). The actual $87:9944 dispatch (file $039944) matches 191 consecutive records each for a stage $06 marker 50 fixed cannon and a stage $07 marker 39 platform child, including both firing markers. One-based calls 82 and 191 correspond to fixture ages 81 and 190. A separate pass starting at $80:D24D on call 82 reaches the shot bank before the platform and its cannon. Newly allocated $09 smoke runs in the same pass. The diagonal shot in $1428 first reaches $83:AE3F on call 83 and moves on 84. The fixed-cannon contact checks reach $86:CA4D..CA50 and $86:CA57..CA5A via $84:9C0E with an off-axis player. Actual reads and source offsets are in native_x1_platform_tables.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Turn Cannon direct page, $0E68 + $40*n | +$01 | 1 | Even byte offset in the four-entry directory. Direct placements start at zero. A platform initializes its child at two. Four waits for script readiness and six processes script commands. | `87:9944`, `87:99BF`, `87:99F1` |
| Turn Cannon direct page, $0E68 + $40*n | +$02 | 1 | Set to zero on rotation setup, then four for normal and six for inverted on entering state six. The actual shot decision uses +$0F. | `87:99C1`, `87:99DB`, `87:99E7` |
| Turn Cannon direct page, $0E68 + $40*n | +$05 | 2 | Integer X used for signed muzzle offsets. Position fractions in child records are not copied from the parent. | `87:9AC2`, `87:9B21`, `87:9B5D` |
| Turn Cannon direct page, $0E68 + $40*n | +$08 | 2 | Integer Y used for shot and smoke origins. The mounted initializer places this word seventeen pixels above the platform. | `87:9ACD`, `87:9B2C`, `87:9B68`, `87:9921` |
| Turn Cannon direct page, $0E68 + $40*n | +$0A | 1 | Enemy ID $17, distinct from projectile and smoke selectors. | `80:D556`, `87:98FC` |
| Turn Cannon direct page, $0E68 + $40*n | +$0B | 1 | Bit zero selects inverted placement. Bit 7 enables the low-WRAM owner link, pause writes and deferred destruction. The 24 direct events have parameters zero or one. | `87:9959`, `87:99AA`, `87:99D4`, `87:99FD`, `87:9A10`, `87:9B07`, `87:9B4E` |
| Turn Cannon direct page, $0E68 + $40*n | +$0F | 1 | Rotation tests bit 1 before advancing. During state six a negative byte restarts rotation, zero releases pause, one emits diagonal shots and two emits horizontal shots. Other positive values only hold pause. | `87:99CE`, `87:9A0A`, `87:9A1D` |
| Turn Cannon direct page, $0E68 + $40*n | +$11 | 1 | Attribute byte. The handler merges its saved mask before the weapon gate and clears mask $0E on a surviving hit. | `87:994B`, `87:9969`, `87:998B`, `87:9A98`, `87:9AE3`, `87:9B45` |
| Turn Cannon direct page, $0E68 + $40*n | +$20 | 2 | World record offset $CA4D in ordinary data bank $86. The first four bytes describe a centered body with half extents 14 and 11. | `87:99A6` |
| Turn Cannon direct page, $0E68 + $40*n | +$26 | 1 | Contact damage initialized to three. | `87:9997` |
| Turn Cannon direct page, $0E68 + $40*n | +$27 | 1 | HP initialized to five. On the reviewed death route the sign of the weapon result selects the branch. | `87:9993` |
| Turn Cannon direct page, $0E68 + $40*n | +$28 | 1 | Body resistance selector three. | `87:9999` |
| Turn Cannon direct page, $0E68 + $40*n | +$33 | 2 | Low-WRAM parent address in a mounted cannon. The platform writes its direct-page value into this field. A 16-bit index follows it for parent +$35 and +$36. | `87:9975`, `87:9A03`, `87:9A16`, `87:992A` |
| Turn Cannon direct page, $0E68 + $40*n | +$36 | 1 | Saved attribute mask $0E from the initial +$11. This field belongs to the cannon and differs from the pause flag at the same offset on its parent. | `87:9949`, `87:998F`, `87:9A9A`, `87:9AE5`, `87:9B47` |
| Turn Cannon direct page, $0E68 + $40*n | +$39 | 1 | Rotation countdown seeded with 48. It is restored to one before each readiness check so unsuccessful checks cannot wrap the next decrement to $FF. | `87:99C5`, `87:99C8`, `87:99CC` |
| Linked ID $16 platform direct page | +$33 | 2 | Reciprocal child address. The platform uses it to propagate integer X or clear a mounted cannon. | `87:98F5`, `87:9825`, `87:9842` |
| Linked ID $16 platform direct page | +$35 | 1 | Zero for no child, positive for a live link, negative after a mounted death. The cannon writes $FF. The platform then clears the child control words and this marker. | `87:98F3`, `87:9979`, `87:9827`, `87:983A` |
| Linked ID $16 platform direct page | +$36 | 1 | Movement pause byte. The child clears it before processing a fresh state-six flag and increments it for any strictly positive flag. The platform tests it before motion. | `87:9A05`, `87:9A18`, `87:97FD` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$01 | 1 | Even selector byte in distinct two-entry projectile tables. Both initializers set two and return before first movement. | `83:A652`, `83:A65E`, `83:AE3F`, `83:AE58` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$05 | 2 | Integer X from the cannon plus a signed table word. The constructor leaves the retained fraction at +$04 alone. | `87:9AC4`, `87:9B23` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$08 | 2 | Integer Y from the cannon plus a signed offset. Fraction +$07 is not initialized by these constructors. | `87:9ACF`, `87:9B2E` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$0A | 1 | Projectile ID $13 for horizontal or $27 for diagonal. Each selects a separate bridge in bank $80. | `87:9AA6`, `87:9AF1`, `80:D4F9` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$0B | 1 | Horizontal selector five. The diagonal constructor has no corresponding write and its initializer selects five directly. | `87:9AAB`, `83:A676` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$0E | 1 | Visibility byte read after presentation by the horizontal shot. The diagonal shot instead tests carry from a distinct live-area service. | `83:A69E`, `82:80D6`, `82:80DD` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$1A | 2 | Signed X velocity in 1/256 pixel per motion update. Horizontal magnitude 512, diagonal magnitude 368. | `87:9ABB`, `87:9B04` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$1C | 2 | Signed native upward velocity. Diagonal fire writes +368 or -368. The horizontal route neither initializes this word nor integrates it. | `87:9B1A`, `83:A692`, `83:AE69` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$20 | 2 | Collision record offset $CA57 in data bank $86. The checked radius bytes are five and five. | `87:9AD5`, `87:9B34` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$38 | 1 | ID $27 timer. Starts at 96, decremented before motion. Zero retires the shot. | `83:AE5C`, `83:AE65` |
| Projectile slot $1428 + $40*n, n = 0..7 | +$39 | 1 | ID $13 timer. Starts at 96 and decrements before contact. Zero bypasses both contact and motion. | `83:A674`, `83:A67D` |
| Effect slot $1928 + $20*n, n = 0..30 | +$0A | 1 | Smoke ID $09 in the independent small-effect directory. | `87:9B3F`, `80:D36B` |
| Effect slot $1928 + $20*n, n = 0..30 | +$0B | 1 | Parameter zero. The sign-clear path enters the stationary script update immediately. | `87:9B42`, `81:F00E`, `81:F016` |
| Normal DBR $86, shot offsets at $CA5C | +$00 | 4 | Signed little-endian X and Y displacement words. Horizontal code uses offsets $00 and $04. Diagonal uses $10 and $14 with an extra eight for inverted orientation. The largest consumed byte is $CA7B. | `87:9ABE`, `87:9AC9`, `87:9B1D`, `87:9B28` |
| Normal DBR $86, smoke offsets at $CA7C | +$00 | 4 | Eight signed X,Y word pairs in the reviewed 32-byte span. Both firing modes add eight for an inverted muzzle. The two horizontal orientation pairs have equal values. | `87:9B55`, `87:9B59`, `87:9B64` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F921` | `3A FA` | `80` | `80:FA3A` | `80:D55A` | Enemy $17, word at $80:F8F3 + 2*$17. |
| `87:997F` | `87 99` | `87` | `87:9987` | `87:9946` | State $00 for direct placement. |
| `87:9981` | `8B 99` | `87` | `87:998B` | `87:9946` | State $02 skips the generic initializer. The platform supplies the missing descriptor. |
| `87:9983` | `C8 99` | `87` | `87:99C8` | `87:9946` | State $04 waits for both a countdown and an existing script bit. |
| `87:9985` | `F9 99` | `87` | `87:99F9` | `87:9946` | State $06 advances the script before testing the resulting flags. |
| `80:F7B9` | `53 F8` | `80` | `80:F853` | `80:D4FD` | Projectile $13, offset $26 from $80:F793. |
| `80:F7E1` | `B7 F8` | `80` | `80:F8B7` | `80:D4FD` | Projectile $27, offset $4E from $80:F793. |
| `83:A658` | `5C A6` | `83` | `83:A65C` | `83:A654` | Horizontal projectile phase zero. |
| `83:A65A` | `7D A6` | `83` | `83:A67D` | `83:A654` | Horizontal projectile phase two. |
| `83:AE44` | `48 AE` | `83` | `83:AE48` | `83:AE41` | Diagonal projectile phase zero. |
| `83:AE46` | `65 AE` | `83` | `83:AE65` | `83:AE41` | Diagonal projectile phase two. |
| `80:F3E1` | `84 F4` | `80` | `80:F484` | `80:D36F` | Effect $09, offset $12 from $80:F3CF. |
| `80:FA3B` | `44 99 87` | encoded | `87:9944` | `80:FA3A` | Long call for the cannon, followed by the local bridge return. |
| `87:994E` | `43 9B 84` | encoded | `84:9B43` | `87:994D` | Check weapons after state processing. |
| `87:9960` | `7F A3 84` | encoded | `84:A37F` | `87:995F` | Standalone lethal path selects drop row zero. |
| `87:9964` | `87 83 82` | encoded | `82:8387` | `87:9963` | Direct placement can rearm when released. |
| `87:996C` | `03 9B 84` | encoded | `84:9B03` | `87:996B` | Check player contact on the survivor paths. |
| `87:9970` | `B4 80 82` | encoded | `82:80B4` | `87:996F` | Tail-call presentation. |
| `87:9988` | `7D 82 82` | encoded | `82:827D` | `87:9987` | Read the generic ID descriptor at (ID-1)*2. |
| `87:99F5` | `EA 8E 84` | encoded | `84:8EEA` | `87:99F4` | Waiting script advance. |
| `87:99FA` | `EA 8E 84` | encoded | `84:8EEA` | `87:99F9` | Firing script advance. The flags are tested after this call. |
| `87:97F4` | `E5 98` | `87` | `87:98E5` | `87:97F3` | Platform child construction call. |
| `87:98EE` | `21 83 82` | encoded | `82:8321` | `87:98ED` | Allocate an enemy slot for the mounted cannon. |
| `87:9A29` | `58 83 82` | encoded | `82:8358` | `87:9A28` | First horizontal shot allocation. |
| `87:9A32` | `90 9A` | `87` | `87:9A90` | `87:9A31` | Left horizontal constructor. |
| `87:9A35` | `D3 82 82` | encoded | `82:82D3` | `87:9A34` | Left horizontal effect allocation. |
| `87:9A3E` | `3A 9B` | `87` | `87:9B3A` | `87:9A3D` | Left horizontal smoke. |
| `87:9A41` | `58 83 82` | encoded | `82:8358` | `87:9A40` | Right horizontal projectile allocation. |
| `87:9A4A` | `90 9A` | `87` | `87:9A90` | `87:9A49` | Right horizontal constructor. |
| `87:9A4D` | `D3 82 82` | encoded | `82:82D3` | `87:9A4C` | Right horizontal effect allocation. |
| `87:9A56` | `3A 9B` | `87` | `87:9B3A` | `87:9A55` | Right horizontal smoke. |
| `87:9A5E` | `58 83 82` | encoded | `82:8358` | `87:9A5D` | Left diagonal projectile allocation. |
| `87:9A67` | `DB 9A` | `87` | `87:9ADB` | `87:9A66` | Left diagonal constructor. |
| `87:9A6A` | `D3 82 82` | encoded | `82:82D3` | `87:9A69` | Left diagonal effect allocation. |
| `87:9A73` | `3A 9B` | `87` | `87:9B3A` | `87:9A72` | Left diagonal smoke. |
| `87:9A76` | `58 83 82` | encoded | `82:8358` | `87:9A75` | Right diagonal projectile allocation. |
| `87:9A7F` | `DB 9A` | `87` | `87:9ADB` | `87:9A7E` | Right diagonal constructor. |
| `87:9A82` | `D3 82 82` | encoded | `82:82D3` | `87:9A81` | Right diagonal effect allocation. |
| `87:9A8B` | `3A 9B` | `87` | `87:9B3A` | `87:9A8A` | Right diagonal smoke. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Normal projectile pass before the enemies. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Normal enemy pass. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal effect pass after the enemies. |
| `80:F854` | `52 A6 83` | encoded | `83:A652` | `80:F853` | Projectile $13 root. |
| `80:F8B8` | `3F AE 83` | encoded | `83:AE3F` | `80:F8B7` | Projectile $27 root. |
| `83:A68D` | `03 9B 84` | encoded | `84:9B03` | `83:A68C` | Horizontal pre-movement contact. |
| `83:A693` | `3E 82 82` | encoded | `82:823E` | `83:A692` | Horizontal X-only integration. |
| `83:A69B` | `B4 80 82` | encoded | `82:80B4` | `83:A69A` | Horizontal post-movement visibility. |
| `83:A6B0` | `A3 83 82` | encoded | `82:83A3` | `83:A6AF` | Horizontal retirement service. |
| `83:AE6A` | `0A 82 82` | encoded | `82:820A` | `83:AE69` | Diagonal two-axis integration. |
| `83:AE6E` | `03 9B 84` | encoded | `84:9B03` | `83:AE6D` | Diagonal post-movement contact. |
| `83:AE74` | `6E 80 82` | encoded | `82:806E` | `83:AE73` | Diagonal live-area test. |
| `83:AE7E` | `A3 83 82` | encoded | `82:83A3` | `83:AE7D` | Diagonal retirement service. |
| `80:F485` | `F1 EF 81` | encoded | `81:EFF1` | `80:F484` | Stationary muzzle effect root. |
| `81:F054` | `98 83 82` | encoded | `82:8398` | `81:F053` | Stationary effect retirement. |
| `87:99A4` | `4D CA` | `86` | `86:CA4D` | `87:99A6` | Four-byte body contact pointer. No additional bytes were observed here. |
| `87:9AD3` | `57 CA` | `86` | `86:CA57` | `87:9AD5` | Horizontal shot overlap rectangle. |
| `87:9B32` | `57 CA` | `86` | `86:CA57` | `87:9B34` | Diagonal shot overlap rectangle. |
| `87:9ABF` | `5C CA` | `86` | `86:CA5C` | `87:9ABE` | Horizontal X displacement with byte index zero or four. |
| `87:9ACA` | `5C CA` | `86` | `86:CA5C` | `87:9AC9` | Horizontal Y displacement at the next word. |
| `87:9B1E` | `5C CA` | `86` | `86:CA5C` | `87:9B1D` | Diagonal X displacement at byte indices $10, $14, $18 or $1C. |
| `87:9B29` | `5C CA` | `86` | `86:CA5C` | `87:9B28` | Diagonal Y displacement at the next word. |
| `87:9B5A` | `7C CA` | `86` | `86:CA7C` | `87:9B59` | Smoke X displacement. Eight pairs across both burst types and mount directions. |
| `87:9B65` | `7C CA` | `86` | `86:CA7C` | `87:9B64` | Smoke Y displacement at the next word. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Select an enemy from its type 3 ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; In the ordinary enemy pass the scanner sets D to $0E68 + $40*n and SEP #$30 selects byte registers before this dispatch.
80:D558   8   8   ASL A             ; Double ID $17 to obtain word-table offset $2E.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use the program-bank word at $80:F8F3 + $2E = $80:F921. The table contains bridge addresses.
```

### 80:FA3A

The ID $17 bridge enters the cannon controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA3A   8   8   JSL $879944       ; Call bank $87 with D on the cannon. The matching X1 factory route is BaseEngine.AddTurnCannon.
80:FA3E   8   8   RTS               ; Return to the enemy pass after the long return from the controller or its tail service.
```

### 87:9944

State execution precedes weapons, body contact and presentation.

```asm
; Source    M   X   Instruction       Interpretation
87:9944   8   8   LDX $01           ; Read the primary state directly as a byte offset. The four words immediately before $87:9987 occupy offsets $00, $02, $04 and $06.
87:9946   8   8   JSR ($997F,X)     ; The subroutine can allocate the full volley before checking whether the cannon dies this update.
87:9949   8   8   LDA $36
87:994B   8   8   TSB $11           ; Merge saved attribute bits into +$11.
87:994D   8   8   JSL $849B43       ; Call the shared weapon scanner. Its ordinary results use zero for no hit, a positive value for a surviving hit and $FF for lethal damage.
87:9951   8   8   BEQ $87:996B      ; Zero goes directly to player contact.
87:9953   8   8   BPL $87:9967      ; A positive result clears the three saved attribute bits for this pass.
87:9955   8   8   JSL $84A4AB       ; On the negative path request the death effect before reading the mounting flag.
87:9959   8   8   LDA $0B
87:995B   8   8   BMI $87:9973      ; A negative parameter selects the parent notification instead of the standalone reward.
87:995D   8   8   LDA #$00
87:995F   8   8   JSL $84A37F       ; A direct placement passes row zero to the drop service.
87:9963   8   8   JML $828387       ; Tail-call the placement release path. It can clear the linked claim before clearing the slot.
```

### 87:9967

Survivors apply player contact and refresh presentation.

```asm
; Source    M   X   Instruction       Interpretation
87:9967   8   8   LDA #$0E
87:9969   8   8   TRB $11           ; Clear +$11 bits 1 through 3 on a positive weapon result.
87:996B   8   8   JSL $849B03       ; Run the player overlap service after the weapon decision.
87:996F   8   8   JML $8280B4       ; Tail-call the presentation service. The body has no separate $82:806E test at this exit.
```

### 87:9973

Mounted death signals the owner instead of clearing the child directly.

```asm
; Source    M   X   Instruction       Interpretation
87:9973   8   8   REP #$10          ; Widen only indexes to read a 16-bit low-WRAM slot address.
87:9975   8  16   LDX $33           ; Load the parent pointer from cannon +$33.
87:9977   8  16   LDA #$FF
87:9979   8  16   STA $0035,X       ; Write $FF into parent +$35. No standalone drop or release is called on this branch.
87:997C   8  16   SEP #$10          ; Restore byte indexes for the bridge return.
87:997E   8   8   RTL
```

### 87:9987

A placed cannon uses generic initialization before the common setup.

```asm
; Source    M   X   Instruction       Interpretation
87:9987   8   8   JSL $82827D       ; The generic initializer loads the descriptor indexed by (ID-1)*2. ID $17 reads $8D and $87 at $86:A610. A mounted child starts at the following instruction.
87:998B   8   8   LDA $11           ; This is also the second primary-table destination, used when the parent has supplied the descriptor.
87:998D   8   8   AND #$0E
87:998F   8   8   STA $36           ; Keep only +$11 bits 1..3 in +$36.
87:9991   8   8   LDA #$05
87:9993   8   8   STA $27           ; Set HP to five.
87:9995   8   8   LDA #$03
87:9997   8   8   STA $26           ; Write contact damage three.
87:9999   8   8   STA $28           ; Select resistance row three.
87:999B   8   8   LDA #$04
87:999D   8   8   STA $12           ; Select presentation queue four.
87:999F   8   8   STZ $30           ; Clear the receiver inhibit byte.
87:99A1   8   8   REP #$20          ; Use word A for the collision offset.
87:99A3  16   8   LDA #$CA4D
87:99A6  16   8   STA $20           ; Write $CA4D. With DBR $86 the record has zero center offset and radii 14 and 11.
87:99A8  16   8   SEP #$20          ; Return to byte A for subtype handling.
```

### 87:99AA

Rotation and cycle restart use bit zero of the parameter.

```asm
; Source    M   X   Instruction       Interpretation
87:99AA   8   8   LDA $0B
87:99AC   8   8   LSR A             ; Move the orientation bit into carry.
87:99AD   8   8   BCS $87:99B7      ; Odd parameters select the inverted orientation.
87:99AF   8   8   LDA #$00
87:99B1   8   8   JSL $848F07       ; Even parameters select script zero. The negative end marker at $87:9A0C reenters this choice without resetting HP.
87:99B5   8   8   BRA $87:99BD      ; Join the common countdown setup.
```

### 87:99B7

Install a 48-count minimum rotation, then return.

```asm
; Source    M   X   Instruction       Interpretation
87:99B7   8   8   LDA #$08
87:99B9   8   8   JSL $848F07       ; Odd parameters select script eight.
87:99BD   8   8   LDA #$04
87:99BF   8   8   STA $01           ; Select primary offset four.
87:99C1   8   8   STZ $02           ; Clear the phase byte.
87:99C3   8   8   LDA #$30
87:99C5   8   8   STA $39           ; Seed +$39 with $30. This call returns without spending the first count.
87:99C7   8   8   RTS
```

### 87:99C8

The countdown opens a flag test instead of forcing an immediate shot.

```asm
; Source    M   X   Instruction       Interpretation
87:99C8   8   8   DEC $39           ; Decrement the byte once per rotation dispatch.
87:99CA   8   8   BNE $87:99F4      ; While nonzero advance the script without testing its flags.
87:99CC   8   8   INC $39           ; At zero restore one. Each further unsuccessful attempt therefore checks again on the next call.
87:99CE   8   8   LDA $0F
87:99D0   8   8   BIT #$02          ; Test bit 1 of the flags already present on entry.
87:99D2   8   8   BEQ $87:99F4      ; If absent, perform an advance and wait.
87:99D4   8   8   LDA $0B
87:99D6   8   8   LSR A
87:99D7   8   8   BCS $87:99E5      ; Carry after LSR selects the inverted setup.
87:99D9   8   8   LDA #$04
87:99DB   8   8   STA $02           ; Even parameters write phase four.
87:99DD   8   8   LDA #$01
87:99DF   8   8   JSL $848F07       ; Select script one.
87:99E3   8   8   BRA $87:99EF      ; Both orientations enter primary state six without running its pause logic yet.
```

### 87:99E5

The inverted path uses a separate phase and selector.

```asm
; Source    M   X   Instruction       Interpretation
87:99E5   8   8   LDA #$06
87:99E7   8   8   STA $02           ; Write phase six for an odd orientation.
87:99E9   8   8   LDA #$09
87:99EB   8   8   JSL $848F07       ; Select script nine.
87:99EF   8   8   LDA #$06
87:99F1   8   8   STA $01           ; Write state six for either orientation.
87:99F3   8   8   RTS               ; Return before touching the owner pause byte, even if the first script flags are nonzero.
```

### 87:99F4

Rotation progress.

```asm
; Source    M   X   Instruction       Interpretation
87:99F4   8   8   JSL $848EEA       ; Advance once. A newly loaded gate bit can only be tested on a later call.
87:99F8   8   8   RTS
```

### 87:99F9

State six advances before interpreting pause and fire flags.

```asm
; Source    M   X   Instruction       Interpretation
87:99F9   8   8   JSL $848EEA       ; Advance the script first. Its PHP and PLP preserve the incoming byte widths.
87:99FD   8   8   LDA $0B
87:99FF   8   8   BPL $87:9A0A      ; A nonnegative parameter has no owner.
87:9A01   8   8   REP #$10          ; Temporarily widen indexes only.
87:9A03   8  16   LDX $33
87:9A05   8  16   STZ $0036,X       ; Clear owner +$36 before testing the current flags.
87:9A08   8  16   SEP #$10          ; Restore byte indexes.
87:9A0A   8   8   LDA $0F
87:9A0C   8   8   BMI $87:99AA      ; A negative flag restarts rotation at $87:99AA. Any mounted pause is already clear.
87:9A0E   8   8   BEQ $87:9A25      ; Zero returns without setting pause or allocating anything.
87:9A10   8   8   LDA $0B
87:9A12   8   8   BPL $87:9A1D      ; A standalone actor skips the owner write.
87:9A14   8   8   REP #$10
87:9A16   8  16   LDX $33           ; Reload the parent word from cannon +$33 with 16-bit X.
87:9A18   8  16   INC $0036,X       ; For positive flags set the just-cleared parent pause byte to one.
87:9A1B   8  16   SEP #$10          ; Restore byte indexes for the firing decision.
87:9A1D   8   8   LDA $0F
87:9A1F   8   8   CMP #$02          ; Compare the full positive flag byte with two.
87:9A21   8   8   BEQ $87:9A26      ; Exactly two starts the horizontal pair.
87:9A23   8   8   BMI $87:9A5B      ; Only one can produce a negative result here, selecting diagonal fire.
87:9A25   8   8   RTS               ; Positive values above two keep the parent paused without firing.
```

### 87:9A26

Horizontal volley commits each allocation independently.

```asm
; Source    M   X   Instruction       Interpretation
87:9A26   8   8   REP #$10          ; Use word indexes while retaining byte A. Each allocator returns 16-bit X with Z set for a free record.
87:9A28   8  16   JSL $828358       ; Request the first of eight $40-byte projectile records at $1428 through $15E8.
87:9A2C   8  16   BNE $87:9A58      ; Failure stops before either barrel is initialized.
87:9A2E   8  16   LDY #$0000
87:9A31   8  16   JSR $9A90         ; Build the left horizontal shot using Y zero.
87:9A34   8  16   JSL $8282D3       ; Request an effect slot from the separate $1928..$1CE8 pool of 31 records.
87:9A38   8  16   BNE $87:9A58      ; Failure leaves the left shot active and suppresses the rest of the pair.
87:9A3A   8  16   LDY #$0000
87:9A3D   8  16   JSR $9B3A         ; Create left smoke with Y reset to zero.
87:9A40   8  16   JSL $828358       ; Request the right shot only after the left smoke succeeded.
87:9A44   8  16   BNE $87:9A58      ; On exhaustion retain the left pair.
87:9A46   8  16   LDY #$0004
87:9A49   8  16   JSR $9A90         ; Use Y four for the right shot.
87:9A4C   8  16   JSL $8282D3       ; Allocate the last effect.
87:9A50   8  16   BNE $87:9A58      ; A failed final allocation leaves both shots and left smoke active.
87:9A52   8  16   LDY #$0004
87:9A55   8  16   JSR $9B3A         ; Complete the pair with right smoke.
87:9A58   8  16   SEP #$10          ; All exit paths restore byte indexes. No rollback or retry occurs in this routine.
87:9A5A   8   8   RTS
```

### 87:9A5B

Diagonal volley uses the same stop-on-failure order.

```asm
; Source    M   X   Instruction       Interpretation
87:9A5B   8   8   REP #$10          ; Widen X and Y. All child constructors return byte A and word indexes.
87:9A5D   8  16   JSL $828358       ; Reserve a left projectile.
87:9A61   8  16   BNE $87:9A8D      ; A full projectile pool ends this volley.
87:9A63   8  16   LDY #$0010
87:9A66   8  16   JSR $9ADB         ; Create the left diagonal shot at offset $10.
87:9A69   8  16   JSL $8282D3       ; Try to reserve smoke after committing the shot.
87:9A6D   8  16   BNE $87:9A8D      ; Leave the left shot active on failure.
87:9A6F   8  16   LDY #$0010
87:9A72   8  16   JSR $9B3A         ; Reapply offset $10 for the left smoke table.
87:9A75   8  16   JSL $828358       ; Reserve a second projectile.
87:9A79   8  16   BNE $87:9A8D      ; Stop here if the second projectile cannot be allocated.
87:9A7B   8  16   LDY #$0014
87:9A7E   8  16   JSR $9ADB         ; Offset $14 selects the right barrel.
87:9A81   8  16   JSL $8282D3       ; Try to reserve the last smoke record.
87:9A85   8  16   BNE $87:9A8D      ; Both shots already exist on this failure path.
87:9A87   8  16   LDY #$0014
87:9A8A   8  16   JSR $9B3A         ; Create right smoke using offset $14.
87:9A8D   8  16   SEP #$10          ; Normalize indexes before returning to the common weapon gate.
87:9A8F   8   8   RTS
```

### 87:9A90

Initialize a horizontal projectile in the allocated slot.

```asm
; Source    M   X   Instruction       Interpretation
87:9A90   8  16   INC $0000,X       ; Activate a free record. X is its low-WRAM address and Y is the barrel byte offset.
87:9A93   8  16   LDA $18
87:9A95   8  16   STA $0018,X       ; Copy the resident resource byte.
87:9A98   8  16   LDA $11
87:9A9A   8  16   ORA $36
87:9A9C   8  16   STA $0011,X       ; Copy +$11 after restoring saved bits from cannon +$36.
87:9A9F   8  16   LDA $16
87:9AA1   8  16   STA $0016,X       ; Copy the cannon assembly selector.
87:9AA4   8  16   LDA #$13
87:9AA6   8  16   STA $000A,X       ; Assign projectile ID $13.
87:9AA9   8  16   LDA #$05
87:9AAB   8  16   STA $000B,X       ; Supply parameter five to select the projectile script.
87:9AAE   8  16   REP #$20          ; Use word A for velocity and integer coordinates.
87:9AB0  16  16   TYA
87:9AB1  16  16   BNE $87:9AB8      ; Nonzero Y is the right barrel on these calls.
87:9AB3  16  16   LDA #$FE00        ; The left velocity word $FE00 represents -2 pixels per accepted movement update.
87:9AB6  16  16   BRA $87:9ABB      ; Join the common horizontal store.
```

### 87:9AB8

The horizontal constructor writes only X velocity.

```asm
; Source    M   X   Instruction       Interpretation
87:9AB8  16  16   LDA #$0200        ; Right velocity $0200 is +2 pixels per update.
87:9ABB  16  16   STA $001A,X       ; Store +$1A. No store to +$1C occurs in this constructor.
87:9ABE  16  16   LDA $CA5C,Y       ; Read signed X offsets -16 and +16 from $86:CA5C and $86:CA60.
87:9AC1  16  16   CLC
87:9AC2  16  16   ADC $05
87:9AC4  16  16   STA $0005,X       ; Copy the displaced integer X without writing fraction +$04.
87:9AC7  16  16   INY
87:9AC8  16  16   INY
87:9AC9  16  16   LDA $CA5C,Y       ; The next word in each four-byte record is zero.
87:9ACC  16  16   CLC
87:9ACD  16  16   ADC $08
87:9ACF  16  16   STA $0008,X       ; Write integer Y without touching +$07.
87:9AD2  16  16   LDA #$CA57
87:9AD5  16  16   STA $0020,X       ; Set the shot collision record to $CA57, with radii five and five in bank $86.
87:9AD8  16  16   SEP #$20          ; Return byte A while retaining word indexes for the volley.
87:9ADA   8  16   RTS
```

### 87:9ADB

Initialize a diagonal projectile with its own ID.

```asm
; Source    M   X   Instruction       Interpretation
87:9ADB   8  16   INC $0000,X       ; Commit the projectile record before attempting smoke.
87:9ADE   8  16   LDA $18
87:9AE0   8  16   STA $0018,X       ; Copy the cannon resource byte.
87:9AE3   8  16   LDA $11
87:9AE5   8  16   ORA $36
87:9AE7   8  16   STA $0011,X       ; Restore the saved attribute bits for the projectile.
87:9AEA   8  16   LDA $16
87:9AEC   8  16   STA $0016,X       ; Copy the assembly byte.
87:9AEF   8  16   LDA #$27
87:9AF1   8  16   STA $000A,X       ; Assign ID $27. This constructor does not supply a +$0B selector.
87:9AF4   8  16   REP #$20          ; Widen A for the side and velocity operations.
87:9AF6  16  16   TYA
87:9AF7  16  16   AND #$0004        ; Bit 2 distinguishes $10 from $14.
87:9AFA  16  16   BNE $87:9B01      ; A set bit selects positive X.
87:9AFC  16  16   LDA #$FE90        ; The left component $FE90 is -368/256 pixel per movement update.
87:9AFF  16  16   BRA $87:9B04      ; Join the horizontal store.
```

### 87:9B01

Use orientation to choose the vertical component.

```asm
; Source    M   X   Instruction       Interpretation
87:9B01  16  16   LDA #$0170        ; The right X component is +368/256.
87:9B04  16  16   STA $001A,X       ; Store the signed X velocity.
87:9B07  16  16   LDA $0B           ; Although A is wide, only bit zero of the low parameter byte goes into carry.
87:9B09  16  16   LSR A
87:9B0A  16  16   BCS $87:9B11      ; An odd parameter selects the downward pair.
87:9B0C  16  16   LDA #$0170        ; Positive upward velocity $0170 maps to negative screen Y displacement.
87:9B0F  16  16   BRA $87:9B1A      ; Use the unmodified table offsets for upward shots.
```

### 87:9B11

Select the alternate pair and copy the two signed displacements.

```asm
; Source    M   X   Instruction       Interpretation
87:9B11  16  16   TYA
87:9B12  16  16   CLC
87:9B13  16  16   ADC #$0008        ; For downward shots move Y to offsets $18 and $1C.
87:9B16  16  16   TAY
87:9B17  16  16   LDA #$FE90        ; Use $FE90, negative in native upward coordinates.
87:9B1A  16  16   STA $001C,X       ; Store the vertical word for both orientations.
87:9B1D  16  16   LDA $CA5C,Y       ; Each side has a signed X displacement of -9 or +9.
87:9B20  16  16   CLC
87:9B21  16  16   ADC $05
87:9B23  16  16   STA $0005,X       ; Write the displaced integer X word.
87:9B26  16  16   INY
87:9B27  16  16   INY
87:9B28  16  16   LDA $CA5C,Y       ; Select Y displacement -8 for normal or +8 for inverted orientation.
87:9B2B  16  16   CLC
87:9B2C  16  16   ADC $08
87:9B2E  16  16   STA $0008,X       ; Write the integer Y word. Fraction bytes remain untouched.
87:9B31  16  16   LDA #$CA57
87:9B34  16  16   STA $0020,X       ; Use the same $CA57 record as the horizontal constructor.
87:9B37  16  16   SEP #$20          ; Return byte A with 16-bit indexes.
87:9B39   8  16   RTS
```

### 87:9B3A

Smoke uses another pool, selector and offset table.

```asm
; Source    M   X   Instruction       Interpretation
87:9B3A   8  16   INC $0000,X       ; Mark the reserved effect active.
87:9B3D   8  16   LDA #$09
87:9B3F   8  16   STA $000A,X       ; Assign effect ID $09.
87:9B42   8  16   STZ $000B,X       ; Set parameter zero.
87:9B45   8  16   LDA $11
87:9B47   8  16   ORA $36
87:9B49   8  16   STA $0011,X       ; Copy the parent attributes with saved bits restored.
87:9B4C   8  16   REP #$20          ; Use word A for orientation adjustment and coordinates.
87:9B4E  16  16   LDA $0B
87:9B50  16  16   LSR A
87:9B51  16  16   BCC $87:9B59      ; Even orientation keeps the original offset.
87:9B53  16  16   TYA
87:9B54  16  16   CLC
87:9B55  16  16   ADC #$0008        ; Add eight for an odd orientation, including horizontal smoke. Both horizontal pairs contain the same displacements.
87:9B58  16  16   TAY
87:9B59  16  16   LDA $CA7C,Y       ; The smoke table at $86:CA7C uses X offsets of +/-20 horizontally or +/-12 diagonally.
87:9B5C  16  16   CLC
87:9B5D  16  16   ADC $05
87:9B5F  16  16   STA $0005,X       ; Store the effect integer X.
87:9B62  16  16   INY
87:9B63  16  16   INY
87:9B64  16  16   LDA $CA7C,Y       ; Y is zero horizontally or -11 and +11 for the two diagonal orientations.
87:9B67  16  16   CLC
87:9B68  16  16   ADC $08
87:9B6A  16  16   STA $0008,X       ; Store the effect integer Y. No parent link or velocity is written by this helper.
87:9B6D  16  16   SEP #$20          ; Restore byte A before returning to the volley.
87:9B6F   8  16   RTS
```

### 87:97F3

Platform initialization can construct a mounted cannon.

```asm
; Source    M   X   Instruction       Interpretation
87:97F3   8   8   JSR $98E5         ; The ID $16 initializer calls its child allocator after the parent has selected state two. This is separate from all direct ID $17 placements.
87:97F6   8   8   RTS
```

### 87:98E5

An odd platform parameter requests an enemy child with reciprocal slot addresses.

```asm
; Source    M   X   Instruction       Interpretation
87:98E5   8   8   REP #$10          ; Use 16-bit indexes and byte A.
87:98E7   8  16   LDA $0B
87:98E9   8  16   BIT #$01
87:98EB   8  16   BEQ $87:992D      ; A clear parent bit zero leaves the platform unarmed.
87:98ED   8  16   JSL $828321       ; Search the fifteen-record enemy pool, not the projectile pool.
87:98F1   8  16   BNE $87:992D      ; No free slot skips both link writes.
87:98F3   8  16   INC $35           ; Mark parent +$35 occupied.
87:98F5   8  16   STX $33           ; Save the child address at parent +$33.
87:98F7   8  16   INC $0000,X       ; Activate the selected slot.
87:98FA   8  16   LDA #$17
87:98FC   8  16   STA $000A,X       ; Set child type $17.
87:98FF   8  16   LDA $7F8287
87:9903   8  16   STA $0018,X       ; Supply the resident resource for index $87.
87:9906   8  16   LDA #$8D
87:9908   8  16   STA $0016,X       ; Supply assembly selector $8D.
87:990B   8  16   LDA $11
87:990D   8  16   STA $0011,X       ; Copy the parent attribute byte.
87:9910   8  16   LDA #$80
87:9912   8  16   STA $000B,X       ; Write literal $80, not the parent subtype. An odd or negative platform parameter cannot by itself produce an inverted mounted cannon here.
87:9915   8  16   LDA #$02
87:9917   8  16   STA $0001,X       ; Set primary offset two to skip generic setup on the first dispatch.
87:991A   8  16   REP #$21          ; REP #$21 widens A and clears carry. LDA preserves carry, so the following SBC borrows one.
87:991C  16  16   LDA $08
87:991E  16  16   SBC #$0010        ; Subtract $0010 plus the borrow, giving parent integer Y minus 17 pixels.
87:9921  16  16   STA $0008,X       ; Store the mounted integer Y.
87:9924  16  16   LDA $05
87:9926  16  16   STA $0005,X       ; Copy the platform integer X.
87:9929  16  16   TDC
87:992A  16  16   STA $0033,X       ; TDC supplies the parent address for child +$33.
87:992D  16  16   SEP #$30          ; The successful path has word A and indexes. Earlier skips have byte A and word indexes. SEP normalizes both.
87:992F   8   8   RTS
```

### 87:97F7

The platform observes the pause byte written by its child.

```asm
; Source    M   X   Instruction       Interpretation
87:97F7   8   8   LDA $35
87:97F9   8   8   BNE $87:97FD      ; A linked platform keeps its pause request.
87:97FB   8   8   STZ $36           ; Without a child clear any old pause.
87:97FD   8   8   LDA $36
87:97FF   8   8   BNE $87:9809      ; Nonzero +$36 bypasses the following move and collision calls.
87:9801   8   8   JSL $82823E       ; Integrate platform X only if unpaused.
87:9805   8   8   JSL $8491BE       ; Run the normal world response after that movement.
```

### 87:981E

A negative owner link state consumes the child death notification.

```asm
; Source    M   X   Instruction       Interpretation
87:981E   8   8   REP #$10          ; Use word indexes to follow the link.
87:9820   8  16   LDX #$CA3F
87:9823   8  16   STX $20           ; Restore the platform collision pointer before inspecting the child.
87:9825   8  16   LDX $33           ; X is the word saved at parent +$33.
87:9827   8  16   LDA $35
87:9829   8  16   BEQ $87:9847      ; Zero means no tracked child.
87:982B   8  16   BPL $87:983E      ; A positive link state takes the normal synchronization path.
87:982D   8  16   REP #$20
87:982F  16  16   STZ $0000,X       ; For a negative state, clear the child activity and controller phase as a word.
87:9832  16  16   STZ $000E,X       ; Clear two child flag bytes.
87:9835  16  16   STZ $0002,X       ; Clear child +$02 and +$03.
87:9838  16  16   SEP #$20
87:983A   8  16   STZ $35           ; Reset parent +$35. This is the owner-side completion of the cannon death signal.
87:983C   8  16   BRA $87:9847      ; Skip the now-vacant child.
```

### 87:983E

An active platform writes its current integer X into the mounted cannon.

```asm
; Source    M   X   Instruction       Interpretation
87:983E   8  16   REP #$20          ; Use word A. X already contains the child address.
87:9840  16  16   LDA $05
87:9842  16  16   STA $0005,X       ; Copy only integer X on this path. The initial Y displacement was set at construction.
87:9845  16  16   SEP #$20          ; Restore byte A.
```

### 80:D24D

The projectile phase precedes enemy shooting on this update path.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; A zero $1F14 selects the ordinary projectile scan.
80:D252   8   8   JSR $D4C0         ; The alternate mode uses a different scan.
80:D255   8   8   BRA $80:D25A      ; Rejoin before the later enemy group.
```

### 80:D257

Ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; The projectile scan is already finished when an enemy later fires on this path.
```

### 80:D267

Choose the enemy update mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; A zero $1F15 selects the ordinary enemy pass.
80:D26C   8   8   JSR $D51D         ; The alternate update uses a separate activity filter.
80:D26F   8   8   BRA $80:D274      ; Continue to the later passes.
```

### 80:D271

Ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The cannon can now allocate shots and smoke. The earlier projectile loop does not revisit those shots in this sequence.
```

### 80:D293

Choose the subsequent small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; A zero $1F17 selects the ordinary effect loop.
80:D298   8   8   JSR $D380         ; A nonzero value selects the restricted loop.
80:D29B   8   8   BRA $80:D2A0      ; Rejoin before the type 2 event pass.
```

### 80:D29D

Ordinary small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; A newly active smoke record can already initialize on this pass.
```

### 80:D4A3

Projectile slots have a dedicated loop and a $40-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Start at $1428.
80:D4A8  16   8   TCD               ; Set the direct page to the current projectile.
80:D4A9  16   8   SEP #$30          ; Normalize A and indexes before the handler.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip an inactive record.
80:D4AF   8   8   JSR $D4E9         ; Call the projectile dispatcher.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance one $40-byte record.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Exclusive end $1628 gives eight records.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4F3

Dispatch by the projectile ID rather than the parent enemy ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3  16   8   SEP #$20          ; The regular entry at $80:D4E9 saved integer positions with word A. Restore byte A for the selector. The alternate entry can arrive with byte A.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 of the visibility byte.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double the shot ID.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use program bank $80 for words at $F793 plus the doubled selector.
```

### 80:F853

Projectile $13 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F853   8   8   JSL $83A652       ; The horizontal shot reaches $83:A652 through the bank $80 word at $F7B9.
80:F857   8   8   RTS
```

### 83:A652

Horizontal projectile state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:A652   8   8   LDX $01
83:A654   8   8   JSR ($A658,X)     ; Two program-bank words select initialization or active motion.
83:A657   8   8   RTL               ; Return through the projectile bridge.
```

### 83:A65C

The horizontal shot initializes visibility but does not move on entry.

```asm
; Source    M   X   Instruction       Interpretation
83:A65C   8   8   LDA #$02
83:A65E   8   8   STA $01           ; Select phase two.
83:A660   8   8   STA $27           ; Initialize HP to two.
83:A662   8   8   LDA #$01
83:A664   8   8   STA $28           ; Write one to +$28. This bypasses the optional weapon check on the ordinary path.
83:A666   8   8   LDA #$02
83:A668   8   8   STA $26           ; Set contact damage to two.
83:A66A   8   8   LDA #$02
83:A66C   8   8   STA $12           ; Select queue offset two.
83:A66E   8   8   JSL $8280B4       ; Run the presentation service before starting the script.
83:A672   8   8   LDA #$60
83:A674   8   8   STA $39           ; Store $60 (96) at projectile +$39.
83:A676   8   8   LDA $0B
83:A678   8   8   JSL $848F07       ; Use the parameter set to five by the horizontal constructor.
83:A67C   8   8   RTS               ; No integration occurs during setup.
```

### 83:A67D

Horizontal expiry is checked before contact or motion.

```asm
; Source    M   X   Instruction       Interpretation
83:A67D   8   8   DEC $39           ; Decrement +$39 once per active pass.
83:A67F   8   8   BNE $83:A684      ; Only a nonzero remainder permits movement. An uninterrupted run has at most 95 movement calls.
83:A681   8   8   JMP $A6A5         ; Expiry transfers to the shared horizontal termination check.
```

### 83:A684

Horizontal contact is tested before X integration, then visibility determines lifetime.

```asm
; Source    M   X   Instruction       Interpretation
83:A684   8   8   LDA $28
83:A686   8   8   BNE $83:A68C      ; With +$28 still one, skip the optional weapon service.
83:A688   8   8   JSL $849B43       ; Only a zero +$28 reaches this extra weapon check.
83:A68C   8   8   JSL $849B03       ; Test player contact using the pre-movement position.
83:A690   8   8   BNE $83:A6A5      ; A nonzero result goes to termination.
83:A692   8   8   JSL $82823E       ; Integrate X alone. The constructor left +$1C unwritten, and this movement helper does not read it.
83:A696   8   8   JSL $848EEA       ; Advance the projectile script.
83:A69A   8   8   JSL $8280B4       ; Refresh +$0E with the presentation bounds.
83:A69E   8   8   LDA $0E
83:A6A0   8   8   BNE $83:A6B3      ; Nonzero visibility keeps the projectile active.
83:A6A2   8   8   JMP $A6AF         ; A zero byte retires it immediately. No $82:806E margin test occurs here.
```

### 83:A6A5

Horizontal termination depends on the inherited assembly byte.

```asm
; Source    M   X   Instruction       Interpretation
83:A6A5   8   8   LDA $16
83:A6A7   8   8   CMP #$28
83:A6A9   8   8   BNE $83:A6AF      ; Only selector $28 requests the extra effect. The checked Turn Cannon routes supply $8D.
83:A6AB   8   8   JSL $84A4AB       ; Effect call for the alternate selector.
83:A6AF   8   8   JSL $8283A3       ; Clear the projectile control words.
83:A6B3   8   8   RTS               ; Return to the horizontal dispatcher.
```

### 80:F8B7

Projectile $27 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8B7   8   8   JSL $83AE3F       ; The diagonal shot reaches $83:AE3F through $80:F7E1.
80:F8BB   8   8   RTS
```

### 83:AE3F

Diagonal projectile state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:AE3F   8   8   LDX $01
83:AE41   8   8   JMP ($AE44,X)     ; Offsets zero and two select bank $83 words at $AE44 and $AE46.
```

### 83:AE48

The diagonal shot initializes its own timer and uses a literal selector.

```asm
; Source    M   X   Instruction       Interpretation
83:AE48   8   8   LDA #$02
83:AE4A   8   8   STA $26           ; Contact damage is two.
83:AE4C   8   8   STA $27           ; Initialize HP to two.
83:AE4E   8   8   LDA #$01
83:AE50   8   8   STA $28           ; Set +$28 to one.
83:AE52   8   8   LDA #$02
83:AE54   8   8   STA $12           ; Choose queue offset two.
83:AE56   8   8   LDA #$02
83:AE58   8   8   STA $01           ; Set phase two.
83:AE5A   8   8   LDA #$60
83:AE5C   8   8   STA $38           ; Write $60 to +$38, one byte earlier than the horizontal timer.
83:AE5E   8   8   LDA #$05
83:AE60   8   8   JSL $848F07       ; Use literal five. The diagonal constructor does not need to initialize +$0B.
83:AE64   8   8   RTL               ; No integration or call to $82:80B4 on this entry path.
```

### 83:AE65

Diagonal shots integrate both axes before contact and use a wider retirement test.

```asm
; Source    M   X   Instruction       Interpretation
83:AE65   8   8   DEC $38           ; Decrement the timer before moving.
83:AE67   8   8   BEQ $83:AE7D      ; At zero retire without another integration. The maximum is again 95 movements.
83:AE69   8   8   JSL $82820A       ; Integrate signed X and upward velocity first.
83:AE6D   8   8   JSL $849B03       ; Test player contact after movement.
83:AE71   8   8   BNE $83:AE7D      ; A nonzero result retires the shot.
83:AE73   8   8   JSL $82806E       ; Check the $40-pixel live margin separately from presentation.
83:AE77   8   8   BCS $83:AE7D      ; Carry set retires the projectile.
83:AE79   8   8   JML $8280B4       ; Otherwise refresh visibility. A zero +$0E alone does not retire a diagonal shot.
```

### 83:AE7D

Diagonal retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:AE7D   8   8   JML $8283A3       ; Tail-call the same projectile clearing service used by the horizontal route.
```

### 82:83A3

Projectile retirement leaves both velocity words and position fractions in storage.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20          ; Use word A for all four clears.
82:83A5  16   8   STZ $00           ; Clear activity and phase.
82:83A7  16   8   STZ $02           ; Clear +$02 and +$03.
82:83A9  16   8   STZ $0E           ; Clear visibility and script flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D only. The routine does not write fractions +$04 or +$07, or +$1A and +$1C.
82:83AD  16   8   SEP #$20          ; Restore byte A.
82:83AF   8   8   RTL
```

### 82:80B4

The presentation rectangle is the horizontal projectile retirement boundary.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20          ; Select word A to compare integer origins.
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Shift foreground-relative X by 32.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; An unsigned result at least 320 rejects the X coordinate. The accepted interval is [-32,288).
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Shift relative Y by 16.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; An unsigned result below 256 accepts Y in [-16,240).
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; On rejection clear +$0E and return. The horizontal shot reads this byte immediately.
82:80D8   8   8   RTL
```

### 82:80D9

Visibility is written before the queue capacity check.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; The successful branch arrives with word A.
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before selecting a presentation queue.
82:80DF   8   8   SEP #$30          ; Return to byte widths for the queue dispatcher.
```

### 82:806E

The diagonal route instead tests the wider live rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Compare word coordinates.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Add 64 to the relative X displacement.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject outside [-64,320).
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Add 64 to relative Y.
82:8089  16   8   CMP #$0160        ; A value below 352 accepts relative Y in [-64,288).
82:808C  16   8   SEP #$20          ; Restore byte A while preserving carry for the caller.
82:808E   8   8   RTL
```

### 80:D36B

The effect directory is distinct from both projectile and enemy directories.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; The ordinary effect loop has set D on an active record and forced byte widths.
80:D36D   8   8   ASL A             ; Effect ID $09 produces offset $12.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Use the word at $80:F3E1.
```

### 80:F484

Smoke effect bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F484   8   8   JSL $81EFF1       ; Effect ID $09 calls $81:EFF1.
80:F488   8   8   RTS
```

### 81:EFF1

Smoke parameter zero takes the stationary path immediately.

```asm
; Source    M   X   Instruction       Interpretation
81:EFF1   8   8   LDA $01
81:EFF3   8   8   BNE $81:F03B      ; A live initialized effect resumes at $81:F03B.
81:EFF5   8   8   INC $01           ; Increment the phase on initialization.
81:EFF7   8   8   STZ $18           ; Clear the local resource offset.
81:EFF9   8   8   LDA $0BB9
81:EFFC   8   8   AND #$30
81:EFFE   8   8   ORA #$04
81:F000   8   8   STA $11           ; Store attributes derived from the player byte.
81:F002   8   8   LDA #$17
81:F004   8   8   STA $16           ; Select the effect assembly.
81:F006   8   8   LDA #$FF
81:F008   8   8   STA $12           ; Choose the presentation queue selector.
81:F00A   8   8   LDA #$78
81:F00C   8   8   STA $1E           ; Store $78 at +$1E.
81:F00E   8   8   LDA $0B
81:F010   8   8   AND #$7F
81:F012   8   8   JSL $848F07       ; Use the low seven bits of the parameter. The cannon supplied zero.
81:F016   8   8   LDA $0B
81:F018   8   8   BPL $81:F03B      ; With the sign bit clear go directly to script progress, bypassing optional motion setup.
```

### 81:F03B

The ordinary smoke path retires at a terminal flag with one count left.

```asm
; Source    M   X   Instruction       Interpretation
81:F03B   8   8   JSL $848EEA       ; Advance the script first.
81:F03F   8   8   LDA $0B
81:F041   8   8   BMI $81:F05B      ; Negative parameters have another path, never supplied by the cannon constructor.
81:F043   8   8   LDA $0F
81:F045   8   8   BPL $81:F057      ; A clear sign bit in the flags keeps the effect.
81:F047   8   8   LDA $13
81:F049   8   8   CMP #$01
81:F04B   8   8   BEQ $81:F053      ; A negative flag with duration one retires the record.
81:F04D   8   8   BRA $81:F057      ; Otherwise present it at its recorded position.
```

### 81:F053

End smoke.

```asm
; Source    M   X   Instruction       Interpretation
81:F053   8   8   JML $828398       ; Use the common non-rearming slot clear.
```

### 81:F057

Maintain smoke.

```asm
; Source    M   X   Instruction       Interpretation
81:F057   8   8   JML $8280B4       ; Call the visibility and queue service without following the cannon.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Objects/HoverPlatform.cs`
- `XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannon.cs`
- `XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannonCycle.cs`
- `XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannonShot.cs`
- `XSharp.Tests/TurnCannonParity.md`
- `XSharp.Tests/TurnCannonCycleTests.cs`
- `XSharp.Tests/TurnCannonTests.cs`
- `XSharp.Tests/Fixtures/TurnCannon/capture.json`
- `XSharp.Tests/Fixtures/TurnCannon/turn-cannon-original-00.csv`
- `XSharp.Tests/Fixtures/TurnCannon/turn-cannon-original-01.csv`
- `XSharp.Tests/Fixtures/TurnCannon/turn-cannon-original-80.csv`
- `XSharp.Tests/Fixtures/TurnCannon/turn-cannon-original-81.csv`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel`
- `tools/parity/test_x1_platform_tables.py`
- `tools/parity/native_x1_platform_tables.py`
- `tools/parity/native_turn_cannon_flight.py`
- `tools/parity/test_native_turn_cannon_flight.py`
- `XSharp.Tests/X1HoverPlatformTests.cs`

## Open questions

- The four stored Snes9x fixtures passed SHA-256 verification and 2,000 rows were checked for state, phase, countdown, firing flags and parent pause. In each 227-update cycle the recorded command flags indicate diagonal fire at age 81 and horizontal fire at 190. For mounted fixtures the pause is active at ages 50..117 and 158..226. These are injected-slot observations. They do not count successful projectile allocations, validate natural mounting or establish whether every placement becomes active. Parameter $81 appears in a controlled fixture, but the traced platform sets the child to $80 even when the platform itself has parameter $81.
- Capacity regression. The first failed shot or smoke allocation stops a burst. With no available smoke slot a single shot survives. With one available smoke slot and both shot slots free the second shot survives too. These outcomes match X1HoverPlatformTests for both orientations of fire. Simultaneous competing producers in an advancing world remain open.
- The native horizontal offset path reads only $86:CA5C..CA63. The smoke helper adds eight for inverted fire even when the shot helper does not. The inverted fixed and ordinary mounted controls collectively read $86:CA6C..CA9B. Forcing Y=$08 and $0C at $87:9A31 yields signed X offsets -16 and +16 but both shots receive positive speed. These forced indices have no verified normal caller and $86:CA64..CA6B stay out of the receipt. Neither complete 32-byte position table occurs literally in the reviewed X2 or X3 image.
- The historical .NET 9 measurement native_turn_cannon_flight uses a centered cannon and a 256 by 224 camera. Count the first shot dispatch as visit one. At X=288 on visit 73 the ROM releases the right horizontal shot, then the left at X=-34 on 74. TurnCannonShot releases those slots on 89 and 90. Both diagonals expire before moving on 97 in the ROM and remain in the managed pool through 100. Positions and velocities match while both shots are active. A separate tracking camera verifies horizontal countdown expiry on 97.
- The flight comparison invokes the real volley helpers with empty slots, bypassing the firing pose after initial admission. It does not run a full engine frame or establish a later allocation consequence. The normal initialized fixture has zero fractions. A separate horizontal control retains a nonzero vertical word without integrating it. No external fixed-cannon removal path or restricted scheduler mode was timed.
