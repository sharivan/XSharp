# X2 — Violen, player ground gate and fortress clear after common victory

Entry `$29:A86F` at file offset `$14A86F` in the unheadered image. D addresses the defeated $5A body in stage 09 with DBR=$06 and byte registers. Outer action ten uses the word table at $29:A857. Its initial step sends phase six to the attachment and immediately falls into $29:A86F. Steps zero and two both require player contact bit two before the existing message $39 route. On acknowledgement outer action eight enters $29:A83E, which tail-calls the common defeat routine until +$33 becomes negative. Only the following actor pass increments the stage-clear flag, installs room index one and releases the body.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$33 | 1 | Common completion sign checked on the following body visit. | `29:A83E` |
| Low WRAM | $0A03 | 1 | Player floor contact in bit two. | `29:A86F` |
| Low WRAM | $1F36 | 1 | Stage-clear request observed by the stage logic. | `29:A846` |
| Low WRAM | $1FAE | 1 | Room byte set to one before slot release. | `29:A84B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A843` | `CB BF 2A` | encoded | `2A:BFCB` | `29:A842` | Continue common victory as a long tail call. |
| `29:A84F` | `5C DB 00` | encoded | `00:DB5C` | `29:A84E` | Release the body through the shared slot clearer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A86F

Gate the existing fortress conversation on player contact

```asm
; Source    M   X   Instruction       Interpretation
29:A86F   8   8   LDA $0A03         ; Read contact flags on the player instead of the boss.
29:A872   8   8   BIT #$04          ; Test floor contact bit two.
29:A874   8   8   BEQ $29:A885      ; If clear, join the existing draw return and retry next visit.
```

### 29:A83E

Wait for the previous common result before releasing the body

```asm
; Source    M   X   Instruction       Interpretation
29:A83E   8   8   LDA $33           ; Read the shared completion byte.
29:A840   8   8   BMI $29:A846      ; A negative result takes the stage-clear path.
29:A842   8   8   JML $2ABFCB       ; Continue common victory as a long tail call.
```

### 29:A846

Deliver the fortress outcome

```asm
; Source    M   X   Instruction       Interpretation
29:A846   8   8   INC $1F36         ; Increment the stage-clear request.
29:A849   8   8   LDA #$01          ; Select room index one.
29:A84B   8   8   STA $1FAE         ; Publish the room byte.
29:A84E   8   8   JML $00DB5C       ; Release the body through the shared slot clearer.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae6d.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-04bcd1.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x2_bank01_pickups.py`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank00_defeat.py`
- `tools/parity/test_x2_bank29_violen.py`

## Open questions

- Controlled clock starts at zero on the supplied lethal buster in the first vulnerable pass, visit 173 from the stage 09 intro. Player contact clears on one and returns on 65. The gate first runs on 62 and the message sets $1F3F=$81 on 65. Clearing $1F3F on 69 enters outer eight and zeros +$02, +$03 and +$33. Common freeze starts on 70, releases on 130 and registers the palette task on 131. The first burst and smoke occur on 132 and 135.
- The harness visits the actor pools via $00:CE8C and $00:CF2F with a stationary target and controls the resource queues. It services pending player commands before the next actor pass. $09CB is 173 plus the relative visit modulo 256. After registration the test supplies the independently measured task status at age zero on 132 and at ages 62, 154, 246, 368, 488 and 520. The body sees five at 620 and $FF at 652, then the shared sixty-visit wait writes +$33=$FF at 712.
- On 713 the body vanishes with $1F36=$1FAE=1. Calling $00:9929 next gives $D2=8 and $D6=480. The player consumer at $08:9428 then reports action $1A. This isolates the handoff from the real text duration, task scheduling and PPU. The X2 boss module has no Violen registration. A future controller needs the player floor gate, the separate conversation completion visit and the pass after the common completion marker.
