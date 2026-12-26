# DMA reads beyond the final decompressed byte

In both USA images the direct load first resets the staging displacement to zero. The NMI service programs DMA with the list count, including bytes the stage worker never touched. Retain the staging history when it is known. The observed range alone cannot determine the contents of uninitialized memory.

| Game and stage | Worker | Source beyond output | VRAM words | Extra bytes | Checkpoint selectors |
| --- | --- | --- | --- | ---: | --- |
| [X2 03](x2.json) | `00:B25E` | `7F:6320–7F:63FF` | `4290–42FF` | 224 | 0, 1, 2, 3, 4, 5 |
| [X3 00](x3.json) | `00:B730` | `7F:7DA0–7F:7DFF` | `4FD0–4FFF` | 96 | 0, 1, 2, 3, 4, 5, 6 |

## X2 stage 03

The stage-select request at `$00:BCA6` uses Y=2E and list `$06:F937`. Resource 37 writes 28,160 bytes. All 224 source bytes in question are written by `$00:B2DA`. The rest of the eight select requests, four presentation requests and common load leave them intact. The stage-specific request at `$00:9769` selects 0A, resource 0E. It produces 25,376 bytes but programs a 25,600-byte transfer from `$7F:0000` to VRAM word 1100.

Two more loads use resources 0F and 17. The checkpoint section requests 0F, 22, 1C and 0A for each of the six physical selectors. No worker reaches 6320h. In particular, **resource 0A** at the checkpoint differs from **list selector 0A** at entry. If selection and presentation are omitted, both synthetic input patterns survive their stage requests.

## X3 stage 00

The request at `$00:9ACA` uses Y=04, resource 1B. It programs 32,256 bytes after writing 32,160. The common resource 0F and the mode requests 0F and 17 stay below the tail. The reload section orders 0F, 83 and 1B at every physical checkpoint. Only checkpoint 3 also requests 81 after 1B. The extra load writes 6,496 bytes. Neither the first stage request nor any of the seven reloads establishes a previous writer.

Two different patterns remain different at DMA setup. A separate history control requests stage 01 then 06 before stage 00. Resource 27 writes 96 bytes, then 0D overwrites the first 32. The final 64 retain the earlier owner. Stores at `$00:B7AC` and `$00:B7EB` cover the ranges. These two preceding requests test reuse. A normal cold start has no such assumed predecessor.

## Which requests can reach these addresses?

The table covers every worker resource based at zero. The final column counts the intersection with the range of interest. Selectors and IDs are hexadecimal.

| Game | List selector | Resource | List address | Bytes written in range |
| --- | --- | --- | --- | ---: |
| X2 | 04 | 1B | 06:F8BF | 224 |
| X2 | 06 | 0D | 06:F8C5 | 224 |
| X2 | 0E | 0C | 06:F8DD | 224 |
| X2 | 12 | 67 | 06:F8E9 | 224 |
| X2 | 2E | 37 | 06:F937 | 224 |
| X3 | 06 | 27 | 06:F4B7 | 96 |
| X3 | 10 | 0D | 06:F4D5 | 32 |

- X2 has 165 worker entries. Across 145 distinct object sets, the maximum exclusive end is 19,968 bytes.
- X3 has 221 worker entries. Across 186 distinct object sets, the maximum exclusive end is 11,776 bytes.

The [object directory](../native-object-programs/README.md) check uses each set's recorded staging offsets. It cannot exclude unrelated CPU stores or other tasks that start with a nonzero cursor.

## Reproduction and boundaries

Run `python -B tools/parity/native_stage_tails.py` with both pinned images. Add `--write` to regenerate the two logs. Each job records the list, resource, output length, store counts, source owners, before and after SHA-256 digests, DMA source and destination. The logs contain no decoded graphics. Compare the [editor and reader lengths](../native-stage-jobs/README.md) separately.

Start in native mode, decimal clear, D=0, DBR=06 and M8/X8. Run the boot copy at `$00:801A` through the instruction before `$00:8047`. Provide RDNMI=0 and initialize only the tested range with `(bank offset + pattern) & 255`. Each history retains one WRAM image. Ranges below give start and exclusive stop offsets in bank 00.

| Game | Selection | Presentation | Entry | Mode | Checkpoint |
| --- | --- | --- | --- | --- | --- |
| X2 | BCA4–BCE4 | BA2E–BA4E | 972A–976C | 97B7–97DB | 9D67–9F11 |
| X3 | none | none | 9A75–9ACD | 9B0A–9B2E | A1C9–A2AA |

The X3 history control uses 9ABC–9ACD for each preceding request. Physical checkpoints are injected in ascending order through `$1FB4` or `$1FB5`. The probes execute the direct list code, resource worker, display reset and the NMI queue slice `$7E:2239–227E`. Launch and suspension hooks schedule the worker to completion on shared WRAM, drain the queue at waits or section ends and bypass the outer scheduler. DMA evidence stops at `$420B`. Display timing, background tasks between these sections, power-on RAM and later VRAM replacement remain outside the observation. No whole-scene parity follows.
