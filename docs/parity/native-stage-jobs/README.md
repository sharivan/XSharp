# Background staging and queue boundaries

The three USA games have near-pointer directories before the [resource tables](../native-resource-streams/README.md). These initial transfers are separate from the [later dynamic tile jobs](../native-tile-programs/README.md). The inventory counts each selector, including aliases, then deduplicates physical lists for size comparisons.

| Game | Selectors | Lists | Empty lists | Direct beyond output | Task beyond output | Shorter on both paths | Directory and list bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 60 | 44 | 0 | 3 | 3 | 0 | 392 |
| [X2](x2.md) | 65 | 56 | 2 | 1 | 3 | 2 | 464 |
| [X3](x3.md) | 113 | 109 | 1 | 3 | 3 | 2 | 879 |

## Reading the same list two ways

The direct service starts with D zero, M8, X8, decimal clear and DBR 86h in X1 or 06h in X2 and X3. Y supplies an even byte displacement. The deferred service uses a low WRAM selector and explicitly sets X8. A word pointer in DBR addresses the list. Its first byte is the resource ID or FFh for an empty list. Each pair contains the byte count and the packed VRAM word. Bit 15 ends the current resource, followed here by the FFh list terminator. M16 reads that terminator with its neighbor and masks off the high byte.

X keeps an unpublished byte cursor in the 0500h queue. Each entry is eight bytes long. The service waits for worker completion before filling mode 80h, the VRAM word, count and long source. The word at direct offset 02h holds the displacement. At the terminator the reader publishes X with M8 and X8. The byte addition can wrap. The tests supply space for every transfer. A live caller must provide its own admission and draining conditions.

| Game | Direct continuation | Deferred continuation |
| --- | --- | --- |
| X1 | 80:B37D to 80:B340, retain displacement | 80:B421 to 80:B3E4, retain |
| X2 | 00:B032 to 00:AFF3, clear displacement | 00:B0D6 to 00:B099, retain |
| X3 | 00:B4F6 to 00:B4B7, clear displacement | 00:B59A to 00:B55D, retain |

For X2 selectors 3Ch and 76h the direct routine reads the same 2,048 bytes twice. The deferred routine would start the second request at 7F:0800, beyond the verified worker output. X3 selector 76h also reuses the direct source, though even the first transfer asks for more than the worker produced. Executability of a selector does not establish which caller or task uses it.

## Two cases for the editor

`MegaEDXCore/MegaEDX/MMXCore.cs` uses 4 plus twice the stage byte as the selector. `LoadGFXs` gives `CompressionCore.GFXRLE` the requested transfer length. The native worker uses the resource output length. A managed copy run finishes the full final token even when the requested length has already been reached partway through that token.

- X2 stage 03 requests 25,600 bytes after a 25,376-byte output. The editor consumes 49 more source bytes and writes 25,613 bytes, 13 beyond the requested length.
- X3 stage 00 requests 32,256 bytes after a 32,160-byte output. The editor consumes 31 more source bytes and writes 32,317 bytes, 61 beyond the requested length.

Stage 04 in X2 and X3 adds just one control-byte prefetch and no extra output. All 41 shared output prefixes match. Preserve the distinction between decompression length and transfer length when testing the engine. The extra reads receive no new ROM coverage in this study. The two unknown WRAM tails require a trace of the preceding owner. Later writes may also replace them before display.

## Reproduction

Run `python -B tools/parity/native_stage_jobs.py` to verify, or add `--write` to regenerate. `--execute-all` runs the direct and task entries for every even selector, once with an empty queue and once at F8h, waiting one or three times. Hooks implement the request and suspension boundary. `--compare-managed` also runs each stage worker on the original image and builds the existing LoadGFXs method, source readers and decompressor in an isolated .NET 9 fixture. Two different buffer fills identify the output extent. The comparison checks input position, size, origin, number of writes and a SHA-256 digest of the common output. No tiles are exported.
