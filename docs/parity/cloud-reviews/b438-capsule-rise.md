# B438 · Eagle and Chameleon capsule emergence

The reported floor covers only part of the rising capsule. The US X1 body
continues to request OBJ priority 2, palette 4 and list 2 throughout the rise.
Changing its priority would also hide the part above the floor.

## CPU observations

With an admitted body record, $87:CA7B calls $87:CF38 once in stages 2 and
5. The allocation competes for 31 small effects at $1928, stride 32. The
$1D10 child stays at the initial position with image 13 in group $26. The
shell moves up by two pixels on visits 1 through 48. The initial visit
submits neither. The child submits on visits 1 through 48, then $80:F4A7
removes it on visit 49. A full pool suppresses this child even if room
becomes available on the following visit. Stages 4 and 8 skip it.

The child's list 0 record precedes list 2. The first opaque object pixel
wins that comparison. On overlapping pixels the selected OBJ0 loses to
opaque BG1 low tiles, so those pixels show the floor. The mask's 4,560
opaque pixels start two, zero, one, one, zero and two rows down in the six
eight-pixel columns. The CPU check decodes the page from resource $25,
verifies this shape and compares the object order to the native packer.

| Stage | Camera-relative origin at admission | Overlap on visit 12 | Total overlapping pixels, visits 0–49 |
| --- | --- | ---: | ---: |
| Chameleon | (216, 240) | 1,160 | 44,298 |
| Eagle | (218, 215) | 1,960 | 64,166 |
| Eagle, slots full | (218, 215) | 0 | 0 |
| Mammoth and Penguin | (128, 128) | 0 | 0 |

## Host checks

The body controller already generated the emergence request. Its adapter
discarded it. On the previous build both rising stages omitted image 13
on the first visible frame in both allocation modes. The three controls
passed. The adapter now reserves the actual small-effect record, dispatches
its fixed plate behind the low terrain and draws only the exposed parts
of the moving shell at the original pivot. It reuses the packaged body
sheet. The CPU mask check protects the five source regions.

`X1CapsuleRiseOrderTests` loads each packaged stage and records the actual
draw calls and foreground pass. It supplies the cave release directly to
isolate the draw order from RT-55J. The test reassembles the indexed object
pixels at 256×224, rejects a double draw on a shared pixel, and compares a
50-visit digest plus each overlap count to the CPU receipt. The camera is
fixed for this check. It does not sample a Direct3D display, compare RGB
or measure unrelated debris effects.

Use `python -B tools/parity/test_x1_capsule_rise_order.py` with the private
X1 source. Only the explicit `--write` option regenerates
[b438-capsule-rise.json](b438-capsule-rise.json).
