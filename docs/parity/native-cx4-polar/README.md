# X2 CX4 heading and polar velocity

The raw heading and masked managed result differed on 13 of 433 pairs. Of those, 4 encode the same direction after reduction modulo 512 and 7 belong to overflow probes. The two unit displacements on the horizontal axis reach the word immediately before the inverse sine table. Velocity differed by one subpixel in a single component on 16 of 9,728 trials.

[Program listing](../native-cx4-programs/program.md#page-02) · [Inputs and traces](x2.json) · [Probe](../../../tools/parity/native_cx4_polar.py) · [Managed helper](../../../XSharpShared/Engine/Parity/X2Cx4Geometry.cs)

## Command 1F and the saved angle

The installed port service selects page 02. Command 1F begins at SNES `02:843E`, file `01043E`. At `09:5B` it sign-extends the low words of R0 and R1 to 24 bits, keeping dx and up in R8 and R9. `09:8E` retains only the low 24 bits of dx² + up². `02:32` supplies the root and `09:65` shifts it right by 12. The resulting integer radius is in R1. A 24-step division at `02:8C` uses (128 × |up| − 1) in R0 and this radius as the divisor. `09:74` reads the low ten bits of 0x280 plus the signed quotient. The high byte of that word and the saved signs select the quadrant. `09:8C` stores the result in R2 without a final nine-bit mask.

The managed column shows `Heading(dx, up) & 511`. Its zero-up shortcut skips division. For (±1, 0) the original divides −1 by one. It selects word 0x27F. For (2, 0) the quotient truncates to zero and selects 0x280. For (0, 0) the loop still runs, returns +1 and selects 0x281. Both final headings for the zero vector are zero.

| dx | up | Radius | Raw R2 | Managed | Interpretation |
| ---: | ---: | ---: | ---: | ---: | --- |
| -1 | 0 | 1 | 1 | 256 | Word 0x27F |
| 1 | 0 | 1 | 255 | 0 | Word 0x27F |
| 100 | -1 | 100 | 512 | 0 | Same modulo 512 |
| 256 | -1 | 256 | 512 | 0 | Same modulo 512 |
| 512 | -1 | 512 | 512 | 0 | Same modulo 512 |
| 1023 | -1 | 1023 | 512 | 0 | Same modulo 512 |
| 4095 | 91 | 9 | 252 | 1 | Wrapped square sum |
| 4096 | 1 | 1 | 117 | 0 | Wrapped square sum |
| -4096 | -1 | 1 | 373 | 256 | Wrapped square sum |
| 3000 | 3000 | 1105 | 112 | 63 | Wrapped square sum |
| 4096 | 4096 | 0 | 255 | 63 | Wrapped square sum |
| 32767 | -32768 | 4087 | 511 | 449 | Wrapped square sum |
| -32768 | 32767 | 4087 | 255 | 193 | Wrapped square sum |

At (4095, 90) the square sum still fits. At (4095, 91) the stored sum wraps to 90 and the radius drops to 9. The full-width length in the managed calculation does not wrap. The large inputs test arithmetic limits. Reachability from an active enemy remains open.

### Sea Canthller

The [wide test](../native-code/x2/x2-shared-03924f.md#039508) and [narrow test](../native-code/x2/x2-shared-039331.md#03952f) enter with M8/X8, D=0D58 hex. They take a 16-bit result from `$7F86` and reject values ≥256 before writing the low byte to +38 hex. The saved byte starts at AF hex. Otherwise the accepted range is (angle − half width, angle + half width]. They return in M8 with Z set for acceptance. The probe uses an active player and samples both calls with their own widths.

| dx | up | Width / 2 | Angle | Raw R2 | Saved byte | Z |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| -100 | 42 | 16 | 32 | 224 | 224 | 0 |
| -100 | 42 | 4 | 224 | 224 | 224 | 1 |
| 100 | 42 | 16 | 32 | 32 | 32 | 1 |
| 100 | 42 | 4 | 224 | 32 | 32 | 0 |
| -100 | -42 | 16 | 32 | 288 | 175 | 0 |
| -100 | -42 | 4 | 224 | 288 | 175 | 0 |
| 0 | 0 | 16 | 32 | 0 | 0 | 0 |
| 0 | 0 | 4 | 224 | 0 | 0 | 0 |
| 1 | 0 | 16 | 32 | 255 | 255 | 0 |
| 1 | 0 | 4 | 224 | 255 | 255 | 0 |
| -1 | 0 | 16 | 32 | 1 | 1 | 0 |
| -1 | 0 | 4 | 224 | 1 | 1 | 0 |
| 100 | -1 | 16 | 32 | 512 | 175 | 0 |
| 100 | -1 | 4 | 224 | 512 | 175 | 0 |

For (100, −1) a premature mask would replace the saved byte with zero. The [managed sweep](../../../XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs) compares the masked heading directly. Neither chosen window accepts zero, 1 or 255. No change of hit decision follows for these specific small offsets.

## Commands 10 and 13

Command 10 enters at `02:8420`, file `010420`. `09:3C` sign-extends the low word of R1. Command 13 enters at `02:8426`, file `010426` and jumps to `03:DB` with the full signed 24-bit speed. Both mask R0 to nine bits and use X at angle +128 and up at angle. The index is the low seven bits, complemented when bit 7 is set. `02:D7` shifts the unsigned coefficient right once, then `02:E8` negates it if bit 8 is set. Arithmetic right shift by seven precedes each signed 24 × 24 product. Command 10 stores product bits 16–39 in R2 and R3. Command 13 stores bits 8–31. Reading the upper two bytes of each 24-bit command 13 result reproduced both signed command 10 low words for every trial with a sign-extended speed.

The managed helper negates before a single shift by eight. For a negative component, the intermediate rounding changes the coefficient only when the low byte of the positive word is 1. The 128 checked entries have exactly one such index, 111. Its four negative uses explain every velocity difference. The neighboring speeds 322 and 324 agree, as do 1920 and 2048. A speed appearing in an actor does not establish that it reaches these angles.

| Heading | Speed | CX4 X | CX4 up | Managed X | Managed up |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 239 | 323 | -316 | 63 | -317 | 63 |
| 272 | 323 | -316 | -64 | -317 | -64 |
| 367 | 323 | -64 | -316 | -64 | -317 |
| 400 | 323 | 63 | -316 | 63 | -317 |
| 239 | 1984 | -1941 | 387 | -1942 | 387 |
| 272 | 1984 | -1941 | -388 | -1942 | -388 |
| 367 | 1984 | -388 | -1941 | -388 | -1942 |
| 400 | 1984 | 387 | -1941 | 387 | -1942 |
| 239 | 32767 | -32057 | 6392 | -32058 | 6392 |
| 272 | 32767 | -32057 | -6393 | -32058 | -6393 |
| 367 | 32767 | -6393 | -32057 | -6393 | -32058 |
| 400 | 32767 | 6392 | -32057 | 6392 | -32058 |
| 239 | -32768 | 32057 | -6393 | 32058 | -6393 |
| 272 | -32768 | 32057 | 6393 | 32058 | 6393 |
| 367 | -32768 | 6393 | 32057 | 6393 | 32058 |
| 400 | -32768 | -6393 | 32057 | -6393 | 32058 |

### Morph Moth

Both [release paths](../native-code/x2/x2-pool-fa37-22.md#03ac17) at `03:AC17` and [`03:B05D`](../native-code/x2/x2-morph-moth.md#03b05d) pass the phase and speed 1024 to command 13. There are seven phases and five paths per phase. At phase 163 the unmodified signed speeds at +1A and +1C hex are −427 and 925. The transformation keeps the Y word. Side 1 writes +1 to X. Sides 2 and 3 write −1. The JSON records phase, transformation flag, side, X and up. The tests stop at the stored words.

## Verification

The direct commands executed 299 distinct HG51B words and reached both outcomes at 20 of 21 conditional sites. `02:92` sees no negative divisor in the radius calls. Host trials are separate. The JSON includes the ordered comparison digests, the exceptional rows, visit counts, false/true outcomes and selected [dx, up, quotient, data address] records. No coefficient table, original data ROM or movie is required to inspect the reports.

Set `XSHARP_TEST_ROM_X2` to the supported USA image. Use the private CX4 data ROM and the .NET 9 SDK for an independent rerun with fresh C# outputs.

```sh
python -B tools/parity/native_cx4_polar.py --cx4 "$XSHARP_TEST_CX4" --execute
```

Add `--write` to regenerate both files after a reviewed run. Omitting `--execute` checks the device with a separate projection of the historical helper and the saved managed digest. The two managed tests use memory-only fixtures. They have no frame pacing, renderer or audio. All CX4 results here come from a bounded interpreter. Host busy timing, actual encounters and complete-scene equivalence remain open.
