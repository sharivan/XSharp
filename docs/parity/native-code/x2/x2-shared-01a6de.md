# X2 — Charged Strike Chain initializes an eight-pixel hook and a distinct refund path

Entry `$01:A6DE` at file offset `$00A6DE` in the unheadered image. ID $15 reaches the bank-one table at $A6A4 through $00:F9C2. Entry D selects the slot, DBR=$06, M8/X8, decimal clear. A nonzero parameter returns a word directly to $1FC4. The zero-parameter launch increments $0A55, clears saved phase +$3F and raises the late-dispatch gate. After the known muzzle and six-pixel velocity code, $A70F installs a different contact descriptor from the ordinary hook. The two chains share the tile directory and rope workspace. The charged pose begins at selector six and uses priority offset two.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$0B | 1 | Nonzero skips all hook setup. | `01:A6B5`, `01:A6B7` |
| Weapon D | +$12 | 1 | Priority offset two. | `01:A6E8`, `01:A72F` |
| Weapon D | +$20 | 2 | DBR-relative contact box pointer. | `01:A70F`, `01:A712` |
| Weapon D | +$3F | 1 | Saved phase initialized to zero. | `01:A6D5`, `01:A6DB` |
| Low WRAM | $0A55 | 1 | Charged count incremented only on setup. | `01:A6D2`, `01:A6D5` |
| Low WRAM | $1FC4 | 2 | Energy returned without masking existing flags. | `01:A6BE`, `01:A6C5` |
| Low WRAM | $1F35 | 1 | Late scheduler gate. | `01:A6DB`, `01:A6DE` |
| Bank $7F | $B800 | 2 | Rope workspace initialized from Y. | `01:A719`, `01:A71B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A6A9` | `B5 A6` | `01` | `01:A6B5` | `01:A6A6` | Setup. |
| `01:A6AB` | `33 A7` | `01` | `01:A733` | `01:A6A6` | Active. |
| `01:A6AD` | `6C A8` | `01` | `01:A86C` | `01:A6A6` | Restore and debit. |
| `01:A6AF` | `66 A8` | `01` | `01:A866` | `01:A6A6` | Drop request, then restore and debit. |
| `01:A6B1` | `6C A8` | `01` | `01:A86C` | `01:A6A6` | Restore and debit. |
| `01:A6B3` | `9C A8` | `01` | `01:A89C` | `01:A6A6` | Release. |
| `01:A6C3` | `34 AF` | `06` | `06:AF34` | `01:A6C2` | Read $0080 from the shared energy table and add directly. |
| `01:A710` | `17 BA` | `06` | `06:BA17` | `01:A70F` | Set the charged half extents to eight through this descriptor. |
| `01:A715` | `68 A0` | `05` | `05:A068` | `01:A714` | Use the shared bank-five tile directory. |
| `01:A6CB` | `67 DB 00` | encoded | `00:DB67` | `01:A6CA` | Release the uninitialized shot. |
| `01:A728` | `90 C6 08` | encoded | `08:C690` | `01:A727` | Start charged launch selector six. |
| `01:A72C` | `B8 C9 08` | encoded | `08:C9B8` | `01:A72B` | Process its tile request. |
| `01:A730` | `59 D8 00` | encoded | `00:D859` | `01:A72F` | Cull and return through the weapon wrapper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:A6A4

Reuse the charged routine table.

```asm
; Source    M   X   Instruction       Interpretation
01:A6A4   8   8   LDX $01           ; Main byte offset.
01:A6A6   8   8   JMP ($A6A9,X)     ; Jump through the six charged entries.
```

### 01:A6B5

Nonzero parameter bypasses setup.

```asm
; Source    M   X   Instruction       Interpretation
01:A6B5   8   8   LDA $0B
01:A6B7   8   8   BEQ $01:A6CE      ; Zero takes the active launch route.
01:A6B9   8   8   DEC $0A0D         ; Return the shot count.
01:A6BC   8   8   REP #$20
01:A6BE  16   8   LDA $1FC4
01:A6C1  16   8   CLC
01:A6C2  16   8   ADC $AF34         ; Read $0080 from the shared energy table and add directly.
01:A6C5  16   8   STA $1FC4         ; Write the full result without a local clamp.
01:A6C8  16   8   SEP #$20
01:A6CA   8   8   JML $00DB67       ; Release the uninitialized shot.
```

### 01:A6CE

Charged setup before the existing shared placement logic.

```asm
; Source    M   X   Instruction       Interpretation
01:A6CE   8   8   LDA #$02
01:A6D0   8   8   STA $01
01:A6D2   8   8   INC $0A55         ; Increment the charged count.
01:A6D5   8   8   STZ $3F           ; Reset the saved phase before any nested handler runs.
01:A6D7   8   8   LDA #$FF
01:A6D9   8   8   STA $10
01:A6DB   8   8   STA $1F35         ; Enable late weapon dispatch.
01:A6DE   8   8   STA $27           ; Store $FF locally.
01:A6E0   8   8   STZ $30           ; Allow receiver contact.
01:A6E2   8   8   LDA #$02
01:A6E4   8   8   STA $18           ; Tile bias two.
01:A6E6   8   8   LDA #$02
01:A6E8   8   8   STA $12           ; Priority offset two differs from the ordinary zero.
01:A6EA   8   8   STZ $2B           ; Clear previous terrain contact.
```

### 01:A70F

Descriptor and first pose after velocity setup.

```asm
; Source    M   X   Instruction       Interpretation
01:A70F  16   8   LDA #$BA17        ; Set the charged half extents to eight through this descriptor.
01:A712  16   8   STA $20
01:A714  16   8   LDA #$A068        ; Use the shared bank-five tile directory.
01:A717  16   8   STA $31
01:A719  16   8   LDA $08
01:A71B  16   8   STA $7FB800       ; Record integer Y in the rope workspace.
01:A71F  16   8   SEP #$20          ; Narrow A after the word stores.
01:A721   8   8   LDA #$47
01:A723   8   8   STA $16           ; Use group $47.
01:A725   8   8   LDA #$06
01:A727   8   8   JSL $08C690       ; Start charged launch selector six.
01:A72B   8   8   JSL $08C9B8       ; Process its tile request.
01:A72F   8   8   JML $00D859       ; Cull and return through the weapon wrapper.
```

## Sources

- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-pool-f90d-06.md`
- `docs/parity/native-code/x2/x2-service-019abf.md`
- `docs/parity/native-code/x2/x2-service-019bcf.md`
- `docs/parity/native-code/x2/x2-strike-chain.md`
- `docs/parity/native-code/x2/x2-shared-01d3ed.md`
- `docs/parity/native-code/x2/x2-actor-64.md`
- `docs/parity/x2-strike-chain/README.md`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `XSharp/Engine/NativeStrikeChain.cs`
- `XSharp.Tests/X2StrikeChainTests.cs`
- `tools/parity/test_x2_bank01_special.py`

## Open questions

- For the same integer muzzle (125,94), descriptor $06:BA17 has offsets (0,0) and half extents (8,8). Against the real ID $64 initialization and its centered nine-pixel box, the charged hook overlaps receiver centers through X=142 and misses 143. The ordinary hook accepts 139 but misses 140. X2StrikeChainWeapon.GetHitbox returns (5,5) half extents for both. Its CanHit method uses the shared inclusive overlap test. This result isolates geometry before response classification.
- With $1F35 zero at $00:CEAB, initialization in the first window raises the gate. The second window advances the charged timer from three to two without a second setup. With the gate already set the timer remains three. The independent impact fixture starts at the ordinary weapon snapshot for initialization, then admits one late pass per scheduler visit. It counts step twelve from that initialization.
- Forcing +$0B nonzero returns $0080 regardless of the tested armor masks and preserves the incoming energy flags unless the addition itself changes them. With $0234 the result is $02B4. This path has neither an explicit flag-setting OR nor a discount call. Trace the caller supplying the parameter before changing host energy handling.
