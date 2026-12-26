# X2 — Overdrive Ostrich shard allocation and later action choice

Entry `$08:F691` at file offset `$047691` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. The expiry path at $08:F05D requests subtypes $0E,$0E,$0F,$0F,$0F in that order. The constructor searches the forty 32-byte records, enables motion with bit seven and copies integer position only. Each newly admitted ID $37 later makes two velocity draws in its own initialization. With the ordinary small-object pass enabled those draws can change the next selected attack.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$05 | 2 | Integer X at shard release. | `08:F6B2` |
| Type 3 ID $35 at D | +$08 | 2 | Integer Y at shard release. | `08:F6B7` |
| Type 3 ID $35 at D | +$11 | 1 | Recoil attribute inherited by each child. | `08:F6A2` |
| Type 1 child at X | +$00 | 1 | Activity flag, incremented on success. | `08:F69A` |
| Type 1 child at X | +$05 | 2 | Integer X copied from the body. | `08:F6B4` |
| Type 1 child at X | +$08 | 2 | Integer Y copied from the body. | `08:F6B9` |
| Type 1 child at X | +$0A | 1 | Child selector $37. | `08:F69F` |
| Type 1 child at X | +$0B | 1 | Marked variant $8E or $8F before the first child dispatch. | `08:F6AD` |
| Type 1 child at X | +$0C | 1 | Low byte cleared by this constructor. | `08:F6A7` |
| Type 1 child at X | +$11 | 1 | Initial attributes. | `08:F6A4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:F695` | `97 DA 00` | encoded | `00:DA97` | `08:F694` | Scan for a zero header word at $1818,$1838,...,$1CF8. Return M8 X16 with Z set for success. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:F691

Save caller status, request a 32-byte child and retain the index result.

```asm
; Source    M   X   Instruction       Interpretation
08:F691   8   8   PHP               ; Preserve widths and condition flags on both outcomes.
08:F692   8   8   SEP #$30          ; Set both widths to eight before the allocator.
08:F694   8   8   JSL $00DA97       ; Scan for a zero header word at $1818,$1838,...,$1CF8. Return M8 X16 with Z set for success.
```

### 08:F698

Skip writes when full or set ID $37 and motion-enabled subtype.

```asm
; Source    M   X   Instruction       Interpretation
08:F698   8  16   BNE $08:F6BC      ; A nonzero result branches straight to PLP with M8 X16.
08:F69A   8  16   INC $0000,X       ; Start the child by incrementing its zero low header.
08:F69D   8  16   LDA #$37
08:F69F   8  16   STA $000A,X       ; Store the type-one selector.
08:F6A2   8  16   LDA $11
08:F6A4   8  16   STA $0011,X       ; Copy the whole parent attribute byte, including the current recoil palette.
08:F6A7   8  16   STZ $000C,X       ; Clear only the low byte of the later vertical comparison word.
08:F6AA   8  16   TYA               ; Take the caller subtype from Y.
08:F6AB   8  16   ORA #$80          ; Enable the two random-velocity draws during child initialization.
08:F6AD   8  16   STA $000B,X       ; Save the marked subtype for the ordinary type-one pass.
08:F6B0   8  16   REP #$20          ; Widen A for integer position words.
08:F6B2  16  16   LDA $05
08:F6B4  16  16   STA $0005,X       ; Copy X without touching the fraction.
08:F6B7  16  16   LDA $08
08:F6B9  16  16   STA $0008,X       ; Copy Y without touching the fraction.
08:F6BC  16  16   PLP               ; Restore caller status. Success enters M16 X16, failure M8 X16.
```

### 08:F6BD

Return with the recoil caller widths restored.

```asm
; Source    M   X   Instruction       Interpretation
08:F6BD   8   8   RTL               ; The caller makes all five attempts without testing an allocation result.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `tools/parity/test_x2_boss_victory.py`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-pool-fa37-24.md`
- `XSharp.Bosses.X2/OverdriveTerrain.cs`
- `docs/parity/native-code/x2/x2-actor-4f.md`
- `docs/parity/native-code/x2/x2-actor-51.md`
- `docs/parity/native-code/x2/x2-actor-66.md`
- `tools/parity/test_x2_bank08_ostrich_hop.py`

## Open questions

- Exercise capacities zero through five. Mark a reserved slot with header $0100 to verify the allocator tests a word. Every case issues all five requests. The free slots receive the ordered prefix of $8E,$8E,$8F,$8F,$8F. The caller still enters Volley with timer 60 before the common decrement. An isolated $AABB sentinel at child +$0C becomes $AA00. Stale fractions +$04 and +$07 also survive this constructor. This does not establish which values remain after a prior user in gameplay.
- recoil_samples invokes $00:CF2F after each body turn with $1F29 clear and stops at $00:CF3C. Seed $4567, stage 7 event 99, interrupted Hop on t44. The type-one $24 effects use $1818 at t44 and $1838 at t45. At t127 the first slot has retired but the second is occupied. Shards use $1818,$1858,$1878,$1898,$18B8 at (6169,941). $00:F6C1 selects $00:F7EA and $01:F068. Four-byte records $06:ED6C and $06:ED70 identify resource $4D, group $49 and initial programs $18 and $19. The sign of the parameter enables the calls at $01:F0C5 and $01:F0D2 before the child overwrites +$0B.
- At t127 ten consecutive low results are 55,167,248,237,206,115,99,52,167,1. The new seed is $5A01. Signed 8.8 horizontal and upward pairs are (384,640),(-640,1280),(512,1024),(-256,1408),(384,768). The live count falls from five at t127 to four, three, two, one and zero on t184,188,195,199,208. The five later body draws at t264,272,280,288,296 yield 15,57,183,51,167. The next draw at t319 yields four and selects Hop. Holding small effects throughout the same experiment yields 115 and Run instead.
- Seed $457F retains Run with small effects active. The ten shard results leave $4F8A and the t319 draw is 128. The t381 buster reaches the word-indexed response described at $08:F644. These two actor families are the only live consumers in this regression. A full scene can consume additional random values, especially when blades or unrelated enemies are serviced.
- OverdriveOstrichControl emits CrystalImpact followed later by IceShards. The reviewed OverdriveOstrich.OnThink switch launches runners and blades with no IceShards branch. Check the type-one initialization draws as well as visual presentation when supplying the missing host behavior. CPU submission evidence alone cannot establish visibility.
