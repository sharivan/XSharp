# P04 · Tornado Fang motion row

The [weapon fix](p04-x3-tornado-fang.md) left an ordinary-drill
diagnostic with 814 differences. The first, at 280, compared 1 in the
recording with 5 in the output. The managed raw field was 1 too.
The comparator had scaled only the managed side.

The [live task replay](../../../tools/parity/test_x3_drill_motion_row.py)
starts from observation 276, advances through 293 and checks each US X3
low-WRAM sample. These are the two row changes in the first weapon slot
at `$10D8`. PC values are in bank 01.

| Sample | +03 at AADE | +03 at AB9D | +03 at ABAA and ABB3 | Scratch word 0000 at ABAA and ABB3 |
| --- | ---: | ---: | ---: | ---: |
| 280 | 0 | 1 | 1 | 5 |
| 284 | 1 | 2 | 2 | 10 |

The [loader](../native-code/x3/x3-pool-f7a8-0e.md) multiplies in a byte
and stores the result in scratch. The actor retains the row. The
[comparator](../../../tools/parity/movie_scene_actors_x3.py) now records
both raw rows and derives both displacements with byte wrap. A test
changes a raw 1 to 5 on one side only. The report preserves 5 against 1
and 25 against 5, including the first bad observation.

Reprocessing the identical 2,036-state packaged trace gives 1,143
equal, zero different and nine unavailable for each field. The first
unavailable sample is 397. The entire JSON report outside these two
metrics compares equal to its previous version, including the separate
same-layer order difference at 1508.
