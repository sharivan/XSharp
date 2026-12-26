# X2 — Sigma Virus post-command coordinate additions and paired launch

Entry `$2A:DBD3` at file offset `$155BD3` in the unheadered image. After the call at $2A:DBCF, the 65C816 reads only the low two bytes of each of two three-byte return slots in bank $06. D addresses the owner, DBR=$06, decimal mode clear, A8 and indices eight bits. Widening A yields two independent word additions modulo 65536. Actor X plus the word from $7F80 goes to $0899. Actor Y plus the word from $7F83 goes to $089B. Neither input includes the actor fraction. Both CLC instructions matter. $7F82 and $7F85 do not affect these additions. SEP restores A8 with N,V,Z,C from the Y addition. The high accumulator byte still holds the upper Y byte.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$05 | 2 | Owner integer X. | `2A:DBD6` |
| Actor at D | +$08 | 2 | Owner integer Y. | `2A:DBDF` |
| Cx4 ports | $06:7F80 | 2 | First low return word. | `2A:DBD8` |
| Cx4 ports | $06:7F83 | 2 | Second low return word. | `2A:DBE1` |
| Low WRAM | $0899 | 2 | Launch X read by $DBFA. | `2A:DBDB` |
| Low WRAM | $089B | 2 | Launch Y read by $DC00. | `2A:DBE4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:DBD9` | `80 7F` | `06` | `06:7F80` | `2A:DBD8` | DBR selects the first command result. |
| `2A:DBE2` | `83 7F` | `06` | `06:7F83` | `2A:DBE1` | DBR selects the second command result. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:DBD3

Add integer X and Y independently to low return words

```asm
; Source    M   X   Instruction       Interpretation
2A:DBD3   8   8   REP #$20          ; Use 16-bit A for positions and results.
2A:DBD5  16   8   CLC               ; Discard any carry from the command wrapper.
2A:DBD6  16   8   LDA $05           ; Read actor integer X, skipping +$04.
2A:DBD8  16   8   ADC $7F80         ; Add only the two bytes at $06:7F80..7F81.
2A:DBDB  16   8   STA $0899         ; Save the low 16 bits as launch X.
2A:DBDE  16   8   CLC               ; Discard X carry before computing Y.
2A:DBDF  16   8   LDA $08           ; Read actor integer Y, skipping +$07.
2A:DBE1  16   8   ADC $7F83         ; Add only the two bytes at $06:7F83..7F84.
2A:DBE4  16   8   STA $089B         ; Save the low 16 bits as launch Y.
2A:DBE7  16   8   SEP #$20          ; Resume byte accumulator use without changing arithmetic flags.
2A:DBE9   8   8   RTS               ; Return to $D42C before either allocation attempt.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `tools/parity/test_x2_room_effects.py`
- `docs/parity/native-code/x2/x2-shared-2ad674.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-actor-fishern.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `docs/parity/native-code/x2/x2-shared-04cb8e.md`
- `tools/parity/test_x2_bank2a_sigma.py`

## Open questions

- The regression substitutes return-port data independently of the request writes. It checks 98 pairs of boundary sums and status flags, including zero plus minus one, $FFFF plus one, $7FFF plus one and $8000 plus minus one. Flipping both ignored high bytes and setting nonzero position fractions leaves the results unchanged. These are CPU arithmetic controls. They establish no expected range or signed interpretation for an actual coprocessor transform.
- Use action $0A, substep eight at $2A:D3B5 to reach $D429. With angles 1,2,3 and scale $0188 the $DB83 setup writes its request and the relocated $7E:2683 wrapper submits command $2D. Supply X=$0E80, Y=$0D80 and return words equivalent to -3713 and -3455. The output pair is ($FFFF,1). $DBEA makes two attempts, Y index zero then two. Each free slot gets ID $2C, that pair, and (+$14 plus the signed word at $06:DADA,Y) masked to nine bits. From +$14=7 the angles are 39 and 487. With zero, one or two slots free there are exactly as many $00:851E calls. The parent still writes timer 31 and advances the substep from eight to ten.
- The historical engine has no SigmaVirus implementation. Preserve the word wrap, independent carries, allocation order and behavior on failure before comparing collision coordinates. The probe does not emulate command $2D. Verify actual result values, the timing of the two resulting actors and any off-screen treatment separately.
