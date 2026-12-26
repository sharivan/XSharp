# X1 stage 02 cave and weapon scan

USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The camera column at X=1216 admits marker 19 (`$85:884F`, file `02884F`) and 20 (`$85:8856`, file `028856`). The trace uses the original foreground and set 2 metadata, seed `$1234`, camera top 512 and one item, actor, small-effect and event pass per visit. On visit two it moves the camera directly to X=1536 and holds the player at (1792, 630). Player updates and hardware display transfers are outside this probe.

## Item before actor

The scanner occupies `$0E68` and the generator `$1628`. The first available actor slot `$0EA8` receives a rock on 30. It is released on 82 and reused on 90. The second rock uses `$0EE8` and settles on 112. Positive vertical speed points up in 1/256 pixel per visit.

| Visit | Excluded nibble | Timer | $0EA8 phase | X | Y | Up | Foreground edit | VRAM word destinations |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | --- | --- |
| 1 | `$60` | 29 | 0 | 0 | 0 | 0 |  |  |
| 30 | `$00` | 30 | 2 | 1672 | 616 | 0 |  |  |
| 46 | `$00` | 14 | 4 | 1672 | 616 | -512 |  |  |
| 60 | `$F0` | 30 | 4 | 1672 | 670 | -1408 |  |  |
| 69 | `$F0` | 21 | 4 | 1672 | 728 | 496 |  |  |
| 82 | `$F0` | 8 | 0 | 1672 | 728 | -336 | 7E63B0 | 5350, 5370 |
| 90 | `$B0` | 30 | 2 | 1592 | 616 | 0 |  |  |
| 112 | `$B0` | 8 | 4 | 1592 | 633 | -896 | 7E63AE | 534E, 536E |

The adjacent cells at `$7E:63AE` and `$7E:63B0` begin with map indices `$0286` and `$0287`, both class zero. Settlement writes `$0227` with collision class `$34`. The screen update queues two eight-byte records per edit. A phase-zero slot in the table can retain earlier coordinates and velocity.

## Single pellet after both landings

These controls clone the state after visit 112. They initialize an ordinary ID zero pellet at Y=728 and dispatch only the scanner. Each run makes nine grid calls and two overlap calculations. The middle row proceeds right to left. Writing weapon phase six does not interrupt the remaining candidates.

| Pellet X | Writes in order | Fragment centers X | Last impact X | Children | Screen queue bytes |
| ---: | --- | --- | ---: | ---: | ---: |
| 1663 | 7E63B0, 7E63AE | 1666, 1663 | 1663 | 8 | 32 |
| 1664 | 7E63B0 | 1664 | 1664 | 4 | 16 |
| 1665 | 7E63B0, 7E63AE | 1665, 1662 | 1662 | 8 | 32 |

At X=1664 the two overlaps produce a single edit. After the first change to `$0226`, the next check no longer sees class `$34` at that contact location. At X=1663 and 1665 the two edits target distinct cells. Each effect request can fail independently of the already committed map and weapon writes. The [observations](x1.json) include the queue destinations and twelve distinct descriptor bytes. No probe in the vertical path reads `$86:CAA0` or `$86:CAA5`. The [actor note](../native-code/x1/x1-actor-18.md) verifies the additional 80 indexed bytes with four controlled RNG selections.

## Reproduction

Set `XSHARP_TEST_ROM_X1` to the approved image.

```sh
python -B tools/parity/native_x1_cave.py --write
python -B tools/parity/native_x1_cave.py
python -B -m unittest discover -s tools/parity -p test_x1_cave.py
```
