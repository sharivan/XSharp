# Dialogue task bounds and wait counts

Each table contains near offsets in its own bank. The minimum pointer follows the final table word. Physical programs are sorted by address. Each intervening end command closes a program exactly at the next start. The final interval stops with its own end command. No additional bytes in that bank are counted.

| Game | Selectors | Distinct programs | Pointer bytes | Program bytes | Capsule subset |
| --- | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 35 | 35 | 70 | 10,350 | 32 |
| [X2](x2.md) | 59 | 59 | 118 | 10,092 | 40 |
| [X3](x3.md) | 122 | 120 | 244 | 15,646 | 69 |

X1 and X2 use the low six selector bits. The high bit of $8F or $90 in the [X1 scene](../native-code/x1/x1-shared-80a676.md) does not index a further directory. X3 uses seven low bits. Entries $13/$69 and $20/$24 in X3 are pairs of physical aliases. Masked indices beyond the physical table are excluded. Actual call sites may use only a subset.

## Wait accounting

The three fixtures start with the registration routine, D zero, M8/X8 and DBR $86 in X1 or $06 in X2 and X3. Each starts a fresh task in slot $30. The ordinary queue is empty, the inline cursor drains on each suspension and scrolling starts at zero with a two-pixel step. A counted wait with A low zero costs 256 units. Delay zero on the glyph path bypasses that wait. A scrolling row takes four units and the command ends with one more. Visibility commands record their clock just before their own one-unit wait.

- **Page** supplies a button after the compulsory page suspension and releases it at the next byte read. Character and delay waits run in full.
- **Advance** holds the low input bit $80. The page and initial delay suspensions still occur.
- **Start** holds high bit $10 in the second input byte. Completed glyph batches reload eight instead of one. The delay command resets the batch to one.

The CPU check observes every stream address at the indexed load, including operands and the final end command. It also compares the exact visibility clocks, total wait counts, terminal cursor and cleared task slot. Calls that suspend are intercepted. The test does not establish display timing, queue contention, glyph appearance or synchronized scene behavior.

## Scope of the C# comparison

The comparison compiles the existing X1 and X3 capsule text controls. X2's `X2CapsuleDialogueHUD` also delegates text to the X3 class. The capsule API limits its input to 1,024 bytes. The X3 reader omits controls $83 and $8B, while X1 supports $83. The acceptance counts are structural. They include programs outside capsule scenes. A rejection outside the capsule repertoire is not evidence of a broken capsule. For accepted programs the harness compares waits until completion and checks input consumption and terminal visibility. It neither renders nor exports messages.

```sh
python -B tools/parity/native_dialogue_programs.py --write --execute-all
python -B tools/parity/native_dialogue_programs.py --compare-managed
```

The first command uses the three pinned images. The second requires a .NET 9 SDK. Omit `--write` to verify the existing documentation.
