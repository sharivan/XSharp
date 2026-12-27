# Which rectangle did the CPU read?

The [X2 records](x2.md) and [X3 records](x3.md) follow a pointer from an
executed store through the next matching rectangle check in the same
actor slot. Each table gives the SNES address, file offset, dimensions,
observed reads and links to the annotated producers. See the [X1
records](../native-x1-contact-boxes/README.md) for the corresponding
reader with DBR `$86`.

| USA image | Reader | Peer pointer | Current pointer | Vertical center |
| --- | --- | --- | --- | --- |
| X2 | [`$08:D865`](../native-code/x2/x2-service-08d865.md) | `$08:D89B` | `$08:D89E` | Add the signed byte at +1 |
| X3 | [`$04:CC5C`](../native-code/x3/x3-buster-hit.md) | `$04:CC92` | `$04:CC95` | Negate the shift if the corresponding bit 7 at +$11 is set |

In both games the addresses above are program counters. Data reads use
bank `$06`. A pointer loaded by a fixture, lost to an intervening store
or supplied by an unresolved producer stays in the control list. A
horizontal miss can still read all four bytes because the horizontal
word includes the vertical shift. The vertical counter records reads
of the second word after the horizontal test succeeds.

The [boundary comparison](../native-contact-edges/README.md) holds the
centers fixed to test three generic managed queries and two Buster
queries. The [Earth Commander controls](../native-x3-contact-mirror/README.md)
instead test how an actor obtains its center. The [X3 movie
observations](../native-x3-contact-mirror/movie.md) check selected live
reader inputs. None establishes parity of an entire stage.

## Reproduce the observations

From the root of XSharp, provide the approved private ROM paths through
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3`. With Python 3.14 run

```sh
python -B tools/parity/native_x23_contact_boxes.py
python -B tools/parity/native_x23_contact_boxes.py --replay
python -B tools/parity/native_x23_contact_boxes.py --write
python -B -m unittest discover -s tools/parity -p test_native_x23_contact_boxes.py
```

The default checks the saved observations against the source hashes,
instruction widths and original bytes. The second command replays the
named CPU methods and compares the output. The third replaces both
reports from fresh observations. Append `--game X2` or `--game X3` to
the report command to limit it to one image. Review the [case
list](../../../tools/parity/native_x23_contact_cases.json) before
extending the producer set.
