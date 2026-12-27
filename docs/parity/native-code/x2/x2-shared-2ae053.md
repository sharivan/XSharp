# X2 — Neo Sigma emergence, color controls and paired projectile barrier

Entry `$2A:E053` at file offset `$156053` in the unheadered image. Action four at $2A:E042 selects substep zero. $E04D clears the pair ordinal and sets the component index to two. This continuation prepares fixed-color subtraction, starts pose zero and requests one or two external commands. DBR=$06, D on the actor, A8 and X8. The first command is unconditional. A long load of $00:1F39 sets Z immediately before the second decision. The previously mapped $E07E selects substep two on either path. Its next thirteen pair requests and shared down-counter are described by the $2F child listing. These tests supply measured order through the actual scan with all children and controlled capacity failures.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00C9 | 1 | CGWSEL shadow. | `2A:E053` |
| Low WRAM | $00CA | 1 | Initial CGADSUB shadow. | `2A:E058` |
| Low WRAM | $00CB | 3 | Red, green and blue starting levels. | `2A:E05D`, `2A:E060`, `2A:E063` |
| Low WRAM | $1F39 | 1 | Nonzero enables the second request. | `2A:E072` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:E069` | `90 C6 08` | encoded | `08:C690` | `2A:E068` | Initialize the pose using the actor group. |
| `2A:E06F` | `9D 84 00` | encoded | `00:849D` | `2A:E06E` | Submit through $00:849D. |
| `2A:E07B` | `57 84 00` | encoded | `00:8457` | `2A:E07A` | Submit through $00:8457 then continue at $E07E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:E053

Initialize shadows and conditionally request a second command

```asm
; Source    M   X   Instruction       Interpretation
2A:E053   8   8   STZ $00C9         ; Clear the CGWSEL shadow.
2A:E056   8   8   LDA #$90          ; Select subtraction and the OBJ bit.
2A:E058   8   8   STA $00CA         ; Write the $2131 shadow.
2A:E05B   8   8   LDA #$10          ; Prepare fixed-color component value 16.
2A:E05D   8   8   STA $00CB         ; Store red.
2A:E060   8   8   STA $00CC         ; Store green.
2A:E063   8   8   STA $00CD         ; Store blue.
2A:E066   8   8   LDA #$00          ; Request pose zero.
2A:E068   8   8   JSL $08C690       ; Initialize the pose using the actor group.
2A:E06C   8   8   LDA #$63          ; Load command $63.
2A:E06E   8   8   JSL $00849D       ; Submit through $00:849D.
2A:E072   8   8   LDA $001F39       ; Read the global byte through its long bank-zero address.
2A:E076   8   8   BEQ $2A:E07E      ; Z set skips the second request.
2A:E078   8   8   LDA #$2D          ; Select command $2D.
2A:E07A   8   8   JSL $008457       ; Submit through $00:8457 then continue at $E07E.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-30.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_bank29_hologram.py`
- `tools/parity/test_x2_bank2a_neo.py`

## Open questions

- The direct controls check $1F39=0,1,$80. The first external call at $00:849D sees A=$63 and the optional $00:8457 sees A=$2D. Both are intercepted at entry. The full introduction reaches this setup on visit 198. The byte shadows $C9..$CD then read $00,$90,$10,$10,$10. No audio data or final color output is inferred from these calls.
- The pair posts on visits 199,219,238,255,271,286,300,314,327,339,351,362 and 373. The two $2F/$0C children occupy $1318 and $1358 with consecutive ordinals. They decrement $1F60 to one and then zero on the same scan at 218,237,254,270,285,299,313,326,338,350,361,372 and 383. The $E0A0 parent check follows both decrements on each of those visits. The subtraction cycles through $CD,$CC,$CB. On the thirteenth decrement $CD goes from zero to $FC, then clears on that same visit. Final $C9..$CD are $00,$10,0,0,0.
- With zero or one free slot the first pair still stores two. After 64 subsequent projectile-then-actor scans the count remains two or one and +$02/+03 is still $04/$04. Two free slots admit the next request after 19 scans. This establishes a bounded stall without any other writer. Check normal capacity and competing writers before diagnosing a possible live lock. NeoSigma lacks this sequence in the audited engine.
