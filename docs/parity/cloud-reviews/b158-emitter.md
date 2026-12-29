# B158 · The emitter crosses the Sea Canthller window

**Keep the overlap.** The wide searchlight and the narrow laser each
cross opaque pixels on the lower emitter. The odd submission retains
the OBJ color at the first crossing. The next, even submission masks
the object. The row above both still shows the emitter through water.
Moving the first window line below the mouth would change all four
controls.

These are the first crossings for each width and submission parity in
the private X2 USA recording, starting at its embedded state. The user
screenshot has no input number. Use the coordinates to check the two
rendering paths, without assuming it depicts any one of these frames.

## Four comparisons for the renderer

Coordinates start at (0,0) in the 256×224 image. Input zero labels
the state before the first advance. Tick is decimal `$09CC` at the CX4
copy. Mask is the `$2125` value written in the next NMI. The OAM column
is the decimal slot of the first winning nontransparent lower cell.
Overlap counts the intersection with the two winning lower cells
before the window mask. The final color is a 15-bit SNES word.

| Beam | Input → displayed image | Tick | Heading | Child X | Origin X | First pixel | OAM | Overlap | Mask | Final |
|---|---|---:|---:|---:|---:|---|---:|---:|---|---|
| Wide | 346 → 347 | 59 | 102 | 250 | 1 | (0,90) | 70 | 6 | `$00` | `$395B` |
| Wide | 347 → 348 | 60 | 101 | 251 | 2 | (1,90) | 70 | 11 | `$22` | `$0864` |
| Narrow | 432 → 433 | 145 | 222 | 336 | 87 | (89,90) | 66 | 5 | `$00` | `$395B` |
| Narrow | 433 → 434 | 146 | 220 | 337 | 88 | (90,90) | 66 | 5 | `$22` | `$041E` |

Child X is in the world. Origin X is the commanded X minus the
camera. The camera is (272,1135) and the child Y is 1200. D points
to `$0ED8`, a type `$2A` part linked to the `$29` body. At the four
samples its image bytes `+$16/+$17` are `$35/$82` and the marker at
`+$0F` is `$80`. The same two 8×8 cells start at child offsets (14,24)
and (22,24). The verifier checks tile selection, the signed ninth X
bit, size, flips, transparency and earlier OAM entries at each point.
The left edge of the viewport clips one of the cells on the first
wide crossing.

## Which operation owns the pixel

1. [Setup](../native-code/x2/x2-shared-0391b2.md) writes zero to
   `$212A/$212B` on input 219. `$03:91D6` and `$03:91DE` write
   `$17/$13` to `$212E/$212F`. The corresponding headerless offsets
   are `$0191D6` and `$0191DE`. These are the main and sub window
   masks. There is no change to these masks at the first crossings.
2. [The command wrappers](../native-code/x2/x2-shared-039671.md)
   submit child plus (23,24) in 16-bit A at `$03:9618–9627`.
   The Y+21 aim calculation is separate. Command `$22` first emits a
   disabled prefix through line 89 inclusive. Its first active row is
   90. Even a one-pixel downward shift leaves that row disabled.
3. The wide copy completes at `$03:9242`, file `$019242`. Narrow
   completes at `$03:9324`, file `$019324`. `$03:9671` selects the
   pair of pages using the low clock bit. The page heads are
   `$7F:E000/E100` for even and `$7F:E200/E300` for odd.
   The [NMI copy](../native-code/x2/x2-interrupts.md) transfers
   `$095C–0969` to `$090C–0919` as part of the 80-byte move.
   The two indirect lists use 112 rows and then 113 rows. Both
   page pointers and the 112-byte displacements agree.
4. [Display writes](../native-code/x2/x2-service-7e2043.md)
   at `$08:810B–8115`, file `$04010B–040115`, execute from
   `$7E:210B–2115` with byte A and word indexes. The CPU writes
   `$2123 = $00` for wide or `$22` for narrow, `$2124 = $02`
   for both and `$2125 = $00/$22` for odd/even. Thus BG3 is
   masked in both widths. The even setting also selects the OBJ
   and color windows. `$2130/$2131` are `$82/$7F`. Final HDMA
   enable is `$0C`. The submitted tick still owns these writes.
   The logic byte sampled after the displayed update has advanced.

At each sample X, the unmasked BG3 source index on rows 89 and 90 is
13, color `$1840`. On 89, the opaque OBJ color `$18A5` and BG3 average
to `$1862`. On 90 the source OBJ is `$395B`. Leaving water active
would give `$28CD`. None of the four observed pixels has that value.
The odd result preserves the source. The even result changes with
beam width and the lower layers. The even narrow sample uses fixed
color `$041E`.

## Integration check

In [ca446c28](https://github.com/sharivan/XSharp/blob/ca446c283199bf107b5a92f8aff9a1259dec39bd/XSharp/Engine/X2SearchlightWindow.cs)
check the clock retained with the submitted rows before checking
actor order. Compare the [separate sprite path](https://github.com/sharivan/XSharp/blob/ca446c283199bf107b5a92f8aff9a1259dec39bd/XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs)
at the same points. Overpainting on both parities and preserving the
mouth on both parities each contradict one sample per width. This
test does not identify which rendering path produced the report.

## Reproduce

[The verifier](../../../tools/parity/linux_x2_emitter.py) checks a
new normal-speed run against the [existing paired reference](../native-cx4-windows/movie.md).
All 661 PNGs as a sequence, five memory domains, the state log and
the command log have the same hashes. It recomputes the 209 copied
pairs through input 433, checks the earlier candidate bounds and
decodes the winning OBJ and BG3 texels at the four crossings.
The [receipt](b158-emitter.json) contains only measurements and a
digest. The [public tests](../../../tools/parity/test_linux_x2_emitter.py)
also reject the other page and a one-byte change.

Use BizHawk 2.11 for Linux, BSNESv115+, Lua 5.4, Mono, Xvfb and
Pillow. Start with an unused directory outside Git. The observer
uses a muted, throttled 100% replay with frame skipping disabled.
It never writes a controller input or changes game memory.

```sh
python -B tools/parity/linux_x2_emitter.py --capture --output "$PRIVATE/emitter" \
  --emulator "$BIZHAWK/EmuHawk.exe" --movie "$MOVIES/Sea Canthller.bk2" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
XSHARP_TEST_SEA_WINDOW="$PRIVATE/emitter" python -B tools/parity/test_linux_x2_emitter.py
```

For another comparison omit `--capture` and supply the same output
directory. Add `--write` to regenerate the receipt. Keep the private
inputs, logs, memory samples and video outside the repositories.
